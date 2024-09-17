namespace RxjhServer
{
	// Token: 0x020000DB RID: 219
	public partial class UserIdList : global::System.Windows.Forms.Form
	{
		// Token: 0x06001339 RID: 4921 RVA: 0x001B7E74 File Offset: 0x001B6074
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

		// Token: 0x0600133A RID: 4922 RVA: 0x001B7EB0 File Offset: 0x001B60B0
		private void InitializeComponent()
		{
            this.propertyGridNPC = new System.Windows.Forms.PropertyGrid();
            this.listView1 = new System.Windows.Forms.ListView();
            this.columnHeader5 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.SuspendLayout();
            // 
            // propertyGridNPC
            // 
            this.propertyGridNPC.Location = new System.Drawing.Point(313, 137);
            this.propertyGridNPC.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.propertyGridNPC.Name = "propertyGridNPC";
            this.propertyGridNPC.PropertySort = System.Windows.Forms.PropertySort.Categorized;
            this.propertyGridNPC.Size = new System.Drawing.Size(174, 64);
            this.propertyGridNPC.TabIndex = 7;
            // 
            // listView1
            // 
            this.listView1.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader5,
            this.columnHeader1});
            this.listView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listView1.ForeColor = System.Drawing.SystemColors.WindowText;
            this.listView1.FullRowSelect = true;
            this.listView1.GridLines = true;
            this.listView1.HideSelection = false;
            this.listView1.Location = new System.Drawing.Point(0, 0);
            this.listView1.Name = "listView1";
            this.listView1.Size = new System.Drawing.Size(378, 441);
            this.listView1.TabIndex = 8;
            this.listView1.UseCompatibleStateImageBehavior = false;
            this.listView1.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader5
            // 
            this.columnHeader5.Text = "Tên";
            this.columnHeader5.Width = 228;
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "SoLieu";
            this.columnHeader1.Width = 127;
            // 
            // UserIdList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(378, 441);
            this.Controls.Add(this.listView1);
            this.Controls.Add(this.propertyGridNPC);
            this.Name = "UserIdList";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "UserIdList";
            this.Load += new System.EventHandler(this.UserIdList_Load);
            this.ResumeLayout(false);

		}

		// Token: 0x04000C3C RID: 3132
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000C3D RID: 3133
		private global::System.Windows.Forms.PropertyGrid propertyGridNPC;

		// Token: 0x04000C3E RID: 3134
		private global::System.Windows.Forms.ListView listView1;

		// Token: 0x04000C3F RID: 3135
		private global::System.Windows.Forms.ColumnHeader columnHeader5;

		// Token: 0x04000C40 RID: 3136
		private global::System.Windows.Forms.ColumnHeader columnHeader1;
	}
}
