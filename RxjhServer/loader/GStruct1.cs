using System;
using System.Runtime.InteropServices;

namespace loader
{
	// Token: 0x02000190 RID: 400
	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	public struct GStruct1
	{
		// Token: 0x040015EF RID: 5615
		public int int_0;

		// Token: 0x040015F0 RID: 5616
		public uint uint_0;

		// Token: 0x040015F1 RID: 5617
		public uint uint_1;

		// Token: 0x040015F2 RID: 5618
		public uint uint_2;

		// Token: 0x040015F3 RID: 5619
		public ulong ulong_0;

		// Token: 0x040015F4 RID: 5620
		public uint uint_3;

		// Token: 0x040015F5 RID: 5621
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
		public byte[] key;
	}
}
