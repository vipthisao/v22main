using System;
using System.Timers;
using RxjhServer.HelperTools;

namespace RxjhServer
{
	// Token: 0x02000100 RID: 256
	public class X_Di_Thuong_Roi_Lam_Trang_Thai_Loai : IDisposable
	{
		// Token: 0x17000503 RID: 1283
		// (get) Token: 0x0600150E RID: 5390 RVA: 0x001EB9B8 File Offset: 0x001E9BB8
		// (set) Token: 0x0600150F RID: 5391 RVA: 0x00006F58 File Offset: 0x00005158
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

		// Token: 0x06001510 RID: 5392 RVA: 0x001EB9D0 File Offset: 0x001E9BD0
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
			bool flag4 = this.DiThuongRoiLam_ThoiGian != null;
			if (flag4)
			{
				this.DiThuongRoiLam_ThoiGian.Enabled = false;
				this.DiThuongRoiLam_ThoiGian.Close();
				this.DiThuongRoiLam_ThoiGian.Dispose();
				this.DiThuongRoiLam_ThoiGian = null;
			}
			this.Play = null;
			this.Npc = null;
		}

		// Token: 0x06001511 RID: 5393 RVA: 0x001EBAB8 File Offset: 0x001E9CB8
		public X_Di_Thuong_Roi_Lam_Trang_Thai_Loai(Players Play_, int ThoiGian, int DiThuong_ID, int DiThuong_SoLuong)
		{
			bool flag = World.jlMsg == 1;
			if (flag)
			{
				Form1.WriteLine(0, "TrangThai_XanhLam_BatThuong类-NEW");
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

		// Token: 0x06001512 RID: 5394 RVA: 0x001EBB6C File Offset: 0x001E9D6C
		public void TrangThai_BatThuongLoai_RoiLam(double ycztsll)
		{
			bool flag = World.jlMsg == 1;
			if (flag)
			{
				Form1.WriteLine(0, "TrangThai_XanhLam_BatThuong类-TrangThai_XanhLam_BatThuong类出血");
			}
			this.ycztsl = ycztsll;
			this.DiThuongRoiLam_ThoiGian = new Timer(1000.0);
			this.DiThuongRoiLam_ThoiGian.Elapsed += this.AbnormalBlueEvent;
			this.DiThuongRoiLam_ThoiGian.Enabled = true;
			this.DiThuongRoiLam_ThoiGian.AutoReset = true;
		}

		// Token: 0x06001513 RID: 5395 RVA: 0x001EBBE4 File Offset: 0x001E9DE4
		public void AbnormalBlueEvent(object sender, ElapsedEventArgs e)
		{
			bool flag = World.jlMsg == 1;
			if (flag)
			{
				Form1.WriteLine(0, "AbnormalBlueEvent");
			}
			bool flag2 = this.Play != null;
			if (flag2)
			{
				this.Play.NhanVat_MP -= (int)this.ycztsl;
				bool flag3 = this.Play.NhanVat_MP <= 0 && this.DiThuongRoiLam_ThoiGian != null;
				if (flag3)
				{
					this.DiThuongRoiLam_ThoiGian.Enabled = false;
					this.DiThuongRoiLam_ThoiGian.Close();
					this.DiThuongRoiLam_ThoiGian.Dispose();
					this.DiThuongRoiLam_ThoiGian = null;
				}
				this.Play.CapNhat_HP_MP_SP();
			}
		}

		// Token: 0x06001514 RID: 5396 RVA: 0x001EBC90 File Offset: 0x001E9E90
		public X_Di_Thuong_Roi_Lam_Trang_Thai_Loai(NpcClass Play_, int _NpcPlayId, int ThoiGian, int DiThuong_ID, int DiThuong_SoLuong)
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

		// Token: 0x06001515 RID: 5397 RVA: 0x001EBD1C File Offset: 0x001E9F1C
		public void TimeEndEvent1(object sender, ElapsedEventArgs e)
		{
			bool flag = World.jlMsg == 1;
			if (flag)
			{
				Form1.WriteLine(0, "TimeEndEvent1");
			}
			this.ThoiGianKetThucSuKien();
		}

		// Token: 0x06001516 RID: 5398 RVA: 0x001EBD4C File Offset: 0x001E9F4C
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
						bool flag6 = this.Play.TrangThai_XanhLam_BatThuong != null;
						if (flag6)
						{
							this.Play.TrangThai_XanhLam_BatThuong.Remove(this.FLD_PID);
						}
						this.StatusEffect(this.FLD_PID, 0, 0, 0);
						this.Dispose();
					}
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, string.Concat(new object[]
				{
					"TrangThai_XanhLam_BatThuong类 ThoiGianKetThucSuKien error：[",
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

		// Token: 0x06001517 RID: 5399 RVA: 0x001EBED4 File Offset: 0x001EA0D4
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

		// Token: 0x04001125 RID: 4389
		public Timer QuaiVat_TrangThai;

		// Token: 0x04001126 RID: 4390
		public Timer DiThuongRoiLam_ThoiGian;

		// Token: 0x04001127 RID: 4391
		public Timer NhanVatTrangThai;

		// Token: 0x04001128 RID: 4392
		public double ycztsl;

		// Token: 0x04001129 RID: 4393
		public DateTime time;

		// Token: 0x0400112A RID: 4394
		public Players Play;

		// Token: 0x0400112B RID: 4395
		public NpcClass Npc;

		// Token: 0x0400112C RID: 4396
		public int NpcPlayId;

		// Token: 0x0400112D RID: 4397
		private int _FLD_PID;
	}
}
