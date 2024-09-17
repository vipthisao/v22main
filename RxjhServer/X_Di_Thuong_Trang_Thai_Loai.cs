using System;
using System.Timers;
using RxjhServer.HelperTools;

namespace RxjhServer
{
	// Token: 0x02000102 RID: 258
	public class X_Di_Thuong_Trang_Thai_Loai : IDisposable
	{
		// Token: 0x17000505 RID: 1285
		// (get) Token: 0x0600151F RID: 5407 RVA: 0x001EC428 File Offset: 0x001EA628
		// (set) Token: 0x06001520 RID: 5408 RVA: 0x00006F6C File Offset: 0x0000516C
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

		// Token: 0x17000506 RID: 1286
		// (get) Token: 0x06001521 RID: 5409 RVA: 0x001EC440 File Offset: 0x001EA640
		// (set) Token: 0x06001522 RID: 5410 RVA: 0x00006F76 File Offset: 0x00005176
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

		// Token: 0x17000507 RID: 1287
		// (get) Token: 0x06001523 RID: 5411 RVA: 0x001EC458 File Offset: 0x001EA658
		// (set) Token: 0x06001524 RID: 5412 RVA: 0x00006F80 File Offset: 0x00005180
		public int TrungDoc_MatMau
		{
			get
			{
				return this._TrungDoc_MatMau;
			}
			set
			{
				this._TrungDoc_MatMau = value;
			}
		}

		// Token: 0x06001525 RID: 5413 RVA: 0x001EC470 File Offset: 0x001EA670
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
			bool flag4 = this.poison != null;
			if (flag4)
			{
				this.poison.Enabled = false;
				this.poison.Close();
				this.poison.Dispose();
				this.poison = null;
			}
			this.Play = null;
			this.Npc = null;
		}

		// Token: 0x06001526 RID: 5414 RVA: 0x001EC558 File Offset: 0x001EA758
		public X_Di_Thuong_Trang_Thai_Loai(Players Play_, int ThoiGian, int DiThuong_ID, double DiThuong_SoLuong)
		{
			bool flag = World.jlMsg == 1;
			if (flag)
			{
				Form1.WriteLine(0, "TrangThai_BatThuongClass-NEW");
			}
			this.FLD_PID = DiThuong_ID;
			this.FLD_NUM = DiThuong_SoLuong;
			this.time = DateTime.Now;
			this.time = this.time.AddMilliseconds((double)ThoiGian);
			this.Play = Play_;
			this.npcyd = new Timer((double)ThoiGian);
			this.npcyd.Elapsed += this.TimeEndEvent1;
			this.npcyd.Enabled = true;
			this.npcyd.AutoReset = false;
			this.StatusEffect(this.FLD_PID, 1, (int)DiThuong_SoLuong, ThoiGian / 1000);
		}

		// Token: 0x06001527 RID: 5415 RVA: 0x001EC614 File Offset: 0x001EA814
		public void TrangThai_BatThuong_LoaiChayMau(double ycztsll)
		{
			bool flag = World.jlMsg == 1;
			if (flag)
			{
				Form1.WriteLine(0, "TrangThai_BatThuongClass-TrangThai_BatThuong_LoaiChayMau");
			}
			this.ycztsl = ycztsll;
			this.yczt = new Timer(1000.0);
			this.yczt.Elapsed += this.yczt_Elapsed;
			this.yczt.Enabled = true;
			this.yczt.AutoReset = true;
		}

		// Token: 0x06001528 RID: 5416 RVA: 0x001EC68C File Offset: 0x001EA88C
		public void TrangThai_BatThuong_LoaiTrungDoc(int SatThuong)
		{
			bool flag = World.jlMsg == 1;
			if (flag)
			{
				Form1.WriteLine(0, "TrangThai_BatThuongClass-TrangThai_BatThuong_LoaiChayMau");
			}
			this.TrungDoc_MatMau = SatThuong;
			this.poison = new Timer(1000.0);
			this.poison.Elapsed += this.DiThuongTrangThaiTrungDoc_Elapsed;
			this.poison.Enabled = true;
			this.poison.AutoReset = true;
		}

		// Token: 0x06001529 RID: 5417 RVA: 0x001EC704 File Offset: 0x001EA904
		public void ThoiGianKetThucVanDe_TrangThaiDongBang()
		{
			bool flag = World.jlMsg == 1;
			if (flag)
			{
				Form1.WriteLine(0, "TrangThai_BatThuongClass-ThoiGianKetThucSuKien");
			}
			try
			{
				bool flag2 = this.Play != null;
				if (flag2)
				{
					this.Play.TrangThai_BatThuong.Remove(26);
					this.StatusEffect(26, 0, 0, 0);
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, string.Concat(new object[]
				{
					"TrangThai_BatThuongClass ThoiGianKetThucSuKien error：[",
					this.FLD_PID,
					"]",
					(ex != null) ? ex.ToString() : null
				}));
			}
			finally
			{
				this.Dispose();
			}
		}

