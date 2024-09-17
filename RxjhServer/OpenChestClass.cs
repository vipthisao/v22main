using System;
using System.Collections.Generic;

namespace RxjhServer
{
	// Token: 0x02000094 RID: 148
	public class OpenChestClass
	{
		// Token: 0x17000216 RID: 534
		// (get) Token: 0x06000944 RID: 2372 RVA: 0x00067F44 File Offset: 0x00066144
		// (set) Token: 0x06000945 RID: 2373 RVA: 0x00004AB6 File Offset: 0x00002CB6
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

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x06000946 RID: 2374 RVA: 0x00067F5C File Offset: 0x0006615C
		// (set) Token: 0x06000947 RID: 2375 RVA: 0x00004AC0 File Offset: 0x00002CC0
		public int CHEST_ID
		{
			get
			{
				return this._CHEST_ID;
			}
			set
			{
				this._CHEST_ID = value;
			}
		}

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x06000948 RID: 2376 RVA: 0x00067F74 File Offset: 0x00066174
		// (set) Token: 0x06000949 RID: 2377 RVA: 0x00004ACA File Offset: 0x00002CCA
		public string CHEST_NAME
		{
			get
			{
				return this._CHEST_NAME;
			}
			set
			{
				this._CHEST_NAME = value;
			}
		}

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x0600094A RID: 2378 RVA: 0x00067F8C File Offset: 0x0006618C
		// (set) Token: 0x0600094B RID: 2379 RVA: 0x00004AD4 File Offset: 0x00002CD4
		public string ITEM_NAME
		{
			get
			{
				return this._ITEM_NAME;
			}
			set
			{
				this._ITEM_NAME = value;
			}
		}

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x0600094C RID: 2380 RVA: 0x00067FA4 File Offset: 0x000661A4
		// (set) Token: 0x0600094D RID: 2381 RVA: 0x00004ADE File Offset: 0x00002CDE
		public string FLD_ITEM
		{
			get
			{
				return this._FLD_ITEM;
			}
			set
			{
				this._FLD_ITEM = value;
			}
		}

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x0600094E RID: 2382 RVA: 0x00067FBC File Offset: 0x000661BC
		// (set) Token: 0x0600094F RID: 2383 RVA: 0x00004AE8 File Offset: 0x00002CE8
		public string FLD_LEVEL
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

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x06000950 RID: 2384 RVA: 0x00067FD4 File Offset: 0x000661D4
		// (set) Token: 0x06000951 RID: 2385 RVA: 0x00004AF2 File Offset: 0x00002CF2
		public string FLD_JOB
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

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x06000952 RID: 2386 RVA: 0x00067FEC File Offset: 0x000661EC
		// (set) Token: 0x06000953 RID: 2387 RVA: 0x00004AFC File Offset: 0x00002CFC
		public int FLD_JOB_LEVEL
		{
			get
			{
				return this._FLD_JOB_LEVEL;
			}
			set
			{
				this._FLD_JOB_LEVEL = value;
			}
		}

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x06000954 RID: 2388 RVA: 0x00068004 File Offset: 0x00066204
		// (set) Token: 0x06000955 RID: 2389 RVA: 0x00004B06 File Offset: 0x00002D06
		public int FLD_GENDER
		{
			get
			{
				return this._FLD_GENDER;
			}
			set
			{
				this._FLD_GENDER = value;
			}
		}

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x06000956 RID: 2390 RVA: 0x0006801C File Offset: 0x0006621C
		// (set) Token: 0x06000957 RID: 2391 RVA: 0x00004B10 File Offset: 0x00002D10
		public int FLD_FORCE
		{
			get
			{
				return this._FLD_FORCE;
			}
			set
			{
				this._FLD_FORCE = value;
			}
		}

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x06000958 RID: 2392 RVA: 0x00068034 File Offset: 0x00066234
		// (set) Token: 0x06000959 RID: 2393 RVA: 0x00004B1A File Offset: 0x00002D1A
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

