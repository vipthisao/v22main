using System;
using System.Collections.Generic;
using System.Data;
using System.Timers;
using RxjhServer.DbClss;

namespace RxjhServer
{
	// Token: 0x020000C1 RID: 193
	public class ThanMaDaiChienEventClass : IDisposable
	{
		// Token: 0x060011E2 RID: 4578 RVA: 0x001B3258 File Offset: 0x001B1458
		public ThanMaDaiChienEventClass()
		{
			try
			{
				World.List_PlayerHonChien.Clear();
				this.time_wait = DateTime.Now.AddMinutes((double)World.ThanMaDaiChien_TimeWait);
				World.ThanMaDaiChienProcess = 1;
				World.ThanMaDaiChien_WinerTeam = 0;
				World.TMDC_Than_CoQuan_Bac = 0;
				World.TMDC_Than_CoQuan_Nam = 0;
				World.TMDC_Than_CoQuan_Dong = 0;
				World.TMDC_Than_CoQuan_Tay = 0;
				World.TMDC_Ma_CoQuan_Bac = 0;
				World.TMDC_Ma_CoQuan_Nam = 0;
				World.TMDC_Ma_CoQuan_Dong = 0;
				World.TMDC_Ma_CoQuan_Tay = 0;
				this.SortTeam = 0;
				this.ResetProcess3 = DateTime.Now;
				this.ResetBXH_TMDC = DateTime.Now;
				this.ThoiGian1 = new Timer(1000.0);
				this.ThoiGian1.Elapsed += this.EventClassNew_Action;
				this.ThoiGian1.Enabled = true;
				this.ThoiGian1.AutoReset = true;
				foreach (Players players in World.allConnectedChars.Values)
				{
					players.GameNotice(1, 6317, string.Concat(World.ServerID), "");
					players.HeThongNhacNho("Thần Ma Đại Chiến đang diễn ra hãy nhanh chóng tham gia!!!", 7, "");
					players.HeThongNhacNho("Sử dụng lệnh : " + World.LenhThamGiaThanMaDaiChien + " để tham gia!!!", 7, "");
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "Thần Ma Đại Chiến Bắt Đầu error：" + ((ex != null) ? ex.ToString() : null));
			}
		}

