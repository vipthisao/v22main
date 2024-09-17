using System;
using System.Runtime.InteropServices;

namespace loader
{
	// Token: 0x0200017E RID: 382
	public class GClass20
	{
		// Token: 0x06001E33 RID: 7731
		[DllImport("kernel32.dll")]
		private static extern bool VirtualProtect(IntPtr intptr_0, uint uint_0, uint uint_1, out uint uint_2);

		// Token: 0x06001E34 RID: 7732
		[DllImport("kernel32.dll")]
		private static extern IntPtr VirtualAlloc(IntPtr intptr_0, uint uint_0, uint uint_1, uint uint_2);

		// Token: 0x06001E35 RID: 7733
		[DllImport("kernel32.dll")]
		private static extern bool VirtualFree(IntPtr intptr_0, uint uint_0, uint uint_1);

		// Token: 0x06001E36 RID: 7734
		[DllImport("kernel32.dll")]
		private static extern IntPtr GetModuleHandle(string string_0);

		// Token: 0x06001E37 RID: 7735
		[DllImport("kernel32.dll")]
		private static extern IntPtr LoadLibrary(string string_0);

		// Token: 0x06001E38 RID: 7736
		[DllImport("kernel32.dll")]
		private static extern IntPtr GetProcAddress(IntPtr intptr_0, IntPtr intptr_1);

		// Token: 0x06001E39 RID: 7737
		[DllImport("kernel32.dll")]
		private static extern IntPtr RtlMoveMemory(IntPtr intptr_0, IntPtr intptr_1, uint uint_0);

		// Token: 0x06001E3A RID: 7738 RVA: 0x00221B28 File Offset: 0x0021FD28
		public static IntPtr smethod_0(IntPtr intptr_0, int int_0)
		{
			return new IntPtr(intptr_0.ToInt64() + (long)int_0);
		}

		// Token: 0x06001E3B RID: 7739 RVA: 0x00221B4C File Offset: 0x0021FD4C
		private static void smethod_1(byte[] byte_0, IntPtr intptr_0, IntPtr intptr_1, int int_0)
		{
			Class8.Struct8 @struct = default(Class8.Struct8);
			Class8.smethod_0(ref @struct, byte_0, 16);
			byte[] array = new byte[int_0];
			Marshal.Copy(intptr_1, array, 0, int_0);
			Class8.smethod_1(ref @struct, array, ref array, int_0);
			Marshal.Copy(array, 0, intptr_0, int_0);
		}

		// Token: 0x06001E3C RID: 7740 RVA: 0x000099BA File Offset: 0x00007BBA
		private static void smethod_2(IntPtr intptr_0)
		{
			GClass20.VirtualFree(intptr_0, 0U, 32768U);
		}

		// Token: 0x06001E3D RID: 7741 RVA: 0x00221B94 File Offset: 0x0021FD94
		public static IntPtr smethod_3(IntPtr intptr_0)
		{
			int num = Marshal.ReadInt32(intptr_0, 60);
			return GClass21.smethod_1(intptr_0, (uint)num);
		}

		// Token: 0x06001E3E RID: 7742 RVA: 0x00221BB8 File Offset: 0x0021FDB8
		public static IntPtr smethod_4(IntPtr intptr_0)
		{
			int num = Marshal.ReadInt32(intptr_0, 60);
			int num2 = num + 20 + 4;
			return GClass20.smethod_0(intptr_0, num2);
		}

		// Token: 0x06001E3F RID: 7743 RVA: 0x00221BE4 File Offset: 0x0021FDE4
		public static IntPtr smethod_5(IntPtr intptr_0)
		{
			IntPtr intPtr = GClass20.smethod_4(intptr_0);
			short num = Marshal.ReadInt16(intPtr);
			int num2 = 96;
			bool flag = num != 267;
			if (flag)
			{
				num2 = 112;
			}
			return GClass20.smethod_0(intPtr, num2);
		}

