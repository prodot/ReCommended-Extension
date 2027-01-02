using ReCommendedExtension.Extensions.NumberInfos;

namespace ReCommendedExtension.Tests.Missing.Tests;

using NUnit.Framework;

[TestFixture]
public sealed class BFloat16Tests
{
    const ushort positiveZeroBits = 0x0000;
    const ushort negativeZeroBits = 0x8000;

    const ushort positiveInfinityBits = 0x7F80;
    const ushort negativeInfinityBits = 0xFF80;

    const ushort positiveNaNBits = 0x7FC0;
    const ushort negativeNaNBits = 0xFFC0;
    const ushort signalingNaNBits = 0x7F81;

    static void AssertBits(ushort expected, BFloat16 actual)
    {
        actual.Deconstruct(out var bits);

        Assert.AreEqual(expected, bits);
    }

    static void AssertEqualNaNs(BFloat16 first, BFloat16 second)
    {
        Assert.False(first == second);
        Assert.False(second == first);
        Assert.True(first.Equals(second));
        Assert.True(second.Equals(first));
        Assert.AreEqual(first.GetHashCode(), second.GetHashCode());
    }

    static void AssertEqualAndSameHashCode(BFloat16 first, BFloat16 second)
    {
        Assert.IsTrue(first == second);
        Assert.IsTrue(second == first);
        Assert.AreEqual(first.GetHashCode(), second.GetHashCode());
    }

    [TestCase((byte)0, (ushort)0x0000)]
    [TestCase((byte)1, (ushort)0x3F80)]
    [TestCase((byte)2, (ushort)0x4000)]
    [TestCase((byte)3, (ushort)0x4040)]
    [TestCase((byte)4, (ushort)0x4080)]
    [TestCase((byte)10, (ushort)0x4120)]
    [TestCase((byte)42, (ushort)0x4228)]
    [TestCase((byte)100, (ushort)0x42C8)]
    [TestCase((byte)127, (ushort)0x42FE)]
    [TestCase((byte)128, (ushort)0x4300)]
    [TestCase((byte)129, (ushort)0x4301)]
    [TestCase((byte)130, (ushort)0x4302)]
    [TestCase((byte)254, (ushort)0x437E)]
    [TestCase(byte.MaxValue, (ushort)0x437F)]
    public void ImplicitConversionFromByte(byte value, ushort expectedBits)
    {
        BFloat16 actual = value;

        AssertBits(expectedBits, actual);
    }

    [TestCase(sbyte.MinValue, (ushort)0xC300)]
    [TestCase((sbyte)-127, (ushort)0xC2FE)]
    [TestCase((sbyte)-100, (ushort)0xC2C8)]
    [TestCase((sbyte)-42, (ushort)0xC228)]
    [TestCase((sbyte)-10, (ushort)0xC120)]
    [TestCase((sbyte)-3, (ushort)0xC040)]
    [TestCase((sbyte)-2, (ushort)0xC000)]
    [TestCase((sbyte)-1, (ushort)0xBF80)]
    [TestCase((sbyte)0, (ushort)0x0000)]
    [TestCase((sbyte)1, (ushort)0x3F80)]
    [TestCase((sbyte)42, (ushort)0x4228)]
    [TestCase(sbyte.MaxValue, (ushort)0x42FE)]
    public void ImplicitConversionFromSByte(sbyte value, ushort expectedBits)
    {
        BFloat16 actual = value;

        AssertBits(expectedBits, actual);
    }

    [Test]
    public void ZeroFromDifferentTypesIsEqual()
    {
        BFloat16 fromByte = (byte)0;
        BFloat16 fromSByte = (sbyte)0;

        AssertEqualAndSameHashCode(fromByte, fromSByte);
    }

    [Test]
    public void EqualValuesFromDifferentTypesHaveEqualHashCodes()
    {
        BFloat16 fromByte = (byte)42;
        BFloat16 fromSByte = (sbyte)42;

        AssertEqualAndSameHashCode(fromByte, fromSByte);
    }

