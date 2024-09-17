using System;

namespace RxjhServer
{
	// Token: 0x02000129 RID: 297
	public class X_Toa_Do_Class : IDisposable
	{
		// Token: 0x170006A8 RID: 1704
		// (get) Token: 0x060018CC RID: 6348 RVA: 0x001FB1B0 File Offset: 0x001F93B0
		// (set) Token: 0x060018CD RID: 6349 RVA: 0x000080FE File Offset: 0x000062FE
		public float Rxjh_X
		{
			get
			{
				return this._Rxjh_X;
			}
			set
			{
				this._Rxjh_X = value;
			}
		}

		// Token: 0x170006A9 RID: 1705
		// (get) Token: 0x060018CE RID: 6350 RVA: 0x001FB1C8 File Offset: 0x001F93C8
		// (set) Token: 0x060018CF RID: 6351 RVA: 0x00008108 File Offset: 0x00006308
		public float Rxjh_Y
		{
			get
			{
				return this._Rxjh_Y;
			}
			set
			{
				this._Rxjh_Y = value;
			}
		}

		// Token: 0x170006AA RID: 1706
		// (get) Token: 0x060018D0 RID: 6352 RVA: 0x001FB1E0 File Offset: 0x001F93E0
		// (set) Token: 0x060018D1 RID: 6353 RVA: 0x00008112 File Offset: 0x00006312
		public float Rxjh_Z
		{
			get
			{
				return this._Rxjh_Z;
			}
			set
			{
				this._Rxjh_Z = value;
			}
		}

		// Token: 0x170006AB RID: 1707
		// (get) Token: 0x060018D2 RID: 6354 RVA: 0x001FB1F8 File Offset: 0x001F93F8
		// (set) Token: 0x060018D3 RID: 6355 RVA: 0x0000811C File Offset: 0x0000631C
		public int Rxjh_Map
		{
			get
			{
				return this._Rxjh_Map;
			}
			set
			{
				this._Rxjh_Map = value;
			}
		}

		// Token: 0x170006AC RID: 1708
		// (get) Token: 0x060018D4 RID: 6356 RVA: 0x001FB210 File Offset: 0x001F9410
		// (set) Token: 0x060018D5 RID: 6357 RVA: 0x00008126 File Offset: 0x00006326
		public string Rxjh_name
		{
			get
			{
				return this._Rxjh_name;
			}
			set
			{
				this._Rxjh_name = value;
			}
		}

		// Token: 0x060018D6 RID: 6358 RVA: 0x001FB228 File Offset: 0x001F9428
		public static string getmapname(int id)
		{
			foreach (X_Toa_Do_Class x_Toa_Do_Class in World.DiDong)
			{
				bool flag = x_Toa_Do_Class.Rxjh_Map == id;
				if (flag)
				{
					return x_Toa_Do_Class.Rxjh_name;
				}
			}
			return string.Empty;
		}

		// Token: 0x060018D7 RID: 6359 RVA: 0x001FB298 File Offset: 0x001F9498
		public static int getmapid(string mapname)
		{
			foreach (X_Toa_Do_Class x_Toa_Do_Class in World.DiDong)
			{
				bool flag = x_Toa_Do_Class.Rxjh_name == mapname;
				if (flag)
				{
					return x_Toa_Do_Class.Rxjh_Map;
				}
			}
			return 0;
		}

		// Token: 0x060018D8 RID: 6360 RVA: 0x001FB308 File Offset: 0x001F9508
		public static string GetMapName(int id)
		{
			string text;
			bool flag = World.Maplist.TryGetValue(id, out text);
			string text2;
			if (flag)
			{
				text2 = text;
			}
			else
			{
				text2 = string.Empty;
			}
			return text2;
		}

		// Token: 0x060018D9 RID: 6361 RVA: 0x00002F6D File Offset: 0x0000116D
		public void Dispose()
		{
		}

		// Token: 0x060018DA RID: 6362 RVA: 0x00008130 File Offset: 0x00006330
		public X_Toa_Do_Class(float Rxjh__X, float Rxjh__Y, float Rxjh__Z, int Rxjh__Map)
		{
			this.Rxjh_X = Rxjh__X;
			this.Rxjh_Y = Rxjh__Y;
			this.Rxjh_Z = Rxjh__Z;
			this.Rxjh_Map = Rxjh__Map;
		}

