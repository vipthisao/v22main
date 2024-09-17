namespace RxjhServer
{
	// Token: 0x0200005C RID: 92
	public partial class Form3 : global::System.Windows.Forms.Form
	{
		// Token: 0x06000565 RID: 1381 RVA: 0x00035958 File Offset: 0x00033B58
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

		// Token: 0x06000566 RID: 1382 RVA: 0x00035994 File Offset: 0x00033B94
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			this.listView2 = new global::System.Windows.Forms.ListView();
			this.columnHeader11 = new global::System.Windows.Forms.ColumnHeader();
			this.columnHeader12 = new global::System.Windows.Forms.ColumnHeader();
			this.columnHeader13 = new global::System.Windows.Forms.ColumnHeader();
			this.columnHeader14 = new global::System.Windows.Forms.ColumnHeader();
			this.columnHeader15 = new global::System.Windows.Forms.ColumnHeader();
			this.columnHeader16 = new global::System.Windows.Forms.ColumnHeader();
			this.columnHeader17 = new global::System.Windows.Forms.ColumnHeader();
			this.button43 = new global::System.Windows.Forms.Button();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.button2 = new global::System.Windows.Forms.Button();
			this.button1 = new global::System.Windows.Forms.Button();
			this.textBox6 = new global::System.Windows.Forms.TextBox();
			this.label6 = new global::System.Windows.Forms.Label();
			this.textBox5 = new global::System.Windows.Forms.TextBox();
			this.label2 = new global::System.Windows.Forms.Label();
			this.textBox4 = new global::System.Windows.Forms.TextBox();
			this.label5 = new global::System.Windows.Forms.Label();
			this.textBox3 = new global::System.Windows.Forms.TextBox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.textBox2 = new global::System.Windows.Forms.TextBox();
			this.label3 = new global::System.Windows.Forms.Label();
			this.textBox1 = new global::System.Windows.Forms.TextBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.contextMenuStrip1 = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.编辑ToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.删除ToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.label7 = new global::System.Windows.Forms.Label();
			this.label14 = new global::System.Windows.Forms.Label();
			this.comboBox12 = new global::System.Windows.Forms.ComboBox();
			this.comboBox11 = new global::System.Windows.Forms.ComboBox();
			this.label40 = new global::System.Windows.Forms.Label();
			this.listBox3 = new global::System.Windows.Forms.ListBox();
			this.panel1.SuspendLayout();
			this.contextMenuStrip1.SuspendLayout();
			base.SuspendLayout();
			this.listView2.Columns.AddRange(new global::System.Windows.Forms.ColumnHeader[] { this.columnHeader11, this.columnHeader12, this.columnHeader13, this.columnHeader14, this.columnHeader15, this.columnHeader16, this.columnHeader17 });
			this.listView2.FullRowSelect = true;
			this.listView2.GridLines = true;
			this.listView2.Location = new global::System.Drawing.Point(12, 12);
			this.listView2.Name = "listView2";
			this.listView2.Size = new global::System.Drawing.Size(503, 342);
			this.listView2.TabIndex = 1;
			this.listView2.UseCompatibleStateImageBehavior = false;
			this.listView2.View = global::System.Windows.Forms.View.Details;
			this.listView2.MouseClick += new global::System.Windows.Forms.MouseEventHandler(this.listView2_MouseClick);
			this.columnHeader11.Text = "id";
			this.columnHeader11.Width = 40;
			this.columnHeader12.Text = "盒子PID";
			this.columnHeader12.Width = 84;
			this.columnHeader13.Text = "盒子名称";
			this.columnHeader13.Width = 72;
			this.columnHeader14.Text = "开出物品PID";
			this.columnHeader14.Width = 84;
			this.columnHeader15.Text = "开出物品名字";
			this.columnHeader15.Width = 102;
			this.columnHeader16.Text = "数量";
			this.columnHeader16.Width = 50;
			this.columnHeader17.Text = "开出几率";
			this.columnHeader17.Width = 67;
			this.button43.Location = new global::System.Drawing.Point(363, 361);
			this.button43.Name = "button43";
			this.button43.Size = new global::System.Drawing.Size(103, 23);
			this.button43.TabIndex = 3;
			this.button43.Text = "查看";
			this.button43.UseVisualStyleBackColor = true;
			this.button43.Click += new global::System.EventHandler(this.button43_Click);
			this.panel1.Controls.Add(this.button2);
			this.panel1.Controls.Add(this.button1);
			this.panel1.Controls.Add(this.textBox6);
			this.panel1.Controls.Add(this.label6);
			this.panel1.Controls.Add(this.textBox5);
			this.panel1.Controls.Add(this.label2);
			this.panel1.Controls.Add(this.textBox4);
			this.panel1.Controls.Add(this.label5);
			this.panel1.Controls.Add(this.textBox3);
			this.panel1.Controls.Add(this.label4);
			this.panel1.Controls.Add(this.textBox2);
			this.panel1.Controls.Add(this.label3);
			this.panel1.Controls.Add(this.textBox1);
			this.panel1.Controls.Add(this.label1);
			this.panel1.Location = new global::System.Drawing.Point(240, 398);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(266, 233);
			this.panel1.TabIndex = 4;
			this.button2.Location = new global::System.Drawing.Point(167, 187);
			this.button2.Name = "button2";
			this.button2.Size = new global::System.Drawing.Size(75, 23);
			this.button2.TabIndex = 14;
			this.button2.Text = "增加";
			this.button2.UseVisualStyleBackColor = true;
			this.button2.Click += new global::System.EventHandler(this.button2_Click);
			this.button1.Location = new global::System.Drawing.Point(45, 187);
			this.button1.Name = "button1";
			this.button1.Size = new global::System.Drawing.Size(75, 23);
			this.button1.TabIndex = 13;
			this.button1.Text = "保存修改";
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new global::System.EventHandler(this.button1_Click);
			this.textBox6.Location = new global::System.Drawing.Point(113, 155);
			this.textBox6.Name = "textBox6";
			this.textBox6.Size = new global::System.Drawing.Size(129, 21);
			this.textBox6.TabIndex = 12;
			this.label6.AutoSize = true;
			this.label6.Location = new global::System.Drawing.Point(54, 158);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(53, 12);
			this.label6.TabIndex = 11;
			this.label6.Text = "开出几率";
			this.textBox5.Location = new global::System.Drawing.Point(113, 128);
			this.textBox5.Name = "textBox5";
			this.textBox5.Size = new global::System.Drawing.Size(129, 21);
			this.textBox5.TabIndex = 10;
			this.label2.AutoSize = true;
			this.label2.Location = new global::System.Drawing.Point(78, 131);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(29, 12);
			this.label2.TabIndex = 9;
			this.label2.Text = "数量";
			this.textBox4.Location = new global::System.Drawing.Point(113, 101);
			this.textBox4.Name = "textBox4";
			this.textBox4.Size = new global::System.Drawing.Size(129, 21);
			this.textBox4.TabIndex = 8;
			this.label5.AutoSize = true;
			this.label5.Location = new global::System.Drawing.Point(30, 104);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(77, 12);
			this.label5.TabIndex = 7;
			this.label5.Text = "开出物品名称";
			this.textBox3.Location = new global::System.Drawing.Point(113, 74);
			this.textBox3.Name = "textBox3";
			this.textBox3.Size = new global::System.Drawing.Size(129, 21);
			this.textBox3.TabIndex = 6;
			this.label4.AutoSize = true;
			this.label4.Location = new global::System.Drawing.Point(36, 77);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(71, 12);
			this.label4.TabIndex = 5;
			this.label4.Text = "开出物品PID";
			this.textBox2.Location = new global::System.Drawing.Point(113, 47);
			this.textBox2.Name = "textBox2";
			this.textBox2.Size = new global::System.Drawing.Size(129, 21);
			this.textBox2.TabIndex = 4;
			this.label3.AutoSize = true;
			this.label3.Location = new global::System.Drawing.Point(54, 50);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(53, 12);
			this.label3.TabIndex = 3;
			this.label3.Text = "盒子名称";
			this.textBox1.Location = new global::System.Drawing.Point(113, 20);
			this.textBox1.Name = "textBox1";
			this.textBox1.Size = new global::System.Drawing.Size(129, 21);
			this.textBox1.TabIndex = 1;
			this.label1.AutoSize = true;
			this.label1.Location = new global::System.Drawing.Point(60, 23);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(47, 12);
			this.label1.TabIndex = 0;
			this.label1.Text = "盒子PID";
			this.contextMenuStrip1.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[] { this.编辑ToolStripMenuItem, this.删除ToolStripMenuItem });
			this.contextMenuStrip1.Name = "contextMenuStrip1";
			this.contextMenuStrip1.Size = new global::System.Drawing.Size(99, 48);
			this.编辑ToolStripMenuItem.Name = "编辑ToolStripMenuItem";
			this.编辑ToolStripMenuItem.Size = new global::System.Drawing.Size(98, 22);
			this.编辑ToolStripMenuItem.Text = "编辑";
			this.编辑ToolStripMenuItem.Click += new global::System.EventHandler(this.编辑ToolStripMenuItem_Click);
			this.删除ToolStripMenuItem.Name = "删除ToolStripMenuItem";
			this.删除ToolStripMenuItem.Size = new global::System.Drawing.Size(98, 22);
			this.删除ToolStripMenuItem.Text = "删除";
			this.删除ToolStripMenuItem.Click += new global::System.EventHandler(this.删除ToolStripMenuItem_Click);
			this.label7.Font = new global::System.Drawing.Font("宋体", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 134);
			this.label7.ForeColor = global::System.Drawing.Color.Red;
			this.label7.Location = new global::System.Drawing.Point(56, 361);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(222, 23);
			this.label7.TabIndex = 6;
			this.label7.Text = "修改后请在菜单中重新加载.";
			this.label14.AutoSize = true;
			this.label14.Location = new global::System.Drawing.Point(8, 424);
			this.label14.Name = "label14";
			this.label14.Size = new global::System.Drawing.Size(65, 12);
			this.label14.TabIndex = 42;
			this.label14.Text = "物品代码ID";
			this.comboBox12.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBox12.FormattingEnabled = true;
			this.comboBox12.Location = new global::System.Drawing.Point(79, 421);
			this.comboBox12.Name = "comboBox12";
			this.comboBox12.Size = new global::System.Drawing.Size(141, 20);
			this.comboBox12.TabIndex = 41;
			this.comboBox11.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBox11.FormattingEnabled = true;
			this.comboBox11.Items.AddRange(new object[]
			{
				"衣服", "护手", "鞋子", "武器", "内甲", "耳环", "项链", "戒指", "披风", "门甲",
				"宝宝", "弓箭", "其他"
			});
			this.comboBox11.Location = new global::System.Drawing.Point(79, 398);
			this.comboBox11.MaxDropDownItems = 20;
			this.comboBox11.Name = "comboBox11";
			this.comboBox11.Size = new global::System.Drawing.Size(141, 20);
			this.comboBox11.TabIndex = 40;
			this.comboBox11.SelectedIndexChanged += new global::System.EventHandler(this.comboBox11_SelectedIndexChanged);
			this.label40.AutoSize = true;
			this.label40.Location = new global::System.Drawing.Point(20, 401);
			this.label40.Name = "label40";
			this.label40.Size = new global::System.Drawing.Size(53, 12);
			this.label40.TabIndex = 39;
			this.label40.Text = "物品列表";
			this.listBox3.FormattingEnabled = true;
			this.listBox3.ItemHeight = 12;
			this.listBox3.Location = new global::System.Drawing.Point(79, 445);
			this.listBox3.Name = "listBox3";
			this.listBox3.Size = new global::System.Drawing.Size(141, 184);
			this.listBox3.TabIndex = 38;
			this.listBox3.SelectedIndexChanged += new global::System.EventHandler(this.listBox3_SelectedIndexChanged);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 12f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(527, 650);
			base.Controls.Add(this.label14);
			base.Controls.Add(this.comboBox12);
			base.Controls.Add(this.comboBox11);
			base.Controls.Add(this.label40);
			base.Controls.Add(this.listBox3);
			base.Controls.Add(this.label7);
			base.Controls.Add(this.listView2);
			base.Controls.Add(this.panel1);
			base.Controls.Add(this.button43);
			base.MinimizeBox = false;
			base.Name = "Form3";
			this.Text = "盒子数据修改";
			this.panel1.ResumeLayout(false);
			this.panel1.PerformLayout();
			this.contextMenuStrip1.ResumeLayout(false);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000316 RID: 790
		private global::System.ComponentModel.IContainer components;

		// Token: 0x04000317 RID: 791
		private global::System.Windows.Forms.ListView listView2;

		// Token: 0x04000318 RID: 792
		private global::System.Windows.Forms.ColumnHeader columnHeader11;

		// Token: 0x04000319 RID: 793
		private global::System.Windows.Forms.ColumnHeader columnHeader12;

		// Token: 0x0400031A RID: 794
		private global::System.Windows.Forms.ColumnHeader columnHeader13;

		// Token: 0x0400031B RID: 795
		private global::System.Windows.Forms.ColumnHeader columnHeader14;

		// Token: 0x0400031C RID: 796
		private global::System.Windows.Forms.ColumnHeader columnHeader15;

		// Token: 0x0400031D RID: 797
		private global::System.Windows.Forms.ColumnHeader columnHeader16;

		// Token: 0x0400031E RID: 798
		private global::System.Windows.Forms.ColumnHeader columnHeader17;

		// Token: 0x0400031F RID: 799
		private global::System.Windows.Forms.Button button43;

		// Token: 0x04000320 RID: 800
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x04000321 RID: 801
		private global::System.Windows.Forms.Button button1;

		// Token: 0x04000322 RID: 802
		private global::System.Windows.Forms.TextBox textBox6;

		// Token: 0x04000323 RID: 803
		private global::System.Windows.Forms.Label label6;

		// Token: 0x04000324 RID: 804
		private global::System.Windows.Forms.TextBox textBox5;

		// Token: 0x04000325 RID: 805
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04000326 RID: 806
		private global::System.Windows.Forms.TextBox textBox4;

		// Token: 0x04000327 RID: 807
		private global::System.Windows.Forms.Label label5;

		// Token: 0x04000328 RID: 808
		private global::System.Windows.Forms.TextBox textBox3;

		// Token: 0x04000329 RID: 809
		private global::System.Windows.Forms.Label label4;

		// Token: 0x0400032A RID: 810
		private global::System.Windows.Forms.TextBox textBox2;

		// Token: 0x0400032B RID: 811
		private global::System.Windows.Forms.Label label3;

		// Token: 0x0400032C RID: 812
		private global::System.Windows.Forms.TextBox textBox1;

		// Token: 0x0400032D RID: 813
		private global::System.Windows.Forms.Label label1;

		// Token: 0x0400032E RID: 814
		private global::System.Windows.Forms.ContextMenuStrip contextMenuStrip1;

		// Token: 0x0400032F RID: 815
		private global::System.Windows.Forms.ToolStripMenuItem 编辑ToolStripMenuItem;

		// Token: 0x04000330 RID: 816
		private global::System.Windows.Forms.ToolStripMenuItem 删除ToolStripMenuItem;

		// Token: 0x04000331 RID: 817
		private global::System.Windows.Forms.Label label7;

		// Token: 0x04000332 RID: 818
		private global::System.Windows.Forms.Label label14;

		// Token: 0x04000333 RID: 819
		private global::System.Windows.Forms.ComboBox comboBox12;

		// Token: 0x04000334 RID: 820
		private global::System.Windows.Forms.ComboBox comboBox11;

		// Token: 0x04000335 RID: 821
		private global::System.Windows.Forms.Label label40;

		// Token: 0x04000336 RID: 822
		private global::System.Windows.Forms.ListBox listBox3;

		// Token: 0x04000337 RID: 823
		private global::System.Windows.Forms.Button button2;
	}
}
