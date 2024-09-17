using System;

namespace RxjhServer
{
	// Token: 0x0200008E RID: 142
	public class MoveVector
	{
		// Token: 0x0600088B RID: 2187 RVA: 0x00056E18 File Offset: 0x00055018
		public MoveVector(Players players_0, float float_8, float float_9, float float_10)
		{
			this.dateTime_0 = DateTime.Now;
			this.float_0 = float_8;
			this.float_1 = float_9;
			this.float_2 = float_10;
			this.float_3 = players_0.NhanVatToaDo_X;
			this.float_4 = players_0.NhanVatToaDo_Y;
			this.float_5 = players_0.NhanVatToaDo_Z;
			this.float_7 = players_0.Speed;
			float num = float_8 - players_0.NhanVatToaDo_X;
			float num2 = float_9 - players_0.NhanVatToaDo_Y;
			this.float_6 = (float)Math.Sqrt((double)num * (double)num + (double)num2 * (double)num2) / (players_0.Speed / 1000f);
		}

		// Token: 0x0600088C RID: 2188 RVA: 0x00056EB4 File Offset: 0x000550B4
		public MoveVector(Players players_0, float float_8, float float_9, float float_10, float float_11, float float_12, float float_13)
		{
			this.dateTime_0 = DateTime.Now;
			this.float_0 = float_8;
			this.float_1 = float_9;
			this.float_2 = float_10;
			this.float_3 = float_11;
			this.float_4 = float_12;
			this.float_5 = float_13;
			this.float_7 = players_0.Speed;
			float num = float_8 - players_0.NhanVatToaDo_X;
			float num2 = float_9 - players_0.NhanVatToaDo_Y;
			this.float_6 = (float)Math.Sqrt((double)num * (double)num + (double)num2 * (double)num2) / (players_0.Speed / 1000f);
		}

		// Token: 0x0600088D RID: 2189 RVA: 0x00056F44 File Offset: 0x00055144
		public void Get(out float float_8, out float float_9, out float float_10)
		{
			float num = (float)DateTime.Now.Subtract(this.dateTime_0).TotalMilliseconds / this.float_6;
			bool flag = (double)this.float_6 != 15.0 && (double)num <= 31.0;
			if (flag)
			{
				float num2 = this.float_0 - this.float_3;
				float num3 = this.float_1 - this.float_4;
				double num4 = (double)this.float_2 - (double)this.float_5;
				float num5 = num2 * num;
				float num6 = num3 * num;
				double num7 = (double)num;
				float num8 = (float)(num4 * num7);
				float_8 = this.float_3 + num5;
				float_9 = this.float_4 + num6;
				float_10 = this.float_5 + num8;
			}
			else
			{
				float_8 = this.float_0;
				float_9 = this.float_1;
				float_10 = this.float_2;
			}
		}

		// Token: 0x0600088E RID: 2190 RVA: 0x00057028 File Offset: 0x00055228
		public bool NearDestination()
		{
			return DateTime.Now.Subtract(this.dateTime_0).TotalMilliseconds - (double)this.float_6 < 1000.0;
		}

		// Token: 0x0600088F RID: 2191 RVA: 0x00057068 File Offset: 0x00055268
		public bool ReachDestination()
		{
			return DateTime.Now.Subtract(this.dateTime_0).TotalMilliseconds / (double)this.float_6 > 1.0 || (double)this.float_6 == 0.0;
		}

		// Token: 0x06000890 RID: 2192 RVA: 0x000570C0 File Offset: 0x000552C0
		public void Update(float float_8, float float_9, float float_10, float float_11)
		{
			this.Get(out this.float_3, out this.float_4, out this.float_5);
			this.dateTime_0 = DateTime.Now;
			float num = float_8 - this.float_3;
			float num2 = float_9 - this.float_4;
			this.float_0 = float_8;
			this.float_1 = float_9;
			this.float_2 = float_10;
			this.float_6 = (float)Math.Sqrt((double)num * (double)num + (double)num2 * (double)num2) / (float_11 / 1000f);
		}

		// Token: 0x040005AA RID: 1450
		private float float_0;

		// Token: 0x040005AB RID: 1451
		private float float_1;

		// Token: 0x040005AC RID: 1452
		private float float_2;

		// Token: 0x040005AD RID: 1453
		private float float_3;

		// Token: 0x040005AE RID: 1454
		private float float_4;

		// Token: 0x040005AF RID: 1455
		private float float_5;

		// Token: 0x040005B0 RID: 1456
		private float float_6;

		// Token: 0x040005B1 RID: 1457
		private float float_7;

		// Token: 0x040005B2 RID: 1458
		private DateTime dateTime_0;
	}
}
