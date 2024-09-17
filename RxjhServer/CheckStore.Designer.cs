
namespace RxjhServer
{
	// Token: 0x0200003F RID: 63
	public partial class CheckStore : global::System.Windows.Forms.Form
	{
		// Token: 0x060003A2 RID: 930 RVA: 0x0001EF3C File Offset: 0x0001D13C
		protected override void Dispose(bool disposing)
		{
			bool flag = disposing && this.components != null;
			if (flag)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060003A3 RID: 931 RVA: 0x0001EF74 File Offset: 0x0001D174
		private void InitializeComponent()
		{
			this.pictureBox1 = new global::System.Windows.Forms.PictureBox();
			this.picboxWarehouse = new global::System.Windows.Forms.PictureBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.btnSubmit = new global::System.Windows.Forms.Button();
			this.txtUsername = new global::System.Windows.Forms.TextBox();
			this.button1 = new global::System.Windows.Forms.Button();
			((global::System.ComponentModel.ISupportInitialize)this.pictureBox1).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.picboxWarehouse).BeginInit();
			base.SuspendLayout();
			//this.pictureBox1.Image = global::Properties.Resources.npc_window_store02;
			this.pictureBox1.Location = new global::System.Drawing.Point(399, 15);
			this.pictureBox1.Margin = new global::System.Windows.Forms.Padding(4, 4, 4, 4);
			this.pictureBox1.Name = "pictureBox1";
			this.pictureBox1.Size = new global::System.Drawing.Size(375, 594);
			this.pictureBox1.TabIndex = 1;
			this.pictureBox1.TabStop = false;
		//	this.picboxWarehouse.Image = global::Properties.Resources.npc_window_store01;
			this.picboxWarehouse.Location = new global::System.Drawing.Point(16, 15);
			this.picboxWarehouse.Margin = new global::System.Windows.Forms.Padding(4, 4, 4, 4);
			this.picboxWarehouse.Name = "picboxWarehouse";
			this.picboxWarehouse.Size = new global::System.Drawing.Size(375, 594);
			this.picboxWarehouse.TabIndex = 0;
			this.picboxWarehouse.TabStop = false;
			this.label1.AutoSize = true;
			this.label1.Location = new global::System.Drawing.Point(796, 39);
			this.label1.Margin = new global::System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(91, 17);
			this.label1.TabIndex = 2;
			this.label1.Text = "User Name : ";
			this.btnSubmit.Location = new global::System.Drawing.Point(799, 90);
			this.btnSubmit.Margin = new global::System.Windows.Forms.Padding(4);
			this.btnSubmit.Name = "btnSubmit";
			this.btnSubmit.Size = new global::System.Drawing.Size(100, 28);
			this.btnSubmit.TabIndex = 61;
			this.btnSubmit.Text = "Kho\u0301a";
			this.btnSubmit.UseVisualStyleBackColor = true;
			this.btnSubmit.Click += new global::System.EventHandler(this.btnSubmit_Click);
			this.txtUsername.Location = new global::System.Drawing.Point(799, 60);
			this.txtUsername.Margin = new global::System.Windows.Forms.Padding(4);
			this.txtUsername.MaxLength = 32;
			this.txtUsername.Name = "txtUsername";
			this.txtUsername.Size = new global::System.Drawing.Size(129, 22);
			this.txtUsername.TabIndex = 60;
			this.button1.BackColor = global::System.Drawing.SystemColors.ActiveCaption;
			this.button1.Location = new global::System.Drawing.Point(799, 136);
			this.button1.Margin = new global::System.Windows.Forms.Padding(4);
			this.button1.Name = "button1";
			this.button1.Size = new global::System.Drawing.Size(100, 28);
			this.button1.TabIndex = 67;
			this.button1.Text = "Reload";
			this.button1.UseVisualStyleBackColor = false;
			this.button1.Click += new global::System.EventHandler(this.button1_Click);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(8f, 16f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(938, 617);
			base.Controls.Add(this.button1);
			base.Controls.Add(this.btnSubmit);
			base.Controls.Add(this.txtUsername);
			base.Controls.Add(this.label1);
			base.Controls.Add(this.pictureBox1);
			base.Controls.Add(this.picboxWarehouse);
			base.Margin = new global::System.Windows.Forms.Padding(4, 4, 4, 4);
			base.Name = "CheckStore";
			this.Text = "CheckStore";
			base.Load += new global::System.EventHandler(this.CheckStore_Load);
			((global::System.ComponentModel.ISupportInitialize)this.pictureBox1).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.picboxWarehouse).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000183 RID: 387
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000184 RID: 388
		private global::System.Windows.Forms.PictureBox picboxWarehouse;

		// Token: 0x04000185 RID: 389
		private global::System.Windows.Forms.PictureBox pictureBox1;

		// Token: 0x04000186 RID: 390
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04000187 RID: 391
		private global::System.Windows.Forms.Button btnSubmit;

		// Token: 0x04000188 RID: 392
		private global::System.Windows.Forms.TextBox txtUsername;

		// Token: 0x04000189 RID: 393
		private global::System.Windows.Forms.Button button1;
	}
}
