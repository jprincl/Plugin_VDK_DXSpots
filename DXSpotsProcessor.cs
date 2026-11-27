using SDRSharp.Radio;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Threading;

namespace SDRSharp.DXSpots
{
    public enum FetchState
    {
        Waiting,
        Requesting,
        Updated,
        NetworkError,
        InvalidResponse
    }

    // Owns the feature's state and the worker thread that fetches the spots. It is not a stream hook:
    // the plugin's poll timer (UI thread) decides when a request is due and wakes the worker, which does
    // the network I/O, updates the cache and publishes an immutable snapshot for the spectrum overlay.
    // Every request asks for all bands and modes; the band and mode selection is a local filter, applied
    // when the snapshot is drawn. Only the spotter continent goes into the request: the spots do not
    // carry the spotter's continent.
    public sealed class DXSpotsProcessor : IDisposable
    {
        public const int MinIntervalSeconds = 15; // HamQTH terms: at most one request per 15 s
        public const int MaxIntervalSeconds = 3600;
        public const int MinMaxAgeMinutes = 1;
        public const int MaxMaxAgeMinutes = 240;
        public const string AllBands = "160M,80M,60M,40M,30M,20M,17M,15M,12M,10M,6M";
        public const string AllModes = "CW,SSB,DIGI";
        public const string AllContinents = "EU,NA,SA,AS,AF,OC,AN";

        private const int SpotLimit = 200; // HamQTH maximum per request

        private readonly ISpotSource _source;
        private readonly SpotCache _cache = new SpotCache();
        private volatile bool _enabled;
        private volatile string _failure;
        private Thread _workerThread;
        private SharpEvent _wakeEvent;
        private CancellationTokenSource _cancel;
        private volatile bool _requestPending;
        private volatile bool _queryChanged;
        private long _lastRequestTicks;
        private volatile SpotQuery _query;
        private volatile SpotFilter _filter;
        private volatile LabelColors _colors = LabelColors.Default;
        private volatile SpotSnapshot _snapshot;
        private volatile FetchState _state;
        private volatile string _stateDetail;
        private volatile int _maxAgeMinutes = 30;
        private volatile bool _hideSelfSpots;
        private int _intervalSeconds = 60;
        private string _bands = AllBands;
        private string _modes = AllModes;
        private string _spotterContinent = string.Empty;

        public DXSpotsProcessor(ISpotSource source)
        {
            _source = source;
            _lastRequestTicks = Environment.TickCount64 - MaxIntervalSeconds * 1000L;
            _filter = new SpotFilter(_bands, _modes);
            UpdateQuery();
        }

        public string Credit => _source.Credit;

        public SpotSnapshot Snapshot => _snapshot;

        public SpotFilter Filter => _filter;

        public LabelColors Colors
        {
            get { return _colors; }
            set
            {
                _colors = value;
            }
        }

        public FetchState State => _state;

        public string StateDetail => _stateDetail;

        public string Failure => _failure;

        public bool Enabled
        {
            get { return _enabled; }
            set
            {
                if (value)
                {
                    if (!_enabled)
                    {
                        Start();
                        _enabled = true;
                    }
                }
                else
                {
                    _enabled = false;
                    if (_workerThread != null)
                    {
                        Stop();
                    }
                }
            }
        }

        public int IntervalSeconds
        {
            get { return _intervalSeconds; }
            set
            {
                _intervalSeconds = Math.Min(Math.Max(value, MinIntervalSeconds), MaxIntervalSeconds);
            }
        }

        public int MaxAgeMinutes
        {
            get { return _maxAgeMinutes; }
            set
            {
                _maxAgeMinutes = Math.Min(Math.Max(value, MinMaxAgeMinutes), MaxMaxAgeMinutes);
            }
        }

        public bool HideSelfSpots
        {
            get { return _hideSelfSpots; }
            set
            {
                _hideSelfSpots = value;
            }
        }

        public string Bands
        {
            get { return _bands; }
            set
            {
                var bands = Normalize(value, AllBands);
                if (_bands != bands)
                {
                    _bands = bands;
                    _filter = new SpotFilter(_bands, _modes);
                }
            }
        }

        public string Modes
        {
            get { return _modes; }
            set
            {
                var modes = Normalize(value, AllModes);
                if (_modes != modes)
                {
                    _modes = modes;
                    _filter = new SpotFilter(_bands, _modes);
                }
            }
        }

