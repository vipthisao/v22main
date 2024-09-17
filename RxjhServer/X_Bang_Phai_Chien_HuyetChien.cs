using System;
using System.Timers;
using RxjhServer.DbClss;

namespace RxjhServer
{
	// Token: 0x020000EF RID: 239
	public class X_Bang_Phai_Chien_HuyetChien
	{
		// Token: 0x0600149F RID: 5279 RVA: 0x001E7F38 File Offset: 0x001E6138
		public X_Bang_Phai_Chien_HuyetChien(X_Bang_Chien_Class BangChienClass_0, X_Bang_Chien_Class BangChienClass_1)
		{
			try
			{
				this.BangChienChuPhuong = BangChienClass_0;
				this.BangChienKhachHang = BangChienClass_1;
				this.ChuPhuong_DiemSo = 0;
				this.KhachHang_DiemSo = 0;
				this.KetThuc = 0;
				using (new Lock(this.BangChienChuPhuong.DanhSachUngVien, "BangChienKhachHang.DanhSachUngVien"))
				{
					foreach (Players players in this.BangChienChuPhuong.DanhSachUngVien.Values)
					{
						players.AnnouncementOfSuccessfulMatchmaking(0);
					}
				}
				using (new Lock(this.BangChienKhachHang.DanhSachUngVien, "BangChienKhachHang.DanhSachUngVien"))
				{
					foreach (Players players2 in this.BangChienKhachHang.DanhSachUngVien.Values)
					{
						players2.AnnouncementOfSuccessfulMatchmaking(0);
					}
				}
				this.dateTime_0 = DateTime.Now.AddMinutes(1.0);
				this.timer_0 = new Timer(60000.0);
				this.timer_0.Elapsed += this.PrepareTheChronographTimeEndEvent;
				this.timer_0.Enabled = true;
				this.timer_0.AutoReset = true;
				this.PrepareTheChronographTimeEndEvent(null, null);
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "血BangChien PrepareTheChronographTimeEndEvent error：" + ((ex != null) ? ex.ToString() : null));
			}
		}

		// Token: 0x060014A0 RID: 5280 RVA: 0x001E8164 File Offset: 0x001E6364
		public void PrepareTheChronographTimeEndEvent(object sender, ElapsedEventArgs e)
		{
			try
			{
				TimeSpan timeSpan = this.dateTime_0.Subtract(DateTime.Now);
				int num = (int)timeSpan.TotalSeconds;
				using (new Lock(this.BangChienChuPhuong.DanhSachUngVien, "BangChienKhachHang.DanhSachUngVien"))
				{
					foreach (Players players in this.BangChienChuPhuong.DanhSachUngVien.Values)
					{
						players.HelpPrepareAnnouncementPrompt(timeSpan.Minutes.ToString());
					}
				}
				using (new Lock(this.BangChienKhachHang.DanhSachUngVien, "BangChienKhachHang.DanhSachUngVien"))
				{
					foreach (Players players2 in this.BangChienKhachHang.DanhSachUngVien.Values)
					{
						players2.HelpPrepareAnnouncementPrompt(timeSpan.Minutes.ToString());
					}
				}
				bool flag = num <= 0;
				if (flag)
				{
					this.timer_0.Enabled = false;
					this.timer_0.Close();
					this.timer_0.Dispose();
					this.dateTime_1 = DateTime.Now.AddMinutes(10.0);
					this.timer_1 = new Timer(1000.0);
					this.timer_1.Elapsed += this.StartToFightTheChronographTimeEndEvent;
					this.timer_1.Enabled = true;
					this.timer_1.AutoReset = true;
					using (new Lock(this.BangChienChuPhuong.DanhSachUngVien, "BangChienKhachHang.DanhSachUngVien"))
					{
						foreach (Players players3 in this.BangChienChuPhuong.DanhSachUngVien.Values)
						{
							players3.Mobile(787f, -787f, 15f, 7101, 0);
							players3.HelpStartPrompt(0, 0);
						}
					}
					using (new Lock(this.BangChienKhachHang.DanhSachUngVien, "BangChienKhachHang.DanhSachUngVien"))
					{
						foreach (Players players4 in this.BangChienKhachHang.DanhSachUngVien.Values)
						{
							players4.Mobile(-787f, 787f, 15f, 7101, 0);
							players4.HelpStartPrompt(0, 0);
						}
					}
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "血BangChien PrepareTheChronographTimeEndEvent error：" + ((ex != null) ? ex.ToString() : null));
			}
		}

