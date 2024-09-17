using System;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace RxjhServer
{
	// Token: 0x02000087 RID: 135
	public class Memory
	{
		// Token: 0x06000828 RID: 2088 RVA: 0x00053EE8 File Offset: 0x000520E8
		public static int SetProcessMemoryToMin()
		{
			return Memory.SetProcessMemoryToMin(Process.GetCurrentProcess().Handle);
		}

		// Token: 0x06000829 RID: 2089 RVA: 0x00053F0C File Offset: 0x0005210C
		public static int SetProcessMemoryToMin(IntPtr intptr_0)
		{
			bool flag = Environment.OSVersion.Platform == PlatformID.Win32NT;
			int num;
			if (flag)
			{
				num = Memory.SetProcessWorkingSetSize(intptr_0, -1, -1);
			}
			else
			{
				num = -1;
			}
			return num;
		}

		// Token: 0x0600082A RID: 2090
		[DllImport("kernel32.dll")]
		private static extern int SetProcessWorkingSetSize(IntPtr intptr_0, int int_0, int int_1);

		// Token: 0x0400058D RID: 1421
		private static readonly Version myVersion = new Version(1, 0);
	}
}
