using System;

namespace RxjhServer
{
	// Token: 0x0200011B RID: 283
	public class X_Quan_Cong_Kich_Loai
	{
		// Token: 0x1700067E RID: 1662
		// (get) Token: 0x06001856 RID: 6230 RVA: 0x001F1EC4 File Offset: 0x001F00C4
		// (set) Token: 0x06001857 RID: 6231 RVA: 0x00007EC5 File Offset: 0x000060C5
		public int NhanVat_ID
		{
			get
			{
				return this.int_0;
			}
			set
			{
				this.int_0 = value;
			}
		}

		// Token: 0x1700067F RID: 1663
		// (get) Token: 0x06001858 RID: 6232 RVA: 0x001F1EDC File Offset: 0x001F00DC
		// (set) Token: 0x06001859 RID: 6233 RVA: 0x00007ECF File Offset: 0x000060CF
		public int VoCong_ID
		{
			get
			{
				return this.int_1;
			}
			set
			{
				this.int_1 = value;
			}
		}

		// Token: 0x17000680 RID: 1664
		// (get) Token: 0x0600185A RID: 6234 RVA: 0x001F1EF4 File Offset: 0x001F00F4
		// (set) Token: 0x0600185B RID: 6235 RVA: 0x00007ED9 File Offset: 0x000060D9
		public int CongKichLuc
		{
			get
			{
				return this.int_2;
			}
			set
			{
				this.int_2 = value;
			}
		}

		// Token: 0x17000681 RID: 1665
		// (get) Token: 0x0600185C RID: 6236 RVA: 0x001F1F0C File Offset: 0x001F010C
		// (set) Token: 0x0600185D RID: 6237 RVA: 0x00007EE3 File Offset: 0x000060E3
		public int CongKichLoaiHinh
		{
			get
			{
				return this.int_3;
			}
			set
			{
				this.int_3 = value;
			}
		}

		// Token: 0x17000682 RID: 1666
		// (get) Token: 0x0600185E RID: 6238 RVA: 0x001F1F24 File Offset: 0x001F0124
		// (set) Token: 0x0600185F RID: 6239 RVA: 0x00007EED File Offset: 0x000060ED
		public int TongSoLuongHP
		{
			get
			{
				return this.int_4;
			}
			set
			{
				this.int_4 = value;
			}
		}

		// Token: 0x06001860 RID: 6240 RVA: 0x00007EF7 File Offset: 0x000060F7
		public X_Quan_Cong_Kich_Loai(int int_5, int int_6, int int_7, int int_8)
		{
			this.NhanVat_ID = int_5;
			this.VoCong_ID = int_6;
			this.CongKichLuc = int_7;
			this.CongKichLoaiHinh = int_8;
		}

		// Token: 0x040012DA RID: 4826
		public int SoLuongHPConDuLai;

		// Token: 0x040012DB RID: 4827
		private int int_0;

		// Token: 0x040012DC RID: 4828
		private int int_1;

		// Token: 0x040012DD RID: 4829
		private int int_2;

		// Token: 0x040012DE RID: 4830
		private int int_3;

		// Token: 0x040012DF RID: 4831
		private int int_4;
	}
}
