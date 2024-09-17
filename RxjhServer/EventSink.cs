using System;
using System.Runtime.CompilerServices;
using System.Threading;

namespace RxjhServer
{
	// Token: 0x02000051 RID: 81
	public class EventSink
	{
		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06000479 RID: 1145 RVA: 0x00026040 File Offset: 0x00024240
		// (remove) Token: 0x0600047A RID: 1146 RVA: 0x00026080 File Offset: 0x00024280
		public static event SocketConnectEventHandler Event_0
		{
			[CompilerGenerated]
			add
			{
				SocketConnectEventHandler socketConnectEventHandler = EventSink.socketConnectEventHandler_0;
				SocketConnectEventHandler socketConnectEventHandler2;
				do
				{
					socketConnectEventHandler2 = socketConnectEventHandler;
					SocketConnectEventHandler socketConnectEventHandler3 = (SocketConnectEventHandler)Delegate.Combine(socketConnectEventHandler2, value);
					socketConnectEventHandler = Interlocked.CompareExchange<SocketConnectEventHandler>(ref EventSink.socketConnectEventHandler_0, socketConnectEventHandler3, socketConnectEventHandler2);
				}
				while (socketConnectEventHandler != socketConnectEventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				SocketConnectEventHandler socketConnectEventHandler = EventSink.socketConnectEventHandler_0;
				SocketConnectEventHandler socketConnectEventHandler2;
				do
				{
					socketConnectEventHandler2 = socketConnectEventHandler;
					SocketConnectEventHandler socketConnectEventHandler3 = (SocketConnectEventHandler)Delegate.Remove(socketConnectEventHandler2, value);
					socketConnectEventHandler = Interlocked.CompareExchange<SocketConnectEventHandler>(ref EventSink.socketConnectEventHandler_0, socketConnectEventHandler3, socketConnectEventHandler2);
				}
				while (socketConnectEventHandler != socketConnectEventHandler2);
			}
		}

		// Token: 0x0600047B RID: 1147 RVA: 0x000260C0 File Offset: 0x000242C0
		public static void InvokeSocketConnect(SocketConnectEventArgs socketConnectEventArgs_0)
		{
			bool flag = EventSink.socketConnectEventHandler_0 != null;
			if (flag)
			{
				EventSink.socketConnectEventHandler_0(socketConnectEventArgs_0);
			}
		}

		// Token: 0x040001EF RID: 495
		[CompilerGenerated]
		private static SocketConnectEventHandler socketConnectEventHandler_0;
	}
}
