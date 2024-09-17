using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Threading;
using System.Timers;
using System.Windows.Forms;
using RxjhServer.HelperTools;

namespace RxjhServer
{
	// Token: 0x020000BA RID: 186
	public partial class Show1 : Form
	{
		// Token: 0x06001196 RID: 4502 RVA: 0x00006285 File Offset: 0x00004485
		static Show1()
		{
			Show1.old_acctor_mc();
		}

		// Token: 0x06001197 RID: 4503 RVA: 0x0000628E File Offset: 0x0000448E
		public Show1()
		{
			this.InitializeComponent();
		}

		// Token: 0x06001198 RID: 4504 RVA: 0x00002F6D File Offset: 0x0000116D
		private void a(object sender, ElapsedEventArgs e)
		{
		}

		// Token: 0x06001199 RID: 4505 RVA: 0x00002F6D File Offset: 0x0000116D
		private void a(string A_0, int A_1)
		{
		}

		// Token: 0x0600119A RID: 4506 RVA: 0x001AE7DC File Offset: 0x001AC9DC
		[STAThread]
		private static void c()
		{
			try
			{
				Application.Run(new Show1());
			}
			catch (Exception ex)
			{
				string text = "Main Error";
				Exception ex2 = ex;
				MessageBox.Show(text + ((ex2 != null) ? ex2.ToString() : null));
			}
		}

		// Token: 0x0600119B RID: 4507 RVA: 0x00002F6D File Offset: 0x0000116D
		private void eval_a(object sender, EventArgs e)
		{
		}

		// Token: 0x0600119C RID: 4508 RVA: 0x00002F6D File Offset: 0x0000116D
		private void eval_a(object sender, FormClosingEventArgs e)
		{
		}

		// Token: 0x0600119D RID: 4509 RVA: 0x001AE82C File Offset: 0x001ACA2C
		private void eval_a(object sender, LayoutEventArgs e)
		{
			bool flag = this.KhungNen.Height != 0;
			if (flag)
			{
				Show1.b2 = this.KhungNen.Height;
			}
		}

