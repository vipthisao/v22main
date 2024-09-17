using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace RxjhServer.Network
{
	// Token: 0x02000138 RID: 312
	[StructLayout(LayoutKind.Sequential)]
	public class ClientInfo
	{
		// Token: 0x170007F1 RID: 2033
		// (get) Token: 0x06001B9F RID: 7071 RVA: 0x00008F44 File Offset: 0x00007144
		// (set) Token: 0x06001BA0 RID: 7072 RVA: 0x00008F4C File Offset: 0x0000714C
		public IntPtr ConnId { get; set; }

		// Token: 0x170007F2 RID: 2034
		// (get) Token: 0x06001BA1 RID: 7073 RVA: 0x00008F55 File Offset: 0x00007155
		// (set) Token: 0x06001BA2 RID: 7074 RVA: 0x00008F5D File Offset: 0x0000715D
		public string IpAddress { get; set; }

		// Token: 0x170007F3 RID: 2035
		// (get) Token: 0x06001BA3 RID: 7075 RVA: 0x00008F66 File Offset: 0x00007166
		// (set) Token: 0x06001BA4 RID: 7076 RVA: 0x00008F6E File Offset: 0x0000716E
		public ushort Port { get; set; }

		// Token: 0x170007F4 RID: 2036
		// (get) Token: 0x06001BA5 RID: 7077 RVA: 0x00008F77 File Offset: 0x00007177
		// (set) Token: 0x06001BA6 RID: 7078 RVA: 0x00008F7F File Offset: 0x0000717F
		public TcpServer Server { get; set; }

		// Token: 0x170007F5 RID: 2037
		// (get) Token: 0x06001BA7 RID: 7079 RVA: 0x00008F88 File Offset: 0x00007188
		// (set) Token: 0x06001BA8 RID: 7080 RVA: 0x00008F90 File Offset: 0x00007190
		public int WorldId { get; set; }

		// Token: 0x170007F6 RID: 2038
		// (get) Token: 0x06001BA9 RID: 7081 RVA: 0x00008F99 File Offset: 0x00007199
		// (set) Token: 0x06001BAA RID: 7082 RVA: 0x00008FA1 File Offset: 0x000071A1
		public NetState Client { get; set; }

		// Token: 0x0400149A RID: 5274
		[CompilerGenerated]
		private IntPtr intptr_0;

		// Token: 0x0400149B RID: 5275
		[CompilerGenerated]
		private string string_0;

		// Token: 0x0400149C RID: 5276
		[CompilerGenerated]
		private ushort ushort_0;

		// Token: 0x0400149D RID: 5277
		[CompilerGenerated]
		private TcpServer tcpServer_0;

		// Token: 0x0400149E RID: 5278
		[CompilerGenerated]
		private int int_0;

		// Token: 0x0400149F RID: 5279
		[CompilerGenerated]
		private NetState netState_0;
	}
}
