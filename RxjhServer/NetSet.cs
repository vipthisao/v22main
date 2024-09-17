using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using RxjhServer.Network;

namespace RxjhServer
{
	// Token: 0x0200008F RID: 143
	public partial class NetSet : Form
	{
		// Token: 0x06000891 RID: 2193 RVA: 0x0000485E File Offset: 0x00002A5E
		public NetSet(TcpServer tcpServer_1)
		{
			this.InitializeComponent();
			this.tcpServer_0 = tcpServer_1;
		}

		// Token: 0x06000892 RID: 2194 RVA: 0x0005713C File Offset: 0x0005533C
		private void NetSet_Load(object sender, EventArgs e)
		{
			for (;;)
			{
				switch ((this.tcpServer_0.SendPolicy == SendPolicy.Pack) ? 1 : 6)
				{
				case 0:
					goto IL_3C;
				case 1:
					goto IL_3E;
				case 2:
				case 3:
				case 4:
					goto IL_40;
				case 6:
					goto IL_42;
				}
			}
			IL_3C:
			goto IL_7F;
			IL_3E:
			this.radioButton1.Checked = true;
			IL_40:
			goto IL_8D;
			IL_42:
			bool flag = this.tcpServer_0.SendPolicy == SendPolicy.Safe;
			bool flag2 = !flag;
			if (flag2)
			{
				this.radioButton3.Checked = true;
				goto IL_8E;
			}
			IL_7F:
			this.radioButton2.Checked = true;
			IL_8D:
			IL_8E:
			this.checkBox1.Checked = this.tcpServer_0.MarkSilence;
			this.textBox1.Text = this.tcpServer_0.WorkerThreadCount.ToString();
			this.textBox2.Text = this.tcpServer_0.AcceptSocketCount.ToString();
			this.textBox3.Text = this.tcpServer_0.SocketBufferSize.ToString();
			this.textBox4.Text = this.tcpServer_0.SocketListenQueue.ToString();
			this.textBox5.Text = this.tcpServer_0.FreeSocketObjLockTime.ToString();
			this.textBox6.Text = this.tcpServer_0.FreeSocketObjPool.ToString();
			this.textBox9.Text = this.tcpServer_0.FreeSocketObjHold.ToString();
			this.textBox8.Text = this.tcpServer_0.FreeBufferObjPool.ToString();
			this.textBox7.Text = this.tcpServer_0.FreeBufferObjHold.ToString();
		}

		// Token: 0x06000893 RID: 2195 RVA: 0x00057310 File Offset: 0x00055510
		private void checkBox1_CheckedChanged(object sender, EventArgs e)
		{
			bool @checked = this.checkBox1.Checked;
			bool flag = @checked;
			if (flag)
			{
				this.tcpServer_0.MarkSilence = true;
			}
			else
			{
				this.tcpServer_0.MarkSilence = false;
			}
		}

		// Token: 0x06000894 RID: 2196 RVA: 0x00057350 File Offset: 0x00055550
		private void button1_Click(object sender, EventArgs e)
		{
			try
			{
				this.tcpServer_0.WorkerThreadCount = uint.Parse(this.textBox1.Text);
				this.tcpServer_0.AcceptSocketCount = uint.Parse(this.textBox2.Text);
				this.tcpServer_0.SocketBufferSize = uint.Parse(this.textBox3.Text);
				this.tcpServer_0.SocketListenQueue = uint.Parse(this.textBox4.Text);
				this.tcpServer_0.FreeSocketObjLockTime = uint.Parse(this.textBox5.Text);
				this.tcpServer_0.FreeSocketObjPool = uint.Parse(this.textBox6.Text);
				this.tcpServer_0.FreeSocketObjHold = uint.Parse(this.textBox9.Text);
				this.tcpServer_0.FreeBufferObjPool = uint.Parse(this.textBox8.Text);
				this.tcpServer_0.FreeBufferObjHold = uint.Parse(this.textBox7.Text);
				MessageBox.Show("设置成功");
			}
			catch
			{
			}
		}

		// Token: 0x06000895 RID: 2197 RVA: 0x00004876 File Offset: 0x00002A76
		private void radioButton1_MouseClick(object sender, MouseEventArgs e)
		{
			this.tcpServer_0.SendPolicy = SendPolicy.Pack;
		}

		// Token: 0x06000896 RID: 2198 RVA: 0x00004886 File Offset: 0x00002A86
		private void radioButton2_MouseClick(object sender, MouseEventArgs e)
		{
			this.tcpServer_0.SendPolicy = SendPolicy.Safe;
		}

		// Token: 0x06000897 RID: 2199 RVA: 0x00004896 File Offset: 0x00002A96
		private void radioButton3_MouseClick(object sender, MouseEventArgs e)
		{
			this.tcpServer_0.SendPolicy = SendPolicy.Direct;
		}

		// Token: 0x040005B3 RID: 1459
		private TcpServer tcpServer_0;
	}
}
