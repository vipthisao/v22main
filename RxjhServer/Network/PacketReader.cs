using System;
using System.IO;
using System.Text;

namespace RxjhServer.Network
{
	// Token: 0x0200013F RID: 319
	public class PacketReader
	{
		// Token: 0x17000801 RID: 2049
		// (get) Token: 0x06001BF4 RID: 7156 RVA: 0x0021663C File Offset: 0x0021483C
		public byte[] Buffer
		{
			get
			{
				return this.m_Data;
			}
		}

		// Token: 0x17000802 RID: 2050
		// (get) Token: 0x06001BF5 RID: 7157 RVA: 0x00216654 File Offset: 0x00214854
		public int Size
		{
			get
			{
				return this.int_0;
			}
		}

		// Token: 0x06001BF6 RID: 7158 RVA: 0x0000903A File Offset: 0x0000723A
		public PacketReader(byte[] byte_0, int int_2, bool bool_0)
		{
			this.m_Data = byte_0;
			this.int_0 = int_2;
			this.int_1 = (bool_0 ? 1 : 3);
		}

		// Token: 0x06001BF7 RID: 7159 RVA: 0x0021666C File Offset: 0x0021486C
		public void Trace(NetState netState_0)
		{
			try
			{
				using (StreamWriter streamWriter = new StreamWriter("Packets.log", true))
				{
					byte[] data = this.m_Data;
					bool flag = data.Length != 0;
					if (flag)
					{
						streamWriter.WriteLine("Client: {0}: Unhandled PackageID 0x{1:X2}{2:X2} Package长{3} ThoiGian{4}", new object[]
						{
							netState_0,
							data[8],
							data[7],
							data.Length,
							DateTime.Now
						});
					}
					using (MemoryStream memoryStream = new MemoryStream(data))
					{
						Utility.FormatBuffer(streamWriter, memoryStream, data.Length);
					}
					streamWriter.WriteLine();
					streamWriter.WriteLine();
				}
			}
			catch
			{
			}
		}

		// Token: 0x06001BF8 RID: 7160 RVA: 0x0021674C File Offset: 0x0021494C
		public int Seek(int int_2, SeekOrigin seekOrigin_0)
		{
			switch (seekOrigin_0)
			{
			case SeekOrigin.Begin:
				this.int_1 = int_2;
				break;
			case SeekOrigin.Current:
				this.int_1 += int_2;
				break;
			case SeekOrigin.End:
				this.int_1 = this.int_0 - int_2;
				break;
			}
			return this.int_1;
		}

		// Token: 0x06001BF9 RID: 7161 RVA: 0x002167A8 File Offset: 0x002149A8
		public int ReadInt32()
		{
			bool flag = this.int_1 + 4 > this.int_0;
			int num;
			if (flag)
			{
				num = 0;
			}
			else
			{
				byte[] data = this.m_Data;
				int num2 = this.int_1;
				this.int_1 = num2 + 1;
				int num3 = (int)data[num2];
				byte[] data2 = this.m_Data;
				num2 = this.int_1;
				this.int_1 = num2 + 1;
				int num4 = num3 | ((int)data2[num2] << 8);
				byte[] data3 = this.m_Data;
				num2 = this.int_1;
				this.int_1 = num2 + 1;
				int num5 = num4 | ((int)data3[num2] << 16);
				byte[] data4 = this.m_Data;
				num2 = this.int_1;
				this.int_1 = num2 + 1;
				num = num5 | ((int)data4[num2] << 24);
			}
			return num;
		}

		// Token: 0x06001BFA RID: 7162 RVA: 0x00216864 File Offset: 0x00214A64
		public int ReadInt16()
		{
			bool flag = this.int_1 + 2 > this.int_0;
			int num;
			if (flag)
			{
				num = 0;
			}
			else
			{
				byte[] data = this.m_Data;
				int num2 = this.int_1;
				this.int_1 = num2 + 1;
				int num3 = (int)data[num2];
				byte[] data2 = this.m_Data;
				num2 = this.int_1;
				this.int_1 = num2 + 1;
				num = num3 | ((int)data2[num2] << 8);
			}
			return num;
		}

		// Token: 0x06001BFB RID: 7163 RVA: 0x002168D4 File Offset: 0x00214AD4
		public int ReadInt8()
		{
			bool flag = this.int_1 + 1 > this.int_0;
			int num;
			if (flag)
			{
				num = 0;
			}
			else
			{
				byte[] data = this.m_Data;
				int num2 = this.int_1;
				this.int_1 = num2 + 1;
				num = (int)data[num2];
			}
			return num;
		}

