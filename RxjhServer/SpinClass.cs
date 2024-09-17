using System;

namespace RxjhServer
{
	// Token: 0x020000BD RID: 189
	public class SpinClass
	{
		// Token: 0x1700043D RID: 1085
		// (get) Token: 0x060011B9 RID: 4537 RVA: 0x001AFA88 File Offset: 0x001ADC88
		// (set) Token: 0x060011BA RID: 4538 RVA: 0x0000632F File Offset: 0x0000452F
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

		// Token: 0x1700043E RID: 1086
		// (get) Token: 0x060011BB RID: 4539 RVA: 0x001AFAA0 File Offset: 0x001ADCA0
		// (set) Token: 0x060011BC RID: 4540 RVA: 0x00006339 File Offset: 0x00004539
		public int FLD_ID
		{
			get
			{
				return this._FLD_ID;
			}
			set
			{
				this._FLD_ID = value;
			}
		}

		// Token: 0x1700043F RID: 1087
		// (get) Token: 0x060011BD RID: 4541 RVA: 0x001AFAB8 File Offset: 0x001ADCB8
		// (set) Token: 0x060011BE RID: 4542 RVA: 0x00006343 File Offset: 0x00004543
		public int FLD_ITEM_TYPE
		{
			get
			{
				return this._FLD_ITEM_TYPE;
			}
			set
			{
				this._FLD_ITEM_TYPE = value;
			}
		}

		// Token: 0x17000440 RID: 1088
		// (get) Token: 0x060011BF RID: 4543 RVA: 0x001AFAD0 File Offset: 0x001ADCD0
		// (set) Token: 0x060011C0 RID: 4544 RVA: 0x0000634D File Offset: 0x0000454D
		public int FLD_MAGIC0_MAX
		{
			get
			{
				return this._FLD_MAGIC0_MAX;
			}
			set
			{
				this._FLD_MAGIC0_MAX = value;
			}
		}

		// Token: 0x17000441 RID: 1089
		// (get) Token: 0x060011C1 RID: 4545 RVA: 0x001AFAE8 File Offset: 0x001ADCE8
		// (set) Token: 0x060011C2 RID: 4546 RVA: 0x00006357 File Offset: 0x00004557
		public int FLD_MAGIC0_MIN
		{
			get
			{
				return this._FLD_MAGIC0_MIN;
			}
			set
			{
				this._FLD_MAGIC0_MIN = value;
			}
		}

		// Token: 0x04000B2C RID: 2860
		private int _ID;

		// Token: 0x04000B2D RID: 2861
		private int _FLD_ID;

		// Token: 0x04000B2E RID: 2862
		private int _FLD_ITEM_TYPE;

		// Token: 0x04000B2F RID: 2863
		private int _FLD_MAGIC0_MIN;

		// Token: 0x04000B30 RID: 2864
		private int _FLD_MAGIC0_MAX;
	}
}
