namespace RxjhServer
{
	// Token: 0x02000058 RID: 88
	public partial class Form10 : global::System.Windows.Forms.Form
	{
		// Token: 0x06000542 RID: 1346 RVA: 0x00030B28 File Offset: 0x0002ED28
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

		// Token: 0x06000543 RID: 1347 RVA: 0x00030B64 File Offset: 0x0002ED64
		private void InitializeComponent()
		{
			this.groupBox1 = new global::System.Windows.Forms.GroupBox();
			this.button3 = new global::System.Windows.Forms.Button();
			this.label28 = new global::System.Windows.Forms.Label();
			this.label27 = new global::System.Windows.Forms.Label();
			this.listBox1 = new global::System.Windows.Forms.ListBox();
			this.groupBox3 = new global::System.Windows.Forms.GroupBox();
			this.button2 = new global::System.Windows.Forms.Button();
			this.textBox15 = new global::System.Windows.Forms.TextBox();
			this.radioButton2 = new global::System.Windows.Forms.RadioButton();
			this.radioButton1 = new global::System.Windows.Forms.RadioButton();
			this.groupBox2 = new global::System.Windows.Forms.GroupBox();
			this.textBox18 = new global::System.Windows.Forms.TextBox();
			this.label16 = new global::System.Windows.Forms.Label();
			this.textBox17 = new global::System.Windows.Forms.TextBox();
			this.label15 = new global::System.Windows.Forms.Label();
			this.textBox16 = new global::System.Windows.Forms.TextBox();
			this.label14 = new global::System.Windows.Forms.Label();
			this.textBox13 = new global::System.Windows.Forms.TextBox();
			this.label9 = new global::System.Windows.Forms.Label();
			this.textBox2 = new global::System.Windows.Forms.TextBox();
			this.label3 = new global::System.Windows.Forms.Label();
			this.button5 = new global::System.Windows.Forms.Button();
			this.comboBox12 = new global::System.Windows.Forms.ComboBox();
			this.comboBox11 = new global::System.Windows.Forms.ComboBox();
			this.label40 = new global::System.Windows.Forms.Label();
			this.listBox3 = new global::System.Windows.Forms.ListBox();
			this.button4 = new global::System.Windows.Forms.Button();
			this.label20 = new global::System.Windows.Forms.Label();
			this.button1 = new global::System.Windows.Forms.Button();
			this.textBox14 = new global::System.Windows.Forms.TextBox();
			this.textBox12 = new global::System.Windows.Forms.TextBox();
			this.textBox11 = new global::System.Windows.Forms.TextBox();
			this.textBox10 = new global::System.Windows.Forms.TextBox();
			this.textBox9 = new global::System.Windows.Forms.TextBox();
			this.textBox8 = new global::System.Windows.Forms.TextBox();
			this.textBox7 = new global::System.Windows.Forms.TextBox();
			this.textBox6 = new global::System.Windows.Forms.TextBox();
			this.textBox5 = new global::System.Windows.Forms.TextBox();
			this.textBox4 = new global::System.Windows.Forms.TextBox();
			this.textBox3 = new global::System.Windows.Forms.TextBox();
			this.textBox1 = new global::System.Windows.Forms.TextBox();
			this.label25 = new global::System.Windows.Forms.Label();
			this.label13 = new global::System.Windows.Forms.Label();
			this.label12 = new global::System.Windows.Forms.Label();
			this.label11 = new global::System.Windows.Forms.Label();
			this.label10 = new global::System.Windows.Forms.Label();
			this.label8 = new global::System.Windows.Forms.Label();
			this.label7 = new global::System.Windows.Forms.Label();
			this.label6 = new global::System.Windows.Forms.Label();
			this.label5 = new global::System.Windows.Forms.Label();
			this.label4 = new global::System.Windows.Forms.Label();
			this.label2 = new global::System.Windows.Forms.Label();
			this.label1 = new global::System.Windows.Forms.Label();
			this.groupBox1.SuspendLayout();
			this.groupBox3.SuspendLayout();
			this.groupBox2.SuspendLayout();
			base.SuspendLayout();
			this.groupBox1.Controls.Add(this.button3);
			this.groupBox1.Controls.Add(this.label28);
			this.groupBox1.Controls.Add(this.label27);
			this.groupBox1.Controls.Add(this.listBox1);
			this.groupBox1.Location = new global::System.Drawing.Point(12, 78);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new global::System.Drawing.Size(229, 516);
			this.groupBox1.TabIndex = 19;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "物品列表";
			this.button3.Location = new global::System.Drawing.Point(120, 476);
			this.button3.Name = "button3";
			this.button3.Size = new global::System.Drawing.Size(75, 23);
			this.button3.TabIndex = 53;
			this.button3.Text = "查询物品";
			this.button3.UseVisualStyleBackColor = true;
			this.button3.Click += new global::System.EventHandler(this.button3_Click);
			this.label28.AutoSize = true;
			this.label28.ForeColor = global::System.Drawing.Color.Red;
			this.label28.Location = new global::System.Drawing.Point(65, 483);
			this.label28.Name = "label28";
			this.label28.Size = new global::System.Drawing.Size(47, 12);
			this.label28.TabIndex = 14;
			this.label28.Text = "label28";
			this.label27.AutoSize = true;
			this.label27.Location = new global::System.Drawing.Point(0, 483);
			this.label27.Name = "label27";
			this.label27.Size = new global::System.Drawing.Size(59, 12);
			this.label27.TabIndex = 13;
			this.label27.Text = "物品总数:";
			this.listBox1.FormattingEnabled = true;
			this.listBox1.ItemHeight = 12;
			this.listBox1.Location = new global::System.Drawing.Point(17, 32);
			this.listBox1.Name = "listBox1";
			this.listBox1.Size = new global::System.Drawing.Size(192, 436);
			this.listBox1.TabIndex = 1;
			this.listBox1.Click += new global::System.EventHandler(this.listBox1_SelectedValueChanged);
			this.groupBox3.Controls.Add(this.button2);
			this.groupBox3.Controls.Add(this.textBox15);
			this.groupBox3.Controls.Add(this.radioButton2);
			this.groupBox3.Controls.Add(this.radioButton1);
			this.groupBox3.Location = new global::System.Drawing.Point(12, 12);
			this.groupBox3.Name = "groupBox3";
			this.groupBox3.Size = new global::System.Drawing.Size(760, 48);
			this.groupBox3.TabIndex = 21;
			this.groupBox3.TabStop = false;
			this.groupBox3.Text = "查找";
			this.button2.Location = new global::System.Drawing.Point(286, 19);
			this.button2.Name = "button2";
			this.button2.Size = new global::System.Drawing.Size(67, 23);
			this.button2.TabIndex = 9;
			this.button2.Text = "确定";
			this.button2.UseVisualStyleBackColor = true;
			this.button2.Click += new global::System.EventHandler(this.button2_Click);
			this.textBox15.Location = new global::System.Drawing.Point(16, 21);
			this.textBox15.Name = "textBox15";
			this.textBox15.Size = new global::System.Drawing.Size(132, 21);
			this.textBox15.TabIndex = 6;
			this.radioButton2.AutoSize = true;
			this.radioButton2.Location = new global::System.Drawing.Point(216, 22);
			this.radioButton2.Name = "radioButton2";
			this.radioButton2.Size = new global::System.Drawing.Size(59, 16);
			this.radioButton2.TabIndex = 8;
			this.radioButton2.TabStop = true;
			this.radioButton2.Text = "物品名";
			this.radioButton2.UseVisualStyleBackColor = true;
			this.radioButton1.AutoSize = true;
			this.radioButton1.Location = new global::System.Drawing.Point(169, 22);
			this.radioButton1.Name = "radioButton1";
			this.radioButton1.Size = new global::System.Drawing.Size(41, 16);
			this.radioButton1.TabIndex = 7;
			this.radioButton1.TabStop = true;
			this.radioButton1.Text = "PID";
			this.radioButton1.UseVisualStyleBackColor = true;
			this.groupBox2.Controls.Add(this.textBox18);
			this.groupBox2.Controls.Add(this.label16);
			this.groupBox2.Controls.Add(this.textBox17);
			this.groupBox2.Controls.Add(this.label15);
			this.groupBox2.Controls.Add(this.textBox16);
			this.groupBox2.Controls.Add(this.label14);
			this.groupBox2.Controls.Add(this.textBox13);
			this.groupBox2.Controls.Add(this.label9);
			this.groupBox2.Controls.Add(this.textBox2);
			this.groupBox2.Controls.Add(this.label3);
			this.groupBox2.Controls.Add(this.button5);
			this.groupBox2.Controls.Add(this.comboBox12);
			this.groupBox2.Controls.Add(this.comboBox11);
			this.groupBox2.Controls.Add(this.label40);
			this.groupBox2.Controls.Add(this.listBox3);
			this.groupBox2.Controls.Add(this.button4);
			this.groupBox2.Controls.Add(this.label20);
			this.groupBox2.Controls.Add(this.button1);
			this.groupBox2.Controls.Add(this.textBox14);
			this.groupBox2.Controls.Add(this.textBox12);
			this.groupBox2.Controls.Add(this.textBox11);
			this.groupBox2.Controls.Add(this.textBox10);
			this.groupBox2.Controls.Add(this.textBox9);
			this.groupBox2.Controls.Add(this.textBox8);
			this.groupBox2.Controls.Add(this.textBox7);
			this.groupBox2.Controls.Add(this.textBox6);
			this.groupBox2.Controls.Add(this.textBox5);
			this.groupBox2.Controls.Add(this.textBox4);
			this.groupBox2.Controls.Add(this.textBox3);
			this.groupBox2.Controls.Add(this.textBox1);
			this.groupBox2.Controls.Add(this.label25);
			this.groupBox2.Controls.Add(this.label13);
			this.groupBox2.Controls.Add(this.label12);
			this.groupBox2.Controls.Add(this.label11);
			this.groupBox2.Controls.Add(this.label10);
			this.groupBox2.Controls.Add(this.label8);
			this.groupBox2.Controls.Add(this.label7);
			this.groupBox2.Controls.Add(this.label6);
			this.groupBox2.Controls.Add(this.label5);
			this.groupBox2.Controls.Add(this.label4);
			this.groupBox2.Controls.Add(this.label2);
			this.groupBox2.Controls.Add(this.label1);
			this.groupBox2.Location = new global::System.Drawing.Point(269, 78);
			this.groupBox2.Name = "groupBox2";
			this.groupBox2.Size = new global::System.Drawing.Size(503, 516);
			this.groupBox2.TabIndex = 20;
			this.groupBox2.TabStop = false;
			this.groupBox2.Text = "物品属性";
			this.textBox18.Location = new global::System.Drawing.Point(109, 437);
			this.textBox18.Name = "textBox18";
			this.textBox18.Size = new global::System.Drawing.Size(136, 21);
			this.textBox18.TabIndex = 69;
			this.label16.AutoSize = true;
			this.label16.Location = new global::System.Drawing.Point(13, 440);
			this.label16.Name = "label16";
			this.label16.Size = new global::System.Drawing.Size(59, 12);
			this.label16.TabIndex = 68;
			this.label16.Text = "FLD_DAYS:";
			this.textBox17.Location = new global::System.Drawing.Point(109, 407);
			this.textBox17.Name = "textBox17";
			this.textBox17.Size = new global::System.Drawing.Size(136, 21);
			this.textBox17.TabIndex = 67;
			this.label15.AutoSize = true;
			this.label15.Location = new global::System.Drawing.Point(13, 410);
			this.label15.Name = "label15";
			this.label15.Size = new global::System.Drawing.Size(83, 12);
			this.label15.TabIndex = 66;
			this.label15.Text = "FLD_是否绑定:";
			this.textBox16.Location = new global::System.Drawing.Point(109, 379);
			this.textBox16.Name = "textBox16";
			this.textBox16.Size = new global::System.Drawing.Size(136, 21);
			this.textBox16.TabIndex = 65;
			this.label14.AutoSize = true;
			this.label14.Location = new global::System.Drawing.Point(13, 382);
			this.label14.Name = "label14";
			this.label14.Size = new global::System.Drawing.Size(59, 12);
			this.label14.TabIndex = 64;
			this.label14.Text = "FLD_进化:";
			this.textBox13.Location = new global::System.Drawing.Point(108, 350);
			this.textBox13.Name = "textBox13";
			this.textBox13.Size = new global::System.Drawing.Size(136, 21);
			this.textBox13.TabIndex = 63;
			this.label9.AutoSize = true;
			this.label9.Location = new global::System.Drawing.Point(12, 353);
			this.label9.Name = "label9";
			this.label9.Size = new global::System.Drawing.Size(83, 12);
			this.label9.TabIndex = 62;
			this.label9.Text = "FLD_中级附魂:";
			this.textBox2.Location = new global::System.Drawing.Point(108, 323);
			this.textBox2.Name = "textBox2";
			this.textBox2.Size = new global::System.Drawing.Size(136, 21);
			this.textBox2.TabIndex = 61;
			this.label3.AutoSize = true;
			this.label3.Location = new global::System.Drawing.Point(12, 326);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(83, 12);
			this.label3.TabIndex = 60;
			this.label3.Text = "FLD_初级附魂:";
			this.button5.Location = new global::System.Drawing.Point(108, 478);
			this.button5.Name = "button5";
			this.button5.Size = new global::System.Drawing.Size(75, 23);
			this.button5.TabIndex = 59;
			this.button5.Text = "删除";
			this.button5.UseVisualStyleBackColor = true;
			this.button5.Click += new global::System.EventHandler(this.button5_Click);
			this.comboBox12.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBox12.FormattingEnabled = true;
			this.comboBox12.Location = new global::System.Drawing.Point(339, 337);
			this.comboBox12.Name = "comboBox12";
			this.comboBox12.Size = new global::System.Drawing.Size(129, 20);
			this.comboBox12.TabIndex = 58;
			this.comboBox11.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBox11.FormattingEnabled = true;
			this.comboBox11.Items.AddRange(new object[]
			{
				"衣服", "护手", "鞋子", "武器", "内甲", "耳环", "项链", "戒指", "披风", "门甲",
				"宝宝", "弓箭", "其他"
			});
			this.comboBox11.Location = new global::System.Drawing.Point(339, 154);
			this.comboBox11.MaxDropDownItems = 20;
			this.comboBox11.Name = "comboBox11";
			this.comboBox11.Size = new global::System.Drawing.Size(129, 20);
			this.comboBox11.TabIndex = 57;
			this.comboBox11.SelectedIndexChanged += new global::System.EventHandler(this.comboBox11_SelectedIndexChanged);
			this.label40.AutoSize = true;
			this.label40.Location = new global::System.Drawing.Point(257, 157);
			this.label40.Name = "label40";
			this.label40.Size = new global::System.Drawing.Size(53, 12);
			this.label40.TabIndex = 56;
			this.label40.Text = "物品列表";
			this.listBox3.FormattingEnabled = true;
			this.listBox3.ItemHeight = 12;
			this.listBox3.Location = new global::System.Drawing.Point(339, 180);
			this.listBox3.Name = "listBox3";
			this.listBox3.Size = new global::System.Drawing.Size(129, 136);
			this.listBox3.TabIndex = 55;
			this.listBox3.SelectedIndexChanged += new global::System.EventHandler(this.listBox3_SelectedIndexChanged);
			this.button4.Location = new global::System.Drawing.Point(211, 476);
			this.button4.Name = "button4";
			this.button4.Size = new global::System.Drawing.Size(75, 23);
			this.button4.TabIndex = 54;
			this.button4.Text = "添加";
			this.button4.UseVisualStyleBackColor = true;
			this.button4.Click += new global::System.EventHandler(this.button4_Click);
			this.label20.AutoSize = true;
			this.label20.Location = new global::System.Drawing.Point(257, 53);
			this.label20.Name = "label20";
			this.label20.Size = new global::System.Drawing.Size(77, 12);
			this.label20.TabIndex = 53;
			this.label20.Text = "注:120字以内";
			this.button1.Location = new global::System.Drawing.Point(14, 476);
			this.button1.Name = "button1";
			this.button1.Size = new global::System.Drawing.Size(75, 23);
			this.button1.TabIndex = 52;
			this.button1.Text = "修改";
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new global::System.EventHandler(this.button1_Click);
			this.textBox14.Location = new global::System.Drawing.Point(339, 32);
			this.textBox14.Multiline = true;
			this.textBox14.Name = "textBox14";
			this.textBox14.Size = new global::System.Drawing.Size(136, 116);
			this.textBox14.TabIndex = 51;
			this.textBox12.Location = new global::System.Drawing.Point(108, 296);
			this.textBox12.Name = "textBox12";
			this.textBox12.Size = new global::System.Drawing.Size(136, 21);
			this.textBox12.TabIndex = 37;
			this.textBox11.Location = new global::System.Drawing.Point(108, 269);
			this.textBox11.Name = "textBox11";
			this.textBox11.Size = new global::System.Drawing.Size(136, 21);
			this.textBox11.TabIndex = 36;
			this.textBox10.Location = new global::System.Drawing.Point(108, 242);
			this.textBox10.Name = "textBox10";
			this.textBox10.Size = new global::System.Drawing.Size(136, 21);
			this.textBox10.TabIndex = 35;
			this.textBox9.Location = new global::System.Drawing.Point(108, 215);
			this.textBox9.Name = "textBox9";
			this.textBox9.Size = new global::System.Drawing.Size(136, 21);
			this.textBox9.TabIndex = 34;
			this.textBox8.Location = new global::System.Drawing.Point(108, 188);
			this.textBox8.Name = "textBox8";
			this.textBox8.Size = new global::System.Drawing.Size(136, 21);
			this.textBox8.TabIndex = 33;
			this.textBox7.Location = new global::System.Drawing.Point(108, 161);
			this.textBox7.Name = "textBox7";
			this.textBox7.Size = new global::System.Drawing.Size(136, 21);
			this.textBox7.TabIndex = 32;
			this.textBox6.Location = new global::System.Drawing.Point(108, 134);
			this.textBox6.Name = "textBox6";
			this.textBox6.Size = new global::System.Drawing.Size(136, 21);
			this.textBox6.TabIndex = 31;
			this.textBox5.Location = new global::System.Drawing.Point(108, 107);
			this.textBox5.Name = "textBox5";
			this.textBox5.Size = new global::System.Drawing.Size(136, 21);
			this.textBox5.TabIndex = 30;
			this.textBox4.Location = new global::System.Drawing.Point(108, 80);
			this.textBox4.Name = "textBox4";
			this.textBox4.Size = new global::System.Drawing.Size(136, 21);
			this.textBox4.TabIndex = 29;
			this.textBox3.Location = new global::System.Drawing.Point(108, 53);
			this.textBox3.Name = "textBox3";
			this.textBox3.Size = new global::System.Drawing.Size(136, 21);
			this.textBox3.TabIndex = 28;
			this.textBox1.Location = new global::System.Drawing.Point(108, 26);
			this.textBox1.Name = "textBox1";
			this.textBox1.Size = new global::System.Drawing.Size(136, 21);
			this.textBox1.TabIndex = 26;
			this.label25.AutoSize = true;
			this.label25.Location = new global::System.Drawing.Point(257, 26);
			this.label25.Name = "label25";
			this.label25.Size = new global::System.Drawing.Size(53, 12);
			this.label25.TabIndex = 24;
			this.label25.Text = "FLD_DES:";
			this.label13.AutoSize = true;
			this.label13.Location = new global::System.Drawing.Point(12, 83);
			this.label13.Name = "label13";
			this.label13.Size = new global::System.Drawing.Size(65, 12);
			this.label13.TabIndex = 12;
			this.label13.Text = "FLD_PRICE:";
			this.label12.AutoSize = true;
			this.label12.Location = new global::System.Drawing.Point(12, 191);
			this.label12.Name = "label12";
			this.label12.Size = new global::System.Drawing.Size(71, 12);
			this.label12.TabIndex = 11;
			this.label12.Text = "FLD_MAGIC1:";
			this.label11.AutoSize = true;
			this.label11.Location = new global::System.Drawing.Point(12, 245);
			this.label11.Name = "label11";
			this.label11.Size = new global::System.Drawing.Size(71, 12);
			this.label11.TabIndex = 10;
			this.label11.Text = "FLD_MAGIC3:";
			this.label10.AutoSize = true;
			this.label10.Location = new global::System.Drawing.Point(12, 218);
			this.label10.Name = "label10";
			this.label10.Size = new global::System.Drawing.Size(71, 12);
			this.label10.TabIndex = 9;
			this.label10.Text = "FLD_MAGIC2:";
			this.label8.AutoSize = true;
			this.label8.Location = new global::System.Drawing.Point(12, 137);
			this.label8.Name = "label8";
			this.label8.Size = new global::System.Drawing.Size(71, 12);
			this.label8.TabIndex = 7;
			this.label8.Text = "FLD_RETURN:";
			this.label7.AutoSize = true;
			this.label7.Location = new global::System.Drawing.Point(12, 164);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(71, 12);
			this.label7.TabIndex = 6;
			this.label7.Text = "FLD_NUMBER:";
			this.label6.AutoSize = true;
			this.label6.Location = new global::System.Drawing.Point(12, 299);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(71, 12);
			this.label6.TabIndex = 5;
			this.label6.Text = "FLD_MAGIC5:";
			this.label5.AutoSize = true;
			this.label5.Location = new global::System.Drawing.Point(12, 272);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(71, 12);
			this.label5.TabIndex = 4;
			this.label5.Text = "FLD_MAGIC4:";
			this.label4.AutoSize = true;
			this.label4.Location = new global::System.Drawing.Point(12, 110);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(59, 12);
			this.label4.TabIndex = 3;
			this.label4.Text = "FLD_TYPE:";
			this.label2.AutoSize = true;
			this.label2.Location = new global::System.Drawing.Point(12, 56);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(59, 12);
			this.label2.TabIndex = 1;
			this.label2.Text = "FLD_NAME:";
			this.label1.AutoSize = true;
			this.label1.Location = new global::System.Drawing.Point(12, 29);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(53, 12);
			this.label1.TabIndex = 0;
			this.label1.Text = "FLD_PID:";
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 12f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(793, 606);
			base.Controls.Add(this.groupBox1);
			base.Controls.Add(this.groupBox3);
			base.Controls.Add(this.groupBox2);
			base.Name = "Form10";
			this.Text = "百宝阁修改";
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			this.groupBox3.ResumeLayout(false);
			this.groupBox3.PerformLayout();
			this.groupBox2.ResumeLayout(false);
			this.groupBox2.PerformLayout();
			base.ResumeLayout(false);
		}

