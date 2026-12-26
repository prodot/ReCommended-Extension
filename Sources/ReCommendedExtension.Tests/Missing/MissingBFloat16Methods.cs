using System.Globalization;
using System.Text;
using ReCommendedExtension.Extensions.NumberInfos;

namespace ReCommendedExtension.Tests.Missing;

internal static class MissingBFloat16Methods
{
    extension(BFloat16)
    {
        public static BFloat16 Epsilon => new(0x0001);

        public static BFloat16 PositiveInfinity => new(0x7F00);

        public static BFloat16 NegativeInfinity => new(0xFF80);

        public static BFloat16 NaN => new(0xFFC0);

        public static BFloat16 MinValue => new(0xFF7F);

        public static BFloat16 MaxValue => new(0x7F7F);

        [Pure]
        public static BFloat16 Parse(string s) => BFloat16.Parse(s, NumberStyles.Float | NumberStyles.AllowThousands, null);

        [Pure]
        public static BFloat16 Parse(string s, NumberStyles style) => BFloat16.Parse(s, style, null);

        [Pure]
        public static BFloat16 Parse(string s, IFormatProvider? provider)
            => BFloat16.Parse(s, NumberStyles.Float | NumberStyles.AllowThousands, provider);

        [Pure]
        public static BFloat16 Parse(string s, NumberStyles style, IFormatProvider? provider) => (BFloat16)float.Parse(s, style, provider);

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
        public static bool TryParse([NotNullWhen(true)] string? s, out BFloat16 result)
            => BFloat16.TryParse(s, NumberStyles.Float | NumberStyles.AllowThousands, null, out result);

        [Pure]
        public static bool TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, out BFloat16 result)
            => BFloat16.TryParse(s, NumberStyles.Float | NumberStyles.AllowThousands, provider, out result);

        [Pure]
        public static bool TryParse([NotNullWhen(true)] string? s, NumberStyles style, IFormatProvider? provider, out BFloat16 result)
        {
            if (float.TryParse(s, style, provider, out var value))
            {
                result = (BFloat16)value;
                return true;
            }

            result = default;
            return false;
        }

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