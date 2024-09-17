using System;
using System.Timers;

namespace RxjhServer
{
	// Token: 0x02000124 RID: 292
	public class X_Them_Vao_Trang_Thai_New_Loai : IDisposable
	{
		// Token: 0x1700069E RID: 1694
		// (get) Token: 0x060018AE RID: 6318 RVA: 0x001FA380 File Offset: 0x001F8580
		// (set) Token: 0x060018AF RID: 6319 RVA: 0x00008080 File Offset: 0x00006280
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

		// Token: 0x1700069F RID: 1695
		// (get) Token: 0x060018B0 RID: 6320 RVA: 0x001FA398 File Offset: 0x001F8598
		// (set) Token: 0x060018B1 RID: 6321 RVA: 0x0000808A File Offset: 0x0000628A
		public int SoLuong
		{
			get
			{
				return this._SoLuong;
			}
			set
			{
				this._SoLuong = value;
			}
		}

		// Token: 0x170006A0 RID: 1696
		// (get) Token: 0x060018B2 RID: 6322 RVA: 0x001FA3B0 File Offset: 0x001F85B0
		// (set) Token: 0x060018B3 RID: 6323 RVA: 0x00008094 File Offset: 0x00006294
		public int SoLuongLoaiHinh
		{
			get
			{
				return this._SoLuongLoaiHinh;
			}
			set
			{
				this._SoLuongLoaiHinh = value;
			}
		}

		// Token: 0x170006A1 RID: 1697
		// (get) Token: 0x060018B4 RID: 6324 RVA: 0x001FA3C8 File Offset: 0x001F85C8
		public int FLD_sj
		{
			get
			{
				return this.getsj();
			}
		}

		// Token: 0x060018B5 RID: 6325 RVA: 0x001FA3E0 File Offset: 0x001F85E0
		public int getsj()
		{
			return (int)this.time.Subtract(DateTime.Now).TotalMilliseconds;
		}

		// Token: 0x060018B6 RID: 6326 RVA: 0x001FA40C File Offset: 0x001F860C
		public void Dispose()
		{
			bool flag = this.npcyd != null;
			if (flag)
			{
				this.npcyd.Enabled = false;
				this.npcyd.Close();
				this.npcyd.Dispose();
				this.npcyd = null;
			}
			this.Play = null;
		}

		// Token: 0x060018B7 RID: 6327 RVA: 0x001FA45C File Offset: 0x001F865C
		public X_Them_Vao_Trang_Thai_New_Loai(Players Play_, int VatPham_ID, int ThoiGian, int SoLuong, int SoLuongLoaiHinh)
		{
			this.FLD_PID = VatPham_ID;
			this.SoLuong = SoLuong;
			this.SoLuongLoaiHinh = SoLuongLoaiHinh;
			this.time = DateTime.Now;
			this.time = this.time.AddMilliseconds((double)ThoiGian);
			this.Play = Play_;
			this.npcyd = new Timer((double)ThoiGian);
			this.npcyd.Elapsed += this.ThoiGianKetThucSuKien2;
			this.npcyd.Enabled = true;
			this.npcyd.AutoReset = false;
		}

		// Token: 0x060018B8 RID: 6328 RVA: 0x0000809E File Offset: 0x0000629E
		public void ThoiGianKetThucSuKien2(object sender, ElapsedEventArgs e)
		{
			this.ThoiGianKetThucSuKien();
		}

