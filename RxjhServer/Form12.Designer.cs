namespace RxjhServer
{
	// Token: 0x02000059 RID: 89
	public partial class Form12 : global::System.Windows.Forms.Form
	{
		// Token: 0x0600054B RID: 1355 RVA: 0x00032FF4 File Offset: 0x000311F4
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

		// Token: 0x0600054C RID: 1356 RVA: 0x00033030 File Offset: 0x00031230
		private void InitializeComponent()
		{
			this.comboBox2 = new global::System.Windows.Forms.ComboBox();
			this.label20 = new global::System.Windows.Forms.Label();
			this.comboBox1 = new global::System.Windows.Forms.ComboBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.button1 = new global::System.Windows.Forms.Button();
			this.button2 = new global::System.Windows.Forms.Button();
			this.textBox1 = new global::System.Windows.Forms.TextBox();
			this.label2 = new global::System.Windows.Forms.Label();
			this.label3 = new global::System.Windows.Forms.Label();
			this.textBox2 = new global::System.Windows.Forms.TextBox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.textBox3 = new global::System.Windows.Forms.TextBox();
			this.label5 = new global::System.Windows.Forms.Label();
			this.textBox4 = new global::System.Windows.Forms.TextBox();
			this.label6 = new global::System.Windows.Forms.Label();
			base.SuspendLayout();
			this.comboBox2.FormattingEnabled = true;
			this.comboBox2.Location = new global::System.Drawing.Point(77, 12);
			this.comboBox2.Name = "comboBox2";
			this.comboBox2.Size = new global::System.Drawing.Size(184, 20);
			this.comboBox2.TabIndex = 37;
			this.comboBox2.SelectedIndexChanged += new global::System.EventHandler(this.comboBox2_SelectedIndexChanged);
			this.label20.AutoSize = true;
			this.label20.Location = new global::System.Drawing.Point(12, 55);
			this.label20.Name = "label20";
			this.label20.Size = new global::System.Drawing.Size(59, 12);
			this.label20.TabIndex = 38;
			this.label20.Text = "怪物选择:";
			this.comboBox1.FormattingEnabled = true;
			this.comboBox1.Location = new global::System.Drawing.Point(77, 52);
			this.comboBox1.Name = "comboBox1";
			this.comboBox1.Size = new global::System.Drawing.Size(184, 20);
			this.comboBox1.TabIndex = 39;
			this.comboBox1.SelectedIndexChanged += new global::System.EventHandler(this.comboBox1_SelectedIndexChanged);
			this.label1.AutoSize = true;
			this.label1.Location = new global::System.Drawing.Point(12, 15);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(59, 12);
			this.label1.TabIndex = 40;
			this.label1.Text = "地图选择:";
			this.button1.Location = new global::System.Drawing.Point(77, 240);
			this.button1.Name = "button1";
			this.button1.Size = new global::System.Drawing.Size(75, 23);
			this.button1.TabIndex = 41;
			this.button1.Text = "固定刷怪";
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new global::System.EventHandler(this.button1_Click);
			this.button2.Location = new global::System.Drawing.Point(186, 240);
			this.button2.Name = "button2";
			this.button2.Size = new global::System.Drawing.Size(75, 23);
			this.button2.TabIndex = 42;
			this.button2.Text = "批量刷怪";
			this.button2.UseVisualStyleBackColor = true;
			this.button2.Click += new global::System.EventHandler(this.button2_Click);
			this.textBox1.Location = new global::System.Drawing.Point(77, 91);
			this.textBox1.Name = "textBox1";
			this.textBox1.Size = new global::System.Drawing.Size(184, 21);
			this.textBox1.TabIndex = 43;
			this.label2.AutoSize = true;
			this.label2.Location = new global::System.Drawing.Point(30, 94);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(41, 12);
			this.label2.TabIndex = 44;
			this.label2.Text = "坐标X:";
			this.label3.AutoSize = true;
			this.label3.Location = new global::System.Drawing.Point(30, 130);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(41, 12);
			this.label3.TabIndex = 46;
			this.label3.Text = "坐标Y:";
			this.textBox2.Location = new global::System.Drawing.Point(77, 127);
			this.textBox2.Name = "textBox2";
			this.textBox2.Size = new global::System.Drawing.Size(184, 21);
			this.textBox2.TabIndex = 45;
			this.label4.AutoSize = true;
			this.label4.Location = new global::System.Drawing.Point(36, 164);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(35, 12);
			this.label4.TabIndex = 48;
			this.label4.Text = "范围:";
			this.textBox3.Location = new global::System.Drawing.Point(77, 161);
			this.textBox3.Name = "textBox3";
			this.textBox3.Size = new global::System.Drawing.Size(184, 21);
			this.textBox3.TabIndex = 47;
			this.label5.AutoSize = true;
			this.label5.Location = new global::System.Drawing.Point(36, 201);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(35, 12);
			this.label5.TabIndex = 50;
			this.label5.Text = "数量:";
			this.textBox4.Location = new global::System.Drawing.Point(77, 198);
			this.textBox4.Name = "textBox4";
			this.textBox4.Size = new global::System.Drawing.Size(184, 21);
			this.textBox4.TabIndex = 49;
			this.label6.AutoSize = true;
			this.label6.ForeColor = global::System.Drawing.Color.Red;
			this.label6.Location = new global::System.Drawing.Point(52, 284);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(209, 12);
			this.label6.TabIndex = 52;
			this.label6.Text = "说明：固定刷怪/NPC不用写数量和范围";
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 12f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(305, 311);
			base.Controls.Add(this.label6);
			base.Controls.Add(this.label5);
			base.Controls.Add(this.textBox4);
			base.Controls.Add(this.label4);
			base.Controls.Add(this.textBox3);
			base.Controls.Add(this.label3);
			base.Controls.Add(this.textBox2);
			base.Controls.Add(this.label2);
			base.Controls.Add(this.textBox1);
			base.Controls.Add(this.button2);
			base.Controls.Add(this.button1);
			base.Controls.Add(this.comboBox1);
			base.Controls.Add(this.label1);
			base.Controls.Add(this.comboBox2);
			base.Controls.Add(this.label20);
			base.Name = "Form12";
			this.Text = "刷怪工具";
			base.Load += new global::System.EventHandler(this.Form1_Load);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x040002F5 RID: 757
		private global::System.ComponentModel.IContainer components;

		// Token: 0x040002F6 RID: 758
		private global::System.Windows.Forms.ComboBox comboBox2;

		// Token: 0x040002F7 RID: 759
		private global::System.Windows.Forms.Label label20;

		// Token: 0x040002F8 RID: 760
		private global::System.Windows.Forms.ComboBox comboBox1;

		// Token: 0x040002F9 RID: 761
		private global::System.Windows.Forms.Label label1;

		// Token: 0x040002FA RID: 762
		private global::System.Windows.Forms.Button button1;

		// Token: 0x040002FB RID: 763
		private global::System.Windows.Forms.Button button2;

		// Token: 0x040002FC RID: 764
		private global::System.Windows.Forms.TextBox textBox1;

		// Token: 0x040002FD RID: 765
		private global::System.Windows.Forms.Label label2;

		// Token: 0x040002FE RID: 766
		private global::System.Windows.Forms.Label label3;

		// Token: 0x040002FF RID: 767
		private global::System.Windows.Forms.TextBox textBox2;

		// Token: 0x04000300 RID: 768
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04000301 RID: 769
		private global::System.Windows.Forms.TextBox textBox3;

		// Token: 0x04000302 RID: 770
		private global::System.Windows.Forms.Label label5;

		// Token: 0x04000303 RID: 771
		private global::System.Windows.Forms.TextBox textBox4;

		// Token: 0x04000304 RID: 772
		private global::System.Windows.Forms.Label label6;
	}
}
