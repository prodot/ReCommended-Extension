using System;
using System.Numerics;

namespace Test
{
    public class Arguments
    {
        public void RedundantArgument(
            Random r, 
            int maxValueInt32, long maxValueInt64, 
            byte maxValueByte, sbyte maxValueSByte, short maxValueInt16, ushort maxValueUInt16, uint maxValueUInt32, ulong maxValueUInt64,
            Int128 maxValueInt128, UInt128 maxValueUInt128, nint maxValueIntPtr, nuint maxValueUIntPtr,
            char maxValueChar)
        {
            var result11 = r.Next(2_147_483_647);
            var result12 = r.Next(0, maxValueInt32);

            var result21 = r.NextInt64(long.MaxValue);
            var result22 = r.NextInt64(0, maxValueInt64);

            var result31 = r.NextInteger<byte>(0xFF);
            var result32 = r.NextInteger(byte.MaxValue);
            var result33 = r.NextInteger<byte>(0, maxValueByte);
            var result34 = r.NextInteger((byte)0, maxValueByte);

            var result41 = r.NextInteger<sbyte>(127);
            var result42 = r.NextInteger(sbyte.MaxValue);
            var result43 = r.NextInteger<sbyte>(0, maxValueSByte);
            var result44 = r.NextInteger((sbyte)0, maxValueSByte);

            var result51 = r.NextInteger<short>(32_767);
            var result52 = r.NextInteger(short.MaxValue);
            var result53 = r.NextInteger<short>(0, maxValueInt16);
            var result54 = r.NextInteger((short)0, maxValueInt16);

            var result61 = r.NextInteger<ushort>(65_535);
            var result62 = r.NextInteger(ushort.MaxValue);
            var result63 = r.NextInteger<ushort>(0, maxValueUInt16);
            var result64 = r.NextInteger((ushort)0, maxValueUInt16);

            var result71 = r.NextInteger<int>(2_147_483_647);
            var result72 = r.NextInteger(int.MaxValue);
            var result73 = r.NextInteger<int>(0, maxValueInt32);
            var result74 = r.NextInteger(0, maxValueInt32);

            var result81 = r.NextInteger<uint>(4_294_967_295);
            var result82 = r.NextInteger(uint.MaxValue);
            var result83 = r.NextInteger<uint>(0, maxValueUInt32);
            var result84 = r.NextInteger(0u, maxValueUInt32);

            var result91 = r.NextInteger<long>(9_223_372_036_854_775_807);
            var result92 = r.NextInteger(long.MaxValue);
            var result93 = r.NextInteger<long>(0, maxValueInt64);
            var result94 = r.NextInteger(0, maxValueInt64);

            var resultA1 = r.NextInteger<ulong>(18_446_744_073_709_551_615);
            var resultA2 = r.NextInteger(ulong.MaxValue);
            var resultA3 = r.NextInteger<ulong>(0, maxValueUInt64);
            var resultA4 = r.NextInteger(0ul, maxValueUInt64);

            var resultB1 = r.NextInteger<Int128>(0, maxValueInt128);
            var resultB2 = r.NextInteger(0, maxValueInt128);

            var resultC1 = r.NextInteger<UInt128>(0, maxValueUInt128);
            var resultC2 = r.NextInteger(0u, maxValueUInt128);

            var resultD1 = r.NextInteger<nint>(0, maxValueIntPtr);
            var resultD2 = r.NextInteger(0, maxValueIntPtr);

            var resultE1 = r.NextInteger<nuint>(0, maxValueUIntPtr);
            var resultE2 = r.NextInteger(0u, maxValueUIntPtr);

            var resultF1 = r.NextInteger<char>('\uffff');
            var resultF2 = r.NextInteger(char.MaxValue);
            var resultF3 = r.NextInteger<char>('\0', maxValueChar);
            var resultF4 = r.NextInteger('\0', maxValueChar);
        }

        public void NoDetection(
            Random r, 
            int maxValueInt32, long maxValueInt64,
            byte maxValueByte, sbyte maxValueSByte, short maxValueInt16, ushort maxValueUInt16, uint maxValueUInt32, ulong maxValueUInt64,
            Int128 maxValueInt128, UInt128 maxValueUInt128, nint maxValueIntPtr, nuint maxValueUIntPtr,
            char maxValueChar)
        {
            var result11 = r.Next(maxValueInt32);
            var result12 = r.Next(1, maxValueInt32);

            var result21 = r.NextInt64(maxValueInt64);
            var result22 = r.NextInt64(1, maxValueInt64);

            var result31 = r.NextInteger<byte>(maxValueByte);
            var result32 = r.NextInteger<byte>(1, maxValueByte);

            var result41 = r.NextInteger<sbyte>(maxValueSByte);
            var result42 = r.NextInteger<sbyte>(1, maxValueSByte);

            var result51 = r.NextInteger<short>(maxValueInt16);
            var result52 = r.NextInteger<short>(1, maxValueInt16);

            var result61 = r.NextInteger<ushort>(maxValueUInt16);
            var result62 = r.NextInteger<ushort>(1, maxValueUInt16);

            var result71 = r.NextInteger<int>(maxValueInt32);
            var result72 = r.NextInteger<int>(1, maxValueInt32);

            var result81 = r.NextInteger<uint>(maxValueUInt32);
            var result82 = r.NextInteger<uint>(1, maxValueUInt32);

            var result91 = r.NextInteger<long>(maxValueInt64);
            var result92 = r.NextInteger<long>(1, maxValueInt64);

            var resultA1 = r.NextInteger<ulong>(maxValueUInt64);
            var resultA2 = r.NextInteger<ulong>(1, maxValueUInt64);

            var resultB1 = r.NextInteger<Int128>(maxValueInt128);
            var resultB2 = r.NextInteger<Int128>(1, maxValueInt128);

            var resultC1 = r.NextInteger<UInt128>(maxValueUInt128);
            var resultC2 = r.NextInteger<UInt128>(1, maxValueUInt128);

            var resultD1 = r.NextInteger<nint>(maxValueIntPtr);
            var resultD2 = r.NextInteger<nint>(1, maxValueIntPtr);

            var resultE1 = r.NextInteger<nuint>(maxValueUIntPtr);
            var resultE2 = r.NextInteger<nuint>(1, maxValueUIntPtr);

            var resultF1 = r.NextInteger<char>(maxValueChar);
            var resultF2 = r.NextInteger<char>('a', maxValueChar);

            var resultG1 = r.NextInteger<short>(sbyte.MaxValue);
            var resultG2 = r.NextInteger<int>(short.MaxValue);
            var resultG3 = r.NextInteger<long>(int.MaxValue);
        }

        public void NoDetection<T>(Random r, T maxValue) where T : IBinaryInteger<T>, IMinMaxValue<T>
        {
            var result1 = r.NextInteger(T.MaxValue);
            var result2 = r.NextInteger(T.Zero, maxValue);
        }
    }
}