using System;
using System.Collections.Generic;

namespace RxjhServer
{
	// Token: 0x02000067 RID: 103
	public class GiftCodeRewardsClass
	{
		// Token: 0x060005F2 RID: 1522 RVA: 0x00049B50 File Offset: 0x00047D50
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

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x060005F3 RID: 1523 RVA: 0x00049C9C File Offset: 0x00047E9C
		// (set) Token: 0x060005F4 RID: 1524 RVA: 0x00003E47 File Offset: 0x00002047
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

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x060005F5 RID: 1525 RVA: 0x00049CB4 File Offset: 0x00047EB4
		// (set) Token: 0x060005F6 RID: 1526 RVA: 0x00003E51 File Offset: 0x00002051
		public int FLD_TYPE
		{
			get
			{
				return this._FLD_TYPE;
			}
			set
			{
				this._FLD_TYPE = value;
			}
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x060005F7 RID: 1527 RVA: 0x00049CCC File Offset: 0x00047ECC
		// (set) Token: 0x060005F8 RID: 1528 RVA: 0x00003E5B File Offset: 0x0000205B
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

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x060005F9 RID: 1529 RVA: 0x00049CE4 File Offset: 0x00047EE4
		// (set) Token: 0x060005FA RID: 1530 RVA: 0x00003E65 File Offset: 0x00002065
		public long FLD_GOLD
		{
			get
			{
				return this._FLD_GOLD;
			}
			set
			{
				this._FLD_GOLD = value;
			}
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x060005FB RID: 1531 RVA: 0x00049CFC File Offset: 0x00047EFC
		// (set) Token: 0x060005FC RID: 1532 RVA: 0x00003E6F File Offset: 0x0000206F
		public int FLD_WUXUN
		{
			get
			{
				return this._FLD_WUXUN;
			}
			set
			{
				this._FLD_WUXUN = value;
			}
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x060005FD RID: 1533 RVA: 0x00049D14 File Offset: 0x00047F14
		// (set) Token: 0x060005FE RID: 1534 RVA: 0x00003E79 File Offset: 0x00002079
		public int FLD_VOHOANG
		{
			get
			{
				return this._FLD_VOHOANG;
			}
			set
			{
				this._FLD_VOHOANG = value;
			}
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x060005FF RID: 1535 RVA: 0x00049D2C File Offset: 0x00047F2C
		// (set) Token: 0x06000600 RID: 1536 RVA: 0x00003E83 File Offset: 0x00002083
		public int FLD_CASH
		{
			get
			{
				return this._FLD_CASH;
			}
			set
			{
				this._FLD_CASH = value;
			}
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x06000601 RID: 1537 RVA: 0x00049D44 File Offset: 0x00047F44
		// (set) Token: 0x06000602 RID: 1538 RVA: 0x00003E8D File Offset: 0x0000208D
		public string FLD_ITEM
		{
			get
			{
				return this._FLD_ITEM;
			}
			set
			{
				this._FLD_ITEM = value;
			}
		}

		// Token: 0x04000452 RID: 1106
		private int _ID;

		// Token: 0x04000453 RID: 1107
		private string _FLD_NAME;

		// Token: 0x04000454 RID: 1108
		private int _FLD_TYPE;

		// Token: 0x04000455 RID: 1109
		private long _FLD_GOLD;

		// Token: 0x04000456 RID: 1110
		private int _FLD_WUXUN;

		// Token: 0x04000457 RID: 1111
		private int _FLD_VOHOANG;

		// Token: 0x04000458 RID: 1112
		private int _FLD_CASH;

		// Token: 0x04000459 RID: 1113
		private string _FLD_ITEM;
	}
}