		// Token: 0x06001E40 RID: 7744 RVA: 0x00221C24 File Offset: 0x0021FE24
		public static IntPtr smethod_6(IntPtr intptr_0)
		{
			IntPtr intPtr = GClass20.smethod_4(intptr_0);
			short num = Marshal.ReadInt16(intPtr);
			int num2 = 96;
			bool flag = num != 267;
			if (flag)
			{
				num2 = 112;
			}
			return GClass20.smethod_0(intPtr, num2 + 128);
		}

		// Token: 0x06001E41 RID: 7745 RVA: 0x00221C6C File Offset: 0x0021FE6C
		private static bool smethod_7(IntPtr intptr_0)
		{
			IntPtr intPtr = GClass20.smethod_4(intptr_0);
			short num = Marshal.ReadInt16(intPtr);
			return num != 267;
		}

		// Token: 0x06001E42 RID: 7746 RVA: 0x00221C98 File Offset: 0x0021FE98
		private static uint smethod_8(IntPtr intptr_0)
		{
			IntPtr intPtr = GClass20.smethod_4(intptr_0);
			return (uint)Marshal.ReadInt32(intPtr, 56);
		}

		// Token: 0x06001E43 RID: 7747 RVA: 0x00221CBC File Offset: 0x0021FEBC
		private static uint smethod_9(IntPtr intptr_0)
		{
			IntPtr intPtr = GClass20.smethod_4(intptr_0);
			return (uint)Marshal.ReadInt32(intPtr, 60);
		}

		// Token: 0x06001E44 RID: 7748 RVA: 0x00221CE0 File Offset: 0x0021FEE0
		public static IntPtr smethod_10(IntPtr intptr_0)
		{
			IntPtr intPtr = GClass20.smethod_4(intptr_0);
			int num = Marshal.ReadInt32(intPtr, 16);
			bool flag = num == 0;
			IntPtr intPtr2;
			if (flag)
			{
				intPtr2 = IntPtr.Zero;
			}
			else
			{
				intPtr2 = GClass20.smethod_0(intptr_0, num);
			}
			return intPtr2;
		}

		// Token: 0x06001E45 RID: 7749 RVA: 0x00221D24 File Offset: 0x0021FF24
		private static void smethod_11(IntPtr intptr_0, IntPtr intptr_1)
		{
			Marshal.WriteInt32(intptr_0, 0, 23117);
			Marshal.WriteInt32(intptr_0, 60, 64);
			Marshal.WriteInt32(intptr_0, 64, 17744);
			ushort num = (ushort)Marshal.ReadInt16(intptr_1, 4);
			Marshal.WriteInt16(intptr_0, 68, (short)num);
			ushort num2 = (ushort)Marshal.ReadInt16(intptr_1, 8);
			Marshal.WriteInt16(intptr_0, 84, (short)num2);
			num2 = (ushort)Marshal.ReadInt16(intptr_1, 10);
			Marshal.WriteInt16(intptr_0, 86, (short)num2);
			IntPtr intPtr = IntPtr.Zero;
			bool flag = num == 332;
			if (flag)
			{
				num2 = (ushort)Marshal.ReadInt16(intptr_1, 12);
				Marshal.WriteInt16(intptr_0, 88, (short)num2);
				uint num3 = (uint)Marshal.ReadInt32(intptr_1, 18);
				Marshal.WriteInt32(intptr_0, 116, (int)num3);
				num2 = (ushort)Marshal.ReadInt16(intptr_1, 42);
				Marshal.WriteInt16(intptr_0, 156, (short)num2);
				num2 = (ushort)Marshal.ReadInt16(intptr_1, 44);
				Marshal.WriteInt16(intptr_0, 158, (short)num2);
				Marshal.WriteInt32(intptr_0, 180, 16);
				intPtr = GClass20.smethod_0(intptr_0, 184);
			}
			else
			{
				num2 = (ushort)Marshal.ReadInt16(intptr_1, 12);
				Marshal.WriteInt16(intptr_0, 88, (short)num2);
				long num4 = Marshal.ReadInt64(intptr_1, 18);
				Marshal.WriteInt64(intptr_0, 112, num4);
				num2 = (ushort)Marshal.ReadInt16(intptr_1, 42);
				Marshal.WriteInt16(intptr_0, 156, (short)num2);
				num2 = (ushort)Marshal.ReadInt16(intptr_1, 44);
				Marshal.WriteInt16(intptr_0, 158, (short)num2);
				Marshal.WriteInt32(intptr_0, 196, 16);
				intPtr = GClass20.smethod_0(intptr_0, 200);
			}
			uint num5 = (uint)Marshal.ReadInt32(intptr_1, 14);
			Marshal.WriteInt32(intptr_0, 104, (int)num5);
			for (int i = 0; i <= 2; i++)
			{
				uint num6 = (uint)Marshal.ReadInt32(intptr_1, 46 + i * 8);
				Marshal.WriteInt32(intPtr, i * 8, (int)num6);
				num6 = (uint)Marshal.ReadInt32(intptr_1, 46 + i * 8 + 4);
				Marshal.WriteInt32(intPtr, i * 8 + 4, (int)num6);
			}
		}

