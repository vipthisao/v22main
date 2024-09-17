using System;
using System.Collections.Generic;

namespace RxjhServer
{
	// Token: 0x02000039 RID: 57
	public class BossMapSettingsClass
	{
		// Token: 0x1700009C RID: 156
		// (get) Token: 0x06000322 RID: 802 RVA: 0x0001D46C File Offset: 0x0001B66C
		// (set) Token: 0x06000323 RID: 803 RVA: 0x00003269 File Offset: 0x00001469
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

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x06000324 RID: 804 RVA: 0x0001D484 File Offset: 0x0001B684
		// (set) Token: 0x06000325 RID: 805 RVA: 0x00003273 File Offset: 0x00001473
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

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x06000326 RID: 806 RVA: 0x0001D49C File Offset: 0x0001B69C
		// (set) Token: 0x06000327 RID: 807 RVA: 0x0000327D File Offset: 0x0000147D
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

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x06000328 RID: 808 RVA: 0x0001D4B4 File Offset: 0x0001B6B4
		// (set) Token: 0x06000329 RID: 809 RVA: 0x00003287 File Offset: 0x00001487
		public float FLD_X
		{
			get
			{
				return this._FLD_X;
			}
			set
			{
				this._FLD_X = value;
			}
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x0600032A RID: 810 RVA: 0x0001D4CC File Offset: 0x0001B6CC
		// (set) Token: 0x0600032B RID: 811 RVA: 0x00003291 File Offset: 0x00001491
		public float FLD_Y
		{
			get
			{
				return this._FLD_Y;
			}
			set
			{
				this._FLD_Y = value;
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x0600032C RID: 812 RVA: 0x0001D4E4 File Offset: 0x0001B6E4
		// (set) Token: 0x0600032D RID: 813 RVA: 0x0000329B File Offset: 0x0000149B
		public int FLD_MAP
		{
			get
			{
				return this._FLD_MAP;
			}
			set
			{
				this._FLD_MAP = value;
			}
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x0600032E RID: 814 RVA: 0x0001D4FC File Offset: 0x0001B6FC
		// (set) Token: 0x0600032F RID: 815 RVA: 0x000032A5 File Offset: 0x000014A5
		public int FLD_Amount
		{
			get
			{
				return this._FLD_Amount;
			}
			set
			{
				this._FLD_Amount = value;
			}
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x06000330 RID: 816 RVA: 0x0001D514 File Offset: 0x0001B714
		// (set) Token: 0x06000331 RID: 817 RVA: 0x000032AF File Offset: 0x000014AF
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

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x06000332 RID: 818 RVA: 0x0001D52C File Offset: 0x0001B72C
		// (set) Token: 0x06000333 RID: 819 RVA: 0x000032B9 File Offset: 0x000014B9
		public string FLD_Time
		{
			get
			{
				return this._FLD_Time;
			}
			set
			{
				this._FLD_Time = value;
			}
		}

		// Token: 0x06000334 RID: 820 RVA: 0x0001D544 File Offset: 0x0001B744
		public static List<BossMapSettingsClass> GetBossMapByTime(string time, int amount)
		{
			List<BossMapSettingsClass> list = new List<BossMapSettingsClass>();
			List<BossMapSettingsClass> list2 = new List<BossMapSettingsClass>();
			foreach (BossMapSettingsClass bossMapSettingsClass in World.List_BossMapSettings.Values)
			{
				bool flag = bossMapSettingsClass.FLD_Time == time;
				if (flag)
				{
					list.Add(bossMapSettingsClass);
				}
			}
			bool flag2 = list != null;
			List<BossMapSettingsClass> list3;
			if (flag2)
			{
				for (int i = 0; i < amount; i++)
				{
					bool flag3 = list.Count > 0;
					if (flag3)
					{
						int num = new Random(World.GetRandomSeed()).Next(0, list.Count);
						list2.Add(list[num]);
						list.Remove(list[num]);
					}
				}
				list3 = list2;
			}
			else
			{
				list3 = null;
			}
			return list3;
		}

		// Token: 0x04000153 RID: 339
		private int _ID;

		// Token: 0x04000154 RID: 340
		private int _FLD_BossID;

		// Token: 0x04000155 RID: 341
		private string _FLD_BossName;

		// Token: 0x04000156 RID: 342
		private float _FLD_X;

		// Token: 0x04000157 RID: 343
		private float _FLD_Y;

		// Token: 0x04000158 RID: 344
		private int _FLD_MAP;

		// Token: 0x04000159 RID: 345
		private int _FLD_Amount;

		// Token: 0x0400015A RID: 346
		private int _FLD_TYPE;

		// Token: 0x0400015B RID: 347
		private string _FLD_Time;
	}
}
