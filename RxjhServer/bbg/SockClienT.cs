using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using RxjhServer.HelperTools;

namespace RxjhServer.bbg
{
	// Token: 0x0200015C RID: 348
	public class SockClienT
	{
		// Token: 0x14000009 RID: 9
		// (add) Token: 0x06001D6E RID: 7534 RVA: 0x0021E664 File Offset: 0x0021C864
		// (remove) Token: 0x06001D6F RID: 7535 RVA: 0x0021E69C File Offset: 0x0021C89C
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event MessageeDelegaterE OnSockMessage;

		// Token: 0x17000829 RID: 2089
		// (get) Token: 0x06001D70 RID: 7536 RVA: 0x0021E6D4 File Offset: 0x0021C8D4
		public bool Disposed
		{
			get
			{
				return this.disposed;
			}
		}

		// Token: 0x1700082A RID: 2090
		// (get) Token: 0x06001D71 RID: 7537 RVA: 0x0021E6EC File Offset: 0x0021C8EC
		public IPAddress IP
		{
			get
			{
				try
				{
					bool flag = this.disposed;
					if (flag)
					{
						return null;
					}
					return ((IPEndPoint)this.clientSocket.RemoteEndPoint).Address;
				}
				catch
				{
					this.Dispose();
				}
				return null;
			}
		}

		// Token: 0x06001D72 RID: 7538 RVA: 0x000096A8 File Offset: 0x000078A8
		public SockClienT(Socket from, RemoveClientDelegateE rftsl)
		{
			this.dataReceive = new byte[1500];
			this.disposed = false;
			this.ms = new MemoryStream();
			this.removeFromTheServerList = rftsl;
			this.clientSocket = from;
		}

		// Token: 0x06001D73 RID: 7539 RVA: 0x0021E744 File Offset: 0x0021C944
		public void Dispose()
		{
			bool flag = !this.disposed;
			if (flag)
			{
				this.disposed = true;
				try
				{
					bool flag2 = this.removeFromTheServerList != null;
					if (flag2)
					{
						this.removeFromTheServerList(this);
					}
					this.clientSocket.Shutdown(SocketShutdown.Both);
				}
				catch
				{
				}
				bool flag3 = this.clientSocket != null;
				if (flag3)
				{
					this.clientSocket.Close();
				}
				this.clientSocket = null;
			}
		}

		// Token: 0x06001D74 RID: 7540 RVA: 0x0021E7CC File Offset: 0x0021C9CC
		public virtual void OnReceiveData(IAsyncResult ar)
		{
			try
			{
				bool flag = !this.disposed;
				if (flag)
				{
					int num = this.clientSocket.EndReceive(ar);
					bool flag2 = num <= 0;
					if (flag2)
					{
						this.Dispose();
					}
					else
					{
						this.ProcessDataReceived(this.dataReceive, num);
						this.Dispose();
					}
				}
			}
			catch (Exception)
			{
				this.Dispose();
			}
		}

		// Token: 0x06001D75 RID: 7541 RVA: 0x0021E844 File Offset: 0x0021CA44
		public void OnSended(IAsyncResult ar)
		{
			try
			{
				bool flag = !this.disposed;
				if (flag)
				{
					this.clientSocket.EndSend(ar);
					this.clientSocket.BeginReceive((ar.AsyncState as SockClienT).dataReceive, 0, (ar.AsyncState as SockClienT).dataReceive.Length, SocketFlags.None, new AsyncCallback(this.OnReceiveData), ar.AsyncState);
				}
			}
			catch
			{
				this.Dispose();
			}
		}

		// Token: 0x06001D76 RID: 7542 RVA: 0x0021E8D4 File Offset: 0x0021CAD4
		public void OnSended2(IAsyncResult ar)
		{
			try
			{
				bool flag = !this.disposed;
				if (flag)
				{
					this.clientSocket.EndSend(ar);
				}
			}
			catch (Exception)
			{
				this.Dispose();
			}
		}

		// Token: 0x06001D77 RID: 7543 RVA: 0x00002F6D File Offset: 0x0000116D
		public virtual void ProcessDataReceived(byte[] data, int length)
		{
		}

