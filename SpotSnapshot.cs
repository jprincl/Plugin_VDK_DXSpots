using System;

namespace SDRSharp.DXSpots
{
    // One station after de-duplication: every spot of one call within the de-duplication distance.
    public sealed class SpotEntry
    {
        public string DXCall { get; set; }

        public long Frequency { get; set; } // Hz, of the latest spot

        public string Mode { get; set; } // of the latest spot that gives one, empty when none does

        public string Band { get; set; }

        public string Comment { get; set; } // of the latest spot

        public DateTime LastTime { get; set; } // UTC, of the latest spot

        public int SpotterCount { get; set; } // distinct spotters

        public bool IsSelfSpot { get; set; } // every spot of the entry was sent by the station itself

        public string Country { get; set; }

        public string Continent { get; set; }

        public bool LoTW { get; set; }

        public bool EQSL { get; set; }

        public SplitKind Split { get; set; }

        public long RxFrequency { get; set; } // Hz, 0 when unknown

        public string Awards { get; set; }
    }

    // DIGI stations inside one FT8 / FT4 segment, shown as one summary label.
    public sealed class DigitalGroup
    {
        public string Name { get; set; } // "FT8" or "FT4"

        public long DialFrequency { get; set; } // Hz

        public SpotEntry[] Entries { get; set; } // sorted by call

        public DateTime LastTime { get; set; } // UTC, of the latest spot in the group
    }

    // The result of one update, immutable once published (volatile field of DXSpotsProcessor).
    public sealed class SpotSnapshot
    {
        public SpotEntry[] Entries { get; set; } // shown one by one, sorted by frequency

        public DigitalGroup[] Groups { get; set; } // sorted by frequency

        public int CachedSpots { get; set; } // raw spots in the cache, before de-duplication

        public int SkippedRecords { get; set; } // records of the last response without call, frequency or time

        public DateTime UpdatedUtc { get; set; }

        public long Created { get; set; } // Environment.TickCount64, ms
    }
}
