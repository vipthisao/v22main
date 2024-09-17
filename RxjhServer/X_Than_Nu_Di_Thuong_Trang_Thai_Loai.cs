using System;
using System.Timers;
using RxjhServer.HelperTools;

namespace RxjhServer
{
	// Token: 0x02000122 RID: 290
	public class X_Than_Nu_Di_Thuong_Trang_Thai_Loai : IDisposable
	{
		// Token: 0x17000692 RID: 1682
		// (get) Token: 0x06001886 RID: 6278 RVA: 0x001F20B4 File Offset: 0x001F02B4
		// (set) Token: 0x06001887 RID: 6279 RVA: 0x00007FFD File Offset: 0x000061FD
		public int FLD_PID
		{
			get
			{
				return this._FLD_PID;
			}
			set
			{
				this._FLD_PID = value;
			}
		}

		// Token: 0x17000693 RID: 1683
		// (get) Token: 0x06001888 RID: 6280 RVA: 0x001F20CC File Offset: 0x001F02CC
		// (set) Token: 0x06001889 RID: 6281 RVA: 0x00008007 File Offset: 0x00006207
		public double FLD_NUM
		{
			get
			{
				return this._FLD_NUM;
			}
			set
			{
				this._FLD_NUM = value;
			}
		}

		// Token: 0x17000694 RID: 1684
		// (get) Token: 0x0600188A RID: 6282 RVA: 0x001F20E4 File Offset: 0x001F02E4
		// (set) Token: 0x0600188B RID: 6283 RVA: 0x00008011 File Offset: 0x00006211
		private double TonThuong
		{
			get
			{
				return this._TonThuong;
			}
			set
			{
				this._TonThuong = value;
			}
		}

		// Token: 0x17000695 RID: 1685
		// (get) Token: 0x0600188C RID: 6284 RVA: 0x001F20FC File Offset: 0x001F02FC
		// (set) Token: 0x0600188D RID: 6285 RVA: 0x0000801B File Offset: 0x0000621B
		public int Skill_PID
		{
			get
			{
				return this._Skill_PID;
			}
			set
			{
				this._Skill_PID = value;
			}
		}

		// Token: 0x17000696 RID: 1686
		// (get) Token: 0x0600188E RID: 6286 RVA: 0x001F2114 File Offset: 0x001F0314
		// (set) Token: 0x0600188F RID: 6287 RVA: 0x00008025 File Offset: 0x00006225
		public int Skill_Level
		{
			get
			{
				return this._Skill_Level;
			}
			set
			{
				this._Skill_Level = value;
			}
		}

		// Token: 0x06001890 RID: 6288 RVA: 0x001F212C File Offset: 0x001F032C
		public void Dispose()
		{
			bool flag = World.jlMsg == 1;
			if (flag)
			{
				Form1.WriteLine(0, "TrangThai_BatThuongClass-Dispose");
			}
			bool flag2 = this.npcyd != null;
			if (flag2)
			{
				this.npcyd.Enabled = false;
				this.npcyd.Close();
				this.npcyd.Dispose();
				this.npcyd = null;
			}
			bool flag3 = this.yczt != null;
			if (flag3)
			{
				this.yczt.Enabled = false;
				this.yczt.Close();
				this.yczt.Dispose();
				this.yczt = null;
			}
			this.Play = null;
			this.Npc = null;
		}

		// Token: 0x06001891 RID: 6289 RVA: 0x001F21D8 File Offset: 0x001F03D8
		public X_Than_Nu_Di_Thuong_Trang_Thai_Loai(Players Play_, int ThoiGian, int DiThuong_ID, double DiThuong_SoLuong, double TonThuong, int Skill_ID = 0, int Level = 1)
		{
			bool flag = World.jlMsg == 1;
			if (flag)
			{
				Form1.WriteLine(0, "TrangThai_BatThuongClass-NEW");
			}
			this.FLD_PID = DiThuong_ID;
			this.FLD_NUM = DiThuong_SoLuong;
			this.TonThuong = TonThuong;
			this.time = DateTime.Now;
			this.time = this.time.AddMilliseconds((double)ThoiGian);
			this.Play = Play_;
			this.npcyd = new Timer((double)ThoiGian);
			this.npcyd.Elapsed += this.TimeEndEvent1;
			this.npcyd.Enabled = true;
			this.npcyd.AutoReset = false;
			this.StatusEffect(this.FLD_PID, 1, (int)DiThuong_SoLuong, ThoiGian / 1000);
			this.Skill_PID = Skill_ID;
			this.Skill_Level = Level;
		}

