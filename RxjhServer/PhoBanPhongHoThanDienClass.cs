using System;
using System.Collections.Generic;
using System.Timers;

namespace RxjhServer
{
	// Token: 0x02000097 RID: 151
	public class PhoBanPhongHoThanDienClass : IDisposable
	{
		// Token: 0x06000998 RID: 2456 RVA: 0x00068714 File Offset: 0x00066914
		public PhoBanPhongHoThanDienClass()
		{
			try
			{
				World.List_PlayerHonChien.Clear();
				this.time_wait = DateTime.Now.AddMinutes((double)World.PhongHoThanDien_TimeWait);
				World.PhongHoThanDienProcess = 1;
				World.PhongHoThanDien_Round = 0;
				this.MonsterCount = 0;
				this.KetQuaThuThach = 0;
				this.ThoiGian1 = new Timer(1000.0);
				this.ThoiGian1.Elapsed += this.EventClassNew_Action;
				this.ThoiGian1.Enabled = true;
				this.ThoiGian1.AutoReset = true;
				this.TimeCountDown = World.PhongHoThanDien_TimePerRound;
				this.PHTD_MaxRound = PHTD_SettingClass.GetPHTD_MaxRound();
				World.conn.Transmit(string.Concat(new object[]
				{
					"帮派消息|",
					World.PhongHoThanDien_Register,
					"|null|6317|",
					World.ServerID
				}));
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "Phòng Hộ Thần Điện Bắt Đầu error：" + ((ex != null) ? ex.ToString() : null));
			}
		}

