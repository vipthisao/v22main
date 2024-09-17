using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;

namespace RxjhServer
{
	// Token: 0x020000C6 RID: 198
	[Serializable]
	public class ThreadSafeDictionary<TKey, TValue> : IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable, IDisposable, IThreadSafeDictionary<TKey, TValue>
	{
		// Token: 0x17000479 RID: 1145
		public virtual TValue this[TKey key]
		{
			get
			{
				TValue tvalue;
				using (new ReadOnlyLock(this.dictionaryLock))
				{
					tvalue = this.dict[key];
				}
				return tvalue;
			}
			set
			{
				using (new WriteLock(this.dictionaryLock))
				{
					this.dict[key] = value;
				}
			}
		}

		// Token: 0x1700047A RID: 1146
		// (get) Token: 0x06001255 RID: 4693 RVA: 0x001B4D1C File Offset: 0x001B2F1C
		public virtual ICollection<TKey> Keys
		{
			get
			{
				ICollection<TKey> collection;
				using (new ReadOnlyLock(this.dictionaryLock))
				{
					collection = new List<TKey>(this.dict.Keys);
				}
				return collection;
			}
		}

		// Token: 0x1700047B RID: 1147
		// (get) Token: 0x06001256 RID: 4694 RVA: 0x001B4D6C File Offset: 0x001B2F6C
		public virtual ICollection<TValue> Values
		{
			get
			{
				ICollection<TValue> collection;
				using (new ReadOnlyLock(this.dictionaryLock))
				{
					collection = new List<TValue>(this.dict.Values);
				}
				return collection;
			}
		}

		// Token: 0x1700047C RID: 1148
		// (get) Token: 0x06001257 RID: 4695 RVA: 0x001B4DBC File Offset: 0x001B2FBC
		public virtual int Count
		{
			get
			{
				int count;
				using (new ReadOnlyLock(this.dictionaryLock))
				{
					count = this.dict.Count;
				}
				return count;
			}
		}

		// Token: 0x1700047D RID: 1149
		// (get) Token: 0x06001258 RID: 4696 RVA: 0x001B4E08 File Offset: 0x001B3008
		public virtual bool IsReadOnly
		{
			get
			{
				bool isReadOnly;
				using (new ReadOnlyLock(this.dictionaryLock))
				{
					isReadOnly = this.dict.IsReadOnly;
				}
				return isReadOnly;
			}
		}

		// Token: 0x06001259 RID: 4697 RVA: 0x001B4E54 File Offset: 0x001B3054
		public void Dispose()
		{
			bool flag = this.dictionaryLock != null;
			if (flag)
			{
				this.dictionaryLock.Dispose();
				this.dictionaryLock = null;
			}
			bool flag2 = this.dict != null;
			if (flag2)
			{
				this.dict.Clear();
				this.dict = null;
			}
		}

		// Token: 0x0600125A RID: 4698 RVA: 0x001B4EA8 File Offset: 0x001B30A8
		public void RemoveSafe(TKey key)
		{
			using (new ReadLock(this.dictionaryLock))
			{
				bool flag = this.dict.ContainsKey(key);
				if (flag)
				{
					using (new WriteLock(this.dictionaryLock))
					{
						this.dict.Remove(key);
					}
				}
			}
		}

		// Token: 0x0600125B RID: 4699 RVA: 0x001B4F28 File Offset: 0x001B3128
		public void MergeSafe(TKey key, TValue newValue)
		{
			using (new WriteLock(this.dictionaryLock))
			{
				bool flag = this.dict.ContainsKey(key);
				if (flag)
				{
					this.dict.Remove(key);
				}
				this.dict.Add(key, newValue);
			}
		}

		// Token: 0x0600125C RID: 4700 RVA: 0x001B4F90 File Offset: 0x001B3190
		public virtual bool Remove(TKey key)
		{
			bool flag;
			using (new WriteLock(this.dictionaryLock))
			{
				flag = this.dict.Remove(key);
			}
			return flag;
		}

		// Token: 0x0600125D RID: 4701 RVA: 0x001B4FDC File Offset: 0x001B31DC
		public virtual bool ContainsKey(TKey key)
		{
			bool flag;
			using (new ReadOnlyLock(this.dictionaryLock))
			{
				flag = this.dict.ContainsKey(key);
			}
			return flag;
		}

		// Token: 0x0600125E RID: 4702 RVA: 0x001B5028 File Offset: 0x001B3228
		public virtual bool TryGetValue(TKey key, out TValue value)
		{
			bool flag;
			using (new ReadOnlyLock(this.dictionaryLock))
			{
				flag = this.dict.TryGetValue(key, out value);
			}
			return flag;
		}

		// Token: 0x0600125F RID: 4703 RVA: 0x001B5074 File Offset: 0x001B3274
		public virtual void Clear()
		{
			using (new WriteLock(this.dictionaryLock))
			{
				this.dict.Clear();
			}
		}

		// Token: 0x06001260 RID: 4704 RVA: 0x001B50BC File Offset: 0x001B32BC
		public virtual bool Contains(KeyValuePair<TKey, TValue> item)
		{
			bool flag;
			using (new ReadOnlyLock(this.dictionaryLock))
			{
				flag = this.dict.Contains(item);
			}
			return flag;
		}

		// Token: 0x06001261 RID: 4705 RVA: 0x001B5108 File Offset: 0x001B3308
		public virtual void Add(KeyValuePair<TKey, TValue> item)
		{
			using (new WriteLock(this.dictionaryLock))
			{
				this.dict.Add(item);
			}
		}

		// Token: 0x06001262 RID: 4706 RVA: 0x001B5150 File Offset: 0x001B3350
		public virtual void Add(TKey key, TValue value)
		{
			using (new WriteLock(this.dictionaryLock))
			{
				this.dict.Add(key, value);
			}
		}

		// Token: 0x06001263 RID: 4707 RVA: 0x001B5198 File Offset: 0x001B3398
		public virtual bool Remove(KeyValuePair<TKey, TValue> item)
		{
			bool flag;
			using (new WriteLock(this.dictionaryLock))
			{
				flag = this.dict.Remove(item);
			}
			return flag;
		}

		// Token: 0x06001264 RID: 4708 RVA: 0x001B51E4 File Offset: 0x001B33E4
		public virtual void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
		{
			using (new ReadOnlyLock(this.dictionaryLock))
			{
				this.dict.CopyTo(array, arrayIndex);
			}
		}

		// Token: 0x06001265 RID: 4709 RVA: 0x000065D4 File Offset: 0x000047D4
		public virtual IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
		{
			throw new NotSupportedException("Cannot enumerate a threadsafe dictionary.  Instead, enumerate the keys or values collection");
		}

		// Token: 0x06001266 RID: 4710 RVA: 0x000065D4 File Offset: 0x000047D4
		IEnumerator IEnumerable.GetEnumerator()
		{
			throw new NotSupportedException("Cannot enumerate a threadsafe dictionary.  Instead, enumerate the keys or values collection");
		}

		// Token: 0x04000BCA RID: 3018
		private IDictionary<TKey, TValue> dict = new Dictionary<TKey, TValue>();

		// Token: 0x04000BCB RID: 3019
		[NonSerialized]
		private ReaderWriterLockSlim dictionaryLock = Locks.GetLockInstance(LockRecursionPolicy.NoRecursion);
	}
}
