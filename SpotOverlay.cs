using SDRSharp.Common;
using SDRSharp.PanView;
using SDRSharp.Radio;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Text;

namespace SDRSharp.DXSpots
{
    // Draws the published snapshot on the spectrum. The handler runs on the display's render timer
    // thread (05-ui.md 5.2 rule 5): it reads the processor's volatile fields, the paint sender and the
    // F getters of ISharpControl only. The layout (rows, clusters) is rebuilt only when the snapshot, the
    // visible window, the plot size, a display setting or the minute changes; every other frame redraws it.
    public sealed class SpotOverlay
    {
        private const float LabelFontSize = 9.0f; // pt
        private const int MaxRows = 8;
        private const float RowShare = 0.5f; // labels use at most this share of the plot height
        private const float LabelGap = 4.0f; // px between two labels of one row
        private const float LabelPadding = 2.0f; // px around the text of a label
        private const float FirstClusterWidth = 8.0f; // px, first cluster width tried when the labels do not fit
        private const long GroupLabelOffset = 1500; // Hz above the dial frequency: centre of the FT8 / FT4 passband
        private const double FreshAge = 2.0; // min, labels younger than this are drawn opaque
        private const int MinAlpha = 70; // alpha of a label at the maximum age (255 = opaque)
        private const int BackdropAlpha = 170; // alpha of an opaque label's backdrop
        private const int MarkerAlphaDivider = 3; // marker line alpha = label alpha / this
        private const int CreditAlpha = 170;
        private const int CallsPerTooltipLine = 6;
        private const int MaxTooltipLines = 20;
        private const string TooltipLineSeparator = "\n";


        private readonly DXSpotsProcessor _processor;
        private readonly ISharpControl _control;
        private readonly Font _font;
        private readonly Font _selfSpotFont;

        // Render timer thread only.
        private List<OverlayItem> _items = new List<OverlayItem>();
        private List<OverlayLabel> _labels = new List<OverlayLabel>();
        private SpotSnapshot _layoutSnapshot;
        private long _layoutCenter;
        private int _layoutBandwidth;
        private int _layoutWidth;
        private int _layoutHeight;
        private bool _layoutHideSelfSpots;
        private SpotFilter _layoutFilter;
        private int _layoutMaxAge;
        private long _layoutMinute;
        private bool _titleShown;

        public SpotOverlay(DXSpotsProcessor processor, ISharpControl control)
        {
            _processor = processor;
            _control = control;
            _font = new Font("Segoe UI", LabelFontSize);
            _selfSpotFont = new Font("Segoe UI", LabelFontSize, FontStyle.Italic);

            _control.SpectrumAnalyzerCustomPaint += spectrumAnalyzer_CustomPaint;
        }

        private void spectrumAnalyzer_CustomPaint(object sender, CustomPaintEventArgs e)
        {
            if (!_processor.Enabled)
            {
                ClearTitle(e);
                return;
            }

            Utils.ConfigureGraphics(e.Graphics, false);

            var spectrum = (SpectrumAnalyzer)sender;
            var graphics = e.Graphics;
            var plotLeft = (float)Waterfall.AxisMargin;
            var plotRight = (float)(spectrum.Width - Waterfall.AxisMargin);
            var plotTop = (float)Waterfall.AxisMargin;
            var plotBottom = (float)(spectrum.Height - Waterfall.AxisMargin);
            if (plotRight - plotLeft < 1 || plotBottom - plotTop < 1)
            {
                ClearTitle(e);
                return;
            }

            // The labels sit on the spectrum plot, whose background does not follow the application theme
            // (dark on both themes): their colours are the user's, defaulting to the dark theme's.
            var colors = _processor.Colors;
            var foreColor = colors.Text;
            var backColor = colors.Backdrop;
            var now = DateTime.UtcNow;
            var maxAge = _processor.MaxAgeMinutes;

            var snapshot = _processor.Snapshot;
            if (snapshot != null)
            {
                UpdateLayout(spectrum, graphics, snapshot, now, maxAge, plotLeft, plotRight, plotTop, plotBottom);
                DrawLabels(graphics, now, maxAge, colors, plotBottom);
            }

            DrawCredit(graphics, foreColor, backColor, plotRight, plotBottom);
            UpdateTitle(e, now);
        }

        #region Layout

