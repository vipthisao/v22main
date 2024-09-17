using System;
using System.Collections.Generic;
using System.Timers;
using RxjhServer.HelperTools;

namespace RxjhServer
{
	// Token: 0x0200012B RID: 299
	public class X_To_Doi_Class : IDisposable
	{
		// Token: 0x060018E5 RID: 6373 RVA: 0x001FBA48 File Offset: 0x001F9C48
		public X_To_Doi_Class(Players DoiTruong_)
		{
			this.AutomaticDisplay = new Timer(3000.0);
			this.AutomaticDisplay.Elapsed += this.AutomaticDisplayEvent;
			this.AutomaticDisplay.AutoReset = true;
			this.DoiTruongTen = DoiTruong_.UserName;
			this.DoiTruong = DoiTruong_;
			this.PT_NguoiChoi = new ThreadSafeDictionary<int, Players>();
			this.PT_NguoiChoi.Add(DoiTruong_.CharacterFullServerID, DoiTruong_);
			this.PhanBoHienTai = 0;
			this.DaoCuQuyTac_PhanPhoi = 2;
			this.RedPackage = false;
			this.RedPackageThoiGian = 0;
			this.DoiNguDangCap = DoiTruong_.Player_Level;
			this.PT_NguoiChoi_Da_OffLine = new ThreadSafeDictionary<string, X_Nguoi_Choi_Ngoai_Tuyen>();
		}

		// Token: 0x060018E6 RID: 6374 RVA: 0x00053F44 File Offset: 0x00052144
		~X_To_Doi_Class()
		{
		}

		// Token: 0x060018E7 RID: 6375 RVA: 0x001FBB08 File Offset: 0x001F9D08
		public Players ThanhVien_DatDuoc_TuongUng(int key)
		{
			try
			{
				int num = 0;
				foreach (Players players in this.PT_NguoiChoi.Values)
				{
					bool flag = key == num;
					if (flag)
					{
						return players;
					}
					num++;
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "获取对应NguoiChoi   error!" + ex.Message);
			}
			return null;
		}

		// Token: 0x060018E8 RID: 6376 RVA: 0x001FBBA4 File Offset: 0x001F9DA4
		public void Dispose()
		{
			try
			{
				bool flag = this.PT_NguoiChoi_Da_OffLine != null;
				if (flag)
				{
					this.PT_NguoiChoi_Da_OffLine.Clear();
				}
				X_To_Doi_Class x_To_Doi_Class;
				bool flag2 = World.WPT.TryGetValue(this.TeamID, out x_To_Doi_Class);
				if (flag2)
				{
					World.WPT.Remove(this.TeamID);
				}
				bool flag3 = this.PT_NguoiChoi != null;
				if (flag3)
				{
					foreach (Players players in this.PT_NguoiChoi.Values)
					{
						players.DisbandTeamTips();
						players.TeamID = 0;
						players.TeamingStage = 0;
						players.CoupleInTeam = false;
					}
				}
				bool flag4 = this.PT_NguoiChoi != null;
				if (flag4)
				{
					this.PT_NguoiChoi.Clear();
				}
				bool flag5 = this.AutomaticDisplay != null;
				if (flag5)
				{
					this.AutomaticDisplay.Enabled = false;
					this.AutomaticDisplay.Close();
					this.AutomaticDisplay.Dispose();
					this.AutomaticDisplay = null;
				}
				this.Moi_NguoiChoi = null;
				this.tem = null;
				this.DoiNguDangCap = 0;
				this.RedPackage = false;
				this.RedPackageThoiGian = 0;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "PT类   Dispose   error!" + ex.Message);
			}
			finally
			{
				bool flag6 = this.tem != null;
				if (flag6)
				{
					this.tem.Clear();
					this.tem = null;
				}
				bool flag7 = this.PT_NguoiChoi != null;
				if (flag7)
				{
					this.PT_NguoiChoi.Dispose();
					this.PT_NguoiChoi = null;
				}
				bool flag8 = this.PT_NguoiChoi_Da_OffLine != null;
				if (flag8)
				{
					this.PT_NguoiChoi_Da_OffLine.Dispose();
					this.PT_NguoiChoi_Da_OffLine = null;
				}
				bool flag9 = World.WPT.ContainsKey(this.TeamID);
				if (flag9)
				{
					World.WPT.Remove(this.TeamID);
				}
				bool flag10 = this.AutomaticDisplay != null;
				if (flag10)
				{
					this.AutomaticDisplay.Enabled = false;
					this.AutomaticDisplay.Close();
					this.AutomaticDisplay.Dispose();
					this.AutomaticDisplay = null;
				}
				this.Moi_NguoiChoi = null;
				this.DoiNguDangCap = 0;
				this.RedPackage = false;
				this.RedPackageThoiGian = 0;
			}
		}

