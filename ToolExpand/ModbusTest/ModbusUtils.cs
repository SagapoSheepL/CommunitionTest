using System.Collections;
using System.Runtime.InteropServices;

namespace ToolExpand.ModbusTest;

public static class ModbusUtils
{
    #region ValueToUshort
    public static ushort[] ValueArrayToUshortArray(byte[] input, DataFormat format)
    {
        if (input.Length % 2 != 0) input = [..input, 0x00];
        switch (format)
        {
            case DataFormat.DCBA:
            case DataFormat.BADC:
                for (var i = 0; i < input.Length; i+=2)
                    SwitchArrayItem(input, i, i + 1);
                break;
            case DataFormat.CDAB:
            case DataFormat.ABCD:
            default:
                break;
        }

        return ToUshortArray(input);
    }
    public static ushort[] ValueArrayToUshortArray(sbyte[] input, DataFormat format)
    {
        if (input.Length % 2 != 0) input = [..input, 0x00];
        switch (format)
        {
            case DataFormat.DCBA:
            case DataFormat.BADC:
                for (var i = 0; i < input.Length; i+=2)
                    SwitchArrayItem(input, i, i + 1);
                break;
            case DataFormat.CDAB:
            case DataFormat.ABCD:
            default:
                break;
        }

        return ToUshortArray(ToByteArray(input));
    }
    public static ushort[] ValueArrayToUshortArray(short[] input, DataFormat format)
    {
        var byteArray = ToByteArray(input);
        switch (format)
        {
            case DataFormat.DCBA:
            case DataFormat.BADC:
                for (var i = 0; i < byteArray.Length; i+=2)
                    SwitchArrayItem(byteArray, i, i + 1);
                break;
            case DataFormat.CDAB:
            case DataFormat.ABCD:
            default:
                break;
        }

        return ToUshortArray(byteArray);
    }
    public static ushort[] ValueArrayToUshortArray(ushort[] input, DataFormat format)
    {
        var byteArray = ToByteArray(input);
        switch (format)
        {
            case DataFormat.DCBA:
            case DataFormat.BADC:
                for (var i = 0; i < byteArray.Length; i+=2)
                    SwitchArrayItem(byteArray, i, i + 1);
                break;
            case DataFormat.CDAB:
            case DataFormat.ABCD:
            default:
                break;
        }

        return ToUshortArray(byteArray);
    }
    public static ushort[] ValueArrayToUshortArray(int[] input, DataFormat format)
    {
        var byteArray = ToByteArray(input);
        switch (format)
        {
            case DataFormat.DCBA:
                for (var i = 0; i < byteArray.Length; i += 4)
                {
                    SwitchArrayItem(byteArray, i, i + 3);
                    SwitchArrayItem(byteArray, i + 1, i + 2);
                }
                break;
            case DataFormat.BADC:
                for (var i = 0; i < byteArray.Length; i += 4)
                {
                    SwitchArrayItem(byteArray, i, i + 1);
                    SwitchArrayItem(byteArray, i + 2, i + 3);
                }
                break;
            case DataFormat.CDAB:
                for (var i = 0; i < byteArray.Length; i += 4)
                    SwitchArrayItem(byteArray, i, i + 2, 2);
                break;
            case DataFormat.ABCD:
            default:
                break;
        }

        return ToUshortArray(byteArray);
    }
    public static ushort[] ValueArrayToUshortArray(uint[] input, DataFormat format)
    {
        var byteArray = ToByteArray(input);
        switch (format)
        {
            case DataFormat.DCBA:
                for (var i = 0; i < byteArray.Length; i += 4)
                {
                    SwitchArrayItem(byteArray, i, i + 3);
                    SwitchArrayItem(byteArray, i + 1, i + 2);
                }
                break;
            case DataFormat.BADC:
                for (var i = 0; i < byteArray.Length; i += 4)
                {
                    SwitchArrayItem(byteArray, i, i + 1);
                    SwitchArrayItem(byteArray, i + 2, i + 3);
                }
                break;
            case DataFormat.CDAB:
                for (var i = 0; i < byteArray.Length; i += 4)
                    SwitchArrayItem(byteArray, i, i + 2, 2);
                break;
            case DataFormat.ABCD:
            default:
                break;
        }

        return ToUshortArray(byteArray);
    }
    public static ushort[] ValueArrayToUshortArray(float[] input, DataFormat format)
    {
        var byteArray = ToByteArray(input);
        switch (format)
        {
            case DataFormat.DCBA:
                for (var i = 0; i < byteArray.Length; i += 4)
                {
                    SwitchArrayItem(byteArray, i, i + 3);
                    SwitchArrayItem(byteArray, i + 1, i + 2);
                }
                break;
            case DataFormat.BADC:
                for (var i = 0; i < byteArray.Length; i += 4)
                {
                    SwitchArrayItem(byteArray, i, i + 1);
                    SwitchArrayItem(byteArray, i + 2, i + 3);
                }
                break;
            case DataFormat.CDAB:
                for (var i = 0; i < byteArray.Length; i += 4)
                    SwitchArrayItem(byteArray, i, i + 2, 2);
                break;
            case DataFormat.ABCD:
            default:
                break;
        }

        return ToUshortArray(byteArray);
    }
    public static ushort[] ValueArrayToUshortArray(double[] input, DataFormat format)
    {
        var byteArray = ToByteArray(input);
        switch (format)
        {
            case DataFormat.DCBA:
                for (var i = 0; i < byteArray.Length; i += 4)
                {
                    SwitchArrayItem(byteArray, i, i + 3);
                    SwitchArrayItem(byteArray, i + 1, i + 2);
                }
                break;
            case DataFormat.BADC:
                for (var i = 0; i < byteArray.Length; i += 4)
                {
                    SwitchArrayItem(byteArray, i, i + 1);
                    SwitchArrayItem(byteArray, i + 2, i + 3);
                }
                break;
            case DataFormat.CDAB:
                for (var i = 0; i < byteArray.Length; i += 4)
                    SwitchArrayItem(byteArray, i, i + 2, 2);
                break;
            case DataFormat.ABCD:
            default:
                break;
        }

        return ToUshortArray(byteArray);
    }
    public static ushort[] ValueArrayToUshortArray(long[] input, DataFormat format)
    {
        var byteArray = ToByteArray(input);
        switch (format)
        {
            case DataFormat.DCBA:
                for (var i = 0; i < byteArray.Length; i += 4)
                {
                    SwitchArrayItem(byteArray, i, i + 3);
                    SwitchArrayItem(byteArray, i + 1, i + 2);
                }
                break;
            case DataFormat.BADC:
                for (var i = 0; i < byteArray.Length; i += 4)
                {
                    SwitchArrayItem(byteArray, i, i + 1);
                    SwitchArrayItem(byteArray, i + 2, i + 3);
                }
                break;
            case DataFormat.CDAB:
                for (var i = 0; i < byteArray.Length; i += 4)
                    SwitchArrayItem(byteArray, i, i + 2, 2);
                break;
            case DataFormat.ABCD:
            default:
                break;
        }

        return ToUshortArray(byteArray);
    }
    public static ushort[] ValueArrayToUshortArray(ulong[] input, DataFormat format)
    {
        var byteArray = ToByteArray(input);
        switch (format)
        {
            case DataFormat.DCBA:
                for (var i = 0; i < byteArray.Length; i += 4)
                {
                    SwitchArrayItem(byteArray, i, i + 3);
                    SwitchArrayItem(byteArray, i + 1, i + 2);
                }
                break;
            case DataFormat.BADC:
                for (var i = 0; i < byteArray.Length; i += 4)
                {
                    SwitchArrayItem(byteArray, i, i + 1);
                    SwitchArrayItem(byteArray, i + 2, i + 3);
                }
                break;
            case DataFormat.CDAB:
                for (var i = 0; i < byteArray.Length; i += 4)
                    SwitchArrayItem(byteArray, i, i + 2, 2);
                break;
            case DataFormat.ABCD:
            default:
                break;
        }

        return ToUshortArray(byteArray);
    }
    #endregion
    
