using System;

namespace RxjhServer
{
	// Token: 0x020000D1 RID: 209
	public class TMDCRewardSettingsClass
	{
		// Token: 0x1700048A RID: 1162
		// (get) Token: 0x060012B1 RID: 4785 RVA: 0x001B5E98 File Offset: 0x001B4098
		// (set) Token: 0x060012B2 RID: 4786 RVA: 0x000067C8 File Offset: 0x000049C8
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

		// Token: 0x1700048B RID: 1163
		// (get) Token: 0x060012B3 RID: 4787 RVA: 0x001B5EB0 File Offset: 0x001B40B0
		// (set) Token: 0x060012B4 RID: 4788 RVA: 0x000067D2 File Offset: 0x000049D2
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

		// Token: 0x1700048C RID: 1164
		// (get) Token: 0x060012B5 RID: 4789 RVA: 0x001B5EC8 File Offset: 0x001B40C8
		// (set) Token: 0x060012B6 RID: 4790 RVA: 0x000067DC File Offset: 0x000049DC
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

		// Token: 0x1700048D RID: 1165
		// (get) Token: 0x060012B7 RID: 4791 RVA: 0x001B5EE0 File Offset: 0x001B40E0
		// (set) Token: 0x060012B8 RID: 4792 RVA: 0x000067E6 File Offset: 0x000049E6
		public int Team
		{
			get
			{
				return this._Team;
			}
			set
			{
				this._Team = value;
			}
		}

		// Token: 0x1700048E RID: 1166
		// (get) Token: 0x060012B9 RID: 4793 RVA: 0x001B5EF8 File Offset: 0x001B40F8
		// (set) Token: 0x060012BA RID: 4794 RVA: 0x000067F0 File Offset: 0x000049F0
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

		// Token: 0x1700048F RID: 1167
		// (get) Token: 0x060012BB RID: 4795 RVA: 0x001B5F10 File Offset: 0x001B4110
		// (set) Token: 0x060012BC RID: 4796 RVA: 0x000067FA File Offset: 0x000049FA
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

		// Token: 0x17000490 RID: 1168
		// (get) Token: 0x060012BD RID: 4797 RVA: 0x001B5F28 File Offset: 0x001B4128
		// (set) Token: 0x060012BE RID: 4798 RVA: 0x00006804 File Offset: 0x00004A04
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

		// Token: 0x17000491 RID: 1169
		// (get) Token: 0x060012BF RID: 4799 RVA: 0x001B5F40 File Offset: 0x001B4140
		// (set) Token: 0x060012C0 RID: 4800 RVA: 0x0000680E File Offset: 0x00004A0E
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

		// Token: 0x17000492 RID: 1170
		// (get) Token: 0x060012C1 RID: 4801 RVA: 0x001B5F58 File Offset: 0x001B4158
		// (set) Token: 0x060012C2 RID: 4802 RVA: 0x00006818 File Offset: 0x00004A18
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

		// Token: 0x17000493 RID: 1171
		// (get) Token: 0x060012C3 RID: 4803 RVA: 0x001B5F70 File Offset: 0x001B4170
		// (set) Token: 0x060012C4 RID: 4804 RVA: 0x00006822 File Offset: 0x00004A22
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

		// Token: 0x060012C5 RID: 4805 RVA: 0x001B5F88 File Offset: 0x001B4188
		public static TMDCRewardSettingsClass GetRewards_By_WinLoseDraw(int WLD)
		{
			foreach (TMDCRewardSettingsClass tmdcrewardSettingsClass in World.List_TMDCRewards.Values)
			{
				bool flag = WLD == tmdcrewardSettingsClass.Win_Lose_Draw;
				if (flag)
				{
					return tmdcrewardSettingsClass;
				}
			}
			return null;
		}

		// Token: 0x060012C6 RID: 4806 RVA: 0x001B5FF4 File Offset: 0x001B41F4
		public static TMDCRewardSettingsClass GetRewards_By_Top(int rank, int team)
		{
			foreach (TMDCRewardSettingsClass tmdcrewardSettingsClass in World.List_TMDCRewards.Values)
			{
				bool flag = tmdcrewardSettingsClass.Win_Lose_Draw == 0 && tmdcrewardSettingsClass.Top == rank && tmdcrewardSettingsClass.Team == team;
				if (flag)
				{
					return tmdcrewardSettingsClass;
				}
			}
			return null;
		}

		// Token: 0x060012C7 RID: 4807 RVA: 0x001B6074 File Offset: 0x001B4274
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
				value2.HeThongNhacNho("Chúc mừng bạn nhận được [" + reward.Bonus_VoHoang.ToString() + "] Cash!!!", 22, "");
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

		// Token: 0x04000BFC RID: 3068
		private int _ID;

		// Token: 0x04000BFD RID: 3069
		private string _Reward_Name;

		// Token: 0x04000BFE RID: 3070
		private int _Top;

		// Token: 0x04000BFF RID: 3071
		private int _Team;

		// Token: 0x04000C00 RID: 3072
		private int _Bonus_VoHuan;

		// Token: 0x04000C01 RID: 3073
		private int _Bonus_Gold;

		// Token: 0x04000C02 RID: 3074
		private int _Bonus_VoHoang;

		// Token: 0x04000C03 RID: 3075
		private int _Bonus_Cash;

		// Token: 0x04000C04 RID: 3076
		private string _Bonus_Item;

		// Token: 0x04000C05 RID: 3077
		private int _Win_Lose_Draw;
	}
}
