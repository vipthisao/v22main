using System;

namespace RxjhServer
{
	// Token: 0x02000098 RID: 152
	public class PHTD_SettingClass
	{
		// Token: 0x1700023D RID: 573
		// (get) Token: 0x0600099C RID: 2460 RVA: 0x00069848 File Offset: 0x00067A48
		// (set) Token: 0x0600099D RID: 2461 RVA: 0x00004C3C File Offset: 0x00002E3C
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

		// Token: 0x1700023E RID: 574
		// (get) Token: 0x0600099E RID: 2462 RVA: 0x00069860 File Offset: 0x00067A60
		// (set) Token: 0x0600099F RID: 2463 RVA: 0x00004C46 File Offset: 0x00002E46
		public int FLD_Round
		{
			get
			{
				return this._FLD_Round;
			}
			set
			{
				this._FLD_Round = value;
			}
		}

		// Token: 0x1700023F RID: 575
		// (get) Token: 0x060009A0 RID: 2464 RVA: 0x00069878 File Offset: 0x00067A78
		// (set) Token: 0x060009A1 RID: 2465 RVA: 0x00004C50 File Offset: 0x00002E50
		public int FLD_MonsterID
		{
			get
			{
				return this._FLD_MonsterID;
			}
			set
			{
				this._FLD_MonsterID = value;
			}
		}

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x060009A2 RID: 2466 RVA: 0x00069890 File Offset: 0x00067A90
		// (set) Token: 0x060009A3 RID: 2467 RVA: 0x00004C5A File Offset: 0x00002E5A
		public int FLD_MonsterAmount
		{
			get
			{
				return this._FLD_MonsterAmount;
			}
			set
			{
				this._FLD_MonsterAmount = value;
			}
		}

		// Token: 0x17000241 RID: 577
		// (get) Token: 0x060009A4 RID: 2468 RVA: 0x000698A8 File Offset: 0x00067AA8
		// (set) Token: 0x060009A5 RID: 2469 RVA: 0x00004C64 File Offset: 0x00002E64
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

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x060009A6 RID: 2470 RVA: 0x000698C0 File Offset: 0x00067AC0
		// (set) Token: 0x060009A7 RID: 2471 RVA: 0x00004C6E File Offset: 0x00002E6E
		public int FLD_BossAmount
		{
			get
			{
				return this._FLD_BossAmount;
			}
			set
			{
				this._FLD_BossAmount = value;
			}
		}

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x060009A8 RID: 2472 RVA: 0x000698D8 File Offset: 0x00067AD8
		// (set) Token: 0x060009A9 RID: 2473 RVA: 0x00004C78 File Offset: 0x00002E78
		public int FLD_MonsterPoint
		{
			get
			{
				return this._FLD_MonsterPoint;
			}
			set
			{
				this._FLD_MonsterPoint = value;
			}
		}

		// Token: 0x17000244 RID: 580
		// (get) Token: 0x060009AA RID: 2474 RVA: 0x000698F0 File Offset: 0x00067AF0
		// (set) Token: 0x060009AB RID: 2475 RVA: 0x00004C82 File Offset: 0x00002E82
		public int FLD_BossPoint
		{
			get
			{
				return this._FLD_BossPoint;
			}
			set
			{
				this._FLD_BossPoint = value;
			}
		}

		// Token: 0x060009AC RID: 2476 RVA: 0x00069908 File Offset: 0x00067B08
		public static PHTD_SettingClass GetValueByRound(int round)
		{
			foreach (PHTD_SettingClass phtd_SettingClass in World.List_PHTD_Round.Values)
			{
				bool flag = phtd_SettingClass.FLD_Round == round;
				if (flag)
				{
					return phtd_SettingClass;
				}
			}
			return null;
		}

		// Token: 0x060009AD RID: 2477 RVA: 0x00069974 File Offset: 0x00067B74
		public static int GetPHTD_MaxRound()
		{
			int num = 0;
			foreach (PHTD_SettingClass phtd_SettingClass in World.List_PHTD_Round.Values)
			{
				bool flag = phtd_SettingClass.FLD_Round > num;
				if (flag)
				{
					num = phtd_SettingClass.FLD_Round;
				}
			}
			return num;
		}

		// Token: 0x0400067B RID: 1659
		private int _ID;

		// Token: 0x0400067C RID: 1660
		private int _FLD_Round;

		// Token: 0x0400067D RID: 1661
		private int _FLD_MonsterID;

		// Token: 0x0400067E RID: 1662
		private int _FLD_MonsterAmount;

		// Token: 0x0400067F RID: 1663
		private int _FLD_BossID;

		// Token: 0x04000680 RID: 1664
		private int _FLD_BossAmount;

		// Token: 0x04000681 RID: 1665
		private int _FLD_MonsterPoint;

		// Token: 0x04000682 RID: 1666
		private int _FLD_BossPoint;
	}
}