		// Token: 0x0600119E RID: 4510 RVA: 0x001AE860 File Offset: 0x001ACA60
		private void eval_a(object sender, PaintEventArgs e)
		{
			try
			{
				Graphics graphics = e.Graphics;
				graphics.SmoothingMode = SmoothingMode.AntiAlias;
				graphics.PixelOffsetMode = PixelOffsetMode.None;
				int num = 0;
				foreach (TxtClass txtClass in Show1.f)
				{
					switch (txtClass.type)
					{
					case 0:
						graphics.DrawString(txtClass.Txt, Control.DefaultFont, Brushes.White, new Point(5, num += 17));
						break;
					case 1:
						graphics.DrawString(txtClass.Txt, Control.DefaultFont, Brushes.Green, new Point(5, num += 17));
						break;
					case 2:
						graphics.DrawString(txtClass.Txt, Control.DefaultFont, Brushes.Orange, new Point(5, num += 17));
						break;
					case 3:
						graphics.DrawString(txtClass.Txt, Control.DefaultFont, Brushes.Pink, new Point(5, num += 17));
						break;
					case 4:
						graphics.DrawString(txtClass.Txt, Control.DefaultFont, Brushes.Yellow, new Point(5, num += 17));
						break;
					case 5:
						graphics.DrawString(txtClass.Txt, Control.DefaultFont, Brushes.SaddleBrown, new Point(5, num += 17));
						break;
					case 6:
						graphics.DrawString(txtClass.Txt, Control.DefaultFont, Brushes.Red, new Point(5, num += 17));
						break;
					case 7:
						graphics.DrawString(txtClass.Txt, Control.DefaultFont, Brushes.White, new Point(5, num += 17));
						break;
					case 8:
						graphics.DrawString(txtClass.Txt, Control.DefaultFont, Brushes.Yellow, new Point(5, num += 17));
						break;
					case 9:
						graphics.DrawString(txtClass.Txt, Control.DefaultFont, Brushes.RoyalBlue, new Point(5, num += 17));
						break;
					case 10:
						graphics.DrawString(txtClass.Txt, Control.DefaultFont, Brushes.MediumSpringGreen, new Point(5, num += 17));
						break;
					case 11:
						graphics.DrawString(txtClass.Txt, Control.DefaultFont, Brushes.Teal, new Point(5, num += 17));
						break;
					case 12:
						graphics.DrawString(txtClass.Txt, Control.DefaultFont, Brushes.Teal, new Point(5, num += 17));
						break;
					case 13:
						graphics.DrawString(txtClass.Txt, Control.DefaultFont, Brushes.MediumVioletRed, new Point(5, num += 17));
						break;
					case 14:
						graphics.DrawString(txtClass.Txt, Control.DefaultFont, Brushes.Tan, new Point(5, num += 17));
						break;
					default:
						graphics.DrawString(txtClass.Txt, Control.DefaultFont, Brushes.Lime, new Point(5, num += 17));
						break;
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x0600119F RID: 4511 RVA: 0x001AEC14 File Offset: 0x001ACE14
		private void eval_a(byte[] toSendBuff, int length)
		{
			byte[] array = new byte[length + 15];
			array[0] = 170;
			array[1] = 85;
			Buffer.BlockCopy(BitConverter.GetBytes(length + 9), 0, array, 2, 2);
			Buffer.BlockCopy(toSendBuff, 0, array, 5, length);
			array[array.Length - 2] = 85;
			array[array.Length - 1] = 170;
			Console.WriteLine(Converter.ToString(array));
		}

		// Token: 0x060011A0 RID: 4512 RVA: 0x001AEC78 File Offset: 0x001ACE78
		private void eval_a6(object sender, EventArgs e)
		{
			this.KhungNen.Invalidate();
			DateTime.Now.Subtract(this.g);
		}

		// Token: 0x060011A1 RID: 4513 RVA: 0x00002F6D File Offset: 0x0000116D
		private void eval_a7(object sender, EventArgs e)
		{
		}

		// Token: 0x060011A2 RID: 4514 RVA: 0x00002F6D File Offset: 0x0000116D
		private void eval_a8(object sender, EventArgs e)
		{
		}

		// Token: 0x060011A3 RID: 4515 RVA: 0x00002F6D File Offset: 0x0000116D
		private void eval_a9(object sender, EventArgs e)
		{
		}

		// Token: 0x060011A4 RID: 4516 RVA: 0x000062AA File Offset: 0x000044AA
		private void eval_aa(object sender, EventArgs e)
		{
			new Thread(new ThreadStart(Form2.FlushAll2))
			{
				Name = "Timer Thread"
			}.Start();
		}

		// Token: 0x060011A5 RID: 4517 RVA: 0x000062D0 File Offset: 0x000044D0
		private void eval_ab(object sender, EventArgs e)
		{
			new Thread(new ThreadStart(Form2.FlushAll1))
			{
				Name = "Timer Thread"
			}.Start();
		}

		// Token: 0x060011A6 RID: 4518 RVA: 0x000038D1 File Offset: 0x00001AD1
		private void eval_ac(object sender, EventArgs e)
		{
			new BinIP().ShowDialog();
		}

		// Token: 0x060011A7 RID: 4519 RVA: 0x001AECA8 File Offset: 0x001ACEA8
		private void eval_ba(object sender, EventArgs e)
		{
			try
			{
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x060011A9 RID: 4521 RVA: 0x000062F6 File Offset: 0x000044F6
		private static void old_acctor_mc()
		{
			Show1.f = new List<TxtClass>();
			Show1.b2 = 300;
		}

		// Token: 0x060011AA RID: 4522 RVA: 0x001AF55C File Offset: 0x001AD75C
		public void method_0(byte[] toSendBuff, int len)
		{
			byte[] array = new byte[(int)(BitConverter.ToInt16(toSendBuff, 9) + 7)];
			Buffer.BlockCopy(toSendBuff, 5, array, 0, array.Length);
			this.eval_a(array, array.Length);
		}

		// Token: 0x060011AB RID: 4523 RVA: 0x001AF594 File Offset: 0x001AD794
		public static void WriteLine(int type, string txtt)
		{
			int num = Show1.b2 / 18;
			List<TxtClass> list = Show1.f;
			List<TxtClass> list2 = list;
			lock (list2)
			{
				Show1.f.Add(new TxtClass(type, string.Format("{0:HH:mm:ss}", DateTime.Now) + " | " + txtt));
				int count = Show1.f.Count;
				bool flag = num <= 0;
				if (flag)
				{
					num = 20;
				}
				bool flag2 = count > num;
				if (flag2)
				{
					for (int i = 0; i < count - num; i++)
					{
						Show1.f.RemoveAt(0);
					}
				}
			}
		}

		// Token: 0x060011AC RID: 4524 RVA: 0x001AF658 File Offset: 0x001AD858
		private void button1_Click(object sender, EventArgs e)
		{
			try
			{
				bool flag = this.NguoiNhan.Text != "";
				if (flag)
				{
					Show1.WriteLine(int.Parse(this.comboBox1.SelectedItem.ToString()), string.Concat(new string[]
					{
						this.NguoiGui.Text,
						" to ",
						this.NguoiNhan.Text,
						": ",
						this.TinNhan.Text
					}));
				}
				else
				{
					bool flag2 = this.comboBox1.SelectedItem.ToString() != "";
					if (flag2)
					{
						Show1.WriteLine(int.Parse(this.comboBox1.SelectedItem.ToString()), this.NguoiGui.Text + ": " + this.TinNhan.Text);
						Show1.WriteLine(int.Parse(this.comboBox1.SelectedItem.ToString()), this.NguoiGui.Text + ": " + this.TinNhan.Text);
					}
				}
				foreach (Players players in World.allConnectedChars.Values)
				{
					bool flag3 = this.NguoiNhan.Text != "";
					if (flag3)
					{
						bool flag4 = players.UserName.ToLower() == this.NguoiNhan.Text.ToLower() && this.TinNhan.Text.Length <= 100 && !players.ParseCommand(this.TinNhan.Text);
						if (flag4)
						{
							players.GameMessage(this.TinNhan.Text, int.Parse(this.comboBox1.SelectedItem.ToString()), this.NguoiGui.Text);
							break;
						}
					}
					else
					{
						bool flag5 = players != null;
						if (flag5)
						{
							players.GameMessage(this.TinNhan.Text, int.Parse(this.comboBox1.SelectedItem.ToString()), this.NguoiGui.Text);
						}
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x060011AD RID: 4525 RVA: 0x001AF8DC File Offset: 0x001ADADC
		private void CheckKeys(object sender, KeyPressEventArgs e)
		{
			bool flag = e.KeyChar == '\r' && this.TinNhan.Text != "";
			if (flag)
			{
				this.button1_Click(sender, e);
			}
		}

		// Token: 0x060011AE RID: 4526 RVA: 0x001AF91C File Offset: 0x001ADB1C
		private void TinNhan_TextChanged(object sender, EventArgs e)
		{
			try
			{
				bool flag = this.TinNhan.Text == "";
				if (flag)
				{
					this.button1.Enabled = false;
				}
				else
				{
					this.button1.Enabled = true;
				}
			}
			catch
			{
			}
		}

		// Token: 0x060011AF RID: 4527 RVA: 0x001AF97C File Offset: 0x001ADB7C
		public static void TB_Baotri()
		{
			bool flag = World.jlMsg == 1;
			if (flag)
			{
				Show1.WriteLine(0, "Tu dong thong bao bao tri !!!");
			}
			bool flag2 = World.AutoTbBaotri == 1 && World.TextTbBaotri != "";
			if (flag2)
			{
				foreach (Players players in World.allConnectedChars.Values)
				{
					players.GameMessage(World.TextTbBaotri, 8, "");
				}
			}
		}

		// Token: 0x060011B0 RID: 4528 RVA: 0x001AFA18 File Offset: 0x001ADC18
		private void checkBox1_CheckedChanged(object sender, EventArgs e)
		{
			bool @checked = this.checkBox1.Checked;
			if (@checked)
			{
				World.TextTbBaotri = this.TinNhan.Text;
				World.AutoTbBaotri = 1;
			}
			else
			{
				World.AutoTbBaotri = 0;
			}
		}

		// Token: 0x04000B1A RID: 2842
		private static int b2;

		// Token: 0x04000B1E RID: 2846
		private static List<TxtClass> f;

		// Token: 0x04000B1F RID: 2847
		private DateTime g = DateTime.Now;
	}
}
