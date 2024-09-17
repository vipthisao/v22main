using System;
using System.Runtime.InteropServices;

namespace RxjhServer
{
	// Token: 0x0200004A RID: 74
	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	internal struct DriverStatus
	{
		// Token: 0x040001AD RID: 429
		public byte byte_0;

		// Token: 0x040001AE RID: 430
		public byte byte_1;

		// Token: 0x040001AF RID: 431
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
		public byte[] bReserved;

		// Token: 0x040001B0 RID: 432
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
		public uint[] dwReserved;
	}
}
