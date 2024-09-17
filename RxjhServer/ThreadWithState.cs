using System;
using System.Threading;

namespace RxjhServer
{
	// Token: 0x020000C7 RID: 199
	public class ThreadWithState
	{
		// Token: 0x06001268 RID: 4712 RVA: 0x00006601 File Offset: 0x00004801
		public ThreadWithState(Players players_1, X_Vo_Cong_Loai VoCongClass_1, NpcClass npcClass_1, int int_3, int int_4)
		{
			this.players_0 = players_1;
			this.VoCongClass_0 = VoCongClass_1;
			this.npcClass_0 = npcClass_1;
			this.int_0 = int_3;
			this.int_1 = int_4;
		}

		// Token: 0x06001269 RID: 4713 RVA: 0x00006630 File Offset: 0x00004830
		public ThreadWithState(Players players_1, string string_3, string string_4, string string_5, int int_3)
		{
			this.players_0 = players_1;
			this.string_0 = string_3;
			this.int_2 = int_3;
			this.string_1 = string_4;
			this.string_2 = string_5;
		}

		// Token: 0x0600126A RID: 4714 RVA: 0x001B522C File Offset: 0x001B342C
		public void ThreadProc()
		{
			Thread.Sleep(1000);
			this.players_0.AttackComputing(this.VoCongClass_0, this.npcClass_0, this.VoCongClass_0.FLD_PID, this.int_0, this.int_1);
			this.players_0.MartialArtsComboCounter++;
		}

		// Token: 0x0600126B RID: 4715 RVA: 0x0000665F File Offset: 0x0000485F
		public void ThreadProc2()
		{
			this.players_0.ChangeLineCharacterLogin(this.string_0, this.string_1, this.string_2, this.int_2);
		}

		// Token: 0x04000BCC RID: 3020
		private Players players_0;

		// Token: 0x04000BCD RID: 3021
		private X_Vo_Cong_Loai VoCongClass_0;

		// Token: 0x04000BCE RID: 3022
		private NpcClass npcClass_0;

		// Token: 0x04000BCF RID: 3023
		private int int_0;

		// Token: 0x04000BD0 RID: 3024
		private int int_1;

		// Token: 0x04000BD1 RID: 3025
		private string string_0;

		// Token: 0x04000BD2 RID: 3026
		private int int_2;

		// Token: 0x04000BD3 RID: 3027
		private string string_1;

		// Token: 0x04000BD4 RID: 3028
		private string string_2;
	}
}
