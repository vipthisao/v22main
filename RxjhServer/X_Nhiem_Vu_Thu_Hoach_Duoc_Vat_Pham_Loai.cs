using System;

namespace RxjhServer
{
	// Token: 0x02000119 RID: 281
	public class X_Nhiem_Vu_Thu_Hoach_Duoc_Vat_Pham_Loai
	{
		// Token: 0x1700067A RID: 1658
		// (get) Token: 0x0600184C RID: 6220 RVA: 0x001F1E34 File Offset: 0x001F0034
		// (set) Token: 0x0600184D RID: 6221 RVA: 0x00007E70 File Offset: 0x00006070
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

		// Token: 0x1700067B RID: 1659
		// (get) Token: 0x0600184E RID: 6222 RVA: 0x001F1E4C File Offset: 0x001F004C
		// (set) Token: 0x0600184F RID: 6223 RVA: 0x00007E7A File Offset: 0x0000607A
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

		// Token: 0x040012D7 RID: 4823
		private int int_0;

		// Token: 0x040012D8 RID: 4824
		private int int_1;
	}
}