		// Token: 0x0600152A RID: 5418 RVA: 0x001EC7CC File Offset: 0x001EA9CC
		public void ThoiGianKetThucVanDe_ThucDayLuuThongMauHuyet()
		{
			bool flag = World.jlMsg == 1;
			if (flag)
			{
				Form1.WriteLine(0, "TrangThai_BatThuongClass-ThoiGianKetThucSuKien");
			}
			try
			{
				bool flag2 = this.Play != null;
				if (flag2)
				{
					this.Play.TrangThai_BatThuong.Remove(19);
					this.StatusEffect(19, 0, 0, 0);
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, string.Concat(new object[]
				{
					"TrangThai_BatThuongClass ThoiGianKetThucSuKien error：[",
					this.FLD_PID,
					"]",
					(ex != null) ? ex.ToString() : null
				}));
			}
			finally
			{
				this.Dispose();
			}
		}

		// Token: 0x0600152B RID: 5419 RVA: 0x001EC894 File Offset: 0x001EAA94
		public void ThoiGianKetThuc_NgocPhongTuong()
		{
			bool flag = World.jlMsg == 1;
			if (flag)
			{
				Form1.WriteLine(0, "TrangThai_BatThuongClass-ThoiGianKetThucSuKien");
			}
			try
			{
				bool flag2 = this.Play != null;
				if (flag2)
				{
					this.Play.TrangThai_BatThuong.Remove(20);
					this.StatusEffect(20, 0, 0, 0);
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, string.Concat(new object[]
				{
					"TrangThai_BatThuongClass ThoiGianKetThucSuKien error：[",
					this.FLD_PID,
					"]",
					(ex != null) ? ex.ToString() : null
				}));
			}
			finally
			{
				this.Dispose();
			}
		}

		// Token: 0x0600152C RID: 5420 RVA: 0x001EC95C File Offset: 0x001EAB5C
		public void yczt_Elapsed(object sender, ElapsedEventArgs e)
		{
			bool flag = World.jlMsg == 1;
			if (flag)
			{
				Form1.WriteLine(0, "yczt_Elapsed");
			}
			bool flag2 = this.Play != null;
			if (flag2)
			{
				bool flag3 = !this.Play.PlayerTuVong && !this.Play.Exiting && !this.Play.GiaoDich.GiaoDichBenTrong && !this.Play.OpenWarehouse && !this.Play.InTheShop;
				if (flag3)
				{
					this.Play.NhanVat_HP -= (int)this.ycztsl;
					bool flag4 = this.Play.ThanNuTrangThai_BatThuong.ContainsKey(44);
					if (flag4)
					{
						this.Play.ThanNu_DiemVuongBao_SatThuong += (int)this.ycztsl;
					}
					bool flag5 = this.Play.NhanVat_HP <= 0;
					if (flag5)
					{
						this.Play.Death(null);
						bool flag6 = this.yczt != null;
						if (flag6)
						{
							this.yczt.Enabled = false;
							this.yczt.Close();
							this.yczt.Dispose();
							this.yczt = null;
						}
					}
					this.Play.CapNhat_HP_MP_SP();
				}
			}
			else
			{
				bool flag7 = this.Npc != null;
				if (flag7)
				{
					this.Npc.Rxjh_HP -= (int)this.ycztsl;
					bool flag8 = this.Npc.Rxjh_HP <= 0;
					if (flag8)
					{
						this.Npc.GuiDiTuVongSoLieu(this.NpcPlayId);
						bool flag9 = this.yczt != null;
						if (flag9)
						{
							this.yczt.Enabled = false;
							this.yczt.Close();
							this.yczt.Dispose();
							this.yczt = null;
						}
					}
				}
			}
		}

