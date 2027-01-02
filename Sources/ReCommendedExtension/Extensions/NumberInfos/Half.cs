using System.ComponentModel;
using System.Globalization;

namespace ReCommendedExtension.Extensions.NumberInfos;

public readonly struct Half(ushort bits) : IEquatable<Half>, IFormattable // todo: remove when available (used mostly for testing)
{
    const ushort signMask = 0x8000;
    const ushort exponentMask = 0x7C00;
    const ushort significandMask = 0x03FF;

    public static bool operator ==(Half x, Half y) => !IsNaN(x.bits) && !IsNaN(y.bits) && x.Equals(y);

    public static bool operator !=(Half x, Half y) => !(x == y);

    [Pure]
    static Half FromInt32(int value)
    {
        if (value == 0)
        {
            return new Half(0);
        }

        var sign = value < 0 ? signMask : 0u;
        var magnitude = (uint)(value < 0 ? -value : value);

        var exponent = 0;
        var significand = magnitude;

        while (significand >= 2)
        {
            significand >>= 1;
            exponent++;
        }

        // all byte and sbyte values are exactly representable
        var exponentBits = (ushort)((exponent + 15) << 10);

        var fraction = magnitude << (10 - exponent);

        return new Half((ushort)(sign | exponentBits | fraction & significandMask));
    }

    [Pure]
    static bool IsNaN(ushort bits) => (bits & exponentMask) == exponentMask && (bits & significandMask) != 0;

    public static implicit operator Half(byte value) => FromInt32(value);

    public static implicit operator Half(sbyte value) => FromInt32(value);

    readonly ushort bits = bits;

    [EditorBrowsable(EditorBrowsableState.Never)]
    public void Deconstruct(out ushort bits) => bits = this.bits;

    public override int GetHashCode()
    {
        // normalize signed zero
        if ((bits & ~signMask) == 0)
        {
            return 0;
        }

        // normalize all NaN representations
        if (IsNaN(bits))
        {
            return exponentMask | significandMask;
        }

        return bits;
    }

    public bool Equals(Half other)
    {
        if (bits == other.bits)
        {
            return true;
        }

        // +0 and -0 compare equal
        if ((bits & ~signMask) == 0 && (other.bits & ~signMask) == 0)
        {
            return true;
        }

        // all NaN representations compare equal
        return IsNaN(bits) && IsNaN(other.bits);
    }

    public override bool Equals(object? obj) => obj is Half other && Equals(other);

    public override string ToString() => ToString(null, NumberFormatInfo.CurrentInfo);

    [Pure]
    public string ToString(string? format) => ToString(format, NumberFormatInfo.CurrentInfo);

    [Pure]
    public string ToString(IFormatProvider? provider) => ToString(null, provider);

    public string ToString(string? format, IFormatProvider? provider) => FormattableToString?.Invoke(this, format, provider) ?? "";

    public static Func<Half, string?, IFormatProvider?, string>? FormattableToString
    {
        get => Interlocked.CompareExchange(ref field, null, null);
        set => Interlocked.Exchange(ref field, value);
    }
}