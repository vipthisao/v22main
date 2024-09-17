using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using RxjhServer.DbClss;
using RxjhServer.Network;

namespace RxjhServer
{
	// Token: 0x0200010C RID: 268
	public class X_Linh_Thu_Loai : IDisposable
	{
		// Token: 0x170005FC RID: 1532
		// (get) Token: 0x0600172C RID: 5932 RVA: 0x001EEF74 File Offset: 0x001ED174
		// (set) Token: 0x0600172D RID: 5933 RVA: 0x00007969 File Offset: 0x00005B69
		public float NhanVatToaDo_X
		{
			get
			{
				return this._NhanVatToaDo_X;
			}
			set
			{
				this._NhanVatToaDo_X = value;
			}
		}

		// Token: 0x170005FD RID: 1533
		// (get) Token: 0x0600172E RID: 5934 RVA: 0x001EEF8C File Offset: 0x001ED18C
		// (set) Token: 0x0600172F RID: 5935 RVA: 0x00007973 File Offset: 0x00005B73
		public float NhanVatToaDo_Y
		{
			get
			{
				return this._NhanVatToaDo_Y;
			}
			set
			{
				this._NhanVatToaDo_Y = value;
			}
		}

		// Token: 0x170005FE RID: 1534
		// (get) Token: 0x06001730 RID: 5936 RVA: 0x001EEFA4 File Offset: 0x001ED1A4
		// (set) Token: 0x06001731 RID: 5937 RVA: 0x0000797D File Offset: 0x00005B7D
		public float NhanVatToaDo_Z
		{
			get
			{
				return this._NhanVatToaDo_Z;
			}
			set
			{
				this._NhanVatToaDo_Z = value;
			}
		}

		// Token: 0x170005FF RID: 1535
		// (get) Token: 0x06001732 RID: 5938 RVA: 0x001EEFBC File Offset: 0x001ED1BC
		// (set) Token: 0x06001733 RID: 5939 RVA: 0x00007987 File Offset: 0x00005B87
		public int NhanVatToaDo_MAP
		{
			get
			{
				return this._NhanVatToaDo_MAP;
			}
			set
			{
				this._NhanVatToaDo_MAP = value;
			}
		}

		// Token: 0x17000600 RID: 1536
		// (get) Token: 0x06001734 RID: 5940 RVA: 0x001EEFD4 File Offset: 0x001ED1D4
		// (set) Token: 0x06001735 RID: 5941 RVA: 0x00007991 File Offset: 0x00005B91
		public long Id
		{
			get
			{
				return this._Id;
			}
			set
			{
				this._Id = value;
			}
		}

		// Token: 0x17000601 RID: 1537
		// (get) Token: 0x06001736 RID: 5942 RVA: 0x001EEFEC File Offset: 0x001ED1EC
		// (set) Token: 0x06001737 RID: 5943 RVA: 0x0000799B File Offset: 0x00005B9B
		public int Bs
		{
			get
			{
				return this._Bs;
			}
			set
			{
				this._Bs = value;
			}
		}

		// Token: 0x17000602 RID: 1538
		// (get) Token: 0x06001738 RID: 5944 RVA: 0x001EF004 File Offset: 0x001ED204
		// (set) Token: 0x06001739 RID: 5945 RVA: 0x000079A5 File Offset: 0x00005BA5
		public string ZrName
		{
			get
			{
				return this._ZrName;
			}
			set
			{
				this._ZrName = value;
			}
		}

		// Token: 0x17000603 RID: 1539
		// (get) Token: 0x0600173A RID: 5946 RVA: 0x001EF01C File Offset: 0x001ED21C
		// (set) Token: 0x0600173B RID: 5947 RVA: 0x000079AF File Offset: 0x00005BAF
		public string Name
		{
			get
			{
				return this._Name;
			}
			set
			{
				this._Name = value;
			}
		}

		// Token: 0x17000604 RID: 1540
		// (get) Token: 0x0600173C RID: 5948 RVA: 0x001EF034 File Offset: 0x001ED234
		// (set) Token: 0x0600173D RID: 5949 RVA: 0x000079B9 File Offset: 0x00005BB9
		public int FLD_ZCD
		{
			get
			{
				return this._FLD_ZCD;
			}
			set
			{
				this._FLD_ZCD = value;
			}
		}

		// Token: 0x17000605 RID: 1541
		// (get) Token: 0x0600173E RID: 5950 RVA: 0x001EF04C File Offset: 0x001ED24C
		// (set) Token: 0x0600173F RID: 5951 RVA: 0x000079C3 File Offset: 0x00005BC3
		public long FLD_EXP
		{
			get
			{
				return this._FLD_EXP;
			}
			set
			{
				this._FLD_EXP = value;
			}
		}

		// Token: 0x17000606 RID: 1542
		// (get) Token: 0x06001740 RID: 5952 RVA: 0x001EF064 File Offset: 0x001ED264
		// (set) Token: 0x06001741 RID: 5953 RVA: 0x000079CD File Offset: 0x00005BCD
		public long LonNhatKinhNghiem
		{
			get
			{
				return this._LonNhatKinhNghiem;
			}
			set
			{
				this._LonNhatKinhNghiem = value;
			}
		}

		// Token: 0x17000607 RID: 1543
		// (get) Token: 0x06001742 RID: 5954 RVA: 0x001EF07C File Offset: 0x001ED27C
		// (set) Token: 0x06001743 RID: 5955 RVA: 0x000079D7 File Offset: 0x00005BD7
		public long FLD_EXP_MAX
		{
			get
			{
				return this._FLD_EXP_MAX;
			}
			set
			{
				this._FLD_EXP_MAX = value;
			}
		}

		// Token: 0x17000608 RID: 1544
		// (get) Token: 0x06001744 RID: 5956 RVA: 0x001EF094 File Offset: 0x001ED294
		// (set) Token: 0x06001745 RID: 5957 RVA: 0x000079E1 File Offset: 0x00005BE1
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

		// Token: 0x17000609 RID: 1545
		// (get) Token: 0x06001746 RID: 5958 RVA: 0x001EF0AC File Offset: 0x001ED2AC
		// (set) Token: 0x06001747 RID: 5959 RVA: 0x000079EB File Offset: 0x00005BEB
		public int FLD_JOB
		{
			get
			{
				return this._FLD_JOB;
			}
			set
			{
				this._FLD_JOB = value;
			}
		}

		// Token: 0x1700060A RID: 1546
		// (get) Token: 0x06001748 RID: 5960 RVA: 0x001EF0C4 File Offset: 0x001ED2C4
		// (set) Token: 0x06001749 RID: 5961 RVA: 0x000079F5 File Offset: 0x00005BF5
		public int FLD_JOB_LEVEL
		{
			get
			{
				return this._FLD_JOB_LEVEL;
			}
			set
			{
				this._FLD_JOB_LEVEL = value;
			}
		}

		// Token: 0x1700060B RID: 1547
		// (get) Token: 0x0600174A RID: 5962 RVA: 0x001EF0DC File Offset: 0x001ED2DC
		// (set) Token: 0x0600174B RID: 5963 RVA: 0x000079FF File Offset: 0x00005BFF
		public int FLD_HP
		{
			get
			{
				return this._FLD_HP;
			}
			set
			{
				this._FLD_HP = value;
			}
		}

		// Token: 0x1700060C RID: 1548
		// (get) Token: 0x0600174C RID: 5964 RVA: 0x001EF0F4 File Offset: 0x001ED2F4
		// (set) Token: 0x0600174D RID: 5965 RVA: 0x00007A09 File Offset: 0x00005C09
		public int FLD_HP_MAX
		{
			get
			{
				return this._FLD_HP_MAX;
			}
			set
			{
				this._FLD_HP_MAX = value;
			}
		}

