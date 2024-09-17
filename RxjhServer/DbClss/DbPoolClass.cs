using System;
using System.Data.SqlClient;

namespace RxjhServer.DbClss
{
	// Token: 0x02000155 RID: 341
	public class DbPoolClass
	{
		// Token: 0x17000825 RID: 2085
		// (get) Token: 0x06001D00 RID: 7424 RVA: 0x0021AC7C File Offset: 0x00218E7C
		// (set) Token: 0x06001D01 RID: 7425 RVA: 0x00009390 File Offset: 0x00007590
		public string Conn
		{
			get
			{
				return this.string_0;
			}
			set
			{
				this.string_0 = value;
			}
		}

		// Token: 0x17000826 RID: 2086
		// (get) Token: 0x06001D02 RID: 7426 RVA: 0x0021AC94 File Offset: 0x00218E94
		// (set) Token: 0x06001D03 RID: 7427 RVA: 0x0000939A File Offset: 0x0000759A
		public SqlParameter[] Prams
		{
			get
			{
				return this.prams;
			}
			set
			{
				this.prams = value;
			}
		}

		// Token: 0x17000827 RID: 2087
		// (get) Token: 0x06001D04 RID: 7428 RVA: 0x0021ACAC File Offset: 0x00218EAC
		// (set) Token: 0x06001D05 RID: 7429 RVA: 0x000093A4 File Offset: 0x000075A4
		public int Type
		{
			get
			{
				return this.int_0;
			}
			set
			{
				this.int_0 = value;
			}
		}

		// Token: 0x17000828 RID: 2088
		// (get) Token: 0x06001D06 RID: 7430 RVA: 0x0021ACC4 File Offset: 0x00218EC4
		// (set) Token: 0x06001D07 RID: 7431 RVA: 0x000093AE File Offset: 0x000075AE
		public string Sql
		{
			get
			{
				return this.string_1;
			}
			set
			{
				this.string_1 = value;
			}
		}

		// Token: 0x06001D08 RID: 7432 RVA: 0x0021ACDC File Offset: 0x00218EDC
		public static int DbPoolClassRun(string string_2, string string_3, SqlParameter[] sqlParameter_0, int int_1)
		{
			int num;
			try
			{
				SqlConnection sqlConnection = new SqlConnection(string_2);
				num = ((int_1 != 1) ? ((SqlDBA.RunProc(sqlConnection, string_3, sqlParameter_0) == -1) ? (-1) : 0) : ((SqlDBA.RunProcSql(sqlConnection, string_3, sqlParameter_0) == -1) ? (-1) : 0));
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "DbPoolClassRunerror" + ((ex != null) ? ex.ToString() : null));
				num = -1;
			}
			return num;
		}

		// Token: 0x04001510 RID: 5392
		private string string_0;

		// Token: 0x04001511 RID: 5393
		private SqlParameter[] prams;

		// Token: 0x04001512 RID: 5394
		private int int_0;

		// Token: 0x04001513 RID: 5395
		private string string_1;
	}
}
