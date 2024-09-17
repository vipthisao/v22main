using System;
using System.Timers;
using RxjhServer.DbClss;

namespace RxjhServer
{
	// Token: 0x020000E0 RID: 224
	public class Wedding : IDisposable
	{
		// Token: 0x06001379 RID: 4985 RVA: 0x001B98D0 File Offset: 0x001B7AD0
		public Wedding(Players TanLang, Players TanNuong, int BanDo, int CheDo)
		{
			this.TanLang = TanLang;
			this.TanNuong = TanNuong;
			this.FLD_MAP = BanDo;
			this.WeddingPattern = CheDo;
			this.Wedding_Progress = 0;
			bool flag = BanDo != 9001;
			if (flag)
			{
				bool flag2 = BanDo != 9101;
				if (flag2)
				{
					bool flag3 = BanDo == 9201;
					if (flag3)
					{
						this.TenSanhTiecCuoi = "圣礼殿";
					}
				}
				else
				{
					this.TenSanhTiecCuoi = "龙赡殿";
				}
			}
			else
			{
				this.TenSanhTiecCuoi = "华婚殿";
			}
			this.kssj = DateTime.Now.AddMinutes(10.0);
			this.ChuanBiBoDemThoiGian = new Timer(60000.0);
			this.ChuanBiBoDemThoiGian.Elapsed += this.ChuanBi_ThoiGianKetThucSuKien;
			this.ChuanBiBoDemThoiGian.Enabled = true;
			this.ChuanBiBoDemThoiGian.AutoReset = true;
			this.ChuanBi_ThoiGianKetThucSuKien(null, null);
			this.ToanBo_KetThucThoiGian = DateTime.Now.AddMinutes(30.0);
			this.HenGioKetThuc4 = new Timer(60000.0);
			this.HenGioKetThuc4.Elapsed += this.ToanBo_ThoiGianKetThucSuKien;
			this.HenGioKetThuc4.Enabled = true;
			this.HenGioKetThuc4.AutoReset = true;
			bool flag4 = this.TanLang.PreliminaryApplicationCeremonyTimer != null;
			if (flag4)
			{
				this.TanLang.PreliminaryApplicationCeremonyTimer.Enabled = false;
				this.TanLang.PreliminaryApplicationCeremonyTimer.Close();
				this.TanLang.PreliminaryApplicationCeremonyTimer.Dispose();
			}
		}

		// Token: 0x0600137A RID: 4986 RVA: 0x001B9A84 File Offset: 0x001B7C84
		public bool WhetherOnline()
		{
			return this.TanLang.Client != null && this.TanLang.Client.Running && this.TanNuong.Client != null && this.TanNuong.Client.Running;
		}

		// Token: 0x0600137B RID: 4987 RVA: 0x001B9AD8 File Offset: 0x001B7CD8
		public void ToanBo_ThoiGianKetThucSuKien(object sender, ElapsedEventArgs e)
		{
			bool flag = (int)this.ToanBo_KetThucThoiGian.Subtract(DateTime.Now).TotalSeconds <= 0;
			if (flag)
			{
				try
				{
					bool flag2 = this.FLD_MAP == 9101;
					if (flag2)
					{
						World.IsTheDragonHallInUse = false;
					}
					else
					{
						bool flag3 = this.FLD_MAP == 9001;
						if (flag3)
						{
							World.IsHuaMarriageHallInUse = false;
						}
						else
						{
							bool flag4 = this.FLD_MAP == 9201;
							if (flag4)
							{
								World.WhetherTheSacramentalHallIsInUse = false;
							}
						}
					}
					bool flag5 = this.HenGioKetThuc4 != null;
					if (flag5)
					{
						this.HenGioKetThuc4.Enabled = false;
						this.HenGioKetThuc4.Close();
						this.HenGioKetThuc4.Dispose();
					}
					Wedding wedding;
					bool flag6 = World.Weddinglist.TryGetValue(this.FLD_MAP, out wedding);
					if (flag6)
					{
						World.Weddinglist.Remove(this.FLD_MAP);
					}
					Form1.WriteLine(1, string.Concat(new string[]
					{
						"[",
						this.TenSanhTiecCuoi,
						"]Wedding全部KetThuc[",
						this.TanLang.UserName,
						"][ ",
						this.TanNuong.UserName,
						"]"
					}));
					this.Dispose();
				}
				catch
				{
					bool flag7 = this.FLD_MAP == 9101;
					if (flag7)
					{
						World.IsTheDragonHallInUse = false;
					}
					else
					{
						bool flag8 = this.FLD_MAP == 9001;
						if (flag8)
						{
							World.IsHuaMarriageHallInUse = false;
						}
						else
						{
							bool flag9 = this.FLD_MAP == 9201;
							if (flag9)
							{
								World.WhetherTheSacramentalHallIsInUse = false;
							}
						}
					}
					bool flag10 = this.HenGioKetThuc4 != null;
					if (flag10)
					{
						this.HenGioKetThuc4.Enabled = false;
						this.HenGioKetThuc4.Close();
						this.HenGioKetThuc4.Dispose();
					}
					Wedding wedding2;
					bool flag11 = World.Weddinglist.TryGetValue(this.FLD_MAP, out wedding2);
					if (flag11)
					{
						World.Weddinglist.Remove(this.FLD_MAP);
					}
					this.Dispose();
				}
				finally
				{
					bool flag12 = this.FLD_MAP == 9101;
					if (flag12)
					{
						World.IsTheDragonHallInUse = false;
					}
					else
					{
						bool flag13 = this.FLD_MAP == 9001;
						if (flag13)
						{
							World.IsHuaMarriageHallInUse = false;
						}
						else
						{
							bool flag14 = this.FLD_MAP == 9201;
							if (flag14)
							{
								World.WhetherTheSacramentalHallIsInUse = false;
							}
						}
					}
					bool flag15 = this.HenGioKetThuc4 != null;
					if (flag15)
					{
						this.HenGioKetThuc4.Enabled = false;
						this.HenGioKetThuc4.Close();
						this.HenGioKetThuc4.Dispose();
					}
					Wedding wedding3;
					bool flag16 = World.Weddinglist.TryGetValue(this.FLD_MAP, out wedding3);
					if (flag16)
					{
						World.Weddinglist.Remove(this.FLD_MAP);
					}
					this.Dispose();
				}
			}
		}

