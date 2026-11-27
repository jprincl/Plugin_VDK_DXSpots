using System;

namespace SDRSharp.DXSpots
{
    // One spot as delivered by a source, already cleaned (upper-case calls, no control characters).
    public sealed class Spot
    {
        public string Spotter { get; set; }

        public string DXCall { get; set; }

        public long Frequency { get; set; } // Hz

        public string Band { get; set; }

        public string Mode { get; set; } // "CW", "SSB", "DIGI", or empty when the source gives none

        public string Comment { get; set; }

        public DateTime Time { get; set; } // UTC

        public string Country { get; set; }

        public string Continent { get; set; }

        public bool LoTW { get; set; }

        public bool EQSL { get; set; }
    }
}
