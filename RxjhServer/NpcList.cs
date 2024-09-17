using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using RxjhServer.DbClss;

namespace RxjhServer
{
	// Token: 0x02000093 RID: 147
	public partial class NpcList : Form
	{
		// Token: 0x06000939 RID: 2361 RVA: 0x00004A88 File Offset: 0x00002C88
		public NpcList()
		{
			this.InitializeComponent();
		}

		// Token: 0x0600093A RID: 2362 RVA: 0x00065C8C File Offset: 0x00063E8C
		private void NpcList_Load(object sender, EventArgs e)
		{
			try
			{
				NpcList.mapLis = new List<int>();
				NpcList.List = new Dictionary<int, NpcClass>();
				this.comboBox1.Items.Clear();
				this.comboBox2.Items.Clear();
				this.comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
				this.comboBox2.DropDownStyle = ComboBoxStyle.DropDownList;
				foreach (string text in World.Maplist.Values)
				{
					this.comboBox2.Items.Add(text);
				}
				foreach (NpcClass npcClass in World.NpcList.Values)
				{
					try
					{
						NpcList.List.Add(npcClass.FLD_PID, npcClass);
						this.comboBox1.Items.Add(npcClass.Name);
					}
					catch
					{
						MessageBox.Show(npcClass.FLD_INDEX.ToString() + "|" + npcClass.Name);
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x0600093B RID: 2363 RVA: 0x00065E3C File Offset: 0x0006403C
		private NpcClass method_0(string string_0)
		{
			foreach (NpcClass npcClass in NpcList.List.Values)
			{
				bool flag = npcClass.Name == string_0;
				if (flag)
				{
					return npcClass;
				}
			}
			return null;
		}

		// Token: 0x0600093C RID: 2364 RVA: 0x00065EAC File Offset: 0x000640AC
		private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				bool flag = this.comboBox2.SelectedItem.ToString().Contains("九泉之下");
				if (flag)
				{
					this.comboBox1.Items.Clear();
					foreach (NpcClass npcClass in World.NpcList.Values)
					{
						try
						{
							bool flag2 = npcClass.Rxjh_Map >= 23001 && npcClass.Rxjh_Map <= 24000;
							if (flag2)
							{
								this.comboBox1.Items.Add(npcClass.Name);
							}
						}
						catch
						{
							MessageBox.Show(npcClass.FLD_INDEX.ToString() + "|" + npcClass.Name);
						}
					}
					bool flag3 = this.comboBox1.Items.Count <= 0;
					if (flag3)
					{
						this.comboBox1.Text = string.Empty;
						this.comboBox1.Items.Clear();
						MessageBox.Show("此BanDo没有怪物");
					}
					else
					{
						this.comboBox1.SelectedItem = this.comboBox1.Items[0];
					}
				}
				else
				{
					int num = 0;
					foreach (KeyValuePair<int, string> keyValuePair in World.Maplist)
					{
						bool flag4 = keyValuePair.Value == this.comboBox2.SelectedItem.ToString();
						if (flag4)
						{
							num = keyValuePair.Key;
						}
					}
					bool flag5 = num != 0;
					if (flag5)
					{
						this.comboBox1.Items.Clear();
						foreach (NpcClass npcClass2 in World.NpcList.Values)
						{
							try
							{
								bool flag6 = npcClass2.Rxjh_Map == num;
								if (flag6)
								{
									this.comboBox1.Items.Add(npcClass2.Name);
								}
							}
							catch
							{
								MessageBox.Show(npcClass2.FLD_INDEX.ToString() + "|" + npcClass2.Name);
							}
						}
						bool flag7 = this.comboBox1.Items.Count <= 0;
						if (flag7)
						{
							this.comboBox1.Text = string.Empty;
							this.comboBox1.Items.Clear();
							MessageBox.Show("此BanDo没有怪物");
						}
						else
						{
							this.comboBox1.SelectedItem = this.comboBox1.Items[0];
						}
					}
					else
					{
						MessageBox.Show("无此BanDo");
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("错误:" + ex.Message);
			}
		}

		// Token: 0x0600093D RID: 2365 RVA: 0x0006624C File Offset: 0x0006444C
		private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				NpcClass npcClass = this.method_0(this.comboBox1.SelectedItem.ToString());
				bool flag = npcClass != null;
				if (flag)
				{
					this.textBox1.Text = npcClass.FLD_INDEX.ToString();
					this.textBox2.Text = npcClass.FLD_PID.ToString();
					this.textBox3.Text = npcClass.Rxjh_X.ToString();
					this.textBox4.Text = npcClass.Rxjh_Z.ToString();
					this.textBox5.Text = npcClass.Rxjh_Y.ToString();
					this.textBox6.Text = npcClass.Name;
					this.textBox7.Text = npcClass.FLD_FACE1.ToString();
					this.textBox8.Text = npcClass.FLD_FACE2.ToString();
					this.textBox9.Text = npcClass.Rxjh_Map.ToString();
					this.textBox10.Text = npcClass.Level.ToString();
					MonSterClss monSterClss;
					this.textBox11.Text = ((!World.MonSter.TryGetValue(npcClass.FLD_PID, out monSterClss)) ? npcClass.Rxjh_HP.ToString() : monSterClss.Rxjh_HP.ToString());
					this.textBox12.Text = npcClass.FLD_AT.ToString();
					this.textBox13.Text = npcClass.FLD_DF.ToString();
					this.textBox14.Text = npcClass.IsNpc.ToString();
					this.textBox15.Text = npcClass.FLD_NEWTIME.ToString();
					this.textBox16.Text = npcClass.Rxjh_Exp.ToString();
					this.textBox17.Text = npcClass.FLD_AUTO.ToString();
					this.textBox18.Text = npcClass.FLD_BOSS.ToString();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x0600093E RID: 2366 RVA: 0x000664A8 File Offset: 0x000646A8
		private void button1_Click(object sender, EventArgs e)
		{
			try
			{
				bool flag = this.comboBox1.Text.Length != 0 && this.textBox1.Text.Length != 0 && this.textBox9.Text.Length != 0 && this.textBox2.Text.Length != 0 && this.textBox10.Text.Length != 0 && this.textBox11.Text.Length != 0 && this.textBox12.Text.Length != 0 && this.textBox13.Text.Length != 0 && this.textBox16.Text.Length != 0 && this.textBox17.Text.Length != 0 && this.textBox18.Text.Length != 0;
				if (flag)
				{
					this.method_1(int.Parse(this.textBox9.Text), int.Parse(this.textBox2.Text), int.Parse(this.textBox10.Text), int.Parse(this.textBox11.Text), int.Parse(this.textBox12.Text), int.Parse(this.textBox13.Text), int.Parse(this.textBox16.Text), int.Parse(this.textBox17.Text), int.Parse(this.textBox18.Text));
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x0600093F RID: 2367 RVA: 0x00066660 File Offset: 0x00064860
		private void method_1(int int_0, int int_1, int int_2, int int_3, int int_4, int int_5, int int_6, int int_7, int int_8)
		{
			try
			{
				bool flag = false;
				bool flag2 = int_0 >= 23000 && int_0 <= 24000;
				if (flag2)
				{
					for (int i = 23000; i < 24001; i++)
					{
						MapClass mapClass;
						bool flag3 = World.Map.TryGetValue(i, out mapClass);
						if (flag3)
						{
							foreach (NpcClass npcClass in mapClass.npcTemplate.Values)
							{
								bool flag4 = npcClass.FLD_PID == int_1;
								if (flag4)
								{
									npcClass.Level = int_2;
									npcClass.Max_Rxjh_HP = int_3;
									npcClass.Rxjh_HP = int_3;
									npcClass.FLD_AT = (double)int_4;
									npcClass.FLD_DF = (double)int_5;
									npcClass.Rxjh_Exp = int_6;
									npcClass.FLD_AUTO = int_7;
									npcClass.FLD_BOSS = int_8;
									flag = true;
								}
							}
						}
					}
				}
				else
				{
					MapClass mapClass2;
					bool flag5 = World.Map.TryGetValue(int_0, out mapClass2);
					if (flag5)
					{
						foreach (NpcClass npcClass2 in mapClass2.npcTemplate.Values)
						{
							bool flag6 = npcClass2.FLD_PID == int_1;
							if (flag6)
							{
								npcClass2.Level = int_2;
								npcClass2.Max_Rxjh_HP = int_3;
								npcClass2.Rxjh_HP = int_3;
								npcClass2.FLD_AT = (double)int_4;
								npcClass2.FLD_DF = (double)int_5;
								npcClass2.Rxjh_Exp = int_6;
								npcClass2.FLD_AUTO = int_7;
								npcClass2.FLD_BOSS = int_8;
								flag = true;
							}
						}
					}
				}
				bool flag7 = flag;
				if (flag7)
				{
					bool flag8 = DBA.ExeSqlCommand(string.Format("UPDATE TBL_XWWL_MONSTER SET FLD_LEVEL={1},FLD_HP={2},FLD_AT={3},FLD_DF={4},FLD_EXP={5},FLD_AUTO={6},FLD_BOSS={7} WHERE FLD_PID={0}", new object[] { int_1, int_2, int_3, int_4, int_5, int_6, int_7, int_8 }), "PublicDb") != -1;
					if (flag8)
					{
						MessageBox.Show("LamMoi成功");
					}
				}
				else
				{
					MessageBox.Show("LamMoi失Thua,请KiemTra怪物是否存在");
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x06000940 RID: 2368 RVA: 0x00066924 File Offset: 0x00064B24
		private void NpcList_FormClosing(object sender, FormClosingEventArgs e)
		{
			bool flag = NpcList.mapLis != null;
			if (flag)
			{
				NpcList.mapLis.Clear();
				NpcList.mapLis = null;
			}
			bool flag2 = NpcList.List != null;
			if (flag2)
			{
				NpcList.List.Clear();
				NpcList.List = null;
			}
		}

		// Token: 0x0400061B RID: 1563
		private static Dictionary<int, NpcClass> List = new Dictionary<int, NpcClass>();

		// Token: 0x0400061C RID: 1564
		private static List<int> mapLis = new List<int>();
	}
}
