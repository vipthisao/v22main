using System;

namespace RxjhServer.Network
{
	// Token: 0x02000149 RID: 329
	public class TcpServerEvent
	{
		// Token: 0x0200014A RID: 330
		// (Invoke) Token: 0x06001CA4 RID: 7332
		public delegate HandleResult OnSendEventHandler(IntPtr intptr_0, byte[] byte_0);

		// Token: 0x0200014B RID: 331
		// (Invoke) Token: 0x06001CA8 RID: 7336
		public delegate HandleResult OnReceiveEventHandler(IntPtr intptr_0, byte[] byte_0);

		// Token: 0x0200014C RID: 332
		// (Invoke) Token: 0x06001CAC RID: 7340
		public delegate HandleResult OnCloseEventHandler(IntPtr intptr_0, SocketOperation socketOperation_0, int int_0);

		// Token: 0x0200014D RID: 333
		// (Invoke) Token: 0x06001CB0 RID: 7344
		public delegate HandleResult OnShutdownEventHandler();

		// Token: 0x0200014E RID: 334
		// (Invoke) Token: 0x06001CB4 RID: 7348
		public delegate HandleResult OnPrepareListenEventHandler(IntPtr intptr_0);

		// Token: 0x0200014F RID: 335
		// (Invoke) Token: 0x06001CB8 RID: 7352
		public delegate HandleResult OnAcceptEventHandler(IntPtr intptr_0, IntPtr intptr_1);
	}
}
