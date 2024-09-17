using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;
using RxjhServer.DbClss;

namespace RxjhServer
{
	// Token: 0x02000059 RID: 89
	public partial class Form12 : Form
	{
		// Token: 0x06000544 RID: 1348 RVA: 0x00003C43 File Offset: 0x00001E43
		public Form12()
		{
			this.InitializeComponent();
		}

		// Token: 0x06000545 RID: 1349 RVA: 0x000328DC File Offset: 0x00030ADC
		private void Form1_Load(object sender, EventArgs e)
		{
			Form12.List = new Dictionary<int, MonSterClss>();
			this.comboBox1.Items.Clear();
			this.comboBox2.Items.Clear();
			this.comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
			this.comboBox2.DropDownStyle = ComboBoxStyle.DropDownList;
			foreach (string text in World.Maplist.Values)
			{
				this.comboBox2.Items.Add(text);
			}
			using (Dictionary<int, MonSterClss>.ValueCollection.Enumerator enumerator2 = World.MonSter.Values.GetEnumerator())
			{
				MonSterClss monSterClss = null;
				while (enumerator2.MoveNext())
				{
					monSterClss = enumerator2.Current;
					try
					{
						Form12.List.Add(monSterClss.FLD_PID, monSterClss);
						this.comboBox1.Items.Add(monSterClss.Name);
					}
					catch
					{
						MessageBox.Show(monSterClss.FLD_PID.ToString() + "|" + monSterClss.Name);
					}
				}
			}
		}

		// Token: 0x06000546 RID: 1350 RVA: 0x00032A38 File Offset: 0x00030C38
		private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
		{
			using (Dictionary<int, string>.Enumerator enumerator = World.Maplist.GetEnumerator())
			{
				KeyValuePair<int, string> keyValuePair = default(KeyValuePair<int, string>);
				while (enumerator.MoveNext())
				{
					keyValuePair = enumerator.Current;
					bool flag = keyValuePair.Value == this.comboBox2.SelectedItem.ToString();
					bool flag2 = flag;
					if (flag2)
					{
						this.FLD_MAP = keyValuePair.Key;
					}
				}
			}
		}

		// Token: 0x06000547 RID: 1351 RVA: 0x00032AC8 File Offset: 0x00030CC8
		private void button1_Click(object sender, EventArgs e)
		{
			try
			{
				string text = string.Format("INSERT INTO TBL_XWWL_NPC ([FLD_PID] ,[FLD_X] ,[FLD_Z] ,[FLD_Y] ,[FLD_FACE0] ,[FLD_FACE] ,[FLD_MID] ,[FLD_NAME] ,[FLD_HP] ,[FLD_AT] ,[FLD_DF] ,[FLD_NPC],[FLD_NEWTIME] ,[FLD_LEVEL],[FLD_EXP] ,[FLD_AUTO],[FLD_BOSS]) VALUES ({0},{1}, {2}, {3},{4}, {5}, {6}, '{7}', {8}, {9}, {10}, {11}, {12}, {13}, {14}, {15}, {16})", new object[]
				{
					this.FLD_PID,
					float.Parse(this.textBox1.Text),
					15f,
					float.Parse(this.textBox2.Text),
					0,
					0,
					this.FLD_MAP,
					this.FLD_Name,
					this.Rxjh_HP,
					this.FLD_AT,
					this.FLD_DF,
					this.FLD_NPC,
					10,
					this.FLD_LEVEL,
					this.FLD_EXP,
					this.FLD_AUTO,
					this.FLD_BOSS
				});
				bool flag = DBA.ExeSqlCommand(text, "PublicDb") != -1;
				bool flag2 = flag;
				if (flag2)
				{
					MessageBox.Show("添加成功");
				}
			}
			catch (Exception)
			{
				throw;
			}
		}

		// Token: 0x06000548 RID: 1352 RVA: 0x00032C28 File Offset: 0x00030E28
		private MonSterClss method_0(string string_0)
		{
			foreach (MonSterClss monSterClss in Form12.List.Values)
			{
				bool flag = monSterClss.Name == string_0;
				bool flag2 = flag;
				if (flag2)
				{
					return monSterClss;
				}
			}
			return null;
		}

