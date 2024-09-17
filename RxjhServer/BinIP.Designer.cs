namespace RxjhServer
{
	// Token: 0x02000037 RID: 55
	public partial class BinIP : global::System.Windows.Forms.Form
	{
		// Token: 0x06000304 RID: 772 RVA: 0x0001C1A8 File Offset: 0x0001A3A8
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

		// Token: 0x06000305 RID: 773 RVA: 0x0001C1E4 File Offset: 0x0001A3E4
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			this.contextMenuStrip1 = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.删除ToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.button1 = new global::System.Windows.Forms.Button();
			this.groupBox1 = new global::System.Windows.Forms.GroupBox();
			this.listView2 = new global::System.Windows.Forms.ListView();
			this.columnHeader3 = new global::System.Windows.Forms.ColumnHeader();
			this.columnHeader1 = new global::System.Windows.Forms.ColumnHeader();
			this.contextMenuStrip2 = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.toolStripMenuItem1 = new global::System.Windows.Forms.ToolStripMenuItem();
			this.groupBox2 = new global::System.Windows.Forms.GroupBox();
			this.listView1 = new global::System.Windows.Forms.ListView();
			this.columnHeader2 = new global::System.Windows.Forms.ColumnHeader();
			this.groupBox3 = new global::System.Windows.Forms.GroupBox();
			this.label5 = new global::System.Windows.Forms.Label();
			this.numericUpDown3 = new global::System.Windows.Forms.NumericUpDown();
			this.label6 = new global::System.Windows.Forms.Label();
			this.groupBox5 = new global::System.Windows.Forms.GroupBox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.label3 = new global::System.Windows.Forms.Label();
			this.numericUpDown2 = new global::System.Windows.Forms.NumericUpDown();
			this.checkBox5 = new global::System.Windows.Forms.CheckBox();
			this.groupBox4 = new global::System.Windows.Forms.GroupBox();
			this.checkBox4 = new global::System.Windows.Forms.CheckBox();
			this.checkBox3 = new global::System.Windows.Forms.CheckBox();
			this.checkBox2 = new global::System.Windows.Forms.CheckBox();
			this.checkBox1 = new global::System.Windows.Forms.CheckBox();
			this.label2 = new global::System.Windows.Forms.Label();
			this.numericUpDown1 = new global::System.Windows.Forms.NumericUpDown();
			this.label1 = new global::System.Windows.Forms.Label();
			this.contextMenuStrip1.SuspendLayout();
			this.groupBox1.SuspendLayout();
			this.contextMenuStrip2.SuspendLayout();
			this.groupBox2.SuspendLayout();
			this.groupBox3.SuspendLayout();
			this.numericUpDown3.BeginInit();
			this.groupBox5.SuspendLayout();
			this.numericUpDown2.BeginInit();
			this.groupBox4.SuspendLayout();
			this.numericUpDown1.BeginInit();
			base.SuspendLayout();
			this.contextMenuStrip1.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[] { this.删除ToolStripMenuItem });
			this.contextMenuStrip1.Name = "contextMenuStrip1";
			this.contextMenuStrip1.Size = new global::System.Drawing.Size(95, 26);
			this.删除ToolStripMenuItem.Name = "删除ToolStripMenuItem";
			this.删除ToolStripMenuItem.Size = new global::System.Drawing.Size(94, 22);
			this.删除ToolStripMenuItem.Text = "删除";
			this.删除ToolStripMenuItem.Click += new global::System.EventHandler(this.删除ToolStripMenuItem_Click);
			this.button1.Location = new global::System.Drawing.Point(79, 248);
			this.button1.Name = "button1";
			this.button1.Size = new global::System.Drawing.Size(75, 23);
			this.button1.TabIndex = 4;
			this.button1.Text = "确定";
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new global::System.EventHandler(this.button1_Click);
			this.groupBox1.Controls.Add(this.listView2);
			this.groupBox1.Location = new global::System.Drawing.Point(8, 9);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new global::System.Drawing.Size(151, 280);
			this.groupBox1.TabIndex = 6;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "当前连接";
			this.listView2.Columns.AddRange(new global::System.Windows.Forms.ColumnHeader[] { this.columnHeader3, this.columnHeader1 });
			this.listView2.ContextMenuStrip = this.contextMenuStrip2;
			this.listView2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.listView2.FullRowSelect = true;
			this.listView2.GridLines = true;
			this.listView2.Location = new global::System.Drawing.Point(3, 17);
			this.listView2.Name = "listView2";
			this.listView2.Size = new global::System.Drawing.Size(145, 260);
			this.listView2.TabIndex = 4;
			this.listView2.UseCompatibleStateImageBehavior = false;
			this.listView2.View = global::System.Windows.Forms.View.Details;
			this.columnHeader3.Text = "ID";
			this.columnHeader3.Width = 30;
			this.columnHeader1.Text = "IP";
			this.columnHeader1.Width = 150;
			this.contextMenuStrip2.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[] { this.toolStripMenuItem1 });
			this.contextMenuStrip2.Name = "contextMenuStrip1";
			this.contextMenuStrip2.Size = new global::System.Drawing.Size(119, 26);
			this.toolStripMenuItem1.Name = "toolStripMenuItem1";
			this.toolStripMenuItem1.Size = new global::System.Drawing.Size(118, 22);
			this.toolStripMenuItem1.Text = "Disconnect";
			this.toolStripMenuItem1.Click += new global::System.EventHandler(this.toolStripMenuItem1_Click);
			this.groupBox2.Controls.Add(this.listView1);
			this.groupBox2.Location = new global::System.Drawing.Point(165, 9);
			this.groupBox2.Name = "groupBox2";
			this.groupBox2.Size = new global::System.Drawing.Size(156, 280);
			this.groupBox2.TabIndex = 7;
			this.groupBox2.TabStop = false;
			this.groupBox2.Text = "过滤列表";
			this.listView1.Columns.AddRange(new global::System.Windows.Forms.ColumnHeader[] { this.columnHeader2 });
			this.listView1.ContextMenuStrip = this.contextMenuStrip1;
			this.listView1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.listView1.FullRowSelect = true;
			this.listView1.GridLines = true;
			this.listView1.Location = new global::System.Drawing.Point(3, 17);
			this.listView1.Name = "listView1";
			this.listView1.Size = new global::System.Drawing.Size(150, 260);
			this.listView1.TabIndex = 5;
			this.listView1.UseCompatibleStateImageBehavior = false;
			this.listView1.View = global::System.Windows.Forms.View.Details;
			this.columnHeader2.Text = "IP";
			this.columnHeader2.Width = 150;
			this.groupBox3.Controls.Add(this.label5);
			this.groupBox3.Controls.Add(this.numericUpDown3);
			this.groupBox3.Controls.Add(this.label6);
			this.groupBox3.Controls.Add(this.groupBox5);
			this.groupBox3.Controls.Add(this.groupBox4);
			this.groupBox3.Controls.Add(this.checkBox1);
			this.groupBox3.Controls.Add(this.button1);
			this.groupBox3.Controls.Add(this.label2);
			this.groupBox3.Controls.Add(this.numericUpDown1);
			this.groupBox3.Controls.Add(this.label1);
			this.groupBox3.Location = new global::System.Drawing.Point(327, 9);
			this.groupBox3.Name = "groupBox3";
			this.groupBox3.Size = new global::System.Drawing.Size(162, 280);
			this.groupBox3.TabIndex = 8;
			this.groupBox3.TabStop = false;
			this.groupBox3.Text = "CongKich保护";
			this.label5.AutoSize = true;
			this.label5.Location = new global::System.Drawing.Point(137, 65);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(17, 12);
			this.label5.TabIndex = 18;
			this.label5.Text = "秒";
			this.numericUpDown3.Location = new global::System.Drawing.Point(65, 61);
			global::System.Windows.Forms.NumericUpDown numericUpDown = this.numericUpDown3;
			int[] array = new int[4];
			array[0] = 60000;
			numericUpDown.Maximum = new decimal(array);
			this.numericUpDown3.Name = "numericUpDown3";
			this.numericUpDown3.Size = new global::System.Drawing.Size(60, 21);
			this.numericUpDown3.TabIndex = 17;
			global::System.Windows.Forms.NumericUpDown numericUpDown2 = this.numericUpDown3;
			int[] array2 = new int[4];
			array2[0] = 10000;
			numericUpDown2.Value = new decimal(array2);
			this.label6.AutoSize = true;
			this.label6.Location = new global::System.Drawing.Point(6, 65);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(53, 12);
			this.label6.TabIndex = 16;
			this.label6.Text = "连接ThoiGian";
			this.groupBox5.Controls.Add(this.label4);
			this.groupBox5.Controls.Add(this.label3);
			this.groupBox5.Controls.Add(this.numericUpDown2);
			this.groupBox5.Controls.Add(this.checkBox5);
			this.groupBox5.Location = new global::System.Drawing.Point(6, 174);
			this.groupBox5.Name = "groupBox5";
			this.groupBox5.Size = new global::System.Drawing.Size(150, 68);
			this.groupBox5.TabIndex = 15;
			this.groupBox5.TabStop = false;
			this.groupBox5.Text = "CloseTheConnection";
			this.label4.AutoSize = true;
			this.label4.Location = new global::System.Drawing.Point(108, 41);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(17, 12);
			this.label4.TabIndex = 17;
			this.label4.Text = "秒";
			this.label3.AutoSize = true;
			this.label3.Location = new global::System.Drawing.Point(12, 41);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(53, 12);
			this.label3.TabIndex = 16;
			this.label3.Text = "间隔ThoiGian";
			this.numericUpDown2.Location = new global::System.Drawing.Point(67, 37);
			this.numericUpDown2.Name = "numericUpDown2";
			this.numericUpDown2.Size = new global::System.Drawing.Size(38, 21);
			this.numericUpDown2.TabIndex = 15;
			global::System.Windows.Forms.NumericUpDown numericUpDown3 = this.numericUpDown2;
			int[] array3 = new int[4];
			array3[0] = 10;
			numericUpDown3.Value = new decimal(array3);
			this.checkBox5.AutoSize = true;
			this.checkBox5.Location = new global::System.Drawing.Point(12, 17);
			this.checkBox5.Name = "checkBox5";
			this.checkBox5.Size = new global::System.Drawing.Size(96, 16);
			this.checkBox5.TabIndex = 14;
			this.checkBox5.Text = "AutomaticallyOpenTheConnection";
			this.checkBox5.UseVisualStyleBackColor = true;
			this.groupBox4.Controls.Add(this.checkBox4);
			this.groupBox4.Controls.Add(this.checkBox3);
			this.groupBox4.Controls.Add(this.checkBox2);
			this.groupBox4.Location = new global::System.Drawing.Point(6, 85);
			this.groupBox4.Name = "groupBox4";
			this.groupBox4.Size = new global::System.Drawing.Size(150, 79);
			this.groupBox4.TabIndex = 7;
			this.groupBox4.TabStop = false;
			this.groupBox4.Text = "CongKich操作";
			this.checkBox4.AutoSize = true;
			this.checkBox4.Location = new global::System.Drawing.Point(12, 54);
			this.checkBox4.Name = "checkBox4";
			this.checkBox4.Size = new global::System.Drawing.Size(72, 16);
			this.checkBox4.TabIndex = 14;
			this.checkBox4.Text = "CloseTheConnection";
			this.checkBox4.UseVisualStyleBackColor = true;
			this.checkBox3.AutoSize = true;
			this.checkBox3.Location = new global::System.Drawing.Point(13, 33);
			this.checkBox3.Name = "checkBox3";
			this.checkBox3.Size = new global::System.Drawing.Size(96, 16);
			this.checkBox3.TabIndex = 13;
			this.checkBox3.Text = "AddToFilterList";
			this.checkBox3.UseVisualStyleBackColor = true;
			this.checkBox2.AutoSize = true;
			this.checkBox2.Location = new global::System.Drawing.Point(14, 14);
			this.checkBox2.Name = "checkBox2";
			this.checkBox2.Size = new global::System.Drawing.Size(72, 16);
			this.checkBox2.TabIndex = 12;
			this.checkBox2.Text = "Disconnect";
			this.checkBox2.UseVisualStyleBackColor = true;
			this.checkBox1.AutoSize = true;
			this.checkBox1.Location = new global::System.Drawing.Point(11, 17);
			this.checkBox1.Name = "checkBox1";
			this.checkBox1.Size = new global::System.Drawing.Size(96, 16);
			this.checkBox1.TabIndex = 6;
			this.checkBox1.Text = "开启CongKich保护";
			this.checkBox1.UseVisualStyleBackColor = true;
			this.label2.AutoSize = true;
			this.label2.Location = new global::System.Drawing.Point(109, 41);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(47, 12);
			this.label2.TabIndex = 2;
			this.label2.Text = "连接/IP";
			this.numericUpDown1.Location = new global::System.Drawing.Point(65, 37);
			global::System.Windows.Forms.NumericUpDown numericUpDown4 = this.numericUpDown1;
			int[] array4 = new int[4];
			array4[0] = 2;
			numericUpDown4.Minimum = new decimal(array4);
			this.numericUpDown1.Name = "numericUpDown1";
			this.numericUpDown1.Size = new global::System.Drawing.Size(38, 21);
			this.numericUpDown1.TabIndex = 1;
			global::System.Windows.Forms.NumericUpDown numericUpDown5 = this.numericUpDown1;
			int[] array5 = new int[4];
			array5[0] = 5;
			numericUpDown5.Value = new decimal(array5);
			this.label1.AutoSize = true;
			this.label1.Location = new global::System.Drawing.Point(6, 41);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(53, 12);
			this.label1.TabIndex = 0;
			this.label1.Text = "连接限制";
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 12f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(493, 293);
			base.Controls.Add(this.groupBox3);
			base.Controls.Add(this.groupBox2);
			base.Controls.Add(this.groupBox1);
			base.MaximizeBox = false;
			base.Name = "BinIP";
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "防CC设置";
			base.Load += new global::System.EventHandler(this.BinIP_Load);
			this.contextMenuStrip1.ResumeLayout(false);
			this.groupBox1.ResumeLayout(false);
			this.contextMenuStrip2.ResumeLayout(false);
			this.groupBox2.ResumeLayout(false);
			this.groupBox3.ResumeLayout(false);
			this.groupBox3.PerformLayout();
			this.numericUpDown3.EndInit();
			this.groupBox5.ResumeLayout(false);
			this.groupBox5.PerformLayout();
			this.numericUpDown2.EndInit();
			this.groupBox4.ResumeLayout(false);
			this.groupBox4.PerformLayout();
			this.numericUpDown1.EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x04000128 RID: 296
		private global::System.ComponentModel.IContainer components;

		// Token: 0x04000129 RID: 297
		private global::System.Windows.Forms.Button button1;

		// Token: 0x0400012A RID: 298
		private global::System.Windows.Forms.ContextMenuStrip contextMenuStrip1;

		// Token: 0x0400012B RID: 299
		private global::System.Windows.Forms.ToolStripMenuItem 删除ToolStripMenuItem;

		// Token: 0x0400012C RID: 300
		private global::System.Windows.Forms.GroupBox groupBox1;

		// Token: 0x0400012D RID: 301
		private global::System.Windows.Forms.ListView listView2;

		// Token: 0x0400012E RID: 302
		private global::System.Windows.Forms.ColumnHeader columnHeader1;

		// Token: 0x0400012F RID: 303
		private global::System.Windows.Forms.GroupBox groupBox2;

		// Token: 0x04000130 RID: 304
		private global::System.Windows.Forms.ListView listView1;

		// Token: 0x04000131 RID: 305
		private global::System.Windows.Forms.ColumnHeader columnHeader2;

		// Token: 0x04000132 RID: 306
		private global::System.Windows.Forms.GroupBox groupBox3;

		// Token: 0x04000133 RID: 307
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04000134 RID: 308
		private global::System.Windows.Forms.NumericUpDown numericUpDown1;

		// Token: 0x04000135 RID: 309
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04000136 RID: 310
		private global::System.Windows.Forms.GroupBox groupBox4;

		// Token: 0x04000137 RID: 311
		private global::System.Windows.Forms.CheckBox checkBox1;

		// Token: 0x04000138 RID: 312
		private global::System.Windows.Forms.CheckBox checkBox3;

		// Token: 0x04000139 RID: 313
		private global::System.Windows.Forms.CheckBox checkBox2;

		// Token: 0x0400013A RID: 314
		private global::System.Windows.Forms.CheckBox checkBox4;

		// Token: 0x0400013B RID: 315
		private global::System.Windows.Forms.GroupBox groupBox5;

		// Token: 0x0400013C RID: 316
		private global::System.Windows.Forms.Label label4;

		// Token: 0x0400013D RID: 317
		private global::System.Windows.Forms.Label label3;

		// Token: 0x0400013E RID: 318
		private global::System.Windows.Forms.NumericUpDown numericUpDown2;

		// Token: 0x0400013F RID: 319
		private global::System.Windows.Forms.CheckBox checkBox5;

		// Token: 0x04000140 RID: 320
		private global::System.Windows.Forms.ContextMenuStrip contextMenuStrip2;

		// Token: 0x04000141 RID: 321
		private global::System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;

		// Token: 0x04000142 RID: 322
		private global::System.Windows.Forms.ColumnHeader columnHeader3;

		// Token: 0x04000143 RID: 323
		private global::System.Windows.Forms.Label label5;

		// Token: 0x04000144 RID: 324
		private global::System.Windows.Forms.NumericUpDown numericUpDown3;

		// Token: 0x04000145 RID: 325
		private global::System.Windows.Forms.Label label6;
	}
}