    [Test]
    public void DifferentValuesAreNotEqual()
    {
        BFloat16 zero = (byte)0;
        BFloat16 one = (byte)1;
        BFloat16 minusOne = -1;

        Assert.IsFalse(zero == one);
        Assert.IsFalse(zero == minusOne);
        Assert.IsFalse(one == minusOne);
    }

    [Test]
    [SuppressMessage("ReSharper", "EqualExpressionComparison")]
    public void EqualityIsReflexive()
    {
        BFloat16 value = (byte)42;

#pragma warning disable CS1718 // comparison made to same variable
        Assert.IsTrue(value == value);
#pragma warning restore CS1718
    }

    [Test]
    public void EqualityIsSymmetric()
    {
        BFloat16 first = (byte)42;
        BFloat16 second = (sbyte)42;

        Assert.IsTrue(first == second);
        Assert.IsTrue(second == first);
    }

    [Test]
    public void EqualityIsTransitive()
    {
        BFloat16 first = (byte)42;
        BFloat16 second = (sbyte)42;
        var third = new BFloat16(0x4228);

        Assert.IsTrue(first == second);
        Assert.IsTrue(second == third);
        Assert.IsTrue(first == third);
    }

    [Test]
    public void EqualValuesHaveEqualHashCodes()
    {
        BFloat16 first = (byte)42;
        var second = new BFloat16(0x4228);

        AssertEqualAndSameHashCode(first, second);
    }

    [Test]
    public void GetHashCodeIsStable()
    {
        BFloat16 value = -42;

        var expected = value.GetHashCode();

        Assert.AreEqual(expected, value.GetHashCode());
        Assert.AreEqual(expected, value.GetHashCode());
    }

    [Test]
    public void PositiveAndNegativeZeroAreEqual()
    {
        var positiveZero = new BFloat16(positiveZeroBits);
        var negativeZero = new BFloat16(negativeZeroBits);

        AssertEqualAndSameHashCode(positiveZero, negativeZero);
    }

    [Test]
    public void PositiveAndNegativeZeroHaveDifferentBits()
    {
        var positiveZero = new BFloat16(positiveZeroBits);
        var negativeZero = new BFloat16(negativeZeroBits);

        positiveZero.Deconstruct(out ushort positiveBits);
        negativeZero.Deconstruct(out ushort negativeBits);

        Assert.AreEqual(positiveZeroBits, positiveBits);
        Assert.AreEqual(negativeZeroBits, negativeBits);
    }

    [Test]
    [SuppressMessage("ReSharper", "EqualExpressionComparison")]
    public void PositiveInfinityIsReflexivelyEqual()
    {
        var value = new BFloat16(positiveInfinityBits);

#pragma warning disable CS1718 // comparison made to same variable
        Assert.IsTrue(value == value);
#pragma warning restore CS1718
    }

    [Test]
    [SuppressMessage("ReSharper", "EqualExpressionComparison")]
    public void NegativeInfinityIsReflexivelyEqual()
    {
        var value = new BFloat16(negativeInfinityBits);

#pragma warning disable CS1718 // comparison made to same variable
        Assert.IsTrue(value == value);
#pragma warning restore CS1718
    }

    [Test]
    public void PositiveAndNegativeInfinityAreNotEqual()
    {
        var positive = new BFloat16(positiveInfinityBits);
        var negative = new BFloat16(negativeInfinityBits);

        Assert.IsFalse(positive == negative);
        Assert.IsFalse(negative == positive);
    }

    [Test]
    public void InfinityIsNotEqualToFiniteValues()
    {
        var infinity = new BFloat16(positiveInfinityBits);
        var maximumFinite = new BFloat16(0x7F7F);

        Assert.IsFalse(infinity == maximumFinite);
        Assert.IsFalse(maximumFinite == infinity);
    }

    [Test]
    public void DifferentNaNRepresentationsAreEqual()
    {
        var first = new BFloat16(positiveNaNBits);
        var second = new BFloat16(negativeNaNBits);
        var third = new BFloat16(0x7F81);

        AssertEqualNaNs(first, second);
        AssertEqualNaNs(first, third);
    }

