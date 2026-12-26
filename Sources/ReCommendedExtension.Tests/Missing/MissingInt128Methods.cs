using System.Globalization;
using System.Numerics;
using System.Text;
using ReCommendedExtension.Extensions.NumberInfos;

namespace ReCommendedExtension.Tests.Missing;

internal static class MissingInt128Methods
{
    extension(Int128)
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

        public static Int128 operator -(Int128 value) => 0 - value;

        public static bool operator <=(Int128 x, Int128 y)
        {
            var (xUpper, xLower) = x;
            var (yUpper, yLower) = y;

            return unchecked((long)xUpper) < unchecked((long)yUpper) || xUpper == yUpper && xLower <= yLower;
        }

        public static bool operator >=(Int128 x, Int128 y)
        {
            var (xUpper, xLower) = x;
            var (yUpper, yLower) = y;

            return unchecked((long)xUpper) > unchecked((long)yUpper) || xUpper == yUpper && xLower >= yLower;
        }

        public static Int128 operator |(Int128 x, Int128 y)
        {
            var (xUpper, xLower) = x;
            var (yUpper, yLower) = y;

            return new Int128(xUpper | yUpper, xLower | yLower);
        }

        public static Int128 operator <<(Int128 value, int shiftAmount)
        {
            shiftAmount &= 0x7F;

            if ((shiftAmount & 0x40) != 0)
            {
                var (_, lower) = value;

                return new Int128(lower << shiftAmount, 0);
            }

            if (shiftAmount != 0)
            {
                var (upper, lower) = value;

                return new Int128(upper << shiftAmount | lower >> (64 - shiftAmount), lower << shiftAmount);
            }

            return value;
        }

        public static Int128 operator >>>(Int128 value, int shiftAmount)
        {
            shiftAmount &= 0x7F;

            if ((shiftAmount & 0x40) != 0)
            {
                var (upper, _) = value;

                return new Int128(0, upper >> shiftAmount);
            }

            if (shiftAmount != 0)
            {
                var (upper, lower) = value;

                return new Int128(upper >> shiftAmount, lower >> shiftAmount | upper << (64 - shiftAmount));
            }

            return value;
        }

        [Pure]
        public static bool IsNegative(Int128 value)
        {
            var (upper, _) = value;

            return unchecked((long)upper) < 0;
        }

        [Pure]
        public static bool IsPositive(Int128 value)
        {
            var (upper, _) = value;

            return unchecked((long)upper) >= 0;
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
        public static Int128 Max(Int128 x, Int128 y) => x >= y ? x : y;

        [Pure]
        public static Int128 Min(Int128 x, Int128 y) => x <= y ? x : y;

        [Pure]
        public static Int128 MaxMagnitude(Int128 x, Int128 y)
        {
            var absX = x;

            if (Int128.IsNegative(absX))
            {
                absX = -absX;

                if (Int128.IsNegative(absX))
                {
                    return x;
                }
            }

            var absY = y;

            if (Int128.IsNegative(absY))
            {
                absY = -absY;

                if (Int128.IsNegative(absY))
                {
                    return y;
                }
            }

            if (absX > absY)
            {
                return x;
            }

            if (absX == absY)
            {
                return Int128.IsNegative(x) ? y : x;
            }

            return y;
        }

        [Pure]
        public static Int128 MinMagnitude(Int128 x, Int128 y)
        {
            var absX = x;

            if (Int128.IsNegative(absX))
            {
                absX = -absX;

                if (Int128.IsNegative(absX))
                {
                    return y;
                }
            }

            var absY = y;

            if (Int128.IsNegative(absY))
            {
                absY = -absY;

                if (Int128.IsNegative(absY))
                {
                    return x;
                }
            }

            if (absX < absY)
            {
                return x;
            }

            if (absX == absY)
            {
                return Int128.IsNegative(x) ? x : y;
            }

            return y;
        }

        [Pure]
        public static (Int128 Quotient, Int128 Remainder) DivRem(Int128 left, Int128 right)
        {
            var (leftUpper, leftLower) = left;
            var (rightUpper, rightLower) = right;

            if (leftUpper == 0 && rightUpper == 0)
            {
                var quotient = leftLower / rightLower;
                return (quotient, unchecked(leftLower - quotient * rightLower));
            }

            {
                var quotient = BigInteger.DivRem(left.ToBigInteger(), right.ToBigInteger(), out var remainder);
                return (Int128.FromBigInteger(quotient), Int128.FromBigInteger(remainder));
            }
        }

        [Pure]
        public static Int128 RotateLeft(Int128 value, int rotateAmount) => value << rotateAmount | value >>> (128 - rotateAmount);

        [Pure]
        public static Int128 RotateRight(Int128 value, int rotateAmount) => value >>> rotateAmount | value << (128 - rotateAmount);

        [Pure]
        public static Int128 Parse(string s) => Int128.Parse(s, NumberStyles.Integer, provider: null);

        [Pure]
        public static Int128 Parse(string s, NumberStyles style) => Int128.Parse(s, style, provider: null);

        [Pure]
        public static Int128 Parse(string s, IFormatProvider? provider) => Int128.Parse(s, NumberStyles.Integer, provider);

        [Pure]
        public static Int128 Parse(string s, NumberStyles style, IFormatProvider? provider)
            => Int128.FromBigInteger(BigInteger.Parse(s, style, provider));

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
            if (BigInteger.TryParse(s, style, provider, out var value)
                && value >= Int128.MinValue.ToBigInteger()
                && value <= Int128.MaxValue.ToBigInteger())
            {
                result = Int128.FromBigInteger(value);
                return true;
            }

            result = default;
            return false;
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
    }
}