		// Token: 0x0600137C RID: 4988 RVA: 0x001B9DE4 File Offset: 0x001B7FE4
		private void ClearWalkingState(Players play)
		{
			try
			{
				bool addState = play.GetAddState(601101);
				if (addState)
				{
					play.AppendStatusList[601101].ThoiGianKetThucSuKien(0);
				}
				bool addState2 = play.GetAddState(601102);
				if (addState2)
				{
					play.AppendStatusList[601102].ThoiGianKetThucSuKien(0);
				}
				bool addState3 = play.GetAddState(601103);
				if (addState3)
				{
					play.AppendStatusList[601103].ThoiGianKetThucSuKien(0);
				}
				bool addState4 = play.GetAddState(1001101);
				if (addState4)
				{
					play.AppendStatusList[1001101].ThoiGianKetThucSuKien(0);
				}
				bool addState5 = play.GetAddState(1001102);
				if (addState5)
				{
					play.AppendStatusList[1001102].ThoiGianKetThucSuKien(0);
				}
				bool addState6 = play.GetAddState(1001201);
				if (addState6)
				{
					play.AppendStatusList[1001201].ThoiGianKetThucSuKien(0);
				}
				bool addState7 = play.GetAddState(1001202);
				if (addState7)
				{
					play.AppendStatusList[1001202].ThoiGianKetThucSuKien(0);
				}
				bool addState8 = play.GetAddState(1001202);
				if (addState8)
				{
					play.AppendStatusList[1001202].ThoiGianKetThucSuKien(0);
				}
				play.WalkingStatusId = 1;
			}
			catch
			{
			}
		}

