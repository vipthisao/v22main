using System;

namespace RxjhServer
{
	// Token: 0x02000114 RID: 276
	public class X_Nhiem_Vu_Can_Vat_Pham_Loai
	{
		// Token: 0x17000654 RID: 1620
		// (get) Token: 0x060017F8 RID: 6136 RVA: 0x001F180C File Offset: 0x001EFA0C
		// (set) Token: 0x060017F9 RID: 6137 RVA: 0x00007CD8 File Offset: 0x00005ED8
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

		// Token: 0x17000655 RID: 1621
		// (get) Token: 0x060017FA RID: 6138 RVA: 0x001F1824 File Offset: 0x001EFA24
		// (set) Token: 0x060017FB RID: 6139 RVA: 0x00007CE2 File Offset: 0x00005EE2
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

		// Token: 0x040012A7 RID: 4775
		private int int_0;

		// Token: 0x040012A8 RID: 4776
		private int int_1;
	}
}
