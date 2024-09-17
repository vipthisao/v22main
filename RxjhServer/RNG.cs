using System;
using System.Security.Cryptography;

namespace RxjhServer
{
	// Token: 0x020000B1 RID: 177
	public static class RNG
	{
		// Token: 0x0600110B RID: 4363 RVA: 0x001AB66C File Offset: 0x001A986C
		public static int Next()
		{
			RNG.rngcryptoServiceProvider_0.GetBytes(RNG.rb);
			int num = Buffer.ToInt32(RNG.rb, 0);
			bool flag = num < 0;
			if (flag)
			{
				num = -num;
			}
			return num;
		}

		// Token: 0x0600110C RID: 4364 RVA: 0x001AB6A8 File Offset: 0x001A98A8
		public static int Next(int int_0)
		{
			RNG.rngcryptoServiceProvider_0.GetBytes(RNG.rb);
			int num = Buffer.ToInt32(RNG.rb, 0) % (int_0 + 1);
			bool flag = num < 0;
			if (flag)
			{
				num = -num;
			}
			return num;
		}

		// Token: 0x0600110D RID: 4365 RVA: 0x001AB6E8 File Offset: 0x001A98E8
		public static int Next(int int_0, int int_1)
		{
			return RNG.Next(int_1 - int_0) + int_0;
		}

		// Token: 0x04000AB0 RID: 2736
		private static RNGCryptoServiceProvider rngcryptoServiceProvider_0 = new RNGCryptoServiceProvider();

		// Token: 0x04000AB1 RID: 2737
		private static byte[] rb = new byte[4];
	}
}
