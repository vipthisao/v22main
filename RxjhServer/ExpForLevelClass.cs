using System;

namespace RxjhServer
{
	// Token: 0x02000054 RID: 84
	public class ExpForLevelClass
	{
		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x06000487 RID: 1159 RVA: 0x00028744 File Offset: 0x00026944
		// (set) Token: 0x06000488 RID: 1160 RVA: 0x000036F5 File Offset: 0x000018F5
		public int ID
		{
			get
			{
				return this._ID;
			}
			set
			{
				this._ID = value;
			}
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x06000489 RID: 1161 RVA: 0x0002875C File Offset: 0x0002695C
		// (set) Token: 0x0600048A RID: 1162 RVA: 0x000036FF File Offset: 0x000018FF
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

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x0600048B RID: 1163 RVA: 0x00028774 File Offset: 0x00026974
		// (set) Token: 0x0600048C RID: 1164 RVA: 0x00003709 File Offset: 0x00001909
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

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x0600048D RID: 1165 RVA: 0x0002878C File Offset: 0x0002698C
		// (set) Token: 0x0600048E RID: 1166 RVA: 0x00003713 File Offset: 0x00001913
		public long FLD_EXP_PER_MINUTE
		{
			get
			{
				return this._FLD_EXP_PER_MINUTE;
			}
			set
			{
				this._FLD_EXP_PER_MINUTE = value;
			}
		}

		// Token: 0x0600048F RID: 1167 RVA: 0x000287A4 File Offset: 0x000269A4
		public static long Get_ExpPerMinute(int level)
		{
			foreach (ExpForLevelClass expForLevelClass in World.List_Level.Values)
			{
				bool flag = expForLevelClass.FLD_LEVEL == level;
				if (flag)
				{
					return expForLevelClass.FLD_EXP_PER_MINUTE;
				}
			}
			return 0L;
		}

		// Token: 0x04000208 RID: 520
		private int _ID;

		// Token: 0x04000209 RID: 521
		private int _FLD_LEVEL;

		// Token: 0x0400020A RID: 522
		private long _FLD_EXP;

		// Token: 0x0400020B RID: 523
		private long _FLD_EXP_PER_MINUTE;
	}
}
