using System.Globalization;
using System.Text;
using ReCommendedExtension.Extensions.NumberInfos;

namespace ReCommendedExtension.Tests.Missing;

internal static class MissingNFloatMethods
{
    extension(NFloat)
    {
        [Pure]
        public static NFloat Parse(ReadOnlySpan<byte> utf8Text, IFormatProvider? provider)
            => NFloat.Parse(Encoding.UTF8.GetString([..utf8Text]), NumberStyles.Float | NumberStyles.AllowThousands, provider);

        [Pure]
        public static NFloat Parse(
            ReadOnlySpan<byte> utf8Text,
            NumberStyles style = NumberStyles.Float | NumberStyles.AllowThousands,
            IFormatProvider? provider = null)
            => NFloat.Parse(Encoding.UTF8.GetString([..utf8Text]), style, provider);

        [Pure]
        public static NFloat Parse(ReadOnlySpan<char> s, IFormatProvider? provider)
            => NFloat.Parse(s.ToString(), NumberStyles.Float | NumberStyles.AllowThousands, provider);

        [Pure]
        public static NFloat Parse(
            ReadOnlySpan<char> s,
            NumberStyles style = NumberStyles.Float | NumberStyles.AllowThousands,
            IFormatProvider? provider = null)
            => NFloat.Parse(s.ToString(), style, provider);

        [Pure]
        public static NFloat Round(NFloat x)
            => NFloat.Size switch
            {
                sizeof(float) => float.Round((float)x),
                sizeof(double) => (NFloat)double.Round(x),

                _ => throw new NotSupportedException(),
            };

        [Pure]
        public static NFloat Round(NFloat x, [ValueRange(0, 15)] int digits)
            => NFloat.Size switch
            {
                sizeof(float) => float.Round((float)x, digits),
                sizeof(double) => (NFloat)double.Round(x, digits),

                _ => throw new NotSupportedException(),
            };

        [Pure]
        public static NFloat Round(NFloat x, MidpointRounding mode) => NFloat.Size switch
        {
            sizeof(float) => float.Round((float)x, mode),
            sizeof(double) => (NFloat)double.Round(x, mode),

            _ => throw new NotSupportedException(),
        };

        [Pure]
        public static NFloat Round(NFloat x, [ValueRange(0, 15)] int digits, MidpointRounding mode)
            => NFloat.Size switch
            {
                sizeof(float) => float.Round((float)x, digits, mode),
                sizeof(double) => (NFloat)double.Round(x, digits, mode),

                _ => throw new NotSupportedException(),
            };

        [Pure]
        public static bool TryParse(ReadOnlySpan<char> s, NumberStyles style, IFormatProvider? provider, out NFloat result)
            => NFloat.TryParse(s.ToString(), style, provider, out result);

        [Pure]
        public static bool TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, out NFloat result)
            => NFloat.TryParse(s.ToString(), NumberStyles.Float | NumberStyles.AllowThousands, provider, out result);

        [Pure]
        public static bool TryParse(ReadOnlySpan<char> s, out NFloat result) => NFloat.TryParse(s.ToString(), out result);

        [Pure]
        public static bool TryParse(ReadOnlySpan<byte> utf8Text, NumberStyles style, IFormatProvider? provider, out NFloat result)
            => NFloat.TryParse(Encoding.UTF8.GetString([..utf8Text]), style, provider, out result);

        [Pure]
        public static bool TryParse(ReadOnlySpan<byte> utf8Text, IFormatProvider? provider, out NFloat result)
            => NFloat.TryParse(Encoding.UTF8.GetString([..utf8Text]), NumberStyles.Float | NumberStyles.AllowThousands, provider, out result);

        [Pure]
        public static bool TryParse(ReadOnlySpan<byte> utf8Text, out NFloat result)
            => NFloat.TryParse(Encoding.UTF8.GetString([..utf8Text]), out result);
    }
}