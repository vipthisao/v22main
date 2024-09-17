using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Timers;
using RxjhServer.DbClss;

namespace RxjhServer
{
	// Token: 0x020000F0 RID: 240
	public class X_Bang_Phai_Chien_MonChien
	{
		// Token: 0x060014A3 RID: 5283 RVA: 0x001E9290 File Offset: 0x001E7490
		public X_Bang_Phai_Chien_MonChien()
		{
			try
			{
				World.MonChien_ProgressNew = 1;
				World.HelpList = new Dictionary<int, X_Bang_Chien_Class>();
				this.dateTime_0 = DateTime.Now.AddMinutes(10.0);
				this.timer_0 = new Timer(60000.0);
				this.timer_0.Elapsed += this.timer_0_Elapsed;
				this.timer_0.Enabled = true;
				this.timer_0.AutoReset = true;
				foreach (Players players in World.allConnectedChars.Values)
				{
					players.RollingAnnouncement(4500);
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "血BangChien PrepareTheChronographTimeEndEvent error：" + ((ex != null) ? ex.ToString() : null));
			}
		}

		// Token: 0x060014A4 RID: 5284 RVA: 0x001E93AC File Offset: 0x001E75AC
		public void timer_0_Elapsed(object sender, ElapsedEventArgs e)
		{
			try
			{
				int num = (int)this.dateTime_0.Subtract(DateTime.Now).TotalSeconds;
				foreach (Players players in World.allConnectedChars.Values)
				{
					players.HeThongNhacNho("Bang chiến thời gian còn lại " + ((num + 59) / 60).ToString() + " phút. Mời bang chủ triệu tập thành viên đến Thượng quan thanh tham gia", 6, "Bang chiến thông báo");
				}
				bool flag = num <= 0;
				if (flag)
				{
					this.timer_0.Enabled = false;
					this.timer_0.Close();
					this.timer_0.Dispose();
					foreach (X_Bang_Chien_Class x_Bang_Chien_Class in World.HelpList.Values)
					{
						using (new Lock(x_Bang_Chien_Class.DanhSachUngVien, "BangChienDanhSachUngVien"))
						{
							foreach (Players players2 in x_Bang_Chien_Class.DanhSachUngVien.Values)
							{
								players2.SystemNotification("Môn chiến phối đôi thành công, mời chuẩn bị sẵn sàng chiến đấu, 10 Giây sau bắt đầu bang chiến!");
							}
						}
					}
					this.dateTime_1 = DateTime.Now.AddSeconds(10.0);
					this.timer_1 = new Timer(5000.0);
					this.timer_1.Elapsed += this.PrepareTheChronographTimeEndEvent;
					this.timer_1.Enabled = true;
					this.timer_1.AutoReset = true;
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "BangChien 申请记时器KetThucSuKien error：" + ((ex != null) ? ex.ToString() : null));
			}
		}

