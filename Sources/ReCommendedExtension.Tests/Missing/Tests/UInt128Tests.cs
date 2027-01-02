using ReCommendedExtension.Extensions.NumberInfos;

namespace ReCommendedExtension.Tests.Missing.Tests;

using System;
using NUnit.Framework;

[TestFixture]
public sealed class UInt128Tests
{
    static void AssertBits(ulong expectedUpper, ulong expectedLower, UInt128 actual)
    {
        var (upper, lower) = actual;

        Assert.AreEqual(expectedUpper, upper, "Upper bits");
        Assert.AreEqual(expectedLower, lower, "Lower bits");
    }

    static void AssertEqualAndSameHashCode(UInt128 first, UInt128 second)
    {
        Assert.IsTrue(first == second);
        Assert.IsTrue(second == first);
        Assert.AreEqual(first.GetHashCode(), second.GetHashCode());
    }

    static void AssertUnsignedBits(ulong expected, UInt128 actual) => AssertBits(0ul, expected, actual);

    [Test]
    public void MinValue() => AssertBits(0ul, 0ul, UInt128.MinValue);

    [Test]
    public void MaxValue() => AssertBits(ulong.MaxValue, ulong.MaxValue, UInt128.MaxValue);

    [Test]
    public void MinValueAndMaxValueAreNotEqual()
    {
        Assert.IsFalse(UInt128.MinValue == UInt128.MaxValue);
        Assert.IsFalse(UInt128.MaxValue == UInt128.MinValue);
    }

    [Test]
    [SuppressMessage("ReSharper", "EqualExpressionComparison")]
    public void MinValueAndMaxValueAreReflexivelyEqual()
    {
        Assert.IsTrue(UInt128.MinValue == UInt128.MinValue);
        Assert.IsTrue(UInt128.MaxValue == UInt128.MaxValue);
    }

    [TestCase(byte.MinValue)]
    [TestCase((byte)1)]
    [TestCase((byte)42)]
    [TestCase(byte.MaxValue)]
    public void ImplicitConversionFromByte(byte value)
    {
        UInt128 actual = value;

        AssertUnsignedBits(value, actual);
    }

    [TestCase(ushort.MinValue)]
    [TestCase((ushort)1)]
    [TestCase((ushort)12345)]
    [TestCase(ushort.MaxValue)]
    public void ImplicitConversionFromUInt16(ushort value)
    {
        UInt128 actual = value;

        AssertUnsignedBits(value, actual);
    }

    [TestCase(uint.MinValue)]
    [TestCase(1u)]
    [TestCase(1_000_000u)]
    [TestCase(uint.MaxValue)]
    public void ImplicitConversionFromUInt32(uint value)
    {
        UInt128 actual = value;

        AssertUnsignedBits(value, actual);
    }

    [TestCase(ulong.MinValue)]
    [TestCase(1ul)]
    [TestCase(1_000_000_000_000ul)]
    [TestCase(ulong.MaxValue)]
    public void ImplicitConversionFromUInt64(ulong value)
    {
        UInt128 actual = value;

        AssertUnsignedBits(value, actual);
    }

