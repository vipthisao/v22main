using System;

namespace RxjhServer
{
	// Token: 0x02000031 RID: 49
	public class AtapiDevice
	{
		// Token: 0x1700006F RID: 111
		// (get) Token: 0x0600025F RID: 607 RVA: 0x00016A6C File Offset: 0x00014C6C
		// (set) Token: 0x06000260 RID: 608 RVA: 0x00003033 File Offset: 0x00001233
		public string IP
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

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x06000261 RID: 609 RVA: 0x00016A84 File Offset: 0x00014C84
		// (set) Token: 0x06000262 RID: 610 RVA: 0x0000303D File Offset: 0x0000123D
		public string CpuID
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

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x06000263 RID: 611 RVA: 0x00016A9C File Offset: 0x00014C9C
		// (set) Token: 0x06000264 RID: 612 RVA: 0x00003047 File Offset: 0x00001247
		public string DriveID
		{
			get
			{
				return this.string_2;
			}
			set
			{
				this.string_2 = value;
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x06000265 RID: 613 RVA: 0x00016AB4 File Offset: 0x00014CB4
		// (set) Token: 0x06000266 RID: 614 RVA: 0x00003051 File Offset: 0x00001251
		public string Mac
		{
			get
			{
				return this.string_3;
			}
			set
			{
				this.string_3 = value;
			}
		}

		// Token: 0x040000FA RID: 250
		private string string_0;

		// Token: 0x040000FB RID: 251
		private string string_1;

		// Token: 0x040000FC RID: 252
		private string string_2;

		// Token: 0x040000FD RID: 253
		private string string_3;
	}
}
