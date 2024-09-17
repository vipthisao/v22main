using System;
using System.Runtime.InteropServices;

namespace loader
{
	// Token: 0x0200018F RID: 399
	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	public struct GStruct0
	{
		// Token: 0x040015EA RID: 5610
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 12)]
		public byte[] name;

		// Token: 0x040015EB RID: 5611
		public uint uint_0;

		// Token: 0x040015EC RID: 5612
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
		public byte[] key;

		// Token: 0x040015ED RID: 5613
		public ulong ulong_0;

		// Token: 0x040015EE RID: 5614
		public ulong ulong_1;
	}
}
