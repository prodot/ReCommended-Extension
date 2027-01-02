using System.Globalization;
using System.Text;
using ReCommendedExtension.Extensions.NumberInfos;

namespace ReCommendedExtension.Tests.Missing;

internal static class MissingHalfMethods
{
    extension(Half half)
    {
        public static Half Epsilon => new(0x0001);

        public static Half PositiveInfinity => new(0x7C00);

        public static Half NegativeInfinity => new(0xFC00);

        public static Half NaN => new(0xFE00);

        public static Half MinValue => new(0xFBFF);

        public static Half MaxValue => new(0x7BFF);

        [Pure]
        static float ToSingle(Half value)
        {
            value.Deconstruct(out var bits);

            var sign = (uint)(bits & 0x8000) << 16;
            var exponent = (uint)(bits >> 10) & 0x1F;
            var mantissa = (uint)bits & 0x03FF;

            uint resultBits;

            switch (exponent)
            {
                case 0 when mantissa == 0: resultBits = sign; break;

                case 0:
                {
                    var e = -14;

                    while ((mantissa & 0x0400) == 0)
                    {
                        mantissa <<= 1;
                        e--;
                    }

                    mantissa &= 0x03FF;

                    resultBits = sign | (uint)(e + 127) << 23 | mantissa << 13;
                    break;
                }

                case 0x1F: resultBits = sign | 0x7F800000 | mantissa << 13; break;

                default: resultBits = sign | (exponent + 112) << 23 | mantissa << 13; break;
            }

            return BitConverter.ToSingle(BitConverter.GetBytes(resultBits), 0);
        }

        [Pure]
        public static Half FromSingle(float value)
        {
            var bits = BitConverter.ToUInt32(BitConverter.GetBytes(value), 0);

            var sign = bits >> 16 & 0x8000;
            var exponent = (int)(bits >> 23 & 0xFF);
            var mantissa = bits & 0x007FFFFF;

            if (exponent == 0xFF)
            {
                if (mantissa == 0)
                {
                    return new Half((ushort)(sign | 0x7C00));
                }

                // preserve the available NaN payload and quiet the NaN
                var payload = mantissa >> 13 | 0x0200;

                return new Half((ushort)(sign | 0x7C00 | payload));
            }

            // all float subnormals are too small for Half
            if (exponent == 0)
            {
                return new Half((ushort)sign);
            }

            var halfExponent = exponent - 127 + 15;

            if (halfExponent >= 31)
            {
                return new Half((ushort)(sign | 0x7C00));
            }

            var significand = mantissa | 0x00800000;

            if (halfExponent <= 0)
            {
                var shift = 14 - halfExponent;

                if (shift > 24)
                {
                    return new Half((ushort)sign);
                }

                var rounded = Half.RoundToEven(significand, shift);

                return new Half((ushort)(sign | rounded));
            }

            var roundedSignificand = Half.RoundToEven(significand, 13);

            if (roundedSignificand == 0x0800)
            {
                halfExponent++;
                roundedSignificand = 0x0400;
            }

            if (halfExponent >= 31)
            {
                return new Half((ushort)(sign | 0x7C00));
            }

            return new Half((ushort)(sign | (uint)halfExponent << 10 | roundedSignificand & 0x03FF));
        }

        [Pure]
        public static Half Parse(string s) => Half.Parse(s, NumberStyles.Float | NumberStyles.AllowThousands, null);

        [Pure]
        public static Half Parse(string s, NumberStyles style) => Half.Parse(s, style, null);

        [Pure]
        public static Half Parse(string s, IFormatProvider? provider) => Half.Parse(s, NumberStyles.Float | NumberStyles.AllowThousands, provider);

        [Pure]
        public static Half Parse(string s, NumberStyles style, IFormatProvider? provider) => Half.FromSingle(float.Parse(s, style, provider));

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
        static uint RoundToEven(uint value, int shift)
        {
            var truncated = value >> shift;
            var remainder = value & (1U << shift) - 1;
            var halfway = 1U << (shift - 1);

            if (remainder > halfway || remainder == halfway && (truncated & 1) != 0)
            {
                truncated++;
            }

            return truncated;
        }

        [Pure]
        public static Half Round(Half x) => Half.Round(x, 0, MidpointRounding.ToEven);

        [Pure]
        public static Half Round(Half x, [ValueRange(0, 6)] int digits) => Half.Round(x, digits, MidpointRounding.ToEven);

        [Pure]
        public static Half Round(Half x, MidpointRounding mode) => Half.Round(x, 0, mode);

        [Pure]
        public static Half Round(Half x, [ValueRange(0, 6)] int digits, MidpointRounding mode)
        {
            if (digits is < 0 or > 15)
            {
                throw new ArgumentOutOfRangeException(nameof(digits));
            }

            var value = Half.ToSingle(x);

            if (value is float.NaN || float.IsInfinity(value))
            {
                return x;
            }

            var rounded = Math.Round(value, digits, mode);

            return Half.FromSingle((float)rounded);
        }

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
                result = Half.FromSingle(value);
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
        public static bool TryParse(ReadOnlySpan<byte> utf8Text, out Half result) => Half.TryParse(Encoding.UTF8.GetString([..utf8Text]), out result);

        [Pure]
        public string ToString(string? format, IFormatProvider? provider)
        {
            var value = Half.ToSingle(half);

            if (format is null or "" or "G" or "g" or "R" or "r")
            {
                return value.ToString("G5", provider);
            }

            return value.ToString(format, provider);
        }
    }
}