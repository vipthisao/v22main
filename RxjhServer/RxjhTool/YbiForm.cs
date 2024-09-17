using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using RxjhServer.DbClss;

namespace RxjhTool
{
	// Token: 0x0200002D RID: 45
	public partial class YbiForm : Form
	{
		// Token: 0x06000210 RID: 528 RVA: 0x0000D36C File Offset: 0x0000B56C
		public YbiForm()
		{
			this.InitializeComponent();
			int num = 0;
			do
			{
				this.byte_1A24628[num] = (byte)(((num >> 4) & 1) | ((num >> 2) & 24) | ((num >> 1) & 64) | (2 * ((num & 3) | (4 * ((num & 4) | (2 * (num & 248)))))));
				num++;
			}
			while (num < 256);
		}

		// Token: 0x06000211 RID: 529 RVA: 0x0000D4AC File Offset: 0x0000B6AC
		private void 打开YBIToolStripMenuItem_Click(object sender, EventArgs e)
		{
			OpenFileDialog openFileDialog = new OpenFileDialog();
			openFileDialog.Filter = "cfg   files   (*.cfg)|*.cfg|All   files   (*.*)|*.*";
			openFileDialog.FilterIndex = 1;
			openFileDialog.RestoreDirectory = true;
			bool flag = openFileDialog.ShowDialog() == DialogResult.OK;
			bool flag2 = flag;
			if (flag2)
			{
				Stream stream;
				bool flag3 = (stream = openFileDialog.OpenFile()) != null;
				bool flag4 = flag3;
				if (flag4)
				{
					BinaryReader binaryReader = new BinaryReader(stream);
					using (FileStream fileStream = new FileStream("YBi.cfg.bak", FileMode.Create, FileAccess.Write, FileShare.Read))
					{
						int num = binaryReader.ReadInt32();
						int num2 = binaryReader.ReadInt32();
						fileStream.Write(BitConverter.GetBytes(num), 0, 4);
						fileStream.Write(BitConverter.GetBytes(num2), 0, 4);
						byte[] array = new byte[4];
						while (binaryReader.Read(array, 0, 4) > 0)
						{
							fileStream.Write(BitConverter.GetBytes(YbiForm.YbiDecrypt(BitConverter.ToUInt32(array, 0), 0)), 0, 4);
						}
					}
					stream.Close();
				}
				this.读VatPham全();
			}
		}

		// Token: 0x06000212 RID: 530 RVA: 0x0000D5C4 File Offset: 0x0000B7C4
		private void 读VatPham全()
		{
			using (FileStream fileStream = new FileStream("YBi.cfg.bak", FileMode.Open, FileAccess.Read, FileShare.Read))
			{
				BinaryReader binaryReader = new BinaryReader(fileStream);
				binaryReader.ReadInt32();
				binaryReader.ReadInt32();
				this.读取SoLieu(binaryReader, 852, 11000, ref this.VatPham);
				this.读取SoLieu(binaryReader, 64, 1, ref this.KEY);
				this.读取SoLieu(binaryReader, 6736, 1024, ref this.VoCong);
				this.读取SoLieu(binaryReader, 1388, 1024, ref this.KhiCong);
				this.读取SoLieu(binaryReader, 72, 128, ref this.称号);
				this.读取SoLieu(binaryReader, 64, 2048, ref this.屏蔽1);
				this.读取SoLieu(binaryReader, 128, 2048, ref this.屏蔽2);
				this.读取SoLieu(binaryReader, 7860, 2048, ref this.NPC);
				this.读取SoLieu(binaryReader, 16, 6, ref this.未知1);
				this.读取SoLieu(binaryReader, 100, 1024, ref this.TenBanDo);
				this.读取SoLieu(binaryReader, 96, 1024, ref this.未知2);
			}
			this.显示VatPhamTen();
		}

