namespace RxjhServer
{
	// Token: 0x020000A0 RID: 160
	public partial class QigongControlDetail : global::System.Windows.Forms.Form
	{
		// Token: 0x0600105B RID: 4187 RVA: 0x001A94C8 File Offset: 0x001A76C8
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

		// Token: 0x0600105C RID: 4188 RVA: 0x001A9504 File Offset: 0x001A7704
		private void InitializeComponent()
		{
			this.label27 = new global::System.Windows.Forms.Label();
			this.tboxName = new global::System.Windows.Forms.TextBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.tboxDes = new global::System.Windows.Forms.TextBox();
			this.groupBox1 = new global::System.Windows.Forms.GroupBox();
			this.tboxHieuqua2 = new global::System.Windows.Forms.TextBox();
			this.tboxHieuqua1 = new global::System.Windows.Forms.TextBox();
			this.tboxChiso2 = new global::System.Windows.Forms.TextBox();
			this.tboxBonus2 = new global::System.Windows.Forms.TextBox();
			this.tboxChiso1 = new global::System.Windows.Forms.TextBox();
			this.tboxBonus1 = new global::System.Windows.Forms.TextBox();
			this.label7 = new global::System.Windows.Forms.Label();
			this.label6 = new global::System.Windows.Forms.Label();
			this.label4 = new global::System.Windows.Forms.Label();
			this.label5 = new global::System.Windows.Forms.Label();
			this.label3 = new global::System.Windows.Forms.Label();
			this.label2 = new global::System.Windows.Forms.Label();
			this.tboxChuthich4 = new global::System.Windows.Forms.TextBox();
			this.tboxChuthich3 = new global::System.Windows.Forms.TextBox();
			this.tboxChuthich2 = new global::System.Windows.Forms.TextBox();
			this.tboxChuthich1 = new global::System.Windows.Forms.TextBox();
			this.btnEdit1 = new global::System.Windows.Forms.Button();
			this.groupBox1.SuspendLayout();
			base.SuspendLayout();
			this.label27.AutoSize = true;
			this.label27.Location = new global::System.Drawing.Point(12, 22);
			this.label27.Name = "label27";
			this.label27.Size = new global::System.Drawing.Size(74, 13);
			this.label27.TabIndex = 63;
			this.label27.Text = "Tên Khí Công";
			this.tboxName.Location = new global::System.Drawing.Point(92, 19);
			this.tboxName.Name = "tboxName";
			this.tboxName.Size = new global::System.Drawing.Size(196, 20);
			this.tboxName.TabIndex = 64;
			this.label1.AutoSize = true;
			this.label1.Location = new global::System.Drawing.Point(12, 48);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(61, 13);
			this.label1.TabIndex = 65;
			this.label1.Text = "Công Dụng";
			this.tboxDes.Location = new global::System.Drawing.Point(92, 45);
			this.tboxDes.Multiline = true;
			this.tboxDes.Name = "tboxDes";
			this.tboxDes.Size = new global::System.Drawing.Size(196, 67);
			this.tboxDes.TabIndex = 66;
			this.groupBox1.Controls.Add(this.tboxHieuqua2);
			this.groupBox1.Controls.Add(this.tboxHieuqua1);
			this.groupBox1.Controls.Add(this.tboxChiso2);
			this.groupBox1.Controls.Add(this.tboxBonus2);
			this.groupBox1.Controls.Add(this.tboxChiso1);
			this.groupBox1.Controls.Add(this.tboxBonus1);
			this.groupBox1.Controls.Add(this.label7);
			this.groupBox1.Controls.Add(this.label6);
			this.groupBox1.Controls.Add(this.label4);
			this.groupBox1.Controls.Add(this.label5);
			this.groupBox1.Controls.Add(this.label3);
			this.groupBox1.Controls.Add(this.label2);
			this.groupBox1.Controls.Add(this.tboxChuthich4);
			this.groupBox1.Controls.Add(this.tboxChuthich3);
			this.groupBox1.Controls.Add(this.tboxChuthich2);
			this.groupBox1.Controls.Add(this.tboxChuthich1);
			this.groupBox1.Location = new global::System.Drawing.Point(5, 118);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new global::System.Drawing.Size(289, 222);
			this.groupBox1.TabIndex = 67;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "Chi Tiết";
			this.tboxHieuqua2.Location = new global::System.Drawing.Point(208, 188);
			this.tboxHieuqua2.Name = "tboxHieuqua2";
			this.tboxHieuqua2.Size = new global::System.Drawing.Size(47, 20);
			this.tboxHieuqua2.TabIndex = 78;
			this.tboxHieuqua1.Location = new global::System.Drawing.Point(208, 138);
			this.tboxHieuqua1.Name = "tboxHieuqua1";
			this.tboxHieuqua1.Size = new global::System.Drawing.Size(47, 20);
			this.tboxHieuqua1.TabIndex = 77;
			this.tboxChiso2.Location = new global::System.Drawing.Point(238, 93);
			this.tboxChiso2.Name = "tboxChiso2";
			this.tboxChiso2.Size = new global::System.Drawing.Size(47, 20);
			this.tboxChiso2.TabIndex = 76;
			this.tboxBonus2.Location = new global::System.Drawing.Point(238, 68);
			this.tboxBonus2.Name = "tboxBonus2";
			this.tboxBonus2.Size = new global::System.Drawing.Size(47, 20);
			this.tboxBonus2.TabIndex = 75;
			this.tboxChiso1.Location = new global::System.Drawing.Point(238, 43);
			this.tboxChiso1.Name = "tboxChiso1";
			this.tboxChiso1.Size = new global::System.Drawing.Size(47, 20);
			this.tboxChiso1.TabIndex = 74;
			this.tboxBonus1.Location = new global::System.Drawing.Point(238, 19);
			this.tboxBonus1.Name = "tboxBonus1";
			this.tboxBonus1.Size = new global::System.Drawing.Size(47, 20);
			this.tboxBonus1.TabIndex = 68;
			this.label7.AutoSize = true;
			this.label7.Location = new global::System.Drawing.Point(205, 172);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(59, 13);
			this.label7.TabIndex = 73;
			this.label7.Text = "Hiệu quả 2";
			this.label6.AutoSize = true;
			this.label6.Location = new global::System.Drawing.Point(205, 122);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(59, 13);
			this.label6.TabIndex = 72;
			this.label6.Text = "Hiệu quả 1";
			this.label4.AutoSize = true;
			this.label4.Location = new global::System.Drawing.Point(189, 96);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(45, 13);
			this.label4.TabIndex = 71;
			this.label4.Text = "Chỉ số 2";
			this.label5.AutoSize = true;
			this.label5.Location = new global::System.Drawing.Point(189, 72);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(46, 13);
			this.label5.TabIndex = 70;
			this.label5.Text = "Bonus 2";
			this.label3.AutoSize = true;
			this.label3.Location = new global::System.Drawing.Point(190, 46);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(45, 13);
			this.label3.TabIndex = 69;
			this.label3.Text = "Chỉ số 1";
			this.label2.AutoSize = true;
			this.label2.Location = new global::System.Drawing.Point(190, 22);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(46, 13);
			this.label2.TabIndex = 68;
			this.label2.Text = "Bonus 1";
			this.tboxChuthich4.Location = new global::System.Drawing.Point(7, 169);
			this.tboxChuthich4.Multiline = true;
			this.tboxChuthich4.Name = "tboxChuthich4";
			this.tboxChuthich4.Size = new global::System.Drawing.Size(178, 44);
			this.tboxChuthich4.TabIndex = 65;
			this.tboxChuthich3.Location = new global::System.Drawing.Point(6, 119);
			this.tboxChuthich3.Multiline = true;
			this.tboxChuthich3.Name = "tboxChuthich3";
			this.tboxChuthich3.Size = new global::System.Drawing.Size(178, 44);
			this.tboxChuthich3.TabIndex = 64;
			this.tboxChuthich2.Location = new global::System.Drawing.Point(6, 69);
			this.tboxChuthich2.Multiline = true;
			this.tboxChuthich2.Name = "tboxChuthich2";
			this.tboxChuthich2.Size = new global::System.Drawing.Size(178, 44);
			this.tboxChuthich2.TabIndex = 63;
			this.tboxChuthich1.Location = new global::System.Drawing.Point(6, 19);
			this.tboxChuthich1.Multiline = true;
			this.tboxChuthich1.Name = "tboxChuthich1";
			this.tboxChuthich1.Size = new global::System.Drawing.Size(178, 44);
			this.tboxChuthich1.TabIndex = 62;
			this.btnEdit1.Location = new global::System.Drawing.Point(75, 346);
			this.btnEdit1.Name = "btnEdit1";
			this.btnEdit1.Size = new global::System.Drawing.Size(140, 22);
			this.btnEdit1.TabIndex = 63;
			this.btnEdit1.Text = "Lưu Lại";
			this.btnEdit1.UseVisualStyleBackColor = true;
			this.btnEdit1.Click += new global::System.EventHandler(this.btnEdit1_Click);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(298, 374);
			base.Controls.Add(this.btnEdit1);
			base.Controls.Add(this.groupBox1);
			base.Controls.Add(this.label1);
			base.Controls.Add(this.tboxDes);
			base.Controls.Add(this.label27);
			base.Controls.Add(this.tboxName);
			base.Name = "QigongControlDetail";
			this.Text = "QigongControlDetail";
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000A43 RID: 2627
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000A44 RID: 2628
		private global::System.Windows.Forms.Label label27;

		// Token: 0x04000A45 RID: 2629
		private global::System.Windows.Forms.TextBox tboxName;

		// Token: 0x04000A46 RID: 2630
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04000A47 RID: 2631
		private global::System.Windows.Forms.TextBox tboxDes;

		// Token: 0x04000A48 RID: 2632
		private global::System.Windows.Forms.GroupBox groupBox1;

		// Token: 0x04000A49 RID: 2633
		private global::System.Windows.Forms.TextBox tboxHieuqua2;

		// Token: 0x04000A4A RID: 2634
		private global::System.Windows.Forms.TextBox tboxHieuqua1;

		// Token: 0x04000A4B RID: 2635
		private global::System.Windows.Forms.TextBox tboxChiso2;

		// Token: 0x04000A4C RID: 2636
		private global::System.Windows.Forms.TextBox tboxBonus2;

		// Token: 0x04000A4D RID: 2637
		private global::System.Windows.Forms.TextBox tboxChiso1;

		// Token: 0x04000A4E RID: 2638
		private global::System.Windows.Forms.TextBox tboxBonus1;

		// Token: 0x04000A4F RID: 2639
		private global::System.Windows.Forms.Label label7;

		// Token: 0x04000A50 RID: 2640
		private global::System.Windows.Forms.Label label6;

		// Token: 0x04000A51 RID: 2641
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04000A52 RID: 2642
		private global::System.Windows.Forms.Label label5;

		// Token: 0x04000A53 RID: 2643
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04000A54 RID: 2644
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04000A55 RID: 2645
		private global::System.Windows.Forms.TextBox tboxChuthich4;

		// Token: 0x04000A56 RID: 2646
		private global::System.Windows.Forms.TextBox tboxChuthich3;

		// Token: 0x04000A57 RID: 2647
		private global::System.Windows.Forms.TextBox tboxChuthich2;

		// Token: 0x04000A58 RID: 2648
		private global::System.Windows.Forms.TextBox tboxChuthich1;

		// Token: 0x04000A59 RID: 2649
		private global::System.Windows.Forms.Button btnEdit1;
	}
}