		// Token: 0x06001E46 RID: 7750 RVA: 0x00221F04 File Offset: 0x00220104
		private static void smethod_12(IntPtr intptr_0, IntPtr intptr_1)
		{
			ushort num = (ushort)Marshal.ReadInt16(intptr_1, 6);
			for (ushort num2 = 0; num2 < num; num2 += 1)
			{
				uint num3 = (uint)Marshal.ReadInt32(intptr_1, (int)(94 + 36 * num2));
				uint num4 = (uint)Marshal.ReadInt32(intptr_1, (int)(94 + 36 * num2 + 12));
				uint num5 = (uint)Marshal.ReadInt32(intptr_1, (int)(94 + 36 * num2 + 8));
				bool flag = num5 > 0U;
				if (flag)
				{
					IntPtr intPtr = GClass20.smethod_0(intptr_1, (int)(94 + 36 * num2 + 20));
					byte[] array = new byte[16];
					Marshal.Copy(intPtr, array, 0, 16);
					GClass20.smethod_1(array, GClass20.smethod_0(intptr_0, (int)num3), GClass20.smethod_0(intptr_1, (int)num4), (int)num5);
				}
			}
			IntPtr intPtr2 = GClass20.smethod_3(intptr_0);
			Marshal.WriteInt16(intPtr2, 6, 1);
			IntPtr intPtr3 = GClass20.smethod_6(intptr_0);
			int num6 = Marshal.ReadInt32(intptr_1, 34);
			Marshal.WriteInt32(intPtr3, 8, num6);
			Marshal.WriteInt32(intPtr3, 12, 0);
			Marshal.WriteInt32(intPtr3, 36, 1610612800);
		}

