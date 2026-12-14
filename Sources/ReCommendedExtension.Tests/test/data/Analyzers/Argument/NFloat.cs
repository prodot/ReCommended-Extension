using System;
using System.Globalization;
using System.Runtime.InteropServices;

namespace Test
{
    public class Arguments
    {
        public void RedundantArgument(NFloat n, string s, ReadOnlySpan<char> s1, ReadOnlySpan<byte> utf8Text, NumberStyles style, IFormatProvider provider, out NFloat result)
        {
            var result11 = NFloat.Parse(s, NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite | NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint | NumberStyles.AllowExponent | NumberStyles.AllowThousands);
            var result12 = NFloat.Parse(s, null);
            var result13 = NFloat.Parse(s, NumberStyles.Float | NumberStyles.AllowThousands, null);
            var result14 = NFloat.Parse(s1, null);
            var result15 = NFloat.Parse(utf8Text, null);

            var result21 = NFloat.TryParse(s, null, out result);
            var result22 = NFloat.TryParse(s1, null, out result);
            var result23 = NFloat.TryParse(utf8Text, null, out result);
            var result24 = NFloat.TryParse(s, NumberStyles.Float | NumberStyles.AllowThousands, provider, out result);
            var result25 = NFloat.TryParse(s1, NumberStyles.Float | NumberStyles.AllowThousands, provider, out result);
            var result26 = NFloat.TryParse(utf8Text, NumberStyles.Float | NumberStyles.AllowThousands, provider, out result);

            var result31 = NFloat.Round(n, 0);
            var result32 = NFloat.Round(n, MidpointRounding.ToEven);
            var result33 = NFloat.Round(n, 0, MidpointRounding.ToEven);
        }

        public void NoDetection(NFloat n, string s, ReadOnlySpan<char> s1, ReadOnlySpan<byte> utf8Text, NumberStyles style, IFormatProvider provider, int digits, MidpointRounding rounding, out NFloat result)
        {
            var result11 = NFloat.Parse(s, style);
            var result12 = NFloat.Parse(s, provider);
            var result13 = NFloat.Parse(s, style, provider);
            var result14 = NFloat.Parse(s1, provider);
            var result15 = NFloat.Parse(utf8Text, provider);

            var result21 = NFloat.TryParse(s, provider, out result);
            var result22 = NFloat.TryParse(s1, provider, out result);
            var result23 = NFloat.TryParse(utf8Text, provider, out result);
            var result24 = NFloat.TryParse(s, style, provider, out result);
            var result25 = NFloat.TryParse(s1, style, provider, out result);
            var result26 = NFloat.TryParse(utf8Text, style, provider, out result);

            var result31 = NFloat.Round(n, digits);
            var result32 = NFloat.Round(n, rounding);
            var result33 = NFloat.Round(n, digits, rounding);
        }
    }
}