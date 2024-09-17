using System;
using System.Collections;
using System.Net;
using System.Net.Sockets;

namespace RxjhServer
{
	// Token: 0x020000E2 RID: 226
	public class WGServer
	{
		// Token: 0x06001391 RID: 5009 RVA: 0x001BC86C File Offset: 0x001BAA6C
		public WGServer(string string_1, int int_1)
		{
			this.totalSend = 0;
			this.totalReceive = 0;
			this.string_0 = string_1;
			this.int_0 = int_1;
			IPEndPoint ipendPoint = new IPEndPoint(IPAddress.Any, this.int_0);
			this.addressFamily_0 = ipendPoint.Address.AddressFamily;
			this.ipaddress_0 = ipendPoint.Address;
		}

		// Token: 0x06001392 RID: 5010 RVA: 0x001BC8CC File Offset: 0x001BAACC
		public void Dispose()
		{
			while (WGServer.clients.Count > 0)
			{
				((WGSockClient)WGServer.clients[0]).Dispose();
			}
			try
			{
				this.socket_0.Shutdown(SocketShutdown.Both);
			}
			catch
			{
			}
			bool flag = this.socket_0 != null;
			if (flag)
			{
				this.socket_0.Close();
			}
		}

		// Token: 0x06001393 RID: 5011 RVA: 0x001BC948 File Offset: 0x001BAB48
		public virtual void OnAccept(IAsyncResult iasyncResult_0)
		{
			try
			{
				Socket socket = this.socket_0.EndAccept(iasyncResult_0);
				bool flag = socket != null;
				if (flag)
				{
					WGHandler wghandler = new WGHandler(socket, new RemoveWGClientDelegate(this.RemoveClient));
					object syncRoot = WGServer.clients.SyncRoot;
					object obj = syncRoot;
					lock (obj)
					{
						WGServer.clients.Add(wghandler);
					}
					wghandler.Start();
				}
			}
			catch
			{
			}
			try
			{
				this.socket_0.BeginAccept(new AsyncCallback(this.OnAccept), this.socket_0);
			}
			catch
			{
				this.Dispose();
			}
		}

		// Token: 0x06001394 RID: 5012 RVA: 0x001BCA18 File Offset: 0x001BAC18
		public void RemoveClient(WGSockClient wgsockClient_0)
		{
			(wgsockClient_0 as WGHandler).Logout();
			object syncRoot = WGServer.clients.SyncRoot;
			object obj = syncRoot;
			lock (obj)
			{
				WGServer.clients.Remove(wgsockClient_0);
			}
		}

		// Token: 0x06001395 RID: 5013 RVA: 0x001BCA70 File Offset: 0x001BAC70
		public bool Start()
		{
			try
			{
				this.socket_0 = new Socket(this.addressFamily_0, SocketType.Stream, ProtocolType.Tcp);
				this.socket_0.Bind(new IPEndPoint(IPAddress.Any, this.int_0));
				Form1.WriteLine(1, string.Concat(new object[]
				{
					"Start listening on the gateway service port:",
					this.int_0,
					" IPaddress:",
					this.ipaddress_0.ToString()
				}));
				this.socket_0.Listen(1000);
				this.socket_0.BeginAccept(new AsyncCallback(this.OnAccept), this.socket_0);
			}
			catch (Exception ex)
			{
				Console.WriteLine("Failled to list on port {0}\n{1}", this.int_0, ex.Message);
				this.socket_0 = null;
				return false;
			}
			return true;
		}

		// Token: 0x04000C91 RID: 3217
		public static ArrayList clients = new ArrayList();

		// Token: 0x04000C92 RID: 3218
		private IPAddress ipaddress_0;

		// Token: 0x04000C93 RID: 3219
		private AddressFamily addressFamily_0;

		// Token: 0x04000C94 RID: 3220
		private string string_0;

		// Token: 0x04000C95 RID: 3221
		private Socket socket_0;

		// Token: 0x04000C96 RID: 3222
		private int int_0;

		// Token: 0x04000C97 RID: 3223
		public int totalReceive;

		// Token: 0x04000C98 RID: 3224
		public int totalSend;
	}
}
