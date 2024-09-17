using System;
using System.Collections.Generic;
using System.Data;
using System.Threading;
using System.Timers;
using RxjhServer.DbClss;

namespace RxjhServer
{
	// Token: 0x02000050 RID: 80
	public class EventClassNew : IDisposable
	{
		// Token: 0x06000476 RID: 1142 RVA: 0x000250C8 File Offset: 0x000232C8
		public EventClassNew()
		{
			try
			{
				World.EventTop.Clear();
				World.List_Member_TLC.Clear();
				DBA.ExeSqlCommand(string.Format("DELETE EventTop", new object[0]));
				this.time_wait = DateTime.Now.AddMinutes((double)World.TheLucChien_ThoiGianCho);
				World.TheLucChien_Progress = 1;
				World.TheLucChien_ChinhPhai_DiemSo = 0;
				World.TheLucChien_TaPhai_DiemSo = 0;
				this.Check_ThaBoss_TLC = 0;
				this.ResetProcess3 = DateTime.Now;
				this.ResetBXH_TLC = DateTime.Now;
				this.Wait_Boss = DateTime.Now;
				this.ThoiGian1 = new global::System.Timers.Timer(1000.0);
				this.ThoiGian1.Elapsed += this.EventClassNew_Action;
				this.ThoiGian1.Enabled = true;
				this.ThoiGian1.AutoReset = true;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "Thế lực chiến EventClass error：" + ((ex != null) ? ex.ToString() : null));
			}
		}

