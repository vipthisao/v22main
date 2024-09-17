using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms; 
namespace RxjhServer
{
	// Token: 0x02000061 RID: 97
	public partial class frmCreateItem : Form
	{
		// Token: 0x06000585 RID: 1413 RVA: 0x00003D64 File Offset: 0x00001F64
		public frmCreateItem()
		{
			this.InitializeComponent();
		}

		// Token: 0x06000586 RID: 1414 RVA: 0x0003BC60 File Offset: 0x00039E60
		private void frmCreateItem_Load(object sender, EventArgs e)
		{
			try
			{
				this.cbNameNpc.AutoCompleteMode = AutoCompleteMode.Suggest;
				this.cbNameNpc.AutoCompleteSource = AutoCompleteSource.ListItems;
				this.cbNameNpc.DataSource = World.allConnectedChars.Values;
				this.cbNameNpc.DisplayMember = "UserName";
				this.cbNameNpc.ValueMember = "UserName";
				bool flag = World.allConnectedChars.Values.Count > 0;
				if (flag)
				{
					frmCreateItem.vplayer = World.allConnectedChars.Values.First<Players>();
					this.HamTaoTuiDoPhu();
					this.HamTaoTuiDoChinh();
					this.HamTaoClick();
				}
				this.grbTTCH.Enabled = false;
				this.grbOnline.Enabled = false;
				this.cbOption1.DataSource = this.CreateListOp();
				this.cbOption1.DisplayMember = "NameOp";
				this.cbOption1.ValueMember = "IdOp";
				this.cbOption1.SelectedIndex = 0;
				this.cbOption2.DataSource = this.CreateListOp();
				this.cbOption2.DisplayMember = "NameOp";
				this.cbOption2.ValueMember = "IdOp";
				this.cbOption2.SelectedIndex = 0;
				this.cbOption3.DataSource = this.CreateListOp();
				this.cbOption3.DisplayMember = "NameOp";
				this.cbOption3.ValueMember = "IdOp";
				this.cbOption3.SelectedIndex = 0;
				this.cbOption4.DataSource = this.CreateListOp();
				this.cbOption4.DisplayMember = "NameOp";
				this.cbOption4.ValueMember = "IdOp";
				this.cbOption4.SelectedIndex = 0;
				this.cbThuocTinh.DataSource = this.CreateListTT();
				this.cbThuocTinh.DisplayMember = "NameOp";
				this.cbThuocTinh.ValueMember = "IdOp";
				this.cbThuocTinh.SelectedIndex = 0;
				this.cbType.DataSource = this.CreateListType();
				this.cbType.DisplayMember = "NameOp";
				this.cbType.ValueMember = "IdOp";
				this.cbType.SelectedIndex = 0;
				this.cboJewelry.DataSource = this.CreateListJewelry();
				this.cboJewelry.DisplayMember = "NameOp";
				this.cboJewelry.ValueMember = "IdOp";
				this.cboJewelry.SelectedIndex = 0;
				this.cboSoulTrung.DataSource = this.CreateListSoulMedium();
				this.cboSoulTrung.DisplayMember = "NameOp";
				this.cboSoulTrung.ValueMember = "IdOp";
				this.cboSoulTrung.SelectedIndex = 0;
				this.cbxCHTrangSuc.DataSource = this.CreateTypeTrangSuc();
				this.cbxCHTrangSuc.DisplayMember = "NameOp";
				this.cbxCHTrangSuc.ValueMember = "IdOp";
				this.cbxCHTrangSuc.SelectedIndex = 0;
				this.cbTHPet.DataSource = this.CreateTHPet();
				this.cbTHPet.DisplayMember = "NameOp";
				this.cbTHPet.ValueMember = "IdOp";
				this.cbTHPet.SelectedIndex = 0;
			}
			catch (Exception)
			{
				throw;
			}
		}

		// Token: 0x06000587 RID: 1415 RVA: 0x0003BFD0 File Offset: 0x0003A1D0
		private List<ItemOp> CreateListType()
		{
			return new List<ItemOp>
			{
				new ItemOp
				{
					IdOp = 0,
					NameOp = "NONE"
				},
				new ItemOp
				{
					IdOp = 100000,
					NameOp = "Vu\u0303 khi\u0301 cươ\u0300ng ho\u0301a"
				},
				new ItemOp
				{
					IdOp = 200000,
					NameOp = "Trang bi\u0323 cươ\u0300ng ho\u0301a"
				},
				new ItemOp
				{
					IdOp = 1,
					NameOp = "Trang bi\u0323 như trong database"
				},
				new ItemOp
				{
					IdOp = 2,
					NameOp = "Máu/sâm siêu thị"
				},
				new ItemOp
				{
					IdOp = 3,
					NameOp = "Ngọc KC, HNT"
				},
				new ItemOp
				{
					IdOp = 4,
					NameOp = "Võ công Nhiệt Huyết Thạch"
				},
				new ItemOp
				{
					IdOp = 5,
					NameOp = "Kỳ ngọc thạch"
				},
				new ItemOp
				{
					IdOp = 6,
					NameOp = "Cường hóa trang sức"
				},
				new ItemOp
				{
					IdOp = 400000,
					NameOp = "Cường hóa áo choàng"
				},
				new ItemOp
				{
					IdOp = 1900000,
					NameOp = "Cường hóa linh thú"
				},
				new ItemOp
				{
					IdOp = 7,
					NameOp = "Thuộc Tính Thạch"
				}
			};
		}

		// Token: 0x06000588 RID: 1416 RVA: 0x0003C178 File Offset: 0x0003A378
		private List<ItemOp> CreateListOp()
		{
			return new List<ItemOp>
			{
				new ItemOp
				{
					IdOp = 0,
					NameOp = "No Options"
				},
				new ItemOp
				{
					IdOp = 10000,
					NameOp = "Công lư\u0323c"
				},
				new ItemOp
				{
					IdOp = 20000,
					NameOp = "Lực Phòng Ngự"
				},
				new ItemOp
				{
					IdOp = 30000,
					NameOp = "Sinh mệnh"
				},
				new ItemOp
				{
					IdOp = 40000,
					NameOp = "Nội Công"
				},
				new ItemOp
				{
					IdOp = 50000,
					NameOp = "Chính Xác"
				},
				new ItemOp
				{
					IdOp = 60000,
					NameOp = "Né Tránh"
				},
				new ItemOp
				{
					IdOp = 70000,
					NameOp = "Công Lực Võ Công"
				},
				new ItemOp
				{
					IdOp = 80000,
					NameOp = "Khí Công"
				},
				new ItemOp
				{
					IdOp = 90000,
					NameOp = "May mắn"
				},
				new ItemOp
				{
					IdOp = 110000,
					NameOp = "Phòng Ngự võ công"
				},
				new ItemOp
				{
					IdOp = 120000,
					NameOp = "Tiền"
				},
				new ItemOp
				{
					IdOp = 130000,
					NameOp = "Giảm tổn Thất Exp"
				},
				new ItemOp
				{
					IdOp = 1100000,
					NameOp = "Tự thiết lập"
				}
			};
		}

		// Token: 0x06000589 RID: 1417 RVA: 0x0003C384 File Offset: 0x0003A584
		private List<ItemOp> CreateListSoulMedium()
		{
			return new List<ItemOp>
			{
				new ItemOp
				{
					IdOp = 800000046,
					NameOp = "Hạ cấp kỳ ngọc thạch"
				},
				new ItemOp
				{
					IdOp = 800000047,
					NameOp = "Trung cấp kỳ ngọc thạch"
				},
				new ItemOp
				{
					IdOp = 800000048,
					NameOp = "Cao cấp kỳ ngọc thạch"
				},
				new ItemOp
				{
					IdOp = 800000049,
					NameOp = "Siêu cấp kỳ ngọc thạch"
				}
			};
		}

		// Token: 0x0600058A RID: 1418 RVA: 0x0003C42C File Offset: 0x0003A62C
		private List<ItemOp> CreateListJewelry()
		{
			List<ItemOp> list = new List<ItemOp>();
			list.Add(new ItemOp
			{
				IdOp = 0,
				NameOp = "No Options"
			});
			bool flag = this.cbType.SelectedIndex == 5;
			if (flag)
			{
				list.Add(new ItemOp
				{
					IdOp = 100000,
					NameOp = "Công lư\u0323c"
				});
				list.Add(new ItemOp
				{
					IdOp = 200000,
					NameOp = "Lực Phòng Ngự"
				});
				list.Add(new ItemOp
				{
					IdOp = 300000,
					NameOp = "Sinh mệnh"
				});
				list.Add(new ItemOp
				{
					IdOp = 400000,
					NameOp = "Nội Công"
				});
				list.Add(new ItemOp
				{
					IdOp = 500000,
					NameOp = "Chính Xác"
				});
				list.Add(new ItemOp
				{
					IdOp = 600000,
					NameOp = "Né Tránh"
				});
				list.Add(new ItemOp
				{
					IdOp = 700000,
					NameOp = "Công Lực Võ Công"
				});
				list.Add(new ItemOp
				{
					IdOp = 800000,
					NameOp = "Khí Công"
				});
				list.Add(new ItemOp
				{
					IdOp = 900000,
					NameOp = "May mắn"
				});
				list.Add(new ItemOp
				{
					IdOp = 1100000,
					NameOp = "Phòng Ngự võ công"
				});
			}
			else
			{
				bool flag2 = this.cbType.SelectedIndex == 11;
				if (flag2)
				{
					list.Add(new ItemOp
					{
						IdOp = 2001000,
						NameOp = "Thuộc Tính Hỏa"
					});
					list.Add(new ItemOp
					{
						IdOp = 2002000,
						NameOp = "Thuộc Tính Thủy"
					});
					list.Add(new ItemOp
					{
						IdOp = 2003000,
						NameOp = "Thuộc Tính Phong"
					});
					list.Add(new ItemOp
					{
						IdOp = 2004000,
						NameOp = "Thuộc Tính Nội"
					});
					list.Add(new ItemOp
					{
						IdOp = 2005000,
						NameOp = "Thuộc Tính Ngoại"
					});
					list.Add(new ItemOp
					{
						IdOp = 2006000,
						NameOp = "Thuộc Tính Độc"
					});
				}
			}
			return list;
		}

		// Token: 0x0600058B RID: 1419 RVA: 0x0003C6DC File Offset: 0x0003A8DC
		private List<ItemOp> CreateTHPet()
		{
			return new List<ItemOp>
			{
				new ItemOp
				{
					IdOp = 0,
					NameOp = "Tiến Hóa Bậc 1"
				},
				new ItemOp
				{
					IdOp = 220000001,
					NameOp = "Tiến Hóa Bậc 2"
				},
				new ItemOp
				{
					IdOp = 220000002,
					NameOp = "Tiến Hóa Bậc 3"
				},
				new ItemOp
				{
					IdOp = 220000003,
					NameOp = "Tiến Hóa Bậc 4"
				}
			};
		}

		// Token: 0x0600058C RID: 1420 RVA: 0x0003C780 File Offset: 0x0003A980
		private List<ItemOp> CreateTrungCap(int num)
		{
			List<ItemOp> list = new List<ItemOp>();
			bool flag = num == 1;
			if (flag)
			{
				list.Add(new ItemOp
				{
					IdOp = 0,
					NameOp = "Tỉnh Ngộ Cấp"
				});
				list.Add(new ItemOp
				{
					IdOp = 1,
					NameOp = "Tâm"
				});
				list.Add(new ItemOp
				{
					IdOp = 2,
					NameOp = "Khí"
				});
				list.Add(new ItemOp
				{
					IdOp = 3,
					NameOp = "Thể"
				});
				list.Add(new ItemOp
				{
					IdOp = 4,
					NameOp = "Hồn"
				});
				list.Add(new ItemOp
				{
					IdOp = 5,
					NameOp = "Phẫn Nộ"
				});
				list.Add(new ItemOp
				{
					IdOp = 6,
					NameOp = "Phục Cừu"
				});
				list.Add(new ItemOp
				{
					IdOp = 7,
					NameOp = "Hấp Hồn"
				});
				list.Add(new ItemOp
				{
					IdOp = 8,
					NameOp = "Kỳ Duyên"
				});
			}
			else
			{
				bool flag2 = num == 2;
				if (flag2)
				{
					list.Add(new ItemOp
					{
						IdOp = 0,
						NameOp = "Tỉnh Ngộ Cấp"
					});
					list.Add(new ItemOp
					{
						IdOp = 1,
						NameOp = "Tâm"
					});
					list.Add(new ItemOp
					{
						IdOp = 2,
						NameOp = "Khí"
					});
					list.Add(new ItemOp
					{
						IdOp = 3,
						NameOp = "Thể"
					});
					list.Add(new ItemOp
					{
						IdOp = 4,
						NameOp = "Hồn"
					});
					list.Add(new ItemOp
					{
						IdOp = 5,
						NameOp = "Hỗn Nguyên"
					});
					list.Add(new ItemOp
					{
						IdOp = 6,
						NameOp = "Di Tinh"
					});
					list.Add(new ItemOp
					{
						IdOp = 7,
						NameOp = "Hộ Thể"
					});
				}
			}
			return list;
		}

