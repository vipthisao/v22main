namespace RxjhServer
{
	// Token: 0x0200005D RID: 93
	public partial class Form4 : global::System.Windows.Forms.Form
	{
		// Token: 0x06000567 RID: 1383 RVA: 0x000369DC File Offset: 0x00034BDC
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

		// Token: 0x06000568 RID: 1384 RVA: 0x00036A18 File Offset: 0x00034C18
		private void InitializeComponent()
		{
			this.groupBox1 = new global::System.Windows.Forms.GroupBox();
			this.button7 = new global::System.Windows.Forms.Button();
			this.label4 = new global::System.Windows.Forms.Label();
			this.listBox2 = new global::System.Windows.Forms.ListBox();
			this.label3 = new global::System.Windows.Forms.Label();
			this.textBox3 = new global::System.Windows.Forms.TextBox();
			this.label2 = new global::System.Windows.Forms.Label();
			this.textBox2 = new global::System.Windows.Forms.TextBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.textBox1 = new global::System.Windows.Forms.TextBox();
			this.button1 = new global::System.Windows.Forms.Button();
			this.statusStrip1 = new global::System.Windows.Forms.StatusStrip();
			this.toolStripStatusLabel1 = new global::System.Windows.Forms.ToolStripStatusLabel();
			this.tishi = new global::System.Windows.Forms.ToolStripStatusLabel();
			this.groupBox1.SuspendLayout();
			this.statusStrip1.SuspendLayout();
			base.SuspendLayout();
			this.groupBox1.Controls.Add(this.button7);
			this.groupBox1.Controls.Add(this.label4);
			this.groupBox1.Controls.Add(this.listBox2);
			this.groupBox1.Controls.Add(this.label3);
			this.groupBox1.Controls.Add(this.textBox3);
			this.groupBox1.Controls.Add(this.label2);
			this.groupBox1.Controls.Add(this.textBox2);
			this.groupBox1.Controls.Add(this.label1);
			this.groupBox1.Controls.Add(this.textBox1);
			this.groupBox1.Controls.Add(this.button1);
			this.groupBox1.Location = new global::System.Drawing.Point(12, 13);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new global::System.Drawing.Size(460, 240);
			this.groupBox1.TabIndex = 0;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "Công cụ";
			this.button7.Location = new global::System.Drawing.Point(219, 24);
			this.button7.Name = "button7";
			this.button7.Size = new global::System.Drawing.Size(75, 25);
			this.button7.TabIndex = 9;
			this.button7.Text = "Tìm";
			this.button7.UseVisualStyleBackColor = true;
			this.button7.Click += new global::System.EventHandler(this.button7_Click);
			this.label4.AutoSize = true;
			this.label4.Location = new global::System.Drawing.Point(302, 19);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(61, 13);
			this.label4.TabIndex = 8;
			this.label4.Text = "Danh Sách";
			this.listBox2.FormattingEnabled = true;
			this.listBox2.Location = new global::System.Drawing.Point(304, 41);
			this.listBox2.Name = "listBox2";
			this.listBox2.Size = new global::System.Drawing.Size(127, 69);
			this.listBox2.TabIndex = 7;
			this.listBox2.Click += new global::System.EventHandler(this.listBox2_Click);
			this.label3.AutoSize = true;
			this.label3.Location = new global::System.Drawing.Point(6, 29);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(80, 13);
			this.label3.TabIndex = 6;
			this.label3.Text = "player account ";
			this.textBox3.Location = new global::System.Drawing.Point(113, 26);
			this.textBox3.Name = "textBox3";
			this.textBox3.Size = new global::System.Drawing.Size(100, 20);
			this.textBox3.TabIndex = 5;
			this.label2.AutoSize = true;
			this.label2.Location = new global::System.Drawing.Point(6, 91);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(84, 13);
			this.label2.TabIndex = 4;
			this.label2.Text = "character name ";
			this.textBox2.Location = new global::System.Drawing.Point(113, 88);
			this.textBox2.Name = "textBox2";
			this.textBox2.Size = new global::System.Drawing.Size(100, 20);
			this.textBox2.TabIndex = 3;
			this.label1.AutoSize = true;
			this.label1.Location = new global::System.Drawing.Point(6, 62);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(81, 13);
			this.label1.TabIndex = 2;
			this.label1.Text = "character name";
			this.textBox1.Location = new global::System.Drawing.Point(113, 58);
			this.textBox1.Name = "textBox1";
			this.textBox1.Size = new global::System.Drawing.Size(100, 20);
			this.textBox1.TabIndex = 1;
			this.button1.Location = new global::System.Drawing.Point(113, 131);
			this.button1.Name = "button1";
			this.button1.Size = new global::System.Drawing.Size(100, 32);
			this.button1.TabIndex = 0;
			this.button1.Text = "Xác nhận";
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new global::System.EventHandler(this.button1_Click);
			this.statusStrip1.ImageScalingSize = new global::System.Drawing.Size(20, 20);
			this.statusStrip1.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[] { this.toolStripStatusLabel1, this.tishi });
			this.statusStrip1.Location = new global::System.Drawing.Point(0, 273);
			this.statusStrip1.Name = "statusStrip1";
			this.statusStrip1.Size = new global::System.Drawing.Size(488, 22);
			this.statusStrip1.TabIndex = 65;
			this.statusStrip1.Text = "statusStrip1";
			this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
			this.toolStripStatusLabel1.Size = new global::System.Drawing.Size(36, 17);
			this.toolStripStatusLabel1.Text = "Msg：";
			this.tishi.ForeColor = global::System.Drawing.Color.Red;
			this.tishi.Name = "tishi";
			this.tishi.Size = new global::System.Drawing.Size(0, 17);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(488, 295);
			base.Controls.Add(this.statusStrip1);
			base.Controls.Add(this.groupBox1);
			base.Name = "Form4";
			this.Text = "Công cụ đổi tên nhân vật";
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			this.statusStrip1.ResumeLayout(false);
			this.statusStrip1.PerformLayout();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000338 RID: 824
		private global::System.ComponentModel.IContainer components;

		// Token: 0x04000339 RID: 825
		private global::System.Windows.Forms.GroupBox groupBox1;

		// Token: 0x0400033A RID: 826
		private global::System.Windows.Forms.Label label1;

		// Token: 0x0400033B RID: 827
		private global::System.Windows.Forms.TextBox textBox1;

		// Token: 0x0400033C RID: 828
		private global::System.Windows.Forms.Button button1;

		// Token: 0x0400033D RID: 829
		private global::System.Windows.Forms.Label label2;

		// Token: 0x0400033E RID: 830
		private global::System.Windows.Forms.TextBox textBox2;

		// Token: 0x0400033F RID: 831
		private global::System.Windows.Forms.StatusStrip statusStrip1;

		// Token: 0x04000340 RID: 832
		private global::System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;

		// Token: 0x04000341 RID: 833
		private global::System.Windows.Forms.ToolStripStatusLabel tishi;

		// Token: 0x04000342 RID: 834
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04000343 RID: 835
		private global::System.Windows.Forms.TextBox textBox3;

		// Token: 0x04000344 RID: 836
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04000345 RID: 837
		private global::System.Windows.Forms.ListBox listBox2;

		// Token: 0x04000346 RID: 838
		private global::System.Windows.Forms.Button button7;
	}
}
