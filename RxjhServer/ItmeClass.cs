using System;

namespace RxjhServer
{
	// Token: 0x0200007B RID: 123
	public class ItmeClass : IDisposable
	{
		// Token: 0x17000187 RID: 391
		// (get) Token: 0x06000740 RID: 1856 RVA: 0x000504B4 File Offset: 0x0004E6B4
		// (set) Token: 0x06000741 RID: 1857 RVA: 0x000043E9 File Offset: 0x000025E9
		public int FLD_QUESTITEM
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

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x06000742 RID: 1858 RVA: 0x000504CC File Offset: 0x0004E6CC
		// (set) Token: 0x06000743 RID: 1859 RVA: 0x000043F3 File Offset: 0x000025F3
		public int FLD_PID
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

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x06000744 RID: 1860 RVA: 0x000504E4 File Offset: 0x0004E6E4
		// (set) Token: 0x06000745 RID: 1861 RVA: 0x000043FD File Offset: 0x000025FD
		public int FLD_RESIDE1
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

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x06000746 RID: 1862 RVA: 0x000504FC File Offset: 0x0004E6FC
		// (set) Token: 0x06000747 RID: 1863 RVA: 0x00004407 File Offset: 0x00002607
		public int FLD_RESIDE2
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

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x06000748 RID: 1864 RVA: 0x00050514 File Offset: 0x0004E714
		// (set) Token: 0x06000749 RID: 1865 RVA: 0x00004411 File Offset: 0x00002611
		public int FLD_SEX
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

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x0600074A RID: 1866 RVA: 0x0005052C File Offset: 0x0004E72C
		// (set) Token: 0x0600074B RID: 1867 RVA: 0x0000441B File Offset: 0x0000261B
		public int FLD_DF
		{
			get
			{
				return this._FLD_DF;
			}
			set
			{
				this._FLD_DF = value;
			}
		}

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x0600074C RID: 1868 RVA: 0x00050544 File Offset: 0x0004E744
		// (set) Token: 0x0600074D RID: 1869 RVA: 0x00004425 File Offset: 0x00002625
		public int FLD_AP
		{
			get
			{
				return this._FLD_AP;
			}
			set
			{
				this._FLD_AP = value;
			}
		}

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x0600074E RID: 1870 RVA: 0x0005055C File Offset: 0x0004E75C
		// (set) Token: 0x0600074F RID: 1871 RVA: 0x0000442F File Offset: 0x0000262F
		public int FLD_CHAN
		{
			get
			{
				return this._FLD_CHAN;
			}
			set
			{
				this._FLD_CHAN = value;
			}
		}

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x06000750 RID: 1872 RVA: 0x00050574 File Offset: 0x0004E774
		// (set) Token: 0x06000751 RID: 1873 RVA: 0x00004439 File Offset: 0x00002639
		public int FLD_BS
		{
			get
			{
				return this._FLD_BS;
			}
			set
			{
				this._FLD_BS = value;
			}
		}

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x06000752 RID: 1874 RVA: 0x0005058C File Offset: 0x0004E78C
		// (set) Token: 0x06000753 RID: 1875 RVA: 0x00004443 File Offset: 0x00002643
		public int FLD_PetNameType
		{
			get
			{
				return this._FLD_PetNameType;
			}
			set
			{
				this._FLD_PetNameType = value;
			}
		}

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x06000754 RID: 1876 RVA: 0x000505A4 File Offset: 0x0004E7A4
		// (set) Token: 0x06000755 RID: 1877 RVA: 0x0000444D File Offset: 0x0000264D
		public int FLD_LEVEL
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

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x06000756 RID: 1878 RVA: 0x000505BC File Offset: 0x0004E7BC
		// (set) Token: 0x06000757 RID: 1879 RVA: 0x00004457 File Offset: 0x00002657
		public int FLD_JOB_LEVEL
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

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x06000758 RID: 1880 RVA: 0x000505D4 File Offset: 0x0004E7D4
		// (set) Token: 0x06000759 RID: 1881 RVA: 0x00004461 File Offset: 0x00002661
		public int FLD_ZX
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

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x0600075A RID: 1882 RVA: 0x000505EC File Offset: 0x0004E7EC
		// (set) Token: 0x0600075B RID: 1883 RVA: 0x0000446B File Offset: 0x0000266B
		public int FLD_AT
		{
			get
			{
				return this.int_9;
			}
			set
			{
				this.int_9 = value;
			}
		}

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x0600075C RID: 1884 RVA: 0x00050604 File Offset: 0x0004E804
		// (set) Token: 0x0600075D RID: 1885 RVA: 0x00004475 File Offset: 0x00002675
		public int FLD_AT_Max
		{
			get
			{
				return this.int_10;
			}
			set
			{
				this.int_10 = value;
			}
		}

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x0600075E RID: 1886 RVA: 0x0005061C File Offset: 0x0004E81C
		// (set) Token: 0x0600075F RID: 1887 RVA: 0x0000447F File Offset: 0x0000267F
		public int FLD_RECYCLE_MONEY
		{
			get
			{
				return this.int_11;
			}
			set
			{
				this.int_11 = value;
			}
		}

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x06000760 RID: 1888 RVA: 0x00050634 File Offset: 0x0004E834
		// (set) Token: 0x06000761 RID: 1889 RVA: 0x00004489 File Offset: 0x00002689
		public int FLD_SALE_MONEY
		{
			get
			{
				return this.int_12;
			}
			set
			{
				this.int_12 = value;
			}
		}

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x06000762 RID: 1890 RVA: 0x0005064C File Offset: 0x0004E84C
		// (set) Token: 0x06000763 RID: 1891 RVA: 0x00004493 File Offset: 0x00002693
		public int FLD_SIDE
		{
			get
			{
				return this.int_13;
			}
			set
			{
				this.int_13 = value;
			}
		}

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x06000764 RID: 1892 RVA: 0x00050664 File Offset: 0x0004E864
		// (set) Token: 0x06000765 RID: 1893 RVA: 0x0000449D File Offset: 0x0000269D
		public int FLD_TYPE
		{
			get
			{
				return this.int_14;
			}
			set
			{
				this.int_14 = value;
			}
		}

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x06000766 RID: 1894 RVA: 0x0005067C File Offset: 0x0004E87C
		// (set) Token: 0x06000767 RID: 1895 RVA: 0x000044A7 File Offset: 0x000026A7
		public int FLD_WEIGHT
		{
			get
			{
				return this.int_15;
			}
			set
			{
				this.int_15 = value;
			}
		}

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x06000768 RID: 1896 RVA: 0x00050694 File Offset: 0x0004E894
		// (set) Token: 0x06000769 RID: 1897 RVA: 0x000044B1 File Offset: 0x000026B1
		public string ItmeNAME
		{
			get
			{
				return this.string_0;
			}
			set
			{
				this.string_0 = value;
			}
		}

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x0600076A RID: 1898 RVA: 0x000506AC File Offset: 0x0004E8AC
		// (set) Token: 0x0600076B RID: 1899 RVA: 0x000044BB File Offset: 0x000026BB
		public int FLD_MAGIC0
		{
			get
			{
				return this.int_16;
			}
			set
			{
				this.int_16 = value;
			}
		}

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x0600076C RID: 1900 RVA: 0x000506C4 File Offset: 0x0004E8C4
		// (set) Token: 0x0600076D RID: 1901 RVA: 0x000044C5 File Offset: 0x000026C5
		public int FLD_MAGIC1
		{
			get
			{
				return this.int_17;
			}
			set
			{
				this.int_17 = value;
			}
		}

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x0600076E RID: 1902 RVA: 0x000506DC File Offset: 0x0004E8DC
		// (set) Token: 0x0600076F RID: 1903 RVA: 0x000044CF File Offset: 0x000026CF
		public int FLD_MAGIC2
		{
			get
			{
				return this.int_18;
			}
			set
			{
				this.int_18 = value;
			}
		}

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x06000770 RID: 1904 RVA: 0x000506F4 File Offset: 0x0004E8F4
		// (set) Token: 0x06000771 RID: 1905 RVA: 0x000044D9 File Offset: 0x000026D9
		public int FLD_MAGIC3
		{
			get
			{
				return this.int_19;
			}
			set
			{
				this.int_19 = value;
			}
		}

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x06000772 RID: 1906 RVA: 0x0005070C File Offset: 0x0004E90C
		// (set) Token: 0x06000773 RID: 1907 RVA: 0x000044E3 File Offset: 0x000026E3
		public int FLD_MAGIC4
		{
			get
			{
				return this.int_20;
			}
			set
			{
				this.int_20 = value;
			}
		}

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x06000774 RID: 1908 RVA: 0x00050724 File Offset: 0x0004E924
		// (set) Token: 0x06000775 RID: 1909 RVA: 0x000044ED File Offset: 0x000026ED
		public int FLD_NEED_MONEY
		{
			get
			{
				return this.int_21;
			}
			set
			{
				this.int_21 = value;
			}
		}

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x06000776 RID: 1910 RVA: 0x0005073C File Offset: 0x0004E93C
		// (set) Token: 0x06000777 RID: 1911 RVA: 0x000044F7 File Offset: 0x000026F7
		public int FLD_NEED_FIGHTEXP
		{
			get
			{
				return this.int_22;
			}
			set
			{
				this.int_22 = value;
			}
		}

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x06000778 RID: 1912 RVA: 0x00050754 File Offset: 0x0004E954
		// (set) Token: 0x06000779 RID: 1913 RVA: 0x00004501 File Offset: 0x00002701
		public int FLD_INTEGRATION
		{
			get
			{
				return this.int_23;
			}
			set
			{
				this.int_23 = value;
			}
		}

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x0600077A RID: 1914 RVA: 0x0005076C File Offset: 0x0004E96C
		// (set) Token: 0x0600077B RID: 1915 RVA: 0x0000450B File Offset: 0x0000270B
		public int FLD_SERIES
		{
			get
			{
				return this.int_24;
			}
			set
			{
				this.int_24 = value;
			}
		}

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x0600077C RID: 1916 RVA: 0x00050784 File Offset: 0x0004E984
		// (set) Token: 0x0600077D RID: 1917 RVA: 0x00004515 File Offset: 0x00002715
		public int FLD_UP_LEVEL
		{
			get
			{
				return this.int_25;
			}
			set
			{
				this.int_25 = value;
			}
		}

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x0600077E RID: 1918 RVA: 0x0005079C File Offset: 0x0004E99C
		// (set) Token: 0x0600077F RID: 1919 RVA: 0x0000451F File Offset: 0x0000271F
		public int FLD_LOCK
		{
			get
			{
				return this.int_26;
			}
			set
			{
				this.int_26 = value;
			}
		}

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x06000780 RID: 1920 RVA: 0x000507B4 File Offset: 0x0004E9B4
		// (set) Token: 0x06000781 RID: 1921 RVA: 0x00004529 File Offset: 0x00002729
		public int FLD_XW
		{
			get
			{
				return this.int_27;
			}
			set
			{
				this.int_27 = value;
			}
		}

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x06000782 RID: 1922 RVA: 0x000507CC File Offset: 0x0004E9CC
		// (set) Token: 0x06000783 RID: 1923 RVA: 0x00004533 File Offset: 0x00002733
		public int FLD_XWJD
		{
			get
			{
				return this.int_28;
			}
			set
			{
				this.int_28 = value;
			}
		}

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x06000784 RID: 1924 RVA: 0x000507E4 File Offset: 0x0004E9E4
		// (set) Token: 0x06000785 RID: 1925 RVA: 0x0000453D File Offset: 0x0000273D
		public int FLD_NJ
		{
			get
			{
				return this.int_29;
			}
			set
			{
				this.int_29 = value;
			}
		}

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x06000786 RID: 1926 RVA: 0x000507FC File Offset: 0x0004E9FC
		// (set) Token: 0x06000787 RID: 1927 RVA: 0x00004547 File Offset: 0x00002747
		public string FLD_ITEMGROUP
		{
			get
			{
				return this._FLD_ITEMGROUP;
			}
			set
			{
				this._FLD_ITEMGROUP = value;
			}
		}

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x06000788 RID: 1928 RVA: 0x00050814 File Offset: 0x0004EA14
		public int FLD_Orb_Level
		{
			get
			{
				return ItmeClass.Get_OrbLevel((long)this.FLD_PID);
			}
		}

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x06000789 RID: 1929 RVA: 0x00050834 File Offset: 0x0004EA34
		// (set) Token: 0x0600078A RID: 1930 RVA: 0x00004551 File Offset: 0x00002751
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