    #region ValueToBool
    public static bool[] ValueArrayToBoolArray(byte[] input)
    {
        return ToBoolArray(ToBitArray(input));
    }
    public static bool[] ValueArrayToBoolArray(sbyte[] input)
    {
        return ToBoolArray(ToBitArray(ToByteArray(input)));
    }
    public static bool[] ValueArrayToBoolArray(short[] input, DataFormat format)
    {
        var byteArray = ToByteArray(input);
        if (byteArray.Length % 2 != 0) byteArray = [..byteArray, 0x00];
        switch (format)
        {
            case DataFormat.DCBA:
            case DataFormat.BADC:
                for (var i = 0; i < byteArray.Length; i+=2)
                    SwitchArrayItem(byteArray, i, i + 1);
                break;
            case DataFormat.CDAB:
            case DataFormat.ABCD:
            default:
                break;
        }

        return ToBoolArray(ToBitArray(byteArray));
    }
    public static bool[] ValueArrayToBoolArray(int[] input, DataFormat format)
    {
        var byteArray = ToByteArray(input);
        switch (format)
        {
            case DataFormat.DCBA:
                for (var i = 0; i < byteArray.Length; i += 4)
                {
                    SwitchArrayItem(byteArray, i, i + 3);
                    SwitchArrayItem(byteArray, i + 1, i + 2);
                }
                break;
            case DataFormat.BADC:
                for (var i = 0; i < byteArray.Length; i += 4)
                {
                    SwitchArrayItem(byteArray, i, i + 1);
                    SwitchArrayItem(byteArray, i + 2, i + 3);
                }
                break;
            case DataFormat.CDAB:
                for (var i = 0; i < byteArray.Length; i += 4)
                    SwitchArrayItem(byteArray, i, i + 2, 2);
                break;
            case DataFormat.ABCD:
            default:
                break;
        }

        return ToBoolArray(ToBitArray(byteArray));
    }
    public static bool[] ValueArrayToBoolArray(uint[] input, DataFormat format)
    {
        var byteArray = ToByteArray(input);
        switch (format)
        {
            case DataFormat.DCBA:
                for (var i = 0; i < byteArray.Length; i += 4)
                {
                    SwitchArrayItem(byteArray, i, i + 3);
                    SwitchArrayItem(byteArray, i + 1, i + 2);
                }
                break;
            case DataFormat.BADC:
                for (var i = 0; i < byteArray.Length; i += 4)
                {
                    SwitchArrayItem(byteArray, i, i + 1);
                    SwitchArrayItem(byteArray, i + 2, i + 3);
                }
                break;
            case DataFormat.CDAB:
                for (var i = 0; i < byteArray.Length; i += 4)
                    SwitchArrayItem(byteArray, i, i + 2, 2);
                break;
            case DataFormat.ABCD:
            default:
                break;
        }

        return ToBoolArray(ToBitArray(byteArray));
    }
    public static bool[] ValueArrayToBoolArray(float[] input, DataFormat format)
    {
        var byteArray = ToByteArray(input);
        switch (format)
        {
            case DataFormat.DCBA:
                for (var i = 0; i < byteArray.Length; i += 4)
                {
                    SwitchArrayItem(byteArray, i, i + 3);
                    SwitchArrayItem(byteArray, i + 1, i + 2);
                }
                break;
            case DataFormat.BADC:
                for (var i = 0; i < byteArray.Length; i += 4)
                {
                    SwitchArrayItem(byteArray, i, i + 1);
                    SwitchArrayItem(byteArray, i + 2, i + 3);
                }
                break;
            case DataFormat.CDAB:
                for (var i = 0; i < byteArray.Length; i += 4)
                    SwitchArrayItem(byteArray, i, i + 2, 2);
                break;
            case DataFormat.ABCD:
            default:
                break;
        }

        return ToBoolArray(ToBitArray(byteArray));
    }
    public static bool[] ValueArrayToBoolArray(double[] input, DataFormat format)
    {
        var byteArray = ToByteArray(input);
        switch (format)
        {
            case DataFormat.DCBA:
                for (var i = 0; i < byteArray.Length; i += 4)
                {
                    SwitchArrayItem(byteArray, i, i + 3);
                    SwitchArrayItem(byteArray, i + 1, i + 2);
                }
                break;
            case DataFormat.BADC:
                for (var i = 0; i < byteArray.Length; i += 4)
                {
                    SwitchArrayItem(byteArray, i, i + 1);
                    SwitchArrayItem(byteArray, i + 2, i + 3);
                }
                break;
            case DataFormat.CDAB:
                for (var i = 0; i < byteArray.Length; i += 4)
                    SwitchArrayItem(byteArray, i, i + 2, 2);
                break;
            case DataFormat.ABCD:
            default:
                break;
        }

        return ToBoolArray(ToBitArray(byteArray));
    }
    public static bool[] ValueArrayToBoolArray(long[] input, DataFormat format)
    {
        var byteArray = ToByteArray(input);
        switch (format)
        {
            case DataFormat.DCBA:
                for (var i = 0; i < byteArray.Length; i += 4)
                {
                    SwitchArrayItem(byteArray, i, i + 3);
                    SwitchArrayItem(byteArray, i + 1, i + 2);
                }
                break;
            case DataFormat.BADC:
                for (var i = 0; i < byteArray.Length; i += 4)
                {
                    SwitchArrayItem(byteArray, i, i + 1);
                    SwitchArrayItem(byteArray, i + 2, i + 3);
                }
                break;
            case DataFormat.CDAB:
                for (var i = 0; i < byteArray.Length; i += 4)
                    SwitchArrayItem(byteArray, i, i + 2, 2);
                break;
            case DataFormat.ABCD:
            default:
                break;
        }

        return ToBoolArray(ToBitArray(byteArray));
    }
    public static bool[] ValueArrayToBoolArray(ulong[] input, DataFormat format)
    {
        var byteArray = ToByteArray(input);
        switch (format)
        {
            case DataFormat.DCBA:
                for (var i = 0; i < byteArray.Length; i += 4)
                {
                    SwitchArrayItem(byteArray, i, i + 3);
                    SwitchArrayItem(byteArray, i + 1, i + 2);
                }
                break;
            case DataFormat.BADC:
                for (var i = 0; i < byteArray.Length; i += 4)
                {
                    SwitchArrayItem(byteArray, i, i + 1);
                    SwitchArrayItem(byteArray, i + 2, i + 3);
                }
                break;
            case DataFormat.CDAB:
                for (var i = 0; i < byteArray.Length; i += 4)
                    SwitchArrayItem(byteArray, i, i + 2, 2);
                break;
            case DataFormat.ABCD:
            default:
                break;
        }

        return ToBoolArray(ToBitArray(byteArray));
    }
    #endregion

