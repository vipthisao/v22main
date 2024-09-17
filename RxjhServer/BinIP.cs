using System;
using System.ComponentModel;
using System.Drawing;
using System.Net;
using System.Windows.Forms;
using RxjhServer.DbClss;
using RxjhServer.Network;

namespace RxjhServer
{
	// Token: 0x02000037 RID: 55
	public partial class BinIP : Form
	{
		// Token: 0x060002FC RID: 764 RVA: 0x000031BE File Offset: 0x000013BE
		public BinIP()
		{
			this.InitializeComponent();
		}

		// Token: 0x060002FD RID: 765 RVA: 0x0001BCD8 File Offset: 0x00019ED8
		private void button1_Click(object sender, EventArgs e)
		{
			World.BlockIP = this.checkBox1.Checked;
			World.MaximumNumberOfConnectionsToTheGameLoginPort = (int)this.numericUpDown1.Value;
			World.AutomaticConnectionTime = (int)this.numericUpDown2.Value;
			World.MaximumConnectionTimeOfTheGameLoginPort = (int)this.numericUpDown3.Value;
			World.AutomaticallyOpenTheConnection = this.checkBox5.Checked;
			World.Disconnect = this.checkBox2.Checked;
			World.AddToFilterList = this.checkBox3.Checked;
			World.CloseTheConnection = this.checkBox4.Checked;
			Config.IniWriteValue("GameServer", "BlockIP", this.checkBox1.Checked.ToString());
			Config.IniWriteValue("GameServer", "AutomaticallyOpenTheConnection", this.checkBox5.Checked.ToString());
			Config.IniWriteValue("GameServer", "Disconnect", this.checkBox2.Checked.ToString());
			Config.IniWriteValue("GameServer", "AddToFilterList", this.checkBox3.Checked.ToString());
			Config.IniWriteValue("GameServer", "CloseTheConnection", this.checkBox4.Checked.ToString());
			Config.IniWriteValue("GameServer", "MaximumNumberOfConnectionsToTheGameLoginPort", this.numericUpDown1.Value.ToString());
			Config.IniWriteValue("GameServer", "AutomaticConnectionTime", this.numericUpDown2.Value.ToString());
			Config.IniWriteValue("GameServer", "MaximumConnectionTimeOfTheGameLoginPort", this.numericUpDown3.Value.ToString());
			base.Close();
		}

		// Token: 0x060002FE RID: 766 RVA: 0x000031CF File Offset: 0x000013CF
		private void BinIP_Load(object sender, EventArgs e)
		{
			this.bind();
			this.bind2();
			this.bind3();
		}

		// Token: 0x060002FF RID: 767 RVA: 0x0001BE94 File Offset: 0x0001A094
		public void bind3()
		{
			this.checkBox1.Checked = World.BlockIP;
			this.numericUpDown1.Value = World.MaximumNumberOfConnectionsToTheGameLoginPort;
			this.numericUpDown2.Value = World.AutomaticConnectionTime;
			this.numericUpDown3.Value = World.MaximumConnectionTimeOfTheGameLoginPort;
			this.checkBox5.Checked = World.AutomaticallyOpenTheConnection;
			this.checkBox2.Checked = World.Disconnect;
			this.checkBox3.Checked = World.AddToFilterList;
			this.checkBox4.Checked = World.CloseTheConnection;
		}

		// Token: 0x06000300 RID: 768 RVA: 0x0001BF3C File Offset: 0x0001A13C
		public void bind()
		{
			this.listView1.Items.Clear();
			foreach (IPAddress ipaddress in World.BipList)
			{
				this.listView1.Items.Insert(this.listView1.Items.Count, new ListViewItem(new string[] { ipaddress.ToString() }));
			}
		}

		// Token: 0x06000301 RID: 769 RVA: 0x0001BFD4 File Offset: 0x0001A1D4
		public void bind2()
		{
			this.listView2.Items.Clear();
			foreach (NetState netState in World.list.Values)
			{
				this.listView2.Items.Insert(this.listView2.Items.Count, new ListViewItem(new string[]
				{
					netState.WorldId.ToString(),
					netState.ToString()
				}));
			}
		}

		// Token: 0x06000302 RID: 770 RVA: 0x0001C07C File Offset: 0x0001A27C
		private void 删除ToolStripMenuItem_Click(object sender, EventArgs e)
		{
			bool flag = this.listView1.SelectedItems.Count > 0;
			bool flag2 = flag;
			if (flag2)
			{
				for (int i = 0; i < this.listView1.SelectedItems.Count; i++)
				{
					string text = this.listView1.SelectedItems[i].SubItems[0].Text;
					World.BipList.Remove(IPAddress.Parse(text));
					this.bind();
				}
			}
		}

		// Token: 0x06000303 RID: 771 RVA: 0x0001C104 File Offset: 0x0001A304
		private void toolStripMenuItem1_Click(object sender, EventArgs e)
		{
			bool flag = this.listView2.SelectedItems.Count <= 0;
			bool flag2 = !flag;
			if (flag2)
			{
				for (int i = 0; i < this.listView2.SelectedItems.Count; i++)
				{
					string text = this.listView2.SelectedItems[i].SubItems[0].Text;
					NetState netState;
					bool flag3 = World.list.TryGetValue(int.Parse(text), out netState);
					bool flag4 = flag3;
					if (flag4)
					{
						netState.Dispose();
					}
					this.bind2();
				}
			}
		}
	}
}
