using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using RxjhServer.DbClss;

namespace RxjhServer
{
	// Token: 0x0200005A RID: 90
	public partial class Form2 : Form
	{
		// Token: 0x0600054E RID: 1358 RVA: 0x00003C6B File Offset: 0x00001E6B
		public Form2()
		{
			this.InitializeComponent();
		}

		// Token: 0x0600054F RID: 1359 RVA: 0x00033878 File Offset: 0x00031A78
		public static void FlushAll1()
		{
			int num = 0;
			Form1.WriteLine(100, "XoaBoNhanVatSoLieu started");
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("select * from TBL_XWWL_Char", new object[0]));
			bool flag = dbtoDataTable != null;
			bool flag2 = flag;
			if (flag2)
			{
				Form1.WriteLine(100, "Shared charactersSoLieu" + dbtoDataTable.Rows.Count.ToString());
				for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
				{
					bool flag3 = (int)DBA.GetDBValue_3(string.Format("select count(*) from TBL_ACCOUNT where FLD_ID='{0}'", dbtoDataTable.Rows[i]["FLD_ID"]), "rxjhaccount") >= 1;
					bool flag4 = !flag3;
					if (flag4)
					{
						num++;
						string[] array = new string[5];
						array[0] = "XoaBoNhanVat[";
						array[1] = dbtoDataTable.Rows[i]["FLD_ID"].ToString();
						array[2] = "] [";
						string[] array2 = array;
						object obj = dbtoDataTable.Rows[i]["FLD_NAME"];
						array2[3] = ((obj != null) ? obj.ToString() : null);
						array2[4] = "]";
						Form1.WriteLine(100, string.Concat(array2));
						DBA.ExeSqlCommand(string.Format("DELETE FROM TBL_XWWL_Char WHERE FLD_NAME  ='{0}'", dbtoDataTable.Rows[i]["FLD_NAME"].ToString()));
						DBA.ExeSqlCommand(string.Format("DELETE FROM TBL_XWWL_warehouse WHERE FLD_NAME  ='{0}'", dbtoDataTable.Rows[i]["FLD_NAME"].ToString()));
						DataTable dbtoDataTable2 = DBA.GetDBToDataTable(string.Format("select * from TBL_XWWL_GuildMember WHERE FLD_NAME ='{0}'", dbtoDataTable.Rows[i]["FLD_NAME"].ToString()));
						bool flag5 = dbtoDataTable2 == null;
						bool flag6 = !flag5;
						if (flag6)
						{
							bool flag7 = dbtoDataTable2.Rows.Count > 0;
							bool flag8 = flag7;
							if (flag8)
							{
								bool flag9 = Buffer.IsEquals(dbtoDataTable2.Rows[0]["leve"].ToString(), "6");
								bool flag10 = flag9;
								if (flag10)
								{
									object obj2 = dbtoDataTable2.Rows[0]["G_Name"];
									Form1.WriteLine(100, "Remove BangPhai" + ((obj2 != null) ? obj2.ToString() : null));
									DBA.ExeSqlCommand(string.Format("DELETE FROM TBL_XWWL_Guild WHERE G_Name  ='{0}'", dbtoDataTable2.Rows[0]["G_Name"].ToString()));
									DBA.ExeSqlCommand(string.Format("DELETE FROM TBL_XWWL_GuildMember WHERE G_Name  ='{0}'", dbtoDataTable2.Rows[0]["G_Name"].ToString()));
								}
								else
								{
									DBA.ExeSqlCommand(string.Format("DELETE FROM TBL_XWWL_GuildMember WHERE FLD_NAME  ='{0}'", dbtoDataTable.Rows[i]["FLD_NAME"].ToString()));
								}
							}
							dbtoDataTable2.Dispose();
						}
					}
				}
				dbtoDataTable.Dispose();
			}
			Form1.WriteLine(100, "XoaBoNhanVatSoLieu completed" + num.ToString());
		}

