using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace RxjhServer
{
	// Token: 0x02000041 RID: 65
	public class Class21
	{
		// Token: 0x060003A9 RID: 937 RVA: 0x0001F7B8 File Offset: 0x0001D9B8
		public string Encrypt(string string_1)
		{
			string text;
			try
			{
				byte[] bytes = Encoding.Unicode.GetBytes(Class21.string_0);
				byte[] bytes2 = Encoding.Unicode.GetBytes(string_1);
				DESCryptoServiceProvider descryptoServiceProvider = new DESCryptoServiceProvider();
				MemoryStream memoryStream = new MemoryStream();
				CryptoStream cryptoStream = new CryptoStream(memoryStream, descryptoServiceProvider.CreateEncryptor(bytes, bytes), CryptoStreamMode.Write);
				cryptoStream.Write(bytes2, 0, bytes2.Length);
				cryptoStream.FlushFinalBlock();
				byte[] array = memoryStream.ToArray();
				cryptoStream.Close();
				memoryStream.Close();
				text = Convert.ToBase64String(array);
			}
			catch
			{
				text = string_1;
			}
			return text;
		}

		// Token: 0x060003AA RID: 938 RVA: 0x0001F85C File Offset: 0x0001DA5C
		public string Decrypt(string string_1)
		{
			string text;
			try
			{
				byte[] bytes = Encoding.Unicode.GetBytes(Class21.string_0);
				byte[] array = Convert.FromBase64String(string_1);
				DESCryptoServiceProvider descryptoServiceProvider = new DESCryptoServiceProvider();
				MemoryStream memoryStream = new MemoryStream();
				CryptoStream cryptoStream = new CryptoStream(memoryStream, descryptoServiceProvider.CreateDecryptor(bytes, bytes), CryptoStreamMode.Write);
				cryptoStream.Write(array, 0, array.Length);
				cryptoStream.FlushFinalBlock();
				byte[] array2 = memoryStream.ToArray();
				cryptoStream.Close();
				memoryStream.Close();
				text = Encoding.Unicode.GetString(array2);
			}
			catch
			{
				text = string_1;
			}
			return text;
		}

		// Token: 0x0400018B RID: 395
		private static string string_0 = "abcd";
	}
}
