using System;
using System.Data;
using System.Data.SqlClient;

namespace RxjhServer.DbClss
{
	// Token: 0x02000158 RID: 344
	public class SqlDBA
	{
		// Token: 0x06001D53 RID: 7507 RVA: 0x0021DAD0 File Offset: 0x0021BCD0
		public static int RunProc(SqlConnection sqlConnection_0, string string_0, SqlParameter[] sqlParameter_0)
		{
			try
			{
				sqlConnection_0.Open();
			}
			catch (Exception ex)
			{
				Form1.WriteLine(100, "SqlDBASoLieu层_错误1" + ex.Message);
				return -1;
			}
			SqlCommand sqlCommand = SqlDBA.CreateCommand(sqlConnection_0, string_0, sqlParameter_0);
			try
			{
				sqlCommand.ExecuteNonQuery();
			}
			catch (Exception ex2)
			{
				Form1.WriteLine(100, "SqlDBASoLieu层_错误2" + ex2.Message);
				sqlCommand.Parameters.Clear();
				return -1;
			}
			finally
			{
				sqlConnection_0.Close();
				sqlConnection_0.Dispose();
			}
			return (int)sqlCommand.Parameters["ReturnValue"].Value;
		}

		// Token: 0x06001D54 RID: 7508 RVA: 0x0021DBA0 File Offset: 0x0021BDA0
		public static int RunProcSql(SqlConnection sqlConnection_0, string string_0, SqlParameter[] sqlParameter_0)
		{
			int num = -1;
			try
			{
				sqlConnection_0.Open();
			}
			catch (Exception ex)
			{
				Form1.WriteLine(100, "SqlDBASoLieu层_错误3" + ex.Message);
				return num;
			}
			SqlCommand sqlCommand = SqlDBA.CreateCommandSql(sqlConnection_0, string_0, sqlParameter_0);
			int num2;
			try
			{
				num2 = sqlCommand.ExecuteNonQuery();
			}
			catch (Exception ex2)
			{
				Form1.WriteLine(100, "SqlDBASoLieu层_错误4" + ex2.Message);
				sqlCommand.Parameters.Clear();
				num2 = num;
			}
			finally
			{
				sqlConnection_0.Close();
				sqlConnection_0.Dispose();
			}
			return num2;
		}

		// Token: 0x06001D55 RID: 7509 RVA: 0x0021DC60 File Offset: 0x0021BE60
		public static void RunProc(SqlConnection sqlConnection_0, string string_0, out SqlDataReader sqlDataReader_0)
		{
			SqlCommand sqlCommand = SqlDBA.CreateCommand(sqlConnection_0, string_0, null);
			sqlDataReader_0 = sqlCommand.ExecuteReader(CommandBehavior.CloseConnection);
		}

		// Token: 0x06001D56 RID: 7510 RVA: 0x0021DC84 File Offset: 0x0021BE84
		public static void RunProc(SqlConnection sqlConnection_0, string string_0, SqlParameter[] sqlParameter_0, out SqlDataReader sqlDataReader_0)
		{
			SqlCommand sqlCommand = SqlDBA.CreateCommand(sqlConnection_0, string_0, sqlParameter_0);
			sqlDataReader_0 = sqlCommand.ExecuteReader(CommandBehavior.CloseConnection);
		}

		// Token: 0x06001D57 RID: 7511 RVA: 0x0021DCA8 File Offset: 0x0021BEA8
		public static void RunProc(SqlConnection sqlConnection_0, string string_0, SqlParameter[] sqlParameter_0, out DataSet dataSet_0)
		{
			SqlCommand sqlCommand = SqlDBA.CreateCommand(sqlConnection_0, string_0, sqlParameter_0);
			using (SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand))
			{
				DataSet dataSet = new DataSet();
				sqlDataAdapter.Fill(dataSet);
				sqlCommand.Parameters.Clear();
				sqlConnection_0.Close();
				sqlConnection_0.Dispose();
				dataSet_0 = dataSet;
				sqlDataAdapter.Dispose();
			}
		}