        // Token: 0x040002B3 RID: 691
        private global::System.ComponentModel.IContainer components = new global::System.ComponentModel.Container();

        //private global::System.ComponentModel.IContainer components;

		// Token: 0x040002B4 RID: 692
		private global::System.Windows.Forms.GroupBox groupBox1;

		// Token: 0x040002B5 RID: 693
		private global::System.Windows.Forms.Button button3;

		// Token: 0x040002B6 RID: 694
		private global::System.Windows.Forms.Label label28;

		// Token: 0x040002B7 RID: 695
		private global::System.Windows.Forms.Label label27;

		// Token: 0x040002B8 RID: 696
		private global::System.Windows.Forms.ListBox listBox1;

		// Token: 0x040002B9 RID: 697
		private global::System.Windows.Forms.GroupBox groupBox3;

		// Token: 0x040002BA RID: 698
		private global::System.Windows.Forms.Button button2;

		// Token: 0x040002BB RID: 699
		private global::System.Windows.Forms.TextBox textBox15;

		// Token: 0x040002BC RID: 700
		private global::System.Windows.Forms.RadioButton radioButton2;

		// Token: 0x040002BD RID: 701
		private global::System.Windows.Forms.RadioButton radioButton1;

		// Token: 0x040002BE RID: 702
		private global::System.Windows.Forms.GroupBox groupBox2;

