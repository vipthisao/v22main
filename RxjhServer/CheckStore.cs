using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms; 
namespace RxjhServer
{
	// Token: 0x0200003F RID: 63
	public partial class CheckStore : Form
	{
		// Token: 0x06000385 RID: 901 RVA: 0x000033FA File Offset: 0x000015FA
		public CheckStore()
		{
			this.InitializeComponent();
		}

		// Token: 0x06000386 RID: 902 RVA: 0x0001DF34 File Offset: 0x0001C134
		private void HideInventor()
		{
			foreach (PictureBox pictureBox in this.PublicWareHouse)
			{
				pictureBox.Visible = false;
			}
			foreach (PictureBox pictureBox2 in this.WareHouse)
			{
				pictureBox2.Visible = false;
			}
		}

		// Token: 0x06000387 RID: 903 RVA: 0x0001DFD4 File Offset: 0x0001C1D4
		private void HamTaoKhoRieng()
		{
			this.WareHouse = new List<PictureBox>();
			for (int i = 0; i < 60; i++)
			{
				string text = string.Format("KhoRiengViTri{0}", i);
				this.ViTriKhoDo = new PictureBox();
				this.ViTriKhoDo.Tag = i;
				this.ViTriKhoDo.BackColor = Color.Black;
				this.ViTriKhoDo.Size = new Size(32, 32);
				this.ViTriKhoDo.Visible = false;
				int num = i % 6;
				int num2 = i / 6;
				int num3 = 54 + 33 * num;
				int num4 = 97 + 35 * num2;
				Point point = new Point(num3, num4);
				this.ViTriKhoDo.Location = point;
				base.Controls.Add(this.ViTriKhoDo);
				this.WareHouse.Add(this.ViTriKhoDo);
				this.ViTriKhoDo.BringToFront();
				this.ViTriKhoDo.Click += this.HienThiInfo;
				this.ViTriKhoDo.Name = text;
			}
			this.GetKhoRiengItem();
		}

		// Token: 0x06000388 RID: 904 RVA: 0x0001E0F8 File Offset: 0x0001C2F8
		private void GetKhoRiengItem()
		{
			for (int i = 0; i < 60; i++)
			{
				int num = (int)this.Player.PersonalWarehouse[i].GetVatPham_ID;
				string text = string.Format("KhoRiengViTri{0}", i);
				foreach (PictureBox pictureBox in this.WareHouse)
				{
					bool flag = pictureBox.Name == text;
					if (flag)
					{
						bool flag2 = File.Exists(string.Format("Items\\{0}.jpg", num)) && num != 0;
						if (flag2)
						{
							pictureBox.Image = Image.FromFile(string.Format("Items\\{0}.jpg", num));
							pictureBox.Visible = true;
						}
						else
						{
							bool flag3 = File.Exists(string.Format("Items\\{0}.bmp", num)) && num != 0;
							if (flag3)
							{
								pictureBox.Image = Image.FromFile(string.Format("Items\\{0}.bmp", num));
								pictureBox.Visible = true;
							}
							else
							{
								pictureBox.Visible = false;
							}
						}
					}
				}
			}
		}

		// Token: 0x06000389 RID: 905 RVA: 0x0001E250 File Offset: 0x0001C450
		private void HamTaoKhoChung()
		{
			this.PublicWareHouse = new List<PictureBox>();
			for (int i = 0; i < 60; i++)
			{
				string text = string.Format("KhoChungViTri{0}", i);
				this.ViTriKhoDo = new PictureBox();
				this.ViTriKhoDo.Tag = i + 100;
				this.ViTriKhoDo.BackColor = Color.Black;
				this.ViTriKhoDo.Size = new Size(32, 32);
				this.ViTriKhoDo.Visible = false;
				int num = i % 6;
				int num2 = i / 6;
				int num3 = 342 + 33 * num;
				int num4 = 97 + 35 * num2;
				Point point = new Point(num3, num4);
				this.ViTriKhoDo.Location = point;
				base.Controls.Add(this.ViTriKhoDo);
				this.PublicWareHouse.Add(this.ViTriKhoDo);
				this.ViTriKhoDo.BringToFront();
				this.ViTriKhoDo.Click += this.HienThiInfo;
				this.ViTriKhoDo.Name = text;
			}
			this.GetKhoChungItem();
		}

