using System;
using System.ComponentModel;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;
using RxjhServer.DbClss;

namespace RxjhServer
{
	// Token: 0x020000BE RID: 190
	public partial class StoneConfig : Form
	{
		// Token: 0x060011C4 RID: 4548 RVA: 0x00006361 File Offset: 0x00004561
		public StoneConfig()
		{
			this.InitializeComponent();
		}

		// Token: 0x060011C5 RID: 4549 RVA: 0x001AFB00 File Offset: 0x001ADD00
		private void 设置()
		{
			World.wf100 = int.Parse(this.textBox1.Text);
			World.wf95 = int.Parse(this.textBox3.Text);
			World.wf90 = int.Parse(this.textBox2.Text);
			World.wf85 = int.Parse(this.textBox12.Text);
			World.wf80 = int.Parse(this.textBox13.Text);
			World.wf78 = int.Parse(this.textBox14.Text);
			World.wf76 = int.Parse(this.textBox15.Text);
			World.wf74 = int.Parse(this.textBox16.Text);
			World.wf72 = int.Parse(this.textBox17.Text);
			World.wf70 = int.Parse(this.textBox18.Text);
			World.wf68 = int.Parse(this.textBox19.Text);
			World.wg35 = int.Parse(this.textBox5.Text);
			World.wg34 = int.Parse(this.textBox4.Text);
			World.wg33 = int.Parse(this.textBox7.Text);
			World.wg32 = int.Parse(this.textBox6.Text);
			World.wg31 = int.Parse(this.textBox9.Text);
			World.wg30 = int.Parse(this.textBox8.Text);
			World.wg29 = int.Parse(this.textBox11.Text);
			World.wg28 = int.Parse(this.textBox10.Text);
			World.wg27 = int.Parse(this.textBox44.Text);
			World.wg26 = int.Parse(this.textBox34.Text);
			World.wg25 = int.Parse(this.textBox33.Text);
			World.g25 = int.Parse(this.textBox25.Text);
			World.g24 = int.Parse(this.textBox24.Text);
			World.g23 = int.Parse(this.textBox23.Text);
			World.g22 = int.Parse(this.textBox22.Text);
			World.g21 = int.Parse(this.textBox21.Text);
			World.g20 = int.Parse(this.textBox20.Text);
			World.f15 = int.Parse(this.textBox31.Text);
			World.f14 = int.Parse(this.textBox30.Text);
			World.f13 = int.Parse(this.textBox29.Text);
			World.f12 = int.Parse(this.textBox28.Text);
			World.f11 = int.Parse(this.textBox27.Text);
			World.f10 = int.Parse(this.textBox26.Text);
		}

		// Token: 0x060011C6 RID: 4550 RVA: 0x001AFDD8 File Offset: 0x001ADFD8
		private int 写SoLieu(int type, int value, int 增减)
		{
			string text = string.Format("UPDATE TBL_XWWL_STONE SET FLD_TangGiam={0} WHERE FLD_TYPE={1} and FLD_VALUE={2}", 增减, type, value);
			try
			{
				bool flag = DBA.ExeSqlCommand(text, "PublicDb") == -1;
				bool flag2 = flag;
				if (flag2)
				{
					MessageBox.Show(string.Concat(new object[] { "写入表错误0,请KiemTra|", type, "|", value, "|", 增减 }));
					return -1;
				}
			}
			catch
			{
				MessageBox.Show(string.Concat(new object[] { "写入表错误1,请KiemTra|", type, "|", value, "|", 增减 }));
			}
			return -1;
		}