		// Token: 0x06001E47 RID: 7751 RVA: 0x00222000 File Offset: 0x00220200
		public static IntPtr smethod_13(IntPtr intptr_0, IntPtr intptr_1)
		{
			IntPtr intPtr = IntPtr.Zero;
			uint num = (uint)Marshal.ReadInt32(intptr_0, 0);
			bool flag = num > 8U;
			if (flag)
			{
				num = (uint)Marshal.ReadInt32(intptr_0, 34);
				bool flag2 = num == 0U;
				if (flag2)
				{
					return IntPtr.Zero;
				}
				intPtr = GClass20.VirtualAlloc(IntPtr.Zero, num, 4096U, 64U);
				bool flag3 = intPtr == IntPtr.Zero;
				if (flag3)
				{
					return IntPtr.Zero;
				}
				GClass20.smethod_11(intPtr, intptr_0);
				GClass20.smethod_12(intPtr, intptr_0);
			}
			else
			{
				num = GClass20.smethod_8(intptr_1);
				bool flag4 = num == 0U;
				if (flag4)
				{
					return IntPtr.Zero;
				}
				uint num2 = 32768U;
				intPtr = GClass20.VirtualAlloc(IntPtr.Zero, num, 4096U, 64U);
				bool flag5 = intPtr == IntPtr.Zero;
				if (flag5)
				{
					return IntPtr.Zero;
				}
				num = GClass20.smethod_9(intptr_1);
				bool flag6 = num == 0U;
				if (flag6)
				{
					GClass20.VirtualFree(intPtr, 0U, num2);
					return IntPtr.Zero;
				}
				GClass20.RtlMoveMemory(intPtr, intptr_1, num);
				IntPtr intPtr2 = GClass20.smethod_3(intptr_1);
				int num3 = (int)Marshal.ReadInt16(intPtr2, 6);
				IntPtr intPtr3 = GClass20.smethod_6(intPtr);
				for (int i = 0; i < num3; i++)
				{
					uint num4 = (uint)Marshal.ReadInt32(intPtr3, 8);
					uint num5 = (uint)Marshal.ReadInt32(intPtr3, 12);
					uint num6 = (uint)Marshal.ReadInt32(intPtr3, 16);
					uint num7 = (uint)Marshal.ReadInt32(intPtr3, 20);
					bool flag7 = num6 != 0U && num4 > 0U;
					if (flag7)
					{
						IntPtr intPtr4 = GClass20.smethod_0(intptr_1, (int)num7);
						IntPtr intPtr5 = GClass20.smethod_0(intPtr, (int)num5);
						GClass20.RtlMoveMemory(intPtr5, intPtr4, num6);
					}
					intPtr3 = GClass20.smethod_0(intPtr3, 40);
				}
			}
			return intPtr;
		}

		// Token: 0x06001E48 RID: 7752 RVA: 0x002221B8 File Offset: 0x002203B8
		private static int smethod_14(IntPtr intptr_0, IntPtr intptr_1)
		{
			int num = 0;
			long num2 = 0L;
			bool flag = GClass20.smethod_7(intptr_1);
			uint num3 = (uint)Marshal.ReadInt32(intptr_0, 0);
			bool flag2 = num3 > 8U;
			int num4;
			if (flag2)
			{
				IntPtr intPtr = GClass20.smethod_0(intptr_0, 86);
				num4 = Marshal.ReadInt32(intPtr);
				bool flag3 = flag;
				if (flag3)
				{
					long num5 = Marshal.ReadInt64(intptr_0, 18);
					num2 = (long)intptr_1 - num5;
				}
				else
				{
					uint num6 = (uint)Marshal.ReadInt32(intptr_0, 18);
					num = (int)intptr_1 - (int)num6;
				}
			}
			else
			{
				IntPtr intPtr2 = GClass20.smethod_5(intptr_1);
				IntPtr intPtr3 = GClass20.smethod_0(intPtr2, 40);
				num4 = Marshal.ReadInt32(intPtr3);
				IntPtr intPtr4 = GClass20.smethod_4(intptr_1);
				bool flag4 = flag;
				if (flag4)
				{
					long num7 = Marshal.ReadInt64(intPtr4, 24);
					num2 = (long)intptr_1 - num7;
				}
				else
				{
					int num8 = Marshal.ReadInt32(intPtr4, 28);
					num = (int)intptr_1 - num8;
				}
			}
			for (int i = Marshal.ReadInt32(intptr_1, num4 + 4); i != 0; i = Marshal.ReadInt32(intptr_1, num4 + 4))
			{
				int num9 = Marshal.ReadInt32(intptr_1, num4);
				int num10 = num4 + 8;
				num3 = (uint)((i - 8) / 2);
				int num11 = 0;
				while ((long)num11 < (long)((ulong)num3))
				{
					short num12 = Marshal.ReadInt16(intptr_1, num10 + num11 * 2);
					bool flag5 = flag;
					if (flag5)
					{
						bool flag6 = ((int)num12 & 61440) == 40960;
						if (flag6)
						{
							long num13 = Marshal.ReadInt64(intptr_1, num9 + (int)(num12 & 4095));
							long num14 = num13 + num2;
							Marshal.WriteInt64(intptr_1, num9 + (int)(num12 & 4095), num14);
						}
					}
					else
					{
						bool flag7 = ((int)num12 & 61440) == 12288;
						if (flag7)
						{
							int num15 = Marshal.ReadInt32(intptr_1, num9 + (int)(num12 & 4095));
							num15 += num;
							Marshal.WriteInt32(intptr_1, num9 + (int)(num12 & 4095), num15);
						}
					}
					num11++;
				}
				num4 += i;
			}
			return 0;
		}

