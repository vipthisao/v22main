using System;

namespace RxjhServer
{
	// Token: 0x0200009E RID: 158
	public class PVPClass
	{
		// Token: 0x170003D9 RID: 985
		// (get) Token: 0x06001021 RID: 4129 RVA: 0x001A1018 File Offset: 0x0019F218
		// (set) Token: 0x06001022 RID: 4130 RVA: 0x00005CCE File Offset: 0x00003ECE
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

		// Token: 0x170003DA RID: 986
		// (get) Token: 0x06001023 RID: 4131 RVA: 0x001A1030 File Offset: 0x0019F230
		// (set) Token: 0x06001024 RID: 4132 RVA: 0x00005CD8 File Offset: 0x00003ED8
		public int VatPhamLoaiHinh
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

		// Token: 0x170003DB RID: 987
		// (get) Token: 0x06001025 RID: 4133 RVA: 0x001A1048 File Offset: 0x0019F248
		// (set) Token: 0x06001026 RID: 4134 RVA: 0x00005CE2 File Offset: 0x00003EE2
		public int VatPhamDangCap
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

		// Token: 0x040009A1 RID: 2465
		private int int_0;

		// Token: 0x040009A2 RID: 2466
		private int int_1;

		// Token: 0x040009A3 RID: 2467
		private int int_2;
	}
}
