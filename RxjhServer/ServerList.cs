using System;

namespace RxjhServer
{
	// Token: 0x020000B6 RID: 182
	public class ServerList
	{
		// Token: 0x1700041F RID: 1055
		// (get) Token: 0x06001155 RID: 4437 RVA: 0x001ADED4 File Offset: 0x001AC0D4
		// (set) Token: 0x06001156 RID: 4438 RVA: 0x00006177 File Offset: 0x00004377
		public string ServerIP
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

		// Token: 0x17000420 RID: 1056
		// (get) Token: 0x06001157 RID: 4439 RVA: 0x001ADEEC File Offset: 0x001AC0EC
		// (set) Token: 0x06001158 RID: 4440 RVA: 0x00006181 File Offset: 0x00004381
		public int ServerPort
		{
			get
			{
				return this.int_0;
			}
			set
			{
				this.int_0 = value;
			}
		}

		// Token: 0x17000421 RID: 1057
		// (get) Token: 0x06001159 RID: 4441 RVA: 0x001ADF04 File Offset: 0x001AC104
		// (set) Token: 0x0600115A RID: 4442 RVA: 0x0000618B File Offset: 0x0000438B
		public int ServerID
		{
			get
			{
				return this.int_1;
			}
			set
			{
				this.int_1 = value;
			}
		}

		// Token: 0x04000AFE RID: 2814
		private string string_0;

		// Token: 0x04000AFF RID: 2815
		private int int_0;

		// Token: 0x04000B00 RID: 2816
		private int int_1;
	}
}