		// Token: 0x06001E49 RID: 7753 RVA: 0x002223A4 File Offset: 0x002205A4
		private static int smethod_15(IntPtr intptr_0, IntPtr intptr_1)
		{
			uint num = (uint)Marshal.ReadInt32(intptr_0, 0);
			bool flag = num > 8U;
			int num2;
			if (flag)
			{
				IntPtr intPtr = GClass20.smethod_0(intptr_0, 54);
				num2 = Marshal.ReadInt32(intPtr);
			}
			else
			{
				IntPtr intPtr2 = GClass20.smethod_5(intptr_1);
				IntPtr intPtr3 = GClass20.smethod_0(intPtr2, 8);
				num2 = Marshal.ReadInt32(intPtr3);
			}
			int i = Marshal.ReadInt32(intptr_1, num2);
			int num3 = Marshal.ReadInt32(intptr_1, num2 + 16);
			int num4 = Marshal.ReadInt32(intptr_1, num2 + 12);
			while (i != 0)
			{
				string text = Marshal.PtrToStringAnsi(GClass20.smethod_0(intptr_1, num4));
				IntPtr intPtr4 = GClass20.GetModuleHandle(text);
				bool flag2 = IntPtr.Zero == intPtr4;
				if (flag2)
				{
					intPtr4 = GClass20.LoadLibrary(text);
					bool flag3 = IntPtr.Zero == intPtr4;
					if (flag3)
					{
						return -1;
					}
				}
				int j = Marshal.ReadInt32(intptr_1, i);
				Marshal.ReadInt32(intptr_1, num3);
				while (j != 0)
				{
					IntPtr intPtr5 = IntPtr.Zero;
					int num5 = j;
					bool flag4 = num5 > int.MinValue;
					if (flag4)
					{
						int num6 = num5 & 65535;
						intPtr5 = GClass20.GetProcAddress(intPtr4, new IntPtr(num6));
					}
					else
					{
						Marshal.PtrToStringAnsi(GClass20.smethod_0(intptr_1, num5 + 2));
						intPtr5 = GClass20.GetProcAddress(intPtr4, GClass20.smethod_0(intptr_1, num5 + 2));
					}
					bool flag5 = IntPtr.Zero == intPtr5;
					if (flag5)
					{
						return -1;
					}
					Marshal.WriteInt32(intptr_1, num3, (int)intPtr5);
					i += 4;
					num3 += 4;
					j = Marshal.ReadInt32(intptr_1, i);
					Marshal.ReadInt32(intptr_1, num3);
				}
				num2 += 20;
				i = Marshal.ReadInt32(intptr_1, num2);
				num3 = Marshal.ReadInt32(intptr_1, num2 + 16);
				num4 = Marshal.ReadInt32(intptr_1, num2 + 12);
			}
			return 0;
		}