    #region UshortToValue
    public static bool[] UshortArrayToBoolArray(ushort[] input, DataFormat format)
    {
        var byteArray = ToByteArray(input);
        switch (format)
        {
            case DataFormat.DCBA:
            case DataFormat.BADC:
                for (var i = 0; i < byteArray.Length; i+=2)
                    SwitchArrayItem(byteArray, i, i + 1);
                break;
            case DataFormat.CDAB:
            case DataFormat.ABCD:
            default:
                break;
        }

        return ToBoolArray(ToBitArray(byteArray));
    }
    public static byte[] UshortArrayToByteArray(ushort[] input, DataFormat format)
    {
        var byteArray = ToByteArray(input);
        switch (format)
        {
            case DataFormat.DCBA:
            case DataFormat.BADC:
                for (var i = 0; i < byteArray.Length; i+=2)
                    SwitchArrayItem(byteArray, i, i + 1);
                break;
            case DataFormat.CDAB:
            case DataFormat.ABCD:
            default:
                break;
        }

        return byteArray;
    }
    public static sbyte[] UshortArrayToSbyteArray(ushort[] input, DataFormat format)
    {
        var byteArray = ToByteArray(input);
        switch (format)
        {
            case DataFormat.DCBA:
            case DataFormat.BADC:
                for (var i = 0; i < byteArray.Length; i+=2)
                    SwitchArrayItem(byteArray, i, i + 1);
                break;
            case DataFormat.CDAB:
            case DataFormat.ABCD:
            default:
                break;
        }

        return ToSbyteArray(byteArray);
    }
    public static ushort[] UshortArrayToUshortArray(ushort[] input, DataFormat format)
    {
        var byteArray = ToByteArray(input);
        switch (format)
        {
            case DataFormat.DCBA:
            case DataFormat.BADC:
                for (var i = 0; i < byteArray.Length; i+=2)
                    SwitchArrayItem(byteArray, i, i + 1);
                break;
            case DataFormat.CDAB:
            case DataFormat.ABCD:
            default:
                break;
        }

        return ToUshortArray(byteArray);
    }
    public static short[] UshortArrayToShortArray(ushort[] input, DataFormat format)
    {
        var byteArray = ToByteArray(input);
        switch (format)
        {
            case DataFormat.DCBA:
            case DataFormat.BADC:
                for (var i = 0; i < byteArray.Length; i+=2)
                    SwitchArrayItem(byteArray, i, i + 1);
                break;
            case DataFormat.CDAB:
            case DataFormat.ABCD:
            default:
                break;
        }

        return ToShortArray(byteArray);
    }
    public static int[] UshortArrayToIntArray(ushort[] input, DataFormat format)
    {
        var byteArray = ToByteArray(input);
        var remainder = byteArray.Length % 4;
        if (remainder != 0) byteArray = [..byteArray, ..new byte[remainder]];
        switch (format)
        {
            case DataFormat.DCBA:
                for (var i = 0; i < byteArray.Length; i += 4)
                {
                    SwitchArrayItem(byteArray, i, i + 3);
                    SwitchArrayItem(byteArray, i + 1, i + 2);
                }
                break;
            case DataFormat.BADC:
                for (var i = 0; i < byteArray.Length; i += 4)
                {
                    SwitchArrayItem(byteArray, i, i + 1);
                    SwitchArrayItem(byteArray, i + 2, i + 3);
                }
                break;
            case DataFormat.CDAB:
                for (var i = 0; i < byteArray.Length; i += 4)
                    SwitchArrayItem(byteArray, i, i + 2, 2);
                break;
            case DataFormat.ABCD:
            default:
                break;
        }

        return ToIntArray(byteArray);
    }
    public static uint[] UshortArrayToUintArray(ushort[] input, DataFormat format)
    {
        var byteArray = ToByteArray(input);
        var remainder = byteArray.Length % 4;
        if (remainder != 0) byteArray = [..byteArray, ..new byte[remainder]];
        switch (format)
        {
            case DataFormat.DCBA:
                for (var i = 0; i < byteArray.Length; i += 4)
                {
                    SwitchArrayItem(byteArray, i, i + 3);
                    SwitchArrayItem(byteArray, i + 1, i + 2);
                }
                break;
            case DataFormat.BADC:
                for (var i = 0; i < byteArray.Length; i += 4)
                {
                    SwitchArrayItem(byteArray, i, i + 1);
                    SwitchArrayItem(byteArray, i + 2, i + 3);
                }
                break;
            case DataFormat.CDAB:
                for (var i = 0; i < byteArray.Length; i += 4)
                    SwitchArrayItem(byteArray, i, i + 2, 2);
                break;
            case DataFormat.ABCD:
            default:
                break;
        }

        return ToUintArray(byteArray);
    }
    public static float[] UshortArrayToFloatArray(ushort[] input, DataFormat format)
    {
        var byteArray = ToByteArray(input);
        var remainder = byteArray.Length % 4;
        if (remainder != 0) byteArray = [..byteArray, ..new byte[remainder]];
        switch (format)
        {
            case DataFormat.DCBA:
                for (var i = 0; i < byteArray.Length; i += 4)
                {
                    SwitchArrayItem(byteArray, i, i + 3);
                    SwitchArrayItem(byteArray, i + 1, i + 2);
                }
                break;
            case DataFormat.BADC:
                for (var i = 0; i < byteArray.Length; i += 4)
                {
                    SwitchArrayItem(byteArray, i, i + 1);
                    SwitchArrayItem(byteArray, i + 2, i + 3);
                }
                break;
            case DataFormat.CDAB:
                for (var i = 0; i < byteArray.Length; i += 4)
                    SwitchArrayItem(byteArray, i, i + 2, 2);
                break;
            case DataFormat.ABCD:
            default:
                break;
        }

        return ToFloatArray(byteArray);
    }
    public static double[] UshortArrayToDoubleArray(ushort[] input, DataFormat format)
    {
        var byteArray = ToByteArray(input);
        var remainder = byteArray.Length % 8;
        if (remainder != 0) byteArray = [..byteArray, ..new byte[remainder]];
        switch (format)
        {
            case DataFormat.DCBA:
                for (var i = 0; i < byteArray.Length; i += 4)
                {
                    SwitchArrayItem(byteArray, i, i + 3);
                    SwitchArrayItem(byteArray, i + 1, i + 2);
                }
                break;
            case DataFormat.BADC:
                for (var i = 0; i < byteArray.Length; i += 4)
                {
                    SwitchArrayItem(byteArray, i, i + 1);
                    SwitchArrayItem(byteArray, i + 2, i + 3);
                }
                break;
            case DataFormat.CDAB:
                for (var i = 0; i < byteArray.Length; i += 4)
                    SwitchArrayItem(byteArray, i, i + 2, 2);
                break;
            case DataFormat.ABCD:
            default:
                break;
        }

        return ToDoubleArray(byteArray);
    }
    public static long[] UshortArrayToLongArray(ushort[] input, DataFormat format)
    {
        var byteArray = ToByteArray(input);
        var remainder = byteArray.Length % 8;
        if (remainder != 0) byteArray = [..byteArray, ..new byte[remainder]];
        switch (format)
        {
            case DataFormat.DCBA:
                for (var i = 0; i < byteArray.Length; i += 4)
                {
                    SwitchArrayItem(byteArray, i, i + 3);
                    SwitchArrayItem(byteArray, i + 1, i + 2);
                }
                break;
            case DataFormat.BADC:
                for (var i = 0; i < byteArray.Length; i += 4)
                {
                    SwitchArrayItem(byteArray, i, i + 1);
                    SwitchArrayItem(byteArray, i + 2, i + 3);
                }
                break;
            case DataFormat.CDAB:
                for (var i = 0; i < byteArray.Length; i += 4)
                    SwitchArrayItem(byteArray, i, i + 2, 2);
                break;
            case DataFormat.ABCD:
            default:
                break;
        }

        return ToLongArray(byteArray);
    }
    public static ulong[] UshortArrayToUlongArray(ushort[] input, DataFormat format)
    {
        var byteArray = ToByteArray(input);
        var remainder = byteArray.Length % 8;
        if (remainder != 0) byteArray = [..byteArray, ..new byte[remainder]];
        switch (format)
        {
            case DataFormat.DCBA:
                for (var i = 0; i < byteArray.Length; i += 4)
                {
                    SwitchArrayItem(byteArray, i, i + 3);
                    SwitchArrayItem(byteArray, i + 1, i + 2);
                }
                break;
            case DataFormat.BADC:
                for (var i = 0; i < byteArray.Length; i += 4)
                {
                    SwitchArrayItem(byteArray, i, i + 1);
                    SwitchArrayItem(byteArray, i + 2, i + 3);
                }
                break;
            case DataFormat.CDAB:
                for (var i = 0; i < byteArray.Length; i += 4)
                    SwitchArrayItem(byteArray, i, i + 2, 2);
                break;
            case DataFormat.ABCD:
            default:
                break;
        }

        return ToUlongArray(byteArray);
    }
    #endregion
    