		// Token: 0x060011E3 RID: 4579 RVA: 0x001B3418 File Offset: 0x001B1618
		public void EventClassNew_Action(object sender, ElapsedEventArgs e)
		{
			foreach (Players players in World.allConnectedChars.Values)
			{
				bool flag = players.GMMode != 0;
				if (flag)
				{
					players.HeThongNhacNho("ThanMaDaiChien_TienTrinh [" + World.ThanMaDaiChienProcess.ToString() + "]", 7, "");
				}
			}
			try
			{
				bool flag2 = World.ThanMaDaiChienProcess == 1;
				if (flag2)
				{
					int num = (int)this.time_wait.Subtract(DateTime.Now).TotalSeconds;
					int num2 = (int)this.time_wait.Subtract(DateTime.Now).TotalSeconds;
					bool flag3 = num <= 0;
					if (flag3)
					{
						World.ThanMaDaiChienProcess = 2;
					}
					this.time_wait_int = num;
					foreach (Players players2 in World.allConnectedChars.Values)
					{
						bool flag4 = players2.NhanVatToaDo_BanDo == 40101;
						if (flag4)
						{
							bool flag5 = num2 >= 60;
							if (flag5)
							{
								players2.GameNotice(4, 6318, (num2 / 60).ToString() + " phut", "");
							}
							else
							{
								players2.GameNotice(4, 6318, num2.ToString() + " giay", "");
							}
						}
					}
					bool flag6 = num < 15 && this.SortTeam == 0;
					if (flag6)
					{
						this.SortTeam = 1;
						foreach (ThanMaDaiChienTopClass thanMaDaiChienTopClass in World.List_Player_ThanMa.Values)
						{
							try
							{
								bool flag7 = thanMaDaiChienTopClass.NguoiChoi != null;
								if (flag7)
								{
									thanMaDaiChienTopClass.NguoiChoi.HeThongNhacNho("Tiến hành xếp team vui lòng chờ trong giây lát!!!", 24, "");
								}
							}
							catch
							{
							}
						}
						World.CreateTeam_ThanMa();
					}
				}
				else
				{
					bool flag8 = World.ThanMaDaiChienProcess == 2;
					if (flag8)
					{
						this.time_war = DateTime.Now.AddMinutes((double)World.ThanMaDaiChien_TimePlay);
						World.ThanMaDaiChienProcess = 3;
						this.AddTowerThanMaDaiChien();
						using (Dictionary<string, ThanMaDaiChienTopClass>.ValueCollection.Enumerator enumerator4 = World.List_Player_ThanMa.Values.GetEnumerator())
						{
							while (enumerator4.MoveNext())
							{
								ThanMaDaiChienTopClass thanMaDaiChienTopClass2 = enumerator4.Current;
								try
								{
									bool flag9 = thanMaDaiChienTopClass2.NguoiChoi != null;
									if (flag9)
									{
										bool flag10 = thanMaDaiChienTopClass2.Team == 2;
										if (flag10)
										{
											thanMaDaiChienTopClass2.NguoiChoi.Mobile(25f, 445f, 15f, 40101, 0);
											thanMaDaiChienTopClass2.NguoiChoi.UpdateEquipmentEffects(0);
											bool flag11 = thanMaDaiChienTopClass2.NguoiChoi.CharacterPKMode != 2;
											if (flag11)
											{
												thanMaDaiChienTopClass2.NguoiChoi.SwitchPkMode(2);
											}
										}
										else
										{
											bool flag12 = thanMaDaiChienTopClass2.Team == 1;
											if (flag12)
											{
												thanMaDaiChienTopClass2.NguoiChoi.Mobile(25f, -445f, 15f, 40101, 0);
												thanMaDaiChienTopClass2.NguoiChoi.UpdateEquipmentEffects(0);
												bool flag13 = thanMaDaiChienTopClass2.NguoiChoi.CharacterPKMode != 2;
												if (flag13)
												{
													thanMaDaiChienTopClass2.NguoiChoi.SwitchPkMode(2);
												}
											}
										}
									}
								}
								catch
								{
								}
							}
							goto IL_791;
						}
					}
					bool flag14 = World.ThanMaDaiChienProcess == 3;
					if (flag14)
					{
						bool flag15 = DateTime.Now.Subtract(this.ResetProcess3).TotalMilliseconds <= 10000.0;
						if (flag15)
						{
							goto IL_791;
						}
						this.ResetProcess3 = DateTime.Now;
						this.time_war_int = (int)this.time_war.Subtract(DateTime.Now).TotalSeconds;
						bool flag16 = World.ThanMaDaiChien_WinerTeam != 0;
						if (flag16)
						{
							bool flag17 = World.ThanMaDaiChien_WinerTeam == 1;
							if (flag17)
							{
								foreach (Players players3 in World.allConnectedChars.Values)
								{
									bool flag18 = players3.NhanVatToaDo_BanDo == 40101;
									if (flag18)
									{
										players3.HeThongNhacNho("Phá trụ thành công!!! Phe [Thần] giành Chiến Thắng !!!", 7, "");
									}
								}
								World.ThanMaDaiChienProcess = 4;
							}
							else
							{
								bool flag19 = World.ThanMaDaiChien_WinerTeam == 2;
								if (flag19)
								{
									foreach (Players players4 in World.allConnectedChars.Values)
									{
										bool flag20 = players4.NhanVatToaDo_BanDo == 40101;
										if (flag20)
										{
											players4.HeThongNhacNho("Phá trụ thành công!!! Phe [Ma] giành Chiến Thắng !!!", 7, "");
										}
									}
									World.ThanMaDaiChienProcess = 4;
								}
							}
						}
						bool flag21 = this.time_war_int > 0;
						if (flag21)
						{
							goto IL_791;
						}
						World.ThanMaDaiChienProcess = 4;
						using (IEnumerator<Players> enumerator7 = World.allConnectedChars.Values.GetEnumerator())
						{
							while (enumerator7.MoveNext())
							{
								Players players5 = enumerator7.Current;
								bool flag22 = players5.NhanVatToaDo_BanDo == 40101;
								if (flag22)
								{
									players5.HeThongNhacNho("Đã hết thời gian, [Thần] - [Ma] Hoà nhau!!!", 7, "");
								}
							}
							goto IL_791;
						}
					}
					bool flag23 = World.ThanMaDaiChienProcess == 4;
					if (flag23)
					{
						this.time_end = DateTime.Now.AddMinutes((double)World.ThanMaDaiChien_TimeEnd);
						World.ThanMaDaiChienProcess = 5;
						World.TMDC_Ranking_Reward();
						bool flag24 = World.ThanMaDaiChien_WinerTeam != 0;
						if (flag24)
						{
							TMDCRewardSettingsClass rewards_By_WinLoseDraw = TMDCRewardSettingsClass.GetRewards_By_WinLoseDraw(1);
							TMDCRewardSettingsClass rewards_By_WinLoseDraw2 = TMDCRewardSettingsClass.GetRewards_By_WinLoseDraw(2);
							using (Dictionary<string, ThanMaDaiChienTopClass>.ValueCollection.Enumerator enumerator8 = World.List_Player_ThanMa.Values.GetEnumerator())
							{
								while (enumerator8.MoveNext())
								{
									ThanMaDaiChienTopClass thanMaDaiChienTopClass3 = enumerator8.Current;
									try
									{
										bool flag25 = thanMaDaiChienTopClass3.NguoiChoi != null;
										if (flag25)
										{
											bool flag26 = thanMaDaiChienTopClass3.Team == World.ThanMaDaiChien_WinerTeam;
											if (flag26)
											{
												thanMaDaiChienTopClass3.NguoiChoi.AddRewardsFromEvent(rewards_By_WinLoseDraw.Bonus_VoHoang, rewards_By_WinLoseDraw.Bonus_VoHuan, rewards_By_WinLoseDraw.Bonus_Gold, rewards_By_WinLoseDraw.Bonus_Cash, rewards_By_WinLoseDraw.Bonus_Item);
											}
											else
											{
												thanMaDaiChienTopClass3.NguoiChoi.AddRewardsFromEvent(rewards_By_WinLoseDraw2.Bonus_VoHoang, rewards_By_WinLoseDraw2.Bonus_VoHuan, rewards_By_WinLoseDraw2.Bonus_Gold, rewards_By_WinLoseDraw2.Bonus_Cash, rewards_By_WinLoseDraw2.Bonus_Item);
											}
										}
									}
									catch
									{
									}
								}
								goto IL_791;
							}
						}
						TMDCRewardSettingsClass rewards_By_WinLoseDraw3 = TMDCRewardSettingsClass.GetRewards_By_WinLoseDraw(3);
						using (Dictionary<string, ThanMaDaiChienTopClass>.ValueCollection.Enumerator enumerator9 = World.List_Player_ThanMa.Values.GetEnumerator())
						{
							while (enumerator9.MoveNext())
							{
								ThanMaDaiChienTopClass thanMaDaiChienTopClass4 = enumerator9.Current;
								try
								{
									bool flag27 = thanMaDaiChienTopClass4.NguoiChoi != null;
									if (flag27)
									{
										thanMaDaiChienTopClass4.NguoiChoi.AddRewardsFromEvent(rewards_By_WinLoseDraw3.Bonus_VoHoang, rewards_By_WinLoseDraw3.Bonus_VoHuan, rewards_By_WinLoseDraw3.Bonus_Gold, rewards_By_WinLoseDraw3.Bonus_Cash, rewards_By_WinLoseDraw3.Bonus_Item);
									}
								}
								catch
								{
								}
							}
							goto IL_791;
						}
					}
					bool flag28 = World.ThanMaDaiChienProcess == 5;
					if (flag28)
					{
						int num3 = (int)this.time_end.Subtract(DateTime.Now).TotalMilliseconds;
						bool flag29 = num3 < 0;
						if (flag29)
						{
							this.Dispose();
						}
					}
				}
				IL_791:;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, string.Concat(new object[]
				{
					"Thần Ma Đại Chiến EventClass error [ Tiến Trình : ",
					World.ThanMaDaiChienProcess,
					" ] : ",
					(ex != null) ? ex.ToString() : null
				}));
			}
			try
			{
				bool flag30 = World.ThanMaDaiChienProcess >= 2 && World.ThanMaDaiChienProcess < 5 && (DateTime.Now.Subtract(this.ResetBXH_TMDC).TotalMilliseconds > 30000.0 || World.ThanMaDaiChienProcess == 4);
				if (flag30)
				{
					foreach (ThanMaDaiChienTopClass thanMaDaiChienTopClass5 in World.List_Player_ThanMa.Values)
					{
						bool flag31 = thanMaDaiChienTopClass5.NguoiChoi != null;
						if (flag31)
						{
							try
							{
								string tenNhanVat = thanMaDaiChienTopClass5.TenNhanVat;
								thanMaDaiChienTopClass5.DiemSatThuongTru = ThanMaDaiChienTopClass.Get_DiemSatThuongTru(thanMaDaiChienTopClass5.SatThuongTru);
								DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT TenNhanVat from ThanMaDaiChienTop where TenNhanVat ='{0}'", tenNhanVat));
								bool flag32 = dbtoDataTable != null && dbtoDataTable.Rows.Count > 0;
								if (flag32)
								{
									DBA.ExeSqlCommand(string.Format("UPDATE ThanMaDaiChienTop SET BangPhai='{1}',DangCap={2},DiemSo={3},DiemSatThuongTru={4},SatThuongTru={5} WHERE TenNhanVat='{0}'", new object[] { tenNhanVat, thanMaDaiChienTopClass5.BangPhai, thanMaDaiChienTopClass5.DangCap, thanMaDaiChienTopClass5.DiemSo, thanMaDaiChienTopClass5.DiemSatThuongTru, thanMaDaiChienTopClass5.SatThuongTru }));
								}
								else
								{
									DBA.ExeSqlCommand(string.Format("INSERT INTO ThanMaDaiChienTop (TenNhanVat,BangPhai,TheLuc,DangCap,NgheNghiep,DiemSo,Team, DiemSatThuongTru, SatThuongTru)values('{0}','{1}','{2}',{3},{4},{5},{6},{7},{8})", new object[] { tenNhanVat, thanMaDaiChienTopClass5.BangPhai, thanMaDaiChienTopClass5.TheLuc, thanMaDaiChienTopClass5.DangCap, thanMaDaiChienTopClass5.NgheNghiep, thanMaDaiChienTopClass5.DiemSo, thanMaDaiChienTopClass5.Team, thanMaDaiChienTopClass5.DiemSatThuongTru, thanMaDaiChienTopClass5.SatThuongTru }));
								}
								dbtoDataTable.Dispose();
							}
							catch (Exception ex2)
							{
								Form1.WriteLine(1, "Thần Ma Đại Chiến Update Database error：" + ((ex2 != null) ? ex2.ToString() : null));
								Form1.WriteLine(100, "Thần Ma Đại Chiến Update Database  error：" + ((ex2 != null) ? ex2.ToString() : null));
							}
						}
					}
				}
			}
			catch (Exception ex3)
			{
				Form1.WriteLine(1, "Thế lực chiến Cập nhật bảng điểm Database Error : " + ((ex3 != null) ? ex3.ToString() : null));
			}
		}