		// Token: 0x06000213 RID: 531 RVA: 0x0000D718 File Offset: 0x0000B918
		private void 显示VatPhamTen()
		{
			YbiForm.ybidate.Clear();
			for (int i = 0; i < 11000; i++)
			{
				int num = 0;
				int num2 = 0;
				YbiClass ybiClass = new YbiClass();
				byte[] array = new byte[852];
				Buffer.BlockCopy(this.VatPham, i * array.Length, array, 0, array.Length);
				bool flag = BitConverter.ToInt32(array, 0) == 0;
				bool flag2 = flag;
				if (flag2)
				{
					break;
				}
				string text = Encoding.Default.GetString(array, 8, 64).Replace("\0", string.Empty).Replace('\'', ' ');
				bool flag3 = text.Length == 0;
				bool flag4 = flag3;
				if (flag4)
				{
					text = "未知VatPham(待命名)";
				}
				string text2 = Encoding.Default.GetString(array, 156, 256).Replace("\0", string.Empty).Replace('\'', ' ');
				bool flag5 = text2.Length == 0 || text2 == " ";
				bool flag6 = flag5;
				if (flag6)
				{
					text2 = text;
				}
				int num3 = (int)array[80];
				this.listBox1.Items.Add(text);
				int num4 = BitConverter.ToInt32(array, 0);
				int num5 = (int)BitConverter.ToInt16(array, 96);
				ybiClass.FLD_PID = num4;
				ybiClass.FLD_Name = text;
				ybiClass.FLD_MieuTa = text2;
				ybiClass.FLD_ZX = (int)array[73];
				ybiClass.FLD_RESIDE1 = (int)array[74];
				ybiClass.FLD_LEVEL = (int)BitConverter.ToInt16(array, 76);
				ybiClass.FLD_JOB_LEVEL = (int)array[78];
				ybiClass.FLD_SEX = (int)array[79];
				ybiClass.FLD_WEIGHT = (int)BitConverter.ToInt16(array, 82);
				ybiClass.FLD_AT1 = (int)BitConverter.ToInt16(array, 84);
				ybiClass.FLD_AT2 = (int)BitConverter.ToInt16(array, 86);
				ybiClass.FLD_DF = (int)BitConverter.ToInt16(array, 88);
				ybiClass.FLD_NJ = num5;
				ybiClass.FLD_MONEY = BitConverter.ToInt32(array, 100);
				ybiClass.FLD_EL = (int)BitConverter.ToInt16(array, 113);
				ybiClass.FLD_MM1 = BitConverter.ToInt32(array, 108);
				ybiClass.FLD_MM2 = BitConverter.ToInt32(array, 100);
				switch (ybiClass.FLD_RESIDE1)
				{
				case 11:
					ybiClass.FLD_RESIDE1 = 6;
					break;
				case 12:
					ybiClass.FLD_RESIDE1 = 7;
					break;
				case 13:
					ybiClass.FLD_RESIDE1 = 8;
					break;
				case 14:
					ybiClass.FLD_RESIDE1 = 9;
					break;
				case 15:
					ybiClass.FLD_RESIDE1 = 10;
					break;
				case 16:
					ybiClass.FLD_RESIDE1 = 10;
					break;
				case 17:
					ybiClass.FLD_RESIDE1 = 11;
					break;
				case 18:
					ybiClass.FLD_RESIDE1 = 12;
					break;
				case 19:
					ybiClass.FLD_RESIDE1 = 13;
					break;
				}
				switch (num3)
				{
				case 1:
					ybiClass.FLD_RESIDE2 = 1;
					break;
				case 2:
					ybiClass.FLD_RESIDE2 = 2;
					break;
				case 3:
					ybiClass.FLD_RESIDE2 = 4;
					break;
				case 4:
					ybiClass.FLD_RESIDE2 = 5;
					break;
				case 5:
					ybiClass.FLD_RESIDE2 = 6;
					break;
				case 6:
					ybiClass.FLD_RESIDE2 = 7;
					break;
				case 7:
					ybiClass.FLD_RESIDE2 = 8;
					break;
				case 8:
					ybiClass.FLD_RESIDE2 = 10;
					break;
				case 9:
					ybiClass.FLD_RESIDE2 = 12;
					break;
				case 10:
					ybiClass.FLD_RESIDE2 = 16;
					break;
				case 11:
					ybiClass.FLD_RESIDE2 = 18;
					break;
				case 12:
					ybiClass.FLD_RESIDE2 = 16;
					break;
				case 19:
					ybiClass.FLD_RESIDE2 = 19;
					break;
				case 21:
					ybiClass.FLD_RESIDE2 = 14;
					break;
				case 22:
					ybiClass.FLD_RESIDE2 = 15;
					break;
				}
				ybiClass.FLD_WX = BitConverter.ToInt32(array, 412);
				ybiClass.FLD_WXJD = BitConverter.ToInt32(array, 416);
				bool flag7 = num4 > 900000001 && num4 < 1000000000;
				bool flag8 = flag7;
				if (flag8)
				{
					num = 1;
				}
				ybiClass.FLD_QUESTITEM = num;
				bool flag9 = num4.ToString().Contains("1008000") || num4.ToString().Contains("16900") || num4.ToString().Contains("26900") || num4.ToString().Contains("1007000");
				bool flag10 = flag9;
				if (flag10)
				{
					num2 = 1;
				}
				ybiClass.FLD_TYPE = num2;
				ybiClass.FLD_QGSLL = BitConverter.ToInt32(array, 412);
				bool flag11 = num5 != 0;
				bool flag12 = flag11;
				if (flag12)
				{
					string text3 = "2000000";
					switch (num5.ToString().Length)
					{
					case 1:
						text3 = "200000000";
						break;
					case 2:
						text3 = "20000000";
						break;
					case 4:
						text3 = "200000";
						break;
					}
					int.Parse(text3 + num5.ToString());
				}
				bool flag13 = ybiClass.FLD_Name.Contains("升天一式 ") || ybiClass.FLD_Name.Contains("升天二式 ") || ybiClass.FLD_Name.Contains("升天三式 ") || ybiClass.FLD_Name.Contains("升天四式 ");
				bool flag14 = flag13;
				if (flag14)
				{
					ybiClass.FLD_RESIDE2 = 19;
				}
				bool flag15 = ybiClass.FLD_Name.Contains("KhiCong");
				bool flag16 = flag15;
				if (flag16)
				{
					ybiClass.FLD_RESIDE2 = 19;
					ybiClass.FLD_MAGIC1 = 0;
					ybiClass.FLD_WXJD = 0;
				}
				bool flag17 = ybiClass.FLD_Name.Contains("灵宠 ");
				bool flag18 = flag17;
				if (flag18)
				{
					ybiClass.FLD_RESIDE2 = 16;
				}
				bool flag19 = ybiClass.FLD_Name.Contains("灵宠月兔") || ybiClass.FLD_Name.Contains(" 灵宠龙猫");
				bool flag20 = flag19;
				if (flag20)
				{
					ybiClass.FLD_RESIDE2 = 16;
				}
				bool flag21 = ybiClass.FLD_Name.Contains("灵宠小白熊") || ybiClass.FLD_Name.Contains("灵宠龙猫") || ybiClass.FLD_Name.Contains("灵宠小白熊");
				bool flag22 = flag21;
				if (flag22)
				{
					ybiClass.FLD_RESIDE2 = 16;
				}
				bool flag23 = ybiClass.FLD_Name.Contains("箱");
				bool flag24 = flag23;
				if (flag24)
				{
					ybiClass.FLD_RESIDE2 = 17;
				}
				bool flag25 = ybiClass.FLD_Name.Contains("真-");
				bool flag26 = flag25;
				if (flag26)
				{
					ybiClass.FLD_TZ = 1;
				}
				bool flag27 = ybiClass.FLD_Name.Contains("天元") || ybiClass.FLD_Name.Contains("轩舞") || ybiClass.FLD_Name.Contains("浩天");
				bool flag28 = flag27;
				if (flag28)
				{
					ybiClass.FLD_TZ = 1;
				}
				bool flag29 = ybiClass.FLD_Name.Contains("邪元") || ybiClass.FLD_Name.Contains("赤夜") || ybiClass.FLD_Name.Contains("魔渊");
				bool flag30 = flag29;
				if (flag30)
				{
					ybiClass.FLD_TZ = 1;
				}
				bool flag31 = ybiClass.FLD_Name.Contains("真武圣");
				bool flag32 = flag31;
				if (flag32)
				{
					ybiClass.FLD_TZ = 1;
				}
				bool flag33 = ybiClass.FLD_Name.Contains("月光圣");
				bool flag34 = flag33;
				if (flag34)
				{
					ybiClass.FLD_TZ = 1;
				}
				bool flag35 = ybiClass.FLD_Name.Contains("真武血");
				bool flag36 = flag35;
				if (flag36)
				{
					ybiClass.FLD_TZ = 1;
				}
				bool flag37 = ybiClass.FLD_Name.Contains("月光血");
				bool flag38 = flag37;
				if (flag38)
				{
					ybiClass.FLD_TZ = 1;
				}
				bool flag39 = ybiClass.FLD_Name.Contains("未完成");
				bool flag40 = flag39;
				if (flag40)
				{
					ybiClass.FLD_TZ = 1;
				}
				bool flag41 = ybiClass.FLD_Name.Contains("神龙");
				bool flag42 = flag41;
				if (flag42)
				{
					ybiClass.FLD_TZ = 1;
					ybiClass.FLD_NJ = 1000;
				}
				bool flag43 = ybiClass.FLD_Name.Contains("飞流");
				bool flag44 = flag43;
				if (flag44)
				{
					ybiClass.FLD_TZ = 1;
					ybiClass.FLD_NJ = 1000;
				}
				bool flag45 = ybiClass.FLD_Name.Contains("CuongHoa石") || ybiClass.FLD_Name.Contains("高级CuongHoa石");
				bool flag46 = flag45;
				if (flag46)
				{
					ybiClass.FLD_SIDE = 1;
				}
				bool flag47 = ybiClass.FLD_Name.Contains("纹龙") || ybiClass.FLD_Name.Contains("绣龙") || ybiClass.FLD_Name.Contains("金龙");
				bool flag48 = flag47;
				if (flag48)
				{
					ybiClass.FLD_NJ = 1000;
				}
				bool flag49 = ybiClass.FLD_Name == "玄武" || ybiClass.FLD_Name == "北天玄武Dao" || ybiClass.FLD_Name.Contains("玄武龙啸");
				bool flag50 = flag49;
				if (flag50)
				{
					ybiClass.FLD_NJ = 1000;
				}
				bool flag51 = ybiClass.FLD_Name == "青龙" || ybiClass.FLD_Name == "青天青龙Kiem" || ybiClass.FLD_Name.Contains("青龙缠天");
				bool flag52 = flag51;
				if (flag52)
				{
					ybiClass.FLD_NJ = 1000;
				}
				bool flag53 = ybiClass.FLD_Name == "朱雀" || ybiClass.FLD_Name == "南天朱雀Cung" || ybiClass.FLD_Name.Contains("朱雀覆火");
				bool flag54 = flag53;
				if (flag54)
				{
					ybiClass.FLD_NJ = 1000;
				}
				bool flag55 = ybiClass.FLD_Name == "麒麟" || ybiClass.FLD_Name == "中天麒麟Thuong" || ybiClass.FLD_Name.Contains("麒麟踏宇");
				bool flag56 = flag55;
				if (flag56)
				{
					ybiClass.FLD_NJ = 1000;
				}
				bool flag57 = ybiClass.FLD_Name == "白虎" || ybiClass.FLD_Name == "西天白虎扇" || ybiClass.FLD_Name.Contains("虎扇吞日");
				bool flag58 = flag57;
				if (flag58)
				{
					ybiClass.FLD_NJ = 1000;
				}
				bool flag59 = ybiClass.FLD_Name == "鬼牙" || ybiClass.FLD_Name == "玄天鬼牙刃" || ybiClass.FLD_Name.Contains("天兆鬼牙");
				bool flag60 = flag59;
				if (flag60)
				{
					ybiClass.FLD_NJ = 1000;
				}
				bool flag61 = ybiClass.FLD_Name == "鳳凰" || ybiClass.FLD_Name == "齐天凤凰琴" || ybiClass.FLD_Name.Contains("凤凰栾鸣");
				bool flag62 = flag61;
				if (flag62)
				{
					ybiClass.FLD_NJ = 1000;
				}
				ybiClass.FLD_MAGIC1 = 0;
				ybiClass.FLD_SIDE = ((num == 1) ? 1 : 0);
				ybiClass.FLD_MAGIC2 = 0;
				ybiClass.FLD_MAGIC3 = 0;
				ybiClass.FLD_MAGIC4 = 0;
				ybiClass.FLD_MAGIC5 = 0;
				ybiClass.FLD_byte = array;
				bool flag63 = !YbiForm.ybidate.ContainsKey(num4);
				bool flag64 = flag63;
				if (flag64)
				{
					YbiForm.ybidate.Add(num4, ybiClass);
				}
			}
			this.label28.Text = this.listBox1.Items.Count.ToString();
		}