		// Token: 0x0600152D RID: 5421 RVA: 0x001ECB40 File Offset: 0x001EAD40
		public void DiThuongTrangThaiTrungDoc_Elapsed(object sender, ElapsedEventArgs e)
		{
			bool flag = World.jlMsg == 1;
			if (flag)
			{
				Form1.WriteLine(0, "yczt_Elapsed");
			}
			bool flag2 = this.Play != null;
			if (flag2)
			{
				bool flag3 = !this.Play.PlayerTuVong && !this.Play.Exiting && !this.Play.GiaoDich.GiaoDichBenTrong && !this.Play.OpenWarehouse && !this.Play.InTheShop;
				if (flag3)
				{
					this.Play.NhanVat_HP -= this.TrungDoc_MatMau;
					bool flag4 = this.Play.ThanNuTrangThai_BatThuong.ContainsKey(44);
					if (flag4)
					{
						this.Play.ThanNu_DiemVuongBao_SatThuong += this.TrungDoc_MatMau;
					}
					bool flag5 = this.Play.NhanVat_HP <= 0;
					if (flag5)
					{
						this.Play.Death(null);
						bool flag6 = this.poison != null;
						if (flag6)
						{
							this.poison.Enabled = false;
							this.poison.Close();
							this.poison.Dispose();
							this.poison = null;
						}
					}
					this.Play.CapNhat_HP_MP_SP();
				}
			}
			else
			{
				bool flag7 = this.Npc != null;
				if (flag7)
				{
					this.Npc.Rxjh_HP -= (int)this.ycztsl;
					bool flag8 = this.Npc.Rxjh_HP <= 0;
					if (flag8)
					{
						this.Npc.GuiDiTuVongSoLieu(this.NpcPlayId);
						bool flag9 = this.poison != null;
						if (flag9)
						{
							this.poison.Enabled = false;
							this.poison.Close();
							this.poison.Dispose();
							this.poison = null;
						}
					}
				}
			}
		}

		// Token: 0x0600152E RID: 5422 RVA: 0x001ECD20 File Offset: 0x001EAF20
		public X_Di_Thuong_Trang_Thai_Loai(NpcClass Play_, int _NpcPlayId, int ThoiGian, int DiThuong_ID, double DiThuong_SoLuong)
		{
			this.NpcPlayId = _NpcPlayId;
			this.FLD_PID = DiThuong_ID;
			this.time = DateTime.Now;
			this.time = this.time.AddMilliseconds((double)ThoiGian);
			this.Npc = Play_;
			this.npcyd = new Timer((double)ThoiGian);
			this.npcyd.Elapsed += this.TimeEndEvent1;
			this.npcyd.Enabled = true;
			this.npcyd.AutoReset = false;
			this.FLD_NUM = DiThuong_SoLuong;
			this.StatusEffect(this.FLD_PID, 1, (int)DiThuong_SoLuong, ThoiGian / 1000);
		}

		// Token: 0x0600152F RID: 5423 RVA: 0x001ECDCC File Offset: 0x001EAFCC
		public void TimeEndEvent1(object sender, ElapsedEventArgs e)
		{
			bool flag = World.jlMsg == 1;
			if (flag)
			{
				Form1.WriteLine(0, "TimeEndEvent1");
			}
			this.ThoiGianKetThucSuKien();
		}

