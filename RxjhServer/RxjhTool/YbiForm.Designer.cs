namespace RxjhTool
{
	// Token: 0x0200002D RID: 45
	public partial class YbiForm : global::System.Windows.Forms.Form
	{
		// Token: 0x06000223 RID: 547 RVA: 0x00011024 File Offset: 0x0000F224
		protected override void Dispose(bool disposing)
		{
			bool flag = disposing && this.components != null;
			bool flag2 = flag;
			if (flag2)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000224 RID: 548 RVA: 0x00011060 File Offset: 0x0000F260
		private void InitializeComponent()
		{
			this.menuStrip1 = new global::System.Windows.Forms.MenuStrip();
			this.文件ToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.打开YBIToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.SaveYBIToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.功能ToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.VatPham入库ToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.listBox1 = new global::System.Windows.Forms.ListBox();
			this.groupBox1 = new global::System.Windows.Forms.GroupBox();
			this.groupBox2 = new global::System.Windows.Forms.GroupBox();
			this.textBox16 = new global::System.Windows.Forms.TextBox();
			this.label22 = new global::System.Windows.Forms.Label();
			this.label20 = new global::System.Windows.Forms.Label();
			this.button1 = new global::System.Windows.Forms.Button();
			this.textBox14 = new global::System.Windows.Forms.TextBox();
			this.textBox21 = new global::System.Windows.Forms.TextBox();
			this.textBox22 = new global::System.Windows.Forms.TextBox();
			this.textBox23 = new global::System.Windows.Forms.TextBox();
			this.textBox24 = new global::System.Windows.Forms.TextBox();
			this.textBox25 = new global::System.Windows.Forms.TextBox();
			this.textBox26 = new global::System.Windows.Forms.TextBox();
			this.textBox13 = new global::System.Windows.Forms.TextBox();
			this.textBox12 = new global::System.Windows.Forms.TextBox();
			this.textBox11 = new global::System.Windows.Forms.TextBox();
			this.textBox10 = new global::System.Windows.Forms.TextBox();
			this.textBox9 = new global::System.Windows.Forms.TextBox();
			this.textBox8 = new global::System.Windows.Forms.TextBox();
			this.textBox7 = new global::System.Windows.Forms.TextBox();
			this.textBox6 = new global::System.Windows.Forms.TextBox();
			this.textBox5 = new global::System.Windows.Forms.TextBox();
			this.textBox4 = new global::System.Windows.Forms.TextBox();
			this.textBox3 = new global::System.Windows.Forms.TextBox();
			this.textBox2 = new global::System.Windows.Forms.TextBox();
			this.textBox1 = new global::System.Windows.Forms.TextBox();
			this.label25 = new global::System.Windows.Forms.Label();
			this.label19 = new global::System.Windows.Forms.Label();
			this.label18 = new global::System.Windows.Forms.Label();
			this.label17 = new global::System.Windows.Forms.Label();
			this.label16 = new global::System.Windows.Forms.Label();
			this.label15 = new global::System.Windows.Forms.Label();
			this.label14 = new global::System.Windows.Forms.Label();
			this.label13 = new global::System.Windows.Forms.Label();
			this.label12 = new global::System.Windows.Forms.Label();
			this.label11 = new global::System.Windows.Forms.Label();
			this.label10 = new global::System.Windows.Forms.Label();
			this.label9 = new global::System.Windows.Forms.Label();
			this.label8 = new global::System.Windows.Forms.Label();
			this.label7 = new global::System.Windows.Forms.Label();
			this.label6 = new global::System.Windows.Forms.Label();
			this.label5 = new global::System.Windows.Forms.Label();
			this.label4 = new global::System.Windows.Forms.Label();
			this.label3 = new global::System.Windows.Forms.Label();
			this.label2 = new global::System.Windows.Forms.Label();
			this.label1 = new global::System.Windows.Forms.Label();
			this.label27 = new global::System.Windows.Forms.Label();
			this.label28 = new global::System.Windows.Forms.Label();
			this.textBox15 = new global::System.Windows.Forms.TextBox();
			this.radioButton1 = new global::System.Windows.Forms.RadioButton();
			this.radioButton2 = new global::System.Windows.Forms.RadioButton();
			this.button2 = new global::System.Windows.Forms.Button();
			this.groupBox3 = new global::System.Windows.Forms.GroupBox();
			this.comboBox1 = new global::System.Windows.Forms.ComboBox();
			this.label21 = new global::System.Windows.Forms.Label();
			this.menuStrip1.SuspendLayout();
			this.groupBox1.SuspendLayout();
			this.groupBox2.SuspendLayout();
			this.groupBox3.SuspendLayout();
			base.SuspendLayout();
			this.menuStrip1.ImageScalingSize = new global::System.Drawing.Size(20, 20);
			this.menuStrip1.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[] { this.文件ToolStripMenuItem, this.功能ToolStripMenuItem });
			this.menuStrip1.Location = new global::System.Drawing.Point(0, 0);
			this.menuStrip1.Name = "menuStrip1";
			this.menuStrip1.Size = new global::System.Drawing.Size(1065, 28);
			this.menuStrip1.TabIndex = 0;
			this.menuStrip1.Text = "menuStrip1";
			this.文件ToolStripMenuItem.DropDownItems.AddRange(new global::System.Windows.Forms.ToolStripItem[] { this.打开YBIToolStripMenuItem, this.SaveYBIToolStripMenuItem });
			this.文件ToolStripMenuItem.Name = "文件ToolStripMenuItem";
			this.文件ToolStripMenuItem.Size = new global::System.Drawing.Size(46, 24);
			this.文件ToolStripMenuItem.Text = "File";
			this.打开YBIToolStripMenuItem.Name = "打开YBIToolStripMenuItem";
			this.打开YBIToolStripMenuItem.Size = new global::System.Drawing.Size(169, 26);
			this.打开YBIToolStripMenuItem.Text = "打开YBi.cfg";
			this.打开YBIToolStripMenuItem.Click += new global::System.EventHandler(this.打开YBIToolStripMenuItem_Click);
			this.SaveYBIToolStripMenuItem.Name = "SaveYBIToolStripMenuItem";
			this.SaveYBIToolStripMenuItem.Size = new global::System.Drawing.Size(169, 26);
			this.SaveYBIToolStripMenuItem.Text = "SaveYBi.cfg";
			this.SaveYBIToolStripMenuItem.Click += new global::System.EventHandler(this.SaveYBIToolStripMenuItem_Click);
			this.功能ToolStripMenuItem.DropDownItems.AddRange(new global::System.Windows.Forms.ToolStripItem[] { this.VatPham入库ToolStripMenuItem });
			this.功能ToolStripMenuItem.Name = "功能ToolStripMenuItem";
			this.功能ToolStripMenuItem.Size = new global::System.Drawing.Size(79, 24);
			this.功能ToolStripMenuItem.Text = "Function";
			this.VatPham入库ToolStripMenuItem.Name = "VatPham入库ToolStripMenuItem";
			this.VatPham入库ToolStripMenuItem.Size = new global::System.Drawing.Size(224, 26);
			this.VatPham入库ToolStripMenuItem.Text = "Item storage";
			this.VatPham入库ToolStripMenuItem.Click += new global::System.EventHandler(this.VatPham入库ToolStripMenuItem_Click);
			this.listBox1.FormattingEnabled = true;
			this.listBox1.ItemHeight = 16;
			this.listBox1.Location = new global::System.Drawing.Point(23, 34);
			this.listBox1.Margin = new global::System.Windows.Forms.Padding(4, 4, 4, 4);
			this.listBox1.Name = "listBox1";
			this.listBox1.Size = new global::System.Drawing.Size(255, 468);
			this.listBox1.TabIndex = 1;
			this.listBox1.SelectedValueChanged += new global::System.EventHandler(this.listBox1_SelectedValueChanged);
			this.groupBox1.Controls.Add(this.listBox1);
			this.groupBox1.Location = new global::System.Drawing.Point(16, 129);
			this.groupBox1.Margin = new global::System.Windows.Forms.Padding(4, 4, 4, 4);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Padding = new global::System.Windows.Forms.Padding(4, 4, 4, 4);
			this.groupBox1.Size = new global::System.Drawing.Size(300, 532);
			this.groupBox1.TabIndex = 2;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "VatPham list";
			this.groupBox2.Controls.Add(this.textBox16);
			this.groupBox2.Controls.Add(this.label22);
			this.groupBox2.Controls.Add(this.label20);
			this.groupBox2.Controls.Add(this.button1);
			this.groupBox2.Controls.Add(this.textBox14);
			this.groupBox2.Controls.Add(this.textBox21);
			this.groupBox2.Controls.Add(this.textBox22);
			this.groupBox2.Controls.Add(this.textBox23);
			this.groupBox2.Controls.Add(this.textBox24);
			this.groupBox2.Controls.Add(this.textBox25);
			this.groupBox2.Controls.Add(this.textBox26);
			this.groupBox2.Controls.Add(this.textBox13);
			this.groupBox2.Controls.Add(this.textBox12);
			this.groupBox2.Controls.Add(this.textBox11);
			this.groupBox2.Controls.Add(this.textBox10);
			this.groupBox2.Controls.Add(this.textBox9);
			this.groupBox2.Controls.Add(this.textBox8);
			this.groupBox2.Controls.Add(this.textBox7);
			this.groupBox2.Controls.Add(this.textBox6);
			this.groupBox2.Controls.Add(this.textBox5);
			this.groupBox2.Controls.Add(this.textBox4);
			this.groupBox2.Controls.Add(this.textBox3);
			this.groupBox2.Controls.Add(this.textBox2);
			this.groupBox2.Controls.Add(this.textBox1);
			this.groupBox2.Controls.Add(this.label25);
			this.groupBox2.Controls.Add(this.label19);
			this.groupBox2.Controls.Add(this.label18);
			this.groupBox2.Controls.Add(this.label17);
			this.groupBox2.Controls.Add(this.label16);
			this.groupBox2.Controls.Add(this.label15);
			this.groupBox2.Controls.Add(this.label14);
			this.groupBox2.Controls.Add(this.label13);
			this.groupBox2.Controls.Add(this.label12);
			this.groupBox2.Controls.Add(this.label11);
			this.groupBox2.Controls.Add(this.label10);
			this.groupBox2.Controls.Add(this.label9);
			this.groupBox2.Controls.Add(this.label8);
			this.groupBox2.Controls.Add(this.label7);
			this.groupBox2.Controls.Add(this.label6);
			this.groupBox2.Controls.Add(this.label5);
			this.groupBox2.Controls.Add(this.label4);
			this.groupBox2.Controls.Add(this.label3);
			this.groupBox2.Controls.Add(this.label2);
			this.groupBox2.Controls.Add(this.label1);
			this.groupBox2.Location = new global::System.Drawing.Point(353, 129);
			this.groupBox2.Margin = new global::System.Windows.Forms.Padding(4, 4, 4, 4);
			this.groupBox2.Name = "groupBox2";
			this.groupBox2.Padding = new global::System.Windows.Forms.Padding(4, 4, 4, 4);
			this.groupBox2.Size = new global::System.Drawing.Size(691, 532);
			this.groupBox2.TabIndex = 3;
			this.groupBox2.TabStop = false;
			this.groupBox2.Text = "VatPham_ThuocTinh";
			this.textBox16.Location = new global::System.Drawing.Point(475, 258);
			this.textBox16.Margin = new global::System.Windows.Forms.Padding(4, 4, 4, 4);
			this.textBox16.Name = "textBox16";
			this.textBox16.Size = new global::System.Drawing.Size(180, 22);
			this.textBox16.TabIndex = 55;
			this.label22.AutoSize = true;
			this.label22.Location = new global::System.Drawing.Point(365, 262);
			this.label22.Margin = new global::System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label22.Name = "label22";
			this.label22.Size = new global::System.Drawing.Size(54, 17);
			this.label22.TabIndex = 54;
			this.label22.Text = "持久力:";
			this.label20.AutoSize = true;
			this.label20.Location = new global::System.Drawing.Point(365, 358);
			this.label20.Margin = new global::System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label20.Name = "label20";
			this.label20.Size = new global::System.Drawing.Size(150, 17);
			this.label20.TabIndex = 53;
			this.label20.Text = "Note: within 120 words";
			this.button1.Location = new global::System.Drawing.Point(556, 490);
			this.button1.Margin = new global::System.Windows.Forms.Padding(4, 4, 4, 4);
			this.button1.Name = "button1";
			this.button1.Size = new global::System.Drawing.Size(100, 31);
			this.button1.TabIndex = 52;
			this.button1.Text = "Revise";
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new global::System.EventHandler(this.button1_Click);
			this.textBox14.Location = new global::System.Drawing.Point(475, 384);
			this.textBox14.Margin = new global::System.Windows.Forms.Padding(4, 4, 4, 4);
			this.textBox14.Multiline = true;
			this.textBox14.Name = "textBox14";
			this.textBox14.Size = new global::System.Drawing.Size(180, 94);
			this.textBox14.TabIndex = 51;
			this.textBox14.TextChanged += new global::System.EventHandler(this.textBox14_TextChanged);
			this.textBox21.Location = new global::System.Drawing.Point(475, 218);
			this.textBox21.Margin = new global::System.Windows.Forms.Padding(4, 4, 4, 4);
			this.textBox21.Name = "textBox21";
			this.textBox21.Size = new global::System.Drawing.Size(180, 22);
			this.textBox21.TabIndex = 44;
			this.textBox22.Location = new global::System.Drawing.Point(475, 180);
			this.textBox22.Margin = new global::System.Windows.Forms.Padding(4, 4, 4, 4);
			this.textBox22.Name = "textBox22";
			this.textBox22.Size = new global::System.Drawing.Size(180, 22);
			this.textBox22.TabIndex = 43;
			this.textBox23.Location = new global::System.Drawing.Point(475, 143);
			this.textBox23.Margin = new global::System.Windows.Forms.Padding(4, 4, 4, 4);
			this.textBox23.Name = "textBox23";
			this.textBox23.Size = new global::System.Drawing.Size(180, 22);
			this.textBox23.TabIndex = 42;
			this.textBox24.Location = new global::System.Drawing.Point(475, 106);
			this.textBox24.Margin = new global::System.Windows.Forms.Padding(4, 4, 4, 4);
			this.textBox24.Name = "textBox24";
			this.textBox24.Size = new global::System.Drawing.Size(180, 22);
			this.textBox24.TabIndex = 41;
			this.textBox25.Location = new global::System.Drawing.Point(475, 68);
			this.textBox25.Margin = new global::System.Windows.Forms.Padding(4, 4, 4, 4);
			this.textBox25.Name = "textBox25";
			this.textBox25.Size = new global::System.Drawing.Size(180, 22);
			this.textBox25.TabIndex = 40;
			this.textBox26.Location = new global::System.Drawing.Point(475, 31);
			this.textBox26.Margin = new global::System.Windows.Forms.Padding(4, 4, 4, 4);
			this.textBox26.Name = "textBox26";
			this.textBox26.Size = new global::System.Drawing.Size(180, 22);
			this.textBox26.TabIndex = 39;
			this.textBox13.Location = new global::System.Drawing.Point(144, 467);
			this.textBox13.Margin = new global::System.Windows.Forms.Padding(4, 4, 4, 4);
			this.textBox13.Name = "textBox13";
			this.textBox13.Size = new global::System.Drawing.Size(180, 22);
			this.textBox13.TabIndex = 38;
			this.textBox12.Location = new global::System.Drawing.Point(144, 431);
			this.textBox12.Margin = new global::System.Windows.Forms.Padding(4, 4, 4, 4);
			this.textBox12.Name = "textBox12";
			this.textBox12.Size = new global::System.Drawing.Size(180, 22);
			this.textBox12.TabIndex = 37;
			this.textBox11.Location = new global::System.Drawing.Point(144, 394);
			this.textBox11.Margin = new global::System.Windows.Forms.Padding(4, 4, 4, 4);
			this.textBox11.Name = "textBox11";
			this.textBox11.Size = new global::System.Drawing.Size(180, 22);
			this.textBox11.TabIndex = 36;
			this.textBox10.Location = new global::System.Drawing.Point(144, 358);
			this.textBox10.Margin = new global::System.Windows.Forms.Padding(4, 4, 4, 4);
			this.textBox10.Name = "textBox10";
			this.textBox10.Size = new global::System.Drawing.Size(180, 22);
			this.textBox10.TabIndex = 35;
			this.textBox9.Location = new global::System.Drawing.Point(144, 322);
			this.textBox9.Margin = new global::System.Windows.Forms.Padding(4, 4, 4, 4);
			this.textBox9.Name = "textBox9";
			this.textBox9.Size = new global::System.Drawing.Size(180, 22);
			this.textBox9.TabIndex = 34;
			this.textBox8.Location = new global::System.Drawing.Point(144, 287);
			this.textBox8.Margin = new global::System.Windows.Forms.Padding(4, 4, 4, 4);
			this.textBox8.Name = "textBox8";
			this.textBox8.Size = new global::System.Drawing.Size(180, 22);
			this.textBox8.TabIndex = 33;
			this.textBox7.Location = new global::System.Drawing.Point(144, 250);
			this.textBox7.Margin = new global::System.Windows.Forms.Padding(4, 4, 4, 4);
			this.textBox7.Name = "textBox7";
			this.textBox7.Size = new global::System.Drawing.Size(180, 22);
			this.textBox7.TabIndex = 32;
			this.textBox6.Location = new global::System.Drawing.Point(144, 214);
			this.textBox6.Margin = new global::System.Windows.Forms.Padding(4, 4, 4, 4);
			this.textBox6.Name = "textBox6";
			this.textBox6.Size = new global::System.Drawing.Size(180, 22);
			this.textBox6.TabIndex = 31;
			this.textBox5.Location = new global::System.Drawing.Point(144, 179);
			this.textBox5.Margin = new global::System.Windows.Forms.Padding(4, 4, 4, 4);
			this.textBox5.Name = "textBox5";
			this.textBox5.Size = new global::System.Drawing.Size(180, 22);
			this.textBox5.TabIndex = 30;
			this.textBox4.Location = new global::System.Drawing.Point(144, 143);
			this.textBox4.Margin = new global::System.Windows.Forms.Padding(4, 4, 4, 4);
			this.textBox4.Name = "textBox4";
			this.textBox4.Size = new global::System.Drawing.Size(180, 22);
			this.textBox4.TabIndex = 29;
			this.textBox3.Location = new global::System.Drawing.Point(144, 106);
			this.textBox3.Margin = new global::System.Windows.Forms.Padding(4, 4, 4, 4);
			this.textBox3.Name = "textBox3";
			this.textBox3.Size = new global::System.Drawing.Size(180, 22);
			this.textBox3.TabIndex = 28;
			this.textBox2.Location = new global::System.Drawing.Point(144, 70);
			this.textBox2.Margin = new global::System.Windows.Forms.Padding(4, 4, 4, 4);
			this.textBox2.Name = "textBox2";
			this.textBox2.Size = new global::System.Drawing.Size(180, 22);
			this.textBox2.TabIndex = 27;
			this.textBox1.Enabled = false;
			this.textBox1.Location = new global::System.Drawing.Point(144, 34);
			this.textBox1.Margin = new global::System.Windows.Forms.Padding(4, 4, 4, 4);
			this.textBox1.Name = "textBox1";
			this.textBox1.Size = new global::System.Drawing.Size(180, 22);
			this.textBox1.TabIndex = 26;
			this.label25.AutoSize = true;
			this.label25.Location = new global::System.Drawing.Point(376, 394);
			this.label25.Margin = new global::System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label25.Name = "label25";
			this.label25.Size = new global::System.Drawing.Size(74, 17);
			this.label25.TabIndex = 24;
			this.label25.Text = "FLD_DES:";
			this.label19.AutoSize = true;
			this.label19.Location = new global::System.Drawing.Point(365, 214);
			this.label19.Margin = new global::System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label19.Name = "label19";
			this.label19.Size = new global::System.Drawing.Size(82, 17);
			this.label19.TabIndex = 18;
			this.label19.Text = "FLD_TYPE:";
			this.label18.AutoSize = true;
			this.label18.Location = new global::System.Drawing.Point(16, 74);
			this.label18.Margin = new global::System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label18.Name = "label18";
			this.label18.Size = new global::System.Drawing.Size(126, 17);
			this.label18.TabIndex = 17;
			this.label18.Text = "FLD_QUESTITEM:";
			this.label17.AutoSize = true;
			this.label17.Location = new global::System.Drawing.Point(365, 70);
			this.label17.Margin = new global::System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label17.Name = "label17";
			this.label17.Size = new global::System.Drawing.Size(85, 17);
			this.label17.TabIndex = 16;
			this.label17.Text = "FLD_WXJD:";
			this.label16.AutoSize = true;
			this.label16.Location = new global::System.Drawing.Point(365, 34);
			this.label16.Margin = new global::System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label16.Name = "label16";
			this.label16.Size = new global::System.Drawing.Size(68, 17);
			this.label16.TabIndex = 15;
			this.label16.Text = "FLD_WX:";
			this.label15.AutoSize = true;
			this.label15.Location = new global::System.Drawing.Point(365, 106);
			this.label15.Margin = new global::System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label15.Name = "label15";
			this.label15.Size = new global::System.Drawing.Size(63, 17);
			this.label15.TabIndex = 14;
			this.label15.Text = "FLD_EL:";
			this.label14.AutoSize = true;
			this.label14.Location = new global::System.Drawing.Point(365, 143);
			this.label14.Margin = new global::System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label14.Name = "label14";
			this.label14.Size = new global::System.Drawing.Size(96, 17);
			this.label14.TabIndex = 13;
			this.label14.Text = "FLD_MONEY:";
			this.label13.AutoSize = true;
			this.label13.Location = new global::System.Drawing.Point(16, 147);
			this.label13.Margin = new global::System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label13.Name = "label13";
			this.label13.Size = new global::System.Drawing.Size(63, 17);
			this.label13.TabIndex = 12;
			this.label13.Text = "FLD_NJ:";
			this.label12.AutoSize = true;
			this.label12.Location = new global::System.Drawing.Point(16, 290);
			this.label12.Margin = new global::System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label12.Name = "label12";
			this.label12.Size = new global::System.Drawing.Size(64, 17);
			this.label12.TabIndex = 11;
			this.label12.Text = "FLD_DF:";
			this.label11.AutoSize = true;
			this.label11.Location = new global::System.Drawing.Point(16, 362);
			this.label11.Margin = new global::System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label11.Name = "label11";
			this.label11.Size = new global::System.Drawing.Size(72, 17);
			this.label11.TabIndex = 10;
			this.label11.Text = "FLD_AT2:";
			this.label10.AutoSize = true;
			this.label10.Location = new global::System.Drawing.Point(16, 326);
			this.label10.Margin = new global::System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label10.Name = "label10";
			this.label10.Size = new global::System.Drawing.Size(72, 17);
			this.label10.TabIndex = 9;
			this.label10.Text = "FLD_AT1:";
			this.label9.AutoSize = true;
			this.label9.Location = new global::System.Drawing.Point(365, 179);
			this.label9.Margin = new global::System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label9.Name = "label9";
			this.label9.Size = new global::System.Drawing.Size(101, 17);
			this.label9.TabIndex = 8;
			this.label9.Text = "FLD_WEIGHT:";
			this.label8.AutoSize = true;
			this.label8.Location = new global::System.Drawing.Point(16, 218);
			this.label8.Margin = new global::System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label8.Name = "label8";
			this.label8.Size = new global::System.Drawing.Size(104, 17);
			this.label8.TabIndex = 7;
			this.label8.Text = "FLD_RESIDE2:";
			this.label7.AutoSize = true;
			this.label7.Location = new global::System.Drawing.Point(16, 255);
			this.label7.Margin = new global::System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(73, 17);
			this.label7.TabIndex = 6;
			this.label7.Text = "FLD_SEX:";
			this.label6.AutoSize = true;
			this.label6.Location = new global::System.Drawing.Point(16, 435);
			this.label6.Margin = new global::System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(124, 17);
			this.label6.TabIndex = 5;
			this.label6.Text = "FLD_JOB_LEVEL:";
			this.label5.AutoSize = true;
			this.label5.Location = new global::System.Drawing.Point(16, 399);
			this.label5.Margin = new global::System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(89, 17);
			this.label5.TabIndex = 4;
			this.label5.Text = "FLD_LEVEL:";
			this.label4.AutoSize = true;
			this.label4.Location = new global::System.Drawing.Point(16, 182);
			this.label4.Margin = new global::System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(104, 17);
			this.label4.TabIndex = 3;
			this.label4.Text = "FLD_RESIDE1:";
			this.label3.AutoSize = true;
			this.label3.Location = new global::System.Drawing.Point(16, 470);
			this.label3.Margin = new global::System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(64, 17);
			this.label3.TabIndex = 2;
			this.label3.Text = "FLD_ZX:";
			this.label2.AutoSize = true;
			this.label2.Location = new global::System.Drawing.Point(16, 111);
			this.label2.Margin = new global::System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(85, 17);
			this.label2.TabIndex = 1;
			this.label2.Text = "FLD_NAME:";
			this.label1.AutoSize = true;
			this.label1.Location = new global::System.Drawing.Point(16, 38);
			this.label1.Margin = new global::System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(68, 17);
			this.label1.TabIndex = 0;
			this.label1.Text = "FLD_PID:";
			this.label27.AutoSize = true;
			this.label27.Location = new global::System.Drawing.Point(36, 670);
			this.label27.Margin = new global::System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label27.Name = "label27";
			this.label27.Size = new global::System.Drawing.Size(119, 17);
			this.label27.TabIndex = 4;
			this.label27.Text = "TongSoVatPham:";
			this.label28.AutoSize = true;
			this.label28.Location = new global::System.Drawing.Point(123, 670);
			this.label28.Margin = new global::System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label28.Name = "label28";
			this.label28.Size = new global::System.Drawing.Size(54, 17);
			this.label28.TabIndex = 5;
			this.label28.Text = "label28";
			this.textBox15.Location = new global::System.Drawing.Point(356, 22);
			this.textBox15.Margin = new global::System.Windows.Forms.Padding(4, 4, 4, 4);
			this.textBox15.Name = "textBox15";
			this.textBox15.Size = new global::System.Drawing.Size(175, 22);
			this.textBox15.TabIndex = 6;
			this.radioButton1.AutoSize = true;
			this.radioButton1.Location = new global::System.Drawing.Point(560, 23);
			this.radioButton1.Margin = new global::System.Windows.Forms.Padding(4, 4, 4, 4);
			this.radioButton1.Name = "radioButton1";
			this.radioButton1.Size = new global::System.Drawing.Size(51, 21);
			this.radioButton1.TabIndex = 7;
			this.radioButton1.TabStop = true;
			this.radioButton1.Text = "PID";
			this.radioButton1.UseVisualStyleBackColor = true;
			this.radioButton2.AutoSize = true;
			this.radioButton2.Location = new global::System.Drawing.Point(623, 23);
			this.radioButton2.Margin = new global::System.Windows.Forms.Padding(4, 4, 4, 4);
			this.radioButton2.Name = "radioButton2";
			this.radioButton2.Size = new global::System.Drawing.Size(111, 21);
			this.radioButton2.TabIndex = 8;
			this.radioButton2.TabStop = true;
			this.radioButton2.Text = "VatPhamTen";
			this.radioButton2.UseVisualStyleBackColor = true;
			this.button2.Location = new global::System.Drawing.Point(745, 20);
			this.button2.Margin = new global::System.Windows.Forms.Padding(4, 4, 4, 4);
			this.button2.Name = "button2";
			this.button2.Size = new global::System.Drawing.Size(89, 31);
			this.button2.TabIndex = 9;
			this.button2.Text = "OK";
			this.button2.UseVisualStyleBackColor = true;
			this.button2.Click += new global::System.EventHandler(this.button2_Click);
			this.groupBox3.Controls.Add(this.comboBox1);
			this.groupBox3.Controls.Add(this.label21);
			this.groupBox3.Controls.Add(this.button2);
			this.groupBox3.Controls.Add(this.textBox15);
			this.groupBox3.Controls.Add(this.radioButton2);
			this.groupBox3.Controls.Add(this.radioButton1);
			this.groupBox3.Location = new global::System.Drawing.Point(16, 45);
			this.groupBox3.Margin = new global::System.Windows.Forms.Padding(4, 4, 4, 4);
			this.groupBox3.Name = "groupBox3";
			this.groupBox3.Padding = new global::System.Windows.Forms.Padding(4, 4, 4, 4);
			this.groupBox3.Size = new global::System.Drawing.Size(1028, 64);
			this.groupBox3.TabIndex = 10;
			this.groupBox3.TabStop = false;
			this.groupBox3.Text = "Find";
			this.comboBox1.FormattingEnabled = true;
			this.comboBox1.Items.AddRange(new object[]
			{
				"全部", "YPhuc", "HoThu", "VuKhi", "靴子", "NoiGiap", "项链", "耳环", "Ring", "披风",
				"SpiritBeast", "石头", "盒子", "符文", "NhiemVu_VatPham", "百宝", "其他"
			});
			this.comboBox1.Location = new global::System.Drawing.Point(117, 20);
			this.comboBox1.Margin = new global::System.Windows.Forms.Padding(4, 4, 4, 4);
			this.comboBox1.Name = "comboBox1";
			this.comboBox1.Size = new global::System.Drawing.Size(160, 24);
			this.comboBox1.TabIndex = 11;
			this.comboBox1.SelectedValueChanged += new global::System.EventHandler(this.comboBox1_SelectedValueChanged);
			this.label21.AutoSize = true;
			this.label21.Location = new global::System.Drawing.Point(20, 26);
			this.label21.Margin = new global::System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label21.Name = "label21";
			this.label21.Size = new global::System.Drawing.Size(51, 17);
			this.label21.TabIndex = 10;
			this.label21.Text = "ItemID:";
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(8f, 16f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(1065, 698);
			base.Controls.Add(this.groupBox3);
			base.Controls.Add(this.label28);
			base.Controls.Add(this.label27);
			base.Controls.Add(this.groupBox2);
			base.Controls.Add(this.groupBox1);
			base.Controls.Add(this.menuStrip1);
			base.MainMenuStrip = this.menuStrip1;
			base.Margin = new global::System.Windows.Forms.Padding(4, 4, 4, 4);
			base.Name = "YbiForm";
			this.Text = "YBI编辑器";
			base.FormClosing += new global::System.Windows.Forms.FormClosingEventHandler(this.YbiForm_FormClosing);
			base.Load += new global::System.EventHandler(this.YbiForm_Load);
			this.menuStrip1.ResumeLayout(false);
			this.menuStrip1.PerformLayout();
			this.groupBox1.ResumeLayout(false);
			this.groupBox2.ResumeLayout(false);
			this.groupBox2.PerformLayout();
			this.groupBox3.ResumeLayout(false);
			this.groupBox3.PerformLayout();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000096 RID: 150
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000097 RID: 151
		private global::System.Windows.Forms.MenuStrip menuStrip1;

		// Token: 0x04000098 RID: 152
		private global::System.Windows.Forms.ToolStripMenuItem 文件ToolStripMenuItem;

		// Token: 0x04000099 RID: 153
		private global::System.Windows.Forms.ToolStripMenuItem 打开YBIToolStripMenuItem;

		// Token: 0x0400009A RID: 154
		private global::System.Windows.Forms.ToolStripMenuItem SaveYBIToolStripMenuItem;

		// Token: 0x0400009B RID: 155
		private global::System.Windows.Forms.ListBox listBox1;

		// Token: 0x0400009C RID: 156
		private global::System.Windows.Forms.GroupBox groupBox1;

		// Token: 0x0400009D RID: 157
		private global::System.Windows.Forms.GroupBox groupBox2;

		// Token: 0x0400009E RID: 158
		private global::System.Windows.Forms.Label label1;

		// Token: 0x0400009F RID: 159
		private global::System.Windows.Forms.Label label11;

		// Token: 0x040000A0 RID: 160
		private global::System.Windows.Forms.Label label10;

		// Token: 0x040000A1 RID: 161
		private global::System.Windows.Forms.Label label9;

		// Token: 0x040000A2 RID: 162
		private global::System.Windows.Forms.Label label8;

		// Token: 0x040000A3 RID: 163
		private global::System.Windows.Forms.Label label7;

		// Token: 0x040000A4 RID: 164
		private global::System.Windows.Forms.Label label6;

		// Token: 0x040000A5 RID: 165
		private global::System.Windows.Forms.Label label5;

		// Token: 0x040000A6 RID: 166
		private global::System.Windows.Forms.Label label4;

		// Token: 0x040000A7 RID: 167
		private global::System.Windows.Forms.Label label3;

		// Token: 0x040000A8 RID: 168
		private global::System.Windows.Forms.Label label2;

		// Token: 0x040000A9 RID: 169
		private global::System.Windows.Forms.Label label19;

		// Token: 0x040000AA RID: 170
		private global::System.Windows.Forms.Label label18;

		// Token: 0x040000AB RID: 171
		private global::System.Windows.Forms.Label label17;

		// Token: 0x040000AC RID: 172
		private global::System.Windows.Forms.Label label16;

		// Token: 0x040000AD RID: 173
		private global::System.Windows.Forms.Label label15;

		// Token: 0x040000AE RID: 174
		private global::System.Windows.Forms.Label label14;

		// Token: 0x040000AF RID: 175
		private global::System.Windows.Forms.Label label13;

		// Token: 0x040000B0 RID: 176
		private global::System.Windows.Forms.Label label12;

		// Token: 0x040000B1 RID: 177
		private global::System.Windows.Forms.Label label25;

		// Token: 0x040000B2 RID: 178
		private global::System.Windows.Forms.TextBox textBox13;

		// Token: 0x040000B3 RID: 179
		private global::System.Windows.Forms.TextBox textBox12;

		// Token: 0x040000B4 RID: 180
		private global::System.Windows.Forms.TextBox textBox11;

		// Token: 0x040000B5 RID: 181
		private global::System.Windows.Forms.TextBox textBox10;

		// Token: 0x040000B6 RID: 182
		private global::System.Windows.Forms.TextBox textBox9;

		// Token: 0x040000B7 RID: 183
		private global::System.Windows.Forms.TextBox textBox8;

		// Token: 0x040000B8 RID: 184
		private global::System.Windows.Forms.TextBox textBox7;

		// Token: 0x040000B9 RID: 185
		private global::System.Windows.Forms.TextBox textBox6;

		// Token: 0x040000BA RID: 186
		private global::System.Windows.Forms.TextBox textBox5;

		// Token: 0x040000BB RID: 187
		private global::System.Windows.Forms.TextBox textBox4;

		// Token: 0x040000BC RID: 188
		private global::System.Windows.Forms.TextBox textBox3;

		// Token: 0x040000BD RID: 189
		private global::System.Windows.Forms.TextBox textBox2;

		// Token: 0x040000BE RID: 190
		private global::System.Windows.Forms.TextBox textBox1;

		// Token: 0x040000BF RID: 191
		private global::System.Windows.Forms.TextBox textBox14;

		// Token: 0x040000C0 RID: 192
		private global::System.Windows.Forms.TextBox textBox21;

		// Token: 0x040000C1 RID: 193
		private global::System.Windows.Forms.TextBox textBox22;

		// Token: 0x040000C2 RID: 194
		private global::System.Windows.Forms.TextBox textBox23;

		// Token: 0x040000C3 RID: 195
		private global::System.Windows.Forms.TextBox textBox24;

		// Token: 0x040000C4 RID: 196
		private global::System.Windows.Forms.TextBox textBox25;

		// Token: 0x040000C5 RID: 197
		private global::System.Windows.Forms.TextBox textBox26;

		// Token: 0x040000C6 RID: 198
		private global::System.Windows.Forms.Label label27;

		// Token: 0x040000C7 RID: 199
		private global::System.Windows.Forms.Label label28;

		// Token: 0x040000C8 RID: 200
		private global::System.Windows.Forms.Button button1;

		// Token: 0x040000C9 RID: 201
		private global::System.Windows.Forms.ToolStripMenuItem 功能ToolStripMenuItem;

		// Token: 0x040000CA RID: 202
		private global::System.Windows.Forms.ToolStripMenuItem VatPham入库ToolStripMenuItem;

		// Token: 0x040000CB RID: 203
		private global::System.Windows.Forms.TextBox textBox15;

		// Token: 0x040000CC RID: 204
		private global::System.Windows.Forms.RadioButton radioButton1;

		// Token: 0x040000CD RID: 205
		private global::System.Windows.Forms.RadioButton radioButton2;

		// Token: 0x040000CE RID: 206
		private global::System.Windows.Forms.Button button2;

		// Token: 0x040000CF RID: 207
		private global::System.Windows.Forms.GroupBox groupBox3;

		// Token: 0x040000D0 RID: 208
		private global::System.Windows.Forms.Label label20;

		// Token: 0x040000D1 RID: 209
		private global::System.Windows.Forms.ComboBox comboBox1;

		// Token: 0x040000D2 RID: 210
		private global::System.Windows.Forms.TextBox textBox16;

		// Token: 0x040000D3 RID: 211
		private global::System.Windows.Forms.Label label22;

		// Token: 0x040000D4 RID: 212
		private global::System.Windows.Forms.Label label21;
	}
}
