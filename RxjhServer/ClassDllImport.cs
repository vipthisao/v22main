using System;
using System.Runtime.InteropServices;

namespace RxjhServer
{
	// Token: 0x02000043 RID: 67
	public class ClassDllImport
	{
		// Token: 0x060003B0 RID: 944
		[DllImport("Kernel32.dll")]
		public static extern IntPtr LoadLibrary(string string_0);

		// Token: 0x060003B1 RID: 945
		[DllImport("kernel32.dll", SetLastError = true)]
		public static extern int GetProcAddress(IntPtr intptr_0, string string_0);

		// Token: 0x060003B2 RID: 946
		[DllImport("kernel32.dll", SetLastError = true)]
		public static extern bool FreeLibrary(IntPtr intptr_0);

		// Token: 0x060003B3 RID: 947 RVA: 0x0001F95C File Offset: 0x0001DB5C
		private static Delegate smethod_0(IntPtr intptr_0, string string_0, Type type_0)
		{
			int procAddress = ClassDllImport.GetProcAddress(ClassDllImport.instance, string_0);
			bool flag = procAddress == 0;
			Delegate @delegate;
			if (flag)
			{
				@delegate = null;
			}
			else
			{
				@delegate = Marshal.GetDelegateForFunctionPointer(new IntPtr(procAddress), type_0);
			}
			return @delegate;
		}

		// Token: 0x060003B4 RID: 948 RVA: 0x0001F998 File Offset: 0x0001DB98
		public static void LoadLib()
		{
			ClassDllImport.instance = ClassDllImport.LoadLibrary("rxjhDeBuf.dll");
			bool flag = ClassDllImport.instance.ToInt32() == 0;
			if (flag)
			{
				Form1.WriteLine(1, "rxjhDeBuf.dll不存在或无法加载！");
			}
		}

		// Token: 0x060003B5 RID: 949 RVA: 0x00003473 File Offset: 0x00001673
		public static void FreeLib()
		{
			ClassDllImport.FreeLibrary(ClassDllImport.instance);
		}

		// Token: 0x060003B6 RID: 950 RVA: 0x0001F9D4 File Offset: 0x0001DBD4
		public static void DecryptaBK(byte[] byte_0, int int_0)
		{
			try
			{
				((ClassDllImport.Decrypt)ClassDllImport.smethod_0(ClassDllImport.instance, "Decrypt", typeof(ClassDllImport.Decrypt)))(byte_0, int_0);
			}
			catch
			{
				Form1.WriteLine(1, "rxjhDeBuf.dll版本错误");
			}
		}

		// Token: 0x0400018D RID: 397
		private static IntPtr instance;

		// Token: 0x02000044 RID: 68
		// (Invoke) Token: 0x060003B9 RID: 953
		public delegate int Decrypt(byte[] byte_0, int int_0);
	}
}
