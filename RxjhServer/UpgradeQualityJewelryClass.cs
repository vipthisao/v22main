using System;

namespace RxjhServer
{
	// Token: 0x020000D5 RID: 213
	public class UpgradeQualityJewelryClass
	{
		// Token: 0x170004B0 RID: 1200
		// (get) Token: 0x06001307 RID: 4871 RVA: 0x001B6D98 File Offset: 0x001B4F98
		// (set) Token: 0x06001308 RID: 4872 RVA: 0x00006966 File Offset: 0x00004B66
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

		// Token: 0x170004B1 RID: 1201
		// (get) Token: 0x06001309 RID: 4873 RVA: 0x001B6DB0 File Offset: 0x001B4FB0
		// (set) Token: 0x0600130A RID: 4874 RVA: 0x00006970 File Offset: 0x00004B70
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

		// Token: 0x170004B2 RID: 1202
		// (get) Token: 0x0600130B RID: 4875 RVA: 0x001B6DC8 File Offset: 0x001B4FC8
		// (set) Token: 0x0600130C RID: 4876 RVA: 0x0000697A File Offset: 0x00004B7A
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

		// Token: 0x170004B3 RID: 1203
		// (get) Token: 0x0600130D RID: 4877 RVA: 0x001B6DE0 File Offset: 0x001B4FE0
		// (set) Token: 0x0600130E RID: 4878 RVA: 0x00006984 File Offset: 0x00004B84
		public int FLD_Magic1
		{
			get
			{
				return this._FLD_Magic1;
			}
			set
			{
				this._FLD_Magic1 = value;
			}
		}

		// Token: 0x170004B4 RID: 1204
		// (get) Token: 0x0600130F RID: 4879 RVA: 0x001B6DF8 File Offset: 0x001B4FF8
		// (set) Token: 0x06001310 RID: 4880 RVA: 0x0000698E File Offset: 0x00004B8E
		public int FLD_Magic2
		{
			get
			{
				return this._FLD_Magic2;
			}
			set
			{
				this._FLD_Magic2 = value;
			}
		}

		// Token: 0x170004B5 RID: 1205
		// (get) Token: 0x06001311 RID: 4881 RVA: 0x001B6E10 File Offset: 0x001B5010
		// (set) Token: 0x06001312 RID: 4882 RVA: 0x00006998 File Offset: 0x00004B98
		public int FLD_Magic3
		{
			get
			{
				return this._FLD_Magic3;
			}
			set
			{
				this._FLD_Magic3 = value;
			}
		}

		// Token: 0x170004B6 RID: 1206
		// (get) Token: 0x06001313 RID: 4883 RVA: 0x001B6E28 File Offset: 0x001B5028
		// (set) Token: 0x06001314 RID: 4884 RVA: 0x000069A2 File Offset: 0x00004BA2
		public int FLD_Magic4
		{
			get
			{
				return this._FLD_Magic4;
			}
			set
			{
				this._FLD_Magic4 = value;
			}
		}

		// Token: 0x170004B7 RID: 1207
		// (get) Token: 0x06001315 RID: 4885 RVA: 0x001B6E40 File Offset: 0x001B5040
		// (set) Token: 0x06001316 RID: 4886 RVA: 0x000069AC File Offset: 0x00004BAC
		public int FLD_Quality
		{
			get
			{
				return this._FLD_Quality;
			}
			set
			{
				this._FLD_Quality = value;
			}
		}

		// Token: 0x06001317 RID: 4887 RVA: 0x001B6E58 File Offset: 0x001B5058
		public static UpgradeQualityJewelryClass GetItemOption(int pid, int quality)
		{
			foreach (UpgradeQualityJewelryClass upgradeQualityJewelryClass in World.ListUpQualityJewelry.Values)
			{
				bool flag = upgradeQualityJewelryClass.FLD_PID == pid && upgradeQualityJewelryClass.FLD_Quality == quality;
				if (flag)
				{
					return upgradeQualityJewelryClass;
				}
			}
			return null;
		}

		// Token: 0x04000C22 RID: 3106
		private int _ID;

		// Token: 0x04000C23 RID: 3107
		private int _FLD_PID;

		// Token: 0x04000C24 RID: 3108
		private string _FLD_NAME;

		// Token: 0x04000C25 RID: 3109
		private int _FLD_Magic1;

		// Token: 0x04000C26 RID: 3110
		private int _FLD_Magic2;

		// Token: 0x04000C27 RID: 3111
		private int _FLD_Magic3;

		// Token: 0x04000C28 RID: 3112
		private int _FLD_Magic4;

		// Token: 0x04000C29 RID: 3113
		private int _FLD_Quality;
	}
}
