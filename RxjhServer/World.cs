using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Timers;
using System.Windows.Forms;
using DNGuard;
using Newtonsoft.Json;
using RxjhServer.DbClss;
using RxjhServer.HelperTools;
using RxjhServer.Network;

namespace RxjhServer
{
	// Token: 0x020000E4 RID: 228
	public class World
	{
		// Token: 0x060013A5 RID: 5029 RVA: 0x001BCFB8 File Offset: 0x001BB1B8
		[SecureCallbackMethod]
		public void clear()
		{
			World.wg40 = 0;
			World.wg39 = 0;
			World.wg38 = 0;
			World.wg37 = 0;
			World.wg36 = 0;
			World.wg35 = 0;
			World.wg34 = 0;
			World.wg33 = 0;
			World.wg32 = 0;
			World.wg31 = 0;
			World.wg30 = 0;
			World.wg29 = 0;
			World.wg28 = 0;
			World.wg27 = 0;
			World.wg26 = 0;
			World.wg25 = 0;
			World.wf100 = 0;
			World.wf95 = 0;
			World.wf90 = 0;
			World.wf85 = 0;
			World.wf80 = 0;
			World.wf78 = 0;
			World.wf76 = 0;
			World.wf74 = 0;
			World.wf72 = 0;
			World.wf70 = 0;
			World.wf68 = 0;
			World.g25 = 0;
			World.g24 = 0;
			World.g23 = 0;
			World.g22 = 0;
			World.g21 = 0;
			World.g20 = 0;
			World.f15 = 0;
			World.f14 = 0;
			World.f13 = 0;
			World.f12 = 0;
			World.f11 = 0;
			World.f10 = 0;
		}
		public static void DeleteAccountInfoFromDatabase(string userid)
		{
			try
			{
				DBA.GetDBToDataTable(string.Format("DELETE FROM TBL_UserLimited WHERE UserID='{0}'", userid), "rxjhaccount");
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "DeleteAccountInfoFromDatabase()出错    " + ex.Message);
			}
		}

       






        // Token: 0x060013A6 RID: 5030 RVA: 0x001BD0B0 File Offset: 0x001BB2B0
        public static void UpdateAllRankingData()
		{
			try
			{
				World.TheLucChien_XepHang_SoLieu.Clear();
				DataTable dbtoDataTable = DBA.GetDBToDataTable("SELECT  top  20  *  FROM TBL_VinhDuHeThong  where  FLD_TYPE  =  1  Order  By  FLD_DiemSo  Desc");
				bool flag = dbtoDataTable != null && dbtoDataTable.Rows.Count != 0;
				if (flag)
				{
					for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
					{
						World.TheLucChien_XepHang_SoLieu.Add(i, new X_Vinh_Du_Class
						{
							TenNhanVat = dbtoDataTable.Rows[i]["FLD_TenNhanVat"].ToString(),
							BangPhai = dbtoDataTable.Rows[i]["FLD_BangPhai"].ToString(),
							NgheNghiep = (int)dbtoDataTable.Rows[i]["FLD_NgheNghiep"],
							TheLuc = (int)dbtoDataTable.Rows[i]["FLD_TheLuc"],
							DangCap = (int)dbtoDataTable.Rows[i]["FLD_DangCap"],
							DiemSo = (int)dbtoDataTable.Rows[i]["FLD_DiemSo"],
							LoaiHinh = 1
						});
					}
				}
				dbtoDataTable.Dispose();
				World.VoLamHuyetChien_XepHang_SoLieu.Clear();
				DataTable dbtoDataTable2 = DBA.GetDBToDataTable("SELECT  top  20  *  FROM  TBL_VinhDuHeThong  where  FLD_TYPE  =  2  Order  By  FLD_DiemSo  Desc");
				bool flag2 = dbtoDataTable2 != null && dbtoDataTable2.Rows.Count != 0;
				if (flag2)
				{
					for (int j = 0; j < dbtoDataTable2.Rows.Count; j++)
					{
						World.VoLamHuyetChien_XepHang_SoLieu.Add(j, new X_Vinh_Du_Class
						{
							TenNhanVat = dbtoDataTable2.Rows[j]["FLD_TenNhanVat"].ToString(),
							BangPhai = dbtoDataTable2.Rows[j]["FLD_BangPhai"].ToString(),
							NgheNghiep = (int)dbtoDataTable2.Rows[j]["FLD_NgheNghiep"],
							TheLuc = (int)dbtoDataTable2.Rows[j]["FLD_TheLuc"],
							DangCap = (int)dbtoDataTable2.Rows[j]["FLD_DangCap"],
							DiemSo = (int)dbtoDataTable2.Rows[j]["FLD_DiemSo"],
							LoaiHinh = 2
						});
					}
				}
				dbtoDataTable2.Dispose();
				World.BangPhai_XepHang_SoLieu.Clear();
				DataTable dbtoDataTable3 = DBA.GetDBToDataTable("SELECT  top  20  *  FROM  TBL_VinhDuHeThong  where  FLD_TYPE  =  3  Order  By  FLD_DiemSo  Desc");
				bool flag3 = dbtoDataTable3 != null && dbtoDataTable3.Rows.Count != 0;
				if (flag3)
				{
					for (int k = 0; k < dbtoDataTable3.Rows.Count; k++)
					{
						World.BangPhai_XepHang_SoLieu.Add(k, new X_Vinh_Du_Class
						{
							BangPhai = dbtoDataTable3.Rows[k]["FLD_BangPhai"].ToString(),
							BangPhaiMonChu = dbtoDataTable3.Rows[k]["FLD_BangPhaiMonChu"].ToString(),
							NgheNghiep = (int)dbtoDataTable3.Rows[k]["FLD_NgheNghiep"],
							TheLuc = (int)dbtoDataTable3.Rows[k]["FLD_TheLuc"],
							DangCap = (int)dbtoDataTable3.Rows[k]["FLD_DangCap"],
							DiemSo = (int)dbtoDataTable3.Rows[k]["FLD_DiemSo"],
							LoaiHinh = 3
						});
					}
				}
				dbtoDataTable3.Dispose();
			}
			catch (Exception ex)
			{
				Form1.WriteLine(2, "UpdateAllRankingData error" + ex.Message);
			}
		}

		// Token: 0x060013A7 RID: 5031 RVA: 0x001BD4D8 File Offset: 0x001BB6D8
		public static void SendTheTitleOfFullServer_VoThanh_ToGetNews(string string_0, int int_0)
		{
			try
			{
				byte[] array = Converter.hexStringToByte("AA55BA0060000051B400010000000A000000BC17000000000000000000000000000000000000000000000000000033300000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000055AA");
				byte[] bytes = Encoding.Default.GetBytes(string_0);
				Buffer.BlockCopy(bytes, 0, array, 46, bytes.Length);
				bool flag = int_0 == 2;
				if (flag)
				{
					Buffer.BlockCopy(Buffer.GetBytes(6077), 0, array, 18, 2);
				}
				foreach (Players players in World.allConnectedChars.Values)
				{
					bool flag2 = players.Client != null;
					if (flag2)
					{
						Buffer.BlockCopy(Buffer.GetBytes(players.CharacterFullServerID), 0, array, 4, 2);
						players.Client.Send_Map_Data(array, array.Length);
					}
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "WorldSendFullServerVoHuanTitleToGetNewsSoLieuerror![" + string_0 + "]" + ex.Message);
			}
		}

		// Token: 0x060013A8 RID: 5032 RVA: 0x001BD5DC File Offset: 0x001BB7DC
		public static void SendFullServerVoHuanTitleToGetNews(string string_0, int int_0)
		{
			try
			{
				byte[] array = Converter.hexStringToByte("AA55C200E8040051B400010000000A00000064110000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000055AA");
				byte[] bytes = Encoding.Default.GetBytes(string_0);
				Buffer.BlockCopy(bytes, 0, array, 46, bytes.Length);
				bool flag = int_0 == 1;
				if (flag)
				{
					Buffer.BlockCopy(Buffer.GetBytes(4451), 0, array, 18, 2);
				}
				foreach (Players players in World.allConnectedChars.Values)
				{
					bool flag2 = players.Client != null;
					if (flag2)
					{
						Buffer.BlockCopy(Buffer.GetBytes(players.CharacterFullServerID), 0, array, 4, 2);
						players.Client.Send_Map_Data(array, array.Length);
					}
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "WorldSendFullServerVoHuanTitleToGetNewsSoLieuerror![" + string_0 + "]" + ex.Message);
			}
		}

		// Token: 0x060013A9 RID: 5033 RVA: 0x001BD6E0 File Offset: 0x001BB8E0
		public static double KiemTra_PT_NgheNghiep(X_To_Doi_Class TeamClass_0, Players players_0)
		{
			bool flag = TeamClass_0.PT_NguoiChoi.Count != 8;
			double num;
			if (flag)
			{
				num = 0.0;
			}
			else
			{
				Players players = World.KiemTra_Ten_NguoiChoi(TeamClass_0.DoiTruongTen);
				bool flag2 = players != null;
				if (flag2)
				{
					foreach (Players players2 in TeamClass_0.PT_NguoiChoi.Values)
					{
						bool flag3 = !players_0.FindPlayers(700, players);
						if (flag3)
						{
							return 0.0;
						}
					}
				}
				num = World.PT_Full_KinhNghiemTangThem;
			}
			return num;
		}

		// Token: 0x060013AA RID: 5034 RVA: 0x001BD7A4 File Offset: 0x001BB9A4
		public static byte[] PacketConversion(byte[] byte_0, int int_0, int int_1)
		{
			bool flag = int_1 == 0;
			byte[] array2;
			if (flag)
			{
				byte[] array = new byte[int_0 + 1];
				Buffer.BlockCopy(byte_0, 0, array, 0, 4);
				Buffer.BlockCopy(byte_0, 4, array, 5, int_0 - 4);
				Buffer.BlockCopy(Buffer.GetBytes((int)(byte_0[2] + 1)), 0, array, 2, 2);
				Buffer.BlockCopy(Buffer.GetBytes((int)(byte_0[8] + 1)), 0, array, 9, 2);
				array2 = array;
			}
			else
			{
				byte[] array3 = new byte[int_0 - 1];
				Buffer.BlockCopy(byte_0, 0, array3, 0, 4);
				Buffer.BlockCopy(byte_0, 5, array3, 4, int_0 - 5);
				Buffer.BlockCopy(Buffer.GetBytes(array3.Length - 6), 0, array3, 2, 2);
				Buffer.BlockCopy(Buffer.GetBytes(array3.Length - 12), 0, array3, 8, 2);
				array2 = array3;
			}
			return array2;
		}

		// Token: 0x060013AB RID: 5035 RVA: 0x001BD860 File Offset: 0x001BBA60
		public static int TinhToan_NguoiChoiDatCuoc_KetQua(int int_0, int int_1, int int_2)
		{
			int num = RNG.Next(0, 9) + int_0 + int_1;
			int num6;
			try
			{
				int num2 = 0;
				int num3 = 0;
				foreach (Players players in World.allConnectedChars.Values)
				{
					bool flag = !players.Client.TreoMay && players.WhetherToBet && players.BettingOnTheSpecialCode == int_2;
					if (flag)
					{
						bool flag2 = players.DatCuocVao_TyLeCuocVaTienThuong == "单";
						if (flag2)
						{
							num2++;
						}
						else
						{
							num3++;
						}
					}
				}
				bool flag3 = num % 2 == 0;
				if (flag3)
				{
					bool flag4 = num3 != 0 && num2 != 0;
					if (flag4)
					{
						int num4 = (int)((double)(num2 * World.SoLuongChoPhep_NguoiChoiDatCuoc) * (1.0 - World.SanTapTienThue_TiLePhanTram) / (double)num3);
						using (IEnumerator<Players> enumerator2 = World.allConnectedChars.Values.GetEnumerator())
						{
							while (enumerator2.MoveNext())
							{
								Players players2 = enumerator2.Current;
								bool flag5 = !players2.Client.TreoMay && players2.WhetherToBet && players2.BettingOnTheSpecialCode == int_2;
								if (flag5)
								{
									bool flag6 = players2.DatCuocVao_TyLeCuocVaTienThuong == "双";
									if (flag6)
									{
										players2.CheckTheNumberOfIngotsInBaibaoge();
										players2.KiemSoatCash_SoLuong(num4, 1);
										players2.Save_CashData();
										players2.HeThongNhacNho("Chúc mừng ngươi, lúc này ra chính là 【 Song 】 Số.", 13, "Thông báo");
										RxjhClass.BachBaoCacRecord(players2.Userid, players2.UserName, 0.0, "押注赢", 1, num4);
									}
									else
									{
										players2.CheckTheNumberOfIngotsInBaibaoge();
										players2.KiemSoatCash_SoLuong(World.SoLuongChoPhep_NguoiChoiDatCuoc, 0);
										players2.Save_CashData();
										players2.HeThongNhacNho("Vận may thật kém, lúc này ra chính là 【 Song 】 Số.", 13, "Thông báo");
										RxjhClass.BachBaoCacRecord(players2.Userid, players2.UserName, 0.0, "押注输", 1, World.SoLuongChoPhep_NguoiChoiDatCuoc);
									}
									players2.DatCuocVao_TyLeCuocVaTienThuong = string.Empty;
									players2.BettingOnTheSpecialCode = 0;
									players2.WhetherToBet = false;
									players2.Cash_TaiKhoanTrangThai = false;
								}
							}
							goto IL_8AD;
						}
					}
					bool flag7 = num2 == 0;
					if (flag7)
					{
						using (IEnumerator<Players> enumerator3 = World.allConnectedChars.Values.GetEnumerator())
						{
							while (enumerator3.MoveNext())
							{
								Players players3 = enumerator3.Current;
								bool flag8 = !players3.Client.TreoMay && players3.WhetherToBet && players3.BettingOnTheSpecialCode == int_2;
								if (flag8)
								{
									bool flag9 = players3.DatCuocVao_TyLeCuocVaTienThuong == "双";
									if (flag9)
									{
										players3.CheckTheNumberOfIngotsInBaibaoge();
										players3.KiemSoatCash_SoLuong((int)((double)World.SoLuongChoPhep_NguoiChoiDatCuoc * World.SanTapTienThue_TiLePhanTram), 0);
										players3.Save_CashData();
										players3.HeThongNhacNho("Bởi vì bổn tràng không người ép 【 Đơn 】 Số, hệ thống sẽ khấu trừ ép 【 Song 】 Số người chơi phí thủ tục" + ((int)((double)World.SoLuongChoPhep_NguoiChoiDatCuoc * World.SanTapTienThue_TiLePhanTram)).ToString() + "Cash！", 13, "Thông báo");
										RxjhClass.BachBaoCacRecord(players3.Userid, players3.UserName, 0.0, "押注手续费", 1, (int)((double)World.SoLuongChoPhep_NguoiChoiDatCuoc * World.SanTapTienThue_TiLePhanTram));
									}
									players3.DatCuocVao_TyLeCuocVaTienThuong = string.Empty;
									players3.BettingOnTheSpecialCode = 0;
									players3.WhetherToBet = false;
									players3.Cash_TaiKhoanTrangThai = false;
								}
							}
							goto IL_8AD;
						}
					}
					bool flag10 = num3 != 0;
					if (flag10)
					{
						goto IL_8AD;
					}
					using (IEnumerator<Players> enumerator4 = World.allConnectedChars.Values.GetEnumerator())
					{
						while (enumerator4.MoveNext())
						{
							Players players4 = enumerator4.Current;
							bool flag11 = !players4.Client.TreoMay && players4.WhetherToBet && players4.BettingOnTheSpecialCode == int_2;
							if (flag11)
							{
								bool flag12 = players4.DatCuocVao_TyLeCuocVaTienThuong == "单";
								if (flag12)
								{
									players4.CheckTheNumberOfIngotsInBaibaoge();
									players4.KiemSoatCash_SoLuong(World.SoLuongChoPhep_NguoiChoiDatCuoc, 0);
									players4.Save_CashData();
									players4.HeThongNhacNho("Vận may thật kém, lúc này ra chính là 【 Song 】 Số.", 13, "Thông báo");
									RxjhClass.BachBaoCacRecord(players4.Userid, players4.UserName, 0.0, "押注输", 1, World.SoLuongChoPhep_NguoiChoiDatCuoc);
								}
								players4.DatCuocVao_TyLeCuocVaTienThuong = string.Empty;
								players4.BettingOnTheSpecialCode = 0;
								players4.WhetherToBet = false;
								players4.Cash_TaiKhoanTrangThai = false;
							}
						}
						goto IL_8AD;
					}
				}
				bool flag13 = num2 != 0 && num3 != 0;
				if (flag13)
				{
					int num5 = (int)((double)(num3 * World.SoLuongChoPhep_NguoiChoiDatCuoc) * (1.0 - World.SanTapTienThue_TiLePhanTram) / (double)num2);
					using (IEnumerator<Players> enumerator5 = World.allConnectedChars.Values.GetEnumerator())
					{
						while (enumerator5.MoveNext())
						{
							Players players5 = enumerator5.Current;
							bool flag14 = !players5.Client.TreoMay && players5.WhetherToBet && players5.BettingOnTheSpecialCode == int_2;
							if (flag14)
							{
								bool flag15 = players5.DatCuocVao_TyLeCuocVaTienThuong == "单";
								if (flag15)
								{
									players5.CheckTheNumberOfIngotsInBaibaoge();
									players5.KiemSoatCash_SoLuong(num5, 1);
									players5.Save_CashData();
									players5.HeThongNhacNho("Chúc mừng ngươi, lúc này ra chính là 【 Đơn 】 Số.", 13, "Thông báo");
									RxjhClass.BachBaoCacRecord(players5.Userid, players5.UserName, 0.0, "押注赢", 1, num5);
								}
								else
								{
									players5.CheckTheNumberOfIngotsInBaibaoge();
									players5.KiemSoatCash_SoLuong(World.SoLuongChoPhep_NguoiChoiDatCuoc, 0);
									players5.Save_CashData();
									players5.HeThongNhacNho("Vận may thật kém, lúc này ra chính là 【 Đơn 】 Số.", 13, "Thông báo");
									RxjhClass.BachBaoCacRecord(players5.Userid, players5.UserName, 0.0, "押注输", 1, World.SoLuongChoPhep_NguoiChoiDatCuoc);
								}
								players5.DatCuocVao_TyLeCuocVaTienThuong = string.Empty;
								players5.BettingOnTheSpecialCode = 0;
								players5.WhetherToBet = false;
								players5.Cash_TaiKhoanTrangThai = false;
							}
						}
						goto IL_8AD;
					}
				}
				bool flag16 = num3 == 0;
				if (flag16)
				{
					using (IEnumerator<Players> enumerator6 = World.allConnectedChars.Values.GetEnumerator())
					{
						while (enumerator6.MoveNext())
						{
							Players players6 = enumerator6.Current;
							bool flag17 = !players6.Client.TreoMay && players6.WhetherToBet && players6.BettingOnTheSpecialCode == int_2;
							if (flag17)
							{
								bool flag18 = players6.DatCuocVao_TyLeCuocVaTienThuong == "单";
								if (flag18)
								{
									players6.CheckTheNumberOfIngotsInBaibaoge();
									players6.KiemSoatCash_SoLuong((int)((double)World.SoLuongChoPhep_NguoiChoiDatCuoc * World.SanTapTienThue_TiLePhanTram), 0);
									players6.Save_CashData();
									players6.HeThongNhacNho("Bởi vì bổn tràng không người ép 【 Song 】 Số, hệ thống sẽ khấu trừ ép 【 Đơn 】 Số người chơi phí thủ tục" + ((int)((double)World.SoLuongChoPhep_NguoiChoiDatCuoc * World.SanTapTienThue_TiLePhanTram)).ToString() + "Cash.", 13, "Thông báo");
									RxjhClass.BachBaoCacRecord(players6.Userid, players6.UserName, 0.0, "押注手续费", 1, (int)((double)World.SoLuongChoPhep_NguoiChoiDatCuoc * World.SanTapTienThue_TiLePhanTram));
								}
								players6.DatCuocVao_TyLeCuocVaTienThuong = string.Empty;
								players6.BettingOnTheSpecialCode = 0;
								players6.WhetherToBet = false;
								players6.Cash_TaiKhoanTrangThai = false;
							}
						}
						goto IL_8AD;
					}
				}
				bool flag19 = num2 == 0;
				if (flag19)
				{
					foreach (Players players7 in World.allConnectedChars.Values)
					{
						bool flag20 = !players7.Client.TreoMay && players7.WhetherToBet && players7.BettingOnTheSpecialCode == int_2;
						if (flag20)
						{
							bool flag21 = players7.DatCuocVao_TyLeCuocVaTienThuong == "双";
							if (flag21)
							{
								players7.CheckTheNumberOfIngotsInBaibaoge();
								players7.KiemSoatCash_SoLuong(World.SoLuongChoPhep_NguoiChoiDatCuoc, 0);
								players7.Save_CashData();
								players7.HeThongNhacNho("Vận may thật kém, lúc này ra chính là 【 Đơn 】 Số.", 13, "Thông báo");
								RxjhClass.BachBaoCacRecord(players7.Userid, players7.UserName, 0.0, "押注输", 1, World.SoLuongChoPhep_NguoiChoiDatCuoc);
							}
							players7.DatCuocVao_TyLeCuocVaTienThuong = string.Empty;
							players7.BettingOnTheSpecialCode = 0;
							players7.WhetherToBet = false;
							players7.Cash_TaiKhoanTrangThai = false;
						}
					}
				}
				IL_8AD:
				num6 = num;
			}
			catch
			{
				num6 = num;
			}
			return num6;
		}

		// Token: 0x060013AC RID: 5036 RVA: 0x001BE1F4 File Offset: 0x001BC3F4
		public static Players KiemTraNguoiChoi(string string_0)
		{
			foreach (Players players in World.allConnectedChars.Values)
			{
				bool flag = Buffer.IsEquals(players.Userid, string_0);
				if (flag)
				{
					return players;
				}
			}
			return null;
		}

		// Token: 0x060013AD RID: 5037 RVA: 0x001BE260 File Offset: 0x001BC460
		public static Players KiemTra_PlayerWorld_ID(int int_0)
		{
			Players players;
			bool flag = World.allConnectedChars.TryGetValue(int_0, out players);
			Players players2;
			if (flag)
			{
				players2 = players;
			}
			else
			{
				players2 = null;
			}
			return players2;
		}

		// Token: 0x060013AE RID: 5038 RVA: 0x001BE290 File Offset: 0x001BC490
		public static Players KiemTra_Ten_NguoiChoi(string string_0)
		{
			foreach (Players players in World.allConnectedChars.Values)
			{
				bool flag = players.UserName == string_0;
				if (flag)
				{
					return players;
				}
			}
			return null;
		}

		// Token: 0x060013AF RID: 5039 RVA: 0x001BE2FC File Offset: 0x001BC4FC
		public static void GuiThongBao(string string_0)
		{
			foreach (Players players in World.allConnectedChars.Values)
			{
				bool flag = !players.Client.TreoMay;
				if (flag)
				{
					players.SystemNotification(string_0);
				}
			}
		}

		// Token: 0x060013B0 RID: 5040 RVA: 0x001BE368 File Offset: 0x001BC568
		public static void SystemRollingAnnouncement(string string_0)
		{
			foreach (Players players in World.allConnectedChars.Values)
			{
				bool flag = !players.Client.TreoMay;
				if (flag)
				{
					players.SystemRollingAnnouncement(string_0);
				}
			}
		}

		// Token: 0x060013B1 RID: 5041 RVA: 0x001BE3D4 File Offset: 0x001BC5D4
		public static void ProcessLionRoarQueue()
		{
			bool flag = World.SuTuHongList.Count > 0;
			if (flag)
			{
				X_Su_Tu_Hong_Class x_Su_Tu_Hong_Class = (X_Su_Tu_Hong_Class)World.SuTuHongList.Dequeue();
				World.SendLionRoarMessageBroadcastData(x_Su_Tu_Hong_Class.FLD_INDEX, x_Su_Tu_Hong_Class.UserName, x_Su_Tu_Hong_Class.TxtId, x_Su_Tu_Hong_Class.Txt);
			}
		}

		// Token: 0x060013B2 RID: 5042 RVA: 0x001791A4 File Offset: 0x001773A4
		private int method_0(int int_0, int int_1)
		{
			int num = 0;
			foreach (X_Khi_Cong_Tang_Them_Thuoc_Tinh x_Khi_Cong_Tang_Them_Thuoc_Tinh in World.KhiCongTangThem.Values)
			{
				bool flag = x_Khi_Cong_Tang_Them_Thuoc_Tinh.FLD_JOB == int_1 && x_Khi_Cong_Tang_Them_Thuoc_Tinh.FLD_INDEX == int_0;
				if (flag)
				{
					num = x_Khi_Cong_Tang_Them_Thuoc_Tinh.FLD_PID;
				}
			}
			return num;
		}

		// Token: 0x060013B3 RID: 5043 RVA: 0x001BE424 File Offset: 0x001BC624
		public static void SendLionRoarMessageBroadcastData(int int_0, string string_0, int int_1, string string_1)
		{
			try
			{
				byte[] array = Converter.hexStringToByte("AA55B6002D016600A800CC00000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000055AA");
				array[10] = 35;
				byte[] bytes = Encoding.Default.GetBytes(string_0);
				byte[] bytes2 = Encoding.Default.GetBytes(string_1);
				Buffer.BlockCopy(bytes2, 0, array, 35, bytes2.Length);
				Buffer.BlockCopy(bytes, 0, array, 12, bytes.Length);
				Buffer.BlockCopy(BitConverter.GetBytes(int_0), 0, array, 4, 2);
				array[34] = (byte)int_1;
				foreach (Players players in World.allConnectedChars.Values)
				{
					bool flag = players.Client != null && !players.Client.TreoMay;
					if (flag)
					{
						players.Client.Send_Map_Data(array, array.Length);
					}
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, string.Concat(new object[] { "WorldTransmitSuTuHong消息QuangBaSoLieuerror![", int_0, "]-[", string_0, "]-[", string_1, "]", ex.Message }));
			}
		}

		// Token: 0x060013B4 RID: 5044 RVA: 0x001BE568 File Offset: 0x001BC768
		public static void SendFullServerLionRoarMessageBroadcastData(int int_0, string string_0, int int_1, string string_1, int int_2, int int_3, int int_4)
		{
			try
			{
				byte[] array = Converter.hexStringToByte("AA55B600E5026600A800260000000000000000000000000000000000000000000000560000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000065000000000000000000000055AA");
				array[10] = (byte)int_4;
				Buffer.BlockCopy(BitConverter.GetBytes(int_2), 0, array, 169, 2);
				Buffer.BlockCopy(BitConverter.GetBytes(int_3), 0, array, 174, 4);
				byte[] bytes = Encoding.Default.GetBytes(string_0);
				byte[] bytes2 = Encoding.Default.GetBytes(string_1);
				Buffer.BlockCopy(bytes2, 0, array, 35, bytes2.Length);
				Buffer.BlockCopy(bytes, 0, array, 12, bytes.Length);
				Buffer.BlockCopy(BitConverter.GetBytes(int_0), 0, array, 4, 2);
				array[34] = (byte)int_1;
				foreach (Players players in World.allConnectedChars.Values)
				{
					bool flag = players.Client != null && !players.Client.TreoMay;
					if (flag)
					{
						players.Client.Send_Map_Data(array, array.Length);
					}
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, string.Concat(new object[] { "WorldTransmitSuTuHong消息QuangBaSoLieuerror![", int_0, "]-[", string_0, "]-[", string_1, "]", ex.Message }));
			}
		}

		// Token: 0x060013B5 RID: 5045 RVA: 0x001BE6D8 File Offset: 0x001BC8D8
		public static void GuiDi_TruyenAm_TinTuc(int int_0, string string_0, string string_1, string string_2, int int_1, string string_3)
		{
			try
			{
				foreach (Players players in World.allConnectedChars.Values)
				{
					bool flag = Buffer.IsEquals(players.UserName, string_1);
					if (flag)
					{
						bool flag2 = players.Config.TruyenAm == 0;
						if (flag2)
						{
							players.HeThongNhacNho("Ngài có truyền âm tin tức, mời mở ra truyền âm chốt mở.", 50, "Thông báo");
						}
						else
						{
							players.GuiDi_TruyenAm_TinTuc(string_0, int_0, players, string_2, int_1);
						}
						break;
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x060013B6 RID: 5046 RVA: 0x001BE788 File Offset: 0x001BC988
		public static void SendGangMessage(string string_0, byte[] byte_0, int int_0)
		{
			try
			{
				foreach (Players players in World.allConnectedChars.Values)
				{
					bool flag = Buffer.IsEquals(players.GangName, string_0) && players.Client != null;
					if (flag)
					{
						players.Client.Send_Map_Data(byte_0, int_0);
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x060013B7 RID: 5047 RVA: 0x001BE81C File Offset: 0x001BCA1C
		public static int AddTeam(X_To_Doi_Class TeamClass_0)
		{
			World.WTeamId++;
			World.WPT.Add(World.WTeamId, TeamClass_0);
			return World.WTeamId;
		}

		// Token: 0x060013B8 RID: 5048 RVA: 0x001BE850 File Offset: 0x001BCA50
		static World()
		{
			try
			{
				World.Kill = new List<KillClass>();
				World.HelpNameList = new Dictionary<int, X_Bang_Chien_Class>();
				World.allPVPChars = new ThreadSafeDictionary<int, Players>();
				World.WPT = new Dictionary<int, X_To_Doi_Class>();
				World.ThongBao = new Dictionary<int, X_Thong_Cao_Loai>();
				World.DangCapBanThuong = new Dictionary<int, X_Dang_Cap_Ban_Thuong_Loai>();
				World.KhiCongTangThem = new Dictionary<int, X_Khi_Cong_Tang_Them_Thuoc_Tinh>();
				World.VatPhamTraoDoi = new Dictionary<int, X_Trao_Doi_Vat_Pham_Loai>();
				World.lever = new Dictionary<int, double>();
				World.Wxlever = new Dictionary<int, double>();
				World.Guild_lever = new Dictionary<int, double>();
				World.Itme = new Dictionary<int, ItmeClass>();
				World.GroupItem = new List<ItmeClass>();
				World.BachBaoCac_SoLieu = new Dictionary<int, BbgSellClass>();
				World.ItmeTeM = new ThreadSafeDictionary<long, X_Mat_Dat_Vat_Pham_Loai>();
				World.TBL_KONGFU = new Dictionary<int, X_Vo_Cong_Loai>();
				World.MonSter = new Dictionary<int, MonSterClss>();
				World.VatPhamKiemTra = new List<X_Kiem_Tra_Vat_Pham_Loai>();
				World.BossDrop = new List<DropClass>();
				World.Drop = new List<DropClass>();
				World.Drop_GS = new List<DropClass>();
				World.Open = new List<OpenClass>();
				World.Set_SoLieu = new List<ItemSellClass>();
				World.Shop = new List<ShopClass>();
				World.Mover = new List<MoveClass>();
				World.DiDong = new List<X_Toa_Do_Class>();
				World.KhuTapLuyenPK = new List<X_Toa_Do_Class>();
				World.BOSSListTime = new List<int>();
				World.TheLucChien_KhuVuc = new List<X_Toa_Do_Class>();
				World.BangChien_KhuVuc = new List<X_Toa_Do_Class>();
				World.MoRuong_Lock = new object();
				World.Keyk.CpuID = Hasher.GetCpuID();
				World.Keyk.DriveID = Hasher.GetDriveID("C");
				World.Keyk.IP = Hasher.GetIP();
				World.Keyk.Mac = Hasher.GetMac();
				World.isvip = false;
				World.MatDatVatPham_Lock = new object();
			}
			catch (Exception ex)
			{
				Form1.WriteLine(100, "System error:World" + ((ex != null) ? ex.ToString() : null));
				Environment.Exit(0);
			}
		}

		// Token: 0x060013B9 RID: 5049 RVA: 0x001C09B0 File Offset: 0x001BEBB0
		private void WorldTimerOneMinute()
		{
			bool flag = (World.BossMap_MoRaCacNgayTrongTuan == "allday" || World.Check_Day(World.BossMap_MoRaCacNgayTrongTuan)) && World.List_BossMap_Time.Count > 0;
			if (flag)
			{
				Form1.WriteLine(4, "Check List_BossMap_Time : " + World.List_BossMap_Time.Count.ToString());
				string text = "";
				bool flag2 = false;
				try
				{
					for (int i = 0; i < World.List_BossMap_Time.Count; i++)
					{
						Form1.WriteLine(5, "Check flag : " + World.List_BossMap_Time[i]);
						string[] array = World.List_BossMap_Time[i].Split(new char[] { 'h' });
						bool flag3 = DateTime.Now.Hour == int.Parse(array[0]) && DateTime.Now.Minute == int.Parse(array[1]);
						if (flag3)
						{
							Form1.WriteLine(5, "Check flag true : " + World.List_BossMap_Time[i]);
							flag2 = true;
							text = World.List_BossMap_Time[i];
						}
					}
				}
				catch
				{
					flag2 = false;
				}
				bool flag4 = flag2;
				if (flag4)
				{
					try
					{
						string[] array2 = World.Random_BossMapByTime_Amount.Split(new char[] { ',' });
						int num = new Random(World.GetRandomSeed()).Next(int.Parse(array2[0]), int.Parse(array2[1]) + 1);
						List<BossMapSettingsClass> bossMapByTime = BossMapSettingsClass.GetBossMapByTime(text, num);
						Form1.WriteLine(6, "Check ListBossMap: " + bossMapByTime.Count.ToString());
						foreach (BossMapSettingsClass bossMapSettingsClass in bossMapByTime)
						{
							World.List_BossMapPosition.Clear();
							RandomPositionClass.GetBossMapPosition(bossMapSettingsClass.FLD_MAP, bossMapSettingsClass.FLD_Amount);
							bool flag5 = World.List_BossMapPosition.Count > 0;
							if (flag5)
							{
								foreach (RandomPositionClass randomPositionClass in World.List_BossMapPosition.Values)
								{
									World.AddBossMap(bossMapSettingsClass.FLD_BossID, randomPositionClass.FLD_X, randomPositionClass.FLD_Y, randomPositionClass.FLD_MAP, 1);
									World.GuiThongBao(string.Concat(new object[]
									{
										"Boss [",
										bossMapSettingsClass.FLD_BossName,
										"] đã xuất hiện tại : [",
										X_Toa_Do_Class.DatDuocTenBanDo_Unicode(X_Toa_Do_Class.getname(randomPositionClass.FLD_MAP)),
										"] : (",
										Convert.ToInt32(randomPositionClass.FLD_X),
										",",
										Convert.ToInt32(randomPositionClass.FLD_Y),
										")"
									}));
									foreach (Players players in World.allConnectedChars.Values)
									{
										players.HeThongNhacNho(string.Concat(new object[]
										{
											"Boss [",
											bossMapSettingsClass.FLD_BossName,
											"] đã xuất hiện tại : [",
											X_Toa_Do_Class.DatDuocTenBanDo_Unicode(X_Toa_Do_Class.getname(randomPositionClass.FLD_MAP)),
											"] : (",
											Convert.ToInt32(randomPositionClass.FLD_X),
											",",
											Convert.ToInt32(randomPositionClass.FLD_Y),
											")"
										}), 22, "");
									}
								}
							}
						}
					}
					catch (Exception ex)
					{
						int num2 = 5;
						string text2 = "Summon Boss Error : ";
						Exception ex2 = ex;
						Form1.WriteLine(num2, text2 + ((ex2 != null) ? ex2.ToString() : null));
					}
				}
			}
		}


        // Token: 0x060013BA RID: 5050 RVA: 0x001C0E24 File Offset: 0x001BF024
        private void AutoCheckingDatabase()
		{
			try
			{
				World.CheckAddForceWarRewards();
				World.CheckAddCash();
				bool flag = World.ServerName_SourceCode == "YULGANGRUBY";
				if (flag)
				{
					foreach (Players players in World.allConnectedChars.Values)
					{
						DBA.GetDBToDataTable(string.Format("UPDATE TBL_XWWL_Char SET FLD_LastTimeOnline=GetDate() WHERE FLD_NAME='{0}'", players.UserName), "GameServer");
					}
				}
				bool flag2 = World.Check_DayOfWeek(World.CaiDat_NgayX2_DinhKy);
				if (flag2)
				{
					foreach (Players players2 in World.allConnectedChars.Values)
					{
						bool flag3 = !players2.AppendStatusList.ContainsKey(World.VatPham_X2_DinhKy);
						if (flag3)
						{
							int num = ((23 - DateTime.Now.Hour) * 3600 + (59 - DateTime.Now.Minute) * 60 + (59 - DateTime.Now.Second + 5)) * 1000;
							PillClass pillClass;
							bool flag4 = World.PillClass.TryGetValue(World.VatPham_X2_DinhKy, out pillClass);
							if (flag4)
							{
								X_Them_Vao_Trang_Thai_Loai x_Them_Vao_Trang_Thai_Loai = new X_Them_Vao_Trang_Thai_Loai(players2, num, World.VatPham_X2_DinhKy, 0, 0);
								players2.AppendStatusList.Add(World.VatPham_X2_DinhKy, x_Them_Vao_Trang_Thai_Loai);
								players2.StatusEffect(BitConverter.GetBytes(World.VatPham_X2_DinhKy), 1, num);
								players2.FLD_NhanVat_ThemVao_PhanTramKinhNghiem += (double)pillClass.Bonus_ExpPercent / 100.0;
								players2.UpdateMartialArtsAndStatus();
								players2.CapNhat_HP_MP_SP();
								players2.GameMessage("Sýò kiêòn: +" + pillClass.Bonus_ExpPercent.ToString() + "% ðiêÒm kinh nghiêòm", 10, "");
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				int num2 = 1;
				string text = "AutoCheckingDatabase Error : ";
				Exception ex2 = ex;
				Form1.WriteLine(num2, text + ((ex2 != null) ? ex2.ToString() : null));
			}
		}

        // Token: 0x060013BB RID: 5051 RVA: 0x001C1084 File Offset: 0x001BF284
        //private void WorldNpcEventTimer(object sender, ElapsedEventArgs e)
        //{
        //	try
        //	{
        //		foreach (MapClass mapClass in World.Map.Values)
        //		{
        //			foreach (NpcClass npcClass in mapClass.npcTemplate.Values)
        //			{
        //				bool flag = npcClass.NPCDeath && npcClass.timeNpcRevival != DateTime.MinValue;
        //				if (flag)
        //				{
        //					bool flag2 = npcClass.timeNpcRevival.Subtract(DateTime.Now).TotalSeconds < 0.0;
        //					if (flag2)
        //					{
        //						npcClass.DoiMoi_NPC_HoiSinhSoLieu();
        //						npcClass.timeNpcRevival = DateTime.MinValue;
        //					}
        //				}
        //				else
        //				{
        //					bool flag3 = npcClass.CheckPlaylist() && !npcClass.NPCDeath;
        //					if (flag3)
        //					{
        //						bool flag4 = npcClass.enableNpcMove && DateTime.Now.Subtract(npcClass.timeNpcMove).TotalMilliseconds > (double)npcClass.delayNpcMove && npcClass.FLD_PID != 15900;
        //						if (flag4)
        //						{
        //							npcClass.NPC_Move();
        //						}
        //						else
        //						{
        //							bool flag5 = npcClass.enableNpcAttack && DateTime.Now.Subtract(npcClass.timeNpcAttack).TotalMilliseconds > (double)npcClass.delayNpcAttack && npcClass.FLD_PID != 15900 && !npcClass.TrangThai_BatThuong.ContainsKey(700314);
        //							if (flag5)
        //							{
        //								npcClass.NPC_Attack();
        //							}
        //						}
        //					}
        //				}
        //			}
        //		}
        //	}
        //	catch
        //	{
        //	}
        //}
        private void WorldNpcEventTimer(object sender, ElapsedEventArgs e)
        {
            try
            {
                foreach (MapClass mapClass in World.Map.Values)
                {
                    foreach (NpcClass npcClass in mapClass.npcTemplate.Values)
                    {
                        if (npcClass != null && npcClass.NPCDeath && npcClass.timeNpcRevival != DateTime.MinValue)
                        {
                            if (npcClass.timeNpcRevival.Subtract(DateTime.Now).TotalSeconds < 0.0)
                            {
                                npcClass.DoiMoi_NPC_HoiSinhSoLieu();
                                npcClass.timeNpcRevival = DateTime.MinValue;
                            }
                        }
                        else if (npcClass != null && npcClass.CheckPlaylist() && !npcClass.NPCDeath)
                        {
                            if (npcClass.enableNpcMove && DateTime.Now.Subtract(npcClass.timeNpcMove).TotalMilliseconds > (double)npcClass.delayNpcMove && npcClass.FLD_PID != 15900)
                            {
                                npcClass.NPC_Move();
                            }
                            else if (npcClass.enableNpcAttack && DateTime.Now.Subtract(npcClass.timeNpcAttack).TotalMilliseconds > (double)npcClass.delayNpcAttack && npcClass.FLD_PID != 15900 && !npcClass.TrangThai_BatThuong.ContainsKey(700314))
                            {
                                npcClass.NPC_Attack();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Form1.WriteLine(1, "Error in WorldNpcEventTimer: " + ex.Message + " | StackTrace: " + ex.StackTrace);
            }
        }
        // Token: 0x060013BC RID: 5052 RVA: 0x001C129C File Offset: 0x001BF49C
        private void AutoChecking5Seccond()
		{
			try
			{
				bool flag = World.List_DauGia.Count > 0;
				if (flag)
				{
					foreach (AuctionSettingsClass auctionSettingsClass in World.List_DauGia.Values)
					{
						bool flag2 = auctionSettingsClass.FLD_STATUS == 0 && auctionSettingsClass.FLD_ThoiGian_End < DateTime.Now;
						if (flag2)
						{
							auctionSettingsClass.FLD_STATUS = 1;
							World.GiveRewards_Auction(auctionSettingsClass.FLD_MaSanPham, auctionSettingsClass.FLD_SoLuong);
							DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("UPDATE TBL_Auction_Settings SET FLD_STATUS = 1 WHERE FLD_MaSanPham='{0}'", auctionSettingsClass.FLD_MaSanPham), "PublicDB");
							bool flag3 = dbtoDataTable != null;
							if (flag3)
							{
								dbtoDataTable.Dispose();
							}
						}
					}
				}
				foreach (Players players in World.allConnectedChars.Values)
				{
					players.SetBuffTanThu(BuffTanThuClass.GetBuffTanThu(players.Player_Level, players.Player_Reborn));
					bool flag4 = World.TreoMayOnlineBanThuong_OnOff != 0 && DateTime.Now.Subtract(players.Check_Time_Online_BanThuong).TotalMinutes >= (double)World.TreoMayOnlineBanThuong_ThoiGian;
					if (flag4)
					{
						bool flag5 = World.TreoMayOnlineBanThuong_VoHuan > 0;
						if (flag5)
						{
							players.Player_WuXun += World.TreoMayOnlineBanThuong_VoHuan;
							players.HeThongNhacNho("Chúc mừng bạn nhận được [" + World.TreoMayOnlineBanThuong_VoHuan.ToString() + "] Võ Huân", 7, "");
						}
						bool flag6 = players.FLD_Member_VIP != 0 && players.FLD_NhanVat_ThemWX_Moi10Phut > 0;
						if (flag6)
						{
							players.Player_WuXun += players.FLD_NhanVat_ThemWX_Moi10Phut;
							players.HeThongNhacNho("Tài Khoản VIP Member nhận được [" + players.FLD_NhanVat_ThemWX_Moi10Phut.ToString() + "] Võ Huân", 7, "");
						}
						players.Check_Time_Online_BanThuong = DateTime.Now;
						players.UpdateMartialArtsAndStatus();
						players.CapNhat_HP_MP_SP();
					}
					bool flag7 = players.NhanVatToaDo_BanDo == 801 && World.TheLucChien_Progress >= 3 && World.TheLucChien_Progress <= 5 && DateTime.Now.Subtract(players.Check_AFK_TLC).TotalSeconds > (double)World.TLC_KickAFK_ThoiGian_Second;
					if (flag7)
					{
						bool flag8 = World.TLC_KickAFK_ChoPhepVaoLai == 0;
						if (flag8)
						{
							World.List_Member_TLC.Remove(players.UserName);
						}
						players.Mobile(560f, 1550f, 15f, 101, 0);
					}
					bool flag9 = DateTime.Now < players.IpBonus_Time;
					if (flag9)
					{
						players.Ip_Bonus(players);
					}
					else
					{
						bool flag10 = players.AppendStatusList.ContainsKey(999000112);
						if (flag10)
						{
							players.AppendStatusList[999000112].ThoiGianKetThucSuKien(0);
						}
					}
					bool flag11 = World.ThoiGian_GioiHan_KinhNghiem != "";
					if (flag11)
					{
						string[] array = World.ThoiGian_GioiHan_KinhNghiem.Split(new char[] { 'h' });
						DateTime dateTime = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, int.Parse(array[0]), int.Parse(array[1]), 0);
						bool flag12 = DateTime.Now > dateTime && DateTime.Now < dateTime.AddMinutes((double)World.GioiHan_KinhNghiem_KeoDai) && !players.AppendStatusList.ContainsKey(999000163);
						if (flag12)
						{
							int num = (int)dateTime.AddMinutes((double)World.GioiHan_KinhNghiem_KeoDai).Subtract(DateTime.Now).TotalMilliseconds;
							X_Them_Vao_Trang_Thai_Loai x_Them_Vao_Trang_Thai_Loai = new X_Them_Vao_Trang_Thai_Loai(players, num, 999000163, 0, 0);
							players.AppendStatusList.Add(999000163, x_Them_Vao_Trang_Thai_Loai);
							players.StatusEffect(BitConverter.GetBytes(999000163), 1, num);
							players.GameMessage("Hiêòu ýìng giõìi haòn kinh nghiêòm bãìt ðâÌu!!!", 7, "");
						}
					}
				}
			}
			catch (Exception ex)
			{
				int num2 = 1;
				string text = "AutoChecking5Seccond Error : ";
				Exception ex2 = ex;
				Form1.WriteLine(num2, text + ((ex2 != null) ? ex2.ToString() : null));
			}
		}

		// Token: 0x060013BD RID: 5053 RVA: 0x001C1744 File Offset: 0x001BF944
		private void method_1()
		{
			World.WorldTime = DateTime.Now.Hour * 3600 + DateTime.Now.Minute * 60 + DateTime.Now.Second;
			bool flag = World.WorldTime >= 19200;
			if (flag)
			{
				World.WorldTime = 0;
			}
			foreach (Players players in World.allConnectedChars.Values)
			{
				bool flag2 = players.ThanNuTrangThai_BatThuong.ContainsKey(46);
				if (flag2)
				{
					int num = (int)players.ThamSo_ThanNu_DieuThuHoiXuan;
					bool flag3 = players.NhanVat_HP <= 0;
					if (flag3)
					{
						players.NhanVat_HP = 0;
					}
					else
					{
						bool flag4 = players.NhanVat_HP != players.CharacterMax_HP;
						if (flag4)
						{
							bool flag5 = players.NhanVat_HP + num < players.CharacterMax_HP;
							if (flag5)
							{
								players.NhanVat_HP += num;
								bool flag6 = players.GMMode != 0;
								if (flag6)
								{
									players.GameMessage(string.Concat(new object[] { "Phuc hoi sinh menh ", num, " thamso : ", players.ThamSo_ThanNu_DieuThuHoiXuan }));
								}
							}
							else
							{
								players.NhanVat_HP = players.CharacterMax_HP;
							}
							players.CapNhat_HP_MP_SP();
						}
					}
				}
				bool treoMay = players.Client.TreoMay;
				if (treoMay)
				{
					bool playerTuVong = players.Client.Player.PlayerTuVong;
					if (playerTuVong)
					{
						players.Auto_HoiSinhOffline();
					}
					bool flag7 = players.Client.Player.OffAttack_Active == 0;
					if (flag7)
					{
						players.Client.DisposedOffline();
						Form1.WriteLine(1, "OFF-ATTACK TIME END");
					}
				}
			}
		}

		// Token: 0x060013BE RID: 5054 RVA: 0x001C1948 File Offset: 0x001BFB48
		private void method_2()
		{
			bool flag = DateTime.Now.Hour == 0 && DateTime.Now.Minute == 0;
			if (flag)
			{
				bool flag2 = DateTime.Now.Second < 3 && this.reset == 0;
				if (flag2)
				{
					DBA.GetDBToDataTable(string.Format("UPDATE TBL_CashDenBu  SET FLD_CheckEarn = 0", new object[0]), "rxjhaccount");
					foreach (Players players in World.allConnectedChars.Values)
					{
						players.FLD_ActionInDay = "";
						players.Player_ThemVoHuan_MoiNgay = 0;
					}
					DBA.GetDBToDataTable(string.Format("UPDATE TBL_XWWL_Char  SET FLD_ActionInDay='', FLD_ThemWuxun_MoiNgay=0", new object[0]), "GameServer");
					DBA.GetDBToDataTable(string.Format("DELETE TBL_HISTORY_SPIN WHERE DATEADD(DAY, 7, FLD_TIME) < GETDATE()", new object[0]), "GameServer");
					DBA.GetDBToDataTable(string.Format("UPDATE TBL_XWWL_Guild SET KichHoatPhoBan = 0", new object[0]), "GameServer");
					bool flag3 = DateTime.Now.DayOfWeek.ToString() == "Monday";
					if (flag3)
					{
						foreach (Players players2 in World.allConnectedChars.Values)
						{
							players2.Player_NhiemVuDaTau_ID = 0;
							players2.Player_NhiemVuDaTau_Level = 0;
							players2.FLD_ActionInWeek = "";
						}
						DBA.GetDBToDataTable(string.Format("UPDATE TBL_XWWL_Char  SET FLD_NhiemVuDaTauID=0, FLD_NhiemVuDaTauLevel=0, FLD_ActionInWeek=''", new object[0]), "GameServer");
					}
					this.reset = 1;
				}
				else
				{
					bool flag4 = DateTime.Now.Second > 3;
					if (flag4)
					{
						this.reset = 0;
					}
				}
			}
			World.WorldTime = DateTime.Now.Hour * 3600 + DateTime.Now.Minute * 60 + DateTime.Now.Second;
			bool flag5 = World.WorldTime >= 19200;
			if (flag5)
			{
				World.WorldTime = 0;
			}
			foreach (Players players3 in World.allConnectedChars.Values)
			{
				bool flag6 = players3.NhanVatToaDo_BanDo == World.EventHangMa_MapID && (World.List_Player_PBHM.Count == 0 || !World.List_Player_PBHM.ContainsKey(players3.UserName));
				if (flag6)
				{
					players3.Mobile(484f, 1734f, 15f, 101, 0);
				}
				bool flag7 = !players3.NhanVatDangDiChuyen;
				if (flag7)
				{
					bool flag8 = players3.ThanNuTrangThai_BatThuong.ContainsKey(48);
					if (flag8)
					{
						players3.NhanVat_HP -= (int)((double)players3.CharacterMax_HP * 0.03);
						bool flag9 = players3.NhanVat_HP <= 0;
						if (flag9)
						{
							players3.NhanVat_HP = 1;
						}
						players3.CapNhat_HP_MP_SP();
					}
					bool flag10 = players3.ThanNuTrangThai_BatThuong.ContainsKey(49);
					if (flag10)
					{
						players3.NhanVat_HP -= (int)((double)players3.CharacterMax_HP * 0.05);
						bool flag11 = players3.NhanVat_HP <= 0;
						if (flag11)
						{
							players3.NhanVat_HP = 1;
						}
						players3.CapNhat_HP_MP_SP();
					}
				}
			}
			foreach (Players players4 in World.allConnectedChars.Values)
			{
				players4.EndOfTitleItems(0, 0);
			}
			bool flag12 = World.WorldBoss_ThoiGianMoCua != "";
			if (flag12)
			{
				string[] array = World.WorldBoss_ThoiGianMoCua.Split(new char[] { 'h' });
				int num = 0;
				int num2 = 0;
				try
				{
					num = int.Parse(array[0]);
					num2 = int.Parse(array[1]);
				}
				catch
				{
				}
				bool flag13 = DateTime.Now.Hour == num && DateTime.Now.Minute == num2 && (DateTime.Now.Second == 0 || DateTime.Now.Second == 1 || DateTime.Now.Second == 2) && World.Check_Day(World.WorldBoss_MoCua_CacNgayTrongTuan) && World.WorldBossEvent == null;
				if (flag13)
				{
					World.WorldBossEvent = new WorldBossClass();
				}
			}
			bool flag14 = World.HonChien_ThoiGianMoCua != "" && World.Check_Day(World.HonChien_MoCua_CacNgayTrongTuan);
			if (flag14)
			{
				string[] array2 = World.HonChien_ThoiGianMoCua.Split(new char[] { 'h' });
				int num3 = 0;
				int num4 = 0;
				try
				{
					num3 = int.Parse(array2[0]);
					num4 = int.Parse(array2[1]);
				}
				catch
				{
				}
				bool flag15 = DateTime.Now.Hour == num3 && DateTime.Now.Minute == num4 && (DateTime.Now.Second == 0 || DateTime.Now.Second == 1 || DateTime.Now.Second == 2) && World.HonChienEvent == null;
				if (flag15)
				{
					World.HonChienEvent = new HonChienNMHClass();
				}
			}
			bool flag16 = World.TheLucChien_ThoiGian_MoCua != "";
			if (flag16)
			{
				bool flag17 = World.TLC_System_New == 1;
				if (flag17)
				{
					bool flag18 = !World.Check_Day(World.TheLucChien_MoCua_CacNgayTrongTuan);
					if (flag18)
					{
						goto IL_926;
					}
					string[] array3 = World.TheLucChien_ThoiGian_MoCua.Split(new char[] { 'h' });
					int num5 = 0;
					int num6 = 0;
					try
					{
						num5 = int.Parse(array3[0]);
						num6 = int.Parse(array3[1]);
					}
					catch
					{
					}
					bool flag19 = !(World.TheLucChien_ThoiGian_MoCua != "") || DateTime.Now.Hour != num5 || DateTime.Now.Minute != num6 || (DateTime.Now.Second != 0 && DateTime.Now.Second != 1 && DateTime.Now.Second != 2) || World.tlcmoi != null;
					if (flag19)
					{
						goto IL_926;
					}
					World.TheLucChien_Progress = 0;
					World.TheLucChien_MidTime = 0;
					World.TheLucChien_ChinhPhai_DiemSo = 0;
					World.TheLucChien_TaPhai_DiemSo = 0;
					World.TheLucChien_ChinhPhai_SoNguoi = 0;
					World.TheLucChien_TaPhai_SoNguoi = 0;
					World.tlcmoi = new EventClassNew();
					using (IEnumerator<Players> enumerator5 = World.allConnectedChars.Values.GetEnumerator())
					{
						while (enumerator5.MoveNext())
						{
							Players players5 = enumerator5.Current;
							bool flag20 = players5.Player_Job_leve >= 2 && !players5.Client.TreoMay;
							if (flag20)
							{
								players5.GuiDi_TheLucChien_LoiMoi_New();
							}
						}
						goto IL_926;
					}
				}
				string[] array4 = World.TheLucChien_ThoiGian_MoCua.Split(new char[] { 'h' });
				int num7 = 0;
				int num8 = 0;
				try
				{
					num7 = int.Parse(array4[0]);
					num8 = int.Parse(array4[1]);
				}
				catch
				{
				}
				bool flag21 = World.WhetherTheCurrentLineIsSilver == 1 && World.TheLucChien_ThoiGian_MoCua != "" && DateTime.Now.Hour == num7 && DateTime.Now.Minute == num8 && (DateTime.Now.Second == 0 || DateTime.Now.Second == 1 || DateTime.Now.Second == 2) && World.eve == null;
				if (flag21)
				{
					World.TheLucChien_Progress = 0;
					World.TheLucChien_MidTime = 0;
					World.TheLucChien_ChinhPhai_DiemSo = 0;
					World.TheLucChien_TaPhai_DiemSo = 0;
					World.TheLucChien_ChinhPhai_SoNguoi = 0;
					World.TheLucChien_TaPhai_SoNguoi = 0;
					World.eve = new EventClass();
					foreach (Players players6 in World.allConnectedChars.Values)
					{
						bool flag22 = players6.Player_Job_leve >= 2 && !players6.Client.TreoMay;
						if (flag22)
						{
							players6.GuiDi_TheLucChien_LoiMoi_New();
						}
					}
				}
				bool flag23 = World.WhetherTheCurrentLineIsSilver == 0 && DateTime.Now.Hour == num7 && DateTime.Now.Minute == num8 && (DateTime.Now.Second == 0 || DateTime.Now.Second == 1 || DateTime.Now.Second == 2);
				if (flag23)
				{
					World.eve = new EventClass();
					foreach (Players players7 in World.allConnectedChars.Values)
					{
						bool flag24 = players7.Player_Job_leve >= 2 && !players7.Client.TreoMay;
						if (flag24)
						{
							players7.RollingAnnouncement(637);
							players7.GuiDi_TheLucChien_LoiMoi_New2();
						}
					}
				}
			}
			IL_926:
			bool flag25 = World.WhetherTheCurrentLineIsSilver == 0 && (DateTime.Now.DayOfWeek.ToString() == "Monday" || DateTime.Now.DayOfWeek.ToString() == "Wednesday" || DateTime.Now.DayOfWeek.ToString() == "Friday") && DateTime.Now.Hour == 21 && DateTime.Now.Minute == 0 && DateTime.Now.Second >= 1 && World.CongThanhChien == null;
			if (flag25)
			{
				foreach (Players players8 in World.allConnectedChars.Values)
				{
					bool flag26 = players8.GangName != string.Empty && players8.NhanVatToaDo_BanDo != 42001;
					if (flag26)
					{
						players8.SendTheCelestialDemonShrineInvitationSilverCoins();
					}
				}
			}
			bool flag27 = World.WhetherTheCurrentLineIsSilver == 1;
			if (flag27)
			{
				DateTime.Now.DayOfWeek.ToString();
				bool flag28 = (DateTime.Now.DayOfWeek.ToString() == "Monday" || DateTime.Now.DayOfWeek.ToString() == "Wednesday" || DateTime.Now.DayOfWeek.ToString() == "Friday") && DateTime.Now.Hour == 21 && DateTime.Now.Minute == 3 && DateTime.Now.Second >= 1;
				if (flag28)
				{
					World.CongThanhChien = new CongThanhClass();
				}
			}
			bool flag29 = World.KinhNghiemGiaTang_BoiSo > 1.0;
			if (flag29)
			{
				bool flag30 = DateTime.Now.Hour == World.ThoiGianBatDau_KinhNghiemLonNhat && DateTime.Now.Minute == 0 && DateTime.Now.Second == 0;
				if (flag30)
				{
					World.KinhNghiem_BoiSo = (int)(World.KinhNghiemGiaTang_BoiSo * (double)World.KinhNghiem_BoiSo);
					World.ToanCucNhacNho("Thông báo", 6, World.KinhNghiemGiaTang_BoiSo.ToString() + "Lần kinh nghiệm mở ra.");
				}
				else
				{
					bool flag31 = DateTime.Now.Hour == World.ThoiGianKetThuc_KinhNghiemLonNhat && DateTime.Now.Minute == 0 && (DateTime.Now.Second == 0 || DateTime.Now.Second == 1 || DateTime.Now.Second == 2);
					if (flag31)
					{
						World.KinhNghiem_BoiSo = ((Config.IniReadValue("GameServer", "KinhNghiem_BoiSo").Trim().Length == 0) ? World.KinhNghiem_BoiSo : int.Parse(Config.IniReadValue("GameServer", "KinhNghiem_BoiSo").Trim()));
						World.ToanCucNhacNho("Thông báo", 6, World.KinhNghiemGiaTang_BoiSo.ToString() + "Lần kinh nghiệm kết thúc.");
					}
				}
			}
			bool flag32 = World.CoDatCuocCash_TrenSanTapPKHayKhong == 1 && World.EVEPVP == null && World.evePlayers != null && World.evePlayers.Count >= 2;
			if (flag32)
			{
				World.EVEPVP = new EvePVPClass(World.evePlayers);
			}
			bool flag33 = DateTime.Now.Hour == World.HeThong_MonChien_Gio && DateTime.Now.Minute == World.HeThong_MonChien_Phut && (DateTime.Now.Second == World.HeThong_MonChien_Giay || DateTime.Now.Second == World.HeThong_MonChien_Giay + 1 || DateTime.Now.Second == World.HeThong_MonChien_Giay + 2) && World.BangChien == null && false;
			if (flag33)
			{
				World.CoMoRa_HeThong_MonChien = 1;
				World.BangChienThang_ID = 0;
				World.BangChien = new X_Bang_Phai_Chien_MonChien();
			}
			try
			{
				bool flag34 = World.BOSSListTime.Count > 1;
				if (flag34)
				{
					for (int i = 0; i < World.BOSSListTime.Count; i++)
					{
						bool flag35 = DateTime.Now.Hour == World.BOSSListTime[i] && DateTime.Now.Minute == 0 && DateTime.Now.Second == 0;
						if (flag35)
						{
							World.NgauNhienBOSS_HeThong();
							break;
						}
					}
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "Random BOSS error  " + ex.Message);
			}
			bool flag36 = World.PhaiChangMoRa_CuuTuyenBanDo == 1.0;
			if (flag36)
			{
				try
				{
					bool flag37 = false;
					bool flag38 = DateTime.Now.Hour == 0 && DateTime.Now.Minute == 0 && DateTime.Now.Second == 0;
					if (flag38)
					{
						World.delNpc(World.VuongLongDiaDo_ID, 15261);
						int num9 = new Random().Next(23002, 24000);
						World.AddNpc(15261, 0f, 0f, num9, "", 0f, 0f, 0);
						World.VuongLongDiaDo_ID = num9;
						flag37 = true;
					}
					bool flag39 = DateTime.Now.Hour == 4 && DateTime.Now.Minute == 0 && DateTime.Now.Second == 0;
					if (flag39)
					{
						World.delNpc(World.VuongLongDiaDo_ID, 15261);
						int num10 = new Random().Next(23002, 24000);
						World.AddNpc(15261, 0f, 0f, num10, "", 0f, 0f, 0);
						World.VuongLongDiaDo_ID = num10;
						flag37 = true;
					}
					bool flag40 = DateTime.Now.Hour == 8 && DateTime.Now.Minute == 0 && DateTime.Now.Second == 0;
					if (flag40)
					{
						World.delNpc(World.VuongLongDiaDo_ID, 15261);
						int num11 = new Random().Next(23002, 24000);
						World.AddNpc(15261, 0f, 0f, num11, "", 0f, 0f, 0);
						World.VuongLongDiaDo_ID = num11;
						flag37 = true;
					}
					bool flag41 = DateTime.Now.Hour == 12 && DateTime.Now.Minute == 0 && DateTime.Now.Second == 0;
					if (flag41)
					{
						World.delNpc(World.VuongLongDiaDo_ID, 15261);
						int num12 = new Random().Next(23002, 24000);
						World.AddNpc(15261, 0f, 0f, num12, "", 0f, 0f, 0);
						World.VuongLongDiaDo_ID = num12;
						flag37 = true;
					}
					bool flag42 = DateTime.Now.Hour == 16 && DateTime.Now.Minute == 0 && DateTime.Now.Second == 0;
					if (flag42)
					{
						World.delNpc(World.VuongLongDiaDo_ID, 15261);
						int num13 = new Random().Next(23002, 24000);
						World.AddNpc(15261, 0f, 0f, num13, "", 0f, 0f, 0);
						World.VuongLongDiaDo_ID = num13;
						flag37 = true;
					}
					bool flag43 = DateTime.Now.Hour == 20 && DateTime.Now.Minute == 0 && DateTime.Now.Second == 0;
					if (flag43)
					{
						World.delNpc(World.VuongLongDiaDo_ID, 15261);
						int num14 = new Random().Next(23002, 24000);
						World.AddNpc(15261, 0f, 0f, num14, "", 0f, 0f, 0);
						World.VuongLongDiaDo_ID = num14;
						flag37 = true;
					}
					bool flag44 = !flag37;
					if (flag44)
					{
						return;
					}
					World.SystemRollingAnnouncement("'BOSS Vương Long 'xuất hiện ở một tầng nào đó của Cửu Tuyền, số Vàng tích lũy của Cửu Tuyền hiện tại là" + (World.VuongLong_GoldCoin / 10000L).ToString() + "万");
				}
				catch
				{
					Form1.WriteLine(1, "BOSS Vương Long lỗi  ");
				}
				bool flag45 = World.ChoTuLuyen_CoMoHayKhong == 1;
				if (flag45)
				{
					bool flag46 = DateTime.Now.Hour == 10 && DateTime.Now.Minute == 0;
					if (flag46)
					{
						bool flag47 = World.ChoTuLuyenMoRa_ID != 1;
						if (flag47)
						{
							World.ChoTuLuyenMoRa_ID = 1;
							World.GuiThongBao("Mở khu vực huấn luyện, nhập ThoiGian [10: 00-10: 20] và luyện tập ThờiGian trong 2 giờ");
						}
					}
					else
					{
						bool flag48 = DateTime.Now.Hour == 10 && DateTime.Now.Minute == 20;
						if (flag48)
						{
							bool flag49 = World.ChoTuLuyenMoRa_ID == 0;
							if (flag49)
							{
								goto IL_1596;
							}
							World.ChoTuLuyenMoRa_ID = 0;
							using (IEnumerator<Players> enumerator9 = World.allConnectedChars.Values.GetEnumerator())
							{
								while (enumerator9.MoveNext())
								{
									Players players9 = enumerator9.Current;
									bool flag50 = players9.NhanVatToaDo_BanDo == 30000 || players9.NhanVatToaDo_BanDo == 30100 || players9.NhanVatToaDo_BanDo == 30200 || players9.NhanVatToaDo_BanDo == 30300;
									if (flag50)
									{
										players9.Mobile(560f, 1550f, 15f, 101, 0);
									}
								}
								goto IL_1596;
							}
						}
						bool flag51 = DateTime.Now.Hour == 18 && DateTime.Now.Minute == 0;
						if (flag51)
						{
							bool flag52 = World.ChoTuLuyenMoRa_ID != 3;
							if (flag52)
							{
								World.ChoTuLuyenMoRa_ID = 3;
								World.GuiThongBao("Mở khu vực luyện tập, vào ThoiGian [18: 00-18: 20], và luyện tập ThờiGian trong 2 giờ");
							}
						}
						else
						{
							bool flag53 = DateTime.Now.Hour == 18 && DateTime.Now.Minute == 20;
							if (flag53)
							{
								bool flag54 = World.ChoTuLuyenMoRa_ID == 0;
								if (flag54)
								{
									goto IL_1596;
								}
								World.ChoTuLuyenMoRa_ID = 0;
								using (IEnumerator<Players> enumerator10 = World.allConnectedChars.Values.GetEnumerator())
								{
									while (enumerator10.MoveNext())
									{
										Players players10 = enumerator10.Current;
										bool flag55 = players10.NhanVatToaDo_BanDo == 30000 || players10.NhanVatToaDo_BanDo == 30100 || players10.NhanVatToaDo_BanDo == 30200 || players10.NhanVatToaDo_BanDo == 30300;
										if (flag55)
										{
											players10.Mobile(560f, 1550f, 15f, 101, 0);
										}
									}
									goto IL_1596;
								}
							}
							bool flag56 = DateTime.Now.Hour == 22 && DateTime.Now.Minute == 0;
							if (flag56)
							{
								bool flag57 = World.ChoTuLuyenMoRa_ID != 4;
								if (flag57)
								{
									World.ChoTuLuyenMoRa_ID = 4;
									World.GuiThongBao("Mở khu vực huấn luyện, vào ThoiGian [22: 00-22: 20], và luyện tập ThờiGian trong 2 giờ");
								}
							}
							else
							{
								bool flag58 = DateTime.Now.Hour == 22 && DateTime.Now.Minute == 20 && World.ChoTuLuyenMoRa_ID != 0;
								if (flag58)
								{
									World.ChoTuLuyenMoRa_ID = 0;
									foreach (Players players11 in World.allConnectedChars.Values)
									{
										bool flag59 = players11.NhanVatToaDo_BanDo == 30000 || players11.NhanVatToaDo_BanDo == 30100 || players11.NhanVatToaDo_BanDo == 30200 || players11.NhanVatToaDo_BanDo == 30300;
										if (flag59)
										{
											players11.Mobile(560f, 1550f, 15f, 101, 0);
										}
									}
								}
							}
						}
					}
				}
				IL_1596:
				bool flag60 = World.TreoMayX2_ThoiGian.Length > 0 && !Buffer.IsEquals(World.TreoMayX2_ThoiGian, "0");
				if (flag60)
				{
					string[] array5 = World.TreoMayX2_ThoiGian.Split(new char[] { ';' });
					bool flag61 = DateTime.Now.Hour == int.Parse(array5[0]) && DateTime.Now.Minute == 0 && !World.BOSSKhuVucKep_CoBatHayKhong && !Buffer.IsEquals(World.TreoMayX2_KhuVucBOSS, "0");
					if (flag61)
					{
						string[] array6 = World.TreoMayX2_KhuVucBOSS.Split(new char[] { ';' });
						bool flag62 = array6.Length > 1;
						if (flag62)
						{
							World.GuiThongBao("Khu vực được chỉ định nhân đôi TreoMay và HAPPY BOSSThoiGian bắt đầu, địa điểm: Khu vực bến tàu Novice South Gate.");
							World.BOSSKhuVucKep_CoBatHayKhong = true;
							string[] array7 = array6;
							for (int j = 0; j < array7.Length; j++)
							{
								World.AddNpc(int.Parse(array7[j]), (float)RNG.Next(-40, 720), (float)RNG.Next(970, 1360), 101, "", 0f, 0f, 0);
							}
						}
					}
					bool flag63 = DateTime.Now.Hour == int.Parse(array5[1]) && DateTime.Now.Minute == 0 && World.BOSSKhuVucKep_CoBatHayKhong && !Buffer.IsEquals(World.TreoMayX2_KhuVucBOSS, "0");
					if (flag63)
					{
						string[] array8 = World.TreoMayX2_KhuVucBOSS.Split(new char[] { ';' });
						bool flag64 = array8.Length > 1;
						if (flag64)
						{
							World.GuiThongBao("Khu vực được chỉ định nhân đôi TreoMay và HAPPY BOSSThoiGianKetThuc.");
							World.BOSSKhuVucKep_CoBatHayKhong = false;
							string[] array9 = array8;
							foreach (string text in array9)
							{
								World.delNpc(101, int.Parse(text));
							}
						}
					}
				}
			}
		}

		// Token: 0x060013BF RID: 5055 RVA: 0x001C3268 File Offset: 0x001C1468
		public static void PortReplacementNotice()
		{
			foreach (object obj in WGServer.clients)
			{
				WGSockClient wgsockClient = (WGSockClient)obj;
				wgsockClient.Sendd("更新服务器端口|" + World.GameServerPort1.ToString());
			}
		}

		// Token: 0x060013C0 RID: 5056 RVA: 0x001C32DC File Offset: 0x001C14DC
		public static void PortReplacementNotice(string string_0)
		{
			foreach (object obj in WGServer.clients)
			{
				WGHandler wghandler = (WGHandler)obj;
				bool flag = wghandler.ServerId == string_0;
				if (flag)
				{
					wghandler.Sendd("更新服务器端口|" + World.GameServerPort1.ToString());
				}
			}
		}

		// Token: 0x060013C1 RID: 5057 RVA: 0x001C3364 File Offset: 0x001C1564
		public World()
		{
			string text = "null";
			try
			{
				text = "method_2";
				Timer1.DelayCall(TimeSpan.FromMilliseconds(1000.0), TimeSpan.FromMilliseconds(1000.0), new TimerCallback(this.method_2));
				text = "method_1";
				Timer1.DelayCall(TimeSpan.FromMilliseconds(3000.0), TimeSpan.FromMilliseconds(3000.0), new TimerCallback(this.method_1));
				text = "AutoCheckingDatabase";
				Timer1.DelayCall(TimeSpan.FromMilliseconds(30000.0), TimeSpan.FromMilliseconds(30000.0), new TimerCallback(this.AutoCheckingDatabase));
				text = "AutoChecking5Seccond";
				Timer1.DelayCall(TimeSpan.FromMilliseconds(5000.0), TimeSpan.FromMilliseconds(5000.0), new TimerCallback(this.AutoChecking5Seccond));
				Form1.WriteLine(2, "Start World Timer");
				Timer1.DelayCall(TimeSpan.FromMilliseconds(1500.0), TimeSpan.FromMilliseconds(1500.0), new TimerCallback(this.Auto_OffLine_Timer));
				Timer1.DelayCall(TimeSpan.FromMilliseconds(60000.0), TimeSpan.FromMilliseconds(60000.0), new TimerCallback(this.WorldTimerOneMinute));
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, string.Concat(new object[] { "World Timer Error [", text, "] : ", ex }));
			}
		}

		// Token: 0x060013C2 RID: 5058 RVA: 0x001C3510 File Offset: 0x001C1710
		public void WorldTimer()
		{
			string text = "null";
			try
			{
				text = "AutoChecking5Seccond";
				Timer1.DelayCall(TimeSpan.FromMilliseconds(5000.0), TimeSpan.FromMilliseconds(5000.0), new TimerCallback(this.AutoChecking5Seccond));
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, string.Concat(new object[] { "World Timer Error [", text, "] : ", ex }));
			}
		}

		// Token: 0x060013C3 RID: 5059 RVA: 0x001C359C File Offset: 0x001C179C
		public static void NgauNhienBOSS_HeThong()
		{
			try
			{
				string text = string.Empty;
				int num = 0;
				int num2 = 0;
				Dictionary<int, NpcClass> dictionary = new Dictionary<int, NpcClass>();
				int num3 = 1;
				foreach (NpcClass npcClass in MapClass.GetnpcTemplate(101).Values)
				{
					bool flag = npcClass.IsNpc != 1;
					if (flag)
					{
						dictionary.Add(num3, npcClass);
						num3++;
					}
				}
				int num4 = RNG.Next(1, dictionary.Count - 1);
				NpcClass npcClass2;
				bool flag2 = dictionary.TryGetValue(num4, out npcClass2);
				if (flag2)
				{
					int num5 = 0;
					foreach (MonSterClss monSterClss in World.MonSter.Values)
					{
						bool flag3 = monSterClss.FLD_BOSS == 1 && monSterClss.FLD_PID != 15584;
						if (flag3)
						{
							float num6 = npcClass2.Rxjh_X + (float)num5;
							float num7 = npcClass2.Rxjh_Y - (float)num5;
							World.AddNpc(monSterClss.FLD_PID, num6, num7, 101, "", 0f, 0f, 0);
							num = (int)npcClass2.Rxjh_X;
							num2 = (int)npcClass2.Rxjh_Y;
							text = monSterClss.Name;
							num5 += 10;
						}
					}
					foreach (Players players in World.allConnectedChars.Values)
					{
						bool flag4 = !players.Client.TreoMay;
						if (flag4)
						{
							players.GuiDi_TruyenAm_TinTuc(players, string.Concat(new object[]
							{
								text.Replace("\r", string.Empty),
								"  携带大量宝物出现在泫勃派",
								num,
								",",
								num2,
								"."
							}), 4);
						}
					}
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "NgauNhienBOSS_HeThong tải NPCSoLieu  error：" + ((ex != null) ? ex.ToString() : null));
			}
		}

		// Token: 0x060013C4 RID: 5060 RVA: 0x00006BA0 File Offset: 0x00004DA0
		public void SetScript()
		{
			World.ScriptClass = new ScriptClass();
		}

		// Token: 0x060013C5 RID: 5061 RVA: 0x001C3838 File Offset: 0x001C1A38
		public static void ToanCucNhacNho(string string_0, int int_0, string string_1)
		{
			foreach (Players players in World.allConnectedChars.Values)
			{
				bool flag = !players.Client.TreoMay;
				if (flag)
				{
					players.GameMessage(string_1, int_0, "");
				}
			}
		}

		// Token: 0x060013C6 RID: 5062 RVA: 0x001C38AC File Offset: 0x001C1AAC
		public static void Set_UpgradeItem_Config()
		{
			string text = "Get the UpgradeItem configuration file path";
			try
			{
				World.CuongHoaRandomRate = ((Config.IniReadValueUpgrade("UpgradeServer", "CuongHoaRandomRate").Trim().Length == 0) ? World.CuongHoaRandomRate : Config.IniReadValueUpgrade("UpgradeServer", "CuongHoaRandomRate").Trim());
				World.CuongHoaSuccessRate = ((Config.IniReadValueUpgrade("UpgradeServer", "CuongHoaSuccessRate").Trim().Length == 0) ? World.CuongHoaSuccessRate : Config.IniReadValueUpgrade("UpgradeServer", "CuongHoaSuccessRate").Trim());
				World.CuongHoa1_3ControlRate = ((Config.IniReadValueUpgrade("UpgradeServer", "CuongHoa1_3ControlRate").Trim().Length == 0) ? World.CuongHoa1_3ControlRate : Config.IniReadValueUpgrade("UpgradeServer", "CuongHoa1_3ControlRate").Trim());
				World.CuongHoa1_3RandomRate = ((Config.IniReadValueUpgrade("UpgradeServer", "CuongHoa1_3RandomRate").Trim().Length == 0) ? World.CuongHoa1_3RandomRate : Config.IniReadValueUpgrade("UpgradeServer", "CuongHoa1_3RandomRate").Trim());
				World.HopThanhRandomRate = ((Config.IniReadValueUpgrade("UpgradeServer", "HopThanhRandomRate").Trim().Length == 0) ? World.HopThanhRandomRate : Config.IniReadValueUpgrade("UpgradeServer", "HopThanhRandomRate").Trim());
				World.HopThanhSuccessRate = ((Config.IniReadValueUpgrade("UpgradeServer", "HopThanhSuccessRate").Trim().Length == 0) ? World.HopThanhSuccessRate : Config.IniReadValueUpgrade("UpgradeServer", "HopThanhSuccessRate").Trim());
				World.HopThanh_TLD_RandomRate = ((Config.IniReadValueUpgrade("UpgradeServer", "HopThanh_TLD_RandomRate").Trim().Length == 0) ? World.HopThanh_TLD_RandomRate : Config.IniReadValueUpgrade("UpgradeServer", "HopThanh_TLD_RandomRate").Trim());
				World.HopThanh_TLD_SuccessRate = ((Config.IniReadValueUpgrade("UpgradeServer", "HopThanh_TLD_SuccessRate").Trim().Length == 0) ? World.HopThanh_TLD_SuccessRate : Config.IniReadValueUpgrade("UpgradeServer", "HopThanh_TLD_SuccessRate").Trim());
				World.ThuocTinhRandomRate = ((Config.IniReadValueUpgrade("UpgradeServer", "ThuocTinhRandomRate").Trim().Length == 0) ? World.ThuocTinhRandomRate : Config.IniReadValueUpgrade("UpgradeServer", "ThuocTinhRandomRate").Trim());
				World.ThuocTinhSuccessRate = ((Config.IniReadValueUpgrade("UpgradeServer", "ThuocTinhSuccessRate").Trim().Length == 0) ? World.ThuocTinhSuccessRate : Config.IniReadValueUpgrade("UpgradeServer", "ThuocTinhSuccessRate").Trim());
				World.ThuocTinh1_3ControlRate = ((Config.IniReadValueUpgrade("UpgradeServer", "ThuocTinh1_3ControlRate").Trim().Length == 0) ? World.ThuocTinh1_3ControlRate : Config.IniReadValueUpgrade("UpgradeServer", "ThuocTinh1_3ControlRate").Trim());
				World.ThuocTinh1_3RandomRate = ((Config.IniReadValueUpgrade("UpgradeServer", "ThuocTinh1_3RandomRate").Trim().Length == 0) ? World.ThuocTinh1_3RandomRate : Config.IniReadValueUpgrade("UpgradeServer", "ThuocTinh1_3RandomRate").Trim());
				World.HaCapRandomRate = ((Config.IniReadValueUpgrade("UpgradeServer", "HaCapRandomRate").Trim().Length == 0) ? World.HaCapRandomRate : Config.IniReadValueUpgrade("UpgradeServer", "HaCapRandomRate").Trim());
				World.HaCapSuccessRate = ((Config.IniReadValueUpgrade("UpgradeServer", "HaCapSuccessRate").Trim().Length == 0) ? World.HaCapSuccessRate : Config.IniReadValueUpgrade("UpgradeServer", "HaCapSuccessRate").Trim());
				World.HaCap_Level_Max = ((Config.IniReadValueUpgrade("UpgradeServer", "HaCap_Level_Max").Trim().Length == 0) ? World.HaCap_Level_Max : int.Parse(Config.IniReadValueUpgrade("UpgradeServer", "HaCap_Level_Max").Trim()));
				World.TrungCapRandomRate = ((Config.IniReadValueUpgrade("UpgradeServer", "TrungCapRandomRate").Trim().Length == 0) ? World.TrungCapRandomRate : Config.IniReadValueUpgrade("UpgradeServer", "TrungCapRandomRate").Trim());
				World.TrungCapSuccessRate = ((Config.IniReadValueUpgrade("UpgradeServer", "TrungCapSuccessRate").Trim().Length == 0) ? World.TrungCapSuccessRate : Config.IniReadValueUpgrade("UpgradeServer", "TrungCapSuccessRate").Trim());
				World.AoChoangRandomRate = ((Config.IniReadValueUpgrade("UpgradeServer", "AoChoangRandomRate").Trim().Length == 0) ? World.AoChoangRandomRate : Config.IniReadValueUpgrade("UpgradeServer", "AoChoangRandomRate").Trim());
				World.AoChoangSuccessRate = ((Config.IniReadValueUpgrade("UpgradeServer", "AoChoangSuccessRate").Trim().Length == 0) ? World.AoChoangSuccessRate : Config.IniReadValueUpgrade("UpgradeServer", "AoChoangSuccessRate").Trim());
				World.AoChoangCuongHoa_TieuHao_LoaiHinh = ((Config.IniReadValueUpgrade("UpgradeServer", "AoChoangCuongHoa_TieuHao_LoaiHinh").Trim().Length == 0) ? World.AoChoangCuongHoa_TieuHao_LoaiHinh : int.Parse(Config.IniReadValueUpgrade("UpgradeServer", "AoChoangCuongHoa_TieuHao_LoaiHinh").Trim()));
				World.AoChoangCuongHoa_TieuHao_SoLuong = ((Config.IniReadValueUpgrade("UpgradeServer", "AoChoangCuongHoa_TieuHao_SoLuong").Trim().Length == 0) ? World.AoChoangCuongHoa_TieuHao_SoLuong : int.Parse(Config.IniReadValueUpgrade("UpgradeServer", "AoChoangCuongHoa_TieuHao_SoLuong").Trim()));
				World.PhanGiaiAoChoang_TieuHao_LoaiHinh = ((Config.IniReadValueUpgrade("UpgradeServer", "PhanGiaiAoChoang_TieuHao_LoaiHinh").Trim().Length == 0) ? World.PhanGiaiAoChoang_TieuHao_LoaiHinh : int.Parse(Config.IniReadValueUpgrade("UpgradeServer", "PhanGiaiAoChoang_TieuHao_LoaiHinh").Trim()));
				World.PhanGiaiAoChoang_TieuHao_SoLuong = ((Config.IniReadValueUpgrade("UpgradeServer", "PhanGiaiAoChoang_TieuHao_SoLuong").Trim().Length == 0) ? World.PhanGiaiAoChoang_TieuHao_SoLuong : int.Parse(Config.IniReadValueUpgrade("UpgradeServer", "PhanGiaiAoChoang_TieuHao_SoLuong").Trim()));
				World.ChuyenCHAoChoang_TieuHao_LoaiHinh = ((Config.IniReadValueUpgrade("UpgradeServer", "ChuyenCHAoChoang_TieuHao_LoaiHinh").Trim().Length == 0) ? World.ChuyenCHAoChoang_TieuHao_LoaiHinh : int.Parse(Config.IniReadValueUpgrade("UpgradeServer", "ChuyenCHAoChoang_TieuHao_LoaiHinh").Trim()));
				World.ChuyenCHAoChoang_TieuHao_SoLuong = ((Config.IniReadValueUpgrade("UpgradeServer", "ChuyenCHAoChoang_TieuHao_SoLuong").Trim().Length == 0) ? World.ChuyenCHAoChoang_TieuHao_SoLuong : int.Parse(Config.IniReadValueUpgrade("UpgradeServer", "ChuyenCHAoChoang_TieuHao_SoLuong").Trim()));
				World.CuongHoa_HeavenPetRandomRate = ((Config.IniReadValueUpgrade("UpgradeServer", "CuongHoa_HeavenPetRandomRate").Trim().Length == 0) ? World.CuongHoa_HeavenPetRandomRate : Config.IniReadValueUpgrade("UpgradeServer", "CuongHoa_HeavenPetRandomRate").Trim());
				World.CuongHoa_HeavenPetSuccessRate = ((Config.IniReadValueUpgrade("UpgradeServer", "CuongHoa_HeavenPetSuccessRate").Trim().Length == 0) ? World.CuongHoa_HeavenPetSuccessRate : Config.IniReadValueUpgrade("UpgradeServer", "CuongHoa_HeavenPetSuccessRate").Trim());
				World.TienHoa_HeavenPetRandomRate = ((Config.IniReadValueUpgrade("UpgradeServer", "TienHoa_HeavenPetRandomRate").Trim().Length == 0) ? World.TienHoa_HeavenPetRandomRate : Config.IniReadValueUpgrade("UpgradeServer", "TienHoa_HeavenPetRandomRate").Trim());
				World.TienHoa_HeavenPetSuccessRate = ((Config.IniReadValueUpgrade("UpgradeServer", "TienHoa_HeavenPetSuccessRate").Trim().Length == 0) ? World.TienHoa_HeavenPetSuccessRate : Config.IniReadValueUpgrade("UpgradeServer", "TienHoa_HeavenPetSuccessRate").Trim());
				World.TienHoa_HeavenPet_CungLoaiTangThemRate = ((Config.IniReadValueUpgrade("UpgradeServer", "TienHoa_HeavenPet_CungLoaiTangThemRate").Trim().Length == 0) ? World.TienHoa_HeavenPet_CungLoaiTangThemRate : int.Parse(Config.IniReadValueUpgrade("UpgradeServer", "TienHoa_HeavenPet_CungLoaiTangThemRate").Trim()));
				World.CuongHoa_TrangSucRandomRate = ((Config.IniReadValueUpgrade("UpgradeServer", "CuongHoa_TrangSucRandomRate").Trim().Length == 0) ? World.CuongHoa_TrangSucRandomRate : Config.IniReadValueUpgrade("UpgradeServer", "CuongHoa_TrangSucRandomRate").Trim());
				World.CuongHoa_TrangSucSuccessRate = ((Config.IniReadValueUpgrade("UpgradeServer", "CuongHoa_TrangSucSuccessRate").Trim().Length == 0) ? World.CuongHoa_TrangSucSuccessRate : Config.IniReadValueUpgrade("UpgradeServer", "CuongHoa_TrangSucSuccessRate").Trim());
				World.NangCap_PhamChatTrangBi_RandomRate = ((Config.IniReadValueUpgrade("UpgradeServer", "NangCap_PhamChatTrangBi_RandomRate").Trim().Length == 0) ? World.NangCap_PhamChatTrangBi_RandomRate : Config.IniReadValueUpgrade("UpgradeServer", "NangCap_PhamChatTrangBi_RandomRate").Trim());
				World.NangCap_PhamChatTrangBi_KhaTotRate = ((Config.IniReadValueUpgrade("UpgradeServer", "NangCap_PhamChatTrangBi_KhaTotRate").Trim().Length == 0) ? World.NangCap_PhamChatTrangBi_KhaTotRate : Config.IniReadValueUpgrade("UpgradeServer", "NangCap_PhamChatTrangBi_KhaTotRate").Trim());
				World.NangCap_PhamChatTrangBi_CaoCapRate = ((Config.IniReadValueUpgrade("UpgradeServer", "NangCap_PhamChatTrangBi_CaoCapRate").Trim().Length == 0) ? World.NangCap_PhamChatTrangBi_CaoCapRate : Config.IniReadValueUpgrade("UpgradeServer", "NangCap_PhamChatTrangBi_CaoCapRate").Trim());
				World.NangCap_PhamChatTrangSuc_KhaTotRate = ((Config.IniReadValueUpgrade("UpgradeServer", "NangCap_PhamChatTrangSuc_KhaTotRate").Trim().Length == 0) ? World.NangCap_PhamChatTrangSuc_KhaTotRate : Config.IniReadValueUpgrade("UpgradeServer", "NangCap_PhamChatTrangSuc_KhaTotRate").Trim());
				World.NangCap_PhamChatTrangSuc_CaoCapRate = ((Config.IniReadValueUpgrade("UpgradeServer", "NangCap_PhamChatTrangSuc_CaoCapRate").Trim().Length == 0) ? World.NangCap_PhamChatTrangSuc_CaoCapRate : Config.IniReadValueUpgrade("UpgradeServer", "NangCap_PhamChatTrangSuc_CaoCapRate").Trim());
				World.NangCap_ThanChau_RandomRate = ((Config.IniReadValueUpgrade("UpgradeServer", "NangCap_ThanChau_RandomRate").Trim().Length == 0) ? World.NangCap_ThanChau_RandomRate : Config.IniReadValueUpgrade("UpgradeServer", "NangCap_ThanChau_RandomRate").Trim());
				World.NangCap_ThanChau_SuccessRate = ((Config.IniReadValueUpgrade("UpgradeServer", "NangCap_ThanChau_SuccessRate").Trim().Length == 0) ? World.NangCap_ThanChau_SuccessRate : Config.IniReadValueUpgrade("UpgradeServer", "NangCap_ThanChau_SuccessRate").Trim());
				World.ApHeavenPet_ControlRate = ((Config.IniReadValueUpgrade("UpgradeServer", "ApHeavenPet_ControlRate").Trim().Length == 0) ? World.ApHeavenPet_ControlRate : Config.IniReadValueUpgrade("UpgradeServer", "ApHeavenPet_ControlRate").Trim());
				World.ApNormalPet_ControlRate = ((Config.IniReadValueUpgrade("UpgradeServer", "ApNormalPet_ControlRate").Trim().Length == 0) ? World.ApNormalPet_ControlRate : Config.IniReadValueUpgrade("UpgradeServer", "ApNormalPet_ControlRate").Trim());
				World.ShowRate_OpDo = ((Config.IniReadValueUpgrade("UpgradeServer", "ShowRate_OpDo").Trim().Length == 0) ? World.ShowRate_OpDo : int.Parse(Config.IniReadValueUpgrade("UpgradeServer", "ShowRate_OpDo").Trim()));
			}
			catch (Exception ex)
			{
				Form1.WriteLine(100, "Configuration file  Upgrade_Config.ini  Configuration error:" + ex.Message);
				Form1.WriteLine(100, "In the settings:  " + text);
			}
		}

		// Token: 0x060013C7 RID: 5063 RVA: 0x001C42EC File Offset: 0x001C24EC
		public void SetConfig()
		{
			string text = "Get the configuration file path";
			try
			{
				Config.Path = Application.StartupPath + "\\Gsconfig.ini";
				World.MainServer = ((Config.IniReadValue("GameServer", "MainServer").Trim().Length == 0) ? World.MainServer : int.Parse(Config.IniReadValue("GameServer", "MainServer").Trim()));
				World.MaximumNumberOfConnectionsToTheGameLoginPort = ((Config.IniReadValue("GameServer", "MaximumNumberOfConnectionsToTheGameLoginPort").Length == 0) ? World.MaximumNumberOfConnectionsToTheGameLoginPort : int.Parse(Config.IniReadValue("GameServer", "MaximumNumberOfConnectionsToTheGameLoginPort")));
				World.MaximumConnectionTimeOfTheGameLoginPort = ((Config.IniReadValue("GameServer", "MaximumConnectionTimeOfTheGameLoginPort").Length == 0) ? World.MaximumConnectionTimeOfTheGameLoginPort : int.Parse(Config.IniReadValue("GameServer", "MaximumConnectionTimeOfTheGameLoginPort")));
				World.AutomaticConnectionTime = ((Config.IniReadValue("GameServer", "AutomaticConnectionTime").Length == 0) ? World.AutomaticConnectionTime : int.Parse(Config.IniReadValue("GameServer", "AutomaticConnectionTime")));
				World.BlockIP = Config.IniReadValue("GameServer", "BlockIP").Trim().ToLower() == "true";
				World.AutomaticallyOpenTheConnection = Config.IniReadValue("GameServer", "AutomaticallyOpenTheConnection").Trim().ToLower() == "true";
				World.SoLuongKetNoi_ToiDaChoPhep = ((Config.IniReadValue("GameServer", "SoLuongKetNoi_ToiDaChoPhep").Length == 0) ? World.SoLuongKetNoi_ToiDaChoPhep : int.Parse(Config.IniReadValue("GameServer", "SoLuongKetNoi_ToiDaChoPhep")));
				World.ForwarderGatewayServicePort = ((Config.IniReadValue("GameServer", "ForwarderGatewayServicePort").Trim().Length == 0) ? World.ForwarderGatewayServicePort : int.Parse(Config.IniReadValue("GameServer", "ForwarderGatewayServicePort").Trim()));
				World.Disconnect = Config.IniReadValue("GameServer", "Disconnect").Trim().ToLower() == "true";
				World.AddToFilterList = Config.IniReadValue("GameServer", "AddToFilterList").Trim().ToLower() == "true";
				World.CloseTheConnection = Config.IniReadValue("GameServer", "CloseTheConnection").Trim().ToLower() == "true";
				World.Key = Config.IniReadValue("GameServer", "Key").Trim();
				World.KinhNghiem_BoiSo = ((Config.IniReadValue("GameServer", "KinhNghiem_BoiSo").Trim().Length == 0) ? World.KinhNghiem_BoiSo : int.Parse(Config.IniReadValue("GameServer", "KinhNghiem_BoiSo").Trim()));
				World.Tien_BoiSo = ((Config.IniReadValue("GameServer", "Tien_BoiSo").Trim().Length == 0) ? World.Tien_BoiSo : int.Parse(Config.IniReadValue("GameServer", "Tien_BoiSo").Trim()));
				World.TyLe_HapHon = ((Config.IniReadValue("GameServer", "TyLe_HapHon").Trim().Length == 0) ? World.TyLe_HapHon : int.Parse(Config.IniReadValue("GameServer", "TyLe_HapHon").Trim()));
				World.LichLuyenBoiSo = ((Config.IniReadValue("GameServer", "LichLuyenBoiSo").Trim().Length == 0) ? World.LichLuyenBoiSo : int.Parse(Config.IniReadValue("GameServer", "LichLuyenBoiSo").Trim()));
				World.ThangThien_LichLuyen_BoiSo = ((Config.IniReadValue("GameServer", "ThangThien_LichLuyen_BoiSo").Trim().Length == 0) ? World.ThangThien_LichLuyen_BoiSo : double.Parse(Config.IniReadValue("GameServer", "ThangThien_LichLuyen_BoiSo").Trim()));
				World.TiLe_Rot = ((Config.IniReadValue("GameServer", "TiLe_Rot").Trim().Length == 0) ? World.TiLe_Rot : int.Parse(Config.IniReadValue("GameServer", "TiLe_Rot").Trim()));
				World.MaximumOnline = ((Config.IniReadValue("GameServer", "MaximumOnline").Trim().Length == 0) ? World.MaximumOnline : int.Parse(Config.IniReadValue("GameServer", "MaximumOnline").Trim()));
                // World.Hengio_tat_batsv = ((Config.IniReadValue("GameServer", "Hengio_tat_batsv").Trim().Length == 0) ? World.Hengio_tat_batsv : int.Parse(Config.IniReadValue("GameServer", "Hengio_tat_batsv").Trim()));
                //World.Hengio_tat_batsv = ((Config.IniReadValue("GameServer", "Hengio_tat_batsv").Trim().Length == 0) ? Hengio_tat_batsv : int.Parse(Config.IniReadValue("GameServer", "Hengio_tat_batsv").Trim()));

                World.ServerGroupID = ((Config.IniReadValue("GameServer", "ServerGroupID").Trim().Length == 0) ? World.ServerGroupID : int.Parse(Config.IniReadValue("GameServer", "ServerGroupID").Trim()));
				World.ServerID = ((Config.IniReadValue("GameServer", "ServerID").Trim().Length == 0) ? World.ServerID : int.Parse(Config.IniReadValue("GameServer", "ServerID").Trim()));
				World.GameServerPort = ((Config.IniReadValue("GameServer", "GameServerPort").Trim().Length == 0) ? World.GameServerPort : int.Parse(Config.IniReadValue("GameServer", "GameServerPort").Trim()));
				World.BaibaogeServerPort = ((Config.IniReadValue("GameServer", "BaibaogeServerPort").Trim().Length == 0) ? World.BaibaogeServerPort : int.Parse(Config.IniReadValue("GameServer", "BaibaogeServerPort").Trim()));
				World.AccountVerificationServerPort = ((Config.IniReadValue("GameServer", "AccountVerificationServerPort").Trim().Length == 0) ? World.AccountVerificationServerPort : int.Parse(Config.IniReadValue("GameServer", "AccountVerificationServerPort").Trim()));
				World.AccountVerificationServerIP = Config.IniReadValue("GameServer", "AccountVerificationServerIP").Trim();
				World.BaibaoCourtAddress = Config.IniReadValue("GameServer", "BaibaoCourtAddress").Trim();
				World.ServerName = Config.IniReadValue("GameServer", "ServerName").Trim();
				World.VIPLine = ((Config.IniReadValue("GameServer", "VIPLine").Trim().Length != 0) ? int.Parse(Config.IniReadValue("GameServer", "VIPLine").Trim()) : 0);
				World.AutGC = ((Config.IniReadValue("GameServer", "AutGC").Trim().Length == 0) ? World.AutGC : int.Parse(Config.IniReadValue("GameServer", "AutGC").Trim()));
				World.PacketTitle = ((Config.IniReadValue("GameServer", "PacketTitle").Trim().Length != 0) ? int.Parse(Config.IniReadValue("GameServer", "PacketTitle").Trim()) : 0);
				World.Script = ((Config.IniReadValue("GameServer", "Script").Trim().Length == 0) ? World.Script : int.Parse(Config.IniReadValue("GameServer", "Script").Trim()));
				World.SuTuHong_Max_SoLuong = ((Config.IniReadValue("GameServer", "SuTuHong_Max_SoLuong").Length == 0) ? 50 : int.Parse(Config.IniReadValue("GameServer", "SuTuHong_Max_SoLuong")));
				World.TyLe_HopThanh = ((Config.IniReadValue("GameServer", "TyLe_HopThanh").Length == 0) ? World.TyLe_HopThanh : double.Parse(Config.IniReadValue("GameServer", "TyLe_HopThanh")));
				World.TyLe_CuongHoa = ((Config.IniReadValue("GameServer", "TyLe_CuongHoa").Length == 0) ? World.TyLe_CuongHoa : double.Parse(Config.IniReadValue("GameServer", "TyLe_CuongHoa")));
				World.TyLe_ThuocTinh = ((Config.IniReadValue("GameServer", "TyLe_ThuocTinh").Length == 0) ? World.TyLe_ThuocTinh : double.Parse(Config.IniReadValue("GameServer", "TyLe_ThuocTinh")));
				World.TyLe_PhuHon = ((Config.IniReadValue("GameServer", "TyLe_PhuHon").Length == 0) ? World.TyLe_PhuHon : double.Parse(Config.IniReadValue("GameServer", "TyLe_PhuHon")));
				World.TyLe_GiaCong_TrangSuc = ((Config.IniReadValue("GameServer", "TyLe_GiaCong_TrangSuc").Length == 0) ? World.TyLe_GiaCong_TrangSuc : double.Parse(Config.IniReadValue("GameServer", "TyLe_GiaCong_TrangSuc")));
				World.TyLe_TangCuong_AoChoang = ((Config.IniReadValue("GameServer", "TyLe_TangCuong_AoChoang").Length == 0) ? World.TyLe_TangCuong_AoChoang : double.Parse(Config.IniReadValue("GameServer", "TyLe_TangCuong_AoChoang")));
				World.TyLe_NangCap_ThietBi = ((Config.IniReadValue("GameServer", "TyLe_NangCap_ThietBi").Length == 0) ? World.TyLe_NangCap_ThietBi : double.Parse(Config.IniReadValue("GameServer", "TyLe_NangCap_ThietBi")));
				World.TyLe_NangCap_TrangSuc = ((Config.IniReadValue("GameServer", "TyLe_NangCap_TrangSuc").Length == 0) ? World.TyLe_NangCap_TrangSuc : double.Parse(Config.IniReadValue("GameServer", "TyLe_NangCap_TrangSuc")));
				World.Cash_HopThanh = ((Config.IniReadValue("GameServer", "Cash_HopThanh").Trim().Length == 0) ? World.Cash_HopThanh : int.Parse(Config.IniReadValue("GameServer", "Cash_HopThanh").Trim()));
				World.Encrypt = ((Config.IniReadValue("GameServer", "Encrypt").Trim().Length == 0) ? World.Encrypt : int.Parse(Config.IniReadValue("GameServer", "Encrypt").Trim()));
				World.EncryptionKey = Config.IniReadValue("GameServer", "EncryptionKey").Trim();
				World.VersionVerificationTime = ((Config.IniReadValue("GameServer", "VersionVerificationTime").Trim().Length == 0) ? World.VersionVerificationTime : int.Parse(Config.IniReadValue("GameServer", "VersionVerificationTime").Trim()));
				World.VipThongBaoTrucTuyen = ((Config.IniReadValue("GameServer", "VipThongBaoTrucTuyen").Trim().Length == 0) ? World.VipThongBaoTrucTuyen : int.Parse(Config.IniReadValue("GameServer", "VipThongBaoTrucTuyen").Trim()));
				World.NoiDung_VipThongBaoTrucTuyen = ((Config.IniReadValue("GameServer", "NoiDung_VipThongBaoTrucTuyen").Trim().Length == 0) ? World.NoiDung_VipThongBaoTrucTuyen : Config.IniReadValue("GameServer", "NoiDung_VipThongBaoTrucTuyen").Trim());
				World.VIP_BanDo = Config.IniReadValue("GameServer", "VIP_BanDo").Trim();
				World.ThongBaoTrucTuyen_BinhThuong = ((Config.IniReadValue("GameServer", "ThongBaoTrucTuyen_BinhThuong").Trim().Length == 0) ? World.ThongBaoTrucTuyen_BinhThuong : int.Parse(Config.IniReadValue("GameServer", "ThongBaoTrucTuyen_BinhThuong").Trim()));
				World.tutrainsaukhihoisinh = ((Config.IniReadValue("GameServer", "tutrainsaukhihoisinh").Trim().Length == 0) ? World.tutrainsaukhihoisinh : int.Parse(Config.IniReadValue("GameServer", "tutrainsaukhihoisinh").Trim()));
				World.KiemTraVatPham_BatHopPhap = ((Config.IniReadValue("GameServer", "KiemTraVatPham_BatHopPhap").Trim().Length == 0) ? World.KiemTraVatPham_BatHopPhap : int.Parse(Config.IniReadValue("GameServer", "KiemTraVatPham_BatHopPhap").Trim()));
				World.KiemTraCacMuc_BatHopPhap = ((Config.IniReadValue("GameServer", "KiemTraCacMuc_BatHopPhap").Trim().Length == 0) ? World.KiemTraCacMuc_BatHopPhap : (Config.IniReadValue("GameServer", "KiemTraCacMuc_BatHopPhap").Trim() == "1"));
				World.KiemTraCacHoatDong_BatHopPhap = ((Config.IniReadValue("GameServer", "KiemTraCacHoatDong_BatHopPhap").Trim().Length == 0) ? World.KiemTraCacHoatDong_BatHopPhap : int.Parse(Config.IniReadValue("GameServer", "KiemTraCacHoatDong_BatHopPhap").Trim()));
				World.VatPhamCaoNhatCongKichGiaTri = ((Config.IniReadValue("GameServer", "VatPhamCaoNhatCongKichGiaTri").Trim().Length == 0) ? World.VatPhamCaoNhatCongKichGiaTri : int.Parse(Config.IniReadValue("GameServer", "VatPhamCaoNhatCongKichGiaTri").Trim()));
				World.VatPhamCaoNhatPhongNguGiaTri = ((Config.IniReadValue("GameServer", "VatPhamCaoNhatPhongNguGiaTri").Trim().Length == 0) ? World.VatPhamCaoNhatPhongNguGiaTri : int.Parse(Config.IniReadValue("GameServer", "VatPhamCaoNhatPhongNguGiaTri").Trim()));
				World.VatPhamCaoNhatHPGiaTri = ((Config.IniReadValue("GameServer", "VatPhamCaoNhatHPGiaTri").Trim().Length == 0) ? World.VatPhamCaoNhatHPGiaTri : int.Parse(Config.IniReadValue("GameServer", "VatPhamCaoNhatHPGiaTri").Trim()));
				World.VatPhamCaoNhatNoiCongGiaTri = ((Config.IniReadValue("GameServer", "VatPhamCaoNhatNoiCongGiaTri").Trim().Length == 0) ? World.VatPhamCaoNhatNoiCongGiaTri : int.Parse(Config.IniReadValue("GameServer", "VatPhamCaoNhatNoiCongGiaTri").Trim()));
				World.VatPhamCaoNhatTrungDichGiaTri = ((Config.IniReadValue("GameServer", "VatPhamCaoNhatTrungDichGiaTri").Trim().Length == 0) ? World.VatPhamCaoNhatTrungDichGiaTri : int.Parse(Config.IniReadValue("GameServer", "VatPhamCaoNhatTrungDichGiaTri").Trim()));
				World.VatPhamCaoNhatNeTranhGiaTri = ((Config.IniReadValue("GameServer", "VatPhamCaoNhatNeTranhGiaTri").Trim().Length == 0) ? World.VatPhamCaoNhatNeTranhGiaTri : int.Parse(Config.IniReadValue("GameServer", "VatPhamCaoNhatNeTranhGiaTri").Trim()));
				World.VatPhamCaoNhatCongKichVoCongGiaTri = ((Config.IniReadValue("GameServer", "VatPhamCaoNhatCongKichVoCongGiaTri").Trim().Length == 0) ? World.VatPhamCaoNhatCongKichVoCongGiaTri : int.Parse(Config.IniReadValue("GameServer", "VatPhamCaoNhatCongKichVoCongGiaTri").Trim()));
				World.VatPhamCaoNhatKhiCongGiaTri = ((Config.IniReadValue("GameServer", "VatPhamCaoNhatKhiCongGiaTri").Trim().Length == 0) ? World.VatPhamCaoNhatKhiCongGiaTri : int.Parse(Config.IniReadValue("GameServer", "VatPhamCaoNhatKhiCongGiaTri").Trim()));
				World.VatPhamCaoNhatHopThanhGiaTri = ((Config.IniReadValue("GameServer", "VatPhamCaoNhatHopThanhGiaTri").Trim().Length == 0) ? World.VatPhamCaoNhatHopThanhGiaTri : int.Parse(Config.IniReadValue("GameServer", "VatPhamCaoNhatHopThanhGiaTri").Trim()));
				World.VatPhamCaoNhatPhuHonGiaTri = ((Config.IniReadValue("GameServer", "VatPhamCaoNhatPhuHonGiaTri").Trim().Length == 0) ? World.VatPhamCaoNhatPhuHonGiaTri : int.Parse(Config.IniReadValue("GameServer", "VatPhamCaoNhatPhuHonGiaTri").Trim()));
				World.VatPhamCaoNhatPhongNguVoCongGiaTri = ((Config.IniReadValue("GameServer", "VatPhamCaoNhatPhongNguVoCongGiaTri").Trim().Length == 0) ? World.VatPhamCaoNhatPhongNguVoCongGiaTri : int.Parse(Config.IniReadValue("GameServer", "VatPhamCaoNhatPhongNguVoCongGiaTri").Trim()));
				World.TheLucChien_ThuongLoai = ((Config.IniReadValue("GameServer", "TheLucChien_ThuongLoai").Trim().Length == 0) ? World.TheLucChien_ThuongLoai : int.Parse(Config.IniReadValue("GameServer", "TheLucChien_ThuongLoai").Trim()));
				World.TheLucChien_ThuongSoLuong = ((Config.IniReadValue("GameServer", "TheLucChien_ThuongSoLuong").Trim().Length == 0) ? World.TheLucChien_ThuongSoLuong : int.Parse(Config.IniReadValue("GameServer", "TheLucChien_ThuongSoLuong").Trim()));
				World.TheLucChien_ThuongThuocTinh = Config.IniReadValue("GameServer", "TheLucChien_ThuongThuocTinh").Trim();
				World.TheLucChien_ThuongGoiVatPham = ((Config.IniReadValue("GameServer", "TheLucChien_ThuongGoiVatPham").Trim().Length != 0) ? int.Parse(Config.IniReadValue("GameServer", "TheLucChien_ThuongGoiVatPham").Trim()) : 0);
				World.TheLucChien_ThuongVatPham = Config.IniReadValue("GameServer", "TheLucChien_ThuongVatPham").Trim();
				World.HopPhanThuongNgauNhien_ChoTheLucChien_ID = ((Config.IniReadValue("GameServer", "HopPhanThuongNgauNhien_ChoTheLucChien_ID").Trim().Length != 0) ? int.Parse(Config.IniReadValue("GameServer", "HopPhanThuongNgauNhien_ChoTheLucChien_ID").Trim()) : 0);
				World.SqlJl = ((Config.IniReadValue("GameServer", "SqlJl").Trim().Length == 0) ? World.SqlJl : Config.IniReadValue("GameServer", "SqlJl").Trim());
				World.AutomaticArchive = ((Config.IniReadValue("GameServer", "AutomaticArchive").Trim().Length == 0) ? World.AutomaticArchive : int.Parse(Config.IniReadValue("GameServer", "AutomaticArchive").Trim()));
				World.ItemRecord = ((Config.IniReadValue("GameServer", "ItemRecord").Trim().Length == 0) ? World.ItemRecord : int.Parse(Config.IniReadValue("GameServer", "ItemRecord").Trim()));
				World.LoginRecord = ((Config.IniReadValue("GameServer", "LoginRecord").Trim().Length == 0) ? World.LoginRecord : int.Parse(Config.IniReadValue("GameServer", "LoginRecord").Trim()));
				World.DropRecord = ((Config.IniReadValue("GameServer", "DropRecord").Trim().Length == 0) ? World.DropRecord : int.Parse(Config.IniReadValue("GameServer", "DropRecord").Trim()));
				World.DrugRecord = ((Config.IniReadValue("GameServer", "DrugRecord").Trim().Length == 0) ? World.DrugRecord : int.Parse(Config.IniReadValue("GameServer", "DrugRecord").Trim()));
				World.SyntheticRecord = ((Config.IniReadValue("GameServer", "SyntheticRecord").Trim().Length == 0) ? World.SyntheticRecord : int.Parse(Config.IniReadValue("GameServer", "SyntheticRecord").Trim()));
				World.StoreRecord = ((Config.IniReadValue("GameServer", "StoreRecord").Trim().Length == 0) ? World.StoreRecord : int.Parse(Config.IniReadValue("GameServer", "StoreRecord").Trim()));
				World.RecordKeepingDays = ((Config.IniReadValue("GameServer", "RecordKeepingDays").Trim().Length == 0) ? World.RecordKeepingDays : int.Parse(Config.IniReadValue("GameServer", "RecordKeepingDays").Trim()));
				World.KiemTra_Cash = ((Config.IniReadValue("GameServer", "KiemTra_Cash").Trim().Length == 0) ? World.KiemTra_Cash : int.Parse(Config.IniReadValue("GameServer", "KiemTra_Cash").Trim()));
				World.Hack_DanhQuaiThoiGian = ((Config.IniReadValue("GameServer", "Hack_DanhQuaiThoiGian").Trim().Length == 0) ? World.Hack_DanhQuaiThoiGian : int.Parse(Config.IniReadValue("GameServer", "Hack_DanhQuaiThoiGian").Trim()));
				World.PluginPK_ThoiGian = ((Config.IniReadValue("GameServer", "PluginPK_ThoiGian").Trim().Length == 0) ? World.PluginPK_ThoiGian : int.Parse(Config.IniReadValue("GameServer", "PluginPK_ThoiGian").Trim()));
				World.ThangThienKyNang_CapDoTangThem = ((Config.IniReadValue("GameServer", "ThangThienKyNang_CapDoTangThem").Trim().Length == 0) ? 1 : int.Parse(Config.IniReadValue("GameServer", "ThangThienKyNang_CapDoTangThem").Trim()));
				World.GioiHanCapDo_PT = ((Config.IniReadValue("GameServer", "GioiHanCapDo_PT").Trim().Length != 0) ? int.Parse(Config.IniReadValue("GameServer", "GioiHanCapDo_PT").Trim()) : 0);
				World.CapDo_TrucTuyen = ((Config.IniReadValue("GameServer", "CapDo_TrucTuyen").Trim().Length != 0) ? int.Parse(Config.IniReadValue("GameServer", "CapDo_TrucTuyen").Trim()) : 0);
				World.GoiQua_TrucTuyen = ((Config.IniReadValue("GameServer", "GoiQua_TrucTuyen").Trim().Length != 0) ? int.Parse(Config.IniReadValue("GameServer", "GoiQua_TrucTuyen").Trim()) : 0);
				World.CoMoRaNganPhieu_DoiCashHayKhong = ((Config.IniReadValue("GameServer", "CoMoRaNganPhieu_DoiCashHayKhong").Trim().Length != 0) ? int.Parse(Config.IniReadValue("GameServer", "CoMoRaNganPhieu_DoiCashHayKhong").Trim()) : 0);
				World.NganPhieuDoiLayCash = ((Config.IniReadValue("GameServer", "NganPhieuDoiLayCash").Trim().Length != 0) ? int.Parse(Config.IniReadValue("GameServer", "NganPhieuDoiLayCash").Trim()) : 0);
				World.PhaiChang_MoRaTreoMay_BanThuong = ((Config.IniReadValue("GameServer", "PhaiChang_MoRaTreoMay_BanThuong").Trim().Length != 0) ? int.Parse(Config.IniReadValue("GameServer", "PhaiChang_MoRaTreoMay_BanThuong").Trim()) : 0);
				World.TreoMayBanThuong_ThoiGianChuKyLapLai = ((Config.IniReadValue("GameServer", "TreoMayBanThuong_ThoiGianChuKyLapLai").Trim().Length != 0) ? int.Parse(Config.IniReadValue("GameServer", "TreoMayBanThuong_ThoiGianChuKyLapLai").Trim()) : 0);
				World.TreoMayBanThuong_YeuCauDangCap = ((Config.IniReadValue("GameServer", "TreoMayBanThuong_YeuCauDangCap").Trim().Length != 0) ? int.Parse(Config.IniReadValue("GameServer", "TreoMayBanThuong_YeuCauDangCap").Trim()) : 0);
				World.TreoMayBanThuong_Cash = ((Config.IniReadValue("GameServer", "TreoMayBanThuong_Cash").Trim().Length != 0) ? int.Parse(Config.IniReadValue("GameServer", "TreoMayBanThuong_Cash").Trim()) : 0);
				World.TreoMayBanThuong_TienGold = ((Config.IniReadValue("GameServer", "TreoMayBanThuong_TienGold").Trim().Length != 0) ? int.Parse(Config.IniReadValue("GameServer", "TreoMayBanThuong_TienGold").Trim()) : 0);
				World.TreoMayBanThuong_VoHuan = ((Config.IniReadValue("GameServer", "TreoMayBanThuong_VoHuan").Trim().Length != 0) ? int.Parse(Config.IniReadValue("GameServer", "TreoMayBanThuong_VoHuan").Trim()) : 0);
				World.TreoMayTieuTru_ThienAc = ((Config.IniReadValue("GameServer", "TreoMayTieuTru_ThienAc").Trim().Length != 0) ? int.Parse(Config.IniReadValue("GameServer", "TreoMayTieuTru_ThienAc").Trim()) : 0);
				World.TreoMayX2_ThoiGian = Config.IniReadValue("GameServer", "TreoMayX2_ThoiGian").Trim();
				World.TreoMayX2_KhuVucBOSS = Config.IniReadValue("GameServer", "TreoMayX2_KhuVucBOSS").Trim();
				World.TreoMayTieuTru_DoTrungThanhThuCung = ((Config.IniReadValue("GameServer", "TreoMayTieuTru_DoTrungThanhThuCung").Trim().Length != 0) ? int.Parse(Config.IniReadValue("GameServer", "TreoMayTieuTru_DoTrungThanhThuCung").Trim()) : 0);
				World.LayDuoc_KinhNghiem_CapDo_ChenhLech = ((Config.IniReadValue("GameServer", "LayDuoc_KinhNghiem_CapDo_ChenhLech").Trim().Length == 0) ? 15 : int.Parse(Config.IniReadValue("GameServer", "LayDuoc_KinhNghiem_CapDo_ChenhLech").Trim()));
				World.PhaiChang_MoRaThietBi_ThemChucNang_MoKhoaHayKhong = ((Config.IniReadValue("GameServer", "PhaiChang_MoRaThietBi_ThemChucNang_MoKhoaHayKhong").Trim().Length != 0) ? int.Parse(Config.IniReadValue("GameServer", "PhaiChang_MoRaThietBi_ThemChucNang_MoKhoaHayKhong").Trim()) : 0);
				World.KhoaThietBi_TonCash = ((Config.IniReadValue("GameServer", "KhoaThietBi_TonCash").Trim().Length != 0) ? int.Parse(Config.IniReadValue("GameServer", "KhoaThietBi_TonCash").Trim()) : 0);
				World.MoKhoaThietBi_TonCash = ((Config.IniReadValue("GameServer", "MoKhoaThietBi_TonCash").Trim().Length != 0) ? int.Parse(Config.IniReadValue("GameServer", "MoKhoaThietBi_TonCash").Trim()) : 0);
				World.SoCash_ToiDa_TrongMotGiaoDich = ((Config.IniReadValue("GameServer", "SoCash_ToiDa_TrongMotGiaoDich").Trim().Length == 0) ? World.SoCash_ToiDa_TrongMotGiaoDich : int.Parse(Config.IniReadValue("GameServer", "SoCash_ToiDa_TrongMotGiaoDich").Trim()));
				World.GioiHan_TongSoCash_1TaiKhoan = ((Config.IniReadValue("GameServer", "GioiHan_TongSoCash_1TaiKhoan").Trim().Length == 0) ? World.GioiHan_TongSoCash_1TaiKhoan : int.Parse(Config.IniReadValue("GameServer", "GioiHan_TongSoCash_1TaiKhoan").Trim()));
				World.HoatDong_PhatHienPhoi = ((Config.IniReadValue("GameServer", "HoatDong_PhatHienPhoi").Trim().Length == 0) ? World.HoatDong_PhatHienPhoi : int.Parse(Config.IniReadValue("GameServer", "HoatDong_PhatHienPhoi").Trim()));
				World.PhaiChang_MoRaVoHuan_HeThong = ((Config.IniReadValue("GameServer", "PhaiChang_MoRaVoHuan_HeThong").Trim().Length == 0) ? World.PhaiChang_MoRaVoHuan_HeThong : int.Parse(Config.IniReadValue("GameServer", "PhaiChang_MoRaVoHuan_HeThong").Trim()));
				World.PKCapDo_ChenhLech = ((Config.IniReadValue("GameServer", "PKCapDo_ChenhLech").Trim().Length == 0) ? World.PKCapDo_ChenhLech : int.Parse(Config.IniReadValue("GameServer", "PKCapDo_ChenhLech").Trim()));
				World.VoHuanBaoVe_CapDo = ((Config.IniReadValue("GameServer", "VoHuanBaoVe_CapDo").Trim().Length != 0) ? int.Parse(Config.IniReadValue("GameServer", "VoHuanBaoVe_CapDo").Trim()) : 0);
				World.TuVong_GiamBotVoHuan_SoLuong = Config.IniReadValue("GameServer", "TuVong_GiamBotVoHuan_SoLuong").Trim();
				World.HeThongTaiChe_SoLan = Config.IniReadValue("GameServer", "HeThongTaiChe_SoLan").Trim();
				World.TaiTao_DaKimCuong_CongKich = Config.IniReadValue("GameServer", "TaiTao_DaKimCuong_CongKich").Trim();
				World.TaiTao_DaKimCuong_TruyThuong = Config.IniReadValue("GameServer", "TaiTao_DaKimCuong_TruyThuong").Trim();
				World.TaiTao_DaKimCuong_VoCong = Config.IniReadValue("GameServer", "TaiTao_DaKimCuong_VoCong").Trim();
				World.TaiTao_DaKimCuong_TrungDich = Config.IniReadValue("GameServer", "TaiTao_DaKimCuong_TrungDich").Trim();
				World.TaiTao_DaKimCuong_SinhMenh = Config.IniReadValue("GameServer", "TaiTao_DaKimCuong_SinhMenh").Trim();
				World.TaiTao_HanNgocThach_PhongNgu = Config.IniReadValue("GameServer", "TaiTao_HanNgocThach_PhongNgu").Trim();
				World.TaiTao_HanNgocThach_NeTranh = Config.IniReadValue("GameServer", "TaiTao_HanNgocThach_NeTranh").Trim();
				World.TaiTao_HanNgocThach_SinhMenh = Config.IniReadValue("GameServer", "TaiTao_HanNgocThach_SinhMenh").Trim();
				World.TaiTao_HanNgocThach_NoiCong = Config.IniReadValue("GameServer", "TaiTao_HanNgocThach_NoiCong").Trim();
				World.TaiTao_HanNgocThach_VoPhong = Config.IniReadValue("GameServer", "TaiTao_HanNgocThach_VoPhong").Trim();
				World.CuongHoa1TyLe_HopThanh = ((Config.IniReadValue("GameServer", "CuongHoa1TyLe_HopThanh") == "") ? World.CuongHoa1TyLe_HopThanh : double.Parse(Config.IniReadValue("GameServer", "CuongHoa1TyLe_HopThanh")));
				World.CuongHoa2TyLe_HopThanh = ((Config.IniReadValue("GameServer", "CuongHoa2TyLe_HopThanh") == "") ? World.CuongHoa2TyLe_HopThanh : double.Parse(Config.IniReadValue("GameServer", "CuongHoa2TyLe_HopThanh")));
				World.CuongHoa3TyLe_HopThanh = ((Config.IniReadValue("GameServer", "CuongHoa3TyLe_HopThanh") == "") ? World.CuongHoa3TyLe_HopThanh : double.Parse(Config.IniReadValue("GameServer", "CuongHoa3TyLe_HopThanh")));
				World.CuongHoa4TyLe_HopThanh = ((Config.IniReadValue("GameServer", "CuongHoa4TyLe_HopThanh") == "") ? World.CuongHoa4TyLe_HopThanh : double.Parse(Config.IniReadValue("GameServer", "CuongHoa4TyLe_HopThanh")));
				World.CuongHoa5TyLe_HopThanh = ((Config.IniReadValue("GameServer", "CuongHoa5TyLe_HopThanh") == "") ? World.CuongHoa5TyLe_HopThanh : double.Parse(Config.IniReadValue("GameServer", "CuongHoa5TyLe_HopThanh")));
				World.CuongHoa6TyLe_HopThanh = ((Config.IniReadValue("GameServer", "CuongHoa6TyLe_HopThanh") == "") ? World.CuongHoa6TyLe_HopThanh : double.Parse(Config.IniReadValue("GameServer", "CuongHoa6TyLe_HopThanh")));
				World.CuongHoa7TyLe_HopThanh = ((Config.IniReadValue("GameServer", "CuongHoa7TyLe_HopThanh") == "") ? World.CuongHoa7TyLe_HopThanh : double.Parse(Config.IniReadValue("GameServer", "CuongHoa7TyLe_HopThanh")));
				World.CuongHoa8TyLe_HopThanh = ((Config.IniReadValue("GameServer", "CuongHoa8TyLe_HopThanh") == "") ? World.CuongHoa8TyLe_HopThanh : double.Parse(Config.IniReadValue("GameServer", "CuongHoa8TyLe_HopThanh")));
				World.CuongHoa9TyLe_HopThanh = ((Config.IniReadValue("GameServer", "CuongHoa9TyLe_HopThanh") == "") ? World.CuongHoa9TyLe_HopThanh : double.Parse(Config.IniReadValue("GameServer", "CuongHoa9TyLe_HopThanh")));
				World.CuongHoa10TyLe_HopThanh = ((Config.IniReadValue("GameServer", "CuongHoa10TyLe_HopThanh") == "") ? World.CuongHoa10TyLe_HopThanh : double.Parse(Config.IniReadValue("GameServer", "CuongHoa10TyLe_HopThanh")));
				World.CuongHoa11TyLe_HopThanh = ((Config.IniReadValue("GameServer", "CuongHoa11TyLe_HopThanh") == "") ? World.CuongHoa11TyLe_HopThanh : double.Parse(Config.IniReadValue("GameServer", "CuongHoa11TyLe_HopThanh")));
				World.CuongHoa12TyLe_HopThanh = ((Config.IniReadValue("GameServer", "CuongHoa12TyLe_HopThanh") == "") ? World.CuongHoa12TyLe_HopThanh : double.Parse(Config.IniReadValue("GameServer", "CuongHoa12TyLe_HopThanh")));
				World.CuongHoa13TyLe_HopThanh = ((Config.IniReadValue("GameServer", "CuongHoa13TyLe_HopThanh") == "") ? World.CuongHoa13TyLe_HopThanh : double.Parse(Config.IniReadValue("GameServer", "CuongHoa13TyLe_HopThanh")));
				World.CuongHoa14TyLe_HopThanh = ((Config.IniReadValue("GameServer", "CuongHoa14TyLe_HopThanh") == "") ? World.CuongHoa14TyLe_HopThanh : double.Parse(Config.IniReadValue("GameServer", "CuongHoa14TyLe_HopThanh")));
				World.CuongHoa15TyLe_HopThanh = ((Config.IniReadValue("GameServer", "CuongHoa15TyLe_HopThanh") == "") ? World.CuongHoa15TyLe_HopThanh : double.Parse(Config.IniReadValue("GameServer", "CuongHoa15TyLe_HopThanh")));
				World.TyLe_CuongHoa_ToiCao = ((Config.IniReadValue("GameServer", "TyLe_CuongHoa_ToiCao").Length == 0) ? World.TyLe_CuongHoa_ToiCao : double.Parse(Config.IniReadValue("GameServer", "TyLe_CuongHoa_ToiCao")));
				World.ToiCaoLayNgoc_Manh11 = ((Config.IniReadValue("GameServer", "ToiCaoLayNgoc_Manh11") == "") ? World.ToiCaoLayNgoc_Manh11 : double.Parse(Config.IniReadValue("GameServer", "ToiCaoLayNgoc_Manh11")));
				World.ToiCaoLayNgoc_Manh12 = ((Config.IniReadValue("GameServer", "ToiCaoLayNgoc_Manh12") == "") ? World.ToiCaoLayNgoc_Manh12 : double.Parse(Config.IniReadValue("GameServer", "ToiCaoLayNgoc_Manh12")));
				World.ToiCaoLayNgoc_Manh13 = ((Config.IniReadValue("GameServer", "ToiCaoLayNgoc_Manh13") == "") ? World.ToiCaoLayNgoc_Manh13 : double.Parse(Config.IniReadValue("GameServer", "ToiCaoLayNgoc_Manh13")));
				World.ToiCaoLayNgoc_Manh14 = ((Config.IniReadValue("GameServer", "ToiCaoLayNgoc_Manh14") == "") ? World.ToiCaoLayNgoc_Manh14 : double.Parse(Config.IniReadValue("GameServer", "ToiCaoLayNgoc_Manh14")));
				World.ToiCaoLayNgoc_Manh15 = ((Config.IniReadValue("GameServer", "ToiCaoLayNgoc_Manh15") == "") ? World.ToiCaoLayNgoc_Manh15 : double.Parse(Config.IniReadValue("GameServer", "ToiCaoLayNgoc_Manh15")));
				World.ToiCaoPhanThuong_DanhHieu = Config.IniReadValue("GameServer", "ToiCaoPhanThuong_DanhHieu").Trim().Split(new char[] { ';' });
				World.VoSongPhanThuong_DanhHieu = Config.IniReadValue("GameServer", "VoSongPhanThuong_DanhHieu").Trim().Split(new char[] { ';' });
				World.ThongTriPhanThuong_DanhHieu = Config.IniReadValue("GameServer", "ThongTriPhanThuong_DanhHieu").Trim().Split(new char[] { ';' });
				World.AnhHungPhanThuong_DanhHieu = Config.IniReadValue("GameServer", "AnhHungPhanThuong_DanhHieu").Trim().Split(new char[] { ';' });
				World.HaoKietPhanThuong_DanhHieu = Config.IniReadValue("GameServer", "HaoKietPhanThuong_DanhHieu").Trim().Split(new char[] { ';' });
				World.VuKhi8GiaiDoan_TangThemCongKich = ((!(Config.IniReadValue("GameServer", "VuKhi8GiaiDoan_TangThemCongKich").Trim() == "")) ? int.Parse(Config.IniReadValue("GameServer", "VuKhi8GiaiDoan_TangThemCongKich").Trim()) : 0);
				World.VuKhi9GiaiDoan_TangThemCongKich = ((!(Config.IniReadValue("GameServer", "VuKhi9GiaiDoan_TangThemCongKich").Trim() == "")) ? int.Parse(Config.IniReadValue("GameServer", "VuKhi9GiaiDoan_TangThemCongKich").Trim()) : 0);
				World.VuKhi10GiaiDoan_TangThemCongKich = ((!(Config.IniReadValue("GameServer", "VuKhi10GiaiDoan_TangThemCongKich").Trim() == "")) ? int.Parse(Config.IniReadValue("GameServer", "VuKhi10GiaiDoan_TangThemCongKich").Trim()) : 0);
				World.VuKhi11GiaiDoan_TangThemCongKich = ((!(Config.IniReadValue("GameServer", "VuKhi11GiaiDoan_TangThemCongKich").Trim() == "")) ? int.Parse(Config.IniReadValue("GameServer", "VuKhi11GiaiDoan_TangThemCongKich").Trim()) : 0);
				World.VuKhi12GiaiDoan_TangThemCongKich = ((!(Config.IniReadValue("GameServer", "VuKhi12GiaiDoan_TangThemCongKich").Trim() == "")) ? int.Parse(Config.IniReadValue("GameServer", "VuKhi12GiaiDoan_TangThemCongKich").Trim()) : 0);
				World.VuKhi13GiaiDoan_TangThemCongKich = ((!(Config.IniReadValue("GameServer", "VuKhi13GiaiDoan_TangThemCongKich").Trim() == "")) ? int.Parse(Config.IniReadValue("GameServer", "VuKhi13GiaiDoan_TangThemCongKich").Trim()) : 0);
				World.VuKhi14GiaiDoan_TangThemCongKich = ((!(Config.IniReadValue("GameServer", "VuKhi14GiaiDoan_TangThemCongKich").Trim() == "")) ? int.Parse(Config.IniReadValue("GameServer", "VuKhi14GiaiDoan_TangThemCongKich").Trim()) : 0);
				World.VuKhi15GiaiDoan_TangThemCongKich = ((!(Config.IniReadValue("GameServer", "VuKhi15GiaiDoan_TangThemCongKich").Trim() == "")) ? int.Parse(Config.IniReadValue("GameServer", "VuKhi15GiaiDoan_TangThemCongKich").Trim()) : 0);
				World.YPhuc8GiaiDoan_TangThemPhongNgu = ((!(Config.IniReadValue("GameServer", "YPhuc8GiaiDoan_TangThemPhongNgu").Trim() == "")) ? int.Parse(Config.IniReadValue("GameServer", "YPhuc8GiaiDoan_TangThemPhongNgu").Trim()) : 0);
				World.YPhuc9GiaiDoan_TangThemPhongNgu = ((!(Config.IniReadValue("GameServer", "YPhuc9GiaiDoan_TangThemPhongNgu").Trim() == "")) ? int.Parse(Config.IniReadValue("GameServer", "YPhuc9GiaiDoan_TangThemPhongNgu").Trim()) : 0);
				World.YPhuc10GiaiDoan_TangThemPhongNgu = ((!(Config.IniReadValue("GameServer", "YPhuc10GiaiDoan_TangThemPhongNgu").Trim() == "")) ? int.Parse(Config.IniReadValue("GameServer", "YPhuc10GiaiDoan_TangThemPhongNgu").Trim()) : 0);
				World.YPhuc11GiaiDoan_TangThemPhongNgu = ((!(Config.IniReadValue("GameServer", "YPhuc11GiaiDoan_TangThemPhongNgu").Trim() == "")) ? int.Parse(Config.IniReadValue("GameServer", "YPhuc11GiaiDoan_TangThemPhongNgu").Trim()) : 0);
				World.YPhuc12GiaiDoan_TangThemPhongNgu = ((!(Config.IniReadValue("GameServer", "YPhuc12GiaiDoan_TangThemPhongNgu").Trim() == "")) ? int.Parse(Config.IniReadValue("GameServer", "YPhuc12GiaiDoan_TangThemPhongNgu").Trim()) : 0);
				World.YPhuc13GiaiDoan_TangThemPhongNgu = ((!(Config.IniReadValue("GameServer", "YPhuc13GiaiDoan_TangThemPhongNgu").Trim() == "")) ? int.Parse(Config.IniReadValue("GameServer", "YPhuc13GiaiDoan_TangThemPhongNgu").Trim()) : 0);
				World.YPhuc14GiaiDoan_TangThemPhongNgu = ((!(Config.IniReadValue("GameServer", "YPhuc14GiaiDoan_TangThemPhongNgu").Trim() == "")) ? int.Parse(Config.IniReadValue("GameServer", "YPhuc14GiaiDoan_TangThemPhongNgu").Trim()) : 0);
				World.YPhuc15GiaiDoan_TangThemPhongNgu = ((!(Config.IniReadValue("GameServer", "YPhuc15GiaiDoan_TangThemPhongNgu").Trim() == "")) ? int.Parse(Config.IniReadValue("GameServer", "YPhuc15GiaiDoan_TangThemPhongNgu").Trim()) : 0);
				World.Giay8GiaiDoan_TangThemPhongNgu = ((!(Config.IniReadValue("GameServer", "Giay8GiaiDoan_TangThemPhongNgu").Trim() == "")) ? int.Parse(Config.IniReadValue("GameServer", "Giay8GiaiDoan_TangThemPhongNgu").Trim()) : 0);
				World.Giay9GiaiDoan_TangThemPhongNgu = ((!(Config.IniReadValue("GameServer", "Giay9GiaiDoan_TangThemPhongNgu").Trim() == "")) ? int.Parse(Config.IniReadValue("GameServer", "Giay9GiaiDoan_TangThemPhongNgu").Trim()) : 0);
				World.Giay10GiaiDoan_TangThemPhongNgu = ((!(Config.IniReadValue("GameServer", "Giay10GiaiDoan_TangThemPhongNgu").Trim() == "")) ? int.Parse(Config.IniReadValue("GameServer", "Giay10GiaiDoan_TangThemPhongNgu").Trim()) : 0);
				World.Giay11GiaiDoan_TangThemPhongNgu = ((!(Config.IniReadValue("GameServer", "Giay11GiaiDoan_TangThemPhongNgu").Trim() == "")) ? int.Parse(Config.IniReadValue("GameServer", "Giay11GiaiDoan_TangThemPhongNgu").Trim()) : 0);
				World.Giay12GiaiDoan_TangThemPhongNgu = ((!(Config.IniReadValue("GameServer", "Giay12GiaiDoan_TangThemPhongNgu").Trim() == "")) ? int.Parse(Config.IniReadValue("GameServer", "Giay12GiaiDoan_TangThemPhongNgu").Trim()) : 0);
				World.Giay13GiaiDoan_TangThemPhongNgu = ((!(Config.IniReadValue("GameServer", "Giay13GiaiDoan_TangThemPhongNgu").Trim() == "")) ? int.Parse(Config.IniReadValue("GameServer", "Giay13GiaiDoan_TangThemPhongNgu").Trim()) : 0);
				World.Giay14GiaiDoan_TangThemPhongNgu = ((!(Config.IniReadValue("GameServer", "Giay14GiaiDoan_TangThemPhongNgu").Trim() == "")) ? int.Parse(Config.IniReadValue("GameServer", "Giay14GiaiDoan_TangThemPhongNgu").Trim()) : 0);
				World.Giay15GiaiDoan_TangThemPhongNgu = ((!(Config.IniReadValue("GameServer", "Giay15GiaiDoan_TangThemPhongNgu").Trim() == "")) ? int.Parse(Config.IniReadValue("GameServer", "Giay15GiaiDoan_TangThemPhongNgu").Trim()) : 0);
				World.HoThu8GiaiDoan_TangThemPhongNgu = ((!(Config.IniReadValue("GameServer", "HoThu8GiaiDoan_TangThemPhongNgu").Trim() == "")) ? int.Parse(Config.IniReadValue("GameServer", "HoThu8GiaiDoan_TangThemPhongNgu").Trim()) : 0);
				World.HoThu9GiaiDoan_TangThemPhongNgu = ((!(Config.IniReadValue("GameServer", "HoThu9GiaiDoan_TangThemPhongNgu").Trim() == "")) ? int.Parse(Config.IniReadValue("GameServer", "HoThu9GiaiDoan_TangThemPhongNgu").Trim()) : 0);
				World.HoThu10GiaiDoan_TangThemPhongNgu = ((!(Config.IniReadValue("GameServer", "HoThu10GiaiDoan_TangThemPhongNgu").Trim() == "")) ? int.Parse(Config.IniReadValue("GameServer", "HoThu10GiaiDoan_TangThemPhongNgu").Trim()) : 0);
				World.HoThu11GiaiDoan_TangThemPhongNgu = ((!(Config.IniReadValue("GameServer", "HoThu11GiaiDoan_TangThemPhongNgu").Trim() == "")) ? int.Parse(Config.IniReadValue("GameServer", "HoThu11GiaiDoan_TangThemPhongNgu").Trim()) : 0);
				World.HoThu12GiaiDoan_TangThemPhongNgu = ((!(Config.IniReadValue("GameServer", "HoThu12GiaiDoan_TangThemPhongNgu").Trim() == "")) ? int.Parse(Config.IniReadValue("GameServer", "HoThu12GiaiDoan_TangThemPhongNgu").Trim()) : 0);
				World.HoThu13GiaiDoan_TangThemPhongNgu = ((!(Config.IniReadValue("GameServer", "HoThu13GiaiDoan_TangThemPhongNgu").Trim() == "")) ? int.Parse(Config.IniReadValue("GameServer", "HoThu13GiaiDoan_TangThemPhongNgu").Trim()) : 0);
				World.HoThu14GiaiDoan_TangThemPhongNgu = ((!(Config.IniReadValue("GameServer", "HoThu14GiaiDoan_TangThemPhongNgu").Trim() == "")) ? int.Parse(Config.IniReadValue("GameServer", "HoThu14GiaiDoan_TangThemPhongNgu").Trim()) : 0);
				World.HoThu15GiaiDoan_TangThemPhongNgu = ((!(Config.IniReadValue("GameServer", "HoThu15GiaiDoan_TangThemPhongNgu").Trim() == "")) ? int.Parse(Config.IniReadValue("GameServer", "HoThu15GiaiDoan_TangThemPhongNgu").Trim()) : 0);
				World.NoiGiap8GiaiDoan_TangThemPhongNgu = ((!(Config.IniReadValue("GameServer", "NoiGiap8GiaiDoan_TangThemPhongNgu").Trim() == "")) ? int.Parse(Config.IniReadValue("GameServer", "NoiGiap8GiaiDoan_TangThemPhongNgu").Trim()) : 0);
				World.NoiGiap9GiaiDoan_TangThemPhongNgu = ((!(Config.IniReadValue("GameServer", "NoiGiap9GiaiDoan_TangThemPhongNgu").Trim() == "")) ? int.Parse(Config.IniReadValue("GameServer", "NoiGiap9GiaiDoan_TangThemPhongNgu").Trim()) : 0);
				World.NoiGiap10GiaiDoan_TangThemPhongNgu = ((!(Config.IniReadValue("GameServer", "NoiGiap10GiaiDoan_TangThemPhongNgu").Trim() == "")) ? int.Parse(Config.IniReadValue("GameServer", "NoiGiap10GiaiDoan_TangThemPhongNgu").Trim()) : 0);
				World.NoiGiap11GiaiDoan_TangThemPhongNgu = ((!(Config.IniReadValue("GameServer", "NoiGiap11GiaiDoan_TangThemPhongNgu").Trim() == "")) ? int.Parse(Config.IniReadValue("GameServer", "NoiGiap11GiaiDoan_TangThemPhongNgu").Trim()) : 0);
				World.NoiGiap12GiaiDoan_TangThemPhongNgu = ((!(Config.IniReadValue("GameServer", "NoiGiap12GiaiDoan_TangThemPhongNgu").Trim() == "")) ? int.Parse(Config.IniReadValue("GameServer", "NoiGiap12GiaiDoan_TangThemPhongNgu").Trim()) : 0);
				World.NoiGiap13GiaiDoan_TangThemPhongNgu = ((!(Config.IniReadValue("GameServer", "NoiGiap13GiaiDoan_TangThemPhongNgu").Trim() == "")) ? int.Parse(Config.IniReadValue("GameServer", "NoiGiap13GiaiDoan_TangThemPhongNgu").Trim()) : 0);
				World.NoiGiap14GiaiDoan_TangThemPhongNgu = ((!(Config.IniReadValue("GameServer", "NoiGiap14GiaiDoan_TangThemPhongNgu").Trim() == "")) ? int.Parse(Config.IniReadValue("GameServer", "NoiGiap14GiaiDoan_TangThemPhongNgu").Trim()) : 0);
				World.NoiGiap15GiaiDoan_TangThemPhongNgu = ((!(Config.IniReadValue("GameServer", "NoiGiap15GiaiDoan_TangThemPhongNgu").Trim() == "")) ? int.Parse(Config.IniReadValue("GameServer", "NoiGiap15GiaiDoan_TangThemPhongNgu").Trim()) : 0);
				World.VuKhiPhuHonGiaTang_ThuocTinhSoLuong = int.Parse(Config.IniReadValue("GameServer", "VuKhiPhuHonGiaTang_ThuocTinhSoLuong").Trim());
				World.YPhucPhuHonGiaTang_ThuocTinhSoLuong = int.Parse(Config.IniReadValue("GameServer", "YPhucPhuHonGiaTang_ThuocTinhSoLuong").Trim());
				World.VongTay_GiaCong_TangSinhMenh = int.Parse(Config.IniReadValue("GameServer", "VongTay_GiaCong_TangSinhMenh").Trim());
				World.DayChuyen_GiaCong_TangPhongNgu = int.Parse(Config.IniReadValue("GameServer", "DayChuyen_GiaCong_TangPhongNgu").Trim());
				World.ChiecNhan_GiaCong_TangCongKich = int.Parse(Config.IniReadValue("GameServer", "ChiecNhan_GiaCong_TangCongKich").Trim());
				World.TongXacSuat_CuongHoaThanThu = Config.IniReadValue("GameServer", "TongXacSuat_CuongHoaThanThu").Trim();
				World.CuongHoaThanThu_1GianDoan_XacSuat = ((Config.IniReadValue("GameServer", "CuongHoaThanThu_1GianDoan_XacSuat") == "") ? World.CuongHoaThanThu_1GianDoan_XacSuat : double.Parse(Config.IniReadValue("GameServer", "CuongHoaThanThu_1GianDoan_XacSuat")));
				World.CuongHoaThanThu_2GianDoan_XacSuat = ((Config.IniReadValue("GameServer", "CuongHoaThanThu_2GianDoan_XacSuat") == "") ? World.CuongHoaThanThu_2GianDoan_XacSuat : double.Parse(Config.IniReadValue("GameServer", "CuongHoaThanThu_2GianDoan_XacSuat")));
				World.CuongHoaThanThu_3GianDoan_XacSuat = ((Config.IniReadValue("GameServer", "CuongHoaThanThu_3GianDoan_XacSuat") == "") ? World.CuongHoaThanThu_3GianDoan_XacSuat : double.Parse(Config.IniReadValue("GameServer", "CuongHoaThanThu_3GianDoan_XacSuat")));
				World.CuongHoaThanThu_4GianDoan_XacSuat = ((Config.IniReadValue("GameServer", "CuongHoaThanThu_4GianDoan_XacSuat") == "") ? World.CuongHoaThanThu_4GianDoan_XacSuat : double.Parse(Config.IniReadValue("GameServer", "CuongHoaThanThu_4GianDoan_XacSuat")));
				World.CuongHoaThanThu_5GianDoan_XacSuat = ((Config.IniReadValue("GameServer", "CuongHoaThanThu_5GianDoan_XacSuat") == "") ? World.CuongHoaThanThu_1GianDoan_XacSuat : double.Parse(Config.IniReadValue("GameServer", "CuongHoaThanThu_5GianDoan_XacSuat")));
				World.CuongHoaThanThu_6GianDoan_XacSuat = ((Config.IniReadValue("GameServer", "CuongHoaThanThu_6GianDoan_XacSuat") == "") ? World.CuongHoaThanThu_1GianDoan_XacSuat : double.Parse(Config.IniReadValue("GameServer", "CuongHoaThanThu_6GianDoan_XacSuat")));
				World.CuongHoaThanThu_7GianDoan_XacSuat = ((Config.IniReadValue("GameServer", "CuongHoaThanThu_1GianDoan_XacSuat") == "") ? World.CuongHoaThanThu_7GianDoan_XacSuat : double.Parse(Config.IniReadValue("GameServer", "CuongHoaThanThu_7GianDoan_XacSuat")));
				World.MoiLanTaiTao_TieuHaoThietLap = ((Config.IniReadValue("GameServer", "MoiLanTaiTao_TieuHaoThietLap").Trim().Length != 0) ? int.Parse(Config.IniReadValue("GameServer", "MoiLanTaiTao_TieuHaoThietLap").Trim()) : 0);
				World.MoiLan_TieuHaoSoLuong = ((Config.IniReadValue("GameServer", "MoiLan_TieuHaoSoLuong").Trim().Length != 0) ? int.Parse(Config.IniReadValue("GameServer", "MoiLan_TieuHaoSoLuong").Trim()) : 0);
				double num = ((Config.IniReadValue("GameServer", "TyLePhanTram_PhongNguVoCong").Trim().Length == 0) ? World.TyLePhanTram_PhongNguVoCong : double.Parse(Config.IniReadValue("GameServer", "TyLePhanTram_PhongNguVoCong").Trim()));
				World.TyLePhanTram_CongKichVoCong = ((Config.IniReadValue("GameServer", "TyLePhanTram_CongKichVoCong").Trim().Length == 0) ? World.TyLePhanTram_CongKichVoCong : double.Parse(Config.IniReadValue("GameServer", "TyLePhanTram_CongKichVoCong").Trim()));
				World.TanCong_PhongThu_TangCapSo = ((Config.IniReadValue("GameServer", "TanCong_PhongThu_TangCapSo").Trim().Length == 0) ? World.TanCong_PhongThu_TangCapSo : double.Parse(Config.IniReadValue("GameServer", "TanCong_PhongThu_TangCapSo").Trim()));
				World.VoCong_GiamPhongNguVoCong_TangCapSo = ((Config.IniReadValue("GameServer", "VoCong_GiamPhongNguVoCong_TangCapSo").Trim().Length == 0) ? World.VoCong_GiamPhongNguVoCong_TangCapSo : double.Parse(Config.IniReadValue("GameServer", "VoCong_GiamPhongNguVoCong_TangCapSo").Trim()));
				if (World.TyLePhanTram_PhongNguVoCong != num)
				{
					World.TyLePhanTram_PhongNguVoCong = num;
					foreach (Players players in World.allConnectedChars.Values)
					{
						players.CalculateCharacterEquipmentData();
					}
				}
				World.CongTac_PhatHienNhipTim = ((Config.IniReadValue("GameServer", "CongTac_PhatHienNhipTim").Trim().Length != 0) ? int.Parse(Config.IniReadValue("GameServer", "CongTac_PhatHienNhipTim").Trim()) : 0);
				World.HoatDong_PhatHienNhipTim = ((Config.IniReadValue("GameServer", "HoatDong_PhatHienNhipTim").Trim().Length != 0) ? int.Parse(Config.IniReadValue("GameServer", "HoatDong_PhatHienNhipTim").Trim()) : 0);
				World.NguongThoiGian_PhatHienNhipTim = ((Config.IniReadValue("GameServer", "NguongThoiGian_PhatHienNhipTim").Trim().Length != 0) ? int.Parse(Config.IniReadValue("GameServer", "NguongThoiGian_PhatHienNhipTim").Trim()) : 0);
				World.ThoiLuong_PhatHienNhipTim = ((Config.IniReadValue("GameServer", "ThoiLuong_PhatHienNhipTim").Trim().Length != 0) ? int.Parse(Config.IniReadValue("GameServer", "ThoiLuong_PhatHienNhipTim").Trim()) : 0);
				World.CheDo_AnToan_TieuThuCash = ((Config.IniReadValue("GameServer", "CheDo_AnToan_TieuThuCash").Trim().Length != 0) ? int.Parse(Config.IniReadValue("GameServer", "CheDo_AnToan_TieuThuCash").Trim()) : 0);
				World.MoiLan_SuTuHong_TieuHaoCash = ((Config.IniReadValue("GameServer", "MoiLan_SuTuHong_TieuHaoCash").Trim().Length == 0) ? World.MoiLan_SuTuHong_TieuHaoCash : int.Parse(Config.IniReadValue("GameServer", "MoiLan_SuTuHong_TieuHaoCash").Trim()));
				World.ChoPhep_MoSoLuong_NhieuHon = ((Config.IniReadValue("GameServer", "ChoPhep_MoSoLuong_NhieuHon").Trim().Length == 0) ? World.ChoPhep_MoSoLuong_NhieuHon : int.Parse(Config.IniReadValue("GameServer", "ChoPhep_MoSoLuong_NhieuHon").Trim()));
				World.SoLuong_Cash_MoiLanTieuThu = ((Config.IniReadValue("GameServer", "SoLuong_Cash_MoiLanTieuThu").Trim().Length == 0) ? World.SoLuong_Cash_MoiLanTieuThu : int.Parse(Config.IniReadValue("GameServer", "SoLuong_Cash_MoiLanTieuThu").Trim()));
				text = "CoDatCuocCash_TrenSanTapPKHayKhong";
				World.CoDatCuocCash_TrenSanTapPKHayKhong = ((Config.IniReadValue("GameServer", "CoDatCuocCash_TrenSanTapPKHayKhong").Trim().Length == 0) ? World.CoDatCuocCash_TrenSanTapPKHayKhong : int.Parse(Config.IniReadValue("GameServer", "CoDatCuocCash_TrenSanTapPKHayKhong").Trim()));
				text = "PhiVaoCua_ToiThieu";
				World.PhiVaoCua_ToiThieu = ((Config.IniReadValue("GameServer", "PhiVaoCua_ToiThieu").Trim().Length == 0) ? World.PhiVaoCua_ToiThieu : int.Parse(Config.IniReadValue("GameServer", "PhiVaoCua_ToiThieu").Trim()));
				text = "SanTapTienThue_TiLePhanTram";
				World.SanTapTienThue_TiLePhanTram = ((Config.IniReadValue("GameServer", "SanTapTienThue_TiLePhanTram").Trim().Length == 0) ? World.SanTapTienThue_TiLePhanTram : double.Parse(Config.IniReadValue("GameServer", "SanTapTienThue_TiLePhanTram").Trim()));
				text = "SanTapPhamVi_HieuQua";
				World.SanTapPhamVi_HieuQua = ((Config.IniReadValue("GameServer", "SanTapPhamVi_HieuQua").Trim().Length == 0) ? World.SanTapPhamVi_HieuQua : float.Parse(Config.IniReadValue("GameServer", "SanTapPhamVi_HieuQua").Trim()));
				text = "CashBiTru_SauKhiTruDiem";
				World.CashBiTru_SauKhiTruDiem = ((Config.IniReadValue("GameServer", "CashBiTru_SauKhiTruDiem").Trim().Length == 0) ? World.CashBiTru_SauKhiTruDiem : int.Parse(Config.IniReadValue("GameServer", "CashBiTru_SauKhiTruDiem").Trim()));
				text = "TienBiTru_SauKhiTruDiem";
				World.TienBiTru_SauKhiTruDiem = ((Config.IniReadValue("GameServer", "TienBiTru_SauKhiTruDiem").Trim().Length == 0) ? World.TienBiTru_SauKhiTruDiem : int.Parse(Config.IniReadValue("GameServer", "TienBiTru_SauKhiTruDiem").Trim()));
				text = "SoLuongChoPhep_NguoiChoiDatCuoc";
				World.SoLuongChoPhep_NguoiChoiDatCuoc = ((Config.IniReadValue("GameServer", "SoLuongChoPhep_NguoiChoiDatCuoc").Trim().Length == 0) ? World.SoLuongChoPhep_NguoiChoiDatCuoc : int.Parse(Config.IniReadValue("GameServer", "SoLuongChoPhep_NguoiChoiDatCuoc").Trim()));
				text = "BanDoKhoa_Chat";
				World.BanDoKhoa_Chat = Config.IniReadValue("GameServer", "BanDoKhoa_Chat").Trim();
				text = "HanChe_CapDo_Nhom";
				World.HanChe_CapDo_Nhom = ((Config.IniReadValue("GameServer", "HanChe_CapDo_Nhom").Trim().Length == 0) ? World.HanChe_CapDo_Nhom : int.Parse(Config.IniReadValue("GameServer", "HanChe_CapDo_Nhom").Trim()));
				text = "ChetCoMatKinhNghiemKhong";
				World.ChetCoMatKinhNghiemKhong = ((Config.IniReadValue("GameServer", "ChetCoMatKinhNghiemKhong").Trim().Length == 0) ? World.ChetCoMatKinhNghiemKhong : int.Parse(Config.IniReadValue("GameServer", "ChetCoMatKinhNghiemKhong").Trim()));
				text = "VIPPhanTram_TangKinhNghiem";
				World.VIPPhanTram_TangKinhNghiem = ((Config.IniReadValue("GameServer", "VIPPhanTram_TangKinhNghiem").Trim().Length == 0) ? World.VIPPhanTram_TangKinhNghiem : double.Parse(Config.IniReadValue("GameServer", "VIPPhanTram_TangKinhNghiem").Trim()));
				text = "VIPPhanTram_TangLichLuyen";
				World.VIPPhanTram_TangLichLuyen = ((Config.IniReadValue("GameServer", "VIPPhanTram_TangLichLuyen").Trim().Length == 0) ? World.VIPPhanTram_TangLichLuyen : double.Parse(Config.IniReadValue("GameServer", "VIPPhanTram_TangLichLuyen").Trim()));
				text = "VIPPhanTram_TangTien";
				World.VIPPhanTram_TangTien = ((Config.IniReadValue("GameServer", "VIPPhanTram_TangTien").Trim().Length == 0) ? World.VIPPhanTram_TangTien : double.Parse(Config.IniReadValue("GameServer", "VIPPhanTram_TangTien").Trim()));
				text = "PT_Full_KinhNghiemTangThem";
				World.PT_Full_KinhNghiemTangThem = ((Config.IniReadValue("GameServer", "PT_Full_KinhNghiemTangThem").Trim().Length == 0) ? World.PT_Full_KinhNghiemTangThem : double.Parse(Config.IniReadValue("GameServer", "PT_Full_KinhNghiemTangThem").Trim()));
				text = "DaiPhuPK_KhoangCach";
				World.DaiPhuPK_KhoangCach = ((Config.IniReadValue("GameServer", "DaiPhuPK_KhoangCach").Trim().Length == 0) ? World.DaiPhuPK_KhoangCach : double.Parse(Config.IniReadValue("GameServer", "DaiPhuPK_KhoangCach").Trim()));
				text = "CungTienPK_KhoangCach";
				World.CungTienPK_KhoangCach = ((Config.IniReadValue("GameServer", "CungTienPK_KhoangCach").Trim().Length == 0) ? World.CungTienPK_KhoangCach : double.Parse(Config.IniReadValue("GameServer", "CungTienPK_KhoangCach").Trim()));
				text = "NhungNgheNghiepKhac_CongKichKhoangCach";
				World.NhungNgheNghiepKhac_CongKichKhoangCach = ((Config.IniReadValue("GameServer", "NhungNgheNghiepKhac_CongKichKhoangCach").Trim().Length == 0) ? World.NhungNgheNghiepKhac_CongKichKhoangCach : double.Parse(Config.IniReadValue("GameServer", "NhungNgheNghiepKhac_CongKichKhoangCach").Trim()));
				text = "DaiPhu_DanhQuaiKhoangCach";
				World.DaiPhu_DanhQuaiKhoangCach = ((Config.IniReadValue("GameServer", "DaiPhu_DanhQuaiKhoangCach").Trim().Length == 0) ? World.DaiPhu_DanhQuaiKhoangCach : double.Parse(Config.IniReadValue("GameServer", "DaiPhu_DanhQuaiKhoangCach").Trim()));
				text = "CungTienPK_KhoangCach";
				World.CungTien_DanhQuaiKhoangCach = ((Config.IniReadValue("GameServer", "CungTien_DanhQuaiKhoangCach").Trim().Length == 0) ? World.CungTien_DanhQuaiKhoangCach : double.Parse(Config.IniReadValue("GameServer", "CungTien_DanhQuaiKhoangCach").Trim()));
				text = "NhungNgheNghiepKhac_CongKichKhoangCach";
				World.NhungNgheNghiepKhac_DanhQuaiKhoangCach = ((Config.IniReadValue("GameServer", "NhungNgheNghiepKhac_DanhQuaiKhoangCach").Trim().Length == 0) ? World.NhungNgheNghiepKhac_DanhQuaiKhoangCach : double.Parse(Config.IniReadValue("GameServer", "NhungNgheNghiepKhac_DanhQuaiKhoangCach").Trim()));
				text = "TyLePhanTram_GiamXuong_KinhNghiemNhanDuoc";
				World.TyLePhanTram_GiamXuong_KinhNghiemNhanDuoc = ((Config.IniReadValue("GameServer", "TyLePhanTram_GiamXuong_KinhNghiemNhanDuoc").Trim().Length == 0) ? World.TyLePhanTram_GiamXuong_KinhNghiemNhanDuoc : double.Parse(Config.IniReadValue("GameServer", "TyLePhanTram_GiamXuong_KinhNghiemNhanDuoc").Trim()));
				text = "PhanTram_GiamXuong_TienNhanDuoc";
				World.PhanTram_GiamXuong_TienNhanDuoc = ((Config.IniReadValue("GameServer", "PhanTram_GiamXuong_TienNhanDuoc").Trim().Length == 0) ? World.PhanTram_GiamXuong_TienNhanDuoc : double.Parse(Config.IniReadValue("GameServer", "PhanTram_GiamXuong_TienNhanDuoc").Trim()));
				text = "TyLePhanTram_GiamXuong_TienNhanDuoc";
				World.TyLePhanTram_GiamXuong_TienNhanDuoc = ((Config.IniReadValue("GameServer", "TyLePhanTram_GiamXuong_TienNhanDuoc").Trim().Length == 0) ? World.TyLePhanTram_GiamXuong_TienNhanDuoc : double.Parse(Config.IniReadValue("GameServer", "TyLePhanTram_GiamXuong_TienNhanDuoc").Trim()));
				World.Hang1_GiaiThuong_Cash = ((Config.IniReadValue("GameServer", "Hang1_GiaiThuong_Cash").Trim().Length == 0) ? 500 : int.Parse(Config.IniReadValue("GameServer", "Hang1_GiaiThuong_Cash").Trim()));
				text = "ThoiGianBatDau_KinhNghiemLonNhat";
				World.ThoiGianBatDau_KinhNghiemLonNhat = ((Config.IniReadValue("GameServer", "ThoiGianBatDau_KinhNghiemLonNhat").Trim().Length == 0) ? World.ThoiGianBatDau_KinhNghiemLonNhat : int.Parse(Config.IniReadValue("GameServer", "ThoiGianBatDau_KinhNghiemLonNhat").Trim()));
				text = "ThoiGianKetThuc_KinhNghiemLonNhat";
				World.ThoiGianKetThuc_KinhNghiemLonNhat = ((Config.IniReadValue("GameServer", "ThoiGianKetThuc_KinhNghiemLonNhat").Trim().Length == 0) ? World.ThoiGianKetThuc_KinhNghiemLonNhat : int.Parse(Config.IniReadValue("GameServer", "ThoiGianKetThuc_KinhNghiemLonNhat").Trim()));
				text = "KinhNghiemGiaTang_BoiSo";
				World.KinhNghiemGiaTang_BoiSo = ((Config.IniReadValue("GameServer", "KinhNghiemGiaTang_BoiSo").Trim().Length == 0) ? World.KinhNghiemGiaTang_BoiSo : double.Parse(Config.IniReadValue("GameServer", "KinhNghiemGiaTang_BoiSo").Trim()));
				text = "MovementIntervalTime";
				World.MovementIntervalTime = ((Config.IniReadValue("GameServer", "MovementIntervalTime").Trim().Length == 0) ? World.MovementIntervalTime : int.Parse(Config.IniReadValue("GameServer", "MovementIntervalTime").Trim()));
				World.CoMoRa_HeThong_MonChien = ((Config.IniReadValue("GameServer", "CoMoRa_HeThong_MonChien").Trim().Length == 0) ? World.CoMoRa_HeThong_MonChien : int.Parse(Config.IniReadValue("GameServer", "CoMoRa_HeThong_MonChien").Trim()));
				World.HeThong_MonChien_Gio = ((Config.IniReadValue("GameServer", "HeThong_MonChien_Gio").Trim().Length == 0) ? World.HeThong_MonChien_Gio : int.Parse(Config.IniReadValue("GameServer", "HeThong_MonChien_Gio").Trim()));
				World.HeThong_MonChien_Phut = ((Config.IniReadValue("GameServer", "HeThong_MonChien_Phut").Trim().Length == 0) ? World.HeThong_MonChien_Phut : int.Parse(Config.IniReadValue("GameServer", "HeThong_MonChien_Phut").Trim()));
				World.HeThong_MonChien_Giay = ((Config.IniReadValue("GameServer", "HeThong_MonChien_Giay").Trim().Length == 0) ? World.HeThong_MonChien_Giay : int.Parse(Config.IniReadValue("GameServer", "HeThong_MonChien_Giay").Trim()));
				World.HeThong_MonChien_CanCash = ((Config.IniReadValue("GameServer", "HeThong_MonChien_CanCash").Trim().Length == 0) ? World.HeThong_MonChien_CanCash : int.Parse(Config.IniReadValue("GameServer", "HeThong_MonChien_CanCash").Trim()));
				World.X2KinhNghiem_CapDo_GioiHanCaoNhat = ((Config.IniReadValue("GameServer", "X2KinhNghiem_CapDo_GioiHanCaoNhat").Trim().Length == 0) ? World.X2KinhNghiem_CapDo_GioiHanCaoNhat : int.Parse(Config.IniReadValue("GameServer", "X2KinhNghiem_CapDo_GioiHanCaoNhat").Trim()));
				World.X2TienTai_CapDo_GioiHanCaoNhat = ((Config.IniReadValue("GameServer", "X2TienTai_CapDo_GioiHanCaoNhat").Trim().Length == 0) ? World.X2TienTai_CapDo_GioiHanCaoNhat : int.Parse(Config.IniReadValue("GameServer", "X2TienTai_CapDo_GioiHanCaoNhat").Trim()));
				World.X2LichLuyen_CapDo_GioiHanCaoNhat = ((Config.IniReadValue("GameServer", "X2LichLuyen_CapDo_GioiHanCaoNhat").Trim().Length == 0) ? World.X2LichLuyen_CapDo_GioiHanCaoNhat : int.Parse(Config.IniReadValue("GameServer", "X2LichLuyen_CapDo_GioiHanCaoNhat").Trim()));
				World.X2BaoSuat_CapDo_GioiHanCaoNhat = ((Config.IniReadValue("GameServer", "X2BaoSuat_CapDo_GioiHanCaoNhat").Trim().Length == 0) ? World.X2BaoSuat_CapDo_GioiHanCaoNhat : int.Parse(Config.IniReadValue("GameServer", "X2BaoSuat_CapDo_GioiHanCaoNhat").Trim()));
				World.X2CapDo_GioiHanCaoNhat_BoiSo = ((Config.IniReadValue("GameServer", "X2CapDo_GioiHanCaoNhat_BoiSo").Trim().Length == 0) ? World.X2CapDo_GioiHanCaoNhat_BoiSo : double.Parse(Config.IniReadValue("GameServer", "X2CapDo_GioiHanCaoNhat_BoiSo").Trim()));
				World.GioiHan_Level_CaoNhat = ((Config.IniReadValue("GameServer", "GioiHan_Level_CaoNhat").Trim().Length == 0) ? World.GioiHan_Level_CaoNhat : int.Parse(Config.IniReadValue("GameServer", "GioiHan_Level_CaoNhat").Trim()));
				text = "ThienQuan_TyLePhanTramKinhNghiep_CoSo";
				World.ThienQuan_TyLePhanTramKinhNghiep_CoSo = ((Config.IniReadValue("GameServer", "ThienQuan_TyLePhanTramKinhNghiep_CoSo").Trim().Length == 0) ? World.ThienQuan_TyLePhanTramKinhNghiep_CoSo : double.Parse(Config.IniReadValue("GameServer", "ThienQuan_TyLePhanTramKinhNghiep_CoSo").Trim()));
				text = "ThienQuan_TyLePhanTram_RotVatPham_TangCao_CoSo";
				World.ThienQuan_TyLePhanTram_RotVatPham_TangCao_CoSo = ((Config.IniReadValue("GameServer", "ThienQuan_TyLePhanTram_RotVatPham_TangCao_CoSo").Trim().Length == 0) ? World.ThienQuan_TyLePhanTram_RotVatPham_TangCao_CoSo : int.Parse(Config.IniReadValue("GameServer", "ThienQuan_TyLePhanTram_RotVatPham_TangCao_CoSo").Trim()));
				text = "ThienQuan_TyLePhanTramKinhNghiep_TangLen";
				World.ThienQuan_TyLePhanTramKinhNghiep_TangLen = ((Config.IniReadValue("GameServer", "ThienQuan_TyLePhanTramKinhNghiep_TangLen").Trim().Length == 0) ? World.ThienQuan_TyLePhanTramKinhNghiep_TangLen : double.Parse(Config.IniReadValue("GameServer", "ThienQuan_TyLePhanTramKinhNghiep_TangLen").Trim()));
				text = "TangTiLe_RotVatPham_TrongDiaDo";
				World.TangTiLe_RotVatPham_TrongDiaDo = ((Config.IniReadValue("GameServer", "TangTiLe_RotVatPham_TrongDiaDo").Trim().Length == 0) ? World.TangTiLe_RotVatPham_TrongDiaDo : int.Parse(Config.IniReadValue("GameServer", "TangTiLe_RotVatPham_TrongDiaDo").Trim()));
				text = "TieuThu_ThietBi";
				World.TieuThu_ThietBi = ((Config.IniReadValue("GameServer", "TieuThu_ThietBi").Trim().Length == 0) ? World.TieuThu_ThietBi : int.Parse(Config.IniReadValue("GameServer", "TieuThu_ThietBi").Trim()));
				text = "SoLuong_CapNhat_ThietBi";
				World.SoLuong_CapNhat_ThietBi = ((Config.IniReadValue("GameServer", "SoLuong_CapNhat_ThietBi").Trim().Length == 0) ? World.SoLuong_CapNhat_ThietBi : int.Parse(Config.IniReadValue("GameServer", "SoLuong_CapNhat_ThietBi").Trim()));
				text = "ChoTuLuyen_CoMoHayKhong";
				World.ChoTuLuyen_CoMoHayKhong = ((Config.IniReadValue("GameServer", "ChoTuLuyen_CoMoHayKhong").Trim().Length == 0) ? World.ChoTuLuyen_CoMoHayKhong : int.Parse(Config.IniReadValue("GameServer", "ChoTuLuyen_CoMoHayKhong").Trim()));
				text = "VatPhamThuong_MonChienID";
				World.VatPhamThuong_MonChienID = ((Config.IniReadValue("GameServer", "VatPhamThuong_MonChienID").Trim().Length == 0) ? World.VatPhamThuong_MonChienID : int.Parse(Config.IniReadValue("GameServer", "VatPhamThuong_MonChienID").Trim()));
				World.CoMoKhoa_PhatHienCongKich_HayKhong = ((Config.IniReadValue("GameServer", "CoMoKhoa_PhatHienCongKich_HayKhong").Trim().Length == 0) ? World.CoMoKhoa_PhatHienCongKich_HayKhong : int.Parse(Config.IniReadValue("GameServer", "CoMoKhoa_PhatHienCongKich_HayKhong").Trim()));
				World.KhoaNguoi_SoLanTanCong_CaoNhat = ((Config.IniReadValue("GameServer", "KhoaNguoi_SoLanTanCong_CaoNhat").Trim().Length == 0) ? World.KhoaNguoi_SoLanTanCong_CaoNhat : int.Parse(Config.IniReadValue("GameServer", "KhoaNguoi_SoLanTanCong_CaoNhat").Trim()));
				World.KhoaNguoi_CongKich_KiemTraThaoTac = ((Config.IniReadValue("GameServer", "KhoaNguoi_CongKich_KiemTraThaoTac").Trim().Length == 0) ? World.KhoaNguoi_CongKich_KiemTraThaoTac : int.Parse(Config.IniReadValue("GameServer", "KhoaNguoi_CongKich_KiemTraThaoTac").Trim()));
				World.LichTrinhXuatHienBOSS_NgauNhien = Config.IniReadValue("GameServer", "LichTrinhXuatHienBOSS_NgauNhien").Trim();
				World.BangHang1PhanThuong_DanhHieu = Config.IniReadValue("GameServer", "BangHang1PhanThuong_DanhHieu").Trim().Split(new char[] { ';' });
				World.BangHang2PhanThuong_DanhHieu = Config.IniReadValue("GameServer", "BangHang2PhanThuong_DanhHieu").Trim().Split(new char[] { ';' });
				World.BangHang3PhanThuong_DanhHieu = Config.IniReadValue("GameServer", "BangHang3PhanThuong_DanhHieu").Trim().Split(new char[] { ';' });
				World.WhetherTheCurrentLineIsSilver = ((Config.IniReadValue("GameServer", "WhetherTheCurrentLineIsSilver").Trim().Length == 0) ? World.WhetherTheCurrentLineIsSilver : int.Parse(Config.IniReadValue("GameServer", "WhetherTheCurrentLineIsSilver").Trim()));
				World.CoMo_ThiTruongTraoDoiTienXu = ((Config.IniReadValue("GameServer", "CoMo_ThiTruongTraoDoiTienXu").Trim().Length == 0) ? World.CoMo_ThiTruongTraoDoiTienXu : int.Parse(Config.IniReadValue("GameServer", "CoMo_ThiTruongTraoDoiTienXu").Trim()));
				World.CongHienCash_Lenh = Config.IniReadValue("GameServer", "CongHienCash_Lenh").Trim();
				World.CongHienCash_SoLuong = int.Parse(Config.IniReadValue("GameServer", "CongHienCash_SoLuong").Trim());
				World.CongHienCash_DiemVinhDu = int.Parse(Config.IniReadValue("GameServer", "CongHienCash_DiemVinhDu").Trim());
				World.HoaHongHang1GiaiThuong = Config.IniReadValue("GameServer", "HoaHongHang1GiaiThuong").Trim().Split(new char[] { ';' });
				World.HoaHongHang2GiaiThuong = Config.IniReadValue("GameServer", "HoaHongHang2GiaiThuong").Trim().Split(new char[] { ';' });
				World.HoaHongHang3GiaiThuong = Config.IniReadValue("GameServer", "HoaHongHang3GiaiThuong").Trim().Split(new char[] { ';' });
				World.HoaHongHang4GiaiThuong = Config.IniReadValue("GameServer", "HoaHongHang4GiaiThuong").Trim().Split(new char[] { ';' });
				World.HoaHongHang5GiaiThuong = Config.IniReadValue("GameServer", "HoaHongHang5GiaiThuong").Trim().Split(new char[] { ';' });
				World.PartitionNumber = Config.IniReadValue("GameServer", "PartitionNumber").Trim();
				World.Nguoi_GuiThu = ((Config.IniReadValue("GameServer", "Nguoi_GuiThu").Trim() == "") ? World.Nguoi_GuiThu : Config.IniReadValue("GameServer", "Nguoi_GuiThu").Trim());
				World.DangNhap_TruyenThuNoiDung = ((Config.IniReadValue("GameServer", "DangNhap_TruyenThuNoiDung").Trim() == "") ? World.DangNhap_TruyenThuNoiDung : Config.IniReadValue("GameServer", "DangNhap_TruyenThuNoiDung").Trim());
				World.AtPort = ((Config.IniReadValue("GameServer", "AtPort").Trim() == "") ? World.AtPort : int.Parse(Config.IniReadValue("GameServer", "AtPort").Trim()));
				World.TocDoLonNhat_VuotQuaSoLan_ThaoTac = ((Config.IniReadValue("GameServer", "TocDoLonNhat_VuotQuaSoLan_ThaoTac").Trim().Length == 0) ? World.TocDoLonNhat_VuotQuaSoLan_ThaoTac : int.Parse(Config.IniReadValue("GameServer", "TocDoLonNhat_VuotQuaSoLan_ThaoTac").Trim()));
				World.SoLan_VuotQuaChoPhep_Trong30Giay = ((Config.IniReadValue("GameServer", "SoLan_VuotQuaChoPhep_Trong30Giay").Trim().Length == 0) ? World.SoLan_VuotQuaChoPhep_Trong30Giay : int.Parse(Config.IniReadValue("GameServer", "SoLan_VuotQuaChoPhep_Trong30Giay").Trim()));
				World.LuongVoHuan_CuoiTuan = ((Config.IniReadValue("GameServer", "LuongVoHuan_CuoiTuan").Trim().Length == 0) ? World.LuongVoHuan_CuoiTuan : int.Parse(Config.IniReadValue("GameServer", "LuongVoHuan_CuoiTuan").Trim()));
				World.GioiHanVoHuanMoiNgay_Cap2 = ((Config.IniReadValue("GameServer", "GioiHanVoHuanMoiNgay_Cap2").Trim().Length == 0) ? World.GioiHanVoHuanMoiNgay_Cap2 : int.Parse(Config.IniReadValue("GameServer", "GioiHanVoHuanMoiNgay_Cap2").Trim()));
				World.GioiHanVoHuanMoiNgay_Cap3 = ((Config.IniReadValue("GameServer", "GioiHanVoHuanMoiNgay_Cap3").Trim().Length == 0) ? World.GioiHanVoHuanMoiNgay_Cap3 : int.Parse(Config.IniReadValue("GameServer", "GioiHanVoHuanMoiNgay_Cap3").Trim()));
				World.GioiHanVoHuanMoiNgay_Cap4 = ((Config.IniReadValue("GameServer", "GioiHanVoHuanMoiNgay_Cap4").Trim().Length == 0) ? World.GioiHanVoHuanMoiNgay_Cap4 : int.Parse(Config.IniReadValue("GameServer", "GioiHanVoHuanMoiNgay_Cap4").Trim()));
				World.GioiHanVoHuanMoiNgay_Cap5 = ((Config.IniReadValue("GameServer", "GioiHanVoHuanMoiNgay_Cap5").Trim().Length == 0) ? World.GioiHanVoHuanMoiNgay_Cap5 : int.Parse(Config.IniReadValue("GameServer", "GioiHanVoHuanMoiNgay_Cap5").Trim()));
				World.GioiHanVoHuanMoiNgay_Cap6 = ((Config.IniReadValue("GameServer", "GioiHanVoHuanMoiNgay_Cap6").Trim().Length == 0) ? World.GioiHanVoHuanMoiNgay_Cap6 : int.Parse(Config.IniReadValue("GameServer", "GioiHanVoHuanMoiNgay_Cap6").Trim()));
				World.GioiHanVoHuanMoiNgay_Cap7 = ((Config.IniReadValue("GameServer", "GioiHanVoHuanMoiNgay_Cap7").Trim().Length == 0) ? World.GioiHanVoHuanMoiNgay_Cap7 : int.Parse(Config.IniReadValue("GameServer", "GioiHanVoHuanMoiNgay_Cap7").Trim()));
				World.GioiHanVoHuanMoiNgay_Cap8 = ((Config.IniReadValue("GameServer", "GioiHanVoHuanMoiNgay_Cap8").Trim().Length == 0) ? World.GioiHanVoHuanMoiNgay_Cap8 : int.Parse(Config.IniReadValue("GameServer", "GioiHanVoHuanMoiNgay_Cap8").Trim()));
				World.GioiHanVoHuanMoiNgay_Cap9 = ((Config.IniReadValue("GameServer", "GioiHanVoHuanMoiNgay_Cap9").Trim().Length == 0) ? World.GioiHanVoHuanMoiNgay_Cap9 : int.Parse(Config.IniReadValue("GameServer", "GioiHanVoHuanMoiNgay_Cap9").Trim()));
				World.GioiHanVoHuanMoiNgay_Cap10 = ((Config.IniReadValue("GameServer", "GioiHanVoHuanMoiNgay_Cap10").Trim().Length == 0) ? World.GioiHanVoHuanMoiNgay_Cap10 : int.Parse(Config.IniReadValue("GameServer", "GioiHanVoHuanMoiNgay_Cap10").Trim()));
				World.ThangChuc_1_KinhNghiemTile_PhanTram = ((Config.IniReadValue("GameServer", "ThangChuc_1_KinhNghiemTile_PhanTram") == string.Empty) ? World.ThangChuc_1_KinhNghiemTile_PhanTram : double.Parse(Config.IniReadValue("GameServer", "ThangChuc_1_KinhNghiemTile_PhanTram")));
				World.ThangChuc_2_KinhNghiemTile_PhanTram = ((Config.IniReadValue("GameServer", "ThangChuc_2_KinhNghiemTile_PhanTram") == string.Empty) ? World.ThangChuc_2_KinhNghiemTile_PhanTram : double.Parse(Config.IniReadValue("GameServer", "ThangChuc_2_KinhNghiemTile_PhanTram")));
				World.ThangChuc_3_KinhNghiemTile_PhanTram = ((Config.IniReadValue("GameServer", "ThangChuc_3_KinhNghiemTile_PhanTram") == string.Empty) ? World.ThangChuc_3_KinhNghiemTile_PhanTram : double.Parse(Config.IniReadValue("GameServer", "ThangChuc_3_KinhNghiemTile_PhanTram")));
				World.ThangChuc_4_KinhNghiemTile_PhanTram = ((Config.IniReadValue("GameServer", "ThangChuc_4_KinhNghiemTile_PhanTram") == string.Empty) ? World.ThangChuc_4_KinhNghiemTile_PhanTram : double.Parse(Config.IniReadValue("GameServer", "ThangChuc_4_KinhNghiemTile_PhanTram")));
				World.ThangChuc_5_KinhNghiemTile_PhanTram = ((Config.IniReadValue("GameServer", "ThangChuc_5_KinhNghiemTile_PhanTram") == string.Empty) ? World.ThangChuc_5_KinhNghiemTile_PhanTram : double.Parse(Config.IniReadValue("GameServer", "ThangChuc_5_KinhNghiemTile_PhanTram")));
				World.ThangChuc_6_KinhNghiemTile_PhanTram = ((Config.IniReadValue("GameServer", "ThangChuc_6_KinhNghiemTile_PhanTram") == string.Empty) ? World.ThangChuc_6_KinhNghiemTile_PhanTram : double.Parse(Config.IniReadValue("GameServer", "ThangChuc_6_KinhNghiemTile_PhanTram")));
				World.ThangChuc_7_KinhNghiemTile_PhanTram = ((Config.IniReadValue("GameServer", "ThangChuc_7_KinhNghiemTile_PhanTram") == string.Empty) ? World.ThangChuc_7_KinhNghiemTile_PhanTram : double.Parse(Config.IniReadValue("GameServer", "ThangChuc_7_KinhNghiemTile_PhanTram")));
				World.ThangChuc_8_KinhNghiemTile_PhanTram = ((Config.IniReadValue("GameServer", "ThangChuc_8_KinhNghiemTile_PhanTram") == string.Empty) ? World.ThangChuc_8_KinhNghiemTile_PhanTram : double.Parse(Config.IniReadValue("GameServer", "ThangChuc_8_KinhNghiemTile_PhanTram")));
				World.ThangChuc_9_KinhNghiemTile_PhanTram = ((Config.IniReadValue("GameServer", "ThangChuc_9_KinhNghiemTile_PhanTram") == string.Empty) ? World.ThangChuc_9_KinhNghiemTile_PhanTram : double.Parse(Config.IniReadValue("GameServer", "ThangChuc_9_KinhNghiemTile_PhanTram")));
				World.ThangChuc_10_KinhNghiemTile_PhanTram = ((Config.IniReadValue("GameServer", "ThangChuc_10_KinhNghiemTile_PhanTram") == string.Empty) ? World.ThangChuc_10_KinhNghiemTile_PhanTram : double.Parse(Config.IniReadValue("GameServer", "ThangChuc_10_KinhNghiemTile_PhanTram")));
				World.DiDong_TocDo = Config.IniReadValue("GameServer", "TocDoDiChuyen_Max").Trim().Split(new char[] { ';' });
				World.HoatDongPhatHien_Plugin = ((Config.IniReadValue("GameServer", "HoatDongPhatHien_Plugin").Trim().Length == 0) ? World.HoatDongPhatHien_Plugin : int.Parse(Config.IniReadValue("GameServer", "HoatDongPhatHien_Plugin").Trim()));
				World.PhaiChang_ChoPhepNhanhChong_CongKich = ((Config.IniReadValue("GameServer", "PhaiChang_ChoPhepNhanhChong_CongKich").Trim().Length == 0) ? World.PhaiChang_ChoPhepNhanhChong_CongKich : int.Parse(Config.IniReadValue("GameServer", "PhaiChang_ChoPhepNhanhChong_CongKich").Trim()));
				World.PhaiChang_MoRaBonViThan_HeThong = ((Config.IniReadValue("GameServer", "PhaiChang_MoRaBonViThan_HeThong").Trim().Length == 0) ? World.PhaiChang_MoRaBonViThan_HeThong : int.Parse(Config.IniReadValue("GameServer", "PhaiChang_MoRaBonViThan_HeThong").Trim()));
				World.CoHoTro_MoRongChuSo_VatPham_ThuocTinhHayKhong = ((Config.IniReadValue("GameServer", "CoHoTro_MoRongChuSo_VatPham_ThuocTinhHayKhong").Trim().Length == 0) ? World.PhaiChang_MoRaBonViThan_HeThong : int.Parse(Config.IniReadValue("GameServer", "CoHoTro_MoRongChuSo_VatPham_ThuocTinhHayKhong").Trim()));
				World.VuKhiPK_RoiDoBen = ((Config.IniReadValue("GameServer", "VuKhiPK_RoiDoBen").Trim().Length == 0) ? World.VuKhiPK_RoiDoBen : int.Parse(Config.IniReadValue("GameServer", "VuKhiPK_RoiDoBen").Trim()));
				World.DoPhongNguPK_RoiDoBen = ((Config.IniReadValue("GameServer", "DoPhongNguPK_RoiDoBen").Trim().Length == 0) ? World.DoPhongNguPK_RoiDoBen : int.Parse(Config.IniReadValue("GameServer", "DoPhongNguPK_RoiDoBen").Trim()));
				World.ThoiGianTreoMay_AnToan = ((Config.IniReadValue("GameServer", "ThoiGianTreoMay_AnToan").Trim().Length == 0) ? World.ThoiGianTreoMay_AnToan : int.Parse(Config.IniReadValue("GameServer", "ThoiGianTreoMay_AnToan").Trim()));
				World.TyLe_CuongHoa_ThanThu = ((Config.IniReadValue("GameServer", "TyLe_CuongHoa_ThanThu").Trim().Length == 0) ? World.TyLe_CuongHoa_ThanThu : double.Parse(Config.IniReadValue("GameServer", "TyLe_CuongHoa_ThanThu").Trim()));
				World.TyLe_CuongHoa_ThuCung = ((Config.IniReadValue("GameServer", "TyLe_CuongHoa_ThuCung").Trim().Length == 0) ? World.TyLe_CuongHoa_ThuCung : double.Parse(Config.IniReadValue("GameServer", "TyLe_CuongHoa_ThuCung").Trim()));
				World.TyLe_CuongHoa_ThanThu = ((Config.IniReadValue("GameServer", "TyLe_CuongHoa_ThanThu").Trim().Length == 0) ? World.TyLe_CuongHoa_ThanThu : double.Parse(Config.IniReadValue("GameServer", "TyLe_CuongHoa_ThanThu").Trim()));
				World.TyLe_TangCuong_VatPham = ((Config.IniReadValue("GameServer", "TyLe_TangCuong_VatPham").Trim().Length == 0) ? World.TyLe_TangCuong_VatPham : double.Parse(Config.IniReadValue("GameServer", "TyLe_TangCuong_VatPham").Trim()));
				World.TreoMayBanThuong_TangPhamCash = ((Config.IniReadValue("GameServer", "TreoMayBanThuong_TangPhamCash").Trim().Length == 0) ? World.TreoMayBanThuong_TangPhamCash : int.Parse(Config.IniReadValue("GameServer", "TreoMayBanThuong_TangPhamCash").Trim()));
				World.MuaVoHuanTrangBi_TieuHaoVoHuan = ((Config.IniReadValue("GameServer", "MuaVoHuanTrangBi_TieuHaoVoHuan").Trim().Length == 0) ? World.MuaVoHuanTrangBi_TieuHaoVoHuan : int.Parse(Config.IniReadValue("GameServer", "MuaVoHuanTrangBi_TieuHaoVoHuan").Trim()));
				World.DaoPKTonThuongThamSo = ((Config.IniReadValue("GameServer", "DaoPKTonThuongThamSo").Trim().Length == 0) ? World.DaoPKTonThuongThamSo : double.Parse(Config.IniReadValue("GameServer", "DaoPKTonThuongThamSo").Trim()));
				World.KiemPKTonThuongThamSo = ((Config.IniReadValue("GameServer", "KiemPKTonThuongThamSo").Trim().Length == 0) ? World.KiemPKTonThuongThamSo : double.Parse(Config.IniReadValue("GameServer", "KiemPKTonThuongThamSo").Trim()));
				World.ThuongPKTonThuongThamSo = ((Config.IniReadValue("GameServer", "ThuongPKTonThuongThamSo").Trim().Length == 0) ? World.ThuongPKTonThuongThamSo : double.Parse(Config.IniReadValue("GameServer", "ThuongPKTonThuongThamSo").Trim()));
				World.CungPKTonThuongThamSo = ((Config.IniReadValue("GameServer", "CungPKTonThuongThamSo").Trim().Length == 0) ? World.CungPKTonThuongThamSo : double.Parse(Config.IniReadValue("GameServer", "CungPKTonThuongThamSo").Trim()));
				World.DaiPhuPKTonThuongThamSo = ((Config.IniReadValue("GameServer", "DaiPhuPKTonThuongThamSo").Trim().Length == 0) ? World.DaiPhuPKTonThuongThamSo : double.Parse(Config.IniReadValue("GameServer", "DaiPhuPKTonThuongThamSo").Trim()));
				World.NinjaPKTonThuongThamSo = ((Config.IniReadValue("GameServer", "NinjaPKTonThuongThamSo").Trim().Length == 0) ? World.NinjaPKTonThuongThamSo : double.Parse(Config.IniReadValue("GameServer", "NinjaPKTonThuongThamSo").Trim()));
				World.CamSuPKTonThuongThamSo = ((Config.IniReadValue("GameServer", "CamSuPKTonThuongThamSo").Trim().Length == 0) ? World.CamSuPKTonThuongThamSo : double.Parse(Config.IniReadValue("GameServer", "CamSuPKTonThuongThamSo").Trim()));
				World.HanBaoQuanPKTonThuongThamSo = ((Config.IniReadValue("GameServer", "HanBaoQuanPKTonThuongThamSo").Trim().Length == 0) ? World.HanBaoQuanPKTonThuongThamSo : double.Parse(Config.IniReadValue("GameServer", "HanBaoQuanPKTonThuongThamSo").Trim()));
				World.DamHoaLienPKTonThuongThamSo = ((Config.IniReadValue("GameServer", "DamHoaLienPKTonThuongThamSo").Trim().Length == 0) ? World.DamHoaLienPKTonThuongThamSo : double.Parse(Config.IniReadValue("GameServer", "DamHoaLienPKTonThuongThamSo").Trim()));
				World.QuyenSuPKTonThuongThamSo = ((Config.IniReadValue("GameServer", "QuyenSuPKTonThuongThamSo").Trim().Length == 0) ? World.QuyenSuPKTonThuongThamSo : double.Parse(Config.IniReadValue("GameServer", "QuyenSuPKTonThuongThamSo").Trim()));
				World.MaiLieuChanPKTonThuongThamSo = ((Config.IniReadValue("GameServer", "MaiLieuChanPKTonThuongThamSo").Trim().Length == 0) ? World.MaiLieuChanPKTonThuongThamSo : double.Parse(Config.IniReadValue("GameServer", "MaiLieuChanPKTonThuongThamSo").Trim()));
				World.TuHaoPKTonThuongThamSo = ((Config.IniReadValue("GameServer", "TuHaoPKTonThuongThamSo").Trim().Length == 0) ? World.TuHaoPKTonThuongThamSo : double.Parse(Config.IniReadValue("GameServer", "TuHaoPKTonThuongThamSo").Trim()));
				World.ThongBao_KhiVaoGame = ((Config.IniReadValue("GameServer", "ThongBao_KhiVaoGame").Trim().Length == 0) ? World.ThongBao_KhiVaoGame : Config.IniReadValue("GameServer", "ThongBao_KhiVaoGame").Trim());
				World.Tool_AddItem_Images_Path = ((Config.IniReadValue("GameServer", "Tool_AddItem_Images_Path").Trim().Length == 0) ? World.Tool_AddItem_Images_Path : Config.IniReadValue("GameServer", "Tool_AddItem_Images_Path").Trim());
				World.Show_Packet_Number = ((Config.IniReadValue("GameServer", "Show_Packet_Number").Trim().Length == 0) ? World.Show_Packet_Number : int.Parse(Config.IniReadValue("GameServer", "Show_Packet_Number").Trim()));
				World.SetAdminCommand = ((Config.IniReadValue("GameServer", "SetAdminCommand").Trim().Length == 0) ? World.SetAdminCommand : Config.IniReadValue("GameServer", "SetAdminCommand").Trim());
				World.Pill_Merge_MaxTime = ((Config.IniReadValue("GameServer", "Pill_Merge_MaxTime").Trim().Length == 0) ? World.Pill_Merge_MaxTime : int.Parse(Config.IniReadValue("GameServer", "Pill_Merge_MaxTime").Trim()));
				World.GietQuai_ChenhLech_CapDo_KiemSoat = ((Config.IniReadValue("GameServer", "GietQuai_ChenhLech_CapDo_KiemSoat").Trim().Length == 0) ? World.GietQuai_ChenhLech_CapDo_KiemSoat : int.Parse(Config.IniReadValue("GameServer", "GietQuai_ChenhLech_CapDo_KiemSoat").Trim()));
				World.GioiHan_Bonus_GietQuai_VuotCap = ((Config.IniReadValue("GameServer", "GioiHan_Bonus_GietQuai_VuotCap").Trim().Length == 0) ? World.GioiHan_Bonus_GietQuai_VuotCap : Config.IniReadValue("GameServer", "GioiHan_Bonus_GietQuai_VuotCap").Trim());
				World.GioiHan_Loss_GietQuai_ThapCap = ((Config.IniReadValue("GameServer", "GioiHan_Loss_GietQuai_ThapCap").Trim().Length == 0) ? World.GioiHan_Loss_GietQuai_ThapCap : Config.IniReadValue("GameServer", "GioiHan_Loss_GietQuai_ThapCap").Trim());
				World.Server_TraiNghiem_BatTat = ((Config.IniReadValue("GameServer", "Server_TraiNghiem_BatTat").Trim().Length == 0) ? World.Server_TraiNghiem_BatTat : int.Parse(Config.IniReadValue("GameServer", "Server_TraiNghiem_BatTat").Trim()));
				World.Server_TraiNghiem_QuaTang = ((Config.IniReadValue("GameServer", "Server_TraiNghiem_QuaTang").Trim().Length == 0) ? World.Server_TraiNghiem_QuaTang : Config.IniReadValue("GameServer", "Server_TraiNghiem_QuaTang").Trim());
				World.GiamSat_Gold_ThayDoi = ((Config.IniReadValue("GameServer", "GiamSat_Gold_ThayDoi").Trim().Length == 0) ? World.GiamSat_Gold_ThayDoi : int.Parse(Config.IniReadValue("GameServer", "GiamSat_Gold_ThayDoi").Trim()));
				World.Get_VoCong_Debuff_RoiLoan = ((Config.IniReadValue("GameServer", "Get_VoCong_Debuff_RoiLoan").Trim().Length == 0) ? World.Get_VoCong_Debuff_RoiLoan : Config.IniReadValue("GameServer", "Get_VoCong_Debuff_RoiLoan").Trim());
				World.ThanNu_DiemVuongBao_KhongChe = ((Config.IniReadValue("GameServer", "ThanNu_DiemVuongBao_KhongChe").Trim().Length == 0) ? World.ThanNu_DiemVuongBao_KhongChe : Config.IniReadValue("GameServer", "ThanNu_DiemVuongBao_KhongChe").Trim());
				World.ThanNu_DiemVuongBao_ThoiGian = ((Config.IniReadValue("GameServer", "ThanNu_DiemVuongBao_ThoiGian").Trim().Length == 0) ? World.ThanNu_DiemVuongBao_ThoiGian : int.Parse(Config.IniReadValue("GameServer", "ThanNu_DiemVuongBao_ThoiGian").Trim()));
				World.TanCong_TieuHao_MuiTen = ((Config.IniReadValue("GameServer", "TanCong_TieuHao_MuiTen").Trim().Length == 0) ? World.TanCong_TieuHao_MuiTen : int.Parse(Config.IniReadValue("GameServer", "TanCong_TieuHao_MuiTen").Trim()));
				World.GetMissionFromScript = ((Config.IniReadValue("GameServer", "GetMissionFromScript").Trim().Length == 0) ? World.GetMissionFromScript : int.Parse(Config.IniReadValue("GameServer", "GetMissionFromScript").Trim()));
				World.Set_CongHien_MoiCapDoBangPhai = ((Config.IniReadValue("GameServer", "Set_CongHien_MoiCapDoBangPhai").Trim().Length == 0) ? World.Set_CongHien_MoiCapDoBangPhai : Config.IniReadValue("GameServer", "Set_CongHien_MoiCapDoBangPhai").Trim());
				World.TreoMayOnlineBanThuong_OnOff = ((Config.IniReadValue("GameServer", "TreoMayOnlineBanThuong_OnOff").Trim().Length == 0) ? World.TreoMayOnlineBanThuong_OnOff : int.Parse(Config.IniReadValue("GameServer", "TreoMayOnlineBanThuong_OnOff").Trim()));
				World.TreoMayOnlineBanThuong_ThoiGian = ((Config.IniReadValue("GameServer", "TreoMayOnlineBanThuong_ThoiGian").Trim().Length == 0) ? World.TreoMayOnlineBanThuong_ThoiGian : int.Parse(Config.IniReadValue("GameServer", "TreoMayOnlineBanThuong_ThoiGian").Trim()));
				World.TreoMayOnlineBanThuong_VoHuan = ((Config.IniReadValue("GameServer", "TreoMayOnlineBanThuong_VoHuan").Trim().Length == 0) ? World.TreoMayOnlineBanThuong_VoHuan : int.Parse(Config.IniReadValue("GameServer", "TreoMayOnlineBanThuong_VoHuan").Trim()));
				World.TheLucChien_KieuXepHang = ((Config.IniReadValue("GameServer", "TheLucChien_KieuXepHang").Trim().Length == 0) ? World.TheLucChien_KieuXepHang : int.Parse(Config.IniReadValue("GameServer", "TheLucChien_KieuXepHang").Trim()));
				World.TheLucChien_ThoiGian_MoCua = ((Config.IniReadValue("GameServer", "TheLucChien_ThoiGian_MoCua").Trim().Length == 0) ? World.TheLucChien_ThoiGian_MoCua : Config.IniReadValue("GameServer", "TheLucChien_ThoiGian_MoCua").Trim());
				World.TheLucChien_MoCua_CacNgayTrongTuan = ((Config.IniReadValue("GameServer", "TheLucChien_MoCua_CacNgayTrongTuan").Trim().Length == 0) ? World.TheLucChien_MoCua_CacNgayTrongTuan : Config.IniReadValue("GameServer", "TheLucChien_MoCua_CacNgayTrongTuan").Trim());
				World.TheLucChien_TongThoiGianChienDau = ((Config.IniReadValue("GameServer", "TheLucChien_TongThoiGianChienDau").Trim().Length == 0) ? World.TheLucChien_TongThoiGianChienDau : int.Parse(Config.IniReadValue("GameServer", "TheLucChien_TongThoiGianChienDau").Trim()));
				World.TheLucChien_ThoiGianCho = ((Config.IniReadValue("GameServer", "TheLucChien_ThoiGianCho").Trim().Length == 0) ? World.TheLucChien_ThoiGianCho : int.Parse(Config.IniReadValue("GameServer", "TheLucChien_ThoiGianCho").Trim()));
				World.TheLucChien_ThoiGianDanhBoss = ((Config.IniReadValue("GameServer", "TheLucChien_ThoiGianDanhBoss").Trim().Length == 0) ? World.TheLucChien_ThoiGianDanhBoss : int.Parse(Config.IniReadValue("GameServer", "TheLucChien_ThoiGianDanhBoss").Trim()));
				World.TheLucChien_NPC_DiemSo = ((Config.IniReadValue("GameServer", "TheLucChien_NPC_DiemSo").Trim().Length == 0) ? World.TheLucChien_NPC_DiemSo : int.Parse(Config.IniReadValue("GameServer", "TheLucChien_NPC_DiemSo").Trim()));
				World.TheLucChien_MapMoi = ((Config.IniReadValue("GameServer", "TheLucChien_MapMoi").Trim().Length == 0) ? World.TheLucChien_MapMoi : int.Parse(Config.IniReadValue("GameServer", "TheLucChien_MapMoi").Trim()));
				World.GioiHan_User_ThamGiaTLC_LoaiHinh = ((Config.IniReadValue("GameServer", "GioiHan_User_ThamGiaTLC_LoaiHinh").Trim().Length == 0) ? World.GioiHan_User_ThamGiaTLC_LoaiHinh : int.Parse(Config.IniReadValue("GameServer", "GioiHan_User_ThamGiaTLC_LoaiHinh").Trim()));
				World.GioiHan_User_ThamGiaTLC = ((Config.IniReadValue("GameServer", "GioiHan_User_ThamGiaTLC").Trim().Length == 0) ? World.GioiHan_User_ThamGiaTLC : int.Parse(Config.IniReadValue("GameServer", "GioiHan_User_ThamGiaTLC").Trim()));
				World.GioiHan_ThoiGian_ThamGiaTLC = ((Config.IniReadValue("GameServer", "GioiHan_ThoiGian_ThamGiaTLC").Trim().Length == 0) ? World.GioiHan_ThoiGian_ThamGiaTLC : int.Parse(Config.IniReadValue("GameServer", "GioiHan_ThoiGian_ThamGiaTLC").Trim()));
				World.TheLucChien_Boss_ID = ((Config.IniReadValue("GameServer", "TheLucChien_Boss_ID").Trim().Length == 0) ? World.TheLucChien_Boss_ID : int.Parse(Config.IniReadValue("GameServer", "TheLucChien_Boss_ID").Trim()));
				World.TLC_KickAFK_ThoiGian_Second = ((Config.IniReadValue("GameServer", "TLC_KickAFK_ThoiGian_Second").Trim().Length == 0) ? World.TLC_KickAFK_ThoiGian_Second : int.Parse(Config.IniReadValue("GameServer", "TLC_KickAFK_ThoiGian_Second").Trim()));
				World.TLC_KickAFK_ChoPhepVaoLai = ((Config.IniReadValue("GameServer", "TLC_KickAFK_ChoPhepVaoLai").Trim().Length == 0) ? World.TLC_KickAFK_ChoPhepVaoLai : int.Parse(Config.IniReadValue("GameServer", "TLC_KickAFK_ChoPhepVaoLai").Trim()));
				World.TLC_Buff_HoTro = ((Config.IniReadValue("GameServer", "TLC_Buff_HoTro").Trim().Length == 0) ? World.TLC_Buff_HoTro : int.Parse(Config.IniReadValue("GameServer", "TLC_Buff_HoTro").Trim()));
				World.TLC_Buff_HoTro_ATK = ((Config.IniReadValue("GameServer", "TLC_Buff_HoTro_ATK").Trim().Length == 0) ? World.TLC_Buff_HoTro_ATK : int.Parse(Config.IniReadValue("GameServer", "TLC_Buff_HoTro_ATK").Trim()));
				World.TLC_Buff_HoTro_DEF = ((Config.IniReadValue("GameServer", "TLC_Buff_HoTro_DEF").Trim().Length == 0) ? World.TLC_Buff_HoTro_DEF : int.Parse(Config.IniReadValue("GameServer", "TLC_Buff_HoTro_DEF").Trim()));
				World.TLC_Buff_HoTro_HP = ((Config.IniReadValue("GameServer", "TLC_Buff_HoTro_HP").Trim().Length == 0) ? World.TLC_Buff_HoTro_HP : int.Parse(Config.IniReadValue("GameServer", "TLC_Buff_HoTro_HP").Trim()));
				World.TLC_GioiHanDiemSo_TheoDeadKill = ((Config.IniReadValue("GameServer", "TLC_GioiHanDiemSo_TheoDeadKill").Trim().Length == 0) ? World.TLC_GioiHanDiemSo_TheoDeadKill : int.Parse(Config.IniReadValue("GameServer", "TLC_GioiHanDiemSo_TheoDeadKill").Trim()));
				World.TLC_TuVong_TroVeKhuAnToan = ((Config.IniReadValue("GameServer", "TLC_TuVong_TroVeKhuAnToan").Trim().Length == 0) ? World.TLC_TuVong_TroVeKhuAnToan : int.Parse(Config.IniReadValue("GameServer", "TLC_TuVong_TroVeKhuAnToan").Trim()));
				World.Bonus_SucManh_VoHuan1 = ((Config.IniReadValue("GameServer", "Bonus_SucManh_VoHuan1").Trim().Length == 0) ? World.Bonus_SucManh_VoHuan1 : Config.IniReadValue("GameServer", "Bonus_SucManh_VoHuan1").Trim());
				World.Bonus_SucManh_VoHuan2 = ((Config.IniReadValue("GameServer", "Bonus_SucManh_VoHuan2").Trim().Length == 0) ? World.Bonus_SucManh_VoHuan2 : Config.IniReadValue("GameServer", "Bonus_SucManh_VoHuan2").Trim());
				World.Bonus_SucManh_VoHuan3 = ((Config.IniReadValue("GameServer", "Bonus_SucManh_VoHuan3").Trim().Length == 0) ? World.Bonus_SucManh_VoHuan3 : Config.IniReadValue("GameServer", "Bonus_SucManh_VoHuan3").Trim());
				World.Bonus_SucManh_VoHuan4 = ((Config.IniReadValue("GameServer", "Bonus_SucManh_VoHuan4").Trim().Length == 0) ? World.Bonus_SucManh_VoHuan4 : Config.IniReadValue("GameServer", "Bonus_SucManh_VoHuan4").Trim());
				World.Bonus_SucManh_VoHuan5 = ((Config.IniReadValue("GameServer", "Bonus_SucManh_VoHuan5").Trim().Length == 0) ? World.Bonus_SucManh_VoHuan5 : Config.IniReadValue("GameServer", "Bonus_SucManh_VoHuan5").Trim());
				World.Bonus_SucManh_VoHuan6 = ((Config.IniReadValue("GameServer", "Bonus_SucManh_VoHuan6").Trim().Length == 0) ? World.Bonus_SucManh_VoHuan6 : Config.IniReadValue("GameServer", "Bonus_SucManh_VoHuan6").Trim());
				World.Bonus_SucManh_VoHuan7 = ((Config.IniReadValue("GameServer", "Bonus_SucManh_VoHuan7").Trim().Length == 0) ? World.Bonus_SucManh_VoHuan7 : Config.IniReadValue("GameServer", "Bonus_SucManh_VoHuan7").Trim());
				World.Bonus_SucManh_VoHuan8 = ((Config.IniReadValue("GameServer", "Bonus_SucManh_VoHuan8").Trim().Length == 0) ? World.Bonus_SucManh_VoHuan8 : Config.IniReadValue("GameServer", "Bonus_SucManh_VoHuan8").Trim());
				World.Bonus_SucManh_VoHuan9 = ((Config.IniReadValue("GameServer", "Bonus_SucManh_VoHuan9").Trim().Length == 0) ? World.Bonus_SucManh_VoHuan9 : Config.IniReadValue("GameServer", "Bonus_SucManh_VoHuan9").Trim());
				World.BanDo_GioiHan_DiChuyenToDoi = ((Config.IniReadValue("GameServer", "BanDo_GioiHan_DiChuyenToDoi").Trim().Length == 0) ? World.BanDo_GioiHan_DiChuyenToDoi : Config.IniReadValue("GameServer", "BanDo_GioiHan_DiChuyenToDoi").Trim());
				World.BanDo_YeuCau_VatPhamPill = ((Config.IniReadValue("GameServer", "BanDo_YeuCau_VatPhamPill").Trim().Length == 0) ? World.BanDo_YeuCau_VatPhamPill : Config.IniReadValue("GameServer", "BanDo_YeuCau_VatPhamPill").Trim());
				World.KiemSoat_SoLuong_DropBoss = ((Config.IniReadValue("GameServer", "KiemSoat_SoLuong_DropBoss").Trim().Length == 0) ? World.KiemSoat_SoLuong_DropBoss : Config.IniReadValue("GameServer", "KiemSoat_SoLuong_DropBoss").Trim());
				World.ServerName_SourceCode = ((Config.IniReadValue("GameServer", "ServerName_SourceCode").Trim().Length == 0) ? World.ServerName_SourceCode : Config.IniReadValue("GameServer", "ServerName_SourceCode").Trim());
				World.BatTat_RoiVatPham_Event = ((Config.IniReadValue("GameServer", "BatTat_RoiVatPham_Event").Trim().Length == 0) ? World.BatTat_RoiVatPham_Event : int.Parse(Config.IniReadValue("GameServer", "BatTat_RoiVatPham_Event").Trim()));
				World.Rate_RoiVatPham_Event = ((Config.IniReadValue("GameServer", "Rate_RoiVatPham_Event").Trim().Length == 0) ? World.Rate_RoiVatPham_Event : int.Parse(Config.IniReadValue("GameServer", "Rate_RoiVatPham_Event").Trim()));
				World.RoiVatPham_EventID = ((Config.IniReadValue("GameServer", "RoiVatPham_EventID").Trim().Length == 0) ? World.RoiVatPham_EventID : int.Parse(Config.IniReadValue("GameServer", "RoiVatPham_EventID").Trim()));
				World.ThamSo_Level_Quai = ((Config.IniReadValue("GameServer", "RoiVatPham_EventID").Trim().Length == 0) ? ((double)World.RoiVatPham_EventID) : double.Parse(Config.IniReadValue("GameServer", "RoiVatPham_EventID").Trim()));
				World.GioiHanChenhLechLevel_RoiEvent = ((Config.IniReadValue("GameServer", "GioiHanChenhLechLevel_RoiEvent").Trim().Length == 0) ? World.GioiHanChenhLechLevel_RoiEvent : int.Parse(Config.IniReadValue("GameServer", "GioiHanChenhLechLevel_RoiEvent").Trim()));
				World.GioiHanLevelQuai_RoiEvent = ((Config.IniReadValue("GameServer", "GioiHanLevelQuai_RoiEvent").Trim().Length == 0) ? World.GioiHanLevelQuai_RoiEvent : Config.IniReadValue("GameServer", "GioiHanLevelQuai_RoiEvent").Trim());
				World.BatTat_HeThong_SuDo = ((Config.IniReadValue("GameServer", "BatTat_HeThong_SuDo").Trim().Length == 0) ? World.BatTat_HeThong_SuDo : int.Parse(Config.IniReadValue("GameServer", "BatTat_HeThong_SuDo").Trim()));
				World.ThietLap_KinhNghiemSuDo = ((Config.IniReadValue("GameServer", "ThietLap_KinhNghiemSuDo").Trim().Length == 0) ? World.ThietLap_KinhNghiemSuDo : Config.IniReadValue("GameServer", "ThietLap_KinhNghiemSuDo").Trim());
				World.SuDo_Bac5_Bonus = ((Config.IniReadValue("GameServer", "SuDo_Bac5_Bonus").Trim().Length == 0) ? World.SuDo_Bac5_Bonus : Config.IniReadValue("GameServer", "SuDo_Bac5_Bonus").Trim());
				World.SuDo_Bac4_Bonus = ((Config.IniReadValue("GameServer", "SuDo_Bac4_Bonus").Trim().Length == 0) ? World.SuDo_Bac4_Bonus : Config.IniReadValue("GameServer", "SuDo_Bac4_Bonus").Trim());
				World.SuDo_Bac3_Bonus = ((Config.IniReadValue("GameServer", "SuDo_Bac3_Bonus").Trim().Length == 0) ? World.SuDo_Bac3_Bonus : Config.IniReadValue("GameServer", "SuDo_Bac3_Bonus").Trim());
				World.SuDo_Bac2_Bonus = ((Config.IniReadValue("GameServer", "SuDo_Bac2_Bonus").Trim().Length == 0) ? World.SuDo_Bac2_Bonus : Config.IniReadValue("GameServer", "SuDo_Bac2_Bonus").Trim());
				World.SuDo_Bac1_Bonus = ((Config.IniReadValue("GameServer", "SuDo_Bac1_Bonus").Trim().Length == 0) ? World.SuDo_Bac1_Bonus : Config.IniReadValue("GameServer", "SuDo_Bac1_Bonus").Trim());
				World.SuDo_CungTheLuc = ((Config.IniReadValue("GameServer", "SuDo_CungTheLuc").Trim().Length == 0) ? World.SuDo_CungTheLuc : int.Parse(Config.IniReadValue("GameServer", "SuDo_CungTheLuc").Trim()));
				World.SuDo_ChenhLechLevel = ((Config.IniReadValue("GameServer", "SuDo_ChenhLechLevel").Trim().Length == 0) ? World.SuDo_ChenhLechLevel : int.Parse(Config.IniReadValue("GameServer", "SuDo_ChenhLechLevel").Trim()));
				World.SuDo_Cung_LopNhanVat = ((Config.IniReadValue("GameServer", "SuDo_Cung_LopNhanVat").Trim().Length == 0) ? World.SuDo_Cung_LopNhanVat : int.Parse(Config.IniReadValue("GameServer", "SuDo_Cung_LopNhanVat").Trim()));
				World.BatTat_KenhPK = ((Config.IniReadValue("GameServer", "BatTat_KenhPK").Trim().Length == 0) ? World.BatTat_KenhPK : int.Parse(Config.IniReadValue("GameServer", "BatTat_KenhPK").Trim()));
				World.LogSellAndBuy = ((Config.IniReadValue("GameServer", "LogSellAndBuy").Trim().Length == 0) ? World.LogSellAndBuy : int.Parse(Config.IniReadValue("GameServer", "LogSellAndBuy").Trim()));
				World.Kick_Ninja_VatLyCongKichError = ((Config.IniReadValue("GameServer", "Kick_Ninja_VatLyCongKichError").Trim().Length == 0) ? World.Kick_Ninja_VatLyCongKichError : int.Parse(Config.IniReadValue("GameServer", "Kick_Ninja_VatLyCongKichError").Trim()));
				World.ExpPartyBonus = ((Config.IniReadValue("GameServer", "ExpPartyBonus").Trim().Length == 0) ? World.ExpPartyBonus : double.Parse(Config.IniReadValue("GameServer", "ExpPartyBonus").Trim()));
				World.GoldPartyBonus = ((Config.IniReadValue("GameServer", "GoldPartyBonus").Trim().Length == 0) ? World.GoldPartyBonus : double.Parse(Config.IniReadValue("GameServer", "GoldPartyBonus").Trim()));
				World.DropPartyBonus = ((Config.IniReadValue("GameServer", "DropPartyBonus").Trim().Length == 0) ? World.DropPartyBonus : double.Parse(Config.IniReadValue("GameServer", "DropPartyBonus").Trim()));
				World.Range_Quai_TruyDuoi = ((Config.IniReadValue("GameServer", "Range_Quai_TruyDuoi").Trim().Length == 0) ? World.Range_Quai_TruyDuoi : int.Parse(Config.IniReadValue("GameServer", "Range_Quai_TruyDuoi").Trim()));
				World.Range_Quai_ChuDongTanCong = ((Config.IniReadValue("GameServer", "Range_Quai_ChuDongTanCong").Trim().Length == 0) ? World.Range_Quai_ChuDongTanCong : int.Parse(Config.IniReadValue("GameServer", "Range_Quai_ChuDongTanCong").Trim()));
				World.NPC_Action_New = ((Config.IniReadValue("GameServer", "NPC_Action_New").Trim().Length == 0) ? World.NPC_Action_New : int.Parse(Config.IniReadValue("GameServer", "NPC_Action_New").Trim()));
				World.BatTat_Doi_Gold_Cash = ((Config.IniReadValue("GameServer", "BatTat_Doi_Gold_Cash").Trim().Length == 0) ? World.BatTat_Doi_Gold_Cash : int.Parse(Config.IniReadValue("GameServer", "BatTat_Doi_Gold_Cash").Trim()));
				World.SoLuongGold_DoiLay_1Cash = ((Config.IniReadValue("GameServer", "SoLuongGold_DoiLay_1Cash").Trim().Length == 0) ? World.SoLuongGold_DoiLay_1Cash : long.Parse(Config.IniReadValue("GameServer", "SoLuongGold_DoiLay_1Cash").Trim()));
				World.Lenh_Doi_GoldLayCash = ((Config.IniReadValue("GameServer", "Lenh_Doi_GoldLayCash").Trim().Length == 0) ? World.Lenh_Doi_GoldLayCash : Config.IniReadValue("GameServer", "Lenh_Doi_GoldLayCash").Trim());
				World.GioiHan1LanDoiCash = ((Config.IniReadValue("GameServer", "GioiHan1LanDoiCash").Trim().Length == 0) ? World.GioiHan1LanDoiCash : long.Parse(Config.IniReadValue("GameServer", "GioiHan1LanDoiCash").Trim()));
				World.BatTat_Doi_GoldSangKNB = ((Config.IniReadValue("GameServer", "BatTat_Doi_GoldSangKNB").Trim().Length == 0) ? World.BatTat_Doi_GoldSangKNB : int.Parse(Config.IniReadValue("GameServer", "BatTat_Doi_GoldSangKNB").Trim()));
				World.SoLuongGold_DoiLay_1KNB = ((Config.IniReadValue("GameServer", "SoLuongGold_DoiLay_1KNB").Trim().Length == 0) ? World.SoLuongGold_DoiLay_1KNB : long.Parse(Config.IniReadValue("GameServer", "SoLuongGold_DoiLay_1KNB").Trim()));
				World.GioiHan_KNB_1LanDoi = ((Config.IniReadValue("GameServer", "GioiHan_KNB_1LanDoi").Trim().Length == 0) ? World.GioiHan_KNB_1LanDoi : int.Parse(Config.IniReadValue("GameServer", "GioiHan_KNB_1LanDoi").Trim()));
				World.Lenh_Doi_GoldSangKNB = ((Config.IniReadValue("GameServer", "Lenh_Doi_GoldSangKNB").Trim().Length == 0) ? World.Lenh_Doi_GoldSangKNB : Config.IniReadValue("GameServer", "Lenh_Doi_GoldSangKNB").Trim());
				World.Lenh_Mua_ShopKNB = ((Config.IniReadValue("GameServer", "Lenh_Mua_ShopKNB").Trim().Length == 0) ? World.Lenh_Mua_ShopKNB : Config.IniReadValue("GameServer", "Lenh_Mua_ShopKNB").Trim());
				World.KimNguyenBao_ID = ((Config.IniReadValue("GameServer", "KimNguyenBao_ID").Trim().Length == 0) ? World.KimNguyenBao_ID : int.Parse(Config.IniReadValue("GameServer", "KimNguyenBao_ID").Trim()));
				World.DoiGold_SangCash_Khoa = ((Config.IniReadValue("GameServer", "DoiGold_SangCash_Khoa").Trim().Length == 0) ? World.DoiGold_SangCash_Khoa : int.Parse(Config.IniReadValue("GameServer", "DoiGold_SangCash_Khoa").Trim()));
				World.CashDenBu_MoiNgay = ((Config.IniReadValue("GameServer", "CashDenBu_MoiNgay").Trim().Length == 0) ? World.CashDenBu_MoiNgay : int.Parse(Config.IniReadValue("GameServer", "CashDenBu_MoiNgay").Trim()));
				World.BatTat_CuaHangCaNhan = ((Config.IniReadValue("GameServer", "BatTat_CuaHangCaNhan").Trim().Length == 0) ? World.BatTat_CuaHangCaNhan : int.Parse(Config.IniReadValue("GameServer", "BatTat_CuaHangCaNhan").Trim()));
				World.NoKhiPK_HeSo = ((Config.IniReadValue("GameServer", "NoKhiPK_HeSo").Trim().Length == 0) ? World.NoKhiPK_HeSo : double.Parse(Config.IniReadValue("GameServer", "NoKhiPK_HeSo").Trim()));
				World.GioiHan_Phut_NhanExpOffline = ((Config.IniReadValue("GameServer", "GioiHan_Phut_NhanExpOffline").Trim().Length == 0) ? World.GioiHan_Phut_NhanExpOffline : int.Parse(Config.IniReadValue("GameServer", "GioiHan_Phut_NhanExpOffline").Trim()));
				World.IP_Bonus_CheckingType = ((Config.IniReadValue("GameServer", "IP_Bonus_CheckingType").Trim().Length == 0) ? World.IP_Bonus_CheckingType : int.Parse(Config.IniReadValue("GameServer", "IP_Bonus_CheckingType").Trim()));
				World.ItemTayLuyenThanChau1 = ((Config.IniReadValue("GameServer", "ItemTayLuyenThanChau1").Trim().Length == 0) ? World.ItemTayLuyenThanChau1 : int.Parse(Config.IniReadValue("GameServer", "ItemTayLuyenThanChau1").Trim()));
				World.ItemTayLuyenThanChau2 = ((Config.IniReadValue("GameServer", "ItemTayLuyenThanChau2").Trim().Length == 0) ? World.ItemTayLuyenThanChau2 : int.Parse(Config.IniReadValue("GameServer", "ItemTayLuyenThanChau2").Trim()));
				World.ItemTayLuyenThanChau3 = ((Config.IniReadValue("GameServer", "ItemTayLuyenThanChau3").Trim().Length == 0) ? World.ItemTayLuyenThanChau3 : int.Parse(Config.IniReadValue("GameServer", "ItemTayLuyenThanChau3").Trim()));
				World.ItemTayLuyenThanChau4 = ((Config.IniReadValue("GameServer", "ItemTayLuyenThanChau4").Trim().Length == 0) ? World.ItemTayLuyenThanChau4 : int.Parse(Config.IniReadValue("GameServer", "ItemTayLuyenThanChau4").Trim()));
				World.VatPham_ThanhToan_ShopEvent = ((Config.IniReadValue("GameServer", "VatPham_ThanhToan_ShopEvent").Trim().Length == 0) ? World.VatPham_ThanhToan_ShopEvent : int.Parse(Config.IniReadValue("GameServer", "VatPham_ThanhToan_ShopEvent").Trim()));
				World.Lenh_MuaVatPham_ShopEvent = ((Config.IniReadValue("GameServer", "Lenh_MuaVatPham_ShopEvent").Trim().Length == 0) ? World.Lenh_MuaVatPham_ShopEvent : Config.IniReadValue("GameServer", "Lenh_MuaVatPham_ShopEvent").Trim());
				World.GioiHanThoiGian_OpenTrigger = ((Config.IniReadValue("GameServer", "GioiHanThoiGian_OpenTrigger").Trim().Length == 0) ? World.GioiHanThoiGian_OpenTrigger : int.Parse(Config.IniReadValue("GameServer", "GioiHanThoiGian_OpenTrigger").Trim()));
				World.Kick_Member_OpenTrigger_OverTime = ((Config.IniReadValue("GameServer", "Kick_Member_OpenTrigger_OverTime").Trim().Length == 0) ? World.Kick_Member_OpenTrigger_OverTime : int.Parse(Config.IniReadValue("GameServer", "Kick_Member_OpenTrigger_OverTime").Trim()));
				World.Pill_System_New = ((Config.IniReadValue("GameServer", "Pill_System_New").Trim().Length == 0) ? World.Pill_System_New : int.Parse(Config.IniReadValue("GameServer", "Pill_System_New").Trim()));
				World.Pill_KhongTheXoa = ((Config.IniReadValue("GameServer", "Pill_KhongTheXoa").Trim().Length == 0) ? World.Pill_KhongTheXoa : Config.IniReadValue("GameServer", "Pill_KhongTheXoa").Trim());
				World.Drop_New_Type_OnOff = ((Config.IniReadValue("GameServer", "Drop_New_Type_OnOff").Trim().Length == 0) ? World.Drop_New_Type_OnOff : int.Parse(Config.IniReadValue("GameServer", "Drop_New_Type_OnOff").Trim()));
				World.ThoiGian_GioiHan_KinhNghiem = ((Config.IniReadValue("GameServer", "ThoiGian_GioiHan_KinhNghiem").Trim().Length == 0) ? World.ThoiGian_GioiHan_KinhNghiem : Config.IniReadValue("GameServer", "ThoiGian_GioiHan_KinhNghiem").Trim());
				World.GioiHan_KinhNghiem_KeoDai = ((Config.IniReadValue("GameServer", "GioiHan_KinhNghiem_KeoDai").Trim().Length == 0) ? World.GioiHan_KinhNghiem_KeoDai : int.Parse(Config.IniReadValue("GameServer", "GioiHan_KinhNghiem_KeoDai").Trim()));
				World.GioiHan_KinhNghiem_TyLe = ((Config.IniReadValue("GameServer", "GioiHan_KinhNghiem_TyLe").Trim().Length == 0) ? World.GioiHan_KinhNghiem_TyLe : int.Parse(Config.IniReadValue("GameServer", "GioiHan_KinhNghiem_TyLe").Trim()));
				World.GioiHan_KinhNghiem_TuLevel = ((Config.IniReadValue("GameServer", "GioiHan_KinhNghiem_TuLevel").Trim().Length == 0) ? World.GioiHan_KinhNghiem_TuLevel : int.Parse(Config.IniReadValue("GameServer", "GioiHan_KinhNghiem_TuLevel").Trim()));
				World.TLC_System_New = ((Config.IniReadValue("GameServer", "TLC_System_New").Trim().Length == 0) ? World.TLC_System_New : int.Parse(Config.IniReadValue("GameServer", "TLC_System_New").Trim()));
				World.VatPhamTienHoaPet_ID = ((Config.IniReadValue("GameServer", "]").Trim().Length == 0) ? World.VatPhamTienHoaPet_ID : int.Parse(Config.IniReadValue("GameServer", "VatPhamTienHoaPet_ID").Trim()));
				World.LenhTienHoaPet = ((Config.IniReadValue("GameServer", "LenhTienHoaPet").Trim().Length == 0) ? World.LenhTienHoaPet : Config.IniReadValue("GameServer", "LenhTienHoaPet").Trim());
				World.ChatAllServer_OnOff = ((Config.IniReadValue("GameServer", "ChatAllServer_OnOff").Trim().Length == 0) ? World.ChatAllServer_OnOff : int.Parse(Config.IniReadValue("GameServer", "ChatAllServer_OnOff").Trim()));
				World.GioiHanKhiCongDiemSo = ((Config.IniReadValue("GameServer", "GioiHanKhiCongDiemSo").Trim().Length == 0) ? World.GioiHanKhiCongDiemSo : int.Parse(Config.IniReadValue("GameServer", "GioiHanKhiCongDiemSo").Trim()));
				World.Cam_GiaoDich = ((Config.IniReadValue("GameServer", "Cam_GiaoDich").Trim().Length == 0) ? World.Cam_GiaoDich : int.Parse(Config.IniReadValue("GameServer", "Cam_GiaoDich").Trim()));
				World.GioiHanCapTrungSinh = ((Config.IniReadValue("GameServer", "GioiHanCapTrungSinh").Trim().Length == 0) ? World.GioiHanCapTrungSinh : int.Parse(Config.IniReadValue("GameServer", "GioiHanCapTrungSinh").Trim()));
				World.BatTatHieuUngKyDuyen = ((Config.IniReadValue("GameServer", "BatTatHieuUngKyDuyen").Trim().Length == 0) ? World.BatTatHieuUngKyDuyen : int.Parse(Config.IniReadValue("GameServer", "BatTatHieuUngKyDuyen").Trim()));
				World.BatTatChuyenKenh = ((Config.IniReadValue("GameServer", "BatTatChuyenKenh").Trim().Length == 0) ? World.BatTatChuyenKenh : int.Parse(Config.IniReadValue("GameServer", "BatTatChuyenKenh").Trim()));
				World.SendCashCoDoiSoat = ((Config.IniReadValue("GameServer", "SendCashCoDoiSoat").Trim().Length == 0) ? World.SendCashCoDoiSoat : int.Parse(Config.IniReadValue("GameServer", "SendCashCoDoiSoat").Trim()));
				World.SuDungMST_ThoiGianCho = ((Config.IniReadValue("GameServer", "SuDungMST_ThoiGianCho").Trim().Length == 0) ? World.SuDungMST_ThoiGianCho : int.Parse(Config.IniReadValue("GameServer", "SuDungMST_ThoiGianCho").Trim()));
				World.GioiHanCapDo_GietQuai = ((Config.IniReadValue("GameServer", "GioiHanCapDo_GietQuai").Trim().Length == 0) ? World.GioiHanCapDo_GietQuai : int.Parse(Config.IniReadValue("GameServer", "GioiHanCapDo_GietQuai").Trim()));
				World.AnnounceUpgradeLevel = ((Config.IniReadValue("GameServer", "AnnounceUpgradeLevel").Trim().Length == 0) ? World.AnnounceUpgradeLevel : int.Parse(Config.IniReadValue("GameServer", "AnnounceUpgradeLevel").Trim()));
				World.GioiHanThoiGian_SuDungKepSkill = ((Config.IniReadValue("GameServer", "GioiHanThoiGian_SuDungKepSkill").Trim().Length == 0) ? World.GioiHanThoiGian_SuDungKepSkill : int.Parse(Config.IniReadValue("GameServer", "GioiHanThoiGian_SuDungKepSkill").Trim()));
				World.DieuChinh_HieuQua_ULPT = ((Config.IniReadValue("GameServer", "DieuChinh_HieuQua_ULPT").Trim().Length == 0) ? World.DieuChinh_HieuQua_ULPT : double.Parse(Config.IniReadValue("GameServer", "DieuChinh_HieuQua_ULPT").Trim()));
				World.EventHangMa_MapID = ((Config.IniReadValue("GameServer", "EventHangMa_MapID").Trim().Length == 0) ? World.EventHangMa_MapID : int.Parse(Config.IniReadValue("GameServer", "EventHangMa_MapID").Trim()));
				World.EventHangMa_ToaDo_XY = ((Config.IniReadValue("GameServer", "EventHangMa_ToaDo_XY").Trim().Length == 0) ? World.EventHangMa_ToaDo_XY : Config.IniReadValue("GameServer", "EventHangMa_ToaDo_XY").Trim());
				World.LenhThamGiaPBHangMa = ((Config.IniReadValue("GameServer", "LenhThamGiaPBHangMa").Trim().Length == 0) ? World.LenhThamGiaPBHangMa : Config.IniReadValue("GameServer", "LenhThamGiaPBHangMa").Trim());
				World.VatPhamYeuCau_ThamGiaPBHM = ((Config.IniReadValue("GameServer", "VatPhamYeuCau_ThamGiaPBHM").Trim().Length == 0) ? World.VatPhamYeuCau_ThamGiaPBHM : int.Parse(Config.IniReadValue("GameServer", "VatPhamYeuCau_ThamGiaPBHM").Trim()));
				World.SoLuongThanhVienPT_ThamGiaPBHM = ((Config.IniReadValue("GameServer", "SoLuongThanhVienPT_ThamGiaPBHM").Trim().Length == 0) ? World.SoLuongThanhVienPT_ThamGiaPBHM : int.Parse(Config.IniReadValue("GameServer", "SoLuongThanhVienPT_ThamGiaPBHM").Trim()));
				World.SoLuongToiDaThanhVien_ThamGiaPBHM = ((Config.IniReadValue("GameServer", "SoLuongToiDaThanhVien_ThamGiaPBHM").Trim().Length == 0) ? World.SoLuongToiDaThanhVien_ThamGiaPBHM : int.Parse(Config.IniReadValue("GameServer", "SoLuongToiDaThanhVien_ThamGiaPBHM").Trim()));
				World.PhoBanHangMaOnOff = ((Config.IniReadValue("GameServer", "PhoBanHangMaOnOff").Trim().Length == 0) ? World.PhoBanHangMaOnOff : int.Parse(Config.IniReadValue("GameServer", "PhoBanHangMaOnOff").Trim()));
				World.ThanMaDaiChienOnOff = ((Config.IniReadValue("GameServer", "ThanMaDaiChienOnOff").Trim().Length == 0) ? World.ThanMaDaiChienOnOff : int.Parse(Config.IniReadValue("GameServer", "ThanMaDaiChienOnOff").Trim()));
				World.LenhThamGiaThanMaDaiChien = ((Config.IniReadValue("GameServer", "LenhThamGiaThanMaDaiChien").Trim().Length == 0) ? World.LenhThamGiaThanMaDaiChien : Config.IniReadValue("GameServer", "LenhThamGiaThanMaDaiChien").Trim());
				World.ThanMaDaiChien_ThoiGianMoCua = ((Config.IniReadValue("GameServer", "ThanMaDaiChien_ThoiGianMoCua").Trim().Length == 0) ? World.ThanMaDaiChien_ThoiGianMoCua : Config.IniReadValue("GameServer", "ThanMaDaiChien_ThoiGianMoCua").Trim());
				World.ThanMaDaiChien_MoCuaCacNgayTrongTuan = ((Config.IniReadValue("GameServer", "ThanMaDaiChien_MoCuaCacNgayTrongTuan").Trim().Length == 0) ? World.ThanMaDaiChien_MoCuaCacNgayTrongTuan : Config.IniReadValue("GameServer", "ThanMaDaiChien_MoCuaCacNgayTrongTuan").Trim());
				World.TMDC_GioiHanTaiKhoan = ((Config.IniReadValue("GameServer", "TMDC_GioiHanTaiKhoan").Trim().Length == 0) ? World.TMDC_GioiHanTaiKhoan : int.Parse(Config.IniReadValue("GameServer", "TMDC_GioiHanTaiKhoan").Trim()));
				World.TrangPhucNam_Than_PID = ((Config.IniReadValue("GameServer", "TrangPhucNam_Than_PID").Trim().Length == 0) ? World.TrangPhucNam_Than_PID : int.Parse(Config.IniReadValue("GameServer", "TrangPhucNam_Than_PID").Trim()));
				World.TrangPhucNu_Than_PID = ((Config.IniReadValue("GameServer", "TrangPhucNu_Than_PID").Trim().Length == 0) ? World.TrangPhucNu_Than_PID : int.Parse(Config.IniReadValue("GameServer", "TrangPhucNu_Than_PID").Trim()));
				World.TrangPhucNam_Ma_PID = ((Config.IniReadValue("GameServer", "TrangPhucNam_Ma_PID").Trim().Length == 0) ? World.TrangPhucNam_Ma_PID : int.Parse(Config.IniReadValue("GameServer", "TrangPhucNam_Ma_PID").Trim()));
				World.TrangPhucNu_Ma_PID = ((Config.IniReadValue("GameServer", "TrangPhucNu_Ma_PID").Trim().Length == 0) ? World.TrangPhucNu_Ma_PID : int.Parse(Config.IniReadValue("GameServer", "TrangPhucNu_Ma_PID").Trim()));
				World.ThanMaDaiChien_TimeWait = ((Config.IniReadValue("GameServer", "ThanMaDaiChien_TimeWait").Trim().Length == 0) ? World.ThanMaDaiChien_TimeWait : int.Parse(Config.IniReadValue("GameServer", "ThanMaDaiChien_TimeWait").Trim()));
				World.ThanMaDaiChien_TimePlay = ((Config.IniReadValue("GameServer", "ThanMaDaiChien_TimePlay").Trim().Length == 0) ? World.ThanMaDaiChien_TimePlay : int.Parse(Config.IniReadValue("GameServer", "ThanMaDaiChien_TimePlay").Trim()));
				World.ThanMaDaiChien_TimeEnd = ((Config.IniReadValue("GameServer", "ThanMaDaiChien_TimeEnd").Trim().Length == 0) ? World.ThanMaDaiChien_TimeEnd : int.Parse(Config.IniReadValue("GameServer", "ThanMaDaiChien_TimeEnd").Trim()));
				World.TMDC_DiemSo_CoBan = ((Config.IniReadValue("GameServer", "TMDC_DiemSo_CoBan").Trim().Length == 0) ? World.TMDC_DiemSo_CoBan : int.Parse(Config.IniReadValue("GameServer", "TMDC_DiemSo_CoBan").Trim()));
				World.TMDC_DiemSo_ToiDa = ((Config.IniReadValue("GameServer", "TMDC_DiemSo_ToiDa").Trim().Length == 0) ? World.TMDC_DiemSo_ToiDa : int.Parse(Config.IniReadValue("GameServer", "TMDC_DiemSo_ToiDa").Trim()));
				World.TMDC_DiemSo_ToiThieu = ((Config.IniReadValue("GameServer", "TMDC_DiemSo_ToiThieu").Trim().Length == 0) ? World.TMDC_DiemSo_ToiThieu : int.Parse(Config.IniReadValue("GameServer", "TMDC_DiemSo_ToiThieu").Trim()));
				World.TMDC_HeSo_DiemSo = ((Config.IniReadValue("GameServer", "TMDC_HeSo_DiemSo").Trim().Length == 0) ? World.TMDC_HeSo_DiemSo : int.Parse(Config.IniReadValue("GameServer", "TMDC_HeSo_DiemSo").Trim()));
				World.TMDC_QuyDoiSatThuongTru = ((Config.IniReadValue("GameServer", "TMDC_QuyDoiSatThuongTru").Trim().Length == 0) ? World.TMDC_QuyDoiSatThuongTru : int.Parse(Config.IniReadValue("GameServer", "TMDC_QuyDoiSatThuongTru").Trim()));
				World.TyLeQuyDoi_CongHienSangDiemTichLuyGuild = ((Config.IniReadValue("GameServer", "TyLeQuyDoi_CongHienSangDiemTichLuyGuild").Trim().Length == 0) ? World.TyLeQuyDoi_CongHienSangDiemTichLuyGuild : double.Parse(Config.IniReadValue("GameServer", "TyLeQuyDoi_CongHienSangDiemTichLuyGuild").Trim()));
				World.TyLeQuyDoi_CongHienSangTaiNguyenGuild = ((Config.IniReadValue("GameServer", "TyLeQuyDoi_CongHienSangDiemTichLuyGuild").Trim().Length == 0) ? World.TyLeQuyDoi_CongHienSangDiemTichLuyGuild : double.Parse(Config.IniReadValue("GameServer", "TyLeQuyDoi_CongHienSangDiemTichLuyGuild").Trim()));
				World.PhongHoThanDienOnOff = ((Config.IniReadValue("GameServer", "PhongHoThanDienOnOff").Trim().Length == 0) ? World.PhongHoThanDienOnOff : int.Parse(Config.IniReadValue("GameServer", "PhongHoThanDienOnOff").Trim()));
				World.PhongHoThanDienProcess = ((Config.IniReadValue("GameServer", "PhongHoThanDienProcess").Trim().Length == 0) ? World.PhongHoThanDienProcess : int.Parse(Config.IniReadValue("GameServer", "PhongHoThanDienProcess").Trim()));
				World.PhongHoThanDien_TimeWait = ((Config.IniReadValue("GameServer", "PhongHoThanDien_TimeWait").Trim().Length == 0) ? World.PhongHoThanDien_TimeWait : int.Parse(Config.IniReadValue("GameServer", "PhongHoThanDien_TimeWait").Trim()));
				World.PhongHoThanDien_TimePerRound = ((Config.IniReadValue("GameServer", "PhongHoThanDien_TimePerRound").Trim().Length == 0) ? World.PhongHoThanDien_TimePerRound : int.Parse(Config.IniReadValue("GameServer", "PhongHoThanDien_TimePerRound").Trim()));
				World.PhongHoThanDien_TimeLastRound = ((Config.IniReadValue("GameServer", "PhongHoThanDien_TimeLastRound").Trim().Length == 0) ? World.PhongHoThanDien_TimeLastRound : int.Parse(Config.IniReadValue("GameServer", "PhongHoThanDien_TimeLastRound").Trim()));
				World.PhongHoThanDien_TimeEnd = ((Config.IniReadValue("GameServer", "PhongHoThanDien_TimeEnd").Trim().Length == 0) ? World.PhongHoThanDien_TimeEnd : int.Parse(Config.IniReadValue("GameServer", "PhongHoThanDien_TimeEnd").Trim()));
				World.ConfigHieuUngSauLung = ((Config.IniReadValue("GameServer", "ConfigHieuUngSauLung").Trim().Length == 0) ? World.ConfigHieuUngSauLung : Config.IniReadValue("GameServer", "ConfigHieuUngSauLung").Trim());
				World.ThanNu_CoDocGiaiTru_BuffID = ((Config.IniReadValue("GameServer", "ThanNu_CoDocGiaiTru_BuffID").Trim().Length == 0) ? World.ThanNu_CoDocGiaiTru_BuffID : Config.IniReadValue("GameServer", "ThanNu_CoDocGiaiTru_BuffID").Trim());
				World.ThietLap_DiemThienPhu_MoiCapTrungSinh = ((Config.IniReadValue("GameServer", "ThietLap_DiemThienPhu_MoiCapTrungSinh").Trim().Length == 0) ? World.ThietLap_DiemThienPhu_MoiCapTrungSinh : Config.IniReadValue("GameServer", "ThietLap_DiemThienPhu_MoiCapTrungSinh").Trim());
				World.ThietLap_DiemThienPhu_MoiCapDo = ((Config.IniReadValue("GameServer", "ThietLap_DiemThienPhu_MoiCapDo").Trim().Length == 0) ? World.ThietLap_DiemThienPhu_MoiCapDo : int.Parse(Config.IniReadValue("GameServer", "ThietLap_DiemThienPhu_MoiCapDo").Trim()));
				World.ThietLap_TieuHao_MoiCapThienPhu = ((Config.IniReadValue("GameServer", "ThietLap_TieuHao_MoiCapThienPhu").Trim().Length == 0) ? World.ThietLap_TieuHao_MoiCapThienPhu : Config.IniReadValue("GameServer", "ThietLap_TieuHao_MoiCapThienPhu").Trim());
				World.ThienPhu_TangCongLuc_MoiCap = ((Config.IniReadValue("GameServer", "ThienPhu_TangCongLuc_MoiCap").Trim().Length == 0) ? World.ThienPhu_TangCongLuc_MoiCap : int.Parse(Config.IniReadValue("GameServer", "ThienPhu_TangCongLuc_MoiCap").Trim()));
				World.ThienPhu_TangPhongThu_MoiCap = ((Config.IniReadValue("GameServer", "ThienPhu_TangPhongThu_MoiCap").Trim().Length == 0) ? World.ThienPhu_TangPhongThu_MoiCap : int.Parse(Config.IniReadValue("GameServer", "ThienPhu_TangPhongThu_MoiCap").Trim()));
				World.ThienPhu_TangCLVC_MoiCap = ((Config.IniReadValue("GameServer", "ThienPhu_TangCLVC_MoiCap").Trim().Length == 0) ? World.ThienPhu_TangCLVC_MoiCap : int.Parse(Config.IniReadValue("GameServer", "ThienPhu_TangCLVC_MoiCap").Trim()));
				World.ThienPhu_TangULPT_MoiCap = ((Config.IniReadValue("GameServer", "ThienPhu_TangULPT_MoiCap").Trim().Length == 0) ? World.ThienPhu_TangULPT_MoiCap : int.Parse(Config.IniReadValue("GameServer", "ThienPhu_TangULPT_MoiCap").Trim()));
				World.ThienPhu_TangSinhMenh_MoiCap = ((Config.IniReadValue("GameServer", "ThienPhu_TangSinhMenh_MoiCap").Trim().Length == 0) ? World.ThienPhu_TangSinhMenh_MoiCap : int.Parse(Config.IniReadValue("GameServer", "ThienPhu_TangSinhMenh_MoiCap").Trim()));
				World.ThienPhu_TangNoiCong_MoiCap = ((Config.IniReadValue("GameServer", "ThienPhu_TangNoiCong_MoiCap").Trim().Length == 0) ? World.ThienPhu_TangNoiCong_MoiCap : int.Parse(Config.IniReadValue("GameServer", "ThienPhu_TangNoiCong_MoiCap").Trim()));
				World.ThienPhu_TangNeTranh_MoiCap = ((Config.IniReadValue("GameServer", "ThienPhu_TangNeTranh_MoiCap").Trim().Length == 0) ? World.ThienPhu_TangNeTranh_MoiCap : int.Parse(Config.IniReadValue("GameServer", "ThienPhu_TangNeTranh_MoiCap").Trim()));
				World.ThienPhu_TangChinhXac_MoiCap = ((Config.IniReadValue("GameServer", "ThienPhu_TangChinhXac_MoiCap").Trim().Length == 0) ? World.ThienPhu_TangChinhXac_MoiCap : int.Parse(Config.IniReadValue("GameServer", "ThienPhu_TangChinhXac_MoiCap").Trim()));
				World.Set_Exp_New = ((Config.IniReadValue("GameServer", "Set_Exp_New").Trim().Length == 0) ? World.Set_Exp_New : int.Parse(Config.IniReadValue("GameServer", "Set_Exp_New").Trim()));
				World.LenhDuocDung_KhiGiaoDich = ((Config.IniReadValue("GameServer", "LenhDuocDung_KhiGiaoDich").Trim().Length == 0) ? World.LenhDuocDung_KhiGiaoDich : Config.IniReadValue("GameServer", "LenhDuocDung_KhiGiaoDich").Trim());
				World.TreoShopBanHang_GoldCash = ((Config.IniReadValue("GameServer", "TreoShopBanHang_GoldCash").Trim().Length == 0) ? World.TreoShopBanHang_GoldCash : int.Parse(Config.IniReadValue("GameServer", "TreoShopBanHang_GoldCash").Trim()));
				World.KhongCho_KyGui_VatPhamSoLuong = ((Config.IniReadValue("GameServer", "KhongCho_KyGui_VatPhamSoLuong").Trim().Length == 0) ? World.KhongCho_KyGui_VatPhamSoLuong : int.Parse(Config.IniReadValue("GameServer", "KhongCho_KyGui_VatPhamSoLuong").Trim()));
				World.KhongCho_KyGui_VatPhamKhoa = ((Config.IniReadValue("GameServer", "KhongCho_KyGui_VatPhamKhoa").Trim().Length == 0) ? World.KhongCho_KyGui_VatPhamKhoa : int.Parse(Config.IniReadValue("GameServer", "KhongCho_KyGui_VatPhamKhoa").Trim()));
				World.UseSystem_BossDropNew = ((Config.IniReadValue("GameServer", "UseSystem_BossDropNew").Trim().Length == 0) ? World.UseSystem_BossDropNew : int.Parse(Config.IniReadValue("GameServer", "UseSystem_BossDropNew").Trim()));
				World.CaiDat_NgayX2_DinhKy = ((Config.IniReadValue("GameServer", "CaiDat_NgayX2_DinhKy").Trim().Length == 0) ? World.CaiDat_NgayX2_DinhKy : Config.IniReadValue("GameServer", "CaiDat_NgayX2_DinhKy").Trim());
				World.VatPham_X2_DinhKy = ((Config.IniReadValue("GameServer", "VatPham_X2_DinhKy").Trim().Length == 0) ? World.VatPham_X2_DinhKy : int.Parse(Config.IniReadValue("GameServer", "VatPham_X2_DinhKy").Trim()));
				World.BatTat_TrieuHoi_Boss = ((Config.IniReadValue("GameServer", "BatTat_TrieuHoi_Boss").Trim().Length == 0) ? World.BatTat_TrieuHoi_Boss : int.Parse(Config.IniReadValue("GameServer", "BatTat_TrieuHoi_Boss").Trim()));
				World.QuyenSu_TroiChan_ThoiGian = ((Config.IniReadValue("GameServer", "QuyenSu_TroiChan_ThoiGian").Trim().Length == 0) ? World.QuyenSu_TroiChan_ThoiGian : int.Parse(Config.IniReadValue("GameServer", "QuyenSu_TroiChan_ThoiGian").Trim()));
				World.QuyenSu_TroiChan_Cooldown = ((Config.IniReadValue("GameServer", "QuyenSu_TroiChan_Cooldown").Trim().Length == 0) ? World.QuyenSu_TroiChan_Cooldown : int.Parse(Config.IniReadValue("GameServer", "QuyenSu_TroiChan_Cooldown").Trim()));
				World.PKTuVong_VeThanh_BatTat = ((Config.IniReadValue("GameServer", "PKTuVong_VeThanh_BatTat").Trim().Length == 0) ? World.PKTuVong_VeThanh_BatTat : int.Parse(Config.IniReadValue("GameServer", "PKTuVong_VeThanh_BatTat").Trim()));
				World.Lenh_XoaIP_ChoMember = ((Config.IniReadValue("GameServer", "Lenh_XoaIP_ChoMember").Trim().Length == 0) ? World.Lenh_XoaIP_ChoMember : Config.IniReadValue("GameServer", "Lenh_XoaIP_ChoMember").Trim());
				World.Range_Party_NhanDuocExp = ((Config.IniReadValue("GameServer", "Range_Party_NhanDuocExp").Trim().Length == 0) ? World.Range_Party_NhanDuocExp : int.Parse(Config.IniReadValue("GameServer", "Range_Party_NhanDuocExp").Trim()));
				World.Range_DaiPhu_BuffParty = ((Config.IniReadValue("GameServer", "Range_DaiPhu_BuffParty").Trim().Length == 0) ? World.Range_DaiPhu_BuffParty : int.Parse(Config.IniReadValue("GameServer", "Range_DaiPhu_BuffParty").Trim()));
				World.ThamSo_TyLeChinhXac_TheoLevel = ((Config.IniReadValue("GameServer", "ThamSo_TyLeChinhXac_TheoLevel").Trim().Length == 0) ? World.ThamSo_TyLeChinhXac_TheoLevel : double.Parse(Config.IniReadValue("GameServer", "ThamSo_TyLeChinhXac_TheoLevel").Trim()));
				World.SuDung_CashKhoa_TrongCashShop = ((Config.IniReadValue("GameServer", "SuDung_CashKhoa_TrongCashShop").Trim().Length == 0) ? World.SuDung_CashKhoa_TrongCashShop : int.Parse(Config.IniReadValue("GameServer", "SuDung_CashKhoa_TrongCashShop").Trim()));
				World.GiamDoBen_TranBiVH_OnOff = ((Config.IniReadValue("GameServer", "GiamDoBen_TranBiVH_OnOff").Trim().Length == 0) ? World.GiamDoBen_TranBiVH_OnOff : int.Parse(Config.IniReadValue("GameServer", "GiamDoBen_TranBiVH_OnOff").Trim()));
				World.TuVong_TroVeHuyenBot_MapID = ((Config.IniReadValue("GameServer", "TuVong_TroVeHuyenBot_MapID").Trim().Length == 0) ? World.TuVong_TroVeHuyenBot_MapID : Config.IniReadValue("GameServer", "TuVong_TroVeHuyenBot_MapID").Trim());
				World.ThoiGian_GioiHan_PhysicalAttack = ((Config.IniReadValue("GameServer", "ThoiGian_GioiHan_PhysicalAttack").Trim().Length == 0) ? World.ThoiGian_GioiHan_PhysicalAttack : int.Parse(Config.IniReadValue("GameServer", "ThoiGian_GioiHan_PhysicalAttack").Trim()));
				World.SuDung_SeriID_TangDan = ((Config.IniReadValue("GameServer", "SuDung_SeriID_TangDan").Trim().Length == 0) ? World.SuDung_SeriID_TangDan : int.Parse(Config.IniReadValue("GameServer", "SuDung_SeriID_TangDan").Trim()));
				World.GioiHan_Level_DangNhapVaoKenh = ((Config.IniReadValue("GameServer", "GioiHan_Level_DangNhapVaoKenh").Trim().Length == 0) ? World.GioiHan_Level_DangNhapVaoKenh : int.Parse(Config.IniReadValue("GameServer", "GioiHan_Level_DangNhapVaoKenh").Trim()));
				World.GioiHan_CapTrungSinh_DangNhapVaoKenh = ((Config.IniReadValue("GameServer", "GioiHan_CapTrungSinh_DangNhapVaoKenh").Trim().Length == 0) ? World.GioiHan_CapTrungSinh_DangNhapVaoKenh : Config.IniReadValue("GameServer", "GioiHan_CapTrungSinh_DangNhapVaoKenh").Trim());
				World.SuDung_HeThong_ProcedureMoi = ((Config.IniReadValue("GameServer", "SuDung_HeThong_ProcedureMoi").Trim().Length == 0) ? World.SuDung_HeThong_ProcedureMoi : int.Parse(Config.IniReadValue("GameServer", "SuDung_HeThong_ProcedureMoi").Trim()));
				World.Show_Icon_VipMember = ((Config.IniReadValue("GameServer", "Show_Icon_VipMember").Trim().Length == 0) ? World.Show_Icon_VipMember : int.Parse(Config.IniReadValue("GameServer", "Show_Icon_VipMember").Trim()));
				World.NguyenLieu_NangCapDoChan_130 = ((Config.IniReadValue("GameServer", "NguyenLieu_NangCapDoChan_130").Trim().Length == 0) ? World.NguyenLieu_NangCapDoChan_130 : int.Parse(Config.IniReadValue("GameServer", "NguyenLieu_NangCapDoChan_130").Trim()));
				World.NguyenLieu_NangCapDoChan_140 = ((Config.IniReadValue("GameServer", "NguyenLieu_NangCapDoChan_140").Trim().Length == 0) ? World.NguyenLieu_NangCapDoChan_140 : int.Parse(Config.IniReadValue("GameServer", "NguyenLieu_NangCapDoChan_140").Trim()));
				World.NguyenLieu_NangCapDoChan_150 = ((Config.IniReadValue("GameServer", "NguyenLieu_NangCapDoChan_150").Trim().Length == 0) ? World.NguyenLieu_NangCapDoChan_150 : int.Parse(Config.IniReadValue("GameServer", "NguyenLieu_NangCapDoChan_150").Trim()));
                World.NguyenLieu_NangCapDoChan_160 = ((Config.IniReadValue("GameServer", "NguyenLieu_NangCapDoChan_160").Trim().Length == 0) ? World.NguyenLieu_NangCapDoChan_160 : int.Parse(Config.IniReadValue("GameServer", "NguyenLieu_NangCapDoChan_160").Trim()));

                World.TyLe_NangCapDoChan = ((Config.IniReadValue("GameServer", "TyLe_NangCapDoChan").Trim().Length == 0) ? World.TyLe_NangCapDoChan : Config.IniReadValue("GameServer", "TyLe_NangCapDoChan").Trim());
				World.ChoPhep_NangCapDoChan_VoHuan = ((Config.IniReadValue("GameServer", "ChoPhep_NangCapDoChan_VoHuan").Trim().Length == 0) ? World.ChoPhep_NangCapDoChan_VoHuan : int.Parse(Config.IniReadValue("GameServer", "ChoPhep_NangCapDoChan_VoHuan").Trim()));
				World.VatPham_DoiCharID = ((Config.IniReadValue("GameServer", "VatPham_DoiCharID").Trim().Length == 0) ? World.VatPham_DoiCharID : int.Parse(Config.IniReadValue("GameServer", "VatPham_DoiCharID").Trim()));
				World.ChoPhep_DoiVatPham_KhiDoiChar = ((Config.IniReadValue("GameServer", "ChoPhep_DoiVatPham_KhiDoiChar").Trim().Length == 0) ? World.ChoPhep_DoiVatPham_KhiDoiChar : int.Parse(Config.IniReadValue("GameServer", "ChoPhep_DoiVatPham_KhiDoiChar").Trim()));
				World.Time_SuDung_VanCong = ((Config.IniReadValue("GameServer", "Time_SuDung_VanCong").Trim().Length == 0) ? World.Time_SuDung_VanCong : int.Parse(Config.IniReadValue("GameServer", "Time_SuDung_VanCong").Trim()));
				World.ShopTuXa_NPC_ID = ((Config.IniReadValue("GameServer", "ShopTuXa_NPC_ID").Trim().Length == 0) ? World.ShopTuXa_NPC_ID : int.Parse(Config.IniReadValue("GameServer", "ShopTuXa_NPC_ID").Trim()));
				World.ShopTuXa_YeuCau_VipLevel = ((Config.IniReadValue("GameServer", "ShopTuXa_YeuCau_VipLevel").Trim().Length == 0) ? World.ShopTuXa_YeuCau_VipLevel : int.Parse(Config.IniReadValue("GameServer", "ShopTuXa_YeuCau_VipLevel").Trim()));
				World.CheckIn_VIP_ItemId = ((Config.IniReadValue("GameServer", "CheckIn_VIP_ItemId").Trim().Length == 0) ? World.CheckIn_VIP_ItemId : int.Parse(Config.IniReadValue("GameServer", "CheckIn_VIP_ItemId").Trim()));
				World.WorldBoss_BossID = ((Config.IniReadValue("GameServer", "WorldBoss_BossID").Trim().Length == 0) ? World.WorldBoss_BossID : int.Parse(Config.IniReadValue("GameServer", "WorldBoss_BossID").Trim()));
				World.WorldBoss_MapID = ((Config.IniReadValue("GameServer", "WorldBoss_MapID").Trim().Length == 0) ? World.WorldBoss_MapID : int.Parse(Config.IniReadValue("GameServer", "WorldBoss_MapID").Trim()));
				World.WorldBoss_TimeWait = ((Config.IniReadValue("GameServer", "WorldBoss_TimeWait").Trim().Length == 0) ? World.WorldBoss_TimeWait : int.Parse(Config.IniReadValue("GameServer", "WorldBoss_TimeWait").Trim()));
				World.WorldBoss_TimePlay = ((Config.IniReadValue("GameServer", "WorldBoss_TimePlay").Trim().Length == 0) ? World.WorldBoss_TimePlay : int.Parse(Config.IniReadValue("GameServer", "WorldBoss_TimePlay").Trim()));
				World.WorldBoss_TimeEnd = ((Config.IniReadValue("GameServer", "WorldBoss_TimeEnd").Trim().Length == 0) ? World.WorldBoss_TimeEnd : int.Parse(Config.IniReadValue("GameServer", "WorldBoss_TimeEnd").Trim()));
				World.WorldBoss_PhanThuong_LastHitPID = ((Config.IniReadValue("GameServer", "WorldBoss_PhanThuong_LastHitPID").Trim().Length == 0) ? World.WorldBoss_PhanThuong_LastHitPID : int.Parse(Config.IniReadValue("GameServer", "WorldBoss_PhanThuong_LastHitPID").Trim()));
				World.WorldBoss_TyLe_SatThuongTren1Diem = ((Config.IniReadValue("GameServer", "WorldBoss_TyLe_SatThuongTren1Diem").Trim().Length == 0) ? World.WorldBoss_TyLe_SatThuongTren1Diem : int.Parse(Config.IniReadValue("GameServer", "WorldBoss_TyLe_SatThuongTren1Diem").Trim()));
				World.WorldBoss_ThoiGianMoCua = ((Config.IniReadValue("GameServer", "WorldBoss_ThoiGianMoCua").Trim().Length == 0) ? World.WorldBoss_ThoiGianMoCua : Config.IniReadValue("GameServer", "WorldBoss_ThoiGianMoCua").Trim());
				World.WorldBoss_MoCua_CacNgayTrongTuan = ((Config.IniReadValue("GameServer", "WorldBoss_MoCua_CacNgayTrongTuan").Trim().Length == 0) ? World.WorldBoss_MoCua_CacNgayTrongTuan : Config.IniReadValue("GameServer", "WorldBoss_MoCua_CacNgayTrongTuan").Trim());
				World.CTC_SuDung_HeThong_QuaTangMoi = ((Config.IniReadValue("GameServer", "CTC_SuDung_HeThong_QuaTangMoi").Trim().Length == 0) ? World.CTC_SuDung_HeThong_QuaTangMoi : int.Parse(Config.IniReadValue("GameServer", "CTC_SuDung_HeThong_QuaTangMoi").Trim()));
				World.CTC_PhanThuong_ChiSo_ChoPheThang = ((Config.IniReadValue("GameServer", "CTC_PhanThuong_ChiSo_ChoPheThang").Trim().Length == 0) ? World.CTC_PhanThuong_ChiSo_ChoPheThang : Config.IniReadValue("GameServer", "CTC_PhanThuong_ChiSo_ChoPheThang").Trim());
				World.CTC_PhanThuong_ChiSo_ChoPheThua = ((Config.IniReadValue("GameServer", "CTC_PhanThuong_ChiSo_ChoPheThua").Trim().Length == 0) ? World.CTC_PhanThuong_ChiSo_ChoPheThua : Config.IniReadValue("GameServer", "CTC_PhanThuong_ChiSo_ChoPheThua").Trim());
				World.CTC_PhanThuong_VatPham_ChoPheThang = ((Config.IniReadValue("GameServer", "CTC_PhanThuong_VatPham_ChoPheThang").Trim().Length == 0) ? World.CTC_PhanThuong_VatPham_ChoPheThang : Config.IniReadValue("GameServer", "CTC_PhanThuong_VatPham_ChoPheThang").Trim());
				World.CTC_PhanThuong_VatPham_ChoPheThua = ((Config.IniReadValue("GameServer", "CTC_PhanThuong_VatPham_ChoPheThua").Trim().Length == 0) ? World.CTC_PhanThuong_VatPham_ChoPheThua : Config.IniReadValue("GameServer", "CTC_PhanThuong_VatPham_ChoPheThua").Trim());
				World.HonChien_TimeWait = ((Config.IniReadValue("GameServer", "HonChien_TimeWait").Trim().Length == 0) ? World.HonChien_TimeWait : int.Parse(Config.IniReadValue("GameServer", "HonChien_TimeWait").Trim()));
				World.HonChien_TimePlay = ((Config.IniReadValue("GameServer", "HonChien_TimePlay").Trim().Length == 0) ? World.HonChien_TimePlay : int.Parse(Config.IniReadValue("GameServer", "HonChien_TimePlay").Trim()));
				World.HonChien_TimeEnd = ((Config.IniReadValue("GameServer", "HonChien_TimeEnd").Trim().Length == 0) ? World.HonChien_TimeEnd : int.Parse(Config.IniReadValue("GameServer", "HonChien_TimeEnd").Trim()));
				World.HonChien_ThoiGianMoCua = ((Config.IniReadValue("GameServer", "HonChien_ThoiGianMoCua").Trim().Length == 0) ? World.HonChien_ThoiGianMoCua : Config.IniReadValue("GameServer", "HonChien_ThoiGianMoCua").Trim());
				World.HonChien_MoCua_CacNgayTrongTuan = ((Config.IniReadValue("GameServer", "HonChien_MoCua_CacNgayTrongTuan").Trim().Length == 0) ? World.HonChien_MoCua_CacNgayTrongTuan : Config.IniReadValue("GameServer", "HonChien_MoCua_CacNgayTrongTuan").Trim());
				World.HonChien_PhatQua_TrucTiep = ((Config.IniReadValue("GameServer", "HonChien_PhatQua_TrucTiep").Trim().Length == 0) ? World.HonChien_PhatQua_TrucTiep : int.Parse(Config.IniReadValue("GameServer", "HonChien_PhatQua_TrucTiep").Trim()));
				World.GioiHan_logAccMac = ((Config.IniReadValue("GameServer", "GioiHan_logAccMac").Trim().Length == 0) ? World.GioiHan_logAccMac : int.Parse(Config.IniReadValue("GameServer", "GioiHan_logAccMac").Trim()));
				World.HonChien_GioiHanAccTheoPC = ((Config.IniReadValue("GameServer", "HonChien_GioiHanAccTheoPC").Trim().Length == 0) ? World.HonChien_GioiHanAccTheoPC : int.Parse(Config.IniReadValue("GameServer", "HonChien_GioiHanAccTheoPC").Trim()));
				World.HonChien_BanDoID = ((Config.IniReadValue("GameServer", "HonChien_BanDoID").Trim().Length == 0) ? World.HonChien_BanDoID : int.Parse(Config.IniReadValue("GameServer", "HonChien_BanDoID").Trim()));
				World.CuongHoaTren15_VatPhamID = ((Config.IniReadValue("GameServer", "CuongHoaTren15_VatPhamID").Trim().Length == 0) ? World.CuongHoaTren15_VatPhamID : int.Parse(Config.IniReadValue("GameServer", "CuongHoaTren15_VatPhamID").Trim()));
				World.TheCashThang_ItemID = ((Config.IniReadValue("GameServer", "TheCashThang_ItemID").Trim().Length == 0) ? World.TheCashThang_ItemID : int.Parse(Config.IniReadValue("GameServer", "TheCashThang_ItemID").Trim()));
				World.TheCashThang_SoLuongCashNhanMoiNgay = ((Config.IniReadValue("GameServer", "TheCashThang_SoLuongCashNhanMoiNgay").Trim().Length == 0) ? World.TheCashThang_SoLuongCashNhanMoiNgay : int.Parse(Config.IniReadValue("GameServer", "TheCashThang_SoLuongCashNhanMoiNgay").Trim()));
				World.ThietLap_LuongMauSamSieuThi_DatLai = ((Config.IniReadValue("GameServer", "ThietLap_LuongMauSamSieuThi_DatLai").Trim().Length == 0) ? World.ThietLap_LuongMauSamSieuThi_DatLai : Config.IniReadValue("GameServer", "ThietLap_LuongMauSamSieuThi_DatLai").Trim());
				World.ClearOptions_Pet_ItemId = ((Config.IniReadValue("GameServer", "ClearOptions_Pet_ItemId").Trim().Length == 0) ? World.ClearOptions_Pet_ItemId : int.Parse(Config.IniReadValue("GameServer", "ClearOptions_Pet_ItemId").Trim()));
				World.BanDo_CamSuDung_ThoLinhPhu = ((Config.IniReadValue("GameServer", "BanDo_CamSuDung_ThoLinhPhu").Trim().Length == 0) ? World.BanDo_CamSuDung_ThoLinhPhu : Config.IniReadValue("GameServer", "BanDo_CamSuDung_ThoLinhPhu").Trim());
				World.BanDo_CamSuDung_PhuToDoi = ((Config.IniReadValue("GameServer", "BanDo_CamSuDung_PhuToDoi").Trim().Length == 0) ? World.BanDo_CamSuDung_PhuToDoi : Config.IniReadValue("GameServer", "BanDo_CamSuDung_PhuToDoi").Trim());
				World.BanDo_CamSuDung_PhuBangPhai = ((Config.IniReadValue("GameServer", "BanDo_CamSuDung_PhuBangPhai").Trim().Length == 0) ? World.BanDo_CamSuDung_PhuBangPhai : Config.IniReadValue("GameServer", "BanDo_CamSuDung_PhuBangPhai").Trim());
				World.BanDo_CamSuDung_NhanKetHon = ((Config.IniReadValue("GameServer", "BanDo_CamSuDung_NhanKetHon").Trim().Length == 0) ? World.BanDo_CamSuDung_NhanKetHon : Config.IniReadValue("GameServer", "BanDo_CamSuDung_NhanKetHon").Trim());
				World.BanDo_KhongDuocPhep_DiChuyen = ((Config.IniReadValue("GameServer", "BanDo_KhongDuocPhep_DiChuyen").Trim().Length == 0) ? World.BanDo_KhongDuocPhep_DiChuyen : Config.IniReadValue("GameServer", "BanDo_KhongDuocPhep_DiChuyen").Trim());
				World.GioiHan_LopNhanVat_KhongDuocKhoiTao = ((Config.IniReadValue("GameServer", "GioiHan_LopNhanVat_KhongDuocKhoiTao").Trim().Length == 0) ? World.GioiHan_LopNhanVat_KhongDuocKhoiTao : Config.IniReadValue("GameServer", "GioiHan_LopNhanVat_KhongDuocKhoiTao").Trim());
				World.CamGiaoDichGold = ((Config.IniReadValue("GameServer", "CamGiaoDichGold").Trim().Length == 0) ? World.CamGiaoDichGold : int.Parse(Config.IniReadValue("GameServer", "CamGiaoDichGold").Trim()));
				World.BatTat_HienThiBuffSuDo = ((Config.IniReadValue("GameServer", "BatTat_HienThiBuffSuDo").Trim().Length == 0) ? World.BatTat_HienThiBuffSuDo : int.Parse(Config.IniReadValue("GameServer", "BatTat_HienThiBuffSuDo").Trim()));
				World.Reset_VoHuan_NhanDuoc_MoiNgay = ((Config.IniReadValue("GameServer", "Reset_VoHuan_NhanDuoc_MoiNgay").Trim().Length == 0) ? World.Reset_VoHuan_NhanDuoc_MoiNgay : int.Parse(Config.IniReadValue("GameServer", "Reset_VoHuan_NhanDuoc_MoiNgay").Trim()));
				World.Reset_VoHuan_MatDi_MoiNgay = ((Config.IniReadValue("GameServer", "Reset_VoHuan_MatDi_MoiNgay").Trim().Length == 0) ? World.Reset_VoHuan_MatDi_MoiNgay : int.Parse(Config.IniReadValue("GameServer", "Reset_VoHuan_MatDi_MoiNgay").Trim()));
				World.ThemVao_DiemThanLuc_KhiDungLenhThangChuc = ((Config.IniReadValue("GameServer", "ThemVao_DiemThanLuc_KhiDungLenhThangChuc").Trim().Length == 0) ? World.ThemVao_DiemThanLuc_KhiDungLenhThangChuc : int.Parse(Config.IniReadValue("GameServer", "ThemVao_DiemThanLuc_KhiDungLenhThangChuc").Trim()));
				World.ApDung_SucManhHeavenPet_LenQuai_Moi = ((Config.IniReadValue("GameServer", "ApDung_SucManhHeavenPet_LenQuai_Moi").Trim().Length == 0) ? World.ApDung_SucManhHeavenPet_LenQuai_Moi : int.Parse(Config.IniReadValue("GameServer", "ApDung_SucManhHeavenPet_LenQuai_Moi").Trim()));
				World.HeSo_SucManhHeavenPet_KhiTanCongVatLy = ((Config.IniReadValue("GameServer", "HeSo_SucManhHeavenPet_KhiTanCongVatLy").Trim().Length == 0) ? World.HeSo_SucManhHeavenPet_KhiTanCongVatLy : double.Parse(Config.IniReadValue("GameServer", "HeSo_SucManhHeavenPet_KhiTanCongVatLy").Trim()));
				World.ThuPhi_GiaoDich_TreoShop = ((Config.IniReadValue("GameServer", "ThuPhi_GiaoDich_TreoShop").Trim().Length == 0) ? World.ThuPhi_GiaoDich_TreoShop : int.Parse(Config.IniReadValue("GameServer", "ThuPhi_GiaoDich_TreoShop").Trim()));
				World.ThuNghiem_AutoOffline = ((Config.IniReadValue("GameServer", "ThuNghiem_AutoOffline").Trim().Length == 0) ? World.ThuNghiem_AutoOffline : int.Parse(Config.IniReadValue("GameServer", "ThuNghiem_AutoOffline").Trim()));
				World.SuDung_HeThong_ThuocTinhHieuUngBatLoi = ((Config.IniReadValue("GameServer", "SuDung_HeThong_ThuocTinhHieuUngBatLoi").Trim().Length == 0) ? World.SuDung_HeThong_ThuocTinhHieuUngBatLoi : int.Parse(Config.IniReadValue("GameServer", "SuDung_HeThong_ThuocTinhHieuUngBatLoi").Trim()));
				World.ThietLap_TyLe_HieuQuaThuocTinh_VuKhi = ((Config.IniReadValue("GameServer", "ThietLap_TyLe_HieuQuaThuocTinh_VuKhi").Trim().Length == 0) ? World.ThietLap_TyLe_HieuQuaThuocTinh_VuKhi : Config.IniReadValue("GameServer", "ThietLap_TyLe_HieuQuaThuocTinh_VuKhi").Trim());
				World.ThietLap_TyLe_KhacCheThuocTinh_TrangBi = ((Config.IniReadValue("GameServer", "ThietLap_TyLe_KhacCheThuocTinh_TrangBi").Trim().Length == 0) ? World.ThietLap_TyLe_KhacCheThuocTinh_TrangBi : Config.IniReadValue("GameServer", "ThietLap_TyLe_KhacCheThuocTinh_TrangBi").Trim());
				World.BatTat_OnlineNhanCash = ((Config.IniReadValue("GameServer", "BatTat_OnlineNhanCash").Trim().Length == 0) ? World.BatTat_OnlineNhanCash : int.Parse(Config.IniReadValue("GameServer", "BatTat_OnlineNhanCash").Trim()));
				World.OnlineNhanCash_Khoa = ((Config.IniReadValue("GameServer", "OnlineNhanCash_Khoa").Trim().Length == 0) ? World.OnlineNhanCash_Khoa : int.Parse(Config.IniReadValue("GameServer", "OnlineNhanCash_Khoa").Trim()));
				World.OnlineNhanCash_SoLuong = ((Config.IniReadValue("GameServer", "OnlineNhanCash_SoLuong").Trim().Length == 0) ? World.OnlineNhanCash_SoLuong : int.Parse(Config.IniReadValue("GameServer", "OnlineNhanCash_SoLuong").Trim()));
				World.OnlineNhanCash_ThoiGian = ((Config.IniReadValue("GameServer", "OnlineNhanCash_ThoiGian").Trim().Length == 0) ? World.OnlineNhanCash_ThoiGian : int.Parse(Config.IniReadValue("GameServer", "OnlineNhanCash_ThoiGian").Trim()));
				World.BatTat_HeThongDiemPK = ((Config.IniReadValue("GameServer", "BatTat_HeThongDiemPK").Trim().Length == 0) ? World.BatTat_HeThongDiemPK : int.Parse(Config.IniReadValue("GameServer", "BatTat_HeThongDiemPK").Trim()));
				World.HeThongPk_VoHuan_DiemToiAc = ((Config.IniReadValue("GameServer", "HeThongPk_VoHuan_DiemToiAc").Trim().Length == 0) ? World.HeThongPk_VoHuan_DiemToiAc : int.Parse(Config.IniReadValue("GameServer", "HeThongPk_VoHuan_DiemToiAc").Trim()));
				World.DiemToiAc_GiamDi_KhiBiGiet = ((Config.IniReadValue("GameServer", "DiemToiAc_GiamDi_KhiBiGiet").Trim().Length == 0) ? World.DiemToiAc_GiamDi_KhiBiGiet : int.Parse(Config.IniReadValue("GameServer", "DiemToiAc_GiamDi_KhiBiGiet").Trim()));
				World.DiemVoHuan_GiamDi_KhiBiGiet = ((Config.IniReadValue("GameServer", "DiemVoHuan_GiamDi_KhiBiGiet").Trim().Length == 0) ? World.DiemVoHuan_GiamDi_KhiBiGiet : int.Parse(Config.IniReadValue("GameServer", "DiemVoHuan_GiamDi_KhiBiGiet").Trim()));
				World.DiemVoHuan_NhanDuoc_KhiGietAcBa = ((Config.IniReadValue("GameServer", "DiemVoHuan_NhanDuoc_KhiGietAcBa").Trim().Length == 0) ? World.DiemVoHuan_NhanDuoc_KhiGietAcBa : int.Parse(Config.IniReadValue("GameServer", "DiemVoHuan_NhanDuoc_KhiGietAcBa").Trim()));
				World.DiemToiAc_GiamDi_Moi10Phut = ((Config.IniReadValue("GameServer", "DiemToiAc_GiamDi_Moi10Phut").Trim().Length == 0) ? World.DiemToiAc_GiamDi_Moi10Phut : int.Parse(Config.IniReadValue("GameServer", "DiemToiAc_GiamDi_Moi10Phut").Trim()));
				World.DiemToiAc_NhanThem_KhiPK_KhacTheLuc = ((Config.IniReadValue("GameServer", "DiemToiAc_NhanThem_KhiPK_KhacTheLuc").Trim().Length == 0) ? World.DiemToiAc_NhanThem_KhiPK_KhacTheLuc : int.Parse(Config.IniReadValue("GameServer", "DiemToiAc_NhanThem_KhiPK_KhacTheLuc").Trim()));
				World.DiemToiAc_NhanThem_KhiPK_CungTheLuc = ((Config.IniReadValue("GameServer", "DiemToiAc_NhanThem_KhiPK_CungTheLuc").Trim().Length == 0) ? World.DiemToiAc_NhanThem_KhiPK_CungTheLuc : int.Parse(Config.IniReadValue("GameServer", "DiemToiAc_NhanThem_KhiPK_CungTheLuc").Trim()));
				World.BatTat_HeThongDiemPK_YGKing = ((Config.IniReadValue("GameServer", "BatTat_HeThongDiemPK_YGKing").Trim().Length == 0) ? World.BatTat_HeThongDiemPK_YGKing : int.Parse(Config.IniReadValue("GameServer", "BatTat_HeThongDiemPK_YGKing").Trim()));
				World.YulgangKing_PK_NhanDuocVoHuan = ((Config.IniReadValue("GameServer", "YulgangKing_PK_NhanDuocVoHuan").Trim().Length == 0) ? World.YulgangKing_PK_NhanDuocVoHuan : int.Parse(Config.IniReadValue("GameServer", "YulgangKing_PK_NhanDuocVoHuan").Trim()));
				World.YGKing_KhongCheTamThoi_PKGiaTangVH = ((Config.IniReadValue("GameServer", "YGKing_KhongCheTamThoi_PKGiaTangVH").Trim().Length == 0) ? World.YGKing_KhongCheTamThoi_PKGiaTangVH : int.Parse(Config.IniReadValue("GameServer", "YGKing_KhongCheTamThoi_PKGiaTangVH").Trim()));
				World.HeThongDauGia_Loai = ((Config.IniReadValue("GameServer", "HeThongDauGia_Loai").Trim().Length == 0) ? World.HeThongDauGia_Loai : int.Parse(Config.IniReadValue("GameServer", "HeThongDauGia_Loai").Trim()));
				World.HeThongDauGia_Lenh = ((Config.IniReadValue("GameServer", "HeThongDauGia_Lenh").Trim().Length == 0) ? World.HeThongDauGia_Lenh : Config.IniReadValue("GameServer", "HeThongDauGia_Lenh").Trim());
				World.HeThongDauGia_LenhHuy = ((Config.IniReadValue("GameServer", "HeThongDauGia_LenhHuy").Trim().Length == 0) ? World.HeThongDauGia_LenhHuy : Config.IniReadValue("GameServer", "HeThongDauGia_LenhHuy").Trim());
				World.HeThongDauGia_VatPhamPID = ((Config.IniReadValue("GameServer", "HeThongDauGia_VatPhamPID").Trim().Length == 0) ? World.HeThongDauGia_VatPhamPID : int.Parse(Config.IniReadValue("GameServer", "HeThongDauGia_VatPhamPID").Trim()));
				World.AutoOffline_PillID = ((Config.IniReadValue("GameServer", "AutoOffline_PillID").Trim().Length == 0) ? World.AutoOffline_PillID : int.Parse(Config.IniReadValue("GameServer", "AutoOffline_PillID").Trim()));
				World.AutoOffline_ReBuff_Effect = ((Config.IniReadValue("GameServer", "AutoOffline_ReBuff_Effect").Trim().Length == 0) ? World.AutoOffline_ReBuff_Effect : int.Parse(Config.IniReadValue("GameServer", "AutoOffline_ReBuff_Effect").Trim()));
				World.HeThongDiemHoangKim_BatTat = ((Config.IniReadValue("GameServer", "HeThongDiemHoangKim_BatTat").Trim().Length == 0) ? World.HeThongDiemHoangKim_BatTat : int.Parse(Config.IniReadValue("GameServer", "HeThongDiemHoangKim_BatTat").Trim()));
				World.ThoiGian_NhanDiemHoangKim = ((Config.IniReadValue("GameServer", "ThoiGian_NhanDiemHoangKim").Trim().Length == 0) ? World.ThoiGian_NhanDiemHoangKim : int.Parse(Config.IniReadValue("GameServer", "ThoiGian_NhanDiemHoangKim").Trim()));
				World.SoLuong_DiemHoangKimNhanDuoc = ((Config.IniReadValue("GameServer", "SoLuong_DiemHoangKimNhanDuoc").Trim().Length == 0) ? World.SoLuong_DiemHoangKimNhanDuoc : int.Parse(Config.IniReadValue("GameServer", "SoLuong_DiemHoangKimNhanDuoc").Trim()));
				World.VatPham_TrieuHoiThanNu_PID = ((Config.IniReadValue("GameServer", "VatPham_TrieuHoiThanNu_PID").Trim().Length == 0) ? World.VatPham_TrieuHoiThanNu_PID : int.Parse(Config.IniReadValue("GameServer", "VatPham_TrieuHoiThanNu_PID").Trim()));
				World.ThoiGian_TrieuHoiThanNu = ((Config.IniReadValue("GameServer", "ThoiGian_TrieuHoiThanNu").Trim().Length == 0) ? World.ThoiGian_TrieuHoiThanNu : int.Parse(Config.IniReadValue("GameServer", "ThoiGian_TrieuHoiThanNu").Trim()));
				World.ThanNuHoTro_PhamViHieuQua = ((Config.IniReadValue("GameServer", "ThanNuHoTro_PhamViHieuQua").Trim().Length == 0) ? World.ThanNuHoTro_PhamViHieuQua : int.Parse(Config.IniReadValue("GameServer", "ThanNuHoTro_PhamViHieuQua").Trim()));
				World.BonusExpTreoMayOffline = ((Config.IniReadValue("GameServer", "BonusExpTreoMayOffline").Trim().Length == 0) ? World.BonusExpTreoMayOffline : double.Parse(Config.IniReadValue("GameServer", "BonusExpTreoMayOffline").Trim()));
				World.ExpToiDaNhanDuoc = ((Config.IniReadValue("GameServer", "ExpToiDaNhanDuoc").Trim().Length == 0) ? World.ExpToiDaNhanDuoc : long.Parse(Config.IniReadValue("GameServer", "ExpToiDaNhanDuoc").Trim()));
				World.GioiHan_CapTrungSinh_KhiPK = ((Config.IniReadValue("GameServer", "GioiHan_CapTrungSinh_KhiPK").Trim().Length == 0) ? World.GioiHan_CapTrungSinh_KhiPK : int.Parse(Config.IniReadValue("GameServer", "GioiHan_CapTrungSinh_KhiPK").Trim()));
				World.VatPhamHuyNhiemVuDaTau = ((Config.IniReadValue("GameServer", "VatPhamHuyNhiemVuDaTau").Trim().Length == 0) ? World.VatPhamHuyNhiemVuDaTau : int.Parse(Config.IniReadValue("GameServer", "VatPhamHuyNhiemVuDaTau").Trim()));
				World.SuDung_HeThongTuLinh = ((Config.IniReadValue("GameServer", "SuDung_HeThongTuLinh").Trim().Length == 0) ? World.SuDung_HeThongTuLinh : int.Parse(Config.IniReadValue("GameServer", "SuDung_HeThongTuLinh").Trim()));
				World.TyLe_Bonus_TuLinh = ((Config.IniReadValue("GameServer", "TyLe_Bonus_TuLinh").Trim().Length == 0) ? World.TyLe_Bonus_TuLinh : double.Parse(Config.IniReadValue("GameServer", "TyLe_Bonus_TuLinh").Trim()));
				World.BatTat_LogChangeSkill = ((Config.IniReadValue("GameServer", "BatTat_LogChangeSkill").Trim().Length == 0) ? World.BatTat_LogChangeSkill : int.Parse(Config.IniReadValue("GameServer", "BatTat_LogChangeSkill").Trim()));
				World.GioiHan_Drop_GietQuai_VuotCap = ((Config.IniReadValue("GameServer", "GioiHan_Drop_GietQuai_VuotCap").Trim().Length == 0) ? World.GioiHan_Drop_GietQuai_VuotCap : Config.IniReadValue("GameServer", "GioiHan_Drop_GietQuai_VuotCap").Trim());
				World.GioiHan_Drop_GietQuai_ThapCap = ((Config.IniReadValue("GameServer", "GioiHan_Drop_GietQuai_ThapCap").Trim().Length == 0) ? World.GioiHan_Drop_GietQuai_ThapCap : Config.IniReadValue("GameServer", "GioiHan_Drop_GietQuai_ThapCap").Trim());
				World.Check_TocDo_SatThuongDoiThu = ((Config.IniReadValue("GameServer", "Check_TocDo_SatThuongDoiThu").Trim().Length == 0) ? World.Check_TocDo_SatThuongDoiThu : double.Parse(Config.IniReadValue("GameServer", "Check_TocDo_SatThuongDoiThu").Trim()));
				World.Tyle_HapThuExp_NTC = ((Config.IniReadValue("GameServer", "Tyle_HapThuExp_NTC").Trim().Length == 0) ? World.Tyle_HapThuExp_NTC : int.Parse(Config.IniReadValue("GameServer", "Tyle_HapThuExp_NTC").Trim()));
				World.Lenh_KyGui_Gold = ((Config.IniReadValue("GameServer", "Lenh_KyGui_Gold").Trim().Length == 0) ? World.Lenh_KyGui_Gold : Config.IniReadValue("GameServer", "Lenh_KyGui_Gold").Trim());
				World.Lenh_KyGui_Cash = ((Config.IniReadValue("GameServer", "Lenh_KyGui_Cash").Trim().Length == 0) ? World.Lenh_KyGui_Cash : Config.IniReadValue("GameServer", "Lenh_KyGui_Cash").Trim());
				World.Lenh_ThuHoiVatPhamKyGui = ((Config.IniReadValue("GameServer", "Lenh_ThuHoiVatPhamKyGui").Trim().Length == 0) ? World.Lenh_ThuHoiVatPhamKyGui : Config.IniReadValue("GameServer", "Lenh_ThuHoiVatPhamKyGui").Trim());
				World.Lenh_MuaShop_KyGui = ((Config.IniReadValue("GameServer", "Lenh_MuaShop_KyGui").Trim().Length == 0) ? World.Lenh_MuaShop_KyGui : Config.IniReadValue("GameServer", "Lenh_MuaShop_KyGui").Trim());
				World.Lenh_RutQuy_KyGui = ((Config.IniReadValue("GameServer", "Lenh_RutQuy_KyGui").Trim().Length == 0) ? World.Lenh_RutQuy_KyGui : Config.IniReadValue("GameServer", "Lenh_RutQuy_KyGui").Trim());
				World.KyGui_YeuCauVatPhamPID = ((Config.IniReadValue("GameServer", "KyGui_YeuCauVatPhamPID").Trim().Length == 0) ? World.KyGui_YeuCauVatPhamPID : int.Parse(Config.IniReadValue("GameServer", "KyGui_YeuCauVatPhamPID").Trim()));
				World.Thue_RutQuy_KyGui = ((Config.IniReadValue("GameServer", "Thue_RutQuy_KyGui").Trim().Length == 0) ? World.Thue_RutQuy_KyGui : int.Parse(Config.IniReadValue("GameServer", "Thue_RutQuy_KyGui").Trim()));
				World.ChoPhepTruyenSkillChoDeTu = ((Config.IniReadValue("GameServer", "ChoPhepTruyenSkillChoDeTu").Trim().Length == 0) ? World.ChoPhepTruyenSkillChoDeTu : int.Parse(Config.IniReadValue("GameServer", "ChoPhepTruyenSkillChoDeTu").Trim()));
				World.ThuPhi_SuDung_ThoLinhPhu = ((Config.IniReadValue("GameServer", "ThuPhi_SuDung_ThoLinhPhu").Trim().Length == 0) ? World.ThuPhi_SuDung_ThoLinhPhu : int.Parse(Config.IniReadValue("GameServer", "ThuPhi_SuDung_ThoLinhPhu").Trim()));
				World.ThuPhi_SuDung_TLP_Type = ((Config.IniReadValue("GameServer", "ThuPhi_SuDung_TLP_Type").Trim().Length == 0) ? World.ThuPhi_SuDung_TLP_Type : int.Parse(Config.IniReadValue("GameServer", "ThuPhi_SuDung_TLP_Type").Trim()));
				World.KhoaDebuffAoe_Ninja = ((Config.IniReadValue("GameServer", "KhoaDebuffAoe_Ninja").Trim().Length == 0) ? World.KhoaDebuffAoe_Ninja : int.Parse(Config.IniReadValue("GameServer", "KhoaDebuffAoe_Ninja").Trim()));
				World.SuDung_HeThong_TangHoaMoi = ((Config.IniReadValue("GameServer", "SuDung_HeThong_TangHoaMoi").Trim().Length == 0) ? World.SuDung_HeThong_TangHoaMoi : int.Parse(Config.IniReadValue("GameServer", "SuDung_HeThong_TangHoaMoi").Trim()));
				World.GameServerProtectKey1 = ((Config.IniReadValue("GameServer", "GameServerProtectKey1").Trim().Length == 0) ? World.GameServerProtectKey1 : Config.IniReadValue("GameServer", "GameServerProtectKey1").Trim());
				World.GameServerProtectKey2 = ((Config.IniReadValue("GameServer", "GameServerProtectKey2").Trim().Length == 0) ? World.GameServerProtectKey2 : Config.IniReadValue("GameServer", "GameServerProtectKey2").Trim());
				World.BossMap_MoRaCacNgayTrongTuan = ((Config.IniReadValue("GameServer", "BossMap_MoRaCacNgayTrongTuan").Trim().Length == 0) ? World.BossMap_MoRaCacNgayTrongTuan : Config.IniReadValue("GameServer", "BossMap_MoRaCacNgayTrongTuan").Trim());
				World.Random_BossMapByTime_Amount = ((Config.IniReadValue("GameServer", "Random_BossMapByTime_Amount").Trim().Length == 0) ? World.Random_BossMapByTime_Amount : Config.IniReadValue("GameServer", "Random_BossMapByTime_Amount").Trim());
				World.HuyTacDungSafeMode = ((Config.IniReadValue("GameServer", "HuyTacDungSafeMode").Trim().Length == 0) ? World.HuyTacDungSafeMode : int.Parse(Config.IniReadValue("GameServer", "HuyTacDungSafeMode").Trim()));
				World.HuyTacDungNHTGold = ((Config.IniReadValue("GameServer", "HuyTacDungNHTGold").Trim().Length == 0) ? World.HuyTacDungNHTGold : int.Parse(Config.IniReadValue("GameServer", "HuyTacDungNHTGold").Trim()));
				World.DoVH_GiamDoBen_KhiDanhQuai = ((Config.IniReadValue("GameServer", "DoVH_GiamDoBen_KhiDanhQuai").Trim().Length == 0) ? World.DoVH_GiamDoBen_KhiDanhQuai : int.Parse(Config.IniReadValue("GameServer", "DoVH_GiamDoBen_KhiDanhQuai").Trim()));
                World.ThoiGianApTrungHeaven_SoNgay = ((Config.IniReadValue("GameServer", "ThoiGianApTrungHeaven_SoNgay").Trim().Length == 0) ? World.ThoiGianApTrungHeaven_SoNgay : int.Parse(Config.IniReadValue("GameServer", "ThoiGianApTrungHeaven_SoNgay").Trim()));
                World.ThoiGianApTrungHeaven_Gio = ((Config.IniReadValue("GameServer", "ThoiGianApTrungHeaven_Gio").Trim().Length == 0) ? World.ThoiGianApTrungHeaven_Gio : int.Parse(Config.IniReadValue("GameServer", "ThoiGianApTrungHeaven_Gio").Trim()));
                World.ThoiGianApTrungHeaven_Phut = ((Config.IniReadValue("GameServer", "ThoiGianApTrungHeaven_Phut").Trim().Length == 0) ? World.ThoiGianApTrungHeaven_Phut : int.Parse(Config.IniReadValue("GameServer", "ThoiGianApTrungHeaven_Phut").Trim()));
                World.ThoiGianApTrungHeaven_Giay = ((Config.IniReadValue("GameServer", "ThoiGianApTrungHeaven_Giay").Trim().Length == 0) ? World.ThoiGianApTrungHeaven_Giay : int.Parse(Config.IniReadValue("GameServer", "ThoiGianApTrungHeaven_Giay").Trim()));
                //// Đọc giá trị giờ, phút, giây từ file Config
                //string gioValue = Config.IniReadValue("GameServer", "ThoiGianApTrungHeaven_Gio").Trim();
                //string phutValue = Config.IniReadValue("GameServer", "ThoiGianApTrungHeaven_Phut").Trim();
                //string giayValue = Config.IniReadValue("GameServer", "ThoiGianApTrungHeaven_Giay").Trim();
                //if (!string.IsNullOrEmpty(gioValue))
                //{
                //    int.TryParse(gioValue, out gio); // Nếu lỗi, giữ giá trị mặc định
                //}

                //if (!string.IsNullOrEmpty(phutValue))
                //{
                //    int.TryParse(phutValue, out phut);
                //}

                //if (!string.IsNullOrEmpty(giayValue))
                //{
                //    int.TryParse(giayValue, out giay);
                //}

                //// Tạo TimeSpan từ các giá trị giờ, phút, giây đã đọc
                //ThoiGianApTrungHeaven = new TimeSpan(gio, phut, giay);
                //// Nếu không có giá trị trong file cấu hình, giữ mặc định là 5 phút
                World.Ninja_TocKich_TocDo = ((Config.IniReadValue("GameServer", "Ninja_TocKich_TocDo").Trim().Length == 0) ? World.Ninja_TocKich_TocDo : int.Parse(Config.IniReadValue("GameServer", "Ninja_TocKich_TocDo").Trim()));
				World.CuongHoaTBVH_TieuHaoVHMoiCap = ((Config.IniReadValue("GameServer", "CuongHoaTBVH_TieuHaoVHMoiCap").Trim().Length == 0) ? World.CuongHoaTBVH_TieuHaoVHMoiCap : int.Parse(Config.IniReadValue("GameServer", "CuongHoaTBVH_TieuHaoVHMoiCap").Trim()));
				World.BatTat_HeThongDiemThienPhu = ((Config.IniReadValue("GameServer", "BatTat_HeThongDiemThienPhu").Trim().Length == 0) ? World.BatTat_HeThongDiemThienPhu : int.Parse(Config.IniReadValue("GameServer", "BatTat_HeThongDiemThienPhu").Trim()));
				World.Check_Key_Server = ((Config.IniReadValue("GameServer", "Check_Key_Server").Trim().Length == 0) ? World.Check_Key_Server : int.Parse(Config.IniReadValue("GameServer", "Check_Key_Server").Trim()));
				World.ThietLap_PK_KhoangCach = ((Config.IniReadValue("GameServer", "ThietLap_PK_KhoangCach").Trim().Length == 0) ? World.ThietLap_PK_KhoangCach : Config.IniReadValue("GameServer", "ThietLap_PK_KhoangCach").Trim());
				if (World.NPC_Action_New != 0)
				{
					Form1.WriteLine(2, "WorldNpcEventTimer : " + World.NPC_Action_New.ToString());
					global::System.Timers.Timer timer = new global::System.Timers.Timer(500.0);
					timer.Elapsed += this.WorldNpcEventTimer;
					timer.AutoReset = true;
					timer.Enabled = true;
				}
				if (World.LichTrinhXuatHienBOSS_NgauNhien.Length != 0)
				{
					World.BOSSListTime.Clear();
					string lichTrinhXuatHienBOSS_NgauNhien = World.LichTrinhXuatHienBOSS_NgauNhien;
					char[] array = new char[] { ';' };
					string[] array2 = lichTrinhXuatHienBOSS_NgauNhien.Split(array);
					for (int i = 0; i < array2.Length; i++)
					{
						int num2 = int.Parse(array2[i]);
						World.BOSSListTime.Add(num2);
					}
				}
				else
				{
					World.BOSSListTime.Clear();
				}
				if (World.Encrypt == 1)
				{
					for (int j = 0; j < 8; j++)
					{
						World.g_cur_key[j] = Convert.ToByte(World.EncryptionKey.Substring(j * 2, 2), 16);
					}
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(100, "Configuration file  config.ini  Configuration error:" + ex.Message);
				Form1.WriteLine(100, "In the settings:  " + text);
			}
		}

		// Token: 0x060013C8 RID: 5064 RVA: 0x00002F6D File Offset: 0x0000116D
		private static void smethod_0()
		{
		}

		// Token: 0x060013C9 RID: 5065 RVA: 0x001CDBC0 File Offset: 0x001CBDC0
		public static bool KiemTraSoLieu_DatabaseConfig()
		{
			using (SqlConnection sqlConnection = new SqlConnection(DBA.getstrConnection("rxjhaccount")))
			{
				try
				{
					sqlConnection.Open();
				}
				catch
				{
					Form1.WriteLine(1, "Thư viện SoLieu lỗi cấu hình rxjhaccount，không thể kết nối");
					return false;
				}
				finally
				{
					sqlConnection.Close();
				}
			}
			using (SqlConnection sqlConnection2 = new SqlConnection(DBA.getstrConnection("GameServer")))
			{
				try
				{
					sqlConnection2.Open();
				}
				catch
				{
					Form1.WriteLine(1, "Thư viện SoLieu lỗi cấu hình rxjhgame，không thể kết nối");
					return false;
				}
				finally
				{
					sqlConnection2.Close();
				}
			}
			using (SqlConnection sqlConnection3 = new SqlConnection(DBA.getstrConnection("PublicDb")))
			{
				try
				{
					sqlConnection3.Open();
				}
				catch
				{
					Form1.WriteLine(1, "Thư viện SoLieu lỗi cấu hình PublicDb，không thể kết nối");
					return false;
				}
				finally
				{
					sqlConnection3.Close();
				}
			}
			using (SqlConnection sqlConnection4 = new SqlConnection(DBA.getstrConnection("BBG")))
			{
				try
				{
					sqlConnection4.Open();
				}
				catch
				{
					Form1.WriteLine(1, "Thư viện SoLieu lỗi cấu hình BBG，không thể kết nối");
					return false;
				}
				finally
				{
					sqlConnection4.Close();
				}
			}
			return true;
		}

		// Token: 0x060013CA RID: 5066 RVA: 0x00002F6D File Offset: 0x0000116D
		public void SetConfig3()
		{
		}

		// Token: 0x060013CB RID: 5067 RVA: 0x00002F6D File Offset: 0x0000116D
		public void SetConfig4()
		{
		}

		// Token: 0x060013CC RID: 5068 RVA: 0x001CDD94 File Offset: 0x001CBF94
		[SecureMethod]
		public void SetConfig2()
		{
			World.Db.Add("rxjhaccount", new DbClass
			{
				ServerDb = "rxjhaccount",
				SqlConnect = string.Format("Data Source={0};uid={1};pwd={2};database={3};Packet Size=4096;Pooling=true;Max Pool Size=512;Min Pool Size=1", new object[]
				{
					Config.IniReadValue("rxjhaccount", "Server").Trim(),
					Config.IniReadValue("rxjhaccount", "UserName").Trim(),
					Config.IniReadValue("rxjhaccount", "PassWord").Trim(),
					Config.IniReadValue("rxjhaccount", "DataName").Trim()
				})
			});
			World.Db.Add("GameServer", new DbClass
			{
				ServerDb = "GameServer",
				SqlConnect = string.Format("Data Source={0};uid={1};pwd={2};database={3};Packet Size=4096;Pooling=true;Max Pool Size=512;Min Pool Size=1", new object[]
				{
					Config.IniReadValue("GameServer", "Server").Trim(),
					Config.IniReadValue("GameServer", "UserName").Trim(),
					Config.IniReadValue("GameServer", "PassWord").Trim(),
					Config.IniReadValue("GameServer", "DataName").Trim()
				})
			});
			World.Db.Add("PublicDb", new DbClass
			{
				ServerDb = "PublicDb",
				SqlConnect = string.Format("Data Source={0};uid={1};pwd={2};database={3};Packet Size=4096;Pooling=true;Max Pool Size=512;Min Pool Size=1", new object[]
				{
					Config.IniReadValue("PublicDb", "Server").Trim(),
					Config.IniReadValue("PublicDb", "UserName").Trim(),
					Config.IniReadValue("PublicDb", "PassWord").Trim(),
					Config.IniReadValue("PublicDb", "DataName").Trim()
				})
			});
			World.Db.Add("BBG", new DbClass
			{
				ServerDb = "BBG",
				SqlConnect = string.Format("Data Source={0};uid={1};pwd={2};database={3};Packet Size=4096;Pooling=true;Max Pool Size=512;Min Pool Size=1", new object[]
				{
					Config.IniReadValue("BBG", "Server").Trim(),
					Config.IniReadValue("BBG", "UserName").Trim(),
					Config.IniReadValue("BBG", "PassWord").Trim(),
					Config.IniReadValue("BBG", "DataName").Trim()
				})
			});
		}

		// Token: 0x060013CD RID: 5069 RVA: 0x001CDFFC File Offset: 0x001CC1FC
		public void SetWxLever()
		{
			World.Wxlever.Clear();
			World.Wxlever.Add(0, 0.0);
			World.Wxlever.Add(1, 1000.0);
			World.Wxlever.Add(2, 15000.0);
			World.Wxlever.Add(3, 50000.0);
			World.Wxlever.Add(4, 100000.0);
			World.Wxlever.Add(5, 599999.0);
			World.Wxlever.Add(6, 1199999.0);
			World.Wxlever.Add(7, 1200000.0);
			World.Wxlever.Add(8, 1500000.0);
			World.Wxlever.Add(9, 5000000.0);
			Form1.WriteLine(2, "Tải dữ liệu 9lv võ huân thành công");
		}

		// Token: 0x060013CE RID: 5070 RVA: 0x001CE0F4 File Offset: 0x001CC2F4
		[SecureMethod]
		public void SetKhuAnToan()
		{
			World.KhuTapLuyenPK.Add(new X_Toa_Do_Class
			{
				Rxjh_name = "KhuTapLuyenPK",
				Rxjh_Map = 2301,
				Rxjh_X = 120f,
				Rxjh_Y = 0f,
				Rxjh_Z = 15f
			});
			World.KhuTapLuyenPK.Add(new X_Toa_Do_Class
			{
				Rxjh_name = "KhuTapLuyenPK",
				Rxjh_Map = 2341,
				Rxjh_X = 120f,
				Rxjh_Y = 0f,
				Rxjh_Z = 15f
			});
			World.TheLucChien_KhuVuc.Add(new X_Toa_Do_Class
			{
				Rxjh_name = "TheLucChien_KhuVuc",
				Rxjh_Map = 801,
				Rxjh_X = 0f,
				Rxjh_Y = 0f,
				Rxjh_Z = 15f
			});
			World.BangChien_KhuVuc.Add(new X_Toa_Do_Class
			{
				Rxjh_name = "BangChien_KhuVuc",
				Rxjh_Map = 7301,
				Rxjh_X = 0f,
				Rxjh_Y = 0f,
				Rxjh_Z = 15f
			});
		}

		// Token: 0x060013CF RID: 5071 RVA: 0x001CE234 File Offset: 0x001CC434
		[SecureMethod]
		public void SetJianc()
		{
			bool flag = World.KiemTraVatPham_BatHopPhap == 2;
			if (flag)
			{
				DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT  *  FROM  KiemTraThietBi", new object[0]), "PublicDb");
				bool flag2 = dbtoDataTable != null;
				if (flag2)
				{
					bool flag3 = dbtoDataTable.Rows.Count != 0;
					if (flag3)
					{
						World.KiemTraThietBiList.Clear();
						for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
						{
							World.KiemTraThietBiList.Add((int)dbtoDataTable.Rows[i]["VatPhamLoaiHinh"], new X_Kiem_Tra_Thiet_Bi_Loai
							{
								VatPhamCaoNhatCongKichGiaTri = (int)dbtoDataTable.Rows[i]["VatPhamCaoNhatCongKichGiaTri"],
								VatPhamCaoNhatPhongNguGiaTri = (int)dbtoDataTable.Rows[i]["VatPhamCaoNhatPhongNguGiaTri"],
								VatPhamCaoNhatHPGiaTri = (int)dbtoDataTable.Rows[i]["VatPhamCaoNhatHPGiaTri"],
								VatPhamCaoNhatNoiCongGiaTri = (int)dbtoDataTable.Rows[i]["VatPhamCaoNhatNoiCongGiaTri"],
								VatPhamCaoNhatTrungDichGiaTri = (int)dbtoDataTable.Rows[i]["VatPhamCaoNhatTrungDichGiaTri"],
								VatPhamCaoNhatNeTranhGiaTri = (int)dbtoDataTable.Rows[i]["VatPhamCaoNhatNeTranhGiaTri"],
								VatPhamCaoNhatCongKichVoCongGiaTri = (int)dbtoDataTable.Rows[i]["VatPhamCaoNhatCongKichVoCongGiaTri"],
								VatPhamCaoNhatKhiCongGiaTri = (int)dbtoDataTable.Rows[i]["VatPhamCaoNhatKhiCongGiaTri"],
								VatPhamCaoNhatPhuHonGiaTri = (int)dbtoDataTable.Rows[i]["VatPhamCaoNhatPhuHonGiaTri"]
							});
						}
						Form1.WriteLine(2, "Tải dữ liệu kiểm tra thiết bị hoàn thành " + dbtoDataTable.Rows.Count.ToString());
					}
					dbtoDataTable.Dispose();
				}
			}
		}

		// Token: 0x060013D0 RID: 5072 RVA: 0x001CE450 File Offset: 0x001CC650
		[SecureMethod]
		public void SetQG()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT  *  FROM  TBL_XWWL_SKILL", new object[0]), "PublicDb");
			bool flag = dbtoDataTable != null;
			if (flag)
			{
				bool flag2 = dbtoDataTable.Rows.Count != 0;
				if (flag2)
				{
					World.KhiCongTangThem.Clear();
					for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
					{
						World.KhiCongTangThem.Add(i, new X_Khi_Cong_Tang_Them_Thuoc_Tinh
						{
							FLD_PID = (int)dbtoDataTable.Rows[i]["FLD_PID"],
							FLD_INDEX = (int)dbtoDataTable.Rows[i]["FLD_INDEX"],
							FLD_JOB = (int)dbtoDataTable.Rows[i]["FLD_JOB"],
							FLD_NAME = dbtoDataTable.Rows[i]["FLD_NAME"].ToString(),
							FLD_BonusRateValuePerPoint1 = (double)dbtoDataTable.Rows[i]["FLD_BonusRateValuePerPoint1"],
							FLD_BonusRateValuePerPoint2 = (double)dbtoDataTable.Rows[i]["FLD_BonusRateValuePerPoint2"]
						});
					}
					Form1.WriteLine(2, "Tải dữ liệu tỷ lệ thưởng khí công hoàn thành " + dbtoDataTable.Rows.Count.ToString());
				}
				dbtoDataTable.Dispose();
			}
			World.KhiCong_CoBan_ID.Clear();
			for (int j = 0; j < 12; j++)
			{
				for (int k = 1; k < 14; k++)
				{
					World.KhiCong_CoBan_ID.Add(this.method_0(j, k));
				}
			}
			World.KhiCong_CoBan_ID.Sort();
		}

		// Token: 0x060013D1 RID: 5073 RVA: 0x001CE634 File Offset: 0x001CC834
		[SecureMethod]
		public void SetKill()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT  *  FROM  XWWL_kill", new object[0]), "PublicDb");
			bool flag = dbtoDataTable != null;
			if (flag)
			{
				bool flag2 = dbtoDataTable.Rows.Count == 0;
				if (flag2)
				{
					Form1.WriteLine(2, "Lỗi khi tải bộ lọc----Không có dữ liệu lọc");
				}
				else
				{
					World.Kill.Clear();
					for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
					{
						World.Kill.Add(new KillClass
						{
							Txt = dbtoDataTable.Rows[i]["txt"].ToString(),
							Sffh = (int)dbtoDataTable.Rows[i]["sffh"]
						});
					}
					Form1.WriteLine(2, "Tải dữ liệu bộ lọc hoàn thành " + dbtoDataTable.Rows.Count.ToString());
				}
				dbtoDataTable.Dispose();
			}
		}

		// Token: 0x060013D2 RID: 5074 RVA: 0x001CE73C File Offset: 0x001CC93C
		[SecureMethod]
		public void SetDangCapBanThuong()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT  *  FROM  DangCapBanThuong", new object[0]), "PublicDb");
			bool flag = dbtoDataTable != null;
			if (flag)
			{
				bool flag2 = dbtoDataTable.Rows.Count == 0;
				if (flag2)
				{
					Form1.WriteLine(2, "Lỗi khi tải phần thưởng cấp độ----Không có dữ liệu phần thưởng cấp độ");
				}
				else
				{
					World.DangCapBanThuong.Clear();
					for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
					{
						World.DangCapBanThuong.Add(i, new X_Dang_Cap_Ban_Thuong_Loai
						{
							DangCap = (int)dbtoDataTable.Rows[i]["DangCap"],
							VoHuan = (int)dbtoDataTable.Rows[i]["VoHuan"],
							Cash = (int)dbtoDataTable.Rows[i]["NguyenBao"],
							SinhMenh = (int)dbtoDataTable.Rows[i]["SinhMenh"],
							CongKich = (int)dbtoDataTable.Rows[i]["CongKich"],
							PhongNgu = (int)dbtoDataTable.Rows[i]["PhongNgu"],
							NeTranh = (int)dbtoDataTable.Rows[i]["NeTranh"],
							TrungDich = (int)dbtoDataTable.Rows[i]["TrungDich"],
							NoiCong = (int)dbtoDataTable.Rows[i]["NoiCong"],
							Set = (int)dbtoDataTable.Rows[i]["Set_ID"],
							TienBac = dbtoDataTable.Rows[i]["TienBac"].ToString(),
							GoiVatPham = dbtoDataTable.Rows[i]["GoiVatPham"].ToString()
						});
					}
					Form1.WriteLine(2, "Tải dữ liệu phần thưởng cấp độ hoàn thành " + dbtoDataTable.Rows.Count.ToString());
				}
				dbtoDataTable.Dispose();
			}
		}

		// Token: 0x060013D3 RID: 5075 RVA: 0x001CE9A0 File Offset: 0x001CCBA0
		[SecureMethod]
		public void SetDaThuocTinh()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT  *  FROM  TBL_XWWL_STONE", new object[0]), "PublicDb");
			bool flag = dbtoDataTable != null;
			if (flag)
			{
				bool flag2 = dbtoDataTable.Rows.Count == 0;
				if (flag2)
				{
					Form1.WriteLine(2, "Lỗi khi tải thuộc tính đá----Không có dữ liệu về đá");
				}
				else
				{
					this.clear();
					for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
					{
						this.SetStone((int)dbtoDataTable.Rows[i]["FLD_TYPE"], (int)dbtoDataTable.Rows[i]["FLD_VALUE"], (int)dbtoDataTable.Rows[i]["FLD_TangGiam"]);
					}
					Form1.WriteLine(2, "Tải dữ liệu hiệu ứng thuộc tính đá đã hoàn thành " + dbtoDataTable.Rows.Count.ToString());
				}
				dbtoDataTable.Dispose();
			}
		}

		// Token: 0x060013D4 RID: 5076 RVA: 0x001CEAA8 File Offset: 0x001CCCA8
		public void SetStone(int int_0, int int_1, int int_2)
		{
			try
			{
				bool flag = int_0 <= 2;
				if (flag)
				{
					bool flag2 = int_0 != 1;
					if (flag2)
					{
						bool flag3 = int_0 == 2;
						if (flag3)
						{
							switch (int_1)
							{
							case 10:
								World.f10 += int_2;
								break;
							case 11:
								World.f11 += int_2;
								break;
							case 12:
								World.f12 += int_2;
								break;
							case 13:
								World.f13 += int_2;
								break;
							case 14:
								World.f14 += int_2;
								break;
							case 15:
								World.f15 += int_2;
								break;
							}
						}
					}
					else
					{
						switch (int_1)
						{
						case 20:
							World.g20 += int_2;
							break;
						case 21:
							World.g21 += int_2;
							break;
						case 22:
							World.g22 += int_2;
							break;
						case 23:
							World.g23 += int_2;
							break;
						case 24:
							World.g24 += int_2;
							break;
						case 25:
							World.g25 += int_2;
							break;
						}
					}
				}
				else
				{
					bool flag4 = int_0 != 7;
					if (flag4)
					{
						bool flag5 = int_0 == 11;
						if (flag5)
						{
							if (int_1 <= 85)
							{
								switch (int_1)
								{
								case 68:
									World.wf68 += int_2;
									break;
								case 69:
								case 71:
								case 73:
								case 75:
								case 77:
								case 79:
									break;
								case 70:
									World.wf70 += int_2;
									break;
								case 72:
									World.wf72 += int_2;
									break;
								case 74:
									World.wf74 += int_2;
									break;
								case 76:
									World.wf76 += int_2;
									break;
								case 78:
									World.wf78 += int_2;
									break;
								case 80:
									World.wf80 += int_2;
									break;
								default:
									if (int_1 == 85)
									{
										World.wf85 += int_2;
									}
									break;
								}
							}
							else if (int_1 != 90)
							{
								if (int_1 != 95)
								{
									if (int_1 == 100)
									{
										World.wf100 += int_2;
									}
								}
								else
								{
									World.wf95 += int_2;
								}
							}
							else
							{
								World.wf90 += int_2;
							}
						}
					}
					else
					{
						switch (int_1)
						{
						case 25:
							World.wg25 += int_2;
							break;
						case 26:
							World.wg26 += int_2;
							break;
						case 27:
							World.wg27 += int_2;
							break;
						case 28:
							World.wg28 += int_2;
							break;
						case 29:
							World.wg29 += int_2;
							break;
						case 30:
							World.wg30 += int_2;
							break;
						case 31:
							World.wg31 += int_2;
							break;
						case 32:
							World.wg32 += int_2;
							break;
						case 33:
							World.wg33 += int_2;
							break;
						case 34:
							World.wg34 += int_2;
							break;
						case 35:
							World.wg35 += int_2;
							break;
						case 36:
							World.wg36 += int_2;
							break;
						case 37:
							World.wg37 += int_2;
							break;
						case 38:
							World.wg38 += int_2;
							break;
						case 39:
							World.wg39 += int_2;
							break;
						case 40:
							World.wg40 += int_2;
							break;
						}
					}
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(2, string.Concat(new object[] { "Lỗi khi đặt đá|", int_0, "|", int_1, "|", int_2, "|", ex.Message }));
			}
		}

		// Token: 0x060013D5 RID: 5077 RVA: 0x001CEEF4 File Offset: 0x001CD0F4
		[SecureMethod]
		public void SetVatPhamTraoDoi()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT  *  FROM  VatPhamTraoDoi", new object[0]), "PublicDb");
			bool flag = dbtoDataTable != null;
			if (flag)
			{
				bool flag2 = dbtoDataTable.Rows.Count == 0;
				if (flag2)
				{
					Form1.WriteLine(2, "Lỗi khi tải trao đổi vật phẩm----Không có dữ liệu trao đổi vật phẩm");
				}
				else
				{
					World.VatPhamTraoDoi.Clear();
					for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
					{
						World.VatPhamTraoDoi.Add(i, new X_Trao_Doi_Vat_Pham_Loai
						{
							CanVatPham = dbtoDataTable.Rows[i]["CanVatPham"].ToString(),
							VoHuan = (int)dbtoDataTable.Rows[i]["VoHuan"],
							Cash = (int)dbtoDataTable.Rows[i]["NguyenBao"],
							SinhMenh = (int)dbtoDataTable.Rows[i]["SinhMenh"],
							CongKich = (int)dbtoDataTable.Rows[i]["CongKich"],
							PhongNgu = (int)dbtoDataTable.Rows[i]["PhongNgu"],
							NeTranh = (int)dbtoDataTable.Rows[i]["NeTranh"],
							TrungDich = (int)dbtoDataTable.Rows[i]["TrungDich"],
							NoiCong = (int)dbtoDataTable.Rows[i]["NoiCong"],
							Set = (int)dbtoDataTable.Rows[i]["Set_ID"],
							TienBac = dbtoDataTable.Rows[i]["TienBac"].ToString(),
							GoiVatPham = dbtoDataTable.Rows[i]["GoiVatPham"].ToString()
						});
					}
					Form1.WriteLine(2, "Tải dữ liệu trao đổi vật phẩm đã hoàn thành " + dbtoDataTable.Rows.Count.ToString());
				}
				dbtoDataTable.Dispose();
			}
		}

		// Token: 0x060013D6 RID: 5078 RVA: 0x001CF158 File Offset: 0x001CD358
		[SecureMethod]
		public void SetThongBao()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT  *  FROM  TBL_XWWL_Gg", new object[0]), "PublicDb");
			bool flag = dbtoDataTable != null;
			if (flag)
			{
				bool flag2 = dbtoDataTable.Rows.Count == 0;
				if (flag2)
				{
					Form1.WriteLine(2, "Lỗi khi tải thông báo----Không có dữ liệu thông báo");
				}
				else
				{
					World.ThongBao.Clear();
					for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
					{
						World.ThongBao.Add(i, new X_Thong_Cao_Loai
						{
							msg = dbtoDataTable.Rows[i]["txt"].ToString(),
							type = (int)dbtoDataTable.Rows[i]["type"]
						});
					}
					Form1.WriteLine(2, "Tải dữ liệu thông báo hoàn thành " + dbtoDataTable.Rows.Count.ToString());
				}
				dbtoDataTable.Dispose();
			}
		}

		// Token: 0x060013D7 RID: 5079 RVA: 0x001CF260 File Offset: 0x001CD460
		[SecureMethod]
		public void SetNhiemVuSoLieuMoi()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT *  FROM  TBL_XWWL_MISSION", new object[0]), "PublicDb");
			int num = 0;
			try
			{
				bool flag = dbtoDataTable != null;
				if (flag)
				{
					bool flag2 = dbtoDataTable.Rows.Count == 0;
					if (flag2)
					{
						Form1.WriteLine(2, "Không có dữ liệu nhiệm vụ");
					}
					else
					{
						World.NhiemVulist.Clear();
						for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
						{
							X_Nhiem_Vu_Loai x_Nhiem_Vu_Loai = new X_Nhiem_Vu_Loai();
							x_Nhiem_Vu_Loai.RwID = (int)dbtoDataTable.Rows[i]["FLD_PID"];
							num = x_Nhiem_Vu_Loai.RwID;
							x_Nhiem_Vu_Loai.NhiemVu_Ten = dbtoDataTable.Rows[i]["FLD_NAME"].ToString();
							x_Nhiem_Vu_Loai.NhiemVuDangCap = (int)dbtoDataTable.Rows[i]["FLD_LEVEL"];
							x_Nhiem_Vu_Loai.NhiemVu_ChinhTa = (int)dbtoDataTable.Rows[i]["FLD_ZX"];
							x_Nhiem_Vu_Loai.NgheNghiep = (int)dbtoDataTable.Rows[i]["FLD_JOB"];
							x_Nhiem_Vu_Loai.NpcID = (int)dbtoDataTable.Rows[i]["FLD_NPCID"];
							x_Nhiem_Vu_Loai.NPCNAME = dbtoDataTable.Rows[i]["FLD_NPCNAME"].ToString();
							x_Nhiem_Vu_Loai.ToaDo_NPC.MAP_ID = (int)dbtoDataTable.Rows[i]["FLD_MAP"];
							x_Nhiem_Vu_Loai.ToaDo_NPC.ToaDoX = (int)dbtoDataTable.Rows[i]["FLD_X"];
							x_Nhiem_Vu_Loai.ToaDo_NPC.ToaDoY = (int)dbtoDataTable.Rows[i]["FLD_Y"];
							x_Nhiem_Vu_Loai.NhiemVu_TieuSuNoiDung = dbtoDataTable.Rows[i]["FLD_MSG"].ToString();
							x_Nhiem_Vu_Loai.NhiemVuSwitch = (int)dbtoDataTable.Rows[i]["FLD_ON"];
							x_Nhiem_Vu_Loai.NhiemVu_Type = (int)dbtoDataTable.Rows[i]["FLD_TYPE"];
							string text = dbtoDataTable.Rows[i]["FLD_NEED_ITEM"].ToString();
							bool flag3 = text.Length > 0;
							if (flag3)
							{
								string text2 = text;
								char[] array = new char[] { ';' };
								string[] array2 = text2.Split(array);
								foreach (string text3 in array2)
								{
									X_Nhiem_Vu_Can_Vat_Pham_Loai x_Nhiem_Vu_Can_Vat_Pham_Loai = new X_Nhiem_Vu_Can_Vat_Pham_Loai();
									char[] array4 = new char[] { '|' };
									string[] array5 = text3.Split(array4);
									x_Nhiem_Vu_Can_Vat_Pham_Loai.VatPham_ID = int.Parse(array5[0]);
									x_Nhiem_Vu_Can_Vat_Pham_Loai.VatPhamSoLuong = int.Parse(array5[1]);
									x_Nhiem_Vu_Loai.NhiemVuCanVatPham.Add(x_Nhiem_Vu_Can_Vat_Pham_Loai);
								}
							}
							string text4 = dbtoDataTable.Rows[i]["FLD_GET_ITEM"].ToString();
							bool flag4 = text4.Length > 0;
							if (flag4)
							{
								string text5 = text4;
								char[] array6 = new char[] { ';' };
								string[] array7 = text5.Split(array6);
								foreach (string text6 in array7)
								{
									X_Nhiem_Vu_Thu_Hoach_Duoc_Vat_Pham_Loai x_Nhiem_Vu_Thu_Hoach_Duoc_Vat_Pham_Loai = new X_Nhiem_Vu_Thu_Hoach_Duoc_Vat_Pham_Loai();
									char[] array9 = new char[] { '|' };
									string[] array10 = text6.Split(array9);
									x_Nhiem_Vu_Thu_Hoach_Duoc_Vat_Pham_Loai.VatPham_ID = int.Parse(array10[0]);
									x_Nhiem_Vu_Thu_Hoach_Duoc_Vat_Pham_Loai.VatPhamSoLuong = int.Parse(array10[1]);
									x_Nhiem_Vu_Loai.NhiemVu_NhanVatPham.Add(x_Nhiem_Vu_Thu_Hoach_Duoc_Vat_Pham_Loai);
								}
							}
							x_Nhiem_Vu_Loai.GiaiDoan_ThucHien_SoLieu = (byte[])dbtoDataTable.Rows[i]["FLD_DATA"];
							bool flag5 = x_Nhiem_Vu_Loai.GiaiDoan_ThucHien_SoLieu.Length >= 5;
							if (flag5)
							{
								x_Nhiem_Vu_Loai.NpcID = (int)Buffer.ToInt16(x_Nhiem_Vu_Loai.GiaiDoan_ThucHien_SoLieu, 2);
								x_Nhiem_Vu_Loai.NhiemVuGiaiDoan_SoLuong = (int)Buffer.ToInt16(x_Nhiem_Vu_Loai.GiaiDoan_ThucHien_SoLieu, 4);
								bool flag6 = x_Nhiem_Vu_Loai.NhiemVuGiaiDoan_SoLuong == 0;
								if (flag6)
								{
									X_Nhiem_Vu_Giai_Doan_Loai x_Nhiem_Vu_Giai_Doan_Loai = new X_Nhiem_Vu_Giai_Doan_Loai();
									byte[] array11 = new byte[530];
									Buffer.BlockCopy(x_Nhiem_Vu_Loai.GiaiDoan_ThucHien_SoLieu, 6, array11, 0, 530);
									x_Nhiem_Vu_Giai_Doan_Loai.GiaiDoanID = (int)Buffer.ToInt16(array11, 0);
									x_Nhiem_Vu_Giai_Doan_Loai.NpcID = (int)Buffer.ToInt16(array11, 2);
									x_Nhiem_Vu_Giai_Doan_Loai.MucDo_KhoKhan = (int)Buffer.ToInt16(array11, 4);
									for (int l = 0; l < 10; l++)
									{
										byte[] array12 = new byte[12];
										Buffer.BlockCopy(array11, l * 12 + 6, array12, 0, 12);
										bool flag7 = BitConverter.ToInt64(array12, 0) == 0L;
										if (flag7)
										{
											break;
										}
										x_Nhiem_Vu_Giai_Doan_Loai.GiaiDoanCanVatPham_.Add(l, new X_Giai_Doan_Can_Vat_Pham_Loai
										{
											QuaiVat_ID = BitConverter.ToInt32(array12, 0),
											VatPham_ID = BitConverter.ToInt32(array12, 4),
											TongSoVatPham = (int)BitConverter.ToInt16(array12, 8),
											ThucTe_CanSoLuong = (int)BitConverter.ToInt16(array12, 10)
										});
									}
									for (int m = 0; m < 10; m++)
									{
										byte[] array13 = new byte[8];
										Buffer.BlockCopy(array11, m * 8 + 126, array13, 0, 8);
										bool flag8 = BitConverter.ToInt32(array13, 0) == 0;
										if (flag8)
										{
											break;
										}
										x_Nhiem_Vu_Giai_Doan_Loai.GiaiDoanPhanThuongVatPham_.Add(m, new X_Giai_Doan_Ban_Thuong_Vat_Pham_Loai
										{
											VatPham_ID = BitConverter.ToInt32(array13, 0),
											VatPhamSoLuong = BitConverter.ToInt32(array13, 4)
										});
									}
									byte[] array14 = new byte[14];
									Buffer.BlockCopy(array11, 206, array14, 0, 14);
									x_Nhiem_Vu_Giai_Doan_Loai.NPCNAME = Encoding.Default.GetString(array14).Replace("\0", string.Empty).Trim();
									x_Nhiem_Vu_Giai_Doan_Loai.NpcMAP_ID = (int)Buffer.ToInt16(array11, 220);
									x_Nhiem_Vu_Giai_Doan_Loai.ToaDo_NPCX = Buffer.ToInt32(array11, 222);
									x_Nhiem_Vu_Giai_Doan_Loai.ToaDo_NPCY = Buffer.ToInt32(array11, 226);
									byte[] array15 = new byte[300];
									Buffer.BlockCopy(array11, 230, array15, 0, 300);
									x_Nhiem_Vu_Giai_Doan_Loai.NhiemVu_GiaiDoanNoiDung = Encoding.Default.GetString(array15).Replace("\0", string.Empty).Trim();
									x_Nhiem_Vu_Loai.NhiemVu_GiaiDoan.Add(x_Nhiem_Vu_Giai_Doan_Loai);
								}
								else
								{
									for (int n = 0; n < x_Nhiem_Vu_Loai.NhiemVuGiaiDoan_SoLuong; n++)
									{
										X_Nhiem_Vu_Giai_Doan_Loai x_Nhiem_Vu_Giai_Doan_Loai2 = new X_Nhiem_Vu_Giai_Doan_Loai();
										byte[] array16 = new byte[530];
										Buffer.BlockCopy(x_Nhiem_Vu_Loai.GiaiDoan_ThucHien_SoLieu, n * 530 + 6, array16, 0, 530);
										x_Nhiem_Vu_Giai_Doan_Loai2.GiaiDoanID = (int)Buffer.ToInt16(array16, 0);
										x_Nhiem_Vu_Giai_Doan_Loai2.NpcID = (int)Buffer.ToInt16(array16, 2);
										x_Nhiem_Vu_Giai_Doan_Loai2.MucDo_KhoKhan = (int)Buffer.ToInt16(array16, 4);
										for (int num2 = 0; num2 < 10; num2++)
										{
											byte[] array17 = new byte[12];
											Buffer.BlockCopy(array16, num2 * 12 + 6, array17, 0, 12);
											bool flag9 = BitConverter.ToInt64(array17, 0) == 0L;
											if (flag9)
											{
												break;
											}
											x_Nhiem_Vu_Giai_Doan_Loai2.GiaiDoanCanVatPham_.Add(num2, new X_Giai_Doan_Can_Vat_Pham_Loai
											{
												QuaiVat_ID = BitConverter.ToInt32(array17, 0),
												VatPham_ID = BitConverter.ToInt32(array17, 4),
												TongSoVatPham = (int)BitConverter.ToInt16(array17, 8),
												ThucTe_CanSoLuong = (int)BitConverter.ToInt16(array17, 10)
											});
										}
										for (int num3 = 0; num3 < 10; num3++)
										{
											byte[] array18 = new byte[8];
											Buffer.BlockCopy(array16, num3 * 8 + 126, array18, 0, 8);
											bool flag10 = BitConverter.ToInt32(array18, 0) == 0;
											if (flag10)
											{
												break;
											}
											x_Nhiem_Vu_Giai_Doan_Loai2.GiaiDoanPhanThuongVatPham_.Add(num3, new X_Giai_Doan_Ban_Thuong_Vat_Pham_Loai
											{
												VatPham_ID = BitConverter.ToInt32(array18, 0),
												VatPhamSoLuong = BitConverter.ToInt32(array18, 4)
											});
										}
										byte[] array19 = new byte[14];
										Buffer.BlockCopy(array16, 206, array19, 0, 14);
										x_Nhiem_Vu_Giai_Doan_Loai2.NPCNAME = Encoding.Default.GetString(array19).Replace("\0", string.Empty).Trim();
										x_Nhiem_Vu_Giai_Doan_Loai2.NpcMAP_ID = (int)Buffer.ToInt16(array16, 220);
										x_Nhiem_Vu_Giai_Doan_Loai2.ToaDo_NPCX = Buffer.ToInt32(array16, 222);
										x_Nhiem_Vu_Giai_Doan_Loai2.ToaDo_NPCY = Buffer.ToInt32(array16, 226);
										byte[] array20 = new byte[300];
										Buffer.BlockCopy(array16, 230, array20, 0, 300);
										x_Nhiem_Vu_Giai_Doan_Loai2.NhiemVu_GiaiDoanNoiDung = Encoding.Default.GetString(array20).Replace("\0", string.Empty).Trim();
										x_Nhiem_Vu_Loai.NhiemVu_GiaiDoan.Add(x_Nhiem_Vu_Giai_Doan_Loai2);
									}
								}
								World.NhiemVulist.Add(x_Nhiem_Vu_Loai.RwID, x_Nhiem_Vu_Loai);
							}
						}
						Form1.WriteLine(2, "Tải dữ liệu nhiệm vụ hoàn thành " + dbtoDataTable.Rows.Count.ToString());
					}
					dbtoDataTable.Dispose();
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, string.Concat(new object[]
				{
					"Lỗi mới khi tải dữ liệu tác vụ, nhiệm vụ ID-",
					num,
					"|",
					ex.ToString()
				}));
			}
		}

		// Token: 0x060013D8 RID: 5080 RVA: 0x001CFC48 File Offset: 0x001CDE48
		[SecureMethod]
		public void SetKiemTraVatPham()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT  *  FROM  XWWL_JC", new object[0]), "PublicDb");
			bool flag = dbtoDataTable != null;
			if (flag)
			{
				bool flag2 = dbtoDataTable.Rows.Count == 0;
				if (flag2)
				{
					Form1.WriteLine(2, "Lỗi khi tải mục kiểm tra ----Dữ liệu mặt hàng không được kiểm tra");
				}
				else
				{
					World.VatPhamKiemTra.Clear();
					for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
					{
						World.VatPhamKiemTra.Add(new X_Kiem_Tra_Vat_Pham_Loai
						{
							VatPham_ID = (int)dbtoDataTable.Rows[i]["FLD_PID"],
							VatPhamLoaiHinh = (int)dbtoDataTable.Rows[i]["FLD_TYPE"],
							FLD_MAGIC1 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC1"],
							FLD_MAGIC1_1 = dbtoDataTable.Rows[i]["FLD_MAGIC1_1"].ToString(),
							FLD_MAGIC2 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC2"],
							FLD_MAGIC2_2 = dbtoDataTable.Rows[i]["FLD_MAGIC2_2"].ToString(),
							FLD_MAGIC3 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC3"],
							FLD_MAGIC3_3 = dbtoDataTable.Rows[i]["FLD_MAGIC3_3"].ToString(),
							FLD_MAGIC4 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC4"],
							FLD_MAGIC4_4 = dbtoDataTable.Rows[i]["FLD_MAGIC4_4"].ToString(),
							FLD_MAGIC5 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC5"],
							FLD_MAGIC5_5 = dbtoDataTable.Rows[i]["FLD_MAGIC5_5"].ToString()
						});
					}
					Form1.WriteLine(2, "Quá trình tải dữ liệu mục kiểm tra đã hoàn thành " + dbtoDataTable.Rows.Count.ToString());
				}
				dbtoDataTable.Dispose();
			}
		}

		// Token: 0x060013D9 RID: 5081 RVA: 0x001CFEA8 File Offset: 0x001CE0A8
		public void SetCheDuocVatPham()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT * FROM CheDuocVatPhamDanhSach ORDER BY VatPham_ID", new object[0]), "PublicDb");
			bool flag = dbtoDataTable != null;
			if (flag)
			{
				bool flag2 = dbtoDataTable.Rows.Count == 0;
				if (flag2)
				{
					Form1.WriteLine(1, "Hoàn thành tải và chế tạo các vật phẩm----Không có dữ liệu vật phẩm được chế tạo");
				}
				else
				{
					World.CheDuocVatPhamDanhSach.Clear();
					for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
					{
						X_Che_Duoc_Vat_Pham_Loai x_Che_Duoc_Vat_Pham_Loai = new X_Che_Duoc_Vat_Pham_Loai();
						try
						{
							x_Che_Duoc_Vat_Pham_Loai.VatPham_ID = (int)dbtoDataTable.Rows[i]["VatPham_ID"];
							x_Che_Duoc_Vat_Pham_Loai.VatPhamTen = dbtoDataTable.Rows[i]["VatPhamTen"].ToString();
							x_Che_Duoc_Vat_Pham_Loai.VatPhamSoLuong = (int)dbtoDataTable.Rows[i]["VatPhamSoLuong"];
							string text = dbtoDataTable.Rows[i]["CanVatPham"].ToString();
							x_Che_Duoc_Vat_Pham_Loai.CanVatPham = JsonConvert.DeserializeObject<List<X_Che_Duoc_Can_Vat_Pham_Loai>>(text);
							bool flag3 = !World.CheDuocVatPhamDanhSach.ContainsKey(x_Che_Duoc_Vat_Pham_Loai.VatPham_ID);
							if (flag3)
							{
								World.CheDuocVatPhamDanhSach.Add(x_Che_Duoc_Vat_Pham_Loai.VatPham_ID, x_Che_Duoc_Vat_Pham_Loai);
							}
						}
						catch (Exception ex)
						{
							Form1.WriteLine(1, string.Concat(new object[] { "Đang tải các mặt hàng dược phẩm lỗi", x_Che_Duoc_Vat_Pham_Loai.VatPham_ID, "  ", ex.Message }));
						}
					}
					Form1.WriteLine(2, "Tải dữ liệu các mặt hàng dược phẩm hoàn thành " + dbtoDataTable.Rows.Count.ToString());
				}
			}
		}

		// Token: 0x060013DA RID: 5082 RVA: 0x001D0078 File Offset: 0x001CE278
		public static void SetItem_CoolDown()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT * FROM TBL_ItemCoolDown", new object[0]), "PublicDb");
			bool flag = dbtoDataTable != null;
			if (flag)
			{
				bool flag2 = dbtoDataTable.Rows.Count == 0;
				if (flag2)
				{
					Form1.WriteLine(1, "TBL_ItemCoolDown không có dữ liệu");
				}
				else
				{
					World.List_ItemCoolDown.Clear();
					for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
					{
						World.List_ItemCoolDown = new Dictionary<int, int>();
						try
						{
							int num = int.Parse(dbtoDataTable.Rows[i]["FLD_PID"].ToString());
							int num2 = int.Parse(dbtoDataTable.Rows[i]["FLD_TIME"].ToString());
							World.List_ItemCoolDown.Add(num, num2);
						}
						catch (Exception ex)
						{
							Form1.WriteLine(1, string.Concat(new object[] { "TBL_ItemCoolDown Error : ", i, "  ", ex.Message }));
						}
					}
					Form1.WriteLine(2, "Tải dữ liệu TBL_ItemCoolDown hoàn thành " + dbtoDataTable.Rows.Count.ToString());
					foreach (Players players in World.allConnectedChars.Values)
					{
						players.UpdateMartialArtsCool();
					}
				}
			}
		}

		// Token: 0x060013DB RID: 5083 RVA: 0x001D0220 File Offset: 0x001CE420
		public static void Set_GiftCodeRewards()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT * FROM TBL_GIFTCODE_REWARDS", new object[0]), "GameServer");
			bool flag = dbtoDataTable != null;
			if (flag)
			{
				bool flag2 = dbtoDataTable.Rows.Count == 0;
				if (flag2)
				{
					Form1.WriteLine(1, "TBL_GIFTCODE_REWARDS không có dữ liệu");
				}
				else
				{
					World.List_GiftCode_Rewards.Clear();
					for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
					{
						try
						{
							GiftCodeRewardsClass giftCodeRewardsClass = new GiftCodeRewardsClass();
							giftCodeRewardsClass.ID = int.Parse(dbtoDataTable.Rows[i]["ID"].ToString());
							giftCodeRewardsClass.FLD_NAME = dbtoDataTable.Rows[i]["FLD_NAME"].ToString();
							giftCodeRewardsClass.FLD_TYPE = int.Parse(dbtoDataTable.Rows[i]["FLD_TYPE"].ToString());
							giftCodeRewardsClass.FLD_GOLD = (long)int.Parse(dbtoDataTable.Rows[i]["FLD_GOLD"].ToString());
							giftCodeRewardsClass.FLD_WUXUN = int.Parse(dbtoDataTable.Rows[i]["FLD_WUXUN"].ToString());
							giftCodeRewardsClass.FLD_VOHOANG = int.Parse(dbtoDataTable.Rows[i]["FLD_VOHOANG"].ToString());
							giftCodeRewardsClass.FLD_CASH = int.Parse(dbtoDataTable.Rows[i]["FLD_CASH"].ToString());
							giftCodeRewardsClass.FLD_ITEM = dbtoDataTable.Rows[i]["FLD_ITEM"].ToString();
							World.List_GiftCode_Rewards.Add(giftCodeRewardsClass.FLD_TYPE, giftCodeRewardsClass);
						}
						catch (Exception ex)
						{
							Form1.WriteLine(1, string.Concat(new object[] { "TBL_GIFTCODE_REWARDS Error : ", i, "  ", ex.Message }));
						}
					}
					Form1.WriteLine(2, "Tải dữ liệu TBL_GIFTCODE_REWARDS hoàn thành " + dbtoDataTable.Rows.Count.ToString());
				}
			}
		}

		// Token: 0x060013DC RID: 5084 RVA: 0x001D0480 File Offset: 0x001CE680
		public static void Set_MagicQigong()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT * FROM TBL_ListMagicQigong", new object[0]), "PublicDb");
			bool flag = dbtoDataTable != null;
			if (flag)
			{
				bool flag2 = dbtoDataTable.Rows.Count == 0;
				if (flag2)
				{
					Form1.WriteLine(1, "TBL_ListMagicQigong không có dữ liệu");
				}
				else
				{
					World.List_MagicQigong.Clear();
					for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
					{
						try
						{
							MagicQigongClass magicQigongClass = new MagicQigongClass();
							magicQigongClass.ID = int.Parse(dbtoDataTable.Rows[i]["ID"].ToString());
							magicQigongClass.FLD_MAGIC = (int)dbtoDataTable.Rows[i]["FLD_MAGIC"];
							Form1.WriteLine(1, "FLD_MAGIC : " + magicQigongClass.FLD_MAGIC.ToString());
							magicQigongClass.FLD_NAME = dbtoDataTable.Rows[i]["FLD_NAME"].ToString();
							magicQigongClass.Shop_PP = int.Parse(dbtoDataTable.Rows[i]["Shop_PP"].ToString());
							magicQigongClass.Drop_PP = int.Parse(dbtoDataTable.Rows[i]["Drop_PP"].ToString());
							magicQigongClass.DungChung_QigongID = dbtoDataTable.Rows[i]["DungChung_QigongID"].ToString();
							magicQigongClass.QigongID = int.Parse(dbtoDataTable.Rows[i]["QigongID"].ToString());
							magicQigongClass.DonVi = int.Parse(dbtoDataTable.Rows[i]["DonVi"].ToString());
							World.List_MagicQigong.Add(magicQigongClass.FLD_MAGIC, magicQigongClass);
						}
						catch (Exception ex)
						{
							Form1.WriteLine(1, string.Concat(new object[] { "TBL_ListMagicQigong Error : ", i, "  ", ex.Message }));
						}
					}
					Form1.WriteLine(2, "Tải dữ liệu TBL_ListMagicQigong hoàn thành " + dbtoDataTable.Rows.Count.ToString());
				}
			}
		}

		// Token: 0x060013DD RID: 5085 RVA: 0x001D06FC File Offset: 0x001CE8FC
		[SecureMethod]
		public void SetMobile()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT  *  FROM  TBL_XWWL_MAP  WHERE  (X  IS  NOT  NULL)", new object[0]), "PublicDb");
			bool flag = dbtoDataTable != null;
			if (flag)
			{
				bool flag2 = dbtoDataTable.Rows.Count == 0;
				if (flag2)
				{
					Form1.WriteLine(2, "Lỗi khi tải thiết bị di động tùy chỉnh----Không có dữ liệu di động");
				}
				else
				{
					World.DiDong.Clear();
					for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
					{
						World.DiDong.Add(new X_Toa_Do_Class
						{
							Rxjh_name = dbtoDataTable.Rows[i]["FLD_NAME"].ToString(),
							Rxjh_Map = (int)dbtoDataTable.Rows[i]["FLD_MID"],
							Rxjh_X = float.Parse(dbtoDataTable.Rows[i]["X"].ToString()),
							Rxjh_Y = float.Parse(dbtoDataTable.Rows[i]["Y"].ToString()),
							Rxjh_Z = 15f
						});
					}
					Form1.WriteLine(2, "Tải dữ liệu di động tùy chỉnh đã hoàn thành " + dbtoDataTable.Rows.Count.ToString());
				}
				dbtoDataTable.Dispose();
			}
			DataTable dbtoDataTable2 = DBA.GetDBToDataTable(string.Format("SELECT  FLD_MID,FLD_NAME  FROM  TBL_XWWL_MAP", new object[0]), "PublicDb");
			bool flag3 = dbtoDataTable2 != null;
			if (flag3)
			{
				bool flag4 = dbtoDataTable2.Rows.Count == 0;
				if (flag4)
				{
					Form1.WriteLine(2, "Lỗi khi tải thiết bị di động tùy chỉnh----Không có dữ liệu di động");
				}
				else
				{
					World.Maplist.Clear();
					for (int j = 0; j < dbtoDataTable2.Rows.Count; j++)
					{
						int num = (int)dbtoDataTable2.Rows[j]["FLD_MID"];
						bool flag5 = !World.Maplist.ContainsKey(num);
						if (flag5)
						{
							World.Maplist.Add(num, dbtoDataTable2.Rows[j]["FLD_NAME"].ToString());
						}
					}
				}
				dbtoDataTable2.Dispose();
			}
		}

		// Token: 0x060013DE RID: 5086 RVA: 0x001D0950 File Offset: 0x001CEB50
		[SecureMethod]
		public void SetLever()
		{
			World.lever.Clear();
			World.SetExpForLevel();
			bool flag = World.Set_Exp_New == 1;
			if (flag)
			{
				World.lever.Add(0, 100.0);
				using (Dictionary<int, ExpForLevelClass>.ValueCollection.Enumerator enumerator = World.List_Level.Values.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						ExpForLevelClass expForLevelClass = enumerator.Current;
						bool flag2 = expForLevelClass.FLD_LEVEL > 0;
						if (flag2)
						{
							int fld_LEVEL = expForLevelClass.FLD_LEVEL;
							long fld_EXP = expForLevelClass.FLD_EXP;
							World.lever.Add(expForLevelClass.FLD_LEVEL, World.lever[fld_LEVEL - 1] + (double)expForLevelClass.FLD_EXP);
						}
					}
					goto IL_10B;
				}
			}
			foreach (ExpForLevelClass expForLevelClass2 in World.List_Level.Values)
			{
				World.lever.Add(expForLevelClass2.FLD_LEVEL, (double)expForLevelClass2.FLD_EXP);
			}
			IL_10B:
			Form1.WriteLine(2, "Tải dữ liệu bảng kinh nghiệm hoàn thành");
		}

		// Token: 0x060013DF RID: 5087 RVA: 0x001D0A94 File Offset: 0x001CEC94
		public static void SetGuildLevel()
		{
			try
			{
				World.Guild_lever.Clear();
				string[] array = World.Set_CongHien_MoiCapDoBangPhai.Split(new char[] { ';' });
				for (int i = 0; i < array.Length; i++)
				{
					string[] array2 = array[i].Split(new char[] { ',' });
					World.Guild_lever.Add(int.Parse(array2[0]), (double)int.Parse(array2[1]));
				}
				Form1.WriteLine(2, "Tải dữ liệu Guild Level hoàn thành");
			}
			catch
			{
				Form1.WriteLine(2, "Tải dữ liệu Guild Level phạm sai lầm");
			}
		}

		// Token: 0x060013E0 RID: 5088 RVA: 0x001D0B38 File Offset: 0x001CED38
		public static void SetExpForLevel()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT  *  FROM  TBL_ExpForLevel", new object[0]), "PublicDb");
			bool flag = dbtoDataTable != null;
			if (flag)
			{
				bool flag2 = dbtoDataTable.Rows.Count == 0;
				if (flag2)
				{
					Form1.WriteLine(2, "Lỗi khi tải TBL_ExpForLevel----Không có dữ liệu di động");
				}
				else
				{
					World.List_Level.Clear();
					for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
					{
						ExpForLevelClass expForLevelClass = new ExpForLevelClass();
						expForLevelClass.ID = (int)dbtoDataTable.Rows[i]["ID"];
						expForLevelClass.FLD_LEVEL = (int)dbtoDataTable.Rows[i]["FLD_LEVEL"];
						expForLevelClass.FLD_EXP = long.Parse(dbtoDataTable.Rows[i]["FLD_EXP"].ToString());
						bool flag3 = World.ServerName_SourceCode == "YULGANGRUBY";
						if (flag3)
						{
							expForLevelClass.FLD_EXP_PER_MINUTE = long.Parse(dbtoDataTable.Rows[i]["FLD_EXP_PER_MINUTE"].ToString());
						}
						World.List_Level.Add(expForLevelClass.FLD_LEVEL, expForLevelClass);
					}
					Form1.WriteLine(2, "Tải dữ liệu TBL_ExpForLevel đã hoàn thành " + dbtoDataTable.Rows.Count.ToString());
				}
				dbtoDataTable.Dispose();
			}
		}

		// Token: 0x060013E1 RID: 5089 RVA: 0x001D0CB8 File Offset: 0x001CEEB8
		[SecureMethod]
		public void SetMover()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT  *  FROM  TBL_XWWL_VOME", new object[0]), "PublicDb");
			bool flag = dbtoDataTable != null;
			if (flag)
			{
				bool flag2 = dbtoDataTable.Rows.Count == 0;
				if (flag2)
				{
					Form1.WriteLine(2, "Lỗi khi tải di chuyển----Không có dữ liệu di động");
				}
				else
				{
					World.Mover.Clear();
					for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
					{
						World.Mover.Add(new MoveClass
						{
							MAP = (int)dbtoDataTable.Rows[i]["MAP"],
							X = float.Parse(dbtoDataTable.Rows[i]["X"].ToString()),
							Y = float.Parse(dbtoDataTable.Rows[i]["Y"].ToString()),
							Z = float.Parse(dbtoDataTable.Rows[i]["Z"].ToString()),
							ToMAP = (int)dbtoDataTable.Rows[i]["ToMAP"],
							ToX = float.Parse(dbtoDataTable.Rows[i]["ToX"].ToString()),
							ToY = float.Parse(dbtoDataTable.Rows[i]["ToY"].ToString()),
							ToZ = float.Parse(dbtoDataTable.Rows[i]["ToZ"].ToString())
						});
					}
					Form1.WriteLine(2, "Tải dữ liệu di động đã hoàn thành " + dbtoDataTable.Rows.Count.ToString());
				}
				dbtoDataTable.Dispose();
			}
		}

		// Token: 0x060013E2 RID: 5090 RVA: 0x001D0EB0 File Offset: 0x001CF0B0
		[SecureMethod]
		public void SetKONGFU()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT  *  FROM  TBL_XWWL_KONGFU", new object[0]), "PublicDb");
			bool flag = dbtoDataTable != null;
			if (flag)
			{
				bool flag2 = dbtoDataTable.Rows.Count == 0;
				if (flag2)
				{
					Form1.WriteLine(2, "Lỗi khi tải võ công----Không có dữ liệu võ thuật");
				}
				else
				{
					World.TBL_KONGFU.Clear();
					for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
					{
						X_Vo_Cong_Loai x_Vo_Cong_Loai = new X_Vo_Cong_Loai();
						x_Vo_Cong_Loai.FLD_NAME = dbtoDataTable.Rows[i]["FLD_NAME"].ToString();
						x_Vo_Cong_Loai.FLD_AT = (int)dbtoDataTable.Rows[i]["FLD_AT"];
						x_Vo_Cong_Loai.FLD_EFFERT = (int)dbtoDataTable.Rows[i]["FLD_EFFERT"];
						x_Vo_Cong_Loai.FLD_INDEX = (int)dbtoDataTable.Rows[i]["FLD_INDEX"];
						x_Vo_Cong_Loai.FLD_JOB = (int)dbtoDataTable.Rows[i]["FLD_JOB"];
						x_Vo_Cong_Loai.FLD_JOBLEVEL = (int)dbtoDataTable.Rows[i]["FLD_JOBLEVEL"];
						x_Vo_Cong_Loai.FLD_LEVEL = (int)dbtoDataTable.Rows[i]["FLD_LEVEL"];
						x_Vo_Cong_Loai.FLD_MP = (int)dbtoDataTable.Rows[i]["FLD_MP"];
						x_Vo_Cong_Loai.FLD_NEEDEXP = (int)dbtoDataTable.Rows[i]["FLD_NEEDEXP"];
						x_Vo_Cong_Loai.FLD_PID = (int)dbtoDataTable.Rows[i]["FLD_PID"];
						x_Vo_Cong_Loai.FLD_TYPE = (int)dbtoDataTable.Rows[i]["FLD_TYPE"];
						x_Vo_Cong_Loai.FLD_ZX = (int)dbtoDataTable.Rows[i]["FLD_ZX"];
						x_Vo_Cong_Loai.FLD_CongKichSoLuong = (int)dbtoDataTable.Rows[i]["FLD_CongKichSoLuong"];
						x_Vo_Cong_Loai.FLD_VoCongLoaiHinh = (int)dbtoDataTable.Rows[i]["FLD_VoCongLoaiHinh"];
						x_Vo_Cong_Loai.FLD_MoiCapThemMP = (int)dbtoDataTable.Rows[i]["FLD_MoiCapThemMP"];
						x_Vo_Cong_Loai.FLD_MoiCapThemLichLuyen = (int)dbtoDataTable.Rows[i]["FLD_MoiCapThemLichLuyen"];
						x_Vo_Cong_Loai.FLD_MoiCapNguyHai = dbtoDataTable.Rows[i]["FLD_MoiCapNguyHai"].ToString();
						x_Vo_Cong_Loai.FLD_MoiCapThemNguyHai = (int)dbtoDataTable.Rows[i]["FLD_MoiCapThemNguyHai"];
						x_Vo_Cong_Loai.FLD_MoiCapVoCongDiemSo = (int)dbtoDataTable.Rows[i]["FLD_MoiCapVoCongDiemSo"];
						x_Vo_Cong_Loai.FLD_TIME = (int)dbtoDataTable.Rows[i]["FLD_TIME"];
						x_Vo_Cong_Loai.FLD_DEATHTIME = (int)dbtoDataTable.Rows[i]["FLD_DEATHTIME"];
						x_Vo_Cong_Loai.FLD_CDTIME = (int)dbtoDataTable.Rows[i]["FLD_CDTIME"];
						x_Vo_Cong_Loai.FLD_VoCongToiCaoDangCap = (int)dbtoDataTable.Rows[i]["FLD_VoCongToiCaoDangCap"];
						x_Vo_Cong_Loai.FLD_MoiCapThemTuLuyenDangCap = (int)dbtoDataTable.Rows[i]["FLD_MoiCapThemTuLuyenDangCap"];
						x_Vo_Cong_Loai.Time_Animation = (int)dbtoDataTable.Rows[i]["Time_Animation"];
						World.TBL_KONGFU.Add(x_Vo_Cong_Loai.FLD_PID, x_Vo_Cong_Loai);
					}
					Form1.WriteLine(2, "Tải dữ liệu võ công hoàn thành " + dbtoDataTable.Rows.Count.ToString());
				}
				dbtoDataTable.Dispose();
			}
		}

		// Token: 0x060013E3 RID: 5091 RVA: 0x001D12F0 File Offset: 0x001CF4F0
		[SecureMethod]
		public static BbgSellClass QueryBachBaoCacItems(int int_0)
		{
			foreach (BbgSellClass bbgSellClass in World.BachBaoCac_SoLieu.Values)
			{
				bool flag = bbgSellClass.PID == int_0;
				if (flag)
				{
					return bbgSellClass;
				}
			}
			return null;
		}

		// Token: 0x060013E4 RID: 5092 RVA: 0x001D135C File Offset: 0x001CF55C
		[SecureMethod]
		public void SetBbgItem()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT * FROM ITEMSELL", new object[0]), "BBG");
			bool flag = dbtoDataTable != null;
			if (flag)
			{
				bool flag2 = dbtoDataTable.Rows.Count == 0;
				if (flag2)
				{
					Form1.WriteLine(1, "Đang tải các mặt hàng Baibaoge----Không có dữ liệu Baibaoge");
				}
				else
				{
					int num = 0;
					try
					{
						World.BachBaoCat_ThuocTinhVatPhamClassList.Clear();
						for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
						{
							X_Bach_Bao_Cac_Loai x_Bach_Bao_Cac_Loai = new X_Bach_Bao_Cac_Loai();
							x_Bach_Bao_Cac_Loai.PID = (int)dbtoDataTable.Rows[i]["FLD_PID"];
							x_Bach_Bao_Cac_Loai.MaSo = (int)dbtoDataTable.Rows[i]["ID"];
							num = (int)dbtoDataTable.Rows[i]["FLD_PID"];
							x_Bach_Bao_Cac_Loai.NAME = dbtoDataTable.Rows[i]["FLD_NAME"].ToString();
							x_Bach_Bao_Cac_Loai.PRICE = int.Parse(dbtoDataTable.Rows[i]["FLD_PRICE"].ToString());
							x_Bach_Bao_Cac_Loai.DESC = dbtoDataTable.Rows[i]["FLD_DESC"].ToString();
							x_Bach_Bao_Cac_Loai.TYPE = (int)dbtoDataTable.Rows[i]["FLD_TYPE"];
							x_Bach_Bao_Cac_Loai.RETURN = (int)dbtoDataTable.Rows[i]["FLD_RETURN"];
							x_Bach_Bao_Cac_Loai.NUMBER = (int)dbtoDataTable.Rows[i]["FLD_NUMBER"];
							x_Bach_Bao_Cac_Loai.MAGIC0 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC1"];
							x_Bach_Bao_Cac_Loai.MAGIC1 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC2"];
							x_Bach_Bao_Cac_Loai.MAGIC2 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC3"];
							x_Bach_Bao_Cac_Loai.MAGIC3 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC4"];
							x_Bach_Bao_Cac_Loai.MAGIC4 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC5"];
							x_Bach_Bao_Cac_Loai.ThucTinh = (int)dbtoDataTable.Rows[i]["FLD_SoCapPhuHon"];
							x_Bach_Bao_Cac_Loai.TrungCapHon = (int)dbtoDataTable.Rows[i]["FLD_TrungCapPhuHon"];
							x_Bach_Bao_Cac_Loai.TienHoa = (int)dbtoDataTable.Rows[i]["FLD_TienHoa"];
							x_Bach_Bao_Cac_Loai.KhoaLai = (int)dbtoDataTable.Rows[i]["FLD_PhaiChangKhoaLai"];
							x_Bach_Bao_Cac_Loai.NgaySuDung = (int)dbtoDataTable.Rows[i]["FLD_DAYS"];
							World.BachBaoCat_ThuocTinhVatPhamClassList.Add(x_Bach_Bao_Cac_Loai.PID, x_Bach_Bao_Cac_Loai);
							World.BachBaoCat_ThuocTinhVatPhamClassList.Add(x_Bach_Bao_Cac_Loai.MaSo, x_Bach_Bao_Cac_Loai);
						}
						Form1.WriteLine(2, "Tải dữ liệu Bách Bảo Các hoàn thành " + dbtoDataTable.Rows.Count.ToString());
					}
					catch
					{
						Form1.WriteLine(1, "Tải dữ liệu Bách Bảo Các Error " + num.ToString());
					}
				}
				dbtoDataTable.Dispose();
			}
		}

		// Token: 0x060013E5 RID: 5093 RVA: 0x001D1720 File Offset: 0x001CF920
		public void setShopWorldBoss()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT * FROM ShopWorldBoss", new object[0]), "BBG");
			bool flag = dbtoDataTable != null;
			if (flag)
			{
				bool flag2 = dbtoDataTable.Rows.Count == 0;
				if (flag2)
				{
					Form1.WriteLine(1, "Đang tải các mặt hàng ShopWorldBoss----Không có dữ liệu ShopWorldBoss");
				}
				else
				{
					int num = 0;
					try
					{
						World.List_ShopWorldBoss.Clear();
						for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
						{
							X_Bach_Bao_Cac_Loai x_Bach_Bao_Cac_Loai = new X_Bach_Bao_Cac_Loai();
							x_Bach_Bao_Cac_Loai.PID = (int)dbtoDataTable.Rows[i]["FLD_PID"];
							x_Bach_Bao_Cac_Loai.MaSo = (int)dbtoDataTable.Rows[i]["ID"];
							num = (int)dbtoDataTable.Rows[i]["FLD_PID"];
							x_Bach_Bao_Cac_Loai.NAME = dbtoDataTable.Rows[i]["FLD_NAME"].ToString();
							x_Bach_Bao_Cac_Loai.PRICE = int.Parse(dbtoDataTable.Rows[i]["FLD_PRICE"].ToString());
							x_Bach_Bao_Cac_Loai.DESC = dbtoDataTable.Rows[i]["FLD_DESC"].ToString();
							x_Bach_Bao_Cac_Loai.TYPE = (int)dbtoDataTable.Rows[i]["FLD_TYPE"];
							x_Bach_Bao_Cac_Loai.RETURN = (int)dbtoDataTable.Rows[i]["FLD_RETURN"];
							x_Bach_Bao_Cac_Loai.NUMBER = (int)dbtoDataTable.Rows[i]["FLD_NUMBER"];
							x_Bach_Bao_Cac_Loai.MAGIC0 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC1"];
							x_Bach_Bao_Cac_Loai.MAGIC1 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC2"];
							x_Bach_Bao_Cac_Loai.MAGIC2 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC3"];
							x_Bach_Bao_Cac_Loai.MAGIC3 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC4"];
							x_Bach_Bao_Cac_Loai.MAGIC4 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC5"];
							x_Bach_Bao_Cac_Loai.ThucTinh = (int)dbtoDataTable.Rows[i]["FLD_SoCapPhuHon"];
							x_Bach_Bao_Cac_Loai.TrungCapHon = (int)dbtoDataTable.Rows[i]["FLD_TrungCapPhuHon"];
							x_Bach_Bao_Cac_Loai.TienHoa = (int)dbtoDataTable.Rows[i]["FLD_TienHoa"];
							x_Bach_Bao_Cac_Loai.KhoaLai = (int)dbtoDataTable.Rows[i]["FLD_PhaiChangKhoaLai"];
							x_Bach_Bao_Cac_Loai.NgaySuDung = (int)dbtoDataTable.Rows[i]["FLD_DAYS"];
							World.List_ShopWorldBoss.Add(x_Bach_Bao_Cac_Loai.MaSo, x_Bach_Bao_Cac_Loai);
						}
						Form1.WriteLine(2, "Tải dữ liệu ShopWorldBoss hoàn thành " + dbtoDataTable.Rows.Count.ToString());
					}
					catch
					{
						Form1.WriteLine(1, "Tải dữ liệu ShopWorldBoss Error " + num.ToString());
					}
				}
				dbtoDataTable.Dispose();
			}
		}

		// Token: 0x060013E6 RID: 5094 RVA: 0x001D1AD0 File Offset: 0x001CFCD0
		public static void SetTrangBiBonus()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT * FROM TBL_SetTrangBi_Bonus ORDER BY FLD_SetGroup DESC, FLD_SetCount DESC", new object[0]), "PublicDb");
			bool flag = dbtoDataTable != null;
			if (flag)
			{
				bool flag2 = dbtoDataTable.Rows.Count == 0;
				if (flag2)
				{
					Form1.WriteLine(1, "Đang tải TBL_SetTrangBi_Bonus----Không có dữ liệu");
				}
				else
				{
					World.List_SetTrangBi.Clear();
					for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
					{
						SetTrangBi_BonusClass setTrangBi_BonusClass = new SetTrangBi_BonusClass();
						setTrangBi_BonusClass.ID = (int)dbtoDataTable.Rows[i]["ID"];
						setTrangBi_BonusClass.FLD_SetName = dbtoDataTable.Rows[i]["FLD_SetName"].ToString();
						setTrangBi_BonusClass.FLD_SetGroup = dbtoDataTable.Rows[i]["FLD_SetGroup"].ToString();
						setTrangBi_BonusClass.FLD_SetCount = (int)dbtoDataTable.Rows[i]["FLD_SetCount"];
						setTrangBi_BonusClass.FLD_BonusATK = (int)dbtoDataTable.Rows[i]["FLD_BonusATK"];
						setTrangBi_BonusClass.FLD_BonusDEF = (int)dbtoDataTable.Rows[i]["FLD_BonusDEF"];
						setTrangBi_BonusClass.FLD_BonusCLVC = (int)dbtoDataTable.Rows[i]["FLD_BonusCLVC"];
						setTrangBi_BonusClass.FLD_BonusULPT = (int)dbtoDataTable.Rows[i]["FLD_BonusULPT"];
						setTrangBi_BonusClass.FLD_BonusHP = (int)dbtoDataTable.Rows[i]["FLD_BonusHP"];
						setTrangBi_BonusClass.FLD_BonusMP = (int)dbtoDataTable.Rows[i]["FLD_BonusMP"];
						setTrangBi_BonusClass.FLD_BonusCX = (int)dbtoDataTable.Rows[i]["FLD_BonusCX"];
						setTrangBi_BonusClass.FLD_BonusNT = (int)dbtoDataTable.Rows[i]["FLD_BonusNT"];
						World.List_SetTrangBi.Add(setTrangBi_BonusClass.ID, setTrangBi_BonusClass);
					}
					Form1.WriteLine(2, "Tải dữ liệu TBL_SetTrangBi_Bonus hoàn thành " + dbtoDataTable.Rows.Count.ToString());
				}
				dbtoDataTable.Dispose();
			}
		}

		// Token: 0x060013E7 RID: 5095 RVA: 0x001D1D48 File Offset: 0x001CFF48
		public void SetGiftShopItem()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT * FROM TBL_GiftShop", new object[0]), "BBG");
			bool flag = dbtoDataTable != null;
			if (flag)
			{
				bool flag2 = dbtoDataTable.Rows.Count == 0;
				if (flag2)
				{
					Form1.WriteLine(1, "Đang tải các mặt hàng TBL_GiftShop----Không có dữ liệu TBL_GiftShop");
				}
				else
				{
					int num = 0;
					try
					{
						World.List_GiftShop.Clear();
						for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
						{
							X_Bach_Bao_Cac_Loai x_Bach_Bao_Cac_Loai = new X_Bach_Bao_Cac_Loai();
							x_Bach_Bao_Cac_Loai.PID = (int)dbtoDataTable.Rows[i]["FLD_PID"];
							x_Bach_Bao_Cac_Loai.MaSo = (int)dbtoDataTable.Rows[i]["ID"];
							num = (int)dbtoDataTable.Rows[i]["FLD_PID"];
							x_Bach_Bao_Cac_Loai.NAME = dbtoDataTable.Rows[i]["FLD_NAME"].ToString();
							x_Bach_Bao_Cac_Loai.PRICE = int.Parse(dbtoDataTable.Rows[i]["FLD_PRICE"].ToString());
							x_Bach_Bao_Cac_Loai.DESC = dbtoDataTable.Rows[i]["FLD_DESC"].ToString();
							x_Bach_Bao_Cac_Loai.TYPE = (int)dbtoDataTable.Rows[i]["FLD_TYPE"];
							x_Bach_Bao_Cac_Loai.RETURN = (int)dbtoDataTable.Rows[i]["FLD_RETURN"];
							x_Bach_Bao_Cac_Loai.NUMBER = (int)dbtoDataTable.Rows[i]["FLD_NUMBER"];
							x_Bach_Bao_Cac_Loai.MAGIC0 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC1"];
							x_Bach_Bao_Cac_Loai.MAGIC1 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC2"];
							x_Bach_Bao_Cac_Loai.MAGIC2 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC3"];
							x_Bach_Bao_Cac_Loai.MAGIC3 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC4"];
							x_Bach_Bao_Cac_Loai.MAGIC4 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC5"];
							x_Bach_Bao_Cac_Loai.ThucTinh = (int)dbtoDataTable.Rows[i]["FLD_SoCapPhuHon"];
							x_Bach_Bao_Cac_Loai.TrungCapHon = (int)dbtoDataTable.Rows[i]["FLD_TrungCapPhuHon"];
							x_Bach_Bao_Cac_Loai.TienHoa = (int)dbtoDataTable.Rows[i]["FLD_TienHoa"];
							x_Bach_Bao_Cac_Loai.KhoaLai = (int)dbtoDataTable.Rows[i]["FLD_PhaiChangKhoaLai"];
							x_Bach_Bao_Cac_Loai.NgaySuDung = (int)dbtoDataTable.Rows[i]["FLD_DAYS"];
							World.List_GiftShop.Add(x_Bach_Bao_Cac_Loai.MaSo, x_Bach_Bao_Cac_Loai);
						}
						Form1.WriteLine(2, "Tải dữ liệu TBL_GiftShop hoàn thành " + dbtoDataTable.Rows.Count.ToString());
					}
					catch
					{
						Form1.WriteLine(1, "Tải dữ liệu TBL_GiftShop Error " + num.ToString());
					}
				}
				dbtoDataTable.Dispose();
			}
		}

		// Token: 0x060013E8 RID: 5096 RVA: 0x001D20F8 File Offset: 0x001D02F8
		public static void SetBuffTanThu()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT * FROM TBL_Buff_TanThu", new object[0]), "PublicDb");
			bool flag = dbtoDataTable != null;
			if (flag)
			{
				bool flag2 = dbtoDataTable.Rows.Count == 0;
				if (flag2)
				{
					Form1.WriteLine(1, "Đang tải TBL_Buff_TanThu----Không có dữ liệu");
				}
				else
				{
					World.List_BuffTanThu.Clear();
					for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
					{
						BuffTanThuClass buffTanThuClass = new BuffTanThuClass();
						buffTanThuClass.ID = (int)dbtoDataTable.Rows[i]["ID"];
						buffTanThuClass.Buff_ItemID = (int)dbtoDataTable.Rows[i]["Buff_ItemID"];
						buffTanThuClass.Buff_Name = dbtoDataTable.Rows[i]["Buff_Name"].ToString();
						buffTanThuClass.Buff_Level = (int)dbtoDataTable.Rows[i]["Buff_Level"];
						buffTanThuClass.Buff_LevelX = (int)dbtoDataTable.Rows[i]["Buff_LevelX"];
						buffTanThuClass.Buff_TrungSinh = (int)dbtoDataTable.Rows[i]["Buff_TrungSinh"];
						buffTanThuClass.Buff_Exp = (int)dbtoDataTable.Rows[i]["Buff_Exp"];
						World.List_BuffTanThu.Add(buffTanThuClass.ID, buffTanThuClass);
					}
					Form1.WriteLine(2, "Tải dữ liệu TBL_Buff_TanThu hoàn thành " + dbtoDataTable.Rows.Count.ToString());
				}
				dbtoDataTable.Dispose();
			}
		}

		// Token: 0x060013E9 RID: 5097 RVA: 0x001D22C0 File Offset: 0x001D04C0
		public static void SetShopBangHoi()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT * FROM ShopBangHoi", new object[0]), "BBG");
			bool flag = dbtoDataTable != null;
			if (flag)
			{
				bool flag2 = dbtoDataTable.Rows.Count == 0;
				if (flag2)
				{
					Form1.WriteLine(1, "Đang tải các mặt hàng ShopEvent----Không có dữ liệu ShopBangHoi");
				}
				else
				{
					World.List_ShopBangHoi.Clear();
					for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
					{
						X_ShopBangHoi_Class x_ShopBangHoi_Class = new X_ShopBangHoi_Class();
						x_ShopBangHoi_Class.MaSo = (int)dbtoDataTable.Rows[i]["ID"];
						x_ShopBangHoi_Class.PID = (int)dbtoDataTable.Rows[i]["FLD_PID"];
						x_ShopBangHoi_Class.NAME = dbtoDataTable.Rows[i]["FLD_NAME"].ToString();
						x_ShopBangHoi_Class.PRICE = (int)dbtoDataTable.Rows[i]["FLD_PRICE"];
						x_ShopBangHoi_Class.DESC = dbtoDataTable.Rows[i]["FLD_DESC"].ToString();
						x_ShopBangHoi_Class.TYPE = (int)dbtoDataTable.Rows[i]["FLD_TYPE"];
						x_ShopBangHoi_Class.RETURN = (int)dbtoDataTable.Rows[i]["FLD_RETURN"];
						x_ShopBangHoi_Class.NUMBER = (int)dbtoDataTable.Rows[i]["FLD_NUMBER"];
						x_ShopBangHoi_Class.MAGIC0 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC1"];
						x_ShopBangHoi_Class.MAGIC1 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC2"];
						x_ShopBangHoi_Class.MAGIC2 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC3"];
						x_ShopBangHoi_Class.MAGIC3 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC4"];
						x_ShopBangHoi_Class.MAGIC4 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC5"];
						x_ShopBangHoi_Class.ThucTinh = (int)dbtoDataTable.Rows[i]["FLD_SoCapPhuHon"];
						x_ShopBangHoi_Class.TrungCapHon = (int)dbtoDataTable.Rows[i]["FLD_TrungCapPhuHon"];
						x_ShopBangHoi_Class.TienHoa = (int)dbtoDataTable.Rows[i]["FLD_TienHoa"];
						x_ShopBangHoi_Class.KhoaLai = (int)dbtoDataTable.Rows[i]["FLD_PhaiChangKhoaLai"];
						x_ShopBangHoi_Class.NgaySuDung = (int)dbtoDataTable.Rows[i]["FLD_DAYS"];
						x_ShopBangHoi_Class.Guild_Level = (int)dbtoDataTable.Rows[i]["FLD_GuildLevel"];
						World.List_ShopBangHoi.Add(x_ShopBangHoi_Class.MaSo, x_ShopBangHoi_Class);
					}
					Form1.WriteLine(2, "Tải dữ liệu ShopBangHoi hoàn thành " + dbtoDataTable.Rows.Count.ToString());
				}
				dbtoDataTable.Dispose();
			}
		}

		// Token: 0x060013EA RID: 5098 RVA: 0x001D261C File Offset: 0x001D081C
		public static void SetShopEvent()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT * FROM ShopEvent", new object[0]), "BBG");
			bool flag = dbtoDataTable != null;
			if (flag)
			{
				bool flag2 = dbtoDataTable.Rows.Count == 0;
				if (flag2)
				{
					Form1.WriteLine(1, "Đang tải các mặt hàng ShopEvent----Không có dữ liệu ShopEvent");
				}
				else
				{
					World.List_VatPham_ShopEvent.Clear();
					for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
					{
						X_Shop_Event_Class x_Shop_Event_Class = new X_Shop_Event_Class();
						x_Shop_Event_Class.MaSo = (int)dbtoDataTable.Rows[i]["ID"];
						x_Shop_Event_Class.PID = (int)dbtoDataTable.Rows[i]["FLD_PID"];
						x_Shop_Event_Class.NAME = dbtoDataTable.Rows[i]["FLD_NAME"].ToString();
						x_Shop_Event_Class.PRICE = (int)dbtoDataTable.Rows[i]["FLD_PRICE"];
						x_Shop_Event_Class.DESC = dbtoDataTable.Rows[i]["FLD_DESC"].ToString();
						x_Shop_Event_Class.TYPE = (int)dbtoDataTable.Rows[i]["FLD_TYPE"];
						x_Shop_Event_Class.RETURN = (int)dbtoDataTable.Rows[i]["FLD_RETURN"];
						x_Shop_Event_Class.NUMBER = (int)dbtoDataTable.Rows[i]["FLD_NUMBER"];
						x_Shop_Event_Class.MAGIC0 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC1"];
						x_Shop_Event_Class.MAGIC1 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC2"];
						x_Shop_Event_Class.MAGIC2 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC3"];
						x_Shop_Event_Class.MAGIC3 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC4"];
						x_Shop_Event_Class.MAGIC4 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC5"];
						x_Shop_Event_Class.ThucTinh = (int)dbtoDataTable.Rows[i]["FLD_SoCapPhuHon"];
						x_Shop_Event_Class.TrungCapHon = (int)dbtoDataTable.Rows[i]["FLD_TrungCapPhuHon"];
						x_Shop_Event_Class.TienHoa = (int)dbtoDataTable.Rows[i]["FLD_TienHoa"];
						x_Shop_Event_Class.KhoaLai = (int)dbtoDataTable.Rows[i]["FLD_PhaiChangKhoaLai"];
						x_Shop_Event_Class.NgaySuDung = (int)dbtoDataTable.Rows[i]["FLD_DAYS"];
						World.List_VatPham_ShopEvent.Add(x_Shop_Event_Class.MaSo, x_Shop_Event_Class);
					}
					Form1.WriteLine(2, "Tải dữ liệu ShopEvent hoàn thành " + dbtoDataTable.Rows.Count.ToString());
				}
				dbtoDataTable.Dispose();
			}
		}

		// Token: 0x060013EB RID: 5099 RVA: 0x001D2954 File Offset: 0x001D0B54
		public static void SetShopKNB()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT * FROM ShopKNB", new object[0]), "BBG");
			bool flag = dbtoDataTable != null;
			if (flag)
			{
				bool flag2 = dbtoDataTable.Rows.Count == 0;
				if (flag2)
				{
					Form1.WriteLine(1, "Đang tải các mặt hàng ShopKNB----Không có dữ liệu ShopKNB");
				}
				else
				{
					World.List_VatPham_ShopKNB.Clear();
					for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
					{
						X_Shop_Event_Class x_Shop_Event_Class = new X_Shop_Event_Class();
						x_Shop_Event_Class.MaSo = (int)dbtoDataTable.Rows[i]["ID"];
						x_Shop_Event_Class.PID = (int)dbtoDataTable.Rows[i]["FLD_PID"];
						x_Shop_Event_Class.NAME = dbtoDataTable.Rows[i]["FLD_NAME"].ToString();
						x_Shop_Event_Class.PRICE = (int)dbtoDataTable.Rows[i]["FLD_PRICE"];
						x_Shop_Event_Class.DESC = dbtoDataTable.Rows[i]["FLD_DESC"].ToString();
						x_Shop_Event_Class.TYPE = (int)dbtoDataTable.Rows[i]["FLD_TYPE"];
						x_Shop_Event_Class.RETURN = (int)dbtoDataTable.Rows[i]["FLD_RETURN"];
						x_Shop_Event_Class.NUMBER = (int)dbtoDataTable.Rows[i]["FLD_NUMBER"];
						x_Shop_Event_Class.MAGIC0 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC1"];
						x_Shop_Event_Class.MAGIC1 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC2"];
						x_Shop_Event_Class.MAGIC2 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC3"];
						x_Shop_Event_Class.MAGIC3 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC4"];
						x_Shop_Event_Class.MAGIC4 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC5"];
						x_Shop_Event_Class.ThucTinh = (int)dbtoDataTable.Rows[i]["FLD_SoCapPhuHon"];
						x_Shop_Event_Class.TrungCapHon = (int)dbtoDataTable.Rows[i]["FLD_TrungCapPhuHon"];
						x_Shop_Event_Class.TienHoa = (int)dbtoDataTable.Rows[i]["FLD_TienHoa"];
						x_Shop_Event_Class.KhoaLai = (int)dbtoDataTable.Rows[i]["FLD_PhaiChangKhoaLai"];
						x_Shop_Event_Class.NgaySuDung = (int)dbtoDataTable.Rows[i]["FLD_DAYS"];
						World.List_VatPham_ShopKNB.Add(x_Shop_Event_Class.MaSo, x_Shop_Event_Class);
					}
					Form1.WriteLine(2, "Tải dữ liệu ShopKNB hoàn thành " + dbtoDataTable.Rows.Count.ToString());
				}
				dbtoDataTable.Dispose();
			}
		}

		// Token: 0x060013EC RID: 5100 RVA: 0x001D2C8C File Offset: 0x001D0E8C
		public static void SetShopHoangKim()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT * FROM ShopHoangKim", new object[0]), "BBG");
			bool flag = dbtoDataTable != null;
			if (flag)
			{
				bool flag2 = dbtoDataTable.Rows.Count == 0;
				if (flag2)
				{
					Form1.WriteLine(1, "Đang tải các mặt hàng ShopHoangKim----Không có dữ liệu ShopHoangKim");
				}
				else
				{
					World.List_VatPham_ShopHoangKim.Clear();
					for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
					{
						X_Bach_Bao_Cac_Loai x_Bach_Bao_Cac_Loai = new X_Bach_Bao_Cac_Loai();
						x_Bach_Bao_Cac_Loai.MaSo = (int)dbtoDataTable.Rows[i]["ID"];
						x_Bach_Bao_Cac_Loai.PID = (int)dbtoDataTable.Rows[i]["FLD_PID"];
						x_Bach_Bao_Cac_Loai.NAME = dbtoDataTable.Rows[i]["FLD_NAME"].ToString();
						x_Bach_Bao_Cac_Loai.PRICE = (int)dbtoDataTable.Rows[i]["FLD_PRICE"];
						x_Bach_Bao_Cac_Loai.DESC = dbtoDataTable.Rows[i]["FLD_DESC"].ToString();
						x_Bach_Bao_Cac_Loai.TYPE = (int)dbtoDataTable.Rows[i]["FLD_TYPE"];
						x_Bach_Bao_Cac_Loai.RETURN = (int)dbtoDataTable.Rows[i]["FLD_RETURN"];
						x_Bach_Bao_Cac_Loai.NUMBER = (int)dbtoDataTable.Rows[i]["FLD_NUMBER"];
						x_Bach_Bao_Cac_Loai.MAGIC0 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC1"];
						x_Bach_Bao_Cac_Loai.MAGIC1 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC2"];
						x_Bach_Bao_Cac_Loai.MAGIC2 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC3"];
						x_Bach_Bao_Cac_Loai.MAGIC3 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC4"];
						x_Bach_Bao_Cac_Loai.MAGIC4 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC5"];
						x_Bach_Bao_Cac_Loai.ThucTinh = (int)dbtoDataTable.Rows[i]["FLD_SoCapPhuHon"];
						x_Bach_Bao_Cac_Loai.TrungCapHon = (int)dbtoDataTable.Rows[i]["FLD_TrungCapPhuHon"];
						x_Bach_Bao_Cac_Loai.TienHoa = (int)dbtoDataTable.Rows[i]["FLD_TienHoa"];
						x_Bach_Bao_Cac_Loai.KhoaLai = (int)dbtoDataTable.Rows[i]["FLD_PhaiChangKhoaLai"];
						x_Bach_Bao_Cac_Loai.NgaySuDung = (int)dbtoDataTable.Rows[i]["FLD_DAYS"];
						World.List_VatPham_ShopHoangKim.Add(x_Bach_Bao_Cac_Loai.MaSo, x_Bach_Bao_Cac_Loai);
					}
					Form1.WriteLine(2, "Tải dữ liệu ShopHoangKim hoàn thành " + dbtoDataTable.Rows.Count.ToString());
				}
				dbtoDataTable.Dispose();
			}
		}

		// Token: 0x060013ED RID: 5101 RVA: 0x001D2FC4 File Offset: 0x001D11C4
		public static void SetShopVoHuan()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT * FROM ShopVoHuan", new object[0]), "BBG");
			bool flag = dbtoDataTable != null;
			if (flag)
			{
				bool flag2 = dbtoDataTable.Rows.Count == 0;
				if (flag2)
				{
					Form1.WriteLine(1, "Đang tải các mặt hàng ShopVoHuan----Không có dữ liệu ShopVoHuan");
				}
				else
				{
					World.List_ShopVoHuan.Clear();
					for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
					{
						X_Bach_Bao_Cac_Loai x_Bach_Bao_Cac_Loai = new X_Bach_Bao_Cac_Loai();
						x_Bach_Bao_Cac_Loai.MaSo = (int)dbtoDataTable.Rows[i]["ID"];
						x_Bach_Bao_Cac_Loai.PID = (int)dbtoDataTable.Rows[i]["FLD_PID"];
						x_Bach_Bao_Cac_Loai.NAME = dbtoDataTable.Rows[i]["FLD_NAME"].ToString();
						x_Bach_Bao_Cac_Loai.PRICE = (int)dbtoDataTable.Rows[i]["FLD_PRICE"];
						x_Bach_Bao_Cac_Loai.DESC = dbtoDataTable.Rows[i]["FLD_DESC"].ToString();
						x_Bach_Bao_Cac_Loai.TYPE = (int)dbtoDataTable.Rows[i]["FLD_TYPE"];
						x_Bach_Bao_Cac_Loai.RETURN = (int)dbtoDataTable.Rows[i]["FLD_RETURN"];
						x_Bach_Bao_Cac_Loai.NUMBER = (int)dbtoDataTable.Rows[i]["FLD_NUMBER"];
						x_Bach_Bao_Cac_Loai.MAGIC0 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC1"];
						x_Bach_Bao_Cac_Loai.MAGIC1 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC2"];
						x_Bach_Bao_Cac_Loai.MAGIC2 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC3"];
						x_Bach_Bao_Cac_Loai.MAGIC3 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC4"];
						x_Bach_Bao_Cac_Loai.MAGIC4 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC5"];
						x_Bach_Bao_Cac_Loai.ThucTinh = (int)dbtoDataTable.Rows[i]["FLD_SoCapPhuHon"];
						x_Bach_Bao_Cac_Loai.TrungCapHon = (int)dbtoDataTable.Rows[i]["FLD_TrungCapPhuHon"];
						x_Bach_Bao_Cac_Loai.TienHoa = (int)dbtoDataTable.Rows[i]["FLD_TienHoa"];
						x_Bach_Bao_Cac_Loai.KhoaLai = (int)dbtoDataTable.Rows[i]["FLD_PhaiChangKhoaLai"];
						x_Bach_Bao_Cac_Loai.NgaySuDung = (int)dbtoDataTable.Rows[i]["FLD_DAYS"];
						World.List_ShopVoHuan.Add(x_Bach_Bao_Cac_Loai.MaSo, x_Bach_Bao_Cac_Loai);
					}
					Form1.WriteLine(2, "Tải dữ liệu ShopVoHuan hoàn thành " + dbtoDataTable.Rows.Count.ToString());
				}
				dbtoDataTable.Dispose();
			}
		}

		// Token: 0x060013EE RID: 5102 RVA: 0x001D32FC File Offset: 0x001D14FC
		public static void SetShopVoHoang()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT * FROM ShopVoHoang", new object[0]), "BBG");
			bool flag = dbtoDataTable != null;
			if (flag)
			{
				bool flag2 = dbtoDataTable.Rows.Count == 0;
				if (flag2)
				{
					Form1.WriteLine(1, "Đang tải các mặt hàng ShopVoHoang----Không có dữ liệu ShopVoHoang");
				}
				else
				{
					World.List_ShopVoHoang.Clear();
					for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
					{
						X_Bach_Bao_Cac_Loai x_Bach_Bao_Cac_Loai = new X_Bach_Bao_Cac_Loai();
						x_Bach_Bao_Cac_Loai.MaSo = (int)dbtoDataTable.Rows[i]["ID"];
						x_Bach_Bao_Cac_Loai.PID = (int)dbtoDataTable.Rows[i]["FLD_PID"];
						x_Bach_Bao_Cac_Loai.NAME = dbtoDataTable.Rows[i]["FLD_NAME"].ToString();
						x_Bach_Bao_Cac_Loai.PRICE = (int)dbtoDataTable.Rows[i]["FLD_PRICE"];
						x_Bach_Bao_Cac_Loai.DESC = dbtoDataTable.Rows[i]["FLD_DESC"].ToString();
						x_Bach_Bao_Cac_Loai.TYPE = (int)dbtoDataTable.Rows[i]["FLD_TYPE"];
						x_Bach_Bao_Cac_Loai.RETURN = (int)dbtoDataTable.Rows[i]["FLD_RETURN"];
						x_Bach_Bao_Cac_Loai.NUMBER = (int)dbtoDataTable.Rows[i]["FLD_NUMBER"];
						x_Bach_Bao_Cac_Loai.MAGIC0 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC1"];
						x_Bach_Bao_Cac_Loai.MAGIC1 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC2"];
						x_Bach_Bao_Cac_Loai.MAGIC2 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC3"];
						x_Bach_Bao_Cac_Loai.MAGIC3 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC4"];
						x_Bach_Bao_Cac_Loai.MAGIC4 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC5"];
						x_Bach_Bao_Cac_Loai.ThucTinh = (int)dbtoDataTable.Rows[i]["FLD_SoCapPhuHon"];
						x_Bach_Bao_Cac_Loai.TrungCapHon = (int)dbtoDataTable.Rows[i]["FLD_TrungCapPhuHon"];
						x_Bach_Bao_Cac_Loai.TienHoa = (int)dbtoDataTable.Rows[i]["FLD_TienHoa"];
						x_Bach_Bao_Cac_Loai.KhoaLai = (int)dbtoDataTable.Rows[i]["FLD_PhaiChangKhoaLai"];
						x_Bach_Bao_Cac_Loai.NgaySuDung = (int)dbtoDataTable.Rows[i]["FLD_DAYS"];
						World.List_ShopVoHoang.Add(x_Bach_Bao_Cac_Loai.MaSo, x_Bach_Bao_Cac_Loai);
					}
					Form1.WriteLine(2, "Tải dữ liệu ShopVoHoang hoàn thành " + dbtoDataTable.Rows.Count.ToString());
				}
				dbtoDataTable.Dispose();
			}
		}

		// Token: 0x060013EF RID: 5103 RVA: 0x001D3634 File Offset: 0x001D1834
		public static void SetAuctionSettings()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT * FROM TBL_Auction_Settings", new object[0]), "PublicDb");
			bool flag = dbtoDataTable != null;
			if (flag)
			{
				bool flag2 = dbtoDataTable.Rows.Count == 0;
				if (flag2)
				{
					Form1.WriteLine(1, "Không có dữ liệu TBL_DaTauSettings");
				}
				else
				{
					World.List_DauGia.Clear();
					for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
					{
						AuctionSettingsClass auctionSettingsClass = new AuctionSettingsClass();
						auctionSettingsClass.ID = (int)dbtoDataTable.Rows[i]["ID"];
						auctionSettingsClass.FLD_MaSanPham = dbtoDataTable.Rows[i]["FLD_MaSanPham"].ToString();
						auctionSettingsClass.FLD_PID = (int)dbtoDataTable.Rows[i]["FLD_PID"];
						auctionSettingsClass.FLD_NAME = dbtoDataTable.Rows[i]["FLD_NAME"].ToString();
						auctionSettingsClass.FLD_DES = dbtoDataTable.Rows[i]["FLD_DES"].ToString();
						auctionSettingsClass.FLD_SoLuong = (int)dbtoDataTable.Rows[i]["FLD_SoLuong"];
						auctionSettingsClass.FLD_ThoiGian_Start = (DateTime)dbtoDataTable.Rows[i]["FLD_ThoiGian_Start"];
						auctionSettingsClass.FLD_ThoiGian_End = (DateTime)dbtoDataTable.Rows[i]["FLD_ThoiGian_End"];
						auctionSettingsClass.FLD_GiaKhoiDiem = (int)dbtoDataTable.Rows[i]["FLD_GiaKhoiDiem"];
						auctionSettingsClass.FLD_BuocGiaToiThieu = (int)dbtoDataTable.Rows[i]["FLD_BuocGiaToiThieu"];
						auctionSettingsClass.FLD_STATUS = (int)dbtoDataTable.Rows[i]["FLD_STATUS"];
						World.List_DauGia.Add(auctionSettingsClass.ID, auctionSettingsClass);
					}
					Form1.WriteLine(2, "Tải dữ liệu TBL_Auction_Settings hoàn thành " + dbtoDataTable.Rows.Count.ToString());
				}
				dbtoDataTable.Dispose();
			}
		}

		// Token: 0x060013F0 RID: 5104 RVA: 0x001D3888 File Offset: 0x001D1A88
		public static void SetThietLapBiTich()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT * FROM TBL_ThietLapBiTich", new object[0]), "PublicDb");
			bool flag = dbtoDataTable != null;
			if (flag)
			{
				bool flag2 = dbtoDataTable.Rows.Count == 0;
				if (flag2)
				{
					Form1.WriteLine(1, "Không có dữ liệu TBL_ThietLapBiTich");
				}
				else
				{
					try
					{
						World.List_BiTich.Clear();
						for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
						{
							ThietLapBiTichClass thietLapBiTichClass = new ThietLapBiTichClass();
							thietLapBiTichClass.ID = (int)dbtoDataTable.Rows[i]["id"];
							thietLapBiTichClass.FLD_PID = (int)dbtoDataTable.Rows[i]["FLD_PID"];
							thietLapBiTichClass.FLD_NAME = dbtoDataTable.Rows[i]["FLD_NAME"].ToString();
							thietLapBiTichClass.ThienPhu_CongLuc = (int)dbtoDataTable.Rows[i]["ThienPhu_CongLuc"];
							thietLapBiTichClass.ThienPhu_PhongThu = (int)dbtoDataTable.Rows[i]["ThienPhu_PhongThu"];
							thietLapBiTichClass.ThienPhu_CLVC = (int)dbtoDataTable.Rows[i]["ThienPhu_CLVC"];
							thietLapBiTichClass.ThienPhu_ULPT = (int)dbtoDataTable.Rows[i]["ThienPhu_ULPT"];
							thietLapBiTichClass.ThienPhu_SinhMenh = (int)dbtoDataTable.Rows[i]["ThienPhu_SinhMenh"];
							thietLapBiTichClass.ThienPhu_NoiCong = (int)dbtoDataTable.Rows[i]["ThienPhu_NoiCong"];
							thietLapBiTichClass.ThienPhu_NeTranh = (int)dbtoDataTable.Rows[i]["ThienPhu_NeTranh"];
							thietLapBiTichClass.ThienPhu_ChinhXac = (int)dbtoDataTable.Rows[i]["ThienPhu_ChinhXac"];
							thietLapBiTichClass.FLD_UpRate = (int)dbtoDataTable.Rows[i]["FLD_UpRate"];
							thietLapBiTichClass.FLD_Level = (int)dbtoDataTable.Rows[i]["FLD_Level"];
							thietLapBiTichClass.FLD_Type = (int)dbtoDataTable.Rows[i]["FLD_Type"];
							thietLapBiTichClass.Bonus_ATK_Percent = (int)dbtoDataTable.Rows[i]["Bonus_ATK_Percent"];
							thietLapBiTichClass.Bonus_DEF_Percent = (int)dbtoDataTable.Rows[i]["Bonus_DEF_Percent"];
							thietLapBiTichClass.Bonus_HP_Percent = (int)dbtoDataTable.Rows[i]["Bonus_HP_Percent"];
							thietLapBiTichClass.Bonus_MP_Percent = (int)dbtoDataTable.Rows[i]["Bonus_MP_Percent"];
							thietLapBiTichClass.Bonus_CLVC_Percent = (int)dbtoDataTable.Rows[i]["Bonus_CLVC_Percent"];
							thietLapBiTichClass.Bonus_ULPT_Percent = (int)dbtoDataTable.Rows[i]["Bonus_ULPT_Percent"];
							thietLapBiTichClass.Bonus_CX_Percent = (int)dbtoDataTable.Rows[i]["Bonus_CX_Percent"];
							thietLapBiTichClass.Bonus_NT_Percent = (int)dbtoDataTable.Rows[i]["Bonus_NT_Percent"];
							thietLapBiTichClass.FLD_ThuocTinh = (int)dbtoDataTable.Rows[i]["FLD_ThuocTinh"];
							thietLapBiTichClass.FLD_PhamChat = (int)dbtoDataTable.Rows[i]["FLD_PhamChat"];
							World.List_BiTich.Add(thietLapBiTichClass.ID, thietLapBiTichClass);
						}
						Form1.WriteLine(2, "Tải dữ liệu TBL_ThietLapBiTich hoàn thành " + dbtoDataTable.Rows.Count.ToString());
					}
					catch (Exception ex)
					{
						int num = 1;
						string text = "TBL_ThietLapBiTich Error : ";
						Exception ex2 = ex;
						Form1.WriteLine(num, text + ((ex2 != null) ? ex2.ToString() : null));
					}
				}
				dbtoDataTable.Dispose();
			}
		}

		// Token: 0x060013F1 RID: 5105 RVA: 0x001D3CE8 File Offset: 0x001D1EE8
		public static void setUpgradeStoneClass()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT * FROM TBL_UpgradeStone", new object[0]), "PublicDb");
			bool flag = dbtoDataTable != null;
			if (flag)
			{
				bool flag2 = dbtoDataTable.Rows.Count == 0;
				if (flag2)
				{
					Form1.WriteLine(1, "TBL_UpgradeStone ---- no data");
				}
				else
				{
					World.List_UpgradeStone.Clear();
					World.List_UpgradeStone_NguyenLieuID.Clear();
					World.List_UpgradeStone_StoneID.Clear();
					for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
					{
						UpgradeStoneClass upgradeStoneClass = new UpgradeStoneClass();
						upgradeStoneClass.ID = (int)dbtoDataTable.Rows[i]["ID"];
						upgradeStoneClass.FLD_Name = dbtoDataTable.Rows[i]["FLD_Name"].ToString();
						upgradeStoneClass.FLD_StoneID = (int)dbtoDataTable.Rows[i]["FLD_StoneID"];
						upgradeStoneClass.FLD_MagicOld = (int)dbtoDataTable.Rows[i]["FLD_MagicOld"];
						upgradeStoneClass.FLD_PP = (int)dbtoDataTable.Rows[i]["FLD_PP"];
						upgradeStoneClass.FLD_NguyenLieu = (int)dbtoDataTable.Rows[i]["FLD_NguyenLieu"];
						upgradeStoneClass.FLD_MagicNew = (int)dbtoDataTable.Rows[i]["FLD_MagicNew"];
						World.List_UpgradeStone.Add(upgradeStoneClass.ID, upgradeStoneClass);
						bool flag3 = !World.List_UpgradeStone_StoneID.Contains(upgradeStoneClass.FLD_StoneID);
						if (flag3)
						{
							World.List_UpgradeStone_StoneID.Add(upgradeStoneClass.FLD_StoneID);
						}
						bool flag4 = !World.List_UpgradeStone_NguyenLieuID.Contains(upgradeStoneClass.FLD_NguyenLieu);
						if (flag4)
						{
							World.List_UpgradeStone_NguyenLieuID.Add(upgradeStoneClass.FLD_NguyenLieu);
						}
					}
					Form1.WriteLine(2, "Load TBL_UpgradeStone: " + dbtoDataTable.Rows.Count.ToString());
				}
				dbtoDataTable.Dispose();
			}
		}

		// Token: 0x060013F2 RID: 5106 RVA: 0x001D3F24 File Offset: 0x001D2124
		public static void SetItemUseClass()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT * FROM TBL_ItemUse", new object[0]), "PublicDb");
			bool flag = dbtoDataTable != null;
			if (flag)
			{
				bool flag2 = dbtoDataTable.Rows.Count == 0;
				if (flag2)
				{
					Form1.WriteLine(1, "TBL_ItemUse ---- no data");
				}
				else
				{
					World.List_ItemUseClass.Clear();
					for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
					{
						ItemUseClass itemUseClass = new ItemUseClass();
						itemUseClass.ID = (int)dbtoDataTable.Rows[i]["ID"];
						itemUseClass.FLD_PID = (int)dbtoDataTable.Rows[i]["FLD_PID"];
						itemUseClass.FLD_Level = (int)dbtoDataTable.Rows[i]["FLD_Level"];
						itemUseClass.FLD_Name = dbtoDataTable.Rows[i]["FLD_Name"].ToString();
						itemUseClass.FLD_PhucHoiHP = (int)dbtoDataTable.Rows[i]["FLD_PhucHoiHP"];
						itemUseClass.FLD_PhucHoiMP = (int)dbtoDataTable.Rows[i]["FLD_PhucHoiMP"];
						itemUseClass.FLD_TangThemExp = (int)dbtoDataTable.Rows[i]["FLD_TangThemExp"];
						itemUseClass.FLD_TangThemKyNang = (int)dbtoDataTable.Rows[i]["FLD_TangThemKyNang"];
						itemUseClass.FLD_TangDiemHocSkillTT = (int)dbtoDataTable.Rows[i]["FLD_TangDiemHocSkillTT"];
						itemUseClass.FLD_TangDiemThanLucTN = (int)dbtoDataTable.Rows[i]["FLD_TangDiemThanLucTN"];
						World.List_ItemUseClass.Add(itemUseClass.ID, itemUseClass);
					}
					Form1.WriteLine(2, "Load TBL_ItemUse: " + dbtoDataTable.Rows.Count.ToString());
				}
				dbtoDataTable.Dispose();
			}
		}

		// Token: 0x060013F3 RID: 5107 RVA: 0x001D4158 File Offset: 0x001D2358
		public static void SetThietLapBiTich_KyNangDB()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT * FROM TBL_ThietLapBiTich_KyNangDB", new object[0]), "PublicDb");
			bool flag = dbtoDataTable != null;
			if (flag)
			{
				bool flag2 = dbtoDataTable.Rows.Count == 0;
				if (flag2)
				{
					Form1.WriteLine(1, "Không có dữ liệu TBL_ThietLapBiTich_KyNangDB");
				}
				else
				{
					try
					{
						World.List_KyNangDB_BiTich.Clear();
						for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
						{
							ThietLapBiTich_KyNangDBClass thietLapBiTich_KyNangDBClass = new ThietLapBiTich_KyNangDBClass();
							thietLapBiTich_KyNangDBClass.ID = (int)dbtoDataTable.Rows[i]["ID"];
							thietLapBiTich_KyNangDBClass.FLD_VatPhamID = (int)dbtoDataTable.Rows[i]["FLD_VatPhamID"];
							thietLapBiTich_KyNangDBClass.FLD_VatPhamName = dbtoDataTable.Rows[i]["FLD_VatPhamID"].ToString();
							thietLapBiTich_KyNangDBClass.FLD_MagicShield = (int)dbtoDataTable.Rows[i]["FLD_MagicShield"];
							thietLapBiTich_KyNangDBClass.FLD_MagicShieldRate = (int)dbtoDataTable.Rows[i]["FLD_MagicShieldRate"];
							thietLapBiTich_KyNangDBClass.FLD_ManaShield = (int)dbtoDataTable.Rows[i]["FLD_ManaShield"];
							thietLapBiTich_KyNangDBClass.FLD_ManaShieldRate = (int)dbtoDataTable.Rows[i]["FLD_ManaShieldRate"];
							thietLapBiTich_KyNangDBClass.FLD_ManaBurn = (int)dbtoDataTable.Rows[i]["FLD_ManaBurn"];
							thietLapBiTich_KyNangDBClass.FLD_ManaBurnRate = (int)dbtoDataTable.Rows[i]["FLD_ManaBurnRate"];
							thietLapBiTich_KyNangDBClass.FLD_PowerOfMagic = (int)dbtoDataTable.Rows[i]["FLD_PowerOfMagic"];
							thietLapBiTich_KyNangDBClass.FLD_PowerOfMagicRate = (int)dbtoDataTable.Rows[i]["FLD_PowerOfMagicRate"];
							thietLapBiTich_KyNangDBClass.FLD_HawkEye = (int)dbtoDataTable.Rows[i]["FLD_HawkEye"];
							thietLapBiTich_KyNangDBClass.FLD_HawkEyeRate = (int)dbtoDataTable.Rows[i]["FLD_HawkEyeRate"];
							thietLapBiTich_KyNangDBClass.FLD_LifeSteal = (int)dbtoDataTable.Rows[i]["FLD_LifeSteal"];
							thietLapBiTich_KyNangDBClass.FLD_LifeStealRate = (int)dbtoDataTable.Rows[i]["FLD_LifeStealRate"];
							World.List_KyNangDB_BiTich.Add(thietLapBiTich_KyNangDBClass.ID, thietLapBiTich_KyNangDBClass);
						}
						Form1.WriteLine(2, "Tải dữ liệu TBL_ThietLapBiTich_KyNangDB hoàn thành " + dbtoDataTable.Rows.Count.ToString());
					}
					catch (Exception ex)
					{
						int num = 1;
						string text = "TBL_ThietLapBiTich Error : ";
						Exception ex2 = ex;
						Form1.WriteLine(num, text + ((ex2 != null) ? ex2.ToString() : null));
					}
				}
				dbtoDataTable.Dispose();
			}
		}

		// Token: 0x060013F4 RID: 5108 RVA: 0x001D4480 File Offset: 0x001D2680
		public static void SetBossMapSettingsClass()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT * FROM TBL_BossMap_Settings", new object[0]), "PublicDb");
			bool flag = dbtoDataTable != null;
			if (flag)
			{
				bool flag2 = dbtoDataTable.Rows.Count == 0;
				if (flag2)
				{
					Form1.WriteLine(1, "Không có dữ liệu TBL_BossMap_Settings");
				}
				else
				{
					try
					{
						World.List_BossMapSettings.Clear();
						for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
						{
							BossMapSettingsClass bossMapSettingsClass = new BossMapSettingsClass();
							bossMapSettingsClass.ID = (int)dbtoDataTable.Rows[i]["ID"];
							bossMapSettingsClass.FLD_BossID = (int)dbtoDataTable.Rows[i]["FLD_BossID"];
							bossMapSettingsClass.FLD_BossName = dbtoDataTable.Rows[i]["FLD_BossName"].ToString();
							bossMapSettingsClass.FLD_X = float.Parse(dbtoDataTable.Rows[i]["FLD_X"].ToString());
							bossMapSettingsClass.FLD_Y = float.Parse(dbtoDataTable.Rows[i]["FLD_Y"].ToString());
							bossMapSettingsClass.FLD_MAP = (int)dbtoDataTable.Rows[i]["FLD_MAP"];
							bossMapSettingsClass.FLD_Amount = (int)dbtoDataTable.Rows[i]["FLD_Amount"];
							bossMapSettingsClass.FLD_TYPE = (int)dbtoDataTable.Rows[i]["FLD_TYPE"];
							bossMapSettingsClass.FLD_Time = dbtoDataTable.Rows[i]["FLD_Time"].ToString();
							World.List_BossMapSettings.Add(bossMapSettingsClass.ID, bossMapSettingsClass);
						}
						Form1.WriteLine(2, "Tải dữ liệu TBL_BossMap_Settings hoàn thành " + dbtoDataTable.Rows.Count.ToString());
					}
					catch (Exception ex)
					{
						int num = 1;
						string text = "TBL_BossMap_Settings Error : ";
						Exception ex2 = ex;
						Form1.WriteLine(num, text + ((ex2 != null) ? ex2.ToString() : null));
					}
					try
					{
						World.List_BossMap_MapID.Clear();
						bool flag3 = World.List_BossMapSettings.Count > 0;
						if (flag3)
						{
							foreach (BossMapSettingsClass bossMapSettingsClass2 in World.List_BossMapSettings.Values)
							{
								bool flag4 = !World.List_BossMap_MapID.Contains(bossMapSettingsClass2.FLD_MAP);
								if (flag4)
								{
									World.List_BossMap_MapID.Add(bossMapSettingsClass2.FLD_MAP);
								}
							}
							Form1.WriteLine(2, "Set List_BossMap_MapID hoàn thành " + World.List_BossMap_MapID.Count.ToString());
						}
					}
					catch (Exception ex3)
					{
						int num2 = 1;
						string text2 = "List_BossMap_MapID Error : ";
						Exception ex4 = ex3;
						Form1.WriteLine(num2, text2 + ((ex4 != null) ? ex4.ToString() : null));
					}
					try
					{
						World.List_BossMap_Time.Clear();
						bool flag5 = World.List_BossMapSettings.Count > 0;
						if (flag5)
						{
							foreach (BossMapSettingsClass bossMapSettingsClass3 in World.List_BossMapSettings.Values)
							{
								bool flag6 = !World.List_BossMap_Time.Contains(bossMapSettingsClass3.FLD_Time);
								if (flag6)
								{
									World.List_BossMap_Time.Add(bossMapSettingsClass3.FLD_Time);
								}
							}
							Form1.WriteLine(2, "Set List_BossMap_Time hoàn thành " + World.List_BossMap_Time.Count.ToString());
						}
					}
					catch (Exception ex5)
					{
						int num3 = 1;
						string text3 = "List_BossMap_Time Error : ";
						Exception ex6 = ex5;
						Form1.WriteLine(num3, text3 + ((ex6 != null) ? ex6.ToString() : null));
					}
				}
				dbtoDataTable.Dispose();
			}
		}

		// Token: 0x060013F5 RID: 5109 RVA: 0x001D48F0 File Offset: 0x001D2AF0
		public static void SetRandomPosition()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT * FROM TBL_RANDOM_MAP", new object[0]), "PublicDb");
			bool flag = dbtoDataTable != null;
			if (flag)
			{
				bool flag2 = dbtoDataTable.Rows.Count == 0;
				if (flag2)
				{
					Form1.WriteLine(1, "Không có dữ liệu TBL_RANDOM_MAP");
				}
				else
				{
					try
					{
						World.List_RandomPosition.Clear();
						for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
						{
							RandomPositionClass randomPositionClass = new RandomPositionClass();
							randomPositionClass.ID = (int)dbtoDataTable.Rows[i]["id"];
							randomPositionClass.FLD_Type = (int)dbtoDataTable.Rows[i]["FLD_Type"];
							randomPositionClass.FLD_MAP = (int)dbtoDataTable.Rows[i]["FLD_MAP"];
							randomPositionClass.FLD_X = float.Parse(dbtoDataTable.Rows[i]["FLD_X"].ToString());
							randomPositionClass.FLD_Y = float.Parse(dbtoDataTable.Rows[i]["FLD_Y"].ToString());
							randomPositionClass.FLD_BossMap = (int)dbtoDataTable.Rows[i]["FLD_BossMap"];
							randomPositionClass.FLD_NAME = dbtoDataTable.Rows[i]["FLD_NAME"].ToString();
							World.List_RandomPosition.Add(randomPositionClass.ID, randomPositionClass);
						}
						Form1.WriteLine(2, "Tải dữ liệu TBL_RANDOM_MAP hoàn thành " + dbtoDataTable.Rows.Count.ToString());
					}
					catch (Exception ex)
					{
						int num = 1;
						string text = "TBL_RANDOM_MAP Error : ";
						Exception ex2 = ex;
						Form1.WriteLine(num, text + ((ex2 != null) ? ex2.ToString() : null));
					}
				}
				dbtoDataTable.Dispose();
			}
		}

		// Token: 0x060013F6 RID: 5110 RVA: 0x001D4B08 File Offset: 0x001D2D08
		public static void SetToHopBiTich()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT * FROM TBL_ToHopBiTich", new object[0]), "PublicDb");
			bool flag = dbtoDataTable != null;
			if (flag)
			{
				bool flag2 = dbtoDataTable.Rows.Count == 0;
				if (flag2)
				{
					Form1.WriteLine(1, "Không có dữ liệu TBL_ToHopBiTich");
				}
				else
				{
					World.List_ToHopBiTich.Clear();
					for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
					{
						ToHopBiTichClass toHopBiTichClass = new ToHopBiTichClass();
						toHopBiTichClass.ID = (int)dbtoDataTable.Rows[i]["ID"];
						toHopBiTichClass.FLD_VatPhamPID = (int)dbtoDataTable.Rows[i]["FLD_VatPhamPID"];
						toHopBiTichClass.FLD_VatPhamName = dbtoDataTable.Rows[i]["FLD_VatPhamName"].ToString();
						toHopBiTichClass.FLD_MaSo = dbtoDataTable.Rows[i]["FLD_MaSo"].ToString();
						toHopBiTichClass.FLD_YCBiTich1 = (int)dbtoDataTable.Rows[i]["FLD_YCBiTich1"];
						toHopBiTichClass.FLD_YCBiTich2 = (int)dbtoDataTable.Rows[i]["FLD_YCBiTich2"];
						toHopBiTichClass.FLD_YCBiTich3 = (int)dbtoDataTable.Rows[i]["FLD_YCBiTich3"];
						toHopBiTichClass.FLD_YCBiTich4 = (int)dbtoDataTable.Rows[i]["FLD_YCBiTich4"];
						toHopBiTichClass.FLD_SLDaCongLuc = (int)dbtoDataTable.Rows[i]["FLD_SLDaCongLuc"];
						toHopBiTichClass.FLD_SLDaPhongThu = (int)dbtoDataTable.Rows[i]["FLD_SLDaPhongThu"];
						toHopBiTichClass.FLD_SLDaChinhXac = (int)dbtoDataTable.Rows[i]["FLD_SLDaChinhXac"];
						toHopBiTichClass.FLD_SLDaNeTranh = (int)dbtoDataTable.Rows[i]["FLD_SLDaNeTranh"];
						toHopBiTichClass.FLD_SLDaNoiCong = (int)dbtoDataTable.Rows[i]["FLD_SLDaNoiCong"];
						toHopBiTichClass.FLD_SLDaULPT = (int)dbtoDataTable.Rows[i]["FLD_SLDaULPT"];
						toHopBiTichClass.FLD_SLDaCLVC = (int)dbtoDataTable.Rows[i]["FLD_SLDaCLVC"];
						toHopBiTichClass.FLD_SLDaSinhMenh = (int)dbtoDataTable.Rows[i]["FLD_SLDaSinhMenh"];
						toHopBiTichClass.FLD_Rate = (int)dbtoDataTable.Rows[i]["FLD_Rate"];
						World.List_ToHopBiTich.Add(toHopBiTichClass.ID, toHopBiTichClass);
					}
					Form1.WriteLine(2, "Tải dữ liệu TBL_ToHopBiTich hoàn thành " + dbtoDataTable.Rows.Count.ToString());
				}
				dbtoDataTable.Dispose();
			}
		}

		// Token: 0x060013F7 RID: 5111 RVA: 0x001D4E30 File Offset: 0x001D3030
		public static void SetPHTDSettingRound()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT * FROM TBL_PHTD_SettingRound", new object[0]), "PublicDb");
			bool flag = dbtoDataTable != null;
			if (flag)
			{
				bool flag2 = dbtoDataTable.Rows.Count == 0;
				if (flag2)
				{
					Form1.WriteLine(1, "Không có dữ liệu TBL_PHTD_SettingRound");
				}
				else
				{
					World.List_PHTD_Round.Clear();
					for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
					{
						PHTD_SettingClass phtd_SettingClass = new PHTD_SettingClass();
						phtd_SettingClass.ID = (int)dbtoDataTable.Rows[i]["ID"];
						phtd_SettingClass.FLD_Round = (int)dbtoDataTable.Rows[i]["FLD_Round"];
						phtd_SettingClass.FLD_MonsterID = (int)dbtoDataTable.Rows[i]["FLD_MonsterID"];
						phtd_SettingClass.FLD_MonsterAmount = (int)dbtoDataTable.Rows[i]["FLD_MonsterAmount"];
						phtd_SettingClass.FLD_MonsterPoint = (int)dbtoDataTable.Rows[i]["FLD_MonsterPoint"];
						phtd_SettingClass.FLD_BossID = (int)dbtoDataTable.Rows[i]["FLD_BossID"];
						phtd_SettingClass.FLD_BossAmount = (int)dbtoDataTable.Rows[i]["FLD_BossAmount"];
						phtd_SettingClass.FLD_BossPoint = (int)dbtoDataTable.Rows[i]["FLD_BossPoint"];
						World.List_PHTD_Round.Add(phtd_SettingClass.ID, phtd_SettingClass);
					}
					Form1.WriteLine(2, "Tải dữ liệu TBL_PHTD_SettingRound hoàn thành " + dbtoDataTable.Rows.Count.ToString());
				}
				dbtoDataTable.Dispose();
			}
		}

		// Token: 0x060013F8 RID: 5112 RVA: 0x001D501C File Offset: 0x001D321C
		public static void SetGuildSupportSettings()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT * FROM TBL_Guild_SupportSettings", new object[0]), "PublicDb");
			bool flag = dbtoDataTable != null;
			if (flag)
			{
				bool flag2 = dbtoDataTable.Rows.Count == 0;
				if (flag2)
				{
					Form1.WriteLine(1, "Không có dữ liệu TBL_Guild_SupportSettings");
				}
				else
				{
					World.List_GuildSupport.Clear();
					for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
					{
						GuildSupportSettingsClass guildSupportSettingsClass = new GuildSupportSettingsClass();
						guildSupportSettingsClass.ID = (int)dbtoDataTable.Rows[i]["ID"];
						guildSupportSettingsClass.FLD_Name = dbtoDataTable.Rows[i]["FLD_Name"].ToString();
						guildSupportSettingsClass.FLD_PID = (int)dbtoDataTable.Rows[i]["FLD_PID"];
						guildSupportSettingsClass.FLD_Description = dbtoDataTable.Rows[i]["FLD_Description"].ToString();
						guildSupportSettingsClass.FLD_PointRequest = (int)dbtoDataTable.Rows[i]["FLD_PointRequest"];
						guildSupportSettingsClass.FLD_Guild_Level = (int)dbtoDataTable.Rows[i]["FLD_Guild_Level"];
						guildSupportSettingsClass.FLD_Buff_DropGold = (double)dbtoDataTable.Rows[i]["FLD_Buff_DropGold"];
						guildSupportSettingsClass.FLD_Buff_DropExp = (double)dbtoDataTable.Rows[i]["FLD_Buff_DropExp"];
						guildSupportSettingsClass.FLD_Buff_DropItem = (double)dbtoDataTable.Rows[i]["FLD_Buff_DropItem"];
						guildSupportSettingsClass.FLD_Buff_Lucky = (double)dbtoDataTable.Rows[i]["FLD_Buff_Lucky"];
						guildSupportSettingsClass.FLD_Buff_ATK = (int)dbtoDataTable.Rows[i]["FLD_Buff_ATK"];
						guildSupportSettingsClass.FLD_Buff_DEF = (int)dbtoDataTable.Rows[i]["FLD_Buff_DEF"];
						guildSupportSettingsClass.FLD_Buff_HP = (int)dbtoDataTable.Rows[i]["FLD_Buff_HP"];
						guildSupportSettingsClass.FLD_Buff_Qigong = (int)dbtoDataTable.Rows[i]["FLD_Buff_Qigong"];
						guildSupportSettingsClass.FLD_SummonBoss = (int)dbtoDataTable.Rows[i]["FLD_SummonBoss"];
						guildSupportSettingsClass.FLD_Minutes = (int)dbtoDataTable.Rows[i]["FLD_Minutes"];
						guildSupportSettingsClass.FLD_Type = (int)dbtoDataTable.Rows[i]["FLD_Type"];
						guildSupportSettingsClass.FLD_MaKichHoat = dbtoDataTable.Rows[i]["FLD_MaKichHoat"].ToString();
						World.List_GuildSupport.Add(guildSupportSettingsClass.ID, guildSupportSettingsClass);
					}
					Form1.WriteLine(2, "Tải dữ liệu TBL_Guild_SupportSettings hoàn thành " + dbtoDataTable.Rows.Count.ToString());
				}
				dbtoDataTable.Dispose();
			}
		}

		// Token: 0x060013F9 RID: 5113 RVA: 0x001D5368 File Offset: 0x001D3568
		public static void SetNhiemVuDaTauSetting()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT * FROM TBL_DaTauSettings", new object[0]), "PublicDb");
			bool flag = dbtoDataTable != null;
			if (flag)
			{
				bool flag2 = dbtoDataTable.Rows.Count == 0;
				if (flag2)
				{
					Form1.WriteLine(1, "Không có dữ liệu TBL_DaTauSettings");
				}
				else
				{
					World.List_NhiemVuDaTau.Clear();
					for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
					{
						DaTauSettingClass daTauSettingClass = new DaTauSettingClass();
						daTauSettingClass.ID = (int)dbtoDataTable.Rows[i]["ID"];
						daTauSettingClass.FLD_NAME = dbtoDataTable.Rows[i]["FLD_NAME"].ToString();
						daTauSettingClass.FLD_QLevel1 = (int)dbtoDataTable.Rows[i]["FLD_QLevel1"];
						daTauSettingClass.FLD_QLevel2 = (int)dbtoDataTable.Rows[i]["FLD_QLevel2"];
						daTauSettingClass.FLD_ItemRequest = (int)dbtoDataTable.Rows[i]["FLD_ItemRequest"];
						daTauSettingClass.FLD_ItemAmount = (int)dbtoDataTable.Rows[i]["FLD_ItemAmount"];
						daTauSettingClass.FLD_DES = dbtoDataTable.Rows[i]["FLD_DES"].ToString();
						daTauSettingClass.FLD_RewardGold = (int)dbtoDataTable.Rows[i]["FLD_RewardGold"];
						daTauSettingClass.FLD_RewardWuxun = (int)dbtoDataTable.Rows[i]["FLD_RewardWuxun"];
						daTauSettingClass.FLD_RewardVoHoang = (int)dbtoDataTable.Rows[i]["FLD_RewardVoHoang"];
						daTauSettingClass.FLD_RewardCash = (int)dbtoDataTable.Rows[i]["FLD_RewardCash"];
						daTauSettingClass.FLD_RewardItem = dbtoDataTable.Rows[i]["FLD_RewardItem"].ToString();
						World.List_NhiemVuDaTau.Add(daTauSettingClass.ID, daTauSettingClass);
					}
					Form1.WriteLine(2, "Tải dữ liệu TBL_DaTauSettings hoàn thành " + dbtoDataTable.Rows.Count.ToString());
				}
				dbtoDataTable.Dispose();
			}
		}

		// Token: 0x060013FA RID: 5114 RVA: 0x001D55E0 File Offset: 0x001D37E0
		[SecureMethod]
		public void SetItme()
		{
			int num = 0;
			int num2 = 0;
			try
			{
				DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT * FROM  TBL_XWWL_ITEM", new object[0]), "PublicDb");
				bool flag = dbtoDataTable != null;
				if (flag)
				{
					bool flag2 = dbtoDataTable.Rows.Count == 0;
					if (flag2)
					{
						Form1.WriteLine(2, "Lỗi khi tải mặt hàng----Không có dữ liệu mặt hàng");
					}
					else
					{
						World.PVP_TrangBi.Clear();
						World.Itme.Clear();
						World.GroupItem.Clear();
						for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
						{
							try
							{
								ItmeClass itmeClass = new ItmeClass();
								itmeClass.FLD_PID = int.Parse(dbtoDataTable.Rows[i]["FLD_PID"].ToString());
								num = itmeClass.FLD_PID;
								int num3 = (int)dbtoDataTable.Rows[i]["FLD_NJ"];
								num2 = 1;
								itmeClass.FLD_AT = (int)dbtoDataTable.Rows[i]["FLD_AT1"];
								num2 = 2;
								itmeClass.FLD_AT_Max = (int)dbtoDataTable.Rows[i]["FLD_AT2"];
								num2 = 3;
								itmeClass.FLD_DF = int.Parse(dbtoDataTable.Rows[i]["FLD_DF"].ToString());
								num2 = 4;
								itmeClass.FLD_RESIDE1 = (int)dbtoDataTable.Rows[i]["FLD_RESIDE1"];
								num2 = 5;
								itmeClass.FLD_RESIDE2 = (int)dbtoDataTable.Rows[i]["FLD_RESIDE2"];
								num2 = 6;
								itmeClass.FLD_JOB_LEVEL = (int)dbtoDataTable.Rows[i]["FLD_JOB_LEVEL"];
								num2 = 7;
								itmeClass.FLD_LEVEL = (int)dbtoDataTable.Rows[i]["FLD_LEVEL"];
								num2 = 8;
								itmeClass.FLD_RECYCLE_MONEY = (int)dbtoDataTable.Rows[i]["FLD_RECYCLE_MONEY"];
								num2 = 9;
								itmeClass.FLD_SALE_MONEY = (int)dbtoDataTable.Rows[i]["FLD_SALE_MONEY"];
								num2 = 10;
								itmeClass.FLD_SEX = (int)dbtoDataTable.Rows[i]["FLD_SEX"];
								itmeClass.FLD_WEIGHT = (int)dbtoDataTable.Rows[i]["FLD_WEIGHT"];
								itmeClass.FLD_ZX = (int)dbtoDataTable.Rows[i]["FLD_ZX"];
								itmeClass.FLD_SIDE = (int)dbtoDataTable.Rows[i]["FLD_SIDE"];
								itmeClass.FLD_MAGIC0 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC1"];
								itmeClass.FLD_MAGIC1 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC2"];
								itmeClass.FLD_MAGIC2 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC3"];
								itmeClass.FLD_MAGIC3 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC4"];
								itmeClass.FLD_MAGIC4 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC5"];
								itmeClass.FLD_UP_LEVEL = (int)dbtoDataTable.Rows[i]["FLD_UP_LEVEL"];
								itmeClass.FLD_XW = (int)dbtoDataTable.Rows[i]["FLD_WX"];
								itmeClass.FLD_XWJD = (int)dbtoDataTable.Rows[i]["FLD_WXJD"];
								itmeClass.FLD_TYPE = (int)dbtoDataTable.Rows[i]["FLD_TYPE"];
								itmeClass.FLD_QUESTITEM = (int)dbtoDataTable.Rows[i]["FLD_QUESTITEM"];
								itmeClass.ItmeNAME = dbtoDataTable.Rows[i]["FLD_NAME"].ToString();
								itmeClass.FLD_NJ = num3;
								itmeClass.FLD_LOCK = (int)dbtoDataTable.Rows[i]["FLD_LOCK"];
								itmeClass.FLD_NEED_MONEY = (int)dbtoDataTable.Rows[i]["FLD_NEED_MONEY"];
								itmeClass.FLD_NEED_FIGHTEXP = (int)dbtoDataTable.Rows[i]["FLD_NEED_FIGHTEXP"];
								itmeClass.FLD_INTEGRATION = (int)dbtoDataTable.Rows[i]["FLD_INTEGRATION"];
								itmeClass.FLD_SERIES = (int)dbtoDataTable.Rows[i]["FLD_SERIES"];
								itmeClass.FLD_AP = (int)dbtoDataTable.Rows[i]["FLD_AP"];
								itmeClass.FLD_CHAN = (int)dbtoDataTable.Rows[i]["FLD_CHAN"];
								itmeClass.FLD_BS = (int)dbtoDataTable.Rows[i]["FLD_BS"];
								itmeClass.FLD_PetNameType = (int)dbtoDataTable.Rows[i]["FLD_PetNameType"];
								itmeClass.FLD_ITEMGROUP = dbtoDataTable.Rows[i]["FLD_ITEMGROUP"].ToString();
								itmeClass.FLD_TayLuyen_Type = (int)dbtoDataTable.Rows[i]["FLD_TayLuyen_Type"];
								num2 = 11;
								World.Itme.Add(itmeClass.FLD_PID, itmeClass);
								bool flag3 = num3 == 1000;
								if (flag3)
								{
									PVPClass pvpclass = new PVPClass();
									pvpclass.VatPham_ID = int.Parse(dbtoDataTable.Rows[i]["FLD_PID"].ToString());
									pvpclass.VatPhamLoaiHinh = (int)dbtoDataTable.Rows[i]["FLD_RESIDE2"];
									pvpclass.VatPhamDangCap = (int)dbtoDataTable.Rows[i]["FLD_LEVEL"];
									World.PVP_TrangBi.Add(pvpclass.VatPham_ID, pvpclass);
								}
								bool flag4 = itmeClass.FLD_ITEMGROUP != "";
								if (flag4)
								{
									World.GroupItem.Add(itmeClass);
								}
							}
							catch (Exception ex)
							{
								Form1.WriteLine(1, string.Concat(new object[] { num, "|", num2, "|", ex.Message }));
							}
						}
						Form1.WriteLine(2, "Tải dữ liệu mặt hàng đã hoàn thành " + dbtoDataTable.Rows.Count.ToString());
						Form1.WriteLine(2, "Tải dữ liệu mặt hàng GROUP đã hoàn thành " + World.GroupItem.Count.ToString());
					}
					dbtoDataTable.Dispose();
				}
			}
			catch (Exception ex2)
			{
				Form1.WriteLine(1, num.ToString() + "|" + ex2.Message);
			}
		}

		// Token: 0x060013FB RID: 5115 RVA: 0x001D5DC8 File Offset: 0x001D3FC8
		[SecureMethod]
		public void SetShop()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT  *  FROM  TBL_XWWL_SELL  ORDER  BY  FLD_INDEX", new object[0]), "PublicDb");
			bool flag = dbtoDataTable != null;
			if (flag)
			{
				bool flag2 = dbtoDataTable.Rows.Count == 0;
				if (flag2)
				{
					Form1.WriteLine(2, "Tải cửa hàng vật phẩm----Không có dữ liệu mặt hàng");
				}
				else
				{
					World.Shop.Clear();
					for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
					{
						World.Shop.Add(new ShopClass
						{
							FLD_NID = int.Parse(dbtoDataTable.Rows[i]["FLD_NID"].ToString()),
							FLD_INDEX = (int)dbtoDataTable.Rows[i]["FLD_INDEX"],
							FLD_PID = int.Parse(dbtoDataTable.Rows[i]["FLD_PID"].ToString()),
							FLD_MONEY = long.Parse(dbtoDataTable.Rows[i]["FLD_MONEY"].ToString()),
							FLD_MAGIC0 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC0"],
							FLD_MAGIC1 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC1"],
							FLD_MAGIC2 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC2"],
							FLD_MAGIC3 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC3"],
							FLD_MAGIC4 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC4"],
							CanVoHuan = (int)dbtoDataTable.Rows[i]["FLD_CanVoHuan"]
						});
					}
					Form1.WriteLine(2, "Tải dữ liệu cửa hàng vật phẩm hoàn thành " + dbtoDataTable.Rows.Count.ToString());
				}
				dbtoDataTable.Dispose();
			}
		}

		// Token: 0x060013FC RID: 5116 RVA: 0x001D5FF4 File Offset: 0x001D41F4
		public void SetCheTaoVatPham()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT  *  FROM  CheTacVatPhamDanhSach  ORDER  BY  VatPham_ID", new object[0]), "PublicDb");
			bool flag = dbtoDataTable != null;
			if (flag)
			{
				bool flag2 = dbtoDataTable.Rows.Count == 0;
				if (flag2)
				{
					Form1.WriteLine(2, "Tải dữ liệu chế tạo các vật phẩm----Không có dữ liệu vật phẩm được chế tạo");
				}
				else
				{
					World.CheTacVatPhamDanhSach.Clear();
					for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
					{
						X_Che_Tac_Vat_Pham_Loai x_Che_Tac_Vat_Pham_Loai = new X_Che_Tac_Vat_Pham_Loai();
						try
						{
							x_Che_Tac_Vat_Pham_Loai.VatPham_ID = (int)dbtoDataTable.Rows[i]["VatPham_ID"];
							x_Che_Tac_Vat_Pham_Loai.VatPhamTen = dbtoDataTable.Rows[i]["VatPhamTen"].ToString();
							x_Che_Tac_Vat_Pham_Loai.VatPhamSoLuong = (int)dbtoDataTable.Rows[i]["VatPhamSoLuong"];
							x_Che_Tac_Vat_Pham_Loai.CheTaoLoaiHinh = (int)dbtoDataTable.Rows[i]["CheTaoLoaiHinh"];
							x_Che_Tac_Vat_Pham_Loai.CheTaoDangCap = (int)dbtoDataTable.Rows[i]["CheTaoDangCap"];
							string[] array = dbtoDataTable.Rows[i]["CanVatPham"].ToString().Split(new char[] { '|' });
							x_Che_Tac_Vat_Pham_Loai.CanVatPham.Clear();
							for (int j = 0; j < array.Length; j++)
							{
								List<X_Che_Tac_Can_Vat_Pham_Loai> list = JsonConvert.DeserializeObject<List<X_Che_Tac_Can_Vat_Pham_Loai>>(array[0]);
								foreach (X_Che_Tac_Can_Vat_Pham_Loai x_Che_Tac_Can_Vat_Pham_Loai in list)
								{
									x_Che_Tac_Vat_Pham_Loai.CanVatPham.Add(x_Che_Tac_Can_Vat_Pham_Loai);
								}
							}
							bool flag3 = !World.CheTacVatPhamDanhSach.ContainsKey(x_Che_Tac_Vat_Pham_Loai.VatPham_ID);
							if (flag3)
							{
								World.CheTacVatPhamDanhSach.Add(x_Che_Tac_Vat_Pham_Loai.VatPham_ID, x_Che_Tac_Vat_Pham_Loai);
							}
						}
						catch (Exception ex)
						{
							Form1.WriteLine(1, string.Concat(new object[] { "Tải các vật phẩm chế tạo  lỗi", x_Che_Tac_Vat_Pham_Loai.VatPham_ID, "    ", ex.Message }));
						}
					}
				}
			}
		}

		// Token: 0x060013FD RID: 5117 RVA: 0x001D627C File Offset: 0x001D447C
		[SecureMethod]
		public void SetDrop()
		{
			try
			{
				DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT  *  FROM  TBL_XWWL_DROP  ORDER  BY  FLD_LEVEL1,  FLD_LEVEL2", new object[0]), "PublicDb");
				bool flag = dbtoDataTable != null;
				if (flag)
				{
					bool flag2 = dbtoDataTable.Rows.Count == 0;
					if (flag2)
					{
						Form1.WriteLine(2, "Tải dữ liệu các vật phẩm bị rơi----Không có dữ liệu vật phẩm");
					}
					else
					{
						World.Drop.Clear();
						for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
						{
							DropClass dropClass = new DropClass();
							try
							{
								dropClass.FLD_LEVEL1 = (int)dbtoDataTable.Rows[i]["FLD_LEVEL1"];
								dropClass.FLD_LEVEL2 = (int)dbtoDataTable.Rows[i]["FLD_LEVEL2"];
								dropClass.FLD_PID = (int)dbtoDataTable.Rows[i]["FLD_PID"];
								dropClass.FLD_PIDNew = (int)dbtoDataTable.Rows[i]["FLD_PID"];
								dropClass.FLD_PP = (int)dbtoDataTable.Rows[i]["FLD_PP"];
								dropClass.FLD_NAME = dbtoDataTable.Rows[i]["FLD_NAME"].ToString();
								dropClass.FLD_MAGIC0 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC0"];
								dropClass.FLD_MAGIC1 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC1"];
								dropClass.FLD_MAGIC2 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC2"];
								dropClass.FLD_MAGIC3 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC3"];
								dropClass.FLD_MAGIC4 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC4"];
								dropClass.FLD_SoCapPhuHon = (int)dbtoDataTable.Rows[i]["FLD_SoCapPhuHon"];
								dropClass.FLD_TrungCapPhuHon = (int)dbtoDataTable.Rows[i]["FLD_TrungCapPhuHon"];
								dropClass.FLD_TienHoa = (int)dbtoDataTable.Rows[i]["FLD_TienHoa"];
								dropClass.FLD_KhoaLai = (int)dbtoDataTable.Rows[i]["FLD_KhoaLai"];
								dropClass.FLD_MAGICNew0 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC0"];
								dropClass.FLD_MAGICNew1 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC1"];
								dropClass.FLD_MAGICNew2 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC2"];
								dropClass.FLD_MAGICNew3 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC3"];
								dropClass.FLD_MAGICNew4 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC4"];
								dropClass.FLD_TYPE = (int)dbtoDataTable.Rows[i]["FLD_TYPE"];
								dropClass.CoMoThongBao = (int)dbtoDataTable.Rows[i]["CoMoThongBao"];
								try
								{
									bool flag3 = dbtoDataTable.Rows[0]["FLD_SUNX"] != DBNull.Value && dbtoDataTable.Rows[i]["FLD_SUNX"].ToString().Length != 0;
									if (flag3)
									{
										string text = dbtoDataTable.Rows[i]["FLD_SUNX"].ToString();
										dropClass.DropShuX = JsonConvert.DeserializeObject<List<DropShuXClass>>(text);
									}
								}
								catch
								{
								}
								World.Drop.Add(dropClass);
							}
							catch (Exception ex)
							{
								Form1.WriteLine(1, "Tải các vật phẩm bị rơi  lỗi" + dropClass.FLD_NAME + "    " + ex.Message);
							}
						}
						Form1.WriteLine(2, "Tải các vật phẩm bị rơi hoàn thành " + dbtoDataTable.Rows.Count.ToString());
					}
					dbtoDataTable.Dispose();
				}
			}
			catch (Exception ex2)
			{
				Form1.WriteLine(1, "Tải dữ liệu các vật phẩm bị rơi  lỗi" + ex2.Message);
			}
		}

		// Token: 0x060013FE RID: 5118 RVA: 0x001D6760 File Offset: 0x001D4960
		[SecureMethod]
		public void Set_GSDrop()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT  *  FROM  TBL_XWWL_DROP_GS  ORDER  BY  FLD_LEVEL1,  FLD_LEVEL2", new object[0]), "PublicDb");
			bool flag = dbtoDataTable != null;
			if (flag)
			{
				bool flag2 = dbtoDataTable.Rows.Count == 0;
				if (flag2)
				{
					World.BossDrop.Clear();
					Form1.WriteLine(2, "Tải xong các vật phẩm do quái vật chủ đánh rơi ----Không có dữ liệu mặt hàng");
				}
				else
				{
					World.Drop_GS.Clear();
					for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
					{
						DropClass dropClass = new DropClass();
						try
						{
							dropClass.FLD_LEVEL1 = (int)dbtoDataTable.Rows[i]["FLD_LEVEL1"];
							dropClass.FLD_LEVEL2 = (int)dbtoDataTable.Rows[i]["FLD_LEVEL2"];
							dropClass.FLD_PID = (int)dbtoDataTable.Rows[i]["FLD_PID"];
							dropClass.FLD_PP = (int)dbtoDataTable.Rows[i]["FLD_PP"];
							dropClass.FLD_PIDNew = (int)dbtoDataTable.Rows[i]["FLD_PID"];
							dropClass.FLD_NAME = dbtoDataTable.Rows[i]["FLD_NAME"].ToString();
							dropClass.FLD_MAGIC0 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC0"];
							dropClass.FLD_MAGIC1 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC1"];
							dropClass.FLD_MAGIC2 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC2"];
							dropClass.FLD_MAGIC3 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC3"];
							dropClass.FLD_MAGIC4 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC4"];
							dropClass.FLD_SoCapPhuHon = (int)dbtoDataTable.Rows[i]["FLD_SoCapPhuHon"];
							dropClass.FLD_TrungCapPhuHon = (int)dbtoDataTable.Rows[i]["FLD_TrungCapPhuHon"];
							dropClass.FLD_TienHoa = (int)dbtoDataTable.Rows[i]["FLD_TienHoa"];
							dropClass.FLD_KhoaLai = (int)dbtoDataTable.Rows[i]["FLD_KhoaLai"];
							dropClass.FLD_MAGICNew0 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC0"];
							dropClass.FLD_MAGICNew1 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC1"];
							dropClass.FLD_MAGICNew2 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC2"];
							dropClass.FLD_MAGICNew3 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC3"];
							dropClass.FLD_MAGICNew4 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC4"];
							dropClass.CoMoThongBao = (int)dbtoDataTable.Rows[i]["CoMoThongBao"];
							try
							{
								bool flag3 = dbtoDataTable.Rows[0]["FLD_SUNX"] != DBNull.Value && dbtoDataTable.Rows[i]["FLD_SUNX"].ToString().Length != 0;
								if (flag3)
								{
									string text = dbtoDataTable.Rows[i]["FLD_SUNX"].ToString();
									dropClass.DropShuX = JsonConvert.DeserializeObject<List<DropShuXClass>>(text);
								}
							}
							catch
							{
							}
							World.Drop_GS.Add(dropClass);
						}
						catch (Exception ex)
						{
							Form1.WriteLine(1, "Tải các vật phẩm bị rơi  lỗi" + dropClass.FLD_NAME + "    " + ex.Message);
						}
					}
					Form1.WriteLine(2, "Tải dữ liệu vật phẩm thả quái vật chủ  " + dbtoDataTable.Rows.Count.ToString());
				}
				dbtoDataTable.Dispose();
			}
		}

		// Token: 0x060013FF RID: 5119 RVA: 0x001D6BF4 File Offset: 0x001D4DF4
		[SecureMethod]
		public void SetBossDrop()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT  *  FROM  TBL_XWWL_BossDROP  ORDER  BY  FLD_LEVEL1,  FLD_LEVEL2", new object[0]), "PublicDb");
			bool flag = dbtoDataTable != null;
			if (flag)
			{
				bool flag2 = dbtoDataTable.Rows.Count == 0;
				if (flag2)
				{
					World.BossDrop.Clear();
					Form1.WriteLine(2, "Tải dữ liệu các vật phẩm do BOSS rơi----Không có dữ liệu mặt hàng");
				}
				else
				{
					World.BossDrop.Clear();
					for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
					{
						DropClass dropClass = new DropClass();
						try
						{
							dropClass.FLD_LEVEL1 = (int)dbtoDataTable.Rows[i]["FLD_LEVEL1"];
							dropClass.FLD_LEVEL2 = (int)dbtoDataTable.Rows[i]["FLD_LEVEL2"];
							dropClass.FLD_PID = (int)dbtoDataTable.Rows[i]["FLD_PID"];
							dropClass.FLD_PIDNew = (int)dbtoDataTable.Rows[i]["FLD_PID"];
							dropClass.FLD_PP = (int)dbtoDataTable.Rows[i]["FLD_PP"];
							dropClass.FLD_NAME = dbtoDataTable.Rows[i]["FLD_NAME"].ToString();
							dropClass.FLD_MAGIC0 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC0"];
							dropClass.FLD_MAGIC1 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC1"];
							dropClass.FLD_MAGIC2 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC2"];
							dropClass.FLD_MAGIC3 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC3"];
							dropClass.FLD_MAGIC4 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC4"];
							dropClass.FLD_SoCapPhuHon = (int)dbtoDataTable.Rows[i]["FLD_SoCapPhuHon"];
							dropClass.FLD_TrungCapPhuHon = (int)dbtoDataTable.Rows[i]["FLD_TrungCapPhuHon"];
							dropClass.FLD_TienHoa = (int)dbtoDataTable.Rows[i]["FLD_TienHoa"];
							dropClass.FLD_KhoaLai = (int)dbtoDataTable.Rows[i]["FLD_KhoaLai"];
							dropClass.FLD_MAGICNew0 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC0"];
							dropClass.FLD_MAGICNew1 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC1"];
							dropClass.FLD_MAGICNew2 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC2"];
							dropClass.FLD_MAGICNew3 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC3"];
							dropClass.FLD_MAGICNew4 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC4"];
							dropClass.FLD_ItemGroup = dbtoDataTable.Rows[i]["FLD_ItemGroup"].ToString();
							dropClass.Monster_PID = null;
							bool flag3 = dbtoDataTable.Rows[i]["Monster_PID"].ToString() != "";
							if (flag3)
							{
								dropClass.Monster_PID = dbtoDataTable.Rows[i]["Monster_PID"].ToString().Split(new char[] { ',' });
							}
							dropClass.CoMoThongBao = (int)dbtoDataTable.Rows[i]["CoMoThongBao"];
							try
							{
								bool flag4 = dbtoDataTable.Rows[0]["FLD_SUNX"] != DBNull.Value && dbtoDataTable.Rows[i]["FLD_SUNX"].ToString().Length != 0;
								if (flag4)
								{
									string text = dbtoDataTable.Rows[i]["FLD_SUNX"].ToString();
									dropClass.DropShuX = JsonConvert.DeserializeObject<List<DropShuXClass>>(text);
								}
							}
							catch
							{
							}
							World.BossDrop.Add(dropClass);
						}
						catch (Exception ex)
						{
							Form1.WriteLine(1, "Tải các vật phẩm bị rơi  lỗi" + dropClass.FLD_NAME + "    " + ex.Message);
						}
					}
					Form1.WriteLine(2, "Tải dữ liệu các vật phẩm do BOSS rơi hoàn thành  " + dbtoDataTable.Rows.Count.ToString());
				}
				dbtoDataTable.Dispose();
			}
		}

		// Token: 0x06001400 RID: 5120 RVA: 0x001D7114 File Offset: 0x001D5314
		[SecureMethod]
		public void SetOpen()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT  *  FROM  TBL_XWWL_OPEN", new object[0]), "PublicDb");
			bool flag = dbtoDataTable != null;
			if (flag)
			{
				bool flag2 = dbtoDataTable.Rows.Count == 0;
				if (flag2)
				{
					Form1.WriteLine(2, "Tải mở rương vật phẩm----không có dữ liệu");
				}
				else
				{
					World.Open.Clear();
					for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
					{
						World.Open.Add(new OpenClass
						{
							FLD_PID = (int)dbtoDataTable.Rows[i]["FLD_PID"],
							FLD_PIDX = (int)dbtoDataTable.Rows[i]["FLD_PIDX"],
							FLD_NUMBER = (int)dbtoDataTable.Rows[i]["FLD_NUMBER"],
							FLD_MAGIC1 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC1"],
							FLD_MAGIC2 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC2"],
							FLD_MAGIC3 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC3"],
							FLD_MAGIC4 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC4"],
							FLD_MAGIC5 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC5"],
							FLD_ThucTinh = (int)dbtoDataTable.Rows[i]["FLD_FJ_ThucTinh"],
							FLD_TienHoa = (int)dbtoDataTable.Rows[i]["FLD_FJ_TienHoa"],
							FLD_TrungCapPhuHon = (int)dbtoDataTable.Rows[i]["FLD_FJ_TrungCapPhuHon"],
							FLD_BD = (int)dbtoDataTable.Rows[i]["FLD_BD"],
							FLD_DAYS = (int)dbtoDataTable.Rows[i]["FLD_DAYS"],
							FLD_PP = (int)dbtoDataTable.Rows[i]["FLD_PP"],
							FLD_NAME = dbtoDataTable.Rows[i]["FLD_NAME"].ToString(),
							FLD_NAMEX = dbtoDataTable.Rows[i]["FLD_NAMEX"].ToString(),
							FLD_RandomOption = (int)dbtoDataTable.Rows[i]["FLD_RandomOption"]
						});
					}
					Form1.WriteLine(2, "Tải dữ liệu mở rương vật phẩm hoàn thành  " + dbtoDataTable.Rows.Count.ToString());
				}
				dbtoDataTable.Dispose();
			}
		}

		// Token: 0x06001401 RID: 5121 RVA: 0x001D7420 File Offset: 0x001D5620
		public void VinhDuBangPhaiXepHang()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT TOP 10  * FROM VinhDuBangPhaiXepHang where FLD_FQ='" + World.PartitionNumber + "' Order By FLD_RY Desc", new object[0]), "GameServer");
			bool flag = dbtoDataTable != null;
			if (flag)
			{
				bool flag2 = dbtoDataTable.Rows.Count == 0;
				if (flag2)
				{
					World.BangPhaiXepHangSoLieu.Clear();
					Form1.WriteLine(1, "Tải dữ liệu danh dự võ thuật xếp hạng----Không có dữ liệu xếp hạng võ thuật danh dự");
				}
				else
				{
					World.BangPhaiXepHangSoLieu.Clear();
					for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
					{
						X_Mon_Phai_Xep_Hang x_Mon_Phai_Xep_Hang = new X_Mon_Phai_Xep_Hang
						{
							BangPhaiBangPhaiTen = dbtoDataTable.Rows[i]["FLD_BP"].ToString(),
							BangPhaiTenNhanVat = dbtoDataTable.Rows[i]["FLD_NAME"].ToString(),
							BangPhaiChinhTa = (int)dbtoDataTable.Rows[i]["FLD_ZX"],
							BangPhaiNgheNghiep = (int)dbtoDataTable.Rows[i]["FLD_JOB"],
							BangPhaiChuyenChuc = (int)dbtoDataTable.Rows[i]["FLD_JOB_LEVEL"],
							BangPhaiNhanVat_DangCap = (int)dbtoDataTable.Rows[i]["FLD_LEVEL"],
							BangPhaiVinhDu_DiemSo = (int)dbtoDataTable.Rows[i]["FLD_RY"],
							BangPhaiPhanKhuID = dbtoDataTable.Rows[i]["FLD_FQ"].ToString()
						};
						World.BangPhaiXepHangSoLieu.Add(x_Mon_Phai_Xep_Hang);
					}
				}
				dbtoDataTable.Dispose();
			}
		}

		// Token: 0x06001402 RID: 5122 RVA: 0x001D75F4 File Offset: 0x001D57F4
		[SecureMethod]
		public void SetThangThienKhiCong()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT  *  FROM  ThangThienKhiCong  ORDER  BY  KhiCongID", new object[0]), "PublicDb");
			bool flag = dbtoDataTable != null;
			if (flag)
			{
				bool flag2 = dbtoDataTable.Rows.Count == 0;
				if (flag2)
				{
					Form1.WriteLine(2, "Tải khí công thăng thiên hoàn thành----Không có dữ liệu khí công thăng thiên");
				}
				else
				{
					World.ThangThienKhiCongList.Clear();
					for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
					{
						X_Thang_Thien_Khi_Cong_Tong_Loai x_Thang_Thien_Khi_Cong_Tong_Loai = new X_Thang_Thien_Khi_Cong_Tong_Loai();
						x_Thang_Thien_Khi_Cong_Tong_Loai.KhiCongID = (int)dbtoDataTable.Rows[i]["KhiCongID"];
						x_Thang_Thien_Khi_Cong_Tong_Loai.KhiCongTen = dbtoDataTable.Rows[i]["KhiCongTen"].ToString();
						x_Thang_Thien_Khi_Cong_Tong_Loai.VatPham_ID = (int)dbtoDataTable.Rows[i]["VatPham_ID"];
						x_Thang_Thien_Khi_Cong_Tong_Loai.NhanVatNgheNghiep1 = (int)dbtoDataTable.Rows[i]["NhanVatNgheNghiep1"];
						x_Thang_Thien_Khi_Cong_Tong_Loai.NhanVatNgheNghiep2 = (int)dbtoDataTable.Rows[i]["NhanVatNgheNghiep2"];
						x_Thang_Thien_Khi_Cong_Tong_Loai.NhanVatNgheNghiep3 = (int)dbtoDataTable.Rows[i]["NhanVatNgheNghiep3"];
						x_Thang_Thien_Khi_Cong_Tong_Loai.NhanVatNgheNghiep4 = (int)dbtoDataTable.Rows[i]["NhanVatNgheNghiep4"];
						x_Thang_Thien_Khi_Cong_Tong_Loai.NhanVatNgheNghiep5 = (int)dbtoDataTable.Rows[i]["NhanVatNgheNghiep5"];
						x_Thang_Thien_Khi_Cong_Tong_Loai.NhanVatNgheNghiep6 = (int)dbtoDataTable.Rows[i]["NhanVatNgheNghiep6"];
						x_Thang_Thien_Khi_Cong_Tong_Loai.NhanVatNgheNghiep7 = (int)dbtoDataTable.Rows[i]["NhanVatNgheNghiep7"];
						x_Thang_Thien_Khi_Cong_Tong_Loai.NhanVatNgheNghiep8 = (int)dbtoDataTable.Rows[i]["NhanVatNgheNghiep8"];
						x_Thang_Thien_Khi_Cong_Tong_Loai.NhanVatNgheNghiep9 = (int)dbtoDataTable.Rows[i]["NhanVatNgheNghiep9"];
						x_Thang_Thien_Khi_Cong_Tong_Loai.NhanVatNgheNghiep10 = (int)dbtoDataTable.Rows[i]["NhanVatNgheNghiep10"];
						x_Thang_Thien_Khi_Cong_Tong_Loai.NhanVatNgheNghiep11 = (int)dbtoDataTable.Rows[i]["NhanVatNgheNghiep11"];
						x_Thang_Thien_Khi_Cong_Tong_Loai.NhanVatNgheNghiep12 = (int)dbtoDataTable.Rows[i]["NhanVatNgheNghiep12"];
						x_Thang_Thien_Khi_Cong_Tong_Loai.NhanVatNgheNghiep13 = (int)dbtoDataTable.Rows[i]["NhanVatNgheNghiep13"];
						x_Thang_Thien_Khi_Cong_Tong_Loai.FLD_BonusRateValuePerPoint = (double)dbtoDataTable.Rows[i]["FLD_BonusRateValuePerPoint"];
						World.ThangThienKhiCongList.Add(x_Thang_Thien_Khi_Cong_Tong_Loai.KhiCongID, x_Thang_Thien_Khi_Cong_Tong_Loai);
					}
					Form1.WriteLine(2, "Tải dữ liệu khí công thăng thiên hoàn thành " + dbtoDataTable.Rows.Count.ToString());
				}
				dbtoDataTable.Dispose();
			}
		}

		// Token: 0x06001403 RID: 5123 RVA: 0x001D790C File Offset: 0x001D5B0C
		[SecureMethod]
		public void SetMonSter()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT  *  FROM  TBL_XWWL_MONSTER", new object[0]), "PublicDb");
			bool flag = dbtoDataTable != null;
			if (flag)
			{
				bool flag2 = dbtoDataTable.Rows.Count == 0;
				if (flag2)
				{
					Form1.WriteLine(2, "Quá trình tải dữ liệu quái vật đã hoàn thành----Không có dữ liệu quái vật");
				}
				else
				{
					World.MonSter.Clear();
					for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
					{
						try
						{
							MonSterClss monSterClss = new MonSterClss();
							monSterClss.FLD_PID = (int)dbtoDataTable.Rows[i]["FLD_PID"];
							monSterClss.FLD_AT = (double)((int)dbtoDataTable.Rows[i]["FLD_AT"]);
							monSterClss.FLD_AUTO = (int)dbtoDataTable.Rows[i]["FLD_AUTO"];
							monSterClss.FLD_BOSS = (int)dbtoDataTable.Rows[i]["FLD_BOSS"];
							monSterClss.FLD_DF = (double)((int)dbtoDataTable.Rows[i]["FLD_DF"]);
							monSterClss.Level = (int)dbtoDataTable.Rows[i]["FLD_LEVEL"];
							monSterClss.Name = dbtoDataTable.Rows[i]["FLD_NAME"].ToString();
							monSterClss.Rxjh_Exp = (int)dbtoDataTable.Rows[i]["FLD_EXP"];
							monSterClss.Rxjh_HP = (int)dbtoDataTable.Rows[i]["FLD_HP"];
							monSterClss.FLD_NPC = (int)dbtoDataTable.Rows[i]["FLD_NPC"];
							monSterClss.FLD_QUEST = (int)dbtoDataTable.Rows[i]["FLD_QUEST"];
							monSterClss.FLD_QUESTID = (int)dbtoDataTable.Rows[i]["FLD_QUESTID"];
							monSterClss.FLD_STAGES = (int)dbtoDataTable.Rows[i]["FLD_STAGES"];
							monSterClss.FLD_QUESTITEM = (int)dbtoDataTable.Rows[i]["FLD_QUESTITEM"];
							monSterClss.FLD_PP = (int)dbtoDataTable.Rows[i]["FLD_PP"];
							monSterClss.FLD_GOLD = (int)dbtoDataTable.Rows[i]["FLD_GOLD"];
							monSterClss.FLD_Accuracy = (int)dbtoDataTable.Rows[i]["FLD_Accuracy"];
							monSterClss.FLD_Evasion = (int)dbtoDataTable.Rows[i]["FLD_Evasion"];
							monSterClss.FLD_FreeDrop = (int)dbtoDataTable.Rows[i]["FLD_FreeDrop"];
							World.MonSter.Add(monSterClss.FLD_PID, monSterClss);
						}
						catch (Exception ex)
						{
							Form1.WriteLine(1, "Tải dữ liệu quái vật  lỗi：" + ((ex != null) ? ex.ToString() : null));
						}
					}
					Form1.WriteLine(2, "Tải dữ liệu quái vật đã hoàn thành  " + dbtoDataTable.Rows.Count.ToString());
				}
				dbtoDataTable.Dispose();
			}
		}

		// Token: 0x06001404 RID: 5124 RVA: 0x001D7CC0 File Offset: 0x001D5EC0
		[SecureMethod]
		public void SetNpc()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT  *  FROM  TBL_XWWL_NPC", new object[0]), "PublicDb");
			bool flag = dbtoDataTable != null;
			if (flag)
			{
				bool flag2 = dbtoDataTable.Rows.Count == 0;
				if (flag2)
				{
					Form1.WriteLine(2, "Lỗi khi tải dữ liệu NPC----Không có dữ liệu NPC");
				}
				else
				{
					World.Map.Clear();
					World.NpcList.Clear();
					for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
					{
						try
						{
							NpcClass npcClass = new NpcClass();
							npcClass.FLD_PID = (int)dbtoDataTable.Rows[i]["FLD_PID"];
							npcClass.Name = dbtoDataTable.Rows[i]["FLD_NAME"].ToString();
							npcClass.Level = (int)dbtoDataTable.Rows[i]["FLD_LEVEL"];
							npcClass.Rxjh_Exp = (int)dbtoDataTable.Rows[i]["FLD_EXP"];
							npcClass.Rxjh_Gold = (int)dbtoDataTable.Rows[i]["FLD_GOLD"];
							npcClass.IsNpc = (int)dbtoDataTable.Rows[i]["FLD_NPC"];
							npcClass.Max_Rxjh_HP = int.Parse(dbtoDataTable.Rows[i]["FLD_HP"].ToString());
							npcClass.Rxjh_HP = int.Parse(dbtoDataTable.Rows[i]["FLD_HP"].ToString());
							npcClass.FLD_AT = (double)int.Parse(dbtoDataTable.Rows[i]["FLD_AT"].ToString());
							npcClass.FLD_DF = (double)int.Parse(dbtoDataTable.Rows[i]["FLD_DF"].ToString());
							npcClass.Rxjh_Accuracy = (double)int.Parse(dbtoDataTable.Rows[i]["FLD_Accuracy"].ToString());
							npcClass.Rxjh_Evasion = (double)int.Parse(dbtoDataTable.Rows[i]["FLD_Evasion"].ToString());
							npcClass.FLD_AUTO = (int)dbtoDataTable.Rows[i]["FLD_AUTO"];
							npcClass.FLD_BOSS = (int)dbtoDataTable.Rows[i]["FLD_BOSS"];
							npcClass.FLD_QItemDrop = (int)dbtoDataTable.Rows[i]["FLD_QItemDrop"];
							npcClass.FLD_QDropPP = (int)dbtoDataTable.Rows[i]["FLD_QDropPP"];
							npcClass.FLD_NEWTIME = (int)dbtoDataTable.Rows[i]["FLD_NEWTIME"];
							npcClass.Rxjh_Map = (int)dbtoDataTable.Rows[i]["FLD_MID"];
							npcClass.FLD_FACE1 = float.Parse(dbtoDataTable.Rows[i]["FLD_FACE0"].ToString());
							npcClass.FLD_FACE2 = float.Parse(dbtoDataTable.Rows[i]["FLD_FACE"].ToString());
							npcClass.Rxjh_X = float.Parse(dbtoDataTable.Rows[i]["FLD_X"].ToString());
							npcClass.Rxjh_Y = float.Parse(dbtoDataTable.Rows[i]["FLD_Y"].ToString());
							npcClass.Rxjh_Z = float.Parse(dbtoDataTable.Rows[i]["FLD_Z"].ToString());
							npcClass.Rxjh_cs_X = float.Parse(dbtoDataTable.Rows[i]["FLD_X"].ToString());
							npcClass.Rxjh_cs_Y = float.Parse(dbtoDataTable.Rows[i]["FLD_Y"].ToString());
							npcClass.Rxjh_cs_Z = float.Parse(dbtoDataTable.Rows[i]["FLD_Z"].ToString());
							npcClass.FLD_FreeDrop = (int)dbtoDataTable.Rows[i]["FLD_FreeDrop"];
							MapClass mapClass;
							bool flag3 = World.Map.TryGetValue(npcClass.Rxjh_Map, out mapClass);
							if (flag3)
							{
								mapClass.add(npcClass);
							}
							else
							{
								mapClass = new MapClass();
								mapClass.MapID = npcClass.Rxjh_Map;
								mapClass.add(npcClass);
								World.Map.Add(mapClass.MapID, mapClass);
							}
							bool flag4 = npcClass.FLD_PID >= 10000;
							if (flag4)
							{
								try
								{
									bool flag5 = !World.NpcList.ContainsKey(npcClass.FLD_PID);
									if (flag5)
									{
										World.NpcList.Add(npcClass.FLD_PID, npcClass);
									}
								}
								catch
								{
									goto IL_62D;
								}
							}
							bool flag6 = npcClass.IsNpc == 1 && npcClass.FLD_PID != 5;
							if (flag6)
							{
								bool flag7 = World.NPC_Action_New != 0;
								if (flag7)
								{
									npcClass.enableNpcMove = false;
									npcClass.enableNpcAttack = false;
								}
								else
								{
									npcClass.AutomaticMove.Enabled = false;
									npcClass.AutomaticMove.Close();
									npcClass.AutomaticMove.Dispose();
									npcClass.AutomaticMove = null;
									npcClass.AutomaticAttack.Enabled = false;
									npcClass.AutomaticAttack.Close();
									npcClass.AutomaticAttack.Dispose();
									npcClass.AutomaticAttack = null;
								}
								bool flag8 = npcClass.TuDongHoiSinh != null;
								if (flag8)
								{
									npcClass.TuDongHoiSinh.Enabled = false;
								}
							}
						}
						catch (Exception ex)
						{
							Form1.WriteLine(1, "Tải dữ liệu NPC  lỗi：" + ((ex != null) ? ex.ToString() : null));
						}
						IL_62D:;
					}
					Form1.WriteLine(2, "Tải dữ liệu NPC đã hoàn thành  " + dbtoDataTable.Rows.Count.ToString());
				}
				dbtoDataTable.Dispose();
				DataTable dbtoDataTable2 = DBA.GetDBToDataTable(string.Format("SELECT  *  FROM  TBL_XWWL_NPC_SL", new object[0]), "PublicDb");
				bool flag9 = dbtoDataTable2 != null;
				if (flag9)
				{
					bool flag10 = dbtoDataTable2.Rows.Count == 0;
					if (flag10)
					{
						Form1.WriteLine(2, "Lỗi khi tải dữ liệu NPC----Không có dữ liệu NPC");
					}
					else
					{
						for (int j = 0; j < dbtoDataTable2.Rows.Count; j++)
						{
							try
							{
								NpcClass npcClass2 = new NpcClass();
								npcClass2.FLD_PID = (int)dbtoDataTable2.Rows[j]["FLD_PID"];
								MonSterClss monSterClss;
								bool flag11 = World.MonSter.TryGetValue(npcClass2.FLD_PID, out monSterClss) && npcClass2.FLD_PID >= 10000;
								if (flag11)
								{
									npcClass2.Name = monSterClss.Name;
									npcClass2.Level = monSterClss.Level;
									npcClass2.Rxjh_Exp = monSterClss.Rxjh_Exp;
									npcClass2.IsNpc = monSterClss.FLD_NPC;
									npcClass2.Max_Rxjh_HP = monSterClss.Rxjh_HP;
									npcClass2.Rxjh_HP = monSterClss.Rxjh_HP;
									npcClass2.FLD_AT = monSterClss.FLD_AT;
									npcClass2.FLD_DF = monSterClss.FLD_DF;
									npcClass2.FLD_AUTO = monSterClss.FLD_AUTO;
									npcClass2.FLD_BOSS = monSterClss.FLD_BOSS;
									npcClass2.FLD_NEWTIME = (int)dbtoDataTable2.Rows[j]["FLD_NEWTIME"];
								}
								else
								{
									npcClass2.Name = dbtoDataTable2.Rows[j]["FLD_NAME"].ToString();
									npcClass2.Level = 0;
									npcClass2.Rxjh_Exp = 0;
									npcClass2.IsNpc = 1;
									npcClass2.Max_Rxjh_HP = 32000;
									npcClass2.Rxjh_HP = 32000;
									npcClass2.FLD_AT = 0.0;
									npcClass2.FLD_DF = 0.0;
									npcClass2.FLD_AUTO = 0;
									npcClass2.FLD_BOSS = 0;
									npcClass2.FLD_NEWTIME = 0;
								}
								npcClass2.Rxjh_Map = (int)dbtoDataTable2.Rows[j]["FLD_MID"];
								npcClass2.FLD_FACE1 = float.Parse(dbtoDataTable2.Rows[j]["FLD_FACE0"].ToString());
								npcClass2.FLD_FACE2 = float.Parse(dbtoDataTable2.Rows[j]["FLD_FACE"].ToString());
								npcClass2.Rxjh_X = float.Parse(dbtoDataTable2.Rows[j]["FLD_X"].ToString());
								npcClass2.Rxjh_Y = float.Parse(dbtoDataTable2.Rows[j]["FLD_Y"].ToString());
								npcClass2.Rxjh_Z = float.Parse(dbtoDataTable2.Rows[j]["FLD_Z"].ToString());
								npcClass2.Rxjh_cs_X = float.Parse(dbtoDataTable2.Rows[j]["FLD_X"].ToString());
								npcClass2.Rxjh_cs_Y = float.Parse(dbtoDataTable2.Rows[j]["FLD_Y"].ToString());
								npcClass2.Rxjh_cs_Z = float.Parse(dbtoDataTable2.Rows[j]["FLD_Z"].ToString());
								MapClass mapClass2;
								bool flag12 = World.Map.TryGetValue(npcClass2.Rxjh_Map, out mapClass2);
								if (flag12)
								{
									mapClass2.add(npcClass2);
								}
								else
								{
									mapClass2 = new MapClass();
									mapClass2.MapID = npcClass2.Rxjh_Map;
									mapClass2.add(npcClass2);
									World.Map.Add(mapClass2.MapID, mapClass2);
								}
								bool flag13 = npcClass2.FLD_PID >= 10000;
								if (flag13)
								{
									try
									{
										bool flag14 = !World.NpcList.ContainsKey(npcClass2.FLD_PID);
										if (flag14)
										{
											World.NpcList.Add(npcClass2.FLD_PID, npcClass2);
										}
									}
									catch
									{
										goto IL_B9A;
									}
								}
								bool flag15 = npcClass2.IsNpc == 1 && npcClass2.FLD_PID != 5;
								if (flag15)
								{
									bool flag16 = World.NPC_Action_New != 0;
									if (flag16)
									{
										npcClass2.enableNpcMove = false;
										npcClass2.enableNpcAttack = false;
									}
									else
									{
										npcClass2.AutomaticMove.Enabled = false;
										npcClass2.AutomaticMove.Close();
										npcClass2.AutomaticMove.Dispose();
										npcClass2.AutomaticMove = null;
										npcClass2.AutomaticAttack.Enabled = false;
										npcClass2.AutomaticAttack.Close();
										npcClass2.AutomaticAttack.Dispose();
										npcClass2.AutomaticAttack = null;
									}
									bool flag17 = npcClass2.TuDongHoiSinh != null;
									if (flag17)
									{
										npcClass2.TuDongHoiSinh.Enabled = false;
									}
								}
							}
							catch (Exception ex2)
							{
								Form1.WriteLine(1, "Tải dữ liệu NPC_SL  lỗi：" + ((ex2 != null) ? ex2.ToString() : null));
							}
							IL_B9A:;
						}
						Form1.WriteLine(2, "Tải dữ liệu NPC_SL đã hoàn thành  " + dbtoDataTable2.Rows.Count.ToString());
					}
					dbtoDataTable.Dispose();
					dbtoDataTable2.Dispose();
				}
			}
		}

		// Token: 0x06001405 RID: 5125 RVA: 0x001D8924 File Offset: 0x001D6B24
		[SecureMethod]
		public static void delNpc(int int_0, int int_1)
		{
			try
			{
				List<NpcClass> list = new List<NpcClass>();
				foreach (NpcClass npcClass in MapClass.GetnpcTemplate(int_0).Values)
				{
					bool flag = npcClass.FLD_PID == int_1;
					if (flag)
					{
						list.Add(npcClass);
					}
				}
				bool flag2 = list != null;
				if (flag2)
				{
					foreach (NpcClass npcClass2 in list)
					{
						npcClass2.Dispose();
					}
					list.Clear();
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(2, string.Concat(new object[]
				{
					"Xóa lỗi  [",
					int_1,
					"]error：",
					(ex != null) ? ex.ToString() : null
				}));
			}
		}

		// Token: 0x06001406 RID: 5126 RVA: 0x001D8A40 File Offset: 0x001D6C40
		public static void ClearNPC_InMap(int int_0)
		{
			try
			{
				List<NpcClass> list = new List<NpcClass>();
				foreach (NpcClass npcClass in MapClass.GetnpcTemplate(int_0).Values)
				{
					list.Add(npcClass);
				}
				bool flag = list != null;
				if (flag)
				{
					foreach (NpcClass npcClass2 in list)
					{
						npcClass2.Dispose();
					}
					list.Clear();
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(2, string.Concat(new object[]
				{
					"clear Map lỗi  [",
					int_0,
					"]error：",
					(ex != null) ? ex.ToString() : null
				}));
			}
		}

		// Token: 0x06001407 RID: 5127 RVA: 0x001D8B4C File Offset: 0x001D6D4C
		[SecureMethod]
		public static void delBoss(int int_0, int int_1)
		{
			try
			{
				List<NpcClass> list = new List<NpcClass>();
				foreach (NpcClass npcClass in MapClass.GetnpcTemplate(int_0).Values)
				{
					bool flag = npcClass.FLD_PID == int_1;
					if (flag)
					{
						list.Add(npcClass);
					}
				}
				bool flag2 = list != null;
				if (flag2)
				{
					foreach (NpcClass npcClass2 in list)
					{
						npcClass2.GuiDuLieu_TuVong_MotLanCuaQuaiVat();
					}
					list.Clear();
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(2, string.Concat(new object[]
				{
					"Xóa lỗi  [",
					int_1,
					"]error：",
					(ex != null) ? ex.ToString() : null
				}));
			}
		}

		// Token: 0x06001408 RID: 5128 RVA: 0x001D8C68 File Offset: 0x001D6E68
		public static void delAllBossInMap(int int_0)
		{
			try
			{
				List<NpcClass> list = new List<NpcClass>();
				foreach (NpcClass npcClass in MapClass.GetnpcTemplate(int_0).Values)
				{
					list.Add(npcClass);
				}
				bool flag = list != null;
				if (flag)
				{
					foreach (NpcClass npcClass2 in list)
					{
						npcClass2.GuiDuLieu_TuVong_MotLanCuaQuaiVat();
					}
					list.Clear();
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(2, "delAllBossInMap lỗi  []error：" + ((ex != null) ? ex.ToString() : null));
			}
		}

		// Token: 0x06001409 RID: 5129 RVA: 0x001D8D58 File Offset: 0x001D6F58
		[SecureMethod]
		public static void AddNpc(int int_0, float float_0, float float_1, int int_1, string thanmadaichien = "", float face1 = 0f, float face2 = 0f, int TMDC_Team = 0)
		{
			try
			{
				MonSterClss monSterClss;
				bool flag = World.MonSter.TryGetValue(int_0, out monSterClss);
				if (flag)
				{
					NpcClass npcClass = new NpcClass();
					npcClass.FLD_PID = monSterClss.FLD_PID;
					npcClass.Name = monSterClss.Name;
					npcClass.Level = monSterClss.Level;
					npcClass.Rxjh_Exp = monSterClss.Rxjh_Exp;
					npcClass.Rxjh_X = float_0;
					npcClass.Rxjh_Y = float_1;
					npcClass.Rxjh_Z = 15f;
					npcClass.Rxjh_cs_X = float_0;
					npcClass.Rxjh_cs_Y = float_1;
					npcClass.Rxjh_cs_Z = 15f;
					npcClass.Rxjh_Map = int_1;
					npcClass.IsNpc = 0;
					npcClass.FLD_FACE1 = face1;
					npcClass.FLD_FACE2 = face2;
					npcClass.Max_Rxjh_HP = monSterClss.Rxjh_HP;
					npcClass.Rxjh_HP = monSterClss.Rxjh_HP;
					npcClass.FLD_AT = monSterClss.FLD_AT;
					npcClass.FLD_DF = monSterClss.FLD_DF;
					npcClass.FLD_AUTO = monSterClss.FLD_AUTO;
					npcClass.FLD_BOSS = monSterClss.FLD_BOSS;
					npcClass.FLD_FreeDrop = monSterClss.FLD_FreeDrop;
					npcClass.Rxjh_Evasion = (double)monSterClss.FLD_Evasion;
					npcClass.Rxjh_Accuracy = (double)monSterClss.FLD_Accuracy;
					npcClass.FLD_NEWTIME = 10;
					npcClass.QuaiXuatHien_DuyNhatMotLan = true;
					npcClass.timeNpcDie = DateTime.Now;
					npcClass.timeNpcRevival = DateTime.MinValue;
					bool flag2 = thanmadaichien != "";
					if (flag2)
					{
						npcClass.ThanMaDaiChien = thanmadaichien;
					}
					bool flag3 = TMDC_Team != 0;
					if (flag3)
					{
						npcClass.ThanMaDaiChienTeam = TMDC_Team;
					}
					MapClass mapClass;
					bool flag4 = World.Map.TryGetValue(npcClass.Rxjh_Map, out mapClass);
					if (flag4)
					{
						mapClass.add(npcClass);
					}
					else
					{
						MapClass mapClass2 = new MapClass();
						mapClass2.MapID = npcClass.Rxjh_Map;
						mapClass2.add(npcClass);
						World.Map.Add(mapClass2.MapID, mapClass2);
					}
					npcClass.GetRangePlayersSendIncreaseQuantityPackage();
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(2, string.Concat(new object[]
				{
					"Tăng cường đổ lỗi  [",
					int_0,
					"]error：",
					(ex != null) ? ex.ToString() : null
				}));
			}
		}

		// Token: 0x0600140A RID: 5130 RVA: 0x001D8FA0 File Offset: 0x001D71A0
		public static void AddBossMap(int int_0, float float_0, float float_1, int int_1, int TBKillBoss = 0)
		{
			try
			{
				MonSterClss monSterClss;
				bool flag = World.MonSter.TryGetValue(int_0, out monSterClss);
				if (flag)
				{
					NpcClass npcClass = new NpcClass();
					npcClass.FLD_PID = monSterClss.FLD_PID;
					npcClass.Name = monSterClss.Name;
					npcClass.Level = monSterClss.Level;
					npcClass.Rxjh_Exp = monSterClss.Rxjh_Exp;
					npcClass.Rxjh_X = float_0;
					npcClass.Rxjh_Y = float_1;
					npcClass.Rxjh_Z = 15f;
					npcClass.Rxjh_cs_X = float_0;
					npcClass.Rxjh_cs_Y = float_1;
					npcClass.Rxjh_cs_Z = 15f;
					npcClass.Rxjh_Map = int_1;
					npcClass.IsNpc = 0;
					npcClass.FLD_FACE1 = 0f;
					npcClass.FLD_FACE2 = 0f;
					npcClass.Max_Rxjh_HP = monSterClss.Rxjh_HP;
					npcClass.Rxjh_HP = monSterClss.Rxjh_HP;
					npcClass.FLD_AT = monSterClss.FLD_AT;
					npcClass.FLD_DF = monSterClss.FLD_DF;
					npcClass.FLD_AUTO = monSterClss.FLD_AUTO;
					npcClass.FLD_BOSS = monSterClss.FLD_BOSS;
					npcClass.FLD_FreeDrop = monSterClss.FLD_FreeDrop;
					npcClass.Rxjh_Evasion = (double)monSterClss.FLD_Evasion;
					npcClass.Rxjh_Accuracy = (double)monSterClss.FLD_Accuracy;
					npcClass.FLD_NEWTIME = 10;
					npcClass.QuaiXuatHien_DuyNhatMotLan = true;
					npcClass.timeNpcDie = DateTime.Now;
					npcClass.timeNpcRevival = DateTime.MinValue;
					npcClass.TBKillBoss = TBKillBoss;
					MapClass mapClass;
					bool flag2 = World.Map.TryGetValue(npcClass.Rxjh_Map, out mapClass);
					if (flag2)
					{
						mapClass.add(npcClass);
					}
					else
					{
						MapClass mapClass2 = new MapClass();
						mapClass2.MapID = npcClass.Rxjh_Map;
						mapClass2.add(npcClass);
						World.Map.Add(mapClass2.MapID, mapClass2);
					}
					npcClass.GetRangePlayersSendIncreaseQuantityPackage();
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(2, string.Concat(new object[]
				{
					"Tăng cường đổ lỗi  [",
					int_0,
					"]error：",
					(ex != null) ? ex.ToString() : null
				}));
			}
		}

		// Token: 0x0600140B RID: 5131 RVA: 0x001D91C8 File Offset: 0x001D73C8
		public static void AddNpcThanNu(int int_0, float float_0, float float_1, int int_1, string name = "", int TeamID = 0)
		{
			try
			{
				MonSterClss monSterClss;
				bool flag = World.MonSter.TryGetValue(int_0, out monSterClss);
				if (flag)
				{
					NpcClass npcClass = new NpcClass();
					npcClass.FLD_PID = monSterClss.FLD_PID;
					npcClass.Name = monSterClss.Name;
					npcClass.Level = monSterClss.Level;
					npcClass.Rxjh_Exp = monSterClss.Rxjh_Exp;
					npcClass.Rxjh_X = float_0;
					npcClass.Rxjh_Y = float_1;
					npcClass.Rxjh_Z = 15f;
					npcClass.Rxjh_cs_X = float_0;
					npcClass.Rxjh_cs_Y = float_1;
					npcClass.Rxjh_cs_Z = 15f;
					npcClass.Rxjh_Map = int_1;
					npcClass.IsNpc = 1;
					npcClass.FLD_FACE1 = 0f;
					npcClass.FLD_FACE2 = 0f;
					npcClass.Max_Rxjh_HP = monSterClss.Rxjh_HP;
					npcClass.Rxjh_HP = monSterClss.Rxjh_HP;
					npcClass.FLD_AT = monSterClss.FLD_AT;
					npcClass.FLD_DF = monSterClss.FLD_DF;
					npcClass.FLD_AUTO = monSterClss.FLD_AUTO;
					npcClass.FLD_BOSS = monSterClss.FLD_BOSS;
					npcClass.FLD_FreeDrop = monSterClss.FLD_FreeDrop;
					npcClass.Rxjh_Evasion = (double)monSterClss.FLD_Evasion;
					npcClass.Rxjh_Accuracy = (double)monSterClss.FLD_Accuracy;
					npcClass.FLD_NEWTIME = 10;
					npcClass.QuaiXuatHien_DuyNhatMotLan = true;
					npcClass.timeNpcDie = DateTime.Now;
					npcClass.timeNpcRevival = DateTime.MinValue;
					npcClass.Support_X = float_0;
					npcClass.Support_Y = float_1;
					bool flag2 = name != "";
					if (flag2)
					{
						npcClass.Support_Name = name;
					}
					bool flag3 = TeamID != 0;
					if (flag3)
					{
						npcClass.Support_TeamID = TeamID;
					}
					MapClass mapClass;
					bool flag4 = World.Map.TryGetValue(npcClass.Rxjh_Map, out mapClass);
					if (flag4)
					{
						mapClass.add(npcClass);
					}
					else
					{
						MapClass mapClass2 = new MapClass();
						mapClass2.MapID = npcClass.Rxjh_Map;
						mapClass2.add(npcClass);
						World.Map.Add(mapClass2.MapID, mapClass2);
					}
					npcClass.GetRangePlayersSendIncreaseQuantityPackage();
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(2, string.Concat(new object[]
				{
					"Tăng cường đổ lỗi  [",
					int_0,
					"]error：",
					(ex != null) ? ex.ToString() : null
				}));
			}
		}

		// Token: 0x0600140C RID: 5132 RVA: 0x001D9424 File Offset: 0x001D7624
		public static void AddNpcPHTD(int int_0, float float_0, float float_1, int int_1, int PHTD_Point = 0)
		{
			try
			{
				MonSterClss monSterClss;
				bool flag = World.MonSter.TryGetValue(int_0, out monSterClss);
				if (flag)
				{
					NpcClass npcClass = new NpcClass();
					npcClass.FLD_PID = monSterClss.FLD_PID;
					npcClass.Name = monSterClss.Name;
					npcClass.Level = monSterClss.Level;
					npcClass.Rxjh_Exp = monSterClss.Rxjh_Exp;
					npcClass.Rxjh_X = float_0;
					npcClass.Rxjh_Y = float_1;
					npcClass.Rxjh_Z = 15f;
					npcClass.Rxjh_cs_X = float_0;
					npcClass.Rxjh_cs_Y = float_1;
					npcClass.Rxjh_cs_Z = 15f;
					npcClass.Rxjh_Map = int_1;
					npcClass.IsNpc = 0;
					npcClass.FLD_FACE1 = 0f;
					npcClass.FLD_FACE2 = 0f;
					npcClass.Max_Rxjh_HP = monSterClss.Rxjh_HP;
					npcClass.Rxjh_HP = monSterClss.Rxjh_HP;
					npcClass.FLD_AT = monSterClss.FLD_AT;
					npcClass.FLD_DF = monSterClss.FLD_DF;
					npcClass.FLD_AUTO = monSterClss.FLD_AUTO;
					npcClass.FLD_BOSS = monSterClss.FLD_BOSS;
					npcClass.FLD_FreeDrop = monSterClss.FLD_FreeDrop;
					npcClass.Rxjh_Evasion = (double)monSterClss.FLD_Evasion;
					npcClass.Rxjh_Accuracy = (double)monSterClss.FLD_Accuracy;
					npcClass.FLD_NEWTIME = 10;
					npcClass.QuaiXuatHien_DuyNhatMotLan = true;
					npcClass.timeNpcDie = DateTime.Now;
					npcClass.timeNpcRevival = DateTime.MinValue;
					npcClass.PhongHoThanDienPoint = PHTD_Point;
					MapClass mapClass;
					bool flag2 = World.Map.TryGetValue(npcClass.Rxjh_Map, out mapClass);
					if (flag2)
					{
						mapClass.add(npcClass);
					}
					else
					{
						MapClass mapClass2 = new MapClass();
						mapClass2.MapID = npcClass.Rxjh_Map;
						mapClass2.add(npcClass);
						World.Map.Add(mapClass2.MapID, mapClass2);
					}
					npcClass.GetRangePlayersSendIncreaseQuantityPackage();
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(2, string.Concat(new object[]
				{
					"Tăng cường đổ lỗi  [",
					int_0,
					"]error：",
					(ex != null) ? ex.ToString() : null
				}));
			}
		}

		// Token: 0x0600140D RID: 5133 RVA: 0x001D964C File Offset: 0x001D784C
		[SecureMethod]
		public static void SetOpenChestClass()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT * FROM TBL_OPEN_CHEST", new object[0]), "PublicDb");
			bool flag = dbtoDataTable != null;
			if (flag)
			{
				bool flag2 = dbtoDataTable.Rows.Count == 0;
				if (flag2)
				{
					Form1.WriteLine(1, "TBL_OPEN_CHEST ---- no data");
				}
				else
				{
					World.List_Chest.Clear();
					for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
					{
						OpenChestClass openChestClass = new OpenChestClass();
						openChestClass.ID = (int)dbtoDataTable.Rows[i]["ID"];
						openChestClass.CHEST_ID = (int)dbtoDataTable.Rows[i]["CHEST_ID"];
						openChestClass.CHEST_NAME = dbtoDataTable.Rows[i]["CHEST_NAME"].ToString();
						openChestClass.ITEM_NAME = dbtoDataTable.Rows[i]["ITEM_NAME"].ToString();
						openChestClass.FLD_ITEM = dbtoDataTable.Rows[i]["FLD_ITEM"].ToString();
						openChestClass.FLD_LEVEL = dbtoDataTable.Rows[i]["FLD_LEVEL"].ToString();
						openChestClass.FLD_JOB = dbtoDataTable.Rows[i]["FLD_JOB"].ToString();
						openChestClass.FLD_JOB_LEVEL = (int)dbtoDataTable.Rows[i]["FLD_JOB_LEVEL"];
						openChestClass.FLD_GENDER = (int)dbtoDataTable.Rows[i]["FLD_GENDER"];
						openChestClass.FLD_FORCE = (int)dbtoDataTable.Rows[i]["FLD_FORCE"];
						openChestClass.FLD_PP = (int)dbtoDataTable.Rows[i]["FLD_PP"];
						World.List_Chest.Add(i, openChestClass);
					}
					Form1.WriteLine(2, "Load TBL_OPEN_CHEST: " + dbtoDataTable.Rows.Count.ToString());
				}
				dbtoDataTable.Dispose();
			}
		}

		// Token: 0x0600140E RID: 5134 RVA: 0x001D989C File Offset: 0x001D7A9C
		[SecureMethod]
		public static void SetPillClass()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT * FROM TBL_Pill", new object[0]), "PublicDb");
			bool flag = dbtoDataTable != null;
			if (flag)
			{
				bool flag2 = dbtoDataTable.Rows.Count == 0;
				if (flag2)
				{
					Form1.WriteLine(1, "TBL_Pill ---- no data");
				}
				else
				{
					World.PillClass.Clear();
					World.List_Pill_TangHoaNew.Clear();
					for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
					{
						PillClass pillClass = new PillClass();
						pillClass.ID = (int)dbtoDataTable.Rows[i]["ID"];
						pillClass.Pill_ID = (int)dbtoDataTable.Rows[i]["Pill_ID"];
						pillClass.Pill_Name = dbtoDataTable.Rows[i]["Pill_Name"].ToString();
						pillClass.Level_Use = dbtoDataTable.Rows[i]["Level_Use"].ToString();
						pillClass.Bonus_HP = (int)dbtoDataTable.Rows[i]["Bonus_HP"];
						pillClass.Bonus_HpPercent = (int)dbtoDataTable.Rows[i]["Bonus_HpPercent"];
						pillClass.Bonus_MP = (int)dbtoDataTable.Rows[i]["Bonus_MP"];
						pillClass.Bonus_MpPercent = (int)dbtoDataTable.Rows[i]["Bonus_MpPercent"];
						pillClass.Bonus_ATK = (int)dbtoDataTable.Rows[i]["Bonus_ATK"];
						pillClass.Bonus_AtkPercent = (int)dbtoDataTable.Rows[i]["Bonus_AtkPercent"];
						pillClass.Bonus_DF = (int)dbtoDataTable.Rows[i]["Bonus_DF"];
						pillClass.Bonus_DfPercent = (int)dbtoDataTable.Rows[i]["Bonus_DfPercent"];
						pillClass.Bonus_Accuracy = (int)dbtoDataTable.Rows[i]["Bonus_Accuracy"];
						pillClass.Bonus_AccuPercent = (int)dbtoDataTable.Rows[i]["Bonus_AccuPercent"];
						pillClass.Bonus_Evasion = (int)dbtoDataTable.Rows[i]["Bonus_Evasion"];
						pillClass.Bonus_EvaPercent = (int)dbtoDataTable.Rows[i]["Bonus_EvaPercent"];
						pillClass.Bonus_AtkSkillPercent = (int)dbtoDataTable.Rows[i]["Bonus_AtkSkillPercent"];
						pillClass.Bonus_DfSkill = (int)dbtoDataTable.Rows[i]["Bonus_DfSkill"];
						pillClass.Bonus_Lucky = (int)dbtoDataTable.Rows[i]["Bonus_Lucky"];
						pillClass.Bonus_GoldPercent = (int)dbtoDataTable.Rows[i]["Bonus_GoldPercent"];
						pillClass.Bonus_Abilities = (int)dbtoDataTable.Rows[i]["Bonus_Abilities"];
						pillClass.Bonus_ExpPercent = (int)dbtoDataTable.Rows[i]["Bonus_ExpPercent"];
						pillClass.Bonus_DropPercent = (int)dbtoDataTable.Rows[i]["Bonus_DropPercent"];
						pillClass.Bonus_DiemHoangKim = (int)dbtoDataTable.Rows[i]["Bonus_DiemHoangKim"];
						pillClass.Upgrade_Weapon = (int)dbtoDataTable.Rows[i]["Upgrade_Weapon"];
						pillClass.Upgrade_Armor = (int)dbtoDataTable.Rows[i]["Upgrade_Armor"];
						pillClass.Bonus_DfSkillPercent = (int)dbtoDataTable.Rows[i]["Bonus_DfSkillPercent"];
						pillClass.Pill_Time = (int)dbtoDataTable.Rows[i]["Pill_Time"];
						pillClass.Pill_Days = (int)dbtoDataTable.Rows[i]["Pill_Days"];
						pillClass.Public_Pill = (int)dbtoDataTable.Rows[i]["Public_Pill"];
						pillClass.Pill_Merge = (int)dbtoDataTable.Rows[i]["Pill_Merge"];
						pillClass.Cant_Use = dbtoDataTable.Rows[i]["Cant_Use"].ToString();
						pillClass.On_Off = (int)dbtoDataTable.Rows[i]["On_Off"];
						pillClass.Hatch_Item = (int)dbtoDataTable.Rows[i]["Hatch_Item"];
						bool flag3 = World.SuDung_HeThong_TangHoaMoi == 1;
						if (flag3)
						{
							pillClass.TangHoa = (int)dbtoDataTable.Rows[i]["TangHoa"];
							bool flag4 = pillClass.TangHoa != 0 && !World.List_Pill_TangHoaNew.ContainsKey(pillClass.TangHoa);
							if (flag4)
							{
								World.List_Pill_TangHoaNew.Add(pillClass.TangHoa, pillClass.Pill_ID);
							}
						}
						World.PillClass.Add(pillClass.Pill_ID, pillClass);
					}
					Form1.WriteLine(2, "Load TBL_Pill: " + dbtoDataTable.Rows.Count.ToString());
					bool flag5 = World.SuDung_HeThong_TangHoaMoi == 1;
					if (flag5)
					{
						Form1.WriteLine(2, "List_Pill_TangHoaNew : " + World.List_Pill_TangHoaNew.Count.ToString());
					}
				}
				dbtoDataTable.Dispose();
			}
		}

		// Token: 0x0600140F RID: 5135 RVA: 0x001D9EC8 File Offset: 0x001D80C8
		public static void SetHatchItem()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT * FROM TBL_HatchItem", new object[0]), "PublicDb");
			bool flag = dbtoDataTable != null;
			if (flag)
			{
				bool flag2 = dbtoDataTable.Rows.Count == 0;
				if (flag2)
				{
					Form1.WriteLine(1, "TBL_HatchItem ---- no data");
				}
				else
				{
					World.List_HatchItem.Clear();
					for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
					{
						HatchItemClass hatchItemClass = new HatchItemClass();
						hatchItemClass.ID = (int)dbtoDataTable.Rows[i]["ID"];
						hatchItemClass.FLD_PID = (int)dbtoDataTable.Rows[i]["FLD_PID"];
						hatchItemClass.FLD_NAME = dbtoDataTable.Rows[i]["FLD_NAME"].ToString();
						hatchItemClass.FLD_PIDX = (int)dbtoDataTable.Rows[i]["FLD_PIDX"];
						hatchItemClass.FLD_NAMEX = dbtoDataTable.Rows[i]["FLD_NAMEX"].ToString();
						hatchItemClass.FLD_Number = (int)dbtoDataTable.Rows[i]["FLD_Number"];
						hatchItemClass.FLD_PP = (int)dbtoDataTable.Rows[i]["FLD_PP"];
						hatchItemClass.FLD_MAGIC0 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC0"];
						hatchItemClass.FLD_MAGIC1 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC1"];
						hatchItemClass.FLD_MAGIC2 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC2"];
						hatchItemClass.FLD_MAGIC3 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC3"];
						hatchItemClass.FLD_MAGIC4 = (int)dbtoDataTable.Rows[i]["FLD_MAGIC4"];
						hatchItemClass.FLD_LowSoul = (int)dbtoDataTable.Rows[i]["FLD_LowSoul"];
						hatchItemClass.FLD_Quality = (int)dbtoDataTable.Rows[i]["FLD_Quality"];
						hatchItemClass.FLD_MedSoul = (int)dbtoDataTable.Rows[i]["FLD_MedSoul"];
						hatchItemClass.FLD_Lock = (int)dbtoDataTable.Rows[i]["FLD_Lock"];
						hatchItemClass.FLD_ExpiryDate = (int)dbtoDataTable.Rows[i]["FLD_ExpiryDate"];
						hatchItemClass.FLD_Announce = (int)dbtoDataTable.Rows[i]["FLD_Announce"];
						World.List_HatchItem.Add(hatchItemClass.ID, hatchItemClass);
					}
					Form1.WriteLine(2, "Load TBL_HatchItem: " + dbtoDataTable.Rows.Count.ToString());
				}
				dbtoDataTable.Dispose();
			}
		}

		// Token: 0x06001410 RID: 5136 RVA: 0x001DA214 File Offset: 0x001D8414
		public static void SetRebornClass()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT * FROM TBL_RebornSettings ORDER BY Reborn_Times DESC", new object[0]), "PublicDb");
			bool flag = dbtoDataTable != null;
			if (flag)
			{
				bool flag2 = dbtoDataTable.Rows.Count == 0;
				if (flag2)
				{
					Form1.WriteLine(1, "TBL_RebornSettings ---- no data");
				}
				else
				{
					World.SetReborn.Clear();
					for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
					{
						RebornClass rebornClass = new RebornClass();
						rebornClass.ID = (int)dbtoDataTable.Rows[i]["ID"];
						rebornClass.Reborn_Times = (int)dbtoDataTable.Rows[i]["Reborn_Times"];
						rebornClass.Reborn_Level = (int)dbtoDataTable.Rows[i]["Reborn_Level"];
						rebornClass.Reborn_Level_Down = (int)dbtoDataTable.Rows[i]["Reborn_Level_Down"];
						rebornClass.Item_Request = dbtoDataTable.Rows[i]["Item_Request"].ToString();
						rebornClass.Bonus_HP = (int)dbtoDataTable.Rows[i]["Bonus_HP"];
						rebornClass.Bonus_ATK = (int)dbtoDataTable.Rows[i]["Bonus_ATK"];
						rebornClass.Bonus_DF = (int)dbtoDataTable.Rows[i]["Bonus_DF"];
						rebornClass.Bonus_WX = (int)dbtoDataTable.Rows[i]["Bonus_WX"];
						rebornClass.Bonus_Gold = (int)dbtoDataTable.Rows[i]["Bonus_Gold"];
						rebornClass.Bonus_Cash = (int)dbtoDataTable.Rows[i]["Bonus_Cash"];
						rebornClass.Bonus_VoHoang = (int)dbtoDataTable.Rows[i]["Bonus_VoHoang"];
						rebornClass.Item_Rewards = dbtoDataTable.Rows[i]["Item_Rewards"].ToString();
						World.SetReborn.Add(i, rebornClass);
					}
					Form1.WriteLine(2, "Load TBL_RebornSettings: " + dbtoDataTable.Rows.Count.ToString());
				}
				dbtoDataTable.Dispose();
			}
		}

		// Token: 0x06001411 RID: 5137 RVA: 0x001DA4A8 File Offset: 0x001D86A8
		public static void SetBuffGuildLevelClass()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT * FROM TBL_BuffOfGuild", new object[0]), "PublicDb");
			bool flag = dbtoDataTable != null;
			if (flag)
			{
				bool flag2 = dbtoDataTable.Rows.Count == 0;
				if (flag2)
				{
					Form1.WriteLine(1, "TBL_BuffOfGuild ---- no data");
				}
				else
				{
					World.List_BuffGuild.Clear();
					for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
					{
						BuffGuildLevelClass buffGuildLevelClass = new BuffGuildLevelClass();
						buffGuildLevelClass.ID = (int)dbtoDataTable.Rows[i]["ID"];
						buffGuildLevelClass.Guild_Level = (int)dbtoDataTable.Rows[i]["Guild_Level"];
						buffGuildLevelClass.Bonus_HP = (int)dbtoDataTable.Rows[i]["Bonus_HP"];
						buffGuildLevelClass.Bonus_MP = (int)dbtoDataTable.Rows[i]["Bonus_MP"];
						buffGuildLevelClass.Bonus_ATK = (int)dbtoDataTable.Rows[i]["Bonus_ATK"];
						buffGuildLevelClass.Bonus_DF = (int)dbtoDataTable.Rows[i]["Bonus_DF"];
						buffGuildLevelClass.Bonus_Percent_ATKSkill = (int)dbtoDataTable.Rows[i]["Bonus_Percent_ATKSkill"];
						buffGuildLevelClass.Bonus_DefSkill = (int)dbtoDataTable.Rows[i]["Bonus_DefSkill"];
						buffGuildLevelClass.Bonus_Abilities = (int)dbtoDataTable.Rows[i]["Bonus_Abilities"];
						buffGuildLevelClass.Bonus_Percent_Exp = (int)dbtoDataTable.Rows[i]["Bonus_Percent_Exp"];
						buffGuildLevelClass.Bonus_Percent_Lucky = (int)dbtoDataTable.Rows[i]["Bonus_Percent_Lucky"];
						buffGuildLevelClass.Bonus_Percent_Drop = (int)dbtoDataTable.Rows[i]["Bonus_Percent_Drop"];
						buffGuildLevelClass.Bonus_Percent_DropGold = (int)dbtoDataTable.Rows[i]["Bonus_Percent_DropGold"];
						World.List_BuffGuild.Add(buffGuildLevelClass.ID, buffGuildLevelClass);
					}
					Form1.WriteLine(2, "Load TBL_BuffOfGuild: " + dbtoDataTable.Rows.Count.ToString());
				}
				dbtoDataTable.Dispose();
			}
		}

		// Token: 0x06001412 RID: 5138 RVA: 0x001DA744 File Offset: 0x001D8944
		public static void Set_UpgradeQualityJewelry()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT * FROM TBL_UpgradeQualityJewelry", new object[0]), "PublicDb");
			bool flag = dbtoDataTable != null;
			if (flag)
			{
				bool flag2 = dbtoDataTable.Rows.Count == 0;
				if (flag2)
				{
					Form1.WriteLine(1, "TBL_UpgradeQualityJewelry ---- no data");
				}
				else
				{
					World.ListUpQualityJewelry.Clear();
					for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
					{
						UpgradeQualityJewelryClass upgradeQualityJewelryClass = new UpgradeQualityJewelryClass();
						upgradeQualityJewelryClass.ID = (int)dbtoDataTable.Rows[i]["ID"];
						upgradeQualityJewelryClass.FLD_PID = (int)dbtoDataTable.Rows[i]["FLD_PID"];
						upgradeQualityJewelryClass.FLD_NAME = dbtoDataTable.Rows[i]["FLD_NAME"].ToString();
						upgradeQualityJewelryClass.FLD_Magic1 = (int)dbtoDataTable.Rows[i]["FLD_Magic1"];
						upgradeQualityJewelryClass.FLD_Magic2 = (int)dbtoDataTable.Rows[i]["FLD_Magic2"];
						upgradeQualityJewelryClass.FLD_Magic3 = (int)dbtoDataTable.Rows[i]["FLD_Magic3"];
						upgradeQualityJewelryClass.FLD_Magic4 = (int)dbtoDataTable.Rows[i]["FLD_Magic4"];
						upgradeQualityJewelryClass.FLD_Quality = (int)dbtoDataTable.Rows[i]["FLD_Quality"];
						World.ListUpQualityJewelry.Add(upgradeQualityJewelryClass.ID, upgradeQualityJewelryClass);
					}
					Form1.WriteLine(2, "Load TBL_UpgradeQualityJewelry: " + dbtoDataTable.Rows.Count.ToString());
				}
				dbtoDataTable.Dispose();
			}
		}

		// Token: 0x06001413 RID: 5139 RVA: 0x001DA930 File Offset: 0x001D8B30
		public static void Set_TMDCRewards()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT * FROM TBL_TMDC_RewardSettings", new object[0]), "PublicDb");
			bool flag = dbtoDataTable != null;
			if (flag)
			{
				bool flag2 = dbtoDataTable.Rows.Count == 0;
				if (flag2)
				{
					Form1.WriteLine(1, "TBL_TMDC_RewardSettings ---- no data");
				}
				else
				{
					World.List_TMDCRewards.Clear();
					for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
					{
						TMDCRewardSettingsClass tmdcrewardSettingsClass = new TMDCRewardSettingsClass();
						tmdcrewardSettingsClass.ID = (int)dbtoDataTable.Rows[i]["ID"];
						tmdcrewardSettingsClass.Top = (int)dbtoDataTable.Rows[i]["Top"];
						tmdcrewardSettingsClass.Team = (int)dbtoDataTable.Rows[i]["Team"];
						tmdcrewardSettingsClass.Reward_Name = dbtoDataTable.Rows[i]["Reward_Name"].ToString();
						tmdcrewardSettingsClass.Bonus_VoHuan = (int)dbtoDataTable.Rows[i]["Bonus_VoHuan"];
						tmdcrewardSettingsClass.Bonus_VoHoang = (int)dbtoDataTable.Rows[i]["Bonus_VoHoang"];
						tmdcrewardSettingsClass.Bonus_Gold = (int)dbtoDataTable.Rows[i]["Bonus_Gold"];
						tmdcrewardSettingsClass.Bonus_Cash = (int)dbtoDataTable.Rows[i]["Bonus_Cash"];
						tmdcrewardSettingsClass.Bonus_Item = dbtoDataTable.Rows[i]["Bonus_Item"].ToString();
						tmdcrewardSettingsClass.Win_Lose_Draw = (int)dbtoDataTable.Rows[i]["Win_Lose_Draw"];
						World.List_TMDCRewards.Add(tmdcrewardSettingsClass.ID, tmdcrewardSettingsClass);
					}
					Form1.WriteLine(2, "Load TBL_TMDC_RewardSettings: " + dbtoDataTable.Rows.Count.ToString());
				}
				dbtoDataTable.Dispose();
			}
		}

		// Token: 0x06001414 RID: 5140 RVA: 0x001DAB64 File Offset: 0x001D8D64
		public static void Set_ForceWarRewards()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT * FROM TBL_ForceWar_Rewards", new object[0]), "PublicDb");
			bool flag = dbtoDataTable != null;
			if (flag)
			{
				bool flag2 = dbtoDataTable.Rows.Count == 0;
				if (flag2)
				{
					Form1.WriteLine(1, "TBL_ForceWar_Rewards ---- no data");
				}
				else
				{
					World.List_ForceWarRewards.Clear();
					for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
					{
						ForceWarRewardsClass forceWarRewardsClass = new ForceWarRewardsClass();
						forceWarRewardsClass.ID = (int)dbtoDataTable.Rows[i]["ID"];
						forceWarRewardsClass.Top = (int)dbtoDataTable.Rows[i]["Top"];
						forceWarRewardsClass.Force = (int)dbtoDataTable.Rows[i]["Force"];
						forceWarRewardsClass.Reward_Name = dbtoDataTable.Rows[i]["Reward_Name"].ToString();
						forceWarRewardsClass.Bonus_VoHuan = (int)dbtoDataTable.Rows[i]["Bonus_VoHuan"];
						forceWarRewardsClass.Bonus_VoHoang = (int)dbtoDataTable.Rows[i]["Bonus_VoHoang"];
						forceWarRewardsClass.Bonus_Gold = (int)dbtoDataTable.Rows[i]["Bonus_Gold"];
						forceWarRewardsClass.Bonus_Cash = (int)dbtoDataTable.Rows[i]["Bonus_Cash"];
						forceWarRewardsClass.Bonus_Item = dbtoDataTable.Rows[i]["Bonus_Item"].ToString();
						forceWarRewardsClass.Win_Lose_Draw = (int)dbtoDataTable.Rows[i]["Win_Lose_Draw"];
						World.List_ForceWarRewards.Add(forceWarRewardsClass.ID, forceWarRewardsClass);
					}
					Form1.WriteLine(2, "Load TBL_ForceWar_Rewards: " + dbtoDataTable.Rows.Count.ToString());
				}
				dbtoDataTable.Dispose();
			}
		}

		// Token: 0x06001415 RID: 5141 RVA: 0x001DAD98 File Offset: 0x001D8F98
		public static void Set_RewardEventSetting()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT * FROM TBL_RewardEvent_Settings", new object[0]), "GameServer");
			bool flag = dbtoDataTable != null;
			if (flag)
			{
				bool flag2 = dbtoDataTable.Rows.Count == 0;
				if (flag2)
				{
					Form1.WriteLine(1, "TBL_RewardEvent_Settings ---- no data");
				}
				else
				{
					World.List_RewardEventSetting.Clear();
					for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
					{
						RewardEventSettingClass rewardEventSettingClass = new RewardEventSettingClass();
						rewardEventSettingClass.ID = (int)dbtoDataTable.Rows[i]["ID"];
						rewardEventSettingClass.FLD_NAME = dbtoDataTable.Rows[i]["FLD_NAME"].ToString();
						rewardEventSettingClass.FLD_RANK = (int)dbtoDataTable.Rows[i]["FLD_RANK"];
						rewardEventSettingClass.FLD_GOLD = (int)dbtoDataTable.Rows[i]["FLD_GOLD"];
						rewardEventSettingClass.FLD_CASH = (int)dbtoDataTable.Rows[i]["FLD_CASH"];
						rewardEventSettingClass.FLD_VoHuan = (int)dbtoDataTable.Rows[i]["FLD_VoHuan"];
						rewardEventSettingClass.FLD_VoHoang = (int)dbtoDataTable.Rows[i]["FLD_VoHoang"];
						rewardEventSettingClass.FLD_Item = dbtoDataTable.Rows[i]["FLD_Item"].ToString();
						rewardEventSettingClass.FLD_EventCode = dbtoDataTable.Rows[i]["FLD_EventCode"].ToString();
						World.List_RewardEventSetting.Add(rewardEventSettingClass.ID, rewardEventSettingClass);
					}
					Form1.WriteLine(2, "Load TBL_RewardEvent_Settings: " + dbtoDataTable.Rows.Count.ToString());
				}
				dbtoDataTable.Dispose();
			}
		}

		// Token: 0x06001416 RID: 5142 RVA: 0x001DAFA8 File Offset: 0x001D91A8
		public static void Set_ThietLapHinhPhatDiemToiAc()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT * FROM TBL_ThietLap_HinhPhatDiemToiAc ORDER BY DiemSo_ToiAc ASC", new object[0]), "PublicDb");
			bool flag = dbtoDataTable != null;
			if (flag)
			{
				bool flag2 = dbtoDataTable.Rows.Count == 0;
				if (flag2)
				{
					Form1.WriteLine(1, "TBL_ThietLap_HinhPhatDiemToiAc ---- no data");
				}
				else
				{
					World.List_HinhPhatDiemToiAc.Clear();
					for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
					{
						ThietLap_HinhPhatDiemToiAcClass thietLap_HinhPhatDiemToiAcClass = new ThietLap_HinhPhatDiemToiAcClass();
						thietLap_HinhPhatDiemToiAcClass.ID = (int)dbtoDataTable.Rows[i]["ID"];
						thietLap_HinhPhatDiemToiAcClass.CapDo_ToiAc = (int)dbtoDataTable.Rows[i]["CapDo_ToiAc"];
						thietLap_HinhPhatDiemToiAcClass.DiemSo_ToiAc = (int)dbtoDataTable.Rows[i]["DiemSo_ToiAc"];
						thietLap_HinhPhatDiemToiAcClass.Giam_DropExp_Percent = (int)dbtoDataTable.Rows[i]["Giam_DropExp_Percent"];
						thietLap_HinhPhatDiemToiAcClass.Giam_DropGold_Percent = (int)dbtoDataTable.Rows[i]["Giam_DropGold_Percent"];
						thietLap_HinhPhatDiemToiAcClass.Giam_SellGold_Percent = (int)dbtoDataTable.Rows[i]["Giam_SellGold_Percent"];
						thietLap_HinhPhatDiemToiAcClass.Cam_NoiChuyen_VoiNPC = (int)dbtoDataTable.Rows[i]["Cam_NoiChuyen_VoiNPC"];
						thietLap_HinhPhatDiemToiAcClass.Cam_VaoKenhNonPK = (int)dbtoDataTable.Rows[i]["Cam_VaoKenhNonPK"];
						thietLap_HinhPhatDiemToiAcClass.TruyNaToanServer = (int)dbtoDataTable.Rows[i]["TruyNaToanServer"];
						thietLap_HinhPhatDiemToiAcClass.Cam_BatPK = (int)dbtoDataTable.Rows[i]["Cam_BatPK"];
						World.List_HinhPhatDiemToiAc.Add(thietLap_HinhPhatDiemToiAcClass.CapDo_ToiAc, thietLap_HinhPhatDiemToiAcClass);
					}
					Form1.WriteLine(2, "Load TBL_ThietLap_HinhPhatDiemToiAc: " + dbtoDataTable.Rows.Count.ToString());
				}
				dbtoDataTable.Dispose();
			}
		}

		// Token: 0x06001417 RID: 5143 RVA: 0x001DB1DC File Offset: 0x001D93DC
		public static void Set_HonChienReward()
		{
			World.List_HonChienReward.Clear();
			foreach (RewardEventSettingClass rewardEventSettingClass in World.List_RewardEventSetting.Values)
			{
				bool flag = rewardEventSettingClass.FLD_EventCode == "HonChienNMH";
				if (flag)
				{
					World.List_HonChienReward.Add(rewardEventSettingClass.FLD_RANK, rewardEventSettingClass);
				}
			}
			Form1.WriteLine(2, "Load List_HonChienReward: " + World.List_HonChienReward.Count.ToString());
		}

		// Token: 0x06001418 RID: 5144 RVA: 0x001DB288 File Offset: 0x001D9488
		public static void SetItemOptionClass()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT * FROM TBL_ItemOption", new object[0]), "PublicDb");
			bool flag = dbtoDataTable != null;
			if (flag)
			{
				bool flag2 = dbtoDataTable.Rows.Count == 0;
				if (flag2)
				{
					Form1.WriteLine(1, "TBL_ItemOption ---- no data");
				}
				else
				{
					World.ListItemOption.Clear();
					for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
					{
						ItemOptionClass itemOptionClass = new ItemOptionClass();
						itemOptionClass.ID = (int)dbtoDataTable.Rows[i]["ID"];
						itemOptionClass.FLD_PID = (int)dbtoDataTable.Rows[i]["FLD_PID"];
						itemOptionClass.FLD_NAME = dbtoDataTable.Rows[i]["FLD_NAME"].ToString();
						itemOptionClass.Bonus_HP = (int)dbtoDataTable.Rows[i]["Bonus_HP"];
						itemOptionClass.Bonus_PercentHP = (int)dbtoDataTable.Rows[i]["Bonus_PercentHP"];
						itemOptionClass.Bonus_MP = (int)dbtoDataTable.Rows[i]["Bonus_MP"];
						itemOptionClass.Bonus_PercentMP = (int)dbtoDataTable.Rows[i]["Bonus_PercentMP"];
						itemOptionClass.Bonus_ATK = (int)dbtoDataTable.Rows[i]["Bonus_ATK"];
						itemOptionClass.Bonus_PercentATK = (int)dbtoDataTable.Rows[i]["Bonus_PercentATK"];
						itemOptionClass.Bonus_DF = (int)dbtoDataTable.Rows[i]["Bonus_DF"];
						itemOptionClass.Bonus_PercentDF = (int)dbtoDataTable.Rows[i]["Bonus_PercentDF"];
						itemOptionClass.Bonus_PercentATKSkill = (int)dbtoDataTable.Rows[i]["Bonus_PercentATKSkill"];
						itemOptionClass.Bonus_DefSkill = (int)dbtoDataTable.Rows[i]["Bonus_DefSkill"];
						itemOptionClass.Bonus_Qigong = (int)dbtoDataTable.Rows[i]["Bonus_Qigong"];
						itemOptionClass.Bonus_DropGold = (int)dbtoDataTable.Rows[i]["Bonus_DropGold"];
						itemOptionClass.Bonus_Exp = (int)dbtoDataTable.Rows[i]["Bonus_Exp"];
						itemOptionClass.Bonus_Lucky = (int)dbtoDataTable.Rows[i]["Bonus_Lucky"];
						itemOptionClass.Bonus_Accuracy = (int)dbtoDataTable.Rows[i]["Bonus_Accuracy"];
						itemOptionClass.Bonus_Evasion = (int)dbtoDataTable.Rows[i]["Bonus_Evasion"];
						itemOptionClass.Bonus_DiemHoangKim = (int)dbtoDataTable.Rows[i]["Bonus_DiemHoangKim"];
						World.ListItemOption.Add(itemOptionClass.FLD_PID, itemOptionClass);
					}
					Form1.WriteLine(2, "Load TBL_ItemOption: " + dbtoDataTable.Rows.Count.ToString());
				}
				dbtoDataTable.Dispose();
			}
		}

		// Token: 0x06001419 RID: 5145 RVA: 0x001DB618 File Offset: 0x001D9818
		public static void SetQigongOption()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT * FROM TBL_QigongOption", new object[0]), "PublicDb");
			bool flag = dbtoDataTable != null;
			if (flag)
			{
				bool flag2 = dbtoDataTable.Rows.Count == 0;
				if (flag2)
				{
					Form1.WriteLine(1, "TBL_QigongOption ---- no data");
				}
				else
				{
					World.List_QigongOption.Clear();
					for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
					{
						QigongOptionClass qigongOptionClass = new QigongOptionClass();
						qigongOptionClass.ID = (int)dbtoDataTable.Rows[i]["ID"];
						qigongOptionClass.FLD_PID = (int)dbtoDataTable.Rows[i]["FLD_PID"];
						qigongOptionClass.FLD_NAME = dbtoDataTable.Rows[i]["FLD_NAME"].ToString();
						qigongOptionClass.FLD_INDEX = (int)dbtoDataTable.Rows[i]["FLD_INDEX"];
						qigongOptionClass.FLD_JOB = (int)dbtoDataTable.Rows[i]["FLD_JOB"];
						qigongOptionClass.FLD_Chiso1 = (double)dbtoDataTable.Rows[i]["FLD_Chiso1"];
						qigongOptionClass.FLD_Chiso2 = (double)dbtoDataTable.Rows[i]["FLD_Chiso2"];
						qigongOptionClass.FLD_Bonus1 = (double)dbtoDataTable.Rows[i]["FLD_Bonus1"];
						qigongOptionClass.FLD_Bonus2 = (double)dbtoDataTable.Rows[i]["FLD_Bonus2"];
						qigongOptionClass.FLD_Hieuqua1 = (double)dbtoDataTable.Rows[i]["FLD_Hieuqua1"];
						qigongOptionClass.FLD_Hieuqua2 = (double)dbtoDataTable.Rows[i]["FLD_Hieuqua2"];
						qigongOptionClass.FLD_DES = dbtoDataTable.Rows[i]["FLD_DES"].ToString();
						World.List_QigongOption.Add(qigongOptionClass.FLD_PID, qigongOptionClass);
					}
					Form1.WriteLine(2, "Load TBL_QigongOption: " + dbtoDataTable.Rows.Count.ToString());
				}
				dbtoDataTable.Dispose();
			}
		}

		// Token: 0x0600141A RID: 5146 RVA: 0x001DB890 File Offset: 0x001D9A90
		public static void SetAscQigongOption()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT * FROM TBL_AscQigongOption", new object[0]), "PublicDb");
			bool flag = dbtoDataTable != null;
			if (flag)
			{
				bool flag2 = dbtoDataTable.Rows.Count == 0;
				if (flag2)
				{
					Form1.WriteLine(1, "TBL_AscQigongOption ---- no data");
				}
				else
				{
					World.List_AscQigongOption.Clear();
					for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
					{
						AscQigongOptionClass ascQigongOptionClass = new AscQigongOptionClass();
						ascQigongOptionClass.ID = (int)dbtoDataTable.Rows[i]["ID"];
						ascQigongOptionClass.FLD_PID = (int)dbtoDataTable.Rows[i]["FLD_PID"];
						ascQigongOptionClass.FLD_NAME = dbtoDataTable.Rows[i]["FLD_NAME"].ToString();
						ascQigongOptionClass.FLD_INDEX = (int)dbtoDataTable.Rows[i]["FLD_INDEX"];
						ascQigongOptionClass.FLD_JOB = (int)dbtoDataTable.Rows[i]["FLD_JOB"];
						ascQigongOptionClass.FLD_Chiso1 = (double)dbtoDataTable.Rows[i]["FLD_Chiso1"];
						ascQigongOptionClass.FLD_Chiso2 = (double)dbtoDataTable.Rows[i]["FLD_Chiso2"];
						ascQigongOptionClass.FLD_Bonus1 = (double)dbtoDataTable.Rows[i]["FLD_Bonus1"];
						ascQigongOptionClass.FLD_Bonus2 = (double)dbtoDataTable.Rows[i]["FLD_Bonus2"];
						ascQigongOptionClass.FLD_Hieuqua1 = (double)dbtoDataTable.Rows[i]["FLD_Hieuqua1"];
						ascQigongOptionClass.FLD_Hieuqua2 = (double)dbtoDataTable.Rows[i]["FLD_Hieuqua2"];
						ascQigongOptionClass.FLD_DES = dbtoDataTable.Rows[i]["FLD_DES"].ToString();
						World.List_AscQigongOption.Add(ascQigongOptionClass.FLD_PID, ascQigongOptionClass);
					}
					Form1.WriteLine(2, "Load TBL_AscQigongOption: " + dbtoDataTable.Rows.Count.ToString());
				}
				dbtoDataTable.Dispose();
			}
		}

		// Token: 0x0600141B RID: 5147 RVA: 0x001DBB08 File Offset: 0x001D9D08
		public static void SetQigongOption_Tool()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT * FROM TBL_QigongOption", new object[0]), "PublicDb");
			bool flag = dbtoDataTable != null;
			if (flag)
			{
				bool flag2 = dbtoDataTable.Rows.Count == 0;
				if (flag2)
				{
					Form1.WriteLine(1, "TBL_QigongOption ---- no data");
				}
				else
				{
					World.List_QigongOption_Tool.Clear();
					for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
					{
						QigongOptionClass qigongOptionClass = new QigongOptionClass();
						qigongOptionClass.ID = (int)dbtoDataTable.Rows[i]["ID"];
						qigongOptionClass.FLD_PID = (int)dbtoDataTable.Rows[i]["FLD_PID"];
						qigongOptionClass.FLD_NAME = dbtoDataTable.Rows[i]["FLD_NAME"].ToString();
						qigongOptionClass.FLD_INDEX = (int)dbtoDataTable.Rows[i]["FLD_INDEX"];
						qigongOptionClass.FLD_JOB = (int)dbtoDataTable.Rows[i]["FLD_JOB"];
						qigongOptionClass.FLD_Chiso1 = (double)dbtoDataTable.Rows[i]["FLD_Chiso1"];
						qigongOptionClass.FLD_Chiso2 = (double)dbtoDataTable.Rows[i]["FLD_Chiso2"];
						qigongOptionClass.FLD_Bonus1 = (double)dbtoDataTable.Rows[i]["FLD_Bonus1"];
						qigongOptionClass.FLD_Bonus2 = (double)dbtoDataTable.Rows[i]["FLD_Bonus2"];
						qigongOptionClass.FLD_Hieuqua1 = (double)dbtoDataTable.Rows[i]["FLD_Hieuqua1"];
						qigongOptionClass.FLD_Hieuqua2 = (double)dbtoDataTable.Rows[i]["FLD_Hieuqua2"];
						qigongOptionClass.FLD_DES = dbtoDataTable.Rows[i]["FLD_DES"].ToString();
						World.List_QigongOption_Tool.Add(qigongOptionClass.FLD_PID, qigongOptionClass);
					}
				}
				dbtoDataTable.Dispose();
			}
		}

		// Token: 0x0600141C RID: 5148 RVA: 0x001DBD5C File Offset: 0x001D9F5C
		public static void TangThemThienMa_QuaiVat(int int_0, float float_0, float float_1, int int_1, int int_2)
		{
			try
			{
				MonSterClss monSterClss;
				bool flag = World.MonSter.TryGetValue(int_0, out monSterClss);
				if (flag)
				{
					NpcClass npcClass = new NpcClass();
					npcClass.FLD_PID = monSterClss.FLD_PID;
					npcClass.Name = monSterClss.Name;
					npcClass.Level = monSterClss.Level;
					npcClass.Rxjh_Exp = monSterClss.Rxjh_Exp;
					npcClass.Rxjh_X = float_0;
					npcClass.Rxjh_Y = float_1;
					npcClass.Rxjh_Z = 15f;
					npcClass.Rxjh_cs_X = float_0;
					npcClass.Rxjh_cs_Y = float_1;
					npcClass.Rxjh_cs_Z = 15f;
					npcClass.Rxjh_Map = int_1;
					npcClass.IsNpc = 0;
					bool flag2 = int_0 == 16431;
					if (flag2)
					{
						npcClass.FLD_FACE1 = -1f;
						npcClass.FLD_FACE2 = 0f;
					}
					else
					{
						npcClass.FLD_FACE1 = 0f;
						npcClass.FLD_FACE2 = 0f;
					}
					npcClass.Max_Rxjh_HP = monSterClss.Rxjh_HP;
					npcClass.Rxjh_HP = monSterClss.Rxjh_HP;
					npcClass.FLD_AT = monSterClss.FLD_AT;
					npcClass.FLD_DF = monSterClss.FLD_DF;
					npcClass.FLD_AUTO = int_2;
					npcClass.FLD_BOSS = monSterClss.FLD_BOSS;
					npcClass.QuaiXuatHien_DuyNhatMotLan = true;
					MapClass mapClass;
					bool flag3 = World.Map.TryGetValue(npcClass.Rxjh_Map, out mapClass);
					if (flag3)
					{
						mapClass.add(npcClass);
					}
					else
					{
						MapClass mapClass2 = new MapClass();
						mapClass2.MapID = npcClass.Rxjh_Map;
						mapClass2.add(npcClass);
						World.Map.Add(mapClass2.MapID, mapClass2);
					}
					npcClass.GetRangePlayersSendIncreaseQuantityPackage();
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(2, string.Concat(new object[]
				{
					"Tăng cường đổ lỗi [",
					int_0,
					"]error：",
					(ex != null) ? ex.ToString() : null
				}));
			}
		}

		// Token: 0x0600141D RID: 5149 RVA: 0x001DBF5C File Offset: 0x001DA15C
		public static void ThienMaThanCungPhoTuongKichSat_TangThemQuaiVat()
		{
			World.ThienMaThanCungDaiMon_PhaiChangTuVong = 0;
			World.delNpc(42001, 16431);
			Thread.Sleep(500);
			World.delNpc(42001, 16430);
			Thread.Sleep(1000);
			World.TangThemThienMa_QuaiVat(16430, -430f, -393f, 42001, 0);
			Thread.Sleep(1000);
			World.TangThemThienMa_QuaiVat(16431, 57f, 470f, 42001, 0);
			Thread.Sleep(1000);
			World.TangThemThienMa_QuaiVat(16435, -435f, 523f, 42001, 0);
		}

		// Token: 0x0600141E RID: 5150 RVA: 0x001DC010 File Offset: 0x001DA210
		[SecureMethod]
		public static void AddNpc(int int_0, float float_0, float float_1, int int_1, int int_2, int int_3, bool bool_0, int int_4)
		{
			try
			{
				MonSterClss monSterClss;
				bool flag = World.MonSter.TryGetValue(int_0, out monSterClss);
				if (flag)
				{
					NpcClass npcClass = new NpcClass();
					npcClass.FLD_PID = monSterClss.FLD_PID;
					npcClass.Name = monSterClss.Name;
					npcClass.Level = monSterClss.Level;
					npcClass.Rxjh_Exp = monSterClss.Rxjh_Exp;
					npcClass.Rxjh_X = float_0;
					npcClass.Rxjh_Y = float_1;
					npcClass.Rxjh_Z = 15f;
					npcClass.Rxjh_cs_X = float_0;
					npcClass.Rxjh_cs_Y = float_1;
					npcClass.Rxjh_cs_Z = 15f;
					npcClass.Rxjh_Map = int_1;
					npcClass.IsNpc = 0;
					npcClass.FLD_FACE1 = (float)int_2;
					npcClass.FLD_FACE2 = (float)int_3;
					npcClass.Max_Rxjh_HP = monSterClss.Rxjh_HP;
					npcClass.Rxjh_HP = monSterClss.Rxjh_HP;
					npcClass.FLD_AT = monSterClss.FLD_AT;
					npcClass.FLD_DF = monSterClss.FLD_DF;
					npcClass.FLD_AUTO = monSterClss.FLD_AUTO;
					npcClass.FLD_BOSS = monSterClss.FLD_BOSS;
					npcClass.QuaiXuatHien_DuyNhatMotLan = bool_0;
					npcClass.FLD_NEWTIME = int_4;
					MapClass mapClass;
					bool flag2 = World.Map.TryGetValue(npcClass.Rxjh_Map, out mapClass);
					if (flag2)
					{
						mapClass.add(npcClass);
					}
					else
					{
						MapClass mapClass2 = new MapClass();
						mapClass2.MapID = npcClass.Rxjh_Map;
						mapClass2.add(npcClass);
						World.Map.Add(mapClass2.MapID, mapClass2);
					}
					npcClass.GetRangePlayersSendIncreaseQuantityPackage();
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(2, string.Concat(new object[]
				{
					"Tăng cường đổ lỗi  [",
					int_0,
					"]error：",
					(ex != null) ? ex.ToString() : null
				}));
			}
		}

		// Token: 0x0600141F RID: 5151 RVA: 0x001DC1EC File Offset: 0x001DA3EC
		[SecureMethod]
		public static void SerNpc(int int_0, float float_0, float float_1, int int_1)
		{
			try
			{
				MonSterClss monSterClss;
				bool flag = World.MonSter.TryGetValue(int_0, out monSterClss);
				if (flag)
				{
					NpcClass npcClass = new NpcClass();
					npcClass.FLD_PID = monSterClss.FLD_PID;
					npcClass.Name = monSterClss.Name;
					npcClass.Level = monSterClss.Level;
					npcClass.Rxjh_Exp = monSterClss.Rxjh_Exp;
					npcClass.Rxjh_X = float_0;
					npcClass.Rxjh_Y = float_1;
					npcClass.Rxjh_Z = 15f;
					npcClass.Rxjh_cs_X = float_0;
					npcClass.Rxjh_cs_Y = float_1;
					npcClass.Rxjh_cs_Z = 15f;
					npcClass.Rxjh_Map = int_1;
					npcClass.IsNpc = 0;
					npcClass.FLD_FACE1 = 0f;
					npcClass.FLD_FACE2 = 0f;
					npcClass.Max_Rxjh_HP = monSterClss.Rxjh_HP;
					npcClass.Rxjh_HP = monSterClss.Rxjh_HP;
					npcClass.FLD_AT = monSterClss.FLD_AT;
					npcClass.FLD_DF = monSterClss.FLD_DF;
					npcClass.FLD_AUTO = monSterClss.FLD_AUTO;
					npcClass.FLD_BOSS = monSterClss.FLD_BOSS;
					npcClass.FLD_NEWTIME = 10;
					MapClass mapClass;
					bool flag2 = World.Map.TryGetValue(npcClass.Rxjh_Map, out mapClass);
					if (flag2)
					{
						mapClass.add(npcClass);
					}
					else
					{
						MapClass mapClass2 = new MapClass();
						mapClass2.MapID = npcClass.Rxjh_Map;
						mapClass2.add(npcClass);
						World.Map.Add(mapClass2.MapID, mapClass2);
					}
					npcClass.GetRangePlayersSendIncreaseQuantityPackage();
					DBA.ExeSqlCommand(string.Format("INSERT  INTO  TBL_XWWL_NPC(FLD_PID,FLD_X,FLD_Y,FLD_Z,FLD_FACE0,FLD_FACE,FLD_MID,FLD_NAME,FLD_HP,FLD_AT,FLD_DF,FLD_NPC,FLD_NEWTIME,FLD_LEVEL,FLD_EXP,FLD_AUTO,FLD_BOSS) VALUES ({0},{1},{2},{3},{4},{5},{6},'{7}',{8},{9},{10},{11},{12},{13},{14},{15},{16})", new object[]
					{
						npcClass.FLD_PID, float_0, float_1, 15, 0, 0, npcClass.Rxjh_Map, npcClass.Name, npcClass.Max_Rxjh_HP, npcClass.FLD_AT,
						npcClass.FLD_DF, 0, 10, npcClass.Level, npcClass.Rxjh_Exp, npcClass.FLD_AUTO, npcClass.FLD_BOSS
					}), "PublicDb");
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(2, string.Concat(new object[]
				{
					"Tăng cường đổ lỗi  [",
					int_0,
					"]error：",
					(ex != null) ? ex.ToString() : null
				}));
			}
		}

		// Token: 0x06001420 RID: 5152 RVA: 0x001DC4B0 File Offset: 0x001DA6B0
		public static void SerNpcSL(int int_0, float float_0, float float_1, int int_1)
		{
			try
			{
				MonSterClss monSterClss;
				bool flag = World.MonSter.TryGetValue(int_0, out monSterClss);
				if (flag)
				{
					NpcClass npcClass = new NpcClass();
					npcClass.FLD_PID = monSterClss.FLD_PID;
					npcClass.Name = monSterClss.Name;
					npcClass.Level = monSterClss.Level;
					npcClass.Rxjh_Exp = monSterClss.Rxjh_Exp;
					npcClass.Rxjh_X = float_0;
					npcClass.Rxjh_Y = float_1;
					npcClass.Rxjh_Z = 15f;
					npcClass.Rxjh_cs_X = float_0;
					npcClass.Rxjh_cs_Y = float_1;
					npcClass.Rxjh_cs_Z = 15f;
					npcClass.Rxjh_Map = int_1;
					npcClass.IsNpc = 0;
					npcClass.FLD_FACE1 = 0f;
					npcClass.FLD_FACE2 = 0f;
					npcClass.Max_Rxjh_HP = monSterClss.Rxjh_HP;
					npcClass.Rxjh_HP = monSterClss.Rxjh_HP;
					npcClass.FLD_AT = monSterClss.FLD_AT;
					npcClass.FLD_DF = monSterClss.FLD_DF;
					npcClass.FLD_AUTO = monSterClss.FLD_AUTO;
					npcClass.FLD_BOSS = monSterClss.FLD_BOSS;
					npcClass.FLD_NEWTIME = 10;
					MapClass mapClass;
					bool flag2 = World.Map.TryGetValue(npcClass.Rxjh_Map, out mapClass);
					if (flag2)
					{
						mapClass.add(npcClass);
					}
					else
					{
						MapClass mapClass2 = new MapClass();
						mapClass2.MapID = npcClass.Rxjh_Map;
						mapClass2.add(npcClass);
						World.Map.Add(mapClass2.MapID, mapClass2);
					}
					npcClass.GetRangePlayersSendIncreaseQuantityPackage();
					DBA.ExeSqlCommand(string.Format("INSERT  INTO  TBL_XWWL_NPC_SL(FLD_PID,FLD_X,FLD_Y,FLD_Z,FLD_FACE0,FLD_FACE,FLD_MID,FLD_NAME,FLD_HP,FLD_AT,FLD_DF,FLD_NPC,FLD_NEWTIME,FLD_LEVEL,FLD_EXP,FLD_AUTO,FLD_BOSS) VALUES ({0},{1},{2},{3},{4},{5},{6},'{7}',{8},{9},{10},{11},{12},{13},{14},{15},{16})", new object[]
					{
						npcClass.FLD_PID, float_0, float_1, 15, 0, 0, npcClass.Rxjh_Map, npcClass.Name, npcClass.Max_Rxjh_HP, npcClass.FLD_AT,
						npcClass.FLD_DF, 0, 10, npcClass.Level, npcClass.Rxjh_Exp, npcClass.FLD_AUTO, npcClass.FLD_BOSS
					}), "PublicDb");
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(2, string.Concat(new object[]
				{
					"Tăng cường đổ lỗi  [",
					int_0,
					"]error：",
					(ex != null) ? ex.ToString() : null
				}));
			}
		}

		// Token: 0x06001421 RID: 5153 RVA: 0x001DC774 File Offset: 0x001DA974
		public static bool InConnectList(int int_0)
		{
			try
			{
				NetState netState;
				bool flag = World.list.TryGetValue(int_0, out netState);
				if (flag)
				{
					return true;
				}
			}
			catch
			{
			}
			return false;
		}

		// Token: 0x06001422 RID: 5154 RVA: 0x001DC7B8 File Offset: 0x001DA9B8
		public static void ProcessNpcMove()
		{
			try
			{
				foreach (MapClass mapClass in World.Map.Values)
				{
					foreach (NpcClass npcClass in mapClass.npcTemplate.Values)
					{
						bool flag = npcClass.IsNpc != 1 || npcClass.FLD_PID == 5;
						if (flag)
						{
							bool flag2 = npcClass._PlayList.Count == 0;
							if (flag2)
							{
								bool flag3 = World.NPC_Action_New != 0;
								if (flag3)
								{
									npcClass.enableNpcMove = false;
									npcClass.enableNpcAttack = false;
								}
								else
								{
									bool enabled = npcClass.AutomaticMove.Enabled;
									if (enabled)
									{
										npcClass.AutomaticMove.Enabled = false;
									}
									bool enabled2 = npcClass.AutomaticAttack.Enabled;
									if (enabled2)
									{
										npcClass.AutomaticAttack.Enabled = false;
									}
								}
							}
							else
							{
								bool flag4 = !npcClass.NPCDeath && !npcClass.enableNpcMove && !npcClass.enableNpcAttack;
								if (flag4)
								{
									bool flag5 = World.NPC_Action_New != 0;
									if (flag5)
									{
										npcClass.enableNpcMove = true;
									}
									else
									{
										npcClass.AutomaticMove.Enabled = true;
									}
								}
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "ProcessNpcMove()error  " + ((ex != null) ? ex.ToString() : null));
			}
		}

		// Token: 0x06001423 RID: 5155 RVA: 0x001DC99C File Offset: 0x001DAB9C
		public static void ProcessSqlQueue()
		{
			try
			{
				while (World.SqlPool.Count > 0)
				{
					DbPoolClass dbPoolClass = (DbPoolClass)World.SqlPool.Dequeue();
					try
					{
						bool flag = DbPoolClass.DbPoolClassRun(dbPoolClass.Conn, dbPoolClass.Sql, dbPoolClass.Prams, dbPoolClass.Type) == -1;
						if (flag)
						{
							World.SqlPool.Enqueue(dbPoolClass);
							Form1.WriteLine(1, "ProcessSqlQueue()2  Lỗi kết nối thư viện SoLieu  " + World.SqlPool.Count.ToString());
							Thread.Sleep(500);
						}
					}
					catch (Exception ex)
					{
						Form1.WriteLine(1, "ProcessSqlQueue()1error  " + ((ex != null) ? ex.ToString() : null));
						Thread.Sleep(1);
					}
				}
			}
			catch (Exception ex2)
			{
				Form1.WriteLine(1, "ProcessSqlQueue()error  " + ((ex2 != null) ? ex2.ToString() : null));
			}
		}

		// Token: 0x06001424 RID: 5156 RVA: 0x001DCAAC File Offset: 0x001DACAC
		public static string pWord(string string_0, int int_0)
		{
			bool flag = string_0 == null;
			string text;
			if (flag)
			{
				text = null;
			}
			else
			{
				bool flag2 = string_0.Equals(string.Empty);
				if (flag2)
				{
					text = string.Empty;
				}
				else
				{
					string text2 = string.Empty;
					bool flag3 = int_0 == 2;
					if (flag3)
					{
						int length = string_0.Length;
						text2 = string.Empty;
						int num = Convert.ToInt32(string_0.ToCharArray(0, 1)[0]) % 10;
						for (int i = 2; i < length; i += 2)
						{
							int num2 = Convert.ToInt32(string_0.ToCharArray(i, 1)[0]);
							string text3 = ((Convert.ToInt32(string_0.ToCharArray(i - 1, 1)[0]) % 2 != 0) ? ((char)(num2 - (i - 1) / 2 - num)).ToString() : ((char)(num2 + (i - 1) / 2 + num)).ToString());
							string text4 = text3;
							text2 += text4;
						}
					}
					text = text2;
				}
			}
			return text;
		}

		// Token: 0x06001425 RID: 5157 RVA: 0x001DCBA8 File Offset: 0x001DADA8
		public static bool Check_Pill_Cant_Use(Players play, int itemid)
		{
			PillClass pillClass;
			bool flag = World.PillClass.TryGetValue(itemid, out pillClass);
			if (flag)
			{
				bool flag2 = !(pillClass.Cant_Use != "");
				if (flag2)
				{
					return false;
				}
				string[] array = pillClass.Cant_Use.Split(new char[] { ',' });
				bool flag3 = array.Length == 0;
				if (flag3)
				{
					return false;
				}
				for (int i = 0; i < array.Length; i++)
				{
					try
					{
						int num = int.Parse(array[i]);
						bool flag4 = play.AppendStatusList.ContainsKey(num);
						if (flag4)
						{
							return true;
						}
						bool flag5 = play.PublicDrugs.ContainsKey(num);
						if (flag5)
						{
							return true;
						}
						bool flag6 = play.TitleDrug.ContainsKey(num);
						if (flag6)
						{
							return true;
						}
					}
					catch
					{
						return false;
					}
				}
			}
			return false;
		}

		// Token: 0x06001426 RID: 5158 RVA: 0x001DCCAC File Offset: 0x001DAEAC
		public static int GetRandomSeed()
		{
			byte[] array = new byte[4];
			new RNGCryptoServiceProvider().GetBytes(array);
			return BitConverter.ToInt32(array, 0);
		}

		// Token: 0x06001427 RID: 5159 RVA: 0x001DCCD8 File Offset: 0x001DAED8
		public static int GetValue(int int_0, int int_1)
		{
			int num = 0;
			int num27;
			try
			{
				bool flag = int_0 > 800000002;
				if (flag)
				{
					switch (int_0)
					{
					case 800000011:
						goto IL_17CC;
					case 800000012:
						goto IL_1C08;
					case 800000013:
					{
						int num2 = 0;
						string text = "0000";
						int num3 = RNG.Next(0, 125);
						int num4 = ((num3 < 0 || num3 > 40) ? ((num3 <= 40 || num3 > 70) ? ((num3 <= 70 || num3 > 90) ? ((num3 <= 90 || num3 > 110) ? 15 : 13) : 12) : 9) : 8);
						switch (num4)
						{
						case 8:
							num2 = 1;
							text = "0000";
							break;
						case 9:
							num2 = 1;
							break;
						case 12:
							num2 = 10;
							break;
						case 13:
							num2 = 5;
							break;
						case 15:
							num2 = 1;
							break;
						}
						return int.Parse((num4 != 12) ? (num4.ToString() + text + num2.ToString()) : (num4.ToString() + "000" + num2.ToString()));
					}
					case 800000014:
					case 800000015:
					case 800000016:
					case 800000017:
					case 800000018:
					case 800000019:
					case 800000020:
					case 800000021:
					case 800000022:
					case 800000027:
					case 800000029:
						return num;
					case 800000023:
					{
						int num5 = RNG.Next(0, 120);
						int num6 = 1;
						string text2 = ((int_1 == 2) ? ((num5 < 0 || num5 >= 30) ? "7" : "1") : ((num5 < 0 || num5 >= 20) ? ((num5 < 20 || num5 >= 30) ? ((num5 < 30 || num5 >= 35) ? ((num5 < 35 || num5 >= 40) ? ((num5 < 40 || num5 >= 110) ? ((num5 < 110 || num5 >= 115) ? "10" : "8") : "7") : "5") : "4") : "3") : "1"));
						switch (int_1)
						{
						case 1:
						{
							bool flag2 = text2 != null;
							if (flag2)
							{
								uint num7 = Class3.smethod_0(text2);
								bool flag3 = num7 <= 822911587U;
								if (flag3)
								{
									bool flag4 = num7 != 468396612U;
									if (flag4)
									{
										bool flag5 = num7 != 806133968U;
										if (flag5)
										{
											bool flag6 = num7 == 822911587U;
											if (flag6)
											{
												bool flag7 = text2 == "4";
												if (flag7)
												{
													num6 = RNG.Next(40, 50);
													bool flag8 = num6 % 2 != 0;
													if (flag8)
													{
														num6--;
													}
												}
											}
										}
										else
										{
											bool flag9 = text2 == "5";
											if (flag9)
											{
												num6 = RNG.Next(10, 20);
											}
										}
									}
									else
									{
										bool flag10 = text2 == "10";
										if (flag10)
										{
											num6 = RNG.Next(40, 50);
										}
									}
								}
								else
								{
									bool flag11 = num7 <= 873244444U;
									if (flag11)
									{
										bool flag12 = num7 != 839689206U;
										if (flag12)
										{
											bool flag13 = num7 == 873244444U;
											if (flag13)
											{
												bool flag14 = text2 == "1";
												if (flag14)
												{
													num6 = RNG.Next(25, 30);
												}
											}
										}
										else
										{
											bool flag15 = text2 == "7";
											if (flag15)
											{
												num6 = RNG.Next(25, 31);
											}
										}
									}
									else
									{
										bool flag16 = num7 != 906799682U;
										if (flag16)
										{
											bool flag17 = num7 == 1024243015U;
											if (flag17)
											{
												bool flag18 = text2 == "8";
												if (flag18)
												{
													num6 = 1;
												}
											}
										}
										else
										{
											bool flag19 = text2 == "3";
											if (flag19)
											{
												num6 = RNG.Next(80, 90);
												bool flag20 = num6 % 2 != 0;
												if (flag20)
												{
													num6--;
												}
											}
										}
									}
								}
							}
							break;
						}
						case 2:
						{
							string text3 = text2;
							bool flag21 = !(text3 == "7");
							if (flag21)
							{
								bool flag22 = text3 == "1";
								if (flag22)
								{
									num6 = RNG.Next(30, 34);
								}
							}
							else
							{
								num6 = RNG.Next(30, 35);
							}
							break;
						}
						case 3:
						case 4:
						case 5:
						case 6:
						{
							bool flag23 = text2 != null;
							if (flag23)
							{
								uint num8 = Class3.smethod_0(text2);
								bool flag24 = num8 <= 822911587U;
								if (flag24)
								{
									bool flag25 = num8 != 468396612U;
									if (flag25)
									{
										bool flag26 = num8 != 806133968U;
										if (flag26)
										{
											bool flag27 = num8 == 822911587U;
											if (flag27)
											{
												bool flag28 = text2 == "4";
												if (flag28)
												{
													num6 = RNG.Next(15, 50);
													bool flag29 = num6 % 2 != 0;
													if (flag29)
													{
														num6--;
													}
												}
											}
										}
										else
										{
											bool flag30 = text2 == "5";
											if (flag30)
											{
												num6 = RNG.Next(5, 10);
											}
										}
									}
									else
									{
										bool flag31 = text2 == "10";
										if (flag31)
										{
											num6 = RNG.Next(10, 25);
										}
									}
								}
								else
								{
									bool flag32 = num8 <= 873244444U;
									if (flag32)
									{
										bool flag33 = num8 != 839689206U;
										if (flag33)
										{
											bool flag34 = num8 == 873244444U;
											if (flag34)
											{
												bool flag35 = text2 == "1";
												if (flag35)
												{
													num6 = RNG.Next(13, 20);
												}
											}
										}
										else
										{
											bool flag36 = text2 == "7";
											if (flag36)
											{
												num6 = RNG.Next(24, 31);
											}
										}
									}
									else
									{
										bool flag37 = num8 != 906799682U;
										if (flag37)
										{
											bool flag38 = num8 == 1024243015U;
											if (flag38)
											{
												bool flag39 = text2 == "8";
												if (flag39)
												{
													num6 = RNG.Next(1, 2);
												}
											}
										}
										else
										{
											bool flag40 = text2 == "3";
											if (flag40)
											{
												num6 = RNG.Next(25, 80);
												bool flag41 = num6 % 2 != 0;
												if (flag41)
												{
													num6--;
												}
											}
										}
									}
								}
							}
							break;
						}
						}
						return int.Parse(text2) * 100000 + num6;
					}
					case 800000024:
					{
						int num9 = RNG.Next(0, 100);
						int num10 = 1;
						string text4 = ((int_1 == 2) ? ((num9 < 0 || num9 >= 50) ? "11" : "2") : ((num9 < 0 || num9 >= 45) ? ((num9 < 45 || num9 >= 50) ? ((num9 < 50 || num9 >= 55) ? ((num9 < 55 || num9 >= 60) ? "11" : "6") : "4") : "3") : "2"));
						switch (int_1)
						{
						case 1:
						{
							string text5 = text4;
							bool flag42 = !(text5 == "11");
							if (flag42)
							{
								bool flag43 = !(text5 == "6");
								if (flag43)
								{
									bool flag44 = !(text5 == "4");
									if (flag44)
									{
										bool flag45 = !(text5 == "3");
										if (flag45)
										{
											bool flag46 = text5 == "2";
											if (flag46)
											{
												num10 = RNG.Next(25, 35);
											}
										}
										else
										{
											num10 = RNG.Next(40, 70);
											bool flag47 = num10 % 2 != 0;
											if (flag47)
											{
												num10--;
											}
										}
									}
									else
									{
										num10 = RNG.Next(40, 70);
										bool flag48 = num10 % 2 != 0;
										if (flag48)
										{
											num10--;
										}
									}
								}
								else
								{
									num10 = RNG.Next(10, 20);
								}
							}
							else
							{
								num10 = RNG.Next(85, 90);
								bool flag49 = num10 % 2 != 0;
								if (flag49)
								{
									num10--;
								}
							}
							break;
						}
						case 2:
						{
							string text6 = text4;
							bool flag50 = !(text6 == "11");
							if (flag50)
							{
								bool flag51 = text6 == "2";
								if (flag51)
								{
									num10 = RNG.Next(25, 30);
								}
							}
							else
							{
								num10 = RNG.Next(80, 90);
								bool flag52 = num10 % 2 != 0;
								if (flag52)
								{
									num10--;
								}
							}
							break;
						}
						case 3:
						case 4:
						case 5:
						case 6:
						{
							string text7 = text4;
							bool flag53 = !(text7 == "11");
							if (flag53)
							{
								bool flag54 = !(text7 == "6");
								if (flag54)
								{
									bool flag55 = !(text7 == "4");
									if (flag55)
									{
										bool flag56 = !(text7 == "3");
										if (flag56)
										{
											bool flag57 = text7 == "2";
											if (flag57)
											{
												num10 = RNG.Next(30, 35);
											}
										}
										else
										{
											num10 = RNG.Next(30, 50);
											bool flag58 = num10 % 2 != 0;
											if (flag58)
											{
												num10--;
											}
										}
									}
									else
									{
										num10 = RNG.Next(15, 30);
										bool flag59 = num10 % 2 != 0;
										if (flag59)
										{
											num10--;
										}
									}
								}
								else
								{
									num10 = RNG.Next(3, 10);
								}
							}
							else
							{
								num10 = RNG.Next(64, 80);
								bool flag60 = num10 % 2 != 0;
								if (flag60)
								{
									num10--;
								}
							}
							break;
						}
						}
						return int.Parse(text4) * 100000 + num10;
					}
					case 800000025:
						return 1000000 + RNG.Next(30, 40);
					case 800000026:
						return 700000 + RNG.Next(30, 35);
					case 800000028:
						return int.Parse("200" + RNG.Next(1, 6).ToString() + "000");
					case 800000030:
					case 800000034:
					{
						if (int_1 == 1)
						{
							int num11 = RNG.Next(0, 100);
							return (num11 < 0 || num11 >= 20) ? ((num11 < 20 || num11 >= 40) ? ((num11 < 40 || num11 >= 60) ? ((num11 < 60 || num11 >= 80) ? 1500001 : RNG.Next(200001, 200010)) : RNG.Next(1000008, 1000020)) : RNG.Next(700008, 700020)) : RNG.Next(100005, 100010);
						}
						if (int_1 - 2 > 4)
						{
							return num;
						}
						int num12 = RNG.Next(0, 100);
						return (num12 < 0 || num12 >= 20) ? ((num12 < 20 || num12 >= 40) ? ((num12 < 40 || num12 >= 60) ? ((num12 < 60 || num12 >= 80) ? 1500001 : RNG.Next(200001, 200020)) : RNG.Next(1000008, 1000025)) : RNG.Next(700008, 700025)) : RNG.Next(100005, 100015);
					}
					case 800000031:
					case 800000035:
					{
						if (int_1 == 1)
						{
							int num13 = RNG.Next(0, 100);
							return (num13 < 0 || num13 >= 20) ? ((num13 < 20 || num13 >= 40) ? ((num13 < 40 || num13 >= 60) ? ((num13 < 60 || num13 >= 80) ? 1500001 : RNG.Next(200001, 200010)) : RNG.Next(1000008, 1000020)) : RNG.Next(700008, 700020)) : RNG.Next(100005, 100015);
						}
						if (int_1 - 2 > 4)
						{
							return num;
						}
						int num14 = RNG.Next(0, 100);
						return (num14 < 0 || num14 >= 20) ? ((num14 < 20 || num14 >= 40) ? ((num14 < 40 || num14 >= 60) ? ((num14 < 60 || num14 >= 80) ? RNG.Next(1500001, 1500002) : RNG.Next(200001, 200020)) : RNG.Next(1000008, 1000025)) : RNG.Next(700008, 700035)) : RNG.Next(100005, 100025);
					}
					case 800000032:
					case 800000036:
						if (int_1 == 1)
						{
							return RNG.Next(200001, 200005);
						}
						if (int_1 - 2 > 4)
						{
							return num;
						}
						return RNG.Next(200005, 200020);
					case 800000033:
					case 800000037:
						if (int_1 == 1)
						{
							return RNG.Next(200001, 200005);
						}
						if (int_1 - 2 > 4)
						{
							return num;
						}
						return RNG.Next(200005, 200025);
					case 800000061:
					{
						int num15 = RNG.Next(0, 120);
						int num16 = 1;
						string text8 = ((int_1 == 2) ? ((num15 < 0 || num15 >= 55) ? ((num15 < 55 || num15 >= 110) ? "8" : "7") : "1") : ((num15 < 0 || num15 >= 30) ? ((num15 < 30 || num15 >= 40) ? ((num15 < 40 || num15 >= 45) ? ((num15 < 45 || num15 >= 50) ? ((num15 < 50 || num15 >= 110) ? ((num15 < 110 || num15 >= 115) ? "10" : "8") : "7") : "5") : "4") : "3") : "1"));
						switch (int_1)
						{
						case 1:
						{
							bool flag61 = text8 != null;
							if (flag61)
							{
								uint num17 = Class3.smethod_0(text8);
								bool flag62 = num17 <= 822911587U;
								if (flag62)
								{
									bool flag63 = num17 != 468396612U;
									if (flag63)
									{
										bool flag64 = num17 != 806133968U;
										if (flag64)
										{
											bool flag65 = num17 == 822911587U;
											if (flag65)
											{
												bool flag66 = text8 == "4";
												if (flag66)
												{
													num16 = RNG.Next(40, 50);
													bool flag67 = num16 % 2 != 0;
													if (flag67)
													{
														num16--;
													}
												}
											}
										}
										else
										{
											bool flag68 = text8 == "5";
											if (flag68)
											{
												num16 = RNG.Next(10, 20);
											}
										}
									}
									else
									{
										bool flag69 = text8 == "10";
										if (flag69)
										{
											num16 = RNG.Next(30, 50);
										}
									}
								}
								else
								{
									bool flag70 = num17 <= 873244444U;
									if (flag70)
									{
										bool flag71 = num17 != 839689206U;
										if (flag71)
										{
											bool flag72 = num17 == 873244444U;
											if (flag72)
											{
												bool flag73 = text8 == "1";
												if (flag73)
												{
													num16 = RNG.Next(30, 50);
												}
											}
										}
										else
										{
											bool flag74 = text8 == "7";
											if (flag74)
											{
												num16 = RNG.Next(30, 45);
											}
										}
									}
									else
									{
										bool flag75 = num17 != 906799682U;
										if (flag75)
										{
											bool flag76 = num17 == 1024243015U;
											if (flag76)
											{
												bool flag77 = text8 == "8";
												if (flag77)
												{
													num16 = 1;
												}
											}
										}
										else
										{
											bool flag78 = text8 == "3";
											if (flag78)
											{
												num16 = RNG.Next(50, 70);
												bool flag79 = num16 % 2 != 0;
												if (flag79)
												{
													num16--;
												}
											}
										}
									}
								}
							}
							break;
						}
						case 2:
						{
							string text9 = text8;
							bool flag80 = !(text9 == "8");
							if (flag80)
							{
								bool flag81 = !(text9 == "7");
								if (flag81)
								{
									bool flag82 = text9 == "1";
									if (flag82)
									{
										num16 = RNG.Next(20, 25);
									}
								}
								else
								{
									num16 = RNG.Next(30, 35);
								}
							}
							else
							{
								num16 = 2;
							}
							break;
						}
						case 3:
						case 4:
						case 5:
						case 6:
						{
							bool flag83 = text8 != null;
							if (flag83)
							{
								uint num18 = Class3.smethod_0(text8);
								bool flag84 = num18 <= 822911587U;
								if (flag84)
								{
									bool flag85 = num18 != 468396612U;
									if (flag85)
									{
										bool flag86 = num18 != 806133968U;
										if (flag86)
										{
											bool flag87 = num18 == 822911587U;
											if (flag87)
											{
												bool flag88 = text8 == "4";
												if (flag88)
												{
													num16 = RNG.Next(25, 50);
													bool flag89 = num16 % 2 != 0;
													if (flag89)
													{
														num16--;
													}
												}
											}
										}
										else
										{
											bool flag90 = text8 == "5";
											if (flag90)
											{
												num16 = RNG.Next(5, 10);
											}
										}
									}
									else
									{
										bool flag91 = text8 == "10";
										if (flag91)
										{
											num16 = RNG.Next(15, 25);
										}
									}
								}
								else
								{
									bool flag92 = num18 <= 873244444U;
									if (flag92)
									{
										bool flag93 = num18 != 839689206U;
										if (flag93)
										{
											bool flag94 = num18 == 873244444U;
											if (flag94)
											{
												bool flag95 = text8 == "1";
												if (flag95)
												{
													num16 = RNG.Next(15, 24);
												}
											}
										}
										else
										{
											bool flag96 = text8 == "7";
											if (flag96)
											{
												num16 = RNG.Next(15, 34);
											}
										}
									}
									else
									{
										bool flag97 = num18 != 906799682U;
										if (flag97)
										{
											bool flag98 = num18 == 1024243015U;
											if (flag98)
											{
												bool flag99 = text8 == "8";
												if (flag99)
												{
													num16 = RNG.Next(1, 2);
												}
											}
										}
										else
										{
											bool flag100 = text8 == "3";
											if (flag100)
											{
												num16 = RNG.Next(50, 80);
												bool flag101 = num16 % 2 != 0;
												if (flag101)
												{
													num16--;
												}
											}
										}
									}
								}
							}
							break;
						}
						}
						return int.Parse(text8) * 100000 + num16;
					}
					case 800000062:
					{
						int num19 = RNG.Next(0, 110);
						int num20 = 1;
						string text10 = ((int_1 == 2) ? ((num19 < 0 || num19 >= 40) ? "11" : "2") : ((num19 < 0 || num19 >= 40) ? ((num19 < 40 || num19 >= 50) ? ((num19 < 50 || num19 >= 60) ? ((num19 < 60 || num19 >= 70) ? "11" : "6") : "4") : "3") : "2"));
						switch (int_1)
						{
						case 1:
						{
							string text11 = text10;
							bool flag102 = !(text11 == "11");
							if (flag102)
							{
								bool flag103 = !(text11 == "6");
								if (flag103)
								{
									bool flag104 = !(text11 == "4");
									if (flag104)
									{
										bool flag105 = !(text11 == "3");
										if (flag105)
										{
											bool flag106 = text11 == "2";
											if (flag106)
											{
												num20 = RNG.Next(30, 35);
											}
										}
										else
										{
											num20 = RNG.Next(60, 90);
											bool flag107 = num20 % 2 != 0;
											if (flag107)
											{
												num20--;
											}
										}
									}
									else
									{
										num20 = RNG.Next(34, 70);
										bool flag108 = num20 % 2 != 0;
										if (flag108)
										{
											num20--;
										}
									}
								}
								else
								{
									num20 = RNG.Next(10, 20);
								}
							}
							else
							{
								num20 = RNG.Next(50, 90);
								bool flag109 = num20 % 2 != 0;
								if (flag109)
								{
									num20--;
								}
							}
							break;
						}
						case 2:
						{
							string text12 = text10;
							bool flag110 = !(text12 == "11");
							if (flag110)
							{
								bool flag111 = text12 == "2";
								if (flag111)
								{
									num20 = RNG.Next(11, 15);
								}
							}
							else
							{
								num20 = RNG.Next(80, 100);
								bool flag112 = num20 >= 80 && num20 < 83;
								if (flag112)
								{
									num20 = 80;
								}
								else
								{
									bool flag113 = num20 >= 83 && num20 < 86;
									if (flag113)
									{
										num20 = 80;
									}
									else
									{
										bool flag114 = num20 >= 86 && num20 < 89;
										if (flag114)
										{
											num20 = 85;
										}
										else
										{
											bool flag115 = num20 >= 89 && num20 < 92;
											if (flag115)
											{
												num20 = 85;
											}
											else
											{
												bool flag116 = num20 >= 92 && num20 < 95;
												if (flag116)
												{
													num20 = 90;
												}
												else
												{
													bool flag117 = num20 >= 95 && num20 < 98;
													if (flag117)
													{
														num20 = 95;
													}
													else
													{
														bool flag118 = num20 >= 98 && num20 <= 100;
														if (flag118)
														{
															num20 = 100;
														}
													}
												}
											}
										}
									}
								}
								bool flag119 = num20 != 85 && num20 != 95 && num20 % 2 != 0;
								if (flag119)
								{
									num20--;
								}
							}
							break;
						}
						case 3:
						case 4:
						case 5:
						case 6:
						{
							string text13 = text10;
							bool flag120 = !(text13 == "11");
							if (flag120)
							{
								bool flag121 = !(text13 == "6");
								if (flag121)
								{
									bool flag122 = !(text13 == "4");
									if (flag122)
									{
										bool flag123 = !(text13 == "3");
										if (flag123)
										{
											bool flag124 = text13 == "2";
											if (flag124)
											{
												num20 = RNG.Next(10, 14);
											}
										}
										else
										{
											num20 = RNG.Next(50, 80);
											bool flag125 = num20 % 2 != 0;
											if (flag125)
											{
												num20--;
											}
										}
									}
									else
									{
										num20 = RNG.Next(35, 50);
										bool flag126 = num20 % 2 != 0;
										if (flag126)
										{
											num20--;
										}
									}
								}
								else
								{
									num20 = RNG.Next(3, 10);
								}
							}
							else
							{
								num20 = RNG.Next(76, 100);
								bool flag127 = num20 > 80 && num20 <= 83;
								if (flag127)
								{
									num20 = 80;
								}
								else
								{
									bool flag128 = num20 > 83 && num20 <= 86;
									if (flag128)
									{
										num20 = 80;
									}
									else
									{
										bool flag129 = num20 > 86 && num20 <= 89;
										if (flag129)
										{
											num20 = 85;
										}
										else
										{
											bool flag130 = num20 > 89 && num20 <= 92;
											if (flag130)
											{
												num20 = 90;
											}
											else
											{
												bool flag131 = num20 > 92 && num20 <= 95;
												if (flag131)
												{
													num20 = 90;
												}
												else
												{
													bool flag132 = num20 > 95 && num20 <= 98;
													if (flag132)
													{
														num20 = 95;
													}
													else
													{
														bool flag133 = num20 > 98 && num20 <= 100;
														if (flag133)
														{
															num20 = 95;
														}
													}
												}
											}
										}
									}
								}
								bool flag134 = num20 != 85 && num20 != 95 && num20 % 2 != 0;
								if (flag134)
								{
									num20--;
								}
							}
							break;
						}
						}
						return int.Parse(text10) * 100000 + num20;
					}
					}
					return num;
				}
				bool flag135 = int_0 != 800000001;
				if (flag135)
				{
					bool flag136 = int_0 != 800000002;
					if (flag136)
					{
						return num;
					}
					goto IL_1C08;
				}
				IL_17CC:
				int num21 = RNG.Next(0, 120);
				int num22 = 1;
				string text14 = ((num21 < 0 || num21 >= 50) ? ((num21 < 50 || num21 >= 55) ? ((num21 < 55 || num21 >= 60) ? ((num21 < 60 || num21 >= 65) ? ((num21 < 65 || num21 >= 100) ? ((num21 < 100 || num21 >= 110) ? "10" : "8") : "7") : "5") : "4") : "3") : "1");
				if (int_1 != 1)
				{
					if (int_1 - 2 <= 4)
					{
						bool flag137 = text14 != null;
						if (flag137)
						{
							uint num23 = Class3.smethod_0(text14);
							bool flag138 = num23 <= 822911587U;
							if (flag138)
							{
								bool flag139 = num23 != 468396612U;
								if (flag139)
								{
									bool flag140 = num23 != 806133968U;
									if (flag140)
									{
										bool flag141 = num23 == 822911587U;
										if (flag141)
										{
											bool flag142 = text14 == "4";
											if (flag142)
											{
												num22 = RNG.Next(25, 36);
												bool flag143 = num22 % 2 != 0;
												if (flag143)
												{
													num22--;
												}
											}
										}
									}
									else
									{
										bool flag144 = text14 == "5";
										if (flag144)
										{
											num22 = RNG.Next(5, 10);
										}
									}
								}
								else
								{
									bool flag145 = text14 == "10";
									if (flag145)
									{
										num22 = RNG.Next(10, 25);
									}
								}
							}
							else
							{
								bool flag146 = num23 <= 873244444U;
								if (flag146)
								{
									bool flag147 = num23 != 839689206U;
									if (flag147)
									{
										bool flag148 = num23 == 873244444U;
										if (flag148)
										{
											bool flag149 = text14 == "1";
											if (flag149)
											{
												num22 = RNG.Next(8, 15);
											}
										}
									}
									else
									{
										bool flag150 = text14 == "7";
										if (flag150)
										{
											num22 = RNG.Next(20, 25);
										}
									}
								}
								else
								{
									bool flag151 = num23 != 906799682U;
									if (flag151)
									{
										bool flag152 = num23 == 1024243015U;
										if (flag152)
										{
											bool flag153 = text14 == "8";
											if (flag153)
											{
												num22 = RNG.Next(1, 2);
											}
										}
									}
									else
									{
										bool flag154 = text14 == "3";
										if (flag154)
										{
											num22 = RNG.Next(20, 40);
											bool flag155 = num22 % 2 != 0;
											if (flag155)
											{
												num22--;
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
					bool flag156 = text14 != null;
					if (flag156)
					{
						uint num24 = Class3.smethod_0(text14);
						bool flag157 = num24 <= 822911587U;
						if (flag157)
						{
							bool flag158 = num24 != 468396612U;
							if (flag158)
							{
								bool flag159 = num24 != 806133968U;
								if (flag159)
								{
									bool flag160 = num24 == 822911587U;
									if (flag160)
									{
										bool flag161 = text14 == "4";
										if (flag161)
										{
											num22 = RNG.Next(15, 25);
											bool flag162 = num22 % 2 != 0;
											if (flag162)
											{
												num22--;
											}
										}
									}
								}
								else
								{
									bool flag163 = text14 == "5";
									if (flag163)
									{
										num22 = RNG.Next(1, 10);
									}
								}
							}
							else
							{
								bool flag164 = text14 == "10";
								if (flag164)
								{
									num22 = RNG.Next(20, 25);
								}
							}
						}
						else
						{
							bool flag165 = num24 <= 873244444U;
							if (flag165)
							{
								bool flag166 = num24 != 839689206U;
								if (flag166)
								{
									bool flag167 = num24 == 873244444U;
									if (flag167)
									{
										bool flag168 = text14 == "1";
										if (flag168)
										{
											num22 = RNG.Next(5, 10);
										}
									}
								}
								else
								{
									bool flag169 = text14 == "7";
									if (flag169)
									{
										num22 = RNG.Next(15, 22);
									}
								}
							}
							else
							{
								bool flag170 = num24 != 906799682U;
								if (flag170)
								{
									bool flag171 = num24 == 1024243015U;
									if (flag171)
									{
										bool flag172 = text14 == "8";
										if (flag172)
										{
											num22 = 1;
										}
									}
								}
								else
								{
									bool flag173 = text14 == "3";
									if (flag173)
									{
										num22 = RNG.Next(25, 30);
										bool flag174 = num22 % 2 != 0;
										if (flag174)
										{
											num22--;
										}
									}
								}
							}
						}
					}
				}
				return int.Parse(text14) * 100000 + num22;
				IL_1C08:
				int num25 = RNG.Next(0, 100);
				int num26 = 1;
				string text15 = ((num25 < 0 || num25 >= 75) ? ((num25 < 75 || num25 >= 80) ? ((num25 < 80 || num25 >= 85) ? ((num25 < 85 || num25 >= 90) ? "11" : "6") : "4") : "3") : "2");
				if (int_1 != 1)
				{
					if (int_1 - 2 <= 4)
					{
						string text16 = text15;
						bool flag175 = !(text16 == "11");
						if (flag175)
						{
							bool flag176 = !(text16 == "6");
							if (flag176)
							{
								bool flag177 = !(text16 == "4");
								if (flag177)
								{
									bool flag178 = !(text16 == "3");
									if (flag178)
									{
										bool flag179 = text16 == "2";
										if (flag179)
										{
											num26 = RNG.Next(6, 10);
										}
									}
									else
									{
										num26 = RNG.Next(25, 50);
										bool flag180 = num26 % 2 != 0;
										if (flag180)
										{
											num26--;
										}
									}
								}
								else
								{
									num26 = RNG.Next(25, 50);
									bool flag181 = num26 % 2 != 0;
									if (flag181)
									{
										num26--;
									}
								}
							}
							else
							{
								num26 = RNG.Next(5, 10);
							}
						}
						else
						{
							num26 = RNG.Next(35, 45);
							bool flag182 = num26 % 2 != 0;
							if (flag182)
							{
								num26--;
							}
						}
					}
				}
				else
				{
					string text17 = text15;
					bool flag183 = !(text17 == "11");
					if (flag183)
					{
						bool flag184 = !(text17 == "6");
						if (flag184)
						{
							bool flag185 = !(text17 == "4");
							if (flag185)
							{
								bool flag186 = !(text17 == "3");
								if (flag186)
								{
									bool flag187 = text17 == "2";
									if (flag187)
									{
										num26 = RNG.Next(4, 8);
									}
								}
								else
								{
									num26 = RNG.Next(20, 40);
									bool flag188 = num26 % 2 != 0;
									if (flag188)
									{
										num26--;
									}
								}
							}
							else
							{
								num26 = RNG.Next(20, 36);
								bool flag189 = num26 % 2 != 0;
								if (flag189)
								{
									num26--;
								}
							}
						}
						else
						{
							num26 = RNG.Next(1, 10);
						}
					}
					else
					{
						num26 = RNG.Next(2, 35);
						bool flag190 = num26 % 2 != 0;
						if (flag190)
						{
							num26--;
						}
					}
				}
				num27 = int.Parse(text15) * 100000 + num26;
			}
			catch
			{
				num27 = 1;
			}
			return num27;
		}

		// Token: 0x06001428 RID: 5160 RVA: 0x00006BAD File Offset: 0x00004DAD
		public static void ThemToaDo(int map, float x, float y)
		{
			DBA.ExeSqlCommand(string.Format("INSERT INTO TBL_RANDOM_MAP(FLD_MAP, FLD_X, FLD_Y)VALUES ('{0}', '{1}', '{2}')", new object[] { map, x, y }), "PublicDb");
		}

		// Token: 0x06001429 RID: 5161 RVA: 0x001DEBD4 File Offset: 0x001DCDD4
		public static int checkLuckyItem(long iditem)
		{
			int num = 0;
			bool flag = iditem <= 1008000073L;
			if (flag)
			{
				bool flag2 = iditem <= 800000022L;
				if (flag2)
				{
					long num2 = iditem - 800000003L;
					bool flag3 = num2 <= 5L;
					if (flag3)
					{
						switch ((uint)num2)
						{
						case 0U:
						case 4U:
							goto IL_23A;
						case 1U:
						case 5U:
							goto IL_240;
						case 2U:
							goto IL_247;
						case 3U:
							return num;
						}
					}
					long num3 = iditem - 800000020L;
					bool flag4 = num3 > 2L;
					if (flag4)
					{
						return num;
					}
					switch ((uint)num3)
					{
					case 0U:
						break;
					case 1U:
						goto IL_240;
					case 2U:
						goto IL_247;
					default:
						return num;
					}
				}
				else
				{
					bool flag5 = iditem == 800000029L;
					if (flag5)
					{
						goto IL_25C;
					}
					bool flag6 = iditem == 1008000071L;
					if (flag6)
					{
						goto IL_255;
					}
					bool flag7 = iditem != 1008000073L;
					if (flag7)
					{
						return num;
					}
					goto IL_24E;
				}
			}
			else
			{
				bool flag8 = iditem <= 1008001074L;
				if (flag8)
				{
					bool flag9 = iditem == 1008000136L;
					if (flag9)
					{
						goto IL_25C;
					}
					bool flag10 = iditem == 1008000412L;
					if (flag10)
					{
						goto IL_255;
					}
					long num4 = iditem - 1008001071L;
					bool flag11 = num4 > 3L;
					if (flag11)
					{
						return num;
					}
					switch ((uint)num4)
					{
					case 0U:
						break;
					case 1U:
						goto IL_240;
					case 2U:
						goto IL_247;
					case 3U:
						goto IL_24E;
					default:
						return num;
					}
				}
				else
				{
					bool flag12 = iditem == 1008001137L || iditem == 1008001138L;
					if (flag12)
					{
						return 10;
					}
					long num5 = iditem - 1008002480L;
					bool flag13 = num5 > 2L;
					if (flag13)
					{
						return num;
					}
					switch ((uint)num5)
					{
					case 0U:
						return 10;
					case 1U:
						return 15;
					case 2U:
						return 20;
					default:
						return num;
					}
				}
			}
			IL_23A:
			return 5;
			IL_240:
			return 10;
			IL_247:
			return 15;
			IL_24E:
			return 20;
			IL_255:
			return 30;
			IL_25C:
			return 25;
		}

		// Token: 0x0600142A RID: 5162 RVA: 0x001DEE48 File Offset: 0x001DD048
		public static byte[] Drop_test(Players yxqname, int itemid, int vlhc_x, int vlhc_y)
		{
			bool flag = World.jlMsg == 1;
			if (flag)
			{
				Form1.WriteLine(0, "Drop_VLHC");
			}
			byte[] array3;
			try
			{
				long dbitmeId = RxjhClass.GetDBItmeId();
				byte[] array = new byte[(World.GameVersion <= 14.0) ? 76 : 73];
				byte[] bytes = BitConverter.GetBytes(dbitmeId);
				byte[] array2 = new byte[20];
				ItmeClass itmeClass;
				bool flag2 = World.Itme.TryGetValue(itemid, out itmeClass);
				if (flag2)
				{
					bool flag3 = itmeClass.FLD_QUESTITEM == 1;
					if (flag3)
					{
						bool flag4 = yxqname != null;
						if (flag4)
						{
							int num = yxqname.Find_Package_Empty(yxqname);
							bool flag5 = num != -1;
							if (flag5)
							{
								yxqname.AddItems(bytes, BitConverter.GetBytes(itemid), num, BitConverter.GetBytes(1), new byte[56]);
							}
						}
						return null;
					}
					try
					{
						Buffer.BlockCopy(BitConverter.GetBytes(0), 0, array2, 0, 4);
						Buffer.BlockCopy(BitConverter.GetBytes(0), 0, array2, 4, 4);
						Buffer.BlockCopy(BitConverter.GetBytes(0), 0, array2, 8, 4);
						Buffer.BlockCopy(BitConverter.GetBytes(0), 0, array2, 12, 4);
						Buffer.BlockCopy(BitConverter.GetBytes(0), 0, array2, 16, 4);
						Buffer.BlockCopy(bytes, 0, array, 0, 4);
						Buffer.BlockCopy(array2, 0, array, 16, 20);
						Buffer.BlockCopy(BitConverter.GetBytes(itemid), 0, array, 8, 4);
						Buffer.BlockCopy(BitConverter.GetBytes(1), 0, array, 12, 4);
						bool flag6 = itmeClass.FLD_NJ != 0;
						if (flag6)
						{
							Buffer.BlockCopy(BitConverter.GetBytes(itmeClass.FLD_NJ), 0, array, 60, 2);
						}
					}
					catch (Exception)
					{
						return null;
					}
					X_Mat_Dat_Vat_Pham_Loai x_Mat_Dat_Vat_Pham_Loai;
					try
					{
						x_Mat_Dat_Vat_Pham_Loai = new X_Mat_Dat_Vat_Pham_Loai(array, yxqname.NhanVatToaDo_X, yxqname.NhanVatToaDo_Y, 15f, yxqname.NhanVatToaDo_BanDo, yxqname, 0, 2);
						bool flag7 = x_Mat_Dat_Vat_Pham_Loai == null;
						if (flag7)
						{
							return null;
						}
						bool flag8 = !World.ItmeTeM.ContainsKey(dbitmeId);
						if (flag8)
						{
							World.ItmeTeM.Add(dbitmeId, x_Mat_Dat_Vat_Pham_Loai);
						}
					}
					catch (Exception)
					{
						return null;
					}
					try
					{
						bool flag9 = World.ItmeTeM.ContainsKey(dbitmeId);
						if (flag9)
						{
							x_Mat_Dat_Vat_Pham_Loai.GetARangeOfPlayersSendGroundIncreaseItemSoLieuPackage();
						}
						return array;
					}
					catch (Exception)
					{
						return null;
					}
				}
				array3 = null;
			}
			catch (Exception)
			{
				array3 = null;
			}
			finally
			{
			}
			return array3;
		}

		// Token: 0x0600142B RID: 5163 RVA: 0x001DF104 File Offset: 0x001DD304
		public static void AnnounceUpgrade(int PID, string TenNhanVat, int CuongHoaGiaiDoan, int NhanVatTheLuc)
		{
			byte[] array = Converter.hexStringToByte("AA555E002C01005050000100000002000000000000000A000000C900000042EEF80500000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000002000000000000008AF855AA");
			byte[] bytes = Encoding.Default.GetBytes(TenNhanVat);
			Buffer.BlockCopy(bytes, 0, array, 38, bytes.Length);
			Buffer.BlockCopy(BitConverter.GetBytes(CuongHoaGiaiDoan), 0, array, 22, 1);
			Buffer.BlockCopy(BitConverter.GetBytes(PID), 0, array, 30, 4);
			Buffer.BlockCopy(BitConverter.GetBytes(NhanVatTheLuc), 0, array, 88, 1);
			foreach (Players players in World.allConnectedChars.Values)
			{
				bool flag = players.Client != null && !players.Client.TreoMay;
				if (flag)
				{
					players.Client.SendMultiplePackage(array, array.Length);
				}
			}
		}

		// Token: 0x0600142C RID: 5164 RVA: 0x001DF1DC File Offset: 0x001DD3DC
		public static int checkSpecialWeapons(long idItem)
		{
			bool flag = (idItem >= 100204001L && idItem <= 100204010L) || (idItem >= 100204026L && idItem <= 100204027L) || (idItem >= 100204033L && idItem <= 100204034L);
			int num;
			if (flag)
			{
				num = 8;
			}
			else
			{
				bool flag2 = (idItem >= 200204001L && idItem <= 200204010L) || (idItem >= 200204026L && idItem <= 200204027L) || (idItem >= 200204033L && idItem <= 200204034L);
				if (flag2)
				{
					num = 9;
				}
				else
				{
					bool flag3 = (idItem >= 300204001L && idItem <= 300204010L) || (idItem >= 300204026L && idItem <= 300204027L) || (idItem >= 300204033L && idItem <= 300204034L);
					if (flag3)
					{
						num = 12;
					}
					else
					{
						bool flag4 = (idItem >= 400204001L && idItem <= 400204010L) || (idItem >= 400204026L && idItem <= 400204027L) || (idItem >= 400204033L && idItem <= 400204034L);
						if (flag4)
						{
							num = 11;
						}
						else
						{
							bool flag5 = (idItem >= 500204001L && idItem <= 500204010L) || (idItem >= 500204026L && idItem <= 500204027L) || (idItem >= 500204033L && idItem <= 500204034L);
							if (flag5)
							{
								num = 13;
							}
							else
							{
								num = 0;
							}
						}
					}
				}
			}
			return num;
		}

		// Token: 0x0600142D RID: 5165 RVA: 0x001DF374 File Offset: 0x001DD574
		public static bool isNTCItem(long iditem)
		{
			return (iditem >= 1008000261L && iditem <= 1008000286L) || (iditem >= 1008001390L && iditem <= 1008001392L) || iditem == 1008000237L;
		}

		// Token: 0x0600142E RID: 5166 RVA: 0x001DF3B8 File Offset: 0x001DD5B8
		public static int Set_Total_DiemSo(int Giet, int Chet, int NPC_DiemSo)
		{
			double num = (double)(Giet - Chet) * 1.5;
			bool flag = num < 0.0;
			if (flag)
			{
				num = 0.0;
			}
			return (int)num + NPC_DiemSo;
		}

		// Token: 0x0600142F RID: 5167 RVA: 0x001DF3FC File Offset: 0x001DD5FC
		public static void ForceWar_Ranking_Rewards2()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT * FROM EventTop WHERE TotalDiemSo != 0 ORDER BY TotalDiemSo DESC", new object[0]), "GameServer");
			bool flag = dbtoDataTable != null;
			if (flag)
			{
				bool flag2 = dbtoDataTable.Rows.Count == 0;
				if (flag2)
				{
					Form1.WriteLine(1, "RankingAll ---- no data");
				}
				else
				{
					for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
					{
						ForceWarRewardsClass rewards_By_Top = ForceWarRewardsClass.GetRewards_By_Top(i + 1, 0);
						bool flag3 = rewards_By_Top != null;
						if (flag3)
						{
							Players players = World.KiemTra_Ten_NguoiChoi(dbtoDataTable.Rows[i]["TenNhanVat"].ToString());
							ForceWarRewardsClass.Send_ForceWar_Rewards(rewards_By_Top, players);
							Form1.WriteLine(1, string.Concat(new object[]
							{
								"User Name : ",
								dbtoDataTable.Rows[i]["TenNhanVat"].ToString(),
								"| All - Rank : ",
								i + 1
							}));
						}
					}
				}
				DataTable dbtoDataTable2 = DBA.GetDBToDataTable(string.Format("SELECT * FROM EventTop WHERE TotalDiemSo!=0 AND TheLuc='Chinh' ORDER BY TotalDiemSo DESC", new object[0]), "GameServer");
				bool flag4 = dbtoDataTable2 != null;
				if (flag4)
				{
					bool flag5 = dbtoDataTable2.Rows.Count == 0;
					if (flag5)
					{
						Form1.WriteLine(1, "Ranking_Yin ---- no data");
					}
					else
					{
						for (int j = 0; j < dbtoDataTable2.Rows.Count; j++)
						{
							ForceWarRewardsClass rewards_By_Top2 = ForceWarRewardsClass.GetRewards_By_Top(j + 1, 1);
							bool flag6 = rewards_By_Top2 != null;
							if (flag6)
							{
								Players players2 = World.KiemTra_Ten_NguoiChoi(dbtoDataTable2.Rows[j]["TenNhanVat"].ToString());
								ForceWarRewardsClass.Send_ForceWar_Rewards(rewards_By_Top2, players2);
								Form1.WriteLine(1, string.Concat(new object[]
								{
									"User Name : ",
									dbtoDataTable2.Rows[j]["TenNhanVat"].ToString(),
									"| YIN - Rank : ",
									j + 1
								}));
							}
						}
					}
					DataTable dbtoDataTable3 = DBA.GetDBToDataTable(string.Format("SELECT * FROM EventTop WHERE TotalDiemSo!=0 AND TheLuc='Ta'  ORDER BY TotalDiemSo DESC", new object[0]), "GameServer");
					bool flag7 = dbtoDataTable3 != null;
					if (flag7)
					{
						bool flag8 = dbtoDataTable3.Rows.Count == 0;
						if (flag8)
						{
							Form1.WriteLine(1, "Ranking_Yang ---- no data");
						}
						else
						{
							for (int k = 0; k < dbtoDataTable3.Rows.Count; k++)
							{
								ForceWarRewardsClass rewards_By_Top3 = ForceWarRewardsClass.GetRewards_By_Top(k + 1, 2);
								bool flag9 = rewards_By_Top3 != null;
								if (flag9)
								{
									Players players3 = World.KiemTra_Ten_NguoiChoi(dbtoDataTable3.Rows[k]["TenNhanVat"].ToString());
									ForceWarRewardsClass.Send_ForceWar_Rewards(rewards_By_Top3, players3);
									Form1.WriteLine(1, string.Concat(new object[]
									{
										"User Name : ",
										dbtoDataTable3.Rows[k]["TenNhanVat"].ToString(),
										"| YANG - Rank : ",
										k + 1
									}));
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06001430 RID: 5168 RVA: 0x001DF738 File Offset: 0x001DD938
		public static void ForceWar_Ranking_Rewards()
		{
			IOrderedEnumerable<EventTopClass> orderedEnumerable = World.EventTop.Values.OrderByDescending((EventTopClass p) => World.Set_Total_DiemSo(p.GietNguoiSoLuong, p.TuVongSoLuong, p.NPC_DiemSo));
			int num = 1;
			foreach (EventTopClass eventTopClass in orderedEnumerable)
			{
				Form1.WriteLine(1, string.Concat(new object[] { "User Name : ", eventTopClass.TenNhanVat, "| Rank : ", num }));
				ForceWarRewardsClass rewards_By_Top = ForceWarRewardsClass.GetRewards_By_Top(num, 0);
				bool flag = rewards_By_Top != null;
				if (flag)
				{
					Players players = World.KiemTra_Ten_NguoiChoi(eventTopClass.TenNhanVat);
					ForceWarRewardsClass.Send_ForceWar_Rewards(rewards_By_Top, players);
				}
				Form1.WriteLine(1, "Reward_Name : " + rewards_By_Top.Reward_Name);
				num++;
			}
			int num2 = 1;
			foreach (EventTopClass eventTopClass2 in orderedEnumerable)
			{
				bool flag2 = eventTopClass2.TheLuc == "Chinh";
				if (flag2)
				{
					Form1.WriteLine(1, string.Concat(new object[] { "User Name : ", eventTopClass2.TenNhanVat, "| Chinh - Rank : ", num2 }));
					ForceWarRewardsClass rewards_By_Top2 = ForceWarRewardsClass.GetRewards_By_Top(num2, 1);
					bool flag3 = rewards_By_Top2 != null;
					if (flag3)
					{
						Players players2 = World.KiemTra_Ten_NguoiChoi(eventTopClass2.TenNhanVat);
						ForceWarRewardsClass.Send_ForceWar_Rewards(rewards_By_Top2, players2);
					}
					Form1.WriteLine(1, "Reward_Name : " + rewards_By_Top2.Reward_Name);
					num2++;
				}
			}
			int num3 = 1;
			foreach (EventTopClass eventTopClass3 in orderedEnumerable)
			{
				bool flag4 = eventTopClass3.TheLuc == "Ta";
				if (flag4)
				{
					Form1.WriteLine(1, string.Concat(new object[] { "User Name : ", eventTopClass3.TenNhanVat, "| Ta - Rank : ", num3 }));
					ForceWarRewardsClass rewards_By_Top3 = ForceWarRewardsClass.GetRewards_By_Top(num3, 2);
					bool flag5 = rewards_By_Top3 != null;
					if (flag5)
					{
						Players players3 = World.KiemTra_Ten_NguoiChoi(eventTopClass3.TenNhanVat);
						ForceWarRewardsClass.Send_ForceWar_Rewards(rewards_By_Top3, players3);
					}
					Form1.WriteLine(1, "Reward_Name : " + rewards_By_Top3.Reward_Name);
					num3++;
				}
			}
		}

		// Token: 0x06001431 RID: 5169 RVA: 0x001DF9F4 File Offset: 0x001DDBF4
		public static void TMDC_Ranking_Reward()
		{
			try
			{
				IOrderedEnumerable<ThanMaDaiChienTopClass> orderedEnumerable = from p in World.List_Player_ThanMa.Values
					orderby p.DiemSo + p.DiemSatThuongTru descending, p.DangCap
					select p;
				bool flag = World.TMDC_QuyDoiSatThuongTru != 0;
				if (flag)
				{
					orderedEnumerable = from p in World.List_Player_ThanMa.Values
						orderby p.DiemSo + p.DiemSatThuongTru descending, p.SatThuongTru descending
						select p;
				}
				int num = 1;
				foreach (ThanMaDaiChienTopClass thanMaDaiChienTopClass in orderedEnumerable)
				{
					TMDCRewardSettingsClass rewards_By_Top = TMDCRewardSettingsClass.GetRewards_By_Top(num, 0);
					bool flag2 = rewards_By_Top != null;
					if (flag2)
					{
						thanMaDaiChienTopClass.NguoiChoi.AddRewardsFromEvent(rewards_By_Top.Bonus_VoHoang, rewards_By_Top.Bonus_VoHuan, rewards_By_Top.Bonus_Gold, rewards_By_Top.Bonus_Cash, rewards_By_Top.Bonus_Item);
					}
					else
					{
						Form1.WriteLine(1, "TMDC_Ranking_Reward Null: ");
					}
					num++;
				}
			}
			catch (Exception ex)
			{
				int num2 = 1;
				string text = "TMDC_Ranking_Reward Error : ";
				Exception ex2 = ex;
				Form1.WriteLine(num2, text + ((ex2 != null) ? ex2.ToString() : null));
			}
		}

		// Token: 0x06001432 RID: 5170 RVA: 0x001DFB98 File Offset: 0x001DDD98
		public static void TLCRewards()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT * FROM EventTop WHERE TotalDiemSo != 0 ORDER BY TotalDiemSo DESC", new object[0]), "GameServer");
			bool flag = dbtoDataTable != null && dbtoDataTable.Rows.Count > 0;
			if (flag)
			{
				for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
				{
					string text = dbtoDataTable.Rows[i]["TenNhanVat"].ToString();
					World.Get_TLCRewards(text, i, 0);
				}
			}
			DataTable dbtoDataTable2 = DBA.GetDBToDataTable(string.Format("SELECT * FROM EventTop WHERE TotalDiemSo!=0 AND TheLuc='Chinh'  ORDER BY TotalDiemSo DESC", new object[0]), "GameServer");
			bool flag2 = dbtoDataTable2 != null && dbtoDataTable2.Rows.Count > 0;
			if (flag2)
			{
				for (int j = 0; j < dbtoDataTable2.Rows.Count; j++)
				{
					string text2 = dbtoDataTable2.Rows[j]["TenNhanVat"].ToString();
					World.Get_TLCRewards(text2, j, 1);
				}
			}
			DataTable dbtoDataTable3 = DBA.GetDBToDataTable(string.Format("SELECT * FROM EventTop WHERE TotalDiemSo!=0 AND TheLuc='Ta'  ORDER BY TotalDiemSo DESC", new object[0]), "GameServer");
			bool flag3 = dbtoDataTable3 != null && dbtoDataTable3.Rows.Count > 0;
			if (flag3)
			{
				for (int k = 0; k < dbtoDataTable3.Rows.Count; k++)
				{
					string text3 = dbtoDataTable3.Rows[k]["TenNhanVat"].ToString();
					World.Get_TLCRewards(text3, k, 2);
				}
			}
		}

		// Token: 0x06001433 RID: 5171 RVA: 0x001DFD2C File Offset: 0x001DDF2C
		public static void TLCRewards_NewType()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT * FROM EventTop WHERE GietNguoiSoLuong != 0 ORDER BY GietNguoiSoLuong DESC, TuVongSoLuong ASC", new object[0]), "GameServer");
			bool flag = dbtoDataTable != null && dbtoDataTable.Rows.Count > 0;
			if (flag)
			{
				for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
				{
					string text = dbtoDataTable.Rows[i]["TenNhanVat"].ToString();
					World.Get_TLCRewards(text, i, 0);
				}
			}
			DataTable dbtoDataTable2 = DBA.GetDBToDataTable(string.Format("SELECT * FROM EventTop WHERE GietNguoiSoLuong!=0 AND TheLuc='Chinh'  ORDER BY GietNguoiSoLuong DESC, TuVongSoLuong ASC", new object[0]), "GameServer");
			bool flag2 = dbtoDataTable2 != null && dbtoDataTable2.Rows.Count > 0;
			if (flag2)
			{
				for (int j = 0; j < dbtoDataTable2.Rows.Count; j++)
				{
					string text2 = dbtoDataTable2.Rows[j]["TenNhanVat"].ToString();
					World.Get_TLCRewards(text2, j, 1);
				}
			}
			DataTable dbtoDataTable3 = DBA.GetDBToDataTable(string.Format("SELECT * FROM EventTop WHERE GietNguoiSoLuong!=0 AND TheLuc='Ta'  ORDER BY GietNguoiSoLuong DESC, TuVongSoLuong ASC", new object[0]), "GameServer");
			bool flag3 = dbtoDataTable3 != null && dbtoDataTable3.Rows.Count > 0;
			if (flag3)
			{
				for (int k = 0; k < dbtoDataTable3.Rows.Count; k++)
				{
					string text3 = dbtoDataTable3.Rows[k]["TenNhanVat"].ToString();
					World.Get_TLCRewards(text3, k, 2);
				}
			}
		}

		// Token: 0x06001434 RID: 5172 RVA: 0x001DFEC0 File Offset: 0x001DE0C0
		public static void Get_TLCRewards(string name, int rank, int force)
		{
			rank++;
			foreach (ForceWarRewardsClass forceWarRewardsClass in World.List_ForceWarRewards.Values)
			{
				bool flag = forceWarRewardsClass.Win_Lose_Draw == 0 && forceWarRewardsClass.Force == force && forceWarRewardsClass.Top == rank;
				if (flag)
				{
					string text = "none";
					DBA.ExeSqlCommand(string.Format("INSERT INTO ForceWar_Rewards_Request(FLD_ID,FLD_Name,FLD_VoHuan,FLD_Gold,FLD_VoHoang,FLD_Cash,FLD_Item,FLD_Reward_Name)VALUES('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}')", new object[] { text, name, forceWarRewardsClass.Bonus_VoHuan, forceWarRewardsClass.Bonus_Gold, forceWarRewardsClass.Bonus_VoHoang, forceWarRewardsClass.Bonus_Cash, forceWarRewardsClass.Bonus_Item, forceWarRewardsClass.Reward_Name }), "GameServer");
				}
			}
		}

		// Token: 0x06001435 RID: 5173 RVA: 0x001DFFB8 File Offset: 0x001DE1B8
		public static void CheckAddCash()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT * FROM AddCash_Request", new object[0]), "rxjhaccount");
			bool flag = dbtoDataTable != null && dbtoDataTable.Rows.Count != 0;
			if (flag)
			{
				for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
				{
					string text = dbtoDataTable.Rows[i]["FLD_NAME"].ToString();
					int num = int.Parse(dbtoDataTable.Rows[i]["Cash_Request"].ToString());
					int num2 = int.Parse(dbtoDataTable.Rows[i]["TichLuy_Request"].ToString());
					int num3 = int.Parse(dbtoDataTable.Rows[i]["ID"].ToString());
					string text2 = dbtoDataTable.Rows[i]["Time_Request"].ToString();
					string text3 = dbtoDataTable.Rows[i]["FLD_ID"].ToString();
					bool flag2 = World.KiemTra_Ten_NguoiChoi(text) != null;
					if (flag2)
					{
						bool flag3 = num != 0;
						if (flag3)
						{
							Players players = World.KiemTra_Ten_NguoiChoi(text);
							players.KiemSoatCash_SoLuong(num, 1);
							players.Save_CashData();
							players.GameMessage("Baòn ðaÞ nhâòn ðýõòc " + num.ToString() + " @ týÌ Admin", 13, "Add Cash");
							players.GameMessage("Cash hiêòn taòi cuÒa baòn laÌ : " + players.FLD_RXPIONT.ToString() + "@", 7, "");
							DateTime now = DateTime.Now;
							RxjhClass.LogAddCash(text3, text, num, num2, text2);
						}
						bool flag4 = num2 != 0;
						if (flag4)
						{
							Players players2 = World.KiemTra_Ten_NguoiChoi(text);
							players2.FLD_VIP_Point += num2;
							players2.GameMessage("Baòn ðaÞ nhâòn ðýõòc " + num2.ToString() + " ðiêÒm VIP", 13, "");
							players2.GameMessage("ÐiêÒm VIP baòn ðang coì : " + players2.FLD_VIP_Point.ToString() + "ðiêÒm", 7, "");
							RxjhClass.LogAddCash(text3, text, num, num2, text2);
						}
						bool flag5 = World.HeThongDiemHoangKim_BatTat != 0;
						if (flag5)
						{
							int num4 = int.Parse(dbtoDataTable.Rows[i]["DiemHoangKim_Request"].ToString());
							bool flag6 = num4 != 0;
							if (flag6)
							{
								Players players3 = World.KiemTra_Ten_NguoiChoi(text);
								players3.Player_DiemHoangKim += num4;
								players3.GameMessage("Baòn ðaÞ nhâòn ðýõòc " + num4.ToString() + " ðiêÒm Hoang Kim", 13, "");
								players3.GameMessage("Baòn ðang coì : " + players3.Player_DiemHoangKim.ToString() + "ðiêÒm Hoang Kim", 7, "");
								RxjhClass.LogAddCash(text3, text, num, num2, text2);
							}
						}
						DBA.ExeSqlCommand(string.Format("DELETE AddCash_Request WHERE ID='{0}'", num3), "rxjhaccount");
					}
				}
			}
		}

		// Token: 0x06001436 RID: 5174 RVA: 0x001E02E4 File Offset: 0x001DE4E4
		public static void CheckAddForceWarRewards()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT * FROM ForceWar_Rewards_Request Where FLD_Status = 0", new object[0]), "GameServer");
			bool flag = dbtoDataTable != null;
			if (flag)
			{
				bool flag2 = dbtoDataTable.Rows.Count != 0;
				if (flag2)
				{
					try
					{
						for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
						{
							string text = dbtoDataTable.Rows[i]["FLD_ID"].ToString();
							string text2 = dbtoDataTable.Rows[i]["FLD_NAME"].ToString();
							long num = long.Parse(dbtoDataTable.Rows[i]["FLD_Gold"].ToString());
							int num2 = int.Parse(dbtoDataTable.Rows[i]["FLD_VoHoang"].ToString());
							int num3 = int.Parse(dbtoDataTable.Rows[i]["FLD_VoHuan"].ToString());
							int.Parse(dbtoDataTable.Rows[i]["ID"].ToString());
							int num4 = int.Parse(dbtoDataTable.Rows[i]["FLD_Cash"].ToString());
							string text3 = dbtoDataTable.Rows[i]["FLD_ITEM"].ToString();
							string text4 = dbtoDataTable.Rows[i]["FLD_Reward_Name"].ToString();
							Players players = World.KiemTra_Ten_NguoiChoi(text2);
							bool flag3 = players != null;
							if (flag3)
							{
								bool flag4 = num2 != 0;
								if (flag4)
								{
									players.Player_VoHoang += num2;
								}
								bool flag5 = num != 0L;
								if (flag5)
								{
									players.KiemSoatGold_SoLuong(num, 1);
								}
								bool flag6 = num3 != 0;
								if (flag6)
								{
									players.Player_WuXun += num3;
									players.GameMessage("Baòn ðaÞ nhâòn ðýõòc " + num3.ToString() + " VoÞ Huân", 13, "");
								}
								bool flag7 = num4 != 0;
								if (flag7)
								{
									players.KiemSoatCash_SoLuong(num4, 1);
								}
								bool flag8 = text3 != "";
								if (flag8)
								{
									string[] array = text3.Split(new char[] { ';' });
									for (int j = 0; j < array.Length; j++)
									{
										int num5 = players.Find_Package_Empty(players);
										bool flag9 = num5 != -1;
										if (flag9)
										{
											string[] array2 = array[j].Split(new char[] { ',' });
											bool flag10 = array2.Length == 12;
											if (flag10)
											{
												players.AddItemOptions(int.Parse(array2[0]), num5, int.Parse(array2[1]), int.Parse(array2[2]), int.Parse(array2[3]), int.Parse(array2[4]), int.Parse(array2[5]), int.Parse(array2[6]), int.Parse(array2[7]), int.Parse(array2[8]), int.Parse(array2[9]), int.Parse(array2[10]), int.Parse(array2[11]), 0);
											}
											else
											{
												players.GameMessage(string.Concat(new object[] { "ERROR! Item Rewards: Name: [", text2, "] - INDEX: [", j, "]" }));
											}
										}
										else
										{
											players.GameMessage("Tuìi ðôÌ ðaÞ ðâÌy!");
										}
									}
								}
								players.UpdateMartialArtsAndStatus();
								players.UpdateMoneyAndWeight();
								players.Update_Item_In_Bag();
								DBA.ExeSqlCommand(string.Format("UPDATE ForceWar_Rewards_Request SET FLD_Status=1, FLD_Time_Added = GETDATE() WHERE FLD_NAME ='{0}' AND FLD_Status=0", text2), "GameServer");
								string text5 = string.Concat(new object[]
								{
									"UserId : ", text, " - Username : ", text2, "|R.Name: ", text4, " |Gold: ", num, " |VoHoang: ", num2,
									" |VoHuan: ", num3, " |Cash: ", num4, " |Item : ", text3
								});
								logo.log_AddForceWarRewards(text5);
							}
						}
					}
					catch
					{
						Form1.WriteLine(1, "CheckAddForceWarRewards Error!!!");
					}
				}
				dbtoDataTable.Dispose();
			}
		}

		// Token: 0x06001437 RID: 5175 RVA: 0x001E0778 File Offset: 0x001DE978
		public static void SetMemberOffline()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT * FROM TBL_XWWL_Char", new object[0]), "GameServer");
			DataTable dbtoDataTable2 = DBA.GetDBToDataTable(string.Format("SELECT * FROM TBL_XWWL_Warehouse", new object[0]), "GameServer");
			bool flag = dbtoDataTable != null;
			if (flag)
			{
				bool flag2 = dbtoDataTable.Rows.Count == 0;
				if (flag2)
				{
					Form1.WriteLine(1, "SetMemberOffline ---- no data");
				}
				bool flag3 = dbtoDataTable2.Rows.Count == 0;
				if (flag3)
				{
					Form1.WriteLine(1, "SetStoreOffline ---- no data");
				}
				else
				{
					World.MemberOffline.Clear();
					for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
					{
						MemberOfflineClass memberOfflineClass = new MemberOfflineClass();
						memberOfflineClass.ID = i;
						memberOfflineClass.UserID = (string)dbtoDataTable.Rows[i]["FLD_ID"];
						memberOfflineClass.UserName = (string)dbtoDataTable.Rows[i]["FLD_NAME"];
						memberOfflineClass.Item_In_Bag_Offline = (byte[])dbtoDataTable.Rows[i]["FLD_ITEM"];
						memberOfflineClass.Item_Wear_Offline = (byte[])dbtoDataTable.Rows[i]["FLD_WEARITEM"];
						memberOfflineClass.Item_Store_Offline = null;
						for (int j = 0; j < dbtoDataTable2.Rows.Count; j++)
						{
							bool flag4 = (string)dbtoDataTable2.Rows[j]["FLD_NAME"] == (string)dbtoDataTable.Rows[i]["FLD_NAME"];
							if (flag4)
							{
								memberOfflineClass.Item_Store_Offline = (byte[])dbtoDataTable2.Rows[j]["FLD_ITEM"];
							}
						}
						World.MemberOffline.Add(memberOfflineClass.ID, memberOfflineClass);
					}
					Form1.WriteLine(2, "Load Member_Offline: " + dbtoDataTable.Rows.Count.ToString());
				}
				dbtoDataTable.Dispose();
			}
		}

		// Token: 0x06001438 RID: 5176 RVA: 0x001E09C0 File Offset: 0x001DEBC0
		public static void SetAccountOffline()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT * FROM TBL_ACCOUNT", new object[0]), "rxjhaccount");
			DataTable dbtoDataTable2 = DBA.GetDBToDataTable(string.Format("SELECT * FROM TBL_XWWL_PublicWarehouse", new object[0]), "GameServer");
			bool flag = dbtoDataTable != null && dbtoDataTable != null;
			if (flag)
			{
				bool flag2 = dbtoDataTable.Rows.Count == 0;
				if (flag2)
				{
					Form1.WriteLine(1, "SetAccountOffline ---- no data");
				}
				bool flag3 = dbtoDataTable2.Rows.Count == 0;
				if (flag3)
				{
					Form1.WriteLine(1, "SetPublicStoreOffline ---- no data");
				}
				else
				{
					World.AccountOffline.Clear();
					for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
					{
						AccountOfflineClass accountOfflineClass = new AccountOfflineClass();
						accountOfflineClass.ID = i;
						accountOfflineClass.UserID = dbtoDataTable.Rows[i]["FLD_ID"].ToString();
						accountOfflineClass.Online = (int)dbtoDataTable.Rows[i]["FLD_ONLINE"];
						accountOfflineClass.Item_PublicStore_Offline = null;
						for (int j = 0; j < dbtoDataTable2.Rows.Count; j++)
						{
							bool flag4 = (string)dbtoDataTable2.Rows[j]["FLD_ID"] == (string)dbtoDataTable.Rows[i]["FLD_ID"];
							if (flag4)
							{
								accountOfflineClass.Item_PublicStore_Offline = (byte[])dbtoDataTable2.Rows[j]["FLD_ITEM"];
							}
						}
						World.AccountOffline.Add(accountOfflineClass.ID, accountOfflineClass);
					}
					Form1.WriteLine(2, "Load Member_Offline: " + dbtoDataTable.Rows.Count.ToString());
				}
				dbtoDataTable.Dispose();
			}
		}

		// Token: 0x06001439 RID: 5177 RVA: 0x001E0BC4 File Offset: 0x001DEDC4
		public static void Write_DB_PublicStore(string userid)
		{
			foreach (AccountOfflineClass accountOfflineClass in World.AccountOffline.Values)
			{
				bool flag = accountOfflineClass.UserID == userid;
				if (flag)
				{
					string text = "";
					for (int i = 0; i < 60; i++)
					{
						string text2 = Converter.ToString(accountOfflineClass.Packet_PublicStore_Offline[i].VatPham_byte);
						text += text2;
					}
					string text3 = "0x" + text;
					DBA.GetDBToDataTable(string.Format("Update TBL_XWWL_PublicWarehouse Set FLD_ITEM = Convert(varbinary(MAX),{0}) Where FLD_ID ='{1}'", new object[] { text3, userid }), "GameServer");
				}
			}
		}

		// Token: 0x0600143A RID: 5178 RVA: 0x001E0CA0 File Offset: 0x001DEEA0
		public static void Write_DB_Store(string username)
		{
			foreach (MemberOfflineClass memberOfflineClass in World.MemberOffline.Values)
			{
				bool flag = memberOfflineClass.UserName == username;
				if (flag)
				{
					string text = "";
					for (int i = 0; i < 60; i++)
					{
						string text2 = Converter.ToString(memberOfflineClass.Packet_Store_Offline[i].VatPham_byte);
						text += text2;
					}
					string text3 = "0x" + text;
					DBA.GetDBToDataTable(string.Format("Update TBL_XWWL_Warehouse Set FLD_ITEM = Convert(varbinary(MAX),{0}) Where FLD_NAME ='{1}'", new object[] { text3, username }), "GameServer");
				}
			}
		}

		// Token: 0x0600143B RID: 5179 RVA: 0x001E0D7C File Offset: 0x001DEF7C
		public static void Write_DB_Wear(string username)
		{
			foreach (MemberOfflineClass memberOfflineClass in World.MemberOffline.Values)
			{
				bool flag = memberOfflineClass.UserName == username;
				if (flag)
				{
					string text = "";
					for (int i = 0; i < 16; i++)
					{
						string text2 = Converter.ToString(memberOfflineClass.Packet_ItemWear_Offline[i].VatPham_byte);
						text += text2;
					}
					string text3 = "0x" + text;
					DBA.GetDBToDataTable(string.Format("Update TBL_XWWL_Char Set FLD_WEARITEM = Convert(varbinary(MAX),{0}) Where FLD_NAME ='{1}'", new object[] { text3, username }), "GameServer");
				}
			}
		}

		// Token: 0x0600143C RID: 5180 RVA: 0x001E0E58 File Offset: 0x001DF058
		public static void Write_DB_Bag(string username)
		{
			foreach (MemberOfflineClass memberOfflineClass in World.MemberOffline.Values)
			{
				bool flag = memberOfflineClass.UserName == username;
				if (flag)
				{
					string text = "";
					for (int i = 0; i < 96; i++)
					{
						string text2 = Converter.ToString(memberOfflineClass.Packet_Item_Offline[i].VatPham_byte);
						text += text2;
					}
					string text3 = "0x" + text;
					DBA.GetDBToDataTable(string.Format("Update TBL_XWWL_Char Set FLD_ITEM = Convert(varbinary(MAX),{0}) Where FLD_NAME ='{1}'", new object[] { text3, username }), "GameServer");
				}
			}
		}

		// Token: 0x0600143D RID: 5181 RVA: 0x001E0F34 File Offset: 0x001DF134
		public static void SetSpinClass()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT * FROM TBL_SPIN", new object[0]), "PublicDb");
			bool flag = dbtoDataTable != null;
			if (flag)
			{
				bool flag2 = dbtoDataTable.Rows.Count == 0;
				if (flag2)
				{
					Form1.WriteLine(1, "TBL_SPIN ---- no data");
				}
				else
				{
					World.SpinWheel.Clear();
					for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
					{
						SpinClass spinClass = new SpinClass();
						spinClass.ID = (int)dbtoDataTable.Rows[i]["ID"];
						spinClass.FLD_ID = (int)dbtoDataTable.Rows[i]["FLD_ID"];
						spinClass.FLD_ITEM_TYPE = (int)dbtoDataTable.Rows[i]["FLD_ITEM_TYPE"];
						spinClass.FLD_MAGIC0_MIN = (int)dbtoDataTable.Rows[i]["FLD_MAGIC0_MIN"];
						spinClass.FLD_MAGIC0_MAX = (int)dbtoDataTable.Rows[i]["FLD_MAGIC0_MAX"];
						World.SpinWheel.Add(spinClass.ID, spinClass);
					}
					Form1.WriteLine(2, "Load TBL_SPIN: " + dbtoDataTable.Rows.Count.ToString());
				}
				dbtoDataTable.Dispose();
			}
		}

		// Token: 0x0600143E RID: 5182 RVA: 0x001E10B8 File Offset: 0x001DF2B8
		public static void SetRandomOptionOrb()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT * FROM TBL_RandomOptions_Orb", new object[0]), "PublicDb");
			bool flag = dbtoDataTable != null;
			if (flag)
			{
				bool flag2 = dbtoDataTable.Rows.Count == 0;
				if (flag2)
				{
					Form1.WriteLine(1, "TBL_RandomOptions_Orb ---- no data");
				}
				else
				{
					World.List_OrbOption.Clear();
					for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
					{
						RandomOrbOptionsClass randomOrbOptionsClass = new RandomOrbOptionsClass();
						randomOrbOptionsClass.ID = (int)dbtoDataTable.Rows[i]["ID"];
						randomOrbOptionsClass.FLD_OptionName = dbtoDataTable.Rows[i]["FLD_OptionName"].ToString();
						randomOrbOptionsClass.FLD_Option = (int)dbtoDataTable.Rows[i]["FLD_Option"];
						randomOrbOptionsClass.FLD_Orb_Lv = (int)dbtoDataTable.Rows[i]["FLD_Orb_Lv"];
						randomOrbOptionsClass.FLD_Orb_LvX = (int)dbtoDataTable.Rows[i]["FLD_Orb_LvX"];
						randomOrbOptionsClass.FLD_Orb_VuKhi = (int)dbtoDataTable.Rows[i]["FLD_Orb_VuKhi"];
						randomOrbOptionsClass.FLD_Orb_Ao = (int)dbtoDataTable.Rows[i]["FLD_Orb_Ao"];
						randomOrbOptionsClass.FLD_Orb_Giap = (int)dbtoDataTable.Rows[i]["FLD_Orb_Giap"];
						randomOrbOptionsClass.FLD_Orb_Tay = (int)dbtoDataTable.Rows[i]["FLD_Orb_Tay"];
						randomOrbOptionsClass.FLD_Orb_Chan = (int)dbtoDataTable.Rows[i]["FLD_Orb_Chan"];
						randomOrbOptionsClass.FLD_Line = (int)dbtoDataTable.Rows[i]["FLD_Line"];
						randomOrbOptionsClass.FLD_PP = (int)dbtoDataTable.Rows[i]["FLD_PP"];
						World.List_OrbOption.Add(randomOrbOptionsClass.ID, randomOrbOptionsClass);
					}
					Form1.WriteLine(2, "Load TBL_RandomOptions_Orb: " + dbtoDataTable.Rows.Count.ToString());
				}
				dbtoDataTable.Dispose();
			}
		}

		// Token: 0x0600143F RID: 5183 RVA: 0x001E1330 File Offset: 0x001DF530
		public static void setBonusItemByUpgrade()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT * FROM TBL_Bonus_TTTrangBi_TheoCuongHoa", new object[0]), "PublicDb");
			bool flag = dbtoDataTable != null;
			if (flag)
			{
				bool flag2 = dbtoDataTable.Rows.Count == 0;
				if (flag2)
				{
					Form1.WriteLine(1, "TBL_Bonus_TTTrangBi_TheoCuongHoa ---- no data");
				}
				else
				{
					World.List_BonusItemUpgrade.Clear();
					for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
					{
						BonusItemByUpgradeClass bonusItemByUpgradeClass = new BonusItemByUpgradeClass();
						bonusItemByUpgradeClass.ID = (int)dbtoDataTable.Rows[i]["ID"];
						bonusItemByUpgradeClass.FLD_NAME = dbtoDataTable.Rows[i]["FLD_NAME"].ToString();
						bonusItemByUpgradeClass.FLD_UpgradeLV = (int)dbtoDataTable.Rows[i]["FLD_UpgradeLV"];
						bonusItemByUpgradeClass.FLD_RESIDE2 = (int)dbtoDataTable.Rows[i]["FLD_RESIDE2"];
						bonusItemByUpgradeClass.FLD_ATK = (int)dbtoDataTable.Rows[i]["FLD_ATK"];
						bonusItemByUpgradeClass.FLD_DEF = (int)dbtoDataTable.Rows[i]["FLD_DEF"];
						bonusItemByUpgradeClass.FLD_SkillATK = (int)dbtoDataTable.Rows[i]["FLD_SkillATK"];
						bonusItemByUpgradeClass.FLD_SkillDEF = (int)dbtoDataTable.Rows[i]["FLD_SkillDEF"];
						bonusItemByUpgradeClass.FLD_HP = (int)dbtoDataTable.Rows[i]["FLD_HP"];
						bonusItemByUpgradeClass.FLD_MP = (int)dbtoDataTable.Rows[i]["FLD_MP"];
						bonusItemByUpgradeClass.FLD_EVASION = (int)dbtoDataTable.Rows[i]["FLD_EVASION"];
						bonusItemByUpgradeClass.FLD_ACCURACY = (int)dbtoDataTable.Rows[i]["FLD_ACCURACY"];
						bonusItemByUpgradeClass.FLD_ABILITIES = (int)dbtoDataTable.Rows[i]["FLD_ABILITIES"];
						World.List_BonusItemUpgrade.Add(bonusItemByUpgradeClass.ID, bonusItemByUpgradeClass);
					}
					Form1.WriteLine(2, "Load TBL_Bonus_TTTrangBi_TheoCuongHoa: " + dbtoDataTable.Rows.Count.ToString());
				}
			}
		}

		// Token: 0x06001440 RID: 5184 RVA: 0x001E15C4 File Offset: 0x001DF7C4
		public static void SetRandomOptionItem()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT * FROM TBL_TayLuyenVatPham_ThuocTinh", new object[0]), "PublicDb");
			bool flag = dbtoDataTable != null;
			if (flag)
			{
				bool flag2 = dbtoDataTable.Rows.Count == 0;
				if (flag2)
				{
					Form1.WriteLine(1, "TBL_TayLuyenVatPham_ThuocTinh ---- no data");
				}
				else
				{
					World.List_RandomItemOption.Clear();
					for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
					{
						RandomItemOptionsClass randomItemOptionsClass = new RandomItemOptionsClass();
						randomItemOptionsClass.ID = (int)dbtoDataTable.Rows[i]["ID"];
						randomItemOptionsClass.FLD_Name = dbtoDataTable.Rows[i]["FLD_Name"].ToString();
						randomItemOptionsClass.FLD_Option = (int)dbtoDataTable.Rows[i]["FLD_Option"];
						randomItemOptionsClass.FLD_Line = (int)dbtoDataTable.Rows[i]["FLD_Line"];
						randomItemOptionsClass.FLD_PP = (int)dbtoDataTable.Rows[i]["FLD_PP"];
						randomItemOptionsClass.FLD_NguyenLieuID = (int)dbtoDataTable.Rows[i]["FLD_NguyenLieuID"];
						randomItemOptionsClass.FLD_TayLuyen_Type = (int)dbtoDataTable.Rows[i]["FLD_TayLuyen_Type"];
						World.List_RandomItemOption.Add(randomItemOptionsClass.ID, randomItemOptionsClass);
					}
					Form1.WriteLine(2, "Load TBL_TayLuyenVatPham_ThuocTinh: " + dbtoDataTable.Rows.Count.ToString());
				}
				dbtoDataTable.Dispose();
			}
		}

		// Token: 0x06001441 RID: 5185 RVA: 0x001E178C File Offset: 0x001DF98C
		public static void SetCheckInClass()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT * FROM TBL_CheckIn", new object[0]), "PublicDb");
			bool flag = dbtoDataTable != null;
			if (flag)
			{
				bool flag2 = dbtoDataTable.Rows.Count == 0;
				if (flag2)
				{
					Form1.WriteLine(1, "TBL_CheckIn ---- no data");
				}
				else
				{
					World.List_Checkin.Clear();
					for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
					{
						CheckinClass checkinClass = new CheckinClass();
						checkinClass.ID = (int)dbtoDataTable.Rows[i]["ID"];
						checkinClass.FLD_Item = dbtoDataTable.Rows[i]["FLD_Item"].ToString();
						checkinClass.FLD_Item_Name = dbtoDataTable.Rows[i]["FLD_Item_Name"].ToString();
						checkinClass.FLD_ItemVIP = dbtoDataTable.Rows[i]["FLD_ItemVIP"].ToString();
						checkinClass.FLD_ItemVIP_Name = dbtoDataTable.Rows[i]["FLD_ItemVIP_Name"].ToString();
						checkinClass.FLD_Time = (DateTime)dbtoDataTable.Rows[i]["FLD_Time"];
						checkinClass.FLD_CheckCode = dbtoDataTable.Rows[i]["FLD_CheckCode"].ToString();
						checkinClass.FLD_CheckCodeVIP = dbtoDataTable.Rows[i]["FLD_CheckCodeVIP"].ToString();
						World.List_Checkin.Add(checkinClass.ID, checkinClass);
					}
					Form1.WriteLine(2, "Load TBL_CheckIn: " + dbtoDataTable.Rows.Count.ToString());
				}
				dbtoDataTable.Dispose();
			}
		}

		// Token: 0x06001442 RID: 5186 RVA: 0x001E1978 File Offset: 0x001DFB78
		public static void SetPBhangMaSetting()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT * FROM TBL_PBHangMa_Setting", new object[0]), "PublicDb");
			bool flag = dbtoDataTable != null;
			if (flag)
			{
				bool flag2 = dbtoDataTable.Rows.Count == 0;
				if (flag2)
				{
					Form1.WriteLine(1, "TBL_PBHangMa_Setting ---- no data");
				}
				else
				{
					World.List_PBHangMaSetting.Clear();
					for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
					{
						PBHangMaSettingClass pbhangMaSettingClass = new PBHangMaSettingClass();
						pbhangMaSettingClass.ID = (int)dbtoDataTable.Rows[i]["ID"];
						pbhangMaSettingClass.FLD_ITEM = dbtoDataTable.Rows[i]["FLD_ITEM"].ToString();
						pbhangMaSettingClass.FLD_GOLD = (int)dbtoDataTable.Rows[i]["FLD_GOLD"];
						pbhangMaSettingClass.FLD_VoHoang = (int)dbtoDataTable.Rows[i]["FLD_VoHoang"];
						pbhangMaSettingClass.FLD_VoHuan = (int)dbtoDataTable.Rows[i]["FLD_VoHuan"];
						pbhangMaSettingClass.FLD_TIME = (int)dbtoDataTable.Rows[i]["FLD_TIME"];
						pbhangMaSettingClass.FLD_ROUND = (int)dbtoDataTable.Rows[i]["FLD_ROUND"];
						pbhangMaSettingClass.FLD_MonsterID = (int)dbtoDataTable.Rows[i]["FLD_MonsterID"];
						pbhangMaSettingClass.FLD_MonsterSL = (int)dbtoDataTable.Rows[i]["FLD_MonsterSL"];
						pbhangMaSettingClass.FLD_BossID = (int)dbtoDataTable.Rows[i]["FLD_BossID"];
						pbhangMaSettingClass.FLD_BossSL = (int)dbtoDataTable.Rows[i]["FLD_BossSL"];
						World.List_PBHangMaSetting.Add(pbhangMaSettingClass.FLD_ROUND, pbhangMaSettingClass);
					}
					Form1.WriteLine(2, "Load TBL_PBHangMa_Setting: " + dbtoDataTable.Rows.Count.ToString());
				}
				dbtoDataTable.Dispose();
			}
		}

		// Token: 0x06001443 RID: 5187 RVA: 0x001E1BCC File Offset: 0x001DFDCC
		public static void SetUpgradeItem()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT * FROM TBL_Upgrade_Item", new object[0]), "PublicDb");
			bool flag = dbtoDataTable != null;
			if (flag)
			{
				bool flag2 = dbtoDataTable.Rows.Count == 0;
				if (flag2)
				{
					Form1.WriteLine(1, "TBL_Upgrade_Item ---- no data");
				}
				else
				{
					World.List_UpgradeItem.Clear();
					for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
					{
						UpgradeItemClass upgradeItemClass = new UpgradeItemClass();
						upgradeItemClass.ID = (int)dbtoDataTable.Rows[i]["ID"];
						upgradeItemClass.ItemID = (int)dbtoDataTable.Rows[i]["ItemID"];
						upgradeItemClass.ItemName = dbtoDataTable.Rows[i]["ItemName"].ToString();
						upgradeItemClass.ItemLevel = (int)dbtoDataTable.Rows[i]["ItemLevel"];
						upgradeItemClass.ItemType = (int)dbtoDataTable.Rows[i]["ItemType"];
						upgradeItemClass.Upgrade_PP = (int)dbtoDataTable.Rows[i]["Upgrade_PP"];
						upgradeItemClass.NguyenLieu_ID = (int)dbtoDataTable.Rows[i]["NguyenLieu_ID"];
						upgradeItemClass.GiamCuongHoa = (int)dbtoDataTable.Rows[i]["GiamCuongHoa"];
						upgradeItemClass.YeuCauCuongHoa = (int)dbtoDataTable.Rows[i]["YeuCauCuongHoa"];
						World.List_UpgradeItem.Add(upgradeItemClass.ItemID, upgradeItemClass);
					}
					Form1.WriteLine(2, "Load TBL_Upgrade_Item: " + dbtoDataTable.Rows.Count.ToString());
				}
				dbtoDataTable.Dispose();
			}
		}

		// Token: 0x06001444 RID: 5188 RVA: 0x001E1DDC File Offset: 0x001DFFDC
		public static void SetDropOptions()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT * FROM TBL_DropOptions", new object[0]), "PublicDb");
			bool flag = dbtoDataTable != null;
			if (flag)
			{
				bool flag2 = dbtoDataTable.Rows.Count == 0;
				if (flag2)
				{
					Form1.WriteLine(1, "TBL_DropOptions ---- no data");
				}
				else
				{
					World.List_DropOptions.Clear();
					for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
					{
						DropOptionsClass dropOptionsClass = new DropOptionsClass();
						dropOptionsClass.ID = (int)dbtoDataTable.Rows[i]["ID"];
						dropOptionsClass.FLD_NAME = dbtoDataTable.Rows[i]["FLD_NAME"].ToString();
						dropOptionsClass.FLD_LEVEL1 = (int)dbtoDataTable.Rows[i]["FLD_LEVEL1"];
						dropOptionsClass.FLD_LEVEL2 = (int)dbtoDataTable.Rows[i]["FLD_LEVEL2"];
						dropOptionsClass.FLD_OPTION = (int)dbtoDataTable.Rows[i]["FLD_OPTION"];
						dropOptionsClass.FLD_TYPE = (int)dbtoDataTable.Rows[i]["FLD_TYPE"];
						dropOptionsClass.FLD_RATE = (int)dbtoDataTable.Rows[i]["FLD_RATE"];
						dropOptionsClass.FLD_Drop = (int)dbtoDataTable.Rows[i]["FLD_Drop"];
						dropOptionsClass.FLD_OpenBox = (int)dbtoDataTable.Rows[i]["FLD_OpenBox"];
						dropOptionsClass.FLD_ShopNPC = (int)dbtoDataTable.Rows[i]["FLD_ShopNPC"];
						dropOptionsClass.FLD_WebShop = (int)dbtoDataTable.Rows[i]["FLD_WebShop"];
						World.List_DropOptions.Add(dropOptionsClass.ID, dropOptionsClass);
					}
					Form1.WriteLine(2, "Load TBL_DropOptions: " + dbtoDataTable.Rows.Count.ToString());
				}
				dbtoDataTable.Dispose();
			}
		}

		// Token: 0x06001445 RID: 5189 RVA: 0x001E2030 File Offset: 0x001E0230
		public static void SetSummonBoss()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT * FROM TBL_SummonBoss", new object[0]), "PublicDb");
			bool flag = dbtoDataTable != null;
			if (flag)
			{
				bool flag2 = dbtoDataTable.Rows.Count == 0;
				if (flag2)
				{
					Form1.WriteLine(1, "TBL_SummonBoss ---- no data");
				}
				else
				{
					World.List_SummonBoss.Clear();
					for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
					{
						SummonBossClass summonBossClass = new SummonBossClass();
						summonBossClass.ID = (int)dbtoDataTable.Rows[i]["ID"];
						summonBossClass.FLD_ITEM = (int)dbtoDataTable.Rows[i]["FLD_ITEM"];
						summonBossClass.FLD_ITEMNAME = dbtoDataTable.Rows[i]["FLD_ITEMNAME"].ToString();
						summonBossClass.FLD_BossID = (int)dbtoDataTable.Rows[i]["FLD_BossID"];
						summonBossClass.FLD_BossName = dbtoDataTable.Rows[i]["FLD_BossName"].ToString();
						summonBossClass.FLD_PP = (int)dbtoDataTable.Rows[i]["FLD_PP"];
						World.List_SummonBoss.Add(summonBossClass.ID, summonBossClass);
					}
					Form1.WriteLine(2, "Load TBL_SummonBoss: " + dbtoDataTable.Rows.Count.ToString());
				}
				dbtoDataTable.Dispose();
			}
		}

		// Token: 0x06001446 RID: 5190 RVA: 0x001E21D8 File Offset: 0x001E03D8
		public static void SetItemGroup()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT * FROM TBL_GroupItem", new object[0]), "PublicDb");
			bool flag = dbtoDataTable != null;
			if (flag)
			{
				bool flag2 = dbtoDataTable.Rows.Count == 0;
				if (flag2)
				{
					Form1.WriteLine(1, "TBL_GroupItem ---- no data");
				}
				else
				{
					World.List_ItemGroup.Clear();
					for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
					{
						ItemGroupClass itemGroupClass = new ItemGroupClass();
						itemGroupClass.ID = (int)dbtoDataTable.Rows[i]["ID"];
						itemGroupClass.FLD_PID = (int)dbtoDataTable.Rows[i]["FLD_PID"];
						itemGroupClass.FLD_NAME = dbtoDataTable.Rows[i]["FLD_NAME"].ToString();
						itemGroupClass.FLD_MAGIC = (int)dbtoDataTable.Rows[i]["FLD_MAGIC"];
						itemGroupClass.FLD_GroupName = dbtoDataTable.Rows[i]["FLD_GroupName"].ToString();
						itemGroupClass.FLD_PP = (int)dbtoDataTable.Rows[i]["FLD_PP"];
						World.List_ItemGroup.Add(itemGroupClass.ID, itemGroupClass);
					}
					Form1.WriteLine(2, "Load TBL_GroupItem: " + dbtoDataTable.Rows.Count.ToString());
				}
				dbtoDataTable.Dispose();
			}
		}

		// Token: 0x06001447 RID: 5191 RVA: 0x001E2380 File Offset: 0x001E0580
		public static void SetVipMember()
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT * FROM TBL_VipmemberBonus", new object[0]), "PublicDb");
			bool flag = dbtoDataTable != null;
			if (flag)
			{
				bool flag2 = dbtoDataTable.Rows.Count == 0;
				if (flag2)
				{
					Form1.WriteLine(1, "TBL_VipmemberBonus ---- no data");
				}
				else
				{
					World.List_VipMember.Clear();
					for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
					{
						VipMemberClass vipMemberClass = new VipMemberClass();
						vipMemberClass.ID = (int)dbtoDataTable.Rows[i]["ID"];
						vipMemberClass.VIP_LEVEL = (int)dbtoDataTable.Rows[i]["VIP_LEVEL"];
						vipMemberClass.VIP_NEED_POINT = (int)dbtoDataTable.Rows[i]["VIP_NEED_POINT"];
						vipMemberClass.VIP_ATK = (int)dbtoDataTable.Rows[i]["VIP_ATK"];
						vipMemberClass.VIP_DEF = (int)dbtoDataTable.Rows[i]["VIP_DEF"];
						vipMemberClass.VIP_HP = (int)dbtoDataTable.Rows[i]["VIP_HP"];
						vipMemberClass.VIP_MP = (int)dbtoDataTable.Rows[i]["VIP_MP"];
						vipMemberClass.VIP_ACCURACY = (int)dbtoDataTable.Rows[i]["VIP_ACCURACY"];
						vipMemberClass.VIP_EVASION = (int)dbtoDataTable.Rows[i]["VIP_EVASION"];
						vipMemberClass.VIP_SKILLATK = (int)dbtoDataTable.Rows[i]["VIP_SKILLATK"];
						vipMemberClass.VIP_SKILLDEF = (int)dbtoDataTable.Rows[i]["VIP_SKILLDEF"];
						vipMemberClass.VIP_ABILITIES = (int)dbtoDataTable.Rows[i]["VIP_ABILITIES"];
						vipMemberClass.VIP_GOLD = (int)dbtoDataTable.Rows[i]["VIP_GOLD"];
						vipMemberClass.VIP_EXP = (int)dbtoDataTable.Rows[i]["VIP_EXP"];
						vipMemberClass.VIP_DROP = (int)dbtoDataTable.Rows[i]["VIP_DROP"];
						vipMemberClass.VIP_LUCKY = (int)dbtoDataTable.Rows[i]["VIP_LUCKY"];
						vipMemberClass.VIP_SELLSHOP = (int)dbtoDataTable.Rows[i]["VIP_SELLSHOP"];
						vipMemberClass.VIP_DAILY_GIFT = dbtoDataTable.Rows[i]["VIP_DAILY_GIFT"].ToString();
						vipMemberClass.VIP_DiemHoangKim = (int)dbtoDataTable.Rows[i]["VIP_DiemHoangKim"];
						vipMemberClass.ThemVoHuan_Moi10Phut = (int)dbtoDataTable.Rows[i]["ThemVoHuan_Moi10Phut"];
						vipMemberClass.QuaTang_KhiUpVip = dbtoDataTable.Rows[i]["QuaTang_KhiUpVip"].ToString();
						World.List_VipMember.Add(vipMemberClass.ID, vipMemberClass);
					}
					Form1.WriteLine(2, "Load TBL_VipmemberBonus: " + dbtoDataTable.Rows.Count.ToString());
				}
				dbtoDataTable.Dispose();
			}
		}

		// Token: 0x06001448 RID: 5192 RVA: 0x001E2734 File Offset: 0x001E0934
		public static bool CheckItemCanUp(int witemid)
		{
			ItmeClass itmeClass;
			bool flag = World.Itme.TryGetValue(witemid, out itmeClass);
			if (flag)
			{
				bool flag2 = itmeClass.FLD_LEVEL == 130;
				if (flag2)
				{
					bool flag3 = itmeClass.FLD_RESIDE2 == 1;
					if (flag3)
					{
						bool flag4 = witemid == 110301014 || witemid == 210301014 || witemid == 310301014 || witemid == 410301014 || witemid == 510301014 || witemid == 710301014 || witemid == 810301014 || witemid == 910301014 || witemid == 120301014 || witemid == 220301014 || witemid == 320301014 || witemid == 420301014 || witemid == 520301014 || witemid == 720301014 || witemid == 820301014 || witemid == 920301014;
						if (flag4)
						{
							return true;
						}
						bool flag5 = witemid == 110302014 || witemid == 210302014 || witemid == 310302014 || witemid == 410302014 || witemid == 510302014 || witemid == 710302014 || witemid == 810302014 || witemid == 910302014 || witemid == 120302014 || witemid == 220302014 || witemid == 320302014 || witemid == 420302014 || witemid == 520302014 || witemid == 720302014 || witemid == 820302014 || witemid == 920302014;
						if (flag5)
						{
							return true;
						}
						bool flag6 = witemid == 110304014 || witemid == 120304014 || witemid == 210304014 || witemid == 220304014 || witemid == 310304014 || witemid == 410304014 || witemid == 420304014 || witemid == 520304014;
						if (flag6)
						{
							return true;
						}
						bool flag7 = World.ChoPhep_NangCapDoChan_VoHuan == 1;
						if (flag7)
						{
							bool flag8 = witemid == 100303031 || witemid == 200303031 || witemid == 300303031 || witemid == 400303031 || witemid == 500303031 || witemid == 700303031 || witemid == 800303031 || witemid == 900303031;
							if (flag8)
							{
								return true;
							}
							bool flag9 = witemid == 100303071 || witemid == 200303071 || witemid == 300303071 || witemid == 400303071 || witemid == 500303071;
							if (flag9)
							{
								return true;
							}
						}
					}
					else
					{
						bool flag10 = itmeClass.FLD_RESIDE2 == 2;
						if (flag10)
						{
							bool flag11 = witemid == 500115 || witemid == 501015 || witemid == 502115 || witemid == 502015;
							if (flag11)
							{
								return true;
							}
							bool flag12 = World.ChoPhep_NangCapDoChan_VoHuan == 1;
							if (flag12)
							{
								bool flag13 = witemid == 100503031 || witemid == 200503031 || witemid == 300503031 || witemid == 400503031 || witemid == 500503031 || witemid == 700503031 || witemid == 800503031 || witemid == 900503031;
								if (flag13)
								{
									return true;
								}
								bool flag14 = witemid == 100503071 || witemid == 200503071 || witemid == 300503071 || witemid == 400503071 || witemid == 500503071;
								if (flag14)
								{
									return true;
								}
							}
						}
						else
						{
							bool flag15 = itmeClass.FLD_RESIDE2 == 4;
							if (flag15)
							{
								bool flag16 = witemid == 100201250 || witemid == 200201250 || witemid == 300201250 || witemid == 400201250 || witemid == 500201250 || witemid == 700201250 || witemid == 800201250 || witemid == 900201250 || witemid == 100202260 || witemid == 200202260 || witemid == 300202260 || witemid == 400202260 || witemid == 500202260 || witemid == 700202260 || witemid == 800202260 || witemid == 900202260 || witemid == 100204009 || witemid == 200204009 || witemid == 300204009 || witemid == 400204009 || witemid == 500204009;
								if (flag16)
								{
									return true;
								}
								bool flag17 = World.ChoPhep_NangCapDoChan_VoHuan == 1;
								if (flag17)
								{
									bool flag18 = witemid == 100200320 || witemid == 200200320 || witemid == 300200320 || witemid == 400200320 || witemid == 500200320 || witemid == 700200320 || witemid == 800200320 || witemid == 900200320;
									if (flag18)
									{
										return true;
									}
									bool flag19 = witemid == 100200360 || witemid == 200200360 || witemid == 300200360 || witemid == 400200360 || witemid == 500200360;
									if (flag19)
									{
										return true;
									}
								}
							}
							else
							{
								bool flag20 = itmeClass.FLD_RESIDE2 == 5;
								if (flag20)
								{
									bool flag21 = witemid == 800116 || witemid == 801016 || witemid == 802116 || witemid == 802016;
									if (flag21)
									{
										return true;
									}
									bool flag22 = World.ChoPhep_NangCapDoChan_VoHuan == 1;
									if (flag22)
									{
										bool flag23 = witemid == 100803031 || witemid == 200803031 || witemid == 300803031 || witemid == 400803031 || witemid == 500803031 || witemid == 700803031 || witemid == 800803031 || witemid == 900803031;
										if (flag23)
										{
											return true;
										}
										bool flag24 = witemid == 100803071 || witemid == 200803071 || witemid == 300803071 || witemid == 400803071 || witemid == 500803071;
										if (flag24)
										{
											return true;
										}
									}
								}
								else
								{
									bool flag25 = itmeClass.FLD_RESIDE2 == 6 && World.ChoPhep_NangCapDoChan_VoHuan == 1;
									if (flag25)
									{
										bool flag26 = witemid == 100403032 || witemid == 200403032 || witemid == 300403032 || witemid == 400403032 || witemid == 500403032 || witemid == 700403032 || witemid == 800403032 || witemid == 900403032;
										if (flag26)
										{
											return true;
										}
										bool flag27 = witemid == 100403072 || witemid == 200403072 || witemid == 300403072 || witemid == 400403072 || witemid == 500403072;
										if (flag27)
										{
											return true;
										}
									}
								}
							}
						}
					}
				}
				else
				{
					bool flag28 = itmeClass.FLD_LEVEL == 140;
					if (flag28)
					{
						bool flag29 = itmeClass.FLD_RESIDE2 == 1;
						if (flag29)
						{
							bool flag30 = witemid == 110301019 || witemid == 210301019 || witemid == 310301019 || witemid == 410301019 || witemid == 510301019 || witemid == 710301019 || witemid == 810301019 || witemid == 910301019 || witemid == 120301019 || witemid == 220301019 || witemid == 320301019 || witemid == 420301019 || witemid == 520301019 || witemid == 720301019 || witemid == 820301019 || witemid == 920301019;
							if (flag30)
							{
								return true;
							}
							bool flag31 = witemid == 110302019 || witemid == 210302019 || witemid == 310302019 || witemid == 410302019 || witemid == 510302019 || witemid == 710302019 || witemid == 810302019 || witemid == 910302019 || witemid == 120302019 || witemid == 220302019 || witemid == 320302019 || witemid == 420302019 || witemid == 520302019 || witemid == 720302019 || witemid == 820302019 || witemid == 920302019;
							if (flag31)
							{
								return true;
							}
							bool flag32 = witemid == 110304019 || witemid == 120304019 || witemid == 210304019 || witemid == 220304019 || witemid == 310304019 || witemid == 410304019 || witemid == 420304019 || witemid == 520304019;
							if (flag32)
							{
								return true;
							}
							bool flag33 = World.ChoPhep_NangCapDoChan_VoHuan == 1;
							if (flag33)
							{
								bool flag34 = witemid == 100303033 || witemid == 200303033 || witemid == 300303033 || witemid == 400303033 || witemid == 500303033 || witemid == 700303033 || witemid == 800303033 || witemid == 900303033;
								if (flag34)
								{
									return true;
								}
								bool flag35 = witemid == 100303073 || witemid == 200303073 || witemid == 300303073 || witemid == 400303073 || witemid == 500303073;
								if (flag35)
								{
									return true;
								}
							}
						}
						else
						{
							bool flag36 = itmeClass.FLD_RESIDE2 == 2;
							if (flag36)
							{
								bool flag37 = witemid == 500117 || witemid == 501017 || witemid == 502117 || witemid == 502017;
								if (flag37)
								{
									return true;
								}
								bool flag38 = World.ChoPhep_NangCapDoChan_VoHuan == 1;
								if (flag38)
								{
									bool flag39 = witemid == 100503033 || witemid == 200503033 || witemid == 300503033 || witemid == 400503033 || witemid == 500503033 || witemid == 700503033 || witemid == 800503033 || witemid == 900503033;
									if (flag39)
									{
										return true;
									}
									bool flag40 = witemid == 100503073 || witemid == 200503073 || witemid == 300503073 || witemid == 400503073 || witemid == 500503073;
									if (flag40)
									{
										return true;
									}
								}
							}
							else
							{
								bool flag41 = itmeClass.FLD_RESIDE2 == 4;
								if (flag41)
								{
									bool flag42 = witemid == 100201253 || witemid == 200201253 || witemid == 300201253 || witemid == 400201253 || witemid == 500201253 || witemid == 700201253 || witemid == 800201253 || witemid == 900201253 || witemid == 100202263 || witemid == 200202263 || witemid == 300202263 || witemid == 400202263 || witemid == 500202263 || witemid == 700202263 || witemid == 800202263 || witemid == 900202263 || witemid == 100204026 || witemid == 200204026 || witemid == 300204026 || witemid == 400204026 || witemid == 500204026;
									if (flag42)
									{
										return true;
									}
									bool flag43 = World.ChoPhep_NangCapDoChan_VoHuan == 1;
									if (flag43)
									{
										bool flag44 = witemid == 100200322 || witemid == 200200322 || witemid == 300200322 || witemid == 400200322 || witemid == 500200322 || witemid == 700200322 || witemid == 800200322 || witemid == 900200322;
										if (flag44)
										{
											return true;
										}
										bool flag45 = witemid == 100200362 || witemid == 200200362 || witemid == 300200362 || witemid == 400200362 || witemid == 500200362;
										if (flag45)
										{
											return true;
										}
									}
								}
								else
								{
									bool flag46 = itmeClass.FLD_RESIDE2 == 5;
									if (flag46)
									{
										bool flag47 = witemid == 800118 || witemid == 801018 || witemid == 802118 || witemid == 802018;
										if (flag47)
										{
											return true;
										}
										bool flag48 = World.ChoPhep_NangCapDoChan_VoHuan == 1;
										if (flag48)
										{
											bool flag49 = witemid == 100803033 || witemid == 200803033 || witemid == 300803033 || witemid == 400803033 || witemid == 500803033 || witemid == 700803033 || witemid == 800803033 || witemid == 900803033;
											if (flag49)
											{
												return true;
											}
											bool flag50 = witemid == 100803073 || witemid == 200803073 || witemid == 300803073 || witemid == 400803073 || witemid == 500803073;
											if (flag50)
											{
												return true;
											}
										}
									}
									else
									{
										bool flag51 = itmeClass.FLD_RESIDE2 == 6 && World.ChoPhep_NangCapDoChan_VoHuan == 1;
										if (flag51)
										{
											bool flag52 = witemid == 100403034 || witemid == 200403034 || witemid == 300403034 || witemid == 400403034 || witemid == 500403034 || witemid == 700403034 || witemid == 800403034 || witemid == 900403034;
											if (flag52)
											{
												return true;
											}
											bool flag53 = witemid == 100403074 || witemid == 200403074 || witemid == 300403074 || witemid == 400403074 || witemid == 500403074;
											if (flag53)
											{
												return true;
											}
										}
									}
								}
							}
						}
					}
					else
					{
						bool flag54 = itmeClass.FLD_LEVEL == 150;
						if (flag54)
						{
							bool flag55 = itmeClass.FLD_RESIDE2 == 1;
							if (flag55)
							{
								bool flag56 = witemid == 110301022 || witemid == 210301022 || witemid == 310301022 || witemid == 410301022 || witemid == 510301022 || witemid == 710301022 || witemid == 810301022 || witemid == 910301022 || witemid == 120301022 || witemid == 220301022 || witemid == 320301022 || witemid == 420301022 || witemid == 520301022 || witemid == 720301022 || witemid == 820301022 || witemid == 920301022;
								if (flag56)
								{
									return true;
								}
								bool flag57 = witemid == 110302022 || witemid == 210302022 || witemid == 310302022 || witemid == 410302022 || witemid == 510302022 || witemid == 710302022 || witemid == 810302022 || witemid == 910302022 || witemid == 120302022 || witemid == 220302022 || witemid == 320302022 || witemid == 420302022 || witemid == 520302022 || witemid == 720302022 || witemid == 820302022 || witemid == 920302022;
								if (flag57)
								{
									return true;
								}
								bool flag58 = witemid == 110304022 || witemid == 120304022 || witemid == 210304022 || witemid == 220304022 || witemid == 310304022 || witemid == 410304022 || witemid == 420304022 || (double)witemid == 520304022.0;
								if (flag58)
								{
									return true;
								}
								bool flag59 = World.ChoPhep_NangCapDoChan_VoHuan == 1;
								if (flag59)
								{
									bool flag60 = witemid == 100303035 || witemid == 200303035 || witemid == 300303035 || witemid == 400303035 || witemid == 500303035 || witemid == 700303035 || witemid == 800303035 || witemid == 900303035;
									if (flag60)
									{
										return true;
									}
									bool flag61 = witemid == 100303075 || witemid == 200303075 || witemid == 300303075 || witemid == 400303075 || witemid == 500303075;
									if (flag61)
									{
										return true;
									}
								}
							}
							else
							{
								bool flag62 = itmeClass.FLD_RESIDE2 == 2;
								if (flag62)
								{
									bool flag63 = witemid == 500119 || witemid == 501019 || witemid == 502119 || witemid == 502019;
									if (flag63)
									{
										return true;
									}
									bool flag64 = World.ChoPhep_NangCapDoChan_VoHuan == 1;
									if (flag64)
									{
										bool flag65 = witemid == 100503035 || witemid == 200503035 || witemid == 300503035 || witemid == 400503035 || witemid == 500503035 || witemid == 700503035 || witemid == 800503035 || witemid == 900503035;
										if (flag65)
										{
											return true;
										}
										bool flag66 = witemid == 100503075 || witemid == 200503075 || witemid == 300503075 || witemid == 400503075 || witemid == 500503075;
										if (flag66)
										{
											return true;
										}
									}
								}
								else
								{
									bool flag67 = itmeClass.FLD_RESIDE2 == 4;
									if (flag67)
									{
										bool flag68 = witemid == 100201261 || witemid == 200201261 || witemid == 300201261 || witemid == 400201261 || witemid == 500201261 || witemid == 700201261 || witemid == 800201261 || witemid == 900201261 || witemid == 100202271 || witemid == 200202271 || witemid == 300202271 || witemid == 400202271 || witemid == 500202271 || witemid == 700202271 || witemid == 800202271 || witemid == 900202271 || witemid == 100204033 || witemid == 200204033 || witemid == 300204033 || witemid == 400204033 || witemid == 500204033;
										if (flag68)
										{
											return true;
										}
										bool flag69 = World.ChoPhep_NangCapDoChan_VoHuan == 1;
										if (flag69)
										{
											bool flag70 = witemid == 100200325 || witemid == 200200325 || witemid == 300200325 || witemid == 400200325 || witemid == 500200325 || witemid == 700200325 || witemid == 800200325 || witemid == 900200325;
											if (flag70)
											{
												return true;
											}
											bool flag71 = witemid == 100200365 || witemid == 200200365 || witemid == 300200365 || witemid == 400200365 || witemid == 500200365;
											if (flag71)
											{
												return true;
											}
										}
									}
									else
									{
										bool flag72 = itmeClass.FLD_RESIDE2 == 5;
										if (flag72)
										{
											bool flag73 = witemid == 800120 || witemid == 801020 || witemid == 802120 || witemid == 802020;
											if (flag73)
											{
												return true;
											}
											bool flag74 = World.ChoPhep_NangCapDoChan_VoHuan == 1;
											if (flag74)
											{
												bool flag75 = witemid == 100803035 || witemid == 200803035 || witemid == 300803035 || witemid == 400803035 || witemid == 500803035 || witemid == 700803035 || witemid == 800803035 || witemid == 900803035;
												if (flag75)
												{
													return true;
												}
												bool flag76 = witemid == 100803075 || witemid == 200803075 || witemid == 300803075 || witemid == 400803075 || witemid == 500803075;
												if (flag76)
												{
													return true;
												}
											}
										}
										else
										{
											bool flag77 = itmeClass.FLD_RESIDE2 == 6 && World.ChoPhep_NangCapDoChan_VoHuan == 1;
											if (flag77)
											{
												bool flag78 = witemid == 100403036 || witemid == 200403036 || witemid == 300403036 || witemid == 400403036 || witemid == 500403036 || witemid == 700403036 || witemid == 800403036 || witemid == 900403036;
												if (flag78)
												{
													return true;
												}
												bool flag79 = witemid == 100403076 || witemid == 200403076 || witemid == 300403076 || witemid == 400403076 || witemid == 500403076;
												if (flag79)
												{
													return true;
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
			return false;
		}

		// Token: 0x06001449 RID: 5193 RVA: 0x001E3A38 File Offset: 0x001E1C38
		public static bool GetRateItemCanUp(int witemid)
		{
			int num = new Random(World.GetRandomSeed()).Next(0, 100);
			int num2 = 100;
			ItmeClass itmeClass;
			bool flag = World.Itme.TryGetValue(witemid, out itmeClass);
			if (flag)
			{
				bool flag2 = World.TyLe_NangCapDoChan != "";
				if (flag2)
				{
					string[] array = World.TyLe_NangCapDoChan.Split(new char[] { ';' });
					for (int i = 0; i < array.Length; i++)
					{
						string[] array2 = array[i].Split(new char[] { ',' });
						bool flag3 = itmeClass.FLD_LEVEL == int.Parse(array2[0]);
						if (flag3)
						{
							num2 = int.Parse(array2[1]);
						}
					}
				}
				else
				{
					bool flag4 = itmeClass.FLD_LEVEL == 130;
					if (flag4)
					{
						num2 = 70;
					}
					else
					{
						bool flag5 = itmeClass.FLD_LEVEL == 140;
						if (flag5)
						{
							num2 = 80;
						}
						else
						{
							bool flag6 = itmeClass.FLD_LEVEL == 150;
							if (flag6)
							{
								num2 = 90;
							}
						}
					}
				}
			}
			return num >= num2;
		}

		// Token: 0x0600144A RID: 5194 RVA: 0x001E3B50 File Offset: 0x001E1D50
		public static int Check_Upgrade_Item(int itemid, int job = 0)
		{
			UpgradeItemClass upgradeItemClass = World.List_UpgradeItem[itemid];
			foreach (UpgradeItemClass upgradeItemClass2 in World.List_UpgradeItem.Values)
			{
				ItmeClass itmeClass=new ItmeClass();
				bool flag = upgradeItemClass.ItemType == upgradeItemClass2.ItemType && upgradeItemClass2.ItemLevel == upgradeItemClass.ItemLevel + 1 && World.Itme.TryGetValue(upgradeItemClass2.ItemID, out itmeClass);
				if (flag)
				{
					int num = upgradeItemClass2.ItemID;
					bool flag2 = itmeClass.FLD_RESIDE2 != 6 && itmeClass.FLD_RESIDE2 != 5;
					bool flag4;
					if (flag2)
					{
						bool flag3 = itmeClass.FLD_RESIDE2 != 2;
						if (flag3)
						{
							flag4 = false;
							goto IL_AF;
						}
					}
					flag4 = job != 0;
					IL_AF:
					bool flag5 = flag4;
					if (flag5)
					{
						string text = num.ToString().Substring(1);
						Form1.WriteLine(3, "String Pid Substring " + text);
						string text2 = job.ToString();
						Form1.WriteLine(3, "String Job " + text2);
						bool flag6 = text2 == "6";
						if (flag6)
						{
							text2 = "7";
						}
						else
						{
							bool flag7 = text2 == "7";
							if (flag7)
							{
								text2 = "8";
							}
							else
							{
								bool flag8 = text2 == "10";
								if (flag8)
								{
									text2 = "9";
								}
								else
								{
									bool flag9 = text2 == "6";
									if (flag9)
									{
										text2 = "7";
									}
									else
									{
										bool flag10 = text2 == "8";
										if (flag10)
										{
											text2 = "1";
										}
										else
										{
											bool flag11 = text2 == "9";
											if (flag11)
											{
												text2 = "2";
											}
											else
											{
												bool flag12 = text2 == "11";
												if (flag12)
												{
													text2 = "4";
												}
												else
												{
													bool flag13 = text2 == "12";
													if (flag13)
													{
														text2 = "3";
													}
													else
													{
														bool flag14 = text2 == "13";
														if (flag14)
														{
															text2 = "5";
														}
													}
												}
											}
										}
									}
								}
							}
						}
						Form1.WriteLine(3, "String Job 2 " + text2);
						string text3 = text2 + text;
						Form1.WriteLine(3, "New String Pid " + text3);
						num = int.Parse(text3);
						bool flag15 = job == 8 || job == 9 || job == 11 || job == 12 || job == 13;
						if (flag15)
						{
							num += 40;
						}
						Form1.WriteLine(3, "New String Pid 2 " + num.ToString());
					}
					return num;
				}
			}
			return 0;
		}

		// Token: 0x0600144B RID: 5195 RVA: 0x001E3E2C File Offset: 0x001E202C
		public static void HoiSinhMonster_HangMa(int round, int boss = 0)
		{
			Form1.WriteLine(2, string.Concat(new object[]
			{
				"Round : ",
				round,
				"| boss : ",
				boss,
				"|Map : ",
				World.EventHangMa_MapID
			}));
			new List<NpcClass>();
			foreach (NpcClass npcClass in MapClass.GetnpcTemplate(World.EventHangMa_MapID).Values)
			{
				bool flag = npcClass.FLD_ROUND != 0 && npcClass.FLD_ROUND == round && npcClass.FLD_BOSS == boss;
				if (flag)
				{
					bool flag2 = World.NPC_Action_New != 0;
					if (flag2)
					{
						npcClass.enableNpcMove = true;
					}
					else
					{
						npcClass.AutomaticMove.Enabled = true;
					}
					bool npcdeath = npcClass.NPCDeath;
					if (npcdeath)
					{
						npcClass.DoiMoi_NPC_HoiSinhSoLieu();
					}
				}
			}
			foreach (Players players in World.List_Player_PBHM.Values)
			{
				players.GetReviewScopeNpc();
			}
		}

		// Token: 0x0600144C RID: 5196 RVA: 0x001E3F80 File Offset: 0x001E2180
		public static void Add_NPC_PBHangMa(int round, int boss = 0)
		{
			PBHangMaSettingClass pbhangMaSettingClass = World.List_PBHangMaSetting[round];
			string[] array = World.EventHangMa_ToaDo_XY.Split(new char[] { ',' });
			for (int i = 0; i < ((boss == 0) ? World.List_PBHangMaSetting[round].FLD_MonsterSL : World.List_PBHangMaSetting[round].FLD_BossSL); i++)
			{
				World.AddNpc((boss == 0) ? World.List_PBHangMaSetting[round].FLD_MonsterID : World.List_PBHangMaSetting[round].FLD_BossID, float.Parse(array[0]), float.Parse(array[1]), World.EventHangMa_MapID, "", 0f, 0f, 0);
			}
		}

		// Token: 0x0600144D RID: 5197 RVA: 0x001E403C File Offset: 0x001E223C
		public static bool CheckKillAll_Monster_HangMa()
		{
			foreach (NpcClass npcClass in MapClass.GetnpcTemplate(World.EventHangMa_MapID).Values)
			{
				bool flag = !npcClass.NPCDeath;
				if (flag)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600144E RID: 5198 RVA: 0x001E40B0 File Offset: 0x001E22B0
		public static void KillMonster_HangMa()
		{
			foreach (NpcClass npcClass in MapClass.GetnpcTemplate(World.EventHangMa_MapID).Values)
			{
				npcClass.NPCDeath = true;
				npcClass.Play_null();
				npcClass.QuangBa_NPCDeathSoLieu();
			}
		}

		// Token: 0x0600144F RID: 5199 RVA: 0x001E4120 File Offset: 0x001E2320
		public static void KiemTraQuaiPhoBan(int round)
		{
			foreach (NpcClass npcClass in MapClass.GetnpcTemplate(World.EventHangMa_MapID).Values)
			{
				bool flag = npcClass.FLD_ROUND == round;
				if (flag)
				{
					Form1.WriteLine(2, string.Concat(new object[]
					{
						"Monster ID : ",
						npcClass.FLD_PID,
						" | Index : ",
						npcClass.FLD_INDEX,
						" | Death : ",
						npcClass.NPCDeath.ToString(),
						" | Boss : ",
						npcClass.FLD_BOSS
					}));
				}
			}
		}

		// Token: 0x06001450 RID: 5200 RVA: 0x001E41FC File Offset: 0x001E23FC
		public static int GetOptionItemDrop(int reside2, int level)
		{
			int num = 0;
			int num2 = new Random(World.GetRandomSeed()).Next(0, 10001);
			List<DropOptionsClass> list = new List<DropOptionsClass>();
			bool flag = reside2 == 4;
			int num3;
			if (flag)
			{
				num3 = 1;
			}
			else
			{
				num3 = 2;
			}
			foreach (DropOptionsClass dropOptionsClass in World.List_DropOptions.Values)
			{
				bool flag2 = dropOptionsClass.FLD_Drop == 1 && num2 < dropOptionsClass.FLD_RATE && dropOptionsClass.FLD_LEVEL1 <= level && dropOptionsClass.FLD_LEVEL2 >= level && num3 == dropOptionsClass.FLD_TYPE;
				if (flag2)
				{
					list.Add(dropOptionsClass);
				}
			}
			bool flag3 = list.Count > 0;
			int num5;
			if (flag3)
			{
				int num4 = new Random(World.GetRandomSeed()).Next(0, list.Count);
				num = list[num4].FLD_OPTION;
				num5 = num;
			}
			else
			{
				num5 = num;
			}
			return num5;
		}

		// Token: 0x06001451 RID: 5201 RVA: 0x001E4314 File Offset: 0x001E2514
		public static bool Check_DayOfWeek(string value)
		{
			bool flag = value != "";
			if (flag)
			{
				string[] array = value.Split(new char[] { ',' });
				for (int i = 0; i < array.Length; i++)
				{
					bool flag2 = World.Show_Packet_Number != 0;
					if (flag2)
					{
						Form1.WriteLine(2, string.Concat(new string[]
						{
							"Check Day Of Week [",
							array[i],
							"/",
							DateTime.Now.DayOfWeek.ToString(),
							"]"
						}));
					}
					bool flag3 = array[i] != "" && array[i] == DateTime.Now.DayOfWeek.ToString();
					if (flag3)
					{
						bool flag4 = World.Show_Packet_Number != 0;
						if (flag4)
						{
							Form1.WriteLine(2, "Check Day Of Week = true");
						}
						return true;
					}
				}
				bool flag5 = World.Show_Packet_Number != 0;
				if (flag5)
				{
					Form1.WriteLine(1, "Check Day Of Week = false");
				}
			}
			return false;
		}

		// Token: 0x06001452 RID: 5202 RVA: 0x001E4444 File Offset: 0x001E2644
		public static string StoreOnline_Convert_BinaryToString(X_Vat_Pham_Loai[] storeonline)
		{
			int num = 0;
			string text = "";
			try
			{
				for (int i = 0; i < 100; i++)
				{
					num = i;
					bool flag = storeonline[i] != null;
					if (flag)
					{
						bool flag2 = storeonline[i].GetVatPham_ID != 0L;
						if (flag2)
						{
							text = text + storeonline[i].GetVatPham_ID.ToString() + ",";
							text = text + storeonline[i].GetVatPhamSoLuong.ToString() + ",";
							text = text + storeonline[i].FLD_MAGIC0.ToString() + ",";
							text = text + storeonline[i].FLD_MAGIC1.ToString() + ",";
							text = text + storeonline[i].FLD_MAGIC2.ToString() + ",";
							text = text + storeonline[i].FLD_MAGIC3.ToString() + ",";
							text = text + storeonline[i].FLD_MAGIC4.ToString() + "|";
						}
						else
						{
							text += "0|";
						}
					}
					else
					{
						text += "0|";
					}
				}
			}
			catch
			{
				Form1.WriteLine(1, " Store Online Error Index : " + num.ToString());
			}
			return text;
		}

		// Token: 0x06001453 RID: 5203 RVA: 0x001E45CC File Offset: 0x001E27CC
		public static void CapNhatDuLieu_WorldBossTop_VaoDatabase()
		{
			foreach (WorldBossTopClass worldBossTopClass in World.List_WorldBossTop.Values)
			{
				try
				{
					string userName = worldBossTopClass.UserName;
					DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT TenNhanVat from [WorldBossTop] where TenNhanVat ='{0}'", userName));
					bool flag = dbtoDataTable != null && dbtoDataTable.Rows.Count > 0;
					if (flag)
					{
						DBA.ExeSqlCommand(string.Format("UPDATE WorldBossTop SET TongSatThuong='{1}',TongLuotTanCong={2} WHERE TenNhanVat='{0}'", userName, worldBossTopClass.TongSatThuong, worldBossTopClass.TongLuotTanCong));
					}
					else
					{
						DBA.ExeSqlCommand(string.Format("INSERT INTO WorldBossTop (TenTaiKhoan,TenNhanVat,DangCap,NgheNghiep,TheLuc,BangPhai,TongSatThuong,TongLuotTanCong)values('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}')", new object[] { worldBossTopClass.UserID, userName, worldBossTopClass.Level, worldBossTopClass.NgheNghiep, worldBossTopClass.TheLuc, worldBossTopClass.BangPhai, worldBossTopClass.TongSatThuong, worldBossTopClass.TongLuotTanCong }));
					}
					dbtoDataTable.Dispose();
					Players players = World.KiemTra_Ten_NguoiChoi(userName);
					bool flag2 = players != null;
					if (flag2)
					{
						int player_Zx = players.Player_Zx;
					}
				}
				catch (Exception ex)
				{
					Form1.WriteLine(1, "WorlsBoss CapNhatDuLieu_WorldBossTop_VaoDatabase() error：" + ((ex != null) ? ex.ToString() : null));
					Form1.WriteLine(100, "WorlsBoss CapNhatDuLieu_WorldBossTop_VaoDatabase()   error：" + ((ex != null) ? ex.ToString() : null));
				}
			}
		}

		// Token: 0x06001454 RID: 5204 RVA: 0x001E478C File Offset: 0x001E298C
		public static void WorldBoss_TraoThuong()
		{
			foreach (WorldBossTopClass worldBossTopClass in World.List_WorldBossTop.Values)
			{
				Form1.WriteLine(2, "WorldBoss_TraoThuong Name : " + worldBossTopClass.UserName);
				bool flag = worldBossTopClass.TongSatThuong > 0;
				if (flag)
				{
					int num = worldBossTopClass.TongSatThuong / World.WorldBoss_TyLe_SatThuongTren1Diem;
					worldBossTopClass.play.WorldBoss_Point += num;
					worldBossTopClass.play.HeThongNhacNho("Bạn nhận được [" + num.ToString() + "] điểm hoạt động Boss Thế Giới", 7, "");
					worldBossTopClass.play.HeThongNhacNho("WorldBoss Point hiện tại [" + worldBossTopClass.play.WorldBoss_Point.ToString() + "] điểm!!!", 7, "");
				}
			}
		}

		// Token: 0x06001455 RID: 5205 RVA: 0x001E4890 File Offset: 0x001E2A90
		public static void HonChien_NMH_TraoThuong()
		{
			bool flag = World.HonChien_PhatQua_TrucTiep == 1;
			if (flag)
			{
				IOrderedEnumerable<HonChienTopClass> orderedEnumerable = from p in World.List_PlayerHonChien.Values
					orderby p.Total_DiemSo descending, p.HonChien_Player_PkPoint descending, p.HonChien_Player_SafePoint descending
					select p;
				int num = 1;
				using (IEnumerator<HonChienTopClass> enumerator = orderedEnumerable.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						HonChienTopClass honChienTopClass = enumerator.Current;
						RewardEventSettingClass rewardEventSettingClass = World.List_HonChienReward[num];
						bool flag2 = rewardEventSettingClass.FLD_GOLD != 0;
						if (flag2)
						{
							honChienTopClass.HonChienPlayer.KiemSoatGold_SoLuong((long)rewardEventSettingClass.FLD_GOLD, 1);
							honChienTopClass.HonChienPlayer.HeThongNhacNho("Chúc mừng bạn nhận được [" + rewardEventSettingClass.FLD_GOLD.ToString() + "] gold", 7, "Hỗn Chiến Phần Thưởng");
						}
						bool flag3 = rewardEventSettingClass.FLD_CASH != 0;
						if (flag3)
						{
							honChienTopClass.HonChienPlayer.KiemSoatCash_SoLuong(rewardEventSettingClass.FLD_CASH, 1);
							honChienTopClass.HonChienPlayer.HeThongNhacNho("Chúc mừng bạn nhận được [" + rewardEventSettingClass.FLD_CASH.ToString() + "] cash", 7, "Hỗn Chiến Phần Thưởng");
						}
						bool flag4 = rewardEventSettingClass.FLD_VoHuan != 0;
						if (flag4)
						{
							honChienTopClass.HonChienPlayer.Player_WuXun += rewardEventSettingClass.FLD_VoHuan;
							honChienTopClass.HonChienPlayer.HeThongNhacNho("Chúc mừng bạn nhận được [" + rewardEventSettingClass.FLD_VoHuan.ToString() + "] võ huân", 7, "Hỗn Chiến Phần Thưởng");
						}
						bool flag5 = rewardEventSettingClass.FLD_VoHoang != 0;
						if (flag5)
						{
							honChienTopClass.HonChienPlayer.Player_VoHoang += rewardEventSettingClass.FLD_VoHoang;
							honChienTopClass.HonChienPlayer.HeThongNhacNho("Chúc mừng bạn nhận được [" + rewardEventSettingClass.FLD_VoHoang.ToString() + "] võ hoàng", 7, "Hỗn Chiến Phần Thưởng");
						}
						bool flag6 = rewardEventSettingClass.FLD_Item != "";
						if (flag6)
						{
							string[] array = rewardEventSettingClass.FLD_Item.Split(new char[] { ';' });
							for (int i = 0; i < array.Length; i++)
							{
								bool flag7 = array[i] != "";
								if (flag7)
								{
									string[] array2 = array[i].Split(new char[] { ',' });
									bool flag8 = array2.Length == 12;
									if (flag8)
									{
										int num2 = honChienTopClass.HonChienPlayer.Find_Package_Empty(honChienTopClass.HonChienPlayer);
										bool flag9 = num2 != -1;
										if (flag9)
										{
											honChienTopClass.HonChienPlayer.AddItemOptions(int.Parse(array2[0]), num2, int.Parse(array2[1]), int.Parse(array2[2]), int.Parse(array2[3]), int.Parse(array2[4]), int.Parse(array2[5]), int.Parse(array2[6]), int.Parse(array2[7]), int.Parse(array2[8]), int.Parse(array2[9]), int.Parse(array2[10]), int.Parse(array2[11]), 0);
										}
										else
										{
											honChienTopClass.HonChienPlayer.HeThongNhacNho("Túi đồ không còn chỗ trống!!!", 7, "");
										}
									}
									else
									{
										honChienTopClass.HonChienPlayer.HeThongNhacNho("Có lỗi xảy ra liên hệ Admin [độ dài chuỗi!!!]", 7, "");
									}
								}
							}
						}
						num++;
						honChienTopClass.HonChienPlayer.Update_Item_In_Bag();
						honChienTopClass.HonChienPlayer.UpdateMoneyAndWeight();
						honChienTopClass.HonChienPlayer.UpdateMartialArtsAndStatus();
					}
					return;
				}
			}
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT * FROM TBL_TopHonChien_NMH ORDER BY Player_TotalPoint DESC, Player_PkPoint DESC, Player_SafePoint DESC", new object[0]), "GameServer");
			bool flag10 = dbtoDataTable != null;
			if (flag10)
			{
				bool flag11 = dbtoDataTable.Rows.Count == 0;
				if (flag11)
				{
					Form1.WriteLine(1, "TBL_TopHonChien_NMH ---- no data");
				}
				else
				{
					for (int j = 0; j < dbtoDataTable.Rows.Count; j++)
					{
						int num3 = j + 1;
						string text = dbtoDataTable.Rows[j]["Player_Id"].ToString();
						string text2 = dbtoDataTable.Rows[j]["Player_Name"].ToString();
						RxjhClass.Insert_History_HonChienReward(text, text2, num3, "HonChienNMH");
					}
				}
			}
		}

		// Token: 0x06001456 RID: 5206 RVA: 0x001E4D68 File Offset: 0x001E2F68
		public static bool Check_Day(string value)
		{
			bool flag = value != "";
			bool flag3;
			if (flag)
			{
				string[] array = value.Split(new char[] { ',' });
				for (int i = 0; i < value.Length; i++)
				{
					bool flag2 = array[i] != "" && DateTime.Now.DayOfWeek.ToString() == array[i];
					if (flag2)
					{
						return true;
					}
				}
				flag3 = false;
			}
			else
			{
				flag3 = true;
			}
			return flag3;
		}

		// Token: 0x06001457 RID: 5207 RVA: 0x001E4E04 File Offset: 0x001E3004
		public static int Get_DungLuong_MauSamSieuThi_DatLai(int itemid)
		{
			try
			{
				bool flag = World.ThietLap_LuongMauSamSieuThi_DatLai != "";
				if (flag)
				{
					string[] array = World.ThietLap_LuongMauSamSieuThi_DatLai.Split(new char[] { ';' });
					for (int i = 0; i < array.Length; i++)
					{
						string[] array2 = array[i].Split(new char[] { ',' });
						bool flag2 = int.Parse(array2[0]) == itemid;
						if (flag2)
						{
							return int.Parse(array2[1]);
						}
					}
				}
			}
			catch
			{
				return 0;
			}
			return 0;
		}

		// Token: 0x06001458 RID: 5208 RVA: 0x001E4EA8 File Offset: 0x001E30A8
		public static bool KiemTra_BanDo_CamSuDung(string value, int mapid)
		{
			bool flag = value != "";
			if (flag)
			{
				string[] array = value.Split(new char[] { ',' });
				for (int i = 0; i < array.Length; i++)
				{
					bool flag2 = array[i] != "" && int.Parse(array[i]) == mapid;
					if (flag2)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06001459 RID: 5209 RVA: 0x001E4F20 File Offset: 0x001E3120
		public static string Get_NameJob(int job)
		{
			bool flag = job == 1;
			string text;
			if (flag)
			{
				text = "Đao Khách";
			}
			else
			{
				bool flag2 = job == 2;
				if (flag2)
				{
					text = "Kiếm Khách";
				}
				else
				{
					bool flag3 = job == 3;
					if (flag3)
					{
						text = "Thương Hào";
					}
					else
					{
						bool flag4 = job == 4;
						if (flag4)
						{
							text = "Cung Thủ";
						}
						else
						{
							bool flag5 = job == 5;
							if (flag5)
							{
								text = "Đại Phu";
							}
							else
							{
								bool flag6 = job == 6;
								if (flag6)
								{
									text = "Thích Khách";
								}
								else
								{
									bool flag7 = job == 7;
									if (flag7)
									{
										text = "Cầm Sư";
									}
									else
									{
										bool flag8 = job == 8;
										if (flag8)
										{
											text = "Hàn Bảo Quân";
										}
										else
										{
											bool flag9 = job == 9;
											if (flag9)
											{
												text = "Đàm Hoa Liên";
											}
											else
											{
												bool flag10 = job == 10;
												if (flag10)
												{
													text = "Quyền Sư";
												}
												else
												{
													bool flag11 = job == 11;
													if (flag11)
													{
														text = "Diệu Yến";
													}
													else
													{
														bool flag12 = job == 12;
														if (flag12)
														{
															text = "Tử Hào";
														}
														else
														{
															bool flag13 = job == 13;
															if (flag13)
															{
																text = "Thần Nữ";
															}
															else
															{
																text = "Không";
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
			return text;
		}

		// Token: 0x0600145A RID: 5210 RVA: 0x00002F6D File Offset: 0x0000116D
		private void Auto_OffLine_Timer()
		{
		}

		// Token: 0x0600145B RID: 5211 RVA: 0x001E5058 File Offset: 0x001E3258
		public static void GiveRewards_Auction(string Masanpham, int soluong)
		{
			bool flag = World.HeThongDauGia_Loai == 1;
			if (flag)
			{
				DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("Select * from TBL_AuctionHistory Where FLD_MaSanPham = '{0}' ORDER BY FLD_GiaDatCuoc DESC, FLD_ThoiGianCuoc ASC", Masanpham), "GameServer");
				bool flag2 = dbtoDataTable != null && dbtoDataTable.Rows.Count > 0;
				if (flag2)
				{
					for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
					{
						bool flag3 = i >= soluong;
						if (flag3)
						{
							break;
						}
						string text = dbtoDataTable.Rows[i]["FLD_UserName"].ToString();
						DBA.ExeSqlCommand(string.Format("Update TBL_AuctionHistory SET FLD_Win=1 WHERE FLD_UserName = '{0}' AND FLD_MaSanPham='{1}'", text, Masanpham), "GameServer");
					}
				}
			}
			else
			{
				bool flag4 = World.HeThongDauGia_Loai == 2;
				if (flag4)
				{
					DataTable dbtoDataTable2 = DBA.GetDBToDataTable(string.Format("Select * from TBL_AuctionHistory Where FLD_MaSanPham = '{0}' ORDER BY FLD_GiaDatCuoc DESC", Masanpham), "GameServer");
					bool flag5 = dbtoDataTable2 != null && dbtoDataTable2.Rows.Count > 0;
					if (flag5)
					{
						string text2 = dbtoDataTable2.Rows[0]["FLD_UserName"].ToString();
						DBA.ExeSqlCommand(string.Format("Update TBL_AuctionHistory SET FLD_Win=1 WHERE FLD_UserName = '{0}' AND FLD_MaSanPham='{1}' AND FLD_STATUS=0", text2, Masanpham), "GameServer");
					}
				}
			}
		}

		// Token: 0x0600145C RID: 5212 RVA: 0x001E5188 File Offset: 0x001E3388
		public static void CreateTeam_ThanMa()
		{
			IOrderedEnumerable<ThanMaDaiChienTopClass> orderedEnumerable = from p in World.List_Player_ThanMa.Values
				orderby p.NguoiChoi.Player_Reborn descending, p.NguoiChoi.Player_Level descending
				select p;
			Form1.WriteLine(0, "Create Team Than Ma Stating... Player Count : " + orderedEnumerable.Count<ThanMaDaiChienTopClass>().ToString());
			int num = 1;
			int num2 = 0;
			int num3 = 0;
			foreach (ThanMaDaiChienTopClass thanMaDaiChienTopClass in orderedEnumerable)
			{
				int teamForPlayer = World.GetTeamForPlayer(num, num2, num3);
				bool flag = teamForPlayer == 1;
				if (flag)
				{
					num2++;
					thanMaDaiChienTopClass.Team = 1;
					thanMaDaiChienTopClass.NguoiChoi.ThanMaDaiChien_PlayerTeam = 1;
				}
				else
				{
					bool flag2 = teamForPlayer == 2;
					if (flag2)
					{
						num3++;
						thanMaDaiChienTopClass.Team = 2;
						thanMaDaiChienTopClass.NguoiChoi.ThanMaDaiChien_PlayerTeam = 2;
					}
				}
				bool flag3 = num2 == num && num3 == num;
				if (flag3)
				{
					num++;
				}
			}
			Form1.WriteLine(0, string.Concat(new object[] { "team1 : ", num2, " |team2 : ", num3 }));
		}

		// Token: 0x0600145D RID: 5213 RVA: 0x001E52F4 File Offset: 0x001E34F4
		public static int GetTeamForPlayer(int Team_Count, int Team1, int Team2)
		{
			for (;;)
			{
				bool flag = Team1 == Team_Count;
				if (flag)
				{
					goto IL_7D;
				}
				bool flag2 = true;
				IL_14:
				bool flag3 = !flag2;
				if (flag3)
				{
					break;
				}
				try
				{
					int num = new Random(World.GetRandomSeed()).Next(1, 3);
					bool flag4 = num == 1 && Team1 != Team_Count;
					if (flag4)
					{
						return 1;
					}
					bool flag5 = num == 2 && Team2 != Team_Count;
					if (flag5)
					{
						return 2;
					}
					continue;
				}
				catch (Exception ex)
				{
					Form1.WriteLine(0, string.Concat(ex));
					continue;
				}
				IL_7D:
				flag2 = Team2 != Team_Count;
				goto IL_14;
			}
			return 0;
		}

		// Token: 0x0600145E RID: 5214 RVA: 0x00002F6D File Offset: 0x0000116D
		public static void SendTransmitVietHoa(string transmit_code, string HexString)
		{
		}

		// Token: 0x0600145F RID: 5215 RVA: 0x001E53A8 File Offset: 0x001E35A8
		public static int CheckMonsterInPHTD()
		{
			List<NpcClass> list = new List<NpcClass>();
			foreach (NpcClass npcClass in MapClass.GetnpcTemplate(3101).Values)
			{
				list.Add(npcClass);
			}
			bool flag = list.Count > 0;
			int num;
			if (flag)
			{
				num = list.Count;
			}
			else
			{
				num = 0;
			}
			return num;
		}

		// Token: 0x06001460 RID: 5216 RVA: 0x001E5438 File Offset: 0x001E3638
		public static char ChrW(int KeyCode)
		{
			return Convert.ToChar(KeyCode & 65535);
		}

		// Token: 0x06001461 RID: 5217 RVA: 0x001E5458 File Offset: 0x001E3658
		public static string CP1258ToUni(string source)
		{
			string text = string.Concat(new string[]
			{
				"ÁÀ",
				World.ChrW(7842).ToString(),
				"Ã",
				World.ChrW(7840).ToString(),
				World.ChrW(258).ToString(),
				World.ChrW(7854).ToString(),
				World.ChrW(7856).ToString(),
				World.ChrW(7858).ToString(),
				World.ChrW(7860).ToString(),
				World.ChrW(7862).ToString(),
				"Â",
				World.ChrW(7844).ToString(),
				World.ChrW(7846).ToString(),
				World.ChrW(7848).ToString(),
				World.ChrW(7850).ToString(),
				World.ChrW(7852).ToString(),
				"ÉÈ",
				World.ChrW(7866).ToString(),
				World.ChrW(7868).ToString(),
				World.ChrW(7864).ToString(),
				"Ê",
				World.ChrW(7870).ToString(),
				World.ChrW(7872).ToString(),
				World.ChrW(7874).ToString(),
				World.ChrW(7876).ToString(),
				World.ChrW(7878).ToString(),
				"ÍÌ",
				World.ChrW(7880).ToString(),
				World.ChrW(296).ToString(),
				World.ChrW(7882).ToString(),
				"ÓÒ",
				World.ChrW(7886).ToString(),
				"Õ",
				World.ChrW(7884).ToString(),
				"Ô",
				World.ChrW(7888).ToString(),
				World.ChrW(7890).ToString(),
				World.ChrW(7892).ToString(),
				World.ChrW(7894).ToString(),
				World.ChrW(7896).ToString(),
				World.ChrW(416).ToString(),
				World.ChrW(7898).ToString(),
				World.ChrW(7900).ToString(),
				World.ChrW(7902).ToString(),
				World.ChrW(7904).ToString(),
				World.ChrW(7906).ToString(),
				"ÚÙ",
				World.ChrW(7910).ToString(),
				World.ChrW(360).ToString(),
				World.ChrW(7908).ToString(),
				World.ChrW(431).ToString(),
				World.ChrW(7912).ToString(),
				World.ChrW(7914).ToString(),
				World.ChrW(7916).ToString(),
				World.ChrW(7918).ToString(),
				World.ChrW(7920).ToString(),
				"Ý",
				World.ChrW(7922).ToString(),
				World.ChrW(7926).ToString(),
				World.ChrW(7928).ToString(),
				World.ChrW(7924).ToString(),
				World.ChrW(272).ToString(),
				"áà",
				World.ChrW(7843).ToString(),
				"ã",
				World.ChrW(7841).ToString(),
				World.ChrW(259).ToString(),
				World.ChrW(7855).ToString(),
				World.ChrW(7857).ToString(),
				World.ChrW(7859).ToString(),
				World.ChrW(7861).ToString(),
				World.ChrW(7863).ToString(),
				"â",
				World.ChrW(7845).ToString(),
				World.ChrW(7847).ToString(),
				World.ChrW(7849).ToString(),
				World.ChrW(7851).ToString(),
				World.ChrW(7853).ToString(),
				"éè",
				World.ChrW(7867).ToString(),
				World.ChrW(7869).ToString(),
				World.ChrW(7865).ToString(),
				"ê",
				World.ChrW(7871).ToString(),
				World.ChrW(7873).ToString(),
				World.ChrW(7875).ToString(),
				World.ChrW(7877).ToString(),
				World.ChrW(7879).ToString(),
				"íì",
				World.ChrW(7881).ToString(),
				World.ChrW(297).ToString(),
				World.ChrW(7883).ToString(),
				"óò",
				World.ChrW(7887).ToString(),
				"õ",
				World.ChrW(7885).ToString(),
				"ô",
				World.ChrW(7889).ToString(),
				World.ChrW(7891).ToString(),
				World.ChrW(7893).ToString(),
				World.ChrW(7895).ToString(),
				World.ChrW(7897).ToString(),
				World.ChrW(417).ToString(),
				World.ChrW(7899).ToString(),
				World.ChrW(7901).ToString(),
				World.ChrW(7903).ToString(),
				World.ChrW(7905).ToString(),
				World.ChrW(7907).ToString(),
				"úù",
				World.ChrW(7911).ToString(),
				World.ChrW(361).ToString(),
				World.ChrW(7909).ToString(),
				World.ChrW(432).ToString(),
				World.ChrW(7913).ToString(),
				World.ChrW(7915).ToString(),
				World.ChrW(7917).ToString(),
				World.ChrW(7919).ToString(),
				World.ChrW(7921).ToString(),
				"ý",
				World.ChrW(7923).ToString(),
				World.ChrW(7927).ToString(),
				World.ChrW(7929).ToString(),
				World.ChrW(7925).ToString(),
				World.ChrW(273).ToString()
			});
			string text2 = "AìAÌAÒAÞAòÃ@ÃìÃÌÃÒÃÞÃòÂ@ÂìÂÌÂÒÂÞÂòEìEÌEÒEÞEòÊ@ÊìÊÌÊÒÊÞÊòIìIÌIÒIÞIòOìOÌOÒOÞOòÔ@ÔìÔÌÔÒÔÞÔòÕ@ÕìÕÌÕÒÕÞÕòUìUÌUÒUÞUòÝ@ÝìÝÌÝÒÝÞÝòYìYÌYÒYÞYòÐ@aìaÌaÒaÞaòã@ãìãÌãÒãÞãòâ@âìâÌâÒâÞâòeìeÌeÒeÞeòê@êìêÌêÒêÞêòiìiÌiÒiÞiòoìoÌoÒoÞoòô@ôìôÌôÒôÞôòõ@õìõÌõÒõÞõòuìuÌuÒuÞuòý@ýìýÌýÒýÞýòyìyÌyÒyÞyòð@";
			string text3 = "";
			string text4 = "";
			for (int i = 0; i < source.Length; i++)
			{
				string text5 = source.Substring(i, 1);
				bool flag = i + 1 < source.Length;
				if (flag)
				{
					text4 = source.Substring(i + 1, 1);
				}
				int num = text2.IndexOf(text5 + text4);
				bool flag2 = num != -1;
				if (flag2)
				{
					text3 += text.Substring((num + 1) / 2, 1);
					i++;
				}
				else
				{
					num = text2.IndexOf(text5 + "@");
					bool flag3 = num != -1;
					if (flag3)
					{
						text3 += text.Substring((num + 1) / 2, 1);
					}
					else
					{
						text3 += text5;
					}
				}
			}
			return text3;
		}

		// Token: 0x06001462 RID: 5218 RVA: 0x001E5F44 File Offset: 0x001E4144
		public static string GetItemMagic(int ID)
		{
			MagicQigongClass magicQigongClass;
			bool flag = World.List_MagicQigong.TryGetValue(ID, out magicQigongClass);
			string text;
			if (flag)
			{
				text = magicQigongClass.QigongID.ToString();
			}
			else
			{
				text = "0";
			}
			return text;
		}

		// Token: 0x06001463 RID: 5219 RVA: 0x001E5F88 File Offset: 0x001E4188
		public static string GetItemMagicByID(int ID)
		{
			foreach (MagicQigongClass magicQigongClass in World.List_MagicQigong.Values)
			{
				bool flag = magicQigongClass.QigongID == ID;
				if (flag)
				{
					bool flag2 = magicQigongClass.DonVi >= 10;
					string text;
					if (flag2)
					{
						text = magicQigongClass.QigongID.ToString() + magicQigongClass.DonVi.ToString();
					}
					else
					{
						bool flag3 = magicQigongClass.DonVi != 0;
						if (flag3)
						{
							text = magicQigongClass.QigongID.ToString() + "0" + magicQigongClass.DonVi.ToString();
						}
						else
						{
							text = magicQigongClass.QigongID.ToString() + "01";
						}
					}
					return text;
				}
			}
			return "0";
		}

		// Token: 0x06001464 RID: 5220 RVA: 0x001E6098 File Offset: 0x001E4298
		public static void Set_BuffSkillID()
		{
			World.List_Public_BuffID.Clear();
			World.List_Public_BuffID.Add(501301);
			World.List_Public_BuffID.Add(501302);
			World.List_Public_BuffID.Add(501303);
			World.List_Public_BuffID.Add(501401);
			World.List_Public_BuffID.Add(501402);
			World.List_Public_BuffID.Add(501403);
			World.List_Public_BuffID.Add(501501);
			World.List_Public_BuffID.Add(501502);
			World.List_Public_BuffID.Add(501601);
			World.List_Public_BuffID.Add(501602);
			World.List_Public_BuffID.Add(501603);
			World.List_Public_BuffID.Add(401202);
			World.List_Public_BuffID.Add(401203);
			World.List_Public_BuffID.Add(401302);
			World.List_Public_BuffID.Add(401301);
			World.List_Private_BuffID.Clear();
			World.List_Private_BuffID.Add(201201);
			World.List_Private_BuffID.Add(301201);
			World.List_Private_BuffID.Add(401303);
			World.List_Private_BuffID.Add(401401);
			World.List_Private_BuffID.Add(801201);
		}

		// Token: 0x04000C9D RID: 3229
		private int reset = 0;

		// Token: 0x04000C9E RID: 3230
		public static double ServerVer = 2.0;

		// Token: 0x04000C9F RID: 3231
		public static double ServerVerD = 0.0;

		// Token: 0x04000CA0 RID: 3232
		public static string ServerRegTime = string.Empty;

		// Token: 0x04000CA1 RID: 3233
		public static string[] DiDong_TocDo = new string[5];

		// Token: 0x04000CA2 RID: 3234
		public static int MainServer = 1;

		// Token: 0x04000CA3 RID: 3235
		public static bool Droplog = false;

		// Token: 0x04000CA4 RID: 3236
		public static int ServerIDStart = 0;

		// Token: 0x04000CA5 RID: 3237
		public static int OffLine_SoLuong = 0;

		// Token: 0x04000CA6 RID: 3238
		public static string Key = "192.168.0.4";

		// Token: 0x04000CA7 RID: 3239
		public static string Key2 = "192.168.0.4";

		// Token: 0x04000CA8 RID: 3240
		public static AtapiDevice Keyk = new AtapiDevice();

		// Token: 0x04000CA9 RID: 3241
		public static int AllItmelog = 1;

		// Token: 0x04000CAA RID: 3242
		public static int CoMo_ThiTruongTraoDoiTienXu = 0;

		// Token: 0x04000CAB RID: 3243
		public static int WhetherTheCurrentLineIsSilver = 0;

		// Token: 0x04000CAC RID: 3244
		public static int ChoPhep_MoShop = 0;

		// Token: 0x04000CAD RID: 3245
		public static int ChoPhep_GiaoDich = 0;

		// Token: 0x04000CAE RID: 3246
		public static int ChoPhep_TreoMay = 0;

		// Token: 0x04000CAF RID: 3247
		public static int PKSwitch = 0;

		// Token: 0x04000CB0 RID: 3248
		public static int TanCongLienTuc_SoLanTanCong = 1;

		// Token: 0x04000CB1 RID: 3249
		public static int LienTucCongKich_ThoiGianHieuQua = 1000;

		// Token: 0x04000CB2 RID: 3250
		public static int BatHopPhap_CongKich_SuDungPlugin = 0;

		// Token: 0x04000CB3 RID: 3251
		public static bool AlWorldlog = true;

		// Token: 0x04000CB4 RID: 3252
		public static bool Process = false;

		// Token: 0x04000CB5 RID: 3253
		public static Dictionary<int, X_Kiem_Tra_Thiet_Bi_Loai> KiemTraThietBiList = new Dictionary<int, X_Kiem_Tra_Thiet_Bi_Loai>();

		// Token: 0x04000CB6 RID: 3254
		public static ThreadSafeDictionary<int, NetState> list = new ThreadSafeDictionary<int, NetState>();

		// Token: 0x04000CB7 RID: 3255
		public static List<int> KhiCong_CoBan_ID = new List<int>();

		// Token: 0x04000CB8 RID: 3256
		public static Dictionary<string, EventTopClass> EventTop = new Dictionary<string, EventTopClass>();

		// Token: 0x04000CB9 RID: 3257
		public static ThreadSafeDictionary<int, Players> allConnectedChars = new ThreadSafeDictionary<int, Players>();

		// Token: 0x04000CBA RID: 3258
		public static Dictionary<string, string> BannedList = new Dictionary<string, string>();

		// Token: 0x04000CBB RID: 3259
		public static Dictionary<int, X_Thang_Thien_Khi_Cong_Tong_Loai> ThangThienKhiCongList = new Dictionary<int, X_Thang_Thien_Khi_Cong_Tong_Loai>();

		// Token: 0x04000CBC RID: 3260
		public static Dictionary<int, X_Nhiem_Vu_Loai> NhiemVulist = new Dictionary<int, X_Nhiem_Vu_Loai>();

		// Token: 0x04000CBD RID: 3261
		public static Dictionary<string, DbClass> Db = new Dictionary<string, DbClass>();

		// Token: 0x04000CBE RID: 3262
		public static Queue m_Disposed = Queue.Synchronized(new Queue());

		// Token: 0x04000CBF RID: 3263
		public static Queue SqlPool = Queue.Synchronized(new Queue());

		// Token: 0x04000CC0 RID: 3264
		public static Dictionary<int, MapClass> Map = new Dictionary<int, MapClass>();

		// Token: 0x04000CC1 RID: 3265
		public static Dictionary<int, X_Bang_Chien_Class> HelpList = new Dictionary<int, X_Bang_Chien_Class>();

		// Token: 0x04000CC2 RID: 3266
		public static Dictionary<int, X_Bang_Chien_Class> HelpNameList = new Dictionary<int, X_Bang_Chien_Class>();

		// Token: 0x04000CC3 RID: 3267
		public static Dictionary<int, string> Maplist = new Dictionary<int, string>();

		// Token: 0x04000CC4 RID: 3268
		public static Dictionary<int, NpcClass> NpcList = new Dictionary<int, NpcClass>();

		// Token: 0x04000CC5 RID: 3269
		public static Dictionary<int, Wedding> Weddinglist = new Dictionary<int, Wedding>();

		// Token: 0x04000CC6 RID: 3270
		public static Dictionary<int, X_Mon_Phai_Thanh_Vien> BangPhaiThanhVienlist = new Dictionary<int, X_Mon_Phai_Thanh_Vien>();

		// Token: 0x04000CC7 RID: 3271
		public static Dictionary<int, X_Bach_Bao_Cac_Loai> BachBaoCat_ThuocTinhVatPhamClassList = new Dictionary<int, X_Bach_Bao_Cac_Loai>();

		// Token: 0x04000CC8 RID: 3272
		public static Dictionary<int, X_Bach_Bao_Cac_Loai> List_GiftShop = new Dictionary<int, X_Bach_Bao_Cac_Loai>();

		// Token: 0x04000CC9 RID: 3273
		public static Dictionary<int, X_Bach_Bao_Cac_Loai> List_ShopWorldBoss = new Dictionary<int, X_Bach_Bao_Cac_Loai>();

		// Token: 0x04000CCA RID: 3274
		public static Dictionary<int, X_Bach_Bao_Cac_Loai> List_ShopVoHoang = new Dictionary<int, X_Bach_Bao_Cac_Loai>();

		// Token: 0x04000CCB RID: 3275
		public static Dictionary<int, X_Bach_Bao_Cac_Loai> List_ShopVoHuan = new Dictionary<int, X_Bach_Bao_Cac_Loai>();

		// Token: 0x04000CCC RID: 3276
		public static Dictionary<int, X_ShopBangHoi_Class> List_ShopBangHoi = new Dictionary<int, X_ShopBangHoi_Class>();

		// Token: 0x04000CCD RID: 3277
		public static Dictionary<int, X_Shop_Event_Class> List_VatPham_ShopEvent = new Dictionary<int, X_Shop_Event_Class>();

		// Token: 0x04000CCE RID: 3278
		public static Dictionary<int, X_Shop_Event_Class> List_VatPham_ShopKNB = new Dictionary<int, X_Shop_Event_Class>();

		// Token: 0x04000CCF RID: 3279
		public static Dictionary<int, X_Bach_Bao_Cac_Loai> List_VatPham_ShopHoangKim = new Dictionary<int, X_Bach_Bao_Cac_Loai>();

		// Token: 0x04000CD0 RID: 3280
		public static Dictionary<int, PVPClass> PVP_TrangBi = new Dictionary<int, PVPClass>();

		// Token: 0x04000CD1 RID: 3281
		public static int MonChien_ProgressNew = 0;

		// Token: 0x04000CD2 RID: 3282
		public static int ThoiGianTanCong_Interval = 1000;

		// Token: 0x04000CD3 RID: 3283
		public static int AtPort = 55980;

		// Token: 0x04000CD4 RID: 3284
		public static bool IsTheDragonHallInUse = false;

		// Token: 0x04000CD5 RID: 3285
		public static bool IsHuaMarriageHallInUse = false;

		// Token: 0x04000CD6 RID: 3286
		public static bool WhetherTheSacramentalHallIsInUse = false;

		// Token: 0x04000CD7 RID: 3287
		public static int TocDoLonNhat_VuotQuaSoLan_ThaoTac = 0;

		// Token: 0x04000CD8 RID: 3288
		public static int SoLan_VuotQuaChoPhep_Trong30Giay = 0;

		// Token: 0x04000CD9 RID: 3289
		public static int LuongVoHuan_CuoiTuan = 100000;

		// Token: 0x04000CDA RID: 3290
		public static int YPhucPhuHonGiaTang_ThuocTinhSoLuong;

		// Token: 0x04000CDB RID: 3291
		public static int VuKhiPhuHonGiaTang_ThuocTinhSoLuong;

		// Token: 0x04000CDC RID: 3292
		public static int VongTay_GiaCong_TangSinhMenh;

		// Token: 0x04000CDD RID: 3293
		public static int DayChuyen_GiaCong_TangPhongNgu;

		// Token: 0x04000CDE RID: 3294
		public static int ChiecNhan_GiaCong_TangCongKich;

		// Token: 0x04000CDF RID: 3295
		public static int GioiHanVoHuanMoiNgay_Cap2 = 0;

		// Token: 0x04000CE0 RID: 3296
		public static int GioiHanVoHuanMoiNgay_Cap3 = 0;

		// Token: 0x04000CE1 RID: 3297
		public static int GioiHanVoHuanMoiNgay_Cap4 = 0;

		// Token: 0x04000CE2 RID: 3298
		public static int GioiHanVoHuanMoiNgay_Cap5 = 0;

		// Token: 0x04000CE3 RID: 3299
		public static int GioiHanVoHuanMoiNgay_Cap6 = 0;

		// Token: 0x04000CE4 RID: 3300
		public static int GioiHanVoHuanMoiNgay_Cap7 = 0;

		// Token: 0x04000CE5 RID: 3301
		public static int GioiHanVoHuanMoiNgay_Cap8 = 0;

		// Token: 0x04000CE6 RID: 3302
		public static int GioiHanVoHuanMoiNgay_Cap9 = 0;

		// Token: 0x04000CE7 RID: 3303
		public static int GioiHanVoHuanMoiNgay_Cap10 = 0;

		// Token: 0x04000CE8 RID: 3304
		public static double ThangChuc_1_KinhNghiemTile_PhanTram = 0.0;

		// Token: 0x04000CE9 RID: 3305
		public static double ThangChuc_2_KinhNghiemTile_PhanTram = 0.0;

		// Token: 0x04000CEA RID: 3306
		public static double ThangChuc_3_KinhNghiemTile_PhanTram = 0.0;

		// Token: 0x04000CEB RID: 3307
		public static double ThangChuc_4_KinhNghiemTile_PhanTram = 0.0;

		// Token: 0x04000CEC RID: 3308
		public static double ThangChuc_5_KinhNghiemTile_PhanTram = 0.0;

		// Token: 0x04000CED RID: 3309
		public static double ThangChuc_6_KinhNghiemTile_PhanTram = 0.0;

		// Token: 0x04000CEE RID: 3310
		public static double ThangChuc_7_KinhNghiemTile_PhanTram = 0.0;

		// Token: 0x04000CEF RID: 3311
		public static double ThangChuc_8_KinhNghiemTile_PhanTram = 0.0;

		// Token: 0x04000CF0 RID: 3312
		public static double ThangChuc_9_KinhNghiemTile_PhanTram = 0.0;

		// Token: 0x04000CF1 RID: 3313
		public static double ThangChuc_10_KinhNghiemTile_PhanTram = 0.0;

		// Token: 0x04000CF2 RID: 3314
		public static List<DropClass> Drop_Jl = new List<DropClass>();

		// Token: 0x04000CF3 RID: 3315
		public static Dictionary<string, string> TheLucChien_Giam_NguoiChoi = new Dictionary<string, string>();

		// Token: 0x04000CF4 RID: 3316
		public static Dictionary<int, X_Vinh_Du_Class> TheLucChien_XepHang_SoLieu = new Dictionary<int, X_Vinh_Du_Class>();

		// Token: 0x04000CF5 RID: 3317
		public static Dictionary<int, X_Vinh_Du_Class> VoLamHuyetChien_XepHang_SoLieu = new Dictionary<int, X_Vinh_Du_Class>();

		// Token: 0x04000CF6 RID: 3318
		public static Dictionary<int, X_Vinh_Du_Class> BangPhai_XepHang_SoLieu = new Dictionary<int, X_Vinh_Du_Class>();

		// Token: 0x04000CF7 RID: 3319
		public static List<X_Mon_Phai_Xep_Hang> BangPhaiXepHangSoLieu = new List<X_Mon_Phai_Xep_Hang>();

		// Token: 0x04000CF8 RID: 3320
		public static double LucPhongNguVoCong_KiemSoat = 100.0;

		// Token: 0x04000CF9 RID: 3321
		public static double LucCongKichVoCong_BoiSo = 1.0;

		// Token: 0x04000CFA RID: 3322
		public static int TurnOnCardSkills = 1;

		// Token: 0x04000CFB RID: 3323
		public static int CardSkillLevel = 120;

		// Token: 0x04000CFC RID: 3324
		public static int ToaDo_ThoiGianLamMoi = 3000;

		// Token: 0x04000CFD RID: 3325
		public static int KiemSoatThoiGian_TanCong = 600;

		// Token: 0x04000CFE RID: 3326
		public static int CongHienCash_SoLuong = 0;

		// Token: 0x04000CFF RID: 3327
		public static int CongHienCash_DiemVinhDu = 0;

		// Token: 0x04000D00 RID: 3328
		public static int Script = 0;

		// Token: 0x04000D01 RID: 3329
		public static int X2KinhNghiem_CapDo_GioiHanCaoNhat = 59;

		// Token: 0x04000D02 RID: 3330
		public static int X2TienTai_CapDo_GioiHanCaoNhat = 59;

		// Token: 0x04000D03 RID: 3331
		public static int X2LichLuyen_CapDo_GioiHanCaoNhat = 59;

		// Token: 0x04000D04 RID: 3332
		public static int X2BaoSuat_CapDo_GioiHanCaoNhat = 59;

		// Token: 0x04000D05 RID: 3333
		public static double X2CapDo_GioiHanCaoNhat_BoiSo = 2.0;

		// Token: 0x04000D06 RID: 3334
		public static int GioiHan_Level_CaoNhat = 180;

		// Token: 0x04000D07 RID: 3335
		public static int KichThuoc_Cua1VatPham = 96;

		// Token: 0x04000D08 RID: 3336
		public static int KichThuoc_Cua1VatPham_TrongDatabase = 73;

		// Token: 0x04000D09 RID: 3337
		public static int VatPham_ThuocTinh_KichThuoc = 56;

		// Token: 0x04000D0A RID: 3338
		public static int ThangThienKyNang_CapDoTangThem = 3;

		// Token: 0x04000D0B RID: 3339
		public static int PluginPK_ThoiGian = 0;

		// Token: 0x04000D0C RID: 3340
		public static int Hack_DanhQuaiThoiGian = 1000;

		// Token: 0x04000D0D RID: 3341
		public static int AutGC = 0;

		// Token: 0x04000D0E RID: 3342
		public static double locklist = 0.0;

		// Token: 0x04000D0F RID: 3343
		public static double locklist2 = 0.0;

		// Token: 0x04000D10 RID: 3344
		public static List<object> locklist3 = new List<object>();

		// Token: 0x04000D11 RID: 3345
		public static int MoiLan_SuTuHong_TieuHaoCash = 20;

		// Token: 0x04000D12 RID: 3346
		public static int ChoPhep_MoSoLuong_NhieuHon = 2;

		// Token: 0x04000D13 RID: 3347
		public static int CoMoRa_HeThong_MonChien = 0;

		// Token: 0x04000D14 RID: 3348
		public static int HeThong_MonChien_CanCash = 0;

		// Token: 0x04000D15 RID: 3349
		public static int HeThong_MonChien_Gio = 0;

		// Token: 0x04000D16 RID: 3350
		public static int HeThong_MonChien_Phut = 0;

		// Token: 0x04000D17 RID: 3351
		public static int HeThong_MonChien_Giay = 0;

		// Token: 0x04000D18 RID: 3352
		public static int BangChienThang_ID = 0;

		// Token: 0x04000D19 RID: 3353
		public static int SoLuong_Cash_MoiLanTieuThu = 10;

		// Token: 0x04000D1A RID: 3354
		public static int MaximumNumberOfConnectionsToTheGameLoginPort = 20;

		// Token: 0x04000D1B RID: 3355
		public static int MaximumConnectionTimeOfTheGameLoginPort = 1000;

		// Token: 0x04000D1C RID: 3356
		public static int KiemTraVatPham_BatHopPhap = 0;

		// Token: 0x04000D1D RID: 3357
		public static int KiemTraCacHoatDong_BatHopPhap = 3;

		// Token: 0x04000D1E RID: 3358
		public static bool KiemTraCacMuc_BatHopPhap = false;

		// Token: 0x04000D1F RID: 3359
		public static int VatPhamCaoNhatCongKichGiaTri = 0;

		// Token: 0x04000D20 RID: 3360
		public static int VatPhamCaoNhatPhongNguGiaTri = 0;

		// Token: 0x04000D21 RID: 3361
		public static int VatPhamCaoNhatHPGiaTri = 0;

		// Token: 0x04000D22 RID: 3362
		public static int VatPhamCaoNhatNoiCongGiaTri = 0;

		// Token: 0x04000D23 RID: 3363
		public static int VatPhamCaoNhatTrungDichGiaTri = 0;

		// Token: 0x04000D24 RID: 3364
		public static int VatPhamCaoNhatNeTranhGiaTri = 0;

		// Token: 0x04000D25 RID: 3365
		public static int VatPhamCaoNhatCongKichVoCongGiaTri = 0;

		// Token: 0x04000D26 RID: 3366
		public static int VatPhamCaoNhatKhiCongGiaTri = 0;

		// Token: 0x04000D27 RID: 3367
		public static int VatPhamCaoNhatHopThanhGiaTri = 0;

		// Token: 0x04000D28 RID: 3368
		public static int VatPhamCaoNhatPhuHonGiaTri = 0;

		// Token: 0x04000D29 RID: 3369
		public static int VatPhamCaoNhatPhongNguVoCongGiaTri = 0;

		// Token: 0x04000D2A RID: 3370
		public static int GioiHanCapDo_PT = 15;

		// Token: 0x04000D2B RID: 3371
		public static int CongTac_PhatHienNhipTim = 0;

		// Token: 0x04000D2C RID: 3372
		public static int HoatDong_PhatHienNhipTim = 0;

		// Token: 0x04000D2D RID: 3373
		public static int NguongThoiGian_PhatHienNhipTim = 10000;

		// Token: 0x04000D2E RID: 3374
		public static int ThoiLuong_PhatHienNhipTim = 0;

		// Token: 0x04000D2F RID: 3375
		public static int CheDo_AnToan_TieuThuCash = 0;

		// Token: 0x04000D30 RID: 3376
		public static int CapDo_TrucTuyen = 0;

		// Token: 0x04000D31 RID: 3377
		public static int NganPhieuDoiLayCash = 0;

		// Token: 0x04000D32 RID: 3378
		public static int CoMoRaNganPhieu_DoiCashHayKhong = 0;

		// Token: 0x04000D33 RID: 3379
		public static int GoiQua_TrucTuyen = 0;

		// Token: 0x04000D34 RID: 3380
		public static int LayDuoc_KinhNghiem_CapDo_ChenhLech = 15;

		// Token: 0x04000D35 RID: 3381
		public static int MovementIntervalTime = 600;

		// Token: 0x04000D36 RID: 3382
		public static int PhaiChang_MoRaThietBi_ThemChucNang_MoKhoaHayKhong = 0;

		// Token: 0x04000D37 RID: 3383
		public static int KhoaThietBi_TonCash = 0;

		// Token: 0x04000D38 RID: 3384
		public static int MoKhoaThietBi_TonCash = 0;

		// Token: 0x04000D39 RID: 3385
		public static int PhaiChang_MoRaTreoMay_BanThuong = 0;

		// Token: 0x04000D3A RID: 3386
		public static int TreoMayBanThuong_ThoiGianChuKyLapLai = 0;

		// Token: 0x04000D3B RID: 3387
		public static int TreoMayBanThuong_Cash = 0;

		// Token: 0x04000D3C RID: 3388
		public static int TreoMayBanThuong_TienGold = 0;

		// Token: 0x04000D3D RID: 3389
		public static int TreoMayBanThuong_VoHuan = 50;

		// Token: 0x04000D3E RID: 3390
		public static int TreoMayTieuTru_ThienAc = 150;

		// Token: 0x04000D3F RID: 3391
		public static int TreoMayTieuTru_DoTrungThanhThuCung = 0;

		// Token: 0x04000D40 RID: 3392
		public static int TreoMayBanThuong_YeuCauDangCap = 0;

		// Token: 0x04000D41 RID: 3393
		public static string TreoMayX2_KhuVucBOSS = "";

		// Token: 0x04000D42 RID: 3394
		public static bool BOSSKhuVucKep_CoBatHayKhong = false;

		// Token: 0x04000D43 RID: 3395
		public static string TreoMayX2_ThoiGian = "20;22";

		// Token: 0x04000D44 RID: 3396
		public static int MuaVoHuanTrangBi_TieuHaoVoHuan = 1000;

		// Token: 0x04000D45 RID: 3397
		public static int CoHoTro_MoRongChuSo_VatPham_ThuocTinhHayKhong = 0;

		// Token: 0x04000D46 RID: 3398
		public static int ThoiGianTreoMay_AnToan = 0;

		// Token: 0x04000D47 RID: 3399
		public static int TreoMayBanThuong_TangPhamCash = 0;

		// Token: 0x04000D48 RID: 3400
		public static double TyLe_CuongHoa_ThanThu = 0.0;

		// Token: 0x04000D49 RID: 3401
		public static double TyLe_CuongHoa_ThuCung = 0.0;

		// Token: 0x04000D4A RID: 3402
		public static double TyLe_TangCuong_VatPham = 0.0;

		// Token: 0x04000D4B RID: 3403
		public static int VuKhiPK_RoiDoBen = 0;

		// Token: 0x04000D4C RID: 3404
		public static int DoPhongNguPK_RoiDoBen = 0;

		// Token: 0x04000D4D RID: 3405
		public static double DaoPKTonThuongThamSo = 0.0;

		// Token: 0x04000D4E RID: 3406
		public static double KiemPKTonThuongThamSo = 0.0;

		// Token: 0x04000D4F RID: 3407
		public static double ThuongPKTonThuongThamSo = 0.0;

		// Token: 0x04000D50 RID: 3408
		public static double CungPKTonThuongThamSo = 0.0;

		// Token: 0x04000D51 RID: 3409
		public static double DaiPhuPKTonThuongThamSo = 0.0;

		// Token: 0x04000D52 RID: 3410
		public static double NinjaPKTonThuongThamSo = 0.0;

		// Token: 0x04000D53 RID: 3411
		public static double CamSuPKTonThuongThamSo = 0.0;

		// Token: 0x04000D54 RID: 3412
		public static double HanBaoQuanPKTonThuongThamSo = 0.0;

		// Token: 0x04000D55 RID: 3413
		public static double DamHoaLienPKTonThuongThamSo = 0.0;

		// Token: 0x04000D56 RID: 3414
		public static double QuyenSuPKTonThuongThamSo = 0.0;

		// Token: 0x04000D57 RID: 3415
		public static double MaiLieuChanPKTonThuongThamSo = 0.0;

		// Token: 0x04000D58 RID: 3416
		public static double TuHaoPKTonThuongThamSo = 0.0;

		// Token: 0x04000D59 RID: 3417
		public static int SoCash_ToiDa_TrongMotGiaoDich = 0;

		// Token: 0x04000D5A RID: 3418
		public static int GioiHan_TongSoCash_1TaiKhoan = 0;

		// Token: 0x04000D5B RID: 3419
		public static int HoatDong_PhatHienPhoi = 0;

		// Token: 0x04000D5C RID: 3420
		public static int PhaiChang_MoRaVoHuan_HeThong = 0;

		// Token: 0x04000D5D RID: 3421
		public static int PKCapDo_ChenhLech = 20;

		// Token: 0x04000D5E RID: 3422
		public static int VoHuanBaoVe_CapDo = 80;

		// Token: 0x04000D5F RID: 3423
		public static string TuVong_GiamBotVoHuan_SoLuong = "0;0;0;0;0;0";

		// Token: 0x04000D60 RID: 3424
		public static string HeThongTaiChe_SoLan = "0;0;0;0;0;0";

		// Token: 0x04000D61 RID: 3425
		public static double VoHuanThuVeTiLePhanTram = 0.2;

		// Token: 0x04000D62 RID: 3426
		public static int ItemRecord = 0;

		// Token: 0x04000D63 RID: 3427
		public static int LoginRecord = 0;

		// Token: 0x04000D64 RID: 3428
		public static int DropRecord = 0;

		// Token: 0x04000D65 RID: 3429
		public static int StoreRecord = 0;

		// Token: 0x04000D66 RID: 3430
		public static int DrugRecord = 0;

		// Token: 0x04000D67 RID: 3431
		public static int SyntheticRecord = 0;

		// Token: 0x04000D68 RID: 3432
		public static int RecordKeepingDays = 30;

		// Token: 0x04000D69 RID: 3433
		public static bool BlockIP = true;

		// Token: 0x04000D6A RID: 3434
		public static List<IPAddress> BipList = new List<IPAddress>();

		// Token: 0x04000D6B RID: 3435
		public static int AutomaticConnectionTime = 10;

		// Token: 0x04000D6C RID: 3436
		public static int VersionVerificationTime = 10000;

		// Token: 0x04000D6D RID: 3437
		public static bool MainSocket = false;

		// Token: 0x04000D6E RID: 3438
		public static string SocketState = "Stoped";

		// Token: 0x04000D6F RID: 3439
		public static bool AutomaticallyOpenTheConnection = true;

		// Token: 0x04000D70 RID: 3440
		public static int SoLuongKetNoi_ToiDaChoPhep = 100;

		// Token: 0x04000D71 RID: 3441
		public static bool Disconnect = true;

		// Token: 0x04000D72 RID: 3442
		public static bool AddToFilterList = true;

		// Token: 0x04000D73 RID: 3443
		public static bool CloseTheConnection = true;

		// Token: 0x04000D74 RID: 3444
		public static int WorldTime = 0;

		// Token: 0x04000D75 RID: 3445
		public static int WTeamId = 1;

		// Token: 0x04000D76 RID: 3446
		public static int ver = 3;

		// Token: 0x04000D77 RID: 3447
		public static int tf = 0;

		// Token: 0x04000D78 RID: 3448
		public static int jlMsg = 0;

		// Token: 0x04000D79 RID: 3449
		public static int week = (int)DateTime.Now.DayOfWeek;

		// Token: 0x04000D7A RID: 3450
		public static int PhaiChang_ChoPhepNhanhChong_CongKich = 1;

		// Token: 0x04000D7B RID: 3451
		public static int PhaiChang_MoRaBonViThan_HeThong = 0;

		// Token: 0x04000D7C RID: 3452
		public static int HoatDongPhatHien_Plugin = 0;

		// Token: 0x04000D7D RID: 3453
		public static int TheLucChien_Progress = 0;

		// Token: 0x04000D7E RID: 3454
		public static int TheLucChien_MidTime = 0;

		// Token: 0x04000D7F RID: 3455
		public static int TheLucChien_ChinhPhai_DiemSo = 0;

		// Token: 0x04000D80 RID: 3456
		public static int TheLucChien_TaPhai_DiemSo = 0;

		// Token: 0x04000D81 RID: 3457
		public static int TheLucChien_ChinhPhai_SoNguoi = 0;

		// Token: 0x04000D82 RID: 3458
		public static int TheLucChien_TaPhai_SoNguoi = 0;

		// Token: 0x04000D83 RID: 3459
		public static int Hang1_GiaiThuong_Cash = 0;

		// Token: 0x04000D84 RID: 3460
		public static int TheLucChien_ThuongLoai = 0;

		// Token: 0x04000D85 RID: 3461
		public static int TheLucChien_ThuongSoLuong = 500;

		// Token: 0x04000D86 RID: 3462
		public static int TheLucChien_ThuongGoiVatPham = 0;

		// Token: 0x04000D87 RID: 3463
		public static int HopPhanThuongNgauNhien_ChoTheLucChien_ID = 0;

		// Token: 0x04000D88 RID: 3464
		public static int CoDatCuocCash_TrenSanTapPKHayKhong = 0;

		// Token: 0x04000D89 RID: 3465
		public static int SoLuongChoPhep_NguoiChoiDatCuoc = 100;

		// Token: 0x04000D8A RID: 3466
		public static float SanTapPhamVi_HieuQua = 60f;

		// Token: 0x04000D8B RID: 3467
		public static int PhiVaoCua_ToiThieu = 100;

		// Token: 0x04000D8C RID: 3468
		public static double SanTapTienThue_TiLePhanTram = 0.2;

		// Token: 0x04000D8D RID: 3469
		public static int SoLanTronThoat_ChoPhep = 10;

		// Token: 0x04000D8E RID: 3470
		public static int CashBiTru_SauKhiTruDiem = 10;

		// Token: 0x04000D8F RID: 3471
		public static int TienBiTru_SauKhiTruDiem = 10000;

		// Token: 0x04000D90 RID: 3472
		public static int Eve90Progress = 0;

		// Token: 0x04000D91 RID: 3473
		public static int Eve90_ThoiGian = 0;

		// Token: 0x04000D92 RID: 3474
		public static ThreadSafeDictionary<int, Players> evePlayers = new ThreadSafeDictionary<int, Players>();

		// Token: 0x04000D93 RID: 3475
		public static bool isvip = false;

		// Token: 0x04000D94 RID: 3476
		public static int Cash_HopThanh = 5;

		// Token: 0x04000D95 RID: 3477
		public static long Money_Max = 20000000000L;

		// Token: 0x04000D96 RID: 3478
		public static double GuiDi_TocDo = 0.0;

		// Token: 0x04000D97 RID: 3479
		public static double PhatDong_GuiDi_TocDo = 0.0;

		// Token: 0x04000D98 RID: 3480
		public static double TiepNhan_TocDo = 0.0;

		// Token: 0x04000D99 RID: 3481
		public static int KinhNghiem_BoiSo = 100;

		// Token: 0x04000D9A RID: 3482
		public static int TyLe_HapHon = 70;

		// Token: 0x04000D9B RID: 3483
		public static int Tien_BoiSo = 580;

		// Token: 0x04000D9C RID: 3484
		public static int LichLuyenBoiSo = 80;

		// Token: 0x04000D9D RID: 3485
		public static double ThangThien_LichLuyen_BoiSo = 80.0;

		// Token: 0x04000D9E RID: 3486
		public static int TiLe_Rot = 800;

		// Token: 0x04000D9F RID: 3487
		public static double TyLe_HopThanh = 0.0;

		// Token: 0x04000DA0 RID: 3488
		public static double TyLe_CuongHoa = 0.0;

		// Token: 0x04000DA1 RID: 3489
		public static double TyLe_ThuocTinh = 0.0;

		// Token: 0x04000DA2 RID: 3490
		public static double TyLe_PhuHon = 0.0;

		// Token: 0x04000DA3 RID: 3491
		public static double TyLe_GiaCong_TrangSuc = 0.0;

		// Token: 0x04000DA4 RID: 3492
		public static double TyLe_TangCuong_AoChoang = 0.0;

		// Token: 0x04000DA5 RID: 3493
		public static double TyLe_NangCap_ThietBi = 0.0;

		// Token: 0x04000DA6 RID: 3494
		public static double TyLe_NangCap_TrangSuc = 0.0;

		// Token: 0x04000DA7 RID: 3495
		public static string BaibaoCourtAddress = "http://bbg.xwwl.net/login.aspx?server=1";

		// Token: 0x04000DA8 RID: 3496
		public static string BachBaoCacServerIP = "127.0.0.1";

		// Token: 0x04000DA9 RID: 3497
		public static int BaibaogeServerPort = 9001;

		// Token: 0x04000DAA RID: 3498
		public static string AccountVerificationServerIP = "127.0.0.1";

		// Token: 0x04000DAB RID: 3499
		public static int AccountVerificationServerPort = 55970;

		// Token: 0x04000DAC RID: 3500
		public static int GameServerPort = 13001;

		// Token: 0x04000DAD RID: 3501
		public static int GameServerPort1 = 13001;

		// Token: 0x04000DAE RID: 3502
		public static int GameServerPort2 = 13001;

		// Token: 0x04000DAF RID: 3503
		public static int GameServerPort3 = 13001;

		// Token: 0x04000DB0 RID: 3504
		public static int ForwarderGatewayServicePort = 50020;

		// Token: 0x04000DB1 RID: 3505
		public static int VIPLine = 0;

		// Token: 0x04000DB2 RID: 3506
		public static int MaximumOnline = 100;

       // public static int Hengio_tat_batsv = 2;

        // Token: 0x04000DB3 RID: 3507
        public static int ServerGroupID = 1;

		// Token: 0x04000DB4 RID: 3508
		public static int ServerID = 0;

		// Token: 0x04000DB5 RID: 3509
		public static string ServerName = "创新意江湖";

		// Token: 0x04000DB6 RID: 3510
		public static string ThongBao_KhiVaoGame = "HK Mien Phi V22.0 !!";

		// Token: 0x04000DB7 RID: 3511
		public static AtapiDevice KeykF = new AtapiDevice();

		// Token: 0x04000DB8 RID: 3512
		public static int SuTuHong_ID = 0;

		// Token: 0x04000DB9 RID: 3513
		public static Queue SuTuHongList = Queue.Synchronized(new Queue());

		// Token: 0x04000DBA RID: 3514
		public static Dictionary<int, X_Cong_Thanh_Chien> CongThanhChienList = new Dictionary<int, X_Cong_Thanh_Chien>();

		// Token: 0x04000DBB RID: 3515
		public static List<Players> DangKyDanhSach_NguoiChoiCongThanhChien = new List<Players>();

		// Token: 0x04000DBC RID: 3516
		public static Dictionary<int, X_Cong_Thanh_So_Lieu> CongThanhSoLieu_list = new Dictionary<int, X_Cong_Thanh_So_Lieu>();

		// Token: 0x04000DBD RID: 3517
		public static int ThienMaThanCungPhoTuong_PhaiChangTuVong = 0;

		// Token: 0x04000DBE RID: 3518
		public static int ThienMaThanCungDaiMon_PhaiChangTuVong = 0;

		// Token: 0x04000DBF RID: 3519
		public static int CongThanhChien_Progress = 0;

		// Token: 0x04000DC0 RID: 3520
		public static int CongThanhThoiGian = 30;

		// Token: 0x04000DC1 RID: 3521
		public static int CongThanhChien_CoMoRaHayKhong = 0;

		// Token: 0x04000DC2 RID: 3522
		public static int CongThanhChien_MoRa_Gio = 0;

		// Token: 0x04000DC3 RID: 3523
		public static int CongThanhChien_MoRa_Phut = 0;

		// Token: 0x04000DC4 RID: 3524
		public static int CongThanhChien_MoRa_Giay = 0;

		// Token: 0x04000DC5 RID: 3525
		public static int SuTuHong_Max_SoLuong = 100;

		// Token: 0x04000DC6 RID: 3526
		public static int Encrypt = 1;

		// Token: 0x04000DC7 RID: 3527
		public static string EncryptionKey = "CCDA2343677C3790";

		// Token: 0x04000DC8 RID: 3528
		public static byte[] g_cur_key = new byte[] { 204, 218, 35, 67, 103, 124, 55, 144 };

		// Token: 0x04000DC9 RID: 3529
		public static int Encrypt2 = 0;

		// Token: 0x04000DCA RID: 3530
		public static int PacketTitle = 0;

		// Token: 0x04000DCB RID: 3531
		public static int HanChe_CapDo_Nhom = 10;

		// Token: 0x04000DCC RID: 3532
		public static int VipThongBaoTrucTuyen = 0;

		// Token: 0x04000DCD RID: 3533
		public static string NoiDung_VipThongBaoTrucTuyen = "尊贵的VIP玩家{0}Online了！大家欢迎！";

		// Token: 0x04000DCE RID: 3534
		public static int ThongBaoTrucTuyen_BinhThuong = 0;

		// Token: 0x04000DCF RID: 3535
		public static string NoiDung_ThongBaoTrucTuyen_BinhThuong = "Chào mừng [{0}]";

		// Token: 0x04000DD0 RID: 3536
		public static string VIP_BanDo = string.Empty;

		// Token: 0x04000DD1 RID: 3537
		public static string BanDoKhoa_Chat = string.Empty;

		// Token: 0x04000DD2 RID: 3538
		public static string SqlJl = string.Empty;

		// Token: 0x04000DD3 RID: 3539
		public static int KiemTra_Cash = 0;

		// Token: 0x04000DD4 RID: 3540
		public static int SoLuongTrangBi_ToiDa = 36;

		// Token: 0x04000DD5 RID: 3541
		public static int AutomaticArchive = 1;

		// Token: 0x04000DD6 RID: 3542
		public static double TyLe_CuongHoa_ToiCao = 0.0;

		// Token: 0x04000DD7 RID: 3543
		public static string TongXacSuat_CuongHoaThanThu = "20;180";

		// Token: 0x04000DD8 RID: 3544
		public static double CuongHoaThanThu_1GianDoan_XacSuat = 1.1;

		// Token: 0x04000DD9 RID: 3545
		public static double CuongHoaThanThu_2GianDoan_XacSuat = 1.1;

		// Token: 0x04000DDA RID: 3546
		public static double CuongHoaThanThu_3GianDoan_XacSuat = 1.1;

		// Token: 0x04000DDB RID: 3547
		public static double CuongHoaThanThu_4GianDoan_XacSuat = 1.1;

		// Token: 0x04000DDC RID: 3548
		public static double CuongHoaThanThu_5GianDoan_XacSuat = 1.1;

		// Token: 0x04000DDD RID: 3549
		public static double CuongHoaThanThu_6GianDoan_XacSuat = 1.1;

		// Token: 0x04000DDE RID: 3550
		public static double CuongHoaThanThu_7GianDoan_XacSuat = 1.1;

		// Token: 0x04000DDF RID: 3551
		public static long VuongLong_GoldCoin = 0L;

		// Token: 0x04000DE0 RID: 3552
		public static double PhaiChangMoRa_CuuTuyenBanDo = 0.0;

		// Token: 0x04000DE1 RID: 3553
		public static double CuuTuyen_Gold_TiLe = 1.0;

		// Token: 0x04000DE2 RID: 3554
		public static double BanDoKhac_TiLe_Gold = 1.0;

		// Token: 0x04000DE3 RID: 3555
		public static int VuongLongDiaDo_ID = 0;

		// Token: 0x04000DE4 RID: 3556
		public static string FileMD5 = string.Empty;

		// Token: 0x04000DE5 RID: 3557
		public static string TaiTao_DaKimCuong_CongKich = string.Empty;

		// Token: 0x04000DE6 RID: 3558
		public static string TaiTao_DaKimCuong_TruyThuong = string.Empty;

		// Token: 0x04000DE7 RID: 3559
		public static string TaiTao_DaKimCuong_VoCong = string.Empty;

		// Token: 0x04000DE8 RID: 3560
		public static string TaiTao_DaKimCuong_TrungDich = string.Empty;

		// Token: 0x04000DE9 RID: 3561
		public static string TaiTao_DaKimCuong_SinhMenh = string.Empty;

		// Token: 0x04000DEA RID: 3562
		public static string TaiTao_HanNgocThach_PhongNgu = string.Empty;

		// Token: 0x04000DEB RID: 3563
		public static string TaiTao_HanNgocThach_NeTranh = string.Empty;

		// Token: 0x04000DEC RID: 3564
		public static string TaiTao_HanNgocThach_SinhMenh = string.Empty;

		// Token: 0x04000DED RID: 3565
		public static string TaiTao_HanNgocThach_NoiCong = string.Empty;

		// Token: 0x04000DEE RID: 3566
		public static string TaiTao_HanNgocThach_VoPhong = string.Empty;

		// Token: 0x04000DEF RID: 3567
		public static double TyLePhanTram_PhongNguVoCong = 0.925;

		// Token: 0x04000DF0 RID: 3568
		public static double TyLePhanTram_CongKichVoCong = 0.01;

		// Token: 0x04000DF1 RID: 3569
		public static double TanCong_PhongThu_TangCapSo = 1.5;

		// Token: 0x04000DF2 RID: 3570
		public static double VoCong_GiamPhongNguVoCong_TangCapSo = 1.3;

		// Token: 0x04000DF3 RID: 3571
		public static int ChetCoMatKinhNghiemKhong = 0;

		// Token: 0x04000DF4 RID: 3572
		public static double VIPPhanTram_TangKinhNghiem = 0.0;

		// Token: 0x04000DF5 RID: 3573
		public static double VIPPhanTram_TangLichLuyen = 0.0;

		// Token: 0x04000DF6 RID: 3574
		public static double VIPPhanTram_TangTien = 0.0;

		// Token: 0x04000DF7 RID: 3575
		public static double TyLePhanTram_GiamXuong_KinhNghiemNhanDuoc = 0.0;

		// Token: 0x04000DF8 RID: 3576
		public static double TyLePhanTram_GiamXuong_TienNhanDuoc = 0.0;

		// Token: 0x04000DF9 RID: 3577
		public static double PhanTram_GiamXuong_TienNhanDuoc = 0.0;

		// Token: 0x04000DFA RID: 3578
		public static double VIPTyLe_HopThanhGiaTang_TiLePhanTram = 0.0;

		// Token: 0x04000DFB RID: 3579
		public static double DaiPhuPK_KhoangCach = 50.0;

		// Token: 0x04000DFC RID: 3580
		public static double CungTienPK_KhoangCach = 60.0;

		// Token: 0x04000DFD RID: 3581
		public static double NhungNgheNghiepKhac_CongKichKhoangCach = 40.0;

		// Token: 0x04000DFE RID: 3582
		public static double DaiPhu_DanhQuaiKhoangCach = 50.0;

		// Token: 0x04000DFF RID: 3583
		public static double CungTien_DanhQuaiKhoangCach = 60.0;

		// Token: 0x04000E00 RID: 3584
		public static double NhungNgheNghiepKhac_DanhQuaiKhoangCach = 40.0;

		// Token: 0x04000E01 RID: 3585
		public static double KinhNghiemGiaTang_BoiSo = 0.0;

		// Token: 0x04000E02 RID: 3586
		public static int ThoiGianBatDau_KinhNghiemLonNhat = 20;

		// Token: 0x04000E03 RID: 3587
		public static int ThoiGianKetThuc_KinhNghiemLonNhat = 22;

		// Token: 0x04000E04 RID: 3588
		public static double ThienQuan_TyLePhanTramKinhNghiep_CoSo = 0.0;

		// Token: 0x04000E05 RID: 3589
		public static int ThienQuan_TyLePhanTram_RotVatPham_TangCao_CoSo = 0;

		// Token: 0x04000E06 RID: 3590
		public static double ThienQuan_TyLePhanTramKinhNghiep_TangLen = 0.0;

		// Token: 0x04000E07 RID: 3591
		public static int TangTiLe_RotVatPham_TrongDiaDo = 0;

		// Token: 0x04000E08 RID: 3592
		public static int wg36 = 0;

		// Token: 0x04000E09 RID: 3593
		public static int wg37 = 0;

		// Token: 0x04000E0A RID: 3594
		public static int wg38 = 0;

		// Token: 0x04000E0B RID: 3595
		public static int wg39 = 0;

		// Token: 0x04000E0C RID: 3596
		public static int wg40 = 0;

		// Token: 0x04000E0D RID: 3597
		public static int wg35 = 0;

		// Token: 0x04000E0E RID: 3598
		public static int wg34 = 0;

		// Token: 0x04000E0F RID: 3599
		public static int wg33 = 0;

		// Token: 0x04000E10 RID: 3600
		public static int wg32 = 0;

		// Token: 0x04000E11 RID: 3601
		public static int wg31 = 0;

		// Token: 0x04000E12 RID: 3602
		public static int wg30 = 0;

		// Token: 0x04000E13 RID: 3603
		public static int wg29 = 0;

		// Token: 0x04000E14 RID: 3604
		public static int wg28 = 0;

		// Token: 0x04000E15 RID: 3605
		public static int wg27 = 0;

		// Token: 0x04000E16 RID: 3606
		public static int wg26 = 0;

		// Token: 0x04000E17 RID: 3607
		public static int wg25 = 0;

		// Token: 0x04000E18 RID: 3608
		public static int wf100 = 0;

		// Token: 0x04000E19 RID: 3609
		public static int wf95 = 0;

		// Token: 0x04000E1A RID: 3610
		public static int wf90 = 0;

		// Token: 0x04000E1B RID: 3611
		public static int wf85 = 0;

		// Token: 0x04000E1C RID: 3612
		public static int wf80 = 0;

		// Token: 0x04000E1D RID: 3613
		public static int wf78 = 0;

		// Token: 0x04000E1E RID: 3614
		public static int wf76 = 0;

		// Token: 0x04000E1F RID: 3615
		public static int wf74 = 0;

		// Token: 0x04000E20 RID: 3616
		public static int wf72 = 0;

		// Token: 0x04000E21 RID: 3617
		public static int wf70 = 0;

		// Token: 0x04000E22 RID: 3618
		public static int wf68 = 0;

		// Token: 0x04000E23 RID: 3619
		public static int g25 = 0;

		// Token: 0x04000E24 RID: 3620
		public static int g24 = 0;

		// Token: 0x04000E25 RID: 3621
		public static int g23 = 0;

		// Token: 0x04000E26 RID: 3622
		public static int g22 = 0;

		// Token: 0x04000E27 RID: 3623
		public static int g21 = 0;

		// Token: 0x04000E28 RID: 3624
		public static int g20 = 0;

		// Token: 0x04000E29 RID: 3625
		public static int f15 = 0;

		// Token: 0x04000E2A RID: 3626
		public static int f14 = 0;

		// Token: 0x04000E2B RID: 3627
		public static int f13 = 0;

		// Token: 0x04000E2C RID: 3628
		public static int f12 = 0;

		// Token: 0x04000E2D RID: 3629
		public static int f11 = 0;

		// Token: 0x04000E2E RID: 3630
		public static int f10 = 0;

		// Token: 0x04000E2F RID: 3631
		public static int TieuThu_ThietBi = 0;

		// Token: 0x04000E30 RID: 3632
		public static int SoLuong_CapNhat_ThietBi = 0;

		// Token: 0x04000E31 RID: 3633
		public static int VatPhamThuong_MonChienID = 0;

		// Token: 0x04000E32 RID: 3634
		public static int ChoTuLuyen_CoMoHayKhong = 0;

		// Token: 0x04000E33 RID: 3635
		public static int ChoTuLuyenMoRa_ID = 0;

		// Token: 0x04000E34 RID: 3636
		public static double PT_Full_KinhNghiemTangThem = 0.2;

		// Token: 0x04000E35 RID: 3637
		public static string LichTrinhXuatHienBOSS_NgauNhien = string.Empty;

		// Token: 0x04000E36 RID: 3638
		public static int CoMoKhoa_PhatHienCongKich_HayKhong = 0;

		// Token: 0x04000E37 RID: 3639
		public static int KhoaNguoi_SoLanTanCong_CaoNhat = 10;

		// Token: 0x04000E38 RID: 3640
		public static int KhoaNguoi_CongKich_KiemTraThaoTac = 0;

		// Token: 0x04000E39 RID: 3641
		public static int XemBoiToan_PhiTieuHao = 1;

		// Token: 0x04000E3A RID: 3642
		public static string ipaddress = Hasher.GetIP();

		// Token: 0x04000E3B RID: 3643
		public static Dictionary<int, X_Che_Tac_Vat_Pham_Loai> CheTacVatPhamDanhSach = new Dictionary<int, X_Che_Tac_Vat_Pham_Loai>();

		// Token: 0x04000E3C RID: 3644
		public static Dictionary<int, X_Che_Duoc_Vat_Pham_Loai> CheDuocVatPhamDanhSach = new Dictionary<int, X_Che_Duoc_Vat_Pham_Loai>();

		// Token: 0x04000E3D RID: 3645
		public static string DangNhap_TruyenThuNoiDung = "欢迎进入[{0}]创新意20.0仿官，本服长久稳定，公Hoa公正，您值得信赖!";

		// Token: 0x04000E3E RID: 3646
		public static string Nguoi_GuiThu = "创新意江湖";

		// Token: 0x04000E3F RID: 3647
		public static AtServerConnect ycServerConnect;

		// Token: 0x04000E40 RID: 3648
		public static string CongHienCash_Lenh;

		// Token: 0x04000E41 RID: 3649
		public static string[] BangHang1PhanThuong_DanhHieu;

		// Token: 0x04000E42 RID: 3650
		public static string[] BangHang2PhanThuong_DanhHieu;

		// Token: 0x04000E43 RID: 3651
		public static string[] BangHang3PhanThuong_DanhHieu;

		// Token: 0x04000E44 RID: 3652
		public static string[] HoaHongHang1GiaiThuong;

		// Token: 0x04000E45 RID: 3653
		public static string[] HoaHongHang2GiaiThuong;

		// Token: 0x04000E46 RID: 3654
		public static string[] HoaHongHang3GiaiThuong;

		// Token: 0x04000E47 RID: 3655
		public static string[] HoaHongHang4GiaiThuong;

		// Token: 0x04000E48 RID: 3656
		public static string[] HoaHongHang5GiaiThuong;

		// Token: 0x04000E49 RID: 3657
		public static string PartitionNumber;

		// Token: 0x04000E4A RID: 3658
		public static CongThanhClass CongThanhChien;

		// Token: 0x04000E4B RID: 3659
		public static object MatDatVatPham_Lock;

		// Token: 0x04000E4C RID: 3660
		public static object MoRuong_Lock;

		// Token: 0x04000E4D RID: 3661
		public static Dictionary<int, double> lever;

		// Token: 0x04000E4E RID: 3662
		public static Dictionary<int, double> Guild_lever;

		// Token: 0x04000E4F RID: 3663
		public static Dictionary<int, double> Wxlever;

		// Token: 0x04000E50 RID: 3664
		public static Dictionary<int, X_Thong_Cao_Loai> ThongBao;

		// Token: 0x04000E51 RID: 3665
		public static Dictionary<int, X_Dang_Cap_Ban_Thuong_Loai> DangCapBanThuong;

		// Token: 0x04000E52 RID: 3666
		public static Dictionary<int, X_Khi_Cong_Tang_Them_Thuoc_Tinh> KhiCongTangThem;

		// Token: 0x04000E53 RID: 3667
		public static Dictionary<int, X_Trao_Doi_Vat_Pham_Loai> VatPhamTraoDoi;

		// Token: 0x04000E54 RID: 3668
		public static ThreadSafeDictionary<long, X_Mat_Dat_Vat_Pham_Loai> ItmeTeM;

		// Token: 0x04000E55 RID: 3669
		public static Dictionary<int, MonSterClss> MonSter;

		// Token: 0x04000E56 RID: 3670
		public static Dictionary<int, ItmeClass> Itme;

		// Token: 0x04000E57 RID: 3671
		public static List<ItmeClass> GroupItem;

		// Token: 0x04000E58 RID: 3672
		public static Dictionary<int, X_Vo_Cong_Loai> TBL_KONGFU;

		// Token: 0x04000E59 RID: 3673
		public static Dictionary<int, X_To_Doi_Class> WPT;

		// Token: 0x04000E5A RID: 3674
		public static Dictionary<int, BbgSellClass> BachBaoCac_SoLieu;

		// Token: 0x04000E5B RID: 3675
		public static X_Bang_Phai_Chien_HuyetChien HuyetChien;

		// Token: 0x04000E5C RID: 3676
		public static X_Bang_Phai_Chien_MonChien BangChien;

		// Token: 0x04000E5D RID: 3677
		public static List<ShopClass> Shop;

		// Token: 0x04000E5E RID: 3678
		public static List<X_Kiem_Tra_Vat_Pham_Loai> VatPhamKiemTra;

		// Token: 0x04000E5F RID: 3679
		public static List<KillClass> Kill;

		// Token: 0x04000E60 RID: 3680
		public static List<DropClass> Drop;

		// Token: 0x04000E61 RID: 3681
		public static List<DropClass> Drop_GS;

		// Token: 0x04000E62 RID: 3682
		public static List<DropClass> BossDrop;

		// Token: 0x04000E63 RID: 3683
		public static List<OpenClass> Open;

		// Token: 0x04000E64 RID: 3684
		public static List<MoveClass> Mover;

		// Token: 0x04000E65 RID: 3685
		public static List<X_Toa_Do_Class> DiDong;

		// Token: 0x04000E66 RID: 3686
		public static List<ItemSellClass> Set_SoLieu;

		// Token: 0x04000E67 RID: 3687
		public static EventClass eve;

		// Token: 0x04000E68 RID: 3688
		public static EventClassNew tlcmoi;

		// Token: 0x04000E69 RID: 3689
		public static X_Tien_Ma_Chien_Tuan_Hoan_Thong_Cao TienMaChienThongBao;

		// Token: 0x04000E6A RID: 3690
		public static string TheLucChien_ThuongThuocTinh;

		// Token: 0x04000E6B RID: 3691
		public static string TheLucChien_ThuongVatPham;

		// Token: 0x04000E6C RID: 3692
		public static ThreadSafeDictionary<int, Players> allPVPChars;

		// Token: 0x04000E6D RID: 3693
		public static List<X_Toa_Do_Class> KhuTapLuyenPK;

		// Token: 0x04000E6E RID: 3694
		public static List<X_Toa_Do_Class> TheLucChien_KhuVuc;

		// Token: 0x04000E6F RID: 3695
		public static List<X_Toa_Do_Class> BangChien_KhuVuc;

		// Token: 0x04000E70 RID: 3696
		public static EvePVPClass EVEPVP;

		// Token: 0x04000E71 RID: 3697
		public static List<int> BOSSListTime;

		// Token: 0x04000E72 RID: 3698
		public static int Log;

		// Token: 0x04000E73 RID: 3699
		public static int VerifyServerLog;

		// Token: 0x04000E74 RID: 3700
		public static int jllog;

		// Token: 0x04000E75 RID: 3701
		public static ScriptClass ScriptClass;

		// Token: 0x04000E76 RID: 3702
		public static Connect conn;

		// Token: 0x04000E77 RID: 3703
		public static int MoiLan_TieuHaoSoLuong;

		// Token: 0x04000E78 RID: 3704
		public static int MoiLanTaiTao_TieuHaoThietLap;

		// Token: 0x04000E79 RID: 3705
		public static int DanhThuong_KhoangCach_ThoiGian = 1000;

		// Token: 0x04000E7A RID: 3706
		public static double CuongHoa1TyLe_HopThanh = 100.0;

		// Token: 0x04000E7B RID: 3707
		public static double CuongHoa2TyLe_HopThanh = 90.0;

		// Token: 0x04000E7C RID: 3708
		public static double CuongHoa3TyLe_HopThanh = 80.0;

		// Token: 0x04000E7D RID: 3709
		public static double CuongHoa4TyLe_HopThanh = 70.0;

		// Token: 0x04000E7E RID: 3710
		public static double CuongHoa5TyLe_HopThanh = 60.0;

		// Token: 0x04000E7F RID: 3711
		public static double CuongHoa6TyLe_HopThanh = 50.0;

		// Token: 0x04000E80 RID: 3712
		public static double CuongHoa7TyLe_HopThanh = 40.0;

		// Token: 0x04000E81 RID: 3713
		public static double CuongHoa8TyLe_HopThanh = 30.0;

		// Token: 0x04000E82 RID: 3714
		public static double CuongHoa9TyLe_HopThanh = 20.0;

		// Token: 0x04000E83 RID: 3715
		public static double CuongHoa10TyLe_HopThanh = 10.0;

		// Token: 0x04000E84 RID: 3716
		public static double CuongHoa11TyLe_HopThanh = 5.0;

		// Token: 0x04000E85 RID: 3717
		public static double CuongHoa12TyLe_HopThanh = 5.0;

		// Token: 0x04000E86 RID: 3718
		public static double CuongHoa13TyLe_HopThanh = 5.0;

		// Token: 0x04000E87 RID: 3719
		public static double CuongHoa14TyLe_HopThanh = 5.0;

		// Token: 0x04000E88 RID: 3720
		public static double CuongHoa15TyLe_HopThanh = 5.0;

		// Token: 0x04000E89 RID: 3721
		public static double ToiCaoLayNgoc_Manh11 = 0.0;

		// Token: 0x04000E8A RID: 3722
		public static double ToiCaoLayNgoc_Manh12 = 0.0;

		// Token: 0x04000E8B RID: 3723
		public static double ToiCaoLayNgoc_Manh13 = 0.0;

		// Token: 0x04000E8C RID: 3724
		public static double ToiCaoLayNgoc_Manh14 = 0.0;

		// Token: 0x04000E8D RID: 3725
		public static double ToiCaoLayNgoc_Manh15 = 0.0;

		// Token: 0x04000E8E RID: 3726
		public static string[] ToiCaoPhanThuong_DanhHieu;

		// Token: 0x04000E8F RID: 3727
		public static string[] VoSongPhanThuong_DanhHieu;

		// Token: 0x04000E90 RID: 3728
		public static string[] ThongTriPhanThuong_DanhHieu;

		// Token: 0x04000E91 RID: 3729
		public static string[] AnhHungPhanThuong_DanhHieu;

		// Token: 0x04000E92 RID: 3730
		public static string[] HaoKietPhanThuong_DanhHieu;

		// Token: 0x04000E93 RID: 3731
		public static int VuKhi8GiaiDoan_TangThemCongKich = 0;

		// Token: 0x04000E94 RID: 3732
		public static int VuKhi9GiaiDoan_TangThemCongKich = 0;

		// Token: 0x04000E95 RID: 3733
		public static int VuKhi10GiaiDoan_TangThemCongKich = 0;

		// Token: 0x04000E96 RID: 3734
		public static int VuKhi11GiaiDoan_TangThemCongKich = 0;

		// Token: 0x04000E97 RID: 3735
		public static int VuKhi12GiaiDoan_TangThemCongKich = 0;

		// Token: 0x04000E98 RID: 3736
		public static int VuKhi13GiaiDoan_TangThemCongKich = 0;

		// Token: 0x04000E99 RID: 3737
		public static int VuKhi14GiaiDoan_TangThemCongKich = 0;

		// Token: 0x04000E9A RID: 3738
		public static int VuKhi15GiaiDoan_TangThemCongKich = 0;

		// Token: 0x04000E9B RID: 3739
		public static int YPhuc8GiaiDoan_TangThemPhongNgu = 0;

		// Token: 0x04000E9C RID: 3740
		public static int YPhuc9GiaiDoan_TangThemPhongNgu = 0;

		// Token: 0x04000E9D RID: 3741
		public static int YPhuc10GiaiDoan_TangThemPhongNgu = 0;

		// Token: 0x04000E9E RID: 3742
		public static int YPhuc11GiaiDoan_TangThemPhongNgu = 0;

		// Token: 0x04000E9F RID: 3743
		public static int YPhuc12GiaiDoan_TangThemPhongNgu = 0;

		// Token: 0x04000EA0 RID: 3744
		public static int YPhuc13GiaiDoan_TangThemPhongNgu = 0;

		// Token: 0x04000EA1 RID: 3745
		public static int YPhuc14GiaiDoan_TangThemPhongNgu = 0;

		// Token: 0x04000EA2 RID: 3746
		public static int YPhuc15GiaiDoan_TangThemPhongNgu = 0;

		// Token: 0x04000EA3 RID: 3747
		public static int HoThu8GiaiDoan_TangThemPhongNgu = 0;

		// Token: 0x04000EA4 RID: 3748
		public static int HoThu9GiaiDoan_TangThemPhongNgu = 0;

		// Token: 0x04000EA5 RID: 3749
		public static int HoThu10GiaiDoan_TangThemPhongNgu = 0;

		// Token: 0x04000EA6 RID: 3750
		public static int HoThu11GiaiDoan_TangThemPhongNgu = 0;

		// Token: 0x04000EA7 RID: 3751
		public static int HoThu12GiaiDoan_TangThemPhongNgu = 0;

		// Token: 0x04000EA8 RID: 3752
		public static int HoThu13GiaiDoan_TangThemPhongNgu = 0;

		// Token: 0x04000EA9 RID: 3753
		public static int HoThu14GiaiDoan_TangThemPhongNgu = 0;

		// Token: 0x04000EAA RID: 3754
		public static int HoThu15GiaiDoan_TangThemPhongNgu = 0;

		// Token: 0x04000EAB RID: 3755
		public static int Giay8GiaiDoan_TangThemPhongNgu = 0;

		// Token: 0x04000EAC RID: 3756
		public static int Giay9GiaiDoan_TangThemPhongNgu = 0;

		// Token: 0x04000EAD RID: 3757
		public static int Giay10GiaiDoan_TangThemPhongNgu = 0;

		// Token: 0x04000EAE RID: 3758
		public static int Giay11GiaiDoan_TangThemPhongNgu = 0;

		// Token: 0x04000EAF RID: 3759
		public static int Giay12GiaiDoan_TangThemPhongNgu = 0;

		// Token: 0x04000EB0 RID: 3760
		public static int Giay13GiaiDoan_TangThemPhongNgu = 0;

		// Token: 0x04000EB1 RID: 3761
		public static int Giay14GiaiDoan_TangThemPhongNgu = 0;

		// Token: 0x04000EB2 RID: 3762
		public static int Giay15GiaiDoan_TangThemPhongNgu = 0;

		// Token: 0x04000EB3 RID: 3763
		public static int NoiGiap8GiaiDoan_TangThemPhongNgu = 0;

		// Token: 0x04000EB4 RID: 3764
		public static int NoiGiap9GiaiDoan_TangThemPhongNgu = 0;

		// Token: 0x04000EB5 RID: 3765
		public static int NoiGiap10GiaiDoan_TangThemPhongNgu = 0;

		// Token: 0x04000EB6 RID: 3766
		public static int NoiGiap11GiaiDoan_TangThemPhongNgu = 0;

		// Token: 0x04000EB7 RID: 3767
		public static int NoiGiap12GiaiDoan_TangThemPhongNgu = 0;

		// Token: 0x04000EB8 RID: 3768
		public static int NoiGiap13GiaiDoan_TangThemPhongNgu = 0;

		// Token: 0x04000EB9 RID: 3769
		public static int NoiGiap14GiaiDoan_TangThemPhongNgu = 0;

		// Token: 0x04000EBA RID: 3770
		public static int NoiGiap15GiaiDoan_TangThemPhongNgu = 0;

		// Token: 0x04000EBB RID: 3771
		public static List<int> List_Public_BuffID = new List<int>();

		// Token: 0x04000EBC RID: 3772
		public static List<int> List_Private_BuffID = new List<int>();

		// Token: 0x04000EBD RID: 3773
		public static string Tool_AddItem_Images_Path = "";

		// Token: 0x04000EBE RID: 3774
		public static int Show_Packet_Number = 0;

		// Token: 0x04000EBF RID: 3775
		public static string SetAdminCommand = "!setadmin11@@33";

		// Token: 0x04000EC0 RID: 3776
		public static int Pill_Merge_MaxTime = 24;

		// Token: 0x04000EC1 RID: 3777
		public static double VIP_Bonus_Lucky = 1.0;

		// Token: 0x04000EC2 RID: 3778
		public static double UpgradeItem_Rate_Control = 0.0;

		// Token: 0x04000EC3 RID: 3779
		public static double GameVersion = 20.0;

		// Token: 0x04000EC4 RID: 3780
		public static int AnnounceUpgradeLevel = 8;

		// Token: 0x04000EC5 RID: 3781
		public static int Fixbugngoc130 = 1;

		// Token: 0x04000EC6 RID: 3782
		public static int CuonghoaMatItem = 1;

		// Token: 0x04000EC7 RID: 3783
		public static int GietQuai_ChenhLech_CapDo_KiemSoat = 0;

		// Token: 0x04000EC8 RID: 3784
		public static string GioiHan_Bonus_GietQuai_VuotCap = "20,2";

		// Token: 0x04000EC9 RID: 3785
		public static string GioiHan_Loss_GietQuai_ThapCap = "20,5";

		// Token: 0x04000ECA RID: 3786
		public static int Server_TraiNghiem_BatTat = 0;

		// Token: 0x04000ECB RID: 3787
		public static string Server_TraiNghiem_QuaTang = "";

		// Token: 0x04000ECC RID: 3788
		public static string ThanNu_DiemVuongBao_KhongChe = "10,15,20";

		// Token: 0x04000ECD RID: 3789
		public static int ThanNu_DiemVuongBao_ThoiGian = 20000;

		// Token: 0x04000ECE RID: 3790
		public static int TanCong_TieuHao_MuiTen = 1;

		// Token: 0x04000ECF RID: 3791
		public static int Drop_New_Type_OnOff = 0;

		// Token: 0x04000ED0 RID: 3792
		public static string Set_Type_Drop_Rate = "";

		// Token: 0x04000ED1 RID: 3793
		public static int GetMissionFromScript = 0;

		// Token: 0x04000ED2 RID: 3794
		public static int Kick_Ninja_VatLyCongKichError = 0;

		// Token: 0x04000ED3 RID: 3795
		public static int NPC_Action_New = 0;

		// Token: 0x04000ED4 RID: 3796
		public static int BatTat_Doi_Gold_Cash = 0;

		// Token: 0x04000ED5 RID: 3797
		public static long SoLuongGold_DoiLay_1Cash = 1000000L;

		// Token: 0x04000ED6 RID: 3798
		public static string Lenh_Doi_GoldLayCash = "!doipoint";

		// Token: 0x04000ED7 RID: 3799
		public static int DoiGold_SangCash_Khoa = 1;

		// Token: 0x04000ED8 RID: 3800
		public static long GioiHan1LanDoiCash = 2000000000L;

		// Token: 0x04000ED9 RID: 3801
		public static int BatTat_Doi_GoldSangKNB = 0;

		// Token: 0x04000EDA RID: 3802
		public static long SoLuongGold_DoiLay_1KNB = 1000000000L;

		// Token: 0x04000EDB RID: 3803
		public static int GioiHan_KNB_1LanDoi = 100;

		// Token: 0x04000EDC RID: 3804
		public static string Lenh_Doi_GoldSangKNB = "";

		// Token: 0x04000EDD RID: 3805
		public static string Lenh_Mua_ShopKNB = "";

		// Token: 0x04000EDE RID: 3806
		public static int KimNguyenBao_ID = 0;

		// Token: 0x04000EDF RID: 3807
		public static string CuongHoaRandomRate = "";

		// Token: 0x04000EE0 RID: 3808
		public static string CuongHoaSuccessRate = "";

		// Token: 0x04000EE1 RID: 3809
		public static string CuongHoa1_3ControlRate = "";

		// Token: 0x04000EE2 RID: 3810
		public static string CuongHoa1_3RandomRate = "";

		// Token: 0x04000EE3 RID: 3811
		public static string HopThanhRandomRate = "";

		// Token: 0x04000EE4 RID: 3812
		public static string HopThanhSuccessRate = "";

		// Token: 0x04000EE5 RID: 3813
		public static string HopThanh_TLD_RandomRate = "";

		// Token: 0x04000EE6 RID: 3814
		public static string HopThanh_TLD_SuccessRate = "";

		// Token: 0x04000EE7 RID: 3815
		public static string ThuocTinhRandomRate = "";

		// Token: 0x04000EE8 RID: 3816
		public static string ThuocTinhSuccessRate = "";

		// Token: 0x04000EE9 RID: 3817
		public static string ThuocTinh1_3ControlRate = "";

		// Token: 0x04000EEA RID: 3818
		public static string ThuocTinh1_3RandomRate = "";

		// Token: 0x04000EEB RID: 3819
		public static string HaCapRandomRate = "";

		// Token: 0x04000EEC RID: 3820
		public static string HaCapSuccessRate = "";

		// Token: 0x04000EED RID: 3821
		public static int HaCap_Level_Max = 10;

		// Token: 0x04000EEE RID: 3822
		public static string TrungCapRandomRate = "";

		// Token: 0x04000EEF RID: 3823
		public static string TrungCapSuccessRate = "";

		// Token: 0x04000EF0 RID: 3824
		public static string AoChoangRandomRate = "";

		// Token: 0x04000EF1 RID: 3825
		public static string AoChoangSuccessRate = "";

		// Token: 0x04000EF2 RID: 3826
		public static int AoChoangCuongHoa_TieuHao_LoaiHinh = 0;

		// Token: 0x04000EF3 RID: 3827
		public static int AoChoangCuongHoa_TieuHao_SoLuong = 1000000;

		// Token: 0x04000EF4 RID: 3828
		public static int PhanGiaiAoChoang_TieuHao_LoaiHinh = 0;

		// Token: 0x04000EF5 RID: 3829
		public static int PhanGiaiAoChoang_TieuHao_SoLuong = 1000000;

		// Token: 0x04000EF6 RID: 3830
		public static int ChuyenCHAoChoang_TieuHao_LoaiHinh = 0;

		// Token: 0x04000EF7 RID: 3831
		public static int ChuyenCHAoChoang_TieuHao_SoLuong = 1000000;

		// Token: 0x04000EF8 RID: 3832
		public static string CuongHoa_HeavenPetRandomRate = "";

		// Token: 0x04000EF9 RID: 3833
		public static string CuongHoa_HeavenPetSuccessRate = "";

		// Token: 0x04000EFA RID: 3834
		public static string TienHoa_HeavenPetRandomRate = "";

		// Token: 0x04000EFB RID: 3835
		public static string TienHoa_HeavenPetSuccessRate = "";

		// Token: 0x04000EFC RID: 3836
		public static int TienHoa_HeavenPet_CungLoaiTangThemRate = 0;

		// Token: 0x04000EFD RID: 3837
		public static string ApHeavenPet_ControlRate = "";

		// Token: 0x04000EFE RID: 3838
		public static string CuongHoa_TrangSucRandomRate = "";

		// Token: 0x04000EFF RID: 3839
		public static string CuongHoa_TrangSucSuccessRate = "";

		// Token: 0x04000F00 RID: 3840
		public static string NangCap_PhamChatTrangBi_RandomRate = "";

		// Token: 0x04000F01 RID: 3841
		public static string NangCap_PhamChatTrangBi_KhaTotRate = "";

		// Token: 0x04000F02 RID: 3842
		public static string NangCap_PhamChatTrangBi_CaoCapRate = "";

		// Token: 0x04000F03 RID: 3843
		public static string NangCap_PhamChatTrangSuc_KhaTotRate = "";

		// Token: 0x04000F04 RID: 3844
		public static string NangCap_PhamChatTrangSuc_CaoCapRate = "";

		// Token: 0x04000F05 RID: 3845
		public static string NangCap_ThanChau_RandomRate = "";

		// Token: 0x04000F06 RID: 3846
		public static string NangCap_ThanChau_SuccessRate = "";

		// Token: 0x04000F07 RID: 3847
		public static string ApNormalPet_ControlRate = "";

		// Token: 0x04000F08 RID: 3848
		public static int ShowRate_OpDo = 1;

		// Token: 0x04000F09 RID: 3849
		public static int GiamSat_Gold_ThayDoi = 1;

		// Token: 0x04000F0A RID: 3850
		public static string Get_VoCong_Debuff_RoiLoan = "6002101,6002102,6002104,6002106,6002201,6002203,6002204,6002205,6002206,6002301,6002303,6002304,6002305";

		// Token: 0x04000F0B RID: 3851
		public static string Set_CongHien_MoiCapDoBangPhai = "1,500;2,2000;3,5000;4,10000;5,15000;6,20000";

		// Token: 0x04000F0C RID: 3852
		public static string BanDo_GioiHan_DiChuyenToDoi = "";

		// Token: 0x04000F0D RID: 3853
		public static string BanDo_YeuCau_VatPhamPill = "";

		// Token: 0x04000F0E RID: 3854
		public static string KiemSoat_SoLuong_DropBoss = "6,10";

		// Token: 0x04000F0F RID: 3855
		public static string ServerName_SourceCode = "";

		// Token: 0x04000F10 RID: 3856
		public static int Show_Icon_VipMember = 0;

		// Token: 0x04000F11 RID: 3857
		public static int BatTat_KenhPK = 0;

		// Token: 0x04000F12 RID: 3858
		public static int LogSellAndBuy = 0;

		// Token: 0x04000F13 RID: 3859
		public static double ExpPartyBonus = 0.0;

		// Token: 0x04000F14 RID: 3860
		public static double GoldPartyBonus = 0.0;

		// Token: 0x04000F15 RID: 3861
		public static double DropPartyBonus = 0.0;

		// Token: 0x04000F16 RID: 3862
		public static int Range_Quai_TruyDuoi = 100;

		// Token: 0x04000F17 RID: 3863
		public static int Range_Quai_ChuDongTanCong = 80;

		// Token: 0x04000F18 RID: 3864
		public static int CashDenBu_MoiNgay = 1000;

		// Token: 0x04000F19 RID: 3865
		public static int BatTat_CuaHangCaNhan = 0;

		// Token: 0x04000F1A RID: 3866
		public static double NoKhiPK_HeSo = 2.0;

		// Token: 0x04000F1B RID: 3867
		public static int GioiHan_Phut_NhanExpOffline = 600;

		// Token: 0x04000F1C RID: 3868
		public static int IP_Bonus_CheckingType = 0;

		// Token: 0x04000F1D RID: 3869
		public static int ItemTayLuyenThanChau1 = 0;

		// Token: 0x04000F1E RID: 3870
		public static int ItemTayLuyenThanChau2 = 0;

		// Token: 0x04000F1F RID: 3871
		public static int ItemTayLuyenThanChau3 = 0;

		// Token: 0x04000F20 RID: 3872
		public static int ItemTayLuyenThanChau4 = 0;

		// Token: 0x04000F21 RID: 3873
		public static int VatPham_ThanhToan_ShopEvent = -1;

		// Token: 0x04000F22 RID: 3874
		public static string Lenh_MuaVatPham_ShopEvent = "!shopevent";

		// Token: 0x04000F23 RID: 3875
		public static int GioiHanThoiGian_OpenTrigger = 200;

		// Token: 0x04000F24 RID: 3876
		public static int Kick_Member_OpenTrigger_OverTime = 1;

		// Token: 0x04000F25 RID: 3877
		public static int Pill_System_New = 1;

		// Token: 0x04000F26 RID: 3878
		public static string Pill_KhongTheXoa = "";

		// Token: 0x04000F27 RID: 3879
		public static string ThoiGian_GioiHan_KinhNghiem = "20h00";

		// Token: 0x04000F28 RID: 3880
		public static int GioiHan_KinhNghiem_KeoDai = 30;

		// Token: 0x04000F29 RID: 3881
		public static int GioiHan_KinhNghiem_TyLe = 80;

		// Token: 0x04000F2A RID: 3882
		public static int GioiHan_KinhNghiem_TuLevel = 0;

		// Token: 0x04000F2B RID: 3883
		public static int TLC_System_New = 1;

		// Token: 0x04000F2C RID: 3884
		public static int VatPhamTienHoaPet_ID = 0;

		// Token: 0x04000F2D RID: 3885
		public static string LenhTienHoaPet = "";

		// Token: 0x04000F2E RID: 3886
		public static string LenhDuocDung_KhiGiaoDich = "";

		// Token: 0x04000F2F RID: 3887
		public static int AutoTbBaotri = 1;

		// Token: 0x04000F30 RID: 3888
		public static string TextTbBaotri = "";

		// Token: 0x04000F31 RID: 3889
		public static int ChatAllServer_OnOff = 0;

		// Token: 0x04000F32 RID: 3890
		public static int GioiHanKhiCongDiemSo = 100;

		// Token: 0x04000F33 RID: 3891
		public static int Cam_GiaoDich = 0;

		// Token: 0x04000F34 RID: 3892
		public static int GioiHanCapTrungSinh = 0;

		// Token: 0x04000F35 RID: 3893
		public static int BatTatHieuUngKyDuyen = 1;

		// Token: 0x04000F36 RID: 3894
		public static int BatTatChuyenKenh = 1;

		// Token: 0x04000F37 RID: 3895
		public static int SendCashCoDoiSoat = 1;

		// Token: 0x04000F38 RID: 3896
		public static int SuDungMST_ThoiGianCho = 2000;

		// Token: 0x04000F39 RID: 3897
		public static int GioiHanCapDo_GietQuai = 20;

		// Token: 0x04000F3A RID: 3898
		public static int GioiHanThoiGian_SuDungKepSkill = 500;

		// Token: 0x04000F3B RID: 3899
		public static double DieuChinh_HieuQua_ULPT = 0.5;

		// Token: 0x04000F3C RID: 3900
		public static string ConfigHieuUngSauLung = "";

		// Token: 0x04000F3D RID: 3901
		public static string ThanNu_CoDocGiaiTru_BuffID = "";

		// Token: 0x04000F3E RID: 3902
		public static string ThietLap_DiemThienPhu_MoiCapTrungSinh = "";

		// Token: 0x04000F3F RID: 3903
		public static int ThietLap_DiemThienPhu_MoiCapDo = 0;

		// Token: 0x04000F40 RID: 3904
		public static string ThietLap_TieuHao_MoiCapThienPhu = "";

		// Token: 0x04000F41 RID: 3905
		public static int ThienPhu_TangCongLuc_MoiCap = 0;

		// Token: 0x04000F42 RID: 3906
		public static int ThienPhu_TangPhongThu_MoiCap = 0;

		// Token: 0x04000F43 RID: 3907
		public static int ThienPhu_TangCLVC_MoiCap = 0;

		// Token: 0x04000F44 RID: 3908
		public static int ThienPhu_TangULPT_MoiCap = 0;

		// Token: 0x04000F45 RID: 3909
		public static int ThienPhu_TangSinhMenh_MoiCap = 0;

		// Token: 0x04000F46 RID: 3910
		public static int ThienPhu_TangNoiCong_MoiCap = 0;

		// Token: 0x04000F47 RID: 3911
		public static int ThienPhu_TangNeTranh_MoiCap = 0;

		// Token: 0x04000F48 RID: 3912
		public static int ThienPhu_TangChinhXac_MoiCap = 0;

		// Token: 0x04000F49 RID: 3913
		public static int Set_Exp_New = 0;

		// Token: 0x04000F4A RID: 3914
		public static int TreoMayOnlineBanThuong_OnOff = 0;

		// Token: 0x04000F4B RID: 3915
		public static int TreoMayOnlineBanThuong_VoHuan = 10;

		// Token: 0x04000F4C RID: 3916
		public static int TreoMayOnlineBanThuong_ThoiGian = 30;

		// Token: 0x04000F4D RID: 3917
		public static int TreoShopBanHang_GoldCash = 0;

		// Token: 0x04000F4E RID: 3918
		public static int KhongCho_KyGui_VatPhamSoLuong = 0;

		// Token: 0x04000F4F RID: 3919
		public static int KhongCho_KyGui_VatPhamKhoa = 0;

		// Token: 0x04000F50 RID: 3920
		public static int UseSystem_BossDropNew = 0;

		// Token: 0x04000F51 RID: 3921
		public static string CaiDat_NgayX2_DinhKy = "";

		// Token: 0x04000F52 RID: 3922
		public static int VatPham_X2_DinhKy = 1000000921;

		// Token: 0x04000F53 RID: 3923
		public static int BatTat_TrieuHoi_Boss = 0;

		// Token: 0x04000F54 RID: 3924
		public static int QuyenSu_TroiChan_ThoiGian = 500;

		// Token: 0x04000F55 RID: 3925
		public static int QuyenSu_TroiChan_Cooldown = 5000;

		// Token: 0x04000F56 RID: 3926
		public static int PKTuVong_VeThanh_BatTat = 0;

		// Token: 0x04000F57 RID: 3927
		public static int Range_Party_NhanDuocExp = 700;

		// Token: 0x04000F58 RID: 3928
		public static int Range_DaiPhu_BuffParty = 400;

		// Token: 0x04000F59 RID: 3929
		public static string Lenh_XoaIP_ChoMember = "!clearip";

		// Token: 0x04000F5A RID: 3930
		public static double ThamSo_TyLeChinhXac_TheoLevel = 1.0;

		// Token: 0x04000F5B RID: 3931
		public static int SuDung_CashKhoa_TrongCashShop = 0;

		// Token: 0x04000F5C RID: 3932
		public static int GiamDoBen_TranBiVH_OnOff = 1;

		// Token: 0x04000F5D RID: 3933
		public static string TuVong_TroVeHuyenBot_MapID = "";

		// Token: 0x04000F5E RID: 3934
		public static int ThoiGian_GioiHan_PhysicalAttack = 800;

		// Token: 0x04000F5F RID: 3935
		public static int SuDung_SeriID_TangDan = 0;

		// Token: 0x04000F60 RID: 3936
		public static int GioiHan_Level_DangNhapVaoKenh = 0;

		// Token: 0x04000F61 RID: 3937
		public static string GioiHan_CapTrungSinh_DangNhapVaoKenh = "";

		// Token: 0x04000F62 RID: 3938
		public static int SuDung_HeThong_ProcedureMoi = 0;

		// Token: 0x04000F63 RID: 3939
		public static int NguyenLieu_NangCapDoChan_130 = 1008001461;

		// Token: 0x04000F64 RID: 3940
		public static int NguyenLieu_NangCapDoChan_140 = 1008001461;

		// Token: 0x04000F65 RID: 3941
		public static int NguyenLieu_NangCapDoChan_150 = 1008001461;
        public static int NguyenLieu_NangCapDoChan_160 = 1008001461;


        // Token: 0x04000F66 RID: 3942
        public static string TyLe_NangCapDoChan = "";

		// Token: 0x04000F67 RID: 3943
		public static int ChoPhep_NangCapDoChan_VoHuan = 0;

		// Token: 0x04000F68 RID: 3944
		public static int Time_SuDung_VanCong = 10000;

		// Token: 0x04000F69 RID: 3945
		public static int ShopTuXa_NPC_ID = 78;

		// Token: 0x04000F6A RID: 3946
		public static int ShopTuXa_YeuCau_VipLevel = 0;

		// Token: 0x04000F6B RID: 3947
		public static int CheckIn_VIP_ItemId = 1008002108;

		// Token: 0x04000F6C RID: 3948
		public static int CuongHoaTren15_VatPhamID = 1008001906;

		// Token: 0x04000F6D RID: 3949
		public static string ThietLap_LuongMauSamSieuThi_DatLai = "";

		// Token: 0x04000F6E RID: 3950
		public static int TheCashThang_ItemID = 0;

		// Token: 0x04000F6F RID: 3951
		public static int TheCashThang_SoLuongCashNhanMoiNgay = 500;

		// Token: 0x04000F70 RID: 3952
		public static int ClearOptions_Pet_ItemId = 0;

		// Token: 0x04000F71 RID: 3953
		public static string BanDo_CamSuDung_ThoLinhPhu = "";

		// Token: 0x04000F72 RID: 3954
		public static string BanDo_CamSuDung_PhuToDoi = "";

		// Token: 0x04000F73 RID: 3955
		public static string BanDo_CamSuDung_PhuBangPhai = "";

		// Token: 0x04000F74 RID: 3956
		public static string BanDo_CamSuDung_NhanKetHon = "";

		// Token: 0x04000F75 RID: 3957
		public static string BanDo_KhongDuocPhep_DiChuyen = "";

		// Token: 0x04000F76 RID: 3958
		public static string GioiHan_LopNhanVat_KhongDuocKhoiTao = "";

		// Token: 0x04000F77 RID: 3959
		public static int CamGiaoDichGold = 0;

		// Token: 0x04000F78 RID: 3960
		public static int BatTat_HienThiBuffSuDo = 1;

		// Token: 0x04000F79 RID: 3961
		public static int Reset_VoHuan_NhanDuoc_MoiNgay = 10000;

		// Token: 0x04000F7A RID: 3962
		public static int Reset_VoHuan_MatDi_MoiNgay = 5000;

		// Token: 0x04000F7B RID: 3963
		public static int ThemVao_DiemThanLuc_KhiDungLenhThangChuc = 5;

		// Token: 0x04000F7C RID: 3964
		public static string ThietLap_TyLe_HieuQuaThuocTinh_VuKhi = "1,1,1,1,1,1";

		// Token: 0x04000F7D RID: 3965
		public static string ThietLap_TyLe_KhacCheThuocTinh_TrangBi = "0.5,0.5,0.5,0.5,0.5,0.5";

		// Token: 0x04000F7E RID: 3966
		public static int ApDung_SucManhHeavenPet_LenQuai_Moi = 0;

		// Token: 0x04000F7F RID: 3967
		public static double HeSo_SucManhHeavenPet_KhiTanCongVatLy = 1.0;

		// Token: 0x04000F80 RID: 3968
		public static int ThuPhi_GiaoDich_TreoShop = 0;

		// Token: 0x04000F81 RID: 3969
		public static int ThuNghiem_AutoOffline = 0;

		// Token: 0x04000F82 RID: 3970
		public static int SuDung_HeThong_ThuocTinhHieuUngBatLoi = 0;

		// Token: 0x04000F83 RID: 3971
		public static long ExpToiDaNhanDuoc = 2000000000L;

		// Token: 0x04000F84 RID: 3972
		public static double BonusExpTreoMayOffline = 2.0;

		// Token: 0x04000F85 RID: 3973
		public static int GioiHan_CapTrungSinh_KhiPK = 0;

		// Token: 0x04000F86 RID: 3974
		public static int VatPhamHuyNhiemVuDaTau = 0;

		// Token: 0x04000F87 RID: 3975
		public static int SuDung_HeThongTuLinh = 0;

		// Token: 0x04000F88 RID: 3976
		public static double TyLe_Bonus_TuLinh = 0.0;

		// Token: 0x04000F89 RID: 3977
		public static int BatTat_LogChangeSkill = 0;

		// Token: 0x04000F8A RID: 3978
		public static string GioiHan_Drop_GietQuai_VuotCap = "10,2";

		// Token: 0x04000F8B RID: 3979
		public static string GioiHan_Drop_GietQuai_ThapCap = "20,5";

		// Token: 0x04000F8C RID: 3980
		public static double Check_TocDo_SatThuongDoiThu = 0.0;

		// Token: 0x04000F8D RID: 3981
		public static int Tyle_HapThuExp_NTC = 100;

		// Token: 0x04000F8E RID: 3982
		public static string Lenh_KyGui_Gold = "!kyguigold";

		// Token: 0x04000F8F RID: 3983
		public static string Lenh_KyGui_Cash = "!kyguicash";

		// Token: 0x04000F90 RID: 3984
		public static string Lenh_ThuHoiVatPhamKyGui = "!thuhoikygui";

		// Token: 0x04000F91 RID: 3985
		public static string Lenh_MuaShop_KyGui = "!muakygui";

		// Token: 0x04000F92 RID: 3986
		public static string Lenh_RutQuy_KyGui = "!rutquykygui";

		// Token: 0x04000F93 RID: 3987
		public static int KyGui_YeuCauVatPhamPID = 0;

		// Token: 0x04000F94 RID: 3988
		public static int Thue_RutQuy_KyGui = 10;

		// Token: 0x04000F95 RID: 3989
		public static int ChoPhepTruyenSkillChoDeTu = 0;

		// Token: 0x04000F96 RID: 3990
		public static int ThuPhi_SuDung_ThoLinhPhu = 0;

		// Token: 0x04000F97 RID: 3991
		public static int ThuPhi_SuDung_TLP_Type = 0;

		// Token: 0x04000F98 RID: 3992
		public static int KhoaDebuffAoe_Ninja = 1;

		// Token: 0x04000F99 RID: 3993
		public static int SuDung_HeThong_TangHoaMoi = 0;

		// Token: 0x04000F9A RID: 3994
		public static Dictionary<int, int> List_Pill_TangHoaNew = new Dictionary<int, int>();

		// Token: 0x04000F9B RID: 3995
		public static List<int> List_UpgradeStone_StoneID = new List<int>();

		// Token: 0x04000F9C RID: 3996
		public static List<int> List_UpgradeStone_NguyenLieuID = new List<int>();

        // Token: 0x04000F9D RID: 3997
        public static int ThoiGianApTrungHeaven_SoNgay = 0;
        public static int  ThoiGianApTrungHeaven_Gio = 0; // Số giờ
        public static int  ThoiGianApTrungHeaven_Phut = 1; // Số phút
        public static int  ThoiGianApTrungHeaven_Giay = 0; // Số giây
                                                        // Code mới: sử dụng TimeSpan để lưu trữ khoảng thời gian (ví dụ: 0 ngày 0 giờ 5 phút 0 giây)
                                                        //   public static TimeSpan ThoiGianApTrungHeaven = new TimeSpan(0, 0, 5, 0); // 5 phút
                                                        //// Giá trị mặc định
                                                        //   int gio = 0;
                                                        //   int phut = 5;
                                                        //   int giay = 0;


        // Token: 0x04000F9E RID: 3998
        public static string GameServerProtectKey1 = "";

		// Token: 0x04000F9F RID: 3999
		public static string GameServerProtectKey2 = "";

		// Token: 0x04000FA0 RID: 4000
		public static int BatTat_OnlineNhanCash = 0;

		// Token: 0x04000FA1 RID: 4001
		public static int OnlineNhanCash_Khoa = 0;

		// Token: 0x04000FA2 RID: 4002
		public static int OnlineNhanCash_SoLuong = 0;

		// Token: 0x04000FA3 RID: 4003
		public static int OnlineNhanCash_ThoiGian = 0;

		// Token: 0x04000FA4 RID: 4004
		public static int BatTat_HeThongDiemPK = 0;

		// Token: 0x04000FA5 RID: 4005
		public static int HeThongPk_VoHuan_DiemToiAc = 0;

		// Token: 0x04000FA6 RID: 4006
		public static int DiemToiAc_GiamDi_KhiBiGiet = 50;

		// Token: 0x04000FA7 RID: 4007
		public static int DiemVoHuan_GiamDi_KhiBiGiet = 200;

		// Token: 0x04000FA8 RID: 4008
		public static int DiemVoHuan_NhanDuoc_KhiGietAcBa = 100;

		// Token: 0x04000FA9 RID: 4009
		public static int DiemToiAc_GiamDi_Moi10Phut = 200;

		// Token: 0x04000FAA RID: 4010
		public static int DiemToiAc_NhanThem_KhiPK_KhacTheLuc = 250;

		// Token: 0x04000FAB RID: 4011
		public static int DiemToiAc_NhanThem_KhiPK_CungTheLuc = 500;

		// Token: 0x04000FAC RID: 4012
		public static int BatTat_HeThongDiemPK_YGKing = 0;

		// Token: 0x04000FAD RID: 4013
		public static int YulgangKing_PK_NhanDuocVoHuan = 200;

		// Token: 0x04000FAE RID: 4014
		public static int YGKing_KhongCheTamThoi_PKGiaTangVH = 1;

		// Token: 0x04000FAF RID: 4015
		public static int VatPham_DoiCharID = 1008001467;

		// Token: 0x04000FB0 RID: 4016
		public static int ChoPhep_DoiVatPham_KhiDoiChar = 0;

		// Token: 0x04000FB1 RID: 4017
		public static int BatTat_RoiVatPham_Event = 0;

		// Token: 0x04000FB2 RID: 4018
		public static int Rate_RoiVatPham_Event = 10;

		// Token: 0x04000FB3 RID: 4019
		public static int RoiVatPham_EventID = 1000000311;

		// Token: 0x04000FB4 RID: 4020
		public static double ThamSo_Level_Quai = 0.1;

		// Token: 0x04000FB5 RID: 4021
		public static string GioiHanLevelQuai_RoiEvent = "1, 200";

		// Token: 0x04000FB6 RID: 4022
		public static int GioiHanChenhLechLevel_RoiEvent = 15;

		// Token: 0x04000FB7 RID: 4023
		public static int BatTat_HeThong_SuDo = 0;

		// Token: 0x04000FB8 RID: 4024
		public static string ThietLap_KinhNghiemSuDo = "1,50000;2,20000;3,10000;4,5000;5,2000";

		// Token: 0x04000FB9 RID: 4025
		public static string SuDo_Bac5_Bonus = "";

		// Token: 0x04000FBA RID: 4026
		public static string SuDo_Bac4_Bonus = "";

		// Token: 0x04000FBB RID: 4027
		public static string SuDo_Bac3_Bonus = "20,0,5,0,0,0";

		// Token: 0x04000FBC RID: 4028
		public static string SuDo_Bac2_Bonus = "20,0,0,5,0,0";

		// Token: 0x04000FBD RID: 4029
		public static string SuDo_Bac1_Bonus = "20,5,0,0,0,5";

		// Token: 0x04000FBE RID: 4030
		public static int SuDo_CungTheLuc = 0;

		// Token: 0x04000FBF RID: 4031
		public static int SuDo_ChenhLechLevel = 20;

		// Token: 0x04000FC0 RID: 4032
		public static int SuDo_Cung_LopNhanVat = 0;

		// Token: 0x04000FC1 RID: 4033
		public static int PhoBanHangMaOnOff = 1;

		// Token: 0x04000FC2 RID: 4034
		public static int EventHangMaProcess = 0;

		// Token: 0x04000FC3 RID: 4035
		public static int EventHangMa_MapID = 5601;

		// Token: 0x04000FC4 RID: 4036
		public static string EventHangMa_ToaDo_XY = "0,0";

		// Token: 0x04000FC5 RID: 4037
		public static EventHangMaClass EventHangMa = null;

		// Token: 0x04000FC6 RID: 4038
		public static string LenhThamGiaPBHangMa = "!thamgiahangma";

		// Token: 0x04000FC7 RID: 4039
		public static int SoLuongThanhVienPT_ThamGiaPBHM = 4;

		// Token: 0x04000FC8 RID: 4040
		public static int SoLuongToiDaThanhVien_ThamGiaPBHM = 8;

		// Token: 0x04000FC9 RID: 4041
		public static int VatPhamYeuCau_ThamGiaPBHM = 0;

		// Token: 0x04000FCA RID: 4042
		public static Dictionary<string, Players> List_Player_PBHM = new Dictionary<string, Players>();

		// Token: 0x04000FCB RID: 4043
		public static int ThanMaDaiChienOnOff = 0;

		// Token: 0x04000FCC RID: 4044
		public static int ThanMaDaiChienProcess = 0;

		// Token: 0x04000FCD RID: 4045
		public static ThanMaDaiChienEventClass PBThanMaDaiChien = null;

		// Token: 0x04000FCE RID: 4046
		public static string LenhThamGiaThanMaDaiChien = "!thanmadaichien";

		// Token: 0x04000FCF RID: 4047
		public static string ThanMaDaiChien_ThoiGianMoCua = "20h00";

		// Token: 0x04000FD0 RID: 4048
		public static string ThanMaDaiChien_MoCuaCacNgayTrongTuan = "Monday";

		// Token: 0x04000FD1 RID: 4049
		public static Dictionary<string, ThanMaDaiChienTopClass> List_Player_ThanMa = new Dictionary<string, ThanMaDaiChienTopClass>();

		// Token: 0x04000FD2 RID: 4050
		public static int TMDC_GioiHanTaiKhoan = 1;

		// Token: 0x04000FD3 RID: 4051
		public static int TrangPhucNam_Than_PID = 16900312;

		// Token: 0x04000FD4 RID: 4052
		public static int TrangPhucNu_Than_PID = 26900296;

		// Token: 0x04000FD5 RID: 4053
		public static int TrangPhucNam_Ma_PID = 16900320;

		// Token: 0x04000FD6 RID: 4054
		public static int TrangPhucNu_Ma_PID = 26900304;

		// Token: 0x04000FD7 RID: 4055
		public static int ThanMaDaiChien_TimeWait = 1;

		// Token: 0x04000FD8 RID: 4056
		public static int ThanMaDaiChien_TimePlay = 20;

		// Token: 0x04000FD9 RID: 4057
		public static int ThanMaDaiChien_TimeEnd = 5;

		// Token: 0x04000FDA RID: 4058
		public static int ThanMaDaiChien_WinerTeam = 0;

		// Token: 0x04000FDB RID: 4059
		public static int TMDC_DiemSo_CoBan = 20;

		// Token: 0x04000FDC RID: 4060
		public static int TMDC_DiemSo_ToiThieu = 1;

		// Token: 0x04000FDD RID: 4061
		public static int TMDC_DiemSo_ToiDa = 40;

		// Token: 0x04000FDE RID: 4062
		public static int TMDC_HeSo_DiemSo = 1;

		// Token: 0x04000FDF RID: 4063
		public static int TMDC_QuyDoiSatThuongTru = 0;

		// Token: 0x04000FE0 RID: 4064
		public static int TMDC_Than_CoQuan_Bac = 0;

		// Token: 0x04000FE1 RID: 4065
		public static int TMDC_Than_CoQuan_Nam = 0;

		// Token: 0x04000FE2 RID: 4066
		public static int TMDC_Than_CoQuan_Dong = 0;

		// Token: 0x04000FE3 RID: 4067
		public static int TMDC_Than_CoQuan_Tay = 0;

		// Token: 0x04000FE4 RID: 4068
		public static int TMDC_Ma_CoQuan_Bac = 0;

		// Token: 0x04000FE5 RID: 4069
		public static int TMDC_Ma_CoQuan_Nam = 0;

		// Token: 0x04000FE6 RID: 4070
		public static int TMDC_Ma_CoQuan_Dong = 0;

		// Token: 0x04000FE7 RID: 4071
		public static int TMDC_Ma_CoQuan_Tay = 0;

		// Token: 0x04000FE8 RID: 4072
		public static string PhongHoThanDien_Register = "";

		// Token: 0x04000FE9 RID: 4073
		public static double TyLeQuyDoi_CongHienSangTaiNguyenGuild = 1.0;

		// Token: 0x04000FEA RID: 4074
		public static double TyLeQuyDoi_CongHienSangDiemTichLuyGuild = 1.0;

		// Token: 0x04000FEB RID: 4075
		public static int PhongHoThanDienOnOff = 0;

		// Token: 0x04000FEC RID: 4076
		public static PhoBanPhongHoThanDienClass PBPhongHoThanDien = null;

		// Token: 0x04000FED RID: 4077
		public static int PhongHoThanDienProcess = 0;

		// Token: 0x04000FEE RID: 4078
		public static int PhongHoThanDien_TimeWait = 1;

		// Token: 0x04000FEF RID: 4079
		public static int PhongHoThanDien_TimePerRound = 2;

		// Token: 0x04000FF0 RID: 4080
		public static int PhongHoThanDien_TimeLastRound = 5;

		// Token: 0x04000FF1 RID: 4081
		public static int PhongHoThanDien_TimeEnd = 5;

		// Token: 0x04000FF2 RID: 4082
		public static int PhongHoThanDien_Round = 0;

		// Token: 0x04000FF3 RID: 4083
		public static string Set_TLC_KiemSoatDiemSo_TheoLevel;

		// Token: 0x04000FF4 RID: 4084
		public static int TheLucChien_KieuXepHang = 0;

		// Token: 0x04000FF5 RID: 4085
		public static string TheLucChien_ThoiGian_MoCua = "";

		// Token: 0x04000FF6 RID: 4086
		public static string TheLucChien_MoCua_CacNgayTrongTuan = "";

		// Token: 0x04000FF7 RID: 4087
		public static int TheLucChien_TongThoiGianChienDau = 15;

		// Token: 0x04000FF8 RID: 4088
		public static int TheLucChien_ThoiGianCho = 3;

		// Token: 0x04000FF9 RID: 4089
		public static int TheLucChien_ThoiGianDanhBoss = 10;

		// Token: 0x04000FFA RID: 4090
		public static int TheLucChien_NPC_DiemSo = 500;

		// Token: 0x04000FFB RID: 4091
		public static int TheLucChien_MapMoi = 0;

		// Token: 0x04000FFC RID: 4092
		public static int GioiHan_User_ThamGiaTLC = 2;

		// Token: 0x04000FFD RID: 4093
		public static int GioiHan_User_ThamGiaTLC_LoaiHinh = 1;

		// Token: 0x04000FFE RID: 4094
		public static int GioiHan_ThoiGian_ThamGiaTLC = 10;

		// Token: 0x04000FFF RID: 4095
		public static int TheLucChien_Boss_ID = 15137;

		// Token: 0x04001000 RID: 4096
		public static int TLC_KickAFK_ThoiGian_Second = 600;

		// Token: 0x04001001 RID: 4097
		public static int TLC_KickAFK_ChoPhepVaoLai = 0;

		// Token: 0x04001002 RID: 4098
		public static int TLC_Buff_HoTro = 0;

		// Token: 0x04001003 RID: 4099
		public static int TLC_Buff_HoTro_ATK = 500;

		// Token: 0x04001004 RID: 4100
		public static int TLC_Buff_HoTro_DEF = 300;

		// Token: 0x04001005 RID: 4101
		public static int TLC_Buff_HoTro_HP = 2000;

		// Token: 0x04001006 RID: 4102
		public static int TLC_GioiHanDiemSo_TheoDeadKill = 0;

		// Token: 0x04001007 RID: 4103
		public static int TLC_TuVong_TroVeKhuAnToan = 0;

		// Token: 0x04001008 RID: 4104
		public static int GetUserSessionID = 0;

		// Token: 0x04001009 RID: 4105
		public static string Bonus_SucManh_VoHuan1 = "5,5";

		// Token: 0x0400100A RID: 4106
		public static string Bonus_SucManh_VoHuan2 = "10,10";

		// Token: 0x0400100B RID: 4107
		public static string Bonus_SucManh_VoHuan3 = "10,10,50,50";

		// Token: 0x0400100C RID: 4108
		public static string Bonus_SucManh_VoHuan4 = "20,20,250,250";

		// Token: 0x0400100D RID: 4109
		public static string Bonus_SucManh_VoHuan5 = "30,30,500,500";

		// Token: 0x0400100E RID: 4110
		public static string Bonus_SucManh_VoHuan6 = "70,70,750,750";

		// Token: 0x0400100F RID: 4111
		public static string Bonus_SucManh_VoHuan7 = "120,120,1000,1000";

		// Token: 0x04001010 RID: 4112
		public static string Bonus_SucManh_VoHuan8 = "140,140,1200,1200,2";

		// Token: 0x04001011 RID: 4113
		public static string Bonus_SucManh_VoHuan9 = "210,210,1800,2100,2";

		// Token: 0x04001012 RID: 4114
		public static HonChienNMHClass HonChienEvent = null;

		// Token: 0x04001013 RID: 4115
		public static int HonChien_Process = 0;

		public static int GioiHan_logAccMac = 2;

		// Token: 0x04001014 RID: 4116
		public static string HonChien_ThoiGianMoCua = "";

		// Token: 0x04001015 RID: 4117
		public static string HonChien_MoCua_CacNgayTrongTuan = "";

		// Token: 0x04001016 RID: 4118
		public static int HonChien_TimeWait = 5;

		// Token: 0x04001017 RID: 4119
		public static int HonChien_TimePlay = 5;

		// Token: 0x04001018 RID: 4120
		public static int HonChien_TimeEnd = 5;

		// Token: 0x04001019 RID: 4121
		public static Dictionary<string, HonChienTopClass> List_PlayerHonChien = new Dictionary<string, HonChienTopClass>();

		// Token: 0x0400101A RID: 4122
		public static int HonChien_PhatQua_TrucTiep = 0;

		// Token: 0x0400101B RID: 4123
		public static Dictionary<int, RewardEventSettingClass> List_HonChienReward = new Dictionary<int, RewardEventSettingClass>();

		// Token: 0x0400101C RID: 4124
		public static int HonChien_GioiHanAccTheoPC = 0;

		// Token: 0x0400101D RID: 4125
		public static int HonChien_BanDoID = 1301;

		// Token: 0x0400101E RID: 4126
		public static WorldBossClass WorldBossEvent = null;

		// Token: 0x0400101F RID: 4127
		public static Dictionary<string, WorldBossTopClass> List_WorldBossTop = new Dictionary<string, WorldBossTopClass>();

		// Token: 0x04001020 RID: 4128
		public static int WorldBoss_Process = 0;

		// Token: 0x04001021 RID: 4129
		public static int WorldBoss_BossID = 15582;

		// Token: 0x04001022 RID: 4130
		public static int WorldBoss_MapID = 3101;

		// Token: 0x04001023 RID: 4131
		public static string WorldBoss_LastHitName = "";

		// Token: 0x04001024 RID: 4132
		public static int WorldBoss_BossStatus = 0;

		// Token: 0x04001025 RID: 4133
		public static string WorldBoss_ThoiGianMoCua = "";

		// Token: 0x04001026 RID: 4134
		public static string WorldBoss_MoCua_CacNgayTrongTuan = "";

		// Token: 0x04001027 RID: 4135
		public static int WorldBoss_TimeWait = 5;

		// Token: 0x04001028 RID: 4136
		public static int WorldBoss_TimePlay = 5;

		// Token: 0x04001029 RID: 4137
		public static int WorldBoss_TimeEnd = 5;

		// Token: 0x0400102A RID: 4138
		public static int WorldBoss_PhanThuong_LastHitPID = 1008000044;

		// Token: 0x0400102B RID: 4139
		public static int WorldBoss_TyLe_SatThuongTren1Diem = 10000;

		// Token: 0x0400102C RID: 4140
		public static int CTC_SuDung_HeThong_QuaTangMoi = 0;

		// Token: 0x0400102D RID: 4141
		public static string CTC_PhanThuong_ChiSo_ChoPheThang = "";

		// Token: 0x0400102E RID: 4142
		public static string CTC_PhanThuong_VatPham_ChoPheThang = "";

		// Token: 0x0400102F RID: 4143
		public static string CTC_PhanThuong_ChiSo_ChoPheThua = "";

		// Token: 0x04001030 RID: 4144
		public static string CTC_PhanThuong_VatPham_ChoPheThua = "";

		// Token: 0x04001031 RID: 4145
		public static string CTC_MoCua_CacNgayTrongTuan;

		// Token: 0x04001032 RID: 4146
		public static int HeThongDauGia_Loai = 0;

		// Token: 0x04001033 RID: 4147
		public static string HeThongDauGia_Lenh = "";

		// Token: 0x04001034 RID: 4148
		public static string HeThongDauGia_LenhHuy = "";

		// Token: 0x04001035 RID: 4149
		public static int HeThongDauGia_VatPhamPID = 0;

		// Token: 0x04001036 RID: 4150
		public static int HeThongDiemHoangKim_BatTat = 0;

		// Token: 0x04001037 RID: 4151
		public static int ThoiGian_NhanDiemHoangKim = 10;

		// Token: 0x04001038 RID: 4152
		public static int SoLuong_DiemHoangKimNhanDuoc = 10;

		// Token: 0x04001039 RID: 4153
		public static int VatPham_TrieuHoiThanNu_PID = 1008000509;

		// Token: 0x0400103A RID: 4154
		public static int ThoiGian_TrieuHoiThanNu = 3600;

		// Token: 0x0400103B RID: 4155
		public static int ThanNuHoTro_PhamViHieuQua = 500;

		// Token: 0x0400103C RID: 4156
		public static int AutoOffline_PillID = 0;

		// Token: 0x0400103D RID: 4157
		public static int AutoOffline_ReBuff_Effect = 0;

		// Token: 0x0400103E RID: 4158
		public static string BossMap_MoRaCacNgayTrongTuan = "allday";

		// Token: 0x0400103F RID: 4159
		public static string Random_BossMapByTime_Amount = "1,3";

		// Token: 0x04001040 RID: 4160
		public static Dictionary<int, RandomPositionClass> List_BossMapPosition = new Dictionary<int, RandomPositionClass>();

		// Token: 0x04001041 RID: 4161
		public static int HuyTacDungSafeMode = 0;

		// Token: 0x04001042 RID: 4162
		public static int HuyTacDungNHTGold = 0;

		// Token: 0x04001043 RID: 4163
		public static int DoVH_GiamDoBen_KhiDanhQuai = 0;

		// Token: 0x04001044 RID: 4164
		public static int Ninja_TocKich_TocDo = 150;

		// Token: 0x04001045 RID: 4165
		public static int CuongHoaTBVH_TieuHaoVHMoiCap = 50;

		// Token: 0x04001046 RID: 4166
		public static int BatTat_HeThongDiemThienPhu = 1;

		// Token: 0x04001047 RID: 4167
		public static double TrangBi_TTHoa_ThemVao_HieuQuaMoiGiaiDoan = 0.01;

		// Token: 0x04001048 RID: 4168
		public static double TrangBi_TTThuy_ThemVao_HieuQuaMoiGiaiDoan = 2.0;

		// Token: 0x04001049 RID: 4169
		public static double TrangBi_TTDoc_ThemVao_HieuQuaMoiGiaiDoan = 0.005;

		// Token: 0x0400104A RID: 4170
		public static double TrangBi_TTPhong_ThemVao_HieuQuaMoiGiaiDoan = 0.01;

		// Token: 0x0400104B RID: 4171
		public static double TrangBi_TTNgoai_ThemVao_HieuQuaMoiGiaiDoan = 3.0;

		// Token: 0x0400104C RID: 4172
		public static double TrangBi_TTNoi_ThemVao_HieuQuaMoiGiaiDoan = 8.0;

		// Token: 0x0400104D RID: 4173
		public static double VuKhi_TTHoa_ThemVao_HieuQuaMoiGiaiDoan = 0.01;

		// Token: 0x0400104E RID: 4174
		public static double VuKhi_TTThuy_ThemVao_HieuQuaMoiGiaiDoan = 0.005;

		// Token: 0x0400104F RID: 4175
		public static double VuKhi_TTDoc_ThemVao_HieuQuaMoiGiaiDoan = 3.0;

		// Token: 0x04001050 RID: 4176
		public static double VuKhi_TTPhong_ThemVao_HieuQuaMoiGiaiDoan = 0.01;

		// Token: 0x04001051 RID: 4177
		public static double VuKhi_TTNgoai_ThemVao_HieuQuaMoiGiaiDoan = 3.0;

		// Token: 0x04001052 RID: 4178
		public static double VuKhi_TTNoi_ThemVao_HieuQuaMoiGiaiDoan = 0.005;

		// Token: 0x04001053 RID: 4179
		public static string ThietLap_PK_KhoangCach = "";

		// Token: 0x04001054 RID: 4180
		public static int Check_Key_Server = 0;

		// Token: 0x04001055 RID: 4181
		public static Dictionary<int, OpenChestClass> List_Chest = new Dictionary<int, OpenChestClass>();

		// Token: 0x04001056 RID: 4182
		public static Dictionary<int, PillClass> PillClass = new Dictionary<int, PillClass>();

		// Token: 0x04001057 RID: 4183
		public static Dictionary<int, HatchItemClass> List_HatchItem = new Dictionary<int, HatchItemClass>();

		// Token: 0x04001058 RID: 4184
		public static Dictionary<int, ExpForLevelClass> List_Level = new Dictionary<int, ExpForLevelClass>();

		// Token: 0x04001059 RID: 4185
		public static Dictionary<int, QigongOptionClass> List_QigongOption = new Dictionary<int, QigongOptionClass>();

		// Token: 0x0400105A RID: 4186
		public static Dictionary<int, AscQigongOptionClass> List_AscQigongOption = new Dictionary<int, AscQigongOptionClass>();

		// Token: 0x0400105B RID: 4187
		public static Dictionary<int, QigongOptionClass> List_QigongOption_Tool = new Dictionary<int, QigongOptionClass>();

		// Token: 0x0400105C RID: 4188
		public static Dictionary<int, RebornClass> SetReborn = new Dictionary<int, RebornClass>();

		// Token: 0x0400105D RID: 4189
		public static Dictionary<int, ItemOptionClass> ListItemOption = new Dictionary<int, ItemOptionClass>();

		// Token: 0x0400105E RID: 4190
		public static Dictionary<int, BuffGuildLevelClass> List_BuffGuild = new Dictionary<int, BuffGuildLevelClass>();

		// Token: 0x0400105F RID: 4191
		public static Dictionary<int, UpgradeQualityJewelryClass> ListUpQualityJewelry = new Dictionary<int, UpgradeQualityJewelryClass>();

		// Token: 0x04001060 RID: 4192
		public static Dictionary<int, ForceWarRewardsClass> List_ForceWarRewards = new Dictionary<int, ForceWarRewardsClass>();

		// Token: 0x04001061 RID: 4193
		public static Dictionary<int, TMDCRewardSettingsClass> List_TMDCRewards = new Dictionary<int, TMDCRewardSettingsClass>();

		// Token: 0x04001062 RID: 4194
		public static Dictionary<int, int> List_ItemCoolDown = new Dictionary<int, int>();

		// Token: 0x04001063 RID: 4195
		public static Dictionary<int, MagicQigongClass> List_MagicQigong = new Dictionary<int, MagicQigongClass>();

		// Token: 0x04001064 RID: 4196
		public static Dictionary<int, GiftCodeRewardsClass> List_GiftCode_Rewards = new Dictionary<int, GiftCodeRewardsClass>();

		// Token: 0x04001065 RID: 4197
		public static Dictionary<int, MemberOfflineClass> MemberOffline = new Dictionary<int, MemberOfflineClass>();

		// Token: 0x04001066 RID: 4198
		public static Dictionary<int, AccountOfflineClass> AccountOffline = new Dictionary<int, AccountOfflineClass>();

		// Token: 0x04001067 RID: 4199
		public static Dictionary<string, Players> List_Member_TLC = new Dictionary<string, Players>();

		// Token: 0x04001068 RID: 4200
		public static Dictionary<string, Players> List_Member_HonChienNMH;

		// Token: 0x04001069 RID: 4201
		public static Dictionary<int, SpinClass> SpinWheel = new Dictionary<int, SpinClass>();

		// Token: 0x0400106A RID: 4202
		public static Dictionary<int, RandomOrbOptionsClass> List_OrbOption = new Dictionary<int, RandomOrbOptionsClass>();

		// Token: 0x0400106B RID: 4203
		public static Dictionary<int, CheckinClass> List_Checkin = new Dictionary<int, CheckinClass>();

		// Token: 0x0400106C RID: 4204
		public static Dictionary<int, BuffTanThuClass> List_BuffTanThu = new Dictionary<int, BuffTanThuClass>();

		// Token: 0x0400106D RID: 4205
		public static Dictionary<int, UpgradeItemClass> List_UpgradeItem = new Dictionary<int, UpgradeItemClass>();

		// Token: 0x0400106E RID: 4206
		public static Dictionary<int, PBHangMaSettingClass> List_PBHangMaSetting = new Dictionary<int, PBHangMaSettingClass>();

		// Token: 0x0400106F RID: 4207
		public static Dictionary<int, DropOptionsClass> List_DropOptions = new Dictionary<int, DropOptionsClass>();

		// Token: 0x04001070 RID: 4208
		public static Dictionary<int, SummonBossClass> List_SummonBoss = new Dictionary<int, SummonBossClass>();

		// Token: 0x04001071 RID: 4209
		public static Dictionary<int, ItemGroupClass> List_ItemGroup = new Dictionary<int, ItemGroupClass>();

		// Token: 0x04001072 RID: 4210
		public static Dictionary<int, VipMemberClass> List_VipMember = new Dictionary<int, VipMemberClass>();

		// Token: 0x04001073 RID: 4211
		public static Dictionary<int, SetTrangBi_BonusClass> List_SetTrangBi = new Dictionary<int, SetTrangBi_BonusClass>();

		// Token: 0x04001074 RID: 4212
		public static Dictionary<int, RandomItemOptionsClass> List_RandomItemOption = new Dictionary<int, RandomItemOptionsClass>();

		// Token: 0x04001075 RID: 4213
		public static Dictionary<int, BonusItemByUpgradeClass> List_BonusItemUpgrade = new Dictionary<int, BonusItemByUpgradeClass>();

		// Token: 0x04001076 RID: 4214
		public static Dictionary<int, RewardEventSettingClass> List_RewardEventSetting = new Dictionary<int, RewardEventSettingClass>();

		// Token: 0x04001077 RID: 4215
		public static Dictionary<int, ThietLap_HinhPhatDiemToiAcClass> List_HinhPhatDiemToiAc = new Dictionary<int, ThietLap_HinhPhatDiemToiAcClass>();

		// Token: 0x04001078 RID: 4216
		public static Dictionary<int, DaTauSettingClass> List_NhiemVuDaTau = new Dictionary<int, DaTauSettingClass>();

		// Token: 0x04001079 RID: 4217
		public static Dictionary<int, AuctionSettingsClass> List_DauGia = new Dictionary<int, AuctionSettingsClass>();

		// Token: 0x0400107A RID: 4218
		public static Dictionary<int, GuildSupportSettingsClass> List_GuildSupport = new Dictionary<int, GuildSupportSettingsClass>();

		// Token: 0x0400107B RID: 4219
		public static Dictionary<int, PHTD_SettingClass> List_PHTD_Round = new Dictionary<int, PHTD_SettingClass>();

		// Token: 0x0400107C RID: 4220
		public static Dictionary<int, ToHopBiTichClass> List_ToHopBiTich = new Dictionary<int, ToHopBiTichClass>();

		// Token: 0x0400107D RID: 4221
		public static Dictionary<int, RandomPositionClass> List_RandomPosition = new Dictionary<int, RandomPositionClass>();

		// Token: 0x0400107E RID: 4222
		public static Dictionary<int, ThietLapBiTichClass> List_BiTich = new Dictionary<int, ThietLapBiTichClass>();

		// Token: 0x0400107F RID: 4223
		public static Dictionary<int, ThietLapBiTich_KyNangDBClass> List_KyNangDB_BiTich = new Dictionary<int, ThietLapBiTich_KyNangDBClass>();

		// Token: 0x04001080 RID: 4224
		public static Dictionary<int, BossMapSettingsClass> List_BossMapSettings = new Dictionary<int, BossMapSettingsClass>();

		// Token: 0x04001081 RID: 4225
		public static List<int> List_BossMap_MapID = new List<int>();

		// Token: 0x04001082 RID: 4226
		public static List<string> List_BossMap_Time = new List<string>();

		// Token: 0x04001083 RID: 4227
		public static Dictionary<int, UpgradeStoneClass> List_UpgradeStone = new Dictionary<int, UpgradeStoneClass>();

		// Token: 0x04001084 RID: 4228
		public static Dictionary<int, ItemUseClass> List_ItemUseClass = new Dictionary<int, ItemUseClass>();

		// Token: 0x04001085 RID: 4229
		public static int tutrainsaukhihoisinh = 0;
	}
}
