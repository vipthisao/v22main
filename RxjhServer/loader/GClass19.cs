using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;

namespace loader
{
    // Token: 0x02000175 RID: 373
    public class GClass19
    {
        // Token: 0x06001E05 RID: 7685 RVA: 0x000098D4 File Offset: 0x00007AD4
        private static void smethod_0(int int_1)
        {
            Environment.Exit(int_1);
            Environment.FailFast(string.Format("{0:X}", int_1));
        }

        // Token: 0x06001E06 RID: 7686
        [DllImport("kernel32.dll")]
        private static extern IntPtr HeapCreate(int int_1, UIntPtr uintptr_0, UIntPtr uintptr_1);

        // Token: 0x06001E07 RID: 7687
        [DllImport("kernel32.dll")]
        private static extern IntPtr HeapAlloc(IntPtr intptr_0, int int_1, UIntPtr uintptr_0);

        // Token: 0x06001E08 RID: 7688
        [DllImport("kernel32.dll")]
        private static extern int HeapFree(IntPtr intptr_0, int int_1, IntPtr intptr_1);

        // Token: 0x06001E09 RID: 7689 RVA: 0x00220534 File Offset: 0x0021E734
        public static IntPtr smethod_1(int int_1)
        {
            bool flag = GClass19.g_hHeap == IntPtr.Zero;
            if (flag)
            {
                GClass19.g_hHeap = GClass19.HeapCreate(0, UIntPtr.Zero, UIntPtr.Zero);
            }
            return GClass19.HeapAlloc(GClass19.g_hHeap, 0, (UIntPtr)((ulong)((long)int_1)));
        }

        // Token: 0x06001E0A RID: 7690 RVA: 0x00220584 File Offset: 0x0021E784
        public static IntPtr smethod_2(IntPtr intptr_0, IntPtr intptr_1, int int_1)
        {
            Class8.Struct8 @struct = default(Class8.Struct8);
            Class8.smethod_0(ref @struct, GClass19.gstruct1_0.key, 16);
            byte[] array = new byte[int_1];
            Marshal.Copy(intptr_1, array, 0, int_1);
            Class8.smethod_1(ref @struct, array, ref array, int_1);
            Marshal.Copy(array, 0, intptr_0, int_1);
            return intptr_0;
        }

        // Token: 0x06001E0B RID: 7691 RVA: 0x000098F4 File Offset: 0x00007AF4
        public static void smethod_3(IntPtr intptr_0)
        {
            GClass19.HeapFree(GClass19.g_hHeap, 0, intptr_0);
        }

        // Token: 0x06001E0C RID: 7692 RVA: 0x002205DC File Offset: 0x0021E7DC
        public static IntPtr smethod_4(string string_1)
        {
            bool flag = string.IsNullOrEmpty(string_1);
            IntPtr zero;
            if (flag)
            {
                zero = GClass19.imagebase;
            }
            else
            {
                foreach (GStruct0 gstruct in GClass19.g_module)
                {
                    int i = 0;
                    byte[] array = new byte[12];
                    while (i < 12)
                    {
                        array[i] = (byte)(gstruct.name[i] - 1 ^ gstruct.key[i]);
                        bool flag2 = array[i] == 0;
                        if (flag2)
                        {
                            break;
                        }
                        i++;
                    }
                    string @string = Encoding.ASCII.GetString(array, 0, i);
                    bool flag3 = string_1 == @string;
                    if (flag3)
                    {
                        return (IntPtr)((long)gstruct.ulong_0);
                    }
                }
                zero = IntPtr.Zero;
            }
            return zero;
        }

        // Token: 0x06001E0D RID: 7693 RVA: 0x00009679 File Offset: 0x00007879
        private static void smethod_5(string string_1)
        {
            Debug.Write(string_1);
        }

        // Token: 0x06001E0E RID: 7694 RVA: 0x00009683 File Offset: 0x00007883
        private static void smethod_6(string string_1)
        {
            Debug.WriteLine(string_1);
        }