		// Token: 0x06001E4A RID: 7754 RVA: 0x00222568 File Offset: 0x00220768
		private static int smethod_16(IntPtr intptr_0, IntPtr intptr_1)
		{
			uint num = (uint)Marshal.ReadInt32(intptr_0, 0);
			bool flag = num > 8U;
			int num2;
			if (flag)
			{
				IntPtr intPtr = GClass20.smethod_0(intptr_0, 54);
				num2 = Marshal.ReadInt32(intPtr);
			}
			else
			{
				IntPtr intPtr2 = GClass20.smethod_5(intptr_1);
				IntPtr intPtr3 = GClass20.smethod_0(intPtr2, 8);
				num2 = Marshal.ReadInt32(intPtr3);
			}
			int i = Marshal.ReadInt32(intptr_1, num2);
			int num3 = Marshal.ReadInt32(intptr_1, num2 + 16);
			int num4 = Marshal.ReadInt32(intptr_1, num2 + 12);
			while (i != 0)
			{
				string text = Marshal.PtrToStringAnsi(GClass20.smethod_0(intptr_1, num4));
				IntPtr intPtr4 = GClass20.GetModuleHandle(text);
				bool flag2 = IntPtr.Zero == intPtr4;
				if (flag2)
				{
					intPtr4 = GClass20.LoadLibrary(text);
					bool flag3 = IntPtr.Zero == intPtr4;
					if (flag3)
					{
						return -1;
					}
				}
				long num5 = Marshal.ReadInt64(intptr_1, i);
				Marshal.ReadInt64(intptr_1, num3);
				while (num5 != 0L)
				{
					IntPtr intPtr5 = IntPtr.Zero;
					long num6 = num5;
					bool flag4 = num6 > long.MinValue;
					if (flag4)
					{
						ulong num7 = (ulong)(num6 & 65535L);
						intPtr5 = GClass20.GetProcAddress(intPtr4, new IntPtr((long)num7));
					}
					else
					{
						Marshal.PtrToStringAnsi(GClass20.smethod_0(intptr_1, (int)num6 + 2));
						intPtr5 = GClass20.GetProcAddress(intPtr4, GClass20.smethod_0(intptr_1, (int)num6 + 2));
					}
					bool flag5 = IntPtr.Zero == intPtr5;
					if (flag5)
					{
						return -1;
					}
					Marshal.WriteInt64(intptr_1, num3, (long)intPtr5);
					i += 8;
					num3 += 8;
					num5 = Marshal.ReadInt64(intptr_1, i);
					Marshal.ReadInt64(intptr_1, num3);
				}
				num2 += 20;
				i = Marshal.ReadInt32(intptr_1, num2);
				num3 = Marshal.ReadInt32(intptr_1, num2 + 16);
				num4 = Marshal.ReadInt32(intptr_1, num2 + 12);
			}
			return 0;
		}

		// Token: 0x06001E4B RID: 7755 RVA: 0x00222734 File Offset: 0x00220934
		private static uint smethod_17(uint uint_0)
		{
			uint num = 536870912U;
			uint num2 = 1073741824U;
			uint num3 = 2147483648U;
			uint num4 = 16U;
			uint num5 = 32U;
			uint num6 = 64U;
			uint num7 = 4U;
			uint num8 = 2U;
			uint num9 = 0U;
			bool flag = (uint_0 & 3758096384U) > 0U;
			uint num10;
			if (flag)
			{
				num10 = num9 | num6;
			}
			else
			{
				bool flag2 = (uint_0 & (num2 | num3)) > 0U;
				if (flag2)
				{
					num10 = num9 | num7;
				}
				else
				{
					bool flag3 = (uint_0 & (num | num2)) > 0U;
					if (flag3)
					{
						num10 = num9 | num5;
					}
					else
					{
						bool flag4 = (uint_0 & num) > 0U;
						if (flag4)
						{
							num10 = num9 | num4;
						}
						else
						{
							num10 = num9 | num8;
						}
					}
				}
			}
			return num10;
		}

