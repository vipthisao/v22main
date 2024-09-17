using System;

namespace RxjhServer
{
	// Token: 0x02000033 RID: 51
	public class AuctionSettingsClass
	{
		// Token: 0x17000073 RID: 115
		// (get) Token: 0x06000273 RID: 627 RVA: 0x00016FF8 File Offset: 0x000151F8
		// (set) Token: 0x06000274 RID: 628 RVA: 0x0000305B File Offset: 0x0000125B
		public int ID
		{
			get
			{
				return this._ID;
			}
			set
			{
				this._ID = value;
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x06000275 RID: 629 RVA: 0x00017010 File Offset: 0x00015210
		// (set) Token: 0x06000276 RID: 630 RVA: 0x00003065 File Offset: 0x00001265
		public string FLD_MaSanPham
		{
			get
			{
				return this._FLD_MaSanPham;
			}
			set
			{
				this._FLD_MaSanPham = value;
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x06000277 RID: 631 RVA: 0x00017028 File Offset: 0x00015228
		// (set) Token: 0x06000278 RID: 632 RVA: 0x0000306F File Offset: 0x0000126F
		public int FLD_PID
		{
			get
			{
				return this._FLD_PID;
			}
			set
			{
				this._FLD_PID = value;
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x06000279 RID: 633 RVA: 0x00017040 File Offset: 0x00015240
		// (set) Token: 0x0600027A RID: 634 RVA: 0x00003079 File Offset: 0x00001279
		public string FLD_NAME
		{
			get
			{
				return this._FLD_NAME;
			}
			set
			{
				this._FLD_NAME = value;
			}
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x0600027B RID: 635 RVA: 0x00017058 File Offset: 0x00015258
		// (set) Token: 0x0600027C RID: 636 RVA: 0x00003083 File Offset: 0x00001283
		public string FLD_DES
		{
			get
			{
				return this._FLD_DES;
			}
			set
			{
				this._FLD_DES = value;
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x0600027D RID: 637 RVA: 0x00017070 File Offset: 0x00015270
		// (set) Token: 0x0600027E RID: 638 RVA: 0x0000308D File Offset: 0x0000128D
		public int FLD_SoLuong
		{
			get
			{
				return this._FLD_SoLuong;
			}
			set
			{
				this._FLD_SoLuong = value;
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x0600027F RID: 639 RVA: 0x00017088 File Offset: 0x00015288
		// (set) Token: 0x06000280 RID: 640 RVA: 0x00003097 File Offset: 0x00001297
		public DateTime FLD_ThoiGian_Start
		{
			get
			{
				return this._FLD_ThoiGian_Start;
			}
			set
			{
				this._FLD_ThoiGian_Start = value;
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x06000281 RID: 641 RVA: 0x000170A0 File Offset: 0x000152A0
		// (set) Token: 0x06000282 RID: 642 RVA: 0x000030A1 File Offset: 0x000012A1
		public DateTime FLD_ThoiGian_End
		{
			get
			{
				return this._FLD_ThoiGian_End;
			}
			set
			{
				this._FLD_ThoiGian_End = value;
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000283 RID: 643 RVA: 0x000170B8 File Offset: 0x000152B8
		// (set) Token: 0x06000284 RID: 644 RVA: 0x000030AB File Offset: 0x000012AB
		public int FLD_GiaKhoiDiem
		{
			get
			{
				return this._FLD_GiaKhoiDiem;
			}
			set
			{
				this._FLD_GiaKhoiDiem = value;
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000285 RID: 645 RVA: 0x000170D0 File Offset: 0x000152D0
		// (set) Token: 0x06000286 RID: 646 RVA: 0x000030B5 File Offset: 0x000012B5
		public int FLD_BuocGiaToiThieu
		{
			get
			{
				return this._FLD_BuocGiaToiThieu;
			}
			set
			{
				this._FLD_BuocGiaToiThieu = value;
			}
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x06000287 RID: 647 RVA: 0x000170E8 File Offset: 0x000152E8
		// (set) Token: 0x06000288 RID: 648 RVA: 0x000030BF File Offset: 0x000012BF
		public int FLD_STATUS
		{
			get
			{
				return this._FLD_STATUS;
			}
			set
			{
				this._FLD_STATUS = value;
			}
		}

		// Token: 0x06000289 RID: 649 RVA: 0x00017100 File Offset: 0x00015300
		public static AuctionSettingsClass GetValueByCode(string code)
		{
			foreach (AuctionSettingsClass auctionSettingsClass in World.List_DauGia.Values)
			{
				bool flag = auctionSettingsClass.FLD_MaSanPham == code;
				if (flag)
				{
					return auctionSettingsClass;
				}
			}
			return null;
		}

		// Token: 0x04000107 RID: 263
		private int _ID;

		// Token: 0x04000108 RID: 264
		private string _FLD_MaSanPham;

		// Token: 0x04000109 RID: 265
		private int _FLD_PID;

		// Token: 0x0400010A RID: 266
		private string _FLD_NAME;

		// Token: 0x0400010B RID: 267
		private string _FLD_DES;

		// Token: 0x0400010C RID: 268
		private int _FLD_SoLuong;

		// Token: 0x0400010D RID: 269
		private DateTime _FLD_ThoiGian_Start;

		// Token: 0x0400010E RID: 270
		private DateTime _FLD_ThoiGian_End;

		// Token: 0x0400010F RID: 271
		private int _FLD_GiaKhoiDiem;

		// Token: 0x04000110 RID: 272
		private int _FLD_BuocGiaToiThieu;

		// Token: 0x04000111 RID: 273
		private int _FLD_STATUS;
	}
}
