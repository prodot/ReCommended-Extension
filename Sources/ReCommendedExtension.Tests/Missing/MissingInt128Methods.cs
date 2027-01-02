using System.Globalization;
using System.Numerics;
using System.Text;
using ReCommendedExtension.Extensions.NumberInfos;

namespace ReCommendedExtension.Tests.Missing;

internal static class MissingInt128Methods
{
    extension(Int128 int128)
    {
        [Pure]
        static Int128 FromBigInteger(BigInteger value)
        {
            if (value < Int128.MinValue.ToBigInteger() || value > Int128.MaxValue.ToBigInteger())
            {
                throw new OverflowException();
            }

            var lower = (ulong)(value & ulong.MaxValue);
            var upper = (ulong)(value >> 64 & ulong.MaxValue);

            return new Int128(upper, lower);
        }

        public static Int128 operator -(Int128 value)
        {
            var (upper, lower) = value;

            unchecked
            {
                var negatedLower = 0ul - lower;
                var negatedUpper = ~upper + (lower == 0 ? 1ul : 0ul);

                return new Int128(negatedUpper, negatedLower);
            }
        }

        public static bool operator <=(Int128 x, Int128 y) => !(x > y);

        public static bool operator >=(Int128 x, Int128 y) => !(x < y);

        public static Int128 operator |(Int128 x, Int128 y)
        {
            var (xUpper, xLower) = x;
            var (yUpper, yLower) = y;

            return new Int128(xUpper | yUpper, xLower | yLower);
        }

        public static Int128 operator <<(Int128 value, int shiftAmount)
        {
            shiftAmount &= 0x7F;

            if (shiftAmount == 0)
            {
                return value;
            }

            var (upper, lower) = value;

            if (shiftAmount < 0x40)
            {
                return new Int128(upper << shiftAmount | lower >> (0x40 - shiftAmount), lower << shiftAmount);
            }

            return new Int128(lower << (shiftAmount - 0x40), 0);
        }

        public static Int128 operator >>>(Int128 value, int shiftAmount)
        {
            shiftAmount &= 0x7F;

            if (shiftAmount == 0)
            {
                return value;
            }

            var (upper, lower) = value;

            if (shiftAmount < 0x40)
            {
                return new Int128(upper >> shiftAmount, lower >> shiftAmount | upper << (0x40 - shiftAmount));
            }

            return new Int128(0, upper >> (shiftAmount - 0x40));
        }

        [Pure]
        public static bool IsNegative(Int128 value)
        {
            var (upper, _) = value;

            return (upper & 0x8000_0000_0000_0000) != 0;
        }

        [Pure]
        public static bool IsPositive(Int128 value)
        {
            var (upper, _) = value;

            return (upper & 0x8000_0000_0000_0000) == 0;
        }

        [Pure]
        public static Int128 Clamp(Int128 value, Int128 min, Int128 max)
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
        public static Int128 Max(Int128 x, Int128 y) => x > y ? x : y;

        [Pure]
        public static Int128 Min(Int128 x, Int128 y) => x < y ? x : y;

        [Pure]
        Int128 GetMagnitude() => Int128.IsNegative(int128) ? -int128 : int128;

        [Pure]
        static int CompareUnsigned(Int128 x, Int128 y)
        {
            var (xUpper, xLower) = x;
            var (yUpper, yLower) = y;

            if (xUpper != yUpper)
            {
                return xUpper < yUpper ? -1 : 1;
            }

            if (xLower != yLower)
            {
                return xLower < yLower ? -1 : 1;
            }

            return 0;
        }

        [Pure]
        public static Int128 MaxMagnitude(Int128 x, Int128 y)
            => Int128.CompareUnsigned(x.GetMagnitude(), y.GetMagnitude()) switch
            {
                > 0 => x,
                < 0 => y,
                _ => Int128.Max(x, y),
            };

        [Pure]
        public static Int128 MinMagnitude(Int128 x, Int128 y)
            => Int128.CompareUnsigned(x.GetMagnitude(), y.GetMagnitude()) switch
            {
                < 0 => x,
                > 0 => y,
                _ => Int128.Min(x, y),
            };

        [Pure]
        public static (Int128 Quotient, Int128 Remainder) DivRem(Int128 left, Int128 right)
        {
            var divisor = right.ToBigInteger();

            if (divisor.IsZero)
            {
                throw new DivideByZeroException();
            }

            var dividend = left.ToBigInteger();

            var quotient = BigInteger.DivRem(dividend, divisor, out var remainder);

            return (Int128.FromBigInteger(quotient), Int128.FromBigInteger(remainder));
        }

        [Pure]
        public static Int128 RotateLeft(Int128 value, int rotateAmount)
        {
            rotateAmount &= 127;

            return value << rotateAmount | value >>> (128 - rotateAmount);
        }

        [Pure]
        public static Int128 RotateRight(Int128 value, int rotateAmount)
        {
            rotateAmount &= 127;

            return value >>> rotateAmount | value << (128 - rotateAmount);
        }

        [Pure]
        public static Int128 Parse(string s) => Int128.Parse(s, NumberStyles.Integer, provider: null);

