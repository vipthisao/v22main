using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using RxjhServer.DbClss;

namespace RxjhServer
{
	// Token: 0x0200005C RID: 92
	public partial class Form3 : Form
	{
		// Token: 0x17000107 RID: 263
		// (get) Token: 0x06000557 RID: 1367 RVA: 0x00003C7C File Offset: 0x00001E7C
		// (set) Token: 0x06000558 RID: 1368 RVA: 0x00003C84 File Offset: 0x00001E84
		public string s_id { get; set; }

		// Token: 0x06000559 RID: 1369 RVA: 0x00034B84 File Offset: 0x00032D84
		public Form3()
		{
			this.InitializeComponent();
			this.listView2.ContextMenuStrip = this.contextMenuStrip1;
			this.contextMenuStrip1.Closed += this.contextMenuStrip1_Closed;
			this.button1.Enabled = false;
			this.button2.Enabled = false;
		}

		// Token: 0x0600055A RID: 1370 RVA: 0x00003C8D File Offset: 0x00001E8D
		private void contextMenuStrip1_Closed(object sender, ToolStripDropDownClosedEventArgs e)
		{
			this.listView2.ContextMenuStrip = this.contextMenuStrip1;
		}

		// Token: 0x0600055B RID: 1371 RVA: 0x00003CA2 File Offset: 0x00001EA2
		private void button43_Click(object sender, EventArgs e)
		{
			this.刷新();
		}

        // Token: 0x0600055C RID: 1372 RVA: 0x00034BE4 File Offset: 0x00032DE4
        //private void button1_Click(object sender, EventArgs e)
        //{
        //	bool flag = true;
        //	string text;
        //	string text2;
        //	string text3;
        //	string text4;
        //	string text5;
        //	string text6;
        //	for (;;)
        //	{
        //		bool flag2 = !string.IsNullOrEmpty(this.s_id);
        //		bool flag3 = flag2;
        //		if (!flag3)
        //		{
        //			for (;;)
        //			{
        //				text = this.textBox1.Text;
        //				text2 = this.textBox2.Text;
        //				text3 = this.textBox3.Text;
        //				text4 = this.textBox4.Text;
        //				text5 = this.textBox5.Text;
        //				text6 = this.textBox6.Text;
        //				for (;;)
        //				{
        //					switch (flag ? 5 : 3)
        //					{
        //					case 0:
        //						goto IL_AD;
        //					case 1:
        //						continue;
        //					case 2:
        //						goto IL_B1;
        //					case 3:
        //						goto IL_B3;
        //					case 4:
        //						goto IL_B5;
        //					case 5:
        //						goto IL_B7;
        //					case 6:
        //						goto IL_B9;
        //					}
        //					goto Block_3;
        //				}
        //				IL_B5:;
        //			}
        //			continue;
        //			Block_3:
        //			flag = true;
        //			continue;
        //			IL_B1:
        //			goto IL_CE;
        //			IL_AD:
        //			continue;
        //		}
        //		IL_CE:
        //		flag = false;
        //	}
        //	IL_B3:
        //	string text7 = string.Format("UPDATE tbl_xwwl_open SET FLD_pid='{1}',FLD_NAME='{2}', FLD_pidx='{3}',FLD_namex='{4}',FLD_number='{5}',FLD_pp='{6}'WHERE FLD_index='{0}'", new object[] { this.s_id, text, text2, text3, text4, text5, text6 });
        //	goto IL_177;
        //	IL_B7:
        //	IL_B9:
        //	text7 = string.Concat(new string[]
        //	{
        //		"INSERT INTO tbl_xwwl_open  (FLD_pid,FLD_NAME, FLD_pidx,FLD_namex,FLD_number,FLD_pp)VALUES(", text, ",'", text2, "',", text3, ",'", text4, "',", text5,
        //		",", text6, ")"
        //	});
        //	IL_177:
        //	string text8 = text7;
        //	DBA.ExeSqlCommand(text8, "PublicDb");
        //	ListView.SelectedIndexCollection selectedIndices = this.listView2.SelectedIndices;
        //	this.s_id = this.listView2.Items[selectedIndices[0]].SubItems[0].Text;
        //	this.listView2.Items[selectedIndices[0]].SubItems[1].Text = this.textBox1.Text;
        //	this.listView2.Items[selectedIndices[0]].SubItems[2].Text = this.textBox2.Text;
        //	this.listView2.Items[selectedIndices[0]].SubItems[3].Text = this.textBox3.Text;
        //	this.listView2.Items[selectedIndices[0]].SubItems[4].Text = this.textBox4.Text;
        //	this.listView2.Items[selectedIndices[0]].SubItems[5].Text = this.textBox5.Text;
        //	this.listView2.Items[selectedIndices[0]].SubItems[6].Text = this.textBox6.Text;
        //}
        private void button1_Click(object sender, EventArgs e)
        {
            // Kiểm tra xem biến s_id có giá trị không
            if (!string.IsNullOrEmpty(this.s_id))
            {
                // Nếu có, thực hiện câu lệnh UPDATE
                string updateCommand = string.Format("UPDATE tbl_xwwl_open SET FLD_pid='{1}',FLD_NAME='{2}', FLD_pidx='{3}',FLD_namex='{4}',FLD_number='{5}',FLD_pp='{6}' WHERE FLD_index='{0}'", this.s_id, this.textBox1.Text, this.textBox2.Text, this.textBox3.Text, this.textBox4.Text, this.textBox5.Text, this.textBox6.Text);
                DBA.ExeSqlCommand(updateCommand, "PublicDb");
            }
            else
            {
                // Nếu không, thực hiện câu lệnh INSERT
                string insertCommand = string.Format("INSERT INTO tbl_xwwl_open (FLD_pid,FLD_NAME, FLD_pidx,FLD_namex,FLD_number,FLD_pp) VALUES('{0}','{1}','{2}','{3}','{4}','{5}')", this.textBox1.Text, this.textBox2.Text, this.textBox3.Text, this.textBox4.Text, this.textBox5.Text, this.textBox6.Text);
                DBA.ExeSqlCommand(insertCommand, "PublicDb");
            }

            // Cập nhật dữ liệu trên ListView
            ListView.SelectedIndexCollection selectedIndices = this.listView2.SelectedIndices;
            if (selectedIndices.Count > 0)
            {
                int selectedIndex = selectedIndices[0];
                this.s_id = this.listView2.Items[selectedIndex].SubItems[0].Text;
                this.listView2.Items[selectedIndex].SubItems[1].Text = this.textBox1.Text;
                this.listView2.Items[selectedIndex].SubItems[2].Text = this.textBox2.Text;
                this.listView2.Items[selectedIndex].SubItems[3].Text = this.textBox3.Text;
                this.listView2.Items[selectedIndex].SubItems[4].Text = this.textBox4.Text;
                this.listView2.Items[selectedIndex].SubItems[5].Text = this.textBox5.Text;
                this.listView2.Items[selectedIndex].SubItems[6].Text = this.textBox6.Text;
            }
        }

