using System;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;

namespace loader
{
    // Token: 0x02000180 RID: 384
    public class GClass21
    {
        // Token: 0x06001E58 RID: 7768
        [DllImport("kernel32.dll")]
        private static extern bool VirtualProtect(IntPtr intptr_0, int int_1, int int_2, out int int_3);

        // Token: 0x06001E59 RID: 7769
        [DllImport("kernel32.dll")]
        private static extern int VirtualQuery(IntPtr intptr_0, out GClass21.GStruct4 gstruct4_0, int int_1);

        // Token: 0x06001E5A RID: 7770
        [DllImport("kernel32.dll", EntryPoint = "VirtualQuery")]
        private static extern int VirtualQuery_1(IntPtr intptr_0, out GClass21.GStruct5 gstruct5_0, int int_1);

        // Token: 0x06001E5B RID: 7771 RVA: 0x0022223C File Offset: 0x0022043C
        public static void smethod_0(IntPtr intptr_0, int int_1, IntPtr intptr_1)
        {
            bool flag = Marshal.SizeOf(intptr_0) == 4;
            if (flag)
            {
                GClass21.GStruct4 gstruct = default(GClass21.GStruct4);
                GClass21.VirtualQuery(intptr_0, out gstruct, Marshal.SizeOf(gstruct));
                bool flag2 = (gstruct.int_3 & 2) != 0;
                if (flag2)
                {
                    int int_2 = 0;
                    GClass21.VirtualProtect(intptr_0, int_1 + 8, 4, out int_2);
                    Marshal.WriteIntPtr(intptr_0, int_1, intptr_1);
                    GClass21.VirtualProtect(intptr_0, int_1 + 8, int_2, out int_2);
                }
                else
                {
                    Marshal.WriteIntPtr(intptr_0, int_1, intptr_1);
                }
            }
            else
            {
                GClass21.GStruct5 gstruct2 = default(GClass21.GStruct5);
                GClass21.VirtualQuery_1(intptr_0, out gstruct2, Marshal.SizeOf(gstruct2));
                bool flag3 = (gstruct2.int_3 & 2) != 0;
                if (flag3)
                {
                    int int_3 = 0;
                    GClass21.VirtualProtect(intptr_0, int_1 + 8, 4, out int_3);
                    Marshal.WriteIntPtr(intptr_0, int_1, intptr_1);
                    GClass21.VirtualProtect(intptr_0, int_1 + 8, int_3, out int_3);
                }
                else
                {
                    Marshal.WriteIntPtr(intptr_0, int_1, intptr_1);
                }
            }
        }

        // Token: 0x06001E5C RID: 7772 RVA: 0x00222328 File Offset: 0x00220528
        public static IntPtr smethod_1(IntPtr intptr_0, uint uint_0)
        {
            return new IntPtr(intptr_0.ToInt64() + (long)((ulong)uint_0));
        }

        // Token: 0x06001E5D RID: 7773 RVA: 0x0022234C File Offset: 0x0022054C
        public static IntPtr smethod_2()
        {
            Assembly executingAssembly = Assembly.GetExecutingAssembly();
            Module m = executingAssembly.GetModules()[0];
            return Marshal.GetHINSTANCE(m);
        }

        // Token: 0x06001E5E RID: 7774 RVA: 0x00222374 File Offset: 0x00220574
        public static bool smethod_3(IntPtr intptr_0)
        {
            IntPtr intptr_ = GClass20.smethod_5(intptr_0);
            IntPtr ptr = GClass21.smethod_1(intptr_, 112U);
            int num = Marshal.ReadInt32(ptr);
            bool flag = num == 0;
            bool result;
            if (flag)
            {
                result = false;
            }
            else
            {
                try
                {
                    int num2 = Marshal.ReadInt32(intptr_0, num);
                    bool flag2 = num2 == 72;
                    if (flag2)
                    {
                        return false;
                    }
                }
                catch (Exception)
                {
                }
                result = true;
            }
            return result;
        }

