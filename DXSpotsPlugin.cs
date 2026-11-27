using SDRSharp.Common;
using SDRSharp.Radio;
using System;
using System.Windows.Forms;

namespace SDRSharp.DXSpots
{
    public class DXSpotsPlugin : ISharpPlugin, ICanLazyLoadGui, ISupportStatus, IExtendedNameProvider
    {
        private const int PollPeriod = 1000; // ms, how often the poll timer checks whether a request is due

        private ISharpControl _control;
        private DXSpotsProcessor _processor;
        private ProcessorPanel _configGui;
        private StatusPanel _statusPanel;
        private SpotOverlay _overlay;
        private Timer _pollTimer;

        public UserControl Gui
        {
            get
            {
                LoadGui();
                return _configGui;
            }
        }

        public bool IsActive => _processor.Enabled;

        public string DisplayName => "DX Spots";

        public string Category => SharpConstants.CategoryNameNavigation;

        public string MenuItemName => "DX Spots";

        public void Initialize(ISharpControl control)
        {
            _control = control;

            _processor = new DXSpotsProcessor(new HamQTHSpotSource());
            _processor.IntervalSeconds = Utils.GetIntSetting("plugin.dxspots.interval", 60);
            _processor.MaxAgeMinutes = Utils.GetIntSetting("plugin.dxspots.maxAge", 30);
            _processor.Bands = Utils.GetStringSetting("plugin.dxspots.bands", DXSpotsProcessor.AllBands);
            _processor.Modes = Utils.GetStringSetting("plugin.dxspots.modes", DXSpotsProcessor.AllModes);
            _processor.SpotterContinent = Utils.GetStringSetting("plugin.dxspots.spotterContinent", string.Empty);
            _processor.HideSelfSpots = Utils.GetBooleanSetting("plugin.dxspots.hideSelfSpots");
            var cwColor = Utils.GetColorSetting("plugin.dxspots.cwColor", LabelColors.DefaultCW);
            var ssbColor = Utils.GetColorSetting("plugin.dxspots.ssbColor", LabelColors.DefaultSSB);
            var digitalColor = Utils.GetColorSetting("plugin.dxspots.digitalColor", LabelColors.DefaultDigital);
            var textColor = Utils.GetColorSetting("plugin.dxspots.textColor", LabelColors.DefaultText);
            var backdropColor = Utils.GetColorSetting("plugin.dxspots.backdropColor", LabelColors.DefaultBackdrop);
            _processor.Colors = new LabelColors(cwColor, ssbColor, digitalColor, textColor, backdropColor);
            _processor.Enabled = Utils.GetBooleanSetting("plugin.dxspots.enabled");

            // Subscribes its spectrum paint handler for the life of SDR#.
            _overlay = new SpotOverlay(_processor, _control);

            _statusPanel = new StatusPanel(_processor);
            _control.RegisterFrontControl(_statusPanel, PluginPosition.Bottom);

            _pollTimer = new Timer();
            _pollTimer.Interval = PollPeriod;
            _pollTimer.Tick += pollTimer_Tick;
            _pollTimer.Enabled = true;
        }

        public void Close()
        {
            Utils.SaveSetting("plugin.dxspots.enabled", _processor.Enabled);
            Utils.SaveSetting("plugin.dxspots.interval", _processor.IntervalSeconds);
            Utils.SaveSetting("plugin.dxspots.maxAge", _processor.MaxAgeMinutes);
            Utils.SaveSetting("plugin.dxspots.bands", _processor.Bands);
            Utils.SaveSetting("plugin.dxspots.modes", _processor.Modes);
            Utils.SaveSetting("plugin.dxspots.spotterContinent", _processor.SpotterContinent);
            Utils.SaveSetting("plugin.dxspots.hideSelfSpots", _processor.HideSelfSpots);
            var colors = _processor.Colors;
            Utils.SaveSetting("plugin.dxspots.cwColor", Utils.ColorToString(colors.CW));
            Utils.SaveSetting("plugin.dxspots.ssbColor", Utils.ColorToString(colors.SSB));
            Utils.SaveSetting("plugin.dxspots.digitalColor", Utils.ColorToString(colors.Digital));
            Utils.SaveSetting("plugin.dxspots.textColor", Utils.ColorToString(colors.Text));
            Utils.SaveSetting("plugin.dxspots.backdropColor", Utils.ColorToString(colors.Backdrop));

            _processor.Enabled = false;
            _pollTimer.Enabled = false;
            _statusPanel.StopRefresh();
            if (_configGui != null)
            {
                _configGui.StopRefresh();
            }

            _processor.Dispose();
        }

        public void LoadGui()
        {
            if (_configGui == null)
            {
                _configGui = new ProcessorPanel(_processor, _control, _statusPanel);
            }
        }

        private void pollTimer_Tick(object sender, EventArgs e)
        {
            _processor.Poll();
        }
    }
}
