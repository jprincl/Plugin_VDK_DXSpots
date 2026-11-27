using System;
using System.Collections.Generic;

namespace SDRSharp.DXSpots
{
    // The spots received within the maximum age, and the de-duplicated snapshot built from them.
    // Owned by the processor's worker thread: no other thread calls it.
    public sealed class SpotCache
    {
        private const long DedupDistance = 1000; // Hz, same call within this distance = one station

        private readonly Dictionary<string, Spot> _spots = new Dictionary<string, Spot>(StringComparer.Ordinal);

        public void Clear()
        {
            _spots.Clear();
        }

        // A spot repeated by a later response (same spotter, call, frequency and minute) is stored once.
        public void Merge(List<Spot> spots)
        {
            for (var i = 0; i < spots.Count; i++)
            {
                var spot = spots[i];
                var key = spot.Spotter + "|" + spot.DXCall + "|" + spot.Frequency + "|" + spot.Time.Ticks;
                _spots[key] = spot;
            }
        }

        public void Prune(DateTime oldest)
        {
            var expired = new List<string>();
            foreach (var pair in _spots)
            {
                if (pair.Value.Time < oldest)
                {
                    expired.Add(pair.Key);
                }
            }
            for (var i = 0; i < expired.Count; i++)
            {
                _spots.Remove(expired[i]);
            }
        }

        public SpotSnapshot BuildSnapshot(int skippedRecords, DateTime updatedUtc)
        {
            var ordered = new List<Spot>(_spots.Values);
            ordered.Sort(CompareByTime);

            // Oldest first, so each merge overwrites the station's fields with the newer spot.
            var stations = new Dictionary<string, List<Station>>(StringComparer.Ordinal);
            var allStations = new List<Station>();
            for (var i = 0; i < ordered.Count; i++)
            {
                var spot = ordered[i];
                List<Station> sameCall;
                if (!stations.TryGetValue(spot.DXCall, out sameCall))
                {
                    sameCall = new List<Station>();
                    stations.Add(spot.DXCall, sameCall);
                }
                var station = FindNearest(sameCall, spot.Frequency);
                if (station == null)
                {
                    station = new Station();
                    sameCall.Add(station);
                    allStations.Add(station);
                }
                station.Add(spot);
            }

            var entries = new List<SpotEntry>();
            var groups = new Dictionary<DigitalSegment, List<SpotEntry>>();
            var groupOrder = new List<DigitalSegment>();
            for (var i = 0; i < allStations.Count; i++)
            {
                var entry = allStations[i].ToEntry();
                var segment = entry.Mode == "DIGI" ? DigitalSegment.Find(entry.Frequency) : null;
                if (segment == null)
                {
                    entries.Add(entry);
                    continue;
                }
                List<SpotEntry> members;
                if (!groups.TryGetValue(segment, out members))
                {
                    members = new List<SpotEntry>();
                    groups.Add(segment, members);
                    groupOrder.Add(segment);
                }
                members.Add(entry);
            }
            entries.Sort(CompareByFrequency);

            var digitalGroups = new List<DigitalGroup>();
            for (var i = 0; i < groupOrder.Count; i++)
            {
                var segment = groupOrder[i];
                var members = groups[segment];
                members.Sort(CompareByCall);
                var group = new DigitalGroup();
                group.Name = segment.Name;
                group.DialFrequency = segment.DialFrequency;
                group.Entries = members.ToArray();
                group.LastTime = DateTime.MinValue;
                for (var j = 0; j < members.Count; j++)
                {
                    if (members[j].LastTime > group.LastTime)
                    {
                        group.LastTime = members[j].LastTime;
                    }
                }
                digitalGroups.Add(group);
            }
            digitalGroups.Sort(CompareGroups);

            var snapshot = new SpotSnapshot();
            snapshot.Entries = entries.ToArray();
            snapshot.Groups = digitalGroups.ToArray();
            snapshot.CachedSpots = _spots.Count;
            snapshot.SkippedRecords = skippedRecords;
            snapshot.UpdatedUtc = updatedUtc;
            snapshot.Created = Environment.TickCount64;
            return snapshot;
        }

        private static Station FindNearest(List<Station> sameCall, long frequency)
        {
            Station nearest = null;
            var nearestDistance = long.MaxValue;
            for (var i = 0; i < sameCall.Count; i++)
            {
                var distance = Math.Abs(sameCall[i].Frequency - frequency);
                if (distance <= DedupDistance && distance < nearestDistance)
                {
                    nearest = sameCall[i];
                    nearestDistance = distance;
                }
            }
            return nearest;
        }

        private static int CompareByTime(Spot a, Spot b)
        {
            var result = a.Time.CompareTo(b.Time);
            if (result != 0)
            {
                return result;
            }
            return a.Frequency.CompareTo(b.Frequency);
        }

        private static int CompareByFrequency(SpotEntry a, SpotEntry b)
        {
            var result = a.Frequency.CompareTo(b.Frequency);
            if (result != 0)
            {
                return result;
            }
            return string.CompareOrdinal(a.DXCall, b.DXCall);
        }

        private static int CompareByCall(SpotEntry a, SpotEntry b)
        {
            return string.CompareOrdinal(a.DXCall, b.DXCall);
        }

        private static int CompareGroups(DigitalGroup a, DigitalGroup b)
        {
            return a.DialFrequency.CompareTo(b.DialFrequency);
        }

        private sealed class Station
        {
            private readonly HashSet<string> _spotters = new HashSet<string>(StringComparer.Ordinal);
            private Spot _latest;
            private string _mode = string.Empty;
            private bool _hasOtherSpotter;

            public long Frequency { get; private set; }

            public void Add(Spot spot)
            {
                _latest = spot;
                Frequency = spot.Frequency;
                if (spot.Mode.Length > 0)
                {
                    _mode = spot.Mode;
                }
                if (spot.Spotter.Length > 0)
                {
                    _spotters.Add(spot.Spotter);
                }
                if (spot.Spotter != spot.DXCall)
                {
                    _hasOtherSpotter = true;
                }
            }

            public SpotEntry ToEntry()
            {
                var info = CommentParser.Parse(_latest.Comment, _latest.Frequency);
                var entry = new SpotEntry();
                entry.DXCall = _latest.DXCall;
                entry.Frequency = _latest.Frequency;
                entry.Mode = _mode;
                entry.Band = _latest.Band;
                entry.Comment = _latest.Comment;
                entry.LastTime = _latest.Time;
                entry.SpotterCount = _spotters.Count;
                entry.IsSelfSpot = !_hasOtherSpotter;
                entry.Country = _latest.Country;
                entry.Continent = _latest.Continent;
                entry.LoTW = _latest.LoTW;
                entry.EQSL = _latest.EQSL;
                entry.Split = info.Split;
                entry.RxFrequency = info.RxFrequency;
                entry.Awards = info.Awards;
                return entry;
            }
        }
    }
}
