using System;
using System.Collections.Generic;

namespace RxjhServer
{
	// Token: 0x020000B9 RID: 185
	public class ShopClass
	{
		// Token: 0x17000430 RID: 1072
		// (get) Token: 0x0600117B RID: 4475 RVA: 0x001AE12C File Offset: 0x001AC32C
		// (set) Token: 0x0600117C RID: 4476 RVA: 0x00006221 File Offset: 0x00004421
		public int FLD_NID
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

		// Token: 0x17000431 RID: 1073
		// (get) Token: 0x0600117D RID: 4477 RVA: 0x001AE144 File Offset: 0x001AC344
		// (set) Token: 0x0600117E RID: 4478 RVA: 0x0000622B File Offset: 0x0000442B
		public int FLD_INDEX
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

		// Token: 0x17000432 RID: 1074
		// (get) Token: 0x0600117F RID: 4479 RVA: 0x001AE15C File Offset: 0x001AC35C
		// (set) Token: 0x06001180 RID: 4480 RVA: 0x00006235 File Offset: 0x00004435
		public int FLD_PID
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

		// Token: 0x17000433 RID: 1075
		// (get) Token: 0x06001181 RID: 4481 RVA: 0x001AE174 File Offset: 0x001AC374
		// (set) Token: 0x06001182 RID: 4482 RVA: 0x0000623F File Offset: 0x0000443F
		public long FLD_MONEY
		{
			get
			{
				return this.long_0;
			}
			set
			{
				this.long_0 = value;
			}
		}

		// Token: 0x17000434 RID: 1076
		// (get) Token: 0x06001183 RID: 4483 RVA: 0x001AE18C File Offset: 0x001AC38C
		// (set) Token: 0x06001184 RID: 4484 RVA: 0x00006249 File Offset: 0x00004449
		public int FLD_MAGIC0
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

		// Token: 0x17000435 RID: 1077
		// (get) Token: 0x06001185 RID: 4485 RVA: 0x001AE1A4 File Offset: 0x001AC3A4
		// (set) Token: 0x06001186 RID: 4486 RVA: 0x00006253 File Offset: 0x00004453
		public int FLD_MAGIC1
		{
			get
			{
				return this.int_4;
			}
			set
			{
				this.int_4 = value;
			}
		}

		// Token: 0x17000436 RID: 1078
		// (get) Token: 0x06001187 RID: 4487 RVA: 0x001AE1BC File Offset: 0x001AC3BC
		// (set) Token: 0x06001188 RID: 4488 RVA: 0x0000625D File Offset: 0x0000445D
		public int FLD_MAGIC2
		{
			get
			{
				return this.int_5;
			}
			set
			{
				this.int_5 = value;
			}
		}

		// Token: 0x17000437 RID: 1079
		// (get) Token: 0x06001189 RID: 4489 RVA: 0x001AE1D4 File Offset: 0x001AC3D4
		// (set) Token: 0x0600118A RID: 4490 RVA: 0x00006267 File Offset: 0x00004467
		public int FLD_MAGIC3
		{
			get
			{
				return this.int_6;
			}
			set
			{
				this.int_6 = value;
			}
		}

		// Token: 0x17000438 RID: 1080
		// (get) Token: 0x0600118B RID: 4491 RVA: 0x001AE1EC File Offset: 0x001AC3EC
		// (set) Token: 0x0600118C RID: 4492 RVA: 0x00006271 File Offset: 0x00004471
		public int FLD_MAGIC4
		{
			get
			{
				return this.int_7;
			}
			set
			{
				this.int_7 = value;
			}
		}

		// Token: 0x17000439 RID: 1081
		// (get) Token: 0x0600118D RID: 4493 RVA: 0x001AE204 File Offset: 0x001AC404
		// (set) Token: 0x0600118E RID: 4494 RVA: 0x0000627B File Offset: 0x0000447B
		public int CanVoHuan
		{
			get
			{
				return this.int_8;
			}
			set
			{
				this.int_8 = value;
			}
		}

		// Token: 0x1700043A RID: 1082
		// (get) Token: 0x0600118F RID: 4495 RVA: 0x001AE21C File Offset: 0x001AC41C
		public int FLD_MAGICZh
		{
			get
			{
				int num = 0;
				bool flag = this.int_4 != 0;
				if (flag)
				{
					num++;
				}
				bool flag2 = this.int_5 != 0;
				if (flag2)
				{
					num++;
				}
				bool flag3 = this.int_6 != 0;
				if (flag3)
				{
					num++;
				}
				bool flag4 = this.int_7 != 0;
				if (flag4)
				{
					num++;
				}
				return num;
			}
		}