		// Token: 0x06000549 RID: 1353 RVA: 0x00032C9C File Offset: 0x00030E9C
		private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				MonSterClss monSterClss = this.method_0(this.comboBox1.SelectedItem.ToString());
				bool flag = monSterClss != null;
				bool flag2 = flag;
				if (flag2)
				{
					this.FLD_PID = monSterClss.FLD_PID;
					this.FLD_Name = monSterClss.Name;
					this.Rxjh_HP = monSterClss.Rxjh_HP;
					this.FLD_AT = (int)monSterClss.FLD_AT;
					this.FLD_DF = (int)monSterClss.FLD_DF;
					this.FLD_NPC = monSterClss.FLD_NPC;
					this.FLD_LEVEL = monSterClss.Level;
					this.FLD_EXP = monSterClss.Rxjh_Exp;
					this.FLD_BOSS = monSterClss.FLD_BOSS;
					this.FLD_AUTO = monSterClss.FLD_AUTO;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x0600054A RID: 1354 RVA: 0x00032D6C File Offset: 0x00030F6C
		private void button2_Click(object sender, EventArgs e)
		{
			try
			{
				for (int i = 0; i < int.Parse(this.textBox4.Text); i++)
				{
					Random random = new Random(World.GetRandomSeed());
					int num = random.Next(0, 2);
					double num2 = (double)float.Parse(this.textBox1.Text);
					double num3 = (double)float.Parse(this.textBox2.Text);
					double num4 = random.NextDouble() * (double)float.Parse(this.textBox3.Text);
					double num5 = random.NextDouble() * (double)float.Parse(this.textBox3.Text);
					double num6 = random.NextDouble() * (double)float.Parse(this.textBox3.Text);
					double num7 = random.NextDouble() * (double)float.Parse(this.textBox3.Text);
					bool flag = num == 0;
					bool flag2 = flag;
					if (flag2)
					{
						num2 = (double)(float.Parse(this.textBox1.Text) + (float)num4);
						num3 = (double)(float.Parse(this.textBox2.Text) + (float)num5);
					}
					else
					{
						num2 = (double)(float.Parse(this.textBox1.Text) - (float)num4);
						num3 = (double)(float.Parse(this.textBox2.Text) - (float)num5);
					}
					string text = string.Format("INSERT INTO TBL_XWWL_NPC ([FLD_PID] ,[FLD_X] ,[FLD_Z] ,[FLD_Y] ,[FLD_FACE0] ,[FLD_FACE] ,[FLD_MID] ,[FLD_NAME] ,[FLD_HP] ,[FLD_AT] ,[FLD_DF] ,[FLD_NPC],[FLD_NEWTIME] ,[FLD_LEVEL],[FLD_EXP] ,[FLD_AUTO],[FLD_BOSS]) VALUES ({0},{1}, {2}, {3},{4}, {5}, {6}, '{7}', {8}, {9}, {10}, {11}, {12}, {13}, {14}, {15}, {16})", new object[]
					{
						this.FLD_PID,
						(int)num2,
						15f,
						(int)num3,
						0,
						0,
						this.FLD_MAP,
						this.FLD_Name,
						this.Rxjh_HP,
						this.FLD_AT,
						this.FLD_DF,
						this.FLD_NPC,
						10,
						this.FLD_LEVEL,
						this.FLD_EXP,
						this.FLD_AUTO,
						this.FLD_BOSS
					});
					DBA.ExeSqlCommand(text, "PublicDb");
					Thread.Sleep(10);
				}
				MessageBox.Show("刷怪完成");
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x040002E9 RID: 745
		private static Dictionary<int, MonSterClss> List = new Dictionary<int, MonSterClss>();

		// Token: 0x040002EA RID: 746
		private int FLD_PID;

		// Token: 0x040002EB RID: 747
		private int FLD_MAP;

		// Token: 0x040002EC RID: 748
		private string FLD_Name = "未知";

		// Token: 0x040002ED RID: 749
		private int Rxjh_HP;

		// Token: 0x040002EE RID: 750
		private int FLD_AT;

		// Token: 0x040002EF RID: 751
		private int FLD_DF;

		// Token: 0x040002F0 RID: 752
		private int FLD_NPC;

		// Token: 0x040002F1 RID: 753
		private int FLD_LEVEL;

		// Token: 0x040002F2 RID: 754
		private int FLD_EXP;

		// Token: 0x040002F3 RID: 755
		private int FLD_BOSS;

		// Token: 0x040002F4 RID: 756
		private int FLD_AUTO;
	}
}
