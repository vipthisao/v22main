using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using RxjhServer.HelperTools;

namespace RxjhServer
{
    // Token: 0x0200003A RID: 58
    public class Buffer
    {
        // Token: 0x06000336 RID: 822
        [DllImport("HelpTool.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
        public static extern void iCopyMemory(int int_0, int int_1, int int_2);

        // Token: 0x06000337 RID: 823
        [DllImport("HelpTool.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
        public static extern void Decrypt(int int_0, byte[] byte_0, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] byte[] byte_1);

        // Token: 0x06000338 RID: 824
        [DllImport("HelpTool.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
        public static extern void String2hex(string string_0, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] byte[] byte_0);

        // Token: 0x06000339 RID: 825 RVA: 0x0001D5A4 File Offset: 0x0001B7A4
        public static byte[] GetBytes(int int_0)
        {
            byte[] array = new byte[]
            {
                0,
                0,
                0,
                (byte)(int_0 >> 24 & 255)
            };
            array[2] = (byte)(int_0 >> 16 & 255);
            array[1] = (byte)(int_0 >> 8 & 255);
            array[0] = (byte)(int_0 & 255);
            return array;
        }

        // Token: 0x0600033A RID: 826 RVA: 0x0001D5F4 File Offset: 0x0001B7F4
        public static byte[] GetBytes(long long_0)
        {
            byte[] array = new byte[]
            {
                0,
                0,
                0,
                0,
                0,
                0,
                0,
                (byte)(long_0 >> 56 & 255L)
            };
            array[6] = (byte)(long_0 >> 48 & 255L);
            array[5] = (byte)(long_0 >> 40 & 255L);
            array[4] = (byte)(long_0 >> 32 & 255L);
            array[3] = (byte)(long_0 >> 24 & 255L);
            array[2] = (byte)(long_0 >> 16 & 255L);
            array[1] = (byte)(long_0 >> 8 & 255L);
            array[0] = (byte)(long_0 & 255L);
            return array;
        }

        // Token: 0x0600033B RID: 827 RVA: 0x0001D684 File Offset: 0x0001B884
        public static int ToInt32(byte[] byte_0, int int_0)
        {
            return (int)(byte_0[int_0] & byte.MaxValue) | (int)(byte_0[int_0 + 1] & byte.MaxValue) << 8 | (int)(byte_0[int_0 + 2] & byte.MaxValue) << 16 | (int)(byte_0[int_0 + 3] & byte.MaxValue) << 24;
        }

        // Token: 0x0600033C RID: 828 RVA: 0x0001D6CC File Offset: 0x0001B8CC
        public static short ToInt16(byte[] byte_0, int int_0)
        {
            return (short)((int)(byte_0[int_0] & byte.MaxValue) | (int)(byte_0[int_0 + 1] & byte.MaxValue) << 8);
        }

        // Token: 0x0600033D RID: 829 RVA: 0x0001D6F8 File Offset: 0x0001B8F8
        public static unsafe bool IsEquals(string str1, string str2)
        {
            if (str1.Length != str2.Length)
            {
                return false;
            }

            fixed (char* ptr1 = str1)
            fixed (char* ptr2 = str2)
            {
                char* p1 = ptr1;
                char* p2 = ptr2;

                for (int i = 0; i < str1.Length; i++)
                {
                    if (*p1 != *p2)
                    {
                        return false;
                    }
                    p1++;
                    p2++;
                }
            }

            return true;
        }


        // Token: 0x0600033E RID: 830 RVA: 0x0001D840 File Offset: 0x0001BA40
        public static void BlockCopy(byte[] src, int srcOffset, byte[] dst, int dstOffset, int count)
        {
            int num = src.Length;
            int num2 = dst.Length;
            bool flag = num - srcOffset < count || num2 - dstOffset < count;
            if (flag)
            {
                Form1.WriteLine(1, "Vuot qua kich thuoc mang - Mang muc tieu [" + Converter.ToString(dst) + "]" + Converter.ToString(src));
            }
            else
            {
                for (int i = 0; i < count; i++)
                {
                    dst[dstOffset + i] = src[srcOffset + i];
                }
            }
        }
    }
}