		// Token: 0x06001D78 RID: 7544 RVA: 0x0021E920 File Offset: 0x0021CB20
		public virtual void Sendd(string str)
		{
			byte[] bytes = Encoding.Default.GetBytes(str);
			this.Send(bytes, bytes.Length);
		}

		// Token: 0x06001D79 RID: 7545 RVA: 0x0021E948 File Offset: 0x0021CB48
		public virtual void Send(string str)
		{
			try
			{
				int num = 0;
				bool flag = !this.disposed;
				if (flag)
				{
					byte[] array = new byte[str.Length];
					Converter.ToBytes(str, array, ref num);
					this.clientSocket.BeginSend(array, 0, num, SocketFlags.None, new AsyncCallback(this.OnSended2), this);
				}
			}
			catch (Exception)
			{
				this.Dispose();
			}
		}

		// Token: 0x06001D7A RID: 7546 RVA: 0x0021E9BC File Offset: 0x0021CBBC
		public virtual void Send(byte[] toSendBuff, int len)
		{
			try
			{
				bool flag = !this.disposed;
				if (flag)
				{
					byte[] array = new byte[len + 6];
					array[0] = 170;
					array[1] = 102;
					Buffer.BlockCopy(BitConverter.GetBytes(len), 0, array, 2, 4);
					Buffer.BlockCopy(toSendBuff, 0, array, 6, len);
					this.clientSocket.BeginSend(array, 0, array.Length, SocketFlags.None, new AsyncCallback(this.OnSended2), this);
				}
			}
			catch (Exception)
			{
				this.Dispose();
			}
		}

		// Token: 0x06001D7B RID: 7547 RVA: 0x0021EA4C File Offset: 0x0021CC4C
		public virtual void Send(char[] toSendBuff, int len)
		{
			try
			{
				bool flag = !this.disposed;
				if (flag)
				{
					byte[] array = new byte[len];
					Buffer.BlockCopy(Encoding.GetEncoding("UTF-8").GetBytes(toSendBuff), 0, array, 0, len);
					this.clientSocket.BeginSend(array, 0, len, SocketFlags.None, new AsyncCallback(this.OnSended2), this);
				}
			}
			catch (Exception)
			{
				this.Dispose();
			}
		}

		// Token: 0x06001D7C RID: 7548 RVA: 0x0021EAC8 File Offset: 0x0021CCC8
		public virtual void Send(byte[] toSendBuff, int offset, int len)
		{
			try
			{
				bool flag = !this.disposed;
				if (flag)
				{
					byte[] array = new byte[len];
					Buffer.BlockCopy(toSendBuff, offset, array, 0, len);
					bool flag2 = !this.disposed;
					if (flag2)
					{
						this.clientSocket.BeginSend(array, 0, len, SocketFlags.None, new AsyncCallback(this.OnSended2), this);
					}
				}
			}
			catch (Exception)
			{
				this.Dispose();
			}
		}

		// Token: 0x06001D7D RID: 7549 RVA: 0x000096E2 File Offset: 0x000078E2
		public void Start()
		{
			this.clientSocket.BeginReceive(this.dataReceive, 0, this.dataReceive.Length, SocketFlags.None, new AsyncCallback(this.OnReceiveData), this);
		}

		// Token: 0x06001D7E RID: 7550 RVA: 0x0021EB44 File Offset: 0x0021CD44
		public void RaiseMessageEvent(string Msg)
		{
			bool flag = this.OnSockMessage != null;
			if (flag)
			{
				this.OnSockMessage(Msg, this);
			}
		}

		// Token: 0x04001520 RID: 5408
		public Socket clientSocket;

		// Token: 0x04001521 RID: 5409
		private byte[] dataReceive;

		// Token: 0x04001522 RID: 5410
		private bool disposed;

		// Token: 0x04001523 RID: 5411
		private MemoryStream ms;

		// Token: 0x04001524 RID: 5412
		private RemoveClientDelegateE removeFromTheServerList;
	}
}
