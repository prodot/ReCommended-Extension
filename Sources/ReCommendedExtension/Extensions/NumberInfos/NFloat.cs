using System.Globalization;

#if TARGET_32BIT
using NativeType = float;
#else
using NativeType = double;
#endif

namespace ReCommendedExtension.Extensions.NumberInfos;

/// <remarks>
/// Original code from <see href="https://github.com/dotnet/dotnet"/><para/>
/// License: MIT<para/>
/// Copyright (c) .NET Foundation and Contributors
/// </remarks>
public readonly record struct NFloat : IFormattable // todo: remove when available (used mostly for testing)
{
    public static NFloat Epsilon => new(NativeType.Epsilon);

    public static NFloat PositiveInfinity => new(NativeType.PositiveInfinity);

    public static NFloat NegativeInfinity => new(NativeType.NegativeInfinity);

    public static NFloat NaN => new(NativeType.NaN);

    public static NFloat MinValue => new(NativeType.MinValue);

    public static NFloat MaxValue => new(NativeType.MaxValue);

    [SuppressMessage("ReSharper", "RedundantCast", Justification = "Cast must be used here when another native type is active.")]
    public static implicit operator NFloat(byte value) => new((NativeType)value);

    [SuppressMessage("ReSharper", "RedundantCast", Justification = "Cast must be used here when another native type is active.")]
    public static implicit operator NFloat(sbyte value) => new((NativeType)value);

    [SuppressMessage("ReSharper", "RedundantCast", Justification = "Cast must be used here when another native type is active.")]
    public static implicit operator NFloat(short value) => new((NativeType)value);

    [SuppressMessage("ReSharper", "RedundantCast", Justification = "Cast must be used here when another native type is active.")]
    public static implicit operator NFloat(ushort value) => new((NativeType)value);

    [SuppressMessage("ReSharper", "RedundantCast", Justification = "Cast must be used here when another native type is active.")]
    public static implicit operator NFloat(int value) => new((NativeType)value);

    [SuppressMessage("ReSharper", "RedundantCast", Justification = "Cast must be used here when another native type is active.")]
    public static implicit operator NFloat(uint value) => new((NativeType)value);

    [SuppressMessage("ReSharper", "RedundantCast", Justification = "Cast must be used here when another native type is active.")]
    public static implicit operator NFloat(long value) => new((NativeType)value);

    [SuppressMessage("ReSharper", "RedundantCast", Justification = "Cast must be used here when another native type is active.")]
    public static implicit operator NFloat(ulong value) => new((NativeType)value);

    [SuppressMessage("ReSharper", "RedundantCast", Justification = "Cast must be used here when another native type is active.")]
    public static implicit operator NFloat(nint value) => new((NativeType)value);

    [SuppressMessage("ReSharper", "RedundantCast", Justification = "Cast must be used here when another native type is active.")]
    public static implicit operator NFloat(nuint value) => new((NativeType)value);

    [SuppressMessage("ReSharper", "RedundantCast", Justification = "Cast must be used here when another native type is active.")]
    public static implicit operator NFloat(char value) => new((NativeType)value);

    [SuppressMessage("ReSharper", "UseSymbolAlias", Justification = "The non-aliased type must be used here.")]
    [SuppressMessage("ReSharper", "RedundantCast", Justification = "Cast must be used here when another native type is active.")]
    public static explicit operator NFloat(double value) => new((NativeType)value);

    [SuppressMessage("ReSharper", "UseSymbolAlias", Justification = "The non-aliased type must be used here.")]
    [SuppressMessage("ReSharper", "RedundantCast", Justification = "Cast must be used here when another native type is active.")]
    public static implicit operator NFloat(float value) => new((NativeType)value);

    [SuppressMessage("ReSharper", "UseSymbolAlias", Justification = "Casing to 'float' is sufficient here.")]
    public static implicit operator NFloat(Half value) => (float)value;

    [SuppressMessage("ReSharper", "UseSymbolAlias", Justification = "The non-aliased type must be used here.")]
    [SuppressMessage("ReSharper", "RedundantCast", Justification = "Cast must be used here when another native type is active.")]
    public static explicit operator float(NFloat value) => (float)value.value;

    [SuppressMessage("ReSharper", "UseSymbolAlias", Justification = "The non-aliased type must be used here.")]
    public static implicit operator double(NFloat value) => value.value;

    [Pure]
    public static NFloat Parse(string s) => Parse(s, NumberStyles.Float | NumberStyles.AllowThousands, null);

    [Pure]
    public static NFloat Parse(string s, NumberStyles style) => Parse(s, style, null);

    [Pure]
    public static NFloat Parse(string s, IFormatProvider? provider) => Parse(s, NumberStyles.Float | NumberStyles.AllowThousands, provider);

    [Pure]
    public static NFloat Parse(string s, NumberStyles style, IFormatProvider? provider) => new(NativeType.Parse(s, style, provider));

    [Pure]
    public static bool TryParse([NotNullWhen(true)] string? s, out NFloat result)
        => TryParse(s, NumberStyles.Float | NumberStyles.AllowThousands, null, out result);

    [Pure]
    public static bool TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, out NFloat result)
        => TryParse(s, NumberStyles.Float | NumberStyles.AllowThousands, provider, out result);

    [Pure]
    public static bool TryParse([NotNullWhen(true)] string? s, NumberStyles style, IFormatProvider? provider, out NFloat result)
    {
        if (NativeType.TryParse(s, style, provider, out var value))
        {
            result = new NFloat(value);
            return true;
        }

        result = default;
        return false;
    }

    public static int Size => sizeof(NativeType);

    readonly NativeType value;

    [SuppressMessage("ReSharper", "UseSymbolAlias", Justification = "The non-aliased type must be used here.")]
    [SuppressMessage("ReSharper", "UnusedMember.Local", Justification = "The constructor is used when another native type is active.")]
    NFloat(float value) => this.value = value;

    [SuppressMessage("ReSharper", "UseSymbolAlias", Justification = "The non-aliased type must be used here.")]
    [SuppressMessage("ReSharper", "UnusedMember.Local", Justification = "The constructor is used when another native type is active.")]
    [SuppressMessage("ReSharper", "RedundantCast", Justification = "Cast must be used here when another native type is active.")]
    NFloat(double value) => this.value = (NativeType)value;


    public override int GetHashCode() => value.GetHashCode();

    public bool Equals(NFloat other) => value.Equals(other.value);

    public override string ToString() => ToString(null, NumberFormatInfo.CurrentInfo);

    [Pure]
    public string ToString(string? format) => ToString(format, NumberFormatInfo.CurrentInfo);

    [Pure]
    public string ToString(IFormatProvider? provider) => ToString(null, provider);

    public string ToString(string? format, IFormatProvider? provider) => value.ToString(format, provider);
}