using ReCommendedExtension.Extensions.NumberInfos;

namespace ReCommendedExtension.Tests.Missing.Tests;

using System;
using NUnit.Framework;

[TestFixture]
public sealed class Int128Tests
{
    const ulong signExtension = ulong.MaxValue;
    const ulong signBit = 1ul << 63;

    static void AssertBits(ulong expectedUpper, ulong expectedLower, Int128 actual)
    {
        var (upper, lower) = actual;

        Assert.AreEqual(expectedUpper, upper, "Upper bits");
        Assert.AreEqual(expectedLower, lower, "Lower bits");
    }

    static void AssertEqualAndSameHashCode(Int128 first, Int128 second)
    {
        Assert.IsTrue(first == second);
        Assert.IsTrue(second == first);
        Assert.AreEqual(first.GetHashCode(), second.GetHashCode());
    }

    static void AssertSignedBits(long expected, Int128 actual) => AssertBits(expected < 0 ? signExtension : 0ul, unchecked((ulong)expected), actual);

    static void AssertUnsignedBits(ulong expected, Int128 actual) => AssertBits(0ul, expected, actual);

    [Test]
    public void MinValue() => AssertBits(signBit, 0ul, Int128.MinValue);

    [Test]
    public void MaxValue() => AssertBits(signBit - 1ul, ulong.MaxValue, Int128.MaxValue);

    [Test]
    public void MinValueAndMaxValueAreNotEqual()
    {
        Assert.IsFalse(Int128.MinValue == Int128.MaxValue);
        Assert.IsFalse(Int128.MaxValue == Int128.MinValue);
    }

    [Test]
    [SuppressMessage("ReSharper", "EqualExpressionComparison")]
    public void MinValueAndMaxValueAreReflexivelyEqual()
    {
        Assert.IsTrue(Int128.MinValue == Int128.MinValue);
        Assert.IsTrue(Int128.MaxValue == Int128.MaxValue);
    }

    // Implicit conversions

    [TestCase(byte.MinValue)]
    [TestCase((byte)1)]
    [TestCase((byte)42)]
    [TestCase(byte.MaxValue)]
    public void ImplicitConversionFromByte(byte value)
    {
        Int128 actual = value;

        AssertUnsignedBits(value, actual);
    }

    [TestCase(sbyte.MinValue)]
    [TestCase((sbyte)-42)]
    [TestCase((sbyte)-1)]
    [TestCase((sbyte)0)]
    [TestCase((sbyte)1)]
    [TestCase((sbyte)42)]
    [TestCase(sbyte.MaxValue)]
    public void ImplicitConversionFromSByte(sbyte value)
    {
        Int128 actual = value;

        AssertSignedBits(value, actual);
    }

    [TestCase(short.MinValue)]
    [TestCase((short)-12345)]
    [TestCase((short)-1)]
    [TestCase((short)0)]
    [TestCase((short)1)]
    [TestCase((short)12345)]
    [TestCase(short.MaxValue)]
    public void ImplicitConversionFromInt16(short value)
    {
        Int128 actual = value;

        AssertSignedBits(value, actual);
    }

    [TestCase(ushort.MinValue)]
    [TestCase((ushort)1)]
    [TestCase((ushort)12345)]
    [TestCase(ushort.MaxValue)]
    public void ImplicitConversionFromUInt16(ushort value)
    {
        Int128 actual = value;

        AssertUnsignedBits(value, actual);
    }

    [TestCase(int.MinValue)]
    [TestCase(-1_000_000)]
    [TestCase(-1)]
    [TestCase(0)]
    [TestCase(1)]
    [TestCase(1_000_000)]
    [TestCase(int.MaxValue)]
    public void ImplicitConversionFromInt32(int value)
    {
        Int128 actual = value;

        AssertSignedBits(value, actual);
    }

    [TestCase(uint.MinValue)]
    [TestCase(1u)]
    [TestCase(1_000_000u)]
    [TestCase(uint.MaxValue)]
    public void ImplicitConversionFromUInt32(uint value)
    {
        Int128 actual = value;

        AssertUnsignedBits(value, actual);
    }

    [TestCase(long.MinValue)]
    [TestCase(-1_000_000_000_000L)]
    [TestCase(-1L)]
    [TestCase(0L)]
    [TestCase(1L)]
    [TestCase(1_000_000_000_000L)]
    [TestCase(long.MaxValue)]
    public void ImplicitConversionFromInt64(long value)
    {
        Int128 actual = value;

        AssertSignedBits(value, actual);
    }

    [TestCase(ulong.MinValue)]
    [TestCase(1ul)]
    [TestCase(1_000_000_000_000ul)]
    [TestCase(ulong.MaxValue)]
    public void ImplicitConversionFromUInt64(ulong value)
    {
        Int128 actual = value;

        AssertUnsignedBits(value, actual);
    }

    [Test]
    public void ImplicitConversionFromNativeInt()
    {
        nint[] values = [0, 1, -1, int.MinValue, int.MaxValue];

        foreach (var value in values)
        {
            Int128 actual = value;

            AssertSignedBits(value, actual);
        }
    }

