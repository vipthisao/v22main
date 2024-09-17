namespace RxjhServer
{
	// Token: 0x0200005F RID: 95
	public partial class FormCopyText : global::System.Windows.Forms.Form
	{
		// Token: 0x0600057D RID: 1405 RVA: 0x0003ACD8 File Offset: 0x00038ED8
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

		// Token: 0x0600057E RID: 1406 RVA: 0x0003AD14 File Offset: 0x00038F14
		private void InitializeComponent()
		{
			this.toolStrip2 = new global::System.Windows.Forms.ToolStrip();
			this.toolStripSeparator3 = new global::System.Windows.Forms.ToolStripSeparator();
			this.cboxColor = new global::System.Windows.Forms.CheckBox();
			this.richTextBox = new global::System.Windows.Forms.RichTextBox();
			this.GraphPanel = new global::RxjhServer.FlickerFreePanel();
			this.toolStrip2.SuspendLayout();
			base.SuspendLayout();
			this.toolStrip2.ImageScalingSize = new global::System.Drawing.Size(20, 20);
			this.toolStrip2.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[] { this.toolStripSeparator3 });
			this.toolStrip2.Location = new global::System.Drawing.Point(0, 0);
			this.toolStrip2.Name = "toolStrip2";
			this.toolStrip2.Size = new global::System.Drawing.Size(685, 25);
			this.toolStrip2.TabIndex = 17;
			this.toolStrip2.Text = "toolStrip2";
			this.toolStripSeparator3.Name = "toolStripSeparator3";
			this.toolStripSeparator3.Size = new global::System.Drawing.Size(6, 25);
			this.cboxColor.AutoSize = true;
			this.cboxColor.Location = new global::System.Drawing.Point(16, 4);
			this.cboxColor.Name = "cboxColor";
			this.cboxColor.Size = new global::System.Drawing.Size(84, 17);
			this.cboxColor.TabIndex = 19;
			this.cboxColor.Text = "Black Board";
			this.cboxColor.UseVisualStyleBackColor = true;
			this.cboxColor.CheckedChanged += new global::System.EventHandler(this.checkBox_ShowTextNew_CheckedChanged);
			this.richTextBox.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this.richTextBox.BackColor = global::System.Drawing.SystemColors.ControlLightLight;
			this.richTextBox.Font = new global::System.Drawing.Font("Lucida Console", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.richTextBox.ForeColor = global::System.Drawing.SystemColors.Window;
			this.richTextBox.HideSelection = false;
			this.richTextBox.Location = new global::System.Drawing.Point(0, 54);
			this.richTextBox.MaxLength = 1024000;
			this.richTextBox.Name = "richTextBox";
			this.richTextBox.ReadOnly = true;
			this.richTextBox.ScrollBars = global::System.Windows.Forms.RichTextBoxScrollBars.Horizontal;
			this.richTextBox.Size = new global::System.Drawing.Size(685, 367);
			this.richTextBox.TabIndex = 20;
			this.richTextBox.Text = "";
			this.richTextBox.WordWrap = false;
			this.richTextBox.TextChanged += new global::System.EventHandler(this.richTextBox_TextChanged);
			this.richTextBox.MouseEnter += new global::System.EventHandler(this.richTextBox_MouseEnter);
			this.richTextBox.MouseLeave += new global::System.EventHandler(this.richTextBox_MouseLeave);
			this.GraphPanel.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this.GraphPanel.BackColor = global::System.Drawing.Color.White;
			this.GraphPanel.BorderStyle = global::System.Windows.Forms.BorderStyle.Fixed3D;
			this.GraphPanel.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.GraphPanel.Location = new global::System.Drawing.Point(0, 28);
			this.GraphPanel.Name = "GraphPanel";
			this.GraphPanel.Size = new global::System.Drawing.Size(684, 29);
			this.GraphPanel.TabIndex = 21;
			this.GraphPanel.Paint += new global::System.Windows.Forms.PaintEventHandler(this.GraphPanel_Paint_new);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(685, 420);
			base.Controls.Add(this.GraphPanel);
			base.Controls.Add(this.richTextBox);
			base.Controls.Add(this.cboxColor);
			base.Controls.Add(this.toolStrip2);
			base.Name = "FormCopyText";
			this.Text = "FormCopyText";
			this.toolStrip2.ResumeLayout(false);
			this.toolStrip2.PerformLayout();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000381 RID: 897
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000382 RID: 898
		private global::System.Windows.Forms.ToolStrip toolStrip2;

		// Token: 0x04000383 RID: 899
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator3;

		// Token: 0x04000384 RID: 900
		private global::System.Windows.Forms.CheckBox cboxColor;

		// Token: 0x04000385 RID: 901
		private global::System.Windows.Forms.RichTextBox richTextBox;

		// Token: 0x04000386 RID: 902
		private global::RxjhServer.FlickerFreePanel GraphPanel;
	}
}
