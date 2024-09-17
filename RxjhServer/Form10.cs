using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using RxjhServer.DbClss;

namespace RxjhServer
{
	// Token: 0x02000058 RID: 88
	public partial class Form10 : Form
	{
		// Token: 0x06000536 RID: 1334 RVA: 0x00003C21 File Offset: 0x00001E21
		public Form10()
		{
			this.InitializeComponent();
			this.label28.Text = "0";
		}

		// Token: 0x06000537 RID: 1335 RVA: 0x0002EF4C File Offset: 0x0002D14C
		private void 刷新()
		{
			this.listBox1.Items.Clear();
			string text = "select FLD_NAME from ITEMSELL";
			DataTable dbtoDataTable = DBA.GetDBToDataTable(text, "BBG");
			for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
			{
				this.listBox1.Items.Add(dbtoDataTable.Rows[i]["FLD_NAME"].ToString());
			}
			this.label28.Text = dbtoDataTable.Rows.Count.ToString();
			dbtoDataTable.Dispose();
		}

		// Token: 0x06000538 RID: 1336 RVA: 0x0002EF4C File Offset: 0x0002D14C
		private void button3_Click(object sender, EventArgs e)
		{
			this.listBox1.Items.Clear();
			string text = "select FLD_NAME from ITEMSELL";
			DataTable dbtoDataTable = DBA.GetDBToDataTable(text, "BBG");
			for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
			{
				this.listBox1.Items.Add(dbtoDataTable.Rows[i]["FLD_NAME"].ToString());
			}
			this.label28.Text = dbtoDataTable.Rows.Count.ToString();
			dbtoDataTable.Dispose();
		}

		// Token: 0x06000539 RID: 1337 RVA: 0x0002EFEC File Offset: 0x0002D1EC
		private void listBox1_SelectedValueChanged(object sender, EventArgs e)
		{
			try
			{
				string text = "select * from ITEMSELL where FLD_NAME='" + this.listBox1.Text + "'";
				DataTable dbtoDataTable = DBA.GetDBToDataTable(text, "BBG");
				bool flag = dbtoDataTable != null;
				bool flag2 = flag;
				if (flag2)
				{
					this.textBox1.Text = dbtoDataTable.Rows[0]["FLD_PID"].ToString();
					this.textBox3.Text = dbtoDataTable.Rows[0]["FLD_Name"].ToString();
					this.textBox4.Text = dbtoDataTable.Rows[0]["FLD_PRICE"].ToString();
					this.textBox5.Text = dbtoDataTable.Rows[0]["FLD_TYPE"].ToString();
					this.textBox6.Text = dbtoDataTable.Rows[0]["FLD_RETURN"].ToString();
					this.textBox7.Text = dbtoDataTable.Rows[0]["FLD_NUMBER"].ToString();
					this.textBox8.Text = dbtoDataTable.Rows[0]["FLD_MAGIC1"].ToString();
					this.textBox9.Text = dbtoDataTable.Rows[0]["FLD_MAGIC2"].ToString();
					this.textBox10.Text = dbtoDataTable.Rows[0]["FLD_MAGIC3"].ToString();
					this.textBox11.Text = dbtoDataTable.Rows[0]["FLD_MAGIC4"].ToString();
					this.textBox12.Text = dbtoDataTable.Rows[0]["FLD_MAGIC5"].ToString();
					this.textBox2.Text = dbtoDataTable.Rows[0]["FLD_SoCapPhuHon"].ToString();
					this.textBox13.Text = dbtoDataTable.Rows[0]["FLD_TrungCapPhuHon"].ToString();
					this.textBox16.Text = dbtoDataTable.Rows[0]["FLD_TienHoa"].ToString();
					this.textBox17.Text = dbtoDataTable.Rows[0]["FLD_PhaiChangKhoaLai"].ToString();
					this.textBox18.Text = dbtoDataTable.Rows[0]["FLD_DAYS"].ToString();
					this.textBox14.Text = dbtoDataTable.Rows[0]["FLD_DESC"].ToString();
				}
				dbtoDataTable.Dispose();
			}
			catch (Exception)
			{
				MessageBox.Show("未知错误!", "Msg");
			}
		}

