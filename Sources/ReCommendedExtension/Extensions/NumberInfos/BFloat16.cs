using System.Globalization;
using System.Runtime.CompilerServices;

namespace ReCommendedExtension.Extensions.NumberInfos;

/// <remarks>
/// Original code from <see href="https://github.com/dotnet/dotnet"/><para/>
/// License: MIT<para/>
/// Copyright (c) .NET Foundation and Contributors
/// </remarks>
public readonly record struct BFloat16 : IFormattable // todo: remove when available (used mostly for testing)
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static uint RoundMidpointToEven(uint value, int trailingLength)
    {
        var lower = value & (1u << trailingLength) - 1u;
        var upper = value >>> trailingLength;

        var lowerShift = ~upper & lower >>> (trailingLength - 1) & 1u;
        lower -= lowerShift;
        var increment = lower >>> (trailingLength - 1);

        upper += increment;

        return upper;
    }

    public static implicit operator BFloat16(byte value) => (BFloat16)(float)value;

    public static implicit operator BFloat16(sbyte value) => (BFloat16)(float)value;

    public static explicit operator BFloat16(float value)
    {
        unchecked
        {
            var bits = SingleToUInt32Bits(value);
            var roundedBits = RoundMidpointToEven(bits, 16);

            const uint quietBit = 1u << (7 - 1);
            return new BFloat16((ushort)(value is float.NaN ? bits >> 16 | quietBit : roundedBits));
        }
    }

    public static explicit operator float(BFloat16 value) => unchecked(UInt32BitsToSingle((uint)(value.bits << 16)));

    [Pure]
    static uint SingleToUInt32Bits(float value) => BitConverter.ToUInt32(BitConverter.GetBytes(value), 0);

    [Pure]
    static float UInt32BitsToSingle(uint value) => BitConverter.ToSingle(BitConverter.GetBytes(value), 0);

    readonly ushort bits;

    public BFloat16(ushort bits) => this.bits = bits;

    public override int GetHashCode() => ((float)this).GetHashCode();

    public bool Equals(BFloat16 other) => ((float)this).Equals((float)other);

    public override string ToString() => ToString(null, NumberFormatInfo.CurrentInfo);

    [Pure]
    public string ToString(string? format) => ToString(format, NumberFormatInfo.CurrentInfo);

    [Pure]
    public string ToString(IFormatProvider? provider) => ToString(null, provider);

    public string ToString(string? format, IFormatProvider? provider) => ((float)this).ToString(format, provider);
}