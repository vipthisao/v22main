using System;

namespace RxjhServer
{
	// Token: 0x02000127 RID: 295
	public class X_Thuoc_Tinh
	{
		// Token: 0x170006A6 RID: 1702
		// (get) Token: 0x060018C4 RID: 6340 RVA: 0x001FAF18 File Offset: 0x001F9118
		// (set) Token: 0x060018C5 RID: 6341 RVA: 0x000080D0 File Offset: 0x000062D0
		public double FLD_ThemVao1
		{
			get
			{
				return this._FLD_ThemVao1;
			}
			set
			{
				this._FLD_ThemVao1 = value;
			}
		}

		// Token: 0x170006A7 RID: 1703
		// (get) Token: 0x060018C6 RID: 6342 RVA: 0x001FAF30 File Offset: 0x001F9130
		// (set) Token: 0x060018C7 RID: 6343 RVA: 0x000080DA File Offset: 0x000062DA
		public double FLD_ThemVao2
		{
			get
			{
				return this._FLD_ThemVao2;
			}
			set
			{
				this._FLD_ThemVao2 = value;
			}
		}

		// Token: 0x060018C8 RID: 6344 RVA: 0x000080E4 File Offset: 0x000062E4
		public X_Thuoc_Tinh(double double_0, double double_1)
		{
			this.FLD_ThemVao1 = double_0;
			this.FLD_ThemVao2 = double_1;
		}

		// Token: 0x04001342 RID: 4930
		public double _FLD_ThemVao1;

		// Token: 0x04001343 RID: 4931
		public double _FLD_ThemVao2;
	}
}