		// Token: 0x060014A1 RID: 5281 RVA: 0x001E8544 File Offset: 0x001E6744
		public void StartToFightTheChronographTimeEndEvent(object sender, ElapsedEventArgs e)
		{
			try
			{
				int num = 0;
				int num2 = 0;
				using (new Lock(this.BangChienChuPhuong.DanhSachUngVien, "BangChienKhachHang.DanhSachUngVien"))
				{
					foreach (Players players in this.BangChienChuPhuong.DanhSachUngVien.Values)
					{
						bool flag = players.CloseUp == 1;
						if (flag)
						{
							num++;
						}
						players.HelpUpdateScore(this.ChuPhuong_DiemSo, this.KhachHang_DiemSo);
					}
				}
				using (new Lock(this.BangChienKhachHang.DanhSachUngVien, "BangChienKhachHang.DanhSachUngVien"))
				{
					foreach (Players players2 in this.BangChienKhachHang.DanhSachUngVien.Values)
					{
						bool flag2 = players2.CloseUp == 1;
						if (flag2)
						{
							num2++;
						}
						players2.HelpUpdateScore(this.ChuPhuong_DiemSo, this.KhachHang_DiemSo);
					}
				}
				bool flag3 = (int)this.dateTime_1.Subtract(DateTime.Now).TotalSeconds <= 0;
				if (flag3)
				{
					this.KetThuc = 1;
					this.timer_1.Enabled = false;
					this.timer_1.Close();
					this.timer_1.Dispose();
					this.Dispose();
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "血BangChien StartToFightTheChronographTimeEndEvent error：" + ((ex != null) ? ex.ToString() : null));
			}
		}