		// Token: 0x040002BF RID: 703
		private global::System.Windows.Forms.Label label20;

		// Token: 0x040002C0 RID: 704
		private global::System.Windows.Forms.Button button1;

		// Token: 0x040002C1 RID: 705
		private global::System.Windows.Forms.TextBox textBox14;

		// Token: 0x040002C2 RID: 706
		private global::System.Windows.Forms.TextBox textBox12;

		// Token: 0x040002C3 RID: 707
		private global::System.Windows.Forms.TextBox textBox11;

		// Token: 0x040002C4 RID: 708
		private global::System.Windows.Forms.TextBox textBox10;

		// Token: 0x040002C5 RID: 709
		private global::System.Windows.Forms.TextBox textBox9;

		// Token: 0x040002C6 RID: 710
		private global::System.Windows.Forms.TextBox textBox8;

		// Token: 0x040002C7 RID: 711
		private global::System.Windows.Forms.TextBox textBox7;

		// Token: 0x040002C8 RID: 712
		private global::System.Windows.Forms.TextBox textBox6;

		// Token: 0x040002C9 RID: 713
		private global::System.Windows.Forms.TextBox textBox5;

		// Token: 0x040002CA RID: 714
		private global::System.Windows.Forms.TextBox textBox4;

		// Token: 0x040002CB RID: 715
		private global::System.Windows.Forms.TextBox textBox3;

