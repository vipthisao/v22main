using System;
using System.Data;
using System.Timers;
using RxjhServer.DbClss;

namespace RxjhServer
{
	// Token: 0x0200004F RID: 79
	public class EventClass : IDisposable
	{
		// Token: 0x0600046E RID: 1134 RVA: 0x00023AD8 File Offset: 0x00021CD8
		public EventClass()
		{
			try
			{
				World.EventTop.Clear();
				World.List_Member_TLC.Clear();
				DBA.ExeSqlCommand(string.Format("DELETE EventTop", new object[0]));
				this.kssj = DateTime.Now.AddMinutes((double)World.TheLucChien_ThoiGianCho);
				World.TheLucChien_Progress = 1;
				World.TheLucChien_ChinhPhai_DiemSo = 0;
				World.TheLucChien_TaPhai_DiemSo = 0;
				this.ThoiGian1 = new Timer(60000.0);
				this.ThoiGian1.Elapsed += this.TimeEndEvent1;
				this.ThoiGian1.Enabled = true;
				this.ThoiGian1.AutoReset = true;
				this.TimeEndEvent1(null, null);
				World.conn.Transmit("势力战进程|" + World.TheLucChien_Progress.ToString());
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "Thế lực chiến EventClass error：" + ((ex != null) ? ex.ToString() : null));
			}
		}

		// Token: 0x0600046F RID: 1135 RVA: 0x00023BF4 File Offset: 0x00021DF4
		public void TimeEndEvent1(object sender, ElapsedEventArgs e)
		{
			try
			{
				int num = (int)this.kssj.Subtract(DateTime.Now).TotalSeconds;
				bool flag = num <= 0;
				if (flag)
				{
					World.TheLucChien_Progress = 2;
					World.TheLucChien_ChinhPhai_DiemSo = 0;
					World.TheLucChien_TaPhai_DiemSo = 0;
					World.conn.Transmit("势力战进程|" + World.TheLucChien_Progress.ToString());
					num = 0;
				}
				this.kssjint = num;
				foreach (Players players in World.allConnectedChars.Values)
				{
					bool flag2 = players.NhanVatToaDo_BanDo == 801;
					if (flag2)
					{
						players.GuiDi_TheLucChien_BieuTuong();
						players.GuiDi_TheLucChien_TinTuc_TranChienSapBatDau(this.kssjint);
						players.GuiDi_TheLucChien_DemNguoc(this.kssjint);
					}
					else
					{
						bool flag3 = players.Player_Job_leve >= 2 && players.NhanVatToaDo_BanDo != 801;
						if (flag3)
						{
							players.GuiDi_TheLucChien_LoiMoi_New2();
						}
					}
				}
				bool flag4 = this.kssjint <= 0;
				if (flag4)
				{
					int num2 = 0;
					int num3 = 0;
					int num4 = 0;
					bool flag5 = true;
					foreach (Players players2 in World.allConnectedChars.Values)
					{
						switch (num2)
						{
						case 0:
							num3 = 0;
							num4 = 140;
							break;
						case 1:
							num3 = -140;
							num4 = 0;
							break;
						case 2:
							num3 = 140;
							num4 = 0;
							break;
						case 3:
							num3 = 0;
							num4 = -140;
							break;
						}
						bool flag6 = players2.NhanVatToaDo_BanDo == 801;
						if (flag6)
						{
							players2.Mobile((float)num3, (float)num4, 15f, 801, 0);
							players2.SwitchPkMode(2);
							flag5 = false;
						}
						num2++;
						bool flag7 = num2 >= 4;
						if (flag7)
						{
							num2 = 0;
						}
					}
					bool flag8 = flag5;
					if (flag8)
					{
						this.Dispose();
					}
					else
					{
						this.ThoiGian1.Enabled = false;
						this.ThoiGian1.Close();
						this.ThoiGian1.Dispose();
						World.TheLucChien_Progress = 3;
						World.conn.Transmit("势力战进程|" + World.TheLucChien_Progress.ToString());
						this.kssjgj = DateTime.Now.AddMinutes((double)World.TheLucChien_TongThoiGianChienDau);
						this.ThoiGian2 = new Timer(10000.0);
						this.ThoiGian2.Elapsed += this.ThoiGianKetThucSuKien2;
						this.ThoiGian2.Enabled = true;
						this.ThoiGian2.AutoReset = true;
					}
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "Thế lực chiến TimeEndEvent1 error：" + ((ex != null) ? ex.ToString() : null));
			}
		}