        // Token: 0x06001E5F RID: 7775 RVA: 0x002223E8 File Offset: 0x002205E8
        private static uint smethod_4(IntPtr intptr_0, uint uint_0)
        {
            uint result = 0U;
            IntPtr ptr = GClass20.smethod_3(intptr_0);
            int num = (int)Marshal.ReadInt16(ptr, 6);
            IntPtr intPtr = GClass20.smethod_6(intptr_0);
            for (int i = 0; i < num; i++)
            {
                uint num2 = (uint)Marshal.ReadInt32(intPtr, 8);
                uint num3 = (uint)Marshal.ReadInt32(intPtr, 12);
                Marshal.ReadInt32(intPtr, 16);
                uint num4 = (uint)Marshal.ReadInt32(intPtr, 20);
                bool flag = uint_0 >= num3 && uint_0 < num3 + num2;
                if (flag)
                {
                    return num4 + (uint_0 - num3);
                }
                intPtr = GClass21.smethod_1(intPtr, 40U);
            }
            return result;
        }

        // Token: 0x06001E60 RID: 7776 RVA: 0x00222480 File Offset: 0x00220680
        public static IntPtr smethod_5(IntPtr intptr_0, uint uint_0)
        {
            uint uint_ = uint_0;
            bool flag = GClass21.smethod_3(intptr_0);
            if (flag)
            {
                uint_ = GClass21.smethod_4(intptr_0, uint_0);
            }
            return GClass21.smethod_1(intptr_0, uint_);
        }

        // Token: 0x06001E61 RID: 7777 RVA: 0x002224B0 File Offset: 0x002206B0
        public static object smethod_6(byte[] byte_0, Type type_0)
        {
            int num = Marshal.SizeOf(type_0);
            bool flag = num > byte_0.Length;
            object result;
            if (flag)
            {
                result = null;
            }
            else
            {
                IntPtr intPtr = Marshal.AllocHGlobal(num);
                Marshal.Copy(byte_0, 0, intPtr, num);
                object obj = Marshal.PtrToStructure(intPtr, type_0);
                Marshal.FreeHGlobal(intPtr);
                result = obj;
            }
            return result;
        }

