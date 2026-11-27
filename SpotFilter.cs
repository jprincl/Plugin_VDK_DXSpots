namespace SDRSharp.DXSpots
{
    // The user's band and mode selection, applied locally to the cached spots. Immutable: published by
    // one assignment to a volatile field, so a change shows on the next spectrum frame.
    public sealed class SpotFilter
    {
        private readonly string[] _bands;
        private readonly string[] _modes;

        public SpotFilter(string bands, string modes)
        {
            Bands = bands;
            Modes = modes;
            _bands = bands.Length > 0 ? bands.Split(',') : new string[0];
            _modes = modes.Length > 0 ? modes.Split(',') : new string[0];
            AllBands = bands == DXSpotsProcessor.AllBands;
            AllModes = modes == DXSpotsProcessor.AllModes;
        }

        public string Bands { get; } // comma-separated, empty = none selected

        public string Modes { get; } // comma-separated, empty = none selected

        // Every band selected: spots without a band are shown as well.
        public bool AllBands { get; }

        // Every mode selected: spots without a mode are shown as well.
        public bool AllModes { get; }

        public bool Accepts(SpotEntry entry)
        {
            return (AllBands || Contains(_bands, entry.Band)) && (AllModes || Contains(_modes, entry.Mode));
        }

        private static bool Contains(string[] items, string item)
        {
            for (var i = 0; i < items.Length; i++)
            {
                if (items[i] == item)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