		// Token: 0x06000470 RID: 1136 RVA: 0x00023F3C File Offset: 0x0002213C
		public void ThoiGianKetThucSuKien2(object sender, ElapsedEventArgs e)
		{
			try
			{
				int num = (World.TheLucChien_MidTime = (int)this.kssjgj.Subtract(DateTime.Now).TotalSeconds);
				foreach (Players players in World.allConnectedChars.Values)
				{
					bool flag = players.NhanVatToaDo_BanDo == 801;
					if (flag)
					{
						players.GuiDi_TheLucChien_TinTuc2();
						players.GuiDi_TheLucChien_TinTuc();
					}
				}
				bool flag2 = num <= 0;
				if (flag2)
				{
					this.ThoiGian2.Enabled = false;
					this.ThoiGian2.Close();
					this.ThoiGian2.Dispose();
					World.TheLucChien_Progress = 4;
					World.conn.Transmit("势力战进程|" + World.TheLucChien_Progress.ToString());
					this.ThoiGian3 = new Timer(30000.0);
					this.ThoiGian3.Elapsed += this.ThoiGianKetThucSuKien3;
					this.ThoiGian3.Enabled = true;
					this.ThoiGian3.AutoReset = false;
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "Thế lực chiến ThoiGianKetThucSuKien2 error：" + ((ex != null) ? ex.ToString() : null));
			}
		}

