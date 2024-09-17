using System;
using System.Collections.Generic;

namespace RxjhServer
{
	// Token: 0x020000D6 RID: 214
	public class UpgradeStoneClass
	{
		// Token: 0x170004B8 RID: 1208
		// (get) Token: 0x06001319 RID: 4889 RVA: 0x001B6ED0 File Offset: 0x001B50D0
		// (set) Token: 0x0600131A RID: 4890 RVA: 0x000069B6 File Offset: 0x00004BB6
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

		// Token: 0x170004B9 RID: 1209
		// (get) Token: 0x0600131B RID: 4891 RVA: 0x001B6EE8 File Offset: 0x001B50E8
		// (set) Token: 0x0600131C RID: 4892 RVA: 0x000069C0 File Offset: 0x00004BC0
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

		// Token: 0x170004BA RID: 1210
		// (get) Token: 0x0600131D RID: 4893 RVA: 0x001B6F00 File Offset: 0x001B5100
		// (set) Token: 0x0600131E RID: 4894 RVA: 0x000069CA File Offset: 0x00004BCA
		public int FLD_StoneID
		{
			get
			{
				return this._FLD_StoneID;
			}
			set
			{
				this._FLD_StoneID = value;
			}
		}

		// Token: 0x170004BB RID: 1211
		// (get) Token: 0x0600131F RID: 4895 RVA: 0x001B6F18 File Offset: 0x001B5118
		// (set) Token: 0x06001320 RID: 4896 RVA: 0x000069D4 File Offset: 0x00004BD4
		public int FLD_MagicOld
		{
			get
			{
				return this._FLD_MagicOld;
			}
			set
			{
				this._FLD_MagicOld = value;
			}
		}

		// Token: 0x170004BC RID: 1212
		// (get) Token: 0x06001321 RID: 4897 RVA: 0x001B6F30 File Offset: 0x001B5130
		// (set) Token: 0x06001322 RID: 4898 RVA: 0x000069DE File Offset: 0x00004BDE
		public int FLD_PP
		{
			get
			{
				return this._FLD_PP;
			}
			set
			{
				this._FLD_PP = value;
			}
		}

		// Token: 0x170004BD RID: 1213
		// (get) Token: 0x06001323 RID: 4899 RVA: 0x001B6F48 File Offset: 0x001B5148
		// (set) Token: 0x06001324 RID: 4900 RVA: 0x000069E8 File Offset: 0x00004BE8
		public int FLD_NguyenLieu
		{
			get
			{
				return this._FLD_NguyenLieu;
			}
			set
			{
				this._FLD_NguyenLieu = value;
			}
		}

		// Token: 0x170004BE RID: 1214
		// (get) Token: 0x06001325 RID: 4901 RVA: 0x001B6F60 File Offset: 0x001B5160
		// (set) Token: 0x06001326 RID: 4902 RVA: 0x000069F2 File Offset: 0x00004BF2
		public int FLD_MagicNew
		{
			get
			{
				return this._FLD_MagicNew;
			}
			set
			{
				this._FLD_MagicNew = value;
			}
		}

		// Token: 0x06001327 RID: 4903 RVA: 0x001B6F78 File Offset: 0x001B5178
		public static bool CheckStoneID(int stoneid)
		{
			return World.List_UpgradeStone_StoneID.Contains(stoneid);
		}

		// Token: 0x06001328 RID: 4904 RVA: 0x001B6F98 File Offset: 0x001B5198
		public static bool CheckNguyenLieuID(int nguyenlieuid)
		{
			return World.List_UpgradeStone_NguyenLieuID.Contains(nguyenlieuid);
		}

		// Token: 0x06001329 RID: 4905 RVA: 0x001B6FB8 File Offset: 0x001B51B8
		public static UpgradeStoneClass GetUpgradeStoneValue(int stoneid, int nguyenlieuid, int magic)
		{
			List<UpgradeStoneClass> list = new List<UpgradeStoneClass>();
			foreach (UpgradeStoneClass upgradeStoneClass in World.List_UpgradeStone.Values)
			{
				bool flag = upgradeStoneClass.FLD_StoneID == stoneid && upgradeStoneClass.FLD_NguyenLieu == nguyenlieuid;
				if (flag)
				{
					list.Add(upgradeStoneClass);
				}
			}
			foreach (UpgradeStoneClass upgradeStoneClass2 in list)
			{
				bool flag2 = upgradeStoneClass2.FLD_MagicOld == magic;
				if (flag2)
				{
					return upgradeStoneClass2;
				}
			}
			return null;
		}

		// Token: 0x04000C2A RID: 3114
		private int _ID;

		// Token: 0x04000C2B RID: 3115
		private string _FLD_Name;

		// Token: 0x04000C2C RID: 3116
		private int _FLD_StoneID;

		// Token: 0x04000C2D RID: 3117
		private int _FLD_MagicOld;

		// Token: 0x04000C2E RID: 3118
		private int _FLD_MagicNew;

		// Token: 0x04000C2F RID: 3119
		private int _FLD_PP;

		// Token: 0x04000C30 RID: 3120
		private int _FLD_NguyenLieu;
	}
}
