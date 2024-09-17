using System;
using System.Threading;

namespace RxjhServer
{
	// Token: 0x020000A7 RID: 167
	public class ReadLock : BaseLock
	{
		// Token: 0x060010CC RID: 4300 RVA: 0x00005FD4 File Offset: 0x000041D4
		public ReadLock(ReaderWriterLockSlim readerWriterLockSlim_0)
			: base(readerWriterLockSlim_0)
		{
			Locks.GetReadLock(this._Locks);
		}

		// Token: 0x060010CD RID: 4301 RVA: 0x00005FEB File Offset: 0x000041EB
		public override void Dispose()
		{
			Locks.ReleaseReadLock(this._Locks);
		}
	}
}
