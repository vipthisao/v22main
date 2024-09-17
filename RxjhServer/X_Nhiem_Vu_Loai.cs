using System;
using System.Collections.Generic;

namespace RxjhServer
{
	// Token: 0x02000116 RID: 278
	public class X_Nhiem_Vu_Loai
	{
		// Token: 0x17000661 RID: 1633
		// (get) Token: 0x06001815 RID: 6165 RVA: 0x001F1A90 File Offset: 0x001EFC90
		// (set) Token: 0x06001816 RID: 6166 RVA: 0x00007D5A File Offset: 0x00005F5A
		public byte[] NhiemVu_byte
		{
			get
			{
				return this._NhiemVu_byte;
			}
			set
			{
				this._NhiemVu_byte = value;
			}
		}

		// Token: 0x17000662 RID: 1634
		// (get) Token: 0x06001817 RID: 6167 RVA: 0x001F1AA8 File Offset: 0x001EFCA8
		// (set) Token: 0x06001818 RID: 6168 RVA: 0x00007D64 File Offset: 0x00005F64
		public int NhiemVuID
		{
			get
			{
				byte[] array = new byte[2];
				Buffer.BlockCopy(this._NhiemVu_byte, 0, array, 0, 2);
				return (int)Buffer.ToInt16(array, 0);
			}
			set
			{
				Buffer.BlockCopy(Buffer.GetBytes(value), 0, this._NhiemVu_byte, 0, 2);
			}
		}

		// Token: 0x17000663 RID: 1635
		// (get) Token: 0x06001819 RID: 6169 RVA: 0x001F1AD8 File Offset: 0x001EFCD8
		// (set) Token: 0x0600181A RID: 6170 RVA: 0x00007D7C File Offset: 0x00005F7C
		public int NhiemVuGiaiDoanID
		{
			get
			{
				byte[] array = new byte[2];
				Buffer.BlockCopy(this._NhiemVu_byte, 2, array, 0, 2);
				return (int)Buffer.ToInt16(array, 0);
			}
			set
			{
				Buffer.BlockCopy(Buffer.GetBytes(value), 0, this._NhiemVu_byte, 2, 2);
			}
		}

		// Token: 0x17000664 RID: 1636
		// (get) Token: 0x0600181B RID: 6171 RVA: 0x001F1B08 File Offset: 0x001EFD08
		// (set) Token: 0x0600181C RID: 6172 RVA: 0x00007D94 File Offset: 0x00005F94
		public byte[] GiaiDoan_ThucHien_SoLieu
		{
			get
			{
				return this._GiaiDoan_ThucHien_SoLieu;
			}
			set
			{
				this._GiaiDoan_ThucHien_SoLieu = value;
			}
		}

		// Token: 0x17000665 RID: 1637
		// (get) Token: 0x0600181D RID: 6173 RVA: 0x001F1B20 File Offset: 0x001EFD20
		// (set) Token: 0x0600181E RID: 6174 RVA: 0x00007D9E File Offset: 0x00005F9E
		public int NhiemVuSwitch
		{
			get
			{
				return this.int_6;
			}
			set
			{
				this.int_6 = value;
			}
		}

		// Token: 0x17000666 RID: 1638
		// (get) Token: 0x0600181F RID: 6175 RVA: 0x001F1B38 File Offset: 0x001EFD38
		// (set) Token: 0x06001820 RID: 6176 RVA: 0x00007DA8 File Offset: 0x00005FA8
		public int NhiemVu_Type
		{
			get
			{
				return this.int_7;
			}
			set
			{
				this.int_7 = value;
			}
		}

		// Token: 0x17000667 RID: 1639
		// (get) Token: 0x06001821 RID: 6177 RVA: 0x001F1B50 File Offset: 0x001EFD50
		// (set) Token: 0x06001822 RID: 6178 RVA: 0x00007DB2 File Offset: 0x00005FB2
		public string NhiemVu_TieuSuNoiDung
		{
			get
			{
				return this.string_1;
			}
			set
			{
				this.string_1 = value;
			}
		}

