using System;
using System.Linq;
using System.Timers;
using RxjhServer.DbClss;

namespace RxjhServer
{
	// Token: 0x020000E6 RID: 230
	public class WorldBossClass : IDisposable
	{
		// Token: 0x06001471 RID: 5233 RVA: 0x001E61FC File Offset: 0x001E43FC
		public WorldBossClass()
		{
			try
			{
				this.time_announce = DateTime.Now;
				this.announce = World.WorldBoss_TimeWait;
				World.WorldBoss_LastHitName = "";
				World.WorldBoss_BossStatus = 0;
				World.List_WorldBossTop.Clear();
				DBA.ExeSqlCommand(string.Format("DELETE WorldBossTop", new object[0]));
				this.TraoQuaWorldBoss = 0;
				foreach (Players players in World.allConnectedChars.Values)
				{
					players.HeThongNhacNho("Boss Thế Giới sẽ xuất hiện sau [" + this.announce.ToString() + "] phút, bấm [!thamgiabosstg] để tham gia!!!", 7, "");
					players.HeThongNhacNho("Boss Thế Giới sẽ xuất hiện sau [" + this.announce.ToString() + "] phút, bấm [!thamgiabosstg] để tham gia!!!", 8, "");
					this.announce--;
				}
				this.time_wait = DateTime.Now.AddMinutes((double)World.WorldBoss_TimeWait);
				World.WorldBoss_Process = 1;
				this.TimeWaitWorldBoss = new Timer(1000.0);
				this.TimeWaitWorldBoss.Elapsed += this.WorldBossEvent_TimeWait;
				this.TimeWaitWorldBoss.Enabled = true;
				this.TimeWaitWorldBoss.AutoReset = true;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "Thế lực chiến EventClass error：" + ((ex != null) ? ex.ToString() : null));
			}
		}

		// Token: 0x06001472 RID: 5234 RVA: 0x001E63AC File Offset: 0x001E45AC
		public void WorldBossEvent_TimeWait(object sender, ElapsedEventArgs e)
		{
			try
			{
				this.time_wait_int = (int)this.time_wait.Subtract(DateTime.Now).TotalMilliseconds;
				bool flag = DateTime.Now.Subtract(this.time_announce).TotalSeconds > 60.0 && this.announce > 0;
				if (flag)
				{
					foreach (Players players in World.allConnectedChars.Values)
					{
						players.HeThongNhacNho("Boss Thế Giới sẽ xuất hiện sau [" + this.announce.ToString() + "] phút, nhanh chóng tham gia!!!", 7, "");
						players.HeThongNhacNho("Boss Thế Giới sẽ xuất hiện sau [" + this.announce.ToString() + "] phút, nhanh chóng tham gia!!!", 8, "");
						this.announce--;
					}
					this.time_announce = DateTime.Now;
				}
				bool flag2 = this.time_wait_int <= 0;
				if (flag2)
				{
					this.TimeWaitWorldBoss.Enabled = false;
					this.TimeWaitWorldBoss.Close();
					this.TimeWaitWorldBoss.Dispose();
					this.time_start = DateTime.Now.AddMinutes((double)World.WorldBoss_TimePlay);
					World.WorldBoss_Process = 2;
					this.TimeStartWorldBoss = new Timer(1000.0);
					this.TimeStartWorldBoss.Elapsed += this.WorldBossEvent_TimeStart;
					this.TimeStartWorldBoss.Enabled = true;
					this.TimeStartWorldBoss.AutoReset = true;
					foreach (Players players2 in World.allConnectedChars.Values)
					{
						bool flag3 = players2.NhanVatToaDo_BanDo == World.WorldBoss_MapID;
						if (flag3)
						{
							players2.HeThongNhacNho("Boss Thế Giới đã xuất hiện hãy nhanh chóng tiêu diệt!!!", 7, "");
							players2.HeThongNhacNho("Boss Thế Giới đã xuất hiện hãy nhanh chóng tiêu diệt!!!", 8, "");
							players2.Packet_Countdown(World.WorldBoss_TimePlay * 60);
						}
					}
					World.AddNpc(World.WorldBoss_BossID, 0f, 0f, World.WorldBoss_MapID, "", 0f, 0f, 0);
					World.WorldBoss_BossStatus = 1;
					this.time_announce = DateTime.Now;
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "WorldBossEvent_TimeWait error：" + ((ex != null) ? ex.ToString() : null));
			}
		}