		// Token: 0x06000550 RID: 1360 RVA: 0x00033BB0 File Offset: 0x00031DB0
		public static void FlushAll2()
		{
			int num = 0;
			Form1.WriteLine(100, "XoaBoNhanVatWarehouseSoLieuStared");
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("select * from TBL_XWWL_warehouse", new object[0]));
			bool flag = dbtoDataTable != null;
			bool flag2 = flag;
			if (flag2)
			{
				Form1.WriteLine(100, "SharedCharactersSoLieu" + dbtoDataTable.Rows.Count.ToString());
				for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
				{
					DataTable dbtoDataTable2 = DBA.GetDBToDataTable(string.Format("select * from TBL_XWWL_Char where FLD_NAME='{0}'", dbtoDataTable.Rows[i]["FLD_NAME"]));
					bool flag3 = dbtoDataTable2.Rows.Count < 1;
					bool flag4 = flag3;
					if (flag4)
					{
						num++;
						string[] array = new string[5];
						array[0] = "XoaBoNhanVatWarehouse[";
						array[1] = dbtoDataTable.Rows[i]["FLD_ID"].ToString();
						array[2] = "] [";
						string[] array2 = array;
						object obj = dbtoDataTable.Rows[i]["FLD_NAME"];
						array2[3] = ((obj != null) ? obj.ToString() : null);
						array2[4] = "]";
						Form1.WriteLine(100, string.Concat(array2));
						DBA.ExeSqlCommand(string.Format("DELETE FROM TBL_XWWL_warehouse WHERE FLD_ID='{0}'and FLD_NAME  ='{1}'", dbtoDataTable.Rows[i]["FLD_ID"].ToString(), dbtoDataTable.Rows[i]["FLD_NAME"].ToString()));
					}
					else
					{
						bool flag5 = dbtoDataTable2.Rows[0]["FLD_ID"].ToString() != dbtoDataTable.Rows[i]["FLD_ID"].ToString();
						bool flag6 = flag5;
						if (flag6)
						{
							num++;
							string[] array3 = new string[5];
							array3[0] = "XoaBoNhanVatWarehouse[";
							array3[1] = dbtoDataTable.Rows[i]["FLD_ID"].ToString();
							array3[2] = "] [";
							string[] array4 = array3;
							object obj2 = dbtoDataTable.Rows[i]["FLD_NAME"];
							array4[3] = ((obj2 != null) ? obj2.ToString() : null);
							array4[4] = "]";
							Form1.WriteLine(100, string.Concat(array4));
							DBA.ExeSqlCommand(string.Format("DELETE FROM TBL_XWWL_warehouse WHERE FLD_ID='{0}'and FLD_NAME  ='{1}'", dbtoDataTable.Rows[i]["FLD_ID"].ToString(), dbtoDataTable.Rows[i]["FLD_NAME"].ToString()));
						}
					}
					dbtoDataTable2.Dispose();
				}
				dbtoDataTable.Dispose();
			}
			Form1.WriteLine(100, "XoaBoNhanVatWarehouseSoLieu completed" + num.ToString());
		}

		// Token: 0x06000551 RID: 1361 RVA: 0x00033E9C File Offset: 0x0003209C
		public static void FlushAll3()
		{
			int num = 0;
			Form1.WriteLine(100, "Delete Zonghe Warehouse to start");
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("select * from TBL_XWWL_PublicWarehouse", new object[0]));
			bool flag = dbtoDataTable != null;
			bool flag2 = flag;
			if (flag2)
			{
				Form1.WriteLine(100, "Total Zonghe WarehouseSoLieu" + dbtoDataTable.Rows.Count.ToString());
				for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
				{
					bool flag3 = (int)DBA.GetDBValue_3(string.Format("select count(*) from TBL_ACCOUNT where FLD_ID='{0}'", dbtoDataTable.Rows[i]["FLD_ID"]), "rxjhaccount") < 1;
					bool flag4 = flag3;
					if (flag4)
					{
						num++;
						Form1.WriteLine(100, "Remove Zonghe Warehouse[" + dbtoDataTable.Rows[i]["FLD_ID"].ToString() + "]");
						DBA.ExeSqlCommand(string.Format("DELETE FROM TBL_XWWL_PublicWarehouse WHERE FLD_ID  ='{0}'", dbtoDataTable.Rows[i]["FLD_ID"].ToString()));
					}
				}
				dbtoDataTable.Dispose();
			}
			Form1.WriteLine(100, "Delete Zonghe Warehouse completed" + num.ToString());
		}

		// Token: 0x06000552 RID: 1362 RVA: 0x00033FF0 File Offset: 0x000321F0
		public static void FlushAll4()
		{
			int num = 0;
			Form1.WriteLine(100, "Remove BangPhaiSoLieu to start");
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("select * from TBL_XWWL_Guild", new object[0]));
			bool flag = dbtoDataTable != null;
			bool flag2 = flag;
			if (flag2)
			{
				Form1.WriteLine(100, "Shared charactersSoLieu" + dbtoDataTable.Rows.Count.ToString());
				for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
				{
					DataTable dbtoDataTable2 = DBA.GetDBToDataTable(string.Format("select * from TBL_XWWL_Char where FLD_NAME='{0}'", dbtoDataTable.Rows[i]["G_Master"]));
					bool flag3 = dbtoDataTable2.Rows.Count < 1;
					bool flag4 = flag3;
					if (flag4)
					{
						num++;
						string[] array = new string[5];
						array[0] = "Remove BangPhai[";
						array[1] = dbtoDataTable.Rows[i]["G_Name"].ToString();
						array[2] = "] [";
						string[] array2 = array;
						object obj = dbtoDataTable.Rows[i]["G_Master"];
						array2[3] = ((obj != null) ? obj.ToString() : null);
						array2[4] = "]";
						Form1.WriteLine(100, string.Concat(array2));
						DBA.ExeSqlCommand(string.Format("DELETE FROM TBL_XWWL_Guild WHERE G_Name  ='{0}'", dbtoDataTable.Rows[i]["G_Name"].ToString()));
						DBA.ExeSqlCommand(string.Format("DELETE FROM TBL_XWWL_GuildMember WHERE G_Name  ='{0}'", dbtoDataTable.Rows[i]["G_Name"].ToString()));
					}
					dbtoDataTable2.Dispose();
				}
				dbtoDataTable.Dispose();
			}
			Form1.WriteLine(100, "Remove BangPhaiSoLieu done" + num.ToString());
			Form2.FlushAll5();
		}

		// Token: 0x06000553 RID: 1363 RVA: 0x000341D4 File Offset: 0x000323D4
		public static void FlushAll5()
		{
			int num = 0;
			Form1.WriteLine(100, "Remove BangPhaiSoLieu to start");
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("select * from TBL_XWWL_GuildMember", new object[0]));
			bool flag = dbtoDataTable != null;
			bool flag2 = flag;
			if (flag2)
			{
				Form1.WriteLine(100, "Shared by BangPhaiSoLieu" + dbtoDataTable.Rows.Count.ToString());
				for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
				{
					DataTable dbtoDataTable2 = DBA.GetDBToDataTable(string.Format("select * from TBL_XWWL_Char where FLD_NAME='{0}'", dbtoDataTable.Rows[i]["FLD_NAME"]));
					bool flag3 = dbtoDataTable2.Rows.Count < 1;
					bool flag4 = flag3;
					if (flag4)
					{
						num++;
						bool flag5 = dbtoDataTable.Rows[0]["leve"].ToString() == "6";
						bool flag6 = flag5;
						if (flag6)
						{
							object obj = dbtoDataTable.Rows[i]["G_Name"];
							Form1.WriteLine(100, "Remove BangPhai" + ((obj != null) ? obj.ToString() : null));
							DBA.ExeSqlCommand(string.Format("DELETE FROM TBL_XWWL_Guild WHERE G_Name  ='{0}'", dbtoDataTable.Rows[0]["G_Name"].ToString()));
							DBA.ExeSqlCommand(string.Format("DELETE FROM TBL_XWWL_GuildMember WHERE G_Name  ='{0}'", dbtoDataTable.Rows[0]["G_Name"].ToString()));
						}
						else
						{
							object obj2 = dbtoDataTable.Rows[i]["G_Name"];
							Form1.WriteLine(100, "Remove BangPhai" + ((obj2 != null) ? obj2.ToString() : null) + "    " + dbtoDataTable.Rows[i]["FLD_NAME"].ToString());
							DBA.ExeSqlCommand(string.Format("DELETE FROM TBL_XWWL_GuildMember WHERE FLD_NAME  ='{0}'", dbtoDataTable.Rows[i]["FLD_NAME"].ToString()));
						}
					}
					dbtoDataTable2.Dispose();
				}
				dbtoDataTable.Dispose();
			}
			Form1.WriteLine(100, "Remove BangPhaiSoLieu done" + num.ToString());
		}

		// Token: 0x06000554 RID: 1364 RVA: 0x00034428 File Offset: 0x00032628
		private void Form2_Load(object sender, EventArgs e)
		{
			this.listView2.ListViewItemSorter = new ListViewColumnSorter();
			ListView listView = this.listView2;
			ColumnClickEventHandler columnClickEventHandler;
			if ((columnClickEventHandler = Form2.from2view.__ListView_ColumnClick) == null)
			{
				columnClickEventHandler = (Form2.from2view.__ListView_ColumnClick = new ColumnClickEventHandler(ListViewHelper.ListView_ColumnClick));
			}
			listView.ColumnClick += columnClickEventHandler;
			foreach (X_Mat_Dat_Vat_Pham_Loai x_Mat_Dat_Vat_Pham_Loai in World.ItmeTeM.Values)
			{
				try
				{
					string[] array = new string[17];
					try
					{
						array[0] = BitConverter.ToInt64(x_Mat_Dat_Vat_Pham_Loai.VatPham.ItemGlobal_ID, 0).ToString();
						array[1] = Buffer.ToInt32(x_Mat_Dat_Vat_Pham_Loai.VatPham.VatPham_ID, 0).ToString();
						array[2] = x_Mat_Dat_Vat_Pham_Loai.VatPham.DatDuocVatPhamTen_XungHao();
						array[3] = x_Mat_Dat_Vat_Pham_Loai.Rxjh_Map.ToString();
						array[4] = x_Mat_Dat_Vat_Pham_Loai.Rxjh_X.ToString();
						array[5] = x_Mat_Dat_Vat_Pham_Loai.Rxjh_Y.ToString();
						array[6] = x_Mat_Dat_Vat_Pham_Loai.VatPham.FLD_MAGIC0.ToString();
						array[7] = x_Mat_Dat_Vat_Pham_Loai.VatPham.FLD_MAGIC1.ToString();
						array[8] = x_Mat_Dat_Vat_Pham_Loai.VatPham.FLD_MAGIC2.ToString();
						array[9] = x_Mat_Dat_Vat_Pham_Loai.VatPham.FLD_MAGIC3.ToString();
						array[10] = x_Mat_Dat_Vat_Pham_Loai.VatPham.FLD_MAGIC4.ToString();
						array[11] = x_Mat_Dat_Vat_Pham_Loai.VatPham_QuyenUuTien.UserName;
					}
					catch
					{
						array[0] = BitConverter.ToInt64(x_Mat_Dat_Vat_Pham_Loai.VatPham.ItemGlobal_ID, 0).ToString();
						string text = (array[1] = Buffer.ToInt32(x_Mat_Dat_Vat_Pham_Loai.VatPham.VatPham_ID, 0).ToString());
						array[2] = x_Mat_Dat_Vat_Pham_Loai.VatPham.DatDuocVatPhamTen_XungHao();
						text = (array[3] = x_Mat_Dat_Vat_Pham_Loai.Rxjh_Map.ToString());
						text = (array[4] = x_Mat_Dat_Vat_Pham_Loai.Rxjh_X.ToString());
						text = (array[5] = x_Mat_Dat_Vat_Pham_Loai.Rxjh_Y.ToString());
						text = (array[6] = x_Mat_Dat_Vat_Pham_Loai.VatPham.FLD_MAGIC0.ToString());
						text = (array[7] = x_Mat_Dat_Vat_Pham_Loai.VatPham.FLD_MAGIC1.ToString());
						text = (array[8] = x_Mat_Dat_Vat_Pham_Loai.VatPham.FLD_MAGIC2.ToString());
						text = (array[9] = x_Mat_Dat_Vat_Pham_Loai.VatPham.FLD_MAGIC3.ToString());
						text = (array[10] = x_Mat_Dat_Vat_Pham_Loai.VatPham.FLD_MAGIC4.ToString());
					}
					this.listView2.Items.Insert(this.listView2.Items.Count, new ListViewItem(array));
				}
				catch
				{
				}
			}
		}

		// Token: 0x0200005B RID: 91
		[CompilerGenerated]
		private static class from2view
		{
			// Token: 0x04000313 RID: 787
			public static ColumnClickEventHandler __ListView_ColumnClick;
		}
	}
}