		// Token: 0x0600038A RID: 906 RVA: 0x0001E37C File Offset: 0x0001C57C
		private void GetKhoChungItem()
		{
			for (int i = 0; i < 60; i++)
			{
				int num = (int)this.Player.PublicWarehouse[i].GetVatPham_ID;
				string text = string.Format("KhoChungViTri{0}", i);
				foreach (PictureBox pictureBox in this.PublicWareHouse)
				{
					bool flag = pictureBox.Name == text;
					if (flag)
					{
						bool flag2 = File.Exists(string.Format("Items\\{0}.jpg", num)) && num != 0;
						if (flag2)
						{
							pictureBox.Image = Image.FromFile(string.Format("Items\\{0}.jpg", num));
							pictureBox.Visible = true;
						}
						else
						{
							bool flag3 = File.Exists(string.Format("Items\\{0}.bmp", num)) && num != 0;
							if (flag3)
							{
								pictureBox.Image = Image.FromFile(string.Format("Items\\{0}.bmp", num));
								pictureBox.Visible = true;
							}
							else
							{
								pictureBox.Visible = false;
							}
						}
					}
				}
			}
		}

		// Token: 0x0600038B RID: 907 RVA: 0x0001E4D4 File Offset: 0x0001C6D4
		private void HienThiInfo(object sender, EventArgs e)
		{
			int num = Convert.ToInt32(((PictureBox)sender).Tag);
			bool flag = num < 100;
			if (flag)
			{
				bool flag2 = this.GetItemID(num, 0) != 0;
				if (flag2)
				{
					ItemInfo itemInfo = new ItemInfo(this.GetItemID(num, 0), this.GetItemSeri(num, 0), this.GetItemAmount(num, 0), this.GetItemName(num, 0), this.GetItemPhamChat(num, 0), this.GetItemCuongHoa(num, 0), this.GetItemLevel(num, 0), this.GetItemTheLuc(num, 0), this.GetItemGender(num, 0), this.GetItemOptionType(num, 1, 0), this.GetItemOptionLevel(num, 1, 0), this.GetItemOptionType(num, 2, 0), this.GetItemOptionLevel(num, 2, 0), this.GetItemOptionType(num, 3, 0), this.GetItemOptionLevel(num, 3, 0), this.GetItemOptionType(num, 4, 0), this.GetItemOptionLevel(num, 4, 0), this.GetThuocTinh(num, 0), this.GetThuocTinhLevel(num, 0), this.GetTinhNgo(num, 0), this.GetTrungCap(num, 0), this.GetKhoa(num, 0), 0, num, CheckStore.vplayer);
					itemInfo.ShowDialog();
				}
			}
			else
			{
				num -= 100;
				bool flag3 = this.GetItemID(num, 1) != 0;
				if (flag3)
				{
					ItemInfo itemInfo2 = new ItemInfo(this.GetItemID(num, 1), this.GetItemSeri(num, 1), this.GetItemAmount(num, 1), this.GetItemName(num, 1), this.GetItemPhamChat(num, 1), this.GetItemCuongHoa(num, 1), this.GetItemLevel(num, 1), this.GetItemTheLuc(num, 1), this.GetItemGender(num, 1), this.GetItemOptionType(num, 1, 1), this.GetItemOptionLevel(num, 1, 1), this.GetItemOptionType(num, 2, 1), this.GetItemOptionLevel(num, 2, 1), this.GetItemOptionType(num, 3, 1), this.GetItemOptionLevel(num, 3, 1), this.GetItemOptionType(num, 4, 1), this.GetItemOptionLevel(num, 4, 1), this.GetThuocTinh(num, 1), this.GetThuocTinhLevel(num, 1), this.GetTinhNgo(num, 1), this.GetTrungCap(num, 1), this.GetKhoa(num, 1), 1, num, CheckStore.vplayer);
					itemInfo2.ShowDialog();
				}
			}
		}

		// Token: 0x0600038C RID: 908 RVA: 0x0001E6D4 File Offset: 0x0001C8D4
		private string GetItemName(int index, int type)
		{
			bool flag = type == 0;
			string text;
			if (flag)
			{
				text = CheckStore.vplayer.Item_Wear[index].DatDuocVatPhamTen_XungHao();
			}
			else
			{
				text = CheckStore.vplayer.Item_In_Bag[index].DatDuocVatPhamTen_XungHao();
			}
			return text;
		}

