using System.ComponentModel;
using System.Globalization;

namespace ReCommendedExtension.Extensions.NumberInfos;

public readonly struct BFloat16(ushort bits) : IEquatable<BFloat16>, IFormattable // todo: remove when available (used mostly for testing)
{
    const ushort signMask = 0x8000;
    const ushort exponentMask = 0x7F80;
    const ushort significandMask = 0x007F;

    const int exponentBias = 127;
    const int significandBits = 7;

    public static bool operator ==(BFloat16 x, BFloat16 y) => !IsNaN(x.bits) && !IsNaN(y.bits) && x.Equals(y);

    public static bool operator !=(BFloat16 x, BFloat16 y) => !(x == y);

    [Pure]
    static bool IsNaN(ushort bits) => (bits & exponentMask) == exponentMask && (bits & significandMask) != 0;

    [Pure]
    static BFloat16 FromInt32(int value)
    {
        if (value == 0)
        {
            return new BFloat16(0);
        }

        var sign = value < 0 ? signMask : 0u;
        var magnitude = (uint)(value < 0 ? -value : value);

        var exponent = 0;
        var normalized = magnitude;

        while (normalized >= 2)
        {
            normalized >>= 1;
            exponent++;
        }

        var shift = exponent - significandBits;
        uint significand;

        if (shift > 0)
        {
            var truncated = magnitude >> shift;
            var remainder = magnitude & (1U << shift) - 1;
            var halfway = 1U << (shift - 1);

            // round to nearest, ties to even
            if (remainder > halfway || remainder == halfway && (truncated & 1) != 0)
            {
                truncated++;
            }

            significand = truncated;
        }
        else
        {
            significand = magnitude << -shift;
        }

        // rounding may overflow the significand
        if (significand == 1U << (significandBits + 1))
        {
            significand >>= 1;
            exponent++;
        }

        var exponentBits = (ushort)((exponent + exponentBias) << significandBits);
        var fractionBits = (ushort)(significand & significandMask);

        return new BFloat16((ushort)(sign | exponentBits | fractionBits));
    }

    public static implicit operator BFloat16(byte value) => FromInt32(value);

    public static implicit operator BFloat16(sbyte value) => FromInt32(value);

    readonly ushort bits = bits;

    [EditorBrowsable(EditorBrowsableState.Never)]
    public void Deconstruct(out ushort bits) => bits = this.bits;

    public override int GetHashCode()
    {
        // normalize positive and negative zero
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

    public bool Equals(BFloat16 other)
    {
        if (bits == other.bits)
        {
            return true;
        }

        // positive and negative zero compare equal
        if ((bits & ~signMask) == 0 && (other.bits & ~signMask) == 0)
        {
            return true;
        }

        // all NaN representations compare equal
        return IsNaN(bits) && IsNaN(other.bits);
    }

    public override bool Equals(object? obj) => obj is BFloat16 other && Equals(other);

    public override string ToString() => ToString(null, NumberFormatInfo.CurrentInfo);

    [Pure]
    public string ToString(string? format) => ToString(format, NumberFormatInfo.CurrentInfo);

    [Pure]
    public string ToString(IFormatProvider? provider) => ToString(null, provider);

    public string ToString(string? format, IFormatProvider? provider) => FormattableToString?.Invoke(this, format, provider) ?? "";

    public static Func<BFloat16, string?, IFormatProvider?, string>? FormattableToString
    {
        get => Interlocked.CompareExchange(ref field, null, null);
        set => Interlocked.Exchange(ref field, value);
    }
}