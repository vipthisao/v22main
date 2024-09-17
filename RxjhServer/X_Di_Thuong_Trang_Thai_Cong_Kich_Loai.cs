using System;
using System.Timers;
using RxjhServer.HelperTools;

namespace RxjhServer
{
	// Token: 0x02000101 RID: 257
	public class X_Di_Thuong_Trang_Thai_Cong_Kich_Loai : IDisposable
	{
		// Token: 0x17000504 RID: 1284
		// (get) Token: 0x06001518 RID: 5400 RVA: 0x001EC044 File Offset: 0x001EA244
		// (set) Token: 0x06001519 RID: 5401 RVA: 0x00006F62 File Offset: 0x00005162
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

		// Token: 0x0600151A RID: 5402 RVA: 0x001EC05C File Offset: 0x001EA25C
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

		// Token: 0x0600151B RID: 5403 RVA: 0x001EC0C8 File Offset: 0x001EA2C8
		public X_Di_Thuong_Trang_Thai_Cong_Kich_Loai(Players Play_, int ThoiGian, int DiThuong_ID, int DiThuong_SoLuong)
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

		// Token: 0x0600151C RID: 5404 RVA: 0x001EC17C File Offset: 0x001EA37C
		public void TimeEndEvent1(object sender, ElapsedEventArgs e)
		{
			bool flag = World.jlMsg == 1;
			if (flag)
			{
				Form1.WriteLine(0, "TimeEndEvent1");
			}
			this.ThoiGianKetThucSuKien();
		}

		// Token: 0x0600151D RID: 5405 RVA: 0x001EC1AC File Offset: 0x001EA3AC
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
					bool flag3 = this.FLD_PID == 1;
					if (flag3)
					{
						this.Play.FLD_DuocPham_GiamBotCongKich += 0.2;
						this.Play.UpdateMartialArtsAndStatus();
					}
					bool flag4 = this.FLD_PID == 13;
					if (flag4)
					{
						this.Play.FLD_DuocPham_GiamBotCongKich += 0.1;
						this.Play.UpdateMartialArtsAndStatus();
					}
					bool flag5 = this.Play.TrangThai_TanCong_BatThuong != null;
					if (flag5)
					{
						this.Play.TrangThai_TanCong_BatThuong.Remove(this.FLD_PID);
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

		// Token: 0x0600151E RID: 5406 RVA: 0x001EC328 File Offset: 0x001EA528
		public void StatusEffect(int DiThuong_ID, int SwitchOnOff, int DiThuong_SoLuong, int ThoiGian)
		{
			byte[] array = Converter.hexStringToByte("AA5546003527401538008C0300002C0100000900000001000000000000006016A2496016A2492600000014000000000000008C030000E80300000900000001000000000000000000000055AA");
			Buffer.BlockCopy(BitConverter.GetBytes(DiThuong_ID), 0, array, 18, 4);
			Buffer.BlockCopy(BitConverter.GetBytes(DiThuong_ID), 0, array, 58, 4);
			Buffer.BlockCopy(BitConverter.GetBytes(SwitchOnOff), 0, array, 22, 4);
			Buffer.BlockCopy(BitConverter.GetBytes(SwitchOnOff), 0, array, 62, 4);
			Buffer.BlockCopy(BitConverter.GetBytes(ThoiGian), 0, array, 38, 4);
			Buffer.BlockCopy(BitConverter.GetBytes(DiThuong_SoLuong), 0, array, 42, 4);
			bool flag = this.Play != null;
			if (flag)
			{
				Buffer.BlockCopy(BitConverter.GetBytes(this.Play.CharacterFullServerID), 0, array, 14, 2);
				Buffer.BlockCopy(BitConverter.GetBytes(this.Play.CharacterFullServerID), 0, array, 4, 2);
				bool flag2 = this.Play.Client != null;
				if (flag2)
				{
					this.Play.Client.SendMultiplePackage(array, array.Length);
				}
				this.Play.SendMultiplePacketsOfCurrentRangeBroadcastData(array, array.Length);
			}
		}

		// Token: 0x0400112E RID: 4398
		public Timer NhanVatTrangThai;

		// Token: 0x0400112F RID: 4399
		public DateTime time;

		// Token: 0x04001130 RID: 4400
		public Players Play;

		// Token: 0x04001131 RID: 4401
		private int _FLD_PID;
	}
}