		// Token: 0x0600038D RID: 909 RVA: 0x0001E718 File Offset: 0x0001C918
		private int GetItemAmount(int index, int type)
		{
			bool flag = type == 0;
			int num;
			if (flag)
			{
				num = CheckStore.vplayer.Item_Wear[index].GetVatPhamSoLuong;
			}
			else
			{
				num = CheckStore.vplayer.Item_In_Bag[index].GetVatPhamSoLuong;
			}
			return num;
		}

		// Token: 0x0600038E RID: 910 RVA: 0x0001E75C File Offset: 0x0001C95C
		private long GetItemSeri(int index, int type)
		{
			bool flag = type == 0;
			long num;
			if (flag)
			{
				num = CheckStore.vplayer.Item_Wear[index].GetItemGlobal_ID;
			}
			else
			{
				num = CheckStore.vplayer.Item_In_Bag[index].GetItemGlobal_ID;
			}
			return num;
		}

		// Token: 0x0600038F RID: 911 RVA: 0x0001E7A0 File Offset: 0x0001C9A0
		private int GetItemGender(int index, int type)
		{
			bool flag = type == 0;
			int num;
			if (flag)
			{
				num = CheckStore.vplayer.Item_Wear[index].GetGender();
			}
			else
			{
				num = CheckStore.vplayer.Item_In_Bag[index].GetGender();
			}
			return num;
		}

		// Token: 0x06000390 RID: 912 RVA: 0x0001E7E4 File Offset: 0x0001C9E4
		private int GetItemPhamChat(int index, int type)
		{
			bool flag = type == 0;
			int num;
			if (flag)
			{
				num = CheckStore.vplayer.Item_Wear[index].FLD_FJ_TienHoa;
			}
			else
			{
				num = CheckStore.vplayer.Item_In_Bag[index].FLD_FJ_TienHoa;
			}
			return num;
		}

		// Token: 0x06000391 RID: 913 RVA: 0x0001E828 File Offset: 0x0001CA28
		private int GetItemCuongHoa(int index, int type)
		{
			bool flag = type == 0;
			int num;
			if (flag)
			{
				num = CheckStore.vplayer.Item_Wear[index].FLD_CuongHoaSoLuong;
			}
			else
			{
				num = CheckStore.vplayer.Item_In_Bag[index].FLD_CuongHoaSoLuong;
			}
			return num;
		}

		// Token: 0x06000392 RID: 914 RVA: 0x0001E86C File Offset: 0x0001CA6C
		private int GetItemLevel(int index, int type)
		{
			bool flag = type == 0;
			ItmeClass itmeClass;
			if (flag)
			{
				itmeClass = ItmeClass.GetItmeID(this.GetItemID(index, 0));
			}
			else
			{
				itmeClass = ItmeClass.GetItmeID(this.GetItemID(index, 1));
			}
			return itmeClass.FLD_LEVEL;
		}

		// Token: 0x06000393 RID: 915 RVA: 0x0001E8B0 File Offset: 0x0001CAB0
		private int GetItemTheLuc(int index, int type)
		{
			bool flag = type == 0;
			ItmeClass itmeClass;
			if (flag)
			{
				itmeClass = ItmeClass.GetItmeID(this.GetItemID(index, 0));
			}
			else
			{
				itmeClass = ItmeClass.GetItmeID(this.GetItemID(index, 1));
			}
			return itmeClass.FLD_ZX;
		}

		// Token: 0x06000394 RID: 916 RVA: 0x0001E8F4 File Offset: 0x0001CAF4
		private int GetItemOptionType(int index, int SoDong, int type)
		{
			int num = 0;
			bool flag = type == 0;
			if (flag)
			{
				switch (SoDong)
				{
				case 1:
					num = CheckStore.vplayer.Item_Wear[index].ThuocTinh1.ThuocTinhLoaiHinh;
					break;
				case 2:
					num = CheckStore.vplayer.Item_Wear[index].ThuocTinh2.ThuocTinhLoaiHinh;
					break;
				case 3:
					num = CheckStore.vplayer.Item_Wear[index].ThuocTinh3.ThuocTinhLoaiHinh;
					break;
				case 4:
					num = CheckStore.vplayer.Item_Wear[index].ThuocTinh4.ThuocTinhLoaiHinh;
					break;
				}
			}
			else
			{
				switch (SoDong)
				{
				case 1:
					num = CheckStore.vplayer.Item_In_Bag[index].ThuocTinh1.ThuocTinhLoaiHinh;
					break;
				case 2:
					num = CheckStore.vplayer.Item_In_Bag[index].ThuocTinh2.ThuocTinhLoaiHinh;
					break;
				case 3:
					num = CheckStore.vplayer.Item_In_Bag[index].ThuocTinh3.ThuocTinhLoaiHinh;
					break;
				case 4:
					num = CheckStore.vplayer.Item_In_Bag[index].ThuocTinh4.ThuocTinhLoaiHinh;
					break;
				}
			}
			return num;
		}

