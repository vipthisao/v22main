using System;
using System.Timers;

namespace RxjhServer
{
	// Token: 0x02000123 RID: 291
	public class X_Them_Vao_Trang_Thai_Loai : IDisposable
	{
		// Token: 0x17000697 RID: 1687
		// (get) Token: 0x06001896 RID: 6294 RVA: 0x001F2858 File Offset: 0x001F0A58
		// (set) Token: 0x06001897 RID: 6295 RVA: 0x0000802F File Offset: 0x0000622F
		private double vale
		{
			get
			{
				return this._vale;
			}
			set
			{
				this._vale = value;
			}
		}

		// Token: 0x17000698 RID: 1688
		// (get) Token: 0x06001898 RID: 6296 RVA: 0x001F2870 File Offset: 0x001F0A70
		// (set) Token: 0x06001899 RID: 6297 RVA: 0x00008039 File Offset: 0x00006239
		private string MaTroCap
		{
			get
			{
				return this._MaTroCap;
			}
			set
			{
				this._MaTroCap = value;
			}
		}

		// Token: 0x17000699 RID: 1689
		// (get) Token: 0x0600189A RID: 6298 RVA: 0x001F2888 File Offset: 0x001F0A88
		// (set) Token: 0x0600189B RID: 6299 RVA: 0x00008043 File Offset: 0x00006243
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

		// Token: 0x1700069A RID: 1690
		// (get) Token: 0x0600189C RID: 6300 RVA: 0x001F28A0 File Offset: 0x001F0AA0
		// (set) Token: 0x0600189D RID: 6301 RVA: 0x0000804D File Offset: 0x0000624D
		public int FLD_RESIDE1
		{
			get
			{
				return this._FLD_RESIDE1;
			}
			set
			{
				this._FLD_RESIDE1 = value;
			}
		}

		// Token: 0x1700069B RID: 1691
		// (get) Token: 0x0600189E RID: 6302 RVA: 0x001F28B8 File Offset: 0x001F0AB8
		public int FLD_sj
		{
			get
			{
				return this.getsj();
			}
		}

		// Token: 0x1700069C RID: 1692
		// (get) Token: 0x0600189F RID: 6303 RVA: 0x001F28D0 File Offset: 0x001F0AD0
		// (set) Token: 0x060018A0 RID: 6304 RVA: 0x00008057 File Offset: 0x00006257
		public int VoCong_ID
		{
			get
			{
				return this._VoCong_ID;
			}
			set
			{
				this._VoCong_ID = value;
			}
		}

		// Token: 0x1700069D RID: 1693
		// (get) Token: 0x060018A1 RID: 6305 RVA: 0x001F28E8 File Offset: 0x001F0AE8
		// (set) Token: 0x060018A2 RID: 6306 RVA: 0x00008061 File Offset: 0x00006261
		public int Cast_Skill
		{
			get
			{
				return this._Cast_Skill;
			}
			set
			{
				this._Cast_Skill = value;
			}
		}

		// Token: 0x060018A3 RID: 6307 RVA: 0x001F2900 File Offset: 0x001F0B00
		public void Dispose()
		{
			bool flag = this.npcyd != null;
			if (flag)
			{
				this.npcyd.Enabled = false;
				this.npcyd.Close();
				this.npcyd.Dispose();
				this.npcyd = null;
			}
			bool flag2 = this.Play != null;
			if (flag2)
			{
				this.Play = null;
			}
		}

		// Token: 0x060018A4 RID: 6308 RVA: 0x001F2960 File Offset: 0x001F0B60
		//protected override void Finalize()
		//{
		//	try
		//	{
		//		bool flag = this.npcyd != null;
		//		if (flag)
		//		{
		//			this.npcyd.Enabled = false;
		//			this.npcyd.Close();
		//			this.npcyd.Dispose();
		//			this.npcyd = null;
		//		}
		//	}
		//	finally
		//	{
		//		//base.Finalize();
		//	}
		//}

		// Token: 0x060018A5 RID: 6309 RVA: 0x001F29C4 File Offset: 0x001F0BC4
		public X_Them_Vao_Trang_Thai_Loai(Players Play_, int ThoiGian, int VatPham_ID, int FLD_RESIDE1, int vocong = 0)
		{
			this.FLD_PID = VatPham_ID;
			this.FLD_RESIDE1 = FLD_RESIDE1;
			this.MaTroCap = "";
			this.time = DateTime.Now;
			this.time = this.time.AddMilliseconds((double)ThoiGian);
			this.Play = Play_;
			this.VoCong_ID = vocong;
			this.Cast_Skill = 0;
			this.npcyd = new Timer((double)ThoiGian);
			this.npcyd.Elapsed += this.ThoiGianKetThucSuKien2;
			this.npcyd.Enabled = true;
			this.npcyd.AutoReset = false;
		}

		// Token: 0x060018A6 RID: 6310 RVA: 0x001F2A6C File Offset: 0x001F0C6C
		public X_Them_Vao_Trang_Thai_Loai(Players Play_, int ThoiGian, int VatPham_ID, int FLD_RESIDE1, string MaTroCap)
		{
			this.FLD_PID = VatPham_ID;
			this.FLD_RESIDE1 = FLD_RESIDE1;
			this.MaTroCap = MaTroCap;
			this.time = DateTime.Now;
			this.time = this.time.AddMilliseconds((double)ThoiGian);
			this.Play = Play_;
			this.VoCong_ID = 0;
			this.Cast_Skill = 0;
			this.npcyd = new Timer((double)ThoiGian);
			this.npcyd.Elapsed += this.ThoiGianKetThucSuKien2;
			this.npcyd.Enabled = true;
			this.npcyd.AutoReset = false;
		}

		// Token: 0x060018A7 RID: 6311 RVA: 0x001F2B10 File Offset: 0x001F0D10
		public X_Them_Vao_Trang_Thai_Loai(Players Play_, double ThoiGian, double VatPham_ID, double FLD_RESIDE1)
		{
			this.FLD_PID = (int)VatPham_ID;
			this.FLD_RESIDE1 = (int)FLD_RESIDE1;
			this.MaTroCap = "";
			this.time = DateTime.Now;
			this.time = this.time.AddMilliseconds(ThoiGian);
			this.Play = Play_;
			this.VoCong_ID = 0;
			this.Cast_Skill = 0;
			this.npcyd = new Timer(ThoiGian);
			this.npcyd.Elapsed += this.ThoiGianKetThucSuKien3;
			this.npcyd.Enabled = true;
			this.npcyd.AutoReset = false;
		}

		// Token: 0x060018A8 RID: 6312 RVA: 0x001F2BB8 File Offset: 0x001F0DB8
		public X_Them_Vao_Trang_Thai_Loai(Players Play_, int ThoiGian, int VatPham_ID, int FLD_RESIDE1, double vale, int vocong = 0, int castskill = 0)
		{
			this.FLD_PID = VatPham_ID;
			this.FLD_RESIDE1 = FLD_RESIDE1;
			this.MaTroCap = "";
			this.vale = vale;
			this.time = DateTime.Now;
			this.time = this.time.AddMilliseconds((double)ThoiGian);
			this.Play = Play_;
			this.VoCong_ID = vocong;
			this.Cast_Skill = castskill;
			this.npcyd = new Timer((double)ThoiGian);
			this.npcyd.Elapsed += this.ThoiGianKetThucSuKien2;
			this.npcyd.Enabled = true;
			this.npcyd.AutoReset = false;
		}

		// Token: 0x060018A9 RID: 6313 RVA: 0x0000806B File Offset: 0x0000626B
		public void ThoiGianKetThucSuKien2(object sender, ElapsedEventArgs e)
		{
			this.ThoiGianKetThucSuKien(0);
		}

		// Token: 0x060018AA RID: 6314 RVA: 0x00008076 File Offset: 0x00006276
		public void ThoiGianKetThucSuKien3(object sender, ElapsedEventArgs e)
		{
			this.TimeEndEvent1();
		}

		// Token: 0x060018AB RID: 6315 RVA: 0x001F2C6C File Offset: 0x001F0E6C
		public void TimeEndEvent1()
		{
			bool flag = this.npcyd != null;
			if (flag)
			{
				this.npcyd.Enabled = false;
				this.npcyd.Close();
				this.npcyd.Dispose();
				this.npcyd = null;
			}
			int num = 25;
			bool flag2 = this.Play != null && !this.Play.Client.TreoMay;
			if (flag2)
			{
				bool flag3 = !this.Play.Exiting && this.Play.Client.Running;
				if (flag3)
				{
					try
					{
						try
						{
							bool addState = this.Play.GetAddState(this.FLD_PID);
							if (addState)
							{
								this.Play.AppendStatusList.Remove(this.FLD_PID);
							}
							num = 10;
							this.Dispose();
						}
						catch (Exception ex)
						{
							Form1.WriteLine(1, string.Concat(new object[]
							{
								"追加VoCongTrangThai类   ThoiGianKetThucSuKien   error：",
								num,
								"[",
								this.FLD_PID,
								"]",
								(ex != null) ? ex.ToString() : null
							}));
						}
						return;
					}
					finally
					{
						this.Dispose();
					}
				}
				bool flag4 = this.Play.AppendStatusList != null;
				if (flag4)
				{
					this.Play.AppendStatusList.Clear();
				}
				this.Dispose();
			}
			else
			{
				this.Dispose();
			}
		}

