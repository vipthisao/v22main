using System;
using System.Collections.Generic;
using System.Timers;
using RxjhServer;

// Token: 0x02000011 RID: 17
public class EventHangMaClass : IDisposable
{
	// Token: 0x06000016 RID: 22 RVA: 0x0000B2A4 File Offset: 0x000094A4
	public EventHangMaClass()
	{
		try
		{
			Form1.WriteLine(0, "Phó Bản Hàng Ma Begin-");
			foreach (Players players in World.allConnectedChars.Values)
			{
				bool flag = players.NhanVatToaDo_BanDo == World.EventHangMa_MapID;
				if (flag)
				{
					players.GameMessage("ThýÒ thaìch HaÌng Ma seÞ bãìt ðâÌu sau 60 giây", 6, "Hêò Thôìng");
					players.GameMessage("ThýÒ thaìch HaÌng Ma seÞ bãìt ðâÌu sau 60 giây", 8, "Hêò Thôìng");
					players.Packet_Countdown(55);
				}
			}
			this.t_wait_HangMa = DateTime.Now.AddSeconds(55.0);
			World.EventHangMaProcess = 1;
			this.HangMa_WAVE = 1;
			this.Time_Wait_HangMa = new Timer(1000.0);
			this.Time_Wait_HangMa.Elapsed += this.TimeWait_HangMa;
			this.Time_Wait_HangMa.Enabled = true;
			this.Time_Wait_HangMa.AutoReset = true;
		}
		catch (Exception ex)
		{
			int num = 1;
			string text = "Event Hàng Ma error：";
			Exception ex2 = ex;
			Form1.WriteLine(num, text + ((ex2 != null) ? ex2.ToString() : null));
		}
	}

	// Token: 0x06000017 RID: 23 RVA: 0x0000B408 File Offset: 0x00009608
	public void TimeWait_HangMa(object sender, ElapsedEventArgs e)
	{
		bool flag = World.jlMsg == 1;
		if (flag)
		{
			Form1.WriteLine(0, "TimeWait_HangMa");
		}
		try
		{
			int num = (int)this.t_wait_HangMa.Subtract(DateTime.Now).TotalSeconds;
			bool flag2 = num <= 0;
			if (flag2)
			{
				World.EventHangMaProcess = 2;
				this.Time_Wait_HangMa.Enabled = false;
				this.Time_Wait_HangMa.Close();
				this.Time_Wait_HangMa.Dispose();
				this.reset = 1;
				this.t_start_THC1 = DateTime.Now.AddMinutes(5.0);
				this.Time_Start_HangMa = new Timer(5000.0);
				this.Time_Start_HangMa.Elapsed += this.TimeStart_HangMa;
				this.Time_Start_HangMa.Enabled = true;
				this.Time_Start_HangMa.AutoReset = true;
			}
		}
		catch (Exception ex)
		{
			int num2 = 1;
			string text = "Event HangMa Step1 Error：";
			Exception ex2 = ex;
			Form1.WriteLine(num2, text + ((ex2 != null) ? ex2.ToString() : null));
		}
	}

