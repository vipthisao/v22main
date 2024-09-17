using System;

namespace RxjhServer
{
	// Token: 0x02000086 RID: 134
	public class MemberOfflineClass
	{
		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x06000818 RID: 2072 RVA: 0x00053A48 File Offset: 0x00051C48
		// (set) Token: 0x06000819 RID: 2073 RVA: 0x000046BF File Offset: 0x000028BF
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

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x0600081A RID: 2074 RVA: 0x00053A60 File Offset: 0x00051C60
		// (set) Token: 0x0600081B RID: 2075 RVA: 0x000046C9 File Offset: 0x000028C9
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

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x0600081C RID: 2076 RVA: 0x00053A78 File Offset: 0x00051C78
		// (set) Token: 0x0600081D RID: 2077 RVA: 0x000046D3 File Offset: 0x000028D3
		public string UserName
		{
			get
			{
				return this._UserName;
			}
			set
			{
				this._UserName = value;
			}
		}

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x0600081E RID: 2078 RVA: 0x00053A90 File Offset: 0x00051C90
		// (set) Token: 0x0600081F RID: 2079 RVA: 0x000046DD File Offset: 0x000028DD
		public byte[] Item_In_Bag_Offline
		{
			get
			{
				return this._Item_In_Bag_Offline;
			}
			set
			{
				this._Item_In_Bag_Offline = value;
			}
		}

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x06000820 RID: 2080 RVA: 0x00053AA8 File Offset: 0x00051CA8
		// (set) Token: 0x06000821 RID: 2081 RVA: 0x000046E7 File Offset: 0x000028E7
		public byte[] Item_Wear_Offline
		{
			get
			{
				return this._Item_Wear_Offline;
			}
			set
			{
				this._Item_Wear_Offline = value;
			}
		}

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x06000822 RID: 2082 RVA: 0x00053AC0 File Offset: 0x00051CC0
		// (set) Token: 0x06000823 RID: 2083 RVA: 0x000046F1 File Offset: 0x000028F1
		public byte[] Item_Store_Offline
		{
			get
			{
				return this._Item_Store_Offline;
			}
			set
			{
				this._Item_Store_Offline = value;
			}
		}

		// Token: 0x06000824 RID: 2084 RVA: 0x00053AD8 File Offset: 0x00051CD8
		public void Set_Packet_Item_Offline()
		{
			this.Packet_Item_Offline = new X_Vat_Pham_Loai[96];
			byte[] item_In_Bag_Offline = this.Item_In_Bag_Offline;
			for (int i = 0; i < 96; i++)
			{
				byte[] array = new byte[(World.GameVersion <= 14.0) ? 76 : 73];
				bool flag = item_In_Bag_Offline.Length < i * ((World.GameVersion <= 14.0) ? 76 : 73) + ((World.GameVersion <= 14.0) ? 76 : 73);
				if (flag)
				{
					this.Packet_Item_Offline[i] = new X_Vat_Pham_Loai(array, i);
				}
				else
				{
					try
					{
						Buffer.BlockCopy(item_In_Bag_Offline, i * ((World.GameVersion <= 14.0) ? 76 : 73), array, 0, (World.GameVersion <= 14.0) ? 76 : 73);
					}
					catch (Exception ex)
					{
						string text = i.ToString();
						string text2 = " ";
						Exception ex2 = ex;
						Console.WriteLine(text + text2 + ((ex2 != null) ? ex2.ToString() : null));
					}
					this.Packet_Item_Offline[i] = new X_Vat_Pham_Loai(array, i);
					byte[] array2 = new byte[4];
					Buffer.BlockCopy(this.Packet_Item_Offline[i].VatPham_byte, 56, array2, 0, 4);
				}
			}
		}

