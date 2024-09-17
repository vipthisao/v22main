using System;
using System.Collections.Generic;

namespace RxjhServer
{
	// Token: 0x02000083 RID: 131
	public class LRUCacheHelper<K, V>
	{
		// Token: 0x060007F7 RID: 2039 RVA: 0x0000461E File Offset: 0x0000281E
		public LRUCacheHelper(int capacity, int max)
		{
			this._dict = new Dictionary<K, V>(capacity);
			this._max = max;
		}

		// Token: 0x060007F8 RID: 2040 RVA: 0x00053508 File Offset: 0x00051708
		public void Add(K key, V value)
		{
			object syncRoot = this._syncRoot;
			object obj = syncRoot;
			lock (obj)
			{
				this.checkAndTruncate();
				this._queue.AddFirst(key);
				this._dict[key] = value;
			}
		}

		// Token: 0x060007F9 RID: 2041 RVA: 0x00053564 File Offset: 0x00051764
		private void checkAndTruncate()
		{
			object syncRoot = this._syncRoot;
			object obj = syncRoot;
			lock (obj)
			{
				int count = this._dict.Count;
				bool flag = count >= this._max;
				if (flag)
				{
					int num = count / 10;
					for (int i = 0; i < num; i++)
					{
						this._dict.Remove(this._queue.Last.Value);
						this._queue.RemoveLast();
					}
				}
			}
		}

		// Token: 0x060007FA RID: 2042 RVA: 0x00053604 File Offset: 0x00051804
		public void Delete(K key)
		{
			object syncRoot = this._syncRoot;
			object obj = syncRoot;
			lock (obj)
			{
				this._dict.Remove(key);
				this._queue.Remove(key);
			}
		}

		// Token: 0x060007FB RID: 2043 RVA: 0x00053658 File Offset: 0x00051858
		public V Get(K key)
		{
			object syncRoot = this._syncRoot;
			object obj = syncRoot;
			V v2;
			lock (obj)
			{
				V v;
				this._dict.TryGetValue(key, out v);
				this._queue.Remove(key);
				this._queue.AddFirst(key);
				v2 = v;
			}
			return v2;
		}

		// Token: 0x04000576 RID: 1398
		private readonly LinkedList<K> _queue = new LinkedList<K>();

		// Token: 0x04000577 RID: 1399
		private readonly object _syncRoot = new object();

		// Token: 0x04000578 RID: 1400
		private readonly Dictionary<K, V> _dict;

		// Token: 0x04000579 RID: 1401
		private readonly int _max;
	}
}
