using System;
using System.Threading;

namespace RxjhServer
{
	// Token: 0x02000081 RID: 129
	public static class Locks
	{
		// Token: 0x060007B7 RID: 1975 RVA: 0x00050D9C File Offset: 0x0004EF9C
		public static void GetReadLock(ReaderWriterLockSlim readerWriterLockSlim_0)
		{
			bool flag = false;
			while (!flag)
			{
				flag = readerWriterLockSlim_0.TryEnterUpgradeableReadLock(1);
			}
		}

		// Token: 0x060007B8 RID: 1976 RVA: 0x00050DC0 File Offset: 0x0004EFC0
		public static void GetReadOnlyLock(ReaderWriterLockSlim readerWriterLockSlim_0)
		{
			bool flag = false;
			while (!flag)
			{
				flag = readerWriterLockSlim_0.TryEnterReadLock(1);
			}
		}

		// Token: 0x060007B9 RID: 1977 RVA: 0x00050DE4 File Offset: 0x0004EFE4
		public static void GetWriteLock(ReaderWriterLockSlim readerWriterLockSlim_0)
		{
			bool flag = false;
			while (!flag)
			{
				flag = readerWriterLockSlim_0.TryEnterWriteLock(1);
			}
		}

		// Token: 0x060007BA RID: 1978 RVA: 0x00050E08 File Offset: 0x0004F008
		public static void ReleaseReadOnlyLock(ReaderWriterLockSlim readerWriterLockSlim_0)
		{
			bool isReadLockHeld = readerWriterLockSlim_0.IsReadLockHeld;
			if (isReadLockHeld)
			{
				readerWriterLockSlim_0.ExitReadLock();
			}
		}

		// Token: 0x060007BB RID: 1979 RVA: 0x00050E2C File Offset: 0x0004F02C
		public static void ReleaseReadLock(ReaderWriterLockSlim readerWriterLockSlim_0)
		{
			bool isUpgradeableReadLockHeld = readerWriterLockSlim_0.IsUpgradeableReadLockHeld;
			if (isUpgradeableReadLockHeld)
			{
				readerWriterLockSlim_0.ExitUpgradeableReadLock();
			}
		}

		// Token: 0x060007BC RID: 1980 RVA: 0x00050E50 File Offset: 0x0004F050
		public static void ReleaseWriteLock(ReaderWriterLockSlim readerWriterLockSlim_0)
		{
			bool isWriteLockHeld = readerWriterLockSlim_0.IsWriteLockHeld;
			if (isWriteLockHeld)
			{
				readerWriterLockSlim_0.ExitWriteLock();
			}
		}

		// Token: 0x060007BD RID: 1981 RVA: 0x00004606 File Offset: 0x00002806
		public static void ReleaseLock(ReaderWriterLockSlim readerWriterLockSlim_0)
		{
			Locks.ReleaseWriteLock(readerWriterLockSlim_0);
			Locks.ReleaseReadLock(readerWriterLockSlim_0);
			Locks.ReleaseReadOnlyLock(readerWriterLockSlim_0);
		}

		// Token: 0x060007BE RID: 1982 RVA: 0x00050E74 File Offset: 0x0004F074
		public static ReaderWriterLockSlim GetLockInstance()
		{
			return Locks.GetLockInstance(LockRecursionPolicy.SupportsRecursion);
		}

		// Token: 0x060007BF RID: 1983 RVA: 0x00050E8C File Offset: 0x0004F08C
		public static ReaderWriterLockSlim GetLockInstance(LockRecursionPolicy lockRecursionPolicy_0)
		{
			return new ReaderWriterLockSlim(lockRecursionPolicy_0);
		}
	}
}
