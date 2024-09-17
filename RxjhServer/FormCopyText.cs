using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace RxjhServer
{
	// Token: 0x0200005F RID: 95
	public partial class FormCopyText : Form
	{
		// Token: 0x06000575 RID: 1397 RVA: 0x00003CF9 File Offset: 0x00001EF9
		public FormCopyText()
		{
			this.InitializeComponent();
			this.richTextBox.ScrollBars = RichTextBoxScrollBars.Both;
			this.updateTextBox = true;
		}

		// Token: 0x06000576 RID: 1398 RVA: 0x0003A464 File Offset: 0x00038664
		private void checkBox_ShowTextNew_CheckedChanged(object sender, EventArgs e)
		{
			bool @checked = this.cboxColor.Checked;
			bool flag = @checked;
			if (flag)
			{
				this.richTextBox.BackColor = Color.Black;
				this.richTextBox.Paint += this.CopyText_Panel_Paint;
			}
			else
			{
				this.richTextBox.BackColor = Color.White;
				this.richTextBox.Paint += this.CopyText_Panel_Paint;
			}
		}

		// Token: 0x06000577 RID: 1399 RVA: 0x0003A4DC File Offset: 0x000386DC
		private void CopyText_Panel_Paint(object sender, PaintEventArgs e)
		{
			try
			{
				bool flag = this.cboxColor.Checked && this.updateTextBox;
				bool flag2 = flag;
				if (flag2)
				{
					bool flag3 = false;
					foreach (TxtClass txtClass in FormCopyText.text)
					{
						int type = txtClass.type;
						switch (type)
						{
						case 0:
							this.AppendTrace(txtClass.Txt, Color.Lime);
							break;
						case 1:
							this.AppendTrace(txtClass.Txt, Color.Red);
							break;
						case 2:
							this.AppendTrace(txtClass.Txt, Color.Lime);
							break;
						case 3:
							this.AppendTrace(txtClass.Txt, Color.Green);
							break;
						case 4:
							goto IL_11E;
						case 5:
							goto IL_134;
						case 6:
							this.AppendTrace(txtClass.Txt, Color.Blue);
							break;
						default:
						{
							bool flag4 = type == 44;
							if (flag4)
							{
								goto IL_11E;
							}
							bool flag5 = type == 55;
							if (flag5)
							{
								goto IL_134;
							}
							this.AppendTrace(txtClass.Txt, Color.Lime);
							break;
						}
						}
						IL_119:
						flag3 = true;
						continue;
						IL_11E:
						this.AppendTrace(txtClass.Txt, Color.Teal);
						goto IL_119;
						IL_134:
						this.AppendTrace(txtClass.Txt, Color.DodgerBlue);
						goto IL_119;
					}
					bool flag6 = flag3;
					bool flag7 = flag6;
					if (flag7)
					{
						this.richTextBox.ScrollToCaret();
						this.richTextBox.Refresh();
						FormCopyText.text.Clear();
					}
				}
				else
				{
					bool flag8 = false;
					foreach (TxtClass txtClass2 in FormCopyText.text)
					{
						int type2 = txtClass2.type;
						switch (type2)
						{
						case 0:
							this.AppendTrace(txtClass2.Txt, Color.Lime);
							break;
						case 1:
							this.AppendTrace(txtClass2.Txt, Color.Red);
							break;
						case 2:
							this.AppendTrace(txtClass2.Txt, Color.Lime);
							break;
						case 3:
							this.AppendTrace(txtClass2.Txt, Color.Green);
							break;
						case 4:
							goto IL_29A;
						case 5:
							goto IL_2B0;
						case 6:
							this.AppendTrace(txtClass2.Txt, Color.Blue);
							break;
						default:
						{
							bool flag9 = type2 == 44;
							if (flag9)
							{
								goto IL_29A;
							}
							bool flag10 = type2 == 55;
							if (flag10)
							{
								goto IL_2B0;
							}
							this.AppendTrace(txtClass2.Txt, Color.Lime);
							break;
						}
						}
						IL_294:
						flag8 = true;
						continue;
						IL_29A:
						this.AppendTrace(txtClass2.Txt, Color.Teal);
						goto IL_294;
						IL_2B0:
						this.AppendTrace(txtClass2.Txt, Color.DodgerBlue);
						goto IL_294;
					}
					bool flag11 = flag8;
					bool flag12 = flag11;
					if (flag12)
					{
						this.richTextBox.ScrollToCaret();
						this.richTextBox.Refresh();
						FormCopyText.text.Clear();
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000578 RID: 1400 RVA: 0x0003A854 File Offset: 0x00038A54
		private void GraphPanel_Paint_new(object sender, PaintEventArgs e)
		{
			try
			{
			}
			catch
			{
			}
			try
			{
				bool flag = this.cboxColor.Checked && this.updateTextBox;
				bool flag2 = flag;
				if (flag2)
				{
					bool flag3 = false;
					foreach (TxtClass txtClass in FormCopyText.text)
					{
						int type = txtClass.type;
						switch (type)
						{
						case 0:
							this.AppendTrace(txtClass.Txt, Color.Lime);
							break;
						case 1:
							this.AppendTrace(txtClass.Txt, Color.Red);
							break;
						case 2:
							this.AppendTrace(txtClass.Txt, Color.Lime);
							break;
						case 3:
							this.AppendTrace(txtClass.Txt, Color.Green);
							break;
						case 4:
							goto IL_128;
						case 5:
							goto IL_13E;
						case 6:
							this.AppendTrace(txtClass.Txt, Color.Blue);
							break;
						default:
						{
							bool flag4 = type == 44;
							if (flag4)
							{
								goto IL_128;
							}
							bool flag5 = type == 55;
							if (flag5)
							{
								goto IL_13E;
							}
							this.AppendTrace(txtClass.Txt, Color.Lime);
							break;
						}
						}
						IL_123:
						flag3 = true;
						continue;
						IL_128:
						this.AppendTrace(txtClass.Txt, Color.Teal);
						goto IL_123;
						IL_13E:
						this.AppendTrace(txtClass.Txt, Color.DodgerBlue);
						goto IL_123;
					}
					bool flag6 = flag3;
					bool flag7 = flag6;
					if (flag7)
					{
						this.richTextBox.ScrollToCaret();
						this.richTextBox.Refresh();
					}
				}
				else
				{
					bool flag8 = false;
					foreach (TxtClass txtClass2 in FormCopyText.text)
					{
						int type2 = txtClass2.type;
						switch (type2)
						{
						case 0:
							this.AppendTrace(txtClass2.Txt, Color.Lime);
							break;
						case 1:
							this.AppendTrace(txtClass2.Txt, Color.Red);
							break;
						case 2:
							this.AppendTrace(txtClass2.Txt, Color.Lime);
							break;
						case 3:
							this.AppendTrace(txtClass2.Txt, Color.Green);
							break;
						case 4:
							goto IL_299;
						case 5:
							goto IL_2AF;
						case 6:
							this.AppendTrace(txtClass2.Txt, Color.Blue);
							break;
						default:
						{
							bool flag9 = type2 == 44;
							if (flag9)
							{
								goto IL_299;
							}
							bool flag10 = type2 == 55;
							if (flag10)
							{
								goto IL_2AF;
							}
							this.AppendTrace(txtClass2.Txt, Color.Lime);
							break;
						}
						}
						IL_293:
						flag8 = true;
						continue;
						IL_299:
						this.AppendTrace(txtClass2.Txt, Color.Teal);
						goto IL_293;
						IL_2AF:
						this.AppendTrace(txtClass2.Txt, Color.DodgerBlue);
						goto IL_293;
					}
					bool flag11 = flag8;
					bool flag12 = flag11;
					if (flag12)
					{
						this.richTextBox.ScrollToCaret();
						this.richTextBox.Refresh();
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000579 RID: 1401 RVA: 0x0003ABD8 File Offset: 0x00038DD8
		public void AppendTrace(string text, Color textcolor)
		{
			int num = 102400;
			int num2 = num / 4;
			bool flag = this.richTextBox.Text.Length > num;
			bool flag2 = flag;
			if (flag2)
			{
				int num3 = this.richTextBox.Text.IndexOf('\n', num2) + 1;
				bool flag3 = num3 < num2;
				bool flag4 = flag3;
				if (flag4)
				{
					num3 = num2;
				}
				this.richTextBox.Select(0, num3);
				this.richTextBox.ReadOnly = false;
				this.richTextBox.SelectedText = "";
				this.richTextBox.ReadOnly = true;
			}
			try
			{
				this.richTextBox.SelectionStart = this.richTextBox.Text.Length;
				this.richTextBox.SelectionLength = 0;
				this.richTextBox.SelectionColor = textcolor;
				this.richTextBox.AppendText(text + Environment.NewLine);
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x0600057A RID: 1402 RVA: 0x00003D2C File Offset: 0x00001F2C
		private void richTextBox_MouseEnter(object sender, EventArgs e)
		{
			this.updateTextBox = false;
		}

		// Token: 0x0600057B RID: 1403 RVA: 0x00003D36 File Offset: 0x00001F36
		private void richTextBox_MouseLeave(object sender, EventArgs e)
		{
			this.updateTextBox = true;
		}

		// Token: 0x0600057C RID: 1404 RVA: 0x00002F6D File Offset: 0x0000116D
		private void richTextBox_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x0400037F RID: 895
		public static List<TxtClass> text = new List<TxtClass>();

		// Token: 0x04000380 RID: 896
		private bool updateTextBox = true;
	}
}
