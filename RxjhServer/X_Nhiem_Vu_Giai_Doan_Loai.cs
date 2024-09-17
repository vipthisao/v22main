using System;
using System.Collections.Generic;

namespace RxjhServer
{
	// Token: 0x02000115 RID: 277
	public class X_Nhiem_Vu_Giai_Doan_Loai
	{
		// Token: 0x17000656 RID: 1622
		// (get) Token: 0x060017FD RID: 6141 RVA: 0x001F183C File Offset: 0x001EFA3C
		// (set) Token: 0x060017FE RID: 6142 RVA: 0x00007CEC File Offset: 0x00005EEC
		public string NPCNAME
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

		// Token: 0x17000657 RID: 1623
		// (get) Token: 0x060017FF RID: 6143 RVA: 0x001F1854 File Offset: 0x001EFA54
		// (set) Token: 0x06001800 RID: 6144 RVA: 0x00007CF6 File Offset: 0x00005EF6
		public string NhiemVu_GiaiDoanNoiDung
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

		// Token: 0x17000658 RID: 1624
		// (get) Token: 0x06001801 RID: 6145 RVA: 0x001F186C File Offset: 0x001EFA6C
		// (set) Token: 0x06001802 RID: 6146 RVA: 0x00007D00 File Offset: 0x00005F00
		public int GiaiDoanID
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

		// Token: 0x17000659 RID: 1625
		// (get) Token: 0x06001803 RID: 6147 RVA: 0x001F1884 File Offset: 0x001EFA84
		// (set) Token: 0x06001804 RID: 6148 RVA: 0x00007D0A File Offset: 0x00005F0A
		public int GiaiDoan_TrangThai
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

		// Token: 0x1700065A RID: 1626
		// (get) Token: 0x06001805 RID: 6149 RVA: 0x001F189C File Offset: 0x001EFA9C
		// (set) Token: 0x06001806 RID: 6150 RVA: 0x00007D14 File Offset: 0x00005F14
		public int MucDo_KhoKhan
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

		// Token: 0x1700065B RID: 1627
		// (get) Token: 0x06001807 RID: 6151 RVA: 0x001F18B4 File Offset: 0x001EFAB4
		// (set) Token: 0x06001808 RID: 6152 RVA: 0x00007D1E File Offset: 0x00005F1E
		public int NpcID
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

		// Token: 0x1700065C RID: 1628
		// (get) Token: 0x06001809 RID: 6153 RVA: 0x001F18CC File Offset: 0x001EFACC
		// (set) Token: 0x0600180A RID: 6154 RVA: 0x00007D28 File Offset: 0x00005F28
		public int NpcMAP_ID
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

		// Token: 0x1700065D RID: 1629
		// (get) Token: 0x0600180B RID: 6155 RVA: 0x001F18E4 File Offset: 0x001EFAE4
		// (set) Token: 0x0600180C RID: 6156 RVA: 0x00007D32 File Offset: 0x00005F32
		public int ToaDo_NPCX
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

		// Token: 0x1700065E RID: 1630
		// (get) Token: 0x0600180D RID: 6157 RVA: 0x001F18FC File Offset: 0x001EFAFC
		// (set) Token: 0x0600180E RID: 6158 RVA: 0x00007D3C File Offset: 0x00005F3C
		public int ToaDo_NPCY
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

		// Token: 0x1700065F RID: 1631
		// (get) Token: 0x0600180F RID: 6159 RVA: 0x001F1914 File Offset: 0x001EFB14
		// (set) Token: 0x06001810 RID: 6160 RVA: 0x00007D46 File Offset: 0x00005F46
		public string NhiemVuDieuKienPhuHopNhacNho1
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

		// Token: 0x17000660 RID: 1632
		// (get) Token: 0x06001811 RID: 6161 RVA: 0x001F192C File Offset: 0x001EFB2C
		// (set) Token: 0x06001812 RID: 6162 RVA: 0x00007D50 File Offset: 0x00005F50
		public string NhiemVuDieuKienKhongPhuHopNhacNho1
		{
			get
			{
				return this.string_3;
			}
			set
			{
				this.string_3 = value;
			}
		}

		// Token: 0x06001813 RID: 6163 RVA: 0x001F1944 File Offset: 0x001EFB44
		public X_Nhiem_Vu_Giai_Doan_Loai GetRWJD(int int_7, int int_8)
		{
			X_Nhiem_Vu_Giai_Doan_Loai x_Nhiem_Vu_Giai_Doan_Loai;
			try
			{
				foreach (X_Nhiem_Vu_Loai x_Nhiem_Vu_Loai in World.NhiemVulist.Values)
				{
					bool flag = x_Nhiem_Vu_Loai.RwID == int_7;
					if (flag)
					{
						return x_Nhiem_Vu_Loai.NhiemVu_GiaiDoan[int_8];
					}
				}
				x_Nhiem_Vu_Giai_Doan_Loai = null;
			}
			catch
			{
				x_Nhiem_Vu_Giai_Doan_Loai = null;
			}
			return x_Nhiem_Vu_Giai_Doan_Loai;
		}

		// Token: 0x040012A9 RID: 4777
		private string string_0 = string.Empty;

		// Token: 0x040012AA RID: 4778
		private string string_1 = string.Empty;

		// Token: 0x040012AB RID: 4779
		private int int_0 = -1;

		// Token: 0x040012AC RID: 4780
		public Dictionary<int, X_Giai_Doan_Can_Vat_Pham_Loai> GiaiDoanCanVatPham_ = new Dictionary<int, X_Giai_Doan_Can_Vat_Pham_Loai>();

		// Token: 0x040012AD RID: 4781
		public Dictionary<int, X_Giai_Doan_Ban_Thuong_Vat_Pham_Loai> GiaiDoanPhanThuongVatPham_ = new Dictionary<int, X_Giai_Doan_Ban_Thuong_Vat_Pham_Loai>();

		// Token: 0x040012AE RID: 4782
		private string string_2 = string.Empty;

		// Token: 0x040012AF RID: 4783
		public string NhiemVuDieuKienPhuHopNhacNho2 = string.Empty;

		// Token: 0x040012B0 RID: 4784
		public string NhiemVuDieuKienPhuHopNhacNho3 = string.Empty;

		// Token: 0x040012B1 RID: 4785
		public string NhiemVuDieuKienPhuHopNhacNho4 = string.Empty;

		// Token: 0x040012B2 RID: 4786
		public string NhiemVuDieuKienPhuHopNhacNho5 = string.Empty;

		// Token: 0x040012B3 RID: 4787
		private string string_3 = string.Empty;

		// Token: 0x040012B4 RID: 4788
		public string NhiemVuDieuKienKhongPhuHopNhacNho2 = string.Empty;

		// Token: 0x040012B5 RID: 4789
		public string NhiemVuDieuKienKhongPhuHopNhacNho3 = string.Empty;

		// Token: 0x040012B6 RID: 4790
		public string NhiemVuDieuKienKhongPhuHopNhacNho4 = string.Empty;

		// Token: 0x040012B7 RID: 4791
		public string NhiemVuDieuKienKhongPhuHopNhacNho5 = string.Empty;

		// Token: 0x040012B8 RID: 4792
		private int int_1;

		// Token: 0x040012B9 RID: 4793
		private int int_2;

		// Token: 0x040012BA RID: 4794
		private int int_3;

		// Token: 0x040012BB RID: 4795
		private int int_4;

		// Token: 0x040012BC RID: 4796
		private int int_5;

		// Token: 0x040012BD RID: 4797
		private int int_6;

		// Token: 0x040012BE RID: 4798
		public int Npc_UnKnow1;
	}
}