		// Token: 0x1700060D RID: 1549
		// (get) Token: 0x0600174E RID: 5966 RVA: 0x001EF10C File Offset: 0x001ED30C
		// (set) Token: 0x0600174F RID: 5967 RVA: 0x00007A13 File Offset: 0x00005C13
		public int FLD_MP
		{
			get
			{
				return this._FLD_MP;
			}
			set
			{
				this._FLD_MP = value;
			}
		}

		// Token: 0x1700060E RID: 1550
		// (get) Token: 0x06001750 RID: 5968 RVA: 0x001EF124 File Offset: 0x001ED324
		// (set) Token: 0x06001751 RID: 5969 RVA: 0x00007A1D File Offset: 0x00005C1D
		public int FLD_MP_MAX
		{
			get
			{
				return this._FLD_MP_MAX;
			}
			set
			{
				this._FLD_MP_MAX = value;
			}
		}

		// Token: 0x1700060F RID: 1551
		// (get) Token: 0x06001752 RID: 5970 RVA: 0x001EF13C File Offset: 0x001ED33C
		// (set) Token: 0x06001753 RID: 5971 RVA: 0x00007A27 File Offset: 0x00005C27
		public int FLD_VatPham_ThemVao_HP
		{
			get
			{
				return this._FLD_VatPham_ThemVao_HP;
			}
			set
			{
				this._FLD_VatPham_ThemVao_HP = value;
			}
		}

		// Token: 0x17000610 RID: 1552
		// (get) Token: 0x06001754 RID: 5972 RVA: 0x001EF154 File Offset: 0x001ED354
		// (set) Token: 0x06001755 RID: 5973 RVA: 0x00007A31 File Offset: 0x00005C31
		public int FLD_VatPham_ThemVao_MP
		{
			get
			{
				return this._FLD_VatPham_ThemVao_MP;
			}
			set
			{
				this._FLD_VatPham_ThemVao_MP = value;
			}
		}

		// Token: 0x17000611 RID: 1553
		// (get) Token: 0x06001756 RID: 5974 RVA: 0x001EF16C File Offset: 0x001ED36C
		public int Beast_BasicallyTheLargest_HP
		{
			get
			{
				return (int)((double)(this.FLD_HP_MAX + this.FLD_VatPham_ThemVao_HP + this.FLD_TrangBi_ThemVao_HP) * (1.0 + this.FLD_ThemVaoTiLePhanTram_HPCaoNhat));
			}
		}

		// Token: 0x17000612 RID: 1554
		// (get) Token: 0x06001757 RID: 5975 RVA: 0x001EF1A8 File Offset: 0x001ED3A8
		public int Beast_BasicallyTheLargest_MP
		{
			get
			{
				return (int)((double)(this.FLD_MP_MAX + this.FLD_VatPham_ThemVao_MP + this.FLD_TrangBi_ThemVao_MP) * (1.0 + this.FLD_ThemVaoTiLePhanTram_MPCaoNhat));
			}
		}

		// Token: 0x17000613 RID: 1555
		// (get) Token: 0x06001758 RID: 5976 RVA: 0x001EF1E4 File Offset: 0x001ED3E4
		public int SpiritBeastCoBanCongKich
		{
			get
			{
				return (int)((double)(this.FLD_CongKich + this.FLD_TrangBi_ThemVao_CongKich) * (1.0 + this.FLD_ThemVaoTiLePhanTram_CongKich));
			}
		}

		// Token: 0x17000614 RID: 1556
		// (get) Token: 0x06001759 RID: 5977 RVA: 0x001EF218 File Offset: 0x001ED418
		public int SpiritBeastCoBanPhongNgu
		{
			get
			{
				return (int)((double)(this.FLD_PhongNgu + this.FLD_TrangBi_ThemVao_PhongNgu) * (1.0 + this.FLD_ThemVaoTiLePhanTram_PhongNgu));
			}
		}

		// Token: 0x17000615 RID: 1557
		// (get) Token: 0x0600175A RID: 5978 RVA: 0x001EF24C File Offset: 0x001ED44C
		public int SpiritBeastCoBanTrungDich
		{
			get
			{
				return (int)((double)(this.FLD_TrungDich + this.FLD_TrangBi_ThemVao_TrungDich) * (1.0 + this.FLD_ThemVaoTiLePhanTram_TrungDich));
			}
		}

		// Token: 0x17000616 RID: 1558
		// (get) Token: 0x0600175B RID: 5979 RVA: 0x001EF280 File Offset: 0x001ED480
		public int SpiritBeastCoBanNeTranh
		{
			get
			{
				return (int)((double)(this.FLD_NeTranh + this.FLD_TrangBi_ThemVao_NeTranh) * (1.0 + this.FLD_ThemVaoTiLePhanTram_NeTranh));
			}
		}

		// Token: 0x17000617 RID: 1559
		// (get) Token: 0x0600175C RID: 5980 RVA: 0x001EF2B4 File Offset: 0x001ED4B4
		// (set) Token: 0x0600175D RID: 5981 RVA: 0x00007A3B File Offset: 0x00005C3B
		public int FLD_TrongLuong
		{
			get
			{
				return this._FLD_TrongLuong;
			}
			set
			{
				this._FLD_TrongLuong = value;
			}
		}

		// Token: 0x17000618 RID: 1560
		// (get) Token: 0x0600175E RID: 5982 RVA: 0x001EF2CC File Offset: 0x001ED4CC
		// (set) Token: 0x0600175F RID: 5983 RVA: 0x00007A45 File Offset: 0x00005C45
		public int FLD_TrongLuong_MAX
		{
			get
			{
				return this._FLD_TrongLuong_MAX;
			}
			set
			{
				this._FLD_TrongLuong_MAX = value;
			}
		}

		// Token: 0x17000619 RID: 1561
		// (get) Token: 0x06001760 RID: 5984 RVA: 0x001EF2E4 File Offset: 0x001ED4E4
		// (set) Token: 0x06001761 RID: 5985 RVA: 0x00007A4F File Offset: 0x00005C4F
		public int FLD_CongKich
		{
			get
			{
				return this._FLD_CongKich;
			}
			set
			{
				this._FLD_CongKich = value;
			}
		}

		// Token: 0x1700061A RID: 1562
		// (get) Token: 0x06001762 RID: 5986 RVA: 0x001EF2FC File Offset: 0x001ED4FC
		// (set) Token: 0x06001763 RID: 5987 RVA: 0x00007A59 File Offset: 0x00005C59
		public int FLD_PhongNgu
		{
			get
			{
				return this._FLD_PhongNgu;
			}
			set
			{
				this._FLD_PhongNgu = value;
			}
		}

		// Token: 0x1700061B RID: 1563
		// (get) Token: 0x06001764 RID: 5988 RVA: 0x001EF314 File Offset: 0x001ED514
		// (set) Token: 0x06001765 RID: 5989 RVA: 0x00007A63 File Offset: 0x00005C63
		public int FLD_TrungDich
		{
			get
			{
				return this._FLD_TrungDich;
			}
			set
			{
				this._FLD_TrungDich = value;
			}
		}

		// Token: 0x1700061C RID: 1564
		// (get) Token: 0x06001766 RID: 5990 RVA: 0x001EF32C File Offset: 0x001ED52C
		// (set) Token: 0x06001767 RID: 5991 RVA: 0x00007A6D File Offset: 0x00005C6D
		public int FLD_NeTranh
		{
			get
			{
				return this._FLD_NeTranh;
			}
			set
			{
				this._FLD_NeTranh = value;
			}
		}

		// Token: 0x1700061D RID: 1565
		// (get) Token: 0x06001768 RID: 5992 RVA: 0x001EF344 File Offset: 0x001ED544
		// (set) Token: 0x06001769 RID: 5993 RVA: 0x00007A77 File Offset: 0x00005C77
		public int CuoiThu
		{
			get
			{
				return this._CuoiThu;
			}
			set
			{
				this._CuoiThu = value;
			}
		}

