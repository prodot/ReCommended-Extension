using System.Globalization;
using System.Text;
using ReCommendedExtension.Extensions.NumberInfos;

namespace ReCommendedExtension.Tests.Missing;

internal static class MissingHalfMethods
{
    extension(Half)
    {
        public static Half Epsilon => new(0x0001);

        public static Half PositiveInfinity => new(0x7C00);

        public static Half NegativeInfinity => new(0xFC00);

        public static Half NaN => new(0xFE00);

        public static Half MinValue => new(0xFBFF);

        public static Half MaxValue => new(0x7BFF);

        [Pure]
        public static Half Parse(string s) => Half.Parse(s, NumberStyles.Float | NumberStyles.AllowThousands, null);

        [Pure]
        public static Half Parse(string s, NumberStyles style) => Half.Parse(s, style, null);

        [Pure]
        public static Half Parse(string s, IFormatProvider? provider) => Half.Parse(s, NumberStyles.Float | NumberStyles.AllowThousands, provider);

        [Pure]
        public static Half Parse(string s, NumberStyles style, IFormatProvider? provider) => (Half)float.Parse(s, style, provider);

        [Pure]
        public static Half Parse(ReadOnlySpan<byte> utf8Text, IFormatProvider? provider)
            => Half.Parse(Encoding.UTF8.GetString([..utf8Text]), NumberStyles.Float | NumberStyles.AllowThousands, provider);

        [Pure]
        public static Half Parse(
            ReadOnlySpan<byte> utf8Text,
            NumberStyles style = NumberStyles.Float | NumberStyles.AllowThousands,
            IFormatProvider? provider = null)
            => Half.Parse(Encoding.UTF8.GetString([..utf8Text]), style, provider);

        [Pure]
        public static Half Parse(ReadOnlySpan<char> s, IFormatProvider? provider)
            => Half.Parse(s.ToString(), NumberStyles.Float | NumberStyles.AllowThousands, provider);

        [Pure]
        public static Half Parse(
            ReadOnlySpan<char> s,
            NumberStyles style = NumberStyles.Float | NumberStyles.AllowThousands,
            IFormatProvider? provider = null)
            => Half.Parse(s.ToString(), style, provider);

        [Pure]
        public static Half Round(Half x) => (Half)float.Round((float)x);

        [Pure]
        public static Half Round(Half x, [ValueRange(0, 6)] int digits) => (Half)float.Round((float)x, digits);

        [Pure]
        public static Half Round(Half x, MidpointRounding mode) => (Half)float.Round((float)x, mode);

        [Pure]
        public static Half Round(Half x, [ValueRange(0, 6)] int digits, MidpointRounding mode) => (Half)float.Round((float)x, digits, mode);

        [Pure]
        public static bool TryParse([NotNullWhen(true)] string? s, out Half result)
            => Half.TryParse(s, NumberStyles.Float | NumberStyles.AllowThousands, null, out result);

        [Pure]
        public static bool TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, out Half result)
            => Half.TryParse(s, NumberStyles.Float | NumberStyles.AllowThousands, provider, out result);

        [Pure]
        public static bool TryParse([NotNullWhen(true)] string? s, NumberStyles style, IFormatProvider? provider, out Half result)
        {
            if (float.TryParse(s, style, provider, out var value))
            {
                result = (Half)value;
                return true;
            }

            result = default;
            return false;
        }

        [Pure]
        public static bool TryParse(ReadOnlySpan<char> s, NumberStyles style, IFormatProvider? provider, out Half result)
            => Half.TryParse(s.ToString(), style, provider, out result);

        [Pure]
        public static bool TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, out Half result)
            => Half.TryParse(s.ToString(), NumberStyles.Float | NumberStyles.AllowThousands, provider, out result);

        [Pure]
        public static bool TryParse(ReadOnlySpan<char> s, out Half result) => Half.TryParse(s.ToString(), out result);

        [Pure]
        public static bool TryParse(ReadOnlySpan<byte> utf8Text, NumberStyles style, IFormatProvider? provider, out Half result)
            => Half.TryParse(Encoding.UTF8.GetString([..utf8Text]), style, provider, out result);

        [Pure]
        public static bool TryParse(ReadOnlySpan<byte> utf8Text, IFormatProvider? provider, out Half result)
            => Half.TryParse(Encoding.UTF8.GetString([..utf8Text]), NumberStyles.Float | NumberStyles.AllowThousands, provider, out result);

        [Pure]
        public static bool TryParse(ReadOnlySpan<byte> utf8Text, out Half result)
            => Half.TryParse(Encoding.UTF8.GetString([..utf8Text]), out result);
    }
}