		// Token: 0x06001E4C RID: 7756 RVA: 0x002227DC File Offset: 0x002209DC
		private static int smethod_18(IntPtr intptr_0, IntPtr intptr_1)
		{
			uint num = 2U;
			uint num2 = (uint)Marshal.ReadInt32(intptr_0, 0);
			bool flag = num2 > 8U;
			if (flag)
			{
				ushort num3 = (ushort)Marshal.ReadInt16(intptr_0, 6);
				IntPtr intPtr = GClass20.smethod_0(intptr_0, 94);
				for (ushort num4 = 0; num4 < num3; num4 += 1)
				{
					uint num5 = (uint)Marshal.ReadInt32(intPtr, (int)(36 * num4 + 4));
					uint num6 = (uint)Marshal.ReadInt32(intPtr, (int)(36 * num4));
					uint num7 = (uint)Marshal.ReadInt32(intPtr, (int)(36 * num4 + 16));
					uint num8 = GClass20.smethod_17(num7);
					uint num9 = 0U;
					GClass20.VirtualProtect(GClass20.smethod_0(intptr_1, (int)num6), num5, num8, out num9);
				}
				num2 = (uint)Marshal.ReadInt32(intPtr, 0);
				uint num10 = 0U;
				GClass20.VirtualProtect(intptr_1, num2, num, out num10);
			}
			else
			{
				IntPtr intPtr2 = GClass20.smethod_3(intptr_1);
				int num11 = (int)Marshal.ReadInt16(intPtr2, 6);
				IntPtr intPtr3 = GClass20.smethod_6(intptr_1);
				for (int i = 0; i < num11; i++)
				{
					uint num12 = (uint)Marshal.ReadInt32(intPtr3, 8);
					uint num13 = (uint)Marshal.ReadInt32(intPtr3, 12);
					Marshal.ReadInt32(intPtr3, 16);
					Marshal.ReadInt32(intPtr3, 20);
					uint num14 = (uint)Marshal.ReadInt32(intPtr3, 36);
					uint num15 = GClass20.smethod_17(num14);
					uint num16 = 0U;
					GClass20.VirtualProtect(GClass20.smethod_0(intptr_1, (int)num13), num12, num15, out num16);
					intPtr3 = GClass20.smethod_0(intPtr3, 40);
				}
			}
			return 0;
		}

		// Token: 0x06001E4D RID: 7757 RVA: 0x00222934 File Offset: 0x00220B34
		public static IntPtr smethod_19(GStruct1 gstruct1_0, IntPtr intptr_0)
		{
			IntPtr intPtr = IntPtr.Zero;
			IntPtr intPtr2 = IntPtr.Zero;
			int num = Marshal.ReadInt32(intptr_0, 0);
			byte[] array = new byte[16];
			Marshal.Copy(GClass20.smethod_0(intptr_0, 8), array, 0, 16);
			IntPtr intPtr3 = GClass20.smethod_0(intptr_0, 24);
			intPtr2 = Marshal.AllocHGlobal(num);
			GClass20.smethod_1(array, intPtr2, intPtr3, num);
			int num2 = Marshal.ReadInt32(intPtr2, 0);
			intPtr = GClass20.smethod_13(intPtr2, GClass20.smethod_0(intPtr2, num2));
			bool flag = intPtr == IntPtr.Zero;
			IntPtr intPtr4;
			if (flag)
			{
				intPtr4 = IntPtr.Zero;
			}
			else
			{
				bool flag2 = GClass20.smethod_14(intPtr2, intPtr) != 0;
				if (flag2)
				{
					GClass20.smethod_2(intPtr);
					intPtr4 = IntPtr.Zero;
				}
				else
				{
					bool flag3 = !GClass20.smethod_7(intPtr);
					if (flag3)
					{
						bool flag4 = GClass20.smethod_15(intPtr2, intPtr) != 0;
						if (flag4)
						{
							GClass20.smethod_2(intPtr);
							return IntPtr.Zero;
						}
					}
					else
					{
						bool flag5 = GClass20.smethod_16(intPtr2, intPtr) != 0;
						if (flag5)
						{
							GClass20.smethod_2(intPtr);
							return IntPtr.Zero;
						}
					}
					bool flag6 = GClass20.smethod_18(intPtr2, intPtr) != 0;
					if (flag6)
					{
						GClass20.smethod_2(intPtr);
						intPtr4 = IntPtr.Zero;
					}
					else
					{
						IntPtr intPtr5 = GClass20.smethod_10(intPtr);
						GClass20.Delegate0 @delegate = (GClass20.Delegate0)Marshal.GetDelegateForFunctionPointer(intPtr5, typeof(GClass20.Delegate0));
						bool flag7 = @delegate(intPtr, 1U, IntPtr.Zero) == 0U;
						if (flag7)
						{
							GClass20.smethod_2(intPtr);
							intPtr4 = IntPtr.Zero;
						}
						else
						{
							Marshal.FreeHGlobal(intPtr2);
							intPtr4 = intPtr;
						}
					}
				}
			}
			return intPtr4;
		}