		// Token: 0x060011E4 RID: 4580 RVA: 0x001B3FFC File Offset: 0x001B21FC
		public void AddTowerThanMaDaiChien()
		{
			World.AddNpc(16271, 25f, 445f, 40101, "", 0f, 0f, 2);
			World.AddNpc(16270, 25f, -445f, 40101, "", 0f, 1f, 1);
			World.AddNpc(804, -52f, 258f, 40101, "Ma_Nam", 0f, 1f, 0);
			World.AddNpc(804, 67f, 700f, 40101, "Ma_Bac", 0f, 0f, 0);
			World.AddNpc(804, -216f, 425f, 40101, "Ma_Tay", 1f, 0f, 0);
			World.AddNpc(804, 236f, 543f, 40101, "Ma_Dong", -1f, 0f, 0);
			World.AddNpc(804, 233f, -426f, 40101, "Than_Dong", -1f, 0f, 0);
			World.AddNpc(804, 55f, -707f, 40101, "Than_Nam", 0f, 1f, 0);
			World.AddNpc(804, -222f, -538f, 40101, "Than_Tay", 1f, 0f, 0);
			World.AddNpc(804, 58f, -273f, 40101, "Than_Bac", 0f, 0f, 0);
			World.AddNpc(15371, 0f, 198f, 40101, "KeyMa_Nam", 0f, 1f, 2);
			World.TMDC_Ma_CoQuan_Nam = 1;
			World.AddNpc(15371, 0f, 757f, 40101, "KeyMa_Bac", 0f, 0f, 2);
			World.TMDC_Ma_CoQuan_Bac = 1;
			World.AddNpc(15371, -270f, 478f, 40101, "KeyMa_Tay", 1f, 0f, 2);
			World.TMDC_Ma_CoQuan_Tay = 1;
			World.AddNpc(15371, 295f, 483f, 40101, "KeyMa_Dong", -1f, 0f, 2);
			World.TMDC_Ma_CoQuan_Dong = 1;
			World.AddNpc(15371, 280f, -487f, 40101, "KeyThan_Dong", -1f, 0f, 1);
			World.TMDC_Than_CoQuan_Dong = 1;
			World.AddNpc(15371, 0f, -770f, 40101, "KeyThan_Nam", 0f, 1f, 1);
			World.TMDC_Than_CoQuan_Nam = 1;
			World.AddNpc(15371, -276f, -477f, 40101, "KeyThan_Tay", 1f, 0f, 1);
			World.TMDC_Than_CoQuan_Tay = 1;
			World.AddNpc(15371, 0f, -200f, 40101, "KeyThan_Bac", 0f, 0f, 1);
			World.TMDC_Than_CoQuan_Bac = 1;
		}

