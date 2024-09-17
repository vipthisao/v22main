namespace RxjhServer
{
	// Token: 0x0200005A RID: 90
	public partial class Form2 : global::System.Windows.Forms.Form
	{
		// Token: 0x06000555 RID: 1365 RVA: 0x00034768 File Offset: 0x00032968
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

		// Token: 0x06000556 RID: 1366 RVA: 0x000347A4 File Offset: 0x000329A4
		private void InitializeComponent()
		{
			this.listView2 = new global::System.Windows.Forms.ListView();
			this.columnHeader2 = new global::System.Windows.Forms.ColumnHeader();
			this.columnHeader3 = new global::System.Windows.Forms.ColumnHeader();
			this.columnHeader4 = new global::System.Windows.Forms.ColumnHeader();
			this.columnHeader8 = new global::System.Windows.Forms.ColumnHeader();
			this.columnHeader10 = new global::System.Windows.Forms.ColumnHeader();
			this.columnHeader11 = new global::System.Windows.Forms.ColumnHeader();
			this.columnHeader12 = new global::System.Windows.Forms.ColumnHeader();
			this.columnHeader14 = new global::System.Windows.Forms.ColumnHeader();
			this.columnHeader13 = new global::System.Windows.Forms.ColumnHeader();
			this.columnHeader15 = new global::System.Windows.Forms.ColumnHeader();
			this.columnHeader16 = new global::System.Windows.Forms.ColumnHeader();
			this.columnHeader17 = new global::System.Windows.Forms.ColumnHeader();
			base.SuspendLayout();
			this.listView2.Columns.AddRange(new global::System.Windows.Forms.ColumnHeader[]
			{
				this.columnHeader2, this.columnHeader3, this.columnHeader4, this.columnHeader8, this.columnHeader10, this.columnHeader11, this.columnHeader12, this.columnHeader14, this.columnHeader13, this.columnHeader15,
				this.columnHeader16, this.columnHeader17
			});
			this.listView2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.listView2.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.listView2.FullRowSelect = true;
			this.listView2.GridLines = true;
			this.listView2.Location = new global::System.Drawing.Point(0, 0);
			this.listView2.Name = "listView2";
			this.listView2.Size = new global::System.Drawing.Size(769, 384);
			this.listView2.TabIndex = 3;
			this.listView2.UseCompatibleStateImageBehavior = false;
			this.listView2.View = global::System.Windows.Forms.View.Details;
			this.columnHeader2.Text = "全局ID";
			this.columnHeader2.Width = 65;
			this.columnHeader3.Text = "物品ID";
			this.columnHeader3.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.columnHeader3.Width = 79;
			this.columnHeader4.Text = "物品名";
			this.columnHeader4.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.columnHeader4.Width = 98;
			this.columnHeader8.Text = "地图";
			this.columnHeader8.Width = 42;
			this.columnHeader10.Text = "X";
			this.columnHeader10.Width = 61;
			this.columnHeader11.Text = "Y";
			this.columnHeader11.Width = 61;
			this.columnHeader12.Text = "属性0";
			this.columnHeader12.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.columnHeader14.Text = "属性1";
			this.columnHeader14.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.columnHeader13.Text = "属性2";
			this.columnHeader13.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.columnHeader15.Text = "属性3";
			this.columnHeader15.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.columnHeader16.Text = "属性4";
			this.columnHeader16.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.columnHeader17.Text = "优先";
			this.columnHeader17.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.columnHeader17.Width = 56;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 12f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(769, 384);
			base.Controls.Add(this.listView2);
			base.Name = "Form2";
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "地面物品";
			base.Load += new global::System.EventHandler(this.Form2_Load);
			base.ResumeLayout(false);
		}

		// Token: 0x04000305 RID: 773
		private global::System.ComponentModel.IContainer components;

		// Token: 0x04000306 RID: 774
		private global::System.Windows.Forms.ListView listView2;

		// Token: 0x04000307 RID: 775
		private global::System.Windows.Forms.ColumnHeader columnHeader2;

		// Token: 0x04000308 RID: 776
		private global::System.Windows.Forms.ColumnHeader columnHeader3;

		// Token: 0x04000309 RID: 777
		private global::System.Windows.Forms.ColumnHeader columnHeader4;

		// Token: 0x0400030A RID: 778
		private global::System.Windows.Forms.ColumnHeader columnHeader8;

		// Token: 0x0400030B RID: 779
		private global::System.Windows.Forms.ColumnHeader columnHeader10;

		// Token: 0x0400030C RID: 780
		private global::System.Windows.Forms.ColumnHeader columnHeader11;

		// Token: 0x0400030D RID: 781
		private global::System.Windows.Forms.ColumnHeader columnHeader12;

		// Token: 0x0400030E RID: 782
		private global::System.Windows.Forms.ColumnHeader columnHeader14;

		// Token: 0x0400030F RID: 783
		private global::System.Windows.Forms.ColumnHeader columnHeader13;

		// Token: 0x04000310 RID: 784
		private global::System.Windows.Forms.ColumnHeader columnHeader15;

		// Token: 0x04000311 RID: 785
		private global::System.Windows.Forms.ColumnHeader columnHeader16;

		// Token: 0x04000312 RID: 786
		private global::System.Windows.Forms.ColumnHeader columnHeader17;
	}
}