        private void UpdateLayout(SpectrumAnalyzer spectrum, Graphics graphics, SpotSnapshot snapshot, DateTime now, int maxAge, float plotLeft, float plotRight, float plotTop, float plotBottom)
        {
            var center = spectrum.DisplayCenterFrequency;
            var bandwidth = spectrum.DisplayedBandwidth;
            var hideSelfSpots = _processor.HideSelfSpots;
            var filter = _processor.Filter;
            var minute = now.Ticks / TimeSpan.TicksPerMinute;
            if (snapshot == _layoutSnapshot && center == _layoutCenter && bandwidth == _layoutBandwidth && spectrum.Width == _layoutWidth && spectrum.Height == _layoutHeight && hideSelfSpots == _layoutHideSelfSpots && filter == _layoutFilter && maxAge == _layoutMaxAge && minute == _layoutMinute)
            {
                return;
            }
            _layoutFilter = filter;
            _layoutSnapshot = snapshot;
            _layoutCenter = center;
            _layoutBandwidth = bandwidth;
            _layoutWidth = spectrum.Width;
            _layoutHeight = spectrum.Height;
            _layoutHideSelfSpots = hideSelfSpots;
            _layoutMaxAge = maxAge;
            _layoutMinute = minute;

            var low = center - bandwidth / 2;
            var high = center + bandwidth / 2;
            var oldest = now.AddMinutes(-maxAge);
            var items = new List<OverlayItem>();

            for (var i = 0; i < snapshot.Entries.Length; i++)
            {
                var entry = snapshot.Entries[i];
                if (entry.Frequency < low || entry.Frequency > high || entry.LastTime < oldest || (hideSelfSpots && entry.IsSelfSpot) || !filter.Accepts(entry))
                {
                    continue;
                }
                var item = new OverlayItem();
                item.Entry = entry;
                item.Frequency = entry.Frequency;
                item.LastTime = entry.LastTime;
                item.Text = entry.DXCall;
                items.Add(item);
            }

            for (var i = 0; i < snapshot.Groups.Length; i++)
            {
                var group = snapshot.Groups[i];
                var frequency = group.DialFrequency + GroupLabelOffset;
                if (frequency < low || frequency > high)
                {
                    continue;
                }
                var members = new List<SpotEntry>();
                var lastTime = DateTime.MinValue;
                for (var j = 0; j < group.Entries.Length; j++)
                {
                    var entry = group.Entries[j];
                    if (entry.LastTime < oldest || (hideSelfSpots && entry.IsSelfSpot) || !filter.Accepts(entry))
                    {
                        continue;
                    }
                    members.Add(entry);
                    if (entry.LastTime > lastTime)
                    {
                        lastTime = entry.LastTime;
                    }
                }
                if (members.Count == 0)
                {
                    continue;
                }
                var item = new OverlayItem();
                item.Group = group;
                item.Members = members;
                item.Frequency = frequency;
                item.LastTime = lastTime;
                item.Text = group.Name + ": " + members.Count;
                items.Add(item);
            }

            for (var i = 0; i < items.Count; i++)
            {
                items[i].X = spectrum.FrequencyToPointEx(items[i].Frequency);
                items[i].TextWidth = graphics.MeasureString(items[i].Text, items[i].IsSelfSpot ? _selfSpotFont : _font).Width;
            }
            items.Sort(CompareByX);

            var rowHeight = _font.Height + 2 * LabelPadding + 1;
            var rows = (int)((plotBottom - plotTop) * RowShare / rowHeight);
            rows = Math.Min(Math.Max(rows, 1), MaxRows);
            var plotWidth = plotRight - plotLeft;

            // Widen the clusters until every label finds a row; one cluster holding everything always fits.
            List<OverlayLabel> labels = null;
            var clusterWidth = 0.0f;
            while (labels == null)
            {
                var force = clusterWidth > plotWidth;
                labels = BuildLabels(items, graphics, clusterWidth, rows, rowHeight, plotLeft, plotRight, plotTop, force);
                clusterWidth = clusterWidth == 0 ? FirstClusterWidth : clusterWidth * 2;
            }

            _items = items;
            _labels = labels;
        }

        private List<OverlayLabel> BuildLabels(List<OverlayItem> items, Graphics graphics, float clusterWidth, int rows, float rowHeight, float plotLeft, float plotRight, float plotTop, bool force)
        {
            var labels = new List<OverlayLabel>();
            var rowRight = new float[rows];
            for (var r = 0; r < rows; r++)
            {
                rowRight[r] = float.MinValue;
            }

            var i = 0;
            while (i < items.Count)
            {
                var first = i;
                var next = i + 1;
                while (next < items.Count && items[next].X - items[first].X <= clusterWidth)
                {
                    next++;
                }
                var count = next - first;

                var label = new OverlayLabel();
                label.First = first;
                label.Count = count;
                label.X1 = items[first].X;
                label.X2 = items[next - 1].X;
                float textWidth;
                if (count == 1)
                {
                    label.Text = items[first].Text;
                    label.Font = items[first].IsSelfSpot ? _selfSpotFont : _font;
                    textWidth = items[first].TextWidth;
                }
                else
                {
                    label.Text = "(" + count + ")";
                    label.Font = _font;
                    textWidth = graphics.MeasureString(label.Text, _font).Width;
                }

                var width = textWidth + 2 * LabelPadding;
                var left = (label.X1 + label.X2) * 0.5f - width * 0.5f;
                left = Math.Max(plotLeft, Math.Min(left, plotRight - width));

                var row = -1;
                for (var r = 0; r < rows; r++)
                {
                    if (left >= rowRight[r] + LabelGap)
                    {
                        row = r;
                        break;
                    }
                }
                if (row < 0)
                {
                    if (!force)
                    {
                        return null;
                    }
                    row = rows - 1;
                }
                rowRight[row] = left + width;

                label.Bounds = new RectangleF(left, plotTop + row * rowHeight, width, rowHeight - 1);
                labels.Add(label);
                i = next;
            }
            return labels;
        }

