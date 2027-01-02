using System.Globalization;
using System.Text;
using ReCommendedExtension.Extensions.NumberInfos;

namespace ReCommendedExtension.Tests.Missing;

internal static class MissingBFloat16Methods
{
    extension(BFloat16 bFloat16)
    {
        public static BFloat16 Epsilon => new(0x0001);

        public static BFloat16 PositiveInfinity => new(0x7F80);

        public static BFloat16 NegativeInfinity => new(0xFF80);

        public static BFloat16 NaN => new(0xFFC0);

        public static BFloat16 MinValue => new(0xFF7F);

        public static BFloat16 MaxValue => new(0x7F7F);

        [Pure]
        static float ToSingle(BFloat16 value)
        {
            value.Deconstruct(out var bits);

            var floatBits = (uint)bits << 16;

            return BitConverter.ToSingle(BitConverter.GetBytes(floatBits), 0);
        }

        [Pure]
        public static BFloat16 FromSingle(float value)
        {
            var bits = BitConverter.ToUInt32(BitConverter.GetBytes(value), 0);

            var exponent = bits & 0x7F800000;
            var fraction = bits & 0x007FFFFF;

            if (exponent == 0x7F800000)
            {
                if (fraction == 0)
                {
                    return new BFloat16((ushort)(bits >> 16));
                }

                // preserve the available NaN payload and quiet the NaN
                return new BFloat16((ushort)(bits >> 16 | 0x0040));
            }

            // round to nearest, ties to even
            var upper = bits >> 16;
            var lower = bits & 0xFFFF;

            if (lower > 0x8000 || lower == 0x8000 && (upper & 1) != 0)
            {
                upper++;
            }

            return new BFloat16((ushort)upper);
        }

        [Pure]
        public static BFloat16 Parse(string s) => BFloat16.Parse(s, NumberStyles.Float | NumberStyles.AllowThousands, null);

        [Pure]
        public static BFloat16 Parse(string s, NumberStyles style) => BFloat16.Parse(s, style, null);

        [Pure]
        public static BFloat16 Parse(string s, IFormatProvider? provider)
            => BFloat16.Parse(s, NumberStyles.Float | NumberStyles.AllowThousands, provider);

        [Pure]
        public static BFloat16 Parse(string s, NumberStyles style, IFormatProvider? provider)
            => BFloat16.FromSingle((float)double.Parse(s, style, provider));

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
        public static BFloat16 Round(BFloat16 x) => BFloat16.Round(x, 0, MidpointRounding.ToEven);

        [Pure]
        public static BFloat16 Round(BFloat16 x, [ValueRange(0, 6)] int digits) => BFloat16.Round(x, digits, MidpointRounding.ToEven);

        [Pure]
        public static BFloat16 Round(BFloat16 x, MidpointRounding mode) => BFloat16.Round(x, 0, mode);

        [Pure]
        public static BFloat16 Round(BFloat16 x, [ValueRange(0, 6)] int digits, MidpointRounding mode)
        {
            if (digits is < 0 or > 15)
            {
                throw new ArgumentOutOfRangeException(nameof(digits));
            }

            if ((int)mode is < 0 or > 4)
            {
                throw new ArgumentException("Invalid midpoint rounding mode.", nameof(mode));
            }

            var value = BFloat16.ToSingle(x);

            if (value is float.NaN || float.IsInfinity(value))
            {
                return x;
            }

            double rounded;

            if (mode is MidpointRounding.ToEven or MidpointRounding.AwayFromZero)
            {
                rounded = Math.Round(value, digits, mode);
            }
            else
            {
                var scale = Math.Pow(10, digits);
                var scaled = value * scale;

                rounded = (int)mode switch
                {
                    2 => // ToZero
                        Math.Truncate(scaled) / scale,
                    3 => // ToNegativeInfinity
                        Math.Floor(scaled) / scale,
                    4 => // ToPositiveInfinity
                        Math.Ceiling(scaled) / scale,

                    _ => throw new ArgumentException("Invalid midpoint rounding mode.", nameof(mode)),
                };
            }

            return BFloat16.FromSingle((float)rounded);
        }

        [Pure]
        public static bool TryParse([NotNullWhen(true)] string? s, out BFloat16 result)
            => BFloat16.TryParse(s, NumberStyles.Float | NumberStyles.AllowThousands, null, out result);

        [Pure]
        public static bool TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, out BFloat16 result)
            => BFloat16.TryParse(s, NumberStyles.Float | NumberStyles.AllowThousands, provider, out result);

        [Pure]
        public static bool TryParse([NotNullWhen(true)] string? s, NumberStyles style, IFormatProvider? provider, out BFloat16 result)
        {
            if (double.TryParse(s, style, provider, out var value))
            {
                result = BFloat16.FromSingle((float)value);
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

        [Pure]
        public string ToString(string? format, IFormatProvider? provider)
        {
            var value = BFloat16.ToSingle(bFloat16);

            if (format is null or "" or "G" or "g" or "R" or "r")
            {
                return value.ToString("G9", provider);
            }

            return value.ToString(format, provider);
        }
    }
}