		// Token: 0x0600078B RID: 1931 RVA: 0x0005084C File Offset: 0x0004EA4C
		public static int Get_OrbLevel(long ItemID)
		{
			bool flag = ItemID == 1000001390L || ItemID == 1000001391L || ItemID == 1000001392L || ItemID == 1000001393L || ItemID == 1000001394L;
			int num;
			if (flag)
			{
				num = 1;
			}
			else
			{
				bool flag2 = ItemID == 1000001395L || ItemID == 1000001396L || ItemID == 1000001397L || ItemID == 1000001398L || ItemID == 1000001399L;
				if (flag2)
				{
					num = 2;
				}
				else
				{
					bool flag3 = ItemID == 1000001400L || ItemID == 1000001401L || ItemID == 1000001402L || ItemID == 1000001403L || ItemID == 1000001404L;
					if (flag3)
					{
						num = 3;
					}
					else
					{
						bool flag4 = ItemID == 1000001405L || ItemID == 1000001406L || ItemID == 1000001407L || ItemID == 1000001408L || ItemID == 1000001409L;
						if (flag4)
						{
							num = 4;
						}
						else
						{
							num = 0;
						}
					}
				}
			}
			return num;
		}

		// Token: 0x0600078C RID: 1932 RVA: 0x00050954 File Offset: 0x0004EB54
		public static bool ItemTayLuyenThanChau(long ItemID)
		{
			return (World.ItemTayLuyenThanChau1 != 0 && ItemID == (long)World.ItemTayLuyenThanChau1) || (World.ItemTayLuyenThanChau2 != 0 && ItemID == (long)World.ItemTayLuyenThanChau2) || (World.ItemTayLuyenThanChau3 != 0 && ItemID == (long)World.ItemTayLuyenThanChau3) || (World.ItemTayLuyenThanChau4 != 0 && ItemID == (long)World.ItemTayLuyenThanChau4);
		}

