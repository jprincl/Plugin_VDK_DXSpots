namespace SDRSharp.DXSpots
{
    // An FT8 / FT4 sub-band: the WSJT-X default dial frequency and the 3 kHz audio passband above it.
    public sealed class DigitalSegment
    {
        private const long Width = 3000; // Hz, USB audio passband above the dial frequency

        private static readonly DigitalSegment[] Segments = new DigitalSegment[]
        {
            new DigitalSegment("FT8", 1840000),
            new DigitalSegment("FT8", 3573000),
            new DigitalSegment("FT4", 3575000),
            new DigitalSegment("FT8", 5357000),
            new DigitalSegment("FT4", 7047500),
            new DigitalSegment("FT8", 7074000),
            new DigitalSegment("FT8", 10136000),
            new DigitalSegment("FT4", 10140000),
            new DigitalSegment("FT8", 14074000),
            new DigitalSegment("FT4", 14080000),
            new DigitalSegment("FT8", 18100000),
            new DigitalSegment("FT4", 18104000),
            new DigitalSegment("FT8", 21074000),
            new DigitalSegment("FT4", 21140000),
            new DigitalSegment("FT8", 24915000),
            new DigitalSegment("FT4", 24919000),
            new DigitalSegment("FT8", 28074000),
            new DigitalSegment("FT4", 28180000),
            new DigitalSegment("FT8", 50313000),
            new DigitalSegment("FT4", 50318000)
        };

        private DigitalSegment(string name, long dialFrequency)
        {
            Name = name;
            DialFrequency = dialFrequency;
        }

        public string Name { get; }

        public long DialFrequency { get; } // Hz

        // The first segment (in table order) whose passband holds the frequency, or null.
        // 80 m FT8 (3573-3576 kHz) and FT4 (3575-3578 kHz) overlap: 3575-3576 kHz counts as FT8.
        public static DigitalSegment Find(long frequency)
        {
            for (var i = 0; i < Segments.Length; i++)
            {
                var segment = Segments[i];
                if (frequency >= segment.DialFrequency && frequency <= segment.DialFrequency + Width)
                {
                    return segment;
                }
            }
            return null;
        }
    }
}