		// Token: 0x040002CC RID: 716
		private global::System.Windows.Forms.TextBox textBox1;

		// Token: 0x040002CD RID: 717
		private global::System.Windows.Forms.Label label25;

		// Token: 0x040002CE RID: 718
		private global::System.Windows.Forms.Label label13;

		// Token: 0x040002CF RID: 719
		private global::System.Windows.Forms.Label label12;

		// Token: 0x040002D0 RID: 720
		private global::System.Windows.Forms.Label label11;

		// Token: 0x040002D1 RID: 721
		private global::System.Windows.Forms.Label label10;

		// Token: 0x040002D2 RID: 722
		private global::System.Windows.Forms.Label label8;

		// Token: 0x040002D3 RID: 723
		private global::System.Windows.Forms.Label label7;

		// Token: 0x040002D4 RID: 724
		private global::System.Windows.Forms.Label label6;

		// Token: 0x040002D5 RID: 725
		private global::System.Windows.Forms.Label label5;

		// Token: 0x040002D6 RID: 726
		private global::System.Windows.Forms.Label label4;

		// Token: 0x040002D7 RID: 727
		private global::System.Windows.Forms.Label label2;

		// Token: 0x040002D8 RID: 728
		private global::System.Windows.Forms.Label label1;

		// Token: 0x040002D9 RID: 729
		private global::System.Windows.Forms.Button button4;

