using System;
using System.Timers;
using RxjhServer.HelperTools;

namespace RxjhServer
{
	// Token: 0x02000103 RID: 259
	public class X_Di_Thuong_Trang_Thai_Phong_Ngu_Loai : IDisposable
	{
		// Token: 0x17000508 RID: 1288
		// (get) Token: 0x06001532 RID: 5426 RVA: 0x001ED470 File Offset: 0x001EB670
		// (set) Token: 0x06001533 RID: 5427 RVA: 0x00006F8A File Offset: 0x0000518A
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

		// Token: 0x06001534 RID: 5428 RVA: 0x001ED488 File Offset: 0x001EB688
		public void Dispose()
		{
			bool flag = World.jlMsg == 1;
			if (flag)
			{
				Form1.WriteLine(0, "TrangThai_BatThuongClass-Dispose");
			}
			bool flag2 = this.NhanVatTrangThai != null;
			if (flag2)
			{
				this.NhanVatTrangThai.Enabled = false;
				this.NhanVatTrangThai.Close();
				this.NhanVatTrangThai.Dispose();
				this.NhanVatTrangThai = null;
			}
			this.Play = null;
		}

		// Token: 0x06001535 RID: 5429 RVA: 0x001ED4F4 File Offset: 0x001EB6F4
		public X_Di_Thuong_Trang_Thai_Phong_Ngu_Loai(Players Play_, int ThoiGian, int DiThuong_ID, int DiThuong_SoLuong)
		{
			bool flag = World.jlMsg == 1;
			if (flag)
			{
				Form1.WriteLine(0, "TrangThai_BatThuongClass-NEW");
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

		// Token: 0x06001536 RID: 5430 RVA: 0x001ED5A8 File Offset: 0x001EB7A8
		public void TimeEndEvent1(object sender, ElapsedEventArgs e)
		{
			bool flag = World.jlMsg == 1;
			if (flag)
			{
				Form1.WriteLine(0, "TimeEndEvent1");
			}
			this.ThoiGianKetThucSuKien();
		}

		// Token: 0x06001537 RID: 5431 RVA: 0x001ED5D8 File Offset: 0x001EB7D8
		public void ThoiGianKetThucSuKien()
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
					bool flag3 = this.FLD_PID == 14;
					if (flag3)
					{
						this.Play.FLD_DuocPham_GiamBotPhongNgu += 0.1;
						this.Play.UpdateMartialArtsAndStatus();
					}
					bool flag4 = this.Play.TrangThai_PhongThu_BatThuong != null;
					if (flag4)
					{
						this.Play.TrangThai_PhongThu_BatThuong.Remove(this.FLD_PID);
					}
					this.StatusEffect(this.FLD_PID, 0, 0, 0);
					this.Dispose();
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

		// Token: 0x06001538 RID: 5432 RVA: 0x001ED700 File Offset: 0x001EB900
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
		}

		// Token: 0x0400113E RID: 4414
		public Timer NhanVatTrangThai;

		// Token: 0x0400113F RID: 4415
		public DateTime time;

		// Token: 0x04001140 RID: 4416
		public Players Play;

		// Token: 0x04001141 RID: 4417
		private int _FLD_PID;
	}
}
