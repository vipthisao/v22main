using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing.Design;

namespace RxjhTool
{
	// Token: 0x02000029 RID: 41
	public class NhiemVu_GiaiDoanClass
	{
		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060001AC RID: 428 RVA: 0x0000CCA8 File Offset: 0x0000AEA8
		// (set) Token: 0x060001AD RID: 429 RVA: 0x00002D66 File Offset: 0x00000F66
		[Editor(typeof(MultilineStringEditor), typeof(UITypeEditor))]
		[Description("当前GiaiDoanNhacNho内容")]
		[Category("GiaiDoan内容")]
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

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060001AE RID: 430 RVA: 0x0000CCC0 File Offset: 0x0000AEC0
		// (set) Token: 0x060001AF RID: 431 RVA: 0x00002D70 File Offset: 0x00000F70
		[Description("NpcID")]
		[Category("CoBan")]
		public int NpcID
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

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060001B0 RID: 432 RVA: 0x0000CCD8 File Offset: 0x0000AED8
		// (set) Token: 0x060001B1 RID: 433 RVA: 0x00002D7A File Offset: 0x00000F7A
		[Category("CoBan")]
		[Description("MAP_ID")]
		public int NpcMAP_ID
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

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060001B2 RID: 434 RVA: 0x0000CCF0 File Offset: 0x0000AEF0
		// (set) Token: 0x060001B3 RID: 435 RVA: 0x00002D84 File Offset: 0x00000F84
		[Description("ToaDoX")]
		[Category("CoBan")]
		public int ToaDo_NPCX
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

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060001B4 RID: 436 RVA: 0x0000CD08 File Offset: 0x0000AF08
		// (set) Token: 0x060001B5 RID: 437 RVA: 0x00002D8E File Offset: 0x00000F8E
		[Description("ToaDoY")]
		[Category("CoBan")]
		public int ToaDo_NPCY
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

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060001B6 RID: 438 RVA: 0x0000CD20 File Offset: 0x0000AF20
		// (set) Token: 0x060001B7 RID: 439 RVA: 0x00002D98 File Offset: 0x00000F98
		[Description("要完成当前GiaiDoanNhiemVu需要的VatPham")]
		[Category("CanVatPham")]
		[Editor(typeof(MyCanVatPhamCollectionEditor), typeof(UITypeEditor))]
		public List<NhiemVu_YeuCaiVatPhamCLass> CanVatPham
		{
			get
			{
				return this._CanVatPham;
			}
			set
			{
				this._CanVatPham = value;
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060001B8 RID: 440 RVA: 0x0000CD38 File Offset: 0x0000AF38
		// (set) Token: 0x060001B9 RID: 441 RVA: 0x00002DA2 File Offset: 0x00000FA2
		[Editor(typeof(MultilineStringEditor), typeof(UITypeEditor))]
		[Description("ToaDoY")]
		[Category("NhacNho内容")]
		public string NhiemVuDieuKienPhuHopNhacNho1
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

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060001BA RID: 442 RVA: 0x0000CD50 File Offset: 0x0000AF50
		// (set) Token: 0x060001BB RID: 443 RVA: 0x00002DAC File Offset: 0x00000FAC
		[Description("ToaDoY")]
		[Editor(typeof(MultilineStringEditor), typeof(UITypeEditor))]
		[Category("NhacNho内容")]
		public string NhiemVuDieuKienKhongPhuHopNhacNho1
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

		// Token: 0x04000050 RID: 80
		private string string_0 = string.Empty;

		// Token: 0x04000051 RID: 81
		private List<NhiemVu_YeuCaiVatPhamCLass> _CanVatPham = new List<NhiemVu_YeuCaiVatPhamCLass>();

		// Token: 0x04000052 RID: 82
		private string string_1 = string.Empty;

		// Token: 0x04000053 RID: 83
		public string NhiemVuDieuKienPhuHopNhacNho2 = string.Empty;

		// Token: 0x04000054 RID: 84
		public string NhiemVuDieuKienPhuHopNhacNho3 = string.Empty;

		// Token: 0x04000055 RID: 85
		public string NhiemVuDieuKienPhuHopNhacNho4 = string.Empty;

		// Token: 0x04000056 RID: 86
		public string NhiemVuDieuKienPhuHopNhacNho5 = string.Empty;

		// Token: 0x04000057 RID: 87
		private string string_2 = string.Empty;

		// Token: 0x04000058 RID: 88
		public string NhiemVuDieuKienKhongPhuHopNhacNho2 = string.Empty;

		// Token: 0x04000059 RID: 89
		public string NhiemVuDieuKienKhongPhuHopNhacNho3 = string.Empty;

		// Token: 0x0400005A RID: 90
		public string NhiemVuDieuKienKhongPhuHopNhacNho4 = string.Empty;

		// Token: 0x0400005B RID: 91
		public string NhiemVuDieuKienKhongPhuHopNhacNho5 = string.Empty;

		// Token: 0x0400005C RID: 92
		private int int_0;

		// Token: 0x0400005D RID: 93
		private int int_1;

		// Token: 0x0400005E RID: 94
		private int int_2;

		// Token: 0x0400005F RID: 95
		private int int_3;

		// Token: 0x04000060 RID: 96
		public int Npc_UnKnow1;
	}
}