		// Token: 0x06000471 RID: 1137 RVA: 0x000240C0 File Offset: 0x000222C0
		public void ThoiGianKetThucSuKien3(object sender, ElapsedEventArgs e)
		{
			try
			{
				foreach (EventTopClass eventTopClass in World.EventTop.Values)
				{
					try
					{
						string tenNhanVat = eventTopClass.TenNhanVat;
						DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT TenNhanVat from [EventTop] where TenNhanVat ='{0}'", tenNhanVat));
						bool flag = dbtoDataTable != null && dbtoDataTable.Rows.Count > 0;
						if (flag)
						{
							DBA.ExeSqlCommand(string.Format("UPDATE EventTop SET BangPhai='{1}',DangCap={2},GietNguoiSoLuong=GietNguoiSoLuong+{3},TuVongSoLuong=TuVongSoLuong+{4},NpcDiemSo=NpcDiemSo+{5},TotalDiemSo=TotalDiemSo+{6} WHERE TenNhanVat='{0}'", new object[]
							{
								tenNhanVat,
								eventTopClass.BangPhai,
								eventTopClass.DangCap,
								eventTopClass.GietNguoiSoLuong,
								eventTopClass.TuVongSoLuong,
								eventTopClass.NPC_DiemSo,
								World.Set_Total_DiemSo(eventTopClass.GietNguoiSoLuong, eventTopClass.TuVongSoLuong, eventTopClass.NPC_DiemSo)
							}));
						}
						else
						{
							DBA.ExeSqlCommand(string.Format("INSERT INTO EventTop (TenNhanVat,BangPhai,TheLuc,DangCap,GietNguoiSoLuong,TuVongSoLuong,NpcDiemSo,TotalDiemSo)values('{0}','{1}','{2}',{3},{4},{5},{6},{7})", new object[]
							{
								tenNhanVat,
								eventTopClass.BangPhai,
								eventTopClass.TheLuc,
								eventTopClass.DangCap,
								eventTopClass.GietNguoiSoLuong,
								eventTopClass.TuVongSoLuong,
								eventTopClass.NPC_DiemSo,
								World.Set_Total_DiemSo(eventTopClass.GietNguoiSoLuong, eventTopClass.TuVongSoLuong, eventTopClass.NPC_DiemSo)
							}));
						}
						dbtoDataTable.Dispose();
						Players players = World.KiemTra_Ten_NguoiChoi(tenNhanVat);
						int num = 1;
						bool flag2 = players != null;
						if (flag2)
						{
							num = players.Player_Zx;
						}
						RxjhClass.Set_NguoiVinhDu_SoLieu(1, tenNhanVat, eventTopClass.NgheNghiep, eventTopClass.DangCap, num, eventTopClass.BangPhai, string.Empty, eventTopClass.GietNguoiSoLuong);
					}
					catch (Exception ex)
					{
						Form1.WriteLine(1, "Thế lực chiến Set_NguoiVinhDu_SoLieu() error：" + ((ex != null) ? ex.ToString() : null));
						Form1.WriteLine(100, "Thế lực chiến Set_NguoiVinhDu_SoLieu()   error：" + ((ex != null) ? ex.ToString() : null));
					}
				}
				World.TLCRewards();
				World.EventTop.Clear();
				bool flag3 = World.TheLucChien_ChinhPhai_DiemSo > World.TheLucChien_TaPhai_DiemSo;
				if (flag3)
				{
					this.TheLucChiensj = 1;
					this.jlsqlzj = "Chinh";
					World.GuiThongBao("Thế lực chiến kết thúc. Chính phải dành chiến thắng");
				}
				else
				{
					bool flag4 = World.TheLucChien_ChinhPhai_DiemSo == World.TheLucChien_TaPhai_DiemSo;
					if (flag4)
					{
						this.TheLucChiensj = 3;
						this.jlsqlzj = string.Empty;
						World.GuiThongBao("Thế lực chiến kết thúc 2 bên hòa nhau");
					}
					else
					{
						this.TheLucChiensj = 2;
						this.jlsqlzj = "Ta";
						World.GuiThongBao("Thế lực chiến kết thúc, Tà phái dành chiến thắng");
					}
				}
				try
				{
					foreach (EventTopClass eventTopClass2 in World.EventTop.Values)
					{
						bool flag5 = eventTopClass2.NguoiChoi.NhanVatToaDo_BanDo == 801;
						if (flag5)
						{
							eventTopClass2.NguoiChoi.GuiDi_TheLucChien_KetThuc_TinTuc(this.TheLucChiensj);
							bool flag6 = this.jlsqlzj != string.Empty;
							if (flag6)
							{
								bool flag7 = eventTopClass2.NguoiChoi.TheLucChien_PhePhai == this.jlsqlzj;
								if (flag7)
								{
									ForceWarRewardsClass rewards_By_WinLoseDraw = ForceWarRewardsClass.GetRewards_By_WinLoseDraw(1);
									ForceWarRewardsClass.Send_ForceWar_Rewards(rewards_By_WinLoseDraw, eventTopClass2.NguoiChoi);
								}
								else
								{
									ForceWarRewardsClass rewards_By_WinLoseDraw2 = ForceWarRewardsClass.GetRewards_By_WinLoseDraw(2);
									ForceWarRewardsClass.Send_ForceWar_Rewards(rewards_By_WinLoseDraw2, eventTopClass2.NguoiChoi);
								}
							}
							else
							{
								ForceWarRewardsClass rewards_By_WinLoseDraw3 = ForceWarRewardsClass.GetRewards_By_WinLoseDraw(3);
								ForceWarRewardsClass.Send_ForceWar_Rewards(rewards_By_WinLoseDraw3, eventTopClass2.NguoiChoi);
							}
						}
					}
				}
				catch (Exception ex2)
				{
					Form1.WriteLine(1, "Thế lực chiến Ban thưởng ngẫu nhiên hộp error：" + ((ex2 != null) ? ex2.ToString() : null));
					Form1.WriteLine(100, "Thế lực chiến Ban thưởng ngẫu nhiên hộp   error：" + ((ex2 != null) ? ex2.ToString() : null));
				}
				try
				{
				}
				catch (Exception ex3)
				{
					Form1.WriteLine(1, "Thế lực chiến BanThuong3HangDauTien() error：" + ((ex3 != null) ? ex3.ToString() : null));
					Form1.WriteLine(100, "Thế lực chiến BanThuong3HangDauTien()   error：" + ((ex3 != null) ? ex3.ToString() : null));
				}
				World.TheLucChien_Progress = 5;
				foreach (Players players2 in World.allConnectedChars.Values)
				{
					bool flag8 = players2.NhanVatToaDo_BanDo == 801;
					if (flag8)
					{
						players2.HeThongNhacNho("Mời bên thắng[" + this.jlsqlzj + "] Chờ đợi 30 Giây, chuẩn bị kỹ càng đánh giết siêu cấp BOSS.");
					}
				}
				World.conn.Transmit("势力战进程|" + World.TheLucChien_Progress.ToString());
				this.kssjgj = DateTime.Now.AddSeconds(330.0);
				this.ThoiGian3.Enabled = false;
				this.ThoiGian3.Close();
				this.ThoiGian3.Dispose();
				this.ThoiGian4 = new Timer(15000.0);
				this.ThoiGian4.Elapsed += this.ThoiGianKetThucSuKien4;
				this.ThoiGian4.Enabled = true;
				this.ThoiGian4.AutoReset = true;
				this.ThoiGian5 = new Timer(15000.0);
				this.ThoiGian5.Elapsed += this.ThoiGianKetThucSuKien5;
				this.ThoiGian5.Enabled = true;
				this.ThoiGian5.AutoReset = true;
			}
			catch (Exception ex4)
			{
				Form1.WriteLine(1, "Thế lực chiến ThoiGianKetThucSuKien3 error：" + ((ex4 != null) ? ex4.ToString() : null));
			}
		}

