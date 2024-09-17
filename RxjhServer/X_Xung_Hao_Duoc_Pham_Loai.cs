using System;

namespace RxjhServer
{
	// Token: 0x02000133 RID: 307
	public class X_Xung_Hao_Duoc_Pham_Loai
	{
		// Token: 0x170007ED RID: 2029
		// (get) Token: 0x06001B8C RID: 7052 RVA: 0x00213C14 File Offset: 0x00211E14
		// (set) Token: 0x06001B8D RID: 7053 RVA: 0x00008EC0 File Offset: 0x000070C0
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

		// Token: 0x170007EE RID: 2030
		// (get) Token: 0x06001B8E RID: 7054 RVA: 0x00213C2C File Offset: 0x00211E2C
		// (set) Token: 0x06001B8F RID: 7055 RVA: 0x00008ECA File Offset: 0x000070CA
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

		// Token: 0x170007EF RID: 2031
		// (get) Token: 0x06001B90 RID: 7056 RVA: 0x00213C44 File Offset: 0x00211E44
		// (set) Token: 0x06001B91 RID: 7057 RVA: 0x00008ED4 File Offset: 0x000070D4
		public long ThoiGian_Test
		{
			get
			{
				return this._ThoiGian_Test;
			}
			set
			{
				this._ThoiGian_Test = value;
			}
		}

		// Token: 0x06001B92 RID: 7058 RVA: 0x00008EDE File Offset: 0x000070DE
		public static void TitlePill_EndEvent(int pid, Players play)
		{
			play.TitleDrug.Remove(pid);
			play.NewDrugEffects(pid, 0, 0U, 0U);
		}

		// Token: 0x04001484 RID: 5252
		private int int_0;

		// Token: 0x04001485 RID: 5253
		private uint int_1;

		// Token: 0x04001486 RID: 5254
		private long _ThoiGian_Test;
	}
}