		// Token: 0x06000214 RID: 532 RVA: 0x0000E2A8 File Offset: 0x0000C4A8
		private void SaveYBIToolStripMenuItem_Click(object sender, EventArgs e)
		{
			try
			{
				bool flag = this.listBox1.Items.Count == 0;
				bool flag2 = flag;
				if (flag2)
				{
					MessageBox.Show("请先打开Ybi.cfg文件!", "NhacNho");
				}
				else
				{
					using (FileStream fileStream = new FileStream("YBi.cfg.bak", FileMode.Open, FileAccess.Read, FileShare.Read))
					{
						using (FileStream fileStream2 = new FileStream("YBi.cfg1.bak", FileMode.Create, FileAccess.Write, FileShare.Read))
						{
							using (BinaryReader binaryReader = new BinaryReader(fileStream))
							{
								fileStream2.Write(BitConverter.GetBytes(binaryReader.ReadInt32()), 0, 4);
								fileStream2.Write(BitConverter.GetBytes(binaryReader.ReadInt32()), 0, 4);
								int num = 8;
								fileStream2.Seek(8L, SeekOrigin.Begin);
								foreach (YbiClass ybiClass in YbiForm.ybidate.Values)
								{
									byte[] fld_byte = ybiClass.FLD_byte;
									byte[] bytes = Encoding.Default.GetBytes(ybiClass.FLD_Name + "\0");
									byte[] bytes2 = Encoding.Default.GetBytes(ybiClass.FLD_MieuTa + "\0");
									Buffer.BlockCopy(BitConverter.GetBytes(ybiClass.FLD_PID), 0, fld_byte, 0, 4);
									Buffer.BlockCopy(BitConverter.GetBytes(ybiClass.FLD_JOB_LEVEL), 0, fld_byte, 78, 1);
									Buffer.BlockCopy(BitConverter.GetBytes(ybiClass.FLD_ZX), 0, fld_byte, 73, 1);
									Buffer.BlockCopy(BitConverter.GetBytes(ybiClass.FLD_RESIDE1), 0, fld_byte, 74, 1);
									Buffer.BlockCopy(BitConverter.GetBytes(ybiClass.FLD_LEVEL), 0, fld_byte, 76, 2);
									Buffer.BlockCopy(BitConverter.GetBytes(ybiClass.FLD_SEX), 0, fld_byte, 79, 1);
									Buffer.BlockCopy(BitConverter.GetBytes(ybiClass.FLD_RESIDE2), 0, fld_byte, 80, 2);
									Buffer.BlockCopy(BitConverter.GetBytes(ybiClass.FLD_WEIGHT), 0, fld_byte, 82, 2);
									Buffer.BlockCopy(BitConverter.GetBytes(ybiClass.FLD_AT1), 0, fld_byte, 84, 2);
									Buffer.BlockCopy(BitConverter.GetBytes(ybiClass.FLD_AT2), 0, fld_byte, 86, 2);
									Buffer.BlockCopy(BitConverter.GetBytes(ybiClass.FLD_DF), 0, fld_byte, 88, 2);
									Buffer.BlockCopy(BitConverter.GetBytes(ybiClass.FLD_NJ), 0, fld_byte, 96, 2);
									Buffer.BlockCopy(BitConverter.GetBytes(ybiClass.FLD_MONEY), 0, fld_byte, 100, 4);
									Buffer.BlockCopy(BitConverter.GetBytes(ybiClass.FLD_EL), 0, fld_byte, 113, 2);
									Buffer.BlockCopy(BitConverter.GetBytes(ybiClass.FLD_WX), 0, fld_byte, 372, 4);
									Buffer.BlockCopy(BitConverter.GetBytes(ybiClass.FLD_WXJD), 0, fld_byte, 376, 4);
									Buffer.BlockCopy(bytes, 0, fld_byte, 8, bytes.Length);
									Buffer.BlockCopy(bytes2, 0, fld_byte, 156, bytes2.Length);
									fileStream2.Write(fld_byte, 0, fld_byte.Length);
									num += 852;
								}
								fileStream.Seek((long)num, SeekOrigin.Begin);
								byte[] array = new byte[4];
								while (binaryReader.Read(array, 0, 4) > 0)
								{
									fileStream2.Write(array, 0, array.Length);
								}
							}
						}
					}
					this.生成新的文件ybi();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.ToString(), "错误");
			}
		}

		// Token: 0x06000215 RID: 533 RVA: 0x0000E690 File Offset: 0x0000C890
		private void 生成新的文件ybi()
		{
			try
			{
				using (FileStream fileStream = new FileStream("YBi.cfg1.bak", FileMode.Open, FileAccess.Read, FileShare.Read))
				{
					using (FileStream fileStream2 = new FileStream("YBiNew.cfg", FileMode.Create, FileAccess.Write, FileShare.Read))
					{
						BinaryReader binaryReader = new BinaryReader(fileStream);
						fileStream2.Write(BitConverter.GetBytes(binaryReader.ReadInt32()), 0, 4);
						fileStream2.Write(BitConverter.GetBytes(binaryReader.ReadInt32()), 0, 4);
						byte[] array = new byte[4];
						while (binaryReader.Read(array, 0, 4) > 0)
						{
							fileStream2.Write(BitConverter.GetBytes(YbiForm.YbiDecrypt(BitConverter.ToUInt32(array, 0), 1)), 0, 4);
						}
					}
				}
				MessageBox.Show("完成,新的文件为'YBiNew.cfg'", "NhacNho");
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.ToString(), "错误");
			}
		}

		// Token: 0x06000216 RID: 534 RVA: 0x0000E794 File Offset: 0x0000C994
		private YbiClass getitem(string name)
		{
			foreach (YbiClass ybiClass in YbiForm.ybidate.Values)
			{
				bool flag = ybiClass.FLD_Name == name;
				bool flag2 = flag;
				if (flag2)
				{
					return ybiClass;
				}
			}
			return null;
		}

		// Token: 0x06000217 RID: 535 RVA: 0x0000E808 File Offset: 0x0000CA08
		private YbiClass getitem(int pid)
		{
			foreach (YbiClass ybiClass in YbiForm.ybidate.Values)
			{
				bool flag = ybiClass.FLD_PID == pid;
				bool flag2 = flag;
				if (flag2)
				{
					return ybiClass;
				}
			}
			return null;
		}

		// Token: 0x06000218 RID: 536 RVA: 0x0000E87C File Offset: 0x0000CA7C
		public static int YbiDecrypt(uint pValue, int inlen)
		{
			int num = 0;
			int num2 = 0;
			while (pValue > 0U)
			{
				int num3 = (int)(pValue & 4294967294U);
				int num4 = (int)((ulong)pValue - (ulong)((long)num3));
				pValue >>= 1;
				bool flag = num4 > 0;
				bool flag2 = flag;
				if (flag2)
				{
					int num5 = (int)((inlen != 0) ? YbiForm.key[num2 + 32] : YbiForm.key[num2]);
					num += num4 << num5;
				}
				num2++;
			}
			return num;
		}

		// Token: 0x06000219 RID: 537 RVA: 0x0000E8EC File Offset: 0x0000CAEC
		public void 读取SoLieu(BinaryReader tdbReader, int Size, int Count, ref byte[] SoLieu)
		{
			for (int i = 0; i < Count; i++)
			{
				byte[] array = new byte[Size];
				tdbReader.Read(array, 0, array.Length);
				Buffer.BlockCopy(array, 0, SoLieu, i * array.Length, array.Length);
			}
		}

