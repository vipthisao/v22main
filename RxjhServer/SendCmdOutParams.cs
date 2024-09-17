using System;
using System.Runtime.InteropServices;

namespace RxjhServer
{
	// Token: 0x020000B5 RID: 181
	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	internal struct SendCmdOutParams
	{
		// Token: 0x04000AFB RID: 2811
		public uint uint_0;

		// Token: 0x04000AFC RID: 2812
		public DriverStatus driverStatus_0;

		// Token: 0x04000AFD RID: 2813
		public IdSector idSector_0;
	}
}