        // Token: 0x0600055D RID: 1373 RVA: 0x00034EF0 File Offset: 0x000330F0
        private void listView2_MouseClick(object sender, MouseEventArgs e)
		{
			bool flag = this.listView2.SelectedIndices != null && this.listView2.SelectedIndices.Count > 0;
			bool flag2 = flag;
			if (flag2)
			{
				ListView.SelectedIndexCollection selectedIndices = this.listView2.SelectedIndices;
				this.s_id = this.listView2.Items[selectedIndices[0]].SubItems[0].Text;
				this.textBox1.Text = this.listView2.Items[selectedIndices[0]].SubItems[1].Text;
				this.textBox2.Text = this.listView2.Items[selectedIndices[0]].SubItems[2].Text;
				this.textBox3.Text = this.listView2.Items[selectedIndices[0]].SubItems[3].Text;
				this.textBox4.Text = this.listView2.Items[selectedIndices[0]].SubItems[4].Text;
				this.textBox5.Text = this.listView2.Items[selectedIndices[0]].SubItems[5].Text;
				this.textBox6.Text = this.listView2.Items[selectedIndices[0]].SubItems[6].Text;
				bool flag3 = !this.button1.Enabled;
				bool flag4 = flag3;
				if (flag4)
				{
					this.button1.Enabled = true;
				}
				bool flag5 = !this.button2.Enabled;
				bool flag6 = flag5;
				if (flag6)
				{
					this.button2.Enabled = true;
				}
			}
		}

