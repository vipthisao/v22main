namespace RxjhServer
{
	// Token: 0x020000DC RID: 220
	public partial class UserList : global::System.Windows.Forms.Form
	{
		// Token: 0x0600133C RID: 4924 RVA: 0x001B811C File Offset: 0x001B631C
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

		// Token: 0x0600133D RID: 4925 RVA: 0x001B8158 File Offset: 0x001B6358
		private void InitializeComponent()
		{
            this.listView1 = new System.Windows.Forms.ListView();
            this.columnHeader5 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader9 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader4 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader18 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader19 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader6 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader7 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader8 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader10 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader14 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader11 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader15 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader13 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader12 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader16 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader17 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.contextMenu1 = new System.Windows.Forms.ContextMenu();
            this.menuItem1 = new System.Windows.Forms.MenuItem();
            this.menuItem2 = new System.Windows.Forms.MenuItem();
            this.menuItem3 = new System.Windows.Forms.MenuItem();
            this.menuItem4 = new System.Windows.Forms.MenuItem();
            this.menuItem7 = new System.Windows.Forms.MenuItem();
            this.menuItem8 = new System.Windows.Forms.MenuItem();
            this.menuItem9 = new System.Windows.Forms.MenuItem();
            this.menuItem10 = new System.Windows.Forms.MenuItem();
            this.menuItem11 = new System.Windows.Forms.MenuItem();
            this.menuItem5 = new System.Windows.Forms.MenuItem();
            this.menuItem6 = new System.Windows.Forms.MenuItem();
            this.SuspendLayout();
            // 
            // listView1
            // 
            this.listView1.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader5,
            this.columnHeader1,
            this.columnHeader2,
            this.columnHeader3,
            this.columnHeader9,
            this.columnHeader4,
            this.columnHeader18,
            this.columnHeader19,
            this.columnHeader6,
            this.columnHeader7,
            this.columnHeader8,
            this.columnHeader10,
            this.columnHeader14,
            this.columnHeader11,
            this.columnHeader15,
            this.columnHeader13,
            this.columnHeader12,
            this.columnHeader16,
            this.columnHeader17});
            this.listView1.ContextMenu = this.contextMenu1;
            this.listView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listView1.ForeColor = System.Drawing.SystemColors.WindowText;
            this.listView1.FullRowSelect = true;
            this.listView1.GridLines = true;
            this.listView1.HideSelection = false;
            this.listView1.Location = new System.Drawing.Point(0, 0);
            this.listView1.Name = "listView1";
            this.listView1.Size = new System.Drawing.Size(1036, 372);
            this.listView1.TabIndex = 1;
            this.listView1.UseCompatibleStateImageBehavior = false;
            this.listView1.View = System.Windows.Forms.View.Details;
            this.listView1.SelectedIndexChanged += new System.EventHandler(this.listView1_SelectedIndexChanged);
            // 
            // columnHeader5
            // 
            this.columnHeader5.Text = "Serial";
            this.columnHeader5.Width = 80;
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "ID";
            this.columnHeader1.Width = 84;
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "DanhTu";
            this.columnHeader2.Width = 106;
            // 
            // columnHeader3
            // 
            this.columnHeader3.Text = "DangCap";
            this.columnHeader3.Width = 93;
            // 
            // columnHeader9
            // 
            this.columnHeader9.Text = "HP";
            this.columnHeader9.Width = 77;
            // 
            // columnHeader4
            // 
            this.columnHeader4.Text = "IP";
            this.columnHeader4.Width = 113;
            // 
            // columnHeader18
            // 
            this.columnHeader18.Text = "BindAccount";
            this.columnHeader18.Width = 113;
            // 
            // columnHeader19
            // 
            this.columnHeader19.Text = "TreoMay";
            this.columnHeader19.Width = 42;
            // 
            // columnHeader6
            // 
            this.columnHeader6.Text = "BanDo";
            this.columnHeader6.Width = 45;
            // 
            // columnHeader7
            // 
            this.columnHeader7.Text = "X";
            this.columnHeader7.Width = 61;
            // 
            // columnHeader8
            // 
            this.columnHeader8.Text = "Y";
            this.columnHeader8.Width = 61;
            // 
            // columnHeader10
            // 
            this.columnHeader10.Text = "Attack";
            this.columnHeader10.Width = 36;
            // 
            // columnHeader14
            // 
            this.columnHeader14.Text = "Attack";
            this.columnHeader14.Width = 41;
            // 
            // columnHeader11
            // 
            this.columnHeader11.Text = "Defend";
            this.columnHeader11.Width = 37;
            // 
            // columnHeader15
            // 
            this.columnHeader15.Text = "Anti";
            this.columnHeader15.Width = 39;
            // 
            // columnHeader13
            // 
            this.columnHeader13.Text = "Air";
            this.columnHeader13.Width = 39;
            // 
            // columnHeader12
            // 
            this.columnHeader12.Text = "ping";
            this.columnHeader12.Width = 39;
            // 
            // columnHeader16
            // 
            this.columnHeader16.Text = "Offen";
            this.columnHeader16.Width = 39;
            // 
            // columnHeader17
            // 
            this.columnHeader17.Text = "Anti-strong";
            this.columnHeader17.Width = 37;
            // 
            // contextMenu1
            // 
            this.contextMenu1.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.menuItem1,
            this.menuItem2,
            this.menuItem3,
            this.menuItem4,
            this.menuItem5,
            this.menuItem6});
            // 
            // menuItem1
            // 
            this.menuItem1.Index = 0;
            this.menuItem1.Text = "Đuổi người";
            this.menuItem1.Click += new System.EventHandler(this.menuItem1_Click);
            // 
            // menuItem2
            // 
            this.menuItem2.Index = 1;
            this.menuItem2.Text = "Đuổi người theo ID";
            this.menuItem2.Click += new System.EventHandler(this.menuItem2_Click);
            // 
            // menuItem3
            // 
            this.menuItem3.Index = 2;
            this.menuItem3.Text = "Chặn IP";
            this.menuItem3.Click += new System.EventHandler(this.menuItem3_Click);
            // 
            // menuItem4
            // 
            this.menuItem4.Index = 3;
            this.menuItem4.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
