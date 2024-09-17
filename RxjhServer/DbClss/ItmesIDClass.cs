using System;
using System.Collections.Generic;

namespace RxjhServer.DbClss
{
	// Token: 0x02000156 RID: 342
	public class ItmesIDClass
	{
		// Token: 0x06001D0A RID: 7434 RVA: 0x0021AD54 File Offset: 0x00218F54
		public ItmesIDClass()
		{
			try
			{
				this.long_0 = 0L;
				this.long_1 = 0L;
				this.long_0 = long.Parse(DBA.GetDBValue_3("EXEC   XWWL_GetItemSerial2   1000").ToString());
				this.long_1 = this.long_0 + 1000L;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(100, "Global_IDerror" + ex.Message);
				World.conn.Dispose();
				List<Players> list = new List<Players>();
				foreach (Players players in World.allConnectedChars.Values)
				{
					list.Add(players);
				}
				foreach (Players players2 in list)
				{
					try
					{
						bool flag = players2.Client != null;
						if (flag)
						{
							players2.Client.Dispose();
							Form1.WriteLine(100, "Disconnected![Mã dis 73]");
							logo.logdis("Disconnected![Mã dis 73]");
						}
					}
					catch (Exception ex2)
					{
						Form1.WriteLine(1, "SaveCharacterData   错误" + ex2.Message);
					}
				}
				list.Clear();
			}
		}

		// Token: 0x06001D0B RID: 7435 RVA: 0x0021AEE4 File Offset: 0x002190E4
		public long AcquireBuffer()
		{
			long num2;
			using (new Lock(this.AsyncLocksw, "AcquireBuffer"))
			{
				bool flag = this.long_0 < this.long_1;
				if (flag)
				{
					long num = this.long_0;
					this.long_0 = num + 1L;
					num2 = num;
				}
				else
				{
					this.long_0 = long.Parse(DBA.GetDBValue_3("EXEC   XWWL_GetItemSerial2   1000").ToString());
					this.long_1 = this.long_0 + 1000L;
					long num3 = this.long_0;
					this.long_0 = num3 + 1L;
					num2 = num3;
				}
			}
			return num2;
		}

		// Token: 0x04001514 RID: 5396
		private object AsyncLocksw = new object();

		// Token: 0x04001515 RID: 5397
		private long long_0;

		// Token: 0x04001516 RID: 5398
		private long long_1;
	}
}
