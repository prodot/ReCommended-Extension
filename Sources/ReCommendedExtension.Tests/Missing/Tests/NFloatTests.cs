using ReCommendedExtension.Extensions.NumberInfos;

namespace ReCommendedExtension.Tests.Missing.Tests;

using System;
using NUnit.Framework;

[TestFixture]
public sealed class NFloatTests
{
    static void AssertEqualAndSameHashCode(NFloat first, NFloat second)
    {
        Assert.IsTrue(first == second);
        Assert.IsTrue(second == first);
        Assert.AreEqual(first.GetHashCode(), second.GetHashCode());
    }

    static void AssertNotEqual(NFloat first, NFloat second)
    {
        Assert.IsFalse(first == second);
        Assert.IsFalse(second == first);
    }

    static void AssertEqualNaNs(NFloat first, NFloat second)
    {
        Assert.False(first == second);
        Assert.False(second == first);
        Assert.True(first.Equals(second));
        Assert.True(second.Equals(first));
        Assert.AreEqual(first.GetHashCode(), second.GetHashCode());
    }

    [TestCase(0f)]
    [TestCase(1f)]
    [TestCase(-1f)]
    [TestCase(0.5f)]
    [TestCase(-0.5f)]
    [TestCase(123.456f)]
    [TestCase(float.MinValue)]
    [TestCase(float.MaxValue)]
    [TestCase(float.Epsilon)]
    public void ConstructorFromSingle(float value)
    {
        var first = new NFloat(value);
        NFloat second = value;

        AssertEqualAndSameHashCode(first, second);
    }

    [TestCase(0.0)]
    [TestCase(1.0)]
    [TestCase(-1.0)]
    [TestCase(0.5)]
    [TestCase(-0.5)]
    [TestCase(123.456)]
    [TestCase(double.MinValue)]
    [TestCase(double.MaxValue)]
    [TestCase(double.Epsilon)]
    public void ConstructorFromDouble(double value)
    {
        var first = new NFloat(value);
        var second = (NFloat)value;

        AssertEqualAndSameHashCode(first, second);
    }

    [TestCase(byte.MinValue)]
    [TestCase((byte)1)]
    [TestCase((byte)42)]
    [TestCase(byte.MaxValue)]
    public void ImplicitConversionFromByte(byte value)
    {
        NFloat actual = value;
        var expected = new NFloat((double)value);

        AssertEqualAndSameHashCode(expected, actual);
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
        NFloat actual = value;
        var expected = new NFloat((double)value);

        AssertEqualAndSameHashCode(expected, actual);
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
        NFloat actual = value;
        var expected = new NFloat((double)value);

        AssertEqualAndSameHashCode(expected, actual);
    }

    [TestCase(ushort.MinValue)]
    [TestCase((ushort)1)]
    [TestCase((ushort)12345)]
    [TestCase(ushort.MaxValue)]
    public void ImplicitConversionFromUInt16(ushort value)
    {
        NFloat actual = value;
        var expected = new NFloat((double)value);

        AssertEqualAndSameHashCode(expected, actual);
    }

    [TestCase(int.MinValue)]
    [TestCase(-16_777_217)]
    [TestCase(-16_777_216)]
    [TestCase(-1)]
    [TestCase(0)]
    [TestCase(1)]
    [TestCase(16_777_216)]
    [TestCase(16_777_217)]
    [TestCase(int.MaxValue)]
    public void ImplicitConversionFromInt32(int value)
    {
        NFloat actual = value;
        var expected = new NFloat((double)value);

        AssertEqualAndSameHashCode(expected, actual);
    }

    [TestCase(uint.MinValue)]
    [TestCase(1u)]
    [TestCase(16_777_216u)]
    [TestCase(16_777_217u)]
    [TestCase(uint.MaxValue)]
    public void ImplicitConversionFromUInt32(uint value)
    {
        NFloat actual = value;
        var expected = new NFloat((double)value);

        AssertEqualAndSameHashCode(expected, actual);
    }

    [TestCase(long.MinValue)]
    [TestCase(-9_007_199_254_740_993L)]
    [TestCase(-9_007_199_254_740_992L)]
    [TestCase(-1L)]
    [TestCase(0L)]
    [TestCase(1L)]
    [TestCase(9_007_199_254_740_992L)]
    [TestCase(9_007_199_254_740_993L)]
    [TestCase(long.MaxValue)]
    public void ImplicitConversionFromInt64(long value)
    {
        NFloat actual = value;

        var rounded = (double)value;
        var expected = new NFloat(rounded);

        AssertEqualAndSameHashCode(expected, actual);
    }

