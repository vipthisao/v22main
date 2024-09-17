using System;

namespace RxjhServer.Network
{
	// Token: 0x02000136 RID: 310
	public sealed class CapacityExceededException : Exception
	{
		// Token: 0x06001B9E RID: 7070 RVA: 0x00008F35 File Offset: 0x00007135
		public CapacityExceededException()
			: base("Too much data pending.")
		{
		}
	}
}