		// Token: 0x06001473 RID: 5235 RVA: 0x001E6684 File Offset: 0x001E4884
		public void WorldBossEvent_TimeStart(object sender, ElapsedEventArgs e)
		{
			try
			{
				this.time_start_int = (int)this.time_start.Subtract(DateTime.Now).TotalMilliseconds;
				bool flag = DateTime.Now.Subtract(this.time_announce).TotalSeconds >= 30.0;
				if (flag)
				{
					this.time_announce = DateTime.Now;
					IOrderedEnumerable<WorldBossTopClass> orderedEnumerable = World.List_WorldBossTop.Values.OrderByDescending((WorldBossTopClass p) => p.TongSatThuong);
					foreach (Players players in World.allConnectedChars.Values)
					{
						int num = 0;
						long num2 = 0L;
						bool flag2 = players.NhanVatToaDo_BanDo == World.WorldBoss_MapID;
						if (flag2)
						{
							int num3 = 0;
							foreach (WorldBossTopClass worldBossTopClass in orderedEnumerable)
							{
								num3++;
								bool flag3 = num3 <= 5;
								if (flag3)
								{
									players.HeThongNhacNho(string.Concat(new object[] { "[TOP ", num3, "]-[", worldBossTopClass.UserName, "] Sát thương [", worldBossTopClass.TongSatThuong, "]" }), 4, "");
								}
								bool flag4 = worldBossTopClass.UserName == players.UserName;
								if (flag4)
								{
									num = num3;
									num2 = (long)worldBossTopClass.TongSatThuong;
								}
							}
						}
						players.HeThongNhacNho(string.Concat(new object[] { "Hạng của bạn [", num, "] với sát thương [", num2, "]" }), 4, "");
					}
					World.CapNhatDuLieu_WorldBossTop_VaoDatabase();
				}
				bool flag5 = this.time_start_int <= 0;
				if (flag5)
				{
					foreach (Players players2 in World.allConnectedChars.Values)
					{
						bool flag6 = players2.NhanVatToaDo_BanDo == World.WorldBoss_MapID;
						if (flag6)
						{
							players2.HeThongNhacNho("Boss Thế Giới vẫn chưa bị tiêu diệt, Hoạt động kết thúc sau 1 phút!!!", 7, "");
							players2.HeThongNhacNho("Boss Thế Giới vẫn chưa bị tiêu diệt, Hoạt động kết thúc sau 1 phút!!!", 8, "");
						}
					}
					this.TimeStartWorldBoss.Enabled = false;
					this.TimeStartWorldBoss.Close();
					this.TimeStartWorldBoss.Dispose();
					this.time_end = DateTime.Now.AddMinutes((double)World.WorldBoss_TimeEnd);
					World.WorldBoss_Process = 3;
					this.TimeEndWorldBoss = new Timer(1000.0);
					this.TimeEndWorldBoss.Elapsed += this.WorldBossEvent_TimeEnd;
					this.TimeEndWorldBoss.Enabled = true;
					this.TimeEndWorldBoss.AutoReset = true;
					World.CapNhatDuLieu_WorldBossTop_VaoDatabase();
				}
				else
				{
					bool flag7 = World.WorldBoss_LastHitName != "" && World.WorldBoss_BossStatus == -1;
					if (flag7)
					{
						foreach (Players players3 in World.allConnectedChars.Values)
						{
							bool flag8 = players3.NhanVatToaDo_BanDo == World.WorldBoss_MapID;
							if (flag8)
							{
								players3.HeThongNhacNho(string.Concat(new object[]
								{
									"Boss Thế Giới đã bị tiêu diệt bởi [",
									World.WorldBoss_LastHitName,
									"] Hoạt động sẽ kết thúc sau ",
									World.WorldBoss_TimeEnd,
									" phút!!!"
								}), 7, "");
								players3.HeThongNhacNho(string.Concat(new object[]
								{
									"Boss Thế Giới đã bị tiêu diệt bởi [",
									World.WorldBoss_LastHitName,
									"] Hoạt động sẽ kết thúc sau ",
									World.WorldBoss_TimeEnd,
									" phút!!!"
								}), 8, "");
							}
						}
						this.TimeStartWorldBoss.Enabled = false;
						this.TimeStartWorldBoss.Close();
						this.TimeStartWorldBoss.Dispose();
						this.time_end = DateTime.Now.AddMinutes((double)World.WorldBoss_TimeEnd);
						World.WorldBoss_Process = 3;
						this.TimeEndWorldBoss = new Timer(1000.0);
						this.TimeEndWorldBoss.Elapsed += this.WorldBossEvent_TimeEnd;
						this.TimeEndWorldBoss.Enabled = true;
						this.TimeEndWorldBoss.AutoReset = true;
						World.CapNhatDuLieu_WorldBossTop_VaoDatabase();
					}
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "WorldBossEvent_TimeWait error：" + ((ex != null) ? ex.ToString() : null));
			}
		}

