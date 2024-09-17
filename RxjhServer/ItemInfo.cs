using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace RxjhServer
{
	// Token: 0x02000074 RID: 116
	public partial class ItemInfo : Form
	{
		// Token: 0x060006B1 RID: 1713 RVA: 0x0004DB0C File Offset: 0x0004BD0C
		public ItemInfo(int ItemID, long ItemSeri, int Amount, string ItemName, int PhamChat, int CuongHoa, int DangCap, int TheLuc, int Gender, int Option1Type, int Option1Level, int Option2Type, int Option2Level, int Option3Type, int Option3Level, int Option4Type, int Option4Level, int ThuocTinh, int ThuocTinhLevel, int TinhNgo, int TrungCap, int Khoa, int LoaiKho, int index, Players Player)
		{
			this.InitializeComponent();
			this.ItemID = ItemID;
			this.ItemSeri = ItemSeri;
			this.ItemName = ItemName;
			this.Amount = Amount;
			this.PhamChat = PhamChat;
			this.CuongHoa = CuongHoa;
			this.DangCap = DangCap;
			this.TheLuc = TheLuc;
			this.Gender = Gender;
			this.Option1Type = Option1Type;
			this.Option1Level = Option1Level;
			this.Option2Type = Option2Type;
			this.Option2Level = Option2Level;
			this.Option3Type = Option3Type;
			this.Option3Level = Option3Level;
			this.Option4Type = Option4Type;
			this.Option4Level = Option4Level;
			this.ThuocTinh = ThuocTinh;
			this.ThuocTinhLevel = ThuocTinhLevel;
			this.TinhNgo = TinhNgo;
			this.TrungCap = TrungCap;
			this.Khoa = Khoa;
			this.LoaiKho = LoaiKho;
			this.Player = Player;
			this.index = index;
			this.HienThi();
		}

		// Token: 0x060006B2 RID: 1714 RVA: 0x0004DCA8 File Offset: 0x0004BEA8
		private void HienThi()
		{
			this.HienThiTen();
			this.HienThiPID();
			this.HienThiAmount();
			this.HienThiDangCap();
			this.HienThiTheLuc();
			this.HienThiGender();
			this.HienThiOption1();
			this.HienThiOption2();
			this.HienThiOption3();
			this.HienThiOption4();
			this.HienThiThuocTinh();
			this.HienThiTinhNgo();
			this.HienThiTrungCap();
			this.HienThiItemKhoa();
			this.HienThiItemSeri();
		}

		// Token: 0x060006B3 RID: 1715 RVA: 0x0004DD20 File Offset: 0x0004BF20
		private void HienThiTen()
		{
			string text = this.ItemName;
			switch (this.PhamChat)
			{
			case 1:
				text += " (Kha\u0301 tô\u0301t) ";
				break;
			case 2:
				text += " (Cao câ\u0301p) ";
				break;
			}
			bool flag = this.CuongHoa > 0;
			if (flag)
			{
				text = text + "[" + this.CuongHoa.ToString() + "]";
			}
			bool flag2 = this.TrungCap > 0;
			if (flag2)
			{
				this.lblItem.ForeColor = Color.Aqua;
			}
			bool flag3 = this.TrungCap == 0 && this.CuongHoa > 0;
			if (flag3)
			{
				this.lblItem.ForeColor = Color.Blue;
			}
			bool flag4 = this.TrungCap == 0 && this.CuongHoa == 0;
			if (flag4)
			{
				this.lblItem.ForeColor = Color.White;
			}
			this.lblItem.Text = text;
		}

		// Token: 0x060006B4 RID: 1716 RVA: 0x0000411D File Offset: 0x0000231D
		private void HienThiPID()
		{
			this.lblPID.Text = "PID : " + this.ItemID.ToString();
		}

		// Token: 0x060006B5 RID: 1717 RVA: 0x00004141 File Offset: 0x00002341
		private void HienThiAmount()
		{
			this.lblAmount.Text = "Amount : " + this.Amount.ToString();
		}

		// Token: 0x060006B6 RID: 1718 RVA: 0x00004165 File Offset: 0x00002365
		private void HienThiDangCap()
		{
			this.lblLevel.Text = "Đă\u0309ng câ\u0301p:" + this.DangCap.ToString();
		}

		// Token: 0x060006B7 RID: 1719 RVA: 0x0004DE20 File Offset: 0x0004C020
		private void HienThiTheLuc()
		{
			string text = "Thê\u0301 lư\u0323c: ";
			switch (this.TheLuc)
			{
			case 0:
				text += "Không";
				break;
			case 1:
				text += "Chi\u0301nh pha\u0301i";
				break;
			case 2:
				text += "Ta\u0300 pha\u0301i";
				break;
			}
			this.lblZx.Text = text;
		}

		// Token: 0x060006B8 RID: 1720 RVA: 0x0004DE88 File Offset: 0x0004C088
		private void HienThiItemKhoa()
		{
			string text = "";
			int khoa = this.Khoa;
			int num = khoa;
			if (num != 0)
			{
				if (num == 1)
				{
					text += "Đa\u0323o cu\u0323 sư\u0309 du\u0323ng di\u0323ch vu\u0323 tro\u0301i buô\u0323c";
					this.lblKhoa.ForeColor = Color.Red;
				}
			}
			else
			{
				text += "Vật Phẩm Không Khóa";
				this.lblKhoa.ForeColor = Color.Aquamarine;
			}
			this.lblKhoa.Text = text;
		}

		// Token: 0x060006B9 RID: 1721 RVA: 0x0004DEFC File Offset: 0x0004C0FC
		private void HienThiGender()
		{
			string text = "Gender: ";
			switch (this.Gender)
			{
			case 0:
				text += "Không";
				break;
			case 1:
				text += "Nam";
				break;
			case 2:
				text += "Nữ";
				break;
			}
			this.lblGender.Text = text;
		}

		// Token: 0x060006BA RID: 1722 RVA: 0x0004DF64 File Offset: 0x0004C164
		private void HienThiOption1()
		{
			string text = "";
			switch (this.Option1Type)
			{
			case 0:
				this.lblOption1.Visible = false;
				break;
			case 1:
				text = text + "Sư\u0301c tâ\u0301n công " + this.Option1Level.ToString() + " Tăng";
				break;
			case 2:
				text = text + "Sư\u0301c pho\u0300ng ngư\u0323" + this.Option1Level.ToString() + " Tăng";
				break;
			case 3:
				text = text + "Điê\u0309m Hp " + this.Option1Level.ToString() + " Tăng";
				break;
			case 4:
				text = text + "Mp " + this.Option1Level.ToString() + " Tăng";
				break;
			case 5:
				text = text + "Ti\u0309 lê\u0323 chi\u0301nh xa\u0301c " + this.Option1Level.ToString() + " Tăng";
				break;
			case 6:
				text = text + "Ti\u0309 lê\u0323 tra\u0301nh ne\u0301" + this.Option1Level.ToString() + " Tăng";
				break;
			case 7:
				text = text + "Sư\u0301c tâ\u0301n công cu\u0309a vo\u0303 công " + this.Option1Level.ToString() + " % Tăng";
				break;
			case 8:
				text = text + "Tâ\u0301t ca\u0309 đă\u0309ng câ\u0301p khi\u0301 công " + this.Option1Level.ToString() + " Tăng";
				break;
			case 9:
				text = text + "X.suâ\u0301t hơ\u0323p tha\u0300nh cươ\u0300ng ho\u0301a tha\u0300nh công " + this.Option1Level.ToString() + " % Tăng";
				break;
			case 10:
				text = text + "Thêm điê\u0309m đa\u0309 ki\u0301ch " + this.Option1Level.ToString() + " Tăng";
				break;
			case 11:
				text = text + "Sư\u0301c pho\u0300ng ngư\u0323 cu\u0309a vo\u0303 công " + this.Option1Level.ToString() + " Tăng";
				break;
			case 12:
				text = text + "X.suâ\u0301t nhâ\u0323n tiê\u0300n " + this.Option1Level.ToString() + " % Tăng";
				break;
			case 13:
				text = text + "Điê\u0309m Exp tô\u0309n thâ\u0301t khi chê\u0301t " + this.Option1Level.ToString() + " % Tăng";
				break;
			}
			this.lblOption1.Text = text;
		}

		// Token: 0x060006BB RID: 1723 RVA: 0x0004E184 File Offset: 0x0004C384
		private void HienThiOption2()
		{
			string text = "";
			switch (this.Option2Type)
			{
			case 0:
				this.lblOption2.Visible = false;
				break;
			case 1:
				text = text + "Sư\u0301c tâ\u0301n công " + this.Option2Level.ToString() + " Tăng";
				break;
			case 2:
				text = text + "Sư\u0301c pho\u0300ng ngư\u0323 " + this.Option2Level.ToString() + " Tăng";
				break;
			case 3:
				text = text + "Điê\u0309m Hp " + this.Option2Level.ToString() + " Tăng";
				break;
			case 4:
				text = text + "Mp " + this.Option2Level.ToString() + " Tăng";
				break;
			case 5:
				text = text + "Ti\u0309 lê\u0323 chi\u0301nh xa\u0301c " + this.Option2Level.ToString() + " Tăng";
				break;
			case 6:
				text = text + "Ti\u0309 lê\u0323 tra\u0301nh ne\u0301 " + this.Option2Level.ToString() + " Tăng";
				break;
			case 7:
				text = text + "Sư\u0301c tâ\u0301n công cu\u0309a vo\u0303 công " + this.Option2Level.ToString() + " % Tăng";
				break;
			case 8:
				text = text + "Tâ\u0301t ca\u0309 đă\u0309ng câ\u0301p khi\u0301 công " + this.Option2Level.ToString() + " Tăng";
				break;
			case 9:
				text = text + "X.suâ\u0301t hơ\u0323p tha\u0300nh cươ\u0300ng ho\u0301a tha\u0300nh công " + this.Option2Level.ToString() + " % Tăng";
				break;
			case 10:
				text = text + "Thêm điê\u0309m đa\u0309 ki\u0301ch " + this.Option2Level.ToString() + " Tăng";
				break;
			case 11:
				text = text + "Sư\u0301c pho\u0300ng ngư\u0323 cu\u0309a vo\u0303 công " + this.Option2Level.ToString() + " Tăng";
				break;
			case 12:
				text = text + "X.suâ\u0301t nhâ\u0323n tiê\u0300n " + this.Option2Level.ToString() + " % Tăng";
				break;
			case 13:
				text = text + "Điê\u0309m Exp tô\u0309n thâ\u0301t khi chê\u0301t " + this.Option2Level.ToString() + " % Tăng";
				break;
			}
			this.lblOption2.Text = text;
		}

		// Token: 0x060006BC RID: 1724 RVA: 0x0004E3A4 File Offset: 0x0004C5A4
		private void HienThiOption3()
		{
			string text = "";
			switch (this.Option3Type)
			{
			case 0:
				this.lblOption3.Visible = false;
				break;
			case 1:
				text = text + "Sư\u0301c tâ\u0301n công " + this.Option3Level.ToString() + " Tăng";
				break;
			case 2:
				text = text + "Sư\u0301c pho\u0300ng ngư\u0323 " + this.Option3Level.ToString() + " Tăng";
				break;
			case 3:
				text = text + "Điê\u0309m Hp " + this.Option3Level.ToString() + " Tăng";
				break;
			case 4:
				text = text + "Mp " + this.Option3Level.ToString() + " Tăng";
				break;
			case 5:
				text = text + "Ti\u0309 lê\u0323 chi\u0301nh xa\u0301c " + this.Option3Level.ToString() + " Tăng";
				break;
			case 6:
				text = text + "Ti\u0309 lê\u0323 tra\u0301nh ne\u0301 " + this.Option3Level.ToString() + " Tăng";
				break;
			case 7:
				text = text + "Sư\u0301c tâ\u0301n công cu\u0309a vo\u0303 công " + this.Option3Level.ToString() + " % Tăng";
				break;
			case 8:
				text = text + "Tâ\u0301t ca\u0309 đă\u0309ng câ\u0301p khi\u0301 công " + this.Option3Level.ToString() + " Tăng";
				break;
			case 9:
				text = text + "X.suâ\u0301t hơ\u0323p tha\u0300nh cươ\u0300ng ho\u0301a tha\u0300nh công " + this.Option3Level.ToString() + " % Tăng";
				break;
			case 10:
				text = text + "Thêm điê\u0309m đa\u0309 ki\u0301ch " + this.Option3Level.ToString() + " Tăng";
				break;
			case 11:
				text = text + "Sư\u0301c pho\u0300ng ngư\u0323 cu\u0309a vo\u0303 công " + this.Option3Level.ToString() + " Tăng";
				break;
			case 12:
				text = text + "X.suâ\u0301t nhâ\u0323n tiê\u0300n  " + this.Option3Level.ToString() + " % Tăng";
				break;
			case 13:
				text = text + "Điê\u0309m Exp tô\u0309n thâ\u0301t khi chê\u0301t " + this.Option3Level.ToString() + " % Tăng";
				break;
			}
			this.lblOption3.Text = text;
		}

		// Token: 0x060006BD RID: 1725 RVA: 0x0004E5C4 File Offset: 0x0004C7C4
		private void HienThiOption4()
		{
			string text = "";
			switch (this.Option4Type)
			{
			case 0:
				this.lblOption4.Visible = false;
				break;
			case 1:
				text = text + "Sư\u0301c tâ\u0301n công " + this.Option4Level.ToString() + " Tăng";
				break;
			case 2:
				text = text + "Sư\u0301c pho\u0300ng ngư\u0323 " + this.Option4Level.ToString() + " Tăng";
				break;
			case 3:
				text = text + "Điê\u0309m Hp " + this.Option4Level.ToString() + "Tăng";
				break;
			case 4:
				text = text + "Mp " + this.Option4Level.ToString() + " Tăng";
				break;
			case 5:
				text = text + "Ti\u0309 lê\u0323 chi\u0301nh xa\u0301c " + this.Option4Level.ToString() + " Tăng";
				break;
			case 6:
				text = text + "Ti\u0309 lê\u0323 tra\u0301nh ne\u0301" + this.Option4Level.ToString() + " Tăng";
				break;
			case 7:
				text = text + "Sư\u0301c tâ\u0301n công cu\u0309a vo\u0303 công " + this.Option4Level.ToString() + " % Tăng";
				break;
			case 8:
				text = text + "Tâ\u0301t ca\u0309 đă\u0309ng câ\u0301p khi\u0301 công " + this.Option4Level.ToString() + " Tăng";
				break;
			case 9:
				text = text + "X.suâ\u0301t hơ\u0323p tha\u0300nh cươ\u0300ng ho\u0301a tha\u0300nh công " + this.Option4Level.ToString() + " % Tăng";
				break;
			case 10:
				text = text + "Thêm điê\u0309m đa\u0309 ki\u0301ch " + this.Option4Level.ToString() + " Tăng";
				break;
			case 11:
				text = text + "Sư\u0301c pho\u0300ng ngư\u0323 cu\u0309a vo\u0303 công " + this.Option4Level.ToString() + " Tăng";
				break;
			case 12:
				text = text + "X.suâ\u0301t nhâ\u0323n tiê\u0300n " + this.Option4Level.ToString() + " % Tăng";
				break;
			case 13:
				text = text + "Điê\u0309m Exp tô\u0309n thâ\u0301t khi chê\u0301t " + this.Option4Level.ToString() + " % Tăng";
				break;
			}
			this.lblOption4.Text = text;
		}

		// Token: 0x060006BE RID: 1726 RVA: 0x0004E7E4 File Offset: 0x0004C9E4
		private void HienThiThuocTinh()
		{
			string text = "Ti\u0301nh ";
			switch (this.ThuocTinh)
			{
			case 0:
				this.lblThuocTinh.Visible = false;
				break;
			case 1:
				text += " Ho\u0309a ";
				break;
			case 2:
				text += " Thu\u0309y ";
				break;
			case 3:
				text += " Phong ";
				break;
			case 4:
				text += " Nô\u0323i ";
				break;
			case 5:
				text += " Ngoa\u0323i ";
				break;
			case 6:
				text += " Đô\u0323c ";
				break;
			}
			string text2 = text;
			int thuocTinhLevel = this.ThuocTinhLevel;
			text = text2 + thuocTinhLevel.ToString() + "Giai đoa\u0323n";
			this.lblThuocTinh.Text = text;
		}

		// Token: 0x060006BF RID: 1727 RVA: 0x0004E8B0 File Offset: 0x0004CAB0
		private void HienThiTinhNgo()
		{
			string text = "Ti\u0301nh ngô\u0323 câ\u0301p: " + this.TinhNgo.ToString() + " Giai đoa\u0323n";
			bool flag = this.TinhNgo == 0;
			if (flag)
			{
				this.lblTinhNgo.Visible = false;
			}
			this.lblTinhNgo.Text = text;
		}

		// Token: 0x060006C0 RID: 1728 RVA: 0x0004E900 File Offset: 0x0004CB00
		private void HienThiTrungCap()
		{
			string text = "[Trung câ\u0301p] ";
			bool flag = this.TrungCap <= 51 && this.TrungCap >= 47;
			if (flag)
			{
				text = text + "Hô\u0303n nguyên  " + (this.TrungCap - 46).ToString() + "%";
			}
			else
			{
				bool flag2 = this.TrungCap <= 46 && this.TrungCap >= 42;
				if (flag2)
				{
					text = text + "Hô\u0323 thê\u0309" + (this.TrungCap - 41).ToString() + "%";
				}
				else
				{
					bool flag3 = this.TrungCap <= 41 && this.TrungCap >= 37;
					if (flag3)
					{
						text = text + "Di tinh " + (this.TrungCap - 36).ToString() + "%";
					}
					else
					{
						bool flag4 = this.TrungCap <= 36 && this.TrungCap >= 34;
						if (flag4)
						{
							text = text + "Phâ\u0303n nô\u0323" + (this.TrungCap - 33).ToString() + "%";
						}
						else
						{
							bool flag5 = this.TrungCap <= 33 && this.TrungCap >= 31;
							if (flag5)
							{
								text = text + "Ky\u0300 duyên " + (this.TrungCap - 30).ToString() + "%";
							}
							else
							{
								bool flag6 = this.TrungCap <= 30 && this.TrungCap >= 28;
								if (flag6)
								{
									text = text + "Hâ\u0301p hô\u0300n " + (this.TrungCap - 30).ToString() + "%";
								}
								else
								{
									bool flag7 = this.TrungCap <= 27 && this.TrungCap >= 23;
									if (flag7)
									{
										text = text + "Phu\u0323c cư\u0300u " + (this.TrungCap - 22).ToString() + "%";
									}
									else
									{
										bool flag8 = this.TrungCap == 0;
										if (flag8)
										{
											this.lblTrungCap.Visible = false;
										}
									}
								}
							}
						}
					}
				}
			}
			this.lblTrungCap.Text = text;
		}

		// Token: 0x060006C1 RID: 1729 RVA: 0x00004189 File Offset: 0x00002389
		private void HienThiItemSeri()
		{
			this.lblItemSeri.Text = "Item Serial : " + this.ItemSeri.ToString();
		}

		// Token: 0x060006C2 RID: 1730 RVA: 0x0004EB38 File Offset: 0x0004CD38
		private void HienThiKhoa()
		{
			bool flag = this.Khoa == 0;
			if (flag)
			{
				this.lblKhoa.Visible = false;
			}
			else
			{
				this.lblKhoa.Visible = true;
			}
		}

		// Token: 0x060006C3 RID: 1731 RVA: 0x000041AD File Offset: 0x000023AD
		private void btnDong_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x060006C4 RID: 1732 RVA: 0x00002F6D File Offset: 0x0000116D
		private void lblOption1_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060006C5 RID: 1733 RVA: 0x0004EB74 File Offset: 0x0004CD74
		private void btnDelete_Click(object sender, EventArgs e)
		{
			DialogResult dialogResult = MessageBox.Show("Bạn có chắc muốn xóa item này?", "Hệ thống", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation);
			bool flag = dialogResult == DialogResult.Yes;
			if (flag)
			{
				switch (this.LoaiKho)
				{
				case 0:
					this.Player.Item_Wear[this.index].VatPham_byte = new byte[73];
					this.Player.GameMessage("ÐaÞ xoìa môòt vâòt phâÒm trên ngýõÌi cuÒa baòn .", 10, "Hêò thôìng");
					break;
				case 1:
					this.Player.Item_In_Bag[this.index].VatPham_byte = new byte[73];
					this.Player.GameMessage("ÐaÞ xoìa item õÒ ô thýì " + this.index.ToString() + 1.ToString() + " trong tuìi ðôÌ cuÒa baòn", 10, "Hêò thôìng");
					break;
				case 2:
					this.Player.WarehousePackageItemOperation(38144, 5, (int)this.Player.PersonalWarehouse[this.index].GetVatPham_ID, 0L, this.Player.PersonalWarehouse[this.index], this.index, 0);
					this.Player.PersonalWarehouse[this.index].VatPham_byte = new byte[73];
					this.Player.GameMessage("ÐaÞ xoìa item õÒ ô thýì " + this.index.ToString() + 1.ToString() + " trong kho riêng cuÒa baòn", 10, "Hêò thôìng");
					break;
				case 3:
					this.Player.WarehousePackageItemOperation(38144, 6, (int)this.Player.PublicWarehouse[this.index].GetVatPham_ID, 0L, this.Player.PublicWarehouse[this.index], this.index, 0);
					this.Player.PublicWarehouse[this.index].VatPham_byte = new byte[73];
					this.Player.GameMessage("ÐaÞ xoìa item õÒ ô thýì " + this.index.ToString() + 1.ToString() + " trong kho chung cuÒa baòn", 10, "Hêò thôìng");
					break;
				}
				this.Player.KhoiTaoChungToiDa_TrangBiVatPham();
				this.Player.UpdateEquipmentEffects(0);
				this.Player.Update_Item_In_Bag();
				this.Player.UpdateMoneyAndWeight();
				base.Close();
			}
		}

		// Token: 0x060006C6 RID: 1734 RVA: 0x00002F6D File Offset: 0x0000116D
		private void lblItem_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060006C7 RID: 1735 RVA: 0x00002F6D File Offset: 0x0000116D
		private void lblPID_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x040004D5 RID: 1237
		private int ItemID = 0;

		// Token: 0x040004D6 RID: 1238
		private long ItemSeri = 0L;

		// Token: 0x040004D7 RID: 1239
		private string ItemName = "";

		// Token: 0x040004D8 RID: 1240
		private int Amount = 0;

		// Token: 0x040004D9 RID: 1241
		private int PhamChat = 0;

		// Token: 0x040004DA RID: 1242
		private int CuongHoa = 0;

		// Token: 0x040004DB RID: 1243
		private int DangCap = 0;

		// Token: 0x040004DC RID: 1244
		private int TheLuc = 0;

		// Token: 0x040004DD RID: 1245
		private int Gender = 0;

		// Token: 0x040004DE RID: 1246
		private int Option1Type = 0;

		// Token: 0x040004DF RID: 1247
		private int Option1Level = 0;

		// Token: 0x040004E0 RID: 1248
		private int Option2Type = 0;

		// Token: 0x040004E1 RID: 1249
		private int Option2Level = 0;

		// Token: 0x040004E2 RID: 1250
		private int Option3Type = 0;

		// Token: 0x040004E3 RID: 1251
		private int Option3Level = 0;

		// Token: 0x040004E4 RID: 1252
		private int Option4Type = 0;

		// Token: 0x040004E5 RID: 1253
		private int Option4Level = 0;

		// Token: 0x040004E6 RID: 1254
		private int ThuocTinh = 0;

		// Token: 0x040004E7 RID: 1255
		private int ThuocTinhLevel = 0;

		// Token: 0x040004E8 RID: 1256
		private int TinhNgo = 0;

		// Token: 0x040004E9 RID: 1257
		private int TrungCap = 0;

		// Token: 0x040004EA RID: 1258
		private int Khoa = 0;

		// Token: 0x040004EB RID: 1259
		private int LoaiKho = 0;

		// Token: 0x040004EC RID: 1260
		private Players Player;

		// Token: 0x040004ED RID: 1261
		private int index = 0;

		// Token: 0x040004EE RID: 1262
		private int v1;

		// Token: 0x040004EF RID: 1263
		private string v2;

		// Token: 0x040004F0 RID: 1264
		private int v3;

		// Token: 0x040004F1 RID: 1265
		private int v4;

		// Token: 0x040004F2 RID: 1266
		private int v5;

		// Token: 0x040004F3 RID: 1267
		private int v6;

		// Token: 0x040004F4 RID: 1268
		private int v7;

		// Token: 0x040004F5 RID: 1269
		private int v8;

		// Token: 0x040004F6 RID: 1270
		private int v9;

		// Token: 0x040004F7 RID: 1271
		private int v10;

		// Token: 0x040004F8 RID: 1272
		private int v11;

		// Token: 0x040004F9 RID: 1273
		private int v12;

		// Token: 0x040004FA RID: 1274
		private int v13;

		// Token: 0x040004FB RID: 1275
		private int v14;

		// Token: 0x040004FC RID: 1276
		private int v15;

		// Token: 0x040004FD RID: 1277
		private int v16;

		// Token: 0x040004FE RID: 1278
		private int v17;

		// Token: 0x040004FF RID: 1279
		private int v18;

		// Token: 0x04000500 RID: 1280
		private int v19;

		// Token: 0x04000501 RID: 1281
		private int v20;

		// Token: 0x04000502 RID: 1282
		private Players vplayer;
	}
}
