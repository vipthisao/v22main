using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using RxjhServer;
using RxjhServer.DbClss;

namespace RxjhTool
{
	// Token: 0x0200002E RID: 46
	public partial class YbQForm : Form
	{
		// Token: 0x06000226 RID: 550 RVA: 0x000136D4 File Offset: 0x000118D4
		public YbQForm()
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

		// Token: 0x06000227 RID: 551 RVA: 0x00013774 File Offset: 0x00011974
		private void Form1_Load(object sender, EventArgs e)
		{
			this.toolStripStatusLabel1.Text = "NhiemVu总数:" + this.NhiemVu.Count.ToString();
		}

		// Token: 0x06000228 RID: 552 RVA: 0x000137AC File Offset: 0x000119AC
		private int getlen(byte[] var, ref int 处理长度)
		{
			try
			{
				int num = 处理长度;
				处理长度 = num + 1;
				int num2 = num;
				for (int i = num2; i < var.Length; i++)
				{
					bool flag = var[i] == 32 || var[i] == 10;
					bool flag2 = flag;
					if (flag2)
					{
						byte[] array = new byte[i - num2];
						global::System.Buffer.BlockCopy(var, num2, array, 0, array.Length);
						string @string = Encoding.Default.GetString(array);
						处理长度 += array.Length;
						return int.Parse(@string);
					}
				}
			}
			catch
			{
			}
			return 0;
		}

		// Token: 0x06000229 RID: 553 RVA: 0x00013850 File Offset: 0x00011A50
		private string getString(byte[] var, ref int 处理长度)
		{
			int num = 处理长度;
			处理长度 = num + 1;
			int num2 = num;
			int num3 = num2;
			for (;;)
			{
				bool flag = num3 < var.Length;
				bool flag2 = !flag;
				if (flag2)
				{
					break;
				}
				bool flag3 = var[num3] == 32 || var[num3] == 10;
				bool flag4 = flag3;
				if (flag4)
				{
					goto Block_3;
				}
				num3++;
			}
			return string.Empty;
			Block_3:
			byte[] array = new byte[num3 - num2];
			global::System.Buffer.BlockCopy(var, num2, array, 0, array.Length);
			string @string = Encoding.Default.GetString(array);
			处理长度 += array.Length;
			byte[] array2 = new byte[int.Parse(@string)];
			global::System.Buffer.BlockCopy(var, 处理长度, array2, 0, array2.Length);
			string string2 = Encoding.Default.GetString(array2);
			处理长度 += array2.Length + 1;
			return string2;
		}

		// Token: 0x0600022A RID: 554 RVA: 0x00013920 File Offset: 0x00011B20
		private string getStringtou(byte[] var, ref int 处理长度)
		{
			int num = 处理长度;
			int num2 = num;
			for (;;)
			{
				bool flag = num2 < var.Length;
				bool flag2 = !flag;
				if (flag2)
				{
					break;
				}
				bool flag3 = var[num2] == 32 || var[num2] == 10;
				bool flag4 = flag3;
				if (flag4)
				{
					goto Block_3;
				}
				num2++;
			}
			return string.Empty;
			Block_3:
			byte[] array = new byte[num2 - num];
			global::System.Buffer.BlockCopy(var, 处理长度, array, 0, array.Length);
			string @string = Encoding.Default.GetString(array);
			处理长度 += array.Length + 1;
			return @string;
		}

		// Token: 0x0600022B RID: 555 RVA: 0x000139B0 File Offset: 0x00011BB0
		private byte[] Write(byte[] SoLieu)
		{
			int num = 0;
			while ((long)num < (long)SoLieu.Length)
			{
				for (int i = 0; i < this.byte_1A24628.Length; i++)
				{
					bool flag = SoLieu[num] == this.byte_1A24628[i];
					bool flag2 = flag;
					if (flag2)
					{
						SoLieu[num] = (byte)i;
						break;
					}
				}
				num++;
			}
			return SoLieu;
		}

		// Token: 0x0600022C RID: 556 RVA: 0x00013A14 File Offset: 0x00011C14
		private byte WriteByte(byte SoLieu)
		{
			for (int i = 0; i < this.byte_1A24628.Length; i++)
			{
				bool flag = SoLieu == this.byte_1A24628[i];
				bool flag2 = flag;
				if (flag2)
				{
					SoLieu = (byte)i;
					break;
				}
			}
			return SoLieu;
		}

		// Token: 0x0600022D RID: 557 RVA: 0x00013A5C File Offset: 0x00011C5C
		private void Write2(FileStream tdbtt, int SoLieu)
		{
			byte[] array = this.Write(Encoding.Default.GetBytes(SoLieu.ToString()));
			tdbtt.Write(array, 0, array.Length);
			tdbtt.WriteByte(this.WriteByte(32));
		}

		// Token: 0x0600022E RID: 558 RVA: 0x00013AA0 File Offset: 0x00011CA0
		private void WriteString(FileStream tdbtt, string SoLieu)
		{
			byte[] array = this.Write(Encoding.Default.GetBytes(SoLieu));
			this.Write2(tdbtt, array.Length);
			tdbtt.Write(array, 0, array.Length);
			tdbtt.WriteByte(this.WriteByte(32));
		}

