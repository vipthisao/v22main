namespace RxjhServer
{
	// Token: 0x02000061 RID: 97
	public partial class frmCreateItem : global::System.Windows.Forms.Form
	{
		// Token: 0x060005D5 RID: 1493 RVA: 0x00041B6C File Offset: 0x0003FD6C
		protected override void Dispose(bool disposing)
		{
			bool flag = disposing && this.components != null;
			if (flag)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060005D6 RID: 1494 RVA: 0x00041BA4 File Offset: 0x0003FDA4
		private void InitializeComponent()
		{
            this.components = new System.ComponentModel.Container();
            this.label23 = new System.Windows.Forms.Label();
            this.cbType = new System.Windows.Forms.ComboBox();
            this.label21 = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.cbOption3 = new System.Windows.Forms.ComboBox();
            this.txtSoKC = new System.Windows.Forms.TextBox();
            this.txtHSD = new System.Windows.Forms.TextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.chkKhoa = new System.Windows.Forms.CheckBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtSL = new System.Windows.Forms.TextBox();
            this.tbIDItem = new System.Windows.Forms.TextBox();
            this.grbCHTrangSuc = new System.Windows.Forms.GroupBox();
            this.label25 = new System.Windows.Forms.Label();
            this.label24 = new System.Windows.Forms.Label();
            this.txtTSUpgrade = new System.Windows.Forms.TextBox();
            this.cbxCHTrangSuc = new System.Windows.Forms.ComboBox();
            this.label13 = new System.Windows.Forms.Label();
            this.cbOption4 = new System.Windows.Forms.ComboBox();
            this.tbOption4 = new System.Windows.Forms.TextBox();
            this.cbThuocTinh = new System.Windows.Forms.ComboBox();
            this.tbOption3 = new System.Windows.Forms.TextBox();
            this.txtSLMau = new System.Windows.Forms.TextBox();
            this.tbCuongHoa = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.tbOption2 = new System.Windows.Forms.TextBox();
            this.tbThuocTinh = new System.Windows.Forms.TextBox();
            this.tbOption1 = new System.Windows.Forms.TextBox();
            this.gtbSoulTrung = new System.Windows.Forms.GroupBox();
            this.linkLabel1 = new System.Windows.Forms.LinkLabel();
            this.txtTTSoulTrung = new System.Windows.Forms.TextBox();
            this.cboSoulTrung = new System.Windows.Forms.ComboBox();
            this.label15 = new System.Windows.Forms.Label();
            this.grbOnline = new System.Windows.Forms.GroupBox();
            this.rdbAll = new System.Windows.Forms.RadioButton();
            this.rdbAllTa = new System.Windows.Forms.RadioButton();
            this.rdbAllChinh = new System.Windows.Forms.RadioButton();
            this.label2 = new System.Windows.Forms.Label();
            this.grpNgoc = new System.Windows.Forms.GroupBox();
            this.txtSLJew = new System.Windows.Forms.TextBox();
            this.cboJewelry = new System.Windows.Forms.ComboBox();
            this.tabOne = new System.Windows.Forms.TabPage();
            this.picture_NTC6 = new System.Windows.Forms.PictureBox();
            this.picture_NTC5 = new System.Windows.Forms.PictureBox();
            this.picture_NTC4 = new System.Windows.Forms.PictureBox();
            this.picture_NTC3 = new System.Windows.Forms.PictureBox();
            this.picture_NTC2 = new System.Windows.Forms.PictureBox();
            this.picture_NTC1 = new System.Windows.Forms.PictureBox();
            this.button1 = new System.Windows.Forms.Button();
            this.pictureTuiPET = new System.Windows.Forms.PictureBox();
            this.picHavenPet = new System.Windows.Forms.PictureBox();
            this.groupTHPet = new System.Windows.Forms.GroupBox();
            this.cbTHPet = new System.Windows.Forms.ComboBox();
            this.picSubBag = new System.Windows.Forms.PictureBox();
            this.picAoGuild = new System.Windows.Forms.PictureBox();
            this.btnGetInfo = new System.Windows.Forms.Button();
            this.picPet = new System.Windows.Forms.PictureBox();
            this.picPhuKien = new System.Windows.Forms.PictureBox();
            this.picTayPhai = new System.Windows.Forms.PictureBox();
            this.picGiay = new System.Windows.Forms.PictureBox();
            this.picTayTrai = new System.Windows.Forms.PictureBox();
            this.picNhanPhai = new System.Windows.Forms.PictureBox();
            this.picAo = new System.Windows.Forms.PictureBox();
            this.picNhanTrai = new System.Windows.Forms.PictureBox();
            this.picBongTaiPhai = new System.Windows.Forms.PictureBox();
            this.picDayChuyen = new System.Windows.Forms.PictureBox();
            this.picBongTaiTrai = new System.Windows.Forms.PictureBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label12 = new System.Windows.Forms.Label();
            this.picAoChoang = new System.Windows.Forms.PictureBox();
            this.grbNHT = new System.Windows.Forms.GroupBox();
            this.lblShowKC = new System.Windows.Forms.LinkLabel();
            this.txtIDVCNHT = new System.Windows.Forms.TextBox();
            this.picGiap = new System.Windows.Forms.PictureBox();
            this.btAdd = new System.Windows.Forms.Button();
            this.picVuKhi = new System.Windows.Forms.PictureBox();
            this.gbInfoItem = new System.Windows.Forms.GroupBox();
            this.picInventor = new System.Windows.Forms.PictureBox();
            this.grbMauSt = new System.Windows.Forms.GroupBox();
            this.grbTTCH = new System.Windows.Forms.GroupBox();
            this.label32 = new System.Windows.Forms.Label();
            this.cbTrungCap = new System.Windows.Forms.ComboBox();
            this.label31 = new System.Windows.Forms.Label();
            this.tboxTinhNgo = new System.Windows.Forms.ComboBox();
            this.tbTinhNgo = new System.Windows.Forms.TextBox();
            this.cbOption2 = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.cbOption1 = new System.Windows.Forms.ComboBox();
            this.cbOpTrungCap = new System.Windows.Forms.ComboBox();
            this.ptbItem = new System.Windows.Forms.PictureBox();
            this.txtUsername = new System.Windows.Forms.GroupBox();
            this.label39 = new System.Windows.Forms.Label();
            this.label38 = new System.Windows.Forms.Label();
            this.label37 = new System.Windows.Forms.Label();
            this.label22 = new System.Windows.Forms.Label();
            this.label33 = new System.Windows.Forms.Label();
            this.txtCash = new System.Windows.Forms.TextBox();
            this.txtLevel = new System.Windows.Forms.TextBox();
            this.label34 = new System.Windows.Forms.Label();
            this.txtVoHuan = new System.Windows.Forms.TextBox();
            this.label35 = new System.Windows.Forms.Label();
            this.txtMoney = new System.Windows.Forms.TextBox();
            this.txtHePhai = new System.Windows.Forms.TextBox();
            this.txtJobLv = new System.Windows.Forms.TextBox();
            this.txtTheLuc = new System.Windows.Forms.TextBox();
            this.label36 = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.dgvListVipName = new System.Windows.Forms.DataGridView();
            this.colID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colChar = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFromDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colToDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.ptbBoiCanh = new System.Windows.Forms.PictureBox();
            this.label30 = new System.Windows.Forms.Label();
            this.txtHieuLuc = new System.Windows.Forms.TextBox();
            this.label29 = new System.Windows.Forms.Label();
            this.txtColor2B = new System.Windows.Forms.TextBox();
            this.txtColor2G = new System.Windows.Forms.TextBox();
            this.txtColor2R = new System.Windows.Forms.TextBox();
            this.label28 = new System.Windows.Forms.Label();
            this.txtColor1B = new System.Windows.Forms.TextBox();
            this.txtColor1G = new System.Windows.Forms.TextBox();
            this.txtColor1R = new System.Windows.Forms.TextBox();
            this.label27 = new System.Windows.Forms.Label();
            this.btnVipDelete = new System.Windows.Forms.Button();
            this.txtBoiCanh = new System.Windows.Forms.TextBox();
            this.btnVipSetting = new System.Windows.Forms.Button();
            this.label26 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.cbNameNpc = new System.Windows.Forms.ComboBox();
            this.chkSendAll = new System.Windows.Forms.CheckBox();
            this.gbInfoNpc = new System.Windows.Forms.GroupBox();
            this.chkLoaditem = new System.Windows.Forms.CheckBox();
            this.chkLoadinfo = new System.Windows.Forms.CheckBox();
            this.chkReload = new System.Windows.Forms.CheckBox();
            this.colorDialog1 = new System.Windows.Forms.ColorDialog();
            this.Reload = new System.Windows.Forms.Timer(this.components);
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.grbCHTrangSuc.SuspendLayout();
            this.gtbSoulTrung.SuspendLayout();
            this.grbOnline.SuspendLayout();
            this.grpNgoc.SuspendLayout();
            this.tabOne.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picture_NTC6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picture_NTC5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picture_NTC4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picture_NTC3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picture_NTC2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picture_NTC1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureTuiPET)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picHavenPet)).BeginInit();
            this.groupTHPet.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picSubBag)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAoGuild)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picPet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picPhuKien)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picTayPhai)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picGiay)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picTayTrai)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picNhanPhai)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picNhanTrai)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBongTaiPhai)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picDayChuyen)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBongTaiTrai)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picAoChoang)).BeginInit();
            this.grbNHT.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picGiap)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picVuKhi)).BeginInit();
            this.gbInfoItem.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picInventor)).BeginInit();
            this.grbMauSt.SuspendLayout();
            this.grbTTCH.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ptbItem)).BeginInit();
            this.txtUsername.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvListVipName)).BeginInit();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ptbBoiCanh)).BeginInit();
            this.gbInfoNpc.SuspendLayout();
            this.SuspendLayout();
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.ForeColor = System.Drawing.Color.Red;
            this.label23.Location = new System.Drawing.Point(140, 572);
            this.label23.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(142, 16);
            this.label23.TabIndex = 55;
            this.label23.Text = "Soul trung: 1000000330";
            // 
            // cbType
            // 
            this.cbType.FormattingEnabled = true;
            this.cbType.Items.AddRange(new object[] {
            "(None)",
            "Vũ Khí",
            "Trang Bị"});
            this.cbType.Location = new System.Drawing.Point(103, 62);
            this.cbType.Margin = new System.Windows.Forms.Padding(4);
            this.cbType.Name = "cbType";
            this.cbType.Size = new System.Drawing.Size(184, 24);
            this.cbType.TabIndex = 22;
            this.cbType.SelectedIndexChanged += new System.EventHandler(this.cbType_SelectedIndexChanged_1);
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.ForeColor = System.Drawing.Color.Red;
            this.label21.Location = new System.Drawing.Point(585, 601);
            this.label21.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(123, 16);
            this.label21.TabIndex = 53;
            this.label21.Text = "KCT CC: 800000023";
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.ForeColor = System.Drawing.Color.Red;
            this.label20.Location = new System.Drawing.Point(459, 601);
            this.label20.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(102, 16);
            this.label20.TabIndex = 52;
            this.label20.Text = "KCT: 800000001";
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.ForeColor = System.Drawing.Color.Red;
            this.label19.Location = new System.Drawing.Point(8, 601);
            this.label19.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(126, 16);
            this.label19.TabIndex = 51;
            this.label19.Text = "HNT SC: 800000002";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.ForeColor = System.Drawing.Color.Red;
            this.label18.Location = new System.Drawing.Point(308, 601);
            this.label18.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(126, 16);
            this.label18.TabIndex = 50;
            this.label18.Text = "HNT SC: 800000062";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(15, 199);
            this.label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(53, 16);
            this.label9.TabIndex = 7;
            this.label9.Text = "Dòng 4:";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.ForeColor = System.Drawing.Color.Red;
            this.label17.Location = new System.Drawing.Point(159, 601);
            this.label17.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(126, 16);
            this.label17.TabIndex = 49;
            this.label17.Text = "HNT CC: 800000024";
            // 
            // cbOption3
            // 
            this.cbOption3.FormattingEnabled = true;
            this.cbOption3.Location = new System.Drawing.Point(109, 165);
            this.cbOption3.Margin = new System.Windows.Forms.Padding(4);
            this.cbOption3.Name = "cbOption3";
            this.cbOption3.Size = new System.Drawing.Size(135, 24);
            this.cbOption3.TabIndex = 11;
            // 
            // txtSoKC
            // 
            this.txtSoKC.Location = new System.Drawing.Point(212, 36);
            this.txtSoKC.Margin = new System.Windows.Forms.Padding(4);
            this.txtSoKC.Name = "txtSoKC";
            this.txtSoKC.Size = new System.Drawing.Size(40, 22);
            this.txtSoKC.TabIndex = 16;
            this.txtSoKC.Text = "0";
            // 
            // txtHSD
            // 
            this.txtHSD.Location = new System.Drawing.Point(56, 128);
            this.txtHSD.Margin = new System.Windows.Forms.Padding(4);
            this.txtHSD.Name = "txtHSD";
            this.txtHSD.Size = new System.Drawing.Size(80, 22);
            this.txtHSD.TabIndex = 25;
            this.txtHSD.Text = "0";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.ForeColor = System.Drawing.Color.Red;
            this.label16.Location = new System.Drawing.Point(8, 572);
            this.label16.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(105, 16);
            this.label16.TabIndex = 48;
            this.label16.Text = "NHT: 800000013";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(145, 132);
            this.label11.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(40, 16);
            this.label11.TabIndex = 25;
            this.label11.Text = "Ngày";
            // 
            // chkKhoa
            // 
            this.chkKhoa.AutoSize = true;
            this.chkKhoa.Location = new System.Drawing.Point(12, 70);
            this.chkKhoa.Margin = new System.Windows.Forms.Padding(4);
            this.chkKhoa.Name = "chkKhoa";
            this.chkKhoa.Size = new System.Drawing.Size(119, 20);
            this.chkKhoa.TabIndex = 23;
            this.chkKhoa.Text = "Vật phẩm khóa";
            this.chkKhoa.UseVisualStyleBackColor = true;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(8, 106);
            this.label10.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(82, 16);
            this.label10.TabIndex = 24;
            this.label10.Text = "Hạn sử dụng";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(9, 63);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(39, 16);
            this.label3.TabIndex = 21;
            this.label3.Text = "Type";
            // 
            // txtSL
            // 
            this.txtSL.Location = new System.Drawing.Point(81, 38);
            this.txtSL.Margin = new System.Windows.Forms.Padding(4);
            this.txtSL.Name = "txtSL";
            this.txtSL.Size = new System.Drawing.Size(105, 22);
            this.txtSL.TabIndex = 22;
            this.txtSL.Text = "0";
            // 
            // tbIDItem
            // 
            this.tbIDItem.Location = new System.Drawing.Point(103, 23);
            this.tbIDItem.Margin = new System.Windows.Forms.Padding(4);
            this.tbIDItem.Name = "tbIDItem";
            this.tbIDItem.Size = new System.Drawing.Size(184, 22);
            this.tbIDItem.TabIndex = 20;
            this.tbIDItem.TextChanged += new System.EventHandler(this.tbIDItem_TextChanged_1);
            // 
            // grbCHTrangSuc
            // 
            this.grbCHTrangSuc.Controls.Add(this.label25);
            this.grbCHTrangSuc.Controls.Add(this.label24);
            this.grbCHTrangSuc.Controls.Add(this.txtTSUpgrade);
            this.grbCHTrangSuc.Controls.Add(this.cbxCHTrangSuc);
            this.grbCHTrangSuc.Location = new System.Drawing.Point(224, 457);
            this.grbCHTrangSuc.Margin = new System.Windows.Forms.Padding(4);
            this.grbCHTrangSuc.Name = "grbCHTrangSuc";
            this.grbCHTrangSuc.Padding = new System.Windows.Forms.Padding(4);
            this.grbCHTrangSuc.Size = new System.Drawing.Size(304, 96);
            this.grbCHTrangSuc.TabIndex = 58;
            this.grbCHTrangSuc.TabStop = false;
            this.grbCHTrangSuc.Text = "Cường hóa trang sức";
            // 
            // label25
            // 
            this.label25.AutoSize = true;
            this.label25.Location = new System.Drawing.Point(7, 68);
            this.label25.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(119, 16);
            this.label25.TabIndex = 21;
            this.label25.Text = "Cấp độ Cường hóa";
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Location = new System.Drawing.Point(7, 34);
            this.label24.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(80, 16);
            this.label24.TabIndex = 20;
            this.label24.Text = "Thuộc Tính :";
            // 
            // txtTSUpgrade
            // 
            this.txtTSUpgrade.Location = new System.Drawing.Point(144, 64);
            this.txtTSUpgrade.Margin = new System.Windows.Forms.Padding(4);
            this.txtTSUpgrade.Name = "txtTSUpgrade";
            this.txtTSUpgrade.Size = new System.Drawing.Size(149, 22);
            this.txtTSUpgrade.TabIndex = 16;
            this.txtTSUpgrade.Text = "0";
            // 
            // cbxCHTrangSuc
            // 
            this.cbxCHTrangSuc.FormattingEnabled = true;
            this.cbxCHTrangSuc.Location = new System.Drawing.Point(103, 31);
            this.cbxCHTrangSuc.Margin = new System.Windows.Forms.Padding(4);
            this.cbxCHTrangSuc.Name = "cbxCHTrangSuc";
            this.cbxCHTrangSuc.Size = new System.Drawing.Size(192, 24);
            this.cbxCHTrangSuc.TabIndex = 10;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(8, 42);
            this.label13.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(60, 16);
            this.label13.TabIndex = 21;
            this.label13.Text = "Số lượng";
            // 
            // cbOption4
            // 
            this.cbOption4.FormattingEnabled = true;
            this.cbOption4.Location = new System.Drawing.Point(109, 199);
            this.cbOption4.Margin = new System.Windows.Forms.Padding(4);
            this.cbOption4.Name = "cbOption4";
            this.cbOption4.Size = new System.Drawing.Size(135, 24);
            this.cbOption4.TabIndex = 12;
            // 
            // tbOption4
            // 
            this.tbOption4.Location = new System.Drawing.Point(253, 201);
            this.tbOption4.Margin = new System.Windows.Forms.Padding(4);
            this.tbOption4.Name = "tbOption4";
            this.tbOption4.Size = new System.Drawing.Size(40, 22);
            this.tbOption4.TabIndex = 19;
            this.tbOption4.Text = "0";
            // 
            // cbThuocTinh
            // 
            this.cbThuocTinh.FormattingEnabled = true;
            this.cbThuocTinh.Location = new System.Drawing.Point(109, 62);
            this.cbThuocTinh.Margin = new System.Windows.Forms.Padding(4);
            this.cbThuocTinh.Name = "cbThuocTinh";
            this.cbThuocTinh.Size = new System.Drawing.Size(135, 24);
            this.cbThuocTinh.TabIndex = 13;
            // 
            // tbOption3
            // 
            this.tbOption3.Location = new System.Drawing.Point(253, 169);
            this.tbOption3.Margin = new System.Windows.Forms.Padding(4);
            this.tbOption3.Name = "tbOption3";
            this.tbOption3.Size = new System.Drawing.Size(40, 22);
            this.tbOption3.TabIndex = 18;
            this.tbOption3.Text = "0";
            // 
            // txtSLMau
            // 
            this.txtSLMau.Location = new System.Drawing.Point(167, 17);
            this.txtSLMau.Margin = new System.Windows.Forms.Padding(4);
            this.txtSLMau.Name = "txtSLMau";
            this.txtSLMau.Size = new System.Drawing.Size(115, 22);
            this.txtSLMau.TabIndex = 24;
            this.txtSLMau.Text = "0";
            // 
            // tbCuongHoa
            // 
            this.tbCuongHoa.Location = new System.Drawing.Point(231, 28);
            this.tbCuongHoa.Margin = new System.Windows.Forms.Padding(4);
            this.tbCuongHoa.Name = "tbCuongHoa";
            this.tbCuongHoa.Size = new System.Drawing.Size(63, 22);
            this.tbCuongHoa.TabIndex = 14;
            this.tbCuongHoa.Text = "0";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(4, 20);
            this.label14.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(146, 16);
            this.label14.TabIndex = 25;
            this.label14.Text = "Lượng HP/MP Hồi phục";
            // 
            // tbOption2
            // 
            this.tbOption2.Location = new System.Drawing.Point(253, 133);
            this.tbOption2.Margin = new System.Windows.Forms.Padding(4);
            this.tbOption2.Name = "tbOption2";
            this.tbOption2.Size = new System.Drawing.Size(40, 22);
            this.tbOption2.TabIndex = 17;
            this.tbOption2.Text = "0";
            // 
            // tbThuocTinh
            // 
            this.tbThuocTinh.Location = new System.Drawing.Point(253, 62);
            this.tbThuocTinh.Margin = new System.Windows.Forms.Padding(4);
            this.tbThuocTinh.Name = "tbThuocTinh";
            this.tbThuocTinh.Size = new System.Drawing.Size(40, 22);
            this.tbThuocTinh.TabIndex = 15;
            this.tbThuocTinh.Text = "0";
            // 
            // tbOption1
            // 
            this.tbOption1.Location = new System.Drawing.Point(253, 98);
            this.tbOption1.Margin = new System.Windows.Forms.Padding(4);
            this.tbOption1.Name = "tbOption1";
            this.tbOption1.Size = new System.Drawing.Size(40, 22);
            this.tbOption1.TabIndex = 16;
            this.tbOption1.Text = "0";
            // 
            // gtbSoulTrung
            // 
            this.gtbSoulTrung.Controls.Add(this.linkLabel1);
            this.gtbSoulTrung.Controls.Add(this.txtTTSoulTrung);
            this.gtbSoulTrung.Controls.Add(this.cboSoulTrung);
            this.gtbSoulTrung.Location = new System.Drawing.Point(545, 464);
            this.gtbSoulTrung.Margin = new System.Windows.Forms.Padding(4);
            this.gtbSoulTrung.Name = "gtbSoulTrung";
            this.gtbSoulTrung.Padding = new System.Windows.Forms.Padding(4);
            this.gtbSoulTrung.Size = new System.Drawing.Size(315, 89);
            this.gtbSoulTrung.TabIndex = 56;
            this.gtbSoulTrung.TabStop = false;
            this.gtbSoulTrung.Text = "Thuộc tính Soul Trung";
            // 
            // linkLabel1
            // 
            this.linkLabel1.AutoSize = true;
            this.linkLabel1.Location = new System.Drawing.Point(4, 59);
            this.linkLabel1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.linkLabel1.Name = "linkLabel1";
            this.linkLabel1.Size = new System.Drawing.Size(71, 16);
            this.linkLabel1.TabIndex = 39;
            this.linkLabel1.TabStop = true;
            this.linkLabel1.Text = "Danh sách";
            this.linkLabel1.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel1_LinkClicked_1);
            // 
            // txtTTSoulTrung
            // 
            this.txtTTSoulTrung.Location = new System.Drawing.Point(253, 31);
            this.txtTTSoulTrung.Margin = new System.Windows.Forms.Padding(4);
            this.txtTTSoulTrung.Name = "txtTTSoulTrung";
            this.txtTTSoulTrung.Size = new System.Drawing.Size(40, 22);
            this.txtTTSoulTrung.TabIndex = 16;
            this.txtTTSoulTrung.Text = "0";
            // 
            // cboSoulTrung
            // 
            this.cboSoulTrung.FormattingEnabled = true;
            this.cboSoulTrung.Location = new System.Drawing.Point(8, 30);
            this.cboSoulTrung.Margin = new System.Windows.Forms.Padding(4);
            this.cboSoulTrung.Name = "cboSoulTrung";
            this.cboSoulTrung.Size = new System.Drawing.Size(236, 24);
            this.cboSoulTrung.TabIndex = 10;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.ForeColor = System.Drawing.Color.Red;
            this.label15.Location = new System.Drawing.Point(15, 46);
            this.label15.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(151, 16);
            this.label15.TabIndex = 27;
            this.label15.Text = "Số lượng máu >= 200000";
            // 
            // grbOnline
            // 
            this.grbOnline.Controls.Add(this.rdbAll);
            this.grbOnline.Controls.Add(this.rdbAllTa);
            this.grbOnline.Controls.Add(this.rdbAllChinh);
            this.grbOnline.Location = new System.Drawing.Point(684, 9);
            this.grbOnline.Margin = new System.Windows.Forms.Padding(4);
            this.grbOnline.Name = "grbOnline";
            this.grbOnline.Padding = new System.Windows.Forms.Padding(4);
            this.grbOnline.Size = new System.Drawing.Size(291, 47);
            this.grbOnline.TabIndex = 57;
            this.grbOnline.TabStop = false;
            // 
            // rdbAll
            // 
            this.rdbAll.AutoSize = true;
            this.rdbAll.Location = new System.Drawing.Point(199, 21);
            this.rdbAll.Margin = new System.Windows.Forms.Padding(4);
            this.rdbAll.Name = "rdbAll";
            this.rdbAll.Size = new System.Drawing.Size(66, 20);
            this.rdbAll.TabIndex = 27;
            this.rdbAll.TabStop = true;
            this.rdbAll.Text = "Tất cả";
            this.rdbAll.UseVisualStyleBackColor = true;
            // 
            // rdbAllTa
            // 
            this.rdbAllTa.AutoSize = true;
            this.rdbAllTa.Location = new System.Drawing.Point(121, 21);
            this.rdbAllTa.Margin = new System.Windows.Forms.Padding(4);
            this.rdbAllTa.Name = "rdbAllTa";
            this.rdbAllTa.Size = new System.Drawing.Size(63, 20);
            this.rdbAllTa.TabIndex = 26;
            this.rdbAllTa.TabStop = true;
            this.rdbAllTa.Text = "All Tà";
            this.rdbAllTa.UseVisualStyleBackColor = true;
            // 
            // rdbAllChinh
            // 
            this.rdbAllChinh.AutoSize = true;
            this.rdbAllChinh.Location = new System.Drawing.Point(21, 21);
            this.rdbAllChinh.Margin = new System.Windows.Forms.Padding(4);
            this.rdbAllChinh.Name = "rdbAllChinh";
            this.rdbAllChinh.Size = new System.Drawing.Size(79, 20);
            this.rdbAllChinh.TabIndex = 25;
            this.rdbAllChinh.TabStop = true;
            this.rdbAllChinh.Text = "All Chính";
            this.rdbAllChinh.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(9, 27);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(54, 16);
            this.label2.TabIndex = 0;
            this.label2.Text = "ID Item :";
            // 
            // grpNgoc
            // 
            this.grpNgoc.Controls.Add(this.txtSLJew);
            this.grpNgoc.Controls.Add(this.cboJewelry);
            this.grpNgoc.Location = new System.Drawing.Point(224, 143);
            this.grpNgoc.Margin = new System.Windows.Forms.Padding(4);
            this.grpNgoc.Name = "grpNgoc";
            this.grpNgoc.Padding = new System.Windows.Forms.Padding(4);
            this.grpNgoc.Size = new System.Drawing.Size(304, 86);
            this.grpNgoc.TabIndex = 45;
            this.grpNgoc.TabStop = false;
            this.grpNgoc.Text = "Thuộc tính Ngọc";
            // 
            // txtSLJew
            // 
            this.txtSLJew.Location = new System.Drawing.Point(212, 36);
            this.txtSLJew.Margin = new System.Windows.Forms.Padding(4);
            this.txtSLJew.Name = "txtSLJew";
            this.txtSLJew.Size = new System.Drawing.Size(40, 22);
            this.txtSLJew.TabIndex = 16;
            this.txtSLJew.Text = "0";
            // 
            // cboJewelry
            // 
            this.cboJewelry.FormattingEnabled = true;
            this.cboJewelry.Location = new System.Drawing.Point(13, 36);
            this.cboJewelry.Margin = new System.Windows.Forms.Padding(4);
            this.cboJewelry.Name = "cboJewelry";
            this.cboJewelry.Size = new System.Drawing.Size(175, 24);
            this.cboJewelry.TabIndex = 10;
            // 
            // tabOne
            // 
            this.tabOne.Controls.Add(this.picture_NTC6);
            this.tabOne.Controls.Add(this.picture_NTC5);
            this.tabOne.Controls.Add(this.picture_NTC4);
            this.tabOne.Controls.Add(this.picture_NTC3);
            this.tabOne.Controls.Add(this.picture_NTC2);
            this.tabOne.Controls.Add(this.picture_NTC1);
            this.tabOne.Controls.Add(this.button1);
            this.tabOne.Controls.Add(this.pictureTuiPET);
            this.tabOne.Controls.Add(this.picHavenPet);
            this.tabOne.Controls.Add(this.groupTHPet);
            this.tabOne.Controls.Add(this.picSubBag);
            this.tabOne.Controls.Add(this.picAoGuild);
            this.tabOne.Controls.Add(this.btnGetInfo);
            this.tabOne.Controls.Add(this.picPet);
            this.tabOne.Controls.Add(this.grbCHTrangSuc);
            this.tabOne.Controls.Add(this.picPhuKien);
            this.tabOne.Controls.Add(this.gtbSoulTrung);
            this.tabOne.Controls.Add(this.picTayPhai);
            this.tabOne.Controls.Add(this.label23);
            this.tabOne.Controls.Add(this.picGiay);
            this.tabOne.Controls.Add(this.label21);
            this.tabOne.Controls.Add(this.picTayTrai);
            this.tabOne.Controls.Add(this.label20);
            this.tabOne.Controls.Add(this.picNhanPhai);
            this.tabOne.Controls.Add(this.label19);
            this.tabOne.Controls.Add(this.picAo);
            this.tabOne.Controls.Add(this.label18);
            this.tabOne.Controls.Add(this.picNhanTrai);
            this.tabOne.Controls.Add(this.label17);
            this.tabOne.Controls.Add(this.picBongTaiPhai);
            this.tabOne.Controls.Add(this.label16);
            this.tabOne.Controls.Add(this.picDayChuyen);
            this.tabOne.Controls.Add(this.grpNgoc);
            this.tabOne.Controls.Add(this.picBongTaiTrai);
            this.tabOne.Controls.Add(this.groupBox1);
            this.tabOne.Controls.Add(this.picAoChoang);
            this.tabOne.Controls.Add(this.grbNHT);
            this.tabOne.Controls.Add(this.picGiap);
            this.tabOne.Controls.Add(this.btAdd);
            this.tabOne.Controls.Add(this.picVuKhi);
            this.tabOne.Controls.Add(this.gbInfoItem);
            this.tabOne.Controls.Add(this.picInventor);
            this.tabOne.Controls.Add(this.grbMauSt);
            this.tabOne.Controls.Add(this.grbTTCH);
            this.tabOne.Controls.Add(this.ptbItem);
            this.tabOne.Controls.Add(this.txtUsername);
            this.tabOne.Location = new System.Drawing.Point(4, 25);
            this.tabOne.Margin = new System.Windows.Forms.Padding(4);
            this.tabOne.Name = "tabOne";
            this.tabOne.Padding = new System.Windows.Forms.Padding(4);
            this.tabOne.Size = new System.Drawing.Size(1590, 762);
            this.tabOne.TabIndex = 0;
            this.tabOne.Text = "Create Item";
            this.tabOne.UseVisualStyleBackColor = true;
            this.tabOne.Click += new System.EventHandler(this.tabOne_Click);
            // 
            // picture_NTC6
            // 
            this.picture_NTC6.BackColor = System.Drawing.Color.Transparent;
            this.picture_NTC6.Location = new System.Drawing.Point(1484, 630);
            this.picture_NTC6.Margin = new System.Windows.Forms.Padding(4);
            this.picture_NTC6.Name = "picture_NTC6";
            this.picture_NTC6.Size = new System.Drawing.Size(36, 33);
            this.picture_NTC6.TabIndex = 123;
            this.picture_NTC6.TabStop = false;
            this.picture_NTC6.Tag = "0";
            // 
            // picture_NTC5
            // 
            this.picture_NTC5.BackColor = System.Drawing.Color.Transparent;
            this.picture_NTC5.Location = new System.Drawing.Point(1440, 630);
            this.picture_NTC5.Margin = new System.Windows.Forms.Padding(4);
            this.picture_NTC5.Name = "picture_NTC5";
            this.picture_NTC5.Size = new System.Drawing.Size(36, 33);
            this.picture_NTC5.TabIndex = 122;
            this.picture_NTC5.TabStop = false;
            this.picture_NTC5.Tag = "0";
            // 
            // picture_NTC4
            // 
            this.picture_NTC4.BackColor = System.Drawing.Color.Transparent;
            this.picture_NTC4.Location = new System.Drawing.Point(1396, 630);
            this.picture_NTC4.Margin = new System.Windows.Forms.Padding(4);
            this.picture_NTC4.Name = "picture_NTC4";
            this.picture_NTC4.Size = new System.Drawing.Size(36, 33);
            this.picture_NTC4.TabIndex = 121;
            this.picture_NTC4.TabStop = false;
            this.picture_NTC4.Tag = "0";
            // 
            // picture_NTC3
            // 
            this.picture_NTC3.BackColor = System.Drawing.Color.Transparent;
            this.picture_NTC3.Location = new System.Drawing.Point(1352, 630);
            this.picture_NTC3.Margin = new System.Windows.Forms.Padding(4);
            this.picture_NTC3.Name = "picture_NTC3";
            this.picture_NTC3.Size = new System.Drawing.Size(36, 33);
            this.picture_NTC3.TabIndex = 120;
            this.picture_NTC3.TabStop = false;
            this.picture_NTC3.Tag = "0";
            // 
            // picture_NTC2
            // 
            this.picture_NTC2.BackColor = System.Drawing.Color.Transparent;
            this.picture_NTC2.Location = new System.Drawing.Point(1308, 630);
            this.picture_NTC2.Margin = new System.Windows.Forms.Padding(4);
            this.picture_NTC2.Name = "picture_NTC2";
            this.picture_NTC2.Size = new System.Drawing.Size(36, 33);
            this.picture_NTC2.TabIndex = 119;
            this.picture_NTC2.TabStop = false;
            this.picture_NTC2.Tag = "0";
            // 
            // picture_NTC1
            // 
            this.picture_NTC1.BackColor = System.Drawing.Color.Transparent;
            this.picture_NTC1.Location = new System.Drawing.Point(1264, 630);
            this.picture_NTC1.Margin = new System.Windows.Forms.Padding(4);
            this.picture_NTC1.Name = "picture_NTC1";
            this.picture_NTC1.Size = new System.Drawing.Size(36, 33);
            this.picture_NTC1.TabIndex = 118;
            this.picture_NTC1.TabStop = false;
            this.picture_NTC1.Tag = "0";
            this.picture_NTC1.Click += new System.EventHandler(this.picture_NTC1_Click);
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.button1.Location = new System.Drawing.Point(799, 553);
            this.button1.Margin = new System.Windows.Forms.Padding(4);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(76, 148);
            this.button1.TabIndex = 89;
            this.button1.Text = "CHECK KHO";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // pictureTuiPET
            // 
            this.pictureTuiPET.BackgroundImage = global::RxjhServer.Properties.Resources.window_pet_inven;
            this.pictureTuiPET.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureTuiPET.ErrorImage = null;
            this.pictureTuiPET.InitialImage = null;
            this.pictureTuiPET.Location = new System.Drawing.Point(888, 524);
            this.pictureTuiPET.Margin = new System.Windows.Forms.Padding(4);
            this.pictureTuiPET.Name = "pictureTuiPET";
            this.pictureTuiPET.Size = new System.Drawing.Size(227, 260);
            this.pictureTuiPET.TabIndex = 88;
            this.pictureTuiPET.TabStop = false;
            this.pictureTuiPET.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // picHavenPet
            // 
            this.picHavenPet.BackColor = System.Drawing.Color.Transparent;
            this.picHavenPet.Location = new System.Drawing.Point(1371, 249);
            this.picHavenPet.Margin = new System.Windows.Forms.Padding(4);
            this.picHavenPet.Name = "picHavenPet";
            this.picHavenPet.Size = new System.Drawing.Size(43, 39);
            this.picHavenPet.TabIndex = 87;
            this.picHavenPet.TabStop = false;
            this.picHavenPet.Tag = "15";
            this.picHavenPet.Visible = false;
            // 
            // groupTHPet
            // 
            this.groupTHPet.Controls.Add(this.cbTHPet);
            this.groupTHPet.Location = new System.Drawing.Point(224, 354);
            this.groupTHPet.Margin = new System.Windows.Forms.Padding(4);
            this.groupTHPet.Name = "groupTHPet";
            this.groupTHPet.Padding = new System.Windows.Forms.Padding(4);
            this.groupTHPet.Size = new System.Drawing.Size(304, 86);
            this.groupTHPet.TabIndex = 60;
            this.groupTHPet.TabStop = false;
            this.groupTHPet.Text = "Tiến Hóa HeavenPet";
            // 
            // cbTHPet
            // 
            this.cbTHPet.FormattingEnabled = true;
            this.cbTHPet.Location = new System.Drawing.Point(13, 36);
            this.cbTHPet.Margin = new System.Windows.Forms.Padding(4);
            this.cbTHPet.Name = "cbTHPet";
            this.cbTHPet.Size = new System.Drawing.Size(253, 24);
            this.cbTHPet.TabIndex = 10;
            // 
            // picSubBag
            // 
            this.picSubBag.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.picSubBag.ErrorImage = null;
            this.picSubBag.Image = global::RxjhServer.Properties.Resources.window_inventory_sub_bag;
            this.picSubBag.InitialImage = null;
            this.picSubBag.Location = new System.Drawing.Point(887, 1);
            this.picSubBag.Margin = new System.Windows.Forms.Padding(4);
            this.picSubBag.Name = "picSubBag";
            this.picSubBag.Size = new System.Drawing.Size(329, 313);
            this.picSubBag.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.picSubBag.TabIndex = 86;
            this.picSubBag.TabStop = false;
            this.picSubBag.Click += new System.EventHandler(this.picSubBag_Click);
            // 
            // picAoGuild
            // 
            this.picAoGuild.BackColor = System.Drawing.Color.Transparent;
            this.picAoGuild.Location = new System.Drawing.Point(1479, 180);
            this.picAoGuild.Margin = new System.Windows.Forms.Padding(4);
            this.picAoGuild.Name = "picAoGuild";
            this.picAoGuild.Size = new System.Drawing.Size(43, 39);
            this.picAoGuild.TabIndex = 85;
            this.picAoGuild.TabStop = false;
            this.picAoGuild.Tag = "13";
            this.picAoGuild.Visible = false;
            // 
            // btnGetInfo
            // 
            this.btnGetInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGetInfo.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.btnGetInfo.Location = new System.Drawing.Point(11, 457);
            this.btnGetInfo.Margin = new System.Windows.Forms.Padding(4);
            this.btnGetInfo.Name = "btnGetInfo";
            this.btnGetInfo.Size = new System.Drawing.Size(196, 48);
            this.btnGetInfo.TabIndex = 59;
            this.btnGetInfo.Text = "GET INFO";
            this.btnGetInfo.UseVisualStyleBackColor = true;
            this.btnGetInfo.Click += new System.EventHandler(this.btnGetInfo_Click);
            // 
            // picPet
            // 
            this.picPet.BackColor = System.Drawing.Color.Transparent;
            this.picPet.Location = new System.Drawing.Point(1472, 238);
            this.picPet.Margin = new System.Windows.Forms.Padding(4);
            this.picPet.Name = "picPet";
            this.picPet.Size = new System.Drawing.Size(43, 39);
            this.picPet.TabIndex = 84;
            this.picPet.TabStop = false;
            this.picPet.Tag = "14";
            this.picPet.Visible = false;
            // 
            // picPhuKien
            // 
            this.picPhuKien.BackColor = System.Drawing.Color.Transparent;
            this.picPhuKien.Location = new System.Drawing.Point(1472, 121);
            this.picPhuKien.Margin = new System.Windows.Forms.Padding(4);
            this.picPhuKien.Name = "picPhuKien";
            this.picPhuKien.Size = new System.Drawing.Size(43, 39);
            this.picPhuKien.TabIndex = 83;
            this.picPhuKien.TabStop = false;
            this.picPhuKien.Tag = "12";
            this.picPhuKien.Visible = false;
            // 
            // picTayPhai
            // 
            this.picTayPhai.BackColor = System.Drawing.Color.Transparent;
            this.picTayPhai.Location = new System.Drawing.Point(1420, 203);
            this.picTayPhai.Margin = new System.Windows.Forms.Padding(4);
            this.picTayPhai.Name = "picTayPhai";
            this.picTayPhai.Size = new System.Drawing.Size(43, 39);
            this.picTayPhai.TabIndex = 82;
            this.picTayPhai.TabStop = false;
            this.picTayPhai.Tag = "2";
            this.picTayPhai.Visible = false;
            // 
            // picGiay
            // 
            this.picGiay.BackColor = System.Drawing.Color.Transparent;
            this.picGiay.Location = new System.Drawing.Point(1371, 203);
            this.picGiay.Margin = new System.Windows.Forms.Padding(4);
            this.picGiay.Name = "picGiay";
            this.picGiay.Size = new System.Drawing.Size(43, 39);
            this.picGiay.TabIndex = 81;
            this.picGiay.TabStop = false;
            this.picGiay.Tag = "4";
            this.picGiay.Visible = false;
            // 
            // picTayTrai
            // 
            this.picTayTrai.BackColor = System.Drawing.Color.Transparent;
            this.picTayTrai.Location = new System.Drawing.Point(1321, 203);
            this.picTayTrai.Margin = new System.Windows.Forms.Padding(4);
            this.picTayTrai.Name = "picTayTrai";
            this.picTayTrai.Size = new System.Drawing.Size(43, 39);
            this.picTayTrai.TabIndex = 80;
            this.picTayTrai.TabStop = false;
            this.picTayTrai.Tag = "1";
            this.picTayTrai.Visible = false;
            // 
            // picNhanPhai
            // 
            this.picNhanPhai.BackColor = System.Drawing.Color.Transparent;
            this.picNhanPhai.Location = new System.Drawing.Point(1420, 158);
            this.picNhanPhai.Margin = new System.Windows.Forms.Padding(4);
            this.picNhanPhai.Name = "picNhanPhai";
            this.picNhanPhai.Size = new System.Drawing.Size(43, 39);
            this.picNhanPhai.TabIndex = 79;
            this.picNhanPhai.TabStop = false;
            this.picNhanPhai.Tag = "10";
            this.picNhanPhai.Visible = false;
            // 
            // picAo
            // 
            this.picAo.BackColor = System.Drawing.Color.Transparent;
            this.picAo.Location = new System.Drawing.Point(1371, 158);
            this.picAo.Margin = new System.Windows.Forms.Padding(4);
            this.picAo.Name = "picAo";
            this.picAo.Size = new System.Drawing.Size(43, 39);
            this.picAo.TabIndex = 78;
            this.picAo.TabStop = false;
            this.picAo.Tag = "0";
            this.picAo.Visible = false;
            // 
            // picNhanTrai
            // 
            this.picNhanTrai.BackColor = System.Drawing.Color.Transparent;
            this.picNhanTrai.Location = new System.Drawing.Point(1321, 158);
            this.picNhanTrai.Margin = new System.Windows.Forms.Padding(4);
            this.picNhanTrai.Name = "picNhanTrai";
            this.picNhanTrai.Size = new System.Drawing.Size(43, 39);
            this.picNhanTrai.TabIndex = 77;
            this.picNhanTrai.TabStop = false;
            this.picNhanTrai.Tag = "9";
            this.picNhanTrai.Visible = false;
            // 
            // picBongTaiPhai
            // 
            this.picBongTaiPhai.BackColor = System.Drawing.Color.Transparent;
            this.picBongTaiPhai.Location = new System.Drawing.Point(1420, 112);
            this.picBongTaiPhai.Margin = new System.Windows.Forms.Padding(4);
            this.picBongTaiPhai.Name = "picBongTaiPhai";
            this.picBongTaiPhai.Size = new System.Drawing.Size(43, 39);
            this.picBongTaiPhai.TabIndex = 76;
            this.picBongTaiPhai.TabStop = false;
            this.picBongTaiPhai.Tag = "8";
            this.picBongTaiPhai.Visible = false;
            // 
            // picDayChuyen
            // 
            this.picDayChuyen.BackColor = System.Drawing.Color.Transparent;
            this.picDayChuyen.Location = new System.Drawing.Point(1371, 112);
            this.picDayChuyen.Margin = new System.Windows.Forms.Padding(4);
            this.picDayChuyen.Name = "picDayChuyen";
            this.picDayChuyen.Size = new System.Drawing.Size(43, 39);
            this.picDayChuyen.TabIndex = 75;
            this.picDayChuyen.TabStop = false;
            this.picDayChuyen.Tag = "6";
            this.picDayChuyen.Visible = false;
            // 
            // picBongTaiTrai
            // 
            this.picBongTaiTrai.BackColor = System.Drawing.Color.Transparent;
            this.picBongTaiTrai.Location = new System.Drawing.Point(1321, 112);
            this.picBongTaiTrai.Margin = new System.Windows.Forms.Padding(4);
            this.picBongTaiTrai.Name = "picBongTaiTrai";
            this.picBongTaiTrai.Size = new System.Drawing.Size(43, 39);
            this.picBongTaiTrai.TabIndex = 74;
            this.picBongTaiTrai.TabStop = false;
            this.picBongTaiTrai.Tag = "7";
            this.picBongTaiTrai.Visible = false;
            this.picBongTaiTrai.Click += new System.EventHandler(this.picBongTaiTrai_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label12);
            this.groupBox1.Controls.Add(this.txtSL);
            this.groupBox1.Controls.Add(this.label13);
            this.groupBox1.Controls.Add(this.label11);
            this.groupBox1.Controls.Add(this.chkKhoa);
            this.groupBox1.Controls.Add(this.label10);
            this.groupBox1.Controls.Add(this.txtHSD);
            this.groupBox1.Location = new System.Drawing.Point(15, 256);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox1.Size = new System.Drawing.Size(196, 194);
            this.groupBox1.TabIndex = 44;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Số lượng";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.ForeColor = System.Drawing.Color.Red;
            this.label12.Location = new System.Drawing.Point(37, 159);
            this.label12.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(109, 16);
            this.label12.TabIndex = 26;
            this.label12.Text = "*<0 không có hạn";
            // 
            // picAoChoang
            // 
            this.picAoChoang.BackColor = System.Drawing.Color.Transparent;
            this.picAoChoang.Location = new System.Drawing.Point(1268, 238);
            this.picAoChoang.Margin = new System.Windows.Forms.Padding(4);
            this.picAoChoang.Name = "picAoChoang";
            this.picAoChoang.Size = new System.Drawing.Size(43, 39);
            this.picAoChoang.TabIndex = 73;
            this.picAoChoang.TabStop = false;
            this.picAoChoang.Tag = "11";
            this.picAoChoang.Visible = false;
            // 
            // grbNHT
            // 
            this.grbNHT.Controls.Add(this.lblShowKC);
            this.grbNHT.Controls.Add(this.txtIDVCNHT);
            this.grbNHT.Controls.Add(this.txtSoKC);
            this.grbNHT.Location = new System.Drawing.Point(224, 236);
            this.grbNHT.Margin = new System.Windows.Forms.Padding(4);
            this.grbNHT.Name = "grbNHT";
            this.grbNHT.Padding = new System.Windows.Forms.Padding(4);
            this.grbNHT.Size = new System.Drawing.Size(304, 108);
            this.grbNHT.TabIndex = 47;
            this.grbNHT.TabStop = false;
            this.grbNHT.Text = "Thuộc tính Võ công Nhiệt Huyết thạch";
            // 
            // lblShowKC
            // 
            this.lblShowKC.AutoSize = true;
            this.lblShowKC.Location = new System.Drawing.Point(9, 66);
            this.lblShowKC.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblShowKC.Name = "lblShowKC";
            this.lblShowKC.Size = new System.Drawing.Size(169, 16);
            this.lblShowKC.TabIndex = 24;
            this.lblShowKC.TabStop = true;
            this.lblShowKC.Text = "Hiển thị danh sách khí công";
            this.lblShowKC.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lblShowKC_LinkClicked_1);
            // 
            // txtIDVCNHT
            // 
            this.txtIDVCNHT.Location = new System.Drawing.Point(13, 36);
            this.txtIDVCNHT.Margin = new System.Windows.Forms.Padding(4);
            this.txtIDVCNHT.Name = "txtIDVCNHT";
            this.txtIDVCNHT.Size = new System.Drawing.Size(179, 22);
            this.txtIDVCNHT.TabIndex = 23;
            // 
            // picGiap
            // 
            this.picGiap.BackColor = System.Drawing.Color.Transparent;
            this.picGiap.Location = new System.Drawing.Point(1261, 180);
            this.picGiap.Margin = new System.Windows.Forms.Padding(4);
            this.picGiap.Name = "picGiap";
            this.picGiap.Size = new System.Drawing.Size(43, 39);
            this.picGiap.TabIndex = 72;
            this.picGiap.TabStop = false;
            this.picGiap.Tag = "5";
            this.picGiap.Visible = false;
            // 
            // btAdd
            // 
            this.btAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btAdd.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.btAdd.Location = new System.Drawing.Point(15, 201);
            this.btAdd.Margin = new System.Windows.Forms.Padding(4);
            this.btAdd.Name = "btAdd";
            this.btAdd.Size = new System.Drawing.Size(196, 48);
            this.btAdd.TabIndex = 41;
            this.btAdd.Text = "SEND GIFT";
            this.btAdd.UseVisualStyleBackColor = true;
            this.btAdd.Click += new System.EventHandler(this.btAdd_Click_1);
            // 
            // picVuKhi
            // 
            this.picVuKhi.BackColor = System.Drawing.Color.Transparent;
            this.picVuKhi.Location = new System.Drawing.Point(1268, 121);
            this.picVuKhi.Margin = new System.Windows.Forms.Padding(4);
            this.picVuKhi.Name = "picVuKhi";
            this.picVuKhi.Size = new System.Drawing.Size(43, 39);
            this.picVuKhi.TabIndex = 71;
            this.picVuKhi.TabStop = false;
            this.picVuKhi.Tag = "3";
            this.picVuKhi.Visible = false;
            this.picVuKhi.Click += new System.EventHandler(this.picVuKhi_Click);
            // 
            // gbInfoItem
            // 
            this.gbInfoItem.Controls.Add(this.cbType);
            this.gbInfoItem.Controls.Add(this.label3);
            this.gbInfoItem.Controls.Add(this.tbIDItem);
            this.gbInfoItem.Controls.Add(this.label2);
            this.gbInfoItem.Location = new System.Drawing.Point(224, 15);
            this.gbInfoItem.Margin = new System.Windows.Forms.Padding(4);
            this.gbInfoItem.Name = "gbInfoItem";
            this.gbInfoItem.Padding = new System.Windows.Forms.Padding(4);
            this.gbInfoItem.Size = new System.Drawing.Size(304, 121);
            this.gbInfoItem.TabIndex = 40;
            this.gbInfoItem.TabStop = false;
            this.gbInfoItem.Text = "Info Item";
            // 
            // picInventor
            // 
            this.picInventor.BackgroundImage = global::RxjhServer.Properties.Resources.window_inventory_bag;
            this.picInventor.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.picInventor.ErrorImage = null;
            this.picInventor.InitialImage = null;
            this.picInventor.Location = new System.Drawing.Point(1224, 1);
            this.picInventor.Margin = new System.Windows.Forms.Padding(4);
            this.picInventor.Name = "picInventor";
            this.picInventor.Size = new System.Drawing.Size(329, 751);
            this.picInventor.TabIndex = 70;
            this.picInventor.TabStop = false;
            this.picInventor.UseWaitCursor = true;
            this.picInventor.Click += new System.EventHandler(this.picInventor_Click);
            // 
            // grbMauSt
            // 
            this.grbMauSt.Controls.Add(this.label15);
            this.grbMauSt.Controls.Add(this.label14);
            this.grbMauSt.Controls.Add(this.txtSLMau);
            this.grbMauSt.Location = new System.Drawing.Point(544, 354);
            this.grbMauSt.Margin = new System.Windows.Forms.Padding(4);
            this.grbMauSt.Name = "grbMauSt";
            this.grbMauSt.Padding = new System.Windows.Forms.Padding(4);
            this.grbMauSt.Size = new System.Drawing.Size(316, 84);
            this.grbMauSt.TabIndex = 46;
            this.grbMauSt.TabStop = false;
            this.grbMauSt.Text = "Máu/ Sâm Siêu thị";
            // 
            // grbTTCH
            // 
            this.grbTTCH.Controls.Add(this.label32);
            this.grbTTCH.Controls.Add(this.cbTrungCap);
            this.grbTTCH.Controls.Add(this.label31);
            this.grbTTCH.Controls.Add(this.tboxTinhNgo);
            this.grbTTCH.Controls.Add(this.tbTinhNgo);
            this.grbTTCH.Controls.Add(this.cbOption2);
            this.grbTTCH.Controls.Add(this.label4);
            this.grbTTCH.Controls.Add(this.label5);
            this.grbTTCH.Controls.Add(this.label6);
            this.grbTTCH.Controls.Add(this.label7);
            this.grbTTCH.Controls.Add(this.label8);
            this.grbTTCH.Controls.Add(this.label9);
            this.grbTTCH.Controls.Add(this.cbOption1);
            this.grbTTCH.Controls.Add(this.cbOption3);
            this.grbTTCH.Controls.Add(this.cbOption4);
            this.grbTTCH.Controls.Add(this.tbOption4);
            this.grbTTCH.Controls.Add(this.cbThuocTinh);
            this.grbTTCH.Controls.Add(this.tbOption3);
            this.grbTTCH.Controls.Add(this.tbCuongHoa);
            this.grbTTCH.Controls.Add(this.tbOption2);
            this.grbTTCH.Controls.Add(this.tbThuocTinh);
            this.grbTTCH.Controls.Add(this.tbOption1);
            this.grbTTCH.Controls.Add(this.cbOpTrungCap);
            this.grbTTCH.Location = new System.Drawing.Point(547, 20);
            this.grbTTCH.Margin = new System.Windows.Forms.Padding(4);
            this.grbTTCH.Name = "grbTTCH";
            this.grbTTCH.Padding = new System.Windows.Forms.Padding(4);
            this.grbTTCH.Size = new System.Drawing.Size(315, 325);
            this.grbTTCH.TabIndex = 43;
            this.grbTTCH.TabStop = false;
            this.grbTTCH.Text = "Thuộc tính cường hóa";
            // 
            // label32
            // 
            this.label32.AutoSize = true;
            this.label32.Location = new System.Drawing.Point(15, 268);
            this.label32.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label32.Name = "label32";
            this.label32.Size = new System.Drawing.Size(76, 16);
            this.label32.TabIndex = 23;
            this.label32.Text = "Trung Cấp :";
            // 
            // cbTrungCap
            // 
            this.cbTrungCap.FormattingEnabled = true;
            this.cbTrungCap.Location = new System.Drawing.Point(109, 268);
            this.cbTrungCap.Margin = new System.Windows.Forms.Padding(4);
            this.cbTrungCap.Name = "cbTrungCap";
            this.cbTrungCap.Size = new System.Drawing.Size(135, 24);
            this.cbTrungCap.TabIndex = 24;
            this.cbTrungCap.SelectedIndexChanged += new System.EventHandler(this.cbTrungCap_SelectedIndexChanged);
            // 
            // label31
            // 
            this.label31.AutoSize = true;
            this.label31.Location = new System.Drawing.Point(15, 233);
            this.label31.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label31.Name = "label31";
            this.label31.Size = new System.Drawing.Size(59, 16);
            this.label31.TabIndex = 20;
            this.label31.Text = "Hạ Cấp :";
            this.label31.Click += new System.EventHandler(this.label31_Click);
            // 
            // tboxTinhNgo
            // 
            this.tboxTinhNgo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.Simple;
            this.tboxTinhNgo.FormattingEnabled = true;
            this.tboxTinhNgo.Location = new System.Drawing.Point(109, 233);
            this.tboxTinhNgo.Margin = new System.Windows.Forms.Padding(4);
            this.tboxTinhNgo.Name = "tboxTinhNgo";
            this.tboxTinhNgo.Size = new System.Drawing.Size(135, 25);
            this.tboxTinhNgo.TabIndex = 21;
            this.tboxTinhNgo.Text = "Tỉnh ngộ cấp";
            // 
            // tbTinhNgo
            // 
            this.tbTinhNgo.Location = new System.Drawing.Point(253, 234);
            this.tbTinhNgo.Margin = new System.Windows.Forms.Padding(4);
            this.tbTinhNgo.Name = "tbTinhNgo";
            this.tbTinhNgo.Size = new System.Drawing.Size(40, 22);
            this.tbTinhNgo.TabIndex = 22;
            this.tbTinhNgo.Text = "0";
            // 
            // cbOption2
            // 
            this.cbOption2.FormattingEnabled = true;
            this.cbOption2.Location = new System.Drawing.Point(109, 129);
            this.cbOption2.Margin = new System.Windows.Forms.Padding(4);
            this.cbOption2.Name = "cbOption2";
            this.cbOption2.Size = new System.Drawing.Size(135, 24);
            this.cbOption2.TabIndex = 10;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(15, 32);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(78, 16);
            this.label4.TabIndex = 2;
            this.label4.Text = "Cường hóa :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(15, 68);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(80, 16);
            this.label5.TabIndex = 3;
            this.label5.Text = "Thuộc Tính :";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(15, 98);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(56, 16);
            this.label6.TabIndex = 4;
            this.label6.Text = "Dòng 1 :";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(15, 133);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(53, 16);
            this.label7.TabIndex = 5;
            this.label7.Text = "Dòng 2:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(15, 169);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(53, 16);
            this.label8.TabIndex = 6;
            this.label8.Text = "Dòng 3:";
            // 
            // cbOption1
            // 
            this.cbOption1.FormattingEnabled = true;
            this.cbOption1.Location = new System.Drawing.Point(109, 95);
            this.cbOption1.Margin = new System.Windows.Forms.Padding(4);
            this.cbOption1.Name = "cbOption1";
            this.cbOption1.Size = new System.Drawing.Size(135, 24);
            this.cbOption1.TabIndex = 9;
            // 
            // cbOpTrungCap
            // 
            this.cbOpTrungCap.FormattingEnabled = true;
            this.cbOpTrungCap.Location = new System.Drawing.Point(252, 268);
            this.cbOpTrungCap.Margin = new System.Windows.Forms.Padding(4);
            this.cbOpTrungCap.Name = "cbOpTrungCap";
            this.cbOpTrungCap.Size = new System.Drawing.Size(52, 24);
            this.cbOpTrungCap.TabIndex = 25;
            // 
            // ptbItem
            // 
            this.ptbItem.Location = new System.Drawing.Point(85, 75);
            this.ptbItem.Margin = new System.Windows.Forms.Padding(4);
            this.ptbItem.Name = "ptbItem";
            this.ptbItem.Size = new System.Drawing.Size(53, 49);
            this.ptbItem.TabIndex = 42;
            this.ptbItem.TabStop = false;
            this.ptbItem.Click += new System.EventHandler(this.ptbItem_Click);
            // 
            // txtUsername
            // 
            this.txtUsername.Controls.Add(this.label39);
            this.txtUsername.Controls.Add(this.label38);
            this.txtUsername.Controls.Add(this.label37);
            this.txtUsername.Controls.Add(this.label22);
            this.txtUsername.Controls.Add(this.label33);
            this.txtUsername.Controls.Add(this.txtCash);
            this.txtUsername.Controls.Add(this.txtLevel);
            this.txtUsername.Controls.Add(this.label34);
            this.txtUsername.Controls.Add(this.txtVoHuan);
            this.txtUsername.Controls.Add(this.label35);
            this.txtUsername.Controls.Add(this.txtMoney);
            this.txtUsername.Controls.Add(this.txtHePhai);
            this.txtUsername.Controls.Add(this.txtJobLv);
            this.txtUsername.Controls.Add(this.txtTheLuc);
            this.txtUsername.Controls.Add(this.label36);
            this.txtUsername.Controls.Add(this.txtName);
            this.txtUsername.Location = new System.Drawing.Point(4, 624);
            this.txtUsername.Margin = new System.Windows.Forms.Padding(4);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Padding = new System.Windows.Forms.Padding(4);
            this.txtUsername.Size = new System.Drawing.Size(796, 124);
            this.txtUsername.TabIndex = 69;
            this.txtUsername.TabStop = false;
            this.txtUsername.Text = "Info Item";
            // 
            // label39
            // 
            this.label39.AutoSize = true;
            this.label39.Location = new System.Drawing.Point(497, 55);
            this.label39.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label39.Name = "label39";
            this.label39.Size = new System.Drawing.Size(88, 16);
            this.label39.TabIndex = 53;
            this.label39.Text = "Thăng Chức : ";
            // 
            // label38
            // 
            this.label38.AutoSize = true;
            this.label38.Location = new System.Drawing.Point(321, 55);
            this.label38.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label38.Name = "label38";
            this.label38.Size = new System.Drawing.Size(64, 16);
            this.label38.TabIndex = 52;
            this.label38.Text = "Thế Lực : ";
            // 
            // label37
            // 
            this.label37.AutoSize = true;
            this.label37.Location = new System.Drawing.Point(121, 55);
            this.label37.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label37.Name = "label37";
            this.label37.Size = new System.Drawing.Size(50, 16);
            this.label37.TabIndex = 51;
            this.label37.Text = "Class : ";
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Location = new System.Drawing.Point(284, 95);
            this.label22.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(44, 16);
            this.label22.TabIndex = 49;
            this.label22.Text = "Cash :";
            // 
            // label33
            // 
            this.label33.AutoSize = true;
            this.label33.Location = new System.Drawing.Point(7, 55);
            this.label33.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label33.Name = "label33";
            this.label33.Size = new System.Drawing.Size(32, 16);
            this.label33.TabIndex = 16;
            this.label33.Text = "LV : ";
            // 
            // txtCash
            // 
            this.txtCash.Location = new System.Drawing.Point(341, 91);
            this.txtCash.Margin = new System.Windows.Forms.Padding(4);
            this.txtCash.MaxLength = 10;
            this.txtCash.Name = "txtCash";
            this.txtCash.ReadOnly = true;
            this.txtCash.Size = new System.Drawing.Size(161, 22);
            this.txtCash.TabIndex = 50;
            this.txtCash.TabStop = false;
            this.txtCash.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtLevel
            // 
            this.txtLevel.Location = new System.Drawing.Point(56, 52);
            this.txtLevel.Margin = new System.Windows.Forms.Padding(4);
            this.txtLevel.MaxLength = 10;
            this.txtLevel.Name = "txtLevel";
            this.txtLevel.ReadOnly = true;
            this.txtLevel.Size = new System.Drawing.Size(52, 22);
            this.txtLevel.TabIndex = 15;
            this.txtLevel.TabStop = false;
            this.txtLevel.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label34
            // 
            this.label34.AutoSize = true;
            this.label34.Location = new System.Drawing.Point(511, 95);
            this.label34.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label34.Name = "label34";
            this.label34.Size = new System.Drawing.Size(65, 16);
            this.label34.TabIndex = 11;
            this.label34.Text = "Võ huân : ";
            // 
            // txtVoHuan
            // 
            this.txtVoHuan.Location = new System.Drawing.Point(589, 91);
            this.txtVoHuan.Margin = new System.Windows.Forms.Padding(4);
            this.txtVoHuan.MaxLength = 10;
            this.txtVoHuan.Name = "txtVoHuan";
            this.txtVoHuan.ReadOnly = true;
            this.txtVoHuan.Size = new System.Drawing.Size(168, 22);
            this.txtVoHuan.TabIndex = 12;
            this.txtVoHuan.TabStop = false;
            this.txtVoHuan.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label35
            // 
            this.label35.AutoSize = true;
            this.label35.Location = new System.Drawing.Point(5, 95);
            this.label35.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label35.Name = "label35";
            this.label35.Size = new System.Drawing.Size(57, 16);
            this.label35.TabIndex = 9;
            this.label35.Text = "Money : ";
            // 
            // txtMoney
            // 
            this.txtMoney.Location = new System.Drawing.Point(71, 91);
            this.txtMoney.Margin = new System.Windows.Forms.Padding(4);
            this.txtMoney.MaxLength = 10;
            this.txtMoney.Name = "txtMoney";
            this.txtMoney.ReadOnly = true;
            this.txtMoney.Size = new System.Drawing.Size(195, 22);
            this.txtMoney.TabIndex = 10;
            this.txtMoney.TabStop = false;
            this.txtMoney.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtHePhai
            // 
            this.txtHePhai.Location = new System.Drawing.Point(180, 52);
            this.txtHePhai.Margin = new System.Windows.Forms.Padding(4);
            this.txtHePhai.MaxLength = 10;
            this.txtHePhai.Name = "txtHePhai";
            this.txtHePhai.ReadOnly = true;
            this.txtHePhai.Size = new System.Drawing.Size(131, 22);
            this.txtHePhai.TabIndex = 8;
            this.txtHePhai.TabStop = false;
            this.txtHePhai.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtJobLv
            // 
            this.txtJobLv.Location = new System.Drawing.Point(601, 52);
            this.txtJobLv.Margin = new System.Windows.Forms.Padding(4);
            this.txtJobLv.MaxLength = 10;
            this.txtJobLv.Name = "txtJobLv";
            this.txtJobLv.ReadOnly = true;
            this.txtJobLv.Size = new System.Drawing.Size(52, 22);
            this.txtJobLv.TabIndex = 7;
            this.txtJobLv.TabStop = false;
            this.txtJobLv.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtTheLuc
            // 
            this.txtTheLuc.Location = new System.Drawing.Point(408, 52);
            this.txtTheLuc.Margin = new System.Windows.Forms.Padding(4);
            this.txtTheLuc.MaxLength = 10;
            this.txtTheLuc.Name = "txtTheLuc";
            this.txtTheLuc.ReadOnly = true;
            this.txtTheLuc.Size = new System.Drawing.Size(72, 22);
            this.txtTheLuc.TabIndex = 6;
            this.txtTheLuc.TabStop = false;
            this.txtTheLuc.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label36
            // 
            this.label36.AutoSize = true;
            this.label36.Location = new System.Drawing.Point(3, 21);
            this.label36.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label36.Name = "label36";
            this.label36.Size = new System.Drawing.Size(90, 16);
            this.label36.TabIndex = 0;
            this.label36.Text = "Tên nhân vật :";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(109, 17);
            this.txtName.Margin = new System.Windows.Forms.Padding(4);
            this.txtName.MaxLength = 10;
            this.txtName.Name = "txtName";
            this.txtName.ReadOnly = true;
            this.txtName.Size = new System.Drawing.Size(165, 22);
            this.txtName.TabIndex = 0;
            this.txtName.TabStop = false;
            this.txtName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabOne);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.tabControl1.Location = new System.Drawing.Point(0, 107);
            this.tabControl1.Margin = new System.Windows.Forms.Padding(4);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1598, 791);
            this.tabControl1.TabIndex = 1;
            this.tabControl1.SelectedIndexChanged += new System.EventHandler(this.tabControl1_SelectedIndexChanged);
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.dgvListVipName);
            this.tabPage2.Controls.Add(this.groupBox2);
            this.tabPage2.Location = new System.Drawing.Point(4, 25);
            this.tabPage2.Margin = new System.Windows.Forms.Padding(4);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(4);
            this.tabPage2.Size = new System.Drawing.Size(1590, 762);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Linh tinh";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // dgvListVipName
            // 
            this.dgvListVipName.AllowUserToAddRows = false;
            this.dgvListVipName.AllowUserToDeleteRows = false;
            this.dgvListVipName.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvListVipName.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colID,
            this.colName,
            this.colChar,
            this.colType,
            this.colFromDate,
            this.colToDate});
            this.dgvListVipName.Location = new System.Drawing.Point(345, 7);
            this.dgvListVipName.Margin = new System.Windows.Forms.Padding(4);
            this.dgvListVipName.MultiSelect = false;
            this.dgvListVipName.Name = "dgvListVipName";
            this.dgvListVipName.ReadOnly = true;
            this.dgvListVipName.RowHeadersWidth = 51;
            this.dgvListVipName.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvListVipName.Size = new System.Drawing.Size(628, 316);
            this.dgvListVipName.TabIndex = 24;
            // 
            // colID
            // 
            this.colID.Frozen = true;
            this.colID.HeaderText = "ID";
            this.colID.MinimumWidth = 6;
            this.colID.Name = "colID";
            this.colID.ReadOnly = true;
            this.colID.Width = 20;
            // 
            // colName
            // 
            this.colName.Frozen = true;
            this.colName.HeaderText = "Tài khoản";
            this.colName.MinimumWidth = 6;
            this.colName.Name = "colName";
            this.colName.ReadOnly = true;
            this.colName.Width = 80;
            // 
            // colChar
            // 
            this.colChar.Frozen = true;
            this.colChar.HeaderText = "Nhân Vật";
            this.colChar.MinimumWidth = 6;
            this.colChar.Name = "colChar";
            this.colChar.ReadOnly = true;
            this.colChar.Width = 125;
            // 
            // colType
            // 
            this.colType.Frozen = true;
            this.colType.HeaderText = "Bối Cảnh";
            this.colType.MinimumWidth = 6;
            this.colType.Name = "colType";
            this.colType.ReadOnly = true;
            this.colType.Width = 40;
            // 
            // colFromDate
            // 
            this.colFromDate.HeaderText = "Ngày thiết lập";
            this.colFromDate.MinimumWidth = 6;
            this.colFromDate.Name = "colFromDate";
            this.colFromDate.ReadOnly = true;
            this.colFromDate.Width = 125;
            // 
            // colToDate
            // 
            this.colToDate.HeaderText = "Ngày Hết Hạn";
            this.colToDate.MinimumWidth = 6;
            this.colToDate.Name = "colToDate";
            this.colToDate.ReadOnly = true;
            this.colToDate.Width = 125;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.ptbBoiCanh);
            this.groupBox2.Controls.Add(this.label30);
            this.groupBox2.Controls.Add(this.txtHieuLuc);
            this.groupBox2.Controls.Add(this.label29);
            this.groupBox2.Controls.Add(this.txtColor2B);
            this.groupBox2.Controls.Add(this.txtColor2G);
            this.groupBox2.Controls.Add(this.txtColor2R);
            this.groupBox2.Controls.Add(this.label28);
            this.groupBox2.Controls.Add(this.txtColor1B);
            this.groupBox2.Controls.Add(this.txtColor1G);
            this.groupBox2.Controls.Add(this.txtColor1R);
            this.groupBox2.Controls.Add(this.label27);
            this.groupBox2.Controls.Add(this.btnVipDelete);
            this.groupBox2.Controls.Add(this.txtBoiCanh);
            this.groupBox2.Controls.Add(this.btnVipSetting);
            this.groupBox2.Controls.Add(this.label26);
            this.groupBox2.Location = new System.Drawing.Point(16, 7);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox2.Size = new System.Drawing.Size(305, 345);
            this.groupBox2.TabIndex = 23;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Thiết lập tên vip";
            // 
            // ptbBoiCanh
            // 
            this.ptbBoiCanh.Location = new System.Drawing.Point(12, 258);
            this.ptbBoiCanh.Margin = new System.Windows.Forms.Padding(4);
            this.ptbBoiCanh.Name = "ptbBoiCanh";
            this.ptbBoiCanh.Size = new System.Drawing.Size(281, 74);
            this.ptbBoiCanh.TabIndex = 43;
            this.ptbBoiCanh.TabStop = false;
            // 
            // label30
            // 
            this.label30.AutoSize = true;
            this.label30.ForeColor = System.Drawing.Color.Red;
            this.label30.Location = new System.Drawing.Point(8, 167);
            this.label30.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label30.Name = "label30";
            this.label30.Size = new System.Drawing.Size(152, 16);
            this.label30.TabIndex = 29;
            this.label30.Text = "Tính từ thời điểm thiết lập";
            // 
            // txtHieuLuc
            // 
            this.txtHieuLuc.Location = new System.Drawing.Point(149, 139);
            this.txtHieuLuc.Margin = new System.Windows.Forms.Padding(4);
            this.txtHieuLuc.Name = "txtHieuLuc";
            this.txtHieuLuc.Size = new System.Drawing.Size(143, 22);
            this.txtHieuLuc.TabIndex = 25;
            this.txtHieuLuc.Text = "0";
            // 
            // label29
            // 
            this.label29.AutoSize = true;
            this.label29.Location = new System.Drawing.Point(8, 143);
            this.label29.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label29.Name = "label29";
            this.label29.Size = new System.Drawing.Size(105, 16);
            this.label29.TabIndex = 24;
            this.label29.Text = "Số ngày hiệu lực";
            // 
            // txtColor2B
            // 
            this.txtColor2B.Location = new System.Drawing.Point(223, 96);
            this.txtColor2B.Margin = new System.Windows.Forms.Padding(4);
            this.txtColor2B.Name = "txtColor2B";
            this.txtColor2B.Size = new System.Drawing.Size(45, 22);
            this.txtColor2B.TabIndex = 28;
            this.txtColor2B.Text = "255";
            // 
            // txtColor2G
            // 
            this.txtColor2G.Location = new System.Drawing.Point(153, 96);
            this.txtColor2G.Margin = new System.Windows.Forms.Padding(4);
            this.txtColor2G.Name = "txtColor2G";
            this.txtColor2G.Size = new System.Drawing.Size(45, 22);
            this.txtColor2G.TabIndex = 27;
            this.txtColor2G.Text = "255";
            // 
            // txtColor2R
            // 
            this.txtColor2R.Location = new System.Drawing.Point(85, 96);
            this.txtColor2R.Margin = new System.Windows.Forms.Padding(4);
            this.txtColor2R.Name = "txtColor2R";
            this.txtColor2R.Size = new System.Drawing.Size(45, 22);
            this.txtColor2R.TabIndex = 25;
            this.txtColor2R.Text = "255";
            // 
            // label28
            // 
            this.label28.AutoSize = true;
            this.label28.Location = new System.Drawing.Point(12, 100);
            this.label28.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label28.Name = "label28";
            this.label28.Size = new System.Drawing.Size(43, 16);
            this.label28.TabIndex = 25;
            this.label28.Text = "Màu 2";
            // 
            // txtColor1B
            // 
            this.txtColor1B.Location = new System.Drawing.Point(223, 62);
            this.txtColor1B.Margin = new System.Windows.Forms.Padding(4);
            this.txtColor1B.Name = "txtColor1B";
            this.txtColor1B.Size = new System.Drawing.Size(45, 22);
            this.txtColor1B.TabIndex = 26;
            this.txtColor1B.Text = "255";
            // 
            // txtColor1G
            // 
            this.txtColor1G.Location = new System.Drawing.Point(153, 62);
            this.txtColor1G.Margin = new System.Windows.Forms.Padding(4);
            this.txtColor1G.Name = "txtColor1G";
            this.txtColor1G.Size = new System.Drawing.Size(45, 22);
            this.txtColor1G.TabIndex = 25;
            this.txtColor1G.Text = "255";
            // 
            // txtColor1R
            // 
            this.txtColor1R.Location = new System.Drawing.Point(85, 62);
            this.txtColor1R.Margin = new System.Windows.Forms.Padding(4);
            this.txtColor1R.Name = "txtColor1R";
            this.txtColor1R.Size = new System.Drawing.Size(45, 22);
            this.txtColor1R.TabIndex = 24;
            this.txtColor1R.Text = "255";
            // 
            // label27
            // 
            this.label27.AutoSize = true;
            this.label27.Location = new System.Drawing.Point(12, 65);
            this.label27.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label27.Name = "label27";
            this.label27.Size = new System.Drawing.Size(43, 16);
            this.label27.TabIndex = 24;
            this.label27.Text = "Màu 1";
            // 
            // btnVipDelete
            // 
            this.btnVipDelete.Location = new System.Drawing.Point(0, 0);
            this.btnVipDelete.Margin = new System.Windows.Forms.Padding(4);
            this.btnVipDelete.Name = "btnVipDelete";
            this.btnVipDelete.Size = new System.Drawing.Size(100, 28);
            this.btnVipDelete.TabIndex = 44;
            // 
            // txtBoiCanh
            // 
            this.txtBoiCanh.Location = new System.Drawing.Point(149, 28);
            this.txtBoiCanh.Margin = new System.Windows.Forms.Padding(4);
            this.txtBoiCanh.Name = "txtBoiCanh";
            this.txtBoiCanh.Size = new System.Drawing.Size(143, 22);
            this.txtBoiCanh.TabIndex = 22;
            this.txtBoiCanh.Text = "0";
            this.txtBoiCanh.TextChanged += new System.EventHandler(this.txtBoiCanh_TextChanged);
            // 
            // btnVipSetting
            // 
            this.btnVipSetting.Location = new System.Drawing.Point(12, 199);
            this.btnVipSetting.Margin = new System.Windows.Forms.Padding(4);
            this.btnVipSetting.Name = "btnVipSetting";
            this.btnVipSetting.Size = new System.Drawing.Size(137, 52);
            this.btnVipSetting.TabIndex = 0;
            this.btnVipSetting.Text = "Thiết lập";
            this.btnVipSetting.UseVisualStyleBackColor = true;
            this.btnVipSetting.Click += new System.EventHandler(this.btnVipSetting_Click);
            // 
            // label26
            // 
            this.label26.AutoSize = true;
            this.label26.Location = new System.Drawing.Point(8, 32);
            this.label26.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(123, 16);
            this.label26.TabIndex = 21;
            this.label26.Text = "Bối cảnh Nickname";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(8, 34);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(44, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Name";
            // 
            // cbNameNpc
            // 
            this.cbNameNpc.FormattingEnabled = true;
            this.cbNameNpc.Location = new System.Drawing.Point(63, 31);
            this.cbNameNpc.Margin = new System.Windows.Forms.Padding(4);
            this.cbNameNpc.Name = "cbNameNpc";
            this.cbNameNpc.Size = new System.Drawing.Size(212, 24);
            this.cbNameNpc.TabIndex = 1;
            this.cbNameNpc.SelectedIndexChanged += new System.EventHandler(this.cbNameNpc_SelectedIndexChanged_1);
            // 
            // chkSendAll
            // 
            this.chkSendAll.AutoSize = true;
            this.chkSendAll.Location = new System.Drawing.Point(696, 65);
            this.chkSendAll.Margin = new System.Windows.Forms.Padding(4);
            this.chkSendAll.Name = "chkSendAll";
            this.chkSendAll.Size = new System.Drawing.Size(241, 20);
            this.chkSendAll.TabIndex = 24;
            this.chkSendAll.Text = "Gửi tặng tất cả nhân vật đang Online";
            this.chkSendAll.UseVisualStyleBackColor = true;
            this.chkSendAll.CheckedChanged += new System.EventHandler(this.chkSendAll_CheckedChanged_1);
            // 
            // gbInfoNpc
            // 
            this.gbInfoNpc.Controls.Add(this.chkLoaditem);
            this.gbInfoNpc.Controls.Add(this.chkLoadinfo);
            this.gbInfoNpc.Controls.Add(this.chkReload);
            this.gbInfoNpc.Controls.Add(this.chkSendAll);
            this.gbInfoNpc.Controls.Add(this.grbOnline);
            this.gbInfoNpc.Controls.Add(this.cbNameNpc);
            this.gbInfoNpc.Controls.Add(this.label1);
            this.gbInfoNpc.Location = new System.Drawing.Point(9, 1);
            this.gbInfoNpc.Margin = new System.Windows.Forms.Padding(4);
            this.gbInfoNpc.Name = "gbInfoNpc";
            this.gbInfoNpc.Padding = new System.Windows.Forms.Padding(4);
            this.gbInfoNpc.Size = new System.Drawing.Size(980, 84);
            this.gbInfoNpc.TabIndex = 39;
            this.gbInfoNpc.TabStop = false;
            this.gbInfoNpc.Text = "Nhân vật Online";
            // 
            // chkLoaditem
            // 
            this.chkLoaditem.AutoSize = true;
            this.chkLoaditem.Location = new System.Drawing.Point(416, 34);
            this.chkLoaditem.Margin = new System.Windows.Forms.Padding(4);
            this.chkLoaditem.Name = "chkLoaditem";
            this.chkLoaditem.Size = new System.Drawing.Size(88, 20);
            this.chkLoaditem.TabIndex = 62;
            this.chkLoaditem.Text = "Load Item";
            this.chkLoaditem.UseVisualStyleBackColor = true;
            this.chkLoaditem.CheckedChanged += new System.EventHandler(this.chkLoaditem_CheckedChanged);
            // 
            // chkLoadinfo
            // 
            this.chkLoadinfo.AutoSize = true;
            this.chkLoadinfo.Location = new System.Drawing.Point(308, 34);
            this.chkLoadinfo.Margin = new System.Windows.Forms.Padding(4);
            this.chkLoadinfo.Name = "chkLoadinfo";
            this.chkLoadinfo.Size = new System.Drawing.Size(84, 20);
            this.chkLoadinfo.TabIndex = 61;
            this.chkLoadinfo.Text = "Load Info";
            this.chkLoadinfo.UseVisualStyleBackColor = true;
            this.chkLoadinfo.CheckedChanged += new System.EventHandler(this.chkLoadinfo_CheckedChanged);
            // 
            // chkReload
            // 
            this.chkReload.AutoSize = true;
            this.chkReload.Location = new System.Drawing.Point(537, 34);
            this.chkReload.Margin = new System.Windows.Forms.Padding(4);
            this.chkReload.Name = "chkReload";
            this.chkReload.Size = new System.Drawing.Size(74, 20);
            this.chkReload.TabIndex = 60;
            this.chkReload.Text = "Reload";
            this.chkReload.UseVisualStyleBackColor = true;
            this.chkReload.CheckedChanged += new System.EventHandler(this.chkReload_CheckedChanged);
            // 
            // Reload
            // 
            this.Reload.Interval = 1000;
            this.Reload.Tick += new System.EventHandler(this.Reload_Tick);
            // 
            // timer1
            // 
            this.timer1.Interval = 1000;
            // 
            // frmCreateItem
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1598, 898);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.gbInfoNpc);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmCreateItem";
            this.Text = "TOOL ADD ITEM";
            this.Load += new System.EventHandler(this.frmCreateItem_Load);
            this.grbCHTrangSuc.ResumeLayout(false);
            this.grbCHTrangSuc.PerformLayout();
            this.gtbSoulTrung.ResumeLayout(false);
            this.gtbSoulTrung.PerformLayout();
            this.grbOnline.ResumeLayout(false);
            this.grbOnline.PerformLayout();
            this.grpNgoc.ResumeLayout(false);
            this.grpNgoc.PerformLayout();
            this.tabOne.ResumeLayout(false);
            this.tabOne.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picture_NTC6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picture_NTC5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picture_NTC4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picture_NTC3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picture_NTC2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picture_NTC1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureTuiPET)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picHavenPet)).EndInit();
            this.groupTHPet.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picSubBag)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAoGuild)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picPet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picPhuKien)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picTayPhai)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picGiay)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picTayTrai)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picNhanPhai)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picNhanTrai)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBongTaiPhai)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picDayChuyen)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBongTaiTrai)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picAoChoang)).EndInit();
            this.grbNHT.ResumeLayout(false);
            this.grbNHT.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picGiap)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picVuKhi)).EndInit();
            this.gbInfoItem.ResumeLayout(false);
            this.gbInfoItem.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picInventor)).EndInit();
            this.grbMauSt.ResumeLayout(false);
            this.grbMauSt.PerformLayout();
            this.grbTTCH.ResumeLayout(false);
            this.grbTTCH.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ptbItem)).EndInit();
            this.txtUsername.ResumeLayout(false);
            this.txtUsername.PerformLayout();
            this.tabControl1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvListVipName)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ptbBoiCanh)).EndInit();
            this.gbInfoNpc.ResumeLayout(false);
            this.gbInfoNpc.PerformLayout();
            this.ResumeLayout(false);

		}

		// Token: 0x040003A3 RID: 931
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040003A4 RID: 932
		private global::System.Windows.Forms.Label label23;

		// Token: 0x040003A5 RID: 933
		public global::System.Windows.Forms.ComboBox cbType;

		// Token: 0x040003A6 RID: 934
		private global::System.Windows.Forms.Label label21;

		// Token: 0x040003A7 RID: 935
		private global::System.Windows.Forms.Label label20;

		// Token: 0x040003A8 RID: 936
		private global::System.Windows.Forms.Label label19;

		// Token: 0x040003A9 RID: 937
		private global::System.Windows.Forms.Label label18;

		// Token: 0x040003AA RID: 938
		private global::System.Windows.Forms.Label label9;

		// Token: 0x040003AB RID: 939
		private global::System.Windows.Forms.Label label17;

		// Token: 0x040003AC RID: 940
		private global::System.Windows.Forms.ComboBox cbOption3;

		// Token: 0x040003AD RID: 941
		private global::System.Windows.Forms.TextBox txtSoKC;

		// Token: 0x040003AE RID: 942
		private global::System.Windows.Forms.TextBox txtHSD;

		// Token: 0x040003AF RID: 943
		private global::System.Windows.Forms.Label label16;

		// Token: 0x040003B0 RID: 944
		private global::System.Windows.Forms.Label label11;

		// Token: 0x040003B1 RID: 945
		private global::System.Windows.Forms.CheckBox chkKhoa;

		// Token: 0x040003B2 RID: 946
		private global::System.Windows.Forms.Label label10;

		// Token: 0x040003B3 RID: 947
		private global::System.Windows.Forms.Label label3;

		// Token: 0x040003B4 RID: 948
		private global::System.Windows.Forms.TextBox txtSL;

		// Token: 0x040003B5 RID: 949
		private global::System.Windows.Forms.TextBox tbIDItem;

		// Token: 0x040003B6 RID: 950
		private global::System.Windows.Forms.GroupBox grbCHTrangSuc;

		// Token: 0x040003B7 RID: 951
		private global::System.Windows.Forms.Label label25;

		// Token: 0x040003B8 RID: 952
		private global::System.Windows.Forms.Label label24;

		// Token: 0x040003B9 RID: 953
		private global::System.Windows.Forms.TextBox txtTSUpgrade;

		// Token: 0x040003BA RID: 954
		private global::System.Windows.Forms.ComboBox cbxCHTrangSuc;

		// Token: 0x040003BB RID: 955
		private global::System.Windows.Forms.Label label13;

		// Token: 0x040003BC RID: 956
		private global::System.Windows.Forms.ComboBox cbOption4;

		// Token: 0x040003BD RID: 957
		private global::System.Windows.Forms.TextBox tbOption4;

		// Token: 0x040003BE RID: 958
		private global::System.Windows.Forms.ComboBox cbThuocTinh;

		// Token: 0x040003BF RID: 959
		private global::System.Windows.Forms.TextBox tbOption3;

		// Token: 0x040003C0 RID: 960
		private global::System.Windows.Forms.TextBox txtSLMau;

		// Token: 0x040003C1 RID: 961
		private global::System.Windows.Forms.TextBox tbCuongHoa;

		// Token: 0x040003C2 RID: 962
		private global::System.Windows.Forms.Label label14;

		// Token: 0x040003C3 RID: 963
		private global::System.Windows.Forms.TextBox tbOption2;

		// Token: 0x040003C4 RID: 964
		private global::System.Windows.Forms.TextBox tbThuocTinh;

		// Token: 0x040003C5 RID: 965
		private global::System.Windows.Forms.TextBox tbOption1;

		// Token: 0x040003C6 RID: 966
		private global::System.Windows.Forms.GroupBox gtbSoulTrung;

		// Token: 0x040003C7 RID: 967
		private global::System.Windows.Forms.LinkLabel linkLabel1;

		// Token: 0x040003C8 RID: 968
		private global::System.Windows.Forms.TextBox txtTTSoulTrung;

		// Token: 0x040003C9 RID: 969
		private global::System.Windows.Forms.ComboBox cboSoulTrung;

		// Token: 0x040003CA RID: 970
		private global::System.Windows.Forms.Label label15;

		// Token: 0x040003CB RID: 971
		private global::System.Windows.Forms.GroupBox grbOnline;

		// Token: 0x040003CC RID: 972
		private global::System.Windows.Forms.RadioButton rdbAll;

		// Token: 0x040003CD RID: 973
		private global::System.Windows.Forms.RadioButton rdbAllTa;

		// Token: 0x040003CE RID: 974
		private global::System.Windows.Forms.RadioButton rdbAllChinh;

		// Token: 0x040003CF RID: 975
		private global::System.Windows.Forms.Label label2;

		// Token: 0x040003D0 RID: 976
		private global::System.Windows.Forms.GroupBox grpNgoc;

		// Token: 0x040003D1 RID: 977
		private global::System.Windows.Forms.TextBox txtSLJew;

		// Token: 0x040003D2 RID: 978
		private global::System.Windows.Forms.ComboBox cboJewelry;

		// Token: 0x040003D3 RID: 979
		private global::System.Windows.Forms.TabPage tabOne;

		// Token: 0x040003D4 RID: 980
		private global::System.Windows.Forms.GroupBox groupBox1;

		// Token: 0x040003D5 RID: 981
		private global::System.Windows.Forms.Label label12;

		// Token: 0x040003D6 RID: 982
		private global::System.Windows.Forms.GroupBox grbNHT;

		// Token: 0x040003D7 RID: 983
		private global::System.Windows.Forms.LinkLabel lblShowKC;

		// Token: 0x040003D8 RID: 984
		private global::System.Windows.Forms.TextBox txtIDVCNHT;

		// Token: 0x040003D9 RID: 985
		private global::System.Windows.Forms.Button btAdd;

		// Token: 0x040003DA RID: 986
		private global::System.Windows.Forms.GroupBox gbInfoItem;

		// Token: 0x040003DB RID: 987
		private global::System.Windows.Forms.GroupBox grbMauSt;

		// Token: 0x040003DC RID: 988
		private global::System.Windows.Forms.GroupBox grbTTCH;

		// Token: 0x040003DD RID: 989
		private global::System.Windows.Forms.ComboBox cbOption2;

		// Token: 0x040003DE RID: 990
		private global::System.Windows.Forms.Label label4;

		// Token: 0x040003DF RID: 991
		private global::System.Windows.Forms.Label label5;

		// Token: 0x040003E0 RID: 992
		private global::System.Windows.Forms.Label label6;

		// Token: 0x040003E1 RID: 993
		private global::System.Windows.Forms.Label label7;

		// Token: 0x040003E2 RID: 994
		private global::System.Windows.Forms.Label label8;

		// Token: 0x040003E3 RID: 995
		private global::System.Windows.Forms.ComboBox cbOption1;

		// Token: 0x040003E4 RID: 996
		private global::System.Windows.Forms.PictureBox ptbItem;

		// Token: 0x040003E5 RID: 997
		private global::System.Windows.Forms.TabControl tabControl1;

		// Token: 0x040003E6 RID: 998
		private global::System.Windows.Forms.TabPage tabPage2;

		// Token: 0x040003E7 RID: 999
		private global::System.Windows.Forms.Label label1;

		// Token: 0x040003E8 RID: 1000
		private global::System.Windows.Forms.ComboBox cbNameNpc;

		// Token: 0x040003E9 RID: 1001
		private global::System.Windows.Forms.CheckBox chkSendAll;

		// Token: 0x040003EA RID: 1002
		private global::System.Windows.Forms.GroupBox gbInfoNpc;

		// Token: 0x040003EB RID: 1003
		private global::System.Windows.Forms.GroupBox groupBox2;

		// Token: 0x040003EC RID: 1004
		private global::System.Windows.Forms.Button btnVipDelete;

		// Token: 0x040003ED RID: 1005
		private global::System.Windows.Forms.TextBox txtBoiCanh;

		// Token: 0x040003EE RID: 1006
		private global::System.Windows.Forms.Button btnVipSetting;

		// Token: 0x040003EF RID: 1007
		private global::System.Windows.Forms.Label label26;

		// Token: 0x040003F0 RID: 1008
		private global::System.Windows.Forms.TextBox txtColor2B;

		// Token: 0x040003F1 RID: 1009
		private global::System.Windows.Forms.TextBox txtColor2G;

		// Token: 0x040003F2 RID: 1010
		private global::System.Windows.Forms.TextBox txtColor2R;

		// Token: 0x040003F3 RID: 1011
		private global::System.Windows.Forms.Label label28;

		// Token: 0x040003F4 RID: 1012
		private global::System.Windows.Forms.TextBox txtColor1B;

		// Token: 0x040003F5 RID: 1013
		private global::System.Windows.Forms.TextBox txtColor1G;

		// Token: 0x040003F6 RID: 1014
		private global::System.Windows.Forms.TextBox txtColor1R;

		// Token: 0x040003F7 RID: 1015
		private global::System.Windows.Forms.Label label27;

		// Token: 0x040003F8 RID: 1016
		private global::System.Windows.Forms.ColorDialog colorDialog1;

		// Token: 0x040003F9 RID: 1017
		private global::System.Windows.Forms.Button btnGetInfo;

		// Token: 0x040003FA RID: 1018
		private global::System.Windows.Forms.Label label30;

		// Token: 0x040003FB RID: 1019
		private global::System.Windows.Forms.TextBox txtHieuLuc;

		// Token: 0x040003FC RID: 1020
		private global::System.Windows.Forms.Label label29;

		// Token: 0x040003FD RID: 1021
		private global::System.Windows.Forms.DataGridView dgvListVipName;

		// Token: 0x040003FE RID: 1022
		private global::System.Windows.Forms.PictureBox ptbBoiCanh;

		// Token: 0x040003FF RID: 1023
		private global::System.Windows.Forms.DataGridViewTextBoxColumn colID;

		// Token: 0x04000400 RID: 1024
		private global::System.Windows.Forms.DataGridViewTextBoxColumn colName;

		// Token: 0x04000401 RID: 1025
		private global::System.Windows.Forms.DataGridViewTextBoxColumn colChar;

		// Token: 0x04000402 RID: 1026
		private global::System.Windows.Forms.DataGridViewTextBoxColumn colType;

		// Token: 0x04000403 RID: 1027
		private global::System.Windows.Forms.DataGridViewTextBoxColumn colFromDate;

		// Token: 0x04000404 RID: 1028
		private global::System.Windows.Forms.DataGridViewTextBoxColumn colToDate;

		// Token: 0x04000405 RID: 1029
		private global::System.Windows.Forms.GroupBox groupTHPet;

		// Token: 0x04000406 RID: 1030
		private global::System.Windows.Forms.ComboBox cbTHPet;

		// Token: 0x04000407 RID: 1031
		private global::System.Windows.Forms.Label label32;

		// Token: 0x04000408 RID: 1032
		private global::System.Windows.Forms.ComboBox cbTrungCap;

		// Token: 0x04000409 RID: 1033
		private global::System.Windows.Forms.Label label31;

		// Token: 0x0400040A RID: 1034
		private global::System.Windows.Forms.ComboBox tboxTinhNgo;

		// Token: 0x0400040B RID: 1035
		private global::System.Windows.Forms.TextBox tbTinhNgo;

		// Token: 0x0400040C RID: 1036
		private global::System.Windows.Forms.ComboBox cbOpTrungCap;

		// Token: 0x0400040D RID: 1037
		private global::System.Windows.Forms.Timer Reload;

		// Token: 0x0400040E RID: 1038
		private global::System.Windows.Forms.PictureBox picHavenPet;

		// Token: 0x0400040F RID: 1039
		private global::System.Windows.Forms.PictureBox picSubBag;

		// Token: 0x04000410 RID: 1040
		private global::System.Windows.Forms.PictureBox picAoGuild;

		// Token: 0x04000411 RID: 1041
		private global::System.Windows.Forms.PictureBox picPet;

		// Token: 0x04000412 RID: 1042
		private global::System.Windows.Forms.PictureBox picPhuKien;

		// Token: 0x04000413 RID: 1043
		private global::System.Windows.Forms.PictureBox picTayPhai;

		// Token: 0x04000414 RID: 1044
		private global::System.Windows.Forms.PictureBox picGiay;

		// Token: 0x04000415 RID: 1045
		private global::System.Windows.Forms.PictureBox picTayTrai;

		// Token: 0x04000416 RID: 1046
		private global::System.Windows.Forms.PictureBox picNhanPhai;

		// Token: 0x04000417 RID: 1047
		private global::System.Windows.Forms.PictureBox picAo;

		// Token: 0x04000418 RID: 1048
		private global::System.Windows.Forms.PictureBox picNhanTrai;

		// Token: 0x04000419 RID: 1049
		private global::System.Windows.Forms.PictureBox picBongTaiPhai;

		// Token: 0x0400041A RID: 1050
		private global::System.Windows.Forms.PictureBox picDayChuyen;

		// Token: 0x0400041B RID: 1051
		private global::System.Windows.Forms.PictureBox picBongTaiTrai;

		// Token: 0x0400041C RID: 1052
		private global::System.Windows.Forms.PictureBox picAoChoang;

		// Token: 0x0400041D RID: 1053
		private global::System.Windows.Forms.PictureBox picGiap;

		// Token: 0x0400041E RID: 1054
		private global::System.Windows.Forms.PictureBox picVuKhi;

		// Token: 0x0400041F RID: 1055
		private global::System.Windows.Forms.PictureBox picInventor;

		// Token: 0x04000420 RID: 1056
		private global::System.Windows.Forms.GroupBox txtUsername;

		// Token: 0x04000421 RID: 1057
		private global::System.Windows.Forms.Label label22;

		// Token: 0x04000422 RID: 1058
		private global::System.Windows.Forms.Label label33;

		// Token: 0x04000423 RID: 1059
		private global::System.Windows.Forms.TextBox txtCash;

		// Token: 0x04000424 RID: 1060
		private global::System.Windows.Forms.TextBox txtLevel;

		// Token: 0x04000425 RID: 1061
		private global::System.Windows.Forms.Label label34;

		// Token: 0x04000426 RID: 1062
		private global::System.Windows.Forms.TextBox txtVoHuan;

		// Token: 0x04000427 RID: 1063
		private global::System.Windows.Forms.Label label35;

		// Token: 0x04000428 RID: 1064
		private global::System.Windows.Forms.TextBox txtMoney;

		// Token: 0x04000429 RID: 1065
		private global::System.Windows.Forms.TextBox txtHePhai;

		// Token: 0x0400042A RID: 1066
		private global::System.Windows.Forms.TextBox txtJobLv;

		// Token: 0x0400042B RID: 1067
		private global::System.Windows.Forms.TextBox txtTheLuc;

		// Token: 0x0400042C RID: 1068
		private global::System.Windows.Forms.Label label36;

		// Token: 0x0400042D RID: 1069
		private global::System.Windows.Forms.TextBox txtName;

		// Token: 0x0400042E RID: 1070
		private global::System.Windows.Forms.Timer timer1;

		// Token: 0x0400042F RID: 1071
		private global::System.Windows.Forms.Label label39;

		// Token: 0x04000430 RID: 1072
		private global::System.Windows.Forms.Label label38;

		// Token: 0x04000431 RID: 1073
		private global::System.Windows.Forms.Label label37;

		// Token: 0x04000432 RID: 1074
		private global::System.Windows.Forms.PictureBox pictureTuiPET;

		// Token: 0x04000433 RID: 1075
		private global::System.Windows.Forms.Button button1;

		// Token: 0x04000434 RID: 1076
		private global::System.Windows.Forms.CheckBox chkReload;

		// Token: 0x04000435 RID: 1077
		private global::System.Windows.Forms.CheckBox chkLoaditem;

		// Token: 0x04000436 RID: 1078
		private global::System.Windows.Forms.CheckBox chkLoadinfo;

		// Token: 0x04000437 RID: 1079
		private global::System.Windows.Forms.PictureBox picture_NTC6;

		// Token: 0x04000438 RID: 1080
		private global::System.Windows.Forms.PictureBox picture_NTC5;

		// Token: 0x04000439 RID: 1081
		private global::System.Windows.Forms.PictureBox picture_NTC4;

		// Token: 0x0400043A RID: 1082
		private global::System.Windows.Forms.PictureBox picture_NTC3;

		// Token: 0x0400043B RID: 1083
		private global::System.Windows.Forms.PictureBox picture_NTC2;

		// Token: 0x0400043C RID: 1084
		private global::System.Windows.Forms.PictureBox picture_NTC1;
	}
}