		// Token: 0x040002DA RID: 730
		private global::System.Windows.Forms.ComboBox comboBox12;

		// Token: 0x040002DB RID: 731
		private global::System.Windows.Forms.ComboBox comboBox11;

		// Token: 0x040002DC RID: 732
		private global::System.Windows.Forms.Label label40;

		// Token: 0x040002DD RID: 733
		private global::System.Windows.Forms.ListBox listBox3;

		// Token: 0x040002DE RID: 734
		private global::System.Windows.Forms.Button button5;

		// Token: 0x040002DF RID: 735
		private global::System.Windows.Forms.TextBox textBox18;

		// Token: 0x040002E0 RID: 736
		private global::System.Windows.Forms.Label label16;

		// Token: 0x040002E1 RID: 737
		private global::System.Windows.Forms.TextBox textBox17;

		// Token: 0x040002E2 RID: 738
		private global::System.Windows.Forms.Label label15;

		// Token: 0x040002E3 RID: 739
		private global::System.Windows.Forms.TextBox textBox16;

		// Token: 0x040002E4 RID: 740
		private global::System.Windows.Forms.Label label14;

		// Token: 0x040002E5 RID: 741
		private global::System.Windows.Forms.TextBox textBox13;

		// Token: 0x040002E6 RID: 742
		private global::System.Windows.Forms.Label label9;

		// Token: 0x040002E7 RID: 743
		private global::System.Windows.Forms.TextBox textBox2;

		// Token: 0x040002E8 RID: 744
		private global::System.Windows.Forms.Label label3;
	}
}
