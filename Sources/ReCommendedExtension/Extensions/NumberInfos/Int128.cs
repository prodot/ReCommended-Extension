using System.ComponentModel;
using System.Globalization;

namespace ReCommendedExtension.Extensions.NumberInfos;

public readonly record struct Int128 : IFormattable // todo: remove when available (used mostly for testing)
{
    public static Int128 MinValue => new(0x8000_0000_0000_0000, 0);

    public static Int128 MaxValue => new(0x7FFF_FFFF_FFFF_FFFF, ulong.MaxValue);

    public static implicit operator Int128(byte value) => new(0, value);

    public static implicit operator Int128(sbyte value) => new(value < 0 ? ulong.MaxValue : 0, unchecked((ulong)value));

    public static implicit operator Int128(short value) => new(value < 0 ? ulong.MaxValue : 0, unchecked((ulong)value));

    public static implicit operator Int128(ushort value) => new(0, value);

    public static implicit operator Int128(int value) => new(value < 0 ? ulong.MaxValue : 0, unchecked((ulong)value));

    public static implicit operator Int128(uint value) => new(0, value);

    public static implicit operator Int128(long value) => new(value < 0 ? ulong.MaxValue : 0, unchecked((ulong)value));

    public static implicit operator Int128(ulong value) => new(0, value);

    public static implicit operator Int128(nint value) => (long)value;

    public static implicit operator Int128(nuint value) => (ulong)value;

    public static implicit operator Int128(char value) => new(0, value);

    public static Int128 operator -(Int128 x, Int128 y)
    {
        var lower = unchecked(x.lower - y.lower);
        var borrow = x.lower < y.lower ? 1ul : 0ul;
        var upper = unchecked(x.upper - y.upper - borrow);

        return new Int128(upper, lower);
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

    public string ToString(string? format, IFormatProvider? provider) => FormattableToString?.Invoke(this, format, provider) ?? "";

    public static Func<Int128, string?, IFormatProvider?, string>? FormattableToString
    {
        get => Interlocked.CompareExchange(ref field, null, null);
        set => Interlocked.Exchange(ref field, value);
    }
}