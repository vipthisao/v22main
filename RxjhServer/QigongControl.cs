using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using RxjhServer.DbClss;

namespace RxjhServer
{
	// Token: 0x0200009F RID: 159
	public partial class QigongControl : Form
	{
		// Token: 0x06001028 RID: 4136 RVA: 0x001A1060 File Offset: 0x0019F260
		public QigongControl()
		{
			this.InitializeComponent();
		}

		// Token: 0x06001029 RID: 4137 RVA: 0x001A10D8 File Offset: 0x0019F2D8
		public QigongControl(int job)
		{
			this.Select(this.comboBox1.SelectedIndex + 1);
		}

		// Token: 0x0600102A RID: 4138 RVA: 0x00005CEC File Offset: 0x00003EEC
		private void QigongControl_Load(object sender, EventArgs e)
		{
			this.comboBox1.SelectedIndex = 0;
		}

		// Token: 0x0600102B RID: 4139 RVA: 0x00002F6D File Offset: 0x0000116D
		private void label7_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x0600102C RID: 4140 RVA: 0x00005CFC File Offset: 0x00003EFC
		private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.Select(this.comboBox1.SelectedIndex + 1);
			QigongControl.job = this.comboBox1.SelectedIndex + 1;
		}

		// Token: 0x0600102D RID: 4141 RVA: 0x001A115C File Offset: 0x0019F35C
		public void Select(int job)
		{
			World.SetQigongOption_Tool();
			foreach (QigongOptionClass qigongOptionClass in World.List_QigongOption_Tool.Values)
			{
				bool flag = job == qigongOptionClass.FLD_JOB;
				bool flag2 = flag;
				if (flag2)
				{
					bool flag3 = qigongOptionClass.FLD_INDEX == 0;
					bool flag4 = flag3;
					if (flag4)
					{
						this.Show_Qigong_1(qigongOptionClass.FLD_NAME, qigongOptionClass.FLD_DES, qigongOptionClass.FLD_Chiso1.ToString(), qigongOptionClass.FLD_Bonus1.ToString(), qigongOptionClass.FLD_Chiso2.ToString(), qigongOptionClass.FLD_Bonus2.ToString(), qigongOptionClass.FLD_Hieuqua1.ToString(), qigongOptionClass.FLD_Hieuqua2.ToString());
						this.QigongID_1 = qigongOptionClass.FLD_PID;
					}
					else
					{
						bool flag5 = qigongOptionClass.FLD_INDEX == 1;
						bool flag6 = flag5;
						if (flag6)
						{
							this.Show_Qigong_2(qigongOptionClass.FLD_NAME, qigongOptionClass.FLD_DES, qigongOptionClass.FLD_Chiso1.ToString(), qigongOptionClass.FLD_Bonus1.ToString(), qigongOptionClass.FLD_Chiso2.ToString(), qigongOptionClass.FLD_Bonus2.ToString(), qigongOptionClass.FLD_Hieuqua1.ToString(), qigongOptionClass.FLD_Hieuqua2.ToString());
							this.QigongID_2 = qigongOptionClass.FLD_PID;
						}
						else
						{
							bool flag7 = qigongOptionClass.FLD_INDEX == 2;
							bool flag8 = flag7;
							if (flag8)
							{
								this.Show_Qigong_3(qigongOptionClass.FLD_NAME, qigongOptionClass.FLD_DES, qigongOptionClass.FLD_Chiso1.ToString(), qigongOptionClass.FLD_Bonus1.ToString(), qigongOptionClass.FLD_Chiso2.ToString(), qigongOptionClass.FLD_Bonus2.ToString(), qigongOptionClass.FLD_Hieuqua1.ToString(), qigongOptionClass.FLD_Hieuqua2.ToString());
								this.QigongID_3 = qigongOptionClass.FLD_PID;
							}
							else
							{
								bool flag9 = qigongOptionClass.FLD_INDEX == 3;
								bool flag10 = flag9;
								if (flag10)
								{
									this.Show_Qigong_4(qigongOptionClass.FLD_NAME, qigongOptionClass.FLD_DES, qigongOptionClass.FLD_Chiso1.ToString(), qigongOptionClass.FLD_Bonus1.ToString(), qigongOptionClass.FLD_Chiso2.ToString(), qigongOptionClass.FLD_Bonus2.ToString(), qigongOptionClass.FLD_Hieuqua1.ToString(), qigongOptionClass.FLD_Hieuqua2.ToString());
									this.QigongID_4 = qigongOptionClass.FLD_PID;
								}
								else
								{
									bool flag11 = qigongOptionClass.FLD_INDEX == 4;
									bool flag12 = flag11;
									if (flag12)
									{
										this.Show_Qigong_5(qigongOptionClass.FLD_NAME, qigongOptionClass.FLD_DES, qigongOptionClass.FLD_Chiso1.ToString(), qigongOptionClass.FLD_Bonus1.ToString(), qigongOptionClass.FLD_Chiso2.ToString(), qigongOptionClass.FLD_Bonus2.ToString(), qigongOptionClass.FLD_Hieuqua1.ToString(), qigongOptionClass.FLD_Hieuqua2.ToString());
										this.QigongID_5 = qigongOptionClass.FLD_PID;
									}
									else
									{
										bool flag13 = qigongOptionClass.FLD_INDEX == 5;
										bool flag14 = flag13;
										if (flag14)
										{
											this.Show_Qigong_6(qigongOptionClass.FLD_NAME, qigongOptionClass.FLD_DES, qigongOptionClass.FLD_Chiso1.ToString(), qigongOptionClass.FLD_Bonus1.ToString(), qigongOptionClass.FLD_Chiso2.ToString(), qigongOptionClass.FLD_Bonus2.ToString(), qigongOptionClass.FLD_Hieuqua1.ToString(), qigongOptionClass.FLD_Hieuqua2.ToString());
											this.QigongID_6 = qigongOptionClass.FLD_PID;
										}
										else
										{
											bool flag15 = qigongOptionClass.FLD_INDEX == 6;
											bool flag16 = flag15;
											if (flag16)
											{
												this.Show_Qigong_7(qigongOptionClass.FLD_NAME, qigongOptionClass.FLD_DES, qigongOptionClass.FLD_Chiso1.ToString(), qigongOptionClass.FLD_Bonus1.ToString(), qigongOptionClass.FLD_Chiso2.ToString(), qigongOptionClass.FLD_Bonus2.ToString(), qigongOptionClass.FLD_Hieuqua1.ToString(), qigongOptionClass.FLD_Hieuqua2.ToString());
												this.QigongID_7 = qigongOptionClass.FLD_PID;
											}
											else
											{
												bool flag17 = qigongOptionClass.FLD_INDEX == 7;
												bool flag18 = flag17;
												if (flag18)
												{
													this.Show_Qigong_8(qigongOptionClass.FLD_NAME, qigongOptionClass.FLD_DES, qigongOptionClass.FLD_Chiso1.ToString(), qigongOptionClass.FLD_Bonus1.ToString(), qigongOptionClass.FLD_Chiso2.ToString(), qigongOptionClass.FLD_Bonus2.ToString(), qigongOptionClass.FLD_Hieuqua1.ToString(), qigongOptionClass.FLD_Hieuqua2.ToString());
													this.QigongID_8 = qigongOptionClass.FLD_PID;
												}
												else
												{
													bool flag19 = qigongOptionClass.FLD_INDEX == 8;
													bool flag20 = flag19;
													if (flag20)
													{
														this.Show_Qigong_9(qigongOptionClass.FLD_NAME, qigongOptionClass.FLD_DES, qigongOptionClass.FLD_Chiso1.ToString(), qigongOptionClass.FLD_Bonus1.ToString(), qigongOptionClass.FLD_Chiso2.ToString(), qigongOptionClass.FLD_Bonus2.ToString(), qigongOptionClass.FLD_Hieuqua1.ToString(), qigongOptionClass.FLD_Hieuqua2.ToString());
														this.QigongID_9 = qigongOptionClass.FLD_PID;
													}
													else
													{
														bool flag21 = qigongOptionClass.FLD_INDEX == 9;
														bool flag22 = flag21;
														if (flag22)
														{
															this.Show_Qigong_10(qigongOptionClass.FLD_NAME, qigongOptionClass.FLD_DES, qigongOptionClass.FLD_Chiso1.ToString(), qigongOptionClass.FLD_Bonus1.ToString(), qigongOptionClass.FLD_Chiso2.ToString(), qigongOptionClass.FLD_Bonus2.ToString(), qigongOptionClass.FLD_Hieuqua1.ToString(), qigongOptionClass.FLD_Hieuqua2.ToString());
															this.QigongID_10 = qigongOptionClass.FLD_PID;
														}
														else
														{
															bool flag23 = qigongOptionClass.FLD_INDEX == 10;
															bool flag24 = flag23;
															if (flag24)
															{
																this.Show_Qigong_11(qigongOptionClass.FLD_NAME, qigongOptionClass.FLD_DES, qigongOptionClass.FLD_Chiso1.ToString(), qigongOptionClass.FLD_Bonus1.ToString(), qigongOptionClass.FLD_Chiso2.ToString(), qigongOptionClass.FLD_Bonus2.ToString(), qigongOptionClass.FLD_Hieuqua1.ToString(), qigongOptionClass.FLD_Hieuqua2.ToString());
																this.QigongID_11 = qigongOptionClass.FLD_PID;
															}
															else
															{
																bool flag25 = qigongOptionClass.FLD_INDEX == 11;
																bool flag26 = flag25;
																if (flag26)
																{
																	this.Show_Qigong_12(qigongOptionClass.FLD_NAME, qigongOptionClass.FLD_DES, qigongOptionClass.FLD_Chiso1.ToString(), qigongOptionClass.FLD_Bonus1.ToString(), qigongOptionClass.FLD_Chiso2.ToString(), qigongOptionClass.FLD_Bonus2.ToString(), qigongOptionClass.FLD_Hieuqua1.ToString(), qigongOptionClass.FLD_Hieuqua2.ToString());
																	this.QigongID_12 = qigongOptionClass.FLD_PID;
																}
															}
														}
													}
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x0600102E RID: 4142 RVA: 0x001A18F8 File Offset: 0x0019FAF8
		public void Show_Qigong_1(string name, string des, string cs1, string bn1, string cs2, string bn2, string hq1, string hq2)
		{
			this.txboxName1.Text = name;
			this.txboxDes1.Text = des;
			this.txboxCs1.Text = cs1;
			this.txboxCs2.Text = cs2;
			this.txboxBn1.Text = bn1;
			this.txboxBn2.Text = bn2;
			this.txboxHq1.Text = hq1;
			this.txboxHq2.Text = hq2;
		}

		// Token: 0x0600102F RID: 4143 RVA: 0x001A1974 File Offset: 0x0019FB74
		public void Show_Qigong_2(string name, string des, string cs1, string bn1, string cs2, string bn2, string hq1, string hq2)
		{
			this.txboxName2.Text = name;
			this.txboxDes2.Text = des;
			this.txboxCs1_2.Text = cs1;
			this.txboxCs2_2.Text = cs2;
			this.txboxBn1_2.Text = bn1;
			this.txboxBn2_2.Text = bn2;
			this.txboxHq1_2.Text = hq1;
			this.txboxHq2_2.Text = hq2;
		}

		// Token: 0x06001030 RID: 4144 RVA: 0x001A19F0 File Offset: 0x0019FBF0
		public void Show_Qigong_3(string name, string des, string cs1, string bn1, string cs2, string bn2, string hq1, string hq2)
		{
			this.txboxName3.Text = name;
			this.txboxDes3.Text = des;
			this.txboxCs1_3.Text = cs1;
			this.txboxCs2_3.Text = cs2;
			this.txboxBn1_3.Text = bn1;
			this.txboxBn2_3.Text = bn2;
			this.txboxHq1_3.Text = hq1;
			this.txboxHq2_3.Text = hq2;
		}

		// Token: 0x06001031 RID: 4145 RVA: 0x001A1A6C File Offset: 0x0019FC6C
		public void Show_Qigong_4(string name, string des, string cs1, string bn1, string cs2, string bn2, string hq1, string hq2)
		{
			this.txboxName4.Text = name;
			this.txboxDes4.Text = des;
			this.txboxCs1_4.Text = cs1;
			this.txboxCs2_4.Text = cs2;
			this.txboxBn1_4.Text = bn1;
			this.txboxBn2_4.Text = bn2;
			this.txboxHq1_4.Text = hq1;
			this.txboxHq2_4.Text = hq2;
		}

		// Token: 0x06001032 RID: 4146 RVA: 0x001A1AE8 File Offset: 0x0019FCE8
		public void Show_Qigong_5(string name, string des, string cs1, string bn1, string cs2, string bn2, string hq1, string hq2)
		{
			this.txboxName5.Text = name;
			this.txboxDes5.Text = des;
			this.txboxCs1_5.Text = cs1;
			this.txboxCs2_5.Text = cs2;
			this.txboxBn1_5.Text = bn1;
			this.txboxBn2_5.Text = bn2;
			this.txboxHq1_5.Text = hq1;
			this.txboxHq2_5.Text = hq2;
		}

		// Token: 0x06001033 RID: 4147 RVA: 0x001A1B64 File Offset: 0x0019FD64
		public void Show_Qigong_6(string name, string des, string cs1, string bn1, string cs2, string bn2, string hq1, string hq2)
		{
			this.txboxName6.Text = name;
			this.txboxDes6.Text = des;
			this.txboxCs1_6.Text = cs1;
			this.txboxCs2_6.Text = cs2;
			this.txboxBn1_6.Text = bn1;
			this.txboxBn2_6.Text = bn2;
			this.txboxHq1_6.Text = hq1;
			this.txboxHq2_6.Text = hq2;
		}

		// Token: 0x06001034 RID: 4148 RVA: 0x001A1BE0 File Offset: 0x0019FDE0
		public void Show_Qigong_7(string name, string des, string cs1, string bn1, string cs2, string bn2, string hq1, string hq2)
		{
			this.txboxName7.Text = name;
			this.txboxDes7.Text = des;
			this.txboxCs1_7.Text = cs1;
			this.txboxCs2_7.Text = cs2;
			this.txboxBn1_7.Text = bn1;
			this.txboxBn2_7.Text = bn2;
			this.txboxHq1_7.Text = hq1;
			this.txboxHq2_7.Text = hq2;
		}

		// Token: 0x06001035 RID: 4149 RVA: 0x001A1C5C File Offset: 0x0019FE5C
		public void Show_Qigong_8(string name, string des, string cs1, string bn1, string cs2, string bn2, string hq1, string hq2)
		{
			this.txboxName8.Text = name;
			this.txboxDes8.Text = des;
			this.txboxCs1_8.Text = cs1;
			this.txboxCs2_8.Text = cs2;
			this.txboxBn1_8.Text = bn1;
			this.txboxBn2_8.Text = bn2;
			this.txboxHq1_8.Text = hq1;
			this.txboxHq2_8.Text = hq2;
		}

		// Token: 0x06001036 RID: 4150 RVA: 0x001A1CD8 File Offset: 0x0019FED8
		public void Show_Qigong_9(string name, string des, string cs1, string bn1, string cs2, string bn2, string hq1, string hq2)
		{
			this.txboxName9.Text = name;
			this.txboxDes9.Text = des;
			this.txboxCs1_9.Text = cs1;
			this.txboxCs2_9.Text = cs2;
			this.txboxBn1_9.Text = bn1;
			this.txboxBn2_9.Text = bn2;
			this.txboxHq1_9.Text = hq1;
			this.txboxHq2_9.Text = hq2;
		}

		// Token: 0x06001037 RID: 4151 RVA: 0x001A1D54 File Offset: 0x0019FF54
		public void Show_Qigong_10(string name, string des, string cs1, string bn1, string cs2, string bn2, string hq1, string hq2)
		{
			this.txboxName10.Text = name;
			this.txboxDes10.Text = des;
			this.txboxCs1_10.Text = cs1;
			this.txboxCs2_10.Text = cs2;
			this.txboxBn1_10.Text = bn1;
			this.txboxBn2_10.Text = bn2;
			this.txboxHq1_10.Text = hq1;
			this.txboxHq2_10.Text = hq2;
		}

		// Token: 0x06001038 RID: 4152 RVA: 0x001A1DD0 File Offset: 0x0019FFD0
		public void Show_Qigong_11(string name, string des, string cs1, string bn1, string cs2, string bn2, string hq1, string hq2)
		{
			this.txboxName11.Text = name;
			this.txboxDes11.Text = des;
			this.txboxCs1_11.Text = cs1;
			this.txboxCs2_11.Text = cs2;
			this.txboxBn1_11.Text = bn1;
			this.txboxBn2_11.Text = bn2;
			this.txboxHq1_11.Text = hq1;
			this.txboxHq2_11.Text = hq2;
		}

		// Token: 0x06001039 RID: 4153 RVA: 0x001A1E4C File Offset: 0x001A004C
		public void Show_Qigong_12(string name, string des, string cs1, string bn1, string cs2, string bn2, string hq1, string hq2)
		{
			this.txboxName12.Text = name;
			this.txboxDes12.Text = des;
			this.txboxCs1_12.Text = cs1;
			this.txboxCs2_12.Text = cs2;
			this.txboxBn1_12.Text = bn1;
			this.txboxBn2_12.Text = bn2;
			this.txboxHq1_12.Text = hq1;
			this.txboxHq2_12.Text = hq2;
		}

		// Token: 0x0600103A RID: 4154 RVA: 0x001A1EC8 File Offset: 0x001A00C8
		private void btnEdit1_Click(object sender, EventArgs e)
		{
			bool flag = this.btnEdit1.Text == "Sửa";
			bool flag2 = flag;
			if (flag2)
			{
				this.txboxName1.Enabled = true;
				this.txboxDes1.Enabled = true;
				this.txboxCs1.Enabled = true;
				this.txboxCs2.Enabled = true;
				this.txboxBn1.Enabled = true;
				this.txboxBn2.Enabled = true;
				this.txboxHq1.Enabled = true;
				this.txboxHq2.Enabled = true;
				this.btnEdit1.Text = "Lưu";
			}
			else
			{
				DialogResult dialogResult = MessageBox.Show("Bạn chắc muốn thay đổi thông số của khí công : " + this.txboxName1.Text + " ?", "Thông báo", MessageBoxButtons.YesNo);
				bool flag3 = dialogResult == DialogResult.Yes;
				bool flag4 = flag3;
				if (flag4)
				{
					DBA.GetDBToDataTable(string.Format("UPDATE TBL_QigongOption SET FLD_NAME=N'{0}', FLD_DES=N'{1}', FLD_Chiso1={2}, FLD_Bonus1={3}, FLD_Chiso2={4}, FLD_Bonus2={5}, FLD_Hieuqua1={6}, FLD_Hieuqua2={7} WHERE FLD_PID={8}", new object[]
					{
						this.txboxName1.Text,
						this.txboxDes1.Text,
						double.Parse(this.txboxCs1.Text),
						double.Parse(this.txboxBn1.Text),
						double.Parse(this.txboxCs2.Text),
						double.Parse(this.txboxBn2.Text),
						double.Parse(this.txboxHq1.Text),
						double.Parse(this.txboxHq2.Text),
						this.QigongID_1
					}), "PublicDb");
					this.txboxName1.Enabled = false;
					this.txboxDes1.Enabled = false;
					this.txboxCs1.Enabled = false;
					this.txboxCs2.Enabled = false;
					this.txboxBn1.Enabled = false;
					this.txboxBn2.Enabled = false;
					this.txboxHq1.Enabled = false;
					this.txboxHq2.Enabled = false;
					this.btnEdit1.Text = "Sửa";
					this.Select(this.comboBox1.SelectedIndex + 1);
				}
				else
				{
					this.txboxName1.Enabled = false;
					this.txboxDes1.Enabled = false;
					this.txboxCs1.Enabled = false;
					this.txboxCs2.Enabled = false;
					this.txboxBn1.Enabled = false;
					this.txboxBn2.Enabled = false;
					this.txboxHq1.Enabled = false;
					this.txboxHq2.Enabled = false;
					this.btnEdit1.Text = "Sửa";
				}
			}
		}

		// Token: 0x0600103B RID: 4155 RVA: 0x001A2190 File Offset: 0x001A0390
		private void btnEdit2_Click(object sender, EventArgs e)
		{
			bool flag = this.btnEdit2.Text == "Sửa";
			bool flag2 = flag;
			if (flag2)
			{
				this.txboxName2.Enabled = true;
				this.txboxDes2.Enabled = true;
				this.txboxCs1_2.Enabled = true;
				this.txboxCs2_2.Enabled = true;
				this.txboxBn1_2.Enabled = true;
				this.txboxBn2_2.Enabled = true;
				this.txboxHq1_2.Enabled = true;
				this.txboxHq2_2.Enabled = true;
				this.btnEdit2.Text = "Lưu";
			}
			else
			{
				DialogResult dialogResult = MessageBox.Show("Bạn chắc muốn thay đổi thông số của khí công : " + this.txboxName2.Text + " ?", "Thông báo", MessageBoxButtons.YesNo);
				bool flag3 = dialogResult == DialogResult.Yes;
				bool flag4 = flag3;
				if (flag4)
				{
					DBA.GetDBToDataTable(string.Format("UPDATE TBL_QigongOption SET FLD_NAME=N'{0}', FLD_DES=N'{1}', FLD_Chiso1={2}, FLD_Bonus1={3}, FLD_Chiso2={4}, FLD_Bonus2={5}, FLD_Hieuqua1={6}, FLD_Hieuqua2={7} WHERE FLD_PID={8}", new object[]
					{
						this.txboxName2.Text,
						this.txboxDes2.Text,
						double.Parse(this.txboxCs1_2.Text),
						double.Parse(this.txboxBn1_2.Text),
						double.Parse(this.txboxCs2_2.Text),
						double.Parse(this.txboxBn2_2.Text),
						double.Parse(this.txboxHq1_2.Text),
						double.Parse(this.txboxHq2_2.Text),
						this.QigongID_2
					}), "PublicDb");
					this.txboxName2.Enabled = false;
					this.txboxDes2.Enabled = false;
					this.txboxCs1_2.Enabled = false;
					this.txboxCs2_2.Enabled = false;
					this.txboxBn1_2.Enabled = false;
					this.txboxBn2_2.Enabled = false;
					this.txboxHq1_2.Enabled = false;
					this.txboxHq2_2.Enabled = false;
					this.btnEdit2.Text = "Sửa";
					this.Select(this.comboBox1.SelectedIndex + 1);
				}
				else
				{
					this.txboxName2.Enabled = false;
					this.txboxDes2.Enabled = false;
					this.txboxCs1_2.Enabled = false;
					this.txboxCs2_2.Enabled = false;
					this.txboxBn1_2.Enabled = false;
					this.txboxBn2_2.Enabled = false;
					this.txboxHq1_2.Enabled = false;
					this.txboxHq2_2.Enabled = false;
					this.btnEdit2.Text = "Sửa";
				}
			}
		}

		// Token: 0x0600103C RID: 4156 RVA: 0x001A2458 File Offset: 0x001A0658
		private void btnEdit3_Click(object sender, EventArgs e)
		{
			bool flag = this.btnEdit3.Text == "Sửa";
			bool flag2 = flag;
			if (flag2)
			{
				this.txboxName3.Enabled = true;
				this.txboxDes3.Enabled = true;
				this.txboxCs1_3.Enabled = true;
				this.txboxCs2_3.Enabled = true;
				this.txboxBn1_3.Enabled = true;
				this.txboxBn2_3.Enabled = true;
				this.txboxHq1_3.Enabled = true;
				this.txboxHq2_3.Enabled = true;
				this.btnEdit3.Text = "Lưu";
			}
			else
			{
				DialogResult dialogResult = MessageBox.Show("Bạn chắc muốn thay đổi thông số của khí công : " + this.txboxName3.Text + " ?", "Thông báo", MessageBoxButtons.YesNo);
				bool flag3 = dialogResult == DialogResult.Yes;
				bool flag4 = flag3;
				if (flag4)
				{
					DBA.GetDBToDataTable(string.Format("UPDATE TBL_QigongOption SET FLD_NAME=N'{0}', FLD_DES=N'{1}', FLD_Chiso1={2}, FLD_Bonus1={3}, FLD_Chiso2={4}, FLD_Bonus2={5}, FLD_Hieuqua1={6}, FLD_Hieuqua2={7} WHERE FLD_PID={8}", new object[]
					{
						this.txboxName3.Text,
						this.txboxDes3.Text,
						double.Parse(this.txboxCs1_3.Text),
						double.Parse(this.txboxBn1_3.Text),
						double.Parse(this.txboxCs2_3.Text),
						double.Parse(this.txboxBn2_3.Text),
						double.Parse(this.txboxHq1_3.Text),
						double.Parse(this.txboxHq2_3.Text),
						this.QigongID_3
					}), "PublicDb");
					this.txboxName3.Enabled = false;
					this.txboxDes3.Enabled = false;
					this.txboxCs1_3.Enabled = false;
					this.txboxCs2_3.Enabled = false;
					this.txboxBn1_3.Enabled = false;
					this.txboxBn2_3.Enabled = false;
					this.txboxHq1_3.Enabled = false;
					this.txboxHq2_3.Enabled = false;
					this.btnEdit3.Text = "Sửa";
					this.Select(this.comboBox1.SelectedIndex + 1);
				}
				else
				{
					this.txboxName3.Enabled = false;
					this.txboxDes3.Enabled = false;
					this.txboxCs1_3.Enabled = false;
					this.txboxCs2_3.Enabled = false;
					this.txboxBn1_3.Enabled = false;
					this.txboxBn2_3.Enabled = false;
					this.txboxHq1_3.Enabled = false;
					this.txboxHq2_3.Enabled = false;
					this.btnEdit3.Text = "Sửa";
				}
			}
		}

		// Token: 0x0600103D RID: 4157 RVA: 0x001A2720 File Offset: 0x001A0920
		private void btnEdit4_Click(object sender, EventArgs e)
		{
			bool flag = this.btnEdit4.Text == "Sửa";
			bool flag2 = flag;
			if (flag2)
			{
				this.txboxName4.Enabled = true;
				this.txboxDes4.Enabled = true;
				this.txboxCs1_4.Enabled = true;
				this.txboxCs2_4.Enabled = true;
				this.txboxBn1_4.Enabled = true;
				this.txboxBn2_4.Enabled = true;
				this.txboxHq1_4.Enabled = true;
				this.txboxHq2_4.Enabled = true;
				this.btnEdit4.Text = "Lưu";
			}
			else
			{
				DialogResult dialogResult = MessageBox.Show("Bạn chắc muốn thay đổi thông số của khí công : " + this.txboxName4.Text + " ?", "Thông báo", MessageBoxButtons.YesNo);
				bool flag3 = dialogResult == DialogResult.Yes;
				bool flag4 = flag3;
				if (flag4)
				{
					DBA.GetDBToDataTable(string.Format("UPDATE TBL_QigongOption SET FLD_NAME=N'{0}', FLD_DES=N'{1}', FLD_Chiso1={2}, FLD_Bonus1={3}, FLD_Chiso2={4}, FLD_Bonus2={5}, FLD_Hieuqua1={6}, FLD_Hieuqua2={7} WHERE FLD_PID={8}", new object[]
					{
						this.txboxName4.Text,
						this.txboxDes4.Text,
						double.Parse(this.txboxCs1_4.Text),
						double.Parse(this.txboxBn1_4.Text),
						double.Parse(this.txboxCs2_4.Text),
						double.Parse(this.txboxBn2_4.Text),
						double.Parse(this.txboxHq1_4.Text),
						double.Parse(this.txboxHq2_4.Text),
						this.QigongID_4
					}), "PublicDb");
					this.txboxName4.Enabled = false;
					this.txboxDes4.Enabled = false;
					this.txboxCs1_4.Enabled = false;
					this.txboxCs2_4.Enabled = false;
					this.txboxBn1_4.Enabled = false;
					this.txboxBn2_4.Enabled = false;
					this.txboxHq1_4.Enabled = false;
					this.txboxHq2_4.Enabled = false;
					this.btnEdit4.Text = "Sửa";
					this.Select(this.comboBox1.SelectedIndex + 1);
				}
				else
				{
					this.txboxName4.Enabled = false;
					this.txboxDes4.Enabled = false;
					this.txboxCs1_4.Enabled = false;
					this.txboxCs2_4.Enabled = false;
					this.txboxBn1_4.Enabled = false;
					this.txboxBn2_4.Enabled = false;
					this.txboxHq1_4.Enabled = false;
					this.txboxHq2_4.Enabled = false;
					this.btnEdit4.Text = "Sửa";
				}
			}
		}

		// Token: 0x0600103E RID: 4158 RVA: 0x001A29E8 File Offset: 0x001A0BE8
		private void btnEdit5_Click(object sender, EventArgs e)
		{
			bool flag = this.btnEdit5.Text == "Sửa";
			bool flag2 = flag;
			if (flag2)
			{
				this.txboxName5.Enabled = true;
				this.txboxDes5.Enabled = true;
				this.txboxCs1_5.Enabled = true;
				this.txboxCs2_5.Enabled = true;
				this.txboxBn1_5.Enabled = true;
				this.txboxBn2_5.Enabled = true;
				this.txboxHq1_5.Enabled = true;
				this.txboxHq2_5.Enabled = true;
				this.btnEdit5.Text = "Lưu";
			}
			else
			{
				DialogResult dialogResult = MessageBox.Show("Bạn chắc muốn thay đổi thông số của khí công : " + this.txboxName5.Text + " ?", "Thông báo", MessageBoxButtons.YesNo);
				bool flag3 = dialogResult == DialogResult.Yes;
				bool flag4 = flag3;
				if (flag4)
				{
					DBA.GetDBToDataTable(string.Format("UPDATE TBL_QigongOption SET FLD_NAME=N'{0}', FLD_DES=N'{1}', FLD_Chiso1={2}, FLD_Bonus1={3}, FLD_Chiso2={4}, FLD_Bonus2={5}, FLD_Hieuqua1={6}, FLD_Hieuqua2={7} WHERE FLD_PID={8}", new object[]
					{
						this.txboxName5.Text,
						this.txboxDes5.Text,
						double.Parse(this.txboxCs1_5.Text),
						double.Parse(this.txboxBn1_5.Text),
						double.Parse(this.txboxCs2_5.Text),
						double.Parse(this.txboxBn2_5.Text),
						double.Parse(this.txboxHq1_5.Text),
						double.Parse(this.txboxHq2_5.Text),
						this.QigongID_5
					}), "PublicDb");
					this.txboxName5.Enabled = false;
					this.txboxDes5.Enabled = false;
					this.txboxCs1_5.Enabled = false;
					this.txboxCs2_5.Enabled = false;
					this.txboxBn1_5.Enabled = false;
					this.txboxBn2_5.Enabled = false;
					this.txboxHq1_5.Enabled = false;
					this.txboxHq2_5.Enabled = false;
					this.btnEdit5.Text = "Sửa";
					this.Select(this.comboBox1.SelectedIndex + 1);
				}
				else
				{
					this.txboxName5.Enabled = false;
					this.txboxDes5.Enabled = false;
					this.txboxCs1_5.Enabled = false;
					this.txboxCs2_5.Enabled = false;
					this.txboxBn1_5.Enabled = false;
					this.txboxBn2_5.Enabled = false;
					this.txboxHq1_5.Enabled = false;
					this.txboxHq2_5.Enabled = false;
					this.btnEdit5.Text = "Sửa";
				}
			}
		}

		// Token: 0x0600103F RID: 4159 RVA: 0x001A2CB0 File Offset: 0x001A0EB0
		private void btnEdit6_Click(object sender, EventArgs e)
		{
			bool flag = this.btnEdit6.Text == "Sửa";
			bool flag2 = flag;
			if (flag2)
			{
				this.txboxName6.Enabled = true;
				this.txboxDes6.Enabled = true;
				this.txboxCs1_6.Enabled = true;
				this.txboxCs2_6.Enabled = true;
				this.txboxBn1_6.Enabled = true;
				this.txboxBn2_6.Enabled = true;
				this.txboxHq1_6.Enabled = true;
				this.txboxHq2_6.Enabled = true;
				this.btnEdit6.Text = "Lưu";
			}
			else
			{
				DialogResult dialogResult = MessageBox.Show("Bạn chắc muốn thay đổi thông số của khí công : " + this.txboxName6.Text + " ?", "Thông báo", MessageBoxButtons.YesNo);
				bool flag3 = dialogResult == DialogResult.Yes;
				bool flag4 = flag3;
				if (flag4)
				{
					DBA.GetDBToDataTable(string.Format("UPDATE TBL_QigongOption SET FLD_NAME=N'{0}', FLD_DES=N'{1}', FLD_Chiso1={2}, FLD_Bonus1={3}, FLD_Chiso2={4}, FLD_Bonus2={5}, FLD_Hieuqua1={6}, FLD_Hieuqua2={7} WHERE FLD_PID={8}", new object[]
					{
						this.txboxName6.Text,
						this.txboxDes6.Text,
						double.Parse(this.txboxCs1_6.Text),
						double.Parse(this.txboxBn1_6.Text),
						double.Parse(this.txboxCs2_6.Text),
						double.Parse(this.txboxBn2_6.Text),
						double.Parse(this.txboxHq1_6.Text),
						double.Parse(this.txboxHq2_6.Text),
						this.QigongID_6
					}), "PublicDb");
					this.txboxName6.Enabled = false;
					this.txboxDes6.Enabled = false;
					this.txboxCs1_6.Enabled = false;
					this.txboxCs2_6.Enabled = false;
					this.txboxBn1_6.Enabled = false;
					this.txboxBn2_6.Enabled = false;
					this.txboxHq1_6.Enabled = false;
					this.txboxHq2_6.Enabled = false;
					this.btnEdit6.Text = "Sửa";
					this.Select(this.comboBox1.SelectedIndex + 1);
				}
				else
				{
					this.txboxName6.Enabled = false;
					this.txboxDes6.Enabled = false;
					this.txboxCs1_6.Enabled = false;
					this.txboxCs2_6.Enabled = false;
					this.txboxBn1_6.Enabled = false;
					this.txboxBn2_6.Enabled = false;
					this.txboxHq1_6.Enabled = false;
					this.txboxHq2_6.Enabled = false;
					this.btnEdit6.Text = "Sửa";
				}
			}
		}

		// Token: 0x06001040 RID: 4160 RVA: 0x001A2F78 File Offset: 0x001A1178
		private void btnEdit7_Click(object sender, EventArgs e)
		{
			bool flag = this.btnEdit7.Text == "Sửa";
			bool flag2 = flag;
			if (flag2)
			{
				this.txboxName7.Enabled = true;
				this.txboxDes7.Enabled = true;
				this.txboxCs1_7.Enabled = true;
				this.txboxCs2_7.Enabled = true;
				this.txboxBn1_7.Enabled = true;
				this.txboxBn2_7.Enabled = true;
				this.txboxHq1_7.Enabled = true;
				this.txboxHq2_7.Enabled = true;
				this.btnEdit7.Text = "Lưu";
			}
			else
			{
				DialogResult dialogResult = MessageBox.Show("Bạn chắc muốn thay đổi thông số của khí công : " + this.txboxName7.Text + " ?", "Thông báo", MessageBoxButtons.YesNo);
				bool flag3 = dialogResult == DialogResult.Yes;
				bool flag4 = flag3;
				if (flag4)
				{
					DBA.GetDBToDataTable(string.Format("UPDATE TBL_QigongOption SET FLD_NAME=N'{0}', FLD_DES=N'{1}', FLD_Chiso1={2}, FLD_Bonus1={3}, FLD_Chiso2={4}, FLD_Bonus2={5}, FLD_Hieuqua1={6}, FLD_Hieuqua2={7} WHERE FLD_PID={8}", new object[]
					{
						this.txboxName7.Text,
						this.txboxDes7.Text,
						double.Parse(this.txboxCs1_7.Text),
						double.Parse(this.txboxBn1_7.Text),
						double.Parse(this.txboxCs2_7.Text),
						double.Parse(this.txboxBn2_7.Text),
						double.Parse(this.txboxHq1_7.Text),
						double.Parse(this.txboxHq2_7.Text),
						this.QigongID_7
					}), "PublicDb");
					this.txboxName7.Enabled = false;
					this.txboxDes7.Enabled = false;
					this.txboxCs1_7.Enabled = false;
					this.txboxCs2_7.Enabled = false;
					this.txboxBn1_7.Enabled = false;
					this.txboxBn2_7.Enabled = false;
					this.txboxHq1_7.Enabled = false;
					this.txboxHq2_7.Enabled = false;
					this.btnEdit7.Text = "Sửa";
					this.Select(this.comboBox1.SelectedIndex + 1);
				}
				else
				{
					this.txboxName7.Enabled = false;
					this.txboxDes7.Enabled = false;
					this.txboxCs1_7.Enabled = false;
					this.txboxCs2_7.Enabled = false;
					this.txboxBn1_7.Enabled = false;
					this.txboxBn2_7.Enabled = false;
					this.txboxHq1_7.Enabled = false;
					this.txboxHq2_7.Enabled = false;
					this.btnEdit7.Text = "Sửa";
				}
			}
		}

		// Token: 0x06001041 RID: 4161 RVA: 0x001A3240 File Offset: 0x001A1440
		private void btnEdit8_Click(object sender, EventArgs e)
		{
			bool flag = this.btnEdit8.Text == "Sửa";
			bool flag2 = flag;
			if (flag2)
			{
				this.txboxName8.Enabled = true;
				this.txboxDes8.Enabled = true;
				this.txboxCs1_8.Enabled = true;
				this.txboxCs2_8.Enabled = true;
				this.txboxBn1_8.Enabled = true;
				this.txboxBn2_8.Enabled = true;
				this.txboxHq1_8.Enabled = true;
				this.txboxHq2_8.Enabled = true;
				this.btnEdit8.Text = "Lưu";
			}
			else
			{
				DialogResult dialogResult = MessageBox.Show("Bạn chắc muốn thay đổi thông số của khí công : " + this.txboxName8.Text + " ?", "Thông báo", MessageBoxButtons.YesNo);
				bool flag3 = dialogResult == DialogResult.Yes;
				bool flag4 = flag3;
				if (flag4)
				{
					DBA.GetDBToDataTable(string.Format("UPDATE TBL_QigongOption SET FLD_NAME=N'{0}', FLD_DES=N'{1}', FLD_Chiso1={2}, FLD_Bonus1={3}, FLD_Chiso2={4}, FLD_Bonus2={5}, FLD_Hieuqua1={6}, FLD_Hieuqua2={7} WHERE FLD_PID={8}", new object[]
					{
						this.txboxName8.Text,
						this.txboxDes8.Text,
						double.Parse(this.txboxCs1_8.Text),
						double.Parse(this.txboxBn1_8.Text),
						double.Parse(this.txboxCs2_8.Text),
						double.Parse(this.txboxBn2_8.Text),
						double.Parse(this.txboxHq1_8.Text),
						double.Parse(this.txboxHq2_8.Text),
						this.QigongID_8
					}), "PublicDb");
					this.txboxName8.Enabled = false;
					this.txboxDes8.Enabled = false;
					this.txboxCs1_8.Enabled = false;
					this.txboxCs2_8.Enabled = false;
					this.txboxBn1_8.Enabled = false;
					this.txboxBn2_8.Enabled = false;
					this.txboxHq1_8.Enabled = false;
					this.txboxHq2_8.Enabled = false;
					this.btnEdit8.Text = "Sửa";
					this.Select(this.comboBox1.SelectedIndex + 1);
				}
				else
				{
					this.txboxName8.Enabled = false;
					this.txboxDes8.Enabled = false;
					this.txboxCs1_8.Enabled = false;
					this.txboxCs2_8.Enabled = false;
					this.txboxBn1_8.Enabled = false;
					this.txboxBn2_8.Enabled = false;
					this.txboxHq1_8.Enabled = false;
					this.txboxHq2_8.Enabled = false;
					this.btnEdit8.Text = "Sửa";
				}
			}
		}

		// Token: 0x06001042 RID: 4162 RVA: 0x001A3508 File Offset: 0x001A1708
		private void btnEdit9_Click(object sender, EventArgs e)
		{
			bool flag = this.btnEdit9.Text == "Sửa";
			bool flag2 = flag;
			if (flag2)
			{
				this.txboxName9.Enabled = true;
				this.txboxDes9.Enabled = true;
				this.txboxCs1_9.Enabled = true;
				this.txboxCs2_9.Enabled = true;
				this.txboxBn1_9.Enabled = true;
				this.txboxBn2_9.Enabled = true;
				this.txboxHq1_9.Enabled = true;
				this.txboxHq2_9.Enabled = true;
				this.btnEdit9.Text = "Lưu";
			}
			else
			{
				DialogResult dialogResult = MessageBox.Show("Bạn chắc muốn thay đổi thông số của khí công : " + this.txboxName9.Text + " ?", "Thông báo", MessageBoxButtons.YesNo);
				bool flag3 = dialogResult == DialogResult.Yes;
				bool flag4 = flag3;
				if (flag4)
				{
					DBA.GetDBToDataTable(string.Format("UPDATE TBL_QigongOption SET FLD_NAME=N'{0}', FLD_DES=N'{1}', FLD_Chiso1={2}, FLD_Bonus1={3}, FLD_Chiso2={4}, FLD_Bonus2={5}, FLD_Hieuqua1={6}, FLD_Hieuqua2={7} WHERE FLD_PID={8}", new object[]
					{
						this.txboxName9.Text,
						this.txboxDes9.Text,
						double.Parse(this.txboxCs1_9.Text),
						double.Parse(this.txboxBn1_9.Text),
						double.Parse(this.txboxCs2_9.Text),
						double.Parse(this.txboxBn2_9.Text),
						double.Parse(this.txboxHq1_9.Text),
						double.Parse(this.txboxHq2_9.Text),
						this.QigongID_9
					}), "PublicDb");
					this.txboxName9.Enabled = false;
					this.txboxDes9.Enabled = false;
					this.txboxCs1_9.Enabled = false;
					this.txboxCs2_9.Enabled = false;
					this.txboxBn1_9.Enabled = false;
					this.txboxBn2_9.Enabled = false;
					this.txboxHq1_9.Enabled = false;
					this.txboxHq2_9.Enabled = false;
					this.btnEdit9.Text = "Sửa";
					this.Select(this.comboBox1.SelectedIndex + 1);
				}
				else
				{
					this.txboxName9.Enabled = false;
					this.txboxDes9.Enabled = false;
					this.txboxCs1_9.Enabled = false;
					this.txboxCs2_9.Enabled = false;
					this.txboxBn1_9.Enabled = false;
					this.txboxBn2_9.Enabled = false;
					this.txboxHq1_9.Enabled = false;
					this.txboxHq2_9.Enabled = false;
					this.btnEdit9.Text = "Sửa";
				}
			}
		}

		// Token: 0x06001043 RID: 4163 RVA: 0x001A37D0 File Offset: 0x001A19D0
		private void btnEdit10_Click(object sender, EventArgs e)
		{
			bool flag = this.btnEdit10.Text == "Sửa";
			bool flag2 = flag;
			if (flag2)
			{
				this.txboxName10.Enabled = true;
				this.txboxDes10.Enabled = true;
				this.txboxCs1_10.Enabled = true;
				this.txboxCs2_10.Enabled = true;
				this.txboxBn1_10.Enabled = true;
				this.txboxBn2_10.Enabled = true;
				this.txboxHq1_10.Enabled = true;
				this.txboxHq2_10.Enabled = true;
				this.btnEdit10.Text = "Lưu";
			}
			else
			{
				DialogResult dialogResult = MessageBox.Show("Bạn chắc muốn thay đổi thông số của khí công : " + this.txboxName10.Text + " ?", "Thông báo", MessageBoxButtons.YesNo);
				bool flag3 = dialogResult == DialogResult.Yes;
				bool flag4 = flag3;
				if (flag4)
				{
					DBA.GetDBToDataTable(string.Format("UPDATE TBL_QigongOption SET FLD_NAME=N'{0}', FLD_DES=N'{1}', FLD_Chiso1={2}, FLD_Bonus1={3}, FLD_Chiso2={4}, FLD_Bonus2={5}, FLD_Hieuqua1={6}, FLD_Hieuqua2={7} WHERE FLD_PID={8}", new object[]
					{
						this.txboxName10.Text,
						this.txboxDes10.Text,
						double.Parse(this.txboxCs1_10.Text),
						double.Parse(this.txboxBn1_10.Text),
						double.Parse(this.txboxCs2_10.Text),
						double.Parse(this.txboxBn2_10.Text),
						double.Parse(this.txboxHq1_10.Text),
						double.Parse(this.txboxHq2_10.Text),
						this.QigongID_10
					}), "PublicDb");
					this.txboxName10.Enabled = false;
					this.txboxDes10.Enabled = false;
					this.txboxCs1_10.Enabled = false;
					this.txboxCs2_10.Enabled = false;
					this.txboxBn1_10.Enabled = false;
					this.txboxBn2_10.Enabled = false;
					this.txboxHq1_10.Enabled = false;
					this.txboxHq2_10.Enabled = false;
					this.btnEdit10.Text = "Sửa";
					this.Select(this.comboBox1.SelectedIndex + 1);
				}
				else
				{
					this.txboxName10.Enabled = false;
					this.txboxDes10.Enabled = false;
					this.txboxCs1_10.Enabled = false;
					this.txboxCs2_10.Enabled = false;
					this.txboxBn1_10.Enabled = false;
					this.txboxBn2_10.Enabled = false;
					this.txboxHq1_10.Enabled = false;
					this.txboxHq2_10.Enabled = false;
					this.btnEdit10.Text = "Sửa";
				}
			}
		}

		// Token: 0x06001044 RID: 4164 RVA: 0x001A3A98 File Offset: 0x001A1C98
		private void btnEdit11_Click(object sender, EventArgs e)
		{
			bool flag = this.btnEdit11.Text == "Sửa";
			bool flag2 = flag;
			if (flag2)
			{
				this.txboxName11.Enabled = true;
				this.txboxDes11.Enabled = true;
				this.txboxCs1_11.Enabled = true;
				this.txboxCs2_11.Enabled = true;
				this.txboxBn1_11.Enabled = true;
				this.txboxBn2_11.Enabled = true;
				this.txboxHq1_11.Enabled = true;
				this.txboxHq2_11.Enabled = true;
				this.btnEdit11.Text = "Lưu";
			}
			else
			{
				DialogResult dialogResult = MessageBox.Show("Bạn chắc muốn thay đổi thông số của khí công : " + this.txboxName11.Text + " ?", "Thông báo", MessageBoxButtons.YesNo);
				bool flag3 = dialogResult == DialogResult.Yes;
				bool flag4 = flag3;
				if (flag4)
				{
					DBA.GetDBToDataTable(string.Format("UPDATE TBL_QigongOption SET FLD_NAME=N'{0}', FLD_DES=N'{1}', FLD_Chiso1={2}, FLD_Bonus1={3}, FLD_Chiso2={4}, FLD_Bonus2={5}, FLD_Hieuqua1={6}, FLD_Hieuqua2={7} WHERE FLD_PID={8}", new object[]
					{
						this.txboxName11.Text,
						this.txboxDes11.Text,
						double.Parse(this.txboxCs1_11.Text),
						double.Parse(this.txboxBn1_11.Text),
						double.Parse(this.txboxCs2_11.Text),
						double.Parse(this.txboxBn2_11.Text),
						double.Parse(this.txboxHq1_11.Text),
						double.Parse(this.txboxHq2_11.Text),
						this.QigongID_11
					}), "PublicDb");
					this.txboxName11.Enabled = false;
					this.txboxDes11.Enabled = false;
					this.txboxCs1_11.Enabled = false;
					this.txboxCs2_11.Enabled = false;
					this.txboxBn1_11.Enabled = false;
					this.txboxBn2_11.Enabled = false;
					this.txboxHq1_11.Enabled = false;
					this.txboxHq2_11.Enabled = false;
					this.btnEdit11.Text = "Sửa";
					this.Select(this.comboBox1.SelectedIndex + 1);
				}
				else
				{
					this.txboxName11.Enabled = false;
					this.txboxDes11.Enabled = false;
					this.txboxCs1_11.Enabled = false;
					this.txboxCs2_11.Enabled = false;
					this.txboxBn1_11.Enabled = false;
					this.txboxBn2_11.Enabled = false;
					this.txboxHq1_11.Enabled = false;
					this.txboxHq2_11.Enabled = false;
					this.btnEdit11.Text = "Sửa";
				}
			}
		}

		// Token: 0x06001045 RID: 4165 RVA: 0x001A3D60 File Offset: 0x001A1F60
		private void btnEdit12_Click(object sender, EventArgs e)
		{
			bool flag = this.btnEdit12.Text == "Sửa";
			bool flag2 = flag;
			if (flag2)
			{
				this.txboxName12.Enabled = true;
				this.txboxDes12.Enabled = true;
				this.txboxCs1_12.Enabled = true;
				this.txboxCs2_12.Enabled = true;
				this.txboxBn1_12.Enabled = true;
				this.txboxBn2_12.Enabled = true;
				this.txboxHq1_12.Enabled = true;
				this.txboxHq2_12.Enabled = true;
				this.btnEdit12.Text = "Lưu";
			}
			else
			{
				DialogResult dialogResult = MessageBox.Show("Bạn chắc muốn thay đổi thông số của khí công : " + this.txboxName12.Text + " ?", "Thông báo", MessageBoxButtons.YesNo);
				bool flag3 = dialogResult == DialogResult.Yes;
				bool flag4 = flag3;
				if (flag4)
				{
					DBA.GetDBToDataTable(string.Format("UPDATE TBL_QigongOption SET FLD_NAME=N'{0}', FLD_DES=N'{1}', FLD_Chiso1={2}, FLD_Bonus1={3}, FLD_Chiso2={4}, FLD_Bonus2={5}, FLD_Hieuqua1={6}, FLD_Hieuqua2={7} WHERE FLD_PID={8}", new object[]
					{
						this.txboxName12.Text,
						this.txboxDes12.Text,
						double.Parse(this.txboxCs1_12.Text),
						double.Parse(this.txboxBn1_12.Text),
						double.Parse(this.txboxCs2_12.Text),
						double.Parse(this.txboxBn2_12.Text),
						double.Parse(this.txboxHq1_12.Text),
						double.Parse(this.txboxHq2_12.Text),
						this.QigongID_12
					}), "PublicDb");
					this.txboxName12.Enabled = false;
					this.txboxDes12.Enabled = false;
					this.txboxCs1_12.Enabled = false;
					this.txboxCs2_12.Enabled = false;
					this.txboxBn1_12.Enabled = false;
					this.txboxBn2_12.Enabled = false;
					this.txboxHq1_12.Enabled = false;
					this.txboxHq2_12.Enabled = false;
					this.btnEdit12.Text = "Sửa";
					this.Select(this.comboBox1.SelectedIndex + 1);
				}
				else
				{
					this.txboxName12.Enabled = false;
					this.txboxDes12.Enabled = false;
					this.txboxCs1_12.Enabled = false;
					this.txboxCs2_12.Enabled = false;
					this.txboxBn1_12.Enabled = false;
					this.txboxBn2_12.Enabled = false;
					this.txboxHq1_12.Enabled = false;
					this.txboxHq2_12.Enabled = false;
					this.btnEdit12.Text = "Sửa";
				}
			}
		}

		// Token: 0x06001046 RID: 4166 RVA: 0x001A4028 File Offset: 0x001A2228
		private QigongOptionClass GetCurrentQigong(int job, int index)
		{
			foreach (QigongOptionClass qigongOptionClass in World.List_QigongOption_Tool.Values)
			{
				bool flag = qigongOptionClass.FLD_JOB == job && qigongOptionClass.FLD_INDEX == index;
				bool flag2 = flag;
				if (flag2)
				{
					return qigongOptionClass;
				}
			}
			return null;
		}

		// Token: 0x06001047 RID: 4167 RVA: 0x001A40A8 File Offset: 0x001A22A8
		private void btnDetail1_Click(object sender, EventArgs e)
		{
			QigongControlDetail qigongControlDetail = new QigongControlDetail(this.GetCurrentQigong(this.comboBox1.SelectedIndex + 1, 0));
			qigongControlDetail.ShowDialog();
		}

		// Token: 0x06001048 RID: 4168 RVA: 0x001A40D8 File Offset: 0x001A22D8
		private void btnDetail2_Click(object sender, EventArgs e)
		{
			QigongControlDetail qigongControlDetail = new QigongControlDetail(this.GetCurrentQigong(this.comboBox1.SelectedIndex + 1, 1));
			qigongControlDetail.ShowDialog();
		}

		// Token: 0x06001049 RID: 4169 RVA: 0x001A4108 File Offset: 0x001A2308
		private void btnDetail3_Click(object sender, EventArgs e)
		{
			QigongControlDetail qigongControlDetail = new QigongControlDetail(this.GetCurrentQigong(this.comboBox1.SelectedIndex + 1, 2));
			qigongControlDetail.ShowDialog();
		}

		// Token: 0x0600104A RID: 4170 RVA: 0x001A4138 File Offset: 0x001A2338
		private void btnDetail4_Click(object sender, EventArgs e)
		{
			QigongControlDetail qigongControlDetail = new QigongControlDetail(this.GetCurrentQigong(this.comboBox1.SelectedIndex + 1, 3));
			qigongControlDetail.ShowDialog();
		}

		// Token: 0x0600104B RID: 4171 RVA: 0x001A4168 File Offset: 0x001A2368
		private void btnDetail5_Click(object sender, EventArgs e)
		{
			QigongControlDetail qigongControlDetail = new QigongControlDetail(this.GetCurrentQigong(this.comboBox1.SelectedIndex + 1, 4));
			qigongControlDetail.ShowDialog();
		}

		// Token: 0x0600104C RID: 4172 RVA: 0x001A4198 File Offset: 0x001A2398
		private void btnDetail6_Click(object sender, EventArgs e)
		{
			QigongControlDetail qigongControlDetail = new QigongControlDetail(this.GetCurrentQigong(this.comboBox1.SelectedIndex + 1, 5));
			qigongControlDetail.ShowDialog();
		}

		// Token: 0x0600104D RID: 4173 RVA: 0x001A41C8 File Offset: 0x001A23C8
		private void btnDetail7_Click(object sender, EventArgs e)
		{
			QigongControlDetail qigongControlDetail = new QigongControlDetail(this.GetCurrentQigong(this.comboBox1.SelectedIndex + 1, 6));
			qigongControlDetail.ShowDialog();
		}

		// Token: 0x0600104E RID: 4174 RVA: 0x001A41F8 File Offset: 0x001A23F8
		private void btnDetail8_Click(object sender, EventArgs e)
		{
			QigongControlDetail qigongControlDetail = new QigongControlDetail(this.GetCurrentQigong(this.comboBox1.SelectedIndex + 1, 7));
			qigongControlDetail.ShowDialog();
		}

		// Token: 0x0600104F RID: 4175 RVA: 0x001A4228 File Offset: 0x001A2428
		private void btnDetail9_Click(object sender, EventArgs e)
		{
			QigongControlDetail qigongControlDetail = new QigongControlDetail(this.GetCurrentQigong(this.comboBox1.SelectedIndex + 1, 8));
			qigongControlDetail.ShowDialog();
		}

		// Token: 0x06001050 RID: 4176 RVA: 0x001A4258 File Offset: 0x001A2458
		private void btnDetail10_Click(object sender, EventArgs e)
		{
			QigongControlDetail qigongControlDetail = new QigongControlDetail(this.GetCurrentQigong(this.comboBox1.SelectedIndex + 1, 9));
			qigongControlDetail.ShowDialog();
		}

		// Token: 0x06001051 RID: 4177 RVA: 0x001A4288 File Offset: 0x001A2488
		private void btnDetail11_Click(object sender, EventArgs e)
		{
			QigongControlDetail qigongControlDetail = new QigongControlDetail(this.GetCurrentQigong(this.comboBox1.SelectedIndex + 1, 10));
			qigongControlDetail.ShowDialog();
		}

		// Token: 0x06001052 RID: 4178 RVA: 0x001A42B8 File Offset: 0x001A24B8
		private void btnDetail12_Click(object sender, EventArgs e)
		{
			QigongControlDetail qigongControlDetail = new QigongControlDetail(this.GetCurrentQigong(this.comboBox1.SelectedIndex + 1, 11));
			qigongControlDetail.ShowDialog();
		}

		// Token: 0x06001053 RID: 4179 RVA: 0x001A42E8 File Offset: 0x001A24E8
		private void button1_Click(object sender, EventArgs e)
		{
			DialogResult dialogResult = MessageBox.Show("Bạn muốn cập nhật lại thông số khí công cho server ?", "Thông báo", MessageBoxButtons.YesNo);
			bool flag = dialogResult == DialogResult.Yes;
			bool flag2 = flag;
			if (flag2)
			{
				World.SetQigongOption();
				MessageBox.Show("Cập nhật Qigong Option thành công : " + World.List_QigongOption.Count.ToString(), "Thông báo");
			}
		}

		// Token: 0x06001054 RID: 4180 RVA: 0x00005D25 File Offset: 0x00003F25
		private void button2_Click(object sender, EventArgs e)
		{
			this.Select(this.comboBox1.SelectedIndex + 1);
		}

		// Token: 0x040009A4 RID: 2468
		private int QigongID_1 = 0;

		// Token: 0x040009A5 RID: 2469
		private int QigongID_2 = 0;

		// Token: 0x040009A6 RID: 2470
		private int QigongID_3 = 0;

		// Token: 0x040009A7 RID: 2471
		private int QigongID_4 = 0;

		// Token: 0x040009A8 RID: 2472
		private int QigongID_5 = 0;

		// Token: 0x040009A9 RID: 2473
		private int QigongID_6 = 0;

		// Token: 0x040009AA RID: 2474
		private int QigongID_7 = 0;

		// Token: 0x040009AB RID: 2475
		private int QigongID_8 = 0;

		// Token: 0x040009AC RID: 2476
		private int QigongID_9 = 0;

		// Token: 0x040009AD RID: 2477
		private int QigongID_10 = 0;

		// Token: 0x040009AE RID: 2478
		private int QigongID_11 = 0;

		// Token: 0x040009AF RID: 2479
		private int QigongID_12 = 0;

		// Token: 0x040009B0 RID: 2480
		public static int job;
	}
}
