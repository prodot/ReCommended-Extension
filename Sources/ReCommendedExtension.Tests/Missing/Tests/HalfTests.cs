using ReCommendedExtension.Extensions.NumberInfos;

namespace ReCommendedExtension.Tests.Missing.Tests;

using NUnit.Framework;

[TestFixture]
public sealed class HalfTests
{
    const ushort signMask = 0x8000;

    const ushort positiveZeroBits = 0x0000;
    const ushort negativeZeroBits = signMask;

    const ushort positiveInfinityBits = 0x7C00;
    const ushort negativeInfinityBits = 0xFC00;

    const ushort positiveNaNBits = 0x7E00;
    const ushort negativeNaNBits = 0xFE00;
    const ushort signalingNaNBits = 0x7D00;

    static void AssertBits(ushort expected, Half actual)
    {
        actual.Deconstruct(out var bits);

        Assert.AreEqual(expected, bits);
    }

    static void AssertEqualNaNs(Half first, Half second)
    {
        Assert.False(first == second);
        Assert.False(second == first);
        Assert.True(first.Equals(second));
        Assert.True(second.Equals(first));
        Assert.AreEqual(first.GetHashCode(), second.GetHashCode());
    }

    static void AssertEqualAndSameHashCode(Half first, Half second)
    {
        Assert.IsTrue(first == second);
        Assert.IsTrue(second == first);
        Assert.AreEqual(first.GetHashCode(), second.GetHashCode());
    }

    [TestCase((byte)0, (ushort)0x0000)]
    [TestCase((byte)1, (ushort)0x3C00)]
    [TestCase((byte)2, (ushort)0x4000)]
    [TestCase((byte)3, (ushort)0x4200)]
    [TestCase((byte)4, (ushort)0x4400)]
    [TestCase((byte)10, (ushort)0x4900)]
    [TestCase((byte)42, (ushort)0x5140)]
    [TestCase((byte)100, (ushort)0x5640)]
    [TestCase(byte.MaxValue, (ushort)0x5BF8)]
    public void ImplicitConversionFromByte(byte value, ushort expectedBits)
    {
        Half actual = value;

        AssertBits(expectedBits, actual);
    }

    [TestCase(sbyte.MinValue, (ushort)0xD800)]
    [TestCase((sbyte)-100, (ushort)0xD640)]
    [TestCase((sbyte)-42, (ushort)0xD140)]
    [TestCase((sbyte)-10, (ushort)0xC900)]
    [TestCase((sbyte)-4, (ushort)0xC400)]
    [TestCase((sbyte)-3, (ushort)0xC200)]
    [TestCase((sbyte)-2, (ushort)0xC000)]
    [TestCase((sbyte)-1, (ushort)0xBC00)]
    [TestCase((sbyte)0, (ushort)0x0000)]
    [TestCase((sbyte)1, (ushort)0x3C00)]
    [TestCase((sbyte)42, (ushort)0x5140)]
    [TestCase(sbyte.MaxValue, (ushort)0x57F0)]
    public void ImplicitConversionFromSByte(sbyte value, ushort expectedBits)
    {
        Half actual = value;

        AssertBits(expectedBits, actual);
    }

    // Equality and hashing

    [Test]
    public void ZeroFromDifferentTypesIsEqual()
    {
        Half fromByte = (byte)0;
        Half fromSByte = (sbyte)0;

        AssertEqualAndSameHashCode(fromByte, fromSByte);
    }

    [Test]
    public void EqualValuesFromDifferentTypesHaveEqualHashCodes()
    {
        Half fromByte = (byte)42;
        Half fromSByte = (sbyte)42;

        AssertEqualAndSameHashCode(fromByte, fromSByte);
    }

    [Test]
    public void DifferentValuesAreNotEqual()
    {
        Half zero = (byte)0;
        Half one = (byte)1;
        Half minusOne = -1;

        Assert.IsFalse(zero == one);
        Assert.IsFalse(zero == minusOne);
        Assert.IsFalse(one == minusOne);
    }

    [Test]
    [SuppressMessage("ReSharper", "EqualExpressionComparison")]
    public void EqualityIsReflexive()
    {
        Half value = (byte)42;

#pragma warning disable CS1718 // comparison made to same variable
        Assert.IsTrue(value == value);
#pragma warning restore CS1718
    }

    [Test]
    public void EqualityIsSymmetric()
    {
        Half first = (byte)42;
        Half second = (sbyte)42;

        Assert.IsTrue(first == second);
        Assert.IsTrue(second == first);
    }

    [Test]
    public void EqualityIsTransitive()
    {
        Half first = (byte)42;
        Half second = (sbyte)42;
        var third = new Half(0x5140);

        Assert.IsTrue(first == second);
        Assert.IsTrue(second == third);
        Assert.IsTrue(first == third);
    }

    [Test]
    public void EqualValuesHaveEqualHashCodes()
    {
        Half first = (byte)42;
        var second = new Half(0x5140);

        AssertEqualAndSameHashCode(first, second);
    }

    [Test]
    public void GetHashCodeIsStable()
    {
        Half value = -42;

        var expected = value.GetHashCode();

        Assert.AreEqual(expected, value.GetHashCode());
        Assert.AreEqual(expected, value.GetHashCode());
    }

    [Test]
    public void PositiveAndNegativeZeroAreEqual()
    {
        var positiveZero = new Half(positiveZeroBits);
        var negativeZero = new Half(negativeZeroBits);

        AssertEqualAndSameHashCode(positiveZero, negativeZero);
    }

