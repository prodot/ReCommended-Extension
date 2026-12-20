using System;

namespace Test
{
    public class ExpressionResults
    {
        public void ExpressionResult(Random random, int[] array, ReadOnlySpan<int> span)
        {
            var result11 = random.GetHexString(0);
            var result12 = random.GetHexString(0, true);

            var result21 = random.GetItems(array, 0);
            var result22 = random.GetItems(span, 0);

            var result31 = random.Next(0);
            var result32 = random.Next(1);
            var result33 = random.Next(10, 10);
            var result34 = random.Next(10, 11);

            var result41 = random.NextInt64(0);
            var result42 = random.NextInt64(1);
            var result43 = random.NextInt64(10, 10);
            var result44 = random.NextInt64(10, 11);

            var result51 = random.NextInteger<byte>(0);
            var result52 = random.NextInteger<byte>(1);
            var result53 = random.NextInteger<byte>(10, 10);
            var result54 = random.NextInteger<byte>(10, 11);

            var result61 = random.NextInteger<sbyte>(0);
            var result62 = random.NextInteger<sbyte>(1);
            var result63 = random.NextInteger<sbyte>(10, 10);
            var result64 = random.NextInteger<sbyte>(10, 11);

            var result71 = random.NextInteger<short>(0);
            var result72 = random.NextInteger<short>(1);
            var result73 = random.NextInteger<short>(10, 10);
            var result74 = random.NextInteger<short>(10, 11);

            var result81 = random.NextInteger<ushort>(0);
            var result82 = random.NextInteger<ushort>(1);
            var result83 = random.NextInteger<ushort>(10, 10);
            var result84 = random.NextInteger<ushort>(10, 11);

            var result91 = random.NextInteger<int>(0);
            var result92 = random.NextInteger<int>(1);
            var result93 = random.NextInteger<int>(10, 10);
            var result94 = random.NextInteger<int>(10, 11);

            var resultA1 = random.NextInteger<uint>(0);
            var resultA2 = random.NextInteger<uint>(1);
            var resultA3 = random.NextInteger<uint>(10, 10);
            var resultA4 = random.NextInteger<uint>(10, 11);

            var resultB1 = random.NextInteger<long>(0);
            var resultB2 = random.NextInteger<long>(1);
            var resultB3 = random.NextInteger<long>(10, 10);
            var resultB4 = random.NextInteger<long>(10, 11);

            var resultC1 = random.NextInteger<ulong>(0);
            var resultC2 = random.NextInteger<ulong>(1);
            var resultC3 = random.NextInteger<ulong>(10, 10);
            var resultC4 = random.NextInteger<ulong>(10, 11);

            var resultD1 = random.NextInteger<char>('\0');
            var resultD2 = random.NextInteger<char>('\u0001');
            var resultD3 = random.NextInteger<char>('a', 'a');
            var resultD4 = random.NextInteger<char>('a', 'b');
        }

        public void ExpressionResult<T>(Random random, T[] array, ReadOnlySpan<T> span)
        {
            var result11 = random.GetItems(array, 0);
            var result12 = random.GetItems(span, 0);
        }