		// Token: 0x1700061E RID: 1566
		// (get) Token: 0x0600176A RID: 5994 RVA: 0x001EF35C File Offset: 0x001ED55C
		// (set) Token: 0x0600176B RID: 5995 RVA: 0x00007A81 File Offset: 0x00005C81
		public int ThuBay
		{
			get
			{
				return this._ThuBay;
			}
			set
			{
				this._ThuBay = value;
			}
		}

		// Token: 0x1700061F RID: 1567
		// (get) Token: 0x0600176C RID: 5996 RVA: 0x001EF374 File Offset: 0x001ED574
		// (set) Token: 0x0600176D RID: 5997 RVA: 0x00007A8B File Offset: 0x00005C8B
		public int FLD_TrangBi_ThemVao_CongKich
		{
			get
			{
				return this._FLD_TrangBi_ThemVao_CongKich;
			}
			set
			{
				this._FLD_TrangBi_ThemVao_CongKich = value;
			}
		}

		// Token: 0x17000620 RID: 1568
		// (get) Token: 0x0600176E RID: 5998 RVA: 0x001EF38C File Offset: 0x001ED58C
		// (set) Token: 0x0600176F RID: 5999 RVA: 0x00007A95 File Offset: 0x00005C95
		public int FLD_TrangBi_ThemVao_PhongNgu
		{
			get
			{
				return this._FLD_TrangBi_ThemVao_PhongNgu;
			}
			set
			{
				this._FLD_TrangBi_ThemVao_PhongNgu = value;
			}
		}

		// Token: 0x17000621 RID: 1569
		// (get) Token: 0x06001770 RID: 6000 RVA: 0x001EF3A4 File Offset: 0x001ED5A4
		// (set) Token: 0x06001771 RID: 6001 RVA: 0x00007A9F File Offset: 0x00005C9F
		public int FLD_TrangBi_ThemVao_TrungDich
		{
			get
			{
				return this._FLD_TrangBi_ThemVao_TrungDich;
			}
			set
			{
				this._FLD_TrangBi_ThemVao_TrungDich = value;
			}
		}

		// Token: 0x17000622 RID: 1570
		// (get) Token: 0x06001772 RID: 6002 RVA: 0x001EF3BC File Offset: 0x001ED5BC
		// (set) Token: 0x06001773 RID: 6003 RVA: 0x00007AA9 File Offset: 0x00005CA9
		public int FLD_TrangBi_ThemVao_NeTranh
		{
			get
			{
				return this._FLD_TrangBi_ThemVao_NeTranh;
			}
			set
			{
				this._FLD_TrangBi_ThemVao_NeTranh = value;
			}
		}

		// Token: 0x17000623 RID: 1571
		// (get) Token: 0x06001774 RID: 6004 RVA: 0x001EF3D4 File Offset: 0x001ED5D4
		// (set) Token: 0x06001775 RID: 6005 RVA: 0x00007AB3 File Offset: 0x00005CB3
		public int FLD_TrangBi_ThemVao_HP
		{
			get
			{
				return this._FLD_TrangBi_ThemVao_HP;
			}
			set
			{
				this._FLD_TrangBi_ThemVao_HP = value;
			}
		}

		// Token: 0x17000624 RID: 1572
		// (get) Token: 0x06001776 RID: 6006 RVA: 0x001EF3EC File Offset: 0x001ED5EC
		// (set) Token: 0x06001777 RID: 6007 RVA: 0x00007ABD File Offset: 0x00005CBD
		public int FLD_TrangBi_ThemVao_MP
		{
			get
			{
				return this._FLD_TrangBi_ThemVao_MP;
			}
			set
			{
				this._FLD_TrangBi_ThemVao_MP = value;
			}
		}

		// Token: 0x17000625 RID: 1573
		// (get) Token: 0x06001778 RID: 6008 RVA: 0x001EF404 File Offset: 0x001ED604
		// (set) Token: 0x06001779 RID: 6009 RVA: 0x00007AC7 File Offset: 0x00005CC7
		public double FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram
		{
			get
			{
				return this._FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram;
			}
			set
			{
				this._FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram = value;
			}
		}

		// Token: 0x17000626 RID: 1574
		// (get) Token: 0x0600177A RID: 6010 RVA: 0x001EF41C File Offset: 0x001ED61C
		// (set) Token: 0x0600177B RID: 6011 RVA: 0x00007AD1 File Offset: 0x00005CD1
		public double FLD_TrangBi_VoCong_LucPhongNgu_GiaTangTiLePhanTram
		{
			get
			{
				return this._FLD_TrangBi_VoCong_LucPhongNgu_GiaTangTiLePhanTram;
			}
			set
			{
				this._FLD_TrangBi_VoCong_LucPhongNgu_GiaTangTiLePhanTram = value;
			}
		}

		// Token: 0x17000627 RID: 1575
		// (get) Token: 0x0600177C RID: 6012 RVA: 0x001EF434 File Offset: 0x001ED634
		// (set) Token: 0x0600177D RID: 6013 RVA: 0x00007ADB File Offset: 0x00005CDB
		public double FLD_ThemVaoTiLePhanTram_CongKich
		{
			get
			{
				return this._FLD_ThemVaoTiLePhanTram_CongKich;
			}
			set
			{
				this._FLD_ThemVaoTiLePhanTram_CongKich = value;
			}
		}

		// Token: 0x17000628 RID: 1576
		// (get) Token: 0x0600177E RID: 6014 RVA: 0x001EF44C File Offset: 0x001ED64C
		// (set) Token: 0x0600177F RID: 6015 RVA: 0x00007AE5 File Offset: 0x00005CE5
		public double FLD_ThemVaoTiLePhanTram_PhongNgu
		{
			get
			{
				return this._FLD_ThemVaoTiLePhanTram_PhongNgu;
			}
			set
			{
				this._FLD_ThemVaoTiLePhanTram_PhongNgu = value;
			}
		}

		// Token: 0x17000629 RID: 1577
		// (get) Token: 0x06001780 RID: 6016 RVA: 0x001EF464 File Offset: 0x001ED664
		// (set) Token: 0x06001781 RID: 6017 RVA: 0x00007AEF File Offset: 0x00005CEF
		public double FLD_ThemVaoTiLePhanTram_TrungDich
		{
			get
			{
				return this._FLD_ThemVaoTiLePhanTram_TrungDich;
			}
			set
			{
				this._FLD_ThemVaoTiLePhanTram_TrungDich = value;
			}
		}

		// Token: 0x1700062A RID: 1578
		// (get) Token: 0x06001782 RID: 6018 RVA: 0x001EF47C File Offset: 0x001ED67C
		// (set) Token: 0x06001783 RID: 6019 RVA: 0x00007AF9 File Offset: 0x00005CF9
		public double FLD_ThemVaoTiLePhanTram_NeTranh
		{
			get
			{
				return this._FLD_ThemVaoTiLePhanTram_NeTranh;
			}
			set
			{
				this._FLD_ThemVaoTiLePhanTram_NeTranh = value;
			}
		}

		// Token: 0x1700062B RID: 1579
		// (get) Token: 0x06001784 RID: 6020 RVA: 0x001EF494 File Offset: 0x001ED694
		// (set) Token: 0x06001785 RID: 6021 RVA: 0x00007B03 File Offset: 0x00005D03
		public double FLD_ThemVaoTiLePhanTram_HPCaoNhat
		{
			get
			{
				return this._FLD_ThemVaoTiLePhanTram_HPCaoNhat;
			}
			set
			{
				this._FLD_ThemVaoTiLePhanTram_HPCaoNhat = value;
			}
		}

		// Token: 0x1700062C RID: 1580
		// (get) Token: 0x06001786 RID: 6022 RVA: 0x001EF4AC File Offset: 0x001ED6AC
		// (set) Token: 0x06001787 RID: 6023 RVA: 0x00007B0D File Offset: 0x00005D0D
		public double FLD_ThemVaoTiLePhanTram_MPCaoNhat
		{
			get
			{
				return this._FLD_ThemVaoTiLePhanTram_MPCaoNhat;
			}
			set
			{
				this._FLD_ThemVaoTiLePhanTram_MPCaoNhat = value;
			}
		}