		// Token: 0x0600021A RID: 538 RVA: 0x00002F3B File Offset: 0x0000113B
		private void YbiForm_Load(object sender, EventArgs e)
		{
			this.label28.Text = "0";
			this.radioButton1.Checked = true;
			this.comboBox1.SelectedText = "全部";
		}

		// Token: 0x0600021B RID: 539 RVA: 0x0000E934 File Offset: 0x0000CB34
		private void listBox1_SelectedValueChanged(object sender, EventArgs e)
		{
			YbiClass ybiClass = this.getitem(this.listBox1.SelectedItem.ToString());
			bool flag = ybiClass != null;
			bool flag2 = flag;
			if (flag2)
			{
				this.textBox1.Text = ybiClass.FLD_PID.ToString();
				this.textBox2.Text = ybiClass.FLD_QUESTITEM.ToString();
				this.textBox3.Text = ybiClass.FLD_Name;
				this.textBox4.Text = ybiClass.FLD_NJ.ToString();
				this.textBox5.Text = ybiClass.FLD_RESIDE1.ToString();
				this.textBox6.Text = ybiClass.FLD_RESIDE2.ToString();
				this.textBox7.Text = ybiClass.FLD_SEX.ToString();
				this.textBox8.Text = ybiClass.FLD_DF.ToString();
				this.textBox9.Text = ybiClass.FLD_AT1.ToString();
				this.textBox10.Text = ybiClass.FLD_AT2.ToString();
				this.textBox11.Text = ybiClass.FLD_LEVEL.ToString();
				this.textBox12.Text = ybiClass.FLD_JOB_LEVEL.ToString();
				this.textBox13.Text = ybiClass.FLD_ZX.ToString();
				this.textBox14.Text = ybiClass.FLD_MieuTa;
				this.textBox21.Text = ybiClass.FLD_TYPE.ToString();
				this.textBox22.Text = ybiClass.FLD_WEIGHT.ToString();
				this.textBox23.Text = ybiClass.FLD_MONEY.ToString();
				this.textBox24.Text = ybiClass.FLD_EL.ToString();
				this.textBox25.Text = ybiClass.FLD_WXJD.ToString();
				this.textBox26.Text = ybiClass.FLD_WX.ToString();
			}
		}

		// Token: 0x0600021C RID: 540 RVA: 0x0000EB60 File Offset: 0x0000CD60
		private void button1_Click(object sender, EventArgs e)
		{
			bool flag = this.listBox1.Items.Count == 0;
			bool flag2 = flag;
			if (flag2)
			{
				MessageBox.Show("请先打开Ybi.cfg文件!", "NhacNho");
			}
			else
			{
				bool flag3 = this.textBox1.Text.Length == 0;
				bool flag4 = flag3;
				if (flag4)
				{
					MessageBox.Show("请先选择要修改的VatPham!", "NhacNho");
				}
				else
				{
					bool flag5 = this.textBox14.Text.Length > 120;
					bool flag6 = flag5;
					if (flag6)
					{
						MessageBox.Show("装备MieuTa不能超过120个文字!");
					}
					else
					{
						bool flag7 = this.textBox3.Text.Length > 15;
						bool flag8 = flag7;
						if (flag8)
						{
							MessageBox.Show("装备名称不能超过15个文字!");
						}
						else
						{
							YbiClass ybiClass = this.getitem(int.Parse(this.textBox1.Text));
							bool flag9 = ybiClass != null;
							bool flag10 = flag9;
							if (flag10)
							{
								ybiClass.FLD_QUESTITEM = int.Parse(this.textBox2.Text);
								ybiClass.FLD_Name = this.textBox3.Text;
								ybiClass.FLD_NJ = int.Parse(this.textBox4.Text);
								ybiClass.FLD_RESIDE1 = int.Parse(this.textBox5.Text);
								ybiClass.FLD_RESIDE2 = int.Parse(this.textBox6.Text);
								ybiClass.FLD_SEX = int.Parse(this.textBox7.Text);
								ybiClass.FLD_DF = int.Parse(this.textBox8.Text);
								ybiClass.FLD_AT1 = int.Parse(this.textBox9.Text);
								ybiClass.FLD_AT2 = int.Parse(this.textBox10.Text);
								ybiClass.FLD_LEVEL = int.Parse(this.textBox11.Text);
								ybiClass.FLD_JOB_LEVEL = int.Parse(this.textBox12.Text);
								ybiClass.FLD_ZX = int.Parse(this.textBox13.Text);
								ybiClass.FLD_MieuTa = this.textBox14.Text;
								ybiClass.FLD_TYPE = int.Parse(this.textBox21.Text);
								ybiClass.FLD_WEIGHT = int.Parse(this.textBox22.Text);
								ybiClass.FLD_MONEY = int.Parse(this.textBox23.Text);
								ybiClass.FLD_EL = int.Parse(this.textBox24.Text);
								ybiClass.FLD_WXJD = int.Parse(this.textBox25.Text);
								ybiClass.FLD_WX = int.Parse(this.textBox26.Text);
								MessageBox.Show("修改成功!");
							}
							else
							{
								MessageBox.Show("查找VatPhamerror!");
							}
						}
					}
				}
			}
		}