		// Token: 0x0600022F RID: 559 RVA: 0x00013AE8 File Offset: 0x00011CE8
		private void 打开YbqcfgToolStripMenuItem_Click(object sender, EventArgs e)
		{
			try
			{
				OpenFileDialog openFileDialog = new OpenFileDialog();
				openFileDialog.Filter = "Ybq.cfg file|Ybq.cfg";
				openFileDialog.FilterIndex = 1;
				openFileDialog.RestoreDirectory = true;
				bool flag = openFileDialog.ShowDialog() == DialogResult.OK;
				if (flag)
				{
					this.NhiemVu.Clear();
					this.listView.Items.Clear();
					using (FileStream fileStream = new FileStream(openFileDialog.FileName, FileMode.Open, FileAccess.Read, FileShare.Read))
					{
						using (BinaryReader binaryReader = new BinaryReader(fileStream))
						{
							MemoryStream memoryStream = new MemoryStream();
							byte[] array = new byte[binaryReader.BaseStream.Length];
							while (binaryReader.Read(array, 0, array.Length) > 0)
							{
								int num = 0;
								this.string_0 = this.getStringtou(array, ref num);
								this.string_1 = this.getStringtou(array, ref num);
								this.getlen(array, ref num);
								int num2 = num;
								while ((long)num2 < (long)array.Length)
								{
									bool flag2 = (long)(num2 + 1) >= (long)array.Length;
									if (flag2)
									{
										byte b = this.byte_1A24628[(int)array[num2]];
										memoryStream.WriteByte(b);
									}
									else
									{
										bool flag3 = array[num2] == 13 && array[num2 + 1] == 10;
										if (flag3)
										{
											Console.WriteLine(num2);
										}
										else
										{
											byte b2 = this.byte_1A24628[(int)array[num2]];
											memoryStream.WriteByte(b2);
										}
									}
									num2++;
								}
							}
							byte[] array2 = memoryStream.ToArray();
							int i = 0;
							while (i < array2.Length)
							{
								try
								{
									NhiemVuClass nhiemVuClass = new NhiemVuClass();
									nhiemVuClass.NhiemVuID = this.getlen(array2, ref i);
									nhiemVuClass.NhiemVu_Ten = this.getString(array2, ref i);
									nhiemVuClass.NhiemVuDangCap = this.getlen(array2, ref i);
									X_Nhiem_Vu_Loai x_Nhiem_Vu_Loai;
									bool flag4 = World.NhiemVulist.TryGetValue(nhiemVuClass.NhiemVuID, out x_Nhiem_Vu_Loai);
									if (flag4)
									{
										nhiemVuClass.NhiemVu_Ten = x_Nhiem_Vu_Loai.NhiemVu_Ten;
										nhiemVuClass.NhiemVuDangCap = x_Nhiem_Vu_Loai.NhiemVuDangCap;
									}
									nhiemVuClass.int_4 = this.getlen(array2, ref i);
									nhiemVuClass.int_5 = this.getlen(array2, ref i);
									nhiemVuClass.int_6 = this.getlen(array2, ref i);
									nhiemVuClass.int_7 = this.getlen(array2, ref i);
									nhiemVuClass.int_8 = this.getlen(array2, ref i);
									nhiemVuClass.int_9 = this.getlen(array2, ref i);
									nhiemVuClass.int_10 = this.getlen(array2, ref i);
									nhiemVuClass.String_2 = this.getString(array2, ref i);
									nhiemVuClass.String_0 = this.getString(array2, ref i);
									nhiemVuClass.String_3 = this.getString(array2, ref i);
									nhiemVuClass.String_1 = this.getString(array2, ref i);
									int num3 = this.getlen(array2, ref i);
									for (int j = 0; j < num3; j++)
									{
										nhiemVuClass.PhanThuongVatPham.Add(new GClass22
										{
											VatPham_ID = this.getlen(array2, ref i),
											VatPhamSoLuong = this.getlen(array2, ref i)
										});
									}
									nhiemVuClass.NhiemVuGiaiDoan_SoLuong = this.getlen(array2, ref i);
									bool flag5 = nhiemVuClass.NhiemVuGiaiDoan_SoLuong > 0;
									if (flag5)
									{
										nhiemVuClass.NpcID = this.getlen(array2, ref i);
										nhiemVuClass.Npc_UnKnow1 = this.getlen(array2, ref i);
										nhiemVuClass.ToaDo_NPC.BanDoId = this.getlen(array2, ref i);
										nhiemVuClass.ToaDo_NPC.ToaDoX = this.getlen(array2, ref i);
										nhiemVuClass.ToaDo_NPC.ToaDoY = this.getlen(array2, ref i);
										int num4 = this.getlen(array2, ref i);
										for (int k = 0; k < num4; k++)
										{
											nhiemVuClass.CanVatPham.Add(new NhiemVu_YeuCaiVatPhamCLass
											{
												VatPham_ID = this.getlen(array2, ref i),
												VatPhamSoLuong = this.getlen(array2, ref i),
												MAP_ID = this.getlen(array2, ref i),
												ToaDoX = this.getlen(array2, ref i),
												ToaDoY = this.getlen(array2, ref i)
											});
										}
										nhiemVuClass.String_5 = this.getString(array2, ref i);
										nhiemVuClass.String_5 = nhiemVuClass.String_5.Replace(this.string_2, string.Empty);
										nhiemVuClass.string_11 = this.getString(array2, ref i);
										nhiemVuClass.string_12 = this.getString(array2, ref i);
										nhiemVuClass.string_13 = this.getString(array2, ref i);
										nhiemVuClass.string_14 = this.getString(array2, ref i);
										nhiemVuClass.String_4 = this.getString(array2, ref i);
										nhiemVuClass.String_4 = nhiemVuClass.String_4.Replace(this.string_2, string.Empty);
										nhiemVuClass.string_7 = this.getString(array2, ref i);
										nhiemVuClass.string_8 = this.getString(array2, ref i);
										nhiemVuClass.string_9 = this.getString(array2, ref i);
										nhiemVuClass.string_10 = this.getString(array2, ref i);
										for (int l = 0; l < nhiemVuClass.NhiemVuGiaiDoan_SoLuong - 1; l++)
										{
											NhiemVu_GiaiDoanClass nhiemVu_GiaiDoanClass = new NhiemVu_GiaiDoanClass();
											nhiemVu_GiaiDoanClass.NhiemVu_GiaiDoanNoiDung = this.getString(array2, ref i);
											nhiemVu_GiaiDoanClass.NpcID = this.getlen(array2, ref i);
											nhiemVu_GiaiDoanClass.Npc_UnKnow1 = this.getlen(array2, ref i);
											nhiemVu_GiaiDoanClass.NpcMAP_ID = this.getlen(array2, ref i);
											nhiemVu_GiaiDoanClass.ToaDo_NPCX = this.getlen(array2, ref i);
											nhiemVu_GiaiDoanClass.ToaDo_NPCY = this.getlen(array2, ref i);
											int num5 = this.getlen(array2, ref i);
											for (int m = 0; m < num5; m++)
											{
												nhiemVu_GiaiDoanClass.CanVatPham.Add(new NhiemVu_YeuCaiVatPhamCLass
												{
													VatPham_ID = this.getlen(array2, ref i),
													VatPhamSoLuong = this.getlen(array2, ref i),
													MAP_ID = this.getlen(array2, ref i),
													ToaDoX = this.getlen(array2, ref i),
													ToaDoY = this.getlen(array2, ref i)
												});
											}
											nhiemVu_GiaiDoanClass.NhiemVuDieuKienPhuHopNhacNho1 = this.getString(array2, ref i);
											nhiemVu_GiaiDoanClass.NhiemVuDieuKienPhuHopNhacNho2 = this.getString(array2, ref i);
											nhiemVu_GiaiDoanClass.NhiemVuDieuKienPhuHopNhacNho3 = this.getString(array2, ref i);
											nhiemVu_GiaiDoanClass.NhiemVuDieuKienPhuHopNhacNho4 = this.getString(array2, ref i);
											nhiemVu_GiaiDoanClass.NhiemVuDieuKienPhuHopNhacNho5 = this.getString(array2, ref i);
											nhiemVu_GiaiDoanClass.NhiemVuDieuKienKhongPhuHopNhacNho1 = this.getString(array2, ref i);
											nhiemVu_GiaiDoanClass.NhiemVuDieuKienKhongPhuHopNhacNho2 = this.getString(array2, ref i);
											nhiemVu_GiaiDoanClass.NhiemVuDieuKienKhongPhuHopNhacNho3 = this.getString(array2, ref i);
											nhiemVu_GiaiDoanClass.NhiemVuDieuKienKhongPhuHopNhacNho4 = this.getString(array2, ref i);
											nhiemVu_GiaiDoanClass.NhiemVuDieuKienKhongPhuHopNhacNho5 = this.getString(array2, ref i);
											nhiemVuClass.NhiemVu_GiaiDoan.Add(nhiemVu_GiaiDoanClass);
										}
										for (int n = nhiemVuClass.NhiemVu_GiaiDoan.Count - 1; n >= 0; n--)
										{
											bool flag6 = n == 0;
											if (flag6)
											{
												nhiemVuClass.NhiemVu_GiaiDoan[n].CanVatPham = nhiemVuClass.CanVatPham;
												break;
											}
											nhiemVuClass.NhiemVu_GiaiDoan[n].CanVatPham = nhiemVuClass.NhiemVu_GiaiDoan[n - 1].CanVatPham;
										}
										int num6 = this.getlen(array2, ref i);
										bool flag7 = num6 > 0;
										if (flag7)
										{
											Console.WriteLine(num6);
										}
										i++;
									}
									this.NhiemVu.Add(nhiemVuClass.NhiemVuID, nhiemVuClass);
								}
								catch
								{
								}
							}
							foreach (NhiemVuClass nhiemVuClass2 in this.NhiemVu.Values)
							{
								this.listView.Items.Insert(this.listView.Items.Count, new ListViewItem(new string[]
								{
									nhiemVuClass2.NhiemVuID.ToString(),
									nhiemVuClass2.NhiemVu_Ten
								}));
							}
							this.toolStripStatusLabel1.Text = "NhiemVu总数:" + this.NhiemVu.Count.ToString();
						}
					}
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(2, "打开Ybq.cfgerror-" + ex.Message);
			}
		}

		// Token: 0x06000230 RID: 560 RVA: 0x00014418 File Offset: 0x00012618
		private void SaveYbqcfgToolStripMenuItem_Click(object sender, EventArgs e)
		{
			try
			{
				SaveFileDialog saveFileDialog = new SaveFileDialog();
				saveFileDialog.Filter = "cfg files (*.cfg)|*.cfg|All files (*.*)|*.*";
				saveFileDialog.FilterIndex = 1;
				saveFileDialog.RestoreDirectory = true;
				bool flag = saveFileDialog.ShowDialog() == DialogResult.OK;
				bool flag2 = flag;
				if (flag2)
				{
					using (FileStream fileStream = new FileStream(saveFileDialog.FileName, FileMode.Create, FileAccess.Write, FileShare.Read))
					{
						byte[] bytes = Encoding.Default.GetBytes(this.string_0);
						byte[] bytes2 = Encoding.Default.GetBytes(this.string_1);
						Encoding @default = Encoding.Default;
						string text = this.NhiemVu.Count.ToString();
						byte[] bytes3 = @default.GetBytes(text);
						fileStream.Write(bytes, 0, bytes.Length);
						fileStream.WriteByte(32);
						fileStream.Write(bytes2, 0, bytes2.Length);
						fileStream.WriteByte(10);
						fileStream.Write(bytes3, 0, bytes3.Length);
						fileStream.WriteByte(32);
						foreach (NhiemVuClass nhiemVuClass in this.NhiemVu.Values)
						{
							this.Write2(fileStream, nhiemVuClass.NhiemVuID);
							this.WriteString(fileStream, nhiemVuClass.NhiemVu_Ten);
							this.Write2(fileStream, nhiemVuClass.NhiemVuDangCap);
							this.Write2(fileStream, nhiemVuClass.int_4);
							this.Write2(fileStream, nhiemVuClass.int_5);
							this.Write2(fileStream, nhiemVuClass.int_6);
							this.Write2(fileStream, nhiemVuClass.int_7);
							this.Write2(fileStream, nhiemVuClass.int_8);
							this.Write2(fileStream, nhiemVuClass.int_9);
							this.Write2(fileStream, nhiemVuClass.int_10);
							this.WriteString(fileStream, nhiemVuClass.String_2);
							this.WriteString(fileStream, nhiemVuClass.String_0);
							this.WriteString(fileStream, nhiemVuClass.String_3);
							this.WriteString(fileStream, nhiemVuClass.String_1);
							this.Write2(fileStream, nhiemVuClass.PhanThuongVatPham.Count);
							bool flag3 = nhiemVuClass.PhanThuongVatPham.Count > 0;
							bool flag4 = flag3;
							if (flag4)
							{
								foreach (GClass22 gclass in nhiemVuClass.PhanThuongVatPham)
								{
									this.Write2(fileStream, gclass.VatPham_ID);
									this.Write2(fileStream, gclass.VatPhamSoLuong);
								}
							}
							bool flag5 = nhiemVuClass.NhiemVuGiaiDoan_SoLuong > 0;
							bool flag6 = flag5;
							if (flag6)
							{
								this.Write2(fileStream, nhiemVuClass.NhiemVu_GiaiDoan.Count + 1);
								this.Write2(fileStream, nhiemVuClass.NpcID);
								this.Write2(fileStream, nhiemVuClass.Npc_UnKnow1);
								this.Write2(fileStream, nhiemVuClass.ToaDo_NPC.BanDoId);
								this.Write2(fileStream, nhiemVuClass.ToaDo_NPC.ToaDoX);
								this.Write2(fileStream, nhiemVuClass.ToaDo_NPC.ToaDoY);
								this.Write2(fileStream, nhiemVuClass.CanVatPham.Count);
								bool flag7 = nhiemVuClass.CanVatPham.Count > 0;
								bool flag8 = flag7;
								if (flag8)
								{
									foreach (NhiemVu_YeuCaiVatPhamCLass nhiemVu_YeuCaiVatPhamCLass in nhiemVuClass.CanVatPham)
									{
										this.Write2(fileStream, nhiemVu_YeuCaiVatPhamCLass.VatPham_ID);
										this.Write2(fileStream, nhiemVu_YeuCaiVatPhamCLass.VatPhamSoLuong);
										this.Write2(fileStream, nhiemVu_YeuCaiVatPhamCLass.MAP_ID);
										this.Write2(fileStream, nhiemVu_YeuCaiVatPhamCLass.ToaDoX);
										this.Write2(fileStream, nhiemVu_YeuCaiVatPhamCLass.ToaDoY);
									}
								}
								try
								{
									bool flag9 = nhiemVuClass.String_5.Length > 10;
									bool flag10 = flag9;
									if (flag10)
									{
										while (nhiemVuClass.String_5.LastIndexOf("\r\n") >= nhiemVuClass.String_5.Length - 2)
										{
											nhiemVuClass.String_5 = nhiemVuClass.String_5.Remove(nhiemVuClass.String_5.Length - 2, 2);
										}
									}
									bool flag11 = nhiemVuClass.String_4.Length > 10;
									bool flag12 = flag11;
									if (flag12)
									{
										while (nhiemVuClass.String_4.LastIndexOf("\r\n") >= nhiemVuClass.String_4.Length - 2)
										{
											nhiemVuClass.String_4 = nhiemVuClass.String_4.Remove(nhiemVuClass.String_4.Length - 2, 2);
										}
									}
								}
								catch (Exception ex)
								{
									Form1.WriteLine(2, "SaveYbq.cfgerror-" + ex.Message);
								}
								this.WriteString(fileStream, nhiemVuClass.String_5 + this.string_2);
								this.WriteString(fileStream, nhiemVuClass.string_11);
								this.WriteString(fileStream, nhiemVuClass.string_12);
								this.WriteString(fileStream, nhiemVuClass.string_13);
								this.WriteString(fileStream, nhiemVuClass.string_14);
								this.WriteString(fileStream, nhiemVuClass.String_4 + this.string_2);
								this.WriteString(fileStream, nhiemVuClass.string_7);
								this.WriteString(fileStream, nhiemVuClass.string_8);
								this.WriteString(fileStream, nhiemVuClass.string_9);
								this.WriteString(fileStream, nhiemVuClass.string_10);
								foreach (NhiemVu_GiaiDoanClass nhiemVu_GiaiDoanClass in nhiemVuClass.NhiemVu_GiaiDoan)
								{
									this.WriteString(fileStream, nhiemVu_GiaiDoanClass.NhiemVu_GiaiDoanNoiDung);
									this.Write2(fileStream, nhiemVu_GiaiDoanClass.NpcID);
									this.Write2(fileStream, nhiemVu_GiaiDoanClass.Npc_UnKnow1);
									this.Write2(fileStream, nhiemVu_GiaiDoanClass.NpcMAP_ID);
									this.Write2(fileStream, nhiemVu_GiaiDoanClass.ToaDo_NPCX);
									this.Write2(fileStream, nhiemVu_GiaiDoanClass.ToaDo_NPCY);
									this.Write2(fileStream, nhiemVu_GiaiDoanClass.CanVatPham.Count);
									bool flag13 = nhiemVu_GiaiDoanClass.CanVatPham.Count > 0;
									bool flag14 = flag13;
									if (flag14)
									{
										foreach (NhiemVu_YeuCaiVatPhamCLass nhiemVu_YeuCaiVatPhamCLass2 in nhiemVu_GiaiDoanClass.CanVatPham)
										{
											this.Write2(fileStream, nhiemVu_YeuCaiVatPhamCLass2.VatPham_ID);
											this.Write2(fileStream, nhiemVu_YeuCaiVatPhamCLass2.VatPhamSoLuong);
											this.Write2(fileStream, nhiemVu_YeuCaiVatPhamCLass2.MAP_ID);
											this.Write2(fileStream, nhiemVu_YeuCaiVatPhamCLass2.ToaDoX);
											this.Write2(fileStream, nhiemVu_YeuCaiVatPhamCLass2.ToaDoY);
										}
									}
									this.WriteString(fileStream, nhiemVu_GiaiDoanClass.NhiemVuDieuKienPhuHopNhacNho1);
									this.WriteString(fileStream, nhiemVu_GiaiDoanClass.NhiemVuDieuKienPhuHopNhacNho2);
									this.WriteString(fileStream, nhiemVu_GiaiDoanClass.NhiemVuDieuKienPhuHopNhacNho3);
									this.WriteString(fileStream, nhiemVu_GiaiDoanClass.NhiemVuDieuKienPhuHopNhacNho4);
									this.WriteString(fileStream, nhiemVu_GiaiDoanClass.NhiemVuDieuKienPhuHopNhacNho5);
									this.WriteString(fileStream, nhiemVu_GiaiDoanClass.NhiemVuDieuKienKhongPhuHopNhacNho1);
									this.WriteString(fileStream, nhiemVu_GiaiDoanClass.NhiemVuDieuKienKhongPhuHopNhacNho2);
									this.WriteString(fileStream, nhiemVu_GiaiDoanClass.NhiemVuDieuKienKhongPhuHopNhacNho3);
									this.WriteString(fileStream, nhiemVu_GiaiDoanClass.NhiemVuDieuKienKhongPhuHopNhacNho4);
									this.WriteString(fileStream, nhiemVu_GiaiDoanClass.NhiemVuDieuKienKhongPhuHopNhacNho5);
								}
								this.Write2(fileStream, 0);
								fileStream.WriteByte(this.WriteByte(10));
							}
							else
							{
								Encoding default2 = Encoding.Default;
								string text2 = nhiemVuClass.NhiemVu_GiaiDoan.Count.ToString();
								byte[] array = this.Write(default2.GetBytes(text2));
								fileStream.Write(array, 0, array.Length);
								fileStream.WriteByte(this.WriteByte(10));
							}
						}
					}
				}
			}
			catch (Exception ex2)
			{
				Form1.WriteLine(2, "SaveYbq.cfgerror-" + ex2.Message);
			}
		}

		// Token: 0x06000231 RID: 561 RVA: 0x00014CB4 File Offset: 0x00012EB4
		private void listView_SelectedIndexChanged(object sender, EventArgs e)
		{
			NhiemVuClass nhiemVuClass = null;
			bool flag = this.listView.SelectedItems.Count > 0 && this.NhiemVu.TryGetValue(int.Parse(this.listView.SelectedItems[0].SubItems[0].Text), out nhiemVuClass);
			bool flag2 = flag;
			if (flag2)
			{
				CustomPropertyCollection customPropertyCollection = new CustomPropertyCollection();
				customPropertyCollection.Add(new CustomProperty("NhiemVuID", "NhiemVuID", true, "CoBan", "NhiemVuID", nhiemVuClass));
				customPropertyCollection.Add(new CustomProperty("NhiemVu_Ten", "NhiemVu_Ten", false, "CoBan", "NhiemVu_Ten", nhiemVuClass));
				customPropertyCollection.Add(new CustomProperty("NhiemVuDangCap", "NhiemVuDangCap", false, "CoBan", "NhiemVuDangCap", nhiemVuClass));
				customPropertyCollection.Add(new CustomProperty("NhiemVu拒绝NhacNho1", "NhiemVu拒绝NhacNho1", false, "CoBan", "拒绝接受NhiemVu后的NhacNho", nhiemVuClass, typeof(MultilineStringEditor)));
				customPropertyCollection.Add(new CustomProperty("NhiemVu拒绝NhacNho2", "NhiemVu拒绝NhacNho2", false, "CoBan", "拒绝接受NhiemVu后的NhacNho", nhiemVuClass, typeof(MultilineStringEditor)));
				customPropertyCollection.Add(new CustomProperty("NhiemVu接受NhacNho1", "NhiemVu接受NhacNho1", false, "CoBan", "接受NhiemVu后的NhacNho", nhiemVuClass, typeof(MultilineStringEditor)));
				customPropertyCollection.Add(new CustomProperty("NhiemVu接受NhacNho2", "NhiemVu接受NhacNho2", false, "CoBan", "接受NhiemVu后的NhacNho", nhiemVuClass, typeof(MultilineStringEditor)));
				customPropertyCollection.Add(new CustomProperty("NpcID", "NpcID", false, "Npc", "NpcID", nhiemVuClass));
				customPropertyCollection.Add(new CustomProperty("ToaDo_NPC", "ToaDo_NPC", false, "Npc", "ToaDo_NPC", nhiemVuClass, true));
				customPropertyCollection.Add(new CustomProperty("PhanThuongVatPham列表", "PhanThuongVatPham", false, "PhanThuongVatPham", "PhanThuongVatPham", nhiemVuClass, typeof(MyPhanThuongVatPhamCollectionEditor)));
				customPropertyCollection.Add(new CustomProperty("CanVatPham列表", "CanVatPham", false, "CanVatPham", "CanVatPham", nhiemVuClass, typeof(MyCanVatPhamCollectionEditor)));
				customPropertyCollection.Add(new CustomProperty("不符合内容", "NhiemVu欢迎拒绝NhacNho1", false, "NhiemVu内容", "打开NhiemVu后DieuKienKhongPhuHop的NhacNho内容", nhiemVuClass, typeof(MultilineStringEditor)));
				customPropertyCollection.Add(new CustomProperty("符合内容", "NhiemVu欢迎接受NhacNho1", false, "NhiemVu内容", "打开NhiemVu后DieuKienPhuHop的NhacNho内容", nhiemVuClass, typeof(MultilineStringEditor)));
				customPropertyCollection.Add(new CustomProperty("GiaiDoanSoLuong", "NhiemVuGiaiDoan_SoLuong", false, "NhiemVu_GiaiDoan", "NhiemVu_GiaiDoan总SoLuong=GiaiDoan列表的SoLuong+1", nhiemVuClass));
				customPropertyCollection.Add(new CustomProperty("GiaiDoan列表", "NhiemVu_GiaiDoan", false, "NhiemVu_GiaiDoan", "NhiemVu_GiaiDoan列表", nhiemVuClass, typeof(MyNhiemVu_GiaiDoanCollectionEditor)));
				this.propertyGrid1.SelectedObject = customPropertyCollection;
			}
		}

		// Token: 0x06000232 RID: 562 RVA: 0x00014F84 File Offset: 0x00013184
		private string getnpcname(int NpcWordId)
		{
			string empty = string.Empty;
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("select FLD_PID, FLD_NAME from [TBL_XWWL_NPC] where FLD_PID={0}", NpcWordId), "PublicDb");
			bool flag = dbtoDataTable.Rows.Count > 0 && int.Parse(dbtoDataTable.Rows[0]["FLD_PID"].ToString()) == NpcWordId;
			bool flag2 = flag;
			string text;
			if (flag2)
			{
				text = (string)dbtoDataTable.Rows[0]["FLD_NAME"];
			}
			else
			{
				dbtoDataTable.Dispose();
				text = empty;
			}
			return text;
		}

