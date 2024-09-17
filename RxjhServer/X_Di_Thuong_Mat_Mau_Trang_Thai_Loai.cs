using System;
using System.Timers;
using RxjhServer.HelperTools;

namespace RxjhServer
{
	// Token: 0x020000FF RID: 255
	public class X_Di_Thuong_Mat_Mau_Trang_Thai_Loai : IDisposable
	{
		// Token: 0x17000502 RID: 1282
		// (get) Token: 0x06001504 RID: 5380 RVA: 0x001EB28C File Offset: 0x001E948C
		// (set) Token: 0x06001505 RID: 5381 RVA: 0x00006F4E File Offset: 0x0000514E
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

		// Token: 0x06001506 RID: 5382 RVA: 0x001EB2A4 File Offset: 0x001E94A4
		public void Dispose()
		{
			bool flag = World.jlMsg == 1;
			if (flag)
			{
				Form1.WriteLine(0, "TrangThai_BatThuongClass-Dispose");
			}
			bool flag2 = this.QuaiVat_TrangThai != null;
			if (flag2)
			{
				this.QuaiVat_TrangThai.Enabled = false;
				this.QuaiVat_TrangThai.Close();
				this.QuaiVat_TrangThai.Dispose();
				this.QuaiVat_TrangThai = null;
			}
			bool flag3 = this.NhanVatTrangThai != null;
			if (flag3)
			{
				this.NhanVatTrangThai.Enabled = false;
				this.NhanVatTrangThai.Close();
				this.NhanVatTrangThai.Dispose();
				this.NhanVatTrangThai = null;
			}
			bool flag4 = this.DiThuongMatMauThoiGian != null;
			if (flag4)
			{
				this.DiThuongMatMauThoiGian.Enabled = false;
				this.DiThuongMatMauThoiGian.Close();
				this.DiThuongMatMauThoiGian.Dispose();
				this.DiThuongMatMauThoiGian = null;
			}
			this.Play = null;
			this.Npc = null;
		}

		// Token: 0x06001507 RID: 5383 RVA: 0x001EB38C File Offset: 0x001E958C
		public X_Di_Thuong_Mat_Mau_Trang_Thai_Loai(Players Play_, int ThoiGian, int DiThuong_ID, int DiThuong_SoLuong)
		{
			bool flag = World.jlMsg == 1;
			if (flag)
			{
				Form1.WriteLine(0, "TrangThai_MatMau_BatThuong类-NEW");
			}
			this.FLD_PID = DiThuong_ID;
			this.time = DateTime.Now;
			this.time = this.time.AddMilliseconds((double)ThoiGian);
			this.Play = Play_;
			this.NhanVatTrangThai = new Timer((double)ThoiGian);
			this.NhanVatTrangThai.Elapsed += this.TimeEndEvent1;
			this.NhanVatTrangThai.Enabled = true;
			this.NhanVatTrangThai.AutoReset = false;
			this.StatusEffect(this.FLD_PID, 1, DiThuong_SoLuong, ThoiGian / 1000);
		}

		// Token: 0x06001508 RID: 5384 RVA: 0x001EB440 File Offset: 0x001E9640
		public void TrangThai_BatThuongLoai_MatMau(double ycztsll)
		{
			bool flag = World.jlMsg == 1;
			if (flag)
			{
				Form1.WriteLine(0, "TrangThai_MatMau_BatThuong类-TrangThai_MatMau_BatThuong类出血");
			}
			this.ycztsl = ycztsll;
			this.DiThuongMatMauThoiGian = new Timer(1000.0);
			this.DiThuongMatMauThoiGian.Elapsed += this.AbnormalBloodLoss;
			this.DiThuongMatMauThoiGian.Enabled = true;
			this.DiThuongMatMauThoiGian.AutoReset = true;
		}

		// Token: 0x06001509 RID: 5385 RVA: 0x001EB4B8 File Offset: 0x001E96B8
		public void AbnormalBloodLoss(object sender, ElapsedEventArgs e)
		{
			bool flag = World.jlMsg == 1;
			if (flag)
			{
				Form1.WriteLine(0, "AbnormalBloodLoss");
			}
			bool flag2 = this.Play != null;
			if (flag2)
			{
				int num = (int)this.ycztsl;
				bool flag3 = this.Play.NhanVat_HP - num <= 1;
				if (flag3)
				{
					num = this.Play.NhanVat_HP;
				}
				this.Play.NhanVat_HP -= num;
				bool flag4 = this.Play.ThanNuTrangThai_BatThuong.ContainsKey(44);
				if (flag4)
				{
					this.Play.ThanNu_DiemVuongBao_SatThuong += num;
				}
				bool flag5 = this.Play.NhanVat_HP <= 1;
				if (flag5)
				{
					this.Play.NhanVat_HP = 1;
					bool flag6 = this.DiThuongMatMauThoiGian != null;
					if (flag6)
					{
						this.DiThuongMatMauThoiGian.Enabled = false;
						this.DiThuongMatMauThoiGian.Close();
						this.DiThuongMatMauThoiGian.Dispose();
						this.DiThuongMatMauThoiGian = null;
					}
				}
				this.Play.CapNhat_HP_MP_SP();
			}
		}