		// Token: 0x060011E5 RID: 4581 RVA: 0x001B4330 File Offset: 0x001B2530
		public void Dispose()
		{
			try
			{
				Form1.WriteLine(2, "Thế lực chiến Kết Thúc!!!!");
				foreach (Players players in World.allConnectedChars.Values)
				{
					bool flag = players.NhanVatToaDo_BanDo == 40101;
					if (flag)
					{
						players.ThanMaDaiChien_PlayerTeam = 0;
						players.Mobile(420f, 1550f, 15f, 101, 0);
					}
				}
				World.ThanMaDaiChienProcess = 0;
				World.ThanMaDaiChien_WinerTeam = 0;
				World.TMDC_Than_CoQuan_Bac = 0;
				World.TMDC_Than_CoQuan_Nam = 0;
				World.TMDC_Than_CoQuan_Dong = 0;
				World.TMDC_Than_CoQuan_Tay = 0;
				World.TMDC_Ma_CoQuan_Bac = 0;
				World.TMDC_Ma_CoQuan_Nam = 0;
				World.TMDC_Ma_CoQuan_Dong = 0;
				World.TMDC_Ma_CoQuan_Tay = 0;
				bool flag2 = World.List_Player_ThanMa.Count > 0;
				if (flag2)
				{
					World.List_Player_ThanMa.Clear();
				}
				bool flag3 = this.ThoiGian1 != null;
				if (flag3)
				{
					this.ThoiGian1.Enabled = false;
					this.ThoiGian1.Close();
					this.ThoiGian1.Dispose();
					this.ThoiGian1 = null;
				}
				bool flag4 = World.PBThanMaDaiChien != null;
				if (flag4)
				{
					World.PBThanMaDaiChien = null;
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "Thần Ma Đại Chiến Dispose() error：" + ((ex != null) ? ex.ToString() : null));
			}
		}

		// Token: 0x04000B80 RID: 2944
		private Timer ThoiGian1;

		// Token: 0x04000B81 RID: 2945
		private DateTime time_wait;

		// Token: 0x04000B82 RID: 2946
		private DateTime time_war;

		// Token: 0x04000B83 RID: 2947
		private DateTime time_end;

		// Token: 0x04000B84 RID: 2948
		private int time_wait_int;

		// Token: 0x04000B85 RID: 2949
		private int time_war_int;

		// Token: 0x04000B86 RID: 2950
		private DateTime ResetProcess3;

		// Token: 0x04000B87 RID: 2951
		private DateTime ResetBXH_TMDC;

		// Token: 0x04000B88 RID: 2952
		private int SortTeam = 1;
	}
}
