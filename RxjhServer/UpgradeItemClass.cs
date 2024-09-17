using System;

namespace RxjhServer
{
	// Token: 0x020000D4 RID: 212
	public class UpgradeItemClass
	{
		// Token: 0x170004A7 RID: 1191
		// (get) Token: 0x060012F3 RID: 4851 RVA: 0x001B6C90 File Offset: 0x001B4E90
		// (set) Token: 0x060012F4 RID: 4852 RVA: 0x0000690C File Offset: 0x00004B0C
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

		// Token: 0x170004A8 RID: 1192
		// (get) Token: 0x060012F5 RID: 4853 RVA: 0x001B6CA8 File Offset: 0x001B4EA8
		// (set) Token: 0x060012F6 RID: 4854 RVA: 0x00006916 File Offset: 0x00004B16
		public int ItemID
		{
			get
			{
				return this._ItemID;
			}
			set
			{
				this._ItemID = value;
			}
		}

		// Token: 0x170004A9 RID: 1193
		// (get) Token: 0x060012F7 RID: 4855 RVA: 0x001B6CC0 File Offset: 0x001B4EC0
		// (set) Token: 0x060012F8 RID: 4856 RVA: 0x00006920 File Offset: 0x00004B20
		public int ItemLevel
		{
			get
			{
				return this._ItemLevel;
			}
			set
			{
				this._ItemLevel = value;
			}
		}

		// Token: 0x170004AA RID: 1194
		// (get) Token: 0x060012F9 RID: 4857 RVA: 0x001B6CD8 File Offset: 0x001B4ED8
		// (set) Token: 0x060012FA RID: 4858 RVA: 0x0000692A File Offset: 0x00004B2A
		public int ItemType
		{
			get
			{
				return this._ItemType;
			}
			set
			{
				this._ItemType = value;
			}
		}

		// Token: 0x170004AB RID: 1195
		// (get) Token: 0x060012FB RID: 4859 RVA: 0x001B6CF0 File Offset: 0x001B4EF0
		// (set) Token: 0x060012FC RID: 4860 RVA: 0x00006934 File Offset: 0x00004B34
		public int Upgrade_PP
		{
			get
			{
				return this._Upgrade_PP;
			}
			set
			{
				this._Upgrade_PP = value;
			}
		}

		// Token: 0x170004AC RID: 1196
		// (get) Token: 0x060012FD RID: 4861 RVA: 0x001B6D08 File Offset: 0x001B4F08
		// (set) Token: 0x060012FE RID: 4862 RVA: 0x0000693E File Offset: 0x00004B3E
		public string ItemName
		{
			get
			{
				return this._ItemName;
			}
			set
			{
				this._ItemName = value;
			}
		}

		// Token: 0x170004AD RID: 1197
		// (get) Token: 0x060012FF RID: 4863 RVA: 0x001B6D20 File Offset: 0x001B4F20
		// (set) Token: 0x06001300 RID: 4864 RVA: 0x00006948 File Offset: 0x00004B48
		public int NguyenLieu_ID
		{
			get
			{
				return this._NguyenLieu_ID;
			}
			set
			{
				this._NguyenLieu_ID = value;
			}
		}

		// Token: 0x170004AE RID: 1198
		// (get) Token: 0x06001301 RID: 4865 RVA: 0x001B6D38 File Offset: 0x001B4F38
		// (set) Token: 0x06001302 RID: 4866 RVA: 0x00006952 File Offset: 0x00004B52
		public int GiamCuongHoa
		{
			get
			{
				return this._GiamCuongHoa;
			}
			set
			{
				this._GiamCuongHoa = value;
			}
		}

		// Token: 0x170004AF RID: 1199
		// (get) Token: 0x06001303 RID: 4867 RVA: 0x001B6D50 File Offset: 0x001B4F50
		// (set) Token: 0x06001304 RID: 4868 RVA: 0x0000695C File Offset: 0x00004B5C
		public int YeuCauCuongHoa
		{
			get
			{
				return this._YeuCauCuongHoa;
			}
			set
			{
				this._YeuCauCuongHoa = value;
			}
		}

		// Token: 0x06001305 RID: 4869 RVA: 0x001B6D68 File Offset: 0x001B4F68
		public static UpgradeItemClass GetUpgradeItem(int PID)
		{
			UpgradeItemClass upgradeItemClass;
			bool flag = World.List_UpgradeItem.TryGetValue(PID, out upgradeItemClass);
			UpgradeItemClass upgradeItemClass2;
			if (flag)
			{
				upgradeItemClass2 = upgradeItemClass;
			}
			else
			{
				upgradeItemClass2 = null;
			}
			return upgradeItemClass2;
		}

		// Token: 0x04000C19 RID: 3097
		private int _ID;

		// Token: 0x04000C1A RID: 3098
		private int _ItemID;

		// Token: 0x04000C1B RID: 3099
		private string _ItemName;

		// Token: 0x04000C1C RID: 3100
		private int _ItemLevel;

		// Token: 0x04000C1D RID: 3101
		private int _ItemType;

		// Token: 0x04000C1E RID: 3102
		private int _Upgrade_PP;

		// Token: 0x04000C1F RID: 3103
		private int _NguyenLieu_ID;

		// Token: 0x04000C20 RID: 3104
		private int _GiamCuongHoa;

		// Token: 0x04000C21 RID: 3105
		private int _YeuCauCuongHoa;
	}
}