		// Token: 0x06001E4E RID: 7758 RVA: 0x00222AC8 File Offset: 0x00220CC8
		public static IntPtr smethod_20(IntPtr intptr_0, string string_0)
		{
			IntPtr intPtr = GClass20.smethod_5(intptr_0);
			IntPtr intPtr2 = GClass20.smethod_0(intPtr, 0);
			int num = Marshal.ReadInt32(intPtr2);
			Marshal.ReadInt32(intptr_0, num);
			int num2 = -1;
			int num3 = Marshal.ReadInt32(intptr_0, num + 20);
			int num4 = Marshal.ReadInt32(intptr_0, num + 36);
			int num5 = Marshal.ReadInt32(intptr_0, num + 16);
			bool flag = string_0[0] == '#';
			bool flag2 = flag;
			if (flag2)
			{
				string text = string_0.Substring(1);
				num2 = Convert.ToInt32(text);
				num2 -= num5;
			}
			else
			{
				int num6 = -1;
				int num7 = Marshal.ReadInt32(intptr_0, num + 24);
				int num8 = Marshal.ReadInt32(intptr_0, num + 32);
				for (int i = 0; i < num7; i++)
				{
					int num9 = Marshal.ReadInt32(intptr_0, num8);
					string text2 = Marshal.PtrToStringAnsi(GClass20.smethod_0(intptr_0, num9));
					bool flag3 = string.Compare(text2, string_0) != 0;
					bool flag4 = !flag3;
					if (flag4)
					{
						num6 = i;
						break;
					}
					num8 += 4;
				}
				bool flag5 = num6 >= 0;
				bool flag6 = flag5;
				if (flag6)
				{
					num2 = (int)Marshal.ReadInt16(intptr_0, num4 + num6 * 2);
				}
			}
			bool flag7 = num2 == -1 || num2 > num3;
			bool flag8 = flag7;
			IntPtr intPtr3;
			if (flag8)
			{
				intPtr3 = IntPtr.Zero;
			}
			else
			{
				int num10 = Marshal.ReadInt32(intptr_0, num + 28);
				intPtr3 = GClass20.smethod_0(intptr_0, Marshal.ReadInt32(GClass20.smethod_0(intptr_0, num10), num2 * 4));
			}
			return intPtr3;
		}

		// Token: 0x06001E4F RID: 7759 RVA: 0x00222C34 File Offset: 0x00220E34
		public static IntPtr smethod_21(IntPtr intptr_0, IntPtr intptr_1)
		{
			string text = ((intptr_1.ToInt64() >= 65535L) ? Marshal.PtrToStringAnsi(intptr_1) : ("#" + intptr_1.ToInt64().ToString()));
			return GClass20.smethod_20(intptr_0, text);
		}

		// Token: 0x06001E50 RID: 7760 RVA: 0x00222C80 File Offset: 0x00220E80
		public static int smethod_22(byte[] byte_0)
		{
			return BitConverter.ToInt32(byte_0, 60);
		}

		// Token: 0x06001E51 RID: 7761 RVA: 0x00222C9C File Offset: 0x00220E9C
		public static int smethod_23(byte[] byte_0)
		{
			int num = GClass20.smethod_22(byte_0);
			return num + 20 + 4;
		}

		// Token: 0x06001E52 RID: 7762 RVA: 0x00222CBC File Offset: 0x00220EBC
		public static int smethod_24(byte[] byte_0)
		{
			int num = GClass20.smethod_23(byte_0);
			short num2 = BitConverter.ToInt16(byte_0, num);
			int num3 = 96;
			bool flag = num2 != 267;
			if (flag)
			{
				num3 = 112;
			}
			return num + num3 + 128;
		}

		// Token: 0x0200017F RID: 383
		// (Invoke) Token: 0x06001E55 RID: 7765
		[UnmanagedFunctionPointer(CallingConvention.StdCall)]
		private delegate uint Delegate0(IntPtr intptr_0, uint uint_0, IntPtr intptr_1);
	}
}
