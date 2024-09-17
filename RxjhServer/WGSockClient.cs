using System;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text;

namespace RxjhServer
{
	// Token: 0x020000E3 RID: 227
	public class WGSockClient : IDisposable
	{
		// Token: 0x170004D7 RID: 1239
		// (get) Token: 0x06001397 RID: 5015 RVA: 0x001BCB60 File Offset: 0x001BAD60
		public IPAddress IP
		{
			get
			{
				try
				{
					return this.disposed ? null : ((IPEndPoint)this.clientSocket.RemoteEndPoint).Address;
				}
				catch
				{
					this.Dispose();
				}
				return null;
			}
		}

		// Token: 0x06001398 RID: 5016
		[DllImport("PkEnBk.dll", CharSet = CharSet.Ansi)]
		public static extern uint send_en(Socket s, string astr1, int len, int flags);

		// Token: 0x06001399 RID: 5017 RVA: 0x00006B44 File Offset: 0x00004D44
		public WGSockClient(Socket from, RemoveWGClientDelegate rftsl)
		{
			this.dataReceive = new byte[102400];
			this.disposed = false;
			this.removeFromTheServerList = rftsl;
			this.clientSocket = from;
		}

		// Token: 0x0600139A RID: 5018 RVA: 0x001BCBB4 File Offset: 0x001BADB4
		public void Dispose()
		{
			bool flag = !this.disposed;
			if (flag)
			{
				this.disposed = true;
				try
				{
					this.clientSocket.Shutdown(SocketShutdown.Both);
				}
				catch
				{
				}
				bool flag2 = this.clientSocket != null;
				if (flag2)
				{
					this.clientSocket.Close();
				}
				this.clientSocket = null;
				bool flag3 = this.removeFromTheServerList != null;
				if (flag3)
				{
					this.removeFromTheServerList(this);
				}
			}
		}

		// Token: 0x0600139B RID: 5019 RVA: 0x001BCC3C File Offset: 0x001BAE3C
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
						byte[] array = this.ProcessDataReceived(this.dataReceive, num);
						bool flag3 = array != null;
						if (flag3)
						{
							this.clientSocket.BeginSend(array, 0, array.Length, SocketFlags.None, new AsyncCallback(this.OnSended), this);
						}
						else
						{
							this.clientSocket.BeginReceive(this.dataReceive, 0, this.dataReceive.Length, SocketFlags.None, new AsyncCallback(this.OnReceiveData), this);
						}
					}
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine("{0}", ex.Message);
				this.Dispose();
			}
		}

		// Token: 0x0600139C RID: 5020 RVA: 0x001BCD1C File Offset: 0x001BAF1C
		public void OnSended(IAsyncResult ar)
		{
			try
			{
				bool flag = !this.disposed;
				if (flag)
				{
					this.clientSocket.EndSend(ar);
					this.clientSocket.BeginReceive((ar.AsyncState as WGSockClient).dataReceive, 0, (ar.AsyncState as WGSockClient).dataReceive.Length, SocketFlags.None, new AsyncCallback(this.OnReceiveData), ar.AsyncState);
				}
			}
			catch
			{
			}
		}

		// Token: 0x0600139D RID: 5021 RVA: 0x001BCDA4 File Offset: 0x001BAFA4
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
			}
		}

		// Token: 0x0600139E RID: 5022 RVA: 0x001BCDE8 File Offset: 0x001BAFE8
		public virtual byte[] ProcessDataReceived(byte[] data, int length)
		{
			return null;
		}

		// Token: 0x0600139F RID: 5023 RVA: 0x001BCDE8 File Offset: 0x001BAFE8
		public virtual byte[] DataReceived2(byte[] data, int length)
		{
			return null;
		}

		// Token: 0x060013A0 RID: 5024 RVA: 0x001BCDFC File Offset: 0x001BAFFC
		public virtual void Sendd(string str)
		{
			byte[] bytes = Encoding.Default.GetBytes(str);
			this.Transmit(bytes, bytes.Length);
		}

		// Token: 0x060013A1 RID: 5025 RVA: 0x001BCE24 File Offset: 0x001BB024
		public virtual void Transmit(byte[] toSendBuff, int len)
		{
			try
			{
				byte[] array = new byte[len + 6];
				array[0] = 170;
				array[1] = 102;
				Buffer.BlockCopy(Buffer.GetBytes(len), 0, array, 2, 4);
				Buffer.BlockCopy(toSendBuff, 0, array, 6, len);
				this.clientSocket.BeginSend(array, 0, len + 6, SocketFlags.None, new AsyncCallback(this.OnSended2), this);
			}
			catch (SocketException ex)
			{
				Form1.WriteLine(1, "帐号服务器 Transmiterror：" + ex.Message);
			}
			catch (Exception ex2)
			{
				Form1.WriteLine(1, "帐号服务器 Transmiterror：" + ex2.Message);
			}
		}

		// Token: 0x060013A2 RID: 5026 RVA: 0x001BCEDC File Offset: 0x001BB0DC
		public virtual void Send(byte[] toSendBuff, int len)
		{
			try
			{
				bool flag = !this.disposed;
				if (flag)
				{
					byte[] array = new byte[len];
					Buffer.BlockCopy(toSendBuff, 0, array, 0, len);
					this.clientSocket.BeginSend(array, 0, len, SocketFlags.None, new AsyncCallback(this.OnSended2), this);
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x060013A3 RID: 5027 RVA: 0x001BCF44 File Offset: 0x001BB144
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
			}
		}

		// Token: 0x060013A4 RID: 5028 RVA: 0x00006B73 File Offset: 0x00004D73
		public void Start()
		{
			this.clientSocket.BeginReceive(this.dataReceive, 0, this.dataReceive.Length, SocketFlags.None, new AsyncCallback(this.OnReceiveData), this);
		}

		// Token: 0x04000C99 RID: 3225
		public Socket clientSocket;

		// Token: 0x04000C9A RID: 3226
		private RemoveWGClientDelegate removeFromTheServerList;

		// Token: 0x04000C9B RID: 3227
		private byte[] dataReceive;

		// Token: 0x04000C9C RID: 3228
		private bool disposed;
	}
}