		// Token: 0x060014A5 RID: 5285 RVA: 0x001E9618 File Offset: 0x001E7818
		public void PrepareTheChronographTimeEndEvent(object sender, ElapsedEventArgs e)
		{
			try
			{
				bool flag = (int)this.dateTime_1.Subtract(DateTime.Now).TotalSeconds <= 0;
				if (flag)
				{
					foreach (X_Bang_Chien_Class x_Bang_Chien_Class in World.HelpList.Values)
					{
						foreach (Players players in x_Bang_Chien_Class.DanhSachUngVien.Values)
						{
							bool flag2 = players.Player_Level < 100 || players.NhanVatToaDo_BanDo != 1201 || players.NhanVat_HP <= 0 || players.PlayerTuVong || players.Exiting;
							if (flag2)
							{
								Form1.WriteLine(88, string.Concat(new object[]
								{
									"BangPhai[",
									x_Bang_Chien_Class.DangKyTenBangPhai,
									"]成员[",
									players.UserName,
									"]不符合参加门战条件|DangCap:",
									players.Player_Level,
									"|BanDo:",
									players.NhanVatToaDo_BanDo,
									"|SinhMenh:",
									players.NhanVat_HP,
									"|退出:",
									players.Exiting.ToString(),
									"|进店:",
									players.InTheShop.ToString(),
									"|TuVong:",
									players.PlayerTuVong.ToString()
								}));
								x_Bang_Chien_Class.DanhSachUngVien.Remove(players.CharacterFullServerID);
								bool flag3 = x_Bang_Chien_Class.DanhSachUngVien.Count < 5;
								if (flag3)
								{
									Form1.WriteLine(88, "BangPhai[" + x_Bang_Chien_Class.DangKyTenBangPhai + "]参战人数小于5人被取消参战资格.");
									using (new Lock(World.HelpList, "HelpList"))
									{
										World.HelpList.Remove(x_Bang_Chien_Class.DangKy_BangPhaiID);
										bool flag4 = World.HelpNameList != null && World.HelpNameList.Count > 0 && World.HelpNameList.ContainsKey(x_Bang_Chien_Class.DangKy_BangPhaiID);
										if (flag4)
										{
											World.HelpNameList.Remove(x_Bang_Chien_Class.DangKy_BangPhaiID);
										}
									}
								}
							}
						}
					}
					bool flag5 = World.HelpList.Count < 2;
					if (flag5)
					{
						Form1.WriteLine(88, "参加BangChienBangPhai数小于2个BangPhai,BangChien取消.");
						foreach (X_Bang_Chien_Class x_Bang_Chien_Class2 in World.HelpList.Values)
						{
							foreach (Players players2 in x_Bang_Chien_Class2.DanhSachUngVien.Values)
							{
								players2.SafeMode = 0;
								bool flag6 = players2.GangCharacterLevel == 6;
								if (flag6)
								{
									players2.HeThongNhacNho("由于没有匹配的BangPhai无法进行BangChien,系统返还" + World.HeThong_MonChien_CanCash.ToString() + "Cash.", 6, "Bang chiến nhắc nhở");
									players2.CheckTheNumberOfIngotsInBaibaoge();
									players2.KiemSoatCash_SoLuong(World.HeThong_MonChien_CanCash, 1);
									players2.Save_CashData();
									Form1.WriteLine(88, string.Concat(new object[]
									{
										"返回BangPhai帮主[",
										players2.UserName,
										"]",
										World.HeThong_MonChien_CanCash,
										"Cash"
									}));
								}
								else
								{
									players2.HeThongNhacNho("由于没有匹配的BangPhai无法进行门战.", 6, "Bang chiến nhắc nhở");
								}
							}
						}
						World.BangChienThang_ID = 0;
						bool flag7 = World.HelpNameList != null && World.HelpNameList.Count > 0;
						if (flag7)
						{
							World.HelpNameList.Clear();
						}
						this.Dispose();
					}
					else
					{
						World.MonChien_ProgressNew = 2;
						World.CoMoRa_HeThong_MonChien = 0;
						this.timer_1.Enabled = false;
						this.timer_1.Close();
						this.timer_1.Dispose();
						this.dateTime_2 = DateTime.Now.AddMinutes(30.0);
						this.timer_2 = new Timer(60000.0);
						this.timer_2.Elapsed += this.StartToFightTheChronographTimeEndEvent;
						this.timer_2.Enabled = true;
						this.timer_2.AutoReset = true;
						int num = 0;
						int num2 = 0;
						int num3 = 0;
						foreach (X_Bang_Chien_Class x_Bang_Chien_Class3 in World.HelpList.Values)
						{
							switch (num)
							{
							case 0:
								num2 = 0;
								num3 = 300;
								break;
							case 1:
								num2 = -300;
								num3 = 0;
								break;
							case 2:
								num2 = 300;
								num3 = 0;
								break;
							case 3:
								num2 = 0;
								num3 = -300;
								break;
							}
							using (new Lock(x_Bang_Chien_Class3.DanhSachUngVien, "BangChienDanhSachUngVien"))
							{
								foreach (Players players3 in x_Bang_Chien_Class3.DanhSachUngVien.Values)
								{
									players3.Mobile((float)num2, (float)num3, 15f, 7301, 0);
									players3.HelpStartPrompt(1, 0);
									players3.SystemNotification("Bang chiến Bắt đầu, thỏa thích chém giết đi. Cuối cùng bang chiến thắng Sẽ có cơ hội tăng lên Level!");
									players3.SwitchPkMode(2);
									players3.SafeMode = 0;
								}
							}
							num++;
						}
					}
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "BangChien PrepareTheChronographTimeEndEvent error：" + ((ex != null) ? ex.ToString() : null));
			}
		}

