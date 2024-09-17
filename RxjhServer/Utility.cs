using System;
using System.IO;
using System.Text;

namespace RxjhServer
{
	// Token: 0x020000DE RID: 222
	public static class Utility
	{
		// Token: 0x170004C0 RID: 1216
		// (get) Token: 0x0600134A RID: 4938 RVA: 0x001B9364 File Offset: 0x001B7564
		public static Encoding UTF8
		{
			get
			{
				bool flag = Utility.encoding_0 == null;
				if (flag)
				{
					Utility.encoding_0 = new UTF8Encoding(false, false);
				}
				return Utility.encoding_0;
			}
		}

		// Token: 0x0600134B RID: 4939 RVA: 0x001B9398 File Offset: 0x001B7598
		public static void FormatBuffer(TextWriter textWriter_0, Stream stream_0, int int_0)
		{
			textWriter_0.WriteLine("        0  1  2  3  4  5  6  7   8  9  A  B  C  D  E  F");
			textWriter_0.WriteLine("       -- -- -- -- -- -- -- --  -- -- -- -- -- -- -- --");
			int num = 0;
			int num2 = int_0 >> 4;
			int num3 = int_0 & 15;
			int i = 0;
			while (i < num2)
			{
				StringBuilder stringBuilder = new StringBuilder(49);
				StringBuilder stringBuilder2 = new StringBuilder(16);
				for (int j = 0; j < 16; j++)
				{
					int num4 = stream_0.ReadByte();
					stringBuilder.Append(num4.ToString("X2"));
					bool flag = j != 7;
					if (flag)
					{
						stringBuilder.Append(' ');
					}
					else
					{
						stringBuilder.Append("  ");
					}
					bool flag2 = num4 >= 32 && num4 < 128;
					if (flag2)
					{
						stringBuilder2.Append((char)num4);
					}
					else
					{
						stringBuilder2.Append('.');
					}
				}
				textWriter_0.Write(num.ToString("X4"));
				textWriter_0.Write("   ");
				textWriter_0.Write(stringBuilder.ToString());
				textWriter_0.Write("  ");
				textWriter_0.WriteLine(stringBuilder2.ToString());
				i++;
				num += 16;
			}
			bool flag3 = num3 != 0;
			if (flag3)
			{
				StringBuilder stringBuilder3 = new StringBuilder(49);
				StringBuilder stringBuilder4 = new StringBuilder(num3);
				for (int k = 0; k < 16; k++)
				{
					bool flag4 = k < num3;
					if (flag4)
					{
						int num5 = stream_0.ReadByte();
						stringBuilder3.Append(num5.ToString("X2"));
						bool flag5 = k != 7;
						if (flag5)
						{
							stringBuilder3.Append(' ');
						}
						else
						{
							stringBuilder3.Append("  ");
						}
						bool flag6 = num5 >= 32 && num5 < 128;
						if (flag6)
						{
							stringBuilder4.Append((char)num5);
						}
						else
						{
							stringBuilder4.Append('.');
						}
					}
					else
					{
						stringBuilder3.Append("   ");
					}
				}
				textWriter_0.Write(num.ToString("X4"));
				textWriter_0.Write("   ");
				textWriter_0.Write(stringBuilder3.ToString());
				textWriter_0.Write("  ");
				textWriter_0.WriteLine(stringBuilder4.ToString());
			}
		}

		// Token: 0x04000C63 RID: 3171
		private static Encoding encoding_0;
	}
}
