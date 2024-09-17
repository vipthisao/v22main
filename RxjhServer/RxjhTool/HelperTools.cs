using System;
using System.Text;

namespace RxjhTool
{
	// Token: 0x02000024 RID: 36
	public class HelperTools
	{
		// Token: 0x06000184 RID: 388 RVA: 0x0000C894 File Offset: 0x0000AA94
		public static byte[] hexStringToByte(string string_0)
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

		// Token: 0x06000185 RID: 389 RVA: 0x0000C908 File Offset: 0x0000AB08
		public static string ByteToString(byte[] byte_0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (byte b in byte_0)
			{
				stringBuilder.Append(Convert.ToString((short)b, 16).PadLeft(2, '0').ToUpper());
			}
			return stringBuilder.ToString();
		}
	}
}
