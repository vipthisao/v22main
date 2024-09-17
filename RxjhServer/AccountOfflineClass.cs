using System;

namespace RxjhServer
{
	// Token: 0x0200002F RID: 47
	public class AccountOfflineClass
	{
		// Token: 0x1700005F RID: 95
		// (get) Token: 0x06000238 RID: 568 RVA: 0x00016644 File Offset: 0x00014844
		// (set) Token: 0x06000239 RID: 569 RVA: 0x00002F93 File Offset: 0x00001193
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

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x0600023A RID: 570 RVA: 0x0001665C File Offset: 0x0001485C
		// (set) Token: 0x0600023B RID: 571 RVA: 0x00002F9D File Offset: 0x0000119D
		public string UserID
		{
			get
			{
				return this._UserID;
			}
			set
			{
				this._UserID = value;
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x0600023C RID: 572 RVA: 0x00016674 File Offset: 0x00014874
		// (set) Token: 0x0600023D RID: 573 RVA: 0x00002FA7 File Offset: 0x000011A7
		public int Online
		{
			get
			{
				return this._Online;
			}
			set
			{
				this._Online = value;
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x0600023E RID: 574 RVA: 0x0001668C File Offset: 0x0001488C
		// (set) Token: 0x0600023F RID: 575 RVA: 0x00002FB1 File Offset: 0x000011B1
		public byte[] Item_PublicStore_Offline
		{
			get
			{
				return this._Item_PublicStore_Offline;
			}
			set
			{
				this._Item_PublicStore_Offline = value;
			}
		}

		// Token: 0x06000240 RID: 576 RVA: 0x000166A4 File Offset: 0x000148A4
		public void Set_Packet_PublicStore_Offline()
		{
			bool flag = this.Item_PublicStore_Offline != null;
			if (flag)
			{
				this.Packet_PublicStore_Offline = new X_Vat_Pham_Loai[66];
				byte[] item_PublicStore_Offline = this.Item_PublicStore_Offline;
				for (int i = 0; i < 60; i++)
				{
					byte[] array = new byte[(World.GameVersion <= 14.0) ? 76 : 73];
					bool flag2 = item_PublicStore_Offline.Length < i * ((World.GameVersion <= 14.0) ? 76 : 73) + ((World.GameVersion <= 14.0) ? 76 : 73);
					if (flag2)
					{
						this.Packet_PublicStore_Offline[i] = new X_Vat_Pham_Loai(array, i);
					}
					else
					{
						try
						{
							Buffer.BlockCopy(item_PublicStore_Offline, i * ((World.GameVersion <= 14.0) ? 76 : 73), array, 0, (World.GameVersion <= 14.0) ? 76 : 73);
						}
						catch (Exception ex)
						{
							string text = i.ToString();
							string text2 = " ";
							Exception ex2 = ex;
							Console.WriteLine(text + text2 + ((ex2 != null) ? ex2.ToString() : null));
						}
						this.Packet_PublicStore_Offline[i] = new X_Vat_Pham_Loai(array, i);
						byte[] array2 = new byte[4];
						Buffer.BlockCopy(this.Packet_PublicStore_Offline[i].VatPham_byte, 56, array2, 0, 4);
					}
				}
			}
		}

		// Token: 0x040000E9 RID: 233
		private int _ID;

		// Token: 0x040000EA RID: 234
		private string _UserID;

		// Token: 0x040000EB RID: 235
		private int _Online;

		// Token: 0x040000EC RID: 236
		private byte[] _Item_PublicStore_Offline;

		// Token: 0x040000ED RID: 237
		public X_Vat_Pham_Loai[] Packet_PublicStore_Offline;
	}
}
