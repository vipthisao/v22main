using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace RxjhServer.HelperTools
{
	// Token: 0x02000151 RID: 337
	public class Converter
	{
		// Token: 0x06001CBB RID: 7355 RVA: 0x00219460 File Offset: 0x00217660
		public static byte ToByte(byte[] byte_0, ref int int_0)
		{
			int num = int_0;
			int_0 = num + 1;
			return byte_0[num];
		}

		// Token: 0x06001CBC RID: 7356 RVA: 0x00219480 File Offset: 0x00217680
		public static void ToBytes(byte byte_0, byte[] byte_1, ref int int_0)
		{
			int num = int_0;
			int_0 = num + 1;
			byte_1[num] = byte_0;
		}

		// Token: 0x06001CBD RID: 7357 RVA: 0x000092C1 File Offset: 0x000074C1
		public static void ToBytes(BitArray bitArray_0, byte[] byte_0, ref int int_0)
		{
			bitArray_0.CopyTo(byte_0, int_0);
			int_0 += bitArray_0.Length / 8;
		}

		// Token: 0x06001CBE RID: 7358 RVA: 0x0021949C File Offset: 0x0021769C
		public static void ToBytes(double double_0, byte[] byte_0, ref int int_0)
		{
			byte[] bytes = BitConverter.GetBytes(double_0);
			Buffer.BlockCopy(bytes, 0, byte_0, int_0, bytes.Length);
			int_0 += bytes.Length;
		}

		// Token: 0x06001CBF RID: 7359 RVA: 0x002194C8 File Offset: 0x002176C8
		public static void ToBytes(short short_0, byte[] byte_0, ref int int_0)
		{
			int num = int_0;
			int_0 = num + 1;
			byte_0[num] = (byte)(short_0 & 255);
			num = int_0;
			int_0 = num + 1;
			byte_0[num] = (byte)((short_0 >> 8) & 255);
		}

		// Token: 0x06001CC0 RID: 7360 RVA: 0x00219500 File Offset: 0x00217700
		public static void ToBytes(int int_0, byte[] byte_0, ref int int_1)
		{
			int num = int_1;
			int_1 = num + 1;
			byte_0[num] = (byte)(int_0 & 255);
			num = int_1;
			int_1 = num + 1;
			byte_0[num] = (byte)((int_0 >> 8) & 255);
			num = int_1;
			int_1 = num + 1;
			byte_0[num] = (byte)((int_0 >> 16) & 255);
			num = int_1;
			int_1 = num + 1;
			byte_0[num] = (byte)((int_0 >> 24) & 255);
		}

		// Token: 0x06001CC1 RID: 7361 RVA: 0x000092DB File Offset: 0x000074DB
		public static void ToBytes(long long_0, byte[] byte_0, ref int int_0)
		{
			Converter.ToBytes((ulong)long_0, byte_0, ref int_0);
		}

		// Token: 0x06001CC2 RID: 7362 RVA: 0x00219564 File Offset: 0x00217764
		public static void ToBytes(object object_0, byte[] byte_0, ref int int_0)
		{
			bool flag = object_0 is int;
			if (flag)
			{
				Converter.ToBytes((int)object_0, byte_0, ref int_0);
			}
			bool flag2 = object_0 is uint;
			if (flag2)
			{
				Converter.ToBytes((uint)object_0, byte_0, ref int_0);
			}
			else
			{
				bool flag3 = object_0 is ulong;
				if (flag3)
				{
					Converter.ToBytes((ulong)object_0, byte_0, ref int_0);
				}
				else
				{
					bool flag4 = object_0 is long;
					if (flag4)
					{
						Converter.ToBytes((ulong)((long)object_0), byte_0, ref int_0);
					}
					else
					{
						bool flag5 = object_0 is ushort;
						if (flag5)
						{
							Converter.ToBytes((ushort)object_0, byte_0, ref int_0);
						}
						else
						{
							bool flag6 = object_0 is short;
							if (flag6)
							{
								Converter.ToBytes((short)object_0, byte_0, ref int_0);
							}
							else
							{
								bool flag7 = object_0 is byte;
								if (flag7)
								{
									Converter.ToBytes((byte)object_0, byte_0, ref int_0);
								}
								else
								{
									bool flag8 = object_0 is string;
									if (flag8)
									{
										Converter.ToBytes((string)object_0, byte_0, ref int_0);
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06001CC3 RID: 7363 RVA: 0x00219678 File Offset: 0x00217878
		public static void ToBytes(float float_0, byte[] byte_0, ref int int_0)
		{
			byte[] bytes = BitConverter.GetBytes(float_0);
			Buffer.BlockCopy(bytes, 0, byte_0, int_0, bytes.Length);
			int_0 += bytes.Length;
		}

		// Token: 0x06001CC4 RID: 7364 RVA: 0x002196A4 File Offset: 0x002178A4
		public static void ToBytes(string string_0, byte[] byte_0, ref int int_0)
		{
			char[] array = string_0.ToCharArray();
			foreach (char c in array)
			{
				int num = int_0;
				int_0 = num + 1;
				byte_0[num] = (byte)c;
			}
		}

		// Token: 0x06001CC5 RID: 7365 RVA: 0x002194C8 File Offset: 0x002176C8
		public static void ToBytes(ushort ushort_0, byte[] byte_0, ref int int_0)
		{
			int num = int_0;
			int_0 = num + 1;
			byte_0[num] = (byte)(ushort_0 & 255);
			num = int_0;
			int_0 = num + 1;
			byte_0[num] = (byte)((ushort_0 >> 8) & 255);
		}

		// Token: 0x06001CC6 RID: 7366 RVA: 0x002196E0 File Offset: 0x002178E0
		public static void ToBytes(uint uint_0, byte[] byte_0, ref int int_0)
		{
			int num = int_0;
			int_0 = num + 1;
			byte_0[num] = (byte)(uint_0 & 255U);
			num = int_0;
			int_0 = num + 1;
			byte_0[num] = (byte)((uint_0 >> 8) & 255U);
			num = int_0;
			int_0 = num + 1;
			byte_0[num] = (byte)((uint_0 >> 16) & 255U);
			num = int_0;
			int_0 = num + 1;
			byte_0[num] = (byte)((uint_0 >> 24) & 255U);
		}

		// Token: 0x06001CC7 RID: 7367 RVA: 0x00219744 File Offset: 0x00217944
		public static void ToBytes(ulong ulong_0, byte[] byte_0, ref int int_0)
		{
			int num = int_0;
			int_0 = num + 1;
			byte_0[num] = (byte)(ulong_0 & 255UL);
			num = int_0;
			int_0 = num + 1;
			byte_0[num] = (byte)((ulong_0 >> 8) & 255UL);
			num = int_0;
			int_0 = num + 1;
			byte_0[num] = (byte)((ulong_0 >> 16) & 255UL);
			num = int_0;
			int_0 = num + 1;
			byte_0[num] = (byte)((ulong_0 >> 24) & 255UL);
			num = int_0;
			int_0 = num + 1;
			byte_0[num] = (byte)((ulong_0 >> 32) & 255UL);
			num = int_0;
			int_0 = num + 1;
			byte_0[num] = (byte)((ulong_0 >> 40) & 255UL);
			num = int_0;
			int_0 = num + 1;
			byte_0[num] = (byte)((ulong_0 >> 48) & 255UL);
			num = int_0;
			int_0 = num + 1;
			byte_0[num] = (byte)((ulong_0 >> 56) & 255UL);
		}

		// Token: 0x06001CC8 RID: 7368 RVA: 0x000092E7 File Offset: 0x000074E7
		public static void ToBytes(BitArray bitArray_0, byte[] byte_0, ref int int_0, int int_1)
		{
			bitArray_0.CopyTo(byte_0, int_0);
			int_0 += int_1;
		}

		// Token: 0x06001CC9 RID: 7369 RVA: 0x00219808 File Offset: 0x00217A08
		public static double ToDouble(byte[] byte_0, ref int int_0)
		{
			double num = BitConverter.ToDouble(byte_0, int_0);
			int_0 += 8;
			return num;
		}

		// Token: 0x06001CCA RID: 7370 RVA: 0x0021982C File Offset: 0x00217A2C
		public static float ToFloat(byte[] byte_0, ref int int_0)
		{
			float num = BitConverter.ToSingle(byte_0, int_0);
			int_0 += 4;
			return num;
		}

		// Token: 0x06001CCB RID: 7371 RVA: 0x00219850 File Offset: 0x00217A50
		public static short ToInt16(byte[] byte_0, ref int int_0)
		{
			short num = BitConverter.ToInt16(byte_0, int_0);
			int_0 += 2;
			return num;
		}

		// Token: 0x06001CCC RID: 7372 RVA: 0x00219874 File Offset: 0x00217A74
		public static int ToInt32(byte[] byte_0, ref int int_0)
		{
			int num = BitConverter.ToInt32(byte_0, int_0);
			int_0 += 4;
			return num;
		}

		// Token: 0x06001CCD RID: 7373 RVA: 0x00219898 File Offset: 0x00217A98
		public static long ToInt64(byte[] byte_0, ref int int_0)
		{
			long num = BitConverter.ToInt64(byte_0, int_0);
			int_0 += 8;
			return num;
		}

		// Token: 0x06001CCE RID: 7374 RVA: 0x002198BC File Offset: 0x00217ABC
		public static ushort ToUInt16(byte[] byte_0, ref int int_0)
		{
			ushort num = BitConverter.ToUInt16(byte_0, int_0);
			int_0 += 2;
			return num;
		}

		// Token: 0x06001CCF RID: 7375 RVA: 0x002198E0 File Offset: 0x00217AE0
		public static uint ToUInt32(byte[] byte_0, ref int int_0)
		{
			uint num = BitConverter.ToUInt32(byte_0, int_0);
			int_0 += 4;
			return num;
		}

		// Token: 0x06001CD0 RID: 7376 RVA: 0x00219904 File Offset: 0x00217B04
		public static ulong ToUInt64(byte[] byte_0, ref int int_0)
		{
			ulong num = BitConverter.ToUInt64(byte_0, int_0);
			int_0 += 8;
			return num;
		}

		// Token: 0x06001CD1 RID: 7377 RVA: 0x00219928 File Offset: 0x00217B28
		public static void ToGuidMark(ulong ulong_0, byte[] byte_0, ref int int_0)
		{
			byte b = 0;
			byte[] array = new byte[8];
			int num = 0;
			for (int i = 0; i < 8; i++)
			{
				bool flag = ((ulong_0 >> 8 * i) & 255UL) > 0UL;
				if (flag)
				{
					b += (byte)Math.Pow(2.0, (double)i);
					array[num] = (byte)((ulong_0 >> 8 * i) & 255UL);
					num++;
				}
			}
			int num2 = int_0;
			int_0 = num2 + 1;
			byte_0[num2] = b;
			Buffer.BlockCopy(array, 0, byte_0, int_0, num);
			int_0 += num;
		}

		// Token: 0x06001CD2 RID: 7378 RVA: 0x002199C4 File Offset: 0x00217BC4
		public static ulong ReadGuidToUlong(byte[] byte_0, int int_0)
		{
			byte b = byte_0[int_0++];
			byte[] array = new byte[8];
			for (int i = 0; i < 8; i++)
			{
				bool flag = (byte)((b >> i) & 1) > 0;
				if (flag)
				{
					array[i] = byte_0[int_0++];
				}
				else
				{
					array[i] = 0;
				}
			}
			return BitConverter.ToUInt64(array, 0);
		}

		// Token: 0x06001CD3 RID: 7379 RVA: 0x00219A28 File Offset: 0x00217C28
		public static string ToString(byte[] byte_0)
		{
			StringBuilder stringBuilder = new StringBuilder(byte_0.Length * 2);
			foreach (byte b in byte_0)
			{
				stringBuilder.Append(b.ToString("X2"));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06001CD4 RID: 7380 RVA: 0x00219A78 File Offset: 0x00217C78
		public static string ToString1(byte[] byte_0)
		{
			StringBuilder stringBuilder = new StringBuilder(byte_0.Length * 2);
			foreach (byte b in byte_0)
			{
				stringBuilder.Append(b.ToString("X2"));
			}
			return "0x" + stringBuilder.ToString();
		}

		// Token: 0x06001CD5 RID: 7381 RVA: 0x0000C908 File Offset: 0x0000AB08
		public static string ToString2(byte[] byte_0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (byte b in byte_0)
			{
				stringBuilder.Append(Convert.ToString((short)b, 16).PadLeft(2, '0').ToUpper());
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06001CD6 RID: 7382 RVA: 0x00219AD4 File Offset: 0x00217CD4
		public static byte[] hexStringToByte(string string_0)
		{
			string text = ((string_0.Length > 40) ? string_0.Remove(40, string_0.Length - 40) : string_0);
			byte[] array;
			bool flag = !Converter.Hexstring.TryGetValue(text, out array);
			if (flag)
			{
				array = Converter.hexStringToByte2(string_0);
				Converter.Hexstring.Add(text, array);
			}
			byte[] array2 = new byte[array.Length];
			array.CopyTo(array2, 0);
			return array2;
		}

		// Token: 0x06001CD7 RID: 7383 RVA: 0x0000C894 File Offset: 0x0000AA94
		public static byte[] hexStringToByte2(string string_0)
		{
			byte[] array2;
			try
			{
				int num = string_0.Length / 2;
				byte[] array = new byte[num];
				for (int i = 0; i < num; i++)
				{
					array[i] = Convert.ToByte(string_0.Substring(i * 2, 2), 16);
				}
				array2 = array;
			}
			catch (Exception)
			{
				array2 = new byte[string_0.Length];
			}
			return array2;
		}

		// Token: 0x06001CD8 RID: 7384 RVA: 0x00219B44 File Offset: 0x00217D44
		private static byte smethod_0(char char_0)
		{
			return (byte)"0123456789ABCDEF".IndexOf(char_0);
		}

		// Token: 0x06001CD9 RID: 7385 RVA: 0x00219B64 File Offset: 0x00217D64
		public static int getitmeid(string string_0)
		{
			string text = string_0.Substring(4, 2);
			string text2 = string_0.Substring(2, 2);
			string text3 = string_0.Substring(0, 2);
			return int.Parse(text + text2 + text3, NumberStyles.HexNumber);
		}

		// Token: 0x06001CDA RID: 7386 RVA: 0x00219BA4 File Offset: 0x00217DA4
		public static int getItmeid(string string_0)
		{
			string text = string_0.Substring(6, 2);
			string text2 = string_0.Substring(4, 2);
			string text3 = string_0.Substring(2, 2);
			string text4 = string_0.Substring(0, 2);
			return int.Parse(text + text2 + text3 + text4, NumberStyles.HexNumber);
		}

		// Token: 0x06001CDB RID: 7387 RVA: 0x00219BF0 File Offset: 0x00217DF0
		public static byte[] _StringToByteArray(string hex)
		{
			int length = hex.Length;
			byte[] array = new byte[length / 2];
			for (int i = 0; i < length; i += 2)
			{
				array[i / 2] = Convert.ToByte(hex.Substring(i, 2), 16);
			}
			return array;
		}

		// Token: 0x0400150A RID: 5386
		public static Dictionary<string, byte[]> Hexstring = new Dictionary<string, byte[]>();
	}
}
