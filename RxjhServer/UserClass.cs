using System;
using System.Runtime.InteropServices;

namespace RxjhServer
{
	// Token: 0x020000D7 RID: 215
	internal class UserClass
	{
		// Token: 0x0600132B RID: 4907
		[DllImport("Netapi32.dll")]
		public static extern int NetUserAdd([MarshalAs(UnmanagedType.LPWStr)] string string_0, int int_0, ref UserClass.USER_INFO_1 user_INFO_1_0, int int_1);

		// Token: 0x0600132C RID: 4908
		[DllImport("Netapi32.dll")]
		public static extern int NetUserDel([MarshalAs(UnmanagedType.LPWStr)] string string_0, [MarshalAs(UnmanagedType.LPWStr)] string string_1);

		// Token: 0x0600132D RID: 4909
		[DllImport("Netapi32.dll")]
		public static extern int NetUserGetInfo([MarshalAs(UnmanagedType.LPWStr)] string string_0, [MarshalAs(UnmanagedType.LPWStr)] string string_1, int int_0, out IntPtr intptr_0);

		// Token: 0x0600132E RID: 4910
		[DllImport("Netapi32.dll")]
		public static extern int NetUserSetInfo([MarshalAs(UnmanagedType.LPWStr)] string string_0, [MarshalAs(UnmanagedType.LPWStr)] string string_1, int int_0, ref UserClass.USER_INFO_1 user_INFO_1_0, int int_1);

		// Token: 0x0600132F RID: 4911
		[DllImport("Netapi32.dll")]
		public static extern int NetUserChangePassword([MarshalAs(UnmanagedType.LPWStr)] string string_0, [MarshalAs(UnmanagedType.LPWStr)] string string_1, [MarshalAs(UnmanagedType.LPWStr)] string string_2, [MarshalAs(UnmanagedType.LPWStr)] string string_3);

		// Token: 0x06001330 RID: 4912
		[DllImport("Netapi32.dll")]
		private static extern int NetUserEnum([MarshalAs(UnmanagedType.LPWStr)] string string_0, int int_0, int int_1, out IntPtr intptr_0, int int_2, out int int_3, out int int_4, out int int_5);

		// Token: 0x06001331 RID: 4913
		[DllImport("Netapi32.dll")]
		private static extern int NetApiBufferFree(IntPtr intptr_0);

		// Token: 0x06001332 RID: 4914
		[DllImport("Netapi32.dll")]
		public static extern int NetUserGetLocalGroups([MarshalAs(UnmanagedType.LPWStr)] string string_0, [MarshalAs(UnmanagedType.LPWStr)] string string_1, int int_0, int int_1, out IntPtr intptr_0, int int_2, out int int_3, out int int_4);

		// Token: 0x020000D8 RID: 216
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		public struct USER_INFO_1
		{
			// Token: 0x04000C31 RID: 3121
			public string usri1_name;

			// Token: 0x04000C32 RID: 3122
			public string usri1_password;

			// Token: 0x04000C33 RID: 3123
			public int usri1_password_age;

			// Token: 0x04000C34 RID: 3124
			public int usri1_priv;

			// Token: 0x04000C35 RID: 3125
			public string usri1_home_dir;

			// Token: 0x04000C36 RID: 3126
			public string comment;

			// Token: 0x04000C37 RID: 3127
			public int usri1_flags;

			// Token: 0x04000C38 RID: 3128
			public string usri1_script_path;
		}

		// Token: 0x020000D9 RID: 217
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		public struct USER_INFO_0
		{
			// Token: 0x04000C39 RID: 3129
			public string Username;
		}

		// Token: 0x020000DA RID: 218
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		public struct LOCALGROUP_USERS_INFO_0
		{
			// Token: 0x04000C3A RID: 3130
			public string groupname;
		}
	}
}
