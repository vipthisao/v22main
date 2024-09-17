using System;
using System.Collections.Generic;

namespace RxjhServer
{
	// Token: 0x02000106 RID: 262
	public class X_Giao_Dich_Loai : IDisposable
	{
		// Token: 0x1700050F RID: 1295
		// (get) Token: 0x06001547 RID: 5447 RVA: 0x001ED8A8 File Offset: 0x001EBAA8
		// (set) Token: 0x06001548 RID: 5448 RVA: 0x00006FD0 File Offset: 0x000051D0
		public bool GiaoDich_TiepNhan
		{
			get
			{
				return this._GiaoDich_TiepNhan;
			}
			set
			{
				this._GiaoDich_TiepNhan = value;
			}
		}

		// Token: 0x17000510 RID: 1296
		// (get) Token: 0x06001549 RID: 5449 RVA: 0x001ED8C0 File Offset: 0x001EBAC0
		// (set) Token: 0x0600154A RID: 5450 RVA: 0x00006FDA File Offset: 0x000051DA
		public Players NguoiGiaoDich
		{
			get
			{
				return this._NguoiGiaoDich;
			}
			set
			{
				this._NguoiGiaoDich = value;
			}
		}

		// Token: 0x0600154B RID: 5451 RVA: 0x0000344D File Offset: 0x0000164D
		public X_Giao_Dich_Loai()
		{
		}

		// Token: 0x0600154C RID: 5452 RVA: 0x00053F44 File Offset: 0x00052144
		~X_Giao_Dich_Loai()
		{
		}

		// Token: 0x0600154D RID: 5453 RVA: 0x001ED8D8 File Offset: 0x001EBAD8
		public void Dispose()
		{
			try
			{
				this.GiaoDichBenTrong = false;
				bool flag = this.NguoiGiaoDich != null;
				if (flag)
				{
					this.NguoiGiaoDich.OpenWarehouse = false;
					this.NguoiGiaoDich.GiaoDich.NguoiGiaoDich.OpenWarehouse = false;
					this.NguoiGiaoDich.GiaoDich.GiaoDichBenTrong = false;
					this.NguoiGiaoDich.GiaoDich.NguoiGiaoDich = null;
					this.NguoiGiaoDich = null;
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x0600154E RID: 5454 RVA: 0x00006FE4 File Offset: 0x000051E4
		public X_Giao_Dich_Loai(Players NguoiGiaoDich_)
		{
			this.NguoiGiaoDich = NguoiGiaoDich_;
			this.GiaoDich_TiepNhan = false;
			this.GiaoDichTien = 0L;
			this.GiaoDichVatPham1 = new Dictionary<long, X_Vat_Pham_Giao_Dich_Loai>();
		}

		// Token: 0x0600154F RID: 5455 RVA: 0x00007011 File Offset: 0x00005211
		public void CloseTransaction()
		{
			this.Dispose();
		}

		// Token: 0x04001148 RID: 4424
		public Dictionary<long, X_Vat_Pham_Giao_Dich_Loai> GiaoDichVatPham1;

		// Token: 0x04001149 RID: 4425
		public bool GiaoDichBenTrong;

		// Token: 0x0400114A RID: 4426
		public long GiaoDichTien;

		// Token: 0x0400114B RID: 4427
		private bool _GiaoDich_TiepNhan;

		// Token: 0x0400114C RID: 4428
		private Players _NguoiGiaoDich;
	}
}
