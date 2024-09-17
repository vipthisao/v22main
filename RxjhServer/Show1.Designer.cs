namespace RxjhServer
{
	// Token: 0x020000BA RID: 186
	public partial class Show1 : global::System.Windows.Forms.Form
	{
		// Token: 0x060011A8 RID: 4520 RVA: 0x001AECD0 File Offset: 0x001ACED0
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			this.eval_w_w = new global::System.Windows.Forms.ImageList(this.components);
			this.eval_o_o = new global::System.Windows.Forms.MainMenu(this.components);
			this.TinNhan = new global::System.Windows.Forms.TextBox();
			this.NguoiGui = new global::System.Windows.Forms.TextBox();
			this.button1 = new global::System.Windows.Forms.Button();
			this.comboBox1 = new global::System.Windows.Forms.ComboBox();
			this.KhungNen = new global::RxjhServer.FlickerFreePanel();
			this.label1 = new global::System.Windows.Forms.Label();
			this.label2 = new global::System.Windows.Forms.Label();
			this.label3 = new global::System.Windows.Forms.Label();
			this.NguoiNhan = new global::System.Windows.Forms.TextBox();
			this.checkBox1 = new global::System.Windows.Forms.CheckBox();
			this.al = new global::System.Windows.Forms.Timer(this.components);
			base.SuspendLayout();
			this.eval_w_w.ColorDepth = global::System.Windows.Forms.ColorDepth.Depth8Bit;
			this.eval_w_w.ImageSize = new global::System.Drawing.Size(16, 16);
			this.eval_w_w.TransparentColor = global::System.Drawing.Color.Transparent;
			this.al.Enabled = true;
			this.al.Interval = 1000;
			this.al.Tick += new global::System.EventHandler(this.eval_a6);
			this.TinNhan.Location = new global::System.Drawing.Point(1, 280);
			this.TinNhan.Name = "TinNhan";
			this.TinNhan.Text = ((global::RxjhServer.World.TextTbBaotri != "") ? global::RxjhServer.World.TextTbBaotri : "");
			this.TinNhan.Size = new global::System.Drawing.Size(287, 20);
			this.TinNhan.TabIndex = 0;
			this.TinNhan.KeyPress += new global::System.Windows.Forms.KeyPressEventHandler(this.CheckKeys);
			this.TinNhan.TextChanged += new global::System.EventHandler(this.TinNhan_TextChanged);
			this.NguoiGui.Location = new global::System.Drawing.Point(2, 300);
			this.NguoiGui.Name = "NguoiGui";
			this.NguoiGui.Size = new global::System.Drawing.Size(73, 20);
			this.NguoiGui.TabIndex = 0;
			this.NguoiGui.Text = "x-GM-x";
			this.NguoiGui.KeyPress += new global::System.Windows.Forms.KeyPressEventHandler(this.CheckKeys);
			this.button1.Location = new global::System.Drawing.Point(288, 279);
			this.button1.Name = "button1";
			this.button1.Size = new global::System.Drawing.Size(65, 42);
			this.button1.TabIndex = 1;
			this.button1.Enabled = false;
			this.button1.Text = "Send";
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new global::System.EventHandler(this.button1_Click);
			this.comboBox1.FormattingEnabled = true;
			this.comboBox1.Items.AddRange(new object[]
			{
				"0", "1", "2", "3", "4", "5", "6", "7", "8", "9",
				"10", "11", "12", "13", "14", "15", "16", "17", "18", "19",
				"20", "21", "22", "23", "24", "25", "26", "204"
			});
			this.comboBox1.Location = new global::System.Drawing.Point(224, 299);
			this.comboBox1.Name = "comboBox1";
			this.comboBox1.Size = new global::System.Drawing.Size(47, 21);
			this.comboBox1.TabIndex = 0;
			this.comboBox1.Text = "0";
			this.KhungNen.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this.KhungNen.BackColor = global::System.Drawing.Color.Black;
			this.KhungNen.BorderStyle = global::System.Windows.Forms.BorderStyle.Fixed3D;
			this.KhungNen.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.KhungNen.ForeColor = global::System.Drawing.SystemColors.ControlText;
			this.KhungNen.Location = new global::System.Drawing.Point(0, -13);
			this.KhungNen.Name = "KhungNen";
			this.KhungNen.Size = new global::System.Drawing.Size(365, 292);
			this.KhungNen.TabIndex = 0;
			this.KhungNen.Paint += new global::System.Windows.Forms.PaintEventHandler(this.eval_a);
			this.label1.AutoSize = true;
			this.label1.Location = new global::System.Drawing.Point(196, 302);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(31, 13);
			this.label1.TabIndex = 2;
			this.label1.Text = "Type";
			this.label2.AutoSize = true;
			this.label2.Location = new global::System.Drawing.Point(75, 303);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(35, 13);
			this.label2.TabIndex = 3;
			this.label2.Text = "Name";
			this.label3.AutoSize = true;
			this.label3.Location = new global::System.Drawing.Point(105, 303);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(20, 13);
			this.label3.TabIndex = 4;
			this.label3.Text = "To";
			this.NguoiNhan.Location = new global::System.Drawing.Point(124, 300);
			this.NguoiNhan.Name = "NguoiNhan";
			this.NguoiNhan.Size = new global::System.Drawing.Size(73, 20);
			this.NguoiNhan.TabIndex = 5;
			this.checkBox1.AutoSize = true;
			this.checkBox1.Location = new global::System.Drawing.Point(272, 304);
			this.checkBox1.Name = "checkBox1";
			this.checkBox1.Size = new global::System.Drawing.Size(15, 14);
			this.checkBox1.TabIndex = 6;
			this.checkBox1.UseVisualStyleBackColor = true;
			this.checkBox1.Checked = global::RxjhServer.World.AutoTbBaotri == 1;
			this.checkBox1.CheckedChanged += new global::System.EventHandler(this.checkBox1_CheckedChanged);
			this.AutoScaleBaseSize = new global::System.Drawing.Size(5, 13);
			this.BackColor = global::System.Drawing.SystemColors.ControlLightLight;
			this.BackgroundImageLayout = global::System.Windows.Forms.ImageLayout.Center;
			base.ClientSize = new global::System.Drawing.Size(354, 321);
			base.Controls.Add(this.button1);
			base.Controls.Add(this.comboBox1);
			base.Controls.Add(this.NguoiNhan);
			base.Controls.Add(this.label3);
			base.Controls.Add(this.label2);
			base.Controls.Add(this.label1);
			base.Controls.Add(this.TinNhan);
			base.Controls.Add(this.NguoiGui);
			base.Controls.Add(this.KhungNen);
			base.Controls.Add(this.checkBox1);
			base.MaximizeBox = false;
			base.Menu = this.eval_o_o;
			base.Name = "Show1";
			this.Text = "Chat In Game";
			base.FormClosing += new global::System.Windows.Forms.FormClosingEventHandler(this.eval_a);
			base.Load += new global::System.EventHandler(this.eval_ba);
			base.Layout += new global::System.Windows.Forms.LayoutEventHandler(this.eval_a);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000B19 RID: 2841
		private global::System.Windows.Forms.Timer al;

		// Token: 0x04000B1B RID: 2843
		private global::RxjhServer.FlickerFreePanel KhungNen;

		// Token: 0x04000B1C RID: 2844
		private global::System.Windows.Forms.MainMenu eval_o_o;

		// Token: 0x04000B1D RID: 2845
		private global::System.Windows.Forms.ImageList eval_w_w;

		// Token: 0x04000B20 RID: 2848
		private global::System.ComponentModel.IContainer components;

		// Token: 0x04000B21 RID: 2849
		private global::System.Windows.Forms.TextBox TinNhan;

		// Token: 0x04000B22 RID: 2850
		private global::System.Windows.Forms.TextBox NguoiGui;

		// Token: 0x04000B23 RID: 2851
		private global::System.Windows.Forms.Button button1;

		// Token: 0x04000B24 RID: 2852
		private global::System.Windows.Forms.ComboBox comboBox1;

		// Token: 0x04000B25 RID: 2853
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04000B26 RID: 2854
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04000B27 RID: 2855
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04000B28 RID: 2856
		private global::System.Windows.Forms.TextBox NguoiNhan;

		// Token: 0x04000B29 RID: 2857
		private global::System.Windows.Forms.CheckBox checkBox1;
	}
}
