using System;

namespace RxjhServer
{
	// Token: 0x0200006D RID: 109
	public class HatchItemClass
	{
		// Token: 0x06000648 RID: 1608 RVA: 0x0004B0B0 File Offset: 0x000492B0
		public static HatchItemClass Get_ItemHatch(int PID)
		{
			int num = 0;
			int num2 = 0;
			foreach (HatchItemClass hatchItemClass in World.List_HatchItem.Values)
			{
				bool flag = hatchItemClass.FLD_PID == PID;
				if (flag)
				{
					num += hatchItemClass.FLD_PP;
				}
			}
			int num3 = new Random(World.GetRandomSeed()).Next(0, num + 1);
			foreach (HatchItemClass hatchItemClass2 in World.List_HatchItem.Values)
			{
				bool flag2 = hatchItemClass2.FLD_PID == PID;
				if (flag2)
				{
					num2 += hatchItemClass2.FLD_PP;
					bool flag3 = num2 >= num3;
					if (flag3)
					{
						return hatchItemClass2;
					}
				}
			}
			return null;
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x06000649 RID: 1609 RVA: 0x0004B1B8 File Offset: 0x000493B8
		// (set) Token: 0x0600064A RID: 1610 RVA: 0x00003F4B File Offset: 0x0000214B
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

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x0600064B RID: 1611 RVA: 0x0004B1D0 File Offset: 0x000493D0
		// (set) Token: 0x0600064C RID: 1612 RVA: 0x00003F55 File Offset: 0x00002155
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

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x0600064D RID: 1613 RVA: 0x0004B1E8 File Offset: 0x000493E8
		// (set) Token: 0x0600064E RID: 1614 RVA: 0x00003F5F File Offset: 0x0000215F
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

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x0600064F RID: 1615 RVA: 0x0004B200 File Offset: 0x00049400
		// (set) Token: 0x06000650 RID: 1616 RVA: 0x00003F69 File Offset: 0x00002169
		public int FLD_PIDX
		{
			get
			{
				return this._FLD_PIDX;
			}
			set
			{
				this._FLD_PIDX = value;
			}
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x06000651 RID: 1617 RVA: 0x0004B218 File Offset: 0x00049418
		// (set) Token: 0x06000652 RID: 1618 RVA: 0x00003F73 File Offset: 0x00002173
		public string FLD_NAMEX
		{
			get
			{
				return this._FLD_NAMEX;
			}
			set
			{
				this._FLD_NAMEX = value;
			}
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x06000653 RID: 1619 RVA: 0x0004B230 File Offset: 0x00049430
		// (set) Token: 0x06000654 RID: 1620 RVA: 0x00003F7D File Offset: 0x0000217D
		public int FLD_Number
		{
			get
			{
				return this._FLD_Number;
			}
			set
			{
				this._FLD_Number = value;
			}
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x06000655 RID: 1621 RVA: 0x0004B248 File Offset: 0x00049448
		// (set) Token: 0x06000656 RID: 1622 RVA: 0x00003F87 File Offset: 0x00002187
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

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x06000657 RID: 1623 RVA: 0x0004B260 File Offset: 0x00049460
		// (set) Token: 0x06000658 RID: 1624 RVA: 0x00003F91 File Offset: 0x00002191
		public int FLD_MAGIC0
		{
			get
			{
				return this._FLD_MAGIC0;
			}
			set
			{
				this._FLD_MAGIC0 = value;
			}
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x06000659 RID: 1625 RVA: 0x0004B278 File Offset: 0x00049478
		// (set) Token: 0x0600065A RID: 1626 RVA: 0x00003F9B File Offset: 0x0000219B
		public int FLD_MAGIC1
		{
			get
			{
				return this._FLD_MAGIC1;
			}
			set
			{
				this._FLD_MAGIC1 = value;
			}
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x0600065B RID: 1627 RVA: 0x0004B290 File Offset: 0x00049490
		// (set) Token: 0x0600065C RID: 1628 RVA: 0x00003FA5 File Offset: 0x000021A5
		public int FLD_MAGIC2
		{
			get
			{
				return this._FLD_MAGIC2;
			}
			set
			{
				this._FLD_MAGIC2 = value;
			}
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x0600065D RID: 1629 RVA: 0x0004B2A8 File Offset: 0x000494A8
		// (set) Token: 0x0600065E RID: 1630 RVA: 0x00003FAF File Offset: 0x000021AF
		public int FLD_MAGIC3
		{
			get
			{
				return this._FLD_MAGIC3;
			}
			set
			{
				this._FLD_MAGIC3 = value;
			}
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x0600065F RID: 1631 RVA: 0x0004B2C0 File Offset: 0x000494C0
		// (set) Token: 0x06000660 RID: 1632 RVA: 0x00003FB9 File Offset: 0x000021B9
		public int FLD_MAGIC4
		{
			get
			{
				return this._FLD_MAGIC4;
			}
			set
			{
				this._FLD_MAGIC4 = value;
			}
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x06000661 RID: 1633 RVA: 0x0004B2D8 File Offset: 0x000494D8
		// (set) Token: 0x06000662 RID: 1634 RVA: 0x00003FC3 File Offset: 0x000021C3
		public int FLD_LowSoul
		{
			get
			{
				return this._FLD_LowSoul;
			}
			set
			{
				this._FLD_LowSoul = value;
			}
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x06000663 RID: 1635 RVA: 0x0004B2F0 File Offset: 0x000494F0
		// (set) Token: 0x06000664 RID: 1636 RVA: 0x00003FCD File Offset: 0x000021CD
		public int FLD_MedSoul
		{
			get
			{
				return this._FLD_MedSoul;
			}
			set
			{
				this._FLD_MedSoul = value;
			}
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x06000665 RID: 1637 RVA: 0x0004B308 File Offset: 0x00049508
		// (set) Token: 0x06000666 RID: 1638 RVA: 0x00003FD7 File Offset: 0x000021D7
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

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x06000667 RID: 1639 RVA: 0x0004B320 File Offset: 0x00049520
		// (set) Token: 0x06000668 RID: 1640 RVA: 0x00003FE1 File Offset: 0x000021E1
		public int FLD_Lock
		{
			get
			{
				return this._FLD_Lock;
			}
			set
			{
				this._FLD_Lock = value;
			}
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x06000669 RID: 1641 RVA: 0x0004B338 File Offset: 0x00049538
		// (set) Token: 0x0600066A RID: 1642 RVA: 0x00003FEB File Offset: 0x000021EB
		public int FLD_ExpiryDate
		{
			get
			{
				return this._FLD_ExpiryDate;
			}
			set
			{
				this._FLD_ExpiryDate = value;
			}
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x0600066B RID: 1643 RVA: 0x0004B350 File Offset: 0x00049550
		// (set) Token: 0x0600066C RID: 1644 RVA: 0x00003FF5 File Offset: 0x000021F5
		public int FLD_Announce
		{
			get
			{
				return this._FLD_Announce;
			}
			set
			{
				this._FLD_Announce = value;
			}
		}

		// Token: 0x0400047A RID: 1146
		private int _ID;

		// Token: 0x0400047B RID: 1147
		private int _FLD_PID;

		// Token: 0x0400047C RID: 1148
		private string _FLD_NAME;

		// Token: 0x0400047D RID: 1149
		private int _FLD_PIDX;

		// Token: 0x0400047E RID: 1150
		private string _FLD_NAMEX;

		// Token: 0x0400047F RID: 1151
		private int _FLD_Number;

		// Token: 0x04000480 RID: 1152
		private int _FLD_PP;

		// Token: 0x04000481 RID: 1153
		private int _FLD_MAGIC0;

		// Token: 0x04000482 RID: 1154
		private int _FLD_MAGIC1;

		// Token: 0x04000483 RID: 1155
		private int _FLD_MAGIC2;

		// Token: 0x04000484 RID: 1156
		private int _FLD_MAGIC3;

		// Token: 0x04000485 RID: 1157
		private int _FLD_MAGIC4;

		// Token: 0x04000486 RID: 1158
		private int _FLD_LowSoul;

		// Token: 0x04000487 RID: 1159
		private int _FLD_MedSoul;

		// Token: 0x04000488 RID: 1160
		private int _FLD_Quality;

		// Token: 0x04000489 RID: 1161
		private int _FLD_Lock;

		// Token: 0x0400048A RID: 1162
		private int _FLD_ExpiryDate;

		// Token: 0x0400048B RID: 1163
		private int _FLD_Announce;
	}
}
