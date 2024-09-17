using System;
using System.Text;

namespace RxjhServer
{
	// Token: 0x020000A6 RID: 166
	public class RC6
	{
		// Token: 0x17000407 RID: 1031
		// (get) Token: 0x060010BF RID: 4287 RVA: 0x001AAAD8 File Offset: 0x001A8CD8
		// (set) Token: 0x060010C0 RID: 4288 RVA: 0x00005F5F File Offset: 0x0000415F
		public string KEY
		{
			get
			{
				return this.string_0;
			}
			set
			{
				this.string_0 = value;
			}
		}

		// Token: 0x17000408 RID: 1032
		// (get) Token: 0x060010C1 RID: 4289 RVA: 0x001AAAF0 File Offset: 0x001A8CF0
		// (set) Token: 0x060010C2 RID: 4290 RVA: 0x00005F69 File Offset: 0x00004169
		public int IV
		{
			get
			{
				return this.int_0;
			}
			set
			{
				this.int_0 = value;
			}
		}

		// Token: 0x060010C3 RID: 4291 RVA: 0x001AAB08 File Offset: 0x001A8D08
		public uint ROTL(uint uint_0, uint uint_1, int int_1)
		{
			return (uint_0 << (int)(uint_1 & 255U)) | (uint_0 >> (int)((long)int_1 - (long)((ulong)(uint_1 & 255U))));
		}

		// Token: 0x060010C4 RID: 4292 RVA: 0x001AAB38 File Offset: 0x001A8D38
		public uint ROTR(uint uint_0, uint uint_1, int int_1)
		{
			return (uint_0 >> (int)(uint_1 & 255U)) | (uint_0 << (int)((long)int_1 - (long)((ulong)(uint_1 & 255U))));
		}

		// Token: 0x060010C5 RID: 4293 RVA: 0x00005F73 File Offset: 0x00004173
		public RC6()
		{
			this.IV = 16;
			this.m_nKeyExpandBox = new uint[8 * this.int_0];
		}

		// Token: 0x060010C6 RID: 4294 RVA: 0x00005FA4 File Offset: 0x000041A4
		public RC6(int int_1)
		{
			this.IV = int_1;
			this.m_nKeyExpandBox = new uint[8 * this.int_0];
		}

		// Token: 0x060010C7 RID: 4295 RVA: 0x001AAB68 File Offset: 0x001A8D68
		public int _IV()
		{
			bool flag = this.int_0 < 16;
			if (flag)
			{
				this.int_0 = 16;
			}
			bool flag2 = this.int_0 > 32;
			if (flag2)
			{
				this.int_0 = 32;
			}
			return this.int_0;
		}

		// Token: 0x060010C8 RID: 4296 RVA: 0x001AABB0 File Offset: 0x001A8DB0
		private char[] method_0()
		{
			string text = this.string_0;
			byte[] array = Encoding.Convert(Encoding.Unicode, Encoding.ASCII, Encoding.Unicode.GetBytes((text.Length % this.int_0 != 0) ? text.PadRight(text.Length + (this.int_0 - text.Length % this.int_0), '\0') : text));
			char[] array2 = new char[Encoding.ASCII.GetCharCount(array, 0, array.Length)];
			Encoding.ASCII.GetChars(array, 0, array.Length, array2, 0);
			return array2;
		}