    #region BoolToValue
    public static byte[] BoolArrayToByteArray(bool[] input)
    {
        return ToByteArray(input);
    }
    public static sbyte[] BoolArrayToSbyteArray(bool[] input)
    {
        return ToSbyteArray(ToByteArray(input));
    }
    public static short[] BoolArrayToShortArray(bool[] input, DataFormat format)
    {
        var byteArray = ToByteArray(input);
        if (byteArray.Length % 2 != 0) byteArray = [..byteArray, 0x00];
        switch (format)
        {
            case DataFormat.DCBA:
            case DataFormat.BADC:
                for (var i = 0; i < byteArray.Length; i+=2)
                    SwitchArrayItem(byteArray, i, i + 1);
                break;
            case DataFormat.CDAB:
            case DataFormat.ABCD:
            default:
                break;
        }

        return ToShortArray(byteArray);
    }
    public static ushort[] BoolArrayToUshortArray(bool[] input, DataFormat format)
    {
        var byteArray = ToByteArray(input);
        if (byteArray.Length % 2 != 0) byteArray = [..byteArray, 0x00];
        switch (format)
        {
            case DataFormat.DCBA:
            case DataFormat.BADC:
                for (var i = 0; i < byteArray.Length; i+=2)
                    SwitchArrayItem(byteArray, i, i + 1);
                break;
            case DataFormat.CDAB:
            case DataFormat.ABCD:
            default:
                break;
        }

        return ToUshortArray(byteArray);
    }
    public static int[] BoolArrayToIntArray(bool[] input, DataFormat format)
    {
        var byteArray = ToByteArray(input);
        var remainder = byteArray.Length % 4;
        if (remainder != 0) byteArray = [..byteArray, ..new byte[remainder]];
        switch (format)
        {
            case DataFormat.DCBA:
                for (var i = 0; i < byteArray.Length; i += 4)
                {
                    SwitchArrayItem(byteArray, i, i + 3);
                    SwitchArrayItem(byteArray, i + 1, i + 2);
                }
                break;
            case DataFormat.BADC:
                for (var i = 0; i < byteArray.Length; i += 4)
                {
                    SwitchArrayItem(byteArray, i, i + 1);
                    SwitchArrayItem(byteArray, i + 2, i + 3);
                }
                break;
            case DataFormat.CDAB:
                for (var i = 0; i < byteArray.Length; i += 4)
                    SwitchArrayItem(byteArray, i, i + 2, 2);
                break;
            case DataFormat.ABCD:
            default:
                break;
        }

        return ToIntArray(byteArray);
    }
    public static uint[] BoolArrayToUintArray(bool[] input, DataFormat format)
    {
        var byteArray = ToByteArray(input);
        var remainder = byteArray.Length % 4;
        if (remainder != 0) byteArray = [..byteArray, ..new byte[remainder]];
        switch (format)
        {
            case DataFormat.DCBA:
                for (var i = 0; i < byteArray.Length; i += 4)
                {
                    SwitchArrayItem(byteArray, i, i + 3);
                    SwitchArrayItem(byteArray, i + 1, i + 2);
                }
                break;
            case DataFormat.BADC:
                for (var i = 0; i < byteArray.Length; i += 4)
                {
                    SwitchArrayItem(byteArray, i, i + 1);
                    SwitchArrayItem(byteArray, i + 2, i + 3);
                }
                break;
            case DataFormat.CDAB:
                for (var i = 0; i < byteArray.Length; i += 4)
                    SwitchArrayItem(byteArray, i, i + 2, 2);
                break;
            case DataFormat.ABCD:
            default:
                break;
        }

        return ToUintArray(byteArray);
    }
    public static float[] BoolArrayToFloatArray(bool[] input, DataFormat format)
    {
        var byteArray = ToByteArray(input);
        var remainder = byteArray.Length % 4;
        if (remainder != 0) byteArray = [..byteArray, ..new byte[remainder]];
        switch (format)
        {
            case DataFormat.DCBA:
                for (var i = 0; i < byteArray.Length; i += 4)
                {
                    SwitchArrayItem(byteArray, i, i + 3);
                    SwitchArrayItem(byteArray, i + 1, i + 2);
                }
                break;
            case DataFormat.BADC:
                for (var i = 0; i < byteArray.Length; i += 4)
                {
                    SwitchArrayItem(byteArray, i, i + 1);
                    SwitchArrayItem(byteArray, i + 2, i + 3);
                }
                break;
            case DataFormat.CDAB:
                for (var i = 0; i < byteArray.Length; i += 4)
                    SwitchArrayItem(byteArray, i, i + 2, 2);
                break;
            case DataFormat.ABCD:
            default:
                break;
        }

        return ToFloatArray(byteArray);
    }
    public static double[] BoolArrayToDoubleArray(bool[] input, DataFormat format)
    {
        var byteArray = ToByteArray(input);
        var remainder = byteArray.Length % 8;
        if (remainder != 0) byteArray = [..byteArray, ..new byte[remainder]];
        switch (format)
        {
            case DataFormat.DCBA:
                for (var i = 0; i < byteArray.Length; i += 4)
                {
                    SwitchArrayItem(byteArray, i, i + 3);
                    SwitchArrayItem(byteArray, i + 1, i + 2);
                }
                break;
            case DataFormat.BADC:
                for (var i = 0; i < byteArray.Length; i += 4)
                {
                    SwitchArrayItem(byteArray, i, i + 1);
                    SwitchArrayItem(byteArray, i + 2, i + 3);
                }
                break;
            case DataFormat.CDAB:
                for (var i = 0; i < byteArray.Length; i += 4)
                    SwitchArrayItem(byteArray, i, i + 2, 2);
                break;
            case DataFormat.ABCD:
            default:
                break;
        }

        return ToDoubleArray(byteArray);
    }
    public static long[] BoolArrayToLongArray(bool[] input, DataFormat format)
    {
        var byteArray = ToByteArray(input);
        var remainder = byteArray.Length % 8;
        if (remainder != 0) byteArray = [..byteArray, ..new byte[remainder]];
        switch (format)
        {
            case DataFormat.DCBA:
                for (var i = 0; i < byteArray.Length; i += 4)
                {
                    SwitchArrayItem(byteArray, i, i + 3);
                    SwitchArrayItem(byteArray, i + 1, i + 2);
                }
                break;
            case DataFormat.BADC:
                for (var i = 0; i < byteArray.Length; i += 4)
                {
                    SwitchArrayItem(byteArray, i, i + 1);
                    SwitchArrayItem(byteArray, i + 2, i + 3);
                }
                break;
            case DataFormat.CDAB:
                for (var i = 0; i < byteArray.Length; i += 4)
                    SwitchArrayItem(byteArray, i, i + 2, 2);
                break;
            case DataFormat.ABCD:
            default:
                break;
        }

        return ToLongArray(byteArray);
    }
    public static ulong[] BoolArrayToUlongArray(bool[] input, DataFormat format)
    {
        var byteArray = ToByteArray(input);
        var remainder = byteArray.Length % 8;
        if (remainder != 0) byteArray = [..byteArray, ..new byte[remainder]];
        switch (format)
        {
            case DataFormat.DCBA:
                for (var i = 0; i < byteArray.Length; i += 4)
                {
                    SwitchArrayItem(byteArray, i, i + 3);
                    SwitchArrayItem(byteArray, i + 1, i + 2);
                }
                break;
            case DataFormat.BADC:
                for (var i = 0; i < byteArray.Length; i += 4)
                {
                    SwitchArrayItem(byteArray, i, i + 1);
                    SwitchArrayItem(byteArray, i + 2, i + 3);
                }
                break;
            case DataFormat.CDAB:
                for (var i = 0; i < byteArray.Length; i += 4)
                    SwitchArrayItem(byteArray, i, i + 2, 2);
                break;
            case DataFormat.ABCD:
            default:
                break;
        }

        return ToUlongArray(byteArray);
    }
    #endregion
    
