using System;
using System.Text;

namespace loader
{
	// Token: 0x02000169 RID: 361
	public class DefaultFormatProvider : GInterface0
	{
		// Token: 0x06001DC4 RID: 7620 RVA: 0x0000344D File Offset: 0x0000164D
		private DefaultFormatProvider()
		{
		}

		// Token: 0x06001DC5 RID: 7621 RVA: 0x00220A90 File Offset: 0x0021EC90
		public virtual string Int32ToHex(int int32)
		{
			return int32.ToString("X8");
		}

		// Token: 0x06001DC6 RID: 7622 RVA: 0x00220AB0 File Offset: 0x0021ECB0
		public virtual string Int16ToHex(int int16)
		{
			return int16.ToString("X4");
		}

		// Token: 0x06001DC7 RID: 7623 RVA: 0x00220AD0 File Offset: 0x0021ECD0
		public virtual string Int8ToHex(int int8)
		{
			return int8.ToString("X2");
		}

		// Token: 0x06001DC8 RID: 7624 RVA: 0x00220AF0 File Offset: 0x0021ECF0
		public virtual string Argument(int ordinal)
		{
			return string.Format("V_{0}", ordinal);
		}

		// Token: 0x06001DC9 RID: 7625 RVA: 0x00220B14 File Offset: 0x0021ED14
		public virtual string Label(int offset)
		{
			return string.Format("IL_{0:x4}", offset);
		}

		// Token: 0x06001DCA RID: 7626 RVA: 0x00220B38 File Offset: 0x0021ED38
		public virtual string MultipleLabels(int[] offsets)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num = offsets.Length;
			for (int i = 0; i < num; i++)
			{
				bool flag = i == 0;
				if (flag)
				{
					stringBuilder.AppendFormat("(", new object[0]);
				}
				else
				{
					stringBuilder.AppendFormat(", ", new object[0]);
				}
				stringBuilder.Append(this.Label(offsets[i]));
			}
			stringBuilder.AppendFormat(")", new object[0]);
			return stringBuilder.ToString();
		}

		// Token: 0x06001DCB RID: 7627 RVA: 0x00220BC4 File Offset: 0x0021EDC4
		public virtual string EscapedString(string str)
		{
			int length = str.Length;
			StringBuilder stringBuilder = new StringBuilder(length * 2);
			for (int i = 0; i < length; i++)
			{
				char c = str[i];
				bool flag = c == '\t';
				if (flag)
				{
					stringBuilder.Append("\\t");
				}
				else
				{
					bool flag2 = c == '\n';
					if (flag2)
					{
						stringBuilder.Append("\\n");
					}
					else
					{
						bool flag3 = c == '\r';
						if (flag3)
						{
							stringBuilder.Append("\\r");
						}
						else
						{
							bool flag4 = c == '"';
							if (flag4)
							{
								stringBuilder.Append("\\\"");
							}
							else
							{
								bool flag5 = c == '\\';
								if (flag5)
								{
									stringBuilder.Append("\\");
								}
								else
								{
									bool flag6 = c < ' ' || c >= '\u007f';
									if (flag6)
									{
										stringBuilder.AppendFormat("\\u{0:x4}", (int)c);
									}
									else
									{
										stringBuilder.Append(c);
									}
								}
							}
						}
					}
				}
			}
			return "\"" + stringBuilder.ToString() + "\"";
		}

		// Token: 0x06001DCC RID: 7628 RVA: 0x00220CE4 File Offset: 0x0021EEE4
		public virtual string SigByteArrayToString(byte[] sig)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num = sig.Length;
			for (int i = 0; i < num; i++)
			{
				bool flag = i == 0;
				if (flag)
				{
					stringBuilder.AppendFormat("SIG [", new object[0]);
				}
				else
				{
					stringBuilder.AppendFormat(" ", new object[0]);
				}
				stringBuilder.Append(this.Int8ToHex((int)sig[i]));
			}
			stringBuilder.AppendFormat("]", new object[0]);
			return stringBuilder.ToString();
		}

		// Token: 0x04001590 RID: 5520
		public static DefaultFormatProvider Instance = new DefaultFormatProvider();
	}
}
