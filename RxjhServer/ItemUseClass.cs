using System;

namespace RxjhServer
{
	// Token: 0x02000078 RID: 120
	public class ItemUseClass
	{
		// Token: 0x17000179 RID: 377
		// (get) Token: 0x0600071D RID: 1821 RVA: 0x00050158 File Offset: 0x0004E358
		// (set) Token: 0x0600071E RID: 1822 RVA: 0x0000434B File Offset: 0x0000254B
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

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x0600071F RID: 1823 RVA: 0x00050170 File Offset: 0x0004E370
		// (set) Token: 0x06000720 RID: 1824 RVA: 0x00004355 File Offset: 0x00002555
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

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x06000721 RID: 1825 RVA: 0x00050188 File Offset: 0x0004E388
		// (set) Token: 0x06000722 RID: 1826 RVA: 0x0000435F File Offset: 0x0000255F
		public int FLD_Level
		{
			get
			{
				return this._FLD_Level;
			}
			set
			{
				this._FLD_Level = value;
			}
		}

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x06000723 RID: 1827 RVA: 0x000501A0 File Offset: 0x0004E3A0
		// (set) Token: 0x06000724 RID: 1828 RVA: 0x00004369 File Offset: 0x00002569
		public string FLD_Name
		{
			get
			{
				return this._FLD_Name;
			}
			set
			{
				this._FLD_Name = value;
			}
		}

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x06000725 RID: 1829 RVA: 0x000501B8 File Offset: 0x0004E3B8
		// (set) Token: 0x06000726 RID: 1830 RVA: 0x00004373 File Offset: 0x00002573
		public int FLD_PhucHoiHP
		{
			get
			{
				return this._FLD_PhucHoiHP;
			}
			set
			{
				this._FLD_PhucHoiHP = value;
			}
		}

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x06000727 RID: 1831 RVA: 0x000501D0 File Offset: 0x0004E3D0
		// (set) Token: 0x06000728 RID: 1832 RVA: 0x0000437D File Offset: 0x0000257D
		public int FLD_PhucHoiMP
		{
			get
			{
				return this._FLD_PhucHoiMP;
			}
			set
			{
				this._FLD_PhucHoiMP = value;
			}
		}

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x06000729 RID: 1833 RVA: 0x000501E8 File Offset: 0x0004E3E8
		// (set) Token: 0x0600072A RID: 1834 RVA: 0x00004387 File Offset: 0x00002587
		public int FLD_TangThemExp
		{
			get
			{
				return this._FLD_TangThemExp;
			}
			set
			{
				this._FLD_TangThemExp = value;
			}
		}

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x0600072B RID: 1835 RVA: 0x00050200 File Offset: 0x0004E400
		// (set) Token: 0x0600072C RID: 1836 RVA: 0x00004391 File Offset: 0x00002591
		public int FLD_TangThemKyNang
		{
			get
			{
				return this._FLD_TangThemKyNang;
			}
			set
			{
				this._FLD_TangThemKyNang = value;
			}
		}

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x0600072D RID: 1837 RVA: 0x00050218 File Offset: 0x0004E418
		// (set) Token: 0x0600072E RID: 1838 RVA: 0x0000439B File Offset: 0x0000259B
		public int FLD_TangDiemHocSkillTT
		{
			get
			{
				return this._FLD_TangDiemHocSkillTT;
			}
			set
			{
				this._FLD_TangDiemHocSkillTT = value;
			}
		}

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x0600072F RID: 1839 RVA: 0x00050230 File Offset: 0x0004E430
		// (set) Token: 0x06000730 RID: 1840 RVA: 0x000043A5 File Offset: 0x000025A5
		public int FLD_TangDiemThanLucTN
		{
			get
			{
				return this._FLD_TangDiemThanLucTN;
			}
			set
			{
				this._FLD_TangDiemThanLucTN = value;
			}
		}

		// Token: 0x06000731 RID: 1841 RVA: 0x00050248 File Offset: 0x0004E448
		public static ItemUseClass GetItemUseByPid(int pid)
		{
			foreach (ItemUseClass itemUseClass in World.List_ItemUseClass.Values)
			{
				bool flag = itemUseClass.FLD_PID == pid;
				if (flag)
				{
					return itemUseClass;
				}
			}
			return null;
		}

		// Token: 0x0400053C RID: 1340
		private int _ID;

		// Token: 0x0400053D RID: 1341
		private int _FLD_PID;

		// Token: 0x0400053E RID: 1342
		private int _FLD_Level;

		// Token: 0x0400053F RID: 1343
		private string _FLD_Name;

		// Token: 0x04000540 RID: 1344
		private int _FLD_PhucHoiHP;

		// Token: 0x04000541 RID: 1345
		private int _FLD_PhucHoiMP;

		// Token: 0x04000542 RID: 1346
		private int _FLD_TangThemExp;

		// Token: 0x04000543 RID: 1347
		private int _FLD_TangThemKyNang;

		// Token: 0x04000544 RID: 1348
		private int _FLD_TangDiemHocSkillTT;

		// Token: 0x04000545 RID: 1349
		private int _FLD_TangDiemThanLucTN;
	}
}
