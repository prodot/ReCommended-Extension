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

    public static BFloat16 Epsilon => new(0x0001);

    public static BFloat16 PositiveInfinity => new(0x7F00);

    public static BFloat16 NegativeInfinity => new(0xFF80);

    public static BFloat16 NaN => new(0xFFC0);

    public static BFloat16 MinValue => new(0xFF7F);

    public static BFloat16 MaxValue => new(0x7F7F);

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

    [Pure]
    public static BFloat16 Parse(string s) => Parse(s, NumberStyles.Float | NumberStyles.AllowThousands, null);

    [Pure]
    public static BFloat16 Parse(string s, NumberStyles style) => Parse(s, style, null);

    [Pure]
    public static BFloat16 Parse(string s, IFormatProvider? provider) => Parse(s, NumberStyles.Float | NumberStyles.AllowThousands, provider);

    [Pure]
    public static BFloat16 Parse(string s, NumberStyles style, IFormatProvider? provider) => (BFloat16)float.Parse(s, style, provider);

    [Pure]
    public static bool TryParse([NotNullWhen(true)] string? s, out BFloat16 result)
        => TryParse(s, NumberStyles.Float | NumberStyles.AllowThousands, null, out result);

    [Pure]
    public static bool TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, out BFloat16 result)
        => TryParse(s, NumberStyles.Float | NumberStyles.AllowThousands, provider, out result);

    [Pure]
    public static bool TryParse([NotNullWhen(true)] string? s, NumberStyles style, IFormatProvider? provider, out BFloat16 result)
    {
        if (float.TryParse(s, style, provider, out var value))
        {
            result = (BFloat16)value;
            return true;
        }

        result = default;
        return false;
    }

    readonly ushort bits;

    BFloat16(ushort bits) => this.bits = bits;

    public override int GetHashCode() => ((float)this).GetHashCode();

    public bool Equals(BFloat16 other) => ((float)this).Equals((float)other);

    public override string ToString() => ToString(null, NumberFormatInfo.CurrentInfo);

    [Pure]
    public string ToString(string? format) => ToString(format, NumberFormatInfo.CurrentInfo);

    [Pure]
    public string ToString(IFormatProvider? provider) => ToString(null, provider);

    public string ToString(string? format, IFormatProvider? provider) => ((float)this).ToString(format, provider);
}