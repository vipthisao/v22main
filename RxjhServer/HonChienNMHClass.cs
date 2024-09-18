using System;
using System.Timers;
using RxjhServer.DbClss;

namespace RxjhServer
{
	// Token: 0x0200006F RID: 111
	public class HonChienNMHClass : IDisposable
	{
		// Token: 0x0600069C RID: 1692 RVA: 0x0004D004 File Offset: 0x0004B204
		public HonChienNMHClass()
		{
			try
			{
				this.time_announce = DateTime.Now;
				this.announce = World.HonChien_TimeWait;
				World.List_PlayerHonChien.Clear();
				DBA.ExeSqlCommand(string.Format("DELETE TBL_TopHonChien_NMH", new object[0]));
				foreach (Players players in World.allConnectedChars.Values)
				{
					players.HeThongNhacNho("Hỗn Chiến Nam Minh Hiệu sẽ bất đầu sau [" + this.announce.ToString() + "] phút, bấm [!thamgiahonchien] để tham gia!!!", 7, "");
					players.HeThongNhacNho("Hỗn Chiến Nam Minh Hiệu sẽ bất đầu sau [" + this.announce.ToString() + "] phút, bấm [!thamgiahonchien] để tham gia!!!", 8, "");
					this.announce--;
				}
				this.time_wait = DateTime.Now.AddMinutes((double)World.HonChien_TimeWait);
				World.HonChien_Process = 1;
				this.TimeWaitHonChien = new Timer(1000.0);
				this.TimeWaitHonChien.Elapsed += this.HonChienEvent_TimeWait;
				this.TimeWaitHonChien.Enabled = true;
				this.TimeWaitHonChien.AutoReset = true;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "Thế lực chiến EventClass error：" + ((ex != null) ? ex.ToString() : null));
			}
		}