		// Token: 0x1700062D RID: 1581
		// (get) Token: 0x06001788 RID: 6024 RVA: 0x001EF4C4 File Offset: 0x001ED6C4
		// (set) Token: 0x06001789 RID: 6025 RVA: 0x00007B17 File Offset: 0x00005D17
		public double FLD_SpiritBeast_LucCongKichVoCongGiaTang_TiLePhanTram
		{
			get
			{
				return this._FLD_SpiritBeast_LucCongKichVoCongGiaTang_TiLePhanTram;
			}
			set
			{
				this._FLD_SpiritBeast_LucCongKichVoCongGiaTang_TiLePhanTram = value;
			}
		}

		// Token: 0x1700062E RID: 1582
		// (get) Token: 0x0600178A RID: 6026 RVA: 0x001EF4DC File Offset: 0x001ED6DC
		// (set) Token: 0x0600178B RID: 6027 RVA: 0x00007B21 File Offset: 0x00005D21
		public double FLD_SpiritBeast_VoCong_LucPhongNgu_GiaTangTiLePhanTram
		{
			get
			{
				return this._FLD_SpiritBeast_VoCong_LucPhongNgu_GiaTangTiLePhanTram;
			}
			set
			{
				this._FLD_SpiritBeast_VoCong_LucPhongNgu_GiaTangTiLePhanTram = value;
			}
		}

		// Token: 0x1700062F RID: 1583
		// (get) Token: 0x0600178C RID: 6028 RVA: 0x001EF4F4 File Offset: 0x001ED6F4
		// (set) Token: 0x0600178D RID: 6029 RVA: 0x00007B2B File Offset: 0x00005D2B
		public double FLD_SpiritBeast_ThuDuocPhanTram_TangKinhNghiem
		{
			get
			{
				return this._FLD_SpiritBeast_ThuDuocPhanTram_TangKinhNghiem;
			}
			set
			{
				this._FLD_SpiritBeast_ThuDuocPhanTram_TangKinhNghiem = value;
			}
		}

		// Token: 0x17000630 RID: 1584
		// (get) Token: 0x0600178E RID: 6030 RVA: 0x001EF50C File Offset: 0x001ED70C
		// (set) Token: 0x0600178F RID: 6031 RVA: 0x00007B35 File Offset: 0x00005D35
		public int FLD_MAGIC1
		{
			get
			{
				return this._FLD_MAGIC1;
			}
			set
			{
				this._FLD_MAGIC1 = value;
			}
		}

		// Token: 0x17000631 RID: 1585
		// (get) Token: 0x06001790 RID: 6032 RVA: 0x001EF524 File Offset: 0x001ED724
		// (set) Token: 0x06001791 RID: 6033 RVA: 0x00007B3F File Offset: 0x00005D3F
		public int FLD_MAGIC2
		{
			get
			{
				return this._FLD_MAGIC2;
			}
			set
			{
				this._FLD_MAGIC2 = value;
			}
		}

		// Token: 0x17000632 RID: 1586
		// (get) Token: 0x06001792 RID: 6034 RVA: 0x001EF53C File Offset: 0x001ED73C
		// (set) Token: 0x06001793 RID: 6035 RVA: 0x00007B49 File Offset: 0x00005D49
		public int FLD_MAGIC3
		{
			get
			{
				return this._FLD_MAGIC3;
			}
			set
			{
				this._FLD_MAGIC3 = value;
			}
		}

		// Token: 0x17000633 RID: 1587
		// (get) Token: 0x06001794 RID: 6036 RVA: 0x001EF554 File Offset: 0x001ED754
		// (set) Token: 0x06001795 RID: 6037 RVA: 0x00007B53 File Offset: 0x00005D53
		public int FLD_MAGIC4
		{
			get
			{
				return this._FLD_MAGIC4;
			}
			set
			{
				this._FLD_MAGIC4 = value;
			}
		}

		// Token: 0x17000634 RID: 1588
		// (get) Token: 0x06001796 RID: 6038 RVA: 0x001EF56C File Offset: 0x001ED76C
		// (set) Token: 0x06001797 RID: 6039 RVA: 0x00007B5D File Offset: 0x00005D5D
		public int FLD_MAGIC5
		{
			get
			{
				return this._FLD_MAGIC5;
			}
			set
			{
				this._FLD_MAGIC5 = value;
			}
		}

		// Token: 0x17000635 RID: 1589
		// (get) Token: 0x06001798 RID: 6040 RVA: 0x001EF584 File Offset: 0x001ED784
		// (set) Token: 0x06001799 RID: 6041 RVA: 0x00007B67 File Offset: 0x00005D67
		public bool TuVong
		{
			get
			{
				bool flag = this.FLD_HP <= 0;
				if (flag)
				{
					this._TuVong = false;
				}
				return this._TuVong;
			}
			set
			{
				this._TuVong = value;
			}
		}

		// Token: 0x0600179A RID: 6042 RVA: 0x001EF5B8 File Offset: 0x001ED7B8
		public void addFLD_ThemVaoTiLePhanTram_Attack(double i)
		{
			using (new Lock(this.thisLock, "addFLD_ThemVaoTiLePhanTram_CongKich"))
			{
				this.FLD_ThemVaoTiLePhanTram_CongKich += i;
			}
		}

		// Token: 0x0600179B RID: 6043 RVA: 0x001EF608 File Offset: 0x001ED808
		public void dllFLD_ThemVaoTiLePhanTram_Attack(double i)
		{
			using (new Lock(this.thisLock, "dllFLD_ThemVaoTiLePhanTram_CongKich"))
			{
				this.FLD_ThemVaoTiLePhanTram_CongKich -= i;
			}
		}

		// Token: 0x0600179C RID: 6044 RVA: 0x001EF658 File Offset: 0x001ED858
		public void addFLD_ThemVaoTiLePhanTram_PhongNgu(double i)
		{
			using (new Lock(this.thisLock, "addFLD_ThemVaoTiLePhanTram_PhongNgu"))
			{
				this.FLD_ThemVaoTiLePhanTram_PhongNgu += i;
			}
		}

		// Token: 0x0600179D RID: 6045 RVA: 0x001EF6A8 File Offset: 0x001ED8A8
		public void dllFLD_ThemVaoTiLePhanTram_PhongNgu(double i)
		{
			using (new Lock(this.thisLock, "dllFLD_ThemVaoTiLePhanTram_PhongNgu"))
			{
				this.FLD_ThemVaoTiLePhanTram_PhongNgu -= i;
			}
		}

		// Token: 0x0600179E RID: 6046 RVA: 0x00053F44 File Offset: 0x00052144
		~X_Linh_Thu_Loai()
		{
		}

		// Token: 0x0600179F RID: 6047 RVA: 0x00007B71 File Offset: 0x00005D71
		public void Dispose()
		{
			this.Playe = null;
			this.client = null;
		}

		// Token: 0x060017A0 RID: 6048 RVA: 0x001EF6F8 File Offset: 0x001ED8F8
		public bool LookInNpc(int far_, NpcClass Npc)
		{
			bool flag = Npc.Rxjh_Map != this.NhanVatToaDo_MAP;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				float num = Npc.Rxjh_X - this.NhanVatToaDo_X;
				float num2 = Npc.Rxjh_Y - this.NhanVatToaDo_Y;
				flag2 = (double)((int)Math.Sqrt((double)num * (double)num + (double)num2 * (double)num2)) <= (double)far_;
			}
			return flag2;
		}

