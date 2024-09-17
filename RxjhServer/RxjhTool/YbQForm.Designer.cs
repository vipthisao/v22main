namespace RxjhTool
{
	// Token: 0x0200002E RID: 46
	public partial class YbQForm : global::System.Windows.Forms.Form
	{
		// Token: 0x06000236 RID: 566 RVA: 0x00015DBC File Offset: 0x00013FBC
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

		// Token: 0x06000237 RID: 567 RVA: 0x00015DF8 File Offset: 0x00013FF8
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			this.menuStrip1 = new global::System.Windows.Forms.MenuStrip();
			this.文件ToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.打开YbqcfgToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.SaveYbqcfgToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.入库ToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.statusStrip1 = new global::System.Windows.Forms.StatusStrip();
			this.toolStripStatusLabel1 = new global::System.Windows.Forms.ToolStripStatusLabel();
			this.splitContainer1 = new global::System.Windows.Forms.SplitContainer();
			this.listView = new global::System.Windows.Forms.ListView();
			this.columnHeader1 = new global::System.Windows.Forms.ColumnHeader();
			this.columnHeader2 = new global::System.Windows.Forms.ColumnHeader();
			this.contextMenuStrip1 = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.生成NhiemVuScriptToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.propertyGrid1 = new global::System.Windows.Forms.PropertyGrid();
			this.menuStrip1.SuspendLayout();
			this.statusStrip1.SuspendLayout();
			this.splitContainer1.Panel1.SuspendLayout();
			this.splitContainer1.Panel2.SuspendLayout();
			this.splitContainer1.SuspendLayout();
			this.contextMenuStrip1.SuspendLayout();
			base.SuspendLayout();
			this.menuStrip1.ImageScalingSize = new global::System.Drawing.Size(20, 20);
			this.menuStrip1.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[] { this.文件ToolStripMenuItem });
			this.menuStrip1.Location = new global::System.Drawing.Point(0, 0);
			this.menuStrip1.Name = "menuStrip1";
			this.menuStrip1.Size = new global::System.Drawing.Size(940, 30);
			this.menuStrip1.TabIndex = 0;
			this.menuStrip1.Text = "menuStrip1";
			this.文件ToolStripMenuItem.DropDownItems.AddRange(new global::System.Windows.Forms.ToolStripItem[] { this.打开YbqcfgToolStripMenuItem, this.SaveYbqcfgToolStripMenuItem, this.入库ToolStripMenuItem });
			this.文件ToolStripMenuItem.Name = "文件ToolStripMenuItem";
			this.文件ToolStripMenuItem.Size = new global::System.Drawing.Size(53, 26);
			this.文件ToolStripMenuItem.Text = "文件";
			this.打开YbqcfgToolStripMenuItem.Name = "打开YbqcfgToolStripMenuItem";
			this.打开YbqcfgToolStripMenuItem.Size = new global::System.Drawing.Size(122, 26);
			this.打开YbqcfgToolStripMenuItem.Text = "打开";
			this.打开YbqcfgToolStripMenuItem.Click += new global::System.EventHandler(this.打开YbqcfgToolStripMenuItem_Click);
			this.SaveYbqcfgToolStripMenuItem.Name = "SaveYbqcfgToolStripMenuItem";
			this.SaveYbqcfgToolStripMenuItem.Size = new global::System.Drawing.Size(122, 26);
			this.SaveYbqcfgToolStripMenuItem.Text = "Save";
			this.SaveYbqcfgToolStripMenuItem.Click += new global::System.EventHandler(this.SaveYbqcfgToolStripMenuItem_Click);
			this.入库ToolStripMenuItem.Name = "入库ToolStripMenuItem";
			this.入库ToolStripMenuItem.Size = new global::System.Drawing.Size(122, 26);
			this.入库ToolStripMenuItem.Text = "入库";
			this.入库ToolStripMenuItem.Click += new global::System.EventHandler(this.入库ToolStripMenuItem_Click);
			this.statusStrip1.ImageScalingSize = new global::System.Drawing.Size(20, 20);
			this.statusStrip1.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[] { this.toolStripStatusLabel1 });
			this.statusStrip1.Location = new global::System.Drawing.Point(0, 592);
			this.statusStrip1.Name = "statusStrip1";
			this.statusStrip1.Padding = new global::System.Windows.Forms.Padding(1, 0, 19, 0);
			this.statusStrip1.Size = new global::System.Drawing.Size(940, 26);
			this.statusStrip1.TabIndex = 1;
			this.statusStrip1.Text = "statusStrip1";
			this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
			this.toolStripStatusLabel1.Size = new global::System.Drawing.Size(167, 20);
			this.toolStripStatusLabel1.Text = "toolStripStatusLabel1";
			this.splitContainer1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer1.Location = new global::System.Drawing.Point(0, 30);
			this.splitContainer1.Margin = new global::System.Windows.Forms.Padding(4, 4, 4, 4);
			this.splitContainer1.Name = "splitContainer1";
			this.splitContainer1.Panel1.Controls.Add(this.listView);
			this.splitContainer1.Panel2.Controls.Add(this.propertyGrid1);
			this.splitContainer1.Size = new global::System.Drawing.Size(940, 562);
			this.splitContainer1.SplitterDistance = 374;
			this.splitContainer1.SplitterWidth = 5;
			this.splitContainer1.TabIndex = 2;
			this.listView.Columns.AddRange(new global::System.Windows.Forms.ColumnHeader[] { this.columnHeader1, this.columnHeader2 });
			this.listView.ContextMenuStrip = this.contextMenuStrip1;
			this.listView.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.listView.FullRowSelect = true;
			this.listView.GridLines = true;
			this.listView.HideSelection = false;
			this.listView.Location = new global::System.Drawing.Point(0, 0);
			this.listView.Margin = new global::System.Windows.Forms.Padding(4, 4, 4, 4);
			this.listView.Name = "listView";
			this.listView.Size = new global::System.Drawing.Size(374, 562);
			this.listView.TabIndex = 5;
			this.listView.UseCompatibleStateImageBehavior = false;
			this.listView.View = global::System.Windows.Forms.View.Details;
			this.listView.SelectedIndexChanged += new global::System.EventHandler(this.listView_SelectedIndexChanged);
			this.listView.DoubleClick += new global::System.EventHandler(this.listView_DoubleClick);
			this.columnHeader1.Text = "NhiemVuID";
			this.columnHeader1.Width = 48;
			this.columnHeader2.Text = "NhiemVu_Ten";
			this.columnHeader2.Width = 140;
			this.contextMenuStrip1.ImageScalingSize = new global::System.Drawing.Size(20, 20);
			this.contextMenuStrip1.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[] { this.生成NhiemVuScriptToolStripMenuItem });
			this.contextMenuStrip1.Name = "contextMenuStrip1";
			this.contextMenuStrip1.Size = new global::System.Drawing.Size(139, 28);
			this.生成NhiemVuScriptToolStripMenuItem.Name = "生成NhiemVuScriptToolStripMenuItem";
			this.生成NhiemVuScriptToolStripMenuItem.Size = new global::System.Drawing.Size(138, 24);
			this.生成NhiemVuScriptToolStripMenuItem.Text = "编辑NhiemVu";
			this.生成NhiemVuScriptToolStripMenuItem.Click += new global::System.EventHandler(this.编辑NhiemVuToolStripMenuItem_Click);
			this.propertyGrid1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.propertyGrid1.Location = new global::System.Drawing.Point(0, 0);
			this.propertyGrid1.Margin = new global::System.Windows.Forms.Padding(4, 4, 4, 4);
			this.propertyGrid1.Name = "propertyGrid1";
			this.propertyGrid1.Size = new global::System.Drawing.Size(561, 562);
			this.propertyGrid1.TabIndex = 0;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(8f, 15f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(940, 618);
			base.Controls.Add(this.splitContainer1);
			base.Controls.Add(this.statusStrip1);
			base.Controls.Add(this.menuStrip1);
			base.MainMenuStrip = this.menuStrip1;
			base.Margin = new global::System.Windows.Forms.Padding(4, 4, 4, 4);
			base.Name = "YbQForm";
			this.Text = "YBQ编辑器";
			base.Load += new global::System.EventHandler(this.Form1_Load);
			this.menuStrip1.ResumeLayout(false);
			this.menuStrip1.PerformLayout();
			this.statusStrip1.ResumeLayout(false);
			this.statusStrip1.PerformLayout();
			this.splitContainer1.Panel1.ResumeLayout(false);
			this.splitContainer1.Panel2.ResumeLayout(false);
			this.splitContainer1.ResumeLayout(false);
			this.contextMenuStrip1.ResumeLayout(false);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x040000DA RID: 218
		private global::System.ComponentModel.IContainer components;

		// Token: 0x040000DB RID: 219
		private global::System.Windows.Forms.MenuStrip menuStrip1;

		// Token: 0x040000DC RID: 220
		private global::System.Windows.Forms.ToolStripMenuItem 文件ToolStripMenuItem;

		// Token: 0x040000DD RID: 221
		private global::System.Windows.Forms.ToolStripMenuItem 打开YbqcfgToolStripMenuItem;

		// Token: 0x040000DE RID: 222
		private global::System.Windows.Forms.ToolStripMenuItem SaveYbqcfgToolStripMenuItem;

		// Token: 0x040000DF RID: 223
		private global::System.Windows.Forms.StatusStrip statusStrip1;

		// Token: 0x040000E0 RID: 224
		private global::System.Windows.Forms.SplitContainer splitContainer1;

		// Token: 0x040000E1 RID: 225
		private global::System.Windows.Forms.ListView listView;

		// Token: 0x040000E2 RID: 226
		private global::System.Windows.Forms.ColumnHeader columnHeader1;

		// Token: 0x040000E3 RID: 227
		private global::System.Windows.Forms.ColumnHeader columnHeader2;

		// Token: 0x040000E4 RID: 228
		private global::System.Windows.Forms.PropertyGrid propertyGrid1;

		// Token: 0x040000E5 RID: 229
		private global::System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;

		// Token: 0x040000E6 RID: 230
		private global::System.Windows.Forms.ContextMenuStrip contextMenuStrip1;

		// Token: 0x040000E7 RID: 231
		private global::System.Windows.Forms.ToolStripMenuItem 生成NhiemVuScriptToolStripMenuItem;

		// Token: 0x040000E8 RID: 232
		private global::System.Windows.Forms.ToolStripMenuItem 入库ToolStripMenuItem;
	}
}