		// Token: 0x06001BFC RID: 7164 RVA: 0x00216920 File Offset: 0x00214B20
		public float Readfloat()
		{
			bool flag = this.int_1 + 4 > this.int_0;
			float num;
			if (flag)
			{
				num = 0f;
			}
			else
			{
				double num2 = (double)BitConverter.ToSingle(this.m_Data, this.int_1);
				this.int_1 += 4;
				num = (float)num2;
			}
			return num;
		}

		// Token: 0x06001BFD RID: 7165 RVA: 0x00216978 File Offset: 0x00214B78
		public uint ReadUInt32()
		{
			bool flag = this.int_1 + 4 > this.int_0;
			uint num;
			if (flag)
			{
				num = 0U;
			}
			else
			{
				byte[] data = this.m_Data;
				int num2 = this.int_1;
				this.int_1 = num2 + 1;
				uint num3 = (uint)data[num2];
				byte[] data2 = this.m_Data;
				num2 = this.int_1;
				this.int_1 = num2 + 1;
				uint num4 = (uint)((ulong)num3 | (ulong)((long)((long)data2[num2] << 8)));
				byte[] data3 = this.m_Data;
				num2 = this.int_1;
				this.int_1 = num2 + 1;
				uint num5 = (uint)((ulong)num4 | (ulong)((long)((long)data3[num2] << 16)));
				byte[] data4 = this.m_Data;
				num2 = this.int_1;
				this.int_1 = num2 + 1;
				num = (uint)((ulong)num5 | (ulong)((long)((long)data4[num2] << 24)));
			}
			return num;
		}

		// Token: 0x06001BFE RID: 7166 RVA: 0x00216A3C File Offset: 0x00214C3C
		public ushort ReadUInt16()
		{
			bool flag = this.int_1 + 2 > this.int_0;
			ushort num;
			if (flag)
			{
				num = 0;
			}
			else
			{
				byte[] data = this.m_Data;
				int num2 = this.int_1;
				this.int_1 = num2 + 1;
				ushort num3 = (ushort)data[num2];
				byte[] data2 = this.m_Data;
				num2 = this.int_1;
				this.int_1 = num2 + 1;
				num = (ushort)((int)num3 | ((int)data2[num2] << 8));
			}
			return num;
		}

		// Token: 0x06001BFF RID: 7167 RVA: 0x00216AAC File Offset: 0x00214CAC
		public byte ReadByte()
		{
			bool flag = this.int_1 + 1 > this.int_0;
			byte b;
			if (flag)
			{
				b = 0;
			}
			else
			{
				byte[] data = this.m_Data;
				int num = this.int_1;
				this.int_1 = num + 1;
				b = data[num];
			}
			return b;
		}

		// Token: 0x06001C00 RID: 7168 RVA: 0x00216AF8 File Offset: 0x00214CF8
		public sbyte ReadSByte()
		{
			bool flag = this.int_1 + 1 > this.int_0;
			sbyte b;
			if (flag)
			{
				b = 0;
			}
			else
			{
				byte[] data = this.m_Data;
				int num = this.int_1;
				this.int_1 = num + 1;
				b = (sbyte)data[num];
			}
			return b;
		}

		// Token: 0x06001C01 RID: 7169 RVA: 0x00216B48 File Offset: 0x00214D48
		public bool ReadBoolean()
		{
			bool flag = this.int_1 + 1 <= this.int_0;
			bool flag2;
			if (flag)
			{
				byte[] data = this.m_Data;
				int num = this.int_1;
				this.int_1 = num + 1;
				flag2 = data[num] > 0;
			}
			else
			{
				flag2 = false;
			}
			return flag2;
		}

