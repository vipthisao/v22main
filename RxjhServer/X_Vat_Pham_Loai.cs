using System;
using System.Collections.Generic;
using RxjhServer.HelperTools;
using RxjhServer.Network;

namespace RxjhServer
{
	// Token: 0x0200012F RID: 303
	public class X_Vat_Pham_Loai : IDisposable
	{
		// Token: 0x170006BE RID: 1726
		// (get) Token: 0x0600190D RID: 6413 RVA: 0x001FCB50 File Offset: 0x001FAD50
		// (set) Token: 0x0600190E RID: 6414 RVA: 0x00008210 File Offset: 0x00006410
		public bool Vat_Pham_Khoa_Lai
		{
			get
			{
				bool flag;
				try
				{
					byte[] array = new byte[2];
					Buffer.BlockCopy(this.VatPham_byte, 72, array, 0, 1);
					flag = Buffer.ToInt16(array, 0) != 0;
				}
				catch (Exception)
				{
					flag = false;
				}
				return flag;
			}
			set
			{
				this._Vat_Pham_Khoa_Lai = value;
			}
		}

		// Token: 0x170006BF RID: 1727
		// (get) Token: 0x0600190F RID: 6415 RVA: 0x001FCBA4 File Offset: 0x001FADA4
		public long GetItemGlobal_ID
		{
			get
			{
				return BitConverter.ToInt64(this.VatPham_byte, 0);
			}
		}

		// Token: 0x170006C0 RID: 1728
		// (get) Token: 0x06001910 RID: 6416 RVA: 0x001FCBC4 File Offset: 0x001FADC4
		public long GetVatPham_ID
		{
			get
			{
				return (long)Buffer.ToInt32(this.VatPham_byte, 8);
			}
		}

		// Token: 0x170006C1 RID: 1729
		// (get) Token: 0x06001911 RID: 6417 RVA: 0x001FCBE4 File Offset: 0x001FADE4
		public int FLD_Intrgration
		{
			get
			{
				try
				{
					bool flag = this.GetVatPham_ID != 0L;
					if (flag)
					{
						return World.Itme[(int)this.GetVatPham_ID].FLD_INTEGRATION;
					}
				}
				catch
				{
				}
				return 0;
			}
		}

		// Token: 0x170006C2 RID: 1730
		// (get) Token: 0x06001912 RID: 6418 RVA: 0x001FCC38 File Offset: 0x001FAE38
		public int FLD_SERIES
		{
			get
			{
				try
				{
					bool flag = this.GetVatPham_ID != 0L;
					if (flag)
					{
						return World.Itme[(int)this.GetVatPham_ID].FLD_SERIES;
					}
				}
				catch
				{
				}
				return 0;
			}
		}

		// Token: 0x170006C3 RID: 1731
		// (get) Token: 0x06001913 RID: 6419 RVA: 0x001FCC8C File Offset: 0x001FAE8C
		public int GetVatPhamSoLuong
		{
			get
			{
				return Buffer.ToInt32(this.VatPham_byte, 12);
			}
		}

		// Token: 0x170006C4 RID: 1732
		// (get) Token: 0x06001914 RID: 6420 RVA: 0x001FCCAC File Offset: 0x001FAEAC
		// (set) Token: 0x06001915 RID: 6421 RVA: 0x0000821A File Offset: 0x0000641A
		public string VatPhamstring
		{
			get
			{
				return this.DatDuocVatPhamstring();
			}
			set
			{
				this._VatPhamstring = value;
			}
		}

		// Token: 0x170006C5 RID: 1733
		// (get) Token: 0x06001916 RID: 6422 RVA: 0x001FCCC4 File Offset: 0x001FAEC4
		// (set) Token: 0x06001917 RID: 6423 RVA: 0x00008224 File Offset: 0x00006424
		public int VatPhamViTri
		{
			get
			{
				return this._VatPhamViTri;
			}
			set
			{
				this._VatPhamViTri = value;
			}
		}

		// Token: 0x170006C6 RID: 1734
		// (get) Token: 0x06001918 RID: 6424 RVA: 0x001FCCDC File Offset: 0x001FAEDC
		public int VatPhamLoaiHinh
		{
			get
			{
				return this.DatDuocVatPhamLoaiHinh();
			}
		}

		// Token: 0x170006C7 RID: 1735
		// (get) Token: 0x06001919 RID: 6425 RVA: 0x001FCCF4 File Offset: 0x001FAEF4
		public int VatPham_TrongLuong1Cai
		{
			get
			{
				return this.DatDuocVatPham_TrongLuong1Cai();
			}
		}

		// Token: 0x170006C8 RID: 1736
		// (get) Token: 0x0600191A RID: 6426 RVA: 0x001FCD0C File Offset: 0x001FAF0C
		public int VatPham_TongTrongLuong
		{
			get
			{
				return this.method_0();
			}
		}

		// Token: 0x170006C9 RID: 1737
		// (get) Token: 0x0600191B RID: 6427 RVA: 0x001FCD24 File Offset: 0x001FAF24
		// (set) Token: 0x0600191C RID: 6428 RVA: 0x0000822E File Offset: 0x0000642E
		public byte[] VatPham_byte
		{
			get
			{
				return this._VatPham_byte;
			}
			set
			{
				this.Lock_Move = false;
				this._VatPham_byte = value;
			}
		}

		// Token: 0x170006CA RID: 1738
		// (get) Token: 0x0600191D RID: 6429 RVA: 0x001FCD3C File Offset: 0x001FAF3C
		// (set) Token: 0x0600191E RID: 6430 RVA: 0x0000823F File Offset: 0x0000643F
		public byte[] VatPhamSoLuong
		{
			get
			{
				return this.DatDuocVatPhamSoLuong();
			}
			set
			{
				this.ThietLap_VatPhamSoLuong(value);
			}
		}

		// Token: 0x170006CB RID: 1739
		// (get) Token: 0x0600191F RID: 6431 RVA: 0x001FCD54 File Offset: 0x001FAF54
		// (set) Token: 0x06001920 RID: 6432 RVA: 0x0000824A File Offset: 0x0000644A
		public byte[] VatPham_ID
		{
			get
			{
				return this.DatDuocVatPham_ID();
			}
			set
			{
				this.ThietLapVatPham_ID(value);
			}
		}

		// Token: 0x170006CC RID: 1740
		// (get) Token: 0x06001921 RID: 6433 RVA: 0x001FCD6C File Offset: 0x001FAF6C
		public byte[] ItemGlobal_ID
		{
			get
			{
				return this.DatDuocGlobal_ID();
			}
		}

		// Token: 0x170006CD RID: 1741
		// (get) Token: 0x06001922 RID: 6434 RVA: 0x001FCD84 File Offset: 0x001FAF84
		public byte[] VatPham_ThuocTinh
		{
			get
			{
				return this.DatDuocVatPham_ThuocTinh();
			}
		}

		// Token: 0x170006CE RID: 1742
		// (get) Token: 0x06001923 RID: 6435 RVA: 0x001FCD9C File Offset: 0x001FAF9C
		// (set) Token: 0x06001924 RID: 6436 RVA: 0x00008255 File Offset: 0x00006455
		public Itimesx ThuocTinh1
		{
			get
			{
				byte[] array = new byte[4];
				Buffer.BlockCopy(this.VatPham_byte, 20, array, 0, 4);
				this._ThuocTinh1 = new Itimesx(array);
				return this._ThuocTinh1;
			}
			set
			{
				this._ThuocTinh1 = value;
			}
		}

		// Token: 0x170006CF RID: 1743
		// (get) Token: 0x06001925 RID: 6437 RVA: 0x001FCDD8 File Offset: 0x001FAFD8
		// (set) Token: 0x06001926 RID: 6438 RVA: 0x0000825F File Offset: 0x0000645F
		public Itimesx ThuocTinh2
		{
			get
			{
				byte[] array = new byte[4];
				Buffer.BlockCopy(this.VatPham_byte, 24, array, 0, 4);
				this._ThuocTinh2 = new Itimesx(array);
				return this._ThuocTinh2;
			}
			set
			{
				this._ThuocTinh2 = value;
			}
		}

		// Token: 0x170006D0 RID: 1744
		// (get) Token: 0x06001927 RID: 6439 RVA: 0x001FCE14 File Offset: 0x001FB014
		// (set) Token: 0x06001928 RID: 6440 RVA: 0x00008269 File Offset: 0x00006469
		public Itimesx ThuocTinh3
		{
			get
			{
				byte[] array = new byte[4];
				Buffer.BlockCopy(this.VatPham_byte, 28, array, 0, 4);
				this._ThuocTinh3 = new Itimesx(array);
				return this._ThuocTinh3;
			}
			set
			{
				this._ThuocTinh3 = value;
			}
		}

		// Token: 0x170006D1 RID: 1745
		// (get) Token: 0x06001929 RID: 6441 RVA: 0x001FCE50 File Offset: 0x001FB050
		// (set) Token: 0x0600192A RID: 6442 RVA: 0x00008273 File Offset: 0x00006473
		public Itimesx ThuocTinh4
		{
			get
			{
				byte[] array = new byte[4];
				Buffer.BlockCopy(this.VatPham_byte, 32, array, 0, 4);
				this._ThuocTinh4 = new Itimesx(array);
				return this._ThuocTinh4;
			}
			set
			{
				this._ThuocTinh4 = value;
			}
		}

		// Token: 0x170006D2 RID: 1746
		// (get) Token: 0x0600192B RID: 6443 RVA: 0x001FCE8C File Offset: 0x001FB08C
		// (set) Token: 0x0600192C RID: 6444 RVA: 0x0000827D File Offset: 0x0000647D
		public int Vat_Pham_Luc_Phong_Ngu
		{
			get
			{
				return this._Vat_Pham_Luc_Phong_Ngu;
			}
			set
			{
				this._Vat_Pham_Luc_Phong_Ngu = value;
			}
		}

		// Token: 0x170006D3 RID: 1747
		// (get) Token: 0x0600192D RID: 6445 RVA: 0x001FCEA4 File Offset: 0x001FB0A4
		// (set) Token: 0x0600192E RID: 6446 RVA: 0x00008287 File Offset: 0x00006487
		public int Vat_Pham_Chong_Lai_Quai_Luc_Phong_Ngu
		{
			get
			{
				return this._Vat_Pham_Chong_Lai_Quai_Luc_Phong_Ngu;
			}
			set
			{
				this._Vat_Pham_Chong_Lai_Quai_Luc_Phong_Ngu = value;
			}
		}

		// Token: 0x170006D4 RID: 1748
		// (get) Token: 0x0600192F RID: 6447 RVA: 0x001FCEBC File Offset: 0x001FB0BC
		// (set) Token: 0x06001930 RID: 6448 RVA: 0x00008291 File Offset: 0x00006491
		public int Vat_Pham_Chong_Lai_Quai_Luc_Cong_Kich
		{
			get
			{
				return this._Vat_Pham_Chong_Lai_Quai_Luc_Cong_Kich;
			}
			set
			{
				this._Vat_Pham_Chong_Lai_Quai_Luc_Cong_Kich = value;
			}
		}

		// Token: 0x170006D5 RID: 1749
		// (get) Token: 0x06001931 RID: 6449 RVA: 0x001FCED4 File Offset: 0x001FB0D4
		// (set) Token: 0x06001932 RID: 6450 RVA: 0x0000829B File Offset: 0x0000649B
		public int Vat_Pham_Trung_Cap_Phu_Hon_ThemVao_ThucTinh
		{
			get
			{
				return this._Vat_Pham_Trung_Cap_Phu_Hon_ThemVao_ThucTinh;
			}
			set
			{
				this._Vat_Pham_Trung_Cap_Phu_Hon_ThemVao_ThucTinh = value;
			}
		}

		// Token: 0x170006D6 RID: 1750
		// (get) Token: 0x06001933 RID: 6451 RVA: 0x001FCEEC File Offset: 0x001FB0EC
		// (set) Token: 0x06001934 RID: 6452 RVA: 0x000082A5 File Offset: 0x000064A5
		public int Vat_Pham_Luc_Cong_Kich
		{
			get
			{
				return this._Vat_Pham_Luc_Cong_Kich;
			}
			set
			{
				this._Vat_Pham_Luc_Cong_Kich = value;
			}
		}

		// Token: 0x170006D7 RID: 1751
		// (get) Token: 0x06001935 RID: 6453 RVA: 0x001FCF04 File Offset: 0x001FB104
		// (set) Token: 0x06001936 RID: 6454 RVA: 0x000082AF File Offset: 0x000064AF
		public int Vat_Pham_Luc_Cong_KichMAX
		{
			get
			{
				return this._Vat_Pham_Luc_Cong_KichMAX;
			}
			set
			{
				this._Vat_Pham_Luc_Cong_KichMAX = value;
			}
		}

		// Token: 0x170006D8 RID: 1752
		// (get) Token: 0x06001937 RID: 6455 RVA: 0x001FCF1C File Offset: 0x001FB11C
		// (set) Token: 0x06001938 RID: 6456 RVA: 0x000082B9 File Offset: 0x000064B9
		public int VatPham_ThuocTinh_LaChan_GiaTang
		{
			get
			{
				return this._VatPham_ThuocTinh_LaChan_GiaTang;
			}
			set
			{
				this._VatPham_ThuocTinh_LaChan_GiaTang = value;
			}
		}

		// Token: 0x170006D9 RID: 1753
		// (get) Token: 0x06001939 RID: 6457 RVA: 0x001FCF34 File Offset: 0x001FB134
		// (set) Token: 0x0600193A RID: 6458 RVA: 0x000082C3 File Offset: 0x000064C3
		public int VatPham_ThuocTinh_Manh_Loai_Hinh
		{
			get
			{
				return this._VatPham_ThuocTinh_Manh_Loai_Hinh;
			}
			set
			{
				this._VatPham_ThuocTinh_Manh_Loai_Hinh = value;
			}
		}

		// Token: 0x170006DA RID: 1754
		// (get) Token: 0x0600193B RID: 6459 RVA: 0x001FCF4C File Offset: 0x001FB14C
		// (set) Token: 0x0600193C RID: 6460 RVA: 0x000082CD File Offset: 0x000064CD
		public int VatPham_ThuocTinh_Manh
		{
			get
			{
				return this._VatPham_ThuocTinh_Manh;
			}
			set
			{
				this._VatPham_ThuocTinh_Manh = value;
			}
		}

		// Token: 0x170006DB RID: 1755
		// (get) Token: 0x0600193D RID: 6461 RVA: 0x001FCF64 File Offset: 0x001FB164
		// (set) Token: 0x0600193E RID: 6462 RVA: 0x000082D7 File Offset: 0x000064D7
		public int Get_Element_Type
		{
			get
			{
				return this._Get_Element_Type;
			}
			set
			{
				this._Get_Element_Type = value;
			}
		}

		// Token: 0x170006DC RID: 1756
		// (get) Token: 0x0600193F RID: 6463 RVA: 0x001FCF7C File Offset: 0x001FB17C
		// (set) Token: 0x06001940 RID: 6464 RVA: 0x000082E1 File Offset: 0x000064E1
		public int Get_Element_Level
		{
			get
			{
				return this._Get_Element_Level;
			}
			set
			{
				this._Get_Element_Level = value;
			}
		}

		// Token: 0x170006DD RID: 1757
		// (get) Token: 0x06001941 RID: 6465 RVA: 0x001FCF94 File Offset: 0x001FB194
		// (set) Token: 0x06001942 RID: 6466 RVA: 0x000082EB File Offset: 0x000064EB
		public int VatPham_ThuocTinh_LucCongKich_GiaTang
		{
			get
			{
				return this._VatPham_ThuocTinh_LucCongKich_GiaTang;
			}
			set
			{
				this._VatPham_ThuocTinh_LucCongKich_GiaTang = value;
			}
		}

		// Token: 0x170006DE RID: 1758
		// (get) Token: 0x06001943 RID: 6467 RVA: 0x001FCFAC File Offset: 0x001FB1AC
		// (set) Token: 0x06001944 RID: 6468 RVA: 0x000082F5 File Offset: 0x000064F5
		public int Vat_Pham_Luc_Cong_KichNew
		{
			get
			{
				return this._Vat_Pham_Luc_Cong_KichNew;
			}
			set
			{
				this._Vat_Pham_Luc_Cong_KichNew = value;
			}
		}

		// Token: 0x170006DF RID: 1759
		// (get) Token: 0x06001945 RID: 6469 RVA: 0x001FCFC4 File Offset: 0x001FB1C4
		// (set) Token: 0x06001946 RID: 6470 RVA: 0x000082FF File Offset: 0x000064FF
		public int Vat_Pham_Luc_Cong_KichMaxNew
		{
			get
			{
				return this._Vat_Pham_Luc_Cong_KichMaxNew;
			}
			set
			{
				this._Vat_Pham_Luc_Cong_KichMaxNew = value;
			}
		}

		// Token: 0x170006E0 RID: 1760
		// (get) Token: 0x06001947 RID: 6471 RVA: 0x001FCFDC File Offset: 0x001FB1DC
		// (set) Token: 0x06001948 RID: 6472 RVA: 0x00008309 File Offset: 0x00006509
		public int VatPham_ThuocTinh_LucPhongNgu_GiaTang
		{
			get
			{
				return this._VatPham_ThuocTinh_LucPhongNgu_GiaTang;
			}
			set
			{
				this._VatPham_ThuocTinh_LucPhongNgu_GiaTang = value;
			}
		}

		// Token: 0x170006E1 RID: 1761
		// (get) Token: 0x06001949 RID: 6473 RVA: 0x001FCFF4 File Offset: 0x001FB1F4
		// (set) Token: 0x0600194A RID: 6474 RVA: 0x00008313 File Offset: 0x00006513
		public int Vat_Pham_Luc_Phong_NguNew
		{
			get
			{
				return this._Vat_Pham_Luc_Phong_NguNew;
			}
			set
			{
				this._Vat_Pham_Luc_Phong_NguNew = value;
			}
		}

		// Token: 0x170006E2 RID: 1762
		// (get) Token: 0x0600194B RID: 6475 RVA: 0x001FD00C File Offset: 0x001FB20C
		// (set) Token: 0x0600194C RID: 6476 RVA: 0x0000831D File Offset: 0x0000651D
		public int VatPham_ThuocTinh_SinhMenhLuc_GiaTang
		{
			get
			{
				return this._VatPham_ThuocTinh_SinhMenhLuc_GiaTang;
			}
			set
			{
				this._VatPham_ThuocTinh_SinhMenhLuc_GiaTang = value;
			}
		}

		// Token: 0x170006E3 RID: 1763
		// (get) Token: 0x0600194D RID: 6477 RVA: 0x001FD024 File Offset: 0x001FB224
		// (set) Token: 0x0600194E RID: 6478 RVA: 0x00008327 File Offset: 0x00006527
		public int VatPham_ThuocTinh_TangKhaNangHoiPhuc_LaChan
		{
			get
			{
				return this._VatPham_ThuocTinh_TangKhaNangHoiPhuc_LaChan;
			}
			set
			{
				this._VatPham_ThuocTinh_TangKhaNangHoiPhuc_LaChan = value;
			}
		}

		// Token: 0x170006E4 RID: 1764
		// (get) Token: 0x0600194F RID: 6479 RVA: 0x001FD03C File Offset: 0x001FB23C
		// (set) Token: 0x06001950 RID: 6480 RVA: 0x00008331 File Offset: 0x00006531
		public int VatPham_ThuocTinh_NoiCong_Luc_GiaTang
		{
			get
			{
				return this._VatPham_ThuocTinh_NoiCong_Luc_GiaTang;
			}
			set
			{
				this._VatPham_ThuocTinh_NoiCong_Luc_GiaTang = value;
			}
		}

		// Token: 0x170006E5 RID: 1765
		// (get) Token: 0x06001951 RID: 6481 RVA: 0x001FD054 File Offset: 0x001FB254
		// (set) Token: 0x06001952 RID: 6482 RVA: 0x0000833B File Offset: 0x0000653B
		public int VatPham_ThuocTinh_TiLeChinhXac_GiaTang
		{
			get
			{
				return this._VatPham_ThuocTinh_TiLeChinhXac_GiaTang;
			}
			set
			{
				this._VatPham_ThuocTinh_TiLeChinhXac_GiaTang = value;
			}
		}

		// Token: 0x170006E6 RID: 1766
		// (get) Token: 0x06001953 RID: 6483 RVA: 0x001FD06C File Offset: 0x001FB26C
		// (set) Token: 0x06001954 RID: 6484 RVA: 0x00008345 File Offset: 0x00006545
		public int VatPham_ThuocTinh_NeTranh_Suat_GiaTang
		{
			get
			{
				return this._VatPham_ThuocTinh_NeTranh_Suat_GiaTang;
			}
			set
			{
				this._VatPham_ThuocTinh_NeTranh_Suat_GiaTang = value;
			}
		}

		// Token: 0x170006E7 RID: 1767
		// (get) Token: 0x06001955 RID: 6485 RVA: 0x001FD084 File Offset: 0x001FB284
		// (set) Token: 0x06001956 RID: 6486 RVA: 0x0000834F File Offset: 0x0000654F
		public int VatPham_ThuocTinh_VoCong_LucCongKich
		{
			get
			{
				return this._VatPham_ThuocTinh_VoCong_LucCongKich;
			}
			set
			{
				this._VatPham_ThuocTinh_VoCong_LucCongKich = value;
			}
		}

		// Token: 0x170006E8 RID: 1768
		// (get) Token: 0x06001957 RID: 6487 RVA: 0x001FD09C File Offset: 0x001FB29C
		// (set) Token: 0x06001958 RID: 6488 RVA: 0x00008359 File Offset: 0x00006559
		public int VatPham_ThuocTinh_VoCong_LucCongKichNew
		{
			get
			{
				return this._VatPham_ThuocTinh_VoCong_LucCongKichNew;
			}
			set
			{
				this._VatPham_ThuocTinh_VoCong_LucCongKichNew = value;
			}
		}

		// Token: 0x170006E9 RID: 1769
		// (get) Token: 0x06001959 RID: 6489 RVA: 0x001FD0B4 File Offset: 0x001FB2B4
		// (set) Token: 0x0600195A RID: 6490 RVA: 0x00008363 File Offset: 0x00006563
		public double VatPham_ThuocTinh_GiamXuong_TiLePhanTram_CongKich
		{
			get
			{
				return this._VatPham_ThuocTinh_GiamXuong_TiLePhanTram_CongKich;
			}
			set
			{
				this._VatPham_ThuocTinh_GiamXuong_TiLePhanTram_CongKich = value;
			}
		}

		// Token: 0x170006EA RID: 1770
		// (get) Token: 0x0600195B RID: 6491 RVA: 0x001FD0CC File Offset: 0x001FB2CC
		// (set) Token: 0x0600195C RID: 6492 RVA: 0x0000836D File Offset: 0x0000656D
		public double VatPham_ThuocTinh_GiamXuong_TiLePhanTram_PhongNgu
		{
			get
			{
				return this._VatPham_ThuocTinh_GiamXuong_TiLePhanTram_PhongNgu;
			}
			set
			{
				this._VatPham_ThuocTinh_GiamXuong_TiLePhanTram_PhongNgu = value;
			}
		}

		// Token: 0x170006EB RID: 1771
		// (get) Token: 0x0600195D RID: 6493 RVA: 0x001FD0E4 File Offset: 0x001FB2E4
		// (set) Token: 0x0600195E RID: 6494 RVA: 0x00008377 File Offset: 0x00006577
		public double VatPham_ThuocTinh_GiaTang_TiLe_PhanTram_TrungDich
		{
			get
			{
				return this._VatPham_ThuocTinh_GiaTang_TiLe_PhanTram_TrungDich;
			}
			set
			{
				this._VatPham_ThuocTinh_GiaTang_TiLe_PhanTram_TrungDich = value;
			}
		}

		// Token: 0x170006EC RID: 1772
		// (get) Token: 0x0600195F RID: 6495 RVA: 0x001FD0FC File Offset: 0x001FB2FC
		// (set) Token: 0x06001960 RID: 6496 RVA: 0x00008381 File Offset: 0x00006581
		public double VatPham_ThuocTinh_Gia_Tang_TiLe_PhanTram_NeTranh
		{
			get
			{
				return this._VatPham_ThuocTinh_Gia_Tang_TiLe_PhanTram_NeTranh;
			}
			set
			{
				this._VatPham_ThuocTinh_Gia_Tang_TiLe_PhanTram_NeTranh = value;
			}
		}

		// Token: 0x170006ED RID: 1773
		// (get) Token: 0x06001961 RID: 6497 RVA: 0x001FD114 File Offset: 0x001FB314
		// (set) Token: 0x06001962 RID: 6498 RVA: 0x0000838B File Offset: 0x0000658B
		public double VatPham_ThuocTinh_BanDau_HoaPhanNo_XacSuat_TiLe_PhanTram
		{
			get
			{
				return this._VatPham_ThuocTinh_BanDau_HoaPhanNo_XacSuat_TiLe_PhanTram;
			}
			set
			{
				this._VatPham_ThuocTinh_BanDau_HoaPhanNo_XacSuat_TiLe_PhanTram = value;
			}
		}

		// Token: 0x170006EE RID: 1774
		// (get) Token: 0x06001963 RID: 6499 RVA: 0x001FD12C File Offset: 0x001FB32C
		// (set) Token: 0x06001964 RID: 6500 RVA: 0x00008395 File Offset: 0x00006595
		public int VatPham_ThuocTinh_PhanNo_GiaTri_GiaTang
		{
			get
			{
				return this._VatPham_ThuocTinh_PhanNo_GiaTri_GiaTang;
			}
			set
			{
				this._VatPham_ThuocTinh_PhanNo_GiaTri_GiaTang = value;
			}
		}

		// Token: 0x170006EF RID: 1775
		// (get) Token: 0x06001965 RID: 6501 RVA: 0x001FD144 File Offset: 0x001FB344
		// (set) Token: 0x06001966 RID: 6502 RVA: 0x0000839F File Offset: 0x0000659F
		public int VatPham_ThuocTinh_GiamDi_NeTranh_DoiThu
		{
			get
			{
				return this._VatPham_ThuocTinh_GiamDi_NeTranh_DoiThu;
			}
			set
			{
				this._VatPham_ThuocTinh_GiamDi_NeTranh_DoiThu = value;
			}
		}

		// Token: 0x170006F0 RID: 1776
		// (get) Token: 0x06001967 RID: 6503 RVA: 0x001FD15C File Offset: 0x001FB35C
		// (set) Token: 0x06001968 RID: 6504 RVA: 0x000083A9 File Offset: 0x000065A9
		public int VatPham_ThuocTinh_ToanBo_KhiCong_DangCap_GiaTang
		{
			get
			{
				return this._VatPham_ThuocTinh_ToanBo_KhiCong_DangCap_GiaTang;
			}
			set
			{
				this._VatPham_ThuocTinh_ToanBo_KhiCong_DangCap_GiaTang = value;
			}
		}

		// Token: 0x170006F1 RID: 1777
		// (get) Token: 0x06001969 RID: 6505 RVA: 0x001FD174 File Offset: 0x001FB374
		// (set) Token: 0x0600196A RID: 6506 RVA: 0x000083B3 File Offset: 0x000065B3
		public int VatPham_ThuocTinh_ThemVao_DAO_LucPhachHoaSon
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_DAO_LucPhachHoaSon;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_DAO_LucPhachHoaSon = value;
			}
		}

		// Token: 0x170006F2 RID: 1778
		// (get) Token: 0x0600196B RID: 6507 RVA: 0x001FD18C File Offset: 0x001FB38C
		// (set) Token: 0x0600196C RID: 6508 RVA: 0x000083BD File Offset: 0x000065BD
		public int VatPham_ThuocTinh_ThemVao_DAO_NhiepHonNhatKich
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_DAO_NhiepHonNhatKich;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_DAO_NhiepHonNhatKich = value;
			}
		}

		// Token: 0x170006F3 RID: 1779
		// (get) Token: 0x0600196D RID: 6509 RVA: 0x001FD1A4 File Offset: 0x001FB3A4
		// (set) Token: 0x0600196E RID: 6510 RVA: 0x000083C7 File Offset: 0x000065C7
		public int VatPham_ThuocTinh_ThemVao_DAO_LienHoanPhiVu
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_DAO_LienHoanPhiVu;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_DAO_LienHoanPhiVu = value;
			}
		}

		// Token: 0x170006F4 RID: 1780
		// (get) Token: 0x0600196F RID: 6511 RVA: 0x001FD1BC File Offset: 0x001FB3BC
		// (set) Token: 0x06001970 RID: 6512 RVA: 0x000083D1 File Offset: 0x000065D1
		public int VatPham_ThuocTinh_ThemVao_ThangThien_3_HoaLong_ChiHoa
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_ThangThien_3_HoaLong_ChiHoa;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_ThangThien_3_HoaLong_ChiHoa = value;
			}
		}

		// Token: 0x170006F5 RID: 1781
		// (get) Token: 0x06001971 RID: 6513 RVA: 0x001FD1D4 File Offset: 0x001FB3D4
		// (set) Token: 0x06001972 RID: 6514 RVA: 0x000083DB File Offset: 0x000065DB
		public int VatPham_ThuocTinh_ThemVao_DAO_CuongPhong_VanPha
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_DAO_CuongPhong_VanPha;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_DAO_CuongPhong_VanPha = value;
			}
		}

		// Token: 0x170006F6 RID: 1782
		// (get) Token: 0x06001973 RID: 6515 RVA: 0x001FD1EC File Offset: 0x001FB3EC
		// (set) Token: 0x06001974 RID: 6516 RVA: 0x000083E5 File Offset: 0x000065E5
		public int VatPham_ThuocTinh_ThemVao_DAO_TuLuong_ThienCan
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_DAO_TuLuong_ThienCan;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_DAO_TuLuong_ThienCan = value;
			}
		}

		// Token: 0x170006F7 RID: 1783
		// (get) Token: 0x06001975 RID: 6517 RVA: 0x001FD204 File Offset: 0x001FB404
		// (set) Token: 0x06001976 RID: 6518 RVA: 0x000083EF File Offset: 0x000065EF
		public int VatPham_ThuocTinh_ThemVao_DAO_BaKhi_PhaGiap
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_DAO_BaKhi_PhaGiap;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_DAO_BaKhi_PhaGiap = value;
			}
		}

		// Token: 0x170006F8 RID: 1784
		// (get) Token: 0x06001977 RID: 6519 RVA: 0x001FD21C File Offset: 0x001FB41C
		// (set) Token: 0x06001978 RID: 6520 RVA: 0x000083F9 File Offset: 0x000065F9
		public int VatPham_ThuocTinh_ThemVao_DAO_ChanVu_TuyetKich
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_DAO_ChanVu_TuyetKich;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_DAO_ChanVu_TuyetKich = value;
			}
		}

		// Token: 0x170006F9 RID: 1785
		// (get) Token: 0x06001979 RID: 6521 RVA: 0x001FD234 File Offset: 0x001FB434
		// (set) Token: 0x0600197A RID: 6522 RVA: 0x00008403 File Offset: 0x00006603
		public int VatPham_ThuocTinh_ThemVao_DAO_AmAnh_TuyetSat
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_DAO_AmAnh_TuyetSat;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_DAO_AmAnh_TuyetSat = value;
			}
		}

		// Token: 0x170006FA RID: 1786
		// (get) Token: 0x0600197B RID: 6523 RVA: 0x001FD24C File Offset: 0x001FB44C
		// (set) Token: 0x0600197C RID: 6524 RVA: 0x0000840D File Offset: 0x0000660D
		public int VatPham_ThuocTinh_ThemVao_DAO_OnNhu_ThaiSon
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_DAO_OnNhu_ThaiSon;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_DAO_OnNhu_ThaiSon = value;
			}
		}

		// Token: 0x170006FB RID: 1787
		// (get) Token: 0x0600197D RID: 6525 RVA: 0x001FD264 File Offset: 0x001FB464
		// (set) Token: 0x0600197E RID: 6526 RVA: 0x00008417 File Offset: 0x00006617
		public int VatPham_ThuocTinh_ThemVao_DAO_LuuQuang_LoanVu
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_DAO_LuuQuang_LoanVu;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_DAO_LuuQuang_LoanVu = value;
			}
		}

		// Token: 0x170006FC RID: 1788
		// (get) Token: 0x0600197F RID: 6527 RVA: 0x001FD27C File Offset: 0x001FB47C
		// (set) Token: 0x06001980 RID: 6528 RVA: 0x00008421 File Offset: 0x00006621
		public int VatPham_ThuocTinh_ThemVao_DAO_ManhLongSatTran
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_DAO_ManhLongSatTran;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_DAO_ManhLongSatTran = value;
			}
		}

		// Token: 0x170006FD RID: 1789
		// (get) Token: 0x06001981 RID: 6529 RVA: 0x001FD294 File Offset: 0x001FB494
		// (set) Token: 0x06001982 RID: 6530 RVA: 0x0000842B File Offset: 0x0000662B
		public int VatPham_ThuocTinh_ThemVao_KIEM_TruongHong_QuanNhat
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_KIEM_TruongHong_QuanNhat;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_KIEM_TruongHong_QuanNhat = value;
			}
		}

		// Token: 0x170006FE RID: 1790
		// (get) Token: 0x06001983 RID: 6531 RVA: 0x001FD2AC File Offset: 0x001FB4AC
		// (set) Token: 0x06001984 RID: 6532 RVA: 0x00008435 File Offset: 0x00006635
		public int VatPham_ThuocTinh_ThemVao_KIEM_BachBien_ThanHanh
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_KIEM_BachBien_ThanHanh;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_KIEM_BachBien_ThanHanh = value;
			}
		}

		// Token: 0x170006FF RID: 1791
		// (get) Token: 0x06001985 RID: 6533 RVA: 0x001FD2C4 File Offset: 0x001FB4C4
		// (set) Token: 0x06001986 RID: 6534 RVA: 0x0000843F File Offset: 0x0000663F
		public int VatPham_ThuocTinh_ThemVao_KIEM_LienHoanPhiVu
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_KIEM_LienHoanPhiVu;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_KIEM_LienHoanPhiVu = value;
			}
		}

		// Token: 0x17000700 RID: 1792
		// (get) Token: 0x06001987 RID: 6535 RVA: 0x001FD2DC File Offset: 0x001FB4DC
		// (set) Token: 0x06001988 RID: 6536 RVA: 0x00008449 File Offset: 0x00006649
		public int VatPham_ThuocTinh_ThemVao_KIEM_PhaThien_NhatKiem
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_KIEM_PhaThien_NhatKiem;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_KIEM_PhaThien_NhatKiem = value;
			}
		}

		// Token: 0x17000701 RID: 1793
		// (get) Token: 0x06001989 RID: 6537 RVA: 0x001FD2F4 File Offset: 0x001FB4F4
		// (set) Token: 0x0600198A RID: 6538 RVA: 0x00008453 File Offset: 0x00006653
		public int VatPham_ThuocTinh_ThemVao_KIEM_CuongPhong_VanPha
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_KIEM_CuongPhong_VanPha;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_KIEM_CuongPhong_VanPha = value;
			}
		}

		// Token: 0x17000702 RID: 1794
		// (get) Token: 0x0600198B RID: 6539 RVA: 0x001FD30C File Offset: 0x001FB50C
		// (set) Token: 0x0600198C RID: 6540 RVA: 0x0000845D File Offset: 0x0000665D
		public int VatPham_ThuocTinh_ThemVao_ThangThien_1_HoThan_CuongKhi
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_ThangThien_1_HoThan_CuongKhi;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_ThangThien_1_HoThan_CuongKhi = value;
			}
		}

		// Token: 0x17000703 RID: 1795
		// (get) Token: 0x0600198D RID: 6541 RVA: 0x001FD324 File Offset: 0x001FB524
		// (set) Token: 0x0600198E RID: 6542 RVA: 0x00008467 File Offset: 0x00006667
		public int VatPham_ThuocTinh_ThemVao_KIEM_DiHoa_TiepMoc
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_KIEM_DiHoa_TiepMoc;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_KIEM_DiHoa_TiepMoc = value;
			}
		}

		// Token: 0x17000704 RID: 1796
		// (get) Token: 0x0600198F RID: 6543 RVA: 0x001FD33C File Offset: 0x001FB53C
		// (set) Token: 0x06001990 RID: 6544 RVA: 0x00008471 File Offset: 0x00006671
		public int VatPham_ThuocTinh_ThemVao_KIEM_HoiLieu_ThanPhap
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_KIEM_HoiLieu_ThanPhap;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_KIEM_HoiLieu_ThanPhap = value;
			}
		}

		// Token: 0x17000705 RID: 1797
		// (get) Token: 0x06001991 RID: 6545 RVA: 0x001FD354 File Offset: 0x001FB554
		// (set) Token: 0x06001992 RID: 6546 RVA: 0x0000847B File Offset: 0x0000667B
		public int VatPham_ThuocTinh_ThemVao_KIEM_NoHai_CuongLan
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_KIEM_NoHai_CuongLan;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_KIEM_NoHai_CuongLan = value;
			}
		}

		// Token: 0x17000706 RID: 1798
		// (get) Token: 0x06001993 RID: 6547 RVA: 0x001FD36C File Offset: 0x001FB56C
		// (set) Token: 0x06001994 RID: 6548 RVA: 0x00008485 File Offset: 0x00006685
		public int VatPham_ThuocTinh_ThemVao_KIEM_TrungQuan_NhatNo
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_KIEM_TrungQuan_NhatNo;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_KIEM_TrungQuan_NhatNo = value;
			}
		}

		// Token: 0x17000707 RID: 1799
		// (get) Token: 0x06001995 RID: 6549 RVA: 0x001FD384 File Offset: 0x001FB584
		// (set) Token: 0x06001996 RID: 6550 RVA: 0x0000848F File Offset: 0x0000668F
		public int VatPham_ThuocTinh_ThemVao_KIEM_VoKien_BatToi
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_KIEM_VoKien_BatToi;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_KIEM_VoKien_BatToi = value;
			}
		}

		// Token: 0x17000708 RID: 1800
		// (get) Token: 0x06001997 RID: 6551 RVA: 0x001FD39C File Offset: 0x001FB59C
		// (set) Token: 0x06001998 RID: 6552 RVA: 0x00008499 File Offset: 0x00006699
		public int VatPham_ThuocTinh_ThemVao_KIEM_ThuaThang_TruyKich
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_KIEM_ThuaThang_TruyKich;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_KIEM_ThuaThang_TruyKich = value;
			}
		}

		// Token: 0x17000709 RID: 1801
		// (get) Token: 0x06001999 RID: 6553 RVA: 0x001FD3B4 File Offset: 0x001FB5B4
		// (set) Token: 0x0600199A RID: 6554 RVA: 0x000084A3 File Offset: 0x000066A3
		public int VatPham_ThuocTinh_ThemVao_THUONG_KimChung_TraoKhi
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_THUONG_KimChung_TraoKhi;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_THUONG_KimChung_TraoKhi = value;
			}
		}

		// Token: 0x1700070A RID: 1802
		// (get) Token: 0x0600199B RID: 6555 RVA: 0x001FD3CC File Offset: 0x001FB5CC
		// (set) Token: 0x0600199C RID: 6556 RVA: 0x000084AD File Offset: 0x000066AD
		public int VatPham_ThuocTinh_ThemVao_THUONG_VanKhi_LieuThuong
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_THUONG_VanKhi_LieuThuong;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_THUONG_VanKhi_LieuThuong = value;
			}
		}

		// Token: 0x1700070B RID: 1803
		// (get) Token: 0x0600199D RID: 6557 RVA: 0x001FD3E4 File Offset: 0x001FB5E4
		// (set) Token: 0x0600199E RID: 6558 RVA: 0x000084B7 File Offset: 0x000066B7
		public int VatPham_ThuocTinh_ThemVao_THUONG_LienHoanPhiVu
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_THUONG_LienHoanPhiVu;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_THUONG_LienHoanPhiVu = value;
			}
		}

		// Token: 0x1700070C RID: 1804
		// (get) Token: 0x0600199F RID: 6559 RVA: 0x001FD3FC File Offset: 0x001FB5FC
		// (set) Token: 0x060019A0 RID: 6560 RVA: 0x000084C1 File Offset: 0x000066C1
		public int VatPham_ThuocTinh_ThemVao_ThangThien_3_NoYChiHoa
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_ThangThien_3_NoYChiHoa;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_ThangThien_3_NoYChiHoa = value;
			}
		}

		// Token: 0x1700070D RID: 1805
		// (get) Token: 0x060019A1 RID: 6561 RVA: 0x001FD414 File Offset: 0x001FB614
		// (set) Token: 0x060019A2 RID: 6562 RVA: 0x000084CB File Offset: 0x000066CB
		public int VatPham_ThuocTinh_ThemVao_THUONG_CuongPhong_VanPha
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_THUONG_CuongPhong_VanPha;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_THUONG_CuongPhong_VanPha = value;
			}
		}

		// Token: 0x1700070E RID: 1806
		// (get) Token: 0x060019A3 RID: 6563 RVA: 0x001FD42C File Offset: 0x001FB62C
		// (set) Token: 0x060019A4 RID: 6564 RVA: 0x000084D5 File Offset: 0x000066D5
		public int VatPham_ThuocTinh_ThemVao_THUONG_HoanhLuyenThaiBao
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_THUONG_HoanhLuyenThaiBao;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_THUONG_HoanhLuyenThaiBao = value;
			}
		}

		// Token: 0x1700070F RID: 1807
		// (get) Token: 0x060019A5 RID: 6565 RVA: 0x001FD444 File Offset: 0x001FB644
		// (set) Token: 0x060019A6 RID: 6566 RVA: 0x000084DF File Offset: 0x000066DF
		public int VatPham_ThuocTinh_ThemVao_THUONG_CanKhonNaDi
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_THUONG_CanKhonNaDi;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_THUONG_CanKhonNaDi = value;
			}
		}

		// Token: 0x17000710 RID: 1808
		// (get) Token: 0x060019A7 RID: 6567 RVA: 0x001FD45C File Offset: 0x001FB65C
		// (set) Token: 0x060019A8 RID: 6568 RVA: 0x000084E9 File Offset: 0x000066E9
		public int VatPham_ThuocTinh_ThemVao_THUONG_LinhGiapHoThan
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_THUONG_LinhGiapHoThan;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_THUONG_LinhGiapHoThan = value;
			}
		}

		// Token: 0x17000711 RID: 1809
		// (get) Token: 0x060019A9 RID: 6569 RVA: 0x001FD474 File Offset: 0x001FB674
		// (set) Token: 0x060019AA RID: 6570 RVA: 0x000084F3 File Offset: 0x000066F3
		public int VatPham_ThuocTinh_ThemVao_THUONG_CuongThanHangThe
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_THUONG_CuongThanHangThe;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_THUONG_CuongThanHangThe = value;
			}
		}

		// Token: 0x17000712 RID: 1810
		// (get) Token: 0x060019AB RID: 6571 RVA: 0x001FD48C File Offset: 0x001FB68C
		// (set) Token: 0x060019AC RID: 6572 RVA: 0x000084FD File Offset: 0x000066FD
		public int VatPham_ThuocTinh_ThemVao_THUONG_ChuyenThuViCong
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_THUONG_ChuyenThuViCong;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_THUONG_ChuyenThuViCong = value;
			}
		}

		// Token: 0x17000713 RID: 1811
		// (get) Token: 0x060019AD RID: 6573 RVA: 0x001FD4A4 File Offset: 0x001FB6A4
		// (set) Token: 0x060019AE RID: 6574 RVA: 0x00008507 File Offset: 0x00006707
		public int VatPham_ThuocTinh_ThemVao_THUONG_MatNhatCuongVu
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_THUONG_MatNhatCuongVu;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_THUONG_MatNhatCuongVu = value;
			}
		}

		// Token: 0x17000714 RID: 1812
		// (get) Token: 0x060019AF RID: 6575 RVA: 0x001FD4BC File Offset: 0x001FB6BC
		// (set) Token: 0x060019B0 RID: 6576 RVA: 0x00008511 File Offset: 0x00006711
		public int VatPham_ThuocTinh_ThemVao_THUONG_NoYChiHong
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_THUONG_NoYChiHong;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_THUONG_NoYChiHong = value;
			}
		}

		// Token: 0x17000715 RID: 1813
		// (get) Token: 0x060019B1 RID: 6577 RVA: 0x001FD4D4 File Offset: 0x001FB6D4
		// (set) Token: 0x060019B2 RID: 6578 RVA: 0x0000851B File Offset: 0x0000671B
		public int VatPham_ThuocTinh_ThemVao_CUNG_BachBoXuyenDuong
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_CUNG_BachBoXuyenDuong;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_CUNG_BachBoXuyenDuong = value;
			}
		}

		// Token: 0x17000716 RID: 1814
		// (get) Token: 0x060019B3 RID: 6579 RVA: 0x001FD4EC File Offset: 0x001FB6EC
		// (set) Token: 0x060019B4 RID: 6580 RVA: 0x00008525 File Offset: 0x00006725
		public int VatPham_ThuocTinh_ThemVao_CUNG_LiepUngChiNhan
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_CUNG_LiepUngChiNhan;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_CUNG_LiepUngChiNhan = value;
			}
		}

		// Token: 0x17000717 RID: 1815
		// (get) Token: 0x060019B5 RID: 6581 RVA: 0x001FD504 File Offset: 0x001FB704
		// (set) Token: 0x060019B6 RID: 6582 RVA: 0x0000852F File Offset: 0x0000672F
		public int VatPham_ThuocTinh_ThemVao_CUNG_NgungThanTuKhi
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_CUNG_NgungThanTuKhi;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_CUNG_NgungThanTuKhi = value;
			}
		}

		// Token: 0x17000718 RID: 1816
		// (get) Token: 0x060019B7 RID: 6583 RVA: 0x001FD51C File Offset: 0x001FB71C
		// (set) Token: 0x060019B8 RID: 6584 RVA: 0x00008539 File Offset: 0x00006739
		public int VatPham_ThuocTinh_ThemVao_CUNG_HoiLuuChanKhi
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_CUNG_HoiLuuChanKhi;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_CUNG_HoiLuuChanKhi = value;
			}
		}

		// Token: 0x17000719 RID: 1817
		// (get) Token: 0x060019B9 RID: 6585 RVA: 0x001FD534 File Offset: 0x001FB734
		// (set) Token: 0x060019BA RID: 6586 RVA: 0x00008543 File Offset: 0x00006743
		public int VatPham_ThuocTinh_ThemVao_CUNG_CuongPhong_VanPha
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_CUNG_CuongPhong_VanPha;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_CUNG_CuongPhong_VanPha = value;
			}
		}

		// Token: 0x1700071A RID: 1818
		// (get) Token: 0x060019BB RID: 6587 RVA: 0x001FD54C File Offset: 0x001FB74C
		// (set) Token: 0x060019BC RID: 6588 RVA: 0x0000854D File Offset: 0x0000674D
		public int VatPham_ThuocTinh_ThemVao_CUNG_ChinhBanBoiNguyen
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_CUNG_ChinhBanBoiNguyen;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_CUNG_ChinhBanBoiNguyen = value;
			}
		}

		// Token: 0x1700071B RID: 1819
		// (get) Token: 0x060019BD RID: 6589 RVA: 0x001FD564 File Offset: 0x001FB764
		// (set) Token: 0x060019BE RID: 6590 RVA: 0x00008557 File Offset: 0x00006757
		public int VatPham_ThuocTinh_ThemVao_CUNG_TamThanNgungTu
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_CUNG_TamThanNgungTu;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_CUNG_TamThanNgungTu = value;
			}
		}

		// Token: 0x1700071C RID: 1820
		// (get) Token: 0x060019BF RID: 6591 RVA: 0x001FD57C File Offset: 0x001FB77C
		// (set) Token: 0x060019C0 RID: 6592 RVA: 0x00008561 File Offset: 0x00006761
		public int VatPham_ThuocTinh_ThemVao_CUNG_LuuTinhTamThi
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_CUNG_LuuTinhTamThi;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_CUNG_LuuTinhTamThi = value;
			}
		}

		// Token: 0x1700071D RID: 1821
		// (get) Token: 0x060019C1 RID: 6593 RVA: 0x001FD594 File Offset: 0x001FB794
		// (set) Token: 0x060019C2 RID: 6594 RVA: 0x0000856B File Offset: 0x0000676B
		public int VatPham_ThuocTinh_ThemVao_CUNG_NhueLoiChiTien
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_CUNG_NhueLoiChiTien;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_CUNG_NhueLoiChiTien = value;
			}
		}

		// Token: 0x1700071E RID: 1822
		// (get) Token: 0x060019C3 RID: 6595 RVA: 0x001FD5AC File Offset: 0x001FB7AC
		// (set) Token: 0x060019C4 RID: 6596 RVA: 0x00008575 File Offset: 0x00006775
		public int VatPham_ThuocTinh_ThemVao_CUNG_VoMinhAmThi
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_CUNG_VoMinhAmThi;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_CUNG_VoMinhAmThi = value;
			}
		}

		// Token: 0x1700071F RID: 1823
		// (get) Token: 0x060019C5 RID: 6597 RVA: 0x001FD5C4 File Offset: 0x001FB7C4
		// (set) Token: 0x060019C6 RID: 6598 RVA: 0x0000857F File Offset: 0x0000677F
		public int VatPham_ThuocTinh_ThemVao_CUNG_TriMenhTuyetSat
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_CUNG_TriMenhTuyetSat;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_CUNG_TriMenhTuyetSat = value;
			}
		}

		// Token: 0x17000720 RID: 1824
		// (get) Token: 0x060019C7 RID: 6599 RVA: 0x001FD5DC File Offset: 0x001FB7DC
		// (set) Token: 0x060019C8 RID: 6600 RVA: 0x00008589 File Offset: 0x00006789
		public int VatPham_ThuocTinh_ThemVao_DAIPHU_VanKhiHanhTam
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_DAIPHU_VanKhiHanhTam;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_DAIPHU_VanKhiHanhTam = value;
			}
		}

		// Token: 0x17000721 RID: 1825
		// (get) Token: 0x060019C9 RID: 6601 RVA: 0x001FD5F4 File Offset: 0x001FB7F4
		// (set) Token: 0x060019CA RID: 6602 RVA: 0x00008593 File Offset: 0x00006793
		public int VatPham_ThuocTinh_ThemVao_DAIPHU_ThaiCucTamPhap
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_DAIPHU_ThaiCucTamPhap;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_DAIPHU_ThaiCucTamPhap = value;
			}
		}

		// Token: 0x17000722 RID: 1826
		// (get) Token: 0x060019CB RID: 6603 RVA: 0x001FD60C File Offset: 0x001FB80C
		// (set) Token: 0x060019CC RID: 6604 RVA: 0x0000859D File Offset: 0x0000679D
		public int VatPham_ThuocTinh_ThemVao_DAIPHU_TheHuyetBoiTang
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_DAIPHU_TheHuyetBoiTang;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_DAIPHU_TheHuyetBoiTang = value;
			}
		}

		// Token: 0x17000723 RID: 1827
		// (get) Token: 0x060019CD RID: 6605 RVA: 0x001FD624 File Offset: 0x001FB824
		// (set) Token: 0x060019CE RID: 6606 RVA: 0x000085A7 File Offset: 0x000067A7
		public int VatPham_ThuocTinh_ThemVao_DAIPHU_TayTuyDichKinh
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_DAIPHU_TayTuyDichKinh;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_DAIPHU_TayTuyDichKinh = value;
			}
		}

		// Token: 0x17000724 RID: 1828
		// (get) Token: 0x060019CF RID: 6607 RVA: 0x001FD63C File Offset: 0x001FB83C
		// (set) Token: 0x060019D0 RID: 6608 RVA: 0x000085B1 File Offset: 0x000067B1
		public int VatPham_ThuocTinh_ThemVao_DAIPHU_DieuThuHoiXuan
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_DAIPHU_DieuThuHoiXuan;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_DAIPHU_DieuThuHoiXuan = value;
			}
		}

		// Token: 0x17000725 RID: 1829
		// (get) Token: 0x060019D1 RID: 6609 RVA: 0x001FD654 File Offset: 0x001FB854
		// (set) Token: 0x060019D2 RID: 6610 RVA: 0x000085BB File Offset: 0x000067BB
		public int VatPham_ThuocTinh_ThemVao_DAIPHU_TruongCongCongKich
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_DAIPHU_TruongCongCongKich;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_DAIPHU_TruongCongCongKich = value;
			}
		}

		// Token: 0x17000726 RID: 1830
		// (get) Token: 0x060019D3 RID: 6611 RVA: 0x001FD66C File Offset: 0x001FB86C
		// (set) Token: 0x060019D4 RID: 6612 RVA: 0x000085C5 File Offset: 0x000067C5
		public int VatPham_ThuocTinh_ThemVao_DAIPHU_HapTinhDaiPhap
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_DAIPHU_HapTinhDaiPhap;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_DAIPHU_HapTinhDaiPhap = value;
			}
		}

		// Token: 0x17000727 RID: 1831
		// (get) Token: 0x060019D5 RID: 6613 RVA: 0x001FD684 File Offset: 0x001FB884
		// (set) Token: 0x060019D6 RID: 6614 RVA: 0x000085CF File Offset: 0x000067CF
		public int VatPham_ThuocTinh_ThemVao_DAIPHU_ChanVu_TuyetKich
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_DAIPHU_ChanVu_TuyetKich;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_DAIPHU_ChanVu_TuyetKich = value;
			}
		}

		// Token: 0x17000728 RID: 1832
		// (get) Token: 0x060019D7 RID: 6615 RVA: 0x001FD69C File Offset: 0x001FB89C
		// (set) Token: 0x060019D8 RID: 6616 RVA: 0x000085D9 File Offset: 0x000067D9
		public int VatPham_ThuocTinh_ThemVao_ThangThien_1_HoThanKhiGiap
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_ThangThien_1_HoThanKhiGiap;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_ThangThien_1_HoThanKhiGiap = value;
			}
		}

		// Token: 0x17000729 RID: 1833
		// (get) Token: 0x060019D9 RID: 6617 RVA: 0x001FD6B4 File Offset: 0x001FB8B4
		// (set) Token: 0x060019DA RID: 6618 RVA: 0x000085E3 File Offset: 0x000067E3
		public int VatPham_ThuocTinh_ThemVao_DAIPHU_CuuThienChanKhi
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_DAIPHU_CuuThienChanKhi;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_DAIPHU_CuuThienChanKhi = value;
			}
		}

		// Token: 0x1700072A RID: 1834
		// (get) Token: 0x060019DB RID: 6619 RVA: 0x001FD6CC File Offset: 0x001FB8CC
		// (set) Token: 0x060019DC RID: 6620 RVA: 0x000085ED File Offset: 0x000067ED
		public int VatPham_ThuocTinh_ThemVao_DAIPHU_CuongYHoThe
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_DAIPHU_CuongYHoThe;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_DAIPHU_CuongYHoThe = value;
			}
		}

		// Token: 0x1700072B RID: 1835
		// (get) Token: 0x060019DD RID: 6621 RVA: 0x001FD6E4 File Offset: 0x001FB8E4
		// (set) Token: 0x060019DE RID: 6622 RVA: 0x000085F7 File Offset: 0x000067F7
		public int VatPham_ThuocTinh_ThemVao_DAIPHU_VoTrungSinhHuu
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_DAIPHU_VoTrungSinhHuu;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_DAIPHU_VoTrungSinhHuu = value;
			}
		}

		// Token: 0x1700072C RID: 1836
		// (get) Token: 0x060019DF RID: 6623 RVA: 0x001FD6FC File Offset: 0x001FB8FC
		// (set) Token: 0x060019E0 RID: 6624 RVA: 0x00008601 File Offset: 0x00006801
		public int VatPham_ThuocTinh_ThemVao_NINJA__KinhKhaChiNo
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_NINJA__KinhKhaChiNo;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_NINJA__KinhKhaChiNo = value;
			}
		}

		// Token: 0x1700072D RID: 1837
		// (get) Token: 0x060019E1 RID: 6625 RVA: 0x001FD714 File Offset: 0x001FB914
		// (set) Token: 0x060019E2 RID: 6626 RVA: 0x0000860B File Offset: 0x0000680B
		public int VatPham_ThuocTinh_ThemVao_NINJA__TamHoaTuDinh
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_NINJA__TamHoaTuDinh;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_NINJA__TamHoaTuDinh = value;
			}
		}

		// Token: 0x1700072E RID: 1838
		// (get) Token: 0x060019E3 RID: 6627 RVA: 0x001FD72C File Offset: 0x001FB92C
		// (set) Token: 0x060019E4 RID: 6628 RVA: 0x00008615 File Offset: 0x00006815
		public int VatPham_ThuocTinh_ThemVao_NINJA__LienHoanPhiVu
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_NINJA__LienHoanPhiVu;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_NINJA__LienHoanPhiVu = value;
			}
		}

		// Token: 0x1700072F RID: 1839
		// (get) Token: 0x060019E5 RID: 6629 RVA: 0x001FD744 File Offset: 0x001FB944
		// (set) Token: 0x060019E6 RID: 6630 RVA: 0x0000861F File Offset: 0x0000681F
		public int VatPham_ThuocTinh_ThemVao_NINJA__NhatChieuTanSat
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_NINJA__NhatChieuTanSat;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_NINJA__NhatChieuTanSat = value;
			}
		}

		// Token: 0x17000730 RID: 1840
		// (get) Token: 0x060019E7 RID: 6631 RVA: 0x001FD75C File Offset: 0x001FB95C
		// (set) Token: 0x060019E8 RID: 6632 RVA: 0x00008629 File Offset: 0x00006829
		public int VatPham_ThuocTinh_ThemVao_NINJA__TamThanNgungTu
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_NINJA__TamThanNgungTu;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_NINJA__TamThanNgungTu = value;
			}
		}

		// Token: 0x17000731 RID: 1841
		// (get) Token: 0x060019E9 RID: 6633 RVA: 0x001FD774 File Offset: 0x001FB974
		// (set) Token: 0x060019EA RID: 6634 RVA: 0x00008633 File Offset: 0x00006833
		public int VatPham_ThuocTinh_ThemVao_NINJA__TriThuTuyetMenh
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_NINJA__TriThuTuyetMenh;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_NINJA__TriThuTuyetMenh = value;
			}
		}

		// Token: 0x17000732 RID: 1842
		// (get) Token: 0x060019EB RID: 6635 RVA: 0x001FD78C File Offset: 0x001FB98C
		// (set) Token: 0x060019EC RID: 6636 RVA: 0x0000863D File Offset: 0x0000683D
		public int VatPham_ThuocTinh_ThemVao_NINJA__TienPhatCheNhan
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_NINJA__TienPhatCheNhan;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_NINJA__TienPhatCheNhan = value;
			}
		}

		// Token: 0x17000733 RID: 1843
		// (get) Token: 0x060019ED RID: 6637 RVA: 0x001FD7A4 File Offset: 0x001FB9A4
		// (set) Token: 0x060019EE RID: 6638 RVA: 0x00008647 File Offset: 0x00006847
		public int VatPham_ThuocTinh_ThemVao_NINJA__ThienChuVanThu
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_NINJA__ThienChuVanThu;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_NINJA__ThienChuVanThu = value;
			}
		}

		// Token: 0x17000734 RID: 1844
		// (get) Token: 0x060019EF RID: 6639 RVA: 0x001FD7BC File Offset: 0x001FB9BC
		// (set) Token: 0x060019F0 RID: 6640 RVA: 0x00008651 File Offset: 0x00006851
		public int VatPham_ThuocTinh_ThemVao_NINJA__LienTieuDaiDa
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_NINJA__LienTieuDaiDa;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_NINJA__LienTieuDaiDa = value;
			}
		}

		// Token: 0x17000735 RID: 1845
		// (get) Token: 0x060019F1 RID: 6641 RVA: 0x001FD7D4 File Offset: 0x001FB9D4
		// (set) Token: 0x060019F2 RID: 6642 RVA: 0x0000865B File Offset: 0x0000685B
		public int VatPham_ThuocTinh_ThemVao_NINJA__KiemNhanLoanVu
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_NINJA__KiemNhanLoanVu;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_NINJA__KiemNhanLoanVu = value;
			}
		}

		// Token: 0x17000736 RID: 1846
		// (get) Token: 0x060019F3 RID: 6643 RVA: 0x001FD7EC File Offset: 0x001FB9EC
		// (set) Token: 0x060019F4 RID: 6644 RVA: 0x00008665 File Offset: 0x00006865
		public int VatPham_ThuocTinh_ThemVao_NINJA__DiNoHoanNo
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_NINJA__DiNoHoanNo;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_NINJA__DiNoHoanNo = value;
			}
		}

		// Token: 0x17000737 RID: 1847
		// (get) Token: 0x060019F5 RID: 6645 RVA: 0x001FD804 File Offset: 0x001FBA04
		// (set) Token: 0x060019F6 RID: 6646 RVA: 0x0000866F File Offset: 0x0000686F
		public int VatPham_ThuocTinh_ThemVao_CAMSU_ChienMaBonDang
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_CAMSU_ChienMaBonDang;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_CAMSU_ChienMaBonDang = value;
			}
		}

		// Token: 0x17000738 RID: 1848
		// (get) Token: 0x060019F7 RID: 6647 RVA: 0x001FD81C File Offset: 0x001FBA1C
		// (set) Token: 0x060019F8 RID: 6648 RVA: 0x00008679 File Offset: 0x00006879
		public int VatPham_ThuocTinh_ThemVao_CAMSU_ThuGiangDaBac
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_CAMSU_ThuGiangDaBac;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_CAMSU_ThuGiangDaBac = value;
			}
		}

		// Token: 0x17000739 RID: 1849
		// (get) Token: 0x060019F9 RID: 6649 RVA: 0x001FD834 File Offset: 0x001FBA34
		// (set) Token: 0x060019FA RID: 6650 RVA: 0x00008683 File Offset: 0x00006883
		public int VatPham_ThuocTinh_ThemVao_CAMSU_ThanhTamPhoThien
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_CAMSU_ThanhTamPhoThien;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_CAMSU_ThanhTamPhoThien = value;
			}
		}

		// Token: 0x1700073A RID: 1850
		// (get) Token: 0x060019FB RID: 6651 RVA: 0x001FD84C File Offset: 0x001FBA4C
		// (set) Token: 0x060019FC RID: 6652 RVA: 0x0000868D File Offset: 0x0000688D
		public int VatPham_ThuocTinh_ThemVao_CAMSU_DuongQuanTamDiep
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_CAMSU_DuongQuanTamDiep;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_CAMSU_DuongQuanTamDiep = value;
			}
		}

		// Token: 0x1700073B RID: 1851
		// (get) Token: 0x060019FD RID: 6653 RVA: 0x001FD864 File Offset: 0x001FBA64
		// (set) Token: 0x060019FE RID: 6654 RVA: 0x00008697 File Offset: 0x00006897
		public int VatPham_ThuocTinh_ThemVao_CAMSU_HanCungThuNguyet
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_CAMSU_HanCungThuNguyet;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_CAMSU_HanCungThuNguyet = value;
			}
		}

		// Token: 0x1700073C RID: 1852
		// (get) Token: 0x060019FF RID: 6655 RVA: 0x001FD87C File Offset: 0x001FBA7C
		// (set) Token: 0x06001A00 RID: 6656 RVA: 0x000086A1 File Offset: 0x000068A1
		public int VatPham_ThuocTinh_ThemVao_CAMSU_CaoSonLuuThuy
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_CAMSU_CaoSonLuuThuy;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_CAMSU_CaoSonLuuThuy = value;
			}
		}

		// Token: 0x1700073D RID: 1853
		// (get) Token: 0x06001A01 RID: 6657 RVA: 0x001FD894 File Offset: 0x001FBA94
		// (set) Token: 0x06001A02 RID: 6658 RVA: 0x000086AB File Offset: 0x000068AB
		public int VatPham_ThuocTinh_ThemVao_CAMSU_NhacDuongTamTuy
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_CAMSU_NhacDuongTamTuy;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_CAMSU_NhacDuongTamTuy = value;
			}
		}

		// Token: 0x1700073E RID: 1854
		// (get) Token: 0x06001A03 RID: 6659 RVA: 0x001FD8AC File Offset: 0x001FBAAC
		// (set) Token: 0x06001A04 RID: 6660 RVA: 0x000086B5 File Offset: 0x000068B5
		public int VatPham_ThuocTinh_ThemVao_CAMSU_MaiHoaTamLong
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_CAMSU_MaiHoaTamLong;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_CAMSU_MaiHoaTamLong = value;
			}
		}

		// Token: 0x1700073F RID: 1855
		// (get) Token: 0x06001A05 RID: 6661 RVA: 0x001FD8C4 File Offset: 0x001FBAC4
		// (set) Token: 0x06001A06 RID: 6662 RVA: 0x000086BF File Offset: 0x000068BF
		public int VatPham_ThuocTinh_ThemVao_CAMSU_LoanPhuongHoaMinh
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_CAMSU_LoanPhuongHoaMinh;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_CAMSU_LoanPhuongHoaMinh = value;
			}
		}

		// Token: 0x17000740 RID: 1856
		// (get) Token: 0x06001A07 RID: 6663 RVA: 0x001FD8DC File Offset: 0x001FBADC
		// (set) Token: 0x06001A08 RID: 6664 RVA: 0x000086C9 File Offset: 0x000068C9
		public int VatPham_ThuocTinh_ThemVao_CAMSU_DuongMinhXuanHieu
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_CAMSU_DuongMinhXuanHieu;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_CAMSU_DuongMinhXuanHieu = value;
			}
		}

		// Token: 0x17000741 RID: 1857
		// (get) Token: 0x06001A09 RID: 6665 RVA: 0x001FD8F4 File Offset: 0x001FBAF4
		// (set) Token: 0x06001A0A RID: 6666 RVA: 0x000086D3 File Offset: 0x000068D3
		public int VatPham_ThuocTinh_ThemVao_CAMSU_TieuTuongVuDa
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_CAMSU_TieuTuongVuDa;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_CAMSU_TieuTuongVuDa = value;
			}
		}

		// Token: 0x17000742 RID: 1858
		// (get) Token: 0x06001A0B RID: 6667 RVA: 0x001FD90C File Offset: 0x001FBB0C
		// (set) Token: 0x06001A0C RID: 6668 RVA: 0x000086DD File Offset: 0x000068DD
		public int VatPham_ThuocTinh_ThemVao_HanBaoQuan_LucPhachHoaSon
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_HanBaoQuan_LucPhachHoaSon;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_HanBaoQuan_LucPhachHoaSon = value;
			}
		}

		// Token: 0x17000743 RID: 1859
		// (get) Token: 0x06001A0D RID: 6669 RVA: 0x001FD924 File Offset: 0x001FBB24
		// (set) Token: 0x06001A0E RID: 6670 RVA: 0x000086E7 File Offset: 0x000068E7
		public int VatPham_ThuocTinh_ThemVao_HanBaoQuan_NhiepHonNhatKich
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_HanBaoQuan_NhiepHonNhatKich;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_HanBaoQuan_NhiepHonNhatKich = value;
			}
		}

		// Token: 0x17000744 RID: 1860
		// (get) Token: 0x06001A0F RID: 6671 RVA: 0x001FD93C File Offset: 0x001FBB3C
		// (set) Token: 0x06001A10 RID: 6672 RVA: 0x000086F1 File Offset: 0x000068F1
		public int VatPham_ThuocTinh_ThemVao_HanBaoQuan_ThienMaCuongHuyet
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_HanBaoQuan_ThienMaCuongHuyet;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_HanBaoQuan_ThienMaCuongHuyet = value;
			}
		}

		// Token: 0x17000745 RID: 1861
		// (get) Token: 0x06001A11 RID: 6673 RVA: 0x001FD954 File Offset: 0x001FBB54
		// (set) Token: 0x06001A12 RID: 6674 RVA: 0x000086FB File Offset: 0x000068FB
		public int VatPham_ThuocTinh_ThemVao_HanBaoQuan_BachBien_ThanHanh
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_HanBaoQuan_BachBien_ThanHanh;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_HanBaoQuan_BachBien_ThanHanh = value;
			}
		}

		// Token: 0x17000746 RID: 1862
		// (get) Token: 0x06001A13 RID: 6675 RVA: 0x001FD96C File Offset: 0x001FBB6C
		// (set) Token: 0x06001A14 RID: 6676 RVA: 0x00008705 File Offset: 0x00006905
		public int VatPham_ThuocTinh_ThemVao_HanBaoQuan_CuongPhong_VanPha
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_HanBaoQuan_CuongPhong_VanPha;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_HanBaoQuan_CuongPhong_VanPha = value;
			}
		}

		// Token: 0x17000747 RID: 1863
		// (get) Token: 0x06001A15 RID: 6677 RVA: 0x001FD984 File Offset: 0x001FBB84
		// (set) Token: 0x06001A16 RID: 6678 RVA: 0x0000870F File Offset: 0x0000690F
		public int VatPham_ThuocTinh_ThemVao_HanBaoQuan_TruyCotHapNguyen
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_HanBaoQuan_TruyCotHapNguyen;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_HanBaoQuan_TruyCotHapNguyen = value;
			}
		}

		// Token: 0x17000748 RID: 1864
		// (get) Token: 0x06001A17 RID: 6679 RVA: 0x001FD99C File Offset: 0x001FBB9C
		// (set) Token: 0x06001A18 RID: 6680 RVA: 0x00008719 File Offset: 0x00006919
		public int VatPham_ThuocTinh_ThemVao_HanBaoQuan_BaKhi_PhaGiap
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_HanBaoQuan_BaKhi_PhaGiap;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_HanBaoQuan_BaKhi_PhaGiap = value;
			}
		}

		// Token: 0x17000749 RID: 1865
		// (get) Token: 0x06001A19 RID: 6681 RVA: 0x001FD9B4 File Offset: 0x001FBBB4
		// (set) Token: 0x06001A1A RID: 6682 RVA: 0x00008723 File Offset: 0x00006923
		public int VatPham_ThuocTinh_ThemVao_HanBaoQuan_ChanVu_TuyetKich
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_HanBaoQuan_ChanVu_TuyetKich;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_HanBaoQuan_ChanVu_TuyetKich = value;
			}
		}

		// Token: 0x1700074A RID: 1866
		// (get) Token: 0x06001A1B RID: 6683 RVA: 0x001FD9CC File Offset: 0x001FBBCC
		// (set) Token: 0x06001A1C RID: 6684 RVA: 0x0000872D File Offset: 0x0000692D
		public int VatPham_ThuocTinh_ThemVao_HanBaoQuan_AmAnh_TuyetSat
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_HanBaoQuan_AmAnh_TuyetSat;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_HanBaoQuan_AmAnh_TuyetSat = value;
			}
		}

		// Token: 0x1700074B RID: 1867
		// (get) Token: 0x06001A1D RID: 6685 RVA: 0x001FD9E4 File Offset: 0x001FBBE4
		// (set) Token: 0x06001A1E RID: 6686 RVA: 0x00008737 File Offset: 0x00006937
		public int VatPham_ThuocTinh_ThemVao_HanBaoQuan_HoaLongVanDinh
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_HanBaoQuan_HoaLongVanDinh;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_HanBaoQuan_HoaLongVanDinh = value;
			}
		}

		// Token: 0x1700074C RID: 1868
		// (get) Token: 0x06001A1F RID: 6687 RVA: 0x001FD9FC File Offset: 0x001FBBFC
		// (set) Token: 0x06001A20 RID: 6688 RVA: 0x00008741 File Offset: 0x00006941
		public int VatPham_ThuocTinh_ThemVao_HanBaoQuan_LuuQuang_LoanVu
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_HanBaoQuan_LuuQuang_LoanVu;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_HanBaoQuan_LuuQuang_LoanVu = value;
			}
		}

		// Token: 0x1700074D RID: 1869
		// (get) Token: 0x06001A21 RID: 6689 RVA: 0x001FDA14 File Offset: 0x001FBC14
		// (set) Token: 0x06001A22 RID: 6690 RVA: 0x0000874B File Offset: 0x0000694B
		public int VatPham_ThuocTinh_ThemVao_DamHoaLien_TruongHong_QuanNhat
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_DamHoaLien_TruongHong_QuanNhat;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_DamHoaLien_TruongHong_QuanNhat = value;
			}
		}

		// Token: 0x1700074E RID: 1870
		// (get) Token: 0x06001A23 RID: 6691 RVA: 0x001FDA2C File Offset: 0x001FBC2C
		// (set) Token: 0x06001A24 RID: 6692 RVA: 0x00008755 File Offset: 0x00006955
		public int VatPham_ThuocTinh_ThemVao_DamHoaLien_BachBien_ThanHanh
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_DamHoaLien_BachBien_ThanHanh;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_DamHoaLien_BachBien_ThanHanh = value;
			}
		}

		// Token: 0x1700074F RID: 1871
		// (get) Token: 0x06001A25 RID: 6693 RVA: 0x001FDA44 File Offset: 0x001FBC44
		// (set) Token: 0x06001A26 RID: 6694 RVA: 0x0000875F File Offset: 0x0000695F
		public int VatPham_ThuocTinh_ThemVao_DamHoaLien_New_LienHoanPhiVu
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_DamHoaLien_New_LienHoanPhiVu;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_DamHoaLien_New_LienHoanPhiVu = value;
			}
		}

		// Token: 0x17000750 RID: 1872
		// (get) Token: 0x06001A27 RID: 6695 RVA: 0x001FDA5C File Offset: 0x001FBC5C
		// (set) Token: 0x06001A28 RID: 6696 RVA: 0x00008769 File Offset: 0x00006969
		public int VatPham_ThuocTinh_ThemVao_DamHoaLien_ChieuThucTanPhap
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_DamHoaLien_ChieuThucTanPhap;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_DamHoaLien_ChieuThucTanPhap = value;
			}
		}

		// Token: 0x17000751 RID: 1873
		// (get) Token: 0x06001A29 RID: 6697 RVA: 0x001FDA74 File Offset: 0x001FBC74
		// (set) Token: 0x06001A2A RID: 6698 RVA: 0x00008773 File Offset: 0x00006973
		public int VatPham_ThuocTinh_ThemVao_DamHoaLien_CuongPhong_VanPha
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_DamHoaLien_CuongPhong_VanPha;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_DamHoaLien_CuongPhong_VanPha = value;
			}
		}

		// Token: 0x17000752 RID: 1874
		// (get) Token: 0x06001A2B RID: 6699 RVA: 0x001FDA8C File Offset: 0x001FBC8C
		// (set) Token: 0x06001A2C RID: 6700 RVA: 0x0000877D File Offset: 0x0000697D
		public int VatPham_ThuocTinh_ThemVao_DamHoaLien_HoThan_CuongKhi
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_DamHoaLien_HoThan_CuongKhi;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_DamHoaLien_HoThan_CuongKhi = value;
			}
		}

		// Token: 0x17000753 RID: 1875
		// (get) Token: 0x06001A2D RID: 6701 RVA: 0x001FDAA4 File Offset: 0x001FBCA4
		// (set) Token: 0x06001A2E RID: 6702 RVA: 0x00008787 File Offset: 0x00006987
		public int VatPham_ThuocTinh_ThemVao_DamHoaLien_DiHoa_TiepMoc
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_DamHoaLien_DiHoa_TiepMoc;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_DamHoaLien_DiHoa_TiepMoc = value;
			}
		}

		// Token: 0x17000754 RID: 1876
		// (get) Token: 0x06001A2F RID: 6703 RVA: 0x001FDABC File Offset: 0x001FBCBC
		// (set) Token: 0x06001A30 RID: 6704 RVA: 0x00008791 File Offset: 0x00006991
		public int VatPham_ThuocTinh_ThemVao_DamHoaLien_TungHoanhVoSong
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_DamHoaLien_TungHoanhVoSong;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_DamHoaLien_TungHoanhVoSong = value;
			}
		}

		// Token: 0x17000755 RID: 1877
		// (get) Token: 0x06001A31 RID: 6705 RVA: 0x001FDAD4 File Offset: 0x001FBCD4
		// (set) Token: 0x06001A32 RID: 6706 RVA: 0x0000879B File Offset: 0x0000699B
		public int VatPham_ThuocTinh_ThemVao_DamHoaLien_HoiLieu_ThanPhap
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_DamHoaLien_HoiLieu_ThanPhap;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_DamHoaLien_HoiLieu_ThanPhap = value;
			}
		}

		// Token: 0x17000756 RID: 1878
		// (get) Token: 0x06001A33 RID: 6707 RVA: 0x001FDAEC File Offset: 0x001FBCEC
		// (set) Token: 0x06001A34 RID: 6708 RVA: 0x000087A5 File Offset: 0x000069A5
		public int VatPham_ThuocTinh_ThemVao_DamHoaLien_NoHai_CuongLan
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_DamHoaLien_NoHai_CuongLan;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_DamHoaLien_NoHai_CuongLan = value;
			}
		}

		// Token: 0x17000757 RID: 1879
		// (get) Token: 0x06001A35 RID: 6709 RVA: 0x001FDB04 File Offset: 0x001FBD04
		// (set) Token: 0x06001A36 RID: 6710 RVA: 0x000087AF File Offset: 0x000069AF
		public int VatPham_ThuocTinh_ThemVao_DamHoaLien_TrungQuan_NhatNo
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_DamHoaLien_TrungQuan_NhatNo;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_DamHoaLien_TrungQuan_NhatNo = value;
			}
		}

		// Token: 0x17000758 RID: 1880
		// (get) Token: 0x06001A37 RID: 6711 RVA: 0x001FDB1C File Offset: 0x001FBD1C
		// (set) Token: 0x06001A38 RID: 6712 RVA: 0x000087B9 File Offset: 0x000069B9
		public int VatPham_ThuocTinh_ThemVao_ThangThien_1_DonXuatNghichCanh
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_ThangThien_1_DonXuatNghichCanh;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_ThangThien_1_DonXuatNghichCanh = value;
			}
		}

		// Token: 0x17000759 RID: 1881
		// (get) Token: 0x06001A39 RID: 6713 RVA: 0x001FDB34 File Offset: 0x001FBD34
		// (set) Token: 0x06001A3A RID: 6714 RVA: 0x000087C3 File Offset: 0x000069C3
		public int VatPham_ThuocTinh_ThemVao_ThangThien_2_CungDoMatLo
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_ThangThien_2_CungDoMatLo;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_ThangThien_2_CungDoMatLo = value;
			}
		}

		// Token: 0x1700075A RID: 1882
		// (get) Token: 0x06001A3B RID: 6715 RVA: 0x001FDB4C File Offset: 0x001FBD4C
		// (set) Token: 0x06001A3C RID: 6716 RVA: 0x000087CD File Offset: 0x000069CD
		public int VatPham_ThuocTinh_ThemVao_ThangThien_4_HongNguyetCuongPhong
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_ThangThien_4_HongNguyetCuongPhong;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_ThangThien_4_HongNguyetCuongPhong = value;
			}
		}

		// Token: 0x1700075B RID: 1883
		// (get) Token: 0x06001A3D RID: 6717 RVA: 0x001FDB64 File Offset: 0x001FBD64
		// (set) Token: 0x06001A3E RID: 6718 RVA: 0x000087D7 File Offset: 0x000069D7
		public int VatPham_ThuocTinh_ThemVao_ThangThien_4_DocXaXuatDong
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_ThangThien_4_DocXaXuatDong;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_ThangThien_4_DocXaXuatDong = value;
			}
		}

		// Token: 0x1700075C RID: 1884
		// (get) Token: 0x06001A3F RID: 6719 RVA: 0x001FDB7C File Offset: 0x001FBD7C
		// (set) Token: 0x06001A40 RID: 6720 RVA: 0x000087E1 File Offset: 0x000069E1
		public int VatPham_ThuocTinh_ThemVao_ThangThien_4_ManNguyetCuongPhong
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_ThangThien_4_ManNguyetCuongPhong;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_ThangThien_4_ManNguyetCuongPhong = value;
			}
		}

		// Token: 0x1700075D RID: 1885
		// (get) Token: 0x06001A41 RID: 6721 RVA: 0x001FDB94 File Offset: 0x001FBD94
		// (set) Token: 0x06001A42 RID: 6722 RVA: 0x000087EB File Offset: 0x000069EB
		public int VatPham_ThuocTinh_ThemVao_ThangThien_4_LietNhatViemViem
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_ThangThien_4_LietNhatViemViem;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_ThangThien_4_LietNhatViemViem = value;
			}
		}

		// Token: 0x1700075E RID: 1886
		// (get) Token: 0x06001A43 RID: 6723 RVA: 0x001FDBAC File Offset: 0x001FBDAC
		// (set) Token: 0x06001A44 RID: 6724 RVA: 0x000087F5 File Offset: 0x000069F5
		public int VatPham_ThuocTinh_ThemVao_ThangThien_4_TruongHongQuanThien
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_ThangThien_4_TruongHongQuanThien;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_ThangThien_4_TruongHongQuanThien = value;
			}
		}

		// Token: 0x1700075F RID: 1887
		// (get) Token: 0x06001A45 RID: 6725 RVA: 0x001FDBC4 File Offset: 0x001FBDC4
		// (set) Token: 0x06001A46 RID: 6726 RVA: 0x000087FF File Offset: 0x000069FF
		public int VatPham_ThuocTinh_ThemVao_ThangThien_4_AiHongBienDa
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_ThangThien_4_AiHongBienDa;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_ThangThien_4_AiHongBienDa = value;
			}
		}

		// Token: 0x17000760 RID: 1888
		// (get) Token: 0x06001A47 RID: 6727 RVA: 0x001FDBDC File Offset: 0x001FBDDC
		// (set) Token: 0x06001A48 RID: 6728 RVA: 0x00008809 File Offset: 0x00006A09
		public int VatPham_ThuocTinh_ThemVao_ThangThien_DoatMenhLienHoan
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_ThangThien_DoatMenhLienHoan;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_ThangThien_DoatMenhLienHoan = value;
			}
		}

		// Token: 0x17000761 RID: 1889
		// (get) Token: 0x06001A49 RID: 6729 RVA: 0x001FDBF4 File Offset: 0x001FBDF4
		// (set) Token: 0x06001A4A RID: 6730 RVA: 0x00008813 File Offset: 0x00006A13
		public int VatPham_ThuocTinh_ThemVao_ThangThien_DienQuangThachHoa
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_ThangThien_DienQuangThachHoa;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_ThangThien_DienQuangThachHoa = value;
			}
		}

		// Token: 0x17000762 RID: 1890
		// (get) Token: 0x06001A4B RID: 6731 RVA: 0x001FDC0C File Offset: 0x001FBE0C
		// (set) Token: 0x06001A4C RID: 6732 RVA: 0x0000881D File Offset: 0x00006A1D
		public int VatPham_ThuocTinh_ThemVao_ThangThien_TinhIchCauTinh
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_ThangThien_TinhIchCauTinh;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_ThangThien_TinhIchCauTinh = value;
			}
		}

		// Token: 0x17000763 RID: 1891
		// (get) Token: 0x06001A4D RID: 6733 RVA: 0x001FDC24 File Offset: 0x001FBE24
		// (set) Token: 0x06001A4E RID: 6734 RVA: 0x00008827 File Offset: 0x00006A27
		public int VatPham_ThuocTinh_ThemVao_ThangThien_2_ThienDiaDongTho
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_ThangThien_2_ThienDiaDongTho;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_ThangThien_2_ThienDiaDongTho = value;
			}
		}

		// Token: 0x17000764 RID: 1892
		// (get) Token: 0x06001A4F RID: 6735 RVA: 0x001FDC3C File Offset: 0x001FBE3C
		// (set) Token: 0x06001A50 RID: 6736 RVA: 0x00008831 File Offset: 0x00006A31
		public int VatPham_ThuocTinh_ThemVao_ThangThien_3_HoaPhuongLamTrieu
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_ThangThien_3_HoaPhuongLamTrieu;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_ThangThien_3_HoaPhuongLamTrieu = value;
			}
		}

		// Token: 0x17000765 RID: 1893
		// (get) Token: 0x06001A51 RID: 6737 RVA: 0x001FDC54 File Offset: 0x001FBE54
		// (set) Token: 0x06001A52 RID: 6738 RVA: 0x0000883B File Offset: 0x00006A3B
		public int VatPham_ThuocTinh_ThemVao_ThangThien_1_PhaGiapThuHon
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_ThangThien_1_PhaGiapThuHon;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_ThangThien_1_PhaGiapThuHon = value;
			}
		}

		// Token: 0x17000766 RID: 1894
		// (get) Token: 0x06001A53 RID: 6739 RVA: 0x001FDC6C File Offset: 0x001FBE6C
		// (set) Token: 0x06001A54 RID: 6740 RVA: 0x00008845 File Offset: 0x00006A45
		public int VatPham_ThuocTinh_ThemVao_ThangThien_2_DiThoiViTien
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_ThangThien_2_DiThoiViTien;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_ThangThien_2_DiThoiViTien = value;
			}
		}

		// Token: 0x17000767 RID: 1895
		// (get) Token: 0x06001A55 RID: 6741 RVA: 0x001FDC84 File Offset: 0x001FBE84
		// (set) Token: 0x06001A56 RID: 6742 RVA: 0x0000884F File Offset: 0x00006A4F
		public int VatPham_ThuocTinh_ThemVao_ThangThien_1_TuyetAnhXaHon
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_ThangThien_1_TuyetAnhXaHon;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_ThangThien_1_TuyetAnhXaHon = value;
			}
		}

		// Token: 0x17000768 RID: 1896
		// (get) Token: 0x06001A57 RID: 6743 RVA: 0x001FDC9C File Offset: 0x001FBE9C
		// (set) Token: 0x06001A58 RID: 6744 RVA: 0x00008859 File Offset: 0x00006A59
		public int VatPham_ThuocTinh_ThemVao_ThangThien_2_ThienQuanApDa
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_ThangThien_2_ThienQuanApDa;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_ThangThien_2_ThienQuanApDa = value;
			}
		}

		// Token: 0x17000769 RID: 1897
		// (get) Token: 0x06001A59 RID: 6745 RVA: 0x001FDCB4 File Offset: 0x001FBEB4
		// (set) Token: 0x06001A5A RID: 6746 RVA: 0x00008863 File Offset: 0x00006A63
		public int VatPham_ThuocTinh_ThemVao_ThangThien_2_VanVatHoiXuan
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_ThangThien_2_VanVatHoiXuan;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_ThangThien_2_VanVatHoiXuan = value;
			}
		}

		// Token: 0x1700076A RID: 1898
		// (get) Token: 0x06001A5B RID: 6747 RVA: 0x001FDCCC File Offset: 0x001FBECC
		// (set) Token: 0x06001A5C RID: 6748 RVA: 0x0000886D File Offset: 0x00006A6D
		public int VatPham_ThuocTinh_ThemVao_ThangThien_3_ThienNgoaiTamThi
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_ThangThien_3_ThienNgoaiTamThi;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_ThangThien_3_ThienNgoaiTamThi = value;
			}
		}

		// Token: 0x1700076B RID: 1899
		// (get) Token: 0x06001A5D RID: 6749 RVA: 0x001FDCE4 File Offset: 0x001FBEE4
		// (set) Token: 0x06001A5E RID: 6750 RVA: 0x00008877 File Offset: 0x00006A77
		public int VatPham_ThuocTinh_ThemVao_ThangThien_3_MinhKinhChiThuy
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_ThangThien_3_MinhKinhChiThuy;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_ThangThien_3_MinhKinhChiThuy = value;
			}
		}

		// Token: 0x1700076C RID: 1900
		// (get) Token: 0x06001A5F RID: 6751 RVA: 0x001FDCFC File Offset: 0x001FBEFC
		// (set) Token: 0x06001A60 RID: 6752 RVA: 0x00008881 File Offset: 0x00006A81
		public int VatPham_ThuocTinh_ThemVao_ThangThien_4_VongMaiThiemHoa
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_ThangThien_4_VongMaiThiemHoa;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_ThangThien_4_VongMaiThiemHoa = value;
			}
		}

		// Token: 0x1700076D RID: 1901
		// (get) Token: 0x06001A61 RID: 6753 RVA: 0x001FDD14 File Offset: 0x001FBF14
		// (set) Token: 0x06001A62 RID: 6754 RVA: 0x0000888B File Offset: 0x00006A8B
		public int VatPham_ThuocTinh_ThemVao_ThangThien_1_DaMaTrienThan
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_ThangThien_1_DaMaTrienThan;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_ThangThien_1_DaMaTrienThan = value;
			}
		}

		// Token: 0x1700076E RID: 1902
		// (get) Token: 0x06001A63 RID: 6755 RVA: 0x001FDD2C File Offset: 0x001FBF2C
		// (set) Token: 0x06001A64 RID: 6756 RVA: 0x00008895 File Offset: 0x00006A95
		public int VatPham_ThuocTinh_ThemVao_ThangThien_2_ThuanThuyThoiChu
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_ThangThien_2_ThuanThuyThoiChu;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_ThangThien_2_ThuanThuyThoiChu = value;
			}
		}

		// Token: 0x1700076F RID: 1903
		// (get) Token: 0x06001A65 RID: 6757 RVA: 0x001FDD44 File Offset: 0x001FBF44
		// (set) Token: 0x06001A66 RID: 6758 RVA: 0x0000889F File Offset: 0x00006A9F
		public int VatPham_ThuocTinh_ThemVao_ThangThien_3_VoTinhDaKich
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_ThangThien_3_VoTinhDaKich;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_ThangThien_3_VoTinhDaKich = value;
			}
		}

		// Token: 0x17000770 RID: 1904
		// (get) Token: 0x06001A67 RID: 6759 RVA: 0x001FDD5C File Offset: 0x001FBF5C
		// (set) Token: 0x06001A68 RID: 6760 RVA: 0x000088A9 File Offset: 0x00006AA9
		public int VatPham_ThuocTinh_ThemVao_ThangThien_3_DiNhuKhacCuong
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_ThangThien_3_DiNhuKhacCuong;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_ThangThien_3_DiNhuKhacCuong = value;
			}
		}

		// Token: 0x17000771 RID: 1905
		// (get) Token: 0x06001A69 RID: 6761 RVA: 0x001FDD74 File Offset: 0x001FBF74
		// (set) Token: 0x06001A6A RID: 6762 RVA: 0x000088B3 File Offset: 0x00006AB3
		public int VatPham_ThuocTinh_ThemVao_ThangThien_3_NoiTucHanhTam
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_ThangThien_3_NoiTucHanhTam;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_ThangThien_3_NoiTucHanhTam = value;
			}
		}

		// Token: 0x17000772 RID: 1906
		// (get) Token: 0x06001A6B RID: 6763 RVA: 0x001FDD8C File Offset: 0x001FBF8C
		// (set) Token: 0x06001A6C RID: 6764 RVA: 0x000088BD File Offset: 0x00006ABD
		public int VatPham_ThuocTinh_ThemVao_ThangThien_2_ThienMaHoThe
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_ThangThien_2_ThienMaHoThe;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_ThangThien_2_ThienMaHoThe = value;
			}
		}

		// Token: 0x17000773 RID: 1907
		// (get) Token: 0x06001A6D RID: 6765 RVA: 0x001FDDA4 File Offset: 0x001FBFA4
		// (set) Token: 0x06001A6E RID: 6766 RVA: 0x000088C7 File Offset: 0x00006AC7
		public int VatPham_ThuocTinh_ThemVao_ThangThien_1_HanhPhongLongVu
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_ThangThien_1_HanhPhongLongVu;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_ThangThien_1_HanhPhongLongVu = value;
			}
		}

		// Token: 0x17000774 RID: 1908
		// (get) Token: 0x06001A6F RID: 6767 RVA: 0x001FDDBC File Offset: 0x001FBFBC
		// (set) Token: 0x06001A70 RID: 6768 RVA: 0x000088D1 File Offset: 0x00006AD1
		public int VatPham_ThuocTinh_ThemVao_ThangThien_4_HuyenTiChanMach
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_ThangThien_4_HuyenTiChanMach;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_ThangThien_4_HuyenTiChanMach = value;
			}
		}

		// Token: 0x17000775 RID: 1909
		// (get) Token: 0x06001A71 RID: 6769 RVA: 0x001FDDD4 File Offset: 0x001FBFD4
		// (set) Token: 0x06001A72 RID: 6770 RVA: 0x000088DB File Offset: 0x00006ADB
		public int VatPham_ThuocTinh_ThemVao_ThangThien_3_TuDaThuCa
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_ThangThien_3_TuDaThuCa;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_ThangThien_3_TuDaThuCa = value;
			}
		}

		// Token: 0x17000776 RID: 1910
		// (get) Token: 0x06001A73 RID: 6771 RVA: 0x001FDDEC File Offset: 0x001FBFEC
		// (set) Token: 0x06001A74 RID: 6772 RVA: 0x000088E5 File Offset: 0x00006AE5
		public int VatPham_ThuocTinh_ThemVao_ThangThien_2_TamDamAnhNguyet
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_ThangThien_2_TamDamAnhNguyet;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_ThangThien_2_TamDamAnhNguyet = value;
			}
		}

		// Token: 0x17000777 RID: 1911
		// (get) Token: 0x06001A75 RID: 6773 RVA: 0x001FDE04 File Offset: 0x001FC004
		// (set) Token: 0x06001A76 RID: 6774 RVA: 0x000088EF File Offset: 0x00006AEF
		public int VatPham_ThuocTinh_ThemVao_ThangThien_1_LucPhachHoaSon
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_ThangThien_1_LucPhachHoaSon;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_ThangThien_1_LucPhachHoaSon = value;
			}
		}

		// Token: 0x17000778 RID: 1912
		// (get) Token: 0x06001A77 RID: 6775 RVA: 0x001FDE1C File Offset: 0x001FC01C
		// (set) Token: 0x06001A78 RID: 6776 RVA: 0x000088F9 File Offset: 0x00006AF9
		public int VatPham_ThuocTinh_ThemVao_ThangThien_1_TruongHong_QuanNhat
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_ThangThien_1_TruongHong_QuanNhat;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_ThangThien_1_TruongHong_QuanNhat = value;
			}
		}

		// Token: 0x17000779 RID: 1913
		// (get) Token: 0x06001A79 RID: 6777 RVA: 0x001FDE34 File Offset: 0x001FC034
		// (set) Token: 0x06001A7A RID: 6778 RVA: 0x00008903 File Offset: 0x00006B03
		public int VatPham_ThuocTinh_ThemVao_ThangThien_1_KimChungCuongKhi
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_ThangThien_1_KimChungCuongKhi;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_ThangThien_1_KimChungCuongKhi = value;
			}
		}

		// Token: 0x1700077A RID: 1914
		// (get) Token: 0x06001A7B RID: 6779 RVA: 0x001FDE4C File Offset: 0x001FC04C
		// (set) Token: 0x06001A7C RID: 6780 RVA: 0x0000890D File Offset: 0x00006B0D
		public int VatPham_ThuocTinh_ThemVao_ThangThien_1_VanKhiHanhTam
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_ThangThien_1_VanKhiHanhTam;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_ThangThien_1_VanKhiHanhTam = value;
			}
		}

		// Token: 0x1700077B RID: 1915
		// (get) Token: 0x06001A7D RID: 6781 RVA: 0x001FDE64 File Offset: 0x001FC064
		// (set) Token: 0x06001A7E RID: 6782 RVA: 0x00008917 File Offset: 0x00006B17
		public int VatPham_ThuocTinh_ThemVao_ThangThien_1_ChinhBanBoiNguyen
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_ThangThien_1_ChinhBanBoiNguyen;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_ThangThien_1_ChinhBanBoiNguyen = value;
			}
		}

		// Token: 0x1700077C RID: 1916
		// (get) Token: 0x06001A7F RID: 6783 RVA: 0x001FDE7C File Offset: 0x001FC07C
		// (set) Token: 0x06001A80 RID: 6784 RVA: 0x00008921 File Offset: 0x00006B21
		public int VatPham_ThuocTinh_ThemVao_ThangThien_1_VanKhi_LieuThuong
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_ThangThien_1_VanKhi_LieuThuong;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_ThangThien_1_VanKhi_LieuThuong = value;
			}
		}

		// Token: 0x1700077D RID: 1917
		// (get) Token: 0x06001A81 RID: 6785 RVA: 0x001FDE94 File Offset: 0x001FC094
		// (set) Token: 0x06001A82 RID: 6786 RVA: 0x0000892B File Offset: 0x00006B2B
		public int VatPham_ThuocTinh_ThemVao_ThangThien_1_BachBien_ThanHanh
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_ThangThien_1_BachBien_ThanHanh;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_ThangThien_1_BachBien_ThanHanh = value;
			}
		}

		// Token: 0x1700077E RID: 1918
		// (get) Token: 0x06001A83 RID: 6787 RVA: 0x001FDEAC File Offset: 0x001FC0AC
		// (set) Token: 0x06001A84 RID: 6788 RVA: 0x00008935 File Offset: 0x00006B35
		public int VatPham_ThuocTinh_ThemVao_ThangThien_1_CuongPhongThienY
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_ThangThien_1_CuongPhongThienY;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_ThangThien_1_CuongPhongThienY = value;
			}
		}

		// Token: 0x1700077F RID: 1919
		// (get) Token: 0x06001A85 RID: 6789 RVA: 0x001FDEC4 File Offset: 0x001FC0C4
		// (set) Token: 0x06001A86 RID: 6790 RVA: 0x0000893F File Offset: 0x00006B3F
		public int VatPham_ThuocTinh_ThemVao_ThangThien_1_PhiHoaDiemThuy
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_ThangThien_1_PhiHoaDiemThuy;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_ThangThien_1_PhiHoaDiemThuy = value;
			}
		}

		// Token: 0x17000780 RID: 1920
		// (get) Token: 0x06001A87 RID: 6791 RVA: 0x001FDEDC File Offset: 0x001FC0DC
		// (set) Token: 0x06001A88 RID: 6792 RVA: 0x00008949 File Offset: 0x00006B49
		public int VatPham_ThuocTinh_ThangCap_XacSuat_ThanhCong
		{
			get
			{
				return this._VatPham_ThuocTinh_ThangCap_XacSuat_ThanhCong;
			}
			set
			{
				this._VatPham_ThuocTinh_ThangCap_XacSuat_ThanhCong = value;
			}
		}

		// Token: 0x17000781 RID: 1921
		// (get) Token: 0x06001A89 RID: 6793 RVA: 0x001FDEF4 File Offset: 0x001FC0F4
		// (set) Token: 0x06001A8A RID: 6794 RVA: 0x00008953 File Offset: 0x00006B53
		public int VatPham_ThuocTinh_ThemVao_MucThuongTon
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_MucThuongTon;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_MucThuongTon = value;
			}
		}

		// Token: 0x17000782 RID: 1922
		// (get) Token: 0x06001A8B RID: 6795 RVA: 0x001FDF0C File Offset: 0x001FC10C
		// (set) Token: 0x06001A8C RID: 6796 RVA: 0x0000895D File Offset: 0x00006B5D
		public int VatPham_ThuocTinh_GiamXuong_MucThuongTon
		{
			get
			{
				return this._VatPham_ThuocTinh_GiamXuong_MucThuongTon;
			}
			set
			{
				this._VatPham_ThuocTinh_GiamXuong_MucThuongTon = value;
			}
		}

		// Token: 0x17000783 RID: 1923
		// (get) Token: 0x06001A8D RID: 6797 RVA: 0x001FDF24 File Offset: 0x001FC124
		// (set) Token: 0x06001A8E RID: 6798 RVA: 0x00008967 File Offset: 0x00006B67
		public double VatPham_ThuocTinh_ThemVao_TrungDoc_TiLe_TiLePhanTram
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_TrungDoc_TiLe_TiLePhanTram;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_TrungDoc_TiLe_TiLePhanTram = value;
			}
		}

		// Token: 0x17000784 RID: 1924
		// (get) Token: 0x06001A8F RID: 6799 RVA: 0x001FDF3C File Offset: 0x001FC13C
		// (set) Token: 0x06001A90 RID: 6800 RVA: 0x00008971 File Offset: 0x00006B71
		public double VatPham_ThuocTinh_ThemVao_CuongHoa
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_CuongHoa;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_CuongHoa = value;
			}
		}

		// Token: 0x17000785 RID: 1925
		// (get) Token: 0x06001A91 RID: 6801 RVA: 0x001FDF54 File Offset: 0x001FC154
		// (set) Token: 0x06001A92 RID: 6802 RVA: 0x0000897B File Offset: 0x00006B7B
		public int VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang
		{
			get
			{
				return this._VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang;
			}
			set
			{
				this._VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang = value;
			}
		}

		// Token: 0x17000786 RID: 1926
		// (get) Token: 0x06001A93 RID: 6803 RVA: 0x001FDF6C File Offset: 0x001FC16C
		// (set) Token: 0x06001A94 RID: 6804 RVA: 0x00008985 File Offset: 0x00006B85
		public int VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew
		{
			get
			{
				return this._VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew;
			}
			set
			{
				this._VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew = value;
			}
		}

		// Token: 0x17000787 RID: 1927
		// (get) Token: 0x06001A95 RID: 6805 RVA: 0x001FDF84 File Offset: 0x001FC184
		// (set) Token: 0x06001A96 RID: 6806 RVA: 0x0000898F File Offset: 0x00006B8F
		public int VatPham_ThuocTinh_ThuHoach_DuocTienTai_GiaTang
		{
			get
			{
				return this._VatPham_ThuocTinh_ThuHoach_DuocTienTai_GiaTang;
			}
			set
			{
				this._VatPham_ThuocTinh_ThuHoach_DuocTienTai_GiaTang = value;
			}
		}

		// Token: 0x17000788 RID: 1928
		// (get) Token: 0x06001A97 RID: 6807 RVA: 0x001FDF9C File Offset: 0x001FC19C
		// (set) Token: 0x06001A98 RID: 6808 RVA: 0x00008999 File Offset: 0x00006B99
		public int VatPham_ThuocTinh_TuVong_TonThat_KinhNghiem_GiamBot
		{
			get
			{
				return this._VatPham_ThuocTinh_TuVong_TonThat_KinhNghiem_GiamBot;
			}
			set
			{
				this._VatPham_ThuocTinh_TuVong_TonThat_KinhNghiem_GiamBot = value;
			}
		}

		// Token: 0x17000789 RID: 1929
		// (get) Token: 0x06001A99 RID: 6809 RVA: 0x001FDFB4 File Offset: 0x001FC1B4
		// (set) Token: 0x06001A9A RID: 6810 RVA: 0x000089A3 File Offset: 0x00006BA3
		public int VatPham_ThuocTinh_KinhNghiem_ThuHoach_Duoc_GiaTang
		{
			get
			{
				return this._VatPham_ThuocTinh_KinhNghiem_ThuHoach_Duoc_GiaTang;
			}
			set
			{
				this._VatPham_ThuocTinh_KinhNghiem_ThuHoach_Duoc_GiaTang = value;
			}
		}

		// Token: 0x1700078A RID: 1930
		// (get) Token: 0x06001A9B RID: 6811 RVA: 0x001FDFCC File Offset: 0x001FC1CC
		// (set) Token: 0x06001A9C RID: 6812 RVA: 0x000089AD File Offset: 0x00006BAD
		public int VatPham_ThuocTinh_ThemVao_TuHao_KimChungCanhKhi
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_TuHao_KimChungCanhKhi;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_TuHao_KimChungCanhKhi = value;
			}
		}

		// Token: 0x1700078B RID: 1931
		// (get) Token: 0x06001A9D RID: 6813 RVA: 0x001FDFE4 File Offset: 0x001FC1E4
		// (set) Token: 0x06001A9E RID: 6814 RVA: 0x000089B7 File Offset: 0x00006BB7
		public int VatPham_ThuocTinh_ThemVao_TuHao_VanKhiLieuThuong
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_TuHao_VanKhiLieuThuong;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_TuHao_VanKhiLieuThuong = value;
			}
		}

		// Token: 0x1700078C RID: 1932
		// (get) Token: 0x06001A9F RID: 6815 RVA: 0x001FDFFC File Offset: 0x001FC1FC
		// (set) Token: 0x06001AA0 RID: 6816 RVA: 0x000089C1 File Offset: 0x00006BC1
		public int VatPham_ThuocTinh_ThemVao_TuHao_LienHoanPhiVu
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_TuHao_LienHoanPhiVu;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_TuHao_LienHoanPhiVu = value;
			}
		}

		// Token: 0x1700078D RID: 1933
		// (get) Token: 0x06001AA1 RID: 6817 RVA: 0x001FE014 File Offset: 0x001FC214
		// (set) Token: 0x06001AA2 RID: 6818 RVA: 0x000089CB File Offset: 0x00006BCB
		public int VatPham_ThuocTinh_ThemVao_TuHao_ChanhBanBoiNguyen
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_TuHao_ChanhBanBoiNguyen;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_TuHao_ChanhBanBoiNguyen = value;
			}
		}

		// Token: 0x1700078E RID: 1934
		// (get) Token: 0x06001AA3 RID: 6819 RVA: 0x001FE02C File Offset: 0x001FC22C
		// (set) Token: 0x06001AA4 RID: 6820 RVA: 0x000089D5 File Offset: 0x00006BD5
		public int VatPham_ThuocTinh_ThemVao_TuHao_CuongPhongVanPha
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_TuHao_CuongPhongVanPha;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_TuHao_CuongPhongVanPha = value;
			}
		}

		// Token: 0x1700078F RID: 1935
		// (get) Token: 0x06001AA5 RID: 6821 RVA: 0x001FE044 File Offset: 0x001FC244
		// (set) Token: 0x06001AA6 RID: 6822 RVA: 0x000089DF File Offset: 0x00006BDF
		public int VatPham_ThuocTinh_ThemVao_TuHao_DiTinhVanThien
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_TuHao_DiTinhVanThien;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_TuHao_DiTinhVanThien = value;
			}
		}

		// Token: 0x17000790 RID: 1936
		// (get) Token: 0x06001AA7 RID: 6823 RVA: 0x001FE05C File Offset: 0x001FC25C
		// (set) Token: 0x06001AA8 RID: 6824 RVA: 0x000089E9 File Offset: 0x00006BE9
		public int VatPham_ThuocTinh_ThemVao_TuHao_ChanVuTuyetKich
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_TuHao_ChanVuTuyetKich;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_TuHao_ChanVuTuyetKich = value;
			}
		}

		// Token: 0x17000791 RID: 1937
		// (get) Token: 0x06001AA9 RID: 6825 RVA: 0x001FE074 File Offset: 0x001FC274
		// (set) Token: 0x06001AAA RID: 6826 RVA: 0x000089F3 File Offset: 0x00006BF3
		public int VatPham_ThuocTinh_ThemVao_TuHao_PhatNhietKhiDan
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_TuHao_PhatNhietKhiDan;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_TuHao_PhatNhietKhiDan = value;
			}
		}

		// Token: 0x17000792 RID: 1938
		// (get) Token: 0x06001AAB RID: 6827 RVA: 0x001FE08C File Offset: 0x001FC28C
		// (set) Token: 0x06001AAC RID: 6828 RVA: 0x000089FD File Offset: 0x00006BFD
		public int VatPham_ThuocTinh_ThemVao_TuHao_DiCongViThu
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_TuHao_DiCongViThu;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_TuHao_DiCongViThu = value;
			}
		}

		// Token: 0x17000793 RID: 1939
		// (get) Token: 0x06001AAD RID: 6829 RVA: 0x001FE0A4 File Offset: 0x001FC2A4
		// (set) Token: 0x06001AAE RID: 6830 RVA: 0x00008A07 File Offset: 0x00006C07
		public int VatPham_ThuocTinh_ThemVao_TuHao_NhatDiemKichPha
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_TuHao_NhatDiemKichPha;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_TuHao_NhatDiemKichPha = value;
			}
		}

		// Token: 0x17000794 RID: 1940
		// (get) Token: 0x06001AAF RID: 6831 RVA: 0x001FE0BC File Offset: 0x001FC2BC
		// (set) Token: 0x06001AB0 RID: 6832 RVA: 0x00008A11 File Offset: 0x00006C11
		public int VatPham_ThuocTinh_ThemVao_TuHao_ToiCuongHongDiem
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_TuHao_ToiCuongHongDiem;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_TuHao_ToiCuongHongDiem = value;
			}
		}

		// Token: 0x17000795 RID: 1941
		// (get) Token: 0x06001AB1 RID: 6833 RVA: 0x001FE0D4 File Offset: 0x001FC2D4
		// (set) Token: 0x06001AB2 RID: 6834 RVA: 0x00008A1B File Offset: 0x00006C1B
		public int VatPham_ThuocTinh_ThemVao_DieuYen_HapHuyetTienCong
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_DieuYen_HapHuyetTienCong;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_DieuYen_HapHuyetTienCong = value;
			}
		}

		// Token: 0x17000796 RID: 1942
		// (get) Token: 0x06001AB3 RID: 6835 RVA: 0x001FE0EC File Offset: 0x001FC2EC
		// (set) Token: 0x06001AB4 RID: 6836 RVA: 0x00008A25 File Offset: 0x00006C25
		public int VatPham_ThuocTinh_ThemVao_ThanNu_VanKhiHanhTam
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_ThanNu_VanKhiHanhTam;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_ThanNu_VanKhiHanhTam = value;
			}
		}

		// Token: 0x17000797 RID: 1943
		// (get) Token: 0x06001AB5 RID: 6837 RVA: 0x001FE104 File Offset: 0x001FC304
		// (set) Token: 0x06001AB6 RID: 6838 RVA: 0x00008A2F File Offset: 0x00006C2F
		public int VatPham_ThuocTinh_ThemVao_ThanNu_ThaiCucTamPhap
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_ThanNu_ThaiCucTamPhap;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_ThanNu_ThaiCucTamPhap = value;
			}
		}

		// Token: 0x17000798 RID: 1944
		// (get) Token: 0x06001AB7 RID: 6839 RVA: 0x001FE11C File Offset: 0x001FC31C
		// (set) Token: 0x06001AB8 RID: 6840 RVA: 0x00008A39 File Offset: 0x00006C39
		public int VatPham_ThuocTinh_ThemVao_ThanNu_ThanLucKichPhat
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_ThanNu_ThanLucKichPhat;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_ThanNu_ThanLucKichPhat = value;
			}
		}

		// Token: 0x17000799 RID: 1945
		// (get) Token: 0x06001AB9 RID: 6841 RVA: 0x001FE134 File Offset: 0x001FC334
		// (set) Token: 0x06001ABA RID: 6842 RVA: 0x00008A43 File Offset: 0x00006C43
		public int VatPham_ThuocTinh_ThemVao_ThanNu_SatTinhNghiaKhi
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_ThanNu_SatTinhNghiaKhi;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_ThanNu_SatTinhNghiaKhi = value;
			}
		}

		// Token: 0x1700079A RID: 1946
		// (get) Token: 0x06001ABB RID: 6843 RVA: 0x001FE14C File Offset: 0x001FC34C
		// (set) Token: 0x06001ABC RID: 6844 RVA: 0x00008A4D File Offset: 0x00006C4D
		public int VatPham_ThuocTinh_ThemVao_ThanNu_TayTuyDichCan
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_ThanNu_TayTuyDichCan;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_ThanNu_TayTuyDichCan = value;
			}
		}

		// Token: 0x1700079B RID: 1947
		// (get) Token: 0x06001ABD RID: 6845 RVA: 0x001FE164 File Offset: 0x001FC364
		// (set) Token: 0x06001ABE RID: 6846 RVA: 0x00008A57 File Offset: 0x00006C57
		public int VatPham_ThuocTinh_ThemVao_ThanNu_HacHoaManKhai
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_ThanNu_HacHoaManKhai;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_ThanNu_HacHoaManKhai = value;
			}
		}

		// Token: 0x1700079C RID: 1948
		// (get) Token: 0x06001ABF RID: 6847 RVA: 0x001FE17C File Offset: 0x001FC37C
		// (set) Token: 0x06001AC0 RID: 6848 RVA: 0x00008A61 File Offset: 0x00006C61
		public int VatPham_ThuocTinh_ThemVao_ThanNu_DieuThuHoiXuan
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_ThanNu_DieuThuHoiXuan;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_ThanNu_DieuThuHoiXuan = value;
			}
		}

		// Token: 0x1700079D RID: 1949
		// (get) Token: 0x06001AC1 RID: 6849 RVA: 0x001FE194 File Offset: 0x001FC394
		// (set) Token: 0x06001AC2 RID: 6850 RVA: 0x00008A6B File Offset: 0x00006C6B
		public int VatPham_ThuocTinh_ThemVao_ThanNu_TruongCongKichLuc
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_ThanNu_TruongCongKichLuc;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_ThanNu_TruongCongKichLuc = value;
			}
		}

		// Token: 0x1700079E RID: 1950
		// (get) Token: 0x06001AC3 RID: 6851 RVA: 0x001FE1AC File Offset: 0x001FC3AC
		// (set) Token: 0x06001AC4 RID: 6852 RVA: 0x00008A75 File Offset: 0x00006C75
		public int VatPham_ThuocTinh_ThemVao_ThanNu_HacHoaTapTrung
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_ThanNu_HacHoaTapTrung;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_ThanNu_HacHoaTapTrung = value;
			}
		}

		// Token: 0x1700079F RID: 1951
		// (get) Token: 0x06001AC5 RID: 6853 RVA: 0x001FE1C4 File Offset: 0x001FC3C4
		// (set) Token: 0x06001AC6 RID: 6854 RVA: 0x00008A7F File Offset: 0x00006C7F
		public int VatPham_ThuocTinh_ThemVao_ThanNu_ChanVuTuyetKich
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_ThanNu_ChanVuTuyetKich;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_ThanNu_ChanVuTuyetKich = value;
			}
		}

		// Token: 0x170007A0 RID: 1952
		// (get) Token: 0x06001AC7 RID: 6855 RVA: 0x001FE1DC File Offset: 0x001FC3DC
		// (set) Token: 0x06001AC8 RID: 6856 RVA: 0x00008A89 File Offset: 0x00006C89
		public int VatPham_ThuocTinh_ThemVao_ThanNu_VanDocBatXam
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_ThanNu_VanDocBatXam;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_ThanNu_VanDocBatXam = value;
			}
		}

		// Token: 0x170007A1 RID: 1953
		// (get) Token: 0x06001AC9 RID: 6857 RVA: 0x001FE1F4 File Offset: 0x001FC3F4
		// (set) Token: 0x06001ACA RID: 6858 RVA: 0x00008A93 File Offset: 0x00006C93
		public int VatPham_ThuocTinh_ThemVao_QuyenSu_NoHaoNhatThanh
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_QuyenSu_NoHaoNhatThanh;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_QuyenSu_NoHaoNhatThanh = value;
			}
		}

		// Token: 0x170007A2 RID: 1954
		// (get) Token: 0x06001ACB RID: 6859 RVA: 0x001FE20C File Offset: 0x001FC40C
		// (set) Token: 0x06001ACC RID: 6860 RVA: 0x00008A9D File Offset: 0x00006C9D
		public int VatPham_ThuocTinh_ThemVao_QuyenSu_VanKhiLieuThuong
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_QuyenSu_VanKhiLieuThuong;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_QuyenSu_VanKhiLieuThuong = value;
			}
		}

		// Token: 0x170007A3 RID: 1955
		// (get) Token: 0x06001ACD RID: 6861 RVA: 0x001FE224 File Offset: 0x001FC424
		// (set) Token: 0x06001ACE RID: 6862 RVA: 0x00008AA7 File Offset: 0x00006CA7
		public int VatPham_ThuocTinh_ThemVao_QuyenSu_NgungThanTuKhi
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_QuyenSu_NgungThanTuKhi;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_QuyenSu_NgungThanTuKhi = value;
			}
		}

		// Token: 0x170007A4 RID: 1956
		// (get) Token: 0x06001ACF RID: 6863 RVA: 0x001FE23C File Offset: 0x001FC43C
		// (set) Token: 0x06001AD0 RID: 6864 RVA: 0x00008AB1 File Offset: 0x00006CB1
		public int VatPham_ThuocTinh_ThemVao_QuyenSu_CuongPhongVanPha
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_QuyenSu_CuongPhongVanPha;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_QuyenSu_CuongPhongVanPha = value;
			}
		}

		// Token: 0x170007A5 RID: 1957
		// (get) Token: 0x06001AD1 RID: 6865 RVA: 0x001FE254 File Offset: 0x001FC454
		// (set) Token: 0x06001AD2 RID: 6866 RVA: 0x00008ABB File Offset: 0x00006CBB
		public int VatPham_ThuocTinh_ThemVao_QuyenSu_KimCuongBatHoai
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_QuyenSu_KimCuongBatHoai;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_QuyenSu_KimCuongBatHoai = value;
			}
		}

		// Token: 0x170007A6 RID: 1958
		// (get) Token: 0x06001AD3 RID: 6867 RVA: 0x001FE26C File Offset: 0x001FC46C
		// (set) Token: 0x06001AD4 RID: 6868 RVA: 0x00008AC5 File Offset: 0x00006CC5
		public int VatPham_ThuocTinh_ThemVao_QuyenSu_QuyPhongDienBich
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_QuyenSu_QuyPhongDienBich;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_QuyenSu_QuyPhongDienBich = value;
			}
		}

		// Token: 0x170007A7 RID: 1959
		// (get) Token: 0x06001AD5 RID: 6869 RVA: 0x001FE284 File Offset: 0x001FC484
		// (set) Token: 0x06001AD6 RID: 6870 RVA: 0x00008ACF File Offset: 0x00006CCF
		public int VatPham_ThuocTinh_ThemVao_QuyenSu_VatNgaNhatThe
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_QuyenSu_VatNgaNhatThe;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_QuyenSu_VatNgaNhatThe = value;
			}
		}

		// Token: 0x170007A8 RID: 1960
		// (get) Token: 0x06001AD7 RID: 6871 RVA: 0x001FE29C File Offset: 0x001FC49C
		// (set) Token: 0x06001AD8 RID: 6872 RVA: 0x00008AD9 File Offset: 0x00006CD9
		public int VatPham_ThuocTinh_ThemVao_QuyenSu_NoTamXuatKich
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_QuyenSu_NoTamXuatKich;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_QuyenSu_NoTamXuatKich = value;
			}
		}

		// Token: 0x170007A9 RID: 1961
		// (get) Token: 0x06001AD9 RID: 6873 RVA: 0x001FE2B4 File Offset: 0x001FC4B4
		// (set) Token: 0x06001ADA RID: 6874 RVA: 0x00008AE3 File Offset: 0x00006CE3
		public int VatPham_ThuocTinh_ThemVao_QuyenSu_LinhGiapHoThan
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_QuyenSu_LinhGiapHoThan;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_QuyenSu_LinhGiapHoThan = value;
			}
		}

		// Token: 0x170007AA RID: 1962
		// (get) Token: 0x06001ADB RID: 6875 RVA: 0x001FE2CC File Offset: 0x001FC4CC
		// (set) Token: 0x06001ADC RID: 6876 RVA: 0x00008AED File Offset: 0x00006CED
		public int VatPham_ThuocTinh_ThemVao_QuyenSu_MaPhuViCham
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_QuyenSu_MaPhuViCham;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_QuyenSu_MaPhuViCham = value;
			}
		}

		// Token: 0x170007AB RID: 1963
		// (get) Token: 0x06001ADD RID: 6877 RVA: 0x001FE2E4 File Offset: 0x001FC4E4
		// (set) Token: 0x06001ADE RID: 6878 RVA: 0x00008AF7 File Offset: 0x00006CF7
		public int VatPham_ThuocTinh_ThemVao_QuyenSu_ThienHaCuongPhong
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_QuyenSu_ThienHaCuongPhong;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_QuyenSu_ThienHaCuongPhong = value;
			}
		}

		// Token: 0x170007AC RID: 1964
		// (get) Token: 0x06001ADF RID: 6879 RVA: 0x001FE2FC File Offset: 0x001FC4FC
		// (set) Token: 0x06001AE0 RID: 6880 RVA: 0x00008B01 File Offset: 0x00006D01
		public int VatPham_ThuocTinh_ThemVao_DieuYen_KichHoatCuongLuc
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_DieuYen_KichHoatCuongLuc;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_DieuYen_KichHoatCuongLuc = value;
			}
		}

		// Token: 0x170007AD RID: 1965
		// (get) Token: 0x06001AE1 RID: 6881 RVA: 0x001FE314 File Offset: 0x001FC514
		// (set) Token: 0x06001AE2 RID: 6882 RVA: 0x00008B0B File Offset: 0x00006D0B
		public int VatPham_ThuocTinh_ThemVao_DieuYen_HapThuChuongLuc
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_DieuYen_HapThuChuongLuc;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_DieuYen_HapThuChuongLuc = value;
			}
		}

		// Token: 0x170007AE RID: 1966
		// (get) Token: 0x06001AE3 RID: 6883 RVA: 0x001FE32C File Offset: 0x001FC52C
		// (set) Token: 0x06001AE4 RID: 6884 RVA: 0x00008B15 File Offset: 0x00006D15
		public int VatPham_ThuocTinh_ThemVao_DieuYen_BachBienThanHanh
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_DieuYen_BachBienThanHanh;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_DieuYen_BachBienThanHanh = value;
			}
		}

		// Token: 0x170007AF RID: 1967
		// (get) Token: 0x06001AE5 RID: 6885 RVA: 0x001FE344 File Offset: 0x001FC544
		// (set) Token: 0x06001AE6 RID: 6886 RVA: 0x00008B1F File Offset: 0x00006D1F
		public int VatPham_ThuocTinh_ThemVao_DieuYen_HuyenVuThanCong
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_DieuYen_HuyenVuThanCong;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_DieuYen_HuyenVuThanCong = value;
			}
		}

		// Token: 0x170007B0 RID: 1968
		// (get) Token: 0x06001AE7 RID: 6887 RVA: 0x001FE35C File Offset: 0x001FC55C
		// (set) Token: 0x06001AE8 RID: 6888 RVA: 0x00008B29 File Offset: 0x00006D29
		public int VatPham_ThuocTinh_ThemVao_DieuYen_HuyenVuChiDiem
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_DieuYen_HuyenVuChiDiem;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_DieuYen_HuyenVuChiDiem = value;
			}
		}

		// Token: 0x170007B1 RID: 1969
		// (get) Token: 0x06001AE9 RID: 6889 RVA: 0x001FE374 File Offset: 0x001FC574
		// (set) Token: 0x06001AEA RID: 6890 RVA: 0x00008B33 File Offset: 0x00006D33
		public int VatPham_ThuocTinh_ThemVao_DieuYen_HuyenVuCuongKich
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_DieuYen_HuyenVuCuongKich;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_DieuYen_HuyenVuCuongKich = value;
			}
		}

		// Token: 0x170007B2 RID: 1970
		// (get) Token: 0x06001AEB RID: 6891 RVA: 0x001FE38C File Offset: 0x001FC58C
		// (set) Token: 0x06001AEC RID: 6892 RVA: 0x00008B3D File Offset: 0x00006D3D
		public int VatPham_ThuocTinh_ThemVao_DieuYen_HuyenVuNguyHoa
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_DieuYen_HuyenVuNguyHoa;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_DieuYen_HuyenVuNguyHoa = value;
			}
		}

		// Token: 0x170007B3 RID: 1971
		// (get) Token: 0x06001AED RID: 6893 RVA: 0x001FE3A4 File Offset: 0x001FC5A4
		// (set) Token: 0x06001AEE RID: 6894 RVA: 0x00008B47 File Offset: 0x00006D47
		public int VatPham_ThuocTinh_ThemVao_DieuYen_HoThanKhoiNguyen
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_DieuYen_HoThanKhoiNguyen;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_DieuYen_HoThanKhoiNguyen = value;
			}
		}

		// Token: 0x170007B4 RID: 1972
		// (get) Token: 0x06001AEF RID: 6895 RVA: 0x001FE3BC File Offset: 0x001FC5BC
		// (set) Token: 0x06001AF0 RID: 6896 RVA: 0x00008B51 File Offset: 0x00006D51
		public int VatPham_ThuocTinh_ThemVao_DieuYen_TatDoThichHoaThan
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_DieuYen_TatDoThichHoaThan;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_DieuYen_TatDoThichHoaThan = value;
			}
		}

		// Token: 0x170007B5 RID: 1973
		// (get) Token: 0x06001AF1 RID: 6897 RVA: 0x001FE3D4 File Offset: 0x001FC5D4
		// (set) Token: 0x06001AF2 RID: 6898 RVA: 0x00008B5B File Offset: 0x00006D5B
		public int VatPham_ThuocTinh_ThemVao_DieuYen_NoKhiXungThien
		{
			get
			{
				return this._VatPham_ThuocTinh_ThemVao_DieuYen_NoKhiXungThien;
			}
			set
			{
				this._VatPham_ThuocTinh_ThemVao_DieuYen_NoKhiXungThien = value;
			}
		}

		// Token: 0x170007B6 RID: 1974
		// (get) Token: 0x06001AF3 RID: 6899 RVA: 0x001FE3EC File Offset: 0x001FC5EC
		// (set) Token: 0x06001AF4 RID: 6900 RVA: 0x00008B65 File Offset: 0x00006D65
		public string VatPham_ThuocTinh_NhietHuyetThach
		{
			get
			{
				return this._VatPham_ThuocTinh_NhietHuyetThach;
			}
			set
			{
				this._VatPham_ThuocTinh_NhietHuyetThach = value;
			}
		}

		// Token: 0x170007B7 RID: 1975
		// (get) Token: 0x06001AF5 RID: 6901 RVA: 0x001FE404 File Offset: 0x001FC604
		// (set) Token: 0x06001AF6 RID: 6902 RVA: 0x00008B6F File Offset: 0x00006D6F
		public string VatPham_ThuocTinh_AoChoangBang
		{
			get
			{
				return this._VatPham_ThuocTinh_AoChoangBang;
			}
			set
			{
				this._VatPham_ThuocTinh_AoChoangBang = value;
			}
		}

		// Token: 0x170007B8 RID: 1976
		// (get) Token: 0x06001AF7 RID: 6903 RVA: 0x001FE41C File Offset: 0x001FC61C
		// (set) Token: 0x06001AF8 RID: 6904 RVA: 0x00008B79 File Offset: 0x00006D79
		public double VatPham_ThemVao_GiamNeTranh_DoiThu
		{
			get
			{
				return this._VatPham_ThemVao_GiamNeTranh_DoiThu;
			}
			set
			{
				this._VatPham_ThemVao_GiamNeTranh_DoiThu = value;
			}
		}

		// Token: 0x170007B9 RID: 1977
		// (get) Token: 0x06001AF9 RID: 6905 RVA: 0x001FE434 File Offset: 0x001FC634
		// (set) Token: 0x06001AFA RID: 6906 RVA: 0x00008B83 File Offset: 0x00006D83
		public int FLD_LEVEL
		{
			get
			{
				return this._FLD_LEVEL;
			}
			set
			{
				this._FLD_LEVEL = value;
			}
		}

		// Token: 0x170007BA RID: 1978
		// (get) Token: 0x06001AFB RID: 6907 RVA: 0x001FE44C File Offset: 0x001FC64C
		// (set) Token: 0x06001AFC RID: 6908 RVA: 0x00008B8D File Offset: 0x00006D8D
		public int FLD_RESIDE2
		{
			get
			{
				return this._FLD_RESIDE2;
			}
			set
			{
				this._FLD_RESIDE2 = value;
			}
		}

		// Token: 0x170007BB RID: 1979
		// (get) Token: 0x06001AFD RID: 6909 RVA: 0x001FE464 File Offset: 0x001FC664
		// (set) Token: 0x06001AFE RID: 6910 RVA: 0x00008B97 File Offset: 0x00006D97
		public int FLD_MAGIC0
		{
			get
			{
				byte[] array = new byte[4];
				Buffer.BlockCopy(this.VatPham_byte, 16, array, 0, 4);
				return Buffer.ToInt32(array, 0);
			}
			set
			{
				Buffer.BlockCopy(Buffer.GetBytes(value), 0, this.VatPham_byte, 16, 4);
			}
		}

        // Token: 0x170007BC RID: 1980
        // (get) Token: 0x06001AFF RID: 6911 RVA: 0x001FE498 File Offset: 0x001FC698
        public int FLD_CuongHoaLoaiHinh
        {
            get
            {
                int fld_MAGIC = this.FLD_MAGIC0;
                if (fld_MAGIC <= 0)
                {
                    return 0;
                }
                else
                {
                    string text = fld_MAGIC.ToString();
                    if (text.Length >= 8)
                    {
                        return int.Parse(text.Substring(text.Length - 8, 1));
                    }
                    else
                    {
                        return 0; // Hoặc giá trị mặc định hoặc xử lý lỗi
                    }
                }
            }
        }

        // Token: 0x170007BD RID: 1981
        // (get) Token: 0x06001B00 RID: 6912 RVA: 0x001FE4E4 File Offset: 0x001FC6E4
        public int FLD_CuongHoaSoLuong
		{
			get
			{
				int fld_MAGIC = this.FLD_MAGIC0;
				bool flag = fld_MAGIC <= 0;
				int num;
				if (flag)
				{
					num = 0;
				}
				else
				{
					string text = fld_MAGIC.ToString();
					num = int.Parse(text.Substring(text.Length - 2, 2));
				}
				return num;
			}
		}

		// Token: 0x170007BE RID: 1982
		// (get) Token: 0x06001B01 RID: 6913 RVA: 0x001FE530 File Offset: 0x001FC730
		public int FLDThuocTinhLoaiHinh
		{
			get
			{
				int fld_MAGIC = this.FLD_MAGIC0;
				bool flag = fld_MAGIC > 0 && fld_MAGIC > 1000000000;
				int num;
				if (flag)
				{
					string text = fld_MAGIC.ToString();
					num = int.Parse(text.Substring(text.Length - 4, 1));
				}
				else
				{
					num = 0;
				}
				return num;
			}
		}

		// Token: 0x170007BF RID: 1983
		// (get) Token: 0x06001B02 RID: 6914 RVA: 0x001FE584 File Offset: 0x001FC784
		public int FLDThuocTinhSoLuong
		{
			get
			{
				int fld_MAGIC = this.FLD_MAGIC0;
				bool flag = fld_MAGIC > 0 && fld_MAGIC > 1000000000;
				int num;
				if (flag)
				{
					string text = fld_MAGIC.ToString();
					num = int.Parse(text.Substring(text.Length - 3, 1));
				}
				else
				{
					num = 0;
				}
				return num;
			}
		}

		// Token: 0x170007C0 RID: 1984
		// (get) Token: 0x06001B03 RID: 6915 RVA: 0x001FE5D8 File Offset: 0x001FC7D8
		// (set) Token: 0x06001B04 RID: 6916 RVA: 0x00008BB0 File Offset: 0x00006DB0
		public int FLD_MAGIC1
		{
			get
			{
				byte[] array = new byte[4];
				Buffer.BlockCopy(this.VatPham_byte, 20, array, 0, 4);
				return Buffer.ToInt32(array, 0);
			}
			set
			{
				Buffer.BlockCopy(Buffer.GetBytes(value), 0, this.VatPham_byte, 20, 4);
			}
		}

		// Token: 0x170007C1 RID: 1985
		// (get) Token: 0x06001B05 RID: 6917 RVA: 0x001FE60C File Offset: 0x001FC80C
		// (set) Token: 0x06001B06 RID: 6918 RVA: 0x00008BC9 File Offset: 0x00006DC9
		public int FLD_MAGIC2
		{
			get
			{
				byte[] array = new byte[4];
				Buffer.BlockCopy(this.VatPham_byte, 24, array, 0, 4);
				return Buffer.ToInt32(array, 0);
			}
			set
			{
				Buffer.BlockCopy(Buffer.GetBytes(value), 0, this.VatPham_byte, 24, 4);
			}
		}

		// Token: 0x170007C2 RID: 1986
		// (get) Token: 0x06001B07 RID: 6919 RVA: 0x001FE640 File Offset: 0x001FC840
		// (set) Token: 0x06001B08 RID: 6920 RVA: 0x00008BE2 File Offset: 0x00006DE2
		public int FLD_MAGIC3
		{
			get
			{
				byte[] array = new byte[4];
				Buffer.BlockCopy(this.VatPham_byte, 28, array, 0, 4);
				return Buffer.ToInt32(array, 0);
			}
			set
			{
				Buffer.BlockCopy(Buffer.GetBytes(value), 0, this.VatPham_byte, 28, 4);
			}
		}

		// Token: 0x170007C3 RID: 1987
		// (get) Token: 0x06001B09 RID: 6921 RVA: 0x001FE674 File Offset: 0x001FC874
		// (set) Token: 0x06001B0A RID: 6922 RVA: 0x00008BFB File Offset: 0x00006DFB
		public int FLD_MAGIC4
		{
			get
			{
				byte[] array = new byte[4];
				Buffer.BlockCopy(this.VatPham_byte, 32, array, 0, 4);
				return Buffer.ToInt32(array, 0);
			}
			set
			{
				Buffer.BlockCopy(Buffer.GetBytes(value), 0, this.VatPham_byte, 32, 4);
			}
		}

		// Token: 0x170007C4 RID: 1988
		// (get) Token: 0x06001B0B RID: 6923 RVA: 0x001FE6A8 File Offset: 0x001FC8A8
		// (set) Token: 0x06001B0C RID: 6924 RVA: 0x00008C14 File Offset: 0x00006E14
		public int FLD_FJ_MAGIC0
		{
			get
			{
				byte[] array = new byte[2];
				Buffer.BlockCopy(this.VatPham_byte, 36, array, 0, 2);
				return (int)Buffer.ToInt16(array, 0);
			}
			set
			{
				Buffer.BlockCopy(Buffer.GetBytes(value), 0, this.VatPham_byte, 36, 4);
			}
		}

		// Token: 0x170007C5 RID: 1989
		// (get) Token: 0x06001B0D RID: 6925 RVA: 0x001FE6DC File Offset: 0x001FC8DC
		// (set) Token: 0x06001B0E RID: 6926 RVA: 0x00008C2D File Offset: 0x00006E2D
		public int FLD_FJ_MAGIC1
		{
			get
			{
				byte[] array = new byte[2];
				Buffer.BlockCopy(this.VatPham_byte, 38, array, 0, 2);
				return (int)Buffer.ToInt16(array, 0);
			}
			set
			{
				Buffer.BlockCopy(Buffer.GetBytes(value), 0, this.VatPham_byte, 38, 2);
			}
		}

		// Token: 0x170007C6 RID: 1990
		// (get) Token: 0x06001B0F RID: 6927 RVA: 0x001FE710 File Offset: 0x001FC910
		// (set) Token: 0x06001B10 RID: 6928 RVA: 0x001FE788 File Offset: 0x001FC988
		public int FLD_FJ_TrungCapPhuHon
		{
			get
			{
				int num;
				try
				{
					byte[] array = new byte[2];
					Buffer.BlockCopy(this.VatPham_byte, 40, array, 0, 2);
					num = (int)Buffer.ToInt16(array, 0);
				}
				catch (Exception ex)
				{
					Form1.WriteLine(1, "FLD_FJ_TrungCapPhuHon   Geterror：   [" + this.DatDuocVatPhamstring() + "]" + ((ex != null) ? ex.ToString() : null));
					num = 0;
				}
				return num;
			}
			set
			{
				try
				{
					bool flag = value > 0;
					if (flag)
					{
						Buffer.BlockCopy(Buffer.GetBytes(1), 0, this.VatPham_byte, 38, 2);
					}
					else
					{
						bool flag2 = value == 0;
						if (flag2)
						{
							Buffer.BlockCopy(Buffer.GetBytes(0), 0, this.VatPham_byte, 38, 2);
						}
					}
					Buffer.BlockCopy(Buffer.GetBytes(value), 0, this.VatPham_byte, 40, 2);
				}
				catch (Exception ex)
				{
					Form1.WriteLine(1, "FLD_FJ_TrungCapPhuHon   Seterror：   [" + this.DatDuocVatPhamstring() + "]" + ((ex != null) ? ex.ToString() : null));
				}
			}
		}

		// Token: 0x170007C7 RID: 1991
		// (get) Token: 0x06001B11 RID: 6929 RVA: 0x001FE830 File Offset: 0x001FCA30
		// (set) Token: 0x06001B12 RID: 6930 RVA: 0x00008C46 File Offset: 0x00006E46
		public int FLD_FJ_MAGIC2
		{
			get
			{
				byte[] array = new byte[2];
				Buffer.BlockCopy(this.VatPham_byte, 42, array, 0, 2);
				return (int)Buffer.ToInt16(array, 0);
			}
			set
			{
				Buffer.BlockCopy(Buffer.GetBytes(value), 0, this.VatPham_byte, 42, 2);
			}
		}

		// Token: 0x170007C8 RID: 1992
		// (get) Token: 0x06001B13 RID: 6931 RVA: 0x001FE864 File Offset: 0x001FCA64
		// (set) Token: 0x06001B14 RID: 6932 RVA: 0x00008C5F File Offset: 0x00006E5F
		public int FLD_FJ_MAGIC3
		{
			get
			{
				byte[] array = new byte[2];
				Buffer.BlockCopy(this.VatPham_byte, 44, array, 0, 2);
				return (int)Buffer.ToInt16(array, 0);
			}
			set
			{
				Buffer.BlockCopy(Buffer.GetBytes(value), 0, this.VatPham_byte, 44, 2);
			}
		}

		// Token: 0x170007C9 RID: 1993
		// (get) Token: 0x06001B15 RID: 6933 RVA: 0x001FE898 File Offset: 0x001FCA98
		// (set) Token: 0x06001B16 RID: 6934 RVA: 0x00008C78 File Offset: 0x00006E78
		public int FLD_FJ_MAGIC4
		{
			get
			{
				byte[] array = new byte[2];
				Buffer.BlockCopy(this.VatPham_byte, 46, array, 0, 2);
				return (int)Buffer.ToInt16(array, 0);
			}
			set
			{
				Buffer.BlockCopy(Buffer.GetBytes(value), 0, this.VatPham_byte, 46, 2);
			}
		}

		// Token: 0x170007CA RID: 1994
		// (get) Token: 0x06001B17 RID: 6935 RVA: 0x001FE8CC File Offset: 0x001FCACC
		// (set) Token: 0x06001B18 RID: 6936 RVA: 0x00008C91 File Offset: 0x00006E91
		public int FLD_FJ_MAGIC5
		{
			get
			{
				byte[] array = new byte[2];
				Buffer.BlockCopy(this.VatPham_byte, 48, array, 0, 2);
				return (int)Buffer.ToInt16(array, 0);
			}
			set
			{
				Buffer.BlockCopy(Buffer.GetBytes(value), 0, this.VatPham_byte, 48, 2);
			}
		}

		// Token: 0x170007CB RID: 1995
		// (get) Token: 0x06001B19 RID: 6937 RVA: 0x001FE900 File Offset: 0x001FCB00
		// (set) Token: 0x06001B1A RID: 6938 RVA: 0x00008CAA File Offset: 0x00006EAA
		public int FLD_DAY2
		{
			get
			{
				byte[] array = new byte[4];
				Buffer.BlockCopy(this.VatPham_byte, 56, array, 0, 4);
				new DateTime(1970, 1, 1, 8, 0, 0).AddSeconds((double)BitConverter.ToInt32(array, 0));
				return BitConverter.ToInt32(array, 0);
			}
			set
			{
				Buffer.BlockCopy(BitConverter.GetBytes(value), 0, this.VatPham_byte, 56, 4);
			}
		}

		// Token: 0x170007CC RID: 1996
		// (get) Token: 0x06001B1B RID: 6939 RVA: 0x001FE954 File Offset: 0x001FCB54
		// (set) Token: 0x06001B1C RID: 6940 RVA: 0x00008CC3 File Offset: 0x00006EC3
		public int FLD_DAY1
		{
			get
			{
				byte[] array = new byte[4];
				Buffer.BlockCopy(this.VatPham_byte, 52, array, 0, 4);
				return BitConverter.ToInt32(array, 0);
			}
			set
			{
				Buffer.BlockCopy(BitConverter.GetBytes(value), 0, this.VatPham_byte, 52, 4);
			}
		}

		// Token: 0x170007CD RID: 1997
		// (get) Token: 0x06001B1D RID: 6941 RVA: 0x001FE988 File Offset: 0x001FCB88
		// (set) Token: 0x06001B1E RID: 6942 RVA: 0x00008CDC File Offset: 0x00006EDC
		public int FLD_FJ_LowSoul
		{
			get
			{
				byte[] array = new byte[4];
				Buffer.BlockCopy(this.VatPham_byte, 62, array, 0, 4);
				return Buffer.ToInt32(array, 0);
			}
			set
			{
				Buffer.BlockCopy(Buffer.GetBytes(value), 0, this.VatPham_byte, 62, 4);
			}
		}

		// Token: 0x170007CE RID: 1998
		// (get) Token: 0x06001B1F RID: 6943 RVA: 0x001FE9BC File Offset: 0x001FCBBC
		// (set) Token: 0x06001B20 RID: 6944 RVA: 0x00008CF5 File Offset: 0x00006EF5
		public int FLD_FJ_NJ
		{
			get
			{
				byte[] array = new byte[2];
				Buffer.BlockCopy(this.VatPham_byte, 60, array, 0, 2);
				return (int)Buffer.ToInt16(array, 0);
			}
			set
			{
				Buffer.BlockCopy(Buffer.GetBytes(value), 0, this.VatPham_byte, 60, 2);
			}
		}

		// Token: 0x170007CF RID: 1999
		// (get) Token: 0x06001B21 RID: 6945 RVA: 0x001FE9F0 File Offset: 0x001FCBF0
		// (set) Token: 0x06001B22 RID: 6946 RVA: 0x00008D0E File Offset: 0x00006F0E
		public int FLD_FJ_TienHoa
		{
			get
			{
				byte[] array = new byte[4];
				Buffer.BlockCopy(this.VatPham_byte, 68, array, 0, 2);
				return Buffer.ToInt32(array, 0);
			}
			set
			{
				Buffer.BlockCopy(Buffer.GetBytes(value), 0, this.VatPham_byte, 68, 2);
			}
		}

		// Token: 0x170007D0 RID: 2000
		// (get) Token: 0x06001B23 RID: 6947 RVA: 0x001FEA24 File Offset: 0x001FCC24
		// (set) Token: 0x06001B24 RID: 6948 RVA: 0x00008D27 File Offset: 0x00006F27
		public int FLD_FJ_SucManh4ViThan
		{
			get
			{
				byte[] array = new byte[2];
				Buffer.BlockCopy(this.VatPham_byte, 71, array, 0, 1);
				return (int)Buffer.ToInt16(array, 0);
			}
			set
			{
				Buffer.BlockCopy(Buffer.GetBytes(value), 0, this.VatPham_byte, 71, 1);
			}
		}

		// Token: 0x06001B25 RID: 6949 RVA: 0x001FEA58 File Offset: 0x001FCC58
		public byte[] GetByte()
		{
			SendingClass sendingClass = new SendingClass();
			sendingClass.Write(this.GetItemGlobal_ID);
			bool vat_Pham_Khoa_Lai = this.Vat_Pham_Khoa_Lai;
			if (vat_Pham_Khoa_Lai)
			{
				sendingClass.Write(this.GetVatPham_ID + 20000L);
			}
			else
			{
				sendingClass.Write(this.GetVatPham_ID);
			}
			sendingClass.Write4(this.GetVatPhamSoLuong);
			sendingClass.Write4(this.FLD_MAGIC0);
			sendingClass.Write4(this.FLD_MAGIC1);
			sendingClass.Write4(this.FLD_MAGIC2);
			sendingClass.Write4(this.FLD_MAGIC3);
			sendingClass.Write4(this.FLD_MAGIC4);
			sendingClass.Write2(this.FLD_FJ_MAGIC0);
			sendingClass.Write2(this.FLD_FJ_MAGIC1);
			sendingClass.Write2(this.FLD_FJ_TrungCapPhuHon);
			sendingClass.Write2(this.FLD_FJ_MAGIC2);
			sendingClass.Write2(this.FLD_FJ_MAGIC3);
			sendingClass.Write2(this.FLD_FJ_MAGIC4);
			sendingClass.Write2(this.FLD_FJ_MAGIC5);
			sendingClass.Write2(0);
			sendingClass.Write4(this.FLD_DAY1);
			sendingClass.Write4(this.FLD_DAY2);
			sendingClass.Write2(this.FLD_FJ_NJ);
			sendingClass.Write4(this.FLD_FJ_LowSoul + this.Vat_Pham_Trung_Cap_Phu_Hon_ThemVao_ThucTinh);
			sendingClass.Write2(0);
			sendingClass.Write2(this.FLD_FJ_TienHoa);
			sendingClass.Write2(0);
			sendingClass.Write4(this.FLD_FJ_SucManh4ViThan);
			sendingClass.Write4(0);
			sendingClass.Write4(0);
			sendingClass.Write4(0);
			sendingClass.Write4(0);
			return sendingClass.ToArray3();
		}

		// Token: 0x06001B26 RID: 6950 RVA: 0x0000344D File Offset: 0x0000164D
		public X_Vat_Pham_Loai()
		{
		}

		// Token: 0x06001B27 RID: 6951 RVA: 0x00008D40 File Offset: 0x00006F40
		public X_Vat_Pham_Loai(byte[] VatPham_byte_)
		{
			this.VatPham_byte = VatPham_byte_;
		}

		// Token: 0x06001B28 RID: 6952 RVA: 0x00008D52 File Offset: 0x00006F52
		public X_Vat_Pham_Loai(byte[] VatPham_byte_, int Position)
		{
			this.VatPham_byte = VatPham_byte_;
			this.VatPhamViTri = Position;
		}

		// Token: 0x06001B29 RID: 6953 RVA: 0x00002F6D File Offset: 0x0000116D
		public void Dispose()
		{
		}

		// Token: 0x06001B2A RID: 6954 RVA: 0x001FEBEC File Offset: 0x001FCDEC
		public string DatDuocVatPhamstring()
		{
			string text;
			try
			{
				text = Converter.ToString(this.VatPham_byte);
			}
			catch
			{
				text = string.Empty;
			}
			return text;
		}

		// Token: 0x06001B2B RID: 6955 RVA: 0x001FEC2C File Offset: 0x001FCE2C
		public int DatDuocVatPham_TrongLuong1Cai()
		{
			int num;
			try
			{
				ItmeClass itmeClass;
				num = (World.Itme.TryGetValue(Buffer.ToInt32(this.VatPham_ID, 0), out itmeClass) ? itmeClass.FLD_WEIGHT : 0);
			}
			catch
			{
				num = 0;
			}
			return num;
		}

		// Token: 0x06001B2C RID: 6956 RVA: 0x001FEC80 File Offset: 0x001FCE80
		public int method_0()
		{
			int num;
			try
			{
				ItmeClass itmeClass;
				num = (World.Itme.TryGetValue(Buffer.ToInt32(this.VatPham_ID, 0), out itmeClass) ? (itmeClass.FLD_WEIGHT * Buffer.ToInt32(this.VatPhamSoLuong, 0)) : 0);
			}
			catch
			{
				num = 0;
			}
			return num;
		}

		// Token: 0x06001B2D RID: 6957 RVA: 0x001FECE0 File Offset: 0x001FCEE0
		public byte[] DatDuocVatPham_ThuocTinh()
		{
			byte[] array = new byte[56];
			Buffer.BlockCopy(this.VatPham_byte, 16, array, 0, 56);
			return array;
		}

		// Token: 0x06001B2E RID: 6958 RVA: 0x001FED10 File Offset: 0x001FCF10
		public byte[] DatDuocGlobal_ID()
		{
			byte[] array = new byte[8];
			Buffer.BlockCopy(this.VatPham_byte, 0, array, 0, 8);
			return array;
		}

		// Token: 0x06001B2F RID: 6959 RVA: 0x001FED3C File Offset: 0x001FCF3C
		public byte[] DatDuocVatPham_ID()
		{
			byte[] array = new byte[4];
			Buffer.BlockCopy(this.VatPham_byte, 8, array, 0, 4);
			return array;
		}

		// Token: 0x06001B30 RID: 6960 RVA: 0x00008D6C File Offset: 0x00006F6C
		public void ThietLapVatPham_ID(byte[] PID)
		{
			Buffer.BlockCopy(PID, 0, this.VatPham_byte, 8, 4);
		}

		// Token: 0x06001B31 RID: 6961 RVA: 0x001FED68 File Offset: 0x001FCF68
		public byte[] DatDuocVatPhamSoLuong()
		{
			byte[] array = new byte[4];
			Buffer.BlockCopy(this.VatPham_byte, 12, array, 0, 4);
			return array;
		}

		// Token: 0x06001B32 RID: 6962 RVA: 0x00008D7F File Offset: 0x00006F7F
		public void ThietLap_VatPhamSoLuong(byte[] SoLuong)
		{
			Buffer.BlockCopy(SoLuong, 0, this.VatPham_byte, 12, 4);
		}

		// Token: 0x06001B33 RID: 6963 RVA: 0x001FED94 File Offset: 0x001FCF94
		public int DatDuocVatPhamLoaiHinh()
		{
			int num = Buffer.ToInt32(this.DatDuocVatPham_ID(), 0);
			return World.Itme[num].FLD_SIDE;
		}

		// Token: 0x06001B34 RID: 6964 RVA: 0x001FEDC4 File Offset: 0x001FCFC4
		public int DatDuocVatPhamViTriLoaiHinh()
		{
			byte[] array = this.DatDuocVatPham_ID();
			ItmeClass itmeClass;
			bool flag = !World.Itme.TryGetValue(Buffer.ToInt32(array, 0), out itmeClass);
			int num;
			if (flag)
			{
				num = 0;
			}
			else
			{
				num = itmeClass.FLD_RESIDE2;
			}
			return num;
		}

        // Token: 0x06001B35 RID: 6965 RVA: 0x001FEE0C File Offset: 0x001FD00C
        //public string DatDuocVatPhamTen_XungHao()
        //{
        //	ItmeClass itmeClass;
        //	bool flag = !World.Itme.TryGetValue(Buffer.ToInt32(this.VatPham_ID, 0), out itmeClass);
        //	string text;
        //	if (flag)
        //	{
        //		text = string.Empty;
        //	}
        //	else
        //	{
        //		text = itmeClass.ItmeNAME;
        //	}
        //	return text;
        //}
        public string DatDuocVatPhamTen_XungHao()
        {
            ItmeClass itmeClass;
            bool flag = !World.Itme.TryGetValue(Buffer.ToInt32(this.VatPham_ID, 0), out itmeClass);
            string text;
            if (flag)
            {
                text = "Unknown Item";
            }
            else
            {
                text = string.IsNullOrEmpty(itmeClass.ItmeNAME) ? "Unnamed Item" : itmeClass.ItmeNAME;
            }
            return text;
        }

        // Token: 0x06001B36 RID: 6966 RVA: 0x001FEE54 File Offset: 0x001FD054
        public int GetGender()
		{
			ItmeClass itmeClass;
			bool flag = World.Itme.TryGetValue(BitConverter.ToInt32(this.VatPham_ID, 0), out itmeClass);
			int num;
			if (flag)
			{
				bool flag2 = itmeClass.FLD_SEX != 0;
				if (flag2)
				{
					num = itmeClass.FLD_SEX;
				}
				else
				{
					num = 0;
				}
			}
			else
			{
				num = 0;
			}
			return num;
		}

		// Token: 0x06001B37 RID: 6967 RVA: 0x001FEEAC File Offset: 0x001FD0AC
		private void LamMoi_VatPham_ThuocTinh_PhuongPhap()
		{
			this.Vat_Pham_Luc_Cong_Kich = 0;
			this.Vat_Pham_Luc_Cong_KichNew = 0;
			this.Vat_Pham_Luc_Cong_KichMAX = 0;
			this.Vat_Pham_Luc_Cong_KichMaxNew = 0;
			this.VatPham_ThuocTinh_LucCongKich_GiaTang = 0;
			this.VatPham_ThuocTinh_LaChan_GiaTang = 0;
			this.Vat_Pham_Luc_Phong_Ngu = 0;
			this.VatPham_ThuocTinh_LucPhongNgu_GiaTang = 0;
			this.Vat_Pham_Luc_Phong_NguNew = 0;
			this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang = 0;
			this.VatPham_ThuocTinh_TangKhaNangHoiPhuc_LaChan = 0;
			this.VatPham_ThuocTinh_NoiCong_Luc_GiaTang = 0;
			this.VatPham_ThuocTinh_TiLeChinhXac_GiaTang = 0;
			this.VatPham_ThuocTinh_NeTranh_Suat_GiaTang = 0;
			this.VatPham_ThuocTinh_VoCong_LucCongKich = 0;
			this.VatPham_ThuocTinh_VoCong_LucCongKichNew = 0;
			this.VatPham_ThuocTinh_GiamXuong_TiLePhanTram_PhongNgu = 0.0;
			this.VatPham_ThuocTinh_GiamXuong_TiLePhanTram_CongKich = 0.0;
			this.VatPham_ThuocTinh_GiaTang_TiLe_PhanTram_TrungDich = 0.0;
			this.VatPham_ThuocTinh_Gia_Tang_TiLe_PhanTram_NeTranh = 0.0;
			this.VatPham_ThuocTinh_BanDau_HoaPhanNo_XacSuat_TiLe_PhanTram = 0.0;
			this.VatPham_ThuocTinh_PhanNo_GiaTri_GiaTang = 0;
			this.VatPham_ThuocTinh_ThemVao_TrungDoc_TiLe_TiLePhanTram = 0.0;
			this.VatPham_ThuocTinh_GiamXuong_MucThuongTon = 0;
			this.VatPham_ThuocTinh_ToanBo_KhiCong_DangCap_GiaTang = 0;
			this.VatPham_ThuocTinh_ThangCap_XacSuat_ThanhCong = 0;
			this.VatPham_ThuocTinh_ThemVao_MucThuongTon = 0;
			this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang = 0;
			this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew = 0;
			this.VatPham_ThuocTinh_ThuHoach_DuocTienTai_GiaTang = 0;
			this.VatPham_ThuocTinh_TuVong_TonThat_KinhNghiem_GiamBot = 0;
			this.VatPham_ThuocTinh_KinhNghiem_ThuHoach_Duoc_GiaTang = 0;
			this.Vat_Pham_Trung_Cap_Phu_Hon_ThemVao_ThucTinh = 0;
			this.FLD_RESIDE2 = 0;
			this.FLD_LEVEL = 0;
			this.VatPham_ThuocTinh_ThemVao_DAIPHU_TruongCongCongKich = 0;
			this.VatPham_ThuocTinh_ThemVao_DAIPHU_VanKhiHanhTam = 0;
			this.VatPham_ThuocTinh_ThemVao_DAIPHU_TayTuyDichKinh = 0;
			this.VatPham_ThuocTinh_ThemVao_DAIPHU_HapTinhDaiPhap = 0;
			this.VatPham_ThuocTinh_ThemVao_ThangThien_1_HoThanKhiGiap = 0;
			this.VatPham_ThuocTinh_ThemVao_DAIPHU_TheHuyetBoiTang = 0;
			this.VatPham_ThuocTinh_ThemVao_DAIPHU_ThaiCucTamPhap = 0;
			this.VatPham_ThuocTinh_ThemVao_DAIPHU_ChanVu_TuyetKich = 0;
			this.VatPham_ThuocTinh_ThemVao_DAIPHU_DieuThuHoiXuan = 0;
			this.VatPham_ThuocTinh_ThemVao_DAIPHU_CuuThienChanKhi = 0;
			this.VatPham_ThuocTinh_ThemVao_DAIPHU_CuongYHoThe = 0;
			this.VatPham_ThuocTinh_ThemVao_DAIPHU_VoTrungSinhHuu = 0;
			this.VatPham_ThuocTinh_ThemVao_CAMSU_ChienMaBonDang = 0;
			this.VatPham_ThuocTinh_ThemVao_CAMSU_NhacDuongTamTuy = 0;
			this.VatPham_ThuocTinh_ThemVao_CAMSU_DuongMinhXuanHieu = 0;
			this.VatPham_ThuocTinh_ThemVao_CAMSU_DuongQuanTamDiep = 0;
			this.VatPham_ThuocTinh_ThemVao_CAMSU_ThuGiangDaBac = 0;
			this.VatPham_ThuocTinh_ThemVao_CAMSU_ThanhTamPhoThien = 0;
			this.VatPham_ThuocTinh_ThemVao_CAMSU_MaiHoaTamLong = 0;
			this.VatPham_ThuocTinh_ThemVao_CAMSU_LoanPhuongHoaMinh = 0;
			this.VatPham_ThuocTinh_ThemVao_CAMSU_HanCungThuNguyet = 0;
			this.VatPham_ThuocTinh_ThemVao_CAMSU_CaoSonLuuThuy = 0;
			this.VatPham_ThuocTinh_ThemVao_CAMSU_TieuTuongVuDa = 0;
			this.VatPham_ThuocTinh_ThemVao_THUONG_ChuyenThuViCong = 0;
			this.VatPham_ThuocTinh_ThemVao_THUONG_VanKhi_LieuThuong = 0;
			this.VatPham_ThuocTinh_ThemVao_THUONG_CanKhonNaDi = 0;
			this.VatPham_ThuocTinh_ThemVao_THUONG_LinhGiapHoThan = 0;
			this.VatPham_ThuocTinh_ThemVao_THUONG_LienHoanPhiVu = 0;
			this.VatPham_ThuocTinh_ThemVao_THUONG_CuongThanHangThe = 0;
			this.VatPham_ThuocTinh_ThemVao_THUONG_CuongPhong_VanPha = 0;
			this.VatPham_ThuocTinh_ThemVao_THUONG_KimChung_TraoKhi = 0;
			this.VatPham_ThuocTinh_ThemVao_THUONG_HoanhLuyenThaiBao = 0;
			this.VatPham_ThuocTinh_ThemVao_ThangThien_3_NoYChiHoa = 0;
			this.VatPham_ThuocTinh_ThemVao_THUONG_MatNhatCuongVu = 0;
			this.VatPham_ThuocTinh_ThemVao_THUONG_NoYChiHong = 0;
			this.VatPham_ThuocTinh_ThemVao_KIEM_TruongHong_QuanNhat = 0;
			this.VatPham_ThuocTinh_ThemVao_KIEM_DiHoa_TiepMoc = 0;
			this.VatPham_ThuocTinh_ThemVao_KIEM_NoHai_CuongLan = 0;
			this.VatPham_ThuocTinh_ThemVao_KIEM_LienHoanPhiVu = 0;
			this.VatPham_ThuocTinh_ThemVao_KIEM_CuongPhong_VanPha = 0;
			this.VatPham_ThuocTinh_ThemVao_KIEM_HoiLieu_ThanPhap = 0;
			this.VatPham_ThuocTinh_ThemVao_ThangThien_1_HoThan_CuongKhi = 0;
			this.VatPham_ThuocTinh_ThemVao_KIEM_TrungQuan_NhatNo = 0;
			this.VatPham_ThuocTinh_ThemVao_KIEM_PhaThien_NhatKiem = 0;
			this.VatPham_ThuocTinh_ThemVao_KIEM_BachBien_ThanHanh = 0;
			this.VatPham_ThuocTinh_ThemVao_KIEM_VoKien_BatToi = 0;
			this.VatPham_ThuocTinh_ThemVao_KIEM_ThuaThang_TruyKich = 0;
			this.VatPham_ThuocTinh_ThemVao_CUNG_ChinhBanBoiNguyen = 0;
			this.VatPham_ThuocTinh_ThemVao_CUNG_TamThanNgungTu = 0;
			this.VatPham_ThuocTinh_ThemVao_CUNG_VoMinhAmThi = 0;
			this.VatPham_ThuocTinh_ThemVao_CUNG_NhueLoiChiTien = 0;
			this.VatPham_ThuocTinh_ThemVao_CUNG_NgungThanTuKhi = 0;
			this.VatPham_ThuocTinh_ThemVao_CUNG_LuuTinhTamThi = 0;
			this.VatPham_ThuocTinh_ThemVao_CUNG_LiepUngChiNhan = 0;
			this.VatPham_ThuocTinh_ThemVao_CUNG_CuongPhong_VanPha = 0;
			this.VatPham_ThuocTinh_ThemVao_CUNG_HoiLuuChanKhi = 0;
			this.VatPham_ThuocTinh_ThemVao_CUNG_BachBoXuyenDuong = 0;
			this.VatPham_ThuocTinh_ThemVao_CUNG_TriMenhTuyetSat = 0;
			this.VatPham_ThuocTinh_ThemVao_DAO_ChanVu_TuyetKich = 0;
			this.VatPham_ThuocTinh_ThemVao_DAO_OnNhu_ThaiSon = 0;
			this.VatPham_ThuocTinh_ThemVao_DAO_TuLuong_ThienCan = 0;
			this.VatPham_ThuocTinh_ThemVao_DAO_NhiepHonNhatKich = 0;
			this.VatPham_ThuocTinh_ThemVao_DAO_LienHoanPhiVu = 0;
			this.VatPham_ThuocTinh_ThemVao_DAO_LucPhachHoaSon = 0;
			this.VatPham_ThuocTinh_ThemVao_DAO_CuongPhong_VanPha = 0;
			this.VatPham_ThuocTinh_ThemVao_ThangThien_3_HoaLong_ChiHoa = 0;
			this.VatPham_ThuocTinh_ThemVao_DAO_BaKhi_PhaGiap = 0;
			this.VatPham_ThuocTinh_ThemVao_DAO_AmAnh_TuyetSat = 0;
			this.VatPham_ThuocTinh_ThemVao_DAO_LuuQuang_LoanVu = 0;
			this.VatPham_ThuocTinh_ThemVao_DAO_ManhLongSatTran = 0;
			this.VatPham_ThuocTinh_ThemVao_NINJA__DiNoHoanNo = 0;
			this.VatPham_ThuocTinh_ThemVao_NINJA__TriThuTuyetMenh = 0;
			this.VatPham_ThuocTinh_ThemVao_NINJA__TamThanNgungTu = 0;
			this.VatPham_ThuocTinh_ThemVao_NINJA__TienPhatCheNhan = 0;
			this.VatPham_ThuocTinh_ThemVao_NINJA__TamHoaTuDinh = 0;
			this.VatPham_ThuocTinh_ThemVao_NINJA__ThienChuVanThu = 0;
			this.VatPham_ThuocTinh_ThemVao_NINJA__LienTieuDaiDa = 0;
			this.VatPham_ThuocTinh_ThemVao_NINJA__LienHoanPhiVu = 0;
			this.VatPham_ThuocTinh_ThemVao_NINJA__KinhKhaChiNo = 0;
			this.VatPham_ThuocTinh_ThemVao_NINJA__KiemNhanLoanVu = 0;
			this.VatPham_ThuocTinh_ThemVao_NINJA__NhatChieuTanSat = 0;
			this.VatPham_ThuocTinh_ThemVao_HanBaoQuan_AmAnh_TuyetSat = 0;
			this.VatPham_ThuocTinh_ThemVao_HanBaoQuan_BaKhi_PhaGiap = 0;
			this.VatPham_ThuocTinh_ThemVao_HanBaoQuan_BachBien_ThanHanh = 0;
			this.VatPham_ThuocTinh_ThemVao_HanBaoQuan_HoaLongVanDinh = 0;
			this.VatPham_ThuocTinh_ThemVao_HanBaoQuan_CuongPhong_VanPha = 0;
			this.VatPham_ThuocTinh_ThemVao_HanBaoQuan_LucPhachHoaSon = 0;
			this.VatPham_ThuocTinh_ThemVao_HanBaoQuan_LuuQuang_LoanVu = 0;
			this.VatPham_ThuocTinh_ThemVao_HanBaoQuan_NhiepHonNhatKich = 0;
			this.VatPham_ThuocTinh_ThemVao_HanBaoQuan_ThienMaCuongHuyet = 0;
			this.VatPham_ThuocTinh_ThemVao_HanBaoQuan_ChanVu_TuyetKich = 0;
			this.VatPham_ThuocTinh_ThemVao_HanBaoQuan_TruyCotHapNguyen = 0;
			this.VatPham_ThuocTinh_ThemVao_DamHoaLien_BachBien_ThanHanh = 0;
			this.VatPham_ThuocTinh_ThemVao_DamHoaLien_TrungQuan_NhatNo = 0;
			this.VatPham_ThuocTinh_ThemVao_DamHoaLien_HoThan_CuongKhi = 0;
			this.VatPham_ThuocTinh_ThemVao_DamHoaLien_HoiLieu_ThanPhap = 0;
			this.VatPham_ThuocTinh_ThemVao_DamHoaLien_CuongPhong_VanPha = 0;
			this.VatPham_ThuocTinh_ThemVao_DamHoaLien_NoHai_CuongLan = 0;
			this.VatPham_ThuocTinh_ThemVao_DamHoaLien_New_LienHoanPhiVu = 0;
			this.VatPham_ThuocTinh_ThemVao_DamHoaLien_DiHoa_TiepMoc = 0;
			this.VatPham_ThuocTinh_ThemVao_DamHoaLien_TruongHong_QuanNhat = 0;
			this.VatPham_ThuocTinh_ThemVao_DamHoaLien_ChieuThucTanPhap = 0;
			this.VatPham_ThuocTinh_ThemVao_DamHoaLien_TungHoanhVoSong = 0;
			this.VatPham_ThuocTinh_ThemVao_ThangThien_DoatMenhLienHoan = 0;
			this.VatPham_ThuocTinh_ThemVao_ThangThien_DienQuangThachHoa = 0;
			this.VatPham_ThuocTinh_ThemVao_ThangThien_TinhIchCauTinh = 0;
			this.VatPham_ThuocTinh_ThemVao_ThangThien_4_TruongHongQuanThien = 0;
			this.VatPham_ThuocTinh_ThemVao_ThangThien_4_HuyenTiChanMach = 0;
			this.VatPham_ThuocTinh_ThemVao_ThangThien_4_VongMaiThiemHoa = 0;
			this.VatPham_ThuocTinh_ThemVao_ThangThien_4_AiHongBienDa = 0;
			this.VatPham_ThuocTinh_ThemVao_ThangThien_4_DocXaXuatDong = 0;
			this.VatPham_ThuocTinh_ThemVao_ThangThien_4_HongNguyetCuongPhong = 0;
			this.VatPham_ThuocTinh_ThemVao_ThangThien_4_LietNhatViemViem = 0;
			this.VatPham_ThuocTinh_ThemVao_ThangThien_4_ManNguyetCuongPhong = 0;
			this.VatPham_ThuocTinh_ThemVao_ThangThien_3_ThienNgoaiTamThi = 0;
			this.VatPham_ThuocTinh_ThemVao_ThangThien_3_DiNhuKhacCuong = 0;
			this.VatPham_ThuocTinh_ThemVao_ThangThien_3_TuDaThuCa = 0;
			this.VatPham_ThuocTinh_ThemVao_ThangThien_3_HoaPhuongLamTrieu = 0;
			this.VatPham_ThuocTinh_ThemVao_ThangThien_3_MinhKinhChiThuy = 0;
			this.VatPham_ThuocTinh_ThemVao_ThangThien_3_NoiTucHanhTam = 0;
			this.VatPham_ThuocTinh_ThemVao_ThangThien_3_VoTinhDaKich = 0;
			this.VatPham_ThuocTinh_ThemVao_ThangThien_2_ThienMaHoThe = 0;
			this.VatPham_ThuocTinh_ThemVao_ThangThien_2_ThienDiaDongTho = 0;
			this.VatPham_ThuocTinh_ThemVao_ThangThien_2_ThuanThuyThoiChu = 0;
			this.VatPham_ThuocTinh_ThemVao_ThangThien_2_DiThoiViTien = 0;
			this.VatPham_ThuocTinh_ThemVao_ThangThien_2_ThienQuanApDa = 0;
			this.VatPham_ThuocTinh_ThemVao_ThangThien_2_CungDoMatLo = 0;
			this.VatPham_ThuocTinh_ThemVao_ThangThien_2_TamDamAnhNguyet = 0;
			this.VatPham_ThuocTinh_ThemVao_ThangThien_2_VanVatHoiXuan = 0;
			this.VatPham_ThuocTinh_ThemVao_ThangThien_1_DaMaTrienThan = 0;
			this.VatPham_ThuocTinh_ThemVao_ThangThien_1_ChinhBanBoiNguyen = 0;
			this.VatPham_ThuocTinh_ThemVao_ThangThien_1_TruongHong_QuanNhat = 0;
			this.VatPham_ThuocTinh_ThemVao_ThangThien_1_VanKhi_LieuThuong = 0;
			this.VatPham_ThuocTinh_ThemVao_ThangThien_1_VanKhiHanhTam = 0;
			this.VatPham_ThuocTinh_ThemVao_ThangThien_1_LucPhachHoaSon = 0;
			this.VatPham_ThuocTinh_ThemVao_ThangThien_1_CuongPhongThienY = 0;
			this.VatPham_ThuocTinh_ThemVao_ThangThien_1_KimChungCuongKhi = 0;
			this.VatPham_ThuocTinh_ThemVao_ThangThien_1_PhiHoaDiemThuy = 0;
			this.VatPham_ThuocTinh_ThemVao_ThangThien_1_BachBien_ThanHanh = 0;
			this.VatPham_ThuocTinh_ThemVao_ThangThien_1_DonXuatNghichCanh = 0;
			this.VatPham_ThuocTinh_ThemVao_ThangThien_1_HanhPhongLongVu = 0;
			this.VatPham_ThuocTinh_ThemVao_ThangThien_1_TuyetAnhXaHon = 0;
			this.VatPham_ThuocTinh_ThemVao_ThangThien_1_PhaGiapThuHon = 0;
			this.VatPham_ThuocTinh_ThemVao_CuongHoa = 0.0;
			this.Vat_Pham_Chong_Lai_Quai_Luc_Phong_Ngu = 0;
			this.Vat_Pham_Chong_Lai_Quai_Luc_Cong_Kich = 0;
			this.VatPham_ThuocTinh_ThemVao_TuHao_KimChungCanhKhi = 0;
			this.VatPham_ThuocTinh_ThemVao_TuHao_VanKhiLieuThuong = 0;
			this.VatPham_ThuocTinh_ThemVao_TuHao_LienHoanPhiVu = 0;
			this.VatPham_ThuocTinh_ThemVao_TuHao_ChanhBanBoiNguyen = 0;
			this.VatPham_ThuocTinh_ThemVao_TuHao_CuongPhongVanPha = 0;
			this.VatPham_ThuocTinh_ThemVao_TuHao_DiTinhVanThien = 0;
			this.VatPham_ThuocTinh_ThemVao_TuHao_ChanVuTuyetKich = 0;
			this.VatPham_ThuocTinh_ThemVao_TuHao_PhatNhietKhiDan = 0;
			this.VatPham_ThuocTinh_ThemVao_TuHao_DiCongViThu = 0;
			this.VatPham_ThuocTinh_ThemVao_TuHao_NhatDiemKichPha = 0;
			this.VatPham_ThuocTinh_ThemVao_TuHao_ToiCuongHongDiem = 0;
			this.VatPham_ThuocTinh_ThemVao_DieuYen_HapHuyetTienCong = 0;
			this.VatPham_ThuocTinh_ThemVao_ThanNu_VanKhiHanhTam = 0;
			this.VatPham_ThuocTinh_ThemVao_ThanNu_ThaiCucTamPhap = 0;
			this.VatPham_ThuocTinh_ThemVao_ThanNu_ThanLucKichPhat = 0;
			this.VatPham_ThuocTinh_ThemVao_ThanNu_SatTinhNghiaKhi = 0;
			this.VatPham_ThuocTinh_ThemVao_ThanNu_TayTuyDichCan = 0;
			this.VatPham_ThuocTinh_ThemVao_ThanNu_HacHoaManKhai = 0;
			this.VatPham_ThuocTinh_ThemVao_ThanNu_DieuThuHoiXuan = 0;
			this.VatPham_ThuocTinh_ThemVao_ThanNu_TruongCongKichLuc = 0;
			this.VatPham_ThuocTinh_ThemVao_ThanNu_HacHoaTapTrung = 0;
			this.VatPham_ThuocTinh_ThemVao_ThanNu_ChanVuTuyetKich = 0;
			this.VatPham_ThuocTinh_ThemVao_ThanNu_VanDocBatXam = 0;
			this.VatPham_ThuocTinh_ThemVao_QuyenSu_NoHaoNhatThanh = 0;
			this.VatPham_ThuocTinh_ThemVao_QuyenSu_VanKhiLieuThuong = 0;
			this.VatPham_ThuocTinh_ThemVao_QuyenSu_NgungThanTuKhi = 0;
			this.VatPham_ThuocTinh_ThemVao_QuyenSu_CuongPhongVanPha = 0;
			this.VatPham_ThuocTinh_ThemVao_QuyenSu_KimCuongBatHoai = 0;
			this.VatPham_ThuocTinh_ThemVao_QuyenSu_QuyPhongDienBich = 0;
			this.VatPham_ThuocTinh_ThemVao_QuyenSu_VatNgaNhatThe = 0;
			this.VatPham_ThuocTinh_ThemVao_QuyenSu_NoTamXuatKich = 0;
			this.VatPham_ThuocTinh_ThemVao_QuyenSu_LinhGiapHoThan = 0;
			this.VatPham_ThuocTinh_ThemVao_QuyenSu_MaPhuViCham = 0;
			this.VatPham_ThuocTinh_ThemVao_QuyenSu_ThienHaCuongPhong = 0;
			this.VatPham_ThuocTinh_ThemVao_DieuYen_KichHoatCuongLuc = 0;
			this.VatPham_ThuocTinh_ThemVao_DieuYen_HapThuChuongLuc = 0;
			this.VatPham_ThuocTinh_ThemVao_DieuYen_BachBienThanHanh = 0;
			this.VatPham_ThuocTinh_ThemVao_DieuYen_HuyenVuThanCong = 0;
			this.VatPham_ThuocTinh_ThemVao_DieuYen_HuyenVuChiDiem = 0;
			this.VatPham_ThuocTinh_ThemVao_DieuYen_HuyenVuCuongKich = 0;
			this.VatPham_ThuocTinh_ThemVao_DieuYen_HuyenVuNguyHoa = 0;
			this.VatPham_ThuocTinh_ThemVao_DieuYen_HoThanKhoiNguyen = 0;
			this.VatPham_ThuocTinh_ThemVao_DieuYen_TatDoThichHoaThan = 0;
			this.VatPham_ThuocTinh_ThemVao_DieuYen_NoKhiXungThien = 0;
			this.VatPham_ThuocTinh_NhietHuyetThach = "";
			this.VatPham_ThuocTinh_AoChoangBang = "";
			this.VatPham_ThemVao_GiamNeTranh_DoiThu = 0.0;
		}

		// Token: 0x06001B38 RID: 6968 RVA: 0x001FF624 File Offset: 0x001FD824
		public void DatDuocVatPham_ThuocTinhPhuongThuc()
		{
			try
			{
				this.LamMoi_VatPham_ThuocTinh_PhuongPhap();
				bool flag = BitConverter.ToInt32(this.VatPham_ID, 0) != 0;
				if (flag)
				{
					ItmeClass itmeID = ItmeClass.GetItmeID(BitConverter.ToInt32(this.VatPham_ID, 0));
					this.DatDuocVatPhamCoBanCongKichLuc("none");
					byte[] array = new byte[4];
					Buffer.BlockCopy(this.VatPham_byte, 16, array, 0, 4);
					this.DatDuocCuongHoa(BitConverter.ToInt32(array, 0).ToString());
					for (int i = 0; i < 4; i++)
					{
						byte[] array2 = new byte[4];
						Buffer.BlockCopy(this.VatPham_byte, 20 + i * 4, array2, 0, 4);
						this.DatDuocCoBanThuocTinh(BitConverter.ToInt32(array2, 0).ToString(), itmeID.FLD_RESIDE2);
					}
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "DatDuocVatPham_ThuocTinhPhuongThuc error：" + ((ex != null) ? ex.ToString() : null));
			}
		}

		// Token: 0x06001B39 RID: 6969 RVA: 0x001FF72C File Offset: 0x001FD92C
		private void DatDuocCuongHoa(string string_0)
		{
			try
			{
				bool flag = string_0.Length == 9;
				if (flag)
				{
					byte[] array = new byte[4];
					Buffer.BlockCopy(this.VatPham_byte, 20, array, 0, 4);
					string text = BitConverter.ToInt32(array, 0).ToString();
					int num = 0;
					bool flag2 = text != "0";
					if (flag2)
					{
						num = int.Parse(text.Substring(text.Length - 2, 2));
					}
					this.VatPham_ThuocTinh_Manh_Loai_Hinh = int.Parse(string_0.Substring(string_0.Length - 9, 2));
					this.VatPham_ThuocTinh_Manh = int.Parse(string_0.Substring(string_0.Length - 2, 2));
					ItmeClass itmeClass=new ItmeClass();
					bool flag3 = this.VatPham_ThuocTinh_Manh_Loai_Hinh == 19 && this.FLD_RESIDE2 == 30 && World.Itme.TryGetValue(BitConverter.ToInt32(this.VatPham_ID, 0), out itmeClass);
					if (flag3)
					{
						this.Vat_Pham_Luc_Phong_Ngu = (int)this.Get_ThongSo_HeavenPet(itmeClass.FLD_PID, this.VatPham_ThuocTinh_Manh, num, 1);
						this.Vat_Pham_Luc_Phong_NguNew = (int)this.Get_ThongSo_HeavenPet(itmeClass.FLD_PID, this.VatPham_ThuocTinh_Manh, num, 1);
						this.Vat_Pham_Luc_Cong_Kich = (int)this.Get_ThongSo_HeavenPet(itmeClass.FLD_PID, this.VatPham_ThuocTinh_Manh, num, 1);
						this.Vat_Pham_Luc_Cong_KichMAX = (int)this.Get_ThongSo_HeavenPet(itmeClass.FLD_PID, this.VatPham_ThuocTinh_Manh, num, 1);
						this.Vat_Pham_Chong_Lai_Quai_Luc_Phong_Ngu = (int)this.Get_ThongSo_HeavenPet(itmeClass.FLD_PID, this.VatPham_ThuocTinh_Manh, num, 2);
						this.Vat_Pham_Chong_Lai_Quai_Luc_Cong_Kich = (int)this.Get_ThongSo_HeavenPet(itmeClass.FLD_PID, this.VatPham_ThuocTinh_Manh, num, 2);
						this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang = (int)this.Get_ThongSo_HeavenPet(itmeClass.FLD_PID, this.VatPham_ThuocTinh_Manh, num, 3);
					}
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "DatDuocCuongHoa error：" + ((ex != null) ? ex.ToString() : null));
			}
		}

		// Token: 0x06001B3A RID: 6970 RVA: 0x001FF924 File Offset: 0x001FDB24
		public void DatDuocVatPham_ThuocTinhPhuongThuc2(int CuongHoaSoLuong, int TriggerAttributePromotion, string playername = "none")
		{
			try
			{
				this.LamMoi_VatPham_ThuocTinh_PhuongPhap();
				bool flag = Buffer.ToInt32(this.VatPham_ID, 0) != 0;
				if (flag)
				{
					this.DatDuocVatPhamCoBanCongKichLuc(playername);
					this.VatPham_ThuocTinh_ThemVao_CuongHoa = (double)CuongHoaSoLuong;
					byte[] array = new byte[4];
					Buffer.BlockCopy(this.VatPham_byte, 16, array, 0, 4);
					this.DatDuocCuongHoa(Buffer.ToInt32(array, 0).ToString(), TriggerAttributePromotion);
					for (int i = 0; i < 4; i++)
					{
						byte[] array2 = new byte[4];
						Buffer.BlockCopy(this.VatPham_byte, 20 + i * 4, array2, 0, 4);
						this.DatDuocCoBanThuocTinh(Buffer.ToInt32(array2, 0).ToString(), 0);
					}
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "DatDuocVatPham_ThuocTinhPhuongThuc   error：" + ((ex != null) ? ex.ToString() : null));
			}
		}

		// Token: 0x06001B3B RID: 6971 RVA: 0x001FFA14 File Offset: 0x001FDC14
		public void DatDuocVatPhamCoBanCongKichLuc(string playername = "none")
		{
			int num = 0;
			try
			{
				bool flag = Buffer.ToInt32(this.VatPham_ID, 0) != 0;
				if (flag)
				{
					num = 1;
					ItmeClass itmeID = ItmeClass.GetItmeID((int)this.GetVatPham_ID);
					num = 2;
					this.FLD_RESIDE2 = itmeID.FLD_RESIDE2;
					num = 3;
					this.FLD_LEVEL = itmeID.FLD_LEVEL;
					num = 4;
					bool flag2 = this.FLD_RESIDE2 == 4;
					if (flag2)
					{
						num = 5;
						bool flag3 = this.FLD_FJ_TienHoa == 0;
						if (flag3)
						{
							num = 6;
							this.Vat_Pham_Luc_Cong_Kich = itmeID.FLD_AT;
							num = 7;
							this.Vat_Pham_Luc_Cong_KichMAX = itmeID.FLD_AT_Max;
							num = 8;
							this.Vat_Pham_Luc_Cong_KichNew = itmeID.FLD_AT;
							num = 9;
							this.Vat_Pham_Luc_Cong_KichMaxNew = itmeID.FLD_AT_Max;
							num = 10;
						}
						else
						{
							bool flag4 = this.FLD_FJ_TienHoa == 1;
							if (flag4)
							{
								num = 11;
								this.Vat_Pham_Luc_Cong_Kich = (int)((double)itmeID.FLD_AT + (double)itmeID.FLD_AT * 0.05);
								num = 12;
								this.Vat_Pham_Luc_Cong_KichMAX = (int)((double)itmeID.FLD_AT_Max + (double)itmeID.FLD_AT_Max * 0.05);
								num = 13;
								this.Vat_Pham_Luc_Cong_KichNew = (int)((double)itmeID.FLD_AT + (double)itmeID.FLD_AT * 0.05);
								num = 14;
								this.Vat_Pham_Luc_Cong_KichMaxNew = (int)((double)itmeID.FLD_AT_Max + (double)itmeID.FLD_AT_Max * 0.05);
								num = 15;
							}
							else
							{
								bool flag5 = this.FLD_FJ_TienHoa == 2;
								if (flag5)
								{
									num = 16;
									this.Vat_Pham_Luc_Cong_Kich = (int)((double)itmeID.FLD_AT + (double)itmeID.FLD_AT * 0.08);
									num = 17;
									this.Vat_Pham_Luc_Cong_KichMAX = (int)((double)itmeID.FLD_AT_Max + (double)itmeID.FLD_AT_Max * 0.08);
									num = 18;
									this.Vat_Pham_Luc_Cong_KichNew = (int)((double)itmeID.FLD_AT + (double)itmeID.FLD_AT * 0.08);
									num = 19;
									this.Vat_Pham_Luc_Cong_KichMaxNew = (int)((double)itmeID.FLD_AT_Max + (double)itmeID.FLD_AT_Max * 0.08);
									num = 20;
								}
							}
						}
					}
					else
					{
						bool flag6 = this.FLD_RESIDE2 == 13;
						if (flag6)
						{
							num = 21;
							this.Vat_Pham_Luc_Cong_Kich = itmeID.FLD_AT;
							num = 22;
							this.Vat_Pham_Luc_Cong_KichMAX = itmeID.FLD_AT_Max;
							num = 23;
							this.Vat_Pham_Luc_Cong_KichNew = itmeID.FLD_AT;
							num = 24;
							this.Vat_Pham_Luc_Cong_KichMaxNew = itmeID.FLD_AT_Max;
							num = 25;
						}
						else
						{
							num = 26;
							this.VatPham_ThuocTinh_LaChan_GiaTang = itmeID.FLD_LEVEL;
							num = 27;
							bool flag7 = this.FLD_FJ_TienHoa == 0;
							if (flag7)
							{
								num = 28;
								this.Vat_Pham_Luc_Phong_Ngu = itmeID.FLD_DF;
								num = 29;
								this.Vat_Pham_Luc_Phong_NguNew = itmeID.FLD_DF;
								num = 30;
							}
							else
							{
								bool flag8 = this.FLD_FJ_TienHoa == 1;
								if (flag8)
								{
									num = 31;
									this.Vat_Pham_Luc_Phong_Ngu = (int)((double)itmeID.FLD_DF + (double)itmeID.FLD_DF * 0.1);
									num = 32;
									this.Vat_Pham_Luc_Phong_NguNew = (int)((double)itmeID.FLD_DF + (double)itmeID.FLD_DF * 0.1);
									num = 33;
								}
								else
								{
									bool flag9 = this.FLD_FJ_TienHoa == 2;
									if (flag9)
									{
										num = 34;
										this.Vat_Pham_Luc_Phong_Ngu = (int)((double)itmeID.FLD_DF + (double)itmeID.FLD_DF * 0.153);
										num = 35;
										this.Vat_Pham_Luc_Phong_NguNew = (int)((double)itmeID.FLD_DF + (double)itmeID.FLD_DF * 0.153);
										num = 36;
									}
								}
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, string.Concat(new object[]
				{
					"DatDuocVatPhamCoBanCongKichLuc error [",
					num,
					"] [",
					playername,
					"]-[",
					Buffer.ToInt32(this.VatPham_ID, 0),
					"]：",
					(ex != null) ? ex.ToString() : null
				}));
			}
		}

		// Token: 0x06001B3C RID: 6972 RVA: 0x00108AA4 File Offset: 0x00106CA4
		private uint ComputeStringHash(string s)
		{
			uint num = 0U;
			bool flag = s != null;
			if (flag)
			{
				num = 2166136261U;
				for (int i = 0; i < s.Length; i++)
				{
					num = ((uint)s[i] ^ num) * 16777619U;
				}
			}
			return num;
		}

		// Token: 0x06001B3D RID: 6973 RVA: 0x001FFE1C File Offset: 0x001FE01C
		private void DatDuocCoBanThuocTinh(string ysqh, int reside2 = 0)
		{
			try
			{
				int length = ysqh.Length;
				bool flag = length != 8;
				string text;
				if (flag)
				{
					bool flag2 = length != 9;
					if (flag2)
					{
						return;
					}
					text = ysqh.Substring(0, 2);
				}
				else
				{
					text = ysqh.Substring(0, 1);
				}
				int num = ((World.CoHoTro_MoRongChuSo_VatPham_ThuocTinhHayKhong == 0) ? ((!Buffer.IsEquals(text, "8")) ? int.Parse(ysqh.Substring(ysqh.Length - 3, 3)) : int.Parse(ysqh.Substring(ysqh.Length - 2, 2))) : ((!Buffer.IsEquals(text, "8")) ? (int.Parse(ysqh) - int.Parse(text) * 10000000) : int.Parse(ysqh.Substring(ysqh.Length - 2, 2))));
				switch (int.Parse(text))
				{
				case 1:
					this.VatPham_ThuocTinh_LucCongKich_GiaTang += num;
					this.Vat_Pham_Luc_Cong_Kich += num;
					this.Vat_Pham_Luc_Cong_KichMAX += num;
					this.Vat_Pham_Luc_Cong_KichNew += num;
					this.Vat_Pham_Luc_Cong_KichMaxNew += num;
					goto IL_6C6F;
				case 2:
					this.VatPham_ThuocTinh_LucPhongNgu_GiaTang += num;
					this.Vat_Pham_Luc_Phong_Ngu += num;
					this.Vat_Pham_Luc_Phong_NguNew += num;
					goto IL_6C6F;
				case 3:
					this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += num;
					goto IL_6C6F;
				case 4:
					this.VatPham_ThuocTinh_NoiCong_Luc_GiaTang += num;
					goto IL_6C6F;
				case 5:
					this.VatPham_ThuocTinh_TiLeChinhXac_GiaTang += num;
					goto IL_6C6F;
				case 6:
					this.VatPham_ThuocTinh_NeTranh_Suat_GiaTang += num;
					goto IL_6C6F;
				case 7:
					this.VatPham_ThuocTinh_VoCong_LucCongKich += num;
					this.VatPham_ThuocTinh_VoCong_LucCongKichNew += num;
					goto IL_6C6F;
				case 8:
				{
					string text2 = ysqh.Substring(3, 3);
					bool flag3 = text2 != null && text2 != null;
					if (flag3)
					{
						this.VatPham_ThuocTinh_NhietHuyetThach = string.Concat(new object[] { this.VatPham_ThuocTinh_NhietHuyetThach, text2, ",", num, ";" });
						uint num2 = Class3.smethod_0(text2);
						string text3 = text2;
						uint num3 = this.ComputeStringHash(text3);
						bool flag4 = num3 <= 855346642U;
						if (flag4)
						{
							bool flag5 = num3 <= 607618222U;
							if (flag5)
							{
								bool flag6 = num3 <= 473397270U;
								if (flag6)
								{
									bool flag7 = num3 <= 61035703U;
									if (flag7)
									{
										bool flag8 = num3 != 44258084U;
										if (flag8)
										{
											bool flag9 = num3 == 61035703U;
											if (flag9)
											{
												bool flag10 = text3 == "659";
												if (flag10)
												{
													this.VatPham_ThuocTinh_ThemVao_DieuYen_HoThanKhoiNguyen += num;
												}
											}
										}
										else
										{
											bool flag11 = text3 == "658";
											if (flag11)
											{
												this.VatPham_ThuocTinh_ThemVao_DieuYen_HuyenVuNguyHoa += num;
											}
										}
									}
									else
									{
										bool flag12 = num3 != 439842032U;
										if (flag12)
										{
											bool flag13 = num3 != 456619651U;
											if (flag13)
											{
												bool flag14 = num3 == 473397270U;
												if (flag14)
												{
													bool flag15 = text3 == "450";
													if (flag15)
													{
														this.VatPham_ThuocTinh_ThemVao_ThanNu_VanKhiHanhTam += num;
													}
												}
											}
											else
											{
												bool flag16 = text3 == "453";
												if (flag16)
												{
													this.VatPham_ThuocTinh_ThemVao_ThanNu_SatTinhNghiaKhi += num;
												}
											}
										}
										else
										{
											bool flag17 = text3 == "452";
											if (flag17)
											{
												this.VatPham_ThuocTinh_ThemVao_ThanNu_ThanLucKichPhat += num;
											}
										}
									}
								}
								else
								{
									bool flag18 = num3 <= 523730127U;
									if (flag18)
									{
										bool flag19 = num3 != 490174889U;
										if (flag19)
										{
											bool flag20 = num3 != 506952508U;
											if (flag20)
											{
												bool flag21 = num3 == 523730127U;
												if (flag21)
												{
													bool flag22 = text3 == "457";
													if (flag22)
													{
														this.VatPham_ThuocTinh_ThemVao_ThanNu_TruongCongKichLuc += num;
													}
												}
											}
											else
											{
												bool flag23 = text3 == "456";
												if (flag23)
												{
													this.VatPham_ThuocTinh_ThemVao_ThanNu_DieuThuHoiXuan += num;
												}
											}
										}
										else
										{
											bool flag24 = text3 == "451";
											if (flag24)
											{
												this.VatPham_ThuocTinh_ThemVao_ThanNu_ThaiCucTamPhap += num;
											}
										}
									}
									else
									{
										bool flag25 = num3 != 540507746U;
										if (flag25)
										{
											bool flag26 = num3 != 557285365U;
											if (flag26)
											{
												bool flag27 = num3 == 607618222U;
												if (flag27)
												{
													bool flag28 = text3 == "458";
													if (flag28)
													{
														this.VatPham_ThuocTinh_ThemVao_ThanNu_HacHoaTapTrung += num;
													}
												}
											}
											else
											{
												bool flag29 = text3 == "455";
												if (flag29)
												{
													this.VatPham_ThuocTinh_ThemVao_ThanNu_HacHoaManKhai += num;
												}
											}
										}
										else
										{
											bool flag30 = text3 == "454";
											if (flag30)
											{
												this.VatPham_ThuocTinh_ThemVao_ThanNu_TayTuyDichCan += num;
											}
										}
									}
								}
							}
							else
							{
								bool flag31 = num3 <= 788089071U;
								if (flag31)
								{
									bool flag32 = num3 <= 754680928U;
									if (flag32)
									{
										bool flag33 = num3 != 624395841U;
										if (flag33)
										{
											bool flag34 = num3 == 754680928U;
											if (flag34)
											{
												bool flag35 = text3 == "287";
												if (flag35)
												{
													this.VatPham_ThuocTinh_ThemVao_TuHao_ChanVuTuyetKich += num;
												}
											}
										}
										else
										{
											bool flag36 = text3 == "459";
											if (flag36)
											{
												this.VatPham_ThuocTinh_ThemVao_ThanNu_ChanVuTuyetKich += num;
											}
										}
									}
									else
									{
										bool flag37 = num3 != 771311452U;
										if (flag37)
										{
											bool flag38 = num3 != 771458547U;
											if (flag38)
											{
												bool flag39 = num3 == 788089071U;
												if (flag39)
												{
													bool flag40 = text3 == "291";
													if (flag40)
													{
														this.VatPham_ThuocTinh_ThemVao_TuHao_ToiCuongHongDiem += num;
													}
												}
											}
											else
											{
												bool flag41 = text3 == "286";
												if (flag41)
												{
													this.VatPham_ThuocTinh_ThemVao_TuHao_DiTinhVanThien += num;
												}
											}
										}
										else
										{
											bool flag42 = text3 == "290";
											if (flag42)
											{
												this.VatPham_ThuocTinh_ThemVao_TuHao_NhatDiemKichPha += num;
											}
										}
									}
								}
								else
								{
									bool flag43 = num3 <= 805013785U;
									if (flag43)
									{
										bool flag44 = num3 != 788236166U;
										if (flag44)
										{
											bool flag45 = num3 != 799519622U;
											if (flag45)
											{
												bool flag46 = num3 == 805013785U;
												if (flag46)
												{
													bool flag47 = text3 == "284";
													if (flag47)
													{
														this.VatPham_ThuocTinh_ThemVao_TuHao_ChanhBanBoiNguyen += num;
													}
												}
											}
											else
											{
												bool flag48 = text3 == "560";
												if (flag48)
												{
													this.VatPham_ThuocTinh_ThemVao_QuyenSu_ThienHaCuongPhong += num;
												}
											}
										}
										else
										{
											bool flag49 = text3 == "285";
											if (flag49)
											{
												this.VatPham_ThuocTinh_ThemVao_TuHao_CuongPhongVanPha += num;
											}
										}
									}
									else
									{
										bool flag50 = num3 != 821791404U;
										if (flag50)
										{
											bool flag51 = num3 != 838569023U;
											if (flag51)
											{
												bool flag52 = num3 == 855346642U;
												if (flag52)
												{
													bool flag53 = text3 == "281";
													if (flag53)
													{
														this.VatPham_ThuocTinh_ThemVao_TuHao_KimChungCanhKhi += num;
													}
												}
											}
											else
											{
												bool flag54 = text3 == "282";
												if (flag54)
												{
													this.VatPham_ThuocTinh_ThemVao_TuHao_VanKhiLieuThuong += num;
												}
											}
										}
										else
										{
											bool flag55 = text3 == "283";
											if (flag55)
											{
												this.VatPham_ThuocTinh_ThemVao_TuHao_LienHoanPhiVu += num;
											}
										}
									}
								}
							}
						}
						else
						{
							bool flag56 = num3 <= 3299134590U;
							if (flag56)
							{
								bool flag57 = num3 <= 2360010791U;
								if (flag57)
								{
									bool flag58 = num3 <= 989567594U;
									if (flag58)
									{
										bool flag59 = num3 != 909468269U;
										if (flag59)
										{
											bool flag60 = num3 == 989567594U;
											if (flag60)
											{
												bool flag61 = text3 == "289";
												if (flag61)
												{
													this.VatPham_ThuocTinh_ThemVao_TuHao_DiCongViThu += num;
												}
											}
										}
										else
										{
											bool flag62 = text3 == "460";
											if (flag62)
											{
												this.VatPham_ThuocTinh_ThemVao_ThanNu_VanDocBatXam += num;
											}
										}
									}
									else
									{
										bool flag63 = num3 != 1006345213U;
										if (flag63)
										{
											bool flag64 = num3 != 2343233172U;
											if (flag64)
											{
												bool flag65 = num3 == 2360010791U;
												if (flag65)
												{
													bool flag66 = text3 == "660";
													if (flag66)
													{
														this.VatPham_ThuocTinh_ThemVao_DieuYen_TatDoThichHoaThan += num;
													}
												}
											}
											else
											{
												bool flag67 = text3 == "661";
												if (flag67)
												{
													this.VatPham_ThuocTinh_ThemVao_DieuYen_NoKhiXungThien += num;
												}
											}
										}
										else
										{
											bool flag68 = text3 == "288";
											if (flag68)
											{
												this.VatPham_ThuocTinh_ThemVao_TuHao_PhatNhietKhiDan += num;
											}
										}
									}
								}
								else
								{
									bool flag69 = num3 <= 3265579352U;
									if (flag69)
									{
										bool flag70 = num3 != 3232024114U;
										if (flag70)
										{
											bool flag71 = num3 != 3248801733U;
											if (flag71)
											{
												bool flag72 = num3 == 3265579352U;
												if (flag72)
												{
													bool flag73 = text3 == "557";
													if (flag73)
													{
														this.VatPham_ThuocTinh_ThemVao_QuyenSu_NoTamXuatKich += num;
													}
												}
											}
											else
											{
												bool flag74 = text3 == "558";
												if (flag74)
												{
													this.VatPham_ThuocTinh_ThemVao_QuyenSu_LinhGiapHoThan += num;
												}
											}
										}
										else
										{
											bool flag75 = text3 == "559";
											if (flag75)
											{
												this.VatPham_ThuocTinh_ThemVao_QuyenSu_MaPhuViCham += num;
											}
										}
									}
									else
									{
										bool flag76 = num3 != 3276994083U;
										if (flag76)
										{
											bool flag77 = num3 != 3282356971U;
											if (flag77)
											{
												bool flag78 = num3 == 3299134590U;
												if (flag78)
												{
													bool flag79 = text3 == "555";
													if (flag79)
													{
														this.VatPham_ThuocTinh_ThemVao_QuyenSu_QuyPhongDienBich += num;
													}
												}
											}
											else
											{
												bool flag80 = text3 == "556";
												if (flag80)
												{
													this.VatPham_ThuocTinh_ThemVao_QuyenSu_VatNgaNhatThe += num;
												}
											}
										}
										else
										{
											bool flag81 = text3 == "318";
											if (flag81)
											{
												this.VatPham_ThuocTinh_ThemVao_DieuYen_HapHuyetTienCong += num;
											}
										}
									}
								}
							}
							else
							{
								bool flag82 = num3 <= 3383022685U;
								if (flag82)
								{
									bool flag83 = num3 <= 3332689828U;
									if (flag83)
									{
										bool flag84 = num3 != 3315912209U;
										if (flag84)
										{
											bool flag85 = num3 == 3332689828U;
											if (flag85)
											{
												bool flag86 = text3 == "553";
												if (flag86)
												{
													this.VatPham_ThuocTinh_ThemVao_QuyenSu_CuongPhongVanPha += num;
												}
											}
										}
										else
										{
											bool flag87 = text3 == "554";
											if (flag87)
											{
												this.VatPham_ThuocTinh_ThemVao_QuyenSu_KimCuongBatHoai += num;
											}
										}
									}
									else
									{
										bool flag88 = num3 != 3349467447U;
										if (flag88)
										{
											bool flag89 = num3 != 3366245066U;
											if (flag89)
											{
												bool flag90 = num3 == 3383022685U;
												if (flag90)
												{
													bool flag91 = text3 == "550";
													if (flag91)
													{
														this.VatPham_ThuocTinh_ThemVao_QuyenSu_NoHaoNhatThanh += num;
													}
												}
											}
											else
											{
												bool flag92 = text3 == "551";
												if (flag92)
												{
													this.VatPham_ThuocTinh_ThemVao_QuyenSu_VanKhiLieuThuong += num;
												}
											}
										}
										else
										{
											bool flag93 = text3 == "552";
											if (flag93)
											{
												this.VatPham_ThuocTinh_ThemVao_QuyenSu_NgungThanTuKhi += num;
											}
										}
									}
								}
								else
								{
									bool flag94 = num3 <= 4188226809U;
									if (flag94)
									{
										bool flag95 = num3 != 4137893952U;
										if (flag95)
										{
											bool flag96 = num3 != 4171449190U;
											if (flag96)
											{
												bool flag97 = num3 == 4188226809U;
												if (flag97)
												{
													bool flag98 = text3 == "657";
													if (flag98)
													{
														this.VatPham_ThuocTinh_ThemVao_DieuYen_HuyenVuCuongKich += num;
													}
												}
											}
											else
											{
												bool flag99 = text3 == "656";
												if (flag99)
												{
													this.VatPham_ThuocTinh_ThemVao_DieuYen_HuyenVuChiDiem += num;
												}
											}
										}
										else
										{
											bool flag100 = text3 == "654";
											if (flag100)
											{
												this.VatPham_ThuocTinh_ThemVao_DieuYen_HuyenVuThanCong += num;
											}
										}
									}
									else
									{
										bool flag101 = num3 != 4205004428U;
										if (flag101)
										{
											bool flag102 = num3 != 4221782047U;
											if (flag102)
											{
												bool flag103 = num3 == 4255337285U;
												if (flag103)
												{
													bool flag104 = text3 == "653";
													if (flag104)
													{
														this.VatPham_ThuocTinh_ThemVao_DieuYen_BachBienThanHanh += num;
													}
												}
											}
											else
											{
												bool flag105 = text3 == "651";
												if (flag105)
												{
													this.VatPham_ThuocTinh_ThemVao_DieuYen_HapThuChuongLuc += num;
												}
											}
										}
										else
										{
											bool flag106 = text3 == "650";
											if (flag106)
											{
												this.VatPham_ThuocTinh_ThemVao_DieuYen_KichHoatCuongLuc += num;
											}
										}
									}
								}
							}
						}
						bool flag107 = num2 > 1815485202U;
						if (flag107)
						{
							bool flag108 = num2 <= 3411215035U;
							if (flag108)
							{
								bool flag109 = num2 <= 2275136958U;
								if (flag109)
								{
									uint num4 = num2;
									bool flag110 = num4 <= 1949853249U;
									if (flag110)
									{
										bool flag111 = num4 <= 1898534654U;
										if (flag111)
										{
											bool flag112 = num4 <= 1865670964U;
											if (flag112)
											{
												bool flag113 = num4 <= 1832262821U;
												if (flag113)
												{
													bool flag114 = num4 != 1815632297U;
													if (flag114)
													{
														bool flag115 = num4 == 1832262821U;
														if (flag115)
														{
															bool flag116 = text2 == "110";
															if (flag116)
															{
																this.VatPham_ThuocTinh_ThemVao_DAO_LuuQuang_LoanVu += num;
															}
														}
													}
													else
													{
														bool flag117 = text2 == "129";
														if (flag117)
														{
														}
													}
												}
												else
												{
													bool flag118 = num4 != 1864979416U;
													if (flag118)
													{
														bool flag119 = num4 == 1865670964U;
														if (flag119)
														{
															bool flag120 = text2 == "108";
															if (flag120)
															{
															}
														}
													}
													else
													{
														bool flag121 = text2 == "140";
														if (flag121)
														{
															this.VatPham_ThuocTinh_ThemVao_CUNG_TriMenhTuyetSat += num;
														}
													}
												}
											}
											else
											{
												bool flag122 = num4 <= 1882448583U;
												if (flag122)
												{
													bool flag123 = num4 != 1881757035U;
													if (flag123)
													{
														bool flag124 = num4 == 1882448583U;
														if (flag124)
														{
															bool flag125 = !(text2 == "109");
															if (flag125)
															{
															}
														}
													}
													else
													{
														bool flag126 = text2 == "141";
														if (flag126)
														{
														}
													}
												}
												else
												{
													bool flag127 = num4 != 1882889868U;
													if (flag127)
													{
														bool flag128 = num4 == 1898534654U;
														if (flag128)
														{
															bool flag129 = text2 == "142";
															if (flag129)
															{
															}
														}
													}
													else
													{
														bool flag130 = text2 == "139";
														if (flag130)
														{
														}
													}
												}
											}
										}
										else
										{
											bool flag131 = num4 <= 1916298011U;
											if (flag131)
											{
												bool flag132 = num4 <= 1899667487U;
												if (flag132)
												{
													bool flag133 = num4 != 1899520392U;
													if (flag133)
													{
														bool flag134 = num4 == 1899667487U;
														if (flag134)
														{
															bool flag135 = text2 == "138";
															if (flag135)
															{
															}
														}
													}
													else
													{
														bool flag136 = text2 == "122";
														if (flag136)
														{
														}
													}
												}
												else
												{
													bool flag137 = num4 != 1915312273U;
													if (flag137)
													{
														bool flag138 = num4 == 1916298011U;
														if (flag138)
														{
															bool flag139 = text2 == "123";
															if (flag139)
															{
															}
														}
													}
													else
													{
														bool flag140 = text2 == "143";
														if (flag140)
														{
														}
													}
												}
											}
											else
											{
												bool flag141 = num4 <= 1933075630U;
												if (flag141)
												{
													bool flag142 = num4 != 1932089892U;
													if (flag142)
													{
														bool flag143 = num4 == 1933075630U;
														if (flag143)
														{
															bool flag144 = text2 == "120";
															if (flag144)
															{
																this.VatPham_ThuocTinh_ThemVao_KIEM_VoKien_BatToi += num;
															}
														}
													}
													else
													{
														bool flag145 = text2 == "144";
														if (flag145)
														{
														}
													}
												}
												else
												{
													bool flag146 = num4 != 1948867511U;
													if (flag146)
													{
														bool flag147 = num4 != 1949706154U;
														if (flag147)
														{
															bool flag148 = num4 == 1949853249U;
															if (flag148)
															{
																bool flag149 = text2 == "121";
																if (flag149)
																{
																}
															}
														}
														else
														{
															bool flag150 = text2 == "119";
															if (flag150)
															{
															}
														}
													}
													else
													{
														bool flag151 = text2 == "145";
														if (flag151)
														{
														}
													}
												}
											}
										}
									}
									else
									{
										bool flag152 = num4 <= 2000186106U;
										if (flag152)
										{
											bool flag153 = num4 <= 1966630868U;
											if (flag153)
											{
												bool flag154 = num4 <= 1965645130U;
												if (flag154)
												{
													bool flag155 = num4 != 1950000344U;
													if (flag155)
													{
														bool flag156 = num4 == 1965645130U;
														if (flag156)
														{
															bool flag157 = text2 == "146";
															if (flag157)
															{
															}
														}
													}
													else
													{
														bool flag158 = text2 == "135";
														if (flag158)
														{
														}
													}
												}
												else
												{
													bool flag159 = num4 != 1966483773U;
													if (flag159)
													{
														bool flag160 = num4 == 1966630868U;
														if (flag160)
														{
															bool flag161 = text2 == "126";
															if (flag161)
															{
															}
														}
													}
													else
													{
														bool flag162 = !(text2 == "118");
														if (flag162)
														{
														}
													}
												}
											}
											else
											{
												bool flag163 = num4 <= 1982422749U;
												if (flag163)
												{
													bool flag164 = num4 != 1966777963U;
													if (flag164)
													{
														bool flag165 = num4 == 1982422749U;
														if (flag165)
														{
															bool flag166 = !(text2 == "147");
															if (flag166)
															{
															}
														}
													}
													else
													{
														bool flag167 = text2 == "134";
														if (flag167)
														{
														}
													}
												}
												else
												{
													bool flag168 = num4 != 1983555582U;
													if (flag168)
													{
														bool flag169 = num4 == 2000186106U;
														if (flag169)
														{
															bool flag170 = text2 == "124";
															if (flag170)
															{
															}
														}
													}
													else
													{
														bool flag171 = text2 == "137";
														if (flag171)
														{
														}
													}
												}
											}
										}
										else
										{
											bool flag172 = num4 <= 2033888439U;
											if (flag172)
											{
												bool flag173 = num4 <= 2016963725U;
												if (flag173)
												{
													bool flag174 = num4 != 2000333201U;
													if (flag174)
													{
														bool flag175 = num4 == 2016963725U;
														if (flag175)
														{
															bool flag176 = text2 == "125";
															if (flag176)
															{
															}
														}
													}
													else
													{
														bool flag177 = text2 == "136";
														if (flag177)
														{
														}
													}
												}
												else
												{
													bool flag178 = num4 != 2017110820U;
													if (flag178)
													{
														bool flag179 = num4 == 2033888439U;
														if (flag179)
														{
															bool flag180 = text2 == "130";
															if (flag180)
															{
																this.VatPham_ThuocTinh_ThemVao_THUONG_MatNhatCuongVu += num;
															}
														}
													}
													else
													{
														bool flag181 = text2 == "131";
														if (flag181)
														{
														}
													}
												}
											}
											else
											{
												bool flag182 = num4 <= 2067443677U;
												if (flag182)
												{
													bool flag183 = num4 != 2050666058U;
													if (flag183)
													{
														bool flag184 = num4 == 2067443677U;
														if (flag184)
														{
															bool flag185 = text2 == "132";
															if (flag185)
															{
															}
														}
													}
													else
													{
														bool flag186 = !(text2 == "133");
														if (flag186)
														{
														}
													}
												}
												else
												{
													bool flag187 = num4 != 2241581720U;
													if (flag187)
													{
														bool flag188 = num4 != 2258359339U;
														if (flag188)
														{
															bool flag189 = num4 == 2275136958U;
															if (flag189)
															{
																bool flag190 = text2 == "601";
																if (flag190)
																{
																	this.VatPham_ThuocTinh_ThemVao_ThangThien_2_ThienMaHoThe += num;
																}
															}
														}
														else
														{
															bool flag191 = text2 == "602";
															if (flag191)
															{
																this.VatPham_ThuocTinh_ThemVao_ThangThien_3_NoiTucHanhTam += num;
															}
														}
													}
													else
													{
														bool flag192 = text2 == "603";
														if (flag192)
														{
															goto IL_69EB;
														}
													}
												}
											}
										}
									}
									return;
								}
								bool flag193 = num2 > 3118500826U;
								if (flag193)
								{
									uint num5 = num2;
									bool flag194 = num5 <= 3168980778U;
									if (flag194)
									{
										bool flag195 = num5 <= 3135425540U;
										if (flag195)
										{
											bool flag196 = num5 <= 3127275440U;
											if (flag196)
											{
												bool flag197 = num5 != 3118647921U;
												if (flag197)
												{
													bool flag198 = num5 == 3127275440U;
													if (flag198)
													{
														bool flag199 = text2 == "391";
														if (flag199)
														{
															this.VatPham_ThuocTinh_ThemVao_ThangThien_2_TamDamAnhNguyet += num;
														}
													}
												}
												else
												{
													bool flag200 = text2 == "262";
													if (flag200)
													{
													}
												}
											}
											else
											{
												bool flag201 = num5 != 3135278445U;
												if (flag201)
												{
													bool flag202 = num5 == 3135425540U;
													if (flag202)
													{
														bool flag203 = text2 == "265";
														if (flag203)
														{
														}
													}
												}
												else
												{
													bool flag204 = text2 == "279";
													if (flag204)
													{
														this.VatPham_ThuocTinh_ThemVao_DamHoaLien_NoHai_CuongLan += num;
													}
												}
											}
										}
										else
										{
											bool flag205 = num5 <= 3152203159U;
											if (flag205)
											{
												bool flag206 = num5 != 3144053059U;
												if (flag206)
												{
													bool flag207 = num5 == 3152203159U;
													if (flag207)
													{
														bool flag208 = text2 == "264";
														if (flag208)
														{
														}
													}
												}
												else
												{
													bool flag209 = text2 == "390";
													if (flag209)
													{
														this.VatPham_ThuocTinh_ThemVao_ThangThien_1_PhiHoaDiemThuy += num;
													}
												}
											}
											else
											{
												bool flag210 = num5 != 3160830678U;
												if (flag210)
												{
													bool flag211 = num5 == 3168980778U;
													if (flag211)
													{
														bool flag212 = text2 == "267";
														if (flag212)
														{
														}
													}
												}
												else
												{
													bool flag213 = text2 == "393";
													if (flag213)
													{
														goto IL_6A15;
													}
												}
											}
										}
									}
									else
									{
										bool flag214 = num5 <= 3260216464U;
										if (flag214)
										{
											bool flag215 = num5 <= 3185758397U;
											if (flag215)
											{
												bool flag216 = num5 != 3177608297U;
												if (flag216)
												{
													bool flag217 = num5 == 3185758397U;
													if (flag217)
													{
														bool flag218 = !(text2 == "266");
														if (flag218)
														{
														}
													}
												}
												else
												{
													bool flag219 = text2 == "392";
													if (flag219)
													{
														this.VatPham_ThuocTinh_ThemVao_ThangThien_3_TuDaThuCa += num;
													}
												}
											}
											else
											{
												bool flag220 = num5 != 3211163535U;
												if (flag220)
												{
													bool flag221 = num5 == 3260216464U;
													if (flag221)
													{
														bool flag222 = text2 == "319";
														if (flag222)
														{
														}
													}
												}
												else
												{
													bool flag223 = text2 == "394";
													if (flag223)
													{
														this.VatPham_ThuocTinh_ThemVao_ThangThien_4_HuyenTiChanMach += num;
													}
												}
											}
										}
										else
										{
											bool flag224 = num5 <= 3377806892U;
											if (flag224)
											{
												bool flag225 = num5 != 3276994083U;
												if (flag225)
												{
													bool flag226 = num5 == 3377806892U;
													if (flag226)
													{
														bool flag227 = text2 == "368";
														if (flag227)
														{
														}
													}
												}
												else
												{
													bool flag228 = text2 == "318";
													if (flag228)
													{
													}
												}
											}
											else
											{
												bool flag229 = num5 != 3394437416U;
												if (flag229)
												{
													bool flag230 = num5 != 3394584511U;
													if (flag230)
													{
														bool flag231 = num5 == 3411215035U;
														if (flag231)
														{
															bool flag232 = text2 == "310";
															if (flag232)
															{
																this.VatPham_ThuocTinh_ThemVao_ThangThien_1_DonXuatNghichCanh += num;
															}
														}
													}
													else
													{
														bool flag233 = text2 == "369";
														if (flag233)
														{
														}
													}
												}
												else
												{
													bool flag234 = text2 == "311";
													if (flag234)
													{
														this.VatPham_ThuocTinh_ThemVao_ThangThien_2_CungDoMatLo += num;
													}
												}
											}
										}
									}
									return;
								}
								bool flag235 = num2 > 2934094112U;
								if (flag235)
								{
									uint num6 = num2;
									bool flag236 = num6 <= 2984279874U;
									if (flag236)
									{
										bool flag237 = num6 <= 2950871731U;
										if (flag237)
										{
											bool flag238 = num6 != 2950724636U;
											if (flag238)
											{
												bool flag239 = num6 != 2950871731U;
												if (flag239)
												{
													goto IL_6C6F;
												}
												bool flag240 = text2 == "268";
												if (flag240)
												{
													goto IL_6C6F;
												}
												goto IL_6C6F;
											}
											else
											{
												bool flag241 = text2 == "272";
												if (flag241)
												{
													this.VatPham_ThuocTinh_ThemVao_DamHoaLien_New_LienHoanPhiVu += num;
													goto IL_6C6F;
												}
												goto IL_6C6F;
											}
										}
										else
										{
											bool flag242 = num6 != 2967502255U;
											if (flag242)
											{
												bool flag243 = num6 != 2984279874U;
												if (flag243)
												{
													goto IL_6C6F;
												}
												bool flag244 = text2 == "270";
												if (flag244)
												{
													this.VatPham_ThuocTinh_ThemVao_DamHoaLien_TruongHong_QuanNhat += num;
													goto IL_6C6F;
												}
												goto IL_6C6F;
											}
											else
											{
												bool flag245 = text2 == "273";
												if (flag245)
												{
													this.VatPham_ThuocTinh_ThemVao_DamHoaLien_ChieuThucTanPhap += num;
													goto IL_6C6F;
												}
												goto IL_6C6F;
											}
										}
									}
									else
									{
										bool flag246 = num6 <= 3068315064U;
										if (flag246)
										{
											bool flag247 = num6 != 3001057493U;
											if (flag247)
											{
												bool flag248 = num6 != 3068315064U;
												if (flag248)
												{
													goto IL_6C6F;
												}
												bool flag249 = text2 == "261";
												if (flag249)
												{
													goto IL_6C6F;
												}
												goto IL_6C6F;
											}
											else
											{
												bool flag250 = text2 == "271";
												if (flag250)
												{
													this.VatPham_ThuocTinh_ThemVao_DamHoaLien_BachBien_ThanHanh += num;
													goto IL_6C6F;
												}
												goto IL_6C6F;
											}
										}
										else
										{
											bool flag251 = num6 != 3085092683U;
											if (flag251)
											{
												bool flag252 = num6 != 3101870302U;
												if (flag252)
												{
													bool flag253 = num6 != 3118500826U;
													if (flag253)
													{
														goto IL_6C6F;
													}
													bool flag254 = text2 == "278";
													if (flag254)
													{
														this.VatPham_ThuocTinh_ThemVao_DamHoaLien_HoiLieu_ThanPhap += num;
														goto IL_6C6F;
													}
													goto IL_6C6F;
												}
												else
												{
													bool flag255 = text2 == "263";
													if (flag255)
													{
														goto IL_6C6F;
													}
													goto IL_6C6F;
												}
											}
											else
											{
												bool flag256 = text2 == "260";
												if (flag256)
												{
													this.VatPham_ThuocTinh_ThemVao_HanBaoQuan_LuuQuang_LoanVu += num;
													goto IL_6C6F;
												}
												goto IL_6C6F;
											}
										}
									}
								}
								else
								{
									bool flag257 = num2 > 2883614160U;
									if (flag257)
									{
										uint num7 = num2;
										bool flag258 = num7 <= 2917169398U;
										if (flag258)
										{
											bool flag259 = num7 != 2900391779U;
											if (flag259)
											{
												bool flag260 = num7 != 2917169398U;
												if (flag260)
												{
													goto IL_6C6F;
												}
												bool flag261 = text2 == "274";
												if (flag261)
												{
													this.VatPham_ThuocTinh_ThemVao_DamHoaLien_CuongPhong_VanPha += num;
													goto IL_6C6F;
												}
												goto IL_6C6F;
											}
											else
											{
												bool flag262 = text2 == "277";
												if (flag262)
												{
													this.VatPham_ThuocTinh_ThemVao_DamHoaLien_TungHoanhVoSong += num;
													goto IL_6C6F;
												}
												goto IL_6C6F;
											}
										}
										else
										{
											bool flag263 = num7 != 2933947017U;
											if (flag263)
											{
												bool flag264 = num7 != 2934094112U;
												if (flag264)
												{
													goto IL_6C6F;
												}
												bool flag265 = text2 == "269";
												if (flag265)
												{
													goto IL_6C6F;
												}
												goto IL_6C6F;
											}
											else
											{
												bool flag266 = text2 == "275";
												if (flag266)
												{
													this.VatPham_ThuocTinh_ThemVao_DamHoaLien_HoThan_CuongKhi += num;
													goto IL_6C6F;
												}
												goto IL_6C6F;
											}
										}
									}
									else
									{
										bool flag267 = num2 > 2359025053U;
										if (flag267)
										{
											uint num8 = num2;
											bool flag268 = num8 != 2782040787U;
											if (flag268)
											{
												bool flag269 = num8 != 2883614160U;
												if (flag269)
												{
													goto IL_6C6F;
												}
												bool flag270 = text2 == "276";
												if (flag270)
												{
													this.VatPham_ThuocTinh_ThemVao_DamHoaLien_DiHoa_TiepMoc += num;
													goto IL_6C6F;
												}
												goto IL_6C6F;
											}
											else
											{
												bool flag271 = !(text2 == "(int)sbyte.MaxValue");
												if (flag271)
												{
													goto IL_6C6F;
												}
												goto IL_6C6F;
											}
										}
										else
										{
											bool flag272 = num2 == 2291914577U;
											if (flag272)
											{
												bool flag273 = text2 == "600";
												if (flag273)
												{
													this.VatPham_ThuocTinh_ThemVao_ThangThien_1_HanhPhongLongVu += num;
													goto IL_6C6F;
												}
												goto IL_6C6F;
											}
											else
											{
												bool flag274 = num2 != 2359025053U || !(text2 == "604");
												if (flag274)
												{
													goto IL_6C6F;
												}
												goto IL_6A00;
											}
										}
									}
								}
							}
							else
							{
								bool flag275 = num2 > 3596063034U;
								if (flag275)
								{
									uint num9 = num2;
									bool flag276 = num9 <= 3787058010U;
									if (flag276)
									{
										bool flag277 = num9 <= 3736725153U;
										if (flag277)
										{
											bool flag278 = num9 <= 3652984153U;
											if (flag278)
											{
												bool flag279 = num9 <= 3612840653U;
												if (flag279)
												{
													bool flag280 = num9 != 3596901677U;
													if (flag280)
													{
														bool flag281 = num9 != 3612840653U;
														if (flag281)
														{
															goto IL_6C6F;
														}
														bool flag282 = text2 == "370";
														if (flag282)
														{
															this.VatPham_ThuocTinh_ThemVao_ThangThien_1_DaMaTrienThan += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
													else
													{
														bool flag283 = text2 == "381";
														if (flag283)
														{
															this.VatPham_ThuocTinh_ThemVao_ThangThien_1_TruongHong_QuanNhat += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
												else
												{
													bool flag284 = num9 != 3636206534U;
													if (flag284)
													{
														bool flag285 = num9 != 3652984153U;
														if (flag285)
														{
															goto IL_6C6F;
														}
														bool flag286 = text2 == "068";
														if (flag286)
														{
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
													else
													{
														bool flag287 = text2 == "069";
														if (flag287)
														{
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
											}
											else
											{
												bool flag288 = num9 <= 3703169915U;
												if (flag288)
												{
													bool flag289 = num9 != 3686392296U;
													if (flag289)
													{
														bool flag290 = num9 != 3703169915U;
														if (flag290)
														{
															goto IL_6C6F;
														}
														bool flag291 = text2 == "071";
														if (flag291)
														{
															this.VatPham_ThuocTinh_ThemVao_NINJA__TamHoaTuDinh += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
													else
													{
														bool flag292 = text2 == "070";
														if (flag292)
														{
															this.VatPham_ThuocTinh_ThemVao_NINJA__KinhKhaChiNo += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
												else
												{
													bool flag293 = num9 != 3719947534U;
													if (flag293)
													{
														bool flag294 = num9 != 3736725153U;
														if (flag294)
														{
															goto IL_6C6F;
														}
														bool flag295 = text2 == "073";
														if (flag295)
														{
															this.VatPham_ThuocTinh_ThemVao_NINJA__NhatChieuTanSat += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
													else
													{
														bool flag296 = text2 == "072";
														if (flag296)
														{
															this.VatPham_ThuocTinh_ThemVao_NINJA__LienHoanPhiVu += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
											}
										}
										else
										{
											bool flag297 = num9 <= 3753796962U;
											if (flag297)
											{
												bool flag298 = num9 <= 3753502772U;
												if (flag298)
												{
													bool flag299 = num9 != 3736872248U;
													if (flag299)
													{
														bool flag300 = num9 != 3753502772U;
														if (flag300)
														{
															goto IL_6C6F;
														}
														bool flag301 = text2 == "074";
														if (flag301)
														{
															this.VatPham_ThuocTinh_ThemVao_NINJA__TamThanNgungTu += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
													else
													{
														bool flag302 = text2 == "063";
														if (flag302)
														{
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
												else
												{
													bool flag303 = num9 != 3753649867U;
													if (flag303)
													{
														bool flag304 = num9 != 3753796962U;
														if (flag304)
														{
															goto IL_6C6F;
														}
														bool flag305 = text2 == "058";
														if (flag305)
														{
															this.VatPham_ThuocTinh_ThemVao_ThangThien_1_HoThanKhiGiap += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
													else
													{
														bool flag306 = text2 == "062";
														if (flag306)
														{
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
											}
											else
											{
												bool flag307 = num9 <= 3770427486U;
												if (flag307)
												{
													bool flag308 = num9 != 3770280391U;
													if (flag308)
													{
														bool flag309 = num9 != 3770427486U;
														if (flag309)
														{
															goto IL_6C6F;
														}
														bool flag310 = text2 == "061";
														if (flag310)
														{
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
													else
													{
														bool flag311 = text2 == "075";
														if (flag311)
														{
															this.VatPham_ThuocTinh_ThemVao_NINJA__TriThuTuyetMenh += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
												else
												{
													bool flag312 = num9 != 3770574581U;
													if (flag312)
													{
														bool flag313 = num9 != 3778069267U;
														if (flag313)
														{
															bool flag314 = num9 != 3787058010U;
															if (flag314)
															{
																goto IL_6C6F;
															}
															bool flag315 = text2 == "076";
															if (flag315)
															{
																this.VatPham_ThuocTinh_ThemVao_NINJA__TienPhatCheNhan += num;
																goto IL_6C6F;
															}
															goto IL_6C6F;
														}
														else
														{
															bool flag316 = text2 == "170";
															if (flag316)
															{
																this.VatPham_ThuocTinh_ThemVao_ThangThien_3_VoTinhDaKich += num;
																goto IL_6C6F;
															}
															goto IL_6C6F;
														}
													}
													else
													{
														bool flag317 = text2 == "059";
														if (flag317)
														{
															this.VatPham_ThuocTinh_ThemVao_DAIPHU_CuuThienChanKhi += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
											}
										}
									}
									else
									{
										bool flag318 = num9 <= 3837537962U;
										if (flag318)
										{
											bool flag319 = num9 <= 3803982724U;
											if (flag319)
											{
												bool flag320 = num9 <= 3787352200U;
												if (flag320)
												{
													bool flag321 = num9 != 3787205105U;
													if (flag321)
													{
														bool flag322 = num9 != 3787352200U;
														if (flag322)
														{
															goto IL_6C6F;
														}
														bool flag323 = text2 == "056";
														if (flag323)
														{
															this.VatPham_ThuocTinh_ThemVao_DAIPHU_HapTinhDaiPhap += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
													else
													{
														bool flag324 = !(text2 == "060");
														if (flag324)
														{
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
												else
												{
													bool flag325 = num9 != 3803835629U;
													if (flag325)
													{
														bool flag326 = num9 != 3803982724U;
														if (flag326)
														{
															goto IL_6C6F;
														}
														bool flag327 = text2 == "067";
														if (flag327)
														{
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
													else
													{
														bool flag328 = text2 == "077";
														if (flag328)
														{
															this.VatPham_ThuocTinh_ThemVao_NINJA__ThienChuVanThu += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
											}
											else
											{
												bool flag329 = num9 <= 3820760343U;
												if (flag329)
												{
													bool flag330 = num9 != 3804129819U;
													if (flag330)
													{
														bool flag331 = num9 != 3820760343U;
														if (flag331)
														{
															goto IL_6C6F;
														}
														bool flag332 = text2 == "066";
														if (flag332)
														{
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
													else
													{
														bool flag333 = text2 == "057";
														if (flag333)
														{
															this.VatPham_ThuocTinh_ThemVao_DAIPHU_ChanVu_TuyetKich += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
												else
												{
													bool flag334 = num9 != 3820907438U;
													if (flag334)
													{
														bool flag335 = num9 != 3837537962U;
														if (flag335)
														{
															goto IL_6C6F;
														}
														bool flag336 = text2 == "065";
														if (flag336)
														{
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
													else
													{
														bool flag337 = text2 == "054";
														if (flag337)
														{
															this.VatPham_ThuocTinh_ThemVao_DAIPHU_DieuThuHoiXuan += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
											}
										}
										else
										{
											bool flag338 = num9 <= 3855301319U;
											if (flag338)
											{
												bool flag339 = num9 <= 3854315581U;
												if (flag339)
												{
													bool flag340 = num9 != 3837685057U;
													if (flag340)
													{
														bool flag341 = num9 != 3854315581U;
														if (flag341)
														{
															goto IL_6C6F;
														}
														bool flag342 = text2 == "064";
														if (flag342)
														{
															this.VatPham_ThuocTinh_ThemVao_DAO_CuongPhong_VanPha += num;
															this.VatPham_ThuocTinh_ThemVao_KIEM_CuongPhong_VanPha += num;
															this.VatPham_ThuocTinh_ThemVao_THUONG_CuongPhong_VanPha += num;
															this.VatPham_ThuocTinh_ThemVao_CUNG_CuongPhong_VanPha += num;
															this.VatPham_ThuocTinh_ThemVao_HanBaoQuan_CuongPhong_VanPha += num;
															this.VatPham_ThuocTinh_ThemVao_DamHoaLien_CuongPhong_VanPha += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
													else
													{
														bool flag343 = text2 == "055";
														if (flag343)
														{
															this.VatPham_ThuocTinh_ThemVao_DAIPHU_TruongCongCongKich += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
												else
												{
													bool flag344 = num9 != 3854462676U;
													if (flag344)
													{
														bool flag345 = num9 != 3855301319U;
														if (flag345)
														{
															goto IL_6C6F;
														}
														bool flag346 = text2 == "000";
														if (flag346)
														{
															this.VatPham_ThuocTinh_ToanBo_KhiCong_DangCap_GiaTang += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
													else
													{
														bool flag347 = text2 == "052";
														if (flag347)
														{
															this.VatPham_ThuocTinh_ThemVao_DAIPHU_TheHuyetBoiTang += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
											}
											else
											{
												bool flag348 = num9 <= 3888017914U;
												if (flag348)
												{
													bool flag349 = num9 != 3871240295U;
													if (flag349)
													{
														bool flag350 = num9 != 3888017914U;
														if (flag350)
														{
															goto IL_6C6F;
														}
														bool flag351 = text2 == "050";
														if (flag351)
														{
															this.VatPham_ThuocTinh_ThemVao_DAIPHU_VanKhiHanhTam += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
													else
													{
														bool flag352 = text2 == "053";
														if (flag352)
														{
															this.VatPham_ThuocTinh_ThemVao_DAIPHU_TayTuyDichKinh += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
												else
												{
													bool flag353 = num9 != 3904795533U;
													if (flag353)
													{
														bool flag354 = num9 != 4113327457U;
														if (flag354)
														{
															bool flag355 = num9 != 4146044052U;
															if (flag355)
															{
																goto IL_6C6F;
															}
															bool flag356 = text2 == "180";
															if (flag356)
															{
																this.VatPham_ThuocTinh_ThemVao_CAMSU_TieuTuongVuDa += num;
																goto IL_6C6F;
															}
															goto IL_6C6F;
														}
														else
														{
															bool flag357 = text2 == "150";
															if (flag357)
															{
																this.VatPham_ThuocTinh_ThemVao_ThangThien_2_VanVatHoiXuan += num;
																goto IL_6C6F;
															}
															goto IL_6C6F;
														}
													}
													else
													{
														bool flag358 = text2 == "051";
														if (flag358)
														{
															this.VatPham_ThuocTinh_ThemVao_DAIPHU_ThaiCucTamPhap += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
											}
										}
									}
								}
								else
								{
									bool flag359 = num2 > 3511880749U;
									if (flag359)
									{
										bool flag360 = num2 <= 3545730177U;
										if (flag360)
										{
											bool flag361 = num2 <= 3528805463U;
											if (flag361)
											{
												uint num10 = num2;
												bool flag362 = num10 <= 3512174939U;
												if (flag362)
												{
													bool flag363 = num10 != 3512027844U;
													if (flag363)
													{
														bool flag364 = num10 != 3512174939U;
														if (flag364)
														{
															goto IL_6C6F;
														}
														bool flag365 = text2 == "376";
														if (flag365)
														{
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
													else
													{
														bool flag366 = text2 == "360";
														if (flag366)
														{
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
												else
												{
													bool flag367 = num10 != 3513013582U;
													if (flag367)
													{
														bool flag368 = num10 != 3528805463U;
														if (flag368)
														{
															goto IL_6C6F;
														}
														bool flag369 = text2 == "361";
														if (flag369)
														{
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
													else
													{
														bool flag370 = text2 == "384";
														if (flag370)
														{
															this.VatPham_ThuocTinh_ThemVao_ThangThien_1_ChinhBanBoiNguyen += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
											}
											else
											{
												bool flag371 = num2 <= 3529791201U;
												if (flag371)
												{
													uint num11 = num2;
													bool flag372 = num11 != 3528952558U;
													if (flag372)
													{
														bool flag373 = num11 != 3529791201U;
														if (flag373)
														{
															goto IL_6C6F;
														}
														bool flag374 = text2 == "385";
														if (flag374)
														{
															this.VatPham_ThuocTinh_ThemVao_ThangThien_1_VanKhi_LieuThuong += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
													else
													{
														bool flag375 = text2 == "375";
														if (flag375)
														{
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
												else
												{
													bool flag376 = num2 == 3545583082U;
													if (flag376)
													{
														bool flag377 = text2 == "362";
														if (flag377)
														{
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
													else
													{
														bool flag378 = num2 != 3545730177U || !(text2 == "374");
														if (flag378)
														{
															goto IL_6C6F;
														}
														goto IL_6A2A;
													}
												}
											}
										}
										else
										{
											bool flag379 = num2 > 3562507796U;
											if (flag379)
											{
												uint num12 = num2;
												bool flag380 = num12 <= 3568948963U;
												if (flag380)
												{
													bool flag381 = num12 != 3563346439U;
													if (flag381)
													{
														bool flag382 = num12 != 3568948963U;
														if (flag382)
														{
															goto IL_6C6F;
														}
														bool flag383 = text2 == "079";
														if (flag383)
														{
															this.VatPham_ThuocTinh_ThemVao_NINJA__KiemNhanLoanVu += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
													else
													{
														bool flag384 = text2 == "383";
														if (flag384)
														{
															this.VatPham_ThuocTinh_ThemVao_ThangThien_1_VanKhiHanhTam += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
												else
												{
													bool flag385 = num12 != 3579285415U;
													if (flag385)
													{
														bool flag386 = num12 != 3580124058U;
														if (flag386)
														{
															bool flag387 = num12 != 3596063034U;
															if (flag387)
															{
																goto IL_6C6F;
															}
															bool flag388 = text2 == "371";
															if (flag388)
															{
																this.VatPham_ThuocTinh_ThemVao_ThangThien_2_ThuanThuyThoiChu += num;
																goto IL_6C6F;
															}
															goto IL_6C6F;
														}
														else
														{
															bool flag389 = text2 == "380";
															if (flag389)
															{
																this.VatPham_ThuocTinh_ThemVao_ThangThien_1_LucPhachHoaSon += num;
																goto IL_6C6F;
															}
															goto IL_6C6F;
														}
													}
													else
													{
														bool flag390 = text2 == "372";
														if (flag390)
														{
															this.VatPham_ThuocTinh_ThemVao_NINJA__DiNoHoanNo += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
											}
											else
											{
												bool flag391 = num2 <= 3552171344U;
												if (flag391)
												{
													uint num13 = num2;
													bool flag392 = num13 != 3546568820U;
													if (flag392)
													{
														bool flag393 = num13 != 3552171344U;
														if (flag393)
														{
															goto IL_6C6F;
														}
														bool flag394 = text2 == "078";
														if (flag394)
														{
															this.VatPham_ThuocTinh_ThemVao_NINJA__LienTieuDaiDa += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
													else
													{
														bool flag395 = text2 == "382";
														if (flag395)
														{
															this.VatPham_ThuocTinh_ThemVao_ThangThien_1_KimChungCuongKhi += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
												else
												{
													bool flag396 = num2 == 3562360701U;
													if (flag396)
													{
														bool flag397 = !(text2 == "363");
														if (flag397)
														{
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
													else
													{
														bool flag398 = num2 != 3562507796U || !(text2 == "373");
														if (flag398)
														{
															goto IL_6C6F;
														}
														goto IL_6A3F;
													}
												}
											}
										}
									}
									else
									{
										bool flag399 = num2 > 3462680725U;
										if (flag399)
										{
											bool flag400 = num2 > 3479458344U;
											if (flag400)
											{
												uint num14 = num2;
												bool flag401 = num14 <= 3495250225U;
												if (flag401)
												{
													bool flag402 = num14 != 3495103130U;
													if (flag402)
													{
														bool flag403 = num14 != 3495250225U;
														if (flag403)
														{
															goto IL_6C6F;
														}
														bool flag404 = text2 == "367";
														if (flag404)
														{
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
													else
													{
														bool flag405 = text2 == "317";
														if (flag405)
														{
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
												else
												{
													bool flag406 = num14 != 3495397320U;
													if (flag406)
													{
														bool flag407 = num14 != 3496235963U;
														if (flag407)
														{
															bool flag408 = num14 != 3511880749U;
															if (flag408)
															{
																goto IL_6C6F;
															}
															bool flag409 = !(text2 == "316");
															if (flag409)
															{
																goto IL_6C6F;
															}
															goto IL_6C6F;
														}
														else
														{
															bool flag410 = text2 == "387";
															if (flag410)
															{
																this.VatPham_ThuocTinh_ThemVao_ThangThien_1_CuongPhongThienY += num;
																goto IL_6C6F;
															}
															goto IL_6C6F;
														}
													}
													else
													{
														bool flag411 = text2 == "377";
														if (flag411)
														{
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
											}
											else
											{
												bool flag412 = num2 > 3478472606U;
												if (flag412)
												{
													uint num15 = num2;
													bool flag413 = num15 != 3478619701U;
													if (flag413)
													{
														bool flag414 = num15 != 3479458344U;
														if (flag414)
														{
															goto IL_6C6F;
														}
														bool flag415 = text2 == "386";
														if (flag415)
														{
															this.VatPham_ThuocTinh_ThemVao_ThangThien_1_BachBien_ThanHanh += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
													else
													{
														bool flag416 = text2 == "378";
														if (flag416)
														{
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
												else
												{
													uint num16 = num2;
													bool flag417 = num16 != 3478325511U;
													if (flag417)
													{
														bool flag418 = num16 != 3478472606U;
														if (flag418)
														{
															return;
														}
														bool flag419 = text2 == "366";
														if (flag419)
														{
														}
														return;
													}
													else
													{
														bool flag420 = !(text2 == "314");
														if (flag420)
														{
															goto IL_6C6F;
														}
														goto IL_6A54;
													}
												}
											}
										}
										else
										{
											bool flag421 = num2 > 3445903106U;
											if (flag421)
											{
												uint num17 = num2;
												bool flag422 = num17 <= 3461694987U;
												if (flag422)
												{
													bool flag423 = num17 != 3461547892U;
													if (flag423)
													{
														bool flag424 = num17 != 3461694987U;
														if (flag424)
														{
															goto IL_6C6F;
														}
														bool flag425 = text2 == "365";
														if (flag425)
														{
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
													else
													{
														bool flag426 = text2 == "315";
														if (flag426)
														{
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
												else
												{
													bool flag427 = num17 != 3461842082U;
													if (flag427)
													{
														bool flag428 = num17 != 3462680725U;
														if (flag428)
														{
															goto IL_6C6F;
														}
														bool flag429 = text2 == "389";
														if (flag429)
														{
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
													else
													{
														bool flag430 = text2 == "379";
														if (flag430)
														{
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
											}
											else
											{
												bool flag431 = num2 > 3444770273U;
												if (flag431)
												{
													uint num18 = num2;
													bool flag432 = num18 != 3444917368U;
													if (flag432)
													{
														bool flag433 = num18 != 3445903106U;
														if (flag433)
														{
															goto IL_6C6F;
														}
														bool flag434 = text2 == "388";
														if (flag434)
														{
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
													else
													{
														bool flag435 = text2 == "364";
														if (flag435)
														{
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
												else
												{
													uint num19 = num2;
													bool flag436 = num19 != 3427992654U;
													if (flag436)
													{
														bool flag437 = num19 != 3444770273U;
														if (flag437)
														{
															return;
														}
														bool flag438 = text2 == "312";
														if (flag438)
														{
															this.VatPham_ThuocTinh_ThemVao_DAO_ManhLongSatTran += num;
														}
														return;
													}
													else
													{
														bool flag439 = !(text2 == "313");
														if (flag439)
														{
															goto IL_6C6F;
														}
														goto IL_6A15;
													}
												}
											}
										}
									}
								}
							}
						}
						else
						{
							bool flag440 = num2 > 1354156160U;
							if (flag440)
							{
								uint num20 = num2;
								bool flag441 = num20 <= 1489362850U;
								if (flag441)
								{
									bool flag442 = num20 <= 1421119541U;
									if (flag442)
									{
										bool flag443 = num20 <= 1387711398U;
										if (flag443)
										{
											bool flag444 = num20 <= 1370933779U;
											if (flag444)
											{
												bool flag445 = num20 <= 1354994803U;
												if (flag445)
												{
													bool flag446 = num20 != 1354847708U;
													if (flag446)
													{
														bool flag447 = num20 != 1354994803U;
														if (flag447)
														{
															goto IL_6C6F;
														}
														bool flag448 = text2 == "035";
														if (flag448)
														{
															this.VatPham_ThuocTinh_ThemVao_THUONG_HoanhLuyenThaiBao += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
													else
													{
														bool flag449 = text2 == "045";
														if (flag449)
														{
															this.VatPham_ThuocTinh_ThemVao_CUNG_ChinhBanBoiNguyen += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
												else
												{
													bool flag450 = num20 != 1370786684U;
													if (flag450)
													{
														bool flag451 = num20 != 1370933779U;
														if (flag451)
														{
															goto IL_6C6F;
														}
														bool flag452 = text2 == "084";
														if (flag452)
														{
															this.VatPham_ThuocTinh_ThemVao_CAMSU_HanCungThuNguyet += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
													else
													{
														bool flag453 = text2 == "096";
														if (flag453)
														{
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
											}
											else
											{
												bool flag454 = num20 <= 1371772422U;
												if (flag454)
												{
													bool flag455 = num20 != 1371625327U;
													if (flag455)
													{
														bool flag456 = num20 != 1371772422U;
														if (flag456)
														{
															goto IL_6C6F;
														}
														bool flag457 = text2 == "036";
														if (flag457)
														{
															this.VatPham_ThuocTinh_ThemVao_THUONG_CanKhonNaDi += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
													else
													{
														bool flag458 = text2 == "044";
														if (flag458)
														{
															this.VatPham_ThuocTinh_ThemVao_CUNG_CuongPhong_VanPha += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
												else
												{
													bool flag459 = num20 != 1387564303U;
													if (flag459)
													{
														bool flag460 = num20 != 1387711398U;
														if (flag460)
														{
															goto IL_6C6F;
														}
														bool flag461 = text2 == "087";
														if (flag461)
														{
															this.VatPham_ThuocTinh_ThemVao_CAMSU_MaiHoaTamLong += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
													else
													{
														bool flag462 = text2 == "097";
														if (flag462)
														{
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
											}
										}
										else
										{
											bool flag463 = num20 <= 1404341922U;
											if (flag463)
											{
												bool flag464 = num20 <= 1388550041U;
												if (flag464)
												{
													bool flag465 = num20 != 1388402946U;
													if (flag465)
													{
														bool flag466 = num20 != 1388550041U;
														if (flag466)
														{
															goto IL_6C6F;
														}
														bool flag467 = text2 == "037";
														if (flag467)
														{
															this.VatPham_ThuocTinh_ThemVao_THUONG_LinhGiapHoThan += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
													else
													{
														bool flag468 = text2 == "047";
														if (flag468)
														{
															this.VatPham_ThuocTinh_ThemVao_CUNG_LuuTinhTamThi += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
												else
												{
													bool flag469 = num20 != 1388697136U;
													if (flag469)
													{
														bool flag470 = num20 != 1404341922U;
														if (flag470)
														{
															goto IL_6C6F;
														}
														bool flag471 = text2 == "094";
														if (flag471)
														{
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
													else
													{
														bool flag472 = text2 == "027";
														if (flag472)
														{
															this.VatPham_ThuocTinh_ThemVao_KIEM_HoiLieu_ThanPhap += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
											}
											else
											{
												bool flag473 = num20 <= 1405180565U;
												if (flag473)
												{
													bool flag474 = num20 != 1404489017U;
													if (flag474)
													{
														bool flag475 = num20 != 1405180565U;
														if (flag475)
														{
															goto IL_6C6F;
														}
														bool flag476 = text2 == "046";
														if (flag476)
														{
															this.VatPham_ThuocTinh_ThemVao_CUNG_TamThanNgungTu += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
													else
													{
														bool flag477 = text2 == "086";
														if (flag477)
														{
															this.VatPham_ThuocTinh_ThemVao_CAMSU_NhacDuongTamTuy += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
												else
												{
													bool flag478 = num20 != 1405327660U;
													if (flag478)
													{
														bool flag479 = num20 != 1405474755U;
														if (flag479)
														{
															bool flag480 = num20 != 1421119541U;
															if (flag480)
															{
																goto IL_6C6F;
															}
															bool flag481 = text2 == "095";
															if (flag481)
															{
																goto IL_6C6F;
															}
															goto IL_6C6F;
														}
														else
														{
															bool flag482 = text2 == "026";
															if (flag482)
															{
																this.VatPham_ThuocTinh_ThemVao_KIEM_DiHoa_TiepMoc += num;
																goto IL_6C6F;
															}
															goto IL_6C6F;
														}
													}
													else
													{
														bool flag483 = text2 == "030";
														if (flag483)
														{
															this.VatPham_ThuocTinh_ThemVao_THUONG_KimChung_TraoKhi += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
											}
										}
									}
									else
									{
										bool flag484 = num20 <= 1439029993U;
										if (flag484)
										{
											bool flag485 = num20 <= 1422252374U;
											if (flag485)
											{
												bool flag486 = num20 <= 1421958184U;
												if (flag486)
												{
													bool flag487 = num20 != 1421266636U;
													if (flag487)
													{
														bool flag488 = num20 != 1421958184U;
														if (flag488)
														{
															goto IL_6C6F;
														}
														bool flag489 = text2 == "049";
														if (flag489)
														{
															this.VatPham_ThuocTinh_ThemVao_CUNG_VoMinhAmThi += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
													else
													{
														bool flag490 = text2 == "081";
														if (flag490)
														{
															this.VatPham_ThuocTinh_ThemVao_CAMSU_ThuGiangDaBac += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
												else
												{
													bool flag491 = num20 != 1422105279U;
													if (flag491)
													{
														bool flag492 = num20 != 1422252374U;
														if (flag492)
														{
															goto IL_6C6F;
														}
														bool flag493 = text2 == "025";
														if (flag493)
														{
															this.VatPham_ThuocTinh_ThemVao_ThangThien_1_HoThan_CuongKhi += num;
															this.VatPham_ThuocTinh_ThemVao_DamHoaLien_HoThan_CuongKhi += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
													else
													{
														bool flag494 = text2 == "031";
														if (flag494)
														{
															this.VatPham_ThuocTinh_ThemVao_THUONG_VanKhi_LieuThuong += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
											}
											else
											{
												bool flag495 = num20 <= 1438735803U;
												if (flag495)
												{
													bool flag496 = num20 != 1438044255U;
													if (flag496)
													{
														bool flag497 = num20 != 1438735803U;
														if (flag497)
														{
															goto IL_6C6F;
														}
														bool flag498 = text2 == "048";
														if (flag498)
														{
															this.VatPham_ThuocTinh_ThemVao_CUNG_NhueLoiChiTien += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
													else
													{
														bool flag499 = text2 == "080";
														if (flag499)
														{
															this.VatPham_ThuocTinh_ThemVao_CAMSU_ChienMaBonDang += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
												else
												{
													bool flag500 = num20 != 1438882898U;
													if (flag500)
													{
														bool flag501 = num20 != 1439029993U;
														if (flag501)
														{
															goto IL_6C6F;
														}
														bool flag502 = text2 == "024";
														if (flag502)
														{
															this.VatPham_ThuocTinh_ThemVao_KIEM_CuongPhong_VanPha += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
													else
													{
														bool flag503 = text2 == "032";
														if (flag503)
														{
															this.VatPham_ThuocTinh_ThemVao_THUONG_LienHoanPhiVu += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
											}
										}
										else
										{
											bool flag504 = num20 <= 1471452398U;
											if (flag504)
											{
												bool flag505 = num20 <= 1455660517U;
												if (flag505)
												{
													bool flag506 = num20 != 1454821874U;
													if (flag506)
													{
														bool flag507 = num20 != 1455660517U;
														if (flag507)
														{
															goto IL_6C6F;
														}
														bool flag508 = text2 == "033";
														if (flag508)
														{
															this.VatPham_ThuocTinh_ThemVao_ThangThien_3_NoYChiHoa += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
													else
													{
														bool flag509 = text2 == "083";
														if (flag509)
														{
															this.VatPham_ThuocTinh_ThemVao_CAMSU_DuongQuanTamDiep += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
												else
												{
													bool flag510 = num20 != 1455807612U;
													if (flag510)
													{
														bool flag511 = num20 != 1471452398U;
														if (flag511)
														{
															goto IL_6C6F;
														}
														bool flag512 = text2 == "098";
														if (flag512)
														{
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
													else
													{
														bool flag513 = text2 == "023";
														if (flag513)
														{
															this.VatPham_ThuocTinh_ThemVao_KIEM_PhaThien_NhatKiem += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
											}
											else
											{
												bool flag514 = num20 <= 1472585231U;
												if (flag514)
												{
													bool flag515 = num20 != 1471599493U;
													if (flag515)
													{
														bool flag516 = num20 != 1472585231U;
														if (flag516)
														{
															goto IL_6C6F;
														}
														bool flag517 = text2 == "022";
														if (flag517)
														{
															this.VatPham_ThuocTinh_ThemVao_KIEM_LienHoanPhiVu += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
													else
													{
														bool flag518 = text2 == "082";
														if (flag518)
														{
															this.VatPham_ThuocTinh_ThemVao_CAMSU_ThanhTamPhoThien += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
												else
												{
													bool flag519 = num20 != 1472732326U;
													if (flag519)
													{
														bool flag520 = num20 != 1488230017U;
														if (flag520)
														{
															bool flag521 = num20 != 1489362850U;
															if (flag521)
															{
																goto IL_6C6F;
															}
															bool flag522 = text2 == "021";
															if (flag522)
															{
																this.VatPham_ThuocTinh_ThemVao_KIEM_BachBien_ThanHanh += num;
																goto IL_6C6F;
															}
															goto IL_6C6F;
														}
														else
														{
															bool flag523 = text2 == "099";
															if (flag523)
															{
																goto IL_6C6F;
															}
															goto IL_6C6F;
														}
													}
													else
													{
														bool flag524 = text2 == "018";
														if (flag524)
														{
															this.VatPham_ThuocTinh_ThemVao_DAO_AmAnh_TuyetSat += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
											}
										}
									}
								}
								else
								{
									bool flag525 = num20 <= 1681117155U;
									if (flag525)
									{
										bool flag526 = num20 <= 1590175659U;
										if (flag526)
										{
											bool flag527 = num20 <= 1555487588U;
											if (flag527)
											{
												bool flag528 = num20 <= 1506140469U;
												if (flag528)
												{
													bool flag529 = num20 != 1489509945U;
													if (flag529)
													{
														bool flag530 = num20 != 1506140469U;
														if (flag530)
														{
															goto IL_6C6F;
														}
														bool flag531 = text2 == "020";
														if (flag531)
														{
															this.VatPham_ThuocTinh_ThemVao_KIEM_TruongHong_QuanNhat += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
													else
													{
														bool flag532 = text2 == "019";
														if (flag532)
														{
															this.VatPham_ThuocTinh_ThemVao_DAO_OnNhu_ThaiSon += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
												else
												{
													bool flag533 = num20 != 1539548612U;
													if (flag533)
													{
														bool flag534 = num20 != 1555487588U;
														if (flag534)
														{
															goto IL_6C6F;
														}
														bool flag535 = text2 == "089";
														if (flag535)
														{
															this.VatPham_ThuocTinh_ThemVao_CAMSU_DuongMinhXuanHieu += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
													else
													{
														bool flag536 = text2 == "038";
														if (flag536)
														{
															this.VatPham_ThuocTinh_ThemVao_THUONG_CuongThanHangThe += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
											}
											else
											{
												bool flag537 = num20 <= 1572265207U;
												if (flag537)
												{
													bool flag538 = num20 != 1556326231U;
													if (flag538)
													{
														bool flag539 = num20 != 1572265207U;
														if (flag539)
														{
															goto IL_6C6F;
														}
														bool flag540 = text2 == "088";
														if (flag540)
														{
															this.VatPham_ThuocTinh_ThemVao_CAMSU_LoanPhuongHoaMinh += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
													else
													{
														bool flag541 = text2 == "039";
														if (flag541)
														{
															this.VatPham_ThuocTinh_ThemVao_THUONG_ChuyenThuViCong += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
												else
												{
													bool flag542 = num20 != 1573398040U;
													if (flag542)
													{
														bool flag543 = num20 != 1590175659U;
														if (flag543)
														{
															goto IL_6C6F;
														}
														bool flag544 = text2 == "013";
														if (flag544)
														{
															this.VatPham_ThuocTinh_ThemVao_ThangThien_3_HoaLong_ChiHoa += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
													else
													{
														bool flag545 = text2 == "012";
														if (flag545)
														{
															this.VatPham_ThuocTinh_ThemVao_DAO_LienHoanPhiVu += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
											}
										}
										else
										{
											bool flag546 = num20 <= 1640361421U;
											if (flag546)
											{
												bool flag547 = num20 <= 1623583802U;
												if (flag547)
												{
													bool flag548 = num20 != 1606953278U;
													if (flag548)
													{
														bool flag549 = num20 != 1623583802U;
														if (flag549)
														{
															goto IL_6C6F;
														}
														bool flag550 = text2 == "029";
														if (flag550)
														{
															this.VatPham_ThuocTinh_ThemVao_KIEM_TrungQuan_NhatNo += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
													else
													{
														bool flag551 = text2 == "010";
														if (flag551)
														{
															this.VatPham_ThuocTinh_ThemVao_DAO_LucPhachHoaSon += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
												else
												{
													bool flag552 = num20 != 1623730897U;
													if (flag552)
													{
														bool flag553 = num20 != 1640361421U;
														if (flag553)
														{
															goto IL_6C6F;
														}
														bool flag554 = text2 == "028";
														if (flag554)
														{
															this.VatPham_ThuocTinh_ThemVao_KIEM_NoHai_CuongLan += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
													else
													{
														bool flag555 = text2 == "011";
														if (flag555)
														{
															this.VatPham_ThuocTinh_ThemVao_DAO_NhiepHonNhatKich += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
											}
											else
											{
												bool flag556 = num20 <= 1657286135U;
												if (flag556)
												{
													bool flag557 = num20 != 1640508516U;
													if (flag557)
													{
														bool flag558 = num20 != 1657286135U;
														if (flag558)
														{
															goto IL_6C6F;
														}
														bool flag559 = text2 == "017";
														if (flag559)
														{
															this.VatPham_ThuocTinh_ThemVao_DAO_ChanVu_TuyetKich += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
													else
													{
														bool flag560 = text2 == "016";
														if (flag560)
														{
															this.VatPham_ThuocTinh_ThemVao_DAO_BaKhi_PhaGiap += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
												else
												{
													bool flag561 = num20 != 1664339536U;
													if (flag561)
													{
														bool flag562 = num20 != 1674063754U;
														if (flag562)
														{
															bool flag563 = num20 != 1681117155U;
															if (flag563)
															{
																goto IL_6C6F;
															}
															bool flag564 = text2 == "105";
															if (flag564)
															{
																goto IL_6C6F;
															}
															goto IL_6C6F;
														}
														else
														{
															bool flag565 = text2 == "014";
															if (flag565)
															{
																this.VatPham_ThuocTinh_ThemVao_DAO_CuongPhong_VanPha += num;
																goto IL_6C6F;
															}
															goto IL_6C6F;
														}
													}
													else
													{
														bool flag566 = text2 == "104";
														if (flag566)
														{
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
											}
										}
									}
									else
									{
										bool flag567 = num20 <= 1747536083U;
										if (flag567)
										{
											bool flag568 = num20 <= 1714819488U;
											if (flag568)
											{
												bool flag569 = num20 <= 1697894774U;
												if (flag569)
												{
													bool flag570 = num20 != 1690841373U;
													if (flag570)
													{
														bool flag571 = num20 != 1697894774U;
														if (flag571)
														{
															goto IL_6C6F;
														}
														bool flag572 = text2 == "106";
														if (flag572)
														{
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
													else
													{
														bool flag573 = text2 == "015";
														if (flag573)
														{
															this.VatPham_ThuocTinh_ThemVao_DAO_TuLuong_ThienCan += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
												else
												{
													bool flag574 = num20 != 1714672393U;
													if (flag574)
													{
														bool flag575 = num20 != 1714819488U;
														if (flag575)
														{
															goto IL_6C6F;
														}
														bool flag576 = text2 == "117";
														if (flag576)
														{
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
													else
													{
														bool flag577 = text2 == "107";
														if (flag577)
														{
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
											}
											else
											{
												bool flag578 = num20 <= 1731450012U;
												if (flag578)
												{
													bool flag579 = num20 != 1730758464U;
													if (flag579)
													{
														bool flag580 = num20 != 1731450012U;
														if (flag580)
														{
															goto IL_6C6F;
														}
														bool flag581 = text2 == "100";
														if (flag581)
														{
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
													else
													{
														bool flag582 = text2 == "148";
														if (flag582)
														{
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
												else
												{
													bool flag583 = num20 != 1731597107U;
													if (flag583)
													{
														bool flag584 = num20 != 1747536083U;
														if (flag584)
														{
															goto IL_6C6F;
														}
														bool flag585 = text2 == "149";
														if (flag585)
														{
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
													else
													{
														bool flag586 = text2 == "116";
														if (flag586)
														{
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
											}
										}
										else
										{
											bool flag587 = num20 <= 1765152345U;
											if (flag587)
											{
												bool flag588 = num20 <= 1748374726U;
												if (flag588)
												{
													bool flag589 = num20 != 1748227631U;
													if (flag589)
													{
														bool flag590 = num20 != 1748374726U;
														if (flag590)
														{
															goto IL_6C6F;
														}
														bool flag591 = text2 == "115";
														if (flag591)
														{
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
													else
													{
														bool flag592 = text2 == "101";
														if (flag592)
														{
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
												else
												{
													bool flag593 = num20 != 1765005250U;
													if (flag593)
													{
														bool flag594 = num20 != 1765152345U;
														if (flag594)
														{
															goto IL_6C6F;
														}
														bool flag595 = text2 == "114";
														if (flag595)
														{
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
													else
													{
														bool flag596 = text2 == "102";
														if (flag596)
														{
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
											}
											else
											{
												bool flag597 = num20 <= 1781929964U;
												if (flag597)
												{
													bool flag598 = num20 != 1781782869U;
													if (flag598)
													{
														bool flag599 = num20 != 1781929964U;
														if (flag599)
														{
															goto IL_6C6F;
														}
														bool flag600 = text2 == "113";
														if (flag600)
														{
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
													else
													{
														bool flag601 = text2 == "103";
														if (flag601)
														{
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
												else
												{
													bool flag602 = num20 != 1798707583U;
													if (flag602)
													{
														bool flag603 = num20 != 1798854678U;
														if (flag603)
														{
															bool flag604 = num20 != 1815485202U;
															if (flag604)
															{
																goto IL_6C6F;
															}
															bool flag605 = text2 == "111";
															if (flag605)
															{
																goto IL_6C6F;
															}
															goto IL_6C6F;
														}
														else
														{
															bool flag606 = text2 == "128";
															if (flag606)
															{
																goto IL_6C6F;
															}
															goto IL_6C6F;
														}
													}
													else
													{
														bool flag607 = text2 == "112";
														if (flag607)
														{
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
											}
										}
									}
								}
							}
							else
							{
								bool flag608 = num2 <= 1062054185U;
								if (flag608)
								{
									bool flag609 = num2 <= 816297241U;
									if (flag609)
									{
										bool flag610 = num2 > 702229500U;
										if (flag610)
										{
											uint num21 = num2;
											bool flag611 = num21 <= 765964384U;
											if (flag611)
											{
												bool flag612 = num21 <= 735784738U;
												if (flag612)
												{
													bool flag613 = num21 != 719007119U;
													if (flag613)
													{
														bool flag614 = num21 != 735784738U;
														if (flag614)
														{
															goto IL_6C6F;
														}
														bool flag615 = text2 == "256";
														if (flag615)
														{
															this.VatPham_ThuocTinh_ThemVao_HanBaoQuan_BaKhi_PhaGiap += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
													else
													{
														bool flag616 = text2 == "255";
														if (flag616)
														{
															this.VatPham_ThuocTinh_ThemVao_HanBaoQuan_TruyCotHapNguyen += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
												else
												{
													bool flag617 = num21 != 752562357U;
													if (flag617)
													{
														bool flag618 = num21 != 765964384U;
														if (flag618)
														{
															goto IL_6C6F;
														}
														bool flag619 = text2 == "562";
														if (flag619)
														{
															this.VatPham_ThuocTinh_ThemVao_ThangThien_DienQuangThachHoa += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
													else
													{
														bool flag620 = text2 == "257";
														if (flag620)
														{
															this.VatPham_ThuocTinh_ThemVao_HanBaoQuan_ChanVu_TuyetKich += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
											}
											else
											{
												bool flag621 = num21 <= 782742003U;
												if (flag621)
												{
													bool flag622 = num21 != 769339976U;
													if (flag622)
													{
														bool flag623 = num21 != 782742003U;
														if (flag623)
														{
															goto IL_6C6F;
														}
														bool flag624 = text2 == "563";
														if (flag624)
														{
															this.VatPham_ThuocTinh_ThemVao_ThangThien_TinhIchCauTinh += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
													else
													{
														bool flag625 = text2 == "258";
														if (flag625)
														{
															this.VatPham_ThuocTinh_ThemVao_HanBaoQuan_AmAnh_TuyetSat += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
												else
												{
													bool flag626 = num21 != 786117595U;
													if (flag626)
													{
														bool flag627 = num21 != 816297241U;
														if (flag627)
														{
															goto IL_6C6F;
														}
														bool flag628 = text2 == "561";
														if (flag628)
														{
															this.VatPham_ThuocTinh_ThemVao_ThangThien_DoatMenhLienHoan += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
													else
													{
														bool flag629 = text2 == "259";
														if (flag629)
														{
															this.VatPham_ThuocTinh_ThemVao_HanBaoQuan_HoaLongVanDinh += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
											}
										}
										else
										{
											bool flag630 = num2 > 635119024U;
											if (flag630)
											{
												uint num22 = num2;
												bool flag631 = num22 <= 668674262U;
												if (flag631)
												{
													bool flag632 = num22 != 651896643U;
													if (flag632)
													{
														bool flag633 = num22 != 668674262U;
														if (flag633)
														{
															goto IL_6C6F;
														}
														bool flag634 = text2 == "252";
														if (flag634)
														{
															this.VatPham_ThuocTinh_ThemVao_HanBaoQuan_ThienMaCuongHuyet += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
													else
													{
														bool flag635 = text2 == "251";
														if (flag635)
														{
															this.VatPham_ThuocTinh_ThemVao_HanBaoQuan_NhiepHonNhatKich += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
												else
												{
													bool flag636 = num22 != 685451881U;
													if (flag636)
													{
														bool flag637 = num22 != 702229500U;
														if (flag637)
														{
															goto IL_6C6F;
														}
														bool flag638 = text2 == "254";
														if (flag638)
														{
															this.VatPham_ThuocTinh_ThemVao_HanBaoQuan_CuongPhong_VanPha += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
													else
													{
														bool flag639 = text2 == "253";
														if (flag639)
														{
															this.VatPham_ThuocTinh_ThemVao_HanBaoQuan_BachBien_ThanHanh += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
											}
											else
											{
												bool flag640 = num2 > 147274918U;
												if (flag640)
												{
													uint num23 = num2;
													bool flag641 = num23 != 164052537U;
													if (flag641)
													{
														bool flag642 = num23 != 635119024U;
														if (flag642)
														{
															return;
														}
														bool flag643 = text2 == "250";
														if (flag643)
														{
															this.VatPham_ThuocTinh_ThemVao_HanBaoQuan_LucPhachHoaSon += num;
														}
														return;
													}
													else
													{
														bool flag644 = !(text2 == "701");
														if (flag644)
														{
															goto IL_6C6F;
														}
													}
												}
												else
												{
													uint num24 = num2;
													bool flag645 = num24 != 113719680U;
													if (flag645)
													{
														bool flag646 = num24 != 147274918U;
														if (flag646)
														{
															return;
														}
														bool flag647 = text2 == "700";
														if (flag647)
														{
															this.VatPham_ThuocTinh_ThemVao_ThangThien_3_DiNhuKhacCuong += num;
														}
														return;
													}
													else
													{
														bool flag648 = text2 == "702";
														if (flag648)
														{
															goto IL_6A00;
														}
														goto IL_6C6F;
													}
												}
											}
										}
									}
									else
									{
										bool flag649 = num2 > 1012559971U;
										if (flag649)
										{
											uint num25 = num2;
											bool flag650 = num25 <= 1045129471U;
											if (flag650)
											{
												bool flag651 = num25 <= 1028498947U;
												if (flag651)
												{
													bool flag652 = num25 != 1028351852U;
													if (flag652)
													{
														bool flag653 = num25 == 1028498947U;
														if (flag653)
														{
															bool flag654 = text2 == "332";
															if (flag654)
															{
																this.VatPham_ThuocTinh_ThemVao_THUONG_NoYChiHong += num;
															}
														}
													}
													else
													{
														bool flag655 = text2 == "324";
														if (flag655)
														{
															goto IL_6A54;
														}
													}
												}
												else
												{
													bool flag656 = num25 != 1029337590U;
													if (flag656)
													{
														bool flag657 = num25 == 1045129471U;
														if (flag657)
														{
															bool flag658 = text2 == "325";
															if (flag658)
															{
															}
														}
													}
													else
													{
														bool flag659 = text2 == "340";
														if (flag659)
														{
															this.VatPham_ThuocTinh_ThemVao_ThangThien_1_TuyetAnhXaHon += num;
														}
													}
												}
											}
											else
											{
												bool flag660 = num25 <= 1046115209U;
												if (flag660)
												{
													bool flag661 = num25 != 1045276566U;
													if (flag661)
													{
														bool flag662 = num25 == 1046115209U;
														if (flag662)
														{
															bool flag663 = text2 == "341";
															if (flag663)
															{
																this.VatPham_ThuocTinh_ThemVao_ThangThien_2_ThienQuanApDa += num;
															}
														}
													}
													else
													{
														bool flag664 = text2 == "331";
														if (flag664)
														{
															this.VatPham_ThuocTinh_ThemVao_ThangThien_2_DiThoiViTien += num;
														}
													}
												}
												else
												{
													bool flag665 = num25 != 1046262304U;
													if (flag665)
													{
														bool flag666 = num25 != 1061907090U;
														if (flag666)
														{
															bool flag667 = num25 == 1062054185U;
															if (flag667)
															{
																bool flag668 = text2 == "330";
																if (flag668)
																{
																	this.VatPham_ThuocTinh_ThemVao_ThangThien_1_PhaGiapThuHon += num;
																}
															}
														}
														else
														{
															bool flag669 = text2 == "326";
															if (flag669)
															{
															}
														}
													}
													else
													{
														bool flag670 = text2 == "355";
														if (flag670)
														{
														}
													}
												}
											}
											return;
										}
										bool flag671 = num2 <= 994796614U;
										if (flag671)
										{
											uint num26 = num2;
											bool flag672 = num26 <= 961241376U;
											if (flag672)
											{
												bool flag673 = num26 != 872124261U;
												if (flag673)
												{
													bool flag674 = num26 != 961241376U;
													if (flag674)
													{
														goto IL_6C6F;
													}
													bool flag675 = text2 == "320";
													if (flag675)
													{
														this.VatPham_ThuocTinh_ThemVao_KIEM_ThuaThang_TruyKich += num;
														goto IL_6C6F;
													}
													goto IL_6C6F;
												}
												else
												{
													bool flag676 = text2 == "280";
													if (flag676)
													{
														this.VatPham_ThuocTinh_ThemVao_DamHoaLien_TrungQuan_NhatNo += num;
														goto IL_6C6F;
													}
													goto IL_6C6F;
												}
											}
											else
											{
												bool flag677 = num26 != 978018995U;
												if (flag677)
												{
													bool flag678 = num26 != 994796614U;
													if (flag678)
													{
														goto IL_6C6F;
													}
													bool flag679 = text2 == "322";
													if (flag679)
													{
														this.VatPham_ThuocTinh_ThemVao_ThangThien_3_HoaPhuongLamTrieu += num;
														goto IL_6C6F;
													}
													goto IL_6C6F;
												}
												else
												{
													bool flag680 = text2 == "321";
													if (flag680)
													{
														this.VatPham_ThuocTinh_ThemVao_ThangThien_2_ThienDiaDongTho += num;
														goto IL_6C6F;
													}
													goto IL_6C6F;
												}
											}
										}
										else
										{
											bool flag681 = num2 <= 1011574233U;
											if (flag681)
											{
												uint num27 = num2;
												bool flag682 = num27 == 995782352U;
												if (flag682)
												{
													bool flag683 = text2 == "342";
													if (flag683)
													{
														this.VatPham_ThuocTinh_ThemVao_ThangThien_3_ThienNgoaiTamThi += num;
													}
													return;
												}
												bool flag684 = num27 != 1011574233U;
												if (flag684)
												{
													return;
												}
												bool flag685 = !(text2 == "323");
												if (flag685)
												{
													goto IL_6C6F;
												}
												goto IL_6A15;
											}
											else
											{
												bool flag686 = num2 != 1011721328U;
												if (flag686)
												{
													bool flag687 = num2 != 1012559971U || !(text2 == "343");
													if (flag687)
													{
														goto IL_6C6F;
													}
													goto IL_6A3F;
												}
												else
												{
													bool flag688 = text2 == "333";
													if (flag688)
													{
														goto IL_6A15;
													}
													goto IL_6C6F;
												}
											}
										}
									}
								}
								else
								{
									bool flag689 = num2 > 1146928018U;
									if (flag689)
									{
										uint num28 = num2;
										bool flag690 = num28 <= 1287737232U;
										if (flag690)
										{
											bool flag691 = num28 <= 1180336161U;
											if (flag691)
											{
												bool flag692 = num28 <= 1163705637U;
												if (flag692)
												{
													bool flag693 = num28 != 1163558542U;
													if (flag693)
													{
														bool flag694 = num28 != 1163705637U;
														if (flag694)
														{
															goto IL_6C6F;
														}
														bool flag695 = text2 == "352";
														if (flag695)
														{
															this.VatPham_ThuocTinh_ThemVao_ThangThien_3_MinhKinhChiThuy += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
													else
													{
														bool flag696 = text2 == "348";
														if (flag696)
														{
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
												else
												{
													bool flag697 = num28 != 1179497518U;
													if (flag697)
													{
														bool flag698 = num28 != 1180336161U;
														if (flag698)
														{
															goto IL_6C6F;
														}
														bool flag699 = text2 == "349";
														if (flag699)
														{
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
													else
													{
														bool flag700 = text2 == "339";
														if (flag700)
														{
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
											}
											else
											{
												bool flag701 = num28 <= 1247593732U;
												if (flag701)
												{
													bool flag702 = num28 != 1196275137U;
													if (flag702)
													{
														bool flag703 = num28 != 1247593732U;
														if (flag703)
														{
															goto IL_6C6F;
														}
														bool flag704 = text2 == "359";
														if (flag704)
														{
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
													else
													{
														bool flag705 = !(text2 == "338");
														if (flag705)
														{
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
												else
												{
													bool flag706 = num28 != 1264371351U;
													if (flag706)
													{
														bool flag707 = num28 != 1287737232U;
														if (flag707)
														{
															goto IL_6C6F;
														}
														bool flag708 = text2 == "041";
														if (flag708)
														{
															this.VatPham_ThuocTinh_ThemVao_CUNG_LiepUngChiNhan += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
													else
													{
														bool flag709 = text2 == "358";
														if (flag709)
														{
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
											}
										}
										else
										{
											bool flag710 = num28 <= 1321292470U;
											if (flag710)
											{
												bool flag711 = num28 <= 1304514851U;
												if (flag711)
												{
													bool flag712 = num28 != 1303676208U;
													if (flag712)
													{
														bool flag713 = num28 != 1304514851U;
														if (flag713)
														{
															goto IL_6C6F;
														}
														bool flag714 = text2 == "040";
														if (flag714)
														{
															this.VatPham_ThuocTinh_ThemVao_CUNG_BachBoXuyenDuong += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
													else
													{
														bool flag715 = text2 == "092";
														if (flag715)
														{
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
												else
												{
													bool flag716 = num28 != 1320453827U;
													if (flag716)
													{
														bool flag717 = num28 != 1321292470U;
														if (flag717)
														{
															goto IL_6C6F;
														}
														bool flag718 = text2 == "043";
														if (flag718)
														{
															this.VatPham_ThuocTinh_ThemVao_CUNG_HoiLuuChanKhi += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
													else
													{
														bool flag719 = text2 == "093";
														if (flag719)
														{
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
											}
											else
											{
												bool flag720 = num28 <= 1338070089U;
												if (flag720)
												{
													bool flag721 = num28 != 1337231446U;
													if (flag721)
													{
														bool flag722 = num28 != 1338070089U;
														if (flag722)
														{
															goto IL_6C6F;
														}
														bool flag723 = text2 == "042";
														if (flag723)
														{
															this.VatPham_ThuocTinh_ThemVao_CUNG_NgungThanTuKhi += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
													else
													{
														bool flag724 = text2 == "090";
														if (flag724)
														{
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
												else
												{
													bool flag725 = num28 != 1338217184U;
													if (flag725)
													{
														bool flag726 = num28 != 1354009065U;
														if (flag726)
														{
															bool flag727 = num28 != 1354156160U;
															if (flag727)
															{
																goto IL_6C6F;
															}
															bool flag728 = text2 == "085";
															if (flag728)
															{
																this.VatPham_ThuocTinh_ThemVao_CAMSU_CaoSonLuuThuy += num;
																goto IL_6C6F;
															}
															goto IL_6C6F;
														}
														else
														{
															bool flag729 = text2 == "091";
															if (flag729)
															{
																goto IL_6C6F;
															}
															goto IL_6C6F;
														}
													}
													else
													{
														bool flag730 = text2 == "034";
														if (flag730)
														{
															this.VatPham_ThuocTinh_ThemVao_THUONG_CuongPhong_VanPha += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
											}
										}
									}
									else
									{
										bool flag731 = num2 <= 1095609423U;
										if (flag731)
										{
											uint num29 = num2;
											bool flag732 = num29 <= 1078831804U;
											if (flag732)
											{
												bool flag733 = num29 <= 1063039923U;
												if (flag733)
												{
													bool flag734 = num29 != 1062892828U;
													if (flag734)
													{
														bool flag735 = num29 != 1063039923U;
														if (flag735)
														{
															goto IL_6C6F;
														}
														bool flag736 = text2 == "354";
														if (flag736)
														{
															this.VatPham_ThuocTinh_ThemVao_ThangThien_4_VongMaiThiemHoa += num;
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
													else
													{
														bool flag737 = text2 == "346";
														if (flag737)
														{
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
												else
												{
													bool flag738 = num29 != 1078684709U;
													if (flag738)
													{
														bool flag739 = num29 != 1078831804U;
														if (flag739)
														{
															goto IL_6C6F;
														}
														bool flag740 = text2 == "337";
														if (flag740)
														{
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
													else
													{
														bool flag741 = text2 == "327";
														if (flag741)
														{
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
											}
											else
											{
												bool flag742 = num29 <= 1079817542U;
												if (flag742)
												{
													bool flag743 = num29 != 1079670447U;
													if (flag743)
													{
														bool flag744 = num29 != 1079817542U;
														if (flag744)
														{
															goto IL_6C6F;
														}
														bool flag745 = text2 == "357";
														if (flag745)
														{
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
													else
													{
														bool flag746 = text2 == "347";
														if (flag746)
														{
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
												else
												{
													bool flag747 = num29 != 1095462328U;
													if (flag747)
													{
														bool flag748 = num29 != 1095609423U;
														if (flag748)
														{
															goto IL_6C6F;
														}
														bool flag749 = text2 == "336";
														if (flag749)
														{
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
													else
													{
														bool flag750 = text2 == "328";
														if (flag750)
														{
															goto IL_6C6F;
														}
														goto IL_6C6F;
													}
												}
											}
										}
										else
										{
											bool flag751 = num2 <= 1112387042U;
											if (flag751)
											{
												uint num30 = num2;
												bool flag752 = num30 <= 1096595161U;
												if (flag752)
												{
													bool flag753 = num30 != 1096448066U;
													if (flag753)
													{
														bool flag754 = num30 == 1096595161U;
														if (flag754)
														{
															bool flag755 = text2 == "356";
															if (flag755)
															{
															}
														}
													}
													else
													{
														bool flag756 = text2 == "344";
														if (flag756)
														{
															goto IL_6A2A;
														}
													}
												}
												else
												{
													bool flag757 = num30 != 1112239947U;
													if (flag757)
													{
														bool flag758 = num30 == 1112387042U;
														if (flag758)
														{
															bool flag759 = text2 == "335";
															if (flag759)
															{
															}
														}
													}
													else
													{
														bool flag760 = !(text2 == "329");
														if (flag760)
														{
														}
													}
												}
												return;
											}
											bool flag761 = num2 <= 1113372780U;
											if (flag761)
											{
												uint num31 = num2;
												bool flag762 = num31 != 1113225685U;
												if (flag762)
												{
													bool flag763 = num31 != 1113372780U;
													if (flag763)
													{
														goto IL_6C6F;
													}
													bool flag764 = text2 == "351";
													if (flag764)
													{
														this.VatPham_ThuocTinh_ThemVao_DAIPHU_VoTrungSinhHuu += num;
														goto IL_6C6F;
													}
													goto IL_6C6F;
												}
												else
												{
													bool flag765 = text2 == "345";
													if (flag765)
													{
														goto IL_6C6F;
													}
													goto IL_6C6F;
												}
											}
											else
											{
												bool flag766 = num2 != 1129164661U;
												if (flag766)
												{
													uint num32 = num2;
													bool flag767 = num32 == 1130150399U;
													if (flag767)
													{
														bool flag768 = text2 == "350";
														if (flag768)
														{
															this.VatPham_ThuocTinh_ThemVao_DAIPHU_CuongYHoThe += num;
														}
														return;
													}
													bool flag769 = num32 != 1146928018U;
													if (flag769)
													{
														return;
													}
													bool flag770 = text2 == "353";
													if (flag770)
													{
														goto IL_6A3F;
													}
													goto IL_6C6F;
												}
												else
												{
													bool flag771 = text2 == "334";
													if (flag771)
													{
														goto IL_6A54;
													}
													goto IL_6C6F;
												}
											}
										}
									}
								}
							}
						}
						IL_69EB:
						this.VatPham_ThuocTinh_ThemVao_ThangThien_4_TruongHongQuanThien += num;
						goto IL_6C6F;
						IL_6A00:
						this.VatPham_ThuocTinh_ThemVao_ThangThien_4_AiHongBienDa += num;
						goto IL_6C6F;
						IL_6A15:
						this.VatPham_ThuocTinh_ThemVao_ThangThien_4_HongNguyetCuongPhong += num;
						goto IL_6C6F;
						IL_6A2A:
						this.VatPham_ThuocTinh_ThemVao_ThangThien_4_LietNhatViemViem += num;
						goto IL_6C6F;
						IL_6A3F:
						this.VatPham_ThuocTinh_ThemVao_ThangThien_4_ManNguyetCuongPhong += num;
						goto IL_6C6F;
						IL_6A54:
						this.VatPham_ThuocTinh_ThemVao_ThangThien_4_DocXaXuatDong += num;
						goto IL_6C6F;
					}
					goto IL_6C6F;
				}
				case 9:
					this.VatPham_ThuocTinh_ThangCap_XacSuat_ThanhCong += num;
					goto IL_6C6F;
				case 10:
					this.VatPham_ThuocTinh_ThemVao_MucThuongTon += num;
					goto IL_6C6F;
				case 11:
					this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += num;
					try
					{
						int num33 = num;
						bool flag772 = num33 <= 85;
						if (flag772)
						{
							switch (num33)
							{
							case 68:
								num += World.wf68;
								break;
							case 69:
							case 71:
							case 73:
							case 75:
							case 77:
							case 79:
								break;
							case 70:
								num += World.wf70;
								break;
							case 72:
								num += World.wf72;
								break;
							case 74:
								num += World.wf74;
								break;
							case 76:
								num += World.wf76;
								break;
							case 78:
								num += World.wf78;
								break;
							case 80:
								num += World.wf80;
								break;
							default:
							{
								bool flag773 = num33 == 85;
								if (flag773)
								{
									num += World.wf85;
								}
								break;
							}
							}
						}
						else
						{
							bool flag774 = num33 != 90;
							if (flag774)
							{
								bool flag775 = num33 != 95;
								if (flag775)
								{
									bool flag776 = num33 == 100;
									if (flag776)
									{
										num += World.wf100;
									}
								}
								else
								{
									num += World.wf95;
								}
							}
							else
							{
								num += World.wf90;
							}
						}
						this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += num;
						goto IL_6C6F;
					}
					catch
					{
						goto IL_6C6F;
					}
					break;
				case 12:
					break;
				case 13:
					this.VatPham_ThuocTinh_TuVong_TonThat_KinhNghiem_GiamBot += num;
					goto IL_6C6F;
				case 14:
					goto IL_6C6F;
				case 15:
					this.VatPham_ThuocTinh_KinhNghiem_ThuHoach_Duoc_GiaTang += num;
					goto IL_6C6F;
				default:
					goto IL_6C6F;
				}
				bool flag777 = World.HuyTacDungNHTGold == 0;
				if (flag777)
				{
					this.VatPham_ThuocTinh_ThuHoach_DuocTienTai_GiaTang += num;
				}
				IL_6C6F:;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "DatDuocCoBanThuocTinh   error：" + ((ex != null) ? ex.ToString() : null));
			}
		}

		// Token: 0x06001B3E RID: 6974 RVA: 0x00206B04 File Offset: 0x00204D04
		private int method_1(int level, int CuongHoaGiaiDoan)
		{
			bool flag = level <= 100;
			if (flag)
			{
				bool flag2 = level != 60;
				if (flag2)
				{
					bool flag3 = level != 80;
					if (flag3)
					{
						bool flag4 = level == 100;
						if (flag4)
						{
							switch (CuongHoaGiaiDoan)
							{
							case 1:
								return 18;
							case 2:
								return 24;
							case 3:
								return 31;
							case 4:
								return 38;
							case 5:
								return 45;
							case 6:
								return 53;
							case 7:
								return 61;
							case 8:
								return 76;
							case 9:
								return 80;
							case 10:
								return 95;
							}
						}
					}
					else
					{
						switch (CuongHoaGiaiDoan)
						{
						case 1:
							return 16;
						case 2:
							return 21;
						case 3:
							return 27;
						case 4:
							return 33;
						case 5:
							return 40;
						case 6:
							return 47;
						case 7:
							return 55;
						case 8:
							return 67;
						case 9:
							return 71;
						case 10:
							return 84;
						}
					}
				}
				else
				{
					switch (CuongHoaGiaiDoan)
					{
					case 1:
						return 14;
					case 2:
						return 19;
					case 3:
						return 25;
					case 4:
						return 30;
					case 5:
						return 36;
					case 6:
						return 43;
					case 7:
						return 49;
					case 8:
						return 61;
					case 9:
						return 64;
					case 10:
						return 76;
					}
				}
			}
			else
			{
				bool flag5 = level <= 120;
				if (flag5)
				{
					bool flag6 = level != 115;
					if (flag6)
					{
						bool flag7 = level == 120;
						if (flag7)
						{
							switch (CuongHoaGiaiDoan)
							{
							case 1:
								return 20;
							case 2:
								return 27;
							case 3:
								return 35;
							case 4:
								return 43;
							case 5:
								return 52;
							case 6:
								return 61;
							case 7:
								return 70;
							case 8:
								return 87;
							case 9:
								return 91;
							case 10:
								return 108;
							}
						}
					}
					else
					{
						switch (CuongHoaGiaiDoan)
						{
						case 1:
							return 19;
						case 2:
							return 26;
						case 3:
							return 33;
						case 4:
							return 40;
						case 5:
							return 48;
						case 6:
							return 57;
						case 7:
							return 66;
						case 8:
							return 81;
						case 9:
							return 85;
						case 10:
							return 101;
						}
					}
				}
				else
				{
					bool flag8 = level != 130;
					if (flag8)
					{
						bool flag9 = level == 140;
						if (flag9)
						{
							switch (CuongHoaGiaiDoan)
							{
							case 1:
								return 29;
							case 2:
								return 39;
							case 3:
								return 50;
							case 4:
								return 61;
							case 5:
								return 73;
							case 6:
								return 86;
							case 7:
								return 99;
							case 8:
								return 122;
							case 9:
								return 128;
							case 10:
								return 152;
							}
						}
					}
					else
					{
						switch (CuongHoaGiaiDoan)
						{
						case 1:
							return 24;
						case 2:
							return 32;
						case 3:
							return 41;
						case 4:
							return 50;
						case 5:
							return 60;
						case 6:
							return 71;
						case 7:
							return 82;
						case 8:
							return 101;
						case 9:
							return 106;
						case 10:
							return 126;
						}
					}
				}
			}
			return 0;
		}

		// Token: 0x06001B3F RID: 6975 RVA: 0x00206FD0 File Offset: 0x002051D0
		private int DatDuocVatPhamShield(ItmeClass Itme, int CuongHoaGiaiDoan)
		{
			int fld_RESIDE = this.FLD_RESIDE2;
			bool flag = fld_RESIDE == 1;
			if (flag)
			{
				int num = 0;
				int num2 = this.VatPham_ThuocTinh_Manh + (int)this.VatPham_ThuocTinh_ThemVao_CuongHoa;
				bool flag2 = Itme.FLD_LEVEL < 60;
				if (flag2)
				{
					num = 2;
				}
				else
				{
					bool flag3 = Itme.FLD_LEVEL == 60;
					if (flag3)
					{
						num = 7;
					}
					else
					{
						bool flag4 = Itme.FLD_LEVEL == 80;
						if (flag4)
						{
							num = 15;
						}
						else
						{
							bool flag5 = Itme.FLD_LEVEL == 100;
							if (flag5)
							{
								num = 35;
							}
							else
							{
								bool flag6 = Itme.FLD_LEVEL == 110;
								if (flag6)
								{
									num = 40;
								}
								else
								{
									bool flag7 = Itme.FLD_LEVEL == 120;
									if (flag7)
									{
										num = 50;
									}
									else
									{
										bool flag8 = Itme.FLD_LEVEL == 130;
										if (flag8)
										{
											num = 55;
										}
										else
										{
											bool flag9 = Itme.FLD_LEVEL == 140;
											if (flag9)
											{
												num = 60;
											}
											else
											{
												bool flag10 = Itme.FLD_LEVEL >= 150;
												if (flag10)
												{
													num = 60;
												}
											}
										}
									}
								}
							}
						}
					}
				}
				bool flag11 = Itme.FLD_LEVEL > 0;
				if (flag11)
				{
					int fld_LEVEL = Itme.FLD_LEVEL;
				}
				bool flag12 = num2 > 0;
				if (flag12)
				{
					this.VatPham_ThuocTinh_LaChan_GiaTang += num * num2;
				}
				switch (num2)
				{
				case 6:
				{
					bool flag13 = Itme.FLD_LEVEL < 80;
					if (flag13)
					{
						int vatPham_ThuocTinh_LaChan_GiaTang = this.VatPham_ThuocTinh_LaChan_GiaTang;
						this.VatPham_ThuocTinh_LaChan_GiaTang = vatPham_ThuocTinh_LaChan_GiaTang + 1;
						bool flag14 = Itme.FLD_LEVEL > 30;
						if (flag14)
						{
							this.VatPham_ThuocTinh_LaChan_GiaTang += 2;
						}
					}
					else
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 2;
						bool flag15 = Itme.FLD_LEVEL > 80;
						if (flag15)
						{
							this.VatPham_ThuocTinh_LaChan_GiaTang += 3;
						}
						bool flag16 = Itme.FLD_LEVEL > 120;
						if (flag16)
						{
							this.VatPham_ThuocTinh_LaChan_GiaTang += 5;
						}
						bool flag17 = Itme.FLD_LEVEL > 130;
						if (flag17)
						{
							this.VatPham_ThuocTinh_LaChan_GiaTang += 5;
						}
					}
					break;
				}
				case 7:
				{
					bool flag18 = Itme.FLD_LEVEL < 80;
					if (flag18)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 3;
						bool flag19 = Itme.FLD_LEVEL > 30;
						if (flag19)
						{
							this.VatPham_ThuocTinh_LaChan_GiaTang += 5;
						}
					}
					else
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 7;
						bool flag20 = Itme.FLD_LEVEL > 80;
						if (flag20)
						{
							this.VatPham_ThuocTinh_LaChan_GiaTang += 8;
						}
						bool flag21 = Itme.FLD_LEVEL > 120;
						if (flag21)
						{
							this.VatPham_ThuocTinh_LaChan_GiaTang += 15;
						}
						bool flag22 = Itme.FLD_LEVEL > 130;
						if (flag22)
						{
							this.VatPham_ThuocTinh_LaChan_GiaTang += 25;
						}
					}
					break;
				}
				case 8:
				{
					bool flag23 = Itme.FLD_LEVEL < 80;
					if (flag23)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 6;
						bool flag24 = Itme.FLD_LEVEL > 30;
						if (flag24)
						{
							this.VatPham_ThuocTinh_LaChan_GiaTang += 10;
						}
					}
					else
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 14;
						bool flag25 = Itme.FLD_LEVEL > 80;
						if (flag25)
						{
							this.VatPham_ThuocTinh_LaChan_GiaTang += 16;
						}
						bool flag26 = Itme.FLD_LEVEL > 120;
						if (flag26)
						{
							this.VatPham_ThuocTinh_LaChan_GiaTang += 45;
						}
						bool flag27 = Itme.FLD_LEVEL > 130;
						if (flag27)
						{
							this.VatPham_ThuocTinh_LaChan_GiaTang += 45;
						}
					}
					break;
				}
				case 9:
				{
					bool flag28 = Itme.FLD_LEVEL < 80;
					if (flag28)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 10;
						bool flag29 = Itme.FLD_LEVEL > 10;
						if (flag29)
						{
							this.VatPham_ThuocTinh_LaChan_GiaTang += 16;
						}
					}
					else
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 24;
						bool flag30 = Itme.FLD_LEVEL > 80;
						if (flag30)
						{
							this.VatPham_ThuocTinh_LaChan_GiaTang += 36;
						}
						bool flag31 = Itme.FLD_LEVEL > 120;
						if (flag31)
						{
							this.VatPham_ThuocTinh_LaChan_GiaTang += 100;
						}
						bool flag32 = Itme.FLD_LEVEL > 130;
						if (flag32)
						{
							this.VatPham_ThuocTinh_LaChan_GiaTang += 75;
						}
					}
					break;
				}
				case 10:
				{
					bool flag33 = Itme.FLD_LEVEL < 80;
					if (flag33)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 16;
						bool flag34 = Itme.FLD_LEVEL > 10;
						if (flag34)
						{
							this.VatPham_ThuocTinh_LaChan_GiaTang += 25;
						}
					}
					else
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 39;
						bool flag35 = Itme.FLD_LEVEL > 80;
						if (flag35)
						{
							this.VatPham_ThuocTinh_LaChan_GiaTang += 61;
						}
						bool flag36 = Itme.FLD_LEVEL > 110;
						if (flag36)
						{
							this.VatPham_ThuocTinh_LaChan_GiaTang += 50;
						}
						bool flag37 = Itme.FLD_LEVEL > 120;
						if (flag37)
						{
							this.VatPham_ThuocTinh_LaChan_GiaTang += 205;
						}
						bool flag38 = Itme.FLD_LEVEL > 130;
						if (flag38)
						{
							this.VatPham_ThuocTinh_LaChan_GiaTang += 120;
						}
					}
					break;
				}
				case 11:
				{
					bool flag39 = Itme.FLD_LEVEL > 110;
					if (flag39)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 300;
					}
					bool flag40 = Itme.FLD_LEVEL > 120;
					if (flag40)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 300;
					}
					bool flag41 = Itme.FLD_LEVEL > 130;
					if (flag41)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 165;
					}
					break;
				}
				case 12:
				{
					bool flag42 = Itme.FLD_LEVEL > 110;
					if (flag42)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 500;
					}
					bool flag43 = Itme.FLD_LEVEL > 120;
					if (flag43)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 495;
					}
					bool flag44 = Itme.FLD_LEVEL > 130;
					if (flag44)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 260;
					}
					break;
				}
				case 13:
				{
					bool flag45 = Itme.FLD_LEVEL > 110;
					if (flag45)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 700;
					}
					bool flag46 = Itme.FLD_LEVEL > 120;
					if (flag46)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 490;
					}
					bool flag47 = Itme.FLD_LEVEL > 130;
					if (flag47)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 355;
					}
					break;
				}
				case 14:
				{
					bool flag48 = Itme.FLD_LEVEL > 110;
					if (flag48)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 950;
					}
					bool flag49 = Itme.FLD_LEVEL > 120;
					if (flag49)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 585;
					}
					bool flag50 = Itme.FLD_LEVEL > 130;
					if (flag50)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 450;
					}
					break;
				}
				case 15:
				{
					bool flag51 = Itme.FLD_LEVEL > 110;
					if (flag51)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 1200;
					}
					bool flag52 = Itme.FLD_LEVEL > 120;
					if (flag52)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 680;
					}
					bool flag53 = Itme.FLD_LEVEL > 130;
					if (flag53)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 545;
					}
					break;
				}
				case 16:
				{
					bool flag54 = Itme.FLD_LEVEL > 110;
					if (flag54)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 300;
					}
					bool flag55 = Itme.FLD_LEVEL > 120;
					if (flag55)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 300;
					}
					bool flag56 = Itme.FLD_LEVEL > 130;
					if (flag56)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 165;
					}
					break;
				}
				case 17:
				{
					bool flag57 = Itme.FLD_LEVEL > 110;
					if (flag57)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 300;
					}
					bool flag58 = Itme.FLD_LEVEL > 120;
					if (flag58)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 300;
					}
					bool flag59 = Itme.FLD_LEVEL > 130;
					if (flag59)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 165;
					}
					break;
				}
				case 18:
				{
					bool flag60 = Itme.FLD_LEVEL > 110;
					if (flag60)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 300;
					}
					bool flag61 = Itme.FLD_LEVEL > 120;
					if (flag61)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 300;
					}
					bool flag62 = Itme.FLD_LEVEL > 130;
					if (flag62)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 165;
					}
					break;
				}
				case 19:
				{
					bool flag63 = Itme.FLD_LEVEL > 110;
					if (flag63)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 300;
					}
					bool flag64 = Itme.FLD_LEVEL > 120;
					if (flag64)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 300;
					}
					bool flag65 = Itme.FLD_LEVEL > 130;
					if (flag65)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 165;
					}
					break;
				}
				case 20:
				{
					bool flag66 = Itme.FLD_LEVEL > 110;
					if (flag66)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 300;
					}
					bool flag67 = Itme.FLD_LEVEL > 120;
					if (flag67)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 300;
					}
					bool flag68 = Itme.FLD_LEVEL > 130;
					if (flag68)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 165;
					}
					break;
				}
				case 21:
				{
					bool flag69 = Itme.FLD_LEVEL > 110;
					if (flag69)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 300;
					}
					bool flag70 = Itme.FLD_LEVEL > 120;
					if (flag70)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 300;
					}
					bool flag71 = Itme.FLD_LEVEL > 130;
					if (flag71)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 165;
					}
					break;
				}
				}
			}
			return 0;
		}

		// Token: 0x06001B40 RID: 6976 RVA: 0x00207A8C File Offset: 0x00205C8C
		private void DatDuocVuKhiThuocTinh(ItmeClass Itme)
		{
			try
			{
				this.Vat_Pham_Luc_Cong_Kich += this.VatPham_ThuocTinh_Manh * 6;
				this.Vat_Pham_Luc_Cong_KichMAX += this.VatPham_ThuocTinh_Manh * 6;
				this.Vat_Pham_Luc_Cong_KichNew += this.VatPham_ThuocTinh_Manh * 6;
				this.Vat_Pham_Luc_Cong_KichMaxNew += this.VatPham_ThuocTinh_Manh * 6;
				this.VatPham_ThuocTinh_GiamDi_NeTranh_DoiThu += this.VatPham_ThuocTinh_Manh;
				this.VatPham_ThemVao_GiamNeTranh_DoiThu += (double)this.VatPham_ThuocTinh_Manh;
				bool flag = this.VatPham_ThuocTinh_Manh > 5;
				if (flag)
				{
					this.VatPham_ThuocTinh_GiamDi_NeTranh_DoiThu += this.VatPham_ThuocTinh_Manh - 5;
					this.VatPham_ThemVao_GiamNeTranh_DoiThu += (double)(this.VatPham_ThuocTinh_Manh - 5);
					bool flag2 = this.VatPham_ThuocTinh_Manh >= 13;
					if (flag2)
					{
						int vatPham_ThuocTinh_GiamDi_NeTranh_DoiThu = this.VatPham_ThuocTinh_GiamDi_NeTranh_DoiThu;
						this.VatPham_ThuocTinh_GiamDi_NeTranh_DoiThu = vatPham_ThuocTinh_GiamDi_NeTranh_DoiThu - 1;
					}
					bool flag3 = Itme.FLD_JOB_LEVEL >= 3 && this.VatPham_ThuocTinh_Manh >= 7;
					if (flag3)
					{
						switch (this.VatPham_ThuocTinh_Manh)
						{
						case 7:
						{
							this.Vat_Pham_Luc_Cong_Kich += 10;
							this.Vat_Pham_Luc_Cong_KichMAX += 10;
							this.Vat_Pham_Luc_Cong_KichNew += 10;
							this.Vat_Pham_Luc_Cong_KichMaxNew += 10;
							bool flag4 = Itme.FLD_CHAN == 1;
							if (flag4)
							{
								this.Vat_Pham_Luc_Cong_Kich += 12;
								this.Vat_Pham_Luc_Cong_KichMAX += 12;
								this.Vat_Pham_Luc_Cong_KichNew += 12;
								this.Vat_Pham_Luc_Cong_KichMaxNew += 12;
								bool flag5 = Itme.FLD_LEVEL >= 150;
								if (flag5)
								{
									this.Vat_Pham_Luc_Cong_Kich += 7;
									this.Vat_Pham_Luc_Cong_KichMAX += 7;
									this.Vat_Pham_Luc_Cong_KichNew += 7;
									this.Vat_Pham_Luc_Cong_KichMaxNew += 7;
								}
							}
							break;
						}
						case 8:
						{
							this.Vat_Pham_Luc_Cong_Kich += 24;
							this.Vat_Pham_Luc_Cong_KichMAX += 24;
							this.Vat_Pham_Luc_Cong_KichNew += 24;
							this.Vat_Pham_Luc_Cong_KichMaxNew += 24;
							bool flag6 = Itme.FLD_CHAN == 1;
							if (flag6)
							{
								this.Vat_Pham_Luc_Cong_Kich += 17;
								this.Vat_Pham_Luc_Cong_KichMAX += 17;
								this.Vat_Pham_Luc_Cong_KichNew += 17;
								this.Vat_Pham_Luc_Cong_KichMaxNew += 17;
								bool flag7 = Itme.FLD_LEVEL >= 150;
								if (flag7)
								{
									this.Vat_Pham_Luc_Cong_Kich += 12;
									this.Vat_Pham_Luc_Cong_KichMAX += 12;
									this.Vat_Pham_Luc_Cong_KichNew += 12;
									this.Vat_Pham_Luc_Cong_KichMaxNew += 12;
								}
							}
							break;
						}
						case 9:
						{
							this.Vat_Pham_Luc_Cong_Kich += 48;
							this.Vat_Pham_Luc_Cong_KichMAX += 48;
							this.Vat_Pham_Luc_Cong_KichNew += 48;
							this.Vat_Pham_Luc_Cong_KichMaxNew += 48;
							bool flag8 = Itme.FLD_CHAN == 1;
							if (flag8)
							{
								this.Vat_Pham_Luc_Cong_Kich += 22;
								this.Vat_Pham_Luc_Cong_KichMAX += 22;
								this.Vat_Pham_Luc_Cong_KichNew += 22;
								this.Vat_Pham_Luc_Cong_KichMaxNew += 22;
								bool flag9 = Itme.FLD_LEVEL >= 150;
								if (flag9)
								{
									this.Vat_Pham_Luc_Cong_Kich += 37;
									this.Vat_Pham_Luc_Cong_KichMAX += 37;
									this.Vat_Pham_Luc_Cong_KichNew += 37;
									this.Vat_Pham_Luc_Cong_KichMaxNew += 37;
								}
							}
							break;
						}
						case 10:
						{
							this.Vat_Pham_Luc_Cong_Kich += 102;
							this.Vat_Pham_Luc_Cong_KichMAX += 102;
							this.Vat_Pham_Luc_Cong_KichNew += 102;
							this.Vat_Pham_Luc_Cong_KichMaxNew += 102;
							bool flag10 = Itme.FLD_CHAN == 1;
							if (flag10)
							{
								this.Vat_Pham_Luc_Cong_Kich += 32;
								this.Vat_Pham_Luc_Cong_KichMAX += 32;
								this.Vat_Pham_Luc_Cong_KichNew += 32;
								this.Vat_Pham_Luc_Cong_KichMaxNew += 32;
								bool flag11 = Itme.FLD_LEVEL >= 150;
								if (flag11)
								{
									this.Vat_Pham_Luc_Cong_Kich += 57;
									this.Vat_Pham_Luc_Cong_KichMAX += 57;
									this.Vat_Pham_Luc_Cong_KichNew += 57;
									this.Vat_Pham_Luc_Cong_KichMaxNew += 57;
								}
							}
							break;
						}
						case 11:
						{
							this.Vat_Pham_Luc_Cong_Kich += 111;
							this.Vat_Pham_Luc_Cong_KichMAX += 111;
							this.Vat_Pham_Luc_Cong_KichNew += 111;
							this.Vat_Pham_Luc_Cong_KichMaxNew += 111;
							bool flag12 = Itme.FLD_CHAN == 1;
							if (flag12)
							{
								this.Vat_Pham_Luc_Cong_Kich += 35;
								this.Vat_Pham_Luc_Cong_KichMAX += 35;
								this.Vat_Pham_Luc_Cong_KichNew += 35;
								this.Vat_Pham_Luc_Cong_KichMaxNew += 35;
								bool flag13 = Itme.FLD_LEVEL >= 150;
								if (flag13)
								{
									this.Vat_Pham_Luc_Cong_Kich += 57;
									this.Vat_Pham_Luc_Cong_KichMAX += 57;
									this.Vat_Pham_Luc_Cong_KichNew += 57;
									this.Vat_Pham_Luc_Cong_KichMaxNew += 57;
								}
							}
							break;
						}
						case 12:
						{
							this.Vat_Pham_Luc_Cong_Kich += 125;
							this.Vat_Pham_Luc_Cong_KichMAX += 125;
							this.Vat_Pham_Luc_Cong_KichNew += 125;
							this.Vat_Pham_Luc_Cong_KichMaxNew += 125;
							bool flag14 = Itme.FLD_CHAN == 1;
							if (flag14)
							{
								this.Vat_Pham_Luc_Cong_Kich += 45;
								this.Vat_Pham_Luc_Cong_KichMAX += 45;
								this.Vat_Pham_Luc_Cong_KichNew += 45;
								this.Vat_Pham_Luc_Cong_KichMaxNew += 45;
								bool flag15 = Itme.FLD_LEVEL >= 150;
								if (flag15)
								{
									this.Vat_Pham_Luc_Cong_Kich += 57;
									this.Vat_Pham_Luc_Cong_KichMAX += 57;
									this.Vat_Pham_Luc_Cong_KichNew += 57;
									this.Vat_Pham_Luc_Cong_KichMaxNew += 57;
								}
							}
							break;
						}
						case 13:
						{
							this.Vat_Pham_Luc_Cong_Kich += 144;
							this.Vat_Pham_Luc_Cong_KichMAX += 144;
							this.Vat_Pham_Luc_Cong_KichNew += 144;
							this.Vat_Pham_Luc_Cong_KichMaxNew += 144;
							bool flag16 = Itme.FLD_CHAN == 1;
							if (flag16)
							{
								this.Vat_Pham_Luc_Cong_Kich += 55;
								this.Vat_Pham_Luc_Cong_KichMAX += 55;
								this.Vat_Pham_Luc_Cong_KichNew += 55;
								this.Vat_Pham_Luc_Cong_KichMaxNew += 55;
								bool flag17 = Itme.FLD_LEVEL >= 150;
								if (flag17)
								{
									this.Vat_Pham_Luc_Cong_Kich += 57;
									this.Vat_Pham_Luc_Cong_KichMAX += 57;
									this.Vat_Pham_Luc_Cong_KichNew += 57;
									this.Vat_Pham_Luc_Cong_KichMaxNew += 57;
								}
							}
							this.VatPham_ThemVao_GiamNeTranh_DoiThu -= 1.0;
							break;
						}
						case 14:
						{
							this.Vat_Pham_Luc_Cong_Kich += 168;
							this.Vat_Pham_Luc_Cong_KichMAX += 168;
							this.Vat_Pham_Luc_Cong_KichNew += 168;
							this.Vat_Pham_Luc_Cong_KichMaxNew += 168;
							bool flag18 = Itme.FLD_CHAN == 1;
							if (flag18)
							{
								this.Vat_Pham_Luc_Cong_Kich += 60;
								this.Vat_Pham_Luc_Cong_KichMAX += 60;
								this.Vat_Pham_Luc_Cong_KichNew += 60;
								this.Vat_Pham_Luc_Cong_KichMaxNew += 60;
								bool flag19 = Itme.FLD_LEVEL >= 150;
								if (flag19)
								{
									this.Vat_Pham_Luc_Cong_Kich += 57;
									this.Vat_Pham_Luc_Cong_KichMAX += 57;
									this.Vat_Pham_Luc_Cong_KichNew += 57;
									this.Vat_Pham_Luc_Cong_KichMaxNew += 57;
								}
							}
							this.VatPham_ThemVao_GiamNeTranh_DoiThu -= 2.0;
							break;
						}
						case 15:
						{
							this.Vat_Pham_Luc_Cong_Kich += 197;
							this.Vat_Pham_Luc_Cong_KichMAX += 197;
							this.Vat_Pham_Luc_Cong_KichNew += 197;
							this.Vat_Pham_Luc_Cong_KichMaxNew += 197;
							bool flag20 = Itme.FLD_CHAN == 1;
							if (flag20)
							{
								this.Vat_Pham_Luc_Cong_Kich += 60;
								this.Vat_Pham_Luc_Cong_KichMAX += 60;
								this.Vat_Pham_Luc_Cong_KichNew += 60;
								this.Vat_Pham_Luc_Cong_KichMaxNew += 60;
								bool flag21 = Itme.FLD_LEVEL >= 150;
								if (flag21)
								{
									this.Vat_Pham_Luc_Cong_Kich += 57;
									this.Vat_Pham_Luc_Cong_KichMAX += 57;
									this.Vat_Pham_Luc_Cong_KichNew += 57;
									this.Vat_Pham_Luc_Cong_KichMaxNew += 57;
								}
							}
							this.VatPham_ThemVao_GiamNeTranh_DoiThu -= 3.0;
							break;
						}
						case 16:
						{
							this.Vat_Pham_Luc_Cong_Kich += 197;
							this.Vat_Pham_Luc_Cong_KichMAX += 197;
							this.Vat_Pham_Luc_Cong_KichNew += 197;
							this.Vat_Pham_Luc_Cong_KichMaxNew += 197;
							bool flag22 = Itme.FLD_CHAN == 1;
							if (flag22)
							{
								this.Vat_Pham_Luc_Cong_Kich += 60;
								this.Vat_Pham_Luc_Cong_KichMAX += 60;
								this.Vat_Pham_Luc_Cong_KichNew += 60;
								this.Vat_Pham_Luc_Cong_KichMaxNew += 60;
								bool flag23 = Itme.FLD_LEVEL >= 150;
								if (flag23)
								{
									this.Vat_Pham_Luc_Cong_Kich += 57;
									this.Vat_Pham_Luc_Cong_KichMAX += 57;
									this.Vat_Pham_Luc_Cong_KichNew += 57;
									this.Vat_Pham_Luc_Cong_KichMaxNew += 57;
								}
							}
							this.VatPham_ThemVao_GiamNeTranh_DoiThu -= 3.0;
							break;
						}
						case 17:
						{
							this.Vat_Pham_Luc_Cong_Kich += 197;
							this.Vat_Pham_Luc_Cong_KichMAX += 197;
							this.Vat_Pham_Luc_Cong_KichNew += 197;
							this.Vat_Pham_Luc_Cong_KichMaxNew += 197;
							bool flag24 = Itme.FLD_CHAN == 1;
							if (flag24)
							{
								this.Vat_Pham_Luc_Cong_Kich += 60;
								this.Vat_Pham_Luc_Cong_KichMAX += 60;
								this.Vat_Pham_Luc_Cong_KichNew += 60;
								this.Vat_Pham_Luc_Cong_KichMaxNew += 60;
								bool flag25 = Itme.FLD_LEVEL >= 150;
								if (flag25)
								{
									this.Vat_Pham_Luc_Cong_Kich += 57;
									this.Vat_Pham_Luc_Cong_KichMAX += 57;
									this.Vat_Pham_Luc_Cong_KichNew += 57;
									this.Vat_Pham_Luc_Cong_KichMaxNew += 57;
								}
							}
							this.VatPham_ThemVao_GiamNeTranh_DoiThu -= 3.0;
							break;
						}
						case 18:
						{
							this.Vat_Pham_Luc_Cong_Kich += 197;
							this.Vat_Pham_Luc_Cong_KichMAX += 197;
							this.Vat_Pham_Luc_Cong_KichNew += 197;
							this.Vat_Pham_Luc_Cong_KichMaxNew += 197;
							bool flag26 = Itme.FLD_CHAN == 1;
							if (flag26)
							{
								this.Vat_Pham_Luc_Cong_Kich += 60;
								this.Vat_Pham_Luc_Cong_KichMAX += 60;
								this.Vat_Pham_Luc_Cong_KichNew += 60;
								this.Vat_Pham_Luc_Cong_KichMaxNew += 60;
								bool flag27 = Itme.FLD_LEVEL >= 150;
								if (flag27)
								{
									this.Vat_Pham_Luc_Cong_Kich += 57;
									this.Vat_Pham_Luc_Cong_KichMAX += 57;
									this.Vat_Pham_Luc_Cong_KichNew += 57;
									this.Vat_Pham_Luc_Cong_KichMaxNew += 57;
								}
							}
							this.VatPham_ThemVao_GiamNeTranh_DoiThu -= 3.0;
							break;
						}
						case 19:
						{
							this.Vat_Pham_Luc_Cong_Kich += 197;
							this.Vat_Pham_Luc_Cong_KichMAX += 197;
							this.Vat_Pham_Luc_Cong_KichNew += 197;
							this.Vat_Pham_Luc_Cong_KichMaxNew += 197;
							bool flag28 = Itme.FLD_CHAN == 1;
							if (flag28)
							{
								this.Vat_Pham_Luc_Cong_Kich += 60;
								this.Vat_Pham_Luc_Cong_KichMAX += 60;
								this.Vat_Pham_Luc_Cong_KichNew += 60;
								this.Vat_Pham_Luc_Cong_KichMaxNew += 60;
								bool flag29 = Itme.FLD_LEVEL >= 150;
								if (flag29)
								{
									this.Vat_Pham_Luc_Cong_Kich += 57;
									this.Vat_Pham_Luc_Cong_KichMAX += 57;
									this.Vat_Pham_Luc_Cong_KichNew += 57;
									this.Vat_Pham_Luc_Cong_KichMaxNew += 57;
								}
							}
							this.VatPham_ThemVao_GiamNeTranh_DoiThu -= 3.0;
							break;
						}
						case 20:
						{
							this.Vat_Pham_Luc_Cong_Kich += 197;
							this.Vat_Pham_Luc_Cong_KichMAX += 197;
							this.Vat_Pham_Luc_Cong_KichNew += 197;
							this.Vat_Pham_Luc_Cong_KichMaxNew += 197;
							bool flag30 = Itme.FLD_CHAN == 1;
							if (flag30)
							{
								this.Vat_Pham_Luc_Cong_Kich += 60;
								this.Vat_Pham_Luc_Cong_KichMAX += 60;
								this.Vat_Pham_Luc_Cong_KichNew += 60;
								this.Vat_Pham_Luc_Cong_KichMaxNew += 60;
								bool flag31 = Itme.FLD_LEVEL >= 150;
								if (flag31)
								{
									this.Vat_Pham_Luc_Cong_Kich += 57;
									this.Vat_Pham_Luc_Cong_KichMAX += 57;
									this.Vat_Pham_Luc_Cong_KichNew += 57;
									this.Vat_Pham_Luc_Cong_KichMaxNew += 57;
								}
							}
							this.VatPham_ThemVao_GiamNeTranh_DoiThu -= 3.0;
							break;
						}
						case 21:
						{
							this.Vat_Pham_Luc_Cong_Kich += 197;
							this.Vat_Pham_Luc_Cong_KichMAX += 197;
							this.Vat_Pham_Luc_Cong_KichNew += 197;
							this.Vat_Pham_Luc_Cong_KichMaxNew += 197;
							bool flag32 = Itme.FLD_CHAN == 1;
							if (flag32)
							{
								this.Vat_Pham_Luc_Cong_Kich += 60;
								this.Vat_Pham_Luc_Cong_KichMAX += 60;
								this.Vat_Pham_Luc_Cong_KichNew += 60;
								this.Vat_Pham_Luc_Cong_KichMaxNew += 60;
								bool flag33 = Itme.FLD_LEVEL >= 150;
								if (flag33)
								{
									this.Vat_Pham_Luc_Cong_Kich += 57;
									this.Vat_Pham_Luc_Cong_KichMAX += 57;
									this.Vat_Pham_Luc_Cong_KichNew += 57;
									this.Vat_Pham_Luc_Cong_KichMaxNew += 57;
								}
							}
							this.VatPham_ThemVao_GiamNeTranh_DoiThu -= 3.0;
							break;
						}
						}
					}
					else
					{
						this.Vat_Pham_Luc_Cong_Kich += (this.VatPham_ThuocTinh_Manh - 5) * 2;
						this.Vat_Pham_Luc_Cong_KichMAX += (this.VatPham_ThuocTinh_Manh - 5) * 2;
						this.Vat_Pham_Luc_Cong_KichNew += (this.VatPham_ThuocTinh_Manh - 5) * 2;
						this.Vat_Pham_Luc_Cong_KichMaxNew += (this.VatPham_ThuocTinh_Manh - 5) * 2;
						bool flag34 = Itme.FLD_CHAN == 1;
						if (flag34)
						{
							this.Vat_Pham_Luc_Cong_Kich += 8;
							this.Vat_Pham_Luc_Cong_KichMAX += 8;
							this.Vat_Pham_Luc_Cong_KichNew += 8;
							this.Vat_Pham_Luc_Cong_KichMaxNew += 8;
						}
					}
					bool flag35 = this.VatPham_ThuocTinh_Manh >= 10 && this.FLD_RESIDE2 == 4;
					if (flag35)
					{
						switch (this.VatPham_ThuocTinh_Manh)
						{
						case 10:
						{
							int num = this.VatPham_ThuocTinh_ToanBo_KhiCong_DangCap_GiaTang + 1;
							this.VatPham_ThuocTinh_ToanBo_KhiCong_DangCap_GiaTang = num;
							break;
						}
						case 11:
							this.VatPham_ThuocTinh_ToanBo_KhiCong_DangCap_GiaTang += 2;
							break;
						case 12:
							this.VatPham_ThuocTinh_ToanBo_KhiCong_DangCap_GiaTang += 3;
							break;
						case 13:
						{
							bool flag36 = Itme.FLD_CHAN == 1;
							if (flag36)
							{
								this.VatPham_ThuocTinh_ToanBo_KhiCong_DangCap_GiaTang += 4;
							}
							else
							{
								this.VatPham_ThuocTinh_ToanBo_KhiCong_DangCap_GiaTang += 3;
							}
							break;
						}
						case 14:
						{
							bool flag37 = Itme.FLD_CHAN == 1;
							if (flag37)
							{
								this.VatPham_ThuocTinh_ToanBo_KhiCong_DangCap_GiaTang += 4;
							}
							else
							{
								this.VatPham_ThuocTinh_ToanBo_KhiCong_DangCap_GiaTang += 3;
							}
							break;
						}
						case 15:
						{
							bool flag38 = Itme.FLD_CHAN == 1;
							if (flag38)
							{
								this.VatPham_ThuocTinh_ToanBo_KhiCong_DangCap_GiaTang += 4;
							}
							else
							{
								this.VatPham_ThuocTinh_ToanBo_KhiCong_DangCap_GiaTang += 3;
							}
							break;
						}
						case 16:
						{
							bool flag39 = Itme.FLD_CHAN == 1;
							if (flag39)
							{
								this.VatPham_ThuocTinh_ToanBo_KhiCong_DangCap_GiaTang += 4;
							}
							else
							{
								this.VatPham_ThuocTinh_ToanBo_KhiCong_DangCap_GiaTang += 3;
							}
							break;
						}
						case 17:
						{
							bool flag40 = Itme.FLD_CHAN == 1;
							if (flag40)
							{
								this.VatPham_ThuocTinh_ToanBo_KhiCong_DangCap_GiaTang += 4;
							}
							else
							{
								this.VatPham_ThuocTinh_ToanBo_KhiCong_DangCap_GiaTang += 3;
							}
							break;
						}
						case 18:
						{
							bool flag41 = Itme.FLD_CHAN == 1;
							if (flag41)
							{
								this.VatPham_ThuocTinh_ToanBo_KhiCong_DangCap_GiaTang += 4;
							}
							else
							{
								this.VatPham_ThuocTinh_ToanBo_KhiCong_DangCap_GiaTang += 3;
							}
							break;
						}
						case 19:
						{
							bool flag42 = Itme.FLD_CHAN == 1;
							if (flag42)
							{
								this.VatPham_ThuocTinh_ToanBo_KhiCong_DangCap_GiaTang += 4;
							}
							else
							{
								this.VatPham_ThuocTinh_ToanBo_KhiCong_DangCap_GiaTang += 3;
							}
							break;
						}
						case 20:
						{
							bool flag43 = Itme.FLD_CHAN == 1;
							if (flag43)
							{
								this.VatPham_ThuocTinh_ToanBo_KhiCong_DangCap_GiaTang += 4;
							}
							else
							{
								this.VatPham_ThuocTinh_ToanBo_KhiCong_DangCap_GiaTang += 3;
							}
							break;
						}
						case 21:
						{
							bool flag44 = Itme.FLD_CHAN == 1;
							if (flag44)
							{
								this.VatPham_ThuocTinh_ToanBo_KhiCong_DangCap_GiaTang += 4;
							}
							else
							{
								this.VatPham_ThuocTinh_ToanBo_KhiCong_DangCap_GiaTang += 3;
							}
							break;
						}
						}
					}
					bool flag45 = this.VatPham_ThuocTinh_Manh >= 7;
					if (flag45)
					{
						Dictionary<int, Itimesx> dictionary = new Dictionary<int, Itimesx>();
						dictionary.Add(0, this.ThuocTinh1);
						dictionary.Add(1, this.ThuocTinh2);
						dictionary.Add(2, this.ThuocTinh3);
						dictionary.Add(3, this.ThuocTinh4);
						for (int i = 0; i < 4; i++)
						{
							bool flag46 = dictionary[i].ThuocTinhLoaiHinh != 0;
							if (flag46)
							{
								int thuocTinhSoLuong = dictionary[i].ThuocTinhSoLuong;
								int thuocTinhLoaiHinh = dictionary[i].ThuocTinhLoaiHinh;
								bool flag47 = thuocTinhLoaiHinh != 1;
								if (flag47)
								{
									bool flag48 = thuocTinhLoaiHinh != 3;
									if (flag48)
									{
										switch (thuocTinhLoaiHinh)
										{
										case 7:
										{
											bool flag49 = this.VatPham_ThuocTinh_Manh == 7;
											if (flag49)
											{
												bool flag50 = i < 2;
												if (flag50)
												{
													int num2 = this.VatPham_ThuocTinh_VoCong_LucCongKich + 1;
													this.VatPham_ThuocTinh_VoCong_LucCongKich = num2;
													num2 = this.VatPham_ThuocTinh_VoCong_LucCongKichNew + 1;
													this.VatPham_ThuocTinh_VoCong_LucCongKichNew = num2;
												}
											}
											else
											{
												bool flag51 = this.VatPham_ThuocTinh_Manh <= 12;
												if (flag51)
												{
													this.VatPham_ThuocTinh_VoCong_LucCongKich += this.VatPham_ThuocTinh_Manh - 7;
													this.VatPham_ThuocTinh_VoCong_LucCongKichNew += this.VatPham_ThuocTinh_Manh - 7;
												}
												else
												{
													bool flag52 = this.VatPham_ThuocTinh_Manh <= 14;
													if (flag52)
													{
														double num3 = Math.Round((double)thuocTinhSoLuong / 4.0);
														this.VatPham_ThuocTinh_VoCong_LucCongKich += this.VatPham_ThuocTinh_Manh - 7 + (int)num3;
														this.VatPham_ThuocTinh_VoCong_LucCongKichNew += this.VatPham_ThuocTinh_Manh - 7 + (int)num3;
													}
													else
													{
														double num4 = Math.Round((double)thuocTinhSoLuong / 4.0);
														this.VatPham_ThuocTinh_VoCong_LucCongKich += this.VatPham_ThuocTinh_Manh - 8 + (int)num4;
														this.VatPham_ThuocTinh_VoCong_LucCongKichNew += this.VatPham_ThuocTinh_Manh - 8 + (int)num4;
													}
												}
											}
											break;
										}
										case 8:
										{
											bool flag53 = this.VatPham_ThuocTinh_Manh >= 13;
											if (flag53)
											{
												int num5 = this.VatPham_ThuocTinh_ToanBo_KhiCong_DangCap_GiaTang + 1;
												this.VatPham_ThuocTinh_ToanBo_KhiCong_DangCap_GiaTang = num5;
											}
											break;
										}
										case 10:
										{
											bool flag54 = this.VatPham_ThuocTinh_Manh == 7;
											if (flag54)
											{
												bool flag55 = i < 2;
												if (flag55)
												{
													int num6 = this.VatPham_ThuocTinh_ThemVao_MucThuongTon + 1;
													this.VatPham_ThuocTinh_ThemVao_MucThuongTon = num6;
												}
											}
											else
											{
												bool flag56 = this.VatPham_ThuocTinh_Manh <= 12;
												if (flag56)
												{
													this.VatPham_ThuocTinh_ThemVao_MucThuongTon += this.VatPham_ThuocTinh_Manh - 7;
												}
												else
												{
													bool flag57 = this.VatPham_ThuocTinh_Manh <= 14;
													if (flag57)
													{
														this.VatPham_ThuocTinh_ThemVao_MucThuongTon += this.VatPham_ThuocTinh_Manh - 7 + (int)Math.Round((double)thuocTinhSoLuong / 4.0);
													}
													else
													{
														this.VatPham_ThuocTinh_ThemVao_MucThuongTon += this.VatPham_ThuocTinh_Manh - 8 + (int)Math.Round((double)thuocTinhSoLuong / 4.0);
													}
												}
											}
											break;
										}
										}
									}
									else
									{
										bool flag58 = this.VatPham_ThuocTinh_Manh == 7;
										if (flag58)
										{
											bool flag59 = i < 2;
											if (flag59)
											{
												int num7 = this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang + 1;
												this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang = num7;
											}
										}
										else
										{
											bool flag60 = this.VatPham_ThuocTinh_Manh <= 12;
											if (flag60)
											{
												this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += this.VatPham_ThuocTinh_Manh - 7;
											}
											else
											{
												bool flag61 = this.VatPham_ThuocTinh_Manh <= 14;
												if (flag61)
												{
													this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += this.VatPham_ThuocTinh_Manh - 7 + (int)Math.Round((double)thuocTinhSoLuong / 4.0);
												}
												else
												{
													this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += this.VatPham_ThuocTinh_Manh - 8 + (int)Math.Round((double)thuocTinhSoLuong / 4.0);
												}
											}
										}
									}
								}
								else
								{
									bool flag62 = this.VatPham_ThuocTinh_Manh == 7;
									if (flag62)
									{
										bool flag63 = i < 2;
										if (flag63)
										{
											int num8 = this.Vat_Pham_Luc_Cong_Kich + 1;
											this.Vat_Pham_Luc_Cong_Kich = num8;
											num8 = this.Vat_Pham_Luc_Cong_KichMAX + 1;
											this.Vat_Pham_Luc_Cong_KichMAX = num8;
											num8 = this.Vat_Pham_Luc_Cong_KichNew + 1;
											this.Vat_Pham_Luc_Cong_KichNew = num8;
											num8 = this.Vat_Pham_Luc_Cong_KichMaxNew + 1;
											this.Vat_Pham_Luc_Cong_KichMaxNew = num8;
										}
									}
									else
									{
										bool flag64 = this.VatPham_ThuocTinh_Manh <= 12;
										if (flag64)
										{
											this.Vat_Pham_Luc_Cong_Kich += this.VatPham_ThuocTinh_Manh - 7;
											this.Vat_Pham_Luc_Cong_KichMAX += this.VatPham_ThuocTinh_Manh - 7;
											this.Vat_Pham_Luc_Cong_KichNew += this.VatPham_ThuocTinh_Manh - 7;
											this.Vat_Pham_Luc_Cong_KichMaxNew += this.VatPham_ThuocTinh_Manh - 7;
										}
										else
										{
											bool flag65 = this.VatPham_ThuocTinh_Manh <= 14;
											if (flag65)
											{
												double num9 = Math.Round((double)thuocTinhSoLuong / 4.0);
												this.Vat_Pham_Luc_Cong_Kich += this.VatPham_ThuocTinh_Manh - 7 + (int)num9;
												this.Vat_Pham_Luc_Cong_KichMAX += this.VatPham_ThuocTinh_Manh - 7 + (int)num9;
												this.Vat_Pham_Luc_Cong_KichNew += this.VatPham_ThuocTinh_Manh - 7 + (int)num9;
												this.Vat_Pham_Luc_Cong_KichMaxNew += this.VatPham_ThuocTinh_Manh - 7 + (int)num9;
											}
											else
											{
												double num10 = Math.Round((double)thuocTinhSoLuong / 4.0);
												this.Vat_Pham_Luc_Cong_Kich += this.VatPham_ThuocTinh_Manh - 8 + (int)num10;
												this.Vat_Pham_Luc_Cong_KichMAX += this.VatPham_ThuocTinh_Manh - 8 + (int)num10;
												this.Vat_Pham_Luc_Cong_KichNew += this.VatPham_ThuocTinh_Manh - 8 + (int)num10;
												this.Vat_Pham_Luc_Cong_KichMaxNew += this.VatPham_ThuocTinh_Manh - 8 + (int)num10;
											}
										}
									}
								}
							}
						}
						dictionary.Clear();
					}
				}
				bool flag66 = Itme.FLD_LEVEL >= 130 && this.VatPham_ThuocTinh_Manh == 5;
				if (flag66)
				{
					this.Vat_Pham_Luc_Cong_Kich += 2;
					this.Vat_Pham_Luc_Cong_KichMAX += 2;
					this.Vat_Pham_Luc_Cong_KichNew += 2;
					this.Vat_Pham_Luc_Cong_KichMaxNew += 2;
				}
				int num11 = 8;
				bool flag67 = this.FLD_FJ_LowSoul > 0;
				if (flag67)
				{
					int num12 = this.FLD_FJ_LowSoul * num11;
					this.Vat_Pham_Luc_Cong_Kich += num12;
					this.Vat_Pham_Luc_Cong_KichMAX += num12;
					this.Vat_Pham_Luc_Cong_KichNew += num12;
					this.Vat_Pham_Luc_Cong_KichMaxNew += num12;
				}
			}
			catch
			{
			}
		}

		// Token: 0x06001B41 RID: 6977 RVA: 0x0020958C File Offset: 0x0020778C
		private void DatDuocTayChan_DY_ThuocTinh(ItmeClass Itme)
		{
			try
			{
				switch (this.VatPham_ThuocTinh_Manh)
				{
				case 1:
				{
					int num = this.Vat_Pham_Luc_Phong_Ngu;
					this.Vat_Pham_Luc_Phong_Ngu = num + 1;
					num = this.Vat_Pham_Luc_Phong_NguNew;
					this.Vat_Pham_Luc_Phong_NguNew = num + 1;
					break;
				}
				case 2:
					this.Vat_Pham_Luc_Phong_Ngu += 3;
					this.Vat_Pham_Luc_Phong_NguNew += 3;
					break;
				case 3:
					this.Vat_Pham_Luc_Phong_Ngu += 4;
					this.Vat_Pham_Luc_Phong_NguNew += 4;
					break;
				case 4:
					this.Vat_Pham_Luc_Phong_Ngu += 6;
					this.Vat_Pham_Luc_Phong_NguNew += 6;
					break;
				case 5:
					this.Vat_Pham_Luc_Phong_Ngu += 7;
					this.Vat_Pham_Luc_Phong_NguNew += 7;
					break;
				case 6:
				{
					bool flag = Itme.FLD_LEVEL < 60;
					if (flag)
					{
						this.Vat_Pham_Luc_Phong_Ngu += 9;
						this.Vat_Pham_Luc_Phong_NguNew += 9;
						this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += (this.VatPham_ThuocTinh_Manh - 5) * 5;
					}
					else
					{
						this.Vat_Pham_Luc_Phong_Ngu += 9;
						this.Vat_Pham_Luc_Phong_NguNew += 9;
						this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += (this.VatPham_ThuocTinh_Manh - 5) * 5;
					}
					break;
				}
				case 7:
				{
					bool flag2 = Itme.FLD_LEVEL < 60;
					if (flag2)
					{
						this.Vat_Pham_Luc_Phong_Ngu += 11;
						this.Vat_Pham_Luc_Phong_NguNew += 11;
						this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += (this.VatPham_ThuocTinh_Manh - 5) * 5;
					}
					else
					{
						this.Vat_Pham_Luc_Phong_Ngu += 11;
						this.Vat_Pham_Luc_Phong_NguNew += 11;
						bool flag3 = Itme.FLD_LEVEL == 140;
						if (flag3)
						{
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 35;
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 35;
						}
						else
						{
							bool flag4 = Itme.FLD_LEVEL == 150;
							if (flag4)
							{
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 49;
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 49;
							}
						}
						bool flag5 = Itme.FLD_CHAN == 1;
						if (flag5)
						{
							bool flag6 = Itme.FLD_LEVEL >= 140;
							if (flag6)
							{
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 14;
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 14;
							}
							int num = this.Vat_Pham_Luc_Phong_Ngu;
							this.Vat_Pham_Luc_Phong_Ngu = num + 1;
							num = this.Vat_Pham_Luc_Phong_NguNew;
							this.Vat_Pham_Luc_Phong_NguNew = num + 1;
						}
						this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += (this.VatPham_ThuocTinh_Manh - 5) * 5;
					}
					break;
				}
				case 8:
				{
					bool flag7 = Itme.FLD_LEVEL < 60;
					if (flag7)
					{
						this.Vat_Pham_Luc_Phong_Ngu += 14;
						this.Vat_Pham_Luc_Phong_NguNew += 14;
						this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += (this.VatPham_ThuocTinh_Manh - 5) * 5;
					}
					else
					{
						this.Vat_Pham_Luc_Phong_Ngu += 14;
						this.Vat_Pham_Luc_Phong_NguNew += 14;
						bool flag8 = Itme.FLD_LEVEL == 140;
						if (flag8)
						{
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 35;
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 35;
						}
						else
						{
							bool flag9 = Itme.FLD_LEVEL == 150;
							if (flag9)
							{
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 49;
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 49;
							}
						}
						bool flag10 = Itme.FLD_CHAN == 1;
						if (flag10)
						{
							bool flag11 = Itme.FLD_LEVEL >= 140;
							if (flag11)
							{
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 14;
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 14;
							}
							this.Vat_Pham_Luc_Phong_Ngu += 3;
							this.Vat_Pham_Luc_Phong_NguNew += 3;
						}
						this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += (this.VatPham_ThuocTinh_Manh - 5) * 5;
					}
					break;
				}
				case 9:
				{
					bool flag12 = Itme.FLD_LEVEL < 60;
					if (flag12)
					{
						this.Vat_Pham_Luc_Phong_Ngu += 17;
						this.Vat_Pham_Luc_Phong_NguNew += 17;
						this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += (this.VatPham_ThuocTinh_Manh - 5) * 5;
					}
					else
					{
						this.Vat_Pham_Luc_Phong_Ngu += 19;
						this.Vat_Pham_Luc_Phong_NguNew += 19;
						bool flag13 = Itme.FLD_LEVEL == 140;
						if (flag13)
						{
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 35;
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 35;
						}
						else
						{
							bool flag14 = Itme.FLD_LEVEL == 150;
							if (flag14)
							{
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 49;
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 49;
							}
						}
						bool flag15 = Itme.FLD_CHAN == 1;
						if (flag15)
						{
							bool flag16 = Itme.FLD_LEVEL >= 140;
							if (flag16)
							{
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 14;
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 14;
							}
							this.Vat_Pham_Luc_Phong_Ngu += 4;
							this.Vat_Pham_Luc_Phong_NguNew += 4;
							this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 5;
						}
						this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += (this.VatPham_ThuocTinh_Manh - 5) * 5;
					}
					break;
				}
				case 10:
				{
					bool flag17 = Itme.FLD_LEVEL < 60;
					if (flag17)
					{
						this.Vat_Pham_Luc_Phong_Ngu += 23;
						this.Vat_Pham_Luc_Phong_NguNew += 23;
						this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 5 + (this.VatPham_ThuocTinh_Manh - 5) * 5;
					}
					else
					{
						this.Vat_Pham_Luc_Phong_Ngu += 26;
						this.Vat_Pham_Luc_Phong_NguNew += 26;
						bool flag18 = Itme.FLD_LEVEL == 140;
						if (flag18)
						{
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 93;
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 93;
						}
						else
						{
							bool flag19 = Itme.FLD_LEVEL == 150;
							if (flag19)
							{
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 113;
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 113;
							}
						}
						bool flag20 = Itme.FLD_CHAN == 1;
						if (flag20)
						{
							bool flag21 = Itme.FLD_LEVEL >= 140;
							if (flag21)
							{
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 20;
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 20;
							}
							this.Vat_Pham_Luc_Phong_Ngu += 6;
							this.Vat_Pham_Luc_Phong_NguNew += 6;
							this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 10;
						}
						this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 5 + (this.VatPham_ThuocTinh_Manh - 5) * 5;
					}
					break;
				}
				case 11:
				{
					this.Vat_Pham_Luc_Phong_Ngu += 34;
					this.Vat_Pham_Luc_Phong_NguNew += 34;
					bool flag22 = Itme.FLD_LEVEL == 140;
					if (flag22)
					{
						this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 121;
						this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 121;
					}
					else
					{
						bool flag23 = Itme.FLD_LEVEL == 150;
						if (flag23)
						{
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 143;
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 143;
						}
					}
					bool flag24 = Itme.FLD_CHAN == 1;
					if (flag24)
					{
						bool flag25 = Itme.FLD_LEVEL >= 140;
						if (flag25)
						{
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 22;
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 22;
						}
						this.Vat_Pham_Luc_Phong_Ngu += 5;
						this.Vat_Pham_Luc_Phong_NguNew += 5;
						this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 10;
					}
					this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 10 + (this.VatPham_ThuocTinh_Manh - 5) * 5;
					break;
				}
				case 12:
				{
					this.Vat_Pham_Luc_Phong_Ngu += 41;
					this.Vat_Pham_Luc_Phong_NguNew += 41;
					bool flag26 = Itme.FLD_LEVEL == 140;
					if (flag26)
					{
						this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 149;
						this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 149;
					}
					else
					{
						bool flag27 = Itme.FLD_LEVEL == 150;
						if (flag27)
						{
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 173;
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 173;
						}
					}
					bool flag28 = Itme.FLD_CHAN == 1;
					if (flag28)
					{
						bool flag29 = Itme.FLD_LEVEL >= 140;
						if (flag29)
						{
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 24;
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 24;
						}
						this.Vat_Pham_Luc_Phong_Ngu += 6;
						this.Vat_Pham_Luc_Phong_NguNew += 6;
						this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 10;
					}
					this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 15 + (this.VatPham_ThuocTinh_Manh - 5) * 5;
					break;
				}
				case 13:
				{
					this.Vat_Pham_Luc_Phong_Ngu += 49;
					this.Vat_Pham_Luc_Phong_NguNew += 49;
					bool flag30 = Itme.FLD_LEVEL == 140;
					if (flag30)
					{
						this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 177;
						this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 177;
					}
					else
					{
						bool flag31 = Itme.FLD_LEVEL == 150;
						if (flag31)
						{
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 203;
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 203;
						}
					}
					bool flag32 = Itme.FLD_CHAN == 1;
					if (flag32)
					{
						bool flag33 = Itme.FLD_LEVEL >= 140;
						if (flag33)
						{
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 26;
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 26;
						}
						this.Vat_Pham_Luc_Phong_Ngu += 5;
						this.Vat_Pham_Luc_Phong_NguNew += 5;
						this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 10;
					}
					this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 20 + (this.VatPham_ThuocTinh_Manh - 5) * 5;
					this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 260;
					break;
				}
				case 14:
				{
					this.Vat_Pham_Luc_Phong_Ngu += 59;
					this.Vat_Pham_Luc_Phong_NguNew += 59;
					bool flag34 = Itme.FLD_LEVEL == 140;
					if (flag34)
					{
						this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 205;
						this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 205;
					}
					else
					{
						bool flag35 = Itme.FLD_LEVEL == 150;
						if (flag35)
						{
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 233;
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 233;
						}
					}
					bool flag36 = Itme.FLD_CHAN == 1;
					if (flag36)
					{
						bool flag37 = Itme.FLD_LEVEL >= 140;
						if (flag37)
						{
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 28;
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 28;
						}
						this.Vat_Pham_Luc_Phong_Ngu += 5;
						this.Vat_Pham_Luc_Phong_NguNew += 5;
						this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 10;
					}
					this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 25 + (this.VatPham_ThuocTinh_Manh - 5) * 5;
					this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 260;
					break;
				}
				case 15:
				{
					this.Vat_Pham_Luc_Phong_Ngu += 69;
					this.Vat_Pham_Luc_Phong_NguNew += 69;
					bool flag38 = Itme.FLD_LEVEL == 140;
					if (flag38)
					{
						this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 233;
						this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 233;
					}
					else
					{
						bool flag39 = Itme.FLD_LEVEL == 150;
						if (flag39)
						{
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 263;
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 263;
						}
					}
					bool flag40 = Itme.FLD_CHAN == 1;
					if (flag40)
					{
						bool flag41 = Itme.FLD_LEVEL >= 140;
						if (flag41)
						{
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 30;
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 30;
						}
						this.Vat_Pham_Luc_Phong_Ngu += 5;
						this.Vat_Pham_Luc_Phong_NguNew += 5;
						this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 10;
					}
					this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 30 + (this.VatPham_ThuocTinh_Manh - 5) * 5;
					this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 260;
					break;
				}
				case 16:
				{
					this.Vat_Pham_Luc_Phong_Ngu += 69;
					this.Vat_Pham_Luc_Phong_NguNew += 69;
					bool flag42 = Itme.FLD_LEVEL == 140;
					if (flag42)
					{
						this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 233;
						this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 233;
					}
					else
					{
						bool flag43 = Itme.FLD_LEVEL == 150;
						if (flag43)
						{
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 263;
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 263;
						}
					}
					bool flag44 = Itme.FLD_CHAN == 1;
					if (flag44)
					{
						bool flag45 = Itme.FLD_LEVEL >= 140;
						if (flag45)
						{
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 30;
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 30;
						}
						this.Vat_Pham_Luc_Phong_Ngu += 5;
						this.Vat_Pham_Luc_Phong_NguNew += 5;
						this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 10;
					}
					this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 30 + (this.VatPham_ThuocTinh_Manh - 5) * 5;
					this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 260;
					break;
				}
				case 17:
				{
					this.Vat_Pham_Luc_Phong_Ngu += 69;
					this.Vat_Pham_Luc_Phong_NguNew += 69;
					bool flag46 = Itme.FLD_LEVEL == 140;
					if (flag46)
					{
						this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 233;
						this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 233;
					}
					else
					{
						bool flag47 = Itme.FLD_LEVEL == 150;
						if (flag47)
						{
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 263;
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 263;
						}
					}
					bool flag48 = Itme.FLD_CHAN == 1;
					if (flag48)
					{
						bool flag49 = Itme.FLD_LEVEL >= 140;
						if (flag49)
						{
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 30;
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 30;
						}
						this.Vat_Pham_Luc_Phong_Ngu += 5;
						this.Vat_Pham_Luc_Phong_NguNew += 5;
						this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 10;
					}
					this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 30 + (this.VatPham_ThuocTinh_Manh - 5) * 5;
					this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 260;
					break;
				}
				case 18:
				{
					this.Vat_Pham_Luc_Phong_Ngu += 69;
					this.Vat_Pham_Luc_Phong_NguNew += 69;
					bool flag50 = Itme.FLD_LEVEL == 140;
					if (flag50)
					{
						this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 233;
						this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 233;
					}
					else
					{
						bool flag51 = Itme.FLD_LEVEL == 150;
						if (flag51)
						{
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 263;
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 263;
						}
					}
					bool flag52 = Itme.FLD_CHAN == 1;
					if (flag52)
					{
						bool flag53 = Itme.FLD_LEVEL >= 140;
						if (flag53)
						{
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 30;
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 30;
						}
						this.Vat_Pham_Luc_Phong_Ngu += 5;
						this.Vat_Pham_Luc_Phong_NguNew += 5;
						this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 10;
					}
					this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 30 + (this.VatPham_ThuocTinh_Manh - 5) * 5;
					this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 260;
					break;
				}
				case 19:
				{
					this.Vat_Pham_Luc_Phong_Ngu += 69;
					this.Vat_Pham_Luc_Phong_NguNew += 69;
					bool flag54 = Itme.FLD_LEVEL == 140;
					if (flag54)
					{
						this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 233;
						this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 233;
					}
					else
					{
						bool flag55 = Itme.FLD_LEVEL == 150;
						if (flag55)
						{
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 263;
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 263;
						}
					}
					bool flag56 = Itme.FLD_CHAN == 1;
					if (flag56)
					{
						bool flag57 = Itme.FLD_LEVEL >= 140;
						if (flag57)
						{
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 30;
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 30;
						}
						this.Vat_Pham_Luc_Phong_Ngu += 5;
						this.Vat_Pham_Luc_Phong_NguNew += 5;
						this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 10;
					}
					this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 30 + (this.VatPham_ThuocTinh_Manh - 5) * 5;
					this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 260;
					break;
				}
				case 20:
				{
					this.Vat_Pham_Luc_Phong_Ngu += 69;
					this.Vat_Pham_Luc_Phong_NguNew += 69;
					bool flag58 = Itme.FLD_LEVEL == 140;
					if (flag58)
					{
						this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 233;
						this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 233;
					}
					else
					{
						bool flag59 = Itme.FLD_LEVEL == 150;
						if (flag59)
						{
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 263;
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 263;
						}
					}
					bool flag60 = Itme.FLD_CHAN == 1;
					if (flag60)
					{
						bool flag61 = Itme.FLD_LEVEL >= 140;
						if (flag61)
						{
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 30;
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 30;
						}
						this.Vat_Pham_Luc_Phong_Ngu += 5;
						this.Vat_Pham_Luc_Phong_NguNew += 5;
						this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 10;
					}
					this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 30 + (this.VatPham_ThuocTinh_Manh - 5) * 5;
					this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 260;
					break;
				}
				case 21:
				{
					this.Vat_Pham_Luc_Phong_Ngu += 69;
					this.Vat_Pham_Luc_Phong_NguNew += 69;
					bool flag62 = Itme.FLD_LEVEL == 140;
					if (flag62)
					{
						this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 233;
						this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 233;
					}
					else
					{
						bool flag63 = Itme.FLD_LEVEL == 150;
						if (flag63)
						{
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 263;
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 263;
						}
					}
					bool flag64 = Itme.FLD_CHAN == 1;
					if (flag64)
					{
						bool flag65 = Itme.FLD_LEVEL >= 140;
						if (flag65)
						{
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 30;
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 30;
						}
						this.Vat_Pham_Luc_Phong_Ngu += 5;
						this.Vat_Pham_Luc_Phong_NguNew += 5;
						this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 10;
					}
					this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 30 + (this.VatPham_ThuocTinh_Manh - 5) * 5;
					this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 260;
					break;
				}
				}
				int num2 = 0;
				bool flag66 = Itme.FLD_LEVEL < 60;
				if (flag66)
				{
					num2 = 1;
				}
				else
				{
					bool flag67 = Itme.FLD_LEVEL == 60;
					if (flag67)
					{
						num2 = 4;
					}
					else
					{
						bool flag68 = Itme.FLD_LEVEL == 80;
						if (flag68)
						{
							num2 = 5;
						}
						else
						{
							bool flag69 = Itme.FLD_LEVEL == 100;
							if (flag69)
							{
								num2 = 7;
							}
							else
							{
								bool flag70 = Itme.FLD_LEVEL == 110;
								if (flag70)
								{
									num2 = 9;
								}
								else
								{
									bool flag71 = Itme.FLD_LEVEL == 120;
									if (flag71)
									{
										num2 = 10;
									}
									else
									{
										bool flag72 = Itme.FLD_LEVEL == 130;
										if (flag72)
										{
											num2 = 12;
										}
										else
										{
											bool flag73 = Itme.FLD_LEVEL > 130;
											if (flag73)
											{
												num2 = 17;
											}
										}
									}
								}
							}
						}
					}
				}
				this.VatPham_ThuocTinh_LaChan_GiaTang += num2 * this.VatPham_ThuocTinh_Manh;
				switch (this.VatPham_ThuocTinh_Manh)
				{
				case 6:
				{
					int num = this.VatPham_ThuocTinh_LaChan_GiaTang;
					this.VatPham_ThuocTinh_LaChan_GiaTang = num + 1;
					bool flag74 = Itme.FLD_LEVEL > 60;
					if (flag74)
					{
						num = this.VatPham_ThuocTinh_LaChan_GiaTang;
						this.VatPham_ThuocTinh_LaChan_GiaTang = num + 1;
					}
					bool flag75 = Itme.FLD_LEVEL > 120;
					if (flag75)
					{
						num = this.VatPham_ThuocTinh_LaChan_GiaTang;
						this.VatPham_ThuocTinh_LaChan_GiaTang = num + 1;
					}
					bool flag76 = Itme.FLD_LEVEL > 130;
					if (flag76)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 2;
					}
					break;
				}
				case 7:
				{
					this.VatPham_ThuocTinh_LaChan_GiaTang += 2;
					bool flag77 = Itme.FLD_LEVEL > 30;
					if (flag77)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 2;
					}
					bool flag78 = Itme.FLD_LEVEL > 60;
					if (flag78)
					{
						int num = this.VatPham_ThuocTinh_LaChan_GiaTang;
						this.VatPham_ThuocTinh_LaChan_GiaTang = num + 1;
					}
					bool flag79 = Itme.FLD_LEVEL > 80;
					if (flag79)
					{
						int num = this.VatPham_ThuocTinh_LaChan_GiaTang;
						this.VatPham_ThuocTinh_LaChan_GiaTang = num + 1;
					}
					bool flag80 = Itme.FLD_LEVEL > 100;
					if (flag80)
					{
						int num = this.VatPham_ThuocTinh_LaChan_GiaTang;
						this.VatPham_ThuocTinh_LaChan_GiaTang = num + 1;
					}
					bool flag81 = Itme.FLD_LEVEL > 110;
					if (flag81)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 2;
					}
					bool flag82 = Itme.FLD_LEVEL > 120;
					if (flag82)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 2;
					}
					bool flag83 = Itme.FLD_LEVEL > 130;
					if (flag83)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 4;
					}
					break;
				}
				case 8:
				{
					this.VatPham_ThuocTinh_LaChan_GiaTang += 4;
					bool flag84 = Itme.FLD_LEVEL > 30;
					if (flag84)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 3;
					}
					bool flag85 = Itme.FLD_LEVEL > 60;
					if (flag85)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 2;
					}
					bool flag86 = Itme.FLD_LEVEL > 80;
					if (flag86)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 3;
					}
					bool flag87 = Itme.FLD_LEVEL > 100;
					if (flag87)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 4;
					}
					bool flag88 = Itme.FLD_LEVEL > 110;
					if (flag88)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 5;
					}
					bool flag89 = Itme.FLD_LEVEL > 120;
					if (flag89)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 8;
					}
					bool flag90 = Itme.FLD_LEVEL > 130;
					if (flag90)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 14;
					}
					break;
				}
				case 9:
				{
					this.VatPham_ThuocTinh_LaChan_GiaTang += 6;
					bool flag91 = Itme.FLD_LEVEL > 30;
					if (flag91)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 6;
					}
					bool flag92 = Itme.FLD_LEVEL > 60;
					if (flag92)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 4;
					}
					bool flag93 = Itme.FLD_LEVEL > 80;
					if (flag93)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 6;
					}
					bool flag94 = Itme.FLD_LEVEL > 100;
					if (flag94)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 7;
					}
					bool flag95 = Itme.FLD_LEVEL > 110;
					if (flag95)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 12;
					}
					bool flag96 = Itme.FLD_LEVEL > 120;
					if (flag96)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 16;
					}
					bool flag97 = Itme.FLD_LEVEL > 130;
					if (flag97)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 4;
					}
					break;
				}
				case 10:
				{
					this.VatPham_ThuocTinh_LaChan_GiaTang += 10;
					bool flag98 = Itme.FLD_LEVEL > 30;
					if (flag98)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 10;
					}
					bool flag99 = Itme.FLD_LEVEL > 60;
					if (flag99)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 6;
					}
					bool flag100 = Itme.FLD_LEVEL > 80;
					if (flag100)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 9;
					}
					bool flag101 = Itme.FLD_LEVEL > 100;
					if (flag101)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 15;
					}
					bool flag102 = Itme.FLD_LEVEL > 110;
					if (flag102)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 21;
					}
					bool flag103 = Itme.FLD_LEVEL > 120;
					if (flag103)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 29;
					}
					bool flag104 = Itme.FLD_LEVEL > 130;
					if (flag104)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 24;
					}
					break;
				}
				case 11:
				{
					this.VatPham_ThuocTinh_LaChan_GiaTang += 111;
					bool flag105 = Itme.FLD_LEVEL > 120;
					if (flag105)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 47;
					}
					bool flag106 = Itme.FLD_LEVEL > 130;
					if (flag106)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 49;
					}
					break;
				}
				case 12:
				{
					this.VatPham_ThuocTinh_LaChan_GiaTang += 171;
					bool flag107 = Itme.FLD_LEVEL > 120;
					if (flag107)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 70;
					}
					bool flag108 = Itme.FLD_LEVEL > 130;
					if (flag108)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 64;
					}
					break;
				}
				case 13:
				{
					this.VatPham_ThuocTinh_LaChan_GiaTang += 251;
					bool flag109 = Itme.FLD_LEVEL > 120;
					if (flag109)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 98;
					}
					bool flag110 = Itme.FLD_LEVEL > 130;
					if (flag110)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 94;
					}
					break;
				}
				case 14:
				{
					this.VatPham_ThuocTinh_LaChan_GiaTang += 356;
					bool flag111 = Itme.FLD_LEVEL > 120;
					if (flag111)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 131;
					}
					bool flag112 = Itme.FLD_LEVEL > 130;
					if (flag112)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 124;
					}
					break;
				}
				case 15:
				{
					this.VatPham_ThuocTinh_LaChan_GiaTang += 486;
					bool flag113 = Itme.FLD_LEVEL > 120;
					if (flag113)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 169;
					}
					bool flag114 = Itme.FLD_LEVEL > 130;
					if (flag114)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 159;
					}
					break;
				}
				case 16:
				{
					this.VatPham_ThuocTinh_LaChan_GiaTang += 486;
					bool flag115 = Itme.FLD_LEVEL > 120;
					if (flag115)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 169;
					}
					bool flag116 = Itme.FLD_LEVEL > 130;
					if (flag116)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 159;
					}
					break;
				}
				case 17:
				{
					this.VatPham_ThuocTinh_LaChan_GiaTang += 486;
					bool flag117 = Itme.FLD_LEVEL > 120;
					if (flag117)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 169;
					}
					bool flag118 = Itme.FLD_LEVEL > 130;
					if (flag118)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 159;
					}
					break;
				}
				case 18:
				{
					this.VatPham_ThuocTinh_LaChan_GiaTang += 486;
					bool flag119 = Itme.FLD_LEVEL > 120;
					if (flag119)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 169;
					}
					bool flag120 = Itme.FLD_LEVEL > 130;
					if (flag120)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 159;
					}
					break;
				}
				case 19:
				{
					this.VatPham_ThuocTinh_LaChan_GiaTang += 486;
					bool flag121 = Itme.FLD_LEVEL > 120;
					if (flag121)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 169;
					}
					bool flag122 = Itme.FLD_LEVEL > 130;
					if (flag122)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 159;
					}
					break;
				}
				case 20:
				{
					this.VatPham_ThuocTinh_LaChan_GiaTang += 486;
					bool flag123 = Itme.FLD_LEVEL > 120;
					if (flag123)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 169;
					}
					bool flag124 = Itme.FLD_LEVEL > 130;
					if (flag124)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 159;
					}
					break;
				}
				case 21:
				{
					this.VatPham_ThuocTinh_LaChan_GiaTang += 486;
					bool flag125 = Itme.FLD_LEVEL > 120;
					if (flag125)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 169;
					}
					bool flag126 = Itme.FLD_LEVEL > 130;
					if (flag126)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 159;
					}
					break;
				}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06001B42 RID: 6978 RVA: 0x0020B4AC File Offset: 0x002096AC
		private void DatDuocGiap_DY_ThuocTinh(ItmeClass Itme)
		{
			try
			{
				switch (this.VatPham_ThuocTinh_Manh)
				{
				case 1:
				{
					int num = this.Vat_Pham_Luc_Phong_Ngu;
					this.Vat_Pham_Luc_Phong_Ngu = num + 1;
					num = this.Vat_Pham_Luc_Phong_NguNew;
					this.Vat_Pham_Luc_Phong_NguNew = num + 1;
					break;
				}
				case 2:
					this.Vat_Pham_Luc_Phong_Ngu += 3;
					this.Vat_Pham_Luc_Phong_NguNew += 3;
					break;
				case 3:
					this.Vat_Pham_Luc_Phong_Ngu += 4;
					this.Vat_Pham_Luc_Phong_NguNew += 4;
					break;
				case 4:
					this.Vat_Pham_Luc_Phong_Ngu += 6;
					this.Vat_Pham_Luc_Phong_NguNew += 6;
					break;
				case 5:
					this.Vat_Pham_Luc_Phong_Ngu += 7;
					this.Vat_Pham_Luc_Phong_NguNew += 7;
					break;
				case 6:
				{
					bool flag = Itme.FLD_LEVEL >= 65;
					if (flag)
					{
						this.Vat_Pham_Luc_Phong_Ngu += 9;
						this.Vat_Pham_Luc_Phong_NguNew += 9;
						this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 40;
					}
					else
					{
						this.Vat_Pham_Luc_Phong_Ngu += 9;
						this.Vat_Pham_Luc_Phong_NguNew += 9;
						this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 30;
					}
					break;
				}
				case 7:
				{
					bool flag2 = Itme.FLD_LEVEL >= 65;
					if (flag2)
					{
						bool flag3 = Itme.FLD_LEVEL >= 135;
						if (flag3)
						{
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 35;
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 35;
						}
						this.Vat_Pham_Luc_Phong_Ngu += 11;
						this.Vat_Pham_Luc_Phong_NguNew += 11;
						this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 80;
					}
					else
					{
						this.Vat_Pham_Luc_Phong_Ngu += 10;
						this.Vat_Pham_Luc_Phong_NguNew += 10;
						this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 60;
					}
					break;
				}
				case 8:
				{
					bool flag4 = Itme.FLD_LEVEL >= 65;
					if (flag4)
					{
						bool flag5 = Itme.FLD_LEVEL >= 135;
						if (flag5)
						{
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 35;
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 35;
						}
						this.Vat_Pham_Luc_Phong_Ngu += 14;
						this.Vat_Pham_Luc_Phong_NguNew += 14;
						this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 140;
					}
					else
					{
						this.Vat_Pham_Luc_Phong_Ngu += 12;
						this.Vat_Pham_Luc_Phong_NguNew += 12;
						this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 110;
					}
					break;
				}
				case 9:
				{
					bool flag6 = Itme.FLD_LEVEL >= 65;
					if (flag6)
					{
						bool flag7 = Itme.FLD_LEVEL >= 135;
						if (flag7)
						{
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 35;
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 35;
						}
						this.Vat_Pham_Luc_Phong_Ngu += 19;
						this.Vat_Pham_Luc_Phong_NguNew += 19;
						this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 200;
					}
					else
					{
						this.Vat_Pham_Luc_Phong_Ngu += 15;
						this.Vat_Pham_Luc_Phong_NguNew += 15;
						this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 160;
					}
					break;
				}
				case 10:
				{
					int fld_LEVEL = Itme.FLD_LEVEL;
					bool flag8 = Itme.FLD_LEVEL >= 65;
					if (flag8)
					{
						bool flag9 = Itme.FLD_LEVEL >= 135;
						if (flag9)
						{
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 93;
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 93;
						}
						this.Vat_Pham_Luc_Phong_Ngu += 26;
						this.Vat_Pham_Luc_Phong_NguNew += 26;
						this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 300;
					}
					else
					{
						this.Vat_Pham_Luc_Phong_Ngu += 21;
						this.Vat_Pham_Luc_Phong_NguNew += 21;
						this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 250;
					}
					break;
				}
				case 11:
				{
					this.Vat_Pham_Luc_Phong_Ngu += 34;
					this.Vat_Pham_Luc_Phong_NguNew += 34;
					this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 300;
					bool flag10 = Itme.FLD_LEVEL >= 135;
					if (flag10)
					{
						this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 121;
						this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 121;
					}
					break;
				}
				case 12:
				{
					this.Vat_Pham_Luc_Phong_Ngu += 41;
					this.Vat_Pham_Luc_Phong_NguNew += 41;
					this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 300;
					bool flag11 = Itme.FLD_LEVEL >= 135;
					if (flag11)
					{
						this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 149;
						this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 149;
					}
					break;
				}
				case 13:
				{
					this.Vat_Pham_Luc_Phong_Ngu += 49;
					this.Vat_Pham_Luc_Phong_NguNew += 49;
					this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 560;
					bool flag12 = Itme.FLD_LEVEL >= 135;
					if (flag12)
					{
						this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 177;
						this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 177;
					}
					break;
				}
				case 14:
				{
					this.Vat_Pham_Luc_Phong_Ngu += 59;
					this.Vat_Pham_Luc_Phong_NguNew += 59;
					this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 560;
					bool flag13 = Itme.FLD_LEVEL >= 135;
					if (flag13)
					{
						this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 205;
						this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 205;
					}
					break;
				}
				case 15:
				{
					this.Vat_Pham_Luc_Phong_Ngu += 69;
					this.Vat_Pham_Luc_Phong_NguNew += 69;
					this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 560;
					bool flag14 = Itme.FLD_LEVEL >= 135;
					if (flag14)
					{
						this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 233;
						this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 233;
					}
					break;
				}
				case 16:
				{
					this.Vat_Pham_Luc_Phong_Ngu += 69;
					this.Vat_Pham_Luc_Phong_NguNew += 69;
					this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 560;
					bool flag15 = Itme.FLD_LEVEL >= 135;
					if (flag15)
					{
						this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 233;
						this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 233;
					}
					break;
				}
				case 17:
				{
					this.Vat_Pham_Luc_Phong_Ngu += 69;
					this.Vat_Pham_Luc_Phong_NguNew += 69;
					this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 560;
					bool flag16 = Itme.FLD_LEVEL >= 135;
					if (flag16)
					{
						this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 233;
						this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 233;
					}
					break;
				}
				case 18:
				{
					this.Vat_Pham_Luc_Phong_Ngu += 69;
					this.Vat_Pham_Luc_Phong_NguNew += 69;
					this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 560;
					bool flag17 = Itme.FLD_LEVEL >= 135;
					if (flag17)
					{
						this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 233;
						this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 233;
					}
					break;
				}
				case 19:
				{
					this.Vat_Pham_Luc_Phong_Ngu += 69;
					this.Vat_Pham_Luc_Phong_NguNew += 69;
					this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 560;
					bool flag18 = Itme.FLD_LEVEL >= 135;
					if (flag18)
					{
						this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 233;
						this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 233;
					}
					break;
				}
				case 20:
				{
					this.Vat_Pham_Luc_Phong_Ngu += 69;
					this.Vat_Pham_Luc_Phong_NguNew += 69;
					this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 560;
					bool flag19 = Itme.FLD_LEVEL >= 135;
					if (flag19)
					{
						this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 233;
						this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 233;
					}
					break;
				}
				case 21:
				{
					this.Vat_Pham_Luc_Phong_Ngu += 69;
					this.Vat_Pham_Luc_Phong_NguNew += 69;
					this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 560;
					bool flag20 = Itme.FLD_LEVEL >= 135;
					if (flag20)
					{
						this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 233;
						this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 233;
					}
					break;
				}
				}
				int num2 = 0;
				bool flag21 = Itme.FLD_LEVEL <= 25;
				if (flag21)
				{
					num2 = 1;
				}
				else
				{
					bool flag22 = Itme.FLD_LEVEL <= 75;
					if (flag22)
					{
						num2 = 4;
					}
					else
					{
						bool flag23 = Itme.FLD_LEVEL <= 95;
						if (flag23)
						{
							num2 = 5;
						}
						else
						{
							bool flag24 = Itme.FLD_LEVEL <= 105;
							if (flag24)
							{
								num2 = 7;
							}
							else
							{
								bool flag25 = Itme.FLD_LEVEL <= 118;
								if (flag25)
								{
									num2 = 9;
								}
								else
								{
									bool flag26 = Itme.FLD_LEVEL <= 125;
									if (flag26)
									{
										num2 = 10;
									}
									else
									{
										bool flag27 = Itme.FLD_LEVEL <= 135;
										if (flag27)
										{
											num2 = 12;
										}
										else
										{
											bool flag28 = Itme.FLD_LEVEL <= 145;
											if (flag28)
											{
												num2 = 17;
											}
										}
									}
								}
							}
						}
					}
				}
				this.VatPham_ThuocTinh_LaChan_GiaTang += num2 * this.VatPham_ThuocTinh_Manh;
				switch (this.VatPham_ThuocTinh_Manh)
				{
				case 6:
				{
					int num = this.VatPham_ThuocTinh_LaChan_GiaTang;
					this.VatPham_ThuocTinh_LaChan_GiaTang = num + 1;
					bool flag29 = Itme.FLD_LEVEL > 75;
					if (flag29)
					{
						num = this.VatPham_ThuocTinh_LaChan_GiaTang;
						this.VatPham_ThuocTinh_LaChan_GiaTang = num + 1;
					}
					bool flag30 = Itme.FLD_LEVEL > 125;
					if (flag30)
					{
						num = this.VatPham_ThuocTinh_LaChan_GiaTang;
						this.VatPham_ThuocTinh_LaChan_GiaTang = num + 1;
					}
					bool flag31 = Itme.FLD_LEVEL > 135;
					if (flag31)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 2;
					}
					break;
				}
				case 7:
				{
					this.VatPham_ThuocTinh_LaChan_GiaTang += 2;
					bool flag32 = Itme.FLD_LEVEL > 25;
					if (flag32)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 2;
					}
					bool flag33 = Itme.FLD_LEVEL > 75;
					if (flag33)
					{
						int num = this.VatPham_ThuocTinh_LaChan_GiaTang;
						this.VatPham_ThuocTinh_LaChan_GiaTang = num + 1;
					}
					bool flag34 = Itme.FLD_LEVEL > 95;
					if (flag34)
					{
						int num = this.VatPham_ThuocTinh_LaChan_GiaTang;
						this.VatPham_ThuocTinh_LaChan_GiaTang = num + 1;
					}
					bool flag35 = Itme.FLD_LEVEL > 105;
					if (flag35)
					{
						int num = this.VatPham_ThuocTinh_LaChan_GiaTang;
						this.VatPham_ThuocTinh_LaChan_GiaTang = num + 1;
					}
					bool flag36 = Itme.FLD_LEVEL > 118;
					if (flag36)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 2;
					}
					bool flag37 = Itme.FLD_LEVEL > 125;
					if (flag37)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 2;
					}
					bool flag38 = Itme.FLD_LEVEL > 135;
					if (flag38)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 4;
					}
					break;
				}
				case 8:
				{
					this.VatPham_ThuocTinh_LaChan_GiaTang += 4;
					bool flag39 = Itme.FLD_LEVEL > 25;
					if (flag39)
					{
						int num = this.VatPham_ThuocTinh_LaChan_GiaTang;
						this.VatPham_ThuocTinh_LaChan_GiaTang = num + 1;
					}
					bool flag40 = Itme.FLD_LEVEL > 55;
					if (flag40)
					{
						int num = this.VatPham_ThuocTinh_LaChan_GiaTang;
						this.VatPham_ThuocTinh_LaChan_GiaTang = num + 1;
					}
					bool flag41 = Itme.FLD_LEVEL > 75;
					if (flag41)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 2;
					}
					bool flag42 = Itme.FLD_LEVEL > 95;
					if (flag42)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 3;
					}
					bool flag43 = Itme.FLD_LEVEL > 105;
					if (flag43)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 4;
					}
					bool flag44 = Itme.FLD_LEVEL > 118;
					if (flag44)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 5;
					}
					bool flag45 = Itme.FLD_LEVEL > 125;
					if (flag45)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 8;
					}
					bool flag46 = Itme.FLD_LEVEL > 135;
					if (flag46)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 4;
					}
					break;
				}
				case 9:
				{
					this.VatPham_ThuocTinh_LaChan_GiaTang += 6;
					bool flag47 = Itme.FLD_LEVEL > 25;
					if (flag47)
					{
						int num = this.VatPham_ThuocTinh_LaChan_GiaTang;
						this.VatPham_ThuocTinh_LaChan_GiaTang = num + 1;
					}
					bool flag48 = Itme.FLD_LEVEL > 55;
					if (flag48)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 5;
					}
					bool flag49 = Itme.FLD_LEVEL > 75;
					if (flag49)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 4;
					}
					bool flag50 = Itme.FLD_LEVEL > 95;
					if (flag50)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 6;
					}
					bool flag51 = Itme.FLD_LEVEL > 105;
					if (flag51)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 7;
					}
					bool flag52 = Itme.FLD_LEVEL > 118;
					if (flag52)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 12;
					}
					bool flag53 = Itme.FLD_LEVEL > 125;
					if (flag53)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 16;
					}
					bool flag54 = Itme.FLD_LEVEL > 135;
					if (flag54)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 4;
					}
					break;
				}
				case 10:
				{
					this.VatPham_ThuocTinh_LaChan_GiaTang += 10;
					bool flag55 = Itme.FLD_LEVEL > 25;
					if (flag55)
					{
						int num = this.VatPham_ThuocTinh_LaChan_GiaTang;
						this.VatPham_ThuocTinh_LaChan_GiaTang = num - 1;
					}
					bool flag56 = Itme.FLD_LEVEL > 55;
					if (flag56)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 11;
					}
					bool flag57 = Itme.FLD_LEVEL > 75;
					if (flag57)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 6;
					}
					bool flag58 = Itme.FLD_LEVEL > 95;
					if (flag58)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 9;
					}
					bool flag59 = Itme.FLD_LEVEL > 105;
					if (flag59)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 15;
					}
					bool flag60 = Itme.FLD_LEVEL > 118;
					if (flag60)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 21;
					}
					bool flag61 = Itme.FLD_LEVEL > 125;
					if (flag61)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 29;
					}
					bool flag62 = Itme.FLD_LEVEL > 135;
					if (flag62)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 24;
					}
					break;
				}
				case 11:
				{
					this.VatPham_ThuocTinh_LaChan_GiaTang += 158;
					bool flag63 = Itme.FLD_LEVEL > 135;
					if (flag63)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 49;
					}
					break;
				}
				case 12:
				{
					this.VatPham_ThuocTinh_LaChan_GiaTang += 241;
					bool flag64 = Itme.FLD_LEVEL > 135;
					if (flag64)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 64;
					}
					break;
				}
				case 13:
				{
					this.VatPham_ThuocTinh_LaChan_GiaTang += 349;
					bool flag65 = Itme.FLD_LEVEL > 135;
					if (flag65)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 94;
					}
					break;
				}
				case 14:
				{
					this.VatPham_ThuocTinh_LaChan_GiaTang += 487;
					bool flag66 = Itme.FLD_LEVEL > 135;
					if (flag66)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 124;
					}
					break;
				}
				case 15:
				{
					this.VatPham_ThuocTinh_LaChan_GiaTang += 655;
					bool flag67 = Itme.FLD_LEVEL > 135;
					if (flag67)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 159;
					}
					break;
				}
				case 16:
				{
					this.VatPham_ThuocTinh_LaChan_GiaTang += 655;
					bool flag68 = Itme.FLD_LEVEL > 135;
					if (flag68)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 159;
					}
					break;
				}
				case 17:
				{
					this.VatPham_ThuocTinh_LaChan_GiaTang += 655;
					bool flag69 = Itme.FLD_LEVEL > 135;
					if (flag69)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 159;
					}
					break;
				}
				case 18:
				{
					this.VatPham_ThuocTinh_LaChan_GiaTang += 655;
					bool flag70 = Itme.FLD_LEVEL > 135;
					if (flag70)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 159;
					}
					break;
				}
				case 19:
				{
					this.VatPham_ThuocTinh_LaChan_GiaTang += 655;
					bool flag71 = Itme.FLD_LEVEL > 135;
					if (flag71)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 159;
					}
					break;
				}
				case 20:
				{
					this.VatPham_ThuocTinh_LaChan_GiaTang += 655;
					bool flag72 = Itme.FLD_LEVEL > 135;
					if (flag72)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 159;
					}
					break;
				}
				case 21:
				{
					this.VatPham_ThuocTinh_LaChan_GiaTang += 655;
					bool flag73 = Itme.FLD_LEVEL > 135;
					if (flag73)
					{
						this.VatPham_ThuocTinh_LaChan_GiaTang += 159;
					}
					break;
				}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06001B43 RID: 6979 RVA: 0x0020C758 File Offset: 0x0020A958
		private void DatDuocYPhucThuocTinh(ItmeClass Itme)
		{
			try
			{
				bool flag = Itme.FLD_RESIDE1 == 11;
				if (flag)
				{
					switch (this.VatPham_ThuocTinh_Manh)
					{
					case 1:
					{
						bool flag2 = Itme.FLD_LEVEL < 60;
						if (flag2)
						{
							int num = this.Vat_Pham_Luc_Phong_Ngu;
							this.Vat_Pham_Luc_Phong_Ngu = num + 1;
							num = this.Vat_Pham_Luc_Phong_NguNew;
							this.Vat_Pham_Luc_Phong_NguNew = num + 1;
						}
						else
						{
							this.Vat_Pham_Luc_Phong_Ngu += 2;
							this.Vat_Pham_Luc_Phong_NguNew += 2;
							bool flag3 = Itme.FLD_CHAN == 1;
							if (flag3)
							{
								int num = this.Vat_Pham_Luc_Phong_Ngu;
								this.Vat_Pham_Luc_Phong_Ngu = num + 1;
								num = this.Vat_Pham_Luc_Phong_NguNew;
								this.Vat_Pham_Luc_Phong_NguNew = num + 1;
							}
						}
						break;
					}
					case 2:
					{
						bool flag4 = Itme.FLD_LEVEL < 60;
						if (flag4)
						{
							this.Vat_Pham_Luc_Phong_Ngu += 4;
							this.Vat_Pham_Luc_Phong_NguNew += 4;
						}
						else
						{
							this.Vat_Pham_Luc_Phong_Ngu += 6;
							this.Vat_Pham_Luc_Phong_NguNew += 6;
							bool flag5 = Itme.FLD_CHAN == 1;
							if (flag5)
							{
								this.Vat_Pham_Luc_Phong_Ngu += 2;
								this.Vat_Pham_Luc_Phong_NguNew += 2;
							}
						}
						break;
					}
					case 3:
					{
						bool flag6 = Itme.FLD_LEVEL < 60;
						if (flag6)
						{
							this.Vat_Pham_Luc_Phong_Ngu += 9;
							this.Vat_Pham_Luc_Phong_NguNew += 9;
						}
						else
						{
							this.Vat_Pham_Luc_Phong_Ngu += 12;
							this.Vat_Pham_Luc_Phong_NguNew += 12;
							bool flag7 = Itme.FLD_CHAN == 1;
							if (flag7)
							{
								this.Vat_Pham_Luc_Phong_Ngu += 3;
								this.Vat_Pham_Luc_Phong_NguNew += 3;
							}
						}
						break;
					}
					case 4:
					{
						bool flag8 = Itme.FLD_LEVEL < 60;
						if (flag8)
						{
							this.Vat_Pham_Luc_Phong_Ngu += 15;
							this.Vat_Pham_Luc_Phong_NguNew += 15;
						}
						else
						{
							this.Vat_Pham_Luc_Phong_Ngu += 20;
							this.Vat_Pham_Luc_Phong_NguNew += 20;
							bool flag9 = Itme.FLD_CHAN == 1;
							if (flag9)
							{
								this.Vat_Pham_Luc_Phong_Ngu += 4;
								this.Vat_Pham_Luc_Phong_NguNew += 4;
							}
						}
						break;
					}
					case 5:
					{
						bool flag10 = Itme.FLD_LEVEL < 60;
						if (flag10)
						{
							this.Vat_Pham_Luc_Phong_Ngu += 22;
							this.Vat_Pham_Luc_Phong_NguNew += 22;
						}
						else
						{
							this.Vat_Pham_Luc_Phong_Ngu += 30;
							this.Vat_Pham_Luc_Phong_NguNew += 30;
							bool flag11 = Itme.FLD_CHAN == 1;
							if (flag11)
							{
								this.Vat_Pham_Luc_Phong_Ngu += 5;
								this.Vat_Pham_Luc_Phong_NguNew += 5;
							}
						}
						break;
					}
					case 6:
					{
						bool flag12 = Itme.FLD_LEVEL < 60;
						if (flag12)
						{
							this.Vat_Pham_Luc_Phong_Ngu += 31;
							this.Vat_Pham_Luc_Phong_NguNew += 31;
							this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += (this.VatPham_ThuocTinh_Manh - 5) * 5;
						}
						else
						{
							this.Vat_Pham_Luc_Phong_Ngu += 42;
							this.Vat_Pham_Luc_Phong_NguNew += 42;
							bool flag13 = Itme.FLD_CHAN == 1;
							if (flag13)
							{
								this.Vat_Pham_Luc_Phong_Ngu += 7;
								this.Vat_Pham_Luc_Phong_NguNew += 7;
							}
							this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += (this.VatPham_ThuocTinh_Manh - 5) * 5;
						}
						break;
					}
					case 7:
					{
						bool flag14 = Itme.FLD_LEVEL < 60;
						if (flag14)
						{
							this.Vat_Pham_Luc_Phong_Ngu += 42;
							this.Vat_Pham_Luc_Phong_NguNew += 42;
							this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += (this.VatPham_ThuocTinh_Manh - 5) * 5;
						}
						else
						{
							this.Vat_Pham_Luc_Phong_Ngu += 56;
							this.Vat_Pham_Luc_Phong_NguNew += 56;
							bool flag15 = Itme.FLD_LEVEL == 140;
							if (flag15)
							{
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 70;
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 70;
							}
							else
							{
								bool flag16 = Itme.FLD_LEVEL == 150;
								if (flag16)
								{
									this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 84;
									this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 84;
								}
							}
							bool flag17 = Itme.FLD_CHAN == 1;
							if (flag17)
							{
								bool flag18 = Itme.FLD_LEVEL >= 140;
								if (flag18)
								{
									this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 14;
									this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 14;
								}
								this.Vat_Pham_Luc_Phong_Ngu += 9;
								this.Vat_Pham_Luc_Phong_NguNew += 9;
							}
							this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += (this.VatPham_ThuocTinh_Manh - 5) * 5;
						}
						break;
					}
					case 8:
					{
						bool flag19 = Itme.FLD_LEVEL < 60;
						if (flag19)
						{
							this.Vat_Pham_Luc_Phong_Ngu += 54;
							this.Vat_Pham_Luc_Phong_NguNew += 54;
							this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += (this.VatPham_ThuocTinh_Manh - 5) * 5;
						}
						else
						{
							this.Vat_Pham_Luc_Phong_Ngu += 72;
							this.Vat_Pham_Luc_Phong_NguNew += 72;
							bool flag20 = Itme.FLD_LEVEL == 140;
							if (flag20)
							{
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 70;
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 70;
							}
							else
							{
								bool flag21 = Itme.FLD_LEVEL == 150;
								if (flag21)
								{
									this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 84;
									this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 84;
								}
							}
							bool flag22 = Itme.FLD_CHAN == 1;
							if (flag22)
							{
								bool flag23 = Itme.FLD_LEVEL >= 140;
								if (flag23)
								{
									this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 14;
									this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 14;
								}
								this.Vat_Pham_Luc_Phong_Ngu += 11;
								this.Vat_Pham_Luc_Phong_NguNew += 11;
							}
							this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += (this.VatPham_ThuocTinh_Manh - 5) * 5;
						}
						break;
					}
					case 9:
					{
						bool flag24 = Itme.FLD_LEVEL < 60;
						if (flag24)
						{
							this.Vat_Pham_Luc_Phong_Ngu += 67;
							this.Vat_Pham_Luc_Phong_NguNew += 67;
							this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += (this.VatPham_ThuocTinh_Manh - 5) * 5;
						}
						else
						{
							this.Vat_Pham_Luc_Phong_Ngu += 90;
							this.Vat_Pham_Luc_Phong_NguNew += 90;
							bool flag25 = Itme.FLD_LEVEL == 140;
							if (flag25)
							{
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 70;
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 70;
							}
							else
							{
								bool flag26 = Itme.FLD_LEVEL == 150;
								if (flag26)
								{
									this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 84;
									this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 84;
								}
							}
							bool flag27 = Itme.FLD_CHAN == 1;
							if (flag27)
							{
								bool flag28 = Itme.FLD_LEVEL >= 140;
								if (flag28)
								{
									this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 14;
									this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 14;
								}
								this.Vat_Pham_Luc_Phong_Ngu += 13;
								this.Vat_Pham_Luc_Phong_NguNew += 13;
								this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 5;
							}
							this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += (this.VatPham_ThuocTinh_Manh - 5) * 5;
						}
						break;
					}
					case 10:
					{
						bool flag29 = Itme.FLD_LEVEL < 60;
						if (flag29)
						{
							this.Vat_Pham_Luc_Phong_Ngu += 82;
							this.Vat_Pham_Luc_Phong_NguNew += 82;
							this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 5 + (this.VatPham_ThuocTinh_Manh - 5) * 5;
						}
						else
						{
							this.Vat_Pham_Luc_Phong_Ngu += 115;
							this.Vat_Pham_Luc_Phong_NguNew += 115;
							bool flag30 = Itme.FLD_LEVEL == 140;
							if (flag30)
							{
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 143;
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 143;
							}
							else
							{
								bool flag31 = Itme.FLD_LEVEL == 150;
								if (flag31)
								{
									this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 163;
									this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 163;
								}
							}
							bool flag32 = Itme.FLD_CHAN == 1;
							if (flag32)
							{
								bool flag33 = Itme.FLD_LEVEL >= 140;
								if (flag33)
								{
									this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 20;
									this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 20;
								}
								this.Vat_Pham_Luc_Phong_Ngu += 15;
								this.Vat_Pham_Luc_Phong_NguNew += 15;
								this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 10;
							}
							this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 5 + (this.VatPham_ThuocTinh_Manh - 5) * 5;
						}
						break;
					}
					case 11:
					{
						this.Vat_Pham_Luc_Phong_Ngu += 132;
						this.Vat_Pham_Luc_Phong_NguNew += 132;
						bool flag34 = Itme.FLD_LEVEL == 140;
						if (flag34)
						{
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 176;
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 76;
						}
						else
						{
							bool flag35 = Itme.FLD_LEVEL == 150;
							if (flag35)
							{
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 198;
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 198;
							}
						}
						bool flag36 = Itme.FLD_CHAN == 1;
						if (flag36)
						{
							bool flag37 = Itme.FLD_LEVEL >= 140;
							if (flag37)
							{
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 22;
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 22;
							}
							this.Vat_Pham_Luc_Phong_Ngu += 17;
							this.Vat_Pham_Luc_Phong_NguNew += 17;
							this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 10;
						}
						this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 10 + (this.VatPham_ThuocTinh_Manh - 5) * 5;
						break;
					}
					case 12:
					{
						this.Vat_Pham_Luc_Phong_Ngu += 157;
						this.Vat_Pham_Luc_Phong_NguNew += 157;
						bool flag38 = Itme.FLD_LEVEL == 140;
						if (flag38)
						{
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 209;
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 209;
						}
						else
						{
							bool flag39 = Itme.FLD_LEVEL == 150;
							if (flag39)
							{
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 233;
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 233;
							}
						}
						bool flag40 = Itme.FLD_CHAN == 1;
						if (flag40)
						{
							bool flag41 = Itme.FLD_LEVEL >= 140;
							if (flag41)
							{
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 24;
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 24;
							}
							this.Vat_Pham_Luc_Phong_Ngu += 18;
							this.Vat_Pham_Luc_Phong_NguNew += 18;
							this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 10;
						}
						this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 15 + (this.VatPham_ThuocTinh_Manh - 5) * 5;
						break;
					}
					case 13:
					{
						this.Vat_Pham_Luc_Phong_Ngu += 182;
						this.Vat_Pham_Luc_Phong_NguNew += 182;
						bool flag42 = Itme.FLD_LEVEL == 140;
						if (flag42)
						{
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 242;
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 242;
						}
						else
						{
							bool flag43 = Itme.FLD_LEVEL == 150;
							if (flag43)
							{
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 268;
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 268;
							}
						}
						bool flag44 = Itme.FLD_CHAN == 1;
						if (flag44)
						{
							bool flag45 = Itme.FLD_LEVEL >= 140;
							if (flag45)
							{
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 26;
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 26;
							}
							this.Vat_Pham_Luc_Phong_Ngu += 22;
							this.Vat_Pham_Luc_Phong_NguNew += 22;
							this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 10;
						}
						this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 20 + (this.VatPham_ThuocTinh_Manh - 5) * 5;
						this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 260;
						break;
					}
					case 14:
					{
						this.Vat_Pham_Luc_Phong_Ngu += 207;
						this.Vat_Pham_Luc_Phong_NguNew += 207;
						bool flag46 = Itme.FLD_LEVEL == 140;
						if (flag46)
						{
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 275;
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 275;
						}
						else
						{
							bool flag47 = Itme.FLD_LEVEL == 150;
							if (flag47)
							{
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 303;
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 303;
							}
						}
						bool flag48 = Itme.FLD_CHAN == 1;
						if (flag48)
						{
							bool flag49 = Itme.FLD_LEVEL >= 140;
							if (flag49)
							{
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 28;
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 28;
							}
							this.Vat_Pham_Luc_Phong_Ngu += 26;
							this.Vat_Pham_Luc_Phong_NguNew += 26;
							this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 10;
						}
						this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 25 + (this.VatPham_ThuocTinh_Manh - 5) * 5;
						this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 260;
						break;
					}
					case 15:
					{
						this.Vat_Pham_Luc_Phong_Ngu += 232;
						this.Vat_Pham_Luc_Phong_NguNew += 232;
						bool flag50 = Itme.FLD_LEVEL == 140;
						if (flag50)
						{
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 308;
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 308;
						}
						else
						{
							bool flag51 = Itme.FLD_LEVEL == 150;
							if (flag51)
							{
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 338;
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 338;
							}
						}
						bool flag52 = Itme.FLD_CHAN == 1;
						if (flag52)
						{
							bool flag53 = Itme.FLD_LEVEL >= 140;
							if (flag53)
							{
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 30;
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 30;
							}
							this.Vat_Pham_Luc_Phong_Ngu += 30;
							this.Vat_Pham_Luc_Phong_NguNew += 30;
							this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 10;
						}
						this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 30 + (this.VatPham_ThuocTinh_Manh - 5) * 5;
						this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 260;
						break;
					}
					case 16:
					{
						this.Vat_Pham_Luc_Phong_Ngu += 232;
						this.Vat_Pham_Luc_Phong_NguNew += 232;
						bool flag54 = Itme.FLD_LEVEL == 140;
						if (flag54)
						{
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 308;
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 308;
						}
						else
						{
							bool flag55 = Itme.FLD_LEVEL == 150;
							if (flag55)
							{
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 338;
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 338;
							}
						}
						bool flag56 = Itme.FLD_CHAN == 1;
						if (flag56)
						{
							bool flag57 = Itme.FLD_LEVEL >= 140;
							if (flag57)
							{
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 30;
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 30;
							}
							this.Vat_Pham_Luc_Phong_Ngu += 30;
							this.Vat_Pham_Luc_Phong_NguNew += 30;
							this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 10;
						}
						this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 30 + (this.VatPham_ThuocTinh_Manh - 5) * 5;
						this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 260;
						break;
					}
					case 17:
					{
						this.Vat_Pham_Luc_Phong_Ngu += 232;
						this.Vat_Pham_Luc_Phong_NguNew += 232;
						bool flag58 = Itme.FLD_LEVEL == 140;
						if (flag58)
						{
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 308;
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 308;
						}
						else
						{
							bool flag59 = Itme.FLD_LEVEL == 150;
							if (flag59)
							{
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 338;
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 338;
							}
						}
						bool flag60 = Itme.FLD_CHAN == 1;
						if (flag60)
						{
							bool flag61 = Itme.FLD_LEVEL >= 140;
							if (flag61)
							{
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 30;
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 30;
							}
							this.Vat_Pham_Luc_Phong_Ngu += 30;
							this.Vat_Pham_Luc_Phong_NguNew += 30;
							this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 10;
						}
						this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 30 + (this.VatPham_ThuocTinh_Manh - 5) * 5;
						this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 260;
						break;
					}
					case 18:
					{
						this.Vat_Pham_Luc_Phong_Ngu += 232;
						this.Vat_Pham_Luc_Phong_NguNew += 232;
						bool flag62 = Itme.FLD_LEVEL == 140;
						if (flag62)
						{
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 308;
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 308;
						}
						else
						{
							bool flag63 = Itme.FLD_LEVEL == 150;
							if (flag63)
							{
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 338;
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 338;
							}
						}
						bool flag64 = Itme.FLD_CHAN == 1;
						if (flag64)
						{
							bool flag65 = Itme.FLD_LEVEL >= 140;
							if (flag65)
							{
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 30;
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 30;
							}
							this.Vat_Pham_Luc_Phong_Ngu += 30;
							this.Vat_Pham_Luc_Phong_NguNew += 30;
							this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 10;
						}
						this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 30 + (this.VatPham_ThuocTinh_Manh - 5) * 5;
						this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 260;
						break;
					}
					case 19:
					{
						this.Vat_Pham_Luc_Phong_Ngu += 232;
						this.Vat_Pham_Luc_Phong_NguNew += 232;
						bool flag66 = Itme.FLD_LEVEL == 140;
						if (flag66)
						{
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 308;
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 308;
						}
						else
						{
							bool flag67 = Itme.FLD_LEVEL == 150;
							if (flag67)
							{
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 338;
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 338;
							}
						}
						bool flag68 = Itme.FLD_CHAN == 1;
						if (flag68)
						{
							bool flag69 = Itme.FLD_LEVEL >= 140;
							if (flag69)
							{
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 30;
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 30;
							}
							this.Vat_Pham_Luc_Phong_Ngu += 30;
							this.Vat_Pham_Luc_Phong_NguNew += 30;
							this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 10;
						}
						this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 30 + (this.VatPham_ThuocTinh_Manh - 5) * 5;
						this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 260;
						break;
					}
					case 20:
					{
						this.Vat_Pham_Luc_Phong_Ngu += 232;
						this.Vat_Pham_Luc_Phong_NguNew += 232;
						bool flag70 = Itme.FLD_LEVEL == 140;
						if (flag70)
						{
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 308;
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 308;
						}
						else
						{
							bool flag71 = Itme.FLD_LEVEL == 150;
							if (flag71)
							{
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 338;
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 338;
							}
						}
						bool flag72 = Itme.FLD_CHAN == 1;
						if (flag72)
						{
							bool flag73 = Itme.FLD_LEVEL >= 140;
							if (flag73)
							{
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 30;
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 30;
							}
							this.Vat_Pham_Luc_Phong_Ngu += 30;
							this.Vat_Pham_Luc_Phong_NguNew += 30;
							this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 10;
						}
						this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 30 + (this.VatPham_ThuocTinh_Manh - 5) * 5;
						this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 260;
						break;
					}
					case 21:
					{
						this.Vat_Pham_Luc_Phong_Ngu += 232;
						this.Vat_Pham_Luc_Phong_NguNew += 232;
						bool flag74 = Itme.FLD_LEVEL == 140;
						if (flag74)
						{
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 308;
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 308;
						}
						else
						{
							bool flag75 = Itme.FLD_LEVEL == 150;
							if (flag75)
							{
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 338;
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 338;
							}
						}
						bool flag76 = Itme.FLD_CHAN == 1;
						if (flag76)
						{
							bool flag77 = Itme.FLD_LEVEL >= 140;
							if (flag77)
							{
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 30;
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 30;
							}
							this.Vat_Pham_Luc_Phong_Ngu += 30;
							this.Vat_Pham_Luc_Phong_NguNew += 30;
							this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 10;
						}
						this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 30 + (this.VatPham_ThuocTinh_Manh - 5) * 5;
						this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 260;
						break;
					}
					}
				}
				else
				{
					switch (this.VatPham_ThuocTinh_Manh)
					{
					case 1:
					{
						bool flag78 = Itme.FLD_LEVEL < 60;
						if (flag78)
						{
							this.Vat_Pham_Luc_Phong_Ngu += 3;
							this.Vat_Pham_Luc_Phong_NguNew += 3;
						}
						else
						{
							this.Vat_Pham_Luc_Phong_Ngu += 4;
							this.Vat_Pham_Luc_Phong_NguNew += 4;
							bool flag79 = Itme.FLD_CHAN == 1;
							if (flag79)
							{
								this.Vat_Pham_Luc_Phong_Ngu += 2;
								this.Vat_Pham_Luc_Phong_NguNew += 2;
							}
						}
						break;
					}
					case 2:
					{
						bool flag80 = Itme.FLD_LEVEL < 60;
						if (flag80)
						{
							this.Vat_Pham_Luc_Phong_Ngu += 9;
							this.Vat_Pham_Luc_Phong_NguNew += 9;
						}
						else
						{
							this.Vat_Pham_Luc_Phong_Ngu += 12;
							this.Vat_Pham_Luc_Phong_NguNew += 12;
							bool flag81 = Itme.FLD_CHAN == 1;
							if (flag81)
							{
								this.Vat_Pham_Luc_Phong_Ngu += 4;
								this.Vat_Pham_Luc_Phong_NguNew += 4;
							}
						}
						break;
					}
					case 3:
					{
						bool flag82 = Itme.FLD_LEVEL < 60;
						if (flag82)
						{
							this.Vat_Pham_Luc_Phong_Ngu += 18;
							this.Vat_Pham_Luc_Phong_NguNew += 18;
						}
						else
						{
							this.Vat_Pham_Luc_Phong_Ngu += 24;
							this.Vat_Pham_Luc_Phong_NguNew += 24;
							bool flag83 = Itme.FLD_CHAN == 1;
							if (flag83)
							{
								this.Vat_Pham_Luc_Phong_Ngu += 6;
								this.Vat_Pham_Luc_Phong_NguNew += 6;
							}
						}
						break;
					}
					case 4:
					{
						bool flag84 = Itme.FLD_LEVEL < 60;
						if (flag84)
						{
							this.Vat_Pham_Luc_Phong_Ngu += 30;
							this.Vat_Pham_Luc_Phong_NguNew += 30;
						}
						else
						{
							this.Vat_Pham_Luc_Phong_Ngu += 40;
							this.Vat_Pham_Luc_Phong_NguNew += 40;
							bool flag85 = Itme.FLD_CHAN == 1;
							if (flag85)
							{
								this.Vat_Pham_Luc_Phong_Ngu += 8;
								this.Vat_Pham_Luc_Phong_NguNew += 8;
							}
						}
						break;
					}
					case 5:
					{
						bool flag86 = Itme.FLD_LEVEL < 60;
						if (flag86)
						{
							this.Vat_Pham_Luc_Phong_Ngu += 45;
							this.Vat_Pham_Luc_Phong_NguNew += 45;
						}
						else
						{
							this.Vat_Pham_Luc_Phong_Ngu += 60;
							this.Vat_Pham_Luc_Phong_NguNew += 60;
							bool flag87 = Itme.FLD_CHAN == 1;
							if (flag87)
							{
								this.Vat_Pham_Luc_Phong_Ngu += 10;
								this.Vat_Pham_Luc_Phong_NguNew += 10;
							}
						}
						break;
					}
					case 6:
					{
						bool flag88 = Itme.FLD_LEVEL < 60;
						if (flag88)
						{
							this.Vat_Pham_Luc_Phong_Ngu += 63;
							this.Vat_Pham_Luc_Phong_NguNew += 63;
							this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += (this.VatPham_ThuocTinh_Manh - 5) * 5;
						}
						else
						{
							this.Vat_Pham_Luc_Phong_Ngu += 84;
							this.Vat_Pham_Luc_Phong_NguNew += 84;
							bool flag89 = Itme.FLD_CHAN == 1;
							if (flag89)
							{
								this.Vat_Pham_Luc_Phong_Ngu += 14;
								this.Vat_Pham_Luc_Phong_NguNew += 14;
							}
							this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += (this.VatPham_ThuocTinh_Manh - 5) * 5;
						}
						break;
					}
					case 7:
					{
						bool flag90 = Itme.FLD_LEVEL < 60;
						if (flag90)
						{
							this.Vat_Pham_Luc_Phong_Ngu += 84;
							this.Vat_Pham_Luc_Phong_NguNew += 84;
							this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += (this.VatPham_ThuocTinh_Manh - 5) * 5;
						}
						else
						{
							this.Vat_Pham_Luc_Phong_Ngu += 112;
							this.Vat_Pham_Luc_Phong_NguNew += 112;
							bool flag91 = Itme.FLD_LEVEL == 140;
							if (flag91)
							{
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 70;
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 70;
							}
							else
							{
								bool flag92 = Itme.FLD_LEVEL == 150;
								if (flag92)
								{
									this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 84;
									this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 84;
								}
							}
							bool flag93 = Itme.FLD_CHAN == 1;
							if (flag93)
							{
								bool flag94 = Itme.FLD_LEVEL >= 140;
								if (flag94)
								{
									this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 14;
									this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 14;
								}
								this.Vat_Pham_Luc_Phong_Ngu += 18;
								this.Vat_Pham_Luc_Phong_NguNew += 18;
							}
							this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += (this.VatPham_ThuocTinh_Manh - 5) * 5;
						}
						break;
					}
					case 8:
					{
						bool flag95 = Itme.FLD_LEVEL < 60;
						if (flag95)
						{
							this.Vat_Pham_Luc_Phong_Ngu += 108;
							this.Vat_Pham_Luc_Phong_NguNew += 108;
							this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += (this.VatPham_ThuocTinh_Manh - 5) * 5;
						}
						else
						{
							this.Vat_Pham_Luc_Phong_Ngu += 144;
							this.Vat_Pham_Luc_Phong_NguNew += 144;
							bool flag96 = Itme.FLD_LEVEL == 140;
							if (flag96)
							{
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 70;
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 70;
							}
							else
							{
								bool flag97 = Itme.FLD_LEVEL == 150;
								if (flag97)
								{
									this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 84;
									this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 84;
								}
							}
							bool flag98 = Itme.FLD_CHAN == 1;
							if (flag98)
							{
								bool flag99 = Itme.FLD_LEVEL >= 140;
								if (flag99)
								{
									this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 14;
									this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 14;
								}
								this.Vat_Pham_Luc_Phong_Ngu += 22;
								this.Vat_Pham_Luc_Phong_NguNew += 22;
							}
							this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += (this.VatPham_ThuocTinh_Manh - 5) * 5;
						}
						break;
					}
					case 9:
					{
						bool flag100 = Itme.FLD_LEVEL < 60;
						if (flag100)
						{
							this.Vat_Pham_Luc_Phong_Ngu += 135;
							this.Vat_Pham_Luc_Phong_NguNew += 135;
							this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += (this.VatPham_ThuocTinh_Manh - 5) * 5;
						}
						else
						{
							this.Vat_Pham_Luc_Phong_Ngu += 180;
							this.Vat_Pham_Luc_Phong_NguNew += 180;
							bool flag101 = Itme.FLD_LEVEL == 140;
							if (flag101)
							{
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 70;
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 70;
							}
							else
							{
								bool flag102 = Itme.FLD_LEVEL == 150;
								if (flag102)
								{
									this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 84;
									this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 84;
								}
							}
							bool flag103 = Itme.FLD_CHAN == 1;
							if (flag103)
							{
								bool flag104 = Itme.FLD_LEVEL >= 140;
								if (flag104)
								{
									this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 14;
									this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 14;
								}
								this.Vat_Pham_Luc_Phong_Ngu += 26;
								this.Vat_Pham_Luc_Phong_NguNew += 26;
								this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 5;
							}
							this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += (this.VatPham_ThuocTinh_Manh - 5) * 5;
						}
						break;
					}
					case 10:
					{
						bool flag105 = Itme.FLD_LEVEL < 60;
						if (flag105)
						{
							this.Vat_Pham_Luc_Phong_Ngu += 165;
							this.Vat_Pham_Luc_Phong_NguNew += 165;
							this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 5 + (this.VatPham_ThuocTinh_Manh - 5) * 5;
						}
						else
						{
							this.Vat_Pham_Luc_Phong_Ngu += 230;
							this.Vat_Pham_Luc_Phong_NguNew += 230;
							bool flag106 = Itme.FLD_LEVEL == 140;
							if (flag106)
							{
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 143;
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 143;
							}
							else
							{
								bool flag107 = Itme.FLD_LEVEL == 150;
								if (flag107)
								{
									this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 163;
									this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 163;
								}
							}
							bool flag108 = Itme.FLD_CHAN == 1;
							if (flag108)
							{
								bool flag109 = Itme.FLD_LEVEL >= 140;
								if (flag109)
								{
									this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 20;
									this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 20;
								}
								this.Vat_Pham_Luc_Phong_Ngu += 31;
								this.Vat_Pham_Luc_Phong_NguNew += 31;
								this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 10;
							}
							this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 5 + (this.VatPham_ThuocTinh_Manh - 5) * 5;
						}
						break;
					}
					case 11:
					{
						this.Vat_Pham_Luc_Phong_Ngu += 265;
						this.Vat_Pham_Luc_Phong_NguNew += 265;
						bool flag110 = Itme.FLD_LEVEL == 140;
						if (flag110)
						{
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 176;
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 76;
						}
						else
						{
							bool flag111 = Itme.FLD_LEVEL == 150;
							if (flag111)
							{
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 198;
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 198;
							}
						}
						bool flag112 = Itme.FLD_CHAN == 1;
						if (flag112)
						{
							bool flag113 = Itme.FLD_LEVEL >= 140;
							if (flag113)
							{
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 22;
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 22;
							}
							this.Vat_Pham_Luc_Phong_Ngu += 34;
							this.Vat_Pham_Luc_Phong_NguNew += 34;
							this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 10;
						}
						this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 10 + (this.VatPham_ThuocTinh_Manh - 5) * 5;
						break;
					}
					case 12:
					{
						this.Vat_Pham_Luc_Phong_Ngu += 315;
						this.Vat_Pham_Luc_Phong_NguNew += 315;
						bool flag114 = Itme.FLD_LEVEL == 140;
						if (flag114)
						{
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 209;
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 209;
						}
						else
						{
							bool flag115 = Itme.FLD_LEVEL == 150;
							if (flag115)
							{
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 233;
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 233;
							}
						}
						bool flag116 = Itme.FLD_CHAN == 1;
						if (flag116)
						{
							bool flag117 = Itme.FLD_LEVEL >= 140;
							if (flag117)
							{
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 24;
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 24;
							}
							this.Vat_Pham_Luc_Phong_Ngu += 36;
							this.Vat_Pham_Luc_Phong_NguNew += 36;
							this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 10;
						}
						this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 15 + (this.VatPham_ThuocTinh_Manh - 5) * 5;
						break;
					}
					case 13:
					{
						this.Vat_Pham_Luc_Phong_Ngu += 365;
						this.Vat_Pham_Luc_Phong_NguNew += 365;
						bool flag118 = Itme.FLD_LEVEL == 140;
						if (flag118)
						{
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 242;
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 242;
						}
						else
						{
							bool flag119 = Itme.FLD_LEVEL == 150;
							if (flag119)
							{
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 268;
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 268;
							}
						}
						bool flag120 = Itme.FLD_CHAN == 1;
						if (flag120)
						{
							bool flag121 = Itme.FLD_LEVEL >= 140;
							if (flag121)
							{
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 26;
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 26;
							}
							this.Vat_Pham_Luc_Phong_Ngu += 44;
							this.Vat_Pham_Luc_Phong_NguNew += 44;
							this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 10;
						}
						this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 20 + (this.VatPham_ThuocTinh_Manh - 5) * 5;
						this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 260;
						break;
					}
					case 14:
					{
						this.Vat_Pham_Luc_Phong_Ngu += 415;
						this.Vat_Pham_Luc_Phong_NguNew += 415;
						bool flag122 = Itme.FLD_LEVEL == 140;
						if (flag122)
						{
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 275;
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 275;
						}
						else
						{
							bool flag123 = Itme.FLD_LEVEL == 150;
							if (flag123)
							{
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 303;
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 303;
							}
						}
						bool flag124 = Itme.FLD_CHAN == 1;
						if (flag124)
						{
							bool flag125 = Itme.FLD_LEVEL >= 140;
							if (flag125)
							{
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 28;
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 28;
							}
							this.Vat_Pham_Luc_Phong_Ngu += 52;
							this.Vat_Pham_Luc_Phong_NguNew += 52;
							this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 10;
						}
						this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 25 + (this.VatPham_ThuocTinh_Manh - 5) * 5;
						this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 260;
						break;
					}
					case 15:
					{
						this.Vat_Pham_Luc_Phong_Ngu += 465;
						this.Vat_Pham_Luc_Phong_NguNew += 465;
						bool flag126 = Itme.FLD_LEVEL == 140;
						if (flag126)
						{
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 308;
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 308;
						}
						else
						{
							bool flag127 = Itme.FLD_LEVEL == 150;
							if (flag127)
							{
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 338;
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 338;
							}
						}
						bool flag128 = Itme.FLD_CHAN == 1;
						if (flag128)
						{
							bool flag129 = Itme.FLD_LEVEL >= 140;
							if (flag129)
							{
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 30;
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 30;
							}
							this.Vat_Pham_Luc_Phong_Ngu += 60;
							this.Vat_Pham_Luc_Phong_NguNew += 60;
							this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 10;
						}
						this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 30 + (this.VatPham_ThuocTinh_Manh - 5) * 5;
						this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 260;
						break;
					}
					case 16:
					{
						this.Vat_Pham_Luc_Phong_Ngu += 465;
						this.Vat_Pham_Luc_Phong_NguNew += 465;
						bool flag130 = Itme.FLD_LEVEL == 140;
						if (flag130)
						{
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 308;
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 308;
						}
						else
						{
							bool flag131 = Itme.FLD_LEVEL == 150;
							if (flag131)
							{
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 338;
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 338;
							}
						}
						bool flag132 = Itme.FLD_CHAN == 1;
						if (flag132)
						{
							bool flag133 = Itme.FLD_LEVEL >= 140;
							if (flag133)
							{
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 30;
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 30;
							}
							this.Vat_Pham_Luc_Phong_Ngu += 60;
							this.Vat_Pham_Luc_Phong_NguNew += 60;
							this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 10;
						}
						this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 30 + (this.VatPham_ThuocTinh_Manh - 5) * 5;
						this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 260;
						break;
					}
					case 17:
					{
						this.Vat_Pham_Luc_Phong_Ngu += 465;
						this.Vat_Pham_Luc_Phong_NguNew += 465;
						bool flag134 = Itme.FLD_LEVEL == 140;
						if (flag134)
						{
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 308;
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 308;
						}
						else
						{
							bool flag135 = Itme.FLD_LEVEL == 150;
							if (flag135)
							{
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 338;
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 338;
							}
						}
						bool flag136 = Itme.FLD_CHAN == 1;
						if (flag136)
						{
							bool flag137 = Itme.FLD_LEVEL >= 140;
							if (flag137)
							{
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 30;
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 30;
							}
							this.Vat_Pham_Luc_Phong_Ngu += 60;
							this.Vat_Pham_Luc_Phong_NguNew += 60;
							this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 10;
						}
						this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 30 + (this.VatPham_ThuocTinh_Manh - 5) * 5;
						this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 260;
						break;
					}
					case 18:
					{
						this.Vat_Pham_Luc_Phong_Ngu += 465;
						this.Vat_Pham_Luc_Phong_NguNew += 465;
						bool flag138 = Itme.FLD_LEVEL == 140;
						if (flag138)
						{
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 308;
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 308;
						}
						else
						{
							bool flag139 = Itme.FLD_LEVEL == 150;
							if (flag139)
							{
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 338;
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 338;
							}
						}
						bool flag140 = Itme.FLD_CHAN == 1;
						if (flag140)
						{
							bool flag141 = Itme.FLD_LEVEL >= 140;
							if (flag141)
							{
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 30;
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 30;
							}
							this.Vat_Pham_Luc_Phong_Ngu += 60;
							this.Vat_Pham_Luc_Phong_NguNew += 60;
							this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 10;
						}
						this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 30 + (this.VatPham_ThuocTinh_Manh - 5) * 5;
						this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 260;
						break;
					}
					case 19:
					{
						this.Vat_Pham_Luc_Phong_Ngu += 465;
						this.Vat_Pham_Luc_Phong_NguNew += 465;
						bool flag142 = Itme.FLD_LEVEL == 140;
						if (flag142)
						{
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 308;
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 308;
						}
						else
						{
							bool flag143 = Itme.FLD_LEVEL == 150;
							if (flag143)
							{
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 338;
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 338;
							}
						}
						bool flag144 = Itme.FLD_CHAN == 1;
						if (flag144)
						{
							bool flag145 = Itme.FLD_LEVEL >= 140;
							if (flag145)
							{
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 30;
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 30;
							}
							this.Vat_Pham_Luc_Phong_Ngu += 60;
							this.Vat_Pham_Luc_Phong_NguNew += 60;
							this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 10;
						}
						this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 30 + (this.VatPham_ThuocTinh_Manh - 5) * 5;
						this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 260;
						break;
					}
					case 20:
					{
						this.Vat_Pham_Luc_Phong_Ngu += 465;
						this.Vat_Pham_Luc_Phong_NguNew += 465;
						bool flag146 = Itme.FLD_LEVEL == 140;
						if (flag146)
						{
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 308;
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 308;
						}
						else
						{
							bool flag147 = Itme.FLD_LEVEL == 150;
							if (flag147)
							{
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 338;
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 338;
							}
						}
						bool flag148 = Itme.FLD_CHAN == 1;
						if (flag148)
						{
							bool flag149 = Itme.FLD_LEVEL >= 140;
							if (flag149)
							{
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 30;
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 30;
							}
							this.Vat_Pham_Luc_Phong_Ngu += 60;
							this.Vat_Pham_Luc_Phong_NguNew += 60;
							this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 10;
						}
						this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 30 + (this.VatPham_ThuocTinh_Manh - 5) * 5;
						this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 260;
						break;
					}
					case 21:
					{
						this.Vat_Pham_Luc_Phong_Ngu += 465;
						this.Vat_Pham_Luc_Phong_NguNew += 465;
						bool flag150 = Itme.FLD_LEVEL == 140;
						if (flag150)
						{
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 308;
							this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 308;
						}
						else
						{
							bool flag151 = Itme.FLD_LEVEL == 150;
							if (flag151)
							{
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 338;
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 338;
							}
						}
						bool flag152 = Itme.FLD_CHAN == 1;
						if (flag152)
						{
							bool flag153 = Itme.FLD_LEVEL >= 140;
							if (flag153)
							{
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 30;
								this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 30;
							}
							this.Vat_Pham_Luc_Phong_Ngu += 60;
							this.Vat_Pham_Luc_Phong_NguNew += 60;
							this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 10;
						}
						this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 30 + (this.VatPham_ThuocTinh_Manh - 5) * 5;
						this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 260;
						break;
					}
					}
				}
				int num2 = 5;
				bool flag154 = this.FLD_FJ_LowSoul > 0;
				if (flag154)
				{
					int num3 = this.FLD_FJ_LowSoul * num2;
					this.Vat_Pham_Luc_Phong_Ngu += num3;
					this.Vat_Pham_Luc_Phong_NguNew += num3;
				}
			}
			catch
			{
			}
		}

		// Token: 0x06001B44 RID: 6980 RVA: 0x0020F734 File Offset: 0x0020D934
		private void DatDuocCuongHoa(string ysqh, int TriggerAttributePromotion)
		{
			try
			{
				ItmeClass itmeClass;
				bool flag = World.Itme.TryGetValue(Buffer.ToInt32(this.VatPham_ID, 0), out itmeClass);
				if (flag)
				{
					this.Get_Element_Type = 0;
					this.Get_Element_Level = 0;
					switch (ysqh.Length)
					{
					case 8:
						this.VatPham_ThuocTinh_Manh_Loai_Hinh = int.Parse(ysqh.Substring(ysqh.Length - 8, 1));
						this.VatPham_ThuocTinh_Manh = int.Parse(ysqh.Substring(ysqh.Length - 2, 2));
						switch (this.VatPham_ThuocTinh_Manh_Loai_Hinh)
						{
						case 1:
						{
							bool flag2 = this.FLD_RESIDE2 == 10;
							if (flag2)
							{
								bool flag3 = this.VatPham_ThuocTinh_Manh > 0;
								if (flag3)
								{
									this.VatPham_ThemVao_GiamNeTranh_DoiThu += (double)this.VatPham_ThuocTinh_Manh;
								}
								bool flag4 = itmeClass.FLD_LEVEL >= 140;
								if (flag4)
								{
									bool flag5 = this.VatPham_ThuocTinh_Manh < 4;
									if (flag5)
									{
										this.Vat_Pham_Luc_Cong_Kich += this.VatPham_ThuocTinh_Manh * 9;
										this.Vat_Pham_Luc_Cong_KichMAX += this.VatPham_ThuocTinh_Manh * 9;
										this.Vat_Pham_Luc_Cong_KichNew += this.VatPham_ThuocTinh_Manh * 9;
										this.Vat_Pham_Luc_Cong_KichMaxNew += this.VatPham_ThuocTinh_Manh * 9;
									}
									else
									{
										this.Vat_Pham_Luc_Cong_Kich += 27 + (this.VatPham_ThuocTinh_Manh - 3) * 16;
										this.Vat_Pham_Luc_Cong_KichMAX += 27 + (this.VatPham_ThuocTinh_Manh - 3) * 16;
										this.Vat_Pham_Luc_Cong_KichNew += 27 + (this.VatPham_ThuocTinh_Manh - 3) * 16;
										this.Vat_Pham_Luc_Cong_KichMaxNew += 27 + (this.VatPham_ThuocTinh_Manh - 3) * 16;
									}
									this.VatPham_ThuocTinh_TangKhaNangHoiPhuc_LaChan += this.method_1(140, this.VatPham_ThuocTinh_Manh);
								}
								else
								{
									bool flag6 = itmeClass.FLD_LEVEL >= 130;
									if (flag6)
									{
										bool flag7 = this.VatPham_ThuocTinh_Manh < 4;
										if (flag7)
										{
											this.Vat_Pham_Luc_Cong_Kich += this.VatPham_ThuocTinh_Manh * 7;
											this.Vat_Pham_Luc_Cong_KichMAX += this.VatPham_ThuocTinh_Manh * 7;
											this.Vat_Pham_Luc_Cong_KichNew += this.VatPham_ThuocTinh_Manh * 7;
											this.Vat_Pham_Luc_Cong_KichMaxNew += this.VatPham_ThuocTinh_Manh * 7;
										}
										else
										{
											this.Vat_Pham_Luc_Cong_Kich += 21 + (this.VatPham_ThuocTinh_Manh - 3) * 13;
											this.Vat_Pham_Luc_Cong_KichMAX += 21 + (this.VatPham_ThuocTinh_Manh - 3) * 13;
											this.Vat_Pham_Luc_Cong_KichNew += 21 + (this.VatPham_ThuocTinh_Manh - 3) * 13;
											this.Vat_Pham_Luc_Cong_KichMaxNew += 21 + (this.VatPham_ThuocTinh_Manh - 3) * 13;
										}
										this.VatPham_ThuocTinh_TangKhaNangHoiPhuc_LaChan += this.method_1(130, this.VatPham_ThuocTinh_Manh);
									}
									else
									{
										bool flag8 = itmeClass.FLD_LEVEL >= 120;
										if (flag8)
										{
											bool flag9 = this.VatPham_ThuocTinh_Manh < 4;
											if (flag9)
											{
												this.Vat_Pham_Luc_Cong_Kich += this.VatPham_ThuocTinh_Manh * 6;
												this.Vat_Pham_Luc_Cong_KichMAX += this.VatPham_ThuocTinh_Manh * 6;
												this.Vat_Pham_Luc_Cong_KichNew += this.VatPham_ThuocTinh_Manh * 6;
												this.Vat_Pham_Luc_Cong_KichMaxNew += this.VatPham_ThuocTinh_Manh * 6;
											}
											else
											{
												this.Vat_Pham_Luc_Cong_Kich += 19 + (this.VatPham_ThuocTinh_Manh - 3) * 11;
												this.Vat_Pham_Luc_Cong_KichMAX += 19 + (this.VatPham_ThuocTinh_Manh - 3) * 11;
												this.Vat_Pham_Luc_Cong_KichNew += 19 + (this.VatPham_ThuocTinh_Manh - 3) * 11;
												this.Vat_Pham_Luc_Cong_KichMaxNew += 19 + (this.VatPham_ThuocTinh_Manh - 3) * 11;
											}
											this.VatPham_ThuocTinh_TangKhaNangHoiPhuc_LaChan += this.method_1(120, this.VatPham_ThuocTinh_Manh);
										}
										else
										{
											bool flag10 = itmeClass.FLD_LEVEL >= 115;
											if (flag10)
											{
												bool flag11 = this.VatPham_ThuocTinh_Manh < 4;
												if (flag11)
												{
													this.Vat_Pham_Luc_Cong_Kich += this.VatPham_ThuocTinh_Manh * 5;
													this.Vat_Pham_Luc_Cong_KichMAX += this.VatPham_ThuocTinh_Manh * 5;
													this.Vat_Pham_Luc_Cong_KichNew += this.VatPham_ThuocTinh_Manh * 5;
													this.Vat_Pham_Luc_Cong_KichMaxNew += this.VatPham_ThuocTinh_Manh * 5;
												}
												else
												{
													this.Vat_Pham_Luc_Cong_Kich += 15 + (this.VatPham_ThuocTinh_Manh - 3) * 9;
													this.Vat_Pham_Luc_Cong_KichMAX += 15 + (this.VatPham_ThuocTinh_Manh - 3) * 9;
													this.Vat_Pham_Luc_Cong_KichNew += 15 + (this.VatPham_ThuocTinh_Manh - 3) * 9;
													this.Vat_Pham_Luc_Cong_KichMaxNew += 15 + (this.VatPham_ThuocTinh_Manh - 3) * 9;
												}
												this.VatPham_ThuocTinh_TangKhaNangHoiPhuc_LaChan += this.method_1(115, this.VatPham_ThuocTinh_Manh);
											}
											else
											{
												bool flag12 = itmeClass.FLD_LEVEL >= 100;
												if (flag12)
												{
													bool flag13 = this.VatPham_ThuocTinh_Manh < 4;
													if (flag13)
													{
														this.Vat_Pham_Luc_Cong_Kich += this.VatPham_ThuocTinh_Manh * 4;
														this.Vat_Pham_Luc_Cong_KichMAX += this.VatPham_ThuocTinh_Manh * 4;
														this.Vat_Pham_Luc_Cong_KichNew += this.VatPham_ThuocTinh_Manh * 4;
														this.Vat_Pham_Luc_Cong_KichMaxNew += this.VatPham_ThuocTinh_Manh * 4;
													}
													else
													{
														this.Vat_Pham_Luc_Cong_Kich += 11 + (this.VatPham_ThuocTinh_Manh - 3) * 7;
														this.Vat_Pham_Luc_Cong_KichMAX += 11 + (this.VatPham_ThuocTinh_Manh - 3) * 7;
														this.Vat_Pham_Luc_Cong_KichNew += 11 + (this.VatPham_ThuocTinh_Manh - 3) * 7;
														this.Vat_Pham_Luc_Cong_KichMaxNew += 11 + (this.VatPham_ThuocTinh_Manh - 3) * 7;
													}
													this.VatPham_ThuocTinh_TangKhaNangHoiPhuc_LaChan += this.method_1(100, this.VatPham_ThuocTinh_Manh);
												}
												else
												{
													bool flag14 = itmeClass.FLD_LEVEL >= 80;
													if (flag14)
													{
														bool flag15 = this.VatPham_ThuocTinh_Manh < 4;
														if (flag15)
														{
															this.Vat_Pham_Luc_Cong_Kich += this.VatPham_ThuocTinh_Manh * 3;
															this.Vat_Pham_Luc_Cong_KichMAX += this.VatPham_ThuocTinh_Manh * 3;
															this.Vat_Pham_Luc_Cong_KichNew += this.VatPham_ThuocTinh_Manh * 3;
															this.Vat_Pham_Luc_Cong_KichMaxNew += this.VatPham_ThuocTinh_Manh * 3;
														}
														else
														{
															this.Vat_Pham_Luc_Cong_Kich += 9 + (this.VatPham_ThuocTinh_Manh - 3) * 5;
															this.Vat_Pham_Luc_Cong_KichMAX += 9 + (this.VatPham_ThuocTinh_Manh - 3) * 5;
															this.Vat_Pham_Luc_Cong_KichNew += 9 + (this.VatPham_ThuocTinh_Manh - 3) * 5;
															this.Vat_Pham_Luc_Cong_KichMaxNew += 9 + (this.VatPham_ThuocTinh_Manh - 3) * 5;
														}
														this.VatPham_ThuocTinh_TangKhaNangHoiPhuc_LaChan += this.method_1(80, this.VatPham_ThuocTinh_Manh);
													}
													else
													{
														bool flag16 = itmeClass.FLD_LEVEL >= 60;
														if (flag16)
														{
															bool flag17 = this.VatPham_ThuocTinh_Manh < 4;
															if (flag17)
															{
																this.Vat_Pham_Luc_Cong_Kich += this.VatPham_ThuocTinh_Manh * 2;
																this.Vat_Pham_Luc_Cong_KichMAX += this.VatPham_ThuocTinh_Manh * 2;
																this.Vat_Pham_Luc_Cong_KichNew += this.VatPham_ThuocTinh_Manh * 2;
																this.Vat_Pham_Luc_Cong_KichMaxNew += this.VatPham_ThuocTinh_Manh * 2;
															}
															else
															{
																this.Vat_Pham_Luc_Cong_Kich += 6 + (this.VatPham_ThuocTinh_Manh - 3) * 3;
																this.Vat_Pham_Luc_Cong_KichMAX += 6 + (this.VatPham_ThuocTinh_Manh - 3) * 3;
																this.Vat_Pham_Luc_Cong_KichNew += 6 + (this.VatPham_ThuocTinh_Manh - 3) * 3;
																this.Vat_Pham_Luc_Cong_KichMaxNew += 6 + (this.VatPham_ThuocTinh_Manh - 3) * 3;
															}
															this.VatPham_ThuocTinh_TangKhaNangHoiPhuc_LaChan += this.method_1(60, this.VatPham_ThuocTinh_Manh);
														}
													}
												}
											}
										}
									}
								}
							}
							else
							{
								this.DatDuocVuKhiThuocTinh(itmeClass);
							}
							break;
						}
						case 2:
						{
							int fld_RESIDE = this.FLD_RESIDE2;
							int num = fld_RESIDE;
							switch (num)
							{
							case 1:
								this.DatDuocYPhucThuocTinh(itmeClass);
								this.DatDuocVatPhamShield(itmeClass, this.VatPham_ThuocTinh_Manh);
								break;
							case 2:
							case 5:
							{
								bool flag18 = itmeClass.FLD_RESIDE1 == 11;
								if (flag18)
								{
									this.DatDuocTayChan_DY_ThuocTinh(itmeClass);
								}
								else
								{
									switch (this.VatPham_ThuocTinh_Manh)
									{
									case 1:
										this.Vat_Pham_Luc_Phong_Ngu += 3;
										this.Vat_Pham_Luc_Phong_NguNew += 3;
										break;
									case 2:
										this.Vat_Pham_Luc_Phong_Ngu += 6;
										this.Vat_Pham_Luc_Phong_NguNew += 6;
										break;
									case 3:
										this.Vat_Pham_Luc_Phong_Ngu += 9;
										this.Vat_Pham_Luc_Phong_NguNew += 9;
										break;
									case 4:
										this.Vat_Pham_Luc_Phong_Ngu += 12;
										this.Vat_Pham_Luc_Phong_NguNew += 12;
										break;
									case 5:
										this.Vat_Pham_Luc_Phong_Ngu += 15;
										this.Vat_Pham_Luc_Phong_NguNew += 15;
										break;
									case 6:
									{
										bool flag19 = itmeClass.FLD_LEVEL < 60;
										if (flag19)
										{
											this.Vat_Pham_Luc_Phong_Ngu += 19;
											this.Vat_Pham_Luc_Phong_NguNew += 19;
											this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += (this.VatPham_ThuocTinh_Manh - 5) * 5;
										}
										else
										{
											this.Vat_Pham_Luc_Phong_Ngu += 19;
											this.Vat_Pham_Luc_Phong_NguNew += 19;
											this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += (this.VatPham_ThuocTinh_Manh - 5) * 5;
										}
										break;
									}
									case 7:
									{
										bool flag20 = itmeClass.FLD_LEVEL < 60;
										if (flag20)
										{
											this.Vat_Pham_Luc_Phong_Ngu += 23;
											this.Vat_Pham_Luc_Phong_NguNew += 23;
											this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += (this.VatPham_ThuocTinh_Manh - 5) * 5;
										}
										else
										{
											this.Vat_Pham_Luc_Phong_Ngu += 23;
											this.Vat_Pham_Luc_Phong_NguNew += 23;
											bool flag21 = itmeClass.FLD_LEVEL == 140;
											if (flag21)
											{
												this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 35;
												this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 35;
											}
											else
											{
												bool flag22 = itmeClass.FLD_LEVEL == 150;
												if (flag22)
												{
													this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 49;
													this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 49;
												}
											}
											bool flag23 = itmeClass.FLD_CHAN == 1;
											if (flag23)
											{
												bool flag24 = itmeClass.FLD_LEVEL >= 140;
												if (flag24)
												{
													this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 14;
													this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 14;
												}
												this.Vat_Pham_Luc_Phong_Ngu += 2;
												this.Vat_Pham_Luc_Phong_NguNew += 2;
											}
											this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += (this.VatPham_ThuocTinh_Manh - 5) * 5;
										}
										break;
									}
									case 8:
									{
										bool flag25 = itmeClass.FLD_LEVEL < 60;
										if (flag25)
										{
											this.Vat_Pham_Luc_Phong_Ngu += 28;
											this.Vat_Pham_Luc_Phong_NguNew += 28;
											this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += (this.VatPham_ThuocTinh_Manh - 5) * 5;
										}
										else
										{
											this.Vat_Pham_Luc_Phong_Ngu += 29;
											this.Vat_Pham_Luc_Phong_NguNew += 29;
											bool flag26 = itmeClass.FLD_LEVEL == 140;
											if (flag26)
											{
												this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 35;
												this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 35;
											}
											else
											{
												bool flag27 = itmeClass.FLD_LEVEL >= 150;
												if (flag27)
												{
													this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 49;
													this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 49;
												}
											}
											bool flag28 = itmeClass.FLD_CHAN == 1;
											if (flag28)
											{
												bool flag29 = itmeClass.FLD_LEVEL >= 140;
												if (flag29)
												{
													this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 14;
													this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 14;
												}
												this.Vat_Pham_Luc_Phong_Ngu += 5;
												this.Vat_Pham_Luc_Phong_NguNew += 5;
											}
											this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += (this.VatPham_ThuocTinh_Manh - 5) * 5;
										}
										break;
									}
									case 9:
									{
										bool flag30 = itmeClass.FLD_LEVEL < 60;
										if (flag30)
										{
											this.Vat_Pham_Luc_Phong_Ngu += 35;
											this.Vat_Pham_Luc_Phong_NguNew += 35;
											this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += (this.VatPham_ThuocTinh_Manh - 5) * 5;
										}
										else
										{
											this.Vat_Pham_Luc_Phong_Ngu += 38;
											this.Vat_Pham_Luc_Phong_NguNew += 38;
											bool flag31 = itmeClass.FLD_LEVEL == 140;
											if (flag31)
											{
												this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 35;
												this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 35;
											}
											else
											{
												bool flag32 = itmeClass.FLD_LEVEL >= 150;
												if (flag32)
												{
													this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 49;
													this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 49;
												}
											}
											bool flag33 = itmeClass.FLD_CHAN == 1;
											if (flag33)
											{
												bool flag34 = itmeClass.FLD_LEVEL >= 140;
												if (flag34)
												{
													this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 14;
													this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 14;
												}
												this.Vat_Pham_Luc_Phong_Ngu += 8;
												this.Vat_Pham_Luc_Phong_NguNew += 8;
												this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 5;
											}
											this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += (this.VatPham_ThuocTinh_Manh - 5) * 5;
										}
										break;
									}
									case 10:
									{
										bool flag35 = itmeClass.FLD_LEVEL < 60;
										if (flag35)
										{
											this.Vat_Pham_Luc_Phong_Ngu += 47;
											this.Vat_Pham_Luc_Phong_NguNew += 47;
											this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 5 + (this.VatPham_ThuocTinh_Manh - 5) * 5;
										}
										else
										{
											this.Vat_Pham_Luc_Phong_Ngu += 53;
											this.Vat_Pham_Luc_Phong_NguNew += 53;
											bool flag36 = itmeClass.FLD_LEVEL == 140;
											if (flag36)
											{
												this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 93;
												this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 93;
											}
											else
											{
												bool flag37 = itmeClass.FLD_LEVEL >= 150;
												if (flag37)
												{
													this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 113;
													this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 113;
												}
											}
											bool flag38 = itmeClass.FLD_CHAN == 1;
											if (flag38)
											{
												bool flag39 = itmeClass.FLD_LEVEL >= 140;
												if (flag39)
												{
													this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 20;
													this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 20;
												}
												this.Vat_Pham_Luc_Phong_Ngu += 11;
												this.Vat_Pham_Luc_Phong_NguNew += 11;
												this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 10;
											}
											this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 5 + (this.VatPham_ThuocTinh_Manh - 5) * 5;
										}
										break;
									}
									case 11:
									{
										this.Vat_Pham_Luc_Phong_Ngu += 68;
										this.Vat_Pham_Luc_Phong_NguNew += 68;
										bool flag40 = itmeClass.FLD_LEVEL == 140;
										if (flag40)
										{
											this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 121;
											this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 121;
										}
										else
										{
											bool flag41 = itmeClass.FLD_LEVEL >= 150;
											if (flag41)
											{
												this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 143;
												this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 143;
											}
										}
										bool flag42 = itmeClass.FLD_CHAN == 1;
										if (flag42)
										{
											bool flag43 = itmeClass.FLD_LEVEL >= 140;
											if (flag43)
											{
												this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 22;
												this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 22;
											}
											this.Vat_Pham_Luc_Phong_Ngu += 11;
											this.Vat_Pham_Luc_Phong_NguNew += 11;
											this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 10;
										}
										this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 10 + (this.VatPham_ThuocTinh_Manh - 5) * 5;
										break;
									}
									case 12:
									{
										this.Vat_Pham_Luc_Phong_Ngu += 83;
										this.Vat_Pham_Luc_Phong_NguNew += 83;
										bool flag44 = itmeClass.FLD_LEVEL == 140;
										if (flag44)
										{
											this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 149;
											this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 149;
										}
										else
										{
											bool flag45 = itmeClass.FLD_LEVEL >= 150;
											if (flag45)
											{
												this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 173;
												this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 173;
											}
										}
										bool flag46 = itmeClass.FLD_CHAN == 1;
										if (flag46)
										{
											bool flag47 = itmeClass.FLD_LEVEL >= 140;
											if (flag47)
											{
												this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 24;
												this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 24;
											}
											this.Vat_Pham_Luc_Phong_Ngu += 12;
											this.Vat_Pham_Luc_Phong_NguNew += 12;
											this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 10;
										}
										this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 15 + (this.VatPham_ThuocTinh_Manh - 5) * 5;
										break;
									}
									case 13:
									{
										this.Vat_Pham_Luc_Phong_Ngu += 98;
										this.Vat_Pham_Luc_Phong_NguNew += 98;
										bool flag48 = itmeClass.FLD_LEVEL == 140;
										if (flag48)
										{
											this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 177;
											this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 177;
										}
										else
										{
											bool flag49 = itmeClass.FLD_LEVEL >= 150;
											if (flag49)
											{
												this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 203;
												this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 203;
											}
										}
										bool flag50 = itmeClass.FLD_CHAN == 1;
										if (flag50)
										{
											bool flag51 = itmeClass.FLD_LEVEL >= 140;
											if (flag51)
											{
												this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 26;
												this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 26;
											}
											this.Vat_Pham_Luc_Phong_Ngu += 11;
											this.Vat_Pham_Luc_Phong_NguNew += 11;
											this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 10;
										}
										this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 20 + (this.VatPham_ThuocTinh_Manh - 5) * 5;
										this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 260;
										break;
									}
									case 14:
									{
										this.Vat_Pham_Luc_Phong_Ngu += 118;
										this.Vat_Pham_Luc_Phong_NguNew += 118;
										bool flag52 = itmeClass.FLD_LEVEL == 140;
										if (flag52)
										{
											this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 205;
											this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 205;
										}
										else
										{
											bool flag53 = itmeClass.FLD_LEVEL >= 150;
											if (flag53)
											{
												this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 233;
												this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 233;
											}
										}
										bool flag54 = itmeClass.FLD_CHAN == 1;
										if (flag54)
										{
											bool flag55 = itmeClass.FLD_LEVEL >= 140;
											if (flag55)
											{
												this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 28;
												this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 28;
											}
											this.Vat_Pham_Luc_Phong_Ngu += 11;
											this.Vat_Pham_Luc_Phong_NguNew += 11;
											this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 10;
										}
										this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 25 + (this.VatPham_ThuocTinh_Manh - 5) * 5;
										this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 260;
										break;
									}
									case 15:
									{
										this.Vat_Pham_Luc_Phong_Ngu += 138;
										this.Vat_Pham_Luc_Phong_NguNew += 138;
										bool flag56 = itmeClass.FLD_LEVEL == 140;
										if (flag56)
										{
											this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 233;
											this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 233;
										}
										else
										{
											bool flag57 = itmeClass.FLD_LEVEL >= 150;
											if (flag57)
											{
												this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 263;
												this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 263;
											}
										}
										bool flag58 = itmeClass.FLD_CHAN == 1;
										if (flag58)
										{
											bool flag59 = itmeClass.FLD_LEVEL >= 140;
											if (flag59)
											{
												this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 30;
												this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 30;
											}
											this.Vat_Pham_Luc_Phong_Ngu += 11;
											this.Vat_Pham_Luc_Phong_NguNew += 11;
											this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 10;
										}
										this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 30 + (this.VatPham_ThuocTinh_Manh - 5) * 5;
										this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 260;
										break;
									}
									case 16:
									{
										this.Vat_Pham_Luc_Phong_Ngu += 138;
										this.Vat_Pham_Luc_Phong_NguNew += 138;
										bool flag60 = itmeClass.FLD_LEVEL == 140;
										if (flag60)
										{
											this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 233;
											this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 233;
										}
										else
										{
											bool flag61 = itmeClass.FLD_LEVEL >= 150;
											if (flag61)
											{
												this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 263;
												this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 263;
											}
										}
										bool flag62 = itmeClass.FLD_CHAN == 1;
										if (flag62)
										{
											bool flag63 = itmeClass.FLD_LEVEL >= 140;
											if (flag63)
											{
												this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 30;
												this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 30;
											}
											this.Vat_Pham_Luc_Phong_Ngu += 11;
											this.Vat_Pham_Luc_Phong_NguNew += 11;
											this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 10;
										}
										this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 30 + (this.VatPham_ThuocTinh_Manh - 5) * 5;
										this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 260;
										break;
									}
									case 17:
									{
										this.Vat_Pham_Luc_Phong_Ngu += 138;
										this.Vat_Pham_Luc_Phong_NguNew += 138;
										bool flag64 = itmeClass.FLD_LEVEL == 140;
										if (flag64)
										{
											this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 233;
											this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 233;
										}
										else
										{
											bool flag65 = itmeClass.FLD_LEVEL >= 150;
											if (flag65)
											{
												this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 263;
												this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 263;
											}
										}
										bool flag66 = itmeClass.FLD_CHAN == 1;
										if (flag66)
										{
											bool flag67 = itmeClass.FLD_LEVEL >= 140;
											if (flag67)
											{
												this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 30;
												this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 30;
											}
											this.Vat_Pham_Luc_Phong_Ngu += 11;
											this.Vat_Pham_Luc_Phong_NguNew += 11;
											this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 10;
										}
										this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 30 + (this.VatPham_ThuocTinh_Manh - 5) * 5;
										this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 260;
										break;
									}
									case 18:
									{
										this.Vat_Pham_Luc_Phong_Ngu += 138;
										this.Vat_Pham_Luc_Phong_NguNew += 138;
										bool flag68 = itmeClass.FLD_LEVEL == 140;
										if (flag68)
										{
											this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 233;
											this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 233;
										}
										else
										{
											bool flag69 = itmeClass.FLD_LEVEL >= 150;
											if (flag69)
											{
												this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 263;
												this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 263;
											}
										}
										bool flag70 = itmeClass.FLD_CHAN == 1;
										if (flag70)
										{
											bool flag71 = itmeClass.FLD_LEVEL >= 140;
											if (flag71)
											{
												this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 30;
												this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 30;
											}
											this.Vat_Pham_Luc_Phong_Ngu += 11;
											this.Vat_Pham_Luc_Phong_NguNew += 11;
											this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 10;
										}
										this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 30 + (this.VatPham_ThuocTinh_Manh - 5) * 5;
										this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 260;
										break;
									}
									case 19:
									{
										this.Vat_Pham_Luc_Phong_Ngu += 138;
										this.Vat_Pham_Luc_Phong_NguNew += 138;
										bool flag72 = itmeClass.FLD_LEVEL == 140;
										if (flag72)
										{
											this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 233;
											this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 233;
										}
										else
										{
											bool flag73 = itmeClass.FLD_LEVEL >= 150;
											if (flag73)
											{
												this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 263;
												this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 263;
											}
										}
										bool flag74 = itmeClass.FLD_CHAN == 1;
										if (flag74)
										{
											bool flag75 = itmeClass.FLD_LEVEL >= 140;
											if (flag75)
											{
												this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 30;
												this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 30;
											}
											this.Vat_Pham_Luc_Phong_Ngu += 11;
											this.Vat_Pham_Luc_Phong_NguNew += 11;
											this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 10;
										}
										this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 30 + (this.VatPham_ThuocTinh_Manh - 5) * 5;
										this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 260;
										break;
									}
									case 20:
									{
										this.Vat_Pham_Luc_Phong_Ngu += 138;
										this.Vat_Pham_Luc_Phong_NguNew += 138;
										bool flag76 = itmeClass.FLD_LEVEL == 140;
										if (flag76)
										{
											this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 233;
											this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 233;
										}
										else
										{
											bool flag77 = itmeClass.FLD_LEVEL >= 150;
											if (flag77)
											{
												this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 263;
												this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 263;
											}
										}
										bool flag78 = itmeClass.FLD_CHAN == 1;
										if (flag78)
										{
											bool flag79 = itmeClass.FLD_LEVEL >= 140;
											if (flag79)
											{
												this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 30;
												this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 30;
											}
											this.Vat_Pham_Luc_Phong_Ngu += 11;
											this.Vat_Pham_Luc_Phong_NguNew += 11;
											this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 10;
										}
										this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 30 + (this.VatPham_ThuocTinh_Manh - 5) * 5;
										this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 260;
										break;
									}
									case 21:
									{
										this.Vat_Pham_Luc_Phong_Ngu += 138;
										this.Vat_Pham_Luc_Phong_NguNew += 138;
										bool flag80 = itmeClass.FLD_LEVEL == 140;
										if (flag80)
										{
											this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 233;
											this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 233;
										}
										else
										{
											bool flag81 = itmeClass.FLD_LEVEL >= 150;
											if (flag81)
											{
												this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 263;
												this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 263;
											}
										}
										bool flag82 = itmeClass.FLD_CHAN == 1;
										if (flag82)
										{
											bool flag83 = itmeClass.FLD_LEVEL >= 140;
											if (flag83)
											{
												this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 30;
												this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 30;
											}
											this.Vat_Pham_Luc_Phong_Ngu += 11;
											this.Vat_Pham_Luc_Phong_NguNew += 11;
											this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 10;
										}
										this.VatPham_ThuocTinh_GiamXuong_MucThuongTon += 30 + (this.VatPham_ThuocTinh_Manh - 5) * 5;
										this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 260;
										break;
									}
									}
								}
								this.DatDuocVatPhamShield(itmeClass, this.VatPham_ThuocTinh_Manh);
								break;
							}
							case 3:
							case 4:
								break;
							case 6:
							{
								bool flag84 = itmeClass.FLD_RESIDE1 == 11;
								if (flag84)
								{
									this.DatDuocGiap_DY_ThuocTinh(itmeClass);
								}
								else
								{
									this.Vat_Pham_Luc_Phong_Ngu += this.VatPham_ThuocTinh_Manh * 3;
									this.Vat_Pham_Luc_Phong_NguNew += this.VatPham_ThuocTinh_Manh * 3;
									switch (this.VatPham_ThuocTinh_Manh)
									{
									case 6:
									{
										bool flag85 = itmeClass.FLD_LEVEL >= 65;
										if (flag85)
										{
											int num2 = this.Vat_Pham_Luc_Phong_Ngu;
											this.Vat_Pham_Luc_Phong_Ngu = num2 + 1;
											num2 = this.Vat_Pham_Luc_Phong_NguNew;
											this.Vat_Pham_Luc_Phong_NguNew = num2 + 1;
											this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 40;
										}
										else
										{
											this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 30;
										}
										break;
									}
									case 7:
									{
										bool flag86 = itmeClass.FLD_LEVEL >= 65;
										if (flag86)
										{
											bool flag87 = itmeClass.FLD_LEVEL >= 135;
											if (flag87)
											{
												this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 35;
												this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 35;
											}
											this.Vat_Pham_Luc_Phong_Ngu += 2;
											this.Vat_Pham_Luc_Phong_NguNew += 2;
											this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 80;
										}
										else
										{
											this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 60;
										}
										break;
									}
									case 8:
									{
										bool flag88 = itmeClass.FLD_LEVEL >= 65;
										if (flag88)
										{
											this.Vat_Pham_Luc_Phong_Ngu += 5;
											this.Vat_Pham_Luc_Phong_NguNew += 5;
											bool flag89 = itmeClass.FLD_LEVEL >= 135;
											if (flag89)
											{
												this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 35;
												this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 35;
											}
											this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 140;
										}
										else
										{
											int num2 = this.Vat_Pham_Luc_Phong_Ngu;
											this.Vat_Pham_Luc_Phong_Ngu = num2 + 1;
											num2 = this.Vat_Pham_Luc_Phong_NguNew;
											this.Vat_Pham_Luc_Phong_NguNew = num2 + 1;
											this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 110;
										}
										break;
									}
									case 9:
									{
										bool flag90 = itmeClass.FLD_LEVEL >= 65;
										if (flag90)
										{
											this.Vat_Pham_Luc_Phong_Ngu += 11;
											this.Vat_Pham_Luc_Phong_NguNew += 11;
											this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 200;
											bool flag91 = itmeClass.FLD_LEVEL >= 135;
											if (flag91)
											{
												this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 35;
												this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 35;
											}
										}
										else
										{
											this.Vat_Pham_Luc_Phong_Ngu += 4;
											this.Vat_Pham_Luc_Phong_NguNew += 4;
											this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 160;
										}
										break;
									}
									case 10:
									{
										int fld_LEVEL = itmeClass.FLD_LEVEL;
										bool flag92 = itmeClass.FLD_LEVEL >= 65;
										if (flag92)
										{
											this.Vat_Pham_Luc_Phong_Ngu += 23;
											this.Vat_Pham_Luc_Phong_NguNew += 23;
											this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 300;
											bool flag93 = itmeClass.FLD_LEVEL >= 135;
											if (flag93)
											{
												this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 93;
												this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 93;
											}
										}
										else
										{
											this.Vat_Pham_Luc_Phong_Ngu += 13;
											this.Vat_Pham_Luc_Phong_NguNew += 13;
											this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 250;
										}
										break;
									}
									case 11:
									{
										this.Vat_Pham_Luc_Phong_Ngu += 35;
										this.Vat_Pham_Luc_Phong_NguNew += 35;
										this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 300;
										bool flag94 = itmeClass.FLD_LEVEL >= 135;
										if (flag94)
										{
											this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 121;
											this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 121;
										}
										break;
									}
									case 12:
									{
										this.Vat_Pham_Luc_Phong_Ngu += 47;
										this.Vat_Pham_Luc_Phong_NguNew += 47;
										this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 300;
										bool flag95 = itmeClass.FLD_LEVEL >= 135;
										if (flag95)
										{
											this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 149;
											this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 149;
										}
										break;
									}
									case 13:
									{
										this.Vat_Pham_Luc_Phong_Ngu += 59;
										this.Vat_Pham_Luc_Phong_NguNew += 59;
										this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 560;
										bool flag96 = itmeClass.FLD_LEVEL >= 135;
										if (flag96)
										{
											this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 177;
											this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 177;
										}
										break;
									}
									case 14:
									{
										this.Vat_Pham_Luc_Phong_Ngu += 76;
										this.Vat_Pham_Luc_Phong_NguNew += 76;
										this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 560;
										bool flag97 = itmeClass.FLD_LEVEL >= 135;
										if (flag97)
										{
											this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 205;
											this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 205;
										}
										break;
									}
									case 15:
									{
										this.Vat_Pham_Luc_Phong_Ngu += 93;
										this.Vat_Pham_Luc_Phong_NguNew += 93;
										this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 560;
										bool flag98 = itmeClass.FLD_LEVEL >= 135;
										if (flag98)
										{
											this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 233;
											this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 233;
										}
										break;
									}
									case 16:
									{
										this.Vat_Pham_Luc_Phong_Ngu += 93;
										this.Vat_Pham_Luc_Phong_NguNew += 93;
										this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 560;
										bool flag99 = itmeClass.FLD_LEVEL >= 135;
										if (flag99)
										{
											this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 233;
											this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 233;
										}
										break;
									}
									case 17:
									{
										this.Vat_Pham_Luc_Phong_Ngu += 93;
										this.Vat_Pham_Luc_Phong_NguNew += 93;
										this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 560;
										bool flag100 = itmeClass.FLD_LEVEL >= 135;
										if (flag100)
										{
											this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 233;
											this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 233;
										}
										break;
									}
									case 18:
									{
										this.Vat_Pham_Luc_Phong_Ngu += 93;
										this.Vat_Pham_Luc_Phong_NguNew += 93;
										this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 560;
										bool flag101 = itmeClass.FLD_LEVEL >= 135;
										if (flag101)
										{
											this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 233;
											this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 233;
										}
										break;
									}
									case 19:
									{
										this.Vat_Pham_Luc_Phong_Ngu += 93;
										this.Vat_Pham_Luc_Phong_NguNew += 93;
										this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 560;
										bool flag102 = itmeClass.FLD_LEVEL >= 135;
										if (flag102)
										{
											this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 233;
											this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 233;
										}
										break;
									}
									case 20:
									{
										this.Vat_Pham_Luc_Phong_Ngu += 93;
										this.Vat_Pham_Luc_Phong_NguNew += 93;
										this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 560;
										bool flag103 = itmeClass.FLD_LEVEL >= 135;
										if (flag103)
										{
											this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 233;
											this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 233;
										}
										break;
									}
									case 21:
									{
										this.Vat_Pham_Luc_Phong_Ngu += 93;
										this.Vat_Pham_Luc_Phong_NguNew += 93;
										this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 560;
										bool flag104 = itmeClass.FLD_LEVEL >= 135;
										if (flag104)
										{
											this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += 233;
											this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += 233;
										}
										break;
									}
									}
								}
								this.DatDuocVatPhamShield(itmeClass, this.VatPham_ThuocTinh_Manh);
								break;
							}
							case 7:
							{
								bool flag105 = itmeClass.FLD_LEVEL >= 140;
								if (flag105)
								{
									bool flag106 = this.VatPham_ThuocTinh_Manh < 4;
									if (flag106)
									{
										this.Vat_Pham_Luc_Phong_Ngu += this.VatPham_ThuocTinh_Manh * 9;
										this.Vat_Pham_Luc_Phong_NguNew += this.VatPham_ThuocTinh_Manh * 9;
									}
									else
									{
										this.Vat_Pham_Luc_Phong_Ngu += 27 + (this.VatPham_ThuocTinh_Manh - 3) * 16;
										this.Vat_Pham_Luc_Phong_NguNew += 27 + (this.VatPham_ThuocTinh_Manh - 3) * 16;
									}
									this.VatPham_ThuocTinh_TangKhaNangHoiPhuc_LaChan += this.method_1(140, this.VatPham_ThuocTinh_Manh);
								}
								else
								{
									bool flag107 = itmeClass.FLD_LEVEL >= 130;
									if (flag107)
									{
										bool flag108 = this.VatPham_ThuocTinh_Manh < 4;
										if (flag108)
										{
											this.Vat_Pham_Luc_Phong_Ngu += this.VatPham_ThuocTinh_Manh * 7;
											this.Vat_Pham_Luc_Phong_NguNew += this.VatPham_ThuocTinh_Manh * 7;
										}
										else
										{
											this.Vat_Pham_Luc_Phong_Ngu += 21 + (this.VatPham_ThuocTinh_Manh - 3) * 13;
											this.Vat_Pham_Luc_Phong_NguNew += 21 + (this.VatPham_ThuocTinh_Manh - 3) * 13;
										}
										this.VatPham_ThuocTinh_TangKhaNangHoiPhuc_LaChan += this.method_1(130, this.VatPham_ThuocTinh_Manh);
									}
									else
									{
										bool flag109 = itmeClass.FLD_LEVEL >= 120;
										if (flag109)
										{
											bool flag110 = this.VatPham_ThuocTinh_Manh < 4;
											if (flag110)
											{
												this.Vat_Pham_Luc_Phong_Ngu += this.VatPham_ThuocTinh_Manh * 6;
												this.Vat_Pham_Luc_Phong_NguNew += this.VatPham_ThuocTinh_Manh * 6;
											}
											else
											{
												this.Vat_Pham_Luc_Phong_Ngu += 19 + (this.VatPham_ThuocTinh_Manh - 3) * 11;
												this.Vat_Pham_Luc_Phong_NguNew += 19 + (this.VatPham_ThuocTinh_Manh - 3) * 11;
											}
											this.VatPham_ThuocTinh_TangKhaNangHoiPhuc_LaChan += this.method_1(120, this.VatPham_ThuocTinh_Manh);
										}
										else
										{
											bool flag111 = itmeClass.FLD_LEVEL >= 115;
											if (flag111)
											{
												bool flag112 = this.VatPham_ThuocTinh_Manh < 4;
												if (flag112)
												{
													this.Vat_Pham_Luc_Phong_Ngu += this.VatPham_ThuocTinh_Manh * 5;
													this.Vat_Pham_Luc_Phong_NguNew += this.VatPham_ThuocTinh_Manh * 6;
												}
												else
												{
													this.Vat_Pham_Luc_Phong_Ngu += 15 + (this.VatPham_ThuocTinh_Manh - 3) * 9;
													this.Vat_Pham_Luc_Phong_NguNew += 15 + (this.VatPham_ThuocTinh_Manh - 3) * 9;
												}
												this.VatPham_ThuocTinh_TangKhaNangHoiPhuc_LaChan += this.method_1(115, this.VatPham_ThuocTinh_Manh);
											}
											else
											{
												bool flag113 = itmeClass.FLD_LEVEL >= 100;
												if (flag113)
												{
													bool flag114 = this.VatPham_ThuocTinh_Manh < 5;
													if (flag114)
													{
														this.Vat_Pham_Luc_Phong_Ngu += this.VatPham_ThuocTinh_Manh * 4;
														this.Vat_Pham_Luc_Phong_NguNew += this.VatPham_ThuocTinh_Manh * 4;
													}
													else
													{
														this.Vat_Pham_Luc_Phong_Ngu += 11 + (this.VatPham_ThuocTinh_Manh - 4) * 7;
														this.Vat_Pham_Luc_Phong_NguNew += 11 + (this.VatPham_ThuocTinh_Manh - 4) * 7;
													}
													this.VatPham_ThuocTinh_TangKhaNangHoiPhuc_LaChan += this.method_1(100, this.VatPham_ThuocTinh_Manh);
												}
												else
												{
													bool flag115 = itmeClass.FLD_LEVEL >= 80;
													if (flag115)
													{
														bool flag116 = this.VatPham_ThuocTinh_Manh < 4;
														if (flag116)
														{
															this.Vat_Pham_Luc_Phong_Ngu += this.VatPham_ThuocTinh_Manh * 3;
															this.Vat_Pham_Luc_Phong_NguNew += this.VatPham_ThuocTinh_Manh * 3;
														}
														else
														{
															this.Vat_Pham_Luc_Phong_Ngu += 9 + (this.VatPham_ThuocTinh_Manh - 3) * 5;
															this.Vat_Pham_Luc_Phong_NguNew += 9 + (this.VatPham_ThuocTinh_Manh - 3) * 5;
														}
														this.VatPham_ThuocTinh_TangKhaNangHoiPhuc_LaChan += this.method_1(80, this.VatPham_ThuocTinh_Manh);
													}
													else
													{
														bool flag117 = itmeClass.FLD_LEVEL >= 60;
														if (flag117)
														{
															bool flag118 = this.VatPham_ThuocTinh_Manh < 4;
															if (flag118)
															{
																this.Vat_Pham_Luc_Phong_Ngu += this.VatPham_ThuocTinh_Manh * 2;
																this.Vat_Pham_Luc_Phong_NguNew += this.VatPham_ThuocTinh_Manh * 2;
															}
															else
															{
																this.Vat_Pham_Luc_Phong_Ngu += 6 + (this.VatPham_ThuocTinh_Manh - 3) * 3;
																this.Vat_Pham_Luc_Phong_NguNew += 6 + (this.VatPham_ThuocTinh_Manh - 3) * 3;
															}
															this.VatPham_ThuocTinh_TangKhaNangHoiPhuc_LaChan += this.method_1(60, this.VatPham_ThuocTinh_Manh);
														}
													}
												}
											}
										}
									}
								}
								break;
							}
							default:
								if (num == 14)
								{
									switch (this.VatPham_ThuocTinh_Manh)
									{
									case 1:
									case 2:
									case 3:
									case 4:
									case 5:
										this.Vat_Pham_Luc_Phong_Ngu += this.VatPham_ThuocTinh_Manh * 3;
										this.Vat_Pham_Luc_Phong_NguNew += this.VatPham_ThuocTinh_Manh * 3;
										break;
									case 6:
									case 7:
									case 8:
									case 9:
										this.Vat_Pham_Luc_Phong_Ngu += 15 + (this.VatPham_ThuocTinh_Manh - 5) * 4;
										this.Vat_Pham_Luc_Phong_NguNew += 15 + (this.VatPham_ThuocTinh_Manh - 5) * 4;
										this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += this.VatPham_ThuocTinh_Manh - 25;
										break;
									case 10:
										this.Vat_Pham_Luc_Phong_Ngu += 37;
										this.Vat_Pham_Luc_Phong_NguNew += 37;
										this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += 30;
										break;
									}
								}
								break;
							}
							break;
						}
						case 3:
						{
							bool flag119 = this.FLD_RESIDE2 == 8;
							if (flag119)
							{
								bool flag120 = itmeClass.FLD_LEVEL >= 140;
								if (flag120)
								{
									this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += this.VatPham_ThuocTinh_Manh * 80;
									this.VatPham_ThuocTinh_TangKhaNangHoiPhuc_LaChan += this.method_1(140, this.VatPham_ThuocTinh_Manh);
								}
								else
								{
									bool flag121 = itmeClass.FLD_LEVEL >= 130;
									if (flag121)
									{
										this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += this.VatPham_ThuocTinh_Manh * 70;
										this.VatPham_ThuocTinh_TangKhaNangHoiPhuc_LaChan += this.method_1(130, this.VatPham_ThuocTinh_Manh);
									}
									else
									{
										bool flag122 = itmeClass.FLD_LEVEL >= 120;
										if (flag122)
										{
											this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += this.VatPham_ThuocTinh_Manh * 60;
											this.VatPham_ThuocTinh_TangKhaNangHoiPhuc_LaChan += this.method_1(120, this.VatPham_ThuocTinh_Manh);
										}
										else
										{
											bool flag123 = itmeClass.FLD_LEVEL >= 115;
											if (flag123)
											{
												this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += this.VatPham_ThuocTinh_Manh * 50;
												this.VatPham_ThuocTinh_TangKhaNangHoiPhuc_LaChan += this.method_1(115, this.VatPham_ThuocTinh_Manh);
											}
											else
											{
												bool flag124 = itmeClass.FLD_LEVEL >= 100;
												if (flag124)
												{
													this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += this.VatPham_ThuocTinh_Manh * 40;
													this.VatPham_ThuocTinh_TangKhaNangHoiPhuc_LaChan += this.method_1(100, this.VatPham_ThuocTinh_Manh);
												}
												else
												{
													bool flag125 = itmeClass.FLD_LEVEL >= 80;
													if (flag125)
													{
														this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += this.VatPham_ThuocTinh_Manh * 15;
														this.VatPham_ThuocTinh_TangKhaNangHoiPhuc_LaChan += this.method_1(80, this.VatPham_ThuocTinh_Manh);
													}
													else
													{
														bool flag126 = itmeClass.FLD_LEVEL >= 60;
														if (flag126)
														{
															this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += this.VatPham_ThuocTinh_Manh * 5;
															this.VatPham_ThuocTinh_TangKhaNangHoiPhuc_LaChan += this.method_1(60, this.VatPham_ThuocTinh_Manh);
														}
													}
												}
											}
										}
									}
								}
							}
							break;
						}
						case 4:
						{
							bool flag127 = this.VatPham_ThuocTinh_Manh >= 100;
							if (flag127)
							{
								this.VatPham_ThuocTinh_Manh = 100;
							}
							bool flag128 = this.VatPham_ThuocTinh_Manh > 1;
							if (flag128)
							{
								bool flag129 = (this.VatPham_ThuocTinh_Manh & 1) == 1;
								if (flag129)
								{
									this.Vat_Pham_Luc_Phong_Ngu += (this.VatPham_ThuocTinh_Manh - 1) / 2 + 5;
									this.Vat_Pham_Luc_Phong_NguNew += (this.VatPham_ThuocTinh_Manh - 1) / 2 + 5;
									this.Vat_Pham_Luc_Cong_Kich += (this.VatPham_ThuocTinh_Manh - 1) / 2 + 5;
									this.Vat_Pham_Luc_Cong_KichMAX += (this.VatPham_ThuocTinh_Manh - 1) / 2 + 5;
									this.Vat_Pham_Luc_Cong_KichNew += (this.VatPham_ThuocTinh_Manh - 1) / 2 + 5;
									this.Vat_Pham_Luc_Cong_KichMaxNew += (this.VatPham_ThuocTinh_Manh - 1) / 2 + 5;
									this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += (this.VatPham_ThuocTinh_Manh - 1) / 2 * 10;
									this.VatPham_ThuocTinh_ThuHoach_DuocTienTai_GiaTang += (this.VatPham_ThuocTinh_Manh - 1) * 2;
								}
								else
								{
									this.Vat_Pham_Luc_Phong_Ngu += this.VatPham_ThuocTinh_Manh / 2 + 5;
									this.Vat_Pham_Luc_Phong_NguNew += this.VatPham_ThuocTinh_Manh / 2 + 5;
									this.Vat_Pham_Luc_Cong_Kich += this.VatPham_ThuocTinh_Manh / 2 + 5;
									this.Vat_Pham_Luc_Cong_KichMAX += this.VatPham_ThuocTinh_Manh / 2 + 5;
									this.Vat_Pham_Luc_Cong_KichNew += this.VatPham_ThuocTinh_Manh / 2 + 5;
									this.Vat_Pham_Luc_Cong_KichMaxNew += this.VatPham_ThuocTinh_Manh / 2 + 5;
									this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += this.VatPham_ThuocTinh_Manh / 2 * 10;
									this.VatPham_ThuocTinh_ThuHoach_DuocTienTai_GiaTang += this.VatPham_ThuocTinh_Manh * 2;
								}
							}
							else
							{
								this.Vat_Pham_Luc_Phong_Ngu += 5;
								this.Vat_Pham_Luc_Phong_NguNew += 5;
							}
							break;
						}
						case 5:
						{
							int fld_MAGIC = this.FLD_MAGIC2;
							Form1.WriteLine(3, "Updata Chi so tan cong phong thu cho Heavenpet");
							Form1.WriteLine(3, "Vat_Pham_Luc_Phong_NguNew " + ((int)this.Get_ThongSo_HeavenPet(itmeClass.FLD_PID, this.VatPham_ThuocTinh_Manh, fld_MAGIC, 1)).ToString());
							bool flag130 = this.VatPham_ThuocTinh_Manh_Loai_Hinh == 5;
							if (flag130)
							{
								bool flag131 = this.VatPham_ThuocTinh_Manh >= 99;
								if (flag131)
								{
									this.VatPham_ThuocTinh_Manh = 99;
								}
								bool flag132 = this.VatPham_ThuocTinh_Manh > 1;
								if (flag132)
								{
									this.Vat_Pham_Luc_Phong_Ngu = (int)this.Get_ThongSo_HeavenPet(itmeClass.FLD_PID, this.VatPham_ThuocTinh_Manh, fld_MAGIC, 1);
									this.Vat_Pham_Luc_Phong_NguNew = (int)this.Get_ThongSo_HeavenPet(itmeClass.FLD_PID, this.VatPham_ThuocTinh_Manh, fld_MAGIC, 1);
									this.Vat_Pham_Luc_Cong_Kich = (int)this.Get_ThongSo_HeavenPet(itmeClass.FLD_PID, this.VatPham_ThuocTinh_Manh, fld_MAGIC, 1);
									this.Vat_Pham_Chong_Lai_Quai_Luc_Phong_Ngu = (int)this.Get_ThongSo_HeavenPet(itmeClass.FLD_PID, this.VatPham_ThuocTinh_Manh, fld_MAGIC, 2);
									this.Vat_Pham_Chong_Lai_Quai_Luc_Cong_Kich = (int)this.Get_ThongSo_HeavenPet(itmeClass.FLD_PID, this.VatPham_ThuocTinh_Manh, fld_MAGIC, 2);
									this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang = (int)this.Get_ThongSo_HeavenPet(itmeClass.FLD_PID, this.VatPham_ThuocTinh_Manh, fld_MAGIC, 3);
								}
							}
							break;
						}
						}
						break;
					case 9:
					{
						this.VatPham_ThuocTinh_Manh_Loai_Hinh = int.Parse(ysqh.Substring(ysqh.Length - 9, 1));
						this.VatPham_ThuocTinh_Manh = int.Parse(ysqh.Substring(ysqh.Length - 3, 3));
						bool flag133 = this.VatPham_ThuocTinh_Manh_Loai_Hinh == 4;
						if (flag133)
						{
							bool flag134 = this.VatPham_ThuocTinh_Manh >= 100;
							if (flag134)
							{
								this.VatPham_ThuocTinh_Manh = 100;
							}
							bool flag135 = this.VatPham_ThuocTinh_Manh > 1;
							if (flag135)
							{
								bool flag136 = (this.VatPham_ThuocTinh_Manh & 1) == 1;
								if (flag136)
								{
									this.Vat_Pham_Luc_Phong_Ngu += (this.VatPham_ThuocTinh_Manh - 1) / 2 + 5;
									this.Vat_Pham_Luc_Phong_NguNew += (this.VatPham_ThuocTinh_Manh - 1) / 2 + 5;
									this.Vat_Pham_Luc_Cong_Kich += (this.VatPham_ThuocTinh_Manh - 1) / 2 + 5;
									this.Vat_Pham_Luc_Cong_KichMAX += (this.VatPham_ThuocTinh_Manh - 1) / 2 + 5;
									this.Vat_Pham_Luc_Cong_KichNew += (this.VatPham_ThuocTinh_Manh - 1) / 2 + 5;
									this.Vat_Pham_Luc_Cong_KichMaxNew += (this.VatPham_ThuocTinh_Manh - 1) / 2 + 5;
									this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += (this.VatPham_ThuocTinh_Manh - 1) / 2 * 10;
									this.VatPham_ThuocTinh_ThuHoach_DuocTienTai_GiaTang += (this.VatPham_ThuocTinh_Manh - 1) * 2;
								}
								else
								{
									this.Vat_Pham_Luc_Phong_Ngu += this.VatPham_ThuocTinh_Manh / 2 + 5;
									this.Vat_Pham_Luc_Phong_NguNew += this.VatPham_ThuocTinh_Manh / 2 + 5;
									this.Vat_Pham_Luc_Cong_Kich += this.VatPham_ThuocTinh_Manh / 2 + 5;
									this.Vat_Pham_Luc_Cong_KichMAX += this.VatPham_ThuocTinh_Manh / 2 + 5;
									this.Vat_Pham_Luc_Cong_KichNew += this.VatPham_ThuocTinh_Manh / 2 + 5;
									this.Vat_Pham_Luc_Cong_KichMaxNew += this.VatPham_ThuocTinh_Manh / 2 + 5;
									this.VatPham_ThuocTinh_SinhMenhLuc_GiaTang += this.VatPham_ThuocTinh_Manh / 2 * 10;
									this.VatPham_ThuocTinh_ThuHoach_DuocTienTai_GiaTang += this.VatPham_ThuocTinh_Manh * 2;
								}
							}
							else
							{
								this.Vat_Pham_Luc_Phong_Ngu += 5;
								this.Vat_Pham_Luc_Phong_NguNew += 5;
							}
						}
						break;
					}
					case 10:
					{
						this.Get_Element_Type = int.Parse(ysqh.Substring(ysqh.Length - 4, 1));
						this.Get_Element_Level = int.Parse(ysqh.Substring(ysqh.Length - 3, 1)) + 1;
						this.VatPham_ThuocTinh_Manh_Loai_Hinh = int.Parse(ysqh.Substring(ysqh.Length - 8, 1));
						this.VatPham_ThuocTinh_Manh = int.Parse(ysqh.Substring(ysqh.Length - 2, 2));
						bool flag137 = this.VatPham_ThuocTinh_Manh_Loai_Hinh == 1;
						if (flag137)
						{
							bool flag138 = itmeClass.FLD_RESIDE2 == 4;
							if (flag138)
							{
								this.DatDuocVuKhiThuocTinh(itmeClass);
								bool flag139 = this.VatPham_ThuocTinh_Manh > 5 && this.Get_Element_Type != 0;
								if (flag139)
								{
									this.Get_Element_Level += this.VatPham_ThuocTinh_Manh - 5;
								}
								int num3 = 1;
								bool flag140 = TriggerAttributePromotion == 2;
								if (flag140)
								{
									num3 = 2;
								}
								bool flag141 = this.Get_Element_Type != 0 && this.Get_Element_Level > 0;
								if (flag141)
								{
									switch (this.Get_Element_Type)
									{
									case 1:
										this.VatPham_ThuocTinh_GiamXuong_TiLePhanTram_PhongNgu = (double)this.Get_Element_Level * 0.005 * (double)num3;
										break;
									case 2:
										this.VatPham_ThuocTinh_BanDau_HoaPhanNo_XacSuat_TiLe_PhanTram = (double)(this.Get_Element_Level * num3);
										break;
									case 3:
										this.VatPham_ThuocTinh_GiaTang_TiLe_PhanTram_TrungDich += (double)this.Get_Element_Level * 0.01 * (double)num3;
										break;
									case 4:
										this.VatPham_ThuocTinh_VoCong_LucCongKich += (int)((double)this.Get_Element_Level * 0.5) * num3;
										this.VatPham_ThuocTinh_VoCong_LucCongKichNew += (int)((double)this.Get_Element_Level * 0.5) * num3;
										break;
									case 5:
										this.VatPham_ThuocTinh_ThemVao_MucThuongTon += this.Get_Element_Level * 3 * num3;
										break;
									case 6:
										this.VatPham_ThuocTinh_ThemVao_TrungDoc_TiLe_TiLePhanTram += (double)this.Get_Element_Level * 0.01 * (double)num3;
										this.Vat_Pham_Luc_Cong_Kich += this.Get_Element_Level * 3 * num3;
										this.Vat_Pham_Luc_Cong_KichMAX += this.Get_Element_Level * 3 * num3;
										this.Vat_Pham_Luc_Cong_KichNew += this.Get_Element_Level * 3 * num3;
										this.Vat_Pham_Luc_Cong_KichMaxNew += this.Get_Element_Level * 3 * num3;
										break;
									}
								}
							}
						}
						else
						{
							bool flag142 = this.VatPham_ThuocTinh_Manh_Loai_Hinh == 2 && itmeClass.FLD_RESIDE2 == 1;
							if (flag142)
							{
								this.DatDuocYPhucThuocTinh(itmeClass);
								this.DatDuocVatPhamShield(itmeClass, this.VatPham_ThuocTinh_Manh);
								int num4 = 1;
								bool flag143 = TriggerAttributePromotion == 1;
								if (flag143)
								{
									num4 = 2;
								}
								bool flag144 = this.Get_Element_Type != 0 && this.Get_Element_Level > 0;
								if (flag144)
								{
									switch (this.Get_Element_Type)
									{
									case 1:
										this.VatPham_ThuocTinh_GiamXuong_TiLePhanTram_CongKich = (double)this.Get_Element_Level * 0.01 * (double)num4;
										break;
									case 2:
										this.VatPham_ThuocTinh_PhanNo_GiaTri_GiaTang = this.Get_Element_Level * num4;
										break;
									case 3:
										this.VatPham_ThuocTinh_Gia_Tang_TiLe_PhanTram_NeTranh += (double)this.Get_Element_Level * 0.01 * (double)num4;
										break;
									case 4:
										this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang += this.Get_Element_Level * 8 * num4;
										this.VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew += this.Get_Element_Level * 4 * num4;
										break;
									case 5:
										this.Vat_Pham_Luc_Phong_Ngu += this.Get_Element_Level * 3 * num4;
										this.Vat_Pham_Luc_Phong_NguNew += this.Get_Element_Level * 3 * num4;
										break;
									case 6:
										this.VatPham_ThuocTinh_ThemVao_TrungDoc_TiLe_TiLePhanTram += (double)this.Get_Element_Level * 0.01 * (double)num4;
										break;
									}
								}
							}
						}
						break;
					}
					}
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "DatDuocCuongHoa   error：" + ((ex != null) ? ex.ToString() : null));
			}
		}

		// Token: 0x06001B45 RID: 6981 RVA: 0x002130C4 File Offset: 0x002112C4
		public double Get_ThongSo_HeavenPet(int PID, int cuonghoa, int tienhoa, int type)
		{
			bool flag = cuonghoa > 0;
			double num4;
			if (flag)
			{
				double num = 0.0;
				double num2 = 0.0;
				double num3 = 0.0;
				switch (PID)
				{
				case 1000001170:
					num = 1.0;
					num2 = 1.0;
					num3 = 10.0;
					break;
				case 1000001171:
					num = 1.0;
					num2 = 0.9;
					num3 = 8.0;
					break;
				case 1000001172:
					num = 1.0;
					num2 = 0.55;
					num3 = 1.0;
					break;
				case 1000001173:
					num = 1.0;
					num2 = 0.6;
					num3 = 2.0;
					break;
				case 1000001174:
					num = 1.0;
					num2 = 0.5;
					num3 = 0.0;
					break;
				case 1000001175:
					num = 1.0;
					num2 = 0.8;
					num3 = 6.0;
					break;
				}
				switch (tienhoa)
				{
				case 1:
					num *= 1.2;
					num2 *= 2.0;
					break;
				case 2:
					num *= 1.5;
					num2 *= 4.0;
					break;
				case 3:
					num *= 2.0;
					num2 *= 8.0;
					break;
				default:
					num *= 1.0;
					num2 *= 1.0;
					break;
				}
				switch (type)
				{
				case 1:
					num4 = (4.0 + (double)cuonghoa * 0.5) * num;
					break;
				case 2:
					num4 = (8.0 + 2.0 * ((double)cuonghoa * 0.5)) * num2;
					break;
				case 3:
				{
					double num5 = num3 + (double)cuonghoa * 0.5 * 10.0;
					num4 = num5;
					break;
				}
				default:
					num4 = 0.0;
					break;
				}
			}
			else
			{
				num4 = 0.0;
			}
			return num4;
		}

		// Token: 0x0400136D RID: 4973
		public bool Lock_Move;

		// Token: 0x0400136E RID: 4974
		private bool _Vat_Pham_Khoa_Lai;

		// Token: 0x0400136F RID: 4975
		private string _VatPhamstring;

		// Token: 0x04001370 RID: 4976
		private int _VatPhamViTri;

		// Token: 0x04001371 RID: 4977
		private byte[] _VatPham_byte;

		// Token: 0x04001372 RID: 4978
		private Itimesx _ThuocTinh1;

		// Token: 0x04001373 RID: 4979
		private Itimesx _ThuocTinh2;

		// Token: 0x04001374 RID: 4980
		private Itimesx _ThuocTinh3;

		// Token: 0x04001375 RID: 4981
		private Itimesx _ThuocTinh4;

		// Token: 0x04001376 RID: 4982
		private int _Vat_Pham_Luc_Phong_Ngu;

		// Token: 0x04001377 RID: 4983
		private int _Vat_Pham_Chong_Lai_Quai_Luc_Phong_Ngu;

		// Token: 0x04001378 RID: 4984
		private int _Vat_Pham_Chong_Lai_Quai_Luc_Cong_Kich;

		// Token: 0x04001379 RID: 4985
		private int _Vat_Pham_Trung_Cap_Phu_Hon_ThemVao_ThucTinh;

		// Token: 0x0400137A RID: 4986
		private int _Vat_Pham_Luc_Cong_Kich;

		// Token: 0x0400137B RID: 4987
		private int _Vat_Pham_Luc_Cong_KichMAX;

		// Token: 0x0400137C RID: 4988
		private int _VatPham_ThuocTinh_LaChan_GiaTang;

		// Token: 0x0400137D RID: 4989
		private int _VatPham_ThuocTinh_Manh_Loai_Hinh;

		// Token: 0x0400137E RID: 4990
		private int _VatPham_ThuocTinh_Manh;

		// Token: 0x0400137F RID: 4991
		private int _Get_Element_Type;

		// Token: 0x04001380 RID: 4992
		private int _Get_Element_Level;

		// Token: 0x04001381 RID: 4993
		private int _VatPham_ThuocTinh_LucCongKich_GiaTang;

		// Token: 0x04001382 RID: 4994
		private int _Vat_Pham_Luc_Cong_KichNew;

		// Token: 0x04001383 RID: 4995
		private int _Vat_Pham_Luc_Cong_KichMaxNew;

		// Token: 0x04001384 RID: 4996
		private int _VatPham_ThuocTinh_LucPhongNgu_GiaTang;

		// Token: 0x04001385 RID: 4997
		private int _Vat_Pham_Luc_Phong_NguNew;

		// Token: 0x04001386 RID: 4998
		private int _VatPham_ThuocTinh_SinhMenhLuc_GiaTang;

		// Token: 0x04001387 RID: 4999
		private int _VatPham_ThuocTinh_TangKhaNangHoiPhuc_LaChan;

		// Token: 0x04001388 RID: 5000
		private int _VatPham_ThuocTinh_NoiCong_Luc_GiaTang;

		// Token: 0x04001389 RID: 5001
		private int _VatPham_ThuocTinh_TiLeChinhXac_GiaTang;

		// Token: 0x0400138A RID: 5002
		private int _VatPham_ThuocTinh_NeTranh_Suat_GiaTang;

		// Token: 0x0400138B RID: 5003
		private int _VatPham_ThuocTinh_VoCong_LucCongKich;

		// Token: 0x0400138C RID: 5004
		private int _VatPham_ThuocTinh_VoCong_LucCongKichNew;

		// Token: 0x0400138D RID: 5005
		private double _VatPham_ThuocTinh_GiamXuong_TiLePhanTram_CongKich;

		// Token: 0x0400138E RID: 5006
		private double _VatPham_ThuocTinh_GiamXuong_TiLePhanTram_PhongNgu;

		// Token: 0x0400138F RID: 5007
		private double _VatPham_ThuocTinh_GiaTang_TiLe_PhanTram_TrungDich;

		// Token: 0x04001390 RID: 5008
		private double _VatPham_ThuocTinh_Gia_Tang_TiLe_PhanTram_NeTranh;

		// Token: 0x04001391 RID: 5009
		private double _VatPham_ThuocTinh_BanDau_HoaPhanNo_XacSuat_TiLe_PhanTram;

		// Token: 0x04001392 RID: 5010
		private int _VatPham_ThuocTinh_PhanNo_GiaTri_GiaTang;

		// Token: 0x04001393 RID: 5011
		private int _VatPham_ThuocTinh_ToanBo_KhiCong_DangCap_GiaTang;

		// Token: 0x04001394 RID: 5012
		private int _VatPham_ThuocTinh_GiamDi_NeTranh_DoiThu;

		// Token: 0x04001395 RID: 5013
		private int _VatPham_ThuocTinh_ThemVao_DAO_LucPhachHoaSon;

		// Token: 0x04001396 RID: 5014
		private int _VatPham_ThuocTinh_ThemVao_DAO_NhiepHonNhatKich;

		// Token: 0x04001397 RID: 5015
		private int _VatPham_ThuocTinh_ThemVao_DAO_LienHoanPhiVu;

		// Token: 0x04001398 RID: 5016
		private int _VatPham_ThuocTinh_ThemVao_ThangThien_3_HoaLong_ChiHoa;

		// Token: 0x04001399 RID: 5017
		private int _VatPham_ThuocTinh_ThemVao_DAO_CuongPhong_VanPha;

		// Token: 0x0400139A RID: 5018
		private int _VatPham_ThuocTinh_ThemVao_DAO_TuLuong_ThienCan;

		// Token: 0x0400139B RID: 5019
		private int _VatPham_ThuocTinh_ThemVao_DAO_BaKhi_PhaGiap;

		// Token: 0x0400139C RID: 5020
		private int _VatPham_ThuocTinh_ThemVao_DAO_ChanVu_TuyetKich;

		// Token: 0x0400139D RID: 5021
		private int _VatPham_ThuocTinh_ThemVao_DAO_AmAnh_TuyetSat;

		// Token: 0x0400139E RID: 5022
		private int _VatPham_ThuocTinh_ThemVao_DAO_OnNhu_ThaiSon;

		// Token: 0x0400139F RID: 5023
		private int _VatPham_ThuocTinh_ThemVao_DAO_LuuQuang_LoanVu;

		// Token: 0x040013A0 RID: 5024
		private int _VatPham_ThuocTinh_ThemVao_DAO_ManhLongSatTran;

		// Token: 0x040013A1 RID: 5025
		private int _VatPham_ThuocTinh_ThemVao_KIEM_TruongHong_QuanNhat;

		// Token: 0x040013A2 RID: 5026
		private int _VatPham_ThuocTinh_ThemVao_KIEM_BachBien_ThanHanh;

		// Token: 0x040013A3 RID: 5027
		private int _VatPham_ThuocTinh_ThemVao_KIEM_LienHoanPhiVu;

		// Token: 0x040013A4 RID: 5028
		private int _VatPham_ThuocTinh_ThemVao_KIEM_PhaThien_NhatKiem;

		// Token: 0x040013A5 RID: 5029
		private int _VatPham_ThuocTinh_ThemVao_KIEM_CuongPhong_VanPha;

		// Token: 0x040013A6 RID: 5030
		private int _VatPham_ThuocTinh_ThemVao_ThangThien_1_HoThan_CuongKhi;

		// Token: 0x040013A7 RID: 5031
		private int _VatPham_ThuocTinh_ThemVao_KIEM_DiHoa_TiepMoc;

		// Token: 0x040013A8 RID: 5032
		private int _VatPham_ThuocTinh_ThemVao_KIEM_HoiLieu_ThanPhap;

		// Token: 0x040013A9 RID: 5033
		private int _VatPham_ThuocTinh_ThemVao_KIEM_NoHai_CuongLan;

		// Token: 0x040013AA RID: 5034
		private int _VatPham_ThuocTinh_ThemVao_KIEM_TrungQuan_NhatNo;

		// Token: 0x040013AB RID: 5035
		private int _VatPham_ThuocTinh_ThemVao_KIEM_VoKien_BatToi;

		// Token: 0x040013AC RID: 5036
		private int _VatPham_ThuocTinh_ThemVao_KIEM_ThuaThang_TruyKich;

		// Token: 0x040013AD RID: 5037
		private int _VatPham_ThuocTinh_ThemVao_THUONG_KimChung_TraoKhi;

		// Token: 0x040013AE RID: 5038
		private int _VatPham_ThuocTinh_ThemVao_THUONG_VanKhi_LieuThuong;

		// Token: 0x040013AF RID: 5039
		private int _VatPham_ThuocTinh_ThemVao_THUONG_LienHoanPhiVu;

		// Token: 0x040013B0 RID: 5040
		private int _VatPham_ThuocTinh_ThemVao_ThangThien_3_NoYChiHoa;

		// Token: 0x040013B1 RID: 5041
		private int _VatPham_ThuocTinh_ThemVao_THUONG_CuongPhong_VanPha;

		// Token: 0x040013B2 RID: 5042
		private int _VatPham_ThuocTinh_ThemVao_THUONG_HoanhLuyenThaiBao;

		// Token: 0x040013B3 RID: 5043
		private int _VatPham_ThuocTinh_ThemVao_THUONG_CanKhonNaDi;

		// Token: 0x040013B4 RID: 5044
		private int _VatPham_ThuocTinh_ThemVao_THUONG_LinhGiapHoThan;

		// Token: 0x040013B5 RID: 5045
		private int _VatPham_ThuocTinh_ThemVao_THUONG_CuongThanHangThe;

		// Token: 0x040013B6 RID: 5046
		private int _VatPham_ThuocTinh_ThemVao_THUONG_ChuyenThuViCong;

		// Token: 0x040013B7 RID: 5047
		private int _VatPham_ThuocTinh_ThemVao_THUONG_MatNhatCuongVu;

		// Token: 0x040013B8 RID: 5048
		private int _VatPham_ThuocTinh_ThemVao_THUONG_NoYChiHong;

		// Token: 0x040013B9 RID: 5049
		private int _VatPham_ThuocTinh_ThemVao_CUNG_BachBoXuyenDuong;

		// Token: 0x040013BA RID: 5050
		private int _VatPham_ThuocTinh_ThemVao_CUNG_LiepUngChiNhan;

		// Token: 0x040013BB RID: 5051
		private int _VatPham_ThuocTinh_ThemVao_CUNG_NgungThanTuKhi;

		// Token: 0x040013BC RID: 5052
		private int _VatPham_ThuocTinh_ThemVao_CUNG_HoiLuuChanKhi;

		// Token: 0x040013BD RID: 5053
		private int _VatPham_ThuocTinh_ThemVao_CUNG_CuongPhong_VanPha;

		// Token: 0x040013BE RID: 5054
		private int _VatPham_ThuocTinh_ThemVao_CUNG_ChinhBanBoiNguyen;

		// Token: 0x040013BF RID: 5055
		private int _VatPham_ThuocTinh_ThemVao_CUNG_TamThanNgungTu;

		// Token: 0x040013C0 RID: 5056
		private int _VatPham_ThuocTinh_ThemVao_CUNG_LuuTinhTamThi;

		// Token: 0x040013C1 RID: 5057
		private int _VatPham_ThuocTinh_ThemVao_CUNG_NhueLoiChiTien;

		// Token: 0x040013C2 RID: 5058
		private int _VatPham_ThuocTinh_ThemVao_CUNG_VoMinhAmThi;

		// Token: 0x040013C3 RID: 5059
		private int _VatPham_ThuocTinh_ThemVao_CUNG_TriMenhTuyetSat;

		// Token: 0x040013C4 RID: 5060
		private int _VatPham_ThuocTinh_ThemVao_DAIPHU_VanKhiHanhTam;

		// Token: 0x040013C5 RID: 5061
		private int _VatPham_ThuocTinh_ThemVao_DAIPHU_ThaiCucTamPhap;

		// Token: 0x040013C6 RID: 5062
		private int _VatPham_ThuocTinh_ThemVao_DAIPHU_TheHuyetBoiTang;

		// Token: 0x040013C7 RID: 5063
		private int _VatPham_ThuocTinh_ThemVao_DAIPHU_TayTuyDichKinh;

		// Token: 0x040013C8 RID: 5064
		private int _VatPham_ThuocTinh_ThemVao_DAIPHU_DieuThuHoiXuan;

		// Token: 0x040013C9 RID: 5065
		private int _VatPham_ThuocTinh_ThemVao_DAIPHU_TruongCongCongKich;

		// Token: 0x040013CA RID: 5066
		private int _VatPham_ThuocTinh_ThemVao_DAIPHU_HapTinhDaiPhap;

		// Token: 0x040013CB RID: 5067
		private int _VatPham_ThuocTinh_ThemVao_DAIPHU_ChanVu_TuyetKich;

		// Token: 0x040013CC RID: 5068
		private int _VatPham_ThuocTinh_ThemVao_ThangThien_1_HoThanKhiGiap;

		// Token: 0x040013CD RID: 5069
		private int _VatPham_ThuocTinh_ThemVao_DAIPHU_CuuThienChanKhi;

		// Token: 0x040013CE RID: 5070
		private int _VatPham_ThuocTinh_ThemVao_DAIPHU_CuongYHoThe;

		// Token: 0x040013CF RID: 5071
		private int _VatPham_ThuocTinh_ThemVao_DAIPHU_VoTrungSinhHuu;

		// Token: 0x040013D0 RID: 5072
		private int _VatPham_ThuocTinh_ThemVao_NINJA__KinhKhaChiNo;

		// Token: 0x040013D1 RID: 5073
		private int _VatPham_ThuocTinh_ThemVao_NINJA__TamHoaTuDinh;

		// Token: 0x040013D2 RID: 5074
		private int _VatPham_ThuocTinh_ThemVao_NINJA__LienHoanPhiVu;

		// Token: 0x040013D3 RID: 5075
		private int _VatPham_ThuocTinh_ThemVao_NINJA__NhatChieuTanSat;

		// Token: 0x040013D4 RID: 5076
		private int _VatPham_ThuocTinh_ThemVao_NINJA__TamThanNgungTu;

		// Token: 0x040013D5 RID: 5077
		private int _VatPham_ThuocTinh_ThemVao_NINJA__TriThuTuyetMenh;

		// Token: 0x040013D6 RID: 5078
		private int _VatPham_ThuocTinh_ThemVao_NINJA__TienPhatCheNhan;

		// Token: 0x040013D7 RID: 5079
		private int _VatPham_ThuocTinh_ThemVao_NINJA__ThienChuVanThu;

		// Token: 0x040013D8 RID: 5080
		private int _VatPham_ThuocTinh_ThemVao_NINJA__LienTieuDaiDa;

		// Token: 0x040013D9 RID: 5081
		private int _VatPham_ThuocTinh_ThemVao_NINJA__KiemNhanLoanVu;

		// Token: 0x040013DA RID: 5082
		private int _VatPham_ThuocTinh_ThemVao_NINJA__DiNoHoanNo;

		// Token: 0x040013DB RID: 5083
		private int _VatPham_ThuocTinh_ThemVao_CAMSU_ChienMaBonDang;

		// Token: 0x040013DC RID: 5084
		private int _VatPham_ThuocTinh_ThemVao_CAMSU_ThuGiangDaBac;

		// Token: 0x040013DD RID: 5085
		private int _VatPham_ThuocTinh_ThemVao_CAMSU_ThanhTamPhoThien;

		// Token: 0x040013DE RID: 5086
		private int _VatPham_ThuocTinh_ThemVao_CAMSU_DuongQuanTamDiep;

		// Token: 0x040013DF RID: 5087
		private int _VatPham_ThuocTinh_ThemVao_CAMSU_HanCungThuNguyet;

		// Token: 0x040013E0 RID: 5088
		private int _VatPham_ThuocTinh_ThemVao_CAMSU_CaoSonLuuThuy;

		// Token: 0x040013E1 RID: 5089
		private int _VatPham_ThuocTinh_ThemVao_CAMSU_NhacDuongTamTuy;

		// Token: 0x040013E2 RID: 5090
		private int _VatPham_ThuocTinh_ThemVao_CAMSU_MaiHoaTamLong;

		// Token: 0x040013E3 RID: 5091
		private int _VatPham_ThuocTinh_ThemVao_CAMSU_LoanPhuongHoaMinh;

		// Token: 0x040013E4 RID: 5092
		private int _VatPham_ThuocTinh_ThemVao_CAMSU_DuongMinhXuanHieu;

		// Token: 0x040013E5 RID: 5093
		private int _VatPham_ThuocTinh_ThemVao_CAMSU_TieuTuongVuDa;

		// Token: 0x040013E6 RID: 5094
		private int _VatPham_ThuocTinh_ThemVao_HanBaoQuan_LucPhachHoaSon;

		// Token: 0x040013E7 RID: 5095
		private int _VatPham_ThuocTinh_ThemVao_HanBaoQuan_NhiepHonNhatKich;

		// Token: 0x040013E8 RID: 5096
		private int _VatPham_ThuocTinh_ThemVao_HanBaoQuan_ThienMaCuongHuyet;

		// Token: 0x040013E9 RID: 5097
		private int _VatPham_ThuocTinh_ThemVao_HanBaoQuan_BachBien_ThanHanh;

		// Token: 0x040013EA RID: 5098
		private int _VatPham_ThuocTinh_ThemVao_HanBaoQuan_CuongPhong_VanPha;

		// Token: 0x040013EB RID: 5099
		private int _VatPham_ThuocTinh_ThemVao_HanBaoQuan_TruyCotHapNguyen;

		// Token: 0x040013EC RID: 5100
		private int _VatPham_ThuocTinh_ThemVao_HanBaoQuan_BaKhi_PhaGiap;

		// Token: 0x040013ED RID: 5101
		private int _VatPham_ThuocTinh_ThemVao_HanBaoQuan_ChanVu_TuyetKich;

		// Token: 0x040013EE RID: 5102
		private int _VatPham_ThuocTinh_ThemVao_HanBaoQuan_AmAnh_TuyetSat;

		// Token: 0x040013EF RID: 5103
		private int _VatPham_ThuocTinh_ThemVao_HanBaoQuan_HoaLongVanDinh;

		// Token: 0x040013F0 RID: 5104
		private int _VatPham_ThuocTinh_ThemVao_HanBaoQuan_LuuQuang_LoanVu;

		// Token: 0x040013F1 RID: 5105
		private int _VatPham_ThuocTinh_ThemVao_DamHoaLien_TruongHong_QuanNhat;

		// Token: 0x040013F2 RID: 5106
		private int _VatPham_ThuocTinh_ThemVao_DamHoaLien_BachBien_ThanHanh;

		// Token: 0x040013F3 RID: 5107
		private int _VatPham_ThuocTinh_ThemVao_DamHoaLien_New_LienHoanPhiVu;

		// Token: 0x040013F4 RID: 5108
		private int _VatPham_ThuocTinh_ThemVao_DamHoaLien_ChieuThucTanPhap;

		// Token: 0x040013F5 RID: 5109
		private int _VatPham_ThuocTinh_ThemVao_DamHoaLien_CuongPhong_VanPha;

		// Token: 0x040013F6 RID: 5110
		private int _VatPham_ThuocTinh_ThemVao_DamHoaLien_HoThan_CuongKhi;

		// Token: 0x040013F7 RID: 5111
		private int _VatPham_ThuocTinh_ThemVao_DamHoaLien_DiHoa_TiepMoc;

		// Token: 0x040013F8 RID: 5112
		private int _VatPham_ThuocTinh_ThemVao_DamHoaLien_TungHoanhVoSong;

		// Token: 0x040013F9 RID: 5113
		private int _VatPham_ThuocTinh_ThemVao_DamHoaLien_HoiLieu_ThanPhap;

		// Token: 0x040013FA RID: 5114
		private int _VatPham_ThuocTinh_ThemVao_DamHoaLien_NoHai_CuongLan;

		// Token: 0x040013FB RID: 5115
		private int _VatPham_ThuocTinh_ThemVao_DamHoaLien_TrungQuan_NhatNo;

		// Token: 0x040013FC RID: 5116
		private int _VatPham_ThuocTinh_ThemVao_ThangThien_1_DonXuatNghichCanh;

		// Token: 0x040013FD RID: 5117
		private int _VatPham_ThuocTinh_ThemVao_ThangThien_2_CungDoMatLo;

		// Token: 0x040013FE RID: 5118
		private int _VatPham_ThuocTinh_ThemVao_ThangThien_4_HongNguyetCuongPhong;

		// Token: 0x040013FF RID: 5119
		private int _VatPham_ThuocTinh_ThemVao_ThangThien_4_DocXaXuatDong;

		// Token: 0x04001400 RID: 5120
		private int _VatPham_ThuocTinh_ThemVao_ThangThien_4_ManNguyetCuongPhong;

		// Token: 0x04001401 RID: 5121
		private int _VatPham_ThuocTinh_ThemVao_ThangThien_4_LietNhatViemViem;

		// Token: 0x04001402 RID: 5122
		private int _VatPham_ThuocTinh_ThemVao_ThangThien_4_TruongHongQuanThien;

		// Token: 0x04001403 RID: 5123
		private int _VatPham_ThuocTinh_ThemVao_ThangThien_4_AiHongBienDa;

		// Token: 0x04001404 RID: 5124
		private int _VatPham_ThuocTinh_ThemVao_ThangThien_DoatMenhLienHoan;

		// Token: 0x04001405 RID: 5125
		private int _VatPham_ThuocTinh_ThemVao_ThangThien_DienQuangThachHoa;

		// Token: 0x04001406 RID: 5126
		private int _VatPham_ThuocTinh_ThemVao_ThangThien_TinhIchCauTinh;

		// Token: 0x04001407 RID: 5127
		private int _VatPham_ThuocTinh_ThemVao_ThangThien_2_ThienDiaDongTho;

		// Token: 0x04001408 RID: 5128
		private int _VatPham_ThuocTinh_ThemVao_ThangThien_3_HoaPhuongLamTrieu;

		// Token: 0x04001409 RID: 5129
		private int _VatPham_ThuocTinh_ThemVao_ThangThien_1_PhaGiapThuHon;

		// Token: 0x0400140A RID: 5130
		private int _VatPham_ThuocTinh_ThemVao_ThangThien_2_DiThoiViTien;

		// Token: 0x0400140B RID: 5131
		private int _VatPham_ThuocTinh_ThemVao_ThangThien_1_TuyetAnhXaHon;

		// Token: 0x0400140C RID: 5132
		private int _VatPham_ThuocTinh_ThemVao_ThangThien_2_ThienQuanApDa;

		// Token: 0x0400140D RID: 5133
		private int _VatPham_ThuocTinh_ThemVao_ThangThien_2_VanVatHoiXuan;

		// Token: 0x0400140E RID: 5134
		private int _VatPham_ThuocTinh_ThemVao_ThangThien_3_ThienNgoaiTamThi;

		// Token: 0x0400140F RID: 5135
		private int _VatPham_ThuocTinh_ThemVao_ThangThien_3_MinhKinhChiThuy;

		// Token: 0x04001410 RID: 5136
		private int _VatPham_ThuocTinh_ThemVao_ThangThien_4_VongMaiThiemHoa;

		// Token: 0x04001411 RID: 5137
		private int _VatPham_ThuocTinh_ThemVao_ThangThien_1_DaMaTrienThan;

		// Token: 0x04001412 RID: 5138
		private int _VatPham_ThuocTinh_ThemVao_ThangThien_2_ThuanThuyThoiChu;

		// Token: 0x04001413 RID: 5139
		private int _VatPham_ThuocTinh_ThemVao_ThangThien_3_VoTinhDaKich;

		// Token: 0x04001414 RID: 5140
		private int _VatPham_ThuocTinh_ThemVao_ThangThien_3_DiNhuKhacCuong;

		// Token: 0x04001415 RID: 5141
		private int _VatPham_ThuocTinh_ThemVao_ThangThien_3_NoiTucHanhTam;

		// Token: 0x04001416 RID: 5142
		private int _VatPham_ThuocTinh_ThemVao_ThangThien_2_ThienMaHoThe;

		// Token: 0x04001417 RID: 5143
		private int _VatPham_ThuocTinh_ThemVao_ThangThien_1_HanhPhongLongVu;

		// Token: 0x04001418 RID: 5144
		private int _VatPham_ThuocTinh_ThemVao_ThangThien_4_HuyenTiChanMach;

		// Token: 0x04001419 RID: 5145
		private int _VatPham_ThuocTinh_ThemVao_ThangThien_3_TuDaThuCa;

		// Token: 0x0400141A RID: 5146
		private int _VatPham_ThuocTinh_ThemVao_ThangThien_2_TamDamAnhNguyet;

		// Token: 0x0400141B RID: 5147
		private int _VatPham_ThuocTinh_ThemVao_ThangThien_1_LucPhachHoaSon;

		// Token: 0x0400141C RID: 5148
		private int _VatPham_ThuocTinh_ThemVao_ThangThien_1_TruongHong_QuanNhat;

		// Token: 0x0400141D RID: 5149
		private int _VatPham_ThuocTinh_ThemVao_ThangThien_1_KimChungCuongKhi;

		// Token: 0x0400141E RID: 5150
		private int _VatPham_ThuocTinh_ThemVao_ThangThien_1_VanKhiHanhTam;

		// Token: 0x0400141F RID: 5151
		private int _VatPham_ThuocTinh_ThemVao_ThangThien_1_ChinhBanBoiNguyen;

		// Token: 0x04001420 RID: 5152
		private int _VatPham_ThuocTinh_ThemVao_ThangThien_1_VanKhi_LieuThuong;

		// Token: 0x04001421 RID: 5153
		private int _VatPham_ThuocTinh_ThemVao_ThangThien_1_BachBien_ThanHanh;

		// Token: 0x04001422 RID: 5154
		private int _VatPham_ThuocTinh_ThemVao_ThangThien_1_CuongPhongThienY;

		// Token: 0x04001423 RID: 5155
		private int _VatPham_ThuocTinh_ThemVao_ThangThien_1_PhiHoaDiemThuy;

		// Token: 0x04001424 RID: 5156
		private int _VatPham_ThuocTinh_ThangCap_XacSuat_ThanhCong;

		// Token: 0x04001425 RID: 5157
		private int _VatPham_ThuocTinh_ThemVao_MucThuongTon;

		// Token: 0x04001426 RID: 5158
		private int _VatPham_ThuocTinh_GiamXuong_MucThuongTon;

		// Token: 0x04001427 RID: 5159
		private double _VatPham_ThuocTinh_ThemVao_TrungDoc_TiLe_TiLePhanTram;

		// Token: 0x04001428 RID: 5160
		private double _VatPham_ThuocTinh_ThemVao_CuongHoa;

		// Token: 0x04001429 RID: 5161
		private int _VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang;

		// Token: 0x0400142A RID: 5162
		private int _VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew;

		// Token: 0x0400142B RID: 5163
		private int _VatPham_ThuocTinh_ThuHoach_DuocTienTai_GiaTang;

		// Token: 0x0400142C RID: 5164
		private int _VatPham_ThuocTinh_TuVong_TonThat_KinhNghiem_GiamBot;

		// Token: 0x0400142D RID: 5165
		private int _VatPham_ThuocTinh_KinhNghiem_ThuHoach_Duoc_GiaTang;

		// Token: 0x0400142E RID: 5166
		private int _VatPham_ThuocTinh_ThemVao_TuHao_KimChungCanhKhi;

		// Token: 0x0400142F RID: 5167
		private int _VatPham_ThuocTinh_ThemVao_TuHao_VanKhiLieuThuong;

		// Token: 0x04001430 RID: 5168
		private int _VatPham_ThuocTinh_ThemVao_TuHao_LienHoanPhiVu;

		// Token: 0x04001431 RID: 5169
		private int _VatPham_ThuocTinh_ThemVao_TuHao_ChanhBanBoiNguyen;

		// Token: 0x04001432 RID: 5170
		private int _VatPham_ThuocTinh_ThemVao_TuHao_CuongPhongVanPha;

		// Token: 0x04001433 RID: 5171
		private int _VatPham_ThuocTinh_ThemVao_TuHao_DiTinhVanThien;

		// Token: 0x04001434 RID: 5172
		private int _VatPham_ThuocTinh_ThemVao_TuHao_ChanVuTuyetKich;

		// Token: 0x04001435 RID: 5173
		private int _VatPham_ThuocTinh_ThemVao_TuHao_PhatNhietKhiDan;

		// Token: 0x04001436 RID: 5174
		private int _VatPham_ThuocTinh_ThemVao_TuHao_DiCongViThu;

		// Token: 0x04001437 RID: 5175
		private int _VatPham_ThuocTinh_ThemVao_TuHao_NhatDiemKichPha;

		// Token: 0x04001438 RID: 5176
		private int _VatPham_ThuocTinh_ThemVao_TuHao_ToiCuongHongDiem;

		// Token: 0x04001439 RID: 5177
		private int _VatPham_ThuocTinh_ThemVao_DieuYen_HapHuyetTienCong;

		// Token: 0x0400143A RID: 5178
		private int _VatPham_ThuocTinh_ThemVao_ThanNu_VanKhiHanhTam;

		// Token: 0x0400143B RID: 5179
		private int _VatPham_ThuocTinh_ThemVao_ThanNu_ThaiCucTamPhap;

		// Token: 0x0400143C RID: 5180
		private int _VatPham_ThuocTinh_ThemVao_ThanNu_ThanLucKichPhat;

		// Token: 0x0400143D RID: 5181
		private int _VatPham_ThuocTinh_ThemVao_ThanNu_SatTinhNghiaKhi;

		// Token: 0x0400143E RID: 5182
		private int _VatPham_ThuocTinh_ThemVao_ThanNu_TayTuyDichCan;

		// Token: 0x0400143F RID: 5183
		private int _VatPham_ThuocTinh_ThemVao_ThanNu_HacHoaManKhai;

		// Token: 0x04001440 RID: 5184
		private int _VatPham_ThuocTinh_ThemVao_ThanNu_DieuThuHoiXuan;

		// Token: 0x04001441 RID: 5185
		private int _VatPham_ThuocTinh_ThemVao_ThanNu_TruongCongKichLuc;

		// Token: 0x04001442 RID: 5186
		private int _VatPham_ThuocTinh_ThemVao_ThanNu_HacHoaTapTrung;

		// Token: 0x04001443 RID: 5187
		private int _VatPham_ThuocTinh_ThemVao_ThanNu_ChanVuTuyetKich;

		// Token: 0x04001444 RID: 5188
		private int _VatPham_ThuocTinh_ThemVao_ThanNu_VanDocBatXam;

		// Token: 0x04001445 RID: 5189
		private int _VatPham_ThuocTinh_ThemVao_QuyenSu_NoHaoNhatThanh;

		// Token: 0x04001446 RID: 5190
		private int _VatPham_ThuocTinh_ThemVao_QuyenSu_VanKhiLieuThuong;

		// Token: 0x04001447 RID: 5191
		private int _VatPham_ThuocTinh_ThemVao_QuyenSu_NgungThanTuKhi;

		// Token: 0x04001448 RID: 5192
		private int _VatPham_ThuocTinh_ThemVao_QuyenSu_CuongPhongVanPha;

		// Token: 0x04001449 RID: 5193
		private int _VatPham_ThuocTinh_ThemVao_QuyenSu_KimCuongBatHoai;

		// Token: 0x0400144A RID: 5194
		private int _VatPham_ThuocTinh_ThemVao_QuyenSu_QuyPhongDienBich;

		// Token: 0x0400144B RID: 5195
		private int _VatPham_ThuocTinh_ThemVao_QuyenSu_VatNgaNhatThe;

		// Token: 0x0400144C RID: 5196
		private int _VatPham_ThuocTinh_ThemVao_QuyenSu_NoTamXuatKich;

		// Token: 0x0400144D RID: 5197
		private int _VatPham_ThuocTinh_ThemVao_QuyenSu_LinhGiapHoThan;

		// Token: 0x0400144E RID: 5198
		private int _VatPham_ThuocTinh_ThemVao_QuyenSu_MaPhuViCham;

		// Token: 0x0400144F RID: 5199
		private int _VatPham_ThuocTinh_ThemVao_QuyenSu_ThienHaCuongPhong;

		// Token: 0x04001450 RID: 5200
		private int _VatPham_ThuocTinh_ThemVao_DieuYen_KichHoatCuongLuc;

		// Token: 0x04001451 RID: 5201
		private int _VatPham_ThuocTinh_ThemVao_DieuYen_HapThuChuongLuc;

		// Token: 0x04001452 RID: 5202
		private int _VatPham_ThuocTinh_ThemVao_DieuYen_BachBienThanHanh;

		// Token: 0x04001453 RID: 5203
		private int _VatPham_ThuocTinh_ThemVao_DieuYen_HuyenVuThanCong;

		// Token: 0x04001454 RID: 5204
		private int _VatPham_ThuocTinh_ThemVao_DieuYen_HuyenVuChiDiem;

		// Token: 0x04001455 RID: 5205
		private int _VatPham_ThuocTinh_ThemVao_DieuYen_HuyenVuCuongKich;

		// Token: 0x04001456 RID: 5206
		private int _VatPham_ThuocTinh_ThemVao_DieuYen_HuyenVuNguyHoa;

		// Token: 0x04001457 RID: 5207
		private int _VatPham_ThuocTinh_ThemVao_DieuYen_HoThanKhoiNguyen;

		// Token: 0x04001458 RID: 5208
		private int _VatPham_ThuocTinh_ThemVao_DieuYen_TatDoThichHoaThan;

		// Token: 0x04001459 RID: 5209
		private int _VatPham_ThuocTinh_ThemVao_DieuYen_NoKhiXungThien;

		// Token: 0x0400145A RID: 5210
		private string _VatPham_ThuocTinh_NhietHuyetThach;

		// Token: 0x0400145B RID: 5211
		private string _VatPham_ThuocTinh_AoChoangBang;

		// Token: 0x0400145C RID: 5212
		private double _VatPham_ThemVao_GiamNeTranh_DoiThu;

		// Token: 0x0400145D RID: 5213
		private int _FLD_RESIDE2;

		// Token: 0x0400145E RID: 5214
		public int _FLD_LEVEL;
	}
}