		// Token: 0x0600055E RID: 1374 RVA: 0x000350E4 File Offset: 0x000332E4
		private void 编辑ToolStripMenuItem_Click(object sender, EventArgs e)
		{
			bool flag = this.listView2.SelectedIndices != null && this.listView2.SelectedIndices.Count > 0;
			bool flag2 = flag;
			if (flag2)
			{
				ListView.SelectedIndexCollection selectedIndices = this.listView2.SelectedIndices;
				this.s_id = this.listView2.Items[selectedIndices[0]].SubItems[0].Text;
				this.textBox1.Text = this.listView2.Items[selectedIndices[0]].SubItems[1].Text;
				this.textBox2.Text = this.listView2.Items[selectedIndices[0]].SubItems[2].Text;
				this.textBox3.Text = this.listView2.Items[selectedIndices[0]].SubItems[3].Text;
				this.textBox4.Text = this.listView2.Items[selectedIndices[0]].SubItems[4].Text;
				this.textBox5.Text = this.listView2.Items[selectedIndices[0]].SubItems[5].Text;
				this.textBox6.Text = this.listView2.Items[selectedIndices[0]].SubItems[6].Text;
			}
		}

		// Token: 0x0600055F RID: 1375 RVA: 0x0003528C File Offset: 0x0003348C
		private void 删除ToolStripMenuItem_Click(object sender, EventArgs e)
		{
			bool flag = this.listView2.SelectedIndices != null && this.listView2.SelectedIndices.Count > 0;
			bool flag2 = flag;
			if (flag2)
			{
				ListView.SelectedIndexCollection selectedIndices = this.listView2.SelectedIndices;
				string text = this.listView2.Items[selectedIndices[0]].Text;
				string text2 = "delete from tbl_xwwl_open where FLD_index =" + text;
				DBA.ExeSqlCommand(text2, "PublicDb");
				this.刷新();
			}
		}

		// Token: 0x06000560 RID: 1376 RVA: 0x00035310 File Offset: 0x00033510
		public void 刷新()
		{
			this.listView2.Items.Clear();
			string text = "select * from tbl_xwwl_open";
			DataTable dbtoDataTable = DBA.GetDBToDataTable(text, "PublicDb");
			for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
			{
				ListViewItem listViewItem = new ListViewItem();
				listViewItem.SubItems.Clear();
				listViewItem.SubItems[0].Text = dbtoDataTable.Rows[i]["FLD_index"].ToString();
				listViewItem.SubItems.Add(dbtoDataTable.Rows[i]["FLD_pid"].ToString());
				listViewItem.SubItems.Add(dbtoDataTable.Rows[i]["FLD_NAME"].ToString());
				listViewItem.SubItems.Add(dbtoDataTable.Rows[i]["FLD_pidx"].ToString());
				listViewItem.SubItems.Add(dbtoDataTable.Rows[i]["FLD_namex"].ToString());
				listViewItem.SubItems.Add(dbtoDataTable.Rows[i]["FLD_number"].ToString());
				listViewItem.SubItems.Add(dbtoDataTable.Rows[i]["FLD_pp"].ToString());
				this.listView2.Items.Add(listViewItem);
			}
		}

		// Token: 0x06000561 RID: 1377 RVA: 0x0002F304 File Offset: 0x0002D504
		internal static uint ComputeStringHash(string string_0)
		{
			uint num = 0U;
			bool flag = string_0 != null;
			bool flag2 = flag;
			if (flag2)
			{
				num = 2166136261U;
				for (int i = 0; i < string_0.Length; i++)
				{
					num = ((uint)string_0[i] ^ num) * 16777619U;
				}
			}
			return num;
		}

