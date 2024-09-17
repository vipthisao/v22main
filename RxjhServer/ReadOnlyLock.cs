using System;
using System.Threading;

namespace RxjhServer
{
	// Token: 0x020000A8 RID: 168
	public class ReadOnlyLock : BaseLock
	{
		// Token: 0x060010CE RID: 4302 RVA: 0x00005FFA File Offset: 0x000041FA
		public ReadOnlyLock(ReaderWriterLockSlim readerWriterLockSlim_0)
			: base(readerWriterLockSlim_0)
		{
			Locks.GetReadOnlyLock(this._Locks);
		}

		// Token: 0x060010CF RID: 4303 RVA: 0x00006011 File Offset: 0x00004211
		public override void Dispose()
		{
			Locks.ReleaseReadOnlyLock(this._Locks);
		}
	}
}
