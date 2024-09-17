using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using RxjhServer.HelperTools;

namespace RxjhServer.DbClss
{
	// Token: 0x02000157 RID: 343
	public class RxjhClass
	{
		// Token: 0x06001D0C RID: 7436 RVA: 0x000093B8 File Offset: 0x000075B8
		public static string md5(string string_0)
		{
			return BitConverter.ToString(new MD5CryptoServiceProvider().ComputeHash(Encoding.ASCII.GetBytes(string_0))).Replace("-", string.Empty).ToLower();
		}

		// Token: 0x06001D0D RID: 7437 RVA: 0x000093E8 File Offset: 0x000075E8
		public static long GetDBItmeId()
		{
			return RxjhClass.itmesIDClass_0.AcquireBuffer();
		}

		// Token: 0x06001D0E RID: 7438 RVA: 0x0021AF98 File Offset: 0x00219198
		public static void UpdateDanhSachAcBa(string username, string guild, int level, int job, int karma, int map, int x, int y, int online, int channel)
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT  *  FROM  TBL_DanhSach_AcBa  WHERE  FLD_UserName  =@name", new object[0]), new SqlParameter[] { SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 50, username) });
			if (dbtoDataTable.Rows.Count > 0)
			{
				DBA.ExeSqlCommand(string.Format("UPDATE TBL_DanhSach_AcBa SET FLD_Guild='{1}',FLD_Job='{2}',FLD_Level='{3}',FLD_Karma='{4}',FLD_Map='{5}',FLD_X='{6}',FLD_Y='{7}',FLD_Online='{8}',FLD_Channel='{9}' WHERE FLD_UserName='{0}'", new object[] { username, guild, job, level, karma, map, x, y, online, channel }));
			}
			else
			{
				DBA.ExeSqlCommand(string.Format("INSERT INTO TBL_DanhSach_AcBa (FLD_UserName,FLD_Guild,FLD_Job,FLD_Level,FLD_Karma,FLD_Map,FLD_X,FLD_Y,FLD_Online,FLD_Channel) VALUES ('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}')", new object[] { username, guild, job, level, karma, map, x, y, online, channel }));
			}
			dbtoDataTable.Dispose();
		}

		// Token: 0x06001D0F RID: 7439 RVA: 0x0021B0C8 File Offset: 0x002192C8
		public static void Insert_KyGuiVatPham(string userid, string username, long itempid, string itemname, string itemoption, int soluong, long price, int type, int reside2, int level, string notice, byte[] item)
		{
			string text = string.Format("INSERT INTO TBL_KyGuiVatPham(FLD_ID, FLD_NAME, FLD_ItemName, FLD_ItemPID, FLD_ItemOption, FLD_Amount, FLD_Price, FLD_Type, FLD_RESIDE2, FLD_LEVEL, FLD_NOTICE, FLD_ITEMBYTE)VALUES(@UserId, @UserName, @itemname, @itemid, @itemoption, @soluong, @price, @type, @reside2, @level, @notice, @itembyte)", new object[0]);
			SqlParameter[] array = new SqlParameter[]
			{
				SqlDBA.MakeInParam("@UserId", SqlDbType.VarChar, 50, userid),
				SqlDBA.MakeInParam("@UserName", SqlDbType.VarChar, 50, username),
				SqlDBA.MakeInParam("@itemname", SqlDbType.NVarChar, 50, itemname),
				SqlDBA.MakeInParam("@itemid", SqlDbType.Int, 4, itempid),
				SqlDBA.MakeInParam("@itemoption", SqlDbType.VarChar, 500, itemoption),
				SqlDBA.MakeInParam("@soluong", SqlDbType.Int, 4, soluong),
				SqlDBA.MakeInParam("@price", SqlDbType.BigInt, 0, price),
				SqlDBA.MakeInParam("@type", SqlDbType.Int, 4, type),
				SqlDBA.MakeInParam("@reside2", SqlDbType.Int, 4, reside2),
				SqlDBA.MakeInParam("@level", SqlDbType.Int, 4, level),
				SqlDBA.MakeInParam("@notice", SqlDbType.VarChar, 50, notice),
				SqlDBA.MakeInParam("@itembyte", SqlDbType.VarBinary, 73, item)
			};
			DBA.ExeSqlCommand(text, array);
		}

		// Token: 0x06001D10 RID: 7440 RVA: 0x0021B1F0 File Offset: 0x002193F0
		public static void Add_Credit_ToSeller(int type, string username, long money)
		{
			if (type == 0)
			{
				string text = string.Format("UPDATE TBL_XWWL_Char SET FLD_KyGui_Gold += @money WHERE FLD_NAME = @username", new object[0]);
				SqlParameter[] array = new SqlParameter[]
				{
					SqlDBA.MakeInParam("@username", SqlDbType.VarChar, 50, username),
					SqlDBA.MakeInParam("@money", SqlDbType.BigInt, 0, money)
				};
				DBA.ExeSqlCommand(text, array);
				return;
			}
			if (type == 1)
			{
				string text2 = string.Format("UPDATE TBL_XWWL_Char SET FLD_KyGui_Cash += @money WHERE FLD_NAME = @username", new object[0]);
				SqlParameter[] array2 = new SqlParameter[]
				{
					SqlDBA.MakeInParam("@username", SqlDbType.VarChar, 50, username),
					SqlDBA.MakeInParam("@money", SqlDbType.Int, 4, (int)money)
				};
				DBA.ExeSqlCommand(text2, array2);
			}
		}

		// Token: 0x06001D11 RID: 7441 RVA: 0x0021B29C File Offset: 0x0021949C
		public static void CapNhat_DuLieu_KyGuiVatPham(int itemcode, int soluongconlai)
		{
			try
			{
				if (soluongconlai > 0)
				{
					string text = string.Format("UPDATE TBL_KyGuiVatPham SET FLD_Amount = @soluongconlai WHERE ID = @itemcode", new object[0]);
					SqlParameter[] array = new SqlParameter[]
					{
						SqlDBA.MakeInParam("@itemcode", SqlDbType.Int, 4, itemcode),
						SqlDBA.MakeInParam("@soluongconlai", SqlDbType.Int, 4, soluongconlai)
					};
					DBA.ExeSqlCommand(text, array);
				}
				else
				{
					DBA.ExeSqlCommand(string.Format("DELETE TBL_KyGuiVatPham WHERE ID={0}", itemcode));
				}
			}
			catch (Exception ex)
			{
				int num = 1;
				string text2 = "CapNhat_DuLieu_KyGuiVatPham Error : ";
				Exception ex2 = ex;
				Form1.WriteLine(num, text2 + ((ex2 != null) ? ex2.ToString() : null));
			}
		}

		// Token: 0x06001D12 RID: 7442 RVA: 0x0021B34C File Offset: 0x0021954C
		public static void Insert_LogMuaBanKyGui(string sellerid, string sellername, string buyerid, string buyername, string tenvatpham, int vatphampid, string vatphamopt, int soluong, long price, int reside2, int level, int type)
		{
			string text = string.Format("INSERT INTO TBL_LichSu_MuaBanKyGui(NguoiBan_ID, NguoiBan_Name, NguoiMuaID, NguoiMua_Name, VatPhamPID, VatPhamName, VatPhamOpt, SoLuong, DonGia, Reside2, VatPhamLevel, KieuDonHang)VALUES(@sellerid, @sellername, @buyerid, @buyername, @itemid, @itemname, @itemoption, @soluong, @price, @reside2, @level, @type)", new object[0]);
			SqlParameter[] array = new SqlParameter[]
			{
				SqlDBA.MakeInParam("@sellerid", SqlDbType.VarChar, 50, sellerid),
				SqlDBA.MakeInParam("@sellername", SqlDbType.VarChar, 50, sellername),
				SqlDBA.MakeInParam("@buyerid", SqlDbType.VarChar, 50, buyerid),
				SqlDBA.MakeInParam("@buyername", SqlDbType.VarChar, 50, buyername),
				SqlDBA.MakeInParam("@itemname", SqlDbType.NVarChar, 50, tenvatpham),
				SqlDBA.MakeInParam("@itemid", SqlDbType.Int, 4, vatphampid),
				SqlDBA.MakeInParam("@itemoption", SqlDbType.VarChar, 500, vatphamopt),
				SqlDBA.MakeInParam("@soluong", SqlDbType.Int, 4, soluong),
				SqlDBA.MakeInParam("@price", SqlDbType.BigInt, 0, price),
				SqlDBA.MakeInParam("@type", SqlDbType.Int, 4, type),
				SqlDBA.MakeInParam("@reside2", SqlDbType.Int, 4, reside2),
				SqlDBA.MakeInParam("@level", SqlDbType.Int, 4, level)
			};
			DBA.ExeSqlCommand(text, array);
		}

