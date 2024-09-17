using System;
using System.Runtime.InteropServices;

namespace RxjhServer.Network
{
	// Token: 0x02000145 RID: 325
	public struct sockaddr_in
	{
		// Token: 0x040014DB RID: 5339
		public short sin_family;

		// Token: 0x040014DC RID: 5340
		public ushort sin_port;

		// Token: 0x040014DD RID: 5341
		public in_addr sin_addr;

		// Token: 0x040014DE RID: 5342
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
		public byte[] sLibNamesin_zero;
	}
}