    [Test]
    public void ImplicitConversionFromNativeUInt()
    {
        nuint[] values = [0, 1, 42, uint.MaxValue];

        foreach (var value in values)
        {
            UInt128 actual = value;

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
        UInt128 actual = value;

        AssertUnsignedBits(ulong.MaxValue, actual);
    }

    [TestCase(char.MinValue)]
    [TestCase('A')]
    [TestCase('\u1234')]
    [TestCase(char.MaxValue)]
    public void ImplicitConversionFromChar(char value)
    {
        UInt128 actual = value;

        AssertUnsignedBits(value, actual);
    }

    [Test]
    public void ZeroFromDifferentTypesIsEqual()
    {
        UInt128 expected = (byte)0;

        AssertEqualAndSameHashCode(expected, (ushort)0);
        AssertEqualAndSameHashCode(expected, 0u);
        AssertEqualAndSameHashCode(expected, 0ul);
        AssertEqualAndSameHashCode(expected, (nuint)0);
        AssertEqualAndSameHashCode(expected, '\0');
    }

    [Test]
    public void EqualValuesFromDifferentTypesHaveEqualHashCodes()
    {
        UInt128 expected = (byte)42;

        AssertEqualAndSameHashCode(expected, (ushort)42);
        AssertEqualAndSameHashCode(expected, 42u);
        AssertEqualAndSameHashCode(expected, 42ul);
        AssertEqualAndSameHashCode(expected, (nuint)42);
        AssertEqualAndSameHashCode(expected, (char)42);
    }

    [Test]
    public void DifferentValuesAreNotEqual()
    {
        UInt128 zero = (byte)0;
        UInt128 one = (byte)1;
        UInt128 two = (byte)2;

        Assert.IsFalse(zero == one);
        Assert.IsFalse(one == zero);
        Assert.IsFalse(one == two);
    }

    [Test]
    public void EqualityIsSymmetric()
    {
        UInt128 first = (byte)42;
        UInt128 second = 42ul;

        Assert.IsTrue(first == second);
        Assert.IsTrue(second == first);
    }

    [Test]
    public void EqualityIsTransitive()
    {
        UInt128 first = (byte)42;
        UInt128 second = 42ul;
        UInt128 third = (char)42;

        Assert.IsTrue(first == second);
        Assert.IsTrue(second == third);
        Assert.IsTrue(first == third);
    }

    [Test]
    public void EqualValuesHaveEqualHashCodes()
    {
        var first = new UInt128(0ul, 42ul);
        UInt128 second = (byte)42;

        AssertEqualAndSameHashCode(first, second);
    }

    [Test]
    public void GetHashCodeIsStable()
    {
        var value = new UInt128(0x1234_5678_9ABC_DEF0ul, 0xFEDC_BA98_7654_3210ul);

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
        Assert.IsTrue((UInt128)1ul > (UInt128)0ul);
        Assert.IsTrue((UInt128)2ul > (UInt128)1ul);

        Assert.IsFalse((UInt128)0ul > (UInt128)1ul);
        Assert.IsFalse((UInt128)1ul > (UInt128)1ul);
    }

    [Test]
    [SuppressMessage("ReSharper", "RedundantCast")]
    [SuppressMessage("ReSharper", "EqualExpressionComparison")]
    public void LessThan()
    {
        Assert.IsTrue((UInt128)0ul < (UInt128)1ul);
        Assert.IsTrue((UInt128)1ul < (UInt128)2ul);

        Assert.IsFalse((UInt128)1ul < (UInt128)0ul);
        Assert.IsFalse((UInt128)1ul < (UInt128)1ul);
    }

    [Test]
    public void ComparisonAcrossUpperWordBoundary()
    {
        var smaller = new UInt128(0ul, ulong.MaxValue);
        var larger = new UInt128(1ul, 0ul);

        Assert.IsTrue(smaller < larger);
        Assert.IsTrue(larger > smaller);
    }

    [Test]
    public void ComparisonWithHighBitSet()
    {
        var smaller = new UInt128((1ul << 63) - 1ul, ulong.MaxValue);
        var larger = new UInt128(1ul << 63, 0ul);

        Assert.IsTrue(smaller < larger);
        Assert.IsTrue(larger > smaller);
    }

    [Test]
    public void ComparisonWithinSameUpperWord()
    {
        var smaller = new UInt128(123ul, 456ul);
        var larger = new UInt128(123ul, 457ul);

        Assert.IsTrue(smaller < larger);
        Assert.IsTrue(larger > smaller);
    }

    [Test]
    public void ComparisonUsesUpperWordFirst()
    {
        var smaller = new UInt128(123ul, ulong.MaxValue);
        var larger = new UInt128(124ul, 0ul);

        Assert.IsTrue(smaller < larger);
        Assert.IsTrue(larger > smaller);
    }

    [Test]
    public void MinValueIsLessThanMaxValue()
    {
        Assert.IsTrue(UInt128.MinValue < UInt128.MaxValue);
        Assert.IsTrue(UInt128.MaxValue > UInt128.MinValue);
    }

    [Test]
    [SuppressMessage("ReSharper", "EqualExpressionComparison")]
    public void ComparisonIsIrreflexive()
    {
        var value = new UInt128(123ul, 456ul);

#pragma warning disable CS1718 // comparison made to same variable
        Assert.IsFalse(value < value);
        Assert.IsFalse(value > value);
#pragma warning restore CS1718
    }

    [Test]
    [SuppressMessage("ReSharper", "RedundantCast")]
    public void SubtractionOfSmallValues()
    {
        AssertUnsignedBits(2ul, (UInt128)5ul - (UInt128)3ul);
        AssertUnsignedBits(0ul, (UInt128)5ul - (UInt128)5ul);
        AssertUnsignedBits(8ul, (UInt128)10ul - (UInt128)2ul);
    }

    [Test]
    public void SubtractionOfZero()
    {
        var value = new UInt128(123ul, 456ul);
        UInt128 zero = 0ul;

        AssertEqualAndSameHashCode(value, value - zero);
        AssertBits(0ul, 0ul, value - value);
    }

    [Test]
    public void SubtractionWithBorrow()
    {
        var left = new UInt128(1ul, 0ul);
        var right = new UInt128(0ul, 1ul);

        var result = left - right;

        AssertBits(0ul, ulong.MaxValue, result);
    }

    [Test]
    public void SubtractionWithBorrowAcrossUpperWord()
    {
        var left = new UInt128(2ul, 0ul);
        var right = new UInt128(0ul, 1ul);

        var result = left - right;

        AssertBits(1ul, ulong.MaxValue, result);
    }

    [Test]
    public void SubtractionWithoutBorrow()
    {
        var left = new UInt128(123ul, 456ul);
        var right = new UInt128(23ul, 56ul);

        var result = left - right;

        AssertBits(100ul, 400ul, result);
    }

    [Test]
    public void SubtractionWithUpperWordDifference()
    {
        var left = new UInt128(100ul, 0ul);
        var right = new UInt128(50ul, 0ul);

        var result = left - right;

        AssertBits(50ul, 0ul, result);
    }

    [Test]
    public void SubtractionOfMinValueFromItself()
    {
        var result = UInt128.MinValue - UInt128.MinValue;

        AssertBits(0ul, 0ul, result);
    }

    [Test]
    public void SubtractionOfMaxValueFromItself()
    {
        var result = UInt128.MaxValue - UInt128.MaxValue;

        AssertBits(0ul, 0ul, result);
    }

    [Test]
    public void SubtractionFromMaxValue()
    {
        var result = UInt128.MaxValue - 1ul;

        AssertBits(ulong.MaxValue, ulong.MaxValue - 1ul, result);
    }

    [Test]
    public void SubtractionFromUpperWordMaximum()
    {
        var left = new UInt128(ulong.MaxValue, 0ul);
        var right = new UInt128(1ul, 0ul);

        var result = left - right;

        AssertBits(ulong.MaxValue - 1ul, 0ul, result);
    }
}