    [TestCase(ulong.MinValue)]
    [TestCase(1UL)]
    [TestCase(9_007_199_254_740_992UL)]
    [TestCase(9_007_199_254_740_993UL)]
    [TestCase(ulong.MaxValue)]
    public void ImplicitConversionFromUInt64(ulong value)
    {
        NFloat actual = value;

        var rounded = (double)value;
        var expected = new NFloat(rounded);

        AssertEqualAndSameHashCode(expected, actual);
    }

    [TestCase(char.MinValue)]
    [TestCase('A')]
    [TestCase('\u1234')]
    [TestCase(char.MaxValue)]
    public void ImplicitConversionFromChar(char value)
    {
        NFloat actual = value;
        var expected = new NFloat((double)value);

        AssertEqualAndSameHashCode(expected, actual);
    }

    [TestCase(0f)]
    [TestCase(1f)]
    [TestCase(-1f)]
    [TestCase(0.1f)]
    [TestCase(-0.1f)]
    [TestCase(float.Epsilon)]
    [TestCase(float.MinValue)]
    [TestCase(float.MaxValue)]
    [TestCase(float.PositiveInfinity)]
    [TestCase(float.NegativeInfinity)]
    public void ImplicitConversionFromSingle(float value)
    {
        NFloat actual = value;
        var expected = new NFloat(value);

        AssertEqualAndSameHashCode(expected, actual);
    }

