using SDRSharp.PanView;
using System.Drawing;

namespace SDRSharp.DXSpots
{
    // The colours of the spectrum labels, immutable: published by one assignment to a volatile field and
    // read by the overlay at every frame. The overlay applies its own transparency (age, backdrop), so
    // only the RGB part of each colour is used.
    public sealed class LabelColors
    {
        // Defaults: accents for the dark spectrum plot, text and backdrop of the dark theme.
        public static readonly Color DefaultCW = Color.Orange;
        public static readonly Color DefaultSSB = Color.DeepSkyBlue;
        public static readonly Color DefaultDigital = Color.LimeGreen;
        public static readonly Color DefaultText = ThemeService.DarkTextColor;
        public static readonly Color DefaultBackdrop = ThemeService.DarkPanelColor;

        public LabelColors(Color cw, Color ssb, Color digital, Color text, Color backdrop)
        {
            CW = cw;
            SSB = ssb;
            Digital = digital;
            Text = text;
            Backdrop = backdrop;
        }

        public Color CW { get; }

        public Color SSB { get; }

        public Color Digital { get; }

        public Color Text { get; } // clusters, spots without a mode, the source credit

        public Color Backdrop { get; } // filled behind every label

        public static LabelColors Default => new LabelColors(DefaultCW, DefaultSSB, DefaultDigital, DefaultText, DefaultBackdrop);
    }
}