        // Token: 0x06001E0F RID: 7695 RVA: 0x002206D8 File Offset: 0x0021E8D8
        private static void smethod_7()
        {
            string name = Assembly.GetExecutingAssembly().GetModules()[0].Name;
            string text = DateTime.Now.ToLocalTime().ToString("yyyy.MM.dd_hh.mm.ss");
            string str = string.Concat(new string[]
            {
                "log_",
                name,
                "_execute_",
                text,
                ".txt"
            });
            bool flag = !Directory.Exists("d:");
            if (flag)
            {
                GClass19.string_0 = str;
            }
            else
            {
                bool flag2 = !Directory.Exists("d:\\log");
                if (flag2)
                {
                    Directory.CreateDirectory("d:\\log");
                }
                bool flag3 = Directory.Exists("d:\\log");
                if (flag3)
                {
                    GClass19.string_0 = "d:\\log\\" + str;
                }
            }
            Debug.Write("log file: " + GClass19.string_0);
            GClass19.streamWriter_0 = new StreamWriter(GClass19.string_0, false);
            bool flag4 = GClass19.streamWriter_0 != null;
            if (flag4)
            {
                GClass19.streamWriter_0.WriteLine(DateTime.Now.ToLocalTime().ToString());
                GClass19.streamWriter_0.Close();
                GClass19.streamWriter_0 = new StreamWriter(GClass19.string_0, true);
            }
        }

        // Token: 0x06001E10 RID: 7696 RVA: 0x00220810 File Offset: 0x0021EA10
        private static void smethod_8(string string_1)
        {
            try
            {
                GClass19.int_0++;
                bool flag = GClass19.int_0 >= 100;
                if (flag)
                {
                    GClass19.int_0 = 0;
                    GClass19.streamWriter_0.Close();
                    GClass19.streamWriter_0 = new StreamWriter(GClass19.string_0, true);
                }
                bool flag2 = GClass19.streamWriter_0 == null;
                if (flag2)
                {
                    GClass19.smethod_7();
                }
                bool flag3 = GClass19.streamWriter_0 != null;
                if (flag3)
                {
                    GClass19.streamWriter_0.Write(string_1);
                    GClass19.streamWriter_0.Flush();
                }
                else
                {
                    Debug.Write("fail to output: " + string_1);
                }
            }
            catch (Exception ex)
            {
                Debug.Write("fail to output: " + string_1 + "as " + ex.Message);
            }
        }

        // Token: 0x06001E11 RID: 7697 RVA: 0x002208E0 File Offset: 0x0021EAE0
        private static void smethod_9(string string_1)
        {
            try
            {
                GClass19.int_0++;
                bool flag = GClass19.int_0 >= 100;
                if (flag)
                {
                    GClass19.int_0 = 0;
                    GClass19.streamWriter_0.Close();
                    GClass19.streamWriter_0 = new StreamWriter(GClass19.string_0, true);
                }
                bool flag2 = GClass19.streamWriter_0 == null;
                if (flag2)
                {
                    GClass19.smethod_7();
                }
                bool flag3 = GClass19.streamWriter_0 != null;
                if (flag3)
                {
                    GClass19.streamWriter_0.WriteLine(string_1);
                    GClass19.streamWriter_0.Flush();
                }
                else
                {
                    Debug.Write("fail to outputline: " + string_1);
                }
            }
            catch (Exception ex)
            {
                Debug.Write("fail to outputline: " + string_1 + "as " + ex.Message);
            }
        }

        // Token: 0x06001E12 RID: 7698 RVA: 0x002209B0 File Offset: 0x0021EBB0
        public static int smethod_10(object[] object_0, int int_1, int int_2, int int_3)
        {
            try
            {
                StackTrace stackTrace = new StackTrace();
                StackFrame frame = stackTrace.GetFrame(1);
                MethodBase method = frame.GetMethod();
                GClass19.smethod_8("execute: " + method.ToString());
                bool flag = method.ReflectedType != null;
                if (flag)
                {
                    GClass19.smethod_9(" in " + method.ReflectedType.ToString());
                }
            }
            catch (Exception)
            {
                GClass19.smethod_9("\t----catch exeption when logging execution");
            }
            IntPtr intptr_ = GClass21.smethod_5(GClass19.imagebase, (uint)int_1);
            byte[] array = GClass21.smethod_7(object_0);
            byte[] array2 = new byte[array.Length];
            int int_4 = array.Length;
            GClass19.GDelegate2 gdelegate = (GClass19.GDelegate2)Marshal.GetDelegateForFunctionPointer(GClass19.gstruct3_0.gstruct2_0.execute, typeof(GClass19.GDelegate2));
            gdelegate(intptr_, int_2, array, int_4, array2, ref int_4, int_3);
            object[] array3 = GClass21.smethod_14(array2);
            for (int i = 0; i < array3.Length; i++)
            {
                object_0[i] = array3[i];
            }
            return 0;
        }

