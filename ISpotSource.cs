using System;
using System.Collections.Generic;
using System.Threading;

namespace SDRSharp.DXSpots
{
    // A provider of spots, called by the processor's worker thread.
    // Fetch appends the spots available now to spots and returns the number of records it had to skip.
    // A polled service (HamQTH) requests them; a stream source (telnet cluster, RBN) would return what it
    // received since the previous call. Network failures are thrown (HttpRequestException, IOException,
    // OperationCanceledException), a response that cannot be read throws JsonException or FormatException.
    public interface ISpotSource : IDisposable
    {
        string Credit { get; }

        int Fetch(SpotQuery query, List<Spot> spots, CancellationToken token);
    }
}
