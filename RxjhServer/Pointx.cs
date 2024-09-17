using System;

namespace RxjhServer
{
	// Token: 0x0200009D RID: 157
	public class Pointx
	{
		// Token: 0x170003D7 RID: 983
		// (get) Token: 0x0600101C RID: 4124 RVA: 0x001A0FE8 File Offset: 0x0019F1E8
		// (set) Token: 0x0600101D RID: 4125 RVA: 0x00005CA0 File Offset: 0x00003EA0
		public float x
		{
			get
			{
				return this.float_0;
			}
			set
			{
				this.float_0 = value;
			}
		}

		// Token: 0x170003D8 RID: 984
		// (get) Token: 0x0600101E RID: 4126 RVA: 0x001A1000 File Offset: 0x0019F200
		// (set) Token: 0x0600101F RID: 4127 RVA: 0x00005CAA File Offset: 0x00003EAA
		public float y
		{
			get
			{
				return this.float_1;
			}
			set
			{
				this.float_1 = value;
			}
		}

		// Token: 0x06001020 RID: 4128 RVA: 0x00005CB4 File Offset: 0x00003EB4
		public Pointx(float float_2, float float_3)
		{
			this.x = float_2;
			this.y = float_3;
		}

		// Token: 0x0400099F RID: 2463
		private float float_0;

		// Token: 0x040009A0 RID: 2464
		private float float_1;
	}
}