		// Token: 0x060018E9 RID: 6377 RVA: 0x001FBE40 File Offset: 0x001FA040
		private void AutomaticDisplayEvent(object sender, ElapsedEventArgs e)
		{
			try
			{
				bool flag = this.PT_NguoiChoi != null && this.PT_NguoiChoi.Count <= 1;
				if (flag)
				{
					this.Dispose();
				}
				else
				{
					this.GuiLoiMoi_PT_DemSoLuong++;
					bool flag2 = this.GuiLoiMoi_PT_DemSoLuong >= 15;
					if (flag2)
					{
						this.GuiLoiMoi_PT_DemSoLuong = 0;
						bool flag3 = this.PT_NguoiChoi_Da_OffLine != null && this.PT_NguoiChoi_Da_OffLine.Count > 0;
						if (flag3)
						{
							List<string> list = new List<string>();
							foreach (X_Nguoi_Choi_Ngoai_Tuyen x_Nguoi_Choi_Ngoai_Tuyen in this.PT_NguoiChoi_Da_OffLine.Values)
							{
								Players players = World.KiemTra_Ten_NguoiChoi(x_Nguoi_Choi_Ngoai_Tuyen.UserName);
								bool flag4 = players != null;
								if (flag4)
								{
									bool flag5 = x_Nguoi_Choi_Ngoai_Tuyen.TeamID == this.TeamID;
									if (flag5)
									{
										bool flag6 = this.DoiTruong.FindPlayers(1000, players);
										if (flag6)
										{
											bool flag7 = players.TeamingStage == 0 && this.PT_NguoiChoi.Count < 8 && players.TeamID == 0;
											if (flag7)
											{
												byte[] array = Converter.hexStringToByte("AA5528002C0130000600010001002D010000000000000000000000000000000000000000000000000000000055AA");
												Buffer.BlockCopy(Buffer.GetBytes(this.DoiTruong.CharacterFullServerID), 0, array, 4, 2);
												Buffer.BlockCopy(Buffer.GetBytes(players.CharacterFullServerID), 0, array, 14, 2);
												this.DoiTruong.SendTeam(array, array.Length);
											}
											else
											{
												bool flag8 = players.TeamingStage == 1;
												if (flag8)
												{
													byte[] array2 = Converter.hexStringToByte("AA5512002C013200040001002C01000000000000000055AA");
													Buffer.BlockCopy(Buffer.GetBytes(this.DoiTruong.CharacterFullServerID), 0, array2, 4, 2);
													Buffer.BlockCopy(Buffer.GetBytes(this.DoiTruong.CharacterFullServerID), 0, array2, 12, 2);
													this.DoiTruong.ICancelTheTeam(array2, array2.Length);
												}
												else
												{
													bool flag9 = players.TeamingStage == 2 && !list.Contains(players.Userid);
													if (flag9)
													{
														list.Add(players.Userid);
													}
												}
											}
										}
									}
									else
									{
										bool flag10 = !list.Contains(players.Userid);
										if (flag10)
										{
											list.Add(players.Userid);
										}
									}
								}
							}
							bool flag11 = list.Count > 0;
							if (flag11)
							{
								foreach (string text in list)
								{
									X_Nguoi_Choi_Ngoai_Tuyen x_Nguoi_Choi_Ngoai_Tuyen2;
									bool flag12 = this.PT_NguoiChoi_Da_OffLine.TryGetValue(text, out x_Nguoi_Choi_Ngoai_Tuyen2);
									if (flag12)
									{
										this.PT_NguoiChoi_Da_OffLine.Remove(text);
									}
								}
							}
							list.Clear();
						}
					}
					bool redPackage = this.RedPackage;
					if (redPackage)
					{
						this.RedPackageThoiGian -= 3000;
						bool flag13 = this.RedPackageThoiGian <= 0;
						if (flag13)
						{
							this.RedPackage = false;
							this.RedPackageThoiGian = 0;
						}
					}
					else
					{
						this.RedPackage = false;
						this.RedPackageThoiGian = 0;
					}
					bool flag14 = this.PT_NguoiChoi != null;
					if (flag14)
					{
						foreach (Players players2 in this.PT_NguoiChoi.Values)
						{
							Players players3;
							bool flag15 = World.allConnectedChars.TryGetValue(players2.CharacterFullServerID, out players3);
							if (flag15)
							{
								players2.ShowPlayers();
								bool flag16 = this.RedPackage && this.RedPackageThoiGian > 0;
								if (flag16)
								{
									bool flag17 = players2.AppendStatusList != null && !players2.GetAddState(1000000050);
									if (flag17)
									{
										X_Them_Vao_Trang_Thai_Loai x_Them_Vao_Trang_Thai_Loai = new X_Them_Vao_Trang_Thai_Loai(players2, this.RedPackageThoiGian, 1000000050, 0, 0);
										players2.AppendStatusList.Add(x_Them_Vao_Trang_Thai_Loai.FLD_PID, x_Them_Vao_Trang_Thai_Loai);
										players2.StatusEffect(Buffer.GetBytes(1000000050), 1, this.RedPackageThoiGian);
									}
								}
								else
								{
									bool flag18 = players2.AppendStatusList != null && players2.GetAddState(1000000050);
									if (flag18)
									{
										players2.AppendStatusList[1000000050].ThoiGianKetThucSuKien(0);
									}
								}
							}
							else
							{
								bool flag19 = this.tem != null && !this.tem.Contains(players2);
								if (flag19)
								{
									this.tem.Add(players2);
								}
							}
						}
					}
					bool flag20 = this.tem != null;
					if (flag20)
					{
						foreach (Players players4 in this.tem)
						{
							Players players5;
							bool flag21 = this.PT_NguoiChoi != null && this.PT_NguoiChoi.TryGetValue(players4.CharacterFullServerID, out players5);
							if (flag21)
							{
								this.PT_NguoiChoi.Remove(players4.CharacterFullServerID);
								players4.TeamID = 0;
								players4.TeamingStage = 0;
							}
						}
					}
					bool flag22 = this.tem.Count > 0;
					if (flag22)
					{
						this.tem.Clear();
					}
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "PT类   AutomaticDisplayEvent   error!" + ex.Message);
			}
		}