		// Token: 0x06001892 RID: 6290 RVA: 0x001F22B0 File Offset: 0x001F04B0
		public void TimeEndEvent1(object sender, ElapsedEventArgs e)
		{
			bool flag = World.jlMsg == 1;
			if (flag)
			{
				Form1.WriteLine(0, "TimeEndEvent1");
			}
			this.ThoiGianKetThucSuKien();
		}

		// Token: 0x06001893 RID: 6291 RVA: 0x001F22E0 File Offset: 0x001F04E0
		public void ThoiGianKetThucSuKien()
		{
			bool flag = this.npcyd != null;
			if (flag)
			{
				this.npcyd.Enabled = false;
				this.npcyd.Close();
				this.npcyd.Dispose();
				this.npcyd = null;
			}
			bool flag2 = this.Play != null && !this.Play.Client.TreoMay;
			if (flag2)
			{
				bool flag3 = !this.Play.Exiting && this.Play.Client.Running;
				if (flag3)
				{
					try
					{
						try
						{
							int fld_PID = this.FLD_PID;
							bool flag4 = fld_PID <= 35;
							if (flag4)
							{
								bool flag5 = fld_PID != 34;
								if (flag5)
								{
									bool flag6 = fld_PID == 35;
									if (flag6)
									{
										this.Play.FLD_ThanNu_ThemVao_CongKich = 0;
										this.Play.FLD_ThanNu_ThemVao_PhongNgu = 0;
										this.Play.UpdateMartialArtsAndStatus();
									}
								}
								else
								{
									this.Play.FLD_ThanNu_ThemVao_CongKich = 0;
									this.Play.FLD_ThanNu_ThemVao_PhongNgu = 0;
									this.Play.UpdateMartialArtsAndStatus();
								}
							}
							else
							{
								bool flag7 = fld_PID != 42;
								if (flag7)
								{
									bool flag8 = fld_PID != 44;
									if (flag8)
									{
										bool flag9 = fld_PID == 52;
										if (flag9)
										{
											this.Play.FLD_ThanNu_ThemVao_CongKich = 0;
											this.Play.FLD_ThanNu_ThemVao_PhongNgu = 0;
											this.Play.UpdateMartialArtsAndStatus();
										}
									}
									else
									{
										bool flag10 = World.ThanNu_DiemVuongBao_KhongChe != "";
										if (flag10)
										{
											string[] array = World.ThanNu_DiemVuongBao_KhongChe.Split(new char[] { ',' });
											double num = double.Parse(array[this.Skill_Level - 1]);
											double num2 = 1.0 - num / 100.0;
											this.Play.SatThuong_DiemVuongBao(this.Play, (int)((double)this.Play.ThanNu_DiemVuongBao_SatThuong * num2 * this.Play.ThanNu_ThiDocBaoPhat));
										}
										else
										{
											this.Play.SatThuong_DiemVuongBao(this.Play, (int)((double)this.Play.ThanNu_DiemVuongBao_SatThuong * this.Play.ThanNu_ThiDocBaoPhat));
										}
									}
								}
								else
								{
									this.Play.ThamSo_ThanNu_GiamDiKhiCong = 0.0;
									this.Play.UpdateKhiCong();
								}
							}
							this.Play.ThanNuTrangThai_BatThuong.Remove(this.FLD_PID);
							this.TrangThaiHieuQua2(this.FLD_PID, 0, 0, 0);
							this.Play.UpdateMartialArtsAndStatus();
							this.Dispose();
						}
						catch (Exception ex)
						{
							Form1.WriteLine(1, string.Concat(new object[]
							{
								"TrangThai_BatThuongClass ThoiGianKetThucSuKien  error：[",
								this.FLD_PID,
								"]",
								(ex != null) ? ex.ToString() : null
							}));
						}
						return;
					}
					finally
					{
						this.Dispose();
					}
				}
				bool flag11 = this.Play.ThanNuTrangThai_BatThuong != null;
				if (flag11)
				{
					this.Play.ThanNuTrangThai_BatThuong.Clear();
				}
				this.Dispose();
			}
			else
			{
				this.Dispose();
			}
		}

