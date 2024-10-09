using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Timers;
using RxjhServer.DbClss;
using RxjhServer.HelperTools;
using RxjhServer.Network;

namespace RxjhServer
{
	// Token: 0x02000091 RID: 145
	public class NpcClass : IDisposable
	{
		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x0600089E RID: 2206 RVA: 0x00058304 File Offset: 0x00056504
		// (set) Token: 0x0600089F RID: 2207 RVA: 0x000048A6 File Offset: 0x00002AA6
		public X_Linh_Thu_Loai PlayCw
		{
			get
			{
				return this._PlayCw;
			}
			set
			{
				this._PlayCw = value;
			}
		}

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x060008A0 RID: 2208 RVA: 0x0005831C File Offset: 0x0005651C
		public ThreadSafeDictionary<int, Players> _PlayList
		{
			get
			{
				return this.PlayList;
			}
		}

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x060008A1 RID: 2209 RVA: 0x00058334 File Offset: 0x00056534
		// (set) Token: 0x060008A2 RID: 2210 RVA: 0x000048B0 File Offset: 0x00002AB0
		public List<PlayGjClass> PlayGj
		{
			get
			{
				return this.PlayGjList;
			}
			set
			{
				this.PlayGjList = value;
			}
		}

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x060008A3 RID: 2211 RVA: 0x0005834C File Offset: 0x0005654C
		public int PlayerWid
		{
			get
			{
				bool flag = this.PlayGjList.Count <= 0;
				int num;
				if (flag)
				{
					num = 0;
				}
				else
				{
					try
					{
						this.PlayGjList.Sort(new Reverser<PlayGjClass>(new PlayGjClass().GetType(), "Gjsl", ReverserInfo.Direction.DESC));
						num = this.PlayGjList[0].PlayID;
					}
					catch (Exception)
					{
						num = 0;
					}
				}
				return num;
			}
		}

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x060008A4 RID: 2212 RVA: 0x000583CC File Offset: 0x000565CC
		public int BossPlayerWid
		{
			get
			{
				bool flag = this.PlayGjList.Count <= 0;
				int num;
				if (flag)
				{
					num = 0;
				}
				else
				{
					try
					{
						int num2 = 0;
						int num3;
						for (;;)
						{
							num3 = RNG.Next(0, this.PlayGjList.Count - 1);
							bool flag2 = this.PlayGjList[num3].Gjxl >= 100000;
							if (flag2)
							{
								break;
							}
							num2++;
							bool flag3 = num2 >= this.PlayGjList.Count;
							if (flag3)
							{
								goto Block_5;
							}
						}
						return this.PlayGjList[num3].PlayID;
						Block_5:
						this.PlayGjList.Sort(new Reverser<PlayGjClass>(new PlayGjClass().GetType(), "Gjsl", ReverserInfo.Direction.DESC));
						num = this.PlayGjList[0].PlayID;
					}
					catch (Exception)
					{
						num = 0;
					}
				}
				return num;
			}
		}

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x060008A5 RID: 2213 RVA: 0x000584C4 File Offset: 0x000566C4
		// (set) Token: 0x060008A6 RID: 2214 RVA: 0x000048BA File Offset: 0x00002ABA
		public float FLD_FACE1
		{
			get
			{
				return this._FLD_FACE1;
			}
			set
			{
				this._FLD_FACE1 = value;
			}
		}

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x060008A7 RID: 2215 RVA: 0x000584DC File Offset: 0x000566DC
		// (set) Token: 0x060008A8 RID: 2216 RVA: 0x000048C4 File Offset: 0x00002AC4
		public float FLD_FACE2
		{
			get
			{
				return this._FLD_FACE2;
			}
			set
			{
				this._FLD_FACE2 = value;
			}
		}

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x060008A9 RID: 2217 RVA: 0x000584F4 File Offset: 0x000566F4
		// (set) Token: 0x060008AA RID: 2218 RVA: 0x000048CE File Offset: 0x00002ACE
		public int IsNpc
		{
			get
			{
				return this._IsNpc;
			}
			set
			{
				this._IsNpc = value;
			}
		}

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x060008AB RID: 2219 RVA: 0x0005850C File Offset: 0x0005670C
		// (set) Token: 0x060008AC RID: 2220 RVA: 0x000048D8 File Offset: 0x00002AD8
		public string Name
		{
			get
			{
				return this._Name;
			}
			set
			{
				this._Name = value;
			}
		}

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x060008AD RID: 2221 RVA: 0x00058524 File Offset: 0x00056724
		// (set) Token: 0x060008AE RID: 2222 RVA: 0x000048E2 File Offset: 0x00002AE2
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

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x060008AF RID: 2223 RVA: 0x0005853C File Offset: 0x0005673C
		// (set) Token: 0x060008B0 RID: 2224 RVA: 0x000048EC File Offset: 0x00002AEC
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

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x060008B1 RID: 2225 RVA: 0x00058554 File Offset: 0x00056754
		// (set) Token: 0x060008B2 RID: 2226 RVA: 0x000048F6 File Offset: 0x00002AF6
		public double FLD_AT
		{
			get
			{
				return this._FLD_AT;
			}
			set
			{
				this._FLD_AT = value;
			}
		}

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x060008B3 RID: 2227 RVA: 0x0005856C File Offset: 0x0005676C
		// (set) Token: 0x060008B4 RID: 2228 RVA: 0x00004900 File Offset: 0x00002B00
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

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x060008B5 RID: 2229 RVA: 0x00058584 File Offset: 0x00056784
		// (set) Token: 0x060008B6 RID: 2230 RVA: 0x0000490A File Offset: 0x00002B0A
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

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x060008B7 RID: 2231 RVA: 0x0005859C File Offset: 0x0005679C
		// (set) Token: 0x060008B8 RID: 2232 RVA: 0x00004914 File Offset: 0x00002B14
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

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x060008B9 RID: 2233 RVA: 0x000585B4 File Offset: 0x000567B4
		// (set) Token: 0x060008BA RID: 2234 RVA: 0x0000491E File Offset: 0x00002B1E
		public float Rxjh_cs_X
		{
			get
			{
				return this._Rxjh_cs_X;
			}
			set
			{
				this._Rxjh_cs_X = value;
			}
		}

		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x060008BB RID: 2235 RVA: 0x000585CC File Offset: 0x000567CC
		// (set) Token: 0x060008BC RID: 2236 RVA: 0x00004928 File Offset: 0x00002B28
		public float Rxjh_cs_Y
		{
			get
			{
				return this._Rxjh_cs_Y;
			}
			set
			{
				this._Rxjh_cs_Y = value;
			}
		}

		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x060008BD RID: 2237 RVA: 0x000585E4 File Offset: 0x000567E4
		// (set) Token: 0x060008BE RID: 2238 RVA: 0x00004932 File Offset: 0x00002B32
		public float Rxjh_cs_Z
		{
			get
			{
				return this._Rxjh_cs_Z;
			}
			set
			{
				this._Rxjh_cs_Z = value;
			}
		}

		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x060008BF RID: 2239 RVA: 0x000585FC File Offset: 0x000567FC
		// (set) Token: 0x060008C0 RID: 2240 RVA: 0x0000493C File Offset: 0x00002B3C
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

		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x060008C1 RID: 2241 RVA: 0x00058614 File Offset: 0x00056814
		// (set) Token: 0x060008C2 RID: 2242 RVA: 0x00004946 File Offset: 0x00002B46
		public int Rxjh_Exp
		{
			get
			{
				return this._Rxjh_Exp;
			}
			set
			{
				this._Rxjh_Exp = value;
			}
		}

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x060008C3 RID: 2243 RVA: 0x0005862C File Offset: 0x0005682C
		// (set) Token: 0x060008C4 RID: 2244 RVA: 0x00004950 File Offset: 0x00002B50
		public int Rxjh_Gold
		{
			get
			{
				return this._Rxjh_Gold;
			}
			set
			{
				this._Rxjh_Gold = value;
			}
		}

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x060008C5 RID: 2245 RVA: 0x00058644 File Offset: 0x00056844
		// (set) Token: 0x060008C6 RID: 2246 RVA: 0x0000495A File Offset: 0x00002B5A
		public int Max_Rxjh_HP
		{
			get
			{
				return this._Max_Rxjh_HP;
			}
			set
			{
				this._Max_Rxjh_HP = value;
			}
		}

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x060008C7 RID: 2247 RVA: 0x0005865C File Offset: 0x0005685C
		// (set) Token: 0x060008C8 RID: 2248 RVA: 0x00004964 File Offset: 0x00002B64
		public int Rxjh_HP
		{
			get
			{
				return this._Rxjh_HP;
			}
			set
			{
				this._Rxjh_HP = value;
			}
		}

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x060008C9 RID: 2249 RVA: 0x00058674 File Offset: 0x00056874
		// (set) Token: 0x060008CA RID: 2250 RVA: 0x0000496E File Offset: 0x00002B6E
		public int Level
		{
			get
			{
				return this._Level;
			}
			set
			{
				this._Level = value;
			}
		}

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x060008CB RID: 2251 RVA: 0x0005868C File Offset: 0x0005688C
		// (set) Token: 0x060008CC RID: 2252 RVA: 0x00004978 File Offset: 0x00002B78
		public double FLD_DF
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

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x060008CD RID: 2253 RVA: 0x000586A4 File Offset: 0x000568A4
		// (set) Token: 0x060008CE RID: 2254 RVA: 0x00004982 File Offset: 0x00002B82
		public int FLD_AUTO
		{
			get
			{
				return this._FLD_AUTO;
			}
			set
			{
				this._FLD_AUTO = value;
			}
		}

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x060008CF RID: 2255 RVA: 0x000586BC File Offset: 0x000568BC
		// (set) Token: 0x060008D0 RID: 2256 RVA: 0x0000498C File Offset: 0x00002B8C
		public int FLD_BOSS
		{
			get
			{
				return this._FLD_BOSS;
			}
			set
			{
				this._FLD_BOSS = value;
			}
		}

		// Token: 0x170001FF RID: 511
		// (get) Token: 0x060008D1 RID: 2257 RVA: 0x000586D4 File Offset: 0x000568D4
		// (set) Token: 0x060008D2 RID: 2258 RVA: 0x00004996 File Offset: 0x00002B96
		public int FLD_NEWTIME
		{
			get
			{
				return this._FLD_NEWTIME;
			}
			set
			{
				this._FLD_NEWTIME = value;
			}
		}

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x060008D3 RID: 2259 RVA: 0x000586EC File Offset: 0x000568EC
		// (set) Token: 0x060008D4 RID: 2260 RVA: 0x000049A0 File Offset: 0x00002BA0
		public bool NPCDeath
		{
			get
			{
				return this._NPCDeath;
			}
			set
			{
				this._NPCDeath = value;
			}
		}

		// Token: 0x17000201 RID: 513
		// (get) Token: 0x060008D5 RID: 2261 RVA: 0x00058704 File Offset: 0x00056904
		// (set) Token: 0x060008D6 RID: 2262 RVA: 0x000049AA File Offset: 0x00002BAA
		public int FLD_ROUND
		{
			get
			{
				return this._FLD_ROUND;
			}
			set
			{
				this._FLD_ROUND = value;
			}
		}

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x060008D7 RID: 2263 RVA: 0x0005871C File Offset: 0x0005691C
		// (set) Token: 0x060008D8 RID: 2264 RVA: 0x000049B4 File Offset: 0x00002BB4
		public int FLD_SoLuong
		{
			get
			{
				return this._FLD_SoLuong;
			}
			set
			{
				this._FLD_SoLuong = value;
			}
		}

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x060008D9 RID: 2265 RVA: 0x00058734 File Offset: 0x00056934
		// (set) Token: 0x060008DA RID: 2266 RVA: 0x000049BE File Offset: 0x00002BBE
		public int FLD_QItemDrop
		{
			get
			{
				return this._FLD_QItemDrop;
			}
			set
			{
				this._FLD_QItemDrop = value;
			}
		}

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x060008DB RID: 2267 RVA: 0x0005874C File Offset: 0x0005694C
		// (set) Token: 0x060008DC RID: 2268 RVA: 0x000049C8 File Offset: 0x00002BC8
		public int FLD_QDropPP
		{
			get
			{
				return this._FLD_QDropPP;
			}
			set
			{
				this._FLD_QDropPP = value;
			}
		}

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x060008DD RID: 2269 RVA: 0x00058764 File Offset: 0x00056964
		// (set) Token: 0x060008DE RID: 2270 RVA: 0x000049D2 File Offset: 0x00002BD2
		public int FLD_FreeDrop
		{
			get
			{
				return this._FLD_FreeDrop;
			}
			set
			{
				this._FLD_FreeDrop = value;
			}
		}

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x060008DF RID: 2271 RVA: 0x0005877C File Offset: 0x0005697C
		// (set) Token: 0x060008E0 RID: 2272 RVA: 0x000049DC File Offset: 0x00002BDC
		public double Rxjh_Accuracy
		{
			get
			{
				return this._rxjhAccuracy;
			}
			set
			{
				this._rxjhAccuracy = value;
			}
		}

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x060008E1 RID: 2273 RVA: 0x00058794 File Offset: 0x00056994
		// (set) Token: 0x060008E2 RID: 2274 RVA: 0x000049E6 File Offset: 0x00002BE6
		public double Rxjh_Evasion
		{
			get
			{
				return this._rxjhEvasion;
			}
			set
			{
				this._rxjhEvasion = value;
			}
		}

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x060008E3 RID: 2275 RVA: 0x000587AC File Offset: 0x000569AC
		// (set) Token: 0x060008E4 RID: 2276 RVA: 0x000049F0 File Offset: 0x00002BF0
		public bool QuaiXuatHien_DuyNhatMotLan
		{
			get
			{
				return this._QuaiXuatHien_DuyNhatMotLan;
			}
			set
			{
				this._QuaiXuatHien_DuyNhatMotLan = value;
			}
		}

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x060008E5 RID: 2277 RVA: 0x000587C4 File Offset: 0x000569C4
		// (set) Token: 0x060008E6 RID: 2278 RVA: 0x000049FA File Offset: 0x00002BFA
		public double Monster_CamSu_Debuff_TruGiap
		{
			get
			{
				return this._Monster_CamSu_Debuff_TruGiap;
			}
			set
			{
				this._Monster_CamSu_Debuff_TruGiap = value;
			}
		}

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x060008E7 RID: 2279 RVA: 0x000587DC File Offset: 0x000569DC
		// (set) Token: 0x060008E8 RID: 2280 RVA: 0x00004A04 File Offset: 0x00002C04
		public double Monster_Ninja_Debuff_TruGiap
		{
			get
			{
				return this._Monster_Ninja_Debuff_TruGiap;
			}
			set
			{
				this._Monster_Ninja_Debuff_TruGiap = value;
			}
		}

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x060008E9 RID: 2281 RVA: 0x000587F4 File Offset: 0x000569F4
		// (set) Token: 0x060008EA RID: 2282 RVA: 0x00004A0E File Offset: 0x00002C0E
		public double Monster_CamSu_Debuff_TruDamage
		{
			get
			{
				return this._Monster_CamSu_Debuff_TruDamage;
			}
			set
			{
				this._Monster_CamSu_Debuff_TruDamage = value;
			}
		}

		// Token: 0x060008EB RID: 2283 RVA: 0x0005880C File Offset: 0x00056A0C
		public NpcClass()
		{
			bool flag = World.NPC_Action_New == 0;
			if (flag)
			{
				NpcClass.Ran = new Random(DateTime.Now.Millisecond);
				this.PlayList = new ThreadSafeDictionary<int, Players>();
				bool flag2 = this.FLD_PID == 15121 || this.FLD_PID == 15122 || this.FLD_PID == 15371 || this.FLD_PID == 16271 || this.FLD_PID == 16270;
				if (flag2)
				{
					this.AutomaticMove.AutoReset = false;
					this.AutomaticMove.Enabled = false;
					this.AutomaticAttack.Enabled = false;
					this.AutomaticAttack.AutoReset = false;
				}
				else
				{
					double num = (double)NpcClass.Ran.Next(3000, 15000);
					this.AutomaticMove = new Timer(num);
					this.AutomaticMove.Elapsed += this.AutomaticMoveEvent;
					this.AutomaticMove.AutoReset = true;
					this.AutomaticMove.Enabled = true;
					this.AutomaticAttack = new Timer(2500.0);
					this.AutomaticAttack.Elapsed += this.AutomaticAttackEvent;
					this.AutomaticAttack.AutoReset = true;
				}
			}
			this.TrangThai_BatThuong = new Dictionary<int, X_Di_Thuong_Trang_Thai_Loai>();
			this.TrangThai_MatMau_BatThuong = new Dictionary<int, X_Di_Thuong_Mat_Mau_Trang_Thai_Loai>();
		}

		// Token: 0x060008EC RID: 2284 RVA: 0x00058A9C File Offset: 0x00056C9C
		public void Cw_Add(X_Linh_Thu_Loai SpiritBeast)
		{
			foreach (PlayGjClass playGjClass in this.PlayGjList)
			{
				bool flag = playGjClass.PlayID == SpiritBeast.FullServiceID;
				if (flag)
				{
					PlayGjClass playGjClass2 = playGjClass;
					int num = playGjClass2.Gjsl + 1;
					playGjClass2.Gjsl = num;
					return;
				}
			}
			this.PlayGjList.Add(new PlayGjClass
			{
				Gjsl = 1,
				PlayID = SpiritBeast.FullServiceID
			});
			this.PlayCw = SpiritBeast;
		}

		// Token: 0x060008ED RID: 2285 RVA: 0x00058B48 File Offset: 0x00056D48
		public void PlayList_Add(Players Play)
		{
			bool flag = !Play.Client.TreoMay && !this.Contains(Play);
			if (flag)
			{
				this.PlayList.Add(Play.CharacterFullServerID, Play);
			}
		}

		// Token: 0x060008EE RID: 2286 RVA: 0x00058B8C File Offset: 0x00056D8C
		public void PlayList_Remove(Players payer)
		{
			bool flag = this.Contains(payer);
			if (flag)
			{
				this.PlayList.Remove(payer.CharacterFullServerID);
			}
		}

		// Token: 0x060008EF RID: 2287 RVA: 0x00058BBC File Offset: 0x00056DBC
		public bool Contains(Players payer)
		{
			Players players;
			return this.PlayList != null && this.PlayList.Count != 0 && this.PlayList.TryGetValue(payer.CharacterFullServerID, out players);
		}

		// Token: 0x060008F0 RID: 2288 RVA: 0x00002F6D File Offset: 0x0000116D
		public void Play_dell(Players payer)
		{
		}

		// Token: 0x060008F1 RID: 2289 RVA: 0x00058BFC File Offset: 0x00056DFC
		public void Play_Add(Players payer, int SoLuongHP)
		{
			bool flag = SoLuongHP >= 0 && this.IsNpc != 1;
			if (flag)
			{
				using (new Lock(this.AsyncLocksw, "Play_Add"))
				{
					bool flag2 = this.FLD_PID == World.WorldBoss_BossID;
					if (flag2)
					{
						WorldBossTopClass worldBossTopClass = new WorldBossTopClass();
						bool flag3 = World.WorldBossEvent != null && World.WorldBoss_Process == 2 && World.List_WorldBossTop.TryGetValue(payer.UserName, out worldBossTopClass);
						if (flag3)
						{
                            worldBossTopClass.TongSatThuong= +SoLuongHP;
							worldBossTopClass.TongLuotTanCong++;
							payer.HeThongNhacNho("Tổng sát thương gây ra [" + worldBossTopClass.TongSatThuong.ToString() + "]", 18, "");
						}
					}
					else
					{
						ThanMaDaiChienTopClass thanMaDaiChienTopClass = null;
						bool flag4 = (this.FLD_PID == 16271 || this.FLD_PID == 16270 || this.FLD_PID == 15371) && World.PBThanMaDaiChien != null && World.ThanMaDaiChienProcess == 3 && World.List_Player_ThanMa.TryGetValue(payer.UserName, out thanMaDaiChienTopClass);
						if (flag4)
						{
                            thanMaDaiChienTopClass.SatThuongTru += SoLuongHP;
							payer.HeThongNhacNho("Tổng sát thương gây ra [" + thanMaDaiChienTopClass.SatThuongTru.ToString() + "]", 18, "");
						}
					}
					foreach (PlayGjClass playGjClass in this.PlayGjList)
					{
						bool flag5 = playGjClass.PlayID == payer.CharacterFullServerID;
						if (flag5)
						{
							PlayGjClass playGjClass2 = playGjClass;
							int num = playGjClass2.Gjsl + 1;
							playGjClass2.Gjsl = num;
							playGjClass.Gjxl += SoLuongHP;
							bool flag6 = playGjClass.Gjxl >= this.Max_Rxjh_HP;
							if (flag6)
							{
								playGjClass.Gjxl = this.Max_Rxjh_HP;
							}
							return;
						}
					}
					PlayGjClass playGjClass3 = new PlayGjClass();
					playGjClass3.Gjsl = 1;
					playGjClass3.Gjxl = SoLuongHP;
					bool flag7 = playGjClass3.Gjxl >= this.Max_Rxjh_HP;
					if (flag7)
					{
						playGjClass3.Gjxl = this.Max_Rxjh_HP;
					}
					playGjClass3.PlayID = payer.CharacterFullServerID;
					this.PlayGjList.Add(playGjClass3);
					bool flag8 = this.PlayGjList[0].PlayID == payer.CharacterFullServerID && playGjClass3.Gjxl > 0 && (this.FLD_PID != 15121 && this.FLD_PID != 15122 && this.FLD_PID == 15371 && this.FLD_PID == 16271) && this.FLD_PID == 16270;
					if (flag8)
					{
						this.GuiDi_DiDongSoLieu(payer.NhanVatToaDo_X, payer.NhanVatToaDo_Y, 10, 2);
					}
				}
			}
		}

		// Token: 0x060008F2 RID: 2290 RVA: 0x00058F10 File Offset: 0x00057110
		public void Play_null()
		{
			bool flag = this.PlayGjList != null && this.PlayGjList.Count > 0;
			if (flag)
			{
				this.PlayGjList.Clear();
			}
		}

		// Token: 0x060008F3 RID: 2291 RVA: 0x00058F4C File Offset: 0x0005714C
		public void GetRangePlayersSendIncreaseQuantityPackage()
		{
			try
			{
				foreach (Players players in World.allConnectedChars.Values)
				{
					bool flag = this.FindPlayers(400, players);
					if (flag)
					{
						players.GetReviewScopeNpc();
					}
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "GetARangeOfPlayersSendGround增加NpcSoLieuPackage   error：" + ((ex != null) ? ex.ToString() : null));
			}
		}

		// Token: 0x060008F4 RID: 2292 RVA: 0x00058FE8 File Offset: 0x000571E8
		public void Dispose()
		{
			try
			{
				MapClass.delnpc(this.Rxjh_Map, this.FLD_INDEX);
				bool flag = World.NPC_Action_New != 0;
				if (flag)
				{
					this.enableNpcAttack = false;
					this.enableNpcMove = false;
				}
				else
				{
					bool flag2 = this.AutomaticAttack != null;
					if (flag2)
					{
						this.AutomaticAttack.Enabled = false;
						this.AutomaticAttack.Close();
						this.AutomaticAttack.Dispose();
					}
					bool flag3 = this.AutomaticMove != null;
					if (flag3)
					{
						this.AutomaticMove.Enabled = false;
						this.AutomaticMove.Close();
						this.AutomaticMove.Dispose();
					}
					bool flag4 = this.TuDongHoiSinh != null;
					if (flag4)
					{
						this.TuDongHoiSinh.Enabled = false;
						this.TuDongHoiSinh.Close();
						this.TuDongHoiSinh.Dispose();
						this.TuDongHoiSinh = null;
					}
				}
				bool flag5 = this.TuDongHoiSinh != null;
				if (flag5)
				{
					this.TuDongHoiSinh.Enabled = false;
					this.TuDongHoiSinh.Close();
					this.TuDongHoiSinh.Dispose();
					this.TuDongHoiSinh = null;
				}
				this.Play_null();
				bool flag6 = this.PlayCw != null;
				if (flag6)
				{
					this.PlayCw = null;
				}
				this.GetRangePlayers_GuiDiBienMatSoLieu_Package();
				bool flag7 = this.tem != null;
				if (flag7)
				{
					this.tem.Clear();
				}
				bool flag8 = this.PlayList != null;
				if (flag8)
				{
					this.PlayList.Dispose();
					this.PlayList = null;
				}
				bool flag9 = this.npcList != null;
				if (flag9)
				{
					this.npcList = null;
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "NPC   关闭SoLieuDispose()   error：" + ((ex != null) ? ex.ToString() : null));
			}
		}

		// Token: 0x060008F5 RID: 2293 RVA: 0x000591D0 File Offset: 0x000573D0
		public void GetRangePlayers_GuiDiBienMatSoLieu_Package()
		{
			try
			{
				foreach (Players players in this.PlayList.Values)
				{
					bool flag = players.Client != null;
					if (flag)
					{
						players.GetReviewScopeNpc();
					}
				}
				bool flag2 = this.PlayList != null;
				if (flag2)
				{
					this.PlayList.Clear();
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "NPC   GetRangePlayers_GuiDiBienMatSoLieu_Package3   error：" + ((ex != null) ? ex.ToString() : null));
			}
		}

		// Token: 0x060008F6 RID: 2294 RVA: 0x00053F44 File Offset: 0x00052144
		~NpcClass()
		{
		}

		// Token: 0x060008F7 RID: 2295 RVA: 0x00059288 File Offset: 0x00057488
		public bool ContainsKeyInAbnormalState(int Key)
		{
			X_Di_Thuong_Trang_Thai_Loai x_Di_Thuong_Trang_Thai_Loai;
			return this.TrangThai_BatThuong != null && this.TrangThai_BatThuong.Count != 0 && this.TrangThai_BatThuong.TryGetValue(Key, out x_Di_Thuong_Trang_Thai_Loai);
		}

		// Token: 0x060008F8 RID: 2296 RVA: 0x000592C0 File Offset: 0x000574C0
		public void getbl()
		{
			bool flag = this.PlayList.Count > 0;
			if (flag)
			{
				Form1.WriteLine(2, this._Name + "   人物：" + this.PlayList.Count.ToString());
				bool flag2 = this.TuDongHoiSinh != null;
				if (flag2)
				{
					Form1.WriteLine(2, this._Name + "   NhanVat_TuDongHoiSinh：" + this.TuDongHoiSinh.Enabled.ToString());
				}
			}
			bool flag3 = this.PlayGjList.Count > 0;
			if (flag3)
			{
				Form1.WriteLine(2, this._Name + "   CongKich：" + this.PlayGjList.Count.ToString());
			}
			bool flag4 = this.PlayCw != null;
			if (flag4)
			{
				Form1.WriteLine(2, string.Concat(new string[]
				{
					this._Name,
					"   SpiritBeast：",
					this.PlayCw.Name,
					"主人名：",
					this.PlayCw.ZrName
				}));
			}
		}

		// Token: 0x060008F9 RID: 2297 RVA: 0x000593E0 File Offset: 0x000575E0
		public int ThuDuocKinhNghiem(int player_level)
		{
			int num = this.Rxjh_Exp * World.KinhNghiem_BoiSo;
			bool flag = World.ThoiGian_GioiHan_KinhNghiem != "";
			if (flag)
			{
				string[] array = World.ThoiGian_GioiHan_KinhNghiem.Split(new char[] { 'h' });
				DateTime dateTime = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, int.Parse(array[0]), int.Parse(array[1]), 0);
				bool flag2 = DateTime.Now > dateTime && DateTime.Now < dateTime.AddMinutes((double)World.GioiHan_KinhNghiem_KeoDai) && player_level >= World.GioiHan_KinhNghiem_TuLevel;
				if (flag2)
				{
					num = (int)((double)num * ((double)World.GioiHan_KinhNghiem_TyLe / 100.0));
				}
			}
			bool flag3 = World.BatTat_KenhPK == 0;
			if (flag3)
			{
				num = (int)((double)num * 0.8);
			}
			return num;
		}

		// Token: 0x060008FA RID: 2298 RVA: 0x000594E4 File Offset: 0x000576E4
		public int ThuDuocTien()
		{
			return this.Rxjh_Gold * World.Tien_BoiSo;
		}

