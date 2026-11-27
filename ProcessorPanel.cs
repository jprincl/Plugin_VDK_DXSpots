using SDRSharp.Common;
using SDRSharp.PanView;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace SDRSharp.DXSpots
{
    public partial class ProcessorPanel : UserControl
    {
        private const int SwatchWidth = 60; // px
        private const int SwatchHeight = 14; // px

        private static readonly string[] Continents = new string[] { "", "EU", "NA", "SA", "AS", "AF", "OC", "AN" }; // combo order, "" = all

        private DXSpotsProcessor _processor;
        private ISharpControl _control;
        private StatusPanel _statusPanel;
        private CheckBox[] _bandCheckBoxes;
        private CheckBox[] _modeCheckBoxes;
        private Bitmap _statusIcon;
        private Bitmap _statusDarkIcon;
        private Bitmap _resetIcon;
        private Bitmap _resetDarkIcon;
        private bool _loading;

        public ProcessorPanel(DXSpotsProcessor processor, ISharpControl control, StatusPanel statusPanel)
        {
            _processor = processor;
            _control = control;
            _statusPanel = statusPanel;

            InitializeComponent();

            this.AutoSize = true;
            this.Dock = DockStyle.Top;

            _bandCheckBoxes = new CheckBox[] { band160CheckBox, band80CheckBox, band60CheckBox, band40CheckBox, band30CheckBox, band20CheckBox, band17CheckBox, band15CheckBox, band12CheckBox, band10CheckBox, band6CheckBox };
            _modeCheckBoxes = new CheckBox[] { cwCheckBox, ssbCheckBox, digiCheckBox };
            _statusIcon = LoadIcon("status.png");
            _statusDarkIcon = LoadIcon("status_dark.png");
            _resetIcon = LoadIcon("reset.png");
            _resetDarkIcon = LoadIcon("reset_dark.png");
            toolTip.SetToolTip(statusCheckBox, "Show / hide the spot status");
            toolTip.SetToolTip(resetColorsButton, "Reset the label colors to the defaults");
            toolTip.SetToolTip(cwColorButton, "Choose the color of CW labels");
            toolTip.SetToolTip(ssbColorButton, "Choose the color of SSB labels");
            toolTip.SetToolTip(digitalColorButton, "Choose the color of DIGI labels and FT8 / FT4 summaries");
            toolTip.SetToolTip(textColorButton, "Choose the color of clusters, spots without a mode and the source credit");
            toolTip.SetToolTip(backdropColorButton, "Choose the background color behind the labels");
            creditLabel.Text = _processor.Credit;

            // The values are read before any control is set: each control's handler would otherwise write a
            // partial selection back to the processor while the others are still being loaded.
            var enabled = _processor.Enabled;
            var interval = _processor.IntervalSeconds;
            var maxAge = _processor.MaxAgeMinutes;
            var bands = _processor.Bands;
            var modes = _processor.Modes;
            var continent = _processor.SpotterContinent;
            var hideSelfSpots = _processor.HideSelfSpots;

            _loading = true;
            intervalNumericUpDown.Minimum = DXSpotsProcessor.MinIntervalSeconds;
            intervalNumericUpDown.Maximum = DXSpotsProcessor.MaxIntervalSeconds;
            intervalNumericUpDown.Value = Math.Min(Math.Max(interval, DXSpotsProcessor.MinIntervalSeconds), DXSpotsProcessor.MaxIntervalSeconds);
            maxAgeNumericUpDown.Minimum = DXSpotsProcessor.MinMaxAgeMinutes;
            maxAgeNumericUpDown.Maximum = DXSpotsProcessor.MaxMaxAgeMinutes;
            maxAgeNumericUpDown.Value = Math.Min(Math.Max(maxAge, DXSpotsProcessor.MinMaxAgeMinutes), DXSpotsProcessor.MaxMaxAgeMinutes);
            continentComboBox.SelectedIndex = Math.Max(Array.IndexOf(Continents, continent), 0);
            for (var i = 0; i < _bandCheckBoxes.Length; i++)
            {
                _bandCheckBoxes[i].Checked = ContainsItem(bands, (string)_bandCheckBoxes[i].Tag);
            }
            for (var i = 0; i < _modeCheckBoxes.Length; i++)
            {
                _modeCheckBoxes[i].Checked = ContainsItem(modes, (string)_modeCheckBoxes[i].Tag);
            }
            hideSelfSpotsCheckBox.Checked = hideSelfSpots;
            enableCheckBox.Checked = enabled;
            _loading = false;

            intervalNumericUpDown_ValueChanged(null, null);
            maxAgeNumericUpDown_ValueChanged(null, null);
            continentComboBox_SelectedIndexChanged(null, null);
            bandCheckBox_CheckedChanged(null, null);
            modeCheckBox_CheckedChanged(null, null);
            hideSelfSpotsCheckBox_CheckedChanged(null, null);
            enableCheckBox_ValueChanged(null, null);

            _statusPanel.VisibleChanged += statusPanel_VisibleChanged;
            _control.PropertyChanged += control_PropertyChanged;
            statusPanel_VisibleChanged(null, null);
            ApplyTheme();
        }

        public void StopRefresh()
        {
            refreshTimer.Enabled = false;
        }

        private static bool ContainsItem(string list, string item)
        {
            var items = list.Split(',');
            for (var i = 0; i < items.Length; i++)
            {
                if (items[i] == item)
                {
                    return true;
                }
            }
            return false;
        }

        private static string CheckedTags(CheckBox[] checkBoxes)
        {
            var result = string.Empty;
            for (var i = 0; i < checkBoxes.Length; i++)
            {
                if (checkBoxes[i].Checked)
                {
                    result = result.Length == 0 ? (string)checkBoxes[i].Tag : result + "," + (string)checkBoxes[i].Tag;
                }
            }
            return result;
        }

        private static Bitmap LoadIcon(string name)
        {
            using (var stream = typeof(ProcessorPanel).Assembly.GetManifestResourceStream("SDRSharp.DXSpots.Icons." + name))
            {
                using (var image = Image.FromStream(stream))
                {
                    return new Bitmap(image);
                }
            }
        }

        private void ApplyTheme()
        {
            var dark = _control.ThemeIsDark;
            statusCheckBox.BackgroundImage = dark ? _statusDarkIcon : _statusIcon;
            statusCheckBox.FlatAppearance.CheckedBackColor = dark ? ThemeService.DarkButtonColor : ThemeService.LightButtonColor;
            resetColorsButton.BackgroundImage = dark ? _resetDarkIcon : _resetIcon;
            UpdateSwatches();
        }

        // Each colour button shows its colour as an image (the theme owns the controls' own colours),
        // framed in the theme's text colour.
        private void UpdateSwatches()
        {
            var colors = _processor.Colors;
            SetSwatch(cwColorButton, colors.CW);
            SetSwatch(ssbColorButton, colors.SSB);
            SetSwatch(digitalColorButton, colors.Digital);
            SetSwatch(textColorButton, colors.Text);
            SetSwatch(backdropColorButton, colors.Backdrop);
        }

        private void SetSwatch(Button button, Color color)
        {
            var swatch = new Bitmap(SwatchWidth, SwatchHeight);
            using (var graphics = Graphics.FromImage(swatch))
            {
                using (var brush = new SolidBrush(Color.FromArgb(255, color)))
                {
                    graphics.FillRectangle(brush, 0, 0, SwatchWidth, SwatchHeight);
                }
                using (var pen = new Pen(_control.ThemeForeColor))
                {
                    graphics.DrawRectangle(pen, 0, 0, SwatchWidth - 1, SwatchHeight - 1);
                }
            }
            var old = button.Image;
            button.Image = swatch;
            if (old != null)
            {
                old.Dispose();
            }
        }

        private void colorButton_Click(object sender, EventArgs e)
        {
            var colors = _processor.Colors;
            Color current;
            if (sender == cwColorButton)
            {
                current = colors.CW;
            }
            else if (sender == ssbColorButton)
            {
                current = colors.SSB;
            }
            else if (sender == digitalColorButton)
            {
                current = colors.Digital;
            }
            else if (sender == textColorButton)
            {
                current = colors.Text;
            }
            else
            {
                current = colors.Backdrop;
            }

            using (var dialog = new ColorDialog())
            {
                dialog.Color = current;
                dialog.FullOpen = true;
                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }
                var chosen = dialog.Color;
                var cw = sender == cwColorButton ? chosen : colors.CW;
                var ssb = sender == ssbColorButton ? chosen : colors.SSB;
                var digital = sender == digitalColorButton ? chosen : colors.Digital;
                var text = sender == textColorButton ? chosen : colors.Text;
                var backdrop = sender == backdropColorButton ? chosen : colors.Backdrop;
                _processor.Colors = new LabelColors(cw, ssb, digital, text, backdrop);
            }
            UpdateSwatches();
        }

        private void resetColorsButton_Click(object sender, EventArgs e)
        {
            _processor.Colors = LabelColors.Default;
            UpdateSwatches();
        }

        private void control_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            switch (e.PropertyName)
            {
                case "ThemeIsDark":
                    ApplyTheme();
                    break;
            }
        }

        private void enableCheckBox_ValueChanged(object sender, EventArgs e)
        {
            if (_loading)
            {
                return;
            }
            _processor.Enabled = enableCheckBox.Checked;
            refreshTimer.Enabled = enableCheckBox.Checked;
            if (enableCheckBox.Checked)
            {
                refreshTimer_Tick(null, null);
            }
            else
            {
                statusLabel.Text = string.Empty;
            }
        }

        private void intervalNumericUpDown_ValueChanged(object sender, EventArgs e)
        {
            if (_loading)
            {
                return;
            }
            _processor.IntervalSeconds = (int)intervalNumericUpDown.Value;
        }

        private void maxAgeNumericUpDown_ValueChanged(object sender, EventArgs e)
        {
            if (_loading)
            {
                return;
            }
            _processor.MaxAgeMinutes = (int)maxAgeNumericUpDown.Value;
        }

        private void continentComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_loading)
            {
                return;
            }
            _processor.SpotterContinent = Continents[Math.Max(continentComboBox.SelectedIndex, 0)];
        }

        private void bandCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (_loading)
            {
                return;
            }
            _processor.Bands = CheckedTags(_bandCheckBoxes);
        }

        private void modeCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (_loading)
            {
                return;
            }
            _processor.Modes = CheckedTags(_modeCheckBoxes);
        }

        private void hideSelfSpotsCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (_loading)
            {
                return;
            }
            _processor.HideSelfSpots = hideSelfSpotsCheckBox.Checked;
        }

        private void statusCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            _statusPanel.Visible = statusCheckBox.Checked;
        }

        private void statusPanel_VisibleChanged(object sender, EventArgs e)
        {
            statusCheckBox.CheckedChanged -= statusCheckBox_CheckedChanged;
            statusCheckBox.Checked = _statusPanel.Visible;
            statusCheckBox.CheckedChanged += statusCheckBox_CheckedChanged;
        }

        private void refreshTimer_Tick(object sender, EventArgs e)
        {
            if (!_processor.Enabled)
            {
                statusLabel.Text = _processor.Failure != null ? "Failed" : string.Empty;
                return;
            }
            statusLabel.Text = StatusPanel.StatusText(_processor);
        }
    }
}