    [Test]
    public void ImplicitConversionFromNativeInt()
    {
        nint[] values = [0, 1, -1, int.MinValue, int.MaxValue];

        foreach (var value in values)
        {
            NFloat actual = value;
            var expected = new NFloat((double)value);

            AssertEqualAndSameHashCode(expected, actual);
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

        NFloat actualMinimum = minimum;
        NFloat actualMaximum = maximum;

        AssertEqualAndSameHashCode(new NFloat((double)long.MinValue), actualMinimum);
        AssertEqualAndSameHashCode(new NFloat((double)long.MaxValue), actualMaximum);
    }

    [Test]
    public void ImplicitConversionFromNativeUInt()
    {
        nuint[] values = [0, 1, uint.MaxValue];

        foreach (var value in values)
        {
            NFloat actual = value;
            var expected = new NFloat((double)value);

            AssertEqualAndSameHashCode(expected, actual);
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

        NFloat actual = value;
        var expected = new NFloat((double)ulong.MaxValue);

        AssertEqualAndSameHashCode(expected, actual);
    }

    [TestCase(0.0)]
    [TestCase(1.0)]
    [TestCase(-1.0)]
    [TestCase(0.1)]
    [TestCase(-0.1)]
    [TestCase(123.456789)]
    [TestCase(double.Epsilon)]
    [TestCase(double.MinValue)]
    [TestCase(double.MaxValue)]
    [TestCase(double.PositiveInfinity)]
    [TestCase(double.NegativeInfinity)]
    public void ExplicitConversionFromDouble(double value)
    {
        var actual = (NFloat)value;
        var expected = new NFloat(value);

        AssertEqualAndSameHashCode(expected, actual);
    }

    [Test]
    public void PrecisionDependsOnArchitecture()
    {
        const double value = 16_777_217.0;

        var actual = new NFloat(value);
        var rounded = new NFloat(16_777_216.0);

        switch (IntPtr.Size)
        {
            case 4: AssertEqualAndSameHashCode(rounded, actual); break;
            case 8: AssertNotEqual(rounded, actual); break;
        }
    }

    [Test]
    public void DoublePrecisionDependsOnArchitecture()
    {
        const double value = 9_007_199_254_740_992.0;
        const double next = 9_007_199_254_740_994.0;

        var first = new NFloat(value);
        var second = new NFloat(next);

        switch (IntPtr.Size)
        {
            case 4: AssertEqualAndSameHashCode(first, second); break;
            case 8: AssertNotEqual(first, second); break;
        }
    }

    [Test]
    public void DoubleEpsilonDependsOnArchitecture()
    {
        var epsilon = new NFloat(double.Epsilon);
        var zero = new NFloat(0.0);

        switch (IntPtr.Size)
        {
            case 4: AssertEqualAndSameHashCode(zero, epsilon); break;
            case 8: AssertNotEqual(zero, epsilon); break;
        }
    }

    [Test]
    public void DoubleMaxValueDependsOnArchitecture()
    {
        var value = new NFloat(double.MaxValue);
        var infinity = new NFloat(double.PositiveInfinity);

        switch (IntPtr.Size)
        {
            case 4: AssertEqualAndSameHashCode(infinity, value); break;
            case 8: AssertNotEqual(infinity, value); break;
        }
    }

    [Test]
    public void ZeroFromDifferentTypesIsEqual()
    {
        NFloat expected = (byte)0;

        AssertEqualAndSameHashCode(expected, (sbyte)0);
        AssertEqualAndSameHashCode(expected, (short)0);
        AssertEqualAndSameHashCode(expected, (ushort)0);
        AssertEqualAndSameHashCode(expected, 0);
        AssertEqualAndSameHashCode(expected, (uint)0);
        AssertEqualAndSameHashCode(expected, (long)0);
        AssertEqualAndSameHashCode(expected, (ulong)0);
        AssertEqualAndSameHashCode(expected, (nint)0);
        AssertEqualAndSameHashCode(expected, (nuint)0);
        AssertEqualAndSameHashCode(expected, '\0');
        AssertEqualAndSameHashCode(expected, 0f);
        AssertEqualAndSameHashCode(expected, new NFloat(0.0));
    }

    [Test]
    public void EqualValuesFromDifferentTypesHaveEqualHashCodes()
    {
        NFloat expected = (byte)42;

        AssertEqualAndSameHashCode(expected, (sbyte)42);
        AssertEqualAndSameHashCode(expected, (short)42);
        AssertEqualAndSameHashCode(expected, (ushort)42);
        AssertEqualAndSameHashCode(expected, 42);
        AssertEqualAndSameHashCode(expected, (uint)42);
        AssertEqualAndSameHashCode(expected, (long)42);
        AssertEqualAndSameHashCode(expected, (ulong)42);
        AssertEqualAndSameHashCode(expected, (nint)42);
        AssertEqualAndSameHashCode(expected, (nuint)42);
        AssertEqualAndSameHashCode(expected, (char)42);
        AssertEqualAndSameHashCode(expected, 42f);
        AssertEqualAndSameHashCode(expected, new NFloat(42.0));
    }

    [Test]
    public void DifferentValuesAreNotEqual()
    {
        var zero = new NFloat(0.0);
        var one = new NFloat(1.0);
        var minusOne = new NFloat(-1.0);

        AssertNotEqual(zero, one);
        AssertNotEqual(zero, minusOne);
        AssertNotEqual(one, minusOne);
    }

    [Test]
    [SuppressMessage("ReSharper", "EqualExpressionComparison")]
    public void EqualityIsReflexive()
    {
        var value = new NFloat(42.0);

#pragma warning disable CS1718 // comparison made to same variable
        Assert.IsTrue(value == value);
#pragma warning restore CS1718
    }

    [Test]
    public void EqualityIsSymmetric()
    {
        NFloat first = (byte)42;
        var second = new NFloat(42.0);

        Assert.IsTrue(first == second);
        Assert.IsTrue(second == first);
    }

    [Test]
    public void EqualityIsTransitive()
    {
        NFloat first = (byte)42;
        NFloat second = 42f;
        var third = new NFloat(42.0);

        Assert.IsTrue(first == second);
        Assert.IsTrue(second == third);
        Assert.IsTrue(first == third);
    }

    [Test]
    public void GetHashCodeIsStable()
    {
        var value = new NFloat(-12345.6789);

        var expected = value.GetHashCode();

        Assert.AreEqual(expected, value.GetHashCode());
        Assert.AreEqual(expected, value.GetHashCode());
    }

    [Test]
    public void PositiveAndNegativeZeroAreEqual()
    {
        var positiveZero = new NFloat(0.0);
        var negativeZero = new NFloat(-0.0);

        AssertEqualAndSameHashCode(positiveZero, negativeZero);
    }

    [Test]
    public void PositiveAndNegativeZeroFromSingleAreEqual()
    {
        var positiveZero = new NFloat(0f);
        var negativeZero = new NFloat(-0f);

        AssertEqualAndSameHashCode(positiveZero, negativeZero);
    }

    [Test]
    [SuppressMessage("ReSharper", "EqualExpressionComparison")]
    public void PositiveInfinityIsReflexivelyEqual()
    {
        var value = new NFloat(double.PositiveInfinity);

#pragma warning disable CS1718 // comparison made to same variable
        Assert.IsTrue(value == value);
#pragma warning restore CS1718
    }

    [Test]
    [SuppressMessage("ReSharper", "EqualExpressionComparison")]
    public void NegativeInfinityIsReflexivelyEqual()
    {
        var value = new NFloat(double.NegativeInfinity);

#pragma warning disable CS1718 // comparison made to same variable
        Assert.IsTrue(value == value);
#pragma warning restore CS1718
    }

    [Test]
    public void PositiveAndNegativeInfinityAreNotEqual()
    {
        var positive = new NFloat(double.PositiveInfinity);
        var negative = new NFloat(double.NegativeInfinity);

        AssertNotEqual(positive, negative);
    }

    [Test]
    public void InfinityIsNotEqualToFiniteValues()
    {
        var infinity = new NFloat(double.PositiveInfinity);
        var finite = new NFloat(1.0);

        AssertNotEqual(infinity, finite);
    }

    [Test]
    public void NaNFromSingleAndDoubleAreEqual()
    {
        var first = new NFloat(float.NaN);
        var second = new NFloat(double.NaN);

        AssertEqualNaNs(first, second);
    }

    [Test]
    public void NaNWithDifferentPayloadsAreEqual()
    {
        var firstNaN = BitConverter.Int64BitsToDouble(unchecked((long)0x7FF8_0000_0000_0001UL));
        var secondNaN = BitConverter.Int64BitsToDouble(unchecked((long)0xFFF8_0000_0000_0002UL));

        var first = new NFloat(firstNaN);
        var second = new NFloat(secondNaN);

        AssertEqualNaNs(first, second);
    }

    [TestCase(0f)]
    [TestCase(1f)]
    [TestCase(-1f)]
    [TestCase(0.5f)]
    [TestCase(-0.5f)]
    [TestCase(0.1f)]
    [TestCase(-0.1f)]
    [TestCase(123.456f)]
    [TestCase(float.Epsilon)]
    [TestCase(float.MinValue)]
    [TestCase(float.MaxValue)]
    public void ImplicitConversionToDoubleFromSingle(float value)
    {
        var source = new NFloat(value);

        double actual = source;

        Assert.AreEqual((double)value, actual);
    }

    [TestCase(0.0)]
    [TestCase(1.0)]
    [TestCase(-1.0)]
    [TestCase(0.5)]
    [TestCase(-0.5)]
    [TestCase(0.1)]
    [TestCase(-0.1)]
    [TestCase(123.456789)]
    [TestCase(double.Epsilon)]
    [TestCase(double.MinValue)]
    [TestCase(double.MaxValue)]
    public void ImplicitConversionToDoubleFromDouble(double value)
    {
        var source = new NFloat(value);

        double actual = source;
        var expected = IntPtr.Size switch
        {
            4 => (float)value,
            8 => value,
            _ => throw new PlatformNotSupportedException(),
        };

        Assert.AreEqual(expected, actual);
    }

    [Test]
    public void ImplicitConversionToDoublePreservesSinglePrecision()
    {
        const float value = 0.1f;

        var source = new NFloat(value);

        double actual = source;

        Assert.AreEqual((double)value, actual);
        Assert.AreNotEqual(0.1, actual);
    }

    [Test]
    public void ImplicitConversionToDoublePreservesArchitectureDependentPrecision()
    {
        const double value = 16_777_217.0;

        var source = new NFloat(value);

        double actual = source;

        Assert.AreEqual(
            IntPtr.Size switch
            {
                4 => 16_777_216.0,
                8 => value,
                _ => throw new PlatformNotSupportedException(),
            },
            actual);
    }

    [Test]
    public void ImplicitConversionToDoublePreservesDoublePrecisionOnX64()
    {
        if (IntPtr.Size != 8)
        {
            Assert.Ignore("Requires a 64-bit process.");
        }

        const double value = 9_007_199_254_740_994.0;

        var source = new NFloat(value);

        double actual = source;

        Assert.AreEqual(value, actual);
    }

    [Test]
    public void ImplicitConversionToDoublePreservesPositiveInfinity()
    {
        var source = new NFloat(double.PositiveInfinity);

        double actual = source;

        Assert.AreEqual(double.PositiveInfinity, actual);
    }

    [Test]
    public void ImplicitConversionToDoublePreservesNegativeInfinity()
    {
        var source = new NFloat(double.NegativeInfinity);

        double actual = source;

        Assert.AreEqual(double.NegativeInfinity, actual);
    }

    [Test]
    public void ImplicitConversionToDoublePreservesNaN()
    {
        var source = new NFloat(double.NaN);

        double actual = source;

        Assert.IsTrue(actual is double.NaN);
    }

    [Test]
    public void ImplicitConversionToDoublePreservesPositiveZero()
    {
        var source = new NFloat(0.0);

        double actual = source;

        Assert.AreEqual(BitConverter.DoubleToInt64Bits(0.0), BitConverter.DoubleToInt64Bits(actual));
    }

    [Test]
    public void ImplicitConversionToDoublePreservesNegativeZero()
    {
        var source = new NFloat(BitConverter.Int64BitsToDouble(unchecked((long)0x8000_0000_0000_0000)));

        double actual = source;

        Assert.AreEqual(unchecked((long)0x8000_0000_0000_0000), BitConverter.DoubleToInt64Bits(actual));
    }

    [Test]
    public void ImplicitConversionToDoublePreservesSmallestPositiveSubnormal()
    {
        var source = IntPtr.Size switch
        {
            4 => new NFloat(float.Epsilon),
            8 => new NFloat(double.Epsilon),
            _ => throw new PlatformNotSupportedException(),
        };

        double actual = source;

        Assert.AreEqual(
            IntPtr.Size switch
            {
                4 => float.Epsilon,
                8 => double.Epsilon,
                _ => throw new PlatformNotSupportedException(),
            },
            actual);
    }

    [Test]
    public void NaNIsEqualToItself()
    {
        var value = new NFloat(double.NaN);

        AssertEqualNaNs(value, value);
    }

    [Test]
    public void PositiveAndNegativeNaNsAreEqual()
    {
        var positive = new NFloat(double.NaN);
        var negative = new NFloat(BitConverter.Int64BitsToDouble(unchecked((long)0xFFF8_0000_0000_0000)));

        AssertEqualNaNs(positive, negative);
    }

    [Test]
    public void NaNsWithDifferentPayloadsAreEqual()
    {
        switch (IntPtr.Size)
        {
            case 4:
            {
                var firstNaN = BitConverter.ToSingle(BitConverter.GetBytes(0x7FC0_0001u), 0);
                var secondNaN = BitConverter.ToSingle(BitConverter.GetBytes(0x7FC0_1234u), 0);

                AssertEqualNaNs(new NFloat(firstNaN), new NFloat(secondNaN));
                break;
            }

            case 8:
            {
                var firstNaN = BitConverter.Int64BitsToDouble(unchecked((long)0x7FF8_0000_0000_0001ul));
                var secondNaN = BitConverter.Int64BitsToDouble(unchecked((long)0x7FF8_0000_0000_1234ul));

                AssertEqualNaNs(new NFloat(firstNaN), new NFloat(secondNaN));
                break;
            }
        }
    }

    [Test]
    public void QuietAndSignalingNaNsAreEqual()
    {
        switch (IntPtr.Size)
        {
            case 4:
            {
                var quietNaN = BitConverter.ToSingle(BitConverter.GetBytes(0x7FC0_0000u), 0);
                var signalingNaN = BitConverter.ToSingle(BitConverter.GetBytes(0x7F80_0001u), 0);

                AssertEqualNaNs(new NFloat(quietNaN), new NFloat(signalingNaN));
                break;
            }

            case 8:
            {
                var quietNaN = BitConverter.Int64BitsToDouble(unchecked((long)0x7FF8_0000_0000_0000ul));
                var signalingNaN = BitConverter.Int64BitsToDouble(unchecked((long)0x7FF0_0000_0000_0001ul));

                AssertEqualNaNs(new NFloat(quietNaN), new NFloat(signalingNaN));
                break;
            }
        }
    }

    [Test]
    public void NaNIsNotEqualToFiniteValues()
    {
        var nan = new NFloat(double.NaN);
        var zero = new NFloat(0.0);
        var one = new NFloat(1.0);

        Assert.IsFalse(nan == zero);
        Assert.IsFalse(zero == nan);
        Assert.IsFalse(nan == one);
        Assert.IsFalse(one == nan);
    }

    [Test]
    public void NaNIsNotEqualToInfinity()
    {
        var nan = new NFloat(double.NaN);
        var infinity = new NFloat(double.PositiveInfinity);

        Assert.IsFalse(nan == infinity);
        Assert.IsFalse(infinity == nan);
    }
}