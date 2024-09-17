using System;

namespace RxjhServer
{
	// Token: 0x02000030 RID: 48
	public class AscQigongOptionClass
	{
		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000242 RID: 578 RVA: 0x0001680C File Offset: 0x00014A0C
		// (set) Token: 0x06000243 RID: 579 RVA: 0x00002FBB File Offset: 0x000011BB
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

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000244 RID: 580 RVA: 0x00016824 File Offset: 0x00014A24
		// (set) Token: 0x06000245 RID: 581 RVA: 0x00002FC5 File Offset: 0x000011C5
		public int FLD_PID
		{
			get
			{
				return this._FLD_PID;
			}
			set
			{
				this._FLD_PID = value;
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x06000246 RID: 582 RVA: 0x0001683C File Offset: 0x00014A3C
		// (set) Token: 0x06000247 RID: 583 RVA: 0x00002FCF File Offset: 0x000011CF
		public int FLD_INDEX
		{
			get
			{
				return this._FLD_INDEX;
			}
			set
			{
				this._FLD_INDEX = value;
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x06000248 RID: 584 RVA: 0x00016854 File Offset: 0x00014A54
		// (set) Token: 0x06000249 RID: 585 RVA: 0x00002FD9 File Offset: 0x000011D9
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

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x0600024A RID: 586 RVA: 0x0001686C File Offset: 0x00014A6C
		// (set) Token: 0x0600024B RID: 587 RVA: 0x00002FE3 File Offset: 0x000011E3
		public string FLD_NAME
		{
			get
			{
				return this._FLD_NAME;
			}
			set
			{
				this._FLD_NAME = value;
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x0600024C RID: 588 RVA: 0x00016884 File Offset: 0x00014A84
		// (set) Token: 0x0600024D RID: 589 RVA: 0x00002FED File Offset: 0x000011ED
		public string FLD_DES
		{
			get
			{
				return this._FLD_DES;
			}
			set
			{
				this._FLD_DES = value;
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x0600024E RID: 590 RVA: 0x0001689C File Offset: 0x00014A9C
		// (set) Token: 0x0600024F RID: 591 RVA: 0x00002FF7 File Offset: 0x000011F7
		public double FLD_Chiso1
		{
			get
			{
				return this._FLD_Chiso1;
			}
			set
			{
				this._FLD_Chiso1 = value;
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000250 RID: 592 RVA: 0x000168B4 File Offset: 0x00014AB4
		// (set) Token: 0x06000251 RID: 593 RVA: 0x00003001 File Offset: 0x00001201
		public double FLD_Chiso2
		{
			get
			{
				return this._FLD_Chiso2;
			}
			set
			{
				this._FLD_Chiso2 = value;
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x06000252 RID: 594 RVA: 0x000168CC File Offset: 0x00014ACC
		// (set) Token: 0x06000253 RID: 595 RVA: 0x0000300B File Offset: 0x0000120B
		public double FLD_Bonus1
		{
			get
			{
				return this._FLD_Bonus1;
			}
			set
			{
				this._FLD_Bonus1 = value;
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x06000254 RID: 596 RVA: 0x000168E4 File Offset: 0x00014AE4
		// (set) Token: 0x06000255 RID: 597 RVA: 0x00003015 File Offset: 0x00001215
		public double FLD_Bonus2
		{
			get
			{
				return this._FLD_Bonus2;
			}
			set
			{
				this._FLD_Bonus2 = value;
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x06000256 RID: 598 RVA: 0x000168FC File Offset: 0x00014AFC
		// (set) Token: 0x06000257 RID: 599 RVA: 0x0000301F File Offset: 0x0000121F
		public double FLD_Hieuqua1
		{
			get
			{
				return this._FLD_Hieuqua1;
			}
			set
			{
				this._FLD_Hieuqua1 = value;
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x06000258 RID: 600 RVA: 0x00016914 File Offset: 0x00014B14
		// (set) Token: 0x06000259 RID: 601 RVA: 0x00003029 File Offset: 0x00001229
		public double FLD_Hieuqua2
		{
			get
			{
				return this._FLD_Hieuqua2;
			}
			set
			{
				this._FLD_Hieuqua2 = value;
			}
		}

		// Token: 0x0600025A RID: 602 RVA: 0x0001692C File Offset: 0x00014B2C
		public static AscQigongOptionClass GetQigongOption(int id)
		{
			foreach (AscQigongOptionClass ascQigongOptionClass in World.List_AscQigongOption.Values)
			{
				bool flag = ascQigongOptionClass.FLD_PID == id;
				if (flag)
				{
					return ascQigongOptionClass;
				}
			}
			return null;
		}

		// Token: 0x0600025B RID: 603 RVA: 0x00016998 File Offset: 0x00014B98
		public static double Get_HieuUng_Value(int qigong_id, int type = 0)
		{
			AscQigongOptionClass ascQigongOptionClass = World.List_AscQigongOption[qigong_id];
			bool flag = type == 0;
			double num;
			if (flag)
			{
				num = ascQigongOptionClass.FLD_Hieuqua1;
			}
			else
			{
				bool flag2 = type == 1;
				if (flag2)
				{
					num = ascQigongOptionClass.FLD_Hieuqua2;
				}
				else
				{
					num = 0.0;
				}
			}
			return num;
		}

		// Token: 0x0600025C RID: 604 RVA: 0x0001692C File Offset: 0x00014B2C
		public static AscQigongOptionClass GetQigongOption_byPID(int pid)
		{
			foreach (AscQigongOptionClass ascQigongOptionClass in World.List_AscQigongOption.Values)
			{
				bool flag = ascQigongOptionClass.FLD_PID == pid;
				if (flag)
				{
					return ascQigongOptionClass;
				}
			}
			return null;
		}

		// Token: 0x0600025D RID: 605 RVA: 0x000169EC File Offset: 0x00014BEC
		public static int GetQigongPid(int index, int job)
		{
			foreach (AscQigongOptionClass ascQigongOptionClass in World.List_AscQigongOption.Values)
			{
				bool flag = ascQigongOptionClass.FLD_JOB == job && ascQigongOptionClass.FLD_INDEX == index;
				if (flag)
				{
					return ascQigongOptionClass.FLD_PID;
				}
			}
			return 0;
		}

		// Token: 0x040000EE RID: 238
		private int _ID;

		// Token: 0x040000EF RID: 239
		private int _FLD_PID;

		// Token: 0x040000F0 RID: 240
		private int _FLD_INDEX;

		// Token: 0x040000F1 RID: 241
		private int _FLD_JOB;

		// Token: 0x040000F2 RID: 242
		private double _FLD_Chiso1;

		// Token: 0x040000F3 RID: 243
		private double _FLD_Chiso2;

		// Token: 0x040000F4 RID: 244
		private double _FLD_Bonus1;

		// Token: 0x040000F5 RID: 245
		private double _FLD_Bonus2;

		// Token: 0x040000F6 RID: 246
		private double _FLD_Hieuqua1;

		// Token: 0x040000F7 RID: 247
		private double _FLD_Hieuqua2;

		// Token: 0x040000F8 RID: 248
		private string _FLD_NAME;

		// Token: 0x040000F9 RID: 249
		private string _FLD_DES;
	}
}