		// Token: 0x060018EA RID: 6378 RVA: 0x001FC428 File Offset: 0x001FA628
		public void method_0(Players players_0, Players players_1)
		{
			try
			{
				this.DoiTruongTen = players_1.UserName;
				this.DoiTruong = players_1;
				foreach (Players players in this.PT_NguoiChoi.Values)
				{
					players.TipsForAppointmentOfCaptain(players_0, players_1);
					players.ShowPlayers();
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "PT类   委任DoiTruong   error!" + ex.Message);
			}
		}

		// Token: 0x060018EB RID: 6379 RVA: 0x001FC4C8 File Offset: 0x001FA6C8
		public void ThamGiaThanhVienNhom_NhacNho(Players NguoiChoi)
		{
			try
			{
				bool flag = NguoiChoi.FLD_Couple.Length != 0;
				if (flag)
				{
					foreach (Players players in this.PT_NguoiChoi.Values)
					{
						bool flag2 = players.UserName == NguoiChoi.FLD_Couple;
						if (flag2)
						{
							NguoiChoi.CoupleInTeam = true;
							players.CoupleInTeam = true;
							break;
						}
					}
				}
				foreach (Players players2 in this.PT_NguoiChoi.Values)
				{
					bool flag3 = NguoiChoi != players2;
					if (flag3)
					{
						players2.TipsForJoiningATeam(NguoiChoi);
						NguoiChoi.TipsForJoiningATeam(players2);
					}
					players2.ShowPlayers();
				}
				bool flag4 = this.PT_NguoiChoi.Count >= 2;
				if (flag4)
				{
					this.AutomaticDisplay.Enabled = true;
				}
				X_Nguoi_Choi_Ngoai_Tuyen x_Nguoi_Choi_Ngoai_Tuyen;
				bool flag5 = this.PT_NguoiChoi_Da_OffLine.TryGetValue(NguoiChoi.Userid, out x_Nguoi_Choi_Ngoai_Tuyen);
				if (flag5)
				{
					this.PT_NguoiChoi_Da_OffLine.Remove(NguoiChoi.Userid);
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "PT类   ThamGiaThanhVienNhom_NhacNho    error!" + ex.Message);
			}
		}