		// Token: 0x17000668 RID: 1640
		// (get) Token: 0x06001823 RID: 6179 RVA: 0x001F1B68 File Offset: 0x001EFD68
		// (set) Token: 0x06001824 RID: 6180 RVA: 0x00007DBC File Offset: 0x00005FBC
		public int RwID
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

		// Token: 0x17000669 RID: 1641
		// (get) Token: 0x06001825 RID: 6181 RVA: 0x001F1B80 File Offset: 0x001EFD80
		// (set) Token: 0x06001826 RID: 6182 RVA: 0x00007DC6 File Offset: 0x00005FC6
		public string NhiemVu_Ten
		{
			get
			{
				return this.string_0;
			}
			set
			{
				this.string_0 = value;
			}
		}

		// Token: 0x1700066A RID: 1642
		// (get) Token: 0x06001827 RID: 6183 RVA: 0x001F1B98 File Offset: 0x001EFD98
		// (set) Token: 0x06001828 RID: 6184 RVA: 0x00007DD0 File Offset: 0x00005FD0
		public int NhiemVuDangCap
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

		// Token: 0x1700066B RID: 1643
		// (get) Token: 0x06001829 RID: 6185 RVA: 0x001F1BB0 File Offset: 0x001EFDB0
		// (set) Token: 0x0600182A RID: 6186 RVA: 0x00007DDA File Offset: 0x00005FDA
		public int NhiemVu_ChinhTa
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

		// Token: 0x1700066C RID: 1644
		// (get) Token: 0x0600182B RID: 6187 RVA: 0x001F1BC8 File Offset: 0x001EFDC8
		// (set) Token: 0x0600182C RID: 6188 RVA: 0x00007DE4 File Offset: 0x00005FE4
		public int NgheNghiep
		{
			get
			{
				return this.int_5;
			}
			set
			{
				this.int_5 = value;
			}
		}

		// Token: 0x1700066D RID: 1645
		// (get) Token: 0x0600182D RID: 6189 RVA: 0x001F1BE0 File Offset: 0x001EFDE0
		// (set) Token: 0x0600182E RID: 6190 RVA: 0x00007DEE File Offset: 0x00005FEE
		public X_Toa_Do_Loai ToaDo_NPC
		{
			get
			{
				return this.ToaDoClass_0;
			}
			set
			{
				this.ToaDoClass_0 = value;
			}
		}

		// Token: 0x1700066E RID: 1646
		// (get) Token: 0x0600182F RID: 6191 RVA: 0x001F1BF8 File Offset: 0x001EFDF8
		// (set) Token: 0x06001830 RID: 6192 RVA: 0x00007DF8 File Offset: 0x00005FF8
		public int NpcID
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

		// Token: 0x1700066F RID: 1647
		// (get) Token: 0x06001831 RID: 6193 RVA: 0x001F1C10 File Offset: 0x001EFE10
		// (set) Token: 0x06001832 RID: 6194 RVA: 0x00007E02 File Offset: 0x00006002
		public string NPCNAME
		{
			get
			{
				return this.string_2;
			}
			set
			{
				this.string_2 = value;
			}
		}

		// Token: 0x17000670 RID: 1648
		// (get) Token: 0x06001833 RID: 6195 RVA: 0x001F1C28 File Offset: 0x001EFE28
		// (set) Token: 0x06001834 RID: 6196 RVA: 0x00007E0C File Offset: 0x0000600C
		public List<X_Nhiem_Vu_Can_Vat_Pham_Loai> NhiemVuCanVatPham
		{
			get
			{
				return this.NhiemVuCanVatPham_;
			}
			set
			{
				this.NhiemVuCanVatPham_ = value;
			}
		}

		// Token: 0x17000671 RID: 1649
		// (get) Token: 0x06001835 RID: 6197 RVA: 0x001F1C40 File Offset: 0x001EFE40
		// (set) Token: 0x06001836 RID: 6198 RVA: 0x00007E16 File Offset: 0x00006016
		public List<X_Nhiem_Vu_Thu_Hoach_Duoc_Vat_Pham_Loai> NhiemVu_NhanVatPham
		{
			get
			{
				return this.NhiemVuThuDuocVatPham_;
			}
			set
			{
				this.NhiemVuThuDuocVatPham_ = value;
			}
		}

