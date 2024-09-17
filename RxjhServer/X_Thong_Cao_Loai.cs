using System;

namespace RxjhServer
{
	// Token: 0x02000126 RID: 294
	public class X_Thong_Cao_Loai
	{
		// Token: 0x170006A4 RID: 1700
		// (get) Token: 0x060018BF RID: 6335 RVA: 0x001FAEE8 File Offset: 0x001F90E8
		// (set) Token: 0x060018C0 RID: 6336 RVA: 0x000080BC File Offset: 0x000062BC
		public int type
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

		// Token: 0x170006A5 RID: 1701
		// (get) Token: 0x060018C1 RID: 6337 RVA: 0x001FAF00 File Offset: 0x001F9100
		// (set) Token: 0x060018C2 RID: 6338 RVA: 0x000080C6 File Offset: 0x000062C6
		public string msg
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

		// Token: 0x04001340 RID: 4928
		private int int_0;

		// Token: 0x04001341 RID: 4929
		private string string_0;
	}
}