		// Token: 0x0600078D RID: 1933 RVA: 0x000509AC File Offset: 0x0004EBAC
		public static ItmeClass GetItme(string string_1)
		{
			foreach (ItmeClass itmeClass in World.Itme.Values)
			{
				bool flag = itmeClass.ItmeNAME == string_1;
				if (flag)
				{
					return itmeClass;
				}
			}
			return null;
		}

		// Token: 0x0600078E RID: 1934 RVA: 0x00050A1C File Offset: 0x0004EC1C
		public static string DatDuocVatPhamTen_XungHao(int int_30)
		{
			ItmeClass itmeClass;
			bool flag = World.Itme.TryGetValue(int_30, out itmeClass);
			string text;
			if (flag)
			{
				text = itmeClass.ItmeNAME;
			}
			else
			{
				text = string.Empty;
			}
			return text;
		}

		// Token: 0x0600078F RID: 1935 RVA: 0x00050A54 File Offset: 0x0004EC54
		public static string DatDuocVatPhamTen_XungHaoUniCode(int int_30)
		{
			ItmeClass itmeClass;
			bool flag = World.Itme.TryGetValue(int_30, out itmeClass);
			string text;
			if (flag)
			{
				text = World.CP1258ToUni(itmeClass.ItmeNAME);
			}
			else
			{
				text = string.Empty;
			}
			return text;
		}