		// Token: 0x06000562 RID: 1378 RVA: 0x000354A0 File Offset: 0x000336A0
		private void comboBox11_SelectedIndexChanged(object sender, EventArgs e)
		{
			string text = "";
			string text2 = this.comboBox11.Text;
			uint num = Form3.ComputeStringHash(text2);
			bool flag = num <= 1895148392U;
			if (flag)
			{
				bool flag2 = num <= 963180387U;
				if (flag2)
				{
					bool flag3 = num != 477010303U;
					if (flag3)
					{
						bool flag4 = num != 867671693U;
						if (flag4)
						{
							bool flag5 = num == 963180387U;
							if (flag5)
							{
								bool flag6 = text2 == "武器";
								bool flag7 = flag6;
								if (flag7)
								{
									text = "4";
								}
							}
						}
						else
						{
							bool flag8 = text2 == "衣服";
							bool flag9 = flag8;
							if (flag9)
							{
								text = "1";
							}
						}
					}
					else
					{
						bool flag10 = text2 == "门甲";
						bool flag11 = flag10;
						if (flag11)
						{
							text = "14";
						}
					}
				}
				else
				{
					bool flag12 = num != 1502406078U;
					if (flag12)
					{
						bool flag13 = num != 1618293597U;
						if (flag13)
						{
							bool flag14 = num == 1895148392U;
							if (flag14)
							{
								bool flag15 = text2 == "护手";
								bool flag16 = flag15;
								if (flag16)
								{
									text = "2";
								}
							}
						}
						else
						{
							bool flag17 = text2 == "弓箭";
							bool flag18 = flag17;
							if (flag18)
							{
								text = "13";
							}
						}
					}
					else
					{
						bool flag19 = text2 == "项链";
						bool flag20 = flag19;
						if (flag20)
						{
							text = "7";
						}
					}
				}
			}
			else
			{
				bool flag21 = num <= 3393768302U;
				if (flag21)
				{
					bool flag22 = num != 2913798006U;
					if (flag22)
					{
						bool flag23 = num != 3322318871U;
						if (flag23)
						{
							bool flag24 = num == 3393768302U;
							if (flag24)
							{
								bool flag25 = text2 == "鞋子";
								bool flag26 = flag25;
								if (flag26)
								{
									text = "5";
								}
							}
						}
						else
						{
							bool flag27 = text2 == "耳环";
							bool flag28 = flag27;
							if (flag28)
							{
								text = "8";
							}
						}
					}
					else
					{
						bool flag29 = text2 == "戒指";
						bool flag30 = flag29;
						if (flag30)
						{
							text = "10";
						}
					}
				}
				else
				{
					bool flag31 = num != 3558870252U;
					if (flag31)
					{
						bool flag32 = num != 3578152463U;
						if (flag32)
						{
							bool flag33 = num == 4183737334U;
							if (flag33)
							{
								bool flag34 = text2 == "内甲";
								bool flag35 = flag34;
								if (flag35)
								{
									text = "6";
								}
							}
						}
						else
						{
							bool flag36 = text2 == "宝宝";
							bool flag37 = flag36;
							if (flag37)
							{
								text = "15";
							}
						}
					}
					else
					{
						bool flag38 = text2 == "披风";
						bool flag39 = flag38;
						if (flag39)
						{
							text = "12";
						}
					}
				}
			}
			this.listBox3.Items.Clear();
			this.comboBox12.Items.Clear();
			string text3 = "select * from TBL_XWWL_ITEM where FLD_RESIDE2='" + text + "'";
			DataTable dbtoDataTable = DBA.GetDBToDataTable(text3, "PublicDb");
			for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
			{
				this.listBox3.Items.Add(dbtoDataTable.Rows[i]["FLD_NAME"].ToString());
				this.comboBox12.Items.Add(dbtoDataTable.Rows[i]["FLD_PID"].ToString());
			}
			dbtoDataTable.Dispose();
		}

		// Token: 0x06000563 RID: 1379 RVA: 0x00035834 File Offset: 0x00033A34
		private void listBox3_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.comboBox12.SelectedIndex = this.listBox3.SelectedIndex;
			this.textBox3.Text = this.comboBox12.Text;
			this.textBox4.Text = this.listBox3.Text;
		}

		// Token: 0x06000564 RID: 1380 RVA: 0x00035888 File Offset: 0x00033A88
		private void button2_Click(object sender, EventArgs e)
		{
			string text = this.textBox1.Text;
			string text2 = this.textBox2.Text;
			string text3 = this.textBox3.Text;
			string text4 = this.textBox4.Text;
			string text5 = this.textBox5.Text;
			string text6 = this.textBox6.Text;
			string text7 = string.Concat(new string[]
			{
				"INSERT INTO tbl_xwwl_open  (FLD_pid,FLD_NAME, FLD_pidx,FLD_namex,FLD_number,FLD_pp)VALUES(", text, ",'", text2, "',", text3, ",'", text4, "',", text5,
				",", text6, ")"
			});
			DBA.ExeSqlCommand(text7, "PublicDb");
			this.刷新();
		}

		// Token: 0x04000315 RID: 789
		[CompilerGenerated]
		private string _003Cs_id_003Ek__BackingField;
	}
}
