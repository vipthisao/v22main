using System;
using System.Collections;
using System.Collections.Generic;

namespace RxjhServer
{
	// Token: 0x02000079 RID: 121
	public interface IThreadSafeDictionary<TKey, TValue> : IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable, IDisposable
	{
		// Token: 0x06000733 RID: 1843
		void MergeSafe(TKey key, TValue newValue);

		// Token: 0x06000734 RID: 1844
		void RemoveSafe(TKey key);

		// Token: 0x06000735 RID: 1845
		new void Dispose();
	}
}
