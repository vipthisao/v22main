using System;
using System.Runtime.InteropServices;

namespace RxjhServer
{
	// Token: 0x02000072 RID: 114
	[StructLayout(LayoutKind.Sequential, Pack = 1, Size = 512)]
	internal struct IdSector
	{
		// Token: 0x040004B1 RID: 1201
		public ushort ushort_0;

		// Token: 0x040004B2 RID: 1202
		public ushort ushort_1;

		// Token: 0x040004B3 RID: 1203
		public ushort ushort_2;

		// Token: 0x040004B4 RID: 1204
		public ushort ushort_3;

		// Token: 0x040004B5 RID: 1205
		public ushort ushort_4;

		// Token: 0x040004B6 RID: 1206
		public ushort ushort_5;

		// Token: 0x040004B7 RID: 1207
		public ushort ushort_6;

		// Token: 0x040004B8 RID: 1208
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)]
		public ushort[] wVendorUnique;

		// Token: 0x040004B9 RID: 1209
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 20)]
		public byte[] sSerialNumber;

		// Token: 0x040004BA RID: 1210
		public ushort ushort_7;

		// Token: 0x040004BB RID: 1211
		public ushort ushort_8;

		// Token: 0x040004BC RID: 1212
		public ushort ushort_9;

		// Token: 0x040004BD RID: 1213
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
		public byte[] sFirmwareRev;

		// Token: 0x040004BE RID: 1214
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 40)]
		public byte[] sModelNumber;

		// Token: 0x040004BF RID: 1215
		public ushort ushort_10;

		// Token: 0x040004C0 RID: 1216
		public ushort ushort_11;

		// Token: 0x040004C1 RID: 1217
		public ushort ushort_12;

		// Token: 0x040004C2 RID: 1218
		public ushort ushort_13;

		// Token: 0x040004C3 RID: 1219
		public ushort ushort_14;

		// Token: 0x040004C4 RID: 1220
		public ushort ushort_15;

		// Token: 0x040004C5 RID: 1221
		public ushort ushort_16;

		// Token: 0x040004C6 RID: 1222
		public ushort ushort_17;

		// Token: 0x040004C7 RID: 1223
		public ushort ushort_18;

		// Token: 0x040004C8 RID: 1224
		public ushort ushort_19;

		// Token: 0x040004C9 RID: 1225
		public uint uint_0;

		// Token: 0x040004CA RID: 1226
		public ushort ushort_20;

		// Token: 0x040004CB RID: 1227
		public uint uint_1;

		// Token: 0x040004CC RID: 1228
		public ushort ushort_21;

		// Token: 0x040004CD RID: 1229
		public ushort ushort_22;

		// Token: 0x040004CE RID: 1230
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
		public byte[] bReserved;
	}
}
