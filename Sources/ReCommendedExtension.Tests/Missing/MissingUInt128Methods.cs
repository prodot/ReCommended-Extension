using System.Globalization;
using System.Numerics;
using System.Text;
using ReCommendedExtension.Extensions.NumberInfos;

namespace ReCommendedExtension.Tests.Missing;

internal static class MissingUInt128Methods
{
    extension(UInt128 uInt128)
    {
        static UInt128 FromBigInteger(BigInteger value)
        {
            if (value < 0 || value > UInt128.MaxValue.ToBigInteger())
            {
                throw new OverflowException();
            }

            var lower = (ulong)(value & ulong.MaxValue);
            var upper = (ulong)(value >> 64 & ulong.MaxValue);

            return new UInt128(upper, lower);
        }

        public static bool operator <=(UInt128 x, UInt128 y) => !(x > y);

        public static bool operator >=(UInt128 x, UInt128 y) => !(x < y);

        public static UInt128 operator |(UInt128 x, UInt128 y)
        {
            var (xUpper, xLower) = x;
            var (yUpper, yLower) = y;

            return new UInt128(xUpper | yUpper, xLower | yLower);
        }

        public static UInt128 operator <<(UInt128 value, int shiftAmount)
        {
            shiftAmount &= 0x7F;

            if (shiftAmount == 0)
            {
                return value;
            }

            var (upper, lower) = value;

            if (shiftAmount < 0x40)
            {
                return new UInt128(upper << shiftAmount | lower >> (0x40 - shiftAmount), lower << shiftAmount);
            }

            return new UInt128(lower << (shiftAmount - 0x40), 0);
        }

        public static UInt128 operator >>>(UInt128 value, int shiftAmount)
        {
            shiftAmount &= 0x7F;

            if (shiftAmount == 0)
            {
                return value;
            }

            var (upper, lower) = value;

            if (shiftAmount < 0x40)
            {
                return new UInt128(upper >> shiftAmount, lower >> shiftAmount | upper << (0x40 - shiftAmount));
            }

            return new UInt128(0, upper >> (shiftAmount - 0x40));
        }

        [Pure]
        public static UInt128 Clamp(UInt128 value, UInt128 min, UInt128 max)
        {
            if (min > max)
            {
                throw new ArgumentException($"'{min}' cannot be greater than {max}.");
            }

            if (value < min)
            {
                return min;
            }

            if (value > max)
            {
                return max;
            }

            return value;
        }

        [Pure]
        public static UInt128 Max(UInt128 x, UInt128 y) => x > y ? x : y;

        [Pure]
        public static UInt128 Min(UInt128 x, UInt128 y) => x < y ? x : y;

        [Pure]
        public static (UInt128 Quotient, UInt128 Remainder) DivRem(UInt128 left, UInt128 right)
        {
            var dividend = left.ToBigInteger();
            var divisor = right.ToBigInteger();

            if (divisor.IsZero)
            {
                throw new DivideByZeroException();
            }

            var quotient = BigInteger.DivRem(dividend, divisor, out var remainder);

            return (UInt128.FromBigInteger(quotient), UInt128.FromBigInteger(remainder));
        }

        [Pure]
        public static UInt128 RotateLeft(UInt128 value, int rotateAmount)
        {
            rotateAmount &= 127;

            return value << rotateAmount | value >>> (128 - rotateAmount);
        }

        [Pure]
        public static UInt128 RotateRight(UInt128 value, int rotateAmount)
        {
            rotateAmount &= 127;

            return value >>> rotateAmount | value << (128 - rotateAmount);
        }

        [Pure]
        public static UInt128 Parse(string s) => UInt128.Parse(s, NumberStyles.Integer, provider: null);

        [Pure]
        public static UInt128 Parse(string s, NumberStyles style) => UInt128.Parse(s, style, provider: null);

        [Pure]
        public static UInt128 Parse(string s, IFormatProvider? provider) => UInt128.Parse(s, NumberStyles.Integer, provider);

        [Pure]
        public static UInt128 Parse(string s, NumberStyles style, IFormatProvider? provider)
        {
            var value = BigInteger.Parse(s, style, provider);

            if ((style & NumberStyles.AllowHexSpecifier) != 0)
            {
                // BigInteger interprets hexadecimal input as signed. Reparse with a leading zero to obtain the unsigned value.
                value = BigInteger.Parse("0" + s.Trim(), NumberStyles.AllowHexSpecifier, NumberFormatInfo.InvariantInfo);
            }

            return UInt128.FromBigInteger(value);
        }