		// Token: 0x06000233 RID: 563 RVA: 0x00015024 File Offset: 0x00013224
		private void 编辑NhiemVuToolStripMenuItem_Click(object sender, EventArgs e)
		{
			bool flag = this.listView.SelectedItems.Count != 0;
			bool flag2 = flag;
			if (flag2)
			{
				int num = int.Parse(this.listView.FocusedItem.SubItems[0].Text);
				X_Nhiem_Vu_Loai x_Nhiem_Vu_Loai;
				bool flag3 = !World.NhiemVulist.TryGetValue(num, out x_Nhiem_Vu_Loai);
				bool flag4 = flag3;
				if (flag4)
				{
					MessageBox.Show("SoLieu库中不存在此NhiemVuSoLieu,请先入库!");
				}
			}
		}

		// Token: 0x06000234 RID: 564 RVA: 0x00015024 File Offset: 0x00013224
		private void listView_DoubleClick(object sender, EventArgs e)
		{
			bool flag = this.listView.SelectedItems.Count != 0;
			bool flag2 = flag;
			if (flag2)
			{
				int num = int.Parse(this.listView.FocusedItem.SubItems[0].Text);
				X_Nhiem_Vu_Loai x_Nhiem_Vu_Loai;
				bool flag3 = !World.NhiemVulist.TryGetValue(num, out x_Nhiem_Vu_Loai);
				bool flag4 = flag3;
				if (flag4)
				{
					MessageBox.Show("SoLieu库中不存在此NhiemVuSoLieu,请先入库!");
				}
			}
		}