		// Token: 0x060018EC RID: 6380 RVA: 0x001FC668 File Offset: 0x001FA868
		public void DangXuat(Players NguoiChoi, int Exit_ID)
		{
			int num = 0;
			try
			{
				Players players;
				bool flag = this.PT_NguoiChoi != null && this.PT_NguoiChoi.TryGetValue(NguoiChoi.CharacterFullServerID, out players);
				if (flag)
				{
					this.PT_NguoiChoi.Remove(NguoiChoi.CharacterFullServerID);
					X_Nguoi_Choi_Ngoai_Tuyen x_Nguoi_Choi_Ngoai_Tuyen;
					bool flag2 = Exit_ID == 1 && this.PT_NguoiChoi.Count >= 2 && !this.PT_NguoiChoi_Da_OffLine.TryGetValue(NguoiChoi.Userid, out x_Nguoi_Choi_Ngoai_Tuyen);
					if (flag2)
					{
						this.PT_NguoiChoi_Da_OffLine.Add(NguoiChoi.Userid, new X_Nguoi_Choi_Ngoai_Tuyen
						{
							TeamID = NguoiChoi.TeamID,
							UserName = NguoiChoi.UserName
						});
					}
				}
				bool addState = NguoiChoi.GetAddState(1000000050);
				if (addState)
				{
					NguoiChoi.AppendStatusList[1000000050].ThoiGianKetThucSuKien(0);
				}
				num = 1;
				bool flag3 = NguoiChoi.FLD_Couple.Length != 0;
				if (flag3)
				{
					NguoiChoi.CoupleInTeam = false;
					num = 3;
					bool flag4 = this.PT_NguoiChoi != null;
					if (flag4)
					{
						foreach (Players players2 in this.PT_NguoiChoi.Values)
						{
							num = 4;
							bool flag5 = players2.UserName == NguoiChoi.FLD_Couple;
							if (flag5)
							{
								num = 5;
								players2.CoupleInTeam = false;
								num = 6;
								break;
							}
						}
					}
				}
				num = 7;
				bool flag6 = this.PT_NguoiChoi != null && this.PT_NguoiChoi.Count >= 2;
				if (flag6)
				{
					num = 8;
					bool flag7 = !Buffer.IsEquals(this.DoiTruongTen, NguoiChoi.UserName);
					if (flag7)
					{
						using (IEnumerator<Players> enumerator2 = this.PT_NguoiChoi.Values.GetEnumerator())
						{
							while (enumerator2.MoveNext())
							{
								Players players3 = enumerator2.Current;
								num = 9;
								players3.TipsForLeavingTeam(NguoiChoi);
								num = 10;
								players3.ShowPlayers();
								num = 11;
							}
							goto IL_268;
						}
					}
					bool flag8 = true;
					using (IEnumerator<Players> enumerator3 = this.PT_NguoiChoi.Values.GetEnumerator())
					{
						while (enumerator3.MoveNext())
						{
							Players players4 = enumerator3.Current;
							bool flag9 = flag8;
							if (flag9)
							{
								num = 12;
								this.method_0(NguoiChoi, players4);
								flag8 = false;
							}
							num = 15;
							players4.TipsForLeavingTeam(NguoiChoi);
							num = 16;
						}
						goto IL_268;
					}
				}
				num = 17;
				this.Dispose();
				IL_268:
				num = 18;
				NguoiChoi.ILeaveTheTeamPrompt();
				num = 19;
				NguoiChoi.TeamID = 0;
				num = 20;
				NguoiChoi.TeamingStage = 0;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, string.Concat(new object[] { "PT类   退出   error!", num, "|", ex.Message }));
				logo.FileBugTxtLog(string.Concat(new object[] { "PT类   退出   error!", num, "|", ex.Message }));
			}
			finally
			{
				NguoiChoi.TeamID = 0;
				NguoiChoi.TeamingStage = 0;
			}
		}

		// Token: 0x0400134F RID: 4943
		public List<Players> tem = new List<Players>();

		// Token: 0x04001350 RID: 4944
		public ThreadSafeDictionary<int, Players> PT_NguoiChoi;

		// Token: 0x04001351 RID: 4945
		private ThreadSafeDictionary<string, X_Nguoi_Choi_Ngoai_Tuyen> PT_NguoiChoi_Da_OffLine;

		// Token: 0x04001352 RID: 4946
		public string DoiTruongTen;

		// Token: 0x04001353 RID: 4947
		public int TeamID;

		// Token: 0x04001354 RID: 4948
		public Players Moi_NguoiChoi;

		// Token: 0x04001355 RID: 4949
		public Players DoiTruong;

		// Token: 0x04001356 RID: 4950
		public int DoiNguDangCap;

		// Token: 0x04001357 RID: 4951
		public bool RedPackage;

		// Token: 0x04001358 RID: 4952
		public int RedPackageThoiGian;

		// Token: 0x04001359 RID: 4953
		public int DaoCuQuyTac_PhanPhoi;

		// Token: 0x0400135A RID: 4954
		public int PhanBoHienTai;

		// Token: 0x0400135B RID: 4955
		public Timer AutomaticDisplay;

		// Token: 0x0400135C RID: 4956
		private int GuiLoiMoi_PT_DemSoLuong;
	}
}