		// Token: 0x0600137D RID: 4989 RVA: 0x001B9F68 File Offset: 0x001B8168
		public void ChuanBi_ThoiGianKetThucSuKien(object sender, ElapsedEventArgs e)
		{
			try
			{
				int num = (int)this.kssj.Subtract(DateTime.Now).TotalSeconds;
				bool flag = num <= 0;
				if (flag)
				{
					this.Wedding_Progress = 1;
				}
				this.kssjint = num;
				World.GuiThongBao(string.Concat(new object[]
				{
					(num + 59) / 60,
					"分钟后,",
					this.TanLang.UserName,
					"和",
					this.TanNuong.UserName,
					"将举行隆重Wedding仪式.参加可用命令 !DiDong ",
					this.TenSanhTiecCuoi
				}));
				bool flag2 = this.kssjint <= 0;
				if (flag2)
				{
					bool flag3 = !this.WhetherOnline();
					if (flag3)
					{
						this.ChuanBiBoDemThoiGian.Enabled = false;
						this.ChuanBiBoDemThoiGian.Close();
						this.ChuanBiBoDemThoiGian.Dispose();
						this.kssjgj = DateTime.Now.AddSeconds(9.0);
						this.HenGioKetThuc1 = new Timer(3000.0);
						this.HenGioKetThuc1.Elapsed += this.TimeEndEvent1;
						this.HenGioKetThuc1.Enabled = true;
						this.HenGioKetThuc1.AutoReset = true;
					}
					else
					{
						foreach (Players players in World.allConnectedChars.Values)
						{
							bool flag4 = players.NhanVatToaDo_BanDo == this.FLD_MAP;
							if (flag4)
							{
								this.ClearWalkingState(players);
								players.CoupleTips(74, this.TanLang.UserName, this.TanNuong.UserName);
							}
						}
						bool flag5 = this.FLD_MAP == 9201;
						if (flag5)
						{
							this.TanLang.Mobile(-59f, 53f, 15f, 9201, 0);
							this.TanNuong.Mobile(-48f, -104f, 15f, 9201, 0);
						}
						else
						{
							bool flag6 = this.FLD_MAP == 9101;
							if (flag6)
							{
								this.TanLang.Mobile(5f, -170f, 15f, 9101, 0);
								this.TanNuong.Mobile(-5f, 137f, 15f, 9101, 0);
							}
							else
							{
								bool flag7 = this.FLD_MAP == 9001;
								if (flag7)
								{
									this.TanLang.Mobile(-10f, 33f, 15f, 9001, 0);
									this.TanNuong.Mobile(10f, -101f, 15f, 9001, 0);
								}
							}
						}
						int num2 = 100;
						bool flag8 = this.FLD_MAP == 9001 || this.FLD_MAP == 9101;
						if (flag8)
						{
							num2 = 80;
						}
						this.TanLang.HeThongNhacNho("Buổi lễ chính thức bắt đầu. Vui lòng dừng plug-in trong lễ cưới và không sử dụng chuột và bàn phím.", 6, "Ông già dưới trăng");
						this.TanNuong.HeThongNhacNho("Buổi lễ chính thức bắt đầu.Vui lòng dừng các plug -in trong lễ cưới và không sử dụng chuột hoặc bàn phím.", 6, "Ông già dưới trăng");
						this.Wedding_Progress = 1;
						this.ChuanBiBoDemThoiGian.Enabled = false;
						this.ChuanBiBoDemThoiGian.Close();
						this.ChuanBiBoDemThoiGian.Dispose();
						this.kssjgj = DateTime.Now.AddSeconds((double)num2);
						this.BatDauHenGio = new Timer(5000.0);
						this.BatDauHenGio.Elapsed += this.BatDau_ThoiGianKetThucSuKien;
						this.BatDauHenGio.Enabled = true;
						this.BatDauHenGio.AutoReset = true;
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x0600137E RID: 4990 RVA: 0x001BA364 File Offset: 0x001B8564
		public void BatDau_ThoiGianKetThucSuKien(object sender, ElapsedEventArgs e)
		{
			try
			{
				bool flag = (int)this.kssjgj.Subtract(DateTime.Now).TotalSeconds <= 0;
				if (flag)
				{
					bool flag2 = !this.WhetherOnline();
					if (flag2)
					{
						this.BatDauHenGio.Enabled = false;
						this.BatDauHenGio.Close();
						this.BatDauHenGio.Dispose();
						this.kssjgj = DateTime.Now.AddSeconds(9.0);
						this.HenGioKetThuc1 = new Timer(3000.0);
						this.HenGioKetThuc1.Elapsed += this.TimeEndEvent1;
						this.HenGioKetThuc1.Enabled = true;
						this.HenGioKetThuc1.AutoReset = true;
					}
					else
					{
						this.Wedding_Progress = 2;
						foreach (Players players in World.allConnectedChars.Values)
						{
							bool flag3 = players.NhanVatToaDo_BanDo == this.FLD_MAP;
							if (flag3)
							{
								this.ClearWalkingState(players);
								players.CoupleTips(75, this.TanLang.UserName, this.TanNuong.UserName);
							}
						}
						int num = 30;
						bool flag4 = this.FLD_MAP == 9101;
						if (flag4)
						{
							num = 35;
						}
						else
						{
							bool flag5 = this.FLD_MAP == 9001;
							if (flag5)
							{
								num = 30;
							}
						}
						this.BatDauHenGio.Enabled = false;
						this.BatDauHenGio.Close();
						this.BatDauHenGio.Dispose();
						this.kssjgj = DateTime.Now.AddSeconds((double)num);
						this.TanNuongBatDau_DemThoiGian = new Timer(3000.0);
						this.TanNuongBatDau_DemThoiGian.Elapsed += this.TanNuongRaTran_ThoiGianKetThucSuKien;
						this.TanNuongBatDau_DemThoiGian.Enabled = true;
						this.TanNuongBatDau_DemThoiGian.AutoReset = true;
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x0600137F RID: 4991 RVA: 0x001BA5B0 File Offset: 0x001B87B0
		public void TanNuongRaTran_ThoiGianKetThucSuKien(object sender, ElapsedEventArgs e)
		{
			try
			{
				bool flag = (int)this.kssjgj.Subtract(DateTime.Now).TotalSeconds <= 0;
				if (flag)
				{
					bool flag2 = !this.WhetherOnline();
					if (flag2)
					{
						this.TanNuongBatDau_DemThoiGian.Enabled = false;
						this.TanNuongBatDau_DemThoiGian.Close();
						this.TanNuongBatDau_DemThoiGian.Dispose();
						this.kssjgj = DateTime.Now.AddSeconds(9.0);
						this.HenGioKetThuc1 = new Timer(3000.0);
						this.HenGioKetThuc1.Elapsed += this.TimeEndEvent1;
						this.HenGioKetThuc1.Enabled = true;
						this.HenGioKetThuc1.AutoReset = true;
					}
					else
					{
						this.Wedding_Progress = 3;
						foreach (Players players in World.allConnectedChars.Values)
						{
							bool flag3 = players.NhanVatToaDo_BanDo == this.FLD_MAP;
							if (flag3)
							{
								this.ClearWalkingState(players);
								players.CoupleTips(76, this.TanLang.UserName, this.TanNuong.UserName);
							}
						}
						this.TanNuongBatDau_DemThoiGian.Enabled = false;
						this.TanNuongBatDau_DemThoiGian.Close();
						this.TanNuongBatDau_DemThoiGian.Dispose();
						this.kssjgj = DateTime.Now.AddSeconds(60.0);
						this.BoDemThoiGianPhatBieu = new Timer(3000.0);
						this.BoDemThoiGianPhatBieu.Elapsed += this.DoiLoiChaoMung_ThoiGianKetThucSuKien;
						this.BoDemThoiGianPhatBieu.Enabled = true;
						this.BoDemThoiGianPhatBieu.AutoReset = true;
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06001380 RID: 4992 RVA: 0x001BA7C8 File Offset: 0x001B89C8
		public void DoiLoiChaoMung_ThoiGianKetThucSuKien(object sender, ElapsedEventArgs e)
		{
			try
			{
				bool flag = (int)this.kssjgj.Subtract(DateTime.Now).TotalSeconds <= 0;
				if (flag)
				{
					bool flag2 = !this.WhetherOnline();
					if (flag2)
					{
						this.BoDemThoiGianPhatBieu.Enabled = false;
						this.BoDemThoiGianPhatBieu.Close();
						this.BoDemThoiGianPhatBieu.Dispose();
						this.kssjgj = DateTime.Now.AddSeconds(9.0);
						this.HenGioKetThuc1 = new Timer(3000.0);
						this.HenGioKetThuc1.Elapsed += this.TimeEndEvent1;
						this.HenGioKetThuc1.Enabled = true;
						this.HenGioKetThuc1.AutoReset = true;
					}
					else
					{
						this.Wedding_Progress = 4;
						foreach (Players players in World.allConnectedChars.Values)
						{
							bool flag3 = players.NhanVatToaDo_BanDo == this.FLD_MAP;
							if (flag3)
							{
								this.ClearWalkingState(players);
								players.CoupleTips(77, this.TanLang.UserName, this.TanNuong.UserName, 1);
							}
						}
						this.BoDemThoiGianPhatBieu.Enabled = false;
						this.BoDemThoiGianPhatBieu.Close();
						this.BoDemThoiGianPhatBieu.Dispose();
						this.kssjgj = DateTime.Now.AddSeconds(60.0);
						this.DatCauHoi_TanLang_DemThoiGian = new Timer(1000.0);
						this.DatCauHoi_TanLang_DemThoiGian.Elapsed += this.DatCauHoiTanLang_ThoiGianKetThucSuKien;
						this.DatCauHoi_TanLang_DemThoiGian.Enabled = true;
						this.DatCauHoi_TanLang_DemThoiGian.AutoReset = true;
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06001381 RID: 4993 RVA: 0x001BA9E4 File Offset: 0x001B8BE4
		public void DatCauHoiTanLang_ThoiGianKetThucSuKien(object sender, ElapsedEventArgs e)
		{
			try
			{
				bool flag = !this.WhetherOnline();
				if (flag)
				{
					this.DatCauHoi_TanLang_DemThoiGian.Enabled = false;
					this.DatCauHoi_TanLang_DemThoiGian.Close();
					this.DatCauHoi_TanLang_DemThoiGian.Dispose();
					this.kssjgj = DateTime.Now.AddSeconds(9.0);
					this.HenGioKetThuc1 = new Timer(3000.0);
					this.HenGioKetThuc1.Elapsed += this.TimeEndEvent1;
					this.HenGioKetThuc1.Enabled = true;
					this.HenGioKetThuc1.AutoReset = true;
				}
				else
				{
					bool flag2 = this.TanLang.HonNhan_NguoiDat_CauHoiDapAn == 1;
					if (flag2)
					{
						this.Wedding_Progress = 5;
						foreach (Players players in World.allConnectedChars.Values)
						{
							bool flag3 = players.NhanVatToaDo_BanDo == this.FLD_MAP;
							if (flag3)
							{
								this.ClearWalkingState(players);
								players.CoupleTips(77, this.TanLang.UserName, this.TanNuong.UserName, 2);
							}
						}
						this.DatCauHoi_TanLang_DemThoiGian.Enabled = false;
						this.DatCauHoi_TanLang_DemThoiGian.Close();
						this.DatCauHoi_TanLang_DemThoiGian.Dispose();
						this.kssjgj = DateTime.Now.AddSeconds(60.0);
						this.DatCauHoi_TanNuong_DemThoiGian = new Timer(1000.0);
						this.DatCauHoi_TanNuong_DemThoiGian.Elapsed += this.DatCauHoiTanNuong_ThoiGianKetThucSuKien;
						this.DatCauHoi_TanNuong_DemThoiGian.Enabled = true;
						this.DatCauHoi_TanNuong_DemThoiGian.AutoReset = true;
					}
					else
					{
						bool flag4 = this.TanLang.HonNhan_NguoiDat_CauHoiDapAn == 0;
						if (flag4)
						{
							this.Wedding_Progress = 11;
							foreach (Players players2 in World.allConnectedChars.Values)
							{
								bool flag5 = players2.NhanVatToaDo_BanDo == this.FLD_MAP;
								if (flag5)
								{
									this.ClearWalkingState(players2);
									players2.CoupleTips(83, this.TanLang.UserName, this.TanNuong.UserName);
								}
							}
							this.DatCauHoi_TanLang_DemThoiGian.Enabled = false;
							this.DatCauHoi_TanLang_DemThoiGian.Close();
							this.DatCauHoi_TanLang_DemThoiGian.Dispose();
							this.kssjgj = DateTime.Now.AddSeconds(60.0);
							this.HenGioKetThuc3 = new Timer(3000.0);
							this.HenGioKetThuc3.Elapsed += this.ThoiGianKetThucSuKien3;
							this.HenGioKetThuc3.Enabled = true;
							this.HenGioKetThuc3.AutoReset = true;
						}
						else
						{
							bool flag6 = (int)this.kssjgj.Subtract(DateTime.Now).TotalSeconds <= 0;
							if (flag6)
							{
								bool flag7 = this.TanLang.HonNhan_NguoiDat_CauHoiDapAn == 2;
								if (flag7)
								{
									foreach (Players players3 in World.allConnectedChars.Values)
									{
										bool flag8 = players3.NhanVatToaDo_BanDo == this.FLD_MAP;
										if (flag8)
										{
											this.ClearWalkingState(players3);
											players3.CoupleTips(77, this.TanLang.UserName, this.TanNuong.UserName, 2);
										}
									}
									this.DatCauHoi_TanLang_DemThoiGian.Enabled = false;
									this.DatCauHoi_TanLang_DemThoiGian.Close();
									this.DatCauHoi_TanLang_DemThoiGian.Dispose();
									this.kssjgj = DateTime.Now.AddSeconds(60.0);
									this.DatCauHoi_TanNuong_DemThoiGian = new Timer(1000.0);
									this.DatCauHoi_TanNuong_DemThoiGian.Elapsed += this.DatCauHoiTanNuong_ThoiGianKetThucSuKien;
									this.DatCauHoi_TanNuong_DemThoiGian.Enabled = true;
									this.DatCauHoi_TanNuong_DemThoiGian.AutoReset = true;
								}
								else
								{
									this.Wedding_Progress = 11;
									foreach (Players players4 in World.allConnectedChars.Values)
									{
										bool flag9 = players4.NhanVatToaDo_BanDo == this.FLD_MAP;
										if (flag9)
										{
											this.ClearWalkingState(players4);
											players4.CoupleTips(83, this.TanLang.UserName, this.TanNuong.UserName);
										}
									}
									this.DatCauHoi_TanNuong_DemThoiGian.Enabled = false;
									this.DatCauHoi_TanNuong_DemThoiGian.Close();
									this.DatCauHoi_TanNuong_DemThoiGian.Dispose();
									this.kssjgj = DateTime.Now.AddSeconds(60.0);
									this.HenGioKetThuc3 = new Timer(3000.0);
									this.HenGioKetThuc3.Elapsed += this.ThoiGianKetThucSuKien3;
									this.HenGioKetThuc3.Enabled = true;
									this.HenGioKetThuc3.AutoReset = true;
								}
							}
						}
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06001382 RID: 4994 RVA: 0x001BAFA8 File Offset: 0x001B91A8
		public void DatCauHoiTanNuong_ThoiGianKetThucSuKien(object sender, ElapsedEventArgs e)
		{
			try
			{
				bool flag = !this.WhetherOnline();
				if (flag)
				{
					this.DatCauHoi_TanNuong_DemThoiGian.Enabled = false;
					this.DatCauHoi_TanNuong_DemThoiGian.Close();
					this.DatCauHoi_TanNuong_DemThoiGian.Dispose();
					this.kssjgj = DateTime.Now.AddSeconds(9.0);
					this.HenGioKetThuc1 = new Timer(3000.0);
					this.HenGioKetThuc1.Elapsed += this.TimeEndEvent1;
					this.HenGioKetThuc1.Enabled = true;
					this.HenGioKetThuc1.AutoReset = true;
				}
				else
				{
					bool flag2 = this.TanNuong.HonNhan_NguoiDat_CauHoiDapAn == 1;
					if (flag2)
					{
						this.Wedding_Progress = 6;
						foreach (Players players in World.allConnectedChars.Values)
						{
							bool flag3 = players.NhanVatToaDo_BanDo == this.FLD_MAP;
							if (flag3)
							{
								this.ClearWalkingState(players);
								players.CoupleTips(78, this.TanLang.UserName, this.TanNuong.UserName);
								bool addState = players.GetAddState(242);
								if (addState)
								{
									players.AppendStatusList[242].ThoiGianKetThucSuKien(0);
								}
								X_Them_Vao_Trang_Thai_Loai x_Them_Vao_Trang_Thai_Loai = new X_Them_Vao_Trang_Thai_Loai(players, 3600000, 242, 0, 0);
								players.AppendStatusList.Add(242, x_Them_Vao_Trang_Thai_Loai);
								players.StatusEffect(242, 1, 1, 3600000);
								players.FLD_NhanVat_ThemVao_CongKich += 15;
								players.FLD_NhanVat_ThemVao_PhongNgu += 15;
								players.CharactersToAddMax_HP += 300;
								players.CharactersToAddMax_MP += 300;
								players.FLD_NhanVat_ThemVao_PhanTramKinhNghiem += 0.2;
								players.FLD_KetHonLeVat_ThemVaoThuocTinhThach = 1;
								players.UpdateMartialArtsAndStatus();
								players.CapNhat_HP_MP_SP();
							}
						}
						this.BatPhat_Wedding_PhanThuong();
						this.TanLang.UpdateCharacterData(this.TanLang);
						this.TanNuong.UpdateCharacterData(this.TanNuong);
						this.TanNuong.UpdateBroadcastCharacterData();
						this.TanLang.UpdateBroadcastCharacterData();
						this.DatCauHoi_TanNuong_DemThoiGian.Enabled = false;
						this.DatCauHoi_TanNuong_DemThoiGian.Close();
						this.DatCauHoi_TanNuong_DemThoiGian.Dispose();
						this.kssjgj = DateTime.Now.AddSeconds(25.0);
						this.TraLoiKetQua_MayDemThoiGian = new Timer(3000.0);
						this.TraLoiKetQua_MayDemThoiGian.Elapsed += this.TraLoiCauHoi_ThoiGianKetThucSuKien;
						this.TraLoiKetQua_MayDemThoiGian.Enabled = true;
						this.TraLoiKetQua_MayDemThoiGian.AutoReset = true;
					}
					else
					{
						bool flag4 = this.TanNuong.HonNhan_NguoiDat_CauHoiDapAn == 0;
						if (flag4)
						{
							this.Wedding_Progress = 11;
							foreach (Players players2 in World.allConnectedChars.Values)
							{
								bool flag5 = players2.NhanVatToaDo_BanDo == this.FLD_MAP;
								if (flag5)
								{
									this.ClearWalkingState(players2);
									players2.CoupleTips(83, this.TanLang.UserName, this.TanNuong.UserName);
								}
							}
							this.DatCauHoi_TanNuong_DemThoiGian.Enabled = false;
							this.DatCauHoi_TanNuong_DemThoiGian.Close();
							this.DatCauHoi_TanNuong_DemThoiGian.Dispose();
							this.kssjgj = DateTime.Now.AddSeconds(60.0);
							this.HenGioKetThuc3 = new Timer(3000.0);
							this.HenGioKetThuc3.Elapsed += this.ThoiGianKetThucSuKien3;
							this.HenGioKetThuc3.Enabled = true;
							this.HenGioKetThuc3.AutoReset = true;
						}
						else
						{
							bool flag6 = (int)this.kssjgj.Subtract(DateTime.Now).TotalSeconds <= 0;
							if (flag6)
							{
								bool flag7 = this.TanNuong.HonNhan_NguoiDat_CauHoiDapAn == 2;
								if (flag7)
								{
									foreach (Players players3 in World.allConnectedChars.Values)
									{
										bool flag8 = players3.NhanVatToaDo_BanDo == this.FLD_MAP;
										if (flag8)
										{
											this.ClearWalkingState(players3);
											players3.CoupleTips(78, this.TanLang.UserName, this.TanNuong.UserName);
										}
									}
									this.BatPhat_Wedding_PhanThuong();
									this.DatCauHoi_TanNuong_DemThoiGian.Enabled = false;
									this.DatCauHoi_TanNuong_DemThoiGian.Close();
									this.DatCauHoi_TanNuong_DemThoiGian.Dispose();
									this.kssjgj = DateTime.Now.AddSeconds(25.0);
									this.TraLoiKetQua_MayDemThoiGian = new Timer(3000.0);
									this.TraLoiKetQua_MayDemThoiGian.Elapsed += this.TraLoiCauHoi_ThoiGianKetThucSuKien;
									this.TraLoiKetQua_MayDemThoiGian.Enabled = true;
									this.TraLoiKetQua_MayDemThoiGian.AutoReset = true;
								}
								else
								{
									this.Wedding_Progress = 11;
									foreach (Players players4 in World.allConnectedChars.Values)
									{
										bool flag9 = players4.NhanVatToaDo_BanDo == this.FLD_MAP;
										if (flag9)
										{
											this.ClearWalkingState(players4);
											players4.CoupleTips(83, this.TanLang.UserName, this.TanNuong.UserName);
										}
									}
									this.DatCauHoi_TanNuong_DemThoiGian.Enabled = false;
									this.DatCauHoi_TanNuong_DemThoiGian.Close();
									this.DatCauHoi_TanNuong_DemThoiGian.Dispose();
									this.kssjgj = DateTime.Now.AddSeconds(60.0);
									this.HenGioKetThuc3 = new Timer(3000.0);
									this.HenGioKetThuc3.Elapsed += this.ThoiGianKetThucSuKien3;
									this.HenGioKetThuc3.Enabled = true;
									this.HenGioKetThuc3.AutoReset = true;
								}
							}
						}
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06001383 RID: 4995 RVA: 0x001BB6A0 File Offset: 0x001B98A0
		public void TraLoiCauHoi_ThoiGianKetThucSuKien(object sender, ElapsedEventArgs e)
		{
			try
			{
				bool flag = (int)this.kssjgj.Subtract(DateTime.Now).TotalSeconds <= 0;
				if (flag)
				{
					bool flag2 = !this.WhetherOnline();
					if (flag2)
					{
						this.TraLoiKetQua_MayDemThoiGian.Enabled = false;
						this.TraLoiKetQua_MayDemThoiGian.Close();
						this.TraLoiKetQua_MayDemThoiGian.Dispose();
						this.kssjgj = DateTime.Now.AddSeconds(9.0);
						this.HenGioKetThuc1 = new Timer(3000.0);
						this.HenGioKetThuc1.Elapsed += this.TimeEndEvent1;
						this.HenGioKetThuc1.Enabled = true;
						this.HenGioKetThuc1.AutoReset = true;
					}
					else
					{
						this.Wedding_Progress = 7;
						foreach (Players players in World.allConnectedChars.Values)
						{
							bool flag3 = players.NhanVatToaDo_BanDo == this.FLD_MAP;
							if (flag3)
							{
								this.ClearWalkingState(players);
								players.CoupleTips(79, this.TanLang.UserName, this.TanNuong.UserName);
							}
						}
						this.TraLoiKetQua_MayDemThoiGian.Enabled = false;
						this.TraLoiKetQua_MayDemThoiGian.Close();
						this.TraLoiKetQua_MayDemThoiGian.Dispose();
						this.kssjgj = DateTime.Now.AddSeconds(10.0);
						this.TraDoiNhanChoNhau_MayDemThoiGian = new Timer(1000.0);
						this.TraDoiNhanChoNhau_MayDemThoiGian.Elapsed += this.TraoDoiNhanCuoi_ThoiGianKetThucSuKien;
						this.TraDoiNhanChoNhau_MayDemThoiGian.Enabled = true;
						this.TraDoiNhanChoNhau_MayDemThoiGian.AutoReset = true;
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06001384 RID: 4996 RVA: 0x001BB8B8 File Offset: 0x001B9AB8
		public void TraoDoiNhanCuoi_ThoiGianKetThucSuKien(object sender, ElapsedEventArgs e)
		{
			try
			{
				bool flag = (int)this.kssjgj.Subtract(DateTime.Now).TotalSeconds <= 0;
				if (flag)
				{
					bool flag2 = !this.WhetherOnline();
					if (flag2)
					{
						this.TraDoiNhanChoNhau_MayDemThoiGian.Enabled = false;
						this.TraDoiNhanChoNhau_MayDemThoiGian.Close();
						this.TraDoiNhanChoNhau_MayDemThoiGian.Dispose();
						this.kssjgj = DateTime.Now.AddSeconds(9.0);
						this.HenGioKetThuc1 = new Timer(3000.0);
						this.HenGioKetThuc1.Elapsed += this.TimeEndEvent1;
						this.HenGioKetThuc1.Enabled = true;
						this.HenGioKetThuc1.AutoReset = true;
					}
					else
					{
						this.Wedding_Progress = 8;
						foreach (Players players in World.allConnectedChars.Values)
						{
							bool flag3 = players.NhanVatToaDo_BanDo == this.FLD_MAP;
							if (flag3)
							{
								this.ClearWalkingState(players);
								players.CoupleTips(80, this.TanLang.UserName, this.TanNuong.UserName);
							}
						}
						this.TraDoiNhanChoNhau_MayDemThoiGian.Enabled = false;
						this.TraDoiNhanChoNhau_MayDemThoiGian.Close();
						this.TraDoiNhanChoNhau_MayDemThoiGian.Dispose();
						this.kssjgj = DateTime.Now.AddSeconds(10.0);
						this.CamOnQuyKhach_MayDemThoiGian = new Timer(1000.0);
						this.CamOnQuyKhach_MayDemThoiGian.Elapsed += this.TaOnQuyKhach_ThoiGianKetThucSuKien;
						this.CamOnQuyKhach_MayDemThoiGian.Enabled = true;
						this.CamOnQuyKhach_MayDemThoiGian.AutoReset = true;
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06001385 RID: 4997 RVA: 0x001BBAD0 File Offset: 0x001B9CD0
		public void TaOnQuyKhach_ThoiGianKetThucSuKien(object sender, ElapsedEventArgs e)
		{
			try
			{
				bool flag = (int)this.kssjgj.Subtract(DateTime.Now).TotalSeconds <= 0;
				if (flag)
				{
					bool flag2 = !this.WhetherOnline();
					if (flag2)
					{
						this.CamOnQuyKhach_MayDemThoiGian.Enabled = false;
						this.CamOnQuyKhach_MayDemThoiGian.Close();
						this.CamOnQuyKhach_MayDemThoiGian.Dispose();
						this.kssjgj = DateTime.Now.AddSeconds(9.0);
						this.HenGioKetThuc1 = new Timer(3000.0);
						this.HenGioKetThuc1.Elapsed += this.TimeEndEvent1;
						this.HenGioKetThuc1.Enabled = true;
						this.HenGioKetThuc1.AutoReset = true;
					}
					else
					{
						this.Wedding_Progress = 9;
						foreach (Players players in World.allConnectedChars.Values)
						{
							bool flag3 = players.NhanVatToaDo_BanDo == this.FLD_MAP;
							if (flag3)
							{
								this.ClearWalkingState(players);
								players.CoupleTips(81, this.TanLang.UserName, this.TanNuong.UserName);
							}
						}
						int num = 30;
						bool flag4 = this.FLD_MAP == 9101;
						if (flag4)
						{
							num = 35;
						}
						this.CamOnQuyKhach_MayDemThoiGian.Enabled = false;
						this.CamOnQuyKhach_MayDemThoiGian.Close();
						this.CamOnQuyKhach_MayDemThoiGian.Dispose();
						this.kssjgj = DateTime.Now.AddSeconds((double)num);
						this.HenGioKetThuc1 = new Timer(3000.0);
						this.HenGioKetThuc1.Elapsed += this.TimeEndEvent1;
						this.HenGioKetThuc1.Enabled = true;
						this.HenGioKetThuc1.AutoReset = true;
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06001386 RID: 4998 RVA: 0x001BBD00 File Offset: 0x001B9F00
		public void TimeEndEvent1(object sender, ElapsedEventArgs e)
		{
			try
			{
				bool flag = (int)this.kssjgj.Subtract(DateTime.Now).TotalSeconds <= 0;
				if (flag)
				{
					this.Wedding_Progress = 10;
					foreach (Players players in World.allConnectedChars.Values)
					{
						bool flag2 = players.NhanVatToaDo_BanDo == this.FLD_MAP;
						if (flag2)
						{
							this.ClearWalkingState(players);
							players.CoupleTips(82, this.TanLang.UserName, this.TanNuong.UserName);
						}
					}
					this.HenGioKetThuc1.Enabled = false;
					this.HenGioKetThuc1.Close();
					this.HenGioKetThuc1.Dispose();
					this.kssjgj = DateTime.Now.AddMinutes(2.0);
					this.HenGioKetThuc2 = new Timer(5000.0);
					this.HenGioKetThuc2.Elapsed += this.ThoiGianKetThucSuKien2;
					this.HenGioKetThuc2.Enabled = true;
					this.HenGioKetThuc2.AutoReset = true;
				}
			}
			catch
			{
			}
		}

		// Token: 0x06001387 RID: 4999 RVA: 0x001BBE74 File Offset: 0x001BA074
		public void ThoiGianKetThucSuKien2(object sender, ElapsedEventArgs e)
		{
			try
			{
				bool flag = (int)this.kssjgj.Subtract(DateTime.Now).TotalSeconds <= 0;
				if (flag)
				{
					this.Wedding_Progress = 11;
					this.HenGioKetThuc2.Enabled = false;
					this.HenGioKetThuc2.Close();
					this.HenGioKetThuc2.Dispose();
					this.Dispose();
				}
			}
			catch
			{
			}
		}

		// Token: 0x06001388 RID: 5000 RVA: 0x001BBEF4 File Offset: 0x001BA0F4
		public void ThoiGianKetThucSuKien3(object sender, ElapsedEventArgs e)
		{
			try
			{
				this.HenGioKetThuc3.Enabled = false;
				this.HenGioKetThuc3.Close();
				this.HenGioKetThuc3.Dispose();
				this.Dispose();
			}
			catch
			{
			}
		}

		// Token: 0x06001389 RID: 5001 RVA: 0x001BBF48 File Offset: 0x001BA148
		public void BatPhat_Wedding_PhanThuong()
		{
			try
			{
				X_Vat_Pham_Loai packagedItems = this.TanLang.GetPackagedItems(1000000416);
				bool flag = packagedItems != null;
				if (flag)
				{
					this.TanLang.SubtractItems(packagedItems.VatPhamViTri, 1);
				}
				X_Vat_Pham_Loai packagedItems2 = this.TanNuong.GetPackagedItems(1000000416);
				bool flag2 = packagedItems2 != null;
				if (flag2)
				{
					this.TanNuong.SubtractItems(packagedItems2.VatPhamViTri, 1);
				}
				int num = this.TanLang.Find_Package_Empty(this.TanLang);
				bool flag3 = num != -1;
				if (flag3)
				{
					this.TanLang.AddItems(Buffer.GetBytes(RxjhClass.GetDBItmeId()), Buffer.GetBytes(1000000415), num, Buffer.GetBytes(1), new byte[56]);
				}
				int num2 = this.TanLang.Find_Package_Empty(this.TanLang);
				bool flag4 = num2 != -1;
				if (flag4)
				{
					this.TanLang.AddItems(Buffer.GetBytes(RxjhClass.GetDBItmeId()), Buffer.GetBytes(1000000200), num2, Buffer.GetBytes(1), new byte[56]);
				}
				int num3 = this.TanLang.Find_Package_Empty(this.TanLang);
				bool flag5 = num3 != -1;
				if (flag5)
				{
					this.TanLang.AddItems(Buffer.GetBytes(RxjhClass.GetDBItmeId()), Buffer.GetBytes(1000000213), num3, Buffer.GetBytes(1), new byte[56]);
				}
				int num4 = this.TanNuong.Find_Package_Empty(this.TanNuong);
				bool flag6 = num4 != -1;
				if (flag6)
				{
					this.TanNuong.AddItems(Buffer.GetBytes(RxjhClass.GetDBItmeId()), Buffer.GetBytes(1000000415), num4, Buffer.GetBytes(1), new byte[56]);
				}
				int num5 = this.TanNuong.Find_Package_Empty(this.TanNuong);
				bool flag7 = num5 != -1;
				if (flag7)
				{
					this.TanNuong.AddItems(Buffer.GetBytes(RxjhClass.GetDBItmeId()), Buffer.GetBytes(1000000200), num5, Buffer.GetBytes(1), new byte[56]);
				}
				int num6 = this.TanNuong.Find_Package_Empty(this.TanNuong);
				bool flag8 = num6 != -1;
				if (flag8)
				{
					this.TanNuong.AddItems(Buffer.GetBytes(RxjhClass.GetDBItmeId()), Buffer.GetBytes(1000000213), num6, Buffer.GetBytes(1), new byte[56]);
				}
				DateTime now = DateTime.Now;
				this.TanLang.FLD_NgayKiNiemKetHon = now;
				this.TanNuong.FLD_NgayKiNiemKetHon = now;
				this.TanLang.WhetherMarried = 1;
				this.TanNuong.WhetherMarried = 1;
				this.TanLang.NhanCuoiKhacChu = this.TanNuong.UserName + ",我爱你一生一世!!!";
				this.TanNuong.NhanCuoiKhacChu = this.TanLang.UserName + ",我爱你一生一世!!!";
			}
			catch
			{
			}
		}

		// Token: 0x0600138A RID: 5002 RVA: 0x001BC23C File Offset: 0x001BA43C
		public void Dispose()
		{
			try
			{
				this.Wedding_Progress = 0;
				this.TanLang.WeddingMap = 0;
				this.TanLang.WeddingAdmissionTicket = 0;
				this.TanLang.WeddingPattern = 0;
				this.TanNuong.WeddingMap = 0;
				this.TanNuong.WeddingAdmissionTicket = 0;
				this.TanNuong.WeddingPattern = 0;
				bool flag = this.ChuanBiBoDemThoiGian != null;
				if (flag)
				{
					this.ChuanBiBoDemThoiGian.Enabled = false;
					this.ChuanBiBoDemThoiGian.Close();
					this.ChuanBiBoDemThoiGian.Dispose();
				}
				bool flag2 = this.BatDauHenGio != null;
				if (flag2)
				{
					this.BatDauHenGio.Enabled = false;
					this.BatDauHenGio.Close();
					this.BatDauHenGio.Dispose();
				}
				bool flag3 = this.TanNuongBatDau_DemThoiGian != null;
				if (flag3)
				{
					this.TanNuongBatDau_DemThoiGian.Enabled = false;
					this.TanNuongBatDau_DemThoiGian.Close();
					this.TanNuongBatDau_DemThoiGian.Dispose();
				}
				bool flag4 = this.BoDemThoiGianPhatBieu != null;
				if (flag4)
				{
					this.BoDemThoiGianPhatBieu.Enabled = false;
					this.BoDemThoiGianPhatBieu.Close();
					this.BoDemThoiGianPhatBieu.Dispose();
				}
				bool flag5 = this.DatCauHoi_TanNuong_DemThoiGian != null;
				if (flag5)
				{
					this.DatCauHoi_TanNuong_DemThoiGian.Enabled = false;
					this.DatCauHoi_TanNuong_DemThoiGian.Close();
					this.DatCauHoi_TanNuong_DemThoiGian.Dispose();
				}
				bool flag6 = this.DatCauHoi_TanLang_DemThoiGian != null;
				if (flag6)
				{
					this.DatCauHoi_TanLang_DemThoiGian.Enabled = false;
					this.DatCauHoi_TanLang_DemThoiGian.Close();
					this.DatCauHoi_TanLang_DemThoiGian.Dispose();
				}
				bool flag7 = this.TraLoiKetQua_MayDemThoiGian != null;
				if (flag7)
				{
					this.TraLoiKetQua_MayDemThoiGian.Enabled = false;
					this.TraLoiKetQua_MayDemThoiGian.Close();
					this.TraLoiKetQua_MayDemThoiGian.Dispose();
				}
				bool flag8 = this.TraDoiNhanChoNhau_MayDemThoiGian != null;
				if (flag8)
				{
					this.TraDoiNhanChoNhau_MayDemThoiGian.Enabled = false;
					this.TraDoiNhanChoNhau_MayDemThoiGian.Close();
					this.TraDoiNhanChoNhau_MayDemThoiGian.Dispose();
				}
				bool flag9 = this.CamOnQuyKhach_MayDemThoiGian != null;
				if (flag9)
				{
					this.CamOnQuyKhach_MayDemThoiGian.Enabled = false;
					this.CamOnQuyKhach_MayDemThoiGian.Close();
					this.CamOnQuyKhach_MayDemThoiGian.Dispose();
				}
				bool flag10 = this.HenGioKetThuc1 != null;
				if (flag10)
				{
					this.HenGioKetThuc1.Enabled = false;
					this.HenGioKetThuc1.Close();
					this.HenGioKetThuc1.Dispose();
				}
				bool flag11 = this.HenGioKetThuc2 != null;
				if (flag11)
				{
					this.HenGioKetThuc2.Enabled = false;
					this.HenGioKetThuc2.Close();
					this.HenGioKetThuc2.Dispose();
				}
				bool flag12 = this.HenGioKetThuc3 != null;
				if (flag12)
				{
					this.HenGioKetThuc3.Enabled = false;
					this.HenGioKetThuc3.Close();
					this.HenGioKetThuc3.Dispose();
				}
				Wedding wedding;
				bool flag13 = World.Weddinglist.TryGetValue(this.FLD_MAP, out wedding);
				if (flag13)
				{
					World.Weddinglist.Remove(this.FLD_MAP);
				}
				foreach (Players players in World.allConnectedChars.Values)
				{
					int num = RNG.Next(1, 30);
					bool flag14 = players.NhanVatToaDo_BanDo == this.FLD_MAP;
					if (flag14)
					{
						int num2 = RNG.Next(1, 30);
						players.Mobile((float)num, (float)num2, 15f, 101, 0);
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x04000C79 RID: 3193
		private string TenSanhTiecCuoi = string.Empty;

		// Token: 0x04000C7A RID: 3194
		private Players TanLang;

		// Token: 0x04000C7B RID: 3195
		private Players TanNuong;

		// Token: 0x04000C7C RID: 3196
		private DateTime kssj;

		// Token: 0x04000C7D RID: 3197
		private DateTime kssjgj;

		// Token: 0x04000C7E RID: 3198
		private DateTime ToanBo_KetThucThoiGian;

		// Token: 0x04000C7F RID: 3199
		private int kssjint;

		// Token: 0x04000C80 RID: 3200
		public int FLD_MAP;

		// Token: 0x04000C81 RID: 3201
		public int WeddingPattern;

		// Token: 0x04000C82 RID: 3202
		public int Wedding_Progress;

		// Token: 0x04000C83 RID: 3203
		private Timer ChuanBiBoDemThoiGian;

		// Token: 0x04000C84 RID: 3204
		private Timer BatDauHenGio;

		// Token: 0x04000C85 RID: 3205
		private Timer TanNuongBatDau_DemThoiGian;

		// Token: 0x04000C86 RID: 3206
		private Timer BoDemThoiGianPhatBieu;

		// Token: 0x04000C87 RID: 3207
		private Timer DatCauHoi_TanNuong_DemThoiGian;

		// Token: 0x04000C88 RID: 3208
		private Timer DatCauHoi_TanLang_DemThoiGian;

		// Token: 0x04000C89 RID: 3209
		private Timer TraLoiKetQua_MayDemThoiGian;

		// Token: 0x04000C8A RID: 3210
		private Timer TraDoiNhanChoNhau_MayDemThoiGian;

		// Token: 0x04000C8B RID: 3211
		private Timer CamOnQuyKhach_MayDemThoiGian;

		// Token: 0x04000C8C RID: 3212
		private Timer HenGioKetThuc1;

		// Token: 0x04000C8D RID: 3213
		private Timer HenGioKetThuc2;

		// Token: 0x04000C8E RID: 3214
		private Timer HenGioKetThuc3;

		// Token: 0x04000C8F RID: 3215
		private Timer HenGioKetThuc4;
	}
}