		// Token: 0x060011C7 RID: 4551 RVA: 0x001AFEC4 File Offset: 0x001AE0C4
		private void 写入()
		{
			this.写SoLieu(11, 100, int.Parse(this.textBox1.Text));
			Thread.Sleep(2);
			this.写SoLieu(11, 95, int.Parse(this.textBox3.Text));
			Thread.Sleep(2);
			this.写SoLieu(11, 90, int.Parse(this.textBox2.Text));
			Thread.Sleep(2);
			this.写SoLieu(11, 85, int.Parse(this.textBox12.Text));
			Thread.Sleep(2);
			this.写SoLieu(11, 80, int.Parse(this.textBox13.Text));
			Thread.Sleep(2);
			this.写SoLieu(11, 78, int.Parse(this.textBox14.Text));
			Thread.Sleep(2);
			this.写SoLieu(11, 76, int.Parse(this.textBox15.Text));
			Thread.Sleep(2);
			this.写SoLieu(11, 74, int.Parse(this.textBox16.Text));
			Thread.Sleep(2);
			this.写SoLieu(11, 72, int.Parse(this.textBox17.Text));
			Thread.Sleep(2);
			this.写SoLieu(11, 70, int.Parse(this.textBox18.Text));
			Thread.Sleep(2);
			this.写SoLieu(11, 68, int.Parse(this.textBox19.Text));
			Thread.Sleep(2);
			this.写SoLieu(7, 35, int.Parse(this.textBox5.Text));
			Thread.Sleep(2);
			this.写SoLieu(7, 34, int.Parse(this.textBox4.Text));
			Thread.Sleep(2);
			this.写SoLieu(7, 33, int.Parse(this.textBox7.Text));
			Thread.Sleep(2);
			this.写SoLieu(7, 32, int.Parse(this.textBox6.Text));
			Thread.Sleep(2);
			this.写SoLieu(7, 31, int.Parse(this.textBox9.Text));
			Thread.Sleep(2);
			this.写SoLieu(7, 30, int.Parse(this.textBox8.Text));
			Thread.Sleep(2);
			this.写SoLieu(7, 29, int.Parse(this.textBox11.Text));
			Thread.Sleep(2);
			this.写SoLieu(7, 28, int.Parse(this.textBox10.Text));
			Thread.Sleep(2);
			this.写SoLieu(7, 27, int.Parse(this.textBox44.Text));
			Thread.Sleep(2);
			this.写SoLieu(7, 26, int.Parse(this.textBox34.Text));
			Thread.Sleep(2);
			this.写SoLieu(7, 25, int.Parse(this.textBox33.Text));
			Thread.Sleep(2);
			this.写SoLieu(1, 25, int.Parse(this.textBox25.Text));
			Thread.Sleep(2);
			this.写SoLieu(1, 24, int.Parse(this.textBox24.Text));
			Thread.Sleep(2);
			this.写SoLieu(1, 23, int.Parse(this.textBox23.Text));
			Thread.Sleep(2);
			this.写SoLieu(1, 22, int.Parse(this.textBox22.Text));
			Thread.Sleep(2);
			this.写SoLieu(1, 21, int.Parse(this.textBox21.Text));
			Thread.Sleep(2);
			this.写SoLieu(1, 20, int.Parse(this.textBox20.Text));
			Thread.Sleep(2);
			this.写SoLieu(2, 15, int.Parse(this.textBox31.Text));
			Thread.Sleep(2);
			this.写SoLieu(2, 14, int.Parse(this.textBox30.Text));
			Thread.Sleep(2);
			this.写SoLieu(2, 13, int.Parse(this.textBox29.Text));
			Thread.Sleep(2);
			this.写SoLieu(2, 12, int.Parse(this.textBox28.Text));
			Thread.Sleep(2);
			this.写SoLieu(2, 11, int.Parse(this.textBox27.Text));
			Thread.Sleep(2);
			this.写SoLieu(2, 10, int.Parse(this.textBox26.Text));
		}

		// Token: 0x060011C8 RID: 4552 RVA: 0x001B0338 File Offset: 0x001AE538
		private void button1_Click(object sender, EventArgs e)
		{
			try
			{
				this.设置();
				this.写入();
				base.Close();
			}
			catch
			{
				MessageBox.Show("输入错误,请KiemTra!");
			}
		}

		// Token: 0x060011C9 RID: 4553 RVA: 0x001B0380 File Offset: 0x001AE580
		private void 读取()
		{
			this.textBox1.Text = World.wf100.ToString();
			this.textBox3.Text = World.wf95.ToString();
			this.textBox2.Text = World.wf90.ToString();
			this.textBox12.Text = World.wf85.ToString();
			this.textBox13.Text = World.wf80.ToString();
			this.textBox14.Text = World.wf78.ToString();
			this.textBox15.Text = World.wf76.ToString();
			this.textBox16.Text = World.wf74.ToString();
			this.textBox17.Text = World.wf72.ToString();
			this.textBox18.Text = World.wf70.ToString();
			this.textBox19.Text = World.wf68.ToString();
			this.textBox5.Text = World.wg35.ToString();
			this.textBox4.Text = World.wg34.ToString();
			this.textBox7.Text = World.wg33.ToString();
			this.textBox6.Text = World.wg32.ToString();
			this.textBox9.Text = World.wg31.ToString();
			this.textBox8.Text = World.wg30.ToString();
			this.textBox11.Text = World.wg29.ToString();
			this.textBox10.Text = World.wg28.ToString();
			this.textBox44.Text = World.wg27.ToString();
			this.textBox34.Text = World.wg26.ToString();
			this.textBox33.Text = World.wg25.ToString();
			this.textBox25.Text = World.g25.ToString();
			this.textBox24.Text = World.g24.ToString();
			this.textBox23.Text = World.g23.ToString();
			this.textBox22.Text = World.g22.ToString();
			this.textBox21.Text = World.g21.ToString();
			this.textBox20.Text = World.g20.ToString();
			this.textBox31.Text = World.f15.ToString();
			this.textBox30.Text = World.f14.ToString();
			this.textBox29.Text = World.f13.ToString();
			this.textBox28.Text = World.f12.ToString();
			this.textBox27.Text = World.f11.ToString();
			this.textBox26.Text = World.f10.ToString();
		}

		// Token: 0x060011CA RID: 4554 RVA: 0x00006379 File Offset: 0x00004579
		private void StoneConfig_Load(object sender, EventArgs e)
		{
			this.读取();
		}
	}
}
