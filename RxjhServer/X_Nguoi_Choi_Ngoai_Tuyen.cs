using System;

namespace RxjhServer
{
	// Token: 0x02000110 RID: 272
	public class X_Nguoi_Choi_Ngoai_Tuyen
	{
		// Token: 0x17000648 RID: 1608
		// (get) Token: 0x060017DA RID: 6106 RVA: 0x001F16A0 File Offset: 0x001EF8A0
		// (set) Token: 0x060017DB RID: 6107 RVA: 0x00007C4B File Offset: 0x00005E4B
		public int TeamID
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

		// Token: 0x17000649 RID: 1609
		// (get) Token: 0x060017DC RID: 6108 RVA: 0x001F16B8 File Offset: 0x001EF8B8
		// (set) Token: 0x060017DD RID: 6109 RVA: 0x00007C55 File Offset: 0x00005E55
		public string UserName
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

		// Token: 0x04001295 RID: 4757
		private int int_0;

		// Token: 0x04001296 RID: 4758
		private string string_0;
	}
}
