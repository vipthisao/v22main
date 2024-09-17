using System;

namespace RxjhServer
{
	// Token: 0x02000104 RID: 260
	public class X_Giai_Doan_Ban_Thuong_Vat_Pham_Loai
	{
		// Token: 0x17000509 RID: 1289
		// (get) Token: 0x06001539 RID: 5433 RVA: 0x001ED818 File Offset: 0x001EBA18
		// (set) Token: 0x0600153A RID: 5434 RVA: 0x00006F94 File Offset: 0x00005194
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

		// Token: 0x1700050A RID: 1290
		// (get) Token: 0x0600153B RID: 5435 RVA: 0x001ED830 File Offset: 0x001EBA30
		// (set) Token: 0x0600153C RID: 5436 RVA: 0x00006F9E File Offset: 0x0000519E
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

		// Token: 0x04001142 RID: 4418
		private int int_0;

		// Token: 0x04001143 RID: 4419
		private int int_1;
	}
}
