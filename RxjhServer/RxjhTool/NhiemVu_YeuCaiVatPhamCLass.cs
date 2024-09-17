using System;
using System.ComponentModel;

namespace RxjhTool
{
	// Token: 0x0200002A RID: 42
	[DefaultProperty("VatPham_ID")]
	public class NhiemVu_YeuCaiVatPhamCLass
	{
		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060001BD RID: 445 RVA: 0x0000CE00 File Offset: 0x0000B000
		// (set) Token: 0x060001BE RID: 446 RVA: 0x00002DB6 File Offset: 0x00000FB6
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

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060001BF RID: 447 RVA: 0x0000CE18 File Offset: 0x0000B018
		// (set) Token: 0x060001C0 RID: 448 RVA: 0x00002DC0 File Offset: 0x00000FC0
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

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060001C1 RID: 449 RVA: 0x0000CE30 File Offset: 0x0000B030
		// (set) Token: 0x060001C2 RID: 450 RVA: 0x00002DCA File Offset: 0x00000FCA
		[Category("CoBan")]
		[Description("MAP_ID")]
		public int MAP_ID
		{
			get
			{
				return this.int_2;
			}
			set
			{
				this.int_2 = value;
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060001C3 RID: 451 RVA: 0x0000CE48 File Offset: 0x0000B048
		// (set) Token: 0x060001C4 RID: 452 RVA: 0x00002DD4 File Offset: 0x00000FD4
		[Category("CoBan")]
		[Description("ToaDoX")]
		public int ToaDoX
		{
			get
			{
				return this.int_3;
			}
			set
			{
				this.int_3 = value;
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060001C5 RID: 453 RVA: 0x0000CE60 File Offset: 0x0000B060
		// (set) Token: 0x060001C6 RID: 454 RVA: 0x00002DDE File Offset: 0x00000FDE
		[Category("CoBan")]
		[Description("ToaDoY")]
		public int ToaDoY
		{
			get
			{
				return this.int_4;
			}
			set
			{
				this.int_4 = value;
			}
		}

		// Token: 0x04000061 RID: 97
		private int int_0;

		// Token: 0x04000062 RID: 98
		private int int_1;

		// Token: 0x04000063 RID: 99
		private int int_2;

		// Token: 0x04000064 RID: 100
		private int int_3;

		// Token: 0x04000065 RID: 101
		private int int_4;
	}
}
