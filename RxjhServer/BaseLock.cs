using System;
using System.Threading;

namespace RxjhServer
{
	// Token: 0x02000034 RID: 52
	public abstract class BaseLock : IDisposable
	{
		// Token: 0x0600028B RID: 651 RVA: 0x000030C9 File Offset: 0x000012C9
		public BaseLock(ReaderWriterLockSlim locks)
		{
			this._Locks = locks;
		}

		// Token: 0x0600028C RID: 652
		public abstract void Dispose();

		// Token: 0x04000112 RID: 274
		protected ReaderWriterLockSlim _Locks;
	}
}