        public string SpotterContinent
        {
            get { return _spotterContinent; }
            set
            {
                var continent = Normalize(value, AllContinents);
                if (continent.IndexOf(',') >= 0)
                {
                    continent = string.Empty;
                }
                if (_spotterContinent != continent)
                {
                    _spotterContinent = continent;
                    UpdateQuery();
                }
            }
        }

        // UI thread, from the plugin's poll timer. A request is started only while the worker is idle and
        // at least MinIntervalSeconds after the previous one started, so two requests are never closer
        // than that, by construction.
        public void Poll()
        {
            if (!_enabled || _requestPending)
            {
                return;
            }
            var sinceLast = Environment.TickCount64 - Interlocked.Read(ref _lastRequestTicks);
            if (sinceLast < MinIntervalSeconds * 1000L)
            {
                return;
            }
            if (_queryChanged || sinceLast >= _intervalSeconds * 1000L)
            {
                _queryChanged = false;
                _requestPending = true;
                _wakeEvent.Set();
            }
        }

        private void UpdateQuery()
        {
            _query = new SpotQuery(AllBands, _spotterContinent, SpotLimit);
            _queryChanged = true;
        }

        // Keeps the items of the list that are in allowed, in the order of allowed, without duplicates.
        private static string Normalize(string value, string allowed)
        {
            var items = (value == null ? string.Empty : value.ToUpperInvariant()).Split(',');
            var allowedItems = allowed.Split(',');
            var result = string.Empty;
            for (var i = 0; i < allowedItems.Length; i++)
            {
                for (var j = 0; j < items.Length; j++)
                {
                    if (items[j].Trim() == allowedItems[i])
                    {
                        result = result.Length == 0 ? allowedItems[i] : result + "," + allowedItems[i];
                        break;
                    }
                }
            }
            return result;
        }

        private void Start()
        {
            if (_workerThread != null)
            {
                Stop();
            }
            _failure = null;
            _snapshot = null;
            _state = FetchState.Waiting;
            _stateDetail = null;
            _requestPending = false;
            _queryChanged = false;
            _cache.Clear();
            _wakeEvent = new SharpEvent();
            _cancel = new CancellationTokenSource();
            _workerThread = new Thread(WorkerProc);
            _workerThread.Name = "DX Spots Worker";
            _workerThread.IsBackground = true;
            _workerThread.Start();
        }

        private void Stop()
        {
            _cancel.Cancel();
            _wakeEvent.Set();
            _workerThread.Join();
            _workerThread = null;
            _cancel.Dispose();
            _wakeEvent.Dispose();
        }

        private void WorkerProc()
        {
            var wakeEvent = _wakeEvent;
            var token = _cancel.Token;
            var spots = new List<Spot>();
            SpotQuery usedQuery = null;

            while (true)
            {
                wakeEvent.WaitOne();
                if (!_enabled || token.IsCancellationRequested)
                {
                    return;
                }

                Interlocked.Exchange(ref _lastRequestTicks, Environment.TickCount64);
                var query = _query;
                if (query != usedQuery)
                {
                    _cache.Clear();
                    usedQuery = query;
                }

                try
                {
                    _state = FetchState.Requesting;
                    spots.Clear();
                    var skipped = _source.Fetch(query, spots, token);
                    var now = DateTime.UtcNow;
                    _cache.Merge(spots);
                    _cache.Prune(now.AddMinutes(-_maxAgeMinutes));
                    _snapshot = _cache.BuildSnapshot(skipped, now);
                    _stateDetail = null;
                    _state = FetchState.Updated;
                }
                catch (OperationCanceledException)
                {
                    if (token.IsCancellationRequested)
                    {
                        return;
                    }
                    // HttpClient reports its own timeout as a cancellation.
                    _stateDetail = "no answer within the request timeout";
                    _state = FetchState.NetworkError;
                }
                catch (HttpRequestException ex)
                {
                    _stateDetail = ex.Message;
                    _state = FetchState.NetworkError;
                }
                catch (IOException ex)
                {
                    _stateDetail = ex.Message;
                    _state = FetchState.NetworkError;
                }
                catch (JsonException ex)
                {
                    _stateDetail = ex.Message;
                    _state = FetchState.InvalidResponse;
                }
                catch (FormatException ex)
                {
                    _stateDetail = ex.Message;
                    _state = FetchState.InvalidResponse;
                }
                catch (Exception ex)
                {
                    // Not a network or data failure: a defect. Stop the feature and show it.
                    _failure = ex.GetType().Name + ": " + ex.Message;
                    _enabled = false;
                    return;
                }

                _requestPending = false;
            }
        }

        public void Dispose()
        {
            Enabled = false;
            _source.Dispose();
        }
    }
}
