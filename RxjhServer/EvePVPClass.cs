using System;
using System.Timers;
using RxjhServer.DbClss;

namespace RxjhServer
{
	// Token: 0x02000053 RID: 83
	public class EvePVPClass : IDisposable
	{
		// Token: 0x0600047F RID: 1151 RVA: 0x00026128 File Offset: 0x00024328
		public EvePVPClass(ThreadSafeDictionary<int, Players> players)
		{
			try
			{
				foreach (Players players2 in players.Values)
				{
					this.playlist.Add(players2.CharacterFullServerID, players2);
					bool flag = this.PlayerA == null;
					if (flag)
					{
						this.PlayerA = players2;
						this.PlayerA.PVPScore = 0;
						this.PlayerA.PVPEscapes = 0;
					}
					else
					{
						bool flag2 = this.PlayerB == null;
						if (flag2)
						{
							this.PlayerB = players2;
							this.PlayerB.PVPScore = 0;
							this.PlayerB.PVPEscapes = 0;
						}
					}
				}
				this.kssj = DateTime.Now.AddMinutes(3.0);
				World.Eve90Progress = 1;
				this.ThoiGian1 = new Timer(60000.0);
				this.ThoiGian1.Elapsed += this.TimeEndEvent1;
				this.ThoiGian1.Enabled = true;
				this.ThoiGian1.AutoReset = true;
				this.TimeEndEvent1(null, null);
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "PVP EveClass error：" + ((ex != null) ? ex.ToString() : null));
			}
		}

		// Token: 0x06000480 RID: 1152 RVA: 0x000262B8 File Offset: 0x000244B8
		public void TimeEndEvent1(object sender, ElapsedEventArgs e)
		{
			try
			{
				int num = (int)this.kssj.Subtract(DateTime.Now).TotalSeconds;
				bool flag = num <= 0;
				if (flag)
				{
					World.Eve90Progress = 2;
					num = 0;
				}
				this.kssjint = num;
				foreach (Players players in World.allConnectedChars.Values)
				{
					bool flag2 = !players.Client.TreoMay;
					if (flag2)
					{
						players.HeThongNhacNho(string.Concat(new object[]
						{
							"[",
							this.PlayerA.UserName,
							"] Cùng [",
							this.PlayerB.UserName,
							"]Sắp đo\u0323 sư\u0301c, hệ thống ",
							this.kssjint,
							"Giây sau tỉ số."
						}), 2, "PVP Chiến báo");
						players.HeThongNhacNho("Người chơi dùng lệnh [!data] Hoặc là [!datb] Đặt cược. Số lượng cho phép " + World.SoLuongChoPhep_NguoiChoiDatCuoc.ToString() + "Cash", 13, "Hệ thống thông báo");
					}
				}
				bool flag3 = this.kssjint <= 0;
				if (flag3)
				{
					bool flag4 = this.PlayerA.CheckIfThePlayerIsInTheDuelZone(this.PlayerA);
					if (flag4)
					{
						this.PlayerA.Mobile(120f, 0f, 15f, 2301, 0);
					}
					bool flag5 = this.PlayerB.CheckIfThePlayerIsInTheDuelZone(this.PlayerB);
					if (flag5)
					{
						this.PlayerB.Mobile(120f, 0f, 15f, 2301, 0);
					}
					this.PlayerA.SystemNotification("Bắt đầu tỉ số...");
					this.PlayerB.SystemNotification("Bắt đầu tỉ số...");
					this.ThoiGian1.Enabled = false;
					this.ThoiGian1.Close();
					this.ThoiGian1.Dispose();
					World.Eve90Progress = 3;
					this.kssjgj = DateTime.Now.AddMinutes(10.0);
					this.ThoiGian2 = new Timer(10000.0);
					this.ThoiGian2.Elapsed += this.ThoiGianKetThucSuKien2;
					this.ThoiGian2.Enabled = true;
					this.ThoiGian2.AutoReset = true;
					this.ThoiGian6 = new Timer(1000.0);
					this.ThoiGian6.Elapsed += this.ThoiGianKetThucSuKien6;
					this.ThoiGian6.Enabled = true;
					this.ThoiGian6.AutoReset = true;
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "PVP TimeEndEvent1 error：" + ((ex != null) ? ex.ToString() : null));
			}
		}