		// Token: 0x0600021D RID: 541 RVA: 0x0000EE3C File Offset: 0x0000D03C
		private void VatPham入库ToolStripMenuItem_Click(object sender, EventArgs e)
		{
			try
			{
				bool flag = this.listBox1.Items.Count == 0;
				bool flag2 = flag;
				if (flag2)
				{
					MessageBox.Show("请先打开Ybi.cfg文件!", "NhacNho");
				}
				else
				{
					int num = 0;
					int num2 = 0;
					foreach (YbiClass ybiClass in YbiForm.ybidate.Values)
					{
						bool flag3 = ybiClass.FLD_PID > 900000001 && ybiClass.FLD_PID < 1000000000;
						bool flag4 = flag3;
						if (flag4)
						{
							bool flag5 = ybiClass.FLD_LEVEL > 1;
							bool flag6 = flag5;
							if (flag6)
							{
								ybiClass.FLD_QUESTITEM = 0;
								ybiClass.FLD_SIDE = 0;
							}
							else
							{
								ybiClass.FLD_QUESTITEM = 1;
								ybiClass.FLD_SIDE = 1;
							}
						}
						else
						{
							ybiClass.FLD_SIDE = 0;
							ybiClass.FLD_QUESTITEM = 0;
						}
						bool flag7 = ybiClass.FLD_PID > 1000000166 && ybiClass.FLD_PID < 1000000178;
						bool flag8 = flag7;
						if (flag8)
						{
							ybiClass.FLD_SIDE = 1;
						}
						bool flag9 = ybiClass.FLD_Name.Contains("肉");
						bool flag10 = flag9;
						if (flag10)
						{
							ybiClass.FLD_SIDE = 1;
						}
						bool flag11 = ybiClass.FLD_Name.Contains("SpiritBeast宝珠");
						bool flag12 = flag11;
						if (flag12)
						{
							ybiClass.FLD_RESIDE2 = 17;
							ybiClass.FLD_TYPE = 0;
						}
						bool flag13 = ybiClass.FLD_Name.Contains("CuongHoa");
						bool flag14 = flag13;
						if (flag14)
						{
							ybiClass.FLD_SIDE = 1;
							ybiClass.FLD_MAGIC1 = 0;
							ybiClass.FLD_WXJD = 0;
						}
						bool flag15 = (ybiClass.FLD_Name.Contains("箭") || ybiClass.FLD_Name.Contains("回城") || ybiClass.FLD_MieuTa.Contains("材料")) && !ybiClass.FLD_Name.Contains("箭破残阳") && !ybiClass.FLD_Name.Contains("石");
						bool flag16 = flag15;
						if (flag16)
						{
							ybiClass.FLD_SIDE = 1;
						}
						bool flag17 = ybiClass.FLD_Name.Contains("箭");
						bool flag18 = flag17;
						if (flag18)
						{
							ybiClass.FLD_RESIDE2 = 13;
						}
						bool flag19 = ybiClass.FLD_Name.Contains("鞍");
						bool flag20 = flag19;
						if (flag20)
						{
							ybiClass.FLD_RESIDE2 = 5;
						}
						bool flag21 = ybiClass.FLD_Name.Contains("璀璨耀石");
						bool flag22 = flag21;
						if (flag22)
						{
							ybiClass.FLD_SIDE = 1;
						}
						bool flag23 = ybiClass.FLD_Name.Contains("石") || ybiClass.FLD_Name.Contains("魂结晶");
						bool flag24 = flag23;
						if (flag24)
						{
							ybiClass.FLD_SIDE = 1;
						}
						bool flag25 = ybiClass.FLD_Name.Contains("晶石碎片");
						bool flag26 = flag25;
						if (flag26)
						{
							ybiClass.FLD_SIDE = 1;
						}
						bool flag27 = ybiClass.FLD_PID > 1000000713 && ybiClass.FLD_PID < 1000000996;
						bool flag28 = flag27;
						if (flag28)
						{
							ybiClass.FLD_SIDE = 1;
						}
						bool flag29 = ybiClass.FLD_PID > 1000000122 && ybiClass.FLD_PID < 1000000188;
						bool flag30 = flag29;
						if (flag30)
						{
							ybiClass.FLD_SIDE = 1;
						}
						bool flag31 = ybiClass.FLD_PID > 1000000312 && ybiClass.FLD_PID < 1000000321;
						bool flag32 = flag31;
						if (flag32)
						{
							ybiClass.FLD_RESIDE2 = 1792;
						}
						bool flag33 = ybiClass.FLD_Name.Contains("药") || ybiClass.FLD_Name.Contains("玫瑰") || ybiClass.FLD_Name.Contains("参") || ybiClass.FLD_Name.Contains("丹");
						bool flag34 = flag33;
						if (flag34)
						{
							ybiClass.FLD_SIDE = 1;
						}
						bool flag35 = ybiClass.FLD_Name.Contains("盒") || ybiClass.FLD_Name.Contains("箱");
						bool flag36 = flag35;
						if (flag36)
						{
							ybiClass.FLD_RESIDE2 = 17;
						}
						bool flag37 = ybiClass.FLD_Name.Contains("VoCong秘传");
						bool flag38 = flag37;
						if (flag38)
						{
							ybiClass.FLD_RESIDE2 = 1792;
							ybiClass.FLD_MAGIC1 = 0;
							ybiClass.FLD_WXJD = 0;
							ybiClass.FLD_WX = 0;
						}
						bool flag39 = ybiClass.FLD_Name.Contains("VoCong秘籍");
						bool flag40 = flag39;
						if (flag40)
						{
							ybiClass.FLD_RESIDE2 = 1792;
							ybiClass.FLD_MAGIC1 = 0;
							ybiClass.FLD_WXJD = 0;
							ybiClass.FLD_WX = 0;
						}
						bool flag41 = ybiClass.FLD_Name.Contains("VoCong秘传");
						bool flag42 = flag41;
						if (flag42)
						{
							ybiClass.FLD_RESIDE2 = 1792;
							ybiClass.FLD_MAGIC1 = 0;
							ybiClass.FLD_WXJD = 0;
							ybiClass.FLD_WX = 0;
						}
						bool flag43 = ybiClass.FLD_Name.Contains("失传的秘籍（");
						bool flag44 = flag43;
						if (flag44)
						{
							ybiClass.FLD_RESIDE2 = 1792;
							ybiClass.FLD_MAGIC1 = 0;
							ybiClass.FLD_WXJD = 0;
							ybiClass.FLD_WX = 0;
						}
						bool flag45 = ybiClass.FLD_Name.Contains("VoCong秘笈");
						bool flag46 = flag45;
						if (flag46)
						{
							ybiClass.FLD_RESIDE2 = 1792;
							ybiClass.FLD_MAGIC1 = 0;
							ybiClass.FLD_WXJD = 0;
							ybiClass.FLD_WX = 0;
						}
						bool flag47 = ybiClass.FLD_LEVEL >= 130 && ybiClass.FLD_RESIDE2 == 4;
						bool flag48 = flag47;
						if (flag48)
						{
							ybiClass.FLD_TZ = 1;
						}
						bool flag49 = ybiClass.FLD_LEVEL >= 130 && ybiClass.FLD_RESIDE2 == 1;
						bool flag50 = flag49;
						if (flag50)
						{
							ybiClass.FLD_TZ = 1;
						}
						bool flag51 = ybiClass.FLD_LEVEL >= 130 && ybiClass.FLD_RESIDE2 == 5;
						bool flag52 = flag51;
						if (flag52)
						{
							ybiClass.FLD_TZ = 1;
						}
						bool flag53 = ybiClass.FLD_LEVEL >= 130 && ybiClass.FLD_RESIDE2 == 2;
						bool flag54 = flag53;
						if (flag54)
						{
							ybiClass.FLD_TZ = 1;
						}
						bool flag55 = ybiClass.FLD_LEVEL >= 130 && ybiClass.FLD_RESIDE2 == 6;
						bool flag56 = flag55;
						if (flag56)
						{
							ybiClass.FLD_TZ = 1;
						}
						ybiClass.FLD_TYPE = ((ybiClass.FLD_PID.ToString().Contains("1008000") || ybiClass.FLD_PID.ToString().Contains("16900") || ybiClass.FLD_PID.ToString().Contains("26900") || ybiClass.FLD_PID.ToString().Contains("1007000")) ? 6 : 0);
						ybiClass.FLD_MAGIC1 = num;
						int num3 = 0;
						int num4 = 0;
						int num5 = 0;
						int num6 = 0;
						DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT  *  FROM  TBL_XWWL_ITEM  WHERE  FLD_PID  =  {0}", ybiClass.FLD_PID.ToString()), "PublicDb");
						bool flag57 = dbtoDataTable != null;
						bool flag58 = flag57;
						if (flag58)
						{
							bool flag59 = dbtoDataTable.Rows.Count == 0;
							bool flag60 = flag59;
							if (flag60)
							{
								DBA.ExeSqlCommand(string.Format("INSERT INTO TBL_XWWL_ITEM (FLD_PID,  FLD_NAME,  FLD_RESIDE1,  FLD_RESIDE2,  FLD_SEX,  FLD_DF,  FLD_AT1,  FLD_AT2,  FLD_LEVEL,  FLD_JOB_LEVEL,  FLD_ZX,  FLD_MONEY,  FLD_WEIGHT, FLD_DES, FLD_WX, FLD_WXJD, FLD_EL, FLD_QUESTITEM, FLD_NJ, FLD_TYPE, FLD_MAGIC1, FLD_MAGIC2, FLD_MAGIC3 , FLD_MAGIC4, FLD_MAGIC5, FLD_SIDE, FLD_NEED_FIGHTEXP, FLD_RECYCLE_MONEY, FLD_SALE_MONEY, FLD_UP_LEVEL,FLD_SERIES,FLD_LOCK,FLD_INTEGRATION,FLD_NEED_MONEY)  VALUES  ({0},  '{1}',  {2},  {3},{4},  {5},  {6},  {7},  {8},  {9},  {10},  {11},  {12},'{13}',{14},{15},{16},{17},{18},{19},{20},{21},{22},{23},{24},{25},{26},{27},{28},{29},{30},{31},{32},{33})", new object[]
								{
									ybiClass.FLD_PID, ybiClass.FLD_Name, ybiClass.FLD_RESIDE1, ybiClass.FLD_RESIDE2, ybiClass.FLD_SEX, ybiClass.FLD_DF, ybiClass.FLD_AT1, ybiClass.FLD_AT2, ybiClass.FLD_LEVEL, ybiClass.FLD_JOB_LEVEL,
									ybiClass.FLD_ZX, ybiClass.FLD_MONEY, ybiClass.FLD_WEIGHT, ybiClass.FLD_MieuTa, ybiClass.FLD_WX, ybiClass.FLD_WXJD, ybiClass.FLD_EL, ybiClass.FLD_QUESTITEM, ybiClass.FLD_NJ, ybiClass.FLD_TYPE,
									ybiClass.FLD_MAGIC1, 0, 0, 0, 0, ybiClass.FLD_SIDE, ybiClass.FLD_QGSLL, ybiClass.FLD_MM1, ybiClass.FLD_MM2, ybiClass.FLD_TZ,
									num3, num4, num5, num6
								}), "PublicDb");
								num2++;
							}
							dbtoDataTable.Clear();
							dbtoDataTable.Dispose();
						}
					}
					MessageBox.Show("完成,共增加新VatPham" + num2.ToString(), "NhacNho");
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.ToString(), "错误");
			}
		}

