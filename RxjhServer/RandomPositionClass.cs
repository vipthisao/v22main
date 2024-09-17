using System;
using System.Collections.Generic;

namespace RxjhServer
{
	// Token: 0x020000A5 RID: 165
	public class RandomPositionClass
	{
		// Token: 0x17000400 RID: 1024
		// (get) Token: 0x060010AE RID: 4270 RVA: 0x001AA870 File Offset: 0x001A8A70
		// (set) Token: 0x060010AF RID: 4271 RVA: 0x00005F19 File Offset: 0x00004119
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

		// Token: 0x17000401 RID: 1025
		// (get) Token: 0x060010B0 RID: 4272 RVA: 0x001AA888 File Offset: 0x001A8A88
		// (set) Token: 0x060010B1 RID: 4273 RVA: 0x00005F23 File Offset: 0x00004123
		public int FLD_MAP
		{
			get
			{
				return this._FLD_MAP;
			}
			set
			{
				this._FLD_MAP = value;
			}
		}

		// Token: 0x17000402 RID: 1026
		// (get) Token: 0x060010B2 RID: 4274 RVA: 0x001AA8A0 File Offset: 0x001A8AA0
		// (set) Token: 0x060010B3 RID: 4275 RVA: 0x00005F2D File Offset: 0x0000412D
		public float FLD_X
		{
			get
			{
				return this._FLD_X;
			}
			set
			{
				this._FLD_X = value;
			}
		}

		// Token: 0x17000403 RID: 1027
		// (get) Token: 0x060010B4 RID: 4276 RVA: 0x001AA8B8 File Offset: 0x001A8AB8
		// (set) Token: 0x060010B5 RID: 4277 RVA: 0x00005F37 File Offset: 0x00004137
		public float FLD_Y
		{
			get
			{
				return this._FLD_Y;
			}
			set
			{
				this._FLD_Y = value;
			}
		}

		// Token: 0x17000404 RID: 1028
		// (get) Token: 0x060010B6 RID: 4278 RVA: 0x001AA8D0 File Offset: 0x001A8AD0
		// (set) Token: 0x060010B7 RID: 4279 RVA: 0x00005F41 File Offset: 0x00004141
		public int FLD_Type
		{
			get
			{
				return this._FLD_Type;
			}
			set
			{
				this._FLD_Type = value;
			}
		}

		// Token: 0x17000405 RID: 1029
		// (get) Token: 0x060010B8 RID: 4280 RVA: 0x001AA8E8 File Offset: 0x001A8AE8
		// (set) Token: 0x060010B9 RID: 4281 RVA: 0x00005F4B File Offset: 0x0000414B
		public int FLD_BossMap
		{
			get
			{
				return this._FLD_BossMap;
			}
			set
			{
				this._FLD_BossMap = value;
			}
		}

		// Token: 0x17000406 RID: 1030
		// (get) Token: 0x060010BA RID: 4282 RVA: 0x001AA900 File Offset: 0x001A8B00
		// (set) Token: 0x060010BB RID: 4283 RVA: 0x00005F55 File Offset: 0x00004155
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

		// Token: 0x060010BC RID: 4284 RVA: 0x001AA918 File Offset: 0x001A8B18
		public static RandomPositionClass GetRandomPosition(int map, int type = 0)
		{
			List<RandomPositionClass> list = new List<RandomPositionClass>();
			foreach (RandomPositionClass randomPositionClass in World.List_RandomPosition.Values)
			{
				bool flag = randomPositionClass.FLD_MAP == map;
				if (flag)
				{
					bool flag2 = type != 0;
					if (flag2)
					{
						bool flag3 = type == randomPositionClass.FLD_Type;
						if (flag3)
						{
							list.Add(randomPositionClass);
						}
					}
					else
					{
						list.Add(randomPositionClass);
					}
				}
			}
			bool flag4 = list.Count > 0;
			RandomPositionClass randomPositionClass2;
			if (flag4)
			{
				int num = new Random(World.GetRandomSeed()).Next(0, list.Count);
				randomPositionClass2 = list[num];
			}
			else
			{
				randomPositionClass2 = null;
			}
			return randomPositionClass2;
		}

		// Token: 0x060010BD RID: 4285 RVA: 0x001AA9F4 File Offset: 0x001A8BF4
		public static void GetBossMapPosition(int map, int soluong)
		{
			List<RandomPositionClass> list = new List<RandomPositionClass>();
			foreach (RandomPositionClass randomPositionClass in World.List_RandomPosition.Values)
			{
				bool flag = randomPositionClass.FLD_MAP == map && randomPositionClass.FLD_BossMap == 1;
				if (flag)
				{
					list.Add(randomPositionClass);
				}
			}
			for (int i = 0; i < soluong; i++)
			{
				bool flag2 = list.Count > 0;
				if (flag2)
				{
					int num = new Random(World.GetRandomSeed()).Next(0, list.Count);
					World.List_BossMapPosition.Add(i, list[num]);
					list.Remove(list[num]);
				}
			}
		}

		// Token: 0x04000A7D RID: 2685
		private int _ID;

		// Token: 0x04000A7E RID: 2686
		private int _FLD_MAP;

		// Token: 0x04000A7F RID: 2687
		private string _FLD_NAME;

		// Token: 0x04000A80 RID: 2688
		private float _FLD_X;

		// Token: 0x04000A81 RID: 2689
		private float _FLD_Y;

		// Token: 0x04000A82 RID: 2690
		private int _FLD_Type;

		// Token: 0x04000A83 RID: 2691
		private int _FLD_BossMap;
	}
}
