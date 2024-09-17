using System;
using System.Collections.Generic;

namespace RxjhServer
{
	// Token: 0x02000084 RID: 132
	public class MagicQigongClass
	{
		// Token: 0x060007FC RID: 2044 RVA: 0x00049B50 File Offset: 0x00047D50
		public static int GetMaGic0(string type)
		{
			List<int> list = new List<int>();
			int num = RNG.Next(0, 10000);
			bool flag = type == "shop";
			if (flag)
			{
				using (Dictionary<int, MagicQigongClass>.ValueCollection.Enumerator enumerator = World.List_MagicQigong.Values.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						MagicQigongClass magicQigongClass = enumerator.Current;
						bool flag2 = magicQigongClass.Shop_PP > num;
						if (flag2)
						{
							list.Add(magicQigongClass.FLD_MAGIC);
						}
					}
					goto IL_EC;
				}
			}
			bool flag3 = type == "drop";
			if (flag3)
			{
				foreach (MagicQigongClass magicQigongClass2 in World.List_MagicQigong.Values)
				{
					bool flag4 = magicQigongClass2.Drop_PP > num;
					if (flag4)
					{
						list.Add(magicQigongClass2.FLD_MAGIC);
					}
				}
			}
			IL_EC:
			bool flag5 = list.Count > 0;
			int num3;
			if (flag5)
			{
				int num2 = RNG.Next(0, list.Count);
				num3 = list[num2];
			}
			else
			{
				num3 = 0;
			}
			return num3;
		}

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x060007FD RID: 2045 RVA: 0x000536C4 File Offset: 0x000518C4
		// (set) Token: 0x060007FE RID: 2046 RVA: 0x00004651 File Offset: 0x00002851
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

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x060007FF RID: 2047 RVA: 0x000536DC File Offset: 0x000518DC
		// (set) Token: 0x06000800 RID: 2048 RVA: 0x0000465B File Offset: 0x0000285B
		public int FLD_MAGIC
		{
			get
			{
				return this._FLD_MAGIC;
			}
			set
			{
				this._FLD_MAGIC = value;
			}
		}

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x06000801 RID: 2049 RVA: 0x000536F4 File Offset: 0x000518F4
		// (set) Token: 0x06000802 RID: 2050 RVA: 0x00004665 File Offset: 0x00002865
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

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x06000803 RID: 2051 RVA: 0x0005370C File Offset: 0x0005190C
		// (set) Token: 0x06000804 RID: 2052 RVA: 0x0000466F File Offset: 0x0000286F
		public int Shop_PP
		{
			get
			{
				return this._Shop_PP;
			}
			set
			{
				this._Shop_PP = value;
			}
		}

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x06000805 RID: 2053 RVA: 0x00053724 File Offset: 0x00051924
		// (set) Token: 0x06000806 RID: 2054 RVA: 0x00004679 File Offset: 0x00002879
		public int Drop_PP
		{
			get
			{
				return this._Drop_PP;
			}
			set
			{
				this._Drop_PP = value;
			}
		}

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x06000807 RID: 2055 RVA: 0x0005373C File Offset: 0x0005193C
		// (set) Token: 0x06000808 RID: 2056 RVA: 0x00004683 File Offset: 0x00002883
		public string DungChung_QigongID
		{
			get
			{
				return this._DungChung_QigongID;
			}
			set
			{
				this._DungChung_QigongID = value;
			}
		}

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x06000809 RID: 2057 RVA: 0x00053754 File Offset: 0x00051954
		// (set) Token: 0x0600080A RID: 2058 RVA: 0x0000468D File Offset: 0x0000288D
		public int QigongID
		{
			get
			{
				return this._QigongID;
			}
			set
			{
				this._QigongID = value;
			}
		}

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x0600080B RID: 2059 RVA: 0x0005376C File Offset: 0x0005196C
		// (set) Token: 0x0600080C RID: 2060 RVA: 0x00004697 File Offset: 0x00002897
		public int DonVi
		{
			get
			{
				return this._DonVi;
			}
			set
			{
				this._DonVi = value;
			}
		}

		// Token: 0x0600080D RID: 2061 RVA: 0x00053784 File Offset: 0x00051984
		public static bool Check_KhiCongDungChung(int Pid, int AC_QigongId)
		{
			foreach (MagicQigongClass magicQigongClass in World.List_MagicQigong.Values)
			{
				bool flag = magicQigongClass.QigongID == Pid && magicQigongClass.DungChung_QigongID != "";
				if (flag)
				{
					string[] array = magicQigongClass.DungChung_QigongID.Split(new char[] { ',' });
					for (int i = 0; i < array.Length; i++)
					{
						bool flag2 = int.Parse(array[i]) == AC_QigongId;
						if (flag2)
						{
							return true;
						}
					}
				}
			}
			return false;
		}

		// Token: 0x0400057A RID: 1402
		private int _ID;

		// Token: 0x0400057B RID: 1403
		private int _FLD_MAGIC;

		// Token: 0x0400057C RID: 1404
		private string _FLD_NAME;

		// Token: 0x0400057D RID: 1405
		private int _Shop_PP;

		// Token: 0x0400057E RID: 1406
		private int _Drop_PP;

		// Token: 0x0400057F RID: 1407
		private string _DungChung_QigongID;

		// Token: 0x04000580 RID: 1408
		private int _QigongID;

		// Token: 0x04000581 RID: 1409
		private int _DonVi;
	}
}
