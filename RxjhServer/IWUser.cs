using System;

namespace RxjhServer
{
	// Token: 0x0200007C RID: 124
	public interface IWUser<TContext>
	{
		// Token: 0x170001AD RID: 429
		// (get) Token: 0x06000795 RID: 1941
		// (set) Token: 0x06000796 RID: 1942
		DateTime Timestamp { get; set; }

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x06000797 RID: 1943
		IDisposable ReadLock { get; }

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x06000798 RID: 1944
		IDisposable UpdateLock { get; }

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x06000799 RID: 1945
		IDisposable WriteLock { get; }

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x0600079A RID: 1946
		// (set) Token: 0x0600079B RID: 1947
		int Index { get; set; }

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x0600079C RID: 1948
		// (set) Token: 0x0600079D RID: 1949
		bool Invalid { get; set; }

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x0600079E RID: 1950
		string Credentials { get; }

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x0600079F RID: 1951
		// (set) Token: 0x060007A0 RID: 1952
		TContext Context { get; set; }

		// Token: 0x060007A1 RID: 1953
		void Reset();

		// Token: 0x060007A2 RID: 1954
		bool Authentication(string credentials);
	}
}