		// Token: 0x060010C9 RID: 4297 RVA: 0x001AAC40 File Offset: 0x001A8E40
		private void method_1()
		{
			uint num = 3084996963U;
			uint num2 = 2654435769U;
			uint num3 = 0U;
			uint num4 = 0U;
			char[] array = this.method_0();
			this.n_WordBox = new uint[this.int_0 / 4];
			for (int i = 0; i < this.int_0; i++)
			{
				uint num5 = (uint)((uint)(array[i] & 'ÿ') << ((8 * (i % 4)) & 31 & 31));
				this.n_WordBox[i / 4] += num5;
			}
			this.m_nKeyExpandBox[0] = num;
			for (int j = 1; j < 2 * this.int_0 + 4; j++)
			{
				this.m_nKeyExpandBox[j] = this.m_nKeyExpandBox[j - 1] + num2;
			}
			int k = 3 * Math.Max(this.n_WordBox.Length, 2 * this.int_0 + 4);
			int num6 = 0;
			int num7 = 0;
			while (k > 0)
			{
				num4 = this.ROTL(this.m_nKeyExpandBox[num7] + num4 + num3, 3U, 32);
				this.m_nKeyExpandBox[num7] = (uint)((byte)num4);
				uint num8 = num3 + num4;
				num3 = this.ROTL(this.n_WordBox[num6] + num4 + num8, num4 + num8, 32);
				this.n_WordBox[num6] = num3;
				num7 = (num7 + 1) % (2 * this.int_0 + 4);
				num6 = (num6 + 1) % this.n_WordBox.Length;
				k--;
			}
		}

		// Token: 0x060010CA RID: 4298 RVA: 0x001AADA8 File Offset: 0x001A8FA8
		public string Encrypt(string string_1, string string_2)
		{
			string_1 = ((string_1.Length % 32 != 0) ? string_1.PadRight(string_1.Length + (32 - string_1.Length % 32), '\0') : string_1);
			this.KEY = string_2;
			this.method_1();
			uint num = 0U;
			uint num2 = 0U;
			uint num3 = 0U;
			uint num4 = 0U;
			byte[] bytes = Encoding.Unicode.GetBytes(string_1);
			char[] array = new char[Encoding.ASCII.GetCharCount(bytes, 0, bytes.Length)];
			Encoding.ASCII.GetChars(bytes, 0, bytes.Length, array, 0);
			byte[] array2 = new byte[bytes.Length];
			for (int i = 0; i < 4; i++)
			{
				num4 += (uint)((uint)(bytes[2 * i] & byte.MaxValue) << 8 * i);
				num3 += (uint)((uint)(bytes[2 * i + 8] & byte.MaxValue) << 8 * i);
				num2 += (uint)((uint)(bytes[2 * i + 16] & byte.MaxValue) << 8 * i);
				num += (uint)((uint)(bytes[2 * i + 24] & byte.MaxValue) << 8 * i);
			}
			uint num5 = num3 + this.m_nKeyExpandBox[0];
			uint num6 = num + this.m_nKeyExpandBox[1];
			for (int j = 1; j <= this.int_0; j++)
			{
				uint num7 = this.ROTL(num6 * (2U * num6 + 1U), 5U, 32);
				uint num8 = this.ROTL(num5 * (2U * num5 + 1U), 5U, 32);
				uint num9 = this.ROTL(num4 ^ num8, num7, 32) + this.m_nKeyExpandBox[2 * j];
				uint num10 = this.ROTL(num2 ^ num7, num8, 32) + this.m_nKeyExpandBox[2 * j + 1];
				uint num11 = num9;
				num4 = num5;
				num5 = num10;
				num2 = num6;
				num6 = num11;
			}
			uint[] array3 = new uint[4];
			uint num12 = num4 + this.m_nKeyExpandBox[42];
			uint num13 = num2 + this.m_nKeyExpandBox[43];
			array3[0] = num12;
			array3[1] = num5;
			array3[2] = num13;
			array3[3] = num6;
			for (int k = 0; k < 4; k++)
			{
				array2[2 * k] = (byte)((array3[0] >> 8 * k) & 255U);
				array2[2 * k + 8] = (byte)((array3[1] >> 8 * k) & 255U);
				array2[2 * k + 16] = (byte)((array3[2] >> 8 * k) & 255U);
				array2[2 * k + 24] = (byte)((array3[3] >> 8 * k) & 255U);
			}
			char[] array4 = new char[array2.Length];
			Encoding.Unicode.GetChars(array2, 0, array2.Length, array4, 0);
			this.m_sCryptedText = new string(array4, 0, array4.Length);
			this.Enc_default.GetBytes(this.m_sCryptedText);
			return this.m_sCryptedText;
		}