		// Token: 0x06001D58 RID: 7512 RVA: 0x0021DD18 File Offset: 0x0021BF18
		public static DataTable RunProcc(SqlConnection sqlConnection_0, string string_0, SqlParameter[] sqlParameter_0)
		{
			DataTable dataTable = new DataTable();
			SqlCommand sqlCommand = SqlDBA.CreateCommand(sqlConnection_0, string_0, sqlParameter_0);
			DataTable dataTable2;
			using (SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand))
			{
				try
				{
					sqlDataAdapter.Fill(dataTable);
				}
				catch
				{
				}
				sqlCommand.Parameters.Clear();
				sqlDataAdapter.Dispose();
				sqlConnection_0.Close();
				sqlConnection_0.Dispose();
				dataTable2 = dataTable;
			}
			return dataTable2;
		}

		// Token: 0x06001D59 RID: 7513 RVA: 0x0021DDA4 File Offset: 0x0021BFA4
		public static SqlCommand CreateCommand(SqlConnection sqlConnection_0, string string_0, SqlParameter[] sqlParameter_0)
		{
			SqlCommand sqlCommand = new SqlCommand(string_0, sqlConnection_0);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.CommandTimeout = 180;
			bool flag = sqlParameter_0 != null;
			if (flag)
			{
				foreach (SqlParameter sqlParameter in sqlParameter_0)
				{
					sqlCommand.Parameters.Add(sqlParameter);
				}
			}
			sqlCommand.Parameters.Add(new SqlParameter("ReturnValue", SqlDbType.Int, 4, ParameterDirection.ReturnValue, false, 0, 0, string.Empty, DataRowVersion.Default, null));
			return sqlCommand;
		}

		// Token: 0x06001D5A RID: 7514 RVA: 0x0021DE2C File Offset: 0x0021C02C
		public static SqlCommand CreateCommandSql(SqlConnection sqlConnection_0, string string_0, SqlParameter[] sqlParameter_0)
		{
			SqlCommand sqlCommand = new SqlCommand(string_0, sqlConnection_0);
			sqlCommand.CommandType = CommandType.Text;
			sqlCommand.CommandTimeout = 180;
			bool flag = sqlParameter_0 != null;
			if (flag)
			{
				foreach (SqlParameter sqlParameter in sqlParameter_0)
				{
					sqlCommand.Parameters.Add(sqlParameter);
				}
			}
			sqlCommand.Parameters.Add(new SqlParameter("ReturnValue", SqlDbType.Int, 4, ParameterDirection.ReturnValue, false, 0, 0, string.Empty, DataRowVersion.Default, null));
			return sqlCommand;
		}

		// Token: 0x06001D5B RID: 7515 RVA: 0x0021DEB4 File Offset: 0x0021C0B4
		public static SqlParameter MakeInParam(string string_0, SqlDbType sqlDbType_0, int int_0, object object_0)
		{
			return SqlDBA.MakeParam(string_0, sqlDbType_0, int_0, ParameterDirection.Input, object_0);
		}

		// Token: 0x06001D5C RID: 7516 RVA: 0x0021DED0 File Offset: 0x0021C0D0
		public static SqlParameter MakeOutParam(string string_0, SqlDbType sqlDbType_0, int int_0)
		{
			return SqlDBA.MakeParam(string_0, sqlDbType_0, int_0, ParameterDirection.Output, null);
		}

		// Token: 0x06001D5D RID: 7517 RVA: 0x0021DEEC File Offset: 0x0021C0EC
		public static SqlParameter MakeParam(string string_0, SqlDbType sqlDbType_0, int int_0, ParameterDirection parameterDirection_0, object object_0)
		{
			SqlParameter sqlParameter = ((int_0 <= 0) ? new SqlParameter(string_0, sqlDbType_0) : new SqlParameter(string_0, sqlDbType_0, int_0));
			sqlParameter.Direction = parameterDirection_0;
			bool flag = parameterDirection_0 != ParameterDirection.Output || object_0 != null;
			if (flag)
			{
				sqlParameter.Value = object_0;
			}
			return sqlParameter;
		}
	}
}