    [Test]
    [SuppressMessage("ReSharper", "RedundantOverflowCheckingContext")]
    public void ImplicitConversionFromNativeInt64Boundaries()
    {
        if (IntPtr.Size != 8)
        {
            Assert.Ignore("Requires a 64-bit process.");
        }

        var minimum = unchecked((nint)long.MinValue);
        var maximum = unchecked((nint)long.MaxValue);

        Int128 actualMinimum = minimum;
        Int128 actualMaximum = maximum;

        AssertSignedBits(long.MinValue, actualMinimum);
        AssertSignedBits(long.MaxValue, actualMaximum);
    }

    [Test]
    public void ImplicitConversionFromNativeUInt()
    {
        nuint[] values = [0, 1, uint.MaxValue];

        foreach (var value in values)
        {
            Int128 actual = value;

            AssertUnsignedBits(value, actual);
        }
    }

    [Test]
    [SuppressMessage("ReSharper", "RedundantOverflowCheckingContext")]
    public void ImplicitConversionFromNativeUInt64Boundary()
    {
        if (IntPtr.Size != 8)
        {
            Assert.Ignore("Requires a 64-bit process.");
        }

        var value = unchecked((nuint)ulong.MaxValue);
        Int128 actual = value;

        AssertUnsignedBits(ulong.MaxValue, actual);
    }

    [TestCase(char.MinValue)]
    [TestCase('A')]
    [TestCase('\u1234')]
    [TestCase(char.MaxValue)]
    public void ImplicitConversionFromChar(char value)
    {
        Int128 actual = value;

        AssertUnsignedBits(value, actual);
    }

    [Test]
    public void ZeroFromDifferentTypesIsEqual()
    {
        Int128 expected = (byte)0;

        AssertEqualAndSameHashCode(expected, (sbyte)0);
        AssertEqualAndSameHashCode(expected, (short)0);
        AssertEqualAndSameHashCode(expected, (ushort)0);
        AssertEqualAndSameHashCode(expected, 0);
        AssertEqualAndSameHashCode(expected, 0u);
        AssertEqualAndSameHashCode(expected, 0L);
        AssertEqualAndSameHashCode(expected, 0ul);
        AssertEqualAndSameHashCode(expected, (nint)0);
        AssertEqualAndSameHashCode(expected, (nuint)0);
        AssertEqualAndSameHashCode(expected, '\0');
    }

    [Test]
    public void EqualValuesFromDifferentTypesHaveEqualHashCodes()
    {
        Int128 expected = (byte)42;

        AssertEqualAndSameHashCode(expected, (sbyte)42);
        AssertEqualAndSameHashCode(expected, (short)42);
        AssertEqualAndSameHashCode(expected, (ushort)42);
        AssertEqualAndSameHashCode(expected, 42);
        AssertEqualAndSameHashCode(expected, 42u);
        AssertEqualAndSameHashCode(expected, 42L);
        AssertEqualAndSameHashCode(expected, 42ul);
        AssertEqualAndSameHashCode(expected, (nint)42);
        AssertEqualAndSameHashCode(expected, (nuint)42);
        AssertEqualAndSameHashCode(expected, (char)42);
    }

    [Test]
    public void DifferentValuesAreNotEqual()
    {
        Int128 zero = 0;
        Int128 one = 1;
        Int128 minusOne = -1;

        Assert.IsFalse(zero == one);
        Assert.IsFalse(zero == minusOne);
        Assert.IsFalse(one == minusOne);
    }

    [Test]
    public void EqualityIsSymmetric()
    {
        Int128 first = (byte)42;
        Int128 second = 42L;

        Assert.IsTrue(first == second);
        Assert.IsTrue(second == first);
    }

    [Test]
    public void EqualityIsTransitive()
    {
        Int128 first = (byte)42;
        Int128 second = 42L;
        Int128 third = (char)42;

        Assert.IsTrue(first == second);
        Assert.IsTrue(second == third);
        Assert.IsTrue(first == third);
    }

    [Test]
    public void EqualValuesHaveEqualHashCodes()
    {
        var first = new Int128(0ul, 42ul);
        Int128 second = (byte)42;

        AssertEqualAndSameHashCode(first, second);
    }

    [Test]
    public void GetHashCodeIsStable()
    {
        Int128 value = -12345L;

        var expected = value.GetHashCode();

        Assert.AreEqual(expected, value.GetHashCode());
        Assert.AreEqual(expected, value.GetHashCode());
    }

    // Comparison operators

    [Test]
    [SuppressMessage("ReSharper", "RedundantCast")]
    [SuppressMessage("ReSharper", "EqualExpressionComparison")]
    public void GreaterThan()
    {
        Assert.IsTrue((Int128)1 > (Int128)0);
        Assert.IsTrue((Int128)0 > (Int128)(-1));
        Assert.IsTrue((Int128)1 > (Int128)(-1));

        Assert.IsFalse((Int128)0 > (Int128)1);
        Assert.IsFalse((Int128)1 > (Int128)1);
    }

