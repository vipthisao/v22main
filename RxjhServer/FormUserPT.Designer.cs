namespace RxjhServer
{
	// Token: 0x02000060 RID: 96
	public partial class FormUserPT : global::System.Windows.Forms.Form
	{
		// Token: 0x06000583 RID: 1411 RVA: 0x0003B508 File Offset: 0x00039708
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

		// Token: 0x06000584 RID: 1412 RVA: 0x0003B544 File Offset: 0x00039744
		private void InitializeComponent()
		{
			this.listView1 = new global::System.Windows.Forms.ListView();
			this.columnHeader5 = new global::System.Windows.Forms.ColumnHeader();
			this.columnHeader1 = new global::System.Windows.Forms.ColumnHeader();
			this.splitContainer1 = new global::System.Windows.Forms.SplitContainer();
			this.listView2 = new global::System.Windows.Forms.ListView();
			this.columnHeader2 = new global::System.Windows.Forms.ColumnHeader();
			this.columnHeader3 = new global::System.Windows.Forms.ColumnHeader();
			this.columnHeader4 = new global::System.Windows.Forms.ColumnHeader();
			this.columnHeader6 = new global::System.Windows.Forms.ColumnHeader();
			this.columnHeader9 = new global::System.Windows.Forms.ColumnHeader();
			this.columnHeader7 = new global::System.Windows.Forms.ColumnHeader();
			this.columnHeader8 = new global::System.Windows.Forms.ColumnHeader();
			this.columnHeader10 = new global::System.Windows.Forms.ColumnHeader();
			this.columnHeader11 = new global::System.Windows.Forms.ColumnHeader();
			this.columnHeader12 = new global::System.Windows.Forms.ColumnHeader();
			this.columnHeader14 = new global::System.Windows.Forms.ColumnHeader();
			this.columnHeader13 = new global::System.Windows.Forms.ColumnHeader();
			this.columnHeader15 = new global::System.Windows.Forms.ColumnHeader();
			this.columnHeader16 = new global::System.Windows.Forms.ColumnHeader();
			this.columnHeader17 = new global::System.Windows.Forms.ColumnHeader();
			this.columnHeader18 = new global::System.Windows.Forms.ColumnHeader();
			this.columnHeader19 = new global::System.Windows.Forms.ColumnHeader();
			this.splitContainer1.Panel1.SuspendLayout();
			this.splitContainer1.Panel2.SuspendLayout();
			this.splitContainer1.SuspendLayout();
			base.SuspendLayout();
			this.listView1.Columns.AddRange(new global::System.Windows.Forms.ColumnHeader[] { this.columnHeader5, this.columnHeader1 });
			this.listView1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.listView1.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.listView1.FullRowSelect = true;
			this.listView1.GridLines = true;
			this.listView1.Location = new global::System.Drawing.Point(0, 0);
			this.listView1.Name = "listView1";
			this.listView1.Size = new global::System.Drawing.Size(550, 168);
			this.listView1.TabIndex = 9;
			this.listView1.UseCompatibleStateImageBehavior = false;
			this.listView1.View = global::System.Windows.Forms.View.Details;
			this.listView1.Click += new global::System.EventHandler(this.listView1_Click);
			this.columnHeader5.Text = "名称";
			this.columnHeader5.Width = 71;
			this.columnHeader1.Text = "SoLieu";
			this.columnHeader1.Width = 90;
			this.splitContainer1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer1.Location = new global::System.Drawing.Point(0, 0);
			this.splitContainer1.Name = "splitContainer1";
			this.splitContainer1.Orientation = global::System.Windows.Forms.Orientation.Horizontal;
			this.splitContainer1.Panel1.Controls.Add(this.listView1);
			this.splitContainer1.Panel2.Controls.Add(this.listView2);
			this.splitContainer1.Size = new global::System.Drawing.Size(550, 372);
			this.splitContainer1.SplitterDistance = 168;
			this.splitContainer1.TabIndex = 10;
			this.listView2.Columns.AddRange(new global::System.Windows.Forms.ColumnHeader[]
			{
				this.columnHeader2, this.columnHeader3, this.columnHeader4, this.columnHeader6, this.columnHeader9, this.columnHeader7, this.columnHeader8, this.columnHeader10, this.columnHeader11, this.columnHeader12,
				this.columnHeader14, this.columnHeader13, this.columnHeader15, this.columnHeader16, this.columnHeader17, this.columnHeader18, this.columnHeader19
			});
			this.listView2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.listView2.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.listView2.FullRowSelect = true;
			this.listView2.GridLines = true;
			this.listView2.Location = new global::System.Drawing.Point(0, 0);
			this.listView2.Name = "listView2";
			this.listView2.Size = new global::System.Drawing.Size(550, 200);
			this.listView2.TabIndex = 2;
			this.listView2.UseCompatibleStateImageBehavior = false;
			this.listView2.View = global::System.Windows.Forms.View.Details;
			this.columnHeader2.Text = "序号";
			this.columnHeader2.Width = 36;
			this.columnHeader3.Text = "ID";
			this.columnHeader3.Width = 66;
			this.columnHeader4.Text = "DanhTu";
			this.columnHeader4.Width = 98;
			this.columnHeader6.Text = "DangCap";
			this.columnHeader6.Width = 38;
			this.columnHeader9.Text = "HP";
			this.columnHeader9.Width = 47;
			this.columnHeader7.Text = "IP";
			this.columnHeader7.Width = 113;
			this.columnHeader8.Text = "BanDo";
			this.columnHeader8.Width = 42;
			this.columnHeader10.Text = "X";
			this.columnHeader10.Width = 61;
			this.columnHeader11.Text = "Y";
			this.columnHeader11.Width = 61;
			this.columnHeader12.Text = "攻";
			this.columnHeader12.Width = 36;
			this.columnHeader14.Text = "攻加";
			this.columnHeader14.Width = 41;
			this.columnHeader13.Text = "防";
			this.columnHeader13.Width = 37;
			this.columnHeader15.Text = "防加";
			this.columnHeader15.Width = 39;
			this.columnHeader16.Text = "气";
			this.columnHeader16.Width = 39;
			this.columnHeader17.Text = "ping";
			this.columnHeader17.Width = 39;
			this.columnHeader18.Text = "攻强";
			this.columnHeader18.Width = 39;
			this.columnHeader19.Text = "防强";
			this.columnHeader19.Width = 37;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 12f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(550, 372);
			base.Controls.Add(this.splitContainer1);
			base.Name = "FormUserPT";
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "FormUserPT";
			base.Load += new global::System.EventHandler(this.FormUserPT_Load);
			this.splitContainer1.Panel1.ResumeLayout(false);
			this.splitContainer1.Panel2.ResumeLayout(false);
			this.splitContainer1.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x04000387 RID: 903
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000388 RID: 904
		private global::System.Windows.Forms.ListView listView1;

		// Token: 0x04000389 RID: 905
		private global::System.Windows.Forms.ColumnHeader columnHeader5;

		// Token: 0x0400038A RID: 906
		private global::System.Windows.Forms.ColumnHeader columnHeader1;

		// Token: 0x0400038B RID: 907
		private global::System.Windows.Forms.SplitContainer splitContainer1;

		// Token: 0x0400038C RID: 908
		private global::System.Windows.Forms.ListView listView2;

		// Token: 0x0400038D RID: 909
		private global::System.Windows.Forms.ColumnHeader columnHeader2;

		// Token: 0x0400038E RID: 910
		private global::System.Windows.Forms.ColumnHeader columnHeader3;

		// Token: 0x0400038F RID: 911
		private global::System.Windows.Forms.ColumnHeader columnHeader4;

		// Token: 0x04000390 RID: 912
		private global::System.Windows.Forms.ColumnHeader columnHeader6;

		// Token: 0x04000391 RID: 913
		private global::System.Windows.Forms.ColumnHeader columnHeader9;

		// Token: 0x04000392 RID: 914
		private global::System.Windows.Forms.ColumnHeader columnHeader7;

		// Token: 0x04000393 RID: 915
		private global::System.Windows.Forms.ColumnHeader columnHeader8;

		// Token: 0x04000394 RID: 916
		private global::System.Windows.Forms.ColumnHeader columnHeader10;

		// Token: 0x04000395 RID: 917
		private global::System.Windows.Forms.ColumnHeader columnHeader11;

		// Token: 0x04000396 RID: 918
		private global::System.Windows.Forms.ColumnHeader columnHeader12;

		// Token: 0x04000397 RID: 919
		private global::System.Windows.Forms.ColumnHeader columnHeader14;

		// Token: 0x04000398 RID: 920
		private global::System.Windows.Forms.ColumnHeader columnHeader13;

		// Token: 0x04000399 RID: 921
		private global::System.Windows.Forms.ColumnHeader columnHeader15;

		// Token: 0x0400039A RID: 922
		private global::System.Windows.Forms.ColumnHeader columnHeader16;

		// Token: 0x0400039B RID: 923
		private global::System.Windows.Forms.ColumnHeader columnHeader17;

		// Token: 0x0400039C RID: 924
		private global::System.Windows.Forms.ColumnHeader columnHeader18;

		// Token: 0x0400039D RID: 925
		private global::System.Windows.Forms.ColumnHeader columnHeader19;
	}
}
