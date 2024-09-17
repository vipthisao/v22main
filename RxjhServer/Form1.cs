using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text;
using System.Threading;
using System.Timers;
using System.Windows.Forms;
using LuaInterface;
using MoonSharp.Interpreter;
using RxjhServer.bbg;
using RxjhServer.DbClss;
using RxjhServer.HelperTools;
using RxjhServer.Network;
using RxjhTool;


namespace RxjhServer
{
	// Token: 0x02000057 RID: 87
	public partial class Form1 : Form
	{
		// Token: 0x060004AC RID: 1196 RVA: 0x000037C6 File Offset: 0x000019C6
		public Form1()
		{
			this.InitializeComponent();
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x00028D60 File Offset: 0x00026F60
		[STAThread]
		private static void Main()
		{
			try
			{
				Application.Run(new Form1());
			}
			catch (Exception ex)
			{
				MessageBox.Show("Main Error: " + ((ex != null) ? ex.ToString() : null));
			}
		}

		// Token: 0x060004AE RID: 1198 RVA: 0x00028DB0 File Offset: 0x00026FB0
		private void Form1_Load(object sender, EventArgs e)
		{
			try
			{
				Form1.timerThread = new Thread(new ThreadStart(new Timer1.TimerThread().TimerMain));
				Form1.timerThread.Name = "Timer  Thread";
				Form1.timerThread.Start();
				Form1.world = new World();
				Form1.world.SetConfig();
				Form1.world.SetConfig3();
				Form1.world.SetConfig2();
				World.Set_UpgradeItem_Config();
				string macaddress = HardwareInfo.GetMACAddress();
				string hddserialNo = HardwareInfo.GetHDDSerialNo();
				string text = macaddress + hddserialNo;
				text = Encryption_Key.GetMd5Hash(text);
				bool flag = World.KiemTraSoLieu_DatabaseConfig();
				bool flag2 = flag;
				if (flag2)
				{
					Form1.world.SetMonSter();
					Form1.world.SetDrop();
					Form1.world.Set_GSDrop();
					Form1.world.SetBossDrop();
					Form1.world.SetOpen();
					Form1.world.SetBbgItem();
					World.SetShopVoHoang();
					World.SetShopVoHuan();
					Form1.world.setShopWorldBoss();
					Form1.world.SetGiftShopItem();
					Form1.world.SetLever();
					Form1.world.SetWxLever();
					Form1.world.SetKONGFU();
					Form1.world.SetItme();
					Form1.world.SetShop();
					Form1.world.SetMover();
					Form1.world.SetThongBao();
					Form1.world.SetDangCapBanThuong();
					Form1.world.SetVatPhamTraoDoi();
					Form1.world.SetMobile();
					Form1.world.SetCheDuocVatPham();
					Form1.world.SetKhuAnToan();
					Form1.world.SetKill();
					Form1.world.SetJianc();
					Form1.world.SetThangThienKhiCong();
					Form1.world.SetCheTaoVatPham();
					Form1.world.SetScript();
					Form1.world.SetNhiemVuSoLieuMoi();
					Form1.world.SetQG();
					Form1.world.SetDaThuocTinh();
					Form1.world.VinhDuBangPhaiXepHang();
					World.UpdateAllRankingData();
					Form1.world.VinhDuBangPhaiXepHang();
					World.SetOpenChestClass();
					World.SetPillClass();
					World.SetHatchItem();
					Form1.world.SetNpc();
					World.SetItem_CoolDown();
					World.SetQigongOption();
					World.SetRebornClass();
					World.SetItemOptionClass();
					World.SetGuildLevel();
					World.SetBuffGuildLevelClass();
					World.Set_UpgradeQualityJewelry();
					World.Set_ForceWarRewards();
					World.Set_MagicQigong();
					World.Set_GiftCodeRewards();
					World.SetSpinClass();
					World.SetRandomOptionOrb();
					World.SetCheckInClass();
					World.SetShopEvent();
					World.SetShopHoangKim();
					World.SetBuffTanThu();
					World.SetUpgradeItem();
					World.SetPBhangMaSetting();
					World.SetAscQigongOption();
					World.SetDropOptions();
					World.SetSummonBoss();
					World.SetItemGroup();
					World.SetVipMember();
					World.SetTrangBiBonus();
					World.SetRandomOptionItem();
					World.setBonusItemByUpgrade();
					World.Set_RewardEventSetting();
					World.Set_HonChienReward();
					World.Set_ThietLapHinhPhatDiemToiAc();
					World.SetNhiemVuDaTauSetting();
					World.SetAuctionSettings();
					World.SetGuildSupportSettings();
					World.SetPHTDSettingRound();
					World.SetRandomPosition();
					World.SetShopBangHoi();
					World.Set_TMDCRewards();
					World.SetThietLapBiTich();
					World.SetToHopBiTich();
					World.SetThietLapBiTich_KyNangDB();
					World.setUpgradeStoneClass();
					World.conn = new Connect();
					World.conn.Sestup();
					this.l = new RxjhServer.Network.Listener((ushort)World.GameServerPort);
					new AuthServer(World.BachBaoCacServerIP, World.BaibaogeServerPort);
					try
					{
						Form1.WriteLine(1, " World.ServerName : " + World.ServerName);
						string @string = Encoding.GetEncoding(1252).GetString(Converter._StringToByteArray(World.ServerName));
						World.ServerName = @string;
					}
					catch
					{
						World.ServerName = ((Config.IniReadValue("GameServer", "ServerName").Trim().Length == 0) ? World.ServerName : Config.IniReadValue("GameServer", "ServerName").Trim());
					}
					this.Text = string.Concat(new string[]
					{
						this.Text,
						" - Kênh ",
						World.ServerID.ToString() ?? ""
					});
					this.thThreadRead = new Thread(new ThreadStart(this.FlushAll));
					this.thThreadRead.Name = "FlushAll";
					this.thThreadRead.Priority = ThreadPriority.Lowest;
					this.thThreadRead.Start();
					World.GameServerPort1 = World.GameServerPort;
					new WGServer("127.0.0.1", World.ForwarderGatewayServicePort).Start();
					World.ycServerConnect = new AtServerConnect();
					World.ycServerConnect.Sestup();
					Timer1.DelayCall(TimeSpan.FromMilliseconds(180000.0), TimeSpan.FromMilliseconds(180000.0), new TimerCallback(this.TuDong_ThongBaoEvent));
					Timer1.DelayCall(TimeSpan.FromMilliseconds(360000.0), TimeSpan.FromMilliseconds(360000.0), new TimerCallback(this.AutomaticUpdateHonor));
					this.SuTuHong = new global::System.Timers.Timer(21000.0);
					this.SuTuHong.Elapsed += this.SuTuHongEvent;
					this.SuTuHong.AutoReset = true;
					this.SuTuHong.Enabled = true;
					this.AutoConnect = new global::System.Timers.Timer((double)(World.AutomaticConnectionTime * 1000));
					this.AutoConnect.Elapsed += this.AutoConnectEvent;
					this.AutoConnect.AutoReset = true;
					this.AutoConnect.Enabled = true;
					Form1.Thread1();
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "Form1_Load Error: " + ex.Message);
			}
		}

		// Token: 0x060004AF RID: 1199 RVA: 0x00029364 File Offset: 0x00027564
		public void AutomaticUpdateHonor()
		{
			bool flag = World.jlMsg == 1;
			bool flag2 = flag;
			if (flag2)
			{
				Form1.WriteLine(0, "Làm mới sự kiện xếp hạng danh dự");
			}
			World.UpdateAllRankingData();
			Form1.world.VinhDuBangPhaiXepHang();
			Form1.WriteLine(2, "Làm mới dữ liệu xếp hạng danh dự đã hoàn thành");
		}

		// Token: 0x060004B0 RID: 1200 RVA: 0x000293AC File Offset: 0x000275AC
		private void AutoConnectEvent(object sender, ElapsedEventArgs e)
		{
			this.AutoConnect.Interval = (double)(World.AutomaticConnectionTime * 1000);
			bool flag = !World.MainSocket;
			bool flag2 = flag;
			if (flag2)
			{
				this.menuItem2.Text = "Dừng dịch vụ chính";
				bool flag3 = this.l != null;
				bool flag4 = flag3;
				if (flag4)
				{
					this.l.Stop();
					this.l = null;
				}
				int num = new Random().Next(10, 200);
				this.l = new RxjhServer.Network.Listener((ushort)(World.GameServerPort + num));
				World.PortReplacementNotice();
			}
		}

		// Token: 0x060004B1 RID: 1201 RVA: 0x00029444 File Offset: 0x00027644
		private void menuItem32_Click(object sender, EventArgs e)
		{
			bool flag = World.conn != null;
			bool flag2 = flag;
			if (flag2)
			{
				World.conn.Dispose();
				World.conn = null;
			}
			World.conn = new Connect();
			World.conn.Sestup();
		}

		// Token: 0x060004B2 RID: 1202 RVA: 0x00029488 File Offset: 0x00027688
		private void menuItem2_Click(object sender, EventArgs e)
		{
			bool flag = this.l != null;
			bool flag2 = flag;
			if (flag2)
			{
				this.menuItem2.Text = "Bắt đầu dịch vụ chính";
				this.l.Stop();
				this.l = null;
			}
			else
			{
				this.menuItem2.Text = "Dừng dịch vụ chính";
				int num = new Random().Next(10, 200);
				World.GameServerPort1 = World.GameServerPort + num;
				this.l = new RxjhServer.Network.Listener((ushort)World.GameServerPort1);
				World.PortReplacementNotice();
			}
		}

		// Token: 0x060004B3 RID: 1203 RVA: 0x00029518 File Offset: 0x00027718
		private void menuItem3_Click(object sender, EventArgs e)
		{
			World.conn.Dispose();
			List<Players> list = new List<Players>();
			foreach (Players players in World.allConnectedChars.Values)
			{
				list.Add(players);
			}
			foreach (Players players2 in list)
			{
				try
				{
					bool flag = players2.Client != null;
					bool flag2 = flag;
					if (flag2)
					{
						players2.Client.Dispose();
					}
				}
				catch (Exception ex)
				{
					Form1.WriteLine(1, "SaveCharacterData Error: " + ex.Message);
				}
			}
			list.Clear();
		}

		// Token: 0x060004B4 RID: 1204 RVA: 0x000037FD File Offset: 0x000019FD
		private void SuTuHongEvent(object sender, ElapsedEventArgs e)
		{
			World.ProcessLionRoarQueue();
		}

		// Token: 0x060004B5 RID: 1205 RVA: 0x00029614 File Offset: 0x00027814
		//private static void Thread1()
		//{
		//	try
		//	{
		//		// Lấy Closure từ bảng Globals thay vì sử dụng GetFunction
		//		Closure function = World.ScriptClass.pLuaVM.Globals.Get("OpenItmeTrigGer").Function;
		//		bool flag = function != null;
		//		if (flag)
		//		{
		//			object[] array = new object[] { 0, 100, 0, 1 };
		//			function.Call(array);
		//		}
		//	}
		//	catch (Exception ex)
		//	{
		//		Console.WriteLine(ex);
		//	}
		//}
		private static void Thread1()
		{
			try
			{
				LuaFunction function = World.ScriptClass.pLuaVM.GetFunction("OpenItmeTrigGer");
				bool flag = function != null;
				bool flag2 = flag;
				if (flag2)
				{
					object[] array = new object[] { 0, 100, 0, 1 };
					function.Call(array);
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine(ex);
			}
		}

		// Token: 0x060004B6 RID: 1206 RVA: 0x0002969C File Offset: 0x0002789C
		private void Form1_FormClosing(object sender, FormClosingEventArgs e)
		{
			try
			{
				bool flag = World.SqlPool.Count > 0;
				bool flag2 = flag;
				if (flag2)
				{
					bool flag3 = MessageBox.Show("Hàng đợi dữ liệu chưa hoàn thành  " + World.SqlPool.Count.ToString(), "Hàng đợi dữ liệu chưa hoàn thành", MessageBoxButtons.OKCancel, MessageBoxIcon.Asterisk) == DialogResult.OK;
					bool flag4 = flag3;
					if (flag4)
					{
						this.runn = true;
						Form1.timerThread.Abort();
						this.thThreadRead.Abort();
						bool flag5 = this.l != null;
						bool flag6 = flag5;
						if (flag6)
						{
							this.l.Dispose();
							this.l = null;
						}
					}
					else
					{
						e.Cancel = true;
					}
				}
				else
				{
					bool flag7 = World.allConnectedChars.Count > 0;
					bool flag8 = flag7;
					if (flag8)
					{
						bool flag9 = MessageBox.Show("Có những người trực tuyến  " + World.allConnectedChars.Count.ToString(), "Có nhân vật trực tuyến", MessageBoxButtons.OKCancel, MessageBoxIcon.Asterisk) == DialogResult.OK;
						bool flag10 = flag9;
						if (flag10)
						{
							this.runn = true;
							Form1.timerThread.Abort();
							this.thThreadRead.Abort();
							bool flag11 = this.l != null;
							bool flag12 = flag11;
							if (flag12)
							{
								this.l.Dispose();
								this.l = null;
							}
						}
						else
						{
							e.Cancel = true;
						}
					}
					else
					{
						this.runn = true;
						Form1.timerThread.Abort();
						this.thThreadRead.Abort();
						ClassDllImport.FreeLib();
						bool flag13 = this.l != null;
						bool flag14 = flag13;
						if (flag14)
						{
							this.l.Dispose();
							this.l = null;
						}
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x060004B7 RID: 1207 RVA: 0x0002986C File Offset: 0x00027A6C
		private void FlushAll()
		{
			try
			{
				while (!this.runn)
				{
					bool flag = World.AutomaticallyOpenTheConnection && World.list.Count - World.allConnectedChars.Count > World.SoLuongKetNoi_ToiDaChoPhep;
					bool flag2 = flag;
					if (flag2)
					{
						bool flag3 = this.l != null;
						bool flag4 = flag3;
						if (flag4)
						{
							this.l.Stop();
							this.l = null;
						}
						Random random = new Random();
						World.GameServerPort1 = World.GameServerPort + random.Next(10, 200);
						this.l = new RxjhServer.Network.Listener((ushort)World.GameServerPort1);
						World.PortReplacementNotice();
					}
					Timer1.Slice();
					Thread.Sleep(1);
					World.ProcessSqlQueue();
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "FlushAll  错误" + ex.Message);
				bool flag5 = !this.runn;
				bool flag6 = flag5;
				if (flag6)
				{
					this.thThreadRead = new Thread(new ThreadStart(this.FlushAll));
					this.thThreadRead.Name = "FlushAll";
					this.thThreadRead.Start();
				}
			}
		}

		// Token: 0x060004B8 RID: 1208 RVA: 0x000299AC File Offset: 0x00027BAC
		public void TuDong_ThongBaoEvent()
		{
			this.ReviewUserLogin();
			bool flag = World.ThongBao.Count > 0;
			bool flag2 = flag;
			if (flag2)
			{
				X_Thong_Cao_Loai x_Thong_Cao_Loai = World.ThongBao[this.TuDongThongBaoID];
				this.ThongBaoGuiDi(x_Thong_Cao_Loai.msg, x_Thong_Cao_Loai.type);
				this.TuDongThongBaoID++;
				bool flag3 = this.TuDongThongBaoID >= World.ThongBao.Count;
				bool flag4 = flag3;
				if (flag4)
				{
					this.TuDongThongBaoID = 0;
				}
			}
			bool flag5 = World.AutomaticArchive == 1;
			bool flag6 = flag5;
			if (flag6)
			{
				this.menuItem17.PerformClick();
			}
			try
			{
				bool flag7 = World.allConnectedChars.Count > World.list.Count;
				bool flag8 = flag7;
				if (flag8)
				{
					Queue queue = Queue.Synchronized(new Queue());
					foreach (Players players in World.allConnectedChars.Values)
					{
						queue.Enqueue(players);
					}
					while (queue.Count > 0)
					{
						Players players2 = (Players)queue.Dequeue();
						NetState netState;
						bool flag9 = !World.list.TryGetValue(players2.CharacterFullServerID, out netState);
						bool flag10 = flag9;
						if (flag10)
						{
							World.allConnectedChars.Remove(players2.CharacterFullServerID);
						}
					}
					bool flag11 = World.allConnectedChars.Count > World.list.Count;
					bool flag12 = flag11;
					if (flag12)
					{
						World.conn.Dispose();
						this.menuItem3.PerformClick();
						World.AutomaticArchive = 0;
					}
				}
				bool flag13 = World.PhaiChangMoRa_CuuTuyenBanDo == 1.0;
				bool flag14 = flag13;
				if (flag14)
				{
					foreach (Players players3 in World.allConnectedChars.Values)
					{
						bool flag15 = players3.NhanVatToaDo_BanDo >= 23001 && players3.NhanVatToaDo_BanDo <= 24000;
						bool flag16 = flag15;
						if (flag16)
						{
							byte[] array = Converter.hexStringToByte("AA5516002C01121708000000000000000000000000000000558D55AA");
							Buffer.BlockCopy(BitConverter.GetBytes(World.VuongLong_GoldCoin), 0, array, 10, 8);
							bool flag17 = players3.Client != null;
							bool flag18 = flag17;
							if (flag18)
							{
								players3.Client.Send(array, array.Length);
							}
						}
					}
				}
				bool flag19 = World.ItemRecord == 1;
				bool flag20 = flag19;
				if (flag20)
				{
					DBA.ExeSqlCommand("DELETE  FROM  ItemRecord  WHERE            DateDiff(dd,ThoiGian,getdate())>" + World.RecordKeepingDays.ToString());
				}
				bool flag21 = World.LoginRecord == 1;
				bool flag22 = flag21;
				if (flag22)
				{
					DBA.ExeSqlCommand("DELETE  FROM  LoginRecord  WHERE            DateDiff(dd,ThoiGian,getdate())>" + World.RecordKeepingDays.ToString());
				}
				World.MaximumOnline = int.Parse(Config.IniReadValue("GameServer", "MaximumOnline").Trim());
				World.conn.Transmit(string.Concat(new object[]
				{
					"更新服务器配置|",
					World.ServerID,
					"|",
					World.MaximumOnline
				}));
				World.week = (int)DateTime.Now.DayOfWeek;
			}
			catch
			{
			}
		}

		// Token: 0x060004B9 RID: 1209 RVA: 0x00029D50 File Offset: 0x00027F50
		private void ThongBaoGuiDi(string txt, int type)
		{
			try
			{
				foreach (Players players in World.allConnectedChars.Values)
				{
					bool flag = !players.Client.TreoMay && players != null;
					bool flag2 = flag;
					if (flag2)
					{
						bool flag3 = type == 0;
						bool flag4 = flag3;
						if (flag4)
						{
							players.SystemNotification(txt);
						}
						else
						{
							players.SystemRollingAnnouncement(txt);
						}
					}
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "SetLogs  错误" + ex.Message);
			}
		}

		// Token: 0x060004BA RID: 1210 RVA: 0x00029E10 File Offset: 0x00028010
		private void timer1_Tick(object sender, EventArgs e)
		{
			this.GraphPanel.Invalidate();
			this.statusBarPanel1.Text = string.Concat(new object[]
			{
				"Connect:",
				World.list.Count,
				"  Online:",
				World.allConnectedChars.Count,
				"  Offline Store:",
				World.OffLine_SoLuong
			});
			StatusBarPanel statusBarPanel = this.statusBarPanel2;
			string text = World.ItmeTeM.Count.ToString();
			string text2 = MapClass.GetNpcConn().ToString();
			string text3 = (statusBarPanel.Text = "Map Items:" + text + "  Monster:" + text2);
			double tiepNhan_TocDo = World.TiepNhan_TocDo;
			double guiDi_TocDo = World.GuiDi_TocDo;
			double phatDong_GuiDi_TocDo = World.PhatDong_GuiDi_TocDo;
			string text4 = ((tiepNhan_TocDo < 1024.0) ? (Math.Round(tiepNhan_TocDo, 0).ToString() + "B") : (Math.Round(World.TiepNhan_TocDo / 1024.0, 0).ToString() + "K"));
			string text5 = text4;
			string text6 = ((guiDi_TocDo < 1024.0) ? (Math.Round(guiDi_TocDo, 0).ToString() + "B") : (Math.Round(World.GuiDi_TocDo / 1024.0, 0).ToString() + "K"));
			string text7 = text6;
			bool flag = phatDong_GuiDi_TocDo >= 1024.0;
			bool flag2 = flag;
			if (flag2)
			{
				string text8 = Math.Round(World.PhatDong_GuiDi_TocDo / 1024.0, 0).ToString() + "K";
			}
			else
			{
				string text9 = Math.Round(phatDong_GuiDi_TocDo, 0).ToString() + "B";
			}
			this.statusBarPanel3.Text = string.Concat(new object[]
			{
				"Receive:",
				text5,
				"/s  Send:",
				text7,
				"/s  Packet:",
				Converter.Hexstring.Count
			});
			World.TiepNhan_TocDo = 0.0;
			World.GuiDi_TocDo = 0.0;
			World.PhatDong_GuiDi_TocDo = 0.0;
			TimeSpan timeSpan = DateTime.Now.Subtract(this.sj);
			text3 = (this.statusBarPanel4.Text = string.Concat(new object[] { timeSpan.Days, "Ngày", timeSpan.Hours, "Giờ", timeSpan.Minutes, "Phút", timeSpan.Seconds, "Giây" }));
		}

		// Token: 0x060004BB RID: 1211 RVA: 0x0002A104 File Offset: 0x00028304
		private void menuItem29_Click(object sender, EventArgs e)
		{
			bool flag = !this.runn;
			bool flag2 = flag;
			if (flag2)
			{
				this.runn = true;
				Form1.timerThread.Abort();
				this.thThreadRead.Abort();
			}
			else
			{
				this.thThreadRead = new Thread(new ThreadStart(this.FlushAll));
				this.thThreadRead.Name = "FlushAll";
				this.thThreadRead.Start();
				Form1.timerThread = new Thread(new ThreadStart(new Timer1.TimerThread().TimerMain));
				Form1.timerThread.Name = "Timer  Thread";
				Form1.timerThread.Start();
			}
		}

		// Token: 0x060004BC RID: 1212 RVA: 0x00003806 File Offset: 0x00001A06
		private void menuItem5_Click(object sender, EventArgs e)
		{
			new UserList().ShowDialog();
		}

		// Token: 0x060004BD RID: 1213 RVA: 0x00003814 File Offset: 0x00001A14
		private void menuItem27_Click(object sender, EventArgs e)
		{
			new FormUserPT().ShowDialog();
		}

		// Token: 0x060004BE RID: 1214 RVA: 0x0002A1B0 File Offset: 0x000283B0
		private void menuItem7_Click(object sender, EventArgs e)
		{
			Form1.world.SetDrop();
			Form1.world.SetOpen();
			Form1.world.SetBbgItem();
			Form1.world.SetGiftShopItem();
			Form1.world.setShopWorldBoss();
			World.SetShopVoHoang();
			World.SetShopVoHuan();
			World.SetShopBangHoi();
			Form1.world.SetLever();
			Form1.world.SetKONGFU();
			Form1.world.SetItme();
			Form1.world.SetShop();
			Form1.world.SetMover();
			Form1.world.SetThongBao();
			Form1.world.SetDangCapBanThuong();
			Form1.world.SetVatPhamTraoDoi();
			Form1.world.SetDaThuocTinh();
			Form1.world.SetMobile();
		}

		// Token: 0x060004BF RID: 1215 RVA: 0x0002A278 File Offset: 0x00028478
		private void menuItem8_Click(object sender, EventArgs e)
		{
			Queue queue = Queue.Synchronized(new Queue());
			foreach (MapClass mapClass in World.Map.Values)
			{
				foreach (NpcClass npcClass in mapClass.npcTemplate.Values)
				{
					queue.Enqueue(npcClass);
				}
			}
			while (queue.Count > 0)
			{
				((NpcClass)queue.Dequeue()).Dispose();
			}
			Form1.world.SetNpc();
		}

		// Token: 0x060004C0 RID: 1216 RVA: 0x00003822 File Offset: 0x00001A22
		private void menuItem9_Click(object sender, EventArgs e)
		{
			Form1.world.SetDrop();
		}

		// Token: 0x060004C1 RID: 1217 RVA: 0x00003830 File Offset: 0x00001A30
		private void menuItem10_Click(object sender, EventArgs e)
		{
			Form1.world.SetOpen();
		}

		// Token: 0x060004C2 RID: 1218 RVA: 0x0000383E File Offset: 0x00001A3E
		private void menuItem11_Click(object sender, EventArgs e)
		{
			Form1.world.SetItme();
		}

		// Token: 0x060004C3 RID: 1219 RVA: 0x0000384C File Offset: 0x00001A4C
		private void menuItem12_Click(object sender, EventArgs e)
		{
			Form1.world.SetShop();
		}

		// Token: 0x060004C4 RID: 1220 RVA: 0x0000385A File Offset: 0x00001A5A
		private void menuItem13_Click(object sender, EventArgs e)
		{
			Form1.world.SetMover();
		}

		// Token: 0x060004C5 RID: 1221 RVA: 0x00003868 File Offset: 0x00001A68
		private void menuItem14_Click(object sender, EventArgs e)
		{
			Form1.world.SetThongBao();
		}

		// Token: 0x060004C6 RID: 1222 RVA: 0x0002A358 File Offset: 0x00028558
		private void menuItem15_Click(object sender, EventArgs e)
		{
			bool @checked = this.menuItem15.Checked;
			bool flag = @checked;
			if (flag)
			{
				this.menuItem15.Checked = false;
				World.Log = 0;
			}
			else
			{
				this.menuItem15.Checked = true;
				World.Log = 1;
			}
		}

		// Token: 0x060004C7 RID: 1223 RVA: 0x0002A3A4 File Offset: 0x000285A4
		private void menuItem26_Click(object sender, EventArgs e)
		{
			bool @checked = this.menuItem26.Checked;
			bool flag = @checked;
			if (flag)
			{
				this.menuItem26.Checked = false;
				World.jlMsg = 0;
			}
			else
			{
				this.menuItem26.Checked = true;
				World.jlMsg = 1;
			}
		}

		// Token: 0x060004C8 RID: 1224 RVA: 0x0002A3F0 File Offset: 0x000285F0
		private void menuItem16_Click(object sender, EventArgs e)
		{
			Form1.world.SetConfig();
			World.MaximumOnline = World.allConnectedChars.Count + int.Parse(Config.IniReadValue("GameServer", "MaximumOnline").Trim());
			World.conn.Transmit(string.Concat(new object[]
			{
				"更新服务器配置|",
				World.ServerID,
				"|",
				World.MaximumOnline
			}));
			Form1.WriteLine(2, "Tải lại tệp cấu hình máy chủ đã hoàn thành");
		}

		// Token: 0x060004C9 RID: 1225 RVA: 0x0002A480 File Offset: 0x00028680
		private void menuItem17_Click(object sender, EventArgs e)
		{
			List<Players> list = new List<Players>();
			foreach (Players players in World.allConnectedChars.Values)
			{
				list.Add(players);
			}
			foreach (Players players2 in list)
			{
				try
				{
					players2.SaveCharacterData();
				}
				catch (Exception ex)
				{
					Form1.WriteLine(1, "SaveCharacterData  错误" + ex.Message);
				}
			}
			list.Clear();
			Form1.WriteLine(8, "Tự động lưu data nhân vật thành công");
		}

		// Token: 0x060004CA RID: 1226 RVA: 0x0002A564 File Offset: 0x00028764
		private void menuItem18_Click(object sender, EventArgs e)
		{
			bool @checked = this.menuItem18.Checked;
			bool flag = @checked;
			if (flag)
			{
				this.menuItem18.Checked = false;
				World.VerifyServerLog = 0;
			}
			else
			{
				this.menuItem18.Checked = true;
				World.VerifyServerLog = 1;
			}
		}

		// Token: 0x060004CB RID: 1227 RVA: 0x0002A5B0 File Offset: 0x000287B0
		private void menuItem19_Click(object sender, EventArgs e)
		{
			bool @checked = this.menuItem19.Checked;
			bool flag = @checked;
			if (flag)
			{
				this.menuItem19.Checked = false;
				World.jllog = 0;
			}
			else
			{
				this.menuItem19.Checked = true;
				World.jllog = 1;
			}
		}

		// Token: 0x060004CC RID: 1228 RVA: 0x0002A5FC File Offset: 0x000287FC
		private void menuItem20_Click(object sender, EventArgs e)
		{
			bool @checked = this.menuItem20.Checked;
			bool flag = @checked;
			if (flag)
			{
				this.menuItem20.Checked = false;
				World.AlWorldlog = false;
			}
			else
			{
				this.menuItem20.Checked = true;
				World.AlWorldlog = true;
			}
		}

		// Token: 0x060004CD RID: 1229 RVA: 0x0002A648 File Offset: 0x00028848
		private void menuItem21_Click(object sender, EventArgs e)
		{
			try
			{
				bool @checked = this.menuItem21.Checked;
				bool flag = @checked;
				if (flag)
				{
					this.menuItem21.Checked = false;
					World.AllItmelog = 0;
				}
				else
				{
					this.menuItem21.Checked = true;
					World.AllItmelog = 1;
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "查VatPham错误                        错误" + ex.Message);
			}
		}

		// Token: 0x060004CE RID: 1230 RVA: 0x00003876 File Offset: 0x00001A76
		private void menuItem22_Click(object sender, EventArgs e)
		{
			Form1.world.SetMonSter();
		}

		// Token: 0x060004CF RID: 1231 RVA: 0x00003884 File Offset: 0x00001A84
		private void menuItem23_Click(object sender, EventArgs e)
		{
			Form1.world.SetBossDrop();
		}

		// Token: 0x060004D0 RID: 1232 RVA: 0x00003892 File Offset: 0x00001A92
		private void menuItem25_Click(object sender, EventArgs e)
		{
			Form1.world.Set_GSDrop();
		}

		// Token: 0x060004D1 RID: 1233 RVA: 0x000038A0 File Offset: 0x00001AA0
		private void menuItem28_Click(object sender, EventArgs e)
		{
			Form1.world.SetKill();
			Form1.world.SetJianc();
		}

		// Token: 0x060004D2 RID: 1234 RVA: 0x000038B9 File Offset: 0x00001AB9
		private void menuItem30_Click(object sender, EventArgs e)
		{
			Form1.world.SetKONGFU();
		}

		// Token: 0x060004D3 RID: 1235 RVA: 0x0002A6C4 File Offset: 0x000288C4
		private void toolStripButton1_Click(object sender, EventArgs e)
		{
			try
			{
				byte[] array = Converter.hexStringToByte2(this.toolStripTextBox1.Text);
				foreach (NetState netState in World.list.Values)
				{
					bool flag = netState != null;
					bool flag2 = flag;
					if (flag2)
					{
						bool flag3 = this.toolStripComboBox2.Text == "Normal";
						bool flag4 = flag3;
						if (flag4)
						{
							Buffer.BlockCopy(BitConverter.GetBytes(netState.WorldId), 0, array, 5, 2);
							netState.SendSinglePackage(array, array.Length);
						}
						else
						{
							netState.SendMultiplePackage(array, array.Length);
						}
					}
				}
			}
			catch
			{
			}
			this.aaa++;
		}

		// Token: 0x060004D4 RID: 1236 RVA: 0x0002A7A8 File Offset: 0x000289A8
		public void SendSinglePackage(byte[] toSendBuff, int len)
		{
			byte[] array = new byte[(int)(BitConverter.ToInt16(toSendBuff, 9) + 7)];
			Buffer.BlockCopy(toSendBuff, 5, array, 0, array.Length);
			this.SendPackageSending(array, array.Length);
		}

		// Token: 0x060004D5 RID: 1237 RVA: 0x0002A7E0 File Offset: 0x000289E0
		private void SendPackageSending(byte[] toSendBuff, int length)
		{
			byte[] array = new byte[length + 15];
			array[0] = 170;
			array[1] = 85;
			Buffer.BlockCopy(BitConverter.GetBytes(length + 9), 0, array, 2, 2);
			Buffer.BlockCopy(toSendBuff, 0, array, 5, length);
			array[array.Length - 2] = 85;
			array[array.Length - 1] = 170;
		}

		// Token: 0x060004D6 RID: 1238 RVA: 0x0002A838 File Offset: 0x00028A38
		private void toolStripButton2_Click(object sender, EventArgs e)
		{
			try
			{
				foreach (Players players in World.allConnectedChars.Values)
				{
					bool flag = players != null;
					bool flag2 = flag;
					if (flag2)
					{
						players.HeThongNhacNho(this.toolStripTextBox2.Text, int.Parse(this.toolStripComboBox1.SelectedItem.ToString()), "Hệ thống tin tức");
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x060004D7 RID: 1239 RVA: 0x000038C7 File Offset: 0x00001AC7
		private void toolStripButton3_Click(object sender, EventArgs e)
		{
			this.ReviewUserLogin();
		}

		// Token: 0x060004D8 RID: 1240 RVA: 0x0002A8D4 File Offset: 0x00028AD4
		private void toolStripButton4_Click(object sender, EventArgs e)
		{
			try
			{
				foreach (MapClass mapClass in World.Map.Values)
				{
					foreach (NpcClass npcClass in mapClass.npcTemplate.Values)
					{
						npcClass.getbl();
					}
				}
				foreach (X_To_Doi_Class x_To_Doi_Class in World.WPT.Values)
				{
					Form1.WriteLine(2, string.Concat(new object[]
					{
						"Tổ đội:",
						x_To_Doi_Class.TeamID,
						"  nhân vật：",
						x_To_Doi_Class.PT_NguoiChoi.Count
					}));
					foreach (Players players in x_To_Doi_Class.PT_NguoiChoi.Values)
					{
						Form1.WriteLine(2, "Thành viên của tổ đội:" + players.Userid + "  nhân vật：" + players.UserName);
					}
				}
				foreach (Players players2 in World.allConnectedChars.Values)
				{
				}
				foreach (object obj in World.locklist3)
				{
					Form1.WriteLine(2, obj.ToString());
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, ex.ToString());
			}
			GC.Collect();
		}

		// Token: 0x060004D9 RID: 1241 RVA: 0x0002AB7C File Offset: 0x00028D7C
		public void ReviewUserLogin()
		{
			try
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (NetState netState in World.list.Values)
				{
					string text = "NULL";
					int num = 0;
					bool treoMay = netState.TreoMay;
					bool flag = treoMay;
					if (flag)
					{
						num = 1;
					}
					int num2 = 0;
					string text2 = string.Empty;
					string text3 = string.Empty;
					int num3 = 0;
					string text4 = string.Empty;
					string text5 = string.Empty;
					int num4 = 0;
					int num5 = 0;
					Players players = World.KiemTra_PlayerWorld_ID(netState.WorldId);
					bool flag2 = players != null;
					bool flag3 = flag2;
					if (flag3)
					{
						text = players.UserName;
						num2 = players.OriginalServerSerialNumber;
						text2 = players.OriginalServerIP;
						text3 = players.OriginalServerPort.ToString();
						num3 = players.OriginalServerID;
						text4 = players.SilverCoinSquareServerIP;
						text5 = players.SilverCoinSquareServerPort.ToString();
						num5 = players.Player_Job;
						X_Cong_Huu_Duoc_Pham_Loai x_Cong_Huu_Duoc_Pham_Loai;
						bool flag4 = players.PublicDrugs.TryGetValue(1008000027, out x_Cong_Huu_Duoc_Pham_Loai);
						bool flag5 = flag4;
						if (flag5)
						{
							num4 = 1;
						}
					}
					stringBuilder.Append(netState.Player.Userid);
					stringBuilder.Append("-");
					stringBuilder.Append(netState.ToString());
					stringBuilder.Append("-");
					stringBuilder.Append(netState.BindAccount);
					stringBuilder.Append("-");
					stringBuilder.Append(num);
					stringBuilder.Append("-");
					stringBuilder.Append(text);
					stringBuilder.Append("-");
					stringBuilder.Append(num2);
					stringBuilder.Append("-");
					stringBuilder.Append(text2);
					stringBuilder.Append("-");
					stringBuilder.Append(text3);
					stringBuilder.Append("-");
					stringBuilder.Append(num3);
					stringBuilder.Append("-");
					stringBuilder.Append(text4);
					stringBuilder.Append("-");
					stringBuilder.Append(text5);
					stringBuilder.Append("-");
					stringBuilder.Append(netState.WorldId);
					stringBuilder.Append("-");
					stringBuilder.Append(num4);
					stringBuilder.Append("-");
					stringBuilder.Append(num5);
					stringBuilder.Append(",");
				}
				bool flag6 = stringBuilder.Length > 0;
				bool flag7 = flag6;
				if (flag7)
				{
					stringBuilder.Remove(stringBuilder.Length - 1, 1);
				}
				World.conn.Transmit("复查用户登陆|" + ((stringBuilder != null) ? stringBuilder.ToString() : null));
				bool flag8 = World.AutGC != 0;
				bool flag9 = flag8;
				if (flag9)
				{
					GC.Collect();
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "Xem lại thông tin đăng nhập của người dùng    lỗi" + ex.Message);
			}
		}

		// Token: 0x060004DA RID: 1242 RVA: 0x0002AE9C File Offset: 0x0002909C
		private void GraphPanel_Paint(object sender, PaintEventArgs e)
		{
			try
			{
				Graphics graphics = e.Graphics;
				graphics.SmoothingMode = SmoothingMode.AntiAlias;
				graphics.PixelOffsetMode = PixelOffsetMode.None;
				string text = string.Concat(new object[]
				{
					"Connect:",
					World.list.Count,
					"/",
					World.MaximumOnline,
					"  Online:",
					World.allConnectedChars.Count,
					"  MainSocket:",
					World.MainSocket.ToString(),
					"  SocketState:",
					World.SocketState,
					"  Team:",
					World.WPT.Count,
					"  Offline queue:",
					World.m_Disposed.Count,
					"  Database queue:",
					World.SqlPool.Count,
					"  Sư tử hống queue:",
					World.SuTuHongList.Count
				});
				bool @checked = this.checkBox_ShowTextNew.Checked;
				bool flag = @checked;
				if (flag)
				{
					graphics.DrawString(text, Control.DefaultFont, Brushes.Lime, new Point(20, 5));
					this.GraphPanel.BackColor = Color.Black;
				}
				else
				{
					graphics.DrawString(text, Control.DefaultFont, Brushes.Black, new Point(20, 5));
					this.GraphPanel.BackColor = Color.White;
				}
				int num = 0;
				bool checked2 = this.checkBox_ShowTextNew.Checked;
				bool flag2 = checked2;
				if (flag2)
				{
					foreach (TxtClass txtClass in Form1.txt)
					{
						int type = txtClass.type;
						switch (type)
						{
						case 0:
							graphics.DrawString(txtClass.Txt, Control.DefaultFont, Brushes.Lime, new Point(5, num += 17));
							break;
						case 1:
							graphics.DrawString(txtClass.Txt, Control.DefaultFont, Brushes.Red, new Point(5, num += 17));
							break;
						case 2:
							graphics.DrawString(txtClass.Txt, Control.DefaultFont, Brushes.Lime, new Point(5, num += 17));
							break;
						case 3:
							graphics.DrawString(txtClass.Txt, Control.DefaultFont, Brushes.Green, new Point(5, num += 17));
							break;
						case 4:
							goto IL_320;
						case 5:
							goto IL_34C;
						case 6:
							graphics.DrawString(txtClass.Txt, Control.DefaultFont, Brushes.Blue, new Point(5, num += 17));
							break;
						default:
						{
							bool flag3 = type == 44;
							if (flag3)
							{
								goto IL_320;
							}
							bool flag4 = type == 55;
							if (flag4)
							{
								goto IL_34C;
							}
							graphics.DrawString(txtClass.Txt, Control.DefaultFont, Brushes.Lime, new Point(5, num += 17));
							break;
						}
						}
						continue;
						IL_320:
						graphics.DrawString(txtClass.Txt, Control.DefaultFont, Brushes.Teal, new Point(5, num += 17));
						continue;
						IL_34C:
						graphics.DrawString(txtClass.Txt, Control.DefaultFont, Brushes.DodgerBlue, new Point(5, num += 17));
					}
				}
				else
				{
					foreach (TxtClass txtClass2 in Form1.txt)
					{
						switch (txtClass2.type)
						{
						case 0:
							graphics.DrawString(txtClass2.Txt, Control.DefaultFont, Brushes.Black, new Point(5, num += 17));
							break;
						case 1:
							graphics.DrawString(txtClass2.Txt, Control.DefaultFont, Brushes.Red, new Point(5, num += 17));
							break;
						case 2:
							graphics.DrawString(txtClass2.Txt, Control.DefaultFont, Brushes.Black, new Point(5, num += 17));
							break;
						case 3:
							graphics.DrawString(txtClass2.Txt, Control.DefaultFont, Brushes.Green, new Point(5, num += 17));
							break;
						case 4:
							graphics.DrawString(txtClass2.Txt, Control.DefaultFont, Brushes.Teal, new Point(5, num += 17));
							break;
						case 5:
							graphics.DrawString(txtClass2.Txt, Control.DefaultFont, Brushes.DodgerBlue, new Point(5, num += 17));
							break;
						case 6:
							graphics.DrawString(txtClass2.Txt, Control.DefaultFont, Brushes.Blue, new Point(5, num += 17));
							break;
						default:
							graphics.DrawString(txtClass2.Txt, Control.DefaultFont, Brushes.Black, new Point(5, num += 17));
							break;
						}
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x060004DB RID: 1243 RVA: 0x0002B470 File Offset: 0x00029670
		public static void WriteLine(int type, string txtt)
		{
			int num = Form1.kjdx / 18;
			List<TxtClass> list = Form1.txt;
			List<TxtClass> list2 = list;
			lock (list2)
			{
				bool flag = type != 9;
				if (flag)
				{
					bool flag2 = type != 100;
					if (flag2)
					{
						bool flag3 = type != 101;
						if (flag3)
						{
							bool alWorldlog = World.AlWorldlog;
							bool flag4 = alWorldlog;
							if (flag4)
							{
								bool flag5 = World.jllog == 1;
								bool flag6 = flag5;
								if (flag6)
								{
									switch (type)
									{
									case 1:
										logo.FileTxtLog(txtt);
										break;
									case 2:
										logo.FileCQTxtLog(txtt);
										break;
									case 3:
										logo.FileLoninTxtLog(txtt);
										break;
									case 4:
										logo.FileDropItmeTxtLog(txtt);
										break;
									case 5:
										logo.FileItmeTxtLog(txtt);
										break;
									case 6:
										logo.FileBugTxtLog(txtt);
										break;
									case 7:
										logo.FilePakTxtLog(txtt);
										break;
									case 8:
										logo.SeveTxtLog(txtt);
										break;
									}
								}
								bool flag7 = type != 77;
								if (flag7)
								{
									bool flag8 = type != 88;
									if (flag8)
									{
										bool flag9 = type == 99;
										if (flag9)
										{
											logo.FileTxtLog(txtt);
										}
									}
									else
									{
										logo.pzTxtLog(txtt);
									}
								}
								else
								{
									logo.cfzTxtLog(txtt);
								}
								Form1.txt.Add(new TxtClass(type, DateTime.Now.ToString() + "  " + txtt));
								FormCopyText.text.Add(new TxtClass(type, DateTime.Now.ToString() + "  " + txtt));
								bool flag10 = FormCopyText.text.Count > 200;
								bool flag11 = flag10;
								if (flag11)
								{
									FormCopyText.text.RemoveRange(0, FormCopyText.text.Count - 200);
								}
								int count = Form1.txt.Count;
								bool flag12 = num <= 0;
								bool flag13 = flag12;
								if (flag13)
								{
									num = 20;
								}
								bool flag14 = count > num;
								bool flag15 = flag14;
								if (flag15)
								{
									for (int i = 0; i < count - num; i++)
									{
										Form1.txt.RemoveAt(0);
									}
								}
							}
						}
						else
						{
							logo.WGTxtLog(txtt);
							Form1.txt.Add(new TxtClass(type, DateTime.Now.ToString() + "  " + txtt));
							int count2 = Form1.txt.Count;
							bool flag16 = num <= 0;
							bool flag17 = flag16;
							if (flag17)
							{
								num = 20;
							}
							bool flag18 = count2 > num;
							bool flag19 = flag18;
							if (flag19)
							{
								for (int j = 0; j < count2 - num; j++)
								{
									Form1.txt.RemoveAt(0);
								}
							}
						}
					}
					else
					{
						logo.FileTxtLog(txtt);
						Form1.txt.Add(new TxtClass(type, DateTime.Now.ToString() + "  " + txtt));
						int count3 = Form1.txt.Count;
						bool flag20 = num <= 0;
						bool flag21 = flag20;
						if (flag21)
						{
							num = 20;
						}
						bool flag22 = count3 > num;
						bool flag23 = flag22;
						if (flag23)
						{
							for (int k = 0; k < count3 - num; k++)
							{
								Form1.txt.RemoveAt(0);
							}
						}
					}
				}
				else
				{
					logo.zhtfTxtLog(txtt);
				}
			}
		}

		// Token: 0x060004DC RID: 1244 RVA: 0x000038D1 File Offset: 0x00001AD1
		private void menuItem31_Click(object sender, EventArgs e)
		{
			new BinIP().ShowDialog();
		}

		// Token: 0x060004DD RID: 1245 RVA: 0x000038DF File Offset: 0x00001ADF
		private void menuItem33_Click(object sender, EventArgs e)
		{
			new Thread(new ThreadStart(Form2.FlushAll1))
			{
				Name = "Timer  Thread"
			}.Start();
		}

		// Token: 0x060004DE RID: 1246 RVA: 0x00003905 File Offset: 0x00001B05
		private void menuItem34_Click(object sender, EventArgs e)
		{
			new Thread(new ThreadStart(Form2.FlushAll2))
			{
				Name = "Timer  Thread"
			}.Start();
		}

		// Token: 0x060004DF RID: 1247 RVA: 0x0000392B File Offset: 0x00001B2B
		private void menuItem35_Click(object sender, EventArgs e)
		{
			new Thread(new ThreadStart(Form2.FlushAll3))
			{
				Name = "Timer  Thread"
			}.Start();
		}

		// Token: 0x060004E0 RID: 1248 RVA: 0x00003951 File Offset: 0x00001B51
		private void menuItem36_Click(object sender, EventArgs e)
		{
			new Thread(new ThreadStart(Form2.FlushAll4))
			{
				Name = "Timer  Thread"
			}.Start();
		}

		// Token: 0x060004E1 RID: 1249 RVA: 0x0002B7F8 File Offset: 0x000299F8
		private void Form1_Layout(object sender, LayoutEventArgs e)
		{
			bool flag = this.GraphPanel.Height != 0;
			bool flag2 = flag;
			if (flag2)
			{
				Form1.kjdx = this.GraphPanel.Height;
			}
		}

		// Token: 0x060004E2 RID: 1250 RVA: 0x00003977 File Offset: 0x00001B77
		private void menuItem37_Click(object sender, EventArgs e)
		{
			new Form2().ShowDialog();
		}

		// Token: 0x060004E3 RID: 1251 RVA: 0x0002B82C File Offset: 0x00029A2C
		private void menuItem38_Click(object sender, EventArgs e)
		{
			bool @checked = this.menuItem38.Checked;
			bool flag = @checked;
			if (flag)
			{
				this.menuItem38.Checked = false;
				World.Droplog = false;
			}
			else
			{
				this.menuItem38.Checked = true;
				World.Droplog = true;
			}
		}

		// Token: 0x060004E4 RID: 1252 RVA: 0x00003985 File Offset: 0x00001B85
		private void menuItem39_Click(object sender, EventArgs e)
		{
			Form1.world.SetScript();
		}

		// Token: 0x060004E5 RID: 1253 RVA: 0x00003993 File Offset: 0x00001B93
		private void menuItem41_Click(object sender, EventArgs e)
		{
			new YbQForm().ShowDialog();
		}

		// Token: 0x060004E6 RID: 1254 RVA: 0x000039A1 File Offset: 0x00001BA1
		private void menuItem42_Click(object sender, EventArgs e)
		{
			Form1.world.SetCheTaoVatPham();
		}

		// Token: 0x060004E7 RID: 1255 RVA: 0x0002B878 File Offset: 0x00029A78
		private void menuItem43_Click(object sender, EventArgs e)
		{
			Form1.world.SetBbgItem();
			Form1.world.SetGiftShopItem();
			Form1.world.setShopWorldBoss();
			World.SetShopVoHoang();
			World.SetShopVoHuan();
			World.SetShopBangHoi();
			World.SetShopEvent();
			World.SetShopHoangKim();
		}

		// Token: 0x060004E8 RID: 1256 RVA: 0x00002F6D File Offset: 0x0000116D
		private void menuItem44_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060004E9 RID: 1257 RVA: 0x000039AF File Offset: 0x00001BAF
		private void menuItem45_Click(object sender, EventArgs e)
		{
			Form1.world.SetDangCapBanThuong();
		}

		// Token: 0x060004EA RID: 1258 RVA: 0x000039BD File Offset: 0x00001BBD
		private void menuItem24_Click(object sender, EventArgs e)
		{
			Form1.world.SetVatPhamTraoDoi();
		}

		// Token: 0x060004EB RID: 1259 RVA: 0x000039CB File Offset: 0x00001BCB
		private void menuItem49_Click(object sender, EventArgs e)
		{
			new YbiForm().ShowDialog();
		}

		// Token: 0x060004EC RID: 1260 RVA: 0x000039D9 File Offset: 0x00001BD9
		private void menuItem50_Click(object sender, EventArgs e)
		{
			Form1.world.SetMobile();
		}

		// Token: 0x060004ED RID: 1261 RVA: 0x000039E7 File Offset: 0x00001BE7
		private void menuItem52_Click(object sender, EventArgs e)
		{
			Form1.world.SetNhiemVuSoLieuMoi();
		}

		// Token: 0x060004EE RID: 1262 RVA: 0x000039F5 File Offset: 0x00001BF5
		private void menuItem46_Click(object sender, EventArgs e)
		{
			Form1.world.SetQG();
			Form1.world.SetThangThienKhiCong();
		}

		// Token: 0x060004EF RID: 1263 RVA: 0x00003A0E File Offset: 0x00001C0E
		private void menuItem48_Click(object sender, EventArgs e)
		{
			new NpcList().Show();
		}

		// Token: 0x060004F0 RID: 1264 RVA: 0x00003A1C File Offset: 0x00001C1C
		private void menuItem53_Click(object sender, EventArgs e)
		{
			Form1.world.SetDaThuocTinh();
		}

		// Token: 0x060004F1 RID: 1265 RVA: 0x0002B8C8 File Offset: 0x00029AC8
		private void menuItem54_Click(object sender, EventArgs e)
		{
			bool flag = World.ChoTuLuyenMoRa_ID == 0;
			bool flag2 = flag;
			if (flag2)
			{
				World.ChoTuLuyenMoRa_ID = 1;
				World.ToanCucNhacNho("Thông báo", 6, "Tu luyện địa khu mở ra, thời gian tu luyện vì 2 Giờ.");
				Form1.WriteLine(1, "Chỗ tu luyện mở ra!");
				this.menuItem54.Text = "Kết thúc chỗ tu luyện";
			}
			else
			{
				World.ChoTuLuyenMoRa_ID = 0;
				World.ToanCucNhacNho("Thông báo", 6, "Thời gian tu luyện kết thúc.");
				Form1.WriteLine(1, "Chỗ tu luyện kết thúc!");
				this.menuItem54.Text = "Bắt đầu chỗ tu luyện";
			}
		}

		// Token: 0x060004F2 RID: 1266 RVA: 0x00003A2A File Offset: 0x00001C2A
		private void menuItem55_Click(object sender, EventArgs e)
		{
			new StoneConfig().Show();
		}

		// Token: 0x060004F3 RID: 1267 RVA: 0x00003A38 File Offset: 0x00001C38
		private void menuItem47_Click(object sender, EventArgs e)
		{
			new QigongControl().Show();
		}

		// Token: 0x060004F4 RID: 1268 RVA: 0x0002B954 File Offset: 0x00029B54
		private void menuItem57_Click(object sender, EventArgs e)
		{
			bool flag = this.l != null;
			bool flag2 = flag;
			if (flag2)
			{
				new NetSet(this.l.Server).Show();
			}
		}

		// Token: 0x060004F5 RID: 1269 RVA: 0x000038D1 File Offset: 0x00001AD1
		private void menuItem58_Click(object sender, EventArgs e)
		{
			new BinIP().ShowDialog();
		}

		// Token: 0x060004F6 RID: 1270 RVA: 0x0002B98C File Offset: 0x00029B8C
		private void menuItem31_Click_1(object sender, EventArgs e)
		{
			try
			{
				foreach (Players players in World.allConnectedChars.Values)
				{
					bool flag = players.Client != null;
					bool flag2 = flag;
					if (flag2)
					{
						players.SaveCharacterData();
						players.SaveThePersonalwarehouseStoredProcedure();
						players.SaveTheComprehensivewarehouseStoredProcedure();
					}
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "SaveCharacterDataerror|" + ex.Message);
			}
			Form1.WriteLine(6, "Lưu dữ liệu nhân vật hoàn thành");
		}

		// Token: 0x060004F7 RID: 1271 RVA: 0x0002BA3C File Offset: 0x00029C3C
		private void menuItem51_Click(object sender, EventArgs e)
		{
			bool flag = World.CongThanhChien == null;
			bool flag2 = flag;
			if (flag2)
			{
				Form1.WriteLine(2, "Công thành chiến mở ra thành công");
				World.CongThanhChien = new CongThanhClass();
			}
			else
			{
				World.CongThanhChien.Dispose();
				Form1.WriteLine(2, "Công thành chiến kết thúc");
			}
		}

		// Token: 0x060004F8 RID: 1272 RVA: 0x0002BA3C File Offset: 0x00029C3C
		private void menuItem51_Click_1(object sender, EventArgs e)
		{
			bool flag = World.CongThanhChien == null;
			bool flag2 = flag;
			if (flag2)
			{
				Form1.WriteLine(2, "Công thành chiến mở ra thành công");
				World.CongThanhChien = new CongThanhClass();
			}
			else
			{
				World.CongThanhChien.Dispose();
				Form1.WriteLine(2, "Công thành chiến kết thúc");
			}
		}

		// Token: 0x060004F9 RID: 1273 RVA: 0x0002BA8C File Offset: 0x00029C8C
		private void menuItem59_Click(object sender, EventArgs e)
		{
			bool flag = World.TLC_System_New == 1;
			bool flag2 = flag;
			if (flag2)
			{
				bool flag3 = World.tlcmoi == null;
				bool flag4 = flag3;
				if (flag4)
				{
					World.tlcmoi = new EventClassNew();
					foreach (Players players in World.allConnectedChars.Values)
					{
						bool flag5 = players.Player_Job_leve >= 2;
						bool flag6 = flag5;
						if (flag6)
						{
							players.GuiDi_TheLucChien_LoiMoi_New2();
						}
					}
					Form1.WriteLine(2, "Thế lực chiến đã bắt đầu, nhấp lại nếu muốn kết thúc");
				}
				else
				{
					World.tlcmoi.Dispose();
					Form1.WriteLine(2, "Thế lực chiến đã kết thúc, nhấp lại nếu muốn bắt đầu");
				}
			}
			else
			{
				bool flag7 = World.eve == null;
				bool flag8 = flag7;
				if (flag8)
				{
					World.eve = new EventClass();
					foreach (Players players2 in World.allConnectedChars.Values)
					{
						bool flag9 = players2.Player_Job_leve >= 2;
						bool flag10 = flag9;
						if (flag10)
						{
							players2.GuiDi_TheLucChien_LoiMoi_New2();
						}
					}
					Form1.WriteLine(2, "Thế lực chiến đã bắt đầu, nhấp lại nếu muốn kết thúc");
				}
				else
				{
					World.eve.Dispose();
					Form1.WriteLine(2, "Thế lực chiến đã kết thúc, nhấp lại nếu muốn bắt đầu");
				}
			}
		}

		// Token: 0x060004FA RID: 1274 RVA: 0x0002BC08 File Offset: 0x00029E08
		private void menuItem61_Click(object sender, EventArgs e)
		{
			frmCreateItem frmCreateItem = new frmCreateItem();
			frmCreateItem.Show();
		}

		// Token: 0x060004FB RID: 1275 RVA: 0x00003A46 File Offset: 0x00001C46
		private void menuItem63_Click(object sender, EventArgs e)
		{
			World.SetOpenChestClass();
		}

		// Token: 0x060004FC RID: 1276 RVA: 0x0002BC24 File Offset: 0x00029E24
		private void menuItem64_Click(object sender, EventArgs e)
		{
			World.SetOpenChestClass();
			World.SetPillClass();
			World.Set_UpgradeItem_Config();
			World.SetHatchItem();
			World.SetQigongOption();
			World.SetRebornClass();
			World.SetItemOptionClass();
			World.SetGuildLevel();
			World.SetBuffGuildLevelClass();
			World.Set_UpgradeQualityJewelry();
			World.Set_ForceWarRewards();
			World.SetItem_CoolDown();
			World.Set_MagicQigong();
			World.Set_GiftCodeRewards();
			World.SetSpinClass();
			World.SetRandomOptionOrb();
			World.SetShopHoangKim();
			World.SetCheckInClass();
			World.SetShopEvent();
			World.SetBuffTanThu();
			World.SetUpgradeItem();
			World.SetPBhangMaSetting();
			World.SetAscQigongOption();
			World.SetDropOptions();
			World.SetSummonBoss();
			World.SetItemGroup();
			World.SetVipMember();
			World.SetTrangBiBonus();
			World.SetRandomOptionItem();
			World.setBonusItemByUpgrade();
			World.Set_ThietLapHinhPhatDiemToiAc();
			World.SetNhiemVuDaTauSetting();
			World.SetAuctionSettings();
			World.SetGuildSupportSettings();
			World.SetPHTDSettingRound();
			World.SetRandomPosition();
			World.SetShopBangHoi();
			World.SetThietLapBiTich();
			World.SetToHopBiTich();
			World.SetThietLapBiTich_KyNangDB();
			World.setUpgradeStoneClass();
		}

		// Token: 0x060004FD RID: 1277 RVA: 0x00003A4F File Offset: 0x00001C4F
		private static void KillForm()
		{
			Application.Exit();
			Process.GetCurrentProcess().Kill();
		}

		// Token: 0x060004FE RID: 1278 RVA: 0x00003A63 File Offset: 0x00001C63
		private void menuItem65_Click(object sender, EventArgs e)
		{
			World.SetPillClass();
		}

		// Token: 0x060004FF RID: 1279 RVA: 0x00003A6C File Offset: 0x00001C6C
		private void menuItem66_Click(object sender, EventArgs e)
		{
			World.Set_UpgradeItem_Config();
			Form1.WriteLine(2, "Tải lại tệp cấu hình Upgrade Item đã hoàn thành !!!");
		}

		// Token: 0x06000500 RID: 1280 RVA: 0x00003A81 File Offset: 0x00001C81
		private void menuItem67_Click(object sender, EventArgs e)
		{
			World.SetHatchItem();
		}

		// Token: 0x06000501 RID: 1281 RVA: 0x0002BD28 File Offset: 0x00029F28
		private void checkBox_ShowTextNew_CheckedChanged(object sender, EventArgs e)
		{
			bool @checked = this.checkBox_ShowTextNew.Checked;
			bool flag = @checked;
			if (flag)
			{
				this.GraphPanel.BackColor = Color.Black;
				this.GraphPanel.Paint += this.GraphPanel_Paint;
			}
			else
			{
				this.GraphPanel.BackColor = Color.White;
				this.GraphPanel.Paint += this.GraphPanel_Paint;
			}
		}

		// Token: 0x06000502 RID: 1282 RVA: 0x00002F6D File Offset: 0x0000116D
		private void menuItem6_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06000503 RID: 1283 RVA: 0x00003A8A File Offset: 0x00001C8A
		private void menuItem68_Click(object sender, EventArgs e)
		{
			World.SetQigongOption();
		}

		// Token: 0x06000504 RID: 1284 RVA: 0x00003A93 File Offset: 0x00001C93
		private void menuItem69_Click(object sender, EventArgs e)
		{
			World.SetRebornClass();
		}

		// Token: 0x06000505 RID: 1285 RVA: 0x00003A9C File Offset: 0x00001C9C
		private void menuItem70_Click(object sender, EventArgs e)
		{
			World.SetItemOptionClass();
		}

		// Token: 0x06000506 RID: 1286 RVA: 0x00003AA5 File Offset: 0x00001CA5
		private void menuItem71_Click(object sender, EventArgs e)
		{
			World.SetGuildLevel();
		}

		// Token: 0x06000507 RID: 1287 RVA: 0x00003AAE File Offset: 0x00001CAE
		private void menuItem72_Click(object sender, EventArgs e)
		{
			World.SetBuffGuildLevelClass();
		}

		// Token: 0x06000508 RID: 1288 RVA: 0x00003AB7 File Offset: 0x00001CB7
		private void menuItem73_Click(object sender, EventArgs e)
		{
			World.Set_UpgradeQualityJewelry();
		}

		// Token: 0x06000509 RID: 1289 RVA: 0x00003AC0 File Offset: 0x00001CC0
		private void menuItem74_Click(object sender, EventArgs e)
		{
			World.Set_ForceWarRewards();
		}

		// Token: 0x0600050A RID: 1290 RVA: 0x00003AC9 File Offset: 0x00001CC9
		private void menuItem75_Click(object sender, EventArgs e)
		{
			World.SetItem_CoolDown();
		}

		// Token: 0x0600050B RID: 1291 RVA: 0x00003AD2 File Offset: 0x00001CD2
		private void menuItem76_Click(object sender, EventArgs e)
		{
			World.Set_MagicQigong();
		}

		// Token: 0x0600050C RID: 1292 RVA: 0x00003ADB File Offset: 0x00001CDB
		private void menuItem77_Click(object sender, EventArgs e)
		{
			World.Set_GiftCodeRewards();
		}

		// Token: 0x0600050D RID: 1293 RVA: 0x00003AE4 File Offset: 0x00001CE4
		private void menuItem78_Click(object sender, EventArgs e)
		{
			World.SetSpinClass();
		}

		// Token: 0x0600050E RID: 1294 RVA: 0x00003AED File Offset: 0x00001CED
		private void menuItem79_Click(object sender, EventArgs e)
		{
			World.SetRandomOptionOrb();
		}

		// Token: 0x0600050F RID: 1295 RVA: 0x00003AF6 File Offset: 0x00001CF6
		private void menuItem80_Click(object sender, EventArgs e)
		{
			World.SetCheckInClass();
		}

		// Token: 0x06000510 RID: 1296 RVA: 0x00003AFF File Offset: 0x00001CFF
		private void menuItem81_Click(object sender, EventArgs e)
		{
			World.SetShopEvent();
		}

		// Token: 0x06000511 RID: 1297 RVA: 0x00003B08 File Offset: 0x00001D08
		private void menuItem82_Click(object sender, EventArgs e)
		{
			World.SetBuffTanThu();
		}

		// Token: 0x06000512 RID: 1298 RVA: 0x00003B11 File Offset: 0x00001D11
		private void menuItem83_Click(object sender, EventArgs e)
		{
			new Show1().ShowDialog();
		}

		// Token: 0x06000513 RID: 1299 RVA: 0x00003B1F File Offset: 0x00001D1F
		private void menuItem84_Click(object sender, EventArgs e)
		{
			World.SetUpgradeItem();
		}

		// Token: 0x06000514 RID: 1300 RVA: 0x00003B28 File Offset: 0x00001D28
		private void toolStripButton5_Click(object sender, EventArgs e)
		{
			new FormCopyText().ShowDialog();
		}

		// Token: 0x06000515 RID: 1301 RVA: 0x00003B36 File Offset: 0x00001D36
		private void menuItem85_Click(object sender, EventArgs e)
		{
			World.SetPBhangMaSetting();
		}

		// Token: 0x06000516 RID: 1302 RVA: 0x00003B3F File Offset: 0x00001D3F
		private void menuItem86_Click(object sender, EventArgs e)
		{
			World.SetAscQigongOption();
		}

		// Token: 0x06000517 RID: 1303 RVA: 0x00003B48 File Offset: 0x00001D48
		private void menuItem87_Click(object sender, EventArgs e)
		{
			World.SetDropOptions();
		}

		// Token: 0x06000518 RID: 1304 RVA: 0x00003B51 File Offset: 0x00001D51
		private void menuItem88_Click(object sender, EventArgs e)
		{
			World.SetSummonBoss();
		}

		// Token: 0x06000519 RID: 1305 RVA: 0x00003B5A File Offset: 0x00001D5A
		private void menuItem89_Click(object sender, EventArgs e)
		{
			World.SetItemGroup();
		}

		// Token: 0x0600051A RID: 1306 RVA: 0x00003B63 File Offset: 0x00001D63
		private void menuItem90_Click(object sender, EventArgs e)
		{
			World.SetVipMember();
		}

		// Token: 0x0600051B RID: 1307 RVA: 0x00003B6C File Offset: 0x00001D6C
		private void menuItem91_Click(object sender, EventArgs e)
		{
			new World();
		}

		// Token: 0x0600051C RID: 1308 RVA: 0x00003B75 File Offset: 0x00001D75
		private void menuItem92_Click(object sender, EventArgs e)
		{
			World.SetTrangBiBonus();
		}

		// Token: 0x0600051D RID: 1309 RVA: 0x00003B7E File Offset: 0x00001D7E
		private void menuItem93_Click(object sender, EventArgs e)
		{
			World.SetRandomOptionItem();
		}

		// Token: 0x0600051E RID: 1310 RVA: 0x00003B87 File Offset: 0x00001D87
		private void menuItem94_Click(object sender, EventArgs e)
		{
			World.setBonusItemByUpgrade();
		}

		// Token: 0x0600051F RID: 1311 RVA: 0x0002BDA0 File Offset: 0x00029FA0
		private void menuItem95_Click(object sender, EventArgs e)
		{
			bool flag = World.HonChienEvent == null;
			bool flag2 = flag;
			if (flag2)
			{
				World.HonChienEvent = new HonChienNMHClass();
				Form1.WriteLine(2, "Hỗn Chiến Nam Minh Hiệu bắt đầu !!!");
			}
			else
			{
				World.HonChienEvent.Dispose();
				Form1.WriteLine(2, "Hỗn Chiến Nam Minh Hiệu kết thúc !!!");
			}
		}

		// Token: 0x06000520 RID: 1312 RVA: 0x00003B90 File Offset: 0x00001D90
		private void menuItem97_Click(object sender, EventArgs e)
		{
			World.Set_RewardEventSetting();
		}

		// Token: 0x06000521 RID: 1313 RVA: 0x00003B99 File Offset: 0x00001D99
		private void menuItem98_Click(object sender, EventArgs e)
		{
			World.Set_RewardEventSetting();
			World.Set_HonChienReward();
		}

		// Token: 0x06000522 RID: 1314 RVA: 0x00003BA8 File Offset: 0x00001DA8
		private void menuItem99_Click(object sender, EventArgs e)
		{
			World.Set_HonChienReward();
		}

		// Token: 0x06000523 RID: 1315 RVA: 0x00003BB1 File Offset: 0x00001DB1
		private void menuItem100_Click(object sender, EventArgs e)
		{
			World.Set_ThietLapHinhPhatDiemToiAc();
		}

		// Token: 0x06000524 RID: 1316 RVA: 0x0002BDF0 File Offset: 0x00029FF0
		private void menuItem101_Click(object sender, EventArgs e)
		{
			bool flag = World.WorldBossEvent == null;
			bool flag2 = flag;
			if (flag2)
			{
				World.WorldBossEvent = new WorldBossClass();
				Form1.WriteLine(4, "WorldBoss Bắt Đầu!!!");
			}
			else
			{
				World.WorldBossEvent.Dispose();
				Form1.WriteLine(4, "WorldBoss Kết Thúc!!!");
			}
		}

		// Token: 0x06000525 RID: 1317 RVA: 0x00003BBA File Offset: 0x00001DBA
		private void menuItem102_Click(object sender, EventArgs e)
		{
			World.SetNhiemVuDaTauSetting();
		}

		// Token: 0x06000526 RID: 1318 RVA: 0x00003BC3 File Offset: 0x00001DC3
		private void menuItem103_Click(object sender, EventArgs e)
		{
			World.SetAuctionSettings();
		}

		// Token: 0x06000527 RID: 1319 RVA: 0x00003BCC File Offset: 0x00001DCC
		private void menuItem104_Click(object sender, EventArgs e)
		{
			World.SetGuildSupportSettings();
		}

		// Token: 0x06000528 RID: 1320 RVA: 0x0002BE40 File Offset: 0x0002A040
		private void menuItem105_Click(object sender, EventArgs e)
		{
			bool flag = World.PBThanMaDaiChien == null;
			bool flag2 = flag;
			if (flag2)
			{
				World.PBThanMaDaiChien = new ThanMaDaiChienEventClass();
				Form1.WriteLine(4, "Thần Ma Đại Chiến Bắt Đầu!!!");
			}
			else
			{
				World.PBThanMaDaiChien.Dispose();
				Form1.WriteLine(4, "Thần Ma Đại Chiến Kết Thúc!!!");
			}
		}

		// Token: 0x06000529 RID: 1321 RVA: 0x00003BD5 File Offset: 0x00001DD5
		private void menuItem106_Click(object sender, EventArgs e)
		{
			World.SetPHTDSettingRound();
		}

		// Token: 0x0600052A RID: 1322 RVA: 0x00003BDE File Offset: 0x00001DDE
		private void menuItem107_Click(object sender, EventArgs e)
		{
			World.SetRandomPosition();
		}

		// Token: 0x0600052B RID: 1323 RVA: 0x00003BE7 File Offset: 0x00001DE7
		private void menuItem108_Click(object sender, EventArgs e)
		{
			World.SetThietLapBiTich();
		}

		// Token: 0x0600052C RID: 1324 RVA: 0x00003BF0 File Offset: 0x00001DF0
		private void menuItem109_Click(object sender, EventArgs e)
		{
			World.SetToHopBiTich();
		}

		// Token: 0x0600052D RID: 1325 RVA: 0x00003BF9 File Offset: 0x00001DF9
		private void menuItem110_Click(object sender, EventArgs e)
		{
			World.SetThietLapBiTich_KyNangDB();
		}




   //     public static void SetupAutoRestartTimer()
   //     {
   //       // Khởi tạo timer
			//System.Timers.Timer restartTimer = new System.Timers.Timer();

   //         // Thiết lập interval cho timer (ví dụ: 5 phút = 300000 mili giây)
   //         double interval = 1 * 60 * 1000; // 5 phút
   //         restartTimer.Interval = interval;

   //         // Thiết lập sự kiện cho timer
   //         restartTimer.Elapsed += (sender, e) =>
   //         {
   //             restartTimer.Stop(); // Dừng timer
   //             RestartApplication(); // Gọi phương thức để khởi động lại ứng dụng
   //         };

   //         // Bắt đầu timer
   //         restartTimer.Start();
   //     }

   //     public static void RestartApplication()
   //     {
   //         try
   //         {
   //             // Tìm quá trình ứng dụng RxjhServer.exe
   //             Process[] processes = Process.GetProcessesByName("GameServer_HiepKhach - Kenh1");

   //             // Kiểm tra xem có quá trình nào đang chạy hay không
   //             if (processes.Length > 0)
   //             {
   //                 // Tìm quá trình đầu tiên và kết thúc nó
   //                 processes[0].Kill();
   //             }

   //             // Khởi động lại ứng dụng
   //             Process.Start("RxjhServer.exe");
   //         }
   //         catch (Exception ex)
   //         {
   //             Console.WriteLine("Lỗi khi khởi động lại ứng dụng: " + ex.Message);
   //         }
   //     }





        // Token: 0x0600052E RID: 1326 RVA: 0x0002A3F0 File Offset: 0x000285F0
        private void toolStripReloadConfig_Click(object sender, EventArgs e)
		{
			Form1.world.SetConfig();
			World.MaximumOnline = World.allConnectedChars.Count + int.Parse(Config.IniReadValue("GameServer", "MaximumOnline").Trim());
			World.conn.Transmit(string.Concat(new object[]
			{
				"更新服务器配置|",
				World.ServerID,
				"|",
				World.MaximumOnline
				//, "|",World.Hengio_tat_batsv
            }));
			Form1.WriteLine(2, "Tải lại tệp cấu hình máy chủ đã hoàn thành");
		}

		// Token: 0x0600052F RID: 1327 RVA: 0x00003985 File Offset: 0x00001B85
		private void toolStripReloadScript_Click(object sender, EventArgs e)
		{
			Form1.world.SetScript();
		}

		// Token: 0x06000530 RID: 1328 RVA: 0x00002F6D File Offset: 0x0000116D
		private void toolStripButton6_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06000531 RID: 1329 RVA: 0x00002F6D File Offset: 0x0000116D
		private void toolStripButton7_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06000532 RID: 1330 RVA: 0x00003C02 File Offset: 0x00001E02
		private void menuItem111_Click(object sender, EventArgs e)
		{
			World.setUpgradeStoneClass();
		}

		// Token: 0x04000217 RID: 535
		private static List<TxtClass> txt = new List<TxtClass>();

		// Token: 0x04000218 RID: 536
		private static int kjdx = 300;

		// Token: 0x04000219 RID: 537
		private global::System.Timers.Timer SuTuHong = new global::System.Timers.Timer(21000.0);

		// Token: 0x0400021A RID: 538
		private DateTime sj = DateTime.Now;

		// Token: 0x0400021B RID: 539
		private int aaa = 2;

		// Token: 0x0400021C RID: 540
		private global::System.Timers.Timer AutoConnect;

		// Token: 0x0400021D RID: 541
		private int TuDongThongBaoID;

		// Token: 0x0400021E RID: 542
		private static World world;

		// Token: 0x0400021F RID: 543
		private Thread thThreadRead;

		// Token: 0x04000220 RID: 544
		private static Thread timerThread;

		// Token: 0x04000221 RID: 545
		private RxjhServer.Network.Listener l;

		// Token: 0x04000222 RID: 546
		private bool runn;
	}
}
