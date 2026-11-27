using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Threading;

namespace SDRSharp.DXSpots
{
    // HamQTH DX cluster API v2 (https://www.hamqth.com/api/v2/spots), no login.
    // The caller keeps at least 15 s between two requests (HamQTH terms, DXSpotsProcessor).
    public sealed class HamQTHSpotSource : ISpotSource
    {
        private const string BaseUrl = "https://www.hamqth.com/api/v2/spots";
        private const int RequestTimeout = 20; // s, network timeout of one request

        private readonly HttpClient _client;

        public HamQTHSpotSource()
        {
            _client = new HttpClient();
            _client.Timeout = TimeSpan.FromSeconds(RequestTimeout);
            _client.DefaultRequestHeaders.UserAgent.ParseAdd("SDRSharp-DXSpots/1.0");
        }

        public string Credit => "Spots: HamQTH.com";

        public int Fetch(SpotQuery query, List<Spot> spots, CancellationToken token)
        {
            // The filter values come from fixed lists (band names, modes, continents): no escaping needed.
            var url = BaseUrl + "?limit=" + query.Limit + "&bands=" + query.Bands;
            if (query.SpotterContinent.Length > 0)
            {
                url += "&fromCont=" + query.SpotterContinent;
            }

            byte[] body;
            using (var request = new HttpRequestMessage(HttpMethod.Get, url))
            {
                using (var response = _client.Send(request, HttpCompletionOption.ResponseContentRead, token))
                {
                    response.EnsureSuccessStatusCode();
                    using (var stream = response.Content.ReadAsStream(token))
                    {
                        using (var memory = new MemoryStream())
                        {
                            stream.CopyTo(memory);
                            body = memory.ToArray();
                        }
                    }
                }
            }

            // Invalid UTF-8 sequences become U+FFFD here instead of failing the whole response.
            var json = Encoding.UTF8.GetString(body);
            return HamQTHParser.Parse(json, spots);
        }

        public void Dispose()
        {
            _client.Dispose();
        }
    }
}