this.menuItem7,
this.menuItem8,
this.menuItem9,
this.menuItem10,
this.menuItem11});
            this.menuItem4.Text = "Khóa ID";
            // 
            // menuItem7
            // 
            this.menuItem7.Index = 0;
            this.menuItem7.Text = "Khoá 1 ngày";
            this.menuItem7.Click += new System.EventHandler(this.menuItem7_Click);
            // 
            // menuItem8
            // 
            this.menuItem8.Index = 1;
            this.menuItem8.Text = "Khoá 3 ngày";
            this.menuItem8.Click += new System.EventHandler(this.menuItem8_Click);
            // 
            // menuItem9
            // 
            this.menuItem9.Index = 2;
            this.menuItem9.Text = "Khoá 7 ngày";
            this.menuItem9.Click += new System.EventHandler(this.menuItem9_Click);
            // 
            // menuItem10
            // 
            this.menuItem10.Index = 3;
            this.menuItem10.Text = "Khoá 1 tháng";
            this.menuItem10.Click += new System.EventHandler(this.menuItem10_Click);
            // 
            // menuItem11
            // 
            this.menuItem11.Index = 4;
            this.menuItem11.Text = " Khoá Vĩnh viễn";
            this.menuItem11.Click += new System.EventHandler(this.menuItem11_Click);
            // 
            // menuItem5
            // 
            this.menuItem5.Index = 4;
            this.menuItem5.Text = "Tra cứu Số liệu";
            this.menuItem5.Click += new System.EventHandler(this.menuItem5_Click);
            // 
            // menuItem6
            // 
            this.menuItem6.Index = 5;
            this.menuItem6.Text = "Bỏ khoá ID";
            this.menuItem6.Click += new System.EventHandler(this.menuItem6_Click);

            // 
            // UserList
            // 
            this.AutoScaleBaseSize = new System.Drawing.Size(5, 13);
            this.ClientSize = new System.Drawing.Size(1036, 372);
            this.Controls.Add(this.listView1);
            this.Name = "UserList";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "UserList";
            this.Load += new System.EventHandler(this.UserList_Load);
            this.ResumeLayout(false);

		}

		// Token: 0x04000C41 RID: 3137
		private global::System.Windows.Forms.ListView listView1;

		// Token: 0x04000C42 RID: 3138
		private global::System.Windows.Forms.ColumnHeader columnHeader1;

		// Token: 0x04000C43 RID: 3139
		private global::System.Windows.Forms.ColumnHeader columnHeader2;

		// Token: 0x04000C44 RID: 3140
		private global::System.Windows.Forms.ColumnHeader columnHeader3;

		// Token: 0x04000C45 RID: 3141
		private global::System.Windows.Forms.ColumnHeader columnHeader4;

		// Token: 0x04000C46 RID: 3142
		private global::System.Windows.Forms.ColumnHeader columnHeader5;

		// Token: 0x04000C47 RID: 3143
		private global::System.Windows.Forms.ColumnHeader columnHeader6;

		// Token: 0x04000C48 RID: 3144
		private global::System.Windows.Forms.ColumnHeader columnHeader7;

		// Token: 0x04000C49 RID: 3145
		private global::System.Windows.Forms.ColumnHeader columnHeader8;

		// Token: 0x04000C4A RID: 3146
		private global::System.Windows.Forms.ColumnHeader columnHeader9;

		// Token: 0x04000C4B RID: 3147
		private global::System.Windows.Forms.ColumnHeader columnHeader10;

		// Token: 0x04000C4C RID: 3148
		private global::System.Windows.Forms.ColumnHeader columnHeader11;

		// Token: 0x04000C4D RID: 3149
		private global::System.Windows.Forms.ColumnHeader columnHeader12;

		// Token: 0x04000C4E RID: 3150
		private global::System.Windows.Forms.ColumnHeader columnHeader13;

		// Token: 0x04000C4F RID: 3151
		private global::System.Windows.Forms.ColumnHeader columnHeader14;

		// Token: 0x04000C50 RID: 3152
		private global::System.Windows.Forms.ColumnHeader columnHeader15;

		// Token: 0x04000C51 RID: 3153
		private global::System.Windows.Forms.ColumnHeader columnHeader16;

		// Token: 0x04000C52 RID: 3154
		private global::System.Windows.Forms.ColumnHeader columnHeader17;

		// Token: 0x04000C53 RID: 3155
		private global::System.Windows.Forms.ColumnHeader columnHeader18;

		// Token: 0x04000C54 RID: 3156
		private global::System.Windows.Forms.ContextMenu contextMenu1;

		// Token: 0x04000C55 RID: 3157
		private global::System.Windows.Forms.MenuItem menuItem1;

		// Token: 0x04000C56 RID: 3158
		private global::System.Windows.Forms.MenuItem menuItem2;

		// Token: 0x04000C57 RID: 3159
		private global::System.Windows.Forms.MenuItem menuItem3;

		// Token: 0x04000C58 RID: 3160
		private global::System.Windows.Forms.MenuItem menuItem4;

		// Token: 0x04000C59 RID: 3161
		private global::System.Windows.Forms.MenuItem menuItem5;

		// Token: 0x04000C5A RID: 3162
		private global::System.Windows.Forms.ColumnHeader columnHeader19;

		// Token: 0x04000C5B RID: 3163
		private global::System.Windows.Forms.MenuItem menuItem6;

		// Token: 0x04000C5C RID: 3164
		private global::System.Windows.Forms.MenuItem menuItem7;

		// Token: 0x04000C5D RID: 3165
		private global::System.Windows.Forms.MenuItem menuItem8;

		// Token: 0x04000C5E RID: 3166
		private global::System.Windows.Forms.MenuItem menuItem9;

		// Token: 0x04000C5F RID: 3167
		private global::System.Windows.Forms.MenuItem menuItem10;

		// Token: 0x04000C60 RID: 3168
		private global::System.Windows.Forms.MenuItem menuItem11;

		// Token: 0x04000C61 RID: 3169
		private global::System.ComponentModel.Container components = null;
	}
}
