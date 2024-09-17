using System;

namespace RxjhServer
{
	// Token: 0x020000FB RID: 251
	public class X_Cong_Kich_Xac_Nhan_Loai
	{
		// Token: 0x170004EF RID: 1263
		// (get) Token: 0x060014D9 RID: 5337 RVA: 0x001EB024 File Offset: 0x001E9224
		// (set) Token: 0x060014DA RID: 5338 RVA: 0x00006E66 File Offset: 0x00005066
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

		// Token: 0x170004F0 RID: 1264
		// (get) Token: 0x060014DB RID: 5339 RVA: 0x001EB03C File Offset: 0x001E923C
		// (set) Token: 0x060014DC RID: 5340 RVA: 0x00006E70 File Offset: 0x00005070
		public int BiCongKichNhanVat_ID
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

		// Token: 0x170004F1 RID: 1265
		// (get) Token: 0x060014DD RID: 5341 RVA: 0x001EB054 File Offset: 0x001E9254
		// (set) Token: 0x060014DE RID: 5342 RVA: 0x00006E7A File Offset: 0x0000507A
		public int VoCong_ID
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

		// Token: 0x170004F2 RID: 1266
		// (get) Token: 0x060014DF RID: 5343 RVA: 0x001EB06C File Offset: 0x001E926C
		// (set) Token: 0x060014E0 RID: 5344 RVA: 0x00006E84 File Offset: 0x00005084
		public bool CongKichTrangThai
		{
			get
			{
				return this.bool_0;
			}
			set
			{
				this.bool_0 = value;
			}
		}

		// Token: 0x170004F3 RID: 1267
		// (get) Token: 0x060014E1 RID: 5345 RVA: 0x001EB084 File Offset: 0x001E9284
		// (set) Token: 0x060014E2 RID: 5346 RVA: 0x00006E8E File Offset: 0x0000508E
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

		// Token: 0x170004F4 RID: 1268
		// (get) Token: 0x060014E3 RID: 5347 RVA: 0x001EB09C File Offset: 0x001E929C
		// (set) Token: 0x060014E4 RID: 5348 RVA: 0x00006E98 File Offset: 0x00005098
		public DateTime ThoiGianTanCong
		{
			get
			{
				return this.dateTime_0;
			}
			set
			{
				this.dateTime_0 = value;
			}
		}

		// Token: 0x170004F5 RID: 1269
		// (get) Token: 0x060014E5 RID: 5349 RVA: 0x001EB0B4 File Offset: 0x001E92B4
		// (set) Token: 0x060014E6 RID: 5350 RVA: 0x00006EA2 File Offset: 0x000050A2
		public int CongKichKhoangCach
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

		// Token: 0x060014E7 RID: 5351 RVA: 0x001EB0CC File Offset: 0x001E92CC
		public X_Cong_Kich_Xac_Nhan_Loai()
		{
			this.NhanVat_ID = 0;
			this.BiCongKichNhanVat_ID = 0;
			this.VoCong_ID = 0;
			this.CongKichTrangThai = false;
			this.CongKichLoaiHinh = 0;
			this.CongKichKhoangCach = 0;
			this.ThoiGianTanCong = DateTime.Now;
		}

		// Token: 0x060014E8 RID: 5352 RVA: 0x001EB120 File Offset: 0x001E9320
		public void KhoiTao(int int_5, int int_6, int int_7, int int_8, int int_9)
		{
			this.NhanVat_ID = int_5;
			this.BiCongKichNhanVat_ID = int_6;
			this.VoCong_ID = int_7;
			this.CongKichLoaiHinh = int_8;
			this.CongKichKhoangCach = int_9;
			this.ThoiGianTanCong = DateTime.Now;
			this.CongKichTrangThai = true;
		}

		// Token: 0x040010FE RID: 4350
		private int int_0;

		// Token: 0x040010FF RID: 4351
		private int int_1;

		// Token: 0x04001100 RID: 4352
		private int int_2;

		// Token: 0x04001101 RID: 4353
		private bool bool_0;

		// Token: 0x04001102 RID: 4354
		private int int_3;

		// Token: 0x04001103 RID: 4355
		private DateTime dateTime_0;

		// Token: 0x04001104 RID: 4356
		private int int_4;
	}
}
