using System.Globalization;
using System.Text;
using ReCommendedExtension.Extensions.NumberInfos;

#if TARGET_32BIT
using NativeType = float;
#else
using NativeType = double;
#endif

namespace ReCommendedExtension.Tests.Missing;

internal static class MissingNFloatMethods
{
    extension(NFloat)
    {
        public static NFloat Epsilon => new(NativeType.Epsilon);

        public static NFloat PositiveInfinity => new(NativeType.PositiveInfinity);

        public static NFloat NegativeInfinity => new(NativeType.NegativeInfinity);

        public static NFloat NaN => new(NativeType.NaN);

        public static NFloat MinValue => new(NativeType.MinValue);

        public static NFloat MaxValue => new(NativeType.MaxValue);

        static int Size => sizeof(NativeType);

        [Pure]
        public static NFloat Parse(string s) => NFloat.Parse(s, NumberStyles.Float | NumberStyles.AllowThousands, null);

        [Pure]
        public static NFloat Parse(string s, NumberStyles style) => NFloat.Parse(s, style, null);

        [Pure]
        public static NFloat Parse(string s, IFormatProvider? provider)
            => NFloat.Parse(s, NumberStyles.Float | NumberStyles.AllowThousands, provider);

        [Pure]
        public static NFloat Parse(string s, NumberStyles style, IFormatProvider? provider) => new(NativeType.Parse(s, style, provider));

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

        [SuppressMessage("ReSharper", "UseSymbolAlias")]
        [Pure]
        public static NFloat Round(NFloat x)
            => NFloat.Size switch
            {
                sizeof(float) => float.Round((float)x),
                sizeof(double) => (NFloat)double.Round(x),

                _ => throw new NotSupportedException(),
            };

        [SuppressMessage("ReSharper", "UseSymbolAlias")]
        [Pure]
        public static NFloat Round(NFloat x, [ValueRange(0, 15)] int digits)
            => NFloat.Size switch
            {
                sizeof(float) => float.Round((float)x, digits),
                sizeof(double) => (NFloat)double.Round(x, digits),

                _ => throw new NotSupportedException(),
            };

        [SuppressMessage("ReSharper", "UseSymbolAlias")]
        [Pure]
        public static NFloat Round(NFloat x, MidpointRounding mode) => NFloat.Size switch
        {
            sizeof(float) => float.Round((float)x, mode),
            sizeof(double) => (NFloat)double.Round(x, mode),

            _ => throw new NotSupportedException(),
        };

        [SuppressMessage("ReSharper", "UseSymbolAlias")]
        [Pure]
        public static NFloat Round(NFloat x, [ValueRange(0, 15)] int digits, MidpointRounding mode)
            => NFloat.Size switch
            {
                sizeof(float) => float.Round((float)x, digits, mode),
                sizeof(double) => (NFloat)double.Round(x, digits, mode),

                _ => throw new NotSupportedException(),
            };

        [Pure]
        public static bool TryParse([NotNullWhen(true)] string? s, out NFloat result)
            => NFloat.TryParse(s, NumberStyles.Float | NumberStyles.AllowThousands, null, out result);

        [Pure]
        public static bool TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, out NFloat result)
            => NFloat.TryParse(s, NumberStyles.Float | NumberStyles.AllowThousands, provider, out result);

        [Pure]
        public static bool TryParse([NotNullWhen(true)] string? s, NumberStyles style, IFormatProvider? provider, out NFloat result)
        {
            if (NativeType.TryParse(s, style, provider, out var value))
            {
                result = new NFloat(value);
                return true;
            }

            result = default;
            return false;
        }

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