		// Token: 0x060017A1 RID: 6049 RVA: 0x001EF760 File Offset: 0x001ED960
		public X_Linh_Thu_Loai(long id, NetState clien, DataTable table2, Players Playe)
		{
			this.Playe = Playe;
			this.client = clien;
			this._Id = id;
			this.ZrName = table2.Rows[0]["ZrName"].ToString();
			this.Name = table2.Rows[0]["Name"].ToString();
			this.FLD_ZCD = (int)table2.Rows[0]["FLD_ZCD"];
			this.FLD_EXP = long.Parse(table2.Rows[0]["FLD_EXP"].ToString());
			this.FLD_LEVEL = (int)table2.Rows[0]["FLD_LEVEL"];
			this.FLD_JOB = (int)table2.Rows[0]["FLD_JOB"];
			this.FLD_JOB_LEVEL = (int)table2.Rows[0]["FLD_JOB_LEVEL"];
			this.FLD_HP = (int)table2.Rows[0]["FLD_HP"];
			this.FLD_MP = (int)table2.Rows[0]["FLD_MP"];
			this.Bs = (int)table2.Rows[0]["FLD_BS"];
			this.FLD_MAGIC1 = (int)table2.Rows[0]["FLD_MAGIC1"];
			this.FLD_MAGIC2 = (int)table2.Rows[0]["FLD_MAGIC2"];
			this.FLD_MAGIC3 = (int)table2.Rows[0]["FLD_MAGIC3"];
			this.FLD_MAGIC4 = (int)table2.Rows[0]["FLD_MAGIC4"];
			this.FLD_MAGIC5 = (int)table2.Rows[0]["FLD_MAGIC5"];
			this.FLD_EXP_MAX = 100000L;
			this.FLD_CongKich = 1000;
			this.FLD_PhongNgu = 1000;
			this.FLD_TrungDich = 1000;
			this.FLD_NeTranh = 1000;
			this.FLD_TrongLuong = 0;
			this.FLD_TrongLuong_MAX = 100;
			this.FLD_VatPham_ThemVao_HP = 0;
			this.FLD_VatPham_ThemVao_MP = 0;
			this.FLD_TrangBi_ThemVao_CongKich = 0;
			this.FLD_TrangBi_ThemVao_PhongNgu = 0;
			this.FLD_TrangBi_ThemVao_TrungDich = 0;
			this.FLD_TrangBi_ThemVao_NeTranh = 0;
			this.FLD_TrangBi_ThemVao_HP = 0;
			this.FLD_TrangBi_ThemVao_MP = 0;
			this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram = 0.0;
			this.FLD_TrangBi_VoCong_LucPhongNgu_GiaTangTiLePhanTram = 0.0;
			this.FLD_ThemVaoTiLePhanTram_TrungDich = 0.0;
			this.FLD_ThemVaoTiLePhanTram_NeTranh = 0.0;
			this.FLD_ThemVaoTiLePhanTram_CongKich = 0.0;
			this.FLD_ThemVaoTiLePhanTram_PhongNgu = 0.0;
			this.FLD_ThemVaoTiLePhanTram_HPCaoNhat = 0.0;
			this.FLD_ThemVaoTiLePhanTram_MPCaoNhat = 0.0;
			this.FLD_SpiritBeast_VoCong_LucPhongNgu_GiaTangTiLePhanTram = 0.0;
			this.FLD_SpiritBeast_LucCongKichVoCongGiaTang_TiLePhanTram = 0.0;
			this.FLD_SpiritBeast_ThuDuocPhanTram_TangKinhNghiem = 0.0;
			this.ThuCung_Thanh_TrangBi = new X_Vat_Pham_Loai[16];
			this.ThuCungVaTrangBi = new X_Vat_Pham_Loai[5];
			this.VoCongMoi = new X_Vo_Cong_Loai[2, 16];
			this.AttackList = new List<X_Cong_Kich_Loai>();
			byte[] array = (byte[])table2.Rows[0]["FLD_ITEM"];
			for (int i = 0; i < 16; i++)
			{
				byte[] array2 = new byte[World.KichThuoc_Cua1VatPham_TrongDatabase];
				try
				{
					Buffer.BlockCopy(array, i * World.KichThuoc_Cua1VatPham_TrongDatabase, array2, 0, World.KichThuoc_Cua1VatPham_TrongDatabase);
				}
				catch (Exception ex)
				{
					Console.WriteLine(ex);
				}
				this.ThuCung_Thanh_TrangBi[i] = new X_Vat_Pham_Loai(array2, i);
				this._FLD_TrongLuong += this.ThuCung_Thanh_TrangBi[i].VatPham_TongTrongLuong;
			}
			byte[] array3 = (byte[])table2.Rows[0]["FLD_WEARITEM"];
			for (int j = 0; j < 5; j++)
			{
				byte[] array4 = new byte[World.KichThuoc_Cua1VatPham_TrongDatabase];
				try
				{
					Buffer.BlockCopy(array3, j * World.KichThuoc_Cua1VatPham_TrongDatabase, array4, 0, World.KichThuoc_Cua1VatPham_TrongDatabase);
				}
				catch (Exception ex2)
				{
					Console.WriteLine(ex2);
				}
				this.ThuCungVaTrangBi[j] = new X_Vat_Pham_Loai(array4, j);
				this._FLD_TrongLuong += this.ThuCungVaTrangBi[j].VatPham_TongTrongLuong;
			}
			byte[] array5 = (byte[])table2.Rows[0]["FLD_KONGFU"];
			for (int k = 0; k < 32; k++)
			{
				byte[] array6 = new byte[4];
				try
				{
					bool flag = array5.Length < k * 4 + 4;
					if (flag)
					{
						break;
					}
					Buffer.BlockCopy(array5, k * 4, array6, 0, 4);
					int num = Buffer.ToInt32(array6, 0);
					bool flag2 = num != 0;
					if (flag2)
					{
						X_Vo_Cong_Loai x_Vo_Cong_Loai = new X_Vo_Cong_Loai(num);
						bool flag3 = x_Vo_Cong_Loai.FLD_JOB != 0;
						if (flag3)
						{
							switch (x_Vo_Cong_Loai.FLD_JOB)
							{
							case 7:
							{
								bool flag4 = this.FLD_JOB != 1;
								if (flag4)
								{
									goto IL_63D;
								}
								break;
							}
							case 8:
							{
								bool flag5 = this.FLD_JOB != 2;
								if (flag5)
								{
									goto IL_63D;
								}
								break;
							}
							case 9:
							{
								bool flag6 = this.FLD_JOB != 3;
								if (flag6)
								{
									goto IL_63D;
								}
								break;
							}
							case 10:
							{
								bool flag7 = this.FLD_JOB != 4;
								if (flag7)
								{
									goto IL_63D;
								}
								break;
							}
							}
						}
						bool flag8 = this.FLD_JOB_LEVEL >= x_Vo_Cong_Loai.FLD_JOBLEVEL && this.FLD_LEVEL >= x_Vo_Cong_Loai.FLD_LEVEL;
						if (flag8)
						{
							this.VoCongMoi[x_Vo_Cong_Loai.FLD_VoCongLoaiHinh, x_Vo_Cong_Loai.FLD_INDEX] = x_Vo_Cong_Loai;
						}
					}
				}
				catch (Exception ex3)
				{
					Console.WriteLine(ex3);
				}
				IL_63D:;
			}
			this.CalculateBasicData();
			this.TinhToan_ThuCung_TrangBi_SoLieu();
		}