		// Token: 0x060008FB RID: 2299 RVA: 0x00059504 File Offset: 0x00057704
		public int ThuDuocLichLuyen()
		{
			int num2;
			try
			{
				int num = this.Rxjh_Exp * World.LichLuyenBoiSo / this.Level / 2;
				num2 = num;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "ThuDuocLichLuyen()错误" + ex.Message);
				num2 = 0;
			}
			return num2;
		}

		// Token: 0x060008FC RID: 2300 RVA: 0x00059564 File Offset: 0x00057764
		public int ThuDuocThangThienLichLuyen()
		{
			int num2;
			try
			{
				int num = (int)((double)this.Rxjh_Exp * World.ThangThien_LichLuyen_BoiSo);
				num2 = num;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "ThuDuocThangThienLichLuyen()   错误" + ex.Message);
				num2 = 0;
			}
			return num2;
		}

		// Token: 0x060008FD RID: 2301 RVA: 0x000595BC File Offset: 0x000577BC
		private void AutomaticMoveEvent(object sender, ElapsedEventArgs e)
		{
			int num = 0;
			bool flag = World.jlMsg == 1;
			if (flag)
			{
				Form1.WriteLine(0, "AutomaticMoveEvent");
			}
			try
			{
				bool flag2 = this.IsNpc != 0 || this.FLD_PID == 15121 || this.FLD_PID == 15122 || this.FLD_PID == 15371 || this.FLD_PID == 16271 || this.FLD_PID == 16270;
				if (flag2)
				{
					this.AutomaticMove.Enabled = false;
				}
				else
				{
					bool flag3 = !this.ContainsKeyInAbnormalState(24);
					if (flag3)
					{
						num = 1;
						bool flag4 = this.PlayList.Count >= 1 && !this.NPCDeath;
						if (flag4)
						{
							num = 2;
							bool flag5 = this.IsNpc != 1 && this.FLD_AT > 0.0;
							if (flag5)
							{
								num = 3;
								this.AutomaticMove.Interval = (double)new Random(DateTime.Now.Millisecond).Next(3000, 15000);
								num = 4;
								bool flag6 = this.FLD_AUTO == 1 && this.GetRangePlayers();
								if (flag6)
								{
									num = 5;
									this.AutomaticMove.Enabled = false;
									num = 6;
									this.AutomaticAttack.Enabled = true;
								}
								else
								{
									bool flag7 = this.FLD_PID != 16431 && this.FLD_PID != 16430 && this.FLD_PID != 16435 && this.FLD_PID != 15121 && this.FLD_PID != 15122 && this.FLD_PID != 15371 && this.FLD_PID != 16271 && this.FLD_PID != 16270;
									if (flag7)
									{
										num = 7;
										this.GuiDi_DiDongSoLieu(this.Rxjh_cs_X, this.Rxjh_cs_Y, (this.FLD_PID != 5) ? 50 : 20, 1);
									}
									else
									{
										num = 8;
										this.AutomaticMove.Enabled = false;
										num = 9;
										this.AutomaticAttack.Enabled = false;
									}
								}
							}
							else
							{
								num = 10;
								this.AutomaticMove.Interval = 20000.0;
								num = 11;
								foreach (Players players in this.PlayList.Values)
								{
									num = 12;
									bool flag8 = players.Client != null;
									if (flag8)
									{
										num = 13;
										bool flag9 = !World.allConnectedChars.ContainsKey(players.Client.WorldId);
										if (flag9)
										{
											num = 14;
											this.tem.Add(players);
										}
									}
									else
									{
										num = 15;
										this.tem.Add(players);
									}
								}
								num = 16;
								foreach (object obj in this.tem)
								{
									num = 17;
									Players players2 = (Players)obj;
									num = 18;
									Form1.WriteLine(2, string.Concat(new string[] { "NPCQuangBaSoLieu 删除卡号人物：[", players2.Userid, "] [", players2.UserName, "]" }));
									num = 19;
									bool flag10 = players2.Client != null;
									if (flag10)
									{
										num = 20;
										players2.Client.Dispose();
										Form1.WriteLine(100, "Disconnected![Mã dis 03]");
										logo.logdis("Disconnected![Mã dis 03]");
									}
									num = 21;
									this.PlayList.Remove(players2.CharacterFullServerID);
								}
								num = 22;
								this.tem.Clear();
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "AutomaticMoveEvent error：" + num.ToString() + " - " + ((ex != null) ? ex.ToString() : null));
			}
		}

		// Token: 0x060008FE RID: 2302 RVA: 0x00059A0C File Offset: 0x00057C0C
		private void TuDongHoiSinhEvent(object sender, ElapsedEventArgs e)
		{
			try
			{
				bool flag = this.IsNpc == 1;
				if (flag)
				{
					this.TuDongHoiSinh.Enabled = false;
				}
				else
				{
					bool flag2 = World.NPC_Action_New != 0;
					if (flag2)
					{
						this.enableNpcMove = true;
					}
					else
					{
						this.AutomaticMove.Enabled = true;
					}
					bool npcdeath = this.NPCDeath;
					if (npcdeath)
					{
						this.DoiMoi_NPC_HoiSinhSoLieu();
					}
				}
			}
			catch (Exception ex)
			{
				bool flag3 = this.TuDongHoiSinh != null;
				if (flag3)
				{
					this.TuDongHoiSinh.Enabled = false;
					this.TuDongHoiSinh.Close();
					this.TuDongHoiSinh.Dispose();
					this.TuDongHoiSinh = null;
				}
				Form1.WriteLine(1, "TuDongHoiSinhEvent1   error：" + ((ex != null) ? ex.ToString() : null));
			}
			finally
			{
				bool flag4 = this.TuDongHoiSinh != null;
				if (flag4)
				{
					this.TuDongHoiSinh.Enabled = false;
					this.TuDongHoiSinh.Close();
					this.TuDongHoiSinh.Dispose();
					this.TuDongHoiSinh = null;
				}
			}
		}

		// Token: 0x060008FF RID: 2303 RVA: 0x00059B34 File Offset: 0x00057D34
		private void AutomaticAttackEvent(object sender, ElapsedEventArgs e)
		{
			try
			{
				bool flag = this.IsNpc != 0 || this.FLD_PID == 15121 || this.FLD_PID == 15122 || this.FLD_PID == 15371 || this.FLD_PID == 16271 || this.FLD_PID == 16270;
				if (flag)
				{
					this.AutomaticAttack.Enabled = false;
				}
				else
				{
					bool flag2 = this.Rxjh_HP >= 0;
					if (flag2)
					{
						bool flag3 = !this.ContainsKeyInAbnormalState(23);
						if (flag3)
						{
							bool flag4 = this.FLD_AT > 0.0;
							if (flag4)
							{
								int num = (int)(this.FLD_AT * 0.8);
								bool flag5 = this.ContainsKeyInAbnormalState(23);
								if (flag5)
								{
									num = (int)((double)num * 1.0 - this.Monster_CamSu_Debuff_TruDamage);
								}
								Random random = new Random(DateTime.Now.Millisecond);
								this.AutomaticAttack.Interval = 2500.0;
								int num2 = random.Next(num - 8, num + 8);
								Players players;
								bool flag6 = this.PlayList.TryGetValue(this.PlayerWid, out players);
								if (flag6)
								{
									bool flag7 = players.NhanVat_HP > 0 && !players.PlayerTuVong;
									if (flag7)
									{
										bool flag8 = World.GiamDoBen_TranBiVH_OnOff != 0 && World.DoVH_GiamDoBen_KhiDanhQuai != 0;
										if (flag8)
										{
											int i = 0;
											while (i < 15)
											{
												ItmeClass itmeID = ItmeClass.GetItmeID(Buffer.ToInt32(players.Item_Wear[i].VatPham_ID, 0));
												bool flag9 = itmeID == null || (itmeID.FLD_RESIDE2 != 1 && itmeID.FLD_RESIDE2 != 2 && itmeID.FLD_RESIDE2 != 5 && itmeID.FLD_RESIDE2 != 6) || itmeID.FLD_NJ <= 0 || players.Item_Wear[i].FLD_FJ_NJ <= 0;
												if (flag9)
												{
													i++;
												}
												else
												{
													players.Item_Wear[i].FLD_FJ_NJ -= World.DoPhongNguPK_RoiDoBen;
													bool flag10 = players.Item_Wear[i].FLD_FJ_NJ < 0;
													if (flag10)
													{
														players.Item_Wear[i].FLD_FJ_NJ = 0;
														break;
													}
													break;
												}
											}
										}
										int num3 = 28;
										bool flag11 = !players.KiemTraDocXaXuatDongTrangThai() && players.Player_Job == 12;
										if (flag11)
										{
											players.TriggerAttributePromotion = 0;
											bool flag12 = players.KhongGiPhaNoi >= (double)RNG.Next(0, 100) && players.KhongGiPhaNoi > 0.0;
											if (flag12)
											{
												players.ShowBigPrint(players.CharacterFullServerID, 1010);
												bool flag13 = !players.AppendStatusList.ContainsKey(700291);
												if (flag13)
												{
													double num4 = QigongOptionClass.Get_HieuUng_Value(291, 0) / 100.0;
													players.TriggerAttributePromotion = 1;
													players.AppendStatusList.Add(700291, new X_Them_Vao_Trang_Thai_Loai(players, 3000, 700291, 0, 0));
													players.StatusEffect(BitConverter.GetBytes(700291), 1, 3000);
													players.ToiCuongHongDiem_ThemVao_PhongNgu = (int)((double)players.YPhuc_LucPhongNgu * num4);
													players.UpdateMartialArtsAndStatus();
												}
											}
										}
										double num5 = (double)(players.FLD_NhanVatCoBan_PhongNguNew + players.TrangBiThemVao_DoiQuai_PhongNgu + players.DuocPham_ThemVao_DoiQuai_CongKich) + players.ThangThien_5_MaHonChiLuc;
										bool flag14 = false;
										bool flag15 = players.FLD_TrangBi_ThemVao_GiamXuongTiLePhanTramCongKich > 0.0;
										if (flag15)
										{
											num2 = (int)((double)num2 * (1.0 - players.FLD_TrangBi_ThemVao_GiamXuongTiLePhanTramCongKich));
										}
										bool flag16 = this.Level >= 60;
										if (flag16)
										{
											switch (RNG.Next(0, 10))
											{
											case 1:
												num3 = 28;
												break;
											case 2:
												num3 = 29;
												break;
											case 4:
												num3 = 29;
												break;
											}
											bool flag17 = num3 == 29;
											if (flag17)
											{
												num2 = (int)((double)num2 * 1.2);
											}
										}
										bool flag18 = players.TrungCapPhuHon_DiTinh != 0 && (double)RNG.Next(1, 79) <= (double)players.TrungCapPhuHon_DiTinh;
										if (flag18)
										{
											players.ShowBigPrint(players.CharacterFullServerID, 405);
										}
										bool flag19 = players.Player_Job == 3 && (double)RNG.Next(0, 100) <= players.THUONG_ChuyenCongViThu && players.THUONG_ChuyenCongViThu > 0.0;
										if (flag19)
										{
											players.ShowBigPrint(players.CharacterFullServerID, 130);
											double num6 = QigongOptionClass.Get_HieuUng_Value(39, 0) / 100.0;
											num5 += (double)players.FLD_CongKich * num6;
										}
										bool flag20 = players.Player_Job == 12 && (double)RNG.Next(0, 100) <= players.TuHao_ChuyenCongViThu && players.TuHao_ChuyenCongViThu > 0.0;
										if (flag20)
										{
											double num7 = QigongOptionClass.Get_HieuUng_Value(289, 0) / 100.0;
											players.ShowBigPrint(players.CharacterFullServerID, 130);
											num5 += (double)players.FLD_CongKich * num7;
										}
										bool flag21 = players.Player_Job == 12 && (double)RNG.Next(0, 100) <= players.TuHao_PhaHuyenCuongPhong && players.TuHao_PhaHuyenCuongPhong > 0.0;
										if (flag21)
										{
											players.Check_SatTinhCuongPhat = true;
										}
										bool flag22 = players.Player_Job == 10;
										if (flag22)
										{
											bool flag23 = (double)RNG.Next(0, 100) <= players.QuyenSu_ChuyenCongViThu && players.QuyenSu_ChuyenCongViThu > 0.0;
											if (flag23)
											{
												double num8 = QigongOptionClass.Get_HieuUng_Value(555, 0) / 100.0;
												players.ShowBigPrint(players.CharacterFullServerID, 130);
												num5 += (double)players.FLD_CongKich * num8;
											}
											QigongOptionClass qigongOption_byPID = QigongOptionClass.GetQigongOption_byPID(10, 554);
											bool flag24 = players.QuyenSu_KimCuongBatHoai > 0.0 && (double)RNG.Next(0, 100) <= qigongOption_byPID.FLD_Bonus1 + players.QuyenSu_KimCuongBatHoai * qigongOption_byPID.FLD_Chiso1;
											if (flag24)
											{
												double num9 = 1.0 - (qigongOption_byPID.FLD_Bonus2 + players.QuyenSu_KimCuongBatHoai * qigongOption_byPID.FLD_Chiso2) / 100.0;
												players.ShowBigPrint(players.CharacterFullServerID, 554);
												num2 = (int)((double)num2 * num9);
												bool flag25 = num2 < 0;
												if (flag25)
												{
													num2 = 0;
												}
											}
											bool flag26 = (double)RNG.Next(0, 100) <= players.ThangThien_5_BatTu_ChiKhu && players.ThangThien_5_BatTu_ChiKhu > 0.0;
											if (flag26)
											{
												players.ShowBigPrint(players.CharacterFullServerID, 1021);
												this.GuiDi_PhanSatThuong_CongKichSoLieu(num2, players.CharacterFullServerID);
												bool flag27 = this.Rxjh_HP > num2;
												if (flag27)
												{
													this.Play_Add(players, num2);
													this.Rxjh_HP -= num2;
												}
												else
												{
													this.Play_Add(players, this.Rxjh_HP);
													this.Rxjh_HP = 0;
												}
												num2 = 0;
											}
										}
										bool flag28 = players.TrungCapPhuHon_HoThe != 0 && RNG.Next(1, 50) <= players.TrungCapPhuHon_HoThe;
										if (flag28)
										{
											players.ShowBigPrint(players.CharacterFullServerID, 406);
											players.NhanVat_MP += num2;
											players.CapNhat_HP_MP_SP();
											num2 = 0;
										}
										int num10 = (((double)num2 <= num5) ? 1 : (num2 - (int)num5));
										bool flag29 = this.FindPlayers(20, players);
										if (flag29)
										{
											bool flag30 = players.TrungCapPhuHon_HonNguyen != 0 && RNG.Next(1, 50) <= players.TrungCapPhuHon_HonNguyen;
											if (flag30)
											{
												players.ShowBigPrint(players.CharacterFullServerID, 407);
												num10 = (int)((double)num10 * 0.5);
											}
											bool flag31 = players.FLD_TrangBi_GiamXuong_MucThuongTon > 0.0;
											if (flag31)
											{
												num10 -= (int)players.FLD_TrangBi_GiamXuong_MucThuongTon;
											}
											int num11 = 0;
											bool flag32 = players.Player_Job == 2;
											if (flag32)
											{
												double num12 = (double)num10;
												bool flag33 = (double)RNG.Next(0, 100) <= players.KIEM_ThangThien_3_KhiCong_HoThan_CuongKhi && players.KIEM_ThangThien_3_KhiCong_HoThan_CuongKhi > 0.0;
												if (flag33)
												{
													players.ShowBigPrint(players.CharacterFullServerID, 25);
													num10 = (int)(num12 * 0.5);
												}
											}
											else
											{
												bool flag34 = players.Player_Job == 6;
												if (flag34)
												{
													bool flag35 = (double)RNG.Next(0, 100) <= players.NINJA_TamHoaTuDinh && players.NINJA_TamHoaTuDinh > 0.0;
													if (flag35)
													{
														players.NINJA_LienTieuDaiDa_SoLuong = (double)num10 * players.NINJA_LienTieuDaiDa;
														num11 = 1;
														num10 = 0;
													}
													bool flag36 = (double)RNG.Next(0, 100) <= players.NINJA_ThangThien_1_KhiCong_DaMaTrienThan && players.NINJA_ThangThien_1_KhiCong_DaMaTrienThan > 0.0;
													if (flag36)
													{
														double num13 = 1.0 - AscQigongOptionClass.Get_HieuUng_Value(370, 0) / 100.0;
														num10 = (int)((double)num10 * num13);
														players.ShowBigPrint(players.CharacterFullServerID, 370);
													}
													bool flag37 = (double)RNG.Next(0, 100) <= players.NINJA_ThangThien_2_KhiCong_ThuanThuyThoiChu && players.NINJA_ThangThien_2_KhiCong_ThuanThuyThoiChu > 0.0;
													if (flag37)
													{
														double num14 = AscQigongOptionClass.Get_HieuUng_Value(371, 0) / 100.0;
														players.AddBlood((int)((double)num10 * num14));
														players.ShowBigPrint(players.CharacterFullServerID, 371);
													}
												}
												else
												{
													bool flag38 = players.Player_Job == 8;
													if (flag38)
													{
														QigongOptionClass qigongOption_byPID2 = QigongOptionClass.GetQigongOption_byPID(8, 255);
														double num15 = qigongOption_byPID2.FLD_Bonus1 + players.HanBaoQuan_TruyCotHapNguyen * qigongOption_byPID2.FLD_Chiso1;
														double num16 = 1.0 - (qigongOption_byPID2.FLD_Bonus2 + players.HanBaoQuan_TruyCotHapNguyen * qigongOption_byPID2.FLD_Chiso2) / 100.0;
														bool flag39 = players.HanBaoQuan_TruyCotHapNguyen > 0.0 && (double)RNG.Next(0, 100) <= num15;
														if (flag39)
														{
															players.ShowBigPrint(players.CharacterFullServerID, 255);
															num10 = (int)((double)num10 * num16);
														}
														bool flag40 = players.HanBaoQuan_ThangThien_1_KhiCong_HanhPhongLongVu > 0.0 && (double)RNG.Next(0, 100) <= players.HanBaoQuan_ThangThien_1_KhiCong_HanhPhongLongVu;
														if (flag40)
														{
															players.Check_ThanhVanHoiPhong_HBQ = true;
														}
													}
													else
													{
														bool flag41 = players.Player_Job == 9;
														if (flag41)
														{
															double num17 = (double)num10;
															bool flag42 = (double)RNG.Next(0, 100) <= players.DamHoaLien_HoThan_CuongKhi && players.DamHoaLien_HoThan_CuongKhi > 0.0;
															if (flag42)
															{
																double num18 = 1.0 - QigongOptionClass.Get_HieuUng_Value(275, 0) / 100.0;
																players.ShowBigPrint(players.CharacterFullServerID, 25);
																num10 = (int)(num17 * num18);
															}
														}
													}
												}
											}
											bool flag43 = num10 <= 1 && num11 == 0;
											if (flag43)
											{
												num10 = RNG.Next(1, 3);
											}
											int num19 = RNG.Next(0, (int)this.Rxjh_Accuracy);
											bool flag44 = num10 > 0 && num19 < players.FLD_NhanVatCoBan_NeTranh;
											if (flag44)
											{
												num10 = 0;
											}
											bool flag45 = players.GMMode != 0;
											if (flag45)
											{
												num10 = 0;
											}
											bool flag46 = players.Player_Job == 8;
											if (flag46)
											{
												try
												{
													QigongOptionClass qigongOption_byPID3 = QigongOptionClass.GetQigongOption_byPID(8, 255);
													double num20 = qigongOption_byPID3.FLD_Bonus1 + players.HanBaoQuan_TruyCotHapNguyen * qigongOption_byPID3.FLD_Chiso1;
													double num21 = 1.0 - (qigongOption_byPID3.FLD_Bonus2 + players.HanBaoQuan_TruyCotHapNguyen * qigongOption_byPID3.FLD_Chiso2) / 100.0;
													bool flag47 = players.HanBaoQuan_TruyCotHapNguyen > 0.0 && (double)RNG.Next(0, 100) <= num20;
													if (flag47)
													{
														players.ShowBigPrint(players.CharacterFullServerID, 255);
														num10 = (int)((double)num10 * num21);
													}
													bool flag48 = players.HanBaoQuan_ThangThien_1_KhiCong_HanhPhongLongVu > 0.0 && (double)RNG.Next(0, 100) <= players.HanBaoQuan_ThangThien_1_KhiCong_HanhPhongLongVu;
													if (flag48)
													{
														players.Check_ThanhVanHoiPhong_HBQ = true;
													}
												}
												catch (Exception ex)
												{
													Form1.WriteLine(1, "AutomaticAttackEvent   HanBaoQuan飞官TruyCotHapNguyen反伤   error：" + ((ex != null) ? ex.ToString() : null));
												}
											}
											int num22 = 0;
											bool flag49 = players.Player_Job == 11 && players.MaiLieuChan_ChuongLucKichHoat > 0.0;
											if (flag49)
											{
												QigongOptionClass qigongOption_byPID4 = QigongOptionClass.GetQigongOption_byPID(11, 650);
												double num23 = (qigongOption_byPID4.FLD_Bonus1 + players.MaiLieuChan_ChuongLucKichHoat * qigongOption_byPID4.FLD_Chiso1) / 100.0;
												num22 = (int)((double)num10 * num23);
												bool flag50 = num22 > players.NhanVat_AP;
												if (flag50)
												{
													num22 = players.NhanVat_AP;
												}
												players.NhanVat_AP -= num22;
											}
											int num24 = num10 - num22;
											this.GuiDi_CongKichSoLieu(num24, num3, players.CharacterFullServerID, num22);
											players.NhanVat_HP -= num24;
											bool flag51 = players.ThanNuTrangThai_BatThuong.ContainsKey(44);
											if (flag51)
											{
												players.ThanNu_DiemVuongBao_SatThuong += num24;
											}
											bool flag52 = players.Player_Job != 1 && players.Player_Job != 7;
											if (flag52)
											{
												bool flag53 = players.Player_Job == 2;
												if (flag53)
												{
													bool flag54 = players.KIEM_ThangThien_3_KhiCong_HoaPhuongLamTrieu > 0.0 && (double)RNG.Next(0, 100) <= players.KIEM_ThangThien_3_KhiCong_HoaPhuongLamTrieu && players.NhanVat_HP <= 0;
													if (flag54)
													{
														players.NhanVat_HP = 10;
														players.ShowBigPrint(players.CharacterFullServerID, 322);
													}
													bool flag55 = (double)num24 <= num5;
													if (flag55)
													{
														bool flag56 = !players.NoKhi;
														if (flag56)
														{
															Players players2 = players;
															int num25 = players2.NhanVat_SP + 1;
															players2.NhanVat_SP = num25;
														}
													}
													else
													{
														bool flag57 = !players.NoKhi;
														if (flag57)
														{
															players.NhanVat_SP += 2;
														}
													}
												}
												else
												{
													bool flag58 = players.Player_Job == 3;
													if (flag58)
													{
														bool flag59 = players.THUONG_CuongThanHangThe != 0.0;
														if (flag59)
														{
															bool flag60 = !players.NoKhi;
															if (flag60)
															{
																players.NhanVat_SP += (int)(3.0 * World.NoKhiPK_HeSo + (double)(players.Player_Level * 2) * (1.0 + players.THUONG_CuongThanHangThe));
															}
														}
														else
														{
															bool flag61 = (double)num24 <= num5;
															if (flag61)
															{
																bool flag62 = !players.NoKhi;
																if (flag62)
																{
																	Players players3 = players;
																	int num26 = players3.NhanVat_SP + 1;
																	players3.NhanVat_SP = num26;
																}
															}
															else
															{
																bool flag63 = !players.NoKhi;
																if (flag63)
																{
																	players.NhanVat_SP += (int)(2.0 * World.NoKhiPK_HeSo);
																}
															}
														}
													}
													else
													{
														bool flag64 = players.Player_Job == 6;
														if (flag64)
														{
															bool flag65 = players.NINJA_KinhKhaChiNo != 0.0;
															if (flag65)
															{
																players.NhanVat_SP += (int)(3.0 * World.NoKhiPK_HeSo + (double)players.Player_Level * 0.5 * players.NINJA_KinhKhaChiNo);
															}
															else
															{
																bool flag66 = (double)num24 <= num5;
																if (flag66)
																{
																	Players players4 = players;
																	int num27 = players4.NhanVat_SP + 1;
																	players4.NhanVat_SP = num27;
																}
																else
																{
																	players.NhanVat_SP += (int)(2.0 * World.NoKhiPK_HeSo);
																}
															}
														}
														else
														{
															bool flag67 = players.Player_Job == 8;
															if (flag67)
															{
																bool flag68 = (double)num24 <= num5;
																if (flag68)
																{
																	bool flag69 = !players.NoKhi;
																	if (flag69)
																	{
																		Players players5 = players;
																		int num28 = players5.NhanVat_SP + 1;
																		players5.NhanVat_SP = num28;
																	}
																}
																else
																{
																	bool flag70 = !players.NoKhi;
																	if (flag70)
																	{
																		players.NhanVat_SP += (int)(2.0 * World.NoKhiPK_HeSo);
																	}
																}
															}
															else
															{
																bool flag71 = players.Player_Job == 9;
																if (flag71)
																{
																	bool flag72 = players.DamHoaLien_ThangThien_3_KhiCong_HoaPhuongLamTrieu > 0.0 && (double)RNG.Next(0, 100) <= players.DamHoaLien_ThangThien_3_KhiCong_HoaPhuongLamTrieu && players.NhanVat_HP <= 0;
																	if (flag72)
																	{
																		players.NhanVat_HP = 10;
																		players.ShowBigPrint(players.CharacterFullServerID, 322);
																	}
																	bool flag73 = (double)num24 <= num5;
																	if (flag73)
																	{
																		bool flag74 = !players.NoKhi;
																		if (flag74)
																		{
																			Players players6 = players;
																			int num29 = players6.NhanVat_SP + 1;
																			players6.NhanVat_SP = num29;
																		}
																	}
																	else
																	{
																		bool flag75 = !players.NoKhi;
																		if (flag75)
																		{
																			players.NhanVat_SP += (int)(2.0 * World.NoKhiPK_HeSo);
																		}
																	}
																}
																else
																{
																	bool flag76 = players.Player_Job == 10;
																	if (flag76)
																	{
																		bool flag77 = players.QuyenSu_CuongThanHangThe != 0.0;
																		if (flag77)
																		{
																			bool flag78 = !players.NoKhi;
																			if (flag78)
																			{
																				players.NhanVat_SP += (int)(3.0 * World.NoKhiPK_HeSo + (double)(players.Player_Level * 2) * (1.0 + players.QuyenSu_CuongThanHangThe));
																			}
																		}
																		else
																		{
																			bool flag79 = (double)num24 <= num5;
																			if (flag79)
																			{
																				bool flag80 = !players.NoKhi;
																				if (flag80)
																				{
																					Players players7 = players;
																					int num30 = players7.NhanVat_SP + 1;
																					players7.NhanVat_SP = num30;
																				}
																			}
																			else
																			{
																				bool flag81 = !players.NoKhi;
																				if (flag81)
																				{
																					players.NhanVat_SP += (int)(2.0 * World.NoKhiPK_HeSo);
																				}
																			}
																		}
																	}
																	else
																	{
																		bool flag82 = players.Player_Job == 11;
																		if (flag82)
																		{
																			bool flag83 = (double)num24 <= num5;
																			if (flag83)
																			{
																				bool flag84 = !players.NoKhi;
																				if (flag84)
																				{
																					Players players8 = players;
																					int num31 = players8.NhanVat_SP + 1;
																					players8.NhanVat_SP = num31;
																				}
																			}
																			else
																			{
																				bool flag85 = !players.NoKhi;
																				if (flag85)
																				{
																					players.NhanVat_SP += (int)(2.0 * World.NoKhiPK_HeSo);
																				}
																			}
																			bool flag86 = players.MaiLieuChan_ChuongLucKhoiPhuc > 0.0 && players.NhanVat_AP * 2 < players.CharacterMax_AP && (double)RNG.Next(0, 100) <= players.MaiLieuChan_ChuongLucKhoiPhuc;
																			if (flag86)
																			{
																				double num32 = QigongOptionClass.Get_HieuUng_Value(659, 0) / 100.0;
																				players.NhanVat_AP = (int)((double)players.CharacterMax_AP * num32);
																				players.ShowBigPrint(players.CharacterFullServerID, 801);
																			}
																			int num33 = (int)QigongOptionClass.Get_HieuUng_Value(661, 0);
																			bool flag87 = players.MaiLieuChan_PhanNoBaoPhat > 0.0 && RNG.Next(0, 100) <= num33 && players.NoKhi_Point < 3;
																			if (flag87)
																			{
																				players.NoKhi_Point++;
																			}
																		}
																		else
																		{
																			bool flag88 = (double)num24 <= num5;
																			if (flag88)
																			{
																				bool flag89 = !players.NoKhi;
																				if (flag89)
																				{
																					Players players9 = players;
																					int num34 = players9.NhanVat_SP + 1;
																					players9.NhanVat_SP = num34;
																				}
																			}
																			else
																			{
																				bool flag90 = !players.NoKhi;
																				if (flag90)
																				{
																					players.NhanVat_SP += (int)(2.0 * World.NoKhiPK_HeSo);
																				}
																			}
																		}
																	}
																}
															}
														}
													}
												}
											}
											else
											{
												bool flag91 = (double)num24 <= num5;
												if (flag91)
												{
													bool flag92 = !players.NoKhi;
													if (flag92)
													{
														Players players10 = players;
														int num35 = players10.NhanVat_SP + 1;
														players10.NhanVat_SP = num35;
													}
												}
												else
												{
													bool flag93 = !players.NoKhi;
													if (flag93)
													{
														players.NhanVat_SP += (int)(2.0 * World.NoKhiPK_HeSo);
													}
												}
												try
												{
													double num36 = ((players.Player_Job != 1) ? players.CAMSU_ThangThien_2_KhiCong_TamDamAnhNguyet_Monster : (players.QuaiVat_PhanSatThuong_TiLe + 10.0));
													bool flag94 = (double)RNG.Next(0, 100) <= num36 && num36 > 0.0 && num24 > 0;
													if (flag94)
													{
														bool flag95 = players.Player_Job == 7;
														if (flag95)
														{
															players.ShowBigPrint(players.CharacterFullServerID, 391);
															players.CamSu_KCTT2_TangXacSuat_SatThanAmCong = AscQigongOptionClass.Get_HieuUng_Value(391, 0) / 100.0;
														}
														int num37 = 0;
														bool flag96 = (players.Player_Job == 1 || players.Player_Job == 8) && players.QuaiVat_PhanSatThuong_TiLe > 0.0 && (double)random.Next(0, 100) <= players.QuaiVat_PhanSatThuong_TiLe + players.DAO_ThangThien_2_KhiCong_CungDoMatLo;
														if (flag96)
														{
															bool flag97 = (players.Player_Job == 1 || players.Player_Job == 8) && players.DAO_ThangThien_2_KhiCong_CungDoMatLo > 0.0 && (double)random.Next(0, 100) <= players.DAO_ThangThien_2_KhiCong_CungDoMatLo;
															if (flag97)
															{
																players.ShowBigPrint(players.CharacterFullServerID, 19);
																double num38 = QigongOptionClass.Get_HieuUng_Value(15, 0) / 100.0;
																double num39 = AscQigongOptionClass.Get_HieuUng_Value(311, 0);
																this.GuiDi_PhanSatThuong_CongKichSoLieu((int)((double)num24 * num38 * (1.0 + num39 / 100.0)), players.CharacterFullServerID);
																num37 = 1;
															}
															else
															{
																double num40 = QigongOptionClass.Get_HieuUng_Value(15, 0) / 100.0;
																this.GuiDi_PhanSatThuong_CongKichSoLieu((int)((double)num24 * num40), players.CharacterFullServerID);
															}
														}
														else
														{
															this.GuiDi_PhanSatThuong_CongKichSoLieu(num24, players.CharacterFullServerID);
														}
														bool flag98 = num24 <= 0;
														if (flag98)
														{
															num24 = 1;
														}
														bool flag99 = num37 == 1;
														if (flag99)
														{
															bool flag100 = this.Rxjh_HP > num24 * 2;
															if (flag100)
															{
																this.Play_Add(players, num24 * 2);
																this.Rxjh_HP -= num24 * 2;
															}
															else
															{
																this.Play_Add(players, this.Rxjh_HP);
																this.Rxjh_HP = 0;
															}
														}
														else
														{
															bool flag101 = this.Rxjh_HP > num24;
															if (flag101)
															{
																this.Play_Add(players, num24);
																this.Rxjh_HP -= num24;
															}
															else
															{
																this.Play_Add(players, this.Rxjh_HP);
																this.Rxjh_HP = 0;
															}
														}
														bool flag102 = this.Rxjh_HP <= 0 && !this.NPCDeath;
														if (flag102)
														{
															flag14 = true;
															double num41 = (double)this.ThuDuocTien();
															double num42 = (double)this.ThuDuocKinhNghiem(players.Player_Level);
															double num43 = (double)this.ThuDuocLichLuyen();
															bool flag103 = players.TrungCapPhuHon_KyDuyen != 0 && RNG.Next(1, 100) <= players.TrungCapPhuHon_KyDuyen;
															if (flag103)
															{
																num42 *= 2.0;
																players.ShowBigPrint(players.CharacterFullServerID, 403);
															}
															players.PhanPhoiKinhNghiemLichLuyenTienTai(this, num42, num43, num41, 0.0, players.Auto_Offline);
														}
													}
												}
												catch (Exception ex2)
												{
													Form1.WriteLine(1, "AutomaticAttackEvent    Nhạc công /Dao Khách phản tổn thương    error：" + ((ex2 != null) ? ex2.ToString() : null));
												}
											}
											bool flag104 = players.FLD_TrangBi_ThemVao_Phan_NoKhi > 0 && !players.NoKhi;
											if (flag104)
											{
												players.NhanVat_SP += players.FLD_TrangBi_ThemVao_Phan_NoKhi;
											}
											bool flag105 = players.FLD_TrangBi_ThemVao_TrungDocXacSuatTiLePhanTram > 0.0 && (double)RNG.Next(1, 100) <= players.FLD_TrangBi_ThemVao_TrungDocXacSuatTiLePhanTram && !this.ContainsKeyInAbnormalState(3);
											if (flag105)
											{
												this.TrangThai_BatThuong.Add(3, new X_Di_Thuong_Trang_Thai_Loai(this, this.PlayerWid, 60000, 3, 0.0));
											}
											bool flag106 = players.NhanVat_HP <= 0;
											if (flag106)
											{
												bool flag107 = World.ChetCoMatKinhNghiemKhong == 1 && players.NhanVatToaDo_BanDo != 801 && players.Player_Level >= 65;
												if (flag107)
												{
													long num44 = ((long)World.lever[players.Player_Level + 1] - (long)World.lever[players.Player_Level]) / 1000L;
													bool flag108 = players.PublicDrugs != null;
													if (flag108)
													{
														bool flag109 = players.KiemTra_Phu() || players.KiemTra_Phu2();
														if (flag109)
														{
														}
													}
													else
													{
														int num45 = RNG.Next(1, 100);
														num44 = ((num45 < 1 || num45 > 10) ? ((num45 < 11 || num45 > 20) ? ((num45 < 21 || num45 > 30) ? ((num45 < 31 || num45 > 40) ? ((num45 < 41 || num45 > 50) ? ((num45 < 51 || num45 > 60) ? ((num45 < 61 || num45 > 70) ? ((num45 < 71 || num45 > 80) ? ((num45 < 81 || num45 > 90) ? (num44 * 10L) : (num44 * 9L)) : (num44 * 8L)) : (num44 * 7L)) : (num44 * 6L)) : (num44 * 5L)) : (num44 * 4L)) : (num44 * 3L)) : (num44 * 2L)) : num44);
													}
													bool flag110 = players.FLD_TrangBi_ThemVao_TuVong_TonThat_KinhNghiem_GiamBot > 0.0;
													if (flag110)
													{
														num44 = (long)((double)num44 * (1.0 - players.FLD_TrangBi_ThemVao_TuVong_TonThat_KinhNghiem_GiamBot));
														bool flag111 = num44 < 0L;
														if (flag111)
														{
															num44 = 0L;
														}
													}
													for (int j = 0; j < 15; j++)
													{
														bool flag112 = Buffer.ToInt32(players.Item_Wear[j].VatPham_ID, 0) == 700004;
														if (flag112)
														{
															num44 = 0L;
															players.Item_Wear[j].VatPham_byte = new byte[World.KichThuoc_Cua1VatPham_TrongDatabase];
															players.KhoiTaoChungToiDa_TrangBiVatPham();
															break;
														}
													}
													bool flag113 = players.GetAddState(1008000160) || players.GetAddState(1008000159);
													if (flag113)
													{
														num44 = 0L;
													}
													players.CharacterExperience -= num44;
													players.TinhToan_NhanVatCoBan_DuLieu3();
													players.UpdateKinhNghiemVaTraiNghiem();
												}
												this.AutomaticAttack.Enabled = false;
												this.AutomaticMove.Enabled = true;
												this.Rxjh_X = this.Rxjh_cs_X;
												this.Rxjh_Y = this.Rxjh_cs_Y;
												this.Rxjh_Z = this.Rxjh_cs_Z;
												this.GuiDi_DiDongSoLieu(this.Rxjh_cs_X, this.Rxjh_cs_Y, 50, 1);
												players.NhanVat_HP = 0;
												players.Death(null);
												this.PlayCw = null;
												this.Play_null();
											}
											bool flag114 = flag14;
											if (flag114)
											{
												this.GuiDiTuVongSoLieu(players.CharacterFullServerID);
											}
											players.CapNhat_HP_MP_SP();
										}
										else
										{
											bool flag115 = this.FindPlayers(100, players);
											if (flag115)
											{
												this.GuiDi_DiDongSoLieu(players.NhanVatToaDo_X, players.NhanVatToaDo_Y, 10, 2);
											}
											else
											{
												this.PlayCw = null;
												this.Play_null();
												this.AutomaticAttack.Enabled = false;
												this.AutomaticMove.Enabled = true;
												this.Rxjh_X = this.Rxjh_cs_X;
												this.Rxjh_Y = this.Rxjh_cs_Y;
												this.Rxjh_Z = this.Rxjh_cs_Z;
												this.GuiDi_DiDongSoLieu(this.Rxjh_cs_X, this.Rxjh_cs_Y, 50, 1);
											}
										}
									}
									else
									{
										bool flag116 = players.AutomaticAttack != null;
										if (flag116)
										{
											players.AutomaticAttack.Enabled = false;
											players.AutomaticAttack.Close();
											players.AutomaticAttack.Dispose();
											players.AutomaticAttack = null;
										}
										bool flag117 = players.AutomaticRecovery != null;
										if (flag117)
										{
											players.AutomaticRecovery.Enabled = false;
											players.AutomaticRecovery.Close();
											players.AutomaticRecovery.Dispose();
											players.AutomaticRecovery = null;
										}
										bool flag118 = players.InvincibleTimeCounter != null;
										if (flag118)
										{
											players.InvincibleTimeCounter.Enabled = false;
											players.InvincibleTimeCounter.Close();
											players.InvincibleTimeCounter.Dispose();
										}
										this.PlayCw = null;
										this.Play_null();
										this.AutomaticAttack.Enabled = false;
										this.AutomaticMove.Enabled = true;
										this.Rxjh_X = this.Rxjh_cs_X;
										this.Rxjh_Y = this.Rxjh_cs_Y;
										this.Rxjh_Z = this.Rxjh_cs_Z;
										this.GuiDi_DiDongSoLieu(this.Rxjh_cs_X, this.Rxjh_cs_Y, 50, 1);
									}
								}
								else
								{
									this.PlayCw = null;
									this.Play_null();
									this.AutomaticAttack.Enabled = false;
									this.AutomaticMove.Enabled = true;
									this.Rxjh_X = this.Rxjh_cs_X;
									this.Rxjh_Y = this.Rxjh_cs_Y;
									this.Rxjh_Z = this.Rxjh_cs_Z;
									this.GuiDi_DiDongSoLieu(this.Rxjh_cs_X, this.Rxjh_cs_Y, 50, 1);
								}
							}
						}
					}
				}
			}
			catch (Exception)
			{
				this.PlayCw = null;
				this.Play_null();
				this.AutomaticAttack.Enabled = false;
				this.AutomaticMove.Enabled = true;
				this.Rxjh_X = this.Rxjh_cs_X;
				this.Rxjh_Y = this.Rxjh_cs_Y;
				this.Rxjh_Z = this.Rxjh_cs_Z;
				this.GuiDi_DiDongSoLieu(this.Rxjh_cs_X, this.Rxjh_cs_Y, 50, 1);
			}
		}

		// Token: 0x06000900 RID: 2304 RVA: 0x0005BA2C File Offset: 0x00059C2C
		public void NPC_Attack()
		{
			try
			{
				this.timeNpcAttack = DateTime.Now;
				bool flag = this.IsNpc != 0 || this.FLD_PID == 15121 || this.FLD_PID == 15122 || this.FLD_PID == 15371 || this.FLD_PID == 16271 || this.FLD_PID == 16270;
				if (flag)
				{
					this.enableNpcAttack = false;
				}
				else
				{
					bool flag2 = this.Rxjh_HP < 0;
					if (flag2)
					{
						this.enableNpcAttack = false;
					}
					else
					{
						bool flag3 = !this.ContainsKeyInAbnormalState(23);
						if (flag3)
						{
							bool flag4 = World.Range_Quai_TruyDuoi < (int)Math.Sqrt((double)((this.Rxjh_X - this.Rxjh_cs_X) * (this.Rxjh_X - this.Rxjh_cs_X) + (this.Rxjh_Y - this.Rxjh_cs_Y) * (this.Rxjh_Y - this.Rxjh_cs_Y)));
							if (flag4)
							{
								this.Play_null();
								this.enableNpcAttack = false;
								this.enableNpcMove = true;
								this.GuiDi_DiDongSoLieu_New(this.Rxjh_cs_X, this.Rxjh_cs_Y, 100, 2, this.Rxjh_X, this.Rxjh_Y);
								this.Rxjh_X = this.Rxjh_cs_X;
								this.Rxjh_Y = this.Rxjh_cs_Y;
								this.Rxjh_Z = this.Rxjh_cs_Z;
								this.Rxjh_HP = this.Max_Rxjh_HP;
							}
							else
							{
								bool flag5 = this.FLD_AT > 0.0;
								if (flag5)
								{
									int num = (int)(this.FLD_AT * 0.8);
									bool flag6 = this.ContainsKeyInAbnormalState(23);
									if (flag6)
									{
										num = (int)((double)num * 1.0 - this.Monster_CamSu_Debuff_TruDamage);
									}
									Random random = new Random(DateTime.Now.Millisecond);
									this.delayNpcAttack = 2500;
									int num2 = random.Next(num - 8, num + 8);
									Players players;
									bool flag7 = this.PlayList.TryGetValue(this.PlayerWid, out players);
									if (flag7)
									{
										bool flag8 = players.NhanVat_HP > 0 && !players.PlayerTuVong;
										if (flag8)
										{
											int num3 = 28;
											bool flag9 = !players.KiemTraDocXaXuatDongTrangThai() && players.Player_Job == 12;
											if (flag9)
											{
												players.TriggerAttributePromotion = 0;
												bool flag10 = players.KhongGiPhaNoi >= (double)RNG.Next(0, 100) && players.KhongGiPhaNoi > 0.0;
												if (flag10)
												{
													players.ShowBigPrint(players.CharacterFullServerID, 1010);
													bool flag11 = !players.AppendStatusList.ContainsKey(700291);
													if (flag11)
													{
														double num4 = QigongOptionClass.Get_HieuUng_Value(291, 0) / 100.0;
														players.TriggerAttributePromotion = 1;
														players.AppendStatusList.Add(700291, new X_Them_Vao_Trang_Thai_Loai(players, 3000, 700291, 0, 0));
														players.StatusEffect(BitConverter.GetBytes(700291), 1, 3000);
														players.ToiCuongHongDiem_ThemVao_PhongNgu = (int)((double)players.YPhuc_LucPhongNgu * num4);
														players.UpdateMartialArtsAndStatus();
													}
												}
											}
											double num5 = (double)(players.FLD_NhanVatCoBan_PhongNguNew + players.TrangBiThemVao_DoiQuai_PhongNgu + players.DuocPham_ThemVao_DoiQuai_CongKich) + players.ThangThien_5_MaHonChiLuc;
											bool flag12 = false;
											bool flag13 = players.FLD_TrangBi_ThemVao_GiamXuongTiLePhanTramCongKich > 0.0;
											if (flag13)
											{
												num2 = (int)((double)num2 * (1.0 - players.FLD_TrangBi_ThemVao_GiamXuongTiLePhanTramCongKich));
											}
											bool flag14 = this.Level >= 60;
											if (flag14)
											{
												switch (RNG.Next(0, 10))
												{
												case 1:
													num3 = 28;
													break;
												case 2:
													num3 = 29;
													break;
												case 4:
													num3 = 29;
													break;
												}
												bool flag15 = num3 == 29;
												if (flag15)
												{
													num2 = (int)((double)num2 * 1.2);
												}
											}
											bool flag16 = players.TrungCapPhuHon_DiTinh != 0 && (double)RNG.Next(1, 79) <= (double)players.TrungCapPhuHon_DiTinh;
											if (flag16)
											{
												players.ShowBigPrint(players.CharacterFullServerID, 405);
											}
											bool flag17 = players.Player_Job == 3 && (double)RNG.Next(0, 100) <= players.THUONG_ChuyenCongViThu && players.THUONG_ChuyenCongViThu > 0.0;
											if (flag17)
											{
												players.ShowBigPrint(players.CharacterFullServerID, 130);
												double num6 = QigongOptionClass.Get_HieuUng_Value(39, 0) / 100.0;
												num5 += (double)players.FLD_CongKich * num6;
											}
											bool flag18 = players.Player_Job == 12 && (double)RNG.Next(0, 100) <= players.TuHao_ChuyenCongViThu && players.TuHao_ChuyenCongViThu > 0.0;
											if (flag18)
											{
												double num7 = QigongOptionClass.Get_HieuUng_Value(289, 0) / 100.0;
												players.ShowBigPrint(players.CharacterFullServerID, 130);
												num5 += (double)players.FLD_CongKich * num7;
											}
											bool flag19 = players.Player_Job == 12 && (double)RNG.Next(0, 100) <= players.TuHao_PhaHuyenCuongPhong && players.TuHao_PhaHuyenCuongPhong > 0.0;
											if (flag19)
											{
												players.Check_SatTinhCuongPhat = true;
											}
											bool flag20 = players.Player_Job == 10;
											if (flag20)
											{
												bool flag21 = (double)RNG.Next(0, 100) <= players.QuyenSu_ChuyenCongViThu && players.QuyenSu_ChuyenCongViThu > 0.0;
												if (flag21)
												{
													double num8 = QigongOptionClass.Get_HieuUng_Value(555, 0) / 100.0;
													players.ShowBigPrint(players.CharacterFullServerID, 130);
													num5 += (double)players.FLD_CongKich * num8;
												}
												QigongOptionClass qigongOption_byPID = QigongOptionClass.GetQigongOption_byPID(10, 554);
												bool flag22 = players.QuyenSu_KimCuongBatHoai > 0.0 && (double)RNG.Next(0, 100) <= qigongOption_byPID.FLD_Bonus1 + players.QuyenSu_KimCuongBatHoai * qigongOption_byPID.FLD_Chiso1;
												if (flag22)
												{
													double num9 = 1.0 - (qigongOption_byPID.FLD_Bonus2 + players.QuyenSu_KimCuongBatHoai * qigongOption_byPID.FLD_Chiso2) / 100.0;
													players.ShowBigPrint(players.CharacterFullServerID, 554);
													num2 = (int)((double)num2 * num9);
													bool flag23 = num2 < 0;
													if (flag23)
													{
														num2 = 0;
													}
												}
												bool flag24 = (double)RNG.Next(0, 100) <= players.ThangThien_5_BatTu_ChiKhu && players.ThangThien_5_BatTu_ChiKhu > 0.0;
												if (flag24)
												{
													players.ShowBigPrint(players.CharacterFullServerID, 1021);
													this.GuiDi_PhanSatThuong_CongKichSoLieu(num2, players.CharacterFullServerID);
													bool flag25 = this.Rxjh_HP > num2;
													if (flag25)
													{
														this.Play_Add(players, num2);
														this.Rxjh_HP -= num2;
													}
													else
													{
														this.Play_Add(players, this.Rxjh_HP);
														this.Rxjh_HP = 0;
													}
													num2 = 0;
												}
											}
											bool flag26 = players.TrungCapPhuHon_HoThe != 0 && RNG.Next(1, 50) <= players.TrungCapPhuHon_HoThe;
											if (flag26)
											{
												players.ShowBigPrint(players.CharacterFullServerID, 406);
												players.NhanVat_MP += num2;
												players.CapNhat_HP_MP_SP();
												num2 = 0;
											}
											int num10 = (((double)num2 <= num5) ? 1 : (num2 - (int)num5));
											bool flag27 = this.FindPlayers(20, players);
											if (flag27)
											{
												bool flag28 = players.TrungCapPhuHon_HonNguyen != 0 && RNG.Next(1, 50) <= players.TrungCapPhuHon_HonNguyen;
												if (flag28)
												{
													players.ShowBigPrint(players.CharacterFullServerID, 407);
													num10 = (int)((double)num10 * 0.5);
												}
												bool flag29 = players.FLD_TrangBi_GiamXuong_MucThuongTon > 0.0;
												if (flag29)
												{
													num10 -= (int)players.FLD_TrangBi_GiamXuong_MucThuongTon;
												}
												int num11 = 0;
												bool flag30 = players.Player_Job == 2;
												if (flag30)
												{
													double num12 = (double)num10;
													bool flag31 = (double)RNG.Next(0, 100) <= players.KIEM_ThangThien_3_KhiCong_HoThan_CuongKhi && players.KIEM_ThangThien_3_KhiCong_HoThan_CuongKhi > 0.0;
													if (flag31)
													{
														players.ShowBigPrint(players.CharacterFullServerID, 25);
														num10 = (int)(num12 * 0.5);
													}
												}
												else
												{
													bool flag32 = players.Player_Job == 6;
													if (flag32)
													{
														bool flag33 = (double)RNG.Next(0, 100) <= players.NINJA_TamHoaTuDinh && players.NINJA_TamHoaTuDinh > 0.0;
														if (flag33)
														{
															players.NINJA_LienTieuDaiDa_SoLuong = (double)num10 * players.NINJA_LienTieuDaiDa;
															num10 = 0;
															num11 = 1;
														}
														bool flag34 = (double)RNG.Next(0, 100) <= players.NINJA_ThangThien_1_KhiCong_DaMaTrienThan && players.NINJA_ThangThien_1_KhiCong_DaMaTrienThan > 0.0;
														if (flag34)
														{
															double num13 = 1.0 - AscQigongOptionClass.Get_HieuUng_Value(370, 0) / 100.0;
															num10 = (int)((double)num10 * num13);
															players.ShowBigPrint(players.CharacterFullServerID, 370);
														}
														bool flag35 = (double)RNG.Next(0, 100) <= players.NINJA_ThangThien_2_KhiCong_ThuanThuyThoiChu && players.NINJA_ThangThien_2_KhiCong_ThuanThuyThoiChu > 0.0;
														if (flag35)
														{
															double num14 = AscQigongOptionClass.Get_HieuUng_Value(371, 0) / 100.0;
															players.AddBlood((int)((double)num10 * num14));
															players.ShowBigPrint(players.CharacterFullServerID, 371);
														}
													}
													else
													{
														bool flag36 = players.Player_Job == 8;
														if (flag36)
														{
															QigongOptionClass qigongOption_byPID2 = QigongOptionClass.GetQigongOption_byPID(8, 255);
															double num15 = qigongOption_byPID2.FLD_Bonus1 + players.HanBaoQuan_TruyCotHapNguyen * qigongOption_byPID2.FLD_Chiso1;
															double num16 = 1.0 - (qigongOption_byPID2.FLD_Bonus2 + players.HanBaoQuan_TruyCotHapNguyen * qigongOption_byPID2.FLD_Chiso2) / 100.0;
															bool flag37 = players.HanBaoQuan_TruyCotHapNguyen > 0.0 && (double)RNG.Next(0, 100) <= num15;
															if (flag37)
															{
																players.ShowBigPrint(players.CharacterFullServerID, 255);
																num10 = (int)((double)num10 * num16);
															}
															bool flag38 = players.HanBaoQuan_ThangThien_1_KhiCong_HanhPhongLongVu > 0.0 && (double)RNG.Next(0, 100) <= players.HanBaoQuan_ThangThien_1_KhiCong_HanhPhongLongVu;
															if (flag38)
															{
																players.Check_ThanhVanHoiPhong_HBQ = true;
															}
														}
														else
														{
															bool flag39 = players.Player_Job == 9;
															if (flag39)
															{
																double num17 = (double)num10;
																bool flag40 = (double)RNG.Next(0, 100) <= players.DamHoaLien_HoThan_CuongKhi && players.DamHoaLien_HoThan_CuongKhi > 0.0;
																if (flag40)
																{
																	double num18 = 1.0 - QigongOptionClass.Get_HieuUng_Value(275, 0) / 100.0;
																	players.ShowBigPrint(players.CharacterFullServerID, 25);
																	num10 = (int)(num17 * num18);
																}
															}
														}
													}
												}
												bool flag41 = num10 <= 1 && num11 == 0;
												if (flag41)
												{
													num10 = RNG.Next(1, 3);
												}
												int num19 = RNG.Next(0, (int)this.Rxjh_Accuracy);
												bool flag42 = num10 > 0 && num19 < players.FLD_NhanVatCoBan_NeTranh;
												if (flag42)
												{
													num10 = 0;
												}
												bool flag43 = players.GMMode != 0;
												if (flag43)
												{
													num10 = 0;
												}
												bool flag44 = players.Player_Job == 8;
												if (flag44)
												{
													try
													{
														QigongOptionClass qigongOption_byPID3 = QigongOptionClass.GetQigongOption_byPID(8, 255);
														double num20 = qigongOption_byPID3.FLD_Bonus1 + players.HanBaoQuan_TruyCotHapNguyen * qigongOption_byPID3.FLD_Chiso1;
														double num21 = 1.0 - (qigongOption_byPID3.FLD_Bonus2 + players.HanBaoQuan_TruyCotHapNguyen * qigongOption_byPID3.FLD_Chiso2) / 100.0;
														bool flag45 = players.HanBaoQuan_TruyCotHapNguyen > 0.0 && (double)RNG.Next(0, 100) <= num20;
														if (flag45)
														{
															players.ShowBigPrint(players.CharacterFullServerID, 255);
															num10 = (int)((double)num10 * num21);
														}
														bool flag46 = players.HanBaoQuan_ThangThien_1_KhiCong_HanhPhongLongVu > 0.0 && (double)RNG.Next(0, 100) <= players.HanBaoQuan_ThangThien_1_KhiCong_HanhPhongLongVu;
														if (flag46)
														{
															players.Check_ThanhVanHoiPhong_HBQ = true;
														}
													}
													catch (Exception ex)
													{
														Form1.WriteLine(1, "AutomaticAttackEvent   HanBaoQuan飞官TruyCotHapNguyen反伤   error：" + ((ex != null) ? ex.ToString() : null));
													}
												}
												int num22 = 0;
												bool flag47 = players.Player_Job == 11 && players.MaiLieuChan_ChuongLucKichHoat > 0.0;
												if (flag47)
												{
													QigongOptionClass qigongOption_byPID4 = QigongOptionClass.GetQigongOption_byPID(11, 650);
													double num23 = (qigongOption_byPID4.FLD_Bonus1 + players.MaiLieuChan_ChuongLucKichHoat * qigongOption_byPID4.FLD_Chiso1) / 100.0;
													num22 = (int)((double)num10 * num23);
													bool flag48 = num22 > players.NhanVat_AP;
													if (flag48)
													{
														num22 = players.NhanVat_AP;
													}
													players.NhanVat_AP -= num22;
												}
												int num24 = num10 - num22;
												this.GuiDi_CongKichSoLieu(num24, num3, players.CharacterFullServerID, num22);
												players.NhanVat_HP -= num24;
												bool flag49 = players.ThanNuTrangThai_BatThuong.ContainsKey(44);
												if (flag49)
												{
													players.ThanNu_DiemVuongBao_SatThuong += num24;
												}
												bool flag50 = players.Player_Job != 1 && players.Player_Job != 7;
												if (flag50)
												{
													bool flag51 = players.Player_Job == 2;
													if (flag51)
													{
														bool flag52 = players.KIEM_ThangThien_3_KhiCong_HoaPhuongLamTrieu > 0.0 && (double)RNG.Next(0, 100) <= players.KIEM_ThangThien_3_KhiCong_HoaPhuongLamTrieu && players.NhanVat_HP <= 0;
														if (flag52)
														{
															players.NhanVat_HP = 10;
															players.ShowBigPrint(players.CharacterFullServerID, 322);
														}
														bool flag53 = (double)num24 <= num5;
														if (flag53)
														{
															bool flag54 = !players.NoKhi;
															if (flag54)
															{
																Players players2 = players;
																int num25 = players2.NhanVat_SP + 1;
																players2.NhanVat_SP = num25;
															}
														}
														else
														{
															bool flag55 = !players.NoKhi;
															if (flag55)
															{
																players.NhanVat_SP += 2;
															}
														}
													}
													else
													{
														bool flag56 = players.Player_Job == 3;
														if (flag56)
														{
															bool flag57 = players.THUONG_CuongThanHangThe != 0.0;
															if (flag57)
															{
																bool flag58 = !players.NoKhi;
																if (flag58)
																{
																	players.NhanVat_SP += (int)(3.0 * World.NoKhiPK_HeSo + (double)(players.Player_Level * 2) * (1.0 + players.THUONG_CuongThanHangThe));
																}
															}
															else
															{
																bool flag59 = (double)num24 <= num5;
																if (flag59)
																{
																	bool flag60 = !players.NoKhi;
																	if (flag60)
																	{
																		Players players3 = players;
																		int num26 = players3.NhanVat_SP + 1;
																		players3.NhanVat_SP = num26;
																	}
																}
																else
																{
																	bool flag61 = !players.NoKhi;
																	if (flag61)
																	{
																		players.NhanVat_SP += (int)(2.0 * World.NoKhiPK_HeSo);
																	}
																}
															}
														}
														else
														{
															bool flag62 = players.Player_Job == 6;
															if (flag62)
															{
																bool flag63 = players.NINJA_KinhKhaChiNo != 0.0;
																if (flag63)
																{
																	players.NhanVat_SP += (int)(3.0 * World.NoKhiPK_HeSo + (double)players.Player_Level * 0.5 * players.NINJA_KinhKhaChiNo);
																}
																else
																{
																	bool flag64 = (double)num24 <= num5;
																	if (flag64)
																	{
																		Players players4 = players;
																		int num27 = players4.NhanVat_SP + 1;
																		players4.NhanVat_SP = num27;
																	}
																	else
																	{
																		players.NhanVat_SP += (int)(2.0 * World.NoKhiPK_HeSo);
																	}
																}
															}
															else
															{
																bool flag65 = players.Player_Job == 8;
																if (flag65)
																{
																	bool flag66 = (double)num24 <= num5;
																	if (flag66)
																	{
																		bool flag67 = !players.NoKhi;
																		if (flag67)
																		{
																			Players players5 = players;
																			int num28 = players5.NhanVat_SP + 1;
																			players5.NhanVat_SP = num28;
																		}
																	}
																	else
																	{
																		bool flag68 = !players.NoKhi;
																		if (flag68)
																		{
																			players.NhanVat_SP += (int)(2.0 * World.NoKhiPK_HeSo);
																		}
																	}
																}
																else
																{
																	bool flag69 = players.Player_Job == 9;
																	if (flag69)
																	{
																		bool flag70 = players.DamHoaLien_ThangThien_3_KhiCong_HoaPhuongLamTrieu > 0.0 && (double)RNG.Next(0, 100) <= players.DamHoaLien_ThangThien_3_KhiCong_HoaPhuongLamTrieu && players.NhanVat_HP <= 0;
																		if (flag70)
																		{
																			players.NhanVat_HP = 10;
																			players.ShowBigPrint(players.CharacterFullServerID, 322);
																		}
																		bool flag71 = (double)num24 <= num5;
																		if (flag71)
																		{
																			bool flag72 = !players.NoKhi;
																			if (flag72)
																			{
																				Players players6 = players;
																				int num29 = players6.NhanVat_SP + 1;
																				players6.NhanVat_SP = num29;
																			}
																		}
																		else
																		{
																			bool flag73 = !players.NoKhi;
																			if (flag73)
																			{
																				players.NhanVat_SP += (int)(2.0 * World.NoKhiPK_HeSo);
																			}
																		}
																	}
																	else
																	{
																		bool flag74 = players.Player_Job == 10;
																		if (flag74)
																		{
																			bool flag75 = players.QuyenSu_CuongThanHangThe != 0.0;
																			if (flag75)
																			{
																				bool flag76 = !players.NoKhi;
																				if (flag76)
																				{
																					players.NhanVat_SP += (int)(3.0 * World.NoKhiPK_HeSo + (double)(players.Player_Level * 2) * (1.0 + players.QuyenSu_CuongThanHangThe));
																				}
																			}
																			else
																			{
																				bool flag77 = (double)num24 <= num5;
																				if (flag77)
																				{
																					bool flag78 = !players.NoKhi;
																					if (flag78)
																					{
																						Players players7 = players;
																						int num30 = players7.NhanVat_SP + 1;
																						players7.NhanVat_SP = num30;
																					}
																				}
																				else
																				{
																					bool flag79 = !players.NoKhi;
																					if (flag79)
																					{
																						players.NhanVat_SP += (int)(2.0 * World.NoKhiPK_HeSo);
																					}
																				}
																			}
																		}
																		else
																		{
																			bool flag80 = players.Player_Job == 11;
																			if (flag80)
																			{
																				bool flag81 = (double)num24 <= num5;
																				if (flag81)
																				{
																					bool flag82 = !players.NoKhi;
																					if (flag82)
																					{
																						Players players8 = players;
																						int num31 = players8.NhanVat_SP + 1;
																						players8.NhanVat_SP = num31;
																					}
																				}
																				else
																				{
																					bool flag83 = !players.NoKhi;
																					if (flag83)
																					{
																						players.NhanVat_SP += (int)(2.0 * World.NoKhiPK_HeSo);
																					}
																				}
																				bool flag84 = players.MaiLieuChan_ChuongLucKhoiPhuc > 0.0 && players.NhanVat_AP * 2 < players.CharacterMax_AP && (double)RNG.Next(0, 100) <= players.MaiLieuChan_ChuongLucKhoiPhuc;
																				if (flag84)
																				{
																					double num32 = QigongOptionClass.Get_HieuUng_Value(659, 0) / 100.0;
																					players.NhanVat_AP = (int)((double)players.CharacterMax_AP * num32);
																					players.ShowBigPrint(players.CharacterFullServerID, 801);
																				}
																				int num33 = (int)QigongOptionClass.Get_HieuUng_Value(661, 0);
																				bool flag85 = players.MaiLieuChan_PhanNoBaoPhat > 0.0 && RNG.Next(0, 100) <= num33 && players.NoKhi_Point < 3;
																				if (flag85)
																				{
																					players.NoKhi_Point++;
																				}
																			}
																			else
																			{
																				bool flag86 = (double)num24 <= num5;
																				if (flag86)
																				{
																					bool flag87 = !players.NoKhi;
																					if (flag87)
																					{
																						Players players9 = players;
																						int num34 = players9.NhanVat_SP + 1;
																						players9.NhanVat_SP = num34;
																					}
																				}
																				else
																				{
																					bool flag88 = !players.NoKhi;
																					if (flag88)
																					{
																						players.NhanVat_SP += (int)(2.0 * World.NoKhiPK_HeSo);
																					}
																				}
																			}
																		}
																	}
																}
															}
														}
													}
												}
												else
												{
													bool flag89 = (double)num24 <= num5;
													if (flag89)
													{
														bool flag90 = !players.NoKhi;
														if (flag90)
														{
															Players players10 = players;
															int num35 = players10.NhanVat_SP + 1;
															players10.NhanVat_SP = num35;
														}
													}
													else
													{
														bool flag91 = !players.NoKhi;
														if (flag91)
														{
															players.NhanVat_SP += (int)(2.0 * World.NoKhiPK_HeSo);
														}
													}
													try
													{
														double num36 = ((players.Player_Job != 1) ? players.CAMSU_ThangThien_2_KhiCong_TamDamAnhNguyet_Monster : (players.QuaiVat_PhanSatThuong_TiLe + 10.0));
														bool flag92 = (double)RNG.Next(0, 100) <= num36 && num36 > 0.0 && num24 > 0;
														if (flag92)
														{
															bool flag93 = players.Player_Job == 7;
															if (flag93)
															{
																players.ShowBigPrint(players.CharacterFullServerID, 391);
																players.CamSu_KCTT2_TangXacSuat_SatThanAmCong = AscQigongOptionClass.Get_HieuUng_Value(391, 0) / 100.0;
															}
															int num37 = 0;
															bool flag94 = (players.Player_Job == 1 || players.Player_Job == 8) && players.QuaiVat_PhanSatThuong_TiLe > 0.0 && (double)random.Next(0, 100) <= players.QuaiVat_PhanSatThuong_TiLe + players.DAO_ThangThien_2_KhiCong_CungDoMatLo;
															if (flag94)
															{
																bool flag95 = (players.Player_Job == 1 || players.Player_Job == 8) && players.DAO_ThangThien_2_KhiCong_CungDoMatLo > 0.0 && (double)random.Next(0, 100) <= players.DAO_ThangThien_2_KhiCong_CungDoMatLo;
																if (flag95)
																{
																	players.ShowBigPrint(players.CharacterFullServerID, 19);
																	double num38 = QigongOptionClass.Get_HieuUng_Value(15, 0) / 100.0;
																	double num39 = AscQigongOptionClass.Get_HieuUng_Value(311, 0);
																	this.GuiDi_PhanSatThuong_CongKichSoLieu((int)((double)num24 * num38 * (1.0 + num39 / 100.0)), players.CharacterFullServerID);
																	num37 = 1;
																}
																else
																{
																	double num40 = QigongOptionClass.Get_HieuUng_Value(15, 0) / 100.0;
																	this.GuiDi_PhanSatThuong_CongKichSoLieu((int)((double)num24 * num40), players.CharacterFullServerID);
																}
															}
															else
															{
																this.GuiDi_PhanSatThuong_CongKichSoLieu(num24, players.CharacterFullServerID);
															}
															bool flag96 = num24 <= 0;
															if (flag96)
															{
																num24 = 1;
															}
															bool flag97 = num37 == 1;
															if (flag97)
															{
																bool flag98 = this.Rxjh_HP > num24 * 2;
																if (flag98)
																{
																	this.Play_Add(players, num24 * 2);
																	this.Rxjh_HP -= num24 * 2;
																}
																else
																{
																	this.Play_Add(players, this.Rxjh_HP);
																	this.Rxjh_HP = 0;
																}
															}
															else
															{
																bool flag99 = this.Rxjh_HP > num24;
																if (flag99)
																{
																	this.Play_Add(players, num24);
																	this.Rxjh_HP -= num24;
																}
																else
																{
																	this.Play_Add(players, this.Rxjh_HP);
																	this.Rxjh_HP = 0;
																}
															}
															bool flag100 = this.Rxjh_HP <= 0 && !this.NPCDeath;
															if (flag100)
															{
																flag12 = true;
																double num41 = (double)this.ThuDuocTien();
																double num42 = (double)this.ThuDuocKinhNghiem(players.Player_Level);
																double num43 = (double)this.ThuDuocLichLuyen();
																bool flag101 = players.TrungCapPhuHon_KyDuyen != 0 && RNG.Next(1, 100) <= players.TrungCapPhuHon_KyDuyen && World.BatTatHieuUngKyDuyen != 0;
																if (flag101)
																{
																	Form1.WriteLine(1, "Hieu Ung Ky Duyen");
																	num42 *= 2.0;
																	players.ShowBigPrint(players.CharacterFullServerID, 403);
																}
																players.PhanPhoiKinhNghiemLichLuyenTienTai(this, num42, num43, num41, 0.0, players.Auto_Offline);
															}
														}
													}
													catch (Exception ex2)
													{
														Form1.WriteLine(1, "AutomaticAttackEvent    Nhạc công /Dao Khách phản tổn thương    error：" + ((ex2 != null) ? ex2.ToString() : null));
													}
												}
												bool flag102 = players.FLD_TrangBi_ThemVao_Phan_NoKhi > 0 && !players.NoKhi;
												if (flag102)
												{
													players.NhanVat_SP += players.FLD_TrangBi_ThemVao_Phan_NoKhi;
												}
												bool flag103 = players.FLD_TrangBi_ThemVao_TrungDocXacSuatTiLePhanTram > 0.0 && (double)RNG.Next(1, 100) <= players.FLD_TrangBi_ThemVao_TrungDocXacSuatTiLePhanTram && !this.ContainsKeyInAbnormalState(3);
												if (flag103)
												{
													this.TrangThai_BatThuong.Add(3, new X_Di_Thuong_Trang_Thai_Loai(this, this.PlayerWid, 60000, 3, 0.0));
												}
												bool flag104 = players.NhanVat_HP <= 0;
												if (flag104)
												{
													bool flag105 = World.ChetCoMatKinhNghiemKhong == 1 && players.NhanVatToaDo_BanDo != 801 && players.Player_Level >= 65;
													if (flag105)
													{
														long num44 = ((long)World.lever[players.Player_Level + 1] - (long)World.lever[players.Player_Level]) / 1000L;
														bool flag106 = players.PublicDrugs != null;
														if (flag106)
														{
															bool flag107 = players.KiemTra_Phu() || players.KiemTra_Phu2();
															if (flag107)
															{
															}
														}
														else
														{
															int num45 = RNG.Next(1, 100);
															num44 = ((num45 < 1 || num45 > 10) ? ((num45 < 11 || num45 > 20) ? ((num45 < 21 || num45 > 30) ? ((num45 < 31 || num45 > 40) ? ((num45 < 41 || num45 > 50) ? ((num45 < 51 || num45 > 60) ? ((num45 < 61 || num45 > 70) ? ((num45 < 71 || num45 > 80) ? ((num45 < 81 || num45 > 90) ? (num44 * 10L) : (num44 * 9L)) : (num44 * 8L)) : (num44 * 7L)) : (num44 * 6L)) : (num44 * 5L)) : (num44 * 4L)) : (num44 * 3L)) : (num44 * 2L)) : num44);
														}
														bool flag108 = players.FLD_TrangBi_ThemVao_TuVong_TonThat_KinhNghiem_GiamBot > 0.0;
														if (flag108)
														{
															num44 = (long)((double)num44 * (1.0 - players.FLD_TrangBi_ThemVao_TuVong_TonThat_KinhNghiem_GiamBot));
															bool flag109 = num44 < 0L;
															if (flag109)
															{
																num44 = 0L;
															}
														}
														for (int i = 0; i < 15; i++)
														{
															bool flag110 = Buffer.ToInt32(players.Item_Wear[i].VatPham_ID, 0) == 700004;
															if (flag110)
															{
																num44 = 0L;
																players.Item_Wear[i].VatPham_byte = new byte[World.KichThuoc_Cua1VatPham_TrongDatabase];
																players.KhoiTaoChungToiDa_TrangBiVatPham();
																break;
															}
														}
														bool flag111 = players.GetAddState(1008000160) || players.GetAddState(1008000159);
														if (flag111)
														{
															num44 = 0L;
														}
														players.CharacterExperience -= num44;
														players.TinhToan_NhanVatCoBan_DuLieu3();
														players.UpdateKinhNghiemVaTraiNghiem();
													}
													this.enableNpcAttack = false;
													this.enableNpcMove = true;
													this.GuiDi_DiDongSoLieu_New(this.Rxjh_cs_X, this.Rxjh_cs_Y, 100, 1, this.Rxjh_X, this.Rxjh_Y);
													this.Rxjh_X = this.Rxjh_cs_X;
													this.Rxjh_Y = this.Rxjh_cs_Y;
													this.Rxjh_Z = this.Rxjh_cs_Z;
													players.NhanVat_HP = 0;
													players.Death(null);
													this.PlayCw = null;
													this.Play_null();
												}
												bool flag112 = flag12;
												if (flag112)
												{
													this.GuiDiTuVongSoLieu(players.CharacterFullServerID);
												}
												players.CapNhat_HP_MP_SP();
											}
											else
											{
												bool flag113 = this.FindPlayers(World.Range_Quai_ChuDongTanCong, players);
												if (flag113)
												{
													this.GuiDi_DiDongSoLieu(players.NhanVatToaDo_X, players.NhanVatToaDo_Y, 10, 2);
												}
												else
												{
													this.PlayCw = null;
													this.Play_null();
													this.enableNpcAttack = false;
													this.enableNpcMove = true;
													this.GuiDi_DiDongSoLieu_New(this.Rxjh_cs_X, this.Rxjh_cs_Y, 100, 1, this.Rxjh_X, this.Rxjh_Y);
													this.Rxjh_X = this.Rxjh_cs_X;
													this.Rxjh_Y = this.Rxjh_cs_Y;
													this.Rxjh_Z = this.Rxjh_cs_Z;
												}
											}
										}
										else
										{
											this.enableNpcAttack = false;
											this.enableNpcMove = true;
											this.GuiDi_DiDongSoLieu_New(this.Rxjh_cs_X, this.Rxjh_cs_Y, 100, 1, this.Rxjh_X, this.Rxjh_Y);
											this.Rxjh_X = this.Rxjh_cs_X;
											this.Rxjh_Y = this.Rxjh_cs_Y;
											this.Rxjh_Z = this.Rxjh_cs_Z;
											bool flag114 = players.AutomaticRecovery != null;
											if (flag114)
											{
												players.AutomaticRecovery.Enabled = false;
												players.AutomaticRecovery.Close();
												players.AutomaticRecovery.Dispose();
												players.AutomaticRecovery = null;
											}
											bool flag115 = players.InvincibleTimeCounter != null;
											if (flag115)
											{
												players.InvincibleTimeCounter.Enabled = false;
												players.InvincibleTimeCounter.Close();
												players.InvincibleTimeCounter.Dispose();
											}
											this.PlayCw = null;
											this.Play_null();
										}
									}
									else
									{
										this.enableNpcAttack = false;
										this.enableNpcMove = true;
										this.GuiDi_DiDongSoLieu_New(this.Rxjh_cs_X, this.Rxjh_cs_Y, 100, 1, this.Rxjh_X, this.Rxjh_Y);
										this.Rxjh_X = this.Rxjh_cs_X;
										this.Rxjh_Y = this.Rxjh_cs_Y;
										this.Rxjh_Z = this.Rxjh_cs_Z;
										this.PlayCw = null;
										this.Play_null();
									}
								}
							}
						}
					}
				}
			}
			catch (Exception)
			{
				this.PlayCw = null;
				this.Play_null();
				this.enableNpcAttack = false;
				this.enableNpcMove = true;
				this.GuiDi_DiDongSoLieu_New(this.Rxjh_cs_X, this.Rxjh_cs_Y, 100, 1, this.Rxjh_X, this.Rxjh_Y);
				this.Rxjh_X = this.Rxjh_cs_X;
				this.Rxjh_Y = this.Rxjh_cs_Y;
				this.Rxjh_Z = this.Rxjh_cs_Z;
			}
		}

		// Token: 0x06000901 RID: 2305 RVA: 0x0005D8B8 File Offset: 0x0005BAB8
		public void DanhNhieuMucTieu_TraTimPhamVi_Npc()
		{
			bool flag = World.jlMsg == 1;
			if (flag)
			{
				Form1.WriteLine(0, "NpcClass_群攻查找范围Npc");
			}
			try
			{
				this.npcList.Clear();
				int num = 0;
				foreach (NpcClass npcClass in MapClass.GetnpcTemplate(this.Rxjh_Map).Values)
				{
					bool flag2 = !npcClass.NPCDeath && npcClass.IsNpc == 0 && this.LookInNpc(50, npcClass);
					if (flag2)
					{
						this.npcList.Add(npcClass.FLD_INDEX, npcClass);
						bool flag3 = num > 4;
						if (flag3)
						{
							break;
						}
						num++;
					}
				}
			}
			catch (Exception ex)
			{
				int num2 = 1;
				string text = "群攻查找范围Npc 出错：";
				Exception ex2 = ex;
				Form1.WriteLine(num2, text + ((ex2 != null) ? ex2.ToString() : null));
			}
		}

		// Token: 0x06000902 RID: 2306 RVA: 0x0005D9BC File Offset: 0x0005BBBC
		public List<NpcClass> DanhNhieuMucTieu_TraTimPhamVi_Npc2(Players player, int SoLuong)
		{
			List<NpcClass> list2;
			try
			{
				List<NpcClass> list = new List<NpcClass>();
				int num = 0;
				foreach (NpcClass npcClass in player.NpcList.Values)
				{
					bool flag = !npcClass.NPCDeath && npcClass.IsNpc == 0 && this.LookInNpc(25, npcClass) && npcClass._FLD_INDEX != this._FLD_INDEX;
					if (flag)
					{
						list.Add(npcClass);
						bool flag2 = num >= SoLuong;
						if (flag2)
						{
							break;
						}
						num++;
					}
				}
				list2 = list;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "DanhNhieuMucTieu查找范围Npc   error：" + ((ex != null) ? ex.ToString() : null));
				list2 = null;
			}
			return list2;
		}

		// Token: 0x06000903 RID: 2307 RVA: 0x0005DAB0 File Offset: 0x0005BCB0
		public static void UpdateNPCSoLieu(Dictionary<int, NpcClass> NpcList, Players Playe)
		{
			bool flag = NpcList != null && NpcList.Count > 0;
			if (flag)
			{
				using (SendingClass sendingClass = new SendingClass())
				{
					sendingClass.Write4(NpcList.Count);
					foreach (NpcClass npcClass in NpcList.Values)
					{
						sendingClass.Write4(npcClass.FLD_INDEX);
						sendingClass.Write4(npcClass.FLD_INDEX);
						sendingClass.Write2(npcClass.FLD_PID);
						sendingClass.Write2(1);
						sendingClass.Write4(npcClass.Rxjh_HP);
						sendingClass.Write4(npcClass.Max_Rxjh_HP);
						sendingClass.Write(npcClass.Rxjh_X);
						sendingClass.Write(npcClass.Rxjh_Z);
						sendingClass.Write(npcClass.Rxjh_Y);
						sendingClass.Write4(1082130432);
						sendingClass.Write(npcClass.FLD_FACE1);
						sendingClass.Write(npcClass.FLD_FACE2);
						sendingClass.Write(npcClass.Rxjh_X);
						sendingClass.Write(npcClass.Rxjh_Z);
						sendingClass.Write(npcClass.Rxjh_Y);
						sendingClass.Write4(0);
						sendingClass.Write4(0);
						sendingClass.Write4(12);
						sendingClass.Write4(0);
						sendingClass.Write4(0);
						sendingClass.Write4(uint.MaxValue);
						bool npcdeath = npcClass.NPCDeath;
						if (npcdeath)
						{
							npcClass.UpdateNPC_DeXoaSoLieu(Playe);
							npcClass.LamMoi_NPCDeathSoLieu(Playe);
						}
					}
					bool flag2 = Playe.Client != null;
					if (flag2)
					{
						Playe.Client.SendPak(sendingClass, 26368, Playe.CharacterFullServerID);
					}
				}
			}
		}

		// Token: 0x06000904 RID: 2308 RVA: 0x0005DC9C File Offset: 0x0005BE9C
		public static void UpdateNPC_DeXoaSoLieu(Dictionary<int, NpcClass> NpcList, Players Playe)
		{
			bool flag = NpcList != null && NpcList.Count > 0;
			if (flag)
			{
				using (SendingClass sendingClass = new SendingClass())
				{
					sendingClass.Write4(NpcList.Count);
					foreach (NpcClass npcClass in NpcList.Values)
					{
						sendingClass.Write4(npcClass.FLD_INDEX);
						sendingClass.Write4(npcClass.FLD_INDEX);
						sendingClass.Write2(npcClass.FLD_PID);
						sendingClass.Write2(1);
						sendingClass.Write4(npcClass.Rxjh_HP);
						sendingClass.Write4(npcClass.Max_Rxjh_HP);
						sendingClass.Write(npcClass.Rxjh_X);
						sendingClass.Write(npcClass.Rxjh_Z);
						sendingClass.Write(npcClass.Rxjh_Y);
						sendingClass.Write4(1082130432);
						sendingClass.Write(npcClass.FLD_FACE1);
						sendingClass.Write(npcClass.FLD_FACE2);
						sendingClass.Write(npcClass.Rxjh_X);
						sendingClass.Write(npcClass.Rxjh_Z);
						sendingClass.Write(npcClass.Rxjh_Y);
						sendingClass.Write4(0);
						sendingClass.Write4(0);
						sendingClass.Write4(12);
						sendingClass.Write4(0);
						sendingClass.Write4(0);
						sendingClass.Write4(uint.MaxValue);
					}
					bool flag2 = Playe.Client != null;
					if (flag2)
					{
						Playe.Client.SendPak(sendingClass, 26624, Playe.CharacterFullServerID);
					}
				}
			}
		}

		// Token: 0x06000905 RID: 2309 RVA: 0x0005DE68 File Offset: 0x0005C068
		public void UpdateNPCSoLieu(Players Playe)
		{
			using (SendingClass sendingClass = new SendingClass())
			{
				sendingClass.Write4(1);
				sendingClass.Write4(this.FLD_INDEX);
				sendingClass.Write4(this.FLD_INDEX);
				sendingClass.Write2(this.FLD_PID);
				sendingClass.Write2(1);
				sendingClass.Write4(this.Rxjh_HP);
				sendingClass.Write4(this.Max_Rxjh_HP);
				sendingClass.Write(this.Rxjh_X);
				sendingClass.Write(this.Rxjh_Z);
				sendingClass.Write(this.Rxjh_Y);
				sendingClass.Write4(1082130432);
				sendingClass.Write(this.FLD_FACE1);
				sendingClass.Write(this.FLD_FACE2);
				sendingClass.Write(this.Rxjh_X);
				sendingClass.Write(this.Rxjh_Z);
				sendingClass.Write(this.Rxjh_Y);
				sendingClass.Write4(0);
				sendingClass.Write4(0);
				sendingClass.Write4(12);
				sendingClass.Write4(0);
				sendingClass.Write4(0);
				sendingClass.Write4(uint.MaxValue);
				bool flag = Playe.Client != null;
				if (flag)
				{
					Playe.Client.SendPak(sendingClass, 26368, this.FLD_INDEX);
				}
			}
			bool npcdeath = this.NPCDeath;
			if (npcdeath)
			{
				this.UpdateNPC_DeXoaSoLieu(Playe);
				this.LamMoi_NPCDeathSoLieu(Playe);
			}
		}

		// Token: 0x06000906 RID: 2310 RVA: 0x0005DFE0 File Offset: 0x0005C1E0
		public void UpdateNPC_DeXoaSoLieu(Players Playe)
		{
			using (SendingClass sendingClass = new SendingClass())
			{
				sendingClass.Write4(1);
				sendingClass.Write4(this.FLD_INDEX);
				sendingClass.Write4(this.FLD_INDEX);
				sendingClass.Write2(this.FLD_PID);
				sendingClass.Write2(1);
				sendingClass.Write4(this.Rxjh_HP);
				sendingClass.Write4(this.Max_Rxjh_HP);
				sendingClass.Write(this.Rxjh_X);
				sendingClass.Write(this.Rxjh_Z);
				sendingClass.Write(this.Rxjh_Y);
				sendingClass.Write4(1082130432);
				sendingClass.Write(this.FLD_FACE1);
				sendingClass.Write(this.FLD_FACE2);
				sendingClass.Write(this.Rxjh_X);
				sendingClass.Write(this.Rxjh_Z);
				sendingClass.Write(this.Rxjh_Y);
				sendingClass.Write4(0);
				sendingClass.Write4(0);
				sendingClass.Write4(12);
				sendingClass.Write4(0);
				sendingClass.Write4(0);
				sendingClass.Write4(uint.MaxValue);
				bool flag = Playe.Client != null;
				if (flag)
				{
					Playe.Client.SendPak(sendingClass, 26624, Playe.CharacterFullServerID);
				}
			}
		}

        // Token: 0x06000907 RID: 2311 RVA: 0x0005E13C File Offset: 0x0005C33C
        //public void DoiMoi_NPC_HoiSinhSoLieu()
        //{
        //	int num = 0;
        //	try
        //	{
        //		if (this.TuDongHoiSinh != null)
        //		{
        //			this.NPCDeath = false;
        //			num = 1;
        //			this.Rxjh_HP = this.Max_Rxjh_HP;
        //			num = 2;
        //			bool flag = this._FLD_PID != 15349 && this._FLD_PID != 15350;
        //			if (flag)
        //			{
        //				num = 3;
        //				bool flag2 = this._FLD_PID != 15121 && this._FLD_PID != 15122;
        //				if (flag2)
        //				{
        //					num = 4;
        //					Random random = new Random();
        //					num = 5;
        //					int num2 = new Random(World.GetRandomSeed()).Next(0, 5);
        //					num = 6;
        //					double num3 = random.NextDouble() * 50.0;
        //					num = 7;
        //					double num4 = random.NextDouble() * 50.0;
        //					num = 8;
        //					bool flag3 = num2 == 0;
        //					if (flag3)
        //					{
        //						num = 9;
        //						this.Rxjh_X = this.Rxjh_cs_X + (float)num3;
        //						num = 10;
        //						this.Rxjh_Y = this.Rxjh_cs_Y + (float)num4;
        //					}
        //					else
        //					{
        //						bool flag4 = num2 == 1;
        //						if (flag4)
        //						{
        //							num = 11;
        //							this.Rxjh_X = this.Rxjh_cs_X - (float)num3;
        //							num = 12;
        //							this.Rxjh_Y = this.Rxjh_cs_Y - (float)num4;
        //						}
        //						else
        //						{
        //							bool flag5 = num2 == 2;
        //							if (flag5)
        //							{
        //								num = 13;
        //								this.Rxjh_X = this.Rxjh_cs_X + (float)num3;
        //								num = 14;
        //								this.Rxjh_Y = this.Rxjh_cs_Y - (float)num4;
        //							}
        //							else
        //							{
        //								num = 15;
        //								this.Rxjh_X = this.Rxjh_cs_X - (float)num3;
        //								num = 16;
        //								this.Rxjh_Y = this.Rxjh_cs_Y + (float)num4;
        //							}
        //						}
        //					}
        //				}
        //				else
        //				{
        //					num = 17;
        //					this.Rxjh_X = this.Rxjh_cs_X;
        //					num = 18;
        //					this.Rxjh_Y = this.Rxjh_cs_Y;
        //				}
        //			}
        //			else
        //			{
        //				num = 19;
        //				this.Rxjh_X = this.Rxjh_cs_X;
        //				num = 20;
        //				this.Rxjh_Y = this.Rxjh_cs_Y;
        //			}
        //			num = 21;
        //			this.Rxjh_Z = this.Rxjh_cs_Z;
        //			num = 22;
        //			using (SendingClass sendingClass = new SendingClass())
        //			{
        //				num = 23;
        //				sendingClass.Write4(1);
        //				sendingClass.Write4(this.FLD_INDEX);
        //				sendingClass.Write4(this.FLD_INDEX);
        //				sendingClass.Write2(this.FLD_PID);
        //				sendingClass.Write2(1);
        //				sendingClass.Write4(this.Rxjh_HP);
        //				sendingClass.Write4(this.Max_Rxjh_HP);
        //				sendingClass.Write(this.Rxjh_X);
        //				sendingClass.Write(this.Rxjh_Z);
        //				sendingClass.Write(this.Rxjh_Y);
        //				sendingClass.Write4(0);
        //				sendingClass.Write(this.FLD_FACE1);
        //				sendingClass.Write(this.FLD_FACE2);
        //				sendingClass.Write(this.Rxjh_X);
        //				sendingClass.Write(this.Rxjh_Z);
        //				sendingClass.Write(this.Rxjh_Y);
        //				sendingClass.Write4(0);
        //				sendingClass.Write4(0);
        //				sendingClass.Write4(12);
        //				sendingClass.Write4(0);
        //				sendingClass.Write4(0);
        //				sendingClass.Write4(uint.MaxValue);
        //				this.SendCurrentRangeBroadcastData(sendingClass, 31488, this.FLD_INDEX);
        //			}
        //			num = 24;
        //			if (this.TuDongHoiSinh != null)
        //			{
        //				this.TuDongHoiSinh.Enabled = false;
        //				this.TuDongHoiSinh.Close();
        //				this.TuDongHoiSinh.Dispose();
        //				this.TuDongHoiSinh = null;
        //			}
        //		}
        //	}
        //	catch (Exception ex)
        //	{
        //		// Log the error message before checking null
        //		Form1.WriteLine(1, string.Concat(new object[] { "DoiMoi_NPC_HoiSinhSoLieu   error", this.FLD_PID, "|", this.Name, "|iErr: ", num, "|Message: ", ex.Message }));

        //		// Check for null before calling Close() and Dispose()
        //		if (this.TuDongHoiSinh != null)
        //		{
        //			this.TuDongHoiSinh.Close();
        //			this.TuDongHoiSinh.Dispose();
        //			this.TuDongHoiSinh = null;
        //		}
        //	}
        //	finally
        //	{

        //		// Check for null before calling Close() and Dispose() in finally block
        //		if (this.TuDongHoiSinh != null)
        //		{
        //			this.TuDongHoiSinh.Close();
        //			this.TuDongHoiSinh.Dispose();
        //			this.TuDongHoiSinh = null;
        //		}
        //	}
        //}

        //Token: 0x06000908 RID: 2312 RVA: 0x0005E5CC File Offset: 0x0005C7CC

        //private void LamMoi_NPCDeathSoLieu(Players Playe)
        //{
        //	using (SendingClass sendingClass = new SendingClass())
        //	{
        //		bool flag = Playe.Client != null;
        //		if (flag)
        //		{
        //			Playe.Client.SendPak(sendingClass, 34816, this.FLD_INDEX);
        //		}
        //	}
        //}
        //     public void DoiMoi_NPC_HoiSinhSoLieu()
        //     {
        //         int num = 0;
        //         try
        //         {
        //             if (this.TuDongHoiSinh != null)
        //             {
        //                 this.NPCDeath = false;
        //                 num = 1;
        //                 this.Rxjh_HP = this.Max_Rxjh_HP;
        //                 num = 2;

        //                 bool flag = this._FLD_PID != 15349 && this._FLD_PID != 15350;
        //                 if (flag)
        //                 {
        //                     num = 3;
        //                     bool flag2 = this._FLD_PID != 15121 && this._FLD_PID != 15122;
        //                     if (flag2)
        //                     {
        //                         num = 4;
        //                         Random random = new Random();
        //                         num = 5;
        //                         int num2 = new Random(World.GetRandomSeed()).Next(0, 5);
        //                         num = 6;
        //                         double num3 = random.NextDouble() * 50.0;
        //                         double num4 = random.NextDouble() * 50.0;
        //                         num = 7;
        //                         bool flag3 = num2 == 0;
        //                         if (flag3)
        //                         {
        //                             num = 8;
        //                             this.Rxjh_X = this.Rxjh_cs_X + (float)num3;
        //                             num = 9;
        //                             this.Rxjh_Y = this.Rxjh_cs_Y + (float)num4;
        //                         }
        //                         else
        //                         {
        //                             bool flag4 = num2 == 1;
        //                             if (flag4)
        //                             {
        //                                 num = 10;
        //                                 this.Rxjh_X = this.Rxjh_cs_X - (float)num3;
        //                                 num = 11;
        //                                 this.Rxjh_Y = this.Rxjh_cs_Y - (float)num4;
        //                             }
        //                             else
        //                             {
        //                                 bool flag5 = num2 == 2;
        //                                 if (flag5)
        //                                 {
        //                                     num = 12;
        //                                     this.Rxjh_X = this.Rxjh_cs_X + (float)num3;
        //                                     num = 13;
        //                                     this.Rxjh_Y = this.Rxjh_cs_Y - (float)num4;
        //                                 }
        //                                 else
        //                                 {
        //                                     num = 14;
        //                                     this.Rxjh_X = this.Rxjh_cs_X - (float)num3;
        //                                     num = 15;
        //                                     this.Rxjh_Y = this.Rxjh_cs_Y + (float)num4;
        //                                 }
        //                             }
        //                         }
        //                     }
        //                     else
        //                     {
        //                         num = 16;
        //                         this.Rxjh_X = this.Rxjh_cs_X;
        //                         num = 17;
        //                         this.Rxjh_Y = this.Rxjh_cs_Y;
        //                     }
        //                 }
        //                 else
        //                 {
        //                     num = 18;
        //                     this.Rxjh_X = this.Rxjh_cs_X;
        //                     num = 19;
        //                     this.Rxjh_Y = this.Rxjh_cs_Y;
        //                 }

        //                 num = 20;
        //                 this.Rxjh_Z = this.Rxjh_cs_Z;

        //                 using (SendingClass sendingClass = new SendingClass())
        //                 {
        //                     num = 21;
        //                     sendingClass.Write4(1);
        //                     sendingClass.Write4(this.FLD_INDEX);
        //                     sendingClass.Write4(this.FLD_INDEX);
        //                     sendingClass.Write2(this.FLD_PID);
        //                     sendingClass.Write2(1);
        //                     sendingClass.Write4(this.Rxjh_HP);
        //                     sendingClass.Write4(this.Max_Rxjh_HP);
        //                     sendingClass.Write(this.Rxjh_X);
        //                     sendingClass.Write(this.Rxjh_Z);
        //                     sendingClass.Write(this.Rxjh_Y);
        //                     sendingClass.Write4(0);
        //                     sendingClass.Write(this.FLD_FACE1);
        //                     sendingClass.Write(this.FLD_FACE2);
        //                     sendingClass.Write(this.Rxjh_X);
        //                     sendingClass.Write(this.Rxjh_Z);
        //                     sendingClass.Write(this.Rxjh_Y);
        //                     sendingClass.Write4(0);
        //                     sendingClass.Write4(0);
        //                     sendingClass.Write4(12);
        //                     sendingClass.Write4(0);
        //                     sendingClass.Write4(0);
        //                     sendingClass.Write4(uint.MaxValue);

        //                     this.SendCurrentRangeBroadcastData(sendingClass, 31488, this.FLD_INDEX);
        //                 }

        //                 num = 22;
        //                 if (this.TuDongHoiSinh != null)
        //                 {
        //                     this.TuDongHoiSinh.Enabled = false;
        //                     this.TuDongHoiSinh.Close();
        //                     this.TuDongHoiSinh.Dispose();
        //                     this.TuDongHoiSinh = null;
        //                 }
        //             }
        //         }
        //         catch (Exception ex)
        //         {
        //             // Ghi log lỗi với thông tin chi tiết
        //             Form1.WriteLine(1, $"DoiMoi_NPC_HoiSinhSoLieu error: PID={this.FLD_PID} | Name={this.Name} | iErr={num} | Message={ex.Message}");

        //             if (this.TuDongHoiSinh != null)
        //             {
        //                 this.TuDongHoiSinh.Close();
        //                 this.TuDongHoiSinh.Dispose();
        //                 this.TuDongHoiSinh = null;
        //             }
        //         }

        //finally
        //         {
        //             if (this.TuDongHoiSinh != null)
        //             {
        //                 this.TuDongHoiSinh.Close();
        //                 this.TuDongHoiSinh.Dispose();
        //                 this.TuDongHoiSinh = null;
        //             }
        //         }
        //     }

        public void DoiMoi_NPC_HoiSinhSoLieu()
        {
            int num = 0;
            try
            {
                if (this.TuDongHoiSinh != null)
                {
                    this.NPCDeath = false;
                    num = 1;
                    this.Rxjh_HP = this.Max_Rxjh_HP;
                    num = 2;

                    // Kiểm tra giá trị null trước khi sử dụng
                    if (this._FLD_PID == null)
                    {
                        throw new Exception("FLD_PID is null");
                    }

                    bool flag = this._FLD_PID != 15349 && this._FLD_PID != 15350;
                    if (flag)
                    {
                        num = 3;
                        bool flag2 = this._FLD_PID != 15121 && this._FLD_PID != 15122;
                        if (flag2)
                        {
                            num = 4;

                            // Sử dụng một đối tượng Random duy nhất
                            Random random = new Random(World.GetRandomSeed());
                            num = 5;
                            int num2 = random.Next(0, 5);
                            num = 6;
                            double num3 = random.NextDouble() * 50.0;
                            double num4 = random.NextDouble() * 50.0;
                            num = 7;

                            // Kiểm tra các giá trị tọa độ trước khi sử dụng
                            if (this.Rxjh_cs_X == null || this.Rxjh_cs_Y == null)
                            {
                                throw new Exception("Rxjh_cs_X or Rxjh_cs_Y is null");
                            }

                            bool flag3 = num2 == 0;
                            if (flag3)
                            {
                                num = 8;
                                this.Rxjh_X = this.Rxjh_cs_X + (float)num3;
                                this.Rxjh_Y = this.Rxjh_cs_Y + (float)num4;
                            }
                            else if (num2 == 1)
                            {
                                num = 10;
                                this.Rxjh_X = this.Rxjh_cs_X - (float)num3;
                                this.Rxjh_Y = this.Rxjh_cs_Y - (float)num4;
                            }
                            else if (num2 == 2)
                            {
                                num = 12;
                                this.Rxjh_X = this.Rxjh_cs_X + (float)num3;
                                this.Rxjh_Y = this.Rxjh_cs_Y - (float)num4;
                            }
                            else
                            {
                                num = 14;
                                this.Rxjh_X = this.Rxjh_cs_X - (float)num3;
                                this.Rxjh_Y = this.Rxjh_cs_Y + (float)num4;
                            }
                        }
                        else
                        {
                            num = 16;
                            this.Rxjh_X = this.Rxjh_cs_X;
                            this.Rxjh_Y = this.Rxjh_cs_Y;
                        }
                    }
                    else
                    {
                        num = 18;
                        this.Rxjh_X = this.Rxjh_cs_X;
                        this.Rxjh_Y = this.Rxjh_cs_Y;
                    }

                    num = 20;
                    this.Rxjh_Z = this.Rxjh_cs_Z;

                    using (SendingClass sendingClass = new SendingClass())
                    {
                        num = 21;
                        sendingClass.Write4(1);
                        sendingClass.Write4(this.FLD_INDEX);
                        sendingClass.Write4(this.FLD_INDEX);
                        sendingClass.Write2(this.FLD_PID);
                        sendingClass.Write2(1);
                        sendingClass.Write4(this.Rxjh_HP);
                        sendingClass.Write4(this.Max_Rxjh_HP);
                        sendingClass.Write(this.Rxjh_X);
                        sendingClass.Write(this.Rxjh_Z);
                        sendingClass.Write(this.Rxjh_Y);
                        sendingClass.Write4(0);
                        sendingClass.Write(this.FLD_FACE1);
                        sendingClass.Write(this.FLD_FACE2);
                        sendingClass.Write(this.Rxjh_X);
                        sendingClass.Write(this.Rxjh_Z);
                        sendingClass.Write(this.Rxjh_Y);
                        sendingClass.Write4(0);
                        sendingClass.Write4(0);
                        sendingClass.Write4(12);
                        sendingClass.Write4(0);
                        sendingClass.Write4(0);
                        sendingClass.Write4(uint.MaxValue);

                        this.SendCurrentRangeBroadcastData(sendingClass, 31488, this.FLD_INDEX);
                    }

                    num = 22;
                    if (this.TuDongHoiSinh != null)
                    {
                        this.TuDongHoiSinh.Enabled = false;
                        this.TuDongHoiSinh.Close();
                        this.TuDongHoiSinh.Dispose();
                        this.TuDongHoiSinh = null;
                    }
                }
            }
            catch (Exception ex)
            {
                // Ghi log lỗi với thông tin chi tiết
                Form1.WriteLine(1, $"DoiMoi_NPC_HoiSinhSoLieu error: PID={this.FLD_PID} | Name={this.Name} | iErr={num} | Message={ex.Message}");

                if (this.TuDongHoiSinh != null)
                {
                    this.TuDongHoiSinh.Close();
                    this.TuDongHoiSinh.Dispose();
                    this.TuDongHoiSinh = null;
                }
            }
            finally
            {
                if (this.TuDongHoiSinh != null)
                {
                    this.TuDongHoiSinh.Close();
                    this.TuDongHoiSinh.Dispose();
                    this.TuDongHoiSinh = null;
                }
            }
        }


        //public void DoiMoi_NPC_HoiSinhSoLieu()
        //{
        //    int num = 0;
        //    try
        //    {
        //        if (this.TuDongHoiSinh != null)
        //        {
        //            // Đặt trạng thái hồi sinh
        //            this.NPCDeath = false;
        //            num = 1;
        //            this.Rxjh_HP = this.Max_Rxjh_HP;
        //            num = 2;

        //            // Ghi log thông tin trước khi hồi sinh NPC
        //            Form1.WriteLine(1, $"Hồi sinh NPC: {this.Name} với HP: {this.Rxjh_HP} | PID: {this._FLD_PID}");

        //            bool flag = this._FLD_PID != 15349 && this._FLD_PID != 15350;
        //            if (flag)
        //            {
        //                num = 3;
        //                bool flag2 = this._FLD_PID != 15121 && this._FLD_PID != 15122;
        //                if (flag2)
        //                {
        //                    num = 4;
        //                    Random random = new Random();
        //                    num = 5;
        //                    int num2 = new Random(World.GetRandomSeed()).Next(0, 5);
        //                    num = 6;
        //                    double num3 = random.NextDouble() * 50.0;
        //                    double num4 = random.NextDouble() * 50.0;
        //                    num = 7;
        //                    bool flag3 = num2 == 0;
        //                    if (flag3)
        //                    {
        //                        num = 8;
        //                        this.Rxjh_X = this.Rxjh_cs_X + (float)num3;
        //                        num = 9;
        //                        this.Rxjh_Y = this.Rxjh_cs_Y + (float)num4;
        //                        Form1.WriteLine(1, $"Resurrect NPC {this.Name} tại X: {this.Rxjh_X}, Y: {this.Rxjh_Y}, Z: {this.Rxjh_Z}");
        //                    }
        //                    else
        //                    {
        //                        bool flag4 = num2 == 1;
        //                        if (flag4)
        //                        {
        //                            num = 10;
        //                            this.Rxjh_X = this.Rxjh_cs_X - (float)num3;
        //                            num = 11;
        //                            this.Rxjh_Y = this.Rxjh_cs_Y - (float)num4;
        //                            Form1.WriteLine(1, $"Resurrect NPC {this.Name} tại X: {this.Rxjh_X}, Y: {this.Rxjh_Y}, Z: {this.Rxjh_Z}");
        //                        }
        //                        else
        //                        {
        //                            bool flag5 = num2 == 2;
        //                            if (flag5)
        //                            {
        //                                num = 12;
        //                                this.Rxjh_X = this.Rxjh_cs_X + (float)num3;
        //                                num = 13;
        //                                this.Rxjh_Y = this.Rxjh_cs_Y - (float)num4;
        //                                Form1.WriteLine(1, $"Resurrect NPC {this.Name} tại X: {this.Rxjh_X}, Y: {this.Rxjh_Y}, Z: {this.Rxjh_Z}");
        //                            }
        //                            else
        //                            {
        //                                num = 14;
        //                                this.Rxjh_X = this.Rxjh_cs_X - (float)num3;
        //                                num = 15;
        //                                this.Rxjh_Y = this.Rxjh_cs_Y + (float)num4;
        //                                Form1.WriteLine(1, $"Resurrect NPC {this.Name} tại X: {this.Rxjh_X}, Y: {this.Rxjh_Y}, Z: {this.Rxjh_Z}");
        //                            }
        //                        }
        //                    }
        //                }
        //                else
        //                {
        //                    num = 16;
        //                    this.Rxjh_X = this.Rxjh_cs_X;
        //                    num = 17;
        //                    this.Rxjh_Y = this.Rxjh_cs_Y;
        //                    Form1.WriteLine(1, $"Resurrect NPC {this.Name} tại X: {this.Rxjh_X}, Y: {this.Rxjh_Y}, Z: {this.Rxjh_Z}");
        //                }
        //            }
        //            else
        //            {
        //                num = 18;
        //                this.Rxjh_X = this.Rxjh_cs_X;
        //                num = 19;
        //                this.Rxjh_Y = this.Rxjh_cs_Y;
        //                Form1.WriteLine(1, $"Resurrect NPC {this.Name} tại X: {this.Rxjh_X}, Y: {this.Rxjh_Y}, Z: {this.Rxjh_Z}");
        //            }

        //            num = 20;
        //            this.Rxjh_Z = this.Rxjh_cs_Z;

        //            // Gửi dữ liệu hồi sinh NPC tới client
        //            using (SendingClass sendingClass = new SendingClass())
        //            {
        //                num = 21;
        //                sendingClass.Write4(1); // Action ID? (ví dụ: Hồi sinh)
        //                sendingClass.Write4(this.FLD_INDEX); // NPC Index
        //                sendingClass.Write4(this.FLD_INDEX); // NPC Index lần nữa? (Xác nhận)
        //                sendingClass.Write2(this.FLD_PID); // NPC PID
        //                sendingClass.Write2(1); // Status flag (ví dụ: Alive)
        //                sendingClass.Write4(this.Rxjh_HP); // Current HP
        //                sendingClass.Write4(this.Max_Rxjh_HP); // Max HP
        //                sendingClass.Write(this.Rxjh_X); // X Position
        //                sendingClass.Write(this.Rxjh_Z); // Z Position
        //                sendingClass.Write(this.Rxjh_Y); // Y Position
        //                sendingClass.Write4(0); // Some unknown data
        //                sendingClass.Write(this.FLD_FACE1); // Face attribute
        //                sendingClass.Write(this.FLD_FACE2); // Face attribute
        //                sendingClass.Write(this.Rxjh_X); // X Position again
        //                sendingClass.Write(this.Rxjh_Z); // Z Position again
        //                sendingClass.Write(this.Rxjh_Y); // Y Position again
        //                sendingClass.Write4(0); // Some unknown data
        //                sendingClass.Write4(0); // Some unknown data
        //                sendingClass.Write4(12); // Some unknown data
        //                sendingClass.Write4(0); // Some unknown data
        //                sendingClass.Write4(0); // Some unknown data
        //                sendingClass.Write4(uint.MaxValue); // Some unknown data

        //                // Ghi log trước khi gửi dữ liệu
        //                Form1.WriteLine(1, $"Gửi dữ liệu hồi sinh NPC {this.Name} | PID: {this.FLD_PID} | X: {this.Rxjh_X}, Y: {this.Rxjh_Y}, Z: {this.Rxjh_Z}");

        //                // Gửi dữ liệu tới client
        //                this.SendCurrentRangeBroadcastData(sendingClass, 31488, this.FLD_INDEX);
        //            }

        //            num = 22;
        //            // Giải phóng bộ đếm hồi sinh
        //            if (this.TuDongHoiSinh != null)
        //            {
        //                this.TuDongHoiSinh.Enabled = false;
        //                this.TuDongHoiSinh.Close();
        //                this.TuDongHoiSinh.Dispose();
        //                this.TuDongHoiSinh = null;
        //                Form1.WriteLine(1, $"Giải phóng TuDongHoiSinh cho NPC {this.Name} | PID: {this.FLD_PID}");
        //            }

        //            // Thêm NPC vào danh sách hoạt động nếu cần thiết (nếu có logic)
        //            // Ví dụ:
        //            // World.ActiveNPCs.Add(this.FLD_PID, this);
        //            Form1.WriteLine(1, $"Resurrect NPC {this.Name} thành công.");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        // Ghi log lỗi với thông tin chi tiết
        //        Form1.WriteLine(1, $"DoiMoi_NPC_HoiSinhSoLieu error: PID={this.FLD_PID} | Name={this.Name} | iErr={num} | Message={ex.Message}");

        //        // Kiểm tra và giải phóng bộ đếm hồi sinh nếu có
        //        if (this.TuDongHoiSinh != null)
        //        {
        //            this.TuDongHoiSinh.Close();
        //            this.TuDongHoiSinh.Dispose();
        //            this.TuDongHoiSinh = null;
        //            Form1.WriteLine(1, $"Giải phóng TuDongHoiSinh sau khi lỗi cho NPC {this.Name} | PID: {this.FLD_PID}");
        //        }
        //    }
        //    finally
        //    {
        //        // Đảm bảo bộ đếm hồi sinh được giải phóng trong khối finally
        //        if (this.TuDongHoiSinh != null)
        //        {
        //            this.TuDongHoiSinh.Close();
        //            this.TuDongHoiSinh.Dispose();
        //            this.TuDongHoiSinh = null;
        //            Form1.WriteLine(1, $"Giải phóng TuDongHoiSinh trong finally cho NPC {this.Name} | PID: {this.FLD_PID}");
        //        }
        //    }
        //}


        // Token: 0x06000908 RID: 2312 RVA: 0x0005E5CC File Offset: 0x0005C7CC
        private void LamMoi_NPCDeathSoLieu(Players Playe)
        {
            using (SendingClass sendingClass = new SendingClass())
            {
                bool flag = Playe.Client != null;
                if (flag)
                {
                    Playe.Client.SendPak(sendingClass, 34816, this.FLD_INDEX);
                }
            }
        }
        // Token: 0x06000909 RID: 2313 RVA: 0x0005E628 File Offset: 0x0005C828
        public void QuangBa_NPCDeathSoLieu()
		{
			using (SendingClass sendingClass = new SendingClass())
			{
				this.SendCurrentRangeBroadcastData(sendingClass, 34816, this.FLD_INDEX);
			}
		}

        // Token: 0x0600090A RID: 2314 RVA: 0x0005E670 File Offset: 0x0005C870
        public void GuiDi_DiDongSoLieu(float X, float Y, int sl, int DiDong_PhuongThuc)
		{
			try
			{
				using (SendingClass sendingClass = new SendingClass())
				{
					Random random = new Random(World.GetRandomSeed());
					int num = new Random(World.GetRandomSeed()).Next(0, 2);
					double num2 = random.NextDouble() * (double)sl;
					double num3 = random.NextDouble() * (double)sl;
					bool flag = num == 0;
					if (flag)
					{
						this.Rxjh_X = X + (float)num2;
						this.Rxjh_Y = Y + (float)num3;
					}
					else
					{
						bool flag2 = num == 1;
						if (flag2)
						{
							this.Rxjh_X = X - (float)num2;
							this.Rxjh_Y = Y + (float)num3;
						}
						else
						{
							bool flag3 = num == 2;
							if (flag3)
							{
								this.Rxjh_X = X + (float)num2;
								this.Rxjh_Y = Y - (float)num3;
							}
							else
							{
								this.Rxjh_X = X - (float)num2;
								this.Rxjh_Y = Y - (float)num3;
							}
						}
					}
					sendingClass.Write(this.Rxjh_X);
					sendingClass.Write(this.Rxjh_Y);
					sendingClass.Write(this.Rxjh_Z);
					sendingClass.Write4(-1);
					bool flag4 = this.FLD_PID == 5;
					if (flag4)
					{
						sendingClass.Write4(0);
					}
					else
					{
						sendingClass.Write4(RNG.Next(0, 2));
					}
					sendingClass.Write((float)num2);
					sendingClass.Write4(this.Rxjh_HP);
					sendingClass.Write(this.Rxjh_X);
					sendingClass.Write(this.Rxjh_Z);
					sendingClass.Write(this.Rxjh_Y);
					this.SendCurrentRangeBroadcastData(sendingClass, 29696, this.FLD_INDEX);
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, string.Concat(new object[] { "GuiDi_DiDongSoLieu   error", this.FLD_PID, "|", this.Name, "   ", ex.Message }));
			}
		}

		// Token: 0x0600090B RID: 2315 RVA: 0x0005E880 File Offset: 0x0005CA80
		public void GuiDi_DiDongSoLieu_New(float x, float y, int sl, int Type_Move, float oldx = -99999f, float oldy = -99999f)
		{
			bool flag = World.jlMsg == 1;
			if (flag)
			{
				Form1.WriteLine(0, "NpcClass_GuiDi_DiDongSoLieu");
			}
			try
			{
				using (SendingClass sendingClass = new SendingClass())
				{
					float num = this.Rxjh_X;
					float num2 = this.Rxjh_Y;
					bool flag2 = oldx != -99999f && oldy != -99999f;
					if (flag2)
					{
						num = oldx;
						num2 = oldy;
					}
					Random random = new Random(World.GetRandomSeed());
					int num3 = random.Next(0, 4);
					double num4 = random.NextDouble() * (double)sl;
					double num5 = random.NextDouble() * (double)sl;
					bool flag3 = num3 == 0;
					if (flag3)
					{
						this.Rxjh_X = x + (float)num4;
						this.Rxjh_Y = y + (float)num5;
					}
					else
					{
						bool flag4 = num3 == 1;
						if (flag4)
						{
							this.Rxjh_X = x - (float)num4;
							this.Rxjh_Y = y + (float)num5;
						}
						else
						{
							bool flag5 = num3 == 2;
							if (flag5)
							{
								this.Rxjh_X = x + (float)num4;
								this.Rxjh_Y = y - (float)num5;
							}
							else
							{
								this.Rxjh_X = x - (float)num4;
								this.Rxjh_Y = y - (float)num5;
							}
						}
					}
					sendingClass.Write(this.Rxjh_X);
					sendingClass.Write(this.Rxjh_Y);
					sendingClass.Write(this.Rxjh_Z);
					sendingClass.Write4(-1);
					sendingClass.Write4(Type_Move);
					sendingClass.Write((float)num4);
					sendingClass.Write4(this.Rxjh_HP);
					bool flag6 = World.GameVersion >= 15.0;
					if (flag6)
					{
						sendingClass.Write(num);
						sendingClass.Write(this.Rxjh_Z);
						sendingClass.Write(num2);
					}
					this.SendCurrentRangeBroadcastData(sendingClass, 29696, this.FLD_INDEX);
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, string.Concat(new object[] { "NpcClass_GuiDi_DiDongSoLieu_New Error", this.FLD_PID, "|", this.Name, " ", ex.Message }));
			}
		}

		// Token: 0x0600090C RID: 2316 RVA: 0x0005EAD4 File Offset: 0x0005CCD4
		public void GuiDi_CongKichSoLieu(int CongKichLuc, int CongKichLoaiHinh, int CharacterFullServerID, int KhoiPhuc_LaChan)
		{
			try
			{
				using (SendingClass sendingClass = new SendingClass())
				{
					sendingClass.Write4(CharacterFullServerID);
					sendingClass.Write2(1);
					sendingClass.Write2(0);
					sendingClass.Write4(CongKichLuc);
					sendingClass.Write4(19356438);
					sendingClass.Write4(0);
					sendingClass.Write4(0);
					sendingClass.Write4(0);
					sendingClass.Write4(KhoiPhuc_LaChan);
					sendingClass.Write4(0);
					sendingClass.Write4(0);
					sendingClass.Write4(0);
					sendingClass.Write4(0);
					sendingClass.Write4(0);
					sendingClass.Write4(CongKichLoaiHinh);
					sendingClass.Write(this.Rxjh_X);
					sendingClass.Write(15f);
					sendingClass.Write(this.Rxjh_Y);
					sendingClass.Write(0);
					sendingClass.Write(0);
					sendingClass.Write(1);
					sendingClass.Write2(0);
					sendingClass.Write4(0);
					sendingClass.Write4(0);
					sendingClass.Write4(0);
					sendingClass.Write4(0);
					sendingClass.Write4(0);
					sendingClass.Write4(0);
					sendingClass.Write4(-1);
					sendingClass.Write4(0);
					sendingClass.Write4(0);
					sendingClass.Write4(0);
					sendingClass.Write4(0);
					sendingClass.Write4(0);
					sendingClass.Write4(0);
					sendingClass.Write4(0);
					sendingClass.Write4(0);
					sendingClass.Write4(0);
					sendingClass.Write4(0);
					Converter.ToString(sendingClass.ToArray3());
					this.SendCurrentRangeBroadcastData(sendingClass, 3072, this.FLD_INDEX);
				}
			}
			catch (Exception ex)
			{
				string[] array = new string[6];
				array[0] = "GuiDi_CongKichSoLieu   error";
				array[1] = this.FLD_PID.ToString();
				array[2] = "|";
				array[3] = this.Name;
				array[4] = "   ";
				string[] array2 = array;
				array2[5] = ((ex != null) ? ex.ToString() : null);
				Form1.WriteLine(1, string.Concat(array2));
			}
		}

        // Token: 0x0600090D RID: 2317 RVA: 0x0005ECF8 File Offset: 0x0005CEF8
        //public void SendCurrentRangeBroadcastData(SendingClass pak, int id, int wordid)
        //{
        //	try
        //	{
        //		bool flag = this.PlayList != null;
        //		if (flag)
        //		{
        //			foreach (Players players in this.PlayList.Values)
        //			{
        //				bool flag2 = players.Client != null && players.Client.Running;
        //				if (flag2)
        //				{
        //					bool flag3 = !players.Client.TreoMay;
        //					if (flag3)
        //					{
        //						players.Client.SendPak(pak, id, wordid);
        //					}
        //				}
        //				else
        //				{
        //					bool flag4 = this.Contains(players);
        //					if (flag4)
        //					{
        //						this.PlayList.Remove(players.CharacterFullServerID);
        //					}
        //					bool flag5 = players.NpcList != null && players.NpcList.Count > 0;
        //					if (flag5)
        //					{
        //						foreach (NpcClass npcClass in players.NpcList.Values)
        //						{
        //							bool flag6 = npcClass.Contains(players);
        //							if (flag6)
        //							{
        //								npcClass.PlayList.Remove(players.CharacterFullServerID);
        //							}
        //						}
        //					}
        //					bool flag7 = players.Client != null;
        //					if (flag7)
        //					{
        //						Form1.WriteLine(2, string.Concat(new string[] { "NPCTransmit当前范围QuangBaSoLieu   删除卡号人物：[", players.Userid, "]   [", players.UserName, "]" }));
        //						players.Client.Dispose();
        //						Form1.WriteLine(100, "Disconnected![Mã dis 04]");
        //						logo.logdis("Disconnected![Mã dis 04]");
        //					}
        //				}
        //			}
        //		}
        //	}
        //	catch (Exception ex)
        //	{
        //		Form1.WriteLine(1, "NPCQuangBaSoLieu   error3：" + ((ex != null) ? ex.ToString() : null));
        //	}
        //}
        //public void SendCurrentRangeBroadcastData(SendingClass pak, int id, int wordid)
        //{
        //    try
        //    {
        //        if (this.PlayList == null)
        //        {
        //            Form1.WriteLine(1, "PlayList is null. Không thể gửi dữ liệu.");
        //            return;
        //        }

        //        foreach (Players players in this.PlayList.Values)
        //        {
        //            if (players?.Client != null && players.Client.Running)
        //            {
        //                if (!players.Client.TreoMay)
        //                {
        //                    players.Client.SendPak(pak, id, wordid);
        //                    Form1.WriteLine(1, $"Dữ liệu đã được gửi tới client của người chơi {players.UserName}.");
        //                }
        //            }
        //            else
        //            {
        //                // Nếu client không hợp lệ, loại bỏ người chơi này khỏi danh sách PlayList
        //                if (this.Contains(players))
        //                {
        //                    this.PlayList.Remove(players.CharacterFullServerID);
        //                    Form1.WriteLine(1, $"Người chơi {players.UserName} đã bị loại bỏ khỏi PlayList do không hợp lệ.");
        //                }

        //                // Kiểm tra và loại bỏ NPC khỏi danh sách người chơi (nếu có)
        //                if (players.NpcList != null && players.NpcList.Count > 0)
        //                {
        //                    foreach (NpcClass npcClass in players.NpcList.Values)
        //                    {
        //                        if (npcClass.Contains(players))
        //                        {
        //                            npcClass.PlayList.Remove(players.CharacterFullServerID);
        //                            Form1.WriteLine(1, $"Người chơi {players.UserName} đã bị loại bỏ khỏi danh sách NPC {npcClass.Name}.");
        //                        }
        //                    }
        //                }

        //                if (players.Client != null)
        //                {
        //                    Form1.WriteLine(2, $"NPCTransmit当前范围QuangBaSoLieu   删除卡号人物：[{players.Userid}]   [{players.UserName}]");
        //                    players.Client.Dispose();
        //                    Form1.WriteLine(100, "Disconnected![Mã dis 04]");
        //                    logo.logdis("Disconnected![Mã dis 04]");
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Form1.WriteLine(1, "NPCQuangBaSoLieu error: " + ex.ToString());
        //    }
        //}
        public void SendCurrentRangeBroadcastData(SendingClass pak, int id, int wordid)
        {
            try
            {
                if (this.PlayList == null)
                {
                    return;
                }

                foreach (Players players in this.PlayList.Values)
                {
                    if (players?.Client != null && players.Client.Running)
                    {
                        if (!players.Client.TreoMay)
                        {
                            players.Client.SendPak(pak, id, wordid);
                        }
                    }
                    else
                    {
                        if (this.Contains(players))
                        {
                            this.PlayList.Remove(players.CharacterFullServerID);
                        }

                        if (players.NpcList != null && players.NpcList.Count > 0)
                        {
                            foreach (NpcClass npcClass in players.NpcList.Values)
                            {
                                if (npcClass.Contains(players))
                                {
                                    npcClass.PlayList.Remove(players.CharacterFullServerID);
                                }
                            }
                        }

                        if (players.Client != null)
                        {
                            players.Client.Dispose();
                            logo.logdis("Disconnected![Mã dis 04]");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Form1.WriteLine(1, "NPCQuangBaSoLieu error: " + ex.ToString());
            }
        }


        // Token: 0x0600090E RID: 2318 RVA: 0x0005EF1C File Offset: 0x0005D11C
        //      public void LamMoiTuVongSoLieu()
        //{
        //	try
        //	{
        //		bool flag = !this.NPCDeath;
        //		if (flag)
        //		{
        //			this.NPCDeath = true;
        //			bool quaiXuatHien_DuyNhatMotLan = this._QuaiXuatHien_DuyNhatMotLan;
        //			if (quaiXuatHien_DuyNhatMotLan)
        //			{
        //				bool flag2 = this.PlayCw != null;
        //				if (flag2)
        //				{
        //					this.PlayCw = null;
        //				}
        //				this.Play_null();
        //				this.QuangBa_NPCDeathSoLieu();
        //				this.Dispose();
        //			}
        //			else
        //			{
        //				bool flag3 = World.NPC_Action_New != 0;
        //				if (flag3)
        //				{
        //					this.enableNpcAttack = false;
        //					this.enableNpcMove = false;
        //				}
        //				else
        //				{
        //					bool flag4 = this.AutomaticAttack != null;
        //					if (flag4)
        //					{
        //						this.AutomaticAttack.Enabled = false;
        //					}
        //					bool flag5 = this.AutomaticMove != null;
        //					if (flag5)
        //					{
        //						this.AutomaticMove.Enabled = false;
        //					}
        //				}
        //				bool flag6 = this.TuDongHoiSinh != null;
        //				if (flag6)
        //				{
        //					this.TuDongHoiSinh.Interval = (double)(this.FLD_NEWTIME * 1000);
        //					this.TuDongHoiSinh.Enabled = true;
        //				}
        //				else
        //				{
        //					this.TuDongHoiSinh = new Timer((double)(this.FLD_NEWTIME * 1000));
        //					this.TuDongHoiSinh.Elapsed += this.TuDongHoiSinhEvent;
        //					this.TuDongHoiSinh.Enabled = true;
        //				}
        //				bool flag7 = this.PlayCw != null;
        //				if (flag7)
        //				{
        //					this.PlayCw = null;
        //				}
        //				this.Play_null();
        //				this.QuangBa_NPCDeathSoLieu();
        //			}
        //		}
        //	}
        //	catch (Exception ex)
        //	{
        //		Form1.WriteLine(1, string.Concat(new object[] { "LamMoiTuVongSoLieu   error", this.FLD_PID, "|", this.Name, "   ", ex.Message }));
        //	}
        //}
        public void LamMoiTuVongSoLieu()
        {
            try
            {
                if (!this.NPCDeath)
                {
                    this.NPCDeath = true;
                  //  Form1.WriteLine(1, $"NPC {this.Name} (PID: {this.FLD_PID}) đã chết.");

                    if (this._QuaiXuatHien_DuyNhatMotLan)
                    {
                        if (this.PlayCw != null)
                        {
                            this.PlayCw = null;
                        }

                        this.Play_null();
                        this.QuangBa_NPCDeathSoLieu();
                        this.Dispose();
                    }
                    else
                    {
                        if (World.NPC_Action_New != 0)
                        {
                            this.enableNpcAttack = false;
                            this.enableNpcMove = false;
                        }
                        else
                        {
                            if (this.AutomaticAttack != null)
                            {
                                this.AutomaticAttack.Enabled = false;
                            }
                            if (this.AutomaticMove != null)
                            {
                                this.AutomaticMove.Enabled = false;
                            }
                        }

                        if (this.TuDongHoiSinh != null)
                        {
                            this.TuDongHoiSinh.Interval = this.FLD_NEWTIME * 2000;
                            this.TuDongHoiSinh.Enabled = true;
                        }
                        else
                        {
                            this.TuDongHoiSinh = new Timer(this.FLD_NEWTIME * 2000);
                            this.TuDongHoiSinh.Elapsed += this.TuDongHoiSinhEvent;
                            this.TuDongHoiSinh.Enabled = true;
                        }

                        if (this.PlayCw != null)
                        {
                            this.PlayCw = null;
                        }

                        this.Play_null();
                        this.QuangBa_NPCDeathSoLieu();
                    }
                }
            }
            catch (Exception ex)
            {
                Form1.WriteLine(1, $"LamMoiTuVongSoLieu error: {this.FLD_PID} | {this.Name} | {ex.Message}");
            }
        }


        // Token: 0x0600090F RID: 2319 RVA: 0x0005F0F0 File Offset: 0x0005D2F0
        //      public void GuiDiHaiThuocSoLieu()
        //{
        //	bool flag = this.IsNpc == 2;
        //	if (flag)
        //	{
        //		bool flag2 = this.TuDongHoiSinh != null;
        //		if (flag2)
        //		{
        //			this.TuDongHoiSinh.Interval = (double)(this.FLD_NEWTIME * 1000);
        //			this.TuDongHoiSinh.Enabled = true;
        //		}
        //		else
        //		{
        //			this.TuDongHoiSinh = new Timer((double)(this.FLD_NEWTIME * 1000));
        //			this.TuDongHoiSinh.Elapsed += this.TuDongHoiSinhEvent;
        //			this.TuDongHoiSinh.Enabled = true;
        //		}
        //		this.PlayCw = null;
        //		this.Play_null();
        //		this.QuangBa_NPCDeathSoLieu();
        //	}
        //}
        public void GuiDiHaiThuocSoLieu()
        {
            if (this.IsNpc == 2)
            {
                try
                {
                    if (this.TuDongHoiSinh != null)
                    {
                        this.TuDongHoiSinh.Interval = this.FLD_NEWTIME * 2000;
                        this.TuDongHoiSinh.Enabled = true;
                    }
                    else
                    {
                        this.TuDongHoiSinh = new Timer(this.FLD_NEWTIME * 2000);
                        this.TuDongHoiSinh.Elapsed += this.TuDongHoiSinhEvent;
                        this.TuDongHoiSinh.Enabled = true;
                    }

                    this.PlayCw = null;
                    this.Play_null();
                    this.QuangBa_NPCDeathSoLieu();
                }
                catch (Exception ex)
                {
                    Form1.WriteLine(1, $"GuiDiHaiThuocSoLieu error: {this.FLD_PID} | {this.Name} | {ex.Message}");
                }
            }
        }

        // Token: 0x06000910 RID: 2320 RVA: 0x0005F19C File Offset: 0x0005D39C
        //      public void GuiDuLieu_TuVong_MotLanCuaQuaiVat()
        //{
        //	try
        //	{
        //		this.AbnormalStatusList();
        //		this.EndAbnormalBloodDropStatusList();
        //		bool flag = this.IsNpc != 1 && !this.NPCDeath;
        //		if (flag)
        //		{
        //			bool flag2 = this.PlayCw != null;
        //			if (flag2)
        //			{
        //				this.PlayCw = null;
        //			}
        //			this.Play_null();
        //			this.QuangBa_NPCDeathSoLieu();
        //			this.Dispose();
        //		}
        //	}
        //	catch (Exception ex)
        //	{
        //		Form1.WriteLine(1, string.Concat(new object[] { "GuiDiTuVongSoLieu   error", this.FLD_PID, "|", this.Name, "   ", ex.Message }));
        //	}
        //}
        public void GuiDuLieu_TuVong_MotLanCuaQuaiVat()
        {
            try
            {
                this.AbnormalStatusList();
                this.EndAbnormalBloodDropStatusList();

                if (this.IsNpc != 1 && !this.NPCDeath)
                {
                    if (this.PlayCw != null)
                    {
                        this.PlayCw = null;
                    }

                    this.Play_null();
                    this.QuangBa_NPCDeathSoLieu();
                    this.Dispose();
                }
            }
            catch (Exception ex)
            {
                Form1.WriteLine(1, $"GuiDuLieu_TuVong_MotLanCuaQuaiVat error: {this.FLD_PID} | {this.Name} | {ex.Message}");
            }
        }

        // Token: 0x06000911 RID: 2321 RVA: 0x0005F264 File Offset: 0x0005D464
        public void GuiDiTuVongSoLieu(int UserWorldId)
		{
			int num = 0;
			Players players;
			bool flag = this.PlayList.TryGetValue(UserWorldId, out players);
			if (flag)
			{
				try
				{
					foreach (X_Nhiem_Vu_Loai x_Nhiem_Vu_Loai in players.NhiemVu.Values)
					{
						foreach (X_Nhiem_Vu_Giai_Doan_Loai x_Nhiem_Vu_Giai_Doan_Loai in x_Nhiem_Vu_Loai.NhiemVu_GiaiDoan)
						{
							bool flag2 = x_Nhiem_Vu_Giai_Doan_Loai.GiaiDoan_TrangThai == 1 && x_Nhiem_Vu_Giai_Doan_Loai.GiaiDoanCanVatPham_.Count > 0;
							if (flag2)
							{
								int num2 = 15;
								X_Nhiem_Vu_Loai rw = new X_Nhiem_Vu_Loai().GetRW(x_Nhiem_Vu_Loai.RwID);
								foreach (X_Nhiem_Vu_Giai_Doan_Loai x_Nhiem_Vu_Giai_Doan_Loai2 in rw.NhiemVu_GiaiDoan)
								{
									bool flag3 = x_Nhiem_Vu_Giai_Doan_Loai2.GiaiDoanID == x_Nhiem_Vu_Giai_Doan_Loai.GiaiDoanID;
									if (flag3)
									{
										num2 = x_Nhiem_Vu_Giai_Doan_Loai2.MucDo_KhoKhan;
										x_Nhiem_Vu_Giai_Doan_Loai.GiaiDoanCanVatPham_ = x_Nhiem_Vu_Giai_Doan_Loai2.GiaiDoanCanVatPham_;
										break;
									}
								}
								num = x_Nhiem_Vu_Loai.RwID;
								bool flag4 = num == 45 && 15062 == this.FLD_PID;
								if (flag4)
								{
									players.SetUpQuestItems(900000099, 1);
								}
								bool flag5 = num == 46 && 15072 == this.FLD_PID;
								if (flag5)
								{
									players.SetUpQuestItems(900000101, 1);
								}
								foreach (X_Giai_Doan_Can_Vat_Pham_Loai x_Giai_Doan_Can_Vat_Pham_Loai in x_Nhiem_Vu_Giai_Doan_Loai.GiaiDoanCanVatPham_.Values)
								{
									bool flag6 = x_Giai_Doan_Can_Vat_Pham_Loai.QuaiVat_ID == this.FLD_PID && !players.CheckItem(x_Giai_Doan_Can_Vat_Pham_Loai.VatPham_ID, x_Giai_Doan_Can_Vat_Pham_Loai.TongSoVatPham) && RNG.Next(1, 100) >= num2;
									if (flag6)
									{
										players.SetUpQuestItems(x_Giai_Doan_Can_Vat_Pham_Loai.VatPham_ID, 1);
										X_To_Doi_Class x_To_Doi_Class = null;
										bool flag7 = players.TeamID != 0 && players.TeamingStage == 2 && World.WPT.TryGetValue(players.TeamID, out x_To_Doi_Class);
										if (flag7)
										{
											foreach (Players players2 in x_To_Doi_Class.PT_NguoiChoi.Values)
											{
												bool flag8 = this.FindPlayers(1000, players2) && players2.NhanVat_HP > 0 && !players2.PlayerTuVong && players.CharacterFullServerID != players2.CharacterFullServerID;
												if (flag8)
												{
													foreach (X_Nhiem_Vu_Loai x_Nhiem_Vu_Loai2 in players2.NhiemVu.Values)
													{
														foreach (X_Nhiem_Vu_Giai_Doan_Loai x_Nhiem_Vu_Giai_Doan_Loai3 in x_Nhiem_Vu_Loai2.NhiemVu_GiaiDoan)
														{
															bool flag9 = x_Nhiem_Vu_Giai_Doan_Loai3.GiaiDoanCanVatPham_.Count > 0 && x_Nhiem_Vu_Giai_Doan_Loai3.GiaiDoan_TrangThai == 1;
															if (flag9)
															{
																foreach (X_Nhiem_Vu_Giai_Doan_Loai x_Nhiem_Vu_Giai_Doan_Loai4 in rw.NhiemVu_GiaiDoan)
																{
																	bool flag10 = x_Nhiem_Vu_Giai_Doan_Loai4.GiaiDoanID == x_Nhiem_Vu_Giai_Doan_Loai3.GiaiDoanID;
																	if (flag10)
																	{
																		x_Nhiem_Vu_Giai_Doan_Loai3.GiaiDoanCanVatPham_ = x_Nhiem_Vu_Giai_Doan_Loai4.GiaiDoanCanVatPham_;
																		break;
																	}
																}
																foreach (X_Giai_Doan_Can_Vat_Pham_Loai x_Giai_Doan_Can_Vat_Pham_Loai2 in x_Nhiem_Vu_Giai_Doan_Loai3.GiaiDoanCanVatPham_.Values)
																{
																	bool flag11 = x_Giai_Doan_Can_Vat_Pham_Loai2.QuaiVat_ID == this.FLD_PID && !players2.CheckItem(x_Giai_Doan_Can_Vat_Pham_Loai2.VatPham_ID, x_Giai_Doan_Can_Vat_Pham_Loai2.TongSoVatPham);
																	if (flag11)
																	{
																		players2.SetUpQuestItems(x_Giai_Doan_Can_Vat_Pham_Loai2.VatPham_ID, 1);
																	}
																}
															}
														}
													}
												}
											}
										}
									}
								}
							}
						}
					}
				}
				catch (Exception ex)
				{
					Form1.WriteLine(2, string.Concat(new object[] { "掉落NhiemVu_VatPhamerror   QuaiVat_ID-", this.FLD_PID, "|NhiemVuID-", num, "|", ex.Message }));
				}
				try
				{
					this.AbnormalStatusList();
					this.EndAbnormalBloodDropStatusList();
					bool flag12 = this.IsNpc != 1 && !this.NPCDeath;
					if (flag12)
					{
						bool flag13 = this.Rxjh_Map == 40101;
						if (flag13)
						{
							bool flag14 = this.FLD_PID == 15371;
							if (flag14)
							{
								string text = "";
								string text2 = "";
								bool flag15 = this.ThanMaDaiChien == "KeyMa_Nam";
								if (flag15)
								{
									World.TMDC_Ma_CoQuan_Nam = 0;
									text2 = "[Phe Ma]";
									text = "[Cửa Nam]";
									World.AddNpc(805, this.Rxjh_X, this.Rxjh_Y, 40101, "Ma_Move_Nam", 0f, 0f, 0);
								}
								else
								{
									bool flag16 = this.ThanMaDaiChien == "KeyMa_Bac";
									if (flag16)
									{
										World.TMDC_Ma_CoQuan_Bac = 0;
										text2 = "[Phe Ma]";
										text = "[Cửa Bắc]";
										World.AddNpc(805, this.Rxjh_X, this.Rxjh_Y, 40101, "Ma_Move_Bac", 0f, 0f, 0);
									}
									else
									{
										bool flag17 = this.ThanMaDaiChien == "KeyMa_Dong";
										if (flag17)
										{
											World.TMDC_Ma_CoQuan_Dong = 0;
											text2 = "[Phe Ma]";
											text = "[Cửa Đông]";
											World.AddNpc(805, this.Rxjh_X, this.Rxjh_Y, 40101, "Ma_Move_Dong", 0f, 0f, 0);
										}
										else
										{
											bool flag18 = this.ThanMaDaiChien == "KeyMa_Tay";
											if (flag18)
											{
												World.TMDC_Ma_CoQuan_Tay = 0;
												text2 = "[Phe Ma]";
												text = "[Cửa Tây]";
												World.AddNpc(805, this.Rxjh_X, this.Rxjh_Y, 40101, "Ma_Move_Tay", 0f, 0f, 0);
											}
											else
											{
												bool flag19 = this.ThanMaDaiChien == "KeyThan_Nam";
												if (flag19)
												{
													World.TMDC_Than_CoQuan_Nam = 0;
													text2 = "[Phe Thần]";
													text = "[Cửa Nam]";
													World.AddNpc(805, this.Rxjh_X, this.Rxjh_Y, 40101, "Than_Move_Nam", 0f, 0f, 0);
												}
												else
												{
													bool flag20 = this.ThanMaDaiChien == "KeyThan_Bac";
													if (flag20)
													{
														World.TMDC_Than_CoQuan_Bac = 0;
														text2 = "[Phe Thần]";
														text = "[Cửa Bắc]";
														World.AddNpc(805, this.Rxjh_X, this.Rxjh_Y, 40101, "Than_Move_Bac", 0f, 0f, 0);
													}
													else
													{
														bool flag21 = this.ThanMaDaiChien == "KeyThan_Dong";
														if (flag21)
														{
															World.TMDC_Than_CoQuan_Dong = 0;
															text2 = "[Phe Thần]";
															text = "[Cửa Đông]";
															World.AddNpc(805, this.Rxjh_X, this.Rxjh_Y, 40101, "Than_Move_Dong", 0f, 0f, 0);
														}
														else
														{
															bool flag22 = this.ThanMaDaiChien == "KeyThan_Tay";
															if (flag22)
															{
																World.TMDC_Than_CoQuan_Tay = 0;
																text2 = "[Phe Thần]";
																text = "[Cửa Tây]";
																World.AddNpc(805, this.Rxjh_X, this.Rxjh_Y, 40101, "Than_Move_Tay", 0f, 0f, 0);
															}
														}
													}
												}
											}
										}
									}
								}
								foreach (Players players3 in World.allConnectedChars.Values)
								{
									bool flag23 = players3.NhanVatToaDo_BanDo == 40101;
									if (flag23)
									{
										bool flag24 = text2 == "[Phe Thần]";
										if (flag24)
										{
											bool flag25 = players3.ThanMaDaiChien_PlayerTeam == 1;
											if (flag25)
											{
												players3.HeThongNhacNho(text + " đã bị phá huỷ nhanh chóng đến phòng thủ!!!", 7, "");
											}
											else
											{
												players3.HeThongNhacNho(text + " của địch đã bị phá huỷ, nhanh chóng tấn công!!!", 7, "");
											}
										}
										else
										{
											bool flag26 = text2 == "[Phe Ma]";
											if (flag26)
											{
												bool flag27 = players3.ThanMaDaiChien_PlayerTeam == 2;
												if (flag27)
												{
													players3.HeThongNhacNho(text + " đã bị phá huỷ nhanh chóng đến phòng thủ!!!", 7, "");
												}
												else
												{
													players3.HeThongNhacNho(text + " của địch đã bị phá huỷ, nhanh chóng tấn công!!!", 7, "");
												}
											}
										}
									}
								}
							}
							bool flag28 = this.FLD_PID == 16271;
							if (flag28)
							{
								bool flag29 = World.ThanMaDaiChien_WinerTeam == 0;
								if (flag29)
								{
									World.ThanMaDaiChien_WinerTeam = 1;
								}
							}
							else
							{
								bool flag30 = this.FLD_PID == 16270 && World.ThanMaDaiChien_WinerTeam == 0;
								if (flag30)
								{
									World.ThanMaDaiChien_WinerTeam = 2;
								}
							}
						}
						bool flag31 = this.Rxjh_Map == 3101 && this.PhongHoThanDienPoint != 0;
						if (flag31)
						{
							players.Player_PhongHoThanDien_DiemSo += this.PhongHoThanDienPoint;
						}
						bool flag32 = this.FLD_BOSS == 1;
						if (flag32)
						{
							bool flag33 = World.allConnectedChars.TryGetValue(this.BossPlayerWid, out players) && this.FindPlayers(1000, players);
							if (flag33)
							{
								bool flag34 = this.Rxjh_Map == 801;
								if (flag34)
								{
									this.Boss_BaoSuat_VatPham(null);
								}
								else
								{
									bool flag35 = this.FLD_FreeDrop != 0;
									if (flag35)
									{
										this.Boss_BaoSuat_VatPham(null);
									}
									else
									{
										this.Boss_BaoSuat_VatPham(players);
									}
								}
							}
							bool flag36 = World.WorldBoss_Process == 2 && this.FLD_PID == World.WorldBoss_BossID;
							if (flag36)
							{
								World.WorldBoss_LastHitName = players.UserName;
								World.WorldBoss_BossStatus = -1;
							}
							bool flag37 = this.TBKillBoss == 0;
							if (flag37)
							{
								goto IL_EC6;
							}
							World.GuiThongBao(string.Concat(new object[]
							{
								"Boss [",
								this.Name,
								"] tại : [",
								X_Toa_Do_Class.DatDuocTenBanDo_Unicode(X_Toa_Do_Class.getname(this.Rxjh_Map)),
								"] : (",
								Convert.ToInt32(this.Rxjh_X),
								",",
								Convert.ToInt32(this.Rxjh_Y),
								") bởi [",
								players.UserName,
								"]"
							}));
							using (IEnumerator<Players> enumerator11 = World.allConnectedChars.Values.GetEnumerator())
							{
								while (enumerator11.MoveNext())
								{
									Players players4 = enumerator11.Current;
									players4.HeThongNhacNho(string.Concat(new object[]
									{
										"Boss [",
										this.Name,
										"] tại : [",
										X_Toa_Do_Class.DatDuocTenBanDo_Unicode(X_Toa_Do_Class.getname(this.Rxjh_Map)),
										"] : (",
										Convert.ToInt32(this.Rxjh_X),
										",",
										Convert.ToInt32(this.Rxjh_Y),
										") bởi [",
										players.UserName,
										"]"
									}), 22, "");
								}
								goto IL_EC6;
							}
						}
						bool flag38 = this.PlayList.TryGetValue(UserWorldId, out players);
						if (flag38)
						{
							bool flag39 = players.MasterData.TID != -1 && players.Player_Level - this.Level < 5;
							if (flag39)
							{
								X_Su_Do_Loai masterData = players.MasterData;
								int styhd = masterData.STYHD;
								masterData.STYHD = styhd + 1;
								players.Update_KinhNghiem_Sudo();
							}
							bool flag40 = players.Player_Level - this.Level < World.LayDuoc_KinhNghiem_CapDo_ChenhLech || this.FLD_BOSS != 0;
							if (flag40)
							{
								this.BaoSuat_VatPham(players);
							}
							bool flag41 = World.BatTat_RoiVatPham_Event != 0;
							if (flag41)
							{
								string[] array = World.GioiHanLevelQuai_RoiEvent.Split(new char[] { ',' });
								bool flag42 = this.Level >= int.Parse(array[0]) && this.Level <= int.Parse(array[1]);
								if (flag42)
								{
									int num3 = new Random(World.GetRandomSeed()).Next(0, 100000);
									bool flag43 = players.Player_Level - this.Level <= World.GioiHanChenhLechLevel_RoiEvent && this.Level - players.Player_Level <= World.GioiHanChenhLechLevel_RoiEvent && num3 < World.Rate_RoiVatPham_Event;
									if (flag43)
									{
										this.RoiRaVatPhamEvent(World.RoiVatPham_EventID, 1, 0, players);
									}
								}
							}
							bool flag44 = World.ServerName_SourceCode == "HK-HoaLong";
							if (flag44)
							{
								int num4 = new Random(World.GetRandomSeed()).Next(0, 100000);
								bool flag45 = players.Player_Level - this.Level <= World.GioiHanChenhLechLevel_RoiEvent && this.Level - players.Player_Level <= World.GioiHanChenhLechLevel_RoiEvent;
								if (flag45)
								{
									int num5 = (int)((double)this.Level * World.ThamSo_Level_Quai);
									int rate_RoiVatPham_Event = World.Rate_RoiVatPham_Event;
									bool flag46 = num4 < rate_RoiVatPham_Event;
									if (flag46)
									{
										this.RoiRaVatPhamEvent(1000001058, 1, 0, players);
									}
								}
							}
							bool flag47 = this.FLD_QItemDrop != 0 && players.Player_NhiemVuDaTau_ID != 0 && this.FLD_QItemDrop == players.Player_NhiemVuDaTau.FLD_ItemRequest;
							if (flag47)
							{
								int num6 = new Random(World.GetRandomSeed()).Next(0, 10000);
								bool flag48 = num6 < this.FLD_QDropPP;
								if (flag48)
								{
									int num7 = players.Find_Package_Empty(players);
									bool flag49 = num7 != -1;
									if (flag49)
									{
										players.AddItemOptions(this.FLD_QItemDrop, num7, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);
									}
								}
							}
						}
						else
						{
							Math.Abs(this.PlayCw.Playe.Player_Level - this.Level);
							bool flag50 = UserWorldId > 40000 && this.PlayCw != null && this.PlayCw.Playe != null && this.PlayCw.Playe.Player_Level - this.Level < World.LayDuoc_KinhNghiem_CapDo_ChenhLech;
							if (flag50)
							{
								this.BaoSuat_VatPham(this.PlayCw.Playe);
							}
							else
							{
								this.BaoSuat_VatPham(null);
							}
						}
						IL_EC6:
						foreach (Players players5 in World.allConnectedChars.Values)
						{
							Players players6;
							bool flag51 = World.allConnectedChars.TryGetValue(UserWorldId, out players6);
							if (flag51)
							{
								bool flag52 = this.FLD_PID == 16430;
								if (flag52)
								{
									players5.ThienMaThanCungCuaChinhThanhDaMoRa();
									World.ThienMaThanCungDaiMon_PhaiChangTuVong = 1;
								}
								bool flag53 = this.FLD_PID == 16431;
								if (flag53)
								{
									players5.ThienMaThanCungCuaThanhDong_DaMo();
									World.ThienMaThanCungDaiMon_PhaiChangTuVong = 1;
								}
								bool flag54 = this.FLD_PID == 16435;
								if (flag54)
								{
									DBA.ExeSqlCommand("DELETE FROM CongThanhChien_ThanhChu");
									players6.ThienMaThanCungPhoTuongKichSat();
									players5.ThienMaThanCungCongThanhChienThangPacket(players6);
									players5.ThienMaThanCungPhoTuongKichSat_DiDong(players5);
									World.ThienMaThanCungPhoTuong_PhaiChangTuVong = 1;
								}
							}
						}
						this.NPCDeath = true;
						this.timeNpcRevival = DateTime.Now.AddSeconds((double)this.FLD_NEWTIME);
						bool flag55 = this.FLD_ROUND != 0;
						if (flag55)
						{
							this.NPCDeath = true;
							this.Play_null();
							this.QuangBa_NPCDeathSoLieu();
							Form1.WriteLine(2, "Kill Quái Trong Phó Bản Hàng Ma : " + this.FLD_INDEX.ToString());
						}
						else
						{
							bool quaiXuatHien_DuyNhatMotLan = this._QuaiXuatHien_DuyNhatMotLan;
							if (quaiXuatHien_DuyNhatMotLan)
							{
								bool flag56 = this.PlayCw != null;
								if (flag56)
								{
									this.PlayCw = null;
								}
								this.timeNpcRevival = DateTime.MinValue;
								this.Play_null();
								this.QuangBa_NPCDeathSoLieu();
								this.Dispose();
							}
							else
							{
								bool flag57 = World.NPC_Action_New != 0;
								if (flag57)
								{
									this.enableNpcAttack = false;
									this.enableNpcMove = true;
								}
								else
								{
									bool flag58 = this.AutomaticAttack != null;
									if (flag58)
									{
										this.AutomaticAttack.Enabled = false;
									}
									bool flag59 = this.AutomaticMove != null;
									if (flag59)
									{
										this.AutomaticMove.Enabled = true;
									}
								}
								bool flag60 = World.TheLucChien_Progress == 3 && (this._FLD_PID == 15121 || this._FLD_PID == 15122);
								if (flag60)
								{
									foreach (Players players7 in World.allConnectedChars.Values)
									{
										bool flag61 = players7.NhanVatToaDo_BanDo != 801 || (this.FLD_PID == 15121 && players7.Player_Zx == 1) || (this.FLD_PID == 15122 && players7.Player_Zx == 2);
										if (flag61)
										{
										}
									}
									bool flag62 = this._FLD_PID == 15121;
									if (flag62)
									{
										World.TheLucChien_ChinhPhai_DiemSo += World.TheLucChien_NPC_DiemSo;
									}
									else
									{
										World.TheLucChien_TaPhai_DiemSo += World.TheLucChien_NPC_DiemSo;
									}
								}
								bool flag63 = this.TuDongHoiSinh != null;
								if (flag63)
								{
									this.TuDongHoiSinh.Interval = (double)(this.FLD_NEWTIME * 2000);
									this.TuDongHoiSinh.Enabled = true;
								}
								else
								{
									this.TuDongHoiSinh = new Timer((double)(this.FLD_NEWTIME * 2000));
									this.TuDongHoiSinh.Elapsed += this.TuDongHoiSinhEvent;
									this.TuDongHoiSinh.Enabled = true;
								}
								bool flag64 = this.PlayCw != null;
								if (flag64)
								{
									this.PlayCw = null;
								}
								this.Play_null();
								this.QuangBa_NPCDeathSoLieu();
							}
						}
					}
				}
				catch (Exception ex2)
				{
					this.Play_null();
					this.QuangBa_NPCDeathSoLieu();
					bool quaiXuatHien_DuyNhatMotLan2 = this.QuaiXuatHien_DuyNhatMotLan;
					if (quaiXuatHien_DuyNhatMotLan2)
					{
						this.timeNpcRevival = DateTime.MinValue;
					}
					else
					{
						this.timeNpcRevival = DateTime.Now.AddSeconds((double)this.FLD_NEWTIME);
					}
					Form1.WriteLine(1, string.Concat(new object[] { "GuiDiTuVongSoLieu   error", this.FLD_PID, "|", this.Name, "   ", ex2.Message }));
				}
			}
		}

		// Token: 0x06000912 RID: 2322 RVA: 0x000606C8 File Offset: 0x0005E8C8
		public void GuiDi_PhanSatThuong_CongKichSoLieu(int CongKichLuc, int NhanVat_ID)
		{
			byte[] array = Converter.hexStringToByte("AA551200A42789000C002C0100000F0000000100000055AA");
			Buffer.BlockCopy(Buffer.GetBytes(this.FLD_INDEX), 0, array, 4, 2);
			Buffer.BlockCopy(Buffer.GetBytes(NhanVat_ID), 0, array, 10, 2);
			Buffer.BlockCopy(Buffer.GetBytes(CongKichLuc), 0, array, 18, 2);
			this.QuangBaSoLieu(array, array.Length);
		}

		// Token: 0x06000913 RID: 2323 RVA: 0x00060724 File Offset: 0x0005E924
		public byte[] RoiRaVatPham(DropClass drop, Players yxqname)
		{
			byte[] array3;
			try
			{
				int num = 0;
				long dbitmeId = RxjhClass.GetDBItmeId();
				byte[] array = new byte[World.KichThuoc_Cua1VatPham_TrongDatabase];
				byte[] bytes = Buffer.GetBytes(dbitmeId);
				byte[] array2 = new byte[56];
				ItmeClass itmeClass;
				bool flag = !World.Itme.TryGetValue(drop.FLD_PID, out itmeClass);
				if (flag)
				{
					array3 = null;
				}
				else
				{
					int fld_MAGIC = drop.FLD_MAGIC0;
					int num2 = drop.FLD_MAGIC1;
					int num3 = drop.FLD_MAGIC2;
					int num4 = drop.FLD_MAGIC3;
					int num5 = drop.FLD_MAGIC4;
					bool flag2 = itmeClass.FLD_QUESTITEM != 1;
					if (flag2)
					{
						try
						{
							num = 1;
							bool flag3 = itmeClass.FLD_RESIDE2 == 1 || itmeClass.FLD_RESIDE2 == 2 || itmeClass.FLD_RESIDE2 == 4 || itmeClass.FLD_RESIDE2 == 5 || itmeClass.FLD_RESIDE2 == 6;
							if (flag3)
							{
								bool flag4 = itmeClass.FLD_RESIDE2 == 6;
								if (flag4)
								{
									int optionItemDrop = World.GetOptionItemDrop(itmeClass.FLD_RESIDE2, itmeClass.FLD_LEVEL);
									num2 = optionItemDrop;
									num3 = optionItemDrop;
								}
								else
								{
									int optionItemDrop2 = World.GetOptionItemDrop(itmeClass.FLD_RESIDE2, itmeClass.FLD_LEVEL);
									num2 = optionItemDrop2;
									num3 = optionItemDrop2;
									num4 = optionItemDrop2;
									num5 = optionItemDrop2;
								}
							}
							bool droplog = World.Droplog;
							if (droplog)
							{
								Form1.WriteLine(4, string.Concat(new object[]
								{
									"VatPham掉落--VatPhamTen:", drop.FLD_NAME, "   ThuocTinh1[", drop.FLD_MAGIC0, "]ThuocTinh2[", drop.FLD_MAGIC1, "]ThuocTinh3[", drop.FLD_MAGIC2, "]ThuocTinh4[", drop.FLD_MAGIC3,
									"]ThuocTinh5[", drop.FLD_MAGIC4, "]"
								}));
							}
							bool flag5 = drop.CoMoThongBao == 1;
							if (flag5)
							{
								string text = string.Concat(new string[]
								{
									"Chuìc mýÌng ngýõÌi chõi[",
									yxqname.UserName,
									"]在->",
									X_Toa_Do_Class.getmapname(yxqname.NhanVatToaDo_BanDo),
									"<-",
									this.Name,
									"ThuDuoc->",
									drop.FLD_NAME,
									"<-"
								});
								World.conn.Transmit(string.Concat(new object[]
								{
									"DanhQuai_RoiHop|",
									22,
									"|",
									text,
									"|",
									World.ServerID
								}));
							}
							num = 2;
							Buffer.BlockCopy(Buffer.GetBytes(fld_MAGIC), 0, array2, 0, 4);
							num = 3;
							Buffer.BlockCopy(Buffer.GetBytes(num2), 0, array2, 4, 4);
							num = 4;
							Buffer.BlockCopy(Buffer.GetBytes(num3), 0, array2, 8, 4);
							num = 5;
							Buffer.BlockCopy(Buffer.GetBytes(num4), 0, array2, 12, 4);
							num = 6;
							Buffer.BlockCopy(Buffer.GetBytes(num5), 0, array2, 16, 4);
							num = 7;
							Buffer.BlockCopy(bytes, 0, array, 0, 4);
							num = 8;
							Buffer.BlockCopy(array2, 0, array, 16, 20);
							num = 9;
							Buffer.BlockCopy(Buffer.GetBytes(drop.FLD_PID), 0, array, 8, 4);
							num = 10;
							Buffer.BlockCopy(Buffer.GetBytes(1), 0, array, 12, 4);
							num = 11;
							bool flag6 = itmeClass.FLD_NJ > 0 && (itmeClass.FLD_RESIDE2 == 1 || itmeClass.FLD_RESIDE2 == 2 || itmeClass.FLD_RESIDE2 == 5 || itmeClass.FLD_RESIDE2 == 4 || itmeClass.FLD_RESIDE2 == 6);
							if (flag6)
							{
								Buffer.BlockCopy(Buffer.GetBytes(1000), 0, array, 60, 2);
							}
							num = 12;
						}
						catch (Exception ex)
						{
							Form1.WriteLine(1, string.Concat(new object[] { "RoiRaVatPham1   error   [ItemID : ", drop.FLD_PID, " - Error : ", num, "]", this.FLD_PID, "|", this.Name, "   ", ex.Message }));
							return null;
						}
						X_Mat_Dat_Vat_Pham_Loai x_Mat_Dat_Vat_Pham_Loai;
						try
						{
							bool flag7 = this.FLD_BOSS == 0;
							if (flag7)
							{
								x_Mat_Dat_Vat_Pham_Loai = new X_Mat_Dat_Vat_Pham_Loai(array, this.Rxjh_X, this.Rxjh_Y, this.Rxjh_Z, this.Rxjh_Map, yxqname, 0, 0);
							}
							else
							{
								Random random = new Random(World.GetRandomSeed());
								int num6 = random.Next(0, 2);
								double num7 = random.NextDouble() * 25.0;
								double num8 = random.NextDouble() * 25.0;
								bool flag8 = num6 == 0;
								if (flag8)
								{
									x_Mat_Dat_Vat_Pham_Loai = new X_Mat_Dat_Vat_Pham_Loai(array, this.Rxjh_X - (float)num7, this.Rxjh_Y - (float)num8, this.Rxjh_Z, this.Rxjh_Map, yxqname, 0, 0);
								}
								else
								{
									x_Mat_Dat_Vat_Pham_Loai = new X_Mat_Dat_Vat_Pham_Loai(array, this.Rxjh_X + (float)num7, this.Rxjh_Y + (float)num8, this.Rxjh_Z, this.Rxjh_Map, yxqname, 0, 0);
								}
							}
							bool flag9 = yxqname != null;
							if (flag9)
							{
								logo.logdrop(string.Concat(new object[]
								{
									"[", yxqname.Userid, "] [", yxqname.UserName, "] : ", dbitmeId, " - ", drop.FLD_NAME, " - ", drop.FLD_PID,
									" - ", drop.FLD_MAGIC0, " - ", drop.FLD_MAGIC1, " - ", drop.FLD_MAGIC2, " - ", drop.FLD_MAGIC3, " - ", drop.FLD_MAGIC4,
									" - "
								}));
							}
							else
							{
								logo.logdrop(string.Concat(new object[]
								{
									"[NULL : ", dbitmeId, " - ", drop.FLD_NAME, " - ", drop.FLD_PID, " - ", drop.FLD_MAGIC0, " - ", drop.FLD_MAGIC1,
									" - ", drop.FLD_MAGIC2, " - ", drop.FLD_MAGIC3, " - ", drop.FLD_MAGIC4, " - "
								}));
							}
							bool flag10 = x_Mat_Dat_Vat_Pham_Loai == null;
							if (flag10)
							{
								Form1.WriteLine(1, string.Concat(new object[] { "RoiRaVatPham2   error   ", this.FLD_PID, "|", this.Name }));
								return null;
							}
							X_Mat_Dat_Vat_Pham_Loai x_Mat_Dat_Vat_Pham_Loai2;
							bool flag11 = !World.ItmeTeM.TryGetValue(dbitmeId, out x_Mat_Dat_Vat_Pham_Loai2);
							if (flag11)
							{
								World.ItmeTeM.Add(dbitmeId, x_Mat_Dat_Vat_Pham_Loai);
							}
						}
						catch (Exception ex2)
						{
							Form1.WriteLine(1, string.Concat(new object[] { "RoiRaVatPham3   error   ", this.FLD_PID, "|", this.Name, "   ", ex2.Message }));
							return null;
						}
						try
						{
							X_Mat_Dat_Vat_Pham_Loai x_Mat_Dat_Vat_Pham_Loai3;
							bool flag12 = World.ItmeTeM.TryGetValue(dbitmeId, out x_Mat_Dat_Vat_Pham_Loai3);
							if (flag12)
							{
								x_Mat_Dat_Vat_Pham_Loai.GetARangeOfPlayersSendGroundIncreaseItemSoLieuPackage();
							}
							return array;
						}
						catch (Exception ex3)
						{
							Form1.WriteLine(1, string.Concat(new object[] { "RoiRaVatPham4   error   ", this.FLD_PID, "|", this.Name, "   ", ex3.Message }));
							return null;
						}
					}
					bool flag13 = yxqname != null;
					if (flag13)
					{
						int num9 = yxqname.Find_Package_Empty(yxqname);
						bool flag14 = num9 != -1;
						if (flag14)
						{
							bool flag15 = itmeClass.FLD_RESIDE2 == 1 || itmeClass.FLD_RESIDE2 == 2 || itmeClass.FLD_RESIDE2 == 4 || itmeClass.FLD_RESIDE2 == 5 || itmeClass.FLD_RESIDE2 == 6;
							if (flag15)
							{
								bool flag16 = itmeClass.FLD_RESIDE2 == 6;
								if (flag16)
								{
									int optionItemDrop3 = World.GetOptionItemDrop(itmeClass.FLD_RESIDE2, itmeClass.FLD_LEVEL);
									num2 = optionItemDrop3;
									num3 = optionItemDrop3;
								}
								else
								{
									int optionItemDrop4 = World.GetOptionItemDrop(itmeClass.FLD_RESIDE2, itmeClass.FLD_LEVEL);
									num2 = optionItemDrop4;
									num3 = optionItemDrop4;
									num4 = optionItemDrop4;
									num5 = optionItemDrop4;
								}
							}
							yxqname.AddItemOptions(drop.FLD_PID, num9, 1, fld_MAGIC, num2, num3, num4, num5, 0, 0, 0, 0, 0, 0);
							logo.logdrop(string.Concat(new object[]
							{
								"[", yxqname.Userid, "] [", yxqname.UserName, "] : ", dbitmeId, " - ", drop.FLD_NAME, " - ", drop.FLD_PID,
								" - ", drop.FLD_MAGIC0, " - ", drop.FLD_MAGIC1, " - ", drop.FLD_MAGIC2, " - ", drop.FLD_MAGIC3, " - ", drop.FLD_MAGIC4,
								" - SendToBag - "
							}));
						}
					}
					array3 = null;
				}
			}
			catch (Exception ex4)
			{
				Form1.WriteLine(1, string.Concat(new object[] { "RoiRaVatPham5   error   ", this.FLD_PID, "|", this.Name, "   ", ex4.Message }));
				array3 = null;
			}
			finally
			{
				drop.FLD_PID = drop.FLD_PIDNew;
				drop.FLD_MAGIC0 = drop.FLD_MAGICNew0;
				drop.FLD_MAGIC1 = drop.FLD_MAGICNew1;
				drop.FLD_MAGIC2 = drop.FLD_MAGICNew2;
				drop.FLD_MAGIC3 = drop.FLD_MAGICNew3;
				drop.FLD_MAGIC4 = drop.FLD_MAGICNew4;
			}
			return array3;
		}

		// Token: 0x06000914 RID: 2324 RVA: 0x00061248 File Offset: 0x0005F448
		public byte[] RoiRaVatPhamEvent(int pid, int sl, int magic0, Players yxqname)
		{
			byte[] array3;
			try
			{
				int num = 0;
				long dbitmeId = RxjhClass.GetDBItmeId();
				byte[] array = new byte[World.KichThuoc_Cua1VatPham_TrongDatabase];
				byte[] bytes = Buffer.GetBytes(dbitmeId);
				byte[] array2 = new byte[56];
				ItmeClass itmeClass;
				bool flag = !World.Itme.TryGetValue(pid, out itmeClass);
				if (flag)
				{
					array3 = null;
				}
				else
				{
					int num2 = 0;
					int num3 = 0;
					int num4 = 0;
					int num5 = 0;
					bool flag2 = itmeClass.FLD_QUESTITEM != 1;
					if (flag2)
					{
						try
						{
							num = 1;
							num = 2;
							Buffer.BlockCopy(Buffer.GetBytes(magic0), 0, array2, 0, 4);
							num = 3;
							Buffer.BlockCopy(Buffer.GetBytes(num2), 0, array2, 4, 4);
							num = 4;
							Buffer.BlockCopy(Buffer.GetBytes(num3), 0, array2, 8, 4);
							num = 5;
							Buffer.BlockCopy(Buffer.GetBytes(num4), 0, array2, 12, 4);
							num = 6;
							Buffer.BlockCopy(Buffer.GetBytes(num5), 0, array2, 16, 4);
							num = 7;
							Buffer.BlockCopy(bytes, 0, array, 0, 4);
							num = 8;
							Buffer.BlockCopy(array2, 0, array, 16, 20);
							num = 9;
							Buffer.BlockCopy(Buffer.GetBytes(pid), 0, array, 8, 4);
							num = 10;
							Buffer.BlockCopy(Buffer.GetBytes(1), 0, array, 12, 4);
							num = 11;
							bool flag3 = itmeClass.FLD_NJ > 0 && (itmeClass.FLD_RESIDE2 == 1 || itmeClass.FLD_RESIDE2 == 2 || itmeClass.FLD_RESIDE2 == 5 || itmeClass.FLD_RESIDE2 == 4 || itmeClass.FLD_RESIDE2 == 6);
							if (flag3)
							{
								Buffer.BlockCopy(Buffer.GetBytes(1000), 0, array, 60, 2);
							}
							num = 12;
						}
						catch (Exception ex)
						{
							Form1.WriteLine(1, string.Concat(new object[] { "RoiRaVatPham1   error   [ItemID : ", pid, " - Error : ", num, "]", this.FLD_PID, "|", this.Name, "   ", ex.Message }));
							return null;
						}
						X_Mat_Dat_Vat_Pham_Loai x_Mat_Dat_Vat_Pham_Loai;
						try
						{
							bool flag4 = this.FLD_BOSS == 0;
							if (flag4)
							{
								x_Mat_Dat_Vat_Pham_Loai = new X_Mat_Dat_Vat_Pham_Loai(array, this.Rxjh_X, this.Rxjh_Y, this.Rxjh_Z, this.Rxjh_Map, yxqname, 0, 0);
							}
							else
							{
								Random random = new Random(World.GetRandomSeed());
								int num6 = random.Next(0, 2);
								double num7 = random.NextDouble() * 25.0;
								double num8 = random.NextDouble() * 25.0;
								bool flag5 = num6 == 0;
								if (flag5)
								{
									x_Mat_Dat_Vat_Pham_Loai = new X_Mat_Dat_Vat_Pham_Loai(array, this.Rxjh_X - (float)num7, this.Rxjh_Y - (float)num8, this.Rxjh_Z, this.Rxjh_Map, yxqname, 0, 0);
								}
								else
								{
									x_Mat_Dat_Vat_Pham_Loai = new X_Mat_Dat_Vat_Pham_Loai(array, this.Rxjh_X + (float)num7, this.Rxjh_Y + (float)num8, this.Rxjh_Z, this.Rxjh_Map, yxqname, 0, 0);
								}
							}
							bool flag6 = yxqname != null;
							if (flag6)
							{
								logo.logdrop(string.Concat(new object[]
								{
									"Drop Event[", yxqname.Userid, "] [", yxqname.UserName, "] : ", dbitmeId, " - ", itmeClass.ItmeNAME, " - ", pid,
									" - ", 0, " - ", 0, " - ", 0, " - ", 0, " - ", 0,
									" - "
								}));
							}
							else
							{
								logo.logdrop(string.Concat(new object[]
								{
									"Drop Event[NULL : ", dbitmeId, " - ", itmeClass.ItmeNAME, " - ", itmeClass.FLD_PID, " - ", magic0, " - ", 0,
									" - ", 0, " - ", 0, " - ", 0, " - "
								}));
							}
							bool flag7 = x_Mat_Dat_Vat_Pham_Loai == null;
							if (flag7)
							{
								Form1.WriteLine(1, string.Concat(new object[] { "RoiRaVatPham2   error   ", this.FLD_PID, "|", this.Name }));
								return null;
							}
							X_Mat_Dat_Vat_Pham_Loai x_Mat_Dat_Vat_Pham_Loai2;
							bool flag8 = !World.ItmeTeM.TryGetValue(dbitmeId, out x_Mat_Dat_Vat_Pham_Loai2);
							if (flag8)
							{
								World.ItmeTeM.Add(dbitmeId, x_Mat_Dat_Vat_Pham_Loai);
							}
						}
						catch (Exception ex2)
						{
							Form1.WriteLine(1, string.Concat(new object[] { "RoiRaVatPham3   error   ", this.FLD_PID, "|", this.Name, "   ", ex2.Message }));
							return null;
						}
						try
						{
							X_Mat_Dat_Vat_Pham_Loai x_Mat_Dat_Vat_Pham_Loai3;
							bool flag9 = World.ItmeTeM.TryGetValue(dbitmeId, out x_Mat_Dat_Vat_Pham_Loai3);
							if (flag9)
							{
								x_Mat_Dat_Vat_Pham_Loai.GetARangeOfPlayersSendGroundIncreaseItemSoLieuPackage();
							}
							return array;
						}
						catch (Exception ex3)
						{
							Form1.WriteLine(1, string.Concat(new object[] { "RoiRaVatPham4   error   ", this.FLD_PID, "|", this.Name, "   ", ex3.Message }));
							return null;
						}
					}
					bool flag10 = yxqname != null;
					if (flag10)
					{
						int num9 = yxqname.Find_Package_Empty(yxqname);
						bool flag11 = num9 != -1;
						if (flag11)
						{
							yxqname.AddItemOptions(pid, num9, 1, magic0, num2, num3, num4, num5, 0, 0, 0, 0, 0, 0);
							logo.logdrop(string.Concat(new object[]
							{
								"Drop Event[", yxqname.Userid, "] [", yxqname.UserName, "] : ", dbitmeId, " - ", 0, " - ", 0,
								" - ", magic0, " - ", 0, " - ", 0, " - ", 0, " - ", 0,
								" - SendToBag - "
							}));
						}
					}
					array3 = null;
				}
			}
			catch (Exception ex4)
			{
				Form1.WriteLine(1, string.Concat(new object[] { "RoiRaVatPham5   error   ", this.FLD_PID, "|", this.Name, "   ", ex4.Message }));
				array3 = null;
			}
			finally
			{
			}
			return array3;
		}

		// Token: 0x06000915 RID: 2325 RVA: 0x00061A14 File Offset: 0x0005FC14
		public void BaoSuat_VatPham(Players yxqname)
		{
			try
			{
				bool flag = this.Rxjh_Map == 801;
				if (flag)
				{
					yxqname = null;
				}
				switch (this.FLD_BOSS)
				{
				case 0:
				{
					bool flag2 = World.Drop_New_Type_OnOff != 0;
					if (flag2)
					{
						this.BaoSuat_VatPham_New(yxqname);
					}
					else
					{
						this.BaoSuat_VatPham2(yxqname);
					}
					break;
				}
				case 1:
					this.Boss_BaoSuat_VatPham(yxqname);
					break;
				case 2:
					this.GSBaoSuat_VatPham(1, 9, yxqname);
					break;
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "BaoSuat_VatPham   error：" + ((ex != null) ? ex.ToString() : null));
			}
		}

		// Token: 0x06000916 RID: 2326 RVA: 0x00061ACC File Offset: 0x0005FCCC
		public void GSBaoSuat_VatPham(int sl, int maxsl, Players yxqname)
		{
			try
			{
				bool flag = this.Rxjh_Exp > 0;
				if (flag)
				{
					List<DropClass> gsdrop = DropClass.GetGSDrop(this.Level, sl, maxsl);
					bool flag2 = gsdrop != null;
					if (flag2)
					{
						foreach (DropClass dropClass in gsdrop)
						{
							bool flag3 = dropClass != null;
							if (flag3)
							{
								int fld_PID = dropClass.FLD_PID;
								bool flag4 = fld_PID <= 800000033;
								if (flag4)
								{
									bool flag5 = fld_PID <= 800000002;
									if (flag5)
									{
										bool flag6 = fld_PID != 800000001;
										if (flag6)
										{
											bool flag7 = fld_PID != 800000002;
											if (flag7)
											{
												goto IL_9E0;
											}
											bool flag8 = dropClass.FLD_MAGIC0 == 10;
											if (flag8)
											{
												int num = 0;
												int num2 = RNG.Next(1, 100);
												foreach (DropShuXClass dropShuXClass in dropClass.DropShuX)
												{
													bool flag9 = num2 <= dropShuXClass.Max;
													if (flag9)
													{
														num = RNG.Next(dropShuXClass.ShuXMin, dropShuXClass.ShuXMax - 1);
														break;
													}
												}
												dropClass.FLD_MAGIC0 = num;
											}
											else
											{
												bool flag10 = dropClass.FLD_MAGIC0 == 0;
												if (flag10)
												{
													dropClass.FLD_MAGIC0 = World.GetValue(dropClass.FLD_PID, 5);
												}
											}
										}
										else
										{
											bool flag11 = dropClass.FLD_MAGIC0 == 10;
											if (flag11)
											{
												int num3 = 0;
												int num4 = RNG.Next(1, 100);
												foreach (DropShuXClass dropShuXClass2 in dropClass.DropShuX)
												{
													bool flag12 = num4 <= dropShuXClass2.Max;
													if (flag12)
													{
														num3 = RNG.Next(dropShuXClass2.ShuXMin, dropShuXClass2.ShuXMax - 1);
														break;
													}
												}
												dropClass.FLD_MAGIC0 = num3;
											}
											else
											{
												bool flag13 = dropClass.FLD_MAGIC0 == 0;
												if (flag13)
												{
													dropClass.FLD_MAGIC0 = World.GetValue(dropClass.FLD_PID, 5);
												}
											}
										}
									}
									else
									{
										bool flag14 = fld_PID != 800000013;
										if (flag14)
										{
											switch (fld_PID)
											{
											case 800000023:
											{
												bool flag15 = dropClass.FLD_MAGIC0 == 10;
												if (flag15)
												{
													int num5 = 0;
													int num6 = RNG.Next(1, 100);
													foreach (DropShuXClass dropShuXClass3 in dropClass.DropShuX)
													{
														bool flag16 = num6 <= dropShuXClass3.Max;
														if (flag16)
														{
															num5 = RNG.Next(dropShuXClass3.ShuXMin, dropShuXClass3.ShuXMax - 1);
															break;
														}
													}
													dropClass.FLD_MAGIC0 = num5;
												}
												else
												{
													bool flag17 = dropClass.FLD_MAGIC0 == 0;
													if (flag17)
													{
														dropClass.FLD_MAGIC0 = World.GetValue(dropClass.FLD_PID, 5);
													}
												}
												break;
											}
											case 800000024:
											{
												bool flag18 = dropClass.FLD_MAGIC0 == 10;
												if (flag18)
												{
													int num7 = 0;
													int num8 = RNG.Next(1, 100);
													foreach (DropShuXClass dropShuXClass4 in dropClass.DropShuX)
													{
														bool flag19 = num8 <= dropShuXClass4.Max;
														if (flag19)
														{
															num7 = RNG.Next(dropShuXClass4.ShuXMin, dropShuXClass4.ShuXMax - 1);
															break;
														}
													}
													dropClass.FLD_MAGIC0 = num7;
												}
												else
												{
													bool flag20 = dropClass.FLD_MAGIC0 == 0;
													if (flag20)
													{
														dropClass.FLD_MAGIC0 = World.GetValue(dropClass.FLD_PID, 5);
													}
												}
												break;
											}
											case 800000025:
											{
												bool flag21 = dropClass.FLD_MAGIC0 == 10;
												if (flag21)
												{
													int num9 = 0;
													int num10 = RNG.Next(1, 100);
													foreach (DropShuXClass dropShuXClass5 in dropClass.DropShuX)
													{
														bool flag22 = num10 <= dropShuXClass5.Max;
														if (flag22)
														{
															num9 = RNG.Next(dropShuXClass5.ShuXMin, dropShuXClass5.ShuXMax - 1);
															break;
														}
													}
													dropClass.FLD_MAGIC0 = num9;
												}
												else
												{
													bool flag23 = dropClass.FLD_MAGIC0 == 0;
													if (flag23)
													{
														dropClass.FLD_MAGIC0 = World.GetValue(dropClass.FLD_PID, 5);
													}
												}
												break;
											}
											case 800000026:
											{
												bool flag24 = dropClass.FLD_MAGIC0 == 10;
												if (flag24)
												{
													int num11 = 0;
													int num12 = RNG.Next(1, 100);
													foreach (DropShuXClass dropShuXClass6 in dropClass.DropShuX)
													{
														bool flag25 = num12 <= dropShuXClass6.Max;
														if (flag25)
														{
															num11 = RNG.Next(dropShuXClass6.ShuXMin, dropShuXClass6.ShuXMax - 1);
															break;
														}
													}
													dropClass.FLD_MAGIC0 = num11;
												}
												else
												{
													bool flag26 = dropClass.FLD_MAGIC0 == 0;
													if (flag26)
													{
														dropClass.FLD_MAGIC0 = World.GetValue(dropClass.FLD_PID, 5);
													}
												}
												break;
											}
											case 800000027:
											case 800000029:
												goto IL_9E0;
											case 800000028:
												dropClass.FLD_MAGIC0 = World.GetValue(dropClass.FLD_PID, 5);
												break;
											case 800000030:
												dropClass.FLD_MAGIC0 = World.GetValue(800000030, 5);
												break;
											case 800000031:
												dropClass.FLD_MAGIC0 = World.GetValue(800000031, 5);
												break;
											case 800000032:
												dropClass.FLD_MAGIC0 = World.GetValue(800000032, 5);
												break;
											case 800000033:
												dropClass.FLD_MAGIC0 = World.GetValue(800000033, 5);
												break;
											default:
												goto IL_9E0;
											}
										}
										else
										{
											dropClass.FLD_MAGIC0 = World.GetValue(dropClass.FLD_PID, 5);
										}
									}
								}
								else
								{
									bool flag27 = fld_PID <= 800000047;
									if (flag27)
									{
										bool flag28 = fld_PID != 800000046;
										if (flag28)
										{
											bool flag29 = fld_PID != 800000047;
											if (flag29)
											{
												goto IL_9E0;
											}
											bool flag30 = dropClass.FLD_MAGIC0 == 10;
											if (flag30)
											{
												int num13 = 0;
												int num14 = RNG.Next(1, 100);
												foreach (DropShuXClass dropShuXClass7 in dropClass.DropShuX)
												{
													bool flag31 = num14 <= dropShuXClass7.Max;
													if (flag31)
													{
														num13 = RNG.Next(dropShuXClass7.ShuXMin, dropShuXClass7.ShuXMax - 1);
														break;
													}
												}
												dropClass.FLD_MAGIC0 = num13;
											}
											else
											{
												bool flag32 = dropClass.FLD_MAGIC0 == 0;
												if (flag32)
												{
													dropClass.FLD_MAGIC0 = RNG.Next(23, 51);
												}
											}
										}
										else
										{
											bool flag33 = dropClass.FLD_MAGIC0 == 0;
											if (flag33)
											{
												dropClass.FLD_MAGIC0 = RNG.Next(1, 22);
											}
										}
									}
									else
									{
										bool flag34 = fld_PID != 800000061;
										if (flag34)
										{
											bool flag35 = fld_PID != 800000062;
											if (flag35)
											{
												switch (fld_PID)
												{
												case 1000000321:
													dropClass.FLD_MAGIC0 = RNG.Next(1001, 2999);
													dropClass.FLD_MAGIC1 = RNG.Next(10, 50);
													break;
												case 1000000322:
												case 1000000324:
												case 1000000326:
													goto IL_9E0;
												case 1000000323:
													dropClass.FLD_MAGIC0 = RNG.Next(1001, 2999);
													dropClass.FLD_MAGIC1 = RNG.Next(100, 150);
													break;
												case 1000000325:
													dropClass.FLD_MAGIC0 = RNG.Next(1001, 2999);
													dropClass.FLD_MAGIC1 = RNG.Next(400, 699);
													break;
												case 1000000327:
													dropClass.FLD_MAGIC0 = RNG.Next(1001, 2999);
													dropClass.FLD_MAGIC1 = RNG.Next(2000, 2499);
													break;
												default:
													goto IL_9E0;
												}
											}
											else
											{
												bool flag36 = dropClass.FLD_MAGIC0 == 10;
												if (flag36)
												{
													int num15 = 0;
													int num16 = RNG.Next(1, 100);
													foreach (DropShuXClass dropShuXClass8 in dropClass.DropShuX)
													{
														bool flag37 = num16 <= dropShuXClass8.Max;
														if (flag37)
														{
															num15 = RNG.Next(dropShuXClass8.ShuXMin, dropShuXClass8.ShuXMax - 1);
															break;
														}
													}
													dropClass.FLD_MAGIC0 = num15;
												}
												else
												{
													bool flag38 = dropClass.FLD_MAGIC0 == 0;
													if (flag38)
													{
														dropClass.FLD_MAGIC0 = World.GetValue(dropClass.FLD_PID, 5);
													}
												}
											}
										}
										else
										{
											bool flag39 = dropClass.FLD_MAGIC0 == 10;
											if (flag39)
											{
												int num17 = 0;
												int num18 = RNG.Next(1, 100);
												foreach (DropShuXClass dropShuXClass9 in dropClass.DropShuX)
												{
													bool flag40 = num18 <= dropShuXClass9.Max;
													if (flag40)
													{
														num17 = RNG.Next(dropShuXClass9.ShuXMin, dropShuXClass9.ShuXMax - 1);
														break;
													}
												}
												dropClass.FLD_MAGIC0 = num17;
											}
											else
											{
												bool flag41 = dropClass.FLD_MAGIC0 == 0;
												if (flag41)
												{
													dropClass.FLD_MAGIC0 = World.GetValue(dropClass.FLD_PID, 5);
												}
											}
										}
									}
								}
								IL_9D0:
								this.RoiRaVatPham(dropClass, yxqname);
								continue;
								IL_9E0:
								bool flag42 = dropClass.FLD_MAGIC0 == 10;
								if (flag42)
								{
									int num19 = 0;
									int num20 = RNG.Next(1, 100);
									foreach (DropShuXClass dropShuXClass10 in dropClass.DropShuX)
									{
										bool flag43 = num20 <= dropShuXClass10.Max;
										if (flag43)
										{
											num19 = RNG.Next(dropShuXClass10.ShuXMin, dropShuXClass10.ShuXMax - 1);
											break;
										}
									}
									dropClass.FLD_MAGIC0 = num19;
									goto IL_9D0;
								}
								goto IL_9D0;
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "BaoSuat_VatPham   error：" + ((ex != null) ? ex.ToString() : null));
			}
		}

		// Token: 0x06000917 RID: 2327 RVA: 0x000626C0 File Offset: 0x000608C0
		public void Boss_BaoSuat_VatPham(Players yxqname)
		{
			int num = 0;
			int num2 = 0;
			try
			{
				bool flag = this.Rxjh_Exp <= 0;
				if (flag)
				{
					Form1.WriteLine(1, "Boss_BaoSuat_VatPham   error：this.Rxjh_Exp   <=   0");
				}
				else
				{
					int num3 = World.TiLe_Rot;
					bool flag2 = yxqname != null;
					if (flag2)
					{
						bool flag3 = yxqname.Total_Player_Bonus_PerDrop > 0.0;
						if (flag3)
						{
							num3 += (int)((double)num3 * yxqname.Total_Player_Bonus_PerDrop);
						}
						bool flag4 = yxqname.QueryThienQuanDiaDoMap(yxqname.NhanVatToaDo_BanDo);
						if (flag4)
						{
							yxqname.GetTianguanBenefitBonus(1, yxqname.NhanVatToaDo_BanDo);
						}
					}
					List<DropClass> list = ((World.UseSystem_BossDropNew == 0) ? DropClass.GetBossDrop(this.Level) : DropClass.GetBossDrop_New(this.FLD_PID));
					bool flag5 = list == null;
					if (flag5)
					{
						Form1.WriteLine(1, "Boss_BaoSuat_VatPham   error：bossdrop   ==   null");
					}
					else
					{
						bool flag6 = World.Show_Packet_Number == 1;
						if (flag6)
						{
							Form1.WriteLine(2, "List Item Drop Count : " + list.Count.ToString());
						}
						foreach (DropClass dropClass in list)
						{
							bool flag7 = dropClass != null;
							if (flag7)
							{
								num = dropClass.FLD_PID;
								num2 = 1;
								bool flag8 = dropClass.FLD_ItemGroup != "";
								if (flag8)
								{
									num2 = 2;
									ItemGroupClass itemGroup = ItemGroupClass.GetItemGroup(dropClass.FLD_ItemGroup);
									bool flag9 = itemGroup != null;
									if (flag9)
									{
										num2 = 3;
										try
										{
											dropClass.FLD_PID = itemGroup.FLD_PID;
											num2 = 4;
											dropClass.FLD_MAGIC0 = itemGroup.FLD_MAGIC;
											num2 = 5;
											goto IL_CB2;
										}
										catch (Exception ex)
										{
											int num4 = 1;
											string text = "Set ItemGroup Error : ";
											Exception ex2 = ex;
											Form1.WriteLine(num4, text + ((ex2 != null) ? ex2.ToString() : null));
											goto IL_CB2;
										}
									}
									Form1.WriteLine(1, string.Concat(new object[] { "ItemGroup is NULL : ", dropClass.FLD_PID, " Group Item : ", dropClass.FLD_ItemGroup }));
								}
								else
								{
									int fld_PID = dropClass.FLD_PID;
									bool flag10 = fld_PID <= 800000033;
									if (flag10)
									{
										bool flag11 = fld_PID <= 800000002;
										if (flag11)
										{
											bool flag12 = fld_PID != 800000001;
											if (flag12)
											{
												bool flag13 = fld_PID == 800000002;
												if (flag13)
												{
													bool flag14 = dropClass.FLD_MAGIC0 == 10;
													if (flag14)
													{
														int num5 = 0;
														int num6 = RNG.Next(1, 100);
														foreach (DropShuXClass dropShuXClass in dropClass.DropShuX)
														{
															bool flag15 = num6 <= dropShuXClass.Max;
															if (flag15)
															{
																num5 = RNG.Next(dropShuXClass.ShuXMin, dropShuXClass.ShuXMax - 1);
																break;
															}
														}
														dropClass.FLD_MAGIC0 = num5;
														goto IL_CB2;
													}
													bool flag16 = dropClass.FLD_MAGIC0 == 0;
													if (flag16)
													{
														dropClass.FLD_MAGIC0 = World.GetValue(dropClass.FLD_PID, 4);
														goto IL_CB2;
													}
													goto IL_CB2;
												}
											}
											else
											{
												bool flag17 = dropClass.FLD_MAGIC0 == 10;
												if (flag17)
												{
													int num7 = 0;
													int num8 = RNG.Next(1, 100);
													foreach (DropShuXClass dropShuXClass2 in dropClass.DropShuX)
													{
														bool flag18 = num8 <= dropShuXClass2.Max;
														if (flag18)
														{
															num7 = RNG.Next(dropShuXClass2.ShuXMin, dropShuXClass2.ShuXMax - 1);
															break;
														}
													}
													dropClass.FLD_MAGIC0 = num7;
													goto IL_CB2;
												}
												bool flag19 = dropClass.FLD_MAGIC0 == 0;
												if (flag19)
												{
													dropClass.FLD_MAGIC0 = World.GetValue(dropClass.FLD_PID, 4);
													goto IL_CB2;
												}
												goto IL_CB2;
											}
										}
										else
										{
											bool flag20 = fld_PID != 800000013;
											if (flag20)
											{
												switch (fld_PID)
												{
												case 800000023:
												{
													bool flag21 = dropClass.FLD_MAGIC0 == 10;
													if (flag21)
													{
														int num9 = 0;
														int num10 = RNG.Next(1, 100);
														foreach (DropShuXClass dropShuXClass3 in dropClass.DropShuX)
														{
															bool flag22 = num10 <= dropShuXClass3.Max;
															if (flag22)
															{
																num9 = RNG.Next(dropShuXClass3.ShuXMin, dropShuXClass3.ShuXMax - 1);
																break;
															}
														}
														dropClass.FLD_MAGIC0 = num9;
														goto IL_CB2;
													}
													bool flag23 = dropClass.FLD_MAGIC0 == 0;
													if (flag23)
													{
														dropClass.FLD_MAGIC0 = World.GetValue(dropClass.FLD_PID, 4);
														goto IL_CB2;
													}
													goto IL_CB2;
												}
												case 800000024:
												{
													bool flag24 = dropClass.FLD_MAGIC0 == 10;
													if (flag24)
													{
														int num11 = 0;
														int num12 = RNG.Next(1, 100);
														foreach (DropShuXClass dropShuXClass4 in dropClass.DropShuX)
														{
															bool flag25 = num12 <= dropShuXClass4.Max;
															if (flag25)
															{
																num11 = RNG.Next(dropShuXClass4.ShuXMin, dropShuXClass4.ShuXMax - 1);
																break;
															}
														}
														dropClass.FLD_MAGIC0 = num11;
														goto IL_CB2;
													}
													bool flag26 = dropClass.FLD_MAGIC0 == 0;
													if (flag26)
													{
														dropClass.FLD_MAGIC0 = World.GetValue(dropClass.FLD_PID, 4);
														goto IL_CB2;
													}
													goto IL_CB2;
												}
												case 800000025:
												{
													bool flag27 = dropClass.FLD_MAGIC0 == 10;
													if (flag27)
													{
														int num13 = 0;
														int num14 = RNG.Next(1, 100);
														foreach (DropShuXClass dropShuXClass5 in dropClass.DropShuX)
														{
															bool flag28 = num14 <= dropShuXClass5.Max;
															if (flag28)
															{
																num13 = RNG.Next(dropShuXClass5.ShuXMin, dropShuXClass5.ShuXMax - 1);
																break;
															}
														}
														dropClass.FLD_MAGIC0 = num13;
														goto IL_CB2;
													}
													bool flag29 = dropClass.FLD_MAGIC0 == 0;
													if (flag29)
													{
														dropClass.FLD_MAGIC0 = World.GetValue(dropClass.FLD_PID, 4);
														goto IL_CB2;
													}
													goto IL_CB2;
												}
												case 800000026:
												{
													bool flag30 = dropClass.FLD_MAGIC0 == 10;
													if (flag30)
													{
														int num15 = 0;
														int num16 = RNG.Next(1, 100);
														foreach (DropShuXClass dropShuXClass6 in dropClass.DropShuX)
														{
															bool flag31 = num16 <= dropShuXClass6.Max;
															if (flag31)
															{
																num15 = RNG.Next(dropShuXClass6.ShuXMin, dropShuXClass6.ShuXMax - 1);
																break;
															}
														}
														dropClass.FLD_MAGIC0 = num15;
														goto IL_CB2;
													}
													bool flag32 = dropClass.FLD_MAGIC0 == 0;
													if (flag32)
													{
														dropClass.FLD_MAGIC0 = World.GetValue(dropClass.FLD_PID, 4);
														goto IL_CB2;
													}
													goto IL_CB2;
												}
												case 800000028:
													dropClass.FLD_MAGIC0 = World.GetValue(dropClass.FLD_PID, 4);
													goto IL_CB2;
												case 800000030:
												{
													bool flag33 = dropClass.FLD_MAGIC0 == 0;
													if (flag33)
													{
														dropClass.FLD_MAGIC0 = DropOptionsClass.Get_ItemMagic(800000030);
														goto IL_CB2;
													}
													goto IL_CB2;
												}
												case 800000031:
												{
													bool flag34 = dropClass.FLD_MAGIC0 == 0;
													if (flag34)
													{
														dropClass.FLD_MAGIC0 = DropOptionsClass.Get_ItemMagic(800000031);
														goto IL_CB2;
													}
													goto IL_CB2;
												}
												case 800000032:
													dropClass.FLD_MAGIC0 = World.GetValue(800000032, 4);
													goto IL_CB2;
												case 800000033:
													dropClass.FLD_MAGIC0 = World.GetValue(800000033, 4);
													goto IL_CB2;
												}
											}
											else
											{
												bool flag35 = dropClass.FLD_MAGIC0 == 0;
												if (flag35)
												{
													dropClass.FLD_MAGIC0 = MagicQigongClass.GetMaGic0("drop");
													goto IL_CB2;
												}
												goto IL_CB2;
											}
										}
									}
									else
									{
										bool flag36 = fld_PID <= 800000047;
										if (flag36)
										{
											bool flag37 = fld_PID != 800000046;
											if (flag37)
											{
												bool flag38 = fld_PID == 800000047;
												if (flag38)
												{
													bool flag39 = dropClass.FLD_MAGIC0 == 10;
													if (flag39)
													{
														int num17 = 0;
														int num18 = RNG.Next(1, 100);
														foreach (DropShuXClass dropShuXClass7 in dropClass.DropShuX)
														{
															bool flag40 = num18 <= dropShuXClass7.Max;
															if (flag40)
															{
																num17 = RNG.Next(dropShuXClass7.ShuXMin, dropShuXClass7.ShuXMax - 1);
																break;
															}
														}
														dropClass.FLD_MAGIC0 = num17;
														goto IL_CB2;
													}
													bool flag41 = dropClass.FLD_MAGIC0 == 0;
													if (flag41)
													{
														dropClass.FLD_MAGIC0 = RNG.Next(23, 51);
														goto IL_CB2;
													}
													goto IL_CB2;
												}
											}
											else
											{
												bool flag42 = dropClass.FLD_MAGIC0 == 0;
												if (flag42)
												{
													dropClass.FLD_MAGIC0 = RNG.Next(1, 22);
													goto IL_CB2;
												}
												goto IL_CB2;
											}
										}
										else
										{
											bool flag43 = fld_PID != 800000061;
											if (flag43)
											{
												bool flag44 = fld_PID != 800000062;
												if (flag44)
												{
													switch (fld_PID)
													{
													case 1000000321:
														dropClass.FLD_MAGIC0 = RNG.Next(1001, 2999);
														dropClass.FLD_MAGIC1 = RNG.Next(10, 50);
														goto IL_CB2;
													case 1000000323:
														dropClass.FLD_MAGIC0 = RNG.Next(1001, 2999);
														dropClass.FLD_MAGIC1 = RNG.Next(100, 150);
														goto IL_CB2;
													case 1000000325:
														dropClass.FLD_MAGIC0 = RNG.Next(1001, 2999);
														dropClass.FLD_MAGIC1 = RNG.Next(400, 699);
														goto IL_CB2;
													case 1000000327:
														dropClass.FLD_MAGIC0 = RNG.Next(1001, 2999);
														dropClass.FLD_MAGIC1 = RNG.Next(2000, 2499);
														goto IL_CB2;
													}
												}
												else
												{
													bool flag45 = dropClass.FLD_MAGIC0 == 10;
													if (flag45)
													{
														int num19 = 0;
														int num20 = RNG.Next(1, 100);
														foreach (DropShuXClass dropShuXClass8 in dropClass.DropShuX)
														{
															bool flag46 = num20 <= dropShuXClass8.Max;
															if (flag46)
															{
																num19 = RNG.Next(dropShuXClass8.ShuXMin, dropShuXClass8.ShuXMax - 1);
																break;
															}
														}
														dropClass.FLD_MAGIC0 = num19;
														goto IL_CB2;
													}
													bool flag47 = dropClass.FLD_MAGIC0 == 0;
													if (flag47)
													{
														dropClass.FLD_MAGIC0 = World.GetValue(dropClass.FLD_PID, 4);
														goto IL_CB2;
													}
													goto IL_CB2;
												}
											}
											else
											{
												bool flag48 = dropClass.FLD_MAGIC0 == 10;
												if (flag48)
												{
													int num21 = 0;
													int num22 = RNG.Next(1, 100);
													foreach (DropShuXClass dropShuXClass9 in dropClass.DropShuX)
													{
														bool flag49 = num22 <= dropShuXClass9.Max;
														if (flag49)
														{
															num21 = RNG.Next(dropShuXClass9.ShuXMin, dropShuXClass9.ShuXMax - 1);
															break;
														}
													}
													dropClass.FLD_MAGIC0 = num21;
													goto IL_CB2;
												}
												bool flag50 = dropClass.FLD_MAGIC0 == 0;
												if (flag50)
												{
													dropClass.FLD_MAGIC0 = World.GetValue(dropClass.FLD_PID, 4);
													goto IL_CB2;
												}
												goto IL_CB2;
											}
										}
									}
									bool flag51 = dropClass.FLD_MAGIC0 == 10;
									if (flag51)
									{
										int num23 = 0;
										int num24 = RNG.Next(1, 100);
										foreach (DropShuXClass dropShuXClass10 in dropClass.DropShuX)
										{
											bool flag52 = num24 <= dropShuXClass10.Max;
											if (flag52)
											{
												num23 = RNG.Next(dropShuXClass10.ShuXMin, dropShuXClass10.ShuXMax - 1);
												break;
											}
										}
										dropClass.FLD_MAGIC0 = num23;
									}
								}
								IL_CB2:
								bool flag53 = yxqname != null;
								if (flag53)
								{
									this.RoiRaVatPham(dropClass, yxqname);
								}
								else
								{
									this.RoiRaVatPham(dropClass, yxqname);
								}
							}
						}
					}
				}
			}
			catch (Exception ex3)
			{
				Form1.WriteLine(1, string.Concat(new object[]
				{
					"BaoSuat_VatPham   error [",
					num2,
					"]：[PID : ",
					num,
					"]",
					(ex3 != null) ? ex3.ToString() : null
				}));
			}
		}

		// Token: 0x06000918 RID: 2328 RVA: 0x00063558 File Offset: 0x00061758
		public void BaoSuat_VatPham_New(Players yxqname)
		{
			try
			{
				bool flag = this.Rxjh_Exp > 0;
				if (flag)
				{
					int num = RNG.Next(1, 8000);
					int num2 = World.TiLe_Rot;
					bool flag2 = yxqname != null;
					if (flag2)
					{
						bool flag3 = yxqname.Player_Level <= World.X2BaoSuat_CapDo_GioiHanCaoNhat;
						if (flag3)
						{
							num2 *= (int)World.X2CapDo_GioiHanCaoNhat_BoiSo;
						}
						bool flag4 = yxqname.Total_Player_Bonus_PerDrop > 0.0;
						if (flag4)
						{
							num2 += (int)((double)num2 * yxqname.Total_Player_Bonus_PerDrop);
						}
						bool flag5 = yxqname.QueryThienQuanDiaDoMap(yxqname.NhanVatToaDo_BanDo);
						if (flag5)
						{
							num2 += (int)yxqname.GetTianguanBenefitBonus(1, yxqname.NhanVatToaDo_BanDo);
						}
					}
					X_To_Doi_Class x_To_Doi_Class=null;
					bool flag6 = yxqname.TeamID != 0 && World.DropPartyBonus > 0.0 && World.WPT.TryGetValue(yxqname.TeamID, out x_To_Doi_Class);
					if (flag6)
					{
						int num3 = (int)((double)x_To_Doi_Class.PT_NguoiChoi.Count * World.DropPartyBonus);
						num2 += num3;
					}
					bool flag7 = num <= num2;
					if (flag7)
					{
						Players players;
						bool flag8 = World.allConnectedChars.TryGetValue(yxqname.CharacterFullServerID, out players);
						DropClass dropClass;
						if (flag8)
						{
							bool flag9 = players.FLD_VIP == 0;
							if (flag9)
							{
								dropClass = DropClass.GetDrop_New(this.Level);
								bool flag10 = dropClass == null;
								if (flag10)
								{
									goto IL_C2E;
								}
							}
							else
							{
								dropClass = DropClass.GetVipDrop(this.Level);
								bool flag11 = dropClass == null;
								if (flag11)
								{
									goto IL_C2E;
								}
							}
						}
						else
						{
							dropClass = DropClass.GetDrop_New(this.Level);
							bool flag12 = dropClass == null;
							if (flag12)
							{
								goto IL_C2E;
							}
						}
						int fld_PID = dropClass.FLD_PID;
						bool flag13 = fld_PID <= 800000033;
						if (flag13)
						{
							bool flag14 = fld_PID <= 800000002;
							if (flag14)
							{
								bool flag15 = fld_PID != 800000001;
								if (flag15)
								{
									bool flag16 = fld_PID == 800000002;
									if (flag16)
									{
										bool flag17 = dropClass.FLD_MAGIC0 == 10;
										if (flag17)
										{
											int num4 = 0;
											int num5 = RNG.Next(1, 100);
											foreach (DropShuXClass dropShuXClass in dropClass.DropShuX)
											{
												bool flag18 = num5 <= dropShuXClass.Max;
												if (flag18)
												{
													num4 = RNG.Next(dropShuXClass.ShuXMin, dropShuXClass.ShuXMax - 1);
													break;
												}
											}
											dropClass.FLD_MAGIC0 = num4;
											goto IL_C21;
										}
										bool flag19 = dropClass.FLD_MAGIC0 == 0;
										if (flag19)
										{
											dropClass.FLD_MAGIC0 = World.GetValue(dropClass.FLD_PID, 3);
											goto IL_C21;
										}
										goto IL_C21;
									}
								}
								else
								{
									bool flag20 = dropClass.FLD_MAGIC0 == 10;
									if (flag20)
									{
										int num6 = 0;
										int num7 = RNG.Next(1, 100);
										foreach (DropShuXClass dropShuXClass2 in dropClass.DropShuX)
										{
											bool flag21 = num7 <= dropShuXClass2.Max;
											if (flag21)
											{
												num6 = RNG.Next(dropShuXClass2.ShuXMin, dropShuXClass2.ShuXMax - 1);
												break;
											}
										}
										dropClass.FLD_MAGIC0 = num6;
										goto IL_C21;
									}
									bool flag22 = dropClass.FLD_MAGIC0 == 0;
									if (flag22)
									{
										dropClass.FLD_MAGIC0 = World.GetValue(dropClass.FLD_PID, 3);
										goto IL_C21;
									}
									goto IL_C21;
								}
							}
							else
							{
								bool flag23 = fld_PID != 800000013;
								if (flag23)
								{
									switch (fld_PID)
									{
									case 800000023:
									{
										bool flag24 = dropClass.FLD_MAGIC0 == 10;
										if (flag24)
										{
											int num8 = 0;
											int num9 = RNG.Next(1, 100);
											foreach (DropShuXClass dropShuXClass3 in dropClass.DropShuX)
											{
												bool flag25 = num9 <= dropShuXClass3.Max;
												if (flag25)
												{
													num8 = RNG.Next(dropShuXClass3.ShuXMin, dropShuXClass3.ShuXMax - 1);
													break;
												}
											}
											dropClass.FLD_MAGIC0 = num8;
											goto IL_C21;
										}
										bool flag26 = dropClass.FLD_MAGIC0 == 0;
										if (flag26)
										{
											dropClass.FLD_MAGIC0 = World.GetValue(dropClass.FLD_PID, 3);
											goto IL_C21;
										}
										goto IL_C21;
									}
									case 800000024:
									{
										bool flag27 = dropClass.FLD_MAGIC0 == 10;
										if (flag27)
										{
											int num10 = 0;
											int num11 = RNG.Next(1, 100);
											foreach (DropShuXClass dropShuXClass4 in dropClass.DropShuX)
											{
												bool flag28 = num11 <= dropShuXClass4.Max;
												if (flag28)
												{
													num10 = RNG.Next(dropShuXClass4.ShuXMin, dropShuXClass4.ShuXMax - 1);
													break;
												}
											}
											dropClass.FLD_MAGIC0 = num10;
											goto IL_C21;
										}
										bool flag29 = dropClass.FLD_MAGIC0 == 0;
										if (flag29)
										{
											dropClass.FLD_MAGIC0 = World.GetValue(dropClass.FLD_PID, 3);
											goto IL_C21;
										}
										goto IL_C21;
									}
									case 800000025:
									{
										bool flag30 = dropClass.FLD_MAGIC0 == 10;
										if (flag30)
										{
											int num12 = 0;
											int num13 = RNG.Next(1, 100);
											foreach (DropShuXClass dropShuXClass5 in dropClass.DropShuX)
											{
												bool flag31 = num13 <= dropShuXClass5.Max;
												if (flag31)
												{
													num12 = RNG.Next(dropShuXClass5.ShuXMin, dropShuXClass5.ShuXMax - 1);
													break;
												}
											}
											dropClass.FLD_MAGIC0 = num12;
											goto IL_C21;
										}
										bool flag32 = dropClass.FLD_MAGIC0 == 0;
										if (flag32)
										{
											dropClass.FLD_MAGIC0 = World.GetValue(dropClass.FLD_PID, 3);
											goto IL_C21;
										}
										goto IL_C21;
									}
									case 800000026:
									{
										bool flag33 = dropClass.FLD_MAGIC0 == 10;
										if (flag33)
										{
											int num14 = 0;
											int num15 = RNG.Next(1, 100);
											foreach (DropShuXClass dropShuXClass6 in dropClass.DropShuX)
											{
												bool flag34 = num15 <= dropShuXClass6.Max;
												if (flag34)
												{
													num14 = RNG.Next(dropShuXClass6.ShuXMin, dropShuXClass6.ShuXMax - 1);
													break;
												}
											}
											dropClass.FLD_MAGIC0 = num14;
											goto IL_C21;
										}
										bool flag35 = dropClass.FLD_MAGIC0 == 0;
										if (flag35)
										{
											dropClass.FLD_MAGIC0 = World.GetValue(dropClass.FLD_PID, 3);
											goto IL_C21;
										}
										goto IL_C21;
									}
									case 800000028:
										dropClass.FLD_MAGIC0 = World.GetValue(dropClass.FLD_PID, 3);
										goto IL_C21;
									case 800000030:
										dropClass.FLD_MAGIC0 = World.GetValue(800000030, 3);
										goto IL_C21;
									case 800000031:
										dropClass.FLD_MAGIC0 = World.GetValue(800000031, 3);
										goto IL_C21;
									case 800000032:
										dropClass.FLD_MAGIC0 = World.GetValue(800000032, 3);
										goto IL_C21;
									case 800000033:
										dropClass.FLD_MAGIC0 = World.GetValue(800000033, 3);
										goto IL_C21;
									}
								}
								else
								{
									bool flag36 = dropClass.FLD_MAGIC0 == 0;
									if (flag36)
									{
										dropClass.FLD_MAGIC0 = MagicQigongClass.GetMaGic0("drop");
										goto IL_C21;
									}
									goto IL_C21;
								}
							}
						}
						else
						{
							bool flag37 = fld_PID <= 800000047;
							if (flag37)
							{
								bool flag38 = fld_PID != 800000046;
								if (flag38)
								{
									bool flag39 = fld_PID == 800000047;
									if (flag39)
									{
										bool flag40 = dropClass.FLD_MAGIC0 == 10;
										if (flag40)
										{
											int num16 = 0;
											int num17 = RNG.Next(1, 100);
											foreach (DropShuXClass dropShuXClass7 in dropClass.DropShuX)
											{
												bool flag41 = num17 <= dropShuXClass7.Max;
												if (flag41)
												{
													num16 = RNG.Next(dropShuXClass7.ShuXMin, dropShuXClass7.ShuXMax - 1);
													break;
												}
											}
											dropClass.FLD_MAGIC0 = num16;
											goto IL_C21;
										}
										bool flag42 = dropClass.FLD_MAGIC0 == 0;
										if (flag42)
										{
											dropClass.FLD_MAGIC0 = RNG.Next(23, 51);
											goto IL_C21;
										}
										goto IL_C21;
									}
								}
								else
								{
									bool flag43 = dropClass.FLD_MAGIC0 == 0;
									if (flag43)
									{
										dropClass.FLD_MAGIC0 = RNG.Next(1, 22);
										goto IL_C21;
									}
									goto IL_C21;
								}
							}
							else
							{
								bool flag44 = fld_PID != 800000061;
								if (flag44)
								{
									bool flag45 = fld_PID != 800000062;
									if (flag45)
									{
										switch (fld_PID)
										{
										case 1000000321:
											dropClass.FLD_MAGIC0 = RNG.Next(1001, 2999);
											dropClass.FLD_MAGIC1 = RNG.Next(10, 50);
											goto IL_C21;
										case 1000000323:
											dropClass.FLD_MAGIC0 = RNG.Next(1001, 2999);
											dropClass.FLD_MAGIC1 = RNG.Next(100, 150);
											goto IL_C21;
										case 1000000325:
											dropClass.FLD_MAGIC0 = RNG.Next(1001, 2999);
											dropClass.FLD_MAGIC1 = RNG.Next(400, 699);
											goto IL_C21;
										case 1000000327:
											dropClass.FLD_MAGIC0 = RNG.Next(1001, 2999);
											dropClass.FLD_MAGIC1 = RNG.Next(2000, 2499);
											goto IL_C21;
										}
									}
									else
									{
										bool flag46 = dropClass.FLD_MAGIC0 == 10;
										if (flag46)
										{
											int num18 = 0;
											int num19 = RNG.Next(1, 100);
											foreach (DropShuXClass dropShuXClass8 in dropClass.DropShuX)
											{
												bool flag47 = num19 <= dropShuXClass8.Max;
												if (flag47)
												{
													num18 = RNG.Next(dropShuXClass8.ShuXMin, dropShuXClass8.ShuXMax - 1);
													break;
												}
											}
											dropClass.FLD_MAGIC0 = num18;
											goto IL_C21;
										}
										bool flag48 = dropClass.FLD_MAGIC0 == 0;
										if (flag48)
										{
											dropClass.FLD_MAGIC0 = World.GetValue(dropClass.FLD_PID, 3);
											goto IL_C21;
										}
										goto IL_C21;
									}
								}
								else
								{
									bool flag49 = dropClass.FLD_MAGIC0 == 10;
									if (flag49)
									{
										int num20 = 0;
										int num21 = RNG.Next(1, 100);
										foreach (DropShuXClass dropShuXClass9 in dropClass.DropShuX)
										{
											bool flag50 = num21 <= dropShuXClass9.Max;
											if (flag50)
											{
												num20 = RNG.Next(dropShuXClass9.ShuXMin, dropShuXClass9.ShuXMax - 1);
												break;
											}
										}
										dropClass.FLD_MAGIC0 = num20;
										goto IL_C21;
									}
									bool flag51 = dropClass.FLD_MAGIC0 == 0;
									if (flag51)
									{
										dropClass.FLD_MAGIC0 = World.GetValue(dropClass.FLD_PID, 3);
										goto IL_C21;
									}
									goto IL_C21;
								}
							}
						}
						bool flag52 = dropClass.FLD_MAGIC0 == 10;
						if (flag52)
						{
							int num22 = 0;
							int num23 = RNG.Next(1, 100);
							foreach (DropShuXClass dropShuXClass10 in dropClass.DropShuX)
							{
								bool flag53 = num23 <= dropShuXClass10.Max;
								if (flag53)
								{
									num22 = RNG.Next(dropShuXClass10.ShuXMin, dropShuXClass10.ShuXMax - 1);
									break;
								}
							}
							dropClass.FLD_MAGIC0 = num22;
						}
						IL_C21:
						this.RoiRaVatPham(dropClass, yxqname);
					}
				}
				IL_C2E:;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "BaoSuat_VatPham   error：" + ((ex != null) ? ex.ToString() : null));
			}
		}

		// Token: 0x06000919 RID: 2329 RVA: 0x000642CC File Offset: 0x000624CC
		public void BaoSuat_VatPham2(Players yxqname)
		{
			try
			{
				bool flag = this.Rxjh_Exp > 0;
				if (flag)
				{
					int num = RNG.Next(1, 8000);
					int num2 = World.TiLe_Rot;
					bool flag2 = yxqname != null;
					if (flag2)
					{
						bool flag3 = yxqname.Player_Level <= World.X2BaoSuat_CapDo_GioiHanCaoNhat;
						if (flag3)
						{
							num2 *= (int)World.X2CapDo_GioiHanCaoNhat_BoiSo;
						}
						bool flag4 = yxqname.Total_Player_Bonus_PerDrop > 0.0;
						if (flag4)
						{
							num2 += (int)((double)num2 * yxqname.Total_Player_Bonus_PerDrop);
						}
						bool flag5 = yxqname.QueryThienQuanDiaDoMap(yxqname.NhanVatToaDo_BanDo);
						if (flag5)
						{
							num2 += (int)yxqname.GetTianguanBenefitBonus(1, yxqname.NhanVatToaDo_BanDo);
						}
						yxqname.HeThongLogMessage("Rate Drop Gốc : " + num2.ToString(), 7, "");
						int num3 = yxqname.Player_Level - this.Level;
						bool flag6 = num3 > 0;
						if (flag6)
						{
							bool flag7 = World.GioiHan_Drop_GietQuai_ThapCap != "";
							if (flag7)
							{
								string[] array = World.GioiHan_Drop_GietQuai_ThapCap.Split(new char[] { ',' });
								double num4 = 1.0 - (double)num3 * ((double)int.Parse(array[1]) / 100.0);
								num2 = (int)((double)num2 * num4);
								bool flag8 = Math.Abs(num3) > int.Parse(array[0]);
								if (flag8)
								{
									num2 = 0;
								}
							}
						}
						else
						{
							bool flag9 = num3 < 0 && World.GioiHan_Drop_GietQuai_VuotCap != "";
							if (flag9)
							{
								string[] array2 = World.GioiHan_Drop_GietQuai_VuotCap.Split(new char[] { ',' });
								int num5 = Math.Abs(num3);
								bool flag10 = num5 > int.Parse(array2[0]);
								if (flag10)
								{
									num5 = int.Parse(array2[0]);
								}
								double num6 = 1.0 + (double)num5 * ((double)int.Parse(array2[1]) / 100.0);
								num2 = (int)((double)num2 * num6);
							}
						}
						yxqname.HeThongLogMessage("Rate Drop Chênh lệch : " + num2.ToString(), 7, "");
					}
					bool flag11 = num <= num2;
					if (flag11)
					{
						Players players;
						bool flag12 = World.allConnectedChars.TryGetValue(yxqname.CharacterFullServerID, out players);
						DropClass dropClass;
						if (flag12)
						{
							bool flag13 = players.FLD_VIP == 0;
							if (flag13)
							{
								dropClass = DropClass.GetDrop(this.Level);
								bool flag14 = dropClass == null;
								if (flag14)
								{
									goto IL_D3C;
								}
							}
							else
							{
								dropClass = DropClass.GetVipDrop(this.Level);
								bool flag15 = dropClass == null;
								if (flag15)
								{
									goto IL_D3C;
								}
							}
						}
						else
						{
							dropClass = DropClass.GetDrop(this.Level);
							bool flag16 = dropClass == null;
							if (flag16)
							{
								goto IL_D3C;
							}
						}
						int fld_PID = dropClass.FLD_PID;
						bool flag17 = fld_PID <= 800000033;
						if (flag17)
						{
							bool flag18 = fld_PID <= 800000002;
							if (flag18)
							{
								bool flag19 = fld_PID != 800000001;
								if (flag19)
								{
									bool flag20 = fld_PID == 800000002;
									if (flag20)
									{
										bool flag21 = dropClass.FLD_MAGIC0 == 10;
										if (flag21)
										{
											int num7 = 0;
											int num8 = RNG.Next(1, 100);
											foreach (DropShuXClass dropShuXClass in dropClass.DropShuX)
											{
												bool flag22 = num8 <= dropShuXClass.Max;
												if (flag22)
												{
													num7 = RNG.Next(dropShuXClass.ShuXMin, dropShuXClass.ShuXMax - 1);
													break;
												}
											}
											dropClass.FLD_MAGIC0 = num7;
											goto IL_D2F;
										}
										bool flag23 = dropClass.FLD_MAGIC0 == 0;
										if (flag23)
										{
											dropClass.FLD_MAGIC0 = World.GetValue(dropClass.FLD_PID, 3);
											goto IL_D2F;
										}
										goto IL_D2F;
									}
								}
								else
								{
									bool flag24 = dropClass.FLD_MAGIC0 == 10;
									if (flag24)
									{
										int num9 = 0;
										int num10 = RNG.Next(1, 100);
										foreach (DropShuXClass dropShuXClass2 in dropClass.DropShuX)
										{
											bool flag25 = num10 <= dropShuXClass2.Max;
											if (flag25)
											{
												num9 = RNG.Next(dropShuXClass2.ShuXMin, dropShuXClass2.ShuXMax - 1);
												break;
											}
										}
										dropClass.FLD_MAGIC0 = num9;
										goto IL_D2F;
									}
									bool flag26 = dropClass.FLD_MAGIC0 == 0;
									if (flag26)
									{
										dropClass.FLD_MAGIC0 = World.GetValue(dropClass.FLD_PID, 3);
										goto IL_D2F;
									}
									goto IL_D2F;
								}
							}
							else
							{
								bool flag27 = fld_PID != 800000013;
								if (flag27)
								{
									switch (fld_PID)
									{
									case 800000023:
									{
										bool flag28 = dropClass.FLD_MAGIC0 == 10;
										if (flag28)
										{
											int num11 = 0;
											int num12 = RNG.Next(1, 100);
											foreach (DropShuXClass dropShuXClass3 in dropClass.DropShuX)
											{
												bool flag29 = num12 <= dropShuXClass3.Max;
												if (flag29)
												{
													num11 = RNG.Next(dropShuXClass3.ShuXMin, dropShuXClass3.ShuXMax - 1);
													break;
												}
											}
											dropClass.FLD_MAGIC0 = num11;
											goto IL_D2F;
										}
										bool flag30 = dropClass.FLD_MAGIC0 == 0;
										if (flag30)
										{
											dropClass.FLD_MAGIC0 = World.GetValue(dropClass.FLD_PID, 3);
											goto IL_D2F;
										}
										goto IL_D2F;
									}
									case 800000024:
									{
										bool flag31 = dropClass.FLD_MAGIC0 == 10;
										if (flag31)
										{
											int num13 = 0;
											int num14 = RNG.Next(1, 100);
											foreach (DropShuXClass dropShuXClass4 in dropClass.DropShuX)
											{
												bool flag32 = num14 <= dropShuXClass4.Max;
												if (flag32)
												{
													num13 = RNG.Next(dropShuXClass4.ShuXMin, dropShuXClass4.ShuXMax - 1);
													break;
												}
											}
											dropClass.FLD_MAGIC0 = num13;
											goto IL_D2F;
										}
										bool flag33 = dropClass.FLD_MAGIC0 == 0;
										if (flag33)
										{
											dropClass.FLD_MAGIC0 = World.GetValue(dropClass.FLD_PID, 3);
											goto IL_D2F;
										}
										goto IL_D2F;
									}
									case 800000025:
									{
										bool flag34 = dropClass.FLD_MAGIC0 == 10;
										if (flag34)
										{
											int num15 = 0;
											int num16 = RNG.Next(1, 100);
											foreach (DropShuXClass dropShuXClass5 in dropClass.DropShuX)
											{
												bool flag35 = num16 <= dropShuXClass5.Max;
												if (flag35)
												{
													num15 = RNG.Next(dropShuXClass5.ShuXMin, dropShuXClass5.ShuXMax - 1);
													break;
												}
											}
											dropClass.FLD_MAGIC0 = num15;
											goto IL_D2F;
										}
										bool flag36 = dropClass.FLD_MAGIC0 == 0;
										if (flag36)
										{
											dropClass.FLD_MAGIC0 = World.GetValue(dropClass.FLD_PID, 3);
											goto IL_D2F;
										}
										goto IL_D2F;
									}
									case 800000026:
									{
										bool flag37 = dropClass.FLD_MAGIC0 == 10;
										if (flag37)
										{
											int num17 = 0;
											int num18 = RNG.Next(1, 100);
											foreach (DropShuXClass dropShuXClass6 in dropClass.DropShuX)
											{
												bool flag38 = num18 <= dropShuXClass6.Max;
												if (flag38)
												{
													num17 = RNG.Next(dropShuXClass6.ShuXMin, dropShuXClass6.ShuXMax - 1);
													break;
												}
											}
											dropClass.FLD_MAGIC0 = num17;
											goto IL_D2F;
										}
										bool flag39 = dropClass.FLD_MAGIC0 == 0;
										if (flag39)
										{
											dropClass.FLD_MAGIC0 = World.GetValue(dropClass.FLD_PID, 3);
											goto IL_D2F;
										}
										goto IL_D2F;
									}
									case 800000028:
										dropClass.FLD_MAGIC0 = World.GetValue(dropClass.FLD_PID, 3);
										goto IL_D2F;
									case 800000030:
										dropClass.FLD_MAGIC0 = World.GetValue(800000030, 3);
										goto IL_D2F;
									case 800000031:
										dropClass.FLD_MAGIC0 = World.GetValue(800000031, 3);
										goto IL_D2F;
									case 800000032:
										dropClass.FLD_MAGIC0 = World.GetValue(800000032, 3);
										goto IL_D2F;
									case 800000033:
										dropClass.FLD_MAGIC0 = World.GetValue(800000033, 3);
										goto IL_D2F;
									}
								}
								else
								{
									bool flag40 = dropClass.FLD_MAGIC0 == 0;
									if (flag40)
									{
										dropClass.FLD_MAGIC0 = MagicQigongClass.GetMaGic0("drop");
										goto IL_D2F;
									}
									goto IL_D2F;
								}
							}
						}
						else
						{
							bool flag41 = fld_PID <= 800000047;
							if (flag41)
							{
								bool flag42 = fld_PID != 800000046;
								if (flag42)
								{
									bool flag43 = fld_PID == 800000047;
									if (flag43)
									{
										bool flag44 = dropClass.FLD_MAGIC0 == 10;
										if (flag44)
										{
											int num19 = 0;
											int num20 = RNG.Next(1, 100);
											foreach (DropShuXClass dropShuXClass7 in dropClass.DropShuX)
											{
												bool flag45 = num20 <= dropShuXClass7.Max;
												if (flag45)
												{
													num19 = RNG.Next(dropShuXClass7.ShuXMin, dropShuXClass7.ShuXMax - 1);
													break;
												}
											}
											dropClass.FLD_MAGIC0 = num19;
											goto IL_D2F;
										}
										bool flag46 = dropClass.FLD_MAGIC0 == 0;
										if (flag46)
										{
											dropClass.FLD_MAGIC0 = RNG.Next(23, 51);
											goto IL_D2F;
										}
										goto IL_D2F;
									}
								}
								else
								{
									bool flag47 = dropClass.FLD_MAGIC0 == 0;
									if (flag47)
									{
										dropClass.FLD_MAGIC0 = RNG.Next(1, 22);
										goto IL_D2F;
									}
									goto IL_D2F;
								}
							}
							else
							{
								bool flag48 = fld_PID != 800000061;
								if (flag48)
								{
									bool flag49 = fld_PID != 800000062;
									if (flag49)
									{
										switch (fld_PID)
										{
										case 1000000321:
											dropClass.FLD_MAGIC0 = RNG.Next(1001, 2999);
											dropClass.FLD_MAGIC1 = RNG.Next(10, 50);
											goto IL_D2F;
										case 1000000323:
											dropClass.FLD_MAGIC0 = RNG.Next(1001, 2999);
											dropClass.FLD_MAGIC1 = RNG.Next(100, 150);
											goto IL_D2F;
										case 1000000325:
											dropClass.FLD_MAGIC0 = RNG.Next(1001, 2999);
											dropClass.FLD_MAGIC1 = RNG.Next(400, 699);
											goto IL_D2F;
										case 1000000327:
											dropClass.FLD_MAGIC0 = RNG.Next(1001, 2999);
											dropClass.FLD_MAGIC1 = RNG.Next(2000, 2499);
											goto IL_D2F;
										}
									}
									else
									{
										bool flag50 = dropClass.FLD_MAGIC0 == 10;
										if (flag50)
										{
											int num21 = 0;
											int num22 = RNG.Next(1, 100);
											foreach (DropShuXClass dropShuXClass8 in dropClass.DropShuX)
											{
												bool flag51 = num22 <= dropShuXClass8.Max;
												if (flag51)
												{
													num21 = RNG.Next(dropShuXClass8.ShuXMin, dropShuXClass8.ShuXMax - 1);
													break;
												}
											}
											dropClass.FLD_MAGIC0 = num21;
											goto IL_D2F;
										}
										bool flag52 = dropClass.FLD_MAGIC0 == 0;
										if (flag52)
										{
											dropClass.FLD_MAGIC0 = World.GetValue(dropClass.FLD_PID, 3);
											goto IL_D2F;
										}
										goto IL_D2F;
									}
								}
								else
								{
									bool flag53 = dropClass.FLD_MAGIC0 == 10;
									if (flag53)
									{
										int num23 = 0;
										int num24 = RNG.Next(1, 100);
										foreach (DropShuXClass dropShuXClass9 in dropClass.DropShuX)
										{
											bool flag54 = num24 <= dropShuXClass9.Max;
											if (flag54)
											{
												num23 = RNG.Next(dropShuXClass9.ShuXMin, dropShuXClass9.ShuXMax - 1);
												break;
											}
										}
										dropClass.FLD_MAGIC0 = num23;
										goto IL_D2F;
									}
									bool flag55 = dropClass.FLD_MAGIC0 == 0;
									if (flag55)
									{
										dropClass.FLD_MAGIC0 = World.GetValue(dropClass.FLD_PID, 3);
										goto IL_D2F;
									}
									goto IL_D2F;
								}
							}
						}
						bool flag56 = dropClass.FLD_MAGIC0 == 10;
						if (flag56)
						{
							int num25 = 0;
							int num26 = RNG.Next(1, 100);
							foreach (DropShuXClass dropShuXClass10 in dropClass.DropShuX)
							{
								bool flag57 = num26 <= dropShuXClass10.Max;
								if (flag57)
								{
									num25 = RNG.Next(dropShuXClass10.ShuXMin, dropShuXClass10.ShuXMax - 1);
									break;
								}
							}
							dropClass.FLD_MAGIC0 = num25;
						}
						IL_D2F:
						this.RoiRaVatPham(dropClass, yxqname);
					}
				}
				IL_D3C:;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "BaoSuat_VatPham   error：" + ((ex != null) ? ex.ToString() : null));
			}
		}

		// Token: 0x0600091A RID: 2330 RVA: 0x0006514C File Offset: 0x0006334C
		public void AbnormalStatusList()
		{
			int num = 0;
			int num2 = 0;
			bool flag = this.TrangThai_BatThuong != null && this.TrangThai_BatThuong.Count != 0;
			if (flag)
			{
				num = 1;
				Queue queue = Queue.Synchronized(new Queue());
				try
				{
					num = 2;
					using (Dictionary<int, X_Di_Thuong_Trang_Thai_Loai>.ValueCollection.Enumerator enumerator = this.TrangThai_BatThuong.Values.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							X_Di_Thuong_Trang_Thai_Loai x_Di_Thuong_Trang_Thai_Loai = enumerator.Current;
							num = 3;
							queue.Enqueue(x_Di_Thuong_Trang_Thai_Loai);
						}
						goto IL_C9;
					}
					IL_7F:
					num = 4;
					X_Di_Thuong_Trang_Thai_Loai x_Di_Thuong_Trang_Thai_Loai2 = (X_Di_Thuong_Trang_Thai_Loai)queue.Dequeue();
					num = 5;
					num2 = x_Di_Thuong_Trang_Thai_Loai2.FLD_PID;
					x_Di_Thuong_Trang_Thai_Loai2.ThoiGianKetThucSuKien();
					num = 6;
					bool flag2 = this.TrangThai_BatThuong != null;
					if (flag2)
					{
						num = 7;
						this.TrangThai_BatThuong.Remove(x_Di_Thuong_Trang_Thai_Loai2.FLD_PID);
					}
					IL_C9:
					bool flag3 = queue.Count > 0;
					if (flag3)
					{
						goto IL_7F;
					}
				}
				catch (Exception ex)
				{
					Form1.WriteLine(1, string.Concat(new object[] { "MPCTrangThai_BatThuong列表error! - ", num, " | Pid : ", num2, "-[", this.FLD_INDEX, "]-[", this.Name, "]", ex.Message }));
				}
			}
		}

		// Token: 0x0600091B RID: 2331 RVA: 0x000652CC File Offset: 0x000634CC
		public void EndAbnormalBloodDropStatusList()
		{
			bool flag = this.TrangThai_MatMau_BatThuong != null;
			if (flag)
			{
				Queue queue = Queue.Synchronized(new Queue());
				try
				{
					using (Dictionary<int, X_Di_Thuong_Mat_Mau_Trang_Thai_Loai>.ValueCollection.Enumerator enumerator = this.TrangThai_MatMau_BatThuong.Values.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							X_Di_Thuong_Mat_Mau_Trang_Thai_Loai x_Di_Thuong_Mat_Mau_Trang_Thai_Loai = enumerator.Current;
							queue.Enqueue(x_Di_Thuong_Mat_Mau_Trang_Thai_Loai);
						}
						goto IL_B7;
					}
					IL_64:
					bool flag2 = World.jlMsg == 1;
					if (flag2)
					{
						Form1.WriteLine(0, "TrangThai_MatMau_BatThuong列表");
					}
					X_Di_Thuong_Mat_Mau_Trang_Thai_Loai x_Di_Thuong_Mat_Mau_Trang_Thai_Loai2 = (X_Di_Thuong_Mat_Mau_Trang_Thai_Loai)queue.Dequeue();
					x_Di_Thuong_Mat_Mau_Trang_Thai_Loai2.ThoiGianKetThucSuKien();
					bool flag3 = this.TrangThai_MatMau_BatThuong != null;
					if (flag3)
					{
						this.TrangThai_MatMau_BatThuong.Remove(x_Di_Thuong_Mat_Mau_Trang_Thai_Loai2.FLD_PID);
					}
					IL_B7:
					bool flag4 = queue.Count > 0;
					if (flag4)
					{
						goto IL_64;
					}
				}
				catch (Exception ex)
				{
					Form1.WriteLine(1, string.Concat(new object[] { "MPCTrangThai_MatMau_BatThuong列表列表error![", this.FLD_INDEX, "]-[", this.Name, "]", ex.Message }));
				}
				finally
				{
					queue = null;
				}
			}
		}

		// Token: 0x0600091C RID: 2332 RVA: 0x0006544C File Offset: 0x0006364C
		public bool LookInNpc(int far_, NpcClass Npc)
		{
			bool flag = Npc.Rxjh_Map != this.Rxjh_Map;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				float num = Npc.Rxjh_X - this.Rxjh_X;
				float num2 = Npc.Rxjh_Y - this.Rxjh_Y;
				flag2 = (double)((int)Math.Sqrt((double)num * (double)num + (double)num2 * (double)num2)) <= (double)far_;
			}
			return flag2;
		}

		// Token: 0x0600091D RID: 2333 RVA: 0x000654B4 File Offset: 0x000636B4
		public bool FindPlayers(int far_, Players Playe)
		{
			bool flag = Playe.NhanVatToaDo_BanDo != this.Rxjh_Map;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = Playe.NhanVatToaDo_BanDo == 7101;
				if (flag3)
				{
					far_ = 1000;
				}
				float num = Playe.NhanVatToaDo_X - this.Rxjh_X;
				float num2 = Playe.NhanVatToaDo_Y - this.Rxjh_Y;
				flag2 = (double)((int)Math.Sqrt((double)num * (double)num + (double)num2 * (double)num2)) <= (double)far_;
			}
			return flag2;
		}

		// Token: 0x0600091E RID: 2334 RVA: 0x00065538 File Offset: 0x00063738
		public bool FindPlayers(int far_, X_Linh_Thu_Loai Playe)
		{
			bool flag = Playe.NhanVatToaDo_MAP != this.Rxjh_Map;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				float num = Playe.NhanVatToaDo_X - this.Rxjh_X;
				float num2 = Playe.NhanVatToaDo_Y - this.Rxjh_Y;
				flag2 = (double)((int)Math.Sqrt((double)num * (double)num + (double)num2 * (double)num2)) <= (double)far_;
			}
			return flag2;
		}

		// Token: 0x0600091F RID: 2335 RVA: 0x000655A0 File Offset: 0x000637A0
		public bool GetRangePlayers()
		{
			try
			{
				foreach (Players players in this.PlayList.Values)
				{
					bool flag = players.NhanVat_HP > 0 && this.FindPlayers(World.Range_Quai_ChuDongTanCong, players);
					if (flag)
					{
						this.Play_Add(players, 0);
						return true;
					}
				}
			}
			catch (Exception)
			{
				return false;
			}
			return false;
		}

		// Token: 0x06000920 RID: 2336 RVA: 0x00065638 File Offset: 0x00063838
		public void QuangBaSoLieu(byte[] data, int length)
		{
			try
			{
				foreach (Players players in this.PlayList.Values)
				{
					bool flag = players.Client != null;
					if (flag)
					{
						bool running = players.Client.Running;
						if (running)
						{
							players.Client.Send_Map_Data(data, length);
						}
						else
						{
							players.Client.Dispose();
							Form1.WriteLine(100, "Disconnected![Mã dis 05]");
							logo.logdis("Disconnected![Mã dis 05]");
							this.PlayList.Remove(players.CharacterFullServerID);
						}
					}
					Players players2;
					bool flag2 = !World.allConnectedChars.TryGetValue(players.Client.WorldId, out players2);
					if (flag2)
					{
						Form1.WriteLine(2, string.Concat(new string[] { "NPC   QuangBaSoLieu   删除卡号人物：[", players.Userid, "]   [", players.UserName, "]" }));
						bool flag3 = players.Client != null;
						if (flag3)
						{
							players.Client.Dispose();
							Form1.WriteLine(100, "Disconnected![Mã dis 06]");
							logo.logdis("Disconnected![Mã dis 06]");
						}
						this.PlayList.Remove(players.CharacterFullServerID);
					}
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "NPCQuangBaSoLieu2   error2：" + ((ex != null) ? ex.ToString() : null));
			}
		}

		// Token: 0x06000921 RID: 2337 RVA: 0x000657F0 File Offset: 0x000639F0
		public bool CheckPlaylist()
		{
			return this.PlayList.Count > 0;
		}

		// Token: 0x06000922 RID: 2338 RVA: 0x00065810 File Offset: 0x00063A10
		public void NPC_Move()
		{
			bool flag = World.jlMsg == 1;
			if (flag)
			{
			}
			try
			{
				this.timeNpcMove = DateTime.Now;
				bool flag2 = this.IsNpc != 0;
				if (flag2)
				{
					this.enableNpcMove = false;
				}
				else
				{
					bool flag3 = this.FLD_PID == 15121 || this.FLD_PID == 15122 || this.FLD_PID == 167 || this.FLD_PID == 15194 || this.FLD_PID == 16270 || this.FLD_PID == 15883;
					if (flag3)
					{
						this.enableNpcMove = false;
					}
					else
					{
						this.Play_null();
						bool flag4 = this.npcList != null && this.npcList.Count > 0;
						if (flag4)
						{
							this.npcList.Clear();
						}
						bool flag5 = (this.PlayList == null || this.PlayList.Count >= 1) && !this.NPCDeath;
						if (flag5)
						{
							bool flag6 = this.enableNpcMove;
							if (flag6)
							{
								this.delayNpcMove = new Random(World.GetRandomSeed()).Next(2000, 5000);
								bool flag7 = this.FLD_AUTO == 1 && this.GetRangePlayers();
								if (flag7)
								{
									this.enableNpcMove = false;
									this.enableNpcAttack = true;
								}
								else
								{
									this.GuiDi_DiDongSoLieu(this.Rxjh_cs_X, this.Rxjh_cs_Y, 50, 1);
								}
							}
							else
							{
								this.delayNpcMove = 20000;
								foreach (Players players in this.PlayList.Values)
								{
									bool flag8 = players.Client != null;
									if (flag8)
									{
										bool flag9 = !World.allConnectedChars.ContainsKey(players.Client.WorldId);
										if (flag9)
										{
											this.tem.Add(players);
										}
									}
									else
									{
										this.tem.Add(players);
									}
								}
								foreach (object obj in this.tem)
								{
									Players players2 = (Players)obj;
									Form1.WriteLine(2, string.Concat(new string[] { "NPC广播数据 删除卡号人物：[", players2.Userid, "] [", players2.UserName, "]" }));
									bool flag10 = players2.Client != null;
									if (flag10)
									{
										players2.Client.Dispose();
										Form1.WriteLine(100, "Disconnected![Mã dis 07]");
										logo.logdis("Disconnected![Mã dis 07]");
										players2.GameMessage("Bao cho admin ma so nay: Disconnect: 70", 7, "");
									}
									this.PlayList.Remove(players2.CharacterFullServerID);
								}
								this.tem.Clear();
							}
						}
						else
						{
							this.delayNpcMove = 20000;
						}
					}
				}
			}
			catch (Exception ex)
			{
				int num = 1;
				string text = "NPC Move ERROR:";
				Exception ex2 = ex;
				Form1.WriteLine(num, text + ((ex2 != null) ? ex2.ToString() : null));
			}
		}

		// Token: 0x040005CE RID: 1486
		private static PlayGjClass asfd = new PlayGjClass();

		// Token: 0x040005CF RID: 1487
		private object AsyncLocksw = new object();

		// Token: 0x040005D0 RID: 1488
		private ArrayList tem = new ArrayList();

		// Token: 0x040005D1 RID: 1489
		public Reverser<PlayGjClass> reverser = new Reverser<PlayGjClass>(NpcClass.asfd.GetType(), "Gjsl", ReverserInfo.Direction.DESC);

		// Token: 0x040005D2 RID: 1490
		private List<PlayGjClass> PlayGjList = new List<PlayGjClass>();

		// Token: 0x040005D3 RID: 1491
		private ThreadSafeDictionary<int, Players> PlayList = new ThreadSafeDictionary<int, Players>();

		// Token: 0x040005D4 RID: 1492
		private Dictionary<int, NpcClass> npcList = new Dictionary<int, NpcClass>();

		// Token: 0x040005D5 RID: 1493
		public Timer AutomaticMove = new Timer(3000.0);

		// Token: 0x040005D6 RID: 1494
		public Timer AutomaticAttack = new Timer(2500.0);

		// Token: 0x040005D7 RID: 1495
		public Timer TuDongHoiSinh;

		// Token: 0x040005D8 RID: 1496
		private static Random Ran;

		// Token: 0x040005D9 RID: 1497
		public Dictionary<int, X_Di_Thuong_Trang_Thai_Loai> TrangThai_BatThuong;

		// Token: 0x040005DA RID: 1498
		public Dictionary<int, X_Di_Thuong_Mat_Mau_Trang_Thai_Loai> TrangThai_MatMau_BatThuong;

		// Token: 0x040005DB RID: 1499
		private X_Linh_Thu_Loai _PlayCw;

		// Token: 0x040005DC RID: 1500
		private float _FLD_FACE1;

		// Token: 0x040005DD RID: 1501
		private float _FLD_FACE2;

		// Token: 0x040005DE RID: 1502
		private int _IsNpc;

		// Token: 0x040005DF RID: 1503
		private string _Name;

		// Token: 0x040005E0 RID: 1504
		private int _FLD_INDEX;

		// Token: 0x040005E1 RID: 1505
		private int _FLD_PID;

		// Token: 0x040005E2 RID: 1506
		private double _FLD_AT;

		// Token: 0x040005E3 RID: 1507
		private double _rxjhEvasion;

		// Token: 0x040005E4 RID: 1508
		private double _rxjhAccuracy;

		// Token: 0x040005E5 RID: 1509
		private float _Rxjh_X;

		// Token: 0x040005E6 RID: 1510
		private float _Rxjh_Y;

		// Token: 0x040005E7 RID: 1511
		private float _Rxjh_Z;

		// Token: 0x040005E8 RID: 1512
		private float _Rxjh_cs_X;

		// Token: 0x040005E9 RID: 1513
		private float _Rxjh_cs_Y;

		// Token: 0x040005EA RID: 1514
		private float _Rxjh_cs_Z;

		// Token: 0x040005EB RID: 1515
		private int _Rxjh_Map;

		// Token: 0x040005EC RID: 1516
		private int _Rxjh_Exp;

		// Token: 0x040005ED RID: 1517
		private int _Rxjh_Gold;

		// Token: 0x040005EE RID: 1518
		private int _Max_Rxjh_HP;

		// Token: 0x040005EF RID: 1519
		private int _Rxjh_HP;

		// Token: 0x040005F0 RID: 1520
		private int _Level;

		// Token: 0x040005F1 RID: 1521
		private double _FLD_DF;

		// Token: 0x040005F2 RID: 1522
		private int _FLD_AUTO;

		// Token: 0x040005F3 RID: 1523
		private int _FLD_BOSS;

		// Token: 0x040005F4 RID: 1524
		private int _FLD_NEWTIME;

		// Token: 0x040005F5 RID: 1525
		private bool _NPCDeath;

		// Token: 0x040005F6 RID: 1526
		private int _FLD_ROUND;

		// Token: 0x040005F7 RID: 1527
		private int _FLD_SoLuong;

		// Token: 0x040005F8 RID: 1528
		private int _FLD_QItemDrop;

		// Token: 0x040005F9 RID: 1529
		private int _FLD_QDropPP;

		// Token: 0x040005FA RID: 1530
		private int _FLD_FreeDrop;

		// Token: 0x040005FB RID: 1531
		private bool _QuaiXuatHien_DuyNhatMotLan;

		// Token: 0x040005FC RID: 1532
		private double _Monster_CamSu_Debuff_TruGiap;

		// Token: 0x040005FD RID: 1533
		private double _Monster_Ninja_Debuff_TruGiap;

		// Token: 0x040005FE RID: 1534
		private double _Monster_CamSu_Debuff_TruDamage;

		// Token: 0x040005FF RID: 1535
		public string ThanMaDaiChien = "";

		// Token: 0x04000600 RID: 1536
		public int ThanMaDaiChienTeam = 0;

		// Token: 0x04000601 RID: 1537
		public int PhongHoThanDienPoint = 0;

		// Token: 0x04000602 RID: 1538
		public int Support_TeamID = 0;

		// Token: 0x04000603 RID: 1539
		public string Support_Name = "";

		// Token: 0x04000604 RID: 1540
		public float Support_X = 0f;

		// Token: 0x04000605 RID: 1541
		public float Support_Y = 0f;

		// Token: 0x04000606 RID: 1542
		public int TBKillBoss = 0;

		// Token: 0x04000607 RID: 1543
		public DateTime ThoiGian_BiTanCong = DateTime.Now;

		// Token: 0x04000608 RID: 1544
		public bool enableNpcMove = true;

		// Token: 0x04000609 RID: 1545
		public DateTime timeNpcMove = DateTime.Now;

		// Token: 0x0400060A RID: 1546
		public int delayNpcMove = 0;

		// Token: 0x0400060B RID: 1547
		public bool enableNpcAttack = false;

		// Token: 0x0400060C RID: 1548
		public DateTime timeNpcAttack = DateTime.Now;

		// Token: 0x0400060D RID: 1549
		public int delayNpcAttack = 0;

		// Token: 0x0400060E RID: 1550
		public DateTime timeNpcDisable = DateTime.Now;

		// Token: 0x0400060F RID: 1551
		public DateTime timeNpcDie = DateTime.Now;

		// Token: 0x04000610 RID: 1552
		public DateTime timeNpcRevival = DateTime.MinValue;
	}
}
