using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace RxjhServer
{
	// Token: 0x02000045 RID: 69
	public class ClassRSA
	{
		// Token: 0x060003BC RID: 956 RVA: 0x0001FA30 File Offset: 0x0001DC30
		public string EncryptByPublicKey(string string_1)
		{
			RSACryptoServiceProvider rsacryptoServiceProvider = new RSACryptoServiceProvider(1024);
			rsacryptoServiceProvider.FromXmlString(this.string_0);
			RSAParameters rsaparameters = rsacryptoServiceProvider.ExportParameters(false);
			byte[] modulus = rsaparameters.Modulus;
			byte[] exponent = rsaparameters.Exponent;
			BigInteger bigInteger = new BigInteger(modulus);
			BigInteger bigInteger2 = new BigInteger(exponent);
			byte[] bytes = Encoding.UTF8.GetBytes(string_1);
			int num = 86;
			int num2 = bytes.Length;
			int num3 = num2 / 86;
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i <= num3; i++)
			{
				byte[] array = new byte[(num2 - num * i > num) ? num : (num2 - num * i)];
				Buffer.BlockCopy(bytes, num * i, array, 0, array.Length);
				byte[] array2 = this.method_0(array, bigInteger2, bigInteger);
				Array.Reverse(array2);
				stringBuilder.Append(Convert.ToBase64String(array2));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060003BD RID: 957 RVA: 0x0001FB24 File Offset: 0x0001DD24
		public string DecryptByPublicKey(string string_1)
		{
			RSACryptoServiceProvider rsacryptoServiceProvider = new RSACryptoServiceProvider(1024);
			rsacryptoServiceProvider.FromXmlString(this.string_0);
			RSAParameters rsaparameters = rsacryptoServiceProvider.ExportParameters(false);
			byte[] modulus = rsaparameters.Modulus;
			byte[] exponent = rsaparameters.Exponent;
			BigInteger bigInteger = new BigInteger(modulus);
			BigInteger bigInteger2 = new BigInteger(exponent);
			int num = 172;
			int num2 = string_1.Length / 172;
			ArrayList arrayList = new ArrayList();
			for (int i = 0; i < num2; i++)
			{
				byte[] array = Convert.FromBase64String(string_1.Substring(num * i, num));
				Array.Reverse(array);
				arrayList.AddRange(this.method_1(array, bigInteger2, bigInteger));
			}
			return Encoding.UTF8.GetString(arrayList.ToArray(Type.GetType("System.Byte")) as byte[]);
		}

		// Token: 0x060003BE RID: 958 RVA: 0x0001F5E0 File Offset: 0x0001D7E0
		private byte[] method_0(byte[] byte_0, BigInteger bigInteger_0, BigInteger bigInteger_1)
		{
			int num = byte_0.Length;
			int num2 = ((num % 120 != 0) ? (num / 120 + 1) : (num / 120));
			List<byte> list = new List<byte>();
			for (int i = 0; i < num2; i++)
			{
				int num3 = ((num < 120) ? num : 120);
				byte[] array = new byte[num3];
				Array.Copy(byte_0, i * 120, array, 0, num3);
				Encoding.UTF8.GetString(array);
				string text = new BigInteger(array).modPow(bigInteger_0, bigInteger_1).ToHexString();
				bool flag = text.Length < 256;
				if (flag)
				{
					while (text.Length != 256)
					{
						text = "0" + text;
					}
				}
				byte[] array2 = new byte[128];
				for (int j = 0; j < array2.Length; j++)
				{
					array2[j] = Convert.ToByte(text.Substring(j * 2, 2), 16);
				}
				list.AddRange(array2);
				num -= num3;
			}
			return list.ToArray();
		}

		// Token: 0x060003BF RID: 959 RVA: 0x0001F704 File Offset: 0x0001D904
		private byte[] method_1(byte[] byte_0, BigInteger bigInteger_0, BigInteger bigInteger_1)
		{
			int num = byte_0.Length;
			int num2 = ((num % 128 != 0) ? (num / 128 + 1) : (num / 128));
			List<byte> list = new List<byte>();
			for (int i = 0; i < num2; i++)
			{
				int num3 = ((num < 128) ? num : 128);
				byte[] array = new byte[num3];
				Array.Copy(byte_0, i * 128, array, 0, num3);
				byte[] bytes = new BigInteger(array).modPow(bigInteger_0, bigInteger_1).getBytes();
				Encoding.UTF8.GetString(bytes);
				list.AddRange(bytes);
				num -= num3;
			}
			return list.ToArray();
		}

		// Token: 0x0400018E RID: 398
		private string string_0 = "<RSAKeyValue><Modulus>kvycp4oTqsSqG+7fAqRdG4gCmZD5KJ2ESGyQDLj+4TGnPWq+m9ZPm4Hbk0/hMTA2XWoItP0/SB30Kc37AdY7w/hkHu4oTtrdOtXElMTNN+VQMkaucX366m+v6yKhK0CABVIsvYeVBjKAU/Wk+HJd821um0tlfkMEBCNAApLBJdk=</Modulus><Exponent>AQAB</Exponent></RSAKeyValue>";
	}
}