		// Token: 0x060017A2 RID: 6050 RVA: 0x001EFE1C File Offset: 0x001EE01C
		public void CalculateBasicData()
		{
			bool flag = this.FLD_LEVEL > 99;
			bool flag2 = flag;
			if (flag2)
			{
				this.FLD_LEVEL = 99;
			}
			this.LonNhatKinhNghiem = (long)World.lever[this.FLD_LEVEL];
			int fld_LEVEL = this.FLD_LEVEL;
			while (this.FLD_LEVEL < 99)
			{
				bool flag3 = this.client == null || !this.client.Running;
				bool flag4 = flag3;
				if (flag4)
				{
					return;
				}
				bool flag5 = this.FLD_EXP < this.LonNhatKinhNghiem;
				bool flag6 = flag5;
				int num;
				if (flag6)
				{
					bool flag7 = this.FLD_LEVEL != 1 && (double)(this.FLD_EXP - Convert.ToInt64(World.lever[this.FLD_LEVEL - 1])) < 1.0;
					bool flag8 = flag7;
					if (flag8)
					{
						num = this.FLD_LEVEL - 1;
						this.FLD_LEVEL = num;
						this.LonNhatKinhNghiem = (long)World.lever[this.FLD_LEVEL];
					}
					break;
				}
				num = this.FLD_LEVEL + 1;
				this.FLD_LEVEL = num;
				this.LonNhatKinhNghiem = (long)World.lever[this.FLD_LEVEL];
			}
			bool flag9 = this.FLD_LEVEL - fld_LEVEL != 0;
			bool flag10 = flag9;
			if (flag10)
			{
				bool flag11 = this.FLD_LEVEL - fld_LEVEL > 0 && this.client.Player.CharacterBeast != null;
				bool flag12 = flag11;
				if (flag12)
				{
					this.client.Player.TipsAfterTheUpgradeOfTheSpiritBeast();
				}
				bool flag13 = this.client.Player.CharacterBeast != null;
				bool flag14 = flag13;
				if (flag14)
				{
					this.client.Player.UpdateSpiritBeastHP_MP_SP();
					this.client.Player.UpdateSpiritBeastMartialArtsAndStatus();
				}
			}
			this.FLD_TrongLuong_MAX = 500 + 20 * this.FLD_LEVEL;
			switch (this._FLD_JOB)
			{
			case 1:
			{
				this._FLD_HP_MAX = 133 + this.FLD_LEVEL * 12;
				this._FLD_MP_MAX = 114 + this.FLD_LEVEL * 2;
				this.FLD_TrungDich = 8 + this.FLD_LEVEL;
				this.FLD_NeTranh = 8 + this.FLD_LEVEL;
				this.FLD_CongKich = 9;
				this.FLD_PhongNgu = 16;
				for (int i = 2; i <= this.FLD_LEVEL; i++)
				{
					bool flag15 = i % 2 == 0;
					bool flag16 = flag15;
					if (flag16)
					{
						this.FLD_CongKich += 2;
						this.FLD_PhongNgu += 2;
					}
					else
					{
						int num2 = this.FLD_CongKich + 1;
						this.FLD_CongKich = num2;
						num2 = this.FLD_PhongNgu + 1;
						this.FLD_PhongNgu = num2;
					}
				}
				break;
			}
			case 2:
			{
				this._FLD_HP_MAX = 133 + this.FLD_LEVEL * 12;
				this._FLD_MP_MAX = 114 + this.FLD_LEVEL * 2;
				this.FLD_TrungDich = 8 + this.FLD_LEVEL;
				this.FLD_NeTranh = 8 + this.FLD_LEVEL;
				this.FLD_CongKich = 9;
				this.FLD_PhongNgu = 16;
				for (int j = 2; j <= this.FLD_LEVEL; j++)
				{
					bool flag17 = j % 2 == 0;
					bool flag18 = flag17;
					if (flag18)
					{
						this.FLD_CongKich += 2;
						this.FLD_PhongNgu += 2;
					}
					else
					{
						int num3 = this.FLD_CongKich + 1;
						this.FLD_CongKich = num3;
						num3 = this.FLD_PhongNgu + 1;
						this.FLD_PhongNgu = num3;
					}
				}
				break;
			}
			case 3:
			{
				this._FLD_HP_MAX = 133 + this.FLD_LEVEL * 12;
				this._FLD_MP_MAX = 114 + this.FLD_LEVEL * 2;
				this.FLD_TrungDich = 8 + this.FLD_LEVEL;
				this.FLD_NeTranh = 8 + this.FLD_LEVEL;
				this.FLD_CongKich = 9;
				this.FLD_PhongNgu = 16;
				for (int k = 2; k <= this.FLD_LEVEL; k++)
				{
					bool flag19 = k % 2 == 0;
					bool flag20 = flag19;
					if (flag20)
					{
						this.FLD_CongKich += 2;
						this.FLD_PhongNgu += 2;
					}
					else
					{
						int num4 = this.FLD_CongKich + 1;
						this.FLD_CongKich = num4;
						num4 = this.FLD_PhongNgu + 1;
						this.FLD_PhongNgu = num4;
					}
				}
				break;
			}
			case 4:
			{
				this._FLD_HP_MAX = 133 + this.FLD_LEVEL * 12;
				this._FLD_MP_MAX = 114 + this.FLD_LEVEL * 2;
				this.FLD_TrungDich = 8 + this.FLD_LEVEL;
				this.FLD_NeTranh = 8 + this.FLD_LEVEL;
				this.FLD_CongKich = 9;
				this.FLD_PhongNgu = 16;
				for (int l = 2; l <= this.FLD_LEVEL; l++)
				{
					bool flag21 = l % 2 == 0;
					bool flag22 = flag21;
					if (flag22)
					{
						this.FLD_CongKich += 2;
						this.FLD_PhongNgu += 2;
					}
					else
					{
						int num5 = this.FLD_CongKich + 1;
						this.FLD_CongKich = num5;
						num5 = this.FLD_PhongNgu + 1;
						this.FLD_PhongNgu = num5;
					}
				}
				break;
			}
			case 5:
			{
				this._FLD_HP_MAX = 133 + this.FLD_LEVEL * 12;
				this._FLD_MP_MAX = 114 + this.FLD_LEVEL * 2;
				this.FLD_TrungDich = 8 + this.FLD_LEVEL;
				this.FLD_NeTranh = 8 + this.FLD_LEVEL;
				this.FLD_CongKich = 9;
				this.FLD_PhongNgu = 16;
				for (int m = 2; m <= this.FLD_LEVEL; m++)
				{
					bool flag23 = m % 2 == 0;
					bool flag24 = flag23;
					if (flag24)
					{
						this.FLD_CongKich += 2;
						this.FLD_PhongNgu += 2;
					}
					else
					{
						int num6 = this.FLD_CongKich + 1;
						this.FLD_CongKich = num6;
						num6 = this.FLD_PhongNgu + 1;
						this.FLD_PhongNgu = num6;
					}
				}
				break;
			}
			}
			switch (this._FLD_JOB_LEVEL)
			{
			case 1:
				this.FLD_CongKich += 5;
				this.FLD_PhongNgu += 5;
				this._FLD_HP_MAX += 85;
				this._FLD_MP_MAX += 50;
				break;
			case 2:
				this.FLD_CongKich += 15;
				this.FLD_PhongNgu += 15;
				this._FLD_HP_MAX += 200;
				this._FLD_MP_MAX += 150;
				break;
			case 3:
				this.FLD_CongKich += 35;
				this.FLD_PhongNgu += 35;
				this._FLD_HP_MAX += 400;
				this._FLD_MP_MAX += 350;
				break;
			}
			bool flag25 = this.FLD_JOB == 1;
			bool flag26 = flag25;
			if (flag26)
			{
				this.Playe.FLD_Pet_ThemVao_LonNhatHP = (this.FLD_LEVEL + 1) * 3;
			}
			else
			{
				bool flag27 = this.FLD_JOB == 5;
				bool flag28 = flag27;
				if (flag28)
				{
					this.Playe.FLD_Pet_ThemVao_LonNhatHP = (this.FLD_LEVEL + 1) * 2;
					this.Playe.FLD_Pet_ThemVao_PhongNgu = (int)((double)(this.FLD_LEVEL + 1) * 0.5);
					this.Playe.FLD_Pet_ThemVao_CongKich = (int)((double)(this.FLD_LEVEL + 1) * 0.5);
				}
				else
				{
					this.Playe.FLD_Pet_ThemVao_LonNhatHP = (this.FLD_LEVEL + 1) * 2;
					this.Playe.FLD_Pet_ThemVao_PhongNgu = (int)((double)(this.FLD_LEVEL + 1) * 0.5);
				}
			}
			this.Playe.CapNhat_HP_MP_SP();
			this.Playe.UpdateMartialArtsAndStatus();
		}