		// Token: 0x06000481 RID: 1153 RVA: 0x000265B8 File Offset: 0x000247B8
		public void ThoiGianKetThucSuKien2(object sender, ElapsedEventArgs e)
		{
			try
			{
				int num = (World.Eve90_ThoiGian = (int)this.kssjgj.Subtract(DateTime.Now).TotalSeconds);
				foreach (Players players in this.playlist.Values)
				{
					players.HeThongNhacNho(string.Concat(new object[]
					{
						this.PlayerA.UserName,
						"->[",
						this.PlayerA.PVPScore,
						"] VS ",
						this.PlayerB.UserName,
						"->[",
						this.PlayerA.PVPScore,
						"] Tranh tài kết thúc ",
						World.Eve90_ThoiGian,
						"Giây !"
					}), 13, "Tranh tài báo");
				}
				bool flag = num <= 0 || !this.PlayerA.Client.Running || !this.PlayerB.Client.Running;
				if (flag)
				{
					this.ThoiGian2.Enabled = false;
					this.ThoiGian2.Close();
					this.ThoiGian2.Dispose();
					this.ThoiGian6.Enabled = false;
					this.ThoiGian6.Close();
					this.ThoiGian6.Dispose();
					World.Eve90Progress = 4;
					this.ThoiGian3 = new Timer(10000.0);
					this.ThoiGian3.Elapsed += this.ThoiGianKetThucSuKien3;
					this.ThoiGian3.Enabled = true;
					this.ThoiGian3.AutoReset = false;
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "PVP ThoiGianKetThucSuKien2 error：" + ((ex != null) ? ex.ToString() : null));
			}
		}

