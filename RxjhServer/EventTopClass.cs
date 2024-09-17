using System;

namespace RxjhServer
{
	// Token: 0x02000052 RID: 82
	public class EventTopClass
	{
		// Token: 0x0600047D RID: 1149 RVA: 0x000260E8 File Offset: 0x000242E8
		public int Set_Total_DiemSo(int Giet, int Chet, int NPC_DiemSo)
		{
			double num = (double)(Giet - Chet) * 1.5;
			bool flag = num < 0.0;
			if (flag)
			{
				num = 0.0;
			}
			return (int)num;
		}

		// Token: 0x040001F0 RID: 496
		public string TenNhanVat;

		// Token: 0x040001F1 RID: 497
		public string BangPhai;

		// Token: 0x040001F2 RID: 498
		public string TheLuc;

		// Token: 0x040001F3 RID: 499
		public int DangCap;

		// Token: 0x040001F4 RID: 500
		public int GietNguoiSoLuong;

		// Token: 0x040001F5 RID: 501
		public int TuVongSoLuong;

		// Token: 0x040001F6 RID: 502
		public int NgheNghiep;

		// Token: 0x040001F7 RID: 503
		public int NPC_DiemSo;

		// Token: 0x040001F8 RID: 504
		public int Total_DiemSo;

		// Token: 0x040001F9 RID: 505
		public string User_Mac;

		// Token: 0x040001FA RID: 506
		public string User_IP;

		// Token: 0x040001FB RID: 507
		public Players NguoiChoi;
	}
}