		// Token: 0x060017A3 RID: 6051 RVA: 0x001F0644 File Offset: 0x001EE844
		public void TinhToan_ThuCung_TrangBi_SoLieu()
		{
			using (new Lock(this.thisLock, "TinhToan_ThuCung_TrangBi_SoLieu"))
			{
				this.FLD_TrangBi_ThemVao_CongKich = 0;
				this.FLD_TrangBi_ThemVao_PhongNgu = 0;
				this.FLD_TrangBi_ThemVao_TrungDich = 0;
				this.FLD_TrangBi_ThemVao_NeTranh = 0;
				this.FLD_TrangBi_ThemVao_HP = 0;
				this.FLD_TrangBi_ThemVao_MP = 0;
				this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram = 0.0;
				this.FLD_TrangBi_VoCong_LucPhongNgu_GiaTangTiLePhanTram = 0.0;
				this.FLD_SpiritBeast_ThuDuocPhanTram_TangKinhNghiem = 0.0;
				for (int i = 0; i < 4; i++)
				{
					bool flag = this.ThuCungVaTrangBi[i].GetVatPham_ID != 0L;
					if (flag)
					{
						this.ThuCungVaTrangBi[i].DatDuocVatPham_ThuocTinhPhuongThuc2(0, 0, "none");
						this.FLD_TrangBi_ThemVao_CongKich += (this.ThuCungVaTrangBi[i].Vat_Pham_Luc_Cong_Kich + this.ThuCungVaTrangBi[i].Vat_Pham_Luc_Cong_KichMAX) / 2;
						this.FLD_TrangBi_ThemVao_PhongNgu += this.ThuCungVaTrangBi[i].Vat_Pham_Luc_Phong_Ngu;
						this.FLD_TrangBi_ThemVao_TrungDich += this.ThuCungVaTrangBi[i].VatPham_ThuocTinh_TiLeChinhXac_GiaTang;
						this.FLD_TrangBi_ThemVao_NeTranh += this.ThuCungVaTrangBi[i].VatPham_ThuocTinh_NeTranh_Suat_GiaTang;
						this.FLD_TrangBi_ThemVao_HP += this.ThuCungVaTrangBi[i].VatPham_ThuocTinh_SinhMenhLuc_GiaTang;
						this.FLD_TrangBi_ThemVao_MP += this.ThuCungVaTrangBi[i].VatPham_ThuocTinh_NoiCong_Luc_GiaTang;
						double num = (double)this.ThuCungVaTrangBi[i].VatPham_ThuocTinh_VoCong_LucCongKich;
						double num2 = (double)this.ThuCungVaTrangBi[i].VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang * (1.0 - World.TyLePhanTram_PhongNguVoCong);
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += num * 0.01;
						this.FLD_TrangBi_VoCong_LucPhongNgu_GiaTangTiLePhanTram += num2 * 0.01;
						int fld_RESIDE = this.ThuCungVaTrangBi[i].FLD_RESIDE2;
					}
				}
				this.DatDuocThuLinhDanThuocTinh(this.FLD_MAGIC1.ToString());
				this.DatDuocThuLinhDanThuocTinh(this.FLD_MAGIC2.ToString());
				this.DatDuocThuLinhDanThuocTinh(this.FLD_MAGIC3.ToString());
				this.DatDuocThuLinhDanThuocTinh(this.FLD_MAGIC4.ToString());
				this.DatDuocThuLinhDanThuocTinh(this.FLD_MAGIC5.ToString());
			}
		}

