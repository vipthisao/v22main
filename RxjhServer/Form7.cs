using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using RxjhServer.DbClss;

namespace RxjhServer
{
	// Token: 0x0200005E RID: 94
	public partial class Form7 : Form
	{
		// Token: 0x0600056D RID: 1389 RVA: 0x00003CD7 File Offset: 0x00001ED7
		public Form7()
		{
			this.InitializeComponent();
			this.label28.Text = "0";
		}

		// Token: 0x0600056E RID: 1390 RVA: 0x00037558 File Offset: 0x00035758
		private void 刷新()
		{
			this.listBox1.Items.Clear();
			string text = "select FLD_NAME from TBL_XWWL_ITEM";
			DataTable dbtoDataTable = DBA.GetDBToDataTable(text, "PublicDb");
			for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
			{
				this.listBox1.Items.Add(dbtoDataTable.Rows[i]["FLD_NAME"].ToString());
			}
			this.label28.Text = dbtoDataTable.Rows.Count.ToString();
			dbtoDataTable.Dispose();
		}

		// Token: 0x0600056F RID: 1391 RVA: 0x00037558 File Offset: 0x00035758
		private void button3_Click(object sender, EventArgs e)
		{
			this.listBox1.Items.Clear();
			string text = "select FLD_NAME from TBL_XWWL_ITEM";
			DataTable dbtoDataTable = DBA.GetDBToDataTable(text, "PublicDb");
			for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
			{
				this.listBox1.Items.Add(dbtoDataTable.Rows[i]["FLD_NAME"].ToString());
			}
			this.label28.Text = dbtoDataTable.Rows.Count.ToString();
			dbtoDataTable.Dispose();
		}

		// Token: 0x06000570 RID: 1392 RVA: 0x000375F8 File Offset: 0x000357F8
		private void listBox1_SelectedValueChanged(object sender, EventArgs e)
		{
			string text = "select * from TBL_XWWL_ITEM where FLD_NAME='" + this.listBox1.Text + "'";
			DataTable dbtoDataTable = DBA.GetDBToDataTable(text, "PublicDb");
			bool flag = dbtoDataTable.Rows.Count > 0;
			bool flag2 = flag;
			if (flag2)
			{
				this.textBox1.Text = dbtoDataTable.Rows[0]["FLD_PID"].ToString();
				this.textBox2.Text = dbtoDataTable.Rows[0]["FLD_QUESTITEM"].ToString();
				this.textBox3.Text = dbtoDataTable.Rows[0]["FLD_Name"].ToString();
				this.textBox4.Text = dbtoDataTable.Rows[0]["FLD_NJ"].ToString();
				this.textBox5.Text = dbtoDataTable.Rows[0]["FLD_RESIDE1"].ToString();
				this.textBox6.Text = dbtoDataTable.Rows[0]["FLD_RESIDE2"].ToString();
				this.textBox7.Text = dbtoDataTable.Rows[0]["FLD_SEX"].ToString();
				this.textBox8.Text = dbtoDataTable.Rows[0]["FLD_DF"].ToString();
				this.textBox9.Text = dbtoDataTable.Rows[0]["FLD_AT1"].ToString();
				this.textBox10.Text = dbtoDataTable.Rows[0]["FLD_AT2"].ToString();
				this.textBox11.Text = dbtoDataTable.Rows[0]["FLD_LEVEL"].ToString();
				this.textBox12.Text = dbtoDataTable.Rows[0]["FLD_JOB_LEVEL"].ToString();
				this.textBox13.Text = dbtoDataTable.Rows[0]["FLD_ZX"].ToString();
				this.textBox14.Text = dbtoDataTable.Rows[0]["FLD_DES"].ToString();
				this.textBox21.Text = dbtoDataTable.Rows[0]["FLD_TYPE"].ToString();
				this.textBox22.Text = dbtoDataTable.Rows[0]["FLD_WEIGHT"].ToString();
				this.textBox23.Text = dbtoDataTable.Rows[0]["FLD_MONEY"].ToString();
				this.textBox24.Text = dbtoDataTable.Rows[0]["FLD_EL"].ToString();
				this.textBox25.Text = dbtoDataTable.Rows[0]["FLD_WXJD"].ToString();
				this.textBox26.Text = dbtoDataTable.Rows[0]["FLD_WX"].ToString();
			}
			dbtoDataTable.Dispose();
		}