		// Token: 0x06000395 RID: 917 RVA: 0x0001EA28 File Offset: 0x0001CC28
		private int GetItemOptionLevel(int index, int SoDong, int type)
		{
			int num = 0;
			bool flag = type == 0;
			if (flag)
			{
				switch (SoDong)
				{
				case 1:
					num = CheckStore.vplayer.Item_Wear[index].ThuocTinh1.ThuocTinhSoLuong;
					break;
				case 2:
					num = CheckStore.vplayer.Item_Wear[index].ThuocTinh2.ThuocTinhSoLuong;
					break;
				case 3:
					num = CheckStore.vplayer.Item_Wear[index].ThuocTinh3.ThuocTinhSoLuong;
					break;
				case 4:
					num = CheckStore.vplayer.Item_Wear[index].ThuocTinh4.ThuocTinhSoLuong;
					break;
				}
			}
			else
			{
				switch (SoDong)
				{
				case 1:
					num = CheckStore.vplayer.Item_In_Bag[index].ThuocTinh1.ThuocTinhSoLuong;
					break;
				case 2:
					num = CheckStore.vplayer.Item_In_Bag[index].ThuocTinh2.ThuocTinhSoLuong;
					break;
				case 3:
					num = CheckStore.vplayer.Item_In_Bag[index].ThuocTinh3.ThuocTinhSoLuong;
					break;
				case 4:
					num = CheckStore.vplayer.Item_In_Bag[index].ThuocTinh4.ThuocTinhSoLuong;
					break;
				}
			}
			return num;
		}

		// Token: 0x06000396 RID: 918 RVA: 0x0001EB5C File Offset: 0x0001CD5C
		private int GetThuocTinh(int index, int type)
		{
			bool flag = type == 0;
			int num;
			if (flag)
			{
				num = CheckStore.vplayer.Item_Wear[index].Get_Element_Type;
			}
			else
			{
				num = CheckStore.vplayer.Item_In_Bag[index].Get_Element_Type;
			}
			return num;
		}

		// Token: 0x06000397 RID: 919 RVA: 0x0001EBA0 File Offset: 0x0001CDA0
		private int GetThuocTinhLevel(int index, int type)
		{
			bool flag = type == 0;
			int num;
			if (flag)
			{
				num = CheckStore.vplayer.Item_Wear[index].Get_Element_Level;
			}
			else
			{
				num = CheckStore.vplayer.Item_In_Bag[index].Get_Element_Level;
			}
			return num;
		}

		// Token: 0x06000398 RID: 920 RVA: 0x0001EBE4 File Offset: 0x0001CDE4
		private int GetTinhNgo(int index, int type)
		{
			bool flag = type == 0;
			int num;
			if (flag)
			{
				num = CheckStore.vplayer.Item_Wear[index].FLD_FJ_LowSoul;
			}
			else
			{
				num = CheckStore.vplayer.Item_In_Bag[index].FLD_FJ_LowSoul;
			}
			return num;
		}

		// Token: 0x06000399 RID: 921 RVA: 0x0001EC28 File Offset: 0x0001CE28
		private int GetTrungCap(int index, int type)
		{
			bool flag = type == 0;
			int num;
			if (flag)
			{
				num = CheckStore.vplayer.Item_Wear[index].FLD_FJ_TrungCapPhuHon;
			}
			else
			{
				num = CheckStore.vplayer.Item_In_Bag[index].FLD_FJ_TrungCapPhuHon;
			}
			return num;
		}

		// Token: 0x0600039A RID: 922 RVA: 0x0001EC6C File Offset: 0x0001CE6C
		private int GetKhoa(int index, int type)
		{
			bool flag = type == 0;
			bool flag2;
			if (flag)
			{
				flag2 = CheckStore.vplayer.Item_Wear[index].Vat_Pham_Khoa_Lai;
			}
			else
			{
				flag2 = CheckStore.vplayer.Item_In_Bag[index].Vat_Pham_Khoa_Lai;
			}
			int num = 0;
			bool flag3 = flag2;
			if (flag3)
			{
				num = 1;
			}
			return num;
		}

