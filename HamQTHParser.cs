using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.Json;

namespace SDRSharp.DXSpots
{
    // Parses the HamQTH v2 response: { "spots": [ { spotter, dxcall, freq (kHz), band, mode, comment,
    // time (ISO 8601 UTC), dxcc, country, continent, lotw, eqsl } ] }.
    // A record without a call, a frequency or a time is skipped and counted; every other field is optional
    // and may be null or of another JSON type.
    public static class HamQTHParser
    {
        public static int Parse(string json, List<Spot> spots)
        {
            var skipped = 0;
            using (var document = JsonDocument.Parse(json))
            {
                var root = document.RootElement;
                JsonElement array;
                if (root.ValueKind != JsonValueKind.Object || !root.TryGetProperty("spots", out array) || array.ValueKind != JsonValueKind.Array)
                {
                    throw new FormatException("no \"spots\" array in the response");
                }

                foreach (var item in array.EnumerateArray())
                {
                    var spot = ParseSpot(item);
                    if (spot != null)
                    {
                        spots.Add(spot);
                    }
                    else
                    {
                        skipped++;
                    }
                }
            }
            return skipped;
        }

        private static Spot ParseSpot(JsonElement item)
        {
            if (item.ValueKind != JsonValueKind.Object)
            {
                return null;
            }

            var dxCall = Clean(GetString(item, "dxcall")).ToUpperInvariant();
            if (dxCall.Length == 0)
            {
                return null;
            }

            var frequencyKHz = GetDouble(item, "freq");
            if (!(frequencyKHz > 0))
            {
                return null;
            }

            DateTime time;
            if (!DateTime.TryParse(GetString(item, "time"), CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out time))
            {
                return null;
            }

            var spot = new Spot();
            spot.DXCall = dxCall;
            spot.Frequency = (long)Math.Round(frequencyKHz * 1000.0);
            spot.Time = time;
            spot.Spotter = Clean(GetString(item, "spotter")).ToUpperInvariant();
            spot.Band = Clean(GetString(item, "band")).ToUpperInvariant();
            spot.Mode = Clean(GetString(item, "mode")).ToUpperInvariant();
            spot.Comment = Clean(GetString(item, "comment"));
            spot.Country = Clean(GetString(item, "country"));
            spot.Continent = Clean(GetString(item, "continent")).ToUpperInvariant();
            spot.LoTW = GetBoolean(item, "lotw");
            spot.EQSL = GetBoolean(item, "eqsl");
            return spot;
        }

        private static string GetString(JsonElement item, string name)
        {
            JsonElement value;
            if (item.TryGetProperty(name, out value) && value.ValueKind == JsonValueKind.String)
            {
                return value.GetString();
            }
            return string.Empty;
        }

        private static double GetDouble(JsonElement item, string name)
        {
            JsonElement value;
            double result;
            if (!item.TryGetProperty(name, out value))
            {
                return double.NaN;
            }
            if (value.ValueKind == JsonValueKind.Number && value.TryGetDouble(out result))
            {
                return result;
            }
            if (value.ValueKind == JsonValueKind.String && double.TryParse(value.GetString(), NumberStyles.Float, CultureInfo.InvariantCulture, out result))
            {
                return result;
            }
            return double.NaN;
        }

        private static bool GetBoolean(JsonElement item, string name)
        {
            JsonElement value;
            return item.TryGetProperty(name, out value) && value.ValueKind == JsonValueKind.True;
        }

        // Control characters become spaces and undecodable bytes (U+FFFD) become '?', so a damaged
        // comment still displays on one line.
        private static string Clean(string text)
        {
            if (text == null)
            {
                return string.Empty;
            }
            var builder = new StringBuilder(text.Length);
            for (var i = 0; i < text.Length; i++)
            {
                var c = text[i];
                if (c == '�')
                {
                    builder.Append('?');
                }
                else if (char.IsControl(c))
                {
                    builder.Append(' ');
                }
                else
                {
                    builder.Append(c);
                }
            }
            return builder.ToString().Trim();
        }
    }
}