		// Token: 0x060018AC RID: 6316 RVA: 0x001F2E00 File Offset: 0x001F1000
		public void ThoiGianKetThucSuKien(int mergepill = 0)
		{
			try
			{
				bool flag = this.npcyd != null;
				if (flag)
				{
					this.npcyd.Enabled = false;
					this.npcyd.Close();
					this.npcyd.Dispose();
					this.npcyd = null;
				}
				int num = 25;
				bool flag2 = this.Play != null;
				if (flag2)
				{
					bool flag3 = !this.Play.Exiting && this.Play.Client.Running;
					if (flag3)
					{
						bool flag4 = mergepill == 1;
						if (flag4)
						{
							bool flag5 = this.Play.AppendStatusList != null;
							if (flag5)
							{
								this.Play.AppendStatusList.RemoveSafe(this.FLD_PID);
							}
							this.Play.StatusEffect(BitConverter.GetBytes(this.FLD_PID), 0, 0);
							this.Dispose();
						}
						else
						{
							bool flag6 = mergepill == 0;
							if (flag6)
							{
								try
								{
									bool flag7 = this.MaTroCap != "";
									if (flag7)
									{
										GuildSupportSettingsClass guildSupportByCode = GuildSupportSettingsClass.GetGuildSupportByCode2(this.MaTroCap);
										bool flag8 = guildSupportByCode != null;
										if (flag8)
										{
											this.Play.GiamThuocTinhNhanVatTuTroCapGuild(guildSupportByCode.FLD_Buff_DropGold, guildSupportByCode.FLD_Buff_DropExp, guildSupportByCode.FLD_Buff_DropItem, guildSupportByCode.FLD_Buff_Lucky, guildSupportByCode.FLD_Buff_ATK, guildSupportByCode.FLD_Buff_DEF, guildSupportByCode.FLD_Buff_HP);
											this.Play.UpdateMartialArtsAndStatus();
											this.Play.CalculateCharacterEquipmentData();
											this.Play.UpdateBroadcastCharacterData();
											this.Play.UpdateCharacterData(this.Play);
											this.Play.CapNhat_HP_MP_SP();
											this.Play.UpdateEquipmentEffects(0);
										}
									}
									else
									{
										PillClass pillClass;
										bool flag9 = World.PillClass.TryGetValue(this.FLD_PID, out pillClass);
										if (flag9)
										{
											bool flag10 = pillClass.Hatch_Item != 0;
											if (flag10)
											{
												HatchItemClass hatchItemClass = HatchItemClass.Get_ItemHatch(pillClass.Pill_ID);
												bool flag11 = hatchItemClass != null;
												if (flag11)
												{
													int num2 = this.Play.Find_Package_Empty(this.Play);
													bool flag12 = num2 == -1;
													if (flag12)
													{
														this.Play.GameMessage("tuìi ðôÌ không coÌn chôÞ trôìng!!!", 7, "");
														return;
													}
													ItmeClass itmeClass;
													bool flag13 = World.Itme.TryGetValue(hatchItemClass.FLD_PIDX, out itmeClass);
													if (flag13)
													{
														this.Play.GameMessage("Nhâòn ðýõòc : " + itmeClass.ItmeNAME);
														this.Play.AddItemOptions(itmeClass.FLD_PID, num2, hatchItemClass.FLD_Number, hatchItemClass.FLD_MAGIC0, hatchItemClass.FLD_MAGIC1, hatchItemClass.FLD_MAGIC2, hatchItemClass.FLD_MAGIC3, hatchItemClass.FLD_MAGIC4, hatchItemClass.FLD_LowSoul, hatchItemClass.FLD_MedSoul, hatchItemClass.FLD_Quality, hatchItemClass.FLD_Lock, hatchItemClass.FLD_ExpiryDate, 0);
														bool flag14 = hatchItemClass.FLD_Announce != 0;
														if (flag14)
														{
															string text = string.Concat(new string[]
															{
																"Chuìc mýÌng hiêòp khaìch[",
																this.Play.UserName,
																"] Thu hoaòch ðýõòc ->",
																itmeClass.ItmeNAME,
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
													}
													else
													{
														this.Play.GameMessage("ID vâòt phâÒm không tôÌn taòi : " + hatchItemClass.FLD_PIDX.ToString(), 7, "");
													}
												}
												else
												{
													this.Play.GameMessage("Không coì vâòt phâÒm ðêÒ nhâòn!!!", 7, "");
												}
											}
											else
											{
												this.Play.Del_Power_Character(pillClass.Bonus_ATK, pillClass.Bonus_AtkPercent, pillClass.Bonus_DF, pillClass.Bonus_DfPercent, pillClass.Bonus_HP, pillClass.Bonus_HpPercent, pillClass.Bonus_MP, pillClass.Bonus_MpPercent, pillClass.Bonus_Accuracy, pillClass.Bonus_AccuPercent, pillClass.Bonus_Evasion, pillClass.Bonus_EvaPercent, pillClass.Bonus_AtkSkillPercent, pillClass.Bonus_DfSkill, pillClass.Bonus_DfSkillPercent, pillClass.Bonus_ExpPercent, pillClass.Bonus_GoldPercent, pillClass.Bonus_DropPercent, pillClass.Bonus_Abilities, pillClass.Upgrade_Weapon, pillClass.Upgrade_Armor, pillClass.Bonus_Lucky, pillClass.Bonus_DiemHoangKim);
												bool flag15 = this.Play.NhanVat_HP > this.Play.CharacterMax_HP;
												if (flag15)
												{
													this.Play.NhanVat_HP = this.Play.CharacterMax_HP;
												}
												this.Play.UpdateMartialArtsAndStatus();
												this.Play.CalculateCharacterEquipmentData();
												this.Play.UpdateBroadcastCharacterData();
												this.Play.UpdateCharacterData(this.Play);
												this.Play.CapNhat_HP_MP_SP();
												this.Play.UpdateEquipmentEffects(0);
											}
										}
										else
										{
											foreach (BuffTanThuClass buffTanThuClass in World.List_BuffTanThu.Values)
											{
												bool flag16 = buffTanThuClass.Buff_ItemID == this.FLD_PID;
												if (flag16)
												{
													this.Play.ThemVao_KinhNghiem_TanThu = 0.0;
													this.Play.UpdateMartialArtsAndStatus();
													this.Play.CapNhat_HP_MP_SP();
													goto IL_7367;
												}
											}
											int fld_PID = this.FLD_PID;
											bool flag17 = fld_PID <= 9001215;
											Players players;
											Players players2;
											if (flag17)
											{
												bool flag18 = fld_PID <= 700403;
												if (flag18)
												{
													bool flag19 = fld_PID <= 501603;
													if (flag19)
													{
														bool flag20 = fld_PID <= 401303;
														if (flag20)
														{
															bool flag21 = fld_PID <= 301201;
															if (flag21)
															{
																bool flag22 = fld_PID == 242;
																if (flag22)
																{
																	players = this.Play;
																	players2 = players;
																	players2.FLD_NhanVat_ThemVao_CongKich -= 15;
																	players = this.Play;
																	players2 = players;
																	players2.FLD_NhanVat_ThemVao_PhongNgu -= 15;
																	players = this.Play;
																	players2 = players;
																	players2.CharactersToAddMax_HP -= 300;
																	players = this.Play;
																	players2 = players;
																	players2.CharactersToAddMax_MP -= 300;
																	players = this.Play;
																	players2 = players;
																	players2.FLD_NhanVat_ThemVao_PhanTramKinhNghiem -= 0.2;
																	this.Play.FLD_KetHonLeVat_ThemVaoThuocTinhThach = 0;
																	this.Play.UpdateMartialArtsAndStatus();
																	this.Play.CapNhat_HP_MP_SP();
																	goto IL_7361;
																}
																bool flag23 = fld_PID != 201201;
																if (flag23)
																{
																	bool flag24 = fld_PID != 301201;
																	if (flag24)
																	{
																		goto IL_7361;
																	}
																	this.Play.delFLD_ThemVaoTiLePhanTram_Attack(0.1);
																	players = this.Play;
																	players2 = players;
																	players2.FLD_ThemVaoTiLePhanTram_HPCaoNhat -= 0.05;
																	bool flag25 = this.Play.FLD_ThemVaoTiLePhanTram_HPCaoNhat < 0.0;
																	if (flag25)
																	{
																		this.Play.FLD_ThemVaoTiLePhanTram_HPCaoNhat = 0.0;
																	}
																	bool flag26 = this.Play.NhanVat_HP > this.Play.CharacterMax_HP;
																	if (flag26)
																	{
																		this.Play.NhanVat_HP = this.Play.CharacterMax_HP;
																	}
																	this.Play.UpdateMartialArtsAndStatus();
																	bool flag27 = !this.Play.List_BuffOffline_SkillID.Contains(this.FLD_PID);
																	if (flag27)
																	{
																		this.Play.List_BuffOffline_SkillID.Add(this.FLD_PID);
																		goto IL_7361;
																	}
																	goto IL_7361;
																}
																else
																{
																	this.Play.delFLD_ThemVaoTiLePhanTram_Attack(0.05);
																	this.Play.UpdateMartialArtsAndStatus();
																	bool flag28 = World.AutoOffline_ReBuff_Effect != 0 && !this.Play.List_BuffOffline_SkillID.Contains(this.FLD_PID);
																	if (flag28)
																	{
																		this.Play.List_BuffOffline_SkillID.Add(this.FLD_PID);
																		goto IL_7361;
																	}
																	goto IL_7361;
																}
															}
															else
															{
																bool flag29 = fld_PID != 401202;
																if (flag29)
																{
																	bool flag30 = fld_PID != 401203;
																	if (flag30)
																	{
																		switch (fld_PID)
																		{
																		case 401301:
																		{
																			players = this.Play;
																			players2 = players;
																			players2.FLD_ThemVaoTiLePhanTram_HPCaoNhat -= 0.1;
																			bool flag31 = this.Play.FLD_NhanVat_LucCongKichVoCongGiaTang_TiLePhanTram < 0.0;
																			if (flag31)
																			{
																				this.Play.FLD_NhanVat_LucCongKichVoCongGiaTang_TiLePhanTram = 0.0;
																			}
																			this.Play.UpdateMartialArtsAndStatus();
																			bool flag32 = this.Cast_Skill != 1;
																			if (flag32)
																			{
																				goto IL_7361;
																			}
																			int num3 = this.FLD_PID;
																			bool flag33 = this.VoCong_ID != 0;
																			if (flag33)
																			{
																				num3 = this.VoCong_ID;
																			}
																			bool flag34 = !this.Play.List_BuffOffline_SkillID.Contains(num3);
																			if (flag34)
																			{
																				this.Play.List_BuffOffline_SkillID.Add(num3);
																				goto IL_7361;
																			}
																			goto IL_7361;
																		}
																		case 401302:
																		{
																			players = this.Play;
																			players2 = players;
																			players2.FLD_NhanVat_VoCong_LucPhongNgu_GiaTangTiLePhanTram -= 0.1;
																			bool flag35 = this.Play.FLD_NhanVat_VoCong_LucPhongNgu_GiaTangTiLePhanTram < 0.0;
																			if (flag35)
																			{
																				this.Play.FLD_NhanVat_VoCong_LucPhongNgu_GiaTangTiLePhanTram = 0.0;
																			}
																			this.Play.UpdateMartialArtsAndStatus();
																			bool flag36 = this.Cast_Skill != 1;
																			if (flag36)
																			{
																				goto IL_7361;
																			}
																			int num4 = this.FLD_PID;
																			bool flag37 = this.VoCong_ID != 0;
																			if (flag37)
																			{
																				num4 = this.VoCong_ID;
																			}
																			bool flag38 = !this.Play.List_BuffOffline_SkillID.Contains(num4);
																			if (flag38)
																			{
																				this.Play.List_BuffOffline_SkillID.Add(num4);
																				goto IL_7361;
																			}
																			goto IL_7361;
																		}
																		case 401303:
																			switch (this.Play.Player_Job)
																			{
																			case 1:
																			{
																				players = this.Play;
																				players2 = players;
																				players2.ChanVu_TuyetKich -= 10.0;
																				bool flag39 = this.Play.ChanVu_TuyetKich < 0.0;
																				if (flag39)
																				{
																					this.Play.ChanVu_TuyetKich = 0.0;
																					goto IL_7361;
																				}
																				goto IL_7361;
																			}
																			case 2:
																			{
																				players = this.Play;
																				players2 = players;
																				players2.KIEM_NoHai_CuongLan -= 10.0;
																				bool flag40 = this.Play.KIEM_NoHai_CuongLan < 0.0;
																				if (flag40)
																				{
																					this.Play.KIEM_NoHai_CuongLan = 0.0;
																					goto IL_7361;
																				}
																				goto IL_7361;
																			}
																			case 3:
																			{
																				players = this.Play;
																				players2 = players;
																				players2.THUONG_NoYChiHong -= 10.0;
																				bool flag41 = this.Play.THUONG_NoYChiHong < 0.0;
																				if (flag41)
																				{
																					this.Play.THUONG_NoYChiHong = 0.0;
																					goto IL_7361;
																				}
																				goto IL_7361;
																			}
																			case 4:
																			{
																				players = this.Play;
																				players2 = players;
																				players2.CUNG_TriMenhTuyetSat -= 10.0;
																				bool flag42 = this.Play.CUNG_TriMenhTuyetSat < 0.0;
																				if (flag42)
																				{
																					this.Play.CUNG_TriMenhTuyetSat = 0.0;
																					goto IL_7361;
																				}
																				goto IL_7361;
																			}
																			case 5:
																			{
																				players = this.Play;
																				players2 = players;
																				players2.ChanVu_TuyetKich -= 10.0;
																				bool flag43 = this.Play.ChanVu_TuyetKich < 0.0;
																				if (flag43)
																				{
																					this.Play.ChanVu_TuyetKich = 0.0;
																					goto IL_7361;
																				}
																				goto IL_7361;
																			}
																			case 6:
																			{
																				players = this.Play;
																				players2 = players;
																				players2.NINJA_TamThanNgungTu -= 10.0;
																				bool flag44 = this.Play.NINJA_TamThanNgungTu < 0.0;
																				if (flag44)
																				{
																					this.Play.NINJA_TamThanNgungTu = 0.0;
																					goto IL_7361;
																				}
																				goto IL_7361;
																			}
																			case 7:
																			{
																				players = this.Play;
																				players2 = players;
																				players2.CAMSU_ThangThien_2_KhiCong_TamDamAnhNguyet_Monster -= 10.0;
																				bool flag45 = this.Play.CAMSU_ThangThien_2_KhiCong_TamDamAnhNguyet_Monster < 0.0;
																				if (flag45)
																				{
																					this.Play.CAMSU_ThangThien_2_KhiCong_TamDamAnhNguyet_Monster = 0.0;
																				}
																				players = this.Play;
																				players2 = players;
																				players2.CAMSU_ThangThien_2_KhiCong_TamDamAnhNguyet_Player -= 10.0;
																				bool flag46 = this.Play.CAMSU_ThangThien_2_KhiCong_TamDamAnhNguyet_Player < 0.0;
																				if (flag46)
																				{
																					this.Play.CAMSU_ThangThien_2_KhiCong_TamDamAnhNguyet_Player = 0.0;
																					goto IL_7361;
																				}
																				goto IL_7361;
																			}
																			case 8:
																			{
																				players = this.Play;
																				players2 = players;
																				players2.ChanVu_TuyetKich -= 10.0;
																				bool flag47 = this.Play.ChanVu_TuyetKich < 0.0;
																				if (flag47)
																				{
																					this.Play.ChanVu_TuyetKich = 0.0;
																					goto IL_7361;
																				}
																				goto IL_7361;
																			}
																			case 9:
																			{
																				players = this.Play;
																				players2 = players;
																				players2.DamHoaLien_NoHai_CuongLan -= 10.0;
																				bool flag48 = this.Play.DamHoaLien_NoHai_CuongLan < 0.0;
																				if (flag48)
																				{
																					this.Play.DamHoaLien_NoHai_CuongLan = 0.0;
																					goto IL_7361;
																				}
																				goto IL_7361;
																			}
																			case 10:
																			case 11:
																				goto IL_7361;
																			case 12:
																			{
																				players = this.Play;
																				players2 = players;
																				players2.ChanVu_TuyetKich -= 10.0;
																				bool flag49 = this.Play.ChanVu_TuyetKich < 0.0;
																				if (flag49)
																				{
																					this.Play.ChanVu_TuyetKich = 0.0;
																					goto IL_7361;
																				}
																				goto IL_7361;
																			}
																			default:
																				goto IL_7361;
																			}
																			//break; // kiem tra dong nay
																		default:
																			goto IL_7361;
																		}
																	}
																	else
																	{
																		players = this.Play;
																		players2 = players;
																		players2.FLD_NhanVat_ThemVao_TrungDich += 20;
																		players = this.Play;
																		players2 = players;
																		players2.FLD_NhanVat_ThemVao_NeTranh -= 40;
																		this.Play.UpdateMartialArtsAndStatus();
																		bool flag50 = World.AutoOffline_ReBuff_Effect == 0 || this.Cast_Skill != 1;
																		if (flag50)
																		{
																			goto IL_7361;
																		}
																		int num5 = this.FLD_PID;
																		bool flag51 = this.VoCong_ID != 0;
																		if (flag51)
																		{
																			num5 = this.VoCong_ID;
																		}
																		bool flag52 = !this.Play.List_BuffOffline_SkillID.Contains(num5);
																		if (flag52)
																		{
																			this.Play.List_BuffOffline_SkillID.Add(num5);
																			goto IL_7361;
																		}
																		goto IL_7361;
																	}
																}
																else
																{
																	players = this.Play;
																	players2 = players;
																	players2.FLD_NhanVat_ThemVao_NeTranh += 20;
																	players = this.Play;
																	players2 = players;
																	players2.FLD_NhanVat_ThemVao_TrungDich -= 40;
																	this.Play.UpdateMartialArtsAndStatus();
																	bool flag53 = this.Cast_Skill != 1;
																	if (flag53)
																	{
																		goto IL_7361;
																	}
																	int num6 = this.FLD_PID;
																	bool flag54 = this.VoCong_ID != 0;
																	if (flag54)
																	{
																		num6 = this.VoCong_ID;
																	}
																	bool flag55 = !this.Play.List_BuffOffline_SkillID.Contains(num6);
																	if (flag55)
																	{
																		this.Play.List_BuffOffline_SkillID.Add(num6);
																		goto IL_7361;
																	}
																	goto IL_7361;
																}
															}
														}
														else
														{
															bool flag56 = fld_PID <= 501403;
															if (flag56)
															{
																bool flag57 = fld_PID != 401401;
																if (flag57)
																{
																	switch (fld_PID)
																	{
																	case 501301:
																	{
																		this.Play.delFLD_ThemVaoTiLePhanTram_Attack(this.vale);
																		this.Play.UpdateMartialArtsAndStatus();
																		bool flag58 = World.AutoOffline_ReBuff_Effect == 0;
																		if (flag58)
																		{
																			bool flag59 = this.Play.Player_Job == 5;
																			if (flag59)
																			{
																				this.Play.MagicAttack((this.VoCong_ID != 0) ? this.VoCong_ID : this.FLD_PID, this.Play.CharacterFullServerID);
																				goto IL_7361;
																			}
																			goto IL_7361;
																		}
																		else
																		{
																			bool flag60 = this.Cast_Skill != 1;
																			if (flag60)
																			{
																				goto IL_7361;
																			}
																			int num7 = this.FLD_PID;
																			bool flag61 = this.VoCong_ID != 0;
																			if (flag61)
																			{
																				num7 = this.VoCong_ID;
																			}
																			bool flag62 = !this.Play.List_BuffOffline_SkillID.Contains(num7);
																			if (flag62)
																			{
																				this.Play.List_BuffOffline_SkillID.Add(num7);
																				goto IL_7361;
																			}
																			goto IL_7361;
																		}
																		//break;// bo break kiem tra dong nay
																	}
																	case 501302:
																	{
																		this.Play.delFLD_ThemVaoTiLePhanTram_PhongNgu(this.vale);
																		this.Play.UpdateMartialArtsAndStatus();
																		bool flag63 = this.Cast_Skill != 1;
																		if (flag63)
																		{
																			goto IL_7361;
																		}
																		int num8 = this.FLD_PID;
																		bool flag64 = this.VoCong_ID != 0;
																		if (flag64)
																		{
																			num8 = this.VoCong_ID;
																		}
																		bool flag65 = !this.Play.List_BuffOffline_SkillID.Contains(num8);
																		if (flag65)
																		{
																			this.Play.List_BuffOffline_SkillID.Add(num8);
																			goto IL_7361;
																		}
																		goto IL_7361;
																	}
																	case 501303:
																	{
																		this.Play.delFLD_ThemVaoTiLePhanTram_PhongNgu(this.vale);
																		this.Play.UpdateMartialArtsAndStatus();
																		bool flag66 = this.Cast_Skill != 1;
																		if (flag66)
																		{
																			goto IL_7361;
																		}
																		int num9 = this.FLD_PID;
																		bool flag67 = this.VoCong_ID != 0;
																		if (flag67)
																		{
																			num9 = this.VoCong_ID;
																		}
																		bool flag68 = !this.Play.List_BuffOffline_SkillID.Contains(num9);
																		if (flag68)
																		{
																			this.Play.List_BuffOffline_SkillID.Add(num9);
																			goto IL_7361;
																		}
																		goto IL_7361;
																	}
																	default:
																		switch (fld_PID)
																		{
																		case 501401:
																		{
																			players = this.Play;
																			players2 = players;
																			players2.FLD_ThemVaoTiLePhanTram_TrungDich -= this.vale;
																			bool flag69 = this.Play.FLD_ThemVaoTiLePhanTram_TrungDich < 0.0;
																			if (flag69)
																			{
																				this.Play.FLD_ThemVaoTiLePhanTram_TrungDich = 0.0;
																			}
																			this.Play.UpdateMartialArtsAndStatus();
																			bool flag70 = this.Cast_Skill != 1;
																			if (flag70)
																			{
																				goto IL_7361;
																			}
																			int num10 = this.FLD_PID;
																			bool flag71 = this.VoCong_ID != 0;
																			if (flag71)
																			{
																				num10 = this.VoCong_ID;
																			}
																			bool flag72 = !this.Play.List_BuffOffline_SkillID.Contains(num10);
																			if (flag72)
																			{
																				this.Play.List_BuffOffline_SkillID.Add(num10);
																				goto IL_7361;
																			}
																			goto IL_7361;
																		}
																		case 501402:
																		{
																			players = this.Play;
																			players2 = players;
																			players2.FLD_NhanVat_ThemVaoTiLePhanTram_NeTranh -= this.vale;
																			bool flag73 = this.Play.FLD_NhanVat_ThemVaoTiLePhanTram_NeTranh < 0.0;
																			if (flag73)
																			{
																				this.Play.FLD_NhanVat_ThemVaoTiLePhanTram_NeTranh = 0.0;
																			}
																			this.Play.UpdateMartialArtsAndStatus();
																			bool flag74 = this.Cast_Skill != 1;
																			if (flag74)
																			{
																				goto IL_7361;
																			}
																			int num11 = this.FLD_PID;
																			bool flag75 = this.VoCong_ID != 0;
																			if (flag75)
																			{
																				num11 = this.VoCong_ID;
																			}
																			bool flag76 = !this.Play.List_BuffOffline_SkillID.Contains(num11);
																			if (flag76)
																			{
																				this.Play.List_BuffOffline_SkillID.Add(num11);
																				goto IL_7361;
																			}
																			goto IL_7361;
																		}
																		case 501403:
																		{
																			players = this.Play;
																			players2 = players;
																			players2.FLD_ThemVaoTiLePhanTram_HPCaoNhat -= this.vale;
																			bool flag77 = this.Play.FLD_ThemVaoTiLePhanTram_HPCaoNhat < 0.0;
																			if (flag77)
																			{
																				this.Play.FLD_ThemVaoTiLePhanTram_HPCaoNhat = 0.0;
																			}
																			bool flag78 = this.Play.NhanVat_HP > this.Play.CharacterMax_HP;
																			if (flag78)
																			{
																				this.Play.NhanVat_HP = this.Play.CharacterMax_HP;
																			}
																			this.Play.CapNhat_HP_MP_SP();
																			bool flag79 = this.Cast_Skill != 1;
																			if (flag79)
																			{
																				goto IL_7361;
																			}
																			int num12 = this.FLD_PID;
																			bool flag80 = this.VoCong_ID != 0;
																			if (flag80)
																			{
																				num12 = this.VoCong_ID;
																			}
																			bool flag81 = !this.Play.List_BuffOffline_SkillID.Contains(num12);
																			if (flag81)
																			{
																				this.Play.List_BuffOffline_SkillID.Add(num12);
																				goto IL_7361;
																			}
																			goto IL_7361;
																		}
																		default:
																			goto IL_7361;
																		}
																		//break;// bỏ break kiem tra dong nay
																	}
																}
																else
																{
																	players = this.Play;
																	players2 = players;
																	players2.FLD_ThemVaoTiLePhanTram_TrungDich -= 0.4;
																	players = this.Play;
																	players2 = players;
																	players2.FLD_ThemVaoTiLePhanTram_HPCaoNhat -= 0.2;
																	bool flag82 = this.Play.FLD_ThemVaoTiLePhanTram_HPCaoNhat < 0.0;
																	if (flag82)
																	{
																		this.Play.FLD_ThemVaoTiLePhanTram_HPCaoNhat = 0.0;
																	}
																	bool flag83 = this.Play.FLD_ThemVaoTiLePhanTram_TrungDich < 0.0;
																	if (flag83)
																	{
																		this.Play.FLD_ThemVaoTiLePhanTram_TrungDich = 0.0;
																	}
																	bool flag84 = this.Play.NhanVat_HP > this.Play.CharacterMax_HP;
																	if (flag84)
																	{
																		this.Play.NhanVat_HP = this.Play.CharacterMax_HP;
																	}
																	this.Play.CapNhat_HP_MP_SP();
																	bool flag85 = !this.Play.List_BuffOffline_SkillID.Contains(this.FLD_PID);
																	if (flag85)
																	{
																		this.Play.List_BuffOffline_SkillID.Add(this.FLD_PID);
																		goto IL_7361;
																	}
																	goto IL_7361;
																}
															}
															else
															{
																bool flag86 = fld_PID != 501501;
																if (flag86)
																{
																	bool flag87 = fld_PID != 501502;
																	if (flag87)
																	{
																		switch (fld_PID)
																		{
																		case 501601:
																		{
																			players = this.Play;
																			players2 = players;
																			players2.FLD_ThemVaoTiLePhanTram_HPCaoNhat -= this.vale;
																			bool flag88 = this.Play.NhanVat_HP > this.Play.CharacterMax_HP;
																			if (flag88)
																			{
																				this.Play.NhanVat_HP = this.Play.CharacterMax_HP;
																			}
																			this.Play.CapNhat_HP_MP_SP();
																			bool flag89 = this.Cast_Skill != 1;
																			if (flag89)
																			{
																				goto IL_7361;
																			}
																			int num13 = this.FLD_PID;
																			bool flag90 = this.VoCong_ID != 0;
																			if (flag90)
																			{
																				num13 = this.VoCong_ID;
																			}
																			bool flag91 = !this.Play.List_BuffOffline_SkillID.Contains(num13);
																			if (flag91)
																			{
																				this.Play.List_BuffOffline_SkillID.Add(num13);
																				goto IL_7361;
																			}
																			goto IL_7361;
																		}
																		case 501602:
																		{
																			players = this.Play;
																			players2 = players;
																			players2.FLD_ThemVaoTiLePhanTram_TrungDich -= this.vale;
																			this.Play.UpdateMartialArtsAndStatus();
																			bool flag92 = this.Cast_Skill != 1;
																			if (flag92)
																			{
																				goto IL_7361;
																			}
																			int num14 = this.FLD_PID;
																			bool flag93 = this.VoCong_ID != 0;
																			if (flag93)
																			{
																				num14 = this.VoCong_ID;
																			}
																			bool flag94 = !this.Play.List_BuffOffline_SkillID.Contains(num14);
																			if (flag94)
																			{
																				this.Play.List_BuffOffline_SkillID.Add(num14);
																				goto IL_7361;
																			}
																			goto IL_7361;
																		}
																		case 501603:
																		{
																			players = this.Play;
																			players2 = players;
																			players2.FLD_NhanVat_ThemVaoTiLePhanTram_NeTranh -= this.vale;
																			this.Play.UpdateMartialArtsAndStatus();
																			bool flag95 = this.Cast_Skill != 1;
																			if (flag95)
																			{
																				goto IL_7361;
																			}
																			int num15 = this.FLD_PID;
																			bool flag96 = this.VoCong_ID != 0;
																			if (flag96)
																			{
																				num15 = this.VoCong_ID;
																			}
																			bool flag97 = !this.Play.List_BuffOffline_SkillID.Contains(num15);
																			if (flag97)
																			{
																				this.Play.List_BuffOffline_SkillID.Add(num15);
																				goto IL_7361;
																			}
																			goto IL_7361;
																		}
																		default:
																			goto IL_7361;
																		}
																	}
																	else
																	{
																		this.Play.delFLD_ThemVaoTiLePhanTram_PhongNgu(this.vale);
																		this.Play.UpdateMartialArtsAndStatus();
																		bool flag98 = this.Cast_Skill != 1;
																		if (flag98)
																		{
																			goto IL_7361;
																		}
																		int num16 = this.FLD_PID;
																		bool flag99 = this.VoCong_ID != 0;
																		if (flag99)
																		{
																			num16 = this.VoCong_ID;
																		}
																		bool flag100 = !this.Play.List_BuffOffline_SkillID.Contains(num16);
																		if (flag100)
																		{
																			this.Play.List_BuffOffline_SkillID.Add(num16);
																			goto IL_7361;
																		}
																		goto IL_7361;
																	}
																}
																else
																{
																	this.Play.delFLD_ThemVaoTiLePhanTram_Attack(this.vale);
																	this.Play.UpdateMartialArtsAndStatus();
																	bool flag101 = World.AutoOffline_ReBuff_Effect == 0;
																	if (flag101)
																	{
																		bool flag102 = this.Play.Player_Job == 5;
																		if (flag102)
																		{
																			this.Play.MagicAttack((this.VoCong_ID != 0) ? this.VoCong_ID : this.FLD_PID, this.Play.CharacterFullServerID);
																			goto IL_7361;
																		}
																		goto IL_7361;
																	}
																	else
																	{
																		bool flag103 = this.Cast_Skill != 1;
																		if (flag103)
																		{
																			goto IL_7361;
																		}
																		int num17 = this.FLD_PID;
																		bool flag104 = this.VoCong_ID != 0;
																		if (flag104)
																		{
																			num17 = this.VoCong_ID;
																		}
																		bool flag105 = !this.Play.List_BuffOffline_SkillID.Contains(num17);
																		if (flag105)
																		{
																			this.Play.List_BuffOffline_SkillID.Add(num17);
																			goto IL_7361;
																		}
																		goto IL_7361;
																	}
																}
															}
														}
													}
													else
													{
														bool flag106 = fld_PID <= 700203;
														if (flag106)
														{
															bool flag107 = fld_PID <= 601201;
															if (flag107)
															{
																bool flag108 = fld_PID == 501701;
																if (flag108)
																{
																	int num18 = (int)AscQigongOptionClass.Get_HieuUng_Value(354, 0);
																	players = this.Play;
																	players2 = players;
																	players2.CharactersToAddMax_HP -= num18;
																	bool flag109 = this.Play.CharactersToAddMax_HP < 0;
																	if (flag109)
																	{
																		this.Play.CharactersToAddMax_HP = 0;
																	}
																	this.Play.CapNhat_HP_MP_SP();
																	goto IL_7361;
																}
																switch (fld_PID)
																{
																case 601101:
																	this.Play.WalkingState(BitConverter.GetBytes(this.FLD_PID), 1);
																	this.Play.WalkingStatusId = 1;
																	this.Play.AppendStatusList.Remove(this.FLD_PID);
																	this.Play.StatusEffect(BitConverter.GetBytes(this.FLD_PID), 0, 0);
																	this.Play.UpdateMovementSpeed();
																	goto IL_7361;
																case 601102:
																	this.Play.WalkingState(BitConverter.GetBytes(this.FLD_PID), 1);
																	this.Play.WalkingStatusId = 1;
																	this.Play.AppendStatusList.Remove(this.FLD_PID);
																	this.Play.StatusEffect(BitConverter.GetBytes(this.FLD_PID), 0, 0);
																	this.Play.UpdateMovementSpeed();
																	goto IL_7361;
																case 601103:
																	this.Play.WalkingState(BitConverter.GetBytes(this.FLD_PID), 1);
																	this.Play.WalkingStatusId = 1;
																	this.Play.AppendStatusList.Remove(this.FLD_PID);
																	this.Play.StatusEffect(BitConverter.GetBytes(this.FLD_PID), 0, 0);
																	this.Play.UpdateMovementSpeed();
																	goto IL_7361;
																default:
																{
																	bool flag110 = fld_PID != 601201;
																	if (flag110)
																	{
																		goto IL_7361;
																	}
																	this.Play.FLD_PhuThe_HoTro_ThemVao_DoPhongNguThuocTinh = 0;
																	this.Play.CalculateCharacterEquipmentData();
																	this.Play.UpdateMartialArtsAndStatus();
																	goto IL_7361;
																}
																}
															}
															else
															{
																bool flag111 = fld_PID == 601202;
																if (flag111)
																{
																	this.Play.FLD_PhuThe_HoTro_ThemVao_VuKhiThuocTinh = 0;
																	this.Play.CalculateCharacterEquipmentData();
																	this.Play.UpdateMartialArtsAndStatus();
																	goto IL_7361;
																}
																bool flag112 = fld_PID == 700014;
																if (flag112)
																{
																	this.Play.NoKhi = false;
																	this.Play.AppendStatusList.Remove(this.FLD_PID);
																	this.Play.StatusEffect(BitConverter.GetBytes(this.FLD_PID), 0, 0);
																	bool flag113 = this.Play.KiemTraHongNguyetCuongPhongTrangThai();
																	if (flag113)
																	{
																		players = this.Play;
																		players2 = players;
																		players2.FLD_NhanVat_ThemVao_CongKich -= 150;
																		players = this.Play;
																		players2 = players;
																		players2.FLD_NhanVat_ThemVao_PhongNgu -= 150;
																	}
																	bool flag114 = this.Play.Player_Job == 3;
																	if (flag114)
																	{
																		this.Play.delFLD_ThemVaoTiLePhanTram_Attack(this.vale);
																		this.Play.delFLD_ThemVaoTiLePhanTram_PhongNgu(this.vale);
																	}
																	else
																	{
																		bool flag115 = this.Play.Player_Job == 5;
																		if (flag115)
																		{
																			this.Play.delFLD_ThemVaoTiLePhanTram_Attack(0.15);
																			this.Play.delFLD_ThemVaoTiLePhanTram_PhongNgu(0.2);
																		}
																		else
																		{
																			bool flag116 = this.Play.Player_Job == 10;
																			if (flag116)
																			{
																				this.Play.delFLD_ThemVaoTiLePhanTram_Attack(this.vale);
																				this.Play.delFLD_ThemVaoTiLePhanTram_PhongNgu(this.vale);
																				this.Play.QuyenSu_HoiTamNhatKich_UyLuc = 0.0;
																			}
																			else
																			{
																				bool flag117 = this.Play.Player_Job == 11;
																				if (flag117)
																				{
																					this.Play.delFLD_ThemVaoTiLePhanTram_Attack(0.2);
																					this.Play.CharacterIsBasicallyTheLargest_Barrier = (int)((double)this.Play.CharacterIsBasicallyTheLargest_Barrier / 1.2 + 0.5);
																					players = this.Play;
																					players2 = players;
																					players2.MaiLieuChan_ChuongLucVanDung -= this.vale;
																					this.Play.CapNhat_HP_MP_SP();
																				}
																				else
																				{
																					this.Play.delFLD_ThemVaoTiLePhanTram_PhongNgu(0.25);
																					this.Play.delFLD_ThemVaoTiLePhanTram_Attack(0.25);
																				}
																			}
																		}
																	}
																	this.Play.UpdateMartialArtsAndStatus();
																	this.Play.UpdateCharacterData(this.Play);
																	this.Play.UpdateBroadcastCharacterData();
																	goto IL_7361;
																}
																switch (fld_PID)
																{
																case 700201:
																{
																	X_Linh_Thu_Loai x_Linh_Thu_Loai = this.Play.CharacterBeast;
																	X_Linh_Thu_Loai x_Linh_Thu_Loai2 = x_Linh_Thu_Loai;
																	x_Linh_Thu_Loai2.FLD_ThemVaoTiLePhanTram_NeTranh -= 0.1;
																	x_Linh_Thu_Loai = this.Play.CharacterBeast;
																	x_Linh_Thu_Loai2 = x_Linh_Thu_Loai;
																	x_Linh_Thu_Loai2.FLD_ThemVaoTiLePhanTram_TrungDich -= 0.1;
																	this.Play.StateEffectCharacterBeast(BitConverter.GetBytes(this.FLD_PID), 0, 0);
																	this.Play.UpdateSpiritBeastMartialArtsAndStatus();
																	goto IL_7361;
																}
																case 700202:
																	this.Play.CharacterBeast.dllFLD_ThemVaoTiLePhanTram_Attack(0.1);
																	this.Play.StateEffectCharacterBeast(BitConverter.GetBytes(this.FLD_PID), 0, 0);
																	this.Play.UpdateSpiritBeastMartialArtsAndStatus();
																	goto IL_7361;
																case 700203:
																	this.Play.CharacterBeast.dllFLD_ThemVaoTiLePhanTram_PhongNgu(0.1);
																	this.Play.StateEffectCharacterBeast(BitConverter.GetBytes(this.FLD_PID), 0, 0);
																	this.Play.UpdateSpiritBeastMartialArtsAndStatus();
																	goto IL_7361;
																default:
																	goto IL_7361;
																}
															}
														}
														else
														{
															bool flag118 = fld_PID <= 700314;
															if (flag118)
															{
																bool flag119 = fld_PID == 700291;
																if (flag119)
																{
																	this.Play.ToiCuongHongDiem_ThemVao_PhongNgu = 0;
																	this.Play.UpdateMartialArtsAndStatus();
																	goto IL_7361;
																}
																switch (fld_PID)
																{
																case 700301:
																{
																	X_Linh_Thu_Loai x_Linh_Thu_Loai3 = this.Play.CharacterBeast;
																	X_Linh_Thu_Loai x_Linh_Thu_Loai2 = x_Linh_Thu_Loai3;
																	x_Linh_Thu_Loai2.FLD_ThemVaoTiLePhanTram_HPCaoNhat -= 0.1;
																	x_Linh_Thu_Loai3 = this.Play.CharacterBeast;
																	x_Linh_Thu_Loai2 = x_Linh_Thu_Loai3;
																	x_Linh_Thu_Loai2.FLD_ThemVaoTiLePhanTram_MPCaoNhat -= 0.1;
																	this.Play.StateEffectCharacterBeast(BitConverter.GetBytes(this.FLD_PID), 0, 0);
																	this.Play.UpdateSpiritBeastHP_MP_SP();
																	goto IL_7361;
																}
																case 700302:
																{
																	X_Linh_Thu_Loai characterBeast = this.Play.CharacterBeast;
																	X_Linh_Thu_Loai x_Linh_Thu_Loai2 = characterBeast;
																	x_Linh_Thu_Loai2.FLD_SpiritBeast_LucCongKichVoCongGiaTang_TiLePhanTram -= 0.1;
																	this.Play.StateEffectCharacterBeast(BitConverter.GetBytes(this.FLD_PID), 0, 0);
																	goto IL_7361;
																}
																case 700303:
																{
																	X_Linh_Thu_Loai characterBeast2 = this.Play.CharacterBeast;
																	X_Linh_Thu_Loai x_Linh_Thu_Loai2 = characterBeast2;
																	x_Linh_Thu_Loai2.FLD_SpiritBeast_VoCong_LucPhongNgu_GiaTangTiLePhanTram -= 0.1;
																	this.Play.StateEffectCharacterBeast(BitConverter.GetBytes(this.FLD_PID), 0, 0);
																	goto IL_7361;
																}
																default:
																	switch (fld_PID)
																	{
																	case 700310:
																	{
																		AscQigongOptionClass qigongOption_byPID = AscQigongOptionClass.GetQigongOption_byPID(310);
																		this.Play.AppendStatusList.Remove(this.FLD_PID);
																		this.Play.delFLD_ThemVaoTiLePhanTram_PhongNgu(qigongOption_byPID.FLD_Hieuqua1 / 100.0);
																		players = this.Play;
																		players2 = players;
																		players2.FLD_NhanVat_KhiCong_LucCongKichVoCongGiaTang_TiLePhanTram -= qigongOption_byPID.FLD_Hieuqua2 / 100.0;
																		bool flag120 = this.Play.FLD_NhanVat_KhiCong_LucCongKichVoCongGiaTang_TiLePhanTram < 0.0;
																		if (flag120)
																		{
																			this.Play.FLD_NhanVat_KhiCong_LucCongKichVoCongGiaTang_TiLePhanTram = 0.0;
																		}
																		this.Play.UpdateMartialArtsAndStatus();
																		goto IL_7361;
																	}
																	case 700311:
																	case 700312:
																		goto IL_7361;
																	case 700313:
																	{
																		bool noKhi = this.Play.NoKhi;
																		if (noKhi)
																		{
																			players = this.Play;
																			players2 = players;
																			players2.FLD_NhanVat_ThemVao_CongKich -= 150;
																			players = this.Play;
																			players2 = players;
																			players2.FLD_NhanVat_ThemVao_PhongNgu -= 150;
																			this.Play.UpdateMartialArtsAndStatus();
																			goto IL_7361;
																		}
																		goto IL_7361;
																	}
																	case 700314:
																		this.Play.AppendStatusList.Remove(this.FLD_PID);
																		this.Play.UpdateCharacterData(this.Play);
																		this.Play.UpdateBroadcastCharacterData();
																		goto IL_7361;
																	default:
																		goto IL_7361;
																	}
                                                                        //break;// bỏ break kiem tra dong nay
                                                                }
                                                            }
															else
															{
																bool flag121 = fld_PID <= 700344;
																if (flag121)
																{
																	bool flag122 = fld_PID == 700343;
																	if (flag122)
																	{
																		this.Play.NoKhi = false;
																		this.Play.AppendStatusList.Remove(this.FLD_PID);
																		this.Play.delFLD_ThemVaoTiLePhanTram_PhongNgu(0.25);
																		this.Play.delFLD_ThemVaoTiLePhanTram_Attack(0.25);
																		this.Play.StatusEffect(BitConverter.GetBytes(700014), 0, 0);
																		this.Play.UpdateCharacterData(this.Play);
																		this.Play.UpdateBroadcastCharacterData();
																		this.Play.UpdateMartialArtsAndStatus();
																		goto IL_7361;
																	}
																	bool flag123 = fld_PID != 700344;
																	if (flag123)
																	{
																		goto IL_7361;
																	}
																	this.Play.AppendStatusList.Remove(this.FLD_PID);
																	this.Play.addFLD_ThemVaoTiLePhanTram_PhongNgu(0.15);
																	this.Play.UpdateMartialArtsAndStatus();
																	this.Play.UpdateCharacterData(this.Play);
																	this.Play.UpdateBroadcastCharacterData();
																	goto IL_7361;
																}
																else
																{
																	bool flag124 = fld_PID == 700350;
																	if (flag124)
																	{
																		this.Play.AppendStatusList.Remove(this.FLD_PID);
																		this.Play.delFLD_ThemVaoTiLePhanTram_PhongNgu(0.2);
																		this.Play.UpdateMartialArtsAndStatus();
																		goto IL_7361;
																	}
																	switch (fld_PID)
																	{
																	case 700401:
																		this.Play.WalkingStateCharacterSpiritBeast(BitConverter.GetBytes(this.FLD_PID), 1);
																		this.Play.StateEffectCharacterBeast(BitConverter.GetBytes(this.FLD_PID), 0, 300000);
																		goto IL_7361;
																	case 700402:
																		this.Play.WalkingStateCharacterSpiritBeast(BitConverter.GetBytes(this.FLD_PID), 1);
																		this.Play.StateEffectCharacterBeast(BitConverter.GetBytes(this.FLD_PID), 0, 300000);
																		goto IL_7361;
																	case 700403:
																		this.Play.WalkingStateCharacterSpiritBeast(BitConverter.GetBytes(this.FLD_PID), 1);
																		this.Play.StateEffectCharacterBeast(BitConverter.GetBytes(this.FLD_PID), 0, 300000);
																		goto IL_7361;
																	default:
																		goto IL_7361;
																	}
																}
															}
														}
													}
												}
												else
												{
													bool flag125 = fld_PID <= 1001303;
													if (flag125)
													{
														bool flag126 = fld_PID <= 801201;
														if (flag126)
														{
															bool flag127 = fld_PID <= 700612;
															if (flag127)
															{
																bool flag128 = fld_PID == 700603;
																if (flag128)
																{
																	players = this.Play;
																	players2 = players;
																	players2.FLD_NhanVat_ThemVao_CongKich -= 100;
																	players = this.Play;
																	players2 = players;
																	players2.FLD_NhanVat_ThemVao_PhongNgu -= 100;
																	players = this.Play;
																	players2 = players;
																	players2.CharactersToAddMax_HP -= 1000;
																	players = this.Play;
																	players2 = players;
																	players2.CharactersToAddMax_MP -= 1000;
																	this.Play.CapNhat_HP_MP_SP();
																	this.Play.UpdateMartialArtsAndStatus();
																	goto IL_7361;
																}
																bool flag129 = fld_PID == 700604;
																if (flag129)
																{
																	players = this.Play;
																	players2 = players;
																	players2.FLD_ThemVaoAiHongPhienDa_GioiHanHPCaoNhat += 0.15;
																	this.Play.AppendStatusList.Remove(this.FLD_PID);
																	this.Play.UpdateCharacterData(this.Play);
																	this.Play.UpdateBroadcastCharacterData();
																	this.Play.CapNhat_HP_MP_SP();
																	goto IL_7361;
																}
																bool flag130 = fld_PID != 700612;
																if (flag130)
																{
																	goto IL_7361;
																}
																this.Play.AppendStatusList.Remove(this.FLD_PID);
																this.Play.ThanNu_KCTT3_ThemVao_ULPT = 0.0;
																this.Play.UpdateMartialArtsAndStatus();
																this.Play.UpdateCharacterData(this.Play);
																this.Play.UpdateBroadcastCharacterData();
																goto IL_7361;
															}
															else
															{
																bool flag131 = fld_PID == 700662;
																if (flag131)
																{
																	this.Play.ToiCuongPhacDiem_ThemVao_CongKich = 0;
																	this.Play.UpdateMartialArtsAndStatus();
																	goto IL_7361;
																}
																bool flag132 = fld_PID == 700667;
																if (flag132)
																{
																	this.Play.AppendStatusList.Remove(this.FLD_PID);
																	this.Play.UpdateCharacterData(this.Play);
																	this.Play.UpdateBroadcastCharacterData();
																	goto IL_7361;
																}
																bool flag133 = fld_PID != 801201;
																if (flag133)
																{
																	goto IL_7361;
																}
																this.Play.FLD_CongKichTocDo = 100;
																this.Play.UpdateMartialArtsAndStatus();
																this.Play.Update_CongKichTocDo();
																bool flag134 = !this.Play.List_BuffOffline_SkillID.Contains(this.FLD_PID);
																if (flag134)
																{
																	this.Play.List_BuffOffline_SkillID.Add(this.FLD_PID);
																	goto IL_7361;
																}
																goto IL_7361;
															}
														}
														else
														{
															bool flag135 = fld_PID <= 1001101;
															if (flag135)
															{
																bool flag136 = fld_PID == 801302;
																if (flag136)
																{
																	this.Play.addFLD_ThemVaoTiLePhanTram_PhongNgu(0.2);
																	players = this.Play;
																	players2 = players;
																	players2.FLD_NhanVat_ThemVaoTiLePhanTram_NeTranh -= 1.0;
																	bool flag137 = this.Play.FLD_NhanVat_ThemVaoTiLePhanTram_NeTranh < 0.0;
																	if (flag137)
																	{
																		this.Play.FLD_NhanVat_ThemVaoTiLePhanTram_NeTranh = 0.0;
																	}
																	this.Play.UpdateMartialArtsAndStatus();
																	this.Play.Update_CongKichTocDo();
																	goto IL_7361;
																}
																switch (fld_PID)
																{
																case 900401:
																	this.Play.CamSu_TrangThai = 0;
																	this.Play.AppendStatusList.Remove(900401);
																	this.Play.UpdateCharacterData(this.Play);
																	this.Play.StatusEffect(BitConverter.GetBytes(900401), 0, 0);
																	goto IL_7361;
																case 900402:
																	this.Play.CamSu_TrangThai = 0;
																	this.Play.AppendStatusList.Remove(900402);
																	this.Play.UpdateCharacterData(this.Play);
																	this.Play.StatusEffect(BitConverter.GetBytes(900402), 0, 0);
																	goto IL_7361;
																case 900403:
																	this.Play.CamSu_TrangThai = 0;
																	this.Play.AppendStatusList.Remove(900403);
																	this.Play.UpdateCharacterData(this.Play);
																	this.Play.StatusEffect(BitConverter.GetBytes(900403), 0, 0);
																	goto IL_7361;
																default:
																{
																	bool flag138 = fld_PID != 1001101;
																	if (flag138)
																	{
																		goto IL_7361;
																	}
																	this.Play.WalkingState(BitConverter.GetBytes(this.FLD_PID), 1);
																	this.Play.WalkingStatusId = 1;
																	this.Play.AppendStatusList.Remove(this.FLD_PID);
																	this.Play.StatusEffect(BitConverter.GetBytes(this.FLD_PID), 0, 0);
																	this.Play.UpdateMovementSpeed();
																	goto IL_7361;
																}
																}
															}
															else
															{
																bool flag139 = fld_PID <= 1001201;
																if (flag139)
																{
																	bool flag140 = fld_PID == 1001102;
																	if (flag140)
																	{
																		this.Play.WalkingState(BitConverter.GetBytes(this.FLD_PID), 1);
																		this.Play.WalkingStatusId = 1;
																		this.Play.AppendStatusList.Remove(this.FLD_PID);
																		this.Play.StatusEffect(BitConverter.GetBytes(this.FLD_PID), 0, 0);
																		this.Play.UpdateMovementSpeed();
																		goto IL_7361;
																	}
																	bool flag141 = fld_PID != 1001201;
																	if (flag141)
																	{
																		goto IL_7361;
																	}
																	bool addState = this.Play.GetAddState(1001101);
																	if (addState)
																	{
																		this.Play.WalkingStatusId = 6;
																		this.Play.WalkingState(BitConverter.GetBytes(1001101), 6);
																		this.Play.TocDoDiChuyen_Max = 78f;
																	}
																	else
																	{
																		bool addState2 = this.Play.GetAddState(1001102);
																		if (addState2)
																		{
																			this.Play.WalkingStatusId = 7;
																			this.Play.WalkingState(BitConverter.GetBytes(1001102), 7);
																			this.Play.TocDoDiChuyen_Max = 90f;
																		}
																		else
																		{
																			this.Play.WalkingStatusId = 1;
																			this.Play.WalkingState(BitConverter.GetBytes(1001101), 1);
																			this.Play.TocDoDiChuyen_Max = 50f;
																			this.Play.UpdateMovementSpeed();
																		}
																	}
																	this.Play.StatusEffect(BitConverter.GetBytes(this.FLD_PID), 0, 0);
																	goto IL_7361;
																}
																else
																{
																	bool flag142 = fld_PID == 1001202;
																	if (flag142)
																	{
																		bool addState3 = this.Play.GetAddState(1001101);
																		if (addState3)
																		{
																			this.Play.WalkingStatusId = 6;
																			this.Play.WalkingState(BitConverter.GetBytes(1001101), 6);
																			this.Play.TocDoDiChuyen_Max = 78f;
																		}
																		else
																		{
																			bool addState4 = this.Play.GetAddState(1001102);
																			if (addState4)
																			{
																				this.Play.WalkingStatusId = 7;
																				this.Play.WalkingState(BitConverter.GetBytes(1001102), 7);
																				this.Play.TocDoDiChuyen_Max = 90f;
																			}
																			else
																			{
																				this.Play.WalkingStatusId = 1;
																				this.Play.WalkingState(BitConverter.GetBytes(1001101), 1);
																				this.Play.TocDoDiChuyen_Max = 50f;
																			}
																		}
																		this.Play.StatusEffect(BitConverter.GetBytes(this.FLD_PID), 0, 0);
																		goto IL_7361;
																	}
																	switch (fld_PID)
																	{
																	case 1001301:
																	{
																		players = this.Play;
																		players2 = players;
																		players2.FLD_NhanVat_LucCongKichVoCongGiaTang_TiLePhanTram -= 0.05;
																		bool flag143 = this.Play.FLD_NhanVat_LucCongKichVoCongGiaTang_TiLePhanTram < 0.0;
																		if (flag143)
																		{
																			this.Play.FLD_NhanVat_LucCongKichVoCongGiaTang_TiLePhanTram = 0.0;
																		}
																		this.Play.UpdateMartialArtsAndStatus();
																		goto IL_7361;
																	}
																	case 1001302:
																	{
																		players = this.Play;
																		players2 = players;
																		players2.FLD_NhanVat_LucCongKichVoCongGiaTang_TiLePhanTram -= 0.1;
																		bool flag144 = this.Play.FLD_NhanVat_LucCongKichVoCongGiaTang_TiLePhanTram < 0.0;
																		if (flag144)
																		{
																			this.Play.FLD_NhanVat_LucCongKichVoCongGiaTang_TiLePhanTram = 0.0;
																		}
																		this.Play.UpdateMartialArtsAndStatus();
																		goto IL_7361;
																	}
																	case 1001303:
																	{
																		players = this.Play;
																		players2 = players;
																		players2.FLD_NhanVat_LucCongKichVoCongGiaTang_TiLePhanTram -= 0.15;
																		bool flag145 = this.Play.FLD_NhanVat_LucCongKichVoCongGiaTang_TiLePhanTram < 0.0;
																		if (flag145)
																		{
																			this.Play.FLD_NhanVat_LucCongKichVoCongGiaTang_TiLePhanTram = 0.0;
																		}
																		this.Play.UpdateMartialArtsAndStatus();
																		goto IL_7361;
																	}
																	default:
																		goto IL_7361;
																	}
																}
															}
														}
													}
													else
													{
														bool flag146 = fld_PID <= 9000120;
														if (flag146)
														{
															bool flag147 = fld_PID <= 9000088;
															if (flag147)
															{
																bool flag148 = fld_PID == 2001301;
																if (flag148)
																{
																	this.Play.delFLD_ThemVaoTiLePhanTram_Attack(0.03);
																	this.Play.UpdateMartialArtsAndStatus();
																	goto IL_7361;
																}
																bool flag149 = fld_PID == 9000085;
																if (flag149)
																{
																	goto IL_733A;
																}
																bool flag150 = fld_PID != 9000088;
																if (flag150)
																{
																	goto IL_7361;
																}
															}
															else
															{
																bool flag151 = fld_PID != 9000104 && fld_PID != 9000105;
																if (flag151)
																{
																	bool flag152 = fld_PID != 9000120;
																	if (flag152)
																	{
																		goto IL_7361;
																	}
																	goto IL_733A;
																}
															}
														}
														else
														{
															bool flag153 = fld_PID <= 9000145;
															if (flag153)
															{
																bool flag154 = fld_PID == 9000121;
																if (flag154)
																{
																	goto IL_733A;
																}
																bool flag155 = fld_PID != 9000144 && fld_PID != 9000145;
																if (flag155)
																{
																	goto IL_7361;
																}
															}
															else
															{
																bool flag156 = fld_PID <= 9000317;
																if (flag156)
																{
																	switch (fld_PID)
																	{
																	case 9000165:
																	case 9000166:
																		goto IL_733A;
																	case 9000167:
																		goto IL_7361;
																	case 9000168:
																		break;
																	default:
																	{
																		bool flag157 = fld_PID != 9000317;
																		if (flag157)
																		{
																			goto IL_7361;
																		}
																		goto IL_733A;
																	}
																	}
																}
																else
																{
																	bool flag158 = fld_PID == 9001207;
																	if (flag158)
																	{
																		goto IL_733A;
																	}
																	switch (fld_PID)
																	{
																	case 9001211:
																	case 9001215:
																		goto IL_733A;
																	case 9001212:
																	case 9001213:
																		goto IL_7361;
																	case 9001214:
																		break;
																	default:
																		goto IL_7361;
																	}
																}
															}
														}
													}
												}
											}
											else
											{
												bool flag159 = fld_PID > 1000000816;
												if (flag159)
												{
													bool flag160 = fld_PID <= 1008000252;
													if (flag160)
													{
														bool flag161 = fld_PID <= 1008000054;
														if (flag161)
														{
															bool flag162 = fld_PID <= 1007000007;
															if (flag162)
															{
																switch (fld_PID)
																{
																case 1000000830:
																{
																	players = this.Play;
																	players2 = players;
																	players2.CharactersToAddMax_HP -= 100;
																	bool flag163 = this.Play.NhanVat_HP > this.Play.CharacterMax_HP;
																	if (flag163)
																	{
																		this.Play.NhanVat_HP = this.Play.CharacterMax_HP;
																	}
																	this.Play.CapNhat_HP_MP_SP();
																	goto IL_7361;
																}
																case 1000000831:
																{
																	players = this.Play;
																	players2 = players;
																	players2.CharactersToAddMax_HP -= 50;
																	bool flag164 = this.Play.NhanVat_HP > this.Play.CharacterMax_HP;
																	if (flag164)
																	{
																		this.Play.NhanVat_HP = this.Play.CharacterMax_HP;
																	}
																	this.Play.CapNhat_HP_MP_SP();
																	goto IL_7361;
																}
																case 1000000832:
																{
																	players = this.Play;
																	players2 = players;
																	players2.CharactersToAddMax_HP -= 100;
																	players = this.Play;
																	players2 = players;
																	players2.CharactersToAddMax_HP -= 100;
																	bool flag165 = this.Play.NhanVat_HP > this.Play.CharacterMax_HP;
																	if (flag165)
																	{
																		this.Play.NhanVat_HP = this.Play.CharacterMax_HP;
																	}
																	bool flag166 = this.Play.NhanVat_MP > this.Play.CharacterMax_MP;
																	if (flag166)
																	{
																		this.Play.NhanVat_MP = this.Play.CharacterMax_MP;
																	}
																	this.Play.CapNhat_HP_MP_SP();
																	goto IL_7361;
																}
																case 1000000833:
																case 1000000834:
																	goto IL_7361;
																case 1000000835:
																{
																	players = this.Play;
																	players2 = players;
																	players2.FLD_ThemVaoTiLePhanTram_MPCaoNhat -= 0.05;
																	bool flag167 = this.Play.NhanVat_HP > this.Play.CharacterMax_HP;
																	if (flag167)
																	{
																		this.Play.NhanVat_HP = this.Play.CharacterMax_HP;
																	}
																	this.Play.CapNhat_HP_MP_SP();
																	goto IL_7361;
																}
																case 1000000836:
																{
																	players = this.Play;
																	players2 = players;
																	players2.FLD_ThemVaoTiLePhanTram_HPCaoNhat -= 0.05;
																	bool flag168 = this.Play.NhanVat_HP > this.Play.CharacterMax_HP;
																	if (flag168)
																	{
																		this.Play.NhanVat_HP = this.Play.CharacterMax_HP;
																	}
																	this.Play.CapNhat_HP_MP_SP();
																	goto IL_7361;
																}
																default:
																{
																	int num19 = fld_PID;
																	int num20 = num19;
																	if (num20 - 1000000891 > 2)
																	{
																		switch (fld_PID)
																		{
																		case 1007000005:
																		{
																			players = this.Play;
																			players2 = players;
																			players2.CharactersToAddMax_HP -= 300;
																			bool flag169 = this.Play.NhanVat_HP > this.Play.CharacterMax_HP;
																			if (flag169)
																			{
																				this.Play.NhanVat_HP = this.Play.CharacterMax_HP;
																			}
																			this.Play.CapNhat_HP_MP_SP();
																			goto IL_7361;
																		}
																		case 1007000006:
																		{
																			players = this.Play;
																			players2 = players;
																			players2.CharactersToAddMax_HP -= 500;
																			bool flag170 = this.Play.NhanVat_HP > this.Play.CharacterMax_HP;
																			if (flag170)
																			{
																				this.Play.NhanVat_HP = this.Play.CharacterMax_HP;
																			}
																			this.Play.CapNhat_HP_MP_SP();
																			goto IL_7361;
																		}
																		case 1007000007:
																		{
																			players = this.Play;
																			players2 = players;
																			players2.CharactersToAddMax_HP -= 700;
																			bool flag171 = this.Play.NhanVat_HP > this.Play.CharacterMax_HP;
																			if (flag171)
																			{
																				this.Play.NhanVat_HP = this.Play.CharacterMax_HP;
																			}
																			this.Play.CapNhat_HP_MP_SP();
																			goto IL_7361;
																		}
																		default:
																			goto IL_7361;
																		}
																	}
																	break;
																}
																}
															}
															else
															{
																switch (fld_PID)
																{
																case 1008000016:
																	this.Play.delFLD_ThemVaoTiLePhanTram_Attack(0.1);
																	this.Play.UpdateMartialArtsAndStatus();
																	goto IL_7361;
																case 1008000017:
																	this.Play.delFLD_ThemVaoTiLePhanTram_PhongNgu(0.1);
																	this.Play.UpdateMartialArtsAndStatus();
																	goto IL_7361;
																case 1008000018:
																	this.Play.delFLD_TrangBi_ThemVao_VuKhi_CuongHoa(2);
																	this.Play.AppendStatusList.Remove(this.FLD_PID);
																	num = 1;
																	this.Play.CalculateCharacterEquipmentData();
																	num = 2;
																	this.Play.UpdateMartialArtsAndStatus();
																	num = 3;
																	goto IL_7361;
																case 1008000019:
																	num = 4;
																	this.Play.delFLD_TrangBi_ThemVao_DoPhongNgu_CuongHoa(1);
																	this.Play.AppendStatusList.Remove(this.FLD_PID);
																	num = 5;
																	this.Play.CalculateCharacterEquipmentData();
																	num = 6;
																	this.Play.UpdateMartialArtsAndStatus();
																	num = 7;
																	goto IL_7361;
																default:
																{
																	bool flag172 = fld_PID == 1008000053;
																	if (flag172)
																	{
																		players = this.Play;
																		players2 = players;
																		players2.FLD_NhanVat_LucCongKichVoCongGiaTang_TiLePhanTram -= 0.1;
																		bool flag173 = this.Play.FLD_NhanVat_LucCongKichVoCongGiaTang_TiLePhanTram < 0.0;
																		if (flag173)
																		{
																			this.Play.FLD_NhanVat_LucCongKichVoCongGiaTang_TiLePhanTram = 0.0;
																		}
																		this.Play.UpdateMartialArtsAndStatus();
																		goto IL_7361;
																	}
																	bool flag174 = fld_PID != 1008000054;
																	if (flag174)
																	{
																		goto IL_7361;
																	}
																	players = this.Play;
																	players2 = players;
																	players2.FLD_NhanVat_VoCong_LucPhongNgu_GiaTangTiLePhanTram -= 0.1;
																	bool flag175 = this.Play.FLD_NhanVat_VoCong_LucPhongNgu_GiaTangTiLePhanTram < 0.0;
																	if (flag175)
																	{
																		this.Play.FLD_NhanVat_VoCong_LucPhongNgu_GiaTangTiLePhanTram = 0.0;
																	}
																	this.Play.UpdateMartialArtsAndStatus();
																	goto IL_7361;
																}
																}
															}
														}
														else
														{
															bool flag176 = fld_PID <= 1008000183;
															if (flag176)
															{
																switch (fld_PID)
																{
																case 1008000095:
																{
																	players = this.Play;
																	players2 = players;
																	players2.FLD_NhanVat_ThemVao_PhanTramKinhNghiem -= 0.2;
																	bool flag177 = this.Play.FLD_NhanVat_ThemVao_PhanTramKinhNghiem < 0.0;
																	if (flag177)
																	{
																		this.Play.FLD_NhanVat_ThemVao_PhanTramKinhNghiem = 0.0;
																		goto IL_7361;
																	}
																	goto IL_7361;
																}
																case 1008000096:
																{
																	players = this.Play;
																	players2 = players;
																	players2.FLD_NhanVat_ThemVao_PhanTramKinhNghiem -= 0.3;
																	bool flag178 = this.Play.FLD_NhanVat_ThemVao_PhanTramKinhNghiem < 0.0;
																	if (flag178)
																	{
																		this.Play.FLD_NhanVat_ThemVao_PhanTramKinhNghiem = 0.0;
																		goto IL_7361;
																	}
																	goto IL_7361;
																}
																case 1008000097:
																{
																	players = this.Play;
																	players2 = players;
																	players2.FLD_NhanVat_ThemVao_PhanTramKinhNghiem -= 0.4;
																	bool flag179 = this.Play.FLD_NhanVat_ThemVao_PhanTramKinhNghiem < 0.0;
																	if (flag179)
																	{
																		this.Play.FLD_NhanVat_ThemVao_PhanTramKinhNghiem = 0.0;
																		goto IL_7361;
																	}
																	goto IL_7361;
																}
																default:
																{
																	bool flag180 = fld_PID == 1008000156;
																	if (flag180)
																	{
																		this.Play.AppendStatusList.Remove(1008000156);
																		players = this.Play;
																		players2 = players;
																		players2.CharactersToAddMax_HP -= 300;
																		bool flag181 = this.Play.CharactersToAddMax_HP < 0;
																		if (flag181)
																		{
																			this.Play.CharactersToAddMax_HP = 0;
																		}
																		bool flag182 = this.Play.NhanVat_HP > this.Play.CharacterMax_HP;
																		if (flag182)
																		{
																			this.Play.NhanVat_HP = this.Play.CharacterMax_HP;
																		}
																		this.Play.CapNhat_HP_MP_SP();
																		this.Play.UpdateCharacterData(this.Play);
																		this.Play.UpdateBroadcastCharacterData();
																		goto IL_7361;
																	}
																	bool flag183 = fld_PID != 1008000183;
																	if (flag183)
																	{
																		goto IL_7361;
																	}
																	this.Play.AppendStatusList.Remove(1008000183);
																	players = this.Play;
																	players2 = players;
																	players2.CharactersToAddMax_HP -= 300;
																	bool flag184 = this.Play.CharactersToAddMax_HP < 0;
																	if (flag184)
																	{
																		this.Play.CharactersToAddMax_HP = 0;
																	}
																	this.Play.delFLD_ThemVaoTiLePhanTram_PhongNgu(0.05);
																	bool flag185 = this.Play.NhanVat_HP > this.Play.CharacterMax_HP;
																	if (flag185)
																	{
																		this.Play.NhanVat_HP = this.Play.CharacterMax_HP;
																	}
																	this.Play.CapNhat_HP_MP_SP();
																	this.Play.UpdateMartialArtsAndStatus();
																	this.Play.UpdateCharacterData(this.Play);
																	this.Play.UpdateBroadcastCharacterData();
																	goto IL_7361;
																}
																}
															}
															else
															{
																bool flag186 = fld_PID <= 1008000188;
																if (flag186)
																{
																	bool flag187 = fld_PID == 1008000187;
																	if (flag187)
																	{
																		this.Play.AppendStatusList.Remove(1008000187);
																		players = this.Play;
																		players2 = players;
																		players2.CharactersToAddMax_HP -= 300;
																		bool flag188 = this.Play.CharactersToAddMax_HP < 0;
																		if (flag188)
																		{
																			this.Play.CharactersToAddMax_HP = 0;
																		}
																		players = this.Play;
																		int num21 = players.FLD_NhanVat_ThemVao_KhiCong - 1;
																		players.FLD_NhanVat_ThemVao_KhiCong = num21;
																		bool flag189 = this.Play.FLD_NhanVat_ThemVao_KhiCong < 0;
																		if (flag189)
																		{
																			this.Play.FLD_NhanVat_ThemVao_KhiCong = 0;
																		}
																		bool flag190 = this.Play.NhanVat_HP > this.Play.CharacterMax_HP;
																		if (flag190)
																		{
																			this.Play.NhanVat_HP = this.Play.CharacterMax_HP;
																		}
																		this.Play.UpdateKhiCong();
																		this.Play.UpdateMartialArtsAndStatus();
																		this.Play.UpdateCharacterData(this.Play);
																		this.Play.UpdateBroadcastCharacterData();
																		this.Play.CapNhat_HP_MP_SP();
																		goto IL_7361;
																	}
																	bool flag191 = fld_PID != 1008000188;
																	if (flag191)
																	{
																		goto IL_7361;
																	}
																	this.Play.AppendStatusList.Remove(1008000188);
																	this.Play.delFLD_ThemVaoTiLePhanTram_Attack(0.15);
																	this.Play.delFLD_ThemVaoTiLePhanTram_PhongNgu(0.15);
																	players = this.Play;
																	players2 = players;
																	players2.CharactersToAddMax_HP -= 300;
																	bool flag192 = this.Play.CharactersToAddMax_HP < 0;
																	if (flag192)
																	{
																		this.Play.CharactersToAddMax_HP = 0;
																	}
																	players = this.Play;
																	players2 = players;
																	players2.CharactersToAddMax_MP -= 300;
																	bool flag193 = this.Play.CharactersToAddMax_MP < 0;
																	if (flag193)
																	{
																		this.Play.CharactersToAddMax_MP = 0;
																	}
																	players = this.Play;
																	players2 = players;
																	players2.FLD_NhanVat_ThemVao_PhanTramKinhNghiem -= 0.1;
																	bool flag194 = this.Play.FLD_NhanVat_ThemVao_PhanTramKinhNghiem < 0.0;
																	if (flag194)
																	{
																		this.Play.FLD_NhanVat_ThemVao_PhanTramKinhNghiem = 0.0;
																	}
																	bool flag195 = this.Play.NhanVat_HP > this.Play.CharacterMax_HP;
																	if (flag195)
																	{
																		this.Play.NhanVat_HP = this.Play.CharacterMax_HP;
																	}
																	this.Play.CapNhat_HP_MP_SP();
																	this.Play.UpdateMartialArtsAndStatus();
																	this.Play.UpdateCharacterData(this.Play);
																	this.Play.UpdateBroadcastCharacterData();
																	goto IL_7361;
																}
																else
																{
																	bool flag196 = fld_PID == 1008000195;
																	if (flag196)
																	{
																		this.Play.AppendStatusList.Remove(1008000195);
																		players = this.Play;
																		players2 = players;
																		players2.CharactersToAddMax_HP -= 300;
																		bool flag197 = this.Play.CharactersToAddMax_HP < 0;
																		if (flag197)
																		{
																			this.Play.CharactersToAddMax_HP = 0;
																		}
																		this.Play.delFLD_ThemVaoTiLePhanTram_PhongNgu(0.05);
																		players = this.Play;
																		int num22 = players.FLD_NhanVat_ThemVao_KhiCong - 1;
																		players.FLD_NhanVat_ThemVao_KhiCong = num22;
																		bool flag198 = this.Play.FLD_NhanVat_ThemVao_KhiCong < 0;
																		if (flag198)
																		{
																			this.Play.FLD_NhanVat_ThemVao_KhiCong = 0;
																		}
																		bool flag199 = this.Play.NhanVat_HP > this.Play.CharacterMax_HP;
																		if (flag199)
																		{
																			this.Play.NhanVat_HP = this.Play.CharacterMax_HP;
																		}
																		this.Play.UpdateKhiCong();
																		this.Play.CapNhat_HP_MP_SP();
																		this.Play.UpdateMartialArtsAndStatus();
																		this.Play.UpdateCharacterData(this.Play);
																		this.Play.UpdateBroadcastCharacterData();
																		goto IL_7361;
																	}
																	switch (fld_PID)
																	{
																	case 1008000232:
																	{
																		this.Play.AppendStatusList.Remove(1008000232);
																		players = this.Play;
																		players2 = players;
																		players2.CharactersToAddMax_HP -= 300;
																		bool flag200 = this.Play.CharactersToAddMax_HP < 0;
																		if (flag200)
																		{
																			this.Play.CharactersToAddMax_HP = 0;
																		}
																		players = this.Play;
																		players2 = players;
																		players2.FLD_NhanVat_ThemVao_PhanTramKinhNghiem -= 0.1;
																		bool flag201 = this.Play.FLD_NhanVat_ThemVao_PhanTramKinhNghiem < 0.0;
																		if (flag201)
																		{
																			this.Play.FLD_NhanVat_ThemVao_PhanTramKinhNghiem = 0.0;
																		}
																		players = this.Play;
																		players2 = players;
																		players2.FLD_NhanVat_ThemVao_ThuHoachDuocTienTrongGame_TiLePhanTram -= 0.4;
																		bool flag202 = this.Play.FLD_NhanVat_ThemVao_ThuHoachDuocTienTrongGame_TiLePhanTram < 0.0;
																		if (flag202)
																		{
																			this.Play.FLD_NhanVat_ThemVao_ThuHoachDuocTienTrongGame_TiLePhanTram = 0.0;
																		}
																		players = this.Play;
																		players2 = players;
																		players2.FLD_NhanVat_ThemVao_XacXuatRotVatPham_TiLePhanTram -= 0.2;
																		bool flag203 = this.Play.FLD_NhanVat_ThemVao_XacXuatRotVatPham_TiLePhanTram < 0.0;
																		if (flag203)
																		{
																			this.Play.FLD_NhanVat_ThemVao_XacXuatRotVatPham_TiLePhanTram = 0.0;
																		}
																		bool flag204 = this.Play.FLD_NhanVat_ThemVao_PhanTramKinhNghiem < 0.0;
																		if (flag204)
																		{
																			this.Play.FLD_NhanVat_ThemVao_PhanTramKinhNghiem = 0.0;
																		}
																		bool flag205 = this.Play.NhanVat_HP > this.Play.CharacterMax_HP;
																		if (flag205)
																		{
																			this.Play.NhanVat_HP = this.Play.CharacterMax_HP;
																		}
																		this.Play.CapNhat_HP_MP_SP();
																		this.Play.UpdateCharacterData(this.Play);
																		this.Play.UpdateBroadcastCharacterData();
																		goto IL_7361;
																	}
																	case 1008000233:
																	case 1008000234:
																	case 1008000235:
																	case 1008000236:
																	case 1008000237:
																	case 1008000238:
																	case 1008000244:
																	case 1008000246:
																	case 1008000247:
																	case 1008000249:
																		goto IL_7361;
																	case 1008000239:
																	{
																		players = this.Play;
																		players2 = players;
																		players2.FLD_NhanVat_ThemVao_PhanTramKinhNghiem -= 1.0;
																		bool flag206 = this.Play.FLD_NhanVat_ThemVao_PhanTramKinhNghiem < 0.0;
																		if (flag206)
																		{
																			this.Play.FLD_NhanVat_ThemVao_PhanTramKinhNghiem = 0.0;
																			goto IL_7361;
																		}
																		goto IL_7361;
																	}
																	case 1008000240:
																	{
																		players = this.Play;
																		players2 = players;
																		players2.FLD_NhanVat_ThemVao_PhanTramKinhNghiem -= 0.05;
																		bool flag207 = this.Play.FLD_NhanVat_ThemVao_PhanTramKinhNghiem < 0.0;
																		if (flag207)
																		{
																			this.Play.FLD_NhanVat_ThemVao_PhanTramKinhNghiem = 0.0;
																		}
																		players = this.Play;
																		players2 = players;
																		players2.FLD_NhanVat_ThemVao_CongKich -= 30;
																		bool flag208 = this.Play.FLD_NhanVat_ThemVao_CongKich < 0;
																		if (flag208)
																		{
																			this.Play.FLD_NhanVat_ThemVao_CongKich = 0;
																		}
																		players = this.Play;
																		players2 = players;
																		players2.FLD_NhanVat_LucCongKichVoCongGiaTang_TiLePhanTram -= 0.03;
																		bool flag209 = this.Play.FLD_NhanVat_LucCongKichVoCongGiaTang_TiLePhanTram < 0.0;
																		if (flag209)
																		{
																			this.Play.FLD_NhanVat_LucCongKichVoCongGiaTang_TiLePhanTram = 0.0;
																		}
																		this.Play.YeuHoaThanhThao = false;
																		this.Play.UpdateBroadcastCharacterData();
																		this.Play.UpdateCharacterData(this.Play);
																		this.Play.UpdateEquipmentEffects(0);
																		goto IL_7361;
																	}
																	case 1008000241:
																	{
																		players = this.Play;
																		players2 = players;
																		players2.FLD_NhanVat_ThemVao_PhanTramKinhNghiem -= 0.05;
																		bool flag210 = this.Play.FLD_NhanVat_ThemVao_PhanTramKinhNghiem < 0.0;
																		if (flag210)
																		{
																			this.Play.FLD_NhanVat_ThemVao_PhanTramKinhNghiem = 0.0;
																		}
																		players = this.Play;
																		players2 = players;
																		players2.FLD_NhanVat_ThemVao_CongKich -= 30;
																		bool flag211 = this.Play.FLD_NhanVat_ThemVao_CongKich < 0;
																		if (flag211)
																		{
																			this.Play.FLD_NhanVat_ThemVao_CongKich = 0;
																		}
																		players = this.Play;
																		players2 = players;
																		players2.FLD_NhanVat_LucCongKichVoCongGiaTang_TiLePhanTram -= 0.03;
																		bool flag212 = this.Play.FLD_NhanVat_LucCongKichVoCongGiaTang_TiLePhanTram < 0.0;
																		if (flag212)
																		{
																			this.Play.FLD_NhanVat_LucCongKichVoCongGiaTang_TiLePhanTram = 0.0;
																		}
																		this.Play.YeuHoaThanhThao = false;
																		this.Play.UpdateBroadcastCharacterData();
																		this.Play.UpdateCharacterData(this.Play);
																		this.Play.UpdateEquipmentEffects(0);
																		goto IL_7361;
																	}
																	case 1008000242:
																	{
																		players = this.Play;
																		players2 = players;
																		players2.FLD_NhanVat_ThemVao_PhanTramKinhNghiem -= 0.05;
																		bool flag213 = this.Play.FLD_NhanVat_ThemVao_PhanTramKinhNghiem < 0.0;
																		if (flag213)
																		{
																			this.Play.FLD_NhanVat_ThemVao_PhanTramKinhNghiem = 0.0;
																		}
																		players = this.Play;
																		players2 = players;
																		players2.FLD_NhanVat_ThemVao_CongKich -= 30;
																		bool flag214 = this.Play.FLD_NhanVat_ThemVao_CongKich < 0;
																		if (flag214)
																		{
																			this.Play.FLD_NhanVat_ThemVao_CongKich = 0;
																		}
																		players = this.Play;
																		players2 = players;
																		players2.FLD_NhanVat_LucCongKichVoCongGiaTang_TiLePhanTram -= 0.03;
																		bool flag215 = this.Play.FLD_NhanVat_LucCongKichVoCongGiaTang_TiLePhanTram < 0.0;
																		if (flag215)
																		{
																			this.Play.FLD_NhanVat_LucCongKichVoCongGiaTang_TiLePhanTram = 0.0;
																		}
																		this.Play.YeuHoaThanhThao = false;
																		this.Play.UpdateBroadcastCharacterData();
																		this.Play.UpdateCharacterData(this.Play);
																		this.Play.UpdateEquipmentEffects(0);
																		goto IL_7361;
																	}
																	case 1008000243:
																	{
																		this.Play.delFLD_ThemVaoTiLePhanTram_Attack(0.2);
																		this.Play.delFLD_ThemVaoTiLePhanTram_PhongNgu(0.2);
																		players = this.Play;
																		players2 = players;
																		players2.CharactersToAddMax_HP -= 200;
																		bool flag216 = this.Play.NhanVat_HP > this.Play.CharacterMax_HP;
																		if (flag216)
																		{
																			this.Play.NhanVat_HP = this.Play.CharacterMax_HP;
																		}
																		players = this.Play;
																		players2 = players;
																		players2.FLD_NhanVat_ThemVao_PhanTramKinhNghiem -= 0.15;
																		bool flag217 = this.Play.FLD_NhanVat_ThemVao_PhanTramKinhNghiem < 0.0;
																		if (flag217)
																		{
																			this.Play.FLD_NhanVat_ThemVao_PhanTramKinhNghiem = 0.0;
																		}
																		players = this.Play;
																		players2 = players;
																		players2.FLD_NhanVat_LucCongKichVoCongGiaTang_TiLePhanTram -= 0.05;
																		goto IL_7361;
																	}
																	case 1008000245:
																	{
																		this.Play.AppendStatusList.Remove(1008000245);
																		players = this.Play;
																		players2 = players;
																		players2.CharactersToAddMax_HP -= 300;
																		bool flag218 = this.Play.CharactersToAddMax_HP < 0;
																		if (flag218)
																		{
																			this.Play.CharactersToAddMax_HP = 0;
																		}
																		players = this.Play;
																		players2 = players;
																		players2.FLD_NhanVat_ThemVao_NeTranh -= (int)((double)this.Play.FLD_NeTranh * 0.05);
																		bool flag219 = this.Play.FLD_NhanVat_ThemVao_NeTranh < 0;
																		if (flag219)
																		{
																			this.Play.FLD_NhanVat_ThemVao_NeTranh = 0;
																		}
																		players = this.Play;
																		players2 = players;
																		players2.FLD_NhanVat_LucCongKichVoCongGiaTang_TiLePhanTram -= 0.1;
																		bool flag220 = this.Play.FLD_NhanVat_LucCongKichVoCongGiaTang_TiLePhanTram < 0.0;
																		if (flag220)
																		{
																			this.Play.FLD_NhanVat_LucCongKichVoCongGiaTang_TiLePhanTram = 0.0;
																		}
																		players = this.Play;
																		int num23 = players.FLD_NhanVat_ThemVao_KhiCong - 1;
																		players.FLD_NhanVat_ThemVao_KhiCong = num23;
																		bool flag221 = this.Play.FLD_NhanVat_ThemVao_KhiCong < 0;
																		if (flag221)
																		{
																			this.Play.FLD_NhanVat_ThemVao_KhiCong = 0;
																		}
																		bool flag222 = this.Play.NhanVat_HP > this.Play.CharacterMax_HP;
																		if (flag222)
																		{
																			this.Play.NhanVat_HP = this.Play.CharacterMax_HP;
																		}
																		this.Play.UpdateKhiCong();
																		this.Play.UpdateMartialArtsAndStatus();
																		this.Play.UpdateCharacterData(this.Play);
																		this.Play.UpdateBroadcastCharacterData();
																		this.Play.CapNhat_HP_MP_SP();
																		goto IL_7361;
																	}
																	case 1008000248:
																	{
																		players = this.Play;
																		players2 = players;
																		players2.FLD_NhanVat_ThemVao_PhanTramKinhNghiem -= 1.0;
																		players = this.Play;
																		players2 = players;
																		players2.FLD_NhanVat_ThemVao_ThuHoachDuocTienTrongGame_TiLePhanTram -= 1.0;
																		players = this.Play;
																		players2 = players;
																		players2.FLD_NhanVat_ThemVao_XacXuatRotVatPham_TiLePhanTram -= 1.0;
																		players = this.Play;
																		players2 = players;
																		players2.FLD_NhanVat_ThemVao_PhanTramTraiNghiem -= 1.0;
																		bool flag223 = this.Play.FLD_NhanVat_ThemVao_PhanTramKinhNghiem < 0.0;
																		if (flag223)
																		{
																			this.Play.FLD_NhanVat_ThemVao_PhanTramKinhNghiem = 0.0;
																			goto IL_7361;
																		}
																		goto IL_7361;
																	}
																	case 1008000250:
																	{
																		players = this.Play;
																		players2 = players;
																		players2.FLD_NhanVat_ThemVao_PhanTramKinhNghiem -= 0.05;
																		bool flag224 = this.Play.FLD_NhanVat_ThemVao_PhanTramKinhNghiem < 0.0;
																		if (flag224)
																		{
																			this.Play.FLD_NhanVat_ThemVao_PhanTramKinhNghiem = 0.0;
																		}
																		players = this.Play;
																		players2 = players;
																		players2.FLD_NhanVat_ThemVao_CongKich -= 30;
																		bool flag225 = this.Play.FLD_NhanVat_ThemVao_CongKich < 0;
																		if (flag225)
																		{
																			this.Play.FLD_NhanVat_ThemVao_CongKich = 0;
																		}
																		players = this.Play;
																		players2 = players;
																		players2.FLD_NhanVat_LucCongKichVoCongGiaTang_TiLePhanTram -= 0.03;
																		bool flag226 = this.Play.FLD_NhanVat_LucCongKichVoCongGiaTang_TiLePhanTram < 0.0;
																		if (flag226)
																		{
																			this.Play.FLD_NhanVat_LucCongKichVoCongGiaTang_TiLePhanTram = 0.0;
																		}
																		this.Play.YeuHoaThanhThao = false;
																		this.Play.UpdateBroadcastCharacterData();
																		this.Play.UpdateCharacterData(this.Play);
																		this.Play.UpdateEquipmentEffects(0);
																		goto IL_7361;
																	}
																	case 1008000251:
																	{
																		players = this.Play;
																		players2 = players;
																		players2.FLD_NhanVat_ThemVao_PhanTramKinhNghiem -= 0.05;
																		bool flag227 = this.Play.FLD_NhanVat_ThemVao_PhanTramKinhNghiem < 0.0;
																		if (flag227)
																		{
																			this.Play.FLD_NhanVat_ThemVao_PhanTramKinhNghiem = 0.0;
																		}
																		players = this.Play;
																		players2 = players;
																		players2.FLD_NhanVat_ThemVao_CongKich -= 30;
																		bool flag228 = this.Play.FLD_NhanVat_ThemVao_CongKich < 0;
																		if (flag228)
																		{
																			this.Play.FLD_NhanVat_ThemVao_CongKich = 0;
																		}
																		players = this.Play;
																		players2 = players;
																		players2.FLD_NhanVat_LucCongKichVoCongGiaTang_TiLePhanTram -= 0.03;
																		bool flag229 = this.Play.FLD_NhanVat_LucCongKichVoCongGiaTang_TiLePhanTram < 0.0;
																		if (flag229)
																		{
																			this.Play.FLD_NhanVat_LucCongKichVoCongGiaTang_TiLePhanTram = 0.0;
																		}
																		this.Play.YeuHoaThanhThao = false;
																		this.Play.UpdateBroadcastCharacterData();
																		this.Play.UpdateCharacterData(this.Play);
																		this.Play.UpdateEquipmentEffects(0);
																		goto IL_7361;
																	}
																	case 1008000252:
																	{
																		this.Play.AppendStatusList.Remove(1008000252);
																		players = this.Play;
																		int num24 = players.FLD_NhanVat_ThemVao_PhongNgu - 1;
																		players.FLD_NhanVat_ThemVao_PhongNgu = num24;
																		bool flag230 = this.Play.FLD_NhanVat_ThemVao_PhongNgu < 0;
																		if (flag230)
																		{
																			this.Play.FLD_NhanVat_ThemVao_PhongNgu = 0;
																		}
																		players = this.Play;
																		num24 = players.CharactersToAddMax_HP - 1;
																		players.CharactersToAddMax_HP = num24;
																		bool flag231 = this.Play.CharactersToAddMax_HP < 0;
																		if (flag231)
																		{
																			this.Play.CharactersToAddMax_HP = 0;
																		}
																		players = this.Play;
																		num24 = players.FLD_NhanVat_ThemVao_NeTranh - 1;
																		players.FLD_NhanVat_ThemVao_NeTranh = num24;
																		bool flag232 = this.Play.FLD_NhanVat_ThemVao_NeTranh < 0;
																		if (flag232)
																		{
																			this.Play.FLD_NhanVat_ThemVao_NeTranh = 0;
																		}
																		players = this.Play;
																		players2 = players;
																		players2.FLD_NhanVat_VoCong_LucPhongNgu_GiaTangTiLePhanTram -= 0.01;
																		bool flag233 = this.Play.FLD_NhanVat_VoCong_LucPhongNgu_GiaTangTiLePhanTram < 0.0;
																		if (flag233)
																		{
																			this.Play.FLD_NhanVat_VoCong_LucPhongNgu_GiaTangTiLePhanTram = 0.0;
																		}
																		players = this.Play;
																		players2 = players;
																		players2.FLD_NhanVat_LucCongKichVoCongGiaTang_TiLePhanTram -= 0.2;
																		bool flag234 = this.Play.FLD_NhanVat_LucCongKichVoCongGiaTang_TiLePhanTram < 0.0;
																		if (flag234)
																		{
																			this.Play.FLD_NhanVat_LucCongKichVoCongGiaTang_TiLePhanTram = 0.0;
																		}
																		bool flag235 = this.Play.NhanVat_HP > this.Play.CharacterMax_HP;
																		if (flag235)
																		{
																			this.Play.NhanVat_HP = this.Play.CharacterMax_HP;
																		}
																		this.Play.CapNhat_HP_MP_SP();
																		this.Play.UpdateMartialArtsAndStatus();
																		this.Play.UpdateCharacterData(this.Play);
																		this.Play.UpdateBroadcastCharacterData();
																		goto IL_7361;
																	}
																	default:
																		goto IL_7361;
																	}
																}
															}
														}
													}
													else
													{
														bool flag236 = fld_PID <= 1008000389;
														if (flag236)
														{
															bool flag237 = fld_PID <= 1008000362;
															if (flag237)
															{
																switch (fld_PID)
																{
																case 1008000304:
																{
																	players = this.Play;
																	players2 = players;
																	players2.FLD_NhanVat_ThemVao_PhanTramKinhNghiem -= 0.05;
																	bool flag238 = this.Play.FLD_NhanVat_ThemVao_PhanTramKinhNghiem < 0.0;
																	if (flag238)
																	{
																		this.Play.FLD_NhanVat_ThemVao_PhanTramKinhNghiem = 0.0;
																	}
																	players = this.Play;
																	players2 = players;
																	players2.FLD_NhanVat_ThemVao_CongKich -= 30;
																	bool flag239 = this.Play.FLD_NhanVat_ThemVao_CongKich < 0;
																	if (flag239)
																	{
																		this.Play.FLD_NhanVat_ThemVao_CongKich = 0;
																	}
																	players = this.Play;
																	players2 = players;
																	players2.FLD_NhanVat_ThemVao_PhongNgu -= 30;
																	bool flag240 = this.Play.FLD_NhanVat_ThemVao_PhongNgu < 0;
																	if (flag240)
																	{
																		this.Play.FLD_NhanVat_ThemVao_PhongNgu = 0;
																	}
																	players = this.Play;
																	players2 = players;
																	players2.FLD_NhanVat_LucCongKichVoCongGiaTang_TiLePhanTram -= 0.03;
																	bool flag241 = this.Play.FLD_NhanVat_LucCongKichVoCongGiaTang_TiLePhanTram < 0.0;
																	if (flag241)
																	{
																		this.Play.FLD_NhanVat_LucCongKichVoCongGiaTang_TiLePhanTram = 0.0;
																	}
																	this.Play.YeuHoaThanhThao = false;
																	this.Play.UpdateBroadcastCharacterData();
																	this.Play.UpdateCharacterData(this.Play);
																	this.Play.UpdateEquipmentEffects(0);
																	goto IL_7361;
																}
																case 1008000305:
																{
																	players = this.Play;
																	players2 = players;
																	players2.FLD_NhanVat_ThemVao_PhanTramKinhNghiem -= 0.05;
																	bool flag242 = this.Play.FLD_NhanVat_ThemVao_PhanTramKinhNghiem < 0.0;
																	if (flag242)
																	{
																		this.Play.FLD_NhanVat_ThemVao_PhanTramKinhNghiem = 0.0;
																	}
																	players = this.Play;
																	players2 = players;
																	players2.FLD_NhanVat_ThemVao_CongKich -= 30;
																	bool flag243 = this.Play.FLD_NhanVat_ThemVao_CongKich < 0;
																	if (flag243)
																	{
																		this.Play.FLD_NhanVat_ThemVao_CongKich = 0;
																	}
																	players = this.Play;
																	players2 = players;
																	players2.FLD_NhanVat_ThemVao_PhongNgu -= 30;
																	bool flag244 = this.Play.FLD_NhanVat_ThemVao_PhongNgu < 0;
																	if (flag244)
																	{
																		this.Play.FLD_NhanVat_ThemVao_PhongNgu = 0;
																	}
																	players = this.Play;
																	players2 = players;
																	players2.FLD_NhanVat_LucCongKichVoCongGiaTang_TiLePhanTram -= 0.03;
																	bool flag245 = this.Play.FLD_NhanVat_LucCongKichVoCongGiaTang_TiLePhanTram < 0.0;
																	if (flag245)
																	{
																		this.Play.FLD_NhanVat_LucCongKichVoCongGiaTang_TiLePhanTram = 0.0;
																	}
																	this.Play.YeuHoaThanhThao = false;
																	this.Play.UpdateBroadcastCharacterData();
																	this.Play.UpdateCharacterData(this.Play);
																	this.Play.UpdateEquipmentEffects(0);
																	goto IL_7361;
																}
																case 1008000306:
																{
																	players = this.Play;
																	players2 = players;
																	players2.FLD_NhanVat_ThemVao_PhanTramKinhNghiem -= 0.1;
																	bool flag246 = this.Play.FLD_NhanVat_ThemVao_PhanTramKinhNghiem < 0.0;
																	if (flag246)
																	{
																		this.Play.FLD_NhanVat_ThemVao_PhanTramKinhNghiem = 0.0;
																	}
																	players = this.Play;
																	players2 = players;
																	players2.FLD_NhanVat_ThemVao_CongKich -= 40;
																	bool flag247 = this.Play.FLD_NhanVat_ThemVao_CongKich < 0;
																	if (flag247)
																	{
																		this.Play.FLD_NhanVat_ThemVao_CongKich = 0;
																	}
																	players = this.Play;
																	players2 = players;
																	players2.FLD_NhanVat_ThemVao_PhongNgu -= 40;
																	bool flag248 = this.Play.FLD_NhanVat_ThemVao_PhongNgu < 0;
																	if (flag248)
																	{
																		this.Play.FLD_NhanVat_ThemVao_PhongNgu = 0;
																	}
																	players = this.Play;
																	players2 = players;
																	players2.FLD_NhanVat_LucCongKichVoCongGiaTang_TiLePhanTram -= 0.05;
																	bool flag249 = this.Play.FLD_NhanVat_LucCongKichVoCongGiaTang_TiLePhanTram < 0.0;
																	if (flag249)
																	{
																		this.Play.FLD_NhanVat_LucCongKichVoCongGiaTang_TiLePhanTram = 0.0;
																	}
																	this.Play.YeuHoaThanhThao = false;
																	this.Play.UpdateBroadcastCharacterData();
																	this.Play.UpdateCharacterData(this.Play);
																	this.Play.UpdateEquipmentEffects(0);
																	goto IL_7361;
																}
																case 1008000307:
																{
																	players = this.Play;
																	players2 = players;
																	players2.FLD_NhanVat_ThemVao_PhanTramKinhNghiem -= 0.1;
																	bool flag250 = this.Play.FLD_NhanVat_ThemVao_PhanTramKinhNghiem < 0.0;
																	if (flag250)
																	{
																		this.Play.FLD_NhanVat_ThemVao_PhanTramKinhNghiem = 0.0;
																	}
																	players = this.Play;
																	players2 = players;
																	players2.FLD_NhanVat_ThemVao_CongKich -= 40;
																	bool flag251 = this.Play.FLD_NhanVat_ThemVao_CongKich < 0;
																	if (flag251)
																	{
																		this.Play.FLD_NhanVat_ThemVao_CongKich = 0;
																	}
																	players = this.Play;
																	players2 = players;
																	players2.FLD_NhanVat_ThemVao_PhongNgu -= 40;
																	bool flag252 = this.Play.FLD_NhanVat_ThemVao_PhongNgu < 0;
																	if (flag252)
																	{
																		this.Play.FLD_NhanVat_ThemVao_PhongNgu = 0;
																	}
																	players = this.Play;
																	players2 = players;
																	players2.FLD_NhanVat_LucCongKichVoCongGiaTang_TiLePhanTram -= 0.05;
																	bool flag253 = this.Play.FLD_NhanVat_LucCongKichVoCongGiaTang_TiLePhanTram < 0.0;
																	if (flag253)
																	{
																		this.Play.FLD_NhanVat_LucCongKichVoCongGiaTang_TiLePhanTram = 0.0;
																	}
																	this.Play.YeuHoaThanhThao = false;
																	this.Play.UpdateBroadcastCharacterData();
																	this.Play.UpdateCharacterData(this.Play);
																	this.Play.UpdateEquipmentEffects(0);
																	goto IL_7361;
																}
																default:
																	switch (fld_PID)
																	{
																	case 1008000321:
																	{
																		players = this.Play;
																		players2 = players;
																		players2.FLD_NhanVat_ThemVao_PhanTramKinhNghiem -= 0.4;
																		bool flag254 = this.Play.FLD_NhanVat_ThemVao_PhanTramKinhNghiem < 0.0;
																		if (flag254)
																		{
																			this.Play.FLD_NhanVat_ThemVao_PhanTramKinhNghiem = 0.0;
																			goto IL_7361;
																		}
																		goto IL_7361;
																	}
																	case 1008000322:
																	{
																		players = this.Play;
																		players2 = players;
																		players2.FLD_NhanVat_ThemVao_PhanTramKinhNghiem -= 0.4;
																		bool flag255 = this.Play.FLD_NhanVat_ThemVao_PhanTramKinhNghiem < 0.0;
																		if (flag255)
																		{
																			this.Play.FLD_NhanVat_ThemVao_PhanTramKinhNghiem = 0.0;
																			goto IL_7361;
																		}
																		goto IL_7361;
																	}
																	case 1008000323:
																	{
																		players = this.Play;
																		players2 = players;
																		players2.FLD_NhanVat_ThemVao_PhanTramKinhNghiem -= 1.0;
																		bool flag256 = this.Play.FLD_NhanVat_ThemVao_PhanTramKinhNghiem < 0.0;
																		if (flag256)
																		{
																			this.Play.FLD_NhanVat_ThemVao_PhanTramKinhNghiem = 0.0;
																			goto IL_7361;
																		}
																		goto IL_7361;
																	}
																	case 1008000324:
																	{
																		players = this.Play;
																		players2 = players;
																		players2.FLD_NhanVat_ThemVao_PhanTramKinhNghiem -= 1.0;
																		bool flag257 = this.Play.FLD_NhanVat_ThemVao_PhanTramKinhNghiem < 0.0;
																		if (flag257)
																		{
																			this.Play.FLD_NhanVat_ThemVao_PhanTramKinhNghiem = 0.0;
																			goto IL_7361;
																		}
																		goto IL_7361;
																	}
																	case 1008000325:
																	{
																		players = this.Play;
																		players2 = players;
																		players2.FLD_NhanVat_ThemVao_PhanTramKinhNghiem -= 0.1;
																		bool flag258 = this.Play.FLD_NhanVat_ThemVao_PhanTramKinhNghiem < 0.0;
																		if (flag258)
																		{
																			this.Play.FLD_NhanVat_ThemVao_PhanTramKinhNghiem = 0.0;
																		}
																		players = this.Play;
																		players2 = players;
																		players2.FLD_NhanVat_ThemVao_CongKich -= 40;
																		bool flag259 = this.Play.FLD_NhanVat_ThemVao_CongKich < 0;
																		if (flag259)
																		{
																			this.Play.FLD_NhanVat_ThemVao_CongKich = 0;
																		}
																		players = this.Play;
																		players2 = players;
																		players2.FLD_NhanVat_ThemVao_PhongNgu -= 40;
																		bool flag260 = this.Play.FLD_NhanVat_ThemVao_PhongNgu < 0;
																		if (flag260)
																		{
																			this.Play.FLD_NhanVat_ThemVao_PhongNgu = 0;
																		}
																		players = this.Play;
																		players2 = players;
																		players2.CharactersToAddMax_HP -= 300;
																		bool flag261 = this.Play.CharactersToAddMax_HP < 0;
																		if (flag261)
																		{
																			this.Play.CharactersToAddMax_HP = 0;
																		}
																		players = this.Play;
																		players2 = players;
																		players2.FLD_NhanVat_LucCongKichVoCongGiaTang_TiLePhanTram -= 0.05;
																		bool flag262 = this.Play.FLD_NhanVat_LucCongKichVoCongGiaTang_TiLePhanTram < 0.0;
																		if (flag262)
																		{
																			this.Play.FLD_NhanVat_LucCongKichVoCongGiaTang_TiLePhanTram = 0.0;
																		}
																		bool flag263 = this.Play.NhanVat_HP > this.Play.CharacterMax_HP;
																		if (flag263)
																		{
																			this.Play.NhanVat_HP = this.Play.CharacterMax_HP;
																		}
																		this.Play.YeuHoaThanhThao = false;
																		this.Play.CapNhat_HP_MP_SP();
																		this.Play.UpdateBroadcastCharacterData();
																		this.Play.UpdateCharacterData(this.Play);
																		this.Play.UpdateEquipmentEffects(0);
																		goto IL_7361;
																	}
																	case 1008000326:
																	{
																		players = this.Play;
																		players2 = players;
																		players2.FLD_NhanVat_ThemVao_PhanTramKinhNghiem -= 0.1;
																		bool flag264 = this.Play.FLD_NhanVat_ThemVao_PhanTramKinhNghiem < 0.0;
																		if (flag264)
																		{
																			this.Play.FLD_NhanVat_ThemVao_PhanTramKinhNghiem = 0.0;
																		}
																		players = this.Play;
																		players2 = players;
																		players2.FLD_NhanVat_ThemVao_CongKich -= 40;
																		bool flag265 = this.Play.FLD_NhanVat_ThemVao_CongKich < 0;
																		if (flag265)
																		{
																			this.Play.FLD_NhanVat_ThemVao_CongKich = 0;
																		}
																		players = this.Play;
																		players2 = players;
																		players2.FLD_NhanVat_ThemVao_PhongNgu -= 40;
																		bool flag266 = this.Play.FLD_NhanVat_ThemVao_PhongNgu < 0;
																		if (flag266)
																		{
																			this.Play.FLD_NhanVat_ThemVao_PhongNgu = 0;
																		}
																		players = this.Play;
																		players2 = players;
																		players2.CharactersToAddMax_HP -= 300;
																		bool flag267 = this.Play.CharactersToAddMax_HP < 0;
																		if (flag267)
																		{
																			this.Play.CharactersToAddMax_HP = 0;
																		}
																		players = this.Play;
																		players2 = players;
																		players2.FLD_NhanVat_LucCongKichVoCongGiaTang_TiLePhanTram -= 0.05;
																		bool flag268 = this.Play.FLD_NhanVat_LucCongKichVoCongGiaTang_TiLePhanTram < 0.0;
																		if (flag268)
																		{
																			this.Play.FLD_NhanVat_LucCongKichVoCongGiaTang_TiLePhanTram = 0.0;
																		}
																		bool flag269 = this.Play.NhanVat_HP > this.Play.CharacterMax_HP;
																		if (flag269)
																		{
																			this.Play.NhanVat_HP = this.Play.CharacterMax_HP;
																		}
																		this.Play.YeuHoaThanhThao = false;
																		this.Play.CapNhat_HP_MP_SP();
																		this.Play.UpdateBroadcastCharacterData();
																		this.Play.UpdateCharacterData(this.Play);
																		this.Play.UpdateEquipmentEffects(0);
																		goto IL_7361;
																	}
																	default:
																	{
																		bool flag270 = fld_PID != 1008000362;
																		if (flag270)
																		{
																			goto IL_7361;
																		}
																		players = this.Play;
																		players2 = players;
																		players2.FLD_NhanVat_ThemVao_PhanTramKinhNghiem -= 1.5;
																		bool flag271 = this.Play.FLD_NhanVat_ThemVao_PhanTramKinhNghiem < 0.0;
																		if (flag271)
																		{
																			this.Play.FLD_NhanVat_ThemVao_PhanTramKinhNghiem = 0.0;
																			goto IL_7361;
																		}
																		goto IL_7361;
																	}
																	}
                                                                        //break;// bỏ break kiem tra dong nay
                                                                }
                                                            }
															else
															{
																bool flag272 = fld_PID != 1008000363;
																if (flag272)
																{
																	bool flag273 = fld_PID != 1008000388;
																	if (flag273)
																	{
																		bool flag274 = fld_PID != 1008000389;
																		if (flag274)
																		{
																			goto IL_7361;
																		}
																		players = this.Play;
																		players2 = players;
																		players2.FLD_NhanVat_ThemVao_PhanTramKinhNghiem -= 1.5;
																		bool flag275 = this.Play.FLD_NhanVat_ThemVao_PhanTramKinhNghiem < 0.0;
																		if (flag275)
																		{
																			this.Play.FLD_NhanVat_ThemVao_PhanTramKinhNghiem = 0.0;
																			goto IL_7361;
																		}
																		goto IL_7361;
																	}
																	else
																	{
																		players = this.Play;
																		players2 = players;
																		players2.FLD_NhanVat_ThemVao_PhanTramKinhNghiem -= 3.0;
																		bool flag276 = this.Play.FLD_NhanVat_ThemVao_PhanTramKinhNghiem < 0.0;
																		if (flag276)
																		{
																			this.Play.FLD_NhanVat_ThemVao_PhanTramKinhNghiem = 0.0;
																			goto IL_7361;
																		}
																		goto IL_7361;
																	}
																}
																else
																{
																	players = this.Play;
																	players2 = players;
																	players2.FLD_NhanVat_ThemVao_PhanTramKinhNghiem -= 1.5;
																	bool flag277 = this.Play.FLD_NhanVat_ThemVao_PhanTramKinhNghiem < 0.0;
																	if (flag277)
																	{
																		this.Play.FLD_NhanVat_ThemVao_PhanTramKinhNghiem = 0.0;
																		goto IL_7361;
																	}
																	goto IL_7361;
																}
															}
														}
														else
														{
															bool flag278 = fld_PID <= 1008001112;
															if (flag278)
															{
																int num25 = fld_PID;
																int num26 = num25;
																if (num26 - 1008001021 <= 9)
																{
																	this.Play.AppendStatusList.Remove(this.FLD_PID);
																	this.Play.UpdateCharacterData(this.Play);
																	this.Play.UpdateBroadcastCharacterData();
																	this.Play.CalculateCharacterEquipmentData();
																	goto IL_7361;
																}
																bool flag279 = fld_PID == 1008001111;
																if (flag279)
																{
																	players = this.Play;
																	players2 = players;
																	players2.CharactersToAddMax_HP -= 500;
																	players = this.Play;
																	players2 = players;
																	players2.CharactersToAddMax_MP -= 500;
																	players = this.Play;
																	players2 = players;
																	players2.FLD_NhanVat_ThemVao_PhanTramKinhNghiem -= 0.04;
																	players = this.Play;
																	players2 = players;
																	players2.FLD_NhanVat_ThemVao_CongKich -= 50;
																	players = this.Play;
																	players2 = players;
																	players2.FLD_NhanVat_ThemVao_PhongNgu -= 100;
																	players = this.Play;
																	players2 = players;
																	players2.FLD_NhanVat_LucCongKichVoCongGiaTang_TiLePhanTram -= 0.1;
																	this.Play.YeuHoaThanhThao = false;
																	this.Play.CapNhat_HP_MP_SP();
																	this.Play.UpdateBroadcastCharacterData();
																	this.Play.UpdateCharacterData(this.Play);
																	this.Play.UpdateEquipmentEffects(0);
																	goto IL_7361;
																}
																bool flag280 = fld_PID != 1008001112;
																if (flag280)
																{
																	goto IL_7361;
																}
																players = this.Play;
																players2 = players;
																players2.CharactersToAddMax_HP -= 800;
																players = this.Play;
																players2 = players;
																players2.FLD_NhanVat_ThemVao_NeTranh -= 10;
																players = this.Play;
																players2 = players;
																players2.FLD_NhanVat_ThemVao_LucPhongNguVoCong -= 100.0 / World.LucPhongNguVoCong_KiemSoat;
																players = this.Play;
																players2 = players;
																players2.FLD_NhanVat_ThemVao_CongKich -= 100;
																players = this.Play;
																players2 = players;
																players2.FLD_NhanVat_ThemVao_PhongNgu -= 50;
																players = this.Play;
																players2 = players;
																players2.FLD_NhanVat_LucCongKichVoCongGiaTang_TiLePhanTram -= 0.1;
																this.Play.YeuHoaThanhThao = false;
																this.Play.CapNhat_HP_MP_SP();
																this.Play.UpdateBroadcastCharacterData();
																this.Play.UpdateCharacterData(this.Play);
																this.Play.UpdateEquipmentEffects(0);
																goto IL_7361;
															}
															else
															{
																bool flag281 = fld_PID <= 1008001385;
																if (flag281)
																{
																	bool flag282 = fld_PID == 1008001175;
																	if (flag282)
																	{
																		this.Play.delFLD_ThemVaoTiLePhanTram_PhongNgu(0.1);
																		this.Play.UpdateMartialArtsAndStatus();
																		goto IL_7361;
																	}
																	int num27 = fld_PID;
																	int num28 = num27;
																	if (num28 - 1008001382 > 3)
																	{
																		goto IL_7361;
																	}
																}
																else
																{
																	bool flag283 = fld_PID == 1008001814;
																	if (flag283)
																	{
																		players = this.Play;
																		players2 = players;
																		players2.FLD_ThemVaoTiLePhanTram_CongKich -= 0.28;
																		players = this.Play;
																		players2 = players;
																		players2.FLD_NhanVat_ThemVao_CongKich -= 80;
																		players = this.Play;
																		players2 = players;
																		players2.FLD_ThemVaoTiLePhanTram_PhongNgu -= 0.3;
																		players = this.Play;
																		players2 = players;
																		players2.FLD_NhanVat_ThemVao_PhongNgu -= 80;
																		players = this.Play;
																		players2 = players;
																		players2.CharactersToAddMax_HP -= 3000;
																		players = this.Play;
																		players2 = players;
																		players2.FLD_NhanVat_LucCongKichVoCongGiaTang_TiLePhanTram -= 0.35;
																		players = this.Play;
																		players2 = players;
																		players2.FLD_NhanVat_VoCong_LucPhongNgu_GiaTangTiLePhanTram -= 0.23;
																		players = this.Play;
																		players2 = players;
																		players2.FLD_NhanVat_ThemVao_PhanTramKinhNghiem -= 2.1;
																		players = this.Play;
																		players2 = players;
																		players2.FLD_NhanVat_ThemVao_HapHonTiLe_TiLePhanTram -= 10.0;
																		this.Play.UpdateMartialArtsAndStatus();
																		goto IL_7361;
																	}
																	bool flag284 = fld_PID != 1008002169;
																	if (flag284)
																	{
																		goto IL_7361;
																	}
																	this.Play.UpdateMartialArtsAndStatus();
																	goto IL_7361;
																}
															}
														}
													}
													switch (this.Play.FLD_loveDegreeLevel)
													{
													case 1:
													{
														players = this.Play;
														players2 = players;
														players2.CharactersToAddMax_HP -= 150;
														players = this.Play;
														players2 = players;
														players2.FLD_NhanVat_ThemVao_CongKich -= 15;
														players = this.Play;
														players2 = players;
														players2.FLD_NhanVat_ThemVao_PhongNgu -= 15;
														players = this.Play;
														int num29 = players.FLD_NhanVat_ThemVao_KhiCong - 1;
														players.FLD_NhanVat_ThemVao_KhiCong = num29;
														players = this.Play;
														players2 = players;
														players2.FLD_NhanVat_ThemVao_PhanTramKinhNghiem -= 0.05;
														this.Play.UpdateKhiCong();
														break;
													}
													case 2:
													{
														players = this.Play;
														players2 = players;
														players2.CharactersToAddMax_HP -= 150;
														players = this.Play;
														players2 = players;
														players2.FLD_NhanVat_ThemVao_CongKich -= 15;
														players = this.Play;
														players2 = players;
														players2.FLD_NhanVat_ThemVao_PhongNgu -= 15;
														players = this.Play;
														int num30 = players.FLD_NhanVat_ThemVao_KhiCong - 1;
														players.FLD_NhanVat_ThemVao_KhiCong = num30;
														this.Play.UpdateKhiCong();
														break;
													}
													case 3:
														players = this.Play;
														players2 = players;
														players2.CharactersToAddMax_HP -= 150;
														players = this.Play;
														players2 = players;
														players2.FLD_NhanVat_ThemVao_CongKich -= 15;
														players = this.Play;
														players2 = players;
														players2.FLD_NhanVat_ThemVao_PhongNgu -= 15;
														break;
													case 4:
														players = this.Play;
														players2 = players;
														players2.CharactersToAddMax_HP -= 150;
														players = this.Play;
														players2 = players;
														players2.FLD_NhanVat_ThemVao_CongKich -= 10;
														players = this.Play;
														players2 = players;
														players2.FLD_NhanVat_ThemVao_PhongNgu -= 10;
														break;
													case 5:
														players = this.Play;
														players2 = players;
														players2.CharactersToAddMax_HP -= 150;
														players = this.Play;
														players2 = players;
														players2.FLD_NhanVat_ThemVao_CongKich -= 10;
														players = this.Play;
														players2 = players;
														players2.FLD_NhanVat_ThemVao_PhongNgu -= 5;
														break;
													case 6:
														players = this.Play;
														players2 = players;
														players2.CharactersToAddMax_HP -= 150;
														players = this.Play;
														players2 = players;
														players2.FLD_NhanVat_ThemVao_CongKich -= 5;
														players = this.Play;
														players2 = players;
														players2.FLD_NhanVat_ThemVao_PhongNgu -= 5;
														break;
													case 7:
														players = this.Play;
														players2 = players;
														players2.CharactersToAddMax_HP -= 150;
														players = this.Play;
														players2 = players;
														players2.FLD_NhanVat_ThemVao_CongKich -= 5;
														break;
													case 8:
														players = this.Play;
														players2 = players;
														players2.CharactersToAddMax_HP -= 150;
														break;
													case 9:
														players = this.Play;
														players2 = players;
														players2.CharactersToAddMax_HP -= 100;
														break;
													case 10:
														players = this.Play;
														players2 = players;
														players2.CharactersToAddMax_HP -= 50;
														break;
													}
													this.Play.UpdateMartialArtsAndStatus();
													this.Play.CapNhat_HP_MP_SP();
													goto IL_7361;
												}
												bool flag285 = fld_PID <= 9009943;
												if (flag285)
												{
													bool flag286 = fld_PID <= 9009217;
													if (flag286)
													{
														bool flag287 = fld_PID <= 9009092;
														if (flag287)
														{
															bool flag288 = fld_PID == 9009076;
															if (flag288)
															{
																goto IL_733A;
															}
															bool flag289 = fld_PID != 9009077 && fld_PID != 9009092;
															if (flag289)
															{
																goto IL_7361;
															}
														}
														else
														{
															bool flag290 = fld_PID == 9009150;
															if (flag290)
															{
																goto IL_733A;
															}
															bool flag291 = fld_PID != 9009151;
															if (flag291)
															{
																bool flag292 = fld_PID != 9009217;
																if (flag292)
																{
																	goto IL_7361;
																}
																goto IL_733A;
															}
														}
													}
													else
													{
														bool flag293 = fld_PID <= 9009820;
														if (flag293)
														{
															bool flag294 = fld_PID == 9009309;
															if (flag294)
															{
																goto IL_733A;
															}
															int num31 = fld_PID;
															int num32 = num31;
															if (num32 - 9009788 > 2)
															{
																bool flag295 = fld_PID != 9009820;
																if (flag295)
																{
																	goto IL_7361;
																}
															}
														}
														else
														{
															bool flag296 = fld_PID != 9009839 && fld_PID != 9009941 && fld_PID != 9009943;
															if (flag296)
															{
																goto IL_7361;
															}
															goto IL_733A;
														}
													}
												}
												else
												{
													bool flag297 = fld_PID <= 999000165;
													if (flag297)
													{
														bool flag298 = fld_PID <= 900000258;
														if (flag298)
														{
															switch (fld_PID)
															{
															case 9009964:
																goto IL_7312;
															case 9009965:
															case 9009966:
															case 9009970:
																goto IL_733A;
															case 9009967:
															case 9009968:
															case 9009969:
																goto IL_7361;
															default:
															{
																int num33 = fld_PID;
																int num34 = num33;
																if (num34 - 900000072 > 2)
																{
																	bool flag299 = fld_PID != 900000258;
																	if (flag299)
																	{
																		goto IL_7361;
																	}
																}
																break;
															}
															}
														}
														else
														{
															bool flag300 = fld_PID == 900000619;
															if (flag300)
															{
																this.Play.SafeMode = 0;
																goto IL_7361;
															}
															bool flag301 = fld_PID == 999000112;
															if (flag301)
															{
																players = this.Play;
																players2 = players;
																players2.FLD_NhanVat_ThemVao_ThuHoachDuocTienTrongGame_TiLePhanTram -= 0.2;
																players = this.Play;
																players2 = players;
																players2.FLD_NhanVat_ThemVao_XacXuatRotVatPham_TiLePhanTram -= 0.2;
																players = this.Play;
																players2 = players;
																players2.FLD_NhanVat_ThemVao_HopThanh_XacXuatThanhCong_TiLePhanTram -= 0.05;
																players = this.Play;
																players2 = players;
																players2.FLD_NhanVat_ThemVao_PhanTramKinhNghiem -= 0.2;
																this.Play.UpdateMartialArtsAndStatus();
																goto IL_7361;
															}
															int num35 = fld_PID;
															int num36 = num35;
															if (num36 == 999000163)
															{
																this.Play.GameMessage("ThõÌi gian giõìi haòn kinh nghiêòm kêìt thuìc !!!", 7, "");
																goto IL_7361;
															}
															if (num36 - 999000164 > 1)
															{
																goto IL_7361;
															}
														}
														bool flag302 = this.Play.QueryThienQuanDiaDoMap(this.Play.NhanVatToaDo_BanDo);
														if (flag302)
														{
															this.Play.Mobile(529f, 1528f, 15f, 101, 0);
															goto IL_7361;
														}
														goto IL_7361;
													}
													else
													{
														bool flag303 = fld_PID <= 1000000414;
														if (flag303)
														{
															bool flag304 = fld_PID != 1000000030;
															if (flag304)
															{
																switch (fld_PID)
																{
																case 1000000167:
																case 1000000168:
																case 1000000170:
																case 1000000171:
																case 1000000173:
																case 1000000174:
																case 1000000176:
																case 1000000177:
																{
																	bool flag305 = this.Play.CharacterBeast == null;
																	if (flag305)
																	{
																		goto IL_7361;
																	}
																	bool flag306 = this.FLD_PID != 1000000167 && this.FLD_PID != 1000000170 && this.FLD_PID != 1000000173 && this.FLD_PID != 1000000176;
																	if (flag306)
																	{
																		X_Linh_Thu_Loai x_Linh_Thu_Loai4 = this.Play.CharacterBeast;
																		X_Linh_Thu_Loai x_Linh_Thu_Loai2 = x_Linh_Thu_Loai4;
																		x_Linh_Thu_Loai2.FLD_VatPham_ThemVao_HP -= 200;
																		x_Linh_Thu_Loai4 = this.Play.CharacterBeast;
																		x_Linh_Thu_Loai2 = x_Linh_Thu_Loai4;
																		x_Linh_Thu_Loai2.FLD_VatPham_ThemVao_MP -= 100;
																		bool flag307 = this.Play.CharacterBeast.FLD_HP > this.Play.CharacterBeast.Beast_BasicallyTheLargest_HP;
																		if (flag307)
																		{
																			this.Play.CharacterBeast.FLD_HP = this.Play.CharacterBeast.Beast_BasicallyTheLargest_HP;
																		}
																		bool flag308 = this.Play.CharacterBeast.FLD_MP > this.Play.CharacterBeast.Beast_BasicallyTheLargest_MP;
																		if (flag308)
																		{
																			this.Play.CharacterBeast.FLD_MP = this.Play.CharacterBeast.Beast_BasicallyTheLargest_MP;
																		}
																	}
																	else
																	{
																		X_Linh_Thu_Loai x_Linh_Thu_Loai5 = this.Play.CharacterBeast;
																		X_Linh_Thu_Loai x_Linh_Thu_Loai2 = x_Linh_Thu_Loai5;
																		x_Linh_Thu_Loai2.FLD_VatPham_ThemVao_HP -= 100;
																		x_Linh_Thu_Loai5 = this.Play.CharacterBeast;
																		x_Linh_Thu_Loai2 = x_Linh_Thu_Loai5;
																		x_Linh_Thu_Loai2.FLD_VatPham_ThemVao_MP -= 90;
																		bool flag309 = this.Play.CharacterBeast.FLD_HP > this.Play.CharacterBeast.Beast_BasicallyTheLargest_HP;
																		if (flag309)
																		{
																			this.Play.CharacterBeast.FLD_HP = this.Play.CharacterBeast.Beast_BasicallyTheLargest_HP;
																		}
																		bool flag310 = this.Play.CharacterBeast.FLD_MP > this.Play.CharacterBeast.Beast_BasicallyTheLargest_MP;
																		if (flag310)
																		{
																			this.Play.CharacterBeast.FLD_MP = this.Play.CharacterBeast.Beast_BasicallyTheLargest_MP;
																		}
																	}
																	this.Play.StateEffectCharacterBeast(BitConverter.GetBytes(this.FLD_PID), 0, 0);
																	this.Play.UpdateSpiritBeastHP_MP_SP();
																	bool flag311 = this.Play.AppendStatusList != null;
																	if (flag311)
																	{
																		this.Play.AppendStatusList.Remove(this.FLD_PID);
																		goto IL_7361;
																	}
																	goto IL_7361;
																}
																case 1000000169:
																case 1000000172:
																case 1000000175:
																	goto IL_7361;
																default:
																	switch (fld_PID)
																	{
																	case 1000000408:
																		this.Play.delFLD_ThemVaoTiLePhanTram_Attack(0.1);
																		this.Play.UpdateMartialArtsAndStatus();
																		goto IL_7361;
																	case 1000000409:
																	{
																		players = this.Play;
																		players2 = players;
																		players2.CharactersToAddMax_HP -= 500;
																		bool flag312 = this.Play.NhanVat_HP > this.Play.CharacterMax_HP;
																		if (flag312)
																		{
																			this.Play.NhanVat_HP = this.Play.CharacterMax_HP;
																		}
																		this.Play.CapNhat_HP_MP_SP();
																		goto IL_7361;
																	}
																	case 1000000410:
																	{
																		players = this.Play;
																		players2 = players;
																		players2.CharactersToAddMax_MP -= 500;
																		bool flag313 = this.Play.NhanVat_MP > this.Play.CharacterMax_MP;
																		if (flag313)
																		{
																			this.Play.NhanVat_MP = this.Play.CharacterMax_MP;
																		}
																		this.Play.CapNhat_HP_MP_SP();
																		goto IL_7361;
																	}
																	case 1000000411:
																		this.Play.delFLD_ThemVaoTiLePhanTram_PhongNgu(0.1);
																		this.Play.UpdateMartialArtsAndStatus();
																		goto IL_7361;
																	case 1000000412:
																		this.Play.delFLD_ThemVaoTiLePhanTram_Attack(0.05);
																		this.Play.UpdateMartialArtsAndStatus();
																		goto IL_7361;
																	case 1000000413:
																		this.Play.delFLD_ThemVaoTiLePhanTram_PhongNgu(0.05);
																		this.Play.UpdateMartialArtsAndStatus();
																		goto IL_7361;
																	case 1000000414:
																		players = this.Play;
																		players2 = players;
																		players2.FLD_NhanVat_ThemVaoTiLePhanTram_NeTranh -= 0.05;
																		this.Play.UpdateMartialArtsAndStatus();
																		goto IL_7361;
																	default:
																		goto IL_7361;
																	}
                                                                        //break;// bỏ break kiem tra dong nay
                                                                }
                                                            }
															else
															{
																players = this.Play;
																players2 = players;
																players2.FLD_NhanVat_ThemVao_PhanTramTraiNghiem -= 1.0;
																bool flag314 = this.Play.FLD_NhanVat_ThemVao_PhanTramTraiNghiem < 0.0;
																if (flag314)
																{
																	this.Play.FLD_NhanVat_ThemVao_PhanTramTraiNghiem = 0.0;
																	goto IL_7361;
																}
																goto IL_7361;
															}
														}
														else
														{
															bool flag315 = fld_PID <= 1000000776;
															if (flag315)
															{
																bool flag316 = fld_PID == 1000000775;
																if (flag316)
																{
																	players = this.Play;
																	players2 = players;
																	players2.FLD_NhanVat_ThemVao_PhongNgu -= 20;
																	bool flag317 = this.Play.FLD_NhanVat_ThemVao_PhongNgu < 0;
																	if (flag317)
																	{
																		this.Play.FLD_NhanVat_ThemVao_PhongNgu = 0;
																	}
																	this.Play.UpdateMartialArtsAndStatus();
																	goto IL_7361;
																}
																bool flag318 = fld_PID != 1000000776;
																if (flag318)
																{
																	goto IL_7361;
																}
																players = this.Play;
																players2 = players;
																players2.FLD_NhanVat_LucCongKichVoCongGiaTang_TiLePhanTram -= 0.05;
																players = this.Play;
																players2 = players;
																players2.FLD_NhanVat_VoCong_LucPhongNgu_GiaTangTiLePhanTram -= 0.1;
																bool flag319 = this.Play.FLD_NhanVat_LucCongKichVoCongGiaTang_TiLePhanTram < 0.0;
																if (flag319)
																{
																	this.Play.FLD_NhanVat_LucCongKichVoCongGiaTang_TiLePhanTram = 0.0;
																}
																bool flag320 = this.Play.FLD_NhanVat_VoCong_LucPhongNgu_GiaTangTiLePhanTram < 0.0;
																if (flag320)
																{
																	this.Play.FLD_NhanVat_VoCong_LucPhongNgu_GiaTangTiLePhanTram = 0.0;
																}
																this.Play.UpdateMartialArtsAndStatus();
																goto IL_7361;
															}
															else
															{
																bool flag321 = fld_PID != 1000000815 && fld_PID != 1000000816;
																if (flag321)
																{
																	goto IL_7361;
																}
																goto IL_7361;
															}
														}
													}
												}
											}
											IL_7312:
											players = this.Play;
											players2 = players;
											players2.FLD_NhanVat_ThemVao_PhanTramTraiNghiem -= 0.5;
											goto IL_7361;
											IL_733A:
											players = this.Play;
											players2 = players;
											players2.FLD_NhanVat_ThemVao_PhanTramKinhNghiem -= 0.2;
										}
									}
									IL_7361:
									num = 8;
									num = 9;
									IL_7367:
									bool addState5 = this.Play.GetAddState(this.FLD_PID);
									if (addState5)
									{
										this.Play.AppendStatusList.Remove(this.FLD_PID);
									}
									num = 10;
									this.Play.StatusEffect(BitConverter.GetBytes(this.FLD_PID), 0, 0);
									num = 11;
									this.Play.UpdateCharacterData(this.Play);
									this.Dispose();
								}
								catch (Exception ex)
								{
									Form1.WriteLine(1, string.Concat(new object[]
									{
										"ThemVaoTrangThaiClass ThoiGianKetThucSuKien error：",
										num,
										"[",
										this.FLD_PID,
										"]",
										(ex != null) ? ex.ToString() : null
									}));
								}
								finally
								{
									this.Dispose();
								}
							}
						}
					}
				}
				else
				{
					bool flag322 = this.Play.AppendStatusList != null;
					if (flag322)
					{
						this.Play.AppendStatusList.Clear();
					}
					this.Dispose();
				}
			}
			catch (Exception ex2)
			{
				logo.log_loidelpill(string.Concat(new object[]
				{
					"UserName : [",
					this.Play.UserName,
					"]-Pill_ID : [",
					this.FLD_PID,
					"]- Error : ",
					ex2
				}));
			}
		}

		// Token: 0x060018AD RID: 6317 RVA: 0x001FA354 File Offset: 0x001F8554
		public int getsj()
		{
			return (int)this.time.Subtract(DateTime.Now).TotalMilliseconds;
		}

		// Token: 0x0400132F RID: 4911
		public Timer npcyd;

		// Token: 0x04001330 RID: 4912
		public DateTime time;

		// Token: 0x04001331 RID: 4913
		public Players Play;

		// Token: 0x04001332 RID: 4914
		private double _vale;

		// Token: 0x04001333 RID: 4915
		private int _FLD_PID;

		// Token: 0x04001334 RID: 4916
		private int _FLD_RESIDE1;

		// Token: 0x04001335 RID: 4917
		private string _MaTroCap;

		// Token: 0x04001336 RID: 4918
		private int _VoCong_ID;

		// Token: 0x04001337 RID: 4919
		private int _Cast_Skill;
	}
}
