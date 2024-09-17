using System;
using System.Collections.Generic;

namespace RxjhServer
{
	// Token: 0x02000073 RID: 115
	public class ItemGroupClass
	{
		// Token: 0x1700014C RID: 332
		// (get) Token: 0x060006A3 RID: 1699 RVA: 0x0004D8C0 File Offset: 0x0004BAC0
		// (set) Token: 0x060006A4 RID: 1700 RVA: 0x000040E1 File Offset: 0x000022E1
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

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x060006A5 RID: 1701 RVA: 0x0004D8D8 File Offset: 0x0004BAD8
		// (set) Token: 0x060006A6 RID: 1702 RVA: 0x000040EB File Offset: 0x000022EB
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

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x060006A7 RID: 1703 RVA: 0x0004D8F0 File Offset: 0x0004BAF0
		// (set) Token: 0x060006A8 RID: 1704 RVA: 0x000040F5 File Offset: 0x000022F5
		public int FLD_MAGIC
		{
			get
			{
				return this._FLD_MAGIC;
			}
			set
			{
				this._FLD_MAGIC = value;
			}
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x060006A9 RID: 1705 RVA: 0x0004D908 File Offset: 0x0004BB08
		// (set) Token: 0x060006AA RID: 1706 RVA: 0x000040FF File Offset: 0x000022FF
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

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x060006AB RID: 1707 RVA: 0x0004D920 File Offset: 0x0004BB20
		// (set) Token: 0x060006AC RID: 1708 RVA: 0x00004109 File Offset: 0x00002309
		public string FLD_GroupName
		{
			get
			{
				return this._FLD_GroupName;
			}
			set
			{
				this._FLD_GroupName = value;
			}
		}

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x060006AD RID: 1709 RVA: 0x0004D938 File Offset: 0x0004BB38
		// (set) Token: 0x060006AE RID: 1710 RVA: 0x00004113 File Offset: 0x00002313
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

		// Token: 0x060006AF RID: 1711 RVA: 0x0004D950 File Offset: 0x0004BB50
		public static ItemGroupClass GetItemGroup(string itemgroup)
		{
			int num = 0;
			ItemGroupClass itemGroupClass2;
			try
			{
				List<ItemGroupClass> list = new List<ItemGroupClass>();
				num = 1;
				int num2 = new Random(World.GetRandomSeed()).Next(0, 10001);
				num = 2;
				foreach (ItemGroupClass itemGroupClass in World.List_ItemGroup.Values)
				{
					num = 3;
					bool flag = itemGroupClass.FLD_GroupName == itemgroup && itemGroupClass.FLD_PP >= num2;
					if (flag)
					{
						num = 4;
						list.Add(itemGroupClass);
					}
				}
				bool flag2 = list.Count > 0;
				if (flag2)
				{
					num = 5;
					int num3 = new Random(World.GetRandomSeed()).Next(0, list.Count);
					num = 6;
					bool flag3 = World.Show_Packet_Number == 1;
					if (flag3)
					{
						Form1.WriteLine(1, string.Concat(new object[]
						{
							"ID : ",
							list[num3].ID,
							"-PID : ",
							list[num3].FLD_PID,
							"-MAGIC : ",
							list[num3].FLD_MAGIC
						}));
					}
					num = 7;
					itemGroupClass2 = list[num3];
				}
				else
				{
					itemGroupClass2 = null;
				}
			}
			catch
			{
				Form1.WriteLine(1, "GetItemGroup Error : [" + num.ToString() + "]");
				itemGroupClass2 = null;
			}
			return itemGroupClass2;
		}

		// Token: 0x040004CF RID: 1231
		private int _ID;

		// Token: 0x040004D0 RID: 1232
		private int _FLD_PID;

		// Token: 0x040004D1 RID: 1233
		private string _FLD_NAME;

		// Token: 0x040004D2 RID: 1234
		private int _FLD_MAGIC;

		// Token: 0x040004D3 RID: 1235
		private int _FLD_PP;

		// Token: 0x040004D4 RID: 1236
		private string _FLD_GroupName;
	}
}