        // Token: 0x06001E13 RID: 7699 RVA: 0x00220ACC File Offset: 0x0021ECCC
        public static int smethod_11(byte[] byte_0, byte[] byte_1)
        {
            int num = byte_1.Length;
            IntPtr intPtr = Marshal.AllocHGlobal(num);
            Marshal.Copy(byte_1, 0, intPtr, num);
            GClass19.gstruct3_0.gstruct2_0.gdelegate3_0(intPtr, intPtr, num);
            Marshal.Copy(intPtr, byte_0, 0, num);
            Marshal.FreeHGlobal(intPtr);
            return 0;
        }

        // Token: 0x06001E14 RID: 7700 RVA: 0x00220B20 File Offset: 0x0021ED20
        public static IntPtr smethod_12(IntPtr intptr_0, IntPtr intptr_1, int int_1)
        {
            Class8.Struct8 @struct = default(Class8.Struct8);
            byte[] array = new byte[32];
            for (int i = 0; i < 32; i++)
            {
                // Chuyển đổi giá trị int thành byte một cách rõ ràng
                array[i] = (byte)((GClass19.vb_key[i] ^ 60) - 195);
            }
            Class8.smethod_0(ref @struct, array, 32);
            byte[] array2 = new byte[int_1];
            Marshal.Copy(intptr_1, array2, 0, int_1);
            Class8.smethod_1(ref @struct, array2, ref array2, int_1);
            Marshal.Copy(array2, 0, intptr_0, int_1);
            return intptr_0;
        }


        // Token: 0x06001E15 RID: 7701 RVA: 0x00220BA0 File Offset: 0x0021EDA0
        public static void smethod_13(GStruct1 gstruct1_1)
        {
            GClass19.gstruct3_0.int_0 = Marshal.SizeOf(GClass19.gstruct3_0);
            GClass19.gstruct3_0.uint_0 = gstruct1_1.uint_0;
            GClass19.gstruct3_0.gstruct2_0.message = IntPtr.Zero;
            GClass19.gstruct3_0.gstruct2_0.gdelegate0_0 = new GClass19.GDelegate0(GClass19.smethod_4);
            GClass19.gstruct3_0.gstruct2_0.gdelegate1_0 = new GClass19.GDelegate1(GClass20.smethod_21);
            GClass19.gstruct3_0.gstruct2_0.gdelegate3_0 = new GClass19.GDelegate3(GClass19.smethod_12);
        }

        // Token: 0x06001E16 RID: 7702 RVA: 0x00220C3C File Offset: 0x0021EE3C
        public static IntPtr smethod_14(GStruct0 gstruct0_0, IntPtr intptr_0)
        {
            IntPtr intPtr = intptr_0;
            int num = Marshal.ReadInt32(intptr_0, 4);
            bool flag = (num & 1) != 0;
            if (flag)
            {
                int num2 = Marshal.ReadInt32(intptr_0, 0);
                IntPtr intPtr2 = GClass19.smethod_1(num2);
                IntPtr source = GClass21.smethod_1(intptr_0, 12U);
                IntPtr destination = GClass21.smethod_1(intPtr2, 12U);
                int num3 = num2 - 12;
                Class8.Struct8 @struct = default(Class8.Struct8);
                Class8.smethod_0(ref @struct, gstruct0_0.key, 16);
                byte[] array = new byte[num3];
                Marshal.Copy(source, array, 0, num3);
                Class8.smethod_1(ref @struct, array, ref array, num3);
                Marshal.Copy(array, 0, destination, num3);
                Marshal.WriteInt32(intPtr2, num2);
                int val = Marshal.ReadInt32(intptr_0, 8);
                Marshal.WriteInt32(intPtr2, 8, val);
                intPtr = intPtr2;
            }
            int num4 = Marshal.ReadInt32(intPtr, 8);
            bool flag2 = num4 != 0;
            if (flag2)
            {
                for (int i = Marshal.ReadInt32(intPtr, num4); i != 0; i = Marshal.ReadInt32(intPtr, num4))
                {
                    int uint_ = Marshal.ReadInt32(intPtr, i);
                    IntPtr intptr_ = GClass21.smethod_1(intPtr, (uint)uint_);
                    GClass21.smethod_0(intPtr, i, intptr_);
                    num4 += 4;
                }
            }
            return intPtr;
        }