        // Token: 0x06001E62 RID: 7778 RVA: 0x00222504 File Offset: 0x00220704
        public static byte[] smethod_7(object[] object_0)
        {
            GClass21.GStruct6[] array = new GClass21.GStruct6[object_0.Length];
            int num = 0;
            foreach (object obj in object_0)
            {
                bool flag = obj is bool;
                if (flag)
                {
                    array[num].uint_0 = 1U;
                    array[num].ulong_0 = (((bool)obj) ? 1UL : 0UL);
                }
                else
                {
                    bool flag2 = obj is char;
                    if (flag2)
                    {
                        array[num].uint_0 = 2U;
                        array[num].ulong_0 = (ulong)((char)obj);
                    }
                    else
                    {
                        bool flag3 = obj is byte;
                        if (flag3)
                        {
                            array[num].uint_0 = 4U;
                            array[num].ulong_0 = (ulong)((byte)obj);
                        }
                        else
                        {
                            bool flag4 = obj is sbyte;
                            if (flag4)
                            {
                                array[num].uint_0 = 3U;
                                array[num].ulong_0 = (ulong)((long)((sbyte)obj));
                            }
                            else
                            {
                                bool flag5 = obj is short;
                                if (flag5)
                                {
                                    array[num].uint_0 = 5U;
                                    array[num].ulong_0 = (ulong)((long)((short)obj));
                                }
                                else
                                {
                                    bool flag6 = obj is ushort;
                                    if (flag6)
                                    {
                                        array[num].uint_0 = 6U;
                                        array[num].ulong_0 = (ulong)((ushort)obj);
                                    }
                                    else
                                    {
                                        bool flag7 = obj is int;
                                        if (flag7)
                                        {
                                            array[num].uint_0 = 7U;
                                            array[num].ulong_0 = (ulong)((long)((int)obj));
                                        }
                                        else
                                        {
                                            bool flag8 = obj is uint;
                                            if (flag8)
                                            {
                                                array[num].uint_0 = 8U;
                                                array[num].ulong_0 = (ulong)((uint)obj);
                                            }
                                            else
                                            {
                                                bool flag9 = obj is long;
                                                if (flag9)
                                                {
                                                    array[num].uint_0 = 17U;
                                                    array[num].ulong_0 = (ulong)((long)obj);
                                                }
                                                else
                                                {
                                                    bool flag10 = !(obj is ulong);
                                                    if (flag10)
                                                    {
                                                        throw new Exception("unexpected runtime type");
                                                    }
                                                    array[num].uint_0 = 18U;
                                                    array[num].ulong_0 = (ulong)obj;
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                num++;
            }
            return GClass21.smethod_10(array);
        }

        // Token: 0x06001E63 RID: 7779 RVA: 0x0000992B File Offset: 0x00007B2B
        public static void smethod_8(byte[] byte_0, int int_1, uint uint_0)
        {
            byte_0[int_1] = (byte)(uint_0 & 255U);
            byte_0[int_1 + 1] = (byte)(uint_0 >> 8 & 255U);
            byte_0[int_1 + 2] = (byte)(uint_0 >> 16 & 255U);
            byte_0[int_1 + 3] = (byte)(uint_0 >> 24 & 255U);
        }

        // Token: 0x06001E64 RID: 7780 RVA: 0x00009968 File Offset: 0x00007B68
        public static void smethod_9(byte[] byte_0, int int_1, ulong ulong_0)
        {
            GClass21.smethod_8(byte_0, int_1, (uint)(ulong_0 & unchecked((ulong)-1)));
            GClass21.smethod_8(byte_0, int_1 + 4, (uint)(ulong_0 >> 32 & unchecked((ulong)-1)));
        }


        // Token: 0x06001E65 RID: 7781 RVA: 0x00222788 File Offset: 0x00220988
        public static byte[] smethod_10(GClass21.GStruct6[] gstruct6_0)
        {
            byte[] array = new byte[gstruct6_0.Length * GClass21.int_0];
            int num = 0;
            foreach (GClass21.GStruct6 gstruct in gstruct6_0)
            {
                GClass21.smethod_8(array, num * GClass21.int_0, gstruct.uint_0);
                GClass21.smethod_8(array, num * GClass21.int_0 + 4, gstruct.uint_1);
                GClass21.smethod_9(array, num * GClass21.int_0 + 8, gstruct.ulong_0);
                num++;
            }
            return array;
        }

        // Token: 0x06001E66 RID: 7782 RVA: 0x00222814 File Offset: 0x00220A14
        public static uint smethod_11(byte[] byte_0, int int_1)
        {
            uint num = (uint)(0 | byte_0[int_1]);
            num |= (uint)((uint)byte_0[int_1 + 1] << 8);
            num |= (uint)((uint)byte_0[int_1 + 2] << 16);
            return num | (uint)((uint)byte_0[int_1 + 3] << 24);
        }

        // Token: 0x06001E67 RID: 7783 RVA: 0x0022284C File Offset: 0x00220A4C
        public static ulong smethod_12(byte[] byte_0, int int_1)
        {
            ulong num = 0UL | (ulong)GClass21.smethod_11(byte_0, int_1);
            return num | (ulong)GClass21.smethod_11(byte_0, int_1 + 4) << 32;
        }

        // Token: 0x06001E68 RID: 7784 RVA: 0x0022287C File Offset: 0x00220A7C
        private static GClass21.GStruct6[] smethod_13(byte[] byte_0)
        {
            GClass21.GStruct6[] array = new GClass21.GStruct6[byte_0.Length / GClass21.int_0];
            for (int i = 0; i < array.Length; i++)
            {
                array[i].uint_0 = GClass21.smethod_11(byte_0, i * GClass21.int_0);
                array[i].uint_1 = GClass21.smethod_11(byte_0, i * GClass21.int_0 + 4);
                array[i].ulong_0 = GClass21.smethod_12(byte_0, i * GClass21.int_0 + 8);
            }
            return array;
        }

        // Token: 0x06001E69 RID: 7785 RVA: 0x00222904 File Offset: 0x00220B04
        public static object[] smethod_14(byte[] byte_0)
        {
            GClass21.GStruct6[] array = GClass21.smethod_13(byte_0);
            object[] array2 = new object[array.Length];
            int i = 0;
            while (i < array.Length)
            {
                switch (array[i].uint_0)
                {
                    case 1U:
                        array2[i] = ((array[i].ulong_0 & unchecked((ulong)-1)) > 0UL);
                        break;
                    case 2U:
                        array2[i] = (char)array[i].ulong_0;
                        break;
                    case 3U:
                        array2[i] = (sbyte)array[i].ulong_0;
                        break;
                    case 4U:
                        array2[i] = (byte)array[i].ulong_0;
                        break;
                    case 5U:
                        array2[i] = (short)array[i].ulong_0;
                        break;
                    case 6U:
                        array2[i] = (ushort)array[i].ulong_0;
                        break;
                    case 7U:
                        array2[i] = (int)array[i].ulong_0;
                        break;
                    case 8U:
                        array2[i] = (uint)array[i].ulong_0;
                        break;
                    case 9U:
                    case 10U:
                    case 11U:
                    case 12U:
                    case 13U:
                    case 14U:
                    case 15U:
                    case 16U:
                        goto IL_17F;
                    case 17U:
                        array2[i] = (long)array[i].ulong_0;
                        break;
                    case 18U:
                        array2[i] = array[i].ulong_0;
                        break;
                    default:
                        goto IL_17F;
                }
                i++;
                continue;
                IL_17F:
                throw new Exception("unexpected returned type");
            }
            return array2;
        }

        // Token: 0x06001E6A RID: 7786 RVA: 0x00222AB4 File Offset: 0x00220CB4
        public static void smethod_15()
        {
            try
            {
                Assembly executingAssembly = Assembly.GetExecutingAssembly();
                Module module = executingAssembly.GetModules()[0];
                Marshal.GetHINSTANCE(module);
                string fullyQualifiedName = module.FullyQualifiedName;
                int num = (int)new FileInfo(fullyQualifiedName).Length;
                byte[] buffer = new byte[num];
                new FileStream(fullyQualifiedName, FileMode.Open, FileAccess.Read).Read(buffer, 0, num);
                GClass21.image_bytes = buffer;
            }
            catch (Exception ex)
            {
                throw new Exception("sense exception: fail to open maps file, with exception message: " + ex.Message);
            }
        }

        // Token: 0x06001E6B RID: 7787 RVA: 0x00222B3C File Offset: 0x00220D3C
        private static uint smethod_16(byte[] byte_0, uint uint_0)
        {
            uint result = 0U;
            int num = GClass20.smethod_22(byte_0);
            int num2 = (int)BitConverter.ToInt16(byte_0, num + 4 + 2);
            int num3 = GClass20.smethod_24(byte_0);
            for (int i = 0; i < num2; i++)
            {
                uint num4 = BitConverter.ToUInt32(byte_0, num3 + 8);
                uint num5 = BitConverter.ToUInt32(byte_0, num3 + 8 + 4);
                BitConverter.ToUInt32(byte_0, num3 + 8 + 4 + 4);
                uint num6 = BitConverter.ToUInt32(byte_0, num3 + 8 + 4 + 4 + 4);
                bool flag = uint_0 >= num5 && uint_0 < num5 + num4;
                if (flag)
                {
                    return num6 + (uint_0 - num5);
                }
                num3 += 40;
            }
            return result;
        }

        // Token: 0x06001E6C RID: 7788 RVA: 0x00222BE8 File Offset: 0x00220DE8
        public static byte[] smethod_17(uint uint_0, int int_1)
        {
            byte[] array = new byte[int_1];
            bool flag = GClass21.bool_0;
            if (flag)
            {
                uint sourceIndex = GClass21.smethod_16(GClass21.image_bytes, uint_0);
                Array.Copy(GClass21.image_bytes, (int)sourceIndex, array, 0, int_1);
            }
            else
            {
                IntPtr source = GClass21.smethod_5(GClass19.imagebase, uint_0);
                Marshal.Copy(source, array, 0, int_1);
            }
            return array;
        }

        // Token: 0x040015BD RID: 5565
        public const int PAGE_READWRITE = 4;

        // Token: 0x040015BE RID: 5566
        public const int PAGE_READONLY = 2;

        // Token: 0x040015BF RID: 5567
        private static int int_0 = 16;

        // Token: 0x040015C0 RID: 5568
        public static bool bool_0 = false;

        // Token: 0x040015C1 RID: 5569
        public static byte[] image_bytes;

        // Token: 0x02000181 RID: 385
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct GStruct4
        {
            // Token: 0x040015C2 RID: 5570
            public IntPtr BaseAddress;

            // Token: 0x040015C3 RID: 5571
            public IntPtr AllocationBase;

            // Token: 0x040015C4 RID: 5572
            public int int_0;

            // Token: 0x040015C5 RID: 5573
            public int int_1;

            // Token: 0x040015C6 RID: 5574
            public int int_2;

            // Token: 0x040015C7 RID: 5575
            public int int_3;

            // Token: 0x040015C8 RID: 5576
            public int int_4;
        }

        // Token: 0x02000182 RID: 386
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct GStruct5
        {
            // Token: 0x040015C9 RID: 5577
            public IntPtr BaseAddress;

            // Token: 0x040015CA RID: 5578
            public IntPtr AllocationBase;

            // Token: 0x040015CB RID: 5579
            public int int_0;

            // Token: 0x040015CC RID: 5580
            public int int_1;

            // Token: 0x040015CD RID: 5581
            public ulong ulong_0;

            // Token: 0x040015CE RID: 5582
            public int int_2;

            // Token: 0x040015CF RID: 5583
            public int int_3;

            // Token: 0x040015D0 RID: 5584
            public int int_4;

            // Token: 0x040015D1 RID: 5585
            public int int_5;
        }

        // Token: 0x02000183 RID: 387
        public enum GEnum0
        {
            // Token: 0x040015D3 RID: 5587
            STKTYPE_I32,
            // Token: 0x040015D4 RID: 5588
            STKTYPE_I32_B1,
            // Token: 0x040015D5 RID: 5589
            STKTYPE_I32_C2,
            // Token: 0x040015D6 RID: 5590
            STKTYPE_I32_I1,
            // Token: 0x040015D7 RID: 5591
            STKTYPE_I32_U1,
            // Token: 0x040015D8 RID: 5592
            STKTYPE_I32_I2,
            // Token: 0x040015D9 RID: 5593
            STKTYPE_I32_U2,
            // Token: 0x040015DA RID: 5594
            STKTYPE_I32_I4,
            // Token: 0x040015DB RID: 5595
            STKTYPE_I32_U4,
            // Token: 0x040015DC RID: 5596
            STKTYPE_I64 = 16,
            // Token: 0x040015DD RID: 5597
            STKTYPE_I64_I8,
            // Token: 0x040015DE RID: 5598
            STKTYPE_I64_U8,
            // Token: 0x040015DF RID: 5599
            STKTYPE_F80 = 33
        }

        // Token: 0x02000184 RID: 388
        public struct GStruct6
        {
            // Token: 0x040015E0 RID: 5600
            public uint uint_0;

            // Token: 0x040015E1 RID: 5601
            public uint uint_1;

            // Token: 0x040015E2 RID: 5602
            public ulong ulong_0;
        }
    }
}