    [Test]
    public void PositiveAndNegativeZeroHaveDifferentBits()
    {
        var positiveZero = new Half(positiveZeroBits);
        var negativeZero = new Half(negativeZeroBits);

        positiveZero.Deconstruct(out var positiveBits);
        negativeZero.Deconstruct(out var negativeBits);

        Assert.AreEqual(positiveZeroBits, positiveBits);
        Assert.AreEqual(negativeZeroBits, negativeBits);
    }

    [Test]
    [SuppressMessage("ReSharper", "EqualExpressionComparison")]
    public void PositiveInfinityIsReflexivelyEqual()
    {
        var value = new Half(positiveInfinityBits);

#pragma warning disable CS1718 // comparison made to same variable
        Assert.IsTrue(value == value);
#pragma warning restore CS1718
    }

    [Test]
    [SuppressMessage("ReSharper", "EqualExpressionComparison")]
    public void NegativeInfinityIsReflexivelyEqual()
    {
        var value = new Half(negativeInfinityBits);

#pragma warning disable CS1718 // comparison made to same variable
        Assert.IsTrue(value == value);
#pragma warning restore CS1718
    }

    [Test]
    public void PositiveAndNegativeInfinityAreNotEqual()
    {
        var positive = new Half(positiveInfinityBits);
        var negative = new Half(negativeInfinityBits);

        Assert.IsFalse(positive == negative);
        Assert.IsFalse(negative == positive);
    }

    [Test]
    public void InfinityIsNotEqualToFiniteValues()
    {
        var infinity = new Half(positiveInfinityBits);
        var maximumFinite = new Half(0x7BFF);

        Assert.IsFalse(infinity == maximumFinite);
        Assert.IsFalse(maximumFinite == infinity);
    }

    [Test]
    public void DifferentNaNRepresentationsAreEqual()
    {
        var first = new Half(positiveNaNBits);
        var second = new Half(negativeNaNBits);
        var third = new Half(0x7D00);

        AssertEqualNaNs(first, second);
        AssertEqualNaNs(first, third);
    }

    [Test]
    public void PositiveAndNegativeSubnormalValuesAreNotEqual()
    {
        var positive = new Half(0x0001);
        var negative = new Half(0x8001);

        Assert.IsFalse(positive == negative);
        Assert.IsFalse(negative == positive);
    }

    [Test]
    public void DifferentSubnormalValuesAreNotEqual()
    {
        var first = new Half(0x0001);
        var second = new Half(0x0002);

        Assert.IsFalse(first == second);
    }

    [Test]
    public void SubnormalValuesAreNotEqualToZero()
    {
        var subnormal = new Half(0x0001);
        Half zero = (byte)0;

        Assert.IsFalse(subnormal == zero);
        Assert.IsFalse(zero == subnormal);
    }

    [Test]
    public void PositiveAndNegativeNormalValuesAreNotEqual()
    {
        var positive = new Half(0x3C00);
        var negative = new Half(0xBC00);

        Assert.IsFalse(positive == negative);
        Assert.IsFalse(negative == positive);
    }

    [Test]
    public void DifferentNormalValuesAreNotEqual()
    {
        var first = new Half(0x3C00);
        var second = new Half(0x4000);

        Assert.IsFalse(first == second);
    }

    [Test]
    public void NormalAndSubnormalValuesAreNotEqual()
    {
        var normal = new Half(0x0400);
        var subnormal = new Half(0x03FF);

        Assert.IsFalse(normal == subnormal);
    }

    [TestCase((ushort)0x0000)]
    [TestCase((ushort)0x8000)]
    [TestCase((ushort)0x0001)]
    [TestCase((ushort)0x03FF)]
    [TestCase((ushort)0x0400)]
    [TestCase((ushort)0x3C00)]
    [TestCase((ushort)0x7BFF)]
    [TestCase((ushort)0x7C00)]
    [TestCase((ushort)0x7E00)]
    [TestCase((ushort)0xFC00)]
    [TestCase((ushort)0xFE00)]
    [TestCase(ushort.MaxValue)]
    public void ConstructorPreservesBits(ushort bits)
    {
        var value = new Half(bits);

        AssertBits(bits, value);
    }

    [Test]
    public void NaNIsEqualToItself()
    {
        var value = new Half(positiveNaNBits);

        AssertEqualNaNs(value, value);
    }

    [Test]
    public void PositiveAndNegativeNaNsAreEqual()
    {
        var positive = new Half(positiveNaNBits);
        var negative = new Half(negativeNaNBits);

        AssertEqualNaNs(positive, negative);
    }

    [Test]
    public void NaNsWithDifferentPayloadsAreEqual()
    {
        var first = new Half(positiveNaNBits | 1);
        var second = new Half(positiveNaNBits | 123);

        AssertEqualNaNs(first, second);
    }

    [Test]
    public void QuietAndSignalingNaNsAreEqual()
    {
        var quiet = new Half(positiveNaNBits);
        var signaling = new Half(signalingNaNBits);

        AssertEqualNaNs(quiet, signaling);
    }

    [Test]
    public void NaNIsNotEqualToFiniteValues()
    {
        var nan = new Half(positiveNaNBits);
        Half zero = (byte)0;
        Half one = (byte)1;

        Assert.IsFalse(nan == zero);
        Assert.IsFalse(zero == nan);
        Assert.IsFalse(nan == one);
        Assert.IsFalse(one == nan);
    }

    [Test]
    public void NaNIsNotEqualToInfinity()
    {
        var nan = new Half(positiveNaNBits);
        var infinity = new Half(positiveInfinityBits);

        Assert.IsFalse(nan == infinity);
        Assert.IsFalse(infinity == nan);
    }
}