		// Token: 0x06000790 RID: 1936 RVA: 0x00050A90 File Offset: 0x0004EC90
		public static ItmeClass GetItmeID(int int_30)
		{
			ItmeClass itmeClass;
			bool flag = World.Itme.TryGetValue(int_30, out itmeClass);
			ItmeClass itmeClass2;
			if (flag)
			{
				itmeClass2 = itmeClass;
			}
			else
			{
				itmeClass2 = null;
			}
			return itmeClass2;
		}

		// Token: 0x06000791 RID: 1937 RVA: 0x00050A90 File Offset: 0x0004EC90
		public static ItmeClass GetItemOnGroupByID(int int_30)
		{
			ItmeClass itmeClass;
			bool flag = World.Itme.TryGetValue(int_30, out itmeClass);
			ItmeClass itmeClass2;
			if (flag)
			{
				itmeClass2 = itmeClass;
			}
			else
			{
				itmeClass2 = null;
			}
			return itmeClass2;
		}

		// Token: 0x06000792 RID: 1938 RVA: 0x00050AC0 File Offset: 0x0004ECC0
		public static int GetItemID_ByGroup(string group, int job, int zx, int sex)
		{
			foreach (ItmeClass itmeClass in World.GroupItem)
			{
				bool flag = itmeClass.FLD_ITEMGROUP == group && itmeClass.FLD_RESIDE1 == job && (itmeClass.FLD_ZX == zx || itmeClass.FLD_ZX == 0) && (itmeClass.FLD_SEX == sex || itmeClass.FLD_SEX == 0);
				if (flag)
				{
					return itmeClass.FLD_PID;
				}
			}
			return 0;
		}

