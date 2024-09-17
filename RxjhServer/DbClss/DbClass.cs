using System;

namespace RxjhServer.DbClss
{
	// Token: 0x02000154 RID: 340
	public class DbClass
	{
		// Token: 0x17000823 RID: 2083
		// (get) Token: 0x06001CFB RID: 7419 RVA: 0x0021AC4C File Offset: 0x00218E4C
		// (set) Token: 0x06001CFC RID: 7420 RVA: 0x0000937C File Offset: 0x0000757C
		public string ServerDb
		{
			get
			{
				return this.string_0;
			}
			set
			{
				this.string_0 = value;
			}
		}

		// Token: 0x17000824 RID: 2084
		// (get) Token: 0x06001CFD RID: 7421 RVA: 0x0021AC64 File Offset: 0x00218E64
		// (set) Token: 0x06001CFE RID: 7422 RVA: 0x00009386 File Offset: 0x00007586
		public string SqlConnect
		{
			get
			{
				return this.string_1;
			}
			set
			{
				this.string_1 = value;
			}
		}

		// Token: 0x0400150E RID: 5390
		private string string_0;

		// Token: 0x0400150F RID: 5391
		private string string_1;
	}
}
