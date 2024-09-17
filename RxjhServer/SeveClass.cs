using System;

namespace RxjhServer
{
	// Token: 0x020000B8 RID: 184
	public class SeveClass
	{
		// Token: 0x1700042E RID: 1070
		// (get) Token: 0x06001176 RID: 4470 RVA: 0x001AE0FC File Offset: 0x001AC2FC
		// (set) Token: 0x06001177 RID: 4471 RVA: 0x0000620D File Offset: 0x0000440D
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

		// Token: 0x1700042F RID: 1071
		// (get) Token: 0x06001178 RID: 4472 RVA: 0x001AE114 File Offset: 0x001AC314
		// (set) Token: 0x06001179 RID: 4473 RVA: 0x00006217 File Offset: 0x00004417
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

		// Token: 0x04000B0D RID: 2829
		private string string_0;

		// Token: 0x04000B0E RID: 2830
		private string string_1;
	}
}
