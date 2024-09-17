namespace RxjhServer
{
	// Token: 0x02000074 RID: 116
	public partial class ItemInfo : global::System.Windows.Forms.Form
	{
		// Token: 0x060006C8 RID: 1736 RVA: 0x0004EDD4 File Offset: 0x0004CFD4
		protected override void Dispose(bool disposing)
		{
			bool flag = disposing && this.components != null;
			if (flag)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060006C9 RID: 1737 RVA: 0x0004EE0C File Offset: 0x0004D00C
		private void InitializeComponent()
		{
			this.btnDong = new global::System.Windows.Forms.Button();
			this.lblKhoa = new global::System.Windows.Forms.Label();
			this.lblTrungCap = new global::System.Windows.Forms.Label();
			this.lblTinhNgo = new global::System.Windows.Forms.Label();
			this.lblThuocTinh = new global::System.Windows.Forms.Label();
			this.lblOption4 = new global::System.Windows.Forms.Label();
			this.lblOption3 = new global::System.Windows.Forms.Label();
			this.lblOption2 = new global::System.Windows.Forms.Label();
			this.lblOption1 = new global::System.Windows.Forms.Label();
			this.lblZx = new global::System.Windows.Forms.Label();
			this.lblLevel = new global::System.Windows.Forms.Label();
			this.lblItem = new global::System.Windows.Forms.Label();
			this.btnDelete = new global::System.Windows.Forms.Button();
			this.lblPID = new global::System.Windows.Forms.Label();
			this.lblItemSeri = new global::System.Windows.Forms.Label();
			this.lblGender = new global::System.Windows.Forms.Label();
			this.lblAmount = new global::System.Windows.Forms.Label();
			base.SuspendLayout();
			this.btnDong.Anchor = global::System.Windows.Forms.AnchorStyles.Bottom;
			this.btnDong.BackColor = global::System.Drawing.Color.White;
			this.btnDong.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.btnDong.Location = new global::System.Drawing.Point(75, 306);
			this.btnDong.Name = "btnDong";
			this.btnDong.Size = new global::System.Drawing.Size(75, 23);
			this.btnDong.TabIndex = 31;
			this.btnDong.Text = "Đo\u0301ng";
			this.btnDong.UseVisualStyleBackColor = false;
			this.btnDong.Click += new global::System.EventHandler(this.btnDong_Click);
			this.lblKhoa.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this.lblKhoa.BackColor = global::System.Drawing.Color.Transparent;
			this.lblKhoa.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold);
			this.lblKhoa.ForeColor = global::System.Drawing.Color.Red;
			this.lblKhoa.Location = new global::System.Drawing.Point(2, 265);
			this.lblKhoa.Name = "lblKhoa";
			this.lblKhoa.Size = new global::System.Drawing.Size(323, 17);
			this.lblKhoa.TabIndex = 30;
			this.lblKhoa.Text = "Đa\u0323o cu\u0323 sư\u0309 du\u0323ng di\u0323ch vu\u0323 tro\u0301i buô\u0323c\r\n";
			this.lblKhoa.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.lblTrungCap.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this.lblTrungCap.BackColor = global::System.Drawing.Color.Transparent;
			this.lblTrungCap.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblTrungCap.ForeColor = global::System.Drawing.Color.Aqua;
			this.lblTrungCap.Location = new global::System.Drawing.Point(2, 240);
			this.lblTrungCap.Name = "lblTrungCap";
			this.lblTrungCap.Size = new global::System.Drawing.Size(320, 21);
			this.lblTrungCap.TabIndex = 29;
			this.lblTrungCap.Text = "[Trung câ\u0301p] Ky\u0300 duyên 3%";
			this.lblTrungCap.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.lblTinhNgo.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this.lblTinhNgo.BackColor = global::System.Drawing.Color.Transparent;
			this.lblTinhNgo.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblTinhNgo.ForeColor = global::System.Drawing.Color.FromArgb(192, 255, 255);
			this.lblTinhNgo.Location = new global::System.Drawing.Point(3, 219);
			this.lblTinhNgo.Name = "lblTinhNgo";
			this.lblTinhNgo.Size = new global::System.Drawing.Size(323, 21);
			this.lblTinhNgo.TabIndex = 28;
			this.lblTinhNgo.Text = "Ti\u0301nh ngô\u0323 câ\u0301p: 10Giai đoa\u0323n";
			this.lblTinhNgo.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.lblThuocTinh.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this.lblThuocTinh.BackColor = global::System.Drawing.Color.Transparent;
			this.lblThuocTinh.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblThuocTinh.ForeColor = global::System.Drawing.Color.Magenta;
			this.lblThuocTinh.Location = new global::System.Drawing.Point(6, 198);
			this.lblThuocTinh.Name = "lblThuocTinh";
			this.lblThuocTinh.Size = new global::System.Drawing.Size(323, 21);
			this.lblThuocTinh.TabIndex = 27;
			this.lblThuocTinh.Text = "Ti\u0301nh Ho\u0309a 10Giai đoa\u0323n";
			this.lblThuocTinh.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.lblOption4.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this.lblOption4.BackColor = global::System.Drawing.Color.Transparent;
			this.lblOption4.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblOption4.ForeColor = global::System.Drawing.Color.Orange;
			this.lblOption4.Location = new global::System.Drawing.Point(4, 168);
			this.lblOption4.Name = "lblOption4";
			this.lblOption4.Size = new global::System.Drawing.Size(323, 30);
			this.lblOption4.TabIndex = 26;
			this.lblOption4.Text = "Tâ\u0301t ca\u0309 đă\u0309ng câ\u0301p khi\u0301 công 3 Tăng ";
			this.lblOption4.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.lblOption3.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this.lblOption3.BackColor = global::System.Drawing.Color.Transparent;
			this.lblOption3.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblOption3.ForeColor = global::System.Drawing.Color.Orange;
			this.lblOption3.Location = new global::System.Drawing.Point(4, 138);
			this.lblOption3.Name = "lblOption3";
			this.lblOption3.Size = new global::System.Drawing.Size(323, 30);
			this.lblOption3.TabIndex = 25;
			this.lblOption3.Text = "Tâ\u0301t ca\u0309 đă\u0309ng câ\u0301p khi\u0301 công 3 Tăng ";
			this.lblOption3.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.lblOption2.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this.lblOption2.BackColor = global::System.Drawing.Color.Transparent;
			this.lblOption2.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblOption2.ForeColor = global::System.Drawing.Color.Orange;
			this.lblOption2.Location = new global::System.Drawing.Point(7, 108);
			this.lblOption2.Name = "lblOption2";
			this.lblOption2.Size = new global::System.Drawing.Size(323, 30);
			this.lblOption2.TabIndex = 24;
			this.lblOption2.Text = "Tâ\u0301t ca\u0309 đă\u0309ng câ\u0301p khi\u0301 công 3 Tăng ";
			this.lblOption2.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.lblOption1.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this.lblOption1.BackColor = global::System.Drawing.Color.Transparent;
			this.lblOption1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblOption1.ForeColor = global::System.Drawing.Color.Orange;
			this.lblOption1.Location = new global::System.Drawing.Point(6, 78);
			this.lblOption1.Name = "lblOption1";
			this.lblOption1.Size = new global::System.Drawing.Size(323, 30);
			this.lblOption1.TabIndex = 23;
			this.lblOption1.Text = "Tâ\u0301t ca\u0309 đă\u0309ng câ\u0301p khi\u0301 công 3 Tăng ";
			this.lblOption1.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.lblOption1.Click += new global::System.EventHandler(this.lblOption1_Click);
			this.lblZx.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this.lblZx.BackColor = global::System.Drawing.Color.Transparent;
			this.lblZx.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold);
			this.lblZx.ForeColor = global::System.Drawing.Color.White;
			this.lblZx.Location = new global::System.Drawing.Point(213, 57);
			this.lblZx.Name = "lblZx";
			this.lblZx.Size = new global::System.Drawing.Size(118, 21);
			this.lblZx.TabIndex = 22;
			this.lblZx.Text = "| Thê\u0301 lư\u0323c: Ta\u0300 pha\u0301i";
			this.lblZx.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.lblLevel.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this.lblLevel.BackColor = global::System.Drawing.Color.Transparent;
			this.lblLevel.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold);
			this.lblLevel.ForeColor = global::System.Drawing.Color.White;
			this.lblLevel.Location = new global::System.Drawing.Point(-4, 57);
			this.lblLevel.Name = "lblLevel";
			this.lblLevel.Size = new global::System.Drawing.Size(111, 21);
			this.lblLevel.TabIndex = 21;
			this.lblLevel.Text = "Đă\u0309ng câ\u0301p: 140";
			this.lblLevel.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.lblItem.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this.lblItem.BackColor = global::System.Drawing.Color.Transparent;
			this.lblItem.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblItem.ForeColor = global::System.Drawing.Color.Aqua;
			this.lblItem.Location = new global::System.Drawing.Point(4, -5);
			this.lblItem.Name = "lblItem";
			this.lblItem.Size = new global::System.Drawing.Size(326, 29);
			this.lblItem.TabIndex = 20;
			this.lblItem.Text = "Pha\u0301 Hoa\u0323ch Thâ\u0300n Thương (Cao Câ\u0301p) [15]";
			this.lblItem.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.lblItem.Click += new global::System.EventHandler(this.lblItem_Click);
			this.btnDelete.Anchor = global::System.Windows.Forms.AnchorStyles.Bottom;
			this.btnDelete.BackColor = global::System.Drawing.Color.White;
			this.btnDelete.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.btnDelete.Location = new global::System.Drawing.Point(170, 306);
			this.btnDelete.Name = "btnDelete";
			this.btnDelete.Size = new global::System.Drawing.Size(75, 23);
			this.btnDelete.TabIndex = 32;
			this.btnDelete.Text = "Xóa item";
			this.btnDelete.UseVisualStyleBackColor = false;
			this.btnDelete.Click += new global::System.EventHandler(this.btnDelete_Click);
			this.lblPID.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this.lblPID.BackColor = global::System.Drawing.Color.Transparent;
			this.lblPID.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold);
			this.lblPID.ForeColor = global::System.Drawing.Color.ForestGreen;
			this.lblPID.Location = new global::System.Drawing.Point(4, 17);
			this.lblPID.Name = "lblPID";
			this.lblPID.Size = new global::System.Drawing.Size(326, 21);
			this.lblPID.TabIndex = 33;
			this.lblPID.Text = "FLD_PID : 1008000048";
			this.lblPID.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.lblPID.Click += new global::System.EventHandler(this.lblPID_Click);
			this.lblItemSeri.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this.lblItemSeri.BackColor = global::System.Drawing.Color.Transparent;
			this.lblItemSeri.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold);
			this.lblItemSeri.ForeColor = global::System.Drawing.Color.RoyalBlue;
			this.lblItemSeri.Location = new global::System.Drawing.Point(2, 282);
			this.lblItemSeri.Name = "lblItemSeri";
			this.lblItemSeri.Size = new global::System.Drawing.Size(326, 21);
			this.lblItemSeri.TabIndex = 34;
			this.lblItemSeri.Text = "Item Serial : 14357198";
			this.lblItemSeri.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.lblGender.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this.lblGender.BackColor = global::System.Drawing.Color.Transparent;
			this.lblGender.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold);
			this.lblGender.ForeColor = global::System.Drawing.Color.White;
			this.lblGender.Location = new global::System.Drawing.Point(101, 57);
			this.lblGender.Name = "lblGender";
			this.lblGender.Size = new global::System.Drawing.Size(116, 21);
			this.lblGender.TabIndex = 35;
			this.lblGender.Text = "| Giới Tính : Nam";
			this.lblGender.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.lblAmount.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this.lblAmount.BackColor = global::System.Drawing.Color.Transparent;
			this.lblAmount.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold);
			this.lblAmount.ForeColor = global::System.Drawing.Color.OrangeRed;
			this.lblAmount.Location = new global::System.Drawing.Point(4, 36);
			this.lblAmount.Name = "lblAmount";
			this.lblAmount.Size = new global::System.Drawing.Size(326, 21);
			this.lblAmount.TabIndex = 36;
			this.lblAmount.Text = "Amount : 9999";
			this.lblAmount.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			base.ClientSize = new global::System.Drawing.Size(334, 334);
			base.Controls.Add(this.lblAmount);
			base.Controls.Add(this.lblGender);
			base.Controls.Add(this.lblItemSeri);
			base.Controls.Add(this.lblPID);
			base.Controls.Add(this.btnDelete);
			base.Controls.Add(this.btnDong);
			base.Controls.Add(this.lblKhoa);
			base.Controls.Add(this.lblTrungCap);
			base.Controls.Add(this.lblTinhNgo);
			base.Controls.Add(this.lblThuocTinh);
			base.Controls.Add(this.lblOption4);
			base.Controls.Add(this.lblOption3);
			base.Controls.Add(this.lblOption2);
			base.Controls.Add(this.lblOption1);
			base.Controls.Add(this.lblZx);
			base.Controls.Add(this.lblLevel);
			base.Controls.Add(this.lblItem);
			this.ForeColor = global::System.Drawing.SystemColors.ControlText;
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.None;
			base.Name = "ItemInfo";
			base.Opacity = 0.8;
			this.Text = "ItemInfo";
			base.ResumeLayout(false);
		}

		// Token: 0x04000503 RID: 1283
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000504 RID: 1284
		private global::System.Windows.Forms.Button btnDong;

		// Token: 0x04000505 RID: 1285
		private global::System.Windows.Forms.Label lblKhoa;

		// Token: 0x04000506 RID: 1286
		private global::System.Windows.Forms.Label lblTrungCap;

		// Token: 0x04000507 RID: 1287
		private global::System.Windows.Forms.Label lblTinhNgo;

		// Token: 0x04000508 RID: 1288
		private global::System.Windows.Forms.Label lblThuocTinh;

		// Token: 0x04000509 RID: 1289
		private global::System.Windows.Forms.Label lblOption4;

		// Token: 0x0400050A RID: 1290
		private global::System.Windows.Forms.Label lblOption3;

		// Token: 0x0400050B RID: 1291
		private global::System.Windows.Forms.Label lblOption2;

		// Token: 0x0400050C RID: 1292
		private global::System.Windows.Forms.Label lblOption1;

		// Token: 0x0400050D RID: 1293
		private global::System.Windows.Forms.Label lblZx;

		// Token: 0x0400050E RID: 1294
		private global::System.Windows.Forms.Label lblLevel;

		// Token: 0x0400050F RID: 1295
		private global::System.Windows.Forms.Label lblItem;

		// Token: 0x04000510 RID: 1296
		private global::System.Windows.Forms.Button btnDelete;

		// Token: 0x04000511 RID: 1297
		private global::System.Windows.Forms.Label lblPID;

		// Token: 0x04000512 RID: 1298
		private global::System.Windows.Forms.Label lblItemSeri;

		// Token: 0x04000513 RID: 1299
		private global::System.Windows.Forms.Label lblGender;

		// Token: 0x04000514 RID: 1300
		private global::System.Windows.Forms.Label lblAmount;
	}
}