		// Token: 0x0600095A RID: 2394 RVA: 0x0006804C File Offset: 0x0006624C
		public static void Get_ItemChest(int ChestId, Players player)
		{
			int num = 0;
			try
			{
				bool flag = player.List_Item_Chest.Count > 0;
				if (flag)
				{
					player.List_Item_Chest.Clear();
				}
				num = 1;
				using (Dictionary<int, OpenChestClass>.ValueCollection.Enumerator enumerator = World.List_Chest.Values.GetEnumerator())
				{
					for (;;)
					{
						while (enumerator.MoveNext())
						{
							OpenChestClass openChestClass = enumerator.Current;
							num = 2;
							for (;;)
							{
								num = 3;
								bool flag2 = openChestClass.CHEST_ID != ChestId;
								if (flag2)
								{
									goto Block_5;
								}
								int num2 = 1;
								bool flag3 = openChestClass.FLD_JOB != "";
								if (flag3)
								{
									num2 = 0;
									string[] array = openChestClass.FLD_JOB.Split(new char[] { ',' });
									for (int i = 0; i < array.Length; i++)
									{
										bool flag4 = int.Parse(array[i]) == player.Player_Job;
										if (flag4)
										{
											num2 = 1;
										}
									}
									bool flag5 = num2 == 0;
									if (flag5)
									{
										goto Block_9;
									}
								}
								bool flag6 = openChestClass.FLD_JOB_LEVEL != 0;
								if (flag6)
								{
									num2 = 0;
									bool flag7 = player.Player_Job_leve >= openChestClass.FLD_JOB_LEVEL;
									if (flag7)
									{
										num2 = 1;
									}
									bool flag8 = num2 == 0;
									if (flag8)
									{
										goto Block_12;
									}
								}
								bool flag9 = openChestClass.FLD_LEVEL != "";
								if (flag9)
								{
									num2 = 0;
									string[] array2 = openChestClass.FLD_LEVEL.Split(new char[] { ',' });
									bool flag10 = player.Player_Level >= int.Parse(array2[0]) && player.Player_Level <= int.Parse(array2[1]);
									if (flag10)
									{
										num2 = 1;
									}
									bool flag11 = num2 == 0;
									if (flag11)
									{
										goto Block_16;
									}
								}
								bool flag12 = openChestClass.FLD_GENDER != 0;
								if (flag12)
								{
									num2 = 0;
									bool flag13 = player.Player_Sex == openChestClass.FLD_GENDER;
									if (flag13)
									{
										num2 = 1;
									}
									bool flag14 = num2 == 0;
									if (flag14)
									{
										goto Block_19;
									}
								}
								bool flag15 = openChestClass.FLD_FORCE != 0;
								if (flag15)
								{
									num2 = 0;
									bool flag16 = player.Player_Zx == openChestClass.FLD_FORCE;
									if (flag16)
									{
										num2 = 1;
									}
									bool flag17 = num2 == 0;
									if (flag17)
									{
										goto Block_22;
									}
								}
								bool flag18 = openChestClass.FLD_PP != 0;
								if (flag18)
								{
									num2 = 0;
									int num3 = RNG.Next(0, 10000);
									bool flag19 = num3 <= openChestClass.FLD_PP;
									if (flag19)
									{
										num2 = 1;
									}
									bool flag20 = num2 == 0;
									if (flag20)
									{
										goto Block_25;
									}
								}
								bool flag21 = num2 == 1;
								if (flag21)
								{
									break;
								}
								num += 100;
							}
							player.List_Item_Chest.Add(openChestClass.ID + player.CharacterFullServerID, openChestClass);
							num = 4;
							Block_5:
							Block_9:
							Block_12:
							Block_16:
							Block_19:
							Block_22:
							Block_25:;
						}
						break;
					}
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, string.Concat(new object[] { "Get_OpenChest Error : ", num, "|", ex }));
			}
		}

		// Token: 0x04000648 RID: 1608
		private int _ID;

		// Token: 0x04000649 RID: 1609
		private int _CHEST_ID;

		// Token: 0x0400064A RID: 1610
		private string _CHEST_NAME;

		// Token: 0x0400064B RID: 1611
		private string _ITEM_NAME;

		// Token: 0x0400064C RID: 1612
		private string _FLD_ITEM;

		// Token: 0x0400064D RID: 1613
		private string _FLD_LEVEL;

		// Token: 0x0400064E RID: 1614
		private string _FLD_JOB;

		// Token: 0x0400064F RID: 1615
		private int _FLD_JOB_LEVEL;

		// Token: 0x04000650 RID: 1616
		private int _FLD_GENDER;

		// Token: 0x04000651 RID: 1617
		private int _FLD_FORCE;

		// Token: 0x04000652 RID: 1618
		private int _FLD_PP;
	}
}
