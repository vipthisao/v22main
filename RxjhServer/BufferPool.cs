using System;
using System.Collections.Generic;

namespace RxjhServer
{
	// Token: 0x0200003B RID: 59
	internal class BufferPool
	{
		// Token: 0x06000340 RID: 832 RVA: 0x000032C3 File Offset: 0x000014C3
		static BufferPool()
		{
			BufferPool.old_acctor_mc();
		}

		// Token: 0x06000341 RID: 833 RVA: 0x0001D94C File Offset: 0x0001BB4C
		public BufferPool(string name, int initialCapacity, int bufferSize)
		{
			this._mName = name;
			this._mInitialCapacity = initialCapacity;
			this._mBufferSize = bufferSize;
			this._mFreeBuffers = new Queue<byte[]>(initialCapacity);
			for (int i = 0; i < initialCapacity; i++)
			{
				this._mFreeBuffers.Enqueue(new byte[bufferSize]);
			}
			List<BufferPool> mPools = BufferPool._mPools;
			List<BufferPool> list = mPools;
			lock (list)
			{
				BufferPool._mPools.Add(this);
			}
		}

		// Token: 0x06000342 RID: 834 RVA: 0x0001D9E0 File Offset: 0x0001BBE0
		public void Free()
		{
			List<BufferPool> mPools = BufferPool._mPools;
			List<BufferPool> list = mPools;
			lock (list)
			{
				BufferPool._mPools.Remove(this);
			}
		}

		// Token: 0x06000343 RID: 835 RVA: 0x0001DA28 File Offset: 0x0001BC28
		public static List<BufferPool> eval_a()
		{
			return BufferPool._mPools;
		}

		// Token: 0x06000344 RID: 836 RVA: 0x000032CC File Offset: 0x000014CC
		public static void eval_a(List<BufferPool> A_0)
		{
			BufferPool._mPools = A_0;
		}

		// Token: 0x06000345 RID: 837 RVA: 0x0001DA40 File Offset: 0x0001BC40
		public void ReleaseBuffer(byte[] A_0)
		{
			bool flag = A_0 != null;
			if (flag)
			{
				lock (this)
				{
					this._mFreeBuffers.Enqueue(A_0);
				}
			}
		}

		// Token: 0x06000346 RID: 838 RVA: 0x0001DA8C File Offset: 0x0001BC8C
		public void eval_a(out string A_0, out int A_1, out int A_2, out int A_3, out int A_4, out int A_5)
		{
			lock (this)
			{
				A_0 = this._mName;
				A_1 = this._mFreeBuffers.Count;
				A_2 = this._mInitialCapacity;
				A_3 = this._mInitialCapacity * (1 + this._mMisses);
				A_4 = this._mBufferSize;
				A_5 = this._mMisses;
			}
		}

		// Token: 0x06000347 RID: 839 RVA: 0x0001DB00 File Offset: 0x0001BD00
		public byte[] eval_c()
		{
			byte[] array;
			lock (this)
			{
				bool flag = this._mFreeBuffers.Count <= 0;
				if (flag)
				{
					this._mMisses++;
					for (int i = 0; i < this._mInitialCapacity; i++)
					{
						this._mFreeBuffers.Enqueue(new byte[this._mBufferSize]);
					}
				}
				array = this._mFreeBuffers.Dequeue();
			}
			return array;
		}

		// Token: 0x06000348 RID: 840 RVA: 0x000032D5 File Offset: 0x000014D5
		private static void old_acctor_mc()
		{
			BufferPool._mPools = new List<BufferPool>();
		}

		// Token: 0x0400015C RID: 348
		private static List<BufferPool> _mPools;

		// Token: 0x0400015D RID: 349
		private readonly string _mName;

		// Token: 0x0400015E RID: 350
		private readonly int _mInitialCapacity;

		// Token: 0x0400015F RID: 351
		private readonly int _mBufferSize;

		// Token: 0x04000160 RID: 352
		private int _mMisses;

		// Token: 0x04000161 RID: 353
		private readonly Queue<byte[]> _mFreeBuffers;
	}
}