		// Token: 0x060018B9 RID: 6329 RVA: 0x001FA4F0 File Offset: 0x001F86F0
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
			bool flag2 = this.Play == null;
			if (flag2)
			{
				this.Dispose();
			}
			else
			{
				bool flag3 = !this.Play.Exiting && this.Play.Client.Running;
				if (flag3)
				{
					try
					{
						try
						{
							switch (this.FLD_PID)
							{
							case 1:
							{
								bool flag4 = this.SoLuongLoaiHinh == 2;
								if (flag4)
								{
									this.Play.delFLD_ThemVaoTiLePhanTram_Attack(0.01 * (double)this.SoLuong);
									bool flag5 = this.Play.FLD_ThemVaoTiLePhanTram_CongKich < 0.0;
									if (flag5)
									{
										this.Play.FLD_ThemVaoTiLePhanTram_CongKich = 0.0;
									}
								}
								else
								{
									bool flag6 = this.SoLuongLoaiHinh == 1;
									if (flag6)
									{
										this.Play.FLD_NhanVat_ThemVao_CongKich -= this.SoLuong;
										bool flag7 = this.Play.FLD_NhanVat_ThemVao_CongKich < 0;
										if (flag7)
										{
											this.Play.FLD_NhanVat_ThemVao_CongKich = 0;
										}
									}
								}
								this.Play.UpdateMartialArtsAndStatus();
								break;
							}
							case 2:
							{
								bool flag8 = this.SoLuongLoaiHinh == 2;
								if (flag8)
								{
									this.Play.delFLD_ThemVaoTiLePhanTram_PhongNgu(0.01 * (double)this.SoLuong);
									bool flag9 = this.Play.FLD_ThemVaoTiLePhanTram_PhongNgu < 0.0;
									if (flag9)
									{
										this.Play.FLD_ThemVaoTiLePhanTram_PhongNgu = 0.0;
									}
								}
								else
								{
									bool flag10 = this.SoLuongLoaiHinh == 1;
									if (flag10)
									{
										this.Play.FLD_NhanVat_ThemVao_PhongNgu -= this.SoLuong;
										bool flag11 = this.Play.FLD_NhanVat_ThemVao_PhongNgu < 0;
										if (flag11)
										{
											this.Play.FLD_NhanVat_ThemVao_PhongNgu = 0;
										}
									}
								}
								this.Play.UpdateMartialArtsAndStatus();
								break;
							}
							case 3:
							{
								bool flag12 = this.SoLuongLoaiHinh == 2;
								if (flag12)
								{
									this.Play.FLD_ThemVaoTiLePhanTram_HPCaoNhat -= 0.01 * (double)this.SoLuong;
									bool flag13 = this.Play.FLD_ThemVaoTiLePhanTram_HPCaoNhat < 0.0;
									if (flag13)
									{
										this.Play.FLD_ThemVaoTiLePhanTram_HPCaoNhat = 0.0;
									}
								}
								else
								{
									bool flag14 = this.SoLuongLoaiHinh == 1;
									if (flag14)
									{
										this.Play.CharactersToAddMax_HP -= this.SoLuong;
										bool flag15 = this.Play.CharactersToAddMax_HP < 0;
										if (flag15)
										{
											this.Play.CharactersToAddMax_HP = 0;
										}
									}
								}
								bool flag16 = this.Play.NhanVat_HP > this.Play.CharacterMax_HP;
								if (flag16)
								{
									this.Play.NhanVat_HP = this.Play.CharacterMax_HP;
								}
								this.Play.CapNhat_HP_MP_SP();
								break;
							}
							case 4:
							{
								bool flag17 = this.SoLuongLoaiHinh == 2;
								if (flag17)
								{
									this.Play.FLD_ThemVaoTiLePhanTram_MPCaoNhat -= 0.01 * (double)this.SoLuong;
									bool flag18 = this.Play.FLD_ThemVaoTiLePhanTram_MPCaoNhat < 0.0;
									if (flag18)
									{
										this.Play.FLD_ThemVaoTiLePhanTram_MPCaoNhat = 0.0;
									}
								}
								else
								{
									bool flag19 = this.SoLuongLoaiHinh == 1;
									if (flag19)
									{
										this.Play.CharactersToAddMax_MP -= this.SoLuong;
										bool flag20 = this.Play.CharactersToAddMax_MP < 0;
										if (flag20)
										{
											this.Play.CharactersToAddMax_MP = 0;
										}
									}
								}
								bool flag21 = this.Play.NhanVat_MP > this.Play.CharacterMax_MP;
								if (flag21)
								{
									this.Play.NhanVat_MP = this.Play.CharacterMax_MP;
								}
								this.Play.CapNhat_HP_MP_SP();
								break;
							}
							case 5:
							{
								bool flag22 = this.SoLuongLoaiHinh == 2;
								if (flag22)
								{
									this.Play.FLD_ThemVaoTiLePhanTram_TrungDich -= 0.01 * (double)this.SoLuong;
									bool flag23 = this.Play.FLD_ThemVaoTiLePhanTram_TrungDich < 0.0;
									if (flag23)
									{
										this.Play.FLD_ThemVaoTiLePhanTram_TrungDich = 0.0;
									}
									this.Play.UpdateMartialArtsAndStatus();
								}
								else
								{
									bool flag24 = this.SoLuongLoaiHinh == 1;
									if (flag24)
									{
										this.Play.FLD_NhanVat_ThemVao_TrungDich -= this.SoLuong;
										bool flag25 = this.Play.FLD_NhanVat_ThemVao_TrungDich < 0;
										if (flag25)
										{
											this.Play.FLD_NhanVat_ThemVao_TrungDich = 0;
										}
										this.Play.UpdateMartialArtsAndStatus();
									}
								}
								break;
							}
							case 6:
							{
								bool flag26 = this.SoLuongLoaiHinh == 2;
								if (flag26)
								{
									this.Play.FLD_NhanVat_ThemVaoTiLePhanTram_NeTranh -= 0.01 * (double)this.SoLuong;
									bool flag27 = this.Play.FLD_NhanVat_ThemVaoTiLePhanTram_NeTranh < 0.0;
									if (flag27)
									{
										this.Play.FLD_NhanVat_ThemVaoTiLePhanTram_NeTranh = 0.0;
									}
									this.Play.UpdateMartialArtsAndStatus();
								}
								else
								{
									bool flag28 = this.SoLuongLoaiHinh == 1;
									if (flag28)
									{
										this.Play.FLD_NhanVat_ThemVao_NeTranh -= this.SoLuong;
										bool flag29 = this.Play.FLD_NhanVat_ThemVao_NeTranh < 0;
										if (flag29)
										{
											this.Play.FLD_NhanVat_ThemVao_NeTranh = 0;
										}
										this.Play.UpdateMartialArtsAndStatus();
									}
								}
								break;
							}
							case 7:
							{
								bool flag30 = this.SoLuongLoaiHinh == 2;
								if (flag30)
								{
									this.Play.FLD_NhanVat_LucCongKichVoCongGiaTang_TiLePhanTram -= 0.01 * (double)this.SoLuong;
									bool flag31 = this.Play.FLD_NhanVat_LucCongKichVoCongGiaTang_TiLePhanTram < 0.0;
									if (flag31)
									{
										this.Play.FLD_NhanVat_LucCongKichVoCongGiaTang_TiLePhanTram = 0.0;
									}
								}
								this.Play.UpdateMartialArtsAndStatus();
								break;
							}
							case 8:
							{
								bool flag32 = this.SoLuongLoaiHinh == 2;
								if (flag32)
								{
									this.Play.FLD_NhanVat_VoCong_LucPhongNgu_GiaTangTiLePhanTram -= 0.01 * (double)this.SoLuong;
									bool flag33 = this.Play.FLD_NhanVat_VoCong_LucPhongNgu_GiaTangTiLePhanTram < 0.0;
									if (flag33)
									{
										this.Play.FLD_NhanVat_VoCong_LucPhongNgu_GiaTangTiLePhanTram = 0.0;
									}
								}
								this.Play.UpdateMartialArtsAndStatus();
								break;
							}
							case 9:
							{
								bool flag34 = this.SoLuongLoaiHinh == 2;
								if (flag34)
								{
									this.Play.FLD_NhanVat_ThemVao_PhanTramKinhNghiem -= 0.01 * (double)this.SoLuong;
									bool flag35 = this.Play.FLD_NhanVat_ThemVao_PhanTramKinhNghiem < 0.0;
									if (flag35)
									{
										this.Play.FLD_NhanVat_ThemVao_PhanTramKinhNghiem = 0.0;
									}
								}
								break;
							}
							case 10:
							{
								bool flag36 = this.SoLuongLoaiHinh == 2;
								if (flag36)
								{
									this.Play.FLD_NhanVat_ThemVao_HopThanh_XacXuatThanhCong_TiLePhanTram -= 0.01 * (double)this.SoLuong;
								}
								break;
							}
							case 12:
							{
								bool flag37 = this.SoLuongLoaiHinh == 2;
								if (flag37)
								{
									this.Play.FLD_NhanVat_ThemVao_ThuHoachDuocTienTrongGame_TiLePhanTram -= 0.01 * (double)this.SoLuong;
								}
								break;
							}
							case 13:
							{
								bool flag38 = this.SoLuongLoaiHinh == 2;
								if (flag38)
								{
									this.Play.FLD_NhanVat_ThemVao_XacXuatRotVatPham_TiLePhanTram -= 0.01 * (double)this.SoLuong;
								}
								break;
							}
							case 14:
								this.Play.FLD_NhanVat_ThemVao_KhiCong -= this.SoLuong;
								this.Play.UpdateKhiCong();
								this.Play.UpdateMartialArtsAndStatus();
								break;
							case 15:
							{
								bool flag39 = this.SoLuongLoaiHinh == 2;
								if (flag39)
								{
									this.Play.FLD_NhanVat_ThemVao_PhanTramTraiNghiem -= 0.01 * (double)this.SoLuong;
									bool flag40 = this.Play.FLD_NhanVat_ThemVao_PhanTramTraiNghiem < 0.0;
									if (flag40)
									{
										this.Play.FLD_NhanVat_ThemVao_PhanTramTraiNghiem = 0.0;
									}
								}
								break;
							}
							}
							bool flag41 = this.Play.AppendStatusNewList != null;
							if (flag41)
							{
								this.Play.AppendStatusNewList.Remove(this.FLD_PID);
							}
							this.Play.StateEffectsNew(this.FLD_PID, 0, this.FLD_sj, this.SoLuong, this.SoLuongLoaiHinh);
							this.Dispose();
						}
						catch (Exception ex)
						{
							Form1.WriteLine(1, string.Concat(new object[]
							{
								"追加TrangThaiNew类 ThoiGianKetThucSuKien error：[",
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
				bool flag42 = this.Play.AppendStatusNewList != null;
				if (flag42)
				{
					this.Play.AppendStatusNewList.Clear();
				}
				this.Dispose();
			}
		}

		// Token: 0x04001338 RID: 4920
		public Timer npcyd;

		// Token: 0x04001339 RID: 4921
		public DateTime time;

		// Token: 0x0400133A RID: 4922
		public Players Play;

		// Token: 0x0400133B RID: 4923
		private int _FLD_PID;

		// Token: 0x0400133C RID: 4924
		private int _SoLuong;

		// Token: 0x0400133D RID: 4925
		private int _SoLuongLoaiHinh;
	}
}