		// Token: 0x06000999 RID: 2457 RVA: 0x00068854 File Offset: 0x00066A54
		public void EventClassNew_Action(object sender, ElapsedEventArgs e)
		{
			foreach (Players players in World.allConnectedChars.Values)
			{
				bool flag = players.NhanVatToaDo_BanDo == 3101 && players.GMMode != 0;
				if (flag)
				{
					players.HeThongNhacNho("PhongHoThanDien_TienTrinh [" + World.PhongHoThanDienProcess.ToString() + "]", 7, "");
				}
			}
			try
			{
				try
				{
					bool flag2 = World.PhongHoThanDienProcess == 3;
					if (flag2)
					{
						List<NpcClass> list = new List<NpcClass>();
						foreach (NpcClass npcClass in MapClass.GetnpcTemplate(3101).Values)
						{
							list.Add(npcClass);
						}
						this.MonsterCount = list.Count;
						foreach (Players players2 in World.allConnectedChars.Values)
						{
							bool flag3 = players2.NhanVatToaDo_BanDo == 3101;
							if (flag3)
							{
								players2.GameNotice(4, 6344, this.MonsterCount.ToString() + "/200", "");
							}
						}
					}
				}
				catch (Exception ex)
				{
					Form1.WriteLine(1, "Phòng Hộ Thần Điện Cập nhật số lượng quái trong map : " + ((ex != null) ? ex.ToString() : null));
				}
				bool flag4 = World.PhongHoThanDienProcess == 1;
				if (flag4)
				{
					int num = (int)this.time_wait.Subtract(DateTime.Now).TotalSeconds;
					int num2 = (int)this.time_wait.Subtract(DateTime.Now).TotalSeconds;
					bool flag5 = num <= 0;
					if (flag5)
					{
						World.PhongHoThanDienProcess = 2;
						World.PhongHoThanDien_Round = 1;
					}
					this.time_wait_int = num;
					using (IEnumerator<Players> enumerator4 = World.allConnectedChars.Values.GetEnumerator())
					{
						while (enumerator4.MoveNext())
						{
							Players players3 = enumerator4.Current;
							bool flag6 = players3.NhanVatToaDo_BanDo == 3101;
							if (flag6)
							{
								bool flag7 = num2 >= 60;
								if (flag7)
								{
									int num3 = num2 / 60;
									players3.GameNotice(4, 6339, (num3 + 1).ToString() + " phut", "");
								}
								else
								{
									players3.GameNotice(4, 6339, num2.ToString() + " giay", "");
								}
							}
						}
						goto IL_B9A;
					}
				}
				bool flag8 = World.PhongHoThanDienProcess == 2;
				if (flag8)
				{
					World.PhongHoThanDienProcess = 3;
					this.AddMonsterAndBoss();
					this.Check_AddMonster = 1;
					this.time_war = DateTime.Now.AddMinutes((double)World.PhongHoThanDien_TimePerRound);
					using (IEnumerator<Players> enumerator5 = World.allConnectedChars.Values.GetEnumerator())
					{
						while (enumerator5.MoveNext())
						{
							Players players4 = enumerator5.Current;
							bool flag9 = players4.NhanVatToaDo_BanDo == 3101;
							if (flag9)
							{
								players4.Packet_Countdown(this.TimeCountDown * 60);
							}
						}
						goto IL_B9A;
					}
				}
				bool flag10 = World.PhongHoThanDienProcess == 3;
				if (flag10)
				{
					bool flag11 = this.Check_AddMonster == 0;
					if (flag11)
					{
						this.AddMonsterAndBoss();
						this.Check_AddMonster = 1;
						foreach (Players players5 in World.allConnectedChars.Values)
						{
							bool flag12 = players5.NhanVatToaDo_BanDo == 3101;
							if (flag12)
							{
								players5.Packet_Countdown(this.TimeCountDown * 60);
							}
						}
					}
					bool flag13 = World.PhongHoThanDien_Round < this.PHTD_MaxRound;
					if (flag13)
					{
						this.time_war_int = (int)this.time_war.Subtract(DateTime.Now).TotalSeconds;
						foreach (Players players6 in World.allConnectedChars.Values)
						{
							bool flag14 = players6.NhanVatToaDo_BanDo == 3101 && players6.GMMode != 0;
							if (flag14)
							{
								players6.HeThongNhacNho(string.Concat(new object[]
								{
									"time_war_int [",
									this.time_war_int,
									"]-PhongHoThanDien_Round [",
									World.PhongHoThanDien_Round,
									"]"
								}), 7, "");
							}
						}
						bool flag15 = this.time_war_int <= 0;
						if (flag15)
						{
							World.PhongHoThanDien_Round++;
							this.Check_AddMonster = 0;
							bool flag16 = World.PhongHoThanDien_Round == this.PHTD_MaxRound;
							if (flag16)
							{
								this.time_war = DateTime.Now.AddMinutes((double)World.PhongHoThanDien_TimeLastRound);
								this.TimeCountDown = World.PhongHoThanDien_TimeLastRound;
							}
							else
							{
								this.time_war = DateTime.Now.AddMinutes((double)World.PhongHoThanDien_TimePerRound);
								this.TimeCountDown = World.PhongHoThanDien_TimePerRound;
							}
						}
					}
					else
					{
						bool flag17 = World.PhongHoThanDien_Round == this.PHTD_MaxRound;
						if (flag17)
						{
							this.time_war_int = (int)this.time_war.Subtract(DateTime.Now).TotalSeconds;
							bool flag18 = this.time_war_int <= 0;
							if (flag18)
							{
								World.PhongHoThanDienProcess = 4;
								bool flag19 = this.MonsterCount == 0;
								if (flag19)
								{
									foreach (Players players7 in World.allConnectedChars.Values)
									{
										bool flag20 = players7.NhanVatToaDo_BanDo == 3101;
										if (flag20)
										{
											players7.GameNotice(1, 6342, "", "");
											this.KetQuaThuThach = 1;
										}
									}
									string text = string.Concat(new object[]
									{
										"G_Name : [",
										World.PhongHoThanDien_Register,
										"]-Kết Quả [Success]-MaxRound[",
										this.PHTD_MaxRound,
										"] / Round [",
										World.PhongHoThanDien_Round,
										"]-Progess [",
										World.PhongHoThanDienProcess,
										"]- MonsterCount [",
										this.MonsterCount,
										"] (",
										World.CheckMonsterInPHTD(),
										")"
									});
									logo.PhongHoThanDien(text);
								}
								else
								{
									World.PhongHoThanDienProcess = 4;
									foreach (Players players8 in World.allConnectedChars.Values)
									{
										bool flag21 = players8.NhanVatToaDo_BanDo == 3101;
										if (flag21)
										{
											players8.GameNotice(1, 6340, "", "");
											this.KetQuaThuThach = -1;
										}
									}
									string text2 = string.Concat(new object[]
									{
										"G_Name : [",
										World.PhongHoThanDien_Register,
										"]-Kết Quả [OverTime]-MaxRound[",
										this.PHTD_MaxRound,
										"] / Round [",
										World.PhongHoThanDien_Round,
										"]-Progess [",
										World.PhongHoThanDienProcess,
										"]- MonsterCount [",
										this.MonsterCount,
										"] (",
										World.CheckMonsterInPHTD(),
										")"
									});
									logo.PhongHoThanDien(text2);
								}
							}
						}
					}
					bool flag22 = this.MonsterCount > 200;
					if (flag22)
					{
						World.PhongHoThanDienProcess = 4;
						foreach (Players players9 in World.allConnectedChars.Values)
						{
							bool flag23 = players9.NhanVatToaDo_BanDo == 3101;
							if (flag23)
							{
								players9.GameNotice(1, 6341, "", "");
								this.KetQuaThuThach = -1;
							}
						}
						string text3 = string.Concat(new object[]
						{
							"G_Name : [",
							World.PhongHoThanDien_Register,
							"]-Kết Quả [Defeat]-MaxRound[",
							this.PHTD_MaxRound,
							"] / Round [",
							World.PhongHoThanDien_Round,
							"]-Progess [",
							World.PhongHoThanDienProcess,
							"]- MonsterCount [",
							this.MonsterCount,
							"] (",
							World.CheckMonsterInPHTD(),
							")"
						});
						logo.PhongHoThanDien(text3);
					}
				}
				else
				{
					bool flag24 = World.PhongHoThanDienProcess == 4;
					if (flag24)
					{
						World.PhongHoThanDienProcess = 5;
						this.time_end = DateTime.Now.AddMinutes((double)World.PhongHoThanDien_TimeEnd);
						bool flag25 = this.KetQuaThuThach == 1;
						if (flag25)
						{
							using (IEnumerator<Players> enumerator11 = World.allConnectedChars.Values.GetEnumerator())
							{
								while (enumerator11.MoveNext())
								{
									Players players10 = enumerator11.Current;
									bool flag26 = players10.NhanVatToaDo_BanDo == 3101;
									if (flag26)
									{
										players10.HeThongNhacNho("Thử thách thành công!!! vui lòng đợi giây lát để hệ thống phát quà.", 7, "");
										players10.HeThongNhacNho("Sau [" + World.PhongHoThanDien_TimeEnd.ToString() + "] phút sẽ tự động trở về Huyền Bột!!!", 7, "");
										players10.Packet_Countdown(World.PhongHoThanDien_TimeEnd * 60);
									}
									int player_PhongHoThanDien_DiemSo = players10.Player_PhongHoThanDien_DiemSo;
									players10.Player_CongHienBangPhai(player_PhongHoThanDien_DiemSo);
									players10.Player_PhongHoThanDien_DiemSo = 0;
								}
								goto IL_B9A;
							}
						}
						bool flag27 = this.KetQuaThuThach != -1;
						if (flag27)
						{
							goto IL_B9A;
						}
						using (IEnumerator<Players> enumerator12 = World.allConnectedChars.Values.GetEnumerator())
						{
							while (enumerator12.MoveNext())
							{
								Players players11 = enumerator12.Current;
								bool flag28 = players11.NhanVatToaDo_BanDo == 3101;
								if (flag28)
								{
									players11.HeThongNhacNho("Thử thách thất bại!!! Hãy cố gắng hơn vào lần sau.", 7, "");
									players11.HeThongNhacNho("Sau [" + World.PhongHoThanDien_TimeEnd.ToString() + "] phút sẽ tự động trở về Huyền Bột!!!", 7, "");
									players11.Packet_Countdown(World.PhongHoThanDien_TimeEnd * 60);
								}
								int player_PhongHoThanDien_DiemSo2 = players11.Player_PhongHoThanDien_DiemSo;
								players11.Player_CongHienBangPhai(player_PhongHoThanDien_DiemSo2);
								players11.Player_PhongHoThanDien_DiemSo = 0;
							}
							goto IL_B9A;
						}
					}
					bool flag29 = World.PhongHoThanDienProcess == 5;
					if (flag29)
					{
						this.time_end_int = (int)this.time_end.Subtract(DateTime.Now).TotalMilliseconds;
						bool flag30 = this.KetQuaThuThach == 1;
						if (flag30)
						{
							foreach (Players players12 in World.allConnectedChars.Values)
							{
								int player_PhongHoThanDien_DiemSo3 = players12.Player_PhongHoThanDien_DiemSo;
								players12.Player_CongHienBangPhai(player_PhongHoThanDien_DiemSo3);
								players12.Player_PhongHoThanDien_DiemSo = 0;
							}
						}
						bool flag31 = this.time_end_int < 0;
						if (flag31)
						{
							this.Dispose();
						}
					}
				}
				IL_B9A:;
			}
			catch (Exception ex2)
			{
				Form1.WriteLine(1, string.Concat(new object[]
				{
					"Phòng Hộ Thần Điện error [ Tiến Trình : ",
					World.PhongHoThanDienProcess,
					" ] : ",
					(ex2 != null) ? ex2.ToString() : null
				}));
			}
		}

