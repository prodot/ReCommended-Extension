using System.ComponentModel;
using System.Globalization;

namespace ReCommendedExtension.Extensions.NumberInfos;

public readonly record struct UInt128 : IFormattable // todo: remove when available (used mostly for testing)
{
    public static UInt128 MinValue => new(0, 0);

    public static UInt128 MaxValue => new(ulong.MaxValue, ulong.MaxValue);

    public static explicit operator UInt128(int value)
    {
        var lower = (long)value;
        return new UInt128(unchecked((ulong)(lower >> 63)), unchecked((ulong)lower));
    }

    public static implicit operator UInt128(byte value) => new(0, value);

    public static implicit operator UInt128(ushort value) => new(0, value);

    public static implicit operator UInt128(uint value) => new(0, value);

    public static implicit operator UInt128(ulong value) => new(0, value);

    public static implicit operator UInt128(nuint value) => (ulong)value;

    public static implicit operator UInt128(char value) => new(0, value);

    public static UInt128 operator -(UInt128 x, UInt128 y)
    {
        var lower = unchecked(x.lower - y.lower);
        var borrow = x.lower < y.lower ? 1ul : 0ul;
        var upper = unchecked(x.upper - y.upper - borrow);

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

    public string ToString(string? format, IFormatProvider? provider) => FormattableToString?.Invoke(this, format, provider) ?? "";

    public static Func<UInt128, string?, IFormatProvider?, string>? FormattableToString
    {
        get => Interlocked.CompareExchange(ref field, null, null);
        set => Interlocked.Exchange(ref field, value);
    }
}