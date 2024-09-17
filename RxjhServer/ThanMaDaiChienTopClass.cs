using System;

namespace RxjhServer
{
	// Token: 0x020000C2 RID: 194
	public class ThanMaDaiChienTopClass
	{
		// Token: 0x060011E6 RID: 4582 RVA: 0x001B44B8 File Offset: 0x001B26B8
		public static int Get_DiemSatThuongTru(int SatThuongTru)
		{
			bool flag = World.TMDC_QuyDoiSatThuongTru != 0;
			int num;
			if (flag)
			{
				num = SatThuongTru / World.TMDC_QuyDoiSatThuongTru;
			}
			else
			{
				num = 0;
			}
			return num;
		}

		// Token: 0x04000B89 RID: 2953
		public string TenNhanVat;

		// Token: 0x04000B8A RID: 2954
		public string BangPhai;

		// Token: 0x04000B8B RID: 2955
		public string TheLuc;

		// Token: 0x04000B8C RID: 2956
		public int DangCap;

		// Token: 0x04000B8D RID: 2957
		public int GietNguoiSoLuong;

		// Token: 0x04000B8E RID: 2958
		public int TuVongSoLuong;

		// Token: 0x04000B8F RID: 2959
		public int NgheNghiep;

		// Token: 0x04000B90 RID: 2960
		public int NPC_DiemSo;

		// Token: 0x04000B91 RID: 2961
		public int Total_DiemSo;

		// Token: 0x04000B92 RID: 2962
		public string User_Mac;

		// Token: 0x04000B93 RID: 2963
		public string User_IP;

		// Token: 0x04000B94 RID: 2964
		public Players NguoiChoi;

		// Token: 0x04000B95 RID: 2965
		public int DiemSo;

		// Token: 0x04000B96 RID: 2966
		public int Team;

		// Token: 0x04000B97 RID: 2967
		public int DiemSatThuongTru;

		// Token: 0x04000B98 RID: 2968
		public int SatThuongTru;
	}
}