        [Pure]
        public static UInt128 Parse(ReadOnlySpan<byte> utf8Text, IFormatProvider? provider)
            => UInt128.Parse(Encoding.UTF8.GetString([..utf8Text]), NumberStyles.Integer, provider);

        [Pure]
        public static UInt128 Parse(ReadOnlySpan<byte> utf8Text, NumberStyles style = NumberStyles.Integer, IFormatProvider? provider = null)
            => UInt128.Parse(Encoding.UTF8.GetString([..utf8Text]), style, provider);

        [Pure]
        public static UInt128 Parse(ReadOnlySpan<char> s, IFormatProvider? provider) => UInt128.Parse(s.ToString(), NumberStyles.Integer, provider);

        [Pure]
        public static UInt128 Parse(ReadOnlySpan<char> s, NumberStyles style = NumberStyles.Integer, IFormatProvider? provider = null)
            => UInt128.Parse(s.ToString(), style, provider);

        [Pure]
        public static bool TryParse([NotNullWhen(true)] string? s, out UInt128 result) => UInt128.TryParse(s, NumberStyles.Integer, null, out result);

        [Pure]
        public static bool TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, out UInt128 result)
            => UInt128.TryParse(s, NumberStyles.Integer, provider, out result);

        [Pure]
        public static bool TryParse([NotNullWhen(true)] string? s, NumberStyles style, IFormatProvider? provider, out UInt128 result)
        {
            // validate NumberStyles even when s is null
            BigInteger.TryParse("0", style, provider, out _);

            if (s == null)
            {
                result = default;
                return false;
            }

            try
            {
                result = UInt128.Parse(s, style, provider);
                return true;
            }
            catch (FormatException)
            {
                result = default;
                return false;
            }
            catch (OverflowException)
            {
                result = default;
                return false;
            }
        }

        [Pure]
        public static bool TryParse(ReadOnlySpan<char> s, NumberStyles style, IFormatProvider? provider, out UInt128 result)
            => UInt128.TryParse(s.ToString(), style, provider, out result);

        [Pure]
        public static bool TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, out UInt128 result)
            => UInt128.TryParse(s.ToString(), NumberStyles.Number, provider, out result);

        [Pure]
        public static bool TryParse(ReadOnlySpan<char> s, out UInt128 result) => UInt128.TryParse(s.ToString(), out result);

        [Pure]
        public static bool TryParse(ReadOnlySpan<byte> utf8Text, NumberStyles style, IFormatProvider? provider, out UInt128 result)
            => UInt128.TryParse(Encoding.UTF8.GetString([..utf8Text]), style, provider, out result);

        [Pure]
        public static bool TryParse(ReadOnlySpan<byte> utf8Text, IFormatProvider? provider, out UInt128 result)
            => UInt128.TryParse(Encoding.UTF8.GetString([..utf8Text]), NumberStyles.Number, provider, out result);

        [Pure]
        public static bool TryParse(ReadOnlySpan<byte> utf8Text, out UInt128 result)
            => UInt128.TryParse(Encoding.UTF8.GetString([..utf8Text]), out result);

        [Pure]
        public string ToString(string? format, IFormatProvider? provider)
        {
            var (upper, lower) = uInt128;

            var value = (BigInteger)upper << 64 | lower;

            switch (format)
            {
                case ['G' or 'g', .. var precisionSpecifier] when precisionSpecifier == "" || int.TryParse(precisionSpecifier, out _):
                    return value.ToString("D", provider);

                case ['X' or 'x', .. var precisionSpecifier]:
                {
                    var precision = 0;

                    if (precisionSpecifier != "" && !int.TryParse(precisionSpecifier, out precision) || precision < 0)
                    {
                        return value.ToString(format, provider);
                    }

                    var digits = $"{upper:X16}{lower:X16}".TrimStart('0');

                    if (digits == "")
                    {
                        digits = "0";
                    }

                    digits = digits.PadLeft(precision, '0');

                    return format[0] == 'x' ? digits.ToLowerInvariant() : digits;
                }

                default: return value.ToString(format, provider);
            }
        }

        [Pure]
        BigInteger ToBigInteger()
        {
            var (upper, lower) = uInt128;

            return (BigInteger)upper << 64 | lower;
        }
    }
}