		// Token: 0x06001C02 RID: 7170 RVA: 0x00216B9C File Offset: 0x00214D9C
		public string ReadUnicodeStringLE()
		{
			StringBuilder stringBuilder = new StringBuilder();
			while (this.int_1 + 1 < this.int_0)
			{
				byte[] data = this.m_Data;
				int num = this.int_1;
				this.int_1 = num + 1;
				byte b = data[num];
				byte[] data2 = this.m_Data;
				num = this.int_1;
				this.int_1 = num + 1;
				int num2 = (int)data2[num] << 8;
				int num3;
				bool flag = (num3 = (int)b | num2) == 0;
				if (flag)
				{
					break;
				}
				stringBuilder.Append((char)num3);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06001C03 RID: 7171 RVA: 0x00216C30 File Offset: 0x00214E30
		public string ReadUnicodeStringLESafe(int int_2)
		{
			int num = this.int_1 + (int_2 << 1);
			int num2 = num;
			bool flag = num > this.int_0;
			if (flag)
			{
				num = this.int_0;
			}
			StringBuilder stringBuilder = new StringBuilder();
			while (this.int_1 + 1 < num)
			{
				byte[] data = this.m_Data;
				int num3 = this.int_1;
				this.int_1 = num3 + 1;
				byte b = data[num3];
				byte[] data2 = this.m_Data;
				num3 = this.int_1;
				this.int_1 = num3 + 1;
				int num4 = (int)data2[num3] << 8;
				int num5;
				bool flag2 = (num5 = (int)b | num4) == 0;
				if (flag2)
				{
					break;
				}
				bool flag3 = this.IsSafeChar(num5);
				if (flag3)
				{
					stringBuilder.Append((char)num5);
				}
			}
			this.int_1 = num2;
			return stringBuilder.ToString();
		}

		// Token: 0x06001C04 RID: 7172 RVA: 0x00216D04 File Offset: 0x00214F04
		public string ReadUnicodeStringLESafe()
		{
			StringBuilder stringBuilder = new StringBuilder();
			while (this.int_1 + 1 < this.int_0)
			{
				byte[] data = this.m_Data;
				int num = this.int_1;
				this.int_1 = num + 1;
				byte b = data[num];
				byte[] data2 = this.m_Data;
				num = this.int_1;
				this.int_1 = num + 1;
				int num2 = (int)data2[num] << 8;
				int num3;
				bool flag = (num3 = (int)b | num2) == 0;
				if (flag)
				{
					break;
				}
				bool flag2 = this.IsSafeChar(num3);
				if (flag2)
				{
					stringBuilder.Append((char)num3);
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06001C05 RID: 7173 RVA: 0x00216DA8 File Offset: 0x00214FA8
		public string ReadUnicodeStringSafe()
		{
			StringBuilder stringBuilder = new StringBuilder();
			while (this.int_1 + 1 < this.int_0)
			{
				byte[] data = this.m_Data;
				int num = this.int_1;
				this.int_1 = num + 1;
				int num2 = (int)data[num] << 8;
				byte[] data2 = this.m_Data;
				num = this.int_1;
				this.int_1 = num + 1;
				int num3 = (int)data2[num];
				int num4;
				bool flag = (num4 = num2 | num3) == 0;
				if (flag)
				{
					break;
				}
				bool flag2 = this.IsSafeChar(num4);
				if (flag2)
				{
					stringBuilder.Append((char)num4);
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06001C06 RID: 7174 RVA: 0x00216E4C File Offset: 0x0021504C
		public string ReadUnicodeString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			while (this.int_1 + 1 < this.int_0)
			{
				byte[] data = this.m_Data;
				int num = this.int_1;
				this.int_1 = num + 1;
				int num2 = (int)data[num] << 8;
				byte[] data2 = this.m_Data;
				num = this.int_1;
				this.int_1 = num + 1;
				int num3 = (int)data2[num];
				int num4;
				bool flag = (num4 = num2 | num3) == 0;
				if (flag)
				{
					break;
				}
				stringBuilder.Append((char)num4);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06001C07 RID: 7175 RVA: 0x00216EE0 File Offset: 0x002150E0
		public bool IsSafeChar(int int_2)
		{
			return int_2 >= 32 && int_2 < 65534;
		}

		// Token: 0x06001C08 RID: 7176 RVA: 0x00216F04 File Offset: 0x00215104
		public string ReadUTF8StringSafe(int int_2)
		{
			bool flag = this.int_1 >= this.int_0;
			string text;
			if (flag)
			{
				this.int_1 += int_2;
				text = string.Empty;
			}
			else
			{
				int num = this.int_1 + int_2;
				bool flag2 = num > this.int_0;
				if (flag2)
				{
					num = this.int_0;
				}
				int num2 = 0;
				int num3 = this.int_1;
				int num4 = this.int_1;
				while (num3 < num && this.m_Data[num3++] > 0)
				{
					num2++;
				}
				int num5 = 0;
				byte[] array = new byte[num2];
				for (;;)
				{
					int num6 = 0;
					bool flag3 = this.int_1 < num;
					bool flag4;
					if (flag3)
					{
						byte[] data = this.m_Data;
						int num7 = this.int_1;
						this.int_1 = num7 + 1;
						flag4 = (num6 = (int)data[num7]) != 0;
					}
					else
					{
						flag4 = false;
					}
					bool flag5 = !flag4;
					if (flag5)
					{
						break;
					}
					array[num5++] = (byte)num6;
				}
				string @string = Utility.UTF8.GetString(array);
				bool flag6 = true;
				int num8 = 0;
				while (flag6 && num8 < @string.Length)
				{
					flag6 = this.IsSafeChar((int)@string[num8]);
					num8++;
				}
				this.int_1 = num4 + int_2;
				bool flag7 = flag6;
				if (flag7)
				{
					text = @string;
				}
				else
				{
					StringBuilder stringBuilder = new StringBuilder(@string.Length);
					for (int i = 0; i < @string.Length; i++)
					{
						bool flag8 = this.IsSafeChar((int)@string[i]);
						if (flag8)
						{
							stringBuilder.Append(@string[i]);
						}
					}
					text = stringBuilder.ToString();
				}
			}
			return text;
		}

		// Token: 0x06001C09 RID: 7177 RVA: 0x002170D4 File Offset: 0x002152D4
		public string ReadUTF8StringSafe()
		{
			bool flag = this.int_1 >= this.int_0;
			string text;
			if (flag)
			{
				text = string.Empty;
			}
			else
			{
				int num = 0;
				int num2 = this.int_1;
				while (num2 < this.int_0 && this.m_Data[num2++] > 0)
				{
					num++;
				}
				int num3 = 0;
				byte[] array = new byte[num];
				for (;;)
				{
					int num4 = 0;
					bool flag2 = this.int_1 < this.int_0;
					bool flag3;
					if (flag2)
					{
						byte[] data = this.m_Data;
						int num5 = this.int_1;
						this.int_1 = num5 + 1;
						flag3 = (num4 = (int)data[num5]) != 0;
					}
					else
					{
						flag3 = false;
					}
					bool flag4 = !flag3;
					if (flag4)
					{
						break;
					}
					array[num3++] = (byte)num4;
				}
				string @string = Utility.UTF8.GetString(array);
				bool flag5 = true;
				int num6 = 0;
				while (flag5 && num6 < @string.Length)
				{
					flag5 = this.IsSafeChar((int)@string[num6]);
					num6++;
				}
				bool flag6 = flag5;
				if (flag6)
				{
					text = @string;
				}
				else
				{
					StringBuilder stringBuilder = new StringBuilder(@string.Length);
					for (int i = 0; i < @string.Length; i++)
					{
						bool flag7 = this.IsSafeChar((int)@string[i]);
						if (flag7)
						{
							stringBuilder.Append(@string[i]);
						}
					}
					text = stringBuilder.ToString();
				}
			}
			return text;
		}

		// Token: 0x06001C0A RID: 7178 RVA: 0x00217268 File Offset: 0x00215468
		public string ReadUTF8String()
		{
			bool flag = this.int_1 >= this.int_0;
			string text;
			if (flag)
			{
				text = string.Empty;
			}
			else
			{
				int num = 0;
				int num2 = this.int_1;
				while (num2 < this.int_0 && this.m_Data[num2++] > 0)
				{
					num++;
				}
				int num3 = 0;
				byte[] array = new byte[num];
				for (;;)
				{
					int num4 = 0;
					bool flag2 = this.int_1 < this.int_0;
					bool flag3;
					if (flag2)
					{
						byte[] data = this.m_Data;
						int num5 = this.int_1;
						this.int_1 = num5 + 1;
						flag3 = (num4 = (int)data[num5]) != 0;
					}
					else
					{
						flag3 = false;
					}
					bool flag4 = !flag3;
					if (flag4)
					{
						break;
					}
					array[num3++] = (byte)num4;
				}
				text = Utility.UTF8.GetString(array);
			}
			return text;
		}

		// Token: 0x06001C0B RID: 7179 RVA: 0x00217354 File Offset: 0x00215554
		public string ReadString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (;;)
			{
				int num = 0;
				bool flag = this.int_1 < this.int_0;
				bool flag2;
				if (flag)
				{
					byte[] data = this.m_Data;
					int num2 = this.int_1;
					this.int_1 = num2 + 1;
					flag2 = (num = (int)data[num2]) != 0;
				}
				else
				{
					flag2 = false;
				}
				bool flag3 = !flag2;
				if (flag3)
				{
					break;
				}
				stringBuilder.Append((char)num);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06001C0C RID: 7180 RVA: 0x002173D4 File Offset: 0x002155D4
		public string ReadStringSafe()
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (;;)
			{
				int num = 0;
				bool flag = this.int_1 < this.int_0;
				bool flag2;
				if (flag)
				{
					byte[] data = this.m_Data;
					int num2 = this.int_1;
					this.int_1 = num2 + 1;
					flag2 = (num = (int)data[num2]) != 0;
				}
				else
				{
					flag2 = false;
				}
				bool flag3 = !flag2;
				if (flag3)
				{
					break;
				}
				bool flag4 = this.IsSafeChar(num);
				if (flag4)
				{
					stringBuilder.Append((char)num);
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06001C0D RID: 7181 RVA: 0x00217460 File Offset: 0x00215660
		public string ReadUnicodeStringSafe(int int_2)
		{
			int num = this.int_1 + (int_2 << 1);
			int num2 = num;
			bool flag = num > this.int_0;
			if (flag)
			{
				num = this.int_0;
			}
			StringBuilder stringBuilder = new StringBuilder();
			while (this.int_1 + 1 < num)
			{
				byte[] data = this.m_Data;
				int num3 = this.int_1;
				this.int_1 = num3 + 1;
				int num4 = (int)data[num3] << 8;
				byte[] data2 = this.m_Data;
				num3 = this.int_1;
				this.int_1 = num3 + 1;
				int num5 = (int)data2[num3];
				int num6;
				bool flag2 = (num6 = num4 | num5) == 0;
				if (flag2)
				{
					break;
				}
				bool flag3 = this.IsSafeChar(num6);
				if (flag3)
				{
					stringBuilder.Append((char)num6);
				}
			}
			this.int_1 = num2;
			return stringBuilder.ToString();
		}

		// Token: 0x06001C0E RID: 7182 RVA: 0x00217534 File Offset: 0x00215734
		public string ReadUnicodeString(int int_2)
		{
			int num = this.int_1 + (int_2 << 1);
			int num2 = num;
			bool flag = num > this.int_0;
			if (flag)
			{
				num = this.int_0;
			}
			StringBuilder stringBuilder = new StringBuilder();
			while (this.int_1 + 1 < num)
			{
				byte[] data = this.m_Data;
				int num3 = this.int_1;
				this.int_1 = num3 + 1;
				int num4 = (int)data[num3] << 8;
				byte[] data2 = this.m_Data;
				num3 = this.int_1;
				this.int_1 = num3 + 1;
				int num5 = (int)data2[num3];
				int num6;
				bool flag2 = (num6 = num4 | num5) == 0;
				if (flag2)
				{
					break;
				}
				stringBuilder.Append((char)num6);
			}
			this.int_1 = num2;
			return stringBuilder.ToString();
		}

		// Token: 0x06001C0F RID: 7183 RVA: 0x002175F8 File Offset: 0x002157F8
		public string ReadStringSafe(int int_2)
		{
			int num = this.int_1 + int_2;
			int num2 = num;
			bool flag = num > this.int_0;
			if (flag)
			{
				num = this.int_0;
			}
			StringBuilder stringBuilder = new StringBuilder();
			for (;;)
			{
				int num3 = 0;
				bool flag2 = this.int_1 < num;
				bool flag3;
				if (flag2)
				{
					byte[] data = this.m_Data;
					int num4 = this.int_1;
					this.int_1 = num4 + 1;
					flag3 = (num3 = (int)data[num4]) != 0;
				}
				else
				{
					flag3 = false;
				}
				bool flag4 = !flag3;
				if (flag4)
				{
					break;
				}
				bool flag5 = this.IsSafeChar(num3);
				if (flag5)
				{
					stringBuilder.Append((char)num3);
				}
			}
			this.int_1 = num2;
			return stringBuilder.ToString();
		}

		// Token: 0x06001C10 RID: 7184 RVA: 0x002176B0 File Offset: 0x002158B0
		public string ReadString(int int_2)
		{
			int num = this.int_1 + int_2;
			int num2 = num;
			bool flag = num > this.int_0;
			if (flag)
			{
				num = this.int_0;
			}
			StringBuilder stringBuilder = new StringBuilder();
			for (;;)
			{
				int num3 = 0;
				bool flag2 = this.int_1 < num;
				bool flag3;
				if (flag2)
				{
					byte[] data = this.m_Data;
					int num4 = this.int_1;
					this.int_1 = num4 + 1;
					flag3 = (num3 = (int)data[num4]) != 0;
				}
				else
				{
					flag3 = false;
				}
				bool flag4 = !flag3;
				if (flag4)
				{
					break;
				}
				stringBuilder.Append((char)num3);
			}
			this.int_1 = num2;
			return stringBuilder.ToString();
		}

		// Token: 0x040014C3 RID: 5315
		private byte[] m_Data;

		// Token: 0x040014C4 RID: 5316
		private int int_0;

		// Token: 0x040014C5 RID: 5317
		private int int_1;
	}
}