        // Token: 0x0600069D RID: 1693 RVA: 0x0004D1A4 File Offset: 0x0004B3A4
        //public void HonChienEvent_TimeWait(object sender, ElapsedEventArgs e)
        //{
        //	try
        //	{
        //		this.time_wait_int = (int)this.time_wait.Subtract(DateTime.Now).TotalMilliseconds;
        //		bool flag = DateTime.Now.Subtract(this.time_announce).TotalSeconds > 60.0 && this.announce > 0;
        //		if (flag)
        //		{
        //			foreach (Players players in World.allConnectedChars.Values)
        //			{
        //				players.HeThongNhacNho("Hỗn Chiến Nam Minh Hiệu sẽ bất đầu sau [" + this.announce.ToString() + "] phút, bấm [!thamgiahonchien] để tham gia!!!", 7, "");
        //				players.HeThongNhacNho("Hỗn Chiến Nam Minh Hiệu sẽ bất đầu sau [" + this.announce.ToString() + "] phút, bấm [!thamgiahonchien] để tham gia!!!", 8, "");
        //				this.announce--;
        //			}
        //			this.time_announce = DateTime.Now;
        //		}
        //		bool flag2 = this.time_wait_int <= 0;
        //		if (flag2)
        //		{
        //			this.TimeWaitHonChien.Enabled = false;
        //			this.TimeWaitHonChien.Close();
        //			this.TimeWaitHonChien.Dispose();
        //			this.time_start = DateTime.Now.AddMinutes((double)World.HonChien_TimePlay);
        //			World.HonChien_Process = 2;
        //			this.TimeStartHonChien = new Timer(1000.0);
        //			this.TimeStartHonChien.Elapsed += this.HonChienEvent_TimeStart;
        //			this.TimeStartHonChien.Enabled = true;
        //			this.TimeStartHonChien.AutoReset = true;
        //			foreach (HonChienTopClass honChienTopClass in World.List_PlayerHonChien.Values)
        //			{
        //				honChienTopClass.HonChienPlayer.MovingRandom_HonChienNMH();
        //				honChienTopClass.HonChien_Player_PkPoint = 0;
        //				honChienTopClass.HonChien_Player_SafePoint = 100;
        //				honChienTopClass.HonChienPlayer.CREATE_ID_TopHonChien();
        //			}
        //			this.time_announce = DateTime.Now;
        //		}
        //	}
        //	catch (Exception ex)
        //	{
        //		Form1.WriteLine(1, "WorldBossEvent_TimeWait error：" + ((ex != null) ? ex.ToString() : null));
        //	}
        //}
        public void HonChienEvent_TimeWait(object sender, ElapsedEventArgs e)
        {
            try
            {
                this.time_wait_int = (int)this.time_wait.Subtract(DateTime.Now).TotalMilliseconds;

                // Kiểm tra nếu đã qua 60 giây và giá trị announce > 0 trước khi giảm
                bool flag = DateTime.Now.Subtract(this.time_announce).TotalSeconds > 60.0 && this.announce > 0;
                if (flag)
                {
                    foreach (Players players in World.allConnectedChars.Values)
                    {
                        players.HeThongNhacNho("Hỗn Chiến Nam Minh Hiệu sẽ bắt đầu sau [" + this.announce.ToString() + "] phút, bấm [!thamgiahonchien] để tham gia!!!", 7, "");
                        players.HeThongNhacNho("Hỗn Chiến Nam Minh Hiệu sẽ bắt đầu sau [" + this.announce.ToString() + "] phút, bấm [!thamgiahonchien] để tham gia!!!", 8, "");
                    }

                    // Đảm bảo announce không giảm xuống giá trị âm
                    if (this.announce > 0)
                    {
                        this.announce--;
                    }

                    this.time_announce = DateTime.Now;
                }

                // Kiểm tra nếu thời gian chờ đã kết thúc
                bool flag2 = this.time_wait_int <= 0;
                if (flag2)
                {
                    this.TimeWaitHonChien.Enabled = false;
                    this.TimeWaitHonChien.Close();
                    this.TimeWaitHonChien.Dispose();

                    this.time_start = DateTime.Now.AddMinutes((double)World.HonChien_TimePlay);
                    World.HonChien_Process = 2;

                    this.TimeStartHonChien = new Timer(1000.0);
                    this.TimeStartHonChien.Elapsed += this.HonChienEvent_TimeStart;
                    this.TimeStartHonChien.Enabled = true;
                    this.TimeStartHonChien.AutoReset = true;

                    foreach (HonChienTopClass honChienTopClass in World.List_PlayerHonChien.Values)
                    {
                        honChienTopClass.HonChienPlayer.MovingRandom_HonChienNMH();
                        honChienTopClass.HonChien_Player_PkPoint = 0;
                        honChienTopClass.HonChien_Player_SafePoint = 100;
                        honChienTopClass.HonChienPlayer.CREATE_ID_TopHonChien();
                    }

                    this.time_announce = DateTime.Now;
                }
            }
            catch (Exception ex)
            {
                Form1.WriteLine(1, "WorldBossEvent_TimeWait error：" + (ex != null ? ex.ToString() : "Unknown error"));
            }
        }

        // Token: 0x0600069E RID: 1694 RVA: 0x0004D42C File Offset: 0x0004B62C
        public void HonChienEvent_TimeStart(object sender, ElapsedEventArgs e)
		{
			try
			{
				this.time_start_int = (int)this.time_start.Subtract(DateTime.Now).TotalMilliseconds;
				bool flag = this.time_start_int <= 0;
				if (flag)
				{
					foreach (Players players in World.allConnectedChars.Values)
					{
						bool flag2 = players.NhanVatToaDo_BanDo == World.HonChien_BanDoID;
						if (flag2)
						{
							players.HeThongNhacNho("Hỗn Chiến Nam Minh Hiệu kết thúc, Trở về Huyền Bột 1 phút!!!", 7, "");
							players.HeThongNhacNho("Hỗn Chiến Nam Minh Hiệu kết thúc, Trở về Huyền Bột 1 phút!!!!!!", 8, "");
						}
					}
					foreach (HonChienTopClass honChienTopClass in World.List_PlayerHonChien.Values)
					{
						int num = HonChienTopClass.Set_Total_DiemSo(honChienTopClass.HonChien_Player_PkPoint, honChienTopClass.HonChien_Player_SafePoint);
						honChienTopClass.Total_DiemSo = num;
						honChienTopClass.HonChienPlayer.UPDATE_ID_TopHonChien(honChienTopClass.HonChien_Player_PkPoint, honChienTopClass.HonChien_Player_SafePoint, num);
					}
					this.TimeStartHonChien.Enabled = false;
					this.TimeStartHonChien.Close();
					this.TimeStartHonChien.Dispose();
					this.time_end = DateTime.Now.AddMinutes((double)World.HonChien_TimeEnd);
					World.HonChien_Process = 3;
					this.TimeEndHonChien = new Timer(30000.0);
					this.TimeEndHonChien.Elapsed += this.HonChienEvent_TimeEnd;
					this.TimeEndHonChien.Enabled = true;
					this.TimeEndHonChien.AutoReset = true;
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "WorldBossEvent_TimeWait error：" + ((ex != null) ? ex.ToString() : null));
			}
		}