		// Token: 0x0600021E RID: 542 RVA: 0x0000F83C File Offset: 0x0000DA3C
		private void button2_Click(object sender, EventArgs e)
		{
			bool flag = this.listBox1.Items.Count == 0;
			bool flag2 = flag;
			if (flag2)
			{
				MessageBox.Show("请先打开Ybi.cfg文件!", "NhacNho");
			}
			else
			{
				bool flag3 = this.textBox15.Text.Length == 0;
				bool flag4 = flag3;
				if (flag4)
				{
					MessageBox.Show("请先输入要查询的内容!", "NhacNho");
				}
				else
				{
					bool @checked = this.radioButton1.Checked;
					bool flag5 = @checked;
					if (flag5)
					{
						try
						{
							YbiClass ybiClass = this.getitem(Convert.ToInt32(this.textBox15.Text));
							bool flag6 = ybiClass != null;
							bool flag7 = flag6;
							if (flag7)
							{
								this.textBox1.Text = ybiClass.FLD_PID.ToString();
								this.textBox2.Text = ybiClass.FLD_QUESTITEM.ToString();
								this.textBox3.Text = ybiClass.FLD_Name;
								this.textBox4.Text = ybiClass.FLD_NJ.ToString();
								this.textBox5.Text = ybiClass.FLD_RESIDE1.ToString();
								this.textBox6.Text = ybiClass.FLD_RESIDE2.ToString();
								this.textBox7.Text = ybiClass.FLD_SEX.ToString();
								this.textBox8.Text = ybiClass.FLD_DF.ToString();
								this.textBox9.Text = ybiClass.FLD_AT1.ToString();
								this.textBox10.Text = ybiClass.FLD_AT2.ToString();
								this.textBox11.Text = ybiClass.FLD_LEVEL.ToString();
								this.textBox12.Text = ybiClass.FLD_JOB_LEVEL.ToString();
								this.textBox13.Text = ybiClass.FLD_ZX.ToString();
								this.textBox14.Text = ybiClass.FLD_MieuTa;
								this.textBox21.Text = ybiClass.FLD_TYPE.ToString();
								this.textBox22.Text = ybiClass.FLD_WEIGHT.ToString();
								this.textBox23.Text = ybiClass.FLD_MONEY.ToString();
								this.textBox24.Text = ybiClass.FLD_EL.ToString();
								this.textBox25.Text = ybiClass.FLD_WXJD.ToString();
								this.textBox26.Text = ybiClass.FLD_WX.ToString();
								int num = 0;
								for (;;)
								{
									bool flag8 = num >= this.listBox1.Items.Count;
									bool flag9 = flag8;
									if (flag9)
									{
										break;
									}
									bool flag10 = this.listBox1.Items[num].Equals(this.textBox3.Text);
									bool flag11 = flag10;
									if (flag11)
									{
										goto Block_8;
									}
									num++;
								}
								return;
								Block_8:
								this.listBox1.SetSelected(num, true);
							}
							else
							{
								MessageBox.Show("无此VatPham,请KiemTraPID是否正确！", "NhacNho");
							}
						}
						catch (Exception ex)
						{
							MessageBox.Show(ex.ToString(), "错误");
						}
					}
					else
					{
						bool checked2 = this.radioButton2.Checked;
						bool flag12 = checked2;
						if (flag12)
						{
							try
							{
								YbiClass ybiClass2 = this.getitem(this.textBox15.Text);
								bool flag13 = ybiClass2 != null;
								bool flag14 = flag13;
								if (flag14)
								{
									this.textBox1.Text = ybiClass2.FLD_PID.ToString();
									this.textBox2.Text = ybiClass2.FLD_QUESTITEM.ToString();
									this.textBox3.Text = ybiClass2.FLD_Name;
									this.textBox4.Text = ybiClass2.FLD_NJ.ToString();
									this.textBox5.Text = ybiClass2.FLD_RESIDE1.ToString();
									this.textBox6.Text = ybiClass2.FLD_RESIDE2.ToString();
									this.textBox7.Text = ybiClass2.FLD_SEX.ToString();
									this.textBox8.Text = ybiClass2.FLD_DF.ToString();
									this.textBox9.Text = ybiClass2.FLD_AT1.ToString();
									this.textBox10.Text = ybiClass2.FLD_AT2.ToString();
									this.textBox11.Text = ybiClass2.FLD_LEVEL.ToString();
									this.textBox12.Text = ybiClass2.FLD_JOB_LEVEL.ToString();
									this.textBox13.Text = ybiClass2.FLD_ZX.ToString();
									this.textBox14.Text = ybiClass2.FLD_MieuTa;
									this.textBox21.Text = ybiClass2.FLD_TYPE.ToString();
									this.textBox22.Text = ybiClass2.FLD_WEIGHT.ToString();
									this.textBox23.Text = ybiClass2.FLD_MONEY.ToString();
									this.textBox24.Text = ybiClass2.FLD_EL.ToString();
									this.textBox25.Text = ybiClass2.FLD_WXJD.ToString();
									this.textBox26.Text = ybiClass2.FLD_WX.ToString();
								}
								else
								{
									MessageBox.Show("无此VatPham,请KiemTraVatPhamTen是否正确！", "NhacNho");
								}
							}
							catch (Exception ex2)
							{
								MessageBox.Show(ex2.ToString(), "错误");
							}
						}
						else
						{
							MessageBox.Show("请选择查询的LoaiHinh", "NhacNho");
						}
					}
				}
			}
		}

		// Token: 0x0600021F RID: 543 RVA: 0x0000FE98 File Offset: 0x0000E098
		private YbiClass getitem_reside2(int reside2)
		{
			foreach (YbiClass ybiClass in YbiForm.ybidate.Values)
			{
				bool flag = ybiClass.FLD_RESIDE2 == reside2;
				bool flag2 = flag;
				if (flag2)
				{
					return ybiClass;
				}
			}
			return null;
		}

