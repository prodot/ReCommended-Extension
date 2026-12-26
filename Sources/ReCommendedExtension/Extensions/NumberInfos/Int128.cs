using System.ComponentModel;
using System.Globalization;
using System.Numerics;
using System.Text;

namespace ReCommendedExtension.Extensions.NumberInfos;

/// <remarks>
/// Original code from <see href="https://github.com/dotnet/dotnet"/><para/>
/// License: MIT<para/>
/// Copyright (c) .NET Foundation and Contributors
/// </remarks>
public readonly record struct Int128 : IFormattable // todo: remove when available (used mostly for testing)
{
    public static Int128 MinValue => new(0x8000_0000_0000_0000, 0);

    public static Int128 MaxValue => new(0x7FFF_FFFF_FFFF_FFFF, 0xFFFF_FFFF_FFFF_FFFF);

    public static implicit operator Int128(ushort value) => new(0, value);

    public static implicit operator Int128(int value)
    {
        var lower = (long)value;
        return new Int128(unchecked((ulong)(lower >> 63)), unchecked((ulong)lower));
    }

    public static implicit operator Int128(long value) => new(unchecked((ulong)(value >> 63)), unchecked((ulong)value));

    public static implicit operator Int128(uint value) => new(0, value);

    public static implicit operator Int128(ulong value) => new(0, value);

    public static Int128 operator -(Int128 x, Int128 y)
    {
        unchecked
        {
            var lower = x.lower - y.lower;
            var upper = x.upper - y.upper;

            if (lower > x.lower)
            {
                upper--;
            }

            return new Int128(upper, lower);
        }
    }

    public static bool operator <(Int128 x, Int128 y)
        => unchecked((long)x.upper) < unchecked((long)y.upper) || x.upper == y.upper && x.lower < y.lower;

    public static bool operator >(Int128 x, Int128 y)
        => unchecked((long)x.upper) > unchecked((long)y.upper) || x.upper == y.upper && x.lower > y.lower;

    readonly ulong lower;
    readonly ulong upper;

    public Int128(ulong upper, ulong lower)
    {
        this.lower = lower;
        this.upper = upper;
    }

    [Pure]
    public BigInteger ToBigInteger()
    {
        var bigInt = (BigInteger)upper << 64 | lower;

        if ((upper & MinValue.upper) != 0)
        {
            bigInt -= BigInteger.One << 128;
        }

        return bigInt;
    }

    [EditorBrowsable(EditorBrowsableState.Never)]
    public void Deconstruct(out ulong upper, out ulong lower)
    {
        upper = this.upper;
        lower = this.lower;
    }

    public override int GetHashCode() => (lower, upper).GetHashCode();

    public bool Equals(Int128 other) => (lower, upper) == (other.lower, other.upper);

    public override string ToString() => ToString(null, NumberFormatInfo.CurrentInfo);

    [Pure]
    public string ToString(string? format) => ToString(format, NumberFormatInfo.CurrentInfo);

    [Pure]
    public string ToString(IFormatProvider? provider) => ToString(null, provider);

    public string ToString(string? format, IFormatProvider? provider)
    {
        if (upper == 0)
        {
            return lower.ToString(format, provider);
        }

        var value = ToBigInteger();

        var s = format is { } ? value.ToString(format, provider) ?? value.ToString(provider) : value.ToString(provider);

        if (format is ['G' or 'g' or 'D' or 'd', _, ..]) // remove leading zeros
        {
            var builder = new StringBuilder(s);

            if (this < 0)
            {
                while (builder is [_, '0', ..])
                {
                    builder.Remove(1, 1);
                }
            }
            else
            {
                while (builder is ['0', ..])
                {
                    builder.Remove(0, 1);
                }
            }

            s = builder.ToString();
        }

        return s;
    }
}