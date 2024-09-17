using System;
using System.Collections.Generic;

namespace RxjhServer
{
	// Token: 0x0200004C RID: 76
	public class DropOptionsClass
	{
		// Token: 0x170000EE RID: 238
		// (get) Token: 0x0600044C RID: 1100 RVA: 0x000235F0 File Offset: 0x000217F0
		// (set) Token: 0x0600044D RID: 1101 RVA: 0x00003687 File Offset: 0x00001887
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

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x0600044E RID: 1102 RVA: 0x00023608 File Offset: 0x00021808
		// (set) Token: 0x0600044F RID: 1103 RVA: 0x00003691 File Offset: 0x00001891
		public int FLD_RATE
		{
			get
			{
				return this._FLD_RATE;
			}
			set
			{
				this._FLD_RATE = value;
			}
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x06000450 RID: 1104 RVA: 0x00023620 File Offset: 0x00021820
		// (set) Token: 0x06000451 RID: 1105 RVA: 0x0000369B File Offset: 0x0000189B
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

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x06000452 RID: 1106 RVA: 0x00023638 File Offset: 0x00021838
		// (set) Token: 0x06000453 RID: 1107 RVA: 0x000036A5 File Offset: 0x000018A5
		public int FLD_LEVEL1
		{
			get
			{
				return this._FLD_LEVEL1;
			}
			set
			{
				this._FLD_LEVEL1 = value;
			}
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x06000454 RID: 1108 RVA: 0x00023650 File Offset: 0x00021850
		// (set) Token: 0x06000455 RID: 1109 RVA: 0x000036AF File Offset: 0x000018AF
		public int FLD_LEVEL2
		{
			get
			{
				return this._FLD_LEVEL2;
			}
			set
			{
				this._FLD_LEVEL2 = value;
			}
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x06000456 RID: 1110 RVA: 0x00023668 File Offset: 0x00021868
		// (set) Token: 0x06000457 RID: 1111 RVA: 0x000036B9 File Offset: 0x000018B9
		public int FLD_OPTION
		{
			get
			{
				return this._FLD_OPTION;
			}
			set
			{
				this._FLD_OPTION = value;
			}
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x06000458 RID: 1112 RVA: 0x00023680 File Offset: 0x00021880
		// (set) Token: 0x06000459 RID: 1113 RVA: 0x000036C3 File Offset: 0x000018C3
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

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x0600045A RID: 1114 RVA: 0x00023698 File Offset: 0x00021898
		// (set) Token: 0x0600045B RID: 1115 RVA: 0x000036CD File Offset: 0x000018CD
		public int FLD_ShopNPC
		{
			get
			{
				return this._FLD_ShopNPC;
			}
			set
			{
				this._FLD_ShopNPC = value;
			}
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x0600045C RID: 1116 RVA: 0x000236B0 File Offset: 0x000218B0
		// (set) Token: 0x0600045D RID: 1117 RVA: 0x000036D7 File Offset: 0x000018D7
		public int FLD_OpenBox
		{
			get
			{
				return this._FLD_OpenBox;
			}
			set
			{
				this._FLD_OpenBox = value;
			}
		}

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x0600045E RID: 1118 RVA: 0x000236C8 File Offset: 0x000218C8
		// (set) Token: 0x0600045F RID: 1119 RVA: 0x000036E1 File Offset: 0x000018E1
		public int FLD_WebShop
		{
			get
			{
				return this._FLD_WebShop;
			}
			set
			{
				this._FLD_WebShop = value;
			}
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x06000460 RID: 1120 RVA: 0x000236E0 File Offset: 0x000218E0
		// (set) Token: 0x06000461 RID: 1121 RVA: 0x000036EB File Offset: 0x000018EB
		public int FLD_Drop
		{
			get
			{
				return this._FLD_Drop;
			}
			set
			{
				this._FLD_Drop = value;
			}
		}

		// Token: 0x06000462 RID: 1122 RVA: 0x000236F8 File Offset: 0x000218F8
		public static int Get_ItemMagic(int type)
		{
			List<DropOptionsClass> list = new List<DropOptionsClass>();
			int num = RNG.Next(0, 10001);
			foreach (DropOptionsClass dropOptionsClass in World.List_DropOptions.Values)
			{
				bool flag = dropOptionsClass.FLD_Drop == 1 && dropOptionsClass.FLD_TYPE == type && dropOptionsClass.FLD_RATE < num;
				if (flag)
				{
					list.Add(dropOptionsClass);
				}
			}
			bool flag2 = list.Count > 0;
			int num3;
			if (flag2)
			{
				int num2 = new Random(World.GetRandomSeed()).Next(0, list.Count);
				num3 = list[num2].FLD_OPTION;
			}
			else
			{
				num3 = 0;
			}
			return num3;
		}

		// Token: 0x06000463 RID: 1123 RVA: 0x000237DC File Offset: 0x000219DC
		public static int Get_OpenBox_ItemMagic(int type)
		{
			List<DropOptionsClass> list = new List<DropOptionsClass>();
			int num = RNG.Next(0, 10001);
			foreach (DropOptionsClass dropOptionsClass in World.List_DropOptions.Values)
			{
				bool flag = dropOptionsClass.FLD_OpenBox == 1 && dropOptionsClass.FLD_TYPE == type && dropOptionsClass.FLD_RATE > num;
				if (flag)
				{
					list.Add(dropOptionsClass);
				}
			}
			bool flag2 = list.Count > 0;
			int num3;
			if (flag2)
			{
				int num2 = new Random(World.GetRandomSeed()).Next(0, list.Count);
				num3 = list[num2].FLD_OPTION;
			}
			else
			{
				num3 = 0;
			}
			return num3;
		}

		// Token: 0x040001CB RID: 459
		private int _ID;

		// Token: 0x040001CC RID: 460
		private string _FLD_NAME;

		// Token: 0x040001CD RID: 461
		private int _FLD_LEVEL1;

		// Token: 0x040001CE RID: 462
		private int _FLD_LEVEL2;

		// Token: 0x040001CF RID: 463
		private int _FLD_OPTION;

		// Token: 0x040001D0 RID: 464
		private int _FLD_TYPE;

		// Token: 0x040001D1 RID: 465
		private int _FLD_RATE;

		// Token: 0x040001D2 RID: 466
		private int _FLD_OpenBox;

		// Token: 0x040001D3 RID: 467
		private int _FLD_ShopNPC;

		// Token: 0x040001D4 RID: 468
		private int _FLD_WebShop;

		// Token: 0x040001D5 RID: 469
		private int _FLD_Drop;
	}
}
