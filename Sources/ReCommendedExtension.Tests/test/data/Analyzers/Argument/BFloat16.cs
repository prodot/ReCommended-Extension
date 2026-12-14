using System;
using System.Globalization;
using System.Numerics;

namespace Test
{
    public class Arguments
    {
        public void RedundantArgument(BFloat16 n, string s, ReadOnlySpan<char> s1, ReadOnlySpan<byte> utf8Text, NumberStyles style, IFormatProvider provider, out BFloat16 result)
        {
            var result11 = BFloat16.Parse(s, NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite | NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint | NumberStyles.AllowExponent | NumberStyles.AllowThousands);
            var result12 = BFloat16.Parse(s, null);
            var result13 = BFloat16.Parse(s, NumberStyles.Float | NumberStyles.AllowThousands, null);
            var result14 = BFloat16.Parse(s1, null);
            var result15 = BFloat16.Parse(utf8Text, null);

            var result21 = BFloat16.TryParse(s, null, out result);
            var result22 = BFloat16.TryParse(s1, null, out result);
            var result23 = BFloat16.TryParse(utf8Text, null, out result);
            var result24 = BFloat16.TryParse(s, NumberStyles.Float | NumberStyles.AllowThousands, provider, out result);
            var result25 = BFloat16.TryParse(s1, NumberStyles.Float | NumberStyles.AllowThousands, provider, out result);
            var result26 = BFloat16.TryParse(utf8Text, NumberStyles.Float | NumberStyles.AllowThousands, provider, out result);

            var result31 = BFloat16.Round(n, 0);
            var result32 = BFloat16.Round(n, MidpointRounding.ToEven);
            var result33 = BFloat16.Round(n, 0, MidpointRounding.ToEven);
        }

        public void NoDetection(BFloat16 n, string s, ReadOnlySpan<char> s1, ReadOnlySpan<byte> utf8Text, NumberStyles style, IFormatProvider provider, int digits, MidpointRounding rounding, out BFloat16 result)
        {
            var result11 = BFloat16.Parse(s, style);
            var result12 = BFloat16.Parse(s, provider);
            var result13 = BFloat16.Parse(s, style, provider);
            var result14 = BFloat16.Parse(s1, provider);
            var result15 = BFloat16.Parse(utf8Text, provider);

            var result21 = BFloat16.TryParse(s, provider, out result);
            var result22 = BFloat16.TryParse(s1, provider, out result);
            var result23 = BFloat16.TryParse(utf8Text, provider, out result);
            var result24 = BFloat16.TryParse(s, style, provider, out result);
            var result25 = BFloat16.TryParse(s1, style, provider, out result);
            var result26 = BFloat16.TryParse(utf8Text, style, provider, out result);

            var result31 = BFloat16.Round(n, digits);
            var result32 = BFloat16.Round(n, rounding);
            var result33 = BFloat16.Round(n, digits, rounding);
        }
    }
}