		// Token: 0x0600069F RID: 1695 RVA: 0x0004D64C File Offset: 0x0004B84C
		public void HonChienEvent_TimeEnd(object sender, ElapsedEventArgs e)
		{
			this.time_end_int = (int)this.time_end.Subtract(DateTime.Now).TotalMilliseconds;
			bool flag = this.TraoQuaHonChien == 0;
			if (flag)
			{
				this.TraoQuaHonChien = 1;
				World.HonChien_NMH_TraoThuong();
			}
			bool flag2 = this.time_end_int <= 0;
			if (flag2)
			{
				this.TimeEndHonChien.Enabled = false;
				this.TimeEndHonChien.Close();
				this.TimeEndHonChien.Dispose();
				this.Dispose();
			}
		}

		// Token: 0x060006A0 RID: 1696 RVA: 0x0004D6D4 File Offset: 0x0004B8D4
		public void Dispose()
		{
			try
			{
				Form1.WriteLine(2, "Hỗn Chiến Kết Thúc!!!!");
				foreach (Players players in World.allConnectedChars.Values)
				{
					bool flag = World.HonChien_PhatQua_TrucTiep == 0;
					if (flag)
					{
						players.HeThongNhacNho("Lập danh sách phần thưởng thành công, gõ lệnh [] để nhận quà!!!", 7, "");
					}
					bool flag2 = players.NhanVatToaDo_BanDo == World.HonChien_BanDoID;
					if (flag2)
					{
						players.Mobile(420f, 1550f, 15f, 101, 0);
					}
				}
				World.HonChien_Process = 0;
				bool flag3 = this.TimeWaitHonChien != null;
				if (flag3)
				{
					this.TimeWaitHonChien.Enabled = false;
					this.TimeWaitHonChien.Close();
					this.TimeWaitHonChien.Dispose();
					this.TimeWaitHonChien = null;
				}
				bool flag4 = this.TimeStartHonChien != null;
				if (flag4)
				{
					this.TimeStartHonChien.Enabled = false;
					this.TimeStartHonChien.Close();
					this.TimeStartHonChien.Dispose();
					this.TimeStartHonChien = null;
				}
				bool flag5 = this.TimeEndHonChien != null;
				if (flag5)
				{
					this.TimeEndHonChien.Enabled = false;
					this.TimeEndHonChien.Close();
					this.TimeEndHonChien.Dispose();
					this.TimeEndHonChien = null;
				}
				bool flag6 = World.HonChienEvent != null;
				if (flag6)
				{
					World.HonChienEvent = null;
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "Hỗn Chiến Nam Minh Hiệu Dispose() error：" + ((ex != null) ? ex.ToString() : null));
			}
		}

		// Token: 0x04000498 RID: 1176
		private Timer TimeWaitHonChien;

		// Token: 0x04000499 RID: 1177
		private Timer TimeStartHonChien;

		// Token: 0x0400049A RID: 1178
		private Timer TimeEndHonChien;

		// Token: 0x0400049B RID: 1179
		private DateTime time_wait;

		// Token: 0x0400049C RID: 1180
		private DateTime time_start;

		// Token: 0x0400049D RID: 1181
		private DateTime time_end;

		// Token: 0x0400049E RID: 1182
		private DateTime time_announce;

		// Token: 0x0400049F RID: 1183
		private int time_wait_int;

		// Token: 0x040004A0 RID: 1184
		private int time_start_int;

		// Token: 0x040004A1 RID: 1185
		private int time_end_int;

		// Token: 0x040004A2 RID: 1186
		private int announce;

		// Token: 0x040004A3 RID: 1187
		private int TraoQuaHonChien = 0;
	}
}
