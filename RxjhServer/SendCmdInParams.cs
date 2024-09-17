using System;
using System.Runtime.InteropServices;

namespace RxjhServer
{
	// Token: 0x020000B4 RID: 180
	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	internal struct SendCmdInParams
	{
		// Token: 0x04000AF5 RID: 2805
		public uint uint_0;

		// Token: 0x04000AF6 RID: 2806
		public IdeRegs ideRegs_0;

		// Token: 0x04000AF7 RID: 2807
		public byte byte_0;

		// Token: 0x04000AF8 RID: 2808
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)]
		public byte[] bReserved;

		// Token: 0x04000AF9 RID: 2809
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] dwReserved;

		// Token: 0x04000AFA RID: 2810
		public byte byte_1;
	}
}
