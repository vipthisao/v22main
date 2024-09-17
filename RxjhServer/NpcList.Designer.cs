namespace RxjhServer
{
	// Token: 0x02000093 RID: 147
	public partial class NpcList : global::System.Windows.Forms.Form
	{
		// Token: 0x06000941 RID: 2369 RVA: 0x00066970 File Offset: 0x00064B70
		protected override void Dispose(bool disposing)
		{
			bool flag = disposing && this.icontainer_0 != null;
			if (flag)
			{
				this.icontainer_0.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000942 RID: 2370 RVA: 0x000669A8 File Offset: 0x00064BA8
		private void InitializeComponent()
		{
			this.comboBox1 = new global::System.Windows.Forms.ComboBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.button1 = new global::System.Windows.Forms.Button();
			this.groupBox1 = new global::System.Windows.Forms.GroupBox();
			this.textBox18 = new global::System.Windows.Forms.TextBox();
			this.label19 = new global::System.Windows.Forms.Label();
			this.textBox17 = new global::System.Windows.Forms.TextBox();
			this.label18 = new global::System.Windows.Forms.Label();
			this.textBox16 = new global::System.Windows.Forms.TextBox();
			this.label17 = new global::System.Windows.Forms.Label();
			this.textBox15 = new global::System.Windows.Forms.TextBox();
			this.label16 = new global::System.Windows.Forms.Label();
			this.textBox14 = new global::System.Windows.Forms.TextBox();
			this.label15 = new global::System.Windows.Forms.Label();
			this.textBox13 = new global::System.Windows.Forms.TextBox();
			this.label14 = new global::System.Windows.Forms.Label();
			this.textBox12 = new global::System.Windows.Forms.TextBox();
			this.label13 = new global::System.Windows.Forms.Label();
			this.textBox11 = new global::System.Windows.Forms.TextBox();
			this.label12 = new global::System.Windows.Forms.Label();
			this.textBox10 = new global::System.Windows.Forms.TextBox();
			this.label11 = new global::System.Windows.Forms.Label();
			this.textBox9 = new global::System.Windows.Forms.TextBox();
			this.label10 = new global::System.Windows.Forms.Label();
			this.textBox8 = new global::System.Windows.Forms.TextBox();
			this.label9 = new global::System.Windows.Forms.Label();
			this.textBox7 = new global::System.Windows.Forms.TextBox();
			this.label8 = new global::System.Windows.Forms.Label();
			this.textBox6 = new global::System.Windows.Forms.TextBox();
			this.label7 = new global::System.Windows.Forms.Label();
			this.textBox5 = new global::System.Windows.Forms.TextBox();
			this.label6 = new global::System.Windows.Forms.Label();
			this.textBox4 = new global::System.Windows.Forms.TextBox();
			this.label5 = new global::System.Windows.Forms.Label();
			this.textBox3 = new global::System.Windows.Forms.TextBox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.textBox2 = new global::System.Windows.Forms.TextBox();
			this.label3 = new global::System.Windows.Forms.Label();
			this.textBox1 = new global::System.Windows.Forms.TextBox();
			this.label2 = new global::System.Windows.Forms.Label();
			this.label20 = new global::System.Windows.Forms.Label();
			this.comboBox2 = new global::System.Windows.Forms.ComboBox();
			this.groupBox1.SuspendLayout();
			base.SuspendLayout();
			this.comboBox1.FormattingEnabled = true;
			this.comboBox1.Location = new global::System.Drawing.Point(172, 11);
			this.comboBox1.Name = "comboBox1";
			this.comboBox1.Size = new global::System.Drawing.Size(114, 20);
			this.comboBox1.TabIndex = 0;
			this.comboBox1.SelectedIndexChanged += new global::System.EventHandler(this.comboBox1_SelectedIndexChanged);
			this.label1.AutoSize = true;
			this.label1.Location = new global::System.Drawing.Point(135, 14);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(35, 12);
			this.label1.TabIndex = 1;
			this.label1.Text = "名称:";
			this.button1.Location = new global::System.Drawing.Point(292, 9);
			this.button1.Name = "button1";
			this.button1.Size = new global::System.Drawing.Size(43, 23);
			this.button1.TabIndex = 2;
			this.button1.Text = "LamMoi";
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new global::System.EventHandler(this.button1_Click);
			this.groupBox1.Controls.Add(this.textBox18);
			this.groupBox1.Controls.Add(this.label19);
			this.groupBox1.Controls.Add(this.textBox17);
			this.groupBox1.Controls.Add(this.label18);
			this.groupBox1.Controls.Add(this.textBox16);
			this.groupBox1.Controls.Add(this.label17);
			this.groupBox1.Controls.Add(this.textBox15);
			this.groupBox1.Controls.Add(this.label16);
			this.groupBox1.Controls.Add(this.textBox14);
			this.groupBox1.Controls.Add(this.label15);
			this.groupBox1.Controls.Add(this.textBox13);
			this.groupBox1.Controls.Add(this.label14);
			this.groupBox1.Controls.Add(this.textBox12);
			this.groupBox1.Controls.Add(this.label13);
			this.groupBox1.Controls.Add(this.textBox11);
			this.groupBox1.Controls.Add(this.label12);
			this.groupBox1.Controls.Add(this.textBox10);
			this.groupBox1.Controls.Add(this.label11);
			this.groupBox1.Controls.Add(this.textBox9);
			this.groupBox1.Controls.Add(this.label10);
			this.groupBox1.Controls.Add(this.textBox8);
			this.groupBox1.Controls.Add(this.label9);
			this.groupBox1.Controls.Add(this.textBox7);
			this.groupBox1.Controls.Add(this.label8);
			this.groupBox1.Controls.Add(this.textBox6);
			this.groupBox1.Controls.Add(this.label7);
			this.groupBox1.Controls.Add(this.textBox5);
			this.groupBox1.Controls.Add(this.label6);
			this.groupBox1.Controls.Add(this.textBox4);
			this.groupBox1.Controls.Add(this.label5);
			this.groupBox1.Controls.Add(this.textBox3);
			this.groupBox1.Controls.Add(this.label4);
			this.groupBox1.Controls.Add(this.textBox2);
			this.groupBox1.Controls.Add(this.label3);
			this.groupBox1.Controls.Add(this.textBox1);
			this.groupBox1.Controls.Add(this.label2);
			this.groupBox1.Location = new global::System.Drawing.Point(7, 40);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new global::System.Drawing.Size(328, 289);
			this.groupBox1.TabIndex = 4;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "详细";
			this.textBox18.Location = new global::System.Drawing.Point(213, 245);
			this.textBox18.Name = "textBox18";
			this.textBox18.Size = new global::System.Drawing.Size(90, 21);
			this.textBox18.TabIndex = 35;
			this.label19.AutoSize = true;
			this.label19.Location = new global::System.Drawing.Point(178, 248);
			this.label19.Name = "label19";
			this.label19.Size = new global::System.Drawing.Size(35, 12);
			this.label19.TabIndex = 34;
			this.label19.Text = "BOSS:";
			this.textBox17.Location = new global::System.Drawing.Point(213, 218);
			this.textBox17.Name = "textBox17";
			this.textBox17.Size = new global::System.Drawing.Size(90, 21);
			this.textBox17.TabIndex = 33;
			this.label18.AutoSize = true;
			this.label18.Location = new global::System.Drawing.Point(178, 221);
			this.label18.Name = "label18";
			this.label18.Size = new global::System.Drawing.Size(35, 12);
			this.label18.TabIndex = 32;
			this.label18.Text = "AUTO:";
			this.textBox16.Location = new global::System.Drawing.Point(213, 191);
			this.textBox16.Name = "textBox16";
			this.textBox16.Size = new global::System.Drawing.Size(90, 21);
			this.textBox16.TabIndex = 31;
			this.label17.AutoSize = true;
			this.label17.Location = new global::System.Drawing.Point(184, 194);
			this.label17.Name = "label17";
			this.label17.Size = new global::System.Drawing.Size(29, 12);
			this.label17.TabIndex = 30;
			this.label17.Text = "EXP:";
			this.textBox15.Location = new global::System.Drawing.Point(213, 164);
			this.textBox15.Name = "textBox15";
			this.textBox15.Size = new global::System.Drawing.Size(90, 21);
			this.textBox15.TabIndex = 29;
			this.label16.AutoSize = true;
			this.label16.Location = new global::System.Drawing.Point(178, 167);
			this.label16.Name = "label16";
			this.label16.Size = new global::System.Drawing.Size(35, 12);
			this.label16.TabIndex = 28;
			this.label16.Text = "TIME:";
			this.textBox14.Location = new global::System.Drawing.Point(213, 137);
			this.textBox14.Name = "textBox14";
			this.textBox14.Size = new global::System.Drawing.Size(90, 21);
			this.textBox14.TabIndex = 27;
			this.label15.AutoSize = true;
			this.label15.Location = new global::System.Drawing.Point(184, 140);
			this.label15.Name = "label15";
			this.label15.Size = new global::System.Drawing.Size(29, 12);
			this.label15.TabIndex = 26;
			this.label15.Text = "NPC:";
			this.textBox13.Location = new global::System.Drawing.Point(213, 110);
			this.textBox13.Name = "textBox13";
			this.textBox13.Size = new global::System.Drawing.Size(90, 21);
			this.textBox13.TabIndex = 25;
			this.label14.AutoSize = true;
			this.label14.Location = new global::System.Drawing.Point(190, 113);
			this.label14.Name = "label14";
			this.label14.Size = new global::System.Drawing.Size(23, 12);
			this.label14.TabIndex = 24;
			this.label14.Text = "DF:";
			this.textBox12.Location = new global::System.Drawing.Point(213, 83);
			this.textBox12.Name = "textBox12";
			this.textBox12.Size = new global::System.Drawing.Size(90, 21);
			this.textBox12.TabIndex = 23;
			this.label13.AutoSize = true;
			this.label13.Location = new global::System.Drawing.Point(190, 86);
			this.label13.Name = "label13";
			this.label13.Size = new global::System.Drawing.Size(23, 12);
			this.label13.TabIndex = 22;
			this.label13.Text = "AT:";
			this.textBox11.Location = new global::System.Drawing.Point(213, 56);
			this.textBox11.Name = "textBox11";
			this.textBox11.Size = new global::System.Drawing.Size(90, 21);
			this.textBox11.TabIndex = 21;
			this.label12.AutoSize = true;
			this.label12.Location = new global::System.Drawing.Point(190, 59);
			this.label12.Name = "label12";
			this.label12.Size = new global::System.Drawing.Size(23, 12);
			this.label12.TabIndex = 20;
			this.label12.Text = "HP:";
			this.textBox10.Location = new global::System.Drawing.Point(213, 29);
			this.textBox10.Name = "textBox10";
			this.textBox10.Size = new global::System.Drawing.Size(90, 21);
			this.textBox10.TabIndex = 19;
			this.label11.AutoSize = true;
			this.label11.Location = new global::System.Drawing.Point(172, 32);
			this.label11.Name = "label11";
			this.label11.Size = new global::System.Drawing.Size(41, 12);
			this.label11.TabIndex = 18;
			this.label11.Text = "LEVEL:";
			this.textBox9.Location = new global::System.Drawing.Point(57, 245);
			this.textBox9.Name = "textBox9";
			this.textBox9.Size = new global::System.Drawing.Size(90, 21);
			this.textBox9.TabIndex = 17;
			this.label10.AutoSize = true;
			this.label10.Location = new global::System.Drawing.Point(22, 248);
			this.label10.Name = "label10";
			this.label10.Size = new global::System.Drawing.Size(29, 12);
			this.label10.TabIndex = 16;
			this.label10.Text = "MID:";
			this.textBox8.Location = new global::System.Drawing.Point(57, 218);
			this.textBox8.Name = "textBox8";
			this.textBox8.Size = new global::System.Drawing.Size(90, 21);
			this.textBox8.TabIndex = 15;
			this.label9.AutoSize = true;
			this.label9.Location = new global::System.Drawing.Point(10, 221);
			this.label9.Name = "label9";
			this.label9.Size = new global::System.Drawing.Size(41, 12);
			this.label9.TabIndex = 14;
			this.label9.Text = "FACE2:";
			this.textBox7.Location = new global::System.Drawing.Point(57, 191);
			this.textBox7.Name = "textBox7";
			this.textBox7.Size = new global::System.Drawing.Size(90, 21);
			this.textBox7.TabIndex = 13;
			this.label8.AutoSize = true;
			this.label8.Location = new global::System.Drawing.Point(10, 194);
			this.label8.Name = "label8";
			this.label8.Size = new global::System.Drawing.Size(41, 12);
			this.label8.TabIndex = 12;
			this.label8.Text = "FACE1:";
			this.textBox6.Location = new global::System.Drawing.Point(57, 164);
			this.textBox6.Name = "textBox6";
			this.textBox6.Size = new global::System.Drawing.Size(90, 21);
			this.textBox6.TabIndex = 11;
			this.label7.AutoSize = true;
			this.label7.Location = new global::System.Drawing.Point(16, 167);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(35, 12);
			this.label7.TabIndex = 10;
			this.label7.Text = "NAME:";
			this.textBox5.Location = new global::System.Drawing.Point(57, 137);
			this.textBox5.Name = "textBox5";
			this.textBox5.Size = new global::System.Drawing.Size(90, 21);
			this.textBox5.TabIndex = 9;
			this.label6.AutoSize = true;
			this.label6.Location = new global::System.Drawing.Point(34, 140);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(17, 12);
			this.label6.TabIndex = 8;
			this.label6.Text = "Y:";
			this.textBox4.Location = new global::System.Drawing.Point(57, 110);
			this.textBox4.Name = "textBox4";
			this.textBox4.Size = new global::System.Drawing.Size(90, 21);
			this.textBox4.TabIndex = 7;
			this.label5.AutoSize = true;
			this.label5.Location = new global::System.Drawing.Point(34, 113);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(17, 12);
			this.label5.TabIndex = 6;
			this.label5.Text = "Z:";
			this.textBox3.Location = new global::System.Drawing.Point(57, 83);
			this.textBox3.Name = "textBox3";
			this.textBox3.Size = new global::System.Drawing.Size(90, 21);
			this.textBox3.TabIndex = 5;
			this.label4.AutoSize = true;
			this.label4.Location = new global::System.Drawing.Point(34, 83);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(17, 12);
			this.label4.TabIndex = 4;
			this.label4.Text = "X:";
			this.textBox2.Location = new global::System.Drawing.Point(57, 56);
			this.textBox2.Name = "textBox2";
			this.textBox2.Size = new global::System.Drawing.Size(90, 21);
			this.textBox2.TabIndex = 3;
			this.label3.AutoSize = true;
			this.label3.Location = new global::System.Drawing.Point(22, 59);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(29, 12);
			this.label3.TabIndex = 2;
			this.label3.Text = "PID:";
			this.textBox1.Location = new global::System.Drawing.Point(57, 29);
			this.textBox1.Name = "textBox1";
			this.textBox1.Size = new global::System.Drawing.Size(90, 21);
			this.textBox1.TabIndex = 1;
			this.label2.AutoSize = true;
			this.label2.Location = new global::System.Drawing.Point(10, 32);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(41, 12);
			this.label2.TabIndex = 0;
			this.label2.Text = "INDEX:";
			this.label20.AutoSize = true;
			this.label20.Location = new global::System.Drawing.Point(5, 14);
			this.label20.Name = "label20";
			this.label20.Size = new global::System.Drawing.Size(35, 12);
			this.label20.TabIndex = 36;
			this.label20.Text = "BanDo:";
			this.comboBox2.FormattingEnabled = true;
			this.comboBox2.Location = new global::System.Drawing.Point(35, 11);
			this.comboBox2.Name = "comboBox2";
			this.comboBox2.Size = new global::System.Drawing.Size(101, 20);
			this.comboBox2.TabIndex = 36;
			this.comboBox2.SelectedIndexChanged += new global::System.EventHandler(this.comboBox2_SelectedIndexChanged);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 12f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(363, 341);
			base.Controls.Add(this.comboBox2);
			base.Controls.Add(this.label20);
			base.Controls.Add(this.groupBox1);
			base.Controls.Add(this.button1);
			base.Controls.Add(this.label1);
			base.Controls.Add(this.comboBox1);
			base.Name = "NpcList";
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "NpcList";
			base.FormClosing += new global::System.Windows.Forms.FormClosingEventHandler(this.NpcList_FormClosing);
			base.Load += new global::System.EventHandler(this.NpcList_Load);
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x0400061D RID: 1565
		private global::System.ComponentModel.IContainer icontainer_0 = null;

		// Token: 0x0400061E RID: 1566
		private global::System.Windows.Forms.ComboBox comboBox1;

		// Token: 0x0400061F RID: 1567
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04000620 RID: 1568
		private global::System.Windows.Forms.Button button1;

		// Token: 0x04000621 RID: 1569
		private global::System.Windows.Forms.GroupBox groupBox1;

		// Token: 0x04000622 RID: 1570
		private global::System.Windows.Forms.TextBox textBox18;

		// Token: 0x04000623 RID: 1571
		private global::System.Windows.Forms.Label label19;

		// Token: 0x04000624 RID: 1572
		private global::System.Windows.Forms.TextBox textBox17;

		// Token: 0x04000625 RID: 1573
		private global::System.Windows.Forms.Label label18;

		// Token: 0x04000626 RID: 1574
		private global::System.Windows.Forms.TextBox textBox16;

		// Token: 0x04000627 RID: 1575
		private global::System.Windows.Forms.Label label17;

		// Token: 0x04000628 RID: 1576
		private global::System.Windows.Forms.TextBox textBox15;

		// Token: 0x04000629 RID: 1577
		private global::System.Windows.Forms.Label label16;

		// Token: 0x0400062A RID: 1578
		private global::System.Windows.Forms.TextBox textBox14;

		// Token: 0x0400062B RID: 1579
		private global::System.Windows.Forms.Label label15;

		// Token: 0x0400062C RID: 1580
		private global::System.Windows.Forms.TextBox textBox13;

		// Token: 0x0400062D RID: 1581
		private global::System.Windows.Forms.Label label14;

		// Token: 0x0400062E RID: 1582
		private global::System.Windows.Forms.TextBox textBox12;

		// Token: 0x0400062F RID: 1583
		private global::System.Windows.Forms.Label label13;

		// Token: 0x04000630 RID: 1584
		private global::System.Windows.Forms.TextBox textBox11;

		// Token: 0x04000631 RID: 1585
		private global::System.Windows.Forms.Label label12;

		// Token: 0x04000632 RID: 1586
		private global::System.Windows.Forms.TextBox textBox10;

		// Token: 0x04000633 RID: 1587
		private global::System.Windows.Forms.Label label11;

		// Token: 0x04000634 RID: 1588
		private global::System.Windows.Forms.TextBox textBox9;

		// Token: 0x04000635 RID: 1589
		private global::System.Windows.Forms.Label label10;

		// Token: 0x04000636 RID: 1590
		private global::System.Windows.Forms.TextBox textBox8;

		// Token: 0x04000637 RID: 1591
		private global::System.Windows.Forms.Label label9;

		// Token: 0x04000638 RID: 1592
		private global::System.Windows.Forms.TextBox textBox7;

		// Token: 0x04000639 RID: 1593
		private global::System.Windows.Forms.Label label8;

		// Token: 0x0400063A RID: 1594
		private global::System.Windows.Forms.TextBox textBox6;

		// Token: 0x0400063B RID: 1595
		private global::System.Windows.Forms.Label label7;

		// Token: 0x0400063C RID: 1596
		private global::System.Windows.Forms.TextBox textBox5;

		// Token: 0x0400063D RID: 1597
		private global::System.Windows.Forms.Label label6;

		// Token: 0x0400063E RID: 1598
		private global::System.Windows.Forms.TextBox textBox4;

		// Token: 0x0400063F RID: 1599
		private global::System.Windows.Forms.Label label5;

		// Token: 0x04000640 RID: 1600
		private global::System.Windows.Forms.TextBox textBox3;

		// Token: 0x04000641 RID: 1601
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04000642 RID: 1602
		private global::System.Windows.Forms.TextBox textBox2;

		// Token: 0x04000643 RID: 1603
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04000644 RID: 1604
		private global::System.Windows.Forms.TextBox textBox1;

		// Token: 0x04000645 RID: 1605
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04000646 RID: 1606
		private global::System.Windows.Forms.Label label20;

		// Token: 0x04000647 RID: 1607
		private global::System.Windows.Forms.ComboBox comboBox2;
	}
}