	// Token: 0x06000018 RID: 24 RVA: 0x0000B52C File Offset: 0x0000972C
	public void TimeStart_HangMa(object sender, ElapsedEventArgs e)
	{
		bool flag = World.jlMsg == 1;
		if (flag)
		{
			Form1.WriteLine(0, "TimeStart_HangMa");
		}
		try
		{
			int num = (int)this.t_start_THC1.Subtract(DateTime.Now).TotalSeconds;
			bool flag2 = this.reset == 1;
			if (flag2)
			{
				bool flag3 = this.HangMa_WAVE <= World.List_PBHangMaSetting.Count;
				if (flag3)
				{
					this.reset = 0;
					this.t_start_THC1 = DateTime.Now.AddMinutes((double)World.List_PBHangMaSetting[this.HangMa_WAVE].FLD_TIME);
					foreach (Players players in World.allConnectedChars.Values)
					{
						bool flag4 = players.NhanVatToaDo_BanDo == World.EventHangMa_MapID;
						if (flag4)
						{
							players.Packet_Countdown(World.List_PBHangMaSetting[this.HangMa_WAVE].FLD_TIME * 60);
							players.GameMessage("ThýÒ thaìch AÒi " + this.HangMa_WAVE.ToString() + " bãìt ðâÌu", 7, "Hêò Thôìng");
							players.GameNotice(this.HangMa_WAVE, 5159, "1", "1");
						}
					}
					World.Add_NPC_PBHangMa(this.HangMa_WAVE, 0);
					goto IL_807;
				}
				Form1.WriteLine(0, "Time_Start HangMa End");
				this.Time_Start_HangMa.Enabled = false;
				this.Time_Start_HangMa.Close();
				this.Time_Start_HangMa.Dispose();
				World.EventHangMaProcess = 100;
				this.Time_Wait_End_HangMa = new Timer(5000.0);
				this.t_wait_end_THC = DateTime.Now.AddSeconds(10.0);
				this.Time_Wait_End_HangMa.Elapsed += this.Time_WaitEnd_THC;
				this.Time_Wait_End_HangMa.Enabled = true;
				this.Time_Wait_End_HangMa.AutoReset = true;
				using (IEnumerator<Players> enumerator2 = World.allConnectedChars.Values.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						Players players2 = enumerator2.Current;
						bool flag5 = players2.NhanVatToaDo_BanDo == World.EventHangMa_MapID;
						if (flag5)
						{
							players2.GameMessage("Team cuÒa baòn ðaÞ chiêìn thãìng", 8, "Hêò Thôìng");
							players2.GameNotice(this.HangMa_WAVE, 5157, "1", "1");
							string.Concat(new object[] { "[", players2.Userid, "] ", players2.UserName, " Vượt Ải ", this.HangMa_WAVE, " thành công" });
						}
					}
					goto IL_807;
				}
			}
			bool flag6 = World.CheckKillAll_Monster_HangMa();
			if (flag6)
			{
				bool flag7 = this.thaboss == 0;
				if (flag7)
				{
					World.Add_NPC_PBHangMa(this.HangMa_WAVE, 1);
					this.thaboss = 1;
				}
				else
				{
					bool flag8 = World.CheckKillAll_Monster_HangMa();
					if (flag8)
					{
						int fld_GOLD = World.List_PBHangMaSetting[this.HangMa_WAVE].FLD_GOLD;
						int fld_VoHuan = World.List_PBHangMaSetting[this.HangMa_WAVE].FLD_VoHuan;
						int fld_VoHoang = World.List_PBHangMaSetting[this.HangMa_WAVE].FLD_VoHoang;
						string fld_ITEM = World.List_PBHangMaSetting[this.HangMa_WAVE].FLD_ITEM;
						foreach (Players players3 in World.allConnectedChars.Values)
						{
							bool flag9 = players3.NhanVatToaDo_BanDo == World.EventHangMa_MapID;
							if (flag9)
							{
								players3.GameMessage("ThýÒ thaìch AÒi " + this.HangMa_WAVE.ToString() + " thaÌnh công", 7, "Hêò Thôìng");
								bool flag10 = fld_GOLD != 0;
								if (flag10)
								{
									players3.KiemSoatGold_SoLuong((long)fld_GOLD, 1);
								}
								bool flag11 = fld_VoHuan != 0;
								if (flag11)
								{
									players3.Player_WuXun += fld_VoHuan;
									players3.HeThongNhacNho("Bạn nhận được " + fld_VoHuan.ToString() + " võ huân", 10, "Hêò Thôìng");
								}
								bool flag12 = fld_VoHoang != 0;
								if (flag12)
								{
									players3.Player_VoHoang += fld_VoHoang;
								}
								bool flag13 = fld_ITEM != "";
								if (flag13)
								{
									string[] array = fld_ITEM.Split(new char[] { ';' });
									for (int i = 0; i < array.Length; i++)
									{
										bool flag14 = array[i] != "";
										if (flag14)
										{
											string[] array2 = array[i].Split(new char[] { ',' });
											int num2 = players3.Find_Package_Empty(players3);
											bool flag15 = num2 != -1;
											if (flag15)
											{
												bool flag16 = array2.Length == 12;
												if (flag16)
												{
													players3.AddItemOptions(int.Parse(array2[0]), num2, int.Parse(array2[1]), int.Parse(array2[2]), int.Parse(array2[3]), int.Parse(array2[4]), int.Parse(array2[5]), int.Parse(array2[6]), int.Parse(array2[7]), int.Parse(array2[8]), int.Parse(array2[9]), int.Parse(array2[10]), int.Parse(array2[11]), 0);
													bool flag17 = string.Concat(new object[]
													{
														"[",
														players3.Userid,
														"] ",
														players3.UserName,
														" : ",
														int.Parse(array2[0])
													}) == null;
													if (flag17)
													{
													}
												}
												else
												{
													players3.HeThongNhacNho("Phần thưởng có sai xót, vui lòng liên hệ Admin", 7, "");
												}
											}
											else
											{
												players3.GameMessage("Tuìi ðôÌ ðaÞ ðâÌy vui loÌng kiêÒm tra!", 7, "");
											}
										}
									}
								}
								players3.UpdateMartialArtsAndStatus();
								players3.Update_Item_In_Bag();
								players3.UpdateMoneyAndWeight();
							}
						}
						this.HangMa_WAVE++;
						this.reset = 1;
						this.thaboss = 0;
					}
				}
			}
			bool flag18 = num <= 0;
			if (flag18)
			{
				Form1.WriteLine(0, "Time_Start HangMa End");
				this.BossHangMaID = 0;
				this.Time_Start_HangMa.Enabled = false;
				this.Time_Start_HangMa.Close();
				this.Time_Start_HangMa.Dispose();
				World.EventHangMaProcess = 100;
				this.Time_Wait_End_HangMa = new Timer(5000.0);
				this.t_wait_end_THC = DateTime.Now.AddSeconds(10.0);
				this.Time_Wait_End_HangMa.Elapsed += this.Time_WaitEnd_THC;
				this.Time_Wait_End_HangMa.Enabled = true;
				this.Time_Wait_End_HangMa.AutoReset = true;
				foreach (Players players4 in World.allConnectedChars.Values)
				{
					bool flag19 = players4.NhanVatToaDo_BanDo == World.EventHangMa_MapID;
					if (flag19)
					{
						players4.GameMessage("ThýÒ thaìch aÒi " + this.HangMa_WAVE.ToString() + " thâìt baòi", 10, "Hêò Thôìng");
						players4.GameNotice(this.HangMa_WAVE, 5161, string.Concat(this.HangMa_WAVE), string.Concat(this.HangMa_WAVE));
						string.Concat(new object[] { "[", players4.Userid, "] ", players4.UserName, " Vượt Ải ", this.HangMa_WAVE, " thất bại" });
					}
				}
			}
			IL_807:;
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, string.Concat(new object[] { "Event HangMa Step2 Error：[", this.HangMa_WAVE, "]", ex }));
		}
	}

	// Token: 0x06000019 RID: 25 RVA: 0x0000BDFC File Offset: 0x00009FFC
	public void Time_WaitEnd_THC(object sender, ElapsedEventArgs e)
	{
		bool flag = World.jlMsg == 1;
		if (flag)
		{
			Form1.WriteLine(0, "HangMa_Time_Step2_End");
		}
		try
		{
			int num = (int)this.t_wait_end_THC.Subtract(DateTime.Now).TotalSeconds;
			bool flag2 = num < 0;
			if (flag2)
			{
				this.Time_Wait_End_HangMa.Enabled = false;
				this.Time_Wait_End_HangMa.Close();
				this.Time_Wait_End_HangMa.Dispose();
				this.Dispose();
				Form1.WriteLine(0, "ThatHuyenCung_End");
			}
		}
		catch (Exception ex)
		{
			int num2 = 1;
			string text = "Event ThatHuyenCung Step3 Error：";
			Exception ex2 = ex;
			Form1.WriteLine(num2, text + ((ex2 != null) ? ex2.ToString() : null));
		}
	}

	// Token: 0x0600001A RID: 26 RVA: 0x0000BEBC File Offset: 0x0000A0BC
	public void Dispose()
	{
		bool flag = World.jlMsg == 1;
		if (flag)
		{
			Form1.WriteLine(0, "EventClass-Dispose");
		}
		bool flag2 = this.Time_Wait_HangMa != null;
		if (flag2)
		{
			this.Time_Wait_HangMa.Enabled = false;
			this.Time_Wait_HangMa.Close();
			this.Time_Wait_HangMa.Dispose();
		}
		bool flag3 = this.Time_Start_HangMa != null;
		if (flag3)
		{
			this.Time_Start_HangMa.Enabled = false;
			this.Time_Start_HangMa.Close();
			this.Time_Start_HangMa.Dispose();
		}
		bool flag4 = this.Time_Wait_End_HangMa != null;
		if (flag4)
		{
			this.Time_Wait_End_HangMa.Enabled = false;
			this.Time_Wait_End_HangMa.Close();
			this.Time_Wait_End_HangMa.Dispose();
		}
		foreach (Players players in World.allConnectedChars.Values)
		{
			bool flag5 = players.NhanVatToaDo_BanDo == World.EventHangMa_MapID;
			if (flag5)
			{
				players.Mobile(484f, 1734f, 15f, 101, 0);
			}
		}
		this.BossHangMaID = 0;
		World.EventHangMaProcess = 0;
		World.EventHangMa = null;
		World.List_Player_PBHM.Clear();
		World.delAllBossInMap(World.EventHangMa_MapID);
	}

	// Token: 0x0400000A RID: 10
	private Timer Time_Wait_HangMa;

	// Token: 0x0400000B RID: 11
	private Timer Time_Start_HangMa;

	// Token: 0x0400000C RID: 12
	private Timer Time_Wait_End_HangMa;

	// Token: 0x0400000D RID: 13
	private DateTime t_wait_HangMa;

	// Token: 0x0400000E RID: 14
	private DateTime t_start_THC1;

	// Token: 0x0400000F RID: 15
	private DateTime t_wait_end_THC;

	// Token: 0x04000010 RID: 16
	private int HangMa_WAVE = 0;

	// Token: 0x04000011 RID: 17
	private int reset = 0;

	// Token: 0x04000012 RID: 18
	private int thaboss = 0;

	// Token: 0x04000013 RID: 19
	private int BossHangMaID = 0;
}