		// Token: 0x06001894 RID: 6292 RVA: 0x001F2634 File Offset: 0x001F0834
		public void TrangThaiHieuQua2(int DiThuong_ID, int SwitchOnOff, int DiThuong_SoLuong, int ThoiGian)
		{
			bool flag = World.jlMsg == 1;
			if (flag)
			{
				Form1.WriteLine(0, "TrangThai_BatThuongClass-TrangThaiHieuQua");
			}
			byte[] array = Converter.hexStringToByte("AA553E00250040153800000000002500000034000000010000000000000000000000000000000000000000000000000000000000000000000000000000000000000055AA");
			Buffer.BlockCopy(BitConverter.GetBytes(DiThuong_ID), 0, array, 18, 4);
			bool flag2 = this.Play != null;
			if (flag2)
			{
				Buffer.BlockCopy(BitConverter.GetBytes(this.Play.CharacterFullServerID), 0, array, 14, 2);
				Buffer.BlockCopy(BitConverter.GetBytes(this.Play.CharacterFullServerID), 0, array, 4, 2);
				bool flag3 = this.Play.Client != null;
				if (flag3)
				{
					this.Play.Client.Send_Map_Data(array, array.Length);
				}
				this.Play.SendCurrentRangeBroadcastData(array, array.Length);
			}
		}

		// Token: 0x06001895 RID: 6293 RVA: 0x001F26F8 File Offset: 0x001F08F8
		public void StatusEffect(int DiThuong_ID, int SwitchOnOff, int DiThuong_SoLuong, int ThoiGian)
		{
			bool flag = World.jlMsg == 1;
			if (flag)
			{
				Form1.WriteLine(0, "TrangThai_BatThuongClass-TrangThaiHieuQua");
			}
			byte[] array = Converter.hexStringToByte("AA5546003527401538008C0300002C0100000900000001000000000000006016A2496016A2492600000014000000000000008C030000E80300000900000001000000000000000000000055AA");
			Buffer.BlockCopy(BitConverter.GetBytes(DiThuong_ID), 0, array, 18, 4);
			Buffer.BlockCopy(BitConverter.GetBytes(DiThuong_ID), 0, array, 58, 4);
			Buffer.BlockCopy(BitConverter.GetBytes(SwitchOnOff), 0, array, 62, 4);
			Buffer.BlockCopy(BitConverter.GetBytes(ThoiGian), 0, array, 38, 4);
			Buffer.BlockCopy(BitConverter.GetBytes(DiThuong_SoLuong), 0, array, 42, 4);
			bool flag2 = this.Play != null;
			if (flag2)
			{
				Buffer.BlockCopy(BitConverter.GetBytes(this.Play.CharacterFullServerID), 0, array, 14, 2);
				Buffer.BlockCopy(BitConverter.GetBytes(this.Play.CharacterFullServerID), 0, array, 4, 2);
				bool flag3 = this.Play.Client != null;
				if (flag3)
				{
					this.Play.Client.SendMultiplePackage(array, array.Length);
				}
				this.Play.SendMultiplePacketsOfCurrentRangeBroadcastData(array, array.Length);
			}
			else
			{
				bool flag4 = this.Npc != null;
				if (flag4)
				{
					Buffer.BlockCopy(BitConverter.GetBytes(this.Npc.FLD_INDEX), 0, array, 14, 2);
					Buffer.BlockCopy(BitConverter.GetBytes(this.Npc.FLD_INDEX), 0, array, 4, 2);
					this.Npc.QuangBaSoLieu(array, array.Length);
				}
			}
		}

		// Token: 0x04001323 RID: 4899
		public Timer npcyd;

		// Token: 0x04001324 RID: 4900
		public Timer yczt;

		// Token: 0x04001325 RID: 4901
		public double ycztsl;

		// Token: 0x04001326 RID: 4902
		public DateTime time;

		// Token: 0x04001327 RID: 4903
		public Players Play;

		// Token: 0x04001328 RID: 4904
		public NpcClass Npc;

		// Token: 0x04001329 RID: 4905
		public int NpcPlayId;

		// Token: 0x0400132A RID: 4906
		private int _FLD_PID;

		// Token: 0x0400132B RID: 4907
		private double _FLD_NUM;

		// Token: 0x0400132C RID: 4908
		private double _TonThuong;

		// Token: 0x0400132D RID: 4909
		private int _Skill_PID;

		// Token: 0x0400132E RID: 4910
		private int _Skill_Level;
	}
}
