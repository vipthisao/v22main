using System;

namespace RxjhServer
{
	// Token: 0x020000F9 RID: 249
	public class X_Cong_Huu_Duoc_Pham_Loai
	{
		// Token: 0x170004E9 RID: 1257
		// (get) Token: 0x060014C9 RID: 5321 RVA: 0x001EAF14 File Offset: 0x001E9114
		// (set) Token: 0x060014CA RID: 5322 RVA: 0x00006DFF File Offset: 0x00004FFF
		public int DuocPhamID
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

		// Token: 0x170004EA RID: 1258
		// (get) Token: 0x060014CB RID: 5323 RVA: 0x001EAF2C File Offset: 0x001E912C
		// (set) Token: 0x060014CC RID: 5324 RVA: 0x00006E09 File Offset: 0x00005009
		public uint ThoiGian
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

		// Token: 0x040010F7 RID: 4343
		private int int_0;

		// Token: 0x040010F8 RID: 4344
		private uint int_1;
	}
}