		// Token: 0x06001530 RID: 5424 RVA: 0x001ECDFC File Offset: 0x001EAFFC
		public void ThoiGianKetThucSuKien()
		{
			int num = 0;
			int fld_PID = this.FLD_PID;
			try
			{
				bool flag = this.npcyd != null;
				if (flag)
				{
					num = 1;
					this.npcyd.Enabled = false;
					num = 2;
					this.npcyd.Close();
					num = 3;
					this.npcyd.Dispose();
					num = 4;
					this.npcyd = null;
				}
				num = 5;
				bool flag2 = this.Npc != null;
				if (flag2)
				{
					int fld_PID2 = this.FLD_PID;
					bool flag3 = fld_PID2 != 9;
					if (flag3)
					{
						bool flag4 = fld_PID2 != 22;
						if (flag4)
						{
							bool flag5 = fld_PID2 == 25;
							if (flag5)
							{
								this.Npc.Monster_CamSu_Debuff_TruGiap = 0.0;
							}
						}
						else
						{
							this.Npc.Monster_CamSu_Debuff_TruDamage = 0.0;
						}
					}
					else
					{
						this.Npc.Monster_Ninja_Debuff_TruGiap = 0.0;
					}
					num = 6;
					bool flag6 = this.Npc.TrangThai_BatThuong != null;
					if (flag6)
					{
						num = 7;
						this.Npc.TrangThai_BatThuong.Remove(this.FLD_PID);
						num = 8;
					}
					num = 9;
					this.StatusEffect(this.FLD_PID, 0, 0, 0);
					num = 10;
					this.Dispose();
				}
				else
				{
					bool flag7 = this.Play != null;
					if (flag7)
					{
						num = 11;
						int fld_PID3 = this.FLD_PID;
						switch (fld_PID3)
						{
						case 1:
							num = 12;
							this.Play.addFLD_ThemVaoTiLePhanTram_Attack(this.FLD_NUM * 0.01);
							this.Play.UpdateMartialArtsAndStatus();
							num = 13;
							break;
						case 2:
							num = 14;
							this.Play.addFLD_ThemVaoTiLePhanTram_PhongNgu(this.FLD_NUM * 0.01);
							this.Play.UpdateMartialArtsAndStatus();
							num = 15;
							break;
						case 3:
							num = 16;
							this.Play.Poisoning = false;
							num = 17;
							break;
						case 4:
							this.Play.NhanVatKhoa_Chat = false;
							break;
						case 5:
						case 7:
						case 10:
						case 11:
						case 12:
						case 14:
						case 15:
						case 16:
							break;
						case 6:
							this.Play.ThuocTinhHoa_GiamDiPhanTramHP = 0.0;
							this.Play.UpdateMartialArtsAndStatus();
							break;
						case 8:
							this.Play.NhanVatKhoa_Chat = false;
							break;
						case 9:
							num = 18;
							this.Play.Ninja_Debuff_TruGiap = 0.0;
							num = 19;
							break;
						case 13:
							this.Play.ThuocTinhNgoai_GiamDiPhanTramATK = 0.0;
							this.Play.UpdateMartialArtsAndStatus();
							break;
						case 17:
							this.Play.NhanVatKhoa_Chat = false;
							break;
						default:
							switch (fld_PID3)
							{
							case 22:
								this.Play.CamSu_Debuff_TruDamage = 0.0;
								break;
							case 23:
							case 24:
							case 26:
								break;
							case 25:
								this.Play.CamSu_Debuff_TruGiap = 0.0;
								break;
							default:
							{
								bool flag8 = fld_PID3 == 242;
								if (flag8)
								{
									num = 20;
									this.Play.FLD_NhanVat_ThemVao_CongKich -= 15;
									this.Play.FLD_NhanVat_ThemVao_PhongNgu -= 15;
									this.Play.CharactersToAddMax_HP -= 300;
									this.Play.CharactersToAddMax_MP -= 300;
									this.Play.FLD_NhanVat_ThemVao_PhanTramKinhNghiem -= 0.2;
									this.Play.FLD_KetHonLeVat_ThemVaoThuocTinhThach = 0;
									this.Play.UpdateMartialArtsAndStatus();
									this.Play.CapNhat_HP_MP_SP();
									num = 21;
								}
								break;
							}
							}
							break;
						}
						num = 22;
						bool flag9 = this.Play.TrangThai_BatThuong != null;
						if (flag9)
						{
							num = 23;
							this.Play.TrangThai_BatThuong.Remove(this.FLD_PID);
						}
						num = 24;
						num = 25;
						this.Play.UpdateCharacterData(this.Play);
						this.Play.UpdateEquipmentEffects(0);
						this.Play.StatusEffect_DiThuong(fld_PID, 0, 0, 0);
						this.Play.UpdateMartialArtsAndStatus();
						this.Dispose();
					}
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(100, string.Concat(new object[]
				{
					num,
					"|TrangThai_BatThuongClass ThoiGianKetThucSuKien error：[",
					this.FLD_PID,
					"]",
					(ex != null) ? ex.ToString() : null
				}));
			}
			finally
			{
				this.Dispose();
			}
		}

		// Token: 0x06001531 RID: 5425 RVA: 0x001ED300 File Offset: 0x001EB500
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
			Buffer.BlockCopy(BitConverter.GetBytes(SwitchOnOff), 0, array, 22, 4);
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
					this.Play.Client.SendMulpacket(array, array.Length);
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

		// Token: 0x04001132 RID: 4402
		public Timer npcyd;

		// Token: 0x04001133 RID: 4403
		public Timer yczt;

		// Token: 0x04001134 RID: 4404
		public Timer poison;

		// Token: 0x04001135 RID: 4405
		public double ycztsl;

		// Token: 0x04001136 RID: 4406
		public double time_poison;

		// Token: 0x04001137 RID: 4407
		public DateTime time;

		// Token: 0x04001138 RID: 4408
		public Players Play;

		// Token: 0x04001139 RID: 4409
		public NpcClass Npc;

		// Token: 0x0400113A RID: 4410
		public int NpcPlayId;

		// Token: 0x0400113B RID: 4411
		private int _FLD_PID;

		// Token: 0x0400113C RID: 4412
		private double _FLD_NUM;

		// Token: 0x0400113D RID: 4413
		private int _TrungDoc_MatMau;
	}
}