		// Token: 0x0600058D RID: 1421 RVA: 0x0003C9D8 File Offset: 0x0003ABD8
		private List<ItemOp> CreateOpTrungCap(int num)
		{
			List<ItemOp> list = new List<ItemOp>();
			list.Add(new ItemOp
			{
				IdOp = 0,
				NameOp = "None"
			});
			bool flag = this.cbType.SelectedIndex == 1;
			if (flag)
			{
				bool flag2 = num == 0;
				if (flag2)
				{
					list.Add(new ItemOp
					{
						IdOp = 21,
						NameOp = "+1"
					});
					list.Add(new ItemOp
					{
						IdOp = 22,
						NameOp = "+2"
					});
				}
				else
				{
					bool flag3 = num == 1;
					if (flag3)
					{
						list.Add(new ItemOp
						{
							IdOp = 1,
							NameOp = "1%"
						});
						list.Add(new ItemOp
						{
							IdOp = 2,
							NameOp = "2%"
						});
						list.Add(new ItemOp
						{
							IdOp = 3,
							NameOp = "3%"
						});
						list.Add(new ItemOp
						{
							IdOp = 4,
							NameOp = "4%"
						});
						list.Add(new ItemOp
						{
							IdOp = 5,
							NameOp = "5%"
						});
					}
					else
					{
						bool flag4 = num == 2;
						if (flag4)
						{
							list.Add(new ItemOp
							{
								IdOp = 6,
								NameOp = "1%"
							});
							list.Add(new ItemOp
							{
								IdOp = 7,
								NameOp = "2%"
							});
							list.Add(new ItemOp
							{
								IdOp = 8,
								NameOp = "3%"
							});
							list.Add(new ItemOp
							{
								IdOp = 9,
								NameOp = "4%"
							});
							list.Add(new ItemOp
							{
								IdOp = 10,
								NameOp = "5%"
							});
						}
						else
						{
							bool flag5 = num == 3;
							if (flag5)
							{
								list.Add(new ItemOp
								{
									IdOp = 11,
									NameOp = "1%"
								});
								list.Add(new ItemOp
								{
									IdOp = 12,
									NameOp = "2%"
								});
								list.Add(new ItemOp
								{
									IdOp = 13,
									NameOp = "3%"
								});
								list.Add(new ItemOp
								{
									IdOp = 14,
									NameOp = "4%"
								});
								list.Add(new ItemOp
								{
									IdOp = 15,
									NameOp = "5%"
								});
							}
							else
							{
								bool flag6 = num == 4;
								if (flag6)
								{
									list.Add(new ItemOp
									{
										IdOp = 16,
										NameOp = "1%"
									});
									list.Add(new ItemOp
									{
										IdOp = 17,
										NameOp = "2%"
									});
									list.Add(new ItemOp
									{
										IdOp = 18,
										NameOp = "3%"
									});
									list.Add(new ItemOp
									{
										IdOp = 19,
										NameOp = "4%"
									});
									list.Add(new ItemOp
									{
										IdOp = 20,
										NameOp = "5%"
									});
								}
								else
								{
									bool flag7 = num == 5;
									if (flag7)
									{
										list.Add(new ItemOp
										{
											IdOp = 34,
											NameOp = "1%"
										});
										list.Add(new ItemOp
										{
											IdOp = 35,
											NameOp = "2%"
										});
										list.Add(new ItemOp
										{
											IdOp = 36,
											NameOp = "3%"
										});
									}
									else
									{
										bool flag8 = num == 6;
										if (flag8)
										{
											list.Add(new ItemOp
											{
												IdOp = 23,
												NameOp = "1%"
											});
											list.Add(new ItemOp
											{
												IdOp = 24,
												NameOp = "2%"
											});
											list.Add(new ItemOp
											{
												IdOp = 25,
												NameOp = "3%"
											});
											list.Add(new ItemOp
											{
												IdOp = 26,
												NameOp = "4%"
											});
											list.Add(new ItemOp
											{
												IdOp = 27,
												NameOp = "5%"
											});
										}
										else
										{
											bool flag9 = num == 7;
											if (flag9)
											{
												list.Add(new ItemOp
												{
													IdOp = 28,
													NameOp = "1%"
												});
												list.Add(new ItemOp
												{
													IdOp = 29,
													NameOp = "2%"
												});
												list.Add(new ItemOp
												{
													IdOp = 30,
													NameOp = "3%"
												});
											}
											else
											{
												bool flag10 = num == 8;
												if (flag10)
												{
													list.Add(new ItemOp
													{
														IdOp = 31,
														NameOp = "1%"
													});
													list.Add(new ItemOp
													{
														IdOp = 32,
														NameOp = "2%"
													});
													list.Add(new ItemOp
													{
														IdOp = 33,
														NameOp = "3%"
													});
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
			else
			{
				bool flag11 = this.cbType.SelectedIndex == 2;
				if (flag11)
				{
					bool flag12 = num == 0;
					if (flag12)
					{
						list.Add(new ItemOp
						{
							IdOp = 21,
							NameOp = "+1"
						});
						list.Add(new ItemOp
						{
							IdOp = 22,
							NameOp = "+2"
						});
					}
					else
					{
						bool flag13 = num == 1;
						if (flag13)
						{
							list.Add(new ItemOp
							{
								IdOp = 1,
								NameOp = "1%"
							});
							list.Add(new ItemOp
							{
								IdOp = 2,
								NameOp = "2%"
							});
							list.Add(new ItemOp
							{
								IdOp = 3,
								NameOp = "3%"
							});
							list.Add(new ItemOp
							{
								IdOp = 4,
								NameOp = "4%"
							});
							list.Add(new ItemOp
							{
								IdOp = 5,
								NameOp = "5%"
							});
						}
						else
						{
							bool flag14 = num == 2;
							if (flag14)
							{
								list.Add(new ItemOp
								{
									IdOp = 6,
									NameOp = "1%"
								});
								list.Add(new ItemOp
								{
									IdOp = 7,
									NameOp = "2%"
								});
								list.Add(new ItemOp
								{
									IdOp = 8,
									NameOp = "3%"
								});
								list.Add(new ItemOp
								{
									IdOp = 9,
									NameOp = "4%"
								});
								list.Add(new ItemOp
								{
									IdOp = 10,
									NameOp = "5%"
								});
							}
							else
							{
								bool flag15 = num == 3;
								if (flag15)
								{
									list.Add(new ItemOp
									{
										IdOp = 11,
										NameOp = "1%"
									});
									list.Add(new ItemOp
									{
										IdOp = 12,
										NameOp = "2%"
									});
									list.Add(new ItemOp
									{
										IdOp = 13,
										NameOp = "3%"
									});
									list.Add(new ItemOp
									{
										IdOp = 14,
										NameOp = "4%"
									});
									list.Add(new ItemOp
									{
										IdOp = 15,
										NameOp = "5%"
									});
								}
								else
								{
									bool flag16 = num == 4;
									if (flag16)
									{
										list.Add(new ItemOp
										{
											IdOp = 16,
											NameOp = "1%"
										});
										list.Add(new ItemOp
										{
											IdOp = 17,
											NameOp = "2%"
										});
										list.Add(new ItemOp
										{
											IdOp = 18,
											NameOp = "3%"
										});
										list.Add(new ItemOp
										{
											IdOp = 19,
											NameOp = "4%"
										});
										list.Add(new ItemOp
										{
											IdOp = 20,
											NameOp = "5%"
										});
									}
									else
									{
										bool flag17 = num == 5;
										if (flag17)
										{
											list.Add(new ItemOp
											{
												IdOp = 47,
												NameOp = "1%"
											});
											list.Add(new ItemOp
											{
												IdOp = 48,
												NameOp = "2%"
											});
											list.Add(new ItemOp
											{
												IdOp = 49,
												NameOp = "3%"
											});
											list.Add(new ItemOp
											{
												IdOp = 50,
												NameOp = "4%"
											});
											list.Add(new ItemOp
											{
												IdOp = 51,
												NameOp = "5%"
											});
										}
										else
										{
											bool flag18 = num == 6;
											if (flag18)
											{
												list.Add(new ItemOp
												{
													IdOp = 37,
													NameOp = "1%"
												});
												list.Add(new ItemOp
												{
													IdOp = 38,
													NameOp = "2%"
												});
												list.Add(new ItemOp
												{
													IdOp = 39,
													NameOp = "3%"
												});
												list.Add(new ItemOp
												{
													IdOp = 40,
													NameOp = "4%"
												});
												list.Add(new ItemOp
												{
													IdOp = 41,
													NameOp = "5%"
												});
											}
											else
											{
												bool flag19 = num == 7;
												if (flag19)
												{
													list.Add(new ItemOp
													{
														IdOp = 42,
														NameOp = "1%"
													});
													list.Add(new ItemOp
													{
														IdOp = 43,
														NameOp = "2%"
													});
													list.Add(new ItemOp
													{
														IdOp = 44,
														NameOp = "3%"
													});
													list.Add(new ItemOp
													{
														IdOp = 45,
														NameOp = "4%"
													});
													list.Add(new ItemOp
													{
														IdOp = 46,
														NameOp = "5%"
													});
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
			return list;
		}

		// Token: 0x0600058E RID: 1422 RVA: 0x0003D4D8 File Offset: 0x0003B6D8
		private List<ItemOp> CreateListTT()
		{
			return new List<ItemOp>
			{
				new ItemOp
				{
					IdOp = 0,
					NameOp = "No Options"
				},
				new ItemOp
				{
					IdOp = 1,
					NameOp = "Ho\u0309a Công"
				},
				new ItemOp
				{
					IdOp = 2,
					NameOp = "Thu\u0309y Công"
				},
				new ItemOp
				{
					IdOp = 3,
					NameOp = "Phong Công"
				},
				new ItemOp
				{
					IdOp = 4,
					NameOp = "Nô\u0323i Công"
				},
				new ItemOp
				{
					IdOp = 5,
					NameOp = "Ngoa\u0323i Công"
				},
				new ItemOp
				{
					IdOp = 6,
					NameOp = "Đô\u0323c Công"
				}
			};
		}

		// Token: 0x0600058F RID: 1423 RVA: 0x0003D5D0 File Offset: 0x0003B7D0
		private List<ItemOp> CreateTypeTrangSuc()
		{
			return new List<ItemOp>
			{
				new ItemOp
				{
					IdOp = 0,
					NameOp = "NONE"
				},
				new ItemOp
				{
					IdOp = 100000,
					NameOp = "Nhẫn"
				},
				new ItemOp
				{
					IdOp = 200000,
					NameOp = "Dây chuyền"
				},
				new ItemOp
				{
					IdOp = 300000,
					NameOp = "Khuyên"
				}
			};
		}

		// Token: 0x06000590 RID: 1424 RVA: 0x0003D674 File Offset: 0x0003B874
		private bool ValidateText()
		{
			bool flag = this.cbType.SelectedIndex != 1 && this.cbType.SelectedIndex != 3;
			if (flag)
			{
				bool flag2 = string.IsNullOrEmpty(this.tbCuongHoa.Text);
				if (flag2)
				{
					MessageBox.Show("Cường hóa không được để trống");
					return false;
				}
				try
				{
					int.Parse(this.tbCuongHoa.Text);
				}
				catch (Exception)
				{
					MessageBox.Show("Cường hóa Không hợp lệ. Vui lòng thiết lập lại");
					return false;
				}
				bool flag3 = string.IsNullOrEmpty(this.tbThuocTinh.Text);
				if (flag3)
				{
					MessageBox.Show("Thuộc tính không được để trống");
					return false;
				}
				try
				{
					int.Parse(this.tbThuocTinh.Text);
				}
				catch (Exception)
				{
					MessageBox.Show("Thuộc tính Không hợp lệ. Vui lòng thiết lập lại");
					return false;
				}
				bool flag4 = string.IsNullOrEmpty(this.tbOption1.Text);
				if (flag4)
				{
					MessageBox.Show("Option 1 không được để trống");
					return false;
				}
				try
				{
					int.Parse(this.tbOption1.Text);
				}
				catch (Exception)
				{
					MessageBox.Show("Option 1 Không hợp lệ. Vui lòng thiết lập lại");
					return false;
				}
				bool flag5 = string.IsNullOrEmpty(this.tbOption2.Text);
				if (flag5)
				{
					MessageBox.Show("Option 2 không được để trống");
					return false;
				}
				try
				{
					int.Parse(this.tbOption2.Text);
				}
				catch (Exception)
				{
					MessageBox.Show("Option 2 Không hợp lệ. Vui lòng thiết lập lại");
					return false;
				}
				bool flag6 = string.IsNullOrEmpty(this.tbOption3.Text);
				if (flag6)
				{
					MessageBox.Show("Option 3 không được để trống");
					return false;
				}
				try
				{
					int.Parse(this.tbOption3.Text);
				}
				catch (Exception)
				{
					MessageBox.Show("Option 3 Không hợp lệ. Vui lòng thiết lập lại");
					return false;
				}
				bool flag7 = string.IsNullOrEmpty(this.tbOption4.Text);
				if (flag7)
				{
					MessageBox.Show("Option 4 không được để trống");
					return false;
				}
				try
				{
					int.Parse(this.tbOption4.Text);
					goto IL_369;
				}
				catch (Exception)
				{
					MessageBox.Show("Option 4 Không hợp lệ. Vui lòng thiết lập lại");
					return false;
				}
			}
			bool flag8 = this.cbType.SelectedIndex == 5;
			if (flag8)
			{
				bool flag9 = string.IsNullOrEmpty(this.txtSLJew.Text);
				if (flag9)
				{
					MessageBox.Show("Thuộc tính của Ngọc không được để trống");
					return false;
				}
				try
				{
					int.Parse(this.txtSLJew.Text);
					goto IL_369;
				}
				catch (Exception)
				{
					MessageBox.Show("Thuộc tính của Ngọc Không hợp lệ. Vui lòng thiết lập lại");
					return false;
				}
			}
			bool flag10 = this.cbType.SelectedIndex == 7;
			if (flag10)
			{
				bool flag11 = string.IsNullOrEmpty(this.txtTTSoulTrung.Text);
				if (flag11)
				{
					MessageBox.Show("Thuộc tính của Ngọc không được để trống");
					return false;
				}
				try
				{
					int num = int.Parse(this.txtTTSoulTrung.Text);
					this.GetMinMaxValueOfSould(num, this.cboSoulTrung.SelectedIndex);
					goto IL_369;
				}
				catch (Exception)
				{
					MessageBox.Show("Thuộc tính của Ngọc Không hợp lệ. Vui lòng thiết lập lại");
					return false;
				}
			}
			bool flag12 = this.cbType.SelectedIndex == 8;
			if (flag12)
			{
				bool flag13 = string.IsNullOrEmpty(this.txtTSUpgrade.Text);
				if (flag13)
				{
					MessageBox.Show("Cấp độ cường hóa trang sức không được để trống");
					return false;
				}
				try
				{
					int.Parse(this.txtTSUpgrade.Text);
				}
				catch (Exception)
				{
					MessageBox.Show("Cấp độ cường hóa trang sức Không hợp lệ. Vui lòng thiết lập lại");
					return false;
				}
			}
			IL_369:
			bool flag14 = string.IsNullOrEmpty(this.txtSL.Text);
			bool flag15;
			if (flag14)
			{
				MessageBox.Show("Số lượng không được để trống");
				flag15 = false;
			}
			else
			{
				try
				{
					int num2 = int.Parse(this.txtSL.Text);
					bool flag16 = num2 <= 0;
					if (flag16)
					{
						MessageBox.Show("Số lượng Không được nhỏ hơn 1");
						return false;
					}
				}
				catch (Exception)
				{
					MessageBox.Show("Số lượng Không hợp lệ. Vui lòng thiết lập lại");
					return false;
				}
				flag15 = true;
			}
			return flag15;
		}

		// Token: 0x06000591 RID: 1425 RVA: 0x0003DADC File Offset: 0x0003BCDC
		private bool GetMinMaxValueOfSould(int value, int type)
		{
			string[] array = "0,0".Split(new char[] { ';' });
			switch (type)
			{
			case 0:
				array = "1,22".Split(new char[] { ';' });
				break;
			case 1:
				array = "23,51".Split(new char[] { ';' });
				break;
			case 2:
				array = "52,80".Split(new char[] { ';' });
				break;
			case 3:
				array = "81,99".Split(new char[] { ';' });
				break;
			}
			bool flag = value <= int.Parse(array[0]) || value >= int.Parse(array[1]);
			bool flag2;
			if (flag)
			{
				MessageBox.Show(string.Format("Thuộc tính Không hợp lệ [{0} - {1}]. Vui lòng thiết lập lại", array[0], array[1]));
				flag2 = false;
			}
			else
			{
				flag2 = true;
			}
			return flag2;
		}

		// Token: 0x06000592 RID: 1426 RVA: 0x00003D87 File Offset: 0x00001F87
		private void ClearAttribute()
		{
			this.txtSL.Text = "0";
			this.chkSendAll.Checked = false;
		}

		// Token: 0x06000593 RID: 1427 RVA: 0x0003DBC8 File Offset: 0x0003BDC8
		private void SendItems(Players player)
		{
			int num = player.Find_Package_Empty(player);
			bool flag = num >= 0;
			if (flag)
			{
				int num2 = (this.tbIDItem.Enabled ? int.Parse(this.tbIDItem.Text.Trim()) : 0);
				int.Parse(this.tbCuongHoa.Text);
				int.Parse(this.tbThuocTinh.Text);
				int num3 = int.Parse(this.tbOption1.Text);
				int num4 = int.Parse(this.tbOption2.Text);
				int num5 = int.Parse(this.tbOption3.Text);
				int num6 = int.Parse(this.tbOption4.Text);
				int num7 = int.Parse(this.tbTinhNgo.Text);
				int num8 = int.Parse(this.txtSL.Text);
				int num9 = 0;
				int num10 = 0;
				int num11 = 0;
				int num12 = (this.chkKhoa.Checked ? 1 : 0);
				bool flag2 = this.cbOption1.SelectedIndex < 1;
				int num13;
				if (flag2)
				{
					num13 = 0;
				}
				else
				{
					num13 = int.Parse(this.cbOption1.SelectedValue.ToString() + num3.ToString("D3"));
				}
				bool flag3 = this.cbOption2.SelectedIndex < 1;
				int num14;
				if (flag3)
				{
					num14 = 0;
				}
				else
				{
					num14 = int.Parse(this.cbOption2.SelectedValue.ToString() + num4.ToString("D3"));
				}
				bool flag4 = this.cbOption3.SelectedIndex < 1;
				int num15;
				if (flag4)
				{
					num15 = 0;
				}
				else
				{
					num15 = int.Parse(this.cbOption3.SelectedValue.ToString() + num5.ToString("D3"));
				}
				bool flag5 = this.cbOption4.SelectedIndex < 1;
				int num16;
				if (flag5)
				{
					num16 = 0;
				}
				else
				{
					num16 = int.Parse(this.cbOption4.SelectedValue.ToString() + num6.ToString("D3"));
				}
				bool flag6 = this.cbThuocTinh.SelectedIndex < 1;
				int num17;
				if (flag6)
				{
					num17 = 0;
				}
				else
				{
					num17 = int.Parse(this.cbThuocTinh.SelectedValue.ToString());
				}
				string text = "0";
				bool flag7 = num17 > 0;
				if (flag7)
				{
					text = string.Concat(new object[]
					{
						"100000",
						num17,
						int.Parse(this.tbThuocTinh.Text) - 1,
						"00"
					});
				}
				string text2 = int.Parse(this.tbCuongHoa.Text).ToString("D2");
				switch (this.cbType.SelectedIndex)
				{
				case 0:
					num11 = 0;
					num13 = 0;
					num14 = 0;
					num15 = 0;
					num16 = 0;
					break;
				case 1:
				{
					num11 = int.Parse("100000" + text2);
					num10 = int.Parse(this.cbOpTrungCap.SelectedValue.ToString());
					bool flag8 = num7 >= 10;
					if (flag8)
					{
						num9 = 10;
					}
					else
					{
						num9 = num7;
					}
					break;
				}
				case 2:
				{
					num11 = int.Parse("200000" + text2);
					num10 = int.Parse(this.cbOpTrungCap.SelectedValue.ToString());
					bool flag9 = num7 >= 10;
					if (flag9)
					{
						num9 = 10;
					}
					else
					{
						num9 = num7;
					}
					break;
				}
				case 3:
					num11 = 1;
					break;
				case 9:
					num11 = int.Parse("400000" + text2);
					break;
				case 10:
					num11 = int.Parse("1900000" + text2);
					num13 = int.Parse(this.cbTHPet.SelectedValue.ToString());
					break;
				}
				bool flag10 = frmCreateItem.vplayer != null;
				if (flag10)
				{
					int num18 = ((int.Parse(this.txtHSD.Text) > 0) ? int.Parse(this.txtHSD.Text) : (-1));
					bool flag11 = this.cbType.SelectedIndex == 0;
					if (flag11)
					{
						bool flag12 = num8 > 1;
						if (flag12)
						{
							for (int i = 0; i < num8; i++)
							{
								player.AddItemOptions(num2, num, 1, num11, num13, num14, num15, num16, 0, 0, 0, num12, num18, 0);
								num = player.Find_Package_Empty(player);
								bool flag13 = num < 0;
								if (flag13)
								{
									player.GameMessage("Khong con cho trong!", 10, "");
									break;
								}
							}
						}
						else
						{
							bool flag14 = num8 == 1;
							if (flag14)
							{
								player.AddItemOptions(num2, num, 1, num11, num13, num14, num15, num16, 0, 0, 0, num12, num18, 0);
							}
						}
						string text3 = DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss") + "Tool Create Item: ";
						text3 = text3 + " " + string.Format("Send User {0}, Itemid {1}, So luong {2}", player.UserName, num2, num8);
						logo.gmtools(text3, player.GMMode);
					}
					else
					{
						bool flag15 = this.cbType.SelectedIndex == 3;
						if (flag15)
						{
							ItmeClass itmeID = ItmeClass.GetItmeID(num2);
							bool flag16 = itmeID != null;
							if (flag16)
							{
								int fld_WEIGHT = itmeID.FLD_WEIGHT;
								int fld_MAGIC = itmeID.FLD_MAGIC1;
								int fld_MAGIC2 = itmeID.FLD_MAGIC2;
								int fld_MAGIC3 = itmeID.FLD_MAGIC3;
								int fld_MAGIC4 = itmeID.FLD_MAGIC4;
								bool flag17 = num8 > 1 && itmeID.FLD_SIDE != 1;
								if (flag17)
								{
									for (int j = 0; j < num8; j++)
									{
										player.AddItemOptions(num2, num, 1, itmeID.FLD_MAGIC0, fld_MAGIC, fld_MAGIC2, fld_MAGIC3, fld_MAGIC4, 0, 0, 0, num12, num18, 0);
										num = player.Find_Package_Empty(player);
										bool flag18 = num < 0;
										if (flag18)
										{
											player.GameMessage("Khong con cho trong!", 10, "");
											break;
										}
									}
								}
								else
								{
									player.AddItemOptions(num2, num, num8, itmeID.FLD_MAGIC0, fld_MAGIC, fld_MAGIC2, fld_MAGIC3, fld_MAGIC4, 0, 0, 0, num12, num18, 0);
								}
								string text4 = DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss") + "Tool Create Item: ";
								text4 = text4 + " " + string.Format("Send User {0}, Itemid {1}, So luong {2}", player.UserName, num2, num8);
								logo.gmtools(text4, player.GMMode);
							}
						}
						else
						{
							bool flag19 = this.cbType.SelectedIndex == 4;
							if (flag19)
							{
								ItmeClass itmeID2 = ItmeClass.GetItmeID(num2);
								bool flag20 = itmeID2 != null;
								if (flag20)
								{
									int num19 = 0;
									int num20 = 1110000000;
									bool flag21 = int.TryParse(this.txtSLMau.Text, out num19);
									if (flag21)
									{
										num20 += num19;
									}
									bool flag22 = num8 > 1 && itmeID2.FLD_SIDE != 1;
									if (flag22)
									{
										for (int k = 0; k < num8; k++)
										{
											player.AddItemOptions(num2, num, 1, itmeID2.FLD_MAGIC0, num20, 0, 0, 0, 0, 0, 0, num12, num18, 0);
											num = player.Find_Package_Empty(player);
											bool flag23 = num < 0;
											if (flag23)
											{
												player.GameMessage("Khong con cho trong!", 10, "");
												break;
											}
										}
									}
									else
									{
										player.AddItemOptions(num2, num, num8, itmeID2.FLD_MAGIC0, num20, 0, 0, 0, 0, 0, 0, num12, num18, 0);
									}
									string text5 = DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss") + "Tool Create Item: ";
									text5 = text5 + " " + string.Format("Send User {0}, Itemid {1}, So luong {2}", player.UserName, num2, num8);
									logo.gmtools(text5, player.GMMode);
								}
							}
							else
							{
								bool flag24 = this.cbType.SelectedIndex == 5;
								if (flag24)
								{
									ItmeClass itmeID3 = ItmeClass.GetItmeID(num2);
									bool flag25 = itmeID3 != null;
									if (flag25)
									{
										int num21 = 0;
										int num22 = int.Parse(this.cboJewelry.SelectedValue.ToString());
										bool flag26 = int.TryParse(this.txtSLJew.Text, out num21);
										if (flag26)
										{
											num22 += num21;
											bool flag27 = num8 > 1 && itmeID3.FLD_SIDE != 1;
											if (flag27)
											{
												for (int l = 0; l < num8; l++)
												{
													player.AddItemOptions(num2, num, 1, num22, 0, 0, 0, 0, 0, 0, 0, num12, num18, 0);
													num = player.Find_Package_Empty(player);
													bool flag28 = num < 0;
													if (flag28)
													{
														player.GameMessage("Khong con cho trong!", 10, "");
														break;
													}
												}
											}
											else
											{
												player.AddItemOptions(num2, num, num8, num22, 0, 0, 0, 0, 0, 0, 0, num12, num18, 0);
											}
											string text6 = DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss") + "Tool Create Item: ";
											text6 = text6 + " " + string.Format("Send User {0}, Itemid {1}, So luong {2}", player.UserName, num2, num8);
											logo.gmtools(text6, player.GMMode);
										}
									}
								}
								else
								{
									bool flag29 = this.cbType.SelectedIndex == 11;
									if (flag29)
									{
										ItmeClass itmeID4 = ItmeClass.GetItmeID(num2);
										bool flag30 = itmeID4 != null;
										if (flag30)
										{
											int num23 = int.Parse(this.cboJewelry.SelectedValue.ToString());
											bool flag31 = num8 > 1 && itmeID4.FLD_SIDE != 1;
											if (flag31)
											{
												for (int m = 0; m < num8; m++)
												{
													player.AddItemOptions(num2, num, 1, num23, 0, 0, 0, 0, 0, 0, 0, num12, num18, 0);
													num = player.Find_Package_Empty(player);
													bool flag32 = num < 0;
													if (flag32)
													{
														player.GameMessage("Khong con cho trong!", 10, "");
														break;
													}
												}
											}
											else
											{
												player.AddItemOptions(num2, num, num8, num23, 0, 0, 0, 0, 0, 0, 0, num12, num18, 0);
											}
											string text7 = DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss") + "Tool Create Item: ";
											text7 = text7 + " " + string.Format("Send User {0}, Itemid {1}, So luong {2}", player.UserName, num2, num8);
											logo.gmtools(text7, player.GMMode);
										}
									}
									else
									{
										bool flag33 = this.cbType.SelectedIndex == 6;
										if (flag33)
										{
											int num24 = 0;
											int num25 = int.Parse(this.txtIDVCNHT.Text);
											bool flag34 = int.TryParse(this.txtSoKC.Text, out num24);
											if (flag34)
											{
												num25 += num24;
												for (int n = 0; n < num8; n++)
												{
													player.AddItemOptions(num2, num, 1, num25, 0, 0, 0, 0, 0, 0, 0, num12, num18, 0);
													num = player.Find_Package_Empty(player);
													bool flag35 = num < 0;
													if (flag35)
													{
														player.GameMessage("Khong con cho trong!", 10, "");
														break;
													}
												}
												string text8 = DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss") + "Tool Create Item: ";
												text8 = text8 + " " + string.Format("Send User {0}, Itemid {1}, So luong {2}", player.UserName, num2, num8);
												logo.gmtools(text8, player.GMMode);
											}
										}
										else
										{
											bool flag36 = this.cbType.SelectedIndex == 7;
											if (flag36)
											{
												int num26 = int.Parse(this.txtTTSoulTrung.Text);
												for (int num27 = 0; num27 < num8; num27++)
												{
													player.AddItemOptions(int.Parse(this.cboSoulTrung.SelectedValue.ToString()), num, 1, num26, 0, 0, 0, 0, 0, 0, 0, num12, num18, 0);
													num = player.Find_Package_Empty(player);
													bool flag37 = num < 0;
													if (flag37)
													{
														player.GameMessage("Khong con cho trong!", 10, "");
														break;
													}
												}
												string text9 = DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss") + "Tool Create Item: ";
												text9 = text9 + " " + string.Format("Send User {0}, Itemid {1}, So luong {2}", player.UserName, num2, num8);
												logo.gmtools(text9, player.GMMode);
											}
											else
											{
												bool flag38 = this.cbType.SelectedIndex == 8;
												if (flag38)
												{
													string text10 = this.cbxCHTrangSuc.SelectedValue.ToString() + int.Parse(this.txtTSUpgrade.Text).ToString("D2");
													ItmeClass itmeID5 = ItmeClass.GetItmeID(num2);
													bool flag39 = itmeID5 != null;
													if (flag39)
													{
														int fld_WEIGHT2 = itmeID5.FLD_WEIGHT;
														int fld_MAGIC5 = itmeID5.FLD_MAGIC1;
														int fld_MAGIC6 = itmeID5.FLD_MAGIC2;
														int fld_MAGIC7 = itmeID5.FLD_MAGIC3;
														int fld_MAGIC8 = itmeID5.FLD_MAGIC4;
														bool flag40 = num8 > 1 && itmeID5.FLD_SIDE != 1;
														if (flag40)
														{
															for (int num28 = 0; num28 < num8; num28++)
															{
																player.AddItemOptions(num2, num, 1, int.Parse(text10), fld_MAGIC5, fld_MAGIC6, fld_MAGIC7, fld_MAGIC8, 0, 0, 0, num12, num18, 0);
																num = player.Find_Package_Empty(player);
																bool flag41 = num < 0;
																if (flag41)
																{
																	player.GameMessage("Khong con cho trong!", 10, "");
																	break;
																}
															}
														}
														else
														{
															player.AddItemOptions(num2, num, num8, int.Parse(text10), fld_MAGIC5, fld_MAGIC6, fld_MAGIC7, fld_MAGIC8, 0, 0, 0, num12, num18, 0);
														}
														string text11 = DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss") + "Tool Create Item: ";
														text11 = text11 + " " + string.Format("Send User {0}, Itemid {1}, So luong {2}", player.UserName, num2, num8);
														logo.gmtools(text11, player.GMMode);
													}
												}
												else
												{
													bool flag42 = this.cbType.SelectedIndex == 1 || this.cbType.SelectedIndex == 2;
													if (flag42)
													{
														num11 += int.Parse(text);
													}
													bool flag43 = text2.Equals("00");
													if (flag43)
													{
														num11 = 0;
													}
													bool flag44 = num8 > 1;
													if (flag44)
													{
														for (int num29 = 0; num29 < num8; num29++)
														{
															player.AddItemOptions(num2, num, 1, num11, num13, num14, num15, num16, num9, num10, 0, num12, num18, 0);
															num = player.Find_Package_Empty(player);
															bool flag45 = num < 0;
															if (flag45)
															{
																player.GameMessage("Khong con cho trong!", 10, "");
																break;
															}
														}
													}
													else
													{
														bool flag46 = num8 == 1;
														if (flag46)
														{
															player.AddItemOptions(num2, num, 1, num11, num13, num14, num15, num16, num9, num10, 0, num12, num18, 0);
														}
													}
													string text12 = DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss") + "Tool Create Item: ";
													text12 = text12 + " " + string.Format("Send User {0}, Itemid {1}, So luong {2}, cuong hoa {3}, option 1 {4},\r\n                        option 2 {5}, option3 {6}, option4 {7}, Lock {8}, han {8}", new object[] { player.UserName, num2, num8, num11, num13, num14, num15, num16, num12, num18 });
													logo.gmtools(text12, player.GMMode);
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

		// Token: 0x06000594 RID: 1428 RVA: 0x00002F6D File Offset: 0x0000116D
		private void textBox1_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06000595 RID: 1429 RVA: 0x0003EB74 File Offset: 0x0003CD74
		private void btnVipSetting_Click(object sender, EventArgs e)
		{
			bool flag = this.ValidateBoiCanh();
			if (flag)
			{
			}
		}

		// Token: 0x06000596 RID: 1430 RVA: 0x0000C808 File Offset: 0x0000AA08
		private bool ValidateBoiCanh()
		{
			return true;
		}

		// Token: 0x06000597 RID: 1431 RVA: 0x0003EB90 File Offset: 0x0003CD90
		private bool CheckNumber(string text)
		{
			bool flag = string.IsNullOrEmpty(text.Trim());
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				try
				{
					bool flag3 = int.Parse(text.Trim()) >= 0;
					if (flag3)
					{
						return true;
					}
				}
				catch (Exception)
				{
					return false;
				}
				flag2 = false;
			}
			return flag2;
		}

		// Token: 0x06000598 RID: 1432 RVA: 0x00002F6D File Offset: 0x0000116D
		public void ZodiacSetVipName(Players p_Player, int type, int value, byte[] color1, byte[] color2)
		{
		}

		// Token: 0x06000599 RID: 1433 RVA: 0x0003EBF0 File Offset: 0x0003CDF0
		private void tbIDItem_TextChanged_1(object sender, EventArgs e)
		{
			bool flag = this.tbIDItem.Text.Trim().Length > 0;
			if (flag)
			{
				try
				{
					bool flag2 = World.Tool_AddItem_Images_Path.Length > 0;
					if (flag2)
					{
						this.ptbItem.Image = Image.FromFile(World.Tool_AddItem_Images_Path + this.tbIDItem.Text.Trim() + ".jpg");
					}
					else
					{
						this.ptbItem.Image = Image.FromFile(Application.StartupPath + "\\items\\" + this.tbIDItem.Text.Trim() + ".jpg");
					}
				}
				catch (Exception)
				{
				}
			}
		}

		// Token: 0x0600059A RID: 1434 RVA: 0x0003ECB4 File Offset: 0x0003CEB4
		private void cbType_SelectedIndexChanged_1(object sender, EventArgs e)
		{
			switch (this.cbType.SelectedIndex)
			{
			case 1:
				this.grpNgoc.Enabled = false;
				this.grbTTCH.Enabled = true;
				this.grbMauSt.Enabled = false;
				this.grbNHT.Enabled = false;
				this.gtbSoulTrung.Enabled = false;
				this.tbIDItem.Enabled = true;
				this.grbCHTrangSuc.Enabled = false;
				this.groupTHPet.Enabled = false;
				this.cbThuocTinh.Enabled = true;
				this.tbThuocTinh.Enabled = true;
				this.cbOption1.Enabled = true;
				this.tbOption1.Enabled = true;
				this.cbOption2.Enabled = true;
				this.tbOption2.Enabled = true;
				this.cbOption3.Enabled = true;
				this.tbOption3.Enabled = true;
				this.cbOption4.Enabled = true;
				this.tbOption4.Enabled = true;
				this.tboxTinhNgo.Enabled = true;
				this.tbTinhNgo.Enabled = true;
				this.cbTrungCap.Enabled = true;
				this.cbOpTrungCap.Enabled = true;
				this.cbTrungCap.DataSource = this.CreateTrungCap(1);
				this.cbTrungCap.DisplayMember = "NameOp";
				this.cbTrungCap.ValueMember = "IdOp";
				this.cbTrungCap.SelectedIndex = 0;
				return;
			case 2:
				this.grpNgoc.Enabled = false;
				this.grbTTCH.Enabled = true;
				this.grbMauSt.Enabled = false;
				this.grbNHT.Enabled = false;
				this.gtbSoulTrung.Enabled = false;
				this.tbIDItem.Enabled = true;
				this.grbCHTrangSuc.Enabled = false;
				this.groupTHPet.Enabled = false;
				this.cbThuocTinh.Enabled = true;
				this.tbThuocTinh.Enabled = true;
				this.cbOption1.Enabled = true;
				this.tbOption1.Enabled = true;
				this.cbOption2.Enabled = true;
				this.tbOption2.Enabled = true;
				this.cbOption3.Enabled = true;
				this.tbOption3.Enabled = true;
				this.cbOption4.Enabled = true;
				this.tbOption4.Enabled = true;
				this.tboxTinhNgo.Enabled = true;
				this.tbTinhNgo.Enabled = true;
				this.cbTrungCap.Enabled = true;
				this.cbOpTrungCap.Enabled = true;
				this.cbTrungCap.DataSource = this.CreateTrungCap(2);
				this.cbTrungCap.DisplayMember = "NameOp";
				this.cbTrungCap.ValueMember = "IdOp";
				this.cbTrungCap.SelectedIndex = 0;
				return;
			case 4:
				this.grbTTCH.Enabled = false;
				this.grpNgoc.Enabled = false;
				this.grbMauSt.Enabled = true;
				this.grbNHT.Enabled = false;
				this.gtbSoulTrung.Enabled = false;
				this.tbIDItem.Enabled = true;
				this.grbCHTrangSuc.Enabled = false;
				this.groupTHPet.Enabled = false;
				return;
			case 5:
				this.grpNgoc.Enabled = true;
				this.grbTTCH.Enabled = false;
				this.grbMauSt.Enabled = false;
				this.grbNHT.Enabled = false;
				this.gtbSoulTrung.Enabled = false;
				this.tbIDItem.Enabled = true;
				this.grbCHTrangSuc.Enabled = false;
				this.groupTHPet.Enabled = false;
				this.txtSLJew.Enabled = true;
				this.cboJewelry.DataSource = this.CreateListJewelry();
				this.cboJewelry.DisplayMember = "NameOp";
				this.cboJewelry.ValueMember = "IdOp";
				this.cboJewelry.SelectedIndex = 0;
				return;
			case 6:
				this.grpNgoc.Enabled = true;
				this.grbTTCH.Enabled = false;
				this.grbMauSt.Enabled = false;
				this.grbNHT.Enabled = true;
				this.gtbSoulTrung.Enabled = false;
				this.tbIDItem.Enabled = true;
				this.grbCHTrangSuc.Enabled = false;
				this.groupTHPet.Enabled = false;
				return;
			case 7:
				this.grpNgoc.Enabled = false;
				this.grbTTCH.Enabled = false;
				this.grbMauSt.Enabled = false;
				this.grbNHT.Enabled = false;
				this.gtbSoulTrung.Enabled = true;
				this.tbIDItem.Enabled = false;
				this.grbCHTrangSuc.Enabled = false;
				this.groupTHPet.Enabled = false;
				return;
			case 8:
				this.grpNgoc.Enabled = false;
				this.grbTTCH.Enabled = false;
				this.grbMauSt.Enabled = false;
				this.grbNHT.Enabled = false;
				this.gtbSoulTrung.Enabled = false;
				this.tbIDItem.Enabled = false;
				this.grbCHTrangSuc.Enabled = true;
				this.groupTHPet.Enabled = false;
				return;
			case 9:
				this.grpNgoc.Enabled = false;
				this.grbTTCH.Enabled = true;
				this.cbThuocTinh.Enabled = false;
				this.tbThuocTinh.Enabled = false;
				this.cbOption1.Enabled = true;
				this.tbOption1.Enabled = true;
				this.cbOption2.Enabled = true;
				this.tbOption2.Enabled = true;
				this.cbOption3.Enabled = true;
				this.tbOption3.Enabled = true;
				this.cbOption4.Enabled = true;
				this.tbOption4.Enabled = true;
				this.tboxTinhNgo.Enabled = false;
				this.tbTinhNgo.Enabled = false;
				this.cbTrungCap.Enabled = false;
				this.cbOpTrungCap.Enabled = false;
				this.grbMauSt.Enabled = false;
				this.grbNHT.Enabled = false;
				this.gtbSoulTrung.Enabled = false;
				this.tbIDItem.Enabled = true;
				this.grbCHTrangSuc.Enabled = false;
				this.groupTHPet.Enabled = false;
				return;
			case 10:
				this.grpNgoc.Enabled = false;
				this.grbTTCH.Enabled = true;
				this.cbThuocTinh.Enabled = false;
				this.tbThuocTinh.Enabled = false;
				this.cbOption1.Enabled = false;
				this.tbOption1.Enabled = false;
				this.cbOption2.Enabled = false;
				this.tbOption2.Enabled = false;
				this.cbOption3.Enabled = false;
				this.tbOption3.Enabled = false;
				this.cbOption4.Enabled = false;
				this.tbOption4.Enabled = false;
				this.tboxTinhNgo.Enabled = false;
				this.tbTinhNgo.Enabled = false;
				this.cbTrungCap.Enabled = false;
				this.cbOpTrungCap.Enabled = false;
				this.grbMauSt.Enabled = false;
				this.grbNHT.Enabled = false;
				this.gtbSoulTrung.Enabled = false;
				this.tbIDItem.Enabled = true;
				this.grbCHTrangSuc.Enabled = false;
				this.groupTHPet.Enabled = true;
				return;
			case 11:
				this.grpNgoc.Enabled = true;
				this.grbTTCH.Enabled = false;
				this.grbMauSt.Enabled = false;
				this.grbNHT.Enabled = false;
				this.gtbSoulTrung.Enabled = false;
				this.tbIDItem.Enabled = true;
				this.grbCHTrangSuc.Enabled = false;
				this.groupTHPet.Enabled = false;
				this.txtSLJew.Enabled = false;
				this.cboJewelry.DataSource = this.CreateListJewelry();
				this.cboJewelry.DisplayMember = "NameOp";
				this.cboJewelry.ValueMember = "IdOp";
				this.cboJewelry.SelectedIndex = 0;
				return;
			}
			this.grbTTCH.Enabled = false;
			this.grbMauSt.Enabled = false;
			this.grpNgoc.Enabled = false;
			this.grbNHT.Enabled = false;
			this.gtbSoulTrung.Enabled = false;
			this.tbIDItem.Enabled = true;
			this.grbCHTrangSuc.Enabled = false;
			this.groupTHPet.Enabled = false;
		}

		// Token: 0x0600059B RID: 1435 RVA: 0x0003F5A8 File Offset: 0x0003D7A8
		private void cbTrungCap_SelectedIndexChanged(object sender, EventArgs e)
		{
			switch (this.cbTrungCap.SelectedIndex)
			{
			case 0:
				this.cbOpTrungCap.DataSource = this.CreateOpTrungCap(0);
				this.cbOpTrungCap.DisplayMember = "NameOp";
				this.cbOpTrungCap.ValueMember = "IdOp";
				this.cbOpTrungCap.SelectedIndex = 0;
				break;
			case 1:
				this.cbOpTrungCap.DataSource = this.CreateOpTrungCap(1);
				this.cbOpTrungCap.DisplayMember = "NameOp";
				this.cbOpTrungCap.ValueMember = "IdOp";
				this.cbOpTrungCap.SelectedIndex = 0;
				break;
			case 2:
				this.cbOpTrungCap.DataSource = this.CreateOpTrungCap(2);
				this.cbOpTrungCap.DisplayMember = "NameOp";
				this.cbOpTrungCap.ValueMember = "IdOp";
				this.cbOpTrungCap.SelectedIndex = 0;
				break;
			case 3:
				this.cbOpTrungCap.DataSource = this.CreateOpTrungCap(3);
				this.cbOpTrungCap.DisplayMember = "NameOp";
				this.cbOpTrungCap.ValueMember = "IdOp";
				this.cbOpTrungCap.SelectedIndex = 0;
				break;
			case 4:
				this.cbOpTrungCap.DataSource = this.CreateOpTrungCap(4);
				this.cbOpTrungCap.DisplayMember = "NameOp";
				this.cbOpTrungCap.ValueMember = "IdOp";
				this.cbOpTrungCap.SelectedIndex = 0;
				break;
			case 5:
				this.cbOpTrungCap.DataSource = this.CreateOpTrungCap(5);
				this.cbOpTrungCap.DisplayMember = "NameOp";
				this.cbOpTrungCap.ValueMember = "IdOp";
				this.cbOpTrungCap.SelectedIndex = 0;
				break;
			case 6:
				this.cbOpTrungCap.DataSource = this.CreateOpTrungCap(6);
				this.cbOpTrungCap.DisplayMember = "NameOp";
				this.cbOpTrungCap.ValueMember = "IdOp";
				this.cbOpTrungCap.SelectedIndex = 0;
				break;
			case 7:
				this.cbOpTrungCap.DataSource = this.CreateOpTrungCap(7);
				this.cbOpTrungCap.DisplayMember = "NameOp";
				this.cbOpTrungCap.ValueMember = "IdOp";
				this.cbOpTrungCap.SelectedIndex = 0;
				break;
			case 8:
				this.cbOpTrungCap.DataSource = this.CreateOpTrungCap(8);
				this.cbOpTrungCap.DisplayMember = "NameOp";
				this.cbOpTrungCap.ValueMember = "IdOp";
				this.cbOpTrungCap.SelectedIndex = 0;
				break;
			case 9:
				this.cbOpTrungCap.DataSource = this.CreateOpTrungCap(9);
				this.cbOpTrungCap.DisplayMember = "NameOp";
				this.cbOpTrungCap.ValueMember = "IdOp";
				this.cbOpTrungCap.SelectedIndex = 0;
				break;
			case 10:
				this.cbOpTrungCap.DataSource = this.CreateOpTrungCap(10);
				this.cbOpTrungCap.DisplayMember = "NameOp";
				this.cbOpTrungCap.ValueMember = "IdOp";
				this.cbOpTrungCap.SelectedIndex = 0;
				break;
			case 11:
				this.cbOpTrungCap.DataSource = this.CreateOpTrungCap(11);
				this.cbOpTrungCap.DisplayMember = "NameOp";
				this.cbOpTrungCap.ValueMember = "IdOp";
				this.cbOpTrungCap.SelectedIndex = 0;
				break;
			}
		}

		// Token: 0x0600059C RID: 1436 RVA: 0x0003F950 File Offset: 0x0003DB50
		private void lblShowKC_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
		{
			frmShowKC frmShowKC = new frmShowKC();
			frmShowKC.Show();
		}

		// Token: 0x0600059D RID: 1437 RVA: 0x0003F96C File Offset: 0x0003DB6C
		private void linkLabel1_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
		{
			string text = "========Thuộc tính Trung cấp kỳ ngọc thạch=============";
			text = text + Environment.NewLine + "27    Phục cừu    5%  Vũ khí";
			text = text + Environment.NewLine + "30    Hấp hồn    3%  Vũ khí";
			text = text + Environment.NewLine + "33    Kỳ duyên    3%  Vũ khí";
			text = text + Environment.NewLine + "36    Phẫn nộ    3%  Vũ khí";
			text = text + Environment.NewLine + "41    Di tinh    5%  Áo giáp";
			text = text + Environment.NewLine + "46    Hộ thể    5%  Áo giáp";
			text = text + Environment.NewLine + "51    Hỗn Nguyên    5%  Áo giáp";
			text = text + Environment.NewLine + "==========Thuộc tính Hạ cấp kỳ ngọc thạch=========";
			text = text + Environment.NewLine + "5     Tâm      5%";
			text = text + Environment.NewLine + "10     Khí      5%";
			text = text + Environment.NewLine + "15     Thể      5%";
			text = text + Environment.NewLine + "20     Hồn      1%";
			text = text + Environment.NewLine + "21     Tỉnh ngộ cấp      +1";
			text = text + Environment.NewLine + "22     Tỉnh ngộ cấp      +2";
			MessageBox.Show(text);
		}

		// Token: 0x0600059E RID: 1438 RVA: 0x00003DA8 File Offset: 0x00001FA8
		private void chkSendAll_CheckedChanged_1(object sender, EventArgs e)
		{
			this.grbOnline.Enabled = this.chkSendAll.Checked;
			this.rdbAll.Checked = true;
		}

		// Token: 0x0600059F RID: 1439 RVA: 0x0003FA78 File Offset: 0x0003DC78
		private void btAdd_Click_1(object sender, EventArgs e)
		{
			bool flag = this.ValidateText();
			if (flag)
			{
				try
				{
					bool @checked = this.chkSendAll.Checked;
					if (@checked)
					{
						bool checked2 = this.rdbAll.Checked;
						if (checked2)
						{
							bool flag2 = MessageBox.Show("Bạn có muốn tặng quà cho TOÀN BỘ NGƯỜI CHƠI HAY KHÔNG?", "THÔNG BÁO", MessageBoxButtons.YesNo, MessageBoxIcon.Hand) == DialogResult.Yes;
							if (flag2)
							{
								foreach (Players players in World.allConnectedChars.Values)
								{
									this.SendItems(players);
									players.GameMessage("Baòn ðaÞ nhâòn ðýõòc phâÌn quaÌ biì âÒn týÌ GM. HaÞy kiêÒm tra tuìi ðôÌ!", 10, "");
								}
								MessageBox.Show("Gửi quà cho Tất cả người chơi đang online thành công!");
							}
						}
						else
						{
							bool checked3 = this.rdbAllChinh.Checked;
							if (checked3)
							{
								bool flag3 = MessageBox.Show("Bạn có muốn tặng quà cho TOÀN BỘ CHÍNH PHÁI KHÔNG?", "THÔNG BÁO", MessageBoxButtons.YesNo, MessageBoxIcon.Hand) == DialogResult.Yes;
								if (flag3)
								{
									foreach (Players players2 in World.allConnectedChars.Values)
									{
										bool flag4 = players2.Player_Zx == 1;
										if (flag4)
										{
											this.SendItems(players2);
											players2.GameMessage("Baòn ðaÞ nhâòn ðýõòc phâÌn quaÌ biì âÒn týÌ GM. HaÞy kiêÒm tra tuìi ðôÌ!", 10, "");
										}
									}
									MessageBox.Show("Gửi quà cho Tất cả người chơi chính phái đang online thành công!");
								}
							}
							else
							{
								bool flag5 = this.rdbAllTa.Checked && MessageBox.Show("Bạn có muốn tặng quà cho TOÀN BỘ TÀ PHÁI KHÔNG?", "THÔNG BÁO", MessageBoxButtons.YesNo, MessageBoxIcon.Hand) == DialogResult.Yes;
								if (flag5)
								{
									foreach (Players players3 in World.allConnectedChars.Values)
									{
										bool flag6 = players3.Player_Zx == 2;
										if (flag6)
										{
											this.SendItems(players3);
											players3.GameMessage("Baòn ðaÞ nhâòn ðýõòc phâÌn quaÌ biì âÒn týÌ GM. HaÞy kiêÒm tra tuìi ðôÌ!", 10, "");
										}
									}
									MessageBox.Show("Gửi quà cho Tất cả người chơi tà phái đang online thành công!");
								}
							}
						}
					}
					else
					{
						bool flag7 = MessageBox.Show(string.Format("Bạn có muốn tặng quà cho người chơi {0}?", frmCreateItem.vplayer.UserName), "THÔNG BÁO", MessageBoxButtons.YesNo, MessageBoxIcon.Hand) == DialogResult.Yes;
						if (flag7)
						{
							this.SendItems(frmCreateItem.vplayer);
							frmCreateItem.vplayer.GameMessage("Baòn ðaÞ nhâòn ðýõòc phâÌn quaÌ biì âÒn týÌ GM. HaÞy kiêÒm tra tuìi ðôÌ!", 10, "");
						}
					}
					this.ClearAttribute();
				}
				catch (Exception)
				{
				}
			}
		}

		// Token: 0x060005A0 RID: 1440 RVA: 0x0003FD48 File Offset: 0x0003DF48
		private void cbNameNpc_SelectedIndexChanged_1(object sender, EventArgs e)
		{
			foreach (Players players in World.allConnectedChars.Values)
			{
				bool flag = players.UserName.Equals(this.cbNameNpc.SelectedValue);
				if (flag)
				{
					frmCreateItem.vplayer = players;
					this.LoadUserInfo();
					this.HamTaoTuiDoPhu();
					this.HamTaoTuiDoChinh();
					this.HamTaoClick();
					break;
				}
			}
		}

		// Token: 0x060005A1 RID: 1441 RVA: 0x00002F6D File Offset: 0x0000116D
		private void btnGetInfo_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060005A2 RID: 1442 RVA: 0x00002F6D File Offset: 0x0000116D
		private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x060005A3 RID: 1443 RVA: 0x00002F6D File Offset: 0x0000116D
		private void LoadGrid()
		{
		}

		// Token: 0x060005A4 RID: 1444 RVA: 0x00002F6D File Offset: 0x0000116D
		private void txtBoiCanh_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x060005A5 RID: 1445 RVA: 0x00002F6D File Offset: 0x0000116D
		private void label31_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060005A6 RID: 1446 RVA: 0x00002F6D File Offset: 0x0000116D
		private void tabOne_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060005A7 RID: 1447 RVA: 0x0003FDD8 File Offset: 0x0003DFD8
		private void LoadUserInfo()
		{
			this.txtName.Text = frmCreateItem.vplayer.UserName;
			this.txtLevel.Text = frmCreateItem.vplayer.Player_Level.ToString();
			string text = "";
			switch (frmCreateItem.vplayer.Player_Job)
			{
			case 1:
				text = "Đao Kha\u0301ch";
				break;
			case 2:
				text = "Kiê\u0301m Kha\u0301ch";
				break;
			case 3:
				text = "Thương Kha\u0301ch";
				break;
			case 4:
				text = "Cung Thu\u0309";
				break;
			case 5:
				text = "Đa\u0323i Phu";
				break;
			case 6:
				text = "Thi\u0301ch Kha\u0301ch";
				break;
			case 7:
				text = "Câ\u0300m Sư";
				break;
			case 8:
				text = "Ha\u0300n Ba\u0309o Quân";
				break;
			case 9:
				text = "Đa\u0300m Hoa Liên";
				break;
			case 10:
				text = "Quyê\u0300n Sư";
				break;
			case 11:
				text = "Diệu yến";
				break;
			case 12:
				text = "Tử Hào";
				break;
			}
			this.txtHePhai.Text = text;
			int player_Zx = frmCreateItem.vplayer.Player_Zx;
			bool flag = player_Zx != 1;
			string text2;
			if (flag)
			{
				bool flag2 = player_Zx != 2;
				if (flag2)
				{
					text2 = "Không";
				}
				else
				{
					text2 = "Ta\u0300";
				}
			}
			else
			{
				text2 = "Chi\u0301nh";
			}
			this.txtTheLuc.Text = text2;
			this.txtJobLv.Text = frmCreateItem.vplayer.Player_Job_leve.ToString();
			this.txtMoney.Text = frmCreateItem.vplayer.Player_Money.ToString("D3");
			this.txtVoHuan.Text = frmCreateItem.vplayer.Player_WuXun.ToString("D3");
			this.txtCash.Text = frmCreateItem.vplayer.FLD_RXPIONT.ToString("D3");
		}

		// Token: 0x060005A8 RID: 1448 RVA: 0x0003FFB0 File Offset: 0x0003E1B0
		private void LoadInventor_NTC()
		{
			for (int i = 0; i < 6; i++)
			{
				this.LoadItem_ngungthanchau(i);
			}
		}

		// Token: 0x060005A9 RID: 1449 RVA: 0x0003FFD8 File Offset: 0x0003E1D8
		private void LoadItem_ngungthanchau(int index)
		{
			bool flag = this.GetItemID_NTC(index, 0) > 0;
			if (flag)
			{
				switch (index)
				{
				case 0:
					this.picture_NTC1.Visible = true;
					this.picture_NTC1.Image = this.GetItemImage_NTC(index);
					break;
				case 1:
					this.picture_NTC2.Visible = true;
					this.picture_NTC2.Image = this.GetItemImage_NTC(index);
					break;
				case 2:
					this.picture_NTC3.Visible = true;
					this.picture_NTC3.Image = this.GetItemImage_NTC(index);
					break;
				case 3:
					this.picture_NTC4.Visible = true;
					this.picture_NTC4.Image = this.GetItemImage_NTC(index);
					break;
				case 4:
					this.picture_NTC5.Visible = true;
					this.picture_NTC5.Image = this.GetItemImage_NTC(index);
					break;
				case 5:
					this.picture_NTC6.Visible = true;
					this.picture_NTC6.Image = this.GetItemImage_NTC(index);
					break;
				}
			}
			else
			{
				switch (index)
				{
				case 0:
					this.picture_NTC1.Visible = false;
					break;
				case 1:
					this.picture_NTC2.Visible = false;
					break;
				case 2:
					this.picture_NTC3.Visible = false;
					break;
				case 3:
					this.picture_NTC4.Visible = false;
					break;
				case 4:
					this.picture_NTC5.Visible = false;
					break;
				case 5:
					this.picture_NTC6.Visible = false;
					break;
				}
			}
		}

		// Token: 0x060005AA RID: 1450 RVA: 0x0004017C File Offset: 0x0003E37C
		private Image GetItemImage_NTC(int index)
		{
			int itemID_NTC = this.GetItemID_NTC(index, 0);
			bool flag = File.Exists(string.Format("Items\\{0}.jpg", itemID_NTC));
			Image image;
			if (flag)
			{
				image = Image.FromFile(string.Format("Items\\{0}.jpg", itemID_NTC));
			}
			else
			{
				image = null;
			}
			return image;
		}

		// Token: 0x060005AB RID: 1451 RVA: 0x000401CC File Offset: 0x0003E3CC
		private int GetItemID_NTC(int index, int type)
		{
			bool flag = type == 0;
			int num;
			if (flag)
			{
				num = Convert.ToInt32(frmCreateItem.vplayer.Item_NTC[index].GetVatPham_ID);
			}
			else
			{
				num = BitConverter.ToInt32(frmCreateItem.vplayer.Item_In_Bag[index].ItemGlobal_ID, 0);
			}
			return num;
		}

		// Token: 0x060005AC RID: 1452 RVA: 0x00040218 File Offset: 0x0003E418
		private void LoadInventor()
		{
			for (int i = 0; i < 16; i++)
			{
				this.LoadItem(i);
			}
		}

		// Token: 0x060005AD RID: 1453 RVA: 0x00040244 File Offset: 0x0003E444
		private void LoadItem(int index)
		{
			bool flag = this.GetItemID(index, 0) > 0;
			if (flag)
			{
				switch (index)
				{
				case 0:
					this.picAo.Visible = true;
					this.picAo.Image = this.GetItemImage(index);
					break;
				case 1:
					this.picTayTrai.Visible = true;
					this.picTayTrai.Image = this.GetItemImage(index);
					break;
				case 2:
					this.picTayPhai.Visible = true;
					this.picTayPhai.Image = this.GetItemImage(index);
					break;
				case 3:
					this.picVuKhi.Visible = true;
					this.picVuKhi.Image = this.GetItemImage(index);
					break;
				case 4:
					this.picGiay.Visible = true;
					this.picGiay.Image = this.GetItemImage(index);
					break;
				case 5:
					this.picGiap.Visible = true;
					this.picGiap.Image = this.GetItemImage(index);
					break;
				case 6:
					this.picDayChuyen.Visible = true;
					this.picDayChuyen.Image = this.GetItemImage(index);
					break;
				case 7:
					this.picBongTaiTrai.Visible = true;
					this.picBongTaiTrai.Image = this.GetItemImage(index);
					break;
				case 8:
					this.picBongTaiPhai.Visible = true;
					this.picBongTaiPhai.Image = this.GetItemImage(index);
					break;
				case 9:
					this.picNhanTrai.Visible = true;
					this.picNhanTrai.Image = this.GetItemImage(index);
					break;
				case 10:
					this.picNhanPhai.Visible = true;
					this.picNhanPhai.Image = this.GetItemImage(index);
					break;
				case 11:
					this.picAoChoang.Visible = true;
					this.picAoChoang.Image = this.GetItemImage(index);
					break;
				case 12:
					this.picPhuKien.Visible = true;
					this.picPhuKien.Image = this.GetItemImage(index);
					break;
				case 13:
					this.picAoGuild.Visible = true;
					this.picAoGuild.Image = this.GetItemImage(index);
					break;
				case 14:
					this.picPet.Visible = true;
					this.picPet.Image = this.GetItemImage(index);
					break;
				case 15:
					this.picHavenPet.Visible = true;
					this.picHavenPet.Image = this.GetItemImage(index);
					break;
				}
			}
			else
			{
				switch (index)
				{
				case 0:
					this.picAo.Visible = false;
					break;
				case 1:
					this.picTayTrai.Visible = false;
					break;
				case 2:
					this.picTayPhai.Visible = false;
					break;
				case 3:
					this.picVuKhi.Visible = false;
					break;
				case 4:
					this.picGiay.Visible = false;
					break;
				case 5:
					this.picGiap.Visible = false;
					break;
				case 6:
					this.picDayChuyen.Visible = false;
					break;
				case 7:
					this.picBongTaiTrai.Visible = false;
					break;
				case 8:
					this.picBongTaiPhai.Visible = false;
					break;
				case 9:
					this.picNhanTrai.Visible = false;
					break;
				case 10:
					this.picNhanPhai.Visible = false;
					break;
				case 11:
					this.picAoChoang.Visible = false;
					break;
				case 12:
					this.picPhuKien.Visible = false;
					break;
				case 13:
					this.picAoGuild.Visible = false;
					break;
				case 14:
					this.picPet.Visible = false;
					break;
				case 15:
					this.picHavenPet.Visible = false;
					break;
				}
			}
		}

		// Token: 0x060005AE RID: 1454 RVA: 0x00040658 File Offset: 0x0003E858
		private Image GetItemImage(int index)
		{
			int itemID = this.GetItemID(index, 0);
			bool flag = World.Tool_AddItem_Images_Path.Length > 0;
			if (flag)
			{
				bool flag2 = File.Exists(World.Tool_AddItem_Images_Path + string.Format("{0}.jpg", itemID));
				if (flag2)
				{
					return Image.FromFile(World.Tool_AddItem_Images_Path + string.Format("{0}.jpg", itemID));
				}
			}
			else
			{
				bool flag3 = File.Exists(string.Format("Items\\{0}.jpg", itemID));
				if (flag3)
				{
					return Image.FromFile(string.Format("Items\\{0}.jpg", itemID));
				}
			}
			return null;
		}

		// Token: 0x060005AF RID: 1455 RVA: 0x00040704 File Offset: 0x0003E904
		private int GetItemID(int index, int type)
		{
			bool flag = type == 0;
			int num;
			if (flag)
			{
				num = (int)frmCreateItem.vplayer.Item_Wear[index].GetVatPham_ID;
			}
			else
			{
				num = (int)frmCreateItem.vplayer.Item_In_Bag[index].GetVatPham_ID;
			}
			return num;
		}

		// Token: 0x060005B0 RID: 1456 RVA: 0x0004074C File Offset: 0x0003E94C
		private void HamTaoTuiDoPhu()
		{
			this.TuiDoPhu = new List<PictureBox>();
			for (int i = 36; i < 96; i++)
			{
				string text = string.Format("Vitri{0}", i);
				this.ViTriTuiDo = new PictureBox();
				this.ViTriTuiDo.Tag = i + 100;
				this.ViTriTuiDo.BackColor = Color.Black;
				this.ViTriTuiDo.Size = new Size(32, 32);
				this.ViTriTuiDo.Visible = false;
				int num = (i - 36) % 6;
				int num2 = (i - 36) / 6;
				int num3 = 693 + 33 * num;
				int num4 = 164 + 35 * num2;
				Point point = new Point(num3, num4);
				this.ViTriTuiDo.Location = point;
				base.Controls.Add(this.ViTriTuiDo);
				this.TuiDoPhu.Add(this.ViTriTuiDo);
				this.ViTriTuiDo.BringToFront();
				this.ViTriTuiDo.Click += this.HienThiInfo;
				this.ViTriTuiDo.Name = text;
			}
		}

		// Token: 0x060005B1 RID: 1457 RVA: 0x0004087C File Offset: 0x0003EA7C
		//private void GetTuiDoPhuItem()
		//{
		//    for (int i = 36; i <= 96; i++)
		//    {
		//        int num = (int)frmCreateItem.vplayer.Item_In_Bag[i].GetVatPham_ID;
		//        string text = string.Format("Vitri{0}", i);
		//        bool flag = World.Tool_AddItem_Images_Path.Length > 0;

		//        if (flag)
		//        {
		//            foreach (PictureBox pictureBox in this.TuiDoPhu)
		//            {
		//                if (pictureBox.Name == text)
		//                {
		//                    bool flag3 = File.Exists(World.Tool_AddItem_Images_Path + string.Format("{0}.jpg", num)) && num != 0;
		//                    if (flag3)
		//                    {
		//                        pictureBox.Image = Image.FromFile(World.Tool_AddItem_Images_Path + string.Format("{0}.jpg", num));
		//                        pictureBox.Visible = true;
		//                    }
		//                    else
		//                    {
		//                        pictureBox.Visible = false;
		//                    }
		//                }
		//            }
		//        }
		//        else
		//        {
		//            foreach (PictureBox pictureBox2 in this.TuiDoPhu)
		//            {
		//                if (pictureBox2.Name == text)
		//                {
		//                    bool flag5 = File.Exists(string.Format("Items\\{0}.jpg", num)) && num != 0;
		//                    if (flag5)
		//                    {
		//                        pictureBox2.Image = Image.FromFile(string.Format("Items\\{0}.jpg", num));
		//                        pictureBox2.Visible = true;
		//                    }
		//                    else
		//                    {
		//                        pictureBox2.Visible = false;
		//                    }
		//                }
		//            }
		//        }
		//    }
		//}
		//private void GetTuiDoPhuItem()
		//{
		//    // Kiểm tra tính hợp lệ của đường dẫn hình ảnh
		//    bool toolImagesAvailable = World.Tool_AddItem_Images_Path.Length > 0;

		//    // Chuẩn bị danh sách đường dẫn hình ảnh (nếu cần)
		//    List<string> imagePaths = new List<string>();
		//    if (toolImagesAvailable)
		//    {
		//        for (int i = 36; i <= 95; i++)
		//        {
		//            if (frmCreateItem.vplayer.Item_In_Bag != null && i < frmCreateItem.vplayer.Item_In_Bag.Length)
		//            {
		//                // Kiểm tra tính hợp lệ của chỉ mục và đối tượng
		//                var vatPhamId = frmCreateItem.vplayer.Item_In_Bag[i]?.GetVatPham_ID;
		//                if (vatPhamId != null)
		//                {
		//                    imagePaths.Add(Path.Combine(World.Tool_AddItem_Images_Path, $"{vatPhamId}.jpg"));
		//                }
		//            }
		//        }
		//    }

		//    // Duyệt qua từng PictureBox trong danh sách TuiDoPhu
		//    foreach (PictureBox pictureBox in this.TuiDoPhu)
		//    {
		//        string text = pictureBox.Name;
		//        int index = int.Parse(text.Replace("Vitri", ""));

		//        // Kiểm tra tính hợp lệ của chỉ mục
		//        if (index >= 36 && index <= 95 && index < imagePaths.Count)
		//        {
		//            string imagePath = imagePaths[index];
		//            try
		//            {
		//                // Kiểm tra sự tồn tại của tệp hình ảnh và hiển thị hình ảnh
		//                if (File.Exists(imagePath))
		//                {
		//                    pictureBox.Image = Image.FromFile(imagePath);
		//                    pictureBox.Visible = true;
		//                }
		//                else
		//                {
		//                    pictureBox.Visible = false;
		//                }
		//            }
		//            catch (Exception ex)
		//            {
		//                // Xử lý ngoại lệ nếu không thể tải hình ảnh
		//                Console.WriteLine("Error loading image: " + ex.Message);
		//                pictureBox.Visible = false;
		//            }
		//        }
		//        else
		//        {
		//            // Xử lý trường hợp chỉ mục không hợp lệ
		//            pictureBox.Visible = false;
		//        }
		//    }
		//}

		//private void GetTuiDoPhuItem()
		//{
		//    for (int i = 36; i <= 96; i++)
		//    {
		//        // Kiểm tra xem chỉ mục i có nằm trong phạm vi mảng và đối tượng không null
		//        if (i < frmCreateItem.vplayer.Item_In_Bag.Length && frmCreateItem.vplayer.Item_In_Bag[i] != null)
		//        {
		//            int num = (int)frmCreateItem.vplayer.Item_In_Bag[i].GetVatPham_ID;
		//            string text = string.Format("Vitri{0}", i);

		//            foreach (PictureBox pictureBox in this.TuiDoPhu)
		//            {
		//                if (pictureBox.Name == text)
		//                {
		//                    bool flag = false;
		//                    string imagePath = "";

		//                    if (World.Tool_AddItem_Images_Path.Length > 0)
		//                    {
		//                        imagePath = World.Tool_AddItem_Images_Path + string.Format("{0}.jpg", num);
		//                        flag = File.Exists(imagePath) && num != 0;
		//                    }

		//                    if (flag)
		//                    {
		//                        try
		//                        {
		//                            pictureBox.Image = Image.FromFile(imagePath);
		//                            pictureBox.Visible = true;
		//                        }
		//                        catch (Exception ex)
		//                        {
		//                            Console.WriteLine("Error loading image: " + ex.Message);
		//                            pictureBox.Visible = false;
		//                        }
		//                    }
		//                    else
		//                    {
		//                        try
		//                        {
		//                            imagePath = string.Format("Items\\{0}.jpg", num);
		//                            pictureBox.Image = Image.FromFile(imagePath);
		//                            pictureBox.Visible = true;
		//                        }
		//                        catch (Exception ex)
		//                        {
		//                            Console.WriteLine("Error loading image: " + ex.Message);
		//                            pictureBox.Visible = false;
		//                        }
		//                    }
		//                }
		//            }
		//        }
		//        else
		//        {
		//            // Xử lý trường hợp khi chỉ mục vượt ra ngoài hoặc đối tượng là null
		//            // Ví dụ: đặt giá trị mặc định hoặc bỏ qua vòng lặp

		//            Console.WriteLine("Item at index " + i + " is out of bounds or null.");
		//            // Bạn có thể thực hiện các hành động cụ thể tại đây (ví dụ: đặt giá trị mặc định hoặc bỏ qua vòng lặp)
		//            // Bỏ qua vòng lặp và tiếp tục với chỉ mục tiếp theo
		//            continue;

		//        }
		//    }
		//}


		private void GetTuiDoPhuItem()
		{
			int i = 36;
			while (i <= 95)
			{
				int num = (int)frmCreateItem.vplayer.Item_In_Bag[i].GetVatPham_ID;
				string text = string.Format("Vitri{0}", i);
				bool flag = World.Tool_AddItem_Images_Path.Length > 0;
				if (flag)
				{
					using (List<PictureBox>.Enumerator enumerator = this.TuiDoPhu.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							PictureBox pictureBox = enumerator.Current;
							bool flag2 = pictureBox.Name == text;
							if (flag2)
							{
								bool flag3 = File.Exists(World.Tool_AddItem_Images_Path + string.Format("{0}.jpg", num)) && num != 0;
								if (flag3)
								{
									pictureBox.Image = Image.FromFile(World.Tool_AddItem_Images_Path + string.Format("{0}.jpg", num));
									pictureBox.Visible = true;
								}
								else
								{
									pictureBox.Visible = false;
								}
							}
						}
						goto IL_106;
					}
					goto IL_104;
				}
				goto IL_104;
			IL_106:
				i++;
				continue;
			IL_104:
				foreach (PictureBox pictureBox2 in this.TuiDoPhu)
				{
					bool flag4 = pictureBox2.Name == text;
					if (flag4)
					{
						bool flag5 = File.Exists(string.Format("Items\\{0}.jpg", num)) && num != 0;
						if (flag5)
						{
							pictureBox2.Image = Image.FromFile(string.Format("Items\\{0}.jpg", num));
							pictureBox2.Visible = true;
						}
						else
						{
							pictureBox2.Visible = false;
						}
					}
				}
				goto IL_106;
			}
		}

		// Token: 0x060005B2 RID: 1458 RVA: 0x00040A70 File Offset: 0x0003EC70
		private void HideTuiDoPhuItem()
		{
			foreach (PictureBox pictureBox in this.TuiDoPhu)
			{
				pictureBox.Visible = false;
			}
		}

		// Token: 0x060005B3 RID: 1459 RVA: 0x00040ACC File Offset: 0x0003ECCC
		private void HamTaoTuiDoChinh()
		{
			this.TuiDoChinh = new List<PictureBox>();
			for (int i = 0; i <= 36; i++)
			{
				string text = string.Format("Vitri{0}", i);
				this.ViTriTuiDo = new PictureBox();
				this.ViTriTuiDo.Tag = i + 100;
				this.ViTriTuiDo.BackColor = Color.Black;
				this.ViTriTuiDo.Size = new Size(32, 32);
				this.ViTriTuiDo.Visible = false;
				int num = i % 6;
				int num2 = i / 6;
				int num3 = 948 + 33 * num;
				int num4 = 368 + 35 * num2;
				Point point = new Point(num3, num4);
				this.ViTriTuiDo.Location = point;
				base.Controls.Add(this.ViTriTuiDo);
				this.TuiDoChinh.Add(this.ViTriTuiDo);
				this.ViTriTuiDo.BringToFront();
				this.ViTriTuiDo.Click += this.HienThiInfo;
				this.ViTriTuiDo.Name = text;
			}
		}

		// Token: 0x060005B4 RID: 1460 RVA: 0x00040BF4 File Offset: 0x0003EDF4
		private void GetTuiDoChinhItem()
		{
			bool flag = World.Tool_AddItem_Images_Path.Length > 0;
			if (flag)
			{
				for (int i = 0; i < 36; i++)
				{
					int num = (int)frmCreateItem.vplayer.Item_In_Bag[i].GetVatPham_ID;
					string text = string.Format("Vitri{0}", i);
					foreach (PictureBox pictureBox in this.TuiDoChinh)
					{
						bool flag2 = pictureBox.Name == text;
						if (flag2)
						{
							bool flag3 = File.Exists(World.Tool_AddItem_Images_Path + string.Format("{0}.jpg", num)) && num != 0;
							if (flag3)
							{
								pictureBox.Image = Image.FromFile(World.Tool_AddItem_Images_Path + string.Format("{0}.jpg", num));
								pictureBox.Visible = true;
							}
							else
							{
								pictureBox.Visible = false;
							}
						}
					}
				}
			}
			else
			{
				for (int j = 0; j < 36; j++)
				{
					int num2 = (int)frmCreateItem.vplayer.Item_In_Bag[j].GetVatPham_ID;
					string.Format("Vitri{0}", j);
					foreach (PictureBox pictureBox2 in this.TuiDoChinh)
					{
						bool flag4 = File.Exists(string.Format("Items\\{0}.jpg", num2)) && num2 != 0;
						if (flag4)
						{
							pictureBox2.Image = Image.FromFile(string.Format("Items\\{0}.jpg", num2));
							pictureBox2.Visible = true;
						}
						else
						{
							pictureBox2.Visible = false;
						}
					}
				}
			}
		}

		// Token: 0x060005B5 RID: 1461 RVA: 0x00040E10 File Offset: 0x0003F010
		private void HideTuiDoChinhItem()
		{
			foreach (PictureBox pictureBox in this.TuiDoChinh)
			{
				pictureBox.Visible = false;
			}
		}

		// Token: 0x060005B6 RID: 1462 RVA: 0x00040E6C File Offset: 0x0003F06C
		private void HamTaoClick()
		{
			this.picAo.Click += this.HienThiInfo;
			this.picTayTrai.Click += this.HienThiInfo;
			this.picTayPhai.Click += this.HienThiInfo;
			this.picVuKhi.Click += this.HienThiInfo;
			this.picGiay.Click += this.HienThiInfo;
			this.picGiap.Click += this.HienThiInfo;
			this.picDayChuyen.Click += this.HienThiInfo;
			this.picBongTaiTrai.Click += this.HienThiInfo;
			this.picBongTaiPhai.Click += this.HienThiInfo;
			this.picNhanTrai.Click += this.HienThiInfo;
			this.picNhanPhai.Click += this.HienThiInfo;
			this.picAoChoang.Click += this.HienThiInfo;
			this.picPhuKien.Click += this.HienThiInfo;
			this.picAoGuild.Click += this.HienThiInfo;
			this.picPet.Click += this.HienThiInfo;
			this.picHavenPet.Click += this.HienThiInfo;
		}

		// Token: 0x060005B7 RID: 1463 RVA: 0x00040FFC File Offset: 0x0003F1FC
		private void HienThiInfo(object sender, EventArgs e)
		{
			int num = Convert.ToInt32(((PictureBox)sender).Tag);
			bool flag = num < 100;
			if (flag)
			{
				bool flag2 = this.GetItemID(num, 0) != 0;
				if (flag2)
				{
					ItemInfo itemInfo = new ItemInfo(this.GetItemID(num, 0), this.GetItemSeri(num, 0), this.GetItemAmount(num, 0), this.GetItemName(num, 0), this.GetItemPhamChat(num, 0), this.GetItemCuongHoa(num, 0), this.GetItemLevel(num, 0), this.GetItemTheLuc(num, 0), this.GetItemGender(num, 0), this.GetItemOptionType(num, 1, 0), this.GetItemOptionLevel(num, 1, 0), this.GetItemOptionType(num, 2, 0), this.GetItemOptionLevel(num, 2, 0), this.GetItemOptionType(num, 3, 0), this.GetItemOptionLevel(num, 3, 0), this.GetItemOptionType(num, 4, 0), this.GetItemOptionLevel(num, 4, 0), this.GetThuocTinh(num, 0), this.GetThuocTinhLevel(num, 0), this.GetTinhNgo(num, 0), this.GetTrungCap(num, 0), this.GetKhoa(num, 0), 0, num, frmCreateItem.vplayer);
					itemInfo.ShowDialog();
				}
			}
			else
			{
				num -= 100;
				bool flag3 = this.GetItemID(num, 1) != 0;
				if (flag3)
				{
					ItemInfo itemInfo2 = new ItemInfo(this.GetItemID(num, 1), this.GetItemSeri(num, 1), this.GetItemAmount(num, 1), this.GetItemName(num, 1), this.GetItemPhamChat(num, 1), this.GetItemCuongHoa(num, 1), this.GetItemLevel(num, 1), this.GetItemTheLuc(num, 1), this.GetItemGender(num, 1), this.GetItemOptionType(num, 1, 1), this.GetItemOptionLevel(num, 1, 1), this.GetItemOptionType(num, 2, 1), this.GetItemOptionLevel(num, 2, 1), this.GetItemOptionType(num, 3, 1), this.GetItemOptionLevel(num, 3, 1), this.GetItemOptionType(num, 4, 1), this.GetItemOptionLevel(num, 4, 1), this.GetThuocTinh(num, 1), this.GetThuocTinhLevel(num, 1), this.GetTinhNgo(num, 1), this.GetTrungCap(num, 1), this.GetKhoa(num, 1), 1, num, frmCreateItem.vplayer);
					itemInfo2.ShowDialog();
				}
			}
		}

		// Token: 0x060005B8 RID: 1464 RVA: 0x000411FC File Offset: 0x0003F3FC
		private string GetItemName(int index, int type)
		{
			bool flag = type == 0;
			string text;
			if (flag)
			{
				text = frmCreateItem.vplayer.Item_Wear[index].DatDuocVatPhamTen_XungHao();
			}
			else
			{
				text = frmCreateItem.vplayer.Item_In_Bag[index].DatDuocVatPhamTen_XungHao();
			}
			return text;
		}

		// Token: 0x060005B9 RID: 1465 RVA: 0x00041244 File Offset: 0x0003F444
		private int GetItemAmount(int index, int type)
		{
			bool flag = type == 0;
			int num;
			if (flag)
			{
				num = frmCreateItem.vplayer.Item_Wear[index].GetVatPhamSoLuong;
			}
			else
			{
				num = frmCreateItem.vplayer.Item_In_Bag[index].GetVatPhamSoLuong;
			}
			return num;
		}

		// Token: 0x060005BA RID: 1466 RVA: 0x0004128C File Offset: 0x0003F48C
		private long GetItemSeri(int index, int type)
		{
			bool flag = type == 0;
			long num;
			if (flag)
			{
				num = frmCreateItem.vplayer.Item_Wear[index].GetItemGlobal_ID;
			}
			else
			{
				num = frmCreateItem.vplayer.Item_In_Bag[index].GetItemGlobal_ID;
			}
			return num;
		}

		// Token: 0x060005BB RID: 1467 RVA: 0x000412D4 File Offset: 0x0003F4D4
		private int GetItemGender(int index, int type)
		{
			bool flag = type == 0;
			int num;
			if (flag)
			{
				num = frmCreateItem.vplayer.Item_Wear[index].GetGender();
			}
			else
			{
				num = frmCreateItem.vplayer.Item_In_Bag[index].GetGender();
			}
			return num;
		}

		// Token: 0x060005BC RID: 1468 RVA: 0x0004131C File Offset: 0x0003F51C
		private int GetItemPhamChat(int index, int type)
		{
			bool flag = type == 0;
			int num;
			if (flag)
			{
				num = frmCreateItem.vplayer.Item_Wear[index].FLD_FJ_TienHoa;
			}
			else
			{
				num = frmCreateItem.vplayer.Item_In_Bag[index].FLD_FJ_TienHoa;
			}
			return num;
		}

        // Token: 0x060005BD RID: 1469 RVA: 0x00041364 File Offset: 0x0003F564
        //private int GetItemCuongHoa(int index, int type)
        //{
        //	bool flag = type == 0;
        //	int num;
        //	if (flag)
        //	{
        //		num = frmCreateItem.vplayer.Item_Wear[index].FLD_CuongHoaSoLuong;
        //	}
        //	else
        //	{
        //		num = frmCreateItem.vplayer.Item_In_Bag[index].FLD_CuongHoaSoLuong;
        //	}
        //	return num;
        //}
        private int GetItemCuongHoa(int index, int type)
        {
            try
            {
                if (type == 0)
                {
                    var itemWearList = frmCreateItem.vplayer.Item_Wear; // Lấy danh sách Item_Wear
                    if (index >= 0 && index < itemWearList.Length) // Kiểm tra index hợp lệ
                    {
                        return itemWearList[index].FLD_CuongHoaSoLuong;
                    }
                    else
                    {
                        Form1.WriteLine(1, $"Index {index} is out of range for Item_Wear collection.");
                        return 0;
                    }
                }
                else
                {
                    var itemInBagList = frmCreateItem.vplayer.Item_In_Bag; // Lấy danh sách Item_In_Bag
                    if (index >= 0 && index < itemInBagList.Length) // Kiểm tra index hợp lệ
                    {
                        return itemInBagList[index].FLD_CuongHoaSoLuong;
                    }
                    else
                    {
                        Form1.WriteLine(1, $"Index {index} is out of range for Item_In_Bag collection.");
                        return 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Form1.WriteLine(1, $"Error in GetItemCuongHoa: {ex.Message}");
                return 0;
            }
        }




        // Token: 0x060005BE RID: 1470 RVA: 0x000413AC File Offset: 0x0003F5AC
        private int GetItemLevel(int index, int type)
		{
			bool flag = type == 0;
			ItmeClass itmeClass;
			if (flag)
			{
				itmeClass = ItmeClass.GetItmeID(this.GetItemID(index, 0));
			}
			else
			{
				itmeClass = ItmeClass.GetItmeID(this.GetItemID(index, 1));
			}
			return itmeClass.FLD_LEVEL;
		}

		// Token: 0x060005BF RID: 1471 RVA: 0x000413F0 File Offset: 0x0003F5F0
		private int GetItemTheLuc(int index, int type)
		{
			bool flag = type == 0;
			ItmeClass itmeClass;
			if (flag)
			{
				itmeClass = ItmeClass.GetItmeID(this.GetItemID(index, 0));
			}
			else
			{
				itmeClass = ItmeClass.GetItmeID(this.GetItemID(index, 1));
			}
			return itmeClass.FLD_ZX;
		}

		// Token: 0x060005C0 RID: 1472 RVA: 0x00041434 File Offset: 0x0003F634
		private int GetItemOptionType(int index, int SoDong, int type)
		{
			int num = 0;
			bool flag = type == 0;
			if (flag)
			{
				switch (SoDong)
				{
				case 1:
					num = frmCreateItem.vplayer.Item_Wear[index].ThuocTinh1.ThuocTinhLoaiHinh;
					break;
				case 2:
					num = frmCreateItem.vplayer.Item_Wear[index].ThuocTinh2.ThuocTinhLoaiHinh;
					break;
				case 3:
					num = frmCreateItem.vplayer.Item_Wear[index].ThuocTinh3.ThuocTinhLoaiHinh;
					break;
				case 4:
					num = frmCreateItem.vplayer.Item_Wear[index].ThuocTinh4.ThuocTinhLoaiHinh;
					break;
				}
			}
			else
			{
				switch (SoDong)
				{
				case 1:
					num = frmCreateItem.vplayer.Item_In_Bag[index].ThuocTinh1.ThuocTinhLoaiHinh;
					break;
				case 2:
					num = frmCreateItem.vplayer.Item_In_Bag[index].ThuocTinh2.ThuocTinhLoaiHinh;
					break;
				case 3:
					num = frmCreateItem.vplayer.Item_In_Bag[index].ThuocTinh3.ThuocTinhLoaiHinh;
					break;
				case 4:
					num = frmCreateItem.vplayer.Item_In_Bag[index].ThuocTinh4.ThuocTinhLoaiHinh;
					break;
				}
			}
			return num;
		}

		// Token: 0x060005C1 RID: 1473 RVA: 0x00041568 File Offset: 0x0003F768
		private int GetItemOptionLevel(int index, int SoDong, int type)
		{
			int num = 0;
			bool flag = type == 0;
			if (flag)
			{
				switch (SoDong)
				{
				case 1:
					num = frmCreateItem.vplayer.Item_Wear[index].ThuocTinh1.ThuocTinhSoLuong;
					break;
				case 2:
					num = frmCreateItem.vplayer.Item_Wear[index].ThuocTinh2.ThuocTinhSoLuong;
					break;
				case 3:
					num = frmCreateItem.vplayer.Item_Wear[index].ThuocTinh3.ThuocTinhSoLuong;
					break;
				case 4:
					num = frmCreateItem.vplayer.Item_Wear[index].ThuocTinh4.ThuocTinhSoLuong;
					break;
				}
			}
			else
			{
				switch (SoDong)
				{
				case 1:
					num = frmCreateItem.vplayer.Item_In_Bag[index].ThuocTinh1.ThuocTinhSoLuong;
					break;
				case 2:
					num = frmCreateItem.vplayer.Item_In_Bag[index].ThuocTinh2.ThuocTinhSoLuong;
					break;
				case 3:
					num = frmCreateItem.vplayer.Item_In_Bag[index].ThuocTinh3.ThuocTinhSoLuong;
					break;
				case 4:
					num = frmCreateItem.vplayer.Item_In_Bag[index].ThuocTinh4.ThuocTinhSoLuong;
					break;
				}
			}
			return num;
		}

		// Token: 0x060005C2 RID: 1474 RVA: 0x0004169C File Offset: 0x0003F89C
		private int GetThuocTinh(int index, int type)
		{
			bool flag = type == 0;
			int num;
			if (flag)
			{
				num = frmCreateItem.vplayer.Item_Wear[index].Get_Element_Type;
			}
			else
			{
				num = frmCreateItem.vplayer.Item_In_Bag[index].Get_Element_Type;
			}
			return num;
		}

		// Token: 0x060005C3 RID: 1475 RVA: 0x000416E4 File Offset: 0x0003F8E4
		private int GetThuocTinhLevel(int index, int type)
		{
			bool flag = type == 0;
			int num;
			if (flag)
			{
				num = frmCreateItem.vplayer.Item_Wear[index].Get_Element_Level;
			}
			else
			{
				num = frmCreateItem.vplayer.Item_In_Bag[index].Get_Element_Level;
			}
			return num;
		}

		// Token: 0x060005C4 RID: 1476 RVA: 0x0004172C File Offset: 0x0003F92C
		private int GetTinhNgo(int index, int type)
		{
			bool flag = type == 0;
			int num;
			if (flag)
			{
				num = frmCreateItem.vplayer.Item_Wear[index].FLD_FJ_LowSoul;
			}
			else
			{
				num = frmCreateItem.vplayer.Item_In_Bag[index].FLD_FJ_LowSoul;
			}
			return num;
		}

		// Token: 0x060005C5 RID: 1477 RVA: 0x00041774 File Offset: 0x0003F974
		private int GetTrungCap(int index, int type)
		{
			bool flag = type == 0;
			int num;
			if (flag)
			{
				num = frmCreateItem.vplayer.Item_Wear[index].FLD_FJ_TrungCapPhuHon;
			}
			else
			{
				num = frmCreateItem.vplayer.Item_In_Bag[index].FLD_FJ_TrungCapPhuHon;
			}
			return num;
		}

		// Token: 0x060005C6 RID: 1478 RVA: 0x000417BC File Offset: 0x0003F9BC
		private int GetKhoa(int index, int type)
		{
			bool flag = type == 0;
			bool flag2;
			if (flag)
			{
				flag2 = frmCreateItem.vplayer.Item_Wear[index].Vat_Pham_Khoa_Lai;
			}
			else
			{
				flag2 = frmCreateItem.vplayer.Item_In_Bag[index].Vat_Pham_Khoa_Lai;
			}
			int num = 0;
			bool flag3 = flag2;
			if (flag3)
			{
				num = 1;
			}
			return num;
		}

		// Token: 0x060005C7 RID: 1479 RVA: 0x00041810 File Offset: 0x0003FA10
		private void Reload_Tick(object sender, EventArgs e)
		{
			bool @checked = this.chkReload.Checked;
			if (@checked)
			{
				bool checked2 = this.chkLoadinfo.Checked;
				if (checked2)
				{
					this.LoadUserInfo();
				}
				bool checked3 = this.chkLoaditem.Checked;
				if (checked3)
				{
					this.LoadInventor();
					this.GetTuiDoChinhItem();
					this.GetTuiDoPhuItem();
				}
			}
		}

		// Token: 0x060005C8 RID: 1480 RVA: 0x00041870 File Offset: 0x0003FA70
		private void chkReload_CheckedChanged(object sender, EventArgs e)
		{
			bool @checked = this.chkReload.Checked;
			if (@checked)
			{
				bool flag = World.allConnectedChars.Values.Count > 0;
				if (flag)
				{
					this.Reload.Start();
				}
			}
			else
			{
				this.Reload.Stop();
			}
		}

		// Token: 0x060005C9 RID: 1481 RVA: 0x000418C4 File Offset: 0x0003FAC4
		private void chkLoadinfo_CheckedChanged(object sender, EventArgs e)
		{
			bool @checked = this.chkLoadinfo.Checked;
			if (@checked)
			{
				bool flag = World.allConnectedChars.Values.Count > 0;
				if (flag)
				{
					this.LoadUserInfo();
				}
			}
			else
			{
				this.HideInfo();
			}
		}

		// Token: 0x060005CA RID: 1482 RVA: 0x00041910 File Offset: 0x0003FB10
		private void chkLoaditem_CheckedChanged(object sender, EventArgs e)
		{
			bool @checked = this.chkLoaditem.Checked;
			if (@checked)
			{
				bool flag = World.allConnectedChars.Values.Count > 0;
				if (flag)
				{
					this.LoadInventor();
					this.GetTuiDoChinhItem();
					this.GetTuiDoPhuItem();
				}
			}
			else
			{
				this.HideItem();
				this.HideTuiDoChinhItem();
				this.HideTuiDoPhuItem();
			}
		}

		// Token: 0x060005CB RID: 1483 RVA: 0x00041978 File Offset: 0x0003FB78
		private void HideItem()
		{
			for (int i = 0; i < 16; i++)
			{
				this.HideInventor(i);
			}
		}

		// Token: 0x060005CC RID: 1484 RVA: 0x000419A4 File Offset: 0x0003FBA4
		private void HideInfo()
		{
			this.txtName.Clear();
			this.txtLevel.Clear();
			this.txtHePhai.Clear();
			this.txtTheLuc.Clear();
			this.txtJobLv.Clear();
			this.txtMoney.Clear();
			this.txtVoHuan.Clear();
		}

		// Token: 0x060005CD RID: 1485 RVA: 0x00041A08 File Offset: 0x0003FC08
		private void HideInventor(int index)
		{
			switch (index)
			{
			case 0:
				this.picAo.Visible = false;
				break;
			case 1:
				this.picTayTrai.Visible = false;
				break;
			case 2:
				this.picTayPhai.Visible = false;
				break;
			case 3:
				this.picVuKhi.Visible = false;
				break;
			case 4:
				this.picGiay.Visible = false;
				break;
			case 5:
				this.picGiap.Visible = false;
				break;
			case 6:
				this.picDayChuyen.Visible = false;
				break;
			case 7:
				this.picBongTaiTrai.Visible = false;
				break;
			case 8:
				this.picBongTaiPhai.Visible = false;
				break;
			case 9:
				this.picNhanTrai.Visible = false;
				break;
			case 10:
				this.picNhanPhai.Visible = false;
				break;
			case 11:
				this.picAoChoang.Visible = false;
				break;
			case 12:
				this.picPhuKien.Visible = false;
				break;
			case 13:
				this.picAoGuild.Visible = false;
				break;
			case 14:
				this.picPet.Visible = false;
				break;
			case 15:
				this.picHavenPet.Visible = false;
				break;
			}
		}

		// Token: 0x060005CE RID: 1486 RVA: 0x00002F6D File Offset: 0x0000116D
		private void ptbItem_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060005CF RID: 1487 RVA: 0x00003DCF File Offset: 0x00001FCF
		private void button1_Click(object sender, EventArgs e)
		{
			new CheckStore().ShowDialog();
		}

		// Token: 0x060005D0 RID: 1488 RVA: 0x00002F6D File Offset: 0x0000116D
		private void picVuKhi_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060005D1 RID: 1489 RVA: 0x00002F6D File Offset: 0x0000116D
		private void picBongTaiTrai_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060005D2 RID: 1490 RVA: 0x00002F6D File Offset: 0x0000116D
		private void picSubBag_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060005D3 RID: 1491 RVA: 0x00002F6D File Offset: 0x0000116D
		private void pictureBox1_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060005D4 RID: 1492 RVA: 0x00002F6D File Offset: 0x0000116D
		private void picInventor_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x0400039E RID: 926
		public readonly Dictionary<int, string> _listCuonghoa = new Dictionary<int, string>();

		// Token: 0x0400039F RID: 927
		private PictureBox ViTriTuiDo;

		// Token: 0x040003A0 RID: 928
		private List<PictureBox> TuiDoChinh;

		// Token: 0x040003A1 RID: 929
		private List<PictureBox> TuiDoPhu;

		// Token: 0x040003A2 RID: 930
		private static Players vplayer;

        private void picture_NTC1_Click(object sender, EventArgs e)
        {

        }
    }
}