		// Token: 0x060017A4 RID: 6052 RVA: 0x001F08C8 File Offset: 0x001EEAC8
		public void DatDuocThuLinhDanThuocTinh(string ysqh)
		{
			try
			{
				bool flag = !Buffer.IsEquals(ysqh, "0");
				if (flag)
				{
					int length = ysqh.Length;
					bool flag2 = length != 8;
					string text;
					if (flag2)
					{
						bool flag3 = length != 9;
						if (flag3)
						{
							return;
						}
						text = ysqh.Substring(0, 2);
					}
					else
					{
						text = ysqh.Substring(0, 1);
					}
					int num = int.Parse(ysqh.Substring(ysqh.Length - 2, 2));
					switch (int.Parse(text))
					{
					case 1:
						this.FLD_TrangBi_ThemVao_CongKich += num;
						break;
					case 2:
						this.FLD_TrangBi_ThemVao_PhongNgu += num;
						break;
					case 3:
						this.FLD_TrangBi_ThemVao_HP += num;
						break;
					case 4:
						this.FLD_TrangBi_ThemVao_MP += num;
						break;
					case 5:
						this.FLD_TrangBi_ThemVao_TrungDich += num;
						break;
					case 6:
						this.FLD_TrangBi_ThemVao_NeTranh += num;
						break;
					case 7:
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += (double)num * 0.01;
						break;
					case 11:
						this.FLD_TrangBi_VoCong_LucPhongNgu_GiaTangTiLePhanTram += (double)num * 0.01;
						break;
					case 15:
						this.FLD_SpiritBeast_ThuDuocPhanTram_TangKinhNghiem += (double)num * 0.01;
						break;
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x060017A5 RID: 6053 RVA: 0x001F0A80 File Offset: 0x001EEC80
		public void SaveSoLieu()
		{
			SqlParameter[] array = new SqlParameter[]
			{
				SqlDBA.MakeInParam("@id", SqlDbType.VarChar, 20, this._Id.ToString()),
				SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 20, this.Name),
				SqlDBA.MakeInParam("@level", SqlDbType.Int, 0, this.FLD_LEVEL),
				SqlDBA.MakeInParam("@zcd", SqlDbType.Int, 10, this.FLD_ZCD),
				SqlDBA.MakeInParam("@job", SqlDbType.Int, 0, this.FLD_JOB),
				SqlDBA.MakeInParam("@job_level", SqlDbType.Int, 0, this.FLD_JOB_LEVEL),
				SqlDBA.MakeInParam("@exp", SqlDbType.VarChar, 50, this.FLD_EXP.ToString()),
				SqlDBA.MakeInParam("@hp", SqlDbType.Int, 0, this.FLD_HP),
				SqlDBA.MakeInParam("@mp", SqlDbType.Int, 0, this.FLD_MP),
				SqlDBA.MakeInParam("@strWearitem", SqlDbType.VarBinary, 385, this.GetWEARITEMCodes()),
				SqlDBA.MakeInParam("@strItem", SqlDbType.VarBinary, 1232, this.GetFLD_ITEMCodes()),
				SqlDBA.MakeInParam("@strKongfu", SqlDbType.VarBinary, 128, this.GetFLD_KONGFUCodes()),
				SqlDBA.MakeInParam("@bs", SqlDbType.Int, 0, this.Bs),
				SqlDBA.MakeInParam("@MAGIC1", SqlDbType.Int, 0, this.FLD_MAGIC1),
				SqlDBA.MakeInParam("@MAGIC2", SqlDbType.Int, 0, this.FLD_MAGIC2),
				SqlDBA.MakeInParam("@MAGIC3", SqlDbType.Int, 0, this.FLD_MAGIC3),
				SqlDBA.MakeInParam("@MAGIC4", SqlDbType.Int, 0, this.FLD_MAGIC4),
				SqlDBA.MakeInParam("@MAGIC5", SqlDbType.Int, 0, this.FLD_MAGIC5)
			};
			World.SqlPool.Enqueue(new DbPoolClass
			{
				Conn = DBA.getstrConnection(null),
				Prams = array,
				Sql = "XWWL_UPDATE_Cw_DATA"
			});
		}

		// Token: 0x060017A6 RID: 6054 RVA: 0x001F0CAC File Offset: 0x001EEEAC
		public byte[] GetWEARITEMCodes()
		{
			byte[] array = new byte[World.KichThuoc_Cua1VatPham_TrongDatabase * 5];
			for (int i = 0; i < 5; i++)
			{
				byte[] array2;
				try
				{
					array2 = this.ThuCungVaTrangBi[i].VatPham_byte;
				}
				catch
				{
					array2 = new byte[World.KichThuoc_Cua1VatPham_TrongDatabase];
				}
				Buffer.BlockCopy(array2, 0, array, i * World.KichThuoc_Cua1VatPham_TrongDatabase, World.KichThuoc_Cua1VatPham_TrongDatabase);
			}
			return array;
		}

		// Token: 0x060017A7 RID: 6055 RVA: 0x001F0D28 File Offset: 0x001EEF28
		public byte[] GetFLD_ITEMCodes()
		{
			byte[] array = new byte[World.KichThuoc_Cua1VatPham_TrongDatabase * 16];
			for (int i = 0; i < 16; i++)
			{
				byte[] array2;
				try
				{
					array2 = this.ThuCung_Thanh_TrangBi[i].VatPham_byte;
				}
				catch
				{
					array2 = new byte[World.KichThuoc_Cua1VatPham_TrongDatabase];
				}
				Buffer.BlockCopy(array2, 0, array, i * World.KichThuoc_Cua1VatPham_TrongDatabase, World.KichThuoc_Cua1VatPham_TrongDatabase);
			}
			return array;
		}

		// Token: 0x060017A8 RID: 6056 RVA: 0x001F0DA8 File Offset: 0x001EEFA8
		public byte[] GetFLD_KONGFUCodes()
		{
			SendingClass sendingClass = new SendingClass();
			try
			{
				for (int i = 0; i < 2; i++)
				{
					for (int j = 0; j < 16; j++)
					{
						bool flag = this.VoCongMoi[i, j] != null;
						if (flag)
						{
							sendingClass.Write4(this.VoCongMoi[i, j].FLD_PID);
						}
					}
				}
			}
			catch
			{
			}
			return sendingClass.ToArray3();
		}

		// Token: 0x04001241 RID: 4673
		private object thisLock = new object();

		// Token: 0x04001242 RID: 4674
		public X_Vo_Cong_Loai[,] VoCongMoi = new X_Vo_Cong_Loai[2, 17];

		// Token: 0x04001243 RID: 4675
		private float _NhanVatToaDo_X;

		// Token: 0x04001244 RID: 4676
		private float _NhanVatToaDo_Y;

		// Token: 0x04001245 RID: 4677
		private float _NhanVatToaDo_Z;

		// Token: 0x04001246 RID: 4678
		private int _NhanVatToaDo_MAP;

		// Token: 0x04001247 RID: 4679
		private long _Id;

		// Token: 0x04001248 RID: 4680
		private int _Bs;

		// Token: 0x04001249 RID: 4681
		private string _ZrName;

		// Token: 0x0400124A RID: 4682
		private string _Name;

		// Token: 0x0400124B RID: 4683
		private int _FLD_ZCD;

		// Token: 0x0400124C RID: 4684
		private long _FLD_EXP;

		// Token: 0x0400124D RID: 4685
		private long _LonNhatKinhNghiem;

		// Token: 0x0400124E RID: 4686
		private long _FLD_EXP_MAX;

		// Token: 0x0400124F RID: 4687
		private int _FLD_LEVEL;

		// Token: 0x04001250 RID: 4688
		private int _FLD_JOB;

		// Token: 0x04001251 RID: 4689
		private int _FLD_JOB_LEVEL;

		// Token: 0x04001252 RID: 4690
		private int _FLD_HP;

		// Token: 0x04001253 RID: 4691
		private int _FLD_HP_MAX;

		// Token: 0x04001254 RID: 4692
		private int _FLD_MP;

		// Token: 0x04001255 RID: 4693
		private int _FLD_MP_MAX;

		// Token: 0x04001256 RID: 4694
		private int _FLD_VatPham_ThemVao_HP;

		// Token: 0x04001257 RID: 4695
		private int _FLD_VatPham_ThemVao_MP;

		// Token: 0x04001258 RID: 4696
		private int _FLD_TrongLuong;

		// Token: 0x04001259 RID: 4697
		private int _FLD_TrongLuong_MAX;

		// Token: 0x0400125A RID: 4698
		private int _FLD_CongKich;

		// Token: 0x0400125B RID: 4699
		private int _FLD_PhongNgu;

		// Token: 0x0400125C RID: 4700
		private int _FLD_TrungDich;

		// Token: 0x0400125D RID: 4701
		private int _FLD_NeTranh;

		// Token: 0x0400125E RID: 4702
		private int _CuoiThu;

		// Token: 0x0400125F RID: 4703
		private int _ThuBay;

		// Token: 0x04001260 RID: 4704
		private int _FLD_TrangBi_ThemVao_CongKich;

		// Token: 0x04001261 RID: 4705
		private int _FLD_TrangBi_ThemVao_PhongNgu;

		// Token: 0x04001262 RID: 4706
		private int _FLD_TrangBi_ThemVao_TrungDich;

		// Token: 0x04001263 RID: 4707
		private int _FLD_TrangBi_ThemVao_NeTranh;

		// Token: 0x04001264 RID: 4708
		private int _FLD_TrangBi_ThemVao_HP;

		// Token: 0x04001265 RID: 4709
		private int _FLD_TrangBi_ThemVao_MP;

		// Token: 0x04001266 RID: 4710
		private double _FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram;

		// Token: 0x04001267 RID: 4711
		private double _FLD_TrangBi_VoCong_LucPhongNgu_GiaTangTiLePhanTram;

		// Token: 0x04001268 RID: 4712
		private double _FLD_ThemVaoTiLePhanTram_CongKich;

		// Token: 0x04001269 RID: 4713
		private double _FLD_ThemVaoTiLePhanTram_PhongNgu;

		// Token: 0x0400126A RID: 4714
		private double _FLD_ThemVaoTiLePhanTram_TrungDich;

		// Token: 0x0400126B RID: 4715
		private double _FLD_ThemVaoTiLePhanTram_NeTranh;

		// Token: 0x0400126C RID: 4716
		private double _FLD_ThemVaoTiLePhanTram_HPCaoNhat;

		// Token: 0x0400126D RID: 4717
		private double _FLD_ThemVaoTiLePhanTram_MPCaoNhat;

		// Token: 0x0400126E RID: 4718
		private double _FLD_SpiritBeast_LucCongKichVoCongGiaTang_TiLePhanTram;

		// Token: 0x0400126F RID: 4719
		private double _FLD_SpiritBeast_VoCong_LucPhongNgu_GiaTangTiLePhanTram;

		// Token: 0x04001270 RID: 4720
		private double _FLD_SpiritBeast_ThuDuocPhanTram_TangKinhNghiem;

		// Token: 0x04001271 RID: 4721
		private int _FLD_MAGIC1;

		// Token: 0x04001272 RID: 4722
		private int _FLD_MAGIC2;

		// Token: 0x04001273 RID: 4723
		private int _FLD_MAGIC3;

		// Token: 0x04001274 RID: 4724
		private int _FLD_MAGIC4;

		// Token: 0x04001275 RID: 4725
		private int _FLD_MAGIC5;

		// Token: 0x04001276 RID: 4726
		public int FullServiceID;

		// Token: 0x04001277 RID: 4727
		public X_Vat_Pham_Loai[] ThuCung_Thanh_TrangBi;

		// Token: 0x04001278 RID: 4728
		public X_Vat_Pham_Loai[] ThuCungVaTrangBi;

		// Token: 0x04001279 RID: 4729
		public Players Playe;

		// Token: 0x0400127A RID: 4730
		private NetState client;

		// Token: 0x0400127B RID: 4731
		public List<X_Cong_Kich_Loai> AttackList;

		// Token: 0x0400127C RID: 4732
		public bool _TuVong;
	}
}
