using System;

namespace RxjhServer
{
	// Token: 0x02000125 RID: 293
	public class X_Thoi_Gian_Duoc_Pham_Loai
	{
		// Token: 0x170006A2 RID: 1698
		// (get) Token: 0x060018BA RID: 6330 RVA: 0x001FAEB8 File Offset: 0x001F90B8
		// (set) Token: 0x060018BB RID: 6331 RVA: 0x000080A8 File Offset: 0x000062A8
		public int DuocPhamID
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

		// Token: 0x170006A3 RID: 1699
		// (get) Token: 0x060018BC RID: 6332 RVA: 0x001FAED0 File Offset: 0x001F90D0
		// (set) Token: 0x060018BD RID: 6333 RVA: 0x000080B2 File Offset: 0x000062B2
		public uint ThoiGian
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

		// Token: 0x0400133E RID: 4926
		private int int_0;

		// Token: 0x0400133F RID: 4927
		private uint int_1;
	}
}
