using System;
using System.Collections.Generic;

namespace RxjhServer
{
	// Token: 0x020000FA RID: 250
	public class X_Cong_Kich_Loai : IDisposable
	{
		// Token: 0x170004EB RID: 1259
		// (get) Token: 0x060014CE RID: 5326 RVA: 0x001EAF44 File Offset: 0x001E9144
		// (set) Token: 0x060014CF RID: 5327 RVA: 0x00006E13 File Offset: 0x00005013
		public int NhanVat_ID
		{
			get
			{
				return this._NhanVat_ID;
			}
			set
			{
				this._NhanVat_ID = value;
			}
		}

		// Token: 0x170004EC RID: 1260
		// (get) Token: 0x060014D0 RID: 5328 RVA: 0x001EAF5C File Offset: 0x001E915C
		// (set) Token: 0x060014D1 RID: 5329 RVA: 0x00006E1D File Offset: 0x0000501D
		public int VoCong_ID
		{
			get
			{
				return this._VoCong_ID;
			}
			set
			{
				this._VoCong_ID = value;
			}
		}

		// Token: 0x170004ED RID: 1261
		// (get) Token: 0x060014D2 RID: 5330 RVA: 0x001EAF74 File Offset: 0x001E9174
		// (set) Token: 0x060014D3 RID: 5331 RVA: 0x00006E27 File Offset: 0x00005027
		public int CongKichLuc
		{
			get
			{
				return this._CongKichLuc;
			}
			set
			{
				this._CongKichLuc = value;
			}
		}

		// Token: 0x170004EE RID: 1262
		// (get) Token: 0x060014D4 RID: 5332 RVA: 0x001EAF8C File Offset: 0x001E918C
		// (set) Token: 0x060014D5 RID: 5333 RVA: 0x00006E31 File Offset: 0x00005031
		public int CongKichLoaiHinh
		{
			get
			{
				return this._CongKichLoaiHinh;
			}
			set
			{
				this._CongKichLoaiHinh = value;
			}
		}

		// Token: 0x060014D6 RID: 5334 RVA: 0x001EAFA4 File Offset: 0x001E91A4
		public X_Cong_Kich_Loai(int NhanVat_ID_, int VoCongID_, int CongKichLuc_, int CongKichLoaiHinh_, int DanhNhieuMucTieul, bool TuHao_PhongLang)
		{
			this.NhanVat_ID = NhanVat_ID_;
			this.VoCong_ID = VoCongID_;
			this.CongKichLuc = CongKichLuc_;
			this.CongKichLoaiHinh = CongKichLoaiHinh_;
			bool flag = DanhNhieuMucTieul == 4 || TuHao_PhongLang;
			if (flag)
			{
				this.DanhNhieuMucTieu = new List<X_Quan_Cong_Kich_Loai>();
			}
		}

		// Token: 0x060014D7 RID: 5335 RVA: 0x001EAFF4 File Offset: 0x001E91F4
		public void Dispose()
		{
			bool flag = this.DanhNhieuMucTieu != null;
			if (flag)
			{
				this.DanhNhieuMucTieu.Clear();
				this.DanhNhieuMucTieu = null;
			}
		}

		// Token: 0x060014D8 RID: 5336 RVA: 0x00006E3B File Offset: 0x0000503B
		public X_Cong_Kich_Loai(int NhanVat_ID_, int VoCongID_, int CongKichLuc_, int CongKichLoaiHinh_)
		{
			this.NhanVat_ID = NhanVat_ID_;
			this.VoCong_ID = VoCongID_;
			this.CongKichLuc = CongKichLuc_;
			this.CongKichLoaiHinh = CongKichLoaiHinh_;
		}

		// Token: 0x040010F9 RID: 4345
		public List<X_Quan_Cong_Kich_Loai> DanhNhieuMucTieu;

		// Token: 0x040010FA RID: 4346
		private int _NhanVat_ID;

		// Token: 0x040010FB RID: 4347
		private int _VoCong_ID;

		// Token: 0x040010FC RID: 4348
		private int _CongKichLuc;

		// Token: 0x040010FD RID: 4349
		private int _CongKichLoaiHinh;
	}
}