		// Token: 0x060010CB RID: 4299 RVA: 0x001AB080 File Offset: 0x001A9280
		public string Decrypt(string string_1, string string_2)
		{
			string_1 = ((string_1.Length % 32 != 0) ? string_1.PadRight(string_1.Length + (32 - string_1.Length % 32), '\0') : string_1);
			this.KEY = string_2;
			this.method_1();
			uint num = 0U;
			uint num2 = 0U;
			uint num3 = 0U;
			uint num4 = 0U;
			byte[] bytes = this.Enc_default.GetBytes(string_1);
			byte[] array = new byte[bytes.Length];
			for (int i = 0; i < 4; i++)
			{
				num4 += (uint)((uint)(bytes[2 * i] & byte.MaxValue) << 8 * i);
				num3 += (uint)((uint)(bytes[2 * i + 8] & byte.MaxValue) << 8 * i);
				num2 += (uint)((uint)(bytes[2 * i + 16] & byte.MaxValue) << 8 * i);
				num += (uint)((uint)(bytes[2 * i + 24] & byte.MaxValue) << 8 * i);
			}
			uint num5 = num2 - this.m_nKeyExpandBox[43];
			uint num6 = num4 - this.m_nKeyExpandBox[42];
			for (int j = 1; j <= this.int_0; j++)
			{
				uint num7 = num;
				num = num5;
				uint num8 = num3;
				num3 = num6;
				uint num9 = num7;
				uint num10 = this.ROTL(num * (2U * num + 1U), 5U, 32);
				uint num11 = this.ROTL(num3 * (2U * num3 + 1U), 5U, 32);
				num5 = this.ROTR(num8 - this.m_nKeyExpandBox[2 * (this.int_0 - j) + 3], num11, 32) ^ num10;
				num6 = this.ROTR(num9 - this.m_nKeyExpandBox[2 * (this.int_0 - j) + 2], num10, 32) ^ num11;
			}
			uint num12 = num - this.m_nKeyExpandBox[1];
			uint num13 = num3 - this.m_nKeyExpandBox[0];
			for (int k = 0; k < 4; k++)
			{
				array[2 * k] = (byte)((num6 >> 8 * k) & 255U);
				array[2 * k + 8] = (byte)((num13 >> 8 * k) & 255U);
				array[2 * k + 16] = (byte)((num5 >> 8 * k) & 255U);
				array[2 * k + 24] = (byte)((num12 >> 8 * k) & 255U);
			}
			char[] array2 = new char[this.Enc_default.GetCharCount(array, 0, array.Length)];
			this.Enc_default.GetChars(array, 0, array.Length, array2, 0);
			this.m_sCryptedText = new string(array2, 0, array2.Length);
			this.Enc_default.GetBytes(this.m_sCryptedText);
			return this.m_sCryptedText;
		}

		// Token: 0x04000A84 RID: 2692
		public Encoding Enc_default = Encoding.Unicode;

		// Token: 0x04000A85 RID: 2693
		private const int m_nWord = 32;

		// Token: 0x04000A86 RID: 2694
		private const int r = 20;

		// Token: 0x04000A87 RID: 2695
		private const int c = 4;

		// Token: 0x04000A88 RID: 2696
		private string string_0;

		// Token: 0x04000A89 RID: 2697
		public string m_sCryptedText;

		// Token: 0x04000A8A RID: 2698
		private int int_0;

		// Token: 0x04000A8B RID: 2699
		private uint[] m_nKeyExpandBox;

		// Token: 0x04000A8C RID: 2700
		private uint[] n_WordBox;
	}
}
