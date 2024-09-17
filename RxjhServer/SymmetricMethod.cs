using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace RxjhServer
{
	// Token: 0x020000C0 RID: 192
	public class SymmetricMethod
	{
		// Token: 0x060011DB RID: 4571 RVA: 0x000063BF File Offset: 0x000045BF
		public SymmetricMethod()
		{
			this.symmetricAlgorithm_0 = new RijndaelManaged();
			this.Key = this.method_0() + Hasher.GetIP();
		}

		// Token: 0x060011DC RID: 4572 RVA: 0x001B2F84 File Offset: 0x001B1184
		internal string method_0()
		{
			return "123kj1l23kj1lkuji12123O5$k2F89TEEg&9QoRKa7imTCue2gMMHGRwGm9S2iWR&eQsduuKJ60qX33J@yw*#LeQT#i&eU%z7kD!lixj123123f123asdx7SLy&I%as$DUnp6fAAUOdrW3kzS$AafLLCpxN#7T$hl!FgO*&Ffdemsx^kCeVRANs1ygFQMLF#c%1UnmeaApX#ry9uVBjRXnNN$#72pOBchm^peWQrsUYWiPc8g";
		}

		// Token: 0x060011DD RID: 4573 RVA: 0x001B2F9C File Offset: 0x001B119C
		public string Decrypto(string string_0)
		{
			string text3;
			try
			{
				byte[] array = Convert.FromBase64String(string_0);
				MemoryStream memoryStream = new MemoryStream(array, 0, array.Length);
				int length = string_0.Length;
				string text = "";
				int num = Convert.ToInt32(string_0.ToCharArray(0, 1)[0]) % 10;
				for (int i = 2; i < length; i += 2)
				{
					int num2 = Convert.ToInt32(string_0.ToCharArray(i, 1)[0]);
					string text2 = ((Convert.ToInt32(string_0.ToCharArray(i - 1, 1)[0]) % 2 != 0) ? ((char)(num2 - (i - 1) / 2 - num)).ToString() : ((char)(num2 + (i - 1) / 2 + num)).ToString());
					text += text2;
				}
				this.symmetricAlgorithm_0.Key = this.method_3();
				this.symmetricAlgorithm_0.IV = this.method_2();
				ICryptoTransform cryptoTransform = this.symmetricAlgorithm_0.CreateDecryptor();
				text3 = new StreamReader(new CryptoStream(memoryStream, cryptoTransform, CryptoStreamMode.Read)).ReadToEnd();
			}
			catch
			{
				text3 = "";
			}
			return text3;
		}

		// Token: 0x060011DE RID: 4574 RVA: 0x001B30C4 File Offset: 0x001B12C4
		public string Encrypto(string string_0)
		{
			byte[] bytes = Encoding.UTF8.GetBytes(string_0);
			MemoryStream memoryStream = new MemoryStream();
			this.symmetricAlgorithm_0.Key = this.method_3();
			this.symmetricAlgorithm_0.IV = this.method_2();
			ICryptoTransform cryptoTransform = this.symmetricAlgorithm_0.CreateEncryptor();
			CryptoStream cryptoStream = new CryptoStream(memoryStream, cryptoTransform, CryptoStreamMode.Write);
			cryptoStream.Write(bytes, 0, bytes.Length);
			cryptoStream.FlushFinalBlock();
			memoryStream.Close();
			return Convert.ToBase64String(memoryStream.ToArray());
		}

		// Token: 0x060011DF RID: 4575 RVA: 0x001B3148 File Offset: 0x001B1348
		internal string method_1()
		{
			return "123123123f123123zqz5zPLRwQA!I%8GyL#Mn58Ds^s#%aRC3u#8B%nb1Z^jVmbBicXSReT1Pon6bd8spx34211dfcgMoo9qM%&kUUTEfgE5ulmKqw%hlQCpoG0YDfP5fF$s9K8%dzeFhICB2j9*FoWLx1hR^NpXMVN5sQFEowaUB8#tuGuN@ctREM9st$CPlMi!K7dPg$ChSvJbHh@eAj^$8x*Pwsj";
		}

		// Token: 0x060011E0 RID: 4576 RVA: 0x001B3160 File Offset: 0x001B1360
		private byte[] method_2()
		{
			string text = this.method_1();
			this.symmetricAlgorithm_0.GenerateIV();
			int num = this.symmetricAlgorithm_0.IV.Length;
			bool flag = text.Length > num;
			if (flag)
			{
				text = text.Substring(text.Length - num, num);
			}
			else
			{
				bool flag2 = text.Length < num;
				if (flag2)
				{
					text = text.PadRight(num, ' ');
				}
			}
			return Encoding.ASCII.GetBytes(text);
		}

		// Token: 0x060011E1 RID: 4577 RVA: 0x001B31DC File Offset: 0x001B13DC
		private byte[] method_3()
		{
			string text = this.Key;
			this.symmetricAlgorithm_0.GenerateKey();
			int num = this.symmetricAlgorithm_0.Key.Length;
			bool flag = text.Length > num;
			if (flag)
			{
				text = text.Substring(text.Length - num, num);
			}
			else
			{
				bool flag2 = text.Length < num;
				if (flag2)
				{
					text = text.PadRight(num, ' ');
				}
			}
			return Encoding.ASCII.GetBytes(text);
		}

		// Token: 0x04000B7E RID: 2942
		public string Key;

		// Token: 0x04000B7F RID: 2943
		private SymmetricAlgorithm symmetricAlgorithm_0;
	}
}