		// Token: 0x06000220 RID: 544 RVA: 0x0000FF0C File Offset: 0x0000E10C
		private void comboBox1_SelectedValueChanged(object sender, EventArgs e)
		{
			string text = this.comboBox1.SelectedItem.ToString();
			bool flag = text == null;
			bool flag2 = flag;
			if (flag2)
			{
				goto IL_ECF;
			}
			uint num = Class3.smethod_0(text);
			bool flag3 = num <= 1583700141U;
			bool flag4 = flag3;
			int num2;
			if (flag4)
			{
				bool flag5 = num <= 806828493U;
				bool flag6 = flag5;
				if (flag6)
				{
					bool flag7 = num <= 386101911U;
					bool flag8 = flag7;
					if (flag8)
					{
						bool flag9 = num != 351508891U;
						bool flag10 = flag9;
						if (flag10)
						{
							bool flag11 = num != 386101911U || !(text == "SpiritBeast");
							bool flag12 = flag11;
							if (flag12)
							{
								goto IL_ECF;
							}
							num2 = 15;
						}
						else
						{
							bool flag13 = !(text == "NhiemVu_VatPham");
							bool flag14 = flag13;
							if (flag14)
							{
								goto IL_ECF;
							}
							num2 = 1000;
						}
					}
					else
					{
						bool flag15 = num != 762145023U;
						bool flag16 = flag15;
						if (flag16)
						{
							bool flag17 = num != 806828493U || !(text == "其他");
							bool flag18 = flag17;
							if (flag18)
							{
								goto IL_ECF;
							}
							num2 = 2000;
						}
						else
						{
							bool flag19 = !(text == "盒子");
							bool flag20 = flag19;
							if (flag20)
							{
								goto IL_ECF;
							}
							num2 = 17;
						}
					}
				}
				else
				{
					bool flag21 = num <= 963180387U;
					bool flag22 = flag21;
					if (flag22)
					{
						bool flag23 = num != 867671693U;
						bool flag24 = flag23;
						if (flag24)
						{
							bool flag25 = num != 963180387U || !(text == "VuKhi");
							bool flag26 = flag25;
							if (flag26)
							{
								goto IL_ECF;
							}
							num2 = 4;
						}
						else
						{
							bool flag27 = !(text == "YPhuc");
							bool flag28 = flag27;
							if (flag28)
							{
								goto IL_ECF;
							}
							num2 = 1;
						}
					}
					else
					{
						bool flag29 = num != 1502406078U;
						bool flag30 = flag29;
						if (flag30)
						{
							bool flag31 = num != 1583700141U || !(text == "全部");
							bool flag32 = flag31;
							if (flag32)
							{
								goto IL_ECF;
							}
							num2 = 3000;
						}
						else
						{
							bool flag33 = !(text == "项链");
							bool flag34 = flag33;
							if (flag34)
							{
								goto IL_ECF;
							}
							num2 = 7;
						}
					}
				}
			}
			else
			{
				bool flag35 = num <= 3322318871U;
				bool flag36 = flag35;
				if (flag36)
				{
					bool flag37 = num <= 2913798006U;
					bool flag38 = flag37;
					if (flag38)
					{
						bool flag39 = num != 1895148392U;
						bool flag40 = flag39;
						if (flag40)
						{
							bool flag41 = num != 2913798006U || !(text == "Ring");
							bool flag42 = flag41;
							if (flag42)
							{
								goto IL_ECF;
							}
							num2 = 10;
						}
						else
						{
							bool flag43 = !(text == "HoThu");
							bool flag44 = flag43;
							if (flag44)
							{
								goto IL_ECF;
							}
							num2 = 2;
						}
					}
					else
					{
						bool flag45 = num != 3205149562U;
						bool flag46 = flag45;
						if (flag46)
						{
							bool flag47 = num != 3322318871U || !(text == "耳环");
							bool flag48 = flag47;
							if (flag48)
							{
								goto IL_ECF;
							}
							num2 = 8;
						}
						else
						{
							bool flag49 = !(text == "符文");
							bool flag50 = flag49;
							if (flag50)
							{
								goto IL_ECF;
							}
							num2 = 18;
						}
					}
				}
				else
				{
					bool flag51 = num <= 3558870252U;
					bool flag52 = flag51;
					if (flag52)
					{
						bool flag53 = num != 3376198402U;
						bool flag54 = flag53;
						if (flag54)
						{
							bool flag55 = num != 3558870252U || !(text == "披风");
							bool flag56 = flag55;
							if (flag56)
							{
								goto IL_ECF;
							}
							num2 = 12;
						}
						else
						{
							bool flag57 = !(text == "石头");
							bool flag58 = flag57;
							if (flag58)
							{
								goto IL_ECF;
							}
							num2 = 16;
						}
					}
					else
					{
						bool flag59 = num != 4059967668U;
						bool flag60 = flag59;
						if (flag60)
						{
							bool flag61 = num != 4183737334U;
							bool flag62 = flag61;
							if (flag62)
							{
								bool flag63 = num != 4237204361U || !(text == "靴子");
								bool flag64 = flag63;
								if (flag64)
								{
									goto IL_ECF;
								}
								num2 = 5;
							}
							else
							{
								bool flag65 = !(text == "NoiGiap");
								bool flag66 = flag65;
								if (flag66)
								{
									goto IL_ECF;
								}
								num2 = 6;
							}
						}
						else
						{
							bool flag67 = !(text == "百宝");
							bool flag68 = flag67;
							if (flag68)
							{
								goto IL_ECF;
							}
							num2 = 4000;
						}
					}
				}
			}
			IL_48D:
			this.listBox1.Items.Clear();
			int num3 = num2;
			bool flag69 = num3 <= 1000;
			if (flag69)
			{
				switch (num3)
				{
				case 1:
					foreach (YbiClass ybiClass in YbiForm.ybidate.Values)
					{
						bool flag70 = ybiClass.FLD_RESIDE2 == num2;
						bool flag71 = flag70;
						if (flag71)
						{
							this.listBox1.Items.Add(ybiClass.FLD_Name);
						}
					}
					goto IL_EA7;
				case 2:
					foreach (YbiClass ybiClass2 in YbiForm.ybidate.Values)
					{
						bool flag72 = ybiClass2.FLD_RESIDE2 == num2;
						bool flag73 = flag72;
						if (flag73)
						{
							this.listBox1.Items.Add(ybiClass2.FLD_Name);
						}
					}
					goto IL_EA7;
				case 3:
				case 9:
				case 11:
				case 13:
				case 14:
					break;
				case 4:
					foreach (YbiClass ybiClass3 in YbiForm.ybidate.Values)
					{
						bool flag74 = ybiClass3.FLD_RESIDE2 == num2;
						bool flag75 = flag74;
						if (flag75)
						{
							this.listBox1.Items.Add(ybiClass3.FLD_Name);
						}
					}
					goto IL_EA7;
				case 5:
					foreach (YbiClass ybiClass4 in YbiForm.ybidate.Values)
					{
						bool flag76 = ybiClass4.FLD_RESIDE2 == num2;
						bool flag77 = flag76;
						if (flag77)
						{
							this.listBox1.Items.Add(ybiClass4.FLD_Name);
						}
					}
					goto IL_EA7;
				case 6:
					foreach (YbiClass ybiClass5 in YbiForm.ybidate.Values)
					{
						bool flag78 = ybiClass5.FLD_RESIDE2 == num2;
						bool flag79 = flag78;
						if (flag79)
						{
							this.listBox1.Items.Add(ybiClass5.FLD_Name);
						}
					}
					goto IL_EA7;
				case 7:
					foreach (YbiClass ybiClass6 in YbiForm.ybidate.Values)
					{
						bool flag80 = ybiClass6.FLD_RESIDE2 == num2;
						bool flag81 = flag80;
						if (flag81)
						{
							this.listBox1.Items.Add(ybiClass6.FLD_Name);
						}
					}
					goto IL_EA7;
				case 8:
					foreach (YbiClass ybiClass7 in YbiForm.ybidate.Values)
					{
						bool flag82 = ybiClass7.FLD_RESIDE2 == num2;
						bool flag83 = flag82;
						if (flag83)
						{
							this.listBox1.Items.Add(ybiClass7.FLD_Name);
						}
					}
					goto IL_EA7;
				case 10:
					foreach (YbiClass ybiClass8 in YbiForm.ybidate.Values)
					{
						bool flag84 = ybiClass8.FLD_RESIDE2 == num2;
						bool flag85 = flag84;
						if (flag85)
						{
							this.listBox1.Items.Add(ybiClass8.FLD_Name);
						}
					}
					goto IL_EA7;
				case 12:
					foreach (YbiClass ybiClass9 in YbiForm.ybidate.Values)
					{
						bool flag86 = ybiClass9.FLD_RESIDE2 == num2;
						bool flag87 = flag86;
						if (flag87)
						{
							this.listBox1.Items.Add(ybiClass9.FLD_Name);
						}
					}
					goto IL_EA7;
				case 15:
					foreach (YbiClass ybiClass10 in YbiForm.ybidate.Values)
					{
						bool flag88 = ybiClass10.FLD_RESIDE2 == num2;
						bool flag89 = flag88;
						if (flag89)
						{
							this.listBox1.Items.Add(ybiClass10.FLD_Name);
						}
					}
					goto IL_EA7;
				case 16:
					foreach (YbiClass ybiClass11 in YbiForm.ybidate.Values)
					{
						bool flag90 = ybiClass11.FLD_RESIDE2 == num2;
						bool flag91 = flag90;
						if (flag91)
						{
							this.listBox1.Items.Add(ybiClass11.FLD_Name);
						}
					}
					goto IL_EA7;
				case 17:
					foreach (YbiClass ybiClass12 in YbiForm.ybidate.Values)
					{
						bool flag92 = ybiClass12.FLD_PID == 1000000001 || ybiClass12.FLD_PID == 1000000251 || ybiClass12.FLD_PID == 1000000250 || ybiClass12.FLD_PID == 1000000071 || ybiClass12.FLD_PID == 1000000006 || ybiClass12.FLD_PID == 1000000005 || ybiClass12.FLD_PID == 1000000026 || ybiClass12.FLD_PID == 1000000023 || ybiClass12.FLD_PID == 1000000008 || ybiClass12.FLD_PID == 1000000003 || ybiClass12.FLD_PID == 1000000002;
						bool flag93 = flag92;
						if (flag93)
						{
							this.listBox1.Items.Add(ybiClass12.FLD_Name);
						}
					}
					goto IL_EA7;
				case 18:
					foreach (YbiClass ybiClass13 in YbiForm.ybidate.Values)
					{
						bool flag94 = ybiClass13.FLD_RESIDE2 == num2;
						bool flag95 = flag94;
						if (flag95)
						{
							this.listBox1.Items.Add(ybiClass13.FLD_Name);
						}
					}
					goto IL_EA7;
				default:
				{
					bool flag96 = num3 == 1000;
					if (flag96)
					{
						foreach (YbiClass ybiClass14 in YbiForm.ybidate.Values)
						{
							bool flag97 = ybiClass14.FLD_PID > 900000001 && ybiClass14.FLD_PID < 1000000000;
							bool flag98 = flag97;
							if (flag98)
							{
								this.listBox1.Items.Add(ybiClass14.FLD_Name);
							}
						}
						goto IL_EA7;
					}
					break;
				}
				}
			}
			else
			{
				bool flag99 = num3 == 3000;
				if (flag99)
				{
					foreach (YbiClass ybiClass15 in YbiForm.ybidate.Values)
					{
						this.listBox1.Items.Add(ybiClass15.FLD_Name);
					}
					goto IL_EA7;
				}
				bool flag100 = num3 == 4000;
				if (flag100)
				{
					foreach (YbiClass ybiClass16 in YbiForm.ybidate.Values)
					{
						bool flag101 = ybiClass16.FLD_TYPE == 6;
						bool flag102 = flag101;
						if (flag102)
						{
							this.listBox1.Items.Add(ybiClass16.FLD_Name);
						}
					}
					goto IL_EA7;
				}
			}
			foreach (YbiClass ybiClass17 in YbiForm.ybidate.Values)
			{
				bool flag103 = ybiClass17.FLD_RESIDE2 != 1 && ybiClass17.FLD_RESIDE2 != 2 && ybiClass17.FLD_RESIDE2 != 4 && ybiClass17.FLD_RESIDE2 != 5 && ybiClass17.FLD_RESIDE2 != 6 && ybiClass17.FLD_RESIDE2 != 7 && ybiClass17.FLD_RESIDE2 != 8 && ybiClass17.FLD_RESIDE2 != 10 && ybiClass17.FLD_RESIDE2 != 12 && ybiClass17.FLD_RESIDE2 != 15 && ybiClass17.FLD_RESIDE2 != 16 && ybiClass17.FLD_RESIDE2 != 17 && ybiClass17.FLD_RESIDE2 != 18 && ybiClass17.FLD_PID != 1000000001 && ybiClass17.FLD_PID != 1000000251 && ybiClass17.FLD_PID != 1000000250 && ybiClass17.FLD_PID != 1000000071 && ybiClass17.FLD_PID != 1000000006 && ybiClass17.FLD_PID != 1000000005 && ybiClass17.FLD_PID != 1000000026 && ybiClass17.FLD_PID != 1000000023 && ybiClass17.FLD_PID != 1000000008 && ybiClass17.FLD_PID != 1000000003 && ybiClass17.FLD_PID != 1000000002 && (ybiClass17.FLD_PID <= 900000001 || ybiClass17.FLD_PID >= 1000000000) && ybiClass17.FLD_TYPE != 6;
				bool flag104 = flag103;
				if (flag104)
				{
					this.listBox1.Items.Add(ybiClass17.FLD_Name);
				}
			}
			IL_EA7:
			this.label28.Text = this.listBox1.Items.Count.ToString();
			return;
			IL_ECF:
			num2 = 3000;
			goto IL_48D;
		}

