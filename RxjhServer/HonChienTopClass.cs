using System;

namespace RxjhServer
{
	// Token: 0x02000070 RID: 112
	public class HonChienTopClass
	{
		// Token: 0x060006A1 RID: 1697 RVA: 0x0004D89C File Offset: 0x0004BA9C
		public static int Set_Total_DiemSo(int HonChien_Player_PkPoint, int HonChien_Player_SafePoint)
		{
			return (int)((double)HonChien_Player_PkPoint * (double)HonChien_Player_SafePoint / 100.0);
		}

		// Token: 0x040004A4 RID: 1188
		public string TenNhanVat;

		// Token: 0x040004A5 RID: 1189
		public int Total_DiemSo;

		// Token: 0x040004A6 RID: 1190
		public int HonChien_Player_PkPoint;

		// Token: 0x040004A7 RID: 1191
		public int HonChien_Player_SafePoint;

		// Token: 0x040004A8 RID: 1192
		public Players HonChienPlayer;
	}
}