		// Token: 0x06001190 RID: 4496 RVA: 0x001AE284 File Offset: 0x001AC484
		public static List<ShopClass> GetShopListAll(int int_9)
		{
			int num = -1;
			ThreadSafeDictionary<int, ShopClass> threadSafeDictionary = new ThreadSafeDictionary<int, ShopClass>();
			List<ShopClass> list = new List<ShopClass>();
			foreach (ShopClass shopClass in World.Shop)
			{
				try
				{
					bool flag = shopClass.FLD_NID == int_9;
					if (flag)
					{
						bool flag2 = shopClass.FLD_INDEX > num;
						if (flag2)
						{
							num = shopClass.FLD_INDEX;
						}
						threadSafeDictionary.Add(shopClass.FLD_INDEX, shopClass);
					}
				}
				catch (Exception ex)
				{
					Form1.WriteLine(1, string.Concat(new object[] { "Item ID : ", shopClass.FLD_PID, " | Item Index : ", shopClass.FLD_INDEX, " - |Error : ", ex }));
				}
			}
			for (int i = 0; i <= num; i++)
			{
				bool flag3 = threadSafeDictionary.ContainsKey(i);
				if (flag3)
				{
					list.Add(threadSafeDictionary[i]);
				}
				else
				{
					list.Add(new ShopClass());
				}
			}
			return list;
		}

		// Token: 0x06001191 RID: 4497 RVA: 0x001AE3DC File Offset: 0x001AC5DC
		public static List<ShopClass> GetShopList(int int_9, int int_10)
		{
			List<ShopClass> list = new List<ShopClass>();
			List<ShopClass> list2 = new List<ShopClass>();
			bool flag = int_10 == 0;
			List<ShopClass> list3;
			if (flag)
			{
				int num = 0;
				foreach (ShopClass shopClass in World.Shop)
				{
					num++;
					bool flag2 = shopClass.FLD_NID == int_9;
					if (flag2)
					{
						list.Add(shopClass);
					}
					bool flag3 = list.Count == 60;
					if (flag3)
					{
						return list;
					}
				}
				list3 = list;
			}
			else
			{
				foreach (ShopClass shopClass2 in World.Shop)
				{
					bool flag4 = shopClass2.FLD_NID == int_9;
					if (flag4)
					{
						list.Add(shopClass2);
					}
				}
				for (int i = int_10 * 60; i < list.Count; i++)
				{
					list2.Add(list[i]);
					bool flag5 = list2.Count == 60;
					if (flag5)
					{
						break;
					}
				}
				list3 = list2;
			}
			return list3;
		}

		// Token: 0x06001192 RID: 4498 RVA: 0x001AE530 File Offset: 0x001AC730
		public static List<ShopClass> GetShopList_New(int int_9, int int_10)
		{
			int num = -1;
			ThreadSafeDictionary<int, ShopClass> threadSafeDictionary = new ThreadSafeDictionary<int, ShopClass>();
			List<ShopClass> list = new List<ShopClass>();
			List<ShopClass> list2 = new List<ShopClass>();
			foreach (ShopClass shopClass in World.Shop)
			{
				try
				{
					bool flag = shopClass.FLD_NID == int_9;
					if (flag)
					{
						bool flag2 = shopClass.FLD_INDEX > num;
						if (flag2)
						{
							num = shopClass.FLD_INDEX;
						}
						threadSafeDictionary.Add(shopClass.FLD_INDEX, shopClass);
					}
				}
				catch (Exception ex)
				{
					Form1.WriteLine(1, string.Concat(new object[] { "Item ID : ", shopClass.FLD_PID, " | Item Index : ", shopClass.FLD_INDEX, " - |Error : ", ex }));
				}
			}
			bool flag3 = int_10 == 0;
			List<ShopClass> list3;
			if (flag3)
			{
				for (int i = 0; i <= num; i++)
				{
					bool flag4 = threadSafeDictionary.ContainsKey(i);
					if (flag4)
					{
						list.Add(threadSafeDictionary[i]);
					}
					else
					{
						list.Add(new ShopClass());
					}
				}
				list3 = list;
			}
			else
			{
				for (int j = int_10 * 60; j < threadSafeDictionary.Count; j++)
				{
					bool flag5 = threadSafeDictionary.ContainsKey(j);
					if (flag5)
					{
						list2.Add(threadSafeDictionary[j]);
					}
					else
					{
						list2.Add(new ShopClass());
					}
					bool flag6 = list2.Count == 60;
					if (flag6)
					{
						break;
					}
				}
				list3 = list2;
			}
			return list3;
		}

		// Token: 0x06001193 RID: 4499 RVA: 0x001AE708 File Offset: 0x001AC908
		public static ShopClass Getwp(int int_9)
		{
			foreach (ShopClass shopClass in World.Shop)
			{
				bool flag = shopClass.FLD_PID == int_9;
				if (flag)
				{
					return shopClass;
				}
			}
			return null;
		}

		// Token: 0x06001194 RID: 4500 RVA: 0x001AE770 File Offset: 0x001AC970
		public static int GetShop(int int_9)
		{
			int num = 0;
			foreach (ShopClass shopClass in World.Shop)
			{
				bool flag = shopClass.FLD_NID == int_9;
				if (flag)
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x04000B0F RID: 2831
		private int int_0;

		// Token: 0x04000B10 RID: 2832
		private int int_1;

		// Token: 0x04000B11 RID: 2833
		private int int_2;

		// Token: 0x04000B12 RID: 2834
		private long long_0;

		// Token: 0x04000B13 RID: 2835
		private int int_3;

		// Token: 0x04000B14 RID: 2836
		private int int_4;

		// Token: 0x04000B15 RID: 2837
		private int int_5;

		// Token: 0x04000B16 RID: 2838
		private int int_6;

		// Token: 0x04000B17 RID: 2839
		private int int_7;

		// Token: 0x04000B18 RID: 2840
		private int int_8;
	}
}