		// Token: 0x06000793 RID: 1939 RVA: 0x0000455B File Offset: 0x0000275B
		public void Dispose()
		{
			throw new NotImplementedException();
		}

		// Token: 0x0400054A RID: 1354
		private int int_0;

		// Token: 0x0400054B RID: 1355
		private int int_1;

		// Token: 0x0400054C RID: 1356
		private int int_2;

		// Token: 0x0400054D RID: 1357
		private int int_3;

		// Token: 0x0400054E RID: 1358
		private int int_4;

		// Token: 0x0400054F RID: 1359
		private int _FLD_DF;

		// Token: 0x04000550 RID: 1360
		private int _FLD_AP;

		// Token: 0x04000551 RID: 1361
		private int _FLD_CHAN;

		// Token: 0x04000552 RID: 1362
		private int int_6;

		// Token: 0x04000553 RID: 1363
		private int int_7;

		// Token: 0x04000554 RID: 1364
		private int int_8;

		// Token: 0x04000555 RID: 1365
		private int int_9;

		// Token: 0x04000556 RID: 1366
		private int int_10;

		// Token: 0x04000557 RID: 1367
		private int int_11;

		// Token: 0x04000558 RID: 1368
		private int int_12;

		// Token: 0x04000559 RID: 1369
		private int int_13;

		// Token: 0x0400055A RID: 1370
		private int int_14;

		// Token: 0x0400055B RID: 1371
		private int int_15;

		// Token: 0x0400055C RID: 1372
		private string string_0;

		// Token: 0x0400055D RID: 1373
		private int int_16;

		// Token: 0x0400055E RID: 1374
		private int int_17;

		// Token: 0x0400055F RID: 1375
		private int int_18;

		// Token: 0x04000560 RID: 1376
		private int int_19;

		// Token: 0x04000561 RID: 1377
		private int int_20;

		// Token: 0x04000562 RID: 1378
		private int int_21;

		// Token: 0x04000563 RID: 1379
		private int int_22;

		// Token: 0x04000564 RID: 1380
		private int int_23;

		// Token: 0x04000565 RID: 1381
		private int int_24;

		// Token: 0x04000566 RID: 1382
		private int int_25;

		// Token: 0x04000567 RID: 1383
		private int int_26;

		// Token: 0x04000568 RID: 1384
		private int int_27;

		// Token: 0x04000569 RID: 1385
		private int int_28;

		// Token: 0x0400056A RID: 1386
		private int int_29;

		// Token: 0x0400056B RID: 1387
		private int _FLD_BS;

		// Token: 0x0400056C RID: 1388
		private int _FLD_PetNameType;

		// Token: 0x0400056D RID: 1389
		private string _FLD_ITEMGROUP;

		// Token: 0x0400056E RID: 1390
		private int _FLD_TayLuyen_Type;
	}
}