		// Token: 0x06000482 RID: 1154 RVA: 0x000267DC File Offset: 0x000249DC
		public void ThoiGianKetThucSuKien3(object sender, ElapsedEventArgs e)
		{
			try
			{
				int num = (int)((double)(World.PhiVaoCua_ToiThieu * 2) * (1.0 - World.SanTapTienThue_TiLePhanTram));
				bool flag = !this.PlayerA.Client.Running && !this.PlayerB.Client.Running;
				if (flag)
				{
					foreach (Players players in World.allConnectedChars.Values)
					{
						bool flag2 = !players.Client.TreoMay;
						if (flag2)
						{
							players.HeThongNhacNho("Thật đáng tiếc! Có 1 bên rời khỏi, tranh tài kết thúc!", 7, "PVP Chiến báo");
						}
					}
					DBA.ExeSqlCommand(string.Format("INSERT INTO TBL_XWWL_PVP (SanTapTen,A_NguoiChoi,B_NguoiChoi,AGietNguoiSoLuong,BGietNguoiSoLuong,A_ChayTronSoLan,B_ChayTronSoLan,AThuDuocCash,BThuDuocCash,TranhTaiKetQua)values({0},'{1}','{2}',{3},{4},{5},{6},{7},{8},'{9}')", new object[]
					{
						90,
						this.PlayerA.UserName,
						this.PlayerB.UserName,
						this.PlayerA.PVPScore,
						this.PlayerB.PVPScore,
						this.PlayerA.PVPEscapes,
						this.PlayerB.PVPEscapes,
						0,
						0,
						"双方弃权"
					}));
				}
				else
				{
					bool flag3 = !this.PlayerA.Client.Running;
					if (flag3)
					{
						this.PlayerB.CheckTheNumberOfIngotsInBaibaoge();
						this.PlayerB.KiemSoatCash_SoLuong(num, 1);
						RxjhClass.BachBaoCacRecord(this.PlayerB.Userid, this.PlayerB.UserName, 0.0, "90PVPThangLoi", 1, num);
						this.PlayerB.Save_CashData();
						foreach (Players players2 in World.allConnectedChars.Values)
						{
							bool flag4 = !players2.Client.TreoMay;
							if (flag4)
							{
								players2.HeThongNhacNho(string.Concat(new string[]
								{
									"Thật đáng tiếc! Bởi vì[",
									this.PlayerA.UserName,
									"]Giữa trận rời khỏi,[",
									this.PlayerB.UserName,
									"]thắng, thi đấu kết thúc!"
								}), 2, "PVP Chiến báo");
							}
						}
						DBA.ExeSqlCommand(string.Format("INSERT INTO TBL_XWWL_PVP (SanTapTen,A_NguoiChoi,B_NguoiChoi,AGietNguoiSoLuong,BGietNguoiSoLuong,A_ChayTronSoLan,B_ChayTronSoLan,AThuDuocCash,BThuDuocCash,TranhTaiKetQua)values({0},'{1}','{2}',{3},{4},{5},{6},{7},{8},'{9}')", new object[]
						{
							90,
							this.PlayerA.UserName,
							this.PlayerB.UserName,
							this.PlayerA.PVPScore,
							this.PlayerB.PVPScore,
							this.PlayerA.PVPEscapes,
							this.PlayerB.PVPEscapes,
							0,
							num,
							this.PlayerA.UserName + " 退出比赛"
						}));
						RxjhClass.Set_NguoiVinhDu_SoLieu(2, this.PlayerB.UserName, this.PlayerB.Player_Job, this.PlayerB.Player_Level, this.PlayerB.Player_Zx, this.PlayerB.GangName, string.Empty, this.PlayerB.PVPScore);
					}
					else
					{
						bool flag5 = !this.PlayerB.Client.Running;
						if (flag5)
						{
							this.PlayerA.CheckTheNumberOfIngotsInBaibaoge();
							this.PlayerA.KiemSoatCash_SoLuong(num, 1);
							RxjhClass.BachBaoCacRecord(this.PlayerA.Userid, this.PlayerA.UserName, 0.0, "PVPThangLoi", 1, num);
							this.PlayerA.Save_CashData();
							foreach (Players players3 in World.allConnectedChars.Values)
							{
								bool flag6 = !players3.Client.TreoMay;
								if (flag6)
								{
									players3.HeThongNhacNho(string.Concat(new string[]
									{
										"Thật đáng tiếc! Bởi vì[",
										this.PlayerB.UserName,
										"]Giữa trận rời khỏi,[",
										this.PlayerA.UserName,
										"] chiến thắng, cap cấp thi đấu kết thúc !"
									}), 2, "PVP Chiến báo");
								}
							}
							DBA.ExeSqlCommand(string.Format("INSERT INTO TBL_XWWL_PVP (SanTapTen,A_NguoiChoi,B_NguoiChoi,AGietNguoiSoLuong,BGietNguoiSoLuong,A_ChayTronSoLan,B_ChayTronSoLan,AThuDuocCash,BThuDuocCash,TranhTaiKetQua)values({0},'{1}','{2}',{3},{4},{5},{6},{7},{8},'{9}')", new object[]
							{
								90,
								this.PlayerA.UserName,
								this.PlayerB.UserName,
								this.PlayerA.PVPScore,
								this.PlayerB.PVPScore,
								this.PlayerA.PVPEscapes,
								this.PlayerB.PVPEscapes,
								num,
								0,
								this.PlayerB.UserName + " 退出比赛"
							}));
							RxjhClass.Set_NguoiVinhDu_SoLieu(2, this.PlayerA.UserName, this.PlayerA.Player_Job, this.PlayerA.Player_Level, this.PlayerA.Player_Zx, this.PlayerA.GangName, string.Empty, this.PlayerA.PVPScore);
						}
						else
						{
							bool flag7 = this.PlayerA.PVPScore > this.PlayerB.PVPScore;
							if (flag7)
							{
								this.PlayerA.CheckTheNumberOfIngotsInBaibaoge();
								this.PlayerA.KiemSoatCash_SoLuong(num, 1);
								RxjhClass.BachBaoCacRecord(this.PlayerA.Userid, this.PlayerA.UserName, 0.0, "90PVPThangLoi", 1, num);
								this.PlayerA.Save_CashData();
								foreach (Players players4 in World.allConnectedChars.Values)
								{
									bool flag8 = !players4.Client.TreoMay;
									if (flag8)
									{
										players4.HeThongNhacNho(string.Concat(new object[]
										{
											"Cao cấp thi đấu kết thúc,[",
											this.PlayerA.UserName,
											"][",
											this.PlayerA.PVPScore,
											"] VS [",
											this.PlayerB.UserName,
											"][",
											this.PlayerB.PVPScore,
											"] chiến thắng thu được",
											num,
											"Cash."
										}), 2, "PVP Chiến báo");
									}
								}
								Players playerA = this.PlayerA;
								int num2 = playerA.FLD_PVP_Piont + 1;
								playerA.FLD_PVP_Piont = num2;
								DBA.ExeSqlCommand(string.Format("INSERT INTO TBL_XWWL_PVP (SanTapTen,A_NguoiChoi,B_NguoiChoi,AGietNguoiSoLuong,BGietNguoiSoLuong,A_ChayTronSoLan,B_ChayTronSoLan,AThuDuocCash,BThuDuocCash,TranhTaiKetQua)values({0},'{1}','{2}',{3},{4},{5},{6},{7},{8},'{9}')", new object[]
								{
									90,
									this.PlayerA.UserName,
									this.PlayerB.UserName,
									this.PlayerA.PVPScore,
									this.PlayerB.PVPScore,
									this.PlayerA.PVPEscapes,
									this.PlayerB.PVPEscapes,
									num,
									0,
									this.PlayerA.UserName + " Chiến thắng"
								}));
								RxjhClass.Set_NguoiVinhDu_SoLieu(2, this.PlayerA.UserName, this.PlayerA.Player_Job, this.PlayerA.Player_Level, this.PlayerA.Player_Zx, this.PlayerA.GangName, string.Empty, this.PlayerA.PVPScore);
							}
							else
							{
								bool flag9 = this.PlayerA.PVPScore == this.PlayerB.PVPScore;
								if (flag9)
								{
									bool flag10 = this.PlayerA.PVPEscapes > this.PlayerB.PVPEscapes;
									if (flag10)
									{
										this.PlayerB.CheckTheNumberOfIngotsInBaibaoge();
										this.PlayerB.KiemSoatCash_SoLuong(num, 1);
										RxjhClass.BachBaoCacRecord(this.PlayerB.Userid, this.PlayerB.UserName, 0.0, "90PVPThangLoi", 1, num);
										this.PlayerB.Save_CashData();
										foreach (Players players5 in World.allConnectedChars.Values)
										{
											bool flag11 = !players5.Client.TreoMay;
											if (flag11)
											{
												players5.HeThongNhacNho(string.Concat(new object[]
												{
													"Cao cấp thi đấu kết thúc. Hòa nhau bởi vì",
													this.PlayerA.UserName,
													"chạy trốn quá nhiều lần. Hệ thống quyết ",
													this.PlayerB.UserName,
													"Chiến thắng, thu được ",
													num,
													"Cash!"
												}), 2, "PVP Chiến báo");
											}
										}
										Players playerB = this.PlayerB;
										int num3 = playerB.FLD_PVP_Piont + 1;
										playerB.FLD_PVP_Piont = num3;
										DBA.ExeSqlCommand(string.Format("INSERT INTO TBL_XWWL_PVP (SanTapTen,A_NguoiChoi,B_NguoiChoi,AGietNguoiSoLuong,BGietNguoiSoLuong,A_ChayTronSoLan,B_ChayTronSoLan,AThuDuocCash,BThuDuocCash,TranhTaiKetQua)values({0},'{1}','{2}',{3},{4},{5},{6},{7},{8},'{9}')", new object[]
										{
											90,
											this.PlayerA.UserName,
											this.PlayerB.UserName,
											this.PlayerA.PVPScore,
											this.PlayerB.PVPScore,
											this.PlayerA.PVPEscapes,
											this.PlayerB.PVPEscapes,
											0,
											num,
											"DiemSo相同," + this.PlayerB.UserName + " 获Thang"
										}));
										RxjhClass.Set_NguoiVinhDu_SoLieu(2, this.PlayerB.UserName, this.PlayerB.Player_Job, this.PlayerB.Player_Level, this.PlayerB.Player_Zx, this.PlayerB.GangName, string.Empty, this.PlayerB.PVPScore);
									}
									else
									{
										bool flag12 = this.PlayerA.PVPEscapes == this.PlayerB.PVPEscapes;
										if (flag12)
										{
											this.PlayerA.CheckTheNumberOfIngotsInBaibaoge();
											this.PlayerA.KiemSoatCash_SoLuong((int)((double)World.PhiVaoCua_ToiThieu * (1.0 - World.SanTapTienThue_TiLePhanTram)), 1);
											RxjhClass.BachBaoCacRecord(this.PlayerA.Userid, this.PlayerA.UserName, 0.0, "90PVP返还", 1, (int)((double)World.PhiVaoCua_ToiThieu * (1.0 - World.SanTapTienThue_TiLePhanTram)));
											this.PlayerA.Save_CashData();
											this.PlayerB.CheckTheNumberOfIngotsInBaibaoge();
											this.PlayerB.KiemSoatCash_SoLuong((int)((double)World.PhiVaoCua_ToiThieu * (1.0 - World.SanTapTienThue_TiLePhanTram)), 1);
											RxjhClass.BachBaoCacRecord(this.PlayerB.Userid, this.PlayerB.UserName, 0.0, "90PVP返还", 1, (int)((double)World.PhiVaoCua_ToiThieu * (1.0 - World.SanTapTienThue_TiLePhanTram)));
											this.PlayerB.Save_CashData();
											foreach (Players players6 in World.allConnectedChars.Values)
											{
												bool flag13 = !players6.Client.TreoMay;
												if (flag13)
												{
													players6.HeThongNhacNho("Thi đấu kết thúc, 2 bên hòa nhau!", 2, "PVP Chiến báo");
												}
											}
											DBA.ExeSqlCommand(string.Format("INSERT INTO TBL_XWWL_PVP (SanTapTen,A_NguoiChoi,B_NguoiChoi,AGietNguoiSoLuong,BGietNguoiSoLuong,A_ChayTronSoLan,B_ChayTronSoLan,AThuDuocCash,BThuDuocCash,TranhTaiKetQua)values({0},'{1}','{2}',{3},{4},{5},{6},{7},{8},'{9}')", new object[]
											{
												90,
												this.PlayerA.UserName,
												this.PlayerB.UserName,
												this.PlayerA.PVPScore,
												this.PlayerB.PVPScore,
												this.PlayerA.PVPEscapes,
												this.PlayerB.PVPEscapes,
												(int)((double)World.PhiVaoCua_ToiThieu * (1.0 - World.SanTapTienThue_TiLePhanTram)),
												(int)((double)World.PhiVaoCua_ToiThieu * (1.0 - World.SanTapTienThue_TiLePhanTram)),
												"Hoa局"
											}));
											RxjhClass.Set_NguoiVinhDu_SoLieu(2, this.PlayerA.UserName, this.PlayerA.Player_Job, this.PlayerA.Player_Level, this.PlayerA.Player_Zx, this.PlayerA.GangName, string.Empty, this.PlayerA.PVPScore);
											RxjhClass.Set_NguoiVinhDu_SoLieu(2, this.PlayerB.UserName, this.PlayerB.Player_Job, this.PlayerB.Player_Level, this.PlayerB.Player_Zx, this.PlayerB.GangName, string.Empty, this.PlayerB.PVPScore);
										}
										else
										{
											this.PlayerA.CheckTheNumberOfIngotsInBaibaoge();
											this.PlayerA.KiemSoatCash_SoLuong(num, 1);
											RxjhClass.BachBaoCacRecord(this.PlayerA.Userid, this.PlayerA.UserName, 0.0, "90PVPThuDuoc", 1, num);
											this.PlayerA.Save_CashData();
											foreach (Players players7 in World.allConnectedChars.Values)
											{
												bool flag14 = !players7.Client.TreoMay;
												if (flag14)
												{
													players7.HeThongNhacNho(string.Concat(new object[]
													{
														"Cao cấp thi đấu kết thúc, hòa nhau bới vì ",
														this.PlayerB.UserName,
														"Chạy trốn quá nhiều lần. Hệ thống phán định",
														this.PlayerA.UserName,
														"thắng ra, thu được",
														num,
														"Cash"
													}), 2, "PVP Chiến báo");
												}
											}
											Players playerA2 = this.PlayerA;
											int num4 = playerA2.FLD_PVP_Piont + 1;
											playerA2.FLD_PVP_Piont = num4;
											DBA.ExeSqlCommand(string.Format("INSERT INTO TBL_XWWL_PVP (SanTapTen,A_NguoiChoi,B_NguoiChoi,AGietNguoiSoLuong,BGietNguoiSoLuong,A_ChayTronSoLan,B_ChayTronSoLan,AThuDuocCash,BThuDuocCash,TranhTaiKetQua)values({0},'{1}','{2}',{3},{4},{5},{6},{7},{8},'{9}')", new object[]
											{
												90,
												this.PlayerA.UserName,
												this.PlayerB.UserName,
												this.PlayerA.PVPScore,
												this.PlayerB.PVPScore,
												this.PlayerA.PVPEscapes,
												this.PlayerB.PVPEscapes,
												num,
												0,
												"DiemSo相同," + this.PlayerA.UserName + " 获Thang"
											}));
											RxjhClass.Set_NguoiVinhDu_SoLieu(2, this.PlayerA.UserName, this.PlayerA.Player_Job, this.PlayerA.Player_Level, this.PlayerA.Player_Zx, this.PlayerA.GangName, string.Empty, this.PlayerA.PVPScore);
										}
									}
								}
								else
								{
									this.PlayerB.CheckTheNumberOfIngotsInBaibaoge();
									this.PlayerB.KiemSoatCash_SoLuong(num, 1);
									RxjhClass.BachBaoCacRecord(this.PlayerB.Userid, this.PlayerB.UserName, 0.0, "90PVPThuDuoc", 1, num);
									this.PlayerB.Save_CashData();
									foreach (Players players8 in World.allConnectedChars.Values)
									{
										bool flag15 = !players8.Client.TreoMay;
										if (flag15)
										{
											players8.HeThongNhacNho(string.Concat(new object[]
											{
												"Cao cấp thi đấu tranh tài kết thúc,[",
												this.PlayerB.UserName,
												"][",
												this.PlayerB.PVPScore,
												"] VS [",
												this.PlayerA.UserName,
												"][",
												this.PlayerA.PVPScore,
												"] Chiến thắng thu được ",
												num,
												"Cash."
											}), 2, "PVP Chiến báo");
										}
									}
									Players playerB2 = this.PlayerB;
									int num5 = playerB2.FLD_PVP_Piont + 1;
									playerB2.FLD_PVP_Piont = num5;
									DBA.ExeSqlCommand(string.Format("INSERT INTO TBL_XWWL_PVP (SanTapTen,A_NguoiChoi,B_NguoiChoi,AGietNguoiSoLuong,BGietNguoiSoLuong,A_ChayTronSoLan,B_ChayTronSoLan,AThuDuocCash,BThuDuocCash,TranhTaiKetQua)values({0},'{1}','{2}',{3},{4},{5},{6},{7},{8},'{9}')", new object[]
									{
										90,
										this.PlayerA.UserName,
										this.PlayerB.UserName,
										this.PlayerA.PVPScore,
										this.PlayerB.PVPScore,
										this.PlayerA.PVPEscapes,
										this.PlayerB.PVPEscapes,
										0,
										num,
										this.PlayerB.UserName + " 获Thang"
									}));
									RxjhClass.Set_NguoiVinhDu_SoLieu(2, this.PlayerB.UserName, this.PlayerB.Player_Job, this.PlayerB.Player_Level, this.PlayerB.Player_Zx, this.PlayerB.GangName, string.Empty, this.PlayerB.PVPScore);
								}
							}
						}
					}
				}
				int num6 = World.TinhToan_NguoiChoiDatCuoc_KetQua(this.PlayerA.PVPScore, this.PlayerB.PVPScore, 90);
				foreach (Players players9 in World.allConnectedChars.Values)
				{
					bool flag16 = !players9.Client.TreoMay;
					if (flag16)
					{
						players9.HeThongNhacNho("Game thi đấu thông thường kết thúc, con số mai mắn trong game là: " + num6.ToString() + string.Empty, 3, "Thông báo chẵn lẻ");
					}
				}
				World.Eve90Progress = 5;
				this.kssjgj = DateTime.Now.AddMinutes(1.0);
				this.ThoiGian3.Enabled = false;
				this.ThoiGian3.Close();
				this.ThoiGian3.Dispose();
				this.ThoiGian4 = new Timer(30000.0);
				this.ThoiGian4.Elapsed += this.ThoiGianKetThucSuKien4;
				this.ThoiGian4.Enabled = true;
				this.ThoiGian4.AutoReset = true;
				this.ThoiGian5 = new Timer(30000.0);
				this.ThoiGian5.Elapsed += this.ThoiGianKetThucSuKien5;
				this.ThoiGian5.Enabled = true;
				this.ThoiGian5.AutoReset = true;
				this.ThoiGian6.Enabled = false;
				this.ThoiGian6.Close();
				this.ThoiGian6.Dispose();
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "PVP ThoiGianKetThucSuKien3 error：" + ((ex != null) ? ex.ToString() : null));
				this.Dispose();
			}
		}

		// Token: 0x06000483 RID: 1155 RVA: 0x00027C88 File Offset: 0x00025E88
		public void ThoiGianKetThucSuKien4(object sender, ElapsedEventArgs e)
		{
			try
			{
				bool flag = (World.Eve90_ThoiGian = (int)this.kssjgj.Subtract(DateTime.Now).TotalSeconds) <= 0 || !this.PlayerA.Client.Running || !this.PlayerB.Client.Running;
				if (flag)
				{
					this.ThoiGian4.Enabled = false;
					this.ThoiGian4.Close();
					this.ThoiGian4.Dispose();
					World.Eve90Progress = 6;
					this.Dispose();
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "PVP ThoiGianKetThucSuKien4 error：" + ((ex != null) ? ex.ToString() : null));
			}
		}

		// Token: 0x06000484 RID: 1156 RVA: 0x00027D50 File Offset: 0x00025F50
		public void ThoiGianKetThucSuKien5(object sender, ElapsedEventArgs e)
		{
			try
			{
				this.ThoiGian5.Enabled = false;
				this.ThoiGian5.Close();
				this.ThoiGian5.Dispose();
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "PVP ThoiGianKetThucSuKien5 error：" + ((ex != null) ? ex.ToString() : null));
			}
		}

		// Token: 0x06000485 RID: 1157 RVA: 0x00027DBC File Offset: 0x00025FBC
		public void ThoiGianKetThucSuKien6(object sender, ElapsedEventArgs e)
		{
			try
			{
				bool flag = this.PlayerA.Client != null && this.PlayerA.Client.Running && this.PlayerB.Client != null && this.PlayerB.Client.Running;
				if (flag)
				{
					bool flag2 = this.PlayerA.CheckIfThePlayerIsInTheDuelZone(this.PlayerA);
					if (flag2)
					{
						bool flag3 = this.PlayerA.CharacterPKMode != 2;
						if (flag3)
						{
							this.PlayerA.SwitchPkMode(2);
						}
					}
					else
					{
						bool flag4 = this.PlayerA.PVPEscapes > World.SoLanTronThoat_ChoPhep;
						if (flag4)
						{
							bool flag5 = this.PlayerA.PVPScore > 0;
							if (flag5)
							{
								this.PlayerA.PVPScore--;
								this.PlayerA.HeThongNhacNho(string.Concat(new object[]
								{
									"Ngươi đã chạy trốn",
									this.PlayerA.PVPEscapes,
									"Lần, vượt qua hệ thống hạn chế",
									World.SoLanTronThoat_ChoPhep,
									"Lần, khấu trừ một phần!"
								}), 13, "Hệ thống cảnh cáo");
							}
							else
							{
								bool flag6 = this.PlayerA.PVPScore == 0;
								if (flag6)
								{
									this.PlayerA.CheckTheNumberOfIngotsInBaibaoge();
									bool flag7 = this.PlayerA.FLD_RXPIONT >= World.CashBiTru_SauKhiTruDiem;
									if (flag7)
									{
										this.PlayerA.KiemSoatCash_SoLuong(World.CashBiTru_SauKhiTruDiem, 0);
										RxjhClass.BachBaoCacRecord(this.PlayerA.Userid, this.PlayerA.UserName, 0.0, "90PVP逃跑扣除", 1, World.CashBiTru_SauKhiTruDiem);
										this.PlayerA.Save_CashData();
										this.PlayerA.HeThongNhacNho(string.Concat(new object[]
										{
											"Ngươi điểm bằng 0, đã mệt kế chạy trốn",
											this.PlayerA.PVPEscapes,
											"Lần, vượt qua hệ thống hạn chế",
											World.SoLanTronThoat_ChoPhep,
											"Lần, khấu trừ",
											World.CashBiTru_SauKhiTruDiem,
											"Cash!"
										}), 13, "Hệ thống cảnh cáo");
									}
									else
									{
										bool flag8 = this.PlayerA.Player_Money >= (long)World.TienBiTru_SauKhiTruDiem;
										if (flag8)
										{
											this.PlayerA.KiemSoatGold_SoLuong((long)World.TienBiTru_SauKhiTruDiem, 0);
											this.PlayerA.UpdateMoneyAndWeight();
											this.PlayerA.HeThongNhacNho(string.Concat(new object[]
											{
												"Ngươi điểm bằng 0, đã mệt kế chạy trốn",
												this.PlayerA.PVPEscapes,
												"Lần, vượt qua hệ thống hạn chế",
												World.SoLanTronThoat_ChoPhep,
												"Lần, khấu trừ",
												World.TienBiTru_SauKhiTruDiem,
												"Tiền bạc!"
											}), 13, "Hệ thống cảnh cáo");
										}
									}
								}
							}
						}
						else
						{
							bool flag9 = this.PlayerA.PVPEscapes >= 5;
							if (flag9)
							{
								this.PlayerA.HeThongNhacNho(string.Concat(new object[]
								{
									"Ngươi đã mệt kế chạy trốn",
									this.PlayerA.PVPEscapes,
									"Lần, vượt qua",
									World.SoLanTronThoat_ChoPhep,
									"Lần sau mỗi lần chạy trốn sẽ khấu trừ một phần.DiemSo bằng 0 Sẽ khấu trừ Cash Hoặc TienBac!"
								}), 13, "Hệ thống cảnh cáo");
							}
						}
						this.PlayerA.PVPEscapes++;
						this.PlayerA.Mobile(120f, 0f, 15f, 2301, 0);
					}
					bool flag10 = this.PlayerB.CheckIfThePlayerIsInTheDuelZone(this.PlayerB);
					if (flag10)
					{
						bool flag11 = this.PlayerB.CharacterPKMode != 2;
						if (flag11)
						{
							this.PlayerB.SwitchPkMode(2);
						}
					}
					else
					{
						bool flag12 = this.PlayerB.PVPEscapes > World.SoLanTronThoat_ChoPhep;
						if (flag12)
						{
							bool flag13 = this.PlayerB.PVPScore > 0;
							if (flag13)
							{
								this.PlayerB.PVPScore--;
								this.PlayerB.HeThongNhacNho(string.Concat(new object[]
								{
									"Ngươi đã mệt kế chạy trốn",
									this.PlayerB.PVPEscapes,
									"Lần, vượt qua hệ thống hạn chế",
									World.SoLanTronThoat_ChoPhep,
									"Lần, khấu trừ một phần!"
								}), 13, "Cảnh cáo");
							}
							else
							{
								bool flag14 = this.PlayerB.PVPScore == 0;
								if (flag14)
								{
									this.PlayerB.CheckTheNumberOfIngotsInBaibaoge();
									bool flag15 = this.PlayerB.FLD_RXPIONT >= World.CashBiTru_SauKhiTruDiem;
									if (flag15)
									{
										this.PlayerB.KiemSoatCash_SoLuong(World.CashBiTru_SauKhiTruDiem, 0);
										RxjhClass.BachBaoCacRecord(this.PlayerB.Userid, this.PlayerB.UserName, 0.0, "90PVP逃跑扣除", 1, World.CashBiTru_SauKhiTruDiem);
										this.PlayerB.Save_CashData();
										this.PlayerB.HeThongNhacNho(string.Concat(new object[]
										{
											"Ngươi điểm số hiện tại bằng 0 Lại đã mệt kế chạy trốn",
											this.PlayerB.PVPEscapes,
											"Lần, vượt qua hệ thống hạn chế",
											World.SoLanTronThoat_ChoPhep,
											"Lần, khấu trừ",
											World.CashBiTru_SauKhiTruDiem,
											"Cash！"
										}), 13, "Cảnh cáo");
									}
									else
									{
										bool flag16 = this.PlayerB.Player_Money >= (long)World.TienBiTru_SauKhiTruDiem;
										if (flag16)
										{
											this.PlayerB.KiemSoatGold_SoLuong((long)World.TienBiTru_SauKhiTruDiem, 0);
											this.PlayerB.UpdateMoneyAndWeight();
											this.PlayerB.HeThongNhacNho(string.Concat(new object[]
											{
												"Ngươi điểm số hiện tại bằng 0 Lại đã mệt kế chạy trốn",
												this.PlayerB.PVPEscapes,
												"Lần, vượt qua hệ thống hạn chế",
												World.SoLanTronThoat_ChoPhep,
												"Lần, khấu trừ",
												World.TienBiTru_SauKhiTruDiem,
												"Tiền bạc!"
											}), 13, "Cảnh cáo");
										}
									}
								}
							}
						}
						else
						{
							bool flag17 = this.PlayerB.PVPEscapes >= 5;
							if (flag17)
							{
								this.PlayerB.HeThongNhacNho(string.Concat(new object[]
								{
									"Ngươi đã mệt kế chạy trốn",
									this.PlayerB.PVPEscapes,
									"Lần, vượt qua",
									World.SoLanTronThoat_ChoPhep,
									"Lần sau mỗi lần chạy trốn sẽ khấu trừ một phần.Diem So bằng 0 Sẽ khấu trừ Cash Hoặc TienBac!"
								}), 13, "Cảnh cáo");
							}
						}
						this.PlayerB.PVPEscapes++;
						this.PlayerB.Mobile(120f, 0f, 15f, 2301, 0);
					}
					foreach (Players players in World.allConnectedChars.Values)
					{
						bool flag18 = players.NhanVatToaDo_BanDo == 2301 && players.CharacterFullServerID != this.PlayerA.CharacterFullServerID && players.CharacterFullServerID != this.PlayerB.CharacterFullServerID;
						if (flag18)
						{
							players.Mobile(529f, 1528f, 15f, 101, 0);
						}
					}
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "PVP ThoiGianKetThucSuKien6 error：" + ((ex != null) ? ex.ToString() : null));
				this.Dispose();
			}
		}

		// Token: 0x06000486 RID: 1158 RVA: 0x0002857C File Offset: 0x0002677C
		public void Dispose()
		{
			World.Eve90Progress = 0;
			World.Eve90_ThoiGian = 0;
			bool flag = this.ThoiGian1 != null;
			if (flag)
			{
				this.ThoiGian1.Enabled = false;
				this.ThoiGian1.Close();
				this.ThoiGian1.Dispose();
			}
			bool flag2 = this.ThoiGian2 != null;
			if (flag2)
			{
				this.ThoiGian2.Enabled = false;
				this.ThoiGian2.Close();
				this.ThoiGian2.Dispose();
			}
			bool flag3 = this.ThoiGian3 != null;
			if (flag3)
			{
				this.ThoiGian3.Enabled = false;
				this.ThoiGian3.Close();
				this.ThoiGian3.Dispose();
			}
			bool flag4 = this.ThoiGian4 != null;
			if (flag4)
			{
				this.ThoiGian4.Enabled = false;
				this.ThoiGian4.Close();
				this.ThoiGian4.Dispose();
			}
			bool flag5 = this.ThoiGian6 != null;
			if (flag5)
			{
				this.ThoiGian6.Enabled = false;
				this.ThoiGian6.Close();
				this.ThoiGian6.Dispose();
			}
			foreach (Players players in World.allConnectedChars.Values)
			{
				bool flag6 = players.NhanVatToaDo_BanDo == 2301;
				if (flag6)
				{
					players.Mobile(529f, 1528f, 15f, 101, 0);
					players.SwitchPkMode(0);
				}
			}
			this.PlayerA = null;
			this.PlayerB = null;
			World.evePlayers.Clear();
			World.evePlayers = null;
			World.EVEPVP = null;
		}

		// Token: 0x040001FC RID: 508
		private ThreadSafeDictionary<int, Players> playlist = new ThreadSafeDictionary<int, Players>();

		// Token: 0x040001FD RID: 509
		private Timer ThoiGian1;

		// Token: 0x040001FE RID: 510
		private Timer ThoiGian2;

		// Token: 0x040001FF RID: 511
		private Timer ThoiGian3;

		// Token: 0x04000200 RID: 512
		private Timer ThoiGian4;

		// Token: 0x04000201 RID: 513
		private Timer ThoiGian5;

		// Token: 0x04000202 RID: 514
		private Timer ThoiGian6;

		// Token: 0x04000203 RID: 515
		private DateTime kssj;

		// Token: 0x04000204 RID: 516
		private DateTime kssjgj;

		// Token: 0x04000205 RID: 517
		private int kssjint;

		// Token: 0x04000206 RID: 518
		private Players PlayerA;

		// Token: 0x04000207 RID: 519
		private Players PlayerB;
	}
}
