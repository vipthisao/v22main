using System;
using System.Collections;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;

namespace RxjhServer.bbg
{
	// Token: 0x02000159 RID: 345
	public class AuthServer
	{
		// Token: 0x14000008 RID: 8
		// (add) Token: 0x06001D5F RID: 7519 RVA: 0x0021DF38 File Offset: 0x0021C138
		// (remove) Token: 0x06001D60 RID: 7520 RVA: 0x0021DF70 File Offset: 0x0021C170
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event MessageeDelegaterE OnSockMessage;

		// Token: 0x06001D61 RID: 7521 RVA: 0x00009648 File Offset: 0x00007848
		public AuthServer(string i, int pt)
		{
			this.totalSend = 0;
			this.totalReceive = 0;
			this.ip = i;
			this.port = pt;
			this.Start();
		}

		// Token: 0x06001D62 RID: 7522 RVA: 0x00009675 File Offset: 0x00007875
		public void CloseServer()
		{
			this.listenSocket.Close();
		}

		// Token: 0x06001D63 RID: 7523 RVA: 0x0021DFA8 File Offset: 0x0021C1A8
		public void Dispose()
		{
			while (AuthServer.clients.Count > 0)
			{
				((SockClienT)AuthServer.clients[0]).Dispose();
			}
			try
			{
				this.listenSocket.Shutdown(SocketShutdown.Both);
			}
			catch
			{
			}
			bool flag = this.listenSocket != null;
			if (flag)
			{
				this.listenSocket.Close();
			}
		}

		// Token: 0x06001D64 RID: 7524 RVA: 0x0021E024 File Offset: 0x0021C224
		public virtual void OnAccept(IAsyncResult ar)
		{
			try
			{
				Socket socket = this.listenSocket.EndAccept(ar);
				bool flag = socket != null;
				if (flag)
				{
					ClientConnection clientConnection = new ClientConnection(socket, new RemoveClientDelegateE(this.RemoveClient));
					AuthServer.clients.Add(clientConnection);
					clientConnection.OnSockMessage += this.connection1_OnSockMessage;
					clientConnection.Start();
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine("{0}", ex);
			}
			try
			{
				this.listenSocket.BeginAccept(new AsyncCallback(this.OnAccept), this.listenSocket);
			}
			catch
			{
				this.Dispose();
			}
		}

		// Token: 0x06001D65 RID: 7525 RVA: 0x0021E0E4 File Offset: 0x0021C2E4
		public void RemoveClient(SockClienT client)
		{
			using (new Lock(AuthServer.clients, "RemoveClient"))
			{
				AuthServer.clients.Remove(client);
			}
		}

		// Token: 0x06001D66 RID: 7526 RVA: 0x0021E130 File Offset: 0x0021C330
		public bool Start()
		{
			try
			{
				this.listenSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
				this.listenSocket.Bind(new IPEndPoint(IPAddress.Any, this.port));
				Form1.WriteLine(5, string.Concat(new object[]
				{
					"Start listening to Baibao port: ",
					this.port,
					" IP ",
					this.ip.ToString()
				}));
				this.listenSocket.Listen(10);
				this.listenSocket.BeginAccept(new AsyncCallback(this.OnAccept), this.listenSocket);
			}
			catch (Exception ex)
			{
				Console.WriteLine("Failled to list on port {0}\n{1}", this.port, ex.Message);
				Form1.WriteLine(1, string.Concat(new object[] { "Error listening on Baibao port ", this.port, "   ", ex.Message }));
				this.listenSocket = null;
				return false;
			}
			return true;
		}

		// Token: 0x06001D67 RID: 7527 RVA: 0x00009684 File Offset: 0x00007884
		private void connection1_OnSockMessage(object sender, SockClienT client)
		{
			this.RaiseMessageEvent(sender, client);
		}

		// Token: 0x06001D68 RID: 7528 RVA: 0x0021E250 File Offset: 0x0021C450
		private void RaiseMessageEvent(object Msg, SockClienT client)
		{
			bool flag = this.OnSockMessage != null;
			if (flag)
			{
				this.OnSockMessage(Msg, client);
			}
		}

		// Token: 0x04001519 RID: 5401
		public static ArrayList clients = new ArrayList();

		// Token: 0x0400151A RID: 5402
		private string ip;

		// Token: 0x0400151B RID: 5403
		private Socket listenSocket;

		// Token: 0x0400151C RID: 5404
		private int port;

		// Token: 0x0400151D RID: 5405
		public int totalReceive;

		// Token: 0x0400151E RID: 5406
		public int totalSend;
	}
}
