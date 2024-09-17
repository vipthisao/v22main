using System;

namespace RxjhServer
{
	// Token: 0x0200003D RID: 61
	public class BuffTanThuClass
	{
		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x06000364 RID: 868 RVA: 0x0001DCD4 File Offset: 0x0001BED4
		// (set) Token: 0x06000365 RID: 869 RVA: 0x00003364 File Offset: 0x00001564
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

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x06000366 RID: 870 RVA: 0x0001DCEC File Offset: 0x0001BEEC
		// (set) Token: 0x06000367 RID: 871 RVA: 0x0000336E File Offset: 0x0000156E
		public int Buff_Level
		{
			get
			{
				return this._Buff_Level;
			}
			set
			{
				this._Buff_Level = value;
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x06000368 RID: 872 RVA: 0x0001DD04 File Offset: 0x0001BF04
		// (set) Token: 0x06000369 RID: 873 RVA: 0x00003378 File Offset: 0x00001578
		public int Buff_LevelX
		{
			get
			{
				return this._Buff_LevelX;
			}
			set
			{
				this._Buff_LevelX = value;
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x0600036A RID: 874 RVA: 0x0001DD1C File Offset: 0x0001BF1C
		// (set) Token: 0x0600036B RID: 875 RVA: 0x00003382 File Offset: 0x00001582
		public int Buff_TrungSinh
		{
			get
			{
				return this._Buff_TrungSinh;
			}
			set
			{
				this._Buff_TrungSinh = value;
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x0600036C RID: 876 RVA: 0x0001DD34 File Offset: 0x0001BF34
		// (set) Token: 0x0600036D RID: 877 RVA: 0x0000338C File Offset: 0x0000158C
		public int Buff_Exp
		{
			get
			{
				return this._Buff_Exp;
			}
			set
			{
				this._Buff_Exp = value;
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x0600036E RID: 878 RVA: 0x0001DD4C File Offset: 0x0001BF4C
		// (set) Token: 0x0600036F RID: 879 RVA: 0x00003396 File Offset: 0x00001596
		public int Buff_ItemID
		{
			get
			{
				return this._Buff_ItemID;
			}
			set
			{
				this._Buff_ItemID = value;
			}
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x06000370 RID: 880 RVA: 0x0001DD64 File Offset: 0x0001BF64
		// (set) Token: 0x06000371 RID: 881 RVA: 0x000033A0 File Offset: 0x000015A0
		public string Buff_Name
		{
			get
			{
				return this._Buff_Name;
			}
			set
			{
				this._Buff_Name = value;
			}
		}

		// Token: 0x06000372 RID: 882 RVA: 0x0001DD7C File Offset: 0x0001BF7C
		public static BuffTanThuClass GetBuffTanThu(int level, int trungsinh)
		{
			foreach (BuffTanThuClass buffTanThuClass in World.List_BuffTanThu.Values)
			{
				bool flag = buffTanThuClass.Buff_TrungSinh != 0 && buffTanThuClass.Buff_TrungSinh == trungsinh;
				if (flag)
				{
					return buffTanThuClass;
				}
			}
			foreach (BuffTanThuClass buffTanThuClass2 in World.List_BuffTanThu.Values)
			{
				bool flag2 = buffTanThuClass2.Buff_Level != 0 && buffTanThuClass2.Buff_LevelX != 0 && buffTanThuClass2.Buff_Level <= level && buffTanThuClass2.Buff_LevelX >= level;
				if (flag2)
				{
					return buffTanThuClass2;
				}
			}
			return null;
		}

		// Token: 0x0400016F RID: 367
		private int _ID;

		// Token: 0x04000170 RID: 368
		private string _Buff_Name;

		// Token: 0x04000171 RID: 369
		private int _Buff_Level;

		// Token: 0x04000172 RID: 370
		private int _Buff_LevelX;

		// Token: 0x04000173 RID: 371
		private int _Buff_TrungSinh;

		// Token: 0x04000174 RID: 372
		private int _Buff_Exp;

		// Token: 0x04000175 RID: 373
		private int _Buff_ItemID;
	}
}
