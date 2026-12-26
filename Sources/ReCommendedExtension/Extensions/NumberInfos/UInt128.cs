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
public readonly record struct UInt128 : IFormattable // todo: remove when available (used mostly for testing)
{
    internal static UInt128 MinValue => new(0, 0);

    public static UInt128 MaxValue => new(0xFFFF_FFFF_FFFF_FFFF, 0xFFFF_FFFF_FFFF_FFFF);

    public static explicit operator UInt128(int value)
    {
        var lower = (long)value;
        return new UInt128(unchecked((ulong)(lower >> 63)), unchecked((ulong)lower));
    }

    public static implicit operator UInt128(long value) => new(unchecked((ulong)(value >> 63)), unchecked((ulong)value));

    public static implicit operator UInt128(uint value) => new(0, value);

    public static implicit operator UInt128(ulong value) => new(0, value);

    public static UInt128 operator -(UInt128 x, UInt128 y)
    {
        var lower = x.lower - y.lower;
        var borrow = lower > x.lower ? 1ul : 0ul;

        var upper = x.upper - y.upper - borrow;

        return new UInt128(upper, lower);
    }

    public static bool operator <(UInt128 x, UInt128 y) => x.upper < y.upper || x.upper == y.upper && x.lower < y.lower;

    public static bool operator >(UInt128 x, UInt128 y) => x.upper > y.upper || x.upper == y.upper && x.lower > y.lower;

    readonly ulong lower;
    readonly ulong upper;

    public UInt128(ulong upper, ulong lower)
    {
        this.lower = lower;
        this.upper = upper;
    }

    [Pure]
    public BigInteger ToBigInteger() => (BigInteger)upper << 64 | lower;

    [EditorBrowsable(EditorBrowsableState.Never)]
    public void Deconstruct(out ulong upper, out ulong lower)
    {
        upper = this.upper;
        lower = this.lower;
    }

    public override int GetHashCode() => (lower, upper).GetHashCode();

    public bool Equals(UInt128 other) => (lower, upper) == (other.lower, other.upper);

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

            while (builder is ['0', ..])
            {
                builder.Remove(0, 1);
            }

            s = builder.ToString();
        }

        return s;
    }
}