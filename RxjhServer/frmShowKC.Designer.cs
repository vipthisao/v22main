namespace RxjhServer
{
	// Token: 0x02000062 RID: 98
	public partial class frmShowKC : global::System.Windows.Forms.Form
	{
		// Token: 0x060005DB RID: 1499 RVA: 0x00049664 File Offset: 0x00047864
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

		// Token: 0x060005DC RID: 1500 RVA: 0x000496A0 File Offset: 0x000478A0
		private void InitializeComponent()
		{
			this.grvData = new global::System.Windows.Forms.DataGridView();
			this.groupBox1 = new global::System.Windows.Forms.GroupBox();
			this.txtSearch = new global::System.Windows.Forms.TextBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.btnSearch = new global::System.Windows.Forms.Button();
			((global::System.ComponentModel.ISupportInitialize)this.grvData).BeginInit();
			this.groupBox1.SuspendLayout();
			base.SuspendLayout();
			this.grvData.BackgroundColor = global::System.Drawing.Color.White;
			this.grvData.ColumnHeadersHeightSizeMode = global::System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.grvData.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.grvData.Location = new global::System.Drawing.Point(0, 66);
			this.grvData.Name = "grvData";
			this.grvData.Size = new global::System.Drawing.Size(712, 337);
			this.grvData.TabIndex = 0;
			this.groupBox1.Controls.Add(this.btnSearch);
			this.groupBox1.Controls.Add(this.label1);
			this.groupBox1.Controls.Add(this.txtSearch);
			this.groupBox1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.groupBox1.Location = new global::System.Drawing.Point(0, 0);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new global::System.Drawing.Size(712, 60);
			this.groupBox1.TabIndex = 1;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "Tìm kiếm";
			this.txtSearch.Location = new global::System.Drawing.Point(132, 19);
			this.txtSearch.Name = "txtSearch";
			this.txtSearch.Size = new global::System.Drawing.Size(206, 20);
			this.txtSearch.TabIndex = 0;
			this.label1.AutoSize = true;
			this.label1.Location = new global::System.Drawing.Point(59, 22);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(67, 13);
			this.label1.TabIndex = 1;
			this.label1.Text = "Tên kĩ năng";
			this.btnSearch.Location = new global::System.Drawing.Point(358, 17);
			this.btnSearch.Name = "btnSearch";
			this.btnSearch.Size = new global::System.Drawing.Size(75, 23);
			this.btnSearch.TabIndex = 2;
			this.btnSearch.Text = "Tìm kiếm";
			this.btnSearch.UseVisualStyleBackColor = true;
			this.btnSearch.Click += new global::System.EventHandler(this.btnSearch_Click);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(712, 403);
			base.Controls.Add(this.groupBox1);
			base.Controls.Add(this.grvData);
			base.Name = "frmShowKC";
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Danh sách khí công";
			base.Load += new global::System.EventHandler(this.frmShowKC_Load);
			((global::System.ComponentModel.ISupportInitialize)this.grvData).EndInit();
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x0400043E RID: 1086
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x0400043F RID: 1087
		private global::System.Windows.Forms.DataGridView grvData;

		// Token: 0x04000440 RID: 1088
		private global::System.Windows.Forms.GroupBox groupBox1;

		// Token: 0x04000441 RID: 1089
		private global::System.Windows.Forms.TextBox txtSearch;

		// Token: 0x04000442 RID: 1090
		private global::System.Windows.Forms.Button btnSearch;

		// Token: 0x04000443 RID: 1091
		private global::System.Windows.Forms.Label label1;
	}
}
