using System;

namespace RxjhServer
{
	// Token: 0x0200003E RID: 62
	public class CheckinClass
	{
		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x06000374 RID: 884 RVA: 0x0001DE74 File Offset: 0x0001C074
		// (set) Token: 0x06000375 RID: 885 RVA: 0x000033AA File Offset: 0x000015AA
		public int ID
		{
			get
			{
				return this._ID;
			}
			set
			{
				this._ID = value;
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x06000376 RID: 886 RVA: 0x0001DE8C File Offset: 0x0001C08C
		// (set) Token: 0x06000377 RID: 887 RVA: 0x000033B4 File Offset: 0x000015B4
		public string FLD_Item
		{
			get
			{
				return this._FLD_Item;
			}
			set
			{
				this._FLD_Item = value;
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x06000378 RID: 888 RVA: 0x0001DEA4 File Offset: 0x0001C0A4
		// (set) Token: 0x06000379 RID: 889 RVA: 0x000033BE File Offset: 0x000015BE
		public string FLD_Item_Name
		{
			get
			{
				return this._FLD_Item_Name;
			}
			set
			{
				this._FLD_Item_Name = value;
			}
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x0600037A RID: 890 RVA: 0x0001DEBC File Offset: 0x0001C0BC
		// (set) Token: 0x0600037B RID: 891 RVA: 0x000033C8 File Offset: 0x000015C8
		public string FLD_ItemVIP
		{
			get
			{
				return this._FLD_ItemVIP;
			}
			set
			{
				this._FLD_ItemVIP = value;
			}
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x0600037C RID: 892 RVA: 0x0001DED4 File Offset: 0x0001C0D4
		// (set) Token: 0x0600037D RID: 893 RVA: 0x000033D2 File Offset: 0x000015D2
		public string FLD_ItemVIP_Name
		{
			get
			{
				return this._FLD_ItemVIP_Name;
			}
			set
			{
				this._FLD_ItemVIP_Name = value;
			}
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x0600037E RID: 894 RVA: 0x0001DEEC File Offset: 0x0001C0EC
		// (set) Token: 0x0600037F RID: 895 RVA: 0x000033DC File Offset: 0x000015DC
		public DateTime FLD_Time
		{
			get
			{
				return this._FLD_Time;
			}
			set
			{
				this._FLD_Time = value;
			}
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x06000380 RID: 896 RVA: 0x0001DF04 File Offset: 0x0001C104
		// (set) Token: 0x06000381 RID: 897 RVA: 0x000033E6 File Offset: 0x000015E6
		public string FLD_CheckCode
		{
			get
			{
				return this._FLD_CheckCode;
			}
			set
			{
				this._FLD_CheckCode = value;
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x06000382 RID: 898 RVA: 0x0001DF1C File Offset: 0x0001C11C
		// (set) Token: 0x06000383 RID: 899 RVA: 0x000033F0 File Offset: 0x000015F0
		public string FLD_CheckCodeVIP
		{
			get
			{
				return this._FLD_CheckCodeVIP;
			}
			set
			{
				this._FLD_CheckCodeVIP = value;
			}
		}

		// Token: 0x04000176 RID: 374
		private int _ID;

		// Token: 0x04000177 RID: 375
		private string _FLD_Item;

		// Token: 0x04000178 RID: 376
		private string _FLD_Item_Name;

		// Token: 0x04000179 RID: 377
		private string _FLD_ItemVIP;

		// Token: 0x0400017A RID: 378
		private string _FLD_ItemVIP_Name;

		// Token: 0x0400017B RID: 379
		private DateTime _FLD_Time;

		// Token: 0x0400017C RID: 380
		private string _FLD_CheckCode;

		// Token: 0x0400017D RID: 381
		private string _FLD_CheckCodeVIP;
	}
}
