using System;
using System.Collections.Generic;

namespace RxjhServer
{
	// Token: 0x020000A3 RID: 163
	public class RandomItemOptionsClass
	{
		// Token: 0x170003ED RID: 1005
		// (get) Token: 0x06001084 RID: 4228 RVA: 0x001AA394 File Offset: 0x001A8594
		// (set) Token: 0x06001085 RID: 4229 RVA: 0x00005E5B File Offset: 0x0000405B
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

		// Token: 0x170003EE RID: 1006
		// (get) Token: 0x06001086 RID: 4230 RVA: 0x001AA3AC File Offset: 0x001A85AC
		// (set) Token: 0x06001087 RID: 4231 RVA: 0x00005E65 File Offset: 0x00004065
		public string FLD_Name
		{
			get
			{
				return this._FLD_Name;
			}
			set
			{
				this._FLD_Name = value;
			}
		}

		// Token: 0x170003EF RID: 1007
		// (get) Token: 0x06001088 RID: 4232 RVA: 0x001AA3C4 File Offset: 0x001A85C4
		// (set) Token: 0x06001089 RID: 4233 RVA: 0x00005E6F File Offset: 0x0000406F
		public int FLD_Option
		{
			get
			{
				return this._FLD_Option;
			}
			set
			{
				this._FLD_Option = value;
			}
		}

		// Token: 0x170003F0 RID: 1008
		// (get) Token: 0x0600108A RID: 4234 RVA: 0x001AA3DC File Offset: 0x001A85DC
		// (set) Token: 0x0600108B RID: 4235 RVA: 0x00005E79 File Offset: 0x00004079
		public int FLD_Line
		{
			get
			{
				return this._FLD_Line;
			}
			set
			{
				this._FLD_Line = value;
			}
		}

		// Token: 0x170003F1 RID: 1009
		// (get) Token: 0x0600108C RID: 4236 RVA: 0x001AA3F4 File Offset: 0x001A85F4
		// (set) Token: 0x0600108D RID: 4237 RVA: 0x00005E83 File Offset: 0x00004083
		public int FLD_PP
		{
			get
			{
				return this._FLD_PP;
			}
			set
			{
				this._FLD_PP = value;
			}
		}

		// Token: 0x170003F2 RID: 1010
		// (get) Token: 0x0600108E RID: 4238 RVA: 0x001AA40C File Offset: 0x001A860C
		// (set) Token: 0x0600108F RID: 4239 RVA: 0x00005E8D File Offset: 0x0000408D
		public int FLD_NguyenLieuID
		{
			get
			{
				return this._FLD_NguyenLieuID;
			}
			set
			{
				this._FLD_NguyenLieuID = value;
			}
		}

		// Token: 0x170003F3 RID: 1011
		// (get) Token: 0x06001090 RID: 4240 RVA: 0x001AA424 File Offset: 0x001A8624
		// (set) Token: 0x06001091 RID: 4241 RVA: 0x00005E97 File Offset: 0x00004097
		public int FLD_TayLuyen_Type
		{
			get
			{
				return this._FLD_TayLuyen_Type;
			}
			set
			{
				this._FLD_TayLuyen_Type = value;
			}
		}

		// Token: 0x06001092 RID: 4242 RVA: 0x001AA43C File Offset: 0x001A863C
		public static RandomItemOptionsClass Get_ItemOptions(int itemid, int type)
		{
			List<RandomItemOptionsClass> list = new List<RandomItemOptionsClass>();
			foreach (RandomItemOptionsClass randomItemOptionsClass in World.List_RandomItemOption.Values)
			{
				bool flag = randomItemOptionsClass.FLD_NguyenLieuID == itemid && randomItemOptionsClass.FLD_TayLuyen_Type == type;
				if (flag)
				{
					list.Add(randomItemOptionsClass);
				}
			}
			bool flag2 = list.Count > 0;
			if (flag2)
			{
				int num = 0;
				for (int i = 0; i < list.Count; i++)
				{
					num += list[i].FLD_PP;
				}
				int num2 = new Random(World.GetRandomSeed()).Next(1, num + 1);
				int num3 = 0;
				foreach (RandomItemOptionsClass randomItemOptionsClass2 in list)
				{
					num3 += randomItemOptionsClass2.FLD_PP;
					bool flag3 = num3 >= num2;
					if (flag3)
					{
						return randomItemOptionsClass2;
					}
				}
			}
			return null;
		}

		// Token: 0x04000A6A RID: 2666
		private int _ID;

		// Token: 0x04000A6B RID: 2667
		private string _FLD_Name;

		// Token: 0x04000A6C RID: 2668
		private int _FLD_Option;

		// Token: 0x04000A6D RID: 2669
		private int _FLD_Line;

		// Token: 0x04000A6E RID: 2670
		private int _FLD_PP;

		// Token: 0x04000A6F RID: 2671
		private int _FLD_NguyenLieuID;

		// Token: 0x04000A70 RID: 2672
		private int _FLD_TayLuyen_Type;
	}
}