    [Test]
    [SuppressMessage("ReSharper", "RedundantCast")]
    [SuppressMessage("ReSharper", "EqualExpressionComparison")]
    public void LessThan()
    {
        Assert.IsTrue((Int128)0 < (Int128)1);
        Assert.IsTrue((Int128)(-1) < (Int128)0);
        Assert.IsTrue((Int128)(-1) < (Int128)1);

        Assert.IsFalse((Int128)1 < (Int128)0);
        Assert.IsFalse((Int128)1 < (Int128)1);
    }

    [Test]
    public void ComparisonAcrossUpperWordBoundary()
    {
        var smaller = new Int128(0ul, ulong.MaxValue);
        var larger = new Int128(1ul, 0ul);

        Assert.IsTrue(smaller < larger);
        Assert.IsTrue(larger > smaller);
    }

    [Test]
    public void ComparisonWithNegativeUpperWord()
    {
        var negative = new Int128(ulong.MaxValue, ulong.MaxValue);
        var positive = new Int128(0ul, 1ul);

        Assert.IsTrue(negative < positive);
        Assert.IsTrue(positive > negative);
    }

    [Test]
    public void ComparisonWithinNegativeRange()
    {
        var smaller = new Int128(ulong.MaxValue - 1ul, ulong.MaxValue);

        var larger = new Int128(ulong.MaxValue, 0ul);

        Assert.IsTrue(smaller < larger);
        Assert.IsTrue(larger > smaller);
    }

    [Test]
    public void MinValueIsLessThanMaxValue()
    {
        Assert.IsTrue(Int128.MinValue < Int128.MaxValue);
        Assert.IsTrue(Int128.MaxValue > Int128.MinValue);
    }

    [Test]
    [SuppressMessage("ReSharper", "EqualExpressionComparison")]
    public void ComparisonIsIrreflexive()
    {
        var value = new Int128(123ul, 456ul);

#pragma warning disable CS1718 // comparison made to same variable
        Assert.IsFalse(value < value);
        Assert.IsFalse(value > value);
#pragma warning restore CS1718
    }

    [Test]
    [SuppressMessage("ReSharper", "RedundantCast")]
    public void SubtractionOfSmallValues()
    {
        AssertSignedBits(2, (Int128)5 - (Int128)3);
        AssertSignedBits(-2, (Int128)3 - (Int128)5);
        AssertSignedBits(0, (Int128)5 - (Int128)5);
        AssertSignedBits(8, (Int128)5 - (Int128)(-3));
        AssertSignedBits(-8, (Int128)(-5) - (Int128)3);
    }

    [Test]
    public void SubtractionOfZero()
    {
        var value = new Int128(123ul, 456ul);
        Int128 zero = 0;

        AssertEqualAndSameHashCode(value, value - zero);
        AssertBits(0ul, 0ul, value - value);
    }

    [Test]
    public void SubtractionWithBorrow()
    {
        var left = new Int128(1ul, 0ul);
        var right = new Int128(0ul, 1ul);

        var result = left - right;

        AssertBits(0ul, ulong.MaxValue, result);
    }

    [Test]
    public void SubtractionWithBorrowAcrossUpperWord()
    {
        var left = new Int128(2ul, 0ul);
        var right = new Int128(0ul, 1ul);

        var result = left - right;

        AssertBits(1ul, ulong.MaxValue, result);
    }

    [Test]
    public void SubtractionProducesNegativeResult()
    {
        var left = new Int128(0ul, 0ul);
        var right = new Int128(0ul, 1ul);

        var result = left - right;

        AssertBits(ulong.MaxValue, ulong.MaxValue, result);
    }

    [Test]
    public void SubtractionAcrossSignBoundary()
    {
        var left = new Int128(0ul, 0ul);
        var right = new Int128(ulong.MaxValue, ulong.MaxValue);

        var result = left - right;

        AssertBits(0ul, 1ul, result);
    }

    [Test]
    public void SubtractionOfMinValueFromItself()
    {
        var result = Int128.MinValue - Int128.MinValue;

        AssertBits(0ul, 0ul, result);
    }

    [Test]
    public void SubtractionOfMaxValueFromItself()
    {
        var result = Int128.MaxValue - Int128.MaxValue;

        AssertBits(0ul, 0ul, result);
    }

    [Test]
    public void SubtractionFromMaxValue()
    {
        var result = Int128.MaxValue - 1;

        AssertBits(signBit - 1ul, ulong.MaxValue - 1ul, result);
    }

    [Test]
    public void SubtractionFromMinValue()
    {
        var result = Int128.MinValue - -1;

        AssertBits(signBit, 1ul, result);
    }

    [Test]
    public void SubtractionIsNotCommutative()
    {
        Int128 first = 10;
        Int128 second = 3;

        Assert.IsFalse(first - second == second - first);
    }
}