using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Timers;
using RxjhServer.DbClss;
using RxjhServer.HelperTools;
using RxjhServer.Network;

namespace RxjhServer
{
	// Token: 0x0200009B RID: 155
	public class PlayersBes : X_Khi_Cong_Thuoc_Tinh
	{
		// Token: 0x17000268 RID: 616
		// (get) Token: 0x06000C6F RID: 3183 RVA: 0x0016C488 File Offset: 0x0016A688
		// (set) Token: 0x06000C70 RID: 3184 RVA: 0x00004F19 File Offset: 0x00003119
		public int Player_DiemHoangKim
		{
			get
			{
				return this._Player_DiemHoangKim;
			}
			set
			{
				this._Player_DiemHoangKim = value;
			}
		}

		// Token: 0x17000269 RID: 617
		// (get) Token: 0x06000C71 RID: 3185 RVA: 0x0016C4A0 File Offset: 0x0016A6A0
		// (set) Token: 0x06000C72 RID: 3186 RVA: 0x00004F23 File Offset: 0x00003123
		public int Player_NhiemVuDaTau_Level
		{
			get
			{
				return this._Player_NhiemVuDaTau_Level;
			}
			set
			{
				this._Player_NhiemVuDaTau_Level = value;
			}
		}

		// Token: 0x1700026A RID: 618
		// (get) Token: 0x06000C73 RID: 3187 RVA: 0x0016C4B8 File Offset: 0x0016A6B8
		// (set) Token: 0x06000C74 RID: 3188 RVA: 0x00004F2D File Offset: 0x0000312D
		public int Player_NhiemVuDaTau_ID
		{
			get
			{
				return this._Player_NhiemVuDaTau_ID;
			}
			set
			{
				this._Player_NhiemVuDaTau_ID = value;
			}
		}

		// Token: 0x1700026B RID: 619
		// (get) Token: 0x06000C75 RID: 3189 RVA: 0x0016C4D0 File Offset: 0x0016A6D0
		// (set) Token: 0x06000C76 RID: 3190 RVA: 0x00004F37 File Offset: 0x00003137
		public double NhanVat_ThemVao_ThienPhu_CongLuc
		{
			get
			{
				return this._NhanVat_ThemVao_ThienPhu_CongLuc;
			}
			set
			{
				this._NhanVat_ThemVao_ThienPhu_CongLuc = value;
			}
		}

		// Token: 0x1700026C RID: 620
		// (get) Token: 0x06000C77 RID: 3191 RVA: 0x0016C4E8 File Offset: 0x0016A6E8
		// (set) Token: 0x06000C78 RID: 3192 RVA: 0x00004F41 File Offset: 0x00003141
		public double NhanVat_ThemVao_ThienPhu_PhongThu
		{
			get
			{
				return this._NhanVat_ThemVao_ThienPhu_PhongThu;
			}
			set
			{
				this._NhanVat_ThemVao_ThienPhu_PhongThu = value;
			}
		}

		// Token: 0x1700026D RID: 621
		// (get) Token: 0x06000C79 RID: 3193 RVA: 0x0016C500 File Offset: 0x0016A700
		// (set) Token: 0x06000C7A RID: 3194 RVA: 0x00004F4B File Offset: 0x0000314B
		public double NhanVat_ThemVao_ThienPhu_CLVC
		{
			get
			{
				return this._NhanVat_ThemVao_ThienPhu_CLVC;
			}
			set
			{
				this._NhanVat_ThemVao_ThienPhu_CLVC = value;
			}
		}

		// Token: 0x1700026E RID: 622
		// (get) Token: 0x06000C7B RID: 3195 RVA: 0x0016C518 File Offset: 0x0016A718
		// (set) Token: 0x06000C7C RID: 3196 RVA: 0x00004F55 File Offset: 0x00003155
		public double NhanVat_ThemVao_ThienPhu_ULPT
		{
			get
			{
				return this._NhanVat_ThemVao_ThienPhu_ULPT;
			}
			set
			{
				this._NhanVat_ThemVao_ThienPhu_ULPT = value;
			}
		}

		// Token: 0x1700026F RID: 623
		// (get) Token: 0x06000C7D RID: 3197 RVA: 0x0016C530 File Offset: 0x0016A730
		// (set) Token: 0x06000C7E RID: 3198 RVA: 0x00004F5F File Offset: 0x0000315F
		public double NhanVat_ThemVao_ThienPhu_SinhMenh
		{
			get
			{
				return this._NhanVat_ThemVao_ThienPhu_SinhMenh;
			}
			set
			{
				this._NhanVat_ThemVao_ThienPhu_SinhMenh = value;
			}
		}

		// Token: 0x17000270 RID: 624
		// (get) Token: 0x06000C7F RID: 3199 RVA: 0x0016C548 File Offset: 0x0016A748
		// (set) Token: 0x06000C80 RID: 3200 RVA: 0x00004F69 File Offset: 0x00003169
		public double NhanVat_ThemVao_ThienPhu_NoiCong
		{
			get
			{
				return this._NhanVat_ThemVao_ThienPhu_NoiCong;
			}
			set
			{
				this._NhanVat_ThemVao_ThienPhu_NoiCong = value;
			}
		}

		// Token: 0x17000271 RID: 625
		// (get) Token: 0x06000C81 RID: 3201 RVA: 0x0016C560 File Offset: 0x0016A760
		// (set) Token: 0x06000C82 RID: 3202 RVA: 0x00004F73 File Offset: 0x00003173
		public double NhanVat_ThemVao_ThienPhu_NeTranh
		{
			get
			{
				return this._NhanVat_ThemVao_ThienPhu_NeTranh;
			}
			set
			{
				this._NhanVat_ThemVao_ThienPhu_NeTranh = value;
			}
		}

		// Token: 0x17000272 RID: 626
		// (get) Token: 0x06000C83 RID: 3203 RVA: 0x0016C578 File Offset: 0x0016A778
		// (set) Token: 0x06000C84 RID: 3204 RVA: 0x00004F7D File Offset: 0x0000317D
		public double NhanVat_ThemVao_ThienPhu_ChinhXac
		{
			get
			{
				return this._NhanVat_ThemVao_ThienPhu_ChinhXac;
			}
			set
			{
				this._NhanVat_ThemVao_ThienPhu_ChinhXac = value;
			}
		}

		// Token: 0x17000273 RID: 627
		// (get) Token: 0x06000C85 RID: 3205 RVA: 0x0016C590 File Offset: 0x0016A790
		// (set) Token: 0x06000C86 RID: 3206 RVA: 0x00004F87 File Offset: 0x00003187
		public int WorldBoss_Point
		{
			get
			{
				return this._WorldBoss_Point;
			}
			set
			{
				this._WorldBoss_Point = value;
			}
		}

		// Token: 0x17000274 RID: 628
		// (get) Token: 0x06000C87 RID: 3207 RVA: 0x0016C5A8 File Offset: 0x0016A7A8
		// (set) Token: 0x06000C88 RID: 3208 RVA: 0x00004F91 File Offset: 0x00003191
		public int FLD_TP_CongLuc_LV
		{
			get
			{
				return this._FLD_TP_CongLuc_LV;
			}
			set
			{
				this._FLD_TP_CongLuc_LV = value;
			}
		}

		// Token: 0x17000275 RID: 629
		// (get) Token: 0x06000C89 RID: 3209 RVA: 0x0016C5C0 File Offset: 0x0016A7C0
		// (set) Token: 0x06000C8A RID: 3210 RVA: 0x00004F9B File Offset: 0x0000319B
		public int FLD_TP_PhongThu_LV
		{
			get
			{
				return this._FLD_TP_PhongThu_LV;
			}
			set
			{
				this._FLD_TP_PhongThu_LV = value;
			}
		}

		// Token: 0x17000276 RID: 630
		// (get) Token: 0x06000C8B RID: 3211 RVA: 0x0016C5D8 File Offset: 0x0016A7D8
		// (set) Token: 0x06000C8C RID: 3212 RVA: 0x00004FA5 File Offset: 0x000031A5
		public int FLD_TP_CLVC_LV
		{
			get
			{
				return this._FLD_TP_CLVC_LV;
			}
			set
			{
				this._FLD_TP_CLVC_LV = value;
			}
		}

		// Token: 0x17000277 RID: 631
		// (get) Token: 0x06000C8D RID: 3213 RVA: 0x0016C5F0 File Offset: 0x0016A7F0
		// (set) Token: 0x06000C8E RID: 3214 RVA: 0x00004FAF File Offset: 0x000031AF
		public int FLD_TP_ULPT_LV
		{
			get
			{
				return this._FLD_TP_ULPT_LV;
			}
			set
			{
				this._FLD_TP_ULPT_LV = value;
			}
		}

		// Token: 0x17000278 RID: 632
		// (get) Token: 0x06000C8F RID: 3215 RVA: 0x0016C608 File Offset: 0x0016A808
		// (set) Token: 0x06000C90 RID: 3216 RVA: 0x00004FB9 File Offset: 0x000031B9
		public int FLD_TP_NeTranh_LV
		{
			get
			{
				return this._FLD_TP_NeTranh_LV;
			}
			set
			{
				this._FLD_TP_NeTranh_LV = value;
			}
		}

		// Token: 0x17000279 RID: 633
		// (get) Token: 0x06000C91 RID: 3217 RVA: 0x0016C620 File Offset: 0x0016A820
		// (set) Token: 0x06000C92 RID: 3218 RVA: 0x00004FC3 File Offset: 0x000031C3
		public int FLD_TP_ChinhXac_LV
		{
			get
			{
				return this._FLD_TP_ChinhXac_LV;
			}
			set
			{
				this._FLD_TP_ChinhXac_LV = value;
			}
		}

		// Token: 0x1700027A RID: 634
		// (get) Token: 0x06000C93 RID: 3219 RVA: 0x0016C638 File Offset: 0x0016A838
		// (set) Token: 0x06000C94 RID: 3220 RVA: 0x00004FCD File Offset: 0x000031CD
		public int FLD_TP_SinhMenh_LV
		{
			get
			{
				return this._FLD_TP_SinhMenh_LV;
			}
			set
			{
				this._FLD_TP_SinhMenh_LV = value;
			}
		}

		// Token: 0x1700027B RID: 635
		// (get) Token: 0x06000C95 RID: 3221 RVA: 0x0016C650 File Offset: 0x0016A850
		// (set) Token: 0x06000C96 RID: 3222 RVA: 0x00004FD7 File Offset: 0x000031D7
		public int FLD_TP_NoiCong_LV
		{
			get
			{
				return this._FLD_TP_NoiCong_LV;
			}
			set
			{
				this._FLD_TP_NoiCong_LV = value;
			}
		}

		// Token: 0x1700027C RID: 636
		// (get) Token: 0x06000C97 RID: 3223 RVA: 0x0016C668 File Offset: 0x0016A868
		// (set) Token: 0x06000C98 RID: 3224 RVA: 0x00004FE1 File Offset: 0x000031E1
		public int FLD_Player_ThienPhu
		{
			get
			{
				return this._FLD_Player_ThienPhu;
			}
			set
			{
				this._FLD_Player_ThienPhu = value;
			}
		}

		// Token: 0x1700027D RID: 637
		// (get) Token: 0x06000C99 RID: 3225 RVA: 0x0016C680 File Offset: 0x0016A880
		// (set) Token: 0x06000C9A RID: 3226 RVA: 0x00004FEB File Offset: 0x000031EB
		public double ThemVao_KinhNghiem_TanThu
		{
			get
			{
				return this._ThemVao_KinhNghiem_TanThu;
			}
			set
			{
				this._ThemVao_KinhNghiem_TanThu = value;
			}
		}

		// Token: 0x1700027E RID: 638
		// (get) Token: 0x06000C9B RID: 3227 RVA: 0x0016C698 File Offset: 0x0016A898
		// (set) Token: 0x06000C9C RID: 3228 RVA: 0x00004FF5 File Offset: 0x000031F5
		public string List_Pill_Hour
		{
			get
			{
				return this._List_Pill_Hour;
			}
			set
			{
				this._List_Pill_Hour = value;
			}
		}

		// Token: 0x1700027F RID: 639
		// (get) Token: 0x06000C9D RID: 3229 RVA: 0x0016C6B0 File Offset: 0x0016A8B0
		// (set) Token: 0x06000C9E RID: 3230 RVA: 0x00004FFF File Offset: 0x000031FF
		public int FLD_BuyEventShop
		{
			get
			{
				return this._FLD_BuyEventShop;
			}
			set
			{
				this._FLD_BuyEventShop = value;
			}
		}

		// Token: 0x17000280 RID: 640
		// (get) Token: 0x06000C9F RID: 3231 RVA: 0x0016C6C8 File Offset: 0x0016A8C8
		// (set) Token: 0x06000CA0 RID: 3232 RVA: 0x00005009 File Offset: 0x00003209
		public DateTime FLD_BuyEventShopTime
		{
			get
			{
				return this._FLD_BuyEventShopTime;
			}
			set
			{
				this._FLD_BuyEventShopTime = value;
			}
		}

		// Token: 0x17000281 RID: 641
		// (get) Token: 0x06000CA1 RID: 3233 RVA: 0x0016C6E0 File Offset: 0x0016A8E0
		// (set) Token: 0x06000CA2 RID: 3234 RVA: 0x00005013 File Offset: 0x00003213
		public string FLD_ActionInDay
		{
			get
			{
				return this._FLD_ActionInDay;
			}
			set
			{
				this._FLD_ActionInDay = value;
			}
		}

		// Token: 0x17000282 RID: 642
		// (get) Token: 0x06000CA3 RID: 3235 RVA: 0x0016C6F8 File Offset: 0x0016A8F8
		// (set) Token: 0x06000CA4 RID: 3236 RVA: 0x0000501D File Offset: 0x0000321D
		public string FLD_ActionInWeek
		{
			get
			{
				return this._FLD_ActionInWeek;
			}
			set
			{
				this._FLD_ActionInWeek = value;
			}
		}

		// Token: 0x17000283 RID: 643
		// (get) Token: 0x06000CA5 RID: 3237 RVA: 0x0016C710 File Offset: 0x0016A910
		// (set) Token: 0x06000CA6 RID: 3238 RVA: 0x00005027 File Offset: 0x00003227
		public string FLD_CheckInCode
		{
			get
			{
				return this._FLD_CheckInCode;
			}
			set
			{
				this._FLD_CheckInCode = value;
			}
		}

		// Token: 0x17000284 RID: 644
		// (get) Token: 0x06000CA7 RID: 3239 RVA: 0x0016C728 File Offset: 0x0016A928
		// (set) Token: 0x06000CA8 RID: 3240 RVA: 0x00005031 File Offset: 0x00003231
		public string CharacterPartitionID
		{
			get
			{
				return this._CharacterPartitionID;
			}
			set
			{
				this._CharacterPartitionID = value;
			}
		}

		// Token: 0x17000285 RID: 645
		// (get) Token: 0x06000CA9 RID: 3241 RVA: 0x0016C740 File Offset: 0x0016A940
		// (set) Token: 0x06000CAA RID: 3242 RVA: 0x0000503B File Offset: 0x0000323B
		public string FLD_Check_GiftCode
		{
			get
			{
				return this._FLD_Check_GiftCode;
			}
			set
			{
				this._FLD_Check_GiftCode = value;
			}
		}

		// Token: 0x17000286 RID: 646
		// (get) Token: 0x06000CAB RID: 3243 RVA: 0x0016C758 File Offset: 0x0016A958
		// (set) Token: 0x06000CAC RID: 3244 RVA: 0x00005045 File Offset: 0x00003245
		public int FLD_Member_VIP
		{
			get
			{
				return this._FLD_Member_VIP;
			}
			set
			{
				this._FLD_Member_VIP = value;
			}
		}

		// Token: 0x17000287 RID: 647
		// (get) Token: 0x06000CAD RID: 3245 RVA: 0x0016C770 File Offset: 0x0016A970
		// (set) Token: 0x06000CAE RID: 3246 RVA: 0x0000504F File Offset: 0x0000324F
		public int FLD_VIP_Point
		{
			get
			{
				return this._FLD_VIP_Point;
			}
			set
			{
				this._FLD_VIP_Point = value;
			}
		}

		// Token: 0x17000288 RID: 648
		// (get) Token: 0x06000CAF RID: 3247 RVA: 0x0016C788 File Offset: 0x0016A988
		// (set) Token: 0x06000CB0 RID: 3248 RVA: 0x00005059 File Offset: 0x00003259
		public int BangPhai_DoCongHien
		{
			get
			{
				return this._BangPhai_DoCongHien;
			}
			set
			{
				this._BangPhai_DoCongHien = value;
			}
		}

		// Token: 0x17000289 RID: 649
		// (get) Token: 0x06000CB1 RID: 3249 RVA: 0x0016C7A0 File Offset: 0x0016A9A0
		// (set) Token: 0x06000CB2 RID: 3250 RVA: 0x0016C7B8 File Offset: 0x0016A9B8
		public int Player_VoHoang
		{
			get
			{
				return this.int_108;
			}
			set
			{
				bool flag = value < 0;
				if (flag)
				{
					this.int_108 = 0;
				}
				else
				{
					this.int_108 = value;
				}
			}
		}

		// Token: 0x1700028A RID: 650
		// (get) Token: 0x06000CB3 RID: 3251 RVA: 0x0016C7E4 File Offset: 0x0016A9E4
		// (set) Token: 0x06000CB4 RID: 3252 RVA: 0x00005063 File Offset: 0x00003263
		public int CurrentlyOperatingNPC
		{
			get
			{
				return this._CurrentlyOperatingNPC;
			}
			set
			{
				this._CurrentlyOperatingNPC = value;
			}
		}

		// Token: 0x1700028B RID: 651
		// (get) Token: 0x06000CB5 RID: 3253 RVA: 0x0016C7FC File Offset: 0x0016A9FC
		// (set) Token: 0x06000CB6 RID: 3254 RVA: 0x0000506D File Offset: 0x0000326D
		public int CurrentOperationType
		{
			get
			{
				return this._currentOperationType;
			}
			set
			{
				this._currentOperationType = value;
			}
		}

		// Token: 0x1700028C RID: 652
		// (get) Token: 0x06000CB7 RID: 3255 RVA: 0x0016C814 File Offset: 0x0016AA14
		// (set) Token: 0x06000CB8 RID: 3256 RVA: 0x00005077 File Offset: 0x00003277
		public NetState Client
		{
			get
			{
				return this.netState_0;
			}
			set
			{
				this.netState_0 = value;
			}
		}

		// Token: 0x1700028D RID: 653
		// (get) Token: 0x06000CB9 RID: 3257 RVA: 0x0016C82C File Offset: 0x0016AA2C
		// (set) Token: 0x06000CBA RID: 3258 RVA: 0x00005081 File Offset: 0x00003281
		public int MartialArtsAttackPowerOfHusbandAndWife
		{
			get
			{
				bool coupleInTeam = this.CoupleInTeam;
				int num;
				if (coupleInTeam)
				{
					num = (int)((double)this.int_0 + (double)this.int_0 * 0.1);
				}
				else
				{
					num = this.int_0;
				}
				return num;
			}
			set
			{
				this.int_0 = value;
			}
		}

		// Token: 0x1700028E RID: 654
		// (get) Token: 0x06000CBB RID: 3259 RVA: 0x0016C874 File Offset: 0x0016AA74
		// (set) Token: 0x06000CBC RID: 3260 RVA: 0x0000508B File Offset: 0x0000328B
		public int MartialArtsAttackPowerOfHusbandAndWifeMP
		{
			get
			{
				bool coupleInTeam = this.CoupleInTeam;
				int num;
				if (coupleInTeam)
				{
					num = (int)((double)this._VoChong_VoCong_LucCongKich_MP + (double)this._VoChong_VoCong_LucCongKich_MP * 0.1);
				}
				else
				{
					num = this._VoChong_VoCong_LucCongKich_MP;
				}
				return num;
			}
			set
			{
				this._VoChong_VoCong_LucCongKich_MP = value;
			}
		}

		// Token: 0x1700028F RID: 655
		// (get) Token: 0x06000CBD RID: 3261 RVA: 0x0016C8BC File Offset: 0x0016AABC
		public int CharacterBeastFullServiceID
		{
			get
			{
				return this.CharacterFullServerID * 2 + 40000;
			}
		}

		// Token: 0x17000290 RID: 656
		// (get) Token: 0x06000CBE RID: 3262 RVA: 0x0016C8DC File Offset: 0x0016AADC
		// (set) Token: 0x06000CBF RID: 3263 RVA: 0x00005095 File Offset: 0x00003295
		public int CharacterPosition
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

		// Token: 0x17000291 RID: 657
		// (get) Token: 0x06000CC0 RID: 3264 RVA: 0x0016C8F4 File Offset: 0x0016AAF4
		// (set) Token: 0x06000CC1 RID: 3265 RVA: 0x0000509F File Offset: 0x0000329F
		public int Character_KhinhCong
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

		// Token: 0x17000292 RID: 658
		// (get) Token: 0x06000CC2 RID: 3266 RVA: 0x0016C90C File Offset: 0x0016AB0C
		// (set) Token: 0x06000CC3 RID: 3267 RVA: 0x000050A9 File Offset: 0x000032A9
		public int CamSu_TrangThai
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

		// Token: 0x17000293 RID: 659
		// (get) Token: 0x06000CC4 RID: 3268 RVA: 0x0016C924 File Offset: 0x0016AB24
		// (set) Token: 0x06000CC5 RID: 3269 RVA: 0x000050B3 File Offset: 0x000032B3
		public int CurrentlyActiveSkill_ID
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

		// Token: 0x17000294 RID: 660
		// (get) Token: 0x06000CC6 RID: 3270 RVA: 0x0016C93C File Offset: 0x0016AB3C
		// (set) Token: 0x06000CC7 RID: 3271 RVA: 0x000050BD File Offset: 0x000032BD
		public bool CungPhatDong_TanCongNhom
		{
			get
			{
				return this.bool_1;
			}
			set
			{
				this.bool_1 = value;
			}
		}

		// Token: 0x17000295 RID: 661
		// (get) Token: 0x06000CC8 RID: 3272 RVA: 0x0016C954 File Offset: 0x0016AB54
		// (set) Token: 0x06000CC9 RID: 3273 RVA: 0x000050C7 File Offset: 0x000032C7
		public string Userid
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

		// Token: 0x17000296 RID: 662
		// (get) Token: 0x06000CCA RID: 3274 RVA: 0x0016C96C File Offset: 0x0016AB6C
		// (set) Token: 0x06000CCB RID: 3275 RVA: 0x000050D1 File Offset: 0x000032D1
		public string Password
		{
			get
			{
				return this.string_1;
			}
			set
			{
				this.string_1 = value;
			}
		}

		// Token: 0x17000297 RID: 663
		// (get) Token: 0x06000CCC RID: 3276 RVA: 0x0016C984 File Offset: 0x0016AB84
		// (set) Token: 0x06000CCD RID: 3277 RVA: 0x000050DB File Offset: 0x000032DB
		public string lastloginip
		{
			get
			{
				return this.string_2;
			}
			set
			{
				this.string_2 = value;
			}
		}

		// Token: 0x17000298 RID: 664
		// (get) Token: 0x06000CCE RID: 3278 RVA: 0x0016C99C File Offset: 0x0016AB9C
		// (set) Token: 0x06000CCF RID: 3279 RVA: 0x000050E5 File Offset: 0x000032E5
		public string BindAccount
		{
			get
			{
				return this.string_3;
			}
			set
			{
				this.string_3 = value;
			}
		}

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x06000CD0 RID: 3280 RVA: 0x0016C9B4 File Offset: 0x0016ABB4
		// (set) Token: 0x06000CD1 RID: 3281 RVA: 0x000050EF File Offset: 0x000032EF
		public int TheLucChien_SatNhan_SoLuong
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

		// Token: 0x1700029A RID: 666
		// (get) Token: 0x06000CD2 RID: 3282 RVA: 0x0016C9CC File Offset: 0x0016ABCC
		// (set) Token: 0x06000CD3 RID: 3283 RVA: 0x000050F9 File Offset: 0x000032F9
		public int TheLucChien_TuVong_SoLuong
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

		// Token: 0x1700029B RID: 667
		// (get) Token: 0x06000CD4 RID: 3284 RVA: 0x0016C9E4 File Offset: 0x0016ABE4
		// (set) Token: 0x06000CD5 RID: 3285 RVA: 0x00005103 File Offset: 0x00003303
		public string UserName
		{
			get
			{
				return this.string_4;
			}
			set
			{
				this.string_4 = value;
			}
		}

		// Token: 0x1700029C RID: 668
		// (get) Token: 0x06000CD6 RID: 3286 RVA: 0x0016C9FC File Offset: 0x0016ABFC
		// (set) Token: 0x06000CD7 RID: 3287 RVA: 0x0000510D File Offset: 0x0000330D
		public int GangId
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

		// Token: 0x1700029D RID: 669
		// (get) Token: 0x06000CD8 RID: 3288 RVA: 0x0016CA14 File Offset: 0x0016AC14
		// (set) Token: 0x06000CD9 RID: 3289 RVA: 0x00005117 File Offset: 0x00003317
		public string GangName
		{
			get
			{
				return this.string_5;
			}
			set
			{
				this.string_5 = value;
			}
		}

		// Token: 0x1700029E RID: 670
		// (get) Token: 0x06000CDA RID: 3290 RVA: 0x0016CA2C File Offset: 0x0016AC2C
		// (set) Token: 0x06000CDB RID: 3291 RVA: 0x00005121 File Offset: 0x00003321
		public int GangLevel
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

		// Token: 0x1700029F RID: 671
		// (get) Token: 0x06000CDC RID: 3292 RVA: 0x0016CA44 File Offset: 0x0016AC44
		// (set) Token: 0x06000CDD RID: 3293 RVA: 0x0000512B File Offset: 0x0000332B
		public int GangCharacterLevel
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

		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x06000CDE RID: 3294 RVA: 0x0016CA5C File Offset: 0x0016AC5C
		// (set) Token: 0x06000CDF RID: 3295 RVA: 0x00005135 File Offset: 0x00003335
		public DateTime Gang_TimeJoin
		{
			get
			{
				return this._Gang_TimeJoin;
			}
			set
			{
				this._Gang_TimeJoin = value;
			}
		}

		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x06000CE0 RID: 3296 RVA: 0x0016CA74 File Offset: 0x0016AC74
		// (set) Token: 0x06000CE1 RID: 3297 RVA: 0x0000513F File Offset: 0x0000333F
		public int GangServiceWords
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

		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x06000CE2 RID: 3298 RVA: 0x0016CA8C File Offset: 0x0016AC8C
		// (set) Token: 0x06000CE3 RID: 3299 RVA: 0x00005149 File Offset: 0x00003349
		public byte[] GangBadge
		{
			get
			{
				return this._HuyHieuBang;
			}
			set
			{
				this._HuyHieuBang = value;
			}
		}

		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x06000CE4 RID: 3300 RVA: 0x0016CAA4 File Offset: 0x0016ACA4
		// (set) Token: 0x06000CE5 RID: 3301 RVA: 0x00005153 File Offset: 0x00003353
		public int GangDoorClothesColor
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

		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x06000CE6 RID: 3302 RVA: 0x0016CABC File Offset: 0x0016ACBC
		// (set) Token: 0x06000CE7 RID: 3303 RVA: 0x0000515D File Offset: 0x0000335D
		public string GangSupportString
		{
			get
			{
				return this._GangSupportString;
			}
			set
			{
				this._GangSupportString = value;
			}
		}

		// Token: 0x170002A5 RID: 677
		// (get) Token: 0x06000CE8 RID: 3304 RVA: 0x0016CAD4 File Offset: 0x0016ACD4
		// (set) Token: 0x06000CE9 RID: 3305 RVA: 0x00005167 File Offset: 0x00003367
		public int Player_ExpErience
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

		// Token: 0x170002A6 RID: 678
		// (get) Token: 0x06000CEA RID: 3306 RVA: 0x0016CAEC File Offset: 0x0016ACEC
		// (set) Token: 0x06000CEB RID: 3307 RVA: 0x00005171 File Offset: 0x00003371
		public long CharacterExperience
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

		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x06000CEC RID: 3308 RVA: 0x0016CB04 File Offset: 0x0016AD04
		// (set) Token: 0x06000CED RID: 3309 RVA: 0x0000517B File Offset: 0x0000337B
		public long CharacterGreatestExperience
		{
			get
			{
				return this.long_1;
			}
			set
			{
				this.long_1 = value;
			}
		}

		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x06000CEE RID: 3310 RVA: 0x0016CB1C File Offset: 0x0016AD1C
		// (set) Token: 0x06000CEF RID: 3311 RVA: 0x0016CB34 File Offset: 0x0016AD34
		public long Player_Money
		{
			get
			{
				return this.long_2;
			}
			set
			{
				bool flag = value < 0L;
				if (flag)
				{
					this.long_2 = 0L;
				}
				else
				{
					this.long_2 = value;
				}
			}
		}

		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x06000CF0 RID: 3312 RVA: 0x0016CB60 File Offset: 0x0016AD60
		// (set) Token: 0x06000CF1 RID: 3313 RVA: 0x0016CB78 File Offset: 0x0016AD78
		public long Player_MoneyX
		{
			get
			{
				return this._FLD_MoneyX;
			}
			set
			{
				bool flag = value < 0L;
				if (flag)
				{
					this._FLD_MoneyX = 0L;
				}
				else
				{
					this._FLD_MoneyX = value;
				}
			}
		}

		// Token: 0x170002AA RID: 682
		// (get) Token: 0x06000CF2 RID: 3314 RVA: 0x0016CBA4 File Offset: 0x0016ADA4
		// (set) Token: 0x06000CF3 RID: 3315 RVA: 0x00005185 File Offset: 0x00003385
		public int ThuongHaDieu_DemSo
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

		// Token: 0x170002AB RID: 683
		// (get) Token: 0x06000CF4 RID: 3316 RVA: 0x0016CBBC File Offset: 0x0016ADBC
		// (set) Token: 0x06000CF5 RID: 3317 RVA: 0x0000518F File Offset: 0x0000338F
		public int LowerRiverMonitor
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

		// Token: 0x170002AC RID: 684
		// (get) Token: 0x06000CF6 RID: 3318 RVA: 0x0016CBD4 File Offset: 0x0016ADD4
		// (set) Token: 0x06000CF7 RID: 3319 RVA: 0x00005199 File Offset: 0x00003399
		public int NgocLienHoan_DemSo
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

		// Token: 0x170002AD RID: 685
		// (get) Token: 0x06000CF8 RID: 3320 RVA: 0x0016CBEC File Offset: 0x0016ADEC
		// (set) Token: 0x06000CF9 RID: 3321 RVA: 0x000051A3 File Offset: 0x000033A3
		public int NhanVat_HP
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

		// Token: 0x170002AE RID: 686
		// (get) Token: 0x06000CFA RID: 3322 RVA: 0x0016CC04 File Offset: 0x0016AE04
		// (set) Token: 0x06000CFB RID: 3323 RVA: 0x000051AD File Offset: 0x000033AD
		public int NhanVat_WX_BUFF_SinhMenh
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

		// Token: 0x170002AF RID: 687
		// (get) Token: 0x06000CFC RID: 3324 RVA: 0x0016CC1C File Offset: 0x0016AE1C
		// (set) Token: 0x06000CFD RID: 3325 RVA: 0x000051B7 File Offset: 0x000033B7
		public int NhanVat_WX_BUFF_CongKich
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

		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x06000CFE RID: 3326 RVA: 0x0016CC34 File Offset: 0x0016AE34
		// (set) Token: 0x06000CFF RID: 3327 RVA: 0x000051C1 File Offset: 0x000033C1
		public int NhanVat_WX_BUFF_PhongNgu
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

		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x06000D00 RID: 3328 RVA: 0x0016CC4C File Offset: 0x0016AE4C
		// (set) Token: 0x06000D01 RID: 3329 RVA: 0x000051CB File Offset: 0x000033CB
		public int NhanVat_WX_BUFF_NeTranh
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

		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x06000D02 RID: 3330 RVA: 0x0016CC64 File Offset: 0x0016AE64
		// (set) Token: 0x06000D03 RID: 3331 RVA: 0x000051D5 File Offset: 0x000033D5
		public int NhanVat_WX_BUFF_NoiCong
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

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x06000D04 RID: 3332 RVA: 0x0016CC7C File Offset: 0x0016AE7C
		// (set) Token: 0x06000D05 RID: 3333 RVA: 0x000051DF File Offset: 0x000033DF
		public int NhanVat_WX_BUFF_TrungDich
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

		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x06000D06 RID: 3334 RVA: 0x0016CC94 File Offset: 0x0016AE94
		// (set) Token: 0x06000D07 RID: 3335 RVA: 0x000051E9 File Offset: 0x000033E9
		public int NhanVat_WX_BUFF_KhiCong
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

		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x06000D08 RID: 3336 RVA: 0x0016CCAC File Offset: 0x0016AEAC
		public int Total_Player_Bonus_DiemHoangKim
		{
			get
			{
				return this.Player_Pill_BonusDiemHoangKim + this.Player_VatPham_BonusDiemHoangKim + this.Player_VIP_BonusDiemHoangKim;
			}
		}

		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x06000D09 RID: 3337 RVA: 0x0016CCD4 File Offset: 0x0016AED4
		public double Total_Player_Bonus_Lucky
		{
			get
			{
				return this.FLD_TrangBi_ThemVao_HopThanh_XacXuatThanhCong_TiLePhanTram + this.FLD_NhanVat_ThemVao_HopThanh_XacXuatThanhCong_TiLePhanTram + this.GuildLevel_Bonus_Lucky + this.Vip_Bonus_LUCKY + this.TroCapGuild_Lucky;
			}
		}

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x06000D0A RID: 3338 RVA: 0x0016CD08 File Offset: 0x0016AF08
		public double Total_Player_Bonus_PerDrop
		{
			get
			{
				return this.FLD_NhanVat_ThemVao_XacXuatRotVatPham_TiLePhanTram + this.GuildLevel_Bonus_PerDrop + this.Vip_Bonus_DROP + this.TroCapGuild_DropItem;
			}
		}

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x06000D0B RID: 3339 RVA: 0x0016CD38 File Offset: 0x0016AF38
		public double Total_Player_Bonus_PerEXP
		{
			get
			{
				return this.FLD_NhanVat_ThemVao_PhanTramKinhNghiem + this.FLD_TrangBi_ThemVao_PhanTramKinhNghiem + this.FLD_Pet_ThemVao_PhanTramKinhNghiem + this.FLD_ThanThu_ThemVao_PhanTramKinhNghiem + this.GuildLevel_Bonus_PerEXP + this.ThemVao_KinhNghiem_TanThu + this.Vip_Bonus_EXP + this.TroCapGuild_DropExp;
			}
		}

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x06000D0C RID: 3340 RVA: 0x0016CD84 File Offset: 0x0016AF84
		public double Total_Player_Bonus_DropGold
		{
			get
			{
				return this.FLD_TrangBi_ThemVao_ThuHoachDuocTienTrongGame_TiLePhanTram + this.FLD_NhanVat_ThemVao_ThuHoachDuocTienTrongGame_TiLePhanTram + this.GuildLevel_Bonus_PerDropGold + this.Vip_Bonus_GOLD + this.TroCapGuild_GoldDrop;
			}
		}

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x06000D0D RID: 3341 RVA: 0x0016CDB8 File Offset: 0x0016AFB8
		public double Total_Player_Bonus_Qigong
		{
			get
			{
				return (double)this.FLD_TrangBi_ThemVao_KhiCong + (double)this.FLD_NhanVat_ThemVao_KhiCong + (double)this.NhanVat_WX_BUFF_KhiCong + (double)this.FLD_DuocPham_ThemVao_KhiCong + this.GuildLevel_Bonus_Abilities + this.Vip_Bonus_Abilities + (double)this.TroCapGuild_Qigong;
			}
		}

		// Token: 0x170002BB RID: 699
		// (get) Token: 0x06000D0E RID: 3342 RVA: 0x0016CE00 File Offset: 0x0016B000
		public int FLD_NhanVatCoBan_CongKich
		{
			get
			{
				bool flag = this.FLD_ThemVaoTiLePhanTram_CongKich < 1E-05;
				if (flag)
				{
					this.FLD_ThemVaoTiLePhanTram_CongKich = 0.0;
				}
				int num = (int)(((double)(this.FLD_CongKich + this.FLD_TrangBi_ThemVao_CongKich + this.FLD_NhanVat_ThemVao_CongKich + this.ToiCuongPhacDiem_ThemVao_CongKich) + this.Player_BuffTheLucChien_ATK + (double)((int)this.NhanVat_ThemVao_ThienPhu_CongLuc) + (double)((int)this.NhanVat_TrungSinh_ThemVao_AT) + this.FLD_NhanVat_KhiCong_CongKich + (double)this.FLD_ThanNu_ThemVao_CongKich) * (1.0 + this.FLD_TrangBi_CongKich_TyLePhanTram + this.Bonus_SuDo_AtkPercent + this.FLD_ThemVaoTiLePhanTram_CongKich + this.FLD_DuocPham_GiamBotCongKich + this.FLD_ItemOptions_ThemVao_PercentATK + this.BiTich_Bonus_ATKPercent - this.CamSu_Debuff_TruDamage)) + this.NhanVat_WX_BUFF_CongKich + this.FLD_Pet_ThemVao_CongKich + this.TitleAddedAttack + this.RoseTitleAddAttack + this.BangPhaiTitleAddedAttack + (int)this.GuildLevel_Bonus_Attack + (int)this.Vip_Bonus_ATK + this.TroCapGuild_ATK;
				return (int)((double)num * (1.0 - this.ThuocTinhNgoai_GiamDiPhanTramATK));
			}
		}

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x06000D0F RID: 3343 RVA: 0x0016CF08 File Offset: 0x0016B108
		public int FLD_NhanVatCoBan_PhongNgu
		{
			get
			{
				bool flag = this.FLD_ThemVaoTiLePhanTram_PhongNgu < 0.0001;
				if (flag)
				{
					this.FLD_ThemVaoTiLePhanTram_PhongNgu = 0.0;
				}
				return (int)((double)(this.FLD_PhongNgu + this.FLD_TrangBi_ThemVao_PhongNgu + this.FLD_NhanVat_ThemVao_PhongNgu + this.ToiCuongHongDiem_ThemVao_PhongNgu + this.FLD_ThanNu_ThemVao_PhongNgu) * (1.0 + this.FLD_ThemVaoTiLePhanTram_PhongNgu + this.FLD_DuocPham_GiamBotPhongNgu + this.FLD_ItemOptions_ThemVao_PercentDF + this.BiTich_Bonus_DEFPercent - (this.CamSu_Debuff_TruGiap + this.Ninja_Debuff_TruGiap))) + this.NhanVat_WX_BUFF_PhongNgu + this.FLD_Pet_ThemVao_PhongNgu + this.FLD_NhanVat_KhiCong_PhongNgu + this.TitleAddedDefense + this.RoseTitleAddDefense + this.BangPhaiTitleAddedDefense + (int)this.GuildLevel_Bonus_Defense;
			}
		}

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x06000D10 RID: 3344 RVA: 0x0016CFCC File Offset: 0x0016B1CC
		public int FLD_NhanVatCoBan_PhongNguNew
		{
			get
			{
				bool flag = this.FLD_ThemVaoTiLePhanTram_PhongNgu < 0.0001;
				if (flag)
				{
					this.FLD_ThemVaoTiLePhanTram_PhongNgu = 0.0;
				}
				return (int)(((double)(this.FLD_PhongNgu + this.FLD_TrangBi_ThemVao_PhongNguNew + this.FLD_NhanVat_ThemVao_PhongNgu + this.ToiCuongHongDiem_ThemVao_PhongNgu + this.FLD_ThanNu_ThemVao_PhongNgu) + this.Player_BuffTheLucChien_DEF + (double)((int)this.NhanVat_TrungSinh_ThemVao_DF) + (double)((int)this.NhanVat_ThemVao_ThienPhu_PhongThu)) * (1.0 + this.FLD_TrangBi_PhongNgu_TyLePhanTram + this.Bonus_SuDo_DefPercent + this.FLD_ThemVaoTiLePhanTram_PhongNgu + this.FLD_DuocPham_GiamBotPhongNgu + this.FLD_ItemOptions_ThemVao_PercentDF + this.BiTich_Bonus_DEFPercent - (this.CamSu_Debuff_TruGiap + this.Ninja_Debuff_TruGiap))) + this.NhanVat_WX_BUFF_PhongNgu + this.FLD_Pet_ThemVao_PhongNgu + this.FLD_NhanVat_KhiCong_PhongNgu + this.TitleAddedDefense + this.RoseTitleAddDefense + this.BangPhaiTitleAddedDefense + (int)this.GuildLevel_Bonus_Defense + (int)this.Vip_Bonus_DEF + this.TroCapGuild_DEF;
			}
		}

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x06000D11 RID: 3345 RVA: 0x0016D0C8 File Offset: 0x0016B2C8
		public int FLD_NhanVatCoBan_TrungDich
		{
			get
			{
				bool flag = this.FLD_ThemVaoTiLePhanTram_TrungDich < 0.0001;
				if (flag)
				{
					this.FLD_ThemVaoTiLePhanTram_TrungDich = 0.0;
				}
				bool flag2 = this.FLD_TrangBi_ThemVao_TrungDichTiLePhanTram < 0.0001;
				if (flag2)
				{
					this.FLD_TrangBi_ThemVao_TrungDichTiLePhanTram = 0.0;
				}
				return (int)((double)(this.FLD_TrungDich + this.FLD_TrangBi_ThemVao_TrungDich + this.FLD_NhanVat_ThemVao_TrungDich + this.FLD_NhanVat_KhiCong_TrungDich + (int)this.NhanVat_ThemVao_ThienPhu_ChinhXac) * (1.0 + this.FLD_ThemVaoTiLePhanTram_TrungDich + this.FLD_TrangBi_ThemVao_TrungDichTiLePhanTram + this.BiTich_Bonus_CXPercent)) + this.NhanVat_WX_BUFF_TrungDich + (int)this.Vip_Bonus_ACCURACY;
			}
		}

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x06000D12 RID: 3346 RVA: 0x0016D17C File Offset: 0x0016B37C
		public int FLD_NhanVatCoBan_NeTranh
		{
			get
			{
				bool flag = this.FLD_NhanVat_ThemVaoTiLePhanTram_NeTranh < 0.0001;
				if (flag)
				{
					this.FLD_NhanVat_ThemVaoTiLePhanTram_NeTranh = 0.0;
				}
				bool flag2 = this.FLD_TrangBi_ThemVao_NeTranhTiLePhanTram < 0.0001;
				if (flag2)
				{
					this.FLD_TrangBi_ThemVao_NeTranhTiLePhanTram = 0.0;
				}
				return (int)((double)(this.FLD_NeTranh + this.FLD_TrangBi_ThemVao_NeTranh + this.FLD_NhanVat_ThemVao_NeTranh + this.FLD_NhanVat_KhiCong_NeTranh + (int)this.NhanVat_ThemVao_ThienPhu_NeTranh) * (1.0 + this.FLD_NhanVat_ThemVaoTiLePhanTram_NeTranh + this.FLD_TrangBi_ThemVao_NeTranhTiLePhanTram + this.BiTich_Bonus_NTPercent)) + this.NhanVat_WX_BUFF_NeTranh + (int)this.Vip_Bonus_EVASION;
			}
		}

		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x06000D13 RID: 3347 RVA: 0x0016D230 File Offset: 0x0016B430
		public int CharacterMax_HP
		{
			get
			{
				bool flag = this.FLD_ThemVaoTiLePhanTram_HPCaoNhat < 0.0001;
				if (flag)
				{
					this.FLD_ThemVaoTiLePhanTram_HPCaoNhat = 0.0;
				}
				int num = (int)(((double)(this.CharacterIsBasicallyTheLargest_HP + this.FLD_TrangBi_ThemVao_HP + this.NhanVat_KhiCong_ThemVao_HP + this.CharactersToAddMax_HP) + this.Player_BuffTheLucChien_HP + (double)((int)this.NhanVat_ThemVao_ThienPhu_SinhMenh) + (double)((int)this.NhanVat_TrungSinh_ThemVao_HP)) * (1.0 + this.FLD_ThemVaoTiLePhanTram_HPCaoNhat + this.FLD_ThemVaoAiHongPhienDa_GioiHanHPCaoNhat + this.FLD_ItemOptions_ThemVao_PercentHP + this.BiTich_Bonus_HPPercent)) + this.NhanVat_WX_BUFF_SinhMenh + this.FLD_Pet_ThemVao_LonNhatHP + this.TitleAddedHP + this.RoseTitleAddHP + this.BangPhaiTitleAddedHP + (int)this.GuildLevel_Bonus_HP + (int)this.Bonus_SuDo_HP + (int)this.Vip_Bonus_HP + this.TroCapGuild_HP;
				return (int)((double)num * (1.0 - this.ThuocTinhHoa_GiamDiPhanTramHP));
			}
		}

		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x06000D14 RID: 3348 RVA: 0x0016D31C File Offset: 0x0016B51C
		public int CharacterMax_MP
		{
			get
			{
				bool flag = this.FLD_ThemVaoTiLePhanTram_MPCaoNhat < 0.0001;
				if (flag)
				{
					this.FLD_ThemVaoTiLePhanTram_MPCaoNhat = 0.0;
				}
				return (int)((double)(this.CharacterIsBasicallyTheLargest_MP + this.FLD_TrangBi_ThemVao_MP + this.NhanVat_KhiCong_ThemVao_MP + this.CharactersToAddMax_MP + (int)this.NhanVat_ThemVao_ThienPhu_NoiCong) * (1.0 + this.FLD_ThemVaoTiLePhanTram_MPCaoNhat + this.FLD_ItemOptions_ThemVao_PercentMP + this.BiTich_Bonus_MPPercent)) + this.NhanVat_WX_BUFF_NoiCong + (int)this.GuildLevel_Bonus_MP + (int)this.Bonus_SuDo_MP + (int)this.Vip_Bonus_MP;
			}
		}

		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x06000D15 RID: 3349 RVA: 0x0016D3B8 File Offset: 0x0016B5B8
		public double Total_SkillATK
		{
			get
			{
				return this.FLD_NhanVat_LucCongKichVoCongGiaTang_TiLePhanTram + this.FLD_NhanVat_KhiCong_LucCongKichVoCongGiaTang_TiLePhanTram + this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram + this.NhanVat_ThemVao_ThienPhu_CLVC + this.GuildLevel_Bonus_PerSkillATK + this.Bonus_SuDo_AtkSkillPercent + this.Vip_Bonus_SKILLATK + this.BiTich_Bonus_CLVCPercent;
			}
		}

		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x06000D16 RID: 3350 RVA: 0x0016D404 File Offset: 0x0016B604
		public double Total_DefSkill
		{
			get
			{
				return (this.FLD_TrangBi_LucPhongNguVoCong + this.ThanNu_KCTT3_ThemVao_ULPT + (double)this.NhanVat_KhiCong_ThemVao_LucPhongNguVoCong + this.GuildLevel_Bonus_DefSkill + this.FLD_NhanVat_ThemVao_LucPhongNguVoCong + (double)((int)this.NhanVat_ThemVao_ThienPhu_ULPT)) * (1.0 + this.Bonus_SuDo_DefSkillPercent + this.FLD_NhanVat_VoCong_LucPhongNgu_GiaTangTiLePhanTram + this.FLD_NhanVat_KhiCong_VoCong_LucPhongNgu_GiaTangTiLePhanTram + this.BiTich_Bonus_ULPTPercent) + this.Vip_Bonus_SKILLDEF;
			}
		}

		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x06000D17 RID: 3351 RVA: 0x0016D470 File Offset: 0x0016B670
		public int CharacterMax_AP
		{
			get
			{
				return this.CharacterIsBasicallyTheLargest_Barrier + this.FLD_TrangBi_ThemVao_LaChan;
			}
		}

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x06000D18 RID: 3352 RVA: 0x0016D490 File Offset: 0x0016B690
		public double NhanVat_ThemVao_PhanTramKinhNghiem
		{
			get
			{
				return this.FLD_NhanVat_ThemVao_PhanTramKinhNghiem;
			}
		}

		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x06000D19 RID: 3353 RVA: 0x0016D4A8 File Offset: 0x0016B6A8
		// (set) Token: 0x06000D1A RID: 3354 RVA: 0x000051F3 File Offset: 0x000033F3
		public int NhanVat_KhiCong_ThemVao_HP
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

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x06000D1B RID: 3355 RVA: 0x0016D4C0 File Offset: 0x0016B6C0
		// (set) Token: 0x06000D1C RID: 3356 RVA: 0x000051FD File Offset: 0x000033FD
		public int NhanVat_KhiCong_ThemVao_LucPhongNguVoCong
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

		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x06000D1D RID: 3357 RVA: 0x0016D4D8 File Offset: 0x0016B6D8
		// (set) Token: 0x06000D1E RID: 3358 RVA: 0x00005207 File Offset: 0x00003407
		public int CharacterIsBasicallyTheLargest_HP
		{
			get
			{
				return this.int_30;
			}
			set
			{
				this.int_30 = value;
			}
		}

		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x06000D1F RID: 3359 RVA: 0x0016D4F0 File Offset: 0x0016B6F0
		// (set) Token: 0x06000D20 RID: 3360 RVA: 0x00005211 File Offset: 0x00003411
		public int CharactersToAddMax_HP
		{
			get
			{
				return this.int_31;
			}
			set
			{
				this.int_31 = value;
			}
		}

		// Token: 0x170002CA RID: 714
		// (get) Token: 0x06000D21 RID: 3361 RVA: 0x0016D508 File Offset: 0x0016B708
		// (set) Token: 0x06000D22 RID: 3362 RVA: 0x0000521B File Offset: 0x0000341B
		public int NhanVat_MP
		{
			get
			{
				return this.int_32;
			}
			set
			{
				this.int_32 = value;
			}
		}

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x06000D23 RID: 3363 RVA: 0x0016D520 File Offset: 0x0016B720
		// (set) Token: 0x06000D24 RID: 3364 RVA: 0x00005225 File Offset: 0x00003425
		public int NhanVat_AP
		{
			get
			{
				return this.int_33;
			}
			set
			{
				this.int_33 = value;
			}
		}

		// Token: 0x170002CC RID: 716
		// (get) Token: 0x06000D25 RID: 3365 RVA: 0x0016D538 File Offset: 0x0016B738
		// (set) Token: 0x06000D26 RID: 3366 RVA: 0x0000522F File Offset: 0x0000342F
		public int CharacterIsBasicallyTheLargest_MP
		{
			get
			{
				return this.int_34;
			}
			set
			{
				this.int_34 = value;
			}
		}

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x06000D27 RID: 3367 RVA: 0x0016D550 File Offset: 0x0016B750
		// (set) Token: 0x06000D28 RID: 3368 RVA: 0x00005239 File Offset: 0x00003439
		public int CharactersToAddMax_MP
		{
			get
			{
				return this.int_35;
			}
			set
			{
				this.int_35 = value;
			}
		}

		// Token: 0x170002CE RID: 718
		// (get) Token: 0x06000D29 RID: 3369 RVA: 0x0016D568 File Offset: 0x0016B768
		// (set) Token: 0x06000D2A RID: 3370 RVA: 0x00005243 File Offset: 0x00003443
		public int NhanVat_KhiCong_ThemVao_MP
		{
			get
			{
				return this.int_36;
			}
			set
			{
				this.int_36 = value;
			}
		}

		// Token: 0x170002CF RID: 719
		// (get) Token: 0x06000D2B RID: 3371 RVA: 0x0016D580 File Offset: 0x0016B780
		// (set) Token: 0x06000D2C RID: 3372 RVA: 0x0000524D File Offset: 0x0000344D
		public int CharacterIsBasicallyTheLargest_Barrier
		{
			get
			{
				return this.int_37;
			}
			set
			{
				this.int_37 = value;
			}
		}

		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x06000D2D RID: 3373 RVA: 0x0016D598 File Offset: 0x0016B798
		// (set) Token: 0x06000D2E RID: 3374 RVA: 0x00005257 File Offset: 0x00003457
		public int NhanVat_SP
		{
			get
			{
				return this.int_38;
			}
			set
			{
				this.int_38 = value;
			}
		}

		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x06000D2F RID: 3375 RVA: 0x0016D5B0 File Offset: 0x0016B7B0
		// (set) Token: 0x06000D30 RID: 3376 RVA: 0x00005261 File Offset: 0x00003461
		public int CharacterMax_SP
		{
			get
			{
				return this.int_39;
			}
			set
			{
				this.int_39 = value;
			}
		}

		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x06000D31 RID: 3377 RVA: 0x0016D5C8 File Offset: 0x0016B7C8
		// (set) Token: 0x06000D32 RID: 3378 RVA: 0x0000526B File Offset: 0x0000346B
		public int Player_Qigong_point
		{
			get
			{
				return this.int_40;
			}
			set
			{
				this.int_40 = value;
			}
		}

		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x06000D33 RID: 3379 RVA: 0x0016D5E0 File Offset: 0x0016B7E0
		// (set) Token: 0x06000D34 RID: 3380 RVA: 0x00005275 File Offset: 0x00003475
		public int Player_Zx
		{
			get
			{
				return this.int_41;
			}
			set
			{
				this.int_41 = value;
			}
		}

		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x06000D35 RID: 3381 RVA: 0x0016D5F8 File Offset: 0x0016B7F8
		// (set) Token: 0x06000D36 RID: 3382 RVA: 0x0000527F File Offset: 0x0000347F
		public int Player_Level
		{
			get
			{
				return this.int_42;
			}
			set
			{
				this.int_42 = value;
			}
		}

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x06000D37 RID: 3383 RVA: 0x0016D610 File Offset: 0x0016B810
		// (set) Token: 0x06000D38 RID: 3384 RVA: 0x00005289 File Offset: 0x00003489
		public int Player_WuXun
		{
			get
			{
				return this.int_43;
			}
			set
			{
				this.int_43 = value;
			}
		}

		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x06000D39 RID: 3385 RVA: 0x0016D628 File Offset: 0x0016B828
		// (set) Token: 0x06000D3A RID: 3386 RVA: 0x00005293 File Offset: 0x00003493
		public int VoHuanGiaiDoan
		{
			get
			{
				return this.int_44;
			}
			set
			{
				this.int_44 = value;
			}
		}

		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x06000D3B RID: 3387 RVA: 0x0016D640 File Offset: 0x0016B840
		// (set) Token: 0x06000D3C RID: 3388 RVA: 0x0016D658 File Offset: 0x0016B858
		public int NhanVatThienVaAc
		{
			get
			{
				return this._NhanVatThienVaAc;
			}
			set
			{
				bool flag = this._NhanVatThienVaAc + value > 0;
				if (flag)
				{
					this._NhanVatThienVaAc = 0;
				}
				else
				{
					bool flag2 = this._NhanVatThienVaAc - value < -30000;
					if (flag2)
					{
						this._NhanVatThienVaAc = -30000;
					}
					else
					{
						this._NhanVatThienVaAc = value;
					}
				}
			}
		}

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x06000D3D RID: 3389 RVA: 0x0016D6AC File Offset: 0x0016B8AC
		// (set) Token: 0x06000D3E RID: 3390 RVA: 0x0000529D File Offset: 0x0000349D
		public int NhanVatToiAc_CapDo
		{
			get
			{
				return this._NhanVatToiAc_CapDo;
			}
			set
			{
				this._NhanVatToiAc_CapDo = value;
			}
		}

		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x06000D3F RID: 3391 RVA: 0x0016D6C4 File Offset: 0x0016B8C4
		// (set) Token: 0x06000D40 RID: 3392 RVA: 0x000052A7 File Offset: 0x000034A7
		public double NhanVat_ToiAc_GiamDropExp
		{
			get
			{
				return this._NhanVat_ToiAc_GiamDropExp;
			}
			set
			{
				this._NhanVat_ToiAc_GiamDropExp = value;
			}
		}

		// Token: 0x170002DA RID: 730
		// (get) Token: 0x06000D41 RID: 3393 RVA: 0x0016D6DC File Offset: 0x0016B8DC
		// (set) Token: 0x06000D42 RID: 3394 RVA: 0x000052B1 File Offset: 0x000034B1
		public double NhanVat_ToiAc_GiamDropGold
		{
			get
			{
				return this._NhanVat_ToiAc_GiamDropGold;
			}
			set
			{
				this._NhanVat_ToiAc_GiamDropGold = value;
			}
		}

		// Token: 0x170002DB RID: 731
		// (get) Token: 0x06000D43 RID: 3395 RVA: 0x0016D6F4 File Offset: 0x0016B8F4
		// (set) Token: 0x06000D44 RID: 3396 RVA: 0x000052BB File Offset: 0x000034BB
		public double NhanVat_ToiAc_GiamSellGold
		{
			get
			{
				return this._NhanVat_ToiAc_GiamSellGold;
			}
			set
			{
				this._NhanVat_ToiAc_GiamSellGold = value;
			}
		}

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x06000D45 RID: 3397 RVA: 0x0016D70C File Offset: 0x0016B90C
		// (set) Token: 0x06000D46 RID: 3398 RVA: 0x000052C5 File Offset: 0x000034C5
		public int NhanVat_ToiAc_CamNoiChuyenVoiNPC
		{
			get
			{
				return this._NhanVat_ToiAc_CamNoiChuyenVoiNPC;
			}
			set
			{
				this._NhanVat_ToiAc_CamNoiChuyenVoiNPC = value;
			}
		}

		// Token: 0x170002DD RID: 733
		// (get) Token: 0x06000D47 RID: 3399 RVA: 0x0016D724 File Offset: 0x0016B924
		// (set) Token: 0x06000D48 RID: 3400 RVA: 0x000052CF File Offset: 0x000034CF
		public int NhanVat_ToiAc_CamVaoKenhNonePK
		{
			get
			{
				return this._NhanVat_ToiAc_CamVaoKenhNonePK;
			}
			set
			{
				this._NhanVat_ToiAc_CamVaoKenhNonePK = value;
			}
		}

		// Token: 0x170002DE RID: 734
		// (get) Token: 0x06000D49 RID: 3401 RVA: 0x0016D73C File Offset: 0x0016B93C
		// (set) Token: 0x06000D4A RID: 3402 RVA: 0x000052D9 File Offset: 0x000034D9
		public int NhanVat_ToiAc_TruyNaToanServer
		{
			get
			{
				return this._NhanVat_ToiAc_TruyNaToanServer;
			}
			set
			{
				this._NhanVat_ToiAc_TruyNaToanServer = value;
			}
		}

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x06000D4B RID: 3403 RVA: 0x0016D754 File Offset: 0x0016B954
		// (set) Token: 0x06000D4C RID: 3404 RVA: 0x000052E3 File Offset: 0x000034E3
		public int NhanVat_ToiAc_CamBatPK
		{
			get
			{
				return this._NhanVat_ToiAc_CamBatPK;
			}
			set
			{
				this._NhanVat_ToiAc_CamBatPK = value;
			}
		}

		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x06000D4D RID: 3405 RVA: 0x0016D76C File Offset: 0x0016B96C
		// (set) Token: 0x06000D4E RID: 3406 RVA: 0x000052ED File Offset: 0x000034ED
		public int Player_Job
		{
			get
			{
				return this.int_46;
			}
			set
			{
				this.int_46 = value;
			}
		}

		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x06000D4F RID: 3407 RVA: 0x0016D784 File Offset: 0x0016B984
		// (set) Token: 0x06000D50 RID: 3408 RVA: 0x000052F7 File Offset: 0x000034F7
		public int Player_Job_leve
		{
			get
			{
				return this.int_47;
			}
			set
			{
				this.int_47 = value;
			}
		}

		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x06000D51 RID: 3409 RVA: 0x0016D79C File Offset: 0x0016B99C
		// (set) Token: 0x06000D52 RID: 3410 RVA: 0x00005301 File Offset: 0x00003501
		public byte[] CharacterNameTemplate
		{
			get
			{
				return this._CharacterNameTemplate;
			}
			set
			{
				this._CharacterNameTemplate = value;
			}
		}

		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x06000D53 RID: 3411 RVA: 0x0016D7B4 File Offset: 0x0016B9B4
		// (set) Token: 0x06000D54 RID: 3412 RVA: 0x0000530B File Offset: 0x0000350B
		public int Player_Sex
		{
			get
			{
				return this.int_48;
			}
			set
			{
				this.int_48 = value;
			}
		}

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x06000D55 RID: 3413 RVA: 0x0016D7CC File Offset: 0x0016B9CC
		// (set) Token: 0x06000D56 RID: 3414 RVA: 0x00005315 File Offset: 0x00003515
		public float NhanVatToaDo_X
		{
			get
			{
				return this.float_0;
			}
			set
			{
				this.float_0 = value;
			}
		}

		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x06000D57 RID: 3415 RVA: 0x0016D7E4 File Offset: 0x0016B9E4
		// (set) Token: 0x06000D58 RID: 3416 RVA: 0x0000531F File Offset: 0x0000351F
		public float NhanVatToaDo_Y
		{
			get
			{
				return this.float_1;
			}
			set
			{
				this.float_1 = value;
			}
		}

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x06000D59 RID: 3417 RVA: 0x0016D7FC File Offset: 0x0016B9FC
		// (set) Token: 0x06000D5A RID: 3418 RVA: 0x00005329 File Offset: 0x00003529
		public float NhanVatToaDo_Z
		{
			get
			{
				return this.float_2;
			}
			set
			{
				this.float_2 = value;
			}
		}

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x06000D5B RID: 3419 RVA: 0x0016D814 File Offset: 0x0016BA14
		// (set) Token: 0x06000D5C RID: 3420 RVA: 0x00005333 File Offset: 0x00003533
		public int NhanVatToaDo_BanDo
		{
			get
			{
				return this.int_49;
			}
			set
			{
				this.int_49 = value;
			}
		}

		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x06000D5D RID: 3421 RVA: 0x0016D82C File Offset: 0x0016BA2C
		// (set) Token: 0x06000D5E RID: 3422 RVA: 0x0000533D File Offset: 0x0000353D
		public int CharacterCurrentWeight
		{
			get
			{
				return this.int_50;
			}
			set
			{
				this.int_50 = value;
			}
		}

		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x06000D5F RID: 3423 RVA: 0x0016D844 File Offset: 0x0016BA44
		// (set) Token: 0x06000D60 RID: 3424 RVA: 0x00005347 File Offset: 0x00003547
		public int TheTotalWeightOfTheCharacter
		{
			get
			{
				return this.int_51 + this.FLD_NhanVat_KhiCong_TrongLuong;
			}
			set
			{
				this.int_51 = value;
			}
		}

		// Token: 0x170002EA RID: 746
		// (get) Token: 0x06000D61 RID: 3425 RVA: 0x0016D864 File Offset: 0x0016BA64
		// (set) Token: 0x06000D62 RID: 3426 RVA: 0x00005351 File Offset: 0x00003551
		public int CharacterPacketID
		{
			get
			{
				return this._CharacterPacketID;
			}
			set
			{
				this._CharacterPacketID = value;
			}
		}

		// Token: 0x170002EB RID: 747
		// (get) Token: 0x06000D63 RID: 3427 RVA: 0x0016D87C File Offset: 0x0016BA7C
		// (set) Token: 0x06000D64 RID: 3428 RVA: 0x0000535B File Offset: 0x0000355B
		public string OriginalServerIP
		{
			get
			{
				return this.string_7;
			}
			set
			{
				this.string_7 = value;
			}
		}

		// Token: 0x170002EC RID: 748
		// (get) Token: 0x06000D65 RID: 3429 RVA: 0x0016D894 File Offset: 0x0016BA94
		// (set) Token: 0x06000D66 RID: 3430 RVA: 0x00005365 File Offset: 0x00003565
		public int OriginalServerPort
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

		// Token: 0x170002ED RID: 749
		// (get) Token: 0x06000D67 RID: 3431 RVA: 0x0016D8AC File Offset: 0x0016BAAC
		// (set) Token: 0x06000D68 RID: 3432 RVA: 0x0000536F File Offset: 0x0000356F
		public int OriginalServerSerialNumber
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

		// Token: 0x170002EE RID: 750
		// (get) Token: 0x06000D69 RID: 3433 RVA: 0x0016D8C4 File Offset: 0x0016BAC4
		// (set) Token: 0x06000D6A RID: 3434 RVA: 0x00005379 File Offset: 0x00003579
		public int OriginalServerID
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

		// Token: 0x170002EF RID: 751
		// (get) Token: 0x06000D6B RID: 3435 RVA: 0x0016D8DC File Offset: 0x0016BADC
		// (set) Token: 0x06000D6C RID: 3436 RVA: 0x00005383 File Offset: 0x00003583
		public string SilverCoinSquareServerIP
		{
			get
			{
				return this.string_8;
			}
			set
			{
				this.string_8 = value;
			}
		}

		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x06000D6D RID: 3437 RVA: 0x0016D8F4 File Offset: 0x0016BAF4
		// (set) Token: 0x06000D6E RID: 3438 RVA: 0x0000538D File Offset: 0x0000358D
		public int SilverCoinSquareServerPort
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

		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x06000D6F RID: 3439 RVA: 0x0016D90C File Offset: 0x0016BB0C
		public int CharacterFullServerID
		{
			get
			{
				return this.Client.WorldId;
			}
		}

		// Token: 0x170002F2 RID: 754
		// (get) Token: 0x06000D70 RID: 3440 RVA: 0x0016D92C File Offset: 0x0016BB2C
		// (set) Token: 0x06000D71 RID: 3441 RVA: 0x00005397 File Offset: 0x00003597
		public int CharacterPKMode
		{
			get
			{
				return this.int_52;
			}
			set
			{
				this.int_52 = value;
			}
		}

		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x06000D72 RID: 3442 RVA: 0x0016D944 File Offset: 0x0016BB44
		// (set) Token: 0x06000D73 RID: 3443 RVA: 0x000053A1 File Offset: 0x000035A1
		public long PersonalWarehouseMoney
		{
			get
			{
				return this.long_3;
			}
			set
			{
				this.long_3 = value;
			}
		}

		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x06000D74 RID: 3444 RVA: 0x0016D95C File Offset: 0x0016BB5C
		// (set) Token: 0x06000D75 RID: 3445 RVA: 0x000053AB File Offset: 0x000035AB
		public long ComprehensiveWarehouseMoney
		{
			get
			{
				return this.long_4;
			}
			set
			{
				this.long_4 = value;
			}
		}

		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x06000D76 RID: 3446 RVA: 0x0016D974 File Offset: 0x0016BB74
		// (set) Token: 0x06000D77 RID: 3447 RVA: 0x000053B5 File Offset: 0x000035B5
		public int FLD_RXPIONT
		{
			get
			{
				return this.int_53;
			}
			set
			{
				this.int_53 = value;
			}
		}

		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x06000D78 RID: 3448 RVA: 0x0016D98C File Offset: 0x0016BB8C
		// (set) Token: 0x06000D79 RID: 3449 RVA: 0x000053BF File Offset: 0x000035BF
		public int FLD_RXPIONTX
		{
			get
			{
				return this.int_54;
			}
			set
			{
				this.int_54 = value;
			}
		}

		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x06000D7A RID: 3450 RVA: 0x0016D9A4 File Offset: 0x0016BBA4
		// (set) Token: 0x06000D7B RID: 3451 RVA: 0x000053C9 File Offset: 0x000035C9
		public int FLD_GIFTPOINT
		{
			get
			{
				return this._FLD_GIFTPOINT;
			}
			set
			{
				this._FLD_GIFTPOINT = value;
			}
		}

		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x06000D7C RID: 3452 RVA: 0x0016D9BC File Offset: 0x0016BBBC
		// (set) Token: 0x06000D7D RID: 3453 RVA: 0x000053D3 File Offset: 0x000035D3
		public int FLD_Coin
		{
			get
			{
				return this.int_55;
			}
			set
			{
				this.int_55 = value;
			}
		}

		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x06000D7E RID: 3454 RVA: 0x0016D9D4 File Offset: 0x0016BBD4
		// (set) Token: 0x06000D7F RID: 3455 RVA: 0x000053DD File Offset: 0x000035DD
		public int Rxjh_WX
		{
			get
			{
				return this.int_56;
			}
			set
			{
				this.int_56 = value;
			}
		}

		// Token: 0x170002FA RID: 762
		// (get) Token: 0x06000D80 RID: 3456 RVA: 0x0016D9EC File Offset: 0x0016BBEC
		// (set) Token: 0x06000D81 RID: 3457 RVA: 0x000053E7 File Offset: 0x000035E7
		public int FLD_VIP
		{
			get
			{
				return this.int_57;
			}
			set
			{
				this.int_57 = value;
			}
		}

		// Token: 0x170002FB RID: 763
		// (get) Token: 0x06000D82 RID: 3458 RVA: 0x0016DA04 File Offset: 0x0016BC04
		// (set) Token: 0x06000D83 RID: 3459 RVA: 0x000053F1 File Offset: 0x000035F1
		public DateTime FLD_VIPTIM
		{
			get
			{
				return this.dateTime_0;
			}
			set
			{
				this.dateTime_0 = value;
			}
		}

		// Token: 0x170002FC RID: 764
		// (get) Token: 0x06000D84 RID: 3460 RVA: 0x0016DA1C File Offset: 0x0016BC1C
		// (set) Token: 0x06000D85 RID: 3461 RVA: 0x000053FB File Offset: 0x000035FB
		public int FLD_CongKichTocDo
		{
			get
			{
				return this.int_58;
			}
			set
			{
				this.int_58 = value;
			}
		}

		// Token: 0x170002FD RID: 765
		// (get) Token: 0x06000D86 RID: 3462 RVA: 0x0016DA34 File Offset: 0x0016BC34
		// (set) Token: 0x06000D87 RID: 3463 RVA: 0x00005405 File Offset: 0x00003605
		public int FLD_LoaiSanXuat
		{
			get
			{
				return this.int_59;
			}
			set
			{
				this.int_59 = value;
			}
		}

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x06000D88 RID: 3464 RVA: 0x0016DA4C File Offset: 0x0016BC4C
		// (set) Token: 0x06000D89 RID: 3465 RVA: 0x0000540F File Offset: 0x0000360F
		public int FLD_LevelSanXuat
		{
			get
			{
				return this.int_60;
			}
			set
			{
				this.int_60 = value;
			}
		}

		// Token: 0x170002FF RID: 767
		// (get) Token: 0x06000D8A RID: 3466 RVA: 0x0016DA64 File Offset: 0x0016BC64
		// (set) Token: 0x06000D8B RID: 3467 RVA: 0x0016DA7C File Offset: 0x0016BC7C
		public int FLD_TrinhDoSanXuat
		{
			get
			{
				return this.int_61;
			}
			set
			{
				bool flag = value >= 1500;
				if (flag)
				{
					this.int_61 = 1500;
				}
				else
				{
					this.int_61 = value;
				}
			}
		}

		// Token: 0x17000300 RID: 768
		// (get) Token: 0x06000D8C RID: 3468 RVA: 0x0016DAB4 File Offset: 0x0016BCB4
		// (set) Token: 0x06000D8D RID: 3469 RVA: 0x00005419 File Offset: 0x00003619
		public string FLD_Couple
		{
			get
			{
				return this.string_9;
			}
			set
			{
				this.string_9 = value;
			}
		}

		// Token: 0x17000301 RID: 769
		// (get) Token: 0x06000D8E RID: 3470 RVA: 0x0016DACC File Offset: 0x0016BCCC
		// (set) Token: 0x06000D8F RID: 3471 RVA: 0x00005423 File Offset: 0x00003623
		public string FLD_CoupleRing
		{
			get
			{
				return this._FLD_CoupleRing;
			}
			set
			{
				this._FLD_CoupleRing = value;
			}
		}

		// Token: 0x17000302 RID: 770
		// (get) Token: 0x06000D90 RID: 3472 RVA: 0x0016DAE4 File Offset: 0x0016BCE4
		// (set) Token: 0x06000D91 RID: 3473 RVA: 0x0000542D File Offset: 0x0000362D
		public int FLD_Couple_Love
		{
			get
			{
				return this.int_62;
			}
			set
			{
				this.int_62 = value;
			}
		}

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x06000D92 RID: 3474 RVA: 0x0016DAFC File Offset: 0x0016BCFC
		// (set) Token: 0x06000D93 RID: 3475 RVA: 0x00005437 File Offset: 0x00003637
		public string FLD_TemporaryMasters
		{
			get
			{
				return this.string_6;
			}
			set
			{
				this.string_6 = value;
			}
		}

		// Token: 0x17000304 RID: 772
		// (get) Token: 0x06000D94 RID: 3476 RVA: 0x0016DB14 File Offset: 0x0016BD14
		// (set) Token: 0x06000D95 RID: 3477 RVA: 0x00005441 File Offset: 0x00003641
		public bool CanFormAStateOfMaster_DiscipleRelationShip
		{
			get
			{
				return this.bool_0;
			}
			set
			{
				this.bool_0 = value;
			}
		}

		// Token: 0x17000305 RID: 773
		// (get) Token: 0x06000D96 RID: 3478 RVA: 0x0016DB2C File Offset: 0x0016BD2C
		// (set) Token: 0x06000D97 RID: 3479 RVA: 0x0000544B File Offset: 0x0000364B
		public DateTime GiaiTru_QuanHeThayTro_ThoiGian
		{
			get
			{
				return this.dateTime_1;
			}
			set
			{
				this.dateTime_1 = value;
			}
		}

		// Token: 0x17000306 RID: 774
		// (get) Token: 0x06000D98 RID: 3480 RVA: 0x0016DB44 File Offset: 0x0016BD44
		// (set) Token: 0x06000D99 RID: 3481 RVA: 0x00005455 File Offset: 0x00003655
		public int FLD_HonorID
		{
			get
			{
				return this._FLD_HonorID;
			}
			set
			{
				this._FLD_HonorID = value;
			}
		}

		// Token: 0x17000307 RID: 775
		// (get) Token: 0x06000D9A RID: 3482 RVA: 0x0016DB5C File Offset: 0x0016BD5C
		// (set) Token: 0x06000D9B RID: 3483 RVA: 0x0000545F File Offset: 0x0000365F
		public int HonorID_
		{
			get
			{
				return this._VoLamHonorID_;
			}
			set
			{
				this._VoLamHonorID_ = value;
			}
		}

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x06000D9C RID: 3484 RVA: 0x0016DB74 File Offset: 0x0016BD74
		// (set) Token: 0x06000D9D RID: 3485 RVA: 0x00005469 File Offset: 0x00003669
		public bool PlayerTuVong
		{
			get
			{
				bool flag = this.NhanVat_HP <= 0;
				if (flag)
				{
					this._PlayerTuVong = true;
				}
				return this._PlayerTuVong;
			}
			set
			{
				this._PlayerTuVong = value;
			}
		}

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x06000D9E RID: 3486 RVA: 0x0016DBA8 File Offset: 0x0016BDA8
		// (set) Token: 0x06000D9F RID: 3487 RVA: 0x00005473 File Offset: 0x00003673
		public string TheLucChien_PhePhai
		{
			get
			{
				return this._TheLucChienPhePhai;
			}
			set
			{
				this._TheLucChienPhePhai = value;
			}
		}

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x06000DA0 RID: 3488 RVA: 0x0016DBC0 File Offset: 0x0016BDC0
		// (set) Token: 0x06000DA1 RID: 3489 RVA: 0x0000547D File Offset: 0x0000367D
		public int FLD_PVP_Piont
		{
			get
			{
				return this.int_63;
			}
			set
			{
				this.int_63 = value;
			}
		}

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x06000DA2 RID: 3490 RVA: 0x0016DBD8 File Offset: 0x0016BDD8
		// (set) Token: 0x06000DA3 RID: 3491 RVA: 0x00005487 File Offset: 0x00003687
		public bool Cash_TaiKhoanTrangThai
		{
			get
			{
				return this.bool_2;
			}
			set
			{
				this.bool_2 = value;
			}
		}

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x06000DA4 RID: 3492 RVA: 0x0016DBF0 File Offset: 0x0016BDF0
		// (set) Token: 0x06000DA5 RID: 3493 RVA: 0x00005491 File Offset: 0x00003691
		public bool WhetherToBet
		{
			get
			{
				return this.bool_3;
			}
			set
			{
				this.bool_3 = value;
			}
		}

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x06000DA6 RID: 3494 RVA: 0x0016DC08 File Offset: 0x0016BE08
		// (set) Token: 0x06000DA7 RID: 3495 RVA: 0x0000549B File Offset: 0x0000369B
		public int BettingOnTheSpecialCode
		{
			get
			{
				return this.int_64;
			}
			set
			{
				this.int_64 = value;
			}
		}

		// Token: 0x1700030E RID: 782
		// (get) Token: 0x06000DA8 RID: 3496 RVA: 0x0016DC20 File Offset: 0x0016BE20
		// (set) Token: 0x06000DA9 RID: 3497 RVA: 0x000054A5 File Offset: 0x000036A5
		public string DatCuocVao_TyLeCuocVaTienThuong
		{
			get
			{
				return this.string_10;
			}
			set
			{
				this.string_10 = value;
			}
		}

		// Token: 0x1700030F RID: 783
		// (get) Token: 0x06000DAA RID: 3498 RVA: 0x0016DC38 File Offset: 0x0016BE38
		// (set) Token: 0x06000DAB RID: 3499 RVA: 0x000054AF File Offset: 0x000036AF
		public double FLD_DuocPham_GiamBotCongKich
		{
			get
			{
				return this._FLD_DuocPham_GiamBotCongKich;
			}
			set
			{
				this._FLD_DuocPham_GiamBotCongKich = value;
			}
		}

		// Token: 0x17000310 RID: 784
		// (get) Token: 0x06000DAC RID: 3500 RVA: 0x0016DC50 File Offset: 0x0016BE50
		// (set) Token: 0x06000DAD RID: 3501 RVA: 0x000054B9 File Offset: 0x000036B9
		public double FLD_DuocPham_GiamBotPhongNgu
		{
			get
			{
				return this._FLD_DuocPham_GiamBotPhongNgu;
			}
			set
			{
				this._FLD_DuocPham_GiamBotPhongNgu = value;
			}
		}

		// Token: 0x17000311 RID: 785
		// (get) Token: 0x06000DAE RID: 3502 RVA: 0x0016DC68 File Offset: 0x0016BE68
		// (set) Token: 0x06000DAF RID: 3503 RVA: 0x000054C3 File Offset: 0x000036C3
		public int RoseTitleAddHP
		{
			get
			{
				return this._addHPForTheTitleOfRose;
			}
			set
			{
				this._addHPForTheTitleOfRose = value;
			}
		}

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x06000DB0 RID: 3504 RVA: 0x0016DC80 File Offset: 0x0016BE80
		// (set) Token: 0x06000DB1 RID: 3505 RVA: 0x000054CD File Offset: 0x000036CD
		public int RoseTitleAddDefense
		{
			get
			{
				return this._roseTitleAdditionalDefense;
			}
			set
			{
				this._roseTitleAdditionalDefense = value;
			}
		}

		// Token: 0x17000313 RID: 787
		// (get) Token: 0x06000DB2 RID: 3506 RVA: 0x0016DC98 File Offset: 0x0016BE98
		// (set) Token: 0x06000DB3 RID: 3507 RVA: 0x000054D7 File Offset: 0x000036D7
		public int RoseTitleAddAttack
		{
			get
			{
				return this._additionalAttackOnTheTitleOfRose;
			}
			set
			{
				this._additionalAttackOnTheTitleOfRose = value;
			}
		}

		// Token: 0x17000314 RID: 788
		// (get) Token: 0x06000DB4 RID: 3508 RVA: 0x0016DCB0 File Offset: 0x0016BEB0
		// (set) Token: 0x06000DB5 RID: 3509 RVA: 0x000054E1 File Offset: 0x000036E1
		public int BangPhaiTitleAddedHP
		{
			get
			{
				return this._addedHPToTheTitleOfMartialArt;
			}
			set
			{
				this._addedHPToTheTitleOfMartialArt = value;
			}
		}

		// Token: 0x17000315 RID: 789
		// (get) Token: 0x06000DB6 RID: 3510 RVA: 0x0016DCC8 File Offset: 0x0016BEC8
		// (set) Token: 0x06000DB7 RID: 3511 RVA: 0x000054EB File Offset: 0x000036EB
		public int BangPhaiTitleAddedDefense
		{
			get
			{
				return this._theTitleOfMartialArtAddsDefense;
			}
			set
			{
				this._theTitleOfMartialArtAddsDefense = value;
			}
		}

		// Token: 0x17000316 RID: 790
		// (get) Token: 0x06000DB8 RID: 3512 RVA: 0x0016DCE0 File Offset: 0x0016BEE0
		// (set) Token: 0x06000DB9 RID: 3513 RVA: 0x000054F5 File Offset: 0x000036F5
		public int BangPhaiTitleAddedAttack
		{
			get
			{
				return this._additionalAttackOnTheTitleOfSect;
			}
			set
			{
				this._additionalAttackOnTheTitleOfSect = value;
			}
		}

		// Token: 0x17000317 RID: 791
		// (get) Token: 0x06000DBA RID: 3514 RVA: 0x0016DCF8 File Offset: 0x0016BEF8
		// (set) Token: 0x06000DBB RID: 3515 RVA: 0x000054FF File Offset: 0x000036FF
		public int TitleAddedHP
		{
			get
			{
				return this._addHpToTitle;
			}
			set
			{
				this._addHpToTitle = value;
			}
		}

		// Token: 0x17000318 RID: 792
		// (get) Token: 0x06000DBC RID: 3516 RVA: 0x0016DD10 File Offset: 0x0016BF10
		// (set) Token: 0x06000DBD RID: 3517 RVA: 0x00005509 File Offset: 0x00003709
		public int TitleAddedDefense
		{
			get
			{
				return this._titleAdditionalDefense;
			}
			set
			{
				this._titleAdditionalDefense = value;
			}
		}

		// Token: 0x17000319 RID: 793
		// (get) Token: 0x06000DBE RID: 3518 RVA: 0x0016DD28 File Offset: 0x0016BF28
		// (set) Token: 0x06000DBF RID: 3519 RVA: 0x00005513 File Offset: 0x00003713
		public int TitleAddedAttack
		{
			get
			{
				return this._titleAdditionalAttack;
			}
			set
			{
				this._titleAdditionalAttack = value;
			}
		}

		// Token: 0x1700031A RID: 794
		// (get) Token: 0x06000DC0 RID: 3520 RVA: 0x0016DD40 File Offset: 0x0016BF40
		// (set) Token: 0x06000DC1 RID: 3521 RVA: 0x0000551D File Offset: 0x0000371D
		public int CharacterAdditionalCombatPower
		{
			get
			{
				return this._characterAdditionalCombatPower;
			}
			set
			{
				this._characterAdditionalCombatPower = value;
			}
		}

		// Token: 0x1700031B RID: 795
		// (get) Token: 0x06000DC2 RID: 3522 RVA: 0x0016DD58 File Offset: 0x0016BF58
		// (set) Token: 0x06000DC3 RID: 3523 RVA: 0x00005527 File Offset: 0x00003727
		public int CharactersAddMartialArtsPower
		{
			get
			{
				return this._charactersAddMartialArtsPower;
			}
			set
			{
				this._charactersAddMartialArtsPower = value;
			}
		}

		// Token: 0x1700031C RID: 796
		// (get) Token: 0x06000DC4 RID: 3524 RVA: 0x0016DD70 File Offset: 0x0016BF70
		public int NhanVat_ThemVao_PVPChienLuc
		{
			get
			{
				return this.CharacterAdditionalCombatPower + this.CharactersAddMartialArtsPower;
			}
		}

		// Token: 0x1700031D RID: 797
		// (get) Token: 0x06000DC5 RID: 3525 RVA: 0x0016DD90 File Offset: 0x0016BF90
		// (set) Token: 0x06000DC6 RID: 3526 RVA: 0x00005531 File Offset: 0x00003731
		public double FLD_ThemVaoTiLePhanTram_CongKich
		{
			get
			{
				return this.double_173;
			}
			set
			{
				this.double_173 = value;
			}
		}

		// Token: 0x1700031E RID: 798
		// (get) Token: 0x06000DC7 RID: 3527 RVA: 0x0016DDA8 File Offset: 0x0016BFA8
		// (set) Token: 0x06000DC8 RID: 3528 RVA: 0x0000553B File Offset: 0x0000373B
		public double FLD_ThemVaoTiLePhanTram_PhongNgu
		{
			get
			{
				return this.double_174;
			}
			set
			{
				this.double_174 = value;
			}
		}

		// Token: 0x1700031F RID: 799
		// (get) Token: 0x06000DC9 RID: 3529 RVA: 0x0016DDC0 File Offset: 0x0016BFC0
		// (set) Token: 0x06000DCA RID: 3530 RVA: 0x00005545 File Offset: 0x00003745
		public double FLD_ThemVaoTiLePhanTram_TrungDich
		{
			get
			{
				return this.double_175;
			}
			set
			{
				this.double_175 = value;
			}
		}

		// Token: 0x17000320 RID: 800
		// (get) Token: 0x06000DCB RID: 3531 RVA: 0x0016DDD8 File Offset: 0x0016BFD8
		// (set) Token: 0x06000DCC RID: 3532 RVA: 0x0000554F File Offset: 0x0000374F
		public double FLD_NhanVat_ThemVaoTiLePhanTram_NeTranh
		{
			get
			{
				return this.double_176;
			}
			set
			{
				this.double_176 = value;
			}
		}

		// Token: 0x17000321 RID: 801
		// (get) Token: 0x06000DCD RID: 3533 RVA: 0x0016DDF0 File Offset: 0x0016BFF0
		// (set) Token: 0x06000DCE RID: 3534 RVA: 0x00005559 File Offset: 0x00003759
		public double FLD_ThemVaoAiHongPhienDa_GioiHanHPCaoNhat
		{
			get
			{
				return this._FLD_ThemVaoAiHongPhienDa_GioiHanHPCaoNhat;
			}
			set
			{
				this._FLD_ThemVaoAiHongPhienDa_GioiHanHPCaoNhat = value;
			}
		}

		// Token: 0x17000322 RID: 802
		// (get) Token: 0x06000DCF RID: 3535 RVA: 0x0016DE08 File Offset: 0x0016C008
		// (set) Token: 0x06000DD0 RID: 3536 RVA: 0x00005563 File Offset: 0x00003763
		public double FLD_ThemVaoTiLePhanTram_HPCaoNhat
		{
			get
			{
				return this.double_177;
			}
			set
			{
				this.double_177 = value;
			}
		}

		// Token: 0x17000323 RID: 803
		// (get) Token: 0x06000DD1 RID: 3537 RVA: 0x0016DE20 File Offset: 0x0016C020
		// (set) Token: 0x06000DD2 RID: 3538 RVA: 0x0000556D File Offset: 0x0000376D
		public double FLD_ThemVaoTiLePhanTram_MPCaoNhat
		{
			get
			{
				return this.double_178;
			}
			set
			{
				this.double_178 = value;
			}
		}

		// Token: 0x17000324 RID: 804
		// (get) Token: 0x06000DD3 RID: 3539 RVA: 0x0016DE38 File Offset: 0x0016C038
		// (set) Token: 0x06000DD4 RID: 3540 RVA: 0x00005577 File Offset: 0x00003777
		public int FLD_Tam
		{
			get
			{
				return this.int_65;
			}
			set
			{
				this.int_65 = value;
			}
		}

		// Token: 0x17000325 RID: 805
		// (get) Token: 0x06000DD5 RID: 3541 RVA: 0x0016DE50 File Offset: 0x0016C050
		// (set) Token: 0x06000DD6 RID: 3542 RVA: 0x00005581 File Offset: 0x00003781
		public int FLD_The
		{
			get
			{
				return this.int_66;
			}
			set
			{
				this.int_66 = value;
			}
		}

		// Token: 0x17000326 RID: 806
		// (get) Token: 0x06000DD7 RID: 3543 RVA: 0x0016DE68 File Offset: 0x0016C068
		// (set) Token: 0x06000DD8 RID: 3544 RVA: 0x0000558B File Offset: 0x0000378B
		public int FLD_Luc
		{
			get
			{
				return this.int_67;
			}
			set
			{
				this.int_67 = value;
			}
		}

		// Token: 0x17000327 RID: 807
		// (get) Token: 0x06000DD9 RID: 3545 RVA: 0x0016DE80 File Offset: 0x0016C080
		// (set) Token: 0x06000DDA RID: 3546 RVA: 0x00005595 File Offset: 0x00003795
		public int FLD_Than
		{
			get
			{
				return this.int_68;
			}
			set
			{
				this.int_68 = value;
			}
		}

		// Token: 0x17000328 RID: 808
		// (get) Token: 0x06000DDB RID: 3547 RVA: 0x0016DE98 File Offset: 0x0016C098
		// (set) Token: 0x06000DDC RID: 3548 RVA: 0x0000559F File Offset: 0x0000379F
		public int FLD_CongKich
		{
			get
			{
				return this.int_69;
			}
			set
			{
				this.int_69 = value;
			}
		}

		// Token: 0x17000329 RID: 809
		// (get) Token: 0x06000DDD RID: 3549 RVA: 0x0016DEB0 File Offset: 0x0016C0B0
		// (set) Token: 0x06000DDE RID: 3550 RVA: 0x000055A9 File Offset: 0x000037A9
		public double CongKichThapNhat
		{
			get
			{
				return this.double_179;
			}
			set
			{
				this.double_179 = value;
			}
		}

		// Token: 0x1700032A RID: 810
		// (get) Token: 0x06000DDF RID: 3551 RVA: 0x0016DEC8 File Offset: 0x0016C0C8
		// (set) Token: 0x06000DE0 RID: 3552 RVA: 0x000055B3 File Offset: 0x000037B3
		public int FLD_CongKichThapNhat
		{
			get
			{
				return this._FLD_CongKichThapNhat;
			}
			set
			{
				this._FLD_CongKichThapNhat = value;
			}
		}

		// Token: 0x1700032B RID: 811
		// (get) Token: 0x06000DE1 RID: 3553 RVA: 0x0016DEE0 File Offset: 0x0016C0E0
		// (set) Token: 0x06000DE2 RID: 3554 RVA: 0x000055BD File Offset: 0x000037BD
		public int FLD_LonNhatCongKich
		{
			get
			{
				return this.int_70;
			}
			set
			{
				this.int_70 = value;
			}
		}

		// Token: 0x1700032C RID: 812
		// (get) Token: 0x06000DE3 RID: 3555 RVA: 0x0016DEF8 File Offset: 0x0016C0F8
		// (set) Token: 0x06000DE4 RID: 3556 RVA: 0x000055C7 File Offset: 0x000037C7
		public int FLD_TrungDich
		{
			get
			{
				return this.int_71;
			}
			set
			{
				this.int_71 = value;
			}
		}

		// Token: 0x1700032D RID: 813
		// (get) Token: 0x06000DE5 RID: 3557 RVA: 0x0016DF10 File Offset: 0x0016C110
		// (set) Token: 0x06000DE6 RID: 3558 RVA: 0x000055D1 File Offset: 0x000037D1
		public int FLD_PhongNgu
		{
			get
			{
				return this.int_72;
			}
			set
			{
				this.int_72 = value;
			}
		}

		// Token: 0x1700032E RID: 814
		// (get) Token: 0x06000DE7 RID: 3559 RVA: 0x0016DF28 File Offset: 0x0016C128
		// (set) Token: 0x06000DE8 RID: 3560 RVA: 0x000055DB File Offset: 0x000037DB
		public int FLD_NeTranh
		{
			get
			{
				return this.int_73;
			}
			set
			{
				this.int_73 = value;
			}
		}

		// Token: 0x1700032F RID: 815
		// (get) Token: 0x06000DE9 RID: 3561 RVA: 0x0016DF40 File Offset: 0x0016C140
		// (set) Token: 0x06000DEA RID: 3562 RVA: 0x000055E5 File Offset: 0x000037E5
		public DateTime FLD_NgayKiNiemKetHon
		{
			get
			{
				return this.dateTime_2;
			}
			set
			{
				this.dateTime_2 = value;
			}
		}

		// Token: 0x17000330 RID: 816
		// (get) Token: 0x06000DEB RID: 3563 RVA: 0x0016DF58 File Offset: 0x0016C158
		// (set) Token: 0x06000DEC RID: 3564 RVA: 0x000055EF File Offset: 0x000037EF
		public double FLD_NhanVat_KhiCong_CongKich
		{
			get
			{
				return this.double_180;
			}
			set
			{
				this.double_180 = value;
			}
		}

		// Token: 0x17000331 RID: 817
		// (get) Token: 0x06000DED RID: 3565 RVA: 0x0016DF70 File Offset: 0x0016C170
		// (set) Token: 0x06000DEE RID: 3566 RVA: 0x000055F9 File Offset: 0x000037F9
		public int FLD_NhanVat_KhiCong_TrungDich
		{
			get
			{
				return this.int_74;
			}
			set
			{
				this.int_74 = value;
			}
		}

		// Token: 0x17000332 RID: 818
		// (get) Token: 0x06000DEF RID: 3567 RVA: 0x0016DF88 File Offset: 0x0016C188
		// (set) Token: 0x06000DF0 RID: 3568 RVA: 0x00005603 File Offset: 0x00003803
		public int FLD_NhanVat_KhiCong_PhongNgu
		{
			get
			{
				return this.int_75;
			}
			set
			{
				this.int_75 = value;
			}
		}

		// Token: 0x17000333 RID: 819
		// (get) Token: 0x06000DF1 RID: 3569 RVA: 0x0016DFA0 File Offset: 0x0016C1A0
		// (set) Token: 0x06000DF2 RID: 3570 RVA: 0x0000560D File Offset: 0x0000380D
		public int FLD_NhanVat_KhiCong_TrongLuong
		{
			get
			{
				return this.int_76;
			}
			set
			{
				this.int_76 = value;
			}
		}

		// Token: 0x17000334 RID: 820
		// (get) Token: 0x06000DF3 RID: 3571 RVA: 0x0016DFB8 File Offset: 0x0016C1B8
		// (set) Token: 0x06000DF4 RID: 3572 RVA: 0x00005617 File Offset: 0x00003817
		public int FLD_NhanVat_KhiCong_NeTranh
		{
			get
			{
				return this.int_77;
			}
			set
			{
				this.int_77 = value;
			}
		}

		// Token: 0x17000335 RID: 821
		// (get) Token: 0x06000DF5 RID: 3573 RVA: 0x0016DFD0 File Offset: 0x0016C1D0
		// (set) Token: 0x06000DF6 RID: 3574 RVA: 0x00005621 File Offset: 0x00003821
		public double FLD_NhanVat_LucCongKichVoCongGiaTang_TiLePhanTram
		{
			get
			{
				return this.double_181;
			}
			set
			{
				this.double_181 = value;
			}
		}

		// Token: 0x17000336 RID: 822
		// (get) Token: 0x06000DF7 RID: 3575 RVA: 0x0016DFE8 File Offset: 0x0016C1E8
		// (set) Token: 0x06000DF8 RID: 3576 RVA: 0x0000562B File Offset: 0x0000382B
		public double FLD_NhanVat_VoCong_LucPhongNgu_GiaTangTiLePhanTram
		{
			get
			{
				return this.double_182;
			}
			set
			{
				this.double_182 = value;
			}
		}

		// Token: 0x17000337 RID: 823
		// (get) Token: 0x06000DF9 RID: 3577 RVA: 0x0016E000 File Offset: 0x0016C200
		// (set) Token: 0x06000DFA RID: 3578 RVA: 0x00005635 File Offset: 0x00003835
		public double FLD_NhanVat_KhiCong_LucCongKichVoCongGiaTang_TiLePhanTram
		{
			get
			{
				return this.double_183;
			}
			set
			{
				this.double_183 = value;
			}
		}

		// Token: 0x17000338 RID: 824
		// (get) Token: 0x06000DFB RID: 3579 RVA: 0x0016E018 File Offset: 0x0016C218
		// (set) Token: 0x06000DFC RID: 3580 RVA: 0x0000563F File Offset: 0x0000383F
		public double FLD_NhanVat_KhiCong_VoCong_LucPhongNgu_GiaTangTiLePhanTram
		{
			get
			{
				return this.double_184;
			}
			set
			{
				this.double_184 = value;
			}
		}

		// Token: 0x17000339 RID: 825
		// (get) Token: 0x06000DFD RID: 3581 RVA: 0x0016E030 File Offset: 0x0016C230
		// (set) Token: 0x06000DFE RID: 3582 RVA: 0x00005649 File Offset: 0x00003849
		public double FLD_NhanVat_ThemVao_LucPhongNguVoCong
		{
			get
			{
				return this._FLD_NhanVat_ThemVao_LucPhongNguVoCong;
			}
			set
			{
				this._FLD_NhanVat_ThemVao_LucPhongNguVoCong = value;
			}
		}

		// Token: 0x1700033A RID: 826
		// (get) Token: 0x06000DFF RID: 3583 RVA: 0x0016E048 File Offset: 0x0016C248
		// (set) Token: 0x06000E00 RID: 3584 RVA: 0x00005653 File Offset: 0x00003853
		public int FLD_NhanVat_ThemVao_CongKich
		{
			get
			{
				return this.int_78;
			}
			set
			{
				this.int_78 = value;
			}
		}

		// Token: 0x1700033B RID: 827
		// (get) Token: 0x06000E01 RID: 3585 RVA: 0x0016E060 File Offset: 0x0016C260
		// (set) Token: 0x06000E02 RID: 3586 RVA: 0x0000565D File Offset: 0x0000385D
		public int FLD_ThanNu_ThemVao_CongKich
		{
			get
			{
				return this._FLD_ThanNu_ThemVao_CongKich;
			}
			set
			{
				this._FLD_ThanNu_ThemVao_CongKich = value;
			}
		}

		// Token: 0x1700033C RID: 828
		// (get) Token: 0x06000E03 RID: 3587 RVA: 0x0016E078 File Offset: 0x0016C278
		// (set) Token: 0x06000E04 RID: 3588 RVA: 0x00005667 File Offset: 0x00003867
		public int FLD_NhanVat_ThemVao_PhongNgu
		{
			get
			{
				return this.int_79;
			}
			set
			{
				this.int_79 = value;
			}
		}

		// Token: 0x1700033D RID: 829
		// (get) Token: 0x06000E05 RID: 3589 RVA: 0x0016E090 File Offset: 0x0016C290
		// (set) Token: 0x06000E06 RID: 3590 RVA: 0x00005671 File Offset: 0x00003871
		public int FLD_ThanNu_ThemVao_PhongNgu
		{
			get
			{
				return this._FLD_ThanNu_ThemVao_PhongNgu;
			}
			set
			{
				this._FLD_ThanNu_ThemVao_PhongNgu = value;
			}
		}

		// Token: 0x1700033E RID: 830
		// (get) Token: 0x06000E07 RID: 3591 RVA: 0x0016E0A8 File Offset: 0x0016C2A8
		// (set) Token: 0x06000E08 RID: 3592 RVA: 0x0000567B File Offset: 0x0000387B
		public int FLD_NhanVat_ThemVao_TrungDich
		{
			get
			{
				return this.int_80;
			}
			set
			{
				this.int_80 = value;
			}
		}

		// Token: 0x1700033F RID: 831
		// (get) Token: 0x06000E09 RID: 3593 RVA: 0x0016E0C0 File Offset: 0x0016C2C0
		// (set) Token: 0x06000E0A RID: 3594 RVA: 0x00005685 File Offset: 0x00003885
		public int FLD_NhanVat_ThemVao_NeTranh
		{
			get
			{
				return this.int_81;
			}
			set
			{
				this.int_81 = value;
			}
		}

		// Token: 0x17000340 RID: 832
		// (get) Token: 0x06000E0B RID: 3595 RVA: 0x0016E0D8 File Offset: 0x0016C2D8
		// (set) Token: 0x06000E0C RID: 3596 RVA: 0x0000568F File Offset: 0x0000388F
		public int FLD_NhanVat_ThemVao_KhiCong
		{
			get
			{
				return this.int_82;
			}
			set
			{
				this.int_82 = value;
			}
		}

		// Token: 0x17000341 RID: 833
		// (get) Token: 0x06000E0D RID: 3597 RVA: 0x0016E0F0 File Offset: 0x0016C2F0
		// (set) Token: 0x06000E0E RID: 3598 RVA: 0x00005699 File Offset: 0x00003899
		public double FLD_NhanVat_ThemVao_PhanTramKinhNghiem
		{
			get
			{
				return this.double_185;
			}
			set
			{
				this.double_185 = value;
			}
		}

		// Token: 0x17000342 RID: 834
		// (get) Token: 0x06000E0F RID: 3599 RVA: 0x0016E108 File Offset: 0x0016C308
		// (set) Token: 0x06000E10 RID: 3600 RVA: 0x000056A3 File Offset: 0x000038A3
		public double FLD_Pet_ThemVao_PhanTramKinhNghiem
		{
			get
			{
				return this.double_186;
			}
			set
			{
				this.double_186 = value;
			}
		}

		// Token: 0x17000343 RID: 835
		// (get) Token: 0x06000E11 RID: 3601 RVA: 0x0016E120 File Offset: 0x0016C320
		// (set) Token: 0x06000E12 RID: 3602 RVA: 0x000056AD File Offset: 0x000038AD
		public double FLD_ThanThu_ThemVao_PhanTramKinhNghiem
		{
			get
			{
				return this._FLD_ThanThu_ThemVao_PhanTramKinhNghiem;
			}
			set
			{
				this._FLD_ThanThu_ThemVao_PhanTramKinhNghiem = value;
			}
		}

		// Token: 0x17000344 RID: 836
		// (get) Token: 0x06000E13 RID: 3603 RVA: 0x0016E138 File Offset: 0x0016C338
		// (set) Token: 0x06000E14 RID: 3604 RVA: 0x000056B7 File Offset: 0x000038B7
		public double FLD_ThanThu_ThemVao_PhanTramTraiNghiem
		{
			get
			{
				return this._FLD_ThanThu_ThemVao_PhanTramTraiNghiem;
			}
			set
			{
				this._FLD_ThanThu_ThemVao_PhanTramTraiNghiem = value;
			}
		}

		// Token: 0x17000345 RID: 837
		// (get) Token: 0x06000E15 RID: 3605 RVA: 0x0016E150 File Offset: 0x0016C350
		// (set) Token: 0x06000E16 RID: 3606 RVA: 0x000056C1 File Offset: 0x000038C1
		public double FLD_NhanVat_ThemVao_PhanTramTraiNghiem
		{
			get
			{
				return this.double_187;
			}
			set
			{
				this.double_187 = value;
			}
		}

		// Token: 0x17000346 RID: 838
		// (get) Token: 0x06000E17 RID: 3607 RVA: 0x0016E168 File Offset: 0x0016C368
		// (set) Token: 0x06000E18 RID: 3608 RVA: 0x000056CB File Offset: 0x000038CB
		public double FLD_NhanVat_ThemVao_HopThanh_XacXuatThanhCong_TiLePhanTram
		{
			get
			{
				return this.double_188;
			}
			set
			{
				this.double_188 = value;
			}
		}

		// Token: 0x17000347 RID: 839
		// (get) Token: 0x06000E19 RID: 3609 RVA: 0x0016E180 File Offset: 0x0016C380
		// (set) Token: 0x06000E1A RID: 3610 RVA: 0x000056D5 File Offset: 0x000038D5
		public int FLD_PhuThe_HoTro_ThemVao_DoPhongNguThuocTinh
		{
			get
			{
				return this.int_83;
			}
			set
			{
				this.int_83 = value;
			}
		}

		// Token: 0x17000348 RID: 840
		// (get) Token: 0x06000E1B RID: 3611 RVA: 0x0016E198 File Offset: 0x0016C398
		// (set) Token: 0x06000E1C RID: 3612 RVA: 0x000056DF File Offset: 0x000038DF
		public int FLD_PhuThe_HoTro_ThemVao_VuKhiThuocTinh
		{
			get
			{
				return this.int_84;
			}
			set
			{
				this.int_84 = value;
			}
		}

		// Token: 0x17000349 RID: 841
		// (get) Token: 0x06000E1D RID: 3613 RVA: 0x0016E1B0 File Offset: 0x0016C3B0
		// (set) Token: 0x06000E1E RID: 3614 RVA: 0x000056E9 File Offset: 0x000038E9
		public int FLD_KetHonLeVat_ThemVaoThuocTinhThach
		{
			get
			{
				return this.int_85;
			}
			set
			{
				this.int_85 = value;
			}
		}

		// Token: 0x1700034A RID: 842
		// (get) Token: 0x06000E1F RID: 3615 RVA: 0x0016E1C8 File Offset: 0x0016C3C8
		// (set) Token: 0x06000E20 RID: 3616 RVA: 0x000056F3 File Offset: 0x000038F3
		public int FLD_Pet_ThemVao_LonNhatHP
		{
			get
			{
				return this.int_86;
			}
			set
			{
				this.int_86 = value;
			}
		}

		// Token: 0x1700034B RID: 843
		// (get) Token: 0x06000E21 RID: 3617 RVA: 0x0016E1E0 File Offset: 0x0016C3E0
		// (set) Token: 0x06000E22 RID: 3618 RVA: 0x000056FD File Offset: 0x000038FD
		public int FLD_Pet_ThemVao_CongKich
		{
			get
			{
				return this.int_87;
			}
			set
			{
				this.int_87 = value;
			}
		}

		// Token: 0x1700034C RID: 844
		// (get) Token: 0x06000E23 RID: 3619 RVA: 0x0016E1F8 File Offset: 0x0016C3F8
		// (set) Token: 0x06000E24 RID: 3620 RVA: 0x00005707 File Offset: 0x00003907
		public int FLD_Pet_ThemVao_PhongNgu
		{
			get
			{
				return this.int_88;
			}
			set
			{
				this.int_88 = value;
			}
		}

		// Token: 0x1700034D RID: 845
		// (get) Token: 0x06000E25 RID: 3621 RVA: 0x0016E210 File Offset: 0x0016C410
		// (set) Token: 0x06000E26 RID: 3622 RVA: 0x00005711 File Offset: 0x00003911
		public double FLD_NhanVat_ThemVao_GiaBanTiLePhanTram
		{
			get
			{
				return this.double_189;
			}
			set
			{
				this.double_189 = value;
			}
		}

		// Token: 0x1700034E RID: 846
		// (get) Token: 0x06000E27 RID: 3623 RVA: 0x0016E228 File Offset: 0x0016C428
		// (set) Token: 0x06000E28 RID: 3624 RVA: 0x0000571B File Offset: 0x0000391B
		public double FLD_NhanVat_ThemVao_VoHuanThuHoach_SoLuongTiLePhanTram
		{
			get
			{
				return this.double_190;
			}
			set
			{
				this.double_190 = value;
			}
		}

		// Token: 0x1700034F RID: 847
		// (get) Token: 0x06000E29 RID: 3625 RVA: 0x0016E240 File Offset: 0x0016C440
		// (set) Token: 0x06000E2A RID: 3626 RVA: 0x00005725 File Offset: 0x00003925
		public double FLD_NhanVat_ThemVao_HapHonTiLe_TiLePhanTram
		{
			get
			{
				return this.double_191;
			}
			set
			{
				this.double_191 = value;
			}
		}

		// Token: 0x17000350 RID: 848
		// (get) Token: 0x06000E2B RID: 3627 RVA: 0x0016E258 File Offset: 0x0016C458
		// (set) Token: 0x06000E2C RID: 3628 RVA: 0x0000572F File Offset: 0x0000392F
		public double FLD_NhanVat_ThemVao_ThuHoachDuocTienTrongGame_TiLePhanTram
		{
			get
			{
				return this.double_192;
			}
			set
			{
				this.double_192 = value;
			}
		}

		// Token: 0x17000351 RID: 849
		// (get) Token: 0x06000E2D RID: 3629 RVA: 0x0016E270 File Offset: 0x0016C470
		// (set) Token: 0x06000E2E RID: 3630 RVA: 0x00005739 File Offset: 0x00003939
		public double FLD_NhanVat_ThemVao_XacXuatRotVatPham_TiLePhanTram
		{
			get
			{
				return this.double_193;
			}
			set
			{
				this.double_193 = value;
			}
		}

		// Token: 0x17000352 RID: 850
		// (get) Token: 0x06000E2F RID: 3631 RVA: 0x0016E288 File Offset: 0x0016C488
		// (set) Token: 0x06000E30 RID: 3632 RVA: 0x00005743 File Offset: 0x00003943
		public double FLD_TrangBi_ThemVao_HopThanh_XacXuatThanhCong_TiLePhanTram
		{
			get
			{
				return this.double_194;
			}
			set
			{
				this.double_194 = value;
			}
		}

		// Token: 0x17000353 RID: 851
		// (get) Token: 0x06000E31 RID: 3633 RVA: 0x0016E2A0 File Offset: 0x0016C4A0
		// (set) Token: 0x06000E32 RID: 3634 RVA: 0x0000574D File Offset: 0x0000394D
		public double FLD_TrangBi_ThemVao_ThuHoachDuocTienTrongGame_TiLePhanTram
		{
			get
			{
				return this.double_195;
			}
			set
			{
				this.double_195 = value;
			}
		}

		// Token: 0x17000354 RID: 852
		// (get) Token: 0x06000E33 RID: 3635 RVA: 0x0016E2B8 File Offset: 0x0016C4B8
		// (set) Token: 0x06000E34 RID: 3636 RVA: 0x00005757 File Offset: 0x00003957
		public double FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram
		{
			get
			{
				return this.double_196;
			}
			set
			{
				this.double_196 = value;
			}
		}

		// Token: 0x17000355 RID: 853
		// (get) Token: 0x06000E35 RID: 3637 RVA: 0x0016E2D0 File Offset: 0x0016C4D0
		// (set) Token: 0x06000E36 RID: 3638 RVA: 0x00005761 File Offset: 0x00003961
		public double FLD_TrangBi_CongKich_TyLePhanTram
		{
			get
			{
				return this._FLD_TrangBi_CongKich_TyLePhanTram;
			}
			set
			{
				this._FLD_TrangBi_CongKich_TyLePhanTram = value;
			}
		}

		// Token: 0x17000356 RID: 854
		// (get) Token: 0x06000E37 RID: 3639 RVA: 0x0016E2E8 File Offset: 0x0016C4E8
		// (set) Token: 0x06000E38 RID: 3640 RVA: 0x0000576B File Offset: 0x0000396B
		public double FLD_TrangBi_PhongNgu_TyLePhanTram
		{
			get
			{
				return this._FLD_TrangBi_PhongNgu_TyLePhanTram;
			}
			set
			{
				this._FLD_TrangBi_PhongNgu_TyLePhanTram = value;
			}
		}

		// Token: 0x17000357 RID: 855
		// (get) Token: 0x06000E39 RID: 3641 RVA: 0x0016E300 File Offset: 0x0016C500
		// (set) Token: 0x06000E3A RID: 3642 RVA: 0x00005775 File Offset: 0x00003975
		public int FLD_TrangBi_ThemVao_VoCongTrungDich
		{
			get
			{
				return this._FLD_TrangBi_ThemVao_VoCongTrungDich;
			}
			set
			{
				this._FLD_TrangBi_ThemVao_VoCongTrungDich = value;
			}
		}

		// Token: 0x17000358 RID: 856
		// (get) Token: 0x06000E3B RID: 3643 RVA: 0x0016E318 File Offset: 0x0016C518
		// (set) Token: 0x06000E3C RID: 3644 RVA: 0x0000577F File Offset: 0x0000397F
		public int FLD_TrangBi_ThemVao_VoCongNeTranh
		{
			get
			{
				return this._FLD_TrangBi_ThemVao_VoCongNeTranh;
			}
			set
			{
				this._FLD_TrangBi_ThemVao_VoCongNeTranh = value;
			}
		}

		// Token: 0x17000359 RID: 857
		// (get) Token: 0x06000E3D RID: 3645 RVA: 0x0016E330 File Offset: 0x0016C530
		// (set) Token: 0x06000E3E RID: 3646 RVA: 0x00005789 File Offset: 0x00003989
		public int GiamSatThuong_DoiPhuong
		{
			get
			{
				return this._GiamMienDoiPhuongTonThuong;
			}
			set
			{
				this._GiamMienDoiPhuongTonThuong = value;
			}
		}

		// Token: 0x1700035A RID: 858
		// (get) Token: 0x06000E3F RID: 3647 RVA: 0x0016E348 File Offset: 0x0016C548
		// (set) Token: 0x06000E40 RID: 3648 RVA: 0x00005793 File Offset: 0x00003993
		public int FLD_TrangBi_GiaTang_DiThuongTrangThai
		{
			get
			{
				return this._FLD_TrangBi_GiaTang_DiThuongTrangThai;
			}
			set
			{
				this._FLD_TrangBi_GiaTang_DiThuongTrangThai = value;
			}
		}

		// Token: 0x1700035B RID: 859
		// (get) Token: 0x06000E41 RID: 3649 RVA: 0x0016E360 File Offset: 0x0016C560
		// (set) Token: 0x06000E42 RID: 3650 RVA: 0x0000579D File Offset: 0x0000399D
		public int FLD_TrangBi_GiaTangDoiPhuong_DiThuong
		{
			get
			{
				return this._FLD_TrangBi_GiaTangDoiPhuong_DiThuong;
			}
			set
			{
				this._FLD_TrangBi_GiaTangDoiPhuong_DiThuong = value;
			}
		}

		// Token: 0x1700035C RID: 860
		// (get) Token: 0x06000E43 RID: 3651 RVA: 0x0016E378 File Offset: 0x0016C578
		// (set) Token: 0x06000E44 RID: 3652 RVA: 0x000057A7 File Offset: 0x000039A7
		public double FLD_TrangBi_LucPhongNguVoCong
		{
			get
			{
				return this.double_197;
			}
			set
			{
				this.double_197 = value;
			}
		}

		// Token: 0x1700035D RID: 861
		// (get) Token: 0x06000E45 RID: 3653 RVA: 0x0016E390 File Offset: 0x0016C590
		// (set) Token: 0x06000E46 RID: 3654 RVA: 0x000057B1 File Offset: 0x000039B1
		public double FLD_TrangBi_VoCong_LucPhongNgu_GiaTangTiLePhanTram
		{
			get
			{
				return this.double_198;
			}
			set
			{
				this.double_198 = value;
			}
		}

		// Token: 0x1700035E RID: 862
		// (get) Token: 0x06000E47 RID: 3655 RVA: 0x0016E3A8 File Offset: 0x0016C5A8
		// (set) Token: 0x06000E48 RID: 3656 RVA: 0x000057BB File Offset: 0x000039BB
		public int FLD_TrangBi_ThemVao_CongKich
		{
			get
			{
				return this.int_89;
			}
			set
			{
				this.int_89 = value;
			}
		}

		// Token: 0x1700035F RID: 863
		// (get) Token: 0x06000E49 RID: 3657 RVA: 0x0016E3C0 File Offset: 0x0016C5C0
		// (set) Token: 0x06000E4A RID: 3658 RVA: 0x000057C5 File Offset: 0x000039C5
		public double FLD_ItemOptions_ThemVao_PercentATK
		{
			get
			{
				return this._FLD_ItemOptions_ThemVao_PercentATK;
			}
			set
			{
				this._FLD_ItemOptions_ThemVao_PercentATK = value;
			}
		}

		// Token: 0x17000360 RID: 864
		// (get) Token: 0x06000E4B RID: 3659 RVA: 0x0016E3D8 File Offset: 0x0016C5D8
		// (set) Token: 0x06000E4C RID: 3660 RVA: 0x000057CF File Offset: 0x000039CF
		public int FLD_TrangBi_ThemVao_PhongNgu
		{
			get
			{
				return this.int_90;
			}
			set
			{
				this.int_90 = value;
			}
		}

		// Token: 0x17000361 RID: 865
		// (get) Token: 0x06000E4D RID: 3661 RVA: 0x0016E3F0 File Offset: 0x0016C5F0
		// (set) Token: 0x06000E4E RID: 3662 RVA: 0x000057D9 File Offset: 0x000039D9
		public double FLD_ItemOptions_ThemVao_PercentDF
		{
			get
			{
				return this._FLD_ItemOptions_ThemVao_PercentDF;
			}
			set
			{
				this._FLD_ItemOptions_ThemVao_PercentDF = value;
			}
		}

		// Token: 0x17000362 RID: 866
		// (get) Token: 0x06000E4F RID: 3663 RVA: 0x0016E408 File Offset: 0x0016C608
		// (set) Token: 0x06000E50 RID: 3664 RVA: 0x000057E3 File Offset: 0x000039E3
		public int FLD_TrangBi_ThemVao_PhongNguNew
		{
			get
			{
				return this.int_91;
			}
			set
			{
				this.int_91 = value;
			}
		}

		// Token: 0x17000363 RID: 867
		// (get) Token: 0x06000E51 RID: 3665 RVA: 0x0016E420 File Offset: 0x0016C620
		// (set) Token: 0x06000E52 RID: 3666 RVA: 0x000057ED File Offset: 0x000039ED
		public int FLD_TrangBi_ThemVao_VuKhi_CuongHoa
		{
			get
			{
				return this.int_92;
			}
			set
			{
				this.int_92 = value;
			}
		}

		// Token: 0x17000364 RID: 868
		// (get) Token: 0x06000E53 RID: 3667 RVA: 0x0016E438 File Offset: 0x0016C638
		// (set) Token: 0x06000E54 RID: 3668 RVA: 0x000057F7 File Offset: 0x000039F7
		public int FLD_TrangBi_ThemVao_DoPhongNgu_CuongHoa
		{
			get
			{
				return this.int_93;
			}
			set
			{
				this.int_93 = value;
			}
		}

		// Token: 0x17000365 RID: 869
		// (get) Token: 0x06000E55 RID: 3669 RVA: 0x0016E450 File Offset: 0x0016C650
		// (set) Token: 0x06000E56 RID: 3670 RVA: 0x00005801 File Offset: 0x00003A01
		public int FLD_TrangBi_ThemVao_TrungDich
		{
			get
			{
				return this.int_94;
			}
			set
			{
				this.int_94 = value;
			}
		}

		// Token: 0x17000366 RID: 870
		// (get) Token: 0x06000E57 RID: 3671 RVA: 0x0016E468 File Offset: 0x0016C668
		// (set) Token: 0x06000E58 RID: 3672 RVA: 0x0000580B File Offset: 0x00003A0B
		public double FLD_TrangBi_ThemVao_GiamXuongTiLePhanTramCongKich
		{
			get
			{
				return this.double_199;
			}
			set
			{
				this.double_199 = value;
			}
		}

		// Token: 0x17000367 RID: 871
		// (get) Token: 0x06000E59 RID: 3673 RVA: 0x0016E480 File Offset: 0x0016C680
		// (set) Token: 0x06000E5A RID: 3674 RVA: 0x00005815 File Offset: 0x00003A15
		public double FLD_TrangBi_ThemVao_GiamXuongTiLePhanTramPhongNgu
		{
			get
			{
				return this.double_200;
			}
			set
			{
				this.double_200 = value;
			}
		}

		// Token: 0x17000368 RID: 872
		// (get) Token: 0x06000E5B RID: 3675 RVA: 0x0016E498 File Offset: 0x0016C698
		// (set) Token: 0x06000E5C RID: 3676 RVA: 0x0000581F File Offset: 0x00003A1F
		public double FLD_TrangBi_ThemVao_TrungDichTiLePhanTram
		{
			get
			{
				return this.double_201;
			}
			set
			{
				this.double_201 = value;
			}
		}

		// Token: 0x17000369 RID: 873
		// (get) Token: 0x06000E5D RID: 3677 RVA: 0x0016E4B0 File Offset: 0x0016C6B0
		// (set) Token: 0x06000E5E RID: 3678 RVA: 0x00005829 File Offset: 0x00003A29
		public int FLD_TrangBi_ThemVao_Phan_NoKhi
		{
			get
			{
				return this.int_95;
			}
			set
			{
				this.int_95 = value;
			}
		}

		// Token: 0x1700036A RID: 874
		// (get) Token: 0x06000E5F RID: 3679 RVA: 0x0016E4C8 File Offset: 0x0016C6C8
		// (set) Token: 0x06000E60 RID: 3680 RVA: 0x00005833 File Offset: 0x00003A33
		public double FLD_TrangBi_ThemVao_NeTranhTiLePhanTram
		{
			get
			{
				return this.double_202;
			}
			set
			{
				this.double_202 = value;
			}
		}

		// Token: 0x1700036B RID: 875
		// (get) Token: 0x06000E61 RID: 3681 RVA: 0x0016E4E0 File Offset: 0x0016C6E0
		// (set) Token: 0x06000E62 RID: 3682 RVA: 0x0000583D File Offset: 0x00003A3D
		public double FLD_TrangBi_GiamXuong_MucThuongTon
		{
			get
			{
				return this.double_203;
			}
			set
			{
				this.double_203 = value;
			}
		}

		// Token: 0x1700036C RID: 876
		// (get) Token: 0x06000E63 RID: 3683 RVA: 0x0016E4F8 File Offset: 0x0016C6F8
		// (set) Token: 0x06000E64 RID: 3684 RVA: 0x00005847 File Offset: 0x00003A47
		public int FLD_TrangBi_ThemVao_MucThuongTon
		{
			get
			{
				return this.int_96;
			}
			set
			{
				this.int_96 = value;
			}
		}

		// Token: 0x1700036D RID: 877
		// (get) Token: 0x06000E65 RID: 3685 RVA: 0x0016E510 File Offset: 0x0016C710
		// (set) Token: 0x06000E66 RID: 3686 RVA: 0x00005851 File Offset: 0x00003A51
		public double FLD_TrangBi_ThemVao_KhoiTao_XacSuat_PhanNo_BanDauTiLePhanTram
		{
			get
			{
				return this.double_204;
			}
			set
			{
				this.double_204 = value;
			}
		}

		// Token: 0x1700036E RID: 878
		// (get) Token: 0x06000E67 RID: 3687 RVA: 0x0016E528 File Offset: 0x0016C728
		// (set) Token: 0x06000E68 RID: 3688 RVA: 0x0000585B File Offset: 0x00003A5B
		public double FLD_TrangBi_ThemVao_TrungDocXacSuatTiLePhanTram
		{
			get
			{
				return this.double_205;
			}
			set
			{
				this.double_205 = value;
			}
		}

		// Token: 0x1700036F RID: 879
		// (get) Token: 0x06000E69 RID: 3689 RVA: 0x0016E540 File Offset: 0x0016C740
		// (set) Token: 0x06000E6A RID: 3690 RVA: 0x00005865 File Offset: 0x00003A65
		public int FLD_TrangBi_ThemVao_NeTranh
		{
			get
			{
				return this.int_97;
			}
			set
			{
				this.int_97 = value;
			}
		}

		// Token: 0x17000370 RID: 880
		// (get) Token: 0x06000E6B RID: 3691 RVA: 0x0016E558 File Offset: 0x0016C758
		// (set) Token: 0x06000E6C RID: 3692 RVA: 0x0000586F File Offset: 0x00003A6F
		public int FLD_TrangBi_ThemVao_KhiCong
		{
			get
			{
				return this.int_98;
			}
			set
			{
				this.int_98 = value;
			}
		}

		// Token: 0x17000371 RID: 881
		// (get) Token: 0x06000E6D RID: 3693 RVA: 0x0016E570 File Offset: 0x0016C770
		// (set) Token: 0x06000E6E RID: 3694 RVA: 0x00005879 File Offset: 0x00003A79
		public double FLD_TrangBi_ThemVao_PhanTramKinhNghiem
		{
			get
			{
				return this.double_206;
			}
			set
			{
				this.double_206 = value;
			}
		}

		// Token: 0x17000372 RID: 882
		// (get) Token: 0x06000E6F RID: 3695 RVA: 0x0016E588 File Offset: 0x0016C788
		// (set) Token: 0x06000E70 RID: 3696 RVA: 0x00005883 File Offset: 0x00003A83
		public double FLD_TrangBi_ThemVao_TuVong_TonThat_KinhNghiem_GiamBot
		{
			get
			{
				return this.double_207;
			}
			set
			{
				this.double_207 = value;
			}
		}

		// Token: 0x17000373 RID: 883
		// (get) Token: 0x06000E71 RID: 3697 RVA: 0x0016E5A0 File Offset: 0x0016C7A0
		// (set) Token: 0x06000E72 RID: 3698 RVA: 0x0000588D File Offset: 0x00003A8D
		public double FLD_TrangBi_ThemVao_KhiCong_0
		{
			get
			{
				return this.double_208;
			}
			set
			{
				this.double_208 = value;
			}
		}

		// Token: 0x17000374 RID: 884
		// (get) Token: 0x06000E73 RID: 3699 RVA: 0x0016E5B8 File Offset: 0x0016C7B8
		// (set) Token: 0x06000E74 RID: 3700 RVA: 0x00005897 File Offset: 0x00003A97
		public double FLD_TrangBi_ThemVao_KhiCong_1
		{
			get
			{
				return this.double_209;
			}
			set
			{
				this.double_209 = value;
			}
		}

		// Token: 0x17000375 RID: 885
		// (get) Token: 0x06000E75 RID: 3701 RVA: 0x0016E5D0 File Offset: 0x0016C7D0
		// (set) Token: 0x06000E76 RID: 3702 RVA: 0x000058A1 File Offset: 0x00003AA1
		public double FLD_TrangBi_ThemVao_KhiCong_2
		{
			get
			{
				return this.double_210;
			}
			set
			{
				this.double_210 = value;
			}
		}

		// Token: 0x17000376 RID: 886
		// (get) Token: 0x06000E77 RID: 3703 RVA: 0x0016E5E8 File Offset: 0x0016C7E8
		// (set) Token: 0x06000E78 RID: 3704 RVA: 0x000058AB File Offset: 0x00003AAB
		public double FLD_TrangBi_ThemVao_KhiCong_3
		{
			get
			{
				return this.double_211;
			}
			set
			{
				this.double_211 = value;
			}
		}

		// Token: 0x17000377 RID: 887
		// (get) Token: 0x06000E79 RID: 3705 RVA: 0x0016E600 File Offset: 0x0016C800
		// (set) Token: 0x06000E7A RID: 3706 RVA: 0x000058B5 File Offset: 0x00003AB5
		public double FLD_TrangBi_ThemVao_KhiCong_4
		{
			get
			{
				return this.double_212;
			}
			set
			{
				this.double_212 = value;
			}
		}

		// Token: 0x17000378 RID: 888
		// (get) Token: 0x06000E7B RID: 3707 RVA: 0x0016E618 File Offset: 0x0016C818
		// (set) Token: 0x06000E7C RID: 3708 RVA: 0x000058BF File Offset: 0x00003ABF
		public double FLD_TrangBi_ThemVao_KhiCong_5
		{
			get
			{
				return this.double_213;
			}
			set
			{
				this.double_213 = value;
			}
		}

		// Token: 0x17000379 RID: 889
		// (get) Token: 0x06000E7D RID: 3709 RVA: 0x0016E630 File Offset: 0x0016C830
		// (set) Token: 0x06000E7E RID: 3710 RVA: 0x000058C9 File Offset: 0x00003AC9
		public double FLD_TrangBi_ThemVao_KhiCong_6
		{
			get
			{
				return this.double_214;
			}
			set
			{
				this.double_214 = value;
			}
		}

		// Token: 0x1700037A RID: 890
		// (get) Token: 0x06000E7F RID: 3711 RVA: 0x0016E648 File Offset: 0x0016C848
		// (set) Token: 0x06000E80 RID: 3712 RVA: 0x000058D3 File Offset: 0x00003AD3
		public double FLD_TrangBi_ThemVao_KhiCong_7
		{
			get
			{
				return this.double_215;
			}
			set
			{
				this.double_215 = value;
			}
		}

		// Token: 0x1700037B RID: 891
		// (get) Token: 0x06000E81 RID: 3713 RVA: 0x0016E660 File Offset: 0x0016C860
		// (set) Token: 0x06000E82 RID: 3714 RVA: 0x000058DD File Offset: 0x00003ADD
		public double FLD_TrangBi_ThemVao_KhiCong_8
		{
			get
			{
				return this.double_216;
			}
			set
			{
				this.double_216 = value;
			}
		}

		// Token: 0x1700037C RID: 892
		// (get) Token: 0x06000E83 RID: 3715 RVA: 0x0016E678 File Offset: 0x0016C878
		// (set) Token: 0x06000E84 RID: 3716 RVA: 0x000058E7 File Offset: 0x00003AE7
		public double FLD_TrangBi_ThemVao_KhiCong_9
		{
			get
			{
				return this.double_217;
			}
			set
			{
				this.double_217 = value;
			}
		}

		// Token: 0x1700037D RID: 893
		// (get) Token: 0x06000E85 RID: 3717 RVA: 0x0016E690 File Offset: 0x0016C890
		// (set) Token: 0x06000E86 RID: 3718 RVA: 0x000058F1 File Offset: 0x00003AF1
		public double FLD_TrangBi_ThemVao_KhiCong_11
		{
			get
			{
				return this.double_219;
			}
			set
			{
				this.double_219 = value;
			}
		}

		// Token: 0x1700037E RID: 894
		// (get) Token: 0x06000E87 RID: 3719 RVA: 0x0016E6A8 File Offset: 0x0016C8A8
		// (set) Token: 0x06000E88 RID: 3720 RVA: 0x000058FB File Offset: 0x00003AFB
		public double FLD_TrangBi_ThemVao_KhiCong_10
		{
			get
			{
				return this.double_218;
			}
			set
			{
				this.double_218 = value;
			}
		}

		// Token: 0x1700037F RID: 895
		// (get) Token: 0x06000E89 RID: 3721 RVA: 0x0016E6C0 File Offset: 0x0016C8C0
		// (set) Token: 0x06000E8A RID: 3722 RVA: 0x00005905 File Offset: 0x00003B05
		public int FLD_TrangBi_ThemVao_HP
		{
			get
			{
				return this.int_99;
			}
			set
			{
				this.int_99 = value;
			}
		}

		// Token: 0x17000380 RID: 896
		// (get) Token: 0x06000E8B RID: 3723 RVA: 0x0016E6D8 File Offset: 0x0016C8D8
		// (set) Token: 0x06000E8C RID: 3724 RVA: 0x0000590F File Offset: 0x00003B0F
		public double FLD_ItemOptions_ThemVao_PercentHP
		{
			get
			{
				return this._FLD_ItemOptions_ThemVao_PercentHP;
			}
			set
			{
				this._FLD_ItemOptions_ThemVao_PercentHP = value;
			}
		}

		// Token: 0x17000381 RID: 897
		// (get) Token: 0x06000E8D RID: 3725 RVA: 0x0016E6F0 File Offset: 0x0016C8F0
		// (set) Token: 0x06000E8E RID: 3726 RVA: 0x00005919 File Offset: 0x00003B19
		public int FLD_TrangBi_ThemVao_RecoveryMoney
		{
			get
			{
				return this.int_100;
			}
			set
			{
				this.int_100 = value;
			}
		}

		// Token: 0x17000382 RID: 898
		// (get) Token: 0x06000E8F RID: 3727 RVA: 0x0016E708 File Offset: 0x0016C908
		// (set) Token: 0x06000E90 RID: 3728 RVA: 0x00005923 File Offset: 0x00003B23
		public int FLD_TrangBi_ThemVao_MP
		{
			get
			{
				return this.int_101;
			}
			set
			{
				this.int_101 = value;
			}
		}

		// Token: 0x17000383 RID: 899
		// (get) Token: 0x06000E91 RID: 3729 RVA: 0x0016E720 File Offset: 0x0016C920
		// (set) Token: 0x06000E92 RID: 3730 RVA: 0x0000592D File Offset: 0x00003B2D
		public double FLD_ItemOptions_ThemVao_PercentMP
		{
			get
			{
				return this._FLD_ItemOptions_ThemVao_PercentMP;
			}
			set
			{
				this._FLD_ItemOptions_ThemVao_PercentMP = value;
			}
		}

		// Token: 0x17000384 RID: 900
		// (get) Token: 0x06000E93 RID: 3731 RVA: 0x0016E738 File Offset: 0x0016C938
		// (set) Token: 0x06000E94 RID: 3732 RVA: 0x00005937 File Offset: 0x00003B37
		public int FLD_TrangBi_ThemVao_LaChan
		{
			get
			{
				return this.int_102;
			}
			set
			{
				this.int_102 = value;
			}
		}

		// Token: 0x17000385 RID: 901
		// (get) Token: 0x06000E95 RID: 3733 RVA: 0x0016E750 File Offset: 0x0016C950
		// (set) Token: 0x06000E96 RID: 3734 RVA: 0x00005941 File Offset: 0x00003B41
		public double FLD_TrangBi_ThemVao_ThangThien_1DonXuatNghichCanh
		{
			get
			{
				return this.double_220;
			}
			set
			{
				this.double_220 = value;
			}
		}

		// Token: 0x17000386 RID: 902
		// (get) Token: 0x06000E97 RID: 3735 RVA: 0x0016E768 File Offset: 0x0016C968
		// (set) Token: 0x06000E98 RID: 3736 RVA: 0x0000594B File Offset: 0x00003B4B
		public double FLD_TrangBi_ThemVao_ThangThien_1PhaGiapThuHon
		{
			get
			{
				return this.double_221;
			}
			set
			{
				this.double_221 = value;
			}
		}

		// Token: 0x17000387 RID: 903
		// (get) Token: 0x06000E99 RID: 3737 RVA: 0x0016E780 File Offset: 0x0016C980
		// (set) Token: 0x06000E9A RID: 3738 RVA: 0x00005955 File Offset: 0x00003B55
		public double FLD_TrangBi_ThemVao_ThangThien_1TuyetAnhXaHon
		{
			get
			{
				return this.double_222;
			}
			set
			{
				this.double_222 = value;
			}
		}

		// Token: 0x17000388 RID: 904
		// (get) Token: 0x06000E9B RID: 3739 RVA: 0x0016E798 File Offset: 0x0016C998
		// (set) Token: 0x06000E9C RID: 3740 RVA: 0x0000595F File Offset: 0x00003B5F
		public double FLD_TrangBi_ThemVao_ThangThien_3NoYChiHoa
		{
			get
			{
				return this.double_223;
			}
			set
			{
				this.double_223 = value;
			}
		}

		// Token: 0x17000389 RID: 905
		// (get) Token: 0x06000E9D RID: 3741 RVA: 0x0016E7B0 File Offset: 0x0016C9B0
		// (set) Token: 0x06000E9E RID: 3742 RVA: 0x00005969 File Offset: 0x00003B69
		public double FLD_TrangBi_ThemVao_ThangThien_1DaMaTrienThan
		{
			get
			{
				return this.double_224;
			}
			set
			{
				this.double_224 = value;
			}
		}

		// Token: 0x1700038A RID: 906
		// (get) Token: 0x06000E9F RID: 3743 RVA: 0x0016E7C8 File Offset: 0x0016C9C8
		// (set) Token: 0x06000EA0 RID: 3744 RVA: 0x00005973 File Offset: 0x00003B73
		public double FLD_TrangBi_ThemVao_ThangThien_1LucPhachHoaSon
		{
			get
			{
				return this.double_225;
			}
			set
			{
				this.double_225 = value;
			}
		}

		// Token: 0x1700038B RID: 907
		// (get) Token: 0x06000EA1 RID: 3745 RVA: 0x0016E7E0 File Offset: 0x0016C9E0
		// (set) Token: 0x06000EA2 RID: 3746 RVA: 0x0000597D File Offset: 0x00003B7D
		public double FLD_TrangBi_ThemVao_ThangThien_1TruongHong_QuanNhat
		{
			get
			{
				return this.double_226;
			}
			set
			{
				this.double_226 = value;
			}
		}

		// Token: 0x1700038C RID: 908
		// (get) Token: 0x06000EA3 RID: 3747 RVA: 0x0016E7F8 File Offset: 0x0016C9F8
		// (set) Token: 0x06000EA4 RID: 3748 RVA: 0x00005987 File Offset: 0x00003B87
		public double FLD_TrangBi_ThemVao_ThangThien_1KimChungCuongKhi
		{
			get
			{
				return this.double_227;
			}
			set
			{
				this.double_227 = value;
			}
		}

		// Token: 0x1700038D RID: 909
		// (get) Token: 0x06000EA5 RID: 3749 RVA: 0x0016E810 File Offset: 0x0016CA10
		// (set) Token: 0x06000EA6 RID: 3750 RVA: 0x00005991 File Offset: 0x00003B91
		public double FLD_TrangBi_ThemVao_ThangThien_1VanKhiHanhTam
		{
			get
			{
				return this.double_228;
			}
			set
			{
				this.double_228 = value;
			}
		}

		// Token: 0x1700038E RID: 910
		// (get) Token: 0x06000EA7 RID: 3751 RVA: 0x0016E828 File Offset: 0x0016CA28
		// (set) Token: 0x06000EA8 RID: 3752 RVA: 0x0000599B File Offset: 0x00003B9B
		public double FLD_TrangBi_ThemVao_ThangThien_1ChinhBanBoiNguyen
		{
			get
			{
				return this.double_229;
			}
			set
			{
				this.double_229 = value;
			}
		}

		// Token: 0x1700038F RID: 911
		// (get) Token: 0x06000EA9 RID: 3753 RVA: 0x0016E840 File Offset: 0x0016CA40
		// (set) Token: 0x06000EAA RID: 3754 RVA: 0x000059A5 File Offset: 0x00003BA5
		public double FLD_TrangBi_ThemVao_ThangThien_1VanKhi_LieuThuong
		{
			get
			{
				return this.double_230;
			}
			set
			{
				this.double_230 = value;
			}
		}

		// Token: 0x17000390 RID: 912
		// (get) Token: 0x06000EAB RID: 3755 RVA: 0x0016E858 File Offset: 0x0016CA58
		// (set) Token: 0x06000EAC RID: 3756 RVA: 0x000059AF File Offset: 0x00003BAF
		public double FLD_TrangBi_ThemVao_ThangThien_1BachBien_ThanHanh
		{
			get
			{
				return this.double_231;
			}
			set
			{
				this.double_231 = value;
			}
		}

		// Token: 0x17000391 RID: 913
		// (get) Token: 0x06000EAD RID: 3757 RVA: 0x0016E870 File Offset: 0x0016CA70
		// (set) Token: 0x06000EAE RID: 3758 RVA: 0x000059B9 File Offset: 0x00003BB9
		public double FLD_TrangBi_ThemVao_ThangThien_1CuongPhongThienY
		{
			get
			{
				return this.double_232;
			}
			set
			{
				this.double_232 = value;
			}
		}

		// Token: 0x17000392 RID: 914
		// (get) Token: 0x06000EAF RID: 3759 RVA: 0x0016E888 File Offset: 0x0016CA88
		// (set) Token: 0x06000EB0 RID: 3760 RVA: 0x000059C3 File Offset: 0x00003BC3
		public double FLD_TrangBi_ThemVao_ThangThien_1PhiHoaDiemThuy
		{
			get
			{
				return this.double_233;
			}
			set
			{
				this.double_233 = value;
			}
		}

		// Token: 0x17000393 RID: 915
		// (get) Token: 0x06000EB1 RID: 3761 RVA: 0x0016E8A0 File Offset: 0x0016CAA0
		// (set) Token: 0x06000EB2 RID: 3762 RVA: 0x000059CD File Offset: 0x00003BCD
		public double FLD_TrangBi_ThemVao_ThangThien_1HanhPhongLongVu
		{
			get
			{
				return this.double_234;
			}
			set
			{
				this.double_234 = value;
			}
		}

		// Token: 0x17000394 RID: 916
		// (get) Token: 0x06000EB3 RID: 3763 RVA: 0x0016E8B8 File Offset: 0x0016CAB8
		// (set) Token: 0x06000EB4 RID: 3764 RVA: 0x000059D7 File Offset: 0x00003BD7
		public double FLD_TrangBi_ThemVao_ThangThien_2CungDoMatLo
		{
			get
			{
				return this.double_235;
			}
			set
			{
				this.double_235 = value;
			}
		}

		// Token: 0x17000395 RID: 917
		// (get) Token: 0x06000EB5 RID: 3765 RVA: 0x0016E8D0 File Offset: 0x0016CAD0
		// (set) Token: 0x06000EB6 RID: 3766 RVA: 0x000059E1 File Offset: 0x00003BE1
		public double FLD_TrangBi_ThemVao_ThangThien_3HoaLong_ChiHoa
		{
			get
			{
				return this.double_236;
			}
			set
			{
				this.double_236 = value;
			}
		}

		// Token: 0x17000396 RID: 918
		// (get) Token: 0x06000EB7 RID: 3767 RVA: 0x0016E8E8 File Offset: 0x0016CAE8
		// (set) Token: 0x06000EB8 RID: 3768 RVA: 0x000059EB File Offset: 0x00003BEB
		public double FLD_TrangBi_ThemVao_ThangThien_2ThienDiaDongTho
		{
			get
			{
				return this.double_237;
			}
			set
			{
				this.double_237 = value;
			}
		}

		// Token: 0x17000397 RID: 919
		// (get) Token: 0x06000EB9 RID: 3769 RVA: 0x0016E900 File Offset: 0x0016CB00
		// (set) Token: 0x06000EBA RID: 3770 RVA: 0x000059F5 File Offset: 0x00003BF5
		public double FLD_TrangBi_ThemVao_ThangThien_1HoThan_CuongKhi
		{
			get
			{
				return this.double_238;
			}
			set
			{
				this.double_238 = value;
			}
		}

		// Token: 0x17000398 RID: 920
		// (get) Token: 0x06000EBB RID: 3771 RVA: 0x0016E918 File Offset: 0x0016CB18
		// (set) Token: 0x06000EBC RID: 3772 RVA: 0x000059FF File Offset: 0x00003BFF
		public double FLD_TrangBi_ThemVao_ThangThien_2DiThoiViTien
		{
			get
			{
				return this.double_239;
			}
			set
			{
				this.double_239 = value;
			}
		}

		// Token: 0x17000399 RID: 921
		// (get) Token: 0x06000EBD RID: 3773 RVA: 0x0016E930 File Offset: 0x0016CB30
		// (set) Token: 0x06000EBE RID: 3774 RVA: 0x00005A09 File Offset: 0x00003C09
		public double FLD_TrangBi_ThemVao_ThangThien_2ThienQuanApDa
		{
			get
			{
				return this.double_240;
			}
			set
			{
				this.double_240 = value;
			}
		}

		// Token: 0x1700039A RID: 922
		// (get) Token: 0x06000EBF RID: 3775 RVA: 0x0016E948 File Offset: 0x0016CB48
		// (set) Token: 0x06000EC0 RID: 3776 RVA: 0x00005A13 File Offset: 0x00003C13
		public double FLD_TrangBi_ThemVao_ThangThien_2ThuanThuyThoiChu
		{
			get
			{
				return this.double_241;
			}
			set
			{
				this.double_241 = value;
			}
		}

		// Token: 0x1700039B RID: 923
		// (get) Token: 0x06000EC1 RID: 3777 RVA: 0x0016E960 File Offset: 0x0016CB60
		// (set) Token: 0x06000EC2 RID: 3778 RVA: 0x00005A1D File Offset: 0x00003C1D
		public double FLD_TrangBi_ThemVao_ThangThien_2TamDamAnhNguyet
		{
			get
			{
				return this.double_242;
			}
			set
			{
				this.double_242 = value;
			}
		}

		// Token: 0x1700039C RID: 924
		// (get) Token: 0x06000EC3 RID: 3779 RVA: 0x0016E978 File Offset: 0x0016CB78
		// (set) Token: 0x06000EC4 RID: 3780 RVA: 0x00005A27 File Offset: 0x00003C27
		public double FLD_TrangBi_ThemVao_ThangThien_2ThienMaHoThe
		{
			get
			{
				return this.double_243;
			}
			set
			{
				this.double_243 = value;
			}
		}

		// Token: 0x1700039D RID: 925
		// (get) Token: 0x06000EC5 RID: 3781 RVA: 0x0016E990 File Offset: 0x0016CB90
		// (set) Token: 0x06000EC6 RID: 3782 RVA: 0x00005A31 File Offset: 0x00003C31
		public double FLD_TrangBi_ThemVao_ThangThien_2VanVatHoiXuan
		{
			get
			{
				return this.double_244;
			}
			set
			{
				this.double_244 = value;
			}
		}

		// Token: 0x1700039E RID: 926
		// (get) Token: 0x06000EC7 RID: 3783 RVA: 0x0016E9A8 File Offset: 0x0016CBA8
		// (set) Token: 0x06000EC8 RID: 3784 RVA: 0x00005A3B File Offset: 0x00003C3B
		public double FLD_TrangBi_ThemVao_ThangThien_1HoThanKhiGiap
		{
			get
			{
				return this.double_245;
			}
			set
			{
				this.double_245 = value;
			}
		}

		// Token: 0x1700039F RID: 927
		// (get) Token: 0x06000EC9 RID: 3785 RVA: 0x0016E9C0 File Offset: 0x0016CBC0
		// (set) Token: 0x06000ECA RID: 3786 RVA: 0x00005A45 File Offset: 0x00003C45
		public double FLD_TrangBi_ThemVao_ThangThien_3HoaPhuongLamTrieu
		{
			get
			{
				return this.double_246;
			}
			set
			{
				this.double_246 = value;
			}
		}

		// Token: 0x170003A0 RID: 928
		// (get) Token: 0x06000ECB RID: 3787 RVA: 0x0016E9D8 File Offset: 0x0016CBD8
		// (set) Token: 0x06000ECC RID: 3788 RVA: 0x00005A4F File Offset: 0x00003C4F
		public double FLD_TrangBi_ThemVao_ThangThien_3ThienNgoaiTamThi
		{
			get
			{
				return this.double_247;
			}
			set
			{
				this.double_247 = value;
			}
		}

		// Token: 0x170003A1 RID: 929
		// (get) Token: 0x06000ECD RID: 3789 RVA: 0x0016E9F0 File Offset: 0x0016CBF0
		// (set) Token: 0x06000ECE RID: 3790 RVA: 0x00005A59 File Offset: 0x00003C59
		public double FLD_TrangBi_ThemVao_ThangThien_3VoTinhDaKich
		{
			get
			{
				return this.double_248;
			}
			set
			{
				this.double_248 = value;
			}
		}

		// Token: 0x170003A2 RID: 930
		// (get) Token: 0x06000ECF RID: 3791 RVA: 0x0016EA08 File Offset: 0x0016CC08
		// (set) Token: 0x06000ED0 RID: 3792 RVA: 0x00005A63 File Offset: 0x00003C63
		public double FLD_TrangBi_ThemVao_ThangThien_3MinhKinhChiThuy
		{
			get
			{
				return this.double_249;
			}
			set
			{
				this.double_249 = value;
			}
		}

		// Token: 0x170003A3 RID: 931
		// (get) Token: 0x06000ED1 RID: 3793 RVA: 0x0016EA20 File Offset: 0x0016CC20
		// (set) Token: 0x06000ED2 RID: 3794 RVA: 0x00005A6D File Offset: 0x00003C6D
		public double FLD_TrangBi_ThemVao_ThangThien_3TuDaThuCa
		{
			get
			{
				return this.double_250;
			}
			set
			{
				this.double_250 = value;
			}
		}

		// Token: 0x170003A4 RID: 932
		// (get) Token: 0x06000ED3 RID: 3795 RVA: 0x0016EA38 File Offset: 0x0016CC38
		// (set) Token: 0x06000ED4 RID: 3796 RVA: 0x00005A77 File Offset: 0x00003C77
		public double FLD_TrangBi_ThemVao_ThangThien_3NoiTucHanhTam
		{
			get
			{
				return this.double_251;
			}
			set
			{
				this.double_251 = value;
			}
		}

		// Token: 0x170003A5 RID: 933
		// (get) Token: 0x06000ED5 RID: 3797 RVA: 0x0016EA50 File Offset: 0x0016CC50
		// (set) Token: 0x06000ED6 RID: 3798 RVA: 0x00005A81 File Offset: 0x00003C81
		public double FLD_TrangBi_ThemVao_ThangThien_3DiNhuKhacCuong
		{
			get
			{
				return this.double_252;
			}
			set
			{
				this.double_252 = value;
			}
		}

		// Token: 0x170003A6 RID: 934
		// (get) Token: 0x06000ED7 RID: 3799 RVA: 0x0016EA68 File Offset: 0x0016CC68
		// (set) Token: 0x06000ED8 RID: 3800 RVA: 0x00005A8B File Offset: 0x00003C8B
		public double FLD_TrangBi_ThemVao_ThangThien_4HongNguyetCuongPhong
		{
			get
			{
				return this.double_253;
			}
			set
			{
				this.double_253 = value;
			}
		}

		// Token: 0x170003A7 RID: 935
		// (get) Token: 0x06000ED9 RID: 3801 RVA: 0x0016EA80 File Offset: 0x0016CC80
		// (set) Token: 0x06000EDA RID: 3802 RVA: 0x00005A95 File Offset: 0x00003C95
		public double FLD_TrangBi_ThemVao_ThangThien_4DocXaXuatDong
		{
			get
			{
				return this.double_254;
			}
			set
			{
				this.double_254 = value;
			}
		}

		// Token: 0x170003A8 RID: 936
		// (get) Token: 0x06000EDB RID: 3803 RVA: 0x0016EA98 File Offset: 0x0016CC98
		// (set) Token: 0x06000EDC RID: 3804 RVA: 0x00005A9F File Offset: 0x00003C9F
		public double FLD_TrangBi_ThemVao_ThangThien_4ManNguyetCuongPhong
		{
			get
			{
				return this.double_255;
			}
			set
			{
				this.double_255 = value;
			}
		}

		// Token: 0x170003A9 RID: 937
		// (get) Token: 0x06000EDD RID: 3805 RVA: 0x0016EAB0 File Offset: 0x0016CCB0
		// (set) Token: 0x06000EDE RID: 3806 RVA: 0x00005AA9 File Offset: 0x00003CA9
		public double FLD_TrangBi_ThemVao_ThangThien_4LietNhatViemViem
		{
			get
			{
				return this.double_256;
			}
			set
			{
				this.double_256 = value;
			}
		}

		// Token: 0x170003AA RID: 938
		// (get) Token: 0x06000EDF RID: 3807 RVA: 0x0016EAC8 File Offset: 0x0016CCC8
		// (set) Token: 0x06000EE0 RID: 3808 RVA: 0x00005AB3 File Offset: 0x00003CB3
		public double FLD_TrangBi_ThemVao_ThangThien_4TruongHongQuanThien
		{
			get
			{
				return this.double_257;
			}
			set
			{
				this.double_257 = value;
			}
		}

		// Token: 0x170003AB RID: 939
		// (get) Token: 0x06000EE1 RID: 3809 RVA: 0x0016EAE0 File Offset: 0x0016CCE0
		// (set) Token: 0x06000EE2 RID: 3810 RVA: 0x00005ABD File Offset: 0x00003CBD
		public double FLD_TrangBi_ThemVao_ThangThien_4AiHongBienDa
		{
			get
			{
				return this.double_258;
			}
			set
			{
				this.double_258 = value;
			}
		}

		// Token: 0x170003AC RID: 940
		// (get) Token: 0x06000EE3 RID: 3811 RVA: 0x0016EAF8 File Offset: 0x0016CCF8
		// (set) Token: 0x06000EE4 RID: 3812 RVA: 0x00005AC7 File Offset: 0x00003CC7
		public double FLD_TrangBi_ThemVao_ThangThien_1DoatMenhLienHoan
		{
			get
			{
				return this.double_259;
			}
			set
			{
				this.double_259 = value;
			}
		}

		// Token: 0x170003AD RID: 941
		// (get) Token: 0x06000EE5 RID: 3813 RVA: 0x0016EB10 File Offset: 0x0016CD10
		// (set) Token: 0x06000EE6 RID: 3814 RVA: 0x00005AD1 File Offset: 0x00003CD1
		public double FLD_TrangBi_ThemVao_ThangThien_1DienQuangThachHoa
		{
			get
			{
				return this.double_260;
			}
			set
			{
				this.double_260 = value;
			}
		}

		// Token: 0x170003AE RID: 942
		// (get) Token: 0x06000EE7 RID: 3815 RVA: 0x0016EB28 File Offset: 0x0016CD28
		// (set) Token: 0x06000EE8 RID: 3816 RVA: 0x00005ADB File Offset: 0x00003CDB
		public double FLD_TrangBi_ThemVao_ThangThien_1TinhIchCauTinh
		{
			get
			{
				return this.double_261;
			}
			set
			{
				this.double_261 = value;
			}
		}

		// Token: 0x170003AF RID: 943
		// (get) Token: 0x06000EE9 RID: 3817 RVA: 0x0016EB40 File Offset: 0x0016CD40
		// (set) Token: 0x06000EEA RID: 3818 RVA: 0x00005AE5 File Offset: 0x00003CE5
		public double FLD_TrangBi_ThemVao_ThangThien_4VongMaiThiemHoa
		{
			get
			{
				return this.double_262;
			}
			set
			{
				this.double_262 = value;
			}
		}

		// Token: 0x170003B0 RID: 944
		// (get) Token: 0x06000EEB RID: 3819 RVA: 0x0016EB58 File Offset: 0x0016CD58
		// (set) Token: 0x06000EEC RID: 3820 RVA: 0x00005AEF File Offset: 0x00003CEF
		public double FLD_TrangBi_ThemVao_ThangThien_4HuyenTiChanMach
		{
			get
			{
				return this.double_263;
			}
			set
			{
				this.double_263 = value;
			}
		}

		// Token: 0x170003B1 RID: 945
		// (get) Token: 0x06000EED RID: 3821 RVA: 0x0016EB70 File Offset: 0x0016CD70
		// (set) Token: 0x06000EEE RID: 3822 RVA: 0x00005AF9 File Offset: 0x00003CF9
		public int FLD_TrangBi_ThemVao_Tam
		{
			get
			{
				return this.int_103;
			}
			set
			{
				this.int_103 = value;
			}
		}

		// Token: 0x170003B2 RID: 946
		// (get) Token: 0x06000EEF RID: 3823 RVA: 0x0016EB88 File Offset: 0x0016CD88
		// (set) Token: 0x06000EF0 RID: 3824 RVA: 0x00005B03 File Offset: 0x00003D03
		public int FLD_TrangBi_ThemVao_The
		{
			get
			{
				return this.int_104;
			}
			set
			{
				this.int_104 = value;
			}
		}

		// Token: 0x170003B3 RID: 947
		// (get) Token: 0x06000EF1 RID: 3825 RVA: 0x0016EBA0 File Offset: 0x0016CDA0
		// (set) Token: 0x06000EF2 RID: 3826 RVA: 0x00005B0D File Offset: 0x00003D0D
		public int FLD_TrangBi_ThemVao_Luc
		{
			get
			{
				return this.int_105;
			}
			set
			{
				this.int_105 = value;
			}
		}

		// Token: 0x170003B4 RID: 948
		// (get) Token: 0x06000EF3 RID: 3827 RVA: 0x0016EBB8 File Offset: 0x0016CDB8
		// (set) Token: 0x06000EF4 RID: 3828 RVA: 0x00005B17 File Offset: 0x00003D17
		public int FLD_TrangBi_ThemVao_Than
		{
			get
			{
				return this.int_106;
			}
			set
			{
				this.int_106 = value;
			}
		}

		// Token: 0x170003B5 RID: 949
		// (get) Token: 0x06000EF5 RID: 3829 RVA: 0x0016EBD0 File Offset: 0x0016CDD0
		// (set) Token: 0x06000EF6 RID: 3830 RVA: 0x00005B21 File Offset: 0x00003D21
		public int FLD_TrangBi_ThemVao_ThucTinh
		{
			get
			{
				return this.int_107;
			}
			set
			{
				this.int_107 = value;
			}
		}

		// Token: 0x170003B6 RID: 950
		// (get) Token: 0x06000EF7 RID: 3831 RVA: 0x0016EBE8 File Offset: 0x0016CDE8
		// (set) Token: 0x06000EF8 RID: 3832 RVA: 0x00005B2B File Offset: 0x00003D2B
		public int ToiCuongHongDiem_ThemVao_PhongNgu
		{
			get
			{
				return this._ToiCuongHongDiem_ThemVao_PhongNgu;
			}
			set
			{
				this._ToiCuongHongDiem_ThemVao_PhongNgu = value;
			}
		}

		// Token: 0x170003B7 RID: 951
		// (get) Token: 0x06000EF9 RID: 3833 RVA: 0x0016EC00 File Offset: 0x0016CE00
		// (set) Token: 0x06000EFA RID: 3834 RVA: 0x00005B35 File Offset: 0x00003D35
		public int ToiCuongPhacDiem_ThemVao_CongKich
		{
			get
			{
				return this._ToiCuongPhacDiem_ThemVao_CongKich;
			}
			set
			{
				this._ToiCuongPhacDiem_ThemVao_CongKich = value;
			}
		}

		// Token: 0x170003B8 RID: 952
		// (get) Token: 0x06000EFB RID: 3835 RVA: 0x0016EC18 File Offset: 0x0016CE18
		// (set) Token: 0x06000EFC RID: 3836 RVA: 0x00005B3F File Offset: 0x00003D3F
		public double CamSu_Debuff_TruGiap
		{
			get
			{
				return this._CamSu_Debuff_TruGiap;
			}
			set
			{
				this._CamSu_Debuff_TruGiap = value;
			}
		}

		// Token: 0x170003B9 RID: 953
		// (get) Token: 0x06000EFD RID: 3837 RVA: 0x0016EC30 File Offset: 0x0016CE30
		// (set) Token: 0x06000EFE RID: 3838 RVA: 0x00005B49 File Offset: 0x00003D49
		public double CamSu_Debuff_TruDamage
		{
			get
			{
				return this._CamSu_Debuff_TruDamage;
			}
			set
			{
				this._CamSu_Debuff_TruDamage = value;
			}
		}

		// Token: 0x170003BA RID: 954
		// (get) Token: 0x06000EFF RID: 3839 RVA: 0x0016EC48 File Offset: 0x0016CE48
		// (set) Token: 0x06000F00 RID: 3840 RVA: 0x00005B53 File Offset: 0x00003D53
		public double Ninja_Debuff_TruGiap
		{
			get
			{
				return this._Ninja_Debuff_TruGiap;
			}
			set
			{
				this._Ninja_Debuff_TruGiap = value;
			}
		}

		// Token: 0x170003BB RID: 955
		// (get) Token: 0x06000F01 RID: 3841 RVA: 0x0016EC60 File Offset: 0x0016CE60
		// (set) Token: 0x06000F02 RID: 3842 RVA: 0x00005B5D File Offset: 0x00003D5D
		public double KhiCong_ThemVao_PhongThu_QuaiVat
		{
			get
			{
				return this._KhiCong_ThemVao_PhongThu_QuaiVat;
			}
			set
			{
				this._KhiCong_ThemVao_PhongThu_QuaiVat = value;
			}
		}

		// Token: 0x170003BC RID: 956
		// (get) Token: 0x06000F03 RID: 3843 RVA: 0x0016EC78 File Offset: 0x0016CE78
		// (set) Token: 0x06000F04 RID: 3844 RVA: 0x00005B67 File Offset: 0x00003D67
		public double KhiCong_ThemVao_TanCong_QuaiVat
		{
			get
			{
				return this._KhiCong_ThemVao_TanCong_QuaiVat;
			}
			set
			{
				this._KhiCong_ThemVao_TanCong_QuaiVat = value;
			}
		}

		// Token: 0x170003BD RID: 957
		// (get) Token: 0x06000F05 RID: 3845 RVA: 0x0016EC90 File Offset: 0x0016CE90
		// (set) Token: 0x06000F06 RID: 3846 RVA: 0x00005B71 File Offset: 0x00003D71
		public int Player_Reborn
		{
			get
			{
				return this._Player_Reborn;
			}
			set
			{
				this._Player_Reborn = value;
			}
		}

		// Token: 0x170003BE RID: 958
		// (get) Token: 0x06000F07 RID: 3847 RVA: 0x0016ECA8 File Offset: 0x0016CEA8
		// (set) Token: 0x06000F08 RID: 3848 RVA: 0x00005B7B File Offset: 0x00003D7B
		public double NhanVat_TrungSinh_ThemVao_AT
		{
			get
			{
				return this._NhanVat_TrungSinh_ThemVao_AT;
			}
			set
			{
				this._NhanVat_TrungSinh_ThemVao_AT = value;
			}
		}

		// Token: 0x170003BF RID: 959
		// (get) Token: 0x06000F09 RID: 3849 RVA: 0x0016ECC0 File Offset: 0x0016CEC0
		// (set) Token: 0x06000F0A RID: 3850 RVA: 0x00005B85 File Offset: 0x00003D85
		public double NhanVat_TrungSinh_ThemVao_DF
		{
			get
			{
				return this._NhanVat_TrungSinh_ThemVao_DF;
			}
			set
			{
				this._NhanVat_TrungSinh_ThemVao_DF = value;
			}
		}

		// Token: 0x170003C0 RID: 960
		// (get) Token: 0x06000F0B RID: 3851 RVA: 0x0016ECD8 File Offset: 0x0016CED8
		// (set) Token: 0x06000F0C RID: 3852 RVA: 0x00005B8F File Offset: 0x00003D8F
		public double NhanVat_TrungSinh_ThemVao_HP
		{
			get
			{
				return this._NhanVat_TrungSinh_ThemVao_HP;
			}
			set
			{
				this._NhanVat_TrungSinh_ThemVao_HP = value;
			}
		}

		// Token: 0x170003C1 RID: 961
		// (get) Token: 0x06000F0D RID: 3853 RVA: 0x0016ECF0 File Offset: 0x0016CEF0
		public double NhanVat_PhongThu_QuaiVat
		{
			get
			{
				return this.KhiCong_ThemVao_PhongThu_QuaiVat + (double)this.TrangBiThemVao_DoiQuai_PhongNgu + (double)this.DuocPham_ThemVao_DoiQuai_PhongNgu;
			}
		}

		// Token: 0x170003C2 RID: 962
		// (get) Token: 0x06000F0E RID: 3854 RVA: 0x0016ED18 File Offset: 0x0016CF18
		public double NhanVat_CongKich_QuaiVat
		{
			get
			{
				return this.KhiCong_ThemVao_TanCong_QuaiVat + (double)this.TrangBiThemVao_DoiQuai_CongKich + (double)this.DuocPham_ThemVao_DoiQuai_CongKich;
			}
		}

		// Token: 0x170003C3 RID: 963
		// (get) Token: 0x06000F0F RID: 3855 RVA: 0x0016ED40 File Offset: 0x0016CF40
		// (set) Token: 0x06000F10 RID: 3856 RVA: 0x00005B99 File Offset: 0x00003D99
		public double GuildLevel_Bonus_Attack
		{
			get
			{
				return this._GuildLevel_Bonus_Attack;
			}
			set
			{
				this._GuildLevel_Bonus_Attack = value;
			}
		}

		// Token: 0x170003C4 RID: 964
		// (get) Token: 0x06000F11 RID: 3857 RVA: 0x0016ED58 File Offset: 0x0016CF58
		// (set) Token: 0x06000F12 RID: 3858 RVA: 0x00005BA3 File Offset: 0x00003DA3
		public double GuildLevel_Bonus_Defense
		{
			get
			{
				return this._GuildLevel_Bonus_Defense;
			}
			set
			{
				this._GuildLevel_Bonus_Defense = value;
			}
		}

		// Token: 0x170003C5 RID: 965
		// (get) Token: 0x06000F13 RID: 3859 RVA: 0x0016ED70 File Offset: 0x0016CF70
		// (set) Token: 0x06000F14 RID: 3860 RVA: 0x00005BAD File Offset: 0x00003DAD
		public double GuildLevel_Bonus_PerAtk
		{
			get
			{
				return this._GuildLevel_Bonus_PerAtk;
			}
			set
			{
				this._GuildLevel_Bonus_PerAtk = value;
			}
		}

		// Token: 0x170003C6 RID: 966
		// (get) Token: 0x06000F15 RID: 3861 RVA: 0x0016ED88 File Offset: 0x0016CF88
		// (set) Token: 0x06000F16 RID: 3862 RVA: 0x00005BB7 File Offset: 0x00003DB7
		public double GuildLevel_Bonus_PerDF
		{
			get
			{
				return this._GuildLevel_Bonus_PerDF;
			}
			set
			{
				this._GuildLevel_Bonus_PerDF = value;
			}
		}

		// Token: 0x170003C7 RID: 967
		// (get) Token: 0x06000F17 RID: 3863 RVA: 0x0016EDA0 File Offset: 0x0016CFA0
		// (set) Token: 0x06000F18 RID: 3864 RVA: 0x00005BC1 File Offset: 0x00003DC1
		public double GuildLevel_Bonus_HP
		{
			get
			{
				return this._GuildLevel_Bonus_HP;
			}
			set
			{
				this._GuildLevel_Bonus_HP = value;
			}
		}

		// Token: 0x170003C8 RID: 968
		// (get) Token: 0x06000F19 RID: 3865 RVA: 0x0016EDB8 File Offset: 0x0016CFB8
		// (set) Token: 0x06000F1A RID: 3866 RVA: 0x00005BCB File Offset: 0x00003DCB
		public double GuildLevel_Bonus_PerHP
		{
			get
			{
				return this._GuildLevel_Bonus_PerHP;
			}
			set
			{
				this._GuildLevel_Bonus_PerHP = value;
			}
		}

		// Token: 0x170003C9 RID: 969
		// (get) Token: 0x06000F1B RID: 3867 RVA: 0x0016EDD0 File Offset: 0x0016CFD0
		// (set) Token: 0x06000F1C RID: 3868 RVA: 0x00005BD5 File Offset: 0x00003DD5
		public double GuildLevel_Bonus_MP
		{
			get
			{
				return this._GuildLevel_Bonus_MP;
			}
			set
			{
				this._GuildLevel_Bonus_MP = value;
			}
		}

		// Token: 0x170003CA RID: 970
		// (get) Token: 0x06000F1D RID: 3869 RVA: 0x0016EDE8 File Offset: 0x0016CFE8
		// (set) Token: 0x06000F1E RID: 3870 RVA: 0x00005BDF File Offset: 0x00003DDF
		public double GuildLevel_Bonus_PerMP
		{
			get
			{
				return this._GuildLevel_Bonus_PerMP;
			}
			set
			{
				this._GuildLevel_Bonus_PerMP = value;
			}
		}

		// Token: 0x170003CB RID: 971
		// (get) Token: 0x06000F1F RID: 3871 RVA: 0x0016EE00 File Offset: 0x0016D000
		// (set) Token: 0x06000F20 RID: 3872 RVA: 0x00005BE9 File Offset: 0x00003DE9
		public double GuildLevel_Bonus_PerSkillATK
		{
			get
			{
				return this._GuildLevel_Bonus_PerSkillATK;
			}
			set
			{
				this._GuildLevel_Bonus_PerSkillATK = value;
			}
		}

		// Token: 0x170003CC RID: 972
		// (get) Token: 0x06000F21 RID: 3873 RVA: 0x0016EE18 File Offset: 0x0016D018
		// (set) Token: 0x06000F22 RID: 3874 RVA: 0x00005BF3 File Offset: 0x00003DF3
		public double GuildLevel_Bonus_DefSkill
		{
			get
			{
				return this._GuildLevel_Bonus_DefSkill;
			}
			set
			{
				this._GuildLevel_Bonus_DefSkill = value;
			}
		}

		// Token: 0x170003CD RID: 973
		// (get) Token: 0x06000F23 RID: 3875 RVA: 0x0016EE30 File Offset: 0x0016D030
		// (set) Token: 0x06000F24 RID: 3876 RVA: 0x00005BFD File Offset: 0x00003DFD
		public double GuildLevel_Bonus_Abilities
		{
			get
			{
				return this._GuildLevel_Bonus_Abilities;
			}
			set
			{
				this._GuildLevel_Bonus_Abilities = value;
			}
		}

		// Token: 0x170003CE RID: 974
		// (get) Token: 0x06000F25 RID: 3877 RVA: 0x0016EE48 File Offset: 0x0016D048
		// (set) Token: 0x06000F26 RID: 3878 RVA: 0x00005C07 File Offset: 0x00003E07
		public double GuildLevel_Bonus_PerEXP
		{
			get
			{
				return this._GuildLevel_Bonus_PerEXP;
			}
			set
			{
				this._GuildLevel_Bonus_PerEXP = value;
			}
		}

		// Token: 0x170003CF RID: 975
		// (get) Token: 0x06000F27 RID: 3879 RVA: 0x0016EE60 File Offset: 0x0016D060
		// (set) Token: 0x06000F28 RID: 3880 RVA: 0x00005C11 File Offset: 0x00003E11
		public double GuildLevel_Bonus_PerDropGold
		{
			get
			{
				return this._GuildLevel_Bonus_PerDropGold;
			}
			set
			{
				this._GuildLevel_Bonus_PerDropGold = value;
			}
		}

		// Token: 0x170003D0 RID: 976
		// (get) Token: 0x06000F29 RID: 3881 RVA: 0x0016EE78 File Offset: 0x0016D078
		// (set) Token: 0x06000F2A RID: 3882 RVA: 0x00005C1B File Offset: 0x00003E1B
		public double GuildLevel_Bonus_PerDrop
		{
			get
			{
				return this._GuildLevel_Bonus_PerDrop;
			}
			set
			{
				this._GuildLevel_Bonus_PerDrop = value;
			}
		}

		// Token: 0x170003D1 RID: 977
		// (get) Token: 0x06000F2B RID: 3883 RVA: 0x0016EE90 File Offset: 0x0016D090
		// (set) Token: 0x06000F2C RID: 3884 RVA: 0x00005C25 File Offset: 0x00003E25
		public double GuildLevel_Bonus_Lucky
		{
			get
			{
				return this._GuildLevel_Bonus_Lucky;
			}
			set
			{
				this._GuildLevel_Bonus_Lucky = value;
			}
		}

		// Token: 0x170003D2 RID: 978
		// (get) Token: 0x06000F2D RID: 3885 RVA: 0x0016EEA8 File Offset: 0x0016D0A8
		// (set) Token: 0x06000F2E RID: 3886 RVA: 0x00005C2F File Offset: 0x00003E2F
		public double FLD_TrangBi_ThemVao_GiamNeTranh_DoiThu
		{
			get
			{
				return this._FLD_VatPham_ThemVao_GiamNeTranh_DoiThu;
			}
			set
			{
				this._FLD_VatPham_ThemVao_GiamNeTranh_DoiThu = value;
			}
		}

		// Token: 0x170003D3 RID: 979
		// (get) Token: 0x06000F2F RID: 3887 RVA: 0x0016EEC0 File Offset: 0x0016D0C0
		// (set) Token: 0x06000F30 RID: 3888 RVA: 0x00005C39 File Offset: 0x00003E39
		public string FLD_Check_TrangBiGroup
		{
			get
			{
				return this._FLD_Check_TrangBiGroup;
			}
			set
			{
				this._FLD_Check_TrangBiGroup = value;
			}
		}

		// Token: 0x06000F31 RID: 3889 RVA: 0x0016EED8 File Offset: 0x0016D0D8
		public int get_HonorID(string string_11, int int_109)
		{
			int num;
			try
			{
				switch (int_109)
				{
				case 1:
				{
					int i = 0;
					while (i < World.TheLucChien_XepHang_SoLieu.Count)
					{
						bool flag = !(World.TheLucChien_XepHang_SoLieu[i].TenNhanVat == string_11);
						if (flag)
						{
							i++;
						}
						else
						{
							switch (i + 1)
							{
							case 1:
								return 1008001300;
							case 2:
								return 1008001301;
							case 3:
								return 1008001302;
							case 4:
								return 1008001303;
							case 5:
								return 1008001304;
							case 6:
								return 1008001305;
							case 7:
								return 1008001306;
							case 8:
								return 1008001307;
							case 9:
								return 1008001308;
							case 10:
								return 1008001309;
							case 11:
								return 1008001240;
							case 12:
								return 1008001241;
							case 13:
								return 1008001242;
							case 14:
								return 1008001243;
							case 15:
								return 1008001244;
							case 16:
								return 1008001245;
							case 17:
								return 1008001246;
							case 18:
								return 1008001247;
							case 19:
								return 1008001248;
							case 20:
								return 1008001249;
							case 21:
								return 1008001230;
							case 22:
								return 1008001231;
							case 23:
								return 1008001232;
							case 24:
								return 1008001233;
							case 25:
								return 1008001234;
							case 26:
								return 1008001235;
							case 27:
								return 1008001236;
							case 28:
								return 1008001237;
							case 29:
								return 1008001238;
							case 30:
								return 1008001239;
							case 31:
								return 1008001220;
							case 32:
								return 1008001221;
							case 33:
								return 1008001222;
							case 34:
								return 1008001223;
							case 35:
								return 1008001224;
							case 36:
								return 1008001225;
							case 37:
								return 1008001226;
							case 38:
								return 1008001227;
							case 39:
								return 1008001228;
							case 40:
								return 1008001229;
							case 41:
								return 1008001210;
							case 42:
								return 1008001211;
							case 43:
								return 1008001212;
							case 44:
								return 1008001213;
							case 45:
								return 1008001214;
							case 46:
								return 1008001215;
							case 47:
								return 1008001216;
							case 48:
								return 1008001217;
							case 49:
								return 1008001218;
							case 50:
								return 1008001219;
							case 51:
								return 1008001200;
							case 52:
								return 1008001201;
							case 53:
								return 1008001202;
							case 54:
								return 1008001203;
							case 55:
								return 1008001204;
							case 56:
								return 1008001205;
							case 57:
								return 1008001206;
							case 58:
								return 1008001207;
							case 59:
								return 1008001208;
							case 60:
								return 1008001209;
							default:
								return 0;
							}
						}
					}
					break;
				}
				case 2:
				{
					int j = 0;
					while (j < World.VoLamHuyetChien_XepHang_SoLieu.Count)
					{
						bool flag2 = !(World.VoLamHuyetChien_XepHang_SoLieu[j].TenNhanVat == string_11);
						if (flag2)
						{
							j++;
						}
						else
						{
							switch (j + 1)
							{
							case 1:
								return 1008001310;
							case 2:
								return 1008001311;
							case 3:
								return 1008001312;
							case 4:
								return 1008001313;
							case 5:
								return 1008001314;
							case 6:
								return 1008001315;
							case 7:
								return 1008001316;
							case 8:
								return 1008001317;
							case 9:
								return 1008001318;
							case 10:
								return 1008001319;
							case 11:
								return 1008001290;
							case 12:
								return 1008001291;
							case 13:
								return 1008001292;
							case 14:
								return 1008001293;
							case 15:
								return 1008001294;
							case 16:
								return 1008001295;
							case 17:
								return 1008001296;
							case 18:
								return 1008001297;
							case 19:
								return 1008001298;
							case 20:
								return 1008001299;
							case 21:
								return 1008001280;
							case 22:
								return 1008001281;
							case 23:
								return 1008001282;
							case 24:
								return 1008001283;
							case 25:
								return 1008001284;
							case 26:
								return 1008001285;
							case 27:
								return 1008001286;
							case 28:
								return 1008001287;
							case 29:
								return 1008001288;
							case 30:
								return 1008001289;
							case 31:
								return 1008001270;
							case 32:
								return 1008001271;
							case 33:
								return 1008001272;
							case 34:
								return 1008001273;
							case 35:
								return 1008001274;
							case 36:
								return 1008001275;
							case 37:
								return 1008001276;
							case 38:
								return 1008001277;
							case 39:
								return 1008001278;
							case 40:
								return 1008001279;
							case 41:
								return 1008001260;
							case 42:
								return 1008001261;
							case 43:
								return 1008001262;
							case 44:
								return 1008001263;
							case 45:
								return 1008001264;
							case 46:
								return 1008001265;
							case 47:
								return 1008001266;
							case 48:
								return 1008001267;
							case 49:
								return 1008001268;
							case 50:
								return 1008001269;
							case 51:
								return 1008001250;
							case 52:
								return 1008001251;
							case 53:
								return 1008001252;
							case 54:
								return 1008001253;
							case 55:
								return 1008001254;
							case 56:
								return 1008001255;
							case 57:
								return 1008001256;
							case 58:
								return 1008001257;
							case 59:
								return 1008001258;
							case 60:
								return 1008001259;
							default:
								return 0;
							}
						}
					}
					break;
				}
				case 3:
				{
					int k = 0;
					while (k < World.BangPhai_XepHang_SoLieu.Count)
					{
						bool flag3 = !(World.BangPhai_XepHang_SoLieu[k].TenNhanVat == string_11);
						if (flag3)
						{
							k++;
						}
						else
						{
							switch (k + 1)
							{
							case 1:
								return 1008001310;
							case 2:
								return 1008001311;
							case 3:
								return 1008001312;
							case 4:
								return 1008001313;
							case 5:
								return 1008001314;
							case 6:
								return 1008001315;
							case 7:
								return 1008001316;
							case 8:
								return 1008001317;
							case 9:
								return 1008001318;
							case 10:
								return 1008001319;
							case 11:
								return 1008001290;
							case 12:
								return 1008001291;
							case 13:
								return 1008001292;
							case 14:
								return 1008001293;
							case 15:
								return 1008001294;
							case 16:
								return 1008001295;
							case 17:
								return 1008001296;
							case 18:
								return 1008001297;
							case 19:
								return 1008001298;
							case 20:
								return 1008001299;
							case 21:
								return 1008001280;
							case 22:
								return 1008001281;
							case 23:
								return 1008001282;
							case 24:
								return 1008001283;
							case 25:
								return 1008001284;
							case 26:
								return 1008001285;
							case 27:
								return 1008001286;
							case 28:
								return 1008001287;
							case 29:
								return 1008001288;
							case 30:
								return 1008001289;
							case 31:
								return 1008001270;
							case 32:
								return 1008001271;
							case 33:
								return 1008001272;
							case 34:
								return 1008001273;
							case 35:
								return 1008001274;
							case 36:
								return 1008001275;
							case 37:
								return 1008001276;
							case 38:
								return 1008001277;
							case 39:
								return 1008001278;
							case 40:
								return 1008001279;
							case 41:
								return 1008001260;
							case 42:
								return 1008001261;
							case 43:
								return 1008001262;
							case 44:
								return 1008001263;
							case 45:
								return 1008001264;
							case 46:
								return 1008001265;
							case 47:
								return 1008001266;
							case 48:
								return 1008001267;
							case 49:
								return 1008001268;
							case 50:
								return 1008001269;
							case 51:
								return 1008001250;
							case 52:
								return 1008001251;
							case 53:
								return 1008001252;
							case 54:
								return 1008001253;
							case 55:
								return 1008001254;
							case 56:
								return 1008001255;
							case 57:
								return 1008001256;
							case 58:
								return 1008001257;
							case 59:
								return 1008001258;
							case 60:
								return 1008001259;
							default:
								return 0;
							}
						}
					}
					break;
				}
				}
				num = 0;
			}
			catch
			{
				num = 0;
			}
			return num;
		}

		// Token: 0x06000F32 RID: 3890 RVA: 0x0016FBAC File Offset: 0x0016DDAC
		public void Clear()
		{
			base.HoaLongDiemTinh = 0.0;
			base.BachDocBatXam = 0.0;
			base.HanBangLinhVuc = 0.0;
			base.AcTanThiCung = 0.0;
			base.VanTamNguyetTinh = 0.0;
			base.NgoaiCuongNoiCuong = 0.0;
			base.HuyetMachThuongThang = 0.0;
			base.ChanKhiHoanNguyen = 0.0;
			base.DienQuangTrieuLo = 0.0;
			base.VoChuongVoNgai = 0.0;
			base.BienNguyThanhAn = 0.0;
			base.PhanDanVoHieu = 0.0;
			base.ChongLaiThanPhap = 0.0;
			base.TinhKimBachLuyen = 0.0;
			base.HuyetKhiPhuongCuong = 0.0;
			this.Auto_DanhQuai_GiamSat_ThoiGian_Flag = 0;
			this.OffLine_TreoMay_VoCong_ID = 0;
			this.OffLine_TreoMay_CongKich_QuaiVat = 0;
			this.OffLine_TreoMay_BanDo = 101;
			this.OffLine_TreoMay_ToaDo_X = 0;
			this.OffLine_TreoMay_ToaDo_Y = 0;
			this.Auto_DanhQuai_HinhThuc = 0;
			this.Auto_Offline = false;
			this.Auto_DanhQuai_GiamSat_ThoiGian = DateTime.Now;
			this.TriggerAttributePromotion = 0;
			this.PhatDong_LoanPhuongHoaMinh = false;
			this.Player_VoDich = false;
			this.PKTuVong = false;
			this.ChayTron = false;
			this.WhetherToUpdateTheConfiguration = false;
			this.Online = false;
			this.TriggerMapMovementEvent = false;
			this.TrangBiThemVao_CongKich_ToiCuongPhacDiem = 0;
			this.TrangBiThemVao_PhongNgu_ToiCuongHongDiem = 0;
			this.TrangBiThemVao_DoiQuai_PhongNgu = 0;
			this.TrangBiThemVao_DoiQuai_CongKich = 0;
			this.HeavenPet_ThemVao_CongLucVoCong = 0;
			this.HeavenPet_ThemVao_UyLucPhongThu = 0;
			this.DuocPham_ThemVao_DoiQuai_PhongNgu = 0;
			this.DuocPham_ThemVao_DoiQuai_CongKich = 0;
			this.FLD_DuocPham_ThemVao_KhiCong = 0;
			this.VuKhi_LucCongKich = 0;
			this.VuKhiTyLePhanTram_CongKichVoCong = 0.0;
			this.YPhuc_LucPhongNgu = 0;
			this.YPhuc_LucPhongNguVoCong_TiLePhanTram = 0.0;
			this.GiaoDichNhanVat_ID = 0;
			this.GiaoDichThaoTacD = 0;
			this.TempGameSecurityCode = string.Empty;
			this.StoreName = string.Empty;
			this.AnToan_MatMa_ThaoTacID = -1;
			this.WhetherTheSecurityCodeIsVerified = false;
			this.WhetherMarried = 0;
			this.HonNhan_NguoiDat_CauHoiDapAn = 2;
			this.GiaiTruQuanHe_Countdown = 0;
			this.NhanCuoiKhacChu = string.Empty;
			this.HonorID_ = 0;
			this.PhaiChangMangTheoAoChang_HanhLy = false;
			this.NoKhi = false;
			this.Poisoning = false;
			this.NewMartialArtsCombos = new List<X_Vo_Cong_Loai>();
			this.SerList = new Dictionary<int, ServerList>(10);
			this.TimeMedicine = new Dictionary<int, X_Thoi_Gian_Duoc_Pham_Loai>();
			this.Ninja_BatDauPhanThuongKyNang = false;
			this.Ninja_PhanThuongTanCongVatLy = 0.0;
			this.Ninja_MaPhap_TanCong_TangThem = 0.0;
			this.ThangThienKhiCong_CapDoVoCong = 0.0;
			this.NhanVoHuan_MoiNgay = 0;
			this.MatDi_VoHuan = 0;
			this.PVPScore = 0;
			this.PVPEscapes = 0;
			this.lastX = 0f;
			this.lastY = 0f;
			this.lastMAP = 101;
			this.AttackX = 0f;
			this.AttackY = 0f;
			this.NumberOfAttacks = 0;
			this.NguongSo_NhipTim = 3;
			this.RemainingTimeOfTrainingMap = 0;
			this.ActivityMapRemainingTime = 0;
			this.FBtime = DateTime.Now;
			this.PKhmtime = DateTime.Now;
			this.XThmtime = DateTime.Now;
			this.TMJCtime = DateTime.Now;
			this.CWhmtime = DateTime.Now;
			this.SThmtime = DateTime.Now;
			this.Time_OnlineNhanCash = DateTime.Now;
			this.NgungThanBaoChau_ViTri = -1;
			this.FLD_Pet_ThemVao_CongKich = 0;
			this.FLD_Pet_ThemVao_PhongNgu = 0;
			this.FLD_Pet_ThemVao_LonNhatHP = 0;
			this.CungPhatDong_TanCongNhom = false;
			this.HanBaoQuan_ThienMaCuongHuyet_LucCongKich = 0.0;
			this.HanBaoQuan_ThienMaCuongHuyet_XSoLan = 0;
			this.FLD_loveDegreeLevel = 0;
			this.FLD_canYouSendFlowers = true;
			this.CurrentOperationType = 0;
			this.NhanVatKhoa_Chat = false;
			this.Khoa_ChatTyLeCaCuocNhanVat = 0;
			this.FLD_PhuThe_HoTro_ThemVao_DoPhongNguThuocTinh = 0;
			this.FLD_PhuThe_HoTro_ThemVao_VuKhiThuocTinh = 0;
			this.FLD_KetHonLeVat_ThemVaoThuocTinhThach = 0;
			this.QuyenSu_KiemSoat_ComBo = 0;
			this.QuyenSu_Finish_ComBo = 0;
			this.QuyenSu_HoiTamNhatKich_UyLuc = 0.0;
			this.GiaiTru_QuanHeThayTro_ThoiGian = DateTime.Parse("2012/12/12      12:12:12");
			this.MatDi_VoHuan = 0;
			this.VoHoang_ThongTe = 0;
			this.CurrentlyOperatingNPC = 0;
			this.ThienDiaDongThoNhungLanNeTranh = 0;
			this.ThienDiaDongThoNeTranhTichLuyDame = 0;
			this.FLD_HonorID = 0;
			this.TheLucChien_SatNhan_SoLuong = 0;
			this.TheLucChien_TuVong_SoLuong = 0;
			this.CamSu_TrangThai = 0;
			this.Cash_TaiKhoanTrangThai = false;
			this.FLD_PVP_Piont = 0;
			this.CurrentlyActiveSkill_ID = 0;
			this.NgocLienHoan = new List<int>();
			this.EquipmentDataVersion = 1;
			this.ComprehensiveWarehouseEquipmentDataVersion = 1;
			this.Exiting = false;
			this.ArchiveTime = false;
			this.YeuHoaThanhThao = false;
			this.VoCongMoi = new X_Vo_Cong_Loai[4, 32];
			this.MartialArtsAttackPowerOfHusbandAndWife = 0;
			this.MartialArtsAttackPowerOfHusbandAndWifeMP = 0;
			this.AppendStatusList = new ThreadSafeDictionary<int, X_Them_Vao_Trang_Thai_Loai>();
			this.AppendStatusNewList = new ThreadSafeDictionary<int, X_Them_Vao_Trang_Thai_New_Loai>();
			this.PublicDrugs = new ThreadSafeDictionary<int, X_Cong_Huu_Duoc_Pham_Loai>();
			this.TitleDrug = new ThreadSafeDictionary<int, X_Xung_Hao_Duoc_Pham_Loai>();
			this.NhiemVu = new Dictionary<int, X_Nhiem_Vu_Loai>();
			this.DaHoanThanh_NhiemVu = new Dictionary<int, int>();
			this.ClientSettings = string.Empty;
			this.MasterData = new X_Su_Do_Loai();
			this.ApprenticeData = new X_Su_Do_Loai[3];
			this.VoCongMoi = new X_Vo_Cong_Loai[4, 32];
			this.TrangThai_BatThuong = new ThreadSafeDictionary<int, X_Di_Thuong_Trang_Thai_Loai>();
			this.TrangThai_PhongThu_BatThuong = new ThreadSafeDictionary<int, X_Di_Thuong_Trang_Thai_Phong_Ngu_Loai>();
			this.TrangThai_TanCong_BatThuong = new ThreadSafeDictionary<int, X_Di_Thuong_Trang_Thai_Cong_Kich_Loai>();
			this.TrangThai_MatMau_BatThuong = new ThreadSafeDictionary<int, X_Di_Thuong_Mat_Mau_Trang_Thai_Loai>();
			this.TrangThai_XanhLam_BatThuong = new ThreadSafeDictionary<int, X_Di_Thuong_Roi_Lam_Trang_Thai_Loai>();
			this.ThanNuTrangThai_BatThuong = new ThreadSafeDictionary<int, X_Than_Nu_Di_Thuong_Trang_Thai_Loai>();
			this.Item_In_Bag = new X_Vat_Pham_Loai[96];
			this.AoChang_HanhLy = new X_Vat_Pham_Loai[96];
			this.Item_Wear = new X_Vat_Pham_Loai[16];
			this.ThietBiPhuTro = new X_Vat_Pham_Loai[15];
			this.ThietBiTab3 = new X_Vat_Pham_Loai[6];
			this.Item_NTC = new X_Vat_Pham_Loai[6];
			this.KhiCong = new X_Khi_Cong_Loai[15];
			this.PersonalStoreOnline = new X_Vat_Pham_Loai[100];
			this.PersonalWarehouse = new X_Vat_Pham_Loai[60];
			this.PublicWarehouse = new X_Vat_Pham_Loai[60];
			this.NhiemVu_VatPham = new X_Nhiem_Vu_Vat_Pham_Loai[36];
			this.ThangThienKhiCong = new SortedDictionary<int, X_Thang_Thien_Khi_Cong_Loai>();
			this.FLD_ThemVaoAiHongPhienDa_GioiHanHPCaoNhat = 0.0;
			this.CharactersToAddMax_HP = 0;
			this.CharactersToAddMax_MP = 0;
			this.NhanVat_KhiCong_ThemVao_LucPhongNguVoCong = 0;
			this.CharacterIsBasicallyTheLargest_HP = 0;
			this.FLD_TrangBi_ThemVao_HP = 0;
			this.FLD_TrangBi_ThemVao_RecoveryMoney = 0;
			this.NhanVat_KhiCong_ThemVao_HP = 0;
			this.CharacterIsBasicallyTheLargest_MP = 0;
			this.CharacterIsBasicallyTheLargest_Barrier = 0;
			this.FLD_TrangBi_ThemVao_MP = 0;
			this.NhanVat_KhiCong_ThemVao_MP = 0;
			this.NhanVat_AP = 0;
			this.GangBadge = null;
			this.AdditionalStatusItemsNew = null;
			this.GangCharacterLevel = 0;
			this.GangName = string.Empty;
			this.GangId = 0;
			this.GangLevel = 0;
			this.FLD_ThemVaoTiLePhanTram_CongKich = 0.0;
			this.FLD_ThemVaoTiLePhanTram_PhongNgu = 0.0;
			this.FLD_ThemVaoTiLePhanTram_TrungDich = 0.0;
			this.FLD_NhanVat_ThemVaoTiLePhanTram_NeTranh = 0.0;
			this.FLD_ThemVaoTiLePhanTram_HPCaoNhat = 0.0;
			this.FLD_ThemVaoTiLePhanTram_MPCaoNhat = 0.0;
			this.FLD_NhanVat_LucCongKichVoCongGiaTang_TiLePhanTram = 0.0;
			this.FLD_NhanVat_VoCong_LucPhongNgu_GiaTangTiLePhanTram = 0.0;
			this.CongKichThapNhat = 0.0;
			this.FLD_DuocPham_GiamBotCongKich = 0.0;
			this.FLD_DuocPham_GiamBotPhongNgu = 0.0;
			this.CharacterAdditionalCombatPower = 0;
			this.CharactersAddMartialArtsPower = 0;
			this.TitleAddedHP = 0;
			this.TitleAddedAttack = 0;
			this.TitleAddedDefense = 0;
			this.BangPhaiTitleAddedHP = 0;
			this.BangPhaiTitleAddedAttack = 0;
			this.BangPhaiTitleAddedDefense = 0;
			this.RoseTitleAddHP = 0;
			this.RoseTitleAddAttack = 0;
			this.RoseTitleAddDefense = 0;
			this.FLD_NhanVat_ThemVao_CongKich = 0;
			this.FLD_NhanVat_ThemVao_PhongNgu = 0;
			this.FLD_ThanNu_ThemVao_PhongNgu = 0;
			this.FLD_ThanNu_ThemVao_CongKich = 0;
			this.FLD_NhanVat_ThemVao_TrungDich = 0;
			this.FLD_NhanVat_ThemVao_NeTranh = 0;
			this.FLD_NhanVat_ThemVao_KhiCong = 0;
			this.FLD_NhanVat_ThemVao_GiaBanTiLePhanTram = 0.0;
			this.FLD_NhanVat_ThemVao_VoHuanThuHoach_SoLuongTiLePhanTram = 0.0;
			this.FLD_NhanVat_ThemVao_HapHonTiLe_TiLePhanTram = 0.0;
			this.FLD_NhanVat_ThemVao_HopThanh_XacXuatThanhCong_TiLePhanTram = 0.0;
			this.FLD_NhanVat_ThemVao_ThuHoachDuocTienTrongGame_TiLePhanTram = 0.0;
			this.FLD_NhanVat_ThemVao_PhanTramKinhNghiem = 0.0;
			this.FLD_Pet_ThemVao_PhanTramKinhNghiem = 0.0;
			this.FLD_NhanVat_ThemVao_XacXuatRotVatPham_TiLePhanTram = 0.0;
			this.FLD_NhanVat_ThemVao_PhanTramTraiNghiem = 0.0;
			this.FLD_NhanVat_ThemVao_LucPhongNguVoCong = 0.0;
			this.FLD_TrangBi_ThemVao_ThangThien_2VanVatHoiXuan = 0.0;
			this.FLD_TrangBi_ThemVao_ThangThien_2ThienQuanApDa = 0.0;
			this.FLD_TrangBi_ThemVao_ThangThien_2CungDoMatLo = 0.0;
			this.FLD_TrangBi_ThemVao_ThangThien_3HoaLong_ChiHoa = 0.0;
			this.FLD_TrangBi_ThemVao_ThangThien_1HoThan_CuongKhi = 0.0;
			this.FLD_TrangBi_ThemVao_ThangThien_1HoThanKhiGiap = 0.0;
			this.FLD_TrangBi_ThemVao_ThangThien_3NoYChiHoa = 0.0;
			this.FLD_TrangBi_ThemVao_ThangThien_2TamDamAnhNguyet = 0.0;
			this.FLD_TrangBi_ThemVao_ThangThien_2ThuanThuyThoiChu = 0.0;
			this.FLD_TrangBi_ThemVao_ThangThien_2ThienDiaDongTho = 0.0;
			this.FLD_TrangBi_ThemVao_ThangThien_2ThienMaHoThe = 0.0;
			this.FLD_TrangBi_ThemVao_ThangThien_2DiThoiViTien = 0.0;
			this.FLD_TrangBi_ThemVao_ThangThien_3HoaPhuongLamTrieu = 0.0;
			this.FLD_TrangBi_ThemVao_ThangThien_3MinhKinhChiThuy = 0.0;
			this.FLD_TrangBi_ThemVao_ThangThien_3NoiTucHanhTam = 0.0;
			this.FLD_TrangBi_ThemVao_ThangThien_3VoTinhDaKich = 0.0;
			this.FLD_TrangBi_ThemVao_ThangThien_3ThienNgoaiTamThi = 0.0;
			this.FLD_TrangBi_ThemVao_ThangThien_3DiNhuKhacCuong = 0.0;
			this.FLD_TrangBi_ThemVao_ThangThien_3TuDaThuCa = 0.0;
			this.FLD_TrangBi_ThemVao_ThangThien_4AiHongBienDa = 0.0;
			this.FLD_TrangBi_ThemVao_ThangThien_4DocXaXuatDong = 0.0;
			this.FLD_TrangBi_ThemVao_ThangThien_4HongNguyetCuongPhong = 0.0;
			this.FLD_TrangBi_ThemVao_ThangThien_4LietNhatViemViem = 0.0;
			this.FLD_TrangBi_ThemVao_ThangThien_4ManNguyetCuongPhong = 0.0;
			this.FLD_TrangBi_ThemVao_ThangThien_4VongMaiThiemHoa = 0.0;
			this.FLD_TrangBi_ThemVao_ThangThien_4HuyenTiChanMach = 0.0;
			this.FLD_TrangBi_ThemVao_ThangThien_4TruongHongQuanThien = 0.0;
			this.FLD_TrangBi_ThemVao_ThangThien_1BachBien_ThanHanh = 0.0;
			this.FLD_TrangBi_ThemVao_ThangThien_1DonXuatNghichCanh = 0.0;
			this.FLD_TrangBi_ThemVao_ThangThien_1PhiHoaDiemThuy = 0.0;
			this.FLD_TrangBi_ThemVao_ThangThien_1HanhPhongLongVu = 0.0;
			this.FLD_TrangBi_ThemVao_ThangThien_1KimChungCuongKhi = 0.0;
			this.FLD_TrangBi_ThemVao_ThangThien_1TuyetAnhXaHon = 0.0;
			this.FLD_TrangBi_ThemVao_ThangThien_1CuongPhongThienY = 0.0;
			this.FLD_TrangBi_ThemVao_ThangThien_1LucPhachHoaSon = 0.0;
			this.FLD_TrangBi_ThemVao_ThangThien_1PhaGiapThuHon = 0.0;
			this.FLD_TrangBi_ThemVao_ThangThien_1DaMaTrienThan = 0.0;
			this.FLD_TrangBi_ThemVao_ThangThien_1VanKhiHanhTam = 0.0;
			this.FLD_TrangBi_ThemVao_ThangThien_1VanKhi_LieuThuong = 0.0;
			this.FLD_TrangBi_ThemVao_ThangThien_1TruongHong_QuanNhat = 0.0;
			this.FLD_TrangBi_ThemVao_ThangThien_1ChinhBanBoiNguyen = 0.0;
			this.FLD_TrangBi_ThemVao_ThangThien_1DoatMenhLienHoan = 0.0;
			this.FLD_TrangBi_ThemVao_ThangThien_1DienQuangThachHoa = 0.0;
			this.FLD_TrangBi_ThemVao_ThangThien_1TinhIchCauTinh = 0.0;
			this.FLD_TrangBi_ThemVao_HopThanh_XacXuatThanhCong_TiLePhanTram = 0.0;
			this.FLD_TrangBi_ThemVao_ThuHoachDuocTienTrongGame_TiLePhanTram = 0.0;
			this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram = 0.0;
			this.FLD_TrangBi_CongKich_TyLePhanTram = 0.0;
			this.FLD_TrangBi_PhongNgu_TyLePhanTram = 0.0;
			this.FLD_TrangBi_LucPhongNguVoCong = 0.0;
			this.FLD_TrangBi_VoCong_LucPhongNgu_GiaTangTiLePhanTram = 0.0;
			this.FLD_TrangBi_ThemVao_GiamXuongTiLePhanTramCongKich = 0.0;
			this.FLD_TrangBi_ThemVao_GiamXuongTiLePhanTramPhongNgu = 0.0;
			this.FLD_TrangBi_ThemVao_TrungDichTiLePhanTram = 0.0;
			this.FLD_TrangBi_ThemVao_NeTranhTiLePhanTram = 0.0;
			this.FLD_TrangBi_ThemVao_Phan_NoKhi = 0;
			this.FLD_TrangBi_ThemVao_KhoiTao_XacSuat_PhanNo_BanDauTiLePhanTram = 0.0;
			this.FLD_TrangBi_ThemVao_TrungDocXacSuatTiLePhanTram = 0.0;
			this.FLD_TrangBi_GiamXuong_MucThuongTon = 0.0;
			this.FLD_TrangBi_ThemVao_MucThuongTon = 0;
			this.FLD_TrangBi_ThemVao_CongKich = 0;
			this.FLD_TrangBi_ThemVao_LaChan = 0;
			this.FLD_TrangBi_ThemVao_PhongNgu = 0;
			this.FLD_TrangBi_ThemVao_PhongNguNew = 0;
			this.FLD_TrangBi_ThemVao_TrungDich = 0;
			this.FLD_TrangBi_ThemVao_NeTranh = 0;
			this.FLD_TrangBi_ThemVao_KhiCong = 0;
			this.FLD_TrangBi_ThemVao_DoPhongNgu_CuongHoa = 0;
			this.FLD_TrangBi_ThemVao_VuKhi_CuongHoa = 0;
			this.FLD_TrangBi_ThemVao_PhanTramKinhNghiem = 0.0;
			this.FLD_TrangBi_ThemVao_TuVong_TonThat_KinhNghiem_GiamBot = 0.0;
			this.FLD_TrangBi_ThemVao_Tam = 0;
			this.FLD_TrangBi_ThemVao_The = 0;
			this.FLD_TrangBi_ThemVao_Luc = 0;
			this.FLD_TrangBi_ThemVao_Than = 0;
			this.FLD_TrangBi_ThemVao_ThucTinh = 0;
			this.FLD_TrangBi_ThemVao_KhiCong_0 = 0.0;
			this.FLD_TrangBi_ThemVao_KhiCong_1 = 0.0;
			this.FLD_TrangBi_ThemVao_KhiCong_2 = 0.0;
			this.FLD_TrangBi_ThemVao_KhiCong_3 = 0.0;
			this.FLD_TrangBi_ThemVao_KhiCong_4 = 0.0;
			this.FLD_TrangBi_ThemVao_KhiCong_5 = 0.0;
			this.FLD_TrangBi_ThemVao_KhiCong_6 = 0.0;
			this.FLD_TrangBi_ThemVao_KhiCong_7 = 0.0;
			this.FLD_TrangBi_ThemVao_KhiCong_8 = 0.0;
			this.FLD_TrangBi_ThemVao_KhiCong_9 = 0.0;
			this.FLD_TrangBi_ThemVao_KhiCong_10 = 0.0;
			this.FLD_TrangBi_ThemVao_KhiCong_11 = 0.0;
			this.FLD_NgayKiNiemKetHon = DateTime.Now;
			this.ThemVao_KinhNghiem_TanThu = 0.0;
			this.Check_Time_Online_BanThuong = DateTime.Now;
			this.FLD_TrangBi_ThemVao_GiamNeTranh_DoiThu = 0.0;
			this.WorldBoss_Point = 0;
			this.FLD_Player_ThienPhu = 0;
			this.FLD_TP_CongLuc_LV = 0;
			this.FLD_TP_CongLuc_LV = 0;
			this.FLD_TP_CongLuc_LV = 0;
			this.FLD_TP_CongLuc_LV = 0;
			this.FLD_TP_CongLuc_LV = 0;
			this.FLD_TP_CongLuc_LV = 0;
			this.FLD_TP_CongLuc_LV = 0;
			this.FLD_TP_CongLuc_LV = 0;
			this.NhanVat_ThemVao_ThienPhu_CongLuc = 0.0;
			this.NhanVat_ThemVao_ThienPhu_PhongThu = 0.0;
			this.NhanVat_ThemVao_ThienPhu_CLVC = 0.0;
			this.NhanVat_ThemVao_ThienPhu_ULPT = 0.0;
			this.NhanVat_ThemVao_ThienPhu_SinhMenh = 0.0;
			this.NhanVat_ThemVao_ThienPhu_NoiCong = 0.0;
			this.NhanVat_ThemVao_ThienPhu_ChinhXac = 0.0;
			this.NhanVat_ThemVao_ThienPhu_NeTranh = 0.0;
			this.Vip_Bonus_ATK = 0.0;
			this.Vip_Bonus_DEF = 0.0;
			this.Vip_Bonus_HP = 0.0;
			this.Vip_Bonus_MP = 0.0;
			this.Vip_Bonus_ACCURACY = 0.0;
			this.Vip_Bonus_EVASION = 0.0;
			this.Vip_Bonus_SKILLDEF = 0.0;
			this.Vip_Bonus_SKILLATK = 0.0;
			this.Vip_Bonus_Abilities = 0.0;
			this.Vip_Bonus_EXP = 0.0;
			this.Vip_Bonus_GOLD = 0.0;
			this.Vip_Bonus_DROP = 0.0;
			this.Vip_Bonus_LUCKY = 0.0;
			this.Vip_Bonus_SELLSHOP = 0.0;
			base.HanBaoQuan_ThienMaCuongHuyet = 0.0;
			base.HanBaoQuan_TruyCotHapNguyen = 0.0;
			base.HanBaoQuan_HoaLongVanDinh = 0.0;
			base.DAO_LienHoanPhiVu = 0.0;
			base.DAO_ThangThien_3_KhiCong_HoaLong_ChiHoa = 0.0;
			base.KIEM_PhaThien_NhatKiem = 0.0;
			base.THUONG_ThangThien_3_KhiCong_NoYChiHoa = 0.0;
			base.NhatKich_TriMang_TiLe = 0.0;
			base.DamHoaLien_ChieuThucTanPhap = 0.0;
			base.QuaiVat_PhanSatThuong_TiLe = 0.0;
			base.NguoiChoi_PhanSatThuong_Tile = 0.0;
			base.PhaGiap_TiLe = 0.0;
			base.DonKhi_DanDien = 0.0;
			base.ChanVu_TuyetKich = 0.0;
			base.AmAnh_TuyetSat = 0.0;
			base.LuuQuang_LoanVu = 0.0;
			base.KIEM_ThangThien_3_KhiCong_HoThan_CuongKhi = 0.0;
			base.KIEM_DiHoa_TiepMoc = 0.0;
			base.KIEM_HoiLieu_ThanPhap = 0.0;
			base.KIEM_NoHai_CuongLan = 0.0;
			base.KIEM_TrungQuan_NhatNo = 0.0;
			base.KIEM_VoKien_BatToi = 0.0;
			base.THUONG_VanKhi_LieuThuong = 0.0;
			base.THUONG_LinhGiapHoThan = 0.0;
			base.THUONG_CanKhonNaDi = 0.0;
			base.THUONG_CuongThanHangThe = 0.0;
			base.THUONG_ChuyenCongViThu = 0.0;
			base.TuHao_ChuyenCongViThu = 0.0;
			base.THUONG_MatNhatCuongVu = 0.0;
			base.CUNG_NhueLoiChiTien = 0.0;
			base.CUNG_LiepUngChiNhan = 0.0;
			base.CUNG_VoMinhAmThi = 0.0;
			base.CUNG_HoiLuuChanKhi = 0.0;
			base.CUNG_LuuTinhTamThi = 0.0;
			base.CUNG_TriMenhTuyetSat = 0.0;
			base.CUNG_TamThanNgungTu = 0.0;
			base.DAIPHU_VanKhiLieuTam = 0.0;
			base.DAIPHU_TruongCongKichLuc = 0.0;
			base.DAIPHU_ThaiCucTamPhap = 0.0;
			base.DAIPHU_DieuThuHoiXuan = 0.0;
			base.DAIPHU_ThanNongTienThuat = 0.0;
			base.DAIPHU_CuuThienChanKhi = 0.0;
			base.DAIPHU_ThangThien_2_KhiCong_VanVatHoiXuan = 0.0;
			base.DAIPHU_HapTinhDaiPhap = 0.0;
			base.NINJA_KinhKhaChiNo = 0.0;
			base.NINJA_TamHoaTuDinh = 0.0;
			base.NINJA_LienHoanPhiVu = 0.0;
			base.NINJA_TatSatNhatKich = 0.0;
			base.NINJA_TamThanNgungTu = 0.0;
			base.NINJA_TriThuTuyetMenh = 0.0;
			base.NINJA_TienPhatCheNhan = 0.0;
			base.NINJA_ThienChuVanThu = 0.0;
			base.NINJA_LienTieuDaiDa = 0.0;
			base.NINJA_KhoaiDaoLoanVu = 0.0;
			base.NINJA_NhatChieuTanSat = 0.0;
			base.NINJA_ThangThien_3_KhiCong_VoTinhDaKich = 0.0;
			base.CAMSU_CaoSonLuuThuy = 0.0;
			base.CAMSU_HanCungThuNguyet = 0.0;
			base.CAMSU_LoanPhuongHoaMinh = 0.0;
			base.CAMSU_MaiHoaTamLong = 0.0;
			base.CAMSU_ThanhTamPhoThien = 0.0;
			base.CAMSU_ThuGiangDaBac = 0.0;
			base.CAMSU_TieuTuongVuDa = 0.0;
			base.CAMSU_DuongQuanTamDiep = 0.0;
			base.CAMSU_DuongMinhXuanHieu = 0.0;
			base.CAMSU_NhacDuongTamTuy = 0.0;
			base.CAMSU_ChienMaBonDang = 0.0;
			base.CAMSU_TamHoaHuyen_XacXuat_XuatHien = 0.0;
			base.DamHoaLien_TrungQuan_NhatNo = 0.0;
			base.DamHoaLien_NoHai_CuongLan = 0.0;
			base.DamHoaLien_HoiLieu_ThanPhap = 0.0;
			base.DamHoaLien_TungHoanhVoSong = 0.0;
			base.DamHoaLien_DiHoa_TiepMoc = 0.0;
			base.DamHoaLien_HoThan_CuongKhi = 0.0;
			base.DamHoaLien_LienHoanPhiVu = 0.0;
			base.HanBaoQuan_ThangThien_1_KhiCong_HanhPhongLongVu = 0.0;
			base.HanBaoQuan_ThangThien_2_KhiCong_ThienMaHoThe = 0.0;
			base.HanBaoQuan_ThangThien_2_KhiCong_NoiTucHanhTam = 0.0;
			base.DAO_ThangThien_1_KhiCong_DonXuatNghichCanh = 0.0;
			base.KIEM_ThuaThang_TruyKich = 0.0;
			base.THUONG_ThangThien_1_KhiCong_PhaGiapThuHon = 0.0;
			base.CUNG_ThangThien_1_KhiCong_TuyetAnhXaHon = 0.0;
			base.DAIPHU_CuongYHoThe = 0.0;
			base.DAIPHU_ThangThien_1_KhiCong_HoThanKhiGiap = 0.0;
			base.NINJA_ThangThien_1_KhiCong_DaMaTrienThan = 0.0;
			base.ThangThien_1_KhiCong_LucPhachHoaSon = 0.0;
			base.ThangThien_1_KhiCong_TruongHong_QuanNhat = 0.0;
			base.ThangThien_1_KhiCong_KimChungCuongKhi = 0.0;
			base.ThangThien_1_KhiCong_VanKhiHanhTam = 0.0;
			base.ThangThien_1_KhiCong_ChinhBanBoiNguyen = 0.0;
			base.ThangThien_1_KhiCong_VanKhi_LieuThuong = 0.0;
			base.ThangThien_1_KhiCong_BachBien_ThanHanh = 0.0;
			base.ThangThien_1_KhiCong_CuongPhongThienY = 0.0;
			base.DAO_ThangThien_2_KhiCong_CungDoMatLo = 0.0;
			base.KIEM_ThangThien_2_KhiCong_ThienDiaDongTho = 0.0;
			base.THUONG_ThangThien_2_KhiCong_DiThoiViTien = 0.0;
			base.CUNG_ThangThien_2_KhiCong_ThienQuanApDa = 0.0;
			base.DAIPHU_VoTrungSinhHuu = 0.0;
			base.NINJA_ThangThien_2_KhiCong_ThuanThuyThoiChu = 0.0;
			base.CAMSU_ThangThien_1_KhiCong_PhiHoaDiemThuy = 0.0;
			base.CAMSU_ThangThien_2_KhiCong_TamDamAnhNguyet_Monster = 0.0;
			base.CAMSU_ThangThien_2_KhiCong_TamDamAnhNguyet_Player = 0.0;
			base.CAMSU_ThangThien_3_KhiCong_TuDaThuCa = 0.0;
			base.NINJA_DiNoHoanNo = 0.0;
			base.DAO_ManhLongSatTran = 0.0;
			base.KIEM_ThangThien_3_KhiCong_HoaPhuongLamTrieu = 0.0;
			base.THUONG_NoYChiHong = 0.0;
			base.CUNG_ThangThien_3_KhiCong_ThienNgoaiTamThi = 0.0;
			base.DAIPHU_ThangThien_3_KhiCong_MinhKinhChiThuy = 0.0;
			base.DamHoaLien_ThangThien_3_KhiCong_DiNhuKhacCuong = 0.0;
			base.DamHoaLien_ThangThien_3_KhiCong_HoaPhuongLamTrieu = 0.0;
			base.DamHoaLien_ThangThien_2_KhiCong_ThienDiaDongTho = 0.0;
			base.DamHoaLien_ThangThien_2_KhiCong_TungHoanhVoSong = 0.0;
			base.DamHoaLien_ThangThien_1_KhiCong_NoHai_CuongLan = 0.0;
			base.ThangThien_4_HongNguyetCuongPhong_VatLy = 0.0;
			base.ThangThien_4_HongNguyetCuongPhong_VoCong = 0.0;
			base.ThangThien_4_DocXaXuatDong_VatLy = 0.0;
			base.ThangThien_4_DocXaXuatDong_VoCong = 0.0;
			base.ThangThien_4_ManNguyetCuongPhong_VatLy = 0.0;
			base.ThangThien_4_ManNguyetCuongPhong_VoCong = 0.0;
			base.ThangThien_4_LietNhatViemViem_VatLy = 0.0;
			base.ThangThien_4_LietNhatViemViem_VoCong = 0.0;
			base.ThangThien_4_VongMaiThiemHoa = 0.0;
			base.ThangThien_4_HuyenTiChanMach_VatLy = 0.0;
			base.ThangThien_4_HuyenTiChanMach_VoCong = 0.0;
			base.ThangThien_4_TruongHongQuanThien_VatLy = 0.0;
			base.ThangThien_4_HuyenTiChanMach = 0.0;
			base.ThangThien_4_TruongHongQuanThien_VoCong = 0.0;
			base.ThangThien_4_AiHongBienDa_VatLy = 0.0;
			base.ThangThien_4_AiHongBienDa_VoCong = 0.0;
			base.ThangThien_5_TriTan = 0.0;
			base.ThangThien_5_PhaKhongTruyTinh = 0.0;
			base.ThangThien_5_MaHonChiLuc = 0.0;
			base.ThangThien_5_BatTu_ChiKhu = 0.0;
			base.ThangThien_5_KinhDaoHaiLang = 0.0;
			base.ThangThien_5_ThienMaChiLuc = 0.0;
			base.ThangThien_5_LongTraoTiemChiThu = 0.0;
			base.ThangThien_5_NhatChieuSatThan = 0.0;
			base.ThangThien_5_HinhDiYeuTuong = 0.0;
			base.ThangThien_5_ThienLyNhatKich = 0.0;
			base.ThangThien_5_DietTheCuongVu = 0.0;
			base.ThangThien_5_KinhThienDongDia = 0.0;
			base.ThangThien_5_HoaLongPhapChieu = 0.0;
			base.ThangThien_1_LangKinhToiLuyen = 0.0;
			base.ThangThien_2_SatTinhQuangPhu = 0.0;
			base.ThangThien_3_KyQuan_QuanHung = 0.0;
			this.NhanVat_WX_BUFF_SinhMenh = 0;
			this.NhanVat_WX_BUFF_CongKich = 0;
			this.NhanVat_WX_BUFF_PhongNgu = 0;
			this.NhanVat_WX_BUFF_NeTranh = 0;
			this.NhanVat_WX_BUFF_NoiCong = 0;
			this.NhanVat_WX_BUFF_TrungDich = 0;
			this.NhanVat_WX_BUFF_KhiCong = 0;
			base.CuongPhong_VanPha = 0.0;
			this.ThuongHaDieu_DemSo = 0;
			this.LowerRiverMonitor = 0;
			this.NgocLienHoan_DemSo = 0;
			this.FLD_CongKichTocDo = 100;
			this.StealthMode = 0;
			this.ExplosiveState = 0.0;
			this.NINJA_LienTieuDaiDa_SoLuong = 0.0;
			this.CloseUp = 0;
			this.ThangThienVoCong_DiemSo = 0;
			this.ThangThienLichLuyen_KinhNghiem = 0;
			this.ThangThienLichLuyen_TangKinhNghiemNhanDuoc_HienTai = 0;
			base.LuuTinhManThien = 0.0;
			base.CongPhaNhuocDiem = 0.0;
			base.KhongGiPhaNoi = 0.0;
			base.LangKinhToiLuyen = 0.0;
			base.TuHao_PhaHuyenCuongPhong = 0.0;
			base.KyQuan_QuanHung = 0.0;
			base.ThanNu_SatTinhNghiaHo = 10.0;
			base.ThanNu_SatTinhNghiaSat = 10.0;
			base.ThanNu_VanKhiHanhTam = 0.0;
			base.ThanNu_ThaiCucTamPhap = 0.0;
			base.ThanNu_ThanLucKichPhat = 0.0;
			base.ThanNu_SatTinhNghiaKhi = 0.0;
			base.ThanNu_TayTuyDichCan = 0.0;
			base.ThanNu_HacHoaManKhai = 0.0;
			base.ThanNu_TruongCongKichLuc = 0.0;
			base.ThanNu_HacHoaTapTrung = 0.0;
			base.ThanNu_ChanVu_TuyetKich = 0.0;
			base.ThanNu_VanDocBatXam = 0.0;
			base.ThanNu_PhanNoDieuTiet = 0.0;
			base.ThanNu_CoDocGiaiTru = 0.0;
			base.ThanNu_ThanLucBaoHo = 0.0;
			base.ThanNu_ThiDocBaoPhat = 0.0;
			this.Wait_Trade = 0;
			this.StartAuto = 0;
			this.ChongLagQuai = 0;
			this.NTC_ViTri = -1;
		}

		// Token: 0x06000F33 RID: 3891 RVA: 0x00053F44 File Offset: 0x00052144
		~PlayersBes()
		{
		}

		// Token: 0x06000F34 RID: 3892 RVA: 0x00171650 File Offset: 0x0016F850
		public PlayersBes(NetState netState_1)
		{
			this.Auto_DanhQuai_GiamSat_ThoiGian_Flag = 0;
			this.OffLine_TreoMay_VoCong_ID = 0;
			this.OffLine_TreoMay_CongKich_QuaiVat = 0;
			this.OffLine_TreoMay_BanDo = 101;
			this.OffLine_TreoMay_ToaDo_X = 0;
			this.OffLine_TreoMay_ToaDo_Y = 0;
			this.Auto_DanhQuai_HinhThuc = 0;
			this.Auto_Offline = false;
			this.Auto_DanhQuai_GiamSat_ThoiGian = DateTime.Now;
			this.Check_Kep_Skill = false;
			this.checkcomboskill_DamHoaLien = false;
			this.PhatDong_LoanPhuongHoaMinh = false;
			this.Player_VoDich = false;
			this.PKTuVong = false;
			this.ChayTron = false;
			this.TriggerMapMovementEvent = false;
			this.WhetherToUpdateTheConfiguration = false;
			this.Online = false;
			this.TrangBiThemVao_DoiQuai_PhongNgu = 0;
			this.TrangBiThemVao_DoiQuai_CongKich = 0;
			this.VuKhi_LucCongKich = 0;
			this.VuKhiTyLePhanTram_CongKichVoCong = 0.0;
			this.YPhuc_LucPhongNgu = 0;
			this.YPhuc_LucPhongNguVoCong_TiLePhanTram = 0.0;
			this.GiaoDichNhanVat_ID = 0;
			this.GiaoDichThaoTacD = 0;
			this.TempGameSecurityCode = string.Empty;
			this.StoreName = string.Empty;
			this.AnToan_MatMa_ThaoTacID = 0;
			this.WhetherTheSecurityCodeIsVerified = false;
			this.WhetherMarried = 0;
			this.HonNhan_NguoiDat_CauHoiDapAn = 2;
			this.GiaiTruQuanHe_Countdown = 0;
			this.NhanCuoiKhacChu = string.Empty;
			this.ClientSettings = string.Empty;
			this.HonorID_ = 0;
			this.PhaiChangMangTheoAoChang_HanhLy = false;
			this.NoKhi = false;
			this.Poisoning = false;
			this.NewMartialArtsCombos = new List<X_Vo_Cong_Loai>();
			this.SerList = new Dictionary<int, ServerList>(10);
			this.Ninja_BatDauPhanThuongKyNang = false;
			this.Ninja_PhanThuongTanCongVatLy = 0.0;
			this.Ninja_MaPhap_TanCong_TangThem = 0.0;
			this.NhanVoHuan_MoiNgay = 0;
			this.MatDi_VoHuan = 0;
			this.lastX = 0f;
			this.lastY = 0f;
			this.lastMAP = 101;
			this.AttackX = 0f;
			this.AttackY = 0f;
			this.NumberOfAttacks = 0;
			this.CurrentlyActiveSkill_ID = 0;
			this.NguongSo_NhipTim = 3;
			this.RemainingTimeOfTrainingMap = 0;
			this.ActivityMapRemainingTime = 0;
			this.NgungThanBaoChau_ViTri = -1;
			this.FLD_Pet_ThemVao_CongKich = 0;
			this.FLD_Pet_ThemVao_PhongNgu = 0;
			this.FLD_Pet_ThemVao_LonNhatHP = 0;
			this.CungPhatDong_TanCongNhom = false;
			this.HanBaoQuan_ThienMaCuongHuyet_LucCongKich = 0.0;
			this.HanBaoQuan_ThienMaCuongHuyet_XSoLan = 0;
			this.ThangThienKhiCong_CapDoVoCong = 0.0;
			this.FLD_loveDegreeLevel = 0;
			this.FLD_canYouSendFlowers = true;
			this.CurrentOperationType = 0;
			this.NhanVatKhoa_Chat = false;
			this.Khoa_ChatTyLeCaCuocNhanVat = 0;
			this.CharacterAdditionalCombatPower = 0;
			this.FLD_PhuThe_HoTro_ThemVao_DoPhongNguThuocTinh = 0;
			this.FLD_PhuThe_HoTro_ThemVao_VuKhiThuocTinh = 0;
			this.FLD_KetHonLeVat_ThemVaoThuocTinhThach = 0;
			this.GiaiTru_QuanHeThayTro_ThoiGian = DateTime.Parse("2012/12/12      12:12:12");
			this.MatDi_VoHuan = 0;
			this.VoHoang_ThongTe = 0;
			this.QuyenSu_KiemSoat_ComBo = 0;
			this.QuyenSu_Finish_ComBo = 0;
			this.QuyenSu_HoiTamNhatKich_UyLuc = 0.0;
			this.DanhSach_TruyenThu = new Dictionary<int, X_Nguoi_Truyen_Thu_Loai>();
			this.ThienDiaDongThoNhungLanNeTranh = 0;
			this.ThienDiaDongThoNeTranhTichLuyDame = 0;
			this.FLD_HonorID = 0;
			this.MartialArtsAttackPowerOfHusbandAndWifeMP = 0;
			this.MartialArtsAttackPowerOfHusbandAndWife = 0;
			this.StealthMode = 0;
			this.EquipmentDataVersion = 1;
			this.ComprehensiveWarehouseEquipmentDataVersion = 1;
			this.PKhmtime = DateTime.Now;
			this.TMJCtime = DateTime.Now;
			this.XThmtime = DateTime.Now;
			this.FBtime = DateTime.Now;
			this.CWhmtime = DateTime.Now;
			this.SThmtime = DateTime.Now;
			this.Time_OnlineNhanCash = DateTime.Now;
			this.Config = new ConfigClass();
			this.GiaoDich = new X_Giao_Dich_Loai();
			this.Client = netState_1;
			this.YeuHoaThanhThao = false;
			this.NpcList = new ThreadSafeDictionary<int, NpcClass>();
			this.ListOfGroundItems = new ThreadSafeDictionary<double, X_Mat_Dat_Vat_Pham_Loai>();
			this.ThoLinhPhu_ToaDo = new Hashtable();
			this.AttackList = new List<X_Cong_Kich_Loai>();
			this.NgocLienHoan = new List<int>();
			this.FLD_ThemVaoAiHongPhienDa_GioiHanHPCaoNhat = 0.0;
			this.CharactersToAddMax_HP = 0;
			this.CharactersToAddMax_MP = 0;
			this.CharacterIsBasicallyTheLargest_HP = 0;
			this.FLD_TrangBi_ThemVao_RecoveryMoney = 0;
			this.FLD_TrangBi_ThemVao_HP = 0;
			this.NhanVat_KhiCong_ThemVao_HP = 0;
			this.CharacterIsBasicallyTheLargest_MP = 0;
			this.CharacterIsBasicallyTheLargest_Barrier = 0;
			this.FLD_TrangBi_ThemVao_MP = 0;
			this.NhanVat_KhiCong_ThemVao_MP = 0;
			this.FLD_CongKichTocDo = 100;
			this.NhanVat_AP = 0;
			this.ExplosiveState = 0.0;
			this.NINJA_LienTieuDaiDa_SoLuong = 0.0;
			this.ThangThienVoCong_DiemSo = 0;
			this.TeamingStage = 0;
			this.SafeMode = 0;
			this.CurrentlyOperatingNPC = 0;
			this.TitleRanking = 0;
			this.WalkingStatus_id1 = 0;
			this.MartialTitleType = 0;
			this.NTC_ViTri = -1;
		}

		// Token: 0x06000F35 RID: 3893 RVA: 0x0017216C File Offset: 0x0017036C
		public bool GetSTQG(int int_109)
		{
			int count = this.ThangThienKhiCong.Count;
			X_Thang_Thien_Khi_Cong_Loai x_Thang_Thien_Khi_Cong_Loai;
			return this.ThangThienKhiCong != null && count != 0 && this.ThangThienKhiCong.TryGetValue(int_109, out x_Thang_Thien_Khi_Cong_Loai);
		}

		// Token: 0x06000F36 RID: 3894 RVA: 0x001721A8 File Offset: 0x001703A8
		public bool GetAddState(int int_109)
		{
			X_Them_Vao_Trang_Thai_Loai x_Them_Vao_Trang_Thai_Loai;
			return this.AppendStatusList != null && this.AppendStatusList.Count != 0 && this.AppendStatusList.TryGetValue(int_109, out x_Them_Vao_Trang_Thai_Loai);
		}

		// Token: 0x06000F37 RID: 3895 RVA: 0x001721E0 File Offset: 0x001703E0
		public bool GetAddStateNew(int int_109)
		{
			X_Them_Vao_Trang_Thai_New_Loai x_Them_Vao_Trang_Thai_New_Loai;
			return this.AppendStatusNewList != null && this.AppendStatusNewList.Count != 0 && this.AppendStatusNewList.TryGetValue(int_109, out x_Them_Vao_Trang_Thai_New_Loai);
		}

		// Token: 0x06000F38 RID: 3896 RVA: 0x00172218 File Offset: 0x00170418
		public bool GetAbnormalState(int int_109)
		{
			X_Di_Thuong_Trang_Thai_Loai x_Di_Thuong_Trang_Thai_Loai;
			return this.TrangThai_BatThuong != null && this.TrangThai_BatThuong.Count != 0 && this.TrangThai_BatThuong.TryGetValue(int_109, out x_Di_Thuong_Trang_Thai_Loai);
		}

		// Token: 0x06000F39 RID: 3897 RVA: 0x00172250 File Offset: 0x00170450
		public void KhiCongClear()
		{
			for (int i = 0; i < 12; i++)
			{
				this.KhiCong[i] = new X_Khi_Cong_Loai(new byte[4]);
			}
		}

		// Token: 0x06000F3A RID: 3898 RVA: 0x00005C43 File Offset: 0x00003E43
		public void NhiemVuClear()
		{
			this.NhiemVu = new Dictionary<int, X_Nhiem_Vu_Loai>();
		}

		// Token: 0x06000F3B RID: 3899 RVA: 0x00172284 File Offset: 0x00170484
		public void addFLD_ThemVaoTiLePhanTram_Attack(double double_264)
		{
			using (new Lock(this.thisLock, "addFLD_ThemVaoTiLePhanTram_CongKich"))
			{
				this.FLD_ThemVaoTiLePhanTram_CongKich += double_264;
			}
		}

		// Token: 0x06000F3C RID: 3900 RVA: 0x001722D4 File Offset: 0x001704D4
		public void delFLD_ThemVaoTiLePhanTram_Attack(double double_264)
		{
			using (new Lock(this.thisLock, "dllFLD_ThemVaoTiLePhanTram_CongKich"))
			{
				this.FLD_ThemVaoTiLePhanTram_CongKich -= double_264;
				bool flag = this.FLD_ThemVaoTiLePhanTram_CongKich < 0.0;
				if (flag)
				{
					this.FLD_ThemVaoTiLePhanTram_CongKich = 0.0;
				}
			}
		}

		// Token: 0x06000F3D RID: 3901 RVA: 0x00172348 File Offset: 0x00170548
		public void addFLD_ThemVaoTiLePhanTram_PhongNgu(double double_264)
		{
			using (new Lock(this.thisLock, "addFLD_ThemVaoTiLePhanTram_PhongNgu"))
			{
				this.FLD_ThemVaoTiLePhanTram_PhongNgu += double_264;
			}
		}

		// Token: 0x06000F3E RID: 3902 RVA: 0x00172398 File Offset: 0x00170598
		public void delFLD_ThemVaoTiLePhanTram_PhongNgu(double double_264)
		{
			using (new Lock(this.thisLock, "dllFLD_ThemVaoTiLePhanTram_PhongNgu"))
			{
				this.FLD_ThemVaoTiLePhanTram_PhongNgu -= double_264;
				bool flag = this.FLD_ThemVaoTiLePhanTram_PhongNgu < 0.0;
				if (flag)
				{
					this.FLD_ThemVaoTiLePhanTram_PhongNgu = 0.0;
				}
			}
		}

		// Token: 0x06000F3F RID: 3903 RVA: 0x0017240C File Offset: 0x0017060C
		public void addFLD_TrangBi_ThemVao_VuKhi_CuongHoa(int int_109)
		{
			using (new Lock(this.thisLock, "addFLD_TrangBi_ThemVao_VuKhi_CuongHoa"))
			{
				this.FLD_TrangBi_ThemVao_VuKhi_CuongHoa += int_109;
			}
		}

		// Token: 0x06000F40 RID: 3904 RVA: 0x0017245C File Offset: 0x0017065C
		public void delFLD_TrangBi_ThemVao_VuKhi_CuongHoa(int int_109)
		{
			using (new Lock(this.thisLock, "dllFLD_TrangBi_ThemVao_VuKhi_CuongHoa"))
			{
				this.FLD_TrangBi_ThemVao_VuKhi_CuongHoa -= int_109;
				bool flag = this.FLD_TrangBi_ThemVao_VuKhi_CuongHoa < 0;
				if (flag)
				{
					this.FLD_TrangBi_ThemVao_VuKhi_CuongHoa = 0;
				}
			}
		}

		// Token: 0x06000F41 RID: 3905 RVA: 0x001724C0 File Offset: 0x001706C0
		public void addFLD_TrangBi_ThemVao_DoPhongNgu_CuongHoa(int int_109)
		{
			using (new Lock(this.thisLock, "addFLD_TrangBi_ThemVao_DoPhongNgu_CuongHoa"))
			{
				this.FLD_TrangBi_ThemVao_DoPhongNgu_CuongHoa += int_109;
			}
		}

		// Token: 0x06000F42 RID: 3906 RVA: 0x00172510 File Offset: 0x00170710
		public void delFLD_TrangBi_ThemVao_DoPhongNgu_CuongHoa(int int_109)
		{
			using (new Lock(this.thisLock, "dllFLD_TrangBi_ThemVao_DoPhongNgu_CuongHoa"))
			{
				this.FLD_TrangBi_ThemVao_DoPhongNgu_CuongHoa -= int_109;
				bool flag = this.FLD_TrangBi_ThemVao_DoPhongNgu_CuongHoa < 0;
				if (flag)
				{
					this.FLD_TrangBi_ThemVao_DoPhongNgu_CuongHoa = 0;
				}
			}
		}

		// Token: 0x06000F43 RID: 3907 RVA: 0x00172574 File Offset: 0x00170774
		public bool KiemTraVatPhamHeThong(Itimesx itimesx_0)
		{
			bool flag = itimesx_0.ThuocTinhLoaiHinh != 0;
			if (flag)
			{
				bool flag2 = itimesx_0.ThuocTinhLoaiHinh == 1;
				if (flag2)
				{
					bool flag3 = World.VatPhamCaoNhatCongKichGiaTri != 0 && itimesx_0.ThuocTinhSoLuong >= World.VatPhamCaoNhatCongKichGiaTri;
					if (flag3)
					{
						return true;
					}
				}
				else
				{
					bool flag4 = itimesx_0.ThuocTinhLoaiHinh == 2;
					if (flag4)
					{
						bool flag5 = World.VatPhamCaoNhatPhongNguGiaTri != 0 && itimesx_0.ThuocTinhSoLuong >= World.VatPhamCaoNhatPhongNguGiaTri;
						if (flag5)
						{
							return true;
						}
					}
					else
					{
						bool flag6 = itimesx_0.ThuocTinhLoaiHinh == 3;
						if (flag6)
						{
							bool flag7 = World.VatPhamCaoNhatHPGiaTri != 0 && itimesx_0.ThuocTinhSoLuong >= World.VatPhamCaoNhatHPGiaTri;
							if (flag7)
							{
								return true;
							}
						}
						else
						{
							bool flag8 = itimesx_0.ThuocTinhLoaiHinh == 4;
							if (flag8)
							{
								bool flag9 = World.VatPhamCaoNhatNoiCongGiaTri != 0 && itimesx_0.ThuocTinhSoLuong >= World.VatPhamCaoNhatNoiCongGiaTri;
								if (flag9)
								{
									return true;
								}
							}
							else
							{
								bool flag10 = itimesx_0.ThuocTinhLoaiHinh == 5;
								if (flag10)
								{
									bool flag11 = World.VatPhamCaoNhatTrungDichGiaTri != 0 && itimesx_0.ThuocTinhSoLuong >= World.VatPhamCaoNhatTrungDichGiaTri;
									if (flag11)
									{
										return true;
									}
								}
								else
								{
									bool flag12 = itimesx_0.ThuocTinhLoaiHinh == 6;
									if (flag12)
									{
										bool flag13 = World.VatPhamCaoNhatNeTranhGiaTri != 0 && itimesx_0.ThuocTinhSoLuong >= World.VatPhamCaoNhatNeTranhGiaTri;
										if (flag13)
										{
											return true;
										}
									}
									else
									{
										bool flag14 = itimesx_0.ThuocTinhLoaiHinh == 7;
										if (flag14)
										{
											bool flag15 = World.VatPhamCaoNhatCongKichVoCongGiaTri != 0 && itimesx_0.ThuocTinhSoLuong >= World.VatPhamCaoNhatCongKichVoCongGiaTri;
											if (flag15)
											{
												return true;
											}
										}
										else
										{
											bool flag16 = itimesx_0.ThuocTinhLoaiHinh == 8;
											if (flag16)
											{
												bool flag17 = World.VatPhamCaoNhatKhiCongGiaTri != 0 && itimesx_0.ThuocTinhSoLuong >= World.VatPhamCaoNhatKhiCongGiaTri;
												if (flag17)
												{
													return true;
												}
											}
											else
											{
												bool flag18 = itimesx_0.ThuocTinhLoaiHinh == 9;
												if (flag18)
												{
													bool flag19 = World.VatPhamCaoNhatHopThanhGiaTri != 0 && itimesx_0.ThuocTinhSoLuong >= World.VatPhamCaoNhatHopThanhGiaTri;
													if (flag19)
													{
														return true;
													}
												}
												else
												{
													bool flag20 = itimesx_0.ThuocTinhLoaiHinh == 11 && World.VatPhamCaoNhatHopThanhGiaTri != 0 && itimesx_0.ThuocTinhSoLuong >= World.VatPhamCaoNhatPhongNguVoCongGiaTri;
													if (flag20)
													{
														return true;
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
			return false;
		}

		// Token: 0x06000F44 RID: 3908 RVA: 0x00005C51 File Offset: 0x00003E51
		public void Title(int int_109, string string_11, string string_12)
		{
			DBA.ExeSqlCommand(string.Format("UPDATE      TBL_ACCOUNT      SET      FLD_ZT={1},FLD_NAME='{2}'      WHERE      FLD_ID='{0}'", this.Userid, int_109, string_12), "rxjhaccount");
			this.Client.Dispose();
		}

		// Token: 0x06000F45 RID: 3909 RVA: 0x001727E8 File Offset: 0x001709E8
		public void KiemTraVatPhamHeThong(string string_11, ref X_Vat_Pham_Loai VatPhamCLass_0)
		{
			DateTime dateTime = new DateTime(1970, 1, 1, 8, 0, 0);
			bool flag = VatPhamCLass_0.FLD_DAY2 > VatPhamCLass_0.FLD_DAY1 && DateTime.Now.Subtract(dateTime).TotalSeconds > (double)VatPhamCLass_0.FLD_DAY2;
			if (flag)
			{
				this.HeThongNhacNho("Ngài có vật phẩm quá thời hạn[" + VatPhamCLass_0.DatDuocVatPhamTen_XungHao() + "], hệ thống đã xóa bỏ!", 9, "Trang bị hết hạn nhắc nhở");
				VatPhamCLass_0.VatPham_byte = new byte[73];
			}
			else
			{
				int kiemTraVatPham_BatHopPhap = World.KiemTraVatPham_BatHopPhap;
				bool flag2 = kiemTraVatPham_BatHopPhap != 1;
				if (flag2)
				{
					bool flag3 = kiemTraVatPham_BatHopPhap == 2;
					if (flag3)
					{
						VatPhamCLass_0.DatDuocVatPham_ThuocTinhPhuongThuc2(0, 0, this.UserName);
						X_Kiem_Tra_Thiet_Bi_Loai x_Kiem_Tra_Thiet_Bi_Loai;
						bool flag4 = World.KiemTraThietBiList.TryGetValue(VatPhamCLass_0.FLD_RESIDE2, out x_Kiem_Tra_Thiet_Bi_Loai) && this.KiemTraVatPhamHeThong2(VatPhamCLass_0, x_Kiem_Tra_Thiet_Bi_Loai);
						if (flag4)
						{
							string text = string.Format("SELECT  count(*)  FROM  Itme_Log  WHERE  ItmeId={0}", BitConverter.ToInt32(VatPhamCLass_0.ItemGlobal_ID, 0));
							int num;
							try
							{
								num = (int)DBA.GetDBValue_3(text, "WebDb");
							}
							catch
							{
								num = -1;
							}
							bool flag5 = num == 0;
							if (flag5)
							{
								Form1.WriteLine(77, string.Concat(new object[]
								{
									"非法VatPham  ",
									string_11,
									"  [",
									this.Userid,
									"]-[",
									this.UserName,
									"]  Position[",
									VatPhamCLass_0.VatPhamViTri,
									"]  编号[",
									BitConverter.ToInt32(VatPhamCLass_0.ItemGlobal_ID, 0),
									"]  VatPhamTen称[",
									VatPhamCLass_0.DatDuocVatPhamTen_XungHao(),
									"]  VatPhamSoLuong[",
									BitConverter.ToInt32(VatPhamCLass_0.VatPhamSoLuong, 0),
									"]  ThuocTinh:[",
									VatPhamCLass_0.FLD_MAGIC0,
									",",
									VatPhamCLass_0.FLD_MAGIC1,
									",",
									VatPhamCLass_0.FLD_MAGIC2,
									",",
									VatPhamCLass_0.FLD_MAGIC3,
									",",
									VatPhamCLass_0.FLD_MAGIC4,
									"]  KhoaLai[",
									VatPhamCLass_0.Vat_Pham_Khoa_Lai.ToString(),
									"]  魂[",
									VatPhamCLass_0.FLD_FJ_LowSoul,
									"]  TienHoa[",
									VatPhamCLass_0.FLD_FJ_TienHoa,
									"]"
								}));
								bool flag6 = World.KiemTraCacHoatDong_BatHopPhap == 1;
								if (flag6)
								{
									VatPhamCLass_0.VatPham_byte = new byte[World.KichThuoc_Cua1VatPham_TrongDatabase];
								}
								else
								{
									bool flag7 = World.KiemTraCacHoatDong_BatHopPhap == 2;
									if (flag7)
									{
										this.Title(72, this.Userid, "KiemTraCacHoatDong_BatHopPhap2-6");
									}
								}
							}
						}
					}
				}
				else
				{
					bool flag8 = World.KiemTraCacMuc_BatHopPhap || !VatPhamCLass_0.Vat_Pham_Khoa_Lai;
					if (flag8)
					{
						bool flag9 = VatPhamCLass_0.ThuocTinh1.ThuocTinhLoaiHinh != 0 && this.KiemTraVatPhamHeThong(VatPhamCLass_0.ThuocTinh1);
						if (flag9)
						{
							Form1.WriteLine(77, string.Concat(new object[]
							{
								"非法VatPham  ",
								string_11,
								"  [",
								this.Userid,
								"]-[",
								this.UserName,
								"]  Position[",
								VatPhamCLass_0.VatPhamViTri,
								"]  编号[",
								BitConverter.ToInt32(VatPhamCLass_0.ItemGlobal_ID, 0),
								"]  VatPhamTen称[",
								VatPhamCLass_0.DatDuocVatPhamTen_XungHao(),
								"]  VatPhamSoLuong[",
								BitConverter.ToInt32(VatPhamCLass_0.VatPhamSoLuong, 0),
								"]  ThuocTinh:[",
								VatPhamCLass_0.FLD_MAGIC0,
								",",
								VatPhamCLass_0.FLD_MAGIC1,
								",",
								VatPhamCLass_0.FLD_MAGIC2,
								",",
								VatPhamCLass_0.FLD_MAGIC3,
								",",
								VatPhamCLass_0.FLD_MAGIC4,
								"]"
							}));
							bool flag10 = World.KiemTraCacHoatDong_BatHopPhap == 1;
							if (flag10)
							{
								VatPhamCLass_0.VatPham_byte = new byte[World.KichThuoc_Cua1VatPham_TrongDatabase];
							}
							else
							{
								bool flag11 = World.KiemTraCacHoatDong_BatHopPhap == 2;
								if (flag11)
								{
									this.Title(72, this.Userid, "KiemTraCacHoatDong_BatHopPhap2-1");
								}
							}
						}
						else
						{
							bool flag12 = VatPhamCLass_0.ThuocTinh2.ThuocTinhLoaiHinh != 0 && this.KiemTraVatPhamHeThong(VatPhamCLass_0.ThuocTinh2);
							if (flag12)
							{
								Form1.WriteLine(77, string.Concat(new object[]
								{
									"非法VatPham  ",
									string_11,
									"  [",
									this.Userid,
									"]-[",
									this.UserName,
									"]  Position[",
									VatPhamCLass_0.VatPhamViTri,
									"]  编号[",
									BitConverter.ToInt32(VatPhamCLass_0.ItemGlobal_ID, 0),
									"]  VatPhamTen称[",
									VatPhamCLass_0.DatDuocVatPhamTen_XungHao(),
									"]  VatPhamSoLuong[",
									BitConverter.ToInt32(VatPhamCLass_0.VatPhamSoLuong, 0),
									"]  ThuocTinh:[",
									VatPhamCLass_0.FLD_MAGIC0,
									",",
									VatPhamCLass_0.FLD_MAGIC1,
									",",
									VatPhamCLass_0.FLD_MAGIC2,
									",",
									VatPhamCLass_0.FLD_MAGIC3,
									",",
									VatPhamCLass_0.FLD_MAGIC4,
									"]"
								}));
								bool flag13 = World.KiemTraCacHoatDong_BatHopPhap == 1;
								if (flag13)
								{
									VatPhamCLass_0.VatPham_byte = new byte[World.KichThuoc_Cua1VatPham_TrongDatabase];
								}
								else
								{
									bool flag14 = World.KiemTraCacHoatDong_BatHopPhap == 2;
									if (flag14)
									{
										this.Title(72, this.Userid, "KiemTraCacHoatDong_BatHopPhap2-2");
									}
								}
							}
							else
							{
								bool flag15 = VatPhamCLass_0.ThuocTinh3.ThuocTinhLoaiHinh != 0 && this.KiemTraVatPhamHeThong(VatPhamCLass_0.ThuocTinh3);
								if (flag15)
								{
									Form1.WriteLine(77, string.Concat(new object[]
									{
										"非法VatPham  ",
										string_11,
										"  [",
										this.Userid,
										"]-[",
										this.UserName,
										"]  Position[",
										VatPhamCLass_0.VatPhamViTri,
										"]  编号[",
										BitConverter.ToInt32(VatPhamCLass_0.ItemGlobal_ID, 0),
										"]  VatPhamTen称[",
										VatPhamCLass_0.DatDuocVatPhamTen_XungHao(),
										"]  VatPhamSoLuong[",
										BitConverter.ToInt32(VatPhamCLass_0.VatPhamSoLuong, 0),
										"]  ThuocTinh:[",
										VatPhamCLass_0.FLD_MAGIC0,
										",",
										VatPhamCLass_0.FLD_MAGIC1,
										",",
										VatPhamCLass_0.FLD_MAGIC2,
										",",
										VatPhamCLass_0.FLD_MAGIC3,
										",",
										VatPhamCLass_0.FLD_MAGIC4,
										"]"
									}));
									bool flag16 = World.KiemTraCacHoatDong_BatHopPhap == 1;
									if (flag16)
									{
										VatPhamCLass_0.VatPham_byte = new byte[World.KichThuoc_Cua1VatPham_TrongDatabase];
									}
									else
									{
										bool flag17 = World.KiemTraCacHoatDong_BatHopPhap == 2;
										if (flag17)
										{
											this.Title(72, this.Userid, "KiemTraCacHoatDong_BatHopPhap2-3");
										}
									}
								}
								else
								{
									bool flag18 = VatPhamCLass_0.ThuocTinh4.ThuocTinhLoaiHinh != 0 && this.KiemTraVatPhamHeThong(VatPhamCLass_0.ThuocTinh4);
									if (flag18)
									{
										Form1.WriteLine(77, string.Concat(new object[]
										{
											"非法VatPham  ",
											string_11,
											"  [",
											this.Userid,
											"]-[",
											this.UserName,
											"]  Position[",
											VatPhamCLass_0.VatPhamViTri,
											"]  编号[",
											BitConverter.ToInt32(VatPhamCLass_0.ItemGlobal_ID, 0),
											"]  VatPhamTen称[",
											VatPhamCLass_0.DatDuocVatPhamTen_XungHao(),
											"]  VatPhamSoLuong[",
											BitConverter.ToInt32(VatPhamCLass_0.VatPhamSoLuong, 0),
											"]  ThuocTinh:[",
											VatPhamCLass_0.FLD_MAGIC0,
											",",
											VatPhamCLass_0.FLD_MAGIC1,
											",",
											VatPhamCLass_0.FLD_MAGIC2,
											",",
											VatPhamCLass_0.FLD_MAGIC3,
											",",
											VatPhamCLass_0.FLD_MAGIC4,
											"]"
										}));
										bool flag19 = World.KiemTraCacHoatDong_BatHopPhap == 1;
										if (flag19)
										{
											VatPhamCLass_0.VatPham_byte = new byte[World.KichThuoc_Cua1VatPham_TrongDatabase];
										}
										else
										{
											bool flag20 = World.KiemTraCacHoatDong_BatHopPhap == 2;
											if (flag20)
											{
												this.Title(72, this.Userid, "KiemTraCacHoatDong_BatHopPhap2-4");
											}
										}
									}
									else
									{
										bool flag21 = VatPhamCLass_0.FLD_RESIDE2 != 1;
										bool flag23;
										if (flag21)
										{
											bool flag22 = VatPhamCLass_0.FLD_RESIDE2 != 4;
											if (flag22)
											{
												flag23 = false;
												goto IL_9FC;
											}
										}
										flag23 = VatPhamCLass_0.FLD_FJ_LowSoul >= World.VatPhamCaoNhatPhuHonGiaTri;
										IL_9FC:
										bool flag24 = flag23;
										if (flag24)
										{
											Form1.WriteLine(77, string.Concat(new object[]
											{
												"非法VatPham  ",
												string_11,
												"  [",
												this.Userid,
												"]-[",
												this.UserName,
												"]  Position[",
												VatPhamCLass_0.VatPhamViTri,
												"]  编号[",
												BitConverter.ToInt32(VatPhamCLass_0.ItemGlobal_ID, 0),
												"]  VatPhamTen称[",
												VatPhamCLass_0.DatDuocVatPhamTen_XungHao(),
												"]  VatPhamSoLuong[",
												BitConverter.ToInt32(VatPhamCLass_0.VatPhamSoLuong, 0),
												"]  ThuocTinh:[",
												VatPhamCLass_0.FLD_MAGIC0,
												",",
												VatPhamCLass_0.FLD_MAGIC1,
												",",
												VatPhamCLass_0.FLD_MAGIC2,
												",",
												VatPhamCLass_0.FLD_MAGIC3,
												",",
												VatPhamCLass_0.FLD_MAGIC4,
												"]"
											}));
											bool flag25 = World.KiemTraCacHoatDong_BatHopPhap == 1;
											if (flag25)
											{
												VatPhamCLass_0.VatPham_byte = new byte[World.KichThuoc_Cua1VatPham_TrongDatabase];
											}
											else
											{
												bool flag26 = World.KiemTraCacHoatDong_BatHopPhap == 2;
												if (flag26)
												{
													this.Title(72, this.Userid, "KiemTraCacHoatDong_BatHopPhap2-5");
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

		// Token: 0x06000F46 RID: 3910 RVA: 0x0017338C File Offset: 0x0017158C
		public bool KiemTraVatPhamHeThong2(X_Vat_Pham_Loai VatPhamCLass_0, X_Kiem_Tra_Thiet_Bi_Loai KiemTraThietBiClass_0)
		{
			return (KiemTraThietBiClass_0.VatPhamCaoNhatCongKichGiaTri != 0 && VatPhamCLass_0.VatPham_ThuocTinh_LucCongKich_GiaTang >= KiemTraThietBiClass_0.VatPhamCaoNhatCongKichGiaTri) || (KiemTraThietBiClass_0.VatPhamCaoNhatPhongNguGiaTri != 0 && VatPhamCLass_0.VatPham_ThuocTinh_LucPhongNgu_GiaTang >= KiemTraThietBiClass_0.VatPhamCaoNhatPhongNguGiaTri) || (KiemTraThietBiClass_0.VatPhamCaoNhatHPGiaTri != 0 && VatPhamCLass_0.VatPham_ThuocTinh_SinhMenhLuc_GiaTang >= KiemTraThietBiClass_0.VatPhamCaoNhatHPGiaTri) || (KiemTraThietBiClass_0.VatPhamCaoNhatNoiCongGiaTri != 0 && VatPhamCLass_0.VatPham_ThuocTinh_NoiCong_Luc_GiaTang >= KiemTraThietBiClass_0.VatPhamCaoNhatNoiCongGiaTri) || (KiemTraThietBiClass_0.VatPhamCaoNhatTrungDichGiaTri != 0 && VatPhamCLass_0.VatPham_ThuocTinh_TiLeChinhXac_GiaTang >= KiemTraThietBiClass_0.VatPhamCaoNhatTrungDichGiaTri) || (KiemTraThietBiClass_0.VatPhamCaoNhatNeTranhGiaTri != 0 && VatPhamCLass_0.VatPham_ThuocTinh_NeTranh_Suat_GiaTang >= KiemTraThietBiClass_0.VatPhamCaoNhatNeTranhGiaTri) || (KiemTraThietBiClass_0.VatPhamCaoNhatCongKichVoCongGiaTri != 0 && VatPhamCLass_0.VatPham_ThuocTinh_VoCong_LucCongKich >= KiemTraThietBiClass_0.VatPhamCaoNhatCongKichVoCongGiaTri) || (KiemTraThietBiClass_0.VatPhamCaoNhatKhiCongGiaTri != 0 && VatPhamCLass_0.VatPham_ThuocTinh_ToanBo_KhiCong_DangCap_GiaTang >= KiemTraThietBiClass_0.VatPhamCaoNhatKhiCongGiaTri) || (KiemTraThietBiClass_0.VatPhamCaoNhatPhuHonGiaTri != 0 && VatPhamCLass_0.FLD_FJ_LowSoul >= KiemTraThietBiClass_0.VatPhamCaoNhatPhuHonGiaTri);
		}

		// Token: 0x06000F47 RID: 3911 RVA: 0x00173478 File Offset: 0x00171678
		public void ReadOutTheBeastData(long long_5, Players players_0)
		{
			try
			{
				DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT      *      FROM      TBL_XWWL_Cw      WHERE      ItmeId      ={0}", long_5));
				bool flag = dbtoDataTable.Rows.Count > 0;
				if (flag)
				{
					this.CharacterBeast = new X_Linh_Thu_Loai(long_5, this.Client, dbtoDataTable, players_0);
					bool flag2 = this.CharacterBeast != null;
					if (flag2)
					{
						this.CharacterBeast.FullServiceID = this.CharacterBeastFullServiceID;
					}
					else
					{
						this.HeThongNhacNho("SpiritBeast召唤error,请联系管理员.");
					}
				}
				dbtoDataTable.Dispose();
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, string.Concat(new object[] { "ReadOutTheBeastDataerror      [", this.Userid, "][", this.UserName, "][", long_5, "]      ", ex.Message }));
			}
		}

		// Token: 0x06000F48 RID: 3912 RVA: 0x0017356C File Offset: 0x0017176C
		public double GetKhiCongBonusValue(int int_109, int int_110, int int_111)
		{
			try
			{
				foreach (X_Khi_Cong_Tang_Them_Thuoc_Tinh x_Khi_Cong_Tang_Them_Thuoc_Tinh in World.KhiCongTangThem.Values)
				{
					bool flag = x_Khi_Cong_Tang_Them_Thuoc_Tinh.FLD_JOB == int_109 && x_Khi_Cong_Tang_Them_Thuoc_Tinh.FLD_INDEX == int_110;
					if (flag)
					{
						return (int_111 == 0) ? x_Khi_Cong_Tang_Them_Thuoc_Tinh.FLD_BonusRateValuePerPoint1 : x_Khi_Cong_Tang_Them_Thuoc_Tinh.FLD_BonusRateValuePerPoint2;
					}
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, string.Concat(new string[] { "DatDuocKhiCongTangThem比率值error      [", this.Userid, "][", this.UserName, "]", ex.Message }));
			}
			return 0.0;
		}

		// Token: 0x06000F49 RID: 3913 RVA: 0x00173658 File Offset: 0x00171858
		public double GetThangthienkhicongBonusValue(int int_109)
		{
			try
			{
				X_Thang_Thien_Khi_Cong_Tong_Loai x_Thang_Thien_Khi_Cong_Tong_Loai;
				bool flag = World.ThangThienKhiCongList.TryGetValue(int_109, out x_Thang_Thien_Khi_Cong_Tong_Loai);
				if (flag)
				{
					return x_Thang_Thien_Khi_Cong_Tong_Loai.FLD_BonusRateValuePerPoint;
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, string.Concat(new string[] { "DatDuocThangThienKhiCongTangThem比率值error      [", this.Userid, "][", this.UserName, "]", ex.Message }));
			}
			return 0.0;
		}

		// Token: 0x06000F4A RID: 3914 RVA: 0x001736EC File Offset: 0x001718EC
		public double NhanChiSo_KhiCong_TuTrangBi(int index, int job)
		{
			int qigongPid = QigongOptionClass.GetQigongPid(index, job);
			bool flag = qigongPid != 0;
			double num2;
			if (flag)
			{
				double num = 0.0;
				bool flag2 = this.Item_Wear[11].GetVatPham_ID != 0L && this.Item_Wear[11].VatPham_ThuocTinh_NhietHuyetThach != "";
				if (flag2)
				{
					string[] array = this.Item_Wear[11].VatPham_ThuocTinh_NhietHuyetThach.Split(new char[] { ';' });
					for (int i = 0; i < array.Length; i++)
					{
						bool flag3 = array[i] != "";
						if (flag3)
						{
							string[] array2 = array[i].Split(new char[] { ',' });
							bool flag4 = int.Parse(array2[0]) == qigongPid;
							if (flag4)
							{
								num += double.Parse(array2[1]);
							}
							else
							{
								bool flag5 = MagicQigongClass.Check_KhiCongDungChung(qigongPid, int.Parse(array2[0]));
								if (flag5)
								{
									num += double.Parse(array2[1]);
								}
							}
						}
					}
				}
				bool flag6 = this.Item_Wear[13].GetVatPham_ID != 0L && this.Item_Wear[13].VatPham_ThuocTinh_NhietHuyetThach != "";
				if (flag6)
				{
					string[] array3 = this.Item_Wear[13].VatPham_ThuocTinh_NhietHuyetThach.Split(new char[] { ';' });
					for (int j = 0; j < array3.Length; j++)
					{
						bool flag7 = array3[j] != "";
						if (flag7)
						{
							string[] array4 = array3[j].Split(new char[] { ',' });
							bool flag8 = int.Parse(array4[0]) == qigongPid;
							if (flag8)
							{
								num += double.Parse(array4[1]);
							}
						}
					}
				}
				num2 = num;
			}
			else
			{
				num2 = 0.0;
			}
			return num2;
		}

		// Token: 0x06000F4B RID: 3915 RVA: 0x001738D8 File Offset: 0x00171AD8
		public double NhanChiSo_KhiCongTT_TuTrangBi(int index, int job)
		{
			int qigongPid = QigongOptionClass.GetQigongPid(index, job);
			bool flag = qigongPid != 0;
			double num2;
			if (flag)
			{
				double num = 0.0;
				bool flag2 = this.Item_Wear[11].GetVatPham_ID != 0L && this.Item_Wear[11].VatPham_ThuocTinh_NhietHuyetThach != "";
				if (flag2)
				{
					string[] array = this.Item_Wear[11].VatPham_ThuocTinh_NhietHuyetThach.Split(new char[] { ';' });
					for (int i = 0; i < array.Length; i++)
					{
						bool flag3 = array[i] != "";
						if (flag3)
						{
							string[] array2 = array[i].Split(new char[] { ',' });
							bool flag4 = int.Parse(array2[0]) == qigongPid;
							if (flag4)
							{
								num += double.Parse(array2[1]);
							}
						}
					}
				}
				bool flag5 = this.Item_Wear[13].GetVatPham_ID != 0L && this.Item_Wear[13].VatPham_ThuocTinh_NhietHuyetThach != "";
				if (flag5)
				{
					string[] array3 = this.Item_Wear[13].VatPham_ThuocTinh_NhietHuyetThach.Split(new char[] { ';' });
					for (int j = 0; j < array3.Length; j++)
					{
						bool flag6 = array3[j] != "";
						if (flag6)
						{
							string[] array4 = array3[j].Split(new char[] { ',' });
							bool flag7 = int.Parse(array4[0]) == qigongPid;
							if (flag7)
							{
								num += double.Parse(array4[1]);
							}
						}
					}
				}
				num2 = num;
			}
			else
			{
				num2 = 0.0;
			}
			return num2;
		}

		// Token: 0x06000F4C RID: 3916 RVA: 0x00173A9C File Offset: 0x00171C9C
		public double NhanGiaTri_TangRieng_CuaKhiCong(int int_109)
		{
			bool flag = int_109 <= 324;
			if (flag)
			{
				bool flag2 = int_109 <= 58;
				if (flag2)
				{
					switch (int_109)
					{
					case 0:
						return this.FLD_TrangBi_ThemVao_KhiCong_0;
					case 1:
						return this.FLD_TrangBi_ThemVao_KhiCong_1;
					case 2:
						return this.FLD_TrangBi_ThemVao_KhiCong_2;
					case 3:
						return this.FLD_TrangBi_ThemVao_KhiCong_3;
					case 4:
						return this.FLD_TrangBi_ThemVao_KhiCong_4;
					case 5:
						return this.FLD_TrangBi_ThemVao_KhiCong_5;
					case 6:
						return this.FLD_TrangBi_ThemVao_KhiCong_6;
					case 7:
						return this.FLD_TrangBi_ThemVao_KhiCong_7;
					case 8:
						return this.FLD_TrangBi_ThemVao_KhiCong_8;
					case 9:
						return this.FLD_TrangBi_ThemVao_KhiCong_9;
					case 10:
						return this.FLD_TrangBi_ThemVao_KhiCong_10;
					case 11:
						return this.FLD_TrangBi_ThemVao_KhiCong_11;
					case 12:
					case 14:
					case 15:
					case 16:
					case 17:
					case 18:
					case 19:
					case 20:
					case 21:
					case 22:
					case 23:
					case 24:
						break;
					case 13:
						return this.FLD_TrangBi_ThemVao_ThangThien_3HoaLong_ChiHoa;
					case 25:
						return this.FLD_TrangBi_ThemVao_ThangThien_1HoThan_CuongKhi;
					default:
					{
						bool flag3 = int_109 == 33;
						if (flag3)
						{
							return this.FLD_TrangBi_ThemVao_ThangThien_3NoYChiHoa;
						}
						bool flag4 = int_109 == 58;
						if (flag4)
						{
							return this.FLD_TrangBi_ThemVao_ThangThien_1HoThanKhiGiap;
						}
						break;
					}
					}
				}
				else
				{
					bool flag5 = int_109 == 150;
					if (flag5)
					{
						return this.FLD_TrangBi_ThemVao_ThangThien_2VanVatHoiXuan;
					}
					bool flag6 = int_109 == 170;
					if (flag6)
					{
						return this.FLD_TrangBi_ThemVao_ThangThien_3VoTinhDaKich;
					}
					switch (int_109)
					{
					case 310:
						return this.FLD_TrangBi_ThemVao_ThangThien_1DonXuatNghichCanh;
					case 311:
						return this.FLD_TrangBi_ThemVao_ThangThien_2CungDoMatLo;
					case 313:
						return this.FLD_TrangBi_ThemVao_ThangThien_4HongNguyetCuongPhong;
					case 314:
						return this.FLD_TrangBi_ThemVao_ThangThien_4DocXaXuatDong;
					case 321:
						return this.FLD_TrangBi_ThemVao_ThangThien_2ThienDiaDongTho;
					case 322:
						return this.FLD_TrangBi_ThemVao_ThangThien_3HoaPhuongLamTrieu;
					case 323:
						return this.FLD_TrangBi_ThemVao_ThangThien_4HongNguyetCuongPhong;
					case 324:
						return this.FLD_TrangBi_ThemVao_ThangThien_4DocXaXuatDong;
					}
				}
			}
			else
			{
				bool flag7 = int_109 <= 394;
				if (flag7)
				{
					switch (int_109)
					{
					case 330:
						return this.FLD_TrangBi_ThemVao_ThangThien_1PhaGiapThuHon;
					case 331:
						return this.FLD_TrangBi_ThemVao_ThangThien_2DiThoiViTien;
					case 332:
					case 335:
					case 336:
					case 337:
					case 338:
					case 339:
						break;
					case 333:
						return this.FLD_TrangBi_ThemVao_ThangThien_4HongNguyetCuongPhong;
					case 334:
						return this.FLD_TrangBi_ThemVao_ThangThien_4DocXaXuatDong;
					case 340:
						return this.FLD_TrangBi_ThemVao_ThangThien_1TuyetAnhXaHon;
					case 341:
						return this.FLD_TrangBi_ThemVao_ThangThien_2ThienQuanApDa;
					case 342:
						return this.FLD_TrangBi_ThemVao_ThangThien_3ThienNgoaiTamThi;
					case 343:
						return this.FLD_TrangBi_ThemVao_ThangThien_4ManNguyetCuongPhong;
					case 344:
						return this.FLD_TrangBi_ThemVao_ThangThien_4LietNhatViemViem;
					default:
						switch (int_109)
						{
						case 352:
							return this.FLD_TrangBi_ThemVao_ThangThien_3MinhKinhChiThuy;
						case 353:
							return this.FLD_TrangBi_ThemVao_ThangThien_4ManNguyetCuongPhong;
						case 354:
							return this.FLD_TrangBi_ThemVao_ThangThien_4VongMaiThiemHoa;
						default:
							switch (int_109)
							{
							case 370:
								return this.FLD_TrangBi_ThemVao_ThangThien_1DaMaTrienThan;
							case 371:
								return this.FLD_TrangBi_ThemVao_ThangThien_2ThuanThuyThoiChu;
							case 373:
								return this.FLD_TrangBi_ThemVao_ThangThien_4ManNguyetCuongPhong;
							case 374:
								return this.FLD_TrangBi_ThemVao_ThangThien_4LietNhatViemViem;
							case 380:
								return this.FLD_TrangBi_ThemVao_ThangThien_1LucPhachHoaSon;
							case 381:
								return this.FLD_TrangBi_ThemVao_ThangThien_1TruongHong_QuanNhat;
							case 382:
								return this.FLD_TrangBi_ThemVao_ThangThien_1KimChungCuongKhi;
							case 383:
								return this.FLD_TrangBi_ThemVao_ThangThien_1VanKhiHanhTam;
							case 384:
								return this.FLD_TrangBi_ThemVao_ThangThien_1ChinhBanBoiNguyen;
							case 385:
								return this.FLD_TrangBi_ThemVao_ThangThien_1VanKhi_LieuThuong;
							case 386:
								return this.FLD_TrangBi_ThemVao_ThangThien_1BachBien_ThanHanh;
							case 387:
								return this.FLD_TrangBi_ThemVao_ThangThien_1CuongPhongThienY;
							case 390:
								return this.FLD_TrangBi_ThemVao_ThangThien_1PhiHoaDiemThuy;
							case 391:
								return this.FLD_TrangBi_ThemVao_ThangThien_2TamDamAnhNguyet;
							case 392:
								return this.FLD_TrangBi_ThemVao_ThangThien_3TuDaThuCa;
							case 393:
								return this.FLD_TrangBi_ThemVao_ThangThien_4HongNguyetCuongPhong;
							case 394:
								return this.FLD_TrangBi_ThemVao_ThangThien_4HuyenTiChanMach;
							}
							break;
						}
						break;
					}
				}
				else
				{
					switch (int_109)
					{
					case 561:
						return this.FLD_TrangBi_ThemVao_ThangThien_1DoatMenhLienHoan;
					case 562:
						return this.FLD_TrangBi_ThemVao_ThangThien_1DienQuangThachHoa;
					case 563:
						return this.FLD_TrangBi_ThemVao_ThangThien_1TinhIchCauTinh;
					case 564:
						return this.FLD_TrangBi_ThemVao_ThangThien_4HongNguyetCuongPhong;
					case 565:
						return this.FLD_TrangBi_ThemVao_ThangThien_4DocXaXuatDong;
					default:
						switch (int_109)
						{
						case 600:
							return this.FLD_TrangBi_ThemVao_ThangThien_1HanhPhongLongVu;
						case 601:
							return this.FLD_TrangBi_ThemVao_ThangThien_2ThienMaHoThe;
						case 602:
							return this.FLD_TrangBi_ThemVao_ThangThien_3NoiTucHanhTam;
						case 603:
							return this.FLD_TrangBi_ThemVao_ThangThien_4TruongHongQuanThien;
						case 604:
							return this.FLD_TrangBi_ThemVao_ThangThien_4AiHongBienDa;
						default:
							switch (int_109)
							{
							case 700:
								return this.FLD_TrangBi_ThemVao_ThangThien_3DiNhuKhacCuong;
							case 701:
								return this.FLD_TrangBi_ThemVao_ThangThien_4TruongHongQuanThien;
							case 702:
								return this.FLD_TrangBi_ThemVao_ThangThien_4AiHongBienDa;
							}
							break;
						}
						break;
					}
				}
			}
			return 0.0;
		}

		// Token: 0x06000F4D RID: 3917 RVA: 0x001740DC File Offset: 0x001722DC
		public void UpdateKhiCong()
		{
			using (new Lock(this.thisLock, "UpdateKhiCong"))
			{
				this.NhanVat_KhiCong_ThemVao_HP = 0;
				this.NhanVat_KhiCong_ThemVao_MP = 0;
				this.FLD_NhanVat_KhiCong_CongKich = 0.0;
				this.FLD_NhanVat_KhiCong_PhongNgu = 0;
				this.FLD_NhanVat_KhiCong_TrungDich = 0;
				this.FLD_NhanVat_KhiCong_NeTranh = 0;
				this.FLD_NhanVat_ThemVaoTiLePhanTram_NeTranh = 0.0;
				this.FLD_ThemVaoTiLePhanTram_TrungDich = 0.0;
				this.FLD_NhanVat_KhiCong_TrongLuong = 0;
				this.FLD_NhanVat_KhiCong_LucCongKichVoCongGiaTang_TiLePhanTram = 0.0;
				this.FLD_NhanVat_KhiCong_VoCong_LucPhongNgu_GiaTangTiLePhanTram = 0.0;
				this.NhanVat_KhiCong_ThemVao_LucPhongNguVoCong = 0;
				int num = 0;
				int num2 = 0;
				double num3 = 0.0;
				double num4 = 0.0;
				int num20;
				for (int i = 0; i < 12; i = num20 + 1)
				{
					double num5 = 0.0;
					double num6 = 0.0;
					double num7 = 0.0;
					double num8 = 0.0;
					byte[] khiCong_byte = this.KhiCong[i].KhiCong_byte;
					bool flag = khiCong_byte[0] != byte.MaxValue && BitConverter.ToInt16(khiCong_byte, 0) > 0;
					if (flag)
					{
						double num9 = (double)BitConverter.ToInt16(khiCong_byte, 0);
						bool flag2 = num9 > 0.0;
						if (flag2)
						{
							double num10 = (num9 + this.NhanChiSo_KhiCong_TuTrangBi(i, this.Player_Job) + this.Total_Player_Bonus_Qigong) * (1.0 - this.ThamSo_ThanNu_GiamDiKhiCong);
							QigongOptionClass qigongOption = QigongOptionClass.GetQigongOption(this.Player_Job, i);
							bool flag3 = this.KhiCong[i].KhiCong_SoLuong > 0;
							if (flag3)
							{
								num5 = qigongOption.FLD_Chiso1;
								num6 = qigongOption.FLD_Chiso2;
								num7 = qigongOption.FLD_Bonus1;
								num8 = qigongOption.FLD_Bonus2;
							}
							bool flag4 = num10 != 0.0 && num10 > (double)World.GioiHanKhiCongDiemSo;
							if (flag4)
							{
								num10 = (double)World.GioiHanKhiCongDiemSo;
							}
							switch (this.Player_Job)
							{
							case 1:
								switch (i)
								{
								case 0:
								{
									double num11 = (double)this.FLD_CongKichThapNhat * (num7 / 100.0 + num10 * (num5 / 100.0)) / 2.0;
									bool flag5 = num11 < 1.0;
									if (flag5)
									{
										num11 = 1.0;
									}
									this.FLD_NhanVat_KhiCong_CongKich = (double)((int)(num11 + 0.5));
									break;
								}
								case 1:
									this.FLD_NhanVat_KhiCong_TrungDich = (int)((double)this.FLD_TrungDich * (num7 / 100.0 + num10 * (num5 / 100.0)));
									break;
								case 2:
									base.DAO_LienHoanPhiVu = num7 + num10 * num5;
									break;
								case 3:
									base.CuongPhong_VanPha = (num7 + num10 * num5) * 1000.0;
									break;
								case 4:
									this.FLD_NhanVat_KhiCong_PhongNgu = (int)((double)this.FLD_PhongNgu * (num7 / 100.0 + num10 * (num5 / 100.0)));
									this.NhanVat_KhiCong_ThemVao_HP = (int)(num7 + num10 * num6);
									break;
								case 5:
									base.PhaGiap_TiLe = num7 + num10 * num5;
									break;
								case 6:
									base.DonKhi_DanDien = num7 + num10 * num5;
									num4 = num7 + num10 * num5;
									num3 = num8 + num10 * num6;
									break;
								case 7:
									base.ChanVu_TuyetKich = num7 + num10 * num5;
									break;
								case 8:
									base.QuaiVat_PhanSatThuong_TiLe = num7 + num10 * num5;
									base.NguoiChoi_PhanSatThuong_Tile = num8 + num10 * num6;
									break;
								case 9:
									base.AmAnh_TuyetSat = num7 + num10 * num5;
									break;
								case 10:
									base.DAO_ManhLongSatTran = num7 + num10 * num5;
									break;
								case 11:
									base.LuuQuang_LoanVu = (num7 + num10 * num5) / 100.0;
									break;
								}
								break;
							case 2:
								switch (i)
								{
								case 0:
								{
									double num12 = (double)this.FLD_LonNhatCongKich * ((num7 + num10 * num5) / 100.0) / 2.0;
									bool flag6 = num12 < 1.0;
									if (flag6)
									{
										num12 = 1.0;
									}
									this.FLD_NhanVat_KhiCong_CongKich = (double)((int)(num12 + 0.5));
									break;
								}
								case 1:
									this.FLD_NhanVat_ThemVaoTiLePhanTram_NeTranh = num7 / 100.0 + num10 * (num5 / 100.0);
									break;
								case 2:
									base.KIEM_LienHoanPhiVu = num7 + num10 * num5;
									break;
								case 3:
									base.KIEM_PhaThien_NhatKiem = num7 / 100.0 + num10 * (num5 / 100.0);
									break;
								case 4:
									base.CuongPhong_VanPha = (num7 + num10 * num5) * 1000.0;
									break;
								case 5:
									base.KIEM_DiHoa_TiepMoc = num7 + num10 * num5;
									break;
								case 6:
									base.DonKhi_DanDien = num7 + num10 * num5;
									num4 = num7 + num10 * num5;
									num3 = num8 + num10 * num6;
									break;
								case 7:
									base.KIEM_NoHai_CuongLan = num7 + num10 * num5;
									break;
								case 8:
									base.KIEM_HoiLieu_ThanPhap = num7 + num10 * num5;
									this.FLD_NhanVat_KhiCong_LucCongKichVoCongGiaTang_TiLePhanTram = num8 / 100.0 + num10 * (num6 / 100.0);
									break;
								case 9:
									base.KIEM_VoKien_BatToi = num7 + num10 * num5;
									break;
								case 10:
									base.KIEM_ThuaThang_TruyKich = num10;
									break;
								case 11:
									base.KIEM_TrungQuan_NhatNo = num7 + num10 * num5;
									break;
								}
								break;
							case 3:
								switch (i)
								{
								case 0:
									this.FLD_NhanVat_KhiCong_PhongNgu = (int)(num7 + num10 * num5);
									break;
								case 1:
									base.THUONG_VanKhi_LieuThuong = num7 / 100.0 + num10 * (num5 / 100.0);
									break;
								case 2:
									base.THUONG_LienHoanPhiVu = num7 + num10 * num5;
									break;
								case 3:
									base.CuongPhong_VanPha = (num7 + num10 * num5) * 1000.0;
									break;
								case 4:
									this.NhanVat_KhiCong_ThemVao_HP = (int)(num7 + num10 * num5);
									break;
								case 5:
									base.THUONG_ChuyenCongViThu = num7 + num10 * num5;
									break;
								case 6:
									base.DonKhi_DanDien = num7 + num10 * num5;
									num4 = num7 + num10 * num5;
									num3 = num8 + num10 * num6;
									break;
								case 7:
									base.THUONG_CuongThanHangThe = num7 / 100.0 + num10 * (num5 / 100.0);
									break;
								case 8:
									this.FLD_NhanVat_KhiCong_LucCongKichVoCongGiaTang_TiLePhanTram = num7 / 100.0 + num10 * (num5 / 100.0);
									base.THUONG_LienHoanPhiVu *= 1.0 + (num8 / 100.0 + num10 * (num6 / 100.0));
									break;
								case 9:
									base.THUONG_MatNhatCuongVu = num7 / 100.0 + num10 * (num5 / 100.0);
									break;
								case 10:
									base.THUONG_NoYChiHong = num7 + num10 * num5;
									break;
								case 11:
									this.NhanVat_KhiCong_ThemVao_LucPhongNguVoCong = (int)(num7 + num10 * num5);
									break;
								}
								break;
							case 4:
								switch (i)
								{
								case 0:
									this.FLD_ThemVaoTiLePhanTram_TrungDich = num7 / 100.0 + num10 * (num5 / 100.0);
									break;
								case 1:
								{
									base.CUNG_LiepUngChiNhan = (double)((int)(num7 + num10 * num5));
									double num13 = (double)this.FLD_LonNhatCongKich * (num8 / 100.0 + num10 * (num6 / 100.0)) / 2.0;
									bool flag7 = num13 < 1.0;
									if (flag7)
									{
										num13 = 1.0;
									}
									num2 = (int)(num13 + 0.5);
									break;
								}
								case 2:
								{
									double num14 = (double)this.FLD_CongKichThapNhat * (num7 / 100.0 + num10 * (num5 / 100.0)) / 2.0;
									bool flag8 = num14 < 1.0;
									if (flag8)
									{
										num14 = 1.0;
									}
									num = (int)(num14 + 0.5);
									break;
								}
								case 3:
									base.CuongPhong_VanPha = (num7 + num10 * num5) * 1000.0;
									break;
								case 4:
									this.NhanVat_KhiCong_ThemVao_HP = (int)(num7 + num10 * num5);
									break;
								case 5:
									base.CUNG_NhueLoiChiTien = num7 + num10 * num5;
									break;
								case 6:
									base.DonKhi_DanDien = num7 + num10 * num5;
									num4 = num7 + num10 * num5;
									num3 = num8 + num10 * num6;
									break;
								case 7:
									base.CUNG_TamThanNgungTu = num7 + num10 * num5;
									break;
								case 8:
									base.CUNG_LuuTinhTamThi = num7 + num10 * num5;
									break;
								case 9:
									base.CUNG_HoiLuuChanKhi = (num7 + num10 * num5) * 1000.0;
									break;
								case 10:
									base.CUNG_VoMinhAmThi = num7 + num10 * num5;
									break;
								case 11:
									base.CUNG_TriMenhTuyetSat = num7 + num10 * num5;
									break;
								}
								this.FLD_NhanVat_KhiCong_CongKich = (double)(num2 + num);
								break;
							case 5:
								switch (i)
								{
								case 0:
									base.DAIPHU_VanKhiLieuTam = num7 / 100.0 + num10 * (num5 / 100.0);
									break;
								case 1:
									base.DAIPHU_ThaiCucTamPhap = num7 + num10 * num5;
									break;
								case 2:
									this.NhanVat_KhiCong_ThemVao_HP = (int)((num7 + num10 * num5) / 100.0 * (double)this.CharacterMax_HP);
									break;
								case 3:
									this.NhanVat_KhiCong_ThemVao_MP = (int)((num7 + num10 * num5) / 100.0 * (double)this.CharacterMax_MP);
									break;
								case 4:
									base.DAIPHU_DieuThuHoiXuan = num7 + num10 * num5;
									break;
								case 5:
									base.DAIPHU_TruongCongKichLuc = num7 / 100.0 + num10 * (num5 / 100.0);
									this.FLD_NhanVat_KhiCong_LucCongKichVoCongGiaTang_TiLePhanTram = base.DAIPHU_TruongCongKichLuc;
									break;
								case 6:
									base.DonKhi_DanDien = num7 + num10 * num5;
									num4 = num7 + num10 * num5;
									num3 = num8 + num10 * num6;
									break;
								case 7:
									base.ChanVu_TuyetKich = num7 + num10 * num5;
									break;
								case 8:
									base.DAIPHU_HapTinhDaiPhap = (num7 + num10 * num5) * 1000.0;
									break;
								case 9:
									base.DAIPHU_CuongYHoThe = num10;
									break;
								case 10:
									base.DAIPHU_VoTrungSinhHuu = num10;
									break;
								case 11:
									base.DAIPHU_CuuThienChanKhi = num10;
									break;
								}
								break;
							case 6:
								switch (i)
								{
								case 0:
								{
									double num15 = (double)this.FLD_CongKichThapNhat * (num8 / 100.0 + num10 * (num6 / 100.0)) / 2.0;
									bool flag9 = num15 < 1.0;
									if (flag9)
									{
										num15 = 1.0;
									}
									this.FLD_NhanVat_KhiCong_CongKich = (double)((int)(num15 + 0.5));
									base.NINJA_KinhKhaChiNo = num8 / 100.0 + num10 * (num6 / 100.0);
									break;
								}
								case 1:
									base.NINJA_TamHoaTuDinh = num7 + num10 * num5;
									break;
								case 2:
									base.NINJA_LienHoanPhiVu = num7 + num10 * num5;
									break;
								case 3:
									base.NINJA_TamThanNgungTu = num7 + num10 * num5;
									break;
								case 4:
									base.NINJA_TriThuTuyetMenh = num7 / 100.0 + num10 * (num5 / 100.0);
									break;
								case 5:
									base.NINJA_DiNoHoanNo = num7 + num10 * num5;
									break;
								case 6:
									base.DonKhi_DanDien = num7 + num10 * num5;
									num4 = num7 + num10 * num5;
									num3 = num8 + num10 * num6;
									break;
								case 7:
									base.NINJA_TienPhatCheNhan = num7 / 100.0 + num10 * (num5 / 100.0);
									break;
								case 8:
									base.NINJA_ThienChuVanThu = (num7 + num10 * num5) * 1000.0;
									break;
								case 9:
									base.NINJA_LienTieuDaiDa = num7 / 100.0 + num10 * (num5 / 100.0);
									break;
								case 10:
									base.NINJA_KhoaiDaoLoanVu = (num7 + num10 * num5) * 1000.0;
									break;
								case 11:
									base.NINJA_NhatChieuTanSat = num7 + num10 * num5;
									break;
								}
								break;
							case 7:
								switch (i)
								{
								case 0:
								{
									double num16 = (double)this.FLD_CongKichThapNhat * (num7 / 100.0 + num10 * (num5 / 100.0)) / 2.0;
									bool flag10 = num16 < 1.0;
									if (flag10)
									{
										num16 = 1.0;
									}
									this.FLD_NhanVat_KhiCong_CongKich = (double)((int)(num16 + 0.5));
									break;
								}
								case 1:
									this.NhanVat_KhiCong_ThemVao_HP = (int)(num7 + num10 * num5);
									break;
								case 2:
									this.NhanVat_KhiCong_ThemVao_MP = (int)((num7 + num10 * num5) / 100.0 * (double)this.CharacterMax_MP);
									break;
								case 3:
									this.FLD_NhanVat_KhiCong_PhongNgu = (int)(num7 + num10 * num5);
									this.NhanVat_KhiCong_ThemVao_LucPhongNguVoCong = (int)(num8 + num10 * num6);
									break;
								case 4:
									this.FLD_NhanVat_KhiCong_LucCongKichVoCongGiaTang_TiLePhanTram = num7 / 100.0 + num10 * (num5 / 100.0);
									break;
								case 5:
									base.CAMSU_CaoSonLuuThuy = num10;
									break;
								case 6:
									base.DonKhi_DanDien = num7 + num10 * num5;
									num4 = num7 + num10 * num5;
									num3 = num8 + num10 * num6;
									break;
								case 7:
									base.CAMSU_NhacDuongTamTuy = num10;
									break;
								case 8:
									base.CAMSU_MaiHoaTamLong = num7 + num10 * num5;
									break;
								case 9:
									base.CAMSU_LoanPhuongHoaMinh = num7 + num10 * num5;
									break;
								case 10:
									base.CAMSU_DuongMinhXuanHieu = num10;
									break;
								case 11:
									base.CAMSU_TieuTuongVuDa = num10;
									break;
								}
								break;
							case 8:
								switch (i)
								{
								case 0:
								{
									double num17 = (double)this.FLD_CongKichThapNhat * (num7 / 100.0 + num10 * (num5 / 100.0)) / 2.0;
									bool flag11 = num17 < 1.0;
									if (flag11)
									{
										num17 = 1.0;
									}
									this.FLD_NhanVat_KhiCong_CongKich = (double)((int)(num17 + 0.5));
									break;
								}
								case 1:
									this.FLD_NhanVat_KhiCong_TrungDich = (int)((double)this.FLD_TrungDich * (0.1 + (num7 + num10 * num5) / 100.0));
									break;
								case 2:
									base.HanBaoQuan_ThienMaCuongHuyet = num10;
									break;
								case 3:
									this.FLD_NhanVat_ThemVaoTiLePhanTram_NeTranh = 0.1 + (num7 + num10 * num5) / 100.0;
									break;
								case 4:
									base.CuongPhong_VanPha = (num7 + num10 * num5) * 1000.0;
									break;
								case 5:
									base.DonKhi_DanDien = num7 + num10 * num5;
									num4 = num7 + num10 * num5;
									num3 = num8 + num10 * num6;
									break;
								case 6:
									base.HanBaoQuan_TruyCotHapNguyen = num10;
									break;
								case 7:
									base.PhaGiap_TiLe = num7 + num10 * num5;
									break;
								case 8:
									base.ChanVu_TuyetKich = num7 + num10 * num5;
									break;
								case 9:
									base.HanBaoQuan_HoaLongVanDinh = (num7 + num10 * num5) * 1000.0;
									break;
								case 10:
									base.LuuQuang_LoanVu = (num7 + num10 * num5) / 100.0;
									break;
								case 11:
									base.AmAnh_TuyetSat = num7 + num10 * num5;
									break;
								}
								break;
							case 9:
								switch (i)
								{
								case 0:
								{
									double num18 = (double)this.FLD_LonNhatCongKich * ((num7 + num10 * num5) / 100.0) / 2.0;
									bool flag12 = num18 < 1.0;
									if (flag12)
									{
										num18 = 1.0;
									}
									this.FLD_NhanVat_KhiCong_CongKich = (double)((int)(num18 + 0.5));
									break;
								}
								case 1:
									this.FLD_NhanVat_ThemVaoTiLePhanTram_NeTranh = num7 / 100.0 + num10 * (num5 / 100.0);
									break;
								case 2:
									base.DamHoaLien_LienHoanPhiVu = num7 + num10 * num5;
									break;
								case 3:
									base.DamHoaLien_ChieuThucTanPhap = (num7 + num10 * num5) * 1000.0;
									break;
								case 4:
									base.CuongPhong_VanPha = (num7 + num10 * num5) * 1000.0;
									break;
								case 5:
									base.DonKhi_DanDien = num7 + num10 * num5;
									num4 = num7 + num10 * num5;
									num3 = num8 + num10 * num6;
									break;
								case 6:
									base.DamHoaLien_HoThan_CuongKhi = num7 + num10 * num5;
									break;
								case 7:
									base.DamHoaLien_DiHoa_TiepMoc = num7 + num10 * num5;
									break;
								case 8:
									base.DamHoaLien_TungHoanhVoSong = num7 + num10 * num5;
									break;
								case 9:
									base.DamHoaLien_HoiLieu_ThanPhap = num7 + num10 * num5;
									this.FLD_NhanVat_KhiCong_LucCongKichVoCongGiaTang_TiLePhanTram = (num8 + num10 * num6) / 100.0;
									break;
								case 10:
									base.DamHoaLien_NoHai_CuongLan = num7 + num10 * num5;
									break;
								case 11:
									base.DamHoaLien_TrungQuan_NhatNo = num7 + num10 * num5;
									break;
								}
								break;
							case 10:
								switch (i)
								{
								case 0:
									base.QuyenSu_CuongThanHangThe = num7 / 100.0 + num10 * (num5 / 100.0);
									break;
								case 1:
									base.THUONG_VanKhi_LieuThuong = num7 / 100.0 + num10 * (num5 / 100.0);
									break;
								case 2:
								{
									double num19 = (double)this.FLD_CongKichThapNhat * ((num7 + num10 * num5) / 100.0) / 2.0;
									bool flag13 = num19 < 1.0;
									if (flag13)
									{
										num19 = 1.0;
									}
									this.FLD_NhanVat_KhiCong_CongKich = (double)((int)(num19 + 0.5));
									break;
								}
								case 3:
									base.CuongPhong_VanPha = (num7 + num10 * num5) * 1000.0;
									break;
								case 4:
									this.NhanVat_KhiCong_ThemVao_LucPhongNguVoCong = (int)(num7 + num10 * num5);
									break;
								case 5:
									base.DonKhi_DanDien = num7 + num10 * num5;
									num4 = num7 + num10 * num5;
									num3 = num8 + num10 * num6;
									break;
								case 6:
									base.QuyenSu_MaXuThanhCham = (num7 + num10 * num5) / 100.0;
									break;
								case 7:
									base.QuyenSu_ThuyHoaNhatThe = (num7 + num10 * num5) / 100.0;
									break;
								case 8:
									base.QuyenSu_KimCuongBatHoai = num10;
									break;
								case 9:
									base.QuyenSu_ChuyenCongViThu = num7 + num10 * num5;
									break;
								case 10:
									base.QuyenSu_HoiTamNhatKich = num7 + num10 * num5;
									break;
								case 11:
									base.QuyenSu_MatNhatCuongVu = (num7 + num10 * num5) / 100.0;
									break;
								}
								break;
							case 11:
								switch (i)
								{
								case 0:
									base.MaiLieuChan_ChuongLucKichHoat = num10;
									break;
								case 1:
									base.MaiLieuChan_ChuongLucVanDung = num7 + num10 * num5;
									break;
								case 2:
									this.FLD_NhanVat_ThemVaoTiLePhanTram_NeTranh = num7 / 100.0 + num10 * (num5 / 100.0);
									break;
								case 3:
									base.MaiLieuChan_HuyenVuThanCong = num7 + num10 * num5;
									break;
								case 4:
									base.MaiLieuChan_HuyenVuDichChiDiem = num7 + num10 * num5;
									this.FLD_NhanVat_KhiCong_CongKich = (double)this.FLD_LonNhatCongKich * ((num8 + num10 * num6) / 100.0) / 2.0;
									break;
								case 5:
									base.DonKhi_DanDien = num7 + num10 * num5;
									num4 = num7 + num10 * num5;
									num3 = num8 + num10 * num6;
									break;
								case 6:
									base.MaiLieuChan_HuyenVuCuongKich = num7 + num10 * num5;
									break;
								case 7:
									this.FLD_NhanVat_KhiCong_LucCongKichVoCongGiaTang_TiLePhanTram = num7 / 100.0 + num10 * (num5 / 100.0);
									break;
								case 8:
									base.MaiLieuChan_ChuongLucKhoiPhuc = num7 + num10 * num5;
									break;
								case 9:
									base.MaiLieuChan_TatDoDichHoaThan = num7 + num10 * num5;
									break;
								case 10:
									base.MaiLieuChan_PhanNoBaoPhat = (num7 + num10 * num5) / 100.0;
									break;
								case 11:
									base.MaiLieuChan_HapHuyetTienKich = num7 + num10 * num5;
									break;
								}
								break;
							case 12:
								switch (i)
								{
								case 0:
									this.FLD_NhanVat_KhiCong_PhongNgu = (int)(num7 + num10 * num5);
									break;
								case 1:
									base.THUONG_VanKhi_LieuThuong = (num7 + num10 * num5) / 100.0;
									break;
								case 2:
									base.THUONG_LienHoanPhiVu = num7 + num10 * num5;
									break;
								case 3:
									this.NhanVat_KhiCong_ThemVao_HP = (int)(num7 + num10 * num5);
									break;
								case 4:
									base.CuongPhong_VanPha = (num7 + num10 * num5) * 1000.0;
									break;
								case 5:
									base.DonKhi_DanDien = num7 + num10 * num5;
									num4 = num7 + num10 * num5;
									num3 = num8 + num10 * num6;
									break;
								case 6:
									base.ChanVu_TuyetKich = num7 + num10 * num5;
									break;
								case 7:
								{
									base.LuuTinhManThien = num7 + num10 * num5;
									bool flag14 = this.Player_Job_leve == 3;
									if (flag14)
									{
										base.LuuTinhManThien += qigongOption.FLD_Hieuqua1;
									}
									else
									{
										bool flag15 = this.Player_Job_leve >= 4;
										if (flag15)
										{
											base.LuuTinhManThien += qigongOption.FLD_Hieuqua2;
										}
									}
									break;
								}
								case 8:
									this.FLD_NhanVat_KhiCong_LucCongKichVoCongGiaTang_TiLePhanTram = (num7 + num10 * num5) / 100.0;
									base.THUONG_LienHoanPhiVu *= 1.0 + (num8 + num10 * num6) / 100.0;
									break;
								case 9:
									base.TuHao_ChuyenCongViThu = num7 + num10 * num5;
									break;
								case 10:
									base.CongPhaNhuocDiem = num7 + num10 * num5;
									break;
								case 11:
									base.KhongGiPhaNoi = num7 + num10 * num5;
									break;
								}
								break;
							case 13:
								switch (i)
								{
								case 0:
									base.ThanNu_VanKhiHanhTam = (num7 + num10 * num5) / 100.0;
									break;
								case 1:
									base.ThanNu_ThaiCucTamPhap = num7 + num10 * num5;
									break;
								case 2:
									base.ThanNu_ThanLucKichPhat = (num7 + num10 * num5) / 100.0;
									this.KhiCong_ThemVao_PhongThu_QuaiVat = num8 + num10 * num6;
									break;
								case 3:
									base.ThanNu_SatTinhNghiaKhi = (num7 + num10 * num5) / 100.0;
									base.ThanNu_SatTinhNghiaSat = 10.0 + (num8 + num10 * num6);
									base.ThanNu_SatTinhNghiaHo = 10.0 + num10 * qigongOption.FLD_Hieuqua1;
									break;
								case 4:
									this.NhanVat_KhiCong_ThemVao_MP = (int)((num7 + num10 * num5) / 100.0 * (double)this.CharacterMax_MP);
									break;
								case 5:
									base.DonKhi_DanDien = num7 + num10 * num5;
									num4 = num7 + num10 * num5;
									num3 = num8 + num10 * num6;
									break;
								case 6:
									base.ThanNu_HacHoaManKhai = (num7 + num10 * num5) / 100.0;
									break;
								case 7:
									base.ThanNu_DieuThuHoiXuan = num7 + num10 * num5;
									break;
								case 8:
									base.ThanNu_TruongCongKichLuc = num7 / 100.0 + num10 * (num5 / 100.0);
									this.FLD_NhanVat_KhiCong_LucCongKichVoCongGiaTang_TiLePhanTram = base.ThanNu_TruongCongKichLuc;
									break;
								case 9:
									base.ThanNu_HacHoaTapTrung = num7 + num10 * num5;
									break;
								case 10:
									base.ThanNu_ChanVu_TuyetKich = num7 + num10 * num5;
									break;
								case 11:
									base.ThanNu_VanDocBatXam = num7 + num10 * num5;
									break;
								}
								break;
							}
						}
					}
					num20 = i;
				}
				bool flag16 = base.DonKhi_DanDien > 0.0;
				if (flag16)
				{
					int num21 = (int)((double)this.FLD_PhongNgu * num4 / 100.0);
					int num22 = (int)((double)this.FLD_PhongNgu * num3 / 100.0);
					this.NhanVat_KhiCong_ThemVao_HP += num22;
					this.NhanVat_KhiCong_ThemVao_LucPhongNguVoCong += num21;
				}
				try
				{
					bool flag17 = this.Player_Job_leve >= 6 && this.ThangThienKhiCong != null;
					if (flag17)
					{
						foreach (X_Thang_Thien_Khi_Cong_Loai x_Thang_Thien_Khi_Cong_Loai in this.ThangThienKhiCong.Values)
						{
							double num23 = 0.0;
							double num24 = 0.0;
							double num25 = 0.0;
							double num26 = 0.0;
							bool flag18 = x_Thang_Thien_Khi_Cong_Loai.KhiCong_SoLuong > 0;
							if (flag18)
							{
								double num27 = ((double)x_Thang_Thien_Khi_Cong_Loai.KhiCong_SoLuong + this.NhanChiSo_KhiCongTT_TuTrangBi(0, this.Player_Job) + this.Total_Player_Bonus_Qigong) * (1.0 - this.ThamSo_ThanNu_GiamDiKhiCong);
								AscQigongOptionClass qigongOption2 = AscQigongOptionClass.GetQigongOption(x_Thang_Thien_Khi_Cong_Loai.KhiCongID);
								bool flag19 = x_Thang_Thien_Khi_Cong_Loai.KhiCong_SoLuong > 0;
								if (flag19)
								{
									num23 = qigongOption2.FLD_Chiso1;
									num24 = qigongOption2.FLD_Chiso2;
									num25 = qigongOption2.FLD_Bonus1;
									num26 = qigongOption2.FLD_Bonus2;
								}
								bool flag20 = num27 != 0.0 && num27 > (double)World.GioiHanKhiCongDiemSo;
								if (flag20)
								{
									num27 = (double)World.GioiHanKhiCongDiemSo;
								}
								bool flag21 = x_Thang_Thien_Khi_Cong_Loai.KhiCongID >= 380 && x_Thang_Thien_Khi_Cong_Loai.KhiCongID <= 387;
								if (flag21)
								{
									switch (x_Thang_Thien_Khi_Cong_Loai.KhiCongID)
									{
									case 380:
										this.FLD_NhanVat_KhiCong_CongKich += (double)((int)((num25 + num27 * num23) / 2.0));
										break;
									case 381:
										this.FLD_NhanVat_KhiCong_CongKich += (double)((int)((num25 + num27 * num23) / 2.0));
										break;
									case 382:
										this.FLD_NhanVat_KhiCong_PhongNgu += (int)(num25 + num27 * num23);
										break;
									case 383:
										base.ThangThien_1_KhiCong_VanKhiHanhTam = num25 / 100.0 + num27 * (num23 / 100.0);
										break;
									case 384:
										this.NhanVat_KhiCong_ThemVao_HP += (int)(num25 + num27 * num23);
										break;
									case 385:
										base.ThangThien_1_KhiCong_VanKhi_LieuThuong = num25 / 100.0 + num27 * (num23 / 100.0);
										break;
									case 386:
										this.FLD_NhanVat_ThemVaoTiLePhanTram_NeTranh += num25 / 100.0 + num27 * (num23 / 100.0);
										break;
									case 387:
										base.ThangThien_1_KhiCong_CuongPhongThienY = num25 + num27 * num23;
										base.CuongPhong_VanPha += (num25 + num27 * num23) * 1000.0;
										break;
									}
								}
								switch (this.Player_Job)
								{
								case 1:
								{
									int khiCongID = x_Thang_Thien_Khi_Cong_Loai.KhiCongID;
									bool flag22 = khiCongID <= 314;
									if (flag22)
									{
										bool flag23 = khiCongID != 13;
										if (flag23)
										{
											switch (khiCongID)
											{
											case 310:
												base.DAO_ThangThien_1_KhiCong_DonXuatNghichCanh = num25 + num27 * num23;
												break;
											case 311:
												base.DAO_ThangThien_2_KhiCong_CungDoMatLo = num25 + num27 * num23;
												break;
											case 312:
												goto IL_2C07;
											case 313:
												goto IL_2B66;
											case 314:
												goto IL_2AD3;
											default:
												goto IL_2C07;
											}
										}
										else
										{
											base.DAO_ThangThien_3_KhiCong_HoaLong_ChiHoa = num25 / 100.0 + num27 * (num23 / 100.0);
										}
									}
									else
									{
										bool flag24 = khiCongID == 667;
										if (flag24)
										{
											goto IL_2D11;
										}
										bool flag25 = khiCongID != 679;
										if (flag25)
										{
											goto IL_2C07;
										}
										base.ThangThien_5_HoaLongPhapChieu = num25 + num27 * num23;
									}
									break;
								}
								case 2:
								{
									int khiCongID2 = x_Thang_Thien_Khi_Cong_Loai.KhiCongID;
									bool flag26 = khiCongID2 <= 324;
									if (flag26)
									{
										bool flag27 = khiCongID2 != 25;
										if (flag27)
										{
											switch (khiCongID2)
											{
											case 321:
												base.KIEM_ThangThien_2_KhiCong_ThienDiaDongTho = num25 / 100.0 + num27 * (num23 / 100.0);
												break;
											case 322:
												base.KIEM_ThangThien_3_KhiCong_HoaPhuongLamTrieu = num25 + num27 * num23;
												break;
											case 323:
												goto IL_2B66;
											case 324:
												goto IL_2AD3;
											default:
												goto IL_2C07;
											}
										}
										else
										{
											base.KIEM_ThangThien_3_KhiCong_HoThan_CuongKhi = num25 + num27 * num23;
										}
									}
									else
									{
										bool flag28 = khiCongID2 == 668;
										if (flag28)
										{
											goto IL_2D11;
										}
										bool flag29 = khiCongID2 != 680;
										if (flag29)
										{
											goto IL_2C07;
										}
										base.ThangThien_5_KinhThienDongDia = num25 + num27 * num23;
									}
									break;
								}
								case 3:
								{
									int khiCongID3 = x_Thang_Thien_Khi_Cong_Loai.KhiCongID;
									bool flag30 = khiCongID3 <= 334;
									if (flag30)
									{
										bool flag31 = khiCongID3 != 33;
										if (flag31)
										{
											switch (khiCongID3)
											{
											case 330:
												base.THUONG_ThangThien_1_KhiCong_PhaGiapThuHon = num25 + num27 * num23;
												break;
											case 331:
												base.THUONG_ThangThien_2_KhiCong_DiThoiViTien = num27;
												break;
											case 332:
												goto IL_2C07;
											case 333:
												goto IL_2B66;
											case 334:
												goto IL_2AD3;
											default:
												goto IL_2C07;
											}
										}
										else
										{
											base.THUONG_ThangThien_3_KhiCong_NoYChiHoa = num25 / 100.0 + num27 * (num23 / 100.0);
										}
									}
									else
									{
										bool flag32 = khiCongID3 == 669;
										if (flag32)
										{
											goto IL_2D11;
										}
										bool flag33 = khiCongID3 != 681;
										if (flag33)
										{
											goto IL_2C07;
										}
										base.ThangThien_5_DietTheCuongVu = num25 + num27 * num23;
									}
									break;
								}
								case 4:
								{
									int khiCongID4 = x_Thang_Thien_Khi_Cong_Loai.KhiCongID;
									switch (khiCongID4)
									{
									case 340:
										base.CUNG_ThangThien_1_KhiCong_TuyetAnhXaHon = num25 + num27 * num23;
										break;
									case 341:
										this.FLD_NhanVat_KhiCong_PhongNgu += (int)(num25 + num27 * num23);
										this.FLD_NhanVat_KhiCong_TrongLuong += (int)((double)this.TheTotalWeightOfTheCharacter * (num26 / 100.0 + num27 * (num24 / 100.0)));
										break;
									case 342:
										base.CUNG_ThangThien_3_KhiCong_ThienNgoaiTamThi = num25 + num27 * num23;
										break;
									case 343:
										goto IL_2C7E;
									case 344:
										goto IL_2C07;
									default:
									{
										bool flag34 = khiCongID4 == 670;
										if (flag34)
										{
											goto IL_2D11;
										}
										bool flag35 = khiCongID4 != 682;
										if (flag35)
										{
											goto IL_2C07;
										}
										base.ThangThien_5_ThienLyNhatKich = num25 + num27 * num23;
										break;
									}
									}
									break;
								}
								case 5:
								{
									int khiCongID5 = x_Thang_Thien_Khi_Cong_Loai.KhiCongID;
									bool flag36 = khiCongID5 <= 150;
									if (flag36)
									{
										bool flag37 = khiCongID5 != 58;
										if (flag37)
										{
											bool flag38 = khiCongID5 != 150;
											if (flag38)
											{
												goto IL_2C07;
											}
											base.DAIPHU_ThangThien_2_KhiCong_VanVatHoiXuan = num25 + num27 * num23;
										}
										else
										{
											this.FLD_NhanVat_KhiCong_PhongNgu += (int)((num25 / 100.0 + num27 * (num23 / 100.0)) * (double)this.FLD_NhanVatCoBan_PhongNgu);
										}
									}
									else
									{
										switch (khiCongID5)
										{
										case 352:
											base.DAIPHU_ThangThien_3_KhiCong_MinhKinhChiThuy = num25 + num27 * num23;
											break;
										case 353:
											goto IL_2C7E;
										case 354:
											base.ThangThien_4_VongMaiThiemHoa = num25 + num27 * num23;
											break;
										default:
										{
											bool flag39 = khiCongID5 == 671;
											if (flag39)
											{
												goto IL_2D11;
											}
											bool flag40 = khiCongID5 != 683;
											if (flag40)
											{
												goto IL_2C07;
											}
											base.ThangThien_5_HinhDiYeuTuong = num25 + num27 * num23;
											break;
										}
										}
									}
									break;
								}
								case 6:
								{
									int khiCongID6 = x_Thang_Thien_Khi_Cong_Loai.KhiCongID;
									bool flag41 = khiCongID6 <= 374;
									if (flag41)
									{
										bool flag42 = khiCongID6 != 170;
										if (flag42)
										{
											switch (khiCongID6)
											{
											case 370:
												base.NINJA_ThangThien_1_KhiCong_DaMaTrienThan = num25 + num27 * num23;
												break;
											case 371:
												base.NINJA_ThangThien_2_KhiCong_ThuanThuyThoiChu = num25 + num27 * num23;
												break;
											case 372:
											case 374:
												goto IL_2C07;
											case 373:
												goto IL_2C7E;
											default:
												goto IL_2C07;
											}
										}
										else
										{
											base.NINJA_ThangThien_3_KhiCong_VoTinhDaKich = num25 / 100.0 + num27 * num23 / 100.0;
										}
									}
									else
									{
										bool flag43 = khiCongID6 == 672;
										if (flag43)
										{
											goto IL_2D11;
										}
										bool flag44 = khiCongID6 != 684;
										if (flag44)
										{
											goto IL_2C07;
										}
										base.ThangThien_5_NhatChieuSatThan = num25 / 100.0 + num27 * num23 / 100.0;
									}
									break;
								}
								case 7:
								{
									int khiCongID7 = x_Thang_Thien_Khi_Cong_Loai.KhiCongID;
									switch (khiCongID7)
									{
									case 390:
										this.CamSu_KCTT1_TangThemSatThuong_KichLucCongThanh = num26 / 100.0 + num27 * num24 / 100.0;
										base.CAMSU_ThangThien_1_KhiCong_PhiHoaDiemThuy = num25 + num27 * num23;
										break;
									case 391:
										base.CAMSU_ThangThien_2_KhiCong_TamDamAnhNguyet_Monster = num25 + num27 * num23;
										base.CAMSU_ThangThien_2_KhiCong_TamDamAnhNguyet_Player = num26 + num27 * num24;
										break;
									case 392:
										base.CAMSU_ThangThien_3_KhiCong_TuDaThuCa = num25 / 100.0 + num27 * num23 / 100.0;
										break;
									case 393:
										goto IL_2B66;
									case 394:
										base.ThangThien_4_HuyenTiChanMach = num25 + num27 * num23;
										break;
									default:
									{
										bool flag45 = khiCongID7 == 673;
										if (flag45)
										{
											goto IL_2D11;
										}
										bool flag46 = khiCongID7 != 685;
										if (flag46)
										{
											goto IL_2C07;
										}
										base.ThangThien_5_LongTraoTiemChiThu = num25 + num27 * num23;
										break;
									}
									}
									break;
								}
								case 8:
								{
									int khiCongID8 = x_Thang_Thien_Khi_Cong_Loai.KhiCongID;
									switch (khiCongID8)
									{
									case 600:
										base.HanBaoQuan_ThangThien_1_KhiCong_HanhPhongLongVu = num25 + num27 * num23;
										break;
									case 601:
										base.HanBaoQuan_ThangThien_2_KhiCong_ThienMaHoThe = num25 + num27 * num23;
										break;
									case 602:
										base.HanBaoQuan_ThangThien_2_KhiCong_NoiTucHanhTam = num25 / 100.0 + num27 * num23 / 100.0;
										break;
									case 603:
										this.ThoiGian_TruongHongQuanThien = (int)AscQigongOptionClass.Get_HieuUng_Value(x_Thang_Thien_Khi_Cong_Loai.KhiCongID, 0) * 1000;
										base.ThangThien_4_TruongHongQuanThien_VatLy = num25 + num27 * num23;
										base.ThangThien_4_TruongHongQuanThien_VoCong = num26 + num27 * num24;
										break;
									case 604:
										this.ThoiGian_HongMinhBienDa = (int)AscQigongOptionClass.Get_HieuUng_Value(x_Thang_Thien_Khi_Cong_Loai.KhiCongID, 0) * 1000;
										base.ThangThien_4_AiHongBienDa_VatLy = num25 + num27 * num23;
										base.ThangThien_4_AiHongBienDa_VoCong = num26 + num27 * num24;
										break;
									default:
									{
										bool flag47 = khiCongID8 == 674;
										if (flag47)
										{
											goto IL_2D11;
										}
										bool flag48 = khiCongID8 != 686;
										if (flag48)
										{
											goto IL_2C07;
										}
										base.ThangThien_5_ThienMaChiLuc = num25 / 100.0 + num27 * num23 / 100.0;
										break;
									}
									}
									break;
								}
								case 9:
								{
									int khiCongID9 = x_Thang_Thien_Khi_Cong_Loai.KhiCongID;
									bool flag49 = khiCongID9 <= 322;
									if (flag49)
									{
										bool flag50 = khiCongID9 != 321;
										if (flag50)
										{
											bool flag51 = khiCongID9 != 322;
											if (flag51)
											{
												goto IL_2C07;
											}
											base.DamHoaLien_ThangThien_3_KhiCong_HoaPhuongLamTrieu = num25 + num27 * num23;
										}
										else
										{
											base.DamHoaLien_ThangThien_2_KhiCong_ThienDiaDongTho = num25 / 100.0 + num27 * (num23 / 100.0);
										}
									}
									else
									{
										bool flag52 = khiCongID9 == 675;
										if (flag52)
										{
											goto IL_2D11;
										}
										bool flag53 = khiCongID9 != 687;
										if (flag53)
										{
											switch (khiCongID9)
											{
											case 700:
												base.DamHoaLien_ThangThien_3_KhiCong_DiNhuKhacCuong = num25 + num27 * num23;
												this.UyLucBaVuongQuyDienGiap_GiamSatThuong = num26 / 100.0 + num27 * (num24 / 100.0);
												break;
											case 701:
												this.ThoiGian_TruongHongQuanThien = (int)AscQigongOptionClass.Get_HieuUng_Value(x_Thang_Thien_Khi_Cong_Loai.KhiCongID, 0) * 1000;
												base.ThangThien_4_TruongHongQuanThien_VatLy = num25 + num27 * num23;
												base.ThangThien_4_TruongHongQuanThien_VoCong = num26 + num27 * num24;
												break;
											case 702:
												this.ThoiGian_HongMinhBienDa = (int)AscQigongOptionClass.Get_HieuUng_Value(x_Thang_Thien_Khi_Cong_Loai.KhiCongID, 0) * 1000;
												base.ThangThien_4_AiHongBienDa_VatLy = num25 + num27 * num23;
												base.ThangThien_4_AiHongBienDa_VoCong = num26 + num27 * num24;
												break;
											default:
												goto IL_2C07;
											}
										}
										else
										{
											base.ThangThien_5_KinhDaoHaiLang = num25 + num27 * num23;
										}
									}
									break;
								}
								case 10:
								{
									int khiCongID10 = x_Thang_Thien_Khi_Cong_Loai.KhiCongID;
									switch (khiCongID10)
									{
									case 561:
										base.Quyen_ThangThien_1_KhiCong_DoatMenhLienHoan = num25 + num27 * num23;
										break;
									case 562:
										this.ThoiGian_DienQuangThachHoa = (int)AscQigongOptionClass.Get_HieuUng_Value(x_Thang_Thien_Khi_Cong_Loai.KhiCongID, 0) * 1000;
										base.Quyen_ThangThien_2_KhiCong_DienQuangThachHoa = num25 + num27 * num23;
										break;
									case 563:
										base.Quyen_ThangThien_3_KhiCong_TinhIchCauTinh = num25 / 100.0 + num27 * (num23 / 100.0);
										break;
									case 564:
										goto IL_2B66;
									case 565:
										goto IL_2AD3;
									default:
									{
										bool flag54 = khiCongID10 == 676;
										if (flag54)
										{
											goto IL_2D11;
										}
										bool flag55 = khiCongID10 != 688;
										if (flag55)
										{
											goto IL_2C07;
										}
										base.ThangThien_5_BatTu_ChiKhu = num25 + num27 * num23;
										break;
									}
									}
									break;
								}
								case 11:
								{
									int khiCongID11 = x_Thang_Thien_Khi_Cong_Loai.KhiCongID;
									bool flag56 = khiCongID11 <= 316;
									if (flag56)
									{
										bool flag57 = khiCongID11 != 315;
										if (flag57)
										{
											bool flag58 = khiCongID11 != 316;
											if (flag58)
											{
												goto IL_2C07;
											}
											base.MaiLieuChan_ThangThien_1_KhiCong_HuyenVuLoiDien = num25 + num27 * num23;
										}
										else
										{
											base.MaiLieuChan_ThangThien_3_KhiCong_QuySatNhan = num25 / 100.0 + num27 * (num23 / 100.0);
										}
									}
									else
									{
										switch (khiCongID11)
										{
										case 325:
											base.MaiLieuChan_ThangThien_2_KhiCong_HuyenVuTroChu = num25 + num27 * num23;
											break;
										case 326:
											goto IL_2C07;
										case 327:
											goto IL_2C7E;
										default:
										{
											bool flag59 = khiCongID11 == 677;
											if (flag59)
											{
												goto IL_2D11;
											}
											bool flag60 = khiCongID11 != 689;
											if (flag60)
											{
												goto IL_2C07;
											}
											base.ThangThien_5_MaHonChiLuc = num25 + num27 * num23;
											break;
										}
										}
									}
									break;
								}
								case 12:
								{
									int khiCongID12 = x_Thang_Thien_Khi_Cong_Loai.KhiCongID;
									switch (khiCongID12)
									{
									case 662:
										base.LangKinhToiLuyen = num25 + num27 * num23;
										break;
									case 663:
										base.TuHao_PhaHuyenCuongPhong = num25 + num27 * num23;
										break;
									case 664:
										base.KyQuan_QuanHung = num25 + num27 * num23;
										break;
									case 665:
										goto IL_2AD3;
									case 666:
										goto IL_2B66;
									default:
									{
										bool flag61 = khiCongID12 == 678;
										if (flag61)
										{
											goto IL_2D11;
										}
										bool flag62 = khiCongID12 != 690;
										if (flag62)
										{
											goto IL_2C07;
										}
										base.ThangThien_5_PhaKhongTruyTinh = num25 + num27 * num23;
										break;
									}
									}
									break;
								}
								case 13:
									switch (x_Thang_Thien_Khi_Cong_Loai.KhiCongID)
									{
									case 610:
										base.ThanNu_PhanNoDieuTiet = num25 + num27 * num23;
										break;
									case 611:
										base.ThanNu_CoDocGiaiTru = num25 + num27 * num23;
										break;
									case 612:
										base.ThanNu_ThanLucBaoHo = num25 + num27 * num23;
										break;
									case 613:
										goto IL_2C7E;
									case 614:
										base.ThangThien_4_VongMaiThiemHoa = num25 + num27 * num23;
										break;
									case 615:
										goto IL_2D11;
									case 616:
										base.ThanNu_ThiDocBaoPhat = num25 / 100.0 + num27 * num23 / 100.0;
										break;
									default:
										goto IL_2C07;
									}
									break;
								default:
									goto IL_2C07;
								}
								IL_2AC6:
								this.UpdateMartialArtsAndStatus();
								continue;
								IL_2AD3:
								bool flag63 = x_Thang_Thien_Khi_Cong_Loai.KhiCongID == 314 || x_Thang_Thien_Khi_Cong_Loai.KhiCongID == 324 || x_Thang_Thien_Khi_Cong_Loai.KhiCongID == 334 || x_Thang_Thien_Khi_Cong_Loai.KhiCongID == 665 || x_Thang_Thien_Khi_Cong_Loai.KhiCongID == 565;
								if (flag63)
								{
									this.ThoiGian_ThanhXaXuatDong = (int)AscQigongOptionClass.Get_HieuUng_Value(x_Thang_Thien_Khi_Cong_Loai.KhiCongID, 0) * 1000;
									base.ThangThien_4_DocXaXuatDong_VatLy = num25 + num27 * num23;
									base.ThangThien_4_DocXaXuatDong_VoCong = num26 + num27 * num24;
									goto IL_2AC6;
								}
								goto IL_2AC6;
								IL_2B66:
								bool flag64 = x_Thang_Thien_Khi_Cong_Loai.KhiCongID == 313 || x_Thang_Thien_Khi_Cong_Loai.KhiCongID == 323 || x_Thang_Thien_Khi_Cong_Loai.KhiCongID == 333 || x_Thang_Thien_Khi_Cong_Loai.KhiCongID == 393 || x_Thang_Thien_Khi_Cong_Loai.KhiCongID == 666 || x_Thang_Thien_Khi_Cong_Loai.KhiCongID == 564;
								if (flag64)
								{
									this.ThoiGian_HongNguyetCuongPhong = (int)AscQigongOptionClass.Get_HieuUng_Value(x_Thang_Thien_Khi_Cong_Loai.KhiCongID, 0) * 1000;
									base.ThangThien_4_HongNguyetCuongPhong_VatLy = num25 + num27 * num23;
									base.ThangThien_4_HongNguyetCuongPhong_VoCong = num26 + num27 * num24;
									goto IL_2AC6;
								}
								goto IL_2AC6;
								IL_2C07:
								bool flag65 = x_Thang_Thien_Khi_Cong_Loai.KhiCongID == 344 || x_Thang_Thien_Khi_Cong_Loai.KhiCongID == 374 || x_Thang_Thien_Khi_Cong_Loai.KhiCongID == 326;
								if (flag65)
								{
									this.ThoiGian_LietNhatViemViem = (int)AscQigongOptionClass.Get_HieuUng_Value(x_Thang_Thien_Khi_Cong_Loai.KhiCongID, 0) * 1000;
									base.ThangThien_4_LietNhatViemViem_VatLy = num25 + num27 * num23;
									base.ThangThien_4_LietNhatViemViem_VoCong = num26 + num27 * num24;
									goto IL_2AC6;
								}
								goto IL_2AC6;
								IL_2C7E:
								bool flag66 = x_Thang_Thien_Khi_Cong_Loai.KhiCongID == 343 || x_Thang_Thien_Khi_Cong_Loai.KhiCongID == 353 || x_Thang_Thien_Khi_Cong_Loai.KhiCongID == 373 || x_Thang_Thien_Khi_Cong_Loai.KhiCongID == 327 || x_Thang_Thien_Khi_Cong_Loai.KhiCongID == 613;
								if (flag66)
								{
									this.ThoiGian_ManNguyetCuongPhong = (int)AscQigongOptionClass.Get_HieuUng_Value(x_Thang_Thien_Khi_Cong_Loai.KhiCongID, 0) * 1000;
									base.ThangThien_4_ManNguyetCuongPhong_VatLy = num25 + num27 * num23;
									base.ThangThien_4_ManNguyetCuongPhong_VoCong = num26 + num27 * num24;
									goto IL_2AC6;
								}
								goto IL_2AC6;
								IL_2D11:
								bool flag67 = x_Thang_Thien_Khi_Cong_Loai.KhiCongID == 615 || x_Thang_Thien_Khi_Cong_Loai.KhiCongID == 667 || x_Thang_Thien_Khi_Cong_Loai.KhiCongID == 668 || x_Thang_Thien_Khi_Cong_Loai.KhiCongID == 669 || x_Thang_Thien_Khi_Cong_Loai.KhiCongID == 670 || x_Thang_Thien_Khi_Cong_Loai.KhiCongID == 671 || x_Thang_Thien_Khi_Cong_Loai.KhiCongID == 672 || x_Thang_Thien_Khi_Cong_Loai.KhiCongID == 673 || x_Thang_Thien_Khi_Cong_Loai.KhiCongID == 674 || x_Thang_Thien_Khi_Cong_Loai.KhiCongID == 675 || x_Thang_Thien_Khi_Cong_Loai.KhiCongID == 676 || x_Thang_Thien_Khi_Cong_Loai.KhiCongID == 677 || x_Thang_Thien_Khi_Cong_Loai.KhiCongID == 678;
								if (flag67)
								{
									base.ThangThien_5_TriTan = num25 + num27 * num23;
									goto IL_2AC6;
								}
								goto IL_2AC6;
							}
						}
					}
				}
				catch (Exception ex)
				{
					Form1.WriteLine(1, "计算ThangThienKhiCongerror" + ex.ToString());
				}
			}
		}

		// Token: 0x06000F4E RID: 3918 RVA: 0x00176F7C File Offset: 0x0017517C
		public void UpdateKhiCong_Old()
		{
			using (new Lock(this.thisLock, "UpdateKhiCong"))
			{
				this.NhanVat_KhiCong_ThemVao_HP = 0;
				this.NhanVat_KhiCong_ThemVao_MP = 0;
				this.FLD_NhanVat_KhiCong_CongKich = 0.0;
				this.FLD_NhanVat_KhiCong_PhongNgu = 0;
				this.FLD_NhanVat_KhiCong_TrungDich = 0;
				this.FLD_NhanVat_KhiCong_NeTranh = 0;
				this.FLD_NhanVat_ThemVaoTiLePhanTram_NeTranh = 0.0;
				this.FLD_ThemVaoTiLePhanTram_TrungDich = 0.0;
				this.FLD_NhanVat_KhiCong_TrongLuong = 0;
				this.FLD_NhanVat_KhiCong_LucCongKichVoCongGiaTang_TiLePhanTram = 0.0;
				this.FLD_NhanVat_KhiCong_VoCong_LucPhongNgu_GiaTangTiLePhanTram = 0.0;
				this.NhanVat_KhiCong_ThemVao_LucPhongNguVoCong = 0;
				for (int i = 0; i < 12; i++)
				{
					byte[] khiCong_byte = this.KhiCong[i].KhiCong_byte;
					bool flag = khiCong_byte[0] != byte.MaxValue && BitConverter.ToInt16(khiCong_byte, 0) > 0;
					if (flag)
					{
						double num = (double)BitConverter.ToInt16(khiCong_byte, 0);
						bool flag2 = num > 0.0;
						if (flag2)
						{
							double num2 = num + this.NhanGiaTri_TangRieng_CuaKhiCong(i) + this.Total_Player_Bonus_Qigong;
							double khiCongBonusValue = this.GetKhiCongBonusValue(this.Player_Job, i, 0);
							QigongOptionClass.GetQigongOption(this.Player_Job, i);
							switch (this.Player_Job)
							{
							case 1:
								switch (i)
								{
								case 0:
								{
									double num3 = (double)this.FLD_CongKichThapNhat * num2 * khiCongBonusValue / 100.0 / 2.0;
									bool flag3 = num3 < 1.0;
									if (flag3)
									{
										num3 = 1.0;
									}
									this.FLD_NhanVat_KhiCong_CongKich = (double)((int)(num3 + 0.5));
									break;
								}
								case 1:
									this.FLD_NhanVat_KhiCong_TrungDich = (int)((double)this.FLD_TrungDich * (0.1 + num2 * khiCongBonusValue));
									break;
								case 2:
									base.DAO_LienHoanPhiVu = 10.0 + num2 * khiCongBonusValue;
									break;
								case 3:
									base.CuongPhong_VanPha = num2 * khiCongBonusValue;
									break;
								case 4:
									this.FLD_NhanVat_KhiCong_PhongNgu = (int)((double)this.FLD_PhongNgu * num2 * khiCongBonusValue);
									this.NhanVat_KhiCong_ThemVao_HP = (int)(num2 * this.GetKhiCongBonusValue(this.Player_Job, i, 1));
									break;
								case 5:
									base.PhaGiap_TiLe = 5.0 + num2 * khiCongBonusValue;
									break;
								case 6:
									base.DonKhi_DanDien = num2 * khiCongBonusValue;
									break;
								case 7:
									base.ChanVu_TuyetKich = num2 * khiCongBonusValue;
									break;
								case 8:
									base.QuaiVat_PhanSatThuong_TiLe = 10.0 + num2 * khiCongBonusValue;
									base.NguoiChoi_PhanSatThuong_Tile = 3.0 + num2 * this.GetKhiCongBonusValue(this.Player_Job, i, 1);
									break;
								case 9:
									base.AmAnh_TuyetSat = 5.0 + num2 * khiCongBonusValue;
									break;
								case 10:
									base.DAO_ManhLongSatTran = num2 * khiCongBonusValue;
									break;
								case 11:
									base.LuuQuang_LoanVu = num2 * khiCongBonusValue;
									break;
								}
								break;
							case 2:
								switch (i)
								{
								case 0:
								{
									double num4 = (double)this.FLD_LonNhatCongKich * num2 * khiCongBonusValue / 100.0 / 5.0;
									bool flag4 = num4 < 1.0;
									if (flag4)
									{
										num4 = 1.0;
									}
									this.FLD_NhanVat_KhiCong_CongKich = (double)((int)(num4 + 0.5));
									break;
								}
								case 1:
									this.FLD_NhanVat_ThemVaoTiLePhanTram_NeTranh = 0.1 + num2 * khiCongBonusValue;
									break;
								case 2:
									base.KIEM_LienHoanPhiVu = 10.0 + num2 * khiCongBonusValue;
									break;
								case 3:
									base.KIEM_PhaThien_NhatKiem = num2 * khiCongBonusValue * 0.01;
									break;
								case 4:
									base.CuongPhong_VanPha = num2 * khiCongBonusValue;
									break;
								case 5:
									base.KIEM_DiHoa_TiepMoc = num2 * khiCongBonusValue;
									break;
								case 6:
									base.DonKhi_DanDien = num2 * khiCongBonusValue;
									break;
								case 7:
									base.KIEM_NoHai_CuongLan = num2 * khiCongBonusValue;
									break;
								case 8:
									base.KIEM_HoiLieu_ThanPhap = num2 * khiCongBonusValue;
									this.FLD_NhanVat_KhiCong_LucCongKichVoCongGiaTang_TiLePhanTram = num2 * this.GetKhiCongBonusValue(this.Player_Job, i, 1);
									break;
								case 9:
									base.KIEM_VoKien_BatToi = num2 * khiCongBonusValue;
									break;
								case 10:
									base.KIEM_ThuaThang_TruyKich = num2 * khiCongBonusValue;
									break;
								case 11:
									base.KIEM_TrungQuan_NhatNo = 5.0 + num2 * khiCongBonusValue;
									break;
								}
								break;
							case 3:
								switch (i)
								{
								case 0:
									this.FLD_NhanVat_KhiCong_PhongNgu = (int)(num2 * khiCongBonusValue);
									break;
								case 1:
									base.THUONG_VanKhi_LieuThuong = num2 * khiCongBonusValue + 0.1;
									break;
								case 2:
									base.THUONG_LienHoanPhiVu = 10.0 + num2 * khiCongBonusValue;
									break;
								case 3:
									base.CuongPhong_VanPha = num2 * khiCongBonusValue;
									break;
								case 4:
									this.NhanVat_KhiCong_ThemVao_HP = (int)(num2 * khiCongBonusValue);
									break;
								case 5:
									base.THUONG_ChuyenCongViThu = 5.0 + num2 * khiCongBonusValue;
									break;
								case 6:
									base.DonKhi_DanDien = num2 * khiCongBonusValue;
									break;
								case 7:
									base.THUONG_CuongThanHangThe = num2 * khiCongBonusValue;
									break;
								case 8:
									this.FLD_NhanVat_KhiCong_LucCongKichVoCongGiaTang_TiLePhanTram = num2 * khiCongBonusValue;
									base.THUONG_LienHoanPhiVu *= 1.0 + num2 * this.GetKhiCongBonusValue(this.Player_Job, i, 1);
									break;
								case 9:
									base.THUONG_MatNhatCuongVu = num2 * khiCongBonusValue;
									break;
								case 10:
									base.THUONG_NoYChiHong = num2 * khiCongBonusValue;
									break;
								case 11:
									this.FLD_NhanVat_KhiCong_VoCong_LucPhongNgu_GiaTangTiLePhanTram = num2 * khiCongBonusValue;
									break;
								}
								break;
							case 4:
								switch (i)
								{
								case 0:
									this.FLD_ThemVaoTiLePhanTram_TrungDich = num2 * khiCongBonusValue;
									break;
								case 1:
									base.CUNG_LiepUngChiNhan = (double)((int)(num2 * khiCongBonusValue));
									break;
								case 2:
								{
									double num5 = (double)this.FLD_CongKichThapNhat * num2 * khiCongBonusValue / 100.0 / 2.0;
									bool flag5 = num5 < 1.0;
									if (flag5)
									{
										num5 = 1.0;
									}
									this.FLD_NhanVat_KhiCong_CongKich = (double)((int)(num5 + 0.5));
									break;
								}
								case 3:
									base.CuongPhong_VanPha = num2 * khiCongBonusValue;
									break;
								case 4:
									this.NhanVat_KhiCong_ThemVao_HP = (int)(num2 * khiCongBonusValue);
									break;
								case 5:
									base.CUNG_NhueLoiChiTien = 5.0 + num2 * khiCongBonusValue;
									break;
								case 6:
									base.DonKhi_DanDien = num2 * khiCongBonusValue;
									break;
								case 7:
									base.CUNG_TamThanNgungTu = 10.0 + num2 * khiCongBonusValue;
									break;
								case 8:
									base.CUNG_LuuTinhTamThi = 10.0 + num2 * khiCongBonusValue;
									break;
								case 9:
									base.CUNG_HoiLuuChanKhi = num2 * khiCongBonusValue;
									break;
								case 10:
									base.CUNG_VoMinhAmThi = num2 * khiCongBonusValue;
									break;
								case 11:
									base.CUNG_TriMenhTuyetSat = 10.0 + num2 * khiCongBonusValue;
									break;
								}
								break;
							case 5:
								switch (i)
								{
								case 0:
									base.DAIPHU_VanKhiLieuTam = num2 * khiCongBonusValue;
									break;
								case 1:
									base.DAIPHU_ThaiCucTamPhap = num2 * khiCongBonusValue;
									break;
								case 2:
									this.NhanVat_KhiCong_ThemVao_HP = (int)(num2 * khiCongBonusValue / 100.0 * (double)this.CharacterMax_HP);
									break;
								case 3:
									this.NhanVat_KhiCong_ThemVao_MP = (int)(num2 * khiCongBonusValue / 100.0 * (double)this.CharacterMax_MP);
									break;
								case 4:
									base.DAIPHU_DieuThuHoiXuan = 10.0 + num2 * khiCongBonusValue;
									break;
								case 5:
									base.DAIPHU_TruongCongKichLuc = num2 * khiCongBonusValue;
									break;
								case 6:
									base.DonKhi_DanDien = num2 * khiCongBonusValue;
									break;
								case 7:
									base.ChanVu_TuyetKich = num2 * khiCongBonusValue;
									break;
								case 8:
									base.DAIPHU_HapTinhDaiPhap = num2 * khiCongBonusValue;
									break;
								case 9:
									base.DAIPHU_CuongYHoThe = num2 * khiCongBonusValue;
									break;
								case 10:
									base.DAIPHU_VoTrungSinhHuu = num2 * khiCongBonusValue;
									break;
								case 11:
									base.DAIPHU_CuuThienChanKhi = num2 * khiCongBonusValue;
									break;
								}
								break;
							case 6:
								switch (i)
								{
								case 0:
								{
									double num6 = (double)this.FLD_CongKichThapNhat * num2 * khiCongBonusValue / 100.0 / 2.0;
									bool flag6 = num6 < 1.0;
									if (flag6)
									{
										num6 = 1.0;
									}
									this.FLD_NhanVat_KhiCong_CongKich = (double)((int)(num6 + 0.5));
									base.NINJA_KinhKhaChiNo = num2 * this.GetKhiCongBonusValue(this.Player_Job, i, 1);
									break;
								}
								case 1:
									base.NINJA_TamHoaTuDinh = 10.0 + num2 * khiCongBonusValue;
									break;
								case 2:
									base.NINJA_LienHoanPhiVu = 10.0 + num2 * khiCongBonusValue;
									break;
								case 3:
									base.NINJA_TamThanNgungTu = 10.0 + num2 * khiCongBonusValue;
									break;
								case 4:
									base.NINJA_TriThuTuyetMenh = num2 * khiCongBonusValue;
									break;
								case 5:
									base.NINJA_DiNoHoanNo = num2 * khiCongBonusValue;
									break;
								case 6:
									base.DonKhi_DanDien = num2 * khiCongBonusValue;
									break;
								case 7:
									base.NINJA_TienPhatCheNhan = num2 * khiCongBonusValue;
									break;
								case 8:
									base.NINJA_ThienChuVanThu = num2 * khiCongBonusValue;
									break;
								case 9:
									base.NINJA_LienTieuDaiDa = num2 * khiCongBonusValue;
									break;
								case 10:
									base.NINJA_KhoaiDaoLoanVu = num2 * khiCongBonusValue;
									break;
								case 11:
									base.NINJA_NhatChieuTanSat = num2 * khiCongBonusValue;
									break;
								}
								break;
							case 7:
								switch (i)
								{
								case 0:
								{
									double num7 = (double)this.FLD_LonNhatCongKich * num2 * khiCongBonusValue / 100.0 / 5.0;
									bool flag7 = num7 < 1.0;
									if (flag7)
									{
										num7 = 1.0;
									}
									this.FLD_NhanVat_KhiCong_CongKich = (double)((int)(num7 + 0.5));
									break;
								}
								case 1:
									this.NhanVat_KhiCong_ThemVao_HP = (int)(num2 * khiCongBonusValue);
									break;
								case 2:
									this.NhanVat_KhiCong_ThemVao_MP = (int)(num2 * khiCongBonusValue / 100.0 * (double)this.CharacterMax_MP);
									break;
								case 3:
									this.FLD_NhanVat_KhiCong_PhongNgu = (int)(num2 * khiCongBonusValue);
									this.NhanVat_KhiCong_ThemVao_LucPhongNguVoCong = (int)(num2 * this.GetKhiCongBonusValue(this.Player_Job, i, 1));
									this.FLD_NhanVat_KhiCong_VoCong_LucPhongNgu_GiaTangTiLePhanTram = (double)this.NhanVat_KhiCong_ThemVao_LucPhongNguVoCong * (1.0 - World.TyLePhanTram_PhongNguVoCong) * 0.01;
									break;
								case 4:
									this.FLD_NhanVat_KhiCong_LucCongKichVoCongGiaTang_TiLePhanTram = num2 * khiCongBonusValue;
									break;
								case 5:
									base.CAMSU_CaoSonLuuThuy = num2 * khiCongBonusValue;
									break;
								case 6:
									base.DonKhi_DanDien = num2 * khiCongBonusValue;
									break;
								case 7:
									base.CAMSU_NhacDuongTamTuy = num2 * khiCongBonusValue;
									break;
								case 8:
									base.CAMSU_MaiHoaTamLong = num2 * khiCongBonusValue;
									break;
								case 9:
									base.CAMSU_LoanPhuongHoaMinh = num2 * khiCongBonusValue;
									break;
								case 10:
									base.CAMSU_DuongMinhXuanHieu = num2 * khiCongBonusValue;
									break;
								case 11:
									base.CAMSU_TieuTuongVuDa = num2 * khiCongBonusValue;
									break;
								}
								break;
							case 8:
								switch (i)
								{
								case 0:
								{
									double num8 = (double)this.FLD_CongKichThapNhat * num2 * khiCongBonusValue / 100.0 / 2.0;
									bool flag8 = num8 < 1.0;
									if (flag8)
									{
										num8 = 1.0;
									}
									this.FLD_NhanVat_KhiCong_CongKich = (double)((int)(num8 + 0.5));
									break;
								}
								case 1:
									this.FLD_NhanVat_KhiCong_TrungDich = (int)((double)this.FLD_TrungDich * (0.1 + num2 * khiCongBonusValue));
									break;
								case 2:
									this.FLD_NhanVat_ThemVaoTiLePhanTram_NeTranh = 0.1 + num2 * khiCongBonusValue;
									break;
								case 3:
									base.CuongPhong_VanPha = num2 * khiCongBonusValue;
									break;
								case 4:
									base.HanBaoQuan_ThienMaCuongHuyet = num2 * khiCongBonusValue;
									break;
								case 5:
									base.HanBaoQuan_TruyCotHapNguyen = num2 * khiCongBonusValue;
									break;
								case 6:
									base.DonKhi_DanDien = num2 * khiCongBonusValue;
									break;
								case 7:
									base.PhaGiap_TiLe = 5.0 + num2 * khiCongBonusValue;
									break;
								case 8:
									base.ChanVu_TuyetKich = num2 * khiCongBonusValue;
									break;
								case 9:
									base.HanBaoQuan_HoaLongVanDinh = num2 * khiCongBonusValue;
									break;
								case 10:
									base.LuuQuang_LoanVu = num2 * khiCongBonusValue;
									break;
								case 11:
									base.AmAnh_TuyetSat = 5.0 + num2 * khiCongBonusValue;
									break;
								}
								break;
							case 9:
								switch (i)
								{
								case 0:
								{
									double num9 = (double)this.FLD_LonNhatCongKich * num2 * khiCongBonusValue / 100.0 / 5.0;
									bool flag9 = num9 < 1.0;
									if (flag9)
									{
										num9 = 1.0;
									}
									this.FLD_NhanVat_KhiCong_CongKich = (double)((int)(num9 + 0.5));
									break;
								}
								case 1:
									this.FLD_NhanVat_ThemVaoTiLePhanTram_NeTranh = 0.1 + num2 * khiCongBonusValue;
									break;
								case 2:
									base.DamHoaLien_LienHoanPhiVu = 20.0 + num2 * khiCongBonusValue;
									break;
								case 3:
									base.DamHoaLien_ChieuThucTanPhap = 1000.0 * khiCongBonusValue;
									break;
								case 4:
									base.CuongPhong_VanPha = num2 * khiCongBonusValue;
									break;
								case 5:
									base.DamHoaLien_HoThan_CuongKhi = 10.0 + num2 * khiCongBonusValue;
									break;
								case 6:
									base.DonKhi_DanDien = num2 * khiCongBonusValue;
									break;
								case 7:
									base.DamHoaLien_DiHoa_TiepMoc = num2 * khiCongBonusValue;
									break;
								case 8:
									base.DamHoaLien_TungHoanhVoSong = 5.0 + num2 * khiCongBonusValue;
									break;
								case 9:
									base.DamHoaLien_HoiLieu_ThanPhap = num2 * khiCongBonusValue;
									this.FLD_NhanVat_KhiCong_LucCongKichVoCongGiaTang_TiLePhanTram = num2 * this.GetKhiCongBonusValue(this.Player_Job, i, 1);
									break;
								case 10:
									base.DamHoaLien_NoHai_CuongLan = 5.0 + num2 * khiCongBonusValue;
									break;
								case 11:
									base.DamHoaLien_TrungQuan_NhatNo = 5.0 + num2 * khiCongBonusValue;
									break;
								}
								break;
							case 10:
								switch (i)
								{
								case 0:
									base.QuyenSu_CuongThanHangThe = khiCongBonusValue * num2;
									break;
								case 1:
									base.THUONG_VanKhi_LieuThuong = khiCongBonusValue * num2;
									break;
								case 2:
								{
									double num10 = (double)this.FLD_CongKichThapNhat * num2 * khiCongBonusValue / 100.0 / 2.0;
									bool flag10 = num10 < 1.0;
									if (flag10)
									{
										num10 = 1.0;
									}
									this.FLD_NhanVat_KhiCong_CongKich = (double)((int)(num10 + 0.5));
									break;
								}
								case 3:
									base.CuongPhong_VanPha = num2 * khiCongBonusValue;
									break;
								case 4:
									this.FLD_NhanVat_KhiCong_VoCong_LucPhongNgu_GiaTangTiLePhanTram = num2 * khiCongBonusValue;
									break;
								case 5:
									base.QuyenSu_MaXuThanhCham = 10.0 + num2 * khiCongBonusValue;
									break;
								case 6:
									base.DonKhi_DanDien = num2 * khiCongBonusValue;
									break;
								case 7:
									base.QuyenSu_ThuyHoaNhatThe = num2 * khiCongBonusValue;
									break;
								case 8:
									base.QuyenSu_KimCuongBatHoai = 10.0 + khiCongBonusValue * num2;
									break;
								case 9:
									base.QuyenSu_ChuyenCongViThu = 5.0 + num2 * khiCongBonusValue;
									break;
								case 10:
									base.QuyenSu_HoiTamNhatKich = num2 * khiCongBonusValue;
									break;
								case 11:
									base.QuyenSu_MatNhatCuongVu = num2 * khiCongBonusValue;
									break;
								}
								break;
							case 11:
								switch (i)
								{
								case 0:
									base.MaiLieuChan_ChuongLucKichHoat = 5.0 + num2;
									break;
								case 1:
									base.MaiLieuChan_ChuongLucVanDung = 10.0 + num2 * khiCongBonusValue;
									break;
								case 2:
									this.FLD_NhanVat_ThemVaoTiLePhanTram_NeTranh = 0.1 + num2 * khiCongBonusValue;
									break;
								case 3:
									base.MaiLieuChan_HuyenVuThanCong = num2 * khiCongBonusValue;
									break;
								case 4:
									base.MaiLieuChan_HuyenVuDichChiDiem = 8.0 + num2 * khiCongBonusValue;
									this.FLD_NhanVat_KhiCong_CongKich = (double)this.FLD_LonNhatCongKich * num2 * this.GetKhiCongBonusValue(this.Player_Job, i, 1) / 2.0;
									break;
								case 5:
									base.MaiLieuChan_HuyenVuCuongKich = num2;
									break;
								case 6:
									base.DonKhi_DanDien = num2 * khiCongBonusValue;
									break;
								case 7:
									base.MaiLieuChan_HuyenVuNguyHoa = num2 * khiCongBonusValue;
									break;
								case 8:
									base.MaiLieuChan_ChuongLucKhoiPhuc = num2 * khiCongBonusValue;
									break;
								case 9:
									base.MaiLieuChan_TatDoDichHoaThan = num2 * khiCongBonusValue;
									break;
								case 10:
									base.MaiLieuChan_PhanNoBaoPhat = num2 * khiCongBonusValue;
									break;
								case 11:
									base.MaiLieuChan_HapHuyetTienKich = num2 * khiCongBonusValue;
									break;
								}
								break;
							case 12:
								switch (i)
								{
								case 0:
									this.FLD_NhanVat_KhiCong_PhongNgu = (int)(num2 * khiCongBonusValue);
									break;
								case 1:
									base.THUONG_VanKhi_LieuThuong = num2 * khiCongBonusValue + 0.1;
									break;
								case 2:
									base.THUONG_LienHoanPhiVu = 10.0 + num2 * khiCongBonusValue;
									break;
								case 3:
									this.NhanVat_KhiCong_ThemVao_HP = (int)(num2 * khiCongBonusValue);
									break;
								case 4:
									base.CuongPhong_VanPha = num2 * khiCongBonusValue;
									break;
								case 5:
									base.ChanVu_TuyetKich = num2 * khiCongBonusValue;
									break;
								case 6:
									base.DonKhi_DanDien = num2 * khiCongBonusValue;
									break;
								case 7:
								{
									base.LuuTinhManThien = num2 * khiCongBonusValue;
									bool flag11 = this.Player_Job_leve == 3;
									if (flag11)
									{
										base.LuuTinhManThien += 5.0;
									}
									else
									{
										bool flag12 = this.Player_Job_leve == 4;
										if (flag12)
										{
											base.LuuTinhManThien += 10.0;
										}
										else
										{
											bool flag13 = this.Player_Job_leve == 5;
											if (flag13)
											{
												base.LuuTinhManThien += 15.0;
											}
											else
											{
												bool flag14 = this.Player_Job_leve >= 6;
												if (flag14)
												{
													base.LuuTinhManThien += 20.0;
												}
											}
										}
									}
									break;
								}
								case 8:
									this.FLD_NhanVat_KhiCong_LucCongKichVoCongGiaTang_TiLePhanTram = num2 * khiCongBonusValue;
									base.THUONG_LienHoanPhiVu *= 1.0 + num2 * this.GetKhiCongBonusValue(this.Player_Job, i, 1);
									break;
								case 9:
									base.TuHao_ChuyenCongViThu = num2 * khiCongBonusValue;
									break;
								case 10:
									base.CongPhaNhuocDiem = 10.0 + num2 * khiCongBonusValue;
									break;
								case 11:
									base.KhongGiPhaNoi = num2 * khiCongBonusValue;
									break;
								}
								break;
							case 13:
								switch (i)
								{
								case 0:
									base.ThanNu_VanKhiHanhTam = num2 * khiCongBonusValue;
									break;
								case 1:
									base.ThanNu_ThaiCucTamPhap = num2 * khiCongBonusValue;
									break;
								case 2:
									base.ThanNu_ThanLucKichPhat = num2 * khiCongBonusValue;
									break;
								case 3:
									base.ThanNu_SatTinhNghiaKhi = num2 * khiCongBonusValue;
									break;
								case 4:
									this.NhanVat_KhiCong_ThemVao_MP = (int)(num2 * khiCongBonusValue);
									break;
								case 5:
									base.DonKhi_DanDien = num2 * khiCongBonusValue;
									break;
								case 6:
									base.ThanNu_HacHoaManKhai = num2 * khiCongBonusValue;
									break;
								case 7:
									base.ThanNu_DieuThuHoiXuan = num2 * khiCongBonusValue;
									break;
								case 8:
									base.ThanNu_TruongCongKichLuc = num2 * khiCongBonusValue;
									break;
								case 9:
									base.ThanNu_HacHoaTapTrung = num2 * khiCongBonusValue;
									break;
								case 10:
									base.ThanNu_ChanVu_TuyetKich = num2 * khiCongBonusValue;
									break;
								case 11:
									base.ThanNu_VanDocBatXam = num2 * khiCongBonusValue;
									break;
								}
								break;
							}
						}
					}
				}
				bool flag15 = base.DonKhi_DanDien > 0.0;
				if (flag15)
				{
					int num11 = (int)((double)this.FLD_PhongNgu * base.DonKhi_DanDien / 100.0);
					this.NhanVat_KhiCong_ThemVao_HP += num11;
					this.NhanVat_KhiCong_ThemVao_LucPhongNguVoCong += num11;
					this.FLD_NhanVat_KhiCong_VoCong_LucPhongNgu_GiaTangTiLePhanTram += (double)this.NhanVat_KhiCong_ThemVao_LucPhongNguVoCong * (1.0 - World.TyLePhanTram_PhongNguVoCong) * 0.01;
				}
				try
				{
					bool flag16 = this.Player_Job_leve >= 6 && this.ThangThienKhiCong != null;
					if (flag16)
					{
						foreach (X_Thang_Thien_Khi_Cong_Loai x_Thang_Thien_Khi_Cong_Loai in this.ThangThienKhiCong.Values)
						{
							bool flag17 = x_Thang_Thien_Khi_Cong_Loai.KhiCong_SoLuong > 0;
							if (flag17)
							{
								double num12 = (double)x_Thang_Thien_Khi_Cong_Loai.KhiCong_SoLuong + this.NhanGiaTri_TangRieng_CuaKhiCong(x_Thang_Thien_Khi_Cong_Loai.KhiCongID) + this.Total_Player_Bonus_Qigong;
								double thangthienkhicongBonusValue = this.GetThangthienkhicongBonusValue(x_Thang_Thien_Khi_Cong_Loai.KhiCongID);
								int khiCongID = x_Thang_Thien_Khi_Cong_Loai.KhiCongID;
								bool flag18 = khiCongID <= 58;
								if (flag18)
								{
									bool flag19 = khiCongID <= 25;
									if (flag19)
									{
										bool flag20 = khiCongID != 13;
										if (flag20)
										{
											bool flag21 = khiCongID == 25;
											if (flag21)
											{
												base.KIEM_ThangThien_3_KhiCong_HoThan_CuongKhi = 10.0 + num12 * thangthienkhicongBonusValue;
											}
										}
										else
										{
											base.DAO_ThangThien_3_KhiCong_HoaLong_ChiHoa = num12 * thangthienkhicongBonusValue;
										}
									}
									else
									{
										bool flag22 = khiCongID != 33;
										if (flag22)
										{
											bool flag23 = khiCongID == 58;
											if (flag23)
											{
												this.FLD_NhanVat_KhiCong_PhongNgu += (int)(num12 * thangthienkhicongBonusValue * (double)this.FLD_NhanVatCoBan_CongKich);
											}
										}
										else
										{
											base.THUONG_ThangThien_3_KhiCong_NoYChiHoa = num12 * thangthienkhicongBonusValue;
										}
									}
								}
								else
								{
									bool flag24 = khiCongID <= 170;
									if (flag24)
									{
										bool flag25 = khiCongID != 150;
										if (flag25)
										{
											bool flag26 = khiCongID == 170;
											if (flag26)
											{
												base.NINJA_ThangThien_3_KhiCong_VoTinhDaKich = 0.1 + num12 * thangthienkhicongBonusValue;
											}
										}
										else
										{
											base.DAIPHU_ThangThien_2_KhiCong_VanVatHoiXuan = num12 * thangthienkhicongBonusValue;
										}
									}
									else
									{
										switch (khiCongID)
										{
										case 310:
											base.DAO_ThangThien_1_KhiCong_DonXuatNghichCanh = num12 * thangthienkhicongBonusValue;
											break;
										case 311:
											base.DAO_ThangThien_2_KhiCong_CungDoMatLo = num12 * thangthienkhicongBonusValue;
											break;
										case 312:
										case 313:
										case 314:
										case 317:
										case 318:
										case 319:
										case 320:
										case 323:
										case 324:
										case 326:
										case 327:
										case 328:
										case 329:
										case 332:
										case 333:
										case 334:
										case 335:
										case 336:
										case 337:
										case 338:
										case 339:
										case 343:
										case 344:
										case 345:
										case 346:
										case 347:
										case 348:
										case 349:
										case 350:
										case 351:
										case 353:
											break;
										case 315:
											base.MaiLieuChan_ThangThien_3_KhiCong_QuySatNhan = num12 * thangthienkhicongBonusValue;
											break;
										case 316:
											base.MaiLieuChan_ThangThien_1_KhiCong_HuyenVuLoiDien = num12 * thangthienkhicongBonusValue;
											break;
										case 321:
										{
											bool flag27 = this.Player_Job == 2;
											if (flag27)
											{
												base.KIEM_ThangThien_2_KhiCong_ThienDiaDongTho = num12 * thangthienkhicongBonusValue;
											}
											else
											{
												bool flag28 = this.Player_Job == 9;
												if (flag28)
												{
													base.DamHoaLien_ThangThien_2_KhiCong_ThienDiaDongTho = num12 * thangthienkhicongBonusValue;
												}
											}
											break;
										}
										case 322:
										{
											bool flag29 = this.Player_Job == 2;
											if (flag29)
											{
												base.KIEM_ThangThien_3_KhiCong_HoaPhuongLamTrieu = num12 * thangthienkhicongBonusValue;
											}
											else
											{
												bool flag30 = this.Player_Job == 9;
												if (flag30)
												{
													base.DamHoaLien_ThangThien_3_KhiCong_HoaPhuongLamTrieu = num12 * thangthienkhicongBonusValue;
												}
											}
											break;
										}
										case 325:
											base.MaiLieuChan_ThangThien_2_KhiCong_HuyenVuTroChu = num12 * thangthienkhicongBonusValue;
											break;
										case 330:
											base.THUONG_ThangThien_1_KhiCong_PhaGiapThuHon = num12 * thangthienkhicongBonusValue;
											break;
										case 331:
											base.THUONG_ThangThien_2_KhiCong_DiThoiViTien = num12 * thangthienkhicongBonusValue;
											break;
										case 340:
											base.CUNG_ThangThien_1_KhiCong_TuyetAnhXaHon = num12 * thangthienkhicongBonusValue;
											break;
										case 341:
											this.FLD_NhanVat_KhiCong_TrongLuong += (int)((double)this.TheTotalWeightOfTheCharacter * num12 * 0.003);
											this.FLD_NhanVat_KhiCong_PhongNgu += (int)(num12 * thangthienkhicongBonusValue);
											break;
										case 342:
											base.CUNG_ThangThien_3_KhiCong_ThienNgoaiTamThi = num12 * thangthienkhicongBonusValue;
											break;
										case 352:
											base.DAIPHU_ThangThien_3_KhiCong_MinhKinhChiThuy = num12 * thangthienkhicongBonusValue;
											break;
										case 354:
											base.ThangThien_4_VongMaiThiemHoa = num12 * thangthienkhicongBonusValue;
											break;
										default:
											switch (khiCongID)
											{
											case 370:
												base.NINJA_ThangThien_1_KhiCong_DaMaTrienThan = num12 * thangthienkhicongBonusValue;
												break;
											case 371:
												base.NINJA_ThangThien_2_KhiCong_ThuanThuyThoiChu = num12 * thangthienkhicongBonusValue;
												break;
											case 372:
											case 373:
											case 374:
											case 375:
											case 376:
											case 377:
											case 378:
											case 379:
											case 388:
											case 389:
											case 391:
											case 393:
											case 394:
												break;
											case 380:
											{
												bool flag31 = this.Player_Job != 1 && this.Player_Job != 4 && this.Player_Job != 8 && this.Player_Job != 10;
												if (flag31)
												{
													this.FLD_NhanVat_KhiCong_CongKich += (double)((int)((double)this.FLD_CongKichThapNhat * num12 * thangthienkhicongBonusValue * 0.01 / 2.0));
												}
												break;
											}
											case 381:
											{
												bool flag32 = this.Player_Job != 2 && this.Player_Job != 9;
												if (flag32)
												{
													double num13 = (double)this.FLD_LonNhatCongKich * num12 * thangthienkhicongBonusValue / 100.0 / 5.0;
													bool flag33 = num13 < 1.0;
													if (flag33)
													{
														num13 = 1.0;
													}
													this.FLD_NhanVat_KhiCong_CongKich += (double)((int)(num13 + 0.5));
												}
												break;
											}
											case 382:
											{
												bool flag34 = this.Player_Job != 3 && this.Player_Job != 7;
												if (flag34)
												{
													this.FLD_NhanVat_KhiCong_PhongNgu += (int)(num12 * thangthienkhicongBonusValue);
												}
												break;
											}
											case 383:
											{
												bool flag35 = this.Player_Job != 5;
												if (flag35)
												{
													base.ThangThien_1_KhiCong_VanKhiHanhTam = num12 * thangthienkhicongBonusValue;
												}
												break;
											}
											case 384:
											{
												bool flag36 = this.Player_Job != 4 && this.Player_Job != 7;
												if (flag36)
												{
													this.NhanVat_KhiCong_ThemVao_HP += (int)(num12 * thangthienkhicongBonusValue);
												}
												break;
											}
											case 385:
											{
												bool flag37 = this.Player_Job != 3 && this.Player_Job != 10;
												if (flag37)
												{
													base.ThangThien_1_KhiCong_VanKhi_LieuThuong = 10.0 + num12 * thangthienkhicongBonusValue;
												}
												break;
											}
											case 386:
											{
												bool flag38 = this.Player_Job != 2 && this.Player_Job != 6 && this.Player_Job != 8 && this.Player_Job != 9;
												if (flag38)
												{
													this.FLD_NhanVat_ThemVaoTiLePhanTram_NeTranh += 0.1 + num12 * thangthienkhicongBonusValue;
												}
												break;
											}
											case 387:
											{
												bool flag39 = this.Player_Job == 5;
												if (flag39)
												{
													base.ThangThien_1_KhiCong_CuongPhongThienY = num12 * thangthienkhicongBonusValue;
												}
												break;
											}
											case 390:
												base.CAMSU_ThangThien_1_KhiCong_PhiHoaDiemThuy = num12 * thangthienkhicongBonusValue;
												break;
											case 392:
												base.CAMSU_ThangThien_3_KhiCong_TuDaThuCa = num12 * thangthienkhicongBonusValue;
												break;
											default:
												switch (khiCongID)
												{
												case 561:
													base.Quyen_ThangThien_1_KhiCong_DoatMenhLienHoan = num12 * thangthienkhicongBonusValue;
													break;
												case 562:
													base.Quyen_ThangThien_2_KhiCong_DienQuangThachHoa = 10.0 + num12 * thangthienkhicongBonusValue;
													break;
												case 563:
													base.Quyen_ThangThien_3_KhiCong_TinhIchCauTinh = num12 * thangthienkhicongBonusValue;
													break;
												case 570:
													base.HoaLongDiemTinh = num12 * thangthienkhicongBonusValue;
													break;
												case 571:
													base.BachDocBatXam = num12 * thangthienkhicongBonusValue;
													break;
												case 572:
													base.HanBangLinhVuc = num12 * thangthienkhicongBonusValue;
													break;
												case 573:
													base.AcTanThiCung = num12 * thangthienkhicongBonusValue;
													break;
												case 574:
													base.VanTamNguyetTinh = num12 * thangthienkhicongBonusValue;
													break;
												case 575:
													base.NgoaiCuongNoiCuong = num12 * thangthienkhicongBonusValue;
													break;
												case 576:
													base.HuyetMachThuongThang = num12 * thangthienkhicongBonusValue;
													break;
												case 577:
													base.ChanKhiHoanNguyen = num12 * thangthienkhicongBonusValue;
													break;
												case 578:
													base.DienQuangTrieuLo = num12 * thangthienkhicongBonusValue;
													break;
												case 579:
													base.VoChuongVoNgai = num12 * thangthienkhicongBonusValue;
													break;
												case 580:
													base.BienNguyThanhAn = num12 * thangthienkhicongBonusValue;
													break;
												case 581:
													base.PhanDanVoHieu = num12 * thangthienkhicongBonusValue;
													break;
												case 582:
													base.ChongLaiThanPhap = num12 * thangthienkhicongBonusValue;
													break;
												case 600:
													base.HanBaoQuan_ThangThien_1_KhiCong_HanhPhongLongVu = num12 * thangthienkhicongBonusValue;
													break;
												case 601:
													base.HanBaoQuan_ThangThien_2_KhiCong_ThienMaHoThe = num12 * thangthienkhicongBonusValue;
													break;
												case 602:
													base.HanBaoQuan_ThangThien_2_KhiCong_NoiTucHanhTam = num12 * thangthienkhicongBonusValue;
													break;
												case 610:
													base.ThanNu_PhanNoDieuTiet = num12 * thangthienkhicongBonusValue;
													break;
												case 611:
													base.ThanNu_CoDocGiaiTru = num12 * thangthienkhicongBonusValue;
													break;
												case 612:
													base.ThanNu_ThanLucBaoHo = num12 * thangthienkhicongBonusValue;
													break;
												case 614:
													base.ThangThien_4_VongMaiThiemHoa = num12 * thangthienkhicongBonusValue;
													break;
												case 615:
												case 667:
												case 668:
												case 669:
												case 670:
												case 671:
												case 672:
												case 673:
												case 674:
												case 675:
												case 676:
												case 677:
												case 678:
													base.ThangThien_5_TriTan = 3.0 + num12 * thangthienkhicongBonusValue;
													break;
												case 616:
													base.ThanNu_ThiDocBaoPhat = num12 * thangthienkhicongBonusValue;
													break;
												case 620:
												case 621:
												case 622:
												case 623:
												case 624:
												case 625:
												case 626:
												case 627:
												case 628:
												case 629:
												case 630:
												case 631:
												case 632:
												{
													base.TinhKimBachLuyen = num12 * thangthienkhicongBonusValue;
													bool flag40 = base.TinhKimBachLuyen - base.HuyetKhiPhuongCuong > 0.0;
													if (flag40)
													{
													}
													break;
												}
												case 633:
												case 634:
												case 635:
												case 636:
												case 637:
												case 638:
												case 639:
												case 640:
												case 641:
												case 642:
												case 643:
												case 644:
												case 645:
													base.HuyetKhiPhuongCuong = num12 * thangthienkhicongBonusValue;
													break;
												case 662:
													base.LangKinhToiLuyen = num12 * thangthienkhicongBonusValue;
													break;
												case 663:
													base.TuHao_PhaHuyenCuongPhong = 10.0 + num12 * thangthienkhicongBonusValue;
													break;
												case 664:
													base.KyQuan_QuanHung = 10.0 + num12 * thangthienkhicongBonusValue;
													break;
												case 679:
													base.ThangThien_5_HoaLongPhapChieu = num12 * thangthienkhicongBonusValue;
													break;
												case 680:
													base.ThangThien_5_KinhThienDongDia = num12 * thangthienkhicongBonusValue;
													break;
												case 681:
													base.ThangThien_5_DietTheCuongVu = num12 * thangthienkhicongBonusValue;
													break;
												case 682:
													base.ThangThien_5_ThienLyNhatKich = num12 * thangthienkhicongBonusValue;
													break;
												case 683:
													base.ThangThien_5_HinhDiYeuTuong = num12 * thangthienkhicongBonusValue;
													break;
												case 684:
													base.ThangThien_5_NhatChieuSatThan = num12 * thangthienkhicongBonusValue;
													break;
												case 685:
													base.ThangThien_5_LongTraoTiemChiThu = num12 * thangthienkhicongBonusValue;
													break;
												case 686:
													base.ThangThien_5_ThienMaChiLuc = num12 * thangthienkhicongBonusValue;
													break;
												case 687:
													base.ThangThien_5_KinhDaoHaiLang = num12 * thangthienkhicongBonusValue;
													break;
												case 688:
													base.ThangThien_5_BatTu_ChiKhu = num12 * thangthienkhicongBonusValue;
													break;
												case 689:
													base.ThangThien_5_MaHonChiLuc = num12 * thangthienkhicongBonusValue;
													break;
												case 690:
													base.ThangThien_5_PhaKhongTruyTinh = 1.0 + num12 * thangthienkhicongBonusValue;
													break;
												case 700:
													base.DamHoaLien_ThangThien_3_KhiCong_DiNhuKhacCuong = num12 * thangthienkhicongBonusValue;
													break;
												}
												break;
											}
											break;
										}
									}
								}
							}
						}
					}
				}
				catch (Exception ex)
				{
					Form1.WriteLine(1, "计算ThangThienKhiCongerror" + ex.ToString());
				}
			}
		}

		// Token: 0x06000F4F RID: 3919 RVA: 0x001791A4 File Offset: 0x001773A4
		public int GetKhiCong_ID_old(int int_109, int int_110)
		{
			int num = 0;
			foreach (X_Khi_Cong_Tang_Them_Thuoc_Tinh x_Khi_Cong_Tang_Them_Thuoc_Tinh in World.KhiCongTangThem.Values)
			{
				bool flag = x_Khi_Cong_Tang_Them_Thuoc_Tinh.FLD_JOB == int_110 && x_Khi_Cong_Tang_Them_Thuoc_Tinh.FLD_INDEX == int_109;
				if (flag)
				{
					num = x_Khi_Cong_Tang_Them_Thuoc_Tinh.FLD_PID;
				}
			}
			return num;
		}

		// Token: 0x06000F50 RID: 3920 RVA: 0x00179224 File Offset: 0x00177424
		public int GetKhiCong_ID(int int_109, int int_110)
		{
			int num = 0;
			foreach (QigongOptionClass qigongOptionClass in World.List_QigongOption.Values)
			{
				bool flag = qigongOptionClass.FLD_JOB == int_110 && qigongOptionClass.FLD_INDEX == int_109;
				if (flag)
				{
					num = qigongOptionClass.FLD_PID;
				}
			}
			return num;
		}

		// Token: 0x06000F51 RID: 3921 RVA: 0x001792A4 File Offset: 0x001774A4
		public void ReadCharacterData()
		{
			int num = 0;
			try
			{
				this.Clear();
				DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("select  *  from  [TBL_XWWL_Char]  where  FLD_ID=@Userid  and  FLD_NAME  =@Username", new object[0]), new SqlParameter[]
				{
					SqlDBA.MakeInParam("@Userid", SqlDbType.VarChar, 30, this.Userid),
					SqlDBA.MakeInParam("@Username", SqlDbType.VarChar, 30, this.UserName)
				});
				bool flag = dbtoDataTable.Rows.Count == 0 && this.Client != null;
				if (flag)
				{
					this.Client.Dispose();
					Form1.WriteLine(100, "Disconnected![Mã dis 62]");
					logo.logdis("Disconnected![Mã dis 62]");
				}
				num = 2;
				this.GMMode = (int)dbtoDataTable.Rows[0]["FLD_J9"];
				num = 3;
				this.CharacterPosition = (int)dbtoDataTable.Rows[0]["FLD_INDEX"];
				num = 4;
				this.int_16 = (int)dbtoDataTable.Rows[0]["FLD_FIGHT_EXP"];
				num = 5;
				this.long_0 = long.Parse(dbtoDataTable.Rows[0]["FLD_EXP"].ToString());
				try
				{
					this.long_2 = long.Parse(dbtoDataTable.Rows[0]["FLD_MONEY"].ToString());
					this._FLD_MoneyX = long.Parse(dbtoDataTable.Rows[0]["FLD_MoneyX"].ToString());
					this.int_108 = (int)dbtoDataTable.Rows[0]["FLD_WHTB"];
				}
				catch
				{
					this.long_2 = 0L;
					this._FLD_MoneyX = 0L;
					this.int_108 = 0;
				}
				this.Player_NhiemVuDaTau_ID = (int)dbtoDataTable.Rows[0]["FLD_NhiemVuDaTauID"];
				this.Player_NhiemVuDaTau_Level = (int)dbtoDataTable.Rows[0]["FLD_NhiemVuDaTauLevel"];
				this.Player_NhiemVuDaTau = DaTauSettingClass.GetQuestByID(this.Player_NhiemVuDaTau_ID);
				this.Player_PhongHoThanDien_DiemSo = (int)dbtoDataTable.Rows[0]["FLD_PHTD_DiemSo"];
				this.Player_DiemHoangKim = (int)dbtoDataTable.Rows[0]["FLD_DiemHoangKim"];
				this.Player_ThemVoHuan_MoiNgay = (int)dbtoDataTable.Rows[0]["FLD_ThemWuxun_MoiNgay"];
				this.Player_GiamVoHuan_MoiNgay = (int)dbtoDataTable.Rows[0]["FLD_GiamWuxun_MoiNgay"];
				this.Player_PkPoint = (int)dbtoDataTable.Rows[0]["FLD_PkPoint"];
				this.Player_SafePoint = (int)dbtoDataTable.Rows[0]["FLD_SafePoint"];
				this._WorldBoss_Point = (int)dbtoDataTable.Rows[0]["FLD_WorldBoss_Point"];
				num = 6;
				this.int_40 = (int)dbtoDataTable.Rows[0]["FLD_POINT"];
				num = 7;
				this.int_41 = (int)dbtoDataTable.Rows[0]["FLD_ZX"];
				num = 8;
				this.int_42 = (int)dbtoDataTable.Rows[0]["FLD_LEVEL"];
				num = 9;
				this.int_46 = (int)dbtoDataTable.Rows[0]["FLD_JOB"];
				num = 10;
				this.int_47 = (int)dbtoDataTable.Rows[0]["FLD_JOB_LEVEL"];
				this._Player_Reborn = (int)dbtoDataTable.Rows[0]["FLD_ZS"];
				num = 11;
				this.NewCharacterTemplate = new X_Character_Template_Class((byte[])dbtoDataTable.Rows[0]["FLD_FACE"]);
				num = 12;
				this._CharacterNameTemplate = (byte[])dbtoDataTable.Rows[0]["FLD_NAMETYPE"];
				num = 13;
				this.int_48 = (int)this.NewCharacterTemplate.GioiTinh;
				num = 14;
				this.int_20 = (int)dbtoDataTable.Rows[0]["FLD_HP"];
				num = 15;
				this.int_32 = (int)dbtoDataTable.Rows[0]["FLD_MP"];
				num = 16;
				this.int_38 = (int)dbtoDataTable.Rows[0]["FLD_SP"];
				this._NhanVat_TrungSinh_ThemVao_AT = double.Parse(dbtoDataTable.Rows[0]["FLD_ADD_AT"].ToString());
				this._NhanVat_TrungSinh_ThemVao_DF = double.Parse(dbtoDataTable.Rows[0]["FLD_ADD_DF"].ToString());
				this._NhanVat_TrungSinh_ThemVao_HP = double.Parse(dbtoDataTable.Rows[0]["FLD_ADD_HP"].ToString());
				num = 17;
				this.FLD_PVP_Piont = (int)dbtoDataTable.Rows[0]["FLD_PVP_Piont"];
				num = 18;
				this.FLD_LoaiSanXuat = (int)dbtoDataTable.Rows[0]["FLD_ZzType"];
				num = 19;
				this.FLD_TrinhDoSanXuat = (int)dbtoDataTable.Rows[0]["FLD_ZzSl"];
				num = 20;
				this.float_0 = float.Parse(dbtoDataTable.Rows[0]["FLD_X"].ToString());
				num = 21;
				this.float_1 = float.Parse(dbtoDataTable.Rows[0]["FLD_Y"].ToString());
				num = 22;
				this.float_2 = float.Parse(dbtoDataTable.Rows[0]["FLD_Z"].ToString());
				num = 23;
				this.EquipmentDataVersion = (int)dbtoDataTable.Rows[0]["FLD_ZBVER"];
				num = 24;
				this.int_49 = (int)dbtoDataTable.Rows[0]["FLD_MENOW"];
				bool flag2 = (this.int_48 < 1 || this.int_48 > 2) && this.Client != null;
				if (flag2)
				{
					this.Client.Dispose();
					Form1.WriteLine(100, "Disconnected![Mã dis 63]");
					logo.logdis("Disconnected![Mã dis 63]");
				}
				this.ToaDoNew = new X_Toa_Do_Class(this.NhanVatToaDo_X, this.NhanVatToaDo_Y, this.NhanVatToaDo_Z, this.NhanVatToaDo_BanDo);
				num = 25;
				this.Player_WuXun = (int)dbtoDataTable.Rows[0]["FLD_WX"];
				num = 26;
				this.NhanVatThienVaAc = (int)dbtoDataTable.Rows[0]["FLD_SE"];
				num = 27;
				this.Character_KhinhCong = (int)dbtoDataTable.Rows[0]["FLD_JQ"];
				num = 28;
				this.FLD_Couple = dbtoDataTable.Rows[0]["FLD_QlNAME"].ToString();
				num = 29;
				this.FLD_CoupleRing = dbtoDataTable.Rows[0]["FLD_QlJZNAME"].ToString();
				num = 30;
				this.FLD_Couple_Love = (int)dbtoDataTable.Rows[0]["FLD_QlDu"];
				num = 31;
				this.NhanCuoiKhacChu = dbtoDataTable.Rows[0]["FLD_LOVE_WORD"].ToString();
				num = 32;
				this.GiaiTruQuanHe_Countdown = (int)dbtoDataTable.Rows[0]["FLD_MARITAL_STATUS"];
				num = 33;
				this.WhetherMarried = (int)dbtoDataTable.Rows[0]["FLD_MARRIED"];
				num = 34;
				this.ThangThienVoCong_DiemSo = (int)dbtoDataTable.Rows[0]["FLD_ThangThienVoCongDiemSo"];
				num = 35;
				this.ThangThienLichLuyen_KinhNghiem = (int)dbtoDataTable.Rows[0]["FLD_ThangThienLichLuyen"];
				this.TitlePoints = (int)dbtoDataTable.Rows[0]["FLD_TitlePoints"];
				num = 36;
				this.dateTime_2 = (DateTime)dbtoDataTable.Rows[0]["FLD_JH_DATE"];
				num = 37;
				this.RemainingTimeOfTrainingMap = (int)dbtoDataTable.Rows[0]["FLD_FB_TIME"];
				num = 38;
				this.ActivityMapRemainingTime = (int)dbtoDataTable.Rows[0]["FLD_HD_TIME"];
				num = 39;
				this.MatDi_VoHuan = (int)dbtoDataTable.Rows[0]["FLD_LOST_WX"];
				num = 40;
				this.NhanVoHuan_MoiNgay = (int)dbtoDataTable.Rows[0]["FLD_GET_WX"];
				num = 41;
				this._CharacterPartitionID = dbtoDataTable.Rows[0]["FLD_FQID"].ToString();
				num = 42;
				this.RoseTitlePoints = (int)dbtoDataTable.Rows[0]["FLD_RoseTitlePoints"];
				num = 43;
				this._BangPhai_DoCongHien = (int)dbtoDataTable.Rows[0]["BangPhai_DoCongHien"];
				num = 44;
				this.ClientSettings = dbtoDataTable.Rows[0]["FLD_CONFIG"].ToString();
				num = 45;
				this.ThanNuVoCongDiemSo = (int)dbtoDataTable.Rows[0]["FLD_ThanNuVoCongDiemSo"];
				this._FLD_Check_GiftCode = dbtoDataTable.Rows[0]["FLD_CHECK_GIFTCODE"].ToString();
				this._FLD_ActionInDay = dbtoDataTable.Rows[0]["FLD_ActionInDay"].ToString();
				this._FLD_ActionInWeek = dbtoDataTable.Rows[0]["FLD_ActionInWeek"].ToString();
				this._FLD_CheckInCode = dbtoDataTable.Rows[0]["FLD_CheckInCode"].ToString();
				this._FLD_BuyEventShop = (int)dbtoDataTable.Rows[0]["FLD_BuyEventShop"];
				this._FLD_Member_VIP = int.Parse(dbtoDataTable.Rows[0]["FLD_Member_VIP"].ToString());
				this._FLD_VIP_Point = int.Parse(dbtoDataTable.Rows[0]["FLD_VIP_Point"].ToString());
				bool flag3 = this.CharacterPartitionID != World.PartitionNumber;
				if (flag3)
				{
					this._CharacterPartitionID = World.PartitionNumber;
					DBA.ExeSqlCommand(string.Format("UPDATE    [TBL_XWWL_Char]  SET  FLD_FQID='{0}'  WHERE  FLD_ID='{1}'", World.PartitionNumber, this.Userid), "GameServer");
				}
				bool flag4 = this.Player_ExpErience < 0;
				if (flag4)
				{
					this.Player_ExpErience = 0;
				}
				bool flag5 = this.Player_Qigong_point < 0;
				if (flag5)
				{
					this.Player_Qigong_point = 0;
				}
				num = 1;
				this.MasterData.TID = -1;
				int num2;
				for (int i = 0; i < 3; i = num2 + 1)
				{
					this.ApprenticeData[i] = new X_Su_Do_Loai();
					this.ApprenticeData[i].TID = -1;
					num2 = i;
				}
				DataTable dataTable = RxjhClass.DatDuocMasterData(this.UserName);
				bool flag6 = dataTable != null;
				if (flag6)
				{
					this.MasterData.TID = (int)dataTable.Rows[0]["FLD_INDEX"];
					this.MasterData.STNAME = dataTable.Rows[0]["FLD_SNAME"].ToString();
					this.MasterData.TLEVEL = (int)dataTable.Rows[0]["FLD_TLEVEL"];
					this.MasterData.STLEVEL = (int)dataTable.Rows[0]["FLD_STLEVEL"];
					this.MasterData.STYHD = (int)dataTable.Rows[0]["FLD_STYHD"];
					this.MasterData.STWG1 = (int)dataTable.Rows[0]["FLD_STWG1"];
					this.MasterData.STWG2 = (int)dataTable.Rows[0]["FLD_STWG2"];
					this.MasterData.STWG3 = (int)dataTable.Rows[0]["FLD_STWG3"];
					dataTable.Dispose();
				}
				else
				{
					DataTable dataTable2 = RxjhClass.DatDuocApprenticeData(this.UserName);
					bool flag7 = dataTable2 != null;
					if (flag7)
					{
						for (int j = 0; j < dataTable2.Rows.Count; j = num2 + 1)
						{
							int num3 = (int)dataTable2.Rows[j]["FLD_INDEX"];
							bool flag8 = num3 <= 2;
							if (flag8)
							{
								this.ApprenticeData[num3].TID = (int)dataTable2.Rows[j]["FLD_INDEX"];
								this.ApprenticeData[num3].STNAME = dataTable2.Rows[j]["FLD_TNAME"].ToString();
								this.ApprenticeData[num3].TLEVEL = (int)dataTable2.Rows[j]["FLD_TLEVEL"];
								this.ApprenticeData[num3].STLEVEL = (int)dataTable2.Rows[j]["FLD_STLEVEL"];
								this.ApprenticeData[num3].STYHD = (int)dataTable2.Rows[j]["FLD_STYHD"];
								this.ApprenticeData[num3].STWG1 = (int)dataTable2.Rows[j]["FLD_STWG1"];
								this.ApprenticeData[num3].STWG2 = (int)dataTable2.Rows[j]["FLD_STWG2"];
								this.ApprenticeData[num3].STWG3 = (int)dataTable2.Rows[j]["FLD_STWG3"];
							}
							num2 = j;
						}
						dataTable2.Dispose();
					}
				}
				int num4 = 0;
				bool flag9 = dbtoDataTable.Rows[0]["FLD_ThangThienKhiCong"] != DBNull.Value;
				if (flag9)
				{
					byte[] array = (byte[])dbtoDataTable.Rows[0]["FLD_ThangThienKhiCong"];
					bool flag10 = this.Player_Job_leve >= 6;
					if (flag10)
					{
						for (int k = 0; k < 15; k = num2 + 1)
						{
							byte[] array2 = new byte[4];
							try
							{
								bool flag11 = array.Length < k * 4 + 4;
								if (flag11)
								{
									break;
								}
								Buffer.BlockCopy(array, k * 4, array2, 0, 4);
								X_Thang_Thien_Khi_Cong_Loai x_Thang_Thien_Khi_Cong_Loai = new X_Thang_Thien_Khi_Cong_Loai(array2);
								X_Thang_Thien_Khi_Cong_Tong_Loai x_Thang_Thien_Khi_Cong_Tong_Loai;
								bool flag12 = World.ThangThienKhiCongList.TryGetValue(x_Thang_Thien_Khi_Cong_Loai.KhiCongID, out x_Thang_Thien_Khi_Cong_Tong_Loai);
								if (flag12)
								{
									switch (this.Player_Job)
									{
									case 1:
									{
										bool flag13 = x_Thang_Thien_Khi_Cong_Tong_Loai.NhanVatNgheNghiep1 == 1 && !this.GetSTQG(x_Thang_Thien_Khi_Cong_Loai.KhiCongID);
										if (flag13)
										{
											this.ThangThienKhiCong.Add(x_Thang_Thien_Khi_Cong_Loai.KhiCongID, x_Thang_Thien_Khi_Cong_Loai);
											num4 += x_Thang_Thien_Khi_Cong_Loai.KhiCong_SoLuong;
										}
										break;
									}
									case 2:
									{
										bool flag14 = x_Thang_Thien_Khi_Cong_Tong_Loai.NhanVatNgheNghiep2 == 1 && !this.GetSTQG(x_Thang_Thien_Khi_Cong_Loai.KhiCongID);
										if (flag14)
										{
											this.ThangThienKhiCong.Add(x_Thang_Thien_Khi_Cong_Loai.KhiCongID, x_Thang_Thien_Khi_Cong_Loai);
											num4 += x_Thang_Thien_Khi_Cong_Loai.KhiCong_SoLuong;
										}
										break;
									}
									case 3:
									{
										bool flag15 = x_Thang_Thien_Khi_Cong_Tong_Loai.NhanVatNgheNghiep3 == 1 && !this.GetSTQG(x_Thang_Thien_Khi_Cong_Loai.KhiCongID);
										if (flag15)
										{
											this.ThangThienKhiCong.Add(x_Thang_Thien_Khi_Cong_Loai.KhiCongID, x_Thang_Thien_Khi_Cong_Loai);
											num4 += x_Thang_Thien_Khi_Cong_Loai.KhiCong_SoLuong;
										}
										break;
									}
									case 4:
									{
										bool flag16 = x_Thang_Thien_Khi_Cong_Tong_Loai.NhanVatNgheNghiep4 == 1 && !this.GetSTQG(x_Thang_Thien_Khi_Cong_Loai.KhiCongID);
										if (flag16)
										{
											this.ThangThienKhiCong.Add(x_Thang_Thien_Khi_Cong_Loai.KhiCongID, x_Thang_Thien_Khi_Cong_Loai);
											num4 += x_Thang_Thien_Khi_Cong_Loai.KhiCong_SoLuong;
										}
										break;
									}
									case 5:
									{
										bool flag17 = x_Thang_Thien_Khi_Cong_Tong_Loai.NhanVatNgheNghiep5 == 1 && !this.GetSTQG(x_Thang_Thien_Khi_Cong_Loai.KhiCongID);
										if (flag17)
										{
											this.ThangThienKhiCong.Add(x_Thang_Thien_Khi_Cong_Loai.KhiCongID, x_Thang_Thien_Khi_Cong_Loai);
											num4 += x_Thang_Thien_Khi_Cong_Loai.KhiCong_SoLuong;
										}
										break;
									}
									case 6:
									{
										bool flag18 = x_Thang_Thien_Khi_Cong_Tong_Loai.NhanVatNgheNghiep6 == 1 && !this.GetSTQG(x_Thang_Thien_Khi_Cong_Loai.KhiCongID);
										if (flag18)
										{
											this.ThangThienKhiCong.Add(x_Thang_Thien_Khi_Cong_Loai.KhiCongID, x_Thang_Thien_Khi_Cong_Loai);
											num4 += x_Thang_Thien_Khi_Cong_Loai.KhiCong_SoLuong;
										}
										break;
									}
									case 7:
									{
										bool flag19 = x_Thang_Thien_Khi_Cong_Tong_Loai.NhanVatNgheNghiep7 == 1 && !this.GetSTQG(x_Thang_Thien_Khi_Cong_Loai.KhiCongID);
										if (flag19)
										{
											this.ThangThienKhiCong.Add(x_Thang_Thien_Khi_Cong_Loai.KhiCongID, x_Thang_Thien_Khi_Cong_Loai);
											num4 += x_Thang_Thien_Khi_Cong_Loai.KhiCong_SoLuong;
										}
										break;
									}
									case 8:
									{
										bool flag20 = x_Thang_Thien_Khi_Cong_Tong_Loai.NhanVatNgheNghiep8 == 1 && !this.GetSTQG(x_Thang_Thien_Khi_Cong_Loai.KhiCongID);
										if (flag20)
										{
											this.ThangThienKhiCong.Add(x_Thang_Thien_Khi_Cong_Loai.KhiCongID, x_Thang_Thien_Khi_Cong_Loai);
											num4 += x_Thang_Thien_Khi_Cong_Loai.KhiCong_SoLuong;
										}
										break;
									}
									case 9:
									{
										bool flag21 = x_Thang_Thien_Khi_Cong_Tong_Loai.NhanVatNgheNghiep9 == 1 && !this.GetSTQG(x_Thang_Thien_Khi_Cong_Loai.KhiCongID);
										if (flag21)
										{
											this.ThangThienKhiCong.Add(x_Thang_Thien_Khi_Cong_Loai.KhiCongID, x_Thang_Thien_Khi_Cong_Loai);
											num4 += x_Thang_Thien_Khi_Cong_Loai.KhiCong_SoLuong;
										}
										break;
									}
									case 10:
									{
										bool flag22 = x_Thang_Thien_Khi_Cong_Tong_Loai.NhanVatNgheNghiep10 == 1 && !this.GetSTQG(x_Thang_Thien_Khi_Cong_Loai.KhiCongID);
										if (flag22)
										{
											this.ThangThienKhiCong.Add(x_Thang_Thien_Khi_Cong_Loai.KhiCongID, x_Thang_Thien_Khi_Cong_Loai);
											num4 += x_Thang_Thien_Khi_Cong_Loai.KhiCong_SoLuong;
										}
										break;
									}
									case 11:
									{
										bool flag23 = x_Thang_Thien_Khi_Cong_Tong_Loai.NhanVatNgheNghiep11 == 1 && !this.GetSTQG(x_Thang_Thien_Khi_Cong_Loai.KhiCongID);
										if (flag23)
										{
											this.ThangThienKhiCong.Add(x_Thang_Thien_Khi_Cong_Loai.KhiCongID, x_Thang_Thien_Khi_Cong_Loai);
											num4 += x_Thang_Thien_Khi_Cong_Loai.KhiCong_SoLuong;
										}
										break;
									}
									case 12:
									{
										bool flag24 = x_Thang_Thien_Khi_Cong_Tong_Loai.NhanVatNgheNghiep12 == 1 && !this.GetSTQG(x_Thang_Thien_Khi_Cong_Loai.KhiCongID);
										if (flag24)
										{
											this.ThangThienKhiCong.Add(x_Thang_Thien_Khi_Cong_Loai.KhiCongID, x_Thang_Thien_Khi_Cong_Loai);
											num4 += x_Thang_Thien_Khi_Cong_Loai.KhiCong_SoLuong;
										}
										break;
									}
									case 13:
									{
										bool flag25 = x_Thang_Thien_Khi_Cong_Tong_Loai.NhanVatNgheNghiep13 == 1 && !this.GetSTQG(x_Thang_Thien_Khi_Cong_Loai.KhiCongID);
										if (flag25)
										{
											this.ThangThienKhiCong.Add(x_Thang_Thien_Khi_Cong_Loai.KhiCongID, x_Thang_Thien_Khi_Cong_Loai);
											num4 += x_Thang_Thien_Khi_Cong_Loai.KhiCong_SoLuong;
										}
										break;
									}
									}
								}
							}
							catch
							{
							}
							num2 = k;
						}
					}
				}
				num = 5;
				byte[] array3 = new byte[20];
				byte[] array4 = (byte[])dbtoDataTable.Rows[0]["FLD_SKILLS"];
				Buffer.BlockCopy(array4, 0, array3, 0, array4.Length);
				int l = 0;
				while (l < 15)
				{
					byte[] array5 = new byte[2];
					try
					{
						bool flag26 = array3.Length > l + 1;
						if (flag26)
						{
							Buffer.BlockCopy(array3, l, array5, 0, 1);
						}
						goto IL_1444;
					}
					catch
					{
						goto IL_1444;
					}
					IL_1406:
					num2 = l;
					l = num2 + 1;
					continue;
					IL_1444:
					this.KhiCong[l] = new X_Khi_Cong_Loai(array5);
					switch (l)
					{
					case 0:
					{
						bool flag27 = this.Player_Level < 1;
						if (flag27)
						{
							goto IL_1406;
						}
						this.KhiCong[l].KhiCongID = this.GetKhiCong_ID(l, this.Player_Job);
						bool flag28 = this.KhiCong[l].KhiCong_SoLuong == 255;
						if (flag28)
						{
							this.KhiCong[l].KhiCong_SoLuong = 0;
							goto IL_1406;
						}
						goto IL_1406;
					}
					case 1:
					{
						bool flag29 = this.Player_Level < 1;
						if (flag29)
						{
							goto IL_1406;
						}
						this.KhiCong[l].KhiCongID = this.GetKhiCong_ID(l, this.Player_Job);
						bool flag30 = this.KhiCong[l].KhiCong_SoLuong == 255;
						if (flag30)
						{
							this.KhiCong[l].KhiCong_SoLuong = 0;
							goto IL_1406;
						}
						goto IL_1406;
					}
					case 2:
					{
						bool flag31 = this.Player_Level < 1;
						if (flag31)
						{
							goto IL_1406;
						}
						this.KhiCong[l].KhiCongID = this.GetKhiCong_ID(l, this.Player_Job);
						bool flag32 = this.KhiCong[l].KhiCong_SoLuong == 255;
						if (flag32)
						{
							this.KhiCong[l].KhiCong_SoLuong = 0;
							goto IL_1406;
						}
						goto IL_1406;
					}
					case 3:
					{
						bool flag33 = this.Player_Level < 1;
						if (flag33)
						{
							goto IL_1406;
						}
						this.KhiCong[l].KhiCongID = this.GetKhiCong_ID(l, this.Player_Job);
						bool flag34 = this.KhiCong[l].KhiCong_SoLuong == 255;
						if (flag34)
						{
							this.KhiCong[l].KhiCong_SoLuong = 0;
							goto IL_1406;
						}
						goto IL_1406;
					}
					case 4:
					{
						bool flag35 = this.Player_Level < 1;
						if (flag35)
						{
							goto IL_1406;
						}
						this.KhiCong[l].KhiCongID = this.GetKhiCong_ID(l, this.Player_Job);
						bool flag36 = this.KhiCong[l].KhiCong_SoLuong == 255;
						if (flag36)
						{
							this.KhiCong[l].KhiCong_SoLuong = 0;
							goto IL_1406;
						}
						goto IL_1406;
					}
					case 5:
					{
						bool flag37 = this.Player_Level < 10 || this.Player_Job_leve < 1;
						if (flag37)
						{
							goto IL_1406;
						}
						this.KhiCong[l].KhiCongID = this.GetKhiCong_ID(l, this.Player_Job);
						bool flag38 = this.KhiCong[l].KhiCong_SoLuong == 255;
						if (flag38)
						{
							this.KhiCong[l].KhiCong_SoLuong = 0;
							goto IL_1406;
						}
						goto IL_1406;
					}
					case 6:
					{
						bool flag39 = this.Player_Level < 10 || this.Player_Job_leve < 1;
						if (flag39)
						{
							goto IL_1406;
						}
						this.KhiCong[l].KhiCongID = this.GetKhiCong_ID(l, this.Player_Job);
						bool flag40 = this.KhiCong[l].KhiCong_SoLuong == 255;
						if (flag40)
						{
							this.KhiCong[l].KhiCong_SoLuong = 0;
							goto IL_1406;
						}
						goto IL_1406;
					}
					case 7:
					{
						bool flag41 = this.Player_Level < 35 || this.Player_Job_leve < 2;
						if (flag41)
						{
							goto IL_1406;
						}
						this.KhiCong[l].KhiCongID = this.GetKhiCong_ID(l, this.Player_Job);
						bool flag42 = this.KhiCong[l].KhiCong_SoLuong == 255;
						if (flag42)
						{
							this.KhiCong[l].KhiCong_SoLuong = 0;
							goto IL_1406;
						}
						goto IL_1406;
					}
					case 8:
					{
						bool flag43 = this.Player_Level < 60 || this.Player_Job_leve < 3;
						if (flag43)
						{
							goto IL_1406;
						}
						this.KhiCong[l].KhiCongID = this.GetKhiCong_ID(l, this.Player_Job);
						bool flag44 = this.KhiCong[l].KhiCong_SoLuong == 255;
						if (flag44)
						{
							this.KhiCong[l].KhiCong_SoLuong = 0;
							goto IL_1406;
						}
						goto IL_1406;
					}
					case 9:
					{
						bool flag45 = this.Player_Level < 80 || this.Player_Job_leve < 4;
						if (flag45)
						{
							goto IL_1406;
						}
						this.KhiCong[l].KhiCongID = this.GetKhiCong_ID(l, this.Player_Job);
						bool flag46 = this.KhiCong[l].KhiCong_SoLuong == 255;
						if (flag46)
						{
							this.KhiCong[l].KhiCong_SoLuong = 0;
							goto IL_1406;
						}
						goto IL_1406;
					}
					case 10:
					{
						bool flag47 = this.Player_Level < 90 || this.Player_Job_leve < 4;
						if (flag47)
						{
							goto IL_1406;
						}
						this.KhiCong[l].KhiCongID = this.GetKhiCong_ID(l, this.Player_Job);
						bool flag48 = this.KhiCong[l].KhiCong_SoLuong == 255;
						if (flag48)
						{
							this.KhiCong[l].KhiCong_SoLuong = 0;
							goto IL_1406;
						}
						goto IL_1406;
					}
					case 11:
					{
						bool flag49 = this.Player_Level < 100 || this.Player_Job_leve < 5;
						if (flag49)
						{
							goto IL_1406;
						}
						this.KhiCong[l].KhiCongID = this.GetKhiCong_ID(l, this.Player_Job);
						bool flag50 = this.KhiCong[l].KhiCong_SoLuong == 255;
						if (flag50)
						{
							this.KhiCong[l].KhiCong_SoLuong = 0;
							goto IL_1406;
						}
						goto IL_1406;
					}
					default:
					{
						bool flag51 = l < 12;
						if (flag51)
						{
							this.KhiCong[l].KhiCongID = this.GetKhiCong_ID(l, this.Player_Job);
							goto IL_1406;
						}
						goto IL_1406;
					}
					}
				}
				int num5 = 0;
				for (int m = 0; m < 12; m = num2 + 1)
				{
					byte[] khiCong_byte = this.KhiCong[m].KhiCong_byte;
					int num6 = (int)BitConverter.ToInt16(khiCong_byte, 0);
					bool flag52 = khiCong_byte[0] != byte.MaxValue;
					if (flag52)
					{
						num5 += num6;
					}
					num2 = m;
				}
				int num7 = ((this.Player_Level <= 34) ? (this.Player_Level - 1) : (34 + (this.Player_Level - 35) * 2));
				bool flag53 = num5 + this.Player_Qigong_point + num4 != num7;
				if (flag53)
				{
					bool flag54 = num5 + num4 > num7 - this.Player_Qigong_point;
					if (flag54)
					{
						this.Player_Qigong_point = num7;
						for (int n = 0; n < 12; n = num2 + 1)
						{
							bool flag55 = BitConverter.ToInt16(this.KhiCong[n].KhiCong_byte, 0) != 255;
							if (flag55)
							{
								this.KhiCong[n].KhiCong_byte = new byte[2];
							}
							num2 = n;
						}
						using (SortedDictionary<int, X_Thang_Thien_Khi_Cong_Loai>.ValueCollection.Enumerator enumerator = this.ThangThienKhiCong.Values.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								X_Thang_Thien_Khi_Cong_Loai x_Thang_Thien_Khi_Cong_Loai2 = enumerator.Current;
								x_Thang_Thien_Khi_Cong_Loai2.KhiCong_SoLuong = 0;
							}
							goto IL_1B43;
						}
					}
					this.Player_Qigong_point = num7 - num5 - num4;
				}
				IL_1B43:
				num = 6;
				byte[] array6 = (byte[])dbtoDataTable.Rows[0]["FLD_KONGFU"];
				for (int num8 = 0; num8 < 78; num8 = num2 + 1)
				{
					byte[] array7 = new byte[4];
					byte[] array8 = new byte[4];
					try
					{
						bool flag56 = array6.Length < num8 * 8 + 8;
						if (flag56)
						{
							break;
						}
						Buffer.BlockCopy(array6, num8 * 8, array7, 0, 4);
						Buffer.BlockCopy(array6, num8 * 8 + 4, array8, 0, 4);
						int num9 = BitConverter.ToInt32(array7, 0);
						bool flag57 = num9 != 0;
						if (flag57)
						{
							int num10 = BitConverter.ToInt32(array8, 0);
							bool flag58 = num9 == 1000701;
							if (flag58)
							{
								num9 = ((this.Player_Zx != 1) ? 1020701 : 1010701);
							}
							bool flag59 = num9 != 0;
							if (flag59)
							{
								X_Vo_Cong_Loai x_Vo_Cong_Loai = new X_Vo_Cong_Loai(num9);
								bool flag60 = (x_Vo_Cong_Loai.FLD_JOB == 0 || this.Player_Job == x_Vo_Cong_Loai.FLD_JOB) && (x_Vo_Cong_Loai.FLD_ZX == 0 || this.Player_Zx == x_Vo_Cong_Loai.FLD_ZX) && this.Player_Job_leve >= x_Vo_Cong_Loai.FLD_JOBLEVEL && this.Player_Level >= x_Vo_Cong_Loai.FLD_LEVEL;
								if (flag60)
								{
									x_Vo_Cong_Loai.VoCong_DangCap = ((num10 < x_Vo_Cong_Loai.FLD_VoCongToiCaoDangCap) ? num10 : x_Vo_Cong_Loai.FLD_VoCongToiCaoDangCap);
									this.VoCongMoi[x_Vo_Cong_Loai.FLD_VoCongLoaiHinh, x_Vo_Cong_Loai.FLD_INDEX] = x_Vo_Cong_Loai;
								}
							}
						}
					}
					catch
					{
					}
					num2 = num8;
				}
				bool flag61 = this.VoCongMoi[1, 2] != null;
				if (flag61)
				{
					this.Character_KhinhCong = 2;
				}
				else
				{
					bool flag62 = this.VoCongMoi[1, 1] != null;
					if (flag62)
					{
						this.Character_KhinhCong = 1;
					}
				}
				this.Auto_Learn_Skill();
				bool flag63 = dbtoDataTable.Rows[0]["FLD_ThangThienVoCong"] != DBNull.Value;
				if (flag63)
				{
					byte[] array9 = (byte[])dbtoDataTable.Rows[0]["FLD_ThangThienVoCong"];
					int num11 = 0;
					while (num11 < 32 && array9.Length >= num11 * 8 + 8)
					{
						int num12 = BitConverter.ToInt32(array9, num11 * 8);
						int num13 = BitConverter.ToInt32(array9, num11 * 8 + 4);
						X_Vo_Cong_Loai x_Vo_Cong_Loai2 = new X_Vo_Cong_Loai(num12);
						x_Vo_Cong_Loai2.VoCong_DangCap = ((num13 < x_Vo_Cong_Loai2.FLD_VoCongToiCaoDangCap) ? num13 : x_Vo_Cong_Loai2.FLD_VoCongToiCaoDangCap);
						bool flag64 = (x_Vo_Cong_Loai2.FLD_JOB == 0 || this.Player_Job == x_Vo_Cong_Loai2.FLD_JOB) && (x_Vo_Cong_Loai2.FLD_ZX == 0 || this.Player_Zx == x_Vo_Cong_Loai2.FLD_ZX) && this.Player_Job_leve >= x_Vo_Cong_Loai2.FLD_JOBLEVEL && this.Player_Level >= x_Vo_Cong_Loai2.FLD_LEVEL;
						if (flag64)
						{
							this.VoCongMoi[x_Vo_Cong_Loai2.FLD_VoCongLoaiHinh, x_Vo_Cong_Loai2.FLD_INDEX] = x_Vo_Cong_Loai2;
						}
						num2 = num11;
						num11 = num2 + 1;
					}
				}
				bool flag65 = this.Player_Job_leve >= 6 && this.Player_Job == 8;
				if (flag65)
				{
					bool flag66 = this.VoCongMoi[3, 9] == null;
					if (flag66)
					{
						this.Client.Player.LearningSkills(3, 9, 0);
					}
					bool flag67 = this.VoCongMoi[3, 10] == null;
					if (flag67)
					{
						this.Client.Player.LearningSkills(3, 10, 0);
					}
					bool flag68 = this.VoCongMoi[3, 11] == null;
					if (flag68)
					{
						this.Client.Player.LearningSkills(3, 11, 0);
					}
				}
				num = 7;
				byte[] array10 = (byte[])dbtoDataTable.Rows[0]["FLD_QITEM"];
				for (int num14 = 0; num14 < 36; num14 = num2 + 1)
				{
					byte[] array11 = new byte[8];
					bool flag69 = array10.Length >= num14 * 8 + 8;
					if (flag69)
					{
						try
						{
							Buffer.BlockCopy(array10, num14 * 8, array11, 0, 8);
						}
						catch (Exception ex)
						{
							Console.WriteLine(num14.ToString() + "  " + ((ex != null) ? ex.ToString() : null));
						}
					}
					this.NhiemVu_VatPham[num14] = new X_Nhiem_Vu_Vat_Pham_Loai(array11);
					num2 = num14;
				}
				num = 8;
				byte[] array12 = (byte[])dbtoDataTable.Rows[0]["FLD_ITEM"];
				int num15 = 0;
				while (num15 < 96)
				{
					byte[] array13 = new byte[World.KichThuoc_Cua1VatPham_TrongDatabase];
					bool flag70 = array12.Length >= num15 * World.KichThuoc_Cua1VatPham_TrongDatabase + World.KichThuoc_Cua1VatPham_TrongDatabase;
					if (flag70)
					{
						try
						{
							Buffer.BlockCopy(array12, num15 * World.KichThuoc_Cua1VatPham_TrongDatabase, array13, 0, World.KichThuoc_Cua1VatPham_TrongDatabase);
						}
						catch (Exception ex2)
						{
							Form1.WriteLine(num15, "  " + ((ex2 != null) ? ex2.ToString() : null));
						}
					}
					IL_2735:
					this.Item_In_Bag[num15] = new X_Vat_Pham_Loai(array13, num15);
					bool flag71 = this.Item_In_Bag[num15].GetVatPham_ID == 1008001507L;
					if (flag71)
					{
						this.PhaiChangMangTheoAoChang_HanhLy = true;
					}
					bool flag72 = num15 < 36;
					if (flag72)
					{
						this.int_50 += this.Item_In_Bag[num15].VatPham_TongTrongLuong;
					}
					byte[] array14 = new byte[4];
					Buffer.BlockCopy(this.Item_In_Bag[num15].VatPham_byte, World.VatPham_ThuocTinh_KichThuoc, array14, 0, 4);
					int num16 = BitConverter.ToInt32(array14, 0);
					bool flag73 = num16 > 0 && DateTime.Now.Subtract(new DateTime(1970, 1, 1, 8, 0, 0).AddSeconds((double)num16)).TotalSeconds >= 0.0;
					if (flag73)
					{
						this.HeThongNhacNho("Ba lô có vật phẩm quá thời hạn [" + this.Item_In_Bag[num15].DatDuocVatPhamTen_XungHao() + "], hệ thống đã xóa bỏ!", 9, "Thông báo");
						this.Item_In_Bag[num15].VatPham_byte = new byte[World.KichThuoc_Cua1VatPham_TrongDatabase];
					}
					bool flag74 = World.AllItmelog == 1;
					if (flag74)
					{
						try
						{
							bool flag75 = this.Item_In_Bag[num15].DatDuocVatPhamViTriLoaiHinh() != 1 && this.Item_In_Bag[num15].DatDuocVatPhamViTriLoaiHinh() != 2 && this.Item_In_Bag[num15].DatDuocVatPhamViTriLoaiHinh() != 5 && this.Item_In_Bag[num15].DatDuocVatPhamViTriLoaiHinh() != 6;
							if (flag75)
							{
								bool flag76 = this.Item_In_Bag[num15].DatDuocVatPhamViTriLoaiHinh() != 4 && this.Item_In_Bag[num15].DatDuocVatPhamViTriLoaiHinh() == 12 && (this.Item_In_Bag[num15].ThuocTinh1.ThuocTinhLoaiHinh == 7 || this.Item_In_Bag[num15].ThuocTinh2.ThuocTinhLoaiHinh == 7 || this.Item_In_Bag[num15].ThuocTinh3.ThuocTinhLoaiHinh == 7 || this.Item_In_Bag[num15].ThuocTinh4.ThuocTinhLoaiHinh == 7);
								if (flag76)
								{
									Form1.WriteLine(6, string.Concat(new object[]
									{
										"发现WG防VatPham  EquipmentBarPackage  [",
										this.Userid,
										"]-[",
										this.UserName,
										"]  Position[",
										num15,
										"]  编号[",
										BitConverter.ToInt32(this.Item_In_Bag[num15].ItemGlobal_ID, 0),
										"]  VatPhamTen称[",
										this.Item_In_Bag[num15].DatDuocVatPhamTen_XungHao(),
										"]  VatPhamSoLuong[",
										BitConverter.ToInt32(this.Item_In_Bag[num15].VatPhamSoLuong, 0),
										"]  ThuocTinh:[",
										this.Item_In_Bag[num15].FLD_MAGIC0,
										",",
										this.Item_In_Bag[num15].FLD_MAGIC1,
										",",
										this.Item_In_Bag[num15].FLD_MAGIC2,
										",",
										this.Item_In_Bag[num15].FLD_MAGIC3,
										",",
										this.Item_In_Bag[num15].FLD_MAGIC4,
										"]"
									}));
									this.Item_In_Bag[num15].VatPham_byte = new byte[World.KichThuoc_Cua1VatPham_TrongDatabase];
								}
							}
							else
							{
								bool flag77 = this.Item_In_Bag[num15].ThuocTinh1.ThuocTinhLoaiHinh == 7 || this.Item_In_Bag[num15].ThuocTinh2.ThuocTinhLoaiHinh == 7 || this.Item_In_Bag[num15].ThuocTinh3.ThuocTinhLoaiHinh == 7 || this.Item_In_Bag[num15].ThuocTinh4.ThuocTinhLoaiHinh == 7;
								if (flag77)
								{
									Form1.WriteLine(6, string.Concat(new object[]
									{
										"发现WG防VatPham  EquipmentBarPackage  [",
										this.Userid,
										"]-[",
										this.UserName,
										"]  Position[",
										num15,
										"]  编号[",
										BitConverter.ToInt32(this.Item_In_Bag[num15].ItemGlobal_ID, 0),
										"]  VatPhamTen称[",
										this.Item_In_Bag[num15].DatDuocVatPhamTen_XungHao(),
										"]  VatPhamSoLuong[",
										BitConverter.ToInt32(this.Item_In_Bag[num15].VatPhamSoLuong, 0),
										"]  ThuocTinh:[",
										this.Item_In_Bag[num15].FLD_MAGIC0,
										",",
										this.Item_In_Bag[num15].FLD_MAGIC1,
										",",
										this.Item_In_Bag[num15].FLD_MAGIC2,
										",",
										this.Item_In_Bag[num15].FLD_MAGIC3,
										",",
										this.Item_In_Bag[num15].FLD_MAGIC4,
										"]"
									}));
									this.Item_In_Bag[num15].VatPham_byte = new byte[World.KichThuoc_Cua1VatPham_TrongDatabase];
								}
							}
						}
						catch (Exception ex3)
						{
							string[] array15 = new string[24];
							array15[0] = "查VatPham错误        EquipmentBarPackage  错误[";
							array15[1] = this.Userid;
							array15[2] = "]-[";
							array15[3] = this.UserName;
							array15[4] = "]  Position[";
							array15[5] = num15.ToString();
							array15[6] = "]  编号[";
							array15[7] = BitConverter.ToInt32(this.Item_In_Bag[num15].ItemGlobal_ID, 0).ToString();
							array15[8] = "]  VatPhamTen称[";
							array15[9] = this.Item_In_Bag[num15].DatDuocVatPhamTen_XungHao();
							array15[10] = "]  VatPhamSoLuong[";
							array15[11] = BitConverter.ToInt32(this.Item_In_Bag[num15].VatPhamSoLuong, 0).ToString();
							array15[12] = "]  ThuocTinh:[";
							array15[13] = this.Item_In_Bag[num15].FLD_MAGIC0.ToString();
							array15[14] = ",";
							string[] array16 = array15;
							array16[15] = this.Item_In_Bag[num15].FLD_MAGIC1.ToString();
							array16[16] = ",";
							array16[17] = this.Item_In_Bag[num15].FLD_MAGIC2.ToString();
							array16[18] = ",";
							array16[19] = this.Item_In_Bag[num15].FLD_MAGIC3.ToString();
							array16[20] = ",";
							array16[21] = this.Item_In_Bag[num15].FLD_MAGIC4.ToString();
							array16[22] = "]";
							array16[23] = ((ex3 != null) ? ex3.ToString() : null);
							Form1.WriteLine(1, string.Concat(array16));
						}
					}
					num2 = num15;
					num15 = num2 + 1;
					continue;
					goto IL_2735;// vị trí line 11161
				}
				byte[] array17 = (byte[])dbtoDataTable.Rows[0]["FLD_ItemNTC"];
				for (int num17 = 0; num17 < 6; num17 = num2 + 1)
				{
					byte[] array18 = new byte[World.KichThuoc_Cua1VatPham_TrongDatabase];
					bool flag78 = array17.Length >= num17 * World.KichThuoc_Cua1VatPham_TrongDatabase + World.KichThuoc_Cua1VatPham_TrongDatabase;
					if (flag78)
					{
						try
						{
							Buffer.BlockCopy(array17, num17 * World.KichThuoc_Cua1VatPham_TrongDatabase, array18, 0, World.KichThuoc_Cua1VatPham_TrongDatabase);
						}
						catch (Exception ex4)
						{
							Form1.WriteLine(num17, "  " + ((ex4 != null) ? ex4.ToString() : null));
						}
					}
					this.Item_NTC[num17] = new X_Vat_Pham_Loai(array18, num17);
					num2 = num17;
				}
				num = 9;
				byte[] array19 = (byte[])dbtoDataTable.Rows[0]["FLD_FASHION_ITEM"];
				int num18 = 0;
				while (num18 < 96)
				{
					byte[] array20 = new byte[World.KichThuoc_Cua1VatPham_TrongDatabase];
					bool flag79 = array19.Length >= num18 * World.KichThuoc_Cua1VatPham_TrongDatabase + World.KichThuoc_Cua1VatPham_TrongDatabase;
					if (flag79)
					{
						try
						{
							Buffer.BlockCopy(array19, num18 * World.KichThuoc_Cua1VatPham_TrongDatabase, array20, 0, World.KichThuoc_Cua1VatPham_TrongDatabase);
						}
						catch (Exception ex5)
						{
							Form1.WriteLine(num18, "  " + ((ex5 != null) ? ex5.ToString() : null));
						}
					}
					IL_297D:
					this.AoChang_HanhLy[num18] = new X_Vat_Pham_Loai(array20, num18);
					byte[] array21 = new byte[4];
					Buffer.BlockCopy(this.AoChang_HanhLy[num18].VatPham_byte, World.VatPham_ThuocTinh_KichThuoc, array21, 0, 4);
					int num19 = BitConverter.ToInt32(array21, 0);
					bool flag80 = num19 > 0;
					bool flag81 = flag80 && DateTime.Now.Subtract(new DateTime(1970, 1, 1, 8, 0, 0).AddSeconds((double)num19)).TotalSeconds >= 0.0;
					bool flag82 = flag81;
					if (flag82)
					{
						this.HeThongNhacNho("Túi Áo Choàng có VP quá thời hạn [" + this.AoChang_HanhLy[num18].DatDuocVatPhamTen_XungHao() + "]!", 9, "Thông báo");
						this.AoChang_HanhLy[num18].VatPham_byte = new byte[World.KichThuoc_Cua1VatPham_TrongDatabase];
					}
					num2 = num18;
					num18 = num2 + 1;
					continue;
					goto IL_297D;
				}
				num = 10;
				byte[] array22 = (byte[])dbtoDataTable.Rows[0]["FLD_WEARITEM"];
				for (int num20 = 0; num20 < 37; num20 = num2 + 1)
				{
					try
					{
						byte[] array23 = new byte[World.KichThuoc_Cua1VatPham_TrongDatabase];
						bool flag83 = num20 >= 16 && num20 < 31;
						if (flag83)
						{
							bool flag84 = array22.Length >= num20 * World.KichThuoc_Cua1VatPham_TrongDatabase + World.KichThuoc_Cua1VatPham_TrongDatabase;
							if (flag84)
							{
								try
								{
									Buffer.BlockCopy(array22, num20 * World.KichThuoc_Cua1VatPham_TrongDatabase, array23, 0, World.KichThuoc_Cua1VatPham_TrongDatabase);
								}
								catch (Exception ex6)
								{
									Form1.WriteLine(num20, "  " + ((ex6 != null) ? ex6.ToString() : null));
								}
							}
							this.ThietBiPhuTro[num20 - 16] = new X_Vat_Pham_Loai(array23, num20 - 16);
							byte[] array24 = new byte[4];
							Buffer.BlockCopy(this.ThietBiPhuTro[num20 - 16].VatPham_byte, World.VatPham_ThuocTinh_KichThuoc, array24, 0, 4);
							int num21 = BitConverter.ToInt32(array24, 0);
							bool flag85 = num21 > 0 && DateTime.Now.Subtract(new DateTime(1970, 1, 1, 8, 0, 0).AddSeconds((double)num21)).TotalSeconds >= 0.0;
							if (flag85)
							{
								this.HeThongNhacNho("Đã xoá VP quá thời hạn [" + this.ThietBiTab3[num20 - 31].DatDuocVatPhamTen_XungHao() + "]", 9, "Thông báo");
								this.ThietBiPhuTro[num20 - 16].VatPham_byte = new byte[World.KichThuoc_Cua1VatPham_TrongDatabase];
							}
							bool flag86 = World.AllItmelog != 1;
							if (flag86)
							{
								goto IL_3A41;
							}
							try
							{
								bool flag87 = this.ThietBiPhuTro[num20 - 16].DatDuocVatPhamViTriLoaiHinh() != 1 && this.ThietBiPhuTro[num20 - 16].DatDuocVatPhamViTriLoaiHinh() != 2 && this.ThietBiPhuTro[num20 - 16].DatDuocVatPhamViTriLoaiHinh() != 5 && this.ThietBiPhuTro[num20 - 16].DatDuocVatPhamViTriLoaiHinh() != 6;
								if (flag87)
								{
									bool flag88 = this.ThietBiPhuTro[num20 - 16].DatDuocVatPhamViTriLoaiHinh() != 4 && this.ThietBiPhuTro[num20 - 16].DatDuocVatPhamViTriLoaiHinh() == 12 && (this.ThietBiPhuTro[num20 - 16].ThuocTinh1.ThuocTinhLoaiHinh == 7 || this.ThietBiPhuTro[num20 - 16].ThuocTinh2.ThuocTinhLoaiHinh == 7 || this.ThietBiPhuTro[num20 - 16].ThuocTinh3.ThuocTinhLoaiHinh == 7 || this.ThietBiPhuTro[num20 - 16].ThuocTinh4.ThuocTinhLoaiHinh == 7);
									if (flag88)
									{
										Form1.WriteLine(6, string.Concat(new object[]
										{
											"发现WG防VatPham  ThietBiPhuTro  [",
											this.Userid,
											"]-[",
											this.UserName,
											"]  Position[",
											num20 - 16,
											"]  编号[",
											BitConverter.ToInt32(this.ThietBiPhuTro[num20 - 16].ItemGlobal_ID, 0),
											"]  VatPhamTen称[",
											this.ThietBiPhuTro[num20 - 16].DatDuocVatPhamTen_XungHao(),
											"]  VatPhamSoLuong[",
											BitConverter.ToInt32(this.ThietBiPhuTro[num20 - 16].VatPhamSoLuong, 0),
											"]  ThuocTinh:[",
											this.ThietBiPhuTro[num20 - 16].FLD_MAGIC0,
											",",
											this.ThietBiPhuTro[num20 - 16].FLD_MAGIC1,
											",",
											this.ThietBiPhuTro[num20 - 16].FLD_MAGIC2,
											",",
											this.ThietBiPhuTro[num20 - 16].FLD_MAGIC3,
											",",
											this.ThietBiPhuTro[num20 - 16].FLD_MAGIC4,
											"]"
										}));
										this.ThietBiPhuTro[num20 - 16].VatPham_byte = new byte[World.KichThuoc_Cua1VatPham_TrongDatabase];
									}
								}
								else
								{
									bool flag89 = this.ThietBiPhuTro[num20 - 16].ThuocTinh1.ThuocTinhLoaiHinh == 7 || this.ThietBiPhuTro[num20 - 16].ThuocTinh2.ThuocTinhLoaiHinh == 7 || this.ThietBiPhuTro[num20 - 16].ThuocTinh3.ThuocTinhLoaiHinh == 7 || this.ThietBiPhuTro[num20 - 16].ThuocTinh4.ThuocTinhLoaiHinh == 7;
									if (flag89)
									{
										Form1.WriteLine(6, string.Concat(new object[]
										{
											"发现WG防VatPham  ThietBiPhuTro  [",
											this.Userid,
											"]-[",
											this.UserName,
											"]  Position[",
											num20 - 16,
											"]  编号[",
											BitConverter.ToInt32(this.ThietBiPhuTro[num20 - 16].ItemGlobal_ID, 0),
											"]  VatPhamTen称[",
											this.ThietBiPhuTro[num20 - 16].DatDuocVatPhamTen_XungHao(),
											"]  VatPhamSoLuong[",
											BitConverter.ToInt32(this.ThietBiPhuTro[num20 - 16].VatPhamSoLuong, 0),
											"]  ThuocTinh:[",
											this.ThietBiPhuTro[num20 - 16].FLD_MAGIC0,
											",",
											this.ThietBiPhuTro[num20 - 16].FLD_MAGIC1,
											",",
											this.ThietBiPhuTro[num20 - 16].FLD_MAGIC2,
											",",
											this.ThietBiPhuTro[num20 - 16].FLD_MAGIC3,
											",",
											this.ThietBiPhuTro[num20 - 16].FLD_MAGIC4,
											"]"
										}));
										this.ThietBiPhuTro[num20 - 16].VatPham_byte = new byte[World.KichThuoc_Cua1VatPham_TrongDatabase];
									}
								}
								goto IL_3A41;
							}
							catch (Exception ex7)
							{
								string[] array25 = new string[24];
								array25[0] = "查VatPham错误        EquipmentBarPackage  错误  [";
								array25[1] = this.Userid;
								array25[2] = "]-[";
								array25[3] = this.UserName;
								array25[4] = "]  Position[";
								array25[5] = (num20 - 16).ToString();
								array25[6] = "]  编号[";
								array25[7] = BitConverter.ToInt32(this.ThietBiPhuTro[num20 - 16].ItemGlobal_ID, 0).ToString();
								array25[8] = "]  VatPhamTen称[";
								array25[9] = this.ThietBiPhuTro[num20 - 16].DatDuocVatPhamTen_XungHao();
								array25[10] = "]  VatPhamSoLuong[";
								array25[11] = BitConverter.ToInt32(this.ThietBiPhuTro[num20 - 16].VatPhamSoLuong, 0).ToString();
								array25[12] = "]  ThuocTinh:[";
								string[] array26 = array25;
								array26[13] = this.ThietBiPhuTro[num20 - 16].FLD_MAGIC0.ToString();
								array26[14] = ",";
								array26[15] = this.ThietBiPhuTro[num20 - 16].FLD_MAGIC1.ToString();
								array26[16] = ",";
								array26[17] = this.ThietBiPhuTro[num20 - 16].FLD_MAGIC2.ToString();
								array26[18] = ",";
								array26[19] = this.ThietBiPhuTro[num20 - 16].FLD_MAGIC3.ToString();
								array26[20] = ",";
								array26[21] = this.ThietBiPhuTro[num20 - 16].FLD_MAGIC4.ToString();
								array26[22] = "]";
								array26[23] = ((ex7 != null) ? ex7.ToString() : null);
								Form1.WriteLine(1, string.Concat(array26));
								goto IL_3A41;
							}
						}
						bool flag90 = num20 >= 31;
						if (flag90)
						{
							bool flag91 = array22.Length >= num20 * World.KichThuoc_Cua1VatPham_TrongDatabase + World.KichThuoc_Cua1VatPham_TrongDatabase;
							if (flag91)
							{
								try
								{
									Buffer.BlockCopy(array22, num20 * World.KichThuoc_Cua1VatPham_TrongDatabase, array23, 0, World.KichThuoc_Cua1VatPham_TrongDatabase);
								}
								catch (Exception ex8)
								{
									Form1.WriteLine(num20, "  " + ((ex8 != null) ? ex8.ToString() : null));
								}
							}
							this.ThietBiTab3[num20 - 31] = new X_Vat_Pham_Loai(array23, num20 - 31);
							byte[] array27 = new byte[4];
							Buffer.BlockCopy(this.ThietBiTab3[num20 - 31].VatPham_byte, World.VatPham_ThuocTinh_KichThuoc, array27, 0, 4);
							int num22 = BitConverter.ToInt32(array27, 0);
							bool flag92 = num22 > 0 && DateTime.Now.Subtract(new DateTime(1970, 1, 1, 8, 0, 0).AddSeconds((double)num22)).TotalSeconds >= 0.0;
							if (flag92)
							{
								this.HeThongNhacNho("Đã xoá VP quá thời hạn", 9, "Thông báo");
								this.ThietBiTab3[num20 - 31].VatPham_byte = new byte[World.KichThuoc_Cua1VatPham_TrongDatabase];
							}
						}
						else
						{
							bool flag93 = array22.Length >= num20 * World.KichThuoc_Cua1VatPham_TrongDatabase + World.KichThuoc_Cua1VatPham_TrongDatabase;
							if (flag93)
							{
								try
								{
									Buffer.BlockCopy(array22, num20 * World.KichThuoc_Cua1VatPham_TrongDatabase, array23, 0, World.KichThuoc_Cua1VatPham_TrongDatabase);
								}
								catch (Exception ex9)
								{
									Form1.WriteLine(num20, "  " + ((ex9 != null) ? ex9.ToString() : null));
								}
							}
							this.Item_Wear[num20] = new X_Vat_Pham_Loai(array23, num20);
							byte[] array28 = new byte[4];
							Buffer.BlockCopy(this.Item_Wear[num20].VatPham_byte, World.VatPham_ThuocTinh_KichThuoc, array28, 0, 4);
							int num23 = BitConverter.ToInt32(array28, 0);
							DateTime dateTime = new DateTime(1970, 1, 1, 7, 0, 0);
							dateTime = dateTime.AddSeconds((double)num23);
							double totalSeconds = DateTime.Now.Subtract(dateTime).TotalSeconds;
							bool flag94 = num23 > 0 && totalSeconds >= 0.0;
							if (flag94)
							{
								this.HeThongNhacNho("Đã xoá VP quá thời hạn", 9, "Thông báo");
								this.Item_Wear[num20].VatPham_byte = new byte[World.KichThuoc_Cua1VatPham_TrongDatabase];
							}
							bool flag95 = World.AllItmelog == 1;
							if (flag95)
							{
								try
								{
									bool flag96 = this.Item_Wear[num20].DatDuocVatPhamViTriLoaiHinh() != 1 && this.Item_Wear[num20].DatDuocVatPhamViTriLoaiHinh() != 2 && this.Item_Wear[num20].DatDuocVatPhamViTriLoaiHinh() != 5 && this.Item_Wear[num20].DatDuocVatPhamViTriLoaiHinh() != 6;
									if (flag96)
									{
										bool flag97 = this.Item_Wear[num20].DatDuocVatPhamViTriLoaiHinh() != 4 && this.Item_Wear[num20].DatDuocVatPhamViTriLoaiHinh() == 12 && (this.Item_Wear[num20].ThuocTinh1.ThuocTinhLoaiHinh == 7 || this.Item_Wear[num20].ThuocTinh2.ThuocTinhLoaiHinh == 7 || this.Item_Wear[num20].ThuocTinh3.ThuocTinhLoaiHinh == 7 || this.Item_Wear[num20].ThuocTinh4.ThuocTinhLoaiHinh == 7);
										if (flag97)
										{
											Form1.WriteLine(6, string.Concat(new object[]
											{
												"发现WG防VatPham  EquippedInTheEquipmentSlot  [",
												this.Userid,
												"]-[",
												this.UserName,
												"]  Position[",
												num20,
												"]  编号[",
												BitConverter.ToInt32(this.Item_Wear[num20].ItemGlobal_ID, 0),
												"]  VatPhamTen称[",
												this.Item_Wear[num20].DatDuocVatPhamTen_XungHao(),
												"]  VatPhamSoLuong[",
												BitConverter.ToInt32(this.Item_Wear[num20].VatPhamSoLuong, 0),
												"]  ThuocTinh:[",
												this.Item_Wear[num20].FLD_MAGIC0,
												",",
												this.Item_Wear[num20].FLD_MAGIC1,
												",",
												this.Item_Wear[num20].FLD_MAGIC2,
												",",
												this.Item_Wear[num20].FLD_MAGIC3,
												",",
												this.Item_Wear[num20].FLD_MAGIC4,
												"]"
											}));
											this.Item_Wear[num20].VatPham_byte = new byte[World.KichThuoc_Cua1VatPham_TrongDatabase];
										}
									}
									else
									{
										bool flag98 = this.Item_Wear[num20].ThuocTinh1.ThuocTinhLoaiHinh == 7 || this.Item_Wear[num20].ThuocTinh2.ThuocTinhLoaiHinh == 7 || this.Item_Wear[num20].ThuocTinh3.ThuocTinhLoaiHinh == 7 || this.Item_Wear[num20].ThuocTinh4.ThuocTinhLoaiHinh == 7;
										if (flag98)
										{
											Form1.WriteLine(6, string.Concat(new object[]
											{
												"发现WG防VatPham  EquippedInTheEquipmentSlot  [",
												this.Userid,
												"]-[",
												this.UserName,
												"]  Position[",
												num20,
												"]  编号[",
												BitConverter.ToInt32(this.Item_Wear[num20].ItemGlobal_ID, 0),
												"]  VatPhamTen称[",
												this.Item_Wear[num20].DatDuocVatPhamTen_XungHao(),
												"]  VatPhamSoLuong[",
												BitConverter.ToInt32(this.Item_Wear[num20].VatPhamSoLuong, 0),
												"]  ThuocTinh:[",
												this.Item_Wear[num20].FLD_MAGIC0,
												",",
												this.Item_Wear[num20].FLD_MAGIC1,
												",",
												this.Item_Wear[num20].FLD_MAGIC2,
												",",
												this.Item_Wear[num20].FLD_MAGIC3,
												",",
												this.Item_Wear[num20].FLD_MAGIC4,
												"]"
											}));
											this.Item_Wear[num20].VatPham_byte = new byte[World.KichThuoc_Cua1VatPham_TrongDatabase];
										}
									}
								}
								catch (Exception ex10)
								{
									string[] array29 = new string[24];
									array29[0] = "查VatPham错误        EquipmentBarPackage  错误  [";
									array29[1] = this.Userid;
									array29[2] = "]-[";
									array29[3] = this.UserName;
									array29[4] = "]  Position[";
									array29[5] = num20.ToString();
									array29[6] = "]  编号[";
									array29[7] = BitConverter.ToInt32(this.Item_Wear[num20].ItemGlobal_ID, 0).ToString();
									array29[8] = "]  VatPhamTen称[";
									array29[9] = this.Item_Wear[num20].DatDuocVatPhamTen_XungHao();
									array29[10] = "]  VatPhamSoLuong[";
									array29[11] = BitConverter.ToInt32(this.Item_Wear[num20].VatPhamSoLuong, 0).ToString();
									array29[12] = "]  ThuocTinh:[";
									array29[13] = this.Item_Wear[num20].FLD_MAGIC0.ToString();
									array29[14] = ",";
									string[] array30 = array29;
									array30[15] = this.Item_Wear[num20].FLD_MAGIC1.ToString();
									array30[16] = ",";
									array30[17] = this.Item_Wear[num20].FLD_MAGIC2.ToString();
									array30[18] = ",";
									array30[19] = this.Item_Wear[num20].FLD_MAGIC3.ToString();
									array30[20] = ",";
									array30[21] = this.Item_Wear[num20].FLD_MAGIC4.ToString();
									array30[22] = "]";
									array30[23] = ((ex10 != null) ? ex10.ToString() : null);
									Form1.WriteLine(1, string.Concat(array30));
								}
							}
						}
						IL_3A41:;
					}
					catch (Exception ex11)
					{
						Form1.WriteLine(1, string.Concat(new object[] { "Load Item Wear Error [", num, "] : ", ex11 }));
					}
					num2 = num20;
				}
				Converter.ToString(array22);
				num = 11;
				byte[] array31 = (byte[])dbtoDataTable.Rows[0]["FLD_QUEST"];
				for (int num24 = 0; num24 < 100; num24 = num2 + 1)
				{
					byte[] array32 = new byte[4];
					try
					{
						bool flag99 = array31.Length < num24 * 4 + 4;
						if (flag99)
						{
							break;
						}
						Buffer.BlockCopy(array31, num24 * 4, array32, 0, 4);
						X_Nhiem_Vu_Loai x_Nhiem_Vu_Loai = new X_Nhiem_Vu_Loai(array32);
						bool flag100 = x_Nhiem_Vu_Loai.NhiemVuID != 0 && !this.NhiemVu.ContainsKey(x_Nhiem_Vu_Loai.NhiemVuID);
						if (flag100)
						{
							this.NhiemVu.Add(x_Nhiem_Vu_Loai.NhiemVuID, x_Nhiem_Vu_Loai);
						}
					}
					catch (Exception ex12)
					{
						Console.WriteLine(ex12);
					}
					num2 = num24;
				}
				num = 12;
				byte[] array33 = (byte[])dbtoDataTable.Rows[0]["FLD_QUEST_FINISH"];
				for (int num25 = 0; num25 < 500; num25 = num2 + 1)
				{
					byte[] array34 = new byte[2];
					try
					{
						bool flag101 = array33.Length < num25 * 2 + 2;
						if (flag101)
						{
							break;
						}
						Buffer.BlockCopy(array33, num25 * 2, array34, 0, 2);
						int num26 = (int)BitConverter.ToInt16(array34, 0);
						bool flag102 = num26 != 0 && !this.DaHoanThanh_NhiemVu.ContainsValue(num26);
						if (flag102)
						{
							this.DaHoanThanh_NhiemVu.Add(num26, num26);
						}
					}
					catch
					{
					}
					num2 = num25;
				}
				num = 13;
				this.DanhSach_TruyenThu.Clear();
				DataTable dataTable3 = RxjhClass.DatDuocDanhSach_TruyenThu(this.UserName);
				bool flag103 = dataTable3 != null;
				if (flag103)
				{
					for (int num27 = 0; num27 < dataTable3.Rows.Count; num27 = num2 + 1)
					{
						X_Nguoi_Truyen_Thu_Loai x_Nguoi_Truyen_Thu_Loai = new X_Nguoi_Truyen_Thu_Loai();
						x_Nguoi_Truyen_Thu_Loai.TruyenThuID = (int)dataTable3.Rows[num27]["ID"];
						x_Nguoi_Truyen_Thu_Loai.CoPhaiLaNPC = (int)dataTable3.Rows[num27]["GuiThu_NPC"];
						x_Nguoi_Truyen_Thu_Loai.TruyenThuNguoiGui = dataTable3.Rows[num27]["NguoiGuiThu_Ten"].ToString();
						x_Nguoi_Truyen_Thu_Loai.TruyenThuNoiDung = dataTable3.Rows[num27]["TruyenThuNoiDung"].ToString();
						x_Nguoi_Truyen_Thu_Loai.TruyenThuThoiGian = DateTime.Parse(dataTable3.Rows[num27]["TruyenThuThoiGian"].ToString());
						x_Nguoi_Truyen_Thu_Loai.DaXemHayChua = (int)dataTable3.Rows[num27]["DanhDauDaXem"];
						this.DanhSach_TruyenThu.Add(x_Nguoi_Truyen_Thu_Loai.TruyenThuID, x_Nguoi_Truyen_Thu_Loai);
						num2 = num27;
					}
					dataTable3.Dispose();
				}
				num = 14;
				DataTable userWarehouse = RxjhClass.GetUserWarehouse(this.Userid, this.UserName);
				bool flag104 = userWarehouse == null && this.Client != null;
				if (flag104)
				{
					this.Client.Dispose();
					Form1.WriteLine(100, "Disconnected![Mã dis 64]");
					logo.logdis("Disconnected![Mã dis 64]");
				}
				bool flag105 = userWarehouse.Rows[0] == null && this.Client != null;
				if (flag105)
				{
					this.Client.Dispose();
					Form1.WriteLine(100, "Disconnected![Mã dis 65]");
					logo.logdis("Disconnected![Mã dis 65]");
				}
				byte[] array35 = (byte[])userWarehouse.Rows[0]["FLD_ITEM"];
				try
				{
					this.PersonalWarehouseMoney = long.Parse(userWarehouse.Rows[0]["FLD_MONEY"].ToString());
				}
				catch
				{
					this.PersonalWarehouseMoney = 0L;
				}
				int num28 = 0;
				while (num28 < 60)
				{
					byte[] array36 = new byte[World.KichThuoc_Cua1VatPham_TrongDatabase];
					bool flag106 = array35.Length >= num28 * World.KichThuoc_Cua1VatPham_TrongDatabase + World.KichThuoc_Cua1VatPham_TrongDatabase;
					if (flag106)
					{
						try
						{
							Buffer.BlockCopy(array35, num28 * World.KichThuoc_Cua1VatPham_TrongDatabase, array36, 0, World.KichThuoc_Cua1VatPham_TrongDatabase);
						}
						catch (Exception ex13)
						{
							Console.WriteLine(ex13);
						}
					}
					IL_4598:
					this.PersonalWarehouse[num28] = new X_Vat_Pham_Loai(array36, num28);
					bool flag107 = this.PersonalWarehouse[num28].GetVatPham_ID == 1008001507L;
					if (flag107)
					{
						this.PhaiChangMangTheoAoChang_HanhLy = true;
					}
					byte[] array37 = new byte[4];
					Buffer.BlockCopy(this.PersonalWarehouse[num28].VatPham_byte, World.VatPham_ThuocTinh_KichThuoc, array37, 0, 4);
					int num29 = BitConverter.ToInt32(array37, 0);
					bool flag108 = num29 > 0 && DateTime.Now.Subtract(new DateTime(1970, 1, 1, 8, 0, 0).AddSeconds((double)num29)).TotalSeconds >= 0.0;
					if (flag108)
					{
						this.HeThongNhacNho("Người nhà kho có vật phẩm quá thời hạn [" + this.PersonalWarehouse[num28].DatDuocVatPhamTen_XungHao() + "], hệ thống đã xóa bỏ!", 9, "Thông báo");
						this.PersonalWarehouse[num28].VatPham_byte = new byte[World.KichThuoc_Cua1VatPham_TrongDatabase];
					}
					bool flag109 = World.AllItmelog == 1;
					if (flag109)
					{
						try
						{
							bool flag110 = this.PersonalWarehouse[num28].DatDuocVatPhamViTriLoaiHinh() != 1 && this.PersonalWarehouse[num28].DatDuocVatPhamViTriLoaiHinh() != 2 && this.PersonalWarehouse[num28].DatDuocVatPhamViTriLoaiHinh() != 5 && this.PersonalWarehouse[num28].DatDuocVatPhamViTriLoaiHinh() != 6;
							if (flag110)
							{
								bool flag111 = this.PersonalWarehouse[num28].DatDuocVatPhamViTriLoaiHinh() != 4 && this.PersonalWarehouse[num28].DatDuocVatPhamViTriLoaiHinh() == 12 && (this.PersonalWarehouse[num28].ThuocTinh1.ThuocTinhLoaiHinh == 7 || this.PersonalWarehouse[num28].ThuocTinh2.ThuocTinhLoaiHinh == 7 || this.PersonalWarehouse[num28].ThuocTinh3.ThuocTinhLoaiHinh == 7 || this.PersonalWarehouse[num28].ThuocTinh4.ThuocTinhLoaiHinh == 7);
								if (flag111)
								{
									Form1.WriteLine(6, string.Concat(new object[]
									{
										"发现WG防VatPham  PersonalWarehouse  [",
										this.Userid,
										"]-[",
										this.UserName,
										"]  Position[",
										num28,
										"]  编号[",
										BitConverter.ToInt32(this.PersonalWarehouse[num28].ItemGlobal_ID, 0),
										"]  VatPhamTen称[",
										this.PersonalWarehouse[num28].DatDuocVatPhamTen_XungHao(),
										"]  VatPhamSoLuong[",
										BitConverter.ToInt32(this.PersonalWarehouse[num28].VatPhamSoLuong, 0),
										"]  ThuocTinh:[",
										this.PersonalWarehouse[num28].FLD_MAGIC0,
										",",
										this.PersonalWarehouse[num28].FLD_MAGIC1,
										",",
										this.PersonalWarehouse[num28].FLD_MAGIC2,
										",",
										this.PersonalWarehouse[num28].FLD_MAGIC3,
										",",
										this.PersonalWarehouse[num28].FLD_MAGIC4,
										"]"
									}));
									this.PersonalWarehouse[num28].VatPham_byte = new byte[World.KichThuoc_Cua1VatPham_TrongDatabase];
								}
							}
							else
							{
								bool flag112 = this.PersonalWarehouse[num28].ThuocTinh1.ThuocTinhLoaiHinh == 7 || this.PersonalWarehouse[num28].ThuocTinh2.ThuocTinhLoaiHinh == 7 || this.PersonalWarehouse[num28].ThuocTinh3.ThuocTinhLoaiHinh == 7 || this.PersonalWarehouse[num28].ThuocTinh4.ThuocTinhLoaiHinh == 7;
								if (flag112)
								{
									Form1.WriteLine(6, string.Concat(new object[]
									{
										"发现WG防VatPham  PersonalWarehouse  [",
										this.Userid,
										"]-[",
										this.UserName,
										"]  Position[",
										num28,
										"]  编号[",
										BitConverter.ToInt32(this.PersonalWarehouse[num28].ItemGlobal_ID, 0),
										"]  VatPhamTen称[",
										this.PersonalWarehouse[num28].DatDuocVatPhamTen_XungHao(),
										"]  VatPhamSoLuong[",
										BitConverter.ToInt32(this.PersonalWarehouse[num28].VatPhamSoLuong, 0),
										"]  ThuocTinh:[",
										this.PersonalWarehouse[num28].FLD_MAGIC0,
										",",
										this.PersonalWarehouse[num28].FLD_MAGIC1,
										",",
										this.PersonalWarehouse[num28].FLD_MAGIC2,
										",",
										this.PersonalWarehouse[num28].FLD_MAGIC3,
										",",
										this.PersonalWarehouse[num28].FLD_MAGIC4,
										"]"
									}));
									this.PersonalWarehouse[num28].VatPham_byte = new byte[World.KichThuoc_Cua1VatPham_TrongDatabase];
								}
							}
						}
						catch (Exception ex14)
						{
							string[] array38 = new string[24];
							array38[0] = "查VatPham错误                PersonalWarehouse  错误    [";
							array38[1] = this.Userid;
							array38[2] = "]-[";
							array38[3] = this.UserName;
							array38[4] = "]  Position[";
							array38[5] = num28.ToString();
							array38[6] = "]  编号[";
							array38[7] = BitConverter.ToInt32(this.PersonalWarehouse[num28].ItemGlobal_ID, 0).ToString();
							array38[8] = "]  VatPhamTen称[";
							array38[9] = this.PersonalWarehouse[num28].DatDuocVatPhamTen_XungHao();
							array38[10] = "]  VatPhamSoLuong[";
							array38[11] = BitConverter.ToInt32(this.PersonalWarehouse[num28].VatPhamSoLuong, 0).ToString();
							array38[12] = "]  ThuocTinh:[";
							array38[13] = this.PersonalWarehouse[num28].FLD_MAGIC0.ToString();
							array38[14] = ",";
							string[] array39 = array38;
							array39[15] = this.PersonalWarehouse[num28].FLD_MAGIC1.ToString();
							array39[16] = ",";
							array39[17] = this.PersonalWarehouse[num28].FLD_MAGIC2.ToString();
							array39[18] = ",";
							array39[19] = this.PersonalWarehouse[num28].FLD_MAGIC3.ToString();
							array39[20] = ",";
							array39[21] = this.PersonalWarehouse[num28].FLD_MAGIC4.ToString();
							array39[22] = "]";
							array39[23] = ((ex14 != null) ? ex14.ToString() : null);
							Form1.WriteLine(1, string.Concat(array39));
						}
					}
					num2 = num28;
					num28 = num2 + 1;
					continue;
					goto IL_4598;
				}
				userWarehouse.Dispose();
				num = 15;
				DataTable dataTable4 = RxjhClass.CreateStoreOnlineData(this.UserName, this.Userid);
				bool flag113 = dataTable4 == null && this.Client != null;
				if (flag113)
				{
					this.Client.Dispose();
					Form1.WriteLine(100, "Disconnected![Lấy dữ liệu kho online phạm sai lầm]");
					logo.logdis("Disconnected![Lấy dữ liệu kho online phạm sai lầm]");
				}
				byte[] array40 = (byte[])dataTable4.Rows[0]["FLD_ITEM"];
				int num30 = 0;
				while (num30 < 100)
				{
					byte[] array41 = new byte[World.KichThuoc_Cua1VatPham_TrongDatabase];
					bool flag114 = array40.Length >= num30 * World.KichThuoc_Cua1VatPham_TrongDatabase + World.KichThuoc_Cua1VatPham_TrongDatabase;
					if (flag114)
					{
						try
						{
							Buffer.BlockCopy(array40, num30 * World.KichThuoc_Cua1VatPham_TrongDatabase, array41, 0, World.KichThuoc_Cua1VatPham_TrongDatabase);
						}
						catch (Exception ex15)
						{
							Console.WriteLine(ex15);
						}
					}
					IL_478E:
					this.PersonalStoreOnline[num30] = new X_Vat_Pham_Loai(array41, num30);
					byte[] array42 = new byte[4];
					Buffer.BlockCopy(this.PersonalStoreOnline[num30].VatPham_byte, World.VatPham_ThuocTinh_KichThuoc, array42, 0, 4);
					int num31 = BitConverter.ToInt32(array42, 0);
					bool flag115 = num31 > 0;
					bool flag116 = flag115 && DateTime.Now.Subtract(new DateTime(1970, 1, 1, 8, 0, 0).AddSeconds((double)num31)).TotalSeconds >= 0.0;
					bool flag117 = flag116;
					if (flag117)
					{
						this.HeThongNhacNho("Kho Online có vật phẩm quá thời hạn [" + this.PersonalStoreOnline[num30].DatDuocVatPhamTen_XungHao() + "], hệ thống đã xóa bỏ!", 9, "Thông báo");
						this.PersonalStoreOnline[num30].VatPham_byte = new byte[World.KichThuoc_Cua1VatPham_TrongDatabase];
					}
					num2 = num30;
					num30 = num2 + 1;
					continue;
					goto IL_478E;
				}
				dataTable4.Dispose();
				DataTable userPublicWarehouse = RxjhClass.GetUserPublicWarehouse(this.Userid);
				bool flag118 = userPublicWarehouse == null && this.Client != null;
				if (flag118)
				{
					this.Client.Dispose();
					Form1.WriteLine(100, "Disconnected![Mã dis 66]");
					logo.logdis("Disconnected![Mã dis 66]");
				}
				byte[] array43 = (byte[])userPublicWarehouse.Rows[0]["FLD_ITEM"];
				this.ComprehensiveWarehouseEquipmentDataVersion = (int)userPublicWarehouse.Rows[0]["FLD_ZBVER"];
				byte[] array44 = (byte[])userPublicWarehouse.Rows[0]["FLD_ITIME"];
				try
				{
					this.ComprehensiveWarehouseMoney = long.Parse(userPublicWarehouse.Rows[0]["FLD_MONEY"].ToString());
				}
				catch
				{
					this.ComprehensiveWarehouseMoney = 0L;
				}
				int num32 = 0;
				while (num32 < 60)
				{
					byte[] array45 = new byte[World.KichThuoc_Cua1VatPham_TrongDatabase];
					bool flag119 = array43.Length >= num32 * World.KichThuoc_Cua1VatPham_TrongDatabase + World.KichThuoc_Cua1VatPham_TrongDatabase;
					if (flag119)
					{
						try
						{
							Buffer.BlockCopy(array43, num32 * World.KichThuoc_Cua1VatPham_TrongDatabase, array45, 0, World.KichThuoc_Cua1VatPham_TrongDatabase);
						}
						catch (Exception ex16)
						{
							Console.WriteLine(ex16);
						}
					}
					IL_5114:
					this.PublicWarehouse[num32] = new X_Vat_Pham_Loai(array45, num32);
					bool flag120 = this.PublicWarehouse[num32].GetVatPham_ID == 1008001507L;
					if (flag120)
					{
						this.PhaiChangMangTheoAoChang_HanhLy = true;
					}
					byte[] array46 = new byte[4];
					Buffer.BlockCopy(this.PublicWarehouse[num32].VatPham_byte, World.VatPham_ThuocTinh_KichThuoc, array46, 0, 4);
					int num33 = BitConverter.ToInt32(array46, 0);
					bool flag121 = num33 > 0 && DateTime.Now.Subtract(new DateTime(1970, 1, 1, 8, 0, 0).AddSeconds((double)num33)).TotalSeconds >= 0.0;
					if (flag121)
					{
						this.HeThongNhacNho("Công cộng nhà kho có vật phẩm quá thời hạn [" + this.PublicWarehouse[num32].DatDuocVatPhamTen_XungHao() + "], hệ thống đã xóa bỏ!", 9, "Thông báo");
						this.PublicWarehouse[num32].VatPham_byte = new byte[World.KichThuoc_Cua1VatPham_TrongDatabase];
					}
					bool flag122 = World.AllItmelog == 1;
					if (flag122)
					{
						try
						{
							bool flag123 = this.PublicWarehouse[num32].DatDuocVatPhamViTriLoaiHinh() != 1 && this.PublicWarehouse[num32].DatDuocVatPhamViTriLoaiHinh() != 2 && this.PublicWarehouse[num32].DatDuocVatPhamViTriLoaiHinh() != 5 && this.PublicWarehouse[num32].DatDuocVatPhamViTriLoaiHinh() != 6;
							if (flag123)
							{
								bool flag124 = this.PublicWarehouse[num32].DatDuocVatPhamViTriLoaiHinh() != 4 && this.PublicWarehouse[num32].DatDuocVatPhamViTriLoaiHinh() == 12 && (this.PublicWarehouse[num32].ThuocTinh1.ThuocTinhLoaiHinh == 7 || this.PublicWarehouse[num32].ThuocTinh2.ThuocTinhLoaiHinh == 7 || this.PublicWarehouse[num32].ThuocTinh3.ThuocTinhLoaiHinh == 7 || this.PublicWarehouse[num32].ThuocTinh4.ThuocTinhLoaiHinh == 7);
								if (flag124)
								{
									Form1.WriteLine(6, string.Concat(new object[]
									{
										"发现WG防VatPham  PublicWarehouse  [",
										this.Userid,
										"]-[",
										this.UserName,
										"]  Position[",
										num32,
										"]  编号[",
										BitConverter.ToInt32(this.PublicWarehouse[num32].ItemGlobal_ID, 0),
										"]  VatPhamTen称[",
										this.PublicWarehouse[num32].DatDuocVatPhamTen_XungHao(),
										"]  VatPhamSoLuong[",
										BitConverter.ToInt32(this.PublicWarehouse[num32].VatPhamSoLuong, 0),
										"]  ThuocTinh:[",
										this.PublicWarehouse[num32].FLD_MAGIC0,
										",",
										this.PublicWarehouse[num32].FLD_MAGIC1,
										",",
										this.PublicWarehouse[num32].FLD_MAGIC2,
										",",
										this.PublicWarehouse[num32].FLD_MAGIC3,
										",",
										this.PublicWarehouse[num32].FLD_MAGIC4,
										"]"
									}));
									this.PublicWarehouse[num32].VatPham_byte = new byte[World.KichThuoc_Cua1VatPham_TrongDatabase];
								}
							}
							else
							{
								bool flag125 = this.PublicWarehouse[num32].ThuocTinh1.ThuocTinhLoaiHinh == 7 || this.PublicWarehouse[num32].ThuocTinh2.ThuocTinhLoaiHinh == 7 || this.PublicWarehouse[num32].ThuocTinh3.ThuocTinhLoaiHinh == 7 || this.PublicWarehouse[num32].ThuocTinh4.ThuocTinhLoaiHinh == 7;
								if (flag125)
								{
									Form1.WriteLine(6, string.Concat(new object[]
									{
										"发现WG防VatPham  PublicWarehouse  [",
										this.Userid,
										"]-[",
										this.UserName,
										"]  Position[",
										num32,
										"]  编号[",
										BitConverter.ToInt32(this.PublicWarehouse[num32].ItemGlobal_ID, 0),
										"]  VatPhamTen称[",
										this.PublicWarehouse[num32].DatDuocVatPhamTen_XungHao(),
										"]  VatPhamSoLuong[",
										BitConverter.ToInt32(this.PublicWarehouse[num32].VatPhamSoLuong, 0),
										"]  ThuocTinh:[",
										this.PublicWarehouse[num32].FLD_MAGIC0,
										",",
										this.PublicWarehouse[num32].FLD_MAGIC1,
										",",
										this.PublicWarehouse[num32].FLD_MAGIC2,
										",",
										this.PublicWarehouse[num32].FLD_MAGIC3,
										",",
										this.PublicWarehouse[num32].FLD_MAGIC4,
										"]"
									}));
									this.PublicWarehouse[num32].VatPham_byte = new byte[World.KichThuoc_Cua1VatPham_TrongDatabase];
								}
							}
						}
						catch (Exception ex17)
						{
							string[] array47 = new string[24];
							array47[0] = "查VatPham错误                PersonalWarehouse  错误  [";
							array47[1] = this.Userid;
							array47[2] = "]-[";
							array47[3] = this.UserName;
							array47[4] = "]  Position[";
							array47[5] = num32.ToString();
							array47[6] = "]  编号[";
							array47[7] = BitConverter.ToInt32(this.PublicWarehouse[num32].ItemGlobal_ID, 0).ToString();
							array47[8] = "]  VatPhamTen称[";
							array47[9] = this.PublicWarehouse[num32].DatDuocVatPhamTen_XungHao();
							array47[10] = "]  VatPhamSoLuong[";
							array47[11] = BitConverter.ToInt32(this.PublicWarehouse[num32].VatPhamSoLuong, 0).ToString();
							array47[12] = "]  ThuocTinh:[";
							array47[13] = this.PublicWarehouse[num32].FLD_MAGIC0.ToString();
							array47[14] = ",";
							string[] array48 = array47;
							array48[15] = this.PublicWarehouse[num32].FLD_MAGIC1.ToString();
							array48[16] = ",";
							array48[17] = this.PublicWarehouse[num32].FLD_MAGIC2.ToString();
							array48[18] = ",";
							array48[19] = this.PublicWarehouse[num32].FLD_MAGIC3.ToString();
							array48[20] = ",";
							array48[21] = this.PublicWarehouse[num32].FLD_MAGIC4.ToString();
							array48[22] = "]";
							array48[23] = ((ex17 != null) ? ex17.ToString() : null);
							Form1.WriteLine(1, string.Concat(array48));
						}
					}
					num2 = num32;
					num32 = num2 + 1;
					continue;
					goto IL_5114;
				}
				userPublicWarehouse.Dispose();
				byte[] array49 = (byte[])dbtoDataTable.Rows[0]["FLD_STIME"];
				bool flag126 = array49 != null && array49.Length > 1;
				if (flag126)
				{
					byte[] array50 = new byte[16];
					Buffer.BlockCopy(array49, 0, array50, 0, 16);
					for (int num34 = 0; num34 < 40; num34 = num2 + 1)
					{
						try
						{
							byte[] array51 = new byte[4];
							byte[] array52 = new byte[4];
							Buffer.BlockCopy(array50, num34 * 8, array51, 0, 4);
							Buffer.BlockCopy(array50, num34 * 8 + 4, array52, 0, 4);
							bool flag127 = BitConverter.ToInt32(array51, 0) <= 0;
							if (flag127)
							{
								break;
							}
							bool flag128 = !this.TimeMedicine.ContainsKey(BitConverter.ToInt32(array51, 0));
							if (flag128)
							{
								X_Thoi_Gian_Duoc_Pham_Loai x_Thoi_Gian_Duoc_Pham_Loai = new X_Thoi_Gian_Duoc_Pham_Loai();
								x_Thoi_Gian_Duoc_Pham_Loai.DuocPhamID = BitConverter.ToInt32(array51, 0);
								x_Thoi_Gian_Duoc_Pham_Loai.ThoiGian = BitConverter.ToUInt32(array52, 0);
								this.TimeMedicine.Add(x_Thoi_Gian_Duoc_Pham_Loai.DuocPhamID, x_Thoi_Gian_Duoc_Pham_Loai);
							}
						}
						catch (Exception ex18)
						{
							Console.WriteLine(ex18);
						}
						num2 = num34;
					}
				}
				string text = dbtoDataTable.Rows[0]["FLD_CHTIME"].ToString();
				bool flag129 = text != "";
				if (flag129)
				{
					string[] array53 = text.Split(new char[] { ';' });
					try
					{
						for (int num35 = 0; num35 < array53.Length; num35 = num2 + 1)
						{
							string[] array54 = array53[num35].Split(new char[] { ',' });
							bool flag130 = !this.TitleDrug.ContainsKey(int.Parse(array54[0]));
							if (flag130)
							{
								X_Xung_Hao_Duoc_Pham_Loai x_Xung_Hao_Duoc_Pham_Loai = new X_Xung_Hao_Duoc_Pham_Loai();
								x_Xung_Hao_Duoc_Pham_Loai.DuocPhamID = int.Parse(array54[0]);
								x_Xung_Hao_Duoc_Pham_Loai.ThoiGian = uint.Parse(array54[1]);
								this.TitleDrug.Add(x_Xung_Hao_Duoc_Pham_Loai.DuocPhamID, x_Xung_Hao_Duoc_Pham_Loai);
							}
							num2 = num35;
						}
					}
					catch
					{
					}
				}
				num = 16;
				this.PersonalMedicine = null;
				bool flag131 = !dbtoDataTable.Rows[0]["FLD_CTIME"].Equals(null);
				if (flag131)
				{
					this.PersonalMedicine = (byte[])dbtoDataTable.Rows[0]["FLD_CTIME"];
				}
				this._List_Pill_Hour = "";
				bool flag132 = !dbtoDataTable.Rows[0]["FLD_CTIME_STR"].Equals(null);
				if (flag132)
				{
					this._List_Pill_Hour = dbtoDataTable.Rows[0]["FLD_CTIME_STR"].ToString();
				}
				bool flag133 = !dbtoDataTable.Rows[0]["FLD_CTIMENEW"].Equals(null);
				if (flag133)
				{
					this.AdditionalStatusItemsNew = (byte[])dbtoDataTable.Rows[0]["FLD_CTIMENEW"];
				}
				byte[] array55 = new byte[16];
				Buffer.BlockCopy(array44, 0, array55, 0, 16);
				for (int num36 = 0; num36 < 2; num36 = num2 + 1)
				{
					try
					{
						byte[] array56 = new byte[4];
						byte[] array57 = new byte[4];
						Buffer.BlockCopy(array55, num36 * 8, array56, 0, 4);
						Buffer.BlockCopy(array55, num36 * 8 + 4, array57, 0, 4);
						DateTime dateTime2 = new DateTime(1970, 1, 1, 8, 0, 0).AddSeconds((double)BitConverter.ToInt32(array57, 0));
						bool flag134 = !(dateTime2 < DateTime.Now) && BitConverter.ToInt32(array56, 0) > 0 && !this.PublicDrugs.ContainsKey(BitConverter.ToInt32(array56, 0));
						if (flag134)
						{
							X_Cong_Huu_Duoc_Pham_Loai x_Cong_Huu_Duoc_Pham_Loai = new X_Cong_Huu_Duoc_Pham_Loai();
							x_Cong_Huu_Duoc_Pham_Loai.DuocPhamID = BitConverter.ToInt32(array56, 0);
							x_Cong_Huu_Duoc_Pham_Loai.ThoiGian = BitConverter.ToUInt32(array57, 0);
							this.PublicDrugs.Add(x_Cong_Huu_Duoc_Pham_Loai.DuocPhamID, x_Cong_Huu_Duoc_Pham_Loai);
						}
					}
					catch (Exception ex19)
					{
						Console.WriteLine(ex19);
					}
					num2 = num36;
				}
				num = 17;
				byte[] array58 = null;
				bool flag135 = dbtoDataTable.Rows[0]["FLD_DOORS"] != null;
				if (flag135)
				{
					array58 = (byte[])dbtoDataTable.Rows[0]["FLD_DOORS"];
				}
				this.ThoLinhPhu_ToaDo.Clear();
				bool flag136 = array58.Length >= 128;
				if (flag136)
				{
					for (int num37 = 0; num37 < 30; num37 = num2 + 1)
					{
						try
						{
							byte[] array59 = new byte[4];
							byte[] array60 = new byte[4];
							byte[] array61 = new byte[4];
							byte[] array62 = new byte[4];
							byte[] array63 = new byte[14];
							Buffer.BlockCopy(array58, num37 * 32 + 15, array62, 0, 4);
							Buffer.BlockCopy(array58, num37 * 32 + 19, array59, 0, 4);
							Buffer.BlockCopy(array58, num37 * 32 + 23, array60, 0, 4);
							Buffer.BlockCopy(array58, num37 * 32 + 27, array61, 0, 4);
							Buffer.BlockCopy(array58, num37 * 32, array63, 0, 14);
							string text2 = Encoding.Default.GetString(array63).Trim();
							bool flag137 = (double)BitConverter.ToSingle(array59, 0) != 0.0 || (double)BitConverter.ToSingle(array60, 0) != 0.0 || BitConverter.ToInt32(array62, 0) != 0;
							if (flag137)
							{
								X_Toa_Do_Class x_Toa_Do_Class = new X_Toa_Do_Class(BitConverter.ToSingle(array59, 0), BitConverter.ToSingle(array60, 0), BitConverter.ToSingle(array61, 0), BitConverter.ToInt32(array62, 0));
								x_Toa_Do_Class.Rxjh_name = text2;
								bool flag138 = this.ThoLinhPhu_ToaDo.ContainsKey(10 + num37);
								if (flag138)
								{
									this.ThoLinhPhu_ToaDo.Remove(10 + num37);
								}
								this.ThoLinhPhu_ToaDo.Add(10 + num37, x_Toa_Do_Class);
							}
						}
						catch
						{
						}
						num2 = num37;
					}
				}
				num = 18;
				DataTable userNameBp = RxjhClass.GetUserNameBp(this.UserName);
				bool flag139 = userNameBp != null;
				if (flag139)
				{
					this.GangId = (int)userNameBp.Rows[0]["Id"];
					this.GangName = userNameBp.Rows[0]["G_Name"].ToString();
					this.GangCharacterLevel = (int)userNameBp.Rows[0]["leve"];
					DataTable dbtoDataTable2 = DBA.GetDBToDataTable(string.Format("SELECT  leve,BangPhaiTroCap  FROM  TBL_XWWL_Guild  WHERE  ID  ={0}", this.GangId));
					bool flag140 = dbtoDataTable2 != null;
					if (flag140)
					{
						this.GangSupportString = dbtoDataTable2.Rows[0]["BangPhaiTroCap"].ToString();
						this.GangLevel = (int)dbtoDataTable2.Rows[0]["leve"];
						dbtoDataTable2.Dispose();
					}
					this.GangServiceWords = (int)userNameBp.Rows[0]["MonPhucWord"];
					this.GangDoorClothesColor = (int)userNameBp.Rows[0]["MonPhucMauSac"];
					try
					{
						bool flag141 = userNameBp.Rows[0]["Mh"] != DBNull.Value;
						if (flag141)
						{
							this.GangBadge = (byte[])userNameBp.Rows[0]["Mh"];
						}
					}
					catch (Exception ex20)
					{
						Form1.WriteLine(2, "ReadGangDataerror  " + this.Userid + "    " + ex20.Message);
					}
					DataTable dbtoDataTable3 = DBA.GetDBToDataTable(string.Format("SELECT  FLD_JoinTime  FROM  TBL_XWWL_GuildMember  WHERE  FLD_NAME ='{0}'", this.UserName));
					bool flag142 = dbtoDataTable3 != null && dbtoDataTable3.Rows.Count > 0;
					if (flag142)
					{
						this.Gang_TimeJoin = (DateTime)dbtoDataTable3.Rows[0]["FLD_JoinTime"];
					}
					userNameBp.Dispose();
					dbtoDataTable2.Dispose();
					dbtoDataTable3.Dispose();
				}
				DataTable userNameThienPhu = RxjhClass.GetUserNameThienPhu(this.UserName);
				bool flag143 = userNameThienPhu != null;
				if (flag143)
				{
					this.FLD_TP_CongLuc_LV = (int)userNameThienPhu.Rows[0]["FLD_TP_CongLuc_LV"];
					this.FLD_TP_PhongThu_LV = (int)userNameThienPhu.Rows[0]["FLD_TP_PhongNgu_LV"];
					this.FLD_TP_CLVC_LV = (int)userNameThienPhu.Rows[0]["FLD_TP_CLVC_LV"];
					this.FLD_TP_ULPT_LV = (int)userNameThienPhu.Rows[0]["FLD_TP_ULPT_LV"];
					this.FLD_TP_SinhMenh_LV = (int)userNameThienPhu.Rows[0]["FLD_TP_SinhMenh_LV"];
					this.FLD_TP_NoiCong_LV = (int)userNameThienPhu.Rows[0]["FLD_TP_NoiCong_LV"];
					this.FLD_TP_NeTranh_LV = (int)userNameThienPhu.Rows[0]["FLD_TP_NeTranh_LV"];
					this.FLD_TP_ChinhXac_LV = (int)userNameThienPhu.Rows[0]["FLD_TP_ChinhXac_LV"];
					userNameThienPhu.Dispose();
				}
				num = 19;
				num = 20;
				this.TinhToan_NhanVatCoBan_DuLieu();
				dbtoDataTable.Dispose();
				num = 21;
				this.EquipmentDataVersion = 1;
				this.ComprehensiveWarehouseEquipmentDataVersion = 1;
			}
			catch (Exception ex21)
			{
				Form1.WriteLine(1, string.Concat(new object[] { num, "|ReadCharacterDataerror  ", this.Userid, "    ", ex21.Message }));
				this.Client.Dispose();
				Form1.WriteLine(100, "Disconnected![Mã dis 67]");
				logo.logdis("Disconnected![Mã dis 67]");
			}
		}

		// Token: 0x06000F52 RID: 3922 RVA: 0x0017F394 File Offset: 0x0017D594
		public void CalculateMartialArtsAttackPowerOfHusbandAndWifeData()
		{
			bool flag = this.VoCongMoi[2, 16] != null;
			if (flag)
			{
				List<int> list = new List<int>();
				List<int> list2 = new List<int>();
				for (int i = 0; i < 32; i++)
				{
					bool flag2 = this.VoCongMoi[3, i] != null;
					if (flag2)
					{
						int num = this.VoCongMoi[3, i].FLD_AT + (this.VoCongMoi[3, i].VoCong_DangCap - 1) * this.VoCongMoi[3, i].FLD_MoiCapThemNguyHai / World.ThangThienKyNang_CapDoTangThem;
						bool flag3 = num > 0;
						if (flag3)
						{
							this.ThangThienKhiCong_CapDoVoCong = (double)this.VoCongMoi[3, i].VoCong_DangCap;
							list.Add(num);
							int num2 = this.VoCongMoi[3, i].FLD_MP + (this.VoCongMoi[3, i].VoCong_DangCap - 1) * this.VoCongMoi[3, i].FLD_MoiCapThemMP;
							list2.Add(num2);
						}
					}
				}
				for (int j = 0; j < 32; j++)
				{
					bool flag4 = this.VoCongMoi[0, j] != null;
					if (flag4)
					{
						int num3 = this.VoCongMoi[0, j].FLD_AT + (this.VoCongMoi[0, j].VoCong_DangCap - 1) * this.VoCongMoi[0, j].FLD_MoiCapThemNguyHai / World.ThangThienKyNang_CapDoTangThem;
						bool flag5 = num3 > 0;
						if (flag5)
						{
							list.Add(num3);
							list2.Add(this.VoCongMoi[0, j].FLD_MP);
						}
					}
				}
				int[] array = list.ToArray();
				int[] array2 = list2.ToArray();
				Array.Sort<int, int>(array, array2);
				bool flag6 = array.Length != 0;
				if (flag6)
				{
					this.MartialArtsAttackPowerOfHusbandAndWife = array[array.Length - 1];
					this.MartialArtsAttackPowerOfHusbandAndWifeMP = array2[array2.Length - 1];
				}
			}
		}

		// Token: 0x06000F53 RID: 3923 RVA: 0x0017F5B0 File Offset: 0x0017D7B0
		public void ReadGangData()
		{
			DataTable userNameBp = RxjhClass.GetUserNameBp(this.UserName);
			bool flag = userNameBp != null;
			if (flag)
			{
				this.GangId = (int)userNameBp.Rows[0]["Id"];
				this.GangName = userNameBp.Rows[0]["G_Name"].ToString();
				this.GangCharacterLevel = (int)userNameBp.Rows[0]["leve"];
				DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT  leve  FROM  TBL_XWWL_Guild  WHERE  ID  ={0}", this.GangId));
				bool flag2 = dbtoDataTable != null;
				if (flag2)
				{
					this.GangLevel = (int)dbtoDataTable.Rows[0]["leve"];
					dbtoDataTable.Dispose();
				}
				this.GangServiceWords = (int)userNameBp.Rows[0]["MonPhucWord"];
				this.GangDoorClothesColor = (int)userNameBp.Rows[0]["MonPhucMauSac"];
				try
				{
					bool flag3 = userNameBp.Rows[0]["Mh"] != DBNull.Value;
					if (flag3)
					{
						this.GangBadge = (byte[])userNameBp.Rows[0]["Mh"];
					}
				}
				catch (Exception ex)
				{
					Form1.WriteLine(2, "读出BangPhaiSoLieuerror      " + this.Userid + "            " + ex.Message);
				}
				userNameBp.Dispose();
			}
			else
			{
				this.GangId = 0;
				this.GangName = string.Empty;
				this.GangLevel = 0;
				this.GangCharacterLevel = 0;
				this.GangDoorClothesColor = 0;
				this.GangServiceWords = 0;
				this.GangBadge = null;
			}
		}

		// Token: 0x06000F54 RID: 3924 RVA: 0x0017F7A0 File Offset: 0x0017D9A0
		public void UpdateBangPhai_Level(string string_11)
		{
			try
			{
				DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT  *  FROM  TBL_XWWL_Guild  WHERE  G_Master  ='{0}'", string_11));
				bool flag = dbtoDataTable != null;
				if (flag)
				{
					int num = (int)dbtoDataTable.Rows[0]["Thang"];
					int num2 = (int)dbtoDataTable.Rows[0]["ID"];
					int num3 = (int)dbtoDataTable.Rows[0]["leve"];
					int num4 = 5;
					bool flag2 = num >= 3 && num < 8;
					if (flag2)
					{
						num4 = 6;
					}
					else
					{
						bool flag3 = num >= 8;
						if (flag3)
						{
							num4 = 7;
						}
					}
					int num5 = num4;
					bool flag4 = num3 != num5;
					if (flag4)
					{
						try
						{
							DBA.ExeSqlCommand(string.Format("UPDATE  TBL_XWWL_Guild  SET  leve={1}  WHERE  ID={0}", num2, num4));
						}
						catch (Exception ex)
						{
							Form1.WriteLine(1, "BangChien  UpdateBangPhai_Level()  error：" + ((ex != null) ? ex.ToString() : null));
							Form1.WriteLine(100, "BangChien  UpdateBangPhai_Level()  error：" + ((ex != null) ? ex.ToString() : null));
						}
					}
					dbtoDataTable.Dispose();
				}
			}
			catch (Exception ex2)
			{
				Form1.WriteLine(1, "BangChien  UpdateBangPhai_Level()  error：" + ((ex2 != null) ? ex2.ToString() : null));
				Form1.WriteLine(100, "BangChien  UpdateBangPhai_Level    error：" + ((ex2 != null) ? ex2.ToString() : null));
			}
		}

		// Token: 0x06000F55 RID: 3925 RVA: 0x0017F950 File Offset: 0x0017DB50
		public void Auto_Learn_Skill()
		{
			bool flag = this.Player_Job_leve == 5 && this.Player_Job != 8 && this.Player_Job != 9;
			if (flag)
			{
				bool flag2 = this.VoCongMoi[0, 25] == null;
				if (flag2)
				{
					this.Client.Player.LearningSkills(0, 25, 0);
				}
				bool flag3 = this.VoCongMoi[0, 26] == null;
				if (flag3)
				{
					this.Client.Player.LearningSkills(0, 26, 0);
				}
				bool flag4 = this.VoCongMoi[0, 27] == null;
				if (flag4)
				{
					this.Client.Player.LearningSkills(0, 27, 0);
				}
			}
			bool flag5 = this.Player_Job_leve == 6 && this.Player_Job != 8 && this.Player_Job != 9 && this.Player_Job != 11;
			if (flag5)
			{
				bool flag6 = this.VoCongMoi[3, 1] == null;
				if (flag6)
				{
					this.Client.Player.LearningSkills(3, 1, 0);
				}
				bool flag7 = this.VoCongMoi[3, 2] == null;
				if (flag7)
				{
					this.Client.Player.LearningSkills(3, 2, 0);
				}
			}
			bool flag8 = this.Player_Job_leve == 7 && this.Player_Job != 8 && this.Player_Job != 9 && this.Player_Job != 11;
			if (flag8)
			{
				bool flag9 = this.VoCongMoi[3, 4] == null;
				if (flag9)
				{
					this.Client.Player.LearningSkills(3, 4, 0);
				}
				bool flag10 = this.VoCongMoi[3, 5] == null;
				if (flag10)
				{
					this.Client.Player.LearningSkills(3, 5, 0);
				}
			}
			bool flag11 = this.Player_Job_leve == 8 && this.Player_Job != 8 && this.Player_Job != 9 && this.Player_Job != 11;
			if (flag11)
			{
				bool flag12 = this.VoCongMoi[3, 7] == null;
				if (flag12)
				{
					this.Client.Player.LearningSkills(3, 7, 0);
				}
				bool flag13 = this.VoCongMoi[3, 8] == null;
				if (flag13)
				{
					this.Client.Player.LearningSkills(3, 8, 0);
				}
			}
			bool flag14 = this.Player_Job_leve == 9 && this.Player_Job != 8 && this.Player_Job != 9 && this.Player_Job != 11;
			if (flag14)
			{
				bool flag15 = this.VoCongMoi[3, 10] == null;
				if (flag15)
				{
					this.Client.Player.LearningSkills(3, 10, 0);
				}
				bool flag16 = this.VoCongMoi[3, 11] == null;
				if (flag16)
				{
					this.Client.Player.LearningSkills(3, 11, 0);
				}
			}
			bool flag17 = this.Player_Job_leve == 10 && this.Player_Job != 8 && this.Player_Job != 9 && this.Player_Job != 11;
			if (flag17)
			{
				bool flag18 = this.VoCongMoi[3, 13] == null;
				if (flag18)
				{
					this.Client.Player.LearningSkills(3, 13, 0);
				}
				bool flag19 = this.VoCongMoi[3, 14] == null;
				if (flag19)
				{
					this.Client.Player.LearningSkills(3, 14, 0);
				}
			}
			bool flag20 = this.Player_Job_leve == 11 && this.Player_Job != 8 && this.Player_Job != 9 && this.Player_Job != 11;
			if (flag20)
			{
				bool flag21 = this.VoCongMoi[3, 16] == null;
				if (flag21)
				{
					this.Client.Player.LearningSkills(3, 16, 0);
				}
				bool flag22 = this.VoCongMoi[3, 17] == null;
				if (flag22)
				{
					this.Client.Player.LearningSkills(3, 17, 0);
				}
			}
			bool flag23 = this.Player_Job == 10;
			if (flag23)
			{
				bool flag24 = this.VoCongMoi[0, 1] == null;
				if (flag24)
				{
					this.Client.Player.LearningSkills(0, 1, 0);
				}
				bool flag25 = this.VoCongMoi[0, 2] == null;
				if (flag25)
				{
					this.Client.Player.LearningSkills(0, 2, 0);
				}
			}
			bool flag26 = this.Player_Job == 11 || this.Player_Job == 12;
			if (flag26)
			{
				bool flag27 = this.Player_Job_leve == 6;
				if (flag27)
				{
					bool flag28 = this.VoCongMoi[3, 1] == null;
					if (flag28)
					{
						this.Client.Player.LearningSkills(3, 1, 0);
					}
					bool flag29 = this.VoCongMoi[3, 2] == null;
					if (flag29)
					{
						this.Client.Player.LearningSkills(3, 2, 0);
					}
					bool flag30 = this.VoCongMoi[3, 3] == null;
					if (flag30)
					{
						this.Client.Player.LearningSkills(3, 3, 0);
					}
				}
				bool flag31 = this.Player_Job_leve == 7;
				if (flag31)
				{
					bool flag32 = this.VoCongMoi[3, 5] == null;
					if (flag32)
					{
						this.Client.Player.LearningSkills(3, 5, 0);
					}
					bool flag33 = this.VoCongMoi[3, 6] == null;
					if (flag33)
					{
						this.Client.Player.LearningSkills(3, 6, 0);
					}
					bool flag34 = this.VoCongMoi[3, 7] == null;
					if (flag34)
					{
						this.Client.Player.LearningSkills(3, 7, 0);
					}
				}
				bool flag35 = this.Player_Job_leve == 8;
				if (flag35)
				{
					bool flag36 = this.VoCongMoi[3, 9] == null;
					if (flag36)
					{
						this.Client.Player.LearningSkills(3, 9, 0);
					}
					bool flag37 = this.VoCongMoi[3, 10] == null;
					if (flag37)
					{
						this.Client.Player.LearningSkills(3, 10, 0);
					}
					bool flag38 = this.VoCongMoi[3, 11] == null;
					if (flag38)
					{
						this.Client.Player.LearningSkills(3, 11, 0);
					}
				}
				bool flag39 = this.Player_Job_leve == 9;
				if (flag39)
				{
					bool flag40 = this.VoCongMoi[3, 13] == null;
					if (flag40)
					{
						this.Client.Player.LearningSkills(3, 13, 0);
					}
					bool flag41 = this.VoCongMoi[3, 14] == null;
					if (flag41)
					{
						this.Client.Player.LearningSkills(3, 14, 0);
					}
					bool flag42 = this.VoCongMoi[3, 15] == null;
					if (flag42)
					{
						this.Client.Player.LearningSkills(3, 15, 0);
					}
				}
				bool flag43 = this.Player_Job_leve == 10;
				if (flag43)
				{
					bool flag44 = this.VoCongMoi[3, 17] == null;
					if (flag44)
					{
						this.Client.Player.LearningSkills(3, 17, 0);
					}
					bool flag45 = this.VoCongMoi[3, 18] == null;
					if (flag45)
					{
						this.Client.Player.LearningSkills(3, 18, 0);
					}
					bool flag46 = this.VoCongMoi[3, 19] == null;
					if (flag46)
					{
						this.Client.Player.LearningSkills(3, 19, 0);
					}
				}
				bool flag47 = this.Player_Job_leve == 11;
				if (flag47)
				{
					bool flag48 = this.Player_Job == 12;
					if (flag48)
					{
						bool flag49 = this.VoCongMoi[3, 21] == null;
						if (flag49)
						{
							this.Client.Player.LearningSkills(3, 21, 0);
						}
						bool flag50 = this.VoCongMoi[3, 22] == null;
						if (flag50)
						{
							this.Client.Player.LearningSkills(3, 22, 0);
						}
					}
					bool flag51 = this.Player_Job == 11;
					if (flag51)
					{
						bool flag52 = this.VoCongMoi[3, 21] == null;
						if (flag52)
						{
							this.Client.Player.LearningSkills(3, 21, 0);
						}
						bool flag53 = this.VoCongMoi[3, 22] == null;
						if (flag53)
						{
							this.Client.Player.LearningSkills(3, 22, 0);
						}
						bool flag54 = this.VoCongMoi[3, 23] == null;
						if (flag54)
						{
							this.Client.Player.LearningSkills(3, 23, 0);
						}
					}
				}
			}
			bool flag55 = this.Player_Job == 8;
			if (flag55)
			{
				bool flag56 = this.VoCongMoi[3, 1] == null && this.Player_Job_leve >= 6;
				if (flag56)
				{
					X_Vo_Cong_Loai.LearnMartialArtsBook(this.Client.Player, 3, 1);
					X_Vo_Cong_Loai.LearnMartialArtsBook(this.Client.Player, 1, 10);
				}
				bool flag57 = World.GameVersion >= 17.0;
				if (flag57)
				{
					bool flag58 = this.VoCongMoi[3, 22] == null && this.Player_Job_leve >= 6;
					if (flag58)
					{
						X_Vo_Cong_Loai.LearnMartialArtsBook(this.Client.Player, 3, 22);
					}
					bool flag59 = this.VoCongMoi[3, 23] == null && this.Player_Job_leve >= 6;
					if (flag59)
					{
						X_Vo_Cong_Loai.LearnMartialArtsBook(this.Client.Player, 3, 23);
					}
					bool flag60 = this.VoCongMoi[3, 24] == null && this.Player_Job_leve >= 6;
					if (flag60)
					{
						X_Vo_Cong_Loai.LearnMartialArtsBook(this.Client.Player, 3, 24);
					}
				}
				else
				{
					bool flag61 = this.VoCongMoi[3, 17] == null && this.Player_Job_leve >= 6;
					if (flag61)
					{
						this.Client.Player.LearningSkills(3, 17, 1);
					}
					bool flag62 = this.VoCongMoi[3, 18] == null && this.Player_Job_leve >= 6;
					if (flag62)
					{
						this.Client.Player.LearningSkills(3, 18, 1);
					}
					bool flag63 = this.VoCongMoi[3, 19] == null && this.Player_Job_leve >= 6;
					if (flag63)
					{
						this.Client.Player.LearningSkills(3, 19, 1);
					}
				}
				bool flag64 = this.VoCongMoi[3, 5] == null && this.Player_Job_leve >= 7;
				if (flag64)
				{
					this.Client.Player.LearningSkills(3, 5, 1);
				}
				bool flag65 = this.VoCongMoi[3, 9] == null && this.Player_Job_leve >= 8;
				if (flag65)
				{
					this.Client.Player.LearningSkills(3, 9, 1);
				}
				bool flag66 = this.VoCongMoi[3, 13] == null && this.Player_Job_leve >= 9;
				if (flag66)
				{
					this.Client.Player.LearningSkills(3, 13, 1);
				}
				bool flag67 = this.VoCongMoi[3, 17] == null && this.Player_Job_leve >= 10;
				if (flag67)
				{
					this.Client.Player.LearningSkills(3, 17, 1);
				}
				bool flag68 = this.Player_Job_leve == 11;
				if (flag68)
				{
					bool flag69 = this.VoCongMoi[3, 20] == null;
					if (flag69)
					{
						this.Client.Player.LearningSkills(3, 20, 0);
					}
					bool flag70 = this.VoCongMoi[1, 21] == null;
					if (flag70)
					{
						this.Client.Player.LearningSkills(1, 21, 0);
					}
				}
				bool flag71 = this.VoCongMoi[0, 22] == null && this.Player_Job_leve >= 6;
				if (flag71)
				{
					this.Client.Player.LearningSkills(0, 22, 1);
				}
				bool flag72 = this.VoCongMoi[0, 23] == null && this.Player_Job_leve >= 7;
				if (flag72)
				{
					this.Client.Player.LearningSkills(0, 23, 1);
				}
				bool flag73 = this.VoCongMoi[0, 24] == null && this.Player_Job_leve >= 8;
				if (flag73)
				{
					this.Client.Player.LearningSkills(0, 24, 1);
				}
				bool flag74 = this.VoCongMoi[0, 25] == null && this.Player_Job_leve >= 7;
				if (flag74)
				{
					this.Client.Player.LearningSkills(0, 25, 1);
				}
				bool flag75 = this.VoCongMoi[0, 26] == null && this.Player_Job_leve >= 8;
				if (flag75)
				{
					this.Client.Player.LearningSkills(0, 26, 1);
				}
				bool flag76 = this.VoCongMoi[0, 27] == null && this.Player_Job_leve >= 9;
				if (flag76)
				{
					this.Client.Player.LearningSkills(0, 27, 1);
				}
				bool flag77 = this.VoCongMoi[0, 28] == null && this.Player_Job_leve >= 9;
				if (flag77)
				{
					this.Client.Player.LearningSkills(0, 28, 1);
				}
				bool flag78 = this.VoCongMoi[0, 17] == null && this.Player_Level >= 60;
				if (flag78)
				{
					this.Client.Player.LearningSkills(0, 17, 1);
				}
				bool flag79 = this.VoCongMoi[0, 21] == null && this.Player_Level >= 100;
				if (flag79)
				{
					this.Client.Player.LearningSkills(0, 21, 1);
				}
			}
			bool flag80 = this.Player_Job == 9;
			if (flag80)
			{
				bool flag81 = this.VoCongMoi[3, 13] == null && this.Player_Job_leve >= 6;
				if (flag81)
				{
					this.Client.Player.LearningSkills(3, 13, 1);
				}
				bool flag82 = this.VoCongMoi[3, 14] == null && this.Player_Job_leve >= 6;
				if (flag82)
				{
					this.Client.Player.LearningSkills(3, 14, 1);
				}
				bool flag83 = this.VoCongMoi[3, 15] == null && this.Player_Job_leve >= 6;
				if (flag83)
				{
					this.Client.Player.LearningSkills(3, 15, 1);
				}
				bool flag84 = this.VoCongMoi[3, 16] == null && this.Player_Job_leve >= 8;
				if (flag84)
				{
					this.Client.Player.LearningSkills(3, 16, 1);
				}
				bool flag85 = this.VoCongMoi[3, 17] == null && this.Player_Job_leve >= 8;
				if (flag85)
				{
					this.Client.Player.LearningSkills(3, 17, 1);
				}
				bool flag86 = this.VoCongMoi[3, 18] == null && this.Player_Job_leve >= 9;
				if (flag86)
				{
					this.Client.Player.LearningSkills(3, 18, 1);
				}
				bool flag87 = this.VoCongMoi[3, 19] == null && this.Player_Job_leve >= 9;
				if (flag87)
				{
					this.Client.Player.LearningSkills(3, 19, 1);
				}
				bool flag88 = this.VoCongMoi[3, 20] == null && this.Player_Job_leve >= 10;
				if (flag88)
				{
					this.Client.Player.LearningSkills(3, 20, 1);
				}
				bool flag89 = this.VoCongMoi[3, 21] == null && this.Player_Job_leve >= 10;
				if (flag89)
				{
					this.Client.Player.LearningSkills(3, 21, 1);
				}
				bool flag90 = this.Player_Job_leve >= 11;
				if (flag90)
				{
					bool flag91 = this.VoCongMoi[3, 22] == null;
					if (flag91)
					{
						this.Client.Player.LearningSkills(3, 22, 0);
					}
					bool flag92 = this.VoCongMoi[3, 23] == null;
					if (flag92)
					{
						this.Client.Player.LearningSkills(3, 23, 0);
					}
				}
				bool flag93 = this.Player_Level >= 25 && (this.VoCongMoi[2, 0] == null && this.VoCongMoi[2, 1] == null) && this.VoCongMoi[2, 2] == null;
				if (flag93)
				{
					this.Client.Player.LearningSkills(2, 0, 0);
					this.Client.Player.LearningSkills(2, 1, 0);
					this.Client.Player.LearningSkills(2, 2, 0);
				}
				bool flag94 = this.Player_Level >= 70 && (this.VoCongMoi[2, 3] == null && this.VoCongMoi[2, 4] == null && this.VoCongMoi[2, 5] == null) && this.VoCongMoi[2, 6] == null;
				if (flag94)
				{
					this.Client.Player.LearningSkills(2, 3, 0);
					this.Client.Player.LearningSkills(2, 4, 0);
					this.Client.Player.LearningSkills(2, 5, 0);
					this.Client.Player.LearningSkills(2, 6, 0);
				}
				bool flag95 = this.Player_Level >= 100 && (this.VoCongMoi[2, 7] == null && this.VoCongMoi[2, 8] == null && this.VoCongMoi[2, 9] == null && this.VoCongMoi[2, 10] == null) && this.VoCongMoi[2, 11] == null;
				if (flag95)
				{
					this.Client.Player.LearningSkills(2, 7, 0);
					this.Client.Player.LearningSkills(2, 8, 0);
					this.Client.Player.LearningSkills(2, 9, 0);
					this.Client.Player.LearningSkills(2, 10, 0);
					this.Client.Player.LearningSkills(2, 11, 0);
				}
			}
			bool flag96 = this.Player_Job == 5;
			if (flag96)
			{
				bool flag97 = this.VoCongMoi[1, 17] != null && this.Player_Job_leve >= 6;
				if (flag97)
				{
					X_Vo_Cong_Loai.LearnMartialArtsBook(this.Client.Player, 1, 17);
				}
				bool flag98 = this.VoCongMoi[1, 18] != null && this.Player_Job_leve >= 6;
				if (flag98)
				{
					X_Vo_Cong_Loai.LearnMartialArtsBook(this.Client.Player, 1, 18);
				}
				bool flag99 = this.VoCongMoi[1, 21] != null && this.Player_Job_leve >= 6;
				if (flag99)
				{
					X_Vo_Cong_Loai.LearnMartialArtsBook(this.Client.Player, 1, 21);
				}
				bool flag100 = this.VoCongMoi[1, 22] != null && this.Player_Job_leve >= 6;
				if (flag100)
				{
					X_Vo_Cong_Loai.LearnMartialArtsBook(this.Client.Player, 1, 22);
				}
				bool flag101 = this.VoCongMoi[1, 23] != null && this.Player_Job_leve >= 6;
				if (flag101)
				{
					X_Vo_Cong_Loai.LearnMartialArtsBook(this.Client.Player, 1, 23);
				}
			}
			bool flag102 = this.VoCongMoi[1, 2] != null;
			if (flag102)
			{
				this.Character_KhinhCong = 2;
			}
			else
			{
				bool flag103 = this.VoCongMoi[1, 1] != null;
				if (flag103)
				{
					this.Character_KhinhCong = 1;
				}
			}
		}

		// Token: 0x06000F56 RID: 3926 RVA: 0x00180D98 File Offset: 0x0017EF98
		public bool PhanDoan_TrangPhucTinhXao(long long_5, int int_109)
		{
			switch (int_109)
			{
			case 1:
				return long_5 == 115301001L || long_5 == 115302001L || long_5 == 125301001L || long_5 == 125302001L || long_5 == 215301001L || long_5 == 215302001L || long_5 == 225301001L || long_5 == 225302001L || long_5 == 315301001L || long_5 == 315302001L || long_5 == 325301001L || long_5 == 325302001L || long_5 == 415301001L || long_5 == 415302001L || long_5 == 425301001L || long_5 == 425302001L || long_5 == 515301001L || long_5 == 515302001L || long_5 == 525301001L || long_5 == 525302001L || long_5 == 715301001L || long_5 == 715302001L || long_5 == 725301001L || long_5 == 725302001L || long_5 == 815301001L || long_5 == 815302001L || long_5 == 825301001L || long_5 == 825302001L;
			case 2:
				return long_5 == 725502001L || long_5 == 725501001L || long_5 == 715502001L || long_5 == 715501001L || long_5 == 525502001L || long_5 == 525501001L || long_5 == 515502001L || long_5 == 515501001L || long_5 == 425502001L || long_5 == 425501001L || long_5 == 415502001L || long_5 == 415501001L || long_5 == 325502001L || long_5 == 325501001L || long_5 == 315502001L || long_5 == 315501001L || long_5 == 225502001L || long_5 == 225501001L || long_5 == 215502001L || long_5 == 215501001L || long_5 == 125502001L || long_5 == 125501001L || long_5 == 115502001L || long_5 == 115501001L || long_5 == 815501001L || long_5 == 815502001L || long_5 == 825501001L || long_5 == 825502001L;
			case 5:
				return long_5 == 115801001L || long_5 == 115802001L || long_5 == 125801001L || long_5 == 125802001L || long_5 == 215801001L || long_5 == 215802001L || long_5 == 225801001L || long_5 == 225802001L || long_5 == 315801001L || long_5 == 315802001L || long_5 == 325801001L || long_5 == 325802001L || long_5 == 415801001L || long_5 == 415802001L || long_5 == 425801001L || long_5 == 425802001L || long_5 == 515801001L || long_5 == 515802001L || long_5 == 525801001L || long_5 == 525802001L || long_5 == 715801001L || long_5 == 715802001L || long_5 == 725801001L || long_5 == 725802001L || long_5 == 815801001L || long_5 == 815802001L || long_5 == 825801001L || long_5 == 825802001L;
			case 6:
				return long_5 == 115401001L || long_5 == 115402001L || long_5 == 125401001L || long_5 == 125402001L || long_5 == 215401001L || long_5 == 215402001L || long_5 == 225401001L || long_5 == 225402001L || long_5 == 315401001L || long_5 == 315402001L || long_5 == 325401001L || long_5 == 325402001L || long_5 == 415401001L || long_5 == 415402001L || long_5 == 425401001L || long_5 == 425402001L || long_5 == 515401001L || long_5 == 515402001L || long_5 == 525401001L || long_5 == 525402001L || long_5 == 715401001L || long_5 == 715402001L || long_5 == 725401001L || long_5 == 725402001L || long_5 == 815401001L || long_5 == 815402001L || long_5 == 825401001L || long_5 == 825402001L;
			}
			return false;
		}

		// Token: 0x06000F57 RID: 3927 RVA: 0x00181290 File Offset: 0x0017F490
		public bool XacDinhPVPTrangBi(int int_109, int int_110)
		{
			PVPClass pvpclass;
			return World.PVP_TrangBi.TryGetValue(int_109, out pvpclass) && pvpclass.VatPhamDangCap == int_110;
		}

		// Token: 0x06000F58 RID: 3928 RVA: 0x001812C0 File Offset: 0x0017F4C0
		public bool XacDinhPVPTrangBiCuongHoa(int int_109)
		{
			PVPClass pvpclass;
			return World.PVP_TrangBi.TryGetValue(int_109, out pvpclass);
		}

		// Token: 0x06000F59 RID: 3929 RVA: 0x001812E0 File Offset: 0x0017F4E0
		public void PVPTrangBiTangThem()
		{
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			int num5 = 0;
			int num6;
			for (int i = 0; i < 6; i = num6 + 1)
			{
				bool flag = this.XacDinhPVPTrangBi((int)this.Item_Wear[i].GetVatPham_ID, 110);
				if (flag)
				{
					num6 = num;
					num = num6 + 1;
				}
				else
				{
					bool flag2 = this.XacDinhPVPTrangBi((int)this.Item_Wear[i].GetVatPham_ID, 120);
					if (flag2)
					{
						num6 = num2;
						num2 = num6 + 1;
					}
					else
					{
						bool flag3 = this.XacDinhPVPTrangBi((int)this.Item_Wear[i].GetVatPham_ID, 130);
						if (flag3)
						{
							num6 = num3;
							num3 = num6 + 1;
						}
						else
						{
							bool flag4 = this.XacDinhPVPTrangBi((int)this.Item_Wear[i].GetVatPham_ID, 140);
							if (flag4)
							{
								num6 = num4;
								num4 = num6 + 1;
							}
							else
							{
								bool flag5 = this.XacDinhPVPTrangBi((int)this.Item_Wear[i].GetVatPham_ID, 150);
								if (flag5)
								{
									num6 = num5;
									num5 = num6 + 1;
								}
							}
						}
					}
				}
				num6 = i;
			}
			bool flag6 = num > 0;
			if (flag6)
			{
				switch (this.Player_Job)
				{
				case 1:
					switch (num)
					{
					case 2:
						this.CharacterAdditionalCombatPower += 5;
						break;
					case 3:
						this.CharacterAdditionalCombatPower += 10;
						break;
					case 4:
						this.CharacterAdditionalCombatPower += 15;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 40;
						break;
					case 5:
						this.CharacterAdditionalCombatPower += 15;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 40;
						this.FLD_TrangBi_ThemVao_HP += 500;
						break;
					case 6:
						this.CharacterAdditionalCombatPower += 25;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_HP += 500;
						this.FLD_TrangBi_ThemVao_PhongNgu += 40;
						this.FLD_TrangBi_ThemVao_CongKich += 50;
						break;
					}
					break;
				case 2:
					switch (num)
					{
					case 2:
						this.CharacterAdditionalCombatPower += 5;
						break;
					case 3:
						this.CharacterAdditionalCombatPower += 10;
						break;
					case 4:
						this.CharacterAdditionalCombatPower += 15;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 40;
						break;
					case 5:
						this.CharacterAdditionalCombatPower += 15;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 40;
						this.FLD_TrangBi_ThemVao_HP += 500;
						break;
					case 6:
						this.CharacterAdditionalCombatPower += 25;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_HP += 500;
						this.FLD_TrangBi_ThemVao_PhongNgu += 90;
						break;
					}
					break;
				case 3:
					switch (num)
					{
					case 2:
						this.CharacterAdditionalCombatPower += 5;
						break;
					case 3:
						this.CharacterAdditionalCombatPower += 10;
						break;
					case 4:
						this.CharacterAdditionalCombatPower += 15;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 40;
						break;
					case 5:
						this.CharacterAdditionalCombatPower += 15;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 40;
						this.FLD_TrangBi_ThemVao_HP += 500;
						break;
					case 6:
						this.CharacterAdditionalCombatPower += 25;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_HP += 500;
						this.FLD_TrangBi_ThemVao_PhongNgu += 90;
						break;
					}
					break;
				case 4:
					switch (num)
					{
					case 2:
						this.CharacterAdditionalCombatPower += 5;
						break;
					case 3:
						this.CharacterAdditionalCombatPower += 10;
						break;
					case 4:
						this.CharacterAdditionalCombatPower += 15;
						this.FLD_TrangBi_ThemVao_PhongNgu += 40;
						this.FLD_TrangBi_ThemVao_CongKich += 20;
						break;
					case 5:
						this.CharacterAdditionalCombatPower += 15;
						this.FLD_TrangBi_ThemVao_PhongNgu += 40;
						this.FLD_TrangBi_ThemVao_HP += 500;
						this.FLD_TrangBi_ThemVao_CongKich += 20;
						break;
					case 6:
						this.CharacterAdditionalCombatPower += 25;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.2;
						this.FLD_TrangBi_ThemVao_HP += 500;
						this.FLD_TrangBi_ThemVao_PhongNgu += 40;
						this.FLD_TrangBi_ThemVao_CongKich += 20;
						break;
					}
					break;
				case 5:
					switch (num)
					{
					case 2:
						this.CharacterAdditionalCombatPower += 5;
						break;
					case 3:
						this.CharacterAdditionalCombatPower += 10;
						break;
					case 4:
						this.CharacterAdditionalCombatPower += 15;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 40;
						break;
					case 5:
						this.CharacterAdditionalCombatPower += 15;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 40;
						this.FLD_TrangBi_ThemVao_HP += 400;
						this.FLD_TrangBi_ThemVao_MP += 1000;
						break;
					case 6:
						this.CharacterAdditionalCombatPower += 25;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_HP += 400;
						this.FLD_TrangBi_ThemVao_PhongNgu += 40;
						this.FLD_TrangBi_ThemVao_CongKich += 50;
						this.FLD_TrangBi_ThemVao_MP += 1000;
						break;
					}
					break;
				case 6:
					switch (num)
					{
					case 2:
						this.CharacterAdditionalCombatPower += 5;
						break;
					case 3:
						this.CharacterAdditionalCombatPower += 10;
						break;
					case 4:
						this.CharacterAdditionalCombatPower += 15;
						this.FLD_TrangBi_ThemVao_PhongNgu += 40;
						this.FLD_TrangBi_ThemVao_CongKich += 20;
						break;
					case 5:
						this.CharacterAdditionalCombatPower += 15;
						this.FLD_TrangBi_ThemVao_PhongNgu += 40;
						this.FLD_TrangBi_ThemVao_HP += 500;
						this.FLD_TrangBi_ThemVao_CongKich += 20;
						break;
					case 6:
						this.CharacterAdditionalCombatPower += 25;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.2;
						this.FLD_TrangBi_ThemVao_HP += 500;
						this.FLD_TrangBi_ThemVao_PhongNgu += 40;
						this.FLD_TrangBi_ThemVao_CongKich += 20;
						break;
					}
					break;
				case 7:
					switch (num)
					{
					case 2:
						this.CharacterAdditionalCombatPower += 5;
						break;
					case 3:
						this.CharacterAdditionalCombatPower += 10;
						break;
					case 4:
						this.CharacterAdditionalCombatPower += 15;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 40;
						break;
					case 5:
						this.CharacterAdditionalCombatPower += 15;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 40;
						this.FLD_TrangBi_ThemVao_HP += 400;
						this.FLD_TrangBi_ThemVao_MP += 1000;
						break;
					case 6:
						this.CharacterAdditionalCombatPower += 25;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_HP += 400;
						this.FLD_TrangBi_ThemVao_PhongNgu += 90;
						this.FLD_TrangBi_ThemVao_MP += 1000;
						break;
					}
					break;
				case 8:
					switch (num)
					{
					case 2:
						this.CharacterAdditionalCombatPower += 5;
						break;
					case 3:
						this.CharacterAdditionalCombatPower += 12;
						break;
					case 4:
						this.CharacterAdditionalCombatPower += 12;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 40;
						break;
					case 5:
						this.CharacterAdditionalCombatPower += 12;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 40;
						this.FLD_TrangBi_ThemVao_HP += 500;
						break;
					case 6:
						this.CharacterAdditionalCombatPower += 25;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_HP += 500;
						this.FLD_TrangBi_ThemVao_PhongNgu += 40;
						this.FLD_TrangBi_ThemVao_CongKich += 50;
						break;
					}
					break;
				case 9:
					switch (num)
					{
					case 2:
						this.CharacterAdditionalCombatPower += 5;
						break;
					case 3:
						this.CharacterAdditionalCombatPower += 12;
						break;
					case 4:
						this.CharacterAdditionalCombatPower += 12;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 40;
						break;
					case 5:
						this.CharacterAdditionalCombatPower += 12;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 40;
						this.FLD_TrangBi_ThemVao_HP += 500;
						break;
					case 6:
						this.CharacterAdditionalCombatPower += 25;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_HP += 500;
						this.FLD_TrangBi_ThemVao_PhongNgu += 40;
						this.FLD_TrangBi_ThemVao_CongKich += 50;
						break;
					}
					break;
				case 10:
					switch (num)
					{
					case 2:
						this.CharacterAdditionalCombatPower += 5;
						break;
					case 3:
						this.CharacterAdditionalCombatPower += 10;
						break;
					case 4:
						this.CharacterAdditionalCombatPower += 15;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 40;
						break;
					case 5:
						this.CharacterAdditionalCombatPower += 15;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 40;
						this.FLD_TrangBi_ThemVao_HP += 500;
						break;
					case 6:
						this.CharacterAdditionalCombatPower += 25;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_HP += 500;
						this.FLD_TrangBi_ThemVao_PhongNgu += 90;
						break;
					}
					break;
				case 11:
					switch (num)
					{
					case 2:
						this.CharacterAdditionalCombatPower += 5;
						break;
					case 3:
						this.CharacterAdditionalCombatPower += 10;
						break;
					case 4:
						this.CharacterAdditionalCombatPower += 15;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 40;
						break;
					case 5:
						this.CharacterAdditionalCombatPower += 15;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 40;
						this.FLD_TrangBi_ThemVao_HP += 500;
						break;
					case 6:
						this.CharacterAdditionalCombatPower += 25;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_HP += 500;
						this.FLD_TrangBi_ThemVao_PhongNgu += 90;
						break;
					}
					break;
				case 12:
					switch (num)
					{
					case 2:
						this.CharacterAdditionalCombatPower += 5;
						break;
					case 3:
						this.CharacterAdditionalCombatPower += 10;
						break;
					case 4:
						this.CharacterAdditionalCombatPower += 15;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 40;
						break;
					case 5:
						this.CharacterAdditionalCombatPower += 15;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 40;
						this.FLD_TrangBi_ThemVao_HP += 500;
						break;
					case 6:
						this.CharacterAdditionalCombatPower += 25;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_HP += 500;
						this.FLD_TrangBi_ThemVao_PhongNgu += 90;
						break;
					}
					break;
				}
			}
			bool flag7 = num2 > 0;
			if (flag7)
			{
				switch (this.Player_Job)
				{
				case 1:
					switch (num2)
					{
					case 2:
						this.CharacterAdditionalCombatPower += 5;
						break;
					case 3:
						this.CharacterAdditionalCombatPower += 10;
						break;
					case 4:
						this.CharacterAdditionalCombatPower += 10;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 30;
						break;
					case 5:
						this.CharacterAdditionalCombatPower += 10;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 30;
						this.FLD_TrangBi_ThemVao_HP += 400;
						break;
					case 6:
						this.CharacterAdditionalCombatPower += 25;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_HP += 400;
						this.FLD_TrangBi_ThemVao_PhongNgu += 30;
						this.FLD_TrangBi_ThemVao_CongKich += 50;
						break;
					}
					break;
				case 2:
				case 3:
					switch (num2)
					{
					case 2:
						this.CharacterAdditionalCombatPower += 5;
						break;
					case 3:
						this.CharacterAdditionalCombatPower += 10;
						break;
					case 4:
						this.CharacterAdditionalCombatPower += 10;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 30;
						break;
					case 5:
						this.CharacterAdditionalCombatPower += 10;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 30;
						this.FLD_TrangBi_ThemVao_HP += 400;
						break;
					case 6:
						this.CharacterAdditionalCombatPower += 25;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_HP += 400;
						this.FLD_TrangBi_ThemVao_PhongNgu += 80;
						break;
					}
					break;
				case 4:
				case 6:
					switch (num2)
					{
					case 2:
						this.CharacterAdditionalCombatPower += 5;
						break;
					case 3:
						this.CharacterAdditionalCombatPower += 10;
						break;
					case 4:
						this.CharacterAdditionalCombatPower += 10;
						this.FLD_TrangBi_ThemVao_PhongNgu += 30;
						this.FLD_TrangBi_ThemVao_CongKich += 20;
						break;
					case 5:
						this.CharacterAdditionalCombatPower += 10;
						this.FLD_TrangBi_ThemVao_PhongNgu += 30;
						this.FLD_TrangBi_ThemVao_HP += 400;
						this.FLD_TrangBi_ThemVao_CongKich += 20;
						break;
					case 6:
						this.CharacterAdditionalCombatPower += 25;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.2;
						this.FLD_TrangBi_ThemVao_HP += 400;
						this.FLD_TrangBi_ThemVao_PhongNgu += 30;
						this.FLD_TrangBi_ThemVao_CongKich += 20;
						break;
					}
					break;
				case 5:
					switch (num2)
					{
					case 2:
						this.CharacterAdditionalCombatPower += 5;
						break;
					case 3:
						this.CharacterAdditionalCombatPower += 10;
						break;
					case 4:
						this.CharacterAdditionalCombatPower += 10;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 30;
						break;
					case 5:
						this.CharacterAdditionalCombatPower += 10;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 30;
						this.FLD_TrangBi_ThemVao_HP += 300;
						this.FLD_TrangBi_ThemVao_MP += 1000;
						break;
					case 6:
						this.CharacterAdditionalCombatPower += 25;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_HP += 300;
						this.FLD_TrangBi_ThemVao_PhongNgu += 30;
						this.FLD_TrangBi_ThemVao_CongKich += 50;
						this.FLD_TrangBi_ThemVao_MP += 1000;
						break;
					}
					break;
				case 7:
					switch (num2)
					{
					case 2:
						this.CharacterAdditionalCombatPower += 5;
						break;
					case 3:
						this.CharacterAdditionalCombatPower += 10;
						break;
					case 4:
						this.CharacterAdditionalCombatPower += 10;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 30;
						break;
					case 5:
						this.CharacterAdditionalCombatPower += 10;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 30;
						this.FLD_TrangBi_ThemVao_HP += 300;
						this.FLD_TrangBi_ThemVao_MP += 1000;
						break;
					case 6:
						this.CharacterAdditionalCombatPower += 25;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_HP += 300;
						this.FLD_TrangBi_ThemVao_PhongNgu += 80;
						this.FLD_TrangBi_ThemVao_MP += 1000;
						break;
					}
					break;
				case 8:
					switch (num2)
					{
					case 2:
						this.CharacterAdditionalCombatPower += 5;
						break;
					case 3:
						this.CharacterAdditionalCombatPower += 10;
						break;
					case 4:
						this.CharacterAdditionalCombatPower += 10;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 30;
						break;
					case 5:
						this.CharacterAdditionalCombatPower += 10;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 30;
						this.FLD_TrangBi_ThemVao_HP += 100;
						break;
					case 6:
						this.CharacterAdditionalCombatPower += 25;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_HP += 100;
						this.FLD_TrangBi_ThemVao_PhongNgu += 30;
						this.FLD_TrangBi_ThemVao_CongKich += 50;
						break;
					}
					break;
				case 9:
					switch (num2)
					{
					case 2:
						this.CharacterAdditionalCombatPower += 5;
						break;
					case 3:
						this.CharacterAdditionalCombatPower += 10;
						break;
					case 4:
						this.CharacterAdditionalCombatPower += 10;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 30;
						break;
					case 5:
						this.CharacterAdditionalCombatPower += 10;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 30;
						this.FLD_TrangBi_ThemVao_HP += 100;
						break;
					case 6:
						this.CharacterAdditionalCombatPower += 25;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_HP += 100;
						this.FLD_TrangBi_ThemVao_PhongNgu += 80;
						break;
					}
					break;
				case 10:
					switch (num2)
					{
					case 2:
						this.CharacterAdditionalCombatPower += 5;
						break;
					case 3:
						this.CharacterAdditionalCombatPower += 12;
						break;
					case 4:
						this.CharacterAdditionalCombatPower += 12;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 30;
						break;
					case 5:
						this.CharacterAdditionalCombatPower += 15;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 30;
						this.FLD_TrangBi_ThemVao_HP += 100;
						break;
					case 6:
						this.CharacterAdditionalCombatPower += 25;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_HP += 100;
						this.FLD_TrangBi_ThemVao_PhongNgu += 80;
						break;
					}
					break;
				case 11:
					switch (num2)
					{
					case 2:
						this.CharacterAdditionalCombatPower += 5;
						break;
					case 3:
						this.CharacterAdditionalCombatPower += 7;
						break;
					case 4:
						this.CharacterAdditionalCombatPower += 12;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 30;
						break;
					case 5:
						this.CharacterAdditionalCombatPower += 15;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 30;
						this.FLD_TrangBi_ThemVao_HP += 100;
						break;
					case 6:
						this.CharacterAdditionalCombatPower += 25;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_HP += 100;
						this.FLD_TrangBi_ThemVao_PhongNgu += 80;
						break;
					}
					break;
				case 12:
					switch (num2)
					{
					case 2:
						this.CharacterAdditionalCombatPower += 5;
						break;
					case 3:
						this.CharacterAdditionalCombatPower += 7;
						break;
					case 4:
						this.CharacterAdditionalCombatPower += 12;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 30;
						break;
					case 5:
						this.CharacterAdditionalCombatPower += 15;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 30;
						this.FLD_TrangBi_ThemVao_HP += 100;
						break;
					case 6:
						this.CharacterAdditionalCombatPower += 25;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_HP += 100;
						this.FLD_TrangBi_ThemVao_PhongNgu += 80;
						break;
					}
					break;
				}
			}
			bool flag8 = num3 > 0;
			if (flag8)
			{
				switch (this.Player_Job)
				{
				case 1:
					switch (num3)
					{
					case 2:
						this.CharacterAdditionalCombatPower += 5;
						break;
					case 3:
						this.CharacterAdditionalCombatPower += 10;
						break;
					case 4:
						this.CharacterAdditionalCombatPower += 10;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 40;
						break;
					case 5:
						this.CharacterAdditionalCombatPower += 10;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 40;
						this.FLD_TrangBi_ThemVao_HP += 500;
						break;
					case 6:
						this.CharacterAdditionalCombatPower += 25;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_HP += 500;
						this.FLD_TrangBi_ThemVao_PhongNgu += 40;
						this.FLD_TrangBi_ThemVao_CongKich += 50;
						break;
					}
					break;
				case 2:
				case 3:
					switch (num3)
					{
					case 2:
						this.CharacterAdditionalCombatPower += 5;
						break;
					case 3:
						this.CharacterAdditionalCombatPower += 10;
						break;
					case 4:
						this.CharacterAdditionalCombatPower += 10;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 40;
						break;
					case 5:
						this.CharacterAdditionalCombatPower += 10;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 40;
						this.FLD_TrangBi_ThemVao_HP += 500;
						break;
					case 6:
						this.CharacterAdditionalCombatPower += 25;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_HP += 500;
						this.FLD_TrangBi_ThemVao_PhongNgu += 90;
						break;
					}
					break;
				case 4:
				case 6:
					switch (num3)
					{
					case 2:
						this.CharacterAdditionalCombatPower += 5;
						break;
					case 3:
						this.CharacterAdditionalCombatPower += 10;
						break;
					case 4:
						this.CharacterAdditionalCombatPower += 10;
						this.FLD_TrangBi_ThemVao_PhongNgu += 40;
						this.FLD_TrangBi_ThemVao_CongKich += 20;
						break;
					case 5:
						this.CharacterAdditionalCombatPower += 10;
						this.FLD_TrangBi_ThemVao_PhongNgu += 40;
						this.FLD_TrangBi_ThemVao_HP += 500;
						this.FLD_TrangBi_ThemVao_CongKich += 20;
						break;
					case 6:
						this.CharacterAdditionalCombatPower += 25;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.2;
						this.FLD_TrangBi_ThemVao_HP += 500;
						this.FLD_TrangBi_ThemVao_PhongNgu += 40;
						this.FLD_TrangBi_ThemVao_CongKich += 20;
						break;
					}
					break;
				case 5:
					switch (num3)
					{
					case 2:
						this.CharacterAdditionalCombatPower += 5;
						break;
					case 3:
						this.CharacterAdditionalCombatPower += 10;
						break;
					case 4:
						this.CharacterAdditionalCombatPower += 10;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 40;
						break;
					case 5:
						this.CharacterAdditionalCombatPower += 10;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 40;
						this.FLD_TrangBi_ThemVao_HP += 400;
						this.FLD_TrangBi_ThemVao_MP += 1000;
						break;
					case 6:
						this.CharacterAdditionalCombatPower += 25;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_HP += 400;
						this.FLD_TrangBi_ThemVao_PhongNgu += 40;
						this.FLD_TrangBi_ThemVao_CongKich += 50;
						this.FLD_TrangBi_ThemVao_MP += 1000;
						break;
					}
					break;
				case 7:
					switch (num3)
					{
					case 2:
						this.CharacterAdditionalCombatPower += 5;
						break;
					case 3:
						this.CharacterAdditionalCombatPower += 10;
						break;
					case 4:
						this.CharacterAdditionalCombatPower += 10;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 40;
						break;
					case 5:
						this.CharacterAdditionalCombatPower += 10;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 40;
						this.FLD_TrangBi_ThemVao_HP += 400;
						this.FLD_TrangBi_ThemVao_MP += 1000;
						break;
					case 6:
						this.CharacterAdditionalCombatPower += 25;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_HP += 400;
						this.FLD_TrangBi_ThemVao_PhongNgu += 90;
						this.FLD_TrangBi_ThemVao_MP += 1000;
						break;
					}
					break;
				case 8:
					switch (num3)
					{
					case 2:
						this.CharacterAdditionalCombatPower += 5;
						break;
					case 3:
						this.CharacterAdditionalCombatPower += 10;
						break;
					case 4:
						this.CharacterAdditionalCombatPower += 10;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 40;
						break;
					case 5:
						this.CharacterAdditionalCombatPower += 10;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 40;
						this.FLD_TrangBi_ThemVao_HP += 150;
						break;
					case 6:
						this.CharacterAdditionalCombatPower += 25;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_HP += 150;
						this.FLD_TrangBi_ThemVao_PhongNgu += 40;
						this.FLD_TrangBi_ThemVao_CongKich += 50;
						break;
					}
					break;
				case 9:
					switch (num3)
					{
					case 2:
						this.CharacterAdditionalCombatPower += 5;
						break;
					case 3:
						this.CharacterAdditionalCombatPower += 10;
						break;
					case 4:
						this.CharacterAdditionalCombatPower += 10;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 40;
						break;
					case 5:
						this.CharacterAdditionalCombatPower += 10;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 40;
						this.FLD_TrangBi_ThemVao_HP += 150;
						break;
					case 6:
						this.CharacterAdditionalCombatPower += 25;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_HP += 150;
						this.FLD_TrangBi_ThemVao_PhongNgu += 90;
						break;
					}
					break;
				case 10:
					switch (num3)
					{
					case 2:
						this.CharacterAdditionalCombatPower += 5;
						break;
					case 3:
						this.CharacterAdditionalCombatPower += 12;
						break;
					case 4:
						this.CharacterAdditionalCombatPower += 12;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 40;
						break;
					case 5:
						this.CharacterAdditionalCombatPower += 15;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 40;
						this.FLD_TrangBi_ThemVao_HP += 150;
						break;
					case 6:
						this.CharacterAdditionalCombatPower += 25;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_HP += 150;
						this.FLD_TrangBi_ThemVao_PhongNgu += 90;
						break;
					}
					break;
				case 11:
					switch (num3)
					{
					case 2:
						this.CharacterAdditionalCombatPower += 5;
						break;
					case 3:
						this.CharacterAdditionalCombatPower += 12;
						break;
					case 4:
						this.CharacterAdditionalCombatPower += 12;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 40;
						break;
					case 5:
						this.CharacterAdditionalCombatPower += 15;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 40;
						this.FLD_TrangBi_ThemVao_HP += 150;
						break;
					case 6:
						this.CharacterAdditionalCombatPower += 25;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_HP += 150;
						this.FLD_TrangBi_ThemVao_PhongNgu += 90;
						break;
					}
					break;
				case 12:
					switch (num3)
					{
					case 2:
						this.CharacterAdditionalCombatPower += 5;
						break;
					case 3:
						this.CharacterAdditionalCombatPower += 12;
						break;
					case 4:
						this.CharacterAdditionalCombatPower += 12;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 40;
						break;
					case 5:
						this.CharacterAdditionalCombatPower += 15;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 40;
						this.FLD_TrangBi_ThemVao_HP += 150;
						break;
					case 6:
						this.CharacterAdditionalCombatPower += 25;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_HP += 150;
						this.FLD_TrangBi_ThemVao_PhongNgu += 90;
						break;
					}
					break;
				}
			}
			bool flag9 = num4 > 0;
			if (flag9)
			{
				switch (this.Player_Job)
				{
				case 1:
					switch (num4)
					{
					case 2:
						this.CharacterAdditionalCombatPower += 5;
						return;
					case 3:
						this.CharacterAdditionalCombatPower += 10;
						return;
					case 4:
						this.CharacterAdditionalCombatPower += 10;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 50;
						return;
					case 5:
						this.CharacterAdditionalCombatPower += 10;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 50;
						this.FLD_TrangBi_ThemVao_HP += 600;
						return;
					case 6:
						this.CharacterAdditionalCombatPower += 25;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_HP += 600;
						this.FLD_TrangBi_ThemVao_PhongNgu += 50;
						this.FLD_TrangBi_ThemVao_CongKich += 50;
						return;
					default:
						return;
					}
					break;
				case 2:
				case 3:
					switch (num4)
					{
					case 2:
						this.CharacterAdditionalCombatPower += 5;
						return;
					case 3:
						this.CharacterAdditionalCombatPower += 10;
						return;
					case 4:
						this.CharacterAdditionalCombatPower += 10;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 50;
						return;
					case 5:
						this.CharacterAdditionalCombatPower += 10;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 50;
						this.FLD_TrangBi_ThemVao_HP += 600;
						return;
					case 6:
						this.CharacterAdditionalCombatPower += 25;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_HP += 600;
						this.FLD_TrangBi_ThemVao_PhongNgu += 100;
						return;
					default:
						return;
					}
					break;
				case 4:
				case 6:
					switch (num4)
					{
					case 2:
						this.CharacterAdditionalCombatPower += 5;
						return;
					case 3:
						this.CharacterAdditionalCombatPower += 12;
						return;
					case 4:
						this.CharacterAdditionalCombatPower += 12;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.2;
						this.FLD_TrangBi_ThemVao_PhongNgu += 50;
						return;
					case 5:
						this.CharacterAdditionalCombatPower += 12;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.2;
						this.FLD_TrangBi_ThemVao_PhongNgu += 50;
						this.FLD_TrangBi_ThemVao_HP += 600;
						return;
					case 6:
						this.CharacterAdditionalCombatPower += 25;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.4;
						this.FLD_TrangBi_ThemVao_HP += 600;
						this.FLD_TrangBi_ThemVao_PhongNgu += 50;
						return;
					default:
						return;
					}
					break;
				case 5:
					switch (num4)
					{
					case 2:
						this.CharacterAdditionalCombatPower += 5;
						return;
					case 3:
						this.CharacterAdditionalCombatPower += 12;
						return;
					case 4:
						this.CharacterAdditionalCombatPower += 12;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 50;
						return;
					case 5:
						this.CharacterAdditionalCombatPower += 12;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 40;
						this.FLD_TrangBi_ThemVao_HP += 500;
						this.FLD_TrangBi_ThemVao_MP += 1000;
						return;
					case 6:
						this.CharacterAdditionalCombatPower += 25;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_HP += 500;
						this.FLD_TrangBi_ThemVao_PhongNgu += 50;
						this.FLD_TrangBi_ThemVao_CongKich += 50;
						this.FLD_TrangBi_ThemVao_MP += 1000;
						return;
					default:
						return;
					}
					break;
				case 7:
					switch (num4)
					{
					case 2:
						this.CharacterAdditionalCombatPower += 5;
						return;
					case 3:
						this.CharacterAdditionalCombatPower += 10;
						return;
					case 4:
						this.CharacterAdditionalCombatPower += 10;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 50;
						return;
					case 5:
						this.CharacterAdditionalCombatPower += 10;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 50;
						this.FLD_TrangBi_ThemVao_HP += 500;
						this.FLD_TrangBi_ThemVao_MP += 1000;
						return;
					case 6:
						this.CharacterAdditionalCombatPower += 25;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_HP += 500;
						this.FLD_TrangBi_ThemVao_PhongNgu += 100;
						this.FLD_TrangBi_ThemVao_MP += 1000;
						return;
					default:
						return;
					}
					break;
				case 8:
					switch (num4)
					{
					case 2:
						this.CharacterAdditionalCombatPower += 5;
						return;
					case 3:
						this.CharacterAdditionalCombatPower += 10;
						return;
					case 4:
						this.CharacterAdditionalCombatPower += 10;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 50;
						return;
					case 5:
						this.CharacterAdditionalCombatPower += 10;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 50;
						this.FLD_TrangBi_ThemVao_HP += 200;
						return;
					case 6:
						this.CharacterAdditionalCombatPower += 25;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_HP += 200;
						this.FLD_TrangBi_ThemVao_PhongNgu += 50;
						this.FLD_TrangBi_ThemVao_CongKich += 50;
						return;
					default:
						return;
					}
					break;
				case 9:
					switch (num4)
					{
					case 2:
						this.CharacterAdditionalCombatPower += 5;
						return;
					case 3:
						this.CharacterAdditionalCombatPower += 12;
						return;
					case 4:
						this.CharacterAdditionalCombatPower += 10;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 50;
						return;
					case 5:
						this.CharacterAdditionalCombatPower += 10;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 50;
						this.FLD_TrangBi_ThemVao_HP += 200;
						return;
					case 6:
						this.CharacterAdditionalCombatPower += 25;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_HP += 200;
						this.FLD_TrangBi_ThemVao_PhongNgu += 100;
						return;
					default:
						return;
					}
					break;
				case 10:
					switch (num4)
					{
					case 2:
						this.CharacterAdditionalCombatPower += 5;
						return;
					case 3:
						this.CharacterAdditionalCombatPower += 12;
						return;
					case 4:
						this.CharacterAdditionalCombatPower += 12;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 40;
						return;
					case 5:
						this.CharacterAdditionalCombatPower += 12;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 40;
						this.FLD_TrangBi_ThemVao_HP += 200;
						return;
					case 6:
						this.CharacterAdditionalCombatPower += 25;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_HP += 200;
						this.FLD_TrangBi_ThemVao_PhongNgu += 100;
						return;
					default:
						return;
					}
					break;
				case 11:
					switch (num4)
					{
					case 2:
						this.CharacterAdditionalCombatPower += 5;
						return;
					case 3:
						this.CharacterAdditionalCombatPower += 12;
						return;
					case 4:
						this.CharacterAdditionalCombatPower += 12;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 40;
						return;
					case 5:
						this.CharacterAdditionalCombatPower += 12;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 40;
						this.FLD_TrangBi_ThemVao_HP += 200;
						return;
					case 6:
						this.CharacterAdditionalCombatPower += 25;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_HP += 200;
						this.FLD_TrangBi_ThemVao_PhongNgu += 100;
						return;
					default:
						return;
					}
					break;
				case 12:
					switch (num4)
					{
					case 2:
						this.CharacterAdditionalCombatPower += 5;
						return;
					case 3:
						this.CharacterAdditionalCombatPower += 12;
						return;
					case 4:
						this.CharacterAdditionalCombatPower += 12;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 40;
						return;
					case 5:
						this.CharacterAdditionalCombatPower += 12;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 40;
						this.FLD_TrangBi_ThemVao_HP += 200;
						return;
					case 6:
						this.CharacterAdditionalCombatPower += 25;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_HP += 200;
						this.FLD_TrangBi_ThemVao_PhongNgu += 100;
						return;
					default:
						return;
					}
					break;
				}
			}
			bool flag10 = num5 > 0;
			if (flag10)
			{
				switch (this.Player_Job)
				{
				case 1:
					switch (num5)
					{
					case 2:
						this.CharacterAdditionalCombatPower += 5;
						break;
					case 3:
						this.CharacterAdditionalCombatPower += 10;
						break;
					case 4:
						this.CharacterAdditionalCombatPower += 10;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 50;
						break;
					case 5:
						this.CharacterAdditionalCombatPower += 10;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 50;
						this.FLD_TrangBi_ThemVao_HP += 600;
						break;
					case 6:
						this.CharacterAdditionalCombatPower += 25;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_HP += 600;
						this.FLD_TrangBi_ThemVao_PhongNgu += 50;
						this.FLD_TrangBi_ThemVao_CongKich += 50;
						break;
					}
					break;
				case 2:
				case 3:
					switch (num5)
					{
					case 2:
						this.CharacterAdditionalCombatPower += 5;
						break;
					case 3:
						this.CharacterAdditionalCombatPower += 10;
						break;
					case 4:
						this.CharacterAdditionalCombatPower += 10;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 50;
						break;
					case 5:
						this.CharacterAdditionalCombatPower += 10;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 50;
						this.FLD_TrangBi_ThemVao_HP += 600;
						break;
					case 6:
						this.CharacterAdditionalCombatPower += 25;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_HP += 600;
						this.FLD_TrangBi_ThemVao_PhongNgu += 100;
						break;
					}
					break;
				case 4:
				case 6:
					switch (num5)
					{
					case 2:
						this.CharacterAdditionalCombatPower += 5;
						break;
					case 3:
						this.CharacterAdditionalCombatPower += 12;
						break;
					case 4:
						this.CharacterAdditionalCombatPower += 12;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.2;
						this.FLD_TrangBi_ThemVao_PhongNgu += 50;
						break;
					case 5:
						this.CharacterAdditionalCombatPower += 12;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.2;
						this.FLD_TrangBi_ThemVao_PhongNgu += 50;
						this.FLD_TrangBi_ThemVao_HP += 600;
						break;
					case 6:
						this.CharacterAdditionalCombatPower += 25;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.4;
						this.FLD_TrangBi_ThemVao_HP += 600;
						this.FLD_TrangBi_ThemVao_PhongNgu += 50;
						break;
					}
					break;
				case 5:
					switch (num5)
					{
					case 2:
						this.CharacterAdditionalCombatPower += 5;
						break;
					case 3:
						this.CharacterAdditionalCombatPower += 12;
						break;
					case 4:
						this.CharacterAdditionalCombatPower += 12;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 50;
						break;
					case 5:
						this.CharacterAdditionalCombatPower += 12;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 40;
						this.FLD_TrangBi_ThemVao_HP += 500;
						this.FLD_TrangBi_ThemVao_MP += 1000;
						break;
					case 6:
						this.CharacterAdditionalCombatPower += 25;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_HP += 500;
						this.FLD_TrangBi_ThemVao_PhongNgu += 50;
						this.FLD_TrangBi_ThemVao_CongKich += 50;
						this.FLD_TrangBi_ThemVao_MP += 1000;
						break;
					}
					break;
				case 7:
					switch (num5)
					{
					case 2:
						this.CharacterAdditionalCombatPower += 5;
						break;
					case 3:
						this.CharacterAdditionalCombatPower += 10;
						break;
					case 4:
						this.CharacterAdditionalCombatPower += 10;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 50;
						break;
					case 5:
						this.CharacterAdditionalCombatPower += 10;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 50;
						this.FLD_TrangBi_ThemVao_HP += 500;
						this.FLD_TrangBi_ThemVao_MP += 1000;
						break;
					case 6:
						this.CharacterAdditionalCombatPower += 25;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_HP += 500;
						this.FLD_TrangBi_ThemVao_PhongNgu += 100;
						this.FLD_TrangBi_ThemVao_MP += 1000;
						break;
					}
					break;
				case 8:
					switch (num5)
					{
					case 2:
						this.CharacterAdditionalCombatPower += 5;
						break;
					case 3:
						this.CharacterAdditionalCombatPower += 10;
						break;
					case 4:
						this.CharacterAdditionalCombatPower += 10;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 50;
						break;
					case 5:
						this.CharacterAdditionalCombatPower += 10;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 50;
						this.FLD_TrangBi_ThemVao_HP += 200;
						break;
					case 6:
						this.CharacterAdditionalCombatPower += 25;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_HP += 200;
						this.FLD_TrangBi_ThemVao_PhongNgu += 50;
						this.FLD_TrangBi_ThemVao_CongKich += 50;
						break;
					}
					break;
				case 9:
					switch (num5)
					{
					case 2:
						this.CharacterAdditionalCombatPower += 5;
						break;
					case 3:
						this.CharacterAdditionalCombatPower += 12;
						break;
					case 4:
						this.CharacterAdditionalCombatPower += 10;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 50;
						break;
					case 5:
						this.CharacterAdditionalCombatPower += 10;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 50;
						this.FLD_TrangBi_ThemVao_HP += 200;
						break;
					case 6:
						this.CharacterAdditionalCombatPower += 25;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_HP += 200;
						this.FLD_TrangBi_ThemVao_PhongNgu += 100;
						break;
					}
					break;
				case 10:
					switch (num5)
					{
					case 2:
						this.CharacterAdditionalCombatPower += 5;
						break;
					case 3:
						this.CharacterAdditionalCombatPower += 12;
						break;
					case 4:
						this.CharacterAdditionalCombatPower += 12;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 40;
						break;
					case 5:
						this.CharacterAdditionalCombatPower += 12;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 40;
						this.FLD_TrangBi_ThemVao_HP += 200;
						break;
					case 6:
						this.CharacterAdditionalCombatPower += 25;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_HP += 200;
						this.FLD_TrangBi_ThemVao_PhongNgu += 100;
						break;
					}
					break;
				case 11:
					switch (num5)
					{
					case 2:
						this.CharacterAdditionalCombatPower += 5;
						break;
					case 3:
						this.CharacterAdditionalCombatPower += 12;
						break;
					case 4:
						this.CharacterAdditionalCombatPower += 12;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 40;
						break;
					case 5:
						this.CharacterAdditionalCombatPower += 12;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 40;
						this.FLD_TrangBi_ThemVao_HP += 200;
						break;
					case 6:
						this.CharacterAdditionalCombatPower += 25;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_HP += 200;
						this.FLD_TrangBi_ThemVao_PhongNgu += 100;
						break;
					}
					break;
				case 12:
					switch (num5)
					{
					case 2:
						this.CharacterAdditionalCombatPower += 5;
						break;
					case 3:
						this.CharacterAdditionalCombatPower += 12;
						break;
					case 4:
						this.CharacterAdditionalCombatPower += 12;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 40;
						break;
					case 5:
						this.CharacterAdditionalCombatPower += 12;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_PhongNgu += 40;
						this.FLD_TrangBi_ThemVao_HP += 200;
						break;
					case 6:
						this.CharacterAdditionalCombatPower += 25;
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
						this.FLD_TrangBi_ThemVao_HP += 200;
						this.FLD_TrangBi_ThemVao_PhongNgu += 100;
						break;
					}
					break;
				}
			}
		}

		// Token: 0x06000F5A RID: 3930 RVA: 0x00185510 File Offset: 0x00183710
		public int CalculateTheFourGods(int int_109, int int_110)
		{
			int num = 0;
			switch (int_109)
			{
			case 0:
				switch (int_110)
				{
				case 0:
					num = 0;
					break;
				case 1:
					num = -5;
					break;
				case 2:
					num = -5;
					break;
				case 3:
					num = -5;
					break;
				case 4:
					num = -5;
					break;
				}
				break;
			case 1:
				switch (int_110)
				{
				case 0:
					num = 5;
					break;
				case 1:
					num = 0;
					break;
				case 2:
					num = 15;
					break;
				case 3:
					num = 5;
					break;
				case 4:
					num = -15;
					break;
				}
				break;
			case 2:
				switch (int_110)
				{
				case 0:
					num = 5;
					break;
				case 1:
					num = -15;
					break;
				case 2:
					num = 0;
					break;
				case 3:
					num = 15;
					break;
				case 4:
					num = 5;
					break;
				}
				break;
			case 3:
				switch (int_110)
				{
				case 0:
					num = 5;
					break;
				case 1:
					num = 5;
					break;
				case 2:
					num = -15;
					break;
				case 3:
					num = 0;
					break;
				case 4:
					num = 15;
					break;
				}
				break;
			case 4:
				switch (int_110)
				{
				case 0:
					num = 5;
					break;
				case 1:
					num = 15;
					break;
				case 2:
					num = 5;
					break;
				case 3:
					num = -15;
					break;
				case 4:
					num = 0;
					break;
				}
				break;
			}
			return num;
		}

		// Token: 0x06000F5B RID: 3931 RVA: 0x00002F6D File Offset: 0x0000116D
		public void CalculateCharacterEquipmentData2()
		{
		}

		// Token: 0x06000F5C RID: 3932 RVA: 0x0018567C File Offset: 0x0018387C
		public void CalculateCharacterEquipmentData()
		{
			using (new Lock(this.thisLock, "CalculateCharacterEquipmentData"))
			{
				this.HeThongLogMessage("CalculateCharacterEquipmentData", 7, "");
				int num = 0;
				int num2 = 0;
				int num3 = 0;
				this.TrangBiThemVao_PhongNgu_ToiCuongHongDiem = 0;
				this.TrangBiThemVao_CongKich_ToiCuongPhacDiem = 0;
				this.TrangBiThemVao_DoiQuai_PhongNgu = 0;
				this.TrangBiThemVao_DoiQuai_CongKich = 0;
				this.VuKhi_LucCongKich = 0;
				this.VuKhiTyLePhanTram_CongKichVoCong = 0.0;
				this.YPhuc_LucPhongNgu = 0;
				this.YPhuc_LucPhongNguVoCong_TiLePhanTram = 0.0;
				this.FLD_TrangBi_ThemVao_GiamXuongTiLePhanTramCongKich = 0.0;
				this.FLD_TrangBi_ThemVao_GiamXuongTiLePhanTramPhongNgu = 0.0;
				this.FLD_TrangBi_ThemVao_TrungDichTiLePhanTram = 0.0;
				this.FLD_TrangBi_ThemVao_KhoiTao_XacSuat_PhanNo_BanDauTiLePhanTram = 0.0;
				this.FLD_TrangBi_ThemVao_TrungDocXacSuatTiLePhanTram = 0.0;
				this.FLD_TrangBi_GiamXuong_MucThuongTon = 0.0;
				this.FLD_TrangBi_ThemVao_NeTranhTiLePhanTram = 0.0;
				this.FLD_TrangBi_ThemVao_Phan_NoKhi = 0;
				this.FLD_TrangBi_ThemVao_MucThuongTon = 0;
				this.FLD_TrangBi_ThemVao_ThangThien_3HoaLong_ChiHoa = 0.0;
				this.FLD_TrangBi_ThemVao_ThangThien_1HoThan_CuongKhi = 0.0;
				this.FLD_TrangBi_ThemVao_ThangThien_1HoThanKhiGiap = 0.0;
				this.FLD_TrangBi_ThemVao_ThangThien_3NoYChiHoa = 0.0;
				this.FLD_TrangBi_ThemVao_ThangThien_2VanVatHoiXuan = 0.0;
				this.FLD_TrangBi_ThemVao_ThangThien_2ThienQuanApDa = 0.0;
				this.FLD_TrangBi_ThemVao_ThangThien_2CungDoMatLo = 0.0;
				this.FLD_TrangBi_ThemVao_ThangThien_2TamDamAnhNguyet = 0.0;
				this.FLD_TrangBi_ThemVao_ThangThien_2ThuanThuyThoiChu = 0.0;
				this.FLD_TrangBi_ThemVao_ThangThien_2ThienDiaDongTho = 0.0;
				this.FLD_TrangBi_ThemVao_ThangThien_2ThienMaHoThe = 0.0;
				this.FLD_TrangBi_ThemVao_ThangThien_2DiThoiViTien = 0.0;
				this.FLD_TrangBi_ThemVao_ThangThien_3HoaPhuongLamTrieu = 0.0;
				this.FLD_TrangBi_ThemVao_ThangThien_3MinhKinhChiThuy = 0.0;
				this.FLD_TrangBi_ThemVao_ThangThien_3VoTinhDaKich = 0.0;
				this.FLD_TrangBi_ThemVao_ThangThien_3NoiTucHanhTam = 0.0;
				this.FLD_TrangBi_ThemVao_ThangThien_3ThienNgoaiTamThi = 0.0;
				this.FLD_TrangBi_ThemVao_ThangThien_3DiNhuKhacCuong = 0.0;
				this.FLD_TrangBi_ThemVao_ThangThien_3TuDaThuCa = 0.0;
				this.FLD_TrangBi_ThemVao_ThangThien_4AiHongBienDa = 0.0;
				this.FLD_TrangBi_ThemVao_ThangThien_4DocXaXuatDong = 0.0;
				this.FLD_TrangBi_ThemVao_ThangThien_4HongNguyetCuongPhong = 0.0;
				this.FLD_TrangBi_ThemVao_ThangThien_4LietNhatViemViem = 0.0;
				this.FLD_TrangBi_ThemVao_ThangThien_4ManNguyetCuongPhong = 0.0;
				this.FLD_TrangBi_ThemVao_ThangThien_4VongMaiThiemHoa = 0.0;
				this.FLD_TrangBi_ThemVao_ThangThien_4HuyenTiChanMach = 0.0;
				this.FLD_TrangBi_ThemVao_ThangThien_4TruongHongQuanThien = 0.0;
				this.FLD_TrangBi_ThemVao_ThangThien_1BachBien_ThanHanh = 0.0;
				this.FLD_TrangBi_ThemVao_ThangThien_1DonXuatNghichCanh = 0.0;
				this.FLD_TrangBi_ThemVao_ThangThien_1PhiHoaDiemThuy = 0.0;
				this.FLD_TrangBi_ThemVao_ThangThien_1HanhPhongLongVu = 0.0;
				this.FLD_TrangBi_ThemVao_ThangThien_1KimChungCuongKhi = 0.0;
				this.FLD_TrangBi_ThemVao_ThangThien_1TuyetAnhXaHon = 0.0;
				this.FLD_TrangBi_ThemVao_ThangThien_1CuongPhongThienY = 0.0;
				this.FLD_TrangBi_ThemVao_ThangThien_1LucPhachHoaSon = 0.0;
				this.FLD_TrangBi_ThemVao_ThangThien_1PhaGiapThuHon = 0.0;
				this.FLD_TrangBi_ThemVao_ThangThien_1DaMaTrienThan = 0.0;
				this.FLD_TrangBi_ThemVao_ThangThien_1VanKhiHanhTam = 0.0;
				this.FLD_TrangBi_ThemVao_ThangThien_1VanKhi_LieuThuong = 0.0;
				this.FLD_TrangBi_ThemVao_ThangThien_1TruongHong_QuanNhat = 0.0;
				this.FLD_TrangBi_ThemVao_ThangThien_1ChinhBanBoiNguyen = 0.0;
				this.FLD_TrangBi_ThemVao_ThangThien_1DoatMenhLienHoan = 0.0;
				this.FLD_TrangBi_ThemVao_ThangThien_1DienQuangThachHoa = 0.0;
				this.FLD_TrangBi_ThemVao_ThangThien_1TinhIchCauTinh = 0.0;
				this.FLD_TrangBi_ThemVao_HopThanh_XacXuatThanhCong_TiLePhanTram = 0.0;
				this.FLD_TrangBi_ThemVao_ThuHoachDuocTienTrongGame_TiLePhanTram = 0.0;
				this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram = 0.0;
				this.FLD_TrangBi_VoCong_LucPhongNgu_GiaTangTiLePhanTram = 0.0;
				this.FLD_TrangBi_CongKich_TyLePhanTram = 0.0;
				this.FLD_TrangBi_PhongNgu_TyLePhanTram = 0.0;
				this.FLD_TrangBi_ThemVao_LaChan = 0;
				this.FLD_TrangBi_LucPhongNguVoCong = 0.0;
				this.FLD_TrangBi_ThemVao_CongKich = 0;
				this.FLD_TrangBi_ThemVao_PhongNgu = 0;
				this.FLD_TrangBi_ThemVao_PhongNguNew = 0;
				this.FLD_TrangBi_ThemVao_TrungDich = 0;
				this.FLD_TrangBi_ThemVao_NeTranh = 0;
				this.FLD_TrangBi_ThemVao_KhiCong = 0;
				this.FLD_TrangBi_ThemVao_PhanTramKinhNghiem = 0.0;
				this.FLD_TrangBi_ThemVao_TuVong_TonThat_KinhNghiem_GiamBot = 0.0;
				this.FLD_TrangBi_ThemVao_KhiCong_0 = 0.0;
				this.FLD_TrangBi_ThemVao_KhiCong_1 = 0.0;
				this.FLD_TrangBi_ThemVao_KhiCong_2 = 0.0;
				this.FLD_TrangBi_ThemVao_KhiCong_3 = 0.0;
				this.FLD_TrangBi_ThemVao_KhiCong_4 = 0.0;
				this.FLD_TrangBi_ThemVao_KhiCong_5 = 0.0;
				this.FLD_TrangBi_ThemVao_KhiCong_6 = 0.0;
				this.FLD_TrangBi_ThemVao_KhiCong_7 = 0.0;
				this.FLD_TrangBi_ThemVao_KhiCong_8 = 0.0;
				this.FLD_TrangBi_ThemVao_KhiCong_9 = 0.0;
				this.FLD_TrangBi_ThemVao_KhiCong_10 = 0.0;
				this.FLD_TrangBi_ThemVao_KhiCong_11 = 0.0;
				this.TrungCapPhuHon_PhucCuu = 0;
				this.TrungCapPhuHon_HapHon = 0;
				this.TrungCapPhuHon_KyDuyen = 0;
				this.TrungCapPhuHon_PhanNo = 0;
				this.TrungCapPhuHon_DiTinh = 0;
				this.TrungCapPhuHon_HoThe = 0;
				this.TrungCapPhuHon_HonNguyen = 0;
				this.FLD_TrangBi_ThemVao_Tam = 0;
				this.FLD_TrangBi_ThemVao_The = 0;
				this.FLD_TrangBi_ThemVao_Luc = 0;
				this.FLD_TrangBi_ThemVao_Than = 0;
				this.FLD_TrangBi_ThemVao_ThucTinh = 0;
				this.FLD_TrangBi_ThemVao_HP = 0;
				this.FLD_TrangBi_ThemVao_RecoveryMoney = 0;
				this.FLD_TrangBi_ThemVao_MP = 0;
				this.Khoa_ChatTyLeCaCuocNhanVat = 0;
				this.CharacterAdditionalCombatPower = 0;
				this.FLD_TrangBi_ThemVao_VoCongNeTranh = 0;
				this.FLD_TrangBi_ThemVao_VoCongTrungDich = 0;
				this.FLD_TrangBi_GiaTangDoiPhuong_DiThuong = 0;
				this.FLD_TrangBi_GiaTang_DiThuongTrangThai = 0;
				this.GiamSatThuong_DoiPhuong = 0;
				this.FLD_ItemOptions_ThemVao_PercentHP = 0.0;
				this.FLD_ItemOptions_ThemVao_PercentMP = 0.0;
				this.FLD_ItemOptions_ThemVao_PercentATK = 0.0;
				this.FLD_ItemOptions_ThemVao_PercentDF = 0.0;
				this.FLD_TrangBi_ThemVao_GiamNeTranh_DoiThu = 0.0;
				this.FLD_Check_TrangBiGroup = "";
				this.NguoiChoi_ThuocTinh_TrangBi = "";
				this.NguoiChoi_ThuocTinh_VuKhi = "";
				this.NguoiChoi_TTTuLinh_TrangBi = "";
				this.NguoiChoi_TTTuLinh_VuKhi = "";
				this.TyLeGiamBot_HieuUngBatLoi = 0.0;
				this.TyLeXuatHien_HieuUngBatLoi = 0.0;
				this.NguoiChoi_TTTuLinh_TrangBi_CapDo = 0;
				this.NguoiChoi_TTTuLinh_VuKhi_CapDo = 0;
				this.Player_VatPham_BonusDiemHoangKim = 0;
				int num4;
				try
				{
					for (int i = 0; i < 16; i = num4 + 1)
					{
						bool flag = this.GMMode != 0;
						if (flag)
						{
							this.GameMessage(string.Concat(new object[]
							{
								"Item Pid : ",
								this.Item_Wear[i].GetVatPham_ID,
								"| Index : ",
								i
							}), 7, "");
						}
						ItemOptionClass itemOption = ItemOptionClass.GetItemOption((int)this.Item_Wear[i].GetVatPham_ID);
						bool flag2 = itemOption != null;
						if (flag2)
						{
							bool flag3 = this.Item_Wear[i].GetVatPham_ID == (long)itemOption.FLD_PID;
							if (flag3)
							{
								bool flag4 = itemOption.Bonus_HP != 0;
								if (flag4)
								{
									this.FLD_TrangBi_ThemVao_HP += itemOption.Bonus_HP;
								}
								bool flag5 = itemOption.Bonus_PercentHP != 0;
								if (flag5)
								{
									this.FLD_ItemOptions_ThemVao_PercentHP += (double)itemOption.Bonus_PercentHP / 100.0;
								}
								bool flag6 = itemOption.Bonus_MP != 0;
								if (flag6)
								{
									this.FLD_TrangBi_ThemVao_MP += itemOption.Bonus_MP;
								}
								bool flag7 = itemOption.Bonus_PercentMP != 0;
								if (flag7)
								{
									this.FLD_ItemOptions_ThemVao_PercentMP += (double)itemOption.Bonus_PercentMP / 100.0;
								}
								bool flag8 = itemOption.Bonus_ATK != 0;
								if (flag8)
								{
									this.FLD_TrangBi_ThemVao_CongKich += itemOption.Bonus_ATK;
								}
								bool flag9 = itemOption.Bonus_PercentATK != 0;
								if (flag9)
								{
									this.FLD_ItemOptions_ThemVao_PercentATK += (double)itemOption.Bonus_PercentATK / 100.0;
								}
								bool flag10 = itemOption.Bonus_DF != 0;
								if (flag10)
								{
									this.FLD_TrangBi_ThemVao_PhongNgu += itemOption.Bonus_DF;
								}
								this.FLD_TrangBi_ThemVao_PhongNguNew += itemOption.Bonus_DF;
								bool flag11 = itemOption.Bonus_PercentDF != 0;
								if (flag11)
								{
									this.FLD_ItemOptions_ThemVao_PercentDF += (double)itemOption.Bonus_PercentDF / 100.0;
								}
								bool flag12 = itemOption.Bonus_PercentATKSkill != 0;
								if (flag12)
								{
									this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += (double)itemOption.Bonus_PercentATKSkill / 100.0;
								}
								bool flag13 = itemOption.Bonus_DefSkill != 0;
								if (flag13)
								{
									this.FLD_TrangBi_LucPhongNguVoCong += (double)itemOption.Bonus_DefSkill;
								}
								bool flag14 = itemOption.Bonus_Qigong != 0;
								if (flag14)
								{
									this.FLD_TrangBi_ThemVao_KhiCong += itemOption.Bonus_Qigong;
								}
								bool flag15 = itemOption.Bonus_DropGold != 0;
								if (flag15)
								{
									this.FLD_TrangBi_ThemVao_ThuHoachDuocTienTrongGame_TiLePhanTram += (double)itemOption.Bonus_DropGold / 100.0;
								}
								bool flag16 = itemOption.Bonus_Exp != 0;
								if (flag16)
								{
									this.FLD_TrangBi_ThemVao_PhanTramKinhNghiem += (double)itemOption.Bonus_Exp / 100.0;
								}
								bool flag17 = itemOption.Bonus_Lucky != 0;
								if (flag17)
								{
									this.FLD_TrangBi_ThemVao_HopThanh_XacXuatThanhCong_TiLePhanTram += (double)itemOption.Bonus_Lucky / 100.0;
								}
								bool flag18 = itemOption.Bonus_Accuracy != 0;
								if (flag18)
								{
									this.FLD_TrangBi_ThemVao_TrungDich += itemOption.Bonus_Accuracy;
								}
								bool flag19 = itemOption.Bonus_Evasion != 0;
								if (flag19)
								{
									this.FLD_TrangBi_ThemVao_NeTranh += itemOption.Bonus_Evasion;
								}
								bool flag20 = itemOption.Bonus_DiemHoangKim != 0;
								if (flag20)
								{
									this.Player_VatPham_BonusDiemHoangKim += itemOption.Bonus_DiemHoangKim;
								}
							}
							this.Item_Wear[i].DatDuocVatPham_ThuocTinhPhuongThuc();
							this.FLD_TrangBi_ThemVao_CongKich += (this.Item_Wear[i].Vat_Pham_Luc_Cong_Kich + this.Item_Wear[i].Vat_Pham_Luc_Cong_KichMAX) / 2;
							this.FLD_TrangBi_ThemVao_PhongNgu += this.Item_Wear[i].Vat_Pham_Luc_Phong_Ngu;
							this.FLD_TrangBi_ThemVao_PhongNguNew += this.Item_Wear[i].Vat_Pham_Luc_Phong_NguNew;
							this.FLD_TrangBi_ThemVao_HP += this.Item_Wear[i].VatPham_ThuocTinh_SinhMenhLuc_GiaTang;
							this.TrangBiThemVao_DoiQuai_CongKich = this.Item_Wear[i].Vat_Pham_Chong_Lai_Quai_Luc_Cong_Kich;
							this.TrangBiThemVao_DoiQuai_PhongNgu = this.Item_Wear[i].Vat_Pham_Chong_Lai_Quai_Luc_Phong_Ngu;
							this.FLD_TrangBi_ThemVao_TrungDich += this.Item_Wear[i].VatPham_ThuocTinh_TiLeChinhXac_GiaTang;
							this.FLD_TrangBi_ThemVao_TrungDichTiLePhanTram += this.Item_Wear[i].VatPham_ThuocTinh_GiaTang_TiLe_PhanTram_TrungDich;
							this.FLD_TrangBi_ThemVao_NeTranh += this.Item_Wear[i].VatPham_ThuocTinh_NeTranh_Suat_GiaTang;
							this.FLD_TrangBi_ThemVao_NeTranhTiLePhanTram += this.Item_Wear[i].VatPham_ThuocTinh_Gia_Tang_TiLe_PhanTram_NeTranh;
							bool flag21 = this.Item_Wear[i].VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang > 0;
							if (flag21)
							{
								this.FLD_TrangBi_LucPhongNguVoCong += (double)this.Item_Wear[i].VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang;
								this.FLD_TrangBi_VoCong_LucPhongNgu_GiaTangTiLePhanTram += (double)this.Item_Wear[i].VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew * (1.0 - World.TyLePhanTram_PhongNguVoCong) * 0.01;
							}
							bool flag22 = this.Item_Wear[i].VatPham_ThuocTinh_VoCong_LucCongKich > 0;
							if (flag22)
							{
								this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += (double)this.Item_Wear[i].VatPham_ThuocTinh_VoCong_LucCongKich * World.TyLePhanTram_CongKichVoCong;
							}
						}
						else
						{
							bool flag23 = i == 15;
							if (flag23)
							{
								bool flag24 = this.Item_Wear[15].GetVatPham_ID == 1000001184L;
								if (flag24)
								{
									bool flag25 = this.Player_Job_leve < 6;
									if (flag25)
									{
										this.FLD_ThanThu_ThemVao_PhanTramKinhNghiem = 3.0;
										this.FLD_ThanThu_ThemVao_PhanTramTraiNghiem += 3.0;
									}
									else
									{
										bool flag26 = this.Player_Job_leve != 6 && this.Player_Job_leve != 7;
										if (flag26)
										{
											bool flag27 = this.Player_Job_leve == 8;
											if (flag27)
											{
												this.FLD_ThanThu_ThemVao_PhanTramKinhNghiem = 1.5;
											}
											else
											{
												bool flag28 = this.Player_Job_leve == 9;
												if (flag28)
												{
													this.FLD_ThanThu_ThemVao_PhanTramKinhNghiem = 1.0;
												}
											}
										}
										else
										{
											this.FLD_ThanThu_ThemVao_PhanTramKinhNghiem = 2.0;
										}
									}
								}
								else
								{
									bool flag29 = this.Item_Wear[15].GetVatPham_ID == 1000001276L;
									if (flag29)
									{
										bool flag30 = this.Player_Job_leve < 6;
										if (flag30)
										{
											this.FLD_ThanThu_ThemVao_PhanTramKinhNghiem = 3.0;
											this.FLD_ThanThu_ThemVao_PhanTramTraiNghiem += 3.0;
										}
										else
										{
											bool flag31 = this.Player_Job_leve != 6 && this.Player_Job_leve != 7;
											if (flag31)
											{
												bool flag32 = this.Player_Job_leve == 8;
												if (flag32)
												{
													this.FLD_ThanThu_ThemVao_PhanTramTraiNghiem += 1.5;
													this.FLD_ThanThu_ThemVao_PhanTramKinhNghiem = 1.5;
												}
												else
												{
													bool flag33 = this.Player_Job_leve == 9;
													if (flag33)
													{
														this.FLD_ThanThu_ThemVao_PhanTramKinhNghiem = 1.0;
														this.FLD_ThanThu_ThemVao_PhanTramTraiNghiem += 1.0;
													}
													else
													{
														bool flag34 = this.Player_Job_leve == 10;
														if (flag34)
														{
															this.FLD_ThanThu_ThemVao_PhanTramKinhNghiem = 0.5;
															this.FLD_ThanThu_ThemVao_PhanTramTraiNghiem += 0.5;
														}
													}
												}
											}
											else
											{
												this.FLD_ThanThu_ThemVao_PhanTramKinhNghiem = 2.0;
												this.FLD_ThanThu_ThemVao_PhanTramTraiNghiem += 2.0;
											}
										}
									}
									else
									{
										this.FLD_ThanThu_ThemVao_PhanTramKinhNghiem = 0.0;
										this.FLD_ThanThu_ThemVao_PhanTramTraiNghiem = 0.0;
									}
								}
								bool flag35 = this.Item_Wear[15].GetVatPham_ID == 1000001184L;
								if (flag35)
								{
									bool flag36 = this.Player_Job_leve == 9;
									if (flag36)
									{
										this.TrangBiThemVao_DoiQuai_PhongNgu += 50;
									}
								}
								else
								{
									bool flag37 = this.Item_Wear[15].GetVatPham_ID == 1000001276L;
									if (flag37)
									{
										bool flag38 = this.Player_Job_leve == 9;
										if (flag38)
										{
											this.TrangBiThemVao_DoiQuai_PhongNgu += 100;
											this.TrangBiThemVao_DoiQuai_CongKich += 100;
										}
										else
										{
											bool flag39 = this.Player_Job_leve == 10;
											if (flag39)
											{
												this.TrangBiThemVao_DoiQuai_PhongNgu += 200;
												this.TrangBiThemVao_DoiQuai_CongKich += 200;
											}
										}
									}
									else
									{
										this.Item_Wear[15].DatDuocVatPham_ThuocTinhPhuongThuc();
										this.FLD_TrangBi_ThemVao_CongKich += (this.Item_Wear[15].Vat_Pham_Luc_Cong_Kich + this.Item_Wear[15].Vat_Pham_Luc_Cong_KichMAX) / 2;
										this.FLD_TrangBi_ThemVao_PhongNgu += this.Item_Wear[15].Vat_Pham_Luc_Phong_Ngu;
										this.FLD_TrangBi_ThemVao_PhongNguNew += this.Item_Wear[15].Vat_Pham_Luc_Phong_NguNew;
										this.FLD_TrangBi_ThemVao_HP += this.Item_Wear[15].VatPham_ThuocTinh_SinhMenhLuc_GiaTang;
										this.TrangBiThemVao_DoiQuai_CongKich = this.Item_Wear[15].Vat_Pham_Chong_Lai_Quai_Luc_Cong_Kich;
										this.TrangBiThemVao_DoiQuai_PhongNgu = this.Item_Wear[15].Vat_Pham_Chong_Lai_Quai_Luc_Phong_Ngu;
										this.HeavenPet_ThemVao_CongLucVoCong = this.Item_Wear[15].Vat_Pham_Chong_Lai_Quai_Luc_Cong_Kich;
										this.HeavenPet_ThemVao_UyLucPhongThu = this.Item_Wear[15].Vat_Pham_Chong_Lai_Quai_Luc_Phong_Ngu;
										this.FLD_TrangBi_ThemVao_TrungDich += this.Item_Wear[15].VatPham_ThuocTinh_TiLeChinhXac_GiaTang;
										this.FLD_TrangBi_ThemVao_TrungDichTiLePhanTram += this.Item_Wear[15].VatPham_ThuocTinh_GiaTang_TiLe_PhanTram_TrungDich;
										this.FLD_TrangBi_ThemVao_NeTranh += this.Item_Wear[15].VatPham_ThuocTinh_NeTranh_Suat_GiaTang;
										this.FLD_TrangBi_ThemVao_NeTranhTiLePhanTram += this.Item_Wear[15].VatPham_ThuocTinh_Gia_Tang_TiLe_PhanTram_NeTranh;
									}
								}
							}
						}
						num4 = i;
					}
				}
				catch (Exception ex)
				{
					int num5 = 1;
					string text = "Error CalculateCharacter Equipment Data ";
					Exception ex2 = ex;
					Form1.WriteLine(num5, text + ((ex2 != null) ? ex2.ToString() : null));
				}
				try
				{
					for (int j = 0; j < 6; j = num4 + 1)
					{
						bool flag40 = this.GMMode != 0;
						if (flag40)
						{
							this.GameMessage("Mang than chau : " + j.ToString(), 7, "");
						}
						ItemOptionClass itemOption2 = ItemOptionClass.GetItemOption((int)this.ThietBiTab3[j].GetVatPham_ID);
						bool flag41 = itemOption2 != null && this.ThietBiTab3[j].GetVatPham_ID == (long)itemOption2.FLD_PID;
						if (flag41)
						{
							bool flag42 = itemOption2.Bonus_HP != 0;
							if (flag42)
							{
								this.FLD_TrangBi_ThemVao_HP += itemOption2.Bonus_HP;
							}
							bool flag43 = itemOption2.Bonus_PercentHP != 0;
							if (flag43)
							{
								this.FLD_ItemOptions_ThemVao_PercentHP += (double)itemOption2.Bonus_PercentHP / 100.0;
							}
							bool flag44 = itemOption2.Bonus_MP != 0;
							if (flag44)
							{
								this.FLD_TrangBi_ThemVao_MP += itemOption2.Bonus_MP;
							}
							bool flag45 = itemOption2.Bonus_PercentMP != 0;
							if (flag45)
							{
								this.FLD_ItemOptions_ThemVao_PercentMP += (double)itemOption2.Bonus_PercentMP / 100.0;
							}
							bool flag46 = itemOption2.Bonus_ATK != 0;
							if (flag46)
							{
								this.FLD_TrangBi_ThemVao_CongKich += itemOption2.Bonus_ATK;
							}
							bool flag47 = itemOption2.Bonus_PercentATK != 0;
							if (flag47)
							{
								this.FLD_ItemOptions_ThemVao_PercentATK += (double)itemOption2.Bonus_PercentATK / 100.0;
							}
							bool flag48 = itemOption2.Bonus_DF != 0;
							if (flag48)
							{
								this.FLD_TrangBi_ThemVao_PhongNgu += itemOption2.Bonus_DF;
							}
							this.FLD_TrangBi_ThemVao_PhongNguNew += itemOption2.Bonus_DF;
							bool flag49 = itemOption2.Bonus_PercentDF != 0;
							if (flag49)
							{
								this.FLD_ItemOptions_ThemVao_PercentDF += (double)itemOption2.Bonus_PercentDF / 100.0;
							}
							bool flag50 = itemOption2.Bonus_PercentATKSkill != 0;
							if (flag50)
							{
								this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += (double)itemOption2.Bonus_PercentATKSkill / 100.0;
							}
							bool flag51 = itemOption2.Bonus_DefSkill != 0;
							if (flag51)
							{
								this.FLD_TrangBi_LucPhongNguVoCong += (double)itemOption2.Bonus_DefSkill;
							}
							bool flag52 = itemOption2.Bonus_Qigong != 0;
							if (flag52)
							{
								this.FLD_TrangBi_ThemVao_KhiCong += itemOption2.Bonus_Qigong;
							}
							bool flag53 = itemOption2.Bonus_DropGold != 0;
							if (flag53)
							{
								this.FLD_TrangBi_ThemVao_ThuHoachDuocTienTrongGame_TiLePhanTram += (double)itemOption2.Bonus_DropGold / 100.0;
							}
							bool flag54 = itemOption2.Bonus_Exp != 0;
							if (flag54)
							{
								this.FLD_TrangBi_ThemVao_PhanTramKinhNghiem += (double)itemOption2.Bonus_Exp / 100.0;
							}
							bool flag55 = itemOption2.Bonus_Lucky != 0;
							if (flag55)
							{
								this.FLD_TrangBi_ThemVao_HopThanh_XacXuatThanhCong_TiLePhanTram += (double)itemOption2.Bonus_Lucky / 100.0;
							}
							bool flag56 = itemOption2.Bonus_Accuracy != 0;
							if (flag56)
							{
								this.FLD_TrangBi_ThemVao_TrungDich += itemOption2.Bonus_Accuracy;
							}
							bool flag57 = itemOption2.Bonus_Evasion != 0;
							if (flag57)
							{
								this.FLD_TrangBi_ThemVao_NeTranh += itemOption2.Bonus_Evasion;
							}
						}
						bool flag58 = this.ThietBiTab3[j].GetVatPham_ID != 0L;
						if (flag58)
						{
							this.ThietBiTab3[j].DatDuocVatPham_ThuocTinhPhuongThuc();
							this.FLD_TrangBi_ThemVao_CongKich += (this.ThietBiTab3[j].Vat_Pham_Luc_Cong_Kich + this.ThietBiTab3[j].Vat_Pham_Luc_Cong_KichMAX) / 2;
							this.FLD_TrangBi_ThemVao_PhongNgu += this.ThietBiTab3[j].Vat_Pham_Luc_Phong_Ngu;
							this.FLD_TrangBi_ThemVao_PhongNguNew += this.ThietBiTab3[j].Vat_Pham_Luc_Phong_NguNew;
							bool flag59 = j == 3;
							if (flag59)
							{
								this.VuKhi_LucCongKich += (this.ThietBiTab3[j].Vat_Pham_Luc_Cong_KichNew + this.ThietBiTab3[j].Vat_Pham_Luc_Cong_KichMaxNew) / 2;
							}
							bool flag60 = j == 0;
							if (flag60)
							{
								this.YPhuc_LucPhongNgu += this.ThietBiTab3[j].Vat_Pham_Luc_Phong_NguNew;
							}
							this.FLD_TrangBi_ThemVao_GiamXuongTiLePhanTramCongKich += this.ThietBiTab3[j].VatPham_ThuocTinh_GiamXuong_TiLePhanTram_CongKich;
							this.FLD_TrangBi_ThemVao_GiamXuongTiLePhanTramPhongNgu += this.ThietBiTab3[j].VatPham_ThuocTinh_GiamXuong_TiLePhanTram_PhongNgu;
							this.FLD_TrangBi_ThemVao_Phan_NoKhi += this.ThietBiTab3[j].VatPham_ThuocTinh_PhanNo_GiaTri_GiaTang;
							this.FLD_TrangBi_ThemVao_KhoiTao_XacSuat_PhanNo_BanDauTiLePhanTram += this.ThietBiTab3[j].VatPham_ThuocTinh_BanDau_HoaPhanNo_XacSuat_TiLe_PhanTram;
							this.FLD_TrangBi_ThemVao_TrungDocXacSuatTiLePhanTram += this.ThietBiTab3[j].VatPham_ThuocTinh_ThemVao_TrungDoc_TiLe_TiLePhanTram;
							this.FLD_TrangBi_ThemVao_TrungDich += this.ThietBiTab3[j].VatPham_ThuocTinh_TiLeChinhXac_GiaTang;
							this.FLD_TrangBi_ThemVao_TrungDichTiLePhanTram += this.ThietBiTab3[j].VatPham_ThuocTinh_GiaTang_TiLe_PhanTram_TrungDich;
							this.FLD_TrangBi_ThemVao_NeTranh += this.ThietBiTab3[j].VatPham_ThuocTinh_NeTranh_Suat_GiaTang;
							this.FLD_TrangBi_ThemVao_NeTranhTiLePhanTram += this.ThietBiTab3[j].VatPham_ThuocTinh_Gia_Tang_TiLe_PhanTram_NeTranh;
							this.FLD_TrangBi_ThemVao_MucThuongTon += this.ThietBiTab3[j].VatPham_ThuocTinh_ThemVao_MucThuongTon;
							this.FLD_TrangBi_GiamXuong_MucThuongTon += (double)this.ThietBiTab3[j].VatPham_ThuocTinh_GiamXuong_MucThuongTon;
							this.FLD_TrangBi_ThemVao_KhiCong += this.ThietBiTab3[j].VatPham_ThuocTinh_ToanBo_KhiCong_DangCap_GiaTang;
							this.FLD_TrangBi_ThemVao_HP += this.ThietBiTab3[j].VatPham_ThuocTinh_SinhMenhLuc_GiaTang;
							bool flag61 = this.GMMode != 0;
							if (flag61)
							{
								this.GameMessage("Them HP 1 : " + this.ThietBiTab3[j].VatPham_ThuocTinh_SinhMenhLuc_GiaTang.ToString());
							}
							this.FLD_TrangBi_ThemVao_MP += this.ThietBiTab3[j].VatPham_ThuocTinh_NoiCong_Luc_GiaTang;
							this.FLD_TrangBi_ThemVao_RecoveryMoney += this.ThietBiTab3[j].VatPham_ThuocTinh_TangKhaNangHoiPhuc_LaChan;
							this.TrangBiThemVao_DoiQuai_PhongNgu += this.ThietBiTab3[j].Vat_Pham_Chong_Lai_Quai_Luc_Phong_Ngu;
							this.TrangBiThemVao_DoiQuai_CongKich += this.ThietBiTab3[j].Vat_Pham_Chong_Lai_Quai_Luc_Cong_Kich;
							bool flag62 = this.ThietBiTab3[j].VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang > 0;
							if (flag62)
							{
								this.FLD_TrangBi_LucPhongNguVoCong += (double)this.ThietBiTab3[j].VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang;
								this.FLD_TrangBi_VoCong_LucPhongNgu_GiaTangTiLePhanTram += (double)this.ThietBiTab3[j].VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew * (1.0 - World.TyLePhanTram_PhongNguVoCong) * 0.01;
							}
							bool flag63 = this.ThietBiTab3[j].VatPham_ThuocTinh_VoCong_LucCongKich > 0;
							if (flag63)
							{
								this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += (double)this.ThietBiTab3[j].VatPham_ThuocTinh_VoCong_LucCongKich * World.TyLePhanTram_CongKichVoCong;
							}
						}
						num4 = j;
					}
				}
				catch (Exception ex3)
				{
					int num6 = 1;
					string text2 = "Error CalculateCharacter Equipment Data ";
					Exception ex4 = ex3;
					Form1.WriteLine(num6, text2 + ((ex4 != null) ? ex4.ToString() : null));
				}
				for (int k = 0; k <= 15; k = num4 + 1)
				{
					ItmeClass itmeClass=new ItmeClass();
					bool flag64 = this.Item_Wear[k].GetVatPham_ID != 0L && World.Itme.TryGetValue(Buffer.ToInt32(this.Item_Wear[k].VatPham_ID, 0), out itmeClass) && (itmeClass.FLD_RESIDE2 != 13 || this.Player_Job == 4 || this.Player_Job == 11);
					if (flag64)
					{
						bool flag65 = k == 15;
						if (flag65)
						{
						}
						bool flag66 = itmeClass.FLD_ITEMGROUP != "";
						if (flag66)
						{
							this.FLD_Check_TrangBiGroup = this.FLD_Check_TrangBiGroup + itmeClass.FLD_ITEMGROUP + ",";
						}
						bool flag67 = itmeClass.FLD_NJ > 0 && this.Item_Wear[k].FLD_FJ_NJ <= 0;
						if (flag67)
						{
							this.Item_Wear[k].FLD_FJ_NJ = 0;
						}
						else
						{
							bool flag68 = itmeClass.FLD_NJ > 0;
							if (flag68)
							{
								num4 = num3;
								num3 = num4 + 1;
							}
							bool flag69 = (itmeClass.FLD_RESIDE2 != 14 || this.KiemTraMonGiap_DieuKien((int)this.Item_Wear[k].GetVatPham_ID)) && this.Player_Level >= itmeClass.FLD_LEVEL && this.Player_Job_leve >= itmeClass.FLD_JOB_LEVEL;
							if (flag69)
							{
								bool flag70 = itmeClass.FLD_RESIDE1 != 0;
								if (flag70)
								{
									bool flag71 = itmeClass.FLD_RESIDE2 == 13;
									if (flag71)
									{
										bool flag72 = this.Player_Job == 11;
										if (flag72)
										{
											bool flag73 = itmeClass.FLD_PID == 1000000992 || itmeClass.FLD_PID == 1000000993 || itmeClass.FLD_PID == 1000000994 || itmeClass.FLD_PID == 1000000995;
											if (flag73)
											{
												goto IL_6D56;
											}
										}
										else
										{
											bool flag74 = this.Player_Job == 4 && (itmeClass.FLD_PID == 1000001536 || itmeClass.FLD_PID == 1000001537 || itmeClass.FLD_PID == 1000001538 || itmeClass.FLD_PID == 1000001539 || itmeClass.FLD_PID == 1000001540);
											if (flag74)
											{
												goto IL_6D56;
											}
										}
									}
									else
									{
										bool flag75 = itmeClass.FLD_RESIDE1 != this.Player_Job;
										if (flag75)
										{
											goto IL_6D56;
										}
									}
								}
								bool flag76 = itmeClass.FLD_SEX == 0 || this.Player_Sex == itmeClass.FLD_SEX;
								if (flag76)
								{
									this.FLD_TrangBi_ThemVao_ThucTinh = 0;
									this.Item_Wear[k].DatDuocVatPham_ThuocTinhPhuongThuc2(this.FLD_TrangBi_ThemVao_DoPhongNgu_CuongHoa, this.TriggerAttributePromotion, this.UserName);
									this.FLD_TrangBi_ThemVao_CongKich += (this.Item_Wear[k].Vat_Pham_Luc_Cong_Kich + this.Item_Wear[k].Vat_Pham_Luc_Cong_KichMAX) / 2;
									this.FLD_TrangBi_ThemVao_PhongNgu += this.Item_Wear[k].Vat_Pham_Luc_Phong_Ngu;
									this.FLD_TrangBi_ThemVao_PhongNguNew += this.Item_Wear[k].Vat_Pham_Luc_Phong_NguNew;
									bool flag77 = k == 0 || k == 3;
									if (flag77)
									{
										this.ThietLapThongSo_HieuUngBatLoi_ThuocTinh(k, this.Item_Wear[k].Get_Element_Type, this.Item_Wear[k].Get_Element_Level);
										this.ThietLapThongSo_HieuUngTuLinh(k, this.Item_Wear[k].FLD_FJ_SucManh4ViThan, this.Item_Wear[k].FLD_FJ_LowSoul);
									}
									this.DatDuocBonusVatPhamTheoCuongHoa(this.Item_Wear[k].VatPham_ThuocTinh_Manh, (int)this.Item_Wear[k].GetVatPham_ID);
									bool flag78 = k == 3;
									if (flag78)
									{
										this.VuKhi_LucCongKich += (this.Item_Wear[k].Vat_Pham_Luc_Cong_KichNew + this.Item_Wear[k].Vat_Pham_Luc_Cong_KichMaxNew) / 2;
									}
									bool flag79 = k == 0;
									if (flag79)
									{
										this.YPhuc_LucPhongNgu += this.Item_Wear[k].Vat_Pham_Luc_Phong_NguNew;
									}
									this.FLD_TrangBi_ThemVao_GiamXuongTiLePhanTramCongKich += this.Item_Wear[k].VatPham_ThuocTinh_GiamXuong_TiLePhanTram_CongKich;
									this.FLD_TrangBi_ThemVao_GiamXuongTiLePhanTramPhongNgu += this.Item_Wear[k].VatPham_ThuocTinh_GiamXuong_TiLePhanTram_PhongNgu;
									this.FLD_TrangBi_ThemVao_Phan_NoKhi += this.Item_Wear[k].VatPham_ThuocTinh_PhanNo_GiaTri_GiaTang;
									this.FLD_TrangBi_ThemVao_KhoiTao_XacSuat_PhanNo_BanDauTiLePhanTram += this.Item_Wear[k].VatPham_ThuocTinh_BanDau_HoaPhanNo_XacSuat_TiLe_PhanTram;
									this.FLD_TrangBi_ThemVao_TrungDocXacSuatTiLePhanTram += this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_TrungDoc_TiLe_TiLePhanTram;
									this.FLD_TrangBi_ThemVao_TrungDich += this.Item_Wear[k].VatPham_ThuocTinh_TiLeChinhXac_GiaTang;
									this.FLD_TrangBi_ThemVao_TrungDichTiLePhanTram += this.Item_Wear[k].VatPham_ThuocTinh_GiaTang_TiLe_PhanTram_TrungDich;
									this.FLD_TrangBi_ThemVao_NeTranh += this.Item_Wear[k].VatPham_ThuocTinh_NeTranh_Suat_GiaTang;
									this.FLD_TrangBi_ThemVao_NeTranhTiLePhanTram += this.Item_Wear[k].VatPham_ThuocTinh_Gia_Tang_TiLe_PhanTram_NeTranh;
									this.FLD_TrangBi_ThemVao_MucThuongTon += this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_MucThuongTon;
									this.FLD_TrangBi_GiamXuong_MucThuongTon += (double)this.Item_Wear[k].VatPham_ThuocTinh_GiamXuong_MucThuongTon;
									this.FLD_TrangBi_ThemVao_GiamNeTranh_DoiThu += this.Item_Wear[k].VatPham_ThemVao_GiamNeTranh_DoiThu / 100.0;
									bool flag80 = this.XacDinhPVPTrangBiCuongHoa((int)this.Item_Wear[k].GetVatPham_ID);
									if (flag80)
									{
										bool flag81 = this.Item_Wear[0].VatPham_ThuocTinh_Manh + this.FLD_TrangBi_ThemVao_DoPhongNgu_CuongHoa >= 13;
										if (flag81)
										{
											this.FLD_TrangBi_ThemVao_HP += 260;
										}
										else
										{
											bool flag82 = this.Item_Wear[4].VatPham_ThuocTinh_Manh + this.FLD_TrangBi_ThemVao_DoPhongNgu_CuongHoa >= 13;
											if (flag82)
											{
												this.FLD_TrangBi_ThemVao_HP += 260;
											}
											else
											{
												bool flag83 = this.Item_Wear[1].VatPham_ThuocTinh_Manh + this.FLD_TrangBi_ThemVao_DoPhongNgu_CuongHoa >= 13;
												if (flag83)
												{
													this.FLD_TrangBi_ThemVao_HP += 260;
												}
												else
												{
													bool flag84 = this.Item_Wear[2].VatPham_ThuocTinh_Manh + this.FLD_TrangBi_ThemVao_DoPhongNgu_CuongHoa >= 13;
													if (flag84)
													{
														this.FLD_TrangBi_ThemVao_HP += 260;
													}
													else
													{
														bool flag85 = this.Item_Wear[5].VatPham_ThuocTinh_Manh + this.FLD_TrangBi_ThemVao_DoPhongNgu_CuongHoa >= 13;
														if (flag85)
														{
															this.FLD_TrangBi_ThemVao_HP += 260;
														}
													}
												}
											}
										}
									}
									bool flag86 = this.Item_Wear[k].VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang > 0;
									if (flag86)
									{
										this.FLD_TrangBi_LucPhongNguVoCong += (double)this.Item_Wear[k].VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTang;
										this.FLD_TrangBi_VoCong_LucPhongNgu_GiaTangTiLePhanTram += (double)this.Item_Wear[k].VatPham_ThuocTinh_VoCong_LucPhongNgu_GiaTangNew * (1.0 - World.TyLePhanTram_PhongNguVoCong) * 0.01;
										bool flag87 = k == 0;
										if (flag87)
										{
											this.YPhuc_LucPhongNguVoCong_TiLePhanTram += this.FLD_TrangBi_VoCong_LucPhongNgu_GiaTangTiLePhanTram;
										}
									}
									bool flag88 = this.Item_Wear[k].VatPham_ThuocTinh_VoCong_LucCongKich > 0;
									if (flag88)
									{
										this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += (double)this.Item_Wear[k].VatPham_ThuocTinh_VoCong_LucCongKich * World.TyLePhanTram_CongKichVoCong;
										bool flag89 = k == 3;
										if (flag89)
										{
											this.VuKhiTyLePhanTram_CongKichVoCong += this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram;
										}
									}
									this.FLD_TrangBi_ThemVao_KhiCong += this.Item_Wear[k].VatPham_ThuocTinh_ToanBo_KhiCong_DangCap_GiaTang;
									bool flag90 = this.GMMode != 0;
									if (flag90)
									{
										this.GameMessage("Them HP 2 : " + this.Item_Wear[k].VatPham_ThuocTinh_ToanBo_KhiCong_DangCap_GiaTang.ToString());
									}
									this.FLD_TrangBi_ThemVao_HP += this.Item_Wear[k].VatPham_ThuocTinh_SinhMenhLuc_GiaTang;
									this.FLD_TrangBi_ThemVao_MP += this.Item_Wear[k].VatPham_ThuocTinh_NoiCong_Luc_GiaTang;
									this.FLD_TrangBi_ThemVao_RecoveryMoney += this.Item_Wear[k].VatPham_ThuocTinh_TangKhaNangHoiPhuc_LaChan;
									this.TrangBiThemVao_DoiQuai_PhongNgu += this.Item_Wear[k].Vat_Pham_Chong_Lai_Quai_Luc_Phong_Ngu;
									this.TrangBiThemVao_DoiQuai_CongKich += this.Item_Wear[k].Vat_Pham_Chong_Lai_Quai_Luc_Cong_Kich;
									bool flag91 = this.Player_Job == 11;
									if (flag91)
									{
										this.FLD_TrangBi_ThemVao_LaChan += this.Item_Wear[k].VatPham_ThuocTinh_LaChan_GiaTang;
									}
									else
									{
										this.FLD_TrangBi_ThemVao_LaChan = 0;
									}
									bool flag92 = this.Item_Wear[k].FLD_FJ_TrungCapPhuHon <= 22 && this.Item_Wear[k].FLD_FJ_TrungCapPhuHon >= 21;
									if (flag92)
									{
										bool flag93 = this.Item_Wear[k].FLD_FJ_LowSoul > 0;
										if (flag93)
										{
											this.FLD_TrangBi_ThemVao_ThucTinh = this.Item_Wear[k].FLD_FJ_TrungCapPhuHon - 20;
										}
									}
									else
									{
										bool flag94 = this.Item_Wear[k].FLD_FJ_TrungCapPhuHon <= 20 && this.Item_Wear[k].FLD_FJ_TrungCapPhuHon >= 16;
										if (flag94)
										{
											this.FLD_TrangBi_ThemVao_Than = (int)((double)(this.Item_Wear[k].FLD_FJ_TrungCapPhuHon - 15) * 0.01 * (double)this.FLD_Than);
											this.FLD_TrangBi_ThemVao_TrungDich += this.FLD_TrangBi_ThemVao_Than;
										}
										else
										{
											bool flag95 = this.Item_Wear[k].FLD_FJ_TrungCapPhuHon <= 15 && this.Item_Wear[k].FLD_FJ_TrungCapPhuHon >= 11;
											if (flag95)
											{
												this.FLD_TrangBi_ThemVao_Luc = (int)((double)(this.Item_Wear[k].FLD_FJ_TrungCapPhuHon - 10) * 0.01 * (double)this.FLD_Luc);
												this.FLD_TrangBi_ThemVao_PhongNgu += this.FLD_TrangBi_ThemVao_Luc;
											}
											else
											{
												bool flag96 = this.Item_Wear[k].FLD_FJ_TrungCapPhuHon <= 10 && this.Item_Wear[k].FLD_FJ_TrungCapPhuHon >= 6;
												if (flag96)
												{
													this.FLD_TrangBi_ThemVao_The = (int)((double)(this.Item_Wear[k].FLD_FJ_TrungCapPhuHon - 5) * 0.01 * (double)this.FLD_The);
													this.FLD_TrangBi_ThemVao_CongKich += this.FLD_TrangBi_ThemVao_The;
												}
												else
												{
													bool flag97 = this.Item_Wear[k].FLD_FJ_TrungCapPhuHon <= 5 && this.Item_Wear[k].FLD_FJ_TrungCapPhuHon >= 1;
													if (flag97)
													{
														this.FLD_TrangBi_ThemVao_Tam = (int)((double)this.Item_Wear[k].FLD_FJ_TrungCapPhuHon * 0.01 * (double)this.FLD_Tam);
														this.FLD_TrangBi_ThemVao_NeTranh += this.FLD_TrangBi_ThemVao_Tam;
													}
												}
											}
										}
									}
									bool flag98 = this.Item_Wear[k].FLD_FJ_TrungCapPhuHon <= 51 && this.Item_Wear[k].FLD_FJ_TrungCapPhuHon >= 47;
									if (flag98)
									{
										this.TrungCapPhuHon_HonNguyen = this.Item_Wear[k].FLD_FJ_TrungCapPhuHon - 46;
									}
									else
									{
										bool flag99 = this.Item_Wear[k].FLD_FJ_TrungCapPhuHon <= 46 && this.Item_Wear[k].FLD_FJ_TrungCapPhuHon >= 42;
										if (flag99)
										{
											this.TrungCapPhuHon_HoThe = this.Item_Wear[k].FLD_FJ_TrungCapPhuHon - 41;
										}
										else
										{
											bool flag100 = this.Item_Wear[k].FLD_FJ_TrungCapPhuHon <= 41 && this.Item_Wear[k].FLD_FJ_TrungCapPhuHon >= 37;
											if (flag100)
											{
												this.TrungCapPhuHon_DiTinh = this.Item_Wear[k].FLD_FJ_TrungCapPhuHon - 36;
											}
											else
											{
												bool flag101 = this.Item_Wear[k].FLD_FJ_TrungCapPhuHon <= 36 && this.Item_Wear[k].FLD_FJ_TrungCapPhuHon >= 34;
												if (flag101)
												{
													this.TrungCapPhuHon_PhanNo = this.Item_Wear[k].FLD_FJ_TrungCapPhuHon - 33;
												}
												else
												{
													bool flag102 = this.Item_Wear[k].FLD_FJ_TrungCapPhuHon <= 33 && this.Item_Wear[k].FLD_FJ_TrungCapPhuHon >= 31;
													if (flag102)
													{
														this.TrungCapPhuHon_KyDuyen = this.Item_Wear[k].FLD_FJ_TrungCapPhuHon - 30;
													}
													else
													{
														bool flag103 = this.Item_Wear[k].FLD_FJ_TrungCapPhuHon <= 30 && this.Item_Wear[k].FLD_FJ_TrungCapPhuHon >= 28;
														if (flag103)
														{
															this.TrungCapPhuHon_HapHon = this.Item_Wear[k].FLD_FJ_TrungCapPhuHon - 27;
														}
														else
														{
															bool flag104 = this.Item_Wear[k].FLD_FJ_TrungCapPhuHon <= 27 && this.Item_Wear[k].FLD_FJ_TrungCapPhuHon >= 23;
															if (flag104)
															{
																this.TrungCapPhuHon_PhucCuu = this.Item_Wear[k].FLD_FJ_TrungCapPhuHon - 22;
															}
														}
													}
												}
											}
										}
									}
									bool flag105 = this.Item_Wear[k].FLD_RESIDE2 == 12;
									if (flag105)
									{
										this.KiemTraNguHanhAoChoang_ThuocTinhPhu(this.Item_Wear[k]);
										bool flag106 = this.Item_Wear[k].GetVatPham_ID == 26900772L || this.Item_Wear[k].GetVatPham_ID == 16900772L;
										if (flag106)
										{
											num4 = num3;
											num3 = num4 + 1;
										}
										this.FLD_TrangBi_ThemVao_TrungDichTiLePhanTram += this.Item_Wear[k].VatPham_ThuocTinh_GiaTang_TiLe_PhanTram_TrungDich;
										this.FLD_TrangBi_ThemVao_NeTranh += this.Item_Wear[k].VatPham_ThuocTinh_NeTranh_Suat_GiaTang;
									}
									bool flag107 = this.Item_Wear[k].FLD_RESIDE2 == 1 && this.Item_Wear[k].VatPham_ThuocTinh_Manh == 8;
									if (flag107)
									{
										this.FLD_TrangBi_ThemVao_PhongNgu += World.YPhuc8GiaiDoan_TangThemPhongNgu;
									}
									bool flag108 = this.Item_Wear[k].FLD_RESIDE2 == 1 && this.Item_Wear[k].VatPham_ThuocTinh_Manh == 9;
									if (flag108)
									{
										this.FLD_TrangBi_ThemVao_PhongNgu += World.YPhuc9GiaiDoan_TangThemPhongNgu;
									}
									bool flag109 = this.Item_Wear[k].FLD_RESIDE2 == 1 && this.Item_Wear[k].VatPham_ThuocTinh_Manh == 10;
									if (flag109)
									{
										this.FLD_TrangBi_ThemVao_PhongNgu += World.YPhuc10GiaiDoan_TangThemPhongNgu;
									}
									bool flag110 = this.Item_Wear[k].FLD_RESIDE2 == 1 && this.Item_Wear[k].VatPham_ThuocTinh_Manh == 11;
									if (flag110)
									{
										this.FLD_TrangBi_ThemVao_PhongNgu += World.YPhuc11GiaiDoan_TangThemPhongNgu;
									}
									bool flag111 = this.Item_Wear[k].FLD_RESIDE2 == 1 && this.Item_Wear[k].VatPham_ThuocTinh_Manh == 12;
									if (flag111)
									{
										this.FLD_TrangBi_ThemVao_PhongNgu += World.YPhuc12GiaiDoan_TangThemPhongNgu;
									}
									bool flag112 = this.Item_Wear[k].FLD_RESIDE2 == 1 && this.Item_Wear[k].VatPham_ThuocTinh_Manh == 13;
									if (flag112)
									{
										this.FLD_TrangBi_ThemVao_PhongNgu += World.YPhuc13GiaiDoan_TangThemPhongNgu;
									}
									bool flag113 = this.Item_Wear[k].FLD_RESIDE2 == 1 && this.Item_Wear[k].VatPham_ThuocTinh_Manh == 14;
									if (flag113)
									{
										this.FLD_TrangBi_ThemVao_PhongNgu += World.YPhuc14GiaiDoan_TangThemPhongNgu;
									}
									bool flag114 = this.Item_Wear[k].FLD_RESIDE2 == 1 && this.Item_Wear[k].VatPham_ThuocTinh_Manh == 15;
									if (flag114)
									{
										this.FLD_TrangBi_ThemVao_PhongNgu += World.YPhuc15GiaiDoan_TangThemPhongNgu;
									}
									bool flag115 = this.Item_Wear[k].FLD_RESIDE2 == 5 && this.Item_Wear[k].VatPham_ThuocTinh_Manh == 8;
									if (flag115)
									{
										this.FLD_TrangBi_ThemVao_PhongNgu += World.Giay8GiaiDoan_TangThemPhongNgu;
									}
									bool flag116 = this.Item_Wear[k].FLD_RESIDE2 == 5 && this.Item_Wear[k].VatPham_ThuocTinh_Manh == 9;
									if (flag116)
									{
										this.FLD_TrangBi_ThemVao_PhongNgu += World.Giay9GiaiDoan_TangThemPhongNgu;
									}
									bool flag117 = this.Item_Wear[k].FLD_RESIDE2 == 5 && this.Item_Wear[k].VatPham_ThuocTinh_Manh == 10;
									if (flag117)
									{
										this.FLD_TrangBi_ThemVao_PhongNgu += World.Giay10GiaiDoan_TangThemPhongNgu;
									}
									bool flag118 = this.Item_Wear[k].FLD_RESIDE2 == 5 && this.Item_Wear[k].VatPham_ThuocTinh_Manh == 11;
									if (flag118)
									{
										this.FLD_TrangBi_ThemVao_PhongNgu += World.Giay11GiaiDoan_TangThemPhongNgu;
									}
									bool flag119 = this.Item_Wear[k].FLD_RESIDE2 == 5 && this.Item_Wear[k].VatPham_ThuocTinh_Manh == 12;
									if (flag119)
									{
										this.FLD_TrangBi_ThemVao_PhongNgu += World.Giay12GiaiDoan_TangThemPhongNgu;
									}
									bool flag120 = this.Item_Wear[k].FLD_RESIDE2 == 5 && this.Item_Wear[k].VatPham_ThuocTinh_Manh == 13;
									if (flag120)
									{
										this.FLD_TrangBi_ThemVao_PhongNgu += World.Giay13GiaiDoan_TangThemPhongNgu;
									}
									bool flag121 = this.Item_Wear[k].FLD_RESIDE2 == 5 && this.Item_Wear[k].VatPham_ThuocTinh_Manh == 14;
									if (flag121)
									{
										this.FLD_TrangBi_ThemVao_PhongNgu += World.Giay14GiaiDoan_TangThemPhongNgu;
									}
									bool flag122 = this.Item_Wear[k].FLD_RESIDE2 == 5 && this.Item_Wear[k].VatPham_ThuocTinh_Manh == 15;
									if (flag122)
									{
										this.FLD_TrangBi_ThemVao_PhongNgu += World.Giay15GiaiDoan_TangThemPhongNgu;
									}
									bool flag123 = this.Item_Wear[k].FLD_RESIDE2 == 2 && this.Item_Wear[k].VatPham_ThuocTinh_Manh == 8;
									if (flag123)
									{
										this.FLD_TrangBi_ThemVao_PhongNgu += World.HoThu8GiaiDoan_TangThemPhongNgu;
									}
									bool flag124 = this.Item_Wear[k].FLD_RESIDE2 == 2 && this.Item_Wear[k].VatPham_ThuocTinh_Manh == 9;
									if (flag124)
									{
										this.FLD_TrangBi_ThemVao_PhongNgu += World.HoThu9GiaiDoan_TangThemPhongNgu;
									}
									bool flag125 = this.Item_Wear[k].FLD_RESIDE2 == 2 && this.Item_Wear[k].VatPham_ThuocTinh_Manh == 10;
									if (flag125)
									{
										this.FLD_TrangBi_ThemVao_PhongNgu += World.HoThu10GiaiDoan_TangThemPhongNgu;
									}
									bool flag126 = this.Item_Wear[k].FLD_RESIDE2 == 2 && this.Item_Wear[k].VatPham_ThuocTinh_Manh == 11;
									if (flag126)
									{
										this.FLD_TrangBi_ThemVao_PhongNgu += World.HoThu11GiaiDoan_TangThemPhongNgu;
									}
									bool flag127 = this.Item_Wear[k].FLD_RESIDE2 == 2 && this.Item_Wear[k].VatPham_ThuocTinh_Manh == 12;
									if (flag127)
									{
										this.FLD_TrangBi_ThemVao_PhongNgu += World.HoThu10GiaiDoan_TangThemPhongNgu;
									}
									bool flag128 = this.Item_Wear[k].FLD_RESIDE2 == 2 && this.Item_Wear[k].VatPham_ThuocTinh_Manh == 13;
									if (flag128)
									{
										this.FLD_TrangBi_ThemVao_PhongNgu += World.HoThu13GiaiDoan_TangThemPhongNgu;
									}
									bool flag129 = this.Item_Wear[k].FLD_RESIDE2 == 2 && this.Item_Wear[k].VatPham_ThuocTinh_Manh == 14;
									if (flag129)
									{
										this.FLD_TrangBi_ThemVao_PhongNgu += World.HoThu14GiaiDoan_TangThemPhongNgu;
									}
									bool flag130 = this.Item_Wear[k].FLD_RESIDE2 == 2 && this.Item_Wear[k].VatPham_ThuocTinh_Manh == 15;
									if (flag130)
									{
										this.FLD_TrangBi_ThemVao_PhongNgu += World.HoThu15GiaiDoan_TangThemPhongNgu;
									}
									bool flag131 = this.Item_Wear[k].FLD_RESIDE2 == 6 && this.Item_Wear[k].VatPham_ThuocTinh_Manh == 8;
									if (flag131)
									{
										this.FLD_TrangBi_ThemVao_PhongNgu += World.NoiGiap8GiaiDoan_TangThemPhongNgu;
									}
									bool flag132 = this.Item_Wear[k].FLD_RESIDE2 == 6 && this.Item_Wear[k].VatPham_ThuocTinh_Manh == 9;
									if (flag132)
									{
										this.FLD_TrangBi_ThemVao_PhongNgu += World.NoiGiap9GiaiDoan_TangThemPhongNgu;
									}
									bool flag133 = this.Item_Wear[k].FLD_RESIDE2 == 6 && this.Item_Wear[k].VatPham_ThuocTinh_Manh == 10;
									if (flag133)
									{
										this.FLD_TrangBi_ThemVao_PhongNgu += World.NoiGiap10GiaiDoan_TangThemPhongNgu;
									}
									bool flag134 = this.Item_Wear[k].FLD_RESIDE2 == 6 && this.Item_Wear[k].VatPham_ThuocTinh_Manh == 11;
									if (flag134)
									{
										this.FLD_TrangBi_ThemVao_PhongNgu += World.NoiGiap11GiaiDoan_TangThemPhongNgu;
									}
									bool flag135 = this.Item_Wear[k].FLD_RESIDE2 == 6 && this.Item_Wear[k].VatPham_ThuocTinh_Manh == 12;
									if (flag135)
									{
										this.FLD_TrangBi_ThemVao_PhongNgu += World.NoiGiap12GiaiDoan_TangThemPhongNgu;
									}
									bool flag136 = this.Item_Wear[k].FLD_RESIDE2 == 6 && this.Item_Wear[k].VatPham_ThuocTinh_Manh == 13;
									if (flag136)
									{
										this.FLD_TrangBi_ThemVao_PhongNgu += World.NoiGiap13GiaiDoan_TangThemPhongNgu;
									}
									bool flag137 = this.Item_Wear[k].FLD_RESIDE2 == 6 && this.Item_Wear[k].VatPham_ThuocTinh_Manh == 14;
									if (flag137)
									{
										this.FLD_TrangBi_ThemVao_PhongNgu += World.NoiGiap14GiaiDoan_TangThemPhongNgu;
									}
									bool flag138 = this.Item_Wear[k].FLD_RESIDE2 == 6 && this.Item_Wear[k].VatPham_ThuocTinh_Manh == 15;
									if (flag138)
									{
										this.FLD_TrangBi_ThemVao_PhongNgu += World.NoiGiap15GiaiDoan_TangThemPhongNgu;
									}
									bool flag139 = this.Item_Wear[k].FLD_RESIDE2 == 14;
									if (flag139)
									{
										BitConverter.ToInt32(this.Item_Wear[k].VatPham_ID, 0);
										bool flag140 = this.Item_Wear[k].FLD_CuongHoaSoLuong > 5;
										if (flag140)
										{
											this.CharacterAdditionalCombatPower += this.Item_Wear[k].FLD_CuongHoaSoLuong * 3;
											switch (this.Item_Wear[k].FLD_CuongHoaSoLuong)
											{
											case 6:
											{
												this.FLD_TrangBi_ThemVao_HP += 10;
												bool flag141 = this.Item_Wear[k].GetVatPham_ID >= 900105L && this.Item_Wear[k].GetVatPham_ID <= 900112L;
												if (flag141)
												{
													this.FLD_TrangBi_CongKich_TyLePhanTram += 0.03;
													this.FLD_TrangBi_PhongNgu_TyLePhanTram += 0.03;
												}
												break;
											}
											case 7:
											{
												this.FLD_TrangBi_ThemVao_HP += 20;
												bool flag142 = this.Item_Wear[k].GetVatPham_ID >= 900105L && this.Item_Wear[k].GetVatPham_ID <= 900112L;
												if (flag142)
												{
													this.FLD_TrangBi_CongKich_TyLePhanTram += 0.06;
													this.FLD_TrangBi_PhongNgu_TyLePhanTram += 0.06;
												}
												break;
											}
											case 8:
											{
												this.FLD_TrangBi_ThemVao_HP += 30;
												bool flag143 = this.Item_Wear[k].GetVatPham_ID >= 900105L && this.Item_Wear[k].GetVatPham_ID <= 900112L;
												if (flag143)
												{
													this.FLD_TrangBi_CongKich_TyLePhanTram += 0.09;
													this.FLD_TrangBi_PhongNgu_TyLePhanTram += 0.09;
												}
												break;
											}
											case 9:
											{
												this.FLD_TrangBi_ThemVao_HP += 40;
												bool flag144 = this.Item_Wear[k].GetVatPham_ID >= 900105L && this.Item_Wear[k].GetVatPham_ID <= 900112L;
												if (flag144)
												{
													this.FLD_TrangBi_CongKich_TyLePhanTram += 0.12;
													this.FLD_TrangBi_PhongNgu_TyLePhanTram += 0.12;
												}
												break;
											}
											case 10:
											{
												this.FLD_TrangBi_ThemVao_HP += 60;
												bool flag145 = this.Item_Wear[k].GetVatPham_ID >= 900105L && this.Item_Wear[k].GetVatPham_ID <= 900112L;
												if (flag145)
												{
													this.FLD_TrangBi_CongKich_TyLePhanTram += 0.15;
													this.FLD_TrangBi_PhongNgu_TyLePhanTram += 0.15;
												}
												break;
											}
											}
										}
									}
									bool flag146 = this.Item_Wear[k].FLD_RESIDE2 == 7;
									if (flag146)
									{
										this.FLD_TrangBi_ThemVao_PhongNgu += this.Item_Wear[k].FLD_CuongHoaSoLuong * 3;
									}
									bool flag147 = this.Item_Wear[k].FLD_RESIDE2 == 10;
									if (flag147)
									{
										this.FLD_TrangBi_ThemVao_CongKich += this.Item_Wear[k].FLD_CuongHoaSoLuong * 5;
									}
									int fld_CuongHoaSoLuong = this.Item_Wear[k].FLD_CuongHoaSoLuong;
									switch (itmeClass.FLD_RESIDE2)
									{
									case 1:
									{
										bool flag148 = this.FLD_TrangBi_ThemVao_VuKhi_CuongHoa > 0 && this.Item_Wear[k].VatPham_ThuocTinh_Manh + this.FLD_TrangBi_ThemVao_VuKhi_CuongHoa > 15;
										if (flag148)
										{
											this.FLD_TrangBi_GiaTangDoiPhuong_DiThuong = this.Item_Wear[k].VatPham_ThuocTinh_Manh + this.FLD_TrangBi_ThemVao_VuKhi_CuongHoa - 10;
										}
										break;
									}
									case 2:
									case 5:
									{
										bool flag149 = this.FLD_TrangBi_ThemVao_DoPhongNgu_CuongHoa > 0;
										if (flag149)
										{
											bool flag150 = fld_CuongHoaSoLuong <= 6;
											if (flag150)
											{
												int num7 = this.FLD_TrangBi_ThemVao_DoPhongNgu_CuongHoa * 3;
												this.FLD_TrangBi_ThemVao_PhongNgu += num7;
												this.FLD_TrangBi_ThemVao_PhongNguNew += num7;
												bool flag151 = itmeClass.FLD_RESIDE2 == 1;
												if (flag151)
												{
													this.YPhuc_LucPhongNgu += num7;
												}
												bool flag152 = itmeClass.FLD_LEVEL < 60;
												if (flag152)
												{
													this.FLD_TrangBi_ThemVao_HP += this.FLD_TrangBi_ThemVao_DoPhongNgu_CuongHoa * 5;
													bool flag153 = this.GMMode != 0;
													if (flag153)
													{
														this.GameMessage("Them HP 6 : " + (this.FLD_TrangBi_ThemVao_DoPhongNgu_CuongHoa * 5).ToString());
													}
												}
												else
												{
													this.FLD_TrangBi_GiamXuong_MucThuongTon += (double)(this.FLD_TrangBi_ThemVao_DoPhongNgu_CuongHoa * 5);
													bool flag154 = this.GMMode != 0;
													if (flag154)
													{
														this.GameMessage("Them HP 6 : " + (this.FLD_TrangBi_ThemVao_DoPhongNgu_CuongHoa * 5).ToString());
													}
												}
											}
											else
											{
												bool flag155 = itmeClass.FLD_RESIDE2 == 1;
												if (flag155)
												{
													int num8 = (fld_CuongHoaSoLuong - 6) * 6;
													this.FLD_TrangBi_ThemVao_PhongNgu += num8;
													this.FLD_TrangBi_ThemVao_PhongNguNew += num8;
													this.YPhuc_LucPhongNgu += num8;
												}
												else
												{
													this.FLD_TrangBi_ThemVao_PhongNgu += this.FLD_TrangBi_ThemVao_DoPhongNgu_CuongHoa * 6;
													this.FLD_TrangBi_ThemVao_PhongNguNew += this.FLD_TrangBi_ThemVao_DoPhongNgu_CuongHoa * 6;
												}
												bool flag156 = itmeClass.FLD_LEVEL < 60;
												if (flag156)
												{
													this.FLD_TrangBi_ThemVao_HP += this.FLD_TrangBi_ThemVao_DoPhongNgu_CuongHoa * 10;
													this.GameMessage("Them HP 7 : " + (this.FLD_TrangBi_ThemVao_DoPhongNgu_CuongHoa * 10).ToString());
												}
												else
												{
													this.FLD_TrangBi_GiamXuong_MucThuongTon += (double)(this.FLD_TrangBi_ThemVao_DoPhongNgu_CuongHoa * 10);
													this.GameMessage("Them HP 7 : " + (this.FLD_TrangBi_ThemVao_DoPhongNgu_CuongHoa * 10).ToString());
												}
											}
										}
										bool flag157 = itmeClass.FLD_RESIDE2 == 1;
										if (flag157)
										{
											bool flag158 = this.Item_Wear[k].Get_Element_Type != 0 && this.Item_Wear[k].Get_Element_Level > 0;
											if (flag158)
											{
												int num9 = this.FLD_PhuThe_HoTro_ThemVao_DoPhongNguThuocTinh + this.FLD_KetHonLeVat_ThemVaoThuocTinhThach;
												switch (this.Item_Wear[k].Get_Element_Type)
												{
												case 1:
													this.FLD_TrangBi_ThemVao_GiamXuongTiLePhanTramCongKich += (double)num9 * 0.01;
													break;
												case 2:
													this.FLD_TrangBi_ThemVao_Phan_NoKhi += num9;
													break;
												case 3:
													this.FLD_TrangBi_ThemVao_NeTranhTiLePhanTram += (double)num9 * 0.01;
													break;
												case 5:
													this.FLD_TrangBi_ThemVao_PhongNgu += num9 * 3;
													this.FLD_TrangBi_ThemVao_PhongNguNew += num9 * 3;
													break;
												case 6:
													this.FLD_TrangBi_ThemVao_TrungDocXacSuatTiLePhanTram += (double)num9 * 0.01;
													break;
												}
											}
											bool flag159 = this.FLD_TrangBi_ThemVao_ThucTinh > 0;
											if (flag159)
											{
												int num10 = this.FLD_TrangBi_ThemVao_ThucTinh * 5;
												this.FLD_TrangBi_ThemVao_PhongNgu += num10;
												this.FLD_TrangBi_ThemVao_PhongNguNew += num10;
												this.YPhuc_LucPhongNgu += num10;
											}
										}
										bool flag160 = this.PhanDoan_TrangPhucTinhXao(this.Item_Wear[k].GetVatPham_ID, this.Item_Wear[k].FLD_RESIDE2);
										if (flag160)
										{
											num4 = num2;
											num2 = num4 + 1;
										}
										break;
									}
									case 4:
									{
										long getVatPham_ID = this.Item_Wear[k].GetVatPham_ID;
										bool flag161 = this.FLD_TrangBi_ThemVao_VuKhi_CuongHoa > 0;
										if (flag161)
										{
											int num11 = this.FLD_TrangBi_ThemVao_VuKhi_CuongHoa * 25;
											this.FLD_TrangBi_ThemVao_CongKich += num11;
											this.VuKhi_LucCongKich += num11;
											bool flag162 = this.Item_Wear[k].Get_Element_Type != 0 && this.Item_Wear[k].Get_Element_Level > 0;
											if (flag162)
											{
												int num12 = this.FLD_TrangBi_ThemVao_VuKhi_CuongHoa + this.FLD_PhuThe_HoTro_ThemVao_VuKhiThuocTinh + this.FLD_KetHonLeVat_ThemVaoThuocTinhThach;
												switch (this.Item_Wear[k].Get_Element_Type)
												{
												case 1:
													this.FLD_TrangBi_ThemVao_GiamXuongTiLePhanTramPhongNgu += (double)num12 * 0.005;
													break;
												case 2:
													this.FLD_TrangBi_ThemVao_KhoiTao_XacSuat_PhanNo_BanDauTiLePhanTram += (double)num12;
													break;
												case 3:
													this.FLD_TrangBi_ThemVao_TrungDichTiLePhanTram += (double)num12 * 0.01;
													break;
												case 4:
													this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += (double)num12 * 0.5 * 0.01;
													break;
												case 5:
													this.FLD_TrangBi_ThemVao_MucThuongTon += num12 * 3;
													break;
												case 6:
													this.FLD_TrangBi_ThemVao_TrungDocXacSuatTiLePhanTram += (double)num12 * 0.01;
													this.FLD_TrangBi_ThemVao_CongKich += num12 * 3;
													break;
												}
											}
											Dictionary<int, Itimesx> dictionary = new Dictionary<int, Itimesx>();
											dictionary.Add(0, this.Item_Wear[k].ThuocTinh1);
											dictionary.Add(1, this.Item_Wear[k].ThuocTinh2);
											dictionary.Add(2, this.Item_Wear[k].ThuocTinh3);
											dictionary.Add(3, this.Item_Wear[k].ThuocTinh4);
											for (int l = 0; l < 4; l = num4 + 1)
											{
												bool flag163 = dictionary[l].ThuocTinhLoaiHinh != 0;
												if (flag163)
												{
													int thuocTinhLoaiHinh = dictionary[l].ThuocTinhLoaiHinh;
													bool flag164 = thuocTinhLoaiHinh <= 3;
													if (flag164)
													{
														bool flag165 = thuocTinhLoaiHinh != 1;
														if (flag165)
														{
															bool flag166 = thuocTinhLoaiHinh == 3;
															if (flag166)
															{
																double num13 = 0.0;
																switch (fld_CuongHoaSoLuong)
																{
																case 5:
																{
																	bool flag167 = l >= 2;
																	if (flag167)
																	{
																		goto IL_3C57;
																	}
																	num13 = 1.0;
																	break;
																}
																case 6:
																	num13 = 1.0;
																	break;
																case 7:
																{
																	bool flag168 = l >= 3;
																	if (flag168)
																	{
																		goto IL_3C57;
																	}
																	num13 = 2.0;
																	break;
																}
																case 8:
																	num13 = 2.0;
																	break;
																case 9:
																	num13 = 2.0;
																	break;
																case 10:
																	num13 = 2.0;
																	break;
																case 11:
																	num13 = 15.0;
																	break;
																case 12:
																	num13 = 15.0;
																	break;
																case 13:
																	num13 = 1.0;
																	break;
																}
																this.FLD_TrangBi_ThemVao_HP += (int)num13;
																bool flag169 = this.GMMode != 0;
																if (flag169)
																{
																	this.GameMessage("Them HP 5 : " + ((int)num13).ToString());
																}
															}
														}
														else
														{
															double num14 = 0.0;
															switch (fld_CuongHoaSoLuong)
															{
															case 5:
															{
																bool flag170 = l >= 2;
																if (flag170)
																{
																	goto IL_3C57;
																}
																num14 = 1.0;
																break;
															}
															case 6:
																num14 = 1.0;
																break;
															case 7:
															{
																bool flag171 = l >= 3;
																if (flag171)
																{
																	goto IL_3C57;
																}
																num14 = 2.0;
																break;
															}
															case 8:
																num14 = 2.0;
																break;
															case 9:
																num14 = 2.0;
																break;
															case 10:
																num14 = 2.0;
																break;
															case 11:
																num14 = 8.0;
																break;
															case 12:
																num14 = 8.0;
																break;
															case 13:
																num14 = 1.0;
																break;
															}
															this.FLD_TrangBi_ThemVao_CongKich += (int)num14;
														}
													}
													else
													{
														bool flag172 = thuocTinhLoaiHinh != 7;
														if (flag172)
														{
															bool flag173 = thuocTinhLoaiHinh == 10;
															if (flag173)
															{
																double num15 = 0.0;
																switch (fld_CuongHoaSoLuong)
																{
																case 5:
																{
																	bool flag174 = l >= 2;
																	if (flag174)
																	{
																		goto IL_3C57;
																	}
																	num15 = 1.0;
																	break;
																}
																case 6:
																	num15 = 1.0;
																	break;
																case 7:
																{
																	bool flag175 = l >= 3;
																	if (flag175)
																	{
																		goto IL_3C57;
																	}
																	num15 = 2.0;
																	break;
																}
																case 8:
																	num15 = 2.0;
																	break;
																case 9:
																	num15 = 2.0;
																	break;
																case 10:
																	num15 = 2.0;
																	break;
																case 11:
																	num15 = 15.0;
																	break;
																case 12:
																	num15 = 15.0;
																	break;
																case 13:
																	num15 = 1.0;
																	break;
																}
																this.FLD_TrangBi_ThemVao_MucThuongTon += (int)num15;
															}
														}
														else
														{
															double num16 = 0.0;
															switch (fld_CuongHoaSoLuong)
															{
															case 5:
															{
																bool flag176 = l >= 2;
																if (flag176)
																{
																	goto IL_3C57;
																}
																num16 = 1.0;
																break;
															}
															case 6:
																num16 = 1.0;
																break;
															case 7:
															{
																bool flag177 = l >= 3;
																if (flag177)
																{
																	goto IL_3C57;
																}
																num16 = 2.0;
																break;
															}
															case 8:
																num16 = 2.0;
																break;
															case 9:
																num16 = 2.0;
																break;
															case 10:
																num16 = 2.0;
																break;
															case 11:
																num16 = 11.0;
																break;
															case 12:
																num16 = 11.0;
																break;
															case 13:
																num16 = 1.0;
																break;
															}
															this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += num16 * World.TyLePhanTram_CongKichVoCong;
														}
													}
												}
												IL_3C57:
												num4 = l;
											}
											bool flag178 = fld_CuongHoaSoLuong >= 14;
											if (flag178)
											{
												this.Khoa_ChatTyLeCaCuocNhanVat = 10;
											}
											switch (fld_CuongHoaSoLuong)
											{
											case 8:
												num4 = this.FLD_TrangBi_ThemVao_KhiCong + 1;
												this.FLD_TrangBi_ThemVao_KhiCong = num4;
												break;
											case 9:
												this.FLD_TrangBi_ThemVao_KhiCong += 2;
												break;
											case 10:
												this.FLD_TrangBi_ThemVao_KhiCong += 2;
												break;
											case 11:
												this.FLD_TrangBi_ThemVao_KhiCong += 2;
												break;
											case 12:
												num4 = this.FLD_TrangBi_ThemVao_KhiCong + 1;
												this.FLD_TrangBi_ThemVao_KhiCong = num4;
												break;
											}
											dictionary.Clear();
										}
										this.FLD_TrangBi_ThemVao_TrungDich += 50;
										bool flag179 = this.FLD_TrangBi_ThemVao_ThucTinh > 0;
										if (flag179)
										{
											int num17 = this.FLD_TrangBi_ThemVao_ThucTinh * 8;
											this.FLD_TrangBi_ThemVao_CongKich += num17;
											this.VuKhi_LucCongKich += num17;
										}
										bool flag180 = getVatPham_ID != 101200001L && getVatPham_ID != 201200001L && getVatPham_ID != 301200001L && getVatPham_ID != 401200001L && getVatPham_ID != 501200001L && getVatPham_ID != 701200001L && getVatPham_ID != 801200001L && getVatPham_ID != 101220001L && getVatPham_ID != 201220001L && getVatPham_ID != 301220001L && getVatPham_ID != 401220001L && getVatPham_ID != 501220001L && getVatPham_ID != 701220001L && getVatPham_ID != 801220001L;
										if (flag180)
										{
											bool flag181 = this.FLD_TrangBi_ThemVao_VuKhi_CuongHoa > 0 && this.Item_Wear[k].VatPham_ThuocTinh_Manh + this.FLD_TrangBi_ThemVao_VuKhi_CuongHoa > 15;
											if (flag181)
											{
												this.FLD_TrangBi_GiaTang_DiThuongTrangThai = this.Item_Wear[k].VatPham_ThuocTinh_Manh + this.FLD_TrangBi_ThemVao_VuKhi_CuongHoa - 10;
											}
										}
										else
										{
											this.FLD_TrangBi_ThemVao_KhiCong += 3;
											this.FLD_TrangBi_ThemVao_PhanTramKinhNghiem += 0.5;
										}
										break;
									}
									case 6:
									{
										bool flag182 = this.PhanDoan_TrangPhucTinhXao(this.Item_Wear[k].GetVatPham_ID, this.Item_Wear[k].FLD_RESIDE2);
										if (flag182)
										{
											num4 = num2;
											num2 = num4 + 1;
										}
										break;
									}
									case 8:
									{
										bool flag183 = this.Item_Wear[k].GetVatPham_ID == 15L && this.Item_Wear[k].FLD_MAGIC2 == 70000020;
										if (flag183)
										{
											this.Item_Wear[k].VatPham_byte = new byte[World.KichThuoc_Cua1VatPham_TrongDatabase];
										}
										else
										{
											bool flag184 = this.Item_Wear[k].GetVatPham_ID == 1000500L || this.Item_Wear[k].GetVatPham_ID == 1020500L;
											if (flag184)
											{
												num4 = num;
												num = num4 + 1;
											}
										}
										break;
									}
									case 10:
									{
										bool flag185 = this.Item_Wear[k].GetVatPham_ID == 1700500L || this.Item_Wear[k].GetVatPham_ID == 1720500L;
										if (flag185)
										{
											num4 = num;
											num = num4 + 1;
										}
										break;
									}
									case 12:
									case 14:
									case 15:
									{
										this.FLD_TrangBi_ThemVao_HopThanh_XacXuatThanhCong_TiLePhanTram += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThangCap_XacSuat_ThanhCong * 0.01;
										this.FLD_TrangBi_ThemVao_ThuHoachDuocTienTrongGame_TiLePhanTram += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThuHoach_DuocTienTai_GiaTang * 0.01;
										this.FLD_TrangBi_ThemVao_PhanTramKinhNghiem += (double)this.Item_Wear[k].VatPham_ThuocTinh_KinhNghiem_ThuHoach_Duoc_GiaTang * 0.01;
										this.FLD_TrangBi_ThemVao_TuVong_TonThat_KinhNghiem_GiamBot += (double)this.Item_Wear[k].VatPham_ThuocTinh_TuVong_TonThat_KinhNghiem_GiamBot * 0.01;
										bool flag186 = this.Item_Wear[k].GetVatPham_ID == 26900772L || this.Item_Wear[k].GetVatPham_ID == 16900772L || this.Item_Wear[k].GetVatPham_ID == 26920772L || this.Item_Wear[k].GetVatPham_ID == 16920772L;
										if (flag186)
										{
											num4 = num;
											num = num4 + 1;
										}
										switch (this.Player_Job)
										{
										case 1:
										{
											bool flag187 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DAO_LucPhachHoaSon != 0;
											if (flag187)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_0 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DAO_LucPhachHoaSon;
											}
											bool flag188 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DAO_NhiepHonNhatKich != 0;
											if (flag188)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_1 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DAO_NhiepHonNhatKich;
											}
											bool flag189 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DAO_LienHoanPhiVu != 0;
											if (flag189)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_2 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DAO_LienHoanPhiVu;
											}
											bool flag190 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DAO_CuongPhong_VanPha != 0;
											if (flag190)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_3 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DAO_CuongPhong_VanPha;
											}
											bool flag191 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DAO_OnNhu_ThaiSon != 0;
											if (flag191)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_4 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DAO_OnNhu_ThaiSon;
											}
											bool flag192 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DAO_BaKhi_PhaGiap != 0;
											if (flag192)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_5 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DAO_BaKhi_PhaGiap;
											}
											bool flag193 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DAO_ChanVu_TuyetKich != 0;
											if (flag193)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_7 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DAO_ChanVu_TuyetKich;
											}
											bool flag194 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DAO_TuLuong_ThienCan != 0;
											if (flag194)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_8 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DAO_TuLuong_ThienCan;
											}
											bool flag195 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DAO_AmAnh_TuyetSat != 0;
											if (flag195)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_9 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DAO_AmAnh_TuyetSat;
											}
											bool flag196 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DAO_ManhLongSatTran != 0;
											if (flag196)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_10 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DAO_ManhLongSatTran;
											}
											bool flag197 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DAO_LuuQuang_LoanVu != 0;
											if (flag197)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_11 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DAO_LuuQuang_LoanVu;
											}
											break;
										}
										case 2:
										{
											bool flag198 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_KIEM_TruongHong_QuanNhat != 0;
											if (flag198)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_0 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_KIEM_TruongHong_QuanNhat;
											}
											bool flag199 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_KIEM_BachBien_ThanHanh != 0;
											if (flag199)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_1 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_KIEM_BachBien_ThanHanh;
											}
											bool flag200 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_KIEM_LienHoanPhiVu != 0;
											if (flag200)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_2 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_KIEM_LienHoanPhiVu;
											}
											bool flag201 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_KIEM_PhaThien_NhatKiem != 0;
											if (flag201)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_3 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_KIEM_PhaThien_NhatKiem;
											}
											bool flag202 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_KIEM_CuongPhong_VanPha != 0;
											if (flag202)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_4 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_KIEM_CuongPhong_VanPha;
											}
											bool flag203 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_KIEM_DiHoa_TiepMoc != 0;
											if (flag203)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_5 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_KIEM_DiHoa_TiepMoc;
											}
											bool flag204 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_KIEM_NoHai_CuongLan != 0;
											if (flag204)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_7 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_KIEM_NoHai_CuongLan;
											}
											bool flag205 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_KIEM_HoiLieu_ThanPhap != 0;
											if (flag205)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_8 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_KIEM_HoiLieu_ThanPhap;
											}
											bool flag206 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_KIEM_VoKien_BatToi != 0;
											if (flag206)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_9 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_KIEM_VoKien_BatToi;
											}
											bool flag207 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_KIEM_ThuaThang_TruyKich != 0;
											if (flag207)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_10 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_KIEM_ThuaThang_TruyKich;
											}
											bool flag208 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_KIEM_TrungQuan_NhatNo != 0;
											if (flag208)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_11 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_KIEM_TrungQuan_NhatNo;
											}
											break;
										}
										case 3:
										{
											bool flag209 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_THUONG_KimChung_TraoKhi != 0;
											if (flag209)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_0 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_THUONG_KimChung_TraoKhi;
											}
											bool flag210 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_THUONG_VanKhi_LieuThuong != 0;
											if (flag210)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_1 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_THUONG_VanKhi_LieuThuong;
											}
											bool flag211 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_THUONG_LienHoanPhiVu != 0;
											if (flag211)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_2 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_THUONG_LienHoanPhiVu;
											}
											bool flag212 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_THUONG_CuongPhong_VanPha != 0;
											if (flag212)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_3 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_THUONG_CuongPhong_VanPha;
											}
											bool flag213 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_THUONG_HoanhLuyenThaiBao != 0;
											if (flag213)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_4 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_THUONG_HoanhLuyenThaiBao;
											}
											bool flag214 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_THUONG_ChuyenThuViCong != 0;
											if (flag214)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_5 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_THUONG_ChuyenThuViCong;
											}
											bool flag215 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_THUONG_CuongThanHangThe != 0;
											if (flag215)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_7 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_THUONG_CuongThanHangThe;
											}
											bool flag216 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_THUONG_CanKhonNaDi != 0;
											if (flag216)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_8 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_THUONG_CanKhonNaDi;
											}
											bool flag217 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_THUONG_MatNhatCuongVu != 0;
											if (flag217)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_9 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_THUONG_MatNhatCuongVu;
											}
											bool flag218 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_THUONG_NoYChiHong != 0;
											if (flag218)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_10 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_THUONG_NoYChiHong;
											}
											bool flag219 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_THUONG_LinhGiapHoThan != 0;
											if (flag219)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_11 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_THUONG_LinhGiapHoThan;
											}
											break;
										}
										case 4:
										{
											bool flag220 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_CUNG_BachBoXuyenDuong != 0;
											if (flag220)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_0 = (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_CUNG_BachBoXuyenDuong;
											}
											bool flag221 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_CUNG_LiepUngChiNhan != 0;
											if (flag221)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_1 = (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_CUNG_LiepUngChiNhan;
											}
											bool flag222 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_CUNG_NgungThanTuKhi != 0;
											if (flag222)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_2 = (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_CUNG_NgungThanTuKhi;
											}
											bool flag223 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_CUNG_CuongPhong_VanPha != 0;
											if (flag223)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_3 = (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_CUNG_CuongPhong_VanPha;
											}
											bool flag224 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_CUNG_ChinhBanBoiNguyen != 0;
											if (flag224)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_4 = (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_CUNG_ChinhBanBoiNguyen;
											}
											bool flag225 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_CUNG_NhueLoiChiTien != 0;
											if (flag225)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_5 = (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_CUNG_NhueLoiChiTien;
											}
											bool flag226 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_CUNG_TamThanNgungTu != 0;
											if (flag226)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_7 = (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_CUNG_TamThanNgungTu;
											}
											bool flag227 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_CUNG_LuuTinhTamThi != 0;
											if (flag227)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_8 = (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_CUNG_LuuTinhTamThi;
											}
											bool flag228 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_CUNG_HoiLuuChanKhi != 0;
											if (flag228)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_9 = (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_CUNG_HoiLuuChanKhi;
											}
											bool flag229 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_CUNG_VoMinhAmThi != 0;
											if (flag229)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_10 = (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_CUNG_VoMinhAmThi;
											}
											bool flag230 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_CUNG_TriMenhTuyetSat != 0;
											if (flag230)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_11 = (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_CUNG_TriMenhTuyetSat;
											}
											break;
										}
										case 5:
										{
											bool flag231 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DAIPHU_VanKhiHanhTam != 0;
											if (flag231)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_0 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DAIPHU_VanKhiHanhTam;
											}
											bool flag232 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DAIPHU_ThaiCucTamPhap != 0;
											if (flag232)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_1 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DAIPHU_ThaiCucTamPhap;
											}
											bool flag233 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DAIPHU_TheHuyetBoiTang != 0;
											if (flag233)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_2 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DAIPHU_TheHuyetBoiTang;
											}
											bool flag234 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DAIPHU_TayTuyDichKinh != 0;
											if (flag234)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_3 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DAIPHU_TayTuyDichKinh;
											}
											bool flag235 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DAIPHU_DieuThuHoiXuan != 0;
											if (flag235)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_4 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DAIPHU_DieuThuHoiXuan;
											}
											bool flag236 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DAIPHU_TruongCongCongKich != 0;
											if (flag236)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_5 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DAIPHU_TruongCongCongKich;
											}
											bool flag237 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DAIPHU_ChanVu_TuyetKich != 0;
											if (flag237)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_7 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DAIPHU_ChanVu_TuyetKich;
											}
											bool flag238 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DAIPHU_HapTinhDaiPhap != 0;
											if (flag238)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_8 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DAIPHU_HapTinhDaiPhap;
											}
											bool flag239 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DAIPHU_CuongYHoThe != 0;
											if (flag239)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_9 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DAIPHU_CuongYHoThe;
											}
											bool flag240 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DAIPHU_VoTrungSinhHuu != 0;
											if (flag240)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_10 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DAIPHU_VoTrungSinhHuu;
											}
											bool flag241 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DAIPHU_CuuThienChanKhi != 0;
											if (flag241)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_11 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DAIPHU_CuuThienChanKhi;
											}
											break;
										}
										case 6:
										{
											bool flag242 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_NINJA__KinhKhaChiNo != 0;
											if (flag242)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_0 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_NINJA__KinhKhaChiNo;
											}
											bool flag243 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_NINJA__TamHoaTuDinh != 0;
											if (flag243)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_1 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_NINJA__TamHoaTuDinh;
											}
											bool flag244 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_NINJA__LienHoanPhiVu != 0;
											if (flag244)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_2 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_NINJA__LienHoanPhiVu;
											}
											bool flag245 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_NINJA__TamThanNgungTu != 0;
											if (flag245)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_3 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_NINJA__TamThanNgungTu;
											}
											bool flag246 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_NINJA__TriThuTuyetMenh != 0;
											if (flag246)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_4 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_NINJA__TriThuTuyetMenh;
											}
											bool flag247 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_NINJA__DiNoHoanNo != 0;
											if (flag247)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_6 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_NINJA__DiNoHoanNo;
											}
											bool flag248 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_NINJA__TienPhatCheNhan != 0;
											if (flag248)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_7 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_NINJA__TienPhatCheNhan;
											}
											bool flag249 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_NINJA__ThienChuVanThu != 0;
											if (flag249)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_8 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_NINJA__ThienChuVanThu;
											}
											bool flag250 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_NINJA__LienTieuDaiDa != 0;
											if (flag250)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_9 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_NINJA__LienTieuDaiDa;
											}
											bool flag251 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_NINJA__KiemNhanLoanVu != 0;
											if (flag251)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_10 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_NINJA__KiemNhanLoanVu;
											}
											bool flag252 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_NINJA__NhatChieuTanSat != 0;
											if (flag252)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_11 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_NINJA__NhatChieuTanSat;
											}
											break;
										}
										case 7:
										{
											bool flag253 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_CAMSU_ChienMaBonDang != 0;
											if (flag253)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_0 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_CAMSU_ChienMaBonDang;
											}
											bool flag254 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_CAMSU_ThuGiangDaBac != 0;
											if (flag254)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_1 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_CAMSU_ThuGiangDaBac;
											}
											bool flag255 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_CAMSU_ThanhTamPhoThien != 0;
											if (flag255)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_2 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_CAMSU_ThanhTamPhoThien;
											}
											bool flag256 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_CAMSU_DuongQuanTamDiep != 0;
											if (flag256)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_3 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_CAMSU_DuongQuanTamDiep;
											}
											bool flag257 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_CAMSU_HanCungThuNguyet != 0;
											if (flag257)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_4 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_CAMSU_HanCungThuNguyet;
											}
											bool flag258 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_CAMSU_CaoSonLuuThuy != 0;
											if (flag258)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_5 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_CAMSU_CaoSonLuuThuy;
											}
											bool flag259 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_CAMSU_NhacDuongTamTuy != 0;
											if (flag259)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_7 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_CAMSU_NhacDuongTamTuy;
											}
											bool flag260 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_CAMSU_MaiHoaTamLong != 0;
											if (flag260)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_8 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_CAMSU_MaiHoaTamLong;
											}
											bool flag261 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_CAMSU_LoanPhuongHoaMinh != 0;
											if (flag261)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_9 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_CAMSU_LoanPhuongHoaMinh;
											}
											bool flag262 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_CAMSU_DuongMinhXuanHieu != 0;
											if (flag262)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_10 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_CAMSU_DuongMinhXuanHieu;
											}
											bool flag263 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_CAMSU_TieuTuongVuDa != 0;
											if (flag263)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_11 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_CAMSU_TieuTuongVuDa;
											}
											break;
										}
										case 8:
										{
											bool flag264 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_HanBaoQuan_LucPhachHoaSon != 0;
											if (flag264)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_0 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_HanBaoQuan_LucPhachHoaSon;
											}
											bool flag265 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_HanBaoQuan_NhiepHonNhatKich != 0;
											if (flag265)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_1 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_HanBaoQuan_NhiepHonNhatKich;
											}
											bool flag266 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_HanBaoQuan_ThienMaCuongHuyet != 0;
											if (flag266)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_2 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_HanBaoQuan_ThienMaCuongHuyet;
											}
											bool flag267 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_HanBaoQuan_BachBien_ThanHanh != 0;
											if (flag267)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_3 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_HanBaoQuan_BachBien_ThanHanh;
											}
											bool flag268 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_HanBaoQuan_CuongPhong_VanPha != 0;
											if (flag268)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_4 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_HanBaoQuan_CuongPhong_VanPha;
											}
											bool flag269 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_HanBaoQuan_TruyCotHapNguyen != 0;
											if (flag269)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_6 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_HanBaoQuan_TruyCotHapNguyen;
											}
											bool flag270 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_HanBaoQuan_BaKhi_PhaGiap != 0;
											if (flag270)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_7 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_HanBaoQuan_BaKhi_PhaGiap;
											}
											bool flag271 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_HanBaoQuan_ChanVu_TuyetKich != 0;
											if (flag271)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_8 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_HanBaoQuan_ChanVu_TuyetKich;
											}
											bool flag272 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_HanBaoQuan_HoaLongVanDinh != 0;
											if (flag272)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_9 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_HanBaoQuan_HoaLongVanDinh;
											}
											bool flag273 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_HanBaoQuan_LuuQuang_LoanVu != 0;
											if (flag273)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_10 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_HanBaoQuan_LuuQuang_LoanVu;
											}
											bool flag274 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_HanBaoQuan_AmAnh_TuyetSat != 0;
											if (flag274)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_11 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_HanBaoQuan_AmAnh_TuyetSat;
											}
											break;
										}
										case 9:
										{
											bool flag275 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DamHoaLien_TruongHong_QuanNhat != 0;
											if (flag275)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_0 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DamHoaLien_TruongHong_QuanNhat;
											}
											bool flag276 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DamHoaLien_BachBien_ThanHanh != 0;
											if (flag276)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_1 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DamHoaLien_BachBien_ThanHanh;
											}
											bool flag277 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DamHoaLien_New_LienHoanPhiVu != 0;
											if (flag277)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_2 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DamHoaLien_New_LienHoanPhiVu;
											}
											bool flag278 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DamHoaLien_ChieuThucTanPhap != 0;
											if (flag278)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_3 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DamHoaLien_ChieuThucTanPhap;
											}
											bool flag279 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_HanBaoQuan_CuongPhong_VanPha != 0;
											if (flag279)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_4 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_HanBaoQuan_CuongPhong_VanPha;
											}
											bool flag280 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DamHoaLien_HoThan_CuongKhi != 0;
											if (flag280)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_6 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DamHoaLien_HoThan_CuongKhi;
											}
											bool flag281 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DamHoaLien_DiHoa_TiepMoc != 0;
											if (flag281)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_7 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DamHoaLien_DiHoa_TiepMoc;
											}
											bool flag282 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DamHoaLien_TungHoanhVoSong != 0;
											if (flag282)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_8 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DamHoaLien_TungHoanhVoSong;
											}
											bool flag283 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DamHoaLien_HoiLieu_ThanPhap != 0;
											if (flag283)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_9 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DamHoaLien_HoiLieu_ThanPhap;
											}
											bool flag284 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DamHoaLien_NoHai_CuongLan != 0;
											if (flag284)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_10 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DamHoaLien_NoHai_CuongLan;
											}
											bool flag285 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DamHoaLien_TrungQuan_NhatNo != 0;
											if (flag285)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_11 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DamHoaLien_TrungQuan_NhatNo;
											}
											break;
										}
										case 10:
										{
											bool flag286 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_QuyenSu_NoHaoNhatThanh != 0;
											if (flag286)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_0 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_QuyenSu_NoHaoNhatThanh;
											}
											bool flag287 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_QuyenSu_VanKhiLieuThuong != 0;
											if (flag287)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_1 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_QuyenSu_VanKhiLieuThuong;
											}
											bool flag288 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_QuyenSu_NgungThanTuKhi != 0;
											if (flag288)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_2 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_QuyenSu_NgungThanTuKhi;
											}
											bool flag289 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_QuyenSu_CuongPhongVanPha != 0;
											if (flag289)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_3 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_QuyenSu_CuongPhongVanPha;
											}
											bool flag290 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_QuyenSu_LinhGiapHoThan != 0;
											if (flag290)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_4 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_QuyenSu_LinhGiapHoThan;
											}
											bool flag291 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_QuyenSu_MaPhuViCham != 0;
											if (flag291)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_6 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_QuyenSu_MaPhuViCham;
											}
											bool flag292 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_QuyenSu_VatNgaNhatThe != 0;
											if (flag292)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_7 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_QuyenSu_VatNgaNhatThe;
											}
											bool flag293 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_QuyenSu_KimCuongBatHoai != 0;
											if (flag293)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_8 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_QuyenSu_KimCuongBatHoai;
											}
											bool flag294 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_QuyenSu_QuyPhongDienBich != 0;
											if (flag294)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_9 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_QuyenSu_QuyPhongDienBich;
											}
											bool flag295 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_QuyenSu_NoTamXuatKich != 0;
											if (flag295)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_10 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_QuyenSu_NoTamXuatKich;
											}
											bool flag296 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_QuyenSu_ThienHaCuongPhong != 0;
											if (flag296)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_11 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_QuyenSu_ThienHaCuongPhong;
											}
											break;
										}
										case 11:
										{
											bool flag297 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DieuYen_KichHoatCuongLuc != 0;
											if (flag297)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_0 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DieuYen_KichHoatCuongLuc;
											}
											bool flag298 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DieuYen_HapThuChuongLuc != 0;
											if (flag298)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_1 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DieuYen_HapThuChuongLuc;
											}
											bool flag299 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DieuYen_BachBienThanHanh != 0;
											if (flag299)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_2 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DieuYen_BachBienThanHanh;
											}
											bool flag300 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DieuYen_HuyenVuThanCong != 0;
											if (flag300)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_3 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DieuYen_HuyenVuThanCong;
											}
											bool flag301 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DieuYen_HuyenVuChiDiem != 0;
											if (flag301)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_4 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DieuYen_HuyenVuChiDiem;
											}
											bool flag302 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DieuYen_HuyenVuCuongKich != 0;
											if (flag302)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_6 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DieuYen_HuyenVuCuongKich;
											}
											bool flag303 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DieuYen_HuyenVuNguyHoa != 0;
											if (flag303)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_7 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DieuYen_HuyenVuNguyHoa;
											}
											bool flag304 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DieuYen_HoThanKhoiNguyen != 0;
											if (flag304)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_8 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DieuYen_HoThanKhoiNguyen;
											}
											bool flag305 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DieuYen_TatDoThichHoaThan != 0;
											if (flag305)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_9 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DieuYen_TatDoThichHoaThan;
											}
											bool flag306 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DieuYen_NoKhiXungThien != 0;
											if (flag306)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_10 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DieuYen_NoKhiXungThien;
											}
											bool flag307 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DieuYen_HapHuyetTienCong != 0;
											if (flag307)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_11 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_DieuYen_HapHuyetTienCong;
											}
											break;
										}
										case 12:
										{
											bool flag308 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_TuHao_KimChungCanhKhi != 0;
											if (flag308)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_0 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_TuHao_KimChungCanhKhi;
											}
											bool flag309 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_TuHao_VanKhiLieuThuong != 0;
											if (flag309)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_1 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_TuHao_VanKhiLieuThuong;
											}
											bool flag310 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_TuHao_LienHoanPhiVu != 0;
											if (flag310)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_2 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_TuHao_LienHoanPhiVu;
											}
											bool flag311 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_TuHao_ChanhBanBoiNguyen != 0;
											if (flag311)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_3 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_TuHao_ChanhBanBoiNguyen;
											}
											bool flag312 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_TuHao_CuongPhongVanPha != 0;
											if (flag312)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_4 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_TuHao_CuongPhongVanPha;
											}
											bool flag313 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_TuHao_ChanVuTuyetKich != 0;
											if (flag313)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_6 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_TuHao_ChanVuTuyetKich;
											}
											bool flag314 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_TuHao_DiTinhVanThien != 0;
											if (flag314)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_7 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_TuHao_DiTinhVanThien;
											}
											bool flag315 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_TuHao_PhatNhietKhiDan != 0;
											if (flag315)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_8 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_TuHao_PhatNhietKhiDan;
											}
											bool flag316 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_TuHao_DiCongViThu != 0;
											if (flag316)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_9 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_TuHao_DiCongViThu;
											}
											bool flag317 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_TuHao_NhatDiemKichPha != 0;
											if (flag317)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_10 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_TuHao_NhatDiemKichPha;
											}
											bool flag318 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_TuHao_ToiCuongHongDiem != 0;
											if (flag318)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_11 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_TuHao_ToiCuongHongDiem;
											}
											break;
										}
										case 13:
										{
											bool flag319 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_ThanNu_VanKhiHanhTam != 0;
											if (flag319)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_0 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_ThanNu_VanKhiHanhTam;
											}
											bool flag320 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_ThanNu_ThaiCucTamPhap != 0;
											if (flag320)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_1 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_ThanNu_ThaiCucTamPhap;
											}
											bool flag321 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_ThanNu_ThanLucKichPhat != 0;
											if (flag321)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_2 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_ThanNu_ThanLucKichPhat;
											}
											bool flag322 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_ThanNu_SatTinhNghiaKhi != 0;
											if (flag322)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_3 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_ThanNu_SatTinhNghiaKhi;
											}
											bool flag323 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_ThanNu_TayTuyDichCan != 0;
											if (flag323)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_4 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_ThanNu_TayTuyDichCan;
											}
											bool flag324 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_ThanNu_HacHoaManKhai != 0;
											if (flag324)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_6 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_ThanNu_HacHoaManKhai;
											}
											bool flag325 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_ThanNu_DieuThuHoiXuan != 0;
											if (flag325)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_7 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_ThanNu_DieuThuHoiXuan;
											}
											bool flag326 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_ThanNu_TruongCongKichLuc != 0;
											if (flag326)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_8 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_ThanNu_TruongCongKichLuc;
											}
											bool flag327 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_ThanNu_HacHoaTapTrung != 0;
											if (flag327)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_9 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_ThanNu_HacHoaTapTrung;
											}
											bool flag328 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_ThanNu_ChanVuTuyetKich != 0;
											if (flag328)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_10 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_ThanNu_ChanVuTuyetKich;
											}
											bool flag329 = this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_ThanNu_VanDocBatXam != 0;
											if (flag329)
											{
												this.FLD_TrangBi_ThemVao_KhiCong_11 += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_ThanNu_VanDocBatXam;
											}
											break;
										}
										}
										bool flag330 = this.Player_Job_leve >= 6;
										if (flag330)
										{
											foreach (X_Thang_Thien_Khi_Cong_Loai x_Thang_Thien_Khi_Cong_Loai in this.ThangThienKhiCong.Values)
											{
												bool flag331 = x_Thang_Thien_Khi_Cong_Loai.KhiCong_SoLuong > 0;
												if (flag331)
												{
													int khiCongID = x_Thang_Thien_Khi_Cong_Loai.KhiCongID;
													bool flag332 = khiCongID <= 170;
													if (flag332)
													{
														bool flag333 = khiCongID <= 33;
														if (flag333)
														{
															bool flag334 = khiCongID != 13;
															if (flag334)
															{
																bool flag335 = khiCongID != 25;
																if (flag335)
																{
																	bool flag336 = khiCongID == 33;
																	if (flag336)
																	{
																		this.FLD_TrangBi_ThemVao_ThangThien_3NoYChiHoa += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_ThangThien_3_NoYChiHoa;
																	}
																}
																else
																{
																	this.FLD_TrangBi_ThemVao_ThangThien_1HoThan_CuongKhi += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_ThangThien_1_HoThan_CuongKhi;
																}
															}
															else
															{
																this.FLD_TrangBi_ThemVao_ThangThien_3HoaLong_ChiHoa += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_ThangThien_3_HoaLong_ChiHoa;
															}
														}
														else
														{
															bool flag337 = khiCongID != 58;
															if (flag337)
															{
																bool flag338 = khiCongID != 150;
																if (flag338)
																{
																	bool flag339 = khiCongID == 170;
																	if (flag339)
																	{
																		this.FLD_TrangBi_ThemVao_ThangThien_3VoTinhDaKich += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_ThangThien_3_VoTinhDaKich;
																	}
																}
																else
																{
																	this.FLD_TrangBi_ThemVao_ThangThien_2VanVatHoiXuan += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_ThangThien_2_VanVatHoiXuan;
																}
															}
															else
															{
																this.FLD_TrangBi_ThemVao_ThangThien_1HoThanKhiGiap += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_ThangThien_1_HoThanKhiGiap;
															}
														}
													}
													else
													{
														bool flag340 = khiCongID <= 354;
														if (flag340)
														{
															switch (khiCongID)
															{
															case 310:
																this.FLD_TrangBi_ThemVao_ThangThien_1DonXuatNghichCanh += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_ThangThien_1_DonXuatNghichCanh;
																continue;
															case 311:
																this.FLD_TrangBi_ThemVao_ThangThien_2CungDoMatLo += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_ThangThien_2_CungDoMatLo;
																continue;
															case 312:
															case 315:
															case 316:
															case 317:
															case 318:
															case 319:
															case 320:
																continue;
															case 313:
															case 323:
																goto IL_6D09;
															case 314:
															case 324:
																break;
															case 321:
																this.FLD_TrangBi_ThemVao_ThangThien_2ThienDiaDongTho += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_ThangThien_2_ThienDiaDongTho;
																continue;
															case 322:
																this.FLD_TrangBi_ThemVao_ThangThien_3HoaPhuongLamTrieu += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_ThangThien_3_HoaPhuongLamTrieu;
																continue;
															default:
																switch (khiCongID)
																{
																case 330:
																	this.FLD_TrangBi_ThemVao_ThangThien_1PhaGiapThuHon += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_ThangThien_1_PhaGiapThuHon;
																	continue;
																case 331:
																	this.FLD_TrangBi_ThemVao_ThangThien_2DiThoiViTien += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_ThangThien_2_DiThoiViTien;
																	continue;
																case 332:
																case 335:
																case 336:
																case 337:
																case 338:
																case 339:
																	continue;
																case 333:
																	goto IL_6D09;
																case 334:
																	break;
																case 340:
																	this.FLD_TrangBi_ThemVao_ThangThien_1TuyetAnhXaHon += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_ThangThien_1_TuyetAnhXaHon;
																	continue;
																case 341:
																	this.FLD_TrangBi_ThemVao_ThangThien_2ThienQuanApDa += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_ThangThien_2_ThienQuanApDa;
																	continue;
																case 342:
																	this.FLD_TrangBi_ThemVao_ThangThien_3ThienNgoaiTamThi += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_ThangThien_3_ThienNgoaiTamThi;
																	continue;
																case 343:
																	goto IL_6CC9;
																case 344:
																	goto IL_6CE9;
																default:
																	switch (khiCongID)
																	{
																	case 352:
																		this.FLD_TrangBi_ThemVao_ThangThien_3MinhKinhChiThuy += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_ThangThien_3_MinhKinhChiThuy;
																		continue;
																	case 353:
																		goto IL_6CC9;
																	case 354:
																		this.FLD_TrangBi_ThemVao_ThangThien_4VongMaiThiemHoa += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_ThangThien_4_VongMaiThiemHoa;
																		continue;
																	default:
																		continue;
																	}
																	break;
																}
																break;
															}
														}
														else
														{
															bool flag341 = khiCongID > 565;
															if (flag341)
															{
																switch (khiCongID)
																{
																case 600:
																	this.FLD_TrangBi_ThemVao_ThangThien_1HanhPhongLongVu += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_ThangThien_1_HanhPhongLongVu;
																	continue;
																case 601:
																	this.FLD_TrangBi_ThemVao_ThangThien_2ThienMaHoThe += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_ThangThien_2_ThienMaHoThe;
																	continue;
																case 602:
																	this.FLD_TrangBi_ThemVao_ThangThien_3NoiTucHanhTam += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_ThangThien_3_NoiTucHanhTam;
																	continue;
																case 603:
																	break;
																case 604:
																	goto IL_6954;
																default:
																	switch (khiCongID)
																	{
																	case 700:
																		this.FLD_TrangBi_ThemVao_ThangThien_3DiNhuKhacCuong += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_ThangThien_3_DiNhuKhacCuong;
																		continue;
																	case 701:
																		break;
																	case 702:
																		goto IL_6954;
																	default:
																		continue;
																	}
																	break;
																}
																this.FLD_TrangBi_ThemVao_ThangThien_4TruongHongQuanThien += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_ThangThien_4_TruongHongQuanThien;
																continue;
																IL_6954:
																this.FLD_TrangBi_ThemVao_ThangThien_4AiHongBienDa += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_ThangThien_4_AiHongBienDa;
																continue;
															}
															switch (khiCongID)
															{
															case 370:
																this.FLD_TrangBi_ThemVao_ThangThien_1DaMaTrienThan += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_ThangThien_1_DaMaTrienThan;
																continue;
															case 371:
																this.FLD_TrangBi_ThemVao_ThangThien_2ThuanThuyThoiChu += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_ThangThien_2_ThuanThuyThoiChu;
																continue;
															case 372:
															case 375:
															case 376:
															case 377:
															case 378:
															case 379:
															case 388:
															case 389:
																continue;
															case 373:
																goto IL_6CC9;
															case 374:
																goto IL_6CE9;
															case 380:
																this.FLD_TrangBi_ThemVao_ThangThien_1LucPhachHoaSon += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_ThangThien_1_LucPhachHoaSon;
																continue;
															case 381:
																this.FLD_TrangBi_ThemVao_ThangThien_1TruongHong_QuanNhat += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_ThangThien_1_TruongHong_QuanNhat;
																continue;
															case 382:
																this.FLD_TrangBi_ThemVao_ThangThien_1KimChungCuongKhi += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_ThangThien_1_KimChungCuongKhi;
																continue;
															case 383:
																this.FLD_TrangBi_ThemVao_ThangThien_1VanKhiHanhTam += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_ThangThien_1_VanKhiHanhTam;
																continue;
															case 384:
																this.FLD_TrangBi_ThemVao_ThangThien_1ChinhBanBoiNguyen += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_ThangThien_1_ChinhBanBoiNguyen;
																continue;
															case 385:
																this.FLD_TrangBi_ThemVao_ThangThien_1VanKhi_LieuThuong += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_ThangThien_1_VanKhi_LieuThuong;
																continue;
															case 386:
																this.FLD_TrangBi_ThemVao_ThangThien_1BachBien_ThanHanh += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_ThangThien_1_BachBien_ThanHanh;
																continue;
															case 387:
																this.FLD_TrangBi_ThemVao_ThangThien_1CuongPhongThienY += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_ThangThien_1_CuongPhongThienY;
																continue;
															case 390:
																this.FLD_TrangBi_ThemVao_ThangThien_1PhiHoaDiemThuy += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_ThangThien_1_PhiHoaDiemThuy;
																continue;
															case 391:
																this.FLD_TrangBi_ThemVao_ThangThien_2TamDamAnhNguyet += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_ThangThien_2_TamDamAnhNguyet;
																continue;
															case 392:
																this.FLD_TrangBi_ThemVao_ThangThien_3TuDaThuCa += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_ThangThien_3_TuDaThuCa;
																continue;
															case 393:
																goto IL_6D09;
															case 394:
																this.FLD_TrangBi_ThemVao_ThangThien_4HuyenTiChanMach += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_ThangThien_4_HuyenTiChanMach;
																continue;
															default:
																switch (khiCongID)
																{
																case 561:
																	this.FLD_TrangBi_ThemVao_ThangThien_1DoatMenhLienHoan += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_ThangThien_DoatMenhLienHoan;
																	continue;
																case 562:
																	this.FLD_TrangBi_ThemVao_ThangThien_1DienQuangThachHoa += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_ThangThien_DienQuangThachHoa;
																	continue;
																case 563:
																	this.FLD_TrangBi_ThemVao_ThangThien_1TinhIchCauTinh += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_ThangThien_TinhIchCauTinh;
																	continue;
																case 564:
																	goto IL_6D09;
																case 565:
																	break;
																default:
																	continue;
																}
																break;
															}
														}
														this.FLD_TrangBi_ThemVao_ThangThien_4DocXaXuatDong += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_ThangThien_4_DocXaXuatDong;
														continue;
														IL_6CC9:
														this.FLD_TrangBi_ThemVao_ThangThien_4ManNguyetCuongPhong += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_ThangThien_4_ManNguyetCuongPhong;
														continue;
														IL_6CE9:
														this.FLD_TrangBi_ThemVao_ThangThien_4LietNhatViemViem += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_ThangThien_4_LietNhatViemViem;
														continue;
														IL_6D09:
														this.FLD_TrangBi_ThemVao_ThangThien_4HongNguyetCuongPhong += (double)this.Item_Wear[k].VatPham_ThuocTinh_ThemVao_ThangThien_4_HongNguyetCuongPhong;
													}
												}
											}
										}
										break;
									}
									}
								}
							}
						}
					}
					IL_6D56:
					num4 = k;
				}
				bool flag342 = num == 3;
				if (flag342)
				{
					this.FLD_TrangBi_ThemVao_HP += 80;
					this.FLD_TrangBi_ThemVao_CongKich += 10;
					this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.09;
				}
				bool flag343 = num2 >= 2;
				if (flag343)
				{
					switch (this.Player_Job)
					{
					case 1:
						switch (num2)
						{
						case 2:
							this.FLD_TrangBi_ThemVao_PhongNgu += 20;
							break;
						case 3:
							this.FLD_TrangBi_ThemVao_PhongNgu += 20;
							this.FLD_TrangBi_ThemVao_KhiCong_0 += 2.0;
							break;
						case 4:
							this.FLD_TrangBi_ThemVao_PhongNgu += 20;
							this.FLD_TrangBi_ThemVao_KhiCong_0 += 2.0;
							num4 = this.FLD_TrangBi_ThemVao_KhiCong + 1;
							this.FLD_TrangBi_ThemVao_KhiCong = num4;
							break;
						case 5:
							this.FLD_TrangBi_ThemVao_PhongNgu += 20;
							this.FLD_TrangBi_ThemVao_KhiCong_0 += 2.0;
							num4 = this.FLD_TrangBi_ThemVao_KhiCong + 1;
							this.FLD_TrangBi_ThemVao_KhiCong = num4;
							this.FLD_TrangBi_ThemVao_KhiCong_8 += 2.0;
							break;
						}
						break;
					case 2:
						switch (num2)
						{
						case 2:
							this.FLD_TrangBi_ThemVao_PhongNgu += 10;
							this.FLD_TrangBi_ThemVao_NeTranh += 20;
							break;
						case 3:
							this.FLD_TrangBi_ThemVao_PhongNgu += 10;
							this.FLD_TrangBi_ThemVao_NeTranh += 20;
							this.FLD_TrangBi_ThemVao_KhiCong_0 += 2.0;
							break;
						case 4:
							this.FLD_TrangBi_ThemVao_PhongNgu += 10;
							this.FLD_TrangBi_ThemVao_NeTranh += 20;
							this.FLD_TrangBi_ThemVao_KhiCong_0 += 2.0;
							num4 = this.FLD_TrangBi_ThemVao_KhiCong + 1;
							this.FLD_TrangBi_ThemVao_KhiCong = num4;
							break;
						case 5:
							this.FLD_TrangBi_ThemVao_PhongNgu += 10;
							this.FLD_TrangBi_ThemVao_NeTranh += 20;
							this.FLD_TrangBi_ThemVao_KhiCong_0 += 2.0;
							num4 = this.FLD_TrangBi_ThemVao_KhiCong + 1;
							this.FLD_TrangBi_ThemVao_KhiCong = num4;
							this.FLD_TrangBi_ThemVao_KhiCong_6 += 2.0;
							break;
						}
						break;
					case 3:
						switch (num2)
						{
						case 2:
							this.FLD_TrangBi_ThemVao_CongKich += 10;
							this.FLD_TrangBi_ThemVao_PhongNgu += 20;
							break;
						case 3:
							this.FLD_TrangBi_ThemVao_CongKich += 10;
							this.FLD_TrangBi_ThemVao_PhongNgu += 20;
							this.FLD_TrangBi_ThemVao_KhiCong_0 += 2.0;
							break;
						case 4:
							this.FLD_TrangBi_ThemVao_CongKich += 10;
							this.FLD_TrangBi_ThemVao_PhongNgu += 20;
							this.FLD_TrangBi_ThemVao_KhiCong_0 += 2.0;
							num4 = this.FLD_TrangBi_ThemVao_KhiCong + 1;
							this.FLD_TrangBi_ThemVao_KhiCong = num4;
							break;
						case 5:
							this.FLD_TrangBi_ThemVao_CongKich += 10;
							this.FLD_TrangBi_ThemVao_PhongNgu += 20;
							this.FLD_TrangBi_ThemVao_KhiCong_0 += 2.0;
							num4 = this.FLD_TrangBi_ThemVao_KhiCong + 1;
							this.FLD_TrangBi_ThemVao_KhiCong = num4;
							this.FLD_TrangBi_ThemVao_KhiCong_6 += 2.0;
							break;
						}
						break;
					case 4:
						switch (num2)
						{
						case 2:
							this.FLD_TrangBi_ThemVao_PhongNgu += 10;
							this.FLD_TrangBi_ThemVao_TrungDich += 20;
							break;
						case 3:
							this.FLD_TrangBi_ThemVao_PhongNgu += 10;
							this.FLD_TrangBi_ThemVao_TrungDich += 20;
							this.FLD_TrangBi_ThemVao_KhiCong_0 += 2.0;
							break;
						case 4:
							this.FLD_TrangBi_ThemVao_PhongNgu += 10;
							this.FLD_TrangBi_ThemVao_TrungDich += 20;
							this.FLD_TrangBi_ThemVao_KhiCong_0 += 2.0;
							num4 = this.FLD_TrangBi_ThemVao_KhiCong + 1;
							this.FLD_TrangBi_ThemVao_KhiCong = num4;
							break;
						case 5:
							this.FLD_TrangBi_ThemVao_PhongNgu += 10;
							this.FLD_TrangBi_ThemVao_TrungDich += 20;
							this.FLD_TrangBi_ThemVao_KhiCong_0 += 2.0;
							num4 = this.FLD_TrangBi_ThemVao_KhiCong + 1;
							this.FLD_TrangBi_ThemVao_KhiCong = num4;
							this.FLD_TrangBi_ThemVao_KhiCong_5 += 2.0;
							break;
						}
						break;
					case 5:
						switch (num2)
						{
						case 2:
							this.FLD_TrangBi_ThemVao_HP += 100;
							this.FLD_TrangBi_ThemVao_PhongNgu += 10;
							break;
						case 3:
							this.FLD_TrangBi_ThemVao_HP += 100;
							this.FLD_TrangBi_ThemVao_PhongNgu += 10;
							this.FLD_TrangBi_ThemVao_KhiCong_2 += 2.0;
							break;
						case 4:
							this.FLD_TrangBi_ThemVao_HP += 100;
							this.FLD_TrangBi_ThemVao_PhongNgu += 10;
							this.FLD_TrangBi_ThemVao_KhiCong_2 += 2.0;
							num4 = this.FLD_TrangBi_ThemVao_KhiCong + 1;
							this.FLD_TrangBi_ThemVao_KhiCong = num4;
							break;
						case 5:
							this.FLD_TrangBi_ThemVao_HP += 100;
							this.FLD_TrangBi_ThemVao_PhongNgu += 10;
							this.FLD_TrangBi_ThemVao_KhiCong_2 += 2.0;
							num4 = this.FLD_TrangBi_ThemVao_KhiCong + 1;
							this.FLD_TrangBi_ThemVao_KhiCong = num4;
							break;
						}
						break;
					case 6:
						switch (num2)
						{
						case 2:
							this.FLD_TrangBi_ThemVao_CongKich += 10;
							this.FLD_TrangBi_ThemVao_NeTranh += 20;
							break;
						case 3:
							this.FLD_TrangBi_ThemVao_CongKich += 10;
							this.FLD_TrangBi_ThemVao_NeTranh += 20;
							this.FLD_TrangBi_ThemVao_KhiCong_0 += 2.0;
							break;
						case 4:
							this.FLD_TrangBi_ThemVao_CongKich += 10;
							this.FLD_TrangBi_ThemVao_NeTranh += 20;
							this.FLD_TrangBi_ThemVao_KhiCong_0 += 2.0;
							num4 = this.FLD_TrangBi_ThemVao_KhiCong + 1;
							this.FLD_TrangBi_ThemVao_KhiCong = num4;
							break;
						case 5:
							this.FLD_TrangBi_ThemVao_CongKich += 10;
							this.FLD_TrangBi_ThemVao_NeTranh += 20;
							this.FLD_TrangBi_ThemVao_KhiCong_0 += 2.0;
							num4 = this.FLD_TrangBi_ThemVao_KhiCong + 1;
							this.FLD_TrangBi_ThemVao_KhiCong = num4;
							this.FLD_TrangBi_ThemVao_KhiCong_8 += 2.0;
							break;
						}
						break;
					case 7:
						switch (num2)
						{
						case 2:
							this.FLD_TrangBi_ThemVao_CongKich += 10;
							this.FLD_TrangBi_ThemVao_MP += 200;
							break;
						case 3:
							this.FLD_TrangBi_ThemVao_CongKich += 10;
							this.FLD_TrangBi_ThemVao_MP += 200;
							this.FLD_TrangBi_ThemVao_KhiCong_6 += 2.0;
							break;
						case 4:
							this.FLD_TrangBi_ThemVao_CongKich += 10;
							this.FLD_TrangBi_ThemVao_MP += 200;
							this.FLD_TrangBi_ThemVao_KhiCong_6 += 2.0;
							num4 = this.FLD_TrangBi_ThemVao_KhiCong + 1;
							this.FLD_TrangBi_ThemVao_KhiCong = num4;
							break;
						case 5:
							this.FLD_TrangBi_ThemVao_CongKich += 10;
							this.FLD_TrangBi_ThemVao_MP += 200;
							this.FLD_TrangBi_ThemVao_KhiCong_6 += 2.0;
							num4 = this.FLD_TrangBi_ThemVao_KhiCong + 1;
							this.FLD_TrangBi_ThemVao_KhiCong = num4;
							this.FLD_TrangBi_ThemVao_KhiCong_8 += 2.0;
							break;
						}
						break;
					case 8:
						switch (num2)
						{
						case 2:
							this.FLD_TrangBi_ThemVao_PhongNgu += 20;
							break;
						case 3:
							this.FLD_TrangBi_ThemVao_PhongNgu += 20;
							this.FLD_TrangBi_ThemVao_KhiCong_0 += 2.0;
							break;
						case 4:
							this.FLD_TrangBi_ThemVao_PhongNgu += 20;
							this.FLD_TrangBi_ThemVao_KhiCong_0 += 2.0;
							num4 = this.FLD_TrangBi_ThemVao_KhiCong + 1;
							this.FLD_TrangBi_ThemVao_KhiCong = num4;
							break;
						case 5:
							this.FLD_TrangBi_ThemVao_PhongNgu += 20;
							this.FLD_TrangBi_ThemVao_KhiCong_0 += 2.0;
							num4 = this.FLD_TrangBi_ThemVao_KhiCong + 1;
							this.FLD_TrangBi_ThemVao_KhiCong = num4;
							this.FLD_TrangBi_ThemVao_KhiCong_10 += 2.0;
							break;
						}
						break;
					case 9:
						switch (num2)
						{
						case 2:
							this.FLD_TrangBi_ThemVao_PhongNgu += 10;
							this.FLD_TrangBi_ThemVao_NeTranh += 20;
							break;
						case 3:
							this.FLD_TrangBi_ThemVao_PhongNgu += 10;
							this.FLD_TrangBi_ThemVao_NeTranh += 20;
							this.FLD_TrangBi_ThemVao_KhiCong_0 += 2.0;
							break;
						case 4:
							this.FLD_TrangBi_ThemVao_PhongNgu += 10;
							this.FLD_TrangBi_ThemVao_NeTranh += 20;
							this.FLD_TrangBi_ThemVao_KhiCong_0 += 2.0;
							num4 = this.FLD_TrangBi_ThemVao_KhiCong + 1;
							this.FLD_TrangBi_ThemVao_KhiCong = num4;
							break;
						case 5:
							this.FLD_TrangBi_ThemVao_PhongNgu += 10;
							this.FLD_TrangBi_ThemVao_NeTranh += 20;
							this.FLD_TrangBi_ThemVao_KhiCong_0 += 2.0;
							num4 = this.FLD_TrangBi_ThemVao_KhiCong + 1;
							this.FLD_TrangBi_ThemVao_KhiCong = num4;
							this.FLD_TrangBi_ThemVao_KhiCong_9 += 2.0;
							break;
						}
						break;
					}
				}
				bool flag344 = num3 >= 2;
				if (flag344)
				{
					switch (this.Player_Job)
					{
					case 1:
						switch (num3)
						{
						case 4:
							this.FLD_TrangBi_ThemVao_PhongNgu += 40;
							this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
							break;
						case 5:
							this.FLD_TrangBi_ThemVao_PhongNgu += 40;
							this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
							this.FLD_TrangBi_ThemVao_HP += 500;
							break;
						case 6:
							this.FLD_TrangBi_ThemVao_PhongNgu += 40;
							this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
							this.FLD_TrangBi_ThemVao_HP += 500;
							this.FLD_TrangBi_ThemVao_CongKich += 50;
							break;
						}
						break;
					case 2:
					case 3:
						switch (num3)
						{
						case 4:
							this.FLD_TrangBi_ThemVao_PhongNgu += 40;
							this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
							break;
						case 5:
							this.FLD_TrangBi_ThemVao_PhongNgu += 40;
							this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
							this.FLD_TrangBi_ThemVao_HP += 500;
							break;
						case 6:
							this.FLD_TrangBi_ThemVao_PhongNgu += 90;
							this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
							this.FLD_TrangBi_ThemVao_HP += 500;
							break;
						}
						break;
					case 4:
						switch (num3)
						{
						case 4:
							this.FLD_TrangBi_ThemVao_PhongNgu += 40;
							this.FLD_TrangBi_ThemVao_CongKich += 10;
							break;
						case 5:
							this.FLD_TrangBi_ThemVao_PhongNgu += 40;
							this.FLD_TrangBi_ThemVao_CongKich += 10;
							this.FLD_TrangBi_ThemVao_HP += 500;
							break;
						case 6:
							this.FLD_TrangBi_ThemVao_PhongNgu += 40;
							this.FLD_TrangBi_ThemVao_CongKich += 10;
							this.FLD_TrangBi_ThemVao_HP += 500;
							this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.2;
							break;
						}
						break;
					case 5:
						switch (num3)
						{
						case 4:
							this.FLD_TrangBi_ThemVao_PhongNgu += 40;
							this.FLD_TrangBi_ThemVao_CongKich += 10;
							break;
						case 5:
							this.FLD_TrangBi_ThemVao_PhongNgu += 40;
							this.FLD_TrangBi_ThemVao_CongKich += 10;
							this.FLD_TrangBi_ThemVao_HP += 500;
							this.FLD_TrangBi_ThemVao_MP += 1000;
							break;
						case 6:
							this.FLD_TrangBi_ThemVao_PhongNgu += 40;
							this.FLD_TrangBi_ThemVao_HP += 500;
							this.FLD_TrangBi_ThemVao_MP += 1000;
							this.FLD_TrangBi_ThemVao_CongKich += 60;
							break;
						}
						break;
					case 6:
						switch (num3)
						{
						case 4:
							this.FLD_TrangBi_ThemVao_PhongNgu += 40;
							this.FLD_TrangBi_ThemVao_CongKich += 10;
							break;
						case 5:
							this.FLD_TrangBi_ThemVao_PhongNgu += 40;
							this.FLD_TrangBi_ThemVao_CongKich += 10;
							this.FLD_TrangBi_ThemVao_HP += 500;
							break;
						case 6:
							this.FLD_TrangBi_ThemVao_PhongNgu += 40;
							this.FLD_TrangBi_ThemVao_CongKich += 10;
							this.FLD_TrangBi_ThemVao_HP += 500;
							this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.2;
							break;
						}
						break;
					case 7:
						switch (num3)
						{
						case 4:
							this.FLD_TrangBi_ThemVao_PhongNgu += 40;
							this.FLD_TrangBi_ThemVao_CongKich += 10;
							break;
						case 5:
							this.FLD_TrangBi_ThemVao_PhongNgu += 40;
							this.FLD_TrangBi_ThemVao_CongKich += 10;
							this.FLD_TrangBi_ThemVao_HP += 500;
							this.FLD_TrangBi_ThemVao_MP += 1000;
							break;
						case 6:
							this.FLD_TrangBi_ThemVao_PhongNgu += 90;
							this.FLD_TrangBi_ThemVao_CongKich += 10;
							this.FLD_TrangBi_ThemVao_HP += 500;
							this.FLD_TrangBi_ThemVao_MP += 1000;
							break;
						}
						break;
					case 8:
						switch (num3)
						{
						case 4:
							this.FLD_TrangBi_ThemVao_PhongNgu += 40;
							this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
							break;
						case 5:
							this.FLD_TrangBi_ThemVao_PhongNgu += 40;
							this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
							this.FLD_TrangBi_ThemVao_HP += 500;
							break;
						case 6:
							this.FLD_TrangBi_ThemVao_PhongNgu += 40;
							this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += 0.1;
							this.FLD_TrangBi_ThemVao_HP += 500;
							this.FLD_TrangBi_ThemVao_CongKich += 50;
							break;
						}
						break;
					}
				}
				this.Get_Bonus_From_SetTrangBi();
				this.PVPTrangBiTangThem();
			}
			this.UpdateKhiCong();
		}

		// Token: 0x06000F5D RID: 3933 RVA: 0x0018D6E8 File Offset: 0x0018B8E8
		public void ControlOptionsItem(X_Vat_Pham_Loai VatPham)
		{
			ItmeClass itmeClass;
			bool flag = World.Itme.TryGetValue((int)VatPham.GetVatPham_ID, out itmeClass) && (itmeClass.FLD_RESIDE2 == 7 || itmeClass.FLD_RESIDE2 == 8 || itmeClass.FLD_RESIDE2 == 10);
			if (flag)
			{
				this.CapNhat_ChiSo_TrangSuc(VatPham);
			}
		}

		// Token: 0x06000F5E RID: 3934 RVA: 0x0018D73C File Offset: 0x0018B93C
		public void CapNhat_ChiSo_TrangSuc(X_Vat_Pham_Loai VatPham)
		{
			ItmeClass itmeClass;
			bool flag = World.Itme.TryGetValue((int)VatPham.GetVatPham_ID, out itmeClass) && VatPham.FLD_FJ_TienHoa == 0;
			if (flag)
			{
				bool flag2 = VatPham.FLD_MAGIC1 != itmeClass.FLD_MAGIC1;
				if (flag2)
				{
					VatPham.FLD_MAGIC1 = itmeClass.FLD_MAGIC1;
					this.GameMessage("Câòp nhâòt chiÒ sôì trang sýìc thaÌnh công (doÌng 1)!!!", 23, "");
				}
				bool flag3 = VatPham.FLD_MAGIC2 != itmeClass.FLD_MAGIC2;
				if (flag3)
				{
					VatPham.FLD_MAGIC2 = itmeClass.FLD_MAGIC2;
					this.GameMessage("Câòp nhâòt chiÒ sôì trang sýìc thaÌnh công (doÌng 2)!!!", 23, "");
				}
				bool flag4 = VatPham.FLD_MAGIC3 != itmeClass.FLD_MAGIC3;
				if (flag4)
				{
					VatPham.FLD_MAGIC3 = itmeClass.FLD_MAGIC3;
					this.GameMessage("Câòp nhâòt chiÒ sôì trang sýìc thaÌnh công (doÌng 3)!!!", 23, "");
				}
				bool flag5 = VatPham.FLD_MAGIC4 != itmeClass.FLD_MAGIC4;
				if (flag5)
				{
					VatPham.FLD_MAGIC4 = itmeClass.FLD_MAGIC4;
					this.GameMessage("Câòp nhâòt chiÒ sôì trang sýìc thaÌnh công (doÌng 4)!!!", 23, "");
				}
			}
		}

		// Token: 0x06000F5F RID: 3935 RVA: 0x0018D854 File Offset: 0x0018BA54
		public void CalculateCharacterProductionLevel()
		{
			int fld_LevelSanXuat = this.FLD_LevelSanXuat;
			this.FLD_LevelSanXuat = ((this.FLD_TrinhDoSanXuat >= 800) ? 8 : ((this.FLD_TrinhDoSanXuat >= 700) ? 7 : ((this.FLD_TrinhDoSanXuat >= 600) ? 6 : ((this.FLD_TrinhDoSanXuat >= 500) ? 5 : ((this.FLD_TrinhDoSanXuat >= 400) ? 4 : ((this.FLD_TrinhDoSanXuat >= 300) ? 3 : ((this.FLD_TrinhDoSanXuat < 100) ? 1 : 2)))))));
			bool flag = this.FLD_LevelSanXuat > fld_LevelSanXuat;
			if (flag)
			{
				this.UpdateProductionSystem();
			}
		}

		// Token: 0x06000F60 RID: 3936 RVA: 0x0018D8F4 File Offset: 0x0018BAF4
		public void TinhToan_NhanVatCoBan_DuLieu3()
		{
			int player_Level = this.Player_Level;
			int num = this.Player_Level;
			long characterExperience = this.CharacterExperience;
			long num2 = this.CharacterGreatestExperience;
			this.CharacterGreatestExperience = (long)World.lever[this.Player_Level];
			int num3 = 0;
			while (this.Player_Level < World.GioiHan_Level_CaoNhat)
			{
				bool flag = characterExperience >= num2;
				bool flag2 = !flag;
				if (flag2)
				{
					bool flag3 = (double)(this.CharacterExperience - Convert.ToInt64(World.lever[this.Player_Level - 1])) < 1.0;
					bool flag4 = flag3;
					if (flag4)
					{
						this.CharacterExperience = Convert.ToInt64(World.lever[this.Player_Level - 1]);
						num--;
						double num4 = World.lever[num];
					}
					break;
				}
				bool flag5 = num3 <= 270 && this.Client.Running;
				bool flag6 = !flag5;
				if (flag6)
				{
					return;
				}
				num++;
				num2 = (long)World.lever[num];
				num3++;
			}
			bool flag7 = num - player_Level != 0;
			bool flag8 = flag7;
			if (flag8)
			{
				this.TinhToan_NhanVatCoBan_DuLieu();
				Players players = World.KiemTra_PlayerWorld_ID(this.CharacterFullServerID);
				bool flag9 = players != null;
				bool flag10 = flag9;
				if (flag10)
				{
					players.CapNhat_HP_MP_SP();
					players.UpdateMartialArtsAndStatus();
				}
				this.SaveGangData();
				return;
			}
		}

		// Token: 0x06000F61 RID: 3937 RVA: 0x0018DA60 File Offset: 0x0018BC60
		public void TinhToan_NhanVatCoBan_DuLieu()
		{
			bool flag = this.Player_Level > World.GioiHan_Level_CaoNhat;
			bool flag2 = flag;
			if (flag2)
			{
				this.Player_Level = World.GioiHan_Level_CaoNhat;
			}
			this.CharacterGreatestExperience = (long)World.lever[this.Player_Level];
			int player_Level = this.Player_Level;
			while (this.Player_Level < World.GioiHan_Level_CaoNhat)
			{
				bool flag3 = this.Client == null || !this.Client.Running;
				bool flag4 = flag3;
				if (flag4)
				{
					return;
				}
				bool flag5 = this.CharacterExperience < this.CharacterGreatestExperience;
				bool flag6 = flag5;
				if (flag6)
				{
					bool flag7 = this.Player_Level != 1 && (double)(this.CharacterExperience - Convert.ToInt64(World.lever[this.Player_Level - 1])) < 1.0;
					bool flag8 = flag7;
					if (flag8)
					{
						int player_Level2 = this.Player_Level;
						this.CharacterGreatestExperience = (long)World.lever[this.Player_Level];
					}
					break;
				}
				int num = this.Player_Level + 1;
				this.Player_Level = num;
				this.CharacterGreatestExperience = (long)World.lever[this.Player_Level];
			}
			bool flag9 = this.Player_Level - player_Level > 0;
			bool flag10 = flag9;
			if (flag10)
			{
				this.TipsAfterTheUpgrade(1);
				int num2 = this.Player_Level - player_Level;
				bool flag11 = num2 > 0;
				bool flag12 = flag11;
				if (flag12)
				{
					for (int i = 0; i < num2; i++)
					{
						bool flag13 = this.Player_Level <= 34;
						bool flag14 = flag13;
						if (flag14)
						{
							int num3 = this.Player_Qigong_point + 1;
							this.Player_Qigong_point = num3;
						}
						else
						{
							this.Player_Qigong_point += 2;
						}
					}
				}
				bool flag15 = World.ThietLap_DiemThienPhu_MoiCapDo != 0;
				bool flag16 = flag15;
				if (flag16)
				{
					this.FLD_Player_ThienPhu += World.ThietLap_DiemThienPhu_MoiCapDo;
					this.HeThongNhacNho("Chúc mừng!!! Bạn đã đạt cấp độ mới nhận thêm [" + World.ThietLap_DiemThienPhu_MoiCapDo.ToString() + "] thiên phú!!!", 24, "");
				}
			}
			else
			{
				bool flag17 = this.Player_Level - player_Level < 0;
				bool flag18 = flag17;
				if (flag18)
				{
					int num4 = player_Level - this.Player_Level;
					bool flag19 = num4 > 0;
					bool flag20 = flag19;
					if (flag20)
					{
						for (int j = 0; j < num4; j++)
						{
							bool flag21 = this.Player_Level >= 34;
							bool flag22 = flag21;
							if (flag22)
							{
								bool flag23 = this.Player_Qigong_point >= 2;
								bool flag24 = flag23;
								if (flag24)
								{
									this.Player_Qigong_point -= 2;
								}
								else
								{
									for (int k = 0; k < 12; k++)
									{
										bool flag25 = this.KhiCong[k].KhiCong_SoLuong >= 2;
										bool flag26 = flag25;
										if (flag26)
										{
											this.KhiCong[k].KhiCong_SoLuong -= 2;
											this.KhoiTaoKhiCong();
											break;
										}
									}
								}
							}
							else
							{
								bool flag27 = this.Player_Qigong_point >= 1;
								bool flag28 = flag27;
								if (flag28)
								{
									int num5 = this.Player_Qigong_point - 1;
									this.Player_Qigong_point = num5;
								}
								else
								{
									for (int l = 0; l < 5; l++)
									{
										bool flag29 = this.KhiCong[l].KhiCong_SoLuong >= 1;
										bool flag30 = flag29;
										if (flag30)
										{
											X_Khi_Cong_Loai x_Khi_Cong_Loai = this.KhiCong[l];
											int num6 = x_Khi_Cong_Loai.KhiCong_SoLuong - 1;
											x_Khi_Cong_Loai.KhiCong_SoLuong = num6;
											this.KhoiTaoKhiCong();
											break;
										}
									}
								}
							}
						}
					}
					bool flag31 = World.ThietLap_DiemThienPhu_MoiCapDo != 0;
					bool flag32 = flag31;
					if (flag32)
					{
						this.FLD_Player_ThienPhu -= World.ThietLap_DiemThienPhu_MoiCapDo;
						this.HeThongNhacNho("Bạn bị mất đi [" + World.ThietLap_DiemThienPhu_MoiCapDo.ToString() + "] thiên phú!!!", 24, "");
					}
				}
			}
			this.CharacterMax_SP = 100 + this.Player_Level * 10;
			this.int_51 = 500 + 20 * this.Player_Level;
			this.CharacterIsBasicallyTheLargest_HP = 0;
			this.CharacterIsBasicallyTheLargest_MP = 0;
			this.CharacterIsBasicallyTheLargest_Barrier = 0;
			this.FLD_Tam = 0;
			this.FLD_Than = 0;
			this.FLD_TrungDich = 0;
			this.FLD_NeTranh = 0;
			this.FLD_Luc = 0;
			this.FLD_The = 0;
			this.FLD_CongKichThapNhat = 0;
			this.FLD_LonNhatCongKich = 0;
			this.FLD_CongKich = 0;
			this.FLD_PhongNgu = 0;
			switch (this.Player_Job)
			{
			case 1:
			{
				int num7 = this.Player_Level;
				bool flag33 = this.Player_Level >= 130;
				bool flag34 = flag33;
				if (flag34)
				{
					num7 += 5;
				}
				this.CharacterIsBasicallyTheLargest_HP = 145 + (num7 - 1) * 12;
				this.CharacterIsBasicallyTheLargest_MP = 116 + (num7 - 1) * 2;
				this.FLD_CongKich = 8;
				this.FLD_PhongNgu = 15;
				this.FLD_TrungDich = 2 + (int)((double)(num7 - 1) / 2.9 + 0.5);
				this.FLD_NeTranh = 4 + (int)((double)(num7 - 1) / 1.9 + 0.5);
				this.FLD_Tam = 8 + (num7 - 1);
				this.FLD_Luc = 8;
				this.FLD_The = 15;
				this.FLD_Than = 9 + (num7 - 1);
				for (int m = 2; m <= num7; m++)
				{
					bool flag35 = m % 2 == 0;
					bool flag36 = flag35;
					if (flag36)
					{
						int num8 = this.FLD_Luc + 1;
						this.FLD_Luc = num8;
						num8 = this.FLD_The + 1;
						this.FLD_The = num8;
						num8 = this.FLD_CongKich + 1;
						this.FLD_CongKich = num8;
						num8 = this.FLD_PhongNgu + 1;
						this.FLD_PhongNgu = num8;
					}
					else
					{
						this.FLD_Luc += 2;
						this.FLD_The += 2;
						this.FLD_CongKich += 2;
						this.FLD_PhongNgu += 2;
					}
				}
				bool flag37 = this.Player_Job_leve >= 6 && this.Player_Level >= 115;
				bool flag38 = flag37;
				if (flag38)
				{
					this.FLD_TrungDich += 17;
					this.FLD_NeTranh += 27;
					this.FLD_Tam += 50;
					this.FLD_Luc += 76;
					this.FLD_The += 77;
					this.FLD_Than += 54;
				}
				break;
			}
			case 2:
			{
				int num9 = this.Player_Level;
				bool flag39 = this.Player_Level >= 130;
				bool flag40 = flag39;
				if (flag40)
				{
					num9 += 5;
				}
				this.CharacterIsBasicallyTheLargest_HP = 133 + (num9 - 1) * 9;
				this.CharacterIsBasicallyTheLargest_MP = 118;
				this.FLD_CongKich = 11 + (num9 - 1) * 2;
				this.FLD_PhongNgu = 11 + num9 - 1;
				this.FLD_TrungDich = 2 + (num9 - 1);
				this.FLD_NeTranh = 4 + (num9 - 1);
				this.FLD_Tam = 9;
				this.FLD_Luc = 11 + (num9 - 1) * 2;
				this.FLD_The = 11 + (num9 - 1);
				this.FLD_Than = 9 + (num9 - 1) * 2;
				for (int n = 2; n <= num9; n++)
				{
					bool flag41 = n % 2 == 0;
					bool flag42 = flag41;
					if (flag42)
					{
						int num10 = this.FLD_Tam + 1;
						this.FLD_Tam = num10;
						this.CharacterIsBasicallyTheLargest_MP += 2;
					}
					else
					{
						this.FLD_Tam += 2;
						this.CharacterIsBasicallyTheLargest_MP += 4;
					}
				}
				bool flag43 = this.Player_Level >= 115 && this.Player_Job_leve >= 6;
				bool flag44 = flag43;
				if (flag44)
				{
					this.FLD_TrungDich += 41;
					this.FLD_NeTranh += 67;
					this.FLD_Tam += 75;
					this.FLD_Luc += 100;
					this.FLD_The += 52;
					this.FLD_Than += 99;
				}
				break;
			}
			case 3:
			{
				int num11 = this.Player_Level;
				bool flag45 = this.Player_Level >= 130;
				bool flag46 = flag45;
				if (flag46)
				{
					num11 += 5;
				}
				this.CharacterIsBasicallyTheLargest_HP = 133 + (num11 - 1) * 7;
				this.CharacterIsBasicallyTheLargest_MP = 118 + (num11 - 1) * 2;
				this.FLD_CongKich = 13 + (num11 - 1) * 3;
				this.FLD_PhongNgu = 11 + (num11 - 1);
				this.FLD_TrungDich = 2 + (int)((double)(num11 - 1) / 3.4 + 0.5);
				this.FLD_NeTranh = 3 + (int)((double)(num11 - 1) / 2.0 + 0.5);
				this.FLD_Tam = 9 + (num11 - 1);
				this.FLD_Luc = 13 + (num11 - 1) * 3;
				this.FLD_The = 11 + (num11 - 1);
				this.FLD_Than = 7 + (num11 - 1);
				bool flag47 = this.Player_Level >= 115 && this.Player_Job_leve >= 6;
				bool flag48 = flag47;
				if (flag48)
				{
					this.FLD_TrungDich += 12;
					this.FLD_NeTranh += 27;
					this.FLD_Tam += 51;
					this.FLD_Luc += 147;
					this.FLD_The += 52;
					this.FLD_Than += 53;
				}
				break;
			}
			case 4:
			{
				int num12 = this.Player_Level;
				bool flag49 = this.Player_Level >= 130;
				bool flag50 = flag49;
				if (flag50)
				{
					num12 += 5;
				}
				this.CharacterIsBasicallyTheLargest_HP = 133 + (num12 - 1) * 6;
				this.CharacterIsBasicallyTheLargest_MP = 118 + (num12 - 1) * 4;
				this.FLD_CongKich = 11;
				this.FLD_PhongNgu = 9 + (num12 - 1);
				this.FLD_TrungDich = 3 + (num12 - 1);
				this.FLD_NeTranh = 5;
				this.FLD_Tam = 9 + (num12 - 1) * 2;
				this.FLD_Luc = 11;
				this.FLD_The = 9 + (num12 - 1);
				this.FLD_Than = 11 + (num12 - 1) * 3;
				for (int num13 = 2; num13 <= num12; num13++)
				{
					bool flag51 = num13 % 2 == 0;
					bool flag52 = flag51;
					if (flag52)
					{
						this.FLD_NeTranh += 2;
						this.FLD_Luc += 2;
						this.FLD_CongKich += 2;
					}
					else
					{
						int num14 = this.FLD_NeTranh + 1;
						this.FLD_NeTranh = num14;
						this.FLD_Luc += 3;
						this.FLD_CongKich += 3;
					}
				}
				bool flag53 = this.Player_Level >= 115 && this.Player_Job_leve >= 6;
				bool flag54 = flag53;
				if (flag54)
				{
					this.FLD_TrungDich += 31;
					this.FLD_NeTranh += 71;
					this.FLD_Tam += 99;
					this.FLD_Luc += 118;
					this.FLD_The += 49;
					this.FLD_Than += 143;
				}
				break;
			}
			case 5:
			{
				int num15 = this.Player_Level;
				bool flag55 = this.Player_Level >= 130;
				bool flag56 = flag55;
				if (flag56)
				{
					num15 += 5;
				}
				this.CharacterIsBasicallyTheLargest_HP = 124 + (num15 - 1) * 7;
				this.CharacterIsBasicallyTheLargest_MP = 136;
				this.FLD_CongKich = 7 + (int)((double)(num15 - 1) * 2.1);
				this.FLD_PhongNgu = 8 + (num15 - 1);
				this.FLD_TrungDich = 2 + (int)((double)num15 / 4.0 + 0.5);
				this.FLD_NeTranh = 3 + (int)((double)num15 / 3.0 + 0.5);
				this.FLD_Tam = 18;
				this.FLD_Luc = 7 + (num15 - 1) * 2;
				this.FLD_The = 8 + (num15 - 1);
				this.FLD_Than = 7 + (num15 - 1);
				for (int num16 = 2; num16 <= num15; num16++)
				{
					bool flag57 = num16 % 2 == 0;
					bool flag58 = flag57;
					if (flag58)
					{
						this.CharacterIsBasicallyTheLargest_MP += 6;
						this.FLD_Tam += 3;
					}
					else
					{
						this.CharacterIsBasicallyTheLargest_MP += 8;
						this.FLD_Tam += 4;
					}
				}
				bool flag59 = this.Player_Level >= 115 && this.Player_Job_leve >= 6;
				bool flag60 = flag59;
				if (flag60)
				{
					this.FLD_TrungDich += 21;
					this.FLD_NeTranh += 46;
					this.FLD_Tam += 169;
					this.FLD_Luc += 96;
					this.FLD_The += 48;
					this.FLD_Than += 53;
				}
				break;
			}
			case 6:
			{
				int num17 = this.Player_Level;
				bool flag61 = this.Player_Level >= 130;
				bool flag62 = flag61;
				if (flag62)
				{
					num17 += 5;
				}
				this.CharacterIsBasicallyTheLargest_HP = 133 + (num17 - 1) * 9;
				this.CharacterIsBasicallyTheLargest_MP = 114;
				this.FLD_CongKich = 10 + (int)((double)(num17 - 1) * 2.1);
				this.FLD_PhongNgu = 9 + (num17 - 1);
				this.FLD_TrungDich = 4 + (num17 - 1);
				this.FLD_NeTranh = 7 + (num17 - 1) * 2;
				this.FLD_Tam = 7 + (num17 - 1) * 2;
				this.FLD_Luc = 10 + (num17 - 1) * 2;
				this.FLD_The = 9 + (num17 - 1);
				this.FLD_Than = 14;
				for (int num18 = 2; num18 <= num17; num18++)
				{
					bool flag63 = num18 % 2 == 0;
					bool flag64 = flag63;
					if (flag64)
					{
						this.CharacterIsBasicallyTheLargest_MP += 2;
						this.FLD_Than += 3;
					}
					else
					{
						this.CharacterIsBasicallyTheLargest_MP += 4;
						this.FLD_Than += 4;
					}
				}
				bool flag65 = this.Player_Level >= 115 && this.Player_Job_leve >= 6;
				bool flag66 = flag65;
				if (flag66)
				{
					this.FLD_TrungDich += 56;
					this.FLD_NeTranh += 83;
					this.FLD_Tam += 99;
					this.FLD_Luc += 102;
					this.FLD_The += 51;
					this.FLD_Than += 168;
				}
				break;
			}
			case 7:
			{
				int num19 = this.Player_Level;
				bool flag67 = this.Player_Level >= 130;
				bool flag68 = flag67;
				if (flag68)
				{
					num19 += 5;
				}
				this.CharacterIsBasicallyTheLargest_HP = ((this.Player_Level > 2) ? (124 + (num19 - 2) * 6) : 124);
				this.CharacterIsBasicallyTheLargest_MP = 136 + (num19 - 1) * 8;
				this.FLD_CongKich = 7 + num19 * 2;
				this.FLD_PhongNgu = ((num19 != 1) ? (7 + (num19 - 2)) : 8);
				this.FLD_TrungDich = 2 + (int)((double)(num19 - 1) / 3.5 + 0.5);
				this.FLD_NeTranh = 4 + (int)((double)(num19 - 1) / 2.0 + 0.5);
				this.FLD_Tam = 18 + (num19 - 1) * 4;
				this.FLD_Luc = 7 + (num19 - 1) * 2;
				int num20 = num19;
				bool flag69 = num20 != 1;
				if (flag69)
				{
					bool flag70 = num20 != 2;
					if (flag70)
					{
						this.FLD_The = 8 + (num19 - 3);
					}
					else
					{
						this.FLD_The = 7;
					}
				}
				else
				{
					this.FLD_The = 8;
				}
				this.FLD_Than = 7 + (num19 - 1);
				bool flag71 = this.Player_Level >= 115 && this.Player_Job_leve >= 6;
				bool flag72 = flag71;
				if (flag72)
				{
					this.FLD_TrungDich += 22;
					this.FLD_NeTranh += 46;
					this.FLD_Tam += 191;
					this.FLD_Luc += 101;
					this.FLD_The += 50;
					this.FLD_Than += 53;
				}
				break;
			}
			case 8:
			{
				int num21 = this.Player_Level;
				bool flag73 = this.Player_Level >= 130;
				bool flag74 = flag73;
				if (flag74)
				{
					num21 += 5;
				}
				this.CharacterIsBasicallyTheLargest_HP = 145 + (num21 - 1) * 12;
				this.CharacterIsBasicallyTheLargest_MP = 116 + (num21 - 1) * 2;
				this.FLD_CongKich = 8;
				this.FLD_PhongNgu = 15;
				this.FLD_TrungDich = 2 + (int)((double)(num21 - 1) / 3.0 + 0.5);
				this.FLD_NeTranh = 4 + (int)((double)(num21 - 1) / 3.0 + 0.5);
				this.FLD_Tam = 8 + (num21 - 1);
				this.FLD_Luc = 8;
				this.FLD_The = 15;
				this.FLD_Than = 9 + (num21 - 1);
				for (int num22 = 2; num22 <= num21; num22++)
				{
					bool flag75 = num22 % 2 == 0;
					bool flag76 = flag75;
					if (flag76)
					{
						int num23 = this.FLD_Luc + 1;
						this.FLD_Luc = num23;
						num23 = this.FLD_The + 1;
						this.FLD_The = num23;
						num23 = this.FLD_CongKich + 1;
						this.FLD_CongKich = num23;
						num23 = this.FLD_PhongNgu + 1;
						this.FLD_PhongNgu = num23;
					}
					else
					{
						this.FLD_Luc += 2;
						this.FLD_The += 2;
						this.FLD_CongKich += 2;
						this.FLD_PhongNgu += 2;
					}
				}
				bool flag77 = this.Player_Level >= 115 && this.Player_Job_leve >= 6;
				bool flag78 = flag77;
				if (flag78)
				{
					this.FLD_TrungDich += 18;
					this.FLD_NeTranh += 57;
					this.FLD_Tam += 50;
					this.FLD_Luc += 76;
					this.FLD_The += 77;
					this.FLD_Than += 54;
				}
				break;
			}
			case 9:
			{
				int num24 = this.Player_Level;
				bool flag79 = this.Player_Level >= 130;
				bool flag80 = flag79;
				if (flag80)
				{
					num24 += 5;
				}
				this.CharacterIsBasicallyTheLargest_HP = 133 + (num24 - 1) * 9;
				this.CharacterIsBasicallyTheLargest_MP = 118;
				this.FLD_CongKich = 11 + (num24 - 1) * 2;
				this.FLD_PhongNgu = 11 + (num24 - 1);
				this.FLD_TrungDich = 2;
				this.FLD_NeTranh = 4 + (num24 - 1);
				this.FLD_Tam = 9;
				this.FLD_Luc = 11 + (num24 - 1) * 2;
				this.FLD_The = 11 + (num24 - 1);
				this.FLD_Than = 9 + (num24 - 1) * 2;
				for (int num25 = 2; num25 <= num24; num25++)
				{
					bool flag81 = num25 % 2 == 0;
					bool flag82 = flag81;
					if (flag82)
					{
						this.CharacterIsBasicallyTheLargest_MP += 2;
						int num26 = this.FLD_TrungDich + 1;
						this.FLD_TrungDich = num26;
						num26 = this.FLD_Tam + 1;
						this.FLD_Tam = num26;
					}
					else
					{
						this.FLD_Tam += 2;
						this.CharacterIsBasicallyTheLargest_MP += 4;
					}
				}
				bool flag83 = this.Player_Level >= 115 && this.Player_Job_leve >= 6;
				bool flag84 = flag83;
				if (flag84)
				{
					this.FLD_TrungDich += 41;
					this.FLD_NeTranh += 67;
					this.FLD_Tam += 75;
					this.FLD_Luc += 100;
					this.FLD_The += 52;
					this.FLD_Than += 99;
				}
				break;
			}
			case 10:
			{
				int num27 = this.Player_Level;
				bool flag85 = this.Player_Level >= 130;
				bool flag86 = flag85;
				if (flag86)
				{
					num27 += 5;
				}
				this.CharacterIsBasicallyTheLargest_HP = 145 + (num27 - 1) * 12;
				this.CharacterIsBasicallyTheLargest_MP = 114 + (num27 - 1) * 2;
				this.FLD_CongKich = 9;
				this.FLD_PhongNgu = 16 + (num27 - 1) * 2;
				this.FLD_TrungDich = 2 + (int)((double)(num27 - 1) / 3.0 + 0.5);
				this.FLD_NeTranh = 4 + (int)((double)(num27 - 1) / 2.0 + 0.5);
				this.FLD_Tam = 7 + (num27 - 1);
				this.FLD_Luc = 9;
				this.FLD_The = 16 + (num27 - 1) * 2;
				this.FLD_Than = 8;
				for (int num28 = 2; num28 <= num27; num28++)
				{
					bool flag87 = num28 % 2 == 0;
					bool flag88 = flag87;
					if (flag88)
					{
						int num29 = this.FLD_Luc + 1;
						this.FLD_Luc = num29;
						num29 = this.FLD_Than + 1;
						this.FLD_Than = num29;
						num29 = this.FLD_CongKich + 1;
						this.FLD_CongKich = num29;
					}
					else
					{
						this.FLD_Luc += 2;
						this.FLD_Than += 2;
						this.FLD_CongKich += 2;
					}
				}
				bool flag89 = this.Player_Level >= 115 && this.Player_Job_leve >= 6;
				bool flag90 = flag89;
				if (flag90)
				{
					this.FLD_TrungDich += 37;
					this.FLD_NeTranh += 67;
					this.FLD_Tam += 50;
					this.FLD_Luc += 75;
					this.FLD_Than += 74;
				}
				break;
			}
			case 11:
			{
				int num30 = this.Player_Level;
				bool flag91 = this.Player_Level >= 130;
				bool flag92 = flag91;
				if (flag92)
				{
					num30 += 5;
				}
				this.CharacterIsBasicallyTheLargest_HP = 133 + (num30 - 1) * 4;
				this.CharacterIsBasicallyTheLargest_MP = 118 + (num30 - 1) * 3;
				this.CharacterIsBasicallyTheLargest_Barrier = 145 + (int)((double)(num30 - 1) * 14.07563 + 0.5);
				this.FLD_CongKich = 11;
				this.FLD_PhongNgu = 9 + (num30 - 1);
				this.FLD_TrungDich = 3 + (int)((double)(num30 - 1) / 3.0 + 0.5);
				this.FLD_NeTranh = 5 + (int)((double)(num30 - 1) / 2.0 + 0.5);
				this.FLD_Tam = 9 + (num30 - 1);
				this.FLD_Luc = 11 + (int)((double)(num30 - 1) / 2.0 + 0.5);
				this.FLD_The = 9 + (num30 - 1);
				this.FLD_Than = 11 + (int)((double)(num30 - 1) / 3.0 + 0.5);
				for (int num31 = 2; num31 <= num30; num31++)
				{
					bool flag93 = num31 % 2 == 0;
					bool flag94 = flag93;
					if (flag94)
					{
						int num32 = this.FLD_CongKich + 1;
						this.FLD_CongKich = num32;
					}
					else
					{
						this.FLD_CongKich += 2;
					}
				}
				bool flag95 = this.Player_Level >= 115 && this.Player_Job_leve >= 6;
				bool flag96 = flag95;
				if (flag96)
				{
					this.FLD_TrungDich += 12;
					this.FLD_NeTranh += 36;
					this.FLD_Tam += 52;
					this.FLD_Luc += 190;
					this.FLD_The += 47;
					this.FLD_Than += 133;
				}
				break;
			}
			case 12:
			{
				int num33 = this.Player_Level;
				bool flag97 = this.Player_Level >= 130;
				bool flag98 = flag97;
				if (flag98)
				{
					num33 += 5;
				}
				this.CharacterIsBasicallyTheLargest_HP = 133 + (num33 - 1) * 7;
				this.CharacterIsBasicallyTheLargest_MP = 118 + (num33 - 1) * 2;
				this.FLD_CongKich = 13 + (int)((double)(num33 - 1) * 1.5);
				this.FLD_PhongNgu = 11 + (num33 - 1);
				this.FLD_TrungDich = 2 + (int)((double)(num33 - 1) / 3.4 + 0.5);
				this.FLD_NeTranh = 3 + (int)((double)(num33 - 1) / 2.0 + 0.5);
				this.FLD_Tam = 9 + (num33 - 1);
				this.FLD_Luc = 13 + (num33 - 1) * 3;
				this.FLD_The = 11 + (num33 - 1);
				this.FLD_Than = 7 + (num33 - 1);
				bool flag99 = this.Player_Level >= 115 && this.Player_Job_leve >= 6;
				bool flag100 = flag99;
				if (flag100)
				{
					this.FLD_TrungDich += 12;
					this.FLD_NeTranh += 27;
					this.FLD_Tam += 51;
					this.FLD_Luc += 147;
					this.FLD_The += 52;
					this.FLD_Than += 53;
				}
				break;
			}
			case 13:
			{
				int num34 = this.Player_Level;
				bool flag101 = this.Player_Level >= 130;
				bool flag102 = flag101;
				if (flag102)
				{
					num34 += 5;
				}
				this.CharacterIsBasicallyTheLargest_HP = 124 + (num34 - 1) * 7;
				this.CharacterIsBasicallyTheLargest_MP = 136;
				this.FLD_CongKich = 7 + (int)((double)(num34 - 1) * 1.5);
				this.FLD_PhongNgu = 8 + (num34 - 1);
				this.FLD_TrungDich = 2 + (int)((double)num34 / 4.0 + 0.5);
				this.FLD_NeTranh = 3 + (int)((double)num34 / 3.0 + 0.5);
				this.FLD_Tam = 18;
				this.FLD_Luc = 7 + (num34 - 1) * 2;
				this.FLD_The = 8 + (num34 - 1);
				this.FLD_Than = 7 + (num34 - 1);
				for (int num35 = 2; num35 <= num34; num35++)
				{
					bool flag103 = num35 % 2 == 0;
					bool flag104 = flag103;
					if (flag104)
					{
						this.CharacterIsBasicallyTheLargest_MP += 6;
						this.FLD_Tam += 3;
					}
					else
					{
						this.CharacterIsBasicallyTheLargest_MP += 8;
						this.FLD_Tam += 4;
					}
				}
				bool flag105 = this.Player_Level >= 115 && this.Player_Job_leve >= 6;
				bool flag106 = flag105;
				if (flag106)
				{
					this.FLD_TrungDich += 21;
					this.FLD_NeTranh += 46;
					this.FLD_Tam += 169;
					this.FLD_Luc += 96;
					this.FLD_The += 48;
					this.FLD_Than += 53;
				}
				break;
			}
			}
			this.FLD_CongKichThapNhat = this.FLD_CongKich;
			switch (this.Player_Job_leve)
			{
			case 1:
			{
				bool flag107 = this.Player_Job == 11;
				bool flag108 = flag107;
				if (flag108)
				{
					this.FLD_CongKich += 5;
					this.FLD_PhongNgu += 5;
					this.CharacterIsBasicallyTheLargest_HP += 25;
					this.CharacterIsBasicallyTheLargest_MP += 25;
				}
				else
				{
					this.FLD_CongKich += 5;
					this.FLD_PhongNgu += 5;
					this.CharacterIsBasicallyTheLargest_HP += 50;
					this.CharacterIsBasicallyTheLargest_MP += 50;
				}
				break;
			}
			case 2:
			{
				bool flag109 = this.Player_Job == 11;
				bool flag110 = flag109;
				if (flag110)
				{
					this.FLD_CongKich += 15;
					this.FLD_PhongNgu += 15;
					this.CharacterIsBasicallyTheLargest_HP += 75;
					this.CharacterIsBasicallyTheLargest_MP += 75;
				}
				else
				{
					this.FLD_CongKich += 15;
					this.FLD_PhongNgu += 15;
					this.CharacterIsBasicallyTheLargest_HP += 150;
					this.CharacterIsBasicallyTheLargest_MP += 150;
				}
				break;
			}
			case 3:
			{
				bool flag111 = this.Player_Job == 11;
				bool flag112 = flag111;
				if (flag112)
				{
					this.FLD_CongKich += 30;
					this.FLD_PhongNgu += 30;
					this.CharacterIsBasicallyTheLargest_HP += 175;
					this.CharacterIsBasicallyTheLargest_MP += 175;
				}
				else
				{
					this.FLD_CongKich += 30;
					this.FLD_PhongNgu += 30;
					this.CharacterIsBasicallyTheLargest_HP += 350;
					this.CharacterIsBasicallyTheLargest_MP += 350;
				}
				break;
			}
			case 4:
			{
				bool flag113 = this.Player_Job == 1;
				bool flag114 = flag113;
				if (flag114)
				{
					this.FLD_CongKich += 37;
					this.FLD_PhongNgu += 54;
					this.CharacterIsBasicallyTheLargest_HP += 613;
					this.CharacterIsBasicallyTheLargest_MP += 649;
				}
				else
				{
					bool flag115 = this.Player_Job == 2;
					bool flag116 = flag115;
					if (flag116)
					{
						this.FLD_CongKich += 40;
						this.FLD_PhongNgu += 47;
						this.CharacterIsBasicallyTheLargest_HP += 613;
						this.CharacterIsBasicallyTheLargest_MP += 624;
					}
					else
					{
						bool flag117 = this.Player_Job == 3;
						bool flag118 = flag117;
						if (flag118)
						{
							this.FLD_CongKich += 50;
							this.FLD_PhongNgu += 50;
							this.CharacterIsBasicallyTheLargest_HP += 650;
							this.CharacterIsBasicallyTheLargest_MP += 650;
						}
						else
						{
							bool flag119 = this.Player_Job == 4;
							bool flag120 = flag119;
							if (flag120)
							{
								this.FLD_CongKich += 43;
								this.FLD_PhongNgu += 45;
								this.CharacterIsBasicallyTheLargest_HP += 650;
								this.CharacterIsBasicallyTheLargest_MP += 636;
							}
							else
							{
								bool flag121 = this.Player_Job == 5;
								bool flag122 = flag121;
								if (flag122)
								{
									this.FLD_CongKich += 35;
									this.FLD_PhongNgu += 41;
									this.CharacterIsBasicallyTheLargest_HP += 577;
									this.CharacterIsBasicallyTheLargest_MP += 750;
								}
								else
								{
									bool flag123 = this.Player_Job == 6;
									bool flag124 = flag123;
									if (flag124)
									{
										this.FLD_CongKich += 40;
										this.FLD_PhongNgu += 42;
										this.CharacterIsBasicallyTheLargest_HP += 577;
										this.CharacterIsBasicallyTheLargest_MP += 745;
									}
									else
									{
										bool flag125 = this.Player_Job == 7;
										bool flag126 = flag125;
										if (flag126)
										{
											this.FLD_CongKich += 40;
											this.FLD_PhongNgu += 43;
											this.CharacterIsBasicallyTheLargest_HP += 598;
											this.CharacterIsBasicallyTheLargest_MP += 762;
										}
										else
										{
											bool flag127 = this.Player_Job == 8;
											bool flag128 = flag127;
											if (flag128)
											{
												this.FLD_CongKich += 37;
												this.FLD_PhongNgu += 54;
												this.CharacterIsBasicallyTheLargest_HP += 613;
												this.CharacterIsBasicallyTheLargest_MP += 649;
											}
											else
											{
												bool flag129 = this.Player_Job == 9;
												bool flag130 = flag129;
												if (flag130)
												{
													this.FLD_CongKich += 40;
													this.FLD_PhongNgu += 47;
													this.CharacterIsBasicallyTheLargest_HP += 613;
													this.CharacterIsBasicallyTheLargest_MP += 624;
												}
												else
												{
													bool flag131 = this.Player_Job == 10;
													bool flag132 = flag131;
													if (flag132)
													{
														this.FLD_CongKich += 40;
														this.FLD_PhongNgu += 59;
														this.CharacterIsBasicallyTheLargest_HP += 638;
														this.CharacterIsBasicallyTheLargest_MP += 649;
													}
													else
													{
														bool flag133 = this.Player_Job == 11;
														bool flag134 = flag133;
														if (flag134)
														{
															this.FLD_CongKich += 37;
															this.FLD_PhongNgu += 32;
															this.CharacterIsBasicallyTheLargest_HP += 332;
															this.CharacterIsBasicallyTheLargest_MP += 594;
														}
														else
														{
															bool flag135 = this.Player_Job == 12;
															bool flag136 = flag135;
															if (flag136)
															{
																this.FLD_CongKich += 50;
																this.FLD_PhongNgu += 50;
																this.CharacterIsBasicallyTheLargest_HP += 650;
																this.CharacterIsBasicallyTheLargest_MP += 650;
															}
															else
															{
																bool flag137 = this.Player_Job == 13;
																bool flag138 = flag137;
																if (flag138)
																{
																	this.FLD_CongKich += 35;
																	this.FLD_PhongNgu += 41;
																	this.CharacterIsBasicallyTheLargest_HP += 577;
																	this.CharacterIsBasicallyTheLargest_MP += 750;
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
				break;
			}
			case 5:
			{
				bool flag139 = this.Player_Job == 1;
				bool flag140 = flag139;
				if (flag140)
				{
					this.FLD_CongKich += 70;
					this.FLD_PhongNgu += 97;
					this.CharacterIsBasicallyTheLargest_HP += 1223;
					this.CharacterIsBasicallyTheLargest_MP += 1177;
				}
				else
				{
					bool flag141 = this.Player_Job == 2;
					bool flag142 = flag141;
					if (flag142)
					{
						this.FLD_CongKich += 76;
						this.FLD_PhongNgu += 84;
						this.CharacterIsBasicallyTheLargest_HP += 1223;
						this.CharacterIsBasicallyTheLargest_MP += 1130;
					}
					else
					{
						bool flag143 = this.Player_Job == 3;
						bool flag144 = flag143;
						if (flag144)
						{
							this.FLD_CongKich += 94;
							this.FLD_PhongNgu += 90;
							this.CharacterIsBasicallyTheLargest_HP += 1296;
							this.CharacterIsBasicallyTheLargest_MP += 1178;
						}
						else
						{
							bool flag145 = this.Player_Job == 4;
							bool flag146 = flag145;
							if (flag146)
							{
								this.FLD_CongKich += 81;
								this.FLD_PhongNgu += 82;
								this.CharacterIsBasicallyTheLargest_HP += 1296;
								this.CharacterIsBasicallyTheLargest_MP += 1152;
							}
							else
							{
								bool flag147 = this.Player_Job == 5;
								bool flag148 = flag147;
								if (flag148)
								{
									this.FLD_CongKich += 66;
									this.FLD_PhongNgu += 74;
									this.CharacterIsBasicallyTheLargest_HP += 1150;
									this.CharacterIsBasicallyTheLargest_MP += 1359;
								}
								else
								{
									bool flag149 = this.Player_Job == 6;
									bool flag150 = flag149;
									if (flag150)
									{
										this.FLD_CongKich += 75;
										this.FLD_PhongNgu += 75;
										this.CharacterIsBasicallyTheLargest_HP += 1150;
										this.CharacterIsBasicallyTheLargest_MP += 1350;
									}
									else
									{
										bool flag151 = this.Player_Job == 7;
										bool flag152 = flag151;
										if (flag152)
										{
											this.FLD_CongKich += 76;
											this.FLD_PhongNgu += 76;
											this.CharacterIsBasicallyTheLargest_HP += 1193;
											this.CharacterIsBasicallyTheLargest_MP += 1380;
										}
										else
										{
											bool flag153 = this.Player_Job == 8;
											bool flag154 = flag153;
											if (flag154)
											{
												this.FLD_CongKich += 70;
												this.FLD_PhongNgu += 97;
												this.CharacterIsBasicallyTheLargest_HP += 1223;
												this.CharacterIsBasicallyTheLargest_MP += 1176;
											}
											else
											{
												bool flag155 = this.Player_Job == 9;
												bool flag156 = flag155;
												if (flag156)
												{
													this.FLD_CongKich += 76;
													this.FLD_PhongNgu += 84;
													this.CharacterIsBasicallyTheLargest_HP += 1223;
													this.CharacterIsBasicallyTheLargest_MP += 1130;
												}
												else
												{
													bool flag157 = this.Player_Job == 10;
													bool flag158 = flag157;
													if (flag158)
													{
														this.FLD_CongKich += 76;
														this.FLD_PhongNgu += 105;
														this.CharacterIsBasicallyTheLargest_HP += 1272;
														this.CharacterIsBasicallyTheLargest_MP += 1177;
													}
													else
													{
														bool flag159 = this.Player_Job == 11;
														bool flag160 = flag159;
														if (flag160)
														{
															this.FLD_CongKich += 69;
															this.FLD_PhongNgu += 57;
															this.CharacterIsBasicallyTheLargest_HP += 662;
															this.CharacterIsBasicallyTheLargest_MP += 1076;
														}
														else
														{
															bool flag161 = this.Player_Job == 12;
															bool flag162 = flag161;
															if (flag162)
															{
																this.FLD_CongKich += 94;
																this.FLD_PhongNgu += 90;
																this.CharacterIsBasicallyTheLargest_HP += 1296;
																this.CharacterIsBasicallyTheLargest_MP += 1178;
															}
															else
															{
																bool flag163 = this.Player_Job == 13;
																bool flag164 = flag163;
																if (flag164)
																{
																	this.FLD_CongKich += 66;
																	this.FLD_PhongNgu += 74;
																	this.CharacterIsBasicallyTheLargest_HP += 1150;
																	this.CharacterIsBasicallyTheLargest_MP += 1359;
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
				break;
			}
			case 6:
			{
				bool flag165 = this.Player_Job == 1;
				bool flag166 = flag165;
				if (flag166)
				{
					this.FLD_CongKich += 207;
					this.FLD_PhongNgu += 195;
					this.CharacterIsBasicallyTheLargest_HP += 2280;
					this.CharacterIsBasicallyTheLargest_MP += 2411;
				}
				else
				{
					bool flag167 = this.Player_Job == 2;
					bool flag168 = flag167;
					if (flag168)
					{
						this.FLD_CongKich += 223;
						this.FLD_PhongNgu += 169;
						this.CharacterIsBasicallyTheLargest_HP += 2280;
						this.CharacterIsBasicallyTheLargest_MP += 2314;
					}
					else
					{
						bool flag169 = this.Player_Job == 3;
						bool flag170 = flag169;
						if (flag170)
						{
							this.FLD_CongKich += 235;
							this.FLD_PhongNgu += 180;
							this.CharacterIsBasicallyTheLargest_HP += 2417;
							this.CharacterIsBasicallyTheLargest_MP += 2413;
						}
						else
						{
							bool flag171 = this.Player_Job == 4;
							bool flag172 = flag171;
							if (flag172)
							{
								this.FLD_CongKich += 238;
								this.FLD_PhongNgu += 163;
								this.CharacterIsBasicallyTheLargest_HP += 2417;
								this.CharacterIsBasicallyTheLargest_MP += 2361;
							}
							else
							{
								bool flag173 = this.Player_Job == 5;
								bool flag174 = flag173;
								if (flag174)
								{
									this.FLD_CongKich += 194;
									this.FLD_PhongNgu += 148;
									this.CharacterIsBasicallyTheLargest_HP += 2144;
									this.CharacterIsBasicallyTheLargest_MP += 2785;
								}
								else
								{
									bool flag175 = this.Player_Job == 6;
									bool flag176 = flag175;
									if (flag176)
									{
										this.FLD_CongKich += 220;
										this.FLD_PhongNgu += 150;
										this.CharacterIsBasicallyTheLargest_HP += 2144;
										this.CharacterIsBasicallyTheLargest_MP += 2766;
									}
									else
									{
										bool flag177 = this.Player_Job == 7;
										bool flag178 = flag177;
										if (flag178)
										{
											this.FLD_CongKich += 222;
											this.FLD_PhongNgu += 153;
											this.CharacterIsBasicallyTheLargest_HP += 2225;
											this.CharacterIsBasicallyTheLargest_MP += 2827;
										}
										else
										{
											bool flag179 = this.Player_Job == 8;
											bool flag180 = flag179;
											if (flag180)
											{
												this.FLD_CongKich += 207;
												this.FLD_PhongNgu += 195;
												this.CharacterIsBasicallyTheLargest_HP += 2280;
												this.CharacterIsBasicallyTheLargest_MP += 2411;
											}
											else
											{
												bool flag181 = this.Player_Job == 9;
												bool flag182 = flag181;
												if (flag182)
												{
													this.FLD_CongKich += 223;
													this.FLD_PhongNgu += 169;
													this.CharacterIsBasicallyTheLargest_HP += 2280;
													this.CharacterIsBasicallyTheLargest_MP += 2314;
												}
												else
												{
													bool flag183 = this.Player_Job == 10;
													bool flag184 = flag183;
													if (flag184)
													{
														this.FLD_CongKich += 223;
														this.FLD_PhongNgu += 211;
														this.CharacterIsBasicallyTheLargest_HP += 2371;
														this.CharacterIsBasicallyTheLargest_MP += 2411;
													}
													else
													{
														bool flag185 = this.Player_Job == 11;
														bool flag186 = flag185;
														if (flag186)
														{
															this.FLD_CongKich += 202;
															this.FLD_PhongNgu += 114;
															this.CharacterIsBasicallyTheLargest_HP += 1234;
															this.CharacterIsBasicallyTheLargest_MP += 2204;
														}
														else
														{
															bool flag187 = this.Player_Job == 12;
															bool flag188 = flag187;
															if (flag188)
															{
																this.FLD_CongKich += 235;
																this.FLD_PhongNgu += 180;
																this.CharacterIsBasicallyTheLargest_HP += 2417;
																this.CharacterIsBasicallyTheLargest_MP += 2413;
															}
															else
															{
																bool flag189 = this.Player_Job == 13;
																bool flag190 = flag189;
																if (flag190)
																{
																	this.FLD_CongKich += 194;
																	this.FLD_PhongNgu += 148;
																	this.CharacterIsBasicallyTheLargest_HP += 2144;
																	this.CharacterIsBasicallyTheLargest_MP += 2785;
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
				break;
			}
			case 7:
				switch (this.Player_Job)
				{
				case 1:
					this.CharacterIsBasicallyTheLargest_HP += 2510;
					this.CharacterIsBasicallyTheLargest_MP += 2500;
					this.FLD_CongKich += 246;
					this.FLD_PhongNgu += 267;
					break;
				case 2:
					this.FLD_CongKich += 265;
					this.FLD_PhongNgu += 232;
					this.CharacterIsBasicallyTheLargest_HP += 2510;
					this.CharacterIsBasicallyTheLargest_MP += 2400;
					break;
				case 3:
					this.CharacterIsBasicallyTheLargest_HP += 2660;
					this.CharacterIsBasicallyTheLargest_MP += 2502;
					this.FLD_CongKich += 275;
					this.FLD_PhongNgu += 247;
					break;
				case 4:
					this.CharacterIsBasicallyTheLargest_HP += 2660;
					this.CharacterIsBasicallyTheLargest_MP += 2448;
					this.FLD_CongKich += 283;
					this.FLD_PhongNgu += 224;
					break;
				case 5:
					this.CharacterIsBasicallyTheLargest_HP += 2360;
					this.CharacterIsBasicallyTheLargest_MP += 2888;
					this.FLD_CongKich += 231;
					this.FLD_PhongNgu += 203;
					break;
				case 6:
					this.CharacterIsBasicallyTheLargest_HP += 2360;
					this.CharacterIsBasicallyTheLargest_MP += 2868;
					this.FLD_CongKich += 262;
					this.FLD_PhongNgu += 206;
					break;
				case 7:
					this.CharacterIsBasicallyTheLargest_HP += 2449;
					this.CharacterIsBasicallyTheLargest_MP += 2932;
					this.FLD_CongKich += 264;
					this.FLD_PhongNgu += 210;
					break;
				case 8:
					this.CharacterIsBasicallyTheLargest_HP += 2510;
					this.CharacterIsBasicallyTheLargest_MP += 2500;
					this.FLD_CongKich += 246;
					this.FLD_PhongNgu += 267;
					break;
				case 9:
					this.CharacterIsBasicallyTheLargest_HP += 2510;
					this.CharacterIsBasicallyTheLargest_MP += 2400;
					this.FLD_CongKich += 265;
					this.FLD_PhongNgu += 232;
					break;
				case 10:
					this.CharacterIsBasicallyTheLargest_HP += 2610;
					this.CharacterIsBasicallyTheLargest_MP += 2500;
					this.FLD_CongKich += 265;
					this.FLD_PhongNgu += 289;
					break;
				case 11:
					this.CharacterIsBasicallyTheLargest_HP += 1358;
					this.CharacterIsBasicallyTheLargest_MP += 2285;
					this.FLD_CongKich += 241;
					this.FLD_PhongNgu += 157;
					break;
				case 12:
					this.CharacterIsBasicallyTheLargest_HP += 2660;
					this.CharacterIsBasicallyTheLargest_MP += 2502;
					this.FLD_CongKich += 275;
					this.FLD_PhongNgu += 247;
					break;
				case 13:
					this.CharacterIsBasicallyTheLargest_HP += 2360;
					this.CharacterIsBasicallyTheLargest_MP += 2888;
					this.FLD_CongKich += 231;
					this.FLD_PhongNgu += 203;
					break;
				}
				break;
			case 8:
				switch (this.Player_Job)
				{
				case 1:
					this.CharacterIsBasicallyTheLargest_HP += 3910;
					this.CharacterIsBasicallyTheLargest_MP += 3500;
					this.FLD_CongKich += 346;
					this.FLD_PhongNgu += 382;
					break;
				case 2:
					this.CharacterIsBasicallyTheLargest_HP += 3910;
					this.CharacterIsBasicallyTheLargest_MP += 3360;
					this.FLD_CongKich += 373;
					this.FLD_PhongNgu += 332;
					break;
				case 3:
					this.CharacterIsBasicallyTheLargest_HP += 4144;
					this.CharacterIsBasicallyTheLargest_MP += 3503;
					this.FLD_CongKich += 383;
					this.FLD_PhongNgu += 353;
					break;
				case 4:
					this.CharacterIsBasicallyTheLargest_HP += 4144;
					this.CharacterIsBasicallyTheLargest_MP += 3427;
					this.FLD_CongKich += 398;
					this.FLD_PhongNgu += 320;
					break;
				case 5:
					this.CharacterIsBasicallyTheLargest_HP += 3676;
					this.CharacterIsBasicallyTheLargest_MP += 4043;
					this.FLD_CongKich += 325;
					this.FLD_PhongNgu += 290;
					break;
				case 6:
					this.CharacterIsBasicallyTheLargest_HP += 3676;
					this.CharacterIsBasicallyTheLargest_MP += 4015;
					this.FLD_CongKich += 369;
					this.FLD_PhongNgu += 295;
					break;
				case 7:
					this.CharacterIsBasicallyTheLargest_HP += 3815;
					this.CharacterIsBasicallyTheLargest_MP += 4105;
					this.FLD_CongKich += 371;
					this.FLD_PhongNgu += 300;
					break;
				case 8:
					this.CharacterIsBasicallyTheLargest_HP += 3910;
					this.CharacterIsBasicallyTheLargest_MP += 3500;
					this.FLD_CongKich += 346;
					this.FLD_PhongNgu += 382;
					break;
				case 9:
					this.CharacterIsBasicallyTheLargest_HP += 3910;
					this.CharacterIsBasicallyTheLargest_MP += 3360;
					this.FLD_CongKich += 373;
					this.FLD_PhongNgu += 332;
					break;
				case 10:
					this.CharacterIsBasicallyTheLargest_HP += 4066;
					this.CharacterIsBasicallyTheLargest_MP += 3500;
					this.FLD_CongKich += 373;
					this.FLD_PhongNgu += 413;
					break;
				case 11:
					this.CharacterIsBasicallyTheLargest_HP += 2115;
					this.CharacterIsBasicallyTheLargest_MP += 3199;
					this.FLD_CongKich += 398;
					this.FLD_PhongNgu += 225;
					break;
				case 12:
					this.CharacterIsBasicallyTheLargest_HP += 4144;
					this.CharacterIsBasicallyTheLargest_MP += 3503;
					this.FLD_CongKich += 383;
					this.FLD_PhongNgu += 353;
					break;
				case 13:
					this.CharacterIsBasicallyTheLargest_HP += 3676;
					this.CharacterIsBasicallyTheLargest_MP += 4043;
					this.FLD_CongKich += 325;
					this.FLD_PhongNgu += 290;
					break;
				}
				break;
			case 9:
				switch (this.Player_Job)
				{
				case 1:
					this.CharacterIsBasicallyTheLargest_HP += 6091;
					this.CharacterIsBasicallyTheLargest_MP += 4900;
					this.FLD_CongKich += 487;
					this.FLD_PhongNgu += 547;
					break;
				case 2:
					this.CharacterIsBasicallyTheLargest_HP += 6091;
					this.CharacterIsBasicallyTheLargest_MP += 4704;
					this.FLD_CongKich += 524;
					this.FLD_PhongNgu += 475;
					break;
				case 3:
					this.CharacterIsBasicallyTheLargest_HP += 6455;
					this.CharacterIsBasicallyTheLargest_MP += 4904;
					this.FLD_CongKich += 550;
					this.FLD_PhongNgu += 506;
					break;
				case 4:
					this.CharacterIsBasicallyTheLargest_HP += 6455;
					this.CharacterIsBasicallyTheLargest_MP += 4798;
					this.FLD_CongKich += 560;
					this.FLD_PhongNgu += 459;
					break;
				case 5:
					this.CharacterIsBasicallyTheLargest_HP += 5727;
					this.CharacterIsBasicallyTheLargest_MP += 5660;
					this.FLD_CongKich += 457;
					this.FLD_PhongNgu += 416;
					break;
				case 6:
					this.CharacterIsBasicallyTheLargest_HP += 5727;
					this.CharacterIsBasicallyTheLargest_MP += 5621;
					this.FLD_CongKich += 518;
					this.FLD_PhongNgu += 422;
					break;
				case 7:
					this.CharacterIsBasicallyTheLargest_HP += 5943;
					this.CharacterIsBasicallyTheLargest_MP += 5747;
					this.FLD_CongKich += 522;
					this.FLD_PhongNgu += 430;
					break;
				case 8:
					this.CharacterIsBasicallyTheLargest_HP += 6091;
					this.CharacterIsBasicallyTheLargest_MP += 4900;
					this.FLD_CongKich += 487;
					this.FLD_PhongNgu += 547;
					break;
				case 9:
					this.CharacterIsBasicallyTheLargest_HP += 6091;
					this.CharacterIsBasicallyTheLargest_MP += 4704;
					this.FLD_CongKich += 524;
					this.FLD_PhongNgu += 475;
					break;
				case 10:
					this.CharacterIsBasicallyTheLargest_HP += 6334;
					this.CharacterIsBasicallyTheLargest_MP += 4900;
					this.FLD_CongKich += 524;
					this.FLD_PhongNgu += 592;
					break;
				case 11:
					this.CharacterIsBasicallyTheLargest_HP += 3295;
					this.CharacterIsBasicallyTheLargest_MP += 4479;
					this.FLD_CongKich += 560;
					this.FLD_PhongNgu += 321;
					break;
				case 12:
					this.CharacterIsBasicallyTheLargest_HP += 6455;
					this.CharacterIsBasicallyTheLargest_MP += 4904;
					this.FLD_CongKich += 550;
					this.FLD_PhongNgu += 506;
					break;
				case 13:
					this.CharacterIsBasicallyTheLargest_HP += 5727;
					this.CharacterIsBasicallyTheLargest_MP += 5660;
					this.FLD_CongKich += 457;
					this.FLD_PhongNgu += 416;
					break;
				}
				break;
			case 10:
				switch (this.Player_Job)
				{
				case 1:
					this.CharacterIsBasicallyTheLargest_HP += 9488;
					this.CharacterIsBasicallyTheLargest_MP += 6860;
					this.FLD_CongKich += 684;
					this.FLD_PhongNgu += 782;
					break;
				case 2:
					this.CharacterIsBasicallyTheLargest_HP += 9488;
					this.CharacterIsBasicallyTheLargest_MP += 6586;
					this.FLD_CongKich += 737;
					this.FLD_PhongNgu += 679;
					break;
				case 3:
					this.CharacterIsBasicallyTheLargest_HP += 10055;
					this.CharacterIsBasicallyTheLargest_MP += 6865;
					this.FLD_CongKich += 750;
					this.FLD_PhongNgu += 723;
					break;
				case 4:
					this.CharacterIsBasicallyTheLargest_HP += 10055;
					this.CharacterIsBasicallyTheLargest_MP += 6717;
					this.FLD_CongKich += 787;
					this.FLD_PhongNgu += 656;
					break;
				case 5:
					this.CharacterIsBasicallyTheLargest_HP += 8921;
					this.CharacterIsBasicallyTheLargest_MP += 7925;
					this.FLD_CongKich += 643;
					this.FLD_PhongNgu += 594;
					break;
				case 6:
					this.CharacterIsBasicallyTheLargest_HP += 8921;
					this.CharacterIsBasicallyTheLargest_MP += 7870;
					this.FLD_CongKich += 729;
					this.FLD_PhongNgu += 603;
					break;
				case 7:
					this.CharacterIsBasicallyTheLargest_HP += 9258;
					this.CharacterIsBasicallyTheLargest_MP += 8045;
					this.FLD_CongKich += 735;
					this.FLD_PhongNgu += 615;
					break;
				case 8:
					this.CharacterIsBasicallyTheLargest_HP += 9488;
					this.CharacterIsBasicallyTheLargest_MP += 6860;
					this.FLD_CongKich += 684;
					this.FLD_PhongNgu += 782;
					break;
				case 9:
					this.CharacterIsBasicallyTheLargest_HP += 9488;
					this.CharacterIsBasicallyTheLargest_MP += 6586;
					this.FLD_CongKich += 737;
					this.FLD_PhongNgu += 679;
					break;
				case 10:
					this.CharacterIsBasicallyTheLargest_HP += 9866;
					this.CharacterIsBasicallyTheLargest_MP += 6860;
					this.FLD_CongKich += 737;
					this.FLD_PhongNgu += 846;
					break;
				case 11:
					this.CharacterIsBasicallyTheLargest_HP += 5133;
					this.CharacterIsBasicallyTheLargest_MP += 6270;
					this.FLD_CongKich += 780;
					this.FLD_PhongNgu += 460;
					break;
				case 12:
					this.CharacterIsBasicallyTheLargest_HP += 10055;
					this.CharacterIsBasicallyTheLargest_MP += 6865;
					this.FLD_CongKich += 750;
					this.FLD_PhongNgu += 723;
					break;
				case 13:
					this.CharacterIsBasicallyTheLargest_HP += 8921;
					this.CharacterIsBasicallyTheLargest_MP += 7925;
					this.FLD_CongKich += 643;
					this.FLD_PhongNgu += 594;
					break;
				}
				break;
			}
			this.FLD_LonNhatCongKich = this.FLD_CongKich;
			this.CalculateCharacterEquipmentData();
			this.CalculateCharacterProductionLevel();
		}

		// Token: 0x06000F62 RID: 3938 RVA: 0x00191A70 File Offset: 0x0018FC70
		public void UpdateKinhNghiemVaTraiNghiem()
		{
			double num = (double)(Convert.ToInt64(World.lever[this.Player_Level]) - Convert.ToInt64(World.lever[this.Player_Level - 1]));
			double num2 = (double)(this.CharacterExperience - Convert.ToInt64(World.lever[this.Player_Level - 1]));
			bool flag = num2 < 1.0;
			if (flag)
			{
				this.CharacterExperience = Convert.ToInt64(World.lever[this.Player_Level - 1]);
				num2 = 0.0;
			}
			SendingClass sendingClass = new SendingClass();
			sendingClass.Write8((long)num2);
			sendingClass.Write8((long)num);
			sendingClass.Write4(0);
			bool flag2 = this.Player_ExpErience >= 2000000000;
			if (flag2)
			{
				this.Player_ExpErience = 2000000000;
			}
			else
			{
				bool flag3 = this.Player_ExpErience <= 0;
				if (flag3)
				{
					this.Player_ExpErience = 0;
				}
			}
			sendingClass.Write4(this.Player_ExpErience);
			sendingClass.Write2(this.FLD_LoaiSanXuat);
			sendingClass.Write2(this.FLD_LevelSanXuat);
			sendingClass.Write4(this.FLD_TrinhDoSanXuat);
			bool flag4 = this.Player_Job_leve >= 6;
			if (flag4)
			{
				this.ThangThienLichLuyen_KinhNghiem += this.ThangThienLichLuyen_TangKinhNghiemNhanDuoc_HienTai;
				bool flag5 = this.ThangThienLichLuyen_KinhNghiem >= 50000000;
				if (flag5)
				{
					int parcelVacancyPosition = this.GetParcelVacancyPosition();
					bool flag6 = parcelVacancyPosition != -1;
					if (flag6)
					{
						this.ThangThienLichLuyen_KinhNghiem -= 50000000;
						this.IncreaseItem3(Buffer.GetBytes(RxjhClass.GetDBItmeId()), Buffer.GetBytes(1000000714), parcelVacancyPosition, Buffer.GetBytes(1), new byte[56]);
					}
					else
					{
						this.HeThongNhacNho("人物背Package没有Vacancy了.");
					}
				}
				sendingClass.Write4(this.ThangThienLichLuyen_KinhNghiem);
				sendingClass.Write4(this.ThangThienLichLuyen_TangKinhNghiemNhanDuoc_HienTai);
			}
			else
			{
				sendingClass.Write4(0);
				sendingClass.Write4(0);
			}
			sendingClass.Write4(0);
			sendingClass.Write4(0);
			this.ThangThienLichLuyen_TangKinhNghiemNhanDuoc_HienTai = 0;
			bool flag7 = this.Client != null;
			if (flag7)
			{
				this.Client.SendPak(sendingClass, 27136, this.CharacterFullServerID);
			}
		}

		// Token: 0x06000F63 RID: 3939 RVA: 0x00191CB4 File Offset: 0x0018FEB4
		public void UpdateMoneyAndWeight()
		{
			bool flag = this.Player_Money < 0L;
			if (flag)
			{
				this.Player_Money = 0L;
				this.Player_MoneyX = 0L;
			}
			this.int_50 = 0;
			for (int i = 0; i < 36; i++)
			{
				this.int_50 += this.Item_In_Bag[i].VatPham_TongTrongLuong;
			}
			SendingClass sendingClass = new SendingClass();
			sendingClass.Write8(this.Player_Money);
			Converter.ToString(sendingClass.ToArray3());
			sendingClass.Write((float)this.CharacterCurrentWeight);
			Converter.ToString(sendingClass.ToArray3());
			sendingClass.Write((float)this.TheTotalWeightOfTheCharacter);
			Converter.ToString(sendingClass.ToArray3());
			bool flag2 = this.Client != null;
			if (flag2)
			{
				this.Client.SendPak(sendingClass, 31744, this.CharacterFullServerID);
			}
		}

		// Token: 0x06000F64 RID: 3940 RVA: 0x00191D94 File Offset: 0x0018FF94
		public void KhoiTaoKhiCong()
		{
			SendingClass sendingClass = new SendingClass();
			sendingClass.Write2(43940);
			sendingClass.Write2(10);
			sendingClass.Write4(0);
			sendingClass.Write4(0);
			sendingClass.Write2(0);
			for (int i = 0; i < 15; i++)
			{
				bool flag = i < 12;
				if (flag)
				{
					sendingClass.Write2(this.KhiCong[i].KhiCongID);
					bool flag2 = this.KhiCong[i].KhiCongID != 0;
					if (flag2)
					{
						bool flag3 = this.KhiCong[i].KhiCong_SoLuong != 0;
						if (flag3)
						{
							int num = this.KhiCong[i].KhiCong_SoLuong + (int)this.NhanChiSo_KhiCong_TuTrangBi(i, this.Player_Job) + (int)this.Total_Player_Bonus_Qigong;
							bool flag4 = num != 0 && num > World.GioiHanKhiCongDiemSo;
							if (flag4)
							{
								num = World.GioiHanKhiCongDiemSo;
							}
							sendingClass.Write2(num);
						}
						else
						{
							sendingClass.Write2(0);
						}
					}
					else
					{
						sendingClass.Write2(0);
					}
				}
				else
				{
					sendingClass.Write4(0);
				}
			}
			sendingClass.Write2(0);
			sendingClass.Write2(65520);
			sendingClass.Write2(7);
			sendingClass.Write4(0);
			bool flag5 = this.Client != null;
			if (flag5)
			{
				this.Client.SendPak(sendingClass, 27648, this.CharacterFullServerID);
			}
		}

		// Token: 0x06000F65 RID: 3941 RVA: 0x00191F00 File Offset: 0x00190100
		public void UpdateVoHuanEffect()
		{
			this.NhanVat_WX_BUFF_SinhMenh = 0;
			this.NhanVat_WX_BUFF_CongKich = 0;
			this.NhanVat_WX_BUFF_PhongNgu = 0;
			this.NhanVat_WX_BUFF_NeTranh = 0;
			this.NhanVat_WX_BUFF_NoiCong = 0;
			this.NhanVat_WX_BUFF_TrungDich = 0;
			this.NhanVat_WX_BUFF_KhiCong = 0;
			this.CharactersAddMartialArtsPower = 0;
			string[] array = null;
			bool flag = this.Config.VoHuanSwitchOnOff != 0;
			if (flag)
			{
				switch (this.VoHuanGiaiDoan)
				{
				case 1:
					array = World.Bonus_SucManh_VoHuan1.Split(new char[] { ',' });
					break;
				case 2:
					array = World.Bonus_SucManh_VoHuan2.Split(new char[] { ',' });
					break;
				case 3:
					array = World.Bonus_SucManh_VoHuan3.Split(new char[] { ',' });
					break;
				case 4:
					array = World.Bonus_SucManh_VoHuan4.Split(new char[] { ',' });
					break;
				case 5:
					array = World.Bonus_SucManh_VoHuan5.Split(new char[] { ',' });
					break;
				case 6:
					array = World.Bonus_SucManh_VoHuan6.Split(new char[] { ',' });
					break;
				case 7:
					array = World.Bonus_SucManh_VoHuan7.Split(new char[] { ',' });
					break;
				case 8:
				{
					array = World.Bonus_SucManh_VoHuan8.Split(new char[] { ',' });
					bool flag2 = this.TitleDrug.ContainsKey(1008001042) || !this.TitleDrug.ContainsKey(1008001043);
					if (flag2)
					{
						this.CharactersAddMartialArtsPower += this.FLD_CongKich / 50;
					}
					break;
				}
				case 9:
				{
					array = World.Bonus_SucManh_VoHuan9.Split(new char[] { ',' });
					bool flag3 = this.TitleDrug.ContainsKey(1008002376) || this.TitleDrug.ContainsKey(1008002377);
					if (flag3)
					{
						this.CharactersAddMartialArtsPower += this.FLD_CongKich / 40;
					}
					break;
				}
				}
				bool flag4 = array != null;
				if (flag4)
				{
					try
					{
						this.NhanVat_WX_BUFF_CongKich = int.Parse(array[0]);
						this.NhanVat_WX_BUFF_PhongNgu = int.Parse(array[1]);
						this.NhanVat_WX_BUFF_SinhMenh = int.Parse(array[2]);
						this.NhanVat_WX_BUFF_NoiCong = int.Parse(array[3]);
						this.NhanVat_WX_BUFF_KhiCong = int.Parse(array[4]);
						this.NhanVat_WX_BUFF_TrungDich = int.Parse(array[5]);
						this.NhanVat_WX_BUFF_NeTranh = int.Parse(array[6]);
					}
					catch
					{
					}
				}
			}
			Players players = World.KiemTra_PlayerWorld_ID(this.CharacterFullServerID);
			bool flag5 = players != null;
			if (flag5)
			{
				players.CapNhat_HP_MP_SP();
			}
		}

		// Token: 0x06000F66 RID: 3942 RVA: 0x001921C8 File Offset: 0x001903C8
		public void TinhToanNhanVat_VoHuanGiaDoan_VinhDu()
		{
			try
			{
				bool flag = this.HonorID_ != 0;
				if (flag)
				{
					this.UpdateHonor();
					bool flag2 = this.HonorID_ != 0;
					if (flag2)
					{
						bool flag3 = this.AppendStatusList != null && !this.GetAddState(this.HonorID_);
						if (flag3)
						{
							Players characterData = this.GetCharacterData(this.CharacterFullServerID);
							bool flag4 = characterData != null;
							if (flag4)
							{
								X_Them_Vao_Trang_Thai_Loai x_Them_Vao_Trang_Thai_Loai = new X_Them_Vao_Trang_Thai_Loai(characterData, 604800000, this.HonorID_, 0, 0);
								characterData.AppendStatusList.Add(x_Them_Vao_Trang_Thai_Loai.FLD_PID, x_Them_Vao_Trang_Thai_Loai);
								characterData.StatusEffect(Buffer.GetBytes(this.HonorID_), 1, 604800000);
							}
						}
					}
					else
					{
						int num = this.CurrentHonorTitle();
						bool flag5 = num != 0;
						if (flag5)
						{
							this.AppendStatusList[num].ThoiGianKetThucSuKien(0);
							this.HonorID_ = 0;
							this.FLD_HonorID = 0;
						}
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000F67 RID: 3943 RVA: 0x001922D0 File Offset: 0x001904D0
		public int CurrentHonorTitle()
		{
			int num;
			try
			{
				bool flag = this.AppendStatusList != null && this.AppendStatusList.Count != 0;
				if (flag)
				{
					bool addState = this.GetAddState(1008001300);
					if (addState)
					{
						num = 1008001300;
					}
					else
					{
						bool addState2 = this.GetAddState(1008001301);
						if (addState2)
						{
							num = 1008001301;
						}
						else
						{
							bool addState3 = this.GetAddState(1008001302);
							if (addState3)
							{
								num = 1008001302;
							}
							else
							{
								bool addState4 = this.GetAddState(1008001303);
								if (addState4)
								{
									num = 1008001303;
								}
								else
								{
									bool addState5 = this.GetAddState(1008001304);
									if (addState5)
									{
										num = 1008001304;
									}
									else
									{
										bool addState6 = this.GetAddState(1008001305);
										if (addState6)
										{
											num = 1008001305;
										}
										else
										{
											bool addState7 = this.GetAddState(1008001306);
											if (addState7)
											{
												num = 1008001306;
											}
											else
											{
												bool addState8 = this.GetAddState(1008001307);
												if (addState8)
												{
													num = 1008001307;
												}
												else
												{
													bool addState9 = this.GetAddState(1008001308);
													if (addState9)
													{
														num = 1008001308;
													}
													else
													{
														bool addState10 = this.GetAddState(1008001309);
														if (addState10)
														{
															num = 1008001309;
														}
														else
														{
															bool addState11 = this.GetAddState(1008001310);
															if (addState11)
															{
																num = 1008001310;
															}
															else
															{
																bool addState12 = this.GetAddState(1008001311);
																if (addState12)
																{
																	num = 1008001311;
																}
																else
																{
																	bool addState13 = this.GetAddState(1008001312);
																	if (addState13)
																	{
																		num = 1008001312;
																	}
																	else
																	{
																		bool addState14 = this.GetAddState(1008001313);
																		if (addState14)
																		{
																			num = 1008001313;
																		}
																		else
																		{
																			bool addState15 = this.GetAddState(1008001314);
																			if (addState15)
																			{
																				num = 1008001314;
																			}
																			else
																			{
																				bool addState16 = this.GetAddState(1008001315);
																				if (addState16)
																				{
																					num = 1008001315;
																				}
																				else
																				{
																					bool addState17 = this.GetAddState(1008001316);
																					if (addState17)
																					{
																						num = 1008001316;
																					}
																					else
																					{
																						bool addState18 = this.GetAddState(1008001317);
																						if (addState18)
																						{
																							num = 1008001317;
																						}
																						else
																						{
																							bool addState19 = this.GetAddState(1008001318);
																							if (addState19)
																							{
																								num = 1008001318;
																							}
																							else
																							{
																								bool addState20 = this.GetAddState(1008001319);
																								if (addState20)
																								{
																									num = 1008001319;
																								}
																								else
																								{
																									bool addState21 = this.GetAddState(1008001200);
																									if (addState21)
																									{
																										num = 1008001200;
																									}
																									else
																									{
																										bool addState22 = this.GetAddState(1008001201);
																										if (addState22)
																										{
																											num = 1008001201;
																										}
																										else
																										{
																											bool addState23 = this.GetAddState(1008001202);
																											if (addState23)
																											{
																												num = 1008001202;
																											}
																											else
																											{
																												bool addState24 = this.GetAddState(1008001203);
																												if (addState24)
																												{
																													num = 1008001203;
																												}
																												else
																												{
																													bool addState25 = this.GetAddState(1008001204);
																													if (addState25)
																													{
																														num = 1008001204;
																													}
																													else
																													{
																														bool addState26 = this.GetAddState(1008001205);
																														if (addState26)
																														{
																															num = 1008001205;
																														}
																														else
																														{
																															bool addState27 = this.GetAddState(1008001206);
																															if (addState27)
																															{
																																num = 1008001206;
																															}
																															else
																															{
																																bool addState28 = this.GetAddState(1008001207);
																																if (addState28)
																																{
																																	num = 1008001207;
																																}
																																else
																																{
																																	bool addState29 = this.GetAddState(1008001208);
																																	if (addState29)
																																	{
																																		num = 1008001208;
																																	}
																																	else
																																	{
																																		bool addState30 = this.GetAddState(1008001209);
																																		if (addState30)
																																		{
																																			num = 1008001209;
																																		}
																																		else
																																		{
																																			bool addState31 = this.GetAddState(1008001210);
																																			if (addState31)
																																			{
																																				num = 1008001210;
																																			}
																																			else
																																			{
																																				bool addState32 = this.GetAddState(1008001211);
																																				if (addState32)
																																				{
																																					num = 1008001211;
																																				}
																																				else
																																				{
																																					bool addState33 = this.GetAddState(1008001212);
																																					if (addState33)
																																					{
																																						num = 1008001212;
																																					}
																																					else
																																					{
																																						bool addState34 = this.GetAddState(1008001213);
																																						if (addState34)
																																						{
																																							num = 1008001213;
																																						}
																																						else
																																						{
																																							bool addState35 = this.GetAddState(1008001214);
																																							if (addState35)
																																							{
																																								num = 1008001214;
																																							}
																																							else
																																							{
																																								bool addState36 = this.GetAddState(1008001215);
																																								if (addState36)
																																								{
																																									num = 1008001215;
																																								}
																																								else
																																								{
																																									bool addState37 = this.GetAddState(1008001216);
																																									if (addState37)
																																									{
																																										num = 1008001216;
																																									}
																																									else
																																									{
																																										bool addState38 = this.GetAddState(1008001217);
																																										if (addState38)
																																										{
																																											num = 1008001217;
																																										}
																																										else
																																										{
																																											bool addState39 = this.GetAddState(1008001218);
																																											if (addState39)
																																											{
																																												num = 1008001218;
																																											}
																																											else
																																											{
																																												bool addState40 = this.GetAddState(1008001219);
																																												if (addState40)
																																												{
																																													num = 1008001219;
																																												}
																																												else
																																												{
																																													bool addState41 = this.GetAddState(1008001220);
																																													if (addState41)
																																													{
																																														num = 1008001220;
																																													}
																																													else
																																													{
																																														bool addState42 = this.GetAddState(1008001221);
																																														if (addState42)
																																														{
																																															num = 1008001221;
																																														}
																																														else
																																														{
																																															bool addState43 = this.GetAddState(1008001222);
																																															if (addState43)
																																															{
																																																num = 1008001222;
																																															}
																																															else
																																															{
																																																bool addState44 = this.GetAddState(1008001223);
																																																if (addState44)
																																																{
																																																	num = 1008001223;
																																																}
																																																else
																																																{
																																																	bool addState45 = this.GetAddState(1008001224);
																																																	if (addState45)
																																																	{
																																																		num = 1008001224;
																																																	}
																																																	else
																																																	{
																																																		bool addState46 = this.GetAddState(1008001225);
																																																		if (addState46)
																																																		{
																																																			num = 1008001225;
																																																		}
																																																		else
																																																		{
																																																			bool addState47 = this.GetAddState(1008001226);
																																																			if (addState47)
																																																			{
																																																				num = 1008001226;
																																																			}
																																																			else
																																																			{
																																																				bool addState48 = this.GetAddState(1008001227);
																																																				if (addState48)
																																																				{
																																																					num = 1008001227;
																																																				}
																																																				else
																																																				{
																																																					bool addState49 = this.GetAddState(1008001228);
																																																					if (addState49)
																																																					{
																																																						num = 1008001228;
																																																					}
																																																					else
																																																					{
																																																						bool addState50 = this.GetAddState(1008001229);
																																																						if (addState50)
																																																						{
																																																							num = 1008001229;
																																																						}
																																																						else
																																																						{
																																																							bool addState51 = this.GetAddState(1008001230);
																																																							if (addState51)
																																																							{
																																																								num = 1008001230;
																																																							}
																																																							else
																																																							{
																																																								bool addState52 = this.GetAddState(1008001231);
																																																								if (addState52)
																																																								{
																																																									num = 1008001231;
																																																								}
																																																								else
																																																								{
																																																									bool addState53 = this.GetAddState(1008001232);
																																																									if (addState53)
																																																									{
																																																										num = 1008001232;
																																																									}
																																																									else
																																																									{
																																																										bool addState54 = this.GetAddState(1008001233);
																																																										if (addState54)
																																																										{
																																																											num = 1008001233;
																																																										}
																																																										else
																																																										{
																																																											bool addState55 = this.GetAddState(1008001234);
																																																											if (addState55)
																																																											{
																																																												num = 1008001234;
																																																											}
																																																											else
																																																											{
																																																												bool addState56 = this.GetAddState(1008001235);
																																																												if (addState56)
																																																												{
																																																													num = 1008001235;
																																																												}
																																																												else
																																																												{
																																																													bool addState57 = this.GetAddState(1008001236);
																																																													if (addState57)
																																																													{
																																																														num = 1008001236;
																																																													}
																																																													else
																																																													{
																																																														bool addState58 = this.GetAddState(1008001237);
																																																														if (addState58)
																																																														{
																																																															num = 1008001237;
																																																														}
																																																														else
																																																														{
																																																															bool addState59 = this.GetAddState(1008001238);
																																																															if (addState59)
																																																															{
																																																																num = 1008001238;
																																																															}
																																																															else
																																																															{
																																																																bool addState60 = this.GetAddState(1008001239);
																																																																if (addState60)
																																																																{
																																																																	num = 1008001239;
																																																																}
																																																																else
																																																																{
																																																																	bool addState61 = this.GetAddState(1008001240);
																																																																	if (addState61)
																																																																	{
																																																																		num = 1008001240;
																																																																	}
																																																																	else
																																																																	{
																																																																		bool addState62 = this.GetAddState(1008001241);
																																																																		if (addState62)
																																																																		{
																																																																			num = 1008001241;
																																																																		}
																																																																		else
																																																																		{
																																																																			bool addState63 = this.GetAddState(1008001242);
																																																																			if (addState63)
																																																																			{
																																																																				num = 1008001242;
																																																																			}
																																																																			else
																																																																			{
																																																																				bool addState64 = this.GetAddState(1008001243);
																																																																				if (addState64)
																																																																				{
																																																																					num = 1008001243;
																																																																				}
																																																																				else
																																																																				{
																																																																					bool addState65 = this.GetAddState(1008001244);
																																																																					if (addState65)
																																																																					{
																																																																						num = 1008001244;
																																																																					}
																																																																					else
																																																																					{
																																																																						bool addState66 = this.GetAddState(1008001245);
																																																																						if (addState66)
																																																																						{
																																																																							num = 1008001245;
																																																																						}
																																																																						else
																																																																						{
																																																																							bool addState67 = this.GetAddState(1008001246);
																																																																							if (addState67)
																																																																							{
																																																																								num = 1008001246;
																																																																							}
																																																																							else
																																																																							{
																																																																								bool addState68 = this.GetAddState(1008001247);
																																																																								if (addState68)
																																																																								{
																																																																									num = 1008001247;
																																																																								}
																																																																								else
																																																																								{
																																																																									bool addState69 = this.GetAddState(1008001248);
																																																																									if (addState69)
																																																																									{
																																																																										num = 1008001248;
																																																																									}
																																																																									else
																																																																									{
																																																																										bool addState70 = this.GetAddState(1008001249);
																																																																										if (addState70)
																																																																										{
																																																																											num = 1008001249;
																																																																										}
																																																																										else
																																																																										{
																																																																											bool addState71 = this.GetAddState(1008001250);
																																																																											if (addState71)
																																																																											{
																																																																												num = 1008001250;
																																																																											}
																																																																											else
																																																																											{
																																																																												bool addState72 = this.GetAddState(1008001251);
																																																																												if (addState72)
																																																																												{
																																																																													num = 1008001251;
																																																																												}
																																																																												else
																																																																												{
																																																																													bool addState73 = this.GetAddState(1008001252);
																																																																													if (addState73)
																																																																													{
																																																																														num = 1008001252;
																																																																													}
																																																																													else
																																																																													{
																																																																														bool addState74 = this.GetAddState(1008001253);
																																																																														if (addState74)
																																																																														{
																																																																															num = 1008001253;
																																																																														}
																																																																														else
																																																																														{
																																																																															bool addState75 = this.GetAddState(1008001254);
																																																																															if (addState75)
																																																																															{
																																																																																num = 1008001254;
																																																																															}
																																																																															else
																																																																															{
																																																																																bool addState76 = this.GetAddState(1008001255);
																																																																																if (addState76)
																																																																																{
																																																																																	num = 1008001255;
																																																																																}
																																																																																else
																																																																																{
																																																																																	bool addState77 = this.GetAddState(1008001256);
																																																																																	if (addState77)
																																																																																	{
																																																																																		num = 1008001256;
																																																																																	}
																																																																																	else
																																																																																	{
																																																																																		bool addState78 = this.GetAddState(1008001257);
																																																																																		if (addState78)
																																																																																		{
																																																																																			num = 1008001257;
																																																																																		}
																																																																																		else
																																																																																		{
																																																																																			bool addState79 = this.GetAddState(1008001258);
																																																																																			if (addState79)
																																																																																			{
																																																																																				num = 1008001258;
																																																																																			}
																																																																																			else
																																																																																			{
																																																																																				bool addState80 = this.GetAddState(1008001259);
																																																																																				if (addState80)
																																																																																				{
																																																																																					num = 1008001259;
																																																																																				}
																																																																																				else
																																																																																				{
																																																																																					bool addState81 = this.GetAddState(1008001260);
																																																																																					if (addState81)
																																																																																					{
																																																																																						num = 1008001260;
																																																																																					}
																																																																																					else
																																																																																					{
																																																																																						bool addState82 = this.GetAddState(1008001261);
																																																																																						if (addState82)
																																																																																						{
																																																																																							num = 1008001261;
																																																																																						}
																																																																																						else
																																																																																						{
																																																																																							bool addState83 = this.GetAddState(1008001262);
																																																																																							if (addState83)
																																																																																							{
																																																																																								num = 1008001262;
																																																																																							}
																																																																																							else
																																																																																							{
																																																																																								bool addState84 = this.GetAddState(1008001263);
																																																																																								if (addState84)
																																																																																								{
																																																																																									num = 1008001263;
																																																																																								}
																																																																																								else
																																																																																								{
																																																																																									bool addState85 = this.GetAddState(1008001264);
																																																																																									if (addState85)
																																																																																									{
																																																																																										num = 1008001264;
																																																																																									}
																																																																																									else
																																																																																									{
																																																																																										bool addState86 = this.GetAddState(1008001265);
																																																																																										if (addState86)
																																																																																										{
																																																																																											num = 1008001265;
																																																																																										}
																																																																																										else
																																																																																										{
																																																																																											bool addState87 = this.GetAddState(1008001266);
																																																																																											if (addState87)
																																																																																											{
																																																																																												num = 1008001266;
																																																																																											}
																																																																																											else
																																																																																											{
																																																																																												bool addState88 = this.GetAddState(1008001267);
																																																																																												if (addState88)
																																																																																												{
																																																																																													num = 1008001267;
																																																																																												}
																																																																																												else
																																																																																												{
																																																																																													bool addState89 = this.GetAddState(1008001268);
																																																																																													if (addState89)
																																																																																													{
																																																																																														num = 1008001268;
																																																																																													}
																																																																																													else
																																																																																													{
																																																																																														bool addState90 = this.GetAddState(1008001269);
																																																																																														if (addState90)
																																																																																														{
																																																																																															num = 1008001269;
																																																																																														}
																																																																																														else
																																																																																														{
																																																																																															bool addState91 = this.GetAddState(1008001270);
																																																																																															if (addState91)
																																																																																															{
																																																																																																num = 1008001270;
																																																																																															}
																																																																																															else
																																																																																															{
																																																																																																bool addState92 = this.GetAddState(1008001271);
																																																																																																if (addState92)
																																																																																																{
																																																																																																	num = 1008001271;
																																																																																																}
																																																																																																else
																																																																																																{
																																																																																																	bool addState93 = this.GetAddState(1008001272);
																																																																																																	if (addState93)
																																																																																																	{
																																																																																																		num = 1008001272;
																																																																																																	}
																																																																																																	else
																																																																																																	{
																																																																																																		bool addState94 = this.GetAddState(1008001273);
																																																																																																		if (addState94)
																																																																																																		{
																																																																																																			num = 1008001273;
																																																																																																		}
																																																																																																		else
																																																																																																		{
																																																																																																			bool addState95 = this.GetAddState(1008001274);
																																																																																																			if (addState95)
																																																																																																			{
																																																																																																				num = 1008001274;
																																																																																																			}
																																																																																																			else
																																																																																																			{
																																																																																																				bool addState96 = this.GetAddState(1008001275);
																																																																																																				if (addState96)
																																																																																																				{
																																																																																																					num = 1008001275;
																																																																																																				}
																																																																																																				else
																																																																																																				{
																																																																																																					bool addState97 = this.GetAddState(1008001276);
																																																																																																					if (addState97)
																																																																																																					{
																																																																																																						num = 1008001276;
																																																																																																					}
																																																																																																					else
																																																																																																					{
																																																																																																						bool addState98 = this.GetAddState(1008001277);
																																																																																																						if (addState98)
																																																																																																						{
																																																																																																							num = 1008001277;
																																																																																																						}
																																																																																																						else
																																																																																																						{
																																																																																																							bool addState99 = this.GetAddState(1008001278);
																																																																																																							if (addState99)
																																																																																																							{
																																																																																																								num = 1008001278;
																																																																																																							}
																																																																																																							else
																																																																																																							{
																																																																																																								bool addState100 = this.GetAddState(1008001279);
																																																																																																								if (addState100)
																																																																																																								{
																																																																																																									num = 1008001279;
																																																																																																								}
																																																																																																								else
																																																																																																								{
																																																																																																									bool addState101 = this.GetAddState(1008001280);
																																																																																																									if (addState101)
																																																																																																									{
																																																																																																										num = 1008001280;
																																																																																																									}
																																																																																																									else
																																																																																																									{
																																																																																																										bool addState102 = this.GetAddState(1008001281);
																																																																																																										if (addState102)
																																																																																																										{
																																																																																																											num = 1008001281;
																																																																																																										}
																																																																																																										else
																																																																																																										{
																																																																																																											bool addState103 = this.GetAddState(1008001282);
																																																																																																											if (addState103)
																																																																																																											{
																																																																																																												num = 1008001282;
																																																																																																											}
																																																																																																											else
																																																																																																											{
																																																																																																												bool addState104 = this.GetAddState(1008001283);
																																																																																																												if (addState104)
																																																																																																												{
																																																																																																													num = 1008001283;
																																																																																																												}
																																																																																																												else
																																																																																																												{
																																																																																																													bool addState105 = this.GetAddState(1008001284);
																																																																																																													if (addState105)
																																																																																																													{
																																																																																																														num = 1008001284;
																																																																																																													}
																																																																																																													else
																																																																																																													{
																																																																																																														bool addState106 = this.GetAddState(1008001285);
																																																																																																														if (addState106)
																																																																																																														{
																																																																																																															num = 1008001285;
																																																																																																														}
																																																																																																														else
																																																																																																														{
																																																																																																															bool addState107 = this.GetAddState(1008001286);
																																																																																																															if (addState107)
																																																																																																															{
																																																																																																																num = 1008001286;
																																																																																																															}
																																																																																																															else
																																																																																																															{
																																																																																																																bool addState108 = this.GetAddState(1008001287);
																																																																																																																if (addState108)
																																																																																																																{
																																																																																																																	num = 1008001287;
																																																																																																																}
																																																																																																																else
																																																																																																																{
																																																																																																																	bool addState109 = this.GetAddState(1008001288);
																																																																																																																	if (addState109)
																																																																																																																	{
																																																																																																																		num = 1008001288;
																																																																																																																	}
																																																																																																																	else
																																																																																																																	{
																																																																																																																		bool addState110 = this.GetAddState(1008001289);
																																																																																																																		if (addState110)
																																																																																																																		{
																																																																																																																			num = 1008001289;
																																																																																																																		}
																																																																																																																		else
																																																																																																																		{
																																																																																																																			bool addState111 = this.GetAddState(1008001290);
																																																																																																																			if (addState111)
																																																																																																																			{
																																																																																																																				num = 1008001290;
																																																																																																																			}
																																																																																																																			else
																																																																																																																			{
																																																																																																																				bool addState112 = this.GetAddState(1008001291);
																																																																																																																				if (addState112)
																																																																																																																				{
																																																																																																																					num = 1008001291;
																																																																																																																				}
																																																																																																																				else
																																																																																																																				{
																																																																																																																					bool addState113 = this.GetAddState(1008001292);
																																																																																																																					if (addState113)
																																																																																																																					{
																																																																																																																						num = 1008001292;
																																																																																																																					}
																																																																																																																					else
																																																																																																																					{
																																																																																																																						bool addState114 = this.GetAddState(1008001293);
																																																																																																																						if (addState114)
																																																																																																																						{
																																																																																																																							num = 1008001293;
																																																																																																																						}
																																																																																																																						else
																																																																																																																						{
																																																																																																																							bool addState115 = this.GetAddState(1008001294);
																																																																																																																							if (addState115)
																																																																																																																							{
																																																																																																																								num = 1008001294;
																																																																																																																							}
																																																																																																																							else
																																																																																																																							{
																																																																																																																								bool addState116 = this.GetAddState(1008001295);
																																																																																																																								if (addState116)
																																																																																																																								{
																																																																																																																									num = 1008001295;
																																																																																																																								}
																																																																																																																								else
																																																																																																																								{
																																																																																																																									bool addState117 = this.GetAddState(1008001296);
																																																																																																																									if (addState117)
																																																																																																																									{
																																																																																																																										num = 1008001296;
																																																																																																																									}
																																																																																																																									else
																																																																																																																									{
																																																																																																																										bool addState118 = this.GetAddState(1008001297);
																																																																																																																										if (addState118)
																																																																																																																										{
																																																																																																																											num = 1008001297;
																																																																																																																										}
																																																																																																																										else
																																																																																																																										{
																																																																																																																											num = (this.GetAddState(1008001298) ? 1008001298 : (this.GetAddState(1008001299) ? 1008001299 : 0));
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
										}
									}
								}
							}
						}
					}
				}
				else
				{
					num = 0;
				}
			}
			catch
			{
				num = 0;
			}
			return num;
		}

		// Token: 0x06000F68 RID: 3944 RVA: 0x00193124 File Offset: 0x00191324
		public bool TopTenHonors()
		{
			bool flag;
			try
			{
				flag = this.AppendStatusList != null && this.AppendStatusList.Count != 0 && (this.GetAddState(1008001300) || this.GetAddState(1008001301) || this.GetAddState(1008001302) || this.GetAddState(1008001303) || this.GetAddState(1008001304) || this.GetAddState(1008001305) || this.GetAddState(1008001306) || this.GetAddState(1008001307) || this.GetAddState(1008001308) || this.GetAddState(1008001309) || this.GetAddState(1008001310) || this.GetAddState(1008001311) || this.GetAddState(1008001312) || this.GetAddState(1008001313) || this.GetAddState(1008001314) || this.GetAddState(1008001315) || this.GetAddState(1008001316) || this.GetAddState(1008001317) || this.GetAddState(1008001318) || this.GetAddState(1008001319));
			}
			catch
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x06000F69 RID: 3945 RVA: 0x001932A0 File Offset: 0x001914A0
		public void UpdateHonor()
		{
			try
			{
				int num = this.get_HonorID(this.UserName, 3);
				bool flag = num == 0;
				if (flag)
				{
					num = this.get_HonorID(this.UserName, 2);
					bool flag2 = num == 0;
					if (flag2)
					{
						num = this.get_HonorID(this.UserName, 1);
					}
				}
				bool flag3 = num == 0;
				if (flag3)
				{
					this.FLD_HonorID = 0;
					this.HonorID_ = 0;
				}
				else
				{
					this.HonorID_ = num;
					bool flag4 = num < 1008001250;
					if (flag4)
					{
						this.FLD_HonorID = num - 1008001099;
					}
					else
					{
						this.FLD_HonorID = num - 1008001049;
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000F6A RID: 3946 RVA: 0x0019335C File Offset: 0x0019155C
		public void UpdateMartialArtsAndStatus()
		{
			int num = 0;
			bool flag = false;
			bool flag2 = false;
			bool flag3 = (this.Player_Zx == 1 && this.TitleDrug.ContainsKey(1008001042)) || (this.Player_Zx == 2 && this.TitleDrug.ContainsKey(1008001043));
			if (flag3)
			{
				flag = true;
			}
			bool flag4 = (this.Player_Zx == 1 && this.TitleDrug.ContainsKey(1008002376)) || (this.Player_Zx == 2 && this.TitleDrug.ContainsKey(1008002377));
			if (flag4)
			{
				flag2 = true;
			}
			bool flag5 = (double)this.Player_WuXun > World.Wxlever[8] && flag2;
			if (flag5)
			{
				this.VoHuanGiaiDoan = 9;
			}
			else
			{
				bool flag6 = (double)this.Player_WuXun > World.Wxlever[7] && flag;
				if (flag6)
				{
					this.VoHuanGiaiDoan = 8;
				}
				else
				{
					bool flag7 = (double)this.Player_WuXun > World.Wxlever[6];
					if (flag7)
					{
						this.VoHuanGiaiDoan = 7;
					}
					else
					{
						bool flag8 = (double)this.Player_WuXun > World.Wxlever[5];
						if (flag8)
						{
							this.VoHuanGiaiDoan = 6;
						}
						else
						{
							bool flag9 = (double)this.Player_WuXun > World.Wxlever[4];
							if (flag9)
							{
								this.VoHuanGiaiDoan = 5;
							}
							else
							{
								bool flag10 = (double)this.Player_WuXun > World.Wxlever[3];
								if (flag10)
								{
									this.VoHuanGiaiDoan = 4;
								}
								else
								{
									bool flag11 = (double)this.Player_WuXun > World.Wxlever[2];
									if (flag11)
									{
										this.VoHuanGiaiDoan = 3;
									}
									else
									{
										bool flag12 = (double)this.Player_WuXun > World.Wxlever[1];
										if (flag12)
										{
											this.VoHuanGiaiDoan = 2;
										}
										else
										{
											bool flag13 = (double)this.Player_WuXun > World.Wxlever[0];
											if (flag13)
											{
												this.VoHuanGiaiDoan = 1;
											}
										}
									}
								}
							}
						}
					}
				}
			}
			try
			{
				this.UpdateVoHuanEffect();
				num = 1;
				SendingClass sendingClass = new SendingClass();
				sendingClass.Write2(this.Player_Level);
				sendingClass.Write2(this.FLD_Tam + this.FLD_TrangBi_ThemVao_Tam);
				sendingClass.Write2(this.FLD_Luc + this.FLD_TrangBi_ThemVao_Luc);
				sendingClass.Write2(this.FLD_The + this.FLD_TrangBi_ThemVao_The);
				sendingClass.Write2(this.FLD_Than + this.FLD_TrangBi_ThemVao_Than);
				sendingClass.Write2(0);
				sendingClass.Write2(this.FLD_NhanVatCoBan_CongKich);
				sendingClass.Write2(this.FLD_NhanVatCoBan_PhongNguNew);
				sendingClass.Write2(this.FLD_NhanVatCoBan_TrungDich);
				sendingClass.Write2(this.FLD_NhanVatCoBan_NeTranh);
				sendingClass.Write2(this.Player_Qigong_point);
				Converter.ToString(sendingClass.ToArray3());
				num = 2;
				for (int i = 0; i < 15; i++)
				{
					bool flag14 = i < 12;
					if (flag14)
					{
						sendingClass.Write2(this.KhiCong[i].KhiCongID);
						bool flag15 = this.KhiCong[i].KhiCongID != 0;
						if (flag15)
						{
							bool flag16 = this.KhiCong[i].KhiCong_SoLuong != 0;
							if (flag16)
							{
								int num2 = this.KhiCong[i].KhiCong_SoLuong + (int)this.NhanChiSo_KhiCong_TuTrangBi(i, this.Player_Job) + (int)this.Total_Player_Bonus_Qigong;
								bool flag17 = num2 != 0 && num2 > World.GioiHanKhiCongDiemSo;
								if (flag17)
								{
									num2 = World.GioiHanKhiCongDiemSo;
								}
								sendingClass.Write2(num2);
							}
							else
							{
								sendingClass.Write2(0);
							}
						}
						else
						{
							sendingClass.Write2(0);
						}
					}
					else
					{
						sendingClass.Write4(0);
					}
				}
				num = 3;
				sendingClass.Write2(0);
				for (int j = 0; j < 32; j++)
				{
					bool flag18 = this.VoCongMoi[0, j] != null;
					if (flag18)
					{
						sendingClass.Write4(this.VoCongMoi[0, j].FLD_PID);
					}
					else
					{
						sendingClass.Write4(0);
					}
				}
				for (int k = 0; k < 28; k++)
				{
					bool flag19 = this.VoCongMoi[1, k] != null;
					if (flag19)
					{
						sendingClass.Write4(this.VoCongMoi[1, k].FLD_PID);
					}
					else
					{
						sendingClass.Write4(0);
					}
				}
				sendingClass.Write4(0);
				for (int l = 0; l < 15; l++)
				{
					bool flag20 = this.VoCongMoi[2, l] != null;
					if (flag20)
					{
						sendingClass.Write4(this.VoCongMoi[2, l].FLD_PID);
					}
					else
					{
						sendingClass.Write4(0);
					}
				}
				num = 4;
				for (int m = 0; m < 32; m++)
				{
					bool flag21 = this.VoCongMoi[0, m] != null;
					if (flag21)
					{
						sendingClass.Write2(this.VoCongMoi[0, m].VoCong_DangCap);
					}
					else
					{
						sendingClass.Write2(0);
					}
				}
				for (int n = 0; n < 28; n++)
				{
					bool flag22 = this.VoCongMoi[1, n] != null;
					if (flag22)
					{
						sendingClass.Write2(this.VoCongMoi[1, n].VoCong_DangCap);
					}
					else
					{
						sendingClass.Write2(0);
					}
				}
				for (int num3 = 0; num3 < 16; num3++)
				{
					bool flag23 = this.VoCongMoi[2, num3] != null;
					if (flag23)
					{
						sendingClass.Write2(this.VoCongMoi[2, num3].VoCong_DangCap);
					}
					else
					{
						sendingClass.Write2(0);
					}
				}
				num = 5;
				for (int num4 = 0; num4 < 32; num4++)
				{
					bool flag24 = this.VoCongMoi[0, num4] != null;
					if (flag24)
					{
						sendingClass.Write2(this.VoCongMoi[0, num4].FLD_VoCongToiCaoDangCap);
					}
					else
					{
						sendingClass.Write2(0);
					}
				}
				for (int num5 = 0; num5 < 28; num5++)
				{
					bool flag25 = this.VoCongMoi[1, num5] != null;
					if (flag25)
					{
						sendingClass.Write2(this.VoCongMoi[1, num5].FLD_VoCongToiCaoDangCap);
					}
					else
					{
						sendingClass.Write2(0);
					}
				}
				for (int num6 = 0; num6 < 16; num6++)
				{
					bool flag26 = this.VoCongMoi[2, num6] != null;
					if (flag26)
					{
						sendingClass.Write2(this.VoCongMoi[2, num6].FLD_VoCongToiCaoDangCap);
					}
					else
					{
						sendingClass.Write2(0);
					}
				}
				num = 6;
				bool flag27 = this.VoCongMoi[2, 16] != null;
				if (flag27)
				{
					sendingClass.Write4(this.VoCongMoi[2, 16].FLD_PID);
				}
				else
				{
					sendingClass.Write4(0);
				}
				bool flag28 = this.VoCongMoi[2, 17] != null;
				if (flag28)
				{
					sendingClass.Write4(this.VoCongMoi[2, 17].FLD_PID);
				}
				else
				{
					sendingClass.Write4(1);
				}
				num = 7;
				Converter.ToString(sendingClass.ToArray3());
				sendingClass.Write4((int)this.Total_DefSkill);
				bool flag29 = this.Player_WuXun < 1500000;
				if (flag29)
				{
					bool addState = this.GetAddState(1008001042);
					if (addState)
					{
						this.AppendStatusList[1008001042].ThoiGianKetThucSuKien(0);
					}
					bool addState2 = this.GetAddState(1008001043);
					if (addState2)
					{
						this.AppendStatusList[1008001043].ThoiGianKetThucSuKien(0);
					}
				}
				sendingClass.Write4(this.Player_WuXun);
				sendingClass.Write4(this.NhanVatThienVaAc);
				sendingClass.Write4(this.Player_Job);
				sendingClass.Write4(100);
				sendingClass.Write2(1);
				num = 8;
				Converter.ToString(sendingClass.ToArray3());
				bool flag30 = this.ThangThienKhiCong != null && this.ThangThienKhiCong.Count > 0;
				if (flag30)
				{
					foreach (X_Thang_Thien_Khi_Cong_Loai x_Thang_Thien_Khi_Cong_Loai in this.ThangThienKhiCong.Values)
					{
						sendingClass.Write2(x_Thang_Thien_Khi_Cong_Loai.KhiCongID);
						bool flag31 = x_Thang_Thien_Khi_Cong_Loai.KhiCong_SoLuong != 0;
						if (flag31)
						{
							int num7 = x_Thang_Thien_Khi_Cong_Loai.KhiCong_SoLuong + (int)this.NhanGiaTri_TangRieng_CuaKhiCong(x_Thang_Thien_Khi_Cong_Loai.KhiCongID) + (int)this.Total_Player_Bonus_Qigong;
							bool flag32 = num7 != 0 && num7 > World.GioiHanKhiCongDiemSo;
							if (flag32)
							{
								num7 = World.GioiHanKhiCongDiemSo;
							}
							sendingClass.Write2(num7);
						}
						else
						{
							sendingClass.Write2(0);
						}
					}
					for (int num8 = 0; num8 < 20 - this.ThangThienKhiCong.Count; num8++)
					{
						sendingClass.Write4(0);
					}
				}
				else
				{
					for (int num9 = 0; num9 < 20; num9++)
					{
						sendingClass.Write4(0);
					}
				}
				sendingClass.Write2(0);
				num = 9;
				for (int num10 = 1; num10 < 32; num10++)
				{
					bool flag33 = this.VoCongMoi[3, num10] != null;
					if (flag33)
					{
						sendingClass.Write4(this.VoCongMoi[3, num10].FLD_PID);
						sendingClass.Write4(this.VoCongMoi[3, num10].VoCong_DangCap);
					}
					else
					{
						sendingClass.Write4(0);
						sendingClass.Write4(0);
					}
				}
				num = 10;
				sendingClass.Write4(this.ThangThienVoCong_DiemSo);
				for (int num11 = 0; num11 < 15; num11++)
				{
					bool flag34 = num11 < 12;
					if (flag34)
					{
						bool flag35 = this.KhiCong[num11].KhiCongID != 0;
						if (flag35)
						{
							sendingClass.Write((int)((byte)this.KhiCong[num11].KhiCong_SoLuong));
						}
						else
						{
							sendingClass.Write(0);
						}
					}
					else
					{
						sendingClass.Write(0);
					}
				}
				num = 11;
				bool flag36 = this.ThangThienKhiCong != null && this.ThangThienKhiCong.Count > 0;
				if (flag36)
				{
					foreach (X_Thang_Thien_Khi_Cong_Loai x_Thang_Thien_Khi_Cong_Loai2 in this.ThangThienKhiCong.Values)
					{
						sendingClass.Write((int)((byte)x_Thang_Thien_Khi_Cong_Loai2.KhiCong_SoLuong));
					}
					for (int num12 = 0; num12 < 19 - this.ThangThienKhiCong.Count; num12++)
					{
						sendingClass.Write(0);
					}
				}
				else
				{
					for (int num13 = 0; num13 < 19; num13++)
					{
						sendingClass.Write(0);
					}
				}
				num = 12;
				sendingClass.Write2(0);
				Converter.ToString(sendingClass.ToArray3());
				int num14 = (int)((double)(this.FLD_Tam + this.FLD_TrangBi_ThemVao_Tam + this.FLD_Luc + this.FLD_TrangBi_ThemVao_Luc + this.FLD_The + this.FLD_TrangBi_ThemVao_The + this.FLD_Than + this.FLD_TrangBi_ThemVao_Than) * 0.5);
				sendingClass.Write4(num14);
				sendingClass.Write4(num14);
				Converter.ToString(sendingClass.ToArray3());
				sendingClass.Write4((int)(this.Total_SkillATK * 100.000000001));
				sendingClass.Write4(this.Player_VoHoang);
				sendingClass.Write2(this.NhanVat_ThemVao_PVPChienLuc);
				Converter.ToString(sendingClass.ToArray3());
				sendingClass.Write2(this.Player_ThemVoHuan_MoiNgay);
				sendingClass.Write2(this.MatDi_VoHuan);
				sendingClass.Write2((int)this.NhanVat_CongKich_QuaiVat);
				sendingClass.Write2((int)this.NhanVat_PhongThu_QuaiVat);
				sendingClass.Write2(0);
				bool flag37 = this.Player_Job == 13;
				if (flag37)
				{
					for (int num15 = 5; num15 < 23; num15++)
					{
						bool flag38 = this.VoCongMoi[1, num15] != null;
						if (flag38)
						{
							sendingClass.Write4(this.VoCongMoi[1, num15].FLD_PID);
							sendingClass.Write4(this.VoCongMoi[1, num15].VoCong_DangCap);
							sendingClass.Write4(this.VoCongMoi[1, num15].FLD_VoCongToiCaoDangCap);
						}
						else
						{
							sendingClass.Write4(0);
							sendingClass.Write4(0);
							sendingClass.Write4(0);
						}
					}
					sendingClass.Write2(this.ThanNuVoCongDiemSo);
				}
				num = 13;
				Converter.ToString(sendingClass.ToArray3());
				bool flag39 = this.Client != null;
				if (flag39)
				{
					this.Client.SendPak(sendingClass, 27392, this.CharacterFullServerID);
				}
			}
			catch (Exception ex)
			{
				logo.FileTxtLog(string.Concat(new object[] { "UpdateMartialArtsAndStatuserror[", this.Userid, "]-[", this.UserName, "][", num, "]", ex.Message }));
				Form1.WriteLine(1, string.Concat(new string[] { "UpdateMartialArtsAndStatuserror[", this.Userid, "]-[", this.UserName, "] ", ex.Message }));
			}
		}

		// Token: 0x06000F6B RID: 3947 RVA: 0x001941B4 File Offset: 0x001923B4
		public int CalculateTheDailyAmountOfMartialArts(int int_109)
		{
			bool flag = this.NhanVatToaDo_BanDo != 101 && this.NhanVatToaDo_BanDo != 201 && this.NhanVatToaDo_BanDo != 301 && this.NhanVatToaDo_BanDo != 1001 && this.NhanVatToaDo_BanDo != 1101;
			int num;
			if (flag)
			{
				bool flag2 = World.week != 0 && World.week != 6;
				if (flag2)
				{
					bool flag3 = int_109 < 2;
					if (flag3)
					{
						num = 0;
					}
					else
					{
						switch (int_109)
						{
						case 2:
							num = World.GioiHanVoHuanMoiNgay_Cap2;
							break;
						case 3:
							num = World.GioiHanVoHuanMoiNgay_Cap3;
							break;
						case 4:
							num = World.GioiHanVoHuanMoiNgay_Cap4;
							break;
						case 5:
							num = World.GioiHanVoHuanMoiNgay_Cap5;
							break;
						case 6:
							num = World.GioiHanVoHuanMoiNgay_Cap6;
							break;
						case 7:
							num = World.GioiHanVoHuanMoiNgay_Cap7;
							break;
						case 8:
							num = World.GioiHanVoHuanMoiNgay_Cap8;
							break;
						case 9:
							num = World.GioiHanVoHuanMoiNgay_Cap9;
							break;
						case 10:
							num = World.GioiHanVoHuanMoiNgay_Cap10;
							break;
						default:
							num = 0;
							break;
						}
					}
				}
				else
				{
					num = World.LuongVoHuan_CuoiTuan;
				}
			}
			else
			{
				num = 1000000;
			}
			return num;
		}

		// Token: 0x06000F6C RID: 3948 RVA: 0x001942E0 File Offset: 0x001924E0
		public int GetWuxunDaily(int joblevel)
		{
			return World.Reset_VoHuan_NhanDuoc_MoiNgay;
		}

		// Token: 0x06000F6D RID: 3949 RVA: 0x001942F8 File Offset: 0x001924F8
		public void GuiDi_NhiemVu_VatPham_List()
		{
			try
			{
				using (SendingClass sendingClass = new SendingClass())
				{
					sendingClass.Write4(36);
					for (int i = 0; i < 36; i++)
					{
						sendingClass.Write4(i);
						sendingClass.Write4(0);
						sendingClass.Write4(this.NhiemVu_VatPham[i].VatPham_ID);
						sendingClass.Write4(0);
						sendingClass.Write4(this.NhiemVu_VatPham[i].VatPhamSoLuong);
					}
					bool flag = this.Client != null;
					if (flag)
					{
						this.Client.SendPak(sendingClass, 33024, this.CharacterFullServerID);
					}
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, string.Concat(new string[]
				{
					"GuiDi_NhiemVu_VatPham_Listerror![",
					this.Userid,
					"]-[",
					this.UserName,
					"]",
					(ex != null) ? ex.ToString() : null
				}));
			}
		}

		// Token: 0x06000F6E RID: 3950 RVA: 0x00194414 File Offset: 0x00192614
		public void KhoiTaoTuiNgungThanChau_BaoBoc()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("AA5522022C0171001402ABFB010000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000055AA");
			byte[] array = Converter.hexStringToByte(stringBuilder.ToString());
			Buffer.BlockCopy(BitConverter.GetBytes(this.CharacterFullServerID), 0, array, 4, 2);
			bool flag = this.Client != null;
			if (flag)
			{
				this.Client.Send_Map_Data(array, array.Length);
			}
		}

		// Token: 0x06000F6F RID: 3951 RVA: 0x00194474 File Offset: 0x00192674
		public void KhoiTaoAoChang_HanhLy()
		{
			SendingClass sendingClass = new SendingClass();
			sendingClass.Write4(169);
			sendingClass.Write4(1);
			Converter.ToString(sendingClass.ToArray3());
			for (int i = 0; i < 96; i++)
			{
				bool flag = Buffer.ToInt32(this.AoChang_HanhLy[i].VatPhamSoLuong, 0) == 0;
				if (flag)
				{
					this.AoChang_HanhLy[i].VatPham_byte = new byte[World.KichThuoc_Cua1VatPham_TrongDatabase];
					sendingClass.Write(new byte[World.KichThuoc_Cua1VatPham], 0, World.KichThuoc_Cua1VatPham);
				}
				else
				{
					sendingClass.Write(this.AoChang_HanhLy[i].GetByte(), 0, World.KichThuoc_Cua1VatPham);
				}
			}
			Converter.ToString(sendingClass.ToArray3());
			bool flag2 = this.Client != null;
			if (flag2)
			{
				this.Client.SendPak(sendingClass, 40448, this.CharacterFullServerID);
			}
		}

		// Token: 0x06000F70 RID: 3952 RVA: 0x0019455C File Offset: 0x0019275C
		public void Update_Item_In_Bag()
		{
			try
			{
				int num = 0;
				SendingClass sendingClass = new SendingClass();
				sendingClass.Write1(1);
				sendingClass.Write4(2);
				Converter.ToString(sendingClass.ToArray3());
				List<long> list = new List<long>();
				for (int i = 0; i < 96; i++)
				{
					bool flag = this.Item_In_Bag[i].GetVatPham_ID != 0L;
					if (flag)
					{
						bool flag2 = !list.Contains(this.Item_In_Bag[i].GetItemGlobal_ID);
						if (flag2)
						{
							list.Add(this.Item_In_Bag[i].GetItemGlobal_ID);
						}
						else
						{
							Form1.WriteLine(100, string.Concat(new string[]
							{
								"Vật phẩm trùng![",
								this.Userid,
								"]-[",
								this.UserName,
								"][tại vị trí " + i.ToString() + "]"
							}));
							string text = string.Concat(new string[]
							{
								"UserID:[",
								this.Userid,
								"] UserName:[",
								this.UserName,
								"] UserIP:[",
								this.Client.ToString(),
								"] UserMac:[",
								this.UserMac,
								"] Lý Do:[Update_Item_In_Bag : Phát hiện item trùng seri]"
							});
							logo.log_BanUser(text);
							this.Item_In_Bag[i].VatPham_byte = new byte[73];
						}
					}
					bool flag3 = BitConverter.ToInt32(this.Item_In_Bag[i].VatPhamSoLuong, 0) == 0;
					if (flag3)
					{
						this.Item_In_Bag[i].VatPham_byte = new byte[73];
					}
					else
					{
						this.KiemTraVatPhamHeThong("EquipmentBarPackage", ref this.Item_In_Bag[i]);
						this.ControlOptionsItem(this.Item_In_Bag[i]);
					}
					bool flag4 = this.Item_In_Bag[i].FLD_FJ_TrungCapPhuHon <= 22 && this.Item_In_Bag[i].FLD_FJ_TrungCapPhuHon >= 21 && this.Item_In_Bag[i].FLD_FJ_LowSoul > 0;
					if (flag4)
					{
						this.Item_In_Bag[i].Vat_Pham_Trung_Cap_Phu_Hon_ThemVao_ThucTinh = this.Item_In_Bag[i].FLD_FJ_TrungCapPhuHon - 20;
					}
					sendingClass.Write(this.Item_In_Bag[i].GetByte(), 0, 96);
				}
				Converter.ToString(sendingClass.ToArray3());
				bool flag5 = this.Client != null;
				if (flag5)
				{
					this.Client.SendPak(sendingClass, 28928, this.CharacterFullServerID);
				}
				list.Clear();
				bool flag6 = num == 1;
				if (flag6)
				{
					RxjhClass.BanUserAccount(this.Userid);
					string text2 = string.Concat(new string[]
					{
						"UserID:[",
						this.Userid,
						"] UserName:[",
						this.UserName,
						"] UserIP:[",
						this.Client.ToString(),
						"] UserMac:[",
						this.UserMac,
						"] Lý Do:[Update_Item_In_Bag : Phát hiện item trùng seri]"
					});
					logo.log_BanUser(text2);
					bool flag7 = this.Client != null;
					if (flag7)
					{
						this.Client.Dispose();
						Form1.WriteLine(100, string.Concat(new string[] { "Disconnected![", this.Userid, "]-[", this.UserName, "][Mã dis 68]" }));
						logo.logdis(string.Concat(new string[] { "Disconnected![", this.Userid, "]-[", this.UserName, "][Mã dis 68]" }));
					}
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06000F71 RID: 3953 RVA: 0x0019491C File Offset: 0x00192B1C
		public void KhoiTaoChungToiDa_TrangBiVatPham()
		{
			try
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("AA55920CA100A000900F01000000A10000006B6974747900000000000000000000000000000000000000000000000000000000000000000000000C00000001010000010001000000000000000101160D93430000704123A27744650000000000000000000000000000000000000000000000000000000000000001000000000000000000000000000000020000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000001730160500000000610B9306000000000100000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000055AA");
				byte[] array = Converter.hexStringToByte(stringBuilder.ToString());
				byte[] bytes = Encoding.Default.GetBytes(this.UserName);
				Buffer.BlockCopy(bytes, 0, array, 18, bytes.Length);
				Buffer.BlockCopy(BitConverter.GetBytes(this.NhanVatToaDo_X), 0, array, 78, 4);
				Buffer.BlockCopy(BitConverter.GetBytes(this.NhanVatToaDo_Z), 0, array, 82, 4);
				Buffer.BlockCopy(BitConverter.GetBytes(this.NhanVatToaDo_Y), 0, array, 86, 4);
				Buffer.BlockCopy(BitConverter.GetBytes(this.NhanVatToaDo_BanDo), 0, array, 90, 2);
				Buffer.BlockCopy(BitConverter.GetBytes(this.CharacterFullServerID), 0, array, 4, 2);
				Buffer.BlockCopy(BitConverter.GetBytes(this.CharacterFullServerID), 0, array, 14, 2);
				Buffer.BlockCopy(BitConverter.GetBytes(this.Player_Zx), 0, array, 49, 1);
				Buffer.BlockCopy(BitConverter.GetBytes(this.Player_Level), 0, array, 51, 1);
				Buffer.BlockCopy(BitConverter.GetBytes(this.Player_Job_leve), 0, array, 53, 1);
				Buffer.BlockCopy(BitConverter.GetBytes(this.Player_Job), 0, array, 55, 1);
				bool flag = this.GangId != 0;
				if (flag)
				{
					byte[] bytes2 = BitConverter.GetBytes(this.GangId);
					Buffer.BlockCopy(bytes2, 0, array, 34, bytes2.Length);
					byte[] bytes3 = Encoding.Default.GetBytes(this.GangName);
					Buffer.BlockCopy(bytes3, 0, array, 38, bytes3.Length);
					Buffer.BlockCopy(BitConverter.GetBytes(this.GangCharacterLevel), 0, array, 53, 1);
					bool flag2 = this.GangBadge != null;
					if (flag2)
					{
						Buffer.BlockCopy(BitConverter.GetBytes(World.ServerGroupID), 0, array, 54, 1);
					}
				}
				Buffer.BlockCopy(BitConverter.GetBytes(this.NewCharacterTemplate.MauToc), 0, array, 57, 2);
				Buffer.BlockCopy(BitConverter.GetBytes(this.NewCharacterTemplate.KieuToc), 0, array, 59, 2);
				Buffer.BlockCopy(BitConverter.GetBytes((short)this.NewCharacterTemplate.GioiTinh), 0, array, 61, 1);
				Buffer.BlockCopy(this.CharacterNameTemplate, 0, array, 102, 48);
				for (int i = 0; i < 15; i++)
				{
					bool flag3 = BitConverter.ToInt32(this.Item_Wear[i].VatPhamSoLuong, 0) == 0;
					if (flag3)
					{
						this.Item_Wear[i].VatPham_byte = new byte[73];
					}
					bool flag4 = this.Item_Wear[i].FLD_FJ_TrungCapPhuHon <= 22 && this.Item_Wear[i].FLD_FJ_TrungCapPhuHon >= 21 && this.Item_Wear[i].FLD_FJ_LowSoul > 0;
					if (flag4)
					{
						this.Item_Wear[i].Vat_Pham_Trung_Cap_Phu_Hon_ThemVao_ThucTinh = this.Item_Wear[i].FLD_FJ_TrungCapPhuHon - 20;
					}
					Buffer.BlockCopy(this.Item_Wear[i].GetByte(), 0, array, 154 + i * World.KichThuoc_Cua1VatPham, World.KichThuoc_Cua1VatPham);
				}
				for (int j = 0; j < 15; j++)
				{
					bool flag5 = BitConverter.ToInt32(this.ThietBiPhuTro[j].VatPhamSoLuong, 0) == 0;
					if (flag5)
					{
						this.ThietBiPhuTro[j].VatPham_byte = new byte[73];
					}
					Buffer.BlockCopy(this.ThietBiPhuTro[j].GetByte(), 0, array, 1594 + j * World.KichThuoc_Cua1VatPham, World.KichThuoc_Cua1VatPham);
				}
				bool flag6 = BitConverter.ToInt32(this.Item_Wear[15].VatPhamSoLuong, 0) != 0;
				if (flag6)
				{
					Buffer.BlockCopy(this.Item_Wear[15].GetByte(), 0, array, 3034, World.KichThuoc_Cua1VatPham);
				}
				for (int k = 0; k < 6; k++)
				{
					bool flag7 = BitConverter.ToInt32(this.ThietBiTab3[k].VatPhamSoLuong, 0) == 0;
					if (flag7)
					{
						this.ThietBiTab3[k].VatPham_byte = new byte[73];
					}
					bool flag8 = k < 3;
					if (flag8)
					{
						Buffer.BlockCopy(this.ThietBiTab3[k].GetByte(), 0, array, 3898 - k * World.KichThuoc_Cua1VatPham, World.KichThuoc_Cua1VatPham);
					}
					else
					{
						bool flag9 = k == 3;
						if (flag9)
						{
							Buffer.BlockCopy(this.ThietBiTab3[k].GetByte(), 0, array, 3130 + k * World.KichThuoc_Cua1VatPham, World.KichThuoc_Cua1VatPham);
						}
						else
						{
							bool flag10 = k == 4;
							if (flag10)
							{
								Buffer.BlockCopy(this.ThietBiTab3[k].GetByte(), 0, array, 3226 + k * World.KichThuoc_Cua1VatPham, World.KichThuoc_Cua1VatPham);
							}
							else
							{
								Buffer.BlockCopy(this.ThietBiTab3[k].GetByte(), 0, array, 3034 + k * World.KichThuoc_Cua1VatPham, World.KichThuoc_Cua1VatPham);
							}
						}
					}
					Converter.ToString(array);
				}
				Buffer.BlockCopy(BitConverter.GetBytes(this.CharacterFullServerID), 0, array, 4, 2);
				bool flag11 = this.Client != null;
				if (flag11)
				{
					this.Client.SendMultiplePackage(array, array.Length);
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, string.Concat(new string[] { "KhoiTaoBanDau_ChungToiDa_TrangBiVatPhamerror[", this.Userid, "]-[", this.UserName, "]", ex.Message }));
			}
		}

		// Token: 0x06000F72 RID: 3954 RVA: 0x00194E94 File Offset: 0x00193094
		public void UpdateProductionSystem()
		{
			List<int> cheTaoVatPhamDanhSachClass = X_Che_Tac_Vat_Pham_Loai.GetCheTaoVatPhamDanhSachClass(this.FLD_LoaiSanXuat, this.FLD_LevelSanXuat);
			bool flag = this.GMMode != 0;
			if (flag)
			{
				this.GameMessage(string.Concat(new object[] { "FLD_LoaiSanXuat : ", this.FLD_LoaiSanXuat, " | FLD_LevelSanXuat : ", this.FLD_LevelSanXuat }), 7, "");
				this.GameMessage("list.Count : " + cheTaoVatPhamDanhSachClass.Count.ToString(), 7, "");
			}
			bool flag2 = cheTaoVatPhamDanhSachClass != null && cheTaoVatPhamDanhSachClass.Count > 0;
			if (flag2)
			{
				SendingClass sendingClass = new SendingClass();
				sendingClass.Write2(cheTaoVatPhamDanhSachClass.Count);
				foreach (int num in cheTaoVatPhamDanhSachClass)
				{
					sendingClass.Write8((long)num);
					sendingClass.Write4(10000);
					sendingClass.Write2(0);
					sendingClass.Write2(1);
					sendingClass.Write2(1);
					sendingClass.Write2(this.FLD_LoaiSanXuat);
				}
				bool flag3 = this.Client != null;
				if (flag3)
				{
					this.Client.SendPak(sendingClass, 13079, this.CharacterFullServerID);
				}
			}
		}

		// Token: 0x06000F73 RID: 3955 RVA: 0x00195004 File Offset: 0x00193204
		public void UpdateCoupleSystem(int int_109, string string_11, string string_12, int int_110, DateTime dateTime_3)
		{
			byte[] array = Converter.hexStringToByte("AA558E00A6007C17800001000000714C7E0000000000C4687E0000000000BDD600000000000000000000000000B7709C000000000000AC89014D00000000AC89014D040000002330000002D0A9B77406000000000000A59D0300CB1C0A4D00000000010000000000000000000000000000000000000000000000000000000000000000000000001F86A3000000000000568055AA");
			DateTime dateTime = new DateTime(1970, 1, 1, 8, 0, 0);
			Buffer.BlockCopy(BitConverter.GetBytes(int_109), 0, array, 10, 2);
			byte[] bytes = Encoding.Default.GetBytes(string_11);
			Buffer.BlockCopy(bytes, 0, array, 30, bytes.Length);
			bool flag = int_110 == 0;
			if (flag)
			{
				Buffer.BlockCopy(BitConverter.GetBytes(int_110), 0, array, 58, 4);
				Buffer.BlockCopy(BitConverter.GetBytes(0), 0, array, 62, 4);
			}
			else
			{
				Buffer.BlockCopy(BitConverter.GetBytes(1), 0, array, 58, 4);
				Buffer.BlockCopy(BitConverter.GetBytes((int)DateTime.Now.AddMinutes((double)(int_110 - 4320 - 5760)).Subtract(dateTime).TotalSeconds), 0, array, 62, 4);
			}
			Buffer.BlockCopy(BitConverter.GetBytes(this.FLD_loveDegreeLevel), 0, array, 66, 4);
			Buffer.BlockCopy(BitConverter.GetBytes(this.FLD_Couple_Love), 0, array, 70, 4);
			bool flag2 = this.WhetherMarried == 1;
			if (flag2)
			{
				Buffer.BlockCopy(BitConverter.GetBytes(1), 0, array, 74, 1);
			}
			else
			{
				Buffer.BlockCopy(BitConverter.GetBytes(0), 0, array, 74, 1);
			}
			Buffer.BlockCopy(BitConverter.GetBytes((int)this.FLD_NgayKiNiemKetHon.Subtract(dateTime).TotalSeconds), 0, array, 90, 4);
			bool flag3 = string_12.Length != 0;
			if (flag3)
			{
				byte[] bytes2 = Encoding.Default.GetBytes(string_12);
				Buffer.BlockCopy(bytes2, 0, array, 102, bytes2.Length);
			}
			Buffer.BlockCopy(BitConverter.GetBytes(this.CharacterFullServerID), 0, array, 4, 2);
			bool flag4 = this.Client != null;
			if (flag4)
			{
				this.Client.SendMultiplePackage(array, array.Length);
			}
		}

		// Token: 0x06000F74 RID: 3956 RVA: 0x001951D0 File Offset: 0x001933D0
		public void StoredProcedureForSavingCharacterData()
		{
			bool flag = this.UserName.Length != 0;
			if (flag)
			{
				try
				{
					SqlParameter[] array = new SqlParameter[]
					{
						SqlDBA.MakeInParam("@id", SqlDbType.VarChar, 20, this.Userid),
						SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 20, this.UserName),
						SqlDBA.MakeInParam("@level", SqlDbType.Int, 0, this.Player_Level),
						SqlDBA.MakeInParam("@strFace", SqlDbType.VarBinary, 20, this.NewCharacterTemplate.CharacterTemplate_byte),
						SqlDBA.MakeInParam("@job", SqlDbType.Int, 0, this.Player_Job),
						SqlDBA.MakeInParam("@exp", SqlDbType.VarChar, 50, this.CharacterExperience),
						SqlDBA.MakeInParam("@zx", SqlDbType.Int, 0, this.Player_Zx),
						SqlDBA.MakeInParam("@job_level", SqlDbType.Int, 0, this.Player_Job_leve),
						SqlDBA.MakeInParam("@reborn", SqlDbType.Int, 0, this.Player_Reborn),
						SqlDBA.MakeInParam("@x", SqlDbType.Float, 0, this.NhanVatToaDo_X),
						SqlDBA.MakeInParam("@y", SqlDbType.Float, 0, this.NhanVatToaDo_Y),
						SqlDBA.MakeInParam("@z", SqlDbType.Float, 0, this.NhanVatToaDo_Z),
						SqlDBA.MakeInParam("@menow", SqlDbType.Int, 0, this.NhanVatToaDo_BanDo),
						SqlDBA.MakeInParam("@money", SqlDbType.VarChar, 0, this.Player_Money),
						SqlDBA.MakeInParam("@moneyx", SqlDbType.VarChar, 0, this.Player_MoneyX),
						SqlDBA.MakeInParam("@hp", SqlDbType.Int, 0, this.NhanVat_HP),
						SqlDBA.MakeInParam("@mp", SqlDbType.Int, 0, this.NhanVat_MP),
						SqlDBA.MakeInParam("@sp", SqlDbType.Int, 0, this.NhanVat_SP),
						SqlDBA.MakeInParam("@tsadd_at", SqlDbType.VarChar, 0, this.NhanVat_TrungSinh_ThemVao_AT),
						SqlDBA.MakeInParam("@tsadd_df", SqlDbType.VarChar, 0, this.NhanVat_TrungSinh_ThemVao_DF),
						SqlDBA.MakeInParam("@tsadd_hp", SqlDbType.Int, 0, (int)this.NhanVat_TrungSinh_ThemVao_HP),
						SqlDBA.MakeInParam("@wx", SqlDbType.Int, 0, this.Player_WuXun),
						SqlDBA.MakeInParam("@se", SqlDbType.Int, 0, this.NhanVatThienVaAc),
						SqlDBA.MakeInParam("@point", SqlDbType.Int, 0, this.Player_Qigong_point),
						SqlDBA.MakeInParam("@strSkills", SqlDbType.VarBinary, 20, this.GetWgCodesbyte()),
						SqlDBA.MakeInParam("@strWearitem", SqlDbType.VarBinary, 5000, this.GetWEARITEMCodesbyte()),
						SqlDBA.MakeInParam("@strItem", SqlDbType.VarBinary, 8000, this.GetFLD_ITEMCodesbyte()),
						SqlDBA.MakeInParam("@strItemNTC", SqlDbType.VarBinary, 438, this.GetFLD_ITEM_NTCbyte()),
						SqlDBA.MakeInParam("@strFaskion", SqlDbType.VarBinary, 5082, this.GetFLD_FASHION_ITEMCodesbyte()),
						SqlDBA.MakeInParam("@strQusetItem", SqlDbType.VarBinary, 300, this.GetQuestITEMCodesbyte()),
						SqlDBA.MakeInParam("@strKongfu", SqlDbType.VarBinary, 768, this.GetFLD_KONGFUCodesbyte()),
						SqlDBA.MakeInParam("@strCtime", SqlDbType.VarBinary, 320, this.GetPersonalMedicinebyte()),
						SqlDBA.MakeInParam("@strDoors", SqlDbType.VarBinary, 1200, this.GetThoLinhPhubyte()),
						SqlDBA.MakeInParam("@strQuest", SqlDbType.VarBinary, 400, this.GetNhiemVubyte()),
						SqlDBA.MakeInParam("@fight_exp", SqlDbType.Int, 0, this.Player_ExpErience),
						SqlDBA.MakeInParam("@rwqg", SqlDbType.Int, 0, this.Character_KhinhCong),
						SqlDBA.MakeInParam("@NameType", SqlDbType.VarBinary, 48, this.CharacterNameTemplate),
						SqlDBA.MakeInParam("@zbver", SqlDbType.Int, 0, this.EquipmentDataVersion),
						SqlDBA.MakeInParam("@zzlx", SqlDbType.Int, 0, this.FLD_LoaiSanXuat),
						SqlDBA.MakeInParam("@zzsld", SqlDbType.Int, 0, this.FLD_TrinhDoSanXuat),
						SqlDBA.MakeInParam("@strCtimeNew", SqlDbType.VarBinary, 240, this.GetPersonalMedicineNewbyte()),
						SqlDBA.MakeInParam("@qlname", SqlDbType.VarChar, 20, this.FLD_Couple),
						SqlDBA.MakeInParam("@qlaqd", SqlDbType.Int, 0, this.FLD_Couple_Love),
						SqlDBA.MakeInParam("@qljzname", SqlDbType.VarChar, 0, this.FLD_CoupleRing),
						SqlDBA.MakeInParam("@maritalstatus", SqlDbType.Int, 0, this.GiaiTruQuanHe_Countdown),
						SqlDBA.MakeInParam("@maried", SqlDbType.Int, 0, this.WhetherMarried),
						SqlDBA.MakeInParam("@loveword", SqlDbType.VarChar, 50, this.NhanCuoiKhacChu),
						SqlDBA.MakeInParam("@strStSkills", SqlDbType.VarBinary, 64, this.GetThangThienKhiCongCodesbyte()),
						SqlDBA.MakeInParam("@strStKongfu", SqlDbType.VarBinary, 256, this.GetThangThienVoCongCodesbyte()),
						SqlDBA.MakeInParam("@stlilian", SqlDbType.Int, 0, this.ThangThienLichLuyen_KinhNghiem),
						SqlDBA.MakeInParam("@stwugongdian", SqlDbType.Int, 0, this.ThangThienVoCong_DiemSo),
						SqlDBA.MakeInParam("@chjh", SqlDbType.Int, 0, this.TitlePoints),
						SqlDBA.MakeInParam("@jhdate", SqlDbType.DateTime, 0, this.FLD_NgayKiNiemKetHon),
						SqlDBA.MakeInParam("@pvpiont", SqlDbType.Int, 0, this.FLD_PVP_Piont),
						SqlDBA.MakeInParam("@fbtime", SqlDbType.Int, 0, this.RemainingTimeOfTrainingMap),
						SqlDBA.MakeInParam("@hdtime", SqlDbType.Int, 0, this.ActivityMapRemainingTime),
						SqlDBA.MakeInParam("@lostwx", SqlDbType.Int, 0, this.MatDi_VoHuan),
						SqlDBA.MakeInParam("@getwx", SqlDbType.Int, 0, this.NhanVoHuan_MoiNgay),
						SqlDBA.MakeInParam("@mgchjh", SqlDbType.Int, 0, this.RoseTitlePoints),
						SqlDBA.MakeInParam("@mpgxd", SqlDbType.Int, 0, this.BangPhai_DoCongHien),
						SqlDBA.MakeInParam("@whtb", SqlDbType.Int, 0, this.Player_VoHoang),
						SqlDBA.MakeInParam("@strCHtime", SqlDbType.VarChar, 500, this.GetTitleDrugString()),
						SqlDBA.MakeInParam("@strStime", SqlDbType.VarBinary, 320, this.GetTimeMedicinebyte()),
						SqlDBA.MakeInParam("@snwugongdian", SqlDbType.Int, 0, this.ThanNuVoCongDiemSo),
						SqlDBA.MakeInParam("@config", SqlDbType.VarChar, 100, this.ClientSettings),
						SqlDBA.MakeInParam("@check_giftcode", SqlDbType.VarChar, 0, this.FLD_Check_GiftCode),
						SqlDBA.MakeInParam("@membervip", SqlDbType.Int, 0, this.FLD_Member_VIP),
						SqlDBA.MakeInParam("@vippoint", SqlDbType.Int, 0, this.FLD_VIP_Point),
						SqlDBA.MakeInParam("@fld_ctime_str", SqlDbType.VarChar, 0, this.GetPillHourString()),
						SqlDBA.MakeInParam("@action_in_day", SqlDbType.VarChar, 0, this.FLD_ActionInDay),
						SqlDBA.MakeInParam("@action_in_week", SqlDbType.VarChar, 0, this.FLD_ActionInWeek),
						SqlDBA.MakeInParam("@check_in_code", SqlDbType.VarChar, 0, this.FLD_CheckInCode),
						SqlDBA.MakeInParam("@buy_event_shop", SqlDbType.VarChar, 0, this.FLD_BuyEventShop),
						SqlDBA.MakeInParam("@fld_worldboss_point", SqlDbType.Int, 0, this.WorldBoss_Point),
						SqlDBA.MakeInParam("@fld_PkPoint", SqlDbType.Int, 0, this.Player_PkPoint),
						SqlDBA.MakeInParam("@fld_SafePoint", SqlDbType.Int, 0, this.Player_SafePoint),
						SqlDBA.MakeInParam("@fld_themwuxun_moingay", SqlDbType.Int, 0, this.Player_ThemVoHuan_MoiNgay),
						SqlDBA.MakeInParam("@fld_giamwuxun_moingay", SqlDbType.Int, 0, this.Player_GiamVoHuan_MoiNgay),
						SqlDBA.MakeInParam("@fld_nhiemvudatauid", SqlDbType.Int, 0, this.Player_NhiemVuDaTau_ID),
						SqlDBA.MakeInParam("@fld_nhiemvudataulevel", SqlDbType.Int, 0, this.Player_NhiemVuDaTau_Level),
						SqlDBA.MakeInParam("@fld_phtd_diemso", SqlDbType.Int, 0, this.Player_PhongHoThanDien_DiemSo),
						SqlDBA.MakeInParam("fld_diemhoangkim", SqlDbType.Int, 0, this.Player_DiemHoangKim)
					};
					World.SqlPool.Enqueue(new DbPoolClass
					{
						Conn = DBA.getstrConnection(null),
						Prams = array,
						Sql = "XWWL_UPDATE_USER_DATA_NEW"
					});
					bool flag2 = this.MasterData.TID != -1;
					if (flag2)
					{
						this.StoredProcessOfSavingMentoringData();
					}
				}
				catch (Exception ex)
				{
					Form1.WriteLine(1, string.Concat(new string[] { "Save人物SoLieuerror[", this.Userid, "]-[", this.UserName, "]", ex.Message }));
				}
			}
		}

		// Token: 0x06000F75 RID: 3957 RVA: 0x00195B30 File Offset: 0x00193D30
		public void SaveThienPhuDataProdure()
		{
			bool flag = World.jlMsg == 1;
			if (flag)
			{
				Form1.WriteLine(0, "SaveThienPhuDataProdure()");
			}
			try
			{
				SqlParameter[] array = new SqlParameter[]
				{
					SqlDBA.MakeInParam("@userid", SqlDbType.VarChar, 20, this.Userid),
					SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 20, this.UserName),
					SqlDBA.MakeInParam("@tpcongluc", SqlDbType.Int, 0, this.FLD_TP_CongLuc_LV),
					SqlDBA.MakeInParam("@tpphongthu", SqlDbType.Int, 0, this.FLD_TP_PhongThu_LV),
					SqlDBA.MakeInParam("@tpclvc", SqlDbType.Int, 0, this.FLD_TP_CLVC_LV),
					SqlDBA.MakeInParam("@tpulpt", SqlDbType.Int, 0, this.FLD_TP_ULPT_LV),
					SqlDBA.MakeInParam("@tpsinhmenh", SqlDbType.Int, 0, this.FLD_TP_SinhMenh_LV),
					SqlDBA.MakeInParam("@tpnoicong", SqlDbType.Int, 0, this.FLD_TP_NoiCong_LV),
					SqlDBA.MakeInParam("@tpnetranh", SqlDbType.Int, 0, this.FLD_TP_NeTranh_LV),
					SqlDBA.MakeInParam("@tpchinhxac", SqlDbType.Int, 0, this.FLD_TP_ChinhXac_LV)
				};
				World.SqlPool.Enqueue(new DbPoolClass
				{
					Conn = DBA.getstrConnection(null),
					Prams = array,
					Sql = "XWWL_UPDATE_ThienPhu_DATA"
				});
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, string.Concat(new string[] { "Save Thien Phu SoLieuerror[", this.Userid, "]-[", this.UserName, "]", ex.Message }));
			}
		}

		// Token: 0x06000F76 RID: 3958 RVA: 0x00195CFC File Offset: 0x00193EFC
		public void CREATE_ID_ThienPhuData()
		{
			try
			{
				DBA.ExeSqlCommand(string.Format("EXEC XWWL_CREATE_ID_ThienPhuData @Userid,@name,@tpcongluc,@tpphongthu,@tpclvc,@tpulpt,@tpsinhmenh,@tpnoicong,@tpnetranh,@tpchinhxac", new object[0]), new SqlParameter[]
				{
					SqlDBA.MakeInParam("@userid", SqlDbType.VarChar, 20, this.Userid),
					SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 20, this.UserName),
					SqlDBA.MakeInParam("@tpcongluc", SqlDbType.Int, 0, 0),
					SqlDBA.MakeInParam("@tpphongthu", SqlDbType.Int, 0, 0),
					SqlDBA.MakeInParam("@tpclvc", SqlDbType.Int, 0, 0),
					SqlDBA.MakeInParam("@tpulpt", SqlDbType.Int, 0, 0),
					SqlDBA.MakeInParam("@tpsinhmenh", SqlDbType.Int, 0, 0),
					SqlDBA.MakeInParam("@tpnoicong", SqlDbType.Int, 0, 0),
					SqlDBA.MakeInParam("@tpnetranh", SqlDbType.Int, 0, 0),
					SqlDBA.MakeInParam("@tpchinhxac", SqlDbType.Int, 0, 0)
				});
			}
			catch (Exception ex)
			{
				int num = 1;
				string text = "CREATE_ID_ThienPhuDate ERROR : ";
				Exception ex2 = ex;
				Form1.WriteLine(num, text + ((ex2 != null) ? ex2.ToString() : null));
			}
		}

		// Token: 0x06000F77 RID: 3959 RVA: 0x00195E38 File Offset: 0x00194038
		public void CREATE_ID_TopHonChien()
		{
			try
			{
				DBA.ExeSqlCommand(string.Format("EXEC CREATE_ID_TopHonChien @player_id,@player_name,@player_level,@player_job,@player_guild,@player_pkpoint,@player_safepoint,@player_totalPoint", new object[0]), new SqlParameter[]
				{
					SqlDBA.MakeInParam("@player_id", SqlDbType.VarChar, 50, this.Userid),
					SqlDBA.MakeInParam("@player_name", SqlDbType.VarChar, 50, this.UserName),
					SqlDBA.MakeInParam("@player_level", SqlDbType.Int, 0, this.Player_Level),
					SqlDBA.MakeInParam("@player_job", SqlDbType.Int, 0, this.Player_Job),
					SqlDBA.MakeInParam("@player_guild", SqlDbType.VarChar, 50, this.GangName),
					SqlDBA.MakeInParam("@player_pkpoint", SqlDbType.Int, 0, 0),
					SqlDBA.MakeInParam("@player_safepoint", SqlDbType.Int, 0, 100),
					SqlDBA.MakeInParam("@player_totalPoint", SqlDbType.Int, 0, 0)
				});
			}
			catch (Exception ex)
			{
				int num = 1;
				string text = "CREATE_ID_ThienPhuDate ERROR : ";
				Exception ex2 = ex;
				Form1.WriteLine(num, text + ((ex2 != null) ? ex2.ToString() : null));
			}
		}

		// Token: 0x06000F78 RID: 3960 RVA: 0x00195F54 File Offset: 0x00194154
		public void UPDATE_ID_TopHonChien(int pkpoint, int safepoint, int totalpoint)
		{
			bool flag = World.jlMsg == 1;
			if (flag)
			{
				Form1.WriteLine(0, "UPDATE_ID_TopHonChien()");
			}
			try
			{
				SqlParameter[] array = new SqlParameter[]
				{
					SqlDBA.MakeInParam("@player_name", SqlDbType.VarChar, 50, this.UserName),
					SqlDBA.MakeInParam("@player_pkpoint", SqlDbType.Int, 0, pkpoint),
					SqlDBA.MakeInParam("@player_safepoint", SqlDbType.Int, 0, safepoint),
					SqlDBA.MakeInParam("@player_totalPoint", SqlDbType.Int, 0, totalpoint)
				};
				World.SqlPool.Enqueue(new DbPoolClass
				{
					Conn = DBA.getstrConnection(null),
					Prams = array,
					Sql = "UPDATE_ID_TopHonChien"
				});
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, string.Concat(new string[] { "Save Thien Phu SoLieuerror[", this.Userid, "]-[", this.UserName, "]", ex.Message }));
			}
		}

		// Token: 0x06000F79 RID: 3961 RVA: 0x0019606C File Offset: 0x0019426C
		public void StoredProcessOfSavingMentoringData()
		{
			bool flag = World.jlMsg == 1;
			if (flag)
			{
				Form1.WriteLine(0, "PlayersBes_StoredProcessOfSavingMentoringData()");
			}
			try
			{
				SqlParameter[] array = new SqlParameter[]
				{
					SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 20, this.UserName),
					SqlDBA.MakeInParam("@level", SqlDbType.Int, 0, this.MasterData.TLEVEL),
					SqlDBA.MakeInParam("@stlevel", SqlDbType.Int, 0, this.MasterData.STLEVEL),
					SqlDBA.MakeInParam("@styhd", SqlDbType.Int, 0, this.MasterData.STYHD),
					SqlDBA.MakeInParam("@stwg1", SqlDbType.Int, 0, this.MasterData.STWG1),
					SqlDBA.MakeInParam("@stwg2", SqlDbType.Int, 0, this.MasterData.STWG2),
					SqlDBA.MakeInParam("@stwg3", SqlDbType.Int, 0, this.MasterData.STWG3)
				};
				World.SqlPool.Enqueue(new DbPoolClass
				{
					Conn = DBA.getstrConnection(null),
					Prams = array,
					Sql = "UPDATE_St_DATA"
				});
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, string.Concat(new string[] { "Save师徒SoLieuerror[", this.Userid, "]-[", this.UserName, "]", ex.Message }));
			}
		}

		// Token: 0x06000F7A RID: 3962 RVA: 0x00196208 File Offset: 0x00194408
		public void SaveThePersonalwarehouseStoredProcedure()
		{
			bool flag = this.UserName.Length != 0 && !this.Client.TreoMay;
			if (flag)
			{
				try
				{
					SqlParameter[] array = new SqlParameter[]
					{
						SqlDBA.MakeInParam("@id", SqlDbType.VarChar, 20, this.Userid),
						SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 20, this.UserName),
						SqlDBA.MakeInParam("@money", SqlDbType.VarChar, 0, this.PersonalWarehouseMoney),
						SqlDBA.MakeInParam("@strItem", SqlDbType.VarBinary, 4620, this.GetPersonalWarehousebyte())
					};
					World.SqlPool.Enqueue(new DbPoolClass
					{
						Conn = DBA.getstrConnection(null),
						Prams = array,
						Sql = "XWWL_UPDATE_USER_Warehouse"
					});
				}
				catch (Exception ex)
				{
					Form1.WriteLine(1, string.Concat(new string[] { "SavePersonalWarehouseSoLieuerror[", this.Userid, "]-[", this.UserName, "]", ex.Message }));
				}
			}
		}

		// Token: 0x06000F7B RID: 3963 RVA: 0x00196338 File Offset: 0x00194538
		public void Save_Personal_StoreOnline()
		{
			bool flag = this.UserName.Length != 0 && !this.Client.TreoMay;
			if (flag)
			{
				try
				{
					SqlParameter[] array = new SqlParameter[]
					{
						SqlDBA.MakeInParam("@username", SqlDbType.VarChar, 20, this.UserName),
						SqlDBA.MakeInParam("@strItme", SqlDbType.VarChar, 0, World.StoreOnline_Convert_BinaryToString(this.PersonalStoreOnline)),
						SqlDBA.MakeInParam("@BinaryItem", SqlDbType.VarBinary, 7300, this.GetPersonalStoreOnlinebyte())
					};
					World.SqlPool.Enqueue(new DbPoolClass
					{
						Conn = DBA.getstrConnection(null),
						Prams = array,
						Sql = "UPDATE_STORE_ONLINE"
					});
				}
				catch (Exception ex)
				{
					Form1.WriteLine(1, string.Concat(new string[] { "Save_Personal_StoreOnline Error[", this.Userid, "]-[", this.UserName, "]", ex.Message }));
				}
			}
		}

		// Token: 0x06000F7C RID: 3964 RVA: 0x00196450 File Offset: 0x00194650
		public void SaveTheComprehensivewarehouseStoredProcedure()
		{
			bool flag = this.UserName.Length != 0 && !this.Client.TreoMay;
			if (flag)
			{
				try
				{
					SqlParameter[] array = new SqlParameter[]
					{
						SqlDBA.MakeInParam("@id", SqlDbType.VarChar, 20, this.Userid),
						SqlDBA.MakeInParam("@money", SqlDbType.VarChar, 0, this.ComprehensiveWarehouseMoney),
						SqlDBA.MakeInParam("@strItem", SqlDbType.VarBinary, 4620, this.GetComprehensiveWarehousebyte()),
						SqlDBA.MakeInParam("@strItime", SqlDbType.VarBinary, 50, this.GetComprehensiveWarehouseProductbyte()),
						SqlDBA.MakeInParam("@zbver", SqlDbType.Int, 0, this.ComprehensiveWarehouseEquipmentDataVersion)
					};
					World.SqlPool.Enqueue(new DbPoolClass
					{
						Conn = DBA.getstrConnection(null),
						Prams = array,
						Sql = "XWWL_UPDATE_ID_Warehouse"
					});
				}
				catch (Exception ex)
				{
					Form1.WriteLine(1, string.Concat(new string[] { "SaveComprehensiveWarehouseSoLieuerror[", this.Userid, "]-[", this.UserName, "]", ex.Message }));
				}
			}
		}

		// Token: 0x06000F7D RID: 3965 RVA: 0x00196598 File Offset: 0x00194798
		public void KiemSoatCash_SoLuong(int cash, int type)
		{
			bool flag = cash > 0;
			if (flag)
			{
				bool flag2 = World.KiemTra_Cash == 1;
				if (flag2)
				{
					bool flag3 = cash >= World.SoCash_ToiDa_TrongMotGiaoDich;
					if (flag3)
					{
						Form1.WriteLine(77, string.Concat(new object[]
						{
							"CashGiaoDichSoLuong超出系统允许CaoNhat[",
							this.Userid,
							"]-[",
							this.UserName,
							"]            [GiaoDichSoLuong：",
							cash,
							"]      [系统允许CaoNhatSoLuong：",
							World.SoCash_ToiDa_TrongMotGiaoDich,
							"]"
						}));
						int hoatDong_PhatHienPhoi = World.HoatDong_PhatHienPhoi;
						bool flag4 = hoatDong_PhatHienPhoi == 1;
						if (flag4)
						{
							return;
						}
						bool flag5 = hoatDong_PhatHienPhoi == 2;
						if (flag5)
						{
							this.Title(999999, this.Userid, "HoatDong_PhatHienPhoi2-1");
						}
					}
					bool flag6 = this.FLD_RXPIONT >= World.GioiHan_TongSoCash_1TaiKhoan;
					if (flag6)
					{
						string[] array = new string[9];
						array[0] = "玩家Cash总数超出系统允许CaoNhat[";
						array[1] = this.Userid;
						array[2] = "]-[";
						array[3] = this.UserName;
						array[4] = "]            [Cash总数：";
						string[] array2 = array;
						array2[5] = this.FLD_RXPIONT.ToString();
						array2[6] = "]      [系统允许CaoNhatSoLuong：";
						array2[7] = World.GioiHan_TongSoCash_1TaiKhoan.ToString();
						array2[8] = "]";
						Form1.WriteLine(77, string.Concat(array2));
						int hoatDong_PhatHienPhoi2 = World.HoatDong_PhatHienPhoi;
						bool flag7 = hoatDong_PhatHienPhoi2 == 1;
						if (flag7)
						{
							this.FLD_RXPIONT = 0;
							this.Save_CashData();
							return;
						}
						bool flag8 = hoatDong_PhatHienPhoi2 == 2;
						if (flag8)
						{
							this.Title(999999, this.Userid, "HoatDong_PhatHienPhoi2-2");
						}
					}
				}
				bool flag9 = type == 0;
				if (flag9)
				{
					this.FLD_RXPIONT -= cash;
					this.FLD_RXPIONTX -= cash;
					this.HeThongNhacNho(string.Concat(new object[]
					{
						"Tiêu phí",
						cash,
						"Cái Cash      [",
						DateTime.Now.ToString(),
						"]."
					}), 22, "Thông báo");
				}
				else
				{
					this.FLD_RXPIONT += cash;
					this.FLD_RXPIONTX += cash;
					this.HeThongNhacNho(string.Concat(new object[]
					{
						"Thu hoạch được",
						cash,
						"Cái Cash      [",
						DateTime.Now.ToString(),
						"]."
					}), 22, "Thông báo");
				}
			}
		}

		// Token: 0x06000F7E RID: 3966 RVA: 0x0019683C File Offset: 0x00194A3C
		public void KiemSoatGold_SoLuong(long gold, int type)
		{
			bool flag = gold > 0L;
			if (flag)
			{
				bool flag2 = World.GiamSat_Gold_ThayDoi != 0 && this.Player_Money != this.Player_MoneyX;
				if (flag2)
				{
					this.HeThongNhacNho("Phát hiện nghi vấn gian lận [Đối soát Gold có sai phạm!!!]", 23, "Thông báo");
					logo.log_buggold(string.Concat(new object[] { "[", this.Userid, "]-[", this.UserName, "]-Money[", this.Player_Money, "]-MoneyX[", this.Player_MoneyX, "] - [Đối soát gold sai phạm]!!!" }));
					bool flag3 = this.Client != null;
					if (flag3)
					{
						this.Client.Dispose();
						Form1.WriteLine(100, string.Concat(new string[] { "Disconnected![", this.Userid, "]-[", this.UserName, "][Mã dis 69]" }));
						logo.logdis(string.Concat(new string[] { "Disconnected![", this.Userid, "]-[", this.UserName, "][Mã dis 69]" }));
					}
				}
				else
				{
					bool flag4 = type == 0;
					if (flag4)
					{
						this.Player_Money -= gold;
						this.Player_MoneyX -= gold;
						gold.ToString("D3");
						bool flag5 = gold < 1000L;
						if (flag5)
						{
							gold.ToString();
						}
					}
					else
					{
						this.Player_Money += gold;
						this.Player_MoneyX += gold;
						gold.ToString("D3");
						bool flag6 = gold < 1000L;
						if (flag6)
						{
							gold.ToString();
						}
					}
					this.UpdateMoneyAndWeight();
				}
			}
		}

		// Token: 0x06000F7F RID: 3967 RVA: 0x00196A34 File Offset: 0x00194C34
		public void CheckTheIngotPointData(int int_109, int int_110)
		{
			bool flag = int_109 > 0;
			if (flag)
			{
				bool flag2 = int_110 == 0;
				if (flag2)
				{
					this.FLD_RXPIONTX -= int_109;
				}
				else
				{
					this.FLD_RXPIONTX += int_109;
				}
			}
		}

		// Token: 0x06000F80 RID: 3968 RVA: 0x00196A78 File Offset: 0x00194C78
		public void CheckTheDataOfHuaXiaCoin(int int_109, int int_110)
		{
			bool flag = int_109 > 0;
			if (flag)
			{
				bool flag2 = int_110 == 0;
				if (flag2)
				{
					this.FLD_Coin -= int_109;
					this.HeThongNhacNho(string.Concat(new object[]
					{
						"Tiêu phí",
						int_109,
						"Cái tặng phẩm Cash      [",
						DateTime.Now.ToString(),
						"]."
					}), 22, "Thông báo");
				}
				else
				{
					this.FLD_Coin += int_109;
					this.HeThongNhacNho(string.Concat(new object[]
					{
						"Thu hoạch được",
						int_109,
						"Cái tặng phẩm Cash      [",
						DateTime.Now.ToString(),
						"]."
					}), 22, "Thông báo");
				}
			}
		}

		// Token: 0x06000F81 RID: 3969 RVA: 0x00196B54 File Offset: 0x00194D54
		public void Save_CashData()
		{
			try
			{
				SqlParameter[] array = new SqlParameter[]
				{
					SqlDBA.MakeInParam("@id", SqlDbType.VarChar, 20, this.Userid),
					SqlDBA.MakeInParam("@rxpiont", SqlDbType.Int, 0, this.FLD_RXPIONT),
					SqlDBA.MakeInParam("@rxpiontx", SqlDbType.Int, 0, this.FLD_RXPIONTX),
					SqlDBA.MakeInParam("@giftpoint", SqlDbType.Int, 0, this.FLD_GIFTPOINT),
					SqlDBA.MakeInParam("@coin", SqlDbType.Int, 0, this.FLD_Coin),
					SqlDBA.MakeInParam("@safeword", SqlDbType.VarChar, 20, this.GameSecurityCode)
				};
				World.SqlPool.Enqueue(new DbPoolClass
				{
					Conn = DBA.getstrConnection("rxjhaccount"),
					Prams = array,
					Sql = "XWWL_UPDATE_RXPIONT"
				});
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, string.Concat(new string[] { "SaveID      Cash      SoLieuerror[", this.Userid, "]-[", this.UserName, "]", ex.Message }));
			}
		}

		// Token: 0x06000F82 RID: 3970 RVA: 0x00196C94 File Offset: 0x00194E94
		public void SaveMemberData()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("UPDATE  TBL_ACCOUNT  SET      FLD_VIP={1},FLD_VIPTIM='{2}'      WHERE      FLD_ID='{0}'", this.Userid, 1, this.FLD_VIPTIM);
			bool flag = DBA.ExeSqlCommand(stringBuilder.ToString(), "rxjhaccount") == -1;
			if (flag)
			{
				Form1.WriteLine(1, string.Concat(new string[] { "SaveID      会员      SoLieuerror[", this.Userid, "]-[", this.UserName, "]" }));
			}
		}

		// Token: 0x06000F83 RID: 3971 RVA: 0x00196D20 File Offset: 0x00194F20
		public void SaveCharacterData()
		{
			try
			{
				bool flag = this.UserName.Length != 0;
				if (flag)
				{
					this.StoredProcedureForSavingCharacterData();
					this.SaveThePersonalwarehouseStoredProcedure();
					this.SaveTheComprehensivewarehouseStoredProcedure();
					this.SaveThienPhuDataProdure();
					bool flag2 = this.CharacterBeast != null;
					if (flag2)
					{
						this.CharacterBeast.SaveSoLieu();
					}
					this.ArchiveTime = true;
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, string.Concat(new string[] { "Save的SoLieuerror[", this.Userid, "]-[", this.UserName, "]", ex.Message }));
			}
		}

		// Token: 0x06000F84 RID: 3972 RVA: 0x00196DE0 File Offset: 0x00194FE0
		public void SaveGangData()
		{
			try
			{
				bool flag = this.UserName.Length != 0 && this.GangId != 0;
				if (flag)
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.AppendFormat("UPDATE  TBL_XWWL_GuildMember  SET  FLD_LEVEL   =  @zw   WHERE  FLD_NAME  =   @Username", new object[0]);
					SqlParameter[] array = new SqlParameter[]
					{
						SqlDBA.MakeInParam("@zw", SqlDbType.Int, 0, this.Player_Level),
						SqlDBA.MakeInParam("@Username", SqlDbType.VarChar, 30, this.UserName)
					};
					bool flag2 = DBA.ExeSqlCommand(stringBuilder.ToString(), array) == -1;
					if (flag2)
					{
						Form1.WriteLine(3, string.Concat(new string[] { "Save人物GangLevelSoLieuerror1[", this.Userid, "]-[", this.UserName, "]" }));
					}
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, string.Concat(new string[] { "Save人物GangLevelSoLieuerror2[", this.Userid, "]-[", this.UserName, "]", ex.Message }));
			}
		}

		// Token: 0x06000F85 RID: 3973 RVA: 0x00196F14 File Offset: 0x00195114
		public byte[] GetTimeMedicinebyte()
		{
			byte[] array = new byte[320];
			byte[] array2;
			try
			{
				int num = 0;
				foreach (X_Thoi_Gian_Duoc_Pham_Loai x_Thoi_Gian_Duoc_Pham_Loai in this.TimeMedicine.Values)
				{
					Buffer.BlockCopy(BitConverter.GetBytes(x_Thoi_Gian_Duoc_Pham_Loai.DuocPhamID), 0, array, num * 8, 4);
					Buffer.BlockCopy(BitConverter.GetBytes(x_Thoi_Gian_Duoc_Pham_Loai.ThoiGian), 0, array, num * 8 + 4, 4);
					num++;
				}
				array2 = array;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, string.Concat(new object[]
				{
					"Save的SoLieuerror_GetTimeMedicinebyte[",
					this.Userid,
					"]-[",
					this.UserName,
					"][",
					this.TimeMedicine.Count,
					"]",
					ex.Message
				}));
				array2 = array;
			}
			return array2;
		}

		// Token: 0x06000F86 RID: 3974 RVA: 0x00197030 File Offset: 0x00195230
		public byte[] GetTitleDrugbyte()
		{
			byte[] array = new byte[320];
			byte[] array2;
			try
			{
				int num = 0;
				foreach (X_Xung_Hao_Duoc_Pham_Loai x_Xung_Hao_Duoc_Pham_Loai in this.TitleDrug.Values)
				{
					Buffer.BlockCopy(BitConverter.GetBytes(x_Xung_Hao_Duoc_Pham_Loai.DuocPhamID), 0, array, num * 8, 4);
					Buffer.BlockCopy(BitConverter.GetBytes(x_Xung_Hao_Duoc_Pham_Loai.ThoiGian), 0, array, num * 8 + 4, 4);
					num++;
				}
				array2 = array;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, string.Concat(new object[]
				{
					"Save的SoLieuerror_GetTitleDrugbyte[",
					this.Userid,
					"]-[",
					this.UserName,
					"][",
					this.TitleDrug.Count,
					"]",
					ex.Message
				}));
				array2 = array;
			}
			return array2;
		}

		// Token: 0x06000F87 RID: 3975 RVA: 0x00197148 File Offset: 0x00195348
		public string GetTitleDrugString()
		{
			string text = "";
			string text2;
			try
			{
				int num = 0;
				foreach (X_Xung_Hao_Duoc_Pham_Loai x_Xung_Hao_Duoc_Pham_Loai in this.TitleDrug.Values)
				{
					text = string.Concat(new object[] { text, x_Xung_Hao_Duoc_Pham_Loai.DuocPhamID, ",", x_Xung_Hao_Duoc_Pham_Loai.ThoiGian, ";" });
					num++;
				}
				text2 = text;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, string.Concat(new object[]
				{
					"Save的SoLieuerror_GetTitleDrugbyte[",
					this.Userid,
					"]-[",
					this.UserName,
					"][",
					this.TitleDrug.Count,
					"]",
					ex.Message
				}));
				text2 = text;
			}
			return text2;
		}

		// Token: 0x06000F88 RID: 3976 RVA: 0x00197268 File Offset: 0x00195468
		public string GetPillHourString()
		{
			string text = "";
			string text2;
			try
			{
				int num = 0;
				foreach (X_Them_Vao_Trang_Thai_Loai x_Them_Vao_Trang_Thai_Loai in this.AppendStatusList.Values)
				{
					text = string.Concat(new object[] { text, x_Them_Vao_Trang_Thai_Loai.FLD_PID, ",", x_Them_Vao_Trang_Thai_Loai.FLD_sj, ";" });
					num++;
				}
				text2 = text;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, string.Concat(new object[]
				{
					"GetPillHourString[",
					this.Userid,
					"]-[",
					this.UserName,
					"][",
					this.TitleDrug.Count,
					"]",
					ex.Message
				}));
				text2 = text;
			}
			return text2;
		}

		// Token: 0x06000F89 RID: 3977 RVA: 0x00197388 File Offset: 0x00195588
		public byte[] GetNhiemVubyte()
		{
			SendingClass sendingClass = new SendingClass();
			try
			{
				bool flag = this.NhiemVu == null;
				if (flag)
				{
					return new byte[400];
				}
				foreach (X_Nhiem_Vu_Loai x_Nhiem_Vu_Loai in this.NhiemVu.Values)
				{
					sendingClass.Write2(x_Nhiem_Vu_Loai.NhiemVuID);
					sendingClass.Write2(x_Nhiem_Vu_Loai.NhiemVuGiaiDoanID);
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, string.Concat(new string[] { "Save的SoLieuerror_GetNhiemVubyte[", this.Userid, "]-[", this.UserName, "]", ex.Message }));
			}
			return sendingClass.ToArray3();
		}

		// Token: 0x06000F8A RID: 3978 RVA: 0x00197488 File Offset: 0x00195688
		public byte[] GetThoLinhPhubyte()
		{
			byte[] array = new byte[990];
			byte[] array2;
			try
			{
				foreach (object obj in this.ThoLinhPhu_ToaDo)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					X_Toa_Do_Class x_Toa_Do_Class = (X_Toa_Do_Class)dictionaryEntry.Value;
					int num = (int)dictionaryEntry.Key;
					bool flag = num >= 10;
					if (flag)
					{
						Buffer.BlockCopy(Encoding.Default.GetBytes(x_Toa_Do_Class.Rxjh_name), 0, array, (num - 10) * 32, Encoding.Default.GetBytes(x_Toa_Do_Class.Rxjh_name).Length);
						Buffer.BlockCopy(Buffer.GetBytes(x_Toa_Do_Class.Rxjh_Map), 0, array, (num - 10) * 32 + 15, 4);
						Buffer.BlockCopy(BitConverter.GetBytes(x_Toa_Do_Class.Rxjh_X), 0, array, (num - 10) * 32 + 19, 4);
						Buffer.BlockCopy(BitConverter.GetBytes(x_Toa_Do_Class.Rxjh_Y), 0, array, (num - 10) * 32 + 23, 4);
						Buffer.BlockCopy(BitConverter.GetBytes(x_Toa_Do_Class.Rxjh_Z), 0, array, (num - 10) * 32 + 27, 4);
					}
				}
				array2 = array;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, string.Concat(new string[] { "Save的SoLieuerror_GetThoLinhPhubyte[", this.Userid, "]-[", this.UserName, "]", ex.Message }));
				array2 = array;
			}
			return array2;
		}

		// Token: 0x06000F8B RID: 3979 RVA: 0x0019765C File Offset: 0x0019585C
		public byte[] GetPersonalMedicinebyte()
		{
			int num = 0;
			byte[] array = new byte[320];
			byte[] array2;
			try
			{
				bool flag = this.AppendStatusList != null;
				if (flag)
				{
					foreach (X_Them_Vao_Trang_Thai_Loai x_Them_Vao_Trang_Thai_Loai in this.AppendStatusList.Values)
					{
						bool flag2 = x_Them_Vao_Trang_Thai_Loai.FLD_RESIDE1 == 1;
						if (flag2)
						{
							Buffer.BlockCopy(Buffer.GetBytes(x_Them_Vao_Trang_Thai_Loai.FLD_PID), 0, array, num * 8, 4);
							Buffer.BlockCopy(Buffer.GetBytes(x_Them_Vao_Trang_Thai_Loai.FLD_sj), 0, array, num * 8 + 4, 4);
							num++;
						}
					}
					array2 = array;
				}
				else
				{
					array2 = array;
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, string.Concat(new string[] { "Save的SoLieuerror_GetPersonalMedicinebyte[", this.Userid, "]-[", this.UserName, "]", ex.Message }));
				array2 = array;
			}
			return array2;
		}

		// Token: 0x06000F8C RID: 3980 RVA: 0x00197788 File Offset: 0x00195988
		public byte[] GetPersonalMedicineNewbyte()
		{
			int num = 0;
			byte[] array = new byte[240];
			byte[] array2;
			try
			{
				bool flag = this.AppendStatusNewList != null;
				if (flag)
				{
					foreach (X_Them_Vao_Trang_Thai_New_Loai x_Them_Vao_Trang_Thai_New_Loai in this.AppendStatusNewList.Values)
					{
						Buffer.BlockCopy(Buffer.GetBytes(x_Them_Vao_Trang_Thai_New_Loai.FLD_PID), 0, array, num * 16, 4);
						Buffer.BlockCopy(Buffer.GetBytes(x_Them_Vao_Trang_Thai_New_Loai.FLD_sj), 0, array, num * 16 + 4, 4);
						Buffer.BlockCopy(Buffer.GetBytes(x_Them_Vao_Trang_Thai_New_Loai.SoLuong), 0, array, num * 16 + 8, 4);
						Buffer.BlockCopy(Buffer.GetBytes(x_Them_Vao_Trang_Thai_New_Loai.SoLuongLoaiHinh), 0, array, num * 16 + 12, 4);
						num++;
					}
					array2 = array;
				}
				else
				{
					array2 = array;
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, string.Concat(new string[] { "Save的SoLieuerror_GetPersonalMedicineNewbyte[", this.Userid, "]-[", this.UserName, "]", ex.Message }));
				array2 = array;
			}
			return array2;
		}

		// Token: 0x06000F8D RID: 3981 RVA: 0x001978DC File Offset: 0x00195ADC
		public byte[] GetPersonalWarehousebyte()
		{
			byte[] array = new byte[4620];
			byte[] array2;
			try
			{
				for (int i = 0; i < 60; i++)
				{
					try
					{
						Buffer.BlockCopy(this.PersonalWarehouse[i].VatPham_byte, 0, array, i * World.KichThuoc_Cua1VatPham_TrongDatabase, World.KichThuoc_Cua1VatPham_TrongDatabase);
					}
					catch
					{
						Buffer.BlockCopy(new byte[World.KichThuoc_Cua1VatPham_TrongDatabase], 0, array, i * World.KichThuoc_Cua1VatPham_TrongDatabase, World.KichThuoc_Cua1VatPham_TrongDatabase);
					}
				}
				array2 = array;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, string.Concat(new string[] { "Save的SoLieuerror_GetPersonalWarehousebyte[", this.Userid, "]-[", this.UserName, "]", ex.Message }));
				array2 = array;
			}
			return array2;
		}

		// Token: 0x06000F8E RID: 3982 RVA: 0x001979C8 File Offset: 0x00195BC8
		public byte[] GetPersonalStoreOnlinebyte()
		{
			byte[] array = new byte[7300];
			byte[] array2;
			try
			{
				for (int i = 0; i < 100; i++)
				{
					try
					{
						Buffer.BlockCopy(this.PersonalStoreOnline[i].VatPham_byte, 0, array, i * World.KichThuoc_Cua1VatPham_TrongDatabase, World.KichThuoc_Cua1VatPham_TrongDatabase);
					}
					catch
					{
						Buffer.BlockCopy(new byte[World.KichThuoc_Cua1VatPham_TrongDatabase], 0, array, i * World.KichThuoc_Cua1VatPham_TrongDatabase, World.KichThuoc_Cua1VatPham_TrongDatabase);
					}
				}
				array2 = array;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, string.Concat(new string[] { "Save的SoLieuerror_GetPersonalWarehousebyte[", this.Userid, "]-[", this.UserName, "]", ex.Message }));
				array2 = array;
			}
			return array2;
		}

		// Token: 0x06000F8F RID: 3983 RVA: 0x00197AB4 File Offset: 0x00195CB4
		public byte[] GetComprehensiveWarehousebyte()
		{
			byte[] array = new byte[4620];
			byte[] array2;
			try
			{
				for (int i = 0; i < 60; i++)
				{
					try
					{
						Buffer.BlockCopy(this.PublicWarehouse[i].VatPham_byte, 0, array, i * World.KichThuoc_Cua1VatPham_TrongDatabase, World.KichThuoc_Cua1VatPham_TrongDatabase);
					}
					catch
					{
						Buffer.BlockCopy(new byte[World.KichThuoc_Cua1VatPham_TrongDatabase], 0, array, i * World.KichThuoc_Cua1VatPham_TrongDatabase, World.KichThuoc_Cua1VatPham_TrongDatabase);
					}
				}
				array2 = array;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, string.Concat(new string[] { "Save的SoLieuerror_GetComprehensiveWarehousebyte[", this.Userid, "]-[", this.UserName, "]", ex.Message }));
				array2 = array;
			}
			return array2;
		}

		// Token: 0x06000F90 RID: 3984 RVA: 0x00197BA0 File Offset: 0x00195DA0
		public byte[] GetComprehensiveWarehouseProductbyte()
		{
			byte[] array = new byte[16];
			byte[] array2;
			try
			{
				bool flag = this.PublicDrugs != null;
				if (flag)
				{
					int num = 0;
					foreach (X_Cong_Huu_Duoc_Pham_Loai x_Cong_Huu_Duoc_Pham_Loai in this.PublicDrugs.Values)
					{
						Buffer.BlockCopy(Buffer.GetBytes(x_Cong_Huu_Duoc_Pham_Loai.DuocPhamID), 0, array, num * 8, 4);
						Buffer.BlockCopy(Buffer.GetBytes((long)((ulong)x_Cong_Huu_Duoc_Pham_Loai.ThoiGian)), 0, array, num * 8 + 4, 4);
						num++;
					}
					array2 = array;
				}
				else
				{
					array2 = array;
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, string.Concat(new object[]
				{
					"Save的SoLieuerror_GetComprehensiveWarehouseProductbyte[",
					this.Userid,
					"]-[",
					this.UserName,
					"][",
					this.PublicDrugs.Count,
					"]",
					ex.Message
				}));
				array2 = array;
			}
			return array2;
		}

		// Token: 0x06000F91 RID: 3985 RVA: 0x00197CD0 File Offset: 0x00195ED0
		public byte[] GetWgCodesbyte()
		{
			byte[] array = new byte[20];
			byte[] array3;
			try
			{
				for (int i = 0; i < 12; i++)
				{
					byte[] array2;
					try
					{
						array2 = this.KhiCong[i].KhiCong_byte;
					}
					catch
					{
						array2 = new byte[2];
					}
					Buffer.BlockCopy(array2, 0, array, i, 1);
				}
				array3 = array;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, string.Concat(new string[] { "Save的SoLieuerror_GetWgCodesbyte[", this.Userid, "]-[", this.UserName, "]", ex.Message }));
				array3 = array;
			}
			return array3;
		}

		// Token: 0x06000F92 RID: 3986 RVA: 0x00197D9C File Offset: 0x00195F9C
		public byte[] GetWEARITEMCodesbyte()
		{
			byte[] array = new byte[5000];
			byte[] array2;
			try
			{
				for (int i = 0; i < 16; i++)
				{
					try
					{
						Buffer.BlockCopy(this.Item_Wear[i].VatPham_byte, 0, array, i * World.KichThuoc_Cua1VatPham_TrongDatabase, World.KichThuoc_Cua1VatPham_TrongDatabase);
					}
					catch
					{
						Buffer.BlockCopy(new byte[World.KichThuoc_Cua1VatPham_TrongDatabase], 0, array, i * World.KichThuoc_Cua1VatPham_TrongDatabase, World.KichThuoc_Cua1VatPham_TrongDatabase);
					}
				}
				Converter.ToString(array);
				for (int j = 0; j < 15; j++)
				{
					try
					{
						Buffer.BlockCopy(this.ThietBiPhuTro[j].VatPham_byte, 0, array, (j + 16) * World.KichThuoc_Cua1VatPham_TrongDatabase, World.KichThuoc_Cua1VatPham_TrongDatabase);
					}
					catch
					{
						Buffer.BlockCopy(new byte[World.KichThuoc_Cua1VatPham_TrongDatabase], 0, array, (j + 16) * World.KichThuoc_Cua1VatPham_TrongDatabase, World.KichThuoc_Cua1VatPham_TrongDatabase);
					}
				}
				Converter.ToString(array);
				for (int k = 0; k < 15; k++)
				{
					try
					{
						Buffer.BlockCopy(this.ThietBiTab3[k].VatPham_byte, 0, array, (k + 31) * World.KichThuoc_Cua1VatPham_TrongDatabase, World.KichThuoc_Cua1VatPham_TrongDatabase);
					}
					catch
					{
						Buffer.BlockCopy(new byte[World.KichThuoc_Cua1VatPham_TrongDatabase], 0, array, (k + 31) * World.KichThuoc_Cua1VatPham_TrongDatabase, World.KichThuoc_Cua1VatPham_TrongDatabase);
					}
				}
				Converter.ToString(array);
				array2 = array;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, string.Concat(new string[] { "Save的SoLieuerror_GetWEARITEMCodesbyte[", this.Userid, "]-[", this.UserName, "]", ex.Message }));
				array2 = array;
			}
			return array2;
		}

		// Token: 0x06000F93 RID: 3987 RVA: 0x00197FB8 File Offset: 0x001961B8
		public byte[] GetFLD_ITEMCodesbyte()
		{
			byte[] array = new byte[8000];
			byte[] array2;
			try
			{
				for (int i = 0; i < 96; i++)
				{
					try
					{
						Buffer.BlockCopy(this.Item_In_Bag[i].VatPham_byte, 0, array, i * World.KichThuoc_Cua1VatPham_TrongDatabase, World.KichThuoc_Cua1VatPham_TrongDatabase);
					}
					catch
					{
						Buffer.BlockCopy(new byte[World.KichThuoc_Cua1VatPham_TrongDatabase], 0, array, i * World.KichThuoc_Cua1VatPham_TrongDatabase, World.KichThuoc_Cua1VatPham_TrongDatabase);
					}
				}
				array2 = array;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, string.Concat(new string[] { "Save的SoLieuerror_GetFLD_ITEMCodesbyte[", this.Userid, "]-[", this.UserName, "]", ex.Message }));
				array2 = array;
			}
			return array2;
		}

		// Token: 0x06000F94 RID: 3988 RVA: 0x001980A4 File Offset: 0x001962A4
		public byte[] GetFLD_ITEM_NTCbyte()
		{
			byte[] array = new byte[438];
			byte[] array2;
			try
			{
				for (int i = 0; i < 6; i++)
				{
					try
					{
						Buffer.BlockCopy(this.Item_NTC[i].VatPham_byte, 0, array, i * World.KichThuoc_Cua1VatPham_TrongDatabase, World.KichThuoc_Cua1VatPham_TrongDatabase);
					}
					catch
					{
						Buffer.BlockCopy(new byte[World.KichThuoc_Cua1VatPham_TrongDatabase], 0, array, i * World.KichThuoc_Cua1VatPham_TrongDatabase, World.KichThuoc_Cua1VatPham_TrongDatabase);
					}
				}
				array2 = array;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, string.Concat(new string[] { "Save So Lieu error _GetFLD_ITEM_NTCbyte[", this.Userid, "]-[", this.UserName, "]", ex.Message }));
				array2 = array;
			}
			return array2;
		}

		// Token: 0x06000F95 RID: 3989 RVA: 0x00198190 File Offset: 0x00196390
		public byte[] GetFLD_FASHION_ITEMCodesbyte()
		{
			byte[] array = new byte[4620];
			byte[] array2;
			try
			{
				for (int i = 0; i < 60; i++)
				{
					try
					{
						Buffer.BlockCopy(this.AoChang_HanhLy[i].VatPham_byte, 0, array, i * World.KichThuoc_Cua1VatPham_TrongDatabase, World.KichThuoc_Cua1VatPham_TrongDatabase);
					}
					catch
					{
						Buffer.BlockCopy(new byte[World.KichThuoc_Cua1VatPham_TrongDatabase], 0, array, i * World.KichThuoc_Cua1VatPham_TrongDatabase, World.KichThuoc_Cua1VatPham_TrongDatabase);
					}
				}
				array2 = array;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, string.Concat(new string[] { "Save的SoLieuerror_GetFLD_FASHION_ITEMCodesbyte[", this.Userid, "]-[", this.UserName, "]", ex.Message }));
				array2 = array;
			}
			return array2;
		}

		// Token: 0x06000F96 RID: 3990 RVA: 0x0019827C File Offset: 0x0019647C
		public byte[] GetQuestITEMCodesbyte()
		{
			byte[] array = new byte[288];
			byte[] array2;
			try
			{
				for (int i = 0; i < 36; i++)
				{
					try
					{
						Buffer.BlockCopy(this.NhiemVu_VatPham[i].VatPham_byte, 0, array, i * 8, 8);
					}
					catch
					{
						Buffer.BlockCopy(new byte[8], 0, array, i * 8, 8);
					}
				}
				array2 = array;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, string.Concat(new string[] { "Save的SoLieuerrorGetQuestITEMCodesbyte[", this.Userid, "]-[", this.UserName, "]", ex.Message }));
				array2 = array;
			}
			return array2;
		}

		// Token: 0x06000F97 RID: 3991 RVA: 0x00198354 File Offset: 0x00196554
		public byte[] GetFLD_KONGFUCodesbyte()
		{
			SendingClass sendingClass = new SendingClass();
			try
			{
				for (int i = 0; i < 3; i++)
				{
					for (int j = 0; j < 32; j++)
					{
						bool flag = this.VoCongMoi[i, j] != null;
						if (flag)
						{
							sendingClass.Write4(this.VoCongMoi[i, j].FLD_PID);
							sendingClass.Write4(this.VoCongMoi[i, j].VoCong_DangCap);
						}
					}
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, string.Concat(new string[] { "Save的SoLieuerror_GetFLD_KONGFUCodesbyte[", this.Userid, "]-[", this.UserName, "]", ex.Message }));
			}
			return sendingClass.ToArray3();
		}

		// Token: 0x06000F98 RID: 3992 RVA: 0x00198448 File Offset: 0x00196648
		public byte[] GetThangThienVoCongCodesbyte()
		{
			SendingClass sendingClass = new SendingClass();
			try
			{
				for (int i = 0; i < 32; i++)
				{
					bool flag = this.VoCongMoi[3, i] != null;
					if (flag)
					{
						sendingClass.Write4(this.VoCongMoi[3, i].FLD_PID);
						sendingClass.Write4(this.VoCongMoi[3, i].VoCong_DangCap);
					}
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, string.Concat(new string[] { "Save的SoLieuerror_GetThangThienVoCongCodesbyte[", this.Userid, "]-[", this.UserName, "]", ex.Message }));
			}
			return sendingClass.ToArray3();
		}

		// Token: 0x06000F99 RID: 3993 RVA: 0x00198524 File Offset: 0x00196724
		public byte[] GetThangThienKhiCongCodesbyte()
		{
			SendingClass sendingClass = new SendingClass();
			try
			{
				foreach (X_Thang_Thien_Khi_Cong_Loai x_Thang_Thien_Khi_Cong_Loai in this.ThangThienKhiCong.Values)
				{
					sendingClass.Write2(x_Thang_Thien_Khi_Cong_Loai.KhiCongID);
					sendingClass.Write2(x_Thang_Thien_Khi_Cong_Loai.KhiCong_SoLuong);
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, string.Concat(new string[] { "Save的SoLieuerror_GetThangThienKhiCongodesbyte[", this.Userid, "]-[", this.UserName, "]", ex.Message }));
			}
			return sendingClass.ToArray3();
		}

		// Token: 0x06000F9A RID: 3994 RVA: 0x00198600 File Offset: 0x00196800
		public void IncreaseInGroundItems(byte[] byte_0, float float_3, float float_4, float float_5)
		{
			try
			{
				SendingClass sendingClass = new SendingClass();
				sendingClass.Write4(1);
				sendingClass.Write(byte_0, 0, 16);
				sendingClass.Write(float_3);
				sendingClass.Write(15f);
				sendingClass.Write(float_4);
				sendingClass.Write(byte_0, 16, 60);
				bool flag = this.Client != null;
				if (flag)
				{
					this.Client.SendPak(sendingClass, 29184, 9999);
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, string.Concat(new object[]
				{
					"IncreaseInGroundItemsSoLieu113      error",
					this.Client.WorldId,
					"|",
					this.Client.ToString(),
					"      ",
					(ex != null) ? ex.ToString() : null
				}));
			}
		}

		// Token: 0x06000F9B RID: 3995 RVA: 0x001986E8 File Offset: 0x001968E8
		public void IncreaseInGroundItems(Dictionary<long, X_Mat_Dat_Vat_Pham_Loai> dictionary_0)
		{
			try
			{
				bool flag = dictionary_0 != null && dictionary_0.Count > 0;
				if (flag)
				{
					using (SendingClass sendingClass = new SendingClass())
					{
						sendingClass.Write4(dictionary_0.Count);
						foreach (X_Mat_Dat_Vat_Pham_Loai x_Mat_Dat_Vat_Pham_Loai in dictionary_0.Values)
						{
							sendingClass.Write(x_Mat_Dat_Vat_Pham_Loai.VatPham_byte, 0, 12);
							sendingClass.Write4(0);
							sendingClass.Write(x_Mat_Dat_Vat_Pham_Loai.VatPham_byte, 12, 4);
							sendingClass.Write(x_Mat_Dat_Vat_Pham_Loai.Rxjh_X);
							sendingClass.Write(15f);
							sendingClass.Write(x_Mat_Dat_Vat_Pham_Loai.Rxjh_Y);
							sendingClass.Write(x_Mat_Dat_Vat_Pham_Loai.VatPham_byte, 16, 56);
							sendingClass.Write4(0);
							sendingClass.Write4(0);
						}
						bool flag2 = this.Client != null;
						if (flag2)
						{
							this.Client.SendPak(sendingClass, 29184, this.CharacterFullServerID);
						}
					}
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, string.Concat(new object[]
				{
					"IncreaseInGroundItemsSoLieu error",
					this.Client.WorldId,
					"|",
					this.Client.ToString(),
					" ",
					ex
				}));
			}
		}

		// Token: 0x06000F9C RID: 3996 RVA: 0x001988A4 File Offset: 0x00196AA4
		public void ItemsOnTheGroundDisappeared(long long_5)
		{
			try
			{
				SendingClass sendingClass = new SendingClass();
				sendingClass.Write8(long_5);
				bool flag = this.Client != null;
				if (flag)
				{
					this.Client.SendPak(sendingClass, 29440, this.CharacterFullServerID);
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, string.Concat(new object[]
				{
					"ItemsOnTheGroundDisappearedSoLieu      error",
					this.Client.WorldId,
					"|",
					this.Client.ToString(),
					"      ",
					(ex != null) ? ex.ToString() : null
				}));
			}
		}

		// Token: 0x06000F9D RID: 3997 RVA: 0x0019895C File Offset: 0x00196B5C
		public SendingClass GetUpdatedCharacterData(Players players_0)
		{
			SendingClass sendingClass = new SendingClass();
			SendingClass sendingClass2;
			try
			{
				bool flag = players_0 == null;
				if (flag)
				{
					sendingClass2 = null;
				}
				else
				{
					bool flag2 = players_0.Client == null;
					if (flag2)
					{
						sendingClass2 = null;
					}
					else
					{
						sendingClass.Write4(1);
						sendingClass.Write4(players_0.CharacterFullServerID);
						sendingClass.WriteName(players_0.UserName);
						sendingClass.Write4(players_0.GangId);
						sendingClass.WriteName(players_0.GangName);
						sendingClass.Write(players_0.GangCharacterLevel);
						bool flag3 = players_0.GangBadge != null;
						if (flag3)
						{
							sendingClass.Write2(World.ServerGroupID);
						}
						else
						{
							sendingClass.Write2(0);
						}
						sendingClass.Write(players_0.Player_Zx);
						sendingClass.Write(players_0.Player_Level);
						sendingClass.Write(players_0.Player_Job_leve);
						sendingClass.Write(players_0.Player_Job);
						sendingClass.Write(1);
						sendingClass.Write2((int)players_0.NewCharacterTemplate.MauToc);
						sendingClass.Write(0);
						sendingClass.Write2((int)players_0.NewCharacterTemplate.KieuToc);
						sendingClass.Write2(0);
						sendingClass.Write4(0);
						sendingClass.Write((int)players_0.NewCharacterTemplate.KhuonMat);
						sendingClass.Write((int)players_0.NewCharacterTemplate.AmThanh);
						sendingClass.Write((int)players_0.NewCharacterTemplate.GioiTinh);
						sendingClass.Write(players_0.NhanVatToaDo_X);
						sendingClass.Write(players_0.NhanVatToaDo_Z);
						sendingClass.Write(players_0.NhanVatToaDo_Y);
						sendingClass.Write4(players_0.NhanVatToaDo_BanDo);
						sendingClass.Write4(BitConverter.ToInt32(players_0.Item_Wear[0].VatPham_ID, 0));
						sendingClass.Write4(0);
						sendingClass.Write4(BitConverter.ToInt32(players_0.Item_Wear[1].VatPham_ID, 0));
						sendingClass.Write4(0);
						sendingClass.Write4(BitConverter.ToInt32(players_0.Item_Wear[2].VatPham_ID, 0));
						sendingClass.Write4(0);
						sendingClass.Write4(BitConverter.ToInt32(players_0.Item_Wear[4].VatPham_ID, 0));
						sendingClass.Write4(0);
						sendingClass.Write4(BitConverter.ToInt32(players_0.Item_Wear[3].VatPham_ID, 0));
						sendingClass.Write4(0);
						sendingClass.Write4(BitConverter.ToInt32(players_0.Item_Wear[5].VatPham_ID, 0));
						sendingClass.Write4(0);
						sendingClass.Write4(BitConverter.ToInt32(players_0.Item_Wear[9].VatPham_ID, 0));
						sendingClass.Write4(0);
						sendingClass.Write4(BitConverter.ToInt32(players_0.Item_Wear[10].VatPham_ID, 0));
						sendingClass.Write4(0);
						bool flag4 = players_0.NhanVatToaDo_BanDo != 9001 && players_0.NhanVatToaDo_BanDo != 9101 && players_0.NhanVatToaDo_BanDo != 9201;
						if (flag4)
						{
							sendingClass.Write(players_0.Item_Wear[3].FLD_CuongHoaSoLuong);
						}
						else
						{
							sendingClass.Write(0);
						}
						bool flag5 = players_0.NhanVatToaDo_BanDo == 40101;
						if (flag5)
						{
							bool flag6 = players_0.ThanMaDaiChien_PlayerTeam == 1;
							if (flag6)
							{
								bool flag7 = players_0.Player_Sex == 1;
								if (flag7)
								{
									sendingClass.Write4(16903480);
								}
								else
								{
									sendingClass.Write4(26903480);
								}
							}
							else
							{
								bool flag8 = players_0.ThanMaDaiChien_PlayerTeam == 2;
								if (flag8)
								{
									bool flag9 = players_0.Player_Sex == 1;
									if (flag9)
									{
										sendingClass.Write4(16900320);
									}
									else
									{
										sendingClass.Write4(26900304);
									}
								}
								else
								{
									sendingClass.Write4(BitConverter.ToInt32(players_0.Item_Wear[11].VatPham_ID, 0));
								}
							}
						}
						else
						{
							sendingClass.Write4(BitConverter.ToInt32(players_0.Item_Wear[11].VatPham_ID, 0));
						}
						Converter.ToString(sendingClass.ToArray3());
						sendingClass.Write4(0);
						int num = ConfigClass.GetConfig(players_0.Config, players_0.NhanVatToaDo_BanDo);
						bool flag10 = players_0.AppendStatusList != null && players_0.AppendStatusList.ContainsKey(700014);
						if (flag10)
						{
							num += 8;
						}
						bool flag11 = players_0.WalkingStatus_id1 == 1;
						if (flag11)
						{
							sendingClass.Write(num + 1);
						}
						else
						{
							bool flag12 = players_0.WalkingStatus_id1 == 0;
							if (flag12)
							{
								sendingClass.Write(num);
							}
						}
						bool flag13 = players_0.Player_Job == 7;
						if (flag13)
						{
							bool flag14 = players_0.AppendStatusList != null;
							if (flag14)
							{
								bool flag15 = players_0.AppendStatusList.ContainsKey(900401);
								if (flag15)
								{
									sendingClass.Write(18);
								}
								else
								{
									bool flag16 = players_0.AppendStatusList.ContainsKey(900402);
									if (flag16)
									{
										sendingClass.Write(34);
									}
									else
									{
										bool flag17 = players_0.AppendStatusList.ContainsKey(900403);
										if (flag17)
										{
											sendingClass.Write(66);
										}
										else
										{
											bool flag18 = players_0.Config.VoHuanSwitchOnOff == 90 && players_0.TitleDrug.ContainsKey(1008001478);
											if (flag18)
											{
												sendingClass.Write(8);
											}
											else
											{
												bool flag19 = players_0.Config.VoHuanSwitchOnOff != 0;
												if (flag19)
												{
													sendingClass.Write(1);
												}
												else
												{
													sendingClass.Write(0);
												}
											}
										}
									}
								}
							}
							else
							{
								bool flag20 = players_0.Config.VoHuanSwitchOnOff == 90 && players_0.TitleDrug.ContainsKey(1008001478);
								if (flag20)
								{
									bool flag21 = players_0.Config.ChuyenDoiToc_OnOff != 1 && players_0.Config.ChuyenDoiToc_OnOff != 0;
									if (flag21)
									{
										sendingClass.Write(136);
									}
									else
									{
										sendingClass.Write(8);
									}
								}
								else
								{
									bool flag22 = players_0.Config.VoHuanSwitchOnOff != 0;
									if (flag22)
									{
										bool flag23 = players_0.Config.ChuyenDoiToc_OnOff != 1 && players_0.Config.ChuyenDoiToc_OnOff != 0;
										if (flag23)
										{
											sendingClass.Write(129);
										}
										else
										{
											sendingClass.Write(1);
										}
									}
									else
									{
										bool flag24 = players_0.Config.VoHuanSwitchOnOff == 0;
										if (flag24)
										{
											bool flag25 = players_0.Config.ChuyenDoiToc_OnOff != 1 && players_0.Config.ChuyenDoiToc_OnOff != 0;
											if (flag25)
											{
												sendingClass.Write(128);
											}
											else
											{
												sendingClass.Write(0);
											}
										}
										else
										{
											sendingClass.Write(0);
										}
									}
								}
							}
						}
						else
						{
							bool flag26 = players_0.Config.VoHuanSwitchOnOff == 90 && players_0.TitleDrug.ContainsKey(1008001478);
							if (flag26)
							{
								bool flag27 = players_0.Config.ChuyenDoiToc_OnOff != 1 && players_0.Config.ChuyenDoiToc_OnOff != 0;
								if (flag27)
								{
									sendingClass.Write(136);
								}
								else
								{
									sendingClass.Write(8);
								}
							}
							else
							{
								bool flag28 = players_0.Config.VoHuanSwitchOnOff != 0;
								if (flag28)
								{
									bool flag29 = players_0.Config.ChuyenDoiToc_OnOff != 1 && players_0.Config.ChuyenDoiToc_OnOff != 0;
									if (flag29)
									{
										sendingClass.Write(129);
									}
									else
									{
										sendingClass.Write(1);
									}
								}
								else
								{
									bool flag30 = players_0.Config.VoHuanSwitchOnOff == 0;
									if (flag30)
									{
										bool flag31 = players_0.Config.ChuyenDoiToc_OnOff != 1 && players_0.Config.ChuyenDoiToc_OnOff != 0;
										if (flag31)
										{
											sendingClass.Write(128);
										}
										else
										{
											sendingClass.Write(0);
										}
									}
									else
									{
										sendingClass.Write(0);
									}
								}
							}
						}
						sendingClass.Write2(0);
						float nhanVatToaDo_X = players_0.NhanVatToaDo_X;
						float nhanVatToaDo_Z = players_0.NhanVatToaDo_Z;
						float nhanVatToaDo_Y = players_0.NhanVatToaDo_Y;
						sendingClass.Write(players_0.NhanVatToaDo_X);
						sendingClass.Write(players_0.NhanVatToaDo_Z);
						sendingClass.Write(players_0.NhanVatToaDo_Y);
						sendingClass.Write4(0);
						bool flag32 = players_0.CharacterBeast != null;
						if (flag32)
						{
							bool flag33 = players_0.CharacterBeast.CuoiThu == 1;
							if (flag33)
							{
								sendingClass.Write4(3);
							}
							else
							{
								sendingClass.Write4(0);
							}
						}
						else
						{
							sendingClass.Write4(255);
						}
						sendingClass.Write4(0);
						sendingClass.Write4(0);
						sendingClass.Write4(0);
						sendingClass.Write4(players_0.Player_WuXun);
						bool flag34 = players_0.NhanVatToaDo_BanDo == 801;
						if (flag34)
						{
							sendingClass.Write4(0);
						}
						else
						{
							sendingClass.Write4(players_0.NhanVatThienVaAc);
						}
						bool flag35 = World.Show_Icon_VipMember != 0;
						if (flag35)
						{
							bool flag36 = players_0.FLD_Member_VIP == 1;
							if (flag36)
							{
								sendingClass.Write4(2);
							}
							else
							{
								bool flag37 = players_0.FLD_Member_VIP == 2;
								if (flag37)
								{
									sendingClass.Write4(3);
								}
								else
								{
									bool flag38 = players_0.FLD_Member_VIP == 3;
									if (flag38)
									{
										sendingClass.Write4(1);
									}
									else
									{
										bool flag39 = players_0.FLD_Member_VIP == 4;
										if (flag39)
										{
											sendingClass.Write4(4);
										}
										else
										{
											sendingClass.Write4(this.FLD_Member_VIP);
										}
									}
								}
							}
						}
						else
						{
							bool flag40 = players_0.AppendStatusList != null;
							if (flag40)
							{
								sendingClass.Write4(0);
							}
							else
							{
								sendingClass.Write4(0);
							}
						}
						bool flag41 = players_0.CharacterPKMode != 0 && players_0.NhanVatToaDo_BanDo != 801 && players_0.GMMode != 8;
						if (flag41)
						{
							sendingClass.Write2(players_0.CharacterPKMode);
						}
						else
						{
							sendingClass.Write2(0);
						}
						sendingClass.Write2(players_0.StealthMode);
						sendingClass.Write(0);
						sendingClass.Write4(0);
						bool flag42 = World.Show_Icon_VipMember != 0;
						if (flag42)
						{
							bool flag43 = players_0.FLD_Member_VIP == 5;
							if (flag43)
							{
								sendingClass.Write2(1);
							}
							else
							{
								bool flag44 = players_0.FLD_Member_VIP == 6;
								if (flag44)
								{
									sendingClass.Write2(2);
								}
								else
								{
									bool flag45 = players_0.FLD_Member_VIP == 7;
									if (flag45)
									{
										sendingClass.Write2(8);
									}
									else
									{
										bool flag46 = players_0.FLD_Member_VIP == 8;
										if (flag46)
										{
											sendingClass.Write2(20);
										}
										else
										{
											bool flag47 = players_0.FLD_Member_VIP == 9;
											if (flag47)
											{
												sendingClass.Write2(32);
											}
											else
											{
												bool flag48 = players_0.FLD_Member_VIP == 10;
												if (flag48)
												{
													sendingClass.Write2(64);
												}
												else
												{
													sendingClass.Write2(0);
												}
											}
										}
									}
								}
							}
						}
						else
						{
							bool flag49 = players_0.AppendStatusList != null;
							if (flag49)
							{
								bool flag50 = players_0.AppendStatusList.ContainsKey(1008000188);
								if (flag50)
								{
									sendingClass.Write2(1);
								}
								else
								{
									bool flag51 = players_0.AppendStatusList.ContainsKey(1008000252);
									if (flag51)
									{
										sendingClass.Write2(20);
									}
									else
									{
										bool flag52 = players_0.AppendStatusList.ContainsKey(1008000245);
										if (flag52)
										{
											sendingClass.Write2(8);
										}
										else
										{
											bool flag53 = players_0.AppendStatusList.ContainsKey(1008000232);
											if (flag53)
											{
												sendingClass.Write2(6);
											}
											else
											{
												sendingClass.Write2(0);
											}
										}
									}
								}
							}
							else
							{
								sendingClass.Write2(0);
							}
						}
						Converter.ToString(sendingClass.ToArray3());
						sendingClass.Write(players_0.CharacterNameTemplate, 0, 16);
						sendingClass.Write(players_0.CharacterNameTemplate, 16, 16);
						sendingClass.Write(players_0.CharacterNameTemplate, 32, 16);
						Converter.ToString(sendingClass.ToArray3());
						sendingClass.Write(0);
						bool flag54 = players_0.Config.RauQua_SwitchOnOff == 1;
						if (flag54)
						{
							bool flag55 = players_0.AppendStatusList != null;
							if (flag55)
							{
								bool flag56 = !players_0.AppendStatusList.ContainsKey(1008000240) && !players_0.AppendStatusList.ContainsKey(1008000241) && !players_0.AppendStatusList.ContainsKey(1008000242);
								if (flag56)
								{
									bool flag57 = !players_0.AppendStatusList.ContainsKey(1008000250) && !players_0.AppendStatusList.ContainsKey(1008000251);
									if (flag57)
									{
										bool flag58 = !players_0.AppendStatusList.ContainsKey(1008000304) && !players_0.AppendStatusList.ContainsKey(1008000305);
										if (flag58)
										{
											bool flag59 = !players_0.AppendStatusList.ContainsKey(1008000306) && !players_0.AppendStatusList.ContainsKey(1008000307);
											if (flag59)
											{
												bool flag60 = !players_0.AppendStatusList.ContainsKey(1008000325) && !players_0.AppendStatusList.ContainsKey(1008000326);
												if (flag60)
												{
													bool flag61 = !players_0.AppendStatusList.ContainsKey(1008001111) && !players_0.AppendStatusList.ContainsKey(1008001112);
													if (flag61)
													{
														bool flag62 = !players_0.AppendStatusList.ContainsKey(1008002385) && !players_0.AppendStatusList.ContainsKey(1008002386) && !players_0.AppendStatusList.ContainsKey(1008002410) && !players_0.AppendStatusList.ContainsKey(1008002411) && !players_0.AppendStatusList.ContainsKey(1008002412);
														if (flag62)
														{
															sendingClass.Write4(0);
														}
														else
														{
															sendingClass.Write4(6);
														}
													}
													else
													{
														sendingClass.Write4(5);
													}
												}
												else
												{
													sendingClass.Write4(4);
												}
											}
											else
											{
												sendingClass.Write4(3);
											}
										}
										else
										{
											sendingClass.Write4(3);
										}
									}
									else
									{
										sendingClass.Write4(2);
									}
								}
								else
								{
									sendingClass.Write4(1);
								}
							}
							else
							{
								sendingClass.Write4(0);
							}
						}
						else
						{
							sendingClass.Write4(0);
						}
						Converter.ToString(sendingClass.ToArray3());
						bool flag63 = players_0.FLD_Couple.Length != 0;
						if (flag63)
						{
							sendingClass.Write(1);
							sendingClass.WriteName(players_0.FLD_Couple);
							bool flag64 = players_0.WhetherMarried == 1;
							if (flag64)
							{
								sendingClass.Write2(players_0.FLD_loveDegreeLevel);
							}
							else
							{
								sendingClass.Write2(0);
							}
						}
						else
						{
							sendingClass.Write(0);
							sendingClass.WriteName(string.Empty);
							sendingClass.Write2(0);
						}
						sendingClass.Write(1);
						sendingClass.Write(0);
						bool flag65 = players_0.NhanVatToaDo_BanDo != 9001 && players_0.NhanVatToaDo_BanDo != 9101 && players_0.NhanVatToaDo_BanDo != 9201;
						if (flag65)
						{
							sendingClass.Write(players_0.Item_Wear[3].FLD_FJ_TienHoa);
							sendingClass.Write(players_0.Item_Wear[3].FLDThuocTinhLoaiHinh);
							sendingClass.Write(players_0.Item_Wear[3].FLDThuocTinhSoLuong);
						}
						else
						{
							sendingClass.Write(0);
							sendingClass.Write(0);
							sendingClass.Write(0);
						}
						bool flag66 = players_0.NhanVatToaDo_BanDo == 801;
						if (flag66)
						{
							bool flag67 = players_0.TheLucChien_PhePhai == "Chinh";
							if (flag67)
							{
								sendingClass.Write2(1);
							}
							else
							{
								sendingClass.Write2(0);
							}
						}
						else
						{
							sendingClass.Write2(0);
						}
						sendingClass.Write2(2);
						bool flag68 = players_0.NhanVatToaDo_BanDo != 9001 && players_0.NhanVatToaDo_BanDo != 9101 && players_0.NhanVatToaDo_BanDo != 9201;
						if (flag68)
						{
							sendingClass.Write4(players_0.VoHuanGiaiDoan);
							sendingClass.Write2(players_0.FLD_HonorID);
						}
						else
						{
							sendingClass.Write4(0);
							sendingClass.Write2(0);
						}
						bool flag69 = players_0.GMMode != 0;
						if (flag69)
						{
							sendingClass.Write2(players_0.HieuUngSauLung);
						}
						else
						{
							bool flag70 = World.ConfigHieuUngSauLung != "";
							if (flag70)
							{
								int num2 = 0;
								string[] array = World.ConfigHieuUngSauLung.Split(new char[] { ';' });
								for (int i = 0; i < array.Length; i++)
								{
									bool flag71 = array[i] != "";
									if (flag71)
									{
										string[] array2 = array[i].Split(new char[] { ',' });
										bool flag72 = players_0.AppendStatusList.ContainsKey(int.Parse(array2[0]));
										if (flag72)
										{
											num2 = int.Parse(array2[1]);
										}
										bool flag73 = num2 == 0 && players_0.TitleDrug.ContainsKey(int.Parse(array2[0]));
										if (flag73)
										{
											num2 = int.Parse(array2[1]);
										}
									}
								}
								sendingClass.Write2(num2);
							}
							else
							{
								bool flag74 = players_0.NhanVatToaDo_BanDo == 801;
								if (flag74)
								{
									sendingClass.Write2(0);
								}
								else
								{
									bool flag75 = players_0.NhanVatToaDo_BanDo != 9001 && players_0.NhanVatToaDo_BanDo != 9101 && players_0.NhanVatToaDo_BanDo != 9201;
									if (flag75)
									{
										bool flag76 = players_0.NhanVatToaDo_BanDo == 7301;
										if (flag76)
										{
											bool flag77 = players_0.GangCharacterLevel == 6;
											if (flag77)
											{
												sendingClass.Write2(1);
											}
											else
											{
												sendingClass.Write2(0);
											}
										}
										else
										{
											sendingClass.Write2(this.TitleRanking);
										}
									}
									else
									{
										sendingClass.Write2(0);
									}
								}
							}
						}
						sendingClass.Write(players_0.MartialTitleType);
						bool flag78 = players_0.CharacterBeast != null;
						if (flag78)
						{
							bool flag79 = players_0.NhanVatToaDo_BanDo != 9001 && players_0.NhanVatToaDo_BanDo != 9101 && players_0.NhanVatToaDo_BanDo != 9201;
							if (flag79)
							{
								sendingClass.Write(1);
								sendingClass.Write2(players_0.CharacterBeastFullServiceID);
								sendingClass.WriteString(players_0.CharacterBeast.Name, 16);
								sendingClass.Write4(0);
								sendingClass.Write1(players_0.CharacterBeast.FLD_LEVEL);
								sendingClass.Write1(players_0.CharacterBeast.FLD_JOB_LEVEL);
								sendingClass.Write1(players_0.CharacterBeast.FLD_JOB);
								sendingClass.Write1(players_0.CharacterBeast.Bs);
								sendingClass.Write1(0);
								sendingClass.Write1(players_0.CharacterBeast.Bs);
								bool flag80 = players_0.CharacterBeast.VoCongMoi[0, 3] != null;
								if (flag80)
								{
									sendingClass.Write4(players_0.CharacterBeast.VoCongMoi[0, 3].FLD_PID);
								}
								else
								{
									bool flag81 = players_0.CharacterBeast.VoCongMoi[0, 2] != null;
									if (flag81)
									{
										sendingClass.Write4(players_0.CharacterBeast.VoCongMoi[0, 2].FLD_PID);
									}
									else
									{
										bool flag82 = players_0.CharacterBeast.VoCongMoi[0, 1] != null;
										if (flag82)
										{
											sendingClass.Write4(players_0.CharacterBeast.VoCongMoi[0, 1].FLD_PID);
										}
										else
										{
											sendingClass.Write4(0);
										}
									}
								}
								sendingClass.Write4(3);
								for (int j = 0; j < 4; j++)
								{
									sendingClass.Write4((int)players_0.CharacterBeast.ThuCungVaTrangBi[j].GetVatPham_ID);
								}
								sendingClass.Write(0);
								sendingClass.Write4(256);
							}
							else
							{
								sendingClass.Write2(0);
								for (int k = 0; k < 14; k++)
								{
									sendingClass.Write4(0);
								}
							}
						}
						else
						{
							sendingClass.Write2(0);
							for (int l = 0; l < 14; l++)
							{
								sendingClass.Write4(0);
							}
						}
						sendingClass.Write4(0);
						bool flag83 = players_0.KiemTraLietNhatViemViemTrangThai() && players_0.KiemTraDocXaXuatDongTrangThai() && players_0.KiemTraAiHongBienDaTrangThai() && this.KiemTraTriTanTrangThai();
						if (flag83)
						{
							sendingClass.Write2(71);
						}
						else
						{
							bool flag84 = players_0.KiemTraDocXaXuatDongTrangThai() && players_0.KiemTraAiHongBienDaTrangThai() && this.KiemTraTriTanTrangThai();
							if (flag84)
							{
								sendingClass.Write2(69);
							}
							else
							{
								bool flag85 = players_0.KiemTraLietNhatViemViemTrangThai() && players_0.KiemTraDocXaXuatDongTrangThai() && players_0.KiemTraAiHongBienDaTrangThai();
								if (flag85)
								{
									sendingClass.Write2(7);
								}
								else
								{
									bool flag86 = players_0.KiemTraDocXaXuatDongTrangThai() && this.KiemTraTriTanTrangThai();
									if (flag86)
									{
										sendingClass.Write2(66);
									}
									else
									{
										bool flag87 = players_0.KiemTraAiHongBienDaTrangThai() && this.KiemTraTriTanTrangThai();
										if (flag87)
										{
											sendingClass.Write2(68);
										}
										else
										{
											bool flag88 = players_0.KiemTraLietNhatViemViemTrangThai() && this.KiemTraTriTanTrangThai();
											if (flag88)
											{
												sendingClass.Write2(65);
											}
											else
											{
												bool flag89 = players_0.KiemTraLietNhatViemViemTrangThai() && players_0.KiemTraDocXaXuatDongTrangThai();
												if (flag89)
												{
													sendingClass.Write2(3);
												}
												else
												{
													bool flag90 = players_0.KiemTraLietNhatViemViemTrangThai() && players_0.KiemTraAiHongBienDaTrangThai();
													if (flag90)
													{
														sendingClass.Write2(5);
													}
													else
													{
														bool flag91 = players_0.KiemTraDocXaXuatDongTrangThai() && players_0.KiemTraAiHongBienDaTrangThai();
														if (flag91)
														{
															sendingClass.Write2(6);
														}
														else
														{
															bool flag92 = players_0.KiemTraTriTanTrangThai();
															if (flag92)
															{
																sendingClass.Write2(64);
															}
															else
															{
																bool flag93 = players_0.KiemTraLietNhatViemViemTrangThai();
																if (flag93)
																{
																	sendingClass.Write2(1);
																}
																else
																{
																	bool flag94 = players_0.KiemTraDocXaXuatDongTrangThai();
																	if (flag94)
																	{
																		sendingClass.Write2(2);
																	}
																	else
																	{
																		bool flag95 = players_0.KiemTraAiHongBienDaTrangThai();
																		if (flag95)
																		{
																			sendingClass.Write2(4);
																		}
																		else
																		{
																			sendingClass.Write2(0);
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
						bool flag96 = players_0.Item_Wear[0].FLD_CuongHoaSoLuong == 15 && players_0.Item_Wear[1].FLD_CuongHoaSoLuong == 15 && players_0.Item_Wear[2].FLD_CuongHoaSoLuong == 15 && players_0.Item_Wear[4].FLD_CuongHoaSoLuong == 15 && players_0.Item_Wear[5].FLD_CuongHoaSoLuong == 15;
						if (flag96)
						{
							sendingClass.Write2(1);
						}
						else
						{
							sendingClass.Write2(0);
						}
						bool flag97 = players_0.NhanVatToaDo_BanDo != 9001 && players_0.NhanVatToaDo_BanDo != 9101 && players_0.NhanVatToaDo_BanDo != 9201;
						if (flag97)
						{
							bool flag98 = players_0.Item_Wear[3].FLD_CuongHoaSoLuong == 15;
							if (flag98)
							{
								sendingClass.Write2(1);
							}
							else
							{
								sendingClass.Write2(0);
							}
						}
						else
						{
							sendingClass.Write2(0);
						}
						sendingClass.Write(0);
						sendingClass.Write4(uint.MaxValue);
						bool flag99 = players_0.Item_Wear[3].FLD_FJ_SucManh4ViThan != 0;
						if (flag99)
						{
							sendingClass.Write2(players_0.Item_Wear[3].FLD_FJ_SucManh4ViThan);
						}
						else
						{
							sendingClass.Write2(0);
						}
						sendingClass.Write(0);
						sendingClass.Write2(0);
						sendingClass.Write(2);
						sendingClass.Write4((int)players_0.Item_Wear[15].GetVatPham_ID);
						sendingClass.Write4(0);
						sendingClass.Write4(players_0.Item_Wear[15].FLD_MAGIC1);
						sendingClass.Write4(players_0.Item_Wear[15].FLD_MAGIC2);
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
						sendingClass.Write4(0);
						sendingClass.Write4(0);
						bool flag100 = players_0.CharacterBeast != null;
						if (flag100)
						{
							bool flag101 = players_0.CharacterBeast.ThuBay == 1;
							if (flag101)
							{
								sendingClass.Write(1);
							}
							else
							{
								sendingClass.Write(0);
							}
						}
						else
						{
							sendingClass.Write(0);
						}
						sendingClass.Write4(0);
						sendingClass.Write4(0);
						Converter.ToString(sendingClass.ToArray3());
						sendingClass2 = sendingClass;
					}
				}
			}
			catch (Exception ex)
			{
				string[] array3 = new string[8];
				array3[0] = "GetUpdatedCharacterData  error";
				array3[1] = this.Client.WorldId.ToString();
				array3[2] = "|";
				array3[3] = this.Client.ToString();
				array3[4] = "  ";
				array3[5] = Converter.ToString(sendingClass.ToArray3());
				array3[6] = "  ";
				string[] array4 = array3;
				array4[7] = ((ex != null) ? ex.ToString() : null);
				Form1.WriteLine(1, string.Concat(array4));
				sendingClass2 = null;
			}
			return sendingClass2;
		}

		// Token: 0x06000F9E RID: 3998 RVA: 0x0019A1F0 File Offset: 0x001983F0
		public void UpdateBroadcastCharacterData()
		{
			try
			{
				SendingClass updatedCharacterData = this.GetUpdatedCharacterData(this.Client.Player);
				bool flag = updatedCharacterData != null;
				if (flag)
				{
					this.SendCurrentRangeBroadcastData(updatedCharacterData, 25600, this.CharacterFullServerID);
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, string.Concat(new object[]
				{
					"UpdateBroadcastCharacterData      error",
					this.Client.WorldId,
					"|",
					this.Client.ToString(),
					"      ",
					(ex != null) ? ex.ToString() : null
				}));
			}
		}

		// Token: 0x06000F9F RID: 3999 RVA: 0x0019A2A0 File Offset: 0x001984A0
		public void HeadGlow()
		{
			try
			{
				byte[] array = Converter.hexStringToByte("AA551E00DC0102311000DC0100000000000001000000FFEF0100000000000000000055AA");
				Buffer.BlockCopy(BitConverter.GetBytes(this.CharacterFullServerID), 0, array, 4, 2);
				Buffer.BlockCopy(BitConverter.GetBytes(this.CharacterFullServerID), 0, array, 10, 2);
				bool flag = this.Client != null;
				if (flag)
				{
					this.Client.Send_Map_Data(array, array.Length);
				}
				this.SendCurrentRangeBroadcastData(array, array.Length);
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06000FA0 RID: 4000 RVA: 0x0019A328 File Offset: 0x00198528
		public void HeadGlow(Players players_0)
		{
			try
			{
				byte[] array = Converter.hexStringToByte("AA551E00DC0102311000DC0100000000000001000000FFEF0100000000000000000055AA");
				Buffer.BlockCopy(BitConverter.GetBytes(players_0.CharacterFullServerID), 0, array, 4, 2);
				Buffer.BlockCopy(BitConverter.GetBytes(players_0.CharacterFullServerID), 0, array, 10, 2);
				bool flag = this.Client != null;
				if (flag)
				{
					this.Client.Send_Map_Data(array, array.Length);
				}
				this.SendCurrentRangeBroadcastData(array, array.Length);
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06000FA1 RID: 4001 RVA: 0x0019A3B0 File Offset: 0x001985B0
		public void UpdateCharacterData(Players players_0)
		{
			try
			{
				SendingClass updatedCharacterData = this.GetUpdatedCharacterData(players_0);
				bool flag = updatedCharacterData != null;
				if (flag)
				{
					this.Client.SendPak(updatedCharacterData, 25600, players_0.CharacterFullServerID);
				}
				bool flag2 = updatedCharacterData.Length < 224;
				if (flag2)
				{
					string text = Converter.ToString(updatedCharacterData.ToArray3());
					Form1.WriteLine(100, string.Concat(new object[] { "UpdateCharacterData", updatedCharacterData.Length, "      ", text }));
				}
				bool flag3 = players_0.CuaHangCaNhan != null;
				if (flag3)
				{
					this.UpdateCuaHangCaNhanData(players_0);
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, string.Concat(new object[]
				{
					"UpdateCharacterData      error",
					this.Client.WorldId,
					"|",
					this.Client.ToString(),
					"      ",
					(ex != null) ? ex.ToString() : null
				}));
			}
		}

		// Token: 0x06000FA2 RID: 4002 RVA: 0x0019A4CC File Offset: 0x001986CC
		public void UpdateCuaHangCaNhanData(Players players_0)
		{
			bool cuaHangCaNhanPhaiChangMoRa = players_0.CuaHangCaNhan.CuaHangCaNhanPhaiChangMoRa;
			if (cuaHangCaNhanPhaiChangMoRa)
			{
				SendingClass sendingClass = new SendingClass();
				sendingClass.Write4(1);
				sendingClass.Write4(players_0.CharacterFullServerID);
				sendingClass.Write4(players_0.CharacterFullServerID);
				sendingClass.Write2((int)((byte)players_0.CuaHangCaNhan.StoreName.Length));
				sendingClass.Write(players_0.CuaHangCaNhan.StoreName, 0, players_0.CuaHangCaNhan.StoreName.Length);
				bool flag = this.Client != null;
				if (flag)
				{
					this.Client.SendPak(sendingClass, 51712, this.CharacterFullServerID);
				}
			}
		}

		// Token: 0x06000FA3 RID: 4003 RVA: 0x0019A574 File Offset: 0x00198774
		public bool KiemTraHongNguyetCuongPhongTrangThai()
		{
			return this.GetAddState(700313);
		}

		// Token: 0x06000FA4 RID: 4004 RVA: 0x0019A594 File Offset: 0x00198794
		public bool KiemTraAiHongBienDaTrangThai()
		{
			return this.GetAddState(700604);
		}

		// Token: 0x06000FA5 RID: 4005 RVA: 0x0019A5B4 File Offset: 0x001987B4
		public bool KiemTraManNguyetCuongPhongTrangThai()
		{
			return this.GetAddState(700343) || this.NoKhi;
		}

		// Token: 0x06000FA6 RID: 4006 RVA: 0x0019A5DC File Offset: 0x001987DC
		public bool KiemTraDocXaXuatDongTrangThai()
		{
			return this.GetAddState(700314);
		}

		// Token: 0x06000FA7 RID: 4007 RVA: 0x0019A5FC File Offset: 0x001987FC
		public bool KiemTraTriTanTrangThai()
		{
			return this.GetAddState(700667);
		}

		// Token: 0x06000FA8 RID: 4008 RVA: 0x0019A61C File Offset: 0x0019881C
		public bool KiemTraLietNhatViemViemTrangThai()
		{
			return this.GetAddState(700344);
		}

		// Token: 0x06000FA9 RID: 4009 RVA: 0x0019A63C File Offset: 0x0019883C
		public bool KiemTraTruongHongQuanThienTrangThai()
		{
			return this.GetAddState(700603);
		}

		// Token: 0x06000FAA RID: 4010 RVA: 0x0019A65C File Offset: 0x0019885C
		public bool KiemTraHopAmTrangThai()
		{
			return this.AppendStatusList.ContainsKey(900401) || this.AppendStatusList.ContainsKey(900402) || this.AppendStatusList.ContainsKey(900403);
		}

		// Token: 0x06000FAB RID: 4011 RVA: 0x0019A6A8 File Offset: 0x001988A8
		public void ChangeEquipmentLocation(int int_109, int int_110, int int_111, int int_112, byte[] byte_0, int int_113)
		{
			try
			{
				int num = BitConverter.ToInt32(byte_0, 8);
				bool flag = int_109 == 1 && int_111 == 0;
				if (flag)
				{
					num = (int)this.Item_Wear[int_112].GetVatPham_ID;
					bool flag2 = this.Item_Wear[int_112].FLD_Intrgration == 1;
					if (flag2)
					{
						num -= 5000;
					}
				}
				byte[] array = Converter.hexStringToByte("AA55820098011B0074000100000001000003010000002F2724060000000042EEF80500000000010000000000000000030100640100000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000E8030000000000000000000000000000000000000000000000000000000000000000000055AA");
				byte[] bytes = BitConverter.GetBytes(int_109);
				byte[] bytes2 = BitConverter.GetBytes(int_110);
				byte[] bytes3 = BitConverter.GetBytes(int_111);
				byte[] bytes4 = BitConverter.GetBytes(int_112);
				Buffer.BlockCopy(bytes, 0, array, 14, 1);
				Buffer.BlockCopy(bytes2, 0, array, 15, 1);
				Buffer.BlockCopy(bytes3, 0, array, 16, 1);
				Buffer.BlockCopy(bytes4, 0, array, 17, 1);
				Buffer.BlockCopy(BitConverter.GetBytes(int_113), 0, array, 18, 4);
				Buffer.BlockCopy(byte_0, 0, array, 22, 8);
				Buffer.BlockCopy(BitConverter.GetBytes(num), 0, array, 30, 4);
				Buffer.BlockCopy(BitConverter.GetBytes(int_113), 0, array, 38, 4);
				Buffer.BlockCopy(bytes, 0, array, 48, 1);
				Buffer.BlockCopy(bytes2, 0, array, 49, 1);
				Buffer.BlockCopy(bytes3, 0, array, 46, 1);
				Buffer.BlockCopy(bytes4, 0, array, 47, 1);
				Buffer.BlockCopy(BitConverter.GetBytes(this.CharacterFullServerID), 0, array, 4, 2);
				bool flag3 = this.Client != null;
				if (flag3)
				{
					this.Client.Send_Map_Data(array, array.Length);
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000FAC RID: 4012 RVA: 0x0019A830 File Offset: 0x00198A30
		public void IncreaseItem3(byte[] byte_0, byte[] byte_1, int int_109, byte[] byte_2, byte[] byte_3)
		{
			try
			{
				ItmeClass itmeClass;
				bool flag = World.Itme.TryGetValue(BitConverter.ToInt32(byte_1, 0), out itmeClass);
				if (flag)
				{
					byte[] array = Converter.hexStringToByte("AA557200940223006400010000008716E567818320060208AF2F000000000100000000000000010F020F00020000470D0300000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000C3E755AA");
					byte[] array2 = new byte[World.KichThuoc_Cua1VatPham_TrongDatabase];
					bool flag2 = itmeClass.FLD_SIDE != 0;
					if (flag2)
					{
						byte[] array3 = new byte[4];
						Buffer.BlockCopy(byte_3, 0, array3, 0, 4);
						X_Vat_Pham_Loai characterItemType = this.GetCharacterItemType(BitConverter.ToInt32(byte_1, 0), BitConverter.ToInt32(array3, 0), false);
						bool flag3 = BitConverter.ToInt32(byte_1, 0) != 1008000044 && BitConverter.ToInt32(byte_1, 0) != 1008000045;
						if (flag3)
						{
							bool flag4 = characterItemType != null;
							if (flag4)
							{
								int_109 = characterItemType.VatPhamViTri;
								byte_0 = characterItemType.ItemGlobal_ID;
								byte_2 = BitConverter.GetBytes(BitConverter.ToInt32(characterItemType.VatPhamSoLuong, 0) + BitConverter.ToInt32(byte_2, 0));
							}
						}
						else
						{
							byte_0 = BitConverter.GetBytes(RxjhClass.GetDBItmeId());
							byte_2 = BitConverter.GetBytes(BitConverter.ToInt32(byte_2, 0));
						}
					}
					else
					{
						byte_2 = BitConverter.GetBytes(1);
					}
					Buffer.BlockCopy(byte_0, 0, array2, 0, 8);
					Buffer.BlockCopy(byte_1, 0, array2, 8, 4);
					Buffer.BlockCopy(byte_2, 0, array2, 12, 4);
					Buffer.BlockCopy(byte_3, 0, array2, 16, byte_3.Length);
					Buffer.BlockCopy(BitConverter.GetBytes(int_109), 0, array, 39, 2);
					Buffer.BlockCopy(array2, 0, array, 14, 12);
					Buffer.BlockCopy(array2, 12, array, 30, 4);
					Buffer.BlockCopy(array2, 16, array, 46, byte_3.Length);
					this.Item_In_Bag[int_109].VatPham_byte = array2;
					Buffer.BlockCopy(BitConverter.GetBytes(this.CharacterFullServerID), 0, array, 4, 2);
					bool flag5 = this.Client != null;
					if (flag5)
					{
						this.Client.Send_Map_Data(array, array.Length);
					}
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, string.Concat(new object[]
				{
					"IncreaseItemerror66  [",
					this.Userid,
					"][",
					this.UserName,
					"]  Position[",
					int_109,
					"]  SoLuong[",
					BitConverter.ToInt32(byte_2, 0),
					"]",
					ex.Message
				}));
			}
		}

		// Token: 0x06000FAD RID: 4013 RVA: 0x0019AA8C File Offset: 0x00198C8C
		public void ShowBigPrint(int int_109, int int_110)
		{
			try
			{
				using (SendingClass sendingClass = new SendingClass())
				{
					sendingClass.Write4(int_109);
					sendingClass.Write4(int_110);
					sendingClass.Write4(0);
					bool flag = this.Client != null;
					if (flag)
					{
						this.Client.SendPak(sendingClass, 35072, this.CharacterFullServerID);
						this.SendCurrentRangeBroadcastData(sendingClass, 35072, this.CharacterFullServerID);
					}
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "xszerror!" + ex.Message);
			}
		}

		// Token: 0x06000FAE RID: 4014 RVA: 0x0019AB40 File Offset: 0x00198D40
		public void ItemUse(int int_109, int int_110, int int_111)
		{
			Buffer.GetBytes(int_110);
			Buffer.GetBytes(int_111);
			int num = Buffer.ToInt32((int_109 != 1) ? this.CharacterBeast.ThuCung_Thanh_TrangBi[int_110].VatPham_ID : this.Item_In_Bag[int_110].VatPham_ID, 0);
			bool flag = int_109 == 1;
			if (flag)
			{
				bool flag2 = Buffer.ToInt32(this.Item_In_Bag[int_110].VatPhamSoLuong, 0) <= int_111;
				if (flag2)
				{
					this.Item_In_Bag[int_110].VatPham_byte = new byte[World.KichThuoc_Cua1VatPham_TrongDatabase];
					Buffer.GetBytes(0);
				}
				else
				{
					byte[] bytes = Buffer.GetBytes(Buffer.ToInt32(this.Item_In_Bag[int_110].VatPhamSoLuong, 0) - int_111);
					this.Item_In_Bag[int_110].VatPhamSoLuong = bytes;
				}
			}
			else
			{
				bool flag3 = Buffer.ToInt32(this.CharacterBeast.ThuCung_Thanh_TrangBi[int_110].VatPhamSoLuong, 0) <= int_111;
				if (flag3)
				{
					this.CharacterBeast.ThuCung_Thanh_TrangBi[int_110].VatPham_byte = new byte[World.KichThuoc_Cua1VatPham_TrongDatabase];
					Buffer.GetBytes(0);
				}
				else
				{
					byte[] bytes2 = Buffer.GetBytes(Buffer.ToInt32(this.CharacterBeast.ThuCung_Thanh_TrangBi[int_110].VatPhamSoLuong, 0) - int_111);
					this.CharacterBeast.ThuCung_Thanh_TrangBi[int_110].VatPhamSoLuong = bytes2;
				}
			}
			SendingClass sendingClass = new SendingClass();
			sendingClass.Write1(int_109);
			sendingClass.Write1(int_110);
			sendingClass.Write2(0);
			sendingClass.Write8(this.Item_In_Bag[int_110].GetVatPham_ID);
			bool flag4 = int_111 == 0;
			if (flag4)
			{
				bool flag5 = int_109 == 1;
				if (flag5)
				{
					sendingClass.Write4(this.Item_In_Bag[int_110].GetVatPhamSoLuong);
				}
				else
				{
					sendingClass.Write4(this.CharacterBeast.ThuCung_Thanh_TrangBi[int_110].GetVatPhamSoLuong);
				}
			}
			else
			{
				sendingClass.Write4(int_111);
			}
			bool flag6 = int_109 == 1;
			if (flag6)
			{
				sendingClass.Write4(this.Item_In_Bag[int_110].GetVatPhamSoLuong);
			}
			else
			{
				sendingClass.Write4(this.CharacterBeast.ThuCung_Thanh_TrangBi[int_110].GetVatPhamSoLuong);
			}
			bool flag7 = int_109 == 1 && num == 1700101;
			if (flag7)
			{
				sendingClass.Write4(10111);
			}
			else
			{
				sendingClass.Write4(0);
			}
			sendingClass.Write4(0);
			bool flag8 = this.Client != null;
			if (flag8)
			{
				this.Client.SendPak(sendingClass, 15104, this.CharacterFullServerID);
			}
		}

		// Token: 0x06000FAF RID: 4015 RVA: 0x0019ADB0 File Offset: 0x00198FB0
		public void ItemUseRing(int int_109, int int_110, int int_111)
		{
			byte[] array = Converter.hexStringToByte("AA55220000003B001400010A000065CA9A3B010000006100000000000000000000000000000055AAA");
			Buffer.BlockCopy(BitConverter.GetBytes(int_109), 0, array, 11, 2);
			Buffer.BlockCopy(this.Item_In_Bag[int_109].VatPham_ID, 0, array, 14, 4);
			Buffer.BlockCopy(BitConverter.GetBytes(int_111), 0, array, 18, 2);
			Buffer.BlockCopy(BitConverter.GetBytes(int_110), 0, array, 22, 4);
			Buffer.BlockCopy(BitConverter.GetBytes(this.CharacterFullServerID), 0, array, 4, 2);
			bool flag = this.Client != null;
			if (flag)
			{
				this.Client.Send_Map_Data(array, array.Length);
			}
		}

		// Token: 0x06000FB0 RID: 4016 RVA: 0x0019AE48 File Offset: 0x00199048
		public void ItemUse_SamTuyetNganNam(int int_109, int int_110)
		{
			try
			{
				bool poisoning = this.Poisoning;
				if (poisoning)
				{
					int_110 *= 2;
				}
				byte[] array = Converter.hexStringToByte("AA552B002C013B001C000105000065CA9A3B000000000100000009000000000000000000000000000000000000000055AA");
				byte[] array2 = new byte[4];
				Buffer.BlockCopy(this.Item_In_Bag[int_109].VatPham_byte, 20, array2, 0, 4);
				int num = BitConverter.ToInt32(array2, 0) - 2010000000 - int_110;
				Buffer.BlockCopy(BitConverter.GetBytes(int_109), 0, array, 11, 2);
				Buffer.BlockCopy(this.Item_In_Bag[int_109].VatPham_ID, 0, array, 14, 4);
				bool flag = num <= 0;
				if (flag)
				{
					bool flag2 = BitConverter.ToInt32(this.Item_In_Bag[int_109].VatPhamSoLuong, 0) <= 1;
					if (flag2)
					{
						Buffer.BlockCopy(BitConverter.GetBytes(0), 0, array, 26, 4);
						Buffer.BlockCopy(BitConverter.GetBytes(2010000000), 0, array, 30, 4);
						this.Item_In_Bag[int_109].VatPham_byte = new byte[World.KichThuoc_Cua1VatPham_TrongDatabase];
					}
					else
					{
						int num2 = BitConverter.ToInt32(this.Item_In_Bag[int_109].VatPhamSoLuong, 0) - 1;
						this.Item_In_Bag[int_109].VatPhamSoLuong = BitConverter.GetBytes(num2);
						int num3 = World.Get_DungLuong_MauSamSieuThi_DatLai((int)this.Item_In_Bag[int_109].GetVatPham_ID);
						bool flag3 = num3 != 0;
						if (flag3)
						{
							int num4 = 2010000000 + num3;
							Buffer.BlockCopy(BitConverter.GetBytes(num4), 0, this.Item_In_Bag[int_109].VatPham_byte, 20, 4);
							Buffer.BlockCopy(this.Item_In_Bag[int_109].VatPhamSoLuong, 0, array, 26, 4);
							Buffer.BlockCopy(BitConverter.GetBytes(num4), 0, array, 30, 4);
						}
						else
						{
							bool flag4 = this.Item_In_Bag[int_109].GetVatPham_ID != 1008000044L && this.Item_In_Bag[int_109].GetVatPham_ID != 1008000045L;
							if (flag4)
							{
								bool flag5 = this.Item_In_Bag[int_109].GetVatPham_ID != 1008000003L && this.Item_In_Bag[int_109].GetVatPham_ID != 1008000006L;
								if (flag5)
								{
									bool flag6 = this.Item_In_Bag[int_109].GetVatPham_ID != 1008000007L && this.Item_In_Bag[int_109].GetVatPham_ID != 1008000008L;
									if (flag6)
									{
										bool flag7 = this.Item_In_Bag[int_109].GetVatPham_ID != 1008000068L && this.Item_In_Bag[int_109].GetVatPham_ID != 1008000069L;
										if (flag7)
										{
											Buffer.BlockCopy(BitConverter.GetBytes(2010600000), 0, this.Item_In_Bag[int_109].VatPham_byte, 20, 4);
										}
										else
										{
											Buffer.BlockCopy(BitConverter.GetBytes(2011000000), 0, this.Item_In_Bag[int_109].VatPham_byte, 20, 4);
										}
									}
									else
									{
										Buffer.BlockCopy(BitConverter.GetBytes(2010400000), 0, this.Item_In_Bag[int_109].VatPham_byte, 20, 4);
									}
								}
								else
								{
									Buffer.BlockCopy(BitConverter.GetBytes(2011000000), 0, this.Item_In_Bag[int_109].VatPham_byte, 20, 4);
								}
							}
							else
							{
								Buffer.BlockCopy(BitConverter.GetBytes(2019999999), 0, this.Item_In_Bag[int_109].VatPham_byte, 20, 4);
							}
							Buffer.BlockCopy(this.Item_In_Bag[int_109].VatPhamSoLuong, 0, array, 26, 4);
							bool flag8 = this.Item_In_Bag[int_109].GetVatPham_ID != 1008000044L && this.Item_In_Bag[int_109].GetVatPham_ID != 1008000045L;
							if (flag8)
							{
								bool flag9 = this.Item_In_Bag[int_109].GetVatPham_ID != 1008000003L && this.Item_In_Bag[int_109].GetVatPham_ID != 1008000006L;
								if (flag9)
								{
									bool flag10 = this.Item_In_Bag[int_109].GetVatPham_ID != 1008000007L && this.Item_In_Bag[int_109].GetVatPham_ID != 1008000008L;
									if (flag10)
									{
										bool flag11 = this.Item_In_Bag[int_109].GetVatPham_ID != 1008000068L && this.Item_In_Bag[int_109].GetVatPham_ID != 1008000069L;
										if (flag11)
										{
											Buffer.BlockCopy(BitConverter.GetBytes(2010600000), 0, array, 30, 4);
										}
										else
										{
											Buffer.BlockCopy(BitConverter.GetBytes(2011000000), 0, array, 30, 4);
										}
									}
									else
									{
										Buffer.BlockCopy(BitConverter.GetBytes(2010400000), 0, array, 30, 4);
									}
								}
								else
								{
									Buffer.BlockCopy(BitConverter.GetBytes(2011000000), 0, array, 30, 4);
								}
							}
							else
							{
								Buffer.BlockCopy(BitConverter.GetBytes(2019999999), 0, array, 30, 4);
							}
						}
					}
				}
				else
				{
					Buffer.BlockCopy(BitConverter.GetBytes(num + 2010000000), 0, this.Item_In_Bag[int_109].VatPham_byte, 20, 4);
					Buffer.BlockCopy(this.Item_In_Bag[int_109].VatPhamSoLuong, 0, array, 26, 4);
					Buffer.BlockCopy(BitConverter.GetBytes(num + 2010000000), 0, array, 30, 4);
				}
				Buffer.BlockCopy(BitConverter.GetBytes(this.CharacterFullServerID), 0, array, 4, 2);
				bool flag12 = this.Client != null;
				if (flag12)
				{
					this.Client.Send_Map_Data(array, array.Length);
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000FB1 RID: 4017 RVA: 0x0019B3B0 File Offset: 0x001995B0
		public void ItemUse_VoSongCuuChuyenDan(int int_109, int int_110)
		{
			try
			{
				bool poisoning = this.Poisoning;
				if (poisoning)
				{
					int_110 *= 2;
				}
				byte[] array = Converter.hexStringToByte("AA552200FF033B001C00010000004DDC143C000000000100000001000000923192410000000055AA");
				byte[] array2 = new byte[4];
				Buffer.BlockCopy(this.Item_In_Bag[int_109].VatPham_byte, 20, array2, 0, 4);
				int num = (int)(((this.Item_In_Bag[int_109].GetVatPham_ID != 1008000077L) ? (((double)((BitConverter.ToInt32(array2, 0) - 1100000000) / 100 * this.CharacterMax_HP) - (double)int_110) / (double)(1000 * this.CharacterMax_HP)) : (((double)((BitConverter.ToInt32(array2, 0) - 1100000000) / 100 * this.CharacterMax_HP) - (double)int_110) / (double)(1000 * this.CharacterMax_HP))) * 100000.0);
				Buffer.BlockCopy(BitConverter.GetBytes(int_109), 0, array, 11, 2);
				Buffer.BlockCopy(this.Item_In_Bag[int_109].VatPham_ID, 0, array, 14, 4);
				bool flag = num <= 0;
				if (flag)
				{
					bool flag2 = BitConverter.ToInt32(this.Item_In_Bag[int_109].VatPhamSoLuong, 0) <= 1;
					if (flag2)
					{
						Buffer.BlockCopy(BitConverter.GetBytes(0), 0, array, 26, 4);
						Buffer.BlockCopy(BitConverter.GetBytes(1100000000), 0, array, 30, 4);
						this.Item_In_Bag[int_109].VatPham_byte = new byte[World.KichThuoc_Cua1VatPham_TrongDatabase];
					}
					else
					{
						int num2 = BitConverter.ToInt32(this.Item_In_Bag[int_109].VatPhamSoLuong, 0) - 1;
						this.Item_In_Bag[int_109].VatPhamSoLuong = BitConverter.GetBytes(num2);
						Buffer.BlockCopy(BitConverter.GetBytes(1100100000), 0, this.Item_In_Bag[int_109].VatPham_byte, 20, 4);
						Buffer.BlockCopy(this.Item_In_Bag[int_109].VatPhamSoLuong, 0, array, 26, 4);
						Buffer.BlockCopy(BitConverter.GetBytes(1100100000), 0, array, 30, 4);
					}
				}
				else
				{
					Buffer.BlockCopy(BitConverter.GetBytes(num + 1100000000), 0, this.Item_In_Bag[int_109].VatPham_byte, 20, 4);
					Buffer.BlockCopy(this.Item_In_Bag[int_109].VatPhamSoLuong, 0, array, 26, 4);
					Buffer.BlockCopy(BitConverter.GetBytes(num + 1100000000), 0, array, 30, 4);
				}
				Buffer.BlockCopy(BitConverter.GetBytes(this.CharacterFullServerID), 0, array, 4, 2);
				bool flag3 = this.Client != null;
				if (flag3)
				{
					this.Client.Send_Map_Data(array, array.Length);
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000FB2 RID: 4018 RVA: 0x0019B638 File Offset: 0x00199838
		public void ItemUse_VoSong_SamTuyetNganNam(int int_109, int int_110)
		{
			try
			{
				bool poisoning = this.Poisoning;
				if (poisoning)
				{
					int_110 *= 2;
				}
				byte[] array = Converter.hexStringToByte("AA552200FF033B001C00010000004DDC143C000000000100000001000000923192410000000055AA");
				byte[] array2 = new byte[4];
				Buffer.BlockCopy(this.Item_In_Bag[int_109].VatPham_byte, 20, array2, 0, 4);
				int num = (int)(((this.Item_In_Bag[int_109].GetVatPham_ID != 1008000078L) ? (((double)((BitConverter.ToInt32(array2, 0) - 1110000000) / 100 * this.CharacterMax_MP) - (double)int_110) / (double)(1000 * this.CharacterMax_MP)) : (((double)((BitConverter.ToInt32(array2, 0) - 1110000000) / 100 * this.CharacterMax_MP) - (double)int_110) / (double)(1000 * this.CharacterMax_MP))) * 100000.0);
				Buffer.BlockCopy(BitConverter.GetBytes(int_109), 0, array, 11, 2);
				Buffer.BlockCopy(this.Item_In_Bag[int_109].VatPham_ID, 0, array, 14, 4);
				bool flag = num <= 0;
				if (flag)
				{
					bool flag2 = BitConverter.ToInt32(this.Item_In_Bag[int_109].VatPhamSoLuong, 0) <= 1;
					if (flag2)
					{
						Buffer.BlockCopy(BitConverter.GetBytes(0), 0, array, 26, 4);
						Buffer.BlockCopy(BitConverter.GetBytes(1110000000), 0, array, 30, 4);
						this.Item_In_Bag[int_109].VatPham_byte = new byte[World.KichThuoc_Cua1VatPham_TrongDatabase];
					}
					else
					{
						int num2 = BitConverter.ToInt32(this.Item_In_Bag[int_109].VatPhamSoLuong, 0) - 1;
						this.Item_In_Bag[int_109].VatPhamSoLuong = BitConverter.GetBytes(num2);
						Buffer.BlockCopy(BitConverter.GetBytes(1110100000), 0, this.Item_In_Bag[int_109].VatPham_byte, 20, 4);
						Buffer.BlockCopy(this.Item_In_Bag[int_109].VatPhamSoLuong, 0, array, 26, 4);
						Buffer.BlockCopy(BitConverter.GetBytes(1110100000), 0, array, 30, 4);
					}
				}
				else
				{
					Buffer.BlockCopy(BitConverter.GetBytes(num + 1110000000), 0, this.Item_In_Bag[int_109].VatPham_byte, 20, 4);
					Buffer.BlockCopy(this.Item_In_Bag[int_109].VatPhamSoLuong, 0, array, 26, 4);
					Buffer.BlockCopy(BitConverter.GetBytes(num + 1110000000), 0, array, 30, 4);
				}
				Buffer.BlockCopy(BitConverter.GetBytes(this.CharacterFullServerID), 0, array, 4, 2);
				bool flag3 = this.Client != null;
				if (flag3)
				{
					this.Client.Send_Map_Data(array, array.Length);
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000FB3 RID: 4019 RVA: 0x0019B8C0 File Offset: 0x00199AC0
		public void SendDoorBadge2(byte[] byte_0, int int_109)
		{
			byte[] array = Converter.hexStringToByte("AA5518030A00EB000A036A42020001000100FF00FFFF00FF0000FF0000FFFF00FFFF00FFFF00FFFF00FFFF00FFFF00FFFFFF80FF00FFFFFF80FFFF80FFFF80FFFF80FF00FFFF00FF0000FF0000FF0000FFFF00FFFF00FFFF00FFFF00FFFF00FFFFFF80FF00FFFFFF80FFFF80FFFF80FFFF80FF00FFFF00FF0000FFFF00FF0000FFFF00FF0000FFFF00FFFF00FFFFFF80FF00FFFFFF80FFFF80FFFF80FF00FFFFFF80FF00FFFF00FF0000FFFF00FF0000FFFF00FF0000FFFF00FFFF00FFFFFF80FFFF80FFFF80FFFF80FF00FFFFFF80FFFF80FF00FFFF00FF0000FFFF00FF0000FF0000FF0000FFFF00FFFF00FFFFFF80FFFF80FFFF80FFFF80FF00FFFFFF80FFFF80FF00FFFF00FF0000FFFF00FFFF00FF0000FF0000FF0000FFFFFF80FFFF80FFFF80FFFF80FFFF80FFFF80FFFF80FF00FFFF00FFFF00FF0000FFFF00FFFF00FF0000FFFF00FF0000FFFFFF80FFFF80FF0000FFFF80FFFF80FFFF80FFFF80FF0000FF00FFFF0000FF0000FF0000FF0000FF0000FF0000FFFF80FFFF80FF0000FF0000FFFF80FFFF80FFFF80FF00FFFF00FFFF00FFFF00FFFF0000FF0000FF0000FF0000FFFF80FF0000FFFF80FF0000FF0000FFFF80FFFF80FFFF80FF0000FF0000FF0000FF0000FF0000FF0000FF0000FFFF80FF0000FF0000FFFF80FF0000FF0000FFFF80FFFF80FF0000FF0000FF0000FF00FFFF00FF0000FFFF00FFFFFF80FF00FFFF00FF0000FFFFFF80FF00FFFFFF80FFFF80FF0000FF0000FF00FFFF00FFFF0000FF0000FFFF80FFFF80FF0000FF0000FF0000FF0000FFFF80FFFF80FF0000FF0000FF0000FF0000FF0000FF0000FF00FFFF00FF0000FFFF00FFFF00FFFF00FFFF00FFFF00FFFFFF80FF00FFFF0000FF0000FF0000FF0000FF0000FF00FFFF0000FF0000FF0000FF0000FF0000FF0000FF0000FF0000FFFF80FF0000FF0000FF0000FF0000FF0000FF0000FF0000FF0000FF0000FF0000FF0000FF0000FF0000FF0000FF0000FF0000FF0000FF0000FF00FFFF00FFFF00FFFF00FFFF00FFFF0000FF0000FF0000FF0000FF0000FF0000FF0000FF0000FF0000FF0000FF0000FF0000FF0000FF0000FF0000FF00000000000000000000BC6F55AA");
			Buffer.BlockCopy(byte_0, 0, array, 18, byte_0.Length);
			Buffer.BlockCopy(BitConverter.GetBytes(int_109), 0, array, 10, 4);
			Buffer.BlockCopy(BitConverter.GetBytes(World.ServerGroupID), 0, array, 16, 2);
			Buffer.BlockCopy(BitConverter.GetBytes(this.CharacterFullServerID), 0, array, 4, 2);
			bool flag = this.Client != null;
			if (flag)
			{
				this.Client.Send_Map_Data(array, array.Length);
			}
		}

		// Token: 0x06000FB4 RID: 4020 RVA: 0x0019B944 File Offset: 0x00199B44
		public void Update_CongKichTocDo()
		{
			byte[] array = Converter.hexStringToByte("AA551A00B20206200C00060000008801580064000000000000000000000055AA");
			Buffer.BlockCopy(BitConverter.GetBytes(this.CharacterFullServerID), 0, array, 4, 2);
			Buffer.BlockCopy(BitConverter.GetBytes(this.FLD_CongKichTocDo), 0, array, 18, 4);
			bool flag = this.Client != null;
			if (flag)
			{
				this.Client.Send_Map_Data(array, array.Length);
			}
			this.SendCurrentRangeBroadcastData(array, array.Length);
		}

		// Token: 0x06000FB5 RID: 4021 RVA: 0x0019B9B4 File Offset: 0x00199BB4
		public void SendActivationSkillData(int int_109, int int_110)
		{
			byte[] array = Converter.hexStringToByte("AA552E00A2013D00200026B706000100000000000000000000000000000000000000E803000001000000000000000000000055AA");
			Buffer.BlockCopy(Buffer.GetBytes(int_109), 0, array, 10, 4);
			Buffer.BlockCopy(Buffer.GetBytes(int_110), 0, array, 14, 1);
			Buffer.BlockCopy(Buffer.GetBytes(this.CharacterFullServerID), 0, array, 4, 2);
			bool flag = this.CurrentlyActiveSkill_ID == 0;
			if (flag)
			{
				Buffer.BlockCopy(Buffer.GetBytes(0), 0, array, 38, 2);
			}
			else
			{
				Buffer.BlockCopy(Buffer.GetBytes(1), 0, array, 38, 2);
			}
			bool flag2 = this.Client != null;
			if (flag2)
			{
				this.Client.Send_Map_Data(array, array.Length);
			}
		}

		// Token: 0x06000FB6 RID: 4022 RVA: 0x0019BA58 File Offset: 0x00199C58
		public void Uncall(Players players_0, Players players_1)
		{
			byte[] array = Converter.hexStringToByte("AA551600549C6300080001000000549C0001000000000000A37B55AA");
			Buffer.BlockCopy(BitConverter.GetBytes(players_1.CharacterBeast.FullServiceID), 0, array, 14, 2);
			Buffer.BlockCopy(BitConverter.GetBytes(players_0.CharacterFullServerID), 0, array, 4, 2);
			bool flag = players_0.Client != null;
			if (flag)
			{
				players_0.Client.SendMultiplePackage(array, array.Length);
			}
			this.SendCurrentRangeBroadcastData(array, array.Length);
		}

		// Token: 0x06000FB7 RID: 4023 RVA: 0x0019BACC File Offset: 0x00199CCC
		public void Uncall2(Players players_0, Players players_1)
		{
			byte[] array = Converter.hexStringToByte("AA551600549C6300080001000000549C0001000000000000A37B55AA");
			Buffer.BlockCopy(BitConverter.GetBytes(players_1.CharacterBeast.FullServiceID), 0, array, 14, 2);
			Buffer.BlockCopy(BitConverter.GetBytes(players_0.CharacterFullServerID), 0, array, 4, 2);
			bool flag = players_0.Client != null;
			if (flag)
			{
				players_0.Client.SendMultiplePackage(array, array.Length);
			}
		}

		// Token: 0x06000FB8 RID: 4024 RVA: 0x0019BB34 File Offset: 0x00199D34
		public void LeaveTheCurrentMap(Players players_0, Players players_1)
		{
			try
			{
				using (SendingClass sendingClass = new SendingClass())
				{
					sendingClass.Write4(1);
					sendingClass.Write4(players_1.CharacterFullServerID);
					bool flag = players_0.Client != null;
					if (flag)
					{
						players_0.Client.SendPak(sendingClass, 25344, players_0.CharacterFullServerID);
					}
				}
				bool flag2 = players_1.CharacterBeast != null;
				if (flag2)
				{
					this.Uncall2(players_0, players_1);
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000FB9 RID: 4025 RVA: 0x0019BBD0 File Offset: 0x00199DD0
		public void SendGroupMessageBroadcastData(byte[] byte_0, int int_109, ThreadSafeDictionary<int, Players> threadSafeDictionary_0)
		{
			try
			{
				foreach (Players players in threadSafeDictionary_0.Values)
				{
					bool flag = players.Client != null;
					if (flag)
					{
						players.Client.Send_Map_Data(byte_0, int_109);
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000FBA RID: 4026 RVA: 0x0019BC50 File Offset: 0x00199E50
		public void GuiDi_TruyenAm_TinTucSoLieu(byte[] byte_0, int int_109, string string_11, string string_12, int int_110)
		{
			try
			{
				foreach (Players players in World.allConnectedChars.Values)
				{
					bool flag = Buffer.IsEquals(players.UserName, string_11);
					if (flag)
					{
						bool flag2 = players.Config.TruyenAm == 0;
						if (flag2)
						{
							this.HeThongNhacNho("Đối phương thiết trí không cho phép Truyền Âm.");
						}
						else
						{
							bool flag3 = this.Client != null;
							if (flag3)
							{
								this.Client.Send_Map_Data(byte_0, int_109);
							}
							this.GuiDi_TruyenAm_TinTuc(players, string_12, int_110);
						}
						break;
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000FBB RID: 4027 RVA: 0x0019BD18 File Offset: 0x00199F18
		public void GuiDi_TruyenAm_TinTuc(Players players_0, string string_11, int int_109)
		{
			try
			{
				byte[] array = Converter.hexStringToByte("AA55A50000006600970000000000000000000000000000000000000000000000003000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000055AA");
				array[10] = (byte)int_109;
				byte[] bytes = Encoding.Default.GetBytes(this.UserName);
				byte[] bytes2 = Encoding.Default.GetBytes(string_11);
				Buffer.BlockCopy(bytes2, 0, array, 35, bytes2.Length);
				Buffer.BlockCopy(bytes, 0, array, 12, bytes.Length);
				Buffer.BlockCopy(BitConverter.GetBytes(this.CharacterFullServerID), 0, array, 4, 2);
				bool flag = players_0.Client != null;
				if (flag)
				{
					players_0.Client.Send_Map_Data(array, array.Length);
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000FBC RID: 4028 RVA: 0x0019BDC0 File Offset: 0x00199FC0
		public void GuiDi_TruyenAm_TinTuc(string string_11, int int_109, Players players_0, string string_12, int int_110)
		{
			try
			{
				byte[] array = Converter.hexStringToByte("AA55A50000006600970000000000000000000000000000000000000000000000003000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000055AA");
				array[10] = (byte)int_110;
				byte[] bytes = Encoding.Default.GetBytes(string_11);
				byte[] bytes2 = Encoding.Default.GetBytes(string_12);
				Buffer.BlockCopy(bytes2, 0, array, 35, bytes2.Length);
				Buffer.BlockCopy(bytes, 0, array, 12, bytes.Length);
				Buffer.BlockCopy(Buffer.GetBytes(int_109), 0, array, 4, 2);
				bool flag = players_0.Client != null;
				if (flag)
				{
					players_0.Client.Send_Map_Data(array, array.Length);
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000FBD RID: 4029 RVA: 0x0019BE60 File Offset: 0x0019A060
		public void GuiDi_TheLucChien_LoiMoi_New()
		{
			byte[] array = Converter.hexStringToByte("AA552E000F2713222000010001000B00000001000000020000000500000005000000340E000000000000000000000000BD8455AA");
			Buffer.BlockCopy(BitConverter.GetBytes(2), 0, array, 22, 1);
			bool flag = this.Client != null;
			if (flag)
			{
				this.Client.Send_Map_Data(array, array.Length);
			}
		}

		// Token: 0x06000FBE RID: 4030 RVA: 0x0019BEAC File Offset: 0x0019A0AC
		public void GuiDi_TheLucChien_LoiMoi_New2()
		{
			byte[] array = Converter.hexStringToByte("AA552E000F2713222000010001000B00000001000000030000000500000005000000620F000000000000000000000000BD8455AA");
			Buffer.BlockCopy(Buffer.GetBytes(World.TheLucChien_ChinhPhai_SoNguoi), 0, array, 34, 4);
			Buffer.BlockCopy(Buffer.GetBytes(World.TheLucChien_TaPhai_SoNguoi), 0, array, 38, 4);
			Buffer.BlockCopy(Buffer.GetBytes(3), 0, array, 22, 1);
			Buffer.BlockCopy(Buffer.GetBytes(this.CharacterFullServerID), 0, array, 4, 2);
			bool flag = this.Client != null;
			if (flag)
			{
				this.Client.Send_Map_Data(array, array.Length);
			}
		}

		// Token: 0x06000FBF RID: 4031 RVA: 0x0019BF34 File Offset: 0x0019A134
		public void TheLucChien_LuaChonHoiSinh()
		{
			byte[] array = Converter.hexStringToByte("AA552E000F2713222000010001000A000000010000000400000005000000050000000000000000000000000000000000153555AA");
			Buffer.BlockCopy(Buffer.GetBytes(this.CharacterFullServerID), 0, array, 4, 2);
			bool flag = this.Client != null;
			if (flag)
			{
				this.Client.Send_Map_Data(array, array.Length);
			}
		}

		// Token: 0x06000FC0 RID: 4032 RVA: 0x0019BF84 File Offset: 0x0019A184
		public void TheLucChien_AnhHungHoiSinh_NhacNho(int int_109)
		{
			byte[] array = Converter.hexStringToByte("AA552E000F2713222000080001000100000001000000360E0000000000000000000000000000000000000000000000007D5C55AA");
			Buffer.BlockCopy(Buffer.GetBytes(this.CharacterFullServerID), 0, array, 4, 2);
			Buffer.BlockCopy(Buffer.GetBytes(int_109), 0, array, 22, 1);
			bool flag = this.Client != null;
			if (flag)
			{
				this.Client.Send_Map_Data(array, array.Length);
			}
		}

		// Token: 0x06000FC1 RID: 4033 RVA: 0x0019BFE4 File Offset: 0x0019A1E4
		public void Send_TheLucChien_HeThong_Packet(int int_109, int int_110, int int_111)
		{
			using (SendingClass sendingClass = new SendingClass())
			{
				sendingClass.Write4(int_110);
				sendingClass.Write2(1);
				bool flag = int_109 == 14;
				if (flag)
				{
					sendingClass.Write2(70);
				}
				else
				{
					bool flag2 = int_109 == 3 && int_111 == 11;
					if (flag2)
					{
						sendingClass.Write2(int_111);
					}
					else
					{
						sendingClass.Write2(70);
					}
				}
				sendingClass.Write4(0);
				bool flag3 = int_109 == 1 && int_111 == 2;
				if (flag3)
				{
					sendingClass.Write4(2);
				}
				else
				{
					bool flag4 = int_109 == 1 && int_111 != 2;
					if (flag4)
					{
						sendingClass.Write4(1);
					}
					else
					{
						sendingClass.Write4(int_109);
					}
				}
				bool flag5 = int_109 == 3 && int_111 == 11;
				if (flag5)
				{
					sendingClass.Write4(World.TheLucChien_ChinhPhai_DiemSo);
					sendingClass.Write4(World.TheLucChien_TaPhai_DiemSo);
					sendingClass.Write4(World.TheLucChien_ChinhPhai_SoNguoi);
					sendingClass.Write4(World.TheLucChien_TaPhai_SoNguoi);
				}
				else
				{
					bool flag6 = int_109 == 1 && int_111 == 2;
					if (flag6)
					{
						sendingClass.Write4(8);
						sendingClass.Write4(8);
						sendingClass.Write4(3636);
						sendingClass.Write4(0);
					}
					else
					{
						bool flag7 = int_109 == 1 && int_111 != 2;
						if (flag7)
						{
							sendingClass.Write4(8);
							sendingClass.Write4(8);
							sendingClass.Write4(3635);
							sendingClass.Write4(0);
						}
						else
						{
							sendingClass.Write4(int_111);
							sendingClass.Write4(0);
							sendingClass.Write4(0);
							sendingClass.Write4(0);
						}
					}
				}
				sendingClass.Write4(0);
				sendingClass.Write2(0);
				bool flag8 = this.Client != null;
				if (flag8)
				{
					this.Client.SendPak(sendingClass, 4898, this.CharacterFullServerID);
				}
			}
		}

		// Token: 0x06000FC2 RID: 4034 RVA: 0x0019C1D8 File Offset: 0x0019A3D8
		public void GuiDi_TheLucChien_DemNguoc(int int_109)
		{
			try
			{
				byte[] array = Converter.hexStringToByte("AA552E000F2713222000090001000B000000010000000C0000002101000000000000000000000000000000000000000002EE55AA");
				Buffer.BlockCopy(BitConverter.GetBytes(int_109), 0, array, 26, 2);
				Buffer.BlockCopy(BitConverter.GetBytes(this.CharacterFullServerID), 0, array, 4, 2);
				bool flag = this.Client != null;
				if (flag)
				{
					this.Client.Send_Map_Data(array, array.Length);
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000FC3 RID: 4035 RVA: 0x0019C1D8 File Offset: 0x0019A3D8
		public void Packet_Countdown(int int_109)
		{
			try
			{
				byte[] array = Converter.hexStringToByte("AA552E000F2713222000090001000B000000010000000C0000002101000000000000000000000000000000000000000002EE55AA");
				Buffer.BlockCopy(BitConverter.GetBytes(int_109), 0, array, 26, 2);
				Buffer.BlockCopy(BitConverter.GetBytes(this.CharacterFullServerID), 0, array, 4, 2);
				bool flag = this.Client != null;
				if (flag)
				{
					this.Client.Send_Map_Data(array, array.Length);
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000FC4 RID: 4036 RVA: 0x0019C250 File Offset: 0x0019A450
		public void GuiDi_TheLucChien_BieuTuong()
		{
			try
			{
				byte[] array = Converter.hexStringToByte("AA5521000100400213000F000E000D2C0117220800191400008F2E0000000000000000000055AA");
				Buffer.BlockCopy(BitConverter.GetBytes(this.CharacterFullServerID), 0, array, 4, 2);
				bool flag = this.Client != null;
				if (flag)
				{
					this.Client.Send_Map_Data(array, array.Length);
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000FC5 RID: 4037 RVA: 0x0019C2B8 File Offset: 0x0019A4B8
		public void GuiDi_TheLucChien_TinTuc_TranChienSapBatDau(int int_109)
		{
			try
			{
				byte[] array = Converter.hexStringToByte("AA551B00A205BA000D00020000100E0000000000000000000000000000AC4155AA");
				Buffer.BlockCopy(BitConverter.GetBytes(int_109), 0, array, 13, 2);
				Buffer.BlockCopy(BitConverter.GetBytes(this.CharacterFullServerID), 0, array, 4, 2);
				Buffer.BlockCopy(BitConverter.GetBytes(World.TheLucChien_Progress), 0, array, 10, 1);
				Buffer.BlockCopy(BitConverter.GetBytes(World.TheLucChien_ChinhPhai_DiemSo), 0, array, 15, 4);
				Buffer.BlockCopy(BitConverter.GetBytes(World.TheLucChien_TaPhai_DiemSo), 0, array, 19, 4);
				bool flag = this.Client != null;
				if (flag)
				{
					this.Client.Send_Map_Data(array, array.Length);
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000FC6 RID: 4038 RVA: 0x0019C370 File Offset: 0x0019A570
		public void GuiDi_TheLucChien_TinTuc2()
		{
			try
			{
				byte[] array = Converter.hexStringToByte("AA551B00A205BA000D000303271806FFFF0000FFFF000000000000000059DF55AA");
				Buffer.BlockCopy(BitConverter.GetBytes(2), 0, array, 10, 1);
				Buffer.BlockCopy(BitConverter.GetBytes(World.TheLucChien_MidTime), 0, array, 13, 2);
				Buffer.BlockCopy(BitConverter.GetBytes(World.TheLucChien_ChinhPhai_DiemSo), 0, array, 15, 4);
				Buffer.BlockCopy(BitConverter.GetBytes(World.TheLucChien_TaPhai_DiemSo), 0, array, 19, 4);
				Buffer.BlockCopy(BitConverter.GetBytes(this.CharacterFullServerID), 0, array, 4, 2);
				bool flag = this.Client != null;
				if (flag)
				{
					this.Client.Send_Map_Data(array, array.Length);
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000FC7 RID: 4039 RVA: 0x0019C428 File Offset: 0x0019A628
		public void GuiDi_TheLucChien_TinTuc()
		{
			try
			{
				this.SendThePowerRecord();
				byte[] array = Converter.hexStringToByte("AA551B00A205BA000D000303271806FFFF0000FFFF000000000000000059DF55AA");
				Buffer.BlockCopy(BitConverter.GetBytes(World.TheLucChien_Progress), 0, array, 10, 1);
				Buffer.BlockCopy(BitConverter.GetBytes(World.TheLucChien_MidTime), 0, array, 13, 2);
				Buffer.BlockCopy(BitConverter.GetBytes(World.TheLucChien_ChinhPhai_DiemSo), 0, array, 15, 4);
				Buffer.BlockCopy(BitConverter.GetBytes(World.TheLucChien_TaPhai_DiemSo), 0, array, 19, 4);
				Buffer.BlockCopy(BitConverter.GetBytes(this.CharacterFullServerID), 0, array, 4, 2);
				bool flag = this.Client != null;
				if (flag)
				{
					this.Client.Send_Map_Data(array, array.Length);
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000FC8 RID: 4040 RVA: 0x0019C4EC File Offset: 0x0019A6EC
		public void SendThePowerRecord()
		{
			try
			{
				SendingClass sendingClass = new SendingClass();
				sendingClass.Write2(World.EventTop.Count);
				sendingClass.Write2(0);
				sendingClass.Write2(0);
				sendingClass.Write2(0);
				foreach (EventTopClass eventTopClass in World.EventTop.Values)
				{
					bool flag = eventTopClass.TheLuc == "Chinh";
					if (flag)
					{
						sendingClass.Write1(1);
					}
					else
					{
						bool flag2 = eventTopClass.TheLuc == "Ta";
						if (flag2)
						{
							sendingClass.Write1(2);
						}
					}
					sendingClass.WriteString(eventTopClass.TenNhanVat, 15);
					sendingClass.Write1(eventTopClass.DangCap);
					sendingClass.Write1(0);
					sendingClass.Write2(eventTopClass.GietNguoiSoLuong);
					sendingClass.Write2(eventTopClass.TuVongSoLuong);
					sendingClass.Write2(0);
					sendingClass.Write2(eventTopClass.Set_Total_DiemSo(eventTopClass.GietNguoiSoLuong, eventTopClass.TuVongSoLuong, eventTopClass.NPC_DiemSo));
					sendingClass.Write1(2);
					sendingClass.Write4(3);
					sendingClass.Write2(4);
					sendingClass.Write1(5);
					sendingClass.Write1(6);
					sendingClass.Write1(7);
				}
				bool flag3 = this.Client != null;
				if (flag3)
				{
					this.Client.SendPak(sendingClass, 5410, this.CharacterFullServerID);
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000FC9 RID: 4041 RVA: 0x0019C6A4 File Offset: 0x0019A8A4
		public void GuiDi_TheLucChien_TinTuc1()
		{
			try
			{
				byte[] array = Converter.hexStringToByte("AA551D005400B7000F000212270300000064000000640002000000000000008E1B55AA");
				Buffer.BlockCopy(BitConverter.GetBytes(this.CharacterFullServerID), 0, array, 4, 2);
				bool flag = this.Client != null;
				if (flag)
				{
					this.Client.Send_Map_Data(array, array.Length);
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000FCA RID: 4042 RVA: 0x0019C70C File Offset: 0x0019A90C
		public void GuiDi_TheLucChien_KetThuc_TinTuc(int int_109)
		{
			try
			{
				byte[] array = Converter.hexStringToByte("AA551A00B902BA000C00041127031200000018000000000000000000822255AA");
				switch (int_109)
				{
				case 1:
				{
					bool flag = this.Player_Zx != 1 && !Buffer.IsEquals(this.TheLucChien_PhePhai, "Chinh");
					if (flag)
					{
						Buffer.BlockCopy(Buffer.GetBytes(2), 0, array, 13, 1);
					}
					else
					{
						Buffer.BlockCopy(Buffer.GetBytes(1), 0, array, 13, 1);
					}
					break;
				}
				case 2:
				{
					bool flag2 = this.Player_Zx != 1 && !Buffer.IsEquals(this.TheLucChien_PhePhai, "Chinh");
					if (flag2)
					{
						Buffer.BlockCopy(Buffer.GetBytes(1), 0, array, 13, 1);
					}
					else
					{
						Buffer.BlockCopy(Buffer.GetBytes(2), 0, array, 13, 1);
					}
					break;
				}
				case 3:
					Buffer.BlockCopy(Buffer.GetBytes(3), 0, array, 13, 1);
					break;
				}
				Buffer.BlockCopy(Buffer.GetBytes(this.CharacterFullServerID), 0, array, 4, 2);
				Buffer.BlockCopy(Buffer.GetBytes(World.TheLucChien_Progress), 0, array, 10, 1);
				Buffer.BlockCopy(Buffer.GetBytes(World.TheLucChien_ChinhPhai_DiemSo), 0, array, 14, 4);
				Buffer.BlockCopy(Buffer.GetBytes(World.TheLucChien_TaPhai_DiemSo), 0, array, 18, 4);
				bool flag3 = this.Client != null;
				if (flag3)
				{
					this.Client.Send_Map_Data(array, array.Length);
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000FCB RID: 4043 RVA: 0x0019C88C File Offset: 0x0019AA8C
		public void GuiDi_NoiDungKetThuc_TheLucChien()
		{
			try
			{
				byte[] array = Converter.hexStringToByte("AA551B00A205BA000D0006132700000000000000000000000000000000AC4155AA");
				Buffer.BlockCopy(BitConverter.GetBytes(this.CharacterFullServerID), 0, array, 4, 2);
				bool flag = this.Client != null;
				if (flag)
				{
					this.Client.Send_Map_Data(array, array.Length);
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000FCC RID: 4044 RVA: 0x0019C8F4 File Offset: 0x0019AAF4
		public void SendASecurityCodeMessage(int int_109)
		{
			try
			{
				byte[] array = Converter.hexStringToByte("AA552B002C0138151C000000000000000000000000000000000000000000000000000000000000000000000000000055AA");
				Buffer.BlockCopy(BitConverter.GetBytes(this.CharacterFullServerID), 0, array, 4, 2);
				bool flag = this.Client != null;
				if (flag)
				{
					this.Client.Send_Map_Data(array, array.Length);
				}
				this.AnToan_MatMa_ThaoTacID = int_109;
			}
			catch
			{
			}
		}

		// Token: 0x06000FCD RID: 4045 RVA: 0x0019C964 File Offset: 0x0019AB64
		public void SendGangMessage(string string_11, byte[] byte_0, int int_109)
		{
			try
			{
				foreach (Players players in World.allConnectedChars.Values)
				{
					bool flag = Buffer.IsEquals(players.GangName, string_11) && players.Client != null;
					if (flag)
					{
						players.Client.Send_Map_Data(byte_0, int_109);
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000FCE RID: 4046 RVA: 0x0019C9F8 File Offset: 0x0019ABF8
		public Players GetCharacterData(int int_109)
		{
			Players players;
			bool flag = World.allConnectedChars.TryGetValue(int_109, out players);
			Players players2;
			if (flag)
			{
				players2 = players;
			}
			else
			{
				players2 = null;
			}
			return players2;
		}

		// Token: 0x06000FCF RID: 4047 RVA: 0x0019CA28 File Offset: 0x0019AC28
		public Players GetCharacterData(string string_11)
		{
			Players players2;
			try
			{
				foreach (Players players in World.allConnectedChars.Values)
				{
					bool flag = Buffer.IsEquals(players.UserName, string_11);
					if (flag)
					{
						return players;
					}
				}
				players2 = null;
			}
			catch
			{
				players2 = null;
			}
			return players2;
		}

		// Token: 0x06000FD0 RID: 4048 RVA: 0x0019CAB0 File Offset: 0x0019ACB0
		public X_Vat_Pham_Loai GetPackagedItems(int int_109)
		{
			for (int i = 0; i < 96; i++)
			{
				bool flag = Buffer.ToInt32(this.Item_In_Bag[i].VatPham_ID, 0) == int_109;
				if (flag)
				{
					return this.Item_In_Bag[i];
				}
			}
			return null;
		}

		// Token: 0x06000FD1 RID: 4049 RVA: 0x0019CAFC File Offset: 0x0019ACFC
		public X_Nhiem_Vu_Vat_Pham_Loai GetNhiemvuPackageItems(int int_109)
		{
			for (int i = 0; i < 36; i++)
			{
				bool flag = this.NhiemVu_VatPham[i].VatPham_ID == int_109;
				if (flag)
				{
					return this.NhiemVu_VatPham[i];
				}
			}
			return null;
		}

		// Token: 0x06000FD2 RID: 4050 RVA: 0x0019CB44 File Offset: 0x0019AD44
		public int Find_Package_Empty(Players players_0)
		{
			for (int i = 0; i < 96; i++)
			{
				bool flag = Buffer.ToInt32(players_0.Item_In_Bag[i].VatPham_ID, 0) == 0;
				if (flag)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06000FD3 RID: 4051 RVA: 0x0019CB8C File Offset: 0x0019AD8C
		public int GetParcelVacancyPosition()
		{
			for (int i = 0; i < 96; i++)
			{
				bool flag = Buffer.ToInt32(this.Item_In_Bag[i].VatPham_ID, 0) == 0;
				if (flag)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06000FD4 RID: 4052 RVA: 0x0019CBD4 File Offset: 0x0019ADD4
		public int GetViTri_VatPham(int PID)
		{
			for (int i = 0; i < 96; i++)
			{
				bool flag = Buffer.ToInt32(this.Item_In_Bag[i].VatPham_ID, 0) == PID;
				if (flag)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06000FD5 RID: 4053 RVA: 0x0019CC1C File Offset: 0x0019AE1C
		public List<int> GetParcelVacancyPositionGroup(int int_109)
		{
			int num = 0;
			List<int> list = new List<int>();
			for (int i = 0; i < 96; i++)
			{
				bool flag = Buffer.ToInt32(this.Item_In_Bag[i].VatPham_ID, 0) == 0;
				if (flag)
				{
					num++;
					list.Add(i);
					bool flag2 = num >= int_109;
					if (flag2)
					{
						break;
					}
				}
			}
			return list;
		}

		// Token: 0x06000FD6 RID: 4054 RVA: 0x0019CC88 File Offset: 0x0019AE88
		public int Find_Package_Empty_Number()
		{
			int num = 0;
			for (int i = 0; i < 96; i++)
			{
				bool flag = Buffer.ToInt32(this.Item_In_Bag[i].VatPham_ID, 0) == 0;
				if (flag)
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x06000FD7 RID: 4055 RVA: 0x0019CCD4 File Offset: 0x0019AED4
		public X_Vat_Pham_Loai GetCharacterPublicwarehouseType(int int_109, int int_110)
		{
			bool flag = int_110 == 3;
			if (flag)
			{
				X_Vat_Pham_Loai[] personalWarehouse = this.PersonalWarehouse;
				foreach (X_Vat_Pham_Loai x_Vat_Pham_Loai in personalWarehouse)
				{
					bool flag2 = Buffer.ToInt32(x_Vat_Pham_Loai.VatPham_ID, 0) == int_109;
					if (flag2)
					{
						return x_Vat_Pham_Loai;
					}
				}
			}
			else
			{
				X_Vat_Pham_Loai[] publicWarehouse = this.PublicWarehouse;
				foreach (X_Vat_Pham_Loai x_Vat_Pham_Loai2 in publicWarehouse)
				{
					bool flag3 = Buffer.ToInt32(x_Vat_Pham_Loai2.VatPham_ID, 0) == int_109;
					if (flag3)
					{
						return x_Vat_Pham_Loai2;
					}
				}
			}
			return null;
		}

		// Token: 0x06000FD8 RID: 4056 RVA: 0x0019CD7C File Offset: 0x0019AF7C
		public X_Vat_Pham_Loai GetCharacterItemsGlobal_ID(Players players_0, long long_5)
		{
			foreach (X_Vat_Pham_Loai x_Vat_Pham_Loai in players_0.Item_In_Bag)
			{
				bool flag = x_Vat_Pham_Loai.GetItemGlobal_ID == long_5;
				if (flag)
				{
					return x_Vat_Pham_Loai;
				}
			}
			return null;
		}

		// Token: 0x06000FD9 RID: 4057 RVA: 0x0019CDC0 File Offset: 0x0019AFC0
		public X_Vat_Pham_Loai GetCharacterItemType(int int_109)
		{
			foreach (X_Vat_Pham_Loai x_Vat_Pham_Loai in this.Item_In_Bag)
			{
				bool flag = x_Vat_Pham_Loai.GetVatPham_ID == (long)int_109;
				if (flag)
				{
					return x_Vat_Pham_Loai;
				}
			}
			return null;
		}

		// Token: 0x06000FDA RID: 4058 RVA: 0x0019CE08 File Offset: 0x0019B008
		public X_Vat_Pham_Loai GetCharacterItemType(int VatPhamID, int Magic0, bool khoalai = false)
		{
			foreach (X_Vat_Pham_Loai x_Vat_Pham_Loai in this.Item_In_Bag)
			{
				bool flag = x_Vat_Pham_Loai.GetVatPham_ID == (long)VatPhamID && x_Vat_Pham_Loai.FLD_MAGIC0 == Magic0;
				if (flag)
				{
					bool vat_Pham_Khoa_Lai = x_Vat_Pham_Loai.Vat_Pham_Khoa_Lai;
					if (vat_Pham_Khoa_Lai)
					{
						bool flag2 = !khoalai;
						if (flag2)
						{
							goto IL_59;
						}
					}
					else if (khoalai)
					{
						goto IL_59;
					}
					return x_Vat_Pham_Loai;
				}
				IL_59:;
			}
			return null;
		}

		// Token: 0x06000FDB RID: 4059 RVA: 0x0019CE84 File Offset: 0x0019B084
		public X_Vat_Pham_Loai GetCharacterPublicwarehouseType(int Item_Pid, int WarehouseType, int Magic0, bool khoalai = false)
		{
			bool flag = WarehouseType == 3;
			if (flag)
			{
				X_Vat_Pham_Loai[] personalWarehouse = this.PersonalWarehouse;
				foreach (X_Vat_Pham_Loai x_Vat_Pham_Loai in personalWarehouse)
				{
					bool flag2 = Buffer.ToInt32(x_Vat_Pham_Loai.VatPham_ID, 0) == Item_Pid && x_Vat_Pham_Loai.FLD_MAGIC0 == Magic0;
					if (flag2)
					{
						bool vat_Pham_Khoa_Lai = x_Vat_Pham_Loai.Vat_Pham_Khoa_Lai;
						if (vat_Pham_Khoa_Lai)
						{
							if (khoalai)
							{
								return x_Vat_Pham_Loai;
							}
						}
						else
						{
							bool flag3 = !khoalai;
							if (flag3)
							{
								return x_Vat_Pham_Loai;
							}
						}
						return null;
					}
				}
			}
			else
			{
				X_Vat_Pham_Loai[] publicWarehouse = this.PublicWarehouse;
				foreach (X_Vat_Pham_Loai x_Vat_Pham_Loai2 in publicWarehouse)
				{
					bool flag4 = Buffer.ToInt32(x_Vat_Pham_Loai2.VatPham_ID, 0) == Item_Pid && x_Vat_Pham_Loai2.FLD_MAGIC0 == Magic0;
					if (flag4)
					{
						bool vat_Pham_Khoa_Lai2 = x_Vat_Pham_Loai2.Vat_Pham_Khoa_Lai;
						if (vat_Pham_Khoa_Lai2)
						{
							if (khoalai)
							{
								return x_Vat_Pham_Loai2;
							}
						}
						else
						{
							bool flag5 = !khoalai;
							if (flag5)
							{
								return x_Vat_Pham_Loai2;
							}
						}
						return null;
					}
				}
			}
			return null;
		}

		// Token: 0x06000FDC RID: 4060 RVA: 0x0019CFB4 File Offset: 0x0019B1B4
		public void AddBlood(int int_109)
		{
			bool poisoning = this.Poisoning;
			if (poisoning)
			{
				int_109 -= (int)((double)int_109 * 0.2);
			}
			bool flag = this.Player_Job == 3 || this.Player_Job == 12 || this.Player_Job == 10;
			if (flag)
			{
				int_109 = (int)((double)int_109 * (1.0 + base.THUONG_VanKhi_LieuThuong));
			}
			bool flag2 = this.Player_Job != 3 && this.Player_Job_leve >= 6;
			if (flag2)
			{
				int_109 += (int)(base.ThangThien_1_KhiCong_VanKhi_LieuThuong * (double)int_109);
			}
			bool flag3 = this.NhanVat_HP + int_109 < this.CharacterMax_HP;
			if (flag3)
			{
				this.NhanVat_HP += int_109;
			}
			else
			{
				this.NhanVat_HP = this.CharacterMax_HP;
			}
		}

		// Token: 0x06000FDD RID: 4061 RVA: 0x0019D080 File Offset: 0x0019B280
		public void MagicPlus(int int_109)
		{
			bool poisoning = this.Poisoning;
			if (poisoning)
			{
				int_109 -= (int)((double)int_109 * 0.2);
			}
			bool flag = this.Player_Job == 5;
			if (flag)
			{
				int_109 = (int)((double)int_109 * (1.0 + base.DAIPHU_VanKhiLieuTam));
			}
			bool flag2 = this.Player_Job == 13;
			if (flag2)
			{
				int_109 = (int)((double)int_109 * (1.0 + base.ThanNu_VanKhiHanhTam));
			}
			bool flag3 = this.Player_Job != 5 && this.Player_Job_leve >= 6;
			if (flag3)
			{
				int_109 = (int)((double)int_109 * (1.0 + base.ThangThien_1_KhiCong_VanKhiHanhTam));
			}
			bool flag4 = this.NhanVat_MP + int_109 < this.CharacterMax_MP;
			if (flag4)
			{
				this.NhanVat_MP += int_109;
			}
			else
			{
				this.NhanVat_MP = this.CharacterMax_MP;
			}
		}

		// Token: 0x06000FDE RID: 4062 RVA: 0x0019D164 File Offset: 0x0019B364
		public void AddBloodBest(int int_109)
		{
			bool flag = this.CharacterBeast.FLD_HP + int_109 < this.CharacterBeast.Beast_BasicallyTheLargest_HP;
			if (flag)
			{
				this.CharacterBeast.FLD_HP += int_109;
			}
			else
			{
				this.CharacterBeast.FLD_HP = this.CharacterBeast.Beast_BasicallyTheLargest_HP;
			}
		}

		// Token: 0x06000FDF RID: 4063 RVA: 0x0019D1C4 File Offset: 0x0019B3C4
		public void ThemMaPhap_LinhThu(int int_109)
		{
			bool flag = this.CharacterBeast.FLD_MP + int_109 < this.CharacterBeast.Beast_BasicallyTheLargest_MP;
			if (flag)
			{
				this.CharacterBeast.FLD_MP += int_109;
			}
			else
			{
				this.CharacterBeast.FLD_MP = this.CharacterBeast.Beast_BasicallyTheLargest_MP;
			}
		}

		// Token: 0x06000FE0 RID: 4064 RVA: 0x0019D224 File Offset: 0x0019B424
		public void NewMedicationReminder()
		{
			SendingClass sendingClass = new SendingClass();
			sendingClass.Write4(1025);
			sendingClass.Write8(1008000093L);
			sendingClass.Write4(3);
			sendingClass.Write4(1);
			sendingClass.Write4(2000000012);
			sendingClass.Write4(0);
			bool flag = this.Client != null;
			if (flag)
			{
				this.Client.SendPak(sendingClass, 15104, this.CharacterFullServerID);
			}
		}

		// Token: 0x06000FE1 RID: 4065 RVA: 0x0019D29C File Offset: 0x0019B49C
		public void TipsForGettingMoney(uint uint_0)
		{
			byte[] array = Converter.hexStringToByte("AA554200EA010D0034000100000000000000000000000094357700000000A701000000000000000000000000000000000000000000000000000000000000000000000000000055AA");
			byte[] bytes = BitConverter.GetBytes(uint_0);
			Buffer.BlockCopy(bytes, 0, array, 30, bytes.Length);
			Buffer.BlockCopy(BitConverter.GetBytes(this.CharacterFullServerID), 0, array, 4, 2);
			bool flag = this.Client != null;
			if (flag)
			{
				this.Client.Send_Map_Data(array, array.Length);
			}
		}

		// Token: 0x06000FE2 RID: 4066 RVA: 0x0019D300 File Offset: 0x0019B500
		public void TipsAfterTheUpgrade(int int_109)
		{
			SendingClass sendingClass = new SendingClass();
			sendingClass.Write(this.Player_Level);
			sendingClass.Write(int_109);
			sendingClass.Write4(0);
			sendingClass.Write4(0);
			bool flag = this.Client != null;
			if (flag)
			{
				this.Client.SendPak(sendingClass, 30464, this.CharacterFullServerID);
				this.SendCurrentRangeBroadcastData(sendingClass, 30464, this.CharacterFullServerID);
			}
		}

		// Token: 0x06000FE3 RID: 4067 RVA: 0x0019D374 File Offset: 0x0019B574
		public void PhanGiaiVatPham_NhacNho(int int_109)
		{
			byte[] array = Converter.hexStringToByte("AA5512003B0231170400FEFFFFFF000000000000B0EB55AA");
			Buffer.BlockCopy(BitConverter.GetBytes(int_109), 0, array, 10, 4);
			Buffer.BlockCopy(BitConverter.GetBytes(this.CharacterFullServerID), 0, array, 4, 2);
			bool flag = this.Client != null;
			if (flag)
			{
				this.Client.Send_Map_Data(array, array.Length);
			}
		}

		// Token: 0x06000FE4 RID: 4068 RVA: 0x0019D3D4 File Offset: 0x0019B5D4
		public void PurchaseItemReminder(int int_109)
		{
			byte[] array = Converter.hexStringToByte("AA551300000093000800050000000E000000000000000000000055AA");
			Buffer.BlockCopy(BitConverter.GetBytes(int_109), 0, array, 14, 2);
			Buffer.BlockCopy(BitConverter.GetBytes(this.CharacterFullServerID), 0, array, 4, 2);
			bool flag = this.Client != null;
			if (flag)
			{
				this.Client.Send_Map_Data(array, array.Length);
			}
		}

		// Token: 0x06000FE5 RID: 4069 RVA: 0x0019D434 File Offset: 0x0019B634
		public void PickUpItemReminder(int int_109, long long_5)
		{
			byte[] array = Converter.hexStringToByte("AA551A0000000D000C00030000006843030000000000000000000000000055AA");
			Buffer.BlockCopy(BitConverter.GetBytes(int_109), 0, array, 10, 1);
			Buffer.BlockCopy(BitConverter.GetBytes(long_5), 0, array, 14, 8);
			Buffer.BlockCopy(BitConverter.GetBytes(this.CharacterFullServerID), 0, array, 4, 2);
			bool flag = this.Client != null;
			if (flag)
			{
				this.Client.Send_Map_Data(array, array.Length);
			}
		}

		// Token: 0x06000FE6 RID: 4070 RVA: 0x0019D4A4 File Offset: 0x0019B6A4
		public void StoreTips(int int_109)
		{
			byte[] array = Converter.hexStringToByte("AA5512000000CF000700010D0000000000000000000000000055AA");
			Buffer.BlockCopy(BitConverter.GetBytes(int_109), 0, array, 11, 1);
			Buffer.BlockCopy(BitConverter.GetBytes(this.CharacterFullServerID), 0, array, 4, 2);
			bool flag = this.Client != null;
			if (flag)
			{
				this.Client.Send_Map_Data(array, array.Length);
			}
		}

		// Token: 0x06000FE7 RID: 4071 RVA: 0x0019D504 File Offset: 0x0019B704
		public void TeamTeleporterReminder(int int_109, int int_110, int int_111)
		{
			byte[] array = Converter.hexStringToByte("AA552200D001121614000106000078DC143C010000000100000009943577000000000000A65455AA");
			Buffer.BlockCopy(BitConverter.GetBytes(int_110), 0, array, 11, 1);
			Buffer.BlockCopy(BitConverter.GetBytes(int_111), 0, array, 14, 4);
			Buffer.BlockCopy(BitConverter.GetBytes(int_109), 0, array, 18, 2);
			Buffer.BlockCopy(BitConverter.GetBytes(this.CharacterFullServerID), 0, array, 4, 2);
			bool flag = this.Client != null;
			if (flag)
			{
				this.Client.Send_Map_Data(array, array.Length);
			}
		}

		// Token: 0x06000FE8 RID: 4072 RVA: 0x0019D584 File Offset: 0x0019B784
		public void CountdownReminder(int int_109)
		{
			SendingClass sendingClass = new SendingClass();
			sendingClass.Write4(int_109);
			sendingClass.Write4(0);
			sendingClass.Write4(0);
			bool flag = this.Client != null;
			if (flag)
			{
				this.Client.SendPak(sendingClass, 5911, this.CharacterFullServerID);
			}
		}

		// Token: 0x06000FE9 RID: 4073 RVA: 0x0019D5D8 File Offset: 0x0019B7D8
		public void GangTeleporterPrompt(int int_109, int int_110, int int_111)
		{
			byte[] array = Converter.hexStringToByte("AA552000D001311614000106000078DC143C010000000100000009943577000000000000A65455AA");
			Buffer.BlockCopy(BitConverter.GetBytes(int_110), 0, array, 11, 1);
			Buffer.BlockCopy(BitConverter.GetBytes(int_111), 0, array, 14, 4);
			Buffer.BlockCopy(BitConverter.GetBytes(int_109), 0, array, 18, 2);
			Buffer.BlockCopy(BitConverter.GetBytes(this.CharacterFullServerID), 0, array, 4, 2);
			bool flag = this.Client != null;
			if (flag)
			{
				this.Client.Send_Map_Data(array, array.Length);
			}
		}

		// Token: 0x06000FEA RID: 4074 RVA: 0x0019D658 File Offset: 0x0019B858
		public void RollingAnnouncement(int int_109)
		{
			bool flag = !this.Client.TreoMay;
			if (flag)
			{
				byte[] array = Converter.hexStringToByte("AA554D000F27B018480001000000941100000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000055AA");
				Buffer.BlockCopy(BitConverter.GetBytes(int_109), 0, array, 14, 4);
				Buffer.BlockCopy(BitConverter.GetBytes(0), 0, array, 4, 2);
				bool flag2 = this.Client != null;
				if (flag2)
				{
					this.Client.SendMultiplePackage(array, array.Length);
				}
			}
		}

		// Token: 0x06000FEB RID: 4075 RVA: 0x0019D6C8 File Offset: 0x0019B8C8
		public string unitoccp1258(string nguon)
		{
			string text = "ÀÁÂÃÈÉÊÌÍÒÓÔÕÙÚÝàáâãèéêìíòóôõùúýĂăĐđĨĩŨũƠơƯưẠạẢảẤấẦầẨẩẪẫẬậẮắẰằẲẳẴẵẶặẸẹẺẻẼẽẾếỀềỂểỄễỆệỈỉỊịỌọỎỏỐốỒồỔổỖỗỘộỚớỜờỞởỠỡỢợỤụỦủỨứỪừỬửỮữỰựỲỳỴỵỶỷỸỹ";
			string[] array = new string[]
			{
				"AÌ", "Aì", "Â", "AÞ", "EÌ", "Eì", "Ê", "IÌ", "Iì", "OÌ",
				"Oì", "Ô", "OÞ", "UÌ", "Uì", "Yì", "aÌ", "aì", "aò", "aÞ",
				"eÌ", "eì", "ê", "iÌ", "iì", "oÌ", "oì", "ô", "oÞ", "uÌ",
				"uì", "yì", "Ã", "ã", "Ð", "ð", "IÞ", "iÞ", "UÞ", "uÞ",
				"Õ", "õ", "Ý", "ý", "Aò", "aò", "AÒ", "aÒ", "Âì", "âì",
				"ÂÌ", "âÌ", "ÂÒ", "âÒ", "ÂÞ", "âÞ", "Âò", "âò", "Ãì", "ãì",
				"ÃÌ", "ãÌ", "ÃÒ", "ãÒ", "ÃÞ", "ãÞ", "Ãò", "ãò", "Eò", "eò",
				"EÒ", "eÒ", "EÞ", "eÞ", "Êì", "êì", "ÊÌ", "êÌ", "ÊÒ", "êÒ",
				"ÊÞ", "êÞ", "Êò", "êò", "IÒ", "iÒ", "Iò", "iò", "Oò", "oò",
				"OÒ", "oÒ", "Ôì", "ôì", "ÔÌ", "ôÌ", "ÔÒ", "ôÒ", "ÔÞ", "ôÞ",
				"Ôò", "ôò", "Õì", "õì", "ÕÌ", "õÌ", "ÕÒ", "õÒ", "ÕÞ", "õÞ",
				"Õò", "õò", "Uò", "uò", "UÒ", "uÒ", "Ýì", "ýì", "ÝÌ", "ýÌ",
				"ÝÒ", "ýÒ", "ÝÞ", "ýÞ", "Ýò", "ýò", "YÌ", "yÌ", "Yò", "yò",
				"yÒ", "yÒ", "YÞ", "yÞ"
			};
			string text2 = "";
			for (int i = 0; i < nguon.Length; i++)
			{
				int num = text.IndexOf(nguon[i]);
				bool flag = num > 0;
				if (flag)
				{
					text2 += array[num];
				}
				else
				{
					text2 += nguon[i].ToString();
				}
			}
			return text2;
		}

		// Token: 0x06000FEC RID: 4076 RVA: 0x0019DC10 File Offset: 0x0019BE10
		public void HeThongNhacNho(string string_11, int int_109, string string_12 = "")
		{
			string_11 = this.unitoccp1258(string_11);
			string_12 = this.unitoccp1258(string_12);
			byte[] array = Converter.hexStringToByte("AA55A50000006600970000000000000000000000000000000000000000000000003000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000055AA");
			array[10] = (byte)int_109;
			byte[] bytes = Encoding.GetEncoding(1252).GetBytes(string_12);
			byte[] bytes2 = Encoding.GetEncoding(1252).GetBytes(string_11);
			Buffer.BlockCopy(bytes, 0, array, 12, bytes.Length);
			Buffer.BlockCopy(bytes2, 0, array, 35, bytes2.Length);
			Buffer.BlockCopy(BitConverter.GetBytes(0), 0, array, 4, 2);
			bool flag = this.Client != null;
			if (flag)
			{
				this.Client.Send_Map_Data(array, array.Length);
			}
		}

		// Token: 0x06000FED RID: 4077 RVA: 0x0019DCB0 File Offset: 0x0019BEB0
		public void HeThongLogMessage(string string_11, int int_109, string string_12 = "")
		{
			bool flag = this.GMMode != 0;
			if (flag)
			{
				string_11 = this.unitoccp1258(string_11);
				string_12 = this.unitoccp1258(string_12);
				byte[] array = Converter.hexStringToByte("AA55A50000006600970000000000000000000000000000000000000000000000003000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000055AA");
				array[10] = (byte)int_109;
				byte[] bytes = Encoding.GetEncoding(1252).GetBytes(string_12);
				byte[] bytes2 = Encoding.GetEncoding(1252).GetBytes(string_11);
				Buffer.BlockCopy(bytes, 0, array, 12, bytes.Length);
				Buffer.BlockCopy(bytes2, 0, array, 35, bytes2.Length);
				Buffer.BlockCopy(BitConverter.GetBytes(0), 0, array, 4, 2);
				bool flag2 = this.Client != null;
				if (flag2)
				{
					this.Client.Send_Map_Data(array, array.Length);
				}
			}
		}

		// Token: 0x06000FEE RID: 4078 RVA: 0x0019DD64 File Offset: 0x0019BF64
		public void HeThongNhacNho(string string_11)
		{
			string_11 = this.unitoccp1258(string_11);
			byte[] array = Converter.hexStringToByte("AA55A5000000660097000F000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000055AA");
			byte[] bytes = Encoding.GetEncoding(1252).GetBytes(string_11);
			Buffer.BlockCopy(bytes, 0, array, 35, bytes.Length);
			Buffer.BlockCopy(BitConverter.GetBytes(0), 0, array, 4, 2);
			bool flag = this.Client != null;
			if (flag)
			{
				this.Client.Send_Map_Data(array, array.Length);
			}
		}

		// Token: 0x06000FEF RID: 4079 RVA: 0x0019DDD4 File Offset: 0x0019BFD4
		public void GameMessage(string string_11)
		{
			byte[] array = Converter.hexStringToByte("AA55A5000000660097000F000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000055AA");
			byte[] bytes = Encoding.GetEncoding(1252).GetBytes(string_11);
			Buffer.BlockCopy(bytes, 0, array, 35, bytes.Length);
			Buffer.BlockCopy(BitConverter.GetBytes(0), 0, array, 4, 2);
			bool flag = this.Client != null;
			if (flag)
			{
				this.Client.Send_Map_Data(array, array.Length);
			}
		}

		// Token: 0x06000FF0 RID: 4080 RVA: 0x0019DE3C File Offset: 0x0019C03C
		public void GameMessage(string string_11, int int_109, string string_12 = "")
		{
			byte[] array = Converter.hexStringToByte("AA55A50000006600970000000000000000000000000000000000000000000000003000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000055AA");
			array[10] = (byte)int_109;
			byte[] bytes = Encoding.GetEncoding(1252).GetBytes(string_12);
			byte[] bytes2 = Encoding.GetEncoding(1252).GetBytes(string_11);
			Buffer.BlockCopy(bytes, 0, array, 12, bytes.Length);
			Buffer.BlockCopy(bytes2, 0, array, 35, bytes2.Length);
			Buffer.BlockCopy(BitConverter.GetBytes(0), 0, array, 4, 2);
			bool flag = this.Client != null;
			if (flag)
			{
				this.Client.Send_Map_Data(array, array.Length);
			}
		}

		// Token: 0x06000FF1 RID: 4081 RVA: 0x0019DEC8 File Offset: 0x0019C0C8
		public void SystemNotification(string string_11)
		{
			string_11 = this.unitoccp1258(string_11);
			byte[] array = Converter.hexStringToByte("AA55A50000006600970008000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000055AA");
			byte[] bytes = Encoding.GetEncoding(1252).GetBytes(string_11);
			Buffer.BlockCopy(bytes, 0, array, 35, bytes.Length);
			bool flag = this.Client != null;
			if (flag)
			{
				this.Client.Send_Map_Data(array, array.Length);
			}
		}

		// Token: 0x06000FF2 RID: 4082 RVA: 0x0019DEC8 File Offset: 0x0019C0C8
		public void SystemRollingAnnouncement(string string_11)
		{
			string_11 = this.unitoccp1258(string_11);
			byte[] array = Converter.hexStringToByte("AA55A50000006600970008000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000055AA");
			byte[] bytes = Encoding.GetEncoding(1252).GetBytes(string_11);
			Buffer.BlockCopy(bytes, 0, array, 35, bytes.Length);
			bool flag = this.Client != null;
			if (flag)
			{
				this.Client.Send_Map_Data(array, array.Length);
			}
		}

		// Token: 0x06000FF3 RID: 4083 RVA: 0x00002F6D File Offset: 0x0000116D
		public virtual void SendCurrentRangeBroadcastData(byte[] data, int length)
		{
		}

		// Token: 0x06000FF4 RID: 4084 RVA: 0x00002F6D File Offset: 0x0000116D
		public virtual void SendCurrentRangeBroadcastData(SendingClass pak, int id, int wordid)
		{
		}

		// Token: 0x06000FF5 RID: 4085 RVA: 0x0019DF28 File Offset: 0x0019C128
		public void ThereIsANewBookReminder(int int_109, int int_110)
		{
			foreach (X_Nguoi_Truyen_Thu_Loai x_Nguoi_Truyen_Thu_Loai in this.DanhSach_TruyenThu.Values)
			{
				bool flag = x_Nguoi_Truyen_Thu_Loai.DaXemHayChua == 0;
				if (flag)
				{
					byte[] array = Converter.hexStringToByte("AA550F000000B200010002000000000000F1A755AA");
					Buffer.BlockCopy(BitConverter.GetBytes(int_109), 0, array, 10, 1);
					bool flag2 = int_109 == 3;
					if (flag2)
					{
						Buffer.BlockCopy(BitConverter.GetBytes(int_110), 0, array, 11, 4);
					}
					this.Client.Send_Map_Data(array, array.Length);
				}
			}
		}

		// Token: 0x06000FF6 RID: 4086 RVA: 0x0019DFD8 File Offset: 0x0019C1D8
		public void ViewBiography()
		{
			try
			{
				bool flag = this.DanhSach_TruyenThu != null;
				if (flag)
				{
					byte[] array = Converter.hexStringToByte("AA55D1010000B20023020000");
					byte[] array2 = Converter.hexStringToByte("00000000000000000055AA");
					byte[] array3 = new byte[array.Length + array2.Length + this.DanhSach_TruyenThu.Count * 36];
					Buffer.BlockCopy(array, 0, array3, 0, array.Length);
					Buffer.BlockCopy(array2, 0, array3, array3.Length - array2.Length, array2.Length);
					Buffer.BlockCopy(BitConverter.GetBytes(this.DanhSach_TruyenThu.Count * 36 + 17), 0, array3, 2, 2);
					Buffer.BlockCopy(BitConverter.GetBytes(this.DanhSach_TruyenThu.Count * 36 + 9), 0, array3, 8, 2);
					Buffer.BlockCopy(BitConverter.GetBytes(this.DanhSach_TruyenThu.Count), 0, array3, 11, 2);
					int num = 0;
					foreach (X_Nguoi_Truyen_Thu_Loai x_Nguoi_Truyen_Thu_Loai in this.DanhSach_TruyenThu.Values)
					{
						byte[] array4 = new byte[32];
						Buffer.BlockCopy(BitConverter.GetBytes(x_Nguoi_Truyen_Thu_Loai.TruyenThuID), 0, array4, 0, 4);
						Buffer.BlockCopy(BitConverter.GetBytes(x_Nguoi_Truyen_Thu_Loai.CoPhaiLaNPC), 0, array4, 4, 1);
						byte[] bytes = Encoding.Default.GetBytes(x_Nguoi_Truyen_Thu_Loai.TruyenThuNguoiGui);
						Buffer.BlockCopy(bytes, 0, array4, 5, bytes.Length);
						Buffer.BlockCopy(BitConverter.GetBytes(x_Nguoi_Truyen_Thu_Loai.TruyenThuThoiGian.Year - 2000), 0, array4, 25, 1);
						Buffer.BlockCopy(BitConverter.GetBytes(x_Nguoi_Truyen_Thu_Loai.TruyenThuThoiGian.Month), 0, array4, 26, 1);
						Buffer.BlockCopy(BitConverter.GetBytes(x_Nguoi_Truyen_Thu_Loai.TruyenThuThoiGian.Day), 0, array4, 27, 1);
						Buffer.BlockCopy(BitConverter.GetBytes(x_Nguoi_Truyen_Thu_Loai.TruyenThuThoiGian.Hour), 0, array4, 28, 1);
						Buffer.BlockCopy(BitConverter.GetBytes(x_Nguoi_Truyen_Thu_Loai.TruyenThuThoiGian.Minute), 0, array4, 29, 1);
						Buffer.BlockCopy(BitConverter.GetBytes(x_Nguoi_Truyen_Thu_Loai.DaXemHayChua), 0, array4, 30, 2);
						Buffer.BlockCopy(array4, 0, array3, num * 36 + 13, array4.Length);
						num++;
					}
					this.Client.Send_Map_Data(array3, array3.Length);
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, string.Concat(new object[] { "查看TruyenThuerror()error", this.CharacterFullServerID, "|  ", ex.Message }));
			}
		}

		// Token: 0x06000FF7 RID: 4087 RVA: 0x0019E2AC File Offset: 0x0019C4AC
		public void NPCGuiDiTruyenThu(string string_11, string string_12, int int_109)
		{
			X_Nguoi_Truyen_Thu_Loai x_Nguoi_Truyen_Thu_Loai = new X_Nguoi_Truyen_Thu_Loai();
			x_Nguoi_Truyen_Thu_Loai.TruyenThuID = (int)RxjhClass.GetDBItmeId();
			x_Nguoi_Truyen_Thu_Loai.TruyenThuNguoiGui = string_11;
			x_Nguoi_Truyen_Thu_Loai.TruyenThuNoiDung = string_12;
			x_Nguoi_Truyen_Thu_Loai.TruyenThuThoiGian = DateTime.Now;
			x_Nguoi_Truyen_Thu_Loai.CoPhaiLaNPC = 0;
			x_Nguoi_Truyen_Thu_Loai.DaXemHayChua = 0;
			this.DanhSach_TruyenThu.Add(x_Nguoi_Truyen_Thu_Loai.TruyenThuID, x_Nguoi_Truyen_Thu_Loai);
			this.ViewBiography();
			this.ThereIsANewBookReminder(2, 0);
			bool flag = int_109 == 1;
			if (flag)
			{
				RxjhClass.CreateBiography(string_11, this.UserName, 0, string_12, 2);
			}
		}

		// Token: 0x06000FF8 RID: 4088 RVA: 0x0000C808 File Offset: 0x0000AA08
		public bool KiemTraNguHanhAoChoang_ThuocTinhPhu(X_Vat_Pham_Loai VatPhamCLass_0)
		{
			return true;
		}

		// Token: 0x06000FF9 RID: 4089 RVA: 0x0019E338 File Offset: 0x0019C538
		public bool KiemTraMonGiap_DieuKien(int int_109)
		{
			bool flag = int_109 == 900102 && this.GangLevel < 4;
			bool flag2;
			if (flag)
			{
				this.HeThongNhacNho("CanGiaNhapBangPhai,VaBangPhaiDangCap4TroLenMoiMacDuoc.");
				flag2 = false;
			}
			else
			{
				bool flag3 = int_109 == 900103 && this.GangLevel < 5;
				if (flag3)
				{
					this.HeThongNhacNho("CanGiaNhapBangPhai,VaBangPhaiDangCap5TroLenMoiMacDuoc.");
					flag2 = false;
				}
				else
				{
					bool flag4 = int_109 == 900104 && this.GangLevel < 6;
					if (flag4)
					{
						this.HeThongNhacNho("CanGiaNhapBangPhai,VaBangPhaiDangCap6TroLenMoiMacDuoc.");
						flag2 = false;
					}
					else
					{
						bool flag5 = int_109 >= 900105 && int_109 <= 900108;
						if (flag5)
						{
							bool flag6 = this.GangLevel < 7;
							if (flag6)
							{
								this.HeThongNhacNho("CanGiaNhapBangPhai,VaBangPhaiDangCap7TroLenMoiMacDuoc.");
								return false;
							}
							bool flag7 = this.GangCharacterLevel < 2;
							if (flag7)
							{
								this.HeThongNhacNho("Chỉ bang chủ mới có thể mặc.");
								return false;
							}
						}
						bool flag8 = int_109 >= 900109 && int_109 <= 900112 && this.GangLevel < 7;
						if (flag8)
						{
							this.HeThongNhacNho("CanGiaNhapBangPhai,VaBangPhaiDangCap7TroLenMoiMacDuoc.");
							flag2 = false;
						}
						else
						{
							flag2 = true;
						}
					}
				}
			}
			return flag2;
		}

		// Token: 0x06000FFA RID: 4090 RVA: 0x0019E470 File Offset: 0x0019C670
		public bool QueryThienQuanDiaDoMap(int int_109)
		{
			return int_109 == 3101 || int_109 == 3001 || int_109 == 7001 || int_109 == 2311 || int_109 == 25210 || int_109 == 25209 || int_109 == 25208 || int_109 == 32002;
		}

		// Token: 0x06000FFB RID: 4091 RVA: 0x0019E4C8 File Offset: 0x0019C6C8
		public bool QueryThienQuanDiaDoConditions(int int_109)
		{
			try
			{
				bool flag = this.AppendStatusList != null;
				if (flag)
				{
					bool flag2 = int_109 <= 3001;
					if (flag2)
					{
						bool flag3 = int_109 != 2311;
						if (flag3)
						{
							bool flag4 = int_109 == 3001;
							if (flag4)
							{
								bool addState = this.GetAddState(999000164);
								if (addState)
								{
									return true;
								}
							}
						}
						else
						{
							bool addState2 = this.GetAddState(900000072);
							if (addState2)
							{
								return true;
							}
						}
					}
					else
					{
						bool flag5 = int_109 != 3101;
						if (flag5)
						{
							bool flag6 = int_109 != 7001;
							if (flag6)
							{
								switch (int_109)
								{
								case 25208:
								{
									bool addState3 = this.GetAddState(900000258);
									if (addState3)
									{
										return true;
									}
									break;
								}
								case 25209:
								{
									bool addState4 = this.GetAddState(900000074);
									if (addState4)
									{
										return true;
									}
									break;
								}
								case 25210:
								{
									bool addState5 = this.GetAddState(900000073);
									if (addState5)
									{
										return true;
									}
									break;
								}
								}
							}
							else
							{
								bool addState6 = this.GetAddState(999000165);
								if (addState6)
								{
									return true;
								}
							}
						}
						else
						{
							bool addState7 = this.GetAddState(999000163);
							if (addState7)
							{
								return true;
							}
						}
					}
				}
			}
			catch
			{
				return false;
			}
			return false;
		}

		// Token: 0x06000FFC RID: 4092 RVA: 0x0019E64C File Offset: 0x0019C84C
		public double GetTianguanBenefitBonus(int int_109, int int_110)
		{
			try
			{
				bool flag = int_110 <= 3101;
				if (flag)
				{
					bool flag2 = int_110 == 2311;
					if (flag2)
					{
						return (int_109 == 0) ? (World.ThienQuan_TyLePhanTramKinhNghiep_CoSo + World.ThienQuan_TyLePhanTramKinhNghiep_TangLen * 3.0) : ((double)(World.ThienQuan_TyLePhanTram_RotVatPham_TangCao_CoSo + World.TangTiLe_RotVatPham_TrongDiaDo * 3));
					}
					bool flag3 = int_110 == 3001;
					if (flag3)
					{
						return (int_109 == 0) ? (World.ThienQuan_TyLePhanTramKinhNghiep_CoSo + World.ThienQuan_TyLePhanTramKinhNghiep_TangLen) : ((double)(World.ThienQuan_TyLePhanTram_RotVatPham_TangCao_CoSo + World.TangTiLe_RotVatPham_TrongDiaDo));
					}
					bool flag4 = int_110 == 3101;
					if (flag4)
					{
						return (int_109 == 0) ? World.ThienQuan_TyLePhanTramKinhNghiep_CoSo : ((double)World.ThienQuan_TyLePhanTram_RotVatPham_TangCao_CoSo);
					}
				}
				else
				{
					bool flag5 = int_110 == 7001;
					if (flag5)
					{
						return (int_109 == 0) ? (World.ThienQuan_TyLePhanTramKinhNghiep_CoSo + World.ThienQuan_TyLePhanTramKinhNghiep_TangLen * 2.0) : ((double)(World.ThienQuan_TyLePhanTram_RotVatPham_TangCao_CoSo + World.TangTiLe_RotVatPham_TrongDiaDo * 2));
					}
					switch (int_110)
					{
					case 25208:
						return (int_109 == 0) ? (World.ThienQuan_TyLePhanTramKinhNghiep_CoSo + World.ThienQuan_TyLePhanTramKinhNghiep_TangLen * 6.0) : ((double)(World.ThienQuan_TyLePhanTram_RotVatPham_TangCao_CoSo + World.TangTiLe_RotVatPham_TrongDiaDo * 6));
					case 25209:
						return (int_109 == 0) ? (World.ThienQuan_TyLePhanTramKinhNghiep_CoSo + World.ThienQuan_TyLePhanTramKinhNghiep_TangLen * 5.0) : ((double)(World.ThienQuan_TyLePhanTram_RotVatPham_TangCao_CoSo + World.TangTiLe_RotVatPham_TrongDiaDo * 5));
					case 25210:
						return (int_109 == 0) ? (World.ThienQuan_TyLePhanTramKinhNghiep_CoSo + World.ThienQuan_TyLePhanTramKinhNghiep_TangLen * 4.0) : ((double)(World.ThienQuan_TyLePhanTram_RotVatPham_TangCao_CoSo + World.TangTiLe_RotVatPham_TrongDiaDo * 4));
					default:
					{
						bool flag6 = int_110 == 32002;
						if (flag6)
						{
							return (int_109 == 0) ? 0.2 : ((double)World.TiLe_Rot * 1.2);
						}
						break;
					}
					}
				}
			}
			catch
			{
				return 0.0;
			}
			return 0.0;
		}

		// Token: 0x06000FFD RID: 4093 RVA: 0x0019E858 File Offset: 0x0019CA58
		public bool KiemTra_Phu()
		{
			return this.PublicDrugs != null && (this.PublicDrugs.ContainsKey(1008000027) || this.PublicDrugs.ContainsKey(1008000058) || this.PublicDrugs.ContainsKey(1008000061) || this.PublicDrugs.ContainsKey(1008000028) || this.PublicDrugs.ContainsKey(1008000059) || this.PublicDrugs.ContainsKey(1008000062) || this.PublicDrugs.ContainsKey(1008000029) || this.PublicDrugs.ContainsKey(1008000060) || this.PublicDrugs.ContainsKey(1008000063));
		}

		// Token: 0x06000FFE RID: 4094 RVA: 0x0019E920 File Offset: 0x0019CB20
		public bool KiemTra_Phu2()
		{
			return this.PublicDrugs.ContainsKey(1008000124) || this.PublicDrugs.ContainsKey(1008000141) || this.PublicDrugs.ContainsKey(1008000140) || this.PublicDrugs.ContainsKey(1008000311) || this.PublicDrugs.ContainsKey(1008000877) || this.PublicDrugs.ContainsKey(1008000312) || this.PublicDrugs.ContainsKey(1008000320) || this.PublicDrugs.ContainsKey(1008000318);
		}

		// Token: 0x06000FFF RID: 4095 RVA: 0x0019E9C4 File Offset: 0x0019CBC4
		public int NangCap_DoTrangSuc_NhanDoTrangSuc(int int_109, int int_110, int int_111)
		{
			bool flag = int_111 == 0;
			int num4;
			if (flag)
			{
				switch (int_109)
				{
				case 7:
				{
					int num = int_110;
					bool flag2 = num <= 100018;
					if (flag2)
					{
						bool flag3 = num == 100015;
						if (flag3)
						{
							return 100018;
						}
						bool flag4 = num == 100018;
						if (flag4)
						{
							return 100020;
						}
					}
					else
					{
						bool flag5 = num == 100021;
						if (flag5)
						{
							return 100026;
						}
						bool flag6 = num == 100026;
						if (flag6)
						{
							return 0;
						}
					}
					int_110++;
					return int_110;
				}
				case 8:
				{
					int num2 = int_110;
					bool flag7 = num2 == 11;
					if (flag7)
					{
						return 14;
					}
					bool flag8 = num2 == 16;
					if (flag8)
					{
						return 18;
					}
					bool flag9 = num2 != 18;
					if (flag9)
					{
						int_110++;
						return int_110;
					}
					return 0;
				}
				case 10:
				{
					int num3 = int_110;
					bool flag10 = num3 == 700017;
					if (flag10)
					{
						return 700020;
					}
					bool flag11 = num3 == 700022;
					if (flag11)
					{
						return 700911;
					}
					bool flag12 = num3 != 700911;
					if (flag12)
					{
						int_110++;
						return int_110;
					}
					return 0;
				}
				}
				num4 = 0;
			}
			else
			{
				switch (int_109)
				{
				case 7:
				{
					int num5 = int_110;
					bool flag13 = num5 <= 100018;
					if (flag13)
					{
						bool flag14 = num5 == 100001;
						if (flag14)
						{
							return 0;
						}
						bool flag15 = num5 == 100018;
						if (flag15)
						{
							return 100015;
						}
					}
					else
					{
						bool flag16 = num5 == 100020;
						if (flag16)
						{
							return 100018;
						}
						bool flag17 = num5 == 100026;
						if (flag17)
						{
							return 100021;
						}
					}
					int_110--;
					return int_110;
				}
				case 8:
				{
					int num6 = int_110;
					bool flag18 = num6 == 1;
					if (flag18)
					{
						return 0;
					}
					bool flag19 = num6 == 14;
					if (flag19)
					{
						return 11;
					}
					bool flag20 = num6 != 18;
					if (flag20)
					{
						int_110--;
						return int_110;
					}
					return 16;
				}
				case 10:
				{
					int num7 = int_110;
					bool flag21 = num7 == 700001;
					if (flag21)
					{
						return 0;
					}
					bool flag22 = num7 == 700020;
					if (flag22)
					{
						return 700017;
					}
					bool flag23 = num7 != 700911;
					if (flag23)
					{
						int_110--;
						return int_110;
					}
					return 700022;
				}
				}
				num4 = 0;
			}
			return num4;
		}

		// Token: 0x06001000 RID: 4096 RVA: 0x0019ECC0 File Offset: 0x0019CEC0
		public bool Is_ItASpiritBeast(int int_109)
		{
			return int_109 == 1000000065 || int_109 == 1000000066 || int_109 == 1000000067 || int_109 == 1000000068 || int_109 == 1000000083 || int_109 == 1000000084 || int_109 == 1000000085 || int_109 == 1000000086 || int_109 == 1000001011 || int_109 == 1000001377 || int_109 == 1000001378 || int_109 == 1000001379;
		}

		// Token: 0x06001001 RID: 4097 RVA: 0x0019ED38 File Offset: 0x0019CF38
		public void SendSpiritBeastData(long long_5, X_Linh_Thu_Loai x_Linh_Thu_Loai_0)
		{
			byte[] array = Converter.hexStringToByte("AA555A002D0159104C000B00000001000000000000000000000000000000000000000000000002036300000000000000000000000000000000000000000000000000000000000000000000000000DE071600000000000000000000000000000055AA");
			byte[] bytes = Encoding.Default.GetBytes(x_Linh_Thu_Loai_0.Name);
			Buffer.BlockCopy(bytes, 0, array, 18, bytes.Length);
			Buffer.BlockCopy(BitConverter.GetBytes(x_Linh_Thu_Loai_0.FLD_JOB), 0, array, 38, 1);
			Buffer.BlockCopy(BitConverter.GetBytes(x_Linh_Thu_Loai_0.FLD_JOB_LEVEL), 0, array, 39, 1);
			Buffer.BlockCopy(BitConverter.GetBytes(x_Linh_Thu_Loai_0.FLD_LEVEL), 0, array, 40, 2);
			Buffer.BlockCopy(BitConverter.GetBytes(x_Linh_Thu_Loai_0.FLD_MAGIC1), 0, array, 42, 4);
			Buffer.BlockCopy(BitConverter.GetBytes(x_Linh_Thu_Loai_0.FLD_MAGIC2), 0, array, 46, 4);
			Buffer.BlockCopy(BitConverter.GetBytes(x_Linh_Thu_Loai_0.FLD_MAGIC3), 0, array, 50, 4);
			Buffer.BlockCopy(BitConverter.GetBytes(x_Linh_Thu_Loai_0.FLD_MAGIC4), 0, array, 54, 4);
			Buffer.BlockCopy(BitConverter.GetBytes(x_Linh_Thu_Loai_0.FLD_MAGIC5), 0, array, 58, 4);
			double num = (double)(Convert.ToInt64(World.lever[this.CharacterBeast.FLD_LEVEL]) - Convert.ToInt64(World.lever[this.CharacterBeast.FLD_LEVEL - 1]));
			double num2 = (double)(this.CharacterBeast.FLD_EXP - Convert.ToInt64(World.lever[this.CharacterBeast.FLD_LEVEL - 1]));
			bool flag = num2 < 1.0;
			if (flag)
			{
				this.CharacterBeast.FLD_EXP = Convert.ToInt64(World.lever[this.CharacterBeast.FLD_LEVEL - 1]);
				num2 = 0.0;
			}
			Buffer.BlockCopy(BitConverter.GetBytes((int)num2), 0, array, 62, 4);
			Buffer.BlockCopy(BitConverter.GetBytes((int)num), 0, array, 70, 4);
			Buffer.BlockCopy(BitConverter.GetBytes(long_5), 0, array, 78, 8);
			Buffer.BlockCopy(BitConverter.GetBytes(this.CharacterFullServerID), 0, array, 4, 2);
			bool flag2 = this.Client != null;
			if (flag2)
			{
				this.Client.SendMultiplePackage(array, array.Length);
			}
		}

		// Token: 0x06001002 RID: 4098 RVA: 0x0019EF34 File Offset: 0x0019D134
		public void SendSpiritBeastData(long long_5)
		{
			try
			{
				DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT  *  FROM  TBL_XWWL_Cw  WHERE  ItmeId  ={0}", long_5));
				bool flag = dbtoDataTable != null;
				if (flag)
				{
					bool flag2 = dbtoDataTable.Rows.Count > 0;
					if (flag2)
					{
						byte[] array = Converter.hexStringToByte("AA555A002D0159104C000B00000001000000000000000000000000000000000000000000000002036300000000000000000000000000000000000000000000000000000000000000000000000000DE071600000000000000000000000000000055AA");
						Buffer.BlockCopy(BitConverter.GetBytes(this.CharacterFullServerID), 0, array, 4, 2);
						string text = dbtoDataTable.Rows[0]["Name"].ToString();
						long num = long.Parse(dbtoDataTable.Rows[0]["FLD_EXP"].ToString());
						int num2 = (int)dbtoDataTable.Rows[0]["FLD_LEVEL"];
						int num3 = (int)dbtoDataTable.Rows[0]["FLD_JOB"];
						int num4 = (int)dbtoDataTable.Rows[0]["FLD_JOB_LEVEL"];
						int num5 = (int)dbtoDataTable.Rows[0]["FLD_HP"];
						int num6 = (int)dbtoDataTable.Rows[0]["FLD_MAGIC1"];
						int num7 = (int)dbtoDataTable.Rows[0]["FLD_MAGIC2"];
						int num8 = (int)dbtoDataTable.Rows[0]["FLD_MAGIC3"];
						int num9 = (int)dbtoDataTable.Rows[0]["FLD_MAGIC4"];
						int num10 = (int)dbtoDataTable.Rows[0]["FLD_MAGIC5"];
						byte[] bytes = Encoding.Default.GetBytes(text);
						Buffer.BlockCopy(bytes, 0, array, 18, bytes.Length);
						Buffer.BlockCopy(BitConverter.GetBytes(num3), 0, array, 38, 1);
						Buffer.BlockCopy(BitConverter.GetBytes(num4), 0, array, 39, 1);
						Buffer.BlockCopy(BitConverter.GetBytes(num2), 0, array, 40, 2);
						Buffer.BlockCopy(BitConverter.GetBytes(num6), 0, array, 42, 4);
						Buffer.BlockCopy(BitConverter.GetBytes(num7), 0, array, 46, 4);
						Buffer.BlockCopy(BitConverter.GetBytes(num8), 0, array, 50, 4);
						Buffer.BlockCopy(BitConverter.GetBytes(num9), 0, array, 54, 4);
						Buffer.BlockCopy(BitConverter.GetBytes(num10), 0, array, 58, 4);
						double num11 = (double)(Convert.ToInt64(World.lever[num2]) - Convert.ToInt64(World.lever[num2 - 1]));
						double num12 = (double)(num - Convert.ToInt64(World.lever[num2 - 1]));
						bool flag3 = num12 < 1.0;
						if (flag3)
						{
							Convert.ToInt64(World.lever[num2 - 1]);
							num12 = 0.0;
						}
						Buffer.BlockCopy(BitConverter.GetBytes((int)num12), 0, array, 62, 4);
						Buffer.BlockCopy(BitConverter.GetBytes((int)num11), 0, array, 70, 4);
						Buffer.BlockCopy(BitConverter.GetBytes(long_5), 0, array, 78, 8);
						bool flag4 = this.Client != null;
						if (flag4)
						{
							this.Client.SendMultiplePackage(array, array.Length);
						}
					}
					dbtoDataTable.Dispose();
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, string.Concat(new object[] { "SendSpiritBeastData(long  qjid)error  [", this.Userid, "][", this.UserName, "][", long_5, "]  ", ex.Message }));
			}
		}

		// Token: 0x06001003 RID: 4099 RVA: 0x0019F2E0 File Offset: 0x0019D4E0
		public void CapNhatXepHang_HoaHong(Players players_0, Players players_1, int int_109)
		{
			try
			{
				DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT      *      FROM      TBL_XWWL_RoseTop      WHERE      FLD_NAME      =      '{0}'", players_0.UserName));
				bool flag = dbtoDataTable != null && dbtoDataTable.Rows.Count > 0;
				if (flag)
				{
					DBA.ExeSqlCommand(string.Format("UPDATE      TBL_XWWL_RoseTop      SET      FLD_OUTNUM=FLD_OUTNUM+{1}      WHERE      FLD_NAME='{0}'", players_0.UserName, int_109));
				}
				else
				{
					DBA.ExeSqlCommand(string.Format("INSERT      INTO      TBL_XWWL_RoseTop      (FLD_NAME,FLD_SEX,FLD_ZX,FLD_INNUM,FLD_OUTNUM)      VALUES      ('{0}',{1},{2},{3},{4})", new object[] { players_0.UserName, players_0.Player_Sex, players_0.Player_Zx, 0, int_109 }));
				}
				DataTable dbtoDataTable2 = DBA.GetDBToDataTable(string.Format("SELECT      *      FROM      TBL_XWWL_RoseTop      WHERE      FLD_NAME      =      '{0}'", players_1.UserName));
				bool flag2 = dbtoDataTable2 != null && dbtoDataTable2.Rows.Count > 0;
				if (flag2)
				{
					DBA.ExeSqlCommand(string.Format("UPDATE      TBL_XWWL_RoseTop      SET      FLD_INNUM=FLD_INNUM+{1}      WHERE      FLD_NAME='{0}'", players_1.UserName, int_109));
				}
				else
				{
					DBA.ExeSqlCommand(string.Format("INSERT      INTO      TBL_XWWL_RoseTop      (FLD_NAME,FLD_SEX,FLD_ZX,FLD_INNUM,FLD_OUTNUM)      VALUES      ('{0}',{1},{2},{3},{4})", new object[] { players_1.UserName, players_1.Player_Sex, players_1.Player_Zx, int_109, 0 }));
				}
				bool flag3 = dbtoDataTable2 != null;
				if (flag3)
				{
					dbtoDataTable2.Dispose();
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, string.Concat(new object[] { "CapNhatXepHang_HoaHong()error      [", this.Userid, "][", this.UserName, "][赠送SoLuong:", int_109, "]      ", ex.Message }));
			}
		}

		// Token: 0x06001004 RID: 4100 RVA: 0x0019F4B8 File Offset: 0x0019D6B8
		public void OpenTheRoseRanking(byte[] byte_0, int int_109)
		{
			try
			{
				int num = 1;
				int num2 = 1;
				SendingClass sendingClass = new SendingClass();
				for (int i = 0; i < 4; i++)
				{
					switch (i)
					{
					case 1:
						num = 2;
						num2 = 1;
						break;
					case 2:
						num = 1;
						num2 = 2;
						break;
					case 3:
						num = 2;
						num2 = 2;
						break;
					}
					DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT  top  5  *  FROM  TBL_XWWL_RoseTop  where  FLD_SEX  =  {0}  and  FLD_ZX={1}  Order  By  FLD_INNUM  Desc", num2, num));
					bool flag = dbtoDataTable != null && dbtoDataTable.Rows.Count > 0;
					if (flag)
					{
						for (int j = 0; j < dbtoDataTable.Rows.Count; j++)
						{
							int num3 = j + 1;
							sendingClass.Write1(num3);
							sendingClass.WriteString(dbtoDataTable.Rows[j]["FLD_NAME"].ToString(), 15);
							sendingClass.Write4((int)dbtoDataTable.Rows[j]["FLD_INNUM"]);
							sendingClass.Write4(0);
						}
						bool flag2 = dbtoDataTable.Rows.Count < 5;
						if (flag2)
						{
							for (int k = 0; k < 5 - dbtoDataTable.Rows.Count; k++)
							{
								sendingClass.Write8(0L);
								sendingClass.Write8(0L);
								sendingClass.Write8(0L);
							}
						}
						dbtoDataTable.Dispose();
					}
					else
					{
						bool flag3 = dbtoDataTable != null;
						if (flag3)
						{
							dbtoDataTable.Dispose();
						}
						for (int l = 0; l < 5; l++)
						{
							sendingClass.Write8(0L);
							sendingClass.Write8(0L);
							sendingClass.Write8(0L);
						}
					}
				}
				int num4 = 0;
				int num5 = 0;
				int num6 = 0;
				DataTable dbtoDataTable2 = DBA.GetDBToDataTable("SELECT  FLD_NAME,FLD_INNUM,FLD_OUTNUM  FROM  TBL_XWWL_RoseTop  Order  By  FLD_INNUM  Desc");
				bool flag4 = dbtoDataTable2 != null && dbtoDataTable2.Rows.Count > 0;
				if (flag4)
				{
					for (int m = 0; m < dbtoDataTable2.Rows.Count; m++)
					{
						bool flag5 = dbtoDataTable2.Rows[m]["FLD_NAME"].ToString() == this.UserName;
						if (flag5)
						{
							num4 = m + 1;
							num5 = (int)dbtoDataTable2.Rows[m]["FLD_OUTNUM"];
							num6 = (int)dbtoDataTable2.Rows[m]["FLD_INNUM"];
							break;
						}
					}
				}
				bool flag6 = dbtoDataTable2 != null;
				if (flag6)
				{
					dbtoDataTable2.Dispose();
				}
				sendingClass.Write8((long)num4);
				sendingClass.Write8((long)num5);
				sendingClass.Write8((long)num6);
				sendingClass.Write4(0);
				bool flag7 = this.Client != null;
				if (flag7)
				{
					this.Client.SendPak(sendingClass, 1795, this.CharacterFullServerID);
				}
			}
			catch
			{
			}
		}

		// Token: 0x06001005 RID: 4101 RVA: 0x0019F7E4 File Offset: 0x0019D9E4
		public SendingClass GetUpdatedCharacterRankingData(string string_11, string string_12, int int_109, int int_110, int int_111, int int_112, int int_113)
		{
			SendingClass sendingClass = new SendingClass();
			SendingClass sendingClass2;
			try
			{
				DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT  FLD_FACE,FLD_WEARITEM,FLD_JOB_LEVEL    FROM  TBL_XWWL_Char    where  FLD_NAME='{0}'", string_11), "GameServer");
				bool flag = dbtoDataTable != null && dbtoDataTable.Rows.Count != 0;
				if (flag)
				{
					X_Character_Template_Class x_Character_Template_Class = new X_Character_Template_Class((byte[])dbtoDataTable.Rows[0]["FLD_FACE"]);
					int num = (int)dbtoDataTable.Rows[0]["FLD_JOB_LEVEL"];
					byte[] array = (byte[])dbtoDataTable.Rows[0]["FLD_WEARITEM"];
					X_Vat_Pham_Loai[] array2 = new X_Vat_Pham_Loai[15];
					for (int i = 0; i < 15; i++)
					{
						byte[] array3 = new byte[World.KichThuoc_Cua1VatPham_TrongDatabase];
						bool flag2 = array.Length >= i * World.KichThuoc_Cua1VatPham_TrongDatabase + World.KichThuoc_Cua1VatPham_TrongDatabase;
						if (flag2)
						{
							try
							{
								Buffer.BlockCopy(array, i * World.KichThuoc_Cua1VatPham_TrongDatabase, array3, 0, World.KichThuoc_Cua1VatPham_TrongDatabase);
							}
							catch (Exception ex)
							{
								Form1.WriteLine(i, "  " + ((ex != null) ? ex.ToString() : null));
							}
						}
						array2[i] = new X_Vat_Pham_Loai(array3, i);
					}
					int num2 = BitConverter.ToInt32(array2[0].VatPham_ID, 0);
					int num3 = BitConverter.ToInt32(array2[1].VatPham_ID, 0);
					int num4 = BitConverter.ToInt32(array2[2].VatPham_ID, 0);
					int num5 = BitConverter.ToInt32(array2[4].VatPham_ID, 0);
					int num6 = BitConverter.ToInt32(array2[3].VatPham_ID, 0);
					int num7 = BitConverter.ToInt32(array2[5].VatPham_ID, 0);
					int num8 = BitConverter.ToInt32(array2[6].VatPham_ID, 0);
					int num9 = BitConverter.ToInt32(array2[7].VatPham_ID, 0);
					int num10 = BitConverter.ToInt32(array2[11].VatPham_ID, 0);
					int num11 = BitConverter.ToInt32(array2[13].VatPham_ID, 0);
					int fld_CuongHoaSoLuong = array2[3].FLD_CuongHoaSoLuong;
					dbtoDataTable.Dispose();
					sendingClass.WriteString(string_11, 14);
					sendingClass.Write4(0);
					sendingClass.Write2(0);
					sendingClass.WriteString(string_12, 14);
					sendingClass.Write4(0);
					sendingClass.Write(int_109);
					sendingClass.Write(int_110);
					sendingClass.Write(num);
					sendingClass.Write(int_111);
					sendingClass.Write2(0);
					sendingClass.Write2((int)x_Character_Template_Class.MauToc);
					sendingClass.Write2((int)x_Character_Template_Class.KieuToc);
					sendingClass.Write2((int)x_Character_Template_Class.KhuonMat);
					sendingClass.Write(0);
					sendingClass.Write((int)x_Character_Template_Class.GioiTinh);
					sendingClass.Write4(0);
					sendingClass.Write4(0);
					sendingClass.Write4(0);
					sendingClass.Write4(0);
					sendingClass.Write4(num2);
					sendingClass.Write4(0);
					sendingClass.Write4(num3);
					sendingClass.Write4(0);
					sendingClass.Write4(num4);
					sendingClass.Write4(0);
					sendingClass.Write4(num5);
					sendingClass.Write4(0);
					sendingClass.Write4(num6);
					sendingClass.Write4(0);
					sendingClass.Write4(num7);
					sendingClass.Write4(0);
					sendingClass.Write4(num8);
					sendingClass.Write4(0);
					sendingClass.Write4(num9);
					sendingClass.Write4(0);
					sendingClass.Write4(fld_CuongHoaSoLuong);
					sendingClass.Write4(num10);
					sendingClass.Write4(0);
					sendingClass.Write8(0L);
					sendingClass.Write8(0L);
					sendingClass.Write8(0L);
					sendingClass.Write8(0L);
					sendingClass.Write4(num11);
					sendingClass.Write4(0);
					sendingClass.Write2(0);
					sendingClass.Write2(0);
					sendingClass.Write4(0);
					sendingClass.Write4(0);
					sendingClass.Write2(0);
					sendingClass.Write2(0);
					sendingClass.Write4(0);
					sendingClass.Write4(0);
					sendingClass.Write4(0);
					sendingClass.Write(new byte[48], 0, 48);
					sendingClass.Write4(0);
					sendingClass.Write4(0);
					sendingClass.Write(0);
					sendingClass.WriteName("");
					sendingClass.Write(0);
					sendingClass.Write(0);
					sendingClass.Write(0);
					sendingClass.Write(0);
					sendingClass.Write(0);
					sendingClass.Write(0);
					sendingClass.Write(0);
					sendingClass.Write(0);
					sendingClass.Write2(0);
					sendingClass.Write2(0);
					sendingClass.Write2(0);
					sendingClass.Write2(0);
					sendingClass.Write2(0);
					sendingClass.Write2(0);
					sendingClass.Write2(0);
					sendingClass.Write(new byte[74]);
					sendingClass.Write4(int_113);
					sendingClass.Write4(0);
					sendingClass.Write4(0);
					sendingClass.Write4(0);
					sendingClass.Write4(0);
					sendingClass.Write2(0);
					sendingClass.Write4(0);
					sendingClass.Write4(0);
					sendingClass.Write2(0);
				}
				dbtoDataTable.Dispose();
				sendingClass2 = sendingClass;
			}
			catch (Exception ex2)
			{
				string[] array4 = new string[8];
				array4[0] = "GetUpdatedCharacterData  error";
				array4[1] = this.Client.WorldId.ToString();
				array4[2] = "|";
				array4[3] = this.Client.ToString();
				array4[4] = "  ";
				array4[5] = Converter.ToString(sendingClass.ToArray3());
				array4[6] = "  ";
				string[] array5 = array4;
				array5[7] = ((ex2 != null) ? ex2.ToString() : null);
				Form1.WriteLine(1, string.Concat(array5));
				sendingClass2 = null;
			}
			return sendingClass2;
		}

		// Token: 0x06001006 RID: 4102 RVA: 0x0019FD9C File Offset: 0x0019DF9C
		public SendingClass GetPacketRanking(string string_11, string string_12, int int_109, int int_110, int int_111, int int_112, int int_113)
		{
			SendingClass sendingClass = new SendingClass();
			SendingClass sendingClass2;
			try
			{
				DataTable dbtoDataTable = DBA.GetDBToDataTable("SELECT  FLD_FACE,FLD_WEARITEM,FLD_JOB_LEVEL    FROM  TBL_XWWL_Char    where  FLD_NAME='" + string_11 + "'", "GameServer");
				bool flag = dbtoDataTable != null && dbtoDataTable.Rows.Count != 0;
				if (flag)
				{
					X_Character_Template_Class x_Character_Template_Class = new X_Character_Template_Class((byte[])dbtoDataTable.Rows[0]["FLD_FACE"]);
					int num = (int)dbtoDataTable.Rows[0]["FLD_JOB_LEVEL"];
					byte[] array = (byte[])dbtoDataTable.Rows[0]["FLD_WEARITEM"];
					X_Vat_Pham_Loai[] array2 = new X_Vat_Pham_Loai[15];
					for (int i = 0; i < 15; i++)
					{
						byte[] array3 = new byte[World.KichThuoc_Cua1VatPham_TrongDatabase];
						bool flag2 = array.Length >= i * World.KichThuoc_Cua1VatPham_TrongDatabase + World.KichThuoc_Cua1VatPham_TrongDatabase;
						if (flag2)
						{
							try
							{
								Buffer.BlockCopy(array, i * World.KichThuoc_Cua1VatPham_TrongDatabase, array3, 0, World.KichThuoc_Cua1VatPham_TrongDatabase);
							}
							catch (Exception ex)
							{
								int num2 = i;
								string text = "  ";
								Exception ex2 = ex;
								Form1.WriteLine(num2, text + ((ex2 != null) ? ex2.ToString() : null));
							}
						}
						array2[i] = new X_Vat_Pham_Loai(array3, i);
					}
					int num3 = BitConverter.ToInt32(array2[0].VatPham_ID, 0);
					int num4 = BitConverter.ToInt32(array2[1].VatPham_ID, 0);
					int num5 = BitConverter.ToInt32(array2[2].VatPham_ID, 0);
					int num6 = BitConverter.ToInt32(array2[4].VatPham_ID, 0);
					int num7 = BitConverter.ToInt32(array2[3].VatPham_ID, 0);
					int num8 = BitConverter.ToInt32(array2[5].VatPham_ID, 0);
					int num9 = BitConverter.ToInt32(array2[6].VatPham_ID, 0);
					int num10 = BitConverter.ToInt32(array2[7].VatPham_ID, 0);
					int num11 = BitConverter.ToInt32(array2[11].VatPham_ID, 0);
					int num12 = BitConverter.ToInt32(array2[13].VatPham_ID, 0);
					int fld_CuongHoaSoLuong = array2[3].FLD_CuongHoaSoLuong;
					dbtoDataTable.Dispose();
					sendingClass.WriteString(string_11, 14);
					sendingClass.Write(0);
					sendingClass.Write4(0);
					sendingClass.WriteString(string_12, 14);
					sendingClass.Write4(0);
					sendingClass.Write(int_109);
					sendingClass.Write(int_110);
					sendingClass.Write(num);
					sendingClass.Write(int_111);
					sendingClass.Write2((int)x_Character_Template_Class.MauToc);
					sendingClass.Write2((int)x_Character_Template_Class.KieuToc);
					sendingClass.Write2((int)x_Character_Template_Class.KhuonMat);
					sendingClass.Write(new byte[7], 0, 7);
					sendingClass.Write((int)x_Character_Template_Class.AmThanh);
					sendingClass.Write((int)x_Character_Template_Class.GioiTinh);
					sendingClass.Write4(0);
					sendingClass.Write4(0);
					sendingClass.Write4(0);
					sendingClass.Write4(0);
					sendingClass.Write4(num3);
					sendingClass.Write4(0);
					sendingClass.Write4(num4);
					sendingClass.Write4(0);
					sendingClass.Write4(num5);
					sendingClass.Write4(0);
					sendingClass.Write4(num6);
					sendingClass.Write4(0);
					sendingClass.Write4(num7);
					sendingClass.Write4(0);
					sendingClass.Write4(num8);
					sendingClass.Write4(0);
					sendingClass.Write4(num9);
					sendingClass.Write4(0);
					sendingClass.Write4(num10);
					sendingClass.Write4(0);
					sendingClass.Write(fld_CuongHoaSoLuong);
					sendingClass.Write4(num11);
					sendingClass.Write4(0);
					sendingClass.Write8(0L);
					sendingClass.Write8(0L);
					sendingClass.Write8(0L);
					sendingClass.Write8(0L);
					sendingClass.Write4(num12);
					sendingClass.Write4(0);
					sendingClass.Write2(0);
					sendingClass.Write2(0);
					sendingClass.Write4(0);
					sendingClass.Write4(0);
					sendingClass.Write2(0);
					sendingClass.Write2(0);
					sendingClass.Write4(0);
					sendingClass.Write4(0);
					sendingClass.Write4(0);
					sendingClass.Write(new byte[48], 0, 48);
					sendingClass.Write4(0);
					sendingClass.Write4(0);
					sendingClass.Write(0);
					sendingClass.WriteName("");
					sendingClass.Write(0);
					sendingClass.Write(0);
					sendingClass.Write(0);
					sendingClass.Write(0);
					sendingClass.Write(0);
					sendingClass.Write(0);
					sendingClass.Write(0);
					sendingClass.Write(0);
					sendingClass.Write2(0);
					sendingClass.Write2(0);
					sendingClass.Write2(0);
					sendingClass.Write2(0);
					sendingClass.Write2(0);
					sendingClass.Write2(0);
					sendingClass.Write2(0);
					sendingClass.Write(new byte[51]);
					sendingClass.Write4(int_113);
					sendingClass.Write4(0);
					sendingClass.Write4(0);
					sendingClass.Write4(0);
					sendingClass.Write4(0);
					sendingClass.Write2(0);
					sendingClass.Write4(0);
					sendingClass.Write4(0);
					sendingClass.Write2(0);
					sendingClass.Write(new byte[47]);
				}
				dbtoDataTable.Dispose();
				sendingClass2 = sendingClass;
			}
			catch (Exception ex3)
			{
				string[] array4 = new string[8];
				array4[0] = "得到更新人物数据  出错";
				array4[1] = this.Client.WorldId.ToString();
				array4[2] = "|";
				array4[3] = this.Client.ToString();
				array4[4] = "  ";
				array4[5] = Converter.ToString(sendingClass.ToArray3());
				array4[6] = "  ";
				string[] array5 = array4;
				array5[7] = ((ex3 != null) ? ex3.ToString() : null);
				Form1.WriteLine(1, string.Concat(array5));
				sendingClass2 = null;
			}
			return sendingClass2;
		}

		// Token: 0x06001007 RID: 4103 RVA: 0x001A0374 File Offset: 0x0019E574
		public void DangNhapVaoTroChoi_GuiDiTruyenThu(string string_11, string string_12, string string_13)
		{
			bool flag = RxjhClass.GetUserName(string_12) != 1 && this.GetCharacterData(string_12) != null;
			if (flag)
			{
				X_Nguoi_Truyen_Thu_Loai x_Nguoi_Truyen_Thu_Loai = new X_Nguoi_Truyen_Thu_Loai();
				x_Nguoi_Truyen_Thu_Loai.TruyenThuID = (int)RxjhClass.GetDBItmeId();
				x_Nguoi_Truyen_Thu_Loai.TruyenThuNguoiGui = string_13;
				x_Nguoi_Truyen_Thu_Loai.TruyenThuNoiDung = string_11;
				x_Nguoi_Truyen_Thu_Loai.TruyenThuThoiGian = DateTime.Now;
				x_Nguoi_Truyen_Thu_Loai.CoPhaiLaNPC = 1;
				x_Nguoi_Truyen_Thu_Loai.DaXemHayChua = 0;
				this.DanhSach_TruyenThu.Add(x_Nguoi_Truyen_Thu_Loai.TruyenThuID, x_Nguoi_Truyen_Thu_Loai);
				this.ViewBiography();
				this.ThereIsANewBookReminder(2, 0);
			}
		}

		// Token: 0x06001008 RID: 4104 RVA: 0x001A0400 File Offset: 0x0019E600
		public int TinhToan_ThangThienVoCong_UyLuc(X_Vo_Cong_Loai VoCongClass_0)
		{
			bool flag = this.VoCongMoi[VoCongClass_0.FLD_VoCongLoaiHinh, VoCongClass_0.FLD_INDEX] != null;
			int num;
			if (flag)
			{
				bool flag2 = VoCongClass_0.FLD_VoCongLoaiHinh == 3;
				if (flag2)
				{
					num = VoCongClass_0.FLD_AT + (this.VoCongMoi[VoCongClass_0.FLD_VoCongLoaiHinh, VoCongClass_0.FLD_INDEX].VoCong_DangCap - 1) * VoCongClass_0.FLD_MoiCapThemNguyHai / World.ThangThienKyNang_CapDoTangThem;
				}
				else
				{
					bool flag3 = this.VoCongMoi[VoCongClass_0.FLD_VoCongLoaiHinh, VoCongClass_0.FLD_INDEX].VoCong_DangCap > 1;
					if (flag3)
					{
						num = VoCongClass_0.FLD_AT + (this.VoCongMoi[VoCongClass_0.FLD_VoCongLoaiHinh, VoCongClass_0.FLD_INDEX].VoCong_DangCap - 1) * VoCongClass_0.FLD_MoiCapThemNguyHai;
					}
					else
					{
						num = VoCongClass_0.FLD_AT;
					}
				}
			}
			else
			{
				num = 0;
			}
			return num;
		}

		// Token: 0x06001009 RID: 4105 RVA: 0x001A04E0 File Offset: 0x0019E6E0
		public void UpdateServerList(string string_11)
		{
			try
			{
				string[] array = string_11.Split(new char[] { ',' });
				ServerList serverList = new ServerList();
				serverList.ServerIP = array[1];
				serverList.ServerPort = int.Parse(array[2]);
				serverList.ServerID = int.Parse(array[3]);
				int num = int.Parse(array[0]);
				ServerList serverList2;
				bool flag = !this.SerList.TryGetValue(num, out serverList2);
				if (flag)
				{
					this.SerList.Add(num, serverList);
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, string.Concat(new string[] { "换线      获取服务器列表      error      [", this.Userid, "][", this.UserName, "]      ", ex.Message }));
			}
		}

		// Token: 0x0600100A RID: 4106 RVA: 0x001A05C0 File Offset: 0x0019E7C0
		public void kickidlog(string string_11)
		{
			logo.kickid(string.Concat(new string[]
			{
				this.Userid,
				"|",
				this.UserName,
				"|",
				this.Client.ToString(),
				"|",
				string_11
			}));
		}

		// Token: 0x0600100B RID: 4107 RVA: 0x001A061C File Offset: 0x0019E81C
		public double[] getRateCuongHoa(double MinRate, double MaxRate, HcItimesClass BuaMayMan = null)
		{
			double[] array = new double[] { MinRate, MaxRate };
			double num = (MaxRate - MinRate) / 100.0;
			bool flag = this.FLD_VIP == 1;
			if (flag)
			{
				array[0] += 100.0 * World.VIP_Bonus_Lucky;
				array[1] += 100.0 * World.VIP_Bonus_Lucky;
			}
			bool flag2 = World.UpgradeItem_Rate_Control != 0.0;
			if (flag2)
			{
				array[0] += 100.0 * World.UpgradeItem_Rate_Control;
				array[1] += 100.0 * World.UpgradeItem_Rate_Control;
			}
			bool flag3 = this.PublicDrugs.ContainsKey(1008000312);
			if (flag3)
			{
				array[0] *= 1.05;
				array[1] *= 1.05;
			}
			bool flag4 = BuaMayMan != null;
			if (flag4)
			{
				int num2 = BitConverter.ToInt32(BuaMayMan.VatPham_id, 0);
				int num3 = World.checkLuckyItem((long)num2);
				array[0] += (double)num3 * num;
				array[1] += (double)num3 * num;
				this.GameMessage("BuÌa may mãìn: +" + num3.ToString() + "%", 24, "");
			}
			bool flag5 = this.Total_Player_Bonus_Lucky != 0.0;
			if (flag5)
			{
				array[0] += 100.0 * this.Total_Player_Bonus_Lucky * num;
				array[1] += 100.0 * this.Total_Player_Bonus_Lucky * num;
			}
			return array;
		}

		// Token: 0x0600100C RID: 4108 RVA: 0x001A07DC File Offset: 0x0019E9DC
		public void Ip_Bonus(Players Play)
		{
			bool flag = !Play.AppendStatusList.ContainsKey(999000112);
			if (flag)
			{
				int num = ((23 - DateTime.Now.Hour) * 3600 + (59 - DateTime.Now.Minute) * 60 + (59 - DateTime.Now.Second + 5)) * 1000;
				X_Them_Vao_Trang_Thai_Loai x_Them_Vao_Trang_Thai_Loai = new X_Them_Vao_Trang_Thai_Loai(Play, num, 999000112, 0, 0);
				Play.AppendStatusList.Add(999000112, x_Them_Vao_Trang_Thai_Loai);
				Play.StatusEffect(BitConverter.GetBytes(999000112), 1, num);
				Play.FLD_NhanVat_ThemVao_ThuHoachDuocTienTrongGame_TiLePhanTram += 0.2;
				Play.FLD_NhanVat_ThemVao_XacXuatRotVatPham_TiLePhanTram += 0.2;
				Play.FLD_NhanVat_ThemVao_HopThanh_XacXuatThanhCong_TiLePhanTram += 0.05;
				Play.FLD_NhanVat_ThemVao_PhanTramKinhNghiem += 0.2;
				Play.UpdateMartialArtsAndStatus();
				Play.CapNhat_HP_MP_SP();
				Play.GameMessage("Hiêòu ýìng IP Bonus bãìt ðâÌu !!!", 10, "");
			}
		}

		// Token: 0x0600100D RID: 4109 RVA: 0x001A08FC File Offset: 0x0019EAFC
		public void Get_Bonus_From_SetTrangBi()
		{
			SetTrangBi_BonusClass tbbonusClass = SetTrangBi_BonusClass.GetTBBonusClass(this.FLD_Check_TrangBiGroup);
			bool flag = tbbonusClass != null;
			if (flag)
			{
				bool flag2 = tbbonusClass.FLD_BonusATK != 0;
				if (flag2)
				{
					this.FLD_TrangBi_ThemVao_CongKich += tbbonusClass.FLD_BonusATK;
				}
				bool flag3 = tbbonusClass.FLD_BonusDEF != 0;
				if (flag3)
				{
					this.FLD_TrangBi_ThemVao_PhongNguNew += tbbonusClass.FLD_BonusDEF;
				}
				bool flag4 = tbbonusClass.FLD_BonusCLVC != 0;
				if (flag4)
				{
					this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += (double)tbbonusClass.FLD_BonusCLVC / 100.0;
				}
				bool flag5 = tbbonusClass.FLD_BonusULPT != 0;
				if (flag5)
				{
					this.FLD_TrangBi_LucPhongNguVoCong += (double)tbbonusClass.FLD_BonusULPT;
				}
				bool flag6 = tbbonusClass.FLD_BonusHP != 0;
				if (flag6)
				{
					this.FLD_TrangBi_ThemVao_HP += tbbonusClass.FLD_BonusHP;
				}
				bool flag7 = tbbonusClass.FLD_BonusMP != 0;
				if (flag7)
				{
					this.FLD_TrangBi_ThemVao_MP = tbbonusClass.FLD_BonusMP;
				}
				bool flag8 = tbbonusClass.FLD_BonusCX != 0;
				if (flag8)
				{
					this.FLD_TrangBi_ThemVao_TrungDich += tbbonusClass.FLD_BonusCX;
				}
				bool flag9 = tbbonusClass.FLD_BonusNT != 0;
				if (flag9)
				{
					this.FLD_TrangBi_ThemVao_NeTranh += tbbonusClass.FLD_BonusNT;
				}
			}
		}

		// Token: 0x0600100E RID: 4110 RVA: 0x001A0A4C File Offset: 0x0019EC4C
		public RandomItemOptionsClass GetOptions_ForItem(int fromItemID, int type)
		{
			return RandomItemOptionsClass.Get_ItemOptions(fromItemID, type);
		}

		// Token: 0x0600100F RID: 4111 RVA: 0x001A0A68 File Offset: 0x0019EC68
		public void DatDuocBonusVatPhamTheoCuongHoa(int cuonghoa_sl, int pid)
		{
			try
			{
				ItmeClass itmeID = ItmeClass.GetItmeID(pid);
				BonusItemByUpgradeClass bonusItemByUpgrade = BonusItemByUpgradeClass.GetBonusItemByUpgrade(cuonghoa_sl, itmeID.FLD_RESIDE2);
				bool flag = bonusItemByUpgrade != null;
				if (flag)
				{
					bool flag2 = bonusItemByUpgrade.FLD_ATK != 0;
					if (flag2)
					{
						this.FLD_TrangBi_ThemVao_CongKich += bonusItemByUpgrade.FLD_ATK;
					}
					bool flag3 = bonusItemByUpgrade.FLD_DEF != 0;
					if (flag3)
					{
						this.FLD_TrangBi_ThemVao_PhongNguNew += bonusItemByUpgrade.FLD_DEF;
					}
					bool flag4 = bonusItemByUpgrade.FLD_SkillATK != 0;
					if (flag4)
					{
						this.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram += (double)bonusItemByUpgrade.FLD_SkillATK / 100.0;
					}
					bool flag5 = bonusItemByUpgrade.FLD_SkillDEF != 0;
					if (flag5)
					{
						this.FLD_TrangBi_LucPhongNguVoCong += (double)bonusItemByUpgrade.FLD_SkillDEF;
					}
					bool flag6 = bonusItemByUpgrade.FLD_HP != 0;
					if (flag6)
					{
						this.FLD_TrangBi_ThemVao_HP += bonusItemByUpgrade.FLD_HP;
					}
					bool flag7 = bonusItemByUpgrade.FLD_MP != 0;
					if (flag7)
					{
						this.FLD_TrangBi_ThemVao_MP += bonusItemByUpgrade.FLD_MP;
					}
					bool flag8 = bonusItemByUpgrade.FLD_ACCURACY != 0;
					if (flag8)
					{
						this.FLD_TrangBi_ThemVao_TrungDich += bonusItemByUpgrade.FLD_ACCURACY;
					}
					bool flag9 = bonusItemByUpgrade.FLD_EVASION != 0;
					if (flag9)
					{
						this.FLD_TrangBi_ThemVao_NeTranh += bonusItemByUpgrade.FLD_EVASION;
					}
					bool flag10 = bonusItemByUpgrade.FLD_ABILITIES != 0;
					if (flag10)
					{
						this.FLD_TrangBi_ThemVao_KhiCong += bonusItemByUpgrade.FLD_ABILITIES;
					}
				}
			}
			catch (Exception ex)
			{
				int num = 1;
				string text = "DatDuocBonusVatPhamTheoCuongHoa() Error : ";
				Exception ex2 = ex;
				Form1.WriteLine(num, text + ((ex2 != null) ? ex2.ToString() : null));
			}
		}

		// Token: 0x06001010 RID: 4112 RVA: 0x001A0C34 File Offset: 0x0019EE34
		public void ThietLapThongSo_HieuUngBatLoi_ThuocTinh(int index, int kieu_tt, int sl_tt)
		{
			this.HeThongLogMessage("ThietLapThongSo_HieuUngBatLoi_ThuocTinh", 7, "");
			bool flag = index == 0 && kieu_tt != 0 && sl_tt > 0;
			if (flag)
			{
				this.NguoiChoi_ThuocTinh_TrangBi = this.GetName_Element_ByType(kieu_tt);
				this.TyLeGiamBot_HieuUngBatLoi = this.Get_Rate_ElementEffect(index, kieu_tt, sl_tt);
			}
			else
			{
				bool flag2 = index == 3 && kieu_tt != 0 && sl_tt > 0;
				if (flag2)
				{
					this.NguoiChoi_ThuocTinh_VuKhi = this.GetName_Element_ByType(kieu_tt);
					this.TyLeXuatHien_HieuUngBatLoi = this.Get_Rate_ElementEffect(index, kieu_tt, sl_tt);
				}
			}
		}

		// Token: 0x06001011 RID: 4113 RVA: 0x001A0CB8 File Offset: 0x0019EEB8
		public void ThietLapThongSo_HieuUngTuLinh(int index, int kieu_tulinh, int sl_hacap)
		{
			this.HeThongLogMessage("ThietLapThongSo_HieuUngTuLinh", 7, "");
			bool flag = index == 0 && kieu_tulinh != 0 && sl_hacap != 0;
			if (flag)
			{
				this.NguoiChoi_TTTuLinh_TrangBi = this.GetName_TuLinh_ByType(kieu_tulinh);
				this.NguoiChoi_TTTuLinh_TrangBi_CapDo = sl_hacap;
				this.HeThongLogMessage(string.Concat(new object[] { "Thuộc Tính Tứ Linh Trang Bị : ", this.NguoiChoi_TTTuLinh_TrangBi, " cấp độ [", this.NguoiChoi_TTTuLinh_TrangBi_CapDo, "]" }), 7, "");
			}
			else
			{
				bool flag2 = index == 3 && kieu_tulinh != 0 && sl_hacap != 0;
				if (flag2)
				{
					this.NguoiChoi_TTTuLinh_VuKhi = this.GetName_TuLinh_ByType(kieu_tulinh);
					this.NguoiChoi_TTTuLinh_VuKhi_CapDo = sl_hacap;
					this.HeThongLogMessage(string.Concat(new object[] { "Thuộc Tính Tứ Linh Vũ Khí : ", this.NguoiChoi_TTTuLinh_VuKhi, " cấp độ [", this.NguoiChoi_TTTuLinh_VuKhi_CapDo, "]" }), 7, "");
				}
			}
		}

		// Token: 0x06001012 RID: 4114 RVA: 0x001A0DB8 File Offset: 0x0019EFB8
		public string GetName_Element_ByType(int kieu_tt)
		{
			bool flag = kieu_tt == 1;
			string text;
			if (flag)
			{
				text = "Hoả";
			}
			else
			{
				bool flag2 = kieu_tt == 2;
				if (flag2)
				{
					text = "Thuỷ";
				}
				else
				{
					bool flag3 = kieu_tt == 3;
					if (flag3)
					{
						text = "Phong";
					}
					else
					{
						bool flag4 = kieu_tt == 4;
						if (flag4)
						{
							text = "Nội";
						}
						else
						{
							bool flag5 = kieu_tt == 5;
							if (flag5)
							{
								text = "Ngoại";
							}
							else
							{
								bool flag6 = kieu_tt == 6;
								if (flag6)
								{
									text = "Độc";
								}
								else
								{
									text = "";
								}
							}
						}
					}
				}
			}
			return text;
		}

		// Token: 0x06001013 RID: 4115 RVA: 0x001A0E48 File Offset: 0x0019F048
		public string GetName_TuLinh_ByType(int kieu_tt)
		{
			bool flag = kieu_tt == 1;
			string text;
			if (flag)
			{
				text = "Huyền Vũ";
			}
			else
			{
				bool flag2 = kieu_tt == 2;
				if (flag2)
				{
					text = "Chu Tước";
				}
				else
				{
					bool flag3 = kieu_tt == 3;
					if (flag3)
					{
						text = "Bạch Hổ";
					}
					else
					{
						bool flag4 = kieu_tt == 4;
						if (flag4)
						{
							text = "Thanh Long";
						}
						else
						{
							text = "";
						}
					}
				}
			}
			return text;
		}

		// Token: 0x06001014 RID: 4116 RVA: 0x001A0EB0 File Offset: 0x0019F0B0
		public double Get_Rate_ElementEffect(int index, int kieu_tt, int sl_tt)
		{
			bool flag = index == 0;
			if (flag)
			{
				try
				{
					bool flag2 = World.ThietLap_TyLe_KhacCheThuocTinh_TrangBi != "";
					if (flag2)
					{
						string[] array = World.ThietLap_TyLe_KhacCheThuocTinh_TrangBi.Split(new char[] { ',' });
						return double.Parse(array[kieu_tt - 1]) * (double)sl_tt;
					}
					return 0.0;
				}
				catch
				{
					return 0.0;
				}
			}
			bool flag3 = index == 3;
			double num;
			if (flag3)
			{
				bool flag4 = World.ThietLap_TyLe_HieuQuaThuocTinh_VuKhi != "";
				if (flag4)
				{
					string[] array2 = World.ThietLap_TyLe_HieuQuaThuocTinh_VuKhi.Split(new char[] { ',' });
					num = double.Parse(array2[kieu_tt - 1]) * (double)sl_tt;
				}
				else
				{
					num = 0.0;
				}
			}
			else
			{
				num = 0.0;
			}
			return num;
		}

		// Token: 0x0400070C RID: 1804
		public int OffLine_TreoMay_VoCong_ID;

		// Token: 0x0400070D RID: 1805
		public int OffLine_TreoMay_CongKich_QuaiVat;

		// Token: 0x0400070E RID: 1806
		public int OffLine_TreoMay_BanDo;

		// Token: 0x0400070F RID: 1807
		public int OffLine_TreoMay_ToaDo_X;

		// Token: 0x04000710 RID: 1808
		public int OffLine_TreoMay_ToaDo_Y;

		// Token: 0x04000711 RID: 1809
		public int Auto_DanhQuai_GiamSat_ThoiGian_Flag;

		// Token: 0x04000712 RID: 1810
		public DateTime Auto_DanhQuai_GiamSat_ThoiGian;

		// Token: 0x04000713 RID: 1811
		public int Auto_DanhQuai_HinhThuc;

		// Token: 0x04000714 RID: 1812
		public bool Auto_Offline;

		// Token: 0x04000715 RID: 1813
		public List<int> List_BuffOffline_SkillID = new List<int>();

		// Token: 0x04000716 RID: 1814
		private object thisLock = new object();

		// Token: 0x04000717 RID: 1815
		public List<Players> tem = new List<Players>();

		// Token: 0x04000718 RID: 1816
		public List<int> ShortcutBar = new List<int>();

		// Token: 0x04000719 RID: 1817
		public List<int> DatDuoc_BangPhaiHuyHieu_ID = new List<int>();

		// Token: 0x0400071A RID: 1818
		public float Speed = 127f;

		// Token: 0x0400071B RID: 1819
		public X_Vo_Cong_Loai[,] VoCongMoi = new X_Vo_Cong_Loai[4, 32];

		// Token: 0x0400071C RID: 1820
		public int WalkingStatusId = 1;

		// Token: 0x0400071D RID: 1821
		public Timer CheckToaDo = new Timer(6000.0);

		// Token: 0x0400071E RID: 1822
		public Timer Auto_Offline_Timer = new Timer(1000.0);

		// Token: 0x0400071F RID: 1823
		private byte[] KieuDang = Converter.hexStringToByte("00000000030000000000FFFF0000FFFF");

		// Token: 0x04000720 RID: 1824
		public double QuyenSu_HoiTamNhatKich_UyLuc = 0.3;

		// Token: 0x04000721 RID: 1825
		public string NhanCuoiKhacChu = string.Empty;

		// Token: 0x04000722 RID: 1826
		public float TocDoDiChuyen_Max = 100f;

		// Token: 0x04000723 RID: 1827
		public int HonNhan_NguoiDat_CauHoiDapAn = 2;

		// Token: 0x04000724 RID: 1828
		public string TempGameSecurityCode = string.Empty;

		// Token: 0x04000725 RID: 1829
		public string GameSecurityCode = string.Empty;

		// Token: 0x04000726 RID: 1830
		public string StoreName = string.Empty;

		// Token: 0x04000727 RID: 1831
		private string string_0 = string.Empty;

		// Token: 0x04000728 RID: 1832
		private string string_1 = string.Empty;

		// Token: 0x04000729 RID: 1833
		private string string_2 = string.Empty;

		// Token: 0x0400072A RID: 1834
		private string string_3 = string.Empty;

		// Token: 0x0400072B RID: 1835
		private string string_4 = string.Empty;

		// Token: 0x0400072C RID: 1836
		private string string_5 = string.Empty;

		// Token: 0x0400072D RID: 1837
		private string string_6 = string.Empty;

		// Token: 0x0400072E RID: 1838
		private bool bool_0 = true;

		// Token: 0x0400072F RID: 1839
		public string _TheLucChienPhePhai = string.Empty;

		// Token: 0x04000730 RID: 1840
		public string ClientSettings = string.Empty;

		// Token: 0x04000731 RID: 1841
		public byte[] MobileLastPacket = new byte[52];

		// Token: 0x04000732 RID: 1842
		public byte[] AttackLastPacket = new byte[36];

		// Token: 0x04000733 RID: 1843
		public byte[] HeartLastPacket = new byte[16];

		// Token: 0x04000734 RID: 1844
		public Dictionary<int, ServerList> SerList;

		// Token: 0x04000735 RID: 1845
		public Timer InvincibleTimeCounter;

		// Token: 0x04000736 RID: 1846
		public Timer MobileMapTimer;

		// Token: 0x04000737 RID: 1847
		public Timer RecoveryTimeCounter;

		// Token: 0x04000738 RID: 1848
		public bool Ninja_BatDauPhanThuongKyNang;

		// Token: 0x04000739 RID: 1849
		public bool Check_Kep_Skill;

		// Token: 0x0400073A RID: 1850
		public bool checkcomboskill_DamHoaLien;

		// Token: 0x0400073B RID: 1851
		public double Ninja_PhanThuongTanCongVatLy;

		// Token: 0x0400073C RID: 1852
		public double Ninja_MaPhap_TanCong_TangThem;

		// Token: 0x0400073D RID: 1853
		public double ThangThienKhiCong_CapDoVoCong;

		// Token: 0x0400073E RID: 1854
		public bool WhetherToUpdateTheConfiguration;

		// Token: 0x0400073F RID: 1855
		public bool Online;

		// Token: 0x04000740 RID: 1856
		public bool ArchiveTime;

		// Token: 0x04000741 RID: 1857
		public ConfigClass Config;

		// Token: 0x04000742 RID: 1858
		public bool PKTuVong;

		// Token: 0x04000743 RID: 1859
		public bool Player_VoDich;

		// Token: 0x04000744 RID: 1860
		public bool MoRaTrong_CuaHang;

		// Token: 0x04000745 RID: 1861
		public bool MoRaGiaoDich;

		// Token: 0x04000746 RID: 1862
		public bool MoRa_CuaHangCaNhan;

		// Token: 0x04000747 RID: 1863
		public bool Exiting;

		// Token: 0x04000748 RID: 1864
		public bool InTheShop;

		// Token: 0x04000749 RID: 1865
		public bool YeuHoaThanhThao;

		// Token: 0x0400074A RID: 1866
		public int InTheShopID;

		// Token: 0x0400074B RID: 1867
		public bool OpenWarehouse;

		// Token: 0x0400074C RID: 1868
		public Dictionary<int, X_Nguoi_Truyen_Thu_Loai> DanhSach_TruyenThu;

		// Token: 0x0400074D RID: 1869
		private NetState netState_0;

		// Token: 0x0400074E RID: 1870
		public bool FLD_canYouSendFlowers;

		// Token: 0x0400074F RID: 1871
		public int _CurrentlyOperatingNPC;

		// Token: 0x04000750 RID: 1872
		public int NgungThanBaoChau_ViTri;

		// Token: 0x04000751 RID: 1873
		public int NguongSo_NhipTim;

		// Token: 0x04000752 RID: 1874
		public bool Meditate;

		// Token: 0x04000753 RID: 1875
		public int PVPScore;

		// Token: 0x04000754 RID: 1876
		public int PVPEscapes;

		// Token: 0x04000755 RID: 1877
		public Dictionary<int, X_Cong_Huu_Duoc_Pham_Loai> SymbolList;

		// Token: 0x04000756 RID: 1878
		public int _currentOperationType;

		// Token: 0x04000757 RID: 1879
		public Dictionary<int, string> allChars;

		// Token: 0x04000758 RID: 1880
		public X_Toa_Do_Class ToaDoNew;

		// Token: 0x04000759 RID: 1881
		public X_Linh_Thu_Loai CharacterBeast;

		// Token: 0x0400075A RID: 1882
		public ThreadSafeDictionary<int, NpcClass> NpcList;

		// Token: 0x0400075B RID: 1883
		public ThreadSafeDictionary<double, X_Mat_Dat_Vat_Pham_Loai> ListOfGroundItems;

		// Token: 0x0400075C RID: 1884
		public Hashtable ThoLinhPhu_ToaDo;

		// Token: 0x0400075D RID: 1885
		public ThreadSafeDictionary<int, X_Them_Vao_Trang_Thai_Loai> AppendStatusList;

		// Token: 0x0400075E RID: 1886
		public ThreadSafeDictionary<int, X_Them_Vao_Trang_Thai_New_Loai> AppendStatusNewList;

		// Token: 0x0400075F RID: 1887
		public ThreadSafeDictionary<int, X_Di_Thuong_Trang_Thai_Loai> TrangThai_BatThuong;

		// Token: 0x04000760 RID: 1888
		public ThreadSafeDictionary<int, X_Di_Thuong_Trang_Thai_Cong_Kich_Loai> TrangThai_TanCong_BatThuong;

		// Token: 0x04000761 RID: 1889
		public ThreadSafeDictionary<int, X_Di_Thuong_Trang_Thai_Phong_Ngu_Loai> TrangThai_PhongThu_BatThuong;

		// Token: 0x04000762 RID: 1890
		public ThreadSafeDictionary<int, X_Di_Thuong_Roi_Lam_Trang_Thai_Loai> TrangThai_XanhLam_BatThuong;

		// Token: 0x04000763 RID: 1891
		public ThreadSafeDictionary<int, X_Di_Thuong_Mat_Mau_Trang_Thai_Loai> TrangThai_MatMau_BatThuong;

		// Token: 0x04000764 RID: 1892
		public int TitlePoints;

		// Token: 0x04000765 RID: 1893
		public ThreadSafeDictionary<int, X_Than_Nu_Di_Thuong_Trang_Thai_Loai> ThanNuTrangThai_BatThuong;

		// Token: 0x04000766 RID: 1894
		public Dictionary<int, X_Thoi_Gian_Duoc_Pham_Loai> TimeMedicine;

		// Token: 0x04000767 RID: 1895
		public bool NoKhi;

		// Token: 0x04000768 RID: 1896
		public List<X_Cong_Kich_Loai> AttackList;

		// Token: 0x04000769 RID: 1897
		public List<int> NgocLienHoan;

		// Token: 0x0400076A RID: 1898
		public List<X_Vo_Cong_Loai> NewMartialArtsCombos;

		// Token: 0x0400076B RID: 1899
		public SortedDictionary<int, X_Thang_Thien_Khi_Cong_Loai> ThangThienKhiCong;

		// Token: 0x0400076C RID: 1900
		public X_Nguoi_Cua_Hang_Loai CuaHangCaNhan;

		// Token: 0x0400076D RID: 1901
		public int MartialArtsComboCounter;

		// Token: 0x0400076E RID: 1902
		public int EquipmentDataVersion;

		// Token: 0x0400076F RID: 1903
		public int ComprehensiveWarehouseEquipmentDataVersion;

		// Token: 0x04000770 RID: 1904
		public X_Vat_Pham_Loai[] PersonalStoreOnline;

		// Token: 0x04000771 RID: 1905
		public X_Vat_Pham_Loai[] PersonalWarehouse;

		// Token: 0x04000772 RID: 1906
		public X_Vat_Pham_Loai[] PublicWarehouse;

		// Token: 0x04000773 RID: 1907
		public X_Vat_Pham_Loai[] Item_In_Bag;

		// Token: 0x04000774 RID: 1908
		public Dictionary<long, int> Item_In_Bag_CheckGD = new Dictionary<long, int>();

		// Token: 0x04000775 RID: 1909
		public X_Vat_Pham_Loai[] AoChang_HanhLy;

		// Token: 0x04000776 RID: 1910
		public X_Vat_Pham_Loai[] Item_Wear;

		// Token: 0x04000777 RID: 1911
		public X_Vat_Pham_Loai[] ThietBiPhuTro;

		// Token: 0x04000778 RID: 1912
		public X_Vat_Pham_Loai[] ThietBiTab3;

		// Token: 0x04000779 RID: 1913
		public X_Vat_Pham_Loai[] Item_NTC;

		// Token: 0x0400077A RID: 1914
		public X_Khi_Cong_Loai[] KhiCong;

		// Token: 0x0400077B RID: 1915
		public X_Nhiem_Vu_Vat_Pham_Loai[] NhiemVu_VatPham;

		// Token: 0x0400077C RID: 1916
		public Dictionary<int, X_Nhiem_Vu_Loai> NhiemVu;

		// Token: 0x0400077D RID: 1917
		public Dictionary<int, int> DaHoanThanh_NhiemVu;

		// Token: 0x0400077E RID: 1918
		public X_Su_Do_Loai MasterData;

		// Token: 0x0400077F RID: 1919
		public X_Su_Do_Loai[] ApprenticeData;

		// Token: 0x04000780 RID: 1920
		public double CurrentMovingDistance;

		// Token: 0x04000781 RID: 1921
		public double PersonDistanceCalculation;

		// Token: 0x04000782 RID: 1922
		public bool TriggerKillingStarYiqiTiger;

		// Token: 0x04000783 RID: 1923
		public bool TriggerKillingStarLoyaltyKill;

		// Token: 0x04000784 RID: 1924
		public float destX;

		// Token: 0x04000785 RID: 1925
		public float destY;

		// Token: 0x04000786 RID: 1926
		public float destZ;

		// Token: 0x04000787 RID: 1927
		public float fromX;

		// Token: 0x04000788 RID: 1928
		public float fromY;

		// Token: 0x04000789 RID: 1929
		public float fromZ;

		// Token: 0x0400078A RID: 1930
		public float reach;

		// Token: 0x0400078B RID: 1931
		public X_Giao_Dich_Loai GiaoDich;

		// Token: 0x0400078C RID: 1932
		public int GMMode;

		// Token: 0x0400078D RID: 1933
		public int TeamID;

		// Token: 0x0400078E RID: 1934
		public int TeamingStage;

		// Token: 0x0400078F RID: 1935
		public int StealthMode;

		// Token: 0x04000790 RID: 1936
		public double NINJA_LienTieuDaiDa_SoLuong;

		// Token: 0x04000791 RID: 1937
		public double HanBaoQuan_ThienMaCuongHuyet_LucCongKich;

		// Token: 0x04000792 RID: 1938
		public int HanBaoQuan_ThienMaCuongHuyet_XSoLan;

		// Token: 0x04000793 RID: 1939
		public byte[] PersonalMedicine;

		// Token: 0x04000794 RID: 1940
		private string _List_Pill_Hour;

		// Token: 0x04000795 RID: 1941
		public byte[] AdditionalStatusItemsNew;

		// Token: 0x04000796 RID: 1942
		public double ExplosiveState;

		// Token: 0x04000797 RID: 1943
		public int TrangThai_AnThan_id;

		// Token: 0x04000798 RID: 1944
		public int CloseUp;

		// Token: 0x04000799 RID: 1945
		public int SafeMode;

		// Token: 0x0400079A RID: 1946
		public int ThangThienLichLuyen_TangKinhNghiemNhanDuoc_HienTai;

		// Token: 0x0400079B RID: 1947
		public int ThangThienLichLuyen_KinhNghiem;

		// Token: 0x0400079C RID: 1948
		public int ThangThienVoCong_DiemSo;

		// Token: 0x0400079D RID: 1949
		public int ThanNuVoCongDiemSo;

		// Token: 0x0400079E RID: 1950
		public bool ChayTron;

		// Token: 0x0400079F RID: 1951
		public int RemainingTimeOfTrainingMap;

		// Token: 0x040007A0 RID: 1952
		public int ActivityMapRemainingTime;

		// Token: 0x040007A1 RID: 1953
		public int ThienDiaDongThoNhungLanNeTranh;

		// Token: 0x040007A2 RID: 1954
		public int ThienDiaDongThoNeTranhTichLuyDame;

		// Token: 0x040007A3 RID: 1955
		public DateTime FBtime;

		// Token: 0x040007A4 RID: 1956
		public DateTime PKhmtime;

		// Token: 0x040007A5 RID: 1957
		public DateTime SThmtime;

		// Token: 0x040007A6 RID: 1958
		public DateTime XThmtime;

		// Token: 0x040007A7 RID: 1959
		public DateTime CWhmtime;

		// Token: 0x040007A8 RID: 1960
		public DateTime TMJCtime;

		// Token: 0x040007A9 RID: 1961
		public DateTime Time_OnlineNhanCash;

		// Token: 0x040007AA RID: 1962
		public int MatDi_VoHuan;

		// Token: 0x040007AB RID: 1963
		public int TrangBiThemVao_PhongNgu_ToiCuongHongDiem;

		// Token: 0x040007AC RID: 1964
		public int TrangBiThemVao_CongKich_ToiCuongPhacDiem;

		// Token: 0x040007AD RID: 1965
		public int TrangBiThemVao_DoiQuai_CongKich;

		// Token: 0x040007AE RID: 1966
		public int TrangBiThemVao_DoiQuai_PhongNgu;

		// Token: 0x040007AF RID: 1967
		public int HeavenPet_ThemVao_CongLucVoCong;

		// Token: 0x040007B0 RID: 1968
		public int HeavenPet_ThemVao_UyLucPhongThu;

		// Token: 0x040007B1 RID: 1969
		public int DuocPham_ThemVao_DoiQuai_CongKich;

		// Token: 0x040007B2 RID: 1970
		public int DuocPham_ThemVao_DoiQuai_PhongNgu;

		// Token: 0x040007B3 RID: 1971
		public int FLD_DuocPham_ThemVao_KhiCong;

		// Token: 0x040007B4 RID: 1972
		public int NhanVoHuan_MoiNgay;

		// Token: 0x040007B5 RID: 1973
		public int VoHoang_ThongTe;

		// Token: 0x040007B6 RID: 1974
		public int QuyenSu_KiemSoat_ComBo;

		// Token: 0x040007B7 RID: 1975
		public int QuyenSu_Finish_ComBo;

		// Token: 0x040007B8 RID: 1976
		public int Khoa_ChatTyLeCaCuocNhanVat;

		// Token: 0x040007B9 RID: 1977
		public bool NhanVatKhoa_Chat;

		// Token: 0x040007BA RID: 1978
		public float AttackX;

		// Token: 0x040007BB RID: 1979
		public float AttackY;

		// Token: 0x040007BC RID: 1980
		public int NumberOfAttacks;

		// Token: 0x040007BD RID: 1981
		public float lastX;

		// Token: 0x040007BE RID: 1982
		public float lastY;

		// Token: 0x040007BF RID: 1983
		public int lastMAP;

		// Token: 0x040007C0 RID: 1984
		public bool Poisoning;

		// Token: 0x040007C1 RID: 1985
		public bool PhaiChangMangTheoAoChang_HanhLy;

		// Token: 0x040007C2 RID: 1986
		public int GiaiTruQuanHe_Countdown;

		// Token: 0x040007C3 RID: 1987
		public int WhetherMarried;

		// Token: 0x040007C4 RID: 1988
		public int AnToan_MatMa_ThaoTacID;

		// Token: 0x040007C5 RID: 1989
		public bool WhetherTheSecurityCodeIsVerified;

		// Token: 0x040007C6 RID: 1990
		public int GiaoDichNhanVat_ID;

		// Token: 0x040007C7 RID: 1991
		public int GiaoDichThaoTacD;

		// Token: 0x040007C8 RID: 1992
		public bool TriggerMapMovementEvent;

		// Token: 0x040007C9 RID: 1993
		public bool PhatDong_LoanPhuongHoaMinh;

		// Token: 0x040007CA RID: 1994
		public int TriggerAttributePromotion;

		// Token: 0x040007CB RID: 1995
		public bool PhatDong_LuuTinhManThien;

		// Token: 0x040007CC RID: 1996
		public bool VanDocBatXam;

		// Token: 0x040007CD RID: 1997
		public bool CoupleInTeam;

		// Token: 0x040007CE RID: 1998
		public int RoseTitlePoints;

		// Token: 0x040007CF RID: 1999
		public int WalkingStatus_id1;

		// Token: 0x040007D0 RID: 2000
		public int MartialTitleType;

		// Token: 0x040007D1 RID: 2001
		public int TitleRanking;

		// Token: 0x040007D2 RID: 2002
		public string _CharacterPartitionID;

		// Token: 0x040007D3 RID: 2003
		private int int_0;

		// Token: 0x040007D4 RID: 2004
		public int _VoChong_VoCong_LucCongKich_MP;

		// Token: 0x040007D5 RID: 2005
		public int _CharacterPacketID;

		// Token: 0x040007D6 RID: 2006
		private string string_7;

		// Token: 0x040007D7 RID: 2007
		private int int_1;

		// Token: 0x040007D8 RID: 2008
		private int int_2;

		// Token: 0x040007D9 RID: 2009
		private int int_3;

		// Token: 0x040007DA RID: 2010
		private string string_8;

		// Token: 0x040007DB RID: 2011
		private int int_4;

		// Token: 0x040007DC RID: 2012
		private int int_5;

		// Token: 0x040007DD RID: 2013
		private int int_6;

		// Token: 0x040007DE RID: 2014
		private int int_7;

		// Token: 0x040007DF RID: 2015
		private int int_8;

		// Token: 0x040007E0 RID: 2016
		private bool bool_1;

		// Token: 0x040007E1 RID: 2017
		private int int_9;

		// Token: 0x040007E2 RID: 2018
		private int int_10;

		// Token: 0x040007E3 RID: 2019
		private int int_11;

		// Token: 0x040007E4 RID: 2020
		private int int_12;

		// Token: 0x040007E5 RID: 2021
		private int int_13;

		// Token: 0x040007E6 RID: 2022
		private int int_14;

		// Token: 0x040007E7 RID: 2023
		private DateTime _Gang_TimeJoin;

		// Token: 0x040007E8 RID: 2024
		private byte[] _HuyHieuBang;

		// Token: 0x040007E9 RID: 2025
		private int int_15;

		// Token: 0x040007EA RID: 2026
		private string _GangSupportString;

		// Token: 0x040007EB RID: 2027
		private int int_16;

		// Token: 0x040007EC RID: 2028
		private long long_0;

		// Token: 0x040007ED RID: 2029
		private long long_1;

		// Token: 0x040007EE RID: 2030
		private long long_2;

		// Token: 0x040007EF RID: 2031
		private long _FLD_MoneyX;

		// Token: 0x040007F0 RID: 2032
		private int int_17;

		// Token: 0x040007F1 RID: 2033
		private int int_18;

		// Token: 0x040007F2 RID: 2034
		private int int_19;

		// Token: 0x040007F3 RID: 2035
		private int int_20;

		// Token: 0x040007F4 RID: 2036
		private int int_21;

		// Token: 0x040007F5 RID: 2037
		private int int_22;

		// Token: 0x040007F6 RID: 2038
		private int int_23;

		// Token: 0x040007F7 RID: 2039
		private int int_24;

		// Token: 0x040007F8 RID: 2040
		private int int_25;

		// Token: 0x040007F9 RID: 2041
		private int int_26;

		// Token: 0x040007FA RID: 2042
		private int int_27;

		// Token: 0x040007FB RID: 2043
		private int int_28;

		// Token: 0x040007FC RID: 2044
		private int int_29;

		// Token: 0x040007FD RID: 2045
		private int int_30;

		// Token: 0x040007FE RID: 2046
		private int int_31;

		// Token: 0x040007FF RID: 2047
		private int int_32;

		// Token: 0x04000800 RID: 2048
		private int int_33;

		// Token: 0x04000801 RID: 2049
		private int int_34;

		// Token: 0x04000802 RID: 2050
		private int int_35;

		// Token: 0x04000803 RID: 2051
		private int int_36;

		// Token: 0x04000804 RID: 2052
		private int int_37;

		// Token: 0x04000805 RID: 2053
		private int int_38;

		// Token: 0x04000806 RID: 2054
		private int int_39;

		// Token: 0x04000807 RID: 2055
		private int int_40;

		// Token: 0x04000808 RID: 2056
		private int int_41;

		// Token: 0x04000809 RID: 2057
		private int int_42;

		// Token: 0x0400080A RID: 2058
		private int int_43;

		// Token: 0x0400080B RID: 2059
		private int int_44;

		// Token: 0x0400080C RID: 2060
		private int _NhanVatThienVaAc;

		// Token: 0x0400080D RID: 2061
		private int _NhanVatToiAc_CapDo;

		// Token: 0x0400080E RID: 2062
		private double _NhanVat_ToiAc_GiamDropExp;

		// Token: 0x0400080F RID: 2063
		private double _NhanVat_ToiAc_GiamDropGold;

		// Token: 0x04000810 RID: 2064
		private double _NhanVat_ToiAc_GiamSellGold;

		// Token: 0x04000811 RID: 2065
		private int _NhanVat_ToiAc_CamNoiChuyenVoiNPC;

		// Token: 0x04000812 RID: 2066
		private int _NhanVat_ToiAc_CamVaoKenhNonePK;

		// Token: 0x04000813 RID: 2067
		private int _NhanVat_ToiAc_TruyNaToanServer;

		// Token: 0x04000814 RID: 2068
		private int _NhanVat_ToiAc_CamBatPK;

		// Token: 0x04000815 RID: 2069
		private int int_46;

		// Token: 0x04000816 RID: 2070
		private int int_47;

		// Token: 0x04000817 RID: 2071
		public X_Character_Template_Class NewCharacterTemplate;

		// Token: 0x04000818 RID: 2072
		private byte[] _CharacterNameTemplate;

		// Token: 0x04000819 RID: 2073
		private int int_48;

		// Token: 0x0400081A RID: 2074
		private float float_0;

		// Token: 0x0400081B RID: 2075
		private float float_1;

		// Token: 0x0400081C RID: 2076
		private float float_2;

		// Token: 0x0400081D RID: 2077
		private int int_49;

		// Token: 0x0400081E RID: 2078
		private int int_50;

		// Token: 0x0400081F RID: 2079
		private int int_51;

		// Token: 0x04000820 RID: 2080
		private int int_52;

		// Token: 0x04000821 RID: 2081
		private long long_3;

		// Token: 0x04000822 RID: 2082
		private long long_4;

		// Token: 0x04000823 RID: 2083
		private int int_53;

		// Token: 0x04000824 RID: 2084
		private int _FLD_GIFTPOINT;

		// Token: 0x04000825 RID: 2085
		private int int_54;

		// Token: 0x04000826 RID: 2086
		private int int_55;

		// Token: 0x04000827 RID: 2087
		public ThreadSafeDictionary<int, X_Cong_Huu_Duoc_Pham_Loai> PublicDrugs;

		// Token: 0x04000828 RID: 2088
		public ThreadSafeDictionary<int, X_Xung_Hao_Duoc_Pham_Loai> TitleDrug;

		// Token: 0x04000829 RID: 2089
		private int int_56;

		// Token: 0x0400082A RID: 2090
		private int int_57;

		// Token: 0x0400082B RID: 2091
		private DateTime dateTime_0;

		// Token: 0x0400082C RID: 2092
		private int int_58;

		// Token: 0x0400082D RID: 2093
		private int int_59;

		// Token: 0x0400082E RID: 2094
		private int int_60;

		// Token: 0x0400082F RID: 2095
		private int int_61;

		// Token: 0x04000830 RID: 2096
		private string string_9;

		// Token: 0x04000831 RID: 2097
		private int int_62;

		// Token: 0x04000832 RID: 2098
		private DateTime dateTime_1;

		// Token: 0x04000833 RID: 2099
		public int TrungCapPhuHon_PhucCuu;

		// Token: 0x04000834 RID: 2100
		public int TrungCapPhuHon_HapHon;

		// Token: 0x04000835 RID: 2101
		public int TrungCapPhuHon_KyDuyen;

		// Token: 0x04000836 RID: 2102
		public int TrungCapPhuHon_PhanNo;

		// Token: 0x04000837 RID: 2103
		public int TrungCapPhuHon_DiTinh;

		// Token: 0x04000838 RID: 2104
		public int TrungCapPhuHon_HoThe;

		// Token: 0x04000839 RID: 2105
		public int TrungCapPhuHon_HonNguyen;

		// Token: 0x0400083A RID: 2106
		public int _FLD_HonorID;

		// Token: 0x0400083B RID: 2107
		public int _VoLamHonorID_;

		// Token: 0x0400083C RID: 2108
		public bool _PlayerTuVong;

		// Token: 0x0400083D RID: 2109
		private int int_63;

		// Token: 0x0400083E RID: 2110
		private bool bool_2;

		// Token: 0x0400083F RID: 2111
		private bool bool_3;

		// Token: 0x04000840 RID: 2112
		private int int_64;

		// Token: 0x04000841 RID: 2113
		private string string_10;

		// Token: 0x04000842 RID: 2114
		private double double_173;

		// Token: 0x04000843 RID: 2115
		private double double_174;

		// Token: 0x04000844 RID: 2116
		private double double_175;

		// Token: 0x04000845 RID: 2117
		private double double_176;

		// Token: 0x04000846 RID: 2118
		private double double_177;

		// Token: 0x04000847 RID: 2119
		private double double_178;

		// Token: 0x04000848 RID: 2120
		private int int_65;

		// Token: 0x04000849 RID: 2121
		private int int_66;

		// Token: 0x0400084A RID: 2122
		private int int_67;

		// Token: 0x0400084B RID: 2123
		private int int_68;

		// Token: 0x0400084C RID: 2124
		private int int_69;

		// Token: 0x0400084D RID: 2125
		private double double_179;

		// Token: 0x0400084E RID: 2126
		private int int_70;

		// Token: 0x0400084F RID: 2127
		private int int_71;

		// Token: 0x04000850 RID: 2128
		private int int_72;

		// Token: 0x04000851 RID: 2129
		private int int_73;

		// Token: 0x04000852 RID: 2130
		private DateTime dateTime_2;

		// Token: 0x04000853 RID: 2131
		private double double_180;

		// Token: 0x04000854 RID: 2132
		private int int_74;

		// Token: 0x04000855 RID: 2133
		private int int_75;

		// Token: 0x04000856 RID: 2134
		private int int_76;

		// Token: 0x04000857 RID: 2135
		private int int_77;

		// Token: 0x04000858 RID: 2136
		private double double_181;

		// Token: 0x04000859 RID: 2137
		private double double_182;

		// Token: 0x0400085A RID: 2138
		private double double_183;

		// Token: 0x0400085B RID: 2139
		private double double_184;

		// Token: 0x0400085C RID: 2140
		private int int_78;

		// Token: 0x0400085D RID: 2141
		private int int_79;

		// Token: 0x0400085E RID: 2142
		private int int_80;

		// Token: 0x0400085F RID: 2143
		private int int_81;

		// Token: 0x04000860 RID: 2144
		private int int_82;

		// Token: 0x04000861 RID: 2145
		private double double_185;

		// Token: 0x04000862 RID: 2146
		private double double_186;

		// Token: 0x04000863 RID: 2147
		private double double_187;

		// Token: 0x04000864 RID: 2148
		private double double_188;

		// Token: 0x04000865 RID: 2149
		private int int_83;

		// Token: 0x04000866 RID: 2150
		private int int_84;

		// Token: 0x04000867 RID: 2151
		private int int_85;

		// Token: 0x04000868 RID: 2152
		private int int_86;

		// Token: 0x04000869 RID: 2153
		private int int_87;

		// Token: 0x0400086A RID: 2154
		private int int_88;

		// Token: 0x0400086B RID: 2155
		private double double_189;

		// Token: 0x0400086C RID: 2156
		private double double_190;

		// Token: 0x0400086D RID: 2157
		private double double_191;

		// Token: 0x0400086E RID: 2158
		private double double_192;

		// Token: 0x0400086F RID: 2159
		private double double_193;

		// Token: 0x04000870 RID: 2160
		private double double_194;

		// Token: 0x04000871 RID: 2161
		private double double_195;

		// Token: 0x04000872 RID: 2162
		private double double_196;

		// Token: 0x04000873 RID: 2163
		private double double_197;

		// Token: 0x04000874 RID: 2164
		private double double_198;

		// Token: 0x04000875 RID: 2165
		private double _FLD_TrangBi_CongKich_TyLePhanTram;

		// Token: 0x04000876 RID: 2166
		private double _FLD_TrangBi_PhongNgu_TyLePhanTram;

		// Token: 0x04000877 RID: 2167
		private int int_89;

		// Token: 0x04000878 RID: 2168
		private double _FLD_ItemOptions_ThemVao_PercentATK;

		// Token: 0x04000879 RID: 2169
		private int int_90;

		// Token: 0x0400087A RID: 2170
		private double _FLD_ItemOptions_ThemVao_PercentDF;

		// Token: 0x0400087B RID: 2171
		private int int_91;

		// Token: 0x0400087C RID: 2172
		private int int_92;

		// Token: 0x0400087D RID: 2173
		private int int_93;

		// Token: 0x0400087E RID: 2174
		private int int_94;

		// Token: 0x0400087F RID: 2175
		private double double_199;

		// Token: 0x04000880 RID: 2176
		private double double_200;

		// Token: 0x04000881 RID: 2177
		private double double_201;

		// Token: 0x04000882 RID: 2178
		private int int_95;

		// Token: 0x04000883 RID: 2179
		private double double_202;

		// Token: 0x04000884 RID: 2180
		private double double_203;

		// Token: 0x04000885 RID: 2181
		private int int_96;

		// Token: 0x04000886 RID: 2182
		private double double_204;

		// Token: 0x04000887 RID: 2183
		private double double_205;

		// Token: 0x04000888 RID: 2184
		private int int_97;

		// Token: 0x04000889 RID: 2185
		private int int_98;

		// Token: 0x0400088A RID: 2186
		private double double_206;

		// Token: 0x0400088B RID: 2187
		private double double_207;

		// Token: 0x0400088C RID: 2188
		private double double_208;

		// Token: 0x0400088D RID: 2189
		private double double_209;

		// Token: 0x0400088E RID: 2190
		private double double_210;

		// Token: 0x0400088F RID: 2191
		private double double_211;

		// Token: 0x04000890 RID: 2192
		private double double_212;

		// Token: 0x04000891 RID: 2193
		private double double_213;

		// Token: 0x04000892 RID: 2194
		private double double_214;

		// Token: 0x04000893 RID: 2195
		private double double_215;

		// Token: 0x04000894 RID: 2196
		private double double_216;

		// Token: 0x04000895 RID: 2197
		private double double_217;

		// Token: 0x04000896 RID: 2198
		private double double_218;

		// Token: 0x04000897 RID: 2199
		private double double_219;

		// Token: 0x04000898 RID: 2200
		private int int_99;

		// Token: 0x04000899 RID: 2201
		private double _FLD_ItemOptions_ThemVao_PercentHP;

		// Token: 0x0400089A RID: 2202
		private int int_100;

		// Token: 0x0400089B RID: 2203
		private int int_101;

		// Token: 0x0400089C RID: 2204
		private double _FLD_ItemOptions_ThemVao_PercentMP;

		// Token: 0x0400089D RID: 2205
		private int int_102;

		// Token: 0x0400089E RID: 2206
		private double double_220;

		// Token: 0x0400089F RID: 2207
		private double double_221;

		// Token: 0x040008A0 RID: 2208
		private double double_222;

		// Token: 0x040008A1 RID: 2209
		private double double_223;

		// Token: 0x040008A2 RID: 2210
		private double double_224;

		// Token: 0x040008A3 RID: 2211
		private double double_225;

		// Token: 0x040008A4 RID: 2212
		private double double_226;

		// Token: 0x040008A5 RID: 2213
		private double double_227;

		// Token: 0x040008A6 RID: 2214
		private double double_228;

		// Token: 0x040008A7 RID: 2215
		private double double_229;

		// Token: 0x040008A8 RID: 2216
		private double double_230;

		// Token: 0x040008A9 RID: 2217
		private double double_231;

		// Token: 0x040008AA RID: 2218
		private double double_232;

		// Token: 0x040008AB RID: 2219
		private double double_233;

		// Token: 0x040008AC RID: 2220
		private double double_234;

		// Token: 0x040008AD RID: 2221
		private double double_235;

		// Token: 0x040008AE RID: 2222
		private double double_236;

		// Token: 0x040008AF RID: 2223
		private double double_237;

		// Token: 0x040008B0 RID: 2224
		private double double_238;

		// Token: 0x040008B1 RID: 2225
		private double double_239;

		// Token: 0x040008B2 RID: 2226
		private double double_240;

		// Token: 0x040008B3 RID: 2227
		private double double_241;

		// Token: 0x040008B4 RID: 2228
		private double double_242;

		// Token: 0x040008B5 RID: 2229
		private double double_243;

		// Token: 0x040008B6 RID: 2230
		private double double_244;

		// Token: 0x040008B7 RID: 2231
		private double double_245;

		// Token: 0x040008B8 RID: 2232
		private double double_246;

		// Token: 0x040008B9 RID: 2233
		private double double_247;

		// Token: 0x040008BA RID: 2234
		private double double_248;

		// Token: 0x040008BB RID: 2235
		private double double_249;

		// Token: 0x040008BC RID: 2236
		private double double_250;

		// Token: 0x040008BD RID: 2237
		private double double_251;

		// Token: 0x040008BE RID: 2238
		private double double_252;

		// Token: 0x040008BF RID: 2239
		private double double_253;

		// Token: 0x040008C0 RID: 2240
		private double double_254;

		// Token: 0x040008C1 RID: 2241
		private double double_255;

		// Token: 0x040008C2 RID: 2242
		private double double_256;

		// Token: 0x040008C3 RID: 2243
		private double double_257;

		// Token: 0x040008C4 RID: 2244
		private double double_258;

		// Token: 0x040008C5 RID: 2245
		private double double_259;

		// Token: 0x040008C6 RID: 2246
		private double double_260;

		// Token: 0x040008C7 RID: 2247
		private double double_261;

		// Token: 0x040008C8 RID: 2248
		private double double_262;

		// Token: 0x040008C9 RID: 2249
		private double double_263;

		// Token: 0x040008CA RID: 2250
		private int int_103;

		// Token: 0x040008CB RID: 2251
		private int int_104;

		// Token: 0x040008CC RID: 2252
		private int int_105;

		// Token: 0x040008CD RID: 2253
		private int int_106;

		// Token: 0x040008CE RID: 2254
		private int int_107;

		// Token: 0x040008CF RID: 2255
		public int VuKhi_LucCongKich;

		// Token: 0x040008D0 RID: 2256
		public double VuKhiTyLePhanTram_CongKichVoCong;

		// Token: 0x040008D1 RID: 2257
		public int YPhuc_LucPhongNgu;

		// Token: 0x040008D2 RID: 2258
		public double YPhuc_LucPhongNguVoCong_TiLePhanTram;

		// Token: 0x040008D3 RID: 2259
		public int FLD_loveDegreeLevel;

		// Token: 0x040008D4 RID: 2260
		public int _BangPhai_DoCongHien;

		// Token: 0x040008D5 RID: 2261
		private int int_108;

		// Token: 0x040008D6 RID: 2262
		public string _FLD_CoupleRing;

		// Token: 0x040008D7 RID: 2263
		public double _FLD_DuocPham_GiamBotCongKich;

		// Token: 0x040008D8 RID: 2264
		public double _FLD_DuocPham_GiamBotPhongNgu;

		// Token: 0x040008D9 RID: 2265
		public int _addHPForTheTitleOfRose;

		// Token: 0x040008DA RID: 2266
		public int _roseTitleAdditionalDefense;

		// Token: 0x040008DB RID: 2267
		public int _additionalAttackOnTheTitleOfRose;

		// Token: 0x040008DC RID: 2268
		public int _addedHPToTheTitleOfMartialArt;

		// Token: 0x040008DD RID: 2269
		public int _theTitleOfMartialArtAddsDefense;

		// Token: 0x040008DE RID: 2270
		public int _additionalAttackOnTheTitleOfSect;

		// Token: 0x040008DF RID: 2271
		public int _addHpToTitle;

		// Token: 0x040008E0 RID: 2272
		public int _titleAdditionalDefense;

		// Token: 0x040008E1 RID: 2273
		public int _titleAdditionalAttack;

		// Token: 0x040008E2 RID: 2274
		public int _characterAdditionalCombatPower;

		// Token: 0x040008E3 RID: 2275
		public int _charactersAddMartialArtsPower;

		// Token: 0x040008E4 RID: 2276
		public double _FLD_ThemVaoAiHongPhienDa_GioiHanHPCaoNhat;

		// Token: 0x040008E5 RID: 2277
		public int _FLD_CongKichThapNhat;

		// Token: 0x040008E6 RID: 2278
		public string NguoiChoi_ThuocTinh_VuKhi = "";

		// Token: 0x040008E7 RID: 2279
		public double TyLeXuatHien_HieuUngBatLoi = 0.0;

		// Token: 0x040008E8 RID: 2280
		public string NguoiChoi_ThuocTinh_TrangBi = "";

		// Token: 0x040008E9 RID: 2281
		public double TyLeGiamBot_HieuUngBatLoi = 0.0;

		// Token: 0x040008EA RID: 2282
		public string NguoiChoi_TTTuLinh_VuKhi = "";

		// Token: 0x040008EB RID: 2283
		public string NguoiChoi_TTTuLinh_TrangBi = "";

		// Token: 0x040008EC RID: 2284
		public int NguoiChoi_TTTuLinh_VuKhi_CapDo = 0;

		// Token: 0x040008ED RID: 2285
		public int NguoiChoi_TTTuLinh_TrangBi_CapDo = 0;

		// Token: 0x040008EE RID: 2286
		public double _FLD_NhanVat_ThemVao_LucPhongNguVoCong;

		// Token: 0x040008EF RID: 2287
		public double _FLD_ThanThu_ThemVao_PhanTramKinhNghiem;

		// Token: 0x040008F0 RID: 2288
		public double _FLD_ThanThu_ThemVao_PhanTramTraiNghiem;

		// Token: 0x040008F1 RID: 2289
		public int _FLD_TrangBi_ThemVao_VoCongTrungDich;

		// Token: 0x040008F2 RID: 2290
		public int _FLD_TrangBi_ThemVao_VoCongNeTranh;

		// Token: 0x040008F3 RID: 2291
		public int _GiamMienDoiPhuongTonThuong;

		// Token: 0x040008F4 RID: 2292
		public int _FLD_TrangBi_GiaTang_DiThuongTrangThai;

		// Token: 0x040008F5 RID: 2293
		public int _FLD_TrangBi_GiaTangDoiPhuong_DiThuong;

		// Token: 0x040008F6 RID: 2294
		public int _FLD_ThanNu_ThemVao_CongKich;

		// Token: 0x040008F7 RID: 2295
		public int _FLD_ThanNu_ThemVao_PhongNgu;

		// Token: 0x040008F8 RID: 2296
		public int _ToiCuongHongDiem_ThemVao_PhongNgu;

		// Token: 0x040008F9 RID: 2297
		public int _ToiCuongPhacDiem_ThemVao_CongKich;

		// Token: 0x040008FA RID: 2298
		public double _CamSu_Debuff_TruGiap;

		// Token: 0x040008FB RID: 2299
		public double _CamSu_Debuff_TruDamage;

		// Token: 0x040008FC RID: 2300
		public double _Ninja_Debuff_TruGiap;

		// Token: 0x040008FD RID: 2301
		public double _KhiCong_ThemVao_PhongThu_QuaiVat;

		// Token: 0x040008FE RID: 2302
		public double _KhiCong_ThemVao_TanCong_QuaiVat;

		// Token: 0x040008FF RID: 2303
		public double ThamSo_ThanNu_GiamDiKhiCong = 0.0;

		// Token: 0x04000900 RID: 2304
		public int ThanNu_DiemVuongBao_SatThuong;

		// Token: 0x04000901 RID: 2305
		public int _Player_Reborn;

		// Token: 0x04000902 RID: 2306
		public double _NhanVat_TrungSinh_ThemVao_HP;

		// Token: 0x04000903 RID: 2307
		public double _NhanVat_TrungSinh_ThemVao_AT;

		// Token: 0x04000904 RID: 2308
		public double _NhanVat_TrungSinh_ThemVao_DF;

		// Token: 0x04000905 RID: 2309
		public double _GuildLevel_Bonus_Attack;

		// Token: 0x04000906 RID: 2310
		public double _GuildLevel_Bonus_Defense;

		// Token: 0x04000907 RID: 2311
		public double _GuildLevel_Bonus_PerAtk;

		// Token: 0x04000908 RID: 2312
		public double _GuildLevel_Bonus_PerDF;

		// Token: 0x04000909 RID: 2313
		public double _GuildLevel_Bonus_HP;

		// Token: 0x0400090A RID: 2314
		public double _GuildLevel_Bonus_PerHP;

		// Token: 0x0400090B RID: 2315
		public double _GuildLevel_Bonus_MP;

		// Token: 0x0400090C RID: 2316
		public double _GuildLevel_Bonus_PerMP;

		// Token: 0x0400090D RID: 2317
		public double _GuildLevel_Bonus_PerSkillATK;

		// Token: 0x0400090E RID: 2318
		public double _GuildLevel_Bonus_DefSkill;

		// Token: 0x0400090F RID: 2319
		public double _GuildLevel_Bonus_Abilities;

		// Token: 0x04000910 RID: 2320
		public double _GuildLevel_Bonus_PerEXP;

		// Token: 0x04000911 RID: 2321
		public double _GuildLevel_Bonus_PerDropGold;

		// Token: 0x04000912 RID: 2322
		public double _GuildLevel_Bonus_PerDrop;

		// Token: 0x04000913 RID: 2323
		public double _GuildLevel_Bonus_Lucky;

		// Token: 0x04000914 RID: 2324
		private string _FLD_Check_TrangBiGroup;

		// Token: 0x04000915 RID: 2325
		private double _FLD_VatPham_ThemVao_GiamNeTranh_DoiThu;

		// Token: 0x04000916 RID: 2326
		public string _FLD_Check_GiftCode;

		// Token: 0x04000917 RID: 2327
		public int _FLD_Member_VIP;

		// Token: 0x04000918 RID: 2328
		public int _FLD_VIP_Point;

		// Token: 0x04000919 RID: 2329
		public string UserMac = "";

		// Token: 0x0400091A RID: 2330
		private string _FLD_ActionInDay;

		// Token: 0x0400091B RID: 2331
		private string _FLD_ActionInWeek;

		// Token: 0x0400091C RID: 2332
		private string _FLD_CheckInCode;

		// Token: 0x0400091D RID: 2333
		private int _FLD_BuyEventShop;

		// Token: 0x0400091E RID: 2334
		private DateTime _FLD_BuyEventShopTime;

		// Token: 0x0400091F RID: 2335
		public DateTime Check_Time_Online_BanThuong = DateTime.Now;

		// Token: 0x04000920 RID: 2336
		private double _ThemVao_KinhNghiem_TanThu = 0.0;

		// Token: 0x04000921 RID: 2337
		public double ThuocTinhHoa_GiamDiPhanTramHP = 0.0;

		// Token: 0x04000922 RID: 2338
		public double ThuocTinhNgoai_GiamDiPhanTramATK = 0.0;

		// Token: 0x04000923 RID: 2339
		public string Player_DungHopBiTich_BiTichString = "";

		// Token: 0x04000924 RID: 2340
		public string Player_DungHopBiTich_DaNguyenLieuString = "";

		// Token: 0x04000925 RID: 2341
		private int _FLD_Player_ThienPhu;

		// Token: 0x04000926 RID: 2342
		private int _FLD_TP_CongLuc_LV;

		// Token: 0x04000927 RID: 2343
		private int _FLD_TP_PhongThu_LV;

		// Token: 0x04000928 RID: 2344
		private int _FLD_TP_CLVC_LV;

		// Token: 0x04000929 RID: 2345
		private int _FLD_TP_ULPT_LV;

		// Token: 0x0400092A RID: 2346
		private int _FLD_TP_NeTranh_LV;

		// Token: 0x0400092B RID: 2347
		private int _FLD_TP_ChinhXac_LV;

		// Token: 0x0400092C RID: 2348
		private int _FLD_TP_SinhMenh_LV;

		// Token: 0x0400092D RID: 2349
		private int _FLD_TP_NoiCong_LV;

		// Token: 0x0400092E RID: 2350
		private double _NhanVat_ThemVao_ThienPhu_CongLuc;

		// Token: 0x0400092F RID: 2351
		private double _NhanVat_ThemVao_ThienPhu_PhongThu;

		// Token: 0x04000930 RID: 2352
		private double _NhanVat_ThemVao_ThienPhu_CLVC;

		// Token: 0x04000931 RID: 2353
		private double _NhanVat_ThemVao_ThienPhu_ULPT;

		// Token: 0x04000932 RID: 2354
		private double _NhanVat_ThemVao_ThienPhu_SinhMenh;

		// Token: 0x04000933 RID: 2355
		private double _NhanVat_ThemVao_ThienPhu_NoiCong;

		// Token: 0x04000934 RID: 2356
		private double _NhanVat_ThemVao_ThienPhu_NeTranh;

		// Token: 0x04000935 RID: 2357
		private double _NhanVat_ThemVao_ThienPhu_ChinhXac;

		// Token: 0x04000936 RID: 2358
		public int StartAuto = 0;

		// Token: 0x04000937 RID: 2359
		public int ChongLagQuai = 0;

		// Token: 0x04000938 RID: 2360
		public int Wait_Trade = 0;

		// Token: 0x04000939 RID: 2361
		public int OnOffChatAll = 1;

		// Token: 0x0400093A RID: 2362
		public int HieuUngSauLung = 0;

		// Token: 0x0400093B RID: 2363
		public int ThoiGian_ThanhXaXuatDong = 3000;

		// Token: 0x0400093C RID: 2364
		public int ThoiGian_HongNguyetCuongPhong = 5000;

		// Token: 0x0400093D RID: 2365
		public int ThoiGian_ManNguyetCuongPhong = 3000;

		// Token: 0x0400093E RID: 2366
		public int ThoiGian_LietNhatViemViem = 3000;

		// Token: 0x0400093F RID: 2367
		public int ThoiGian_TruongHongQuanThien = 3000;

		// Token: 0x04000940 RID: 2368
		public int ThoiGian_HongMinhBienDa = 10000;

		// Token: 0x04000941 RID: 2369
		public int ThoiGian_DienQuangThachHoa = 3000;

		// Token: 0x04000942 RID: 2370
		public int ThoiGian_HuyenToChanMach = 3000;

		// Token: 0x04000943 RID: 2371
		public double UyLucBaVuongQuyDienGiap_GiamSatThuong = 0.0;

		// Token: 0x04000944 RID: 2372
		public bool Check_ThanhVanHoiPhong_HBQ = false;

		// Token: 0x04000945 RID: 2373
		public double CamSu_KCTT1_TangThemSatThuong_KichLucCongThanh = 0.0;

		// Token: 0x04000946 RID: 2374
		public double CamSu_KCTT2_TangXacSuat_SatThanAmCong = 0.0;

		// Token: 0x04000947 RID: 2375
		public bool Check_SatTinhCuongPhat = false;

		// Token: 0x04000948 RID: 2376
		public double ThanNu_KCTT3_ThemVao_ULPT = 0.0;

		// Token: 0x04000949 RID: 2377
		public int Check_GiaoDich_FullTui = 0;

		// Token: 0x0400094A RID: 2378
		public int Check_GiaoDich_TuVong = 0;

		// Token: 0x0400094B RID: 2379
		public DateTime Check_AFK_TLC = DateTime.Now;

		// Token: 0x0400094C RID: 2380
		public DateTime Check_ThoiGian_GiamDiemToiAc = DateTime.Now;

		// Token: 0x0400094D RID: 2381
		public static int Target_ID;

		// Token: 0x0400094E RID: 2382
		private int _WorldBoss_Point;

		// Token: 0x0400094F RID: 2383
		public double Bonus_SuDo_HP = 0.0;

		// Token: 0x04000950 RID: 2384
		public double Bonus_SuDo_MP = 0.0;

		// Token: 0x04000951 RID: 2385
		public double Bonus_SuDo_AtkPercent = 0.0;

		// Token: 0x04000952 RID: 2386
		public double Bonus_SuDo_DefPercent = 0.0;

		// Token: 0x04000953 RID: 2387
		public double Bonus_SuDo_AtkSkillPercent = 0.0;

		// Token: 0x04000954 RID: 2388
		public double Bonus_SuDo_DefSkillPercent = 0.0;

		// Token: 0x04000955 RID: 2389
		public double Vip_Bonus_ATK = 0.0;

		// Token: 0x04000956 RID: 2390
		public double Vip_Bonus_DEF = 0.0;

		// Token: 0x04000957 RID: 2391
		public double Vip_Bonus_HP = 0.0;

		// Token: 0x04000958 RID: 2392
		public double Vip_Bonus_MP = 0.0;

		// Token: 0x04000959 RID: 2393
		public double Vip_Bonus_ACCURACY = 0.0;

		// Token: 0x0400095A RID: 2394
		public double Vip_Bonus_EVASION = 0.0;

		// Token: 0x0400095B RID: 2395
		public double Vip_Bonus_SKILLDEF = 0.0;

		// Token: 0x0400095C RID: 2396
		public double Vip_Bonus_SKILLATK = 0.0;

		// Token: 0x0400095D RID: 2397
		public double Vip_Bonus_Abilities = 0.0;

		// Token: 0x0400095E RID: 2398
		public double Vip_Bonus_EXP = 0.0;

		// Token: 0x0400095F RID: 2399
		public double Vip_Bonus_GOLD = 0.0;

		// Token: 0x04000960 RID: 2400
		public double Vip_Bonus_DROP = 0.0;

		// Token: 0x04000961 RID: 2401
		public double Vip_Bonus_LUCKY = 0.0;

		// Token: 0x04000962 RID: 2402
		public double Vip_Bonus_SELLSHOP = 0.0;

		// Token: 0x04000963 RID: 2403
		public double TroCapGuild_GoldDrop = 0.0;

		// Token: 0x04000964 RID: 2404
		public double TroCapGuild_DropExp = 0.0;

		// Token: 0x04000965 RID: 2405
		public double TroCapGuild_DropItem = 0.0;

		// Token: 0x04000966 RID: 2406
		public double TroCapGuild_Lucky = 0.0;

		// Token: 0x04000967 RID: 2407
		public int TroCapGuild_ATK = 0;

		// Token: 0x04000968 RID: 2408
		public int TroCapGuild_DEF = 0;

		// Token: 0x04000969 RID: 2409
		public int TroCapGuild_HP = 0;

		// Token: 0x0400096A RID: 2410
		public int TroCapGuild_Qigong = 0;

		// Token: 0x0400096B RID: 2411
		public int Player_PkPoint = 0;

		// Token: 0x0400096C RID: 2412
		public int Player_SafePoint = 100;

		// Token: 0x0400096D RID: 2413
		public int Player_ThemVoHuan_MoiNgay = 0;

		// Token: 0x0400096E RID: 2414
		public int Player_GiamVoHuan_MoiNgay = 100;

		// Token: 0x0400096F RID: 2415
		public int Player_BuffTheLucChien_Type = 0;

		// Token: 0x04000970 RID: 2416
		public double Player_BuffTheLucChien_ATK = 0.0;

		// Token: 0x04000971 RID: 2417
		public double Player_BuffTheLucChien_DEF = 0.0;

		// Token: 0x04000972 RID: 2418
		public double Player_BuffTheLucChien_HP = 0.0;

		// Token: 0x04000973 RID: 2419
		private int _Player_NhiemVuDaTau_Level;

		// Token: 0x04000974 RID: 2420
		private int _Player_NhiemVuDaTau_ID;

		// Token: 0x04000975 RID: 2421
		public DaTauSettingClass Player_NhiemVuDaTau = null;

		// Token: 0x04000976 RID: 2422
		public int ThanMaDaiChien_PlayerTeam = 0;

		// Token: 0x04000977 RID: 2423
		public string ThanMaDaiChien_NPC_Code = "";

		// Token: 0x04000978 RID: 2424
		public int ThanNuHoTro_TeamID = 0;

		// Token: 0x04000979 RID: 2425
		public string ThanNuHoTro_UserName = "";

		// Token: 0x0400097A RID: 2426
		public int Player_PhongHoThanDien_DiemSo = 0;

		// Token: 0x0400097B RID: 2427
		public string Player_AutoPartyString = "";

		// Token: 0x0400097C RID: 2428
		public long Player_QuyKyGui_Gold = 0L;

		// Token: 0x0400097D RID: 2429
		public int Player_QuyKyGui_Cash = 0;

		// Token: 0x0400097E RID: 2430
		private int _Player_DiemHoangKim;

		// Token: 0x0400097F RID: 2431
		public int Player_Pill_BonusDiemHoangKim = 0;

		// Token: 0x04000980 RID: 2432
		public int Player_VIP_BonusDiemHoangKim = 0;

		// Token: 0x04000981 RID: 2433
		public int Player_VatPham_BonusDiemHoangKim = 0;

		// Token: 0x04000982 RID: 2434
		public DateTime Player_GetDiemHoangKim_Time = DateTime.Now;

		// Token: 0x04000983 RID: 2435
		public int NTC_ViTri;

		// Token: 0x04000984 RID: 2436
		public double BiTich_Bonus_ATKPercent = 0.0;

		// Token: 0x04000985 RID: 2437
		public double BiTich_Bonus_DEFPercent = 0.0;

		// Token: 0x04000986 RID: 2438
		public double BiTich_Bonus_HPPercent = 0.0;

		// Token: 0x04000987 RID: 2439
		public double BiTich_Bonus_MPPercent = 0.0;

		// Token: 0x04000988 RID: 2440
		public double BiTich_Bonus_CLVCPercent = 0.0;

		// Token: 0x04000989 RID: 2441
		public double BiTich_Bonus_ULPTPercent = 0.0;

		// Token: 0x0400098A RID: 2442
		public double BiTich_Bonus_CXPercent = 0.0;

		// Token: 0x0400098B RID: 2443
		public double BiTich_Bonus_NTPercent = 0.0;

		// Token: 0x0400098C RID: 2444
		public double BTKyNang_ManaShield_HieuQua = 0.0;

		// Token: 0x0400098D RID: 2445
		public double BTKyNang_ManaShield_Rate = 0.0;

		// Token: 0x0400098E RID: 2446
		public double BTKyNang_MagicShield_HieuQua = 0.0;

		// Token: 0x0400098F RID: 2447
		public double BTKyNang_MagicShield_Rate = 0.0;

		// Token: 0x04000990 RID: 2448
		public double BTKyNang_ManaBurn_HieuQua = 0.0;

		// Token: 0x04000991 RID: 2449
		public double BTKyNang_ManaBurn_Rate = 0.0;

		// Token: 0x04000992 RID: 2450
		public double BTKyNang_PowerOfMagic_HieuQua = 0.0;

		// Token: 0x04000993 RID: 2451
		public double BTKyNang_PowerOfMagic_Rate = 0.0;

		// Token: 0x04000994 RID: 2452
		public double BTKyNang_HawkEye_HieuQua = 0.0;

		// Token: 0x04000995 RID: 2453
		public double BTKyNang_HawkEye_Rate = 0.0;

		// Token: 0x04000996 RID: 2454
		public double BTKyNang_LifeSteal_HieuQua = 0.0;

		// Token: 0x04000997 RID: 2455
		public double BTKyNang_LifeSteal_Rate = 0.0;

		// Token: 0x04000998 RID: 2456
		public List<int> OffAttack_List_TargetID = new List<int>();

		// Token: 0x04000999 RID: 2457
		public int OffAttack_Active;

		// Token: 0x0400099A RID: 2458
		public int OffAttack_SkillID = 0;

		// Token: 0x0400099B RID: 2459
		public int OffAttack_PickupItem = 0;
	}
}
