namespace SDRSharp.DXSpots
{
    // What a source is asked for, immutable: published to the worker by one assignment to a volatile field.
    public sealed class SpotQuery
    {
        public SpotQuery(string bands, string spotterContinent, int limit)
        {
            Bands = bands;
            SpotterContinent = spotterContinent;
            Limit = limit;
        }

        public string Bands { get; } // comma-separated band names ("160M,80M,...")

        public string SpotterContinent { get; } // "EU", ... , empty = every continent

        public int Limit { get; }
    }
}