		// Token: 0x060018DB RID: 6363 RVA: 0x001FB33C File Offset: 0x001F953C
		public static string getname(int mapid)
		{
			bool flag = mapid <= 2401;
			if (flag)
			{
				bool flag2 = mapid <= 1101;
				if (flag2)
				{
					bool flag3 = mapid <= 503;
					if (flag3)
					{
						bool flag4 = mapid <= 201;
						if (flag4)
						{
							bool flag5 = mapid == 101;
							if (flag5)
							{
								return "HuyêÌn Bôòt Phaìi";
							}
							bool flag6 = mapid == 201;
							if (flag6)
							{
								return "Tam TaÌ Quan";
							}
						}
						else
						{
							bool flag7 = mapid == 301;
							if (flag7)
							{
								return "柳正关";
							}
							switch (mapid)
							{
							case 401:
								return "Mê Cung 2";
							case 402:
								return "无天阁2层";
							case 403:
								return "无天阁3层";
							default:
								switch (mapid)
								{
								case 501:
									return "Mê Cung 1";
								case 502:
									return "万寿阁2层";
								case 503:
									return "万寿阁3层";
								}
								break;
							}
						}
					}
					else
					{
						bool flag8 = mapid <= 801;
						if (flag8)
						{
							bool flag9 = mapid == 601;
							if (flag9)
							{
								return "UyêÒn Truìc Lâm";
							}
							bool flag10 = mapid == 701;
							if (flag10)
							{
								return "HoÒa Truìc Lâm";
							}
							bool flag11 = mapid == 801;
							if (flag11)
							{
								return "义斗关";
							}
						}
						else
						{
							bool flag12 = mapid == 901;
							if (flag12)
							{
								return "荤捧Package";
							}
							bool flag13 = mapid == 1001;
							if (flag13)
							{
								return "ThâÌn VoÞ Môn";
							}
							bool flag14 = mapid == 1101;
							if (flag14)
							{
								return "LiêÞu Thiêòn PhuÒ";
							}
						}
					}
				}
				else
				{
					bool flag15 = mapid <= 1701;
					if (flag15)
					{
						bool flag16 = mapid <= 1401;
						if (flag16)
						{
							bool flag17 = mapid == 1201;
							if (flag17)
							{
								return "银币广场";
							}
							bool flag18 = mapid == 1301;
							if (flag18)
							{
								return "Nam Minh Hiêòu";
							}
							bool flag19 = mapid == 1401;
							if (flag19)
							{
								return "血魔洞1层";
							}
						}
						else
						{
							bool flag20 = mapid == 1501;
							if (flag20)
							{
								return "血魔洞2层";
							}
							bool flag21 = mapid == 1601;
							if (flag21)
							{
								return "血魔洞3层";
							}
							bool flag22 = mapid == 1701;
							if (flag22)
							{
								return "地灵洞1层";
							}
						}
					}
					else
					{
						bool flag23 = mapid <= 2001;
						if (flag23)
						{
							bool flag24 = mapid == 1801;
							if (flag24)
							{
								return "地灵洞2层";
							}
							bool flag25 = mapid == 1901;
							if (flag25)
							{
								return "地灵洞3层";
							}
							bool flag26 = mapid == 2001;
							if (flag26)
							{
								return "南明洞";
							}
						}
						else
						{
							bool flag27 = mapid == 2101;
							if (flag27)
							{
								return "Tuòng Nguyêòt Quaìn";
							}
							bool flag28 = mapid == 2201;
							if (flag28)
							{
								return "Baòch VoÞ Quaìn";
							}
							bool flag29 = mapid == 2401;
							if (flag29)
							{
								return "MaiLieuChan花迷宫";
							}
						}
					}
				}
			}
			else
			{
				bool flag30 = mapid <= 5201;
				if (flag30)
				{
					bool flag31 = mapid <= 2721;
					if (flag31)
					{
						bool flag32 = mapid <= 2601;
						if (flag32)
						{
							bool flag33 = mapid == 2501;
							if (flag33)
							{
								return "失落之地";
							}
							bool flag34 = mapid == 2601;
							if (flag34)
							{
								return "钥匙房";
							}
						}
						else
						{
							bool flag35 = mapid == 2701;
							if (flag35)
							{
								return "迷宫第一层";
							}
							bool flag36 = mapid == 2711;
							if (flag36)
							{
								return "迷宫第二层";
							}
							bool flag37 = mapid == 2721;
							if (flag37)
							{
								return "迷宫第三层";
							}
						}
					}
					else
					{
						bool flag38 = mapid <= 3201;
						if (flag38)
						{
							bool flag39 = mapid == 2801;
							if (flag39)
							{
								return "三界玄门";
							}
							bool flag40 = mapid == 2901;
							if (flag40)
							{
								return "修炼之地";
							}
							bool flag41 = mapid == 3201;
							if (flag41)
							{
								return "女王宫殿";
							}
						}
						else
						{
							bool flag42 = mapid == 5001;
							if (flag42)
							{
								return "Bãìc HaÒi Bãng Cung";
							}
							bool flag43 = mapid == 5101;
							if (flag43)
							{
								return "北海水宫";
							}
							bool flag44 = mapid == 5201;
							if (flag44)
							{
								return "Bãìc HaÒi Bãng Cung 3";
							}
						}
					}
				}
				else
				{
					bool flag45 = mapid <= 25100;
					if (flag45)
					{
						bool flag46 = mapid <= 5601;
						if (flag46)
						{
							bool flag47 = mapid == 5401;
							if (flag47)
							{
								return "玄冰地宫";
							}
							bool flag48 = mapid == 5501;
							if (flag48)
							{
								return "Bãìc HaÒi Bãng Cung 2";
							}
							bool flag49 = mapid == 5601;
							if (flag49)
							{
								return "植物大战僵尸";
							}
						}
						else
						{
							bool flag50 = mapid == 6001;
							if (flag50)
							{
								return "Nam Lâm";
							}
							bool flag51 = mapid == 20001;
							if (flag51)
							{
								return "Ðôòng Phuòc Ma";
							}
							bool flag52 = mapid == 25100;
							if (flag52)
							{
								return "HôÒ Haòp Côìc";
							}
						}
					}
					else
					{
						bool flag53 = mapid <= 30000;
						if (flag53)
						{
							bool flag54 = mapid == 26000;
							if (flag54)
							{
								return "Xiìch Thiên Giõìi";
							}
							bool flag55 = mapid == 26100;
							if (flag55)
							{
								return "Thiên Du Sõn";
							}
							bool flag56 = mapid == 30000;
							if (flag56)
							{
								return "Map Luyêòn Tâòp Bãìc HaÒi";
							}
						}
						else
						{
							bool flag57 = mapid == 30100;
							if (flag57)
							{
								return "Map Luyêòn Tâòp Nam Lâm";
							}
							bool flag58 = mapid == 30200;
							if (flag58)
							{
								return "Map Luyêòn Tâòp Ðông LaÞnh";
							}
							bool flag59 = mapid == 30300;
							if (flag59)
							{
								return "Map Luyêòn Tâòp HôÒ Haòp Côìc";
							}
						}
					}
				}
			}
			return string.Empty;
		}

		// Token: 0x060018DC RID: 6364 RVA: 0x0000344D File Offset: 0x0000164D
		public X_Toa_Do_Class()
		{
		}

		// Token: 0x060018DD RID: 6365 RVA: 0x001FB9E8 File Offset: 0x001F9BE8
		public static string DatDuocTenBanDo_Unicode(string text)
		{
			return World.CP1258ToUni(text);
		}

		// Token: 0x04001347 RID: 4935
		private float _Rxjh_X;

		// Token: 0x04001348 RID: 4936
		private float _Rxjh_Y;

		// Token: 0x04001349 RID: 4937
		private float _Rxjh_Z;

		// Token: 0x0400134A RID: 4938
		private int _Rxjh_Map;

		// Token: 0x0400134B RID: 4939
		private string _Rxjh_name;
	}
}