        public void NoDetection(Random random, Random? randomNullable, int[] array, int[]? arrayNullable, ReadOnlySpan<int> span, int length, byte minValueUnsigned, byte maxValueUnsigned, sbyte minValue, sbyte maxValue, char minValueChar, char maxValueChar)
        {
            var result11 = random.GetHexString(length);
            var result12 = random.GetHexString(length, true);

            var result21 = random.GetItems(array, length);
            var result22 = random.GetItems(arrayNullable, 0);
            var result23 = randomNullable?.GetItems(array, 0);
            var result24 = random.GetItems(span, length);
            var result25 = randomNullable?.GetItems(span, 0);

            var result31 = random.Next(maxValue);
            var result32 = randomNullable?.Next(maxValue);
            var result33 = random.Next(minValue, maxValue);
            var result34 = randomNullable?.Next(minValue, maxValue);

            var result41 = random.NextInt64(maxValue);
            var result42 = randomNullable?.NextInt64(maxValue);
            var result43 = random.NextInt64(minValue, maxValue);
            var result44 = randomNullable?.NextInt64(minValue, maxValue);

            var result51 = random.NextInteger<byte>(maxValueUnsigned);
            var result52 = randomNullable?.NextInteger<byte>(maxValueUnsigned);
            var result53 = random.NextInteger<byte>(minValueUnsigned, maxValueUnsigned);
            var result54 = randomNullable?.NextInteger<byte>(minValueUnsigned, maxValueUnsigned);

            var result61 = random.NextInteger<sbyte>(maxValue);
            var result62 = randomNullable?.NextInteger<sbyte>(maxValue);
            var result63 = random.NextInteger<sbyte>(minValue, maxValue);
            var result64 = randomNullable?.NextInteger<sbyte>(minValue, maxValue);

            var result71 = random.NextInteger<short>(maxValue);
            var result72 = randomNullable?.NextInteger<short>(maxValue);
            var result73 = random.NextInteger<short>(minValue, maxValue);
            var result74 = randomNullable?.NextInteger<short>(minValue, maxValue);

            var result81 = random.NextInteger<ushort>(maxValueUnsigned);
            var result82 = randomNullable?.NextInteger<ushort>(maxValueUnsigned);
            var result83 = random.NextInteger<ushort>(minValueUnsigned, maxValueUnsigned);
            var result84 = randomNullable?.NextInteger<ushort>(minValueUnsigned, maxValueUnsigned);

            var result91 = random.NextInteger<int>(maxValue);
            var result92 = randomNullable?.NextInteger<int>(maxValue);
            var result93 = random.NextInteger<int>(minValue, maxValue);
            var result94 = randomNullable?.NextInteger<int>(minValue, maxValue);

            var resultA1 = random.NextInteger<uint>(maxValueUnsigned);
            var resultA2 = randomNullable?.NextInteger<uint>(maxValueUnsigned);
            var resultA3 = random.NextInteger<uint>(minValueUnsigned, maxValueUnsigned);
            var resultA4 = randomNullable?.NextInteger<uint>(minValueUnsigned, maxValueUnsigned);

            var resultB1 = random.NextInteger<long>(maxValue);
            var resultB2 = randomNullable?.NextInteger<long>(maxValue);
            var resultB3 = random.NextInteger<long>(minValue, maxValue);
            var resultB4 = randomNullable?.NextInteger<long>(minValue, maxValue);

            var resultC1 = random.NextInteger<ulong>(maxValueUnsigned);
            var resultC2 = randomNullable?.NextInteger<ulong>(maxValueUnsigned);
            var resultC3 = random.NextInteger<ulong>(minValueUnsigned, maxValueUnsigned);
            var resultC4 = randomNullable?.NextInteger<ulong>(minValueUnsigned, maxValueUnsigned);

            var resultD1 = random.NextInteger<char>(maxValueChar);
            var resultD2 = randomNullable?.NextInteger<char>(maxValueChar);
            var resultD3 = random.NextInteger<char>(minValueChar, maxValueChar);
            var resultD4 = randomNullable?.NextInteger<char>(minValueChar, maxValueChar);

            random.GetHexString(0);
            random.GetHexString(0, true);

            random.GetItems(array, 0);
            random.GetItems(span, 0);

            random.Next(0);
            random.Next(1);
            random.Next(10, 10);
            random.Next(10, 11);

            random.NextInt64(0);
            random.NextInt64(1);
            random.NextInt64(10, 10);
            random.NextInt64(10, 11);

            random.NextInteger<byte>(0);
            random.NextInteger<byte>(1);
            random.NextInteger<byte>(10, 10);
            random.NextInteger<byte>(10, 11);

            random.NextInteger<sbyte>(0);
            random.NextInteger<sbyte>(1);
            random.NextInteger<sbyte>(10, 10);
            random.NextInteger<sbyte>(10, 11);

            random.NextInteger<short>(0);
            random.NextInteger<short>(1);
            random.NextInteger<short>(10, 10);
            random.NextInteger<short>(10, 11);

            random.NextInteger<ushort>(0);
            random.NextInteger<ushort>(1);
            random.NextInteger<ushort>(10, 10);
            random.NextInteger<ushort>(10, 11);

            random.NextInteger<int>(0);
            random.NextInteger<int>(1);
            random.NextInteger<int>(10, 10);
            random.NextInteger<int>(10, 11);

            random.NextInteger<uint>(0);
            random.NextInteger<uint>(1);
            random.NextInteger<uint>(10, 10);
            random.NextInteger<uint>(10, 11);

            random.NextInteger<long>(0);
            random.NextInteger<long>(1);
            random.NextInteger<long>(10, 10);
            random.NextInteger<long>(10, 11);

            random.NextInteger<ulong>(0);
            random.NextInteger<ulong>(1);
            random.NextInteger<ulong>(10, 10);
            random.NextInteger<ulong>(10, 11);

            random.NextInteger<char>('\0');
            random.NextInteger<char>('\u0001');
            random.NextInteger<char>('a', 'a');
            random.NextInteger<char>('a', 'b');
        }
    }
}