		// Token: 0x06001D13 RID: 7443 RVA: 0x0021B474 File Offset: 0x00219674
		public static void Set_Player_QuyKyGui(Players Play)
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT  *  FROM  TBL_XWWL_Char  WHERE  FLD_NAME  =@name", new object[0]), new SqlParameter[] { SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 50, Play.UserName) });
			if (dbtoDataTable.Rows.Count > 0 && dbtoDataTable != null)
			{
				Play.Player_QuyKyGui_Gold = (long)dbtoDataTable.Rows[0]["FLD_KyGui_Gold"];
				Play.Player_QuyKyGui_Cash = (int)dbtoDataTable.Rows[0]["FLD_KyGui_Cash"];
			}
			dbtoDataTable.Dispose();
		}

		// Token: 0x06001D14 RID: 7444 RVA: 0x000093F4 File Offset: 0x000075F4
		public static void DeleteDanhSachAcBa(string username)
		{
			DBA.ExeSqlCommand(string.Format("DELETE TBL_DanhSach_AcBa WHERE FLD_UserName='{0}'", username));
		}

		// Token: 0x06001D15 RID: 7445 RVA: 0x00009407 File Offset: 0x00007607
		public static void Insert_History_HonChienReward(string userid, string username, int rank, string eventcode)
		{
			DBA.ExeSqlCommand(string.Format("INSERT INTO TBL_History_RewardEvent (FLD_UserID,FLD_UserName,FLD_Rank,FLD_EventCode) VALUES ('{0}','{1}','{2}','{3}')", new object[] { userid, username, rank, eventcode }));
		}

		// Token: 0x06001D16 RID: 7446 RVA: 0x00009434 File Offset: 0x00007634
		public static void GhilogPk(string player1, string player2)
		{
			DBA.ExeSqlCommand(string.Format("INSERT INTO LogPK (Nguoigiet,Nguoibigiet) VALUES ('{0}','{1}')", new object[] { player1, player2 }));
		}

		// Token: 0x06001D17 RID: 7447 RVA: 0x00009454 File Offset: 0x00007654
		public static void BanUserAccount(string userid)
		{
			DBA.ExeSqlCommand(string.Format("UPDATE TBL_ACCOUNT SET FLD_ZT=0 WHERE FLD_ID='{0}'", userid), "rxjhaccount");
		}

		// Token: 0x06001D18 RID: 7448 RVA: 0x0000946C File Offset: 0x0000766C
		public static void LogAddCash(string fldid, string fldname, int cash, int tichluy, string time)
		{
			DBA.ExeSqlCommand(string.Format("INSERT INTO AddCash_History(FLD_ID, FLD_NAME, Cash_Request, TichLuy_Request, Time_Request)VALUES('{0}', '{1}', '{2}', '{3}', '{4}')", new object[] { fldid, fldname, cash, tichluy, time }), "rxjhaccount");
		}

		// Token: 0x06001D19 RID: 7449 RVA: 0x000094A8 File Offset: 0x000076A8
		public static void DeleteUserLogin(string UserId)
		{
			DBA.ExeSqlCommand(string.Format("DELETE TBL_UserLimited WHERE UserID = '{0}'", UserId), "rxjhaccount");
		}

		// Token: 0x06001D1A RID: 7450 RVA: 0x000094C0 File Offset: 0x000076C0
		public static void Delete_All_UserLogin(int PortSv)
		{
			DBA.ExeSqlCommand(string.Format("DELETE TBL_UserLimited WHERE PortChannel={0}", PortSv), "rxjhaccount");
		}

		// Token: 0x06001D1B RID: 7451 RVA: 0x000094DD File Offset: 0x000076DD
		public static void ChangeDoorService(int int_0, int int_1, int int_2)
		{
			DBA.ExeSqlCommand(string.Format("UPDATE  TBL_XWWL_Guild  SET  MonPhucWord={1},MonPhucMauSac={2}  WHERE  ID='{0}'", int_0, int_1, int_2));
		}

		// Token: 0x06001D1C RID: 7452 RVA: 0x00009501 File Offset: 0x00007701
		public static void msglog(string string_0, string string_1, string string_2, string string_3, int int_0)
		{
			DBA.ExeSqlCommand(string.Format("INSERT  INTO  MsgLog  (userid,username,ToUserName,msg,msgType)  VALUES      ('{0}','{1}','{2}','{3}',{4})", new object[] { string_0, string_1, string_2, string_3, int_0 }));
		}

		// Token: 0x06001D1D RID: 7453 RVA: 0x0021B514 File Offset: 0x00219714
		public static void DropRecord(string string_0, string string_1, long long_0, int int_0, string string_2, int int_1, int int_2, int int_3, int int_4, int int_5, int int_6, int int_7, int int_8, string string_3)
		{
			if (World.DropRecord == 1)
			{
				string text = string.Format("INSERT  INTO  DropRecord  (FLD_ID,FLD_NAME,FLD_QJID,FLD_PID,FLD_INAME,FLD_MAGIC0,FLD_MAGIC1,FLD_MAGIC2,FLD_MAGIC3,FLD_MAGIC4,FLD_MAP,FLD_X,FLD_Y,FLD_TYPE)      VALUES      (@UserId,@UserName,@qjid,@pid,@iname,@magic0,@magic1,@magic2,@magic3,@magic4,@map,@x,@y,@type)", new object[0]);
				SqlParameter[] array = new SqlParameter[]
				{
					SqlDBA.MakeInParam("@UserId", SqlDbType.VarChar, 30, string_0),
					SqlDBA.MakeInParam("@UserName", SqlDbType.VarChar, 30, string_1),
					SqlDBA.MakeInParam("@qjid", SqlDbType.Int, 4, long_0),
					SqlDBA.MakeInParam("@pid", SqlDbType.Int, 4, int_0),
					SqlDBA.MakeInParam("@iname", SqlDbType.VarChar, 30, string_2),
					SqlDBA.MakeInParam("@magic0", SqlDbType.Int, 4, int_1),
					SqlDBA.MakeInParam("@magic1", SqlDbType.Int, 4, int_2),
					SqlDBA.MakeInParam("@magic2", SqlDbType.Int, 4, int_3),
					SqlDBA.MakeInParam("@magic3", SqlDbType.Int, 4, int_4),
					SqlDBA.MakeInParam("@magic4", SqlDbType.Int, 4, int_5),
					SqlDBA.MakeInParam("@map", SqlDbType.Int, 4, int_6),
					SqlDBA.MakeInParam("@x", SqlDbType.Int, 4, int_7),
					SqlDBA.MakeInParam("@y", SqlDbType.Int, 4, int_8),
					SqlDBA.MakeInParam("@type", SqlDbType.VarChar, 30, string_3)
				};
				World.SqlPool.Enqueue(new DbPoolClass
				{
					Conn = DBA.getstrConnection(null),
					Prams = array,
					Sql = text,
					Type = 1
				});
			}
		}

		// Token: 0x06001D1E RID: 7454 RVA: 0x0021B6A0 File Offset: 0x002198A0
		public static void StoreRecord(string string_0, string string_1, int int_0, string string_2, string string_3, int int_1, long long_0, int int_2, int int_3, int int_4, int int_5, int int_6)
		{
			if (World.StoreRecord == 1)
			{
				string text = string.Format("INSERT  INTO  StoreRecord  (FLD_ID,FLD_NAME,FLD_PID,FLD_INAME,FLD_TYPE,FLD_NUM,FLD_PRICE,FLD_MAGIC0,FLD_MAGIC1,FLD_MAGIC2,FLD_MAGIC3,FLD_MAGIC4)      VALUES      (@UserId,@UserName,@pid,@iname,@type,@number,@price,@magic0,@magic1,@magic2,@magic3,@magic4)", new object[0]);
				SqlParameter[] array = new SqlParameter[]
				{
					SqlDBA.MakeInParam("@UserId", SqlDbType.VarChar, 30, string_0),
					SqlDBA.MakeInParam("@UserName", SqlDbType.VarChar, 30, string_1),
					SqlDBA.MakeInParam("@pid", SqlDbType.Int, 4, int_0),
					SqlDBA.MakeInParam("@iname", SqlDbType.VarChar, 30, string_2),
					SqlDBA.MakeInParam("@type", SqlDbType.VarChar, 30, string_3),
					SqlDBA.MakeInParam("@number", SqlDbType.Int, 4, int_1),
					SqlDBA.MakeInParam("@price", SqlDbType.VarChar, 50, long_0.ToString()),
					SqlDBA.MakeInParam("@magic0", SqlDbType.Int, 4, int_2),
					SqlDBA.MakeInParam("@magic1", SqlDbType.Int, 4, int_3),
					SqlDBA.MakeInParam("@magic2", SqlDbType.Int, 4, int_4),
					SqlDBA.MakeInParam("@magic3", SqlDbType.Int, 4, int_5),
					SqlDBA.MakeInParam("@magic4", SqlDbType.Int, 4, int_6)
				};
				World.SqlPool.Enqueue(new DbPoolClass
				{
					Conn = DBA.getstrConnection(null),
					Prams = array,
					Sql = text,
					Type = 1
				});
			}
		}

		// Token: 0x06001D1F RID: 7455 RVA: 0x0021B800 File Offset: 0x00219A00
		public static void DrugRecord(string string_0, string string_1, int int_0, string string_2, int int_1)
		{
			if (World.DrugRecord == 1)
			{
				string text = string.Format("INSERT  INTO  DrugRecord(FLD_ID,FLD_NAME,FLD_PID,FLD_INAME,FLD_NUM)  VALUES  (@UserId,@UserName,@pid,@iname,@number)", new object[0]);
				SqlParameter[] array = new SqlParameter[]
				{
					SqlDBA.MakeInParam("@UserId", SqlDbType.VarChar, 30, string_0),
					SqlDBA.MakeInParam("@UserName", SqlDbType.VarChar, 30, string_1),
					SqlDBA.MakeInParam("@pid", SqlDbType.Int, 4, int_0),
					SqlDBA.MakeInParam("@iname", SqlDbType.VarChar, 30, string_2),
					SqlDBA.MakeInParam("@number", SqlDbType.Int, 4, int_1)
				};
				World.SqlPool.Enqueue(new DbPoolClass
				{
					Conn = DBA.getstrConnection(null),
					Prams = array,
					Sql = text,
					Type = 1
				});
			}
		}

		// Token: 0x06001D20 RID: 7456 RVA: 0x0021B8C4 File Offset: 0x00219AC4
		public static void SyntheticRecord(string string_0, string string_1, string string_2, int int_0, string string_3, string string_4, X_Vat_Pham_Loai VatPhamCLass_0)
		{
			if (World.SyntheticRecord == 1)
			{
				string text = string.Format("INSERT  INTO  SyntheticRecord(FLD_ID,FLD_NAME,FLD_QJID,FLD_PID,FLD_INAME,FLD_MAGIC0,FLD_MAGIC1,FLD_MAGIC2,FLD_MAGIC3,FLD_MAGIC4,FLD_TYPE,FLD_CZID,FLD_SUCCESS,FLD_QHJD)      VALUES      (@UserId,@UserName,@qjid,@pid,@iname,@magic0,@magic1,@magic2,@magic3,@magic4,@type,@czid,@success,@qhjd)", new object[0]);
				SqlParameter[] array = new SqlParameter[]
				{
					SqlDBA.MakeInParam("@UserId", SqlDbType.VarChar, 30, string_0),
					SqlDBA.MakeInParam("@UserName", SqlDbType.VarChar, 30, string_1),
					SqlDBA.MakeInParam("@qjid", SqlDbType.Int, 4, (int)VatPhamCLass_0.GetItemGlobal_ID),
					SqlDBA.MakeInParam("@pid", SqlDbType.Int, 4, (int)VatPhamCLass_0.GetVatPham_ID),
					SqlDBA.MakeInParam("@iname", SqlDbType.VarChar, 30, VatPhamCLass_0.DatDuocVatPhamTen_XungHao()),
					SqlDBA.MakeInParam("@magic0", SqlDbType.Int, 4, VatPhamCLass_0.FLD_MAGIC0),
					SqlDBA.MakeInParam("@magic1", SqlDbType.Int, 4, VatPhamCLass_0.FLD_MAGIC1),
					SqlDBA.MakeInParam("@magic2", SqlDbType.Int, 4, VatPhamCLass_0.FLD_MAGIC2),
					SqlDBA.MakeInParam("@magic3", SqlDbType.Int, 4, VatPhamCLass_0.FLD_MAGIC3),
					SqlDBA.MakeInParam("@magic4", SqlDbType.Int, 4, VatPhamCLass_0.FLD_MAGIC4),
					SqlDBA.MakeInParam("@type", SqlDbType.VarChar, 30, string_3),
					SqlDBA.MakeInParam("@czid", SqlDbType.Int, 4, int_0),
					SqlDBA.MakeInParam("@success", SqlDbType.VarChar, 30, string_4),
					SqlDBA.MakeInParam("@qhjd", SqlDbType.Int, 4, VatPhamCLass_0.FLD_CuongHoaSoLuong)
				};
				World.SqlPool.Enqueue(new DbPoolClass
				{
					Conn = DBA.getstrConnection(null),
					Prams = array,
					Sql = text,
					Type = 1
				});
			}
		}

		// Token: 0x06001D21 RID: 7457 RVA: 0x0021BA80 File Offset: 0x00219C80
		public static void BachBaoCacRecord(string string_0, string string_1, double double_0, string string_2, int int_0, int int_1)
		{
			DBA.ExeSqlCommand(string.Format("INSERT  INTO  BachBaoCacRecord (UserId,UserName,VatPham_ID,VatPhamTen,VatPhamSoLuong, NguyenBaoSoLuong)  VALUES  ('{0}','{1}','{2}','{3}',{4},{5})", new object[] { string_0, string_1, double_0, string_2, int_0, int_1 }));
		}

		// Token: 0x06001D22 RID: 7458 RVA: 0x0021BACC File Offset: 0x00219CCC
		public static void LoginRecord(string string_0, string string_1, string string_2, string string_3)
		{
			if (World.LoginRecord == 1)
			{
				string text = string.Format("INSERT  INTO  LoginRecord  (UserId,UserName,UserIp,LoaiHinh)  VALUES  (@UserId,@UserName,@UserIp,@LoaiHinh)", new object[0]);
				SqlParameter[] array = new SqlParameter[]
				{
					SqlDBA.MakeInParam("@UserId", SqlDbType.VarChar, 30, string_0),
					SqlDBA.MakeInParam("@UserName", SqlDbType.VarChar, 30, string_1),
					SqlDBA.MakeInParam("@UserIp", SqlDbType.VarChar, 30, string_2),
					SqlDBA.MakeInParam("@LoaiHinh", SqlDbType.VarChar, 30, string_3)
				};
				World.SqlPool.Enqueue(new DbPoolClass
				{
					Conn = DBA.getstrConnection(null),
					Prams = array,
					Sql = text,
					Type = 1
				});
			}
		}

		// Token: 0x06001D23 RID: 7459 RVA: 0x0021BB78 File Offset: 0x00219D78
		public static void ItemRecord(string string_0, string string_1, string string_2, string string_3, double double_0, int int_0, string string_4, int int_1, string string_5, int int_2, string string_6)
		{
			if (World.ItemRecord == 1)
			{
				string text = string.Format("INSERT  INTO  ItemRecord(UserId,UserName,ToUserId,ToUserName,Global_ID,VatPham_ID,VatPhamTen,VatPhamSoLuong,VatPhamThuocTinh,SoTien,LoaiHinh)      VALUES      (@UserId,@UserName,@ToUserId,@ToUserName,@Global_ID,@VatPham_ID,@VatPhamTen,@VatPhamSoLuong,@VatPham_ThuocTinh,@SoTien,@LoaiHinh)", new object[0]);
				SqlParameter[] array = new SqlParameter[]
				{
					SqlDBA.MakeInParam("@UserId", SqlDbType.VarChar, 30, string_0),
					SqlDBA.MakeInParam("@UserName", SqlDbType.VarChar, 30, string_1),
					SqlDBA.MakeInParam("@ToUserId", SqlDbType.VarChar, 30, string_2),
					SqlDBA.MakeInParam("@ToUserName", SqlDbType.VarChar, 30, string_3),
					SqlDBA.MakeInParam("@Global_ID", SqlDbType.VarChar, 30, double_0),
					SqlDBA.MakeInParam("@VatPham_ID", SqlDbType.VarChar, 30, int_0),
					SqlDBA.MakeInParam("@VatPhamTen", SqlDbType.VarChar, 30, string_4),
					SqlDBA.MakeInParam("@VatPhamSoLuong", SqlDbType.Int, 4, int_1),
					SqlDBA.MakeInParam("@VatPham_ThuocTinh", SqlDbType.VarChar, 100, string_5),
					SqlDBA.MakeInParam("@SoTien", SqlDbType.Int, 4, int_2),
					SqlDBA.MakeInParam("@LoaiHinh", SqlDbType.VarChar, 10, string_6)
				};
				World.SqlPool.Enqueue(new DbPoolClass
				{
					Conn = DBA.getstrConnection(null),
					Prams = array,
					Sql = text,
					Type = 1
				});
			}
		}

		// Token: 0x06001D24 RID: 7460 RVA: 0x00009533 File Offset: 0x00007733
		public static void BangChien_TienDatCuoc(string string_0, string string_1, int int_0, int int_1)
		{
			DBA.ExeSqlCommand(string.Format("INSERT  INTO  BangChien_TienDatCuoc  (UserId,UserName,BangPhaiID,NguyenBaoSoLuong)  VALUES  ('{0}','{1}',{2},{3})", new object[] { string_0, string_1, int_0, int_1 }));
		}

		// Token: 0x06001D25 RID: 7461 RVA: 0x0021BCBC File Offset: 0x00219EBC
		public static void BangChien_TienDatCuoc_XoaBo(string string_0, string string_1, int int_0, int int_1)
		{
			DBA.ExeSqlCommand(string.Format("DELETE  FROM  BangChien_TienDatCuoc  WHERE  UserId='{0}'  and  UserName='{1}'  and  UserName='{2}'", string_0, string_1, int_0));
			switch (int_1)
			{
			case -1:
				DBA.ExeSqlCommand(string.Format("UPDATE  TBL_XWWL_Guild  SET  Thua=Thua+1  WHERE  ID='{0}'", int_0));
				RxjhClass.BachBaoCacRecord(string_0, string_1, 0.0, "BangChien失Thua输掉", 1, 50);
				return;
			case 0:
				DBA.ExeSqlCommand(string.Format("UPDATE  TBL_XWWL_Guild  SET  Hoa=Hoa+1  WHERE  ID='{0}'", int_0));
				return;
			case 1:
				DBA.ExeSqlCommand(string.Format("UPDATE  TBL_XWWL_Guild  SET  Thang=Thang+1  WHERE  ID='{0}'", int_0));
				RxjhClass.BachBaoCacRecord(string_0, string_1, 0.0, "BangChienThangLoiDatDuoc", 1, 50);
				return;
			default:
				return;
			}
		}

		// Token: 0x06001D26 RID: 7462 RVA: 0x00009565 File Offset: 0x00007765
		public static void ApplyForDoorBadge(int int_0, byte[] byte_0)
		{
			DBA.ExeSqlCommand(string.Format("UPDATE  TBL_XWWL_Guild  SET  MonHuy={1}  WHERE  ID='{0}'", int_0, Converter.ToString1(byte_0)));
		}

		// Token: 0x06001D27 RID: 7463 RVA: 0x0021BD6C File Offset: 0x00219F6C
		public static byte[] GetTheDoorBadge(int int_0)
		{
			byte[] array;
			try
			{
				DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT  *  FROM  TBL_XWWL_Guild  WHERE  ID  =  {0}", int_0));
				if (dbtoDataTable == null)
				{
					array = null;
				}
				else if (dbtoDataTable.Rows.Count == 0)
				{
					dbtoDataTable.Dispose();
					array = null;
				}
				else if (Buffer.IsEquals(dbtoDataTable.Rows[0]["MonHuy"].GetType().ToString(), "System.DBNull"))
				{
					dbtoDataTable.Dispose();
					array = null;
				}
				else
				{
					byte[] array2 = (byte[])dbtoDataTable.Rows[0]["MonHuy"];
					if (array2 != null)
					{
						dbtoDataTable.Dispose();
						array = array2;
					}
					else
					{
						dbtoDataTable.Dispose();
						array = null;
					}
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "DatDuocMonHuyerror      " + ex.Message);
				array = null;
			}
			return array;
		}

		// Token: 0x06001D28 RID: 7464 RVA: 0x0021BE50 File Offset: 0x0021A050
		public static void BangPhaiAssignAPosition(int int_0, string string_0)
		{
			DBA.ExeSqlCommand(string.Format("UPDATE  TBL_XWWL_GuildMember  SET  Leve=@zw  WHERE  FLD_NAME=@Username", new object[0]), new SqlParameter[]
			{
				SqlDBA.MakeInParam("@zw", SqlDbType.Int, 0, int_0),
				SqlDBA.MakeInParam("@Username", SqlDbType.VarChar, 30, string_0)
			});
		}

		// Token: 0x06001D29 RID: 7465 RVA: 0x0021BEA0 File Offset: 0x0021A0A0
		public static void ChuyenBangChu_ChucVi(string string_0, string string_1, string string_2)
		{
			string text = string.Format("UPDATE  TBL_XWWL_GuildMember  SET  Leve=@zw  WHERE  FLD_NAME=@Username", new object[0]);
			SqlParameter[] array = new SqlParameter[]
			{
				SqlDBA.MakeInParam("@zw", SqlDbType.Int, 0, 5),
				SqlDBA.MakeInParam("@Username", SqlDbType.VarChar, 30, string_1)
			};
			string text2 = string.Format("UPDATE  TBL_XWWL_Guild  SET  G_Master=@Uname  WHERE  G_Name=@Gname", new object[0]);
			SqlParameter[] array2 = new SqlParameter[]
			{
				SqlDBA.MakeInParam("@Uname", SqlDbType.VarChar, 30, string_0),
				SqlDBA.MakeInParam("@Gname", SqlDbType.VarChar, 30, string_2)
			};
			DBA.ExeSqlCommand(text, array);
			DBA.ExeSqlCommand(text2, array2);
		}

		// Token: 0x06001D2A RID: 7466 RVA: 0x00009583 File Offset: 0x00007783
		public static int TaoMoi_BangPhai_XacNhan(string string_0)
		{
			return (int)DBA.GetDBValue_3(string.Format("EXEC  XWWL_SELECT_Guild_DATA  @bpnamea", new object[0]), new SqlParameter[] { SqlDBA.MakeInParam("@bpnamea", SqlDbType.VarChar, 30, string_0) });
		}

		// Token: 0x06001D2B RID: 7467 RVA: 0x0021BF38 File Offset: 0x0021A138
		public static int TaoMoi_BangPhai(string string_0, string string_1, int int_0)
		{
			return (int)DBA.GetDBValue_3(string.Format("EXEC  XWWL_INT_Guild_DATA_New  @name,  @bpname,@leve", new object[0]), new SqlParameter[]
			{
				SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, string_0),
				SqlDBA.MakeInParam("@bpname", SqlDbType.VarChar, 30, string_1),
				SqlDBA.MakeInParam("@leve", SqlDbType.Int, 0, int_0)
			});
		}

		// Token: 0x06001D2C RID: 7468 RVA: 0x0021BFA0 File Offset: 0x0021A1A0
		public static int GiaNhapBangPhai(string string_0, string string_1, int int_0)
		{
			return (int)DBA.GetDBValue_3(string.Format("EXEC  XWWL_JR_Guild_DATA_New  @name,  @bpname,@leve", string_0, string_1, int_0), new SqlParameter[]
			{
				SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, string_0),
				SqlDBA.MakeInParam("@bpname", SqlDbType.VarChar, 30, string_1),
				SqlDBA.MakeInParam("@leve", SqlDbType.Int, 0, int_0)
			});
		}

		// Token: 0x06001D2D RID: 7469 RVA: 0x0021C008 File Offset: 0x0021A208
		public static void CapNhat_NhanVat_CongHien_BangPhai(string string_0, int int_0)
		{
			int num = (int)((double)int_0 * World.TyLeQuyDoi_CongHienSangDiemTichLuyGuild);
			DBA.ExeSqlCommand(string.Format("UPDATE  TBL_XWWL_Char  SET  BangPhai_DoCongHien=BangPhai_DoCongHien + @conghien  WHERE  FLD_NAME=@Username", new object[0]), new SqlParameter[]
			{
				SqlDBA.MakeInParam("@conghien", SqlDbType.Int, 0, num),
				SqlDBA.MakeInParam("@Username", SqlDbType.VarChar, 30, string_0)
			});
			DateTime now = DateTime.Now;
			DBA.ExeSqlCommand(string.Format("UPDATE  TBL_XWWL_GuildMember  SET  FLD_Donate= FLD_Donate + @conghien, FLD_LastDonateTime=@lasttime  WHERE  FLD_NAME=@Username", new object[0]), new SqlParameter[]
			{
				SqlDBA.MakeInParam("@conghien", SqlDbType.Int, 0, int_0),
				SqlDBA.MakeInParam("@Username", SqlDbType.VarChar, 30, string_0),
				SqlDBA.MakeInParam("@lasttime", SqlDbType.SmallDateTime, 0, now)
			});
		}

		// Token: 0x06001D2E RID: 7470 RVA: 0x0021C0C4 File Offset: 0x0021A2C4
		public static void CapNhat_BangPhai_CongHien(string string_0, int int_0)
		{
			DBA.ExeSqlCommand(string.Format("UPDATE  TBL_XWWL_Guild  SET  BangPhaiCongHien = BangPhaiCongHien + @conghien  WHERE  G_Name = @gname", new object[0]), new SqlParameter[]
			{
				SqlDBA.MakeInParam("@conghien", SqlDbType.Int, 0, int_0),
				SqlDBA.MakeInParam("@gname", SqlDbType.VarChar, 30, string_0)
			});
		}

		// Token: 0x06001D2F RID: 7471 RVA: 0x0021C114 File Offset: 0x0021A314
		public static void CapNhat_BangPhai_TaiNguyen(string string_0, int int_0)
		{
			int_0 = (int)((double)int_0 * World.TyLeQuyDoi_CongHienSangTaiNguyenGuild);
			DBA.ExeSqlCommand(string.Format("UPDATE  TBL_XWWL_Guild  SET  BangPhaiTaiNguyen = BangPhaiTaiNguyen + @tainguyen  WHERE  G_Name = @gname", new object[0]), new SqlParameter[]
			{
				SqlDBA.MakeInParam("@tainguyen", SqlDbType.Int, 0, int_0),
				SqlDBA.MakeInParam("@gname", SqlDbType.VarChar, 30, string_0)
			});
		}

		// Token: 0x06001D30 RID: 7472 RVA: 0x0021C170 File Offset: 0x0021A370
		public static void CapNhat_BangPhai_TroCapString(string string_0, string value)
		{
			DBA.ExeSqlCommand(string.Format("UPDATE  TBL_XWWL_Guild  SET  BangPhaiTroCap = @trocap  WHERE  G_Name = @gname", new object[0]), new SqlParameter[]
			{
				SqlDBA.MakeInParam("@trocap", SqlDbType.VarChar, 500, value),
				SqlDBA.MakeInParam("@gname", SqlDbType.VarChar, 30, string_0)
			});
		}

		// Token: 0x06001D31 RID: 7473 RVA: 0x0021C1C0 File Offset: 0x0021A3C0
		public static int Get_Guild_KichHoatPhoBan(string GName)
		{
			int num = -1;
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT * FROM TBL_XWWL_Guild WHERE G_NAME=@gname", new object[0]), new SqlParameter[] { SqlDBA.MakeInParam("@gname", SqlDbType.VarChar, 30, GName) });
			int num2;
			if (dbtoDataTable == null)
			{
				num2 = num;
			}
			else if (dbtoDataTable.Rows.Count > 0)
			{
				num = (int)dbtoDataTable.Rows[0]["KichHoatPhoBan"];
				dbtoDataTable.Dispose();
				num2 = num;
			}
			else
			{
				dbtoDataTable.Dispose();
				num2 = num;
			}
			return num2;
		}

		// Token: 0x06001D32 RID: 7474 RVA: 0x000095B7 File Offset: 0x000077B7
		public static void Update_Guild_KichHoatPhoBan(string string_0)
		{
			DBA.ExeSqlCommand(string.Format("UPDATE  TBL_XWWL_Guild  SET  KichHoatPhoBan += 1  WHERE  G_Name = @gname", new object[0]), new SqlParameter[] { SqlDBA.MakeInParam("@gname", SqlDbType.VarChar, 30, string_0) });
		}

		// Token: 0x06001D33 RID: 7475 RVA: 0x000095E7 File Offset: 0x000077E7
		public static int RoiKhoiBangPhai(string string_0)
		{
			return (int)DBA.GetDBValue_3(string.Format("EXEC  XWWL_Out_Guild_DATA  @name", new object[0]), new SqlParameter[] { SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, string_0) });
		}

		// Token: 0x06001D34 RID: 7476 RVA: 0x0021C248 File Offset: 0x0021A448
		public static int TrucXuatBangPhai(string string_0, string string_1)
		{
			return (int)DBA.GetDBValue_3(string.Format("EXEC  XWWL_OutBz_Guild_DATA  @name,  @bpname", new object[0]), new SqlParameter[]
			{
				SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, string_0),
				SqlDBA.MakeInParam("@bpname", SqlDbType.VarChar, 30, string_1)
			});
		}

		// Token: 0x06001D35 RID: 7477 RVA: 0x0021C29C File Offset: 0x0021A49C
		public static int GetUserName(string string_0)
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT  FLD_NAME  FROM  TBL_XWWL_Char  WHERE  FLD_NAME=@name", new object[0]), new SqlParameter[] { SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, string_0) });
			int num;
			if (dbtoDataTable == null)
			{
				num = -1;
			}
			else if (dbtoDataTable.Rows.Count == 0)
			{
				dbtoDataTable.Dispose();
				num = 1;
			}
			else
			{
				dbtoDataTable.Dispose();
				num = -1;
			}
			return num;
		}

		// Token: 0x06001D36 RID: 7478 RVA: 0x0021C304 File Offset: 0x0021A504
		public static DataTable DatDuocBangPhai_SoLuongMember(string string_0)
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT  *  FROM  TBL_XWWL_GuildMember  WHERE  G_Name  =@name", new object[0]), new SqlParameter[] { SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, string_0) });
			DataTable dataTable;
			if (dbtoDataTable == null)
			{
				dataTable = null;
			}
			else if (dbtoDataTable.Rows.Count == 0)
			{
				dataTable = null;
			}
			else
			{
				dataTable = dbtoDataTable;
			}
			return dataTable;
		}

		// Token: 0x06001D37 RID: 7479 RVA: 0x0021C360 File Offset: 0x0021A560
		public static DataTable DatDuocBangPhaiSoLieu(string string_0)
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT  *  FROM  TBL_XWWL_Guild  WHERE  G_Name  =  @name", new object[0]), new SqlParameter[] { SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, string_0) });
			DataTable dataTable;
			if (dbtoDataTable == null)
			{
				dataTable = null;
			}
			else if (dbtoDataTable.Rows.Count != 0)
			{
				dataTable = dbtoDataTable;
			}
			else
			{
				dataTable = null;
			}
			return dataTable;
		}

		// Token: 0x06001D38 RID: 7480 RVA: 0x0021C3BC File Offset: 0x0021A5BC
		public static DataTable DatDuoc_MonChienBangPhaiSoLieu(string string_0)
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT  *  FROM  TBL_XWWL_GuildPVP  WHERE  BangPhai  =  @name", new object[0]), new SqlParameter[] { SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, string_0) });
			DataTable dataTable;
			if (dbtoDataTable == null)
			{
				dataTable = null;
			}
			else if (dbtoDataTable.Rows.Count == 0)
			{
				dataTable = null;
			}
			else
			{
				dataTable = dbtoDataTable;
			}
			return dataTable;
		}

		// Token: 0x06001D39 RID: 7481 RVA: 0x0021C418 File Offset: 0x0021A618
		public static DataTable GetUserNameBp(string string_0)
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("EXEC  XWWL_LOAD_Guild  @name", new object[0]), new SqlParameter[] { SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, string_0) });
			DataTable dataTable;
			if (dbtoDataTable == null)
			{
				dataTable = null;
			}
			else if (dbtoDataTable.Rows.Count == 0)
			{
				dataTable = null;
			}
			else
			{
				dataTable = dbtoDataTable;
			}
			return dataTable;
		}

		// Token: 0x06001D3A RID: 7482 RVA: 0x0021C474 File Offset: 0x0021A674
		public static DataTable GetUserNameThienPhu(string string_0)
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT * FROM TBL_ThienPhu WHERE FLD_NAME = '{0}'", string_0), "GameServer");
			DataTable dataTable;
			if (dbtoDataTable == null)
			{
				dataTable = null;
			}
			else if (dbtoDataTable.Rows.Count == 0)
			{
				dataTable = null;
			}
			else
			{
				dataTable = dbtoDataTable;
			}
			return dataTable;
		}

		// Token: 0x06001D3B RID: 7483 RVA: 0x0021C4B8 File Offset: 0x0021A6B8
		public static DataTable GetUserWarehouse(string string_0, string string_1)
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("select  *  from    [TBL_XWWL_Warehouse]    where  FLD_ID=@Userid  and  FLD_NAME  =@Username", new object[0]), new SqlParameter[]
			{
				SqlDBA.MakeInParam("@Userid", SqlDbType.VarChar, 30, string_0),
				SqlDBA.MakeInParam("@Username", SqlDbType.VarChar, 30, string_1)
			});
			DataTable dataTable;
			if (dbtoDataTable == null)
			{
				dataTable = null;
			}
			else if (dbtoDataTable.Rows.Count != 0)
			{
				dataTable = dbtoDataTable;
			}
			else
			{
				DBA.ExeSqlCommand(string.Format("EXEC  XWWL_CREATE_USER_BANK  @Userid,@Username,@aa,@zb", new object[0]), new SqlParameter[]
				{
					SqlDBA.MakeInParam("@Userid", SqlDbType.VarChar, 30, string_0),
					SqlDBA.MakeInParam("@Username", SqlDbType.VarChar, 30, string_1),
					SqlDBA.MakeInParam("@aa", SqlDbType.Int, 0, 0),
					SqlDBA.MakeInParam("@zb", SqlDbType.VarBinary, World.KichThuoc_Cua1VatPham_TrongDatabase * 60, new byte[World.KichThuoc_Cua1VatPham_TrongDatabase * 60])
				});
				DataTable dbtoDataTable2 = DBA.GetDBToDataTable(string.Format("select  *  from  [TBL_XWWL_Warehouse]  where  FLD_ID=@Userid  and  FLD_NAME  =@Username", new object[0]), new SqlParameter[]
				{
					SqlDBA.MakeInParam("@Userid", SqlDbType.VarChar, 30, string_0),
					SqlDBA.MakeInParam("@Username", SqlDbType.VarChar, 30, string_1)
				});
				if (dbtoDataTable2 == null)
				{
					dataTable = null;
				}
				else if (dbtoDataTable2.Rows.Count == 0)
				{
					dataTable = null;
				}
				else
				{
					dataTable = dbtoDataTable2;
				}
			}
			return dataTable;
		}

		// Token: 0x06001D3C RID: 7484 RVA: 0x0021C604 File Offset: 0x0021A804
		public static DataTable GetUserPublicWarehouse(string string_0)
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("select  *  from  [TBL_XWWL_PublicWarehouse]  where  FLD_ID=@Userid", new object[0]), new SqlParameter[] { SqlDBA.MakeInParam("@Userid", SqlDbType.VarChar, 30, string_0) });
			DataTable dataTable;
			if (dbtoDataTable == null)
			{
				dataTable = null;
			}
			else if (dbtoDataTable.Rows.Count != 0)
			{
				dataTable = dbtoDataTable;
			}
			else
			{
				Converter.ToString1(new byte[World.KichThuoc_Cua1VatPham_TrongDatabase * 60]);
				Converter.ToString1(new byte[60]);
				DBA.ExeSqlCommand(string.Format("EXEC  XWWL_CREATE_ID_BANK      @Userid,@aaa,@ck,@ck1", new object[0]), new SqlParameter[]
				{
					SqlDBA.MakeInParam("@Userid", SqlDbType.VarChar, 30, string_0),
					SqlDBA.MakeInParam("@aaa", SqlDbType.Int, 0, 0),
					SqlDBA.MakeInParam("@ck", SqlDbType.VarBinary, World.KichThuoc_Cua1VatPham_TrongDatabase * 60, new byte[World.KichThuoc_Cua1VatPham_TrongDatabase * 60]),
					SqlDBA.MakeInParam("@ck1", SqlDbType.VarBinary, 50, new byte[50])
				});
				DataTable dbtoDataTable2 = DBA.GetDBToDataTable(string.Format("select  *  from  [TBL_XWWL_PublicWarehouse]  where  FLD_ID='{0}'", string_0), new SqlParameter[] { SqlDBA.MakeInParam("@Userid", SqlDbType.VarChar, 30, string_0) });
				if (dbtoDataTable2 == null)
				{
					dataTable = null;
				}
				else if (dbtoDataTable2.Rows.Count == 0)
				{
					dataTable = null;
				}
				else
				{
					dataTable = dbtoDataTable2;
				}
			}
			return dataTable;
		}

		// Token: 0x06001D3D RID: 7485 RVA: 0x0021C74C File Offset: 0x0021A94C
		public static DataTable CreateStoreOnlineData(string username, string userid)
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("select  *  from  [TBL_StoreOnline]  where  FLD_NAME=@Username", new object[0]), new SqlParameter[] { SqlDBA.MakeInParam("@Username", SqlDbType.VarChar, 30, username) });
			DataTable dataTable;
			if (dbtoDataTable == null)
			{
				dataTable = null;
			}
			else if (dbtoDataTable.Rows.Count != 0)
			{
				dataTable = dbtoDataTable;
			}
			else
			{
				Converter.ToString1(new byte[World.KichThuoc_Cua1VatPham_TrongDatabase * 60]);
				Converter.ToString1(new byte[60]);
				DBA.ExeSqlCommand(string.Format("EXEC  XWWL_CREATE_STORE_ONLINE @Userid,@Username,@BinaryItem,@strItem", new object[0]), new SqlParameter[]
				{
					SqlDBA.MakeInParam("@Userid", SqlDbType.VarChar, 30, userid),
					SqlDBA.MakeInParam("@Username", SqlDbType.VarChar, 30, username),
					SqlDBA.MakeInParam("@BinaryItem", SqlDbType.VarBinary, World.KichThuoc_Cua1VatPham_TrongDatabase * 60, new byte[World.KichThuoc_Cua1VatPham_TrongDatabase * 60]),
					SqlDBA.MakeInParam("@strItem", SqlDbType.VarBinary, 50, new byte[50])
				});
				DataTable dbtoDataTable2 = DBA.GetDBToDataTable(string.Format("select  *  from  [TBL_StoreOnline]  where  FLD_NAME='{0}'", username), new SqlParameter[] { SqlDBA.MakeInParam("@Username", SqlDbType.VarChar, 30, username) });
				if (dbtoDataTable2 == null)
				{
					dataTable = null;
				}
				else if (dbtoDataTable2.Rows.Count == 0)
				{
					dataTable = null;
				}
				else
				{
					dataTable = dbtoDataTable2;
				}
			}
			return dataTable;
		}

		// Token: 0x06001D3E RID: 7486 RVA: 0x0021C894 File Offset: 0x0021AA94
		public static int SetUserName(string string_0, string string_1, int int_0, byte[] byte_0)
		{
			byte[] array = new byte[73];
			byte[] array2 = new byte[1095];
			byte[] array3 = new byte[2628];
			byte[] array4 = new byte[381];
			byte[] bytes = Buffer.GetBytes(RxjhClass.GetDBItmeId());
			byte[] array5 = new byte[4];
			byte[] bytes2 = Buffer.GetBytes(1);
			switch (int_0)
			{
			case 1:
				array5 = Buffer.GetBytes(100200002);
				break;
			case 2:
				array5 = Buffer.GetBytes(200200002);
				break;
			case 3:
				array5 = Buffer.GetBytes(300200002);
				break;
			case 4:
				array5 = Buffer.GetBytes(400200002);
				break;
			case 5:
				array5 = Buffer.GetBytes(500200002);
				break;
			case 6:
				array5 = Buffer.GetBytes(700200002);
				break;
			case 7:
				array5 = Buffer.GetBytes(800200001);
				break;
			case 8:
				array5 = Buffer.GetBytes(100204001);
				break;
			case 9:
				array5 = Buffer.GetBytes(200204001);
				break;
			case 10:
				array5 = Buffer.GetBytes(900200001);
				break;
			case 11:
				array5 = Buffer.GetBytes(400204001);
				break;
			case 12:
				array5 = Buffer.GetBytes(300204001);
				break;
			case 13:
				array5 = Buffer.GetBytes(500204001);
				break;
			}
			Buffer.BlockCopy(bytes, 0, array, 0, 4);
			Buffer.BlockCopy(array5, 0, array, 8, 4);
			Buffer.BlockCopy(bytes2, 0, array, 12, 4);
			Buffer.BlockCopy(array, 0, array3, 0, 73);
			byte[] bytes3 = Buffer.GetBytes(1);
			if (int_0 == 4 || int_0 == 11)
			{
				Buffer.BlockCopy(Buffer.GetBytes(RxjhClass.GetDBItmeId()), 0, array4, 0, 4);
				Buffer.BlockCopy(Buffer.GetBytes(1000000148), 0, array4, 8, 4);
				Buffer.BlockCopy(bytes3, 0, array4, 12, 4);
				Buffer.BlockCopy(Buffer.GetBytes(0), 0, array4, 20, 4);
				Buffer.BlockCopy(Buffer.GetBytes(RxjhClass.GetDBItmeId()), 0, array4, 73, 4);
				Buffer.BlockCopy(Buffer.GetBytes(1700101), 0, array4, 81, 4);
				Buffer.BlockCopy(bytes3, 0, array4, 85, 4);
				Buffer.BlockCopy(Buffer.GetBytes(0), 0, array4, 93, 4);
				Buffer.BlockCopy(Buffer.GetBytes(RxjhClass.GetDBItmeId()), 0, array4, 146, 4);
				Buffer.BlockCopy(Buffer.GetBytes(World.GoiQua_TrucTuyen), 0, array4, 154, 4);
				Buffer.BlockCopy(bytes3, 0, array4, 158, 4);
			}
			else
			{
				Buffer.BlockCopy(Buffer.GetBytes(RxjhClass.GetDBItmeId()), 0, array4, 0, 4);
				Buffer.BlockCopy(Buffer.GetBytes(1700101), 0, array4, 8, 4);
				Buffer.BlockCopy(bytes3, 0, array4, 12, 4);
				Buffer.BlockCopy(Buffer.GetBytes(0), 0, array4, 20, 4);
				Buffer.BlockCopy(Buffer.GetBytes(RxjhClass.GetDBItmeId()), 0, array4, 73, 4);
				Buffer.BlockCopy(Buffer.GetBytes(World.GoiQua_TrucTuyen), 0, array4, 81, 4);
				Buffer.BlockCopy(bytes3, 0, array4, 85, 4);
				Buffer.BlockCopy(Buffer.GetBytes(0), 0, array4, 93, 4);
			}
			array4[214] = 1;
			Buffer.BlockCopy(Buffer.GetBytes(2000000007), 0, array4, 312, 4);
			Buffer.BlockCopy(array4, 0, array3, 73, 381);
			int num = 0;
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("Select FLD_INDEX FROM TBL_XWWL_Char Where FLD_ID=@FLD_ID", new object[0]), new SqlParameter[] { SqlDBA.MakeInParam("@FLD_ID", SqlDbType.VarChar, 30, string_0) });
			int num2;
			if (dbtoDataTable.Rows.Count >= 4)
			{
				dbtoDataTable.Dispose();
				num2 = -1;
			}
			else
			{
				if (dbtoDataTable.Rows.Count == 0)
				{
					num = 0;
				}
				else
				{
					List<int> list = new List<int>();
					for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
					{
						int num3 = (int)dbtoDataTable.Rows[i]["FLD_INDEX"];
						list.Add(num3);
					}
					for (int j = 0; j < 4; j++)
					{
						if (!list.Contains(j))
						{
							num = j;
							break;
						}
					}
				}
				dbtoDataTable.Dispose();
				int num4 = 0;
				int num5 = 0;
				switch (int_0)
				{
				case 1:
				case 8:
					num4 = 145;
					num5 = 116;
					break;
				case 2:
				case 3:
				case 5:
				case 9:
				case 12:
					num4 = 133;
					num5 = 118;
					break;
				case 4:
					num4 = 124;
					num5 = 116;
					break;
				case 6:
					num4 = 130;
					num5 = 114;
					break;
				case 7:
					num4 = 124;
					num5 = 136;
					break;
				case 10:
					num4 = 145;
					num5 = 116;
					break;
				case 11:
					num4 = 124;
					num5 = 116;
					break;
				case 13:
					num4 = 118;
					num5 = 136;
					break;
				}
				if (DBA.ExeSqlCommand(string.Format("EXEC XWWL_INT_USER_DATA @FLD_ID,@name,@rwid,@zy,@hp,@mp,@coue,@xrwhex,@xrwhex2", new object[0]), new SqlParameter[]
				{
					SqlDBA.MakeInParam("@FLD_ID", SqlDbType.VarChar, 30, string_0),
					SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, string_1),
					SqlDBA.MakeInParam("@rwid", SqlDbType.Int, 0, num),
					SqlDBA.MakeInParam("@zy", SqlDbType.Int, 0, int_0),
					SqlDBA.MakeInParam("@hp", SqlDbType.Int, 0, num4),
					SqlDBA.MakeInParam("@mp", SqlDbType.Int, 0, num5),
					SqlDBA.MakeInParam("@coue", SqlDbType.VarBinary, 10, byte_0),
					SqlDBA.MakeInParam("@xrwhex", SqlDbType.VarBinary, array2.Length, array2),
					SqlDBA.MakeInParam("@xrwhex2", SqlDbType.VarBinary, array3.Length, array3)
				}) == -1)
				{
					num2 = -1;
				}
				else
				{
					num2 = 1;
				}
			}
			return num2;
		}

		// Token: 0x06001D3F RID: 7487 RVA: 0x0021CE08 File Offset: 0x0021B008
		public static int GetCwUserName(string string_0, string string_1, int int_0, long long_0)
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT  Name  FROM  TBL_XWWL_Cw  WHERE  Name=@name", string_0), new SqlParameter[] { SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, string_0) });
			int num;
			if (dbtoDataTable == null)
			{
				num = -1;
			}
			else if (dbtoDataTable.Rows.Count == 0)
			{
				dbtoDataTable.Dispose();
				if (DBA.ExeSqlCommand(string.Format("EXEC  XWWL_INT_Cw_DATA  @zrname,@name,@id,@type,@zb1,@zb2", new object[]
				{
					string_1,
					string_0,
					long_0,
					int_0,
					Converter.ToString(new byte[292]),
					Converter.ToString(new byte[1168])
				}), new SqlParameter[]
				{
					SqlDBA.MakeInParam("@zrname", SqlDbType.VarChar, 30, string_1),
					SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, string_0),
					SqlDBA.MakeInParam("@id", SqlDbType.Int, 0, long_0),
					SqlDBA.MakeInParam("@type", SqlDbType.Int, 0, int_0),
					SqlDBA.MakeInParam("@zb1", SqlDbType.VarBinary, 5 * World.KichThuoc_Cua1VatPham_TrongDatabase, new byte[5 * World.KichThuoc_Cua1VatPham_TrongDatabase]),
					SqlDBA.MakeInParam("@zb2", SqlDbType.VarBinary, 16 * World.KichThuoc_Cua1VatPham_TrongDatabase, new byte[16 * World.KichThuoc_Cua1VatPham_TrongDatabase])
				}) != -1)
				{
					num = 1;
				}
				else
				{
					num = -1;
				}
			}
			else
			{
				dbtoDataTable.Dispose();
				num = -1;
			}
			return num;
		}

		// Token: 0x06001D40 RID: 7488 RVA: 0x0021CF6C File Offset: 0x0021B16C
		public static void DoiMoiBangPhai_VinhDu(string string_0, string string_1, int int_0, int int_1, int int_2, int int_3, int int_4, string string_2)
		{
			try
			{
				SqlParameter[] array = new SqlParameter[]
				{
					SqlDBA.MakeInParam("@rwname", SqlDbType.VarChar, 50, string_0),
					SqlDBA.MakeInParam("@bpname", SqlDbType.VarChar, 50, string_1),
					SqlDBA.MakeInParam("@zx", SqlDbType.Int, 0, int_0),
					SqlDBA.MakeInParam("@leve", SqlDbType.Int, 0, int_1),
					SqlDBA.MakeInParam("@job", SqlDbType.Int, 0, int_2),
					SqlDBA.MakeInParam("@jobleve", SqlDbType.Int, 0, int_3),
					SqlDBA.MakeInParam("@rongyu", SqlDbType.Int, 0, int_4),
					SqlDBA.MakeInParam("@fq", SqlDbType.VarChar, 50, string_2)
				};
				DbPoolClass dbPoolClass = new DbPoolClass
				{
					Conn = DBA.getstrConnection(null),
					Prams = array,
					Sql = "UPDATE_menpai_DATA_New"
				};
				World.SqlPool.Enqueue(dbPoolClass);
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "SaveBangPhai排行SoLieuerror" + ex.Message);
			}
		}

		// Token: 0x06001D41 RID: 7489 RVA: 0x0021D080 File Offset: 0x0021B280
		public static int Set_NguoiVinhDu_SoLieu(int int_0, string string_0, int int_1, int int_2, int int_3, string string_1, string string_2, int int_4)
		{
			DataTable dataTable = RxjhClass.DatDuocBangPhaiSoLieu(string_1);
			if (dataTable != null)
			{
				if (dataTable.Rows.Count > 0)
				{
					string_2 = dataTable.Rows[0]["G_Master"].ToString();
				}
				dataTable.Dispose();
			}
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT  FLD_TenNhanVat  FROM  TBL_VinhDuHeThong  WHERE  FLD_TenNhanVat=@name  and  FLD_TYPE=@lx", string_0, int_0), new SqlParameter[]
			{
				SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, string_0),
				SqlDBA.MakeInParam("@lx", SqlDbType.Int, 0, int_0)
			});
			int num;
			if (dbtoDataTable == null)
			{
				num = -1;
			}
			else if (dbtoDataTable.Rows.Count == 0)
			{
				dbtoDataTable.Dispose();
				if (DBA.ExeSqlCommand(string.Format("EXEC  XWWL_INT_RY_DATA  @lx,@name,@job,@level,@zx,@bpname,@mzname,@jf", new object[] { int_0, string_0, int_1, int_2, int_3, string_1, string_2, int_4 }), new SqlParameter[]
				{
					SqlDBA.MakeInParam("@lx", SqlDbType.Int, 0, int_0),
					SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, string_0),
					SqlDBA.MakeInParam("@job", SqlDbType.Int, 0, int_1),
					SqlDBA.MakeInParam("@level", SqlDbType.Int, 0, int_2),
					SqlDBA.MakeInParam("@zx", SqlDbType.Int, 0, int_3),
					SqlDBA.MakeInParam("@bpname", SqlDbType.VarChar, 30, string_1),
					SqlDBA.MakeInParam("@mzname", SqlDbType.VarChar, 30, string_2),
					SqlDBA.MakeInParam("@jf", SqlDbType.Int, 0, int_4)
				}) != -1)
				{
					num = 1;
				}
				else
				{
					num = -1;
				}
			}
			else
			{
				dbtoDataTable.Dispose();
				if (DBA.ExeSqlCommand(string.Format("UPDATE  TBL_VinhDuHeThong  SET  FLD_DiemSo  =FLD_DiemSo+{0}  WHERE  FLD_TenNhanVat='{1}'  and    FLD_TYPE={2}", int_4, string_0, int_0), "GameServer") != -1)
				{
					num = 1;
				}
				else
				{
					num = -1;
				}
			}
			return num;
		}

		// Token: 0x06001D42 RID: 7490 RVA: 0x0021D27C File Offset: 0x0021B47C
		public static int SetBangPhaiVinhDuSoLieu(string string_0, string string_1, int int_0, int int_1, int int_2, int int_3)
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT  *  FROM  TBL_VinhDuHeThong  WHERE  FLD_TYPE  =  3  and  FLD_BangPhai=@mpname", string_0), new SqlParameter[] { SqlDBA.MakeInParam("@mpname", SqlDbType.VarChar, 30, string_0) });
			int num;
			if (dbtoDataTable == null)
			{
				num = -1;
			}
			else if (dbtoDataTable.Rows.Count == 0)
			{
				dbtoDataTable.Dispose();
				string empty = string.Empty;
				if (DBA.ExeSqlCommand(string.Format("EXEC  XWWL_INT_RY_DATA  @lx,@name,@job,@level,@zx,@bpname,@mzname,@jf", new object[] { 3, empty, int_1, int_0, int_2, string_0, string_1, int_3 }), new SqlParameter[]
				{
					SqlDBA.MakeInParam("@lx", SqlDbType.Int, 0, 3),
					SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, empty),
					SqlDBA.MakeInParam("@job", SqlDbType.Int, 0, int_1),
					SqlDBA.MakeInParam("@level", SqlDbType.Int, 0, int_0),
					SqlDBA.MakeInParam("@zx", SqlDbType.Int, 0, int_2),
					SqlDBA.MakeInParam("@bpname", SqlDbType.VarChar, 30, string_0),
					SqlDBA.MakeInParam("@mzname", SqlDbType.VarChar, 30, string_1),
					SqlDBA.MakeInParam("@jf", SqlDbType.Int, 0, int_3)
				}) != -1)
				{
					num = 1;
				}
				else
				{
					num = -1;
				}
			}
			else
			{
				dbtoDataTable.Dispose();
				if (DBA.ExeSqlCommand(string.Format("UPDATE  TBL_VinhDuHeThong  SET  FLD_DiemSo  =FLD_DiemSo+1  WHERE  FLD_BangPhai='{0}'  and  FLD_TYPE=      3", string_0), "GameServer") != -1)
				{
					num = 1;
				}
				else
				{
					num = -1;
				}
			}
			return num;
		}

		// Token: 0x06001D43 RID: 7491 RVA: 0x0021D410 File Offset: 0x0021B610
		public static DataTable DatDuocDanhSach_TruyenThu(string string_0)
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT  *  FROM  TBL_TruyenThuHeThong  WHERE  NguoiNhanThu_NhatVatTen  =@name", new object[0]), new SqlParameter[] { SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, string_0) });
			DataTable dataTable;
			if (dbtoDataTable == null)
			{
				dataTable = null;
			}
			else if (dbtoDataTable.Rows.Count != 0)
			{
				dataTable = dbtoDataTable;
			}
			else
			{
				dbtoDataTable.Dispose();
				dataTable = null;
			}
			return dataTable;
		}

		// Token: 0x06001D44 RID: 7492 RVA: 0x0021D474 File Offset: 0x0021B674
		public static void SetTruyenThuDaXem(int int_0, int int_1)
		{
			DBA.ExeSqlCommand(string.Format("UPDATE  TBL_TruyenThuHeThong  SET  DanhDauDaXem=@rd  WHERE  ID=@id", new object[0]), new SqlParameter[]
			{
				SqlDBA.MakeInParam("@rd", SqlDbType.Int, 0, int_1),
				SqlDBA.MakeInParam("@id", SqlDbType.Int, 30, int_0)
			});
		}

		// Token: 0x06001D45 RID: 7493 RVA: 0x0000961B File Offset: 0x0000781B
		public static void ThayDoiHonNhan_TrangThai(string string_0, int int_0)
		{
			DBA.ExeSqlCommand(string.Format("UPDATE  TBL_XWWL_Char  SET  FLD_MARITAL_STATUS={1}  WHERE  FLD_NAME='{0}'", string_0, int_0));
		}

		// Token: 0x06001D46 RID: 7494 RVA: 0x0021D4C8 File Offset: 0x0021B6C8
		public static void LyHonTrangThai(string string_0)
		{
			DBA.ExeSqlCommand(string.Format("UPDATE  TBL_XWWL_Char  SET  FLD_QlNAME='{1}',FLD_QlDu={2},FLD_LOVE_WORD='{3}',FLD_MARITAL_STATUS={4},FLD_MARRIED={5}  WHERE  FLD_NAME='{0}'", new object[]
			{
				string_0,
				string.Empty,
				0,
				string.Empty,
				0,
				0
			}));
		}

		// Token: 0x06001D47 RID: 7495 RVA: 0x0021D51C File Offset: 0x0021B71C
		public static void CreateBiography(string string_0, string string_1, int int_0, string string_2, int int_1)
		{
			DBA.GetDBValue_3(string.Format("EXEC  INT_CS_DATA_New  @fname,  @sname,  @msg,  @npcid,@type", new object[0]), new SqlParameter[]
			{
				SqlDBA.MakeInParam("@fname", SqlDbType.VarChar, 30, string_0),
				SqlDBA.MakeInParam("@sname", SqlDbType.VarChar, 30, string_1),
				SqlDBA.MakeInParam("@msg", SqlDbType.VarChar, 2000, string_2),
				SqlDBA.MakeInParam("@npcid", SqlDbType.Int, 0, int_0),
				SqlDBA.MakeInParam("@type", SqlDbType.Int, 0, int_1)
			});
		}

		// Token: 0x06001D48 RID: 7496 RVA: 0x0021D5AC File Offset: 0x0021B7AC
		public static DataTable DatDuocTenNhanVatWord(string string_0)
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT  *  FROM  TBL_XWWL_Char  WHERE  FLD_NAME  =  @name", new object[0]), new SqlParameter[] { SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, string_0) });
			DataTable dataTable;
			if (dbtoDataTable == null)
			{
				dataTable = null;
			}
			else if (dbtoDataTable.Rows.Count != 0)
			{
				dataTable = dbtoDataTable;
			}
			else
			{
				dataTable = null;
			}
			return dataTable;
		}

		// Token: 0x06001D49 RID: 7497 RVA: 0x0021D608 File Offset: 0x0021B808
		public static void TaoMoi_BangPhaiVinhDu(string string_0, string string_1, int int_0, int int_1, int int_2, int int_3, int int_4, string string_2)
		{
			DBA.ExeSqlCommand(string.Format("EXEC  INT_menpai_DATA_New  @rwname,  @bpname,@zx,  @leve,@job,@jobleve,@rongyu,@fq", new object[0]), new SqlParameter[]
			{
				SqlDBA.MakeInParam("@rwname", SqlDbType.VarChar, 50, string_0),
				SqlDBA.MakeInParam("@bpname", SqlDbType.VarChar, 50, string_1),
				SqlDBA.MakeInParam("@zx", SqlDbType.Int, 0, int_0),
				SqlDBA.MakeInParam("@leve", SqlDbType.Int, 0, int_1),
				SqlDBA.MakeInParam("@job", SqlDbType.Int, 0, int_2),
				SqlDBA.MakeInParam("@jobleve", SqlDbType.Int, 0, int_3),
				SqlDBA.MakeInParam("@rongyu", SqlDbType.Int, 0, int_4),
				SqlDBA.MakeInParam("@fq", SqlDbType.VarChar, 50, string_2)
			});
		}

		// Token: 0x06001D4A RID: 7498 RVA: 0x0021D6D4 File Offset: 0x0021B8D4
		public static DataTable DatDuocBangPhaiVinhDuSoLieu(string string_0, string string_1)
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT  *  FROM  VinhDuBangPhaiXepHang  WHERE  FLD_BP  =  @name  and  FLD_FQ=@fq", new object[0]), new SqlParameter[]
			{
				SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, string_0),
				SqlDBA.MakeInParam("@fq", SqlDbType.VarChar, 30, string_1)
			});
			DataTable dataTable;
			if (dbtoDataTable == null)
			{
				dataTable = null;
			}
			else if (dbtoDataTable.Rows.Count != 0)
			{
				dataTable = dbtoDataTable;
			}
			else
			{
				dataTable = null;
			}
			return dataTable;
		}

		// Token: 0x06001D4B RID: 7499 RVA: 0x0021D744 File Offset: 0x0021B944
		public static DataTable DatDuocMasterData(string string_0)
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT  *  FROM  TBL_SuDoSoLieu  WHERE  FLD_TNAME  =@name", new object[0]), new SqlParameter[] { SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, string_0) });
			DataTable dataTable;
			if (dbtoDataTable == null)
			{
				dataTable = null;
			}
			else if (dbtoDataTable.Rows.Count != 0)
			{
				dataTable = dbtoDataTable;
			}
			else
			{
				dataTable = null;
			}
			return dataTable;
		}

		// Token: 0x06001D4C RID: 7500 RVA: 0x0021D7A0 File Offset: 0x0021B9A0
		public static DataTable DatDuocApprenticeData(string string_0)
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT  *  FROM  TBL_SuDoSoLieu  WHERE  FLD_SNAME  =@name", new object[0]), new SqlParameter[] { SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, string_0) });
			DataTable dataTable;
			if (dbtoDataTable == null)
			{
				dataTable = null;
			}
			else if (dbtoDataTable.Rows.Count != 0)
			{
				dataTable = dbtoDataTable;
			}
			else
			{
				dataTable = null;
			}
			return dataTable;
		}

		// Token: 0x06001D4D RID: 7501 RVA: 0x0021D7FC File Offset: 0x0021B9FC
		public static int TaoMoiQuanHeSuDo(string string_0, string string_1, int int_0, int int_1)
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT  FLD_TNAME  FROM  TBL_SuDoSoLieu  WHERE  FLD_TNAME=@name", string_0), new SqlParameter[] { SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, string_0) });
			int num;
			if (dbtoDataTable == null)
			{
				num = -1;
			}
			else if (dbtoDataTable.Rows.Count == 0)
			{
				dbtoDataTable.Dispose();
				if (DBA.ExeSqlCommand(string.Format("EXEC  INT_St_DATA  @sname,@tname,@tlevel,@index", new object[] { string_1, string_0, int_0, int_1 }), new SqlParameter[]
				{
					SqlDBA.MakeInParam("@sname", SqlDbType.VarChar, 30, string_1),
					SqlDBA.MakeInParam("@tname", SqlDbType.VarChar, 30, string_0),
					SqlDBA.MakeInParam("@tlevel", SqlDbType.Int, 0, int_0),
					SqlDBA.MakeInParam("@index", SqlDbType.Int, 0, int_1)
				}) != -1)
				{
					num = 1;
				}
				else
				{
					num = -1;
				}
			}
			else
			{
				dbtoDataTable.Dispose();
				num = -1;
			}
			return num;
		}

		// Token: 0x06001D4E RID: 7502 RVA: 0x0021D8F4 File Offset: 0x0021BAF4
		public static int GiaiTruQuanHeThayTro(string string_0, string string_1)
		{
			int num;
			if (DBA.ExeSqlCommand(string.Format("delete  [TBL_SuDoSoLieu]  WHERE  FLD_TNAME  ='{0}'  and  FLD_SNAME='{1}'", string_0, string_1), "GameServer") != -1)
			{
				num = 1;
			}
			else
			{
				num = -1;
			}
			return num;
		}

		// Token: 0x06001D4F RID: 7503 RVA: 0x0021D928 File Offset: 0x0021BB28
		public static int LayDuocCongHienKinhNghiem(string string_0, string string_1)
		{
			int num = 0;
			int num2;
			try
			{
				DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT  FLD_SuPhu  from  [TBL_XWWL_Char]  where  FLD_NAME  ='{0}'", string_1));
				if (dbtoDataTable == null)
				{
					num2 = num;
				}
				else
				{
					if (dbtoDataTable.Rows.Count > 0)
					{
						byte[] array = new byte[28];
						byte[] array2 = (byte[])dbtoDataTable.Rows[0]["FLD_SuPhu"];
						Buffer.BlockCopy(array2, 0, array, 0, array2.Length);
						byte[] array3 = new byte[16];
						Buffer.BlockCopy(array, 0, array3, 0, 16);
						if (Encoding.Default.GetString(array3).Replace("\0", string.Empty).Trim() == string_0)
						{
							int num3 = Buffer.ToInt32(array, 18);
							if (num3 <= 0)
							{
								dbtoDataTable.Dispose();
								return 0;
							}
							num += num3;
							array[18] = 0;
							array[19] = 0;
							array[20] = 0;
							array[21] = 0;
							DBA.ExeSqlCommand(string.Format("UPDATE  [TBL_XWWL_Char]  set  FLD_SuPhu=@sf  where  FLD_NAME  =@name", new object[0]), new SqlParameter[]
							{
								SqlDBA.MakeInParam("@sf", SqlDbType.VarBinary, 28, array),
								SqlDBA.MakeInParam("@name", SqlDbType.VarChar, string_1.Length, string_1)
							});
						}
					}
					dbtoDataTable.Dispose();
					num2 = num;
				}
			}
			catch
			{
				num2 = 0;
			}
			return num2;
		}

		// Token: 0x06001D50 RID: 7504 RVA: 0x0021DA84 File Offset: 0x0021BC84
		public static void GhiLogDelItem(int maItem, int idItem, string levelItem, Players player, int TrangThai = 0)
		{
			DBA.ExeSqlCommand(string.Format("INSERT INTO Log_DeleteItem (MaItem,IDItem,LevelItem,Username,TrangThai) VALUES ('{0}','{1}','{2}','{3}','{4}')", new object[] { maItem, idItem, levelItem, player.UserName, TrangThai }));
		}

		// Token: 0x04001517 RID: 5399
		private static ItmesIDClass itmesIDClass_0 = new ItmesIDClass();
	}
}