		// Token: 0x0600099A RID: 2458 RVA: 0x000695B4 File Offset: 0x000677B4
		public void AddMonsterAndBoss()
		{
			PHTD_SettingClass valueByRound = PHTD_SettingClass.GetValueByRound(World.PhongHoThanDien_Round);
			bool flag = valueByRound != null;
			if (flag)
			{
				bool flag2 = valueByRound.FLD_MonsterID != 0 && valueByRound.FLD_MonsterAmount > 0;
				if (flag2)
				{
					for (int i = 0; i < valueByRound.FLD_MonsterAmount; i++)
					{
						RandomPositionClass randomPosition = RandomPositionClass.GetRandomPosition(3101, 0);
						bool flag3 = randomPosition != null;
						if (flag3)
						{
							World.AddNpcPHTD(valueByRound.FLD_MonsterID, randomPosition.FLD_X, randomPosition.FLD_Y, 3101, valueByRound.FLD_MonsterPoint);
						}
					}
				}
				bool flag4 = valueByRound.FLD_BossID != 0 && valueByRound.FLD_BossAmount > 0;
				if (flag4)
				{
					for (int j = 0; j < valueByRound.FLD_BossAmount; j++)
					{
						RandomPositionClass randomPosition2 = RandomPositionClass.GetRandomPosition(3101, 0);
						bool flag5 = randomPosition2 != null;
						if (flag5)
						{
							World.AddNpcPHTD(valueByRound.FLD_BossID, randomPosition2.FLD_X, randomPosition2.FLD_Y, 3101, valueByRound.FLD_BossPoint);
						}
					}
				}
			}
		}

