using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

// Token: 0x02000005 RID: 5
[CompilerGenerated]
internal sealed class Class3
{
	// Token: 0x0600000D RID: 13 RVA: 0x0000A1DC File Offset: 0x000083DC
	internal static uint smethod_0(string string_0)
	{
		uint num = 0U;
		bool flag = string_0 != null;
		if (flag)
		{
			num = 2166136261U;
			for (int i = 0; i < string_0.Length; i++)
			{
				num = ((uint)string_0[i] ^ num) * 16777619U;
			}
		}
		return num;
	}

	// Token: 0x02000006 RID: 6
	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 32)]
	private struct Struct0
	{
	}

	// Token: 0x02000007 RID: 7
	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 36)]
	private struct Struct1
	{
	}

	// Token: 0x02000008 RID: 8
	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 64)]
	private struct Struct2
	{
	}

	// Token: 0x02000009 RID: 9
	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 150)]
	private struct Struct3
	{
	}

	// Token: 0x0200000A RID: 10
	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 1024)]
	private struct Struct4
	{
	}

	// Token: 0x0200000B RID: 11
	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 1212)]
	private struct Struct5
	{
	}
}