		// Token: 0x060014A6 RID: 5286 RVA: 0x001E9D0C File Offset: 0x001E7F0C
		public void StartToFightTheChronographTimeEndEvent(object sender, ElapsedEventArgs e)
		{
			try
			{
				this.BangDiem.Clear();
				int num = (int)this.dateTime_2.Subtract(DateTime.Now).TotalSeconds;
				foreach (X_Bang_Chien_Class x_Bang_Chien_Class in World.HelpList.Values)
				{
					this.BangDiem.Add(x_Bang_Chien_Class.DangKyTenBangPhai, x_Bang_Chien_Class.DiemSoHienTai);
				}
				int num2 = 0;
				string text = string.Empty;
				foreach (KeyValuePair<string, int> keyValuePair in this.BangDiem.OrderByDescending(delegate(KeyValuePair<string, int> keyValuePair_0)
				{
					KeyValuePair<string, int> keyValuePair2 = keyValuePair_0;
					return keyValuePair2.Value;
				}))
				{
					bool flag = num2 >= 3;
					if (flag)
					{
						break;
					}
					text = string.Concat(new object[] { text, keyValuePair.Key, ":", keyValuePair.Value, " " });
					num2++;
				}
				foreach (X_Bang_Chien_Class x_Bang_Chien_Class2 in World.HelpList.Values)
				{
					foreach (Players players in x_Bang_Chien_Class2.DanhSachUngVien.Values)
					{
						bool flag2 = players.NhanVatToaDo_BanDo == 7301;
						if (flag2)
						{
							players.HeThongNhacNho(text, 7, "Điểm số xê\u0301p ha\u0323ng");
						}
					}
				}
				bool flag3 = num <= 60;
				if (flag3)
				{
					foreach (X_Bang_Chien_Class x_Bang_Chien_Class3 in World.HelpList.Values)
					{
						foreach (Players players2 in x_Bang_Chien_Class3.DanhSachUngVien.Values)
						{
							bool flag4 = players2.NhanVatToaDo_BanDo == 7301;
							if (flag4)
							{
								players2.HeThongNhacNho("混战ThoiGian最后剩余" + num.ToString() + "秒,加油吧.", 6, "Bang chiến nhắc nhở");
							}
						}
					}
				}
				bool flag5 = num <= 0;
				if (flag5)
				{
					World.MonChien_ProgressNew = 3;
					World.CoMoRa_HeThong_MonChien = 0;
					foreach (X_Bang_Chien_Class x_Bang_Chien_Class4 in World.HelpList.Values)
					{
						foreach (Players players3 in x_Bang_Chien_Class4.DanhSachUngVien.Values)
						{
							bool flag6 = players3.NhanVatToaDo_BanDo == 7301;
							if (flag6)
							{
								players3.SafeMode = 1;
								players3.HeThongNhacNho("混战ThoiGianKetThuc,请等待10秒公布混战结果!", 6, "Bang chiến nhắc nhở");
							}
						}
					}
					this.timer_2.Enabled = false;
					this.timer_2.Close();
					this.timer_2.Dispose();
					this.timer_3 = new Timer(10000.0);
					this.timer_3.Elapsed += this.ThoiGianKetThucSuKien3;
					this.timer_3.Enabled = true;
					this.timer_3.AutoReset = false;
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(100, "BangChien StartToFightTheChronographTimeEndEvent error：" + ((ex != null) ? ex.ToString() : null));
			}
		}

		// Token: 0x060014A7 RID: 5287 RVA: 0x001EA1D4 File Offset: 0x001E83D4
		public void ThoiGianKetThucSuKien3(object sender, ElapsedEventArgs e)
		{
			try
			{
				int num = 0;
				int num2 = 0;
				int num3 = 0;
				foreach (X_Bang_Chien_Class x_Bang_Chien_Class in World.HelpList.Values)
				{
					bool flag = x_Bang_Chien_Class.DiemSoHienTai > num3;
					if (flag)
					{
						num3 = x_Bang_Chien_Class.DiemSoHienTai;
						num2 = x_Bang_Chien_Class.DangKy_BangPhaiID;
						num = x_Bang_Chien_Class.DiemSoHienTai;
					}
				}
				bool flag2 = num > 0;
				if (flag2)
				{
					int num4 = 0;
					foreach (X_Bang_Chien_Class x_Bang_Chien_Class2 in World.HelpList.Values)
					{
						bool flag3 = x_Bang_Chien_Class2.DiemSoHienTai == num;
						if (flag3)
						{
							num4++;
						}
					}
					bool flag4 = num4 == 1;
					if (flag4)
					{
						using (Dictionary<int, X_Bang_Chien_Class>.ValueCollection.Enumerator enumerator3 = World.HelpList.Values.GetEnumerator())
						{
							while (enumerator3.MoveNext())
							{
								X_Bang_Chien_Class x_Bang_Chien_Class3 = enumerator3.Current;
								bool flag5 = x_Bang_Chien_Class3.DangKy_BangPhaiID == num2;
								if (flag5)
								{
									DBA.ExeSqlCommand(string.Format("UPDATE TBL_XWWL_Guild SET BangPhaiVoHuan=BangPhaiVoHuan+5000,ThanhDanh=ThanhDanh+3,Thang=Thang+1 WHERE ID='{0}'", x_Bang_Chien_Class3.DangKy_BangPhaiID));
									Players players = World.KiemTra_Ten_NguoiChoi(x_Bang_Chien_Class3.BangPhaiMonChu);
									bool flag6 = players != null;
									if (flag6)
									{
										bool flag7 = players.NhanVatToaDo_BanDo == 7301;
										if (flag7)
										{
											try
											{
												int player_Job = players.Player_Job;
												int player_Zx = players.Player_Zx;
												players.UpdateBangPhai_Level(players.UserName);
												RxjhClass.SetBangPhaiVinhDuSoLieu(x_Bang_Chien_Class3.DangKyTenBangPhai, x_Bang_Chien_Class3.BangPhaiMonChu, x_Bang_Chien_Class3.DangCap, player_Job, player_Zx, 1);
												players.HeThongNhacNho("BangChienThangLoi,ThangLoi Điểm số[+1] BangPhaiVoHuan[+5000] Danh vọng[+3].", 6, "Bang chiến nhắc nhở");
												foreach (Players players2 in x_Bang_Chien_Class3.DanhSachUngVien.Values)
												{
													bool flag8 = players2.NhanVatToaDo_BanDo == 7301;
													if (flag8)
													{
														this.jlwp(players2, true);
													}
												}
												World.BangChienThang_ID = x_Bang_Chien_Class3.DangKy_BangPhaiID;
												World.GuiThongBao("[" + x_Bang_Chien_Class3.DangKyTenBangPhai + "]取得BangChienThangLoi，ThuDuoc5000BangPhaiVoHuan,所有参战人员ThuDuoc获Thang奖励");
												continue;
											}
											catch (Exception ex)
											{
												Form1.WriteLine(1, "BangChien SetBangPhaiVinhDuSoLieu() error：" + ((ex != null) ? ex.ToString() : null));
												Form1.WriteLine(100, "BangChien SetBangPhaiVinhDuSoLieu()  error：" + ((ex != null) ? ex.ToString() : null));
												continue;
											}
										}
										foreach (Players players3 in x_Bang_Chien_Class3.DanhSachUngVien.Values)
										{
											bool flag9 = players3.NhanVatToaDo_BanDo == 7301;
											if (flag9)
											{
												players3.HeThongNhacNho("Bang chiến kết thúc, bởi vì bang chủ rời khỏi bang chiến bản đồ, hủy bỏ ban thưởng.", 6, "Bang chiến nhắc nhở");
											}
										}
										bool flag10 = World.HelpNameList != null && World.HelpNameList.Count > 0 && World.HelpNameList.ContainsKey(x_Bang_Chien_Class3.DangKy_BangPhaiID);
										if (flag10)
										{
											World.HelpNameList.Remove(x_Bang_Chien_Class3.DangKy_BangPhaiID);
										}
										World.BangChienThang_ID = 0;
									}
									else
									{
										foreach (Players players4 in x_Bang_Chien_Class3.DanhSachUngVien.Values)
										{
											bool flag11 = players4.NhanVatToaDo_BanDo == 7301;
											if (flag11)
											{
												players4.HeThongNhacNho("Bang chiến kết thúc, bởi vì bang chủ rời khỏi trò chơi, hủy bỏ ban thưởng.", 6, "Bang chiến nhắc nhở");
											}
										}
										bool flag12 = World.HelpNameList != null && World.HelpNameList.Count > 0 && World.HelpNameList.ContainsKey(x_Bang_Chien_Class3.DangKy_BangPhaiID);
										if (flag12)
										{
											World.HelpNameList.Remove(x_Bang_Chien_Class3.DangKy_BangPhaiID);
										}
										World.BangChienThang_ID = 0;
									}
								}
								else
								{
									DBA.ExeSqlCommand(string.Format("UPDATE TBL_XWWL_Guild SET BangPhaiVoHuan=BangPhaiVoHuan+500,Thua=Thua+1 WHERE ID='{0}'", x_Bang_Chien_Class3.DangKy_BangPhaiID));
									foreach (Players players5 in x_Bang_Chien_Class3.DanhSachUngVien.Values)
									{
										this.jlwp(players5, false);
									}
									bool flag13 = World.HelpNameList != null && World.HelpNameList.Count > 0 && World.HelpNameList.ContainsKey(x_Bang_Chien_Class3.DangKy_BangPhaiID);
									if (flag13)
									{
										World.HelpNameList.Remove(x_Bang_Chien_Class3.DangKy_BangPhaiID);
									}
								}
							}
							goto IL_530;
						}
					}
					World.BangChienThang_ID = 0;
					World.GuiThongBao("BangPhai混战KetThuc,由于最高分相同无BangPhaiThuDuocThangLoi！");
					bool flag14 = World.HelpNameList != null && World.HelpNameList.Count > 0;
					if (flag14)
					{
						World.HelpNameList.Clear();
					}
				}
				else
				{
					World.BangChienThang_ID = 0;
					World.GuiThongBao("BangPhai混战KetThuc,无BangPhaiThuDuocThangLoi！");
					bool flag15 = World.HelpNameList != null && World.HelpNameList.Count > 0;
					if (flag15)
					{
						World.HelpNameList.Clear();
					}
				}
				IL_530:
				bool flag16 = this.timer_3 != null;
				if (flag16)
				{
					this.timer_3.Enabled = false;
					this.timer_3.Close();
					this.timer_3.Dispose();
				}
				this.Dispose();
			}
			catch
			{
				World.BangChienThang_ID = 0;
				bool flag17 = World.HelpNameList != null && World.HelpNameList.Count > 0;
				if (flag17)
				{
					World.HelpNameList.Clear();
				}
				bool flag18 = this.timer_3 != null;
				if (flag18)
				{
					this.timer_3.Enabled = false;
					this.timer_3.Close();
					this.timer_3.Dispose();
				}
				this.Dispose();
			}
			finally
			{
				this.Dispose();
			}
		}

		// Token: 0x060014A8 RID: 5288 RVA: 0x001EA8C4 File Offset: 0x001E8AC4
		public void jlwp(Players players_0, bool bool_0)
		{
			try
			{
				bool flag = players_0 != null;
				if (flag)
				{
					byte[] array = Buffer.GetBytes(1008000389);
					if (bool_0)
					{
						array = Buffer.GetBytes(1008000388);
					}
					byte[] bytes = Buffer.GetBytes(1);
					byte[] bytes2 = Buffer.GetBytes(RxjhClass.GetDBItmeId());
					int num = players_0.Find_Package_Empty(players_0);
					bool flag2 = num != -1;
					if (flag2)
					{
						players_0.AddItems(bytes2, array, num, bytes, new byte[56]);
						players_0.HeThongNhacNho("Thu được kinh nghiệm, ban thưởng đạo cụ.", 6, "Bang chiến nhắc nhở");
					}
					bool flag3 = World.VatPhamThuong_MonChienID != 0 && bool_0;
					if (flag3)
					{
						int num2 = players_0.Find_Package_Empty(players_0);
						bool flag4 = num2 != -1;
						if (flag4)
						{
							players_0.AddItems(Buffer.GetBytes(RxjhClass.GetDBItmeId()), Buffer.GetBytes(World.VatPhamThuong_MonChienID), num2, bytes, new byte[56]);
						}
					}
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(100, "BangChien 发放PhanThuongVatPham error：" + ((ex != null) ? ex.ToString() : null));
			}
		}

		// Token: 0x060014A9 RID: 5289 RVA: 0x001EA9D8 File Offset: 0x001E8BD8
		public void Dispose()
		{
			try
			{
				World.MonChien_ProgressNew = 0;
				World.CoMoRa_HeThong_MonChien = 0;
				bool flag = World.HelpList.Count > 0;
				if (flag)
				{
					foreach (X_Bang_Chien_Class x_Bang_Chien_Class in World.HelpList.Values)
					{
						foreach (Players players in x_Bang_Chien_Class.DanhSachUngVien.Values)
						{
							players.SystemCountdown(0, 0);
							players.Mobile(players.NhanVatToaDo_X, players.NhanVatToaDo_Y, players.NhanVatToaDo_Z, 1201, 0);
							players.SafeMode = 0;
						}
					}
				}
				bool flag2 = this.timer_0 != null;
				if (flag2)
				{
					this.timer_0.Enabled = false;
					this.timer_0.Close();
					this.timer_0.Dispose();
				}
				bool flag3 = this.timer_1 != null;
				if (flag3)
				{
					this.timer_1.Enabled = false;
					this.timer_1.Close();
					this.timer_1.Dispose();
				}
				bool flag4 = this.timer_2 != null;
				if (flag4)
				{
					this.timer_2.Enabled = false;
					this.timer_2.Close();
					this.timer_2.Dispose();
				}
				bool flag5 = this.timer_3 != null;
				if (flag5)
				{
					this.timer_3.Enabled = false;
					this.timer_3.Close();
					this.timer_3.Dispose();
				}
				bool flag6 = World.HelpList.Count > 0;
				if (flag6)
				{
					World.HelpList.Clear();
				}
				World.BangChien = null;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "BangChien Dispose() error：" + ((ex != null) ? ex.ToString() : null));
			}
			finally
			{
				World.MonChien_ProgressNew = 0;
				World.CoMoRa_HeThong_MonChien = 0;
				bool flag7 = this.timer_0 != null;
				if (flag7)
				{
					this.timer_0.Enabled = false;
					this.timer_0.Close();
					this.timer_0.Dispose();
				}
				bool flag8 = this.timer_1 != null;
				if (flag8)
				{
					this.timer_1.Enabled = false;
					this.timer_1.Close();
					this.timer_1.Dispose();
				}
				bool flag9 = this.timer_2 != null;
				if (flag9)
				{
					this.timer_2.Enabled = false;
					this.timer_2.Close();
					this.timer_2.Dispose();
				}
				bool flag10 = this.timer_3 != null;
				if (flag10)
				{
					this.timer_3.Enabled = false;
					this.timer_3.Close();
					this.timer_3.Dispose();
				}
				bool flag11 = World.HelpList.Count > 0;
				if (flag11)
				{
					World.HelpList.Clear();
				}
				World.BangChien = null;
			}
		}

		// Token: 0x040010DA RID: 4314
		private object AsyncLock = new object();

		// Token: 0x040010DB RID: 4315
		private Dictionary<string, int> BangDiem = new Dictionary<string, int>();

		// Token: 0x040010DC RID: 4316
		private Timer timer_0;

		// Token: 0x040010DD RID: 4317
		private Timer timer_1;

		// Token: 0x040010DE RID: 4318
		private Timer timer_2;

		// Token: 0x040010DF RID: 4319
		private Timer timer_3;

		// Token: 0x040010E0 RID: 4320
		private DateTime dateTime_0;

		// Token: 0x040010E1 RID: 4321
		private DateTime dateTime_1;

		// Token: 0x040010E2 RID: 4322
		private DateTime dateTime_2;

		// Token: 0x020000F1 RID: 241
		[CompilerGenerated]
		[Serializable]
		private sealed class Class0
		{
			// Token: 0x060014AA RID: 5290 RVA: 0x001EAD50 File Offset: 0x001E8F50
			internal int method_0(KeyValuePair<string, int> keyValuePair_0)
			{
				return keyValuePair_0.Value;
			}

			// Token: 0x040010E3 RID: 4323
			public static readonly X_Bang_Phai_Chien_MonChien.Class0 class0_0 = new X_Bang_Phai_Chien_MonChien.Class0();
		}
	}
}
