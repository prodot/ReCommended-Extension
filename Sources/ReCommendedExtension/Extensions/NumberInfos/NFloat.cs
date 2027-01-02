using System.Globalization;

namespace ReCommendedExtension.Extensions.NumberInfos;

public readonly struct NFloat : IEquatable<NFloat>, IFormattable // todo: remove when available (used mostly for testing)
{
    [SuppressMessage("ReSharper", "CompareOfFloatsByEqualityOperator", Justification = "Preserving equality of the underlying value.")]
    public static bool operator ==(NFloat x, NFloat y) => x.value == y.value;

    public static bool operator !=(NFloat x, NFloat y) => !(x == y);

    public static implicit operator NFloat(byte value) => new(value);

    public static implicit operator NFloat(sbyte value) => new(value);

    public static implicit operator NFloat(short value) => new(value);

    public static implicit operator NFloat(ushort value) => new(value);

    public static implicit operator NFloat(int value) => new((double)value);

    public static implicit operator NFloat(uint value) => new((double)value);

    public static implicit operator NFloat(long value) => new((double)value);

    public static implicit operator NFloat(ulong value) => new((double)value);

    public static implicit operator NFloat(nint value) => new((double)value);

    public static implicit operator NFloat(nuint value) => new((double)value);

    public static implicit operator NFloat(char value) => new(value);

    public static implicit operator NFloat(float value) => new(value);

    public static explicit operator NFloat(double value) => new(value);

    public static implicit operator double(NFloat value) => value.value;

#if TARGET_32BIT
    readonly float value;
#else
    readonly double value;
#endif

    public NFloat(float value) => this.value = value;

    public NFloat(double value)
    {
#if TARGET_32BIT
        this.value = (float)value;
#else
        this.value = value;
#endif
    }

    public override int GetHashCode()
    {
#if TARGET_32BIT
        return value is float.NaN ? float.NaN.GetHashCode() : value.GetHashCode();
#else
        return value is double.NaN ? double.NaN.GetHashCode() : value.GetHashCode();
#endif
    }

    public bool Equals(NFloat other) => value.Equals(other.value);

    public override bool Equals(object? obj) => obj is NFloat other && Equals(other);

    public override string ToString() => ToString(null, NumberFormatInfo.CurrentInfo);

    [Pure]
    public string ToString(string? format) => ToString(format, NumberFormatInfo.CurrentInfo);

    [Pure]
    public string ToString(IFormatProvider? provider) => ToString(null, provider);

    public string ToString(string? format, IFormatProvider? provider) => value.ToString(format, provider);
}