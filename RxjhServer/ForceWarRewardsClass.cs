using System;

namespace RxjhServer
{
	// Token: 0x02000056 RID: 86
	public class ForceWarRewardsClass
	{
		// Token: 0x170000FD RID: 253
		// (get) Token: 0x06000494 RID: 1172 RVA: 0x00028850 File Offset: 0x00026A50
		// (set) Token: 0x06000495 RID: 1173 RVA: 0x00003762 File Offset: 0x00001962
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

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x06000496 RID: 1174 RVA: 0x00028868 File Offset: 0x00026A68
		// (set) Token: 0x06000497 RID: 1175 RVA: 0x0000376C File Offset: 0x0000196C
		public string Reward_Name
		{
			get
			{
				return this._Reward_Name;
			}
			set
			{
				this._Reward_Name = value;
			}
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x06000498 RID: 1176 RVA: 0x00028880 File Offset: 0x00026A80
		// (set) Token: 0x06000499 RID: 1177 RVA: 0x00003776 File Offset: 0x00001976
		public int Top
		{
			get
			{
				return this._Top;
			}
			set
			{
				this._Top = value;
			}
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x0600049A RID: 1178 RVA: 0x00028898 File Offset: 0x00026A98
		// (set) Token: 0x0600049B RID: 1179 RVA: 0x00003780 File Offset: 0x00001980
		public int Force
		{
			get
			{
				return this._Force;
			}
			set
			{
				this._Force = value;
			}
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x0600049C RID: 1180 RVA: 0x000288B0 File Offset: 0x00026AB0
		// (set) Token: 0x0600049D RID: 1181 RVA: 0x0000378A File Offset: 0x0000198A
		public int Bonus_VoHuan
		{
			get
			{
				return this._Bonus_VoHuan;
			}
			set
			{
				this._Bonus_VoHuan = value;
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x0600049E RID: 1182 RVA: 0x000288C8 File Offset: 0x00026AC8
		// (set) Token: 0x0600049F RID: 1183 RVA: 0x00003794 File Offset: 0x00001994
		public int Bonus_Gold
		{
			get
			{
				return this._Bonus_Gold;
			}
			set
			{
				this._Bonus_Gold = value;
			}
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x060004A0 RID: 1184 RVA: 0x000288E0 File Offset: 0x00026AE0
		// (set) Token: 0x060004A1 RID: 1185 RVA: 0x0000379E File Offset: 0x0000199E
		public int Bonus_VoHoang
		{
			get
			{
				return this._Bonus_VoHoang;
			}
			set
			{
				this._Bonus_VoHoang = value;
			}
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x060004A2 RID: 1186 RVA: 0x000288F8 File Offset: 0x00026AF8
		// (set) Token: 0x060004A3 RID: 1187 RVA: 0x000037A8 File Offset: 0x000019A8
		public int Bonus_Cash
		{
			get
			{
				return this._Bonus_Cash;
			}
			set
			{
				this._Bonus_Cash = value;
			}
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x060004A4 RID: 1188 RVA: 0x00028910 File Offset: 0x00026B10
		// (set) Token: 0x060004A5 RID: 1189 RVA: 0x000037B2 File Offset: 0x000019B2
		public int Win_Lose_Draw
		{
			get
			{
				return this._Win_Lose_Draw;
			}
			set
			{
				this._Win_Lose_Draw = value;
			}
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x060004A6 RID: 1190 RVA: 0x00028928 File Offset: 0x00026B28
		// (set) Token: 0x060004A7 RID: 1191 RVA: 0x000037BC File Offset: 0x000019BC
		public string Bonus_Item
		{
			get
			{
				return this._Bonus_Item;
			}
			set
			{
				this._Bonus_Item = value;
			}
		}

		// Token: 0x060004A8 RID: 1192 RVA: 0x00028940 File Offset: 0x00026B40
		public static ForceWarRewardsClass GetRewards_By_WinLoseDraw(int WLD)
		{
			foreach (ForceWarRewardsClass forceWarRewardsClass in World.List_ForceWarRewards.Values)
			{
				bool flag = WLD == forceWarRewardsClass.Win_Lose_Draw;
				if (flag)
				{
					return forceWarRewardsClass;
				}
			}
			return null;
		}

		// Token: 0x060004A9 RID: 1193 RVA: 0x000289AC File Offset: 0x00026BAC
		public static ForceWarRewardsClass GetRewards_By_Top(int rank, int force)
		{
			foreach (ForceWarRewardsClass forceWarRewardsClass in World.List_ForceWarRewards.Values)
			{
				bool flag = forceWarRewardsClass.Win_Lose_Draw == 0 && forceWarRewardsClass.Top == rank && forceWarRewardsClass.Force == force;
				if (flag)
				{
					return forceWarRewardsClass;
				}
			}
			return null;
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x00028A2C File Offset: 0x00026C2C
		public static void Send_ForceWar_Rewards(ForceWarRewardsClass reward, Players value2)
		{
			Form1.WriteLine(3, string.Concat(new object[]
			{
				"ADD Quà TLC : ", value2.UserName, "|", reward.Bonus_VoHoang, "|", reward.Bonus_VoHuan, "|", reward.Bonus_Gold, "|", reward.Bonus_Cash,
				"|", reward.Bonus_Item
			}));
			bool flag = reward.Bonus_VoHoang != 0;
			if (flag)
			{
				value2.Player_VoHoang += reward.Bonus_VoHoang;
				value2.HeThongNhacNho("Chúc mừng bạn nhận được [" + reward.Bonus_VoHoang.ToString() + "] Võ hoàng!!!", 22, "");
			}
			bool flag2 = reward.Bonus_Gold != 0;
			if (flag2)
			{
				value2.KiemSoatGold_SoLuong((long)reward.Bonus_Gold, 1);
			}
			bool flag3 = reward.Bonus_VoHuan != 0;
			if (flag3)
			{
				value2.Player_WuXun += reward.Bonus_VoHuan;
				value2.HeThongNhacNho("Chúc mừng bạn nhận được [" + reward.Bonus_VoHuan.ToString() + "] Võ huân!!!", 22, "");
			}
			bool flag4 = reward.Bonus_Cash != 0;
			if (flag4)
			{
				value2.KiemSoatCash_SoLuong(reward.Bonus_Cash, 1);
				value2.HeThongNhacNho("Chúc mừng bạn nhận được [" + reward.Bonus_Cash.ToString() + "] Cash!!!", 22, "");
				value2.Save_CashData();
			}
			bool flag5 = reward.Bonus_Item != "";
			if (flag5)
			{
				try
				{
					string[] array = reward.Bonus_Item.Split(new char[] { ';' });
					for (int i = 0; i < array.Length; i++)
					{
						int num = value2.Find_Package_Empty(value2);
						bool flag6 = num != -1;
						if (flag6)
						{
							string[] array2 = array[i].Split(new char[] { ',' });
							value2.AddItemOptions(int.Parse(array2[0]), num, int.Parse(array2[1]), int.Parse(array2[2]), int.Parse(array2[3]), int.Parse(array2[4]), int.Parse(array2[5]), int.Parse(array2[6]), int.Parse(array2[7]), int.Parse(array2[8]), int.Parse(array2[9]), int.Parse(array2[10]), int.Parse(array2[11]), 0);
							ItmeClass itmeID = ItmeClass.GetItmeID(int.Parse(array2[0]));
							value2.HeThongNhacNho("Chúc mừng bạn nhận được vật phẩm [" + itmeID.ItmeNAME + "].", 22, "");
						}
						else
						{
							value2.HeThongNhacNho("Bạn không đủ chỗ trống trong túi đồ!!!", 7, "");
						}
					}
				}
				catch
				{
				}
			}
			value2.UpdateMartialArtsAndStatus();
			value2.UpdateMoneyAndWeight();
			value2.CapNhat_HP_MP_SP();
			value2.Update_Item_In_Bag();
		}

		// Token: 0x0400020D RID: 525
		private int _ID;

		// Token: 0x0400020E RID: 526
		private string _Reward_Name;

		// Token: 0x0400020F RID: 527
		private int _Top;

		// Token: 0x04000210 RID: 528
		private int _Force;

		// Token: 0x04000211 RID: 529
		private int _Bonus_VoHuan;

		// Token: 0x04000212 RID: 530
		private int _Bonus_Gold;

		// Token: 0x04000213 RID: 531
		private int _Bonus_VoHoang;

		// Token: 0x04000214 RID: 532
		private int _Bonus_Cash;

		// Token: 0x04000215 RID: 533
		private string _Bonus_Item;

		// Token: 0x04000216 RID: 534
		private int _Win_Lose_Draw;
	}
}
