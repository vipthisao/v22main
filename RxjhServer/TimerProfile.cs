using System;

namespace RxjhServer
{
	// Token: 0x020000CF RID: 207
	public class TimerProfile
	{
		// Token: 0x060012A8 RID: 4776 RVA: 0x00006795 File Offset: 0x00004995
		public void RegCreation()
		{
			this.int_0++;
		}

		// Token: 0x060012A9 RID: 4777 RVA: 0x000067A6 File Offset: 0x000049A6
		public void RegStart()
		{
			this.int_1++;
		}

		// Token: 0x060012AA RID: 4778 RVA: 0x000067B7 File Offset: 0x000049B7
		public void RegStopped()
		{
			this.int_2++;
		}

		// Token: 0x060012AB RID: 4779 RVA: 0x001B5E50 File Offset: 0x001B4050
		public void RegTicked(TimeSpan timeSpan_2)
		{
			this.int_3++;
			this.timeSpan_0 += timeSpan_2;
			bool flag = timeSpan_2 > this.timeSpan_1;
			if (flag)
			{
				this.timeSpan_1 = timeSpan_2;
			}
		}

		// Token: 0x04000BF6 RID: 3062
		private int int_0;

		// Token: 0x04000BF7 RID: 3063
		private int int_1;

		// Token: 0x04000BF8 RID: 3064
		private int int_2;

		// Token: 0x04000BF9 RID: 3065
		private int int_3;

		// Token: 0x04000BFA RID: 3066
		private TimeSpan timeSpan_0;

		// Token: 0x04000BFB RID: 3067
		private TimeSpan timeSpan_1;
	}
}