		// Token: 0x17000672 RID: 1650
		// (get) Token: 0x06001837 RID: 6199 RVA: 0x001F1C58 File Offset: 0x001EFE58
		// (set) Token: 0x06001838 RID: 6200 RVA: 0x00007E20 File Offset: 0x00006020
		public int NhiemVuGiaiDoan_SoLuong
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

		// Token: 0x17000673 RID: 1651
		// (get) Token: 0x06001839 RID: 6201 RVA: 0x001F1C70 File Offset: 0x001EFE70
		// (set) Token: 0x0600183A RID: 6202 RVA: 0x00007E2A File Offset: 0x0000602A
		public List<X_Nhiem_Vu_Giai_Doan_Loai> NhiemVu_GiaiDoan
		{
			get
			{
				return this._NhiemVu_GiaiDoan;
			}
			set
			{
				this._NhiemVu_GiaiDoan = value;
			}
		}

		// Token: 0x0600183B RID: 6203 RVA: 0x001F1C88 File Offset: 0x001EFE88
		public X_Nhiem_Vu_Loai(byte[] byte_0)
		{
			this.NhiemVu_byte = byte_0;
		}

		// Token: 0x0600183C RID: 6204 RVA: 0x001F1CDC File Offset: 0x001EFEDC
		public X_Nhiem_Vu_Loai()
		{
			this.NhiemVu_byte = new byte[30];
		}

		// Token: 0x0600183D RID: 6205 RVA: 0x001F1D38 File Offset: 0x001EFF38
		public X_Nhiem_Vu_Loai GetRW(int int_8)
		{
			foreach (X_Nhiem_Vu_Loai x_Nhiem_Vu_Loai in World.NhiemVulist.Values)
			{
				bool flag = x_Nhiem_Vu_Loai.RwID == int_8;
				if (flag)
				{
					return x_Nhiem_Vu_Loai;
				}
			}
			return null;
		}

		// Token: 0x040012BF RID: 4799
		private string string_0 = string.Empty;

		// Token: 0x040012C0 RID: 4800
		private X_Toa_Do_Loai ToaDoClass_0 = new X_Toa_Do_Loai();

		// Token: 0x040012C1 RID: 4801
		private List<X_Nhiem_Vu_Can_Vat_Pham_Loai> NhiemVuCanVatPham_ = new List<X_Nhiem_Vu_Can_Vat_Pham_Loai>();

		// Token: 0x040012C2 RID: 4802
		private List<X_Nhiem_Vu_Thu_Hoach_Duoc_Vat_Pham_Loai> NhiemVuThuDuocVatPham_ = new List<X_Nhiem_Vu_Thu_Hoach_Duoc_Vat_Pham_Loai>();

		// Token: 0x040012C3 RID: 4803
		private List<X_Nhiem_Vu_Giai_Doan_Loai> _NhiemVu_GiaiDoan = new List<X_Nhiem_Vu_Giai_Doan_Loai>();

		// Token: 0x040012C4 RID: 4804
		private int int_0;

		// Token: 0x040012C5 RID: 4805
		private int int_1;

		// Token: 0x040012C6 RID: 4806
		private int int_2;

		// Token: 0x040012C7 RID: 4807
		private int int_3;

		// Token: 0x040012C8 RID: 4808
		private int int_4;

		// Token: 0x040012C9 RID: 4809
		private int int_5;

		// Token: 0x040012CA RID: 4810
		private string string_1;

		// Token: 0x040012CB RID: 4811
		private int int_6;

		// Token: 0x040012CC RID: 4812
		private int int_7;

		// Token: 0x040012CD RID: 4813
		private byte[] _GiaiDoan_ThucHien_SoLieu;

		// Token: 0x040012CE RID: 4814
		private byte[] _NhiemVu_byte;

		// Token: 0x040012CF RID: 4815
		private string string_2;
	}
}
