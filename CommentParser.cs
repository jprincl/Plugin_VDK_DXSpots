using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace SDRSharp.DXSpots
{
    public enum SplitKind
    {
        None,
        Up,
        Down
    }

    // What the comment of a spot tells: split operation and award references.
    public sealed class CommentInfo
    {
        public SplitKind Split { get; set; }

        public long RxFrequency { get; set; } // Hz, 0 when the comment gives no offset ("up" alone)

        public string Awards { get; set; } // "POTA FI-0824, WWFF OKFF-1234", empty when none
    }

    public static class CommentParser
    {
        private const RegexOptions Options = RegexOptions.IgnoreCase | RegexOptions.CultureInvariant;
        private const double MaxSplitOffset = 99.999; // kHz, larger numbers are not read as an offset

        // "UP 5", "UP5", "UP 1.5", "DN 2", "DOWN 3". DN and DOWN need a space before the number so that a
        // locator such as DN40 is not read as a split.
        private static readonly Regex SplitOffsetRegex = new Regex(@"\b(?:(?<up>UP)\s*|(?<dn>DN|DOWN)\s+)(?<n>\d{1,2}(?:[.,]\d{1,3})?)(?![\w.,])", Options);
        private static readonly Regex SplitUpRegex = new Regex(@"\bUP\b", Options);

        private static readonly Regex PotaKeywordRegex = new Regex(@"\bPOTA\b", Options);
        private static readonly Regex PotaReferenceRegex = new Regex(@"\b[A-Z0-9]{1,3}-\d{4,5}\b", Options); // POTA park, e.g. FI-0824
        private static readonly Regex SotaKeywordRegex = new Regex(@"\bSOTA\b", Options);
        private static readonly Regex SotaReferenceRegex = new Regex(@"\b[A-Z0-9]{1,4}/[A-Z0-9]{2}-\d{3}\b", Options); // SOTA summit, e.g. OK/US-012
        private static readonly Regex WwffKeywordRegex = new Regex(@"\bWWFF\b", Options);
        private static readonly Regex WwffReferenceRegex = new Regex(@"\b[A-Z0-9]{0,3}FF-\d{4}\b", Options); // WWFF area, e.g. OKFF-1234
        private static readonly Regex IotaKeywordRegex = new Regex(@"\bIOTA\b", Options);
        private static readonly Regex IotaReferenceRegex = new Regex(@"\b(?:AF|AN|AS|EU|NA|OC|SA)-\d{3}\b", Options); // IOTA group, e.g. EU-005

        public static CommentInfo Parse(string comment, long frequency)
        {
            var info = new CommentInfo();
            info.Awards = string.Empty;
            if (string.IsNullOrEmpty(comment))
            {
                return info;
            }

            ParseSplit(comment, frequency, info);

            var awards = new StringBuilder();
            AddPota(comment, awards);
            AddAward(comment, "SOTA", SotaKeywordRegex, SotaReferenceRegex, awards);
            AddAward(comment, "WWFF", WwffKeywordRegex, WwffReferenceRegex, awards);
            AddAward(comment, "IOTA", IotaKeywordRegex, IotaReferenceRegex, awards);
            info.Awards = awards.ToString();
            return info;
        }

        private static void ParseSplit(string comment, long frequency, CommentInfo info)
        {
            var match = SplitOffsetRegex.Match(comment);
            if (match.Success)
            {
                double offset;
                if (double.TryParse(match.Groups["n"].Value.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out offset) && offset > 0 && offset <= MaxSplitOffset)
                {
                    var up = match.Groups["up"].Success;
                    info.Split = up ? SplitKind.Up : SplitKind.Down;
                    info.RxFrequency = frequency + (long)System.Math.Round((up ? offset : -offset) * 1000.0);
                    return;
                }
            }
            if (SplitUpRegex.IsMatch(comment))
            {
                info.Split = SplitKind.Up;
            }
        }

        // The POTA reference pattern also matches other programmes' references (DME-28101), so it is
        // read only when the comment names POTA. WWFF references (OKFF-1234) are excluded here.
        private static void AddPota(string comment, StringBuilder awards)
        {
            if (!PotaKeywordRegex.IsMatch(comment))
            {
                return;
            }
            var references = new StringBuilder();
            foreach (Match match in PotaReferenceRegex.Matches(comment))
            {
                if (!WwffReferenceRegex.IsMatch(match.Value))
                {
                    AppendReference(references, match.Value);
                }
            }
            AppendAward(awards, "POTA", references.ToString());
        }

        private static void AddAward(string comment, string name, Regex keywordRegex, Regex referenceRegex, StringBuilder awards)
        {
            var references = new StringBuilder();
            foreach (Match match in referenceRegex.Matches(comment))
            {
                AppendReference(references, match.Value);
            }
            if (references.Length > 0 || keywordRegex.IsMatch(comment))
            {
                AppendAward(awards, name, references.ToString());
            }
        }

        private static void AppendReference(StringBuilder references, string reference)
        {
            var upper = reference.ToUpperInvariant();
            if (references.ToString().Contains(upper))
            {
                return;
            }
            if (references.Length > 0)
            {
                references.Append(' ');
            }
            references.Append(upper);
        }

        private static void AppendAward(StringBuilder awards, string name, string references)
        {
            if (awards.Length > 0)
            {
                awards.Append(", ");
            }
            awards.Append(name);
            if (references.Length > 0)
            {
                awards.Append(' ');
                awards.Append(references);
            }
        }
    }
}
