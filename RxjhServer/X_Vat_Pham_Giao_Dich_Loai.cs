using System;

namespace RxjhServer
{
	// Token: 0x0200012E RID: 302
	public class X_Vat_Pham_Giao_Dich_Loai : IDisposable
	{
		// Token: 0x170006BC RID: 1724
		// (get) Token: 0x06001907 RID: 6407 RVA: 0x001FCB20 File Offset: 0x001FAD20
		// (set) Token: 0x06001908 RID: 6408 RVA: 0x000081F1 File Offset: 0x000063F1
		public int VatPhamSoLuong
		{
			get
			{
				return this._VatPhamSoLuong;
			}
			set
			{
				this._VatPhamSoLuong = value;
			}
		}

		// Token: 0x170006BD RID: 1725
		// (get) Token: 0x06001909 RID: 6409 RVA: 0x001FCB38 File Offset: 0x001FAD38
		// (set) Token: 0x0600190A RID: 6410 RVA: 0x000081FB File Offset: 0x000063FB
		public X_Vat_Pham_Loai VatPham
		{
			get
			{
				return this._VatPham;
			}
			set
			{
				this._VatPham = value;
			}
		}

		// Token: 0x0600190B RID: 6411 RVA: 0x00008205 File Offset: 0x00006405
		public void Dispose()
		{
			this.VatPham = null;
		}

		// Token: 0x0400136B RID: 4971
		private int _VatPhamSoLuong;

		// Token: 0x0400136C RID: 4972
		private X_Vat_Pham_Loai _VatPham;
	}
}