		// Token: 0x06001474 RID: 5236 RVA: 0x001E6BF4 File Offset: 0x001E4DF4
		public void WorldBossEvent_TimeEnd(object sender, ElapsedEventArgs e)
		{
			this.time_end_int = (int)this.time_end.Subtract(DateTime.Now).TotalMilliseconds;
			bool flag = this.TraoQuaWorldBoss == 0;
			if (flag)
			{
				World.WorldBoss_TraoThuong();
				bool flag2 = World.WorldBoss_LastHitName != "";
				if (flag2)
				{
					Players players = World.KiemTra_Ten_NguoiChoi(World.WorldBoss_LastHitName);
					int num = players.Find_Package_Empty(players);
					bool flag3 = num != -1;
					if (flag3)
					{
						players.AddItemOptions(World.WorldBoss_PhanThuong_LastHitPID, num, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);
						players.HeThongNhacNho("Chúc Mừng bạn đã nhận được phần quà đặc biệt do dứt điểm được Boss!!!", 4, "");
					}
					else
					{
						players.HeThongNhacNho("Không còn chỗ trống!!! không thể nhận phần thưởng", 7, "");
					}
				}
				this.TraoQuaWorldBoss = 1;
			}
			bool flag4 = this.time_end_int <= 0;
			if (flag4)
			{
				this.TimeEndWorldBoss.Enabled = false;
				this.TimeEndWorldBoss.Close();
				this.TimeEndWorldBoss.Dispose();
				this.Dispose();
			}
		}

		// Token: 0x06001475 RID: 5237 RVA: 0x001E6CFC File Offset: 0x001E4EFC
		public void Dispose()
		{
			try
			{
				Form1.WriteLine(2, "Boss Thế Giới Kết Thúc!!!!");
				foreach (Players players in World.allConnectedChars.Values)
				{
					bool flag = players.NhanVatToaDo_BanDo == World.WorldBoss_MapID;
					if (flag)
					{
						players.Mobile(420f, 1550f, 15f, 101, 0);
					}
				}
				World.WorldBoss_Process = 0;
				bool flag2 = this.TimeWaitWorldBoss != null;
				if (flag2)
				{
					this.TimeWaitWorldBoss.Enabled = false;
					this.TimeWaitWorldBoss.Close();
					this.TimeWaitWorldBoss.Dispose();
					this.TimeWaitWorldBoss = null;
				}
				bool flag3 = this.TimeStartWorldBoss != null;
				if (flag3)
				{
					this.TimeStartWorldBoss.Enabled = false;
					this.TimeStartWorldBoss.Close();
					this.TimeStartWorldBoss.Dispose();
					this.TimeStartWorldBoss = null;
				}
				bool flag4 = this.TimeEndWorldBoss != null;
				if (flag4)
				{
					this.TimeEndWorldBoss.Enabled = false;
					this.TimeEndWorldBoss.Close();
					this.TimeEndWorldBoss.Dispose();
					this.TimeEndWorldBoss = null;
				}
				bool flag5 = World.WorldBossEvent != null;
				if (flag5)
				{
					World.WorldBossEvent = null;
				}
				World.delNpc(World.WorldBoss_MapID, World.WorldBoss_BossID);
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "Thế lực chiến Dispose() error：" + ((ex != null) ? ex.ToString() : null));
			}
		}

		// Token: 0x04001091 RID: 4241
		private Timer TimeWaitWorldBoss;

		// Token: 0x04001092 RID: 4242
		private Timer TimeStartWorldBoss;

		// Token: 0x04001093 RID: 4243
		private Timer TimeEndWorldBoss;

		// Token: 0x04001094 RID: 4244
		private DateTime time_wait;

		// Token: 0x04001095 RID: 4245
		private DateTime time_start;

		// Token: 0x04001096 RID: 4246
		private DateTime time_end;

		// Token: 0x04001097 RID: 4247
		private DateTime time_announce;

		// Token: 0x04001098 RID: 4248
		private int time_wait_int;

		// Token: 0x04001099 RID: 4249
		private int time_start_int;

		// Token: 0x0400109A RID: 4250
		private int time_end_int;

		// Token: 0x0400109B RID: 4251
		private int announce;

		// Token: 0x0400109C RID: 4252
		private int TraoQuaWorldBoss;
	}
}
