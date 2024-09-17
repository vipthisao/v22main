namespace RxjhServer
{
	// Token: 0x0200008F RID: 143
	public partial class NetSet : global::System.Windows.Forms.Form
	{
		// Token: 0x06000898 RID: 2200 RVA: 0x0005748C File Offset: 0x0005568C
		protected override void Dispose(bool disposing)
		{
			bool flag = disposing && this.icontainer_0 != null;
			bool flag2 = flag;
			if (flag2)
			{
				this.icontainer_0.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000899 RID: 2201 RVA: 0x000574C8 File Offset: 0x000556C8
		private void InitializeComponent()
		{
			this.checkBox1 = new global::System.Windows.Forms.CheckBox();
			this.textBox8 = new global::System.Windows.Forms.TextBox();
			this.textBox7 = new global::System.Windows.Forms.TextBox();
			this.textBox6 = new global::System.Windows.Forms.TextBox();
			this.textBox5 = new global::System.Windows.Forms.TextBox();
			this.textBox4 = new global::System.Windows.Forms.TextBox();
			this.textBox3 = new global::System.Windows.Forms.TextBox();
			this.textBox2 = new global::System.Windows.Forms.TextBox();
			this.textBox1 = new global::System.Windows.Forms.TextBox();
			this.label8 = new global::System.Windows.Forms.Label();
			this.label7 = new global::System.Windows.Forms.Label();
			this.label6 = new global::System.Windows.Forms.Label();
			this.label5 = new global::System.Windows.Forms.Label();
			this.label4 = new global::System.Windows.Forms.Label();
			this.label3 = new global::System.Windows.Forms.Label();
			this.label2 = new global::System.Windows.Forms.Label();
			this.label1 = new global::System.Windows.Forms.Label();
			this.groupBox1 = new global::System.Windows.Forms.GroupBox();
			this.radioButton3 = new global::System.Windows.Forms.RadioButton();
			this.radioButton2 = new global::System.Windows.Forms.RadioButton();
			this.radioButton1 = new global::System.Windows.Forms.RadioButton();
			this.button1 = new global::System.Windows.Forms.Button();
			this.textBox9 = new global::System.Windows.Forms.TextBox();
			this.label9 = new global::System.Windows.Forms.Label();
			this.groupBox2 = new global::System.Windows.Forms.GroupBox();
			this.groupBox1.SuspendLayout();
			this.groupBox2.SuspendLayout();
			base.SuspendLayout();
			this.checkBox1.AutoSize = true;
			this.checkBox1.Location = new global::System.Drawing.Point(472, 16);
			this.checkBox1.Name = "checkBox1";
			this.checkBox1.Size = new global::System.Drawing.Size(96, 16);
			this.checkBox1.TabIndex = 37;
			this.checkBox1.Text = "标记静默时间";
			this.checkBox1.UseVisualStyleBackColor = true;
			this.checkBox1.CheckedChanged += new global::System.EventHandler(this.checkBox1_CheckedChanged);
			this.textBox8.Location = new global::System.Drawing.Point(398, 96);
			this.textBox8.Name = "textBox8";
			this.textBox8.Size = new global::System.Drawing.Size(58, 21);
			this.textBox8.TabIndex = 36;
			this.textBox7.Location = new global::System.Drawing.Point(398, 137);
			this.textBox7.Name = "textBox7";
			this.textBox7.Size = new global::System.Drawing.Size(58, 21);
			this.textBox7.TabIndex = 35;
			this.textBox6.Location = new global::System.Drawing.Point(398, 14);
			this.textBox6.Name = "textBox6";
			this.textBox6.Size = new global::System.Drawing.Size(58, 21);
			this.textBox6.TabIndex = 34;
			this.textBox5.Location = new global::System.Drawing.Point(158, 142);
			this.textBox5.Name = "textBox5";
			this.textBox5.Size = new global::System.Drawing.Size(58, 21);
			this.textBox5.TabIndex = 33;
			this.textBox4.Location = new global::System.Drawing.Point(158, 110);
			this.textBox4.Name = "textBox4";
			this.textBox4.Size = new global::System.Drawing.Size(58, 21);
			this.textBox4.TabIndex = 32;
			this.textBox3.Location = new global::System.Drawing.Point(158, 78);
			this.textBox3.Name = "textBox3";
			this.textBox3.Size = new global::System.Drawing.Size(58, 21);
			this.textBox3.TabIndex = 31;
			this.textBox2.Location = new global::System.Drawing.Point(158, 46);
			this.textBox2.Name = "textBox2";
			this.textBox2.Size = new global::System.Drawing.Size(58, 21);
			this.textBox2.TabIndex = 30;
			this.textBox1.Location = new global::System.Drawing.Point(158, 14);
			this.textBox1.Name = "textBox1";
			this.textBox1.Size = new global::System.Drawing.Size(58, 21);
			this.textBox1.TabIndex = 29;
			this.label8.AutoSize = true;
			this.label8.Location = new global::System.Drawing.Point(234, 140);
			this.label8.Name = "label8";
			this.label8.Size = new global::System.Drawing.Size(155, 12);
			this.label8.TabIndex = 28;
			this.label8.Text = "Buff内存块缓存池回收阀值:";
			this.label7.AutoSize = true;
			this.label7.Location = new global::System.Drawing.Point(261, 99);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(131, 12);
			this.label7.TabIndex = 27;
			this.label7.Text = "Buff内存块缓存池大小:";
			this.label6.AutoSize = true;
			this.label6.Location = new global::System.Drawing.Point(282, 17);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(107, 12);
			this.label6.TabIndex = 26;
			this.label6.Text = "Socket缓存池大小:";
			this.label5.AutoSize = true;
			this.label5.Location = new global::System.Drawing.Point(9, 145);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(143, 12);
			this.label5.TabIndex = 25;
			this.label5.Text = "Socket缓存对象锁定时间:";
			this.label4.AutoSize = true;
			this.label4.Location = new global::System.Drawing.Point(33, 113);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(119, 12);
			this.label4.TabIndex = 24;
			this.label4.Text = "Socket等候队列大小:";
			this.label3.AutoSize = true;
			this.label3.Location = new global::System.Drawing.Point(57, 81);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(95, 12);
			this.label3.TabIndex = 23;
			this.label3.Text = "通信数据缓冲区:";
			this.label2.AutoSize = true;
			this.label2.Location = new global::System.Drawing.Point(45, 49);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(107, 12);
			this.label2.TabIndex = 22;
			this.label2.Text = "Accept预投递数量:";
			this.label1.AutoSize = true;
			this.label1.Location = new global::System.Drawing.Point(93, 17);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(59, 12);
			this.label1.TabIndex = 21;
			this.label1.Text = "工作线程:";
			this.groupBox1.Controls.Add(this.radioButton3);
			this.groupBox1.Controls.Add(this.radioButton2);
			this.groupBox1.Controls.Add(this.radioButton1);
			this.groupBox1.Location = new global::System.Drawing.Point(12, 12);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new global::System.Drawing.Size(103, 175);
			this.groupBox1.TabIndex = 20;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "发包策略";
			this.radioButton3.AutoSize = true;
			this.radioButton3.Location = new global::System.Drawing.Point(16, 127);
			this.radioButton3.Name = "radioButton3";
			this.radioButton3.Size = new global::System.Drawing.Size(71, 16);
			this.radioButton3.TabIndex = 2;
			this.radioButton3.TabStop = true;
			this.radioButton3.Text = "直接策略";
			this.radioButton3.UseVisualStyleBackColor = true;
			this.radioButton3.MouseClick += new global::System.Windows.Forms.MouseEventHandler(this.radioButton3_MouseClick);
			this.radioButton2.AutoSize = true;
			this.radioButton2.Location = new global::System.Drawing.Point(16, 85);
			this.radioButton2.Name = "radioButton2";
			this.radioButton2.Size = new global::System.Drawing.Size(71, 16);
			this.radioButton2.TabIndex = 1;
			this.radioButton2.TabStop = true;
			this.radioButton2.Text = "安全策略";
			this.radioButton2.UseVisualStyleBackColor = true;
			this.radioButton2.MouseClick += new global::System.Windows.Forms.MouseEventHandler(this.radioButton2_MouseClick);
			this.radioButton1.AutoSize = true;
			this.radioButton1.Location = new global::System.Drawing.Point(16, 43);
			this.radioButton1.Name = "radioButton1";
			this.radioButton1.Size = new global::System.Drawing.Size(71, 16);
			this.radioButton1.TabIndex = 0;
			this.radioButton1.TabStop = true;
			this.radioButton1.Text = "打包策略";
			this.radioButton1.UseVisualStyleBackColor = true;
			this.radioButton1.MouseClick += new global::System.Windows.Forms.MouseEventHandler(this.radioButton1_MouseClick);
			this.button1.Location = new global::System.Drawing.Point(493, 140);
			this.button1.Name = "button1";
			this.button1.Size = new global::System.Drawing.Size(75, 23);
			this.button1.TabIndex = 38;
			this.button1.Text = "应用";
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new global::System.EventHandler(this.button1_Click);
			this.textBox9.Location = new global::System.Drawing.Point(398, 55);
			this.textBox9.Name = "textBox9";
			this.textBox9.Size = new global::System.Drawing.Size(58, 21);
			this.textBox9.TabIndex = 40;
			this.label9.AutoSize = true;
			this.label9.Location = new global::System.Drawing.Point(225, 58);
			this.label9.Name = "label9";
			this.label9.Size = new global::System.Drawing.Size(167, 12);
			this.label9.TabIndex = 39;
			this.label9.Text = "Socket内存块缓存池回收阀值:";
			this.groupBox2.Controls.Add(this.label1);
			this.groupBox2.Controls.Add(this.button1);
			this.groupBox2.Controls.Add(this.textBox9);
			this.groupBox2.Controls.Add(this.label2);
			this.groupBox2.Controls.Add(this.label9);
			this.groupBox2.Controls.Add(this.label3);
			this.groupBox2.Controls.Add(this.label4);
			this.groupBox2.Controls.Add(this.checkBox1);
			this.groupBox2.Controls.Add(this.label5);
			this.groupBox2.Controls.Add(this.textBox8);
			this.groupBox2.Controls.Add(this.textBox1);
			this.groupBox2.Controls.Add(this.textBox7);
			this.groupBox2.Controls.Add(this.textBox2);
			this.groupBox2.Controls.Add(this.textBox6);
			this.groupBox2.Controls.Add(this.textBox3);
			this.groupBox2.Controls.Add(this.label8);
			this.groupBox2.Controls.Add(this.textBox5);
			this.groupBox2.Controls.Add(this.label7);
			this.groupBox2.Controls.Add(this.textBox4);
			this.groupBox2.Controls.Add(this.label6);
			this.groupBox2.Location = new global::System.Drawing.Point(149, 12);
			this.groupBox2.Name = "groupBox2";
			this.groupBox2.Size = new global::System.Drawing.Size(585, 175);
			this.groupBox2.TabIndex = 41;
			this.groupBox2.TabStop = false;
			this.groupBox2.Text = "其他设置";
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 12f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(749, 212);
			base.Controls.Add(this.groupBox2);
			base.Controls.Add(this.groupBox1);
			base.Name = "NetSet";
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "网络设置";
			base.Load += new global::System.EventHandler(this.NetSet_Load);
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			this.groupBox2.ResumeLayout(false);
			this.groupBox2.PerformLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x040005B4 RID: 1460
		private global::System.ComponentModel.IContainer icontainer_0;

		// Token: 0x040005B5 RID: 1461
		private global::System.Windows.Forms.CheckBox checkBox1;

		// Token: 0x040005B6 RID: 1462
		private global::System.Windows.Forms.TextBox textBox8;

		// Token: 0x040005B7 RID: 1463
		private global::System.Windows.Forms.TextBox textBox7;

		// Token: 0x040005B8 RID: 1464
		private global::System.Windows.Forms.TextBox textBox6;

		// Token: 0x040005B9 RID: 1465
		private global::System.Windows.Forms.TextBox textBox5;

		// Token: 0x040005BA RID: 1466
		private global::System.Windows.Forms.TextBox textBox4;

		// Token: 0x040005BB RID: 1467
		private global::System.Windows.Forms.TextBox textBox3;

		// Token: 0x040005BC RID: 1468
		private global::System.Windows.Forms.TextBox textBox2;

		// Token: 0x040005BD RID: 1469
		private global::System.Windows.Forms.TextBox textBox1;

		// Token: 0x040005BE RID: 1470
		private global::System.Windows.Forms.Label label8;

		// Token: 0x040005BF RID: 1471
		private global::System.Windows.Forms.Label label7;

		// Token: 0x040005C0 RID: 1472
		private global::System.Windows.Forms.Label label6;

		// Token: 0x040005C1 RID: 1473
		private global::System.Windows.Forms.Label label5;

		// Token: 0x040005C2 RID: 1474
		private global::System.Windows.Forms.Label label4;

		// Token: 0x040005C3 RID: 1475
		private global::System.Windows.Forms.Label label3;

		// Token: 0x040005C4 RID: 1476
		private global::System.Windows.Forms.Label label2;

		// Token: 0x040005C5 RID: 1477
		private global::System.Windows.Forms.Label label1;

		// Token: 0x040005C6 RID: 1478
		private global::System.Windows.Forms.GroupBox groupBox1;

		// Token: 0x040005C7 RID: 1479
		private global::System.Windows.Forms.RadioButton radioButton3;

		// Token: 0x040005C8 RID: 1480
		private global::System.Windows.Forms.RadioButton radioButton2;

		// Token: 0x040005C9 RID: 1481
		private global::System.Windows.Forms.RadioButton radioButton1;

		// Token: 0x040005CA RID: 1482
		private global::System.Windows.Forms.Button button1;

		// Token: 0x040005CB RID: 1483
		private global::System.Windows.Forms.TextBox textBox9;

		// Token: 0x040005CC RID: 1484
		private global::System.Windows.Forms.Label label9;

		// Token: 0x040005CD RID: 1485
		private global::System.Windows.Forms.GroupBox groupBox2;
	}
}