    public static BitArray ToBitArray(byte input)
    {
        return new BitArray([input]);
    }
    public static BitArray ToBitArray(byte[] input)
    {
        return new BitArray(input);
    }
    public static BitArray ToBitArray(bool[] input)
    {
        return new  BitArray(input);
    }
    public static byte ToByte(BitArray input, int start)
    {
        var max = input.Length - start;
        if (max > 8) max = 8;
        var result = 0;
        for (var i = 0; i < max; i++)
            if (input.Get(start + i))
                result |= 1 << i;
        return Convert.ToByte(result);
    }
    public static bool[] ToBoolArray(BitArray input)
    {
        var boolArray = new bool[input.Length];
        for (var i = 0; i < boolArray.Length; i++)
            boolArray[i] = input.Get(i);
        return boolArray;
    }
    public static byte[] ToByteArray(bool[] input)
    {
        var bitArray = ToBitArray(input);
        var result = new byte[(input.Length + 7) / 8];
        for (var i = 0; i < result.Length; i++)
            result[i] = ToByte(bitArray, i * 8);
        return result;
    }
    public static byte[] ToByteArray(sbyte[] input)
    {
        var result = new byte[input.Length];
        Buffer.BlockCopy(input, 0, result, 0, result.Length);
        return result;
    }
    public static byte[] ToByteArray(short[] input)
    {
        var result = new byte[input.Length * 2];
        Buffer.BlockCopy(input, 0, result, 0, result.Length);
        return result;
    }
    public static byte[] ToByteArray(ushort[] input)
    {
        var result = new byte[input.Length * 2];
        Buffer.BlockCopy(input, 0, result, 0, result.Length);
        return result;
    }
    public static byte[] ToByteArray(int[] input)
    {
        var result = new byte[input.Length * 4];
        Buffer.BlockCopy(input, 0, result, 0, result.Length);
        return result;
    }
    public static byte[] ToByteArray(uint[] input)
    {
        var result = new byte[input.Length * 4];
        Buffer.BlockCopy(input, 0, result, 0, result.Length);
        return result;
    }
    public static byte[] ToByteArray(float[] input)
    {
        var result = new byte[input.Length * 4];
        Buffer.BlockCopy(input, 0, result, 0, result.Length);
        return result;
    }
    public static byte[] ToByteArray(long[] input)
    {
        var result = new byte[input.Length * 8];
        Buffer.BlockCopy(input, 0, result, 0, result.Length);
        return result;
    }
    public static byte[] ToByteArray(ulong[] input)
    {
        var result = new byte[input.Length * 8];
        Buffer.BlockCopy(input, 0, result, 0, result.Length);
        return result;
    }
    public static byte[] ToByteArray(double[] input)
    {
        var result = new byte[input.Length * 8];
        Buffer.BlockCopy(input, 0, result, 0, result.Length);
        return result;
    }
    public static sbyte[] ToSbyteArray(byte[] input)
    {
        var result = new sbyte[input.Length];
        Buffer.BlockCopy(input, 0, result, 0, input.Length);
        return result;
    }
    public static short[] ToShortArray(byte[] input)
    {
        var result = new short[(input.Length + 1) / 2];
        Buffer.BlockCopy(input, 0, result, 0, input.Length);
        return result;
    }
    public static ushort[] ToUshortArray(byte[] input)
    {
        var result = new ushort[(input.Length + 1) / 2];
        Buffer.BlockCopy(input, 0, result, 0, input.Length);
        return result;
    }
    public static int[] ToIntArray(byte[] input)
    {
        var result = new int[(input.Length + 3) / 4];
        Buffer.BlockCopy(input, 0, result, 0, input.Length);
        return result;
    }
    public static uint[] ToUintArray(byte[] input)
    {
        var result = new uint[(input.Length + 3) / 4];
        Buffer.BlockCopy(input, 0, result, 0, input.Length);
        return result;
    }
    public static float[] ToFloatArray(byte[] input)
    {
        var result = new float[(input.Length + 3) / 4];
        Buffer.BlockCopy(input, 0, result, 0, input.Length);
        return result;
    }
    public static long[] ToLongArray(byte[] input)
    {
        var result = new long[(input.Length + 7) / 8];
        Buffer.BlockCopy(input, 0, result, 0, input.Length);
        return result;
    }
    public static ulong[] ToUlongArray(byte[] input)
    {
        var result = new ulong[(input.Length + 7) / 8];
        Buffer.BlockCopy(input, 0, result, 0, input.Length);
        return result;
    }
    public static double[] ToDoubleArray(byte[] input)
    {
        var result = new double[(input.Length + 7) / 8];
        Buffer.BlockCopy(input, 0, result, 0, input.Length);
        return result;
    }
    public static void SwitchArrayItem<T>(T[] input, int sourceIndex, int targetIndex, int len = 1)
    {
        if (len < 0) return;
        var min = Math.Min(input.Length - sourceIndex, input.Length - targetIndex);
        if (len > min) len = min;
        for (var i = 0; i < len; i++)
        {
            (input[sourceIndex + i], input[targetIndex + i]) = (input[targetIndex + i], input[sourceIndex + i]);
        }
    }
    public static bool[] ToBoolArray(string[] input, bool isHex = false)
    {
        var output = new bool[input.Length];
        if (isHex)
            for (var i = 0; i < output.Length; i++)
            {
                try
                {
                    output[i] = Convert.ToByte(input[i], 16) != 0;
                }
                catch (Exception)
                {
                    output[i] = false;
                }
            }
        else
            for (var i = 0; i < output.Length; i++)
                output[i] = byte.TryParse(input[i], out var result) && result != 0;
        return output;
    }
    public static byte[] ToByteArray(string[] input, bool isHex = false)
    {
        var output = new byte[input.Length];
        if (isHex)
            for (var i = 0; i < output.Length; i++)
            {
                try
                {
                    output[i] = Convert.ToByte(input[i], 16);
                }
                catch (Exception)
                {
                    output[i] = 0;
                }
            }
        else
            for (var i = 0; i < output.Length; i++)
                output[i] = byte.TryParse(input[i], out var result) ? result : new byte();
        return output;
    }
    public static sbyte[] ToSbyteArray(string[] input, bool isHex = false)
    {
        var output = new sbyte[input.Length];
        if (isHex)
            for (var i = 0; i < output.Length; i++)
            {
                try
                {
                    output[i] = Convert.ToSByte(input[i], 16);
                }
                catch (Exception)
                {
                    output[i] = 0;
                }
            }
        else
            for (var i = 0; i < output.Length; i++)
                output[i] = sbyte.TryParse(input[i], out var result) ? result : new sbyte();
        return output;
    }
    public static short[] ToShortArray(string[] input, bool isHex = false)
    {
        var output = new short[input.Length];
        if (isHex)
            for (var i = 0; i < output.Length; i++)
            {
                try
                {
                    output[i] = Convert.ToInt16(input[i], 16);
                }
                catch (Exception)
                {
                    output[i] = 0;
                }
            }
        else
            for (var i = 0; i < output.Length; i++)
                output[i] = short.TryParse(input[i], out var result) ? result : new short();
        return output;
    }
    public static ushort[] ToUshortArray(string[] input, bool isHex = false)
    {
        var output = new ushort[input.Length];
        if (isHex)
            for (var i = 0; i < output.Length; i++)
            {
                try
                {
                    output[i] = Convert.ToUInt16(input[i], 16);
                }
                catch (Exception)
                {
                    output[i] = 0;
                }
            }
        else
            for (var i = 0; i < output.Length; i++)
                output[i] = ushort.TryParse(input[i], out var result) ? result : new ushort();
        return output;
    }
    public static int[] ToIntArray(string[] input, bool isHex = false)
    {
        var output = new int[input.Length];
        if (isHex)
            for (var i = 0; i < output.Length; i++)
            {
                try
                {
                    output[i] = Convert.ToInt32(input[i], 16);
                }
                catch (Exception)
                {
                    output[i] = 0;
                }
            }
        else
            for (var i = 0; i < output.Length; i++)
                output[i] = int.TryParse(input[i], out var result) ? result : 0;
        return output;
    }
    public static uint[] ToUintArray(string[] input, bool isHex = false)
    {
        var output = new uint[input.Length];
        if (isHex)
            for (var i = 0; i < output.Length; i++)
            {
                try
                {
                    output[i] = Convert.ToUInt32(input[i], 16);
                }
                catch (Exception)
                {
                    output[i] = 0;
                }
            }
        else
            for (var i = 0; i < output.Length; i++)
                output[i] = uint.TryParse(input[i], out var result) ? result : 0;
        return output;
    }
    public static long[] ToLongArray(string[] input, bool isHex = false)
    {
        var output = new long[input.Length];
        if (isHex)
            for (var i = 0; i < output.Length; i++)
            {
                try
                {
                    output[i] = Convert.ToInt64(input[i], 16);
                }
                catch (Exception)
                {
                    output[i] = 0;
                }
            }
        else
            for (var i = 0; i < output.Length; i++)
                output[i] = long.TryParse(input[i], out var result) ? result : 0;
        return output;
    }
    public static ulong[] ToUlongArray(string[] input, bool isHex = false)
    {
        var output = new ulong[input.Length];
        if (isHex)
            for (var i = 0; i < output.Length; i++)
            {
                try
                {
                    output[i] = Convert.ToUInt64(input[i], 16);
                }
                catch (Exception)
                {
                    output[i] = 0;
                }
            }
        else
            for (var i = 0; i < output.Length; i++)
                output[i] = ulong.TryParse(input[i], out var result) ? result : 0;
        return output;
    }
    public static float[] ToFloatArray(string[] input, bool isHex = false)
    {
        var output = new float[input.Length];
        if (isHex)
            for (var i = 0; i < output.Length; i++)
            {
                try
                {
                    var uit = Convert.ToUInt32(input[i], 16);
                    output[i] = BitConverter.ToSingle(BitConverter.GetBytes(uit));
                }
                catch (Exception)
                {
                    output[i] = 0F;
                }
            }
        else
            for (var i = 0; i < output.Length; i++)
                output[i] = float.TryParse(input[i], out var result) ? result : 0F;
        return output;
    }
    public static double[] ToDoubleArray(string[] input, bool isHex = false)
    {
        var output = new double[input.Length];
        if (isHex)
            for (var i = 0; i < output.Length; i++)
            {
                try
                {
                    var ult = Convert.ToUInt64(input[i], 16);
                    output[i] = BitConverter.ToDouble(BitConverter.GetBytes(ult));
                }
                catch (Exception)
                {
                    output[i] = 0F;
                }
            }
        else
            for (var i = 0; i < output.Length; i++)
                output[i] = double.TryParse(input[i], out var result) ? result : 0F;
        return output;
    }
    public static string ToHexString(bool[] input)
    {
        return Convert.ToHexString(ToByteArray(input));
    }
    public static string ToHexString(byte[] input)
    {
        return Convert.ToHexString(input);
    }
    public static string ToHexString(sbyte[] input)
    {
        return Convert.ToHexString(ToByteArray(input));
    }
    public static string ToHexString(short[] input)
    {
        return Convert.ToHexString(ToByteArray(input));
    }
    public static string ToHexString(ushort[] input)
    {
        return Convert.ToHexString(ToByteArray(input));
    }
    public static string ToHexString(int[] input)
    {
        return Convert.ToHexString(ToByteArray(input));
    }
    public static string ToHexString(uint[] input)
    {
        return Convert.ToHexString(ToByteArray(input));
    }
    public static string ToHexString(long[] input)
    {
        return Convert.ToHexString(ToByteArray(input));
    }
    public static string ToHexString(ulong[] input)
    {
        return Convert.ToHexString(ToByteArray(input));
    }
    public static string ToHexString(float[] input)
    {
        return Convert.ToHexString(ToByteArray(input));
    }
    public static string ToHexString(double[] input)
    {
        return Convert.ToHexString(ToByteArray(input));
    }
}