		// Token: 0x06000477 RID: 1143 RVA: 0x000251EC File Offset: 0x000233EC
		public void EventClassNew_Action(object sender, ElapsedEventArgs e)
		{
			try
			{
				bool flag = World.TheLucChien_Progress == 1;
				if (flag)
				{
					int num = (int)this.time_wait.Subtract(DateTime.Now).TotalSeconds;
					bool flag2 = num <= 0;
					if (flag2)
					{
						World.TheLucChien_Progress = 2;
						World.TheLucChien_ChinhPhai_DiemSo = 0;
						World.TheLucChien_TaPhai_DiemSo = 0;
						num = 0;
					}
					this.time_wait_int = num;
					using (IEnumerator<Players> enumerator = World.allConnectedChars.Values.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							Players players = enumerator.Current;
							bool flag3 = players.NhanVatToaDo_BanDo == 801;
							if (flag3)
							{
								players.GuiDi_TheLucChien_BieuTuong();
								players.GuiDi_TheLucChien_TinTuc_TranChienSapBatDau(this.time_wait_int);
								players.GuiDi_TheLucChien_DemNguoc(this.time_wait_int);
							}
							else
							{
								bool flag4 = players.Player_Job_leve >= 2 && players.NhanVatToaDo_BanDo != 801;
								if (flag4)
								{
									players.GuiDi_TheLucChien_LoiMoi_New2();
								}
							}
						}
						goto IL_8D0;
					}
				}
				bool flag5 = World.TheLucChien_Progress == 2;
				if (flag5)
				{
					World.TheLucChien_Progress = 3;
					this.time_war = DateTime.Now.AddMinutes((double)World.TheLucChien_TongThoiGianChienDau);
					bool flag6 = World.TLC_Buff_HoTro == 0;
					if (flag6)
					{
						goto IL_8D0;
					}
					using (IEnumerator<Players> enumerator2 = World.allConnectedChars.Values.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							Players players2 = enumerator2.Current;
							bool flag7 = players2.NhanVatToaDo_BanDo == 801;
							if (flag7)
							{
								players2.HeThongNhacNho("Hãy chọn buff hỗ trợ Thế Lực Chiến theo hướng dẫn!!!", 7, "");
								players2.HeThongNhacNho("Bấm lệnh !buffsucmanh để nhận thêm [" + World.TLC_Buff_HoTro_ATK.ToString() + "] công lực!!!", 7, "");
								players2.HeThongNhacNho("Bấm lệnh !buffphongthu để nhận thêm [" + World.TLC_Buff_HoTro_DEF.ToString() + "] phòng thủ!!!", 7, "");
								players2.HeThongNhacNho("Bấm lệnh !buffsinhmenh để nhận thêm [" + World.TLC_Buff_HoTro_HP.ToString() + "] sinh mệnh!!!", 7, "");
							}
						}
						goto IL_8D0;
					}
				}
				bool flag8 = World.TheLucChien_Progress == 3;
				if (flag8)
				{
					foreach (Players players3 in World.allConnectedChars.Values)
					{
						bool flag9 = players3.NhanVatToaDo_BanDo == 801;
						if (flag9)
						{
							bool flag10 = players3.CharacterPKMode != 1;
							if (flag10)
							{
								players3.SwitchPkMode(1);
							}
						}
					}
					bool flag11 = DateTime.Now.Subtract(this.ResetProcess3).TotalMilliseconds > 10000.0;
					if (flag11)
					{
						this.ResetProcess3 = DateTime.Now;
						this.time_war_int = (World.TheLucChien_MidTime = (int)this.time_war.Subtract(DateTime.Now).TotalSeconds);
						foreach (Players players4 in World.allConnectedChars.Values)
						{
							bool flag12 = players4.NhanVatToaDo_BanDo == 801;
							if (flag12)
							{
								players4.GuiDi_TheLucChien_TinTuc2();
								players4.GuiDi_TheLucChien_TinTuc();
							}
						}
						bool flag13 = this.time_war_int <= 0;
						if (flag13)
						{
							World.TheLucChien_Progress = 4;
						}
					}
				}
				else
				{
					bool flag14 = World.TheLucChien_Progress == 4;
					if (flag14)
					{
						World.TheLucChien_Progress = 5;
						bool flag15 = World.TheLucChien_KieuXepHang == 1;
						if (flag15)
						{
							World.TLCRewards_NewType();
						}
						else
						{
							World.TLCRewards();
						}
						bool flag16 = World.TheLucChien_ChinhPhai_DiemSo > World.TheLucChien_TaPhai_DiemSo;
						if (flag16)
						{
							this.TheLucChiensj = 1;
							this.jlsqlzj = "Chinh";
							World.GuiThongBao("Thế lực chiến kết thúc. Chính phải dành chiến thắng");
						}
						else
						{
							bool flag17 = World.TheLucChien_ChinhPhai_DiemSo == World.TheLucChien_TaPhai_DiemSo;
							if (flag17)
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
						foreach (EventTopClass eventTopClass in World.EventTop.Values)
						{
							Form1.WriteLine(3, string.Concat(new object[] { "Trao Quà TLC : ", eventTopClass.TenNhanVat, "| TheLucChiensj : ", this.TheLucChiensj }));
							try
							{
								eventTopClass.NguoiChoi.GuiDi_TheLucChien_KetThuc_TinTuc(this.TheLucChiensj);
								bool flag18 = this.jlsqlzj != string.Empty;
								if (flag18)
								{
									bool flag19 = eventTopClass.NguoiChoi.TheLucChien_PhePhai == this.jlsqlzj;
									if (flag19)
									{
										ForceWarRewardsClass rewards_By_WinLoseDraw = ForceWarRewardsClass.GetRewards_By_WinLoseDraw(1);
										ForceWarRewardsClass.Send_ForceWar_Rewards(rewards_By_WinLoseDraw, eventTopClass.NguoiChoi);
									}
									else
									{
										ForceWarRewardsClass rewards_By_WinLoseDraw2 = ForceWarRewardsClass.GetRewards_By_WinLoseDraw(2);
										ForceWarRewardsClass.Send_ForceWar_Rewards(rewards_By_WinLoseDraw2, eventTopClass.NguoiChoi);
									}
								}
								else
								{
									ForceWarRewardsClass rewards_By_WinLoseDraw3 = ForceWarRewardsClass.GetRewards_By_WinLoseDraw(3);
									ForceWarRewardsClass.Send_ForceWar_Rewards(rewards_By_WinLoseDraw3, eventTopClass.NguoiChoi);
								}
							}
							catch
							{
								Form1.WriteLine(1, "Thế Lực Chiến Ban Thưởng Phạm Sai Lầm. Không tìm thấy đối tượng!!!");
							}
						}
						foreach (Players players5 in World.allConnectedChars.Values)
						{
							bool flag20 = players5.NhanVatToaDo_BanDo == 801;
							if (flag20)
							{
								players5.HeThongNhacNho("Mời bên thắng[" + this.jlsqlzj + "] Chờ đợi 30 Giây, chuẩn bị kỹ càng đánh giết siêu cấp BOSS.");
							}
						}
						this.Wait_Boss = DateTime.Now;
					}
					else
					{
						bool flag21 = World.TheLucChien_Progress == 5;
						if (flag21)
						{
							foreach (Players players6 in World.allConnectedChars.Values)
							{
								bool flag22 = players6.NhanVatToaDo_BanDo == 801;
								if (flag22)
								{
									players6.GuiDi_TheLucChien_TinTuc();
									bool flag23 = players6.TheLucChien_PhePhai != this.jlsqlzj;
									if (flag23)
									{
										players6.Mobile(420f, 1550f, 15f, 101, 0);
									}
								}
							}
							bool flag24 = DateTime.Now.Subtract(this.Wait_Boss).TotalMilliseconds > 30000.0 && this.Check_ThaBoss_TLC == 0;
							if (flag24)
							{
								this.Check_ThaBoss_TLC = 1;
								this.time_boss = DateTime.Now.AddMinutes((double)World.TheLucChien_ThoiGianDanhBoss);
								World.TheLucChien_Progress = 6;
								foreach (Players players7 in World.allConnectedChars.Values)
								{
									bool flag25 = players7.NhanVatToaDo_BanDo == 801;
									if (flag25)
									{
										players7.Mobile(0f, 0f, 15f, 801, 0);
									}
								}
								Thread.Sleep(3000);
								World.AddNpc(World.TheLucChien_Boss_ID, 0f, 0f, 801, "", 0f, 0f, 0);
								Thread.Sleep(1000);
								World.AddNpc(World.TheLucChien_Boss_ID, 10f, 0f, 801, "", 0f, 0f, 0);
								Thread.Sleep(1000);
								World.AddNpc(World.TheLucChien_Boss_ID, -10f, 0f, 801, "", 0f, 0f, 0);
								Thread.Sleep(1000);
								World.AddNpc(World.TheLucChien_Boss_ID, 15f, -5f, 801, "", 0f, 0f, 0);
								Thread.Sleep(1000);
								World.AddNpc(World.TheLucChien_Boss_ID, -15f, 5f, 801, "", 0f, 0f, 0);
								Thread.Sleep(1000);
								World.AddNpc(World.TheLucChien_Boss_ID, -12f, 10f, 801, "", 0f, 0f, 0);
							}
						}
						else
						{
							bool flag26 = World.TheLucChien_Progress == 6;
							if (flag26)
							{
								int num2 = (int)this.time_boss.Subtract(DateTime.Now).TotalMilliseconds;
								bool flag27 = num2 < 0;
								if (flag27)
								{
									this.Dispose();
								}
							}
						}
					}
				}
				IL_8D0:;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, string.Concat(new object[]
				{
					"Thế lực chiến EventClass error [ Tiến Trình : ",
					World.TheLucChien_Progress,
					" ] : ",
					(ex != null) ? ex.ToString() : null
				}));
			}
			try
			{
				bool flag28 = World.TheLucChien_Progress >= 2 && World.TheLucChien_Progress < 5 && (DateTime.Now.Subtract(this.ResetBXH_TLC).TotalMilliseconds > 30000.0 || World.TheLucChien_Progress == 4);
				if (flag28)
				{
					foreach (EventTopClass eventTopClass2 in World.EventTop.Values)
					{
						try
						{
							string tenNhanVat = eventTopClass2.TenNhanVat;
							DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT TenNhanVat from [EventTop] where TenNhanVat ='{0}'", tenNhanVat));
							bool flag29 = dbtoDataTable != null && dbtoDataTable.Rows.Count > 0;
							if (flag29)
							{
								DBA.ExeSqlCommand(string.Format("UPDATE EventTop SET BangPhai='{1}',DangCap={2},GietNguoiSoLuong={3},TuVongSoLuong={4},NpcDiemSo={5},TotalDiemSo={6} WHERE TenNhanVat='{0}'", new object[]
								{
									tenNhanVat,
									eventTopClass2.BangPhai,
									eventTopClass2.DangCap,
									eventTopClass2.GietNguoiSoLuong,
									eventTopClass2.TuVongSoLuong,
									eventTopClass2.NPC_DiemSo,
									World.Set_Total_DiemSo(eventTopClass2.GietNguoiSoLuong, eventTopClass2.TuVongSoLuong, eventTopClass2.NPC_DiemSo)
								}));
							}
							else
							{
								DBA.ExeSqlCommand(string.Format("INSERT INTO EventTop (TenNhanVat,BangPhai,TheLuc,DangCap,GietNguoiSoLuong,TuVongSoLuong,NpcDiemSo,TotalDiemSo)values('{0}','{1}','{2}',{3},{4},{5},{6},{7})", new object[]
								{
									tenNhanVat,
									eventTopClass2.BangPhai,
									eventTopClass2.TheLuc,
									eventTopClass2.DangCap,
									eventTopClass2.GietNguoiSoLuong,
									eventTopClass2.TuVongSoLuong,
									eventTopClass2.NPC_DiemSo,
									World.Set_Total_DiemSo(eventTopClass2.GietNguoiSoLuong, eventTopClass2.TuVongSoLuong, eventTopClass2.NPC_DiemSo)
								}));
							}
							dbtoDataTable.Dispose();
						}
						catch (Exception ex2)
						{
							Form1.WriteLine(1, "Thế lực chiến Set_NguoiVinhDu_SoLieu() error：" + ((ex2 != null) ? ex2.ToString() : null));
							Form1.WriteLine(100, "Thế lực chiến Set_NguoiVinhDu_SoLieu()   error：" + ((ex2 != null) ? ex2.ToString() : null));
						}
					}
				}
			}
			catch (Exception ex3)
			{
				Form1.WriteLine(1, "Thế lực chiến Cập nhật bảng điểm Database Error : " + ((ex3 != null) ? ex3.ToString() : null));
			}
		}

		// Token: 0x06000478 RID: 1144 RVA: 0x00025EB0 File Offset: 0x000240B0
		public void Dispose()
		{
			try
			{
				Form1.WriteLine(2, "Thế lực chiến Kết Thúc!!!!");
				foreach (Players players in World.allConnectedChars.Values)
				{
					bool flag = players.NhanVatToaDo_BanDo == 801;
					if (flag)
					{
						players.TheLucChien_PhePhai = string.Empty;
						players.TheLucChien_SatNhan_SoLuong = 0;
						players.TheLucChien_TuVong_SoLuong = 0;
						players.Mobile(420f, 1550f, 15f, 101, 0);
					}
				}
				World.TheLucChien_Progress = 0;
				World.TheLucChien_ChinhPhai_DiemSo = 0;
				World.TheLucChien_TaPhai_DiemSo = 0;
				World.TheLucChien_ChinhPhai_SoNguoi = 0;
				World.TheLucChien_TaPhai_SoNguoi = 0;
				bool flag2 = World.List_Member_TLC.Count > 0;
				if (flag2)
				{
					World.List_Member_TLC.Clear();
				}
				bool flag3 = this.ThoiGian1 != null;
				if (flag3)
				{
					this.ThoiGian1.Enabled = false;
					this.ThoiGian1.Close();
					this.ThoiGian1.Dispose();
					this.ThoiGian1 = null;
				}
				bool flag4 = World.tlcmoi != null;
				if (flag4)
				{
					World.tlcmoi = null;
				}
				World.delNpc(801, 15137);
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "Thế lực chiến Dispose() error：" + ((ex != null) ? ex.ToString() : null));
			}
		}

		// Token: 0x040001E3 RID: 483
		private string jlsqlzj = string.Empty;

		// Token: 0x040001E4 RID: 484
		private global::System.Timers.Timer ThoiGian1;

		// Token: 0x040001E5 RID: 485
		private DateTime time_wait;

		// Token: 0x040001E6 RID: 486
		private DateTime time_war;

		// Token: 0x040001E7 RID: 487
		private DateTime time_boss;

		// Token: 0x040001E8 RID: 488
		private int time_wait_int;

		// Token: 0x040001E9 RID: 489
		private int time_war_int;

		// Token: 0x040001EA RID: 490
		private int TheLucChiensj = 0;

		// Token: 0x040001EB RID: 491
		private DateTime ResetProcess3;

		// Token: 0x040001EC RID: 492
		private DateTime ResetBXH_TLC;

		// Token: 0x040001ED RID: 493
		private DateTime Wait_Boss;

		// Token: 0x040001EE RID: 494
		private int Check_ThaBoss_TLC;
	}
}
