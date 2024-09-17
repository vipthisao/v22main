using System;
using System.Threading;
using System.Timers;
using RxjhServer;
using RxjhServer.DbClss;

// Token: 0x02000010 RID: 16
public class CongThanhClass : IDisposable
{
	// Token: 0x06000010 RID: 16 RVA: 0x0000A22C File Offset: 0x0000842C
	public CongThanhClass()
	{
		try
		{
			bool flag = World.jlMsg == 1;
			if (flag)
			{
				Form1.WriteLine(0, "EventClass-");
			}
			World.CongThanhChienList.Clear();
			this.ThienMaCongThanhChienChuanBiThoiGian = DateTime.Now.AddMinutes(3.0);
			World.CongThanhChien_Progress = 1;
			foreach (Players players in World.allConnectedChars.Values)
			{
				bool flag2 = players.NhanVatToaDo_BanDo == 42001;
				if (flag2)
				{
					players.GuiDi_TheLucChien_DemNguoc(this.BatDauDemNguoc);
					players.ThienMaThanCungBieuTuongHienThi(players, World.DangKyDanhSach_NguoiChoiCongThanhChien.Count);
				}
				else
				{
					bool flag3 = players.GangName != string.Empty && players.NhanVatToaDo_BanDo != 42001;
					if (flag3)
					{
						players.SendAnInvitationToTheDemonShrine();
					}
				}
			}
			this.ThoiGian1 = new global::System.Timers.Timer(4000.0);
			this.ThoiGian1.Elapsed += this.TimeEndEvent1;
			this.ThoiGian1.Enabled = true;
			this.ThoiGian1.AutoReset = true;
			this.TimeEndEvent1(null, null);
			World.ThienMaThanCungDaiMon_PhaiChangTuVong = 0;
			World.TangThemThienMa_QuaiVat(16431, 57f, 470f, 42001, 0);
			Thread.Sleep(1000);
			World.TangThemThienMa_QuaiVat(16430, -430f, -393f, 42001, 0);
			Thread.Sleep(1000);
			World.TangThemThienMa_QuaiVat(16435, -435f, 523f, 42001, 0);
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "CongThanhChien战      EventClass      error：" + ((ex != null) ? ex.ToString() : null));
		}
	}

	// Token: 0x06000011 RID: 17 RVA: 0x0000A43C File Offset: 0x0000863C
	public void TimeEndEvent1(object sender, ElapsedEventArgs e)
	{
		bool flag = World.jlMsg == 1;
		if (flag)
		{
			Form1.WriteLine(0, "EventClass_TimeEndEvent1");
		}
		try
		{
			TimeSpan timeSpan = this.ThienMaCongThanhChienChuanBiThoiGian.Subtract(DateTime.Now);
			int num = (int)timeSpan.TotalSeconds;
			int minutes = timeSpan.Minutes;
			bool flag2 = num <= 0;
			if (flag2)
			{
				World.CongThanhChien_Progress = 2;
				num = 0;
			}
			this.BatDauDemNguoc = num;
			foreach (Players players in World.allConnectedChars.Values)
			{
				bool flag3 = players.NhanVatToaDo_BanDo == 42001;
				if (flag3)
				{
					players.GuiDi_TheLucChien_DemNguoc(this.BatDauDemNguoc);
					players.ThienMaThanCungBieuTuongHienThi(players, World.DangKyDanhSach_NguoiChoiCongThanhChien.Count);
				}
			}
			bool flag4 = this.BatDauDemNguoc <= 0;
			if (flag4)
			{
				this.ThoiGian1.Enabled = false;
				this.ThoiGian1.Close();
				this.ThoiGian1.Dispose();
				World.CongThanhChien_Progress = 3;
				foreach (Players players2 in World.allConnectedChars.Values)
				{
					bool flag5 = players2.NhanVatToaDo_BanDo == 42001;
					if (flag5)
					{
						players2.SwitchPkMode(2);
						players2.ThienMaThanCungThongBaoBatDau();
					}
				}
				this.ThienMaCongThanhChienTongThoiGian = DateTime.Now.AddMinutes(30.0);
				this.CongThanhChien_BatDauThucHienTungPhut = new global::System.Timers.Timer(4000.0);
				this.CongThanhChien_BatDauThucHienTungPhut.Elapsed += this.ThoiGianKetThucSuKien2;
				this.CongThanhChien_BatDauThucHienTungPhut.Enabled = true;
				this.CongThanhChien_BatDauThucHienTungPhut.AutoReset = true;
				this.ThoiGianKetThucSuKien2(null, null);
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "CongThanhChien战      TimeEndEvent1      error：" + ((ex != null) ? ex.ToString() : null));
		}
	}

	// Token: 0x06000012 RID: 18 RVA: 0x0000A698 File Offset: 0x00008898
	public void ThoiGianKetThucSuKien2(object sender, ElapsedEventArgs e)
	{
		bool flag = World.jlMsg == 1;
		if (flag)
		{
			Form1.WriteLine(0, "EventClass_ThoiGianKetThucSuKien2");
		}
		try
		{
			TimeSpan timeSpan = this.ThienMaCongThanhChienTongThoiGian.Subtract(DateTime.Now);
			int minutes = timeSpan.Minutes;
			int num = (int)timeSpan.TotalSeconds;
			foreach (Players players in World.allConnectedChars.Values)
			{
				bool flag2 = players.NhanVatToaDo_BanDo == 42001;
				if (flag2)
				{
					players.ThienMaThanCungBieuTuongHienThi(players, World.DangKyDanhSach_NguoiChoiCongThanhChien.Count);
					bool flag3 = World.ThienMaThanCungPhoTuong_PhaiChangTuVong == 1;
					if (flag3)
					{
						players.LoadCongThanhChienData();
						World.ThienMaThanCungPhoTuongKichSat_TangThemQuaiVat();
						World.ThienMaThanCungPhoTuong_PhaiChangTuVong = 0;
					}
				}
			}
			bool flag4 = num <= 0;
			if (flag4)
			{
				this.CongThanhChien_BatDauThucHienTungPhut.Enabled = false;
				this.CongThanhChien_BatDauThucHienTungPhut.Close();
				this.CongThanhChien_BatDauThucHienTungPhut.Dispose();
				World.CongThanhChien_Progress = 4;
				foreach (Players players2 in World.allConnectedChars.Values)
				{
					bool flag5 = players2.NhanVatToaDo_BanDo == 42001;
					if (flag5)
					{
						players2.ThienMaThanCungThuThanhThangLoiKetThucPacket(players2);
					}
				}
				this.DoiMoiThanhChu_TinTuc();
				this.CongThanhChien_KetThucBanThuong();
				this.Dispose();
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "CongThanhChien战 ThoiGianKetThucSuKien2  error：" + ((ex != null) ? ex.ToString() : null));
		}
	}

	// Token: 0x06000013 RID: 19 RVA: 0x0000A888 File Offset: 0x00008A88
	public void DoiMoiThanhChu_TinTuc()
	{
		DateTime now = DateTime.Now;
		DateTime now2 = DateTime.Now;
		DBA.ExeSqlCommand(string.Format("UPDATE CongThanhChien_ThanhChu SET CongThanhBanThuongThoiGian='{0}'", DateTime.Now.AddDays(2.0)));
		DBA.ExeSqlCommand(string.Format("UPDATE CongThanhChien_ThanhChu SET CongThanhThoiGian='{0}' ", now2));
	}

	// Token: 0x06000014 RID: 20 RVA: 0x0000A8E4 File Offset: 0x00008AE4
	public void CongThanhChien_KetThucBanThuong()
	{
		foreach (Players players in World.allConnectedChars.Values)
		{
			foreach (X_Cong_Thanh_So_Lieu x_Cong_Thanh_So_Lieu in World.CongThanhSoLieu_list.Values)
			{
				bool flag = players.NhanVatToaDo_BanDo == 42001;
				if (flag)
				{
					bool flag2 = x_Cong_Thanh_So_Lieu.CongThanhChien_TenBang == players.GangName;
					if (flag2)
					{
						bool flag3 = World.CTC_SuDung_HeThong_QuaTangMoi != 0;
						if (flag3)
						{
							int num = 0;
							int num2 = 0;
							int num3 = 0;
							int num4 = 0;
							bool flag4 = World.CTC_PhanThuong_ChiSo_ChoPheThang != "";
							if (flag4)
							{
								string[] array = World.CTC_PhanThuong_ChiSo_ChoPheThang.Split(new char[] { ',' });
								try
								{
									num = int.Parse(array[0]);
									num2 = int.Parse(array[1]);
									num3 = int.Parse(array[2]);
									num4 = int.Parse(array[3]);
									goto IL_1ED;
								}
								catch
								{
									goto IL_1ED;
								}
								IL_F7:
								bool flag5 = num2 != 0;
								if (flag5)
								{
									players.KiemSoatCash_SoLuong(num2, 1);
									players.HeThongNhacNho("Bạn nhận được phần thưởng Chiến Thắng [" + num2.ToString() + "] Cash", 10, "Công Thành Chiến");
								}
								bool flag6 = num3 != 0;
								if (flag6)
								{
									players.Player_WuXun += num3;
									players.HeThongNhacNho("Bạn nhận được phần thưởng Chiến Thắng [" + num3.ToString() + "] Võ Huân", 10, "Công Thành Chiến");
								}
								bool flag7 = num4 != 0;
								if (flag7)
								{
									players.Player_VoHoang += num4;
									players.HeThongNhacNho("Bạn nhận được phần thưởng Chiến Thắng [" + num4.ToString() + "] Võ Hoàng", 10, "Công Thành Chiến");
									goto IL_201;
								}
								goto IL_201;
								IL_1ED:
								bool flag8 = num != 0;
								if (flag8)
								{
									players.KiemSoatGold_SoLuong((long)num, 1);
									players.HeThongNhacNho("Bạn nhận được phần thưởng Chiến Thắng [" + num.ToString() + "] Gold", 10, "Công Thành Chiến");
									goto IL_F7;
								}
								goto IL_F7;
							}
							IL_201:
							bool flag9 = World.CTC_PhanThuong_VatPham_ChoPheThang != "";
							if (flag9)
							{
								string[] array2 = World.CTC_PhanThuong_VatPham_ChoPheThang.Split(new char[] { ';' });
								for (int i = 0; i < array2.Length; i++)
								{
									bool flag10 = array2[i] != "";
									if (flag10)
									{
										string[] array3 = array2[i].Split(new char[] { ',' });
										bool flag11 = array3.Length == 12;
										if (flag11)
										{
											int num5 = players.Find_Package_Empty(players);
											bool flag12 = num5 != -1;
											if (flag12)
											{
												players.AddItemOptions(int.Parse(array3[0]), num5, int.Parse(array3[1]), int.Parse(array3[2]), int.Parse(array3[3]), int.Parse(array3[4]), int.Parse(array3[5]), int.Parse(array3[6]), int.Parse(array3[7]), int.Parse(array3[8]), int.Parse(array3[9]), int.Parse(array3[10]), int.Parse(array3[11]), 0);
											}
											else
											{
												players.HeThongNhacNho("Túi đồ đã đầy không thể nhận phần thưởng!!!", 10, "");
											}
										}
										else
										{
											players.HeThongNhacNho("Nhận quà Công Thành Chiến bị lỗi (báo lại với Admin)", 10, "");
										}
									}
								}
							}
						}
						else
						{
							bool flag13 = players.AppendStatusList.ContainsKey(1008002169);
							if (flag13)
							{
								players.AppendStatusList[1008002169].ThoiGianKetThucSuKien(0);
							}
							X_Them_Vao_Trang_Thai_Loai x_Them_Vao_Trang_Thai_Loai = new X_Them_Vao_Trang_Thai_Loai(players, 172800000, 1008002169, 1, 0);
							players.AppendStatusList.Add(x_Them_Vao_Trang_Thai_Loai.FLD_PID, x_Them_Vao_Trang_Thai_Loai);
							players.StatusEffect(BitConverter.GetBytes(1008002169), 1, 172800000);
							players.Player_WuXun += 2000;
							players.CheckTheNumberOfIngotsInBaibaoge();
							players.KiemSoatCash_SoLuong(50, 1);
							players.TinhToan_NhanVatCoBan_DuLieu();
							players.UpdateMartialArtsAndStatus();
							players.CapNhat_HP_MP_SP();
							RxjhClass.BachBaoCacRecord(players.Userid, players.UserName, 0.0, "CongThanhChien_ThuDuoc", 1, 50);
							players.Save_CashData();
							players.HeThongNhacNho("Hệ thống ban thưởng công thành chiến thắng lợi người mỗi người" + 2000.ToString() + "Điểm Võ Huân", 10, "Thông báo ban thưởng");
							players.HeThongNhacNho("Hệ thống ban thưởng công thành chiến thắng lợi người mỗi người" + 50.ToString() + "Cash", 10, "Thông báo ban thưởng");
						}
					}
					else
					{
						bool flag14 = World.CTC_SuDung_HeThong_QuaTangMoi != 0;
						if (flag14)
						{
							int num6 = 0;
							int num7 = 0;
							int num8 = 0;
							int num9 = 0;
							bool flag15 = World.CTC_PhanThuong_ChiSo_ChoPheThua != "";
							if (flag15)
							{
								string[] array4 = World.CTC_PhanThuong_ChiSo_ChoPheThua.Split(new char[] { ',' });
								try
								{
									num6 = int.Parse(array4[0]);
									num7 = int.Parse(array4[1]);
									num8 = int.Parse(array4[2]);
									num9 = int.Parse(array4[3]);
								}
								catch
								{
								}
								bool flag16 = num6 != 0;
								if (flag16)
								{
									players.KiemSoatGold_SoLuong((long)num6, 1);
									players.HeThongNhacNho("Bạn nhận được phần thưởng Tham Gia [" + num6.ToString() + "] Gold", 10, "Công Thành Chiến");
								}
								bool flag17 = num7 != 0;
								if (flag17)
								{
									players.KiemSoatCash_SoLuong(num7, 1);
									players.HeThongNhacNho("Bạn nhận được phần thưởng Tham Gia [" + num7.ToString() + "] Cash", 10, "Công Thành Chiến");
								}
								bool flag18 = num8 != 0;
								if (flag18)
								{
									players.Player_WuXun += num8;
									players.HeThongNhacNho("Bạn nhận được phần thưởng Tham Gia [" + num8.ToString() + "] Võ Huân", 10, "Công Thành Chiến");
								}
								bool flag19 = num9 != 0;
								if (flag19)
								{
									players.Player_VoHoang += num9;
									players.HeThongNhacNho("Bạn nhận được phần thưởng Tham Gia [" + num9.ToString() + "] Võ Hoàng", 10, "Công Thành Chiến");
								}
							}
							bool flag20 = World.CTC_PhanThuong_VatPham_ChoPheThua != "";
							if (flag20)
							{
								string[] array5 = World.CTC_PhanThuong_VatPham_ChoPheThua.Split(new char[] { ';' });
								for (int j = 0; j < array5.Length; j++)
								{
									bool flag21 = array5[j] != "";
									if (flag21)
									{
										string[] array6 = array5[j].Split(new char[] { ',' });
										bool flag22 = array6.Length == 12;
										if (flag22)
										{
											int num10 = players.Find_Package_Empty(players);
											bool flag23 = num10 != -1;
											if (flag23)
											{
												players.AddItemOptions(int.Parse(array6[0]), num10, int.Parse(array6[1]), int.Parse(array6[2]), int.Parse(array6[3]), int.Parse(array6[4]), int.Parse(array6[5]), int.Parse(array6[6]), int.Parse(array6[7]), int.Parse(array6[8]), int.Parse(array6[9]), int.Parse(array6[10]), int.Parse(array6[11]), 0);
											}
											else
											{
												players.HeThongNhacNho("Túi đồ đã đầy không thể nhận phần thưởng!!!", 10, "");
											}
										}
										else
										{
											players.HeThongNhacNho("Nhận quà Công Thành Chiến bị lỗi (báo lại với Admin)", 10, "");
										}
									}
								}
							}
						}
						else
						{
							players.Player_WuXun += 500;
							players.CheckTheNumberOfIngotsInBaibaoge();
							players.KiemSoatCash_SoLuong(10, 1);
							players.TinhToan_NhanVatCoBan_DuLieu();
							players.UpdateMartialArtsAndStatus();
							players.CapNhat_HP_MP_SP();
							players.Save_CashData();
							RxjhClass.BachBaoCacRecord(players.Userid, players.UserName, 0.0, "CongThanhChien_ThuDuoc", 1, 50);
							players.HeThongNhacNho("Hệ thống ban thưởng công thành chiến người tham dự mỗi người" + 500.ToString() + "Điểm Võ Huân", 10, "Thông báo ban thưởng");
							players.HeThongNhacNho("Hệ thống ban thưởng công thành chiến thắng lợi người mỗi người" + 10.ToString() + "Cash", 10, "Thông báo ban thưởng");
						}
					}
				}
			}
		}
	}

	// Token: 0x06000015 RID: 21 RVA: 0x0000B1AC File Offset: 0x000093AC
	public void Dispose()
	{
		bool flag = World.jlMsg == 1;
		if (flag)
		{
			Form1.WriteLine(0, "EventClass-Dispose");
		}
		World.CongThanhChien_Progress = 0;
		World.delNpc(42001, 16431);
		Thread.Sleep(500);
		World.delNpc(42001, 16430);
		Thread.Sleep(1000);
		World.delNpc(42001, 16435);
		bool flag2 = this.ThoiGian1 != null;
		if (flag2)
		{
			this.ThoiGian1.Enabled = false;
			this.ThoiGian1.Close();
			this.ThoiGian1.Dispose();
		}
		bool flag3 = this.CongThanhChien_BatDauThucHienTungPhut != null;
		if (flag3)
		{
			this.CongThanhChien_BatDauThucHienTungPhut.Enabled = false;
			this.CongThanhChien_BatDauThucHienTungPhut.Close();
			this.CongThanhChien_BatDauThucHienTungPhut.Dispose();
		}
		World.DangKyDanhSach_NguoiChoiCongThanhChien.Clear();
		World.CongThanhChienList.Clear();
		World.CongThanhChien = null;
	}

	// Token: 0x04000005 RID: 5
	private global::System.Timers.Timer ThoiGian1;

	// Token: 0x04000006 RID: 6
	private global::System.Timers.Timer CongThanhChien_BatDauThucHienTungPhut;

	// Token: 0x04000007 RID: 7
	private DateTime ThienMaCongThanhChienChuanBiThoiGian;

	// Token: 0x04000008 RID: 8
	private DateTime ThienMaCongThanhChienTongThoiGian;

	// Token: 0x04000009 RID: 9
	private int BatDauDemNguoc;
}