		// Token: 0x0600053A RID: 1338 RVA: 0x0002F304 File Offset: 0x0002D504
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

		// Token: 0x0600053B RID: 1339 RVA: 0x0002F358 File Offset: 0x0002D558
		private void comboBox11_SelectedIndexChanged(object sender, EventArgs e)
		{
			string text = "";
			string text2 = this.comboBox11.Text;
			uint num = Form10.ComputeStringHash(text2);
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

		// Token: 0x0600053C RID: 1340 RVA: 0x0002F6EC File Offset: 0x0002D8EC
		private void listBox3_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.comboBox12.SelectedIndex = this.listBox3.SelectedIndex;
			this.textBox1.Text = this.comboBox12.Text;
			this.textBox3.Text = this.listBox3.Text;
		}

		// Token: 0x0600053D RID: 1341 RVA: 0x0002F740 File Offset: 0x0002D940
		private void button2_Click(object sender, EventArgs e)
		{
			bool flag = this.listBox1.Items.Count == 0;
			bool flag2 = flag;
			if (flag2)
			{
				MessageBox.Show("请先查询数据!", "Msg");
			}
			else
			{
				bool flag3 = this.textBox15.Text == "";
				bool flag4 = flag3;
				if (flag4)
				{
					MessageBox.Show("请先输入要查询的内容!", "Msg");
				}
				else
				{
					bool @checked = this.radioButton1.Checked;
					bool flag5 = @checked;
					if (flag5)
					{
						try
						{
							int num;
							bool flag6 = !int.TryParse(this.textBox15.Text, NumberStyles.Integer, NumberFormatInfo.CurrentInfo, out num);
							bool flag7 = flag6;
							if (flag7)
							{
								MessageBox.Show("请输入正确的物品ID!", "Msg");
							}
							else
							{
								try
								{
									for (;;)
									{
										switch ((int.Parse(this.textBox15.Text) > 0) ? 1 : 3)
										{
										case 1:
											goto IL_F4;
										case 2:
											goto IL_F6;
										case 3:
											goto IL_F8;
										}
									}
									IL_F4:
									goto IL_129;
									IL_F6:
									return;
									IL_F8:
									MessageBox.Show("必须是正整数");
									return;
								}
								catch (FormatException)
								{
									MessageBox.Show("必须是正整数");
									return;
								}
								IL_129:
								int num2 = Convert.ToInt32(this.textBox15.Text);
								string text = string.Format("select * from ITEMSELL where FLD_PID={0}", num2);
								DataTable dbtoDataTable = DBA.GetDBToDataTable(text, "BBG");
								bool flag8 = dbtoDataTable != null;
								bool flag9 = flag8;
								if (flag9)
								{
									this.textBox1.Text = dbtoDataTable.Rows[0]["FLD_PID"].ToString();
									this.textBox3.Text = dbtoDataTable.Rows[0]["FLD_Name"].ToString();
									this.textBox4.Text = dbtoDataTable.Rows[0]["FLD_PRICE"].ToString();
									this.textBox5.Text = dbtoDataTable.Rows[0]["FLD_TYPE"].ToString();
									this.textBox6.Text = dbtoDataTable.Rows[0]["FLD_RETURN"].ToString();
									this.textBox7.Text = dbtoDataTable.Rows[0]["FLD_NUMBER"].ToString();
									this.textBox8.Text = dbtoDataTable.Rows[0]["FLD_MAGIC1"].ToString();
									this.textBox9.Text = dbtoDataTable.Rows[0]["FLD_MAGIC2"].ToString();
									this.textBox10.Text = dbtoDataTable.Rows[0]["FLD_MAGIC3"].ToString();
									this.textBox11.Text = dbtoDataTable.Rows[0]["FLD_MAGIC4"].ToString();
									this.textBox12.Text = dbtoDataTable.Rows[0]["FLD_MAGIC5"].ToString();
									this.textBox2.Text = dbtoDataTable.Rows[0]["FLD_SoCapPhuHon"].ToString();
									this.textBox13.Text = dbtoDataTable.Rows[0]["FLD_TrungCapPhuHon"].ToString();
									this.textBox16.Text = dbtoDataTable.Rows[0]["FLD_TienHoa"].ToString();
									this.textBox17.Text = dbtoDataTable.Rows[0]["FLD_PhaiChangKhoaLai"].ToString();
									this.textBox18.Text = dbtoDataTable.Rows[0]["FLD_DAYS"].ToString();
									this.textBox14.Text = dbtoDataTable.Rows[0]["FLD_DESC"].ToString();
									int num3 = 0;
									for (;;)
									{
										bool flag10 = num3 >= this.listBox1.Items.Count;
										bool flag11 = flag10;
										if (flag11)
										{
											break;
										}
										bool flag12 = !this.listBox1.Items[num3].Equals(this.textBox3.Text);
										bool flag13 = !flag12;
										if (flag13)
										{
											goto Block_10;
										}
										num3++;
									}
									goto IL_4A7;
									Block_10:
									this.listBox1.SetSelected(num3, true);
									return;
								}
								MessageBox.Show("无此物品,请检查PID是否正确！", "Msg");
								IL_4A7:
								dbtoDataTable.Dispose();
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
						bool flag14 = checked2;
						if (flag14)
						{
							try
							{
								int num4;
								for (;;)
								{
									string text2 = "select * from ITEMSELL where FLD_NAME='" + this.textBox15.Text + "'";
									DataTable dbtoDataTable2 = DBA.GetDBToDataTable(text2, "BBG");
									for (;;)
									{
										bool flag15 = dbtoDataTable2 != null;
										bool flag16 = !flag15;
										if (flag16)
										{
											goto Block_17;
										}
										for (;;)
										{
											this.textBox1.Text = dbtoDataTable2.Rows[0]["FLD_PID"].ToString();
											this.textBox3.Text = dbtoDataTable2.Rows[0]["FLD_Name"].ToString();
											this.textBox4.Text = dbtoDataTable2.Rows[0]["FLD_PRICE"].ToString();
											this.textBox5.Text = dbtoDataTable2.Rows[0]["FLD_TYPE"].ToString();
											this.textBox6.Text = dbtoDataTable2.Rows[0]["FLD_RETURN"].ToString();
											this.textBox7.Text = dbtoDataTable2.Rows[0]["FLD_NUMBER"].ToString();
											this.textBox8.Text = dbtoDataTable2.Rows[0]["FLD_MAGIC1"].ToString();
											this.textBox9.Text = dbtoDataTable2.Rows[0]["FLD_MAGIC2"].ToString();
											this.textBox10.Text = dbtoDataTable2.Rows[0]["FLD_MAGIC3"].ToString();
											this.textBox11.Text = dbtoDataTable2.Rows[0]["FLD_MAGIC4"].ToString();
											this.textBox12.Text = dbtoDataTable2.Rows[0]["FLD_MAGIC5"].ToString();
											this.textBox2.Text = dbtoDataTable2.Rows[0]["FLD_SoCapPhuHon"].ToString();
											this.textBox13.Text = dbtoDataTable2.Rows[0]["FLD_TrungCapPhuHon"].ToString();
											this.textBox16.Text = dbtoDataTable2.Rows[0]["FLD_TienHoa"].ToString();
											this.textBox17.Text = dbtoDataTable2.Rows[0]["FLD_PhaiChangKhoaLai"].ToString();
											this.textBox18.Text = dbtoDataTable2.Rows[0]["FLD_DAYS"].ToString();
											this.textBox14.Text = dbtoDataTable2.Rows[0]["FLD_DESC"].ToString();
											num4 = 0;
											for (;;)
											{
												for (;;)
												{
													switch ((num4 >= this.listBox1.Items.Count) ? 4 : 9)
													{
													case 0:
														continue;
													case 1:
														goto IL_84F;
													case 2:
														goto IL_851;
													case 3:
													case 6:
														goto IL_853;
													case 4:
														goto IL_858;
													case 5:
														goto IL_85A;
													case 7:
														goto IL_85C;
													case 8:
														goto IL_85E;
													case 9:
														goto IL_860;
													case 10:
													case 11:
														continue;
													}
													goto Block_19;
												}
												IL_868:
												num4++;
												continue;
												IL_851:
												goto IL_868;
												IL_860:
												bool flag17 = !this.listBox1.Items[num4].Equals(this.textBox3.Text);
												bool flag18 = flag17;
												if (flag18)
												{
													goto IL_868;
												}
												goto IL_8A4;
											}
											IL_85A:;
										}
										IL_84F:;
									}
									Block_19:;
								}
								Block_17:
								MessageBox.Show("无此物品,请检查物品名是否正确！", "Msg");
								IL_853:
								IL_858:
								IL_85C:
								IL_85E:
								goto IL_8C4;
								IL_8A4:
								this.listBox1.SetSelected(num4, true);
								IL_8C4:;
							}
							catch (Exception ex2)
							{
								MessageBox.Show(ex2.ToString(), "错误");
							}
						}
						else
						{
							MessageBox.Show("请选择查询的类型", "Msg");
						}
					}
				}
			}
		}

		// Token: 0x0600053E RID: 1342 RVA: 0x000300BC File Offset: 0x0002E2BC
		public void 加载百宝阁()
		{
			int num = 0;
			string text = "SELECT * FROM ITEMSELL";
			DataTable dataTable = DBA.GetDBToDataTable(text, "BBG");
			for (;;)
			{
				switch ((dataTable == null) ? 3 : 8)
				{
				case 0:
					break;
				case 1:
				case 6:
					goto IL_54;
				case 2:
					goto IL_59;
				case 3:
					goto IL_5B;
				case 4:
				case 5:
					goto IL_5D;
				case 7:
					goto IL_62;
				case 8:
					goto IL_64;
				default:
					text = "SELECT * FROM ITEMSELL";
					dataTable = DBA.GetDBToDataTable(text, "BBG");
					break;
				}
			}
			IL_54:
			goto IL_345;
			IL_59:
			goto IL_B0;
			IL_5B:
			return;
			IL_5D:
			goto IL_34C;
			IL_62:
			goto IL_C2;
			IL_64:
			bool flag = dataTable.Rows.Count == 0;
			bool flag2 = !flag;
			if (flag2)
			{
				World.BachBaoCat_ThuocTinhVatPhamClassList.Clear();
				num = 0;
				goto IL_345;
			}
			IL_B0:
			Form1.WriteLine(1, "Tăng thêm Bách Bảo các vật phẩm ---- Không có Bách Bảo các số liệu 111");
			goto IL_34C;
			IL_C2:
			bool flag3 = num < dataTable.Rows.Count;
			bool flag4 = !flag3;
			if (flag4)
			{
				goto IL_34C;
			}
			X_Bach_Bao_Cac_Loai x_Bach_Bao_Cac_Loai = new X_Bach_Bao_Cac_Loai();
			x_Bach_Bao_Cac_Loai.PID = (int)dataTable.Rows[num]["FLD_PID"];
			x_Bach_Bao_Cac_Loai.NAME = dataTable.Rows[num]["FLD_NAME"].ToString();
			x_Bach_Bao_Cac_Loai.PRICE = (int)dataTable.Rows[num]["FLD_PRICE"];
			x_Bach_Bao_Cac_Loai.DESC = dataTable.Rows[num]["FLD_DESC"].ToString();
			x_Bach_Bao_Cac_Loai.TYPE = (int)dataTable.Rows[num]["FLD_TYPE"];
			x_Bach_Bao_Cac_Loai.RETURN = (int)dataTable.Rows[num]["FLD_RETURN"];
			x_Bach_Bao_Cac_Loai.NUMBER = (int)dataTable.Rows[num]["FLD_NUMBER"];
			x_Bach_Bao_Cac_Loai.MAGIC0 = (int)dataTable.Rows[num]["FLD_MAGIC1"];
			x_Bach_Bao_Cac_Loai.MAGIC1 = (int)dataTable.Rows[num]["FLD_MAGIC2"];
			x_Bach_Bao_Cac_Loai.MAGIC2 = (int)dataTable.Rows[num]["FLD_MAGIC3"];
			x_Bach_Bao_Cac_Loai.MAGIC3 = (int)dataTable.Rows[num]["FLD_MAGIC4"];
			x_Bach_Bao_Cac_Loai.MAGIC4 = (int)dataTable.Rows[num]["FLD_MAGIC5"];
			x_Bach_Bao_Cac_Loai.ThucTinh = (int)dataTable.Rows[num]["FLD_SoCapPhuHon"];
			x_Bach_Bao_Cac_Loai.TrungCapHon = (int)dataTable.Rows[num]["FLD_TrungCapPhuHon"];
			x_Bach_Bao_Cac_Loai.TienHoa = (int)dataTable.Rows[num]["FLD_TienHoa"];
			x_Bach_Bao_Cac_Loai.KhoaLai = (int)dataTable.Rows[num]["FLD_PhaiChangKhoaLai"];
			x_Bach_Bao_Cac_Loai.NgaySuDung = (int)dataTable.Rows[num]["FLD_DAYS"];
			World.BachBaoCat_ThuocTinhVatPhamClassList.Add(x_Bach_Bao_Cac_Loai.PID, x_Bach_Bao_Cac_Loai);
			num++;
			IL_345:
			goto IL_C2;
			IL_34C:
			dataTable.Dispose();
		}

		// Token: 0x0600053F RID: 1343 RVA: 0x00030420 File Offset: 0x0002E620
		private void button1_Click(object sender, EventArgs e)
		{
			bool flag = this.listBox1.Items.Count == 0;
			bool flag2 = flag;
			if (flag2)
			{
				MessageBox.Show("请先查询数据库!", "Msg");
			}
			else
			{
				bool flag3 = this.textBox1.Text == "";
				bool flag4 = flag3;
				if (flag4)
				{
					MessageBox.Show("请先选择要修改的物品!", "Msg");
				}
				else
				{
					bool flag5 = this.textBox14.Text.Length > 120;
					bool flag6 = flag5;
					if (flag6)
					{
						MessageBox.Show("装备说明不能超过120个文字!");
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
							try
							{
								string text = string.Format("UPDATE ITEMSELL  SET FLD_Name='{1}',FLD_PRICE={2}, FLD_TYPE={3},FLD_RETURN={4},FLD_NUMBER={5},FLD_MAGIC1={6},FLD_MAGIC2={7},FLD_MAGIC3={8},FLD_MAGIC4={9},FLD_MAGIC5={10},FLD_DESC='{11}',FLD_初级附魂={12},FLD_中级附魂={13},FLD_进化={14},FLD_是否绑定={15},FLD_DAYS={16} WHERE FLD_PID={0}", new object[]
								{
									int.Parse(this.textBox1.Text),
									this.textBox3.Text,
									int.Parse(this.textBox4.Text),
									int.Parse(this.textBox5.Text),
									int.Parse(this.textBox6.Text),
									int.Parse(this.textBox7.Text),
									int.Parse(this.textBox8.Text),
									int.Parse(this.textBox9.Text),
									int.Parse(this.textBox10.Text),
									int.Parse(this.textBox11.Text),
									int.Parse(this.textBox12.Text),
									this.textBox14.Text,
									int.Parse(this.textBox2.Text),
									int.Parse(this.textBox13.Text),
									int.Parse(this.textBox16.Text),
									int.Parse(this.textBox17.Text),
									int.Parse(this.textBox18.Text)
								});
								DBA.ExeSqlCommand(text, "BBG");
								MessageBox.Show("修改成功!");
								this.加载百宝阁();
							}
							catch (Exception)
							{
								MessageBox.Show("修改出错!");
							}
						}
					}
				}
			}
		}

		// Token: 0x06000540 RID: 1344 RVA: 0x000306E8 File Offset: 0x0002E8E8
		private void button4_Click(object sender, EventArgs e)
		{
			bool flag = this.listBox1.Items.Count == 0;
			bool flag2 = flag;
			if (flag2)
			{
				MessageBox.Show("请先查询数据库!", "Msg");
			}
			else
			{
				bool flag3 = this.textBox1.Text == "";
				bool flag4 = flag3;
				if (flag4)
				{
					MessageBox.Show("请先选择要修改的物品!", "Msg");
				}
				else
				{
					bool flag5 = this.textBox14.Text.Length > 120;
					bool flag6 = flag5;
					if (flag6)
					{
						MessageBox.Show("装备说明不能超过120个文字!");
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
							try
							{
								for (;;)
								{
									int num = 0;
									for (;;)
									{
										for (;;)
										{
											switch ((num >= this.listBox1.Items.Count) ? 5 : 7)
											{
											case 0:
												goto IL_121;
											case 1:
												goto IL_126;
											case 2:
												goto IL_128;
											case 3:
												continue;
											case 4:
											case 6:
												continue;
											case 5:
												goto IL_12E;
											case 7:
												goto IL_130;
											}
											goto Block_8;
										}
										IL_130:
										bool flag9 = !this.listBox1.Items[num].Equals(this.textBox3.Text);
										bool flag10 = !flag9;
										if (flag10)
										{
											goto Block_9;
										}
										num++;
									}
									Block_8:;
								}
								IL_121:
								goto IL_355;
								IL_126:
								IL_128:
								goto IL_181;
								IL_12E:
								string text = string.Format("insert INTO ITEMSELL ( FLD_PID,FLD_Name, FLD_PRICE,FLD_TYPE,FLD_RETURN,FLD_NUMBER,FLD_MAGIC1,FLD_MAGIC2,FLD_MAGIC3,FLD_MAGIC4,FLD_MAGIC5,FLD_DESC,FLD_初级附魂,FLD_中级附魂,FLD_进化,FLD_是否绑定,FLD_DAYS)VALUES({0},'{1}',{2},{3},{4},{5},{6},{7},{8},{9},{10},'{11}',{12},{13},{14},{15},{16})", new object[]
								{
									int.Parse(this.textBox1.Text),
									this.textBox3.Text,
									int.Parse(this.textBox4.Text),
									int.Parse(this.textBox5.Text),
									int.Parse(this.textBox6.Text),
									int.Parse(this.textBox7.Text),
									int.Parse(this.textBox8.Text),
									int.Parse(this.textBox9.Text),
									int.Parse(this.textBox10.Text),
									int.Parse(this.textBox11.Text),
									int.Parse(this.textBox12.Text),
									this.textBox14.Text,
									int.Parse(this.textBox2.Text),
									int.Parse(this.textBox13.Text),
									int.Parse(this.textBox16.Text),
									int.Parse(this.textBox17.Text),
									int.Parse(this.textBox18.Text)
								});
								DBA.ExeSqlCommand(text, "BBG");
								MessageBox.Show("添加成功!");
								this.加载百宝阁();
								this.刷新();
								return;
								Block_9:
								goto IL_355;
								IL_181:
								return;
								IL_355:
								MessageBox.Show("物品重复请重新添加!");
							}
							catch (Exception)
							{
								MessageBox.Show("添加出错!");
							}
						}
					}
				}
			}
		}

		// Token: 0x06000541 RID: 1345 RVA: 0x00030A8C File Offset: 0x0002EC8C
		private void button5_Click(object sender, EventArgs e)
		{
			bool flag = !string.IsNullOrEmpty(this.listBox1.Text) && this.listBox1.Items.Count > 0;
			bool flag2 = flag;
			if (flag2)
			{
				string text = "delete  from ITEMSELL where FLD_NAME='" + this.listBox1.Text + "'";
				bool flag3 = DBA.ExeSqlCommand(text, "BBG") == -1;
				bool flag4 = flag3;
				if (flag4)
				{
					MessageBox.Show("删除错误!");
				}
				else
				{
					this.加载百宝阁();
					this.刷新();
					MessageBox.Show("删除成功!");
				}
			}
		}
	}
}
