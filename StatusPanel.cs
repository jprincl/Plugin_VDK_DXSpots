using System;
using System.Globalization;
using System.Windows.Forms;

namespace SDRSharp.DXSpots
{
    // Front panel: the state of the spot updates and the counts of the last snapshot.
    public partial class StatusPanel : UserControl
    {
        private DXSpotsProcessor _processor;

        public StatusPanel(DXSpotsProcessor processor)
        {
            _processor = processor;

            InitializeComponent();

            Text = "DX Spots";
            Visible = false;
            sourceLabel.Text = _processor.Credit;
        }

        public static string StateText(FetchState state)
        {
            switch (state)
            {
                case FetchState.Waiting:
                    return "Waiting for the first update";

                case FetchState.Requesting:
                    return "Requesting";

                case FetchState.Updated:
                    return "Updated";

                case FetchState.NetworkError:
                    return "Network error";

                case FetchState.InvalidResponse:
                    return "Invalid response";

                default:
                    return state.ToString();
            }
        }

        // An empty selection is shown before the fetch state: nothing is drawn whatever was fetched.
        public static string StatusText(DXSpotsProcessor processor)
        {
            var filter = processor.Filter;
            if (filter.Bands.Length == 0)
            {
                return "No band selected";
            }
            if (filter.Modes.Length == 0)
            {
                return "No mode selected";
            }
            return StateText(processor.State);
        }

        public void StopRefresh()
        {
            refreshTimer.Enabled = false;
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            refreshTimer.Enabled = Visible;
        }

        private void refreshTimer_Tick(object sender, EventArgs e)
        {
            if (!_processor.Enabled)
            {
                var failure = _processor.Failure;
                stateLabel.Text = failure != null ? "Failed: " + failure : "Disabled";
                return;
            }

            var detail = _processor.StateDetail;
            var status = StatusText(_processor);
            stateLabel.Text = detail != null ? status + ": " + detail : status;

            var snapshot = _processor.Snapshot;
            if (snapshot == null)
            {
                lastUpdateLabel.Text = "none";
                stationsLabel.Text = "0";
                digitalLabel.Text = "0";
                cachedLabel.Text = "0";
                skippedLabel.Text = "0";
                return;
            }

            // Counts of the stations that pass the band and mode filter, on every band.
            var filter = _processor.Filter;
            var stations = 0;
            for (var i = 0; i < snapshot.Entries.Length; i++)
            {
                if (filter.Accepts(snapshot.Entries[i]))
                {
                    stations++;
                }
            }
            var digitalStations = 0;
            var segments = 0;
            for (var i = 0; i < snapshot.Groups.Length; i++)
            {
                var members = 0;
                var entries = snapshot.Groups[i].Entries;
                for (var j = 0; j < entries.Length; j++)
                {
                    if (filter.Accepts(entries[j]))
                    {
                        members++;
                    }
                }
                if (members > 0)
                {
                    digitalStations += members;
                    segments++;
                }
            }
            var age = (Environment.TickCount64 - snapshot.Created) / 1000;
            lastUpdateLabel.Text = age + " s ago (" + snapshot.UpdatedUtc.ToString("HH:mm:ss", CultureInfo.InvariantCulture) + " UTC)";
            stationsLabel.Text = stations.ToString();
            digitalLabel.Text = digitalStations + " in " + segments + (segments == 1 ? " segment" : " segments");
            cachedLabel.Text = snapshot.CachedSpots.ToString();
            skippedLabel.Text = snapshot.SkippedRecords.ToString();
        }
    }
}
