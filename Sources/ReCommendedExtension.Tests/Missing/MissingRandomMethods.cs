using System.Numerics;

namespace ReCommendedExtension.Tests.Missing;

internal static class MissingRandomMethods
{
    extension(Random random)
    {
        public string GetHexString([NonNegativeValue] int stringLength, bool lowercase = false)
            => stringLength switch
            {
                < 0 => throw new ArgumentOutOfRangeException(nameof(stringLength)),
                0 => "",
                _ => new string(random.GetItems((lowercase ? "0123456789abcdef" : "0123456789ABCDEF").AsSpan(), stringLength)),
            };

        public T[] GetItems<T>(T[] choices, [NonNegativeValue] int length) => random.GetItems(new ReadOnlySpan<T>(choices), length);

        public T[] GetItems<T>(ReadOnlySpan<T> choices, [NonNegativeValue] int length)
        {
            if (choices.IsEmpty)
            {
                throw new ArgumentException("Span cannot be empty.", nameof(choices));
            }

            var items = new T[length];

            for (var i = 0; i < items.Length; i++)
            {
                items[i] = choices[random.Next(choices.Length)];
            }

            return items;
        }

        public long NextInt64(long minValue, long maxValue)
        {
            if (minValue > maxValue)
            {
                throw new ArgumentOutOfRangeException();
            }

            if (minValue == maxValue)
            {
                return minValue;
            }

            if (minValue >= int.MinValue && maxValue <= int.MaxValue)
            {
                return random.Next(unchecked((int)minValue), unchecked((int)maxValue));
            }

            var bytes = new byte[sizeof(ulong)];
            random.NextBytes(bytes);

            return unchecked((long)(BitConverter.ToUInt64(bytes, 0) % (ulong)(maxValue - minValue)) + minValue);
        }

        public long NextInt64([NonNegativeValue] long maxValue) => random.NextInt64(0, maxValue);

        public long NextInt64() => random.NextInt64(0, long.MaxValue);

        BigInteger NextInteger(BigInteger minValue, BigInteger maxValue)
        {
            if (minValue > maxValue)
            {
                throw new ArgumentOutOfRangeException();
            }

            var range = maxValue - minValue;

            if (range == 0 || range == 1)
            {
                return minValue;
            }

            // determine the number of bits needed for [0, range).
            var limit = range - 1;
            var bits = 0;

            while (limit > 0)
            {
                limit >>= 1;
                bits++;
            }

            var byteCount = (bits + 7) / 8;

            // extra zero byte ensures a non-negative BigInteger.
            var bytes = new byte[byteCount + 1];

            var topBits = bits % 8;
            var mask = topBits == 0 ? byte.MaxValue : (byte)((1 << topBits) - 1);

            BigInteger value;

            do
            {
                random.NextBytes(bytes);

                bytes[byteCount - 1] &= mask;
                bytes[byteCount] = 0;

                value = new BigInteger(bytes);
            }
            while (value >= range);

            return minValue + value;
        }

        public T NextInteger<T>(T minValue, T maxValue) // add type constraints: T : IBinaryInteger<T>
            => FromBigInteger<T>(random.NextInteger(ToBigInteger(minValue), ToBigInteger(maxValue)));

        public T NextInteger<T>(T maxValue) // add type constraints: T : IBinaryInteger<T>
            => FromBigInteger<T>(random.NextInteger(BigInteger.Zero, ToBigInteger(maxValue)));

        public T NextInteger<T>() // add type constraints: T : IBinaryInteger<T>
            => FromBigInteger<T>(
                random.NextInteger(
                    BigInteger.Zero,
                    Type.GetTypeCode(typeof(T)) switch
                    {
                        TypeCode.Byte => byte.MaxValue,
                        TypeCode.SByte => sbyte.MaxValue,
                        TypeCode.Int16 => short.MaxValue,
                        TypeCode.UInt16 => ushort.MaxValue,
                        TypeCode.Int32 => int.MaxValue,
                        TypeCode.UInt32 => uint.MaxValue,
                        TypeCode.Int64 => long.MaxValue,
                        TypeCode.UInt64 => ulong.MaxValue,
                        TypeCode.Char => char.MaxValue,

                        _ => throw new NotSupportedException(),
                    }));
    }

    [Pure]
    static BigInteger ToBigInteger<T>(T value)
    {
        if (typeof(T) == typeof(BigInteger))
        {
            return (BigInteger)(object)value!;
        }

        return Type.GetTypeCode(typeof(T)) switch
        {
            TypeCode.SByte or TypeCode.Int16 or TypeCode.Int32 or TypeCode.Int64 => new BigInteger(Convert.ToInt64(value)),
            TypeCode.Byte or TypeCode.UInt16 or TypeCode.UInt32 or TypeCode.UInt64 or TypeCode.Char =>
                new BigInteger(Convert.ToUInt64(value)),

            _ => throw new NotSupportedException(),
        };
    }

    [Pure]
    static T FromBigInteger<T>(BigInteger value)
    {
        object result;

        if (typeof(T) == typeof(BigInteger))
        {
            result = value;
        }
        else
        {
            result = Type.GetTypeCode(typeof(T)) switch
            {
                TypeCode.SByte => (sbyte)value,
                TypeCode.Byte => (byte)value,
                TypeCode.Int16 => (short)value,
                TypeCode.UInt16 => (ushort)value,
                TypeCode.Int32 => (int)value,
                TypeCode.UInt32 => (uint)value,
                TypeCode.Int64 => (long)value,
                TypeCode.UInt64 => (ulong)value,
                TypeCode.Char => (char)value,

                _ => throw new NotSupportedException(),
            };
        }

        return (T)result;
    }
}