		// Token: 0x060014A2 RID: 5282 RVA: 0x001E8774 File Offset: 0x001E6974
		public void Dispose()
		{
			bool flag = this.KetThuc2 != 1;
			if (flag)
			{
				try
				{
					bool flag2 = this.ChuPhuong_DiemSo > this.KhachHang_DiemSo;
					if (flag2)
					{
						using (new Lock(this.BangChienChuPhuong.DanhSachUngVien, "BangChienKhachHang.DanhSachUngVien"))
						{
							foreach (Players players in this.BangChienChuPhuong.DanhSachUngVien.Values)
							{
								bool flag3 = players.GangCharacterLevel == 6;
								if (flag3)
								{
									players.CheckTheNumberOfIngotsInBaibaoge();
									players.KiemSoatCash_SoLuong(100, 1);
									players.KiemSoatGold_SoLuong(90000000L, 1);
									RxjhClass.BangChien_TienDatCuoc_XoaBo(players.Userid, players.UserName, this.BangChienChuPhuong.DangKy_BangPhaiID, 1);
									players.Save_CashData();
									players.UpdateMoneyAndWeight();
								}
								bool flag4 = this.KetThuc == 1;
								if (flag4)
								{
									players.HelpStartPrompt(13, 1);
								}
								else
								{
									bool flag5 = this.KetThuc == 2;
									if (flag5)
									{
										players.HeThongNhacNho("Trong đó một phương bang chủ rời khỏi địa đồ, bang chiến cưỡng chế kết thúc.", 9, "Thông báo");
									}
								}
								players.HelpStartPrompt(12, 3);
								players.Mobile(0f, 0f, 15f, 1201, 0);
							}
						}
						using (new Lock(this.BangChienKhachHang.DanhSachUngVien, "BangChienKhachHang.DanhSachUngVien"))
						{
							foreach (Players players2 in this.BangChienKhachHang.DanhSachUngVien.Values)
							{
								bool flag6 = players2.GangCharacterLevel == 6;
								if (flag6)
								{
									RxjhClass.BangChien_TienDatCuoc_XoaBo(players2.Userid, players2.UserName, this.BangChienKhachHang.DangKy_BangPhaiID, -1);
								}
								bool flag7 = this.KetThuc == 1;
								if (flag7)
								{
									players2.HelpStartPrompt(13, -1);
								}
								else
								{
									bool flag8 = this.KetThuc == 2;
									if (flag8)
									{
										players2.HeThongNhacNho("Trong đó một phương bang chủ rời khỏi địa đồ, bang chiến cưỡng chế kết thúc.", 9, "Thông báo");
									}
								}
								players2.HelpStartPrompt(12, 3);
								players2.Mobile(0f, 0f, 15f, 1201, 0);
							}
							goto IL_761;
						}
					}
					bool flag9 = this.KhachHang_DiemSo > this.ChuPhuong_DiemSo;
					if (flag9)
					{
						using (new Lock(this.BangChienChuPhuong.DanhSachUngVien, "BangChienKhachHang.DanhSachUngVien"))
						{
							foreach (Players players3 in this.BangChienChuPhuong.DanhSachUngVien.Values)
							{
								bool flag10 = players3.GangCharacterLevel == 6;
								if (flag10)
								{
									RxjhClass.BangChien_TienDatCuoc_XoaBo(players3.Userid, players3.UserName, this.BangChienChuPhuong.DangKy_BangPhaiID, -1);
								}
								bool flag11 = this.KetThuc == 1;
								if (flag11)
								{
									players3.HelpStartPrompt(13, -1);
								}
								else
								{
									bool flag12 = this.KetThuc == 2;
									if (flag12)
									{
										players3.HeThongNhacNho("Trong đó một phương bang chủ rời khỏi địa đồ, bang chiến cưỡng chế kết thúc.", 9, "Thông báo");
									}
								}
								players3.HelpStartPrompt(12, 3);
								players3.Mobile(0f, 0f, 15f, 1201, 0);
							}
						}
						using (new Lock(this.BangChienKhachHang.DanhSachUngVien, "BangChienKhachHang.DanhSachUngVien"))
						{
							foreach (Players players4 in this.BangChienKhachHang.DanhSachUngVien.Values)
							{
								bool flag13 = players4.GangCharacterLevel == 6;
								if (flag13)
								{
									players4.CheckTheNumberOfIngotsInBaibaoge();
									players4.KiemSoatCash_SoLuong(100, 1);
									players4.KiemSoatGold_SoLuong(90000000L, 1);
									RxjhClass.BangChien_TienDatCuoc_XoaBo(players4.Userid, players4.UserName, this.BangChienKhachHang.DangKy_BangPhaiID, 1);
									players4.Save_CashData();
									players4.UpdateMoneyAndWeight();
								}
								bool flag14 = this.KetThuc == 1;
								if (flag14)
								{
									players4.HelpStartPrompt(13, 1);
								}
								else
								{
									bool flag15 = this.KetThuc == 2;
									if (flag15)
									{
										players4.HeThongNhacNho("Trong đó một phương bang chủ rời khỏi địa đồ, bang chiến cưỡng chế kết thúc.", 9, "Thông báo");
									}
								}
								players4.HelpStartPrompt(12, 3);
								players4.Mobile(0f, 0f, 15f, 1201, 0);
							}
							goto IL_761;
						}
					}
					bool flag16 = this.KhachHang_DiemSo == this.ChuPhuong_DiemSo;
					if (flag16)
					{
						using (new Lock(this.BangChienChuPhuong.DanhSachUngVien, "BangChienKhachHang.DanhSachUngVien"))
						{
							foreach (Players players5 in this.BangChienChuPhuong.DanhSachUngVien.Values)
							{
								bool flag17 = players5.GangCharacterLevel == 6;
								if (flag17)
								{
									players5.CheckTheNumberOfIngotsInBaibaoge();
									players5.KiemSoatCash_SoLuong(50, 1);
									players5.KiemSoatGold_SoLuong(45000000L, 1);
									RxjhClass.BangChien_TienDatCuoc_XoaBo(players5.Userid, players5.UserName, this.BangChienChuPhuong.DangKy_BangPhaiID, 0);
									players5.Save_CashData();
									players5.UpdateMoneyAndWeight();
								}
								bool flag18 = this.KetThuc == 1;
								if (flag18)
								{
									players5.HelpStartPrompt(13, 0);
								}
								else
								{
									bool flag19 = this.KetThuc == 2;
									if (flag19)
									{
										players5.HeThongNhacNho("Trong đó một phương bang chủ rời khỏi địa đồ, bang chiến cưỡng chế kết thúc.", 9, "Thông báo");
									}
								}
								players5.HelpStartPrompt(12, 3);
								players5.Mobile(0f, 0f, 15f, 1201, 0);
							}
						}
						using (new Lock(this.BangChienKhachHang.DanhSachUngVien, "BangChienKhachHang.DanhSachUngVien"))
						{
							foreach (Players players6 in this.BangChienKhachHang.DanhSachUngVien.Values)
							{
								bool flag20 = players6.GangCharacterLevel == 6;
								if (flag20)
								{
									players6.CheckTheNumberOfIngotsInBaibaoge();
									players6.KiemSoatCash_SoLuong(50, 1);
									players6.KiemSoatGold_SoLuong(45000000L, 1);
									RxjhClass.BangChien_TienDatCuoc_XoaBo(players6.Userid, players6.UserName, this.BangChienKhachHang.DangKy_BangPhaiID, 0);
									players6.Save_CashData();
									players6.UpdateMoneyAndWeight();
								}
								bool flag21 = this.KetThuc == 1;
								if (flag21)
								{
									players6.HelpStartPrompt(13, 0);
								}
								else
								{
									bool flag22 = this.KetThuc == 2;
									if (flag22)
									{
										players6.HeThongNhacNho("Trong đó một phương bang chủ rời khỏi địa đồ, bang chiến cưỡng chế kết thúc.", 9, "Thông báo");
									}
								}
								players6.HelpStartPrompt(12, 3);
								players6.Mobile(0f, 0f, 15f, 1201, 0);
							}
						}
					}
					IL_761:
					Form1.WriteLine(88, string.Concat(new object[]
					{
						"BangChienKetThuc MAP_ID:7101 KetThucID:",
						this.KetThuc,
						" 主BangPhaiID:",
						this.BangChienChuPhuong.DangKy_BangPhaiID,
						" 主GangName:",
						this.BangChienChuPhuong.DangKyTenBangPhai,
						" 帮主:",
						this.BangChienChuPhuong.BangChuTen,
						" 人数:",
						this.BangChienChuPhuong.DanhSachUngVien.Count,
						" DiemSo:",
						this.ChuPhuong_DiemSo,
						" ---- 客BangPhaiID:",
						this.BangChienKhachHang.DangKy_BangPhaiID,
						" 客GangName:",
						this.BangChienKhachHang.DangKyTenBangPhai,
						" 帮主:",
						this.BangChienKhachHang.BangChuTen,
						" 人数:",
						this.BangChienKhachHang.DanhSachUngVien.Count,
						" DiemSo:",
						this.KhachHang_DiemSo
					}));
					this.KetThuc2 = 1;
					bool flag23 = this.timer_0 != null;
					if (flag23)
					{
						this.timer_0.Enabled = false;
						this.timer_0.Close();
						this.timer_0.Dispose();
					}
					bool flag24 = this.timer_1 != null;
					if (flag24)
					{
						this.timer_1.Enabled = false;
						this.timer_1.Close();
						this.timer_1.Dispose();
					}
					bool flag25 = this.BangChienChuPhuong != null;
					if (flag25)
					{
						bool flag26 = this.BangChienChuPhuong.DanhSachUngVien != null;
						if (flag26)
						{
							this.BangChienChuPhuong.DanhSachUngVien.Clear();
							this.BangChienChuPhuong.DanhSachUngVien = null;
						}
						this.BangChienChuPhuong = null;
					}
					bool flag27 = this.BangChienKhachHang != null;
					if (flag27)
					{
						bool flag28 = this.BangChienKhachHang.DanhSachUngVien != null;
						if (flag28)
						{
							this.BangChienKhachHang.DanhSachUngVien.Clear();
							this.BangChienKhachHang.DanhSachUngVien = null;
						}
						this.BangChienKhachHang = null;
					}
					World.HuyetChien = null;
					this.KetThuc2 = 1;
				}
				catch (Exception ex)
				{
					Form1.WriteLine(1, "血BangChien Dispose() error：" + ((ex != null) ? ex.ToString() : null));
				}
			}
		}

		// Token: 0x040010CF RID: 4303
		private object AsyncLock = new object();

		// Token: 0x040010D0 RID: 4304
		private Timer timer_0;

		// Token: 0x040010D1 RID: 4305
		private Timer timer_1;

		// Token: 0x040010D2 RID: 4306
		private DateTime dateTime_0;

		// Token: 0x040010D3 RID: 4307
		private DateTime dateTime_1;

		// Token: 0x040010D4 RID: 4308
		public X_Bang_Chien_Class BangChienChuPhuong;

		// Token: 0x040010D5 RID: 4309
		public X_Bang_Chien_Class BangChienKhachHang;

		// Token: 0x040010D6 RID: 4310
		public int ChuPhuong_DiemSo;

		// Token: 0x040010D7 RID: 4311
		public int KhachHang_DiemSo;

		// Token: 0x040010D8 RID: 4312
		public int KetThuc;

		// Token: 0x040010D9 RID: 4313
		public int KetThuc2;
	}
}