		// Token: 0x06000825 RID: 2085 RVA: 0x00053C2C File Offset: 0x00051E2C
		public void Set_Packet_ItemWear_Offline()
		{
			this.Packet_ItemWear_Offline = new X_Vat_Pham_Loai[16];
			byte[] item_Wear_Offline = this.Item_Wear_Offline;
			for (int i = 0; i < 16; i++)
			{
				byte[] array = new byte[(World.GameVersion <= 14.0) ? 76 : 73];
				bool flag = item_Wear_Offline.Length < i * ((World.GameVersion <= 14.0) ? 76 : 73) + ((World.GameVersion <= 14.0) ? 76 : 73);
				if (flag)
				{
					this.Packet_ItemWear_Offline[i] = new X_Vat_Pham_Loai(array, i);
				}
				else
				{
					try
					{
						Buffer.BlockCopy(item_Wear_Offline, i * ((World.GameVersion <= 14.0) ? 76 : 73), array, 0, (World.GameVersion <= 14.0) ? 76 : 73);
					}
					catch (Exception ex)
					{
						string text = i.ToString();
						string text2 = " ";
						Exception ex2 = ex;
						Console.WriteLine(text + text2 + ((ex2 != null) ? ex2.ToString() : null));
					}
					this.Packet_ItemWear_Offline[i] = new X_Vat_Pham_Loai(array, i);
					byte[] array2 = new byte[4];
					Buffer.BlockCopy(this.Packet_ItemWear_Offline[i].VatPham_byte, 56, array2, 0, 4);
				}
			}
		}

		// Token: 0x06000826 RID: 2086 RVA: 0x00053D80 File Offset: 0x00051F80
		public void Set_Packet_Store_Offline()
		{
			bool flag = this.Item_Store_Offline != null;
			if (flag)
			{
				this.Packet_Store_Offline = new X_Vat_Pham_Loai[60];
				byte[] item_Store_Offline = this.Item_Store_Offline;
				for (int i = 0; i < 60; i++)
				{
					byte[] array = new byte[(World.GameVersion <= 14.0) ? 76 : 73];
					bool flag2 = item_Store_Offline.Length < i * ((World.GameVersion <= 14.0) ? 76 : 73) + ((World.GameVersion <= 14.0) ? 76 : 73);
					if (flag2)
					{
						this.Packet_Store_Offline[i] = new X_Vat_Pham_Loai(array, i);
					}
					else
					{
						try
						{
							Buffer.BlockCopy(item_Store_Offline, i * ((World.GameVersion <= 14.0) ? 76 : 73), array, 0, (World.GameVersion <= 14.0) ? 76 : 73);
						}
						catch (Exception ex)
						{
							string text = i.ToString();
							string text2 = " ";
							Exception ex2 = ex;
							Console.WriteLine(text + text2 + ((ex2 != null) ? ex2.ToString() : null));
						}
						this.Packet_Store_Offline[i] = new X_Vat_Pham_Loai(array, i);
						byte[] array2 = new byte[4];
						Buffer.BlockCopy(this.Packet_Store_Offline[i].VatPham_byte, 56, array2, 0, 4);
					}
				}
			}
		}

		// Token: 0x04000584 RID: 1412
		private int _ID;

		// Token: 0x04000585 RID: 1413
		private string _UserID;

		// Token: 0x04000586 RID: 1414
		private string _UserName;

		// Token: 0x04000587 RID: 1415
		private byte[] _Item_In_Bag_Offline;

		// Token: 0x04000588 RID: 1416
		private byte[] _Item_Wear_Offline;

		// Token: 0x04000589 RID: 1417
		private byte[] _Item_Store_Offline;

		// Token: 0x0400058A RID: 1418
		public X_Vat_Pham_Loai[] Packet_Item_Offline;

		// Token: 0x0400058B RID: 1419
		public X_Vat_Pham_Loai[] Packet_ItemWear_Offline;

		// Token: 0x0400058C RID: 1420
		public X_Vat_Pham_Loai[] Packet_Store_Offline;
	}
}
