using System;
using System.Threading;

namespace RxjhServer
{
	// Token: 0x020000E9 RID: 233
	public class WriteLock : BaseLock
	{
		// Token: 0x0600147A RID: 5242 RVA: 0x00006C70 File Offset: 0x00004E70
		public WriteLock(ReaderWriterLockSlim readerWriterLockSlim_0)
			: base(readerWriterLockSlim_0)
		{
			Locks.GetWriteLock(this._Locks);
		}

		// Token: 0x0600147B RID: 5243 RVA: 0x00006C87 File Offset: 0x00004E87
		public override void Dispose()
		{
			Locks.ReleaseWriteLock(this._Locks);
		}
	}
}