		// Token: 0x06000472 RID: 1138 RVA: 0x00024730 File Offset: 0x00022930
		public void BanThuong3HangDauTien()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("Select * from [EventTop] Order By GietNguoiSoLuong Desc", new object[0]));
			bool flag = dbtoDataTable != null;
			if (flag)
			{
				bool flag2 = dbtoDataTable.Rows.Count > 0;
				if (flag2)
				{
					for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
					{
						Players players = World.KiemTra_Ten_NguoiChoi(dbtoDataTable.Rows[i]["TenNhanVat"].ToString());
						bool flag3 = players != null;
						if (flag3)
						{
							switch (i)
							{
							case 0:
								players.CheckTheNumberOfIngotsInBaibaoge();
								players.KiemSoatCash_SoLuong(World.Hang1_GiaiThuong_Cash, 1);
								RxjhClass.BachBaoCacRecord(players.Userid, players.UserName, 0.0, "Thế lực chiến第一GiaiThuong", 1, World.Hang1_GiaiThuong_Cash);
								players.Save_CashData();
								break;
							case 1:
								players.CheckTheNumberOfIngotsInBaibaoge();
								players.KiemSoatCash_SoLuong(World.Hang1_GiaiThuong_Cash - 100 * i, 1);
								RxjhClass.BachBaoCacRecord(players.Userid, players.UserName, 0.0, "第二GiaiThuongCash", 1, World.Hang1_GiaiThuong_Cash - 100 * i);
								players.Save_CashData();
								break;
							case 2:
								players.CheckTheNumberOfIngotsInBaibaoge();
								players.KiemSoatCash_SoLuong(World.Hang1_GiaiThuong_Cash - 100 * i, 1);
								RxjhClass.BachBaoCacRecord(players.Userid, players.UserName, 0.0, "第三GiaiThuongCash", 1, World.Hang1_GiaiThuong_Cash - 100 * i);
								players.Save_CashData();
								break;
							case 3:
								players.CheckTheNumberOfIngotsInBaibaoge();
								players.KiemSoatCash_SoLuong(World.Hang1_GiaiThuong_Cash - 100 * i, 1);
								RxjhClass.BachBaoCacRecord(players.Userid, players.UserName, 0.0, "第四GiaiThuongCash", 1, World.Hang1_GiaiThuong_Cash - 100 * i);
								players.Save_CashData();
								break;
							case 4:
								players.CheckTheNumberOfIngotsInBaibaoge();
								players.KiemSoatCash_SoLuong(World.Hang1_GiaiThuong_Cash - 100 * i, 1);
								RxjhClass.BachBaoCacRecord(players.Userid, players.UserName, 0.0, "第五GiaiThuongCash", 1, World.Hang1_GiaiThuong_Cash - 100 * i);
								players.Save_CashData();
								break;
							}
						}
					}
				}
				dbtoDataTable.Dispose();
			}
		}

		// Token: 0x06000473 RID: 1139 RVA: 0x00024998 File Offset: 0x00022B98
		public void ThoiGianKetThucSuKien4(object sender, ElapsedEventArgs e)
		{
			try
			{
				int num = (World.TheLucChien_MidTime = (int)this.kssjgj.Subtract(DateTime.Now).TotalSeconds);
				foreach (Players players in World.allConnectedChars.Values)
				{
					bool flag = players.NhanVatToaDo_BanDo == 801;
					if (flag)
					{
						players.GuiDi_TheLucChien_TinTuc();
						bool flag2 = players.TheLucChien_PhePhai != this.jlsqlzj;
						if (flag2)
						{
							players.TheLucChien_PhePhai = string.Empty;
							players.TheLucChien_SatNhan_SoLuong = 0;
							players.TheLucChien_TuVong_SoLuong = 0;
							players.Mobile(-5f, -8f, 15f, 1201, 0);
						}
					}
				}
				bool flag3 = num <= 0;
				if (flag3)
				{
					this.ThoiGian4.Enabled = false;
					this.ThoiGian4.Close();
					this.ThoiGian4.Dispose();
					World.TheLucChien_Progress = 6;
					World.conn.Transmit("势力战进程|" + World.TheLucChien_Progress.ToString());
					foreach (Players players2 in World.allConnectedChars.Values)
					{
						bool flag4 = players2.NhanVatToaDo_BanDo == 801;
						if (flag4)
						{
							players2.TheLucChien_PhePhai = string.Empty;
							players2.TheLucChien_SatNhan_SoLuong = 0;
							players2.TheLucChien_TuVong_SoLuong = 0;
							players2.Mobile(-5f, -8f, 15f, 1201, 0);
						}
					}
					this.Dispose();
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "Thế lực chiến ThoiGianKetThucSuKien4 error：" + ((ex != null) ? ex.ToString() : null));
			}
		}

		// Token: 0x06000474 RID: 1140 RVA: 0x00024BC8 File Offset: 0x00022DC8
		public void ThoiGianKetThucSuKien5(object sender, ElapsedEventArgs e)
		{
			try
			{
				this.ThoiGian5.Enabled = false;
				this.ThoiGian5.Close();
				this.ThoiGian5.Dispose();
				World.AddNpc(15584, 0f, 0f, 801, "", 0f, 0f, 0);
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "Thế lực chiến ThoiGianKetThucSuKien5 error：" + ((ex != null) ? ex.ToString() : null));
			}
		}

		// Token: 0x06000475 RID: 1141 RVA: 0x00024C5C File Offset: 0x00022E5C
		public void Dispose()
		{
			try
			{
				foreach (Players players in World.allConnectedChars.Values)
				{
					bool flag = players.NhanVatToaDo_BanDo == 801;
					if (flag)
					{
						players.TheLucChien_PhePhai = string.Empty;
						players.TheLucChien_SatNhan_SoLuong = 0;
						players.TheLucChien_TuVong_SoLuong = 0;
						players.Mobile(-5f, -50f, 15f, 1201, 0);
					}
				}
				World.TheLucChien_Progress = 0;
				World.TheLucChien_MidTime = 0;
				World.TheLucChien_ChinhPhai_DiemSo = 0;
				World.TheLucChien_TaPhai_DiemSo = 0;
				World.TheLucChien_ChinhPhai_SoNguoi = 0;
				World.TheLucChien_TaPhai_SoNguoi = 0;
				bool flag2 = World.TheLucChien_Giam_NguoiChoi.Count > 0;
				if (flag2)
				{
					World.TheLucChien_Giam_NguoiChoi.Clear();
				}
				bool flag3 = this.ThoiGian1 != null;
				if (flag3)
				{
					this.ThoiGian1.Enabled = false;
					this.ThoiGian1.Close();
					this.ThoiGian1.Dispose();
					this.ThoiGian1 = null;
				}
				bool flag4 = this.ThoiGian2 != null;
				if (flag4)
				{
					this.ThoiGian2.Enabled = false;
					this.ThoiGian2.Close();
					this.ThoiGian2.Dispose();
					this.ThoiGian2 = null;
				}
				bool flag5 = this.ThoiGian3 != null;
				if (flag5)
				{
					this.ThoiGian3.Enabled = false;
					this.ThoiGian3.Close();
					this.ThoiGian3.Dispose();
					this.ThoiGian3 = null;
				}
				bool flag6 = this.ThoiGian4 != null;
				if (flag6)
				{
					this.ThoiGian4.Enabled = false;
					this.ThoiGian4.Close();
					this.ThoiGian4.Dispose();
					this.ThoiGian4 = null;
				}
				bool flag7 = this.ThoiGian5 != null;
				if (flag7)
				{
					this.ThoiGian5.Enabled = false;
					this.ThoiGian5.Close();
					this.ThoiGian5.Dispose();
					this.ThoiGian5 = null;
				}
				bool flag8 = World.eve != null;
				if (flag8)
				{
					World.eve = null;
				}
			}
			catch
			{
			}
			finally
			{
				World.conn.Transmit("势力战进程|" + World.TheLucChien_Progress.ToString());
				World.conn.Transmit(string.Concat(new object[]
				{
					"势力战人数|",
					World.TheLucChien_ChinhPhai_SoNguoi,
					"|",
					World.TheLucChien_TaPhai_SoNguoi
				}));
				World.TheLucChien_Progress = 0;
				World.TheLucChien_MidTime = 0;
				World.TheLucChien_ChinhPhai_DiemSo = 0;
				World.TheLucChien_TaPhai_DiemSo = 0;
				World.TheLucChien_ChinhPhai_SoNguoi = 0;
				World.TheLucChien_TaPhai_SoNguoi = 0;
				bool flag9 = World.TheLucChien_Giam_NguoiChoi.Count > 0;
				if (flag9)
				{
					World.TheLucChien_Giam_NguoiChoi.Clear();
				}
				bool flag10 = this.ThoiGian1 != null;
				if (flag10)
				{
					this.ThoiGian1.Enabled = false;
					this.ThoiGian1.Close();
					this.ThoiGian1.Dispose();
					this.ThoiGian1 = null;
				}
				bool flag11 = this.ThoiGian2 != null;
				if (flag11)
				{
					this.ThoiGian2.Enabled = false;
					this.ThoiGian2.Close();
					this.ThoiGian2.Dispose();
					this.ThoiGian2 = null;
				}
				bool flag12 = this.ThoiGian3 != null;
				if (flag12)
				{
					this.ThoiGian3.Enabled = false;
					this.ThoiGian3.Close();
					this.ThoiGian3.Dispose();
					this.ThoiGian3 = null;
				}
				bool flag13 = this.ThoiGian4 != null;
				if (flag13)
				{
					this.ThoiGian4.Enabled = false;
					this.ThoiGian4.Close();
					this.ThoiGian4.Dispose();
					this.ThoiGian4 = null;
				}
				bool flag14 = this.ThoiGian5 != null;
				if (flag14)
				{
					this.ThoiGian5.Enabled = false;
					this.ThoiGian5.Close();
					this.ThoiGian5.Dispose();
					this.ThoiGian5 = null;
				}
				bool flag15 = World.eve != null;
				if (flag15)
				{
					World.eve = null;
				}
				World.delNpc(801, 15584);
			}
		}

		// Token: 0x040001D9 RID: 473
		private string jlsqlzj = string.Empty;

		// Token: 0x040001DA RID: 474
		private Timer ThoiGian1;

		// Token: 0x040001DB RID: 475
		private Timer ThoiGian2;

		// Token: 0x040001DC RID: 476
		private Timer ThoiGian3;

		// Token: 0x040001DD RID: 477
		private Timer ThoiGian4;

		// Token: 0x040001DE RID: 478
		private Timer ThoiGian5;

		// Token: 0x040001DF RID: 479
		private DateTime kssj;

		// Token: 0x040001E0 RID: 480
		private DateTime kssjgj;

		// Token: 0x040001E1 RID: 481
		private int kssjint;

		// Token: 0x040001E2 RID: 482
		private int TheLucChiensj;
	}
}
