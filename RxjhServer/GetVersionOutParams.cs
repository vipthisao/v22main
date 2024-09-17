using System;
using System.Runtime.InteropServices;

namespace RxjhServer
{
	// Token: 0x02000066 RID: 102
	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	internal struct GetVersionOutParams
	{
		// Token: 0x0400044C RID: 1100
		public byte byte_0;

		// Token: 0x0400044D RID: 1101
		public byte byte_1;

		// Token: 0x0400044E RID: 1102
		public byte byte_2;

		// Token: 0x0400044F RID: 1103
		public byte byte_3;

		// Token: 0x04000450 RID: 1104
		public uint uint_0;

		// Token: 0x04000451 RID: 1105
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] dwReserved;
	}
}
