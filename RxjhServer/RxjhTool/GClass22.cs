using System;
using System.ComponentModel;

namespace RxjhTool
{
	// Token: 0x02000021 RID: 33
	[DefaultProperty("VatPham_ID")]
	public class GClass22
	{
		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000177 RID: 375 RVA: 0x0000C81C File Offset: 0x0000AA1C
		// (set) Token: 0x06000178 RID: 376 RVA: 0x00002C93 File Offset: 0x00000E93
		[Description("VatPham_ID")]
		[Category("CoBan")]
		public int VatPham_ID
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

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000179 RID: 377 RVA: 0x0000C834 File Offset: 0x0000AA34
		// (set) Token: 0x0600017A RID: 378 RVA: 0x00002C9D File Offset: 0x00000E9D
		[Category("CoBan")]
		[Description("VatPhamSoLuong")]
		public int VatPhamSoLuong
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

		// Token: 0x0400002A RID: 42
		private int int_0;

		// Token: 0x0400002B RID: 43
		private int int_1;
	}
}