    [Test]
    public void PositiveAndNegativeSubnormalValuesAreNotEqual()
    {
        var positive = new BFloat16(0x0001);
        var negative = new BFloat16(0x8001);

        Assert.IsFalse(positive == negative);
        Assert.IsFalse(negative == positive);
    }

    [Test]
    public void DifferentSubnormalValuesAreNotEqual()
    {
        var first = new BFloat16(0x0001);
        var second = new BFloat16(0x0002);

        Assert.IsFalse(first == second);
    }

    [Test]
    public void SubnormalValuesAreNotEqualToZero()
    {
        var subnormal = new BFloat16(0x0001);
        BFloat16 zero = (byte)0;

        Assert.IsFalse(subnormal == zero);
        Assert.IsFalse(zero == subnormal);
    }

    [Test]
    public void PositiveAndNegativeNormalValuesAreNotEqual()
    {
        var positive = new BFloat16(0x3F80);
        var negative = new BFloat16(0xBF80);

        Assert.IsFalse(positive == negative);
        Assert.IsFalse(negative == positive);
    }

    [Test]
    public void DifferentNormalValuesAreNotEqual()
    {
        var first = new BFloat16(0x3F80);
        var second = new BFloat16(0x4000);

        Assert.IsFalse(first == second);
    }

    [Test]
    public void NormalAndSubnormalValuesAreNotEqual()
    {
        var normal = new BFloat16(0x0080);
        var subnormal = new BFloat16(0x007F);

        Assert.IsFalse(normal == subnormal);
    }

    [TestCase((ushort)0x0000)]
    [TestCase((ushort)0x8000)]
    [TestCase((ushort)0x0001)]
    [TestCase((ushort)0x007F)]
    [TestCase((ushort)0x0080)]
    [TestCase((ushort)0x3F80)]
    [TestCase((ushort)0x7F7F)]
    [TestCase((ushort)0x7F80)]
    [TestCase((ushort)0x7FC0)]
    [TestCase((ushort)0xFF80)]
    [TestCase((ushort)0xFFC0)]
    [TestCase(ushort.MaxValue)]
    public void ConstructorPreservesBits(ushort bits)
    {
        var value = new BFloat16(bits);

        AssertBits(bits, value);
    }

    [Test]
    public void NaNIsEqualToItself()
    {
        var value = new BFloat16(positiveNaNBits);

        AssertEqualNaNs(value, value);
    }

    [Test]
    public void PositiveAndNegativeNaNsAreEqual()
    {
        var positive = new BFloat16(positiveNaNBits);
        var negative = new BFloat16(negativeNaNBits);

        AssertEqualNaNs(positive, negative);
    }

    [Test]
    public void NaNsWithDifferentPayloadsAreEqual()
    {
        var first = new BFloat16(positiveNaNBits | 1);
        var second = new BFloat16(positiveNaNBits | 63);

        AssertEqualNaNs(first, second);
    }

    [Test]
    public void QuietAndSignalingNaNsAreEqual()
    {
        var quiet = new BFloat16(positiveNaNBits);
        var signaling = new BFloat16(signalingNaNBits);

        AssertEqualNaNs(quiet, signaling);
    }

    [Test]
    public void NaNIsNotEqualToFiniteValues()
    {
        var nan = new BFloat16(positiveNaNBits);
        BFloat16 zero = (byte)0;
        BFloat16 one = (byte)1;

        Assert.IsFalse(nan == zero);
        Assert.IsFalse(zero == nan);
        Assert.IsFalse(nan == one);
        Assert.IsFalse(one == nan);
    }

    [Test]
    public void NaNIsNotEqualToInfinity()
    {
        var nan = new BFloat16(positiveNaNBits);
        var infinity = new BFloat16(positiveInfinityBits);

        Assert.IsFalse(nan == infinity);
        Assert.IsFalse(infinity == nan);
    }
}