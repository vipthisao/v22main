using System;
using System.Timers;

namespace RxjhServer
{
	// Token: 0x02000128 RID: 296
	public class X_Tien_Ma_Chien_Tuan_Hoan_Thong_Cao : IDisposable
	{
		// Token: 0x060018C9 RID: 6345 RVA: 0x001FAF48 File Offset: 0x001F9148
		public X_Tien_Ma_Chien_Tuan_Hoan_Thong_Cao()
		{
			try
			{
				this.kssj = DateTime.Now.AddMinutes(3.0);
				this.ThoiGian1 = new Timer(20000.0);
				this.ThoiGian1.Elapsed += this.TimeEndEvent1;
				this.ThoiGian1.Enabled = true;
				this.ThoiGian1.AutoReset = true;
				this.TimeEndEvent1(null, null);
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "Tiên Ma chiến tuần hoàn ThongBao error：" + ((ex != null) ? ex.ToString() : null));
			}
		}

		// Token: 0x060018CA RID: 6346 RVA: 0x001FB000 File Offset: 0x001F9200
		public void TimeEndEvent1(object sender, ElapsedEventArgs e)
		{
			try
			{
				int num = (int)this.kssj.Subtract(DateTime.Now).TotalSeconds;
				bool flag = num <= 0;
				if (flag)
				{
					num = 0;
				}
				this.kssjint = num;
				foreach (Players players in World.allConnectedChars.Values)
				{
					bool flag2 = players.NhanVatToaDo_BanDo == 801;
					if (flag2)
					{
						players.GuiDi_TheLucChien_TinTuc_TranChienSapBatDau(this.kssjint);
						players.GuiDi_TheLucChien_DemNguoc(this.kssjint);
					}
					else
					{
						bool flag3 = players.Player_Job_leve >= 2 && players.NhanVatToaDo_BanDo != 801;
						if (flag3)
						{
							players.Send_TheLucChien_HeThong_Packet(1, 1, 2);
						}
					}
				}
				bool flag4 = this.kssjint <= 0;
				if (flag4)
				{
					this.Dispose();
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "Tiên Ma chiến tuần hoàn ThongBao TimeEndEvent1 error：" + ((ex != null) ? ex.ToString() : null));
			}
		}

		// Token: 0x060018CB RID: 6347 RVA: 0x001FB138 File Offset: 0x001F9338
		public void Dispose()
		{
			try
			{
				bool flag = this.ThoiGian1 != null;
				if (flag)
				{
					this.ThoiGian1.Enabled = false;
					this.ThoiGian1.Close();
					this.ThoiGian1.Dispose();
					this.ThoiGian1 = null;
				}
				bool flag2 = World.TienMaChienThongBao != null;
				if (flag2)
				{
					World.TienMaChienThongBao = null;
				}
			}
			catch
			{
			}
		}

		// Token: 0x04001344 RID: 4932
		private Timer ThoiGian1;

		// Token: 0x04001345 RID: 4933
		private DateTime kssj;

		// Token: 0x04001346 RID: 4934
		private int kssjint;
	}
}