		// Token: 0x06000571 RID: 1393 RVA: 0x0003795C File Offset: 0x00035B5C
		private void button2_Click(object sender, EventArgs e)
		{
			bool flag = this.listBox1.Items.Count == 0;
			bool flag2 = flag;
			if (flag2)
			{
				MessageBox.Show("Vui lòng kiểm tra dữ liệu trước!", "Msg");
			}
			else
			{
				bool flag3 = this.textBox15.Text == "";
				bool flag4 = flag3;
				if (flag4)
				{
					MessageBox.Show("Vui lòng nhập nội dung cần truy vấn!", "Msg");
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
								MessageBox.Show("Vui lòng nhập đúng ID vật phẩm!", "Msg");
							}
							else
							{
								try
								{
									for (;;)
									{
										switch ((int.Parse(this.textBox15.Text) <= 0) ? 2 : 0)
										{
										case 0:
											goto IL_F6;
										case 2:
											goto IL_F8;
										case 3:
											goto IL_FA;
										}
									}
									IL_F6:
									goto IL_12B;
									IL_F8:
									MessageBox.Show("Phải là số nguyên");
									IL_FA:
									return;
								}
								catch (FormatException)
								{
									MessageBox.Show("Phải là số nguyên");
									return;
								}
								IL_12B:
								int num2 = Convert.ToInt32(this.textBox15.Text);
								string text = string.Format("select * from TBL_XWWL_ITEM where FLD_PID={0}", num2);
								DataTable dbtoDataTable = DBA.GetDBToDataTable(text, "PublicDb");
								bool flag8 = dbtoDataTable.Rows.Count > 0;
								bool flag9 = flag8;
								if (flag9)
								{
									this.textBox1.Text = dbtoDataTable.Rows[0]["FLD_PID"].ToString();
									this.textBox2.Text = dbtoDataTable.Rows[0]["FLD_QUESTITEM"].ToString();
									this.textBox3.Text = dbtoDataTable.Rows[0]["FLD_Name"].ToString();
									this.textBox4.Text = dbtoDataTable.Rows[0]["FLD_NJ"].ToString();
									this.textBox5.Text = dbtoDataTable.Rows[0]["FLD_RESIDE1"].ToString();
									this.textBox6.Text = dbtoDataTable.Rows[0]["FLD_RESIDE2"].ToString();
									this.textBox7.Text = dbtoDataTable.Rows[0]["FLD_SEX"].ToString();
									this.textBox8.Text = dbtoDataTable.Rows[0]["FLD_DF"].ToString();
									this.textBox9.Text = dbtoDataTable.Rows[0]["FLD_AT1"].ToString();
									this.textBox10.Text = dbtoDataTable.Rows[0]["FLD_AT2"].ToString();
									this.textBox11.Text = dbtoDataTable.Rows[0]["FLD_LEVEL"].ToString();
									this.textBox12.Text = dbtoDataTable.Rows[0]["FLD_JOB_LEVEL"].ToString();
									this.textBox13.Text = dbtoDataTable.Rows[0]["FLD_ZX"].ToString();
									this.textBox14.Text = dbtoDataTable.Rows[0]["FLD_DES"].ToString();
									this.textBox21.Text = dbtoDataTable.Rows[0]["FLD_TYPE"].ToString();
									this.textBox22.Text = dbtoDataTable.Rows[0]["FLD_WEIGHT"].ToString();
									this.textBox23.Text = dbtoDataTable.Rows[0]["FLD_MONEY"].ToString();
									this.textBox24.Text = dbtoDataTable.Rows[0]["FLD_EL"].ToString();
									this.textBox25.Text = dbtoDataTable.Rows[0]["FLD_WXJD"].ToString();
									this.textBox26.Text = dbtoDataTable.Rows[0]["FLD_WX"].ToString();
									this.textBox16.Text = dbtoDataTable.Rows[0]["FLD_HEAD_WEAR"].ToString();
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
									goto IL_553;
									Block_10:
									this.listBox1.SetSelected(num3, true);
									return;
								}
								MessageBox.Show("Không có vật phẩm như vậy, vui lòng kiểm tra lại PID！", "Msg");
								IL_553:
								dbtoDataTable.Dispose();
							}
						}
						catch (Exception ex)
						{
							MessageBox.Show(ex.ToString(), "Lỗi");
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
								DataTable dbtoDataTable2;
								int num4;
								for (;;)
								{
									string text2 = "select * from TBL_XWWL_ITEM where FLD_NAME like '%" + this.textBox15.Text + "%'";
									dbtoDataTable2 = DBA.GetDBToDataTable(text2, "PublicDb");
									for (;;)
									{
										bool flag15 = dbtoDataTable2.Rows.Count > 0;
										bool flag16 = !flag15;
										if (flag16)
										{
											goto Block_17;
										}
										for (;;)
										{
											this.textBox1.Text = dbtoDataTable2.Rows[0]["FLD_PID"].ToString();
											this.textBox2.Text = dbtoDataTable2.Rows[0]["FLD_QUESTITEM"].ToString();
											this.textBox3.Text = dbtoDataTable2.Rows[0]["FLD_Name"].ToString();
											this.textBox4.Text = dbtoDataTable2.Rows[0]["FLD_NJ"].ToString();
											this.textBox5.Text = dbtoDataTable2.Rows[0]["FLD_RESIDE1"].ToString();
											this.textBox6.Text = dbtoDataTable2.Rows[0]["FLD_RESIDE2"].ToString();
											this.textBox7.Text = dbtoDataTable2.Rows[0]["FLD_SEX"].ToString();
											this.textBox8.Text = dbtoDataTable2.Rows[0]["FLD_DF"].ToString();
											this.textBox9.Text = dbtoDataTable2.Rows[0]["FLD_AT1"].ToString();
											this.textBox10.Text = dbtoDataTable2.Rows[0]["FLD_AT2"].ToString();
											this.textBox11.Text = dbtoDataTable2.Rows[0]["FLD_LEVEL"].ToString();
											this.textBox12.Text = dbtoDataTable2.Rows[0]["FLD_JOB_LEVEL"].ToString();
											this.textBox13.Text = dbtoDataTable2.Rows[0]["FLD_ZX"].ToString();
											this.textBox14.Text = dbtoDataTable2.Rows[0]["FLD_DES"].ToString();
											this.textBox21.Text = dbtoDataTable2.Rows[0]["FLD_TYPE"].ToString();
											this.textBox22.Text = dbtoDataTable2.Rows[0]["FLD_WEIGHT"].ToString();
											this.textBox23.Text = dbtoDataTable2.Rows[0]["FLD_MONEY"].ToString();
											this.textBox24.Text = dbtoDataTable2.Rows[0]["FLD_EL"].ToString();
											this.textBox25.Text = dbtoDataTable2.Rows[0]["FLD_WXJD"].ToString();
											this.textBox26.Text = dbtoDataTable2.Rows[0]["FLD_WX"].ToString();
											this.textBox16.Text = dbtoDataTable2.Rows[0]["FLD_HEAD_WEAR"].ToString();
											num4 = 0;
											for (;;)
											{
												for (;;)
												{
													switch ((num4 >= this.listBox1.Items.Count) ? 11 : 6)
													{
													case 0:
														goto IL_9A3;
													case 1:
														goto IL_9A5;
													case 2:
														continue;
													case 3:
													case 9:
														continue;
													case 4:
														goto IL_9AB;
													case 5:
														goto IL_9AD;
													case 6:
														goto IL_9AF;
													case 7:
													case 8:
														goto IL_9B1;
													case 10:
														goto IL_9B3;
													case 11:
														goto IL_9B5;
													}
													goto Block_19;
												}
												IL_9AF:
												bool flag17 = !this.listBox1.Items[num4].Equals(this.textBox3.Text);
												bool flag18 = !flag17;
												if (flag18)
												{
													goto Block_20;
												}
												num4++;
											}
											IL_9B3:;
										}
										IL_9A3:;
									}
									Block_19:;
								}
								Block_17:
								MessageBox.Show("Không có vật phẩm như vậy, vui lòng kiểm tra lại！", "Msg");
								goto IL_A41;
								IL_9A5:
								goto IL_A16;
								IL_9AB:
								goto IL_A1A;
								IL_9AD:
								goto IL_A16;
								IL_9B1:
								IL_9B5:
								goto IL_A2D;
								Block_20:
								goto IL_A1A;
								IL_A16:
								return;
								IL_A1A:
								this.listBox1.SetSelected(num4, true);
								return;
								IL_A2D:
								IL_A41:
								dbtoDataTable2.Dispose();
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

		// Token: 0x06000572 RID: 1394 RVA: 0x00038434 File Offset: 0x00036634
		private void button1_Click(object sender, EventArgs e)
		{
			bool flag = this.listBox1.Items.Count == 0;
			bool flag2 = flag;
			if (flag2)
			{
				MessageBox.Show("Please query the database first", "Msg");
			}
			else
			{
				bool flag3 = this.textBox1.Text == "";
				bool flag4 = flag3;
				if (flag4)
				{
					MessageBox.Show("Vui lòng chọn mục cần sửa đổi!", "Msg");
				}
				else
				{
					bool flag5 = this.textBox14.Text.Length > 120;
					bool flag6 = flag5;
					if (flag6)
					{
						MessageBox.Show("Mô tả thiết bị không được quá 120 ký tự!");
					}
					else
					{
						bool flag7 = this.textBox3.Text.Length > 15;
						bool flag8 = flag7;
						if (flag8)
						{
							MessageBox.Show("Tên thiết bị không được quá 15 ký tự!");
						}
						else
						{
							try
							{
								string text = string.Format("UPDATE TBL_XWWL_ITEM  SET FLD_Name='{1}',FLD_RESIDE1={2}, FLD_RESIDE2={3},FLD_SEX={4},FLD_DF={5},FLD_AT1={6},FLD_AT2={7},FLD_LEVEL={8},FLD_JOB_LEVEL={9},FLD_ZX={10},FLD_WEIGHT={11},FLD_MONEY={12},FLD_WXJD={13},FLD_WX={14},FLD_HEAD_WEAR={15} WHERE FLD_PID={0}", new object[]
								{
									int.Parse(this.textBox1.Text),
									this.textBox3.Text,
									int.Parse(this.textBox5.Text),
									int.Parse(this.textBox6.Text),
									int.Parse(this.textBox7.Text),
									int.Parse(this.textBox8.Text),
									int.Parse(this.textBox9.Text),
									int.Parse(this.textBox10.Text),
									int.Parse(this.textBox11.Text),
									int.Parse(this.textBox12.Text),
									int.Parse(this.textBox13.Text),
									int.Parse(this.textBox22.Text),
									int.Parse(this.textBox23.Text),
									int.Parse(this.textBox25.Text),
									int.Parse(this.textBox26.Text),
									int.Parse(this.textBox16.Text)
								});
								DBA.ExeSqlCommand(text, "PublicDb");
								MessageBox.Show("Sửa đổi thành công!");
							}
							catch (Exception)
							{
								MessageBox.Show("Điều chỉnh lỗi!");
							}
						}
					}
				}
			}
		}
	}
}
