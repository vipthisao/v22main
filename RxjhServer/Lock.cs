using System;
using System.Threading;

namespace RxjhServer
{
	// Token: 0x02000080 RID: 128
	public class Lock : IDisposable
	{
		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x060007B0 RID: 1968 RVA: 0x00050CF8 File Offset: 0x0004EEF8
		public bool IsTimeout
		{
			get
			{
				return this._obj == null;
			}
		}

		// Token: 0x060007B1 RID: 1969 RVA: 0x000045AE File Offset: 0x000027AE
		public Lock(object obj)
		{
			this.TryGet(obj, 1000, true, string.Empty);
		}

		// Token: 0x060007B2 RID: 1970 RVA: 0x000045CB File Offset: 0x000027CB
		public Lock(object obj, string lei)
		{
			this.TryGet(obj, 1000, true, lei);
		}

		// Token: 0x060007B3 RID: 1971 RVA: 0x000045E4 File Offset: 0x000027E4
		public Lock(object obj, int millisecondsTimeout, bool throwTimeoutException, string lei)
		{
			this.TryGet(obj, millisecondsTimeout, throwTimeoutException, lei);
		}

		// Token: 0x060007B4 RID: 1972 RVA: 0x00050D14 File Offset: 0x0004EF14
		private void TryGet(object obj, int millisecondsTimeout, bool throwTimeoutException, string lei)
		{
			bool flag = Monitor.TryEnter(obj, millisecondsTimeout);
			if (flag)
			{
				this._obj = obj;
			}
			else if (throwTimeoutException)
			{
				Type type = obj.GetType();
				Form1.WriteLine(100, "Khoa_Chat对象超时:" + lei + " " + ((type != null) ? type.ToString() : null));
			}
		}

		// Token: 0x060007B5 RID: 1973 RVA: 0x00050D6C File Offset: 0x0004EF6C
		public void Dispose()
		{
			bool flag = this._obj != null;
			if (flag)
			{
				Monitor.Exit(this._obj);
				this._obj = null;
			}
		}

		// Token: 0x04000574 RID: 1396
		public static int DefaultMillisecondsTimeout = 1000;

		// Token: 0x04000575 RID: 1397
		private object _obj;
	}
}