        [Pure]
        public static Int128 Parse(string s, NumberStyles style) => Int128.Parse(s, style, provider: null);

        [Pure]
        public static Int128 Parse(string s, IFormatProvider? provider) => Int128.Parse(s, NumberStyles.Integer, provider);

        [Pure]
        public static Int128 Parse(string s, NumberStyles style, IFormatProvider? provider)
        {
            var value = BigInteger.Parse(s, style, provider);

            if ((style & NumberStyles.AllowHexSpecifier) != 0)
            {
                // BigInteger interprets hexadecimal values as signed, using the highest bit of the first significant byte. Reparse with a leading
                // zero to obtain the unsigned value.
                value = BigInteger.Parse("0" + s.Trim(), NumberStyles.AllowHexSpecifier, NumberFormatInfo.InvariantInfo);

                if (value >= BigInteger.One << 128)
                {
                    throw new OverflowException();
                }

                if (value >= BigInteger.One << 127)
                {
                    value -= BigInteger.One << 128;
                }
            }

            return Int128.FromBigInteger(value);
        }

        [Pure]
        public static Int128 Parse(ReadOnlySpan<byte> utf8Text, IFormatProvider? provider)
            => Int128.Parse(Encoding.UTF8.GetString([..utf8Text]), NumberStyles.Integer, provider);

        [Pure]
        public static Int128 Parse(ReadOnlySpan<byte> utf8Text, NumberStyles style = NumberStyles.Integer, IFormatProvider? provider = null)
            => Int128.Parse(Encoding.UTF8.GetString([..utf8Text]), style, provider);

        [Pure]
        public static Int128 Parse(ReadOnlySpan<char> s, IFormatProvider? provider) => Int128.Parse(s.ToString(), NumberStyles.Integer, provider);

        [Pure]
        public static Int128 Parse(ReadOnlySpan<char> s, NumberStyles style = NumberStyles.Integer, IFormatProvider? provider = null)
            => Int128.Parse(s.ToString(), style, provider);

        [Pure]
        public static bool TryParse([NotNullWhen(true)] string? s, out Int128 result) => Int128.TryParse(s, NumberStyles.Integer, null, out result);

        [Pure]
        public static bool TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, out Int128 result)
            => Int128.TryParse(s, NumberStyles.Integer, provider, out result);

        [Pure]
        public static bool TryParse([NotNullWhen(true)] string? s, NumberStyles style, IFormatProvider? provider, out Int128 result)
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
                result = Int128.Parse(s, style, provider);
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
        public static bool TryParse(ReadOnlySpan<char> s, NumberStyles style, IFormatProvider? provider, out Int128 result)
            => Int128.TryParse(s.ToString(), style, provider, out result);

        [Pure]
        public static bool TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, out Int128 result)
            => Int128.TryParse(s.ToString(), NumberStyles.Number, provider, out result);

        [Pure]
        public static bool TryParse(ReadOnlySpan<char> s, out Int128 result) => Int128.TryParse(s.ToString(), out result);

        [Pure]
        public static bool TryParse(ReadOnlySpan<byte> utf8Text, NumberStyles style, IFormatProvider? provider, out Int128 result)
            => Int128.TryParse(Encoding.UTF8.GetString([..utf8Text]), style, provider, out result);

        [Pure]
        public static bool TryParse(ReadOnlySpan<byte> utf8Text, IFormatProvider? provider, out Int128 result)
            => Int128.TryParse(Encoding.UTF8.GetString([..utf8Text]), NumberStyles.Number, provider, out result);

        [Pure]
        public static bool TryParse(ReadOnlySpan<byte> utf8Text, out Int128 result)
            => Int128.TryParse(Encoding.UTF8.GetString([..utf8Text]), out result);

        [Pure]
        public string ToString(string? format, IFormatProvider? provider)
        {
            var (upper, lower) = int128;

            var value = (BigInteger)upper << 64 | lower;
            var isNegative = (upper & 0x8000_0000_0000_0000) != 0;

            if (isNegative)
            {
                value -= BigInteger.One << 128;
            }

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

                    var digits = $"{upper:X16}{lower:X16}";

                    if (isNegative)
                    {
                        // remove redundant leading hexadecimal sign digits
                        while (digits is ['F', var c, ..] && "89ABCDEF".IndexOf(c) >= 0)
                        {
                            digits = digits[1..];
                        }
                    }
                    else
                    {
                        digits = digits.TrimStart('0');

                        if (digits == "")
                        {
                            digits = "0";
                        }
                    }

                    digits = digits.PadLeft(precision, isNegative ? 'F' : '0');

                    return format[0] == 'x' ? digits.ToLowerInvariant() : digits;
                }

                default: return value.ToString(format, provider);
            }
        }

        [Pure]
        BigInteger ToBigInteger()
        {
            var (upper, lower) = int128;

            var bigInt = (BigInteger)upper << 64 | lower;

            if ((upper & 0x8000_0000_0000_0000) != 0)
            {
                bigInt -= BigInteger.One << 128;
            }

            return bigInt;
        }
    }
}