        // Token: 0x06001E17 RID: 7703 RVA: 0x00220D5C File Offset: 0x0021EF5C
        public static int smethod_15(ref GStruct0 gstruct0_0)
        {
            IntPtr intPtr = GClass20.smethod_19(GClass19.gstruct1_0, GClass21.smethod_5(GClass19.imagebase, (uint)gstruct0_0.ulong_0));
            bool flag = intPtr == IntPtr.Zero;
            int result;
            if (flag)
            {
                result = 10;
            }
            else
            {
                gstruct0_0.ulong_0 = (ulong)((long)intPtr);
                result = 0;
            }
            return result;
        }

        // Token: 0x06001E18 RID: 7704 RVA: 0x00220DB4 File Offset: 0x0021EFB4
        public static int smethod_16(ref GClass19.GStruct3 gstruct3_1)
        {
            int num = 0;
            IntPtr intPtr = GClass21.smethod_5(GClass19.imagebase, GClass19.gstruct1_0.uint_2);
            int num2 = Marshal.SizeOf(intPtr) * 8;
            GStruct0 gstruct = (GStruct0)Marshal.PtrToStructure(intPtr, typeof(GStruct0));
            while (gstruct.ulong_0 > 0UL)
            {
                bool flag = (ulong)gstruct.uint_0 == (ulong)((long)num2);
                if (flag)
                {
                    num = GClass19.smethod_15(ref gstruct);
                    bool flag2 = num != 0;
                    if (flag2)
                    {
                        GClass19.smethod_0(num);
                    }
                    GClass19.g_module.Add(gstruct);
                    IntPtr intPtr2 = GClass20.smethod_20((IntPtr)((long)gstruct.ulong_0), "vb_onload");
                    bool flag3 = intPtr2 != IntPtr.Zero;
                    if (flag3)
                    {
                        IntPtr intptr_ = IntPtr.Zero;
                        bool flag4 = gstruct.ulong_1 > 0UL;
                        if (flag4)
                        {
                            IntPtr intPtr3 = GClass19.smethod_14(gstruct, GClass21.smethod_5(GClass19.imagebase, (uint)gstruct.ulong_1));
                            bool flag5 = intPtr3 != IntPtr.Zero;
                            if (flag5)
                            {
                                intptr_ = GClass21.smethod_1(intPtr3, 12U);
                            }
                        }
                        GClass19.GDelegate4 gdelegate = (GClass19.GDelegate4)Marshal.GetDelegateForFunctionPointer(intPtr2, typeof(GClass19.GDelegate4));
                        bool flag6 = gdelegate(ref gstruct3_1, intptr_) != 0;
                        if (flag6)
                        {
                            GClass19.smethod_0(12);
                        }
                    }
                }
                intPtr = GClass21.smethod_1(intPtr, (uint)Marshal.SizeOf(gstruct));
                gstruct = (GStruct0)Marshal.PtrToStructure(intPtr, typeof(GStruct0));
            }
            int num3 = GClass19.gstruct1_0.key.Length;
            IntPtr intPtr4 = Marshal.AllocHGlobal(num3);
            Marshal.Copy(GClass19.gstruct1_0.key, 0, intPtr4, num3);
            GClass19.gstruct3_0.gstruct2_0.gdelegate3_0(intPtr4, intPtr4, num3);
            Marshal.Copy(intPtr4, GClass19.gstruct1_0.key, 0, num3);
            Marshal.FreeHGlobal(intPtr4);
            return num;
        }

        // Token: 0x06001E19 RID: 7705 RVA: 0x00002F6D File Offset: 0x0000116D
        public static void smethod_17()
        {
        }

        // Token: 0x06001E1A RID: 7706 RVA: 0x00220F9C File Offset: 0x0021F19C
        public static void smethod_18(byte[] byte_0)
        {
            Class8.Struct8 @struct = default(Class8.Struct8);
            byte[] array = new byte[32];
            for (int i = 0; i < 32; i++)
            {
                // Chuyển đổi giá trị int thành byte một cách rõ ràng
                array[i] = (byte)((GClass19.vb_key[i] ^ 60) - 195);
            }
            Class8.smethod_0(ref @struct, array, 32);
            Class8.smethod_1(ref @struct, byte_0, ref byte_0, byte_0.Length);
        }


        // Token: 0x040015A9 RID: 5545
        public static IntPtr imagebase;

        // Token: 0x040015AA RID: 5546
        public static byte[] g_loader_context = new byte[]
        {
            44,
            0,
            0,
            0,
            0,
            0,
            0,
            0,
            0,
            0,
            0,
            0,
            0,
            160,
            71,
            0,
            0,
            0,
            0,
            0,
            0,
            0,
            0,
            0,
            0,
            0,
            0,
            0,
            112,
            143,
            15,
            37,
            168,
            105,
            95,
            76,
            99,
            106,
            252,
            17,
            215,
            153,
            167,
            133,
            221,
            221,
            221,
            221
        };

        // Token: 0x040015AB RID: 5547
        public static GStruct1 gstruct1_0;

        // Token: 0x040015AC RID: 5548
        public static IntPtr g_hHeap = IntPtr.Zero;

        // Token: 0x040015AD RID: 5549
        public static GClass19.GStruct3 gstruct3_0;

        // Token: 0x040015AE RID: 5550
        private static List<GStruct0> g_module = new List<GStruct0>();

        // Token: 0x040015AF RID: 5551
        private static StreamWriter streamWriter_0 = null;

        // Token: 0x040015B0 RID: 5552
        private static string string_0 = "log.txt";

        // Token: 0x040015B1 RID: 5553
        private static int int_0 = 0;

        // Token: 0x040015B2 RID: 5554
        public static byte[] vb_key = new byte[]
        {
            71,
            78,
            85,
            0,
            244,
            97,
            byte.MaxValue,
            43,
            125,
            27,
            216,
            151,
            25,
            248,
            byte.MaxValue,
            88,
            230,
            71,
            133,
            225,
            148,
            157,
            26,
            220,
            69,
            213,
            236,
            187,
            227,
            146,
            124,
            70
        };

        // Token: 0x02000176 RID: 374
        // (Invoke) Token: 0x06001E1E RID: 7710
        [UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        public delegate IntPtr GDelegate0(string string_0);

        // Token: 0x02000177 RID: 375
        // (Invoke) Token: 0x06001E22 RID: 7714
        [UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        public delegate IntPtr GDelegate1(IntPtr intptr_0, IntPtr intptr_1);

        // Token: 0x02000178 RID: 376
        // (Invoke) Token: 0x06001E26 RID: 7718
        [UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        public delegate int GDelegate2(IntPtr intptr_0, int int_0, [MarshalAs(UnmanagedType.LPArray)] byte[] byte_0, int int_1, [MarshalAs(UnmanagedType.LPArray)] byte[] byte_1, ref int int_2, int int_3);

        // Token: 0x02000179 RID: 377
        // (Invoke) Token: 0x06001E2A RID: 7722
        [UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        public delegate IntPtr GDelegate3(IntPtr intptr_0, IntPtr intptr_1, int int_0);

        // Token: 0x0200017A RID: 378
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct GStruct2
        {
            // Token: 0x040015B3 RID: 5555
            public IntPtr message;

            // Token: 0x040015B4 RID: 5556
            public IntPtr zero0;

            // Token: 0x040015B5 RID: 5557
            public GClass19.GDelegate0 gdelegate0_0;

            // Token: 0x040015B6 RID: 5558
            public GClass19.GDelegate1 gdelegate1_0;

            // Token: 0x040015B7 RID: 5559
            public IntPtr execute;

            // Token: 0x040015B8 RID: 5560
            public GClass19.GDelegate3 gdelegate3_0;

            // Token: 0x040015B9 RID: 5561
            public IntPtr zero1;
        }

        // Token: 0x0200017B RID: 379
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct GStruct3
        {
            // Token: 0x040015BA RID: 5562
            public int int_0;

            // Token: 0x040015BB RID: 5563
            public uint uint_0;

            // Token: 0x040015BC RID: 5564
            public GClass19.GStruct2 gstruct2_0;
        }

        // Token: 0x0200017C RID: 380
        // (Invoke) Token: 0x06001E2E RID: 7726
        [UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        public delegate int GDelegate4(ref GClass19.GStruct3 gstruct3_0, IntPtr intptr_0);
    }
}