        private static int CompareByX(OverlayItem a, OverlayItem b)
        {
            return a.X.CompareTo(b.X);
        }

        #endregion

        #region Drawing

        private void DrawLabels(Graphics graphics, DateTime now, int maxAge, LabelColors colors, float plotBottom)
        {
            var items = _items;
            var labels = _labels;
            for (var i = 0; i < labels.Count; i++)
            {
                var label = labels[i];
                var lastTime = DateTime.MinValue;
                for (var j = label.First; j < label.First + label.Count; j++)
                {
                    if (items[j].LastTime > lastTime)
                    {
                        lastTime = items[j].LastTime;
                    }
                }
                var alpha = AgeToAlpha((now - lastTime).TotalMinutes, maxAge);
                var color = label.Count == 1 ? ItemColor(items[label.First], colors) : colors.Text;
                var bounds = label.Bounds;

                using (var backdrop = new SolidBrush(Color.FromArgb(alpha * BackdropAlpha / 255, colors.Backdrop)))
                {
                    graphics.FillRectangle(backdrop, bounds);
                }
                using (var pen = new Pen(Color.FromArgb(alpha / MarkerAlphaDivider, color)))
                {
                    if (label.Count == 1)
                    {
                        graphics.DrawLine(pen, label.X1, bounds.Bottom, label.X1, plotBottom);
                    }
                    else
                    {
                        graphics.DrawLine(pen, label.X1, bounds.Bottom + 1, label.X2, bounds.Bottom + 1);
                    }
                }
                using (var brush = new SolidBrush(Color.FromArgb(alpha, color)))
                {
                    graphics.DrawString(label.Text, label.Font, brush, bounds.X + LabelPadding, bounds.Y + LabelPadding);
                }
            }
        }

        private void DrawCredit(Graphics graphics, Color foreColor, Color backColor, float plotRight, float plotBottom)
        {
            var text = _processor.Credit;
            var size = graphics.MeasureString(text, _font);
            var x = plotRight - size.Width - 2 * LabelPadding;
            var y = plotBottom - size.Height - 2 * LabelPadding;
            using (var backdrop = new SolidBrush(Color.FromArgb(BackdropAlpha, backColor)))
            {
                graphics.FillRectangle(backdrop, x, y, size.Width + 2 * LabelPadding, size.Height + 2 * LabelPadding);
            }
            using (var brush = new SolidBrush(Color.FromArgb(CreditAlpha, foreColor)))
            {
                graphics.DrawString(text, _font, brush, x + LabelPadding, y + LabelPadding);
            }
        }

        // Opaque up to FreshAge, then linear down to MinAlpha at the maximum age.
        private static int AgeToAlpha(double ageMinutes, int maxAge)
        {
            if (ageMinutes <= FreshAge || maxAge <= FreshAge)
            {
                return 255;
            }
            var fraction = (maxAge - ageMinutes) / (maxAge - FreshAge);
            fraction = Math.Min(Math.Max(fraction, 0.0), 1.0);
            return MinAlpha + (int)((255 - MinAlpha) * fraction);
        }

        private static Color ItemColor(OverlayItem item, LabelColors colors)
        {
            var mode = item.Group != null ? "DIGI" : item.Entry.Mode;
            switch (mode)
            {
                case "CW":
                    return colors.CW;

                case "SSB":
                    return colors.SSB;

                case "DIGI":
                    return colors.Digital;

                default:
                    return colors.Text;
            }
        }

        #endregion

        #region Hover title

        private void UpdateTitle(CustomPaintEventArgs e, DateTime now)
        {
            var cursor = e.CursorPosition;
            var labels = _labels;
            if (_processor.Snapshot != null)
            {
                for (var i = 0; i < labels.Count; i++)
                {
                    if (labels[i].Bounds.Contains(cursor.X, cursor.Y))
                    {
                        e.CustomTitle = BuildTitle(labels[i], now);
                        _titleShown = true;
                        return;
                    }
                }
            }
            ClearTitle(e);
        }