		// Token: 0x0600099B RID: 2459 RVA: 0x000696C4 File Offset: 0x000678C4
		public void Dispose()
		{
			try
			{
				Form1.WriteLine(2, "Thế lực chiến Kết Thúc!!!!");
				foreach (Players players in World.allConnectedChars.Values)
				{
					bool flag = players.NhanVatToaDo_BanDo == 3101;
					if (flag)
					{
						players.Mobile(420f, 1550f, 15f, 101, 0);
					}
				}
				World.PhongHoThanDienProcess = 0;
				World.PhongHoThanDien_Register = "";
				this.Check_AddMonster = 0;
				this.TimeCountDown = 0;
				this.MonsterCount = 0;
				this.KetQuaThuThach = 0;
				this.PHTD_MaxRound = 0;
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
				bool flag4 = World.PBPhongHoThanDien != null;
				if (flag4)
				{
					World.PBPhongHoThanDien = null;
				}
				World.ClearNPC_InMap(3101);
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "Phòng Hộ Thần Điện Dispose() error：" + ((ex != null) ? ex.ToString() : null));
			}
		}

		// Token: 0x0400066F RID: 1647
		private Timer ThoiGian1;

		// Token: 0x04000670 RID: 1648
		private DateTime time_wait;

		// Token: 0x04000671 RID: 1649
		private DateTime time_war;

		// Token: 0x04000672 RID: 1650
		private DateTime time_end;

		// Token: 0x04000673 RID: 1651
		private int time_wait_int;

		// Token: 0x04000674 RID: 1652
		private int time_war_int;

		// Token: 0x04000675 RID: 1653
		private int time_end_int;

		// Token: 0x04000676 RID: 1654
		private int PHTD_MaxRound = 10;

		// Token: 0x04000677 RID: 1655
		private int Check_AddMonster;

		// Token: 0x04000678 RID: 1656
		private int TimeCountDown = 0;

		// Token: 0x04000679 RID: 1657
		private int MonsterCount = 0;

		// Token: 0x0400067A RID: 1658
		private int KetQuaThuThach = 0;
	}
}