		// Token: 0x06000235 RID: 565 RVA: 0x00015098 File Offset: 0x00013298
		private void 入库ToolStripMenuItem_Click(object sender, EventArgs e)
		{
			foreach (NhiemVuClass nhiemVuClass in this.NhiemVu.Values)
			{
				bool flag = nhiemVuClass.NhiemVuID != 9751;
				bool flag2 = flag;
				if (flag2)
				{
					byte[] array = new byte[6];
					byte[] array2 = new byte[nhiemVuClass.NhiemVu_GiaiDoan.Count * 530];
					global::System.Buffer.BlockCopy(BitConverter.GetBytes(nhiemVuClass.NhiemVuID), 0, array, 0, 2);
					global::System.Buffer.BlockCopy(BitConverter.GetBytes(nhiemVuClass.NpcID), 0, array, 2, 2);
					global::System.Buffer.BlockCopy(BitConverter.GetBytes(nhiemVuClass.NhiemVu_GiaiDoan.Count), 0, array, 4, 2);
					string text = this.getnpcname(nhiemVuClass.NpcID);
					bool flag3 = text == string.Empty;
					bool flag4 = flag3;
					if (flag4)
					{
						text = "热血江湖";
					}
					string[] array3 = new string[13];
					for (int i = 0; i < 13; i++)
					{
						array3[i] = "NULL";
					}
					string text2 = "NULL";
					string text3 = "NULL";
					bool flag5 = nhiemVuClass.PhanThuongVatPham.Count > 0;
					bool flag6 = flag5;
					if (flag6)
					{
						text2 = string.Empty;
						foreach (GClass22 gclass in nhiemVuClass.PhanThuongVatPham)
						{
							text2 = string.Concat(new object[] { text2, gclass.VatPham_ID, ";", gclass.VatPhamSoLuong, ";0|" });
						}
					}
					bool flag7 = text2 != "NULL";
					bool flag8 = flag7;
					if (flag8)
					{
						text2.Remove(text2.LastIndexOf("|"), 1);
					}
					bool flag9 = nhiemVuClass.CanVatPham.Count > 0;
					bool flag10 = flag9;
					if (flag10)
					{
						text3 = string.Empty;
						foreach (NhiemVu_YeuCaiVatPhamCLass nhiemVu_YeuCaiVatPhamCLass in nhiemVuClass.CanVatPham)
						{
							text3 = string.Concat(new object[] { text3, nhiemVu_YeuCaiVatPhamCLass.VatPham_ID, ",", nhiemVu_YeuCaiVatPhamCLass.VatPhamSoLuong, ",0;" });
						}
					}
					bool flag11 = text3 != "NULL";
					bool flag12 = flag11;
					if (flag12)
					{
						text3.Remove(text3.LastIndexOf(";"), 1);
					}
					bool flag13 = nhiemVuClass.NhiemVuID != 311;
					bool flag14 = flag13;
					if (flag14)
					{
						int nhiemVuID = nhiemVuClass.NhiemVuID;
					}
					bool flag15 = nhiemVuClass.NhiemVu_GiaiDoan.Count > 1;
					bool flag16 = flag15;
					if (flag16)
					{
						for (int j = 1; j < nhiemVuClass.NhiemVu_GiaiDoan.Count + 1; j++)
						{
							global::System.Buffer.BlockCopy(BitConverter.GetBytes(j), 0, array2, (j - 1) * 530, 2);
							global::System.Buffer.BlockCopy(BitConverter.GetBytes(nhiemVuClass.NhiemVu_GiaiDoan[j - 1].NpcID), 0, array2, (j - 1) * 530 + 2, 2);
							global::System.Buffer.BlockCopy(BitConverter.GetBytes(20), 0, array2, (j - 1) * 530 + 4, 2);
							bool flag17 = j == 1;
							bool flag18 = flag17;
							if (flag18)
							{
								bool flag19 = nhiemVuClass.CanVatPham.Count > 0;
								bool flag20 = flag19;
								if (flag20)
								{
									int num = 0;
									foreach (NhiemVu_YeuCaiVatPhamCLass nhiemVu_YeuCaiVatPhamCLass2 in nhiemVuClass.CanVatPham)
									{
										global::System.Buffer.BlockCopy(BitConverter.GetBytes(nhiemVu_YeuCaiVatPhamCLass2.VatPham_ID), 0, array2, 10 + num * 12, 4);
										global::System.Buffer.BlockCopy(BitConverter.GetBytes(nhiemVu_YeuCaiVatPhamCLass2.VatPhamSoLuong), 0, array2, 14 + num * 12, 2);
										global::System.Buffer.BlockCopy(BitConverter.GetBytes(nhiemVu_YeuCaiVatPhamCLass2.VatPhamSoLuong), 0, array2, 16 + num * 12, 2);
										num++;
									}
								}
								else
								{
									bool flag21 = nhiemVuClass.NhiemVu_GiaiDoan[j - 1].CanVatPham.Count > 0;
									bool flag22 = flag21;
									if (flag22)
									{
										int num2 = 0;
										foreach (NhiemVu_YeuCaiVatPhamCLass nhiemVu_YeuCaiVatPhamCLass3 in nhiemVuClass.NhiemVu_GiaiDoan[j - 1].CanVatPham)
										{
											global::System.Buffer.BlockCopy(BitConverter.GetBytes(nhiemVu_YeuCaiVatPhamCLass3.VatPham_ID), 0, array2, 10 + num2 * 12, 4);
											global::System.Buffer.BlockCopy(BitConverter.GetBytes(nhiemVu_YeuCaiVatPhamCLass3.VatPhamSoLuong), 0, array2, 14 + num2 * 12, 2);
											global::System.Buffer.BlockCopy(BitConverter.GetBytes(nhiemVu_YeuCaiVatPhamCLass3.VatPhamSoLuong), 0, array2, 16 + num2 * 12, 2);
											num2++;
										}
									}
								}
							}
							else
							{
								bool flag23 = nhiemVuClass.NhiemVu_GiaiDoan[j - 1].CanVatPham.Count > 0;
								bool flag24 = flag23;
								if (flag24)
								{
									int num3 = 0;
									foreach (NhiemVu_YeuCaiVatPhamCLass nhiemVu_YeuCaiVatPhamCLass4 in nhiemVuClass.NhiemVu_GiaiDoan[j - 1].CanVatPham)
									{
										global::System.Buffer.BlockCopy(BitConverter.GetBytes(nhiemVu_YeuCaiVatPhamCLass4.VatPham_ID), 0, array2, (j - 1) * 530 + 6 + 4 + num3 * 12, 4);
										global::System.Buffer.BlockCopy(BitConverter.GetBytes(nhiemVu_YeuCaiVatPhamCLass4.VatPhamSoLuong), 0, array2, (j - 1) * 530 + 6 + 4 + 4 + num3 * 12, 2);
										global::System.Buffer.BlockCopy(BitConverter.GetBytes(nhiemVu_YeuCaiVatPhamCLass4.VatPhamSoLuong), 0, array2, (j - 1) * 530 + 6 + 4 + 4 + 2 + num3 * 12, 2);
										num3++;
									}
								}
							}
							bool flag25 = j == nhiemVuClass.NhiemVu_GiaiDoan.Count && nhiemVuClass.PhanThuongVatPham.Count > 0;
							bool flag26 = flag25;
							if (flag26)
							{
								int num4 = 0;
								foreach (GClass22 gclass2 in nhiemVuClass.PhanThuongVatPham)
								{
									global::System.Buffer.BlockCopy(BitConverter.GetBytes(gclass2.VatPham_ID), 0, array2, 126 + num4 * 8 + (j - 1) * 530, 4);
									global::System.Buffer.BlockCopy(BitConverter.GetBytes(gclass2.VatPhamSoLuong), 0, array2, 126 + (num4 * 8 + 4) + (j - 1) * 530, 4);
									num4++;
								}
							}
							byte[] bytes = Encoding.Default.GetBytes(this.getnpcname(nhiemVuClass.NhiemVu_GiaiDoan[j - 1].NpcID));
							global::System.Buffer.BlockCopy(bytes, 0, array2, (j - 1) * 530 + 206, bytes.Length);
							global::System.Buffer.BlockCopy(BitConverter.GetBytes(nhiemVuClass.NhiemVu_GiaiDoan[j - 1].NpcMAP_ID), 0, array2, (j - 1) * 530 + 220, 2);
							global::System.Buffer.BlockCopy(BitConverter.GetBytes(nhiemVuClass.NhiemVu_GiaiDoan[j - 1].ToaDo_NPCX), 0, array2, (j - 1) * 530 + 222, 4);
							global::System.Buffer.BlockCopy(BitConverter.GetBytes(nhiemVuClass.NhiemVu_GiaiDoan[j - 1].ToaDo_NPCY), 0, array2, (j - 1) * 530 + 226, 4);
							byte[] bytes2 = Encoding.Default.GetBytes(nhiemVuClass.NhiemVu_GiaiDoan[j - 1].NhiemVu_GiaiDoanNoiDung);
							global::System.Buffer.BlockCopy(bytes2, 0, array2, (j - 1) * 530 + 230, bytes2.Length);
						}
					}
					else
					{
						bool flag27 = nhiemVuClass.NhiemVu_GiaiDoan.Count == 0;
						bool flag28 = flag27;
						if (flag28)
						{
							array2 = new byte[530];
							array = new byte[6];
							global::System.Buffer.BlockCopy(BitConverter.GetBytes(nhiemVuClass.NhiemVuID), 0, array, 0, 2);
							global::System.Buffer.BlockCopy(BitConverter.GetBytes(nhiemVuClass.NpcID), 0, array, 2, 2);
							global::System.Buffer.BlockCopy(BitConverter.GetBytes(0), 0, array, 4, 2);
							global::System.Buffer.BlockCopy(BitConverter.GetBytes(0), 0, array2, 0, 2);
							global::System.Buffer.BlockCopy(BitConverter.GetBytes(nhiemVuClass.NpcID), 0, array2, 2, 2);
							global::System.Buffer.BlockCopy(BitConverter.GetBytes(0), 0, array2, 4, 2);
							byte[] bytes3 = Encoding.Default.GetBytes(text);
							global::System.Buffer.BlockCopy(bytes3, 0, array2, 206, bytes3.Length);
							global::System.Buffer.BlockCopy(BitConverter.GetBytes(nhiemVuClass.ToaDo_NPC.BanDoId), 0, array2, 220, 2);
							global::System.Buffer.BlockCopy(BitConverter.GetBytes(nhiemVuClass.ToaDo_NPC.ToaDoX), 0, array2, 222, 4);
							global::System.Buffer.BlockCopy(BitConverter.GetBytes(nhiemVuClass.ToaDo_NPC.ToaDoY), 0, array2, 226, 4);
							byte[] bytes4 = Encoding.Default.GetBytes(nhiemVuClass.NhiemVu_Ten);
							global::System.Buffer.BlockCopy(bytes4, 0, array2, 230, bytes4.Length);
						}
						else
						{
							global::System.Buffer.BlockCopy(BitConverter.GetBytes(1), 0, array2, 0, 2);
							global::System.Buffer.BlockCopy(BitConverter.GetBytes(nhiemVuClass.NhiemVu_GiaiDoan[0].NpcID), 0, array2, 2, 2);
							global::System.Buffer.BlockCopy(BitConverter.GetBytes(20), 0, array2, 4, 2);
							bool flag29 = nhiemVuClass.CanVatPham.Count > 0;
							bool flag30 = flag29;
							if (flag30)
							{
								int num5 = 0;
								foreach (NhiemVu_YeuCaiVatPhamCLass nhiemVu_YeuCaiVatPhamCLass5 in nhiemVuClass.CanVatPham)
								{
									global::System.Buffer.BlockCopy(BitConverter.GetBytes(nhiemVu_YeuCaiVatPhamCLass5.VatPham_ID), 0, array2, 10 + num5 * 12, 4);
									global::System.Buffer.BlockCopy(BitConverter.GetBytes(nhiemVu_YeuCaiVatPhamCLass5.VatPhamSoLuong), 0, array2, 14 + num5 * 12, 2);
									global::System.Buffer.BlockCopy(BitConverter.GetBytes(nhiemVu_YeuCaiVatPhamCLass5.VatPhamSoLuong), 0, array2, 16 + num5 * 12, 2);
									num5++;
								}
							}
							bool flag31 = nhiemVuClass.PhanThuongVatPham.Count > 0;
							bool flag32 = flag31;
							if (flag32)
							{
								int num6 = 0;
								foreach (GClass22 gclass3 in nhiemVuClass.PhanThuongVatPham)
								{
									global::System.Buffer.BlockCopy(BitConverter.GetBytes(gclass3.VatPham_ID), 0, array2, 126 + num6 * 8, 4);
									global::System.Buffer.BlockCopy(BitConverter.GetBytes(gclass3.VatPhamSoLuong), 0, array2, 126 + (num6 * 8 + 4), 4);
									num6++;
								}
							}
							this.getnpcname(nhiemVuClass.NhiemVu_GiaiDoan[0].NpcID);
							byte[] bytes5 = Encoding.Default.GetBytes(this.getnpcname(nhiemVuClass.NhiemVu_GiaiDoan[0].NpcID));
							global::System.Buffer.BlockCopy(bytes5, 0, array2, 206, bytes5.Length);
							global::System.Buffer.BlockCopy(BitConverter.GetBytes(nhiemVuClass.NhiemVu_GiaiDoan[0].NpcMAP_ID), 0, array2, 220, 2);
							global::System.Buffer.BlockCopy(BitConverter.GetBytes(nhiemVuClass.NhiemVu_GiaiDoan[0].ToaDo_NPCX), 0, array2, 222, 4);
							global::System.Buffer.BlockCopy(BitConverter.GetBytes(nhiemVuClass.NhiemVu_GiaiDoan[0].ToaDo_NPCY), 0, array2, 226, 4);
							byte[] bytes6 = Encoding.Default.GetBytes(nhiemVuClass.NhiemVu_GiaiDoan[0].NhiemVu_GiaiDoanNoiDung);
							bool flag33 = bytes6.Length > 200;
							bool flag34 = flag33;
							if (flag34)
							{
								global::System.Buffer.BlockCopy(bytes6, 0, array2, 230, 200);
							}
							else
							{
								global::System.Buffer.BlockCopy(bytes6, 0, array2, 230, bytes6.Length);
							}
						}
					}
					byte[] array4 = new byte[array.Length + array2.Length];
					global::System.Buffer.BlockCopy(array, 0, array4, 0, array.Length);
					global::System.Buffer.BlockCopy(array2, 0, array4, 6, array2.Length);
				}
			}
		}

		// Token: 0x040000D5 RID: 213
		private byte[] byte_1A24628 = new byte[256];

		// Token: 0x040000D6 RID: 214
		private Dictionary<int, NhiemVuClass> NhiemVu = new Dictionary<int, NhiemVuClass>();

		// Token: 0x040000D7 RID: 215
		private string string_0 = string.Empty;

		// Token: 0x040000D8 RID: 216
		private string string_1 = string.Empty;

		// Token: 0x040000D9 RID: 217
		private string string_2 = "\r\n\r\n购买最新5.0服务端支持LUA游戏Script\r\n自定义NhiemVu系统,功能齐全.\r\n请联系QQ：1146341013";
	}
}
