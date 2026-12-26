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

    readonly NativeType value;

    [SuppressMessage("ReSharper", "UseSymbolAlias", Justification = "The non-aliased type must be used here.")]
    [SuppressMessage("ReSharper", "UnusedMember.Global", Justification = "The constructor is used when another native type is active.")]
    public NFloat(float value) => this.value = value;

    [SuppressMessage("ReSharper", "MemberCanBePrivate.Global", Justification = "The constructor is used when another native type is active.")]
    [SuppressMessage("ReSharper", "UseSymbolAlias", Justification = "The non-aliased type must be used here.")]
    [SuppressMessage("ReSharper", "UnusedMember.Local", Justification = "The constructor is used when another native type is active.")]
    [SuppressMessage("ReSharper", "RedundantCast", Justification = "Cast must be used here when another native type is active.")]
    public NFloat(double value) => this.value = (NativeType)value;

    public override int GetHashCode() => value.GetHashCode();

    public bool Equals(NFloat other) => value.Equals(other.value);

    public override string ToString() => ToString(null, NumberFormatInfo.CurrentInfo);

    [Pure]
    public string ToString(string? format) => ToString(format, NumberFormatInfo.CurrentInfo);

    [Pure]
    public string ToString(IFormatProvider? provider) => ToString(null, provider);

    public string ToString(string? format, IFormatProvider? provider) => value.ToString(format, provider);
}