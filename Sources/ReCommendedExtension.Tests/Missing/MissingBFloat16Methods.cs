using System.Globalization;
using System.Text;
using ReCommendedExtension.Extensions.NumberInfos;

namespace ReCommendedExtension.Tests.Missing;

internal static class MissingBFloat16Methods
{
    extension(BFloat16)
    {
        [Pure]
        public static BFloat16 Parse(ReadOnlySpan<byte> utf8Text, IFormatProvider? provider)
            => BFloat16.Parse(Encoding.UTF8.GetString([..utf8Text]), NumberStyles.Float | NumberStyles.AllowThousands, provider);

        [Pure]
        public static BFloat16 Parse(
            ReadOnlySpan<byte> utf8Text,
            NumberStyles style = NumberStyles.Float | NumberStyles.AllowThousands,
            IFormatProvider? provider = null)
            => BFloat16.Parse(Encoding.UTF8.GetString([..utf8Text]), style, provider);

        [Pure]
        public static BFloat16 Parse(ReadOnlySpan<char> s, IFormatProvider? provider)
            => BFloat16.Parse(s.ToString(), NumberStyles.Float | NumberStyles.AllowThousands, provider);

        [Pure]
        public static BFloat16 Parse(
            ReadOnlySpan<char> s,
            NumberStyles style = NumberStyles.Float | NumberStyles.AllowThousands,
            IFormatProvider? provider = null)
            => BFloat16.Parse(s.ToString(), style, provider);

        [Pure]
        public static BFloat16 Round(BFloat16 x) => (BFloat16)float.Round((float)x);

        [Pure]
        public static BFloat16 Round(BFloat16 x, [ValueRange(0, 6)] int digits) => (BFloat16)float.Round((float)x, digits);

        [Pure]
        public static BFloat16 Round(BFloat16 x, MidpointRounding mode) => (BFloat16)float.Round((float)x, mode);

        [Pure]
        public static BFloat16 Round(BFloat16 x, [ValueRange(0, 6)] int digits, MidpointRounding mode)
            => (BFloat16)float.Round((float)x, digits, mode);

        [Pure]
        public static bool TryParse(ReadOnlySpan<char> s, NumberStyles style, IFormatProvider? provider, out BFloat16 result)
            => BFloat16.TryParse(s.ToString(), style, provider, out result);

        [Pure]
        public static bool TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, out BFloat16 result)
            => BFloat16.TryParse(s.ToString(), NumberStyles.Float | NumberStyles.AllowThousands, provider, out result);

        [Pure]
        public static bool TryParse(ReadOnlySpan<char> s, out BFloat16 result) => BFloat16.TryParse(s.ToString(), out result);

        [Pure]
        public static bool TryParse(ReadOnlySpan<byte> utf8Text, NumberStyles style, IFormatProvider? provider, out BFloat16 result)
            => BFloat16.TryParse(Encoding.UTF8.GetString([..utf8Text]), style, provider, out result);

        [Pure]
        public static bool TryParse(ReadOnlySpan<byte> utf8Text, IFormatProvider? provider, out BFloat16 result)
            => BFloat16.TryParse(Encoding.UTF8.GetString([..utf8Text]), NumberStyles.Float | NumberStyles.AllowThousands, provider, out result);

        [Pure]
        public static bool TryParse(ReadOnlySpan<byte> utf8Text, out BFloat16 result)
            => BFloat16.TryParse(Encoding.UTF8.GetString([..utf8Text]), out result);
    }
}