		// Token: 0x06000221 RID: 545 RVA: 0x00010F94 File Offset: 0x0000F194
		private void YbiForm_FormClosing(object sender, FormClosingEventArgs e)
		{
			try
			{
				bool flag = YbiForm.ybidate != null;
				bool flag2 = flag;
				if (flag2)
				{
					YbiForm.ybidate.Clear();
				}
				this.VatPham = null;
				this.KEY = null;
				this.VoCong = null;
				this.KhiCong = null;
				this.称号 = null;
				this.屏蔽1 = null;
				this.屏蔽2 = null;
				this.NPC = null;
				this.未知1 = null;
				this.TenBanDo = null;
				this.未知2 = null;
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06000222 RID: 546 RVA: 0x00002F6D File Offset: 0x0000116D
		private void textBox14_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x04000087 RID: 135
		public static Dictionary<int, YbiClass> ybidate = new Dictionary<int, YbiClass>();

		// Token: 0x04000088 RID: 136
		private static byte[] key = new byte[]
		{
			18, 29, 7, 25, 15, 31, 22, 27, 9, 26,
			3, 13, 19, 14, 20, 11, 5, 2, 23, 16,
			10, 24, 28, 17, 6, 30, 0, 21, 12, 8,
			4, 1, 26, 31, 17, 10, 30, 16, 24, 2,
			29, 8, 20, 15, 28, 11, 13, 4, 19, 23,
			0, 12, 14, 27, 6, 18, 21, 3, 9, 7,
			22, 1, 25, 5
		};

		// Token: 0x04000089 RID: 137
		private byte[] byte_1A24628 = new byte[256];

		// Token: 0x0400008A RID: 138
		private byte[] byte_8B42F4 = new byte[]
		{
			45, 151, 132, 242, 40, 209, 41, 84, 241, 18,
			2, 40, 107, 32, 97, 66, 245, 236, 31, 82,
			34, 68, 59, 35, 87, 63, 98, 111, 242, 163,
			36, 210, 167, 22, 86, 193, 242, 2, 72, 98,
			39, 66, 33, 172, 35, 173, 67, 242, 50, 24,
			4, 80, 69, 113, 191, 110, 120, 97, 114, 88,
			34, 146, 22, 2, 120, 98, 215, 40, 82, 223,
			232, 179, 66, 20, 177, 166, 110, 49, 175, 38,
			33, 179, 215, 84, 233, 47, 114, 44, 63, 81,
			244, 17, 2, 242, 183, 64, 37, 195, 37, 130,
			67, 50, 36, 241, 238, byte.MaxValue, 66, 18, 4, 158,
			47, 249, 100, 33, 246, 49, 114, 8, 116, 130,
			35, 25, 222, 207, 35, 39, 56, 54, 237, 242,
			73, 98, 113, 40, 232, 34, 59, 183, 53, 66,
			119, 66, 47, 164, 66, 39, 148, 2, 98, 167
		};

		// Token: 0x0400008B RID: 139
		private byte[] VatPham = new byte[9372000];

		// Token: 0x0400008C RID: 140
		private byte[] KEY = new byte[64];

		// Token: 0x0400008D RID: 141
		private byte[] VoCong = new byte[6897664];

		// Token: 0x0400008E RID: 142
		private byte[] KhiCong = new byte[1421312];

		// Token: 0x0400008F RID: 143
		private byte[] 称号 = new byte[9216];

		// Token: 0x04000090 RID: 144
		private byte[] 屏蔽1 = new byte[131072];

		// Token: 0x04000091 RID: 145
		private byte[] 屏蔽2 = new byte[262144];

		// Token: 0x04000092 RID: 146
		private byte[] NPC = new byte[16097280];

		// Token: 0x04000093 RID: 147
		private byte[] 未知1 = new byte[96];

		// Token: 0x04000094 RID: 148
		private byte[] TenBanDo = new byte[102400];

		// Token: 0x04000095 RID: 149
		private byte[] 未知2 = new byte[98304];
	}
}