        private void ClearTitle(CustomPaintEventArgs e)
        {
            if (_titleShown)
            {
                e.CustomTitle = string.Empty;
                _titleShown = false;
            }
        }

        private string BuildTitle(OverlayLabel label, DateTime now)
        {
            var items = _items;
            var title = new StringBuilder();
            if (label.Count == 1)
            {
                var item = items[label.First];
                if (item.Group != null)
                {
                    AppendGroup(title, item);
                }
                else
                {
                    AppendEntry(title, item.Entry, now);
                }
                return title.ToString();
            }

            title.Append(label.Count + " labels, " + FormatKHz(items[label.First].Frequency) + " to " + FormatKHz(items[label.First + label.Count - 1].Frequency));
            for (var i = label.First; i < label.First + label.Count; i++)
            {
                if (i - label.First >= MaxTooltipLines)
                {
                    title.Append(TooltipLineSeparator + "...");
                    break;
                }
                var item = items[i];
                title.Append(TooltipLineSeparator);
                if (item.Group != null)
                {
                    title.Append(item.Text + " (" + FormatKHz(item.Group.DialFrequency) + ")");
                }
                else
                {
                    var entry = item.Entry;
                    title.Append(entry.DXCall + "  " + FormatKHz(entry.Frequency) + "  " + ModeText(entry.Mode) + "  " + FormatAge(now - entry.LastTime));
                }
            }
            return title.ToString();
        }

        private static void AppendEntry(StringBuilder title, SpotEntry entry, DateTime now)
        {
            title.Append(entry.DXCall);
            if (entry.Country.Length > 0)
            {
                title.Append("  " + entry.Country);
            }
            if (entry.Continent.Length > 0)
            {
                title.Append(" (" + entry.Continent + ")");
            }

            title.Append(TooltipLineSeparator + FormatKHz(entry.Frequency) + "  " + ModeText(entry.Mode));
            if (entry.Split != SplitKind.None)
            {
                title.Append("  split " + (entry.Split == SplitKind.Up ? "up" : "down"));
                if (entry.RxFrequency != 0)
                {
                    title.Append(", RX " + FormatKHz(entry.RxFrequency));
                }
            }

            if (entry.Comment.Length > 0)
            {
                title.Append(TooltipLineSeparator + "\"" + entry.Comment + "\"");
            }
            if (entry.Awards.Length > 0)
            {
                title.Append(TooltipLineSeparator + entry.Awards);
            }

            title.Append(TooltipLineSeparator + FormatAge(now - entry.LastTime) + ", " + entry.SpotterCount + (entry.SpotterCount == 1 ? " spotter" : " spotters"));
            if (entry.IsSelfSpot)
            {
                title.Append(", self-spot");
            }
            title.Append(TooltipLineSeparator + "LoTW " + (entry.LoTW ? "yes" : "no") + ", eQSL " + (entry.EQSL ? "yes" : "no"));
        }

        private static void AppendGroup(StringBuilder title, OverlayItem item)
        {
            var members = item.Members;
            title.Append(item.Group.Name + " " + FormatKHz(item.Group.DialFrequency) + ": " + members.Count + (members.Count == 1 ? " station" : " stations"));
            for (var i = 0; i < members.Count; i++)
            {
                if (i / CallsPerTooltipLine >= MaxTooltipLines)
                {
                    title.Append(" ...");
                    break;
                }
                title.Append(i % CallsPerTooltipLine == 0 ? TooltipLineSeparator : ", ");
                title.Append(members[i].DXCall);
            }
        }

        private static string FormatKHz(long frequency)
        {
            return (frequency * 0.001).ToString("0.0", CultureInfo.InvariantCulture) + " kHz";
        }

        private static string ModeText(string mode)
        {
            return mode.Length > 0 ? mode : "mode unknown";
        }

        private static string FormatAge(TimeSpan age)
        {
            var minutes = (int)Math.Max(age.TotalMinutes, 0.0);
            return minutes < 1 ? "< 1 min ago" : minutes + " min ago";
        }

        #endregion

        private sealed class OverlayItem
        {
            public SpotEntry Entry { get; set; } // a station, or null for a group

            public DigitalGroup Group { get; set; }

            public List<SpotEntry> Members { get; set; } // the group's stations still shown

            public long Frequency { get; set; } // Hz

            public DateTime LastTime { get; set; } // UTC

            public string Text { get; set; }

            public float X { get; set; } // px

            public float TextWidth { get; set; } // px

            public bool IsSelfSpot => Entry != null && Entry.IsSelfSpot;
        }

        private sealed class OverlayLabel
        {
            public int First { get; set; } // index of the first item

            public int Count { get; set; } // items in the label

            public float X1 { get; set; } // px, first item

            public float X2 { get; set; } // px, last item

            public string Text { get; set; }

            public Font Font { get; set; }

            public RectangleF Bounds { get; set; }
        }
    }
}
