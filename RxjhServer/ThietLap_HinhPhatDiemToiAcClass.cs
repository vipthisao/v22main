using System;

namespace RxjhServer
{
	// Token: 0x020000C5 RID: 197
	public class ThietLap_HinhPhatDiemToiAcClass
	{
		// Token: 0x1700046F RID: 1135
		// (get) Token: 0x0600123D RID: 4669 RVA: 0x001B4B28 File Offset: 0x001B2D28
		// (set) Token: 0x0600123E RID: 4670 RVA: 0x00006570 File Offset: 0x00004770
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

		// Token: 0x17000470 RID: 1136
		// (get) Token: 0x0600123F RID: 4671 RVA: 0x001B4B40 File Offset: 0x001B2D40
		// (set) Token: 0x06001240 RID: 4672 RVA: 0x0000657A File Offset: 0x0000477A
		public int CapDo_ToiAc
		{
			get
			{
				return this._CapDo_ToiAc;
			}
			set
			{
				this._CapDo_ToiAc = value;
			}
		}

		// Token: 0x17000471 RID: 1137
		// (get) Token: 0x06001241 RID: 4673 RVA: 0x001B4B58 File Offset: 0x001B2D58
		// (set) Token: 0x06001242 RID: 4674 RVA: 0x00006584 File Offset: 0x00004784
		public int DiemSo_ToiAc
		{
			get
			{
				return this._DiemSo_ToiAc;
			}
			set
			{
				this._DiemSo_ToiAc = value;
			}
		}

		// Token: 0x17000472 RID: 1138
		// (get) Token: 0x06001243 RID: 4675 RVA: 0x001B4B70 File Offset: 0x001B2D70
		// (set) Token: 0x06001244 RID: 4676 RVA: 0x0000658E File Offset: 0x0000478E
		public int Giam_DropExp_Percent
		{
			get
			{
				return this._Giam_DropExp_Percent;
			}
			set
			{
				this._Giam_DropExp_Percent = value;
			}
		}

		// Token: 0x17000473 RID: 1139
		// (get) Token: 0x06001245 RID: 4677 RVA: 0x001B4B88 File Offset: 0x001B2D88
		// (set) Token: 0x06001246 RID: 4678 RVA: 0x00006598 File Offset: 0x00004798
		public int Giam_DropGold_Percent
		{
			get
			{
				return this._Giam_DropGold_Percent;
			}
			set
			{
				this._Giam_DropGold_Percent = value;
			}
		}

		// Token: 0x17000474 RID: 1140
		// (get) Token: 0x06001247 RID: 4679 RVA: 0x001B4BA0 File Offset: 0x001B2DA0
		// (set) Token: 0x06001248 RID: 4680 RVA: 0x000065A2 File Offset: 0x000047A2
		public int Giam_SellGold_Percent
		{
			get
			{
				return this._Giam_SellGold_Percent;
			}
			set
			{
				this._Giam_SellGold_Percent = value;
			}
		}

		// Token: 0x17000475 RID: 1141
		// (get) Token: 0x06001249 RID: 4681 RVA: 0x001B4BB8 File Offset: 0x001B2DB8
		// (set) Token: 0x0600124A RID: 4682 RVA: 0x000065AC File Offset: 0x000047AC
		public int Cam_NoiChuyen_VoiNPC
		{
			get
			{
				return this._Cam_NoiChuyen_VoiNPC;
			}
			set
			{
				this._Cam_NoiChuyen_VoiNPC = value;
			}
		}

		// Token: 0x17000476 RID: 1142
		// (get) Token: 0x0600124B RID: 4683 RVA: 0x001B4BD0 File Offset: 0x001B2DD0
		// (set) Token: 0x0600124C RID: 4684 RVA: 0x000065B6 File Offset: 0x000047B6
		public int Cam_VaoKenhNonPK
		{
			get
			{
				return this._Cam_VaoKenhNonPK;
			}
			set
			{
				this._Cam_VaoKenhNonPK = value;
			}
		}

		// Token: 0x17000477 RID: 1143
		// (get) Token: 0x0600124D RID: 4685 RVA: 0x001B4BE8 File Offset: 0x001B2DE8
		// (set) Token: 0x0600124E RID: 4686 RVA: 0x000065C0 File Offset: 0x000047C0
		public int TruyNaToanServer
		{
			get
			{
				return this._TruyNaToanServer;
			}
			set
			{
				this._TruyNaToanServer = value;
			}
		}

		// Token: 0x17000478 RID: 1144
		// (get) Token: 0x0600124F RID: 4687 RVA: 0x001B4C00 File Offset: 0x001B2E00
		// (set) Token: 0x06001250 RID: 4688 RVA: 0x000065CA File Offset: 0x000047CA
		public int Cam_BatPK
		{
			get
			{
				return this._Cam_BatPK;
			}
			set
			{
				this._Cam_BatPK = value;
			}
		}

		// Token: 0x06001251 RID: 4689 RVA: 0x001B4C18 File Offset: 0x001B2E18
		public static ThietLap_HinhPhatDiemToiAcClass GetHinhPhatDiemToiAc(int diemtoiac)
		{
			foreach (ThietLap_HinhPhatDiemToiAcClass thietLap_HinhPhatDiemToiAcClass in World.List_HinhPhatDiemToiAc.Values)
			{
				bool flag = diemtoiac <= thietLap_HinhPhatDiemToiAcClass.DiemSo_ToiAc;
				if (flag)
				{
					return thietLap_HinhPhatDiemToiAcClass;
				}
			}
			return null;
		}

		// Token: 0x04000BC0 RID: 3008
		private int _ID;

		// Token: 0x04000BC1 RID: 3009
		private int _CapDo_ToiAc;

		// Token: 0x04000BC2 RID: 3010
		private int _DiemSo_ToiAc;

		// Token: 0x04000BC3 RID: 3011
		private int _Giam_DropExp_Percent;

		// Token: 0x04000BC4 RID: 3012
		private int _Giam_DropGold_Percent;

		// Token: 0x04000BC5 RID: 3013
		private int _Giam_SellGold_Percent;

		// Token: 0x04000BC6 RID: 3014
		private int _Cam_NoiChuyen_VoiNPC;

		// Token: 0x04000BC7 RID: 3015
		private int _Cam_VaoKenhNonPK;

		// Token: 0x04000BC8 RID: 3016
		private int _TruyNaToanServer;

		// Token: 0x04000BC9 RID: 3017
		private int _Cam_BatPK;
	}
}
