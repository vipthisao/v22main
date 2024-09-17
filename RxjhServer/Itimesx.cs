using System;

namespace RxjhServer
{
	// Token: 0x0200007A RID: 122
	public class Itimesx
	{
		// Token: 0x17000183 RID: 387
		// (get) Token: 0x06000736 RID: 1846 RVA: 0x000502B4 File Offset: 0x0004E4B4
		// (set) Token: 0x06000737 RID: 1847 RVA: 0x000043AF File Offset: 0x000025AF
		public int SoLuong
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

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x06000738 RID: 1848 RVA: 0x000502CC File Offset: 0x0004E4CC
		// (set) Token: 0x06000739 RID: 1849 RVA: 0x000043B9 File Offset: 0x000025B9
		public int ThuocTinhLoaiHinh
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

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x0600073A RID: 1850 RVA: 0x000502E4 File Offset: 0x0004E4E4
		// (set) Token: 0x0600073B RID: 1851 RVA: 0x000043C3 File Offset: 0x000025C3
		public int KhiCongThuocTinhLoaiHinh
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

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x0600073C RID: 1852 RVA: 0x000502FC File Offset: 0x0004E4FC
		// (set) Token: 0x0600073D RID: 1853 RVA: 0x000043CD File Offset: 0x000025CD
		public int ThuocTinhSoLuong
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

		// Token: 0x0600073E RID: 1854 RVA: 0x000043D7 File Offset: 0x000025D7
		public Itimesx(byte[] byte_0)
		{
			this.ThuocTinhGiaiDoan(byte_0);
		}

		// Token: 0x0600073F RID: 1855 RVA: 0x00050314 File Offset: 0x0004E514
		public void ThuocTinhGiaiDoan(byte[] byte_0)
		{
			string text = Buffer.ToInt32(byte_0, 0).ToString();
			switch (text.Length)
			{
			case 8:
			{
				this.SoLuong = 1;
				this.ThuocTinhLoaiHinh = int.Parse(text.Substring(0, 1));
				bool flag = this.ThuocTinhLoaiHinh == 8;
				if (flag)
				{
					this.KhiCongThuocTinhLoaiHinh = int.Parse(text.Substring(4, 2));
				}
				bool flag2 = World.CoHoTro_MoRongChuSo_VatPham_ThuocTinhHayKhong == 0;
				if (flag2)
				{
					this.ThuocTinhSoLuong = int.Parse(text.Substring(6, 2));
				}
				else
				{
					this.ThuocTinhSoLuong = int.Parse(text) - int.Parse(text.Substring(0, 1)) * 10000000;
				}
				break;
			}
			case 9:
			{
				this.SoLuong = 1;
				this.ThuocTinhLoaiHinh = int.Parse(text.Substring(0, 2));
				bool flag3 = World.CoHoTro_MoRongChuSo_VatPham_ThuocTinhHayKhong == 0;
				if (flag3)
				{
					this.ThuocTinhSoLuong = int.Parse(text.Substring(7, 2));
				}
				else
				{
					this.ThuocTinhSoLuong = int.Parse(text) - int.Parse(text.Substring(0, 2)) * 10000000;
				}
				break;
			}
			case 10:
			{
				this.SoLuong = 1;
				this.ThuocTinhLoaiHinh = int.Parse(text.Substring(0, 2));
				bool flag4 = World.CoHoTro_MoRongChuSo_VatPham_ThuocTinhHayKhong == 0;
				if (flag4)
				{
					this.ThuocTinhSoLuong = int.Parse(text.Substring(7, 2));
				}
				else
				{
					this.ThuocTinhSoLuong = int.Parse(text) - int.Parse(text.Substring(0, 3)) * 10000000;
				}
				break;
			}
			}
		}

		// Token: 0x04000546 RID: 1350
		private int int_0;

		// Token: 0x04000547 RID: 1351
		private int int_1;

		// Token: 0x04000548 RID: 1352
		private int int_2;

		// Token: 0x04000549 RID: 1353
		private int int_3;
	}
}
