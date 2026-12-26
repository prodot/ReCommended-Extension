using System.Globalization;
using System.Numerics;
using System.Text;
using ReCommendedExtension.Extensions.NumberInfos;

namespace ReCommendedExtension.Tests.Missing;

internal static class MissingUInt128Methods
{
    extension(UInt128)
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

        public static bool operator <=(UInt128 x, UInt128 y)
        {
            var (xUpper, xLower) = x;
            var (yUpper, yLower) = y;

            return xUpper < yUpper || xUpper == yUpper && xLower <= yLower;
        }

        public static bool operator >=(UInt128 x, UInt128 y)
        {
            var (xUpper, xLower) = x;
            var (yUpper, yLower) = y;

            return xUpper > yUpper || xUpper == yUpper && xLower >= yLower;
        }

        public static UInt128 operator |(UInt128 x, UInt128 y)
        {
            var (xUpper, xLower) = x;
            var (yUpper, yLower) = y;

            return new UInt128(xUpper | yUpper, xLower | yLower);
        }

        public static UInt128 operator <<(UInt128 value, int shiftAmount)
        {
            shiftAmount &= 0x7F;

            if ((shiftAmount & 0x40) != 0)
            {
                var (_, lower) = value;

                return new UInt128(lower << shiftAmount, 0);
            }

            if (shiftAmount != 0)
            {
                var (upper, lower) = value;

                return new UInt128(upper << shiftAmount | lower >> (64 - shiftAmount), lower << shiftAmount);
            }

            return value;
        }

        public static UInt128 operator >>>(UInt128 value, int shiftAmount)
        {
            shiftAmount &= 0x7F;

            if ((shiftAmount & 0x40) != 0)
            {
                var (upper, _) = value;

                return new UInt128(0, upper >> shiftAmount);
            }

            if (shiftAmount != 0)
            {
                var (upper, lower) = value;

                return new UInt128(upper >> shiftAmount, lower >> shiftAmount | upper << (64 - shiftAmount));
            }

            return value;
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
        public static UInt128 Max(UInt128 x, UInt128 y) => x >= y ? x : y;

        [Pure]
        public static UInt128 Min(UInt128 x, UInt128 y) => x <= y ? x : y;

        [Pure]
        public static (UInt128 Quotient, UInt128 Remainder) DivRem(UInt128 left, UInt128 right)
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
                return (UInt128.FromBigInteger(quotient), UInt128.FromBigInteger(remainder));
            }
        }

        [Pure]
        public static UInt128 RotateLeft(UInt128 value, int rotateAmount) => value << rotateAmount | value >>> (128 - rotateAmount);

        [Pure]
        public static UInt128 RotateRight(UInt128 value, int rotateAmount) => value >>> rotateAmount | value << (128 - rotateAmount);

        [Pure]
        public static UInt128 Parse(string s) => UInt128.Parse(s, NumberStyles.Integer, provider: null);

        [Pure]
        public static UInt128 Parse(string s, NumberStyles style) => UInt128.Parse(s, style, provider: null);

        [Pure]
        public static UInt128 Parse(string s, IFormatProvider? provider) => UInt128.Parse(s, NumberStyles.Integer, provider);

        [Pure]
        public static UInt128 Parse(string s, NumberStyles style, IFormatProvider? provider)
            => UInt128.FromBigInteger(BigInteger.Parse(s, style, provider));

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
            if (BigInteger.TryParse(s, style, provider, out var value) && value >= 0 && value <= UInt128.MaxValue.ToBigInteger())
            {
                result = UInt128.FromBigInteger(value);
                return true;
            }

            result = default;
            return false;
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
    }
}