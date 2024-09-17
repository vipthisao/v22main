using System;

namespace RxjhServer
{
	// Token: 0x02000105 RID: 261
	public class X_Giai_Doan_Can_Vat_Pham_Loai
	{
		// Token: 0x1700050B RID: 1291
		// (get) Token: 0x0600153E RID: 5438 RVA: 0x001ED848 File Offset: 0x001EBA48
		// (set) Token: 0x0600153F RID: 5439 RVA: 0x00006FA8 File Offset: 0x000051A8
		public int QuaiVat_ID
		{
			get
			{
				return this.int_0;
			}
			set
			{
				this.int_0 = value;
			}
		}

		// Token: 0x1700050C RID: 1292
		// (get) Token: 0x06001540 RID: 5440 RVA: 0x001ED860 File Offset: 0x001EBA60
		// (set) Token: 0x06001541 RID: 5441 RVA: 0x00006FB2 File Offset: 0x000051B2
		public int VatPham_ID
		{
			get
			{
				return this.int_1;
			}
			set
			{
				this.int_1 = value;
			}
		}

		// Token: 0x1700050D RID: 1293
		// (get) Token: 0x06001542 RID: 5442 RVA: 0x001ED878 File Offset: 0x001EBA78
		// (set) Token: 0x06001543 RID: 5443 RVA: 0x00006FBC File Offset: 0x000051BC
		public int TongSoVatPham
		{
			get
			{
				return this.int_2;
			}
			set
			{
				this.int_2 = value;
			}
		}

		// Token: 0x1700050E RID: 1294
		// (get) Token: 0x06001544 RID: 5444 RVA: 0x001ED890 File Offset: 0x001EBA90
		// (set) Token: 0x06001545 RID: 5445 RVA: 0x00006FC6 File Offset: 0x000051C6
		public int ThucTe_CanSoLuong
		{
			get
			{
				return this.int_3;
			}
			set
			{
				this.int_3 = value;
			}
		}

		// Token: 0x04001144 RID: 4420
		private int int_0;

		// Token: 0x04001145 RID: 4421
		private int int_1;

		// Token: 0x04001146 RID: 4422
		private int int_2;

		// Token: 0x04001147 RID: 4423
		private int int_3;
	}
}