		// Token: 0x0600150A RID: 5386 RVA: 0x001EB5D0 File Offset: 0x001E97D0
		public X_Di_Thuong_Mat_Mau_Trang_Thai_Loai(NpcClass Play_, int _NpcPlayId, int ThoiGian, int DiThuong_ID, int DiThuong_SoLuong)
		{
			this.NpcPlayId = _NpcPlayId;
			this.FLD_PID = DiThuong_ID;
			this.time = DateTime.Now;
			this.time = this.time.AddMilliseconds((double)ThoiGian);
			this.Npc = Play_;
			this.QuaiVat_TrangThai = new Timer((double)ThoiGian);
			this.QuaiVat_TrangThai.Elapsed += this.TimeEndEvent1;
			this.QuaiVat_TrangThai.Enabled = true;
			this.QuaiVat_TrangThai.AutoReset = false;
		}

		// Token: 0x0600150B RID: 5387 RVA: 0x001EB65C File Offset: 0x001E985C
		public void TimeEndEvent1(object sender, ElapsedEventArgs e)
		{
			bool flag = World.jlMsg == 1;
			if (flag)
			{
				Form1.WriteLine(0, "TimeEndEvent1");
			}
			this.ThoiGianKetThucSuKien();
		}

		// Token: 0x0600150C RID: 5388 RVA: 0x001EB68C File Offset: 0x001E988C
		public void ThoiGianKetThucSuKien()
		{
			bool flag = World.jlMsg == 1;
			if (flag)
			{
				Form1.WriteLine(0, "TrangThai_BatThuongClass-ThoiGianKetThucSuKien");
			}
			try
			{
				bool flag2 = this.QuaiVat_TrangThai != null;
				if (flag2)
				{
					this.QuaiVat_TrangThai.Enabled = false;
					this.QuaiVat_TrangThai.Close();
					this.QuaiVat_TrangThai.Dispose();
					this.QuaiVat_TrangThai = null;
				}
				bool flag3 = this.Npc != null;
				if (flag3)
				{
					bool flag4 = this.Npc.TrangThai_BatThuong != null;
					if (flag4)
					{
						this.Npc.TrangThai_BatThuong.Remove(this.FLD_PID);
					}
					this.Dispose();
				}
				else
				{
					bool flag5 = this.Play != null;
					if (flag5)
					{
						bool flag6 = this.Play.TrangThai_MatMau_BatThuong != null;
						if (flag6)
						{
							this.Play.TrangThai_MatMau_BatThuong.Remove(this.FLD_PID);
						}
						this.Play.UpdateCharacterData(this.Play);
						this.Play.UpdateEquipmentEffects(0);
						this.Play.StatusEffect_DiThuong(this.FLD_PID, 0, 0, 0);
						this.Play.UpdateMartialArtsAndStatus();
						this.Dispose();
					}
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, string.Concat(new object[]
				{
					"TrangThai_MatMau_BatThuong类 ThoiGianKetThucSuKien error：[",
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

		// Token: 0x0600150D RID: 5389 RVA: 0x001EB848 File Offset: 0x001E9A48
		public void StatusEffect(int DiThuong_ID, int SwitchOnOff, int DiThuong_SoLuong, int ThoiGian)
		{
			bool flag = World.jlMsg == 1;
			if (flag)
			{
				Form1.WriteLine(0, "TrangThai_XanhLam_BatThuong类-TrangThaiHieuQua");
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

		// Token: 0x0400111C RID: 4380
		public Timer QuaiVat_TrangThai;

		// Token: 0x0400111D RID: 4381
		public Timer DiThuongMatMauThoiGian;

		// Token: 0x0400111E RID: 4382
		public Timer NhanVatTrangThai;

		// Token: 0x0400111F RID: 4383
		public double ycztsl;

		// Token: 0x04001120 RID: 4384
		public DateTime time;

		// Token: 0x04001121 RID: 4385
		public Players Play;

		// Token: 0x04001122 RID: 4386
		public NpcClass Npc;

		// Token: 0x04001123 RID: 4387
		public int NpcPlayId;

		// Token: 0x04001124 RID: 4388
		private int _FLD_PID;
	}
}
