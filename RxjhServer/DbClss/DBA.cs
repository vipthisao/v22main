using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace RxjhServer.DbClss
{
	// Token: 0x02000153 RID: 339
	public class DBA
	{
		// Token: 0x06001CE7 RID: 7399 RVA: 0x00219CB4 File Offset: 0x00217EB4
		public static void serlog(string string_0)
		{
			string sqlJl = World.SqlJl;
			bool flag = sqlJl.Length != 0;
			if (flag)
			{
				string text = sqlJl;
				char[] array = new char[] { '|' };
				string[] array2 = text.Split(array);
				foreach (string text2 in array2)
				{
					bool flag2 = string_0.ToLower().IndexOf(text2.ToLower()) != -1;
					if (flag2)
					{
						Form1.WriteLine(99, string_0);
					}
				}
			}
		}

		// Token: 0x06001CE8 RID: 7400 RVA: 0x00219D38 File Offset: 0x00217F38
		public static void serlog(string string_0, SqlParameter[] sqlParameter_0)
		{
			string sqlJl = World.SqlJl;
			bool flag = sqlJl.Length != 0;
			if (flag)
			{
				string[] array = sqlJl.Split(new char[] { '|' });
				for (int i = 0; i < array.Length; i++)
				{
					bool flag2 = string_0.ToLower().IndexOf(array[i].ToLower()) != -1;
					if (flag2)
					{
						Form1.WriteLine(99, string_0);
					}
				}
				for (int j = 0; j < array.Length; j++)
				{
					foreach (SqlParameter sqlParameter in sqlParameter_0)
					{
						bool flag3 = sqlParameter.SqlValue.ToString().ToLower().IndexOf(array[j].ToLower()) != -1;
						if (flag3)
						{
							Form1.WriteLine(99, string_0 + " " + sqlParameter.SqlValue.ToString());
						}
					}
				}
			}
		}

		// Token: 0x06001CE9 RID: 7401 RVA: 0x00219E3C File Offset: 0x0021803C
		public static void Setlog(string string_0, SqlParameter[] sqlParameter_0, Exception exception_0)
		{
			Form1.WriteLine(100, "-----------DBASoLieu层_错误-----------");
			Form1.WriteLine(100, string_0);
			bool flag = sqlParameter_0 != null;
			if (flag)
			{
				foreach (SqlParameter sqlParameter in sqlParameter_0)
				{
					Form1.WriteLine(100, sqlParameter.SqlValue.ToString());
				}
			}
			Form1.WriteLine(100, exception_0.Message);
		}

		// Token: 0x06001CEA RID: 7402 RVA: 0x00219EA4 File Offset: 0x002180A4
		public static string getstrConnection(string string_0)
		{
			string text;
			try
			{
				bool flag = string_0 == null;
				if (flag)
				{
					string_0 = "GameServer";
				}
				DbClass dbClass;
				text = (World.Db.TryGetValue(string_0, out dbClass) ? dbClass.SqlConnect : null);
			}
			catch
			{
				text = null;
			}
			return text;
		}

		// Token: 0x06001CEB RID: 7403 RVA: 0x00219EFC File Offset: 0x002180FC
		public static int ExeSqlCommand(string string_0, SqlParameter[] sqlParameter_0)
		{
			DBA.serlog(string_0, sqlParameter_0);
			int num2;
			using (SqlConnection sqlConnection = new SqlConnection(DBA.getstrConnection(null)))
			{
				using (SqlCommand sqlCommand = SqlDBA.CreateCommandSql(sqlConnection, string_0, sqlParameter_0))
				{
					int num = -1;
					try
					{
						sqlConnection.Open();
					}
					catch
					{
						return -1;
					}
					try
					{
						num = sqlCommand.ExecuteNonQuery();
					}
					catch (Exception ex)
					{
						DBA.Setlog(string_0, sqlParameter_0, ex);
					}
					sqlCommand.Dispose();
					sqlConnection.Close();
					sqlConnection.Dispose();
					num2 = num;
				}
			}
			return num2;
		}

		// Token: 0x06001CEC RID: 7404 RVA: 0x00219FC8 File Offset: 0x002181C8
		public static int ExeSqlCommand(string string_0, SqlParameter[] sqlParameter_0, string string_1)
		{
			DBA.serlog(string_0, sqlParameter_0);
			int num2;
			using (SqlConnection sqlConnection = new SqlConnection(DBA.getstrConnection(string_1)))
			{
				using (SqlCommand sqlCommand = SqlDBA.CreateCommandSql(sqlConnection, string_0, sqlParameter_0))
				{
					int num = -1;
					try
					{
						sqlConnection.Open();
					}
					catch
					{
						return -1;
					}
					try
					{
						num = sqlCommand.ExecuteNonQuery();
					}
					catch (Exception ex)
					{
						DBA.Setlog(string_0, sqlParameter_0, ex);
					}
					sqlCommand.Dispose();
					sqlConnection.Close();
					sqlConnection.Dispose();
					num2 = num;
				}
			}
			return num2;
		}

		// Token: 0x06001CED RID: 7405 RVA: 0x0021A094 File Offset: 0x00218294
		public static int ExeSqlCommand(string string_0)
		{
			DBA.serlog(string_0);
			int num2;
			using (SqlConnection sqlConnection = new SqlConnection(DBA.getstrConnection(null)))
			{
				using (SqlCommand sqlCommand = new SqlCommand(string_0, sqlConnection))
				{
					int num = -1;
					try
					{
						sqlConnection.Open();
					}
					catch
					{
						return -1;
					}
					try
					{
						num = sqlCommand.ExecuteNonQuery();
					}
					catch (Exception ex)
					{
						DBA.Setlog(string_0, null, ex);
					}
					sqlCommand.Dispose();
					sqlConnection.Close();
					sqlConnection.Dispose();
					num2 = num;
				}
			}
			return num2;
		}

		// Token: 0x06001CEE RID: 7406 RVA: 0x0021A160 File Offset: 0x00218360
		public static int ExeSqlCommand(string string_0, string string_1)
		{
			DBA.serlog(string_0);
			int num2;
			using (SqlConnection sqlConnection = new SqlConnection(DBA.getstrConnection(string_1)))
			{
				using (SqlCommand sqlCommand = new SqlCommand(string_0, sqlConnection))
				{
					int num = -1;
					try
					{
						sqlConnection.Open();
					}
					catch
					{
						return -1;
					}
					try
					{
						num = sqlCommand.ExecuteNonQuery();
					}
					catch (Exception ex)
					{
						DBA.Setlog(string_0, null, ex);
					}
					sqlCommand.Dispose();
					sqlConnection.Close();
					sqlConnection.Dispose();
					num2 = num;
				}
			}
			return num2;
		}

		// Token: 0x06001CEF RID: 7407 RVA: 0x0021A22C File Offset: 0x0021842C
		public static int ExeSqlCommand(string string_0, ref Exception exception_0, string string_1)
		{
			DBA.serlog(string_0);
			int num2;
			using (SqlConnection sqlConnection = new SqlConnection(DBA.getstrConnection(null)))
			{
				using (SqlCommand sqlCommand = new SqlCommand(string_0, sqlConnection))
				{
					try
					{
						sqlConnection.Open();
					}
					catch (Exception ex)
					{
						exception_0 = ex;
						return -1;
					}
					int num = sqlCommand.ExecuteNonQuery();
					sqlCommand.Dispose();
					sqlConnection.Close();
					sqlConnection.Dispose();
					num2 = num;
				}
			}
			return num2;
		}

		// Token: 0x06001CF0 RID: 7408 RVA: 0x0021A2D8 File Offset: 0x002184D8
		public static DataTable GetDBToDataTable(string string_0, SqlParameter[] sqlParameter_0)
		{
			DBA.serlog(string_0, sqlParameter_0);
			DataTable dataTable2;
			using (SqlConnection sqlConnection = new SqlConnection(DBA.getstrConnection(null)))
			{
				using (SqlDataAdapter sqlDataAdapter = new SqlDataAdapter())
				{
					SqlCommand sqlCommand = (sqlDataAdapter.SelectCommand = SqlDBA.CreateCommandSql(sqlConnection, string_0, sqlParameter_0));
					using (sqlCommand)
					{
						try
						{
							sqlConnection.Open();
						}
						catch (Exception ex)
						{
							Form1.WriteLine(100, "DBASoLieu层_错误" + ex.Message + " " + string_0);
							return null;
						}
						DataTable dataTable = new DataTable();
						try
						{
							sqlDataAdapter.Fill(dataTable);
						}
						catch (Exception ex2)
						{
							DBA.Setlog(string_0, sqlParameter_0, ex2);
						}
						sqlDataAdapter.Dispose();
						sqlConnection.Close();
						sqlConnection.Dispose();
						dataTable2 = dataTable;
					}
				}
			}
			return dataTable2;
		}

		// Token: 0x06001CF1 RID: 7409 RVA: 0x0021A3FC File Offset: 0x002185FC
		public static DataTable GetDBToDataTable(string string_0, SqlParameter[] sqlParameter_0, string string_1)
		{
			DBA.serlog(string_0, sqlParameter_0);
			DataTable dataTable2;
			using (SqlConnection sqlConnection = new SqlConnection(DBA.getstrConnection(string_1)))
			{
				using (SqlDataAdapter sqlDataAdapter = new SqlDataAdapter())
				{
					SqlCommand sqlCommand = (sqlDataAdapter.SelectCommand = SqlDBA.CreateCommandSql(sqlConnection, string_0, sqlParameter_0));
					using (sqlCommand)
					{
						try
						{
							sqlConnection.Open();
						}
						catch (Exception ex)
						{
							Form1.WriteLine(100, "DBASoLieu层_错误" + ex.Message + " " + string_0);
							return null;
						}
						DataTable dataTable = new DataTable();
						try
						{
							sqlDataAdapter.Fill(dataTable);
						}
						catch (Exception ex2)
						{
							DBA.Setlog(string_0, sqlParameter_0, ex2);
						}
						sqlDataAdapter.Dispose();
						sqlConnection.Close();
						sqlConnection.Dispose();
						dataTable2 = dataTable;
					}
				}
			}
			return dataTable2;
		}

		// Token: 0x06001CF2 RID: 7410 RVA: 0x0021A520 File Offset: 0x00218720
		public static DataTable GetDBToDataTable(string string_0)
		{
			DBA.serlog(string_0);
			DataTable dataTable2;
			using (SqlConnection sqlConnection = new SqlConnection(DBA.getstrConnection(null)))
			{
				using (SqlDataAdapter sqlDataAdapter = new SqlDataAdapter())
				{
					SqlCommand sqlCommand = (sqlDataAdapter.SelectCommand = new SqlCommand(string_0, sqlConnection));
					using (sqlCommand)
					{
						try
						{
							sqlConnection.Open();
						}
						catch (Exception ex)
						{
							Form1.WriteLine(100, "DBASoLieu层_错误" + ex.Message + " " + string_0);
							return null;
						}
						DataTable dataTable = new DataTable();
						try
						{
							sqlDataAdapter.Fill(dataTable);
						}
						catch (Exception ex2)
						{
							DBA.Setlog(string_0, null, ex2);
						}
						sqlDataAdapter.Dispose();
						sqlConnection.Close();
						sqlConnection.Dispose();
						dataTable2 = dataTable;
					}
				}
			}
			return dataTable2;
		}

		// Token: 0x06001CF3 RID: 7411 RVA: 0x0021A644 File Offset: 0x00218844
		public static DataTable GetDBToDataTable(string string_0, string string_1)
		{
			DBA.serlog(string_0);
			DataTable dataTable2;
			using (SqlConnection sqlConnection = new SqlConnection(DBA.getstrConnection(string_1)))
			{
				using (SqlDataAdapter sqlDataAdapter = new SqlDataAdapter())
				{
					SqlCommand sqlCommand = (sqlDataAdapter.SelectCommand = new SqlCommand(string_0, sqlConnection));
					using (sqlCommand)
					{
						try
						{
							sqlConnection.Open();
						}
						catch
						{
							return null;
						}
						DataTable dataTable = new DataTable();
						try
						{
							sqlDataAdapter.Fill(dataTable);
						}
						catch (Exception ex)
						{
							DBA.Setlog(string_0, null, ex);
						}
						sqlDataAdapter.Dispose();
						sqlConnection.Close();
						sqlConnection.Dispose();
						dataTable2 = dataTable;
					}
				}
			}
			return dataTable2;
		}

		// Token: 0x06001CF4 RID: 7412 RVA: 0x0021A748 File Offset: 0x00218948
		public static DataRowCollection GetDBValue(string string_0, string string_1)
		{
			return DBA.GetDBToDataTable(string_0).Rows;
		}

		// Token: 0x06001CF5 RID: 7413 RVA: 0x0021A768 File Offset: 0x00218968
		public static ArrayList GetDBValue_1(string string_0, string string_1)
		{
			DBA.serlog(string_0);
			ArrayList arrayList;
			using (SqlConnection sqlConnection = new SqlConnection(DBA.getstrConnection(null)))
			{
				using (SqlCommand sqlCommand = new SqlCommand(string_0, sqlConnection))
				{
					try
					{
						sqlConnection.Open();
					}
					catch
					{
						return null;
					}
					SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
					bool flag = !sqlDataReader.HasRows;
					if (flag)
					{
						sqlDataReader.Close();
						sqlDataReader.Dispose();
						sqlConnection.Close();
						sqlConnection.Dispose();
						arrayList = null;
					}
					else
					{
						ArrayList arrayList2 = new ArrayList();
						bool flag2 = sqlDataReader.Read();
						if (flag2)
						{
							for (int i = 0; i < sqlDataReader.FieldCount; i++)
							{
								arrayList2.Add(sqlDataReader[i]);
							}
						}
						sqlDataReader.Close();
						sqlDataReader.Dispose();
						sqlConnection.Close();
						sqlConnection.Dispose();
						sqlCommand.Dispose();
						arrayList = arrayList2;
					}
				}
			}
			return arrayList;
		}

		// Token: 0x06001CF6 RID: 7414 RVA: 0x0021A898 File Offset: 0x00218A98
		public static ArrayList GetDBValue_2(string string_0, string string_1)
		{
			DBA.serlog(string_0);
			ArrayList arrayList;
			using (SqlConnection sqlConnection = new SqlConnection(DBA.getstrConnection(null)))
			{
				using (SqlCommand sqlCommand = new SqlCommand(string_0, sqlConnection))
				{
					try
					{
						sqlConnection.Open();
					}
					catch
					{
						return null;
					}
					SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
					bool flag = !sqlDataReader.HasRows;
					if (flag)
					{
						sqlDataReader.Close();
						sqlDataReader.Dispose();
						sqlConnection.Close();
						sqlConnection.Dispose();
						arrayList = null;
					}
					else
					{
						ArrayList arrayList2 = new ArrayList();
						while (sqlDataReader.Read())
						{
							arrayList2.Add(sqlDataReader[0]);
						}
						sqlDataReader.Close();
						sqlDataReader.Dispose();
						sqlConnection.Close();
						sqlConnection.Dispose();
						sqlCommand.Dispose();
						arrayList = arrayList2;
					}
				}
			}
			return arrayList;
		}

		// Token: 0x06001CF7 RID: 7415 RVA: 0x0021A9AC File Offset: 0x00218BAC
		public static object GetDBValue_3(string string_0)
		{
			DBA.serlog(string_0);
			object obj = null;
			object obj2;
			using (SqlConnection sqlConnection = new SqlConnection(DBA.getstrConnection(null)))
			{
				using (SqlCommand sqlCommand = new SqlCommand(string_0, sqlConnection))
				{
					try
					{
						sqlConnection.Open();
					}
					catch
					{
						return null;
					}
					try
					{
						obj = sqlCommand.ExecuteScalar();
					}
					catch (Exception ex)
					{
						Form1.WriteLine(100, "DBASoLieu层_错误" + ex.Message + " " + string_0);
					}
					sqlCommand.Dispose();
					sqlConnection.Close();
					sqlConnection.Dispose();
					obj2 = obj;
				}
			}
			return obj2;
		}

		// Token: 0x06001CF8 RID: 7416 RVA: 0x0021AA8C File Offset: 0x00218C8C
		public static object GetDBValue_3(string string_0, SqlParameter[] sqlParameter_0)
		{
			DBA.serlog(string_0, sqlParameter_0);
			object obj = null;
			object obj2;
			using (SqlConnection sqlConnection = new SqlConnection(DBA.getstrConnection(null)))
			{
				using (SqlCommand sqlCommand = SqlDBA.CreateCommandSql(sqlConnection, string_0, sqlParameter_0))
				{
					try
					{
						sqlConnection.Open();
					}
					catch
					{
						return null;
					}
					try
					{
						obj = sqlCommand.ExecuteScalar();
					}
					catch (Exception ex)
					{
						Form1.WriteLine(100, "DBASoLieu层_错误" + ex.Message + " " + string_0);
					}
					sqlCommand.Dispose();
					sqlConnection.Close();
					sqlConnection.Dispose();
					obj2 = obj;
				}
			}
			return obj2;
		}

		// Token: 0x06001CF9 RID: 7417 RVA: 0x0021AB6C File Offset: 0x00218D6C
		public static object GetDBValue_3(string string_0, string string_1)
		{
			DBA.serlog(string_0);
			object obj = null;
			object obj2;
			using (SqlConnection sqlConnection = new SqlConnection(DBA.getstrConnection(string_1)))
			{
				using (SqlCommand sqlCommand = new SqlCommand(string_0, sqlConnection))
				{
					try
					{
						sqlConnection.Open();
					}
					catch
					{
						return null;
					}
					try
					{
						obj = sqlCommand.ExecuteScalar();
					}
					catch (Exception ex)
					{
						Form1.WriteLine(100, "DBASoLieu层_错误" + ex.Message + " " + string_0);
					}
					sqlCommand.Dispose();
					sqlConnection.Close();
					sqlConnection.Dispose();
					obj2 = obj;
				}
			}
			return obj2;
		}

        internal static void ExecuteNonQuery(string query, Dictionary<string, object> parameters, string v)
        {
            throw new NotImplementedException();
        }
    }
}