		// Token: 0x0600039B RID: 923 RVA: 0x0001ECBC File Offset: 0x0001CEBC
		private Image GetItemImage(int index)
		{
			int itemID = this.GetItemID(index, 0);
			bool flag = File.Exists(string.Format("Items\\{0}.jpg", itemID));
			Image image;
			if (flag)
			{
				image = Image.FromFile(string.Format("Items\\{0}.jpg", itemID));
			}
			else
			{
				bool flag2 = File.Exists(string.Format("Items\\{0}.bmp", itemID));
				if (flag2)
				{
					image = Image.FromFile(string.Format("Items\\{0}.bmp", itemID));
				}
				else
				{
					image = null;
				}
			}
			return image;
		}

		// Token: 0x0600039C RID: 924 RVA: 0x0001ED3C File Offset: 0x0001CF3C
		private int GetItemID(int index, int type)
		{
			bool flag = type == 0;
			int num;
			if (flag)
			{
				num = (int)CheckStore.vplayer.Item_Wear[index].GetVatPham_ID;
			}
			else
			{
				num = (int)CheckStore.vplayer.Item_In_Bag[index].GetVatPham_ID;
			}
			return num;
		}

		// Token: 0x0600039D RID: 925 RVA: 0x0001ED80 File Offset: 0x0001CF80
		public static void SetvPlayer(string name)
		{
			foreach (Players players in World.allConnectedChars.Values)
			{
				bool flag = players.UserName == name;
				if (flag)
				{
					CheckStore.vplayer = players;
					break;
				}
			}
		}

		// Token: 0x0600039E RID: 926 RVA: 0x00002F6D File Offset: 0x0000116D
		private void CheckStore_Load(object sender, EventArgs e)
		{
		}

		// Token: 0x0600039F RID: 927 RVA: 0x0001EDE8 File Offset: 0x0001CFE8
		private void btnSubmit_Click(object sender, EventArgs e)
		{
			bool flag = this.btnSubmit.Text == "Kho\u0301a";
			if (flag)
			{
				bool flag2 = this.txtUsername.Text == "";
				if (flag2)
				{
					MessageBox.Show("Ba\u0323n pha\u0309i nhâ\u0323p tên nhân vâ\u0323t!", "Thông ba\u0301o", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				}
				else
				{
					foreach (Players players in World.allConnectedChars.Values)
					{
						bool flag3 = players.UserName == this.txtUsername.Text.Trim();
						if (flag3)
						{
							this.txtUsername.Enabled = false;
							this.Player = players;
							this.btnSubmit.Text = "Mơ\u0309 kho\u0301a";
							this.HamTaoKhoRieng();
							this.HamTaoKhoChung();
						}
					}
					bool flag4 = this.Player == null;
					if (flag4)
					{
						MessageBox.Show("Tên nhân vâ\u0323t không đu\u0301ng hoă\u0323c nhân vâ\u0323t không online!", "Thông ba\u0301o", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					}
				}
			}
			else
			{
				bool flag5 = this.btnSubmit.Text == "Mơ\u0309 kho\u0301a";
				if (flag5)
				{
					this.btnSubmit.Text = "Kho\u0301a";
					this.txtUsername.Enabled = true;
				}
			}
		}

		// Token: 0x060003A0 RID: 928 RVA: 0x00003412 File Offset: 0x00001612
		private void button1_Click(object sender, EventArgs e)
		{
			this.Reload_Tick();
		}

		// Token: 0x060003A1 RID: 929 RVA: 0x0000341C File Offset: 0x0000161C
		private void Reload_Tick()
		{
			this.GetKhoRiengItem();
			this.GetKhoChungItem();
		}

		// Token: 0x0400017E RID: 382
		private Players Player;

		// Token: 0x0400017F RID: 383
		public static Players vplayer;

		// Token: 0x04000180 RID: 384
		private PictureBox ViTriKhoDo;

		// Token: 0x04000181 RID: 385
		private List<PictureBox> WareHouse;

		// Token: 0x04000182 RID: 386
		private List<PictureBox> PublicWareHouse;
	}
}
