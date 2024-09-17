using System;
using System.Collections.Generic;

namespace RxjhServer
{
	// Token: 0x020000BF RID: 191
	public class SummonBossClass
	{
		// Token: 0x17000442 RID: 1090
		// (get) Token: 0x060011CD RID: 4557 RVA: 0x001B2E14 File Offset: 0x001B1014
		// (set) Token: 0x060011CE RID: 4558 RVA: 0x00006383 File Offset: 0x00004583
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

		// Token: 0x17000443 RID: 1091
		// (get) Token: 0x060011CF RID: 4559 RVA: 0x001B2E2C File Offset: 0x001B102C
		// (set) Token: 0x060011D0 RID: 4560 RVA: 0x0000638D File Offset: 0x0000458D
		public int FLD_ITEM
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

		// Token: 0x17000444 RID: 1092
		// (get) Token: 0x060011D1 RID: 4561 RVA: 0x001B2E44 File Offset: 0x001B1044
		// (set) Token: 0x060011D2 RID: 4562 RVA: 0x00006397 File Offset: 0x00004597
		public string FLD_ITEMNAME
		{
			get
			{
				return this._FLD_ITEMNAME;
			}
			set
			{
				this._FLD_ITEMNAME = value;
			}
		}

		// Token: 0x17000445 RID: 1093
		// (get) Token: 0x060011D3 RID: 4563 RVA: 0x001B2E5C File Offset: 0x001B105C
		// (set) Token: 0x060011D4 RID: 4564 RVA: 0x000063A1 File Offset: 0x000045A1
		public int FLD_BossID
		{
			get
			{
				return this._FLD_BossID;
			}
			set
			{
				this._FLD_BossID = value;
			}
		}

		// Token: 0x17000446 RID: 1094
		// (get) Token: 0x060011D5 RID: 4565 RVA: 0x001B2E74 File Offset: 0x001B1074
		// (set) Token: 0x060011D6 RID: 4566 RVA: 0x000063AB File Offset: 0x000045AB
		public string FLD_BossName
		{
			get
			{
				return this._FLD_BossName;
			}
			set
			{
				this._FLD_BossName = value;
			}
		}

		// Token: 0x17000447 RID: 1095
		// (get) Token: 0x060011D7 RID: 4567 RVA: 0x001B2E8C File Offset: 0x001B108C
		// (set) Token: 0x060011D8 RID: 4568 RVA: 0x000063B5 File Offset: 0x000045B5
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

		// Token: 0x060011D9 RID: 4569 RVA: 0x001B2EA4 File Offset: 0x001B10A4
		public static int Get_BossID(int itemid)
		{
			List<SummonBossClass> list = new List<SummonBossClass>();
			int num = new Random(World.GetRandomSeed()).Next(0, 1001);
			foreach (SummonBossClass summonBossClass in World.List_SummonBoss.Values)
			{
				bool flag = summonBossClass.FLD_ITEM == itemid && summonBossClass.FLD_PP > num;
				if (flag)
				{
					list.Add(summonBossClass);
				}
			}
			bool flag2 = list.Count > 0;
			int num3;
			if (flag2)
			{
				int num2 = new Random(World.GetRandomSeed()).Next(0, list.Count);
				num3 = list[num2].FLD_BossID;
			}
			else
			{
				num3 = 0;
			}
			return num3;
		}

		// Token: 0x04000B78 RID: 2936
		private int _ID;

		// Token: 0x04000B79 RID: 2937
		private int _FLD_ITEM;

		// Token: 0x04000B7A RID: 2938
		private string _FLD_ITEMNAME;

		// Token: 0x04000B7B RID: 2939
		private int _FLD_BossID;

		// Token: 0x04000B7C RID: 2940
		private string _FLD_BossName;

		// Token: 0x04000B7D RID: 2941
		private int _FLD_PP;
	}
}
