using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Timers;
using DNGuard;
using RxjhServer;

// Token: 0x02000004 RID: 4
[global::DNGuard.SecureMethod]
public class AtServerConnect
{
	// Token: 0x06000003 RID: 3 RVA: 0x00009B9C File Offset: 0x00007D9C
	public AtServerConnect()
	{
		this.SoLieuPackage = new byte[10240000];
		this.timer_0 = new Timer(5000.0);
		this.timer_0.Elapsed += this.timer_0_Elapsed;
		this.timer_0.AutoReset = true;
		this.timer_0.Enabled = true;
	}

	// Token: 0x06000004 RID: 4 RVA: 0x00009C08 File Offset: 0x00007E08
	public void Dispose()
	{
		bool flag = this.timer_0 != null;
		if (flag)
		{
			this.timer_0.Enabled = false;
			this.timer_0.Close();
			this.timer_0.Dispose();
		}
		try
		{
			this.socket_0.Shutdown(SocketShutdown.Both);
		}
		catch
		{
		}
		bool flag2 = this.socket_0 != null;
		if (flag2)
		{
			this.socket_0.Close();
		}
		this.socket_0 = null;
	}

	// Token: 0x06000005 RID: 5 RVA: 0x00009C94 File Offset: 0x00007E94
	private void method_0(IAsyncResult iasyncResult_0)
	{
		try
		{
			((Socket)iasyncResult_0.AsyncState).EndConnect(iasyncResult_0);
			try
			{
				Form1.WriteLine(2, string.Concat(new object[]
				{
					"The attack server is successfully connected port ",
					World.AtPort,
					" IP ",
					World.AccountVerificationServerIP
				}));
				this.Transmit("攻击伺服器连接|" + World.GameServerPort2.ToString());
				this.socket_0.BeginReceive(this.SoLieuPackage, 0, this.SoLieuPackage.Length, SocketFlags.None, new AsyncCallback(this.OnReceiveData), this);
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "Máy chủ CongKich ConnectCallbackerror：" + ex.Message);
			}
		}
		catch (Exception ex2)
		{
			Form1.WriteLine(1, "Attack server connection error: " + ex2.Message);
		}
	}

	// Token: 0x06000006 RID: 6 RVA: 0x00009D8C File Offset: 0x00007F8C
	public virtual void OnReceiveData(IAsyncResult iasyncResult_0)
	{
		try
		{
			bool flag = this.socket_0.EndReceive(iasyncResult_0) > 0;
			if (flag)
			{
				this.socket_0.BeginReceive(this.SoLieuPackage, 0, this.SoLieuPackage.Length, SocketFlags.None, new AsyncCallback(this.OnReceiveData), this);
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "Attack server receiving error: " + ex.Message);
		}
	}

	// Token: 0x06000007 RID: 7 RVA: 0x00009E0C File Offset: 0x0000800C
	public void OnSended2(IAsyncResult iasyncResult_0)
	{
		try
		{
			this.socket_0.EndSend(iasyncResult_0);
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "Máy chủ CongKich Transmiterror：" + ex.Message);
		}
	}

	// Token: 0x06000008 RID: 8 RVA: 0x00009E58 File Offset: 0x00008058
	public void ProcessDataReceived(byte[] byte_0, int int_0)
	{
		try
		{
			int num = 0;
			byte[] array = new byte[4];
			global::System.Buffer.BlockCopy(byte_0, 2, array, 0, 4);
			int num2 = BitConverter.ToInt32(array, 0);
			bool flag = int_0 >= num2 + 6;
			if (flag)
			{
				try
				{
					for (;;)
					{
						byte[] array2 = new byte[num2];
						global::System.Buffer.BlockCopy(byte_0, num + 6, array2, 0, num2);
						num += num2 + 6;
						bool flag2 = array2[0] != 170 || array2[1] != 85 || num2 != 45;
						if (flag2)
						{
							goto IL_BE;
						}
						Players players;
						bool flag3 = World.allConnectedChars.TryGetValue((int)BitConverter.ToInt16(array2, 5), out players);
						if (flag3)
						{
							goto IL_BE;
						}
						goto IL_E7;
						IL_98:
						bool flag5;
						bool flag4 = !flag5;
						if (flag4)
						{
							global::System.Buffer.BlockCopy(byte_0, num + 2, array, 0, 4);
							num2 = (int)BitConverter.ToInt16(array, 0);
							continue;
						}
						break;
						IL_BE:
						bool flag6 = num < int_0 && byte_0[num] == 170;
						if (flag6)
						{
							flag5 = byte_0[num + 1] != 102;
							goto IL_98;
						}
						IL_E7:
						flag5 = true;
						goto IL_98;
					}
				}
				catch
				{
				}
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "CongKich xác nhận Người phát：" + ex.Message);
		}
	}

	// Token: 0x06000009 RID: 9 RVA: 0x00009FA0 File Offset: 0x000081A0
	public virtual void Send(byte[] byte_0, int int_0)
	{
		try
		{
			byte[] array = new byte[int_0 + 6];
			array[0] = 170;
			array[1] = 102;
			global::System.Buffer.BlockCopy(BitConverter.GetBytes(int_0), 0, array, 2, 4);
			global::System.Buffer.BlockCopy(byte_0, 0, array, 6, int_0);
			this.socket_0.BeginSend(array, 0, int_0 + 6, SocketFlags.None, new AsyncCallback(this.OnSended2), this);
		}
		catch (SocketException ex)
		{
			Form1.WriteLine(1, "Máy chủ CongKich Transmiterror：" + ex.Message);
		}
		catch (Exception ex2)
		{
			Form1.WriteLine(1, "Máy chủ CongKich Transmiterror：" + ex2.Message);
		}
	}

	// Token: 0x0600000A RID: 10 RVA: 0x0000A058 File Offset: 0x00008258
	public void Sestup()
	{
		try
		{
			IPEndPoint ipendPoint = new IPEndPoint(IPAddress.Parse(World.AccountVerificationServerIP), World.AtPort);
			this.socket_0 = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
			this.socket_0.UseOnlyOverlappedIO = true;
			this.socket_0.LingerState.Enabled = false;
			this.socket_0.ExclusiveAddressUse = false;
			this.socket_0.BeginConnect(ipendPoint, new AsyncCallback(this.method_0), this.socket_0);
		}
		catch (Exception ex)
		{
			Form1.WriteLine(2, string.Concat(new object[]
			{
				"Kết nối với lỗi máy chủ CongKich ",
				World.AccountVerificationServerPort,
				" IP ",
				World.AccountVerificationServerIP.ToString(),
				" ",
				ex.Message
			}));
		}
	}

	// Token: 0x0600000B RID: 11 RVA: 0x0000A13C File Offset: 0x0000833C
	private void timer_0_Elapsed(object sender, ElapsedEventArgs e)
	{
		bool flag = !this.socket_0.Connected;
		if (flag)
		{
			this.Sestup();
		}
	}

	// Token: 0x0600000C RID: 12 RVA: 0x0000A168 File Offset: 0x00008368
	public void Transmit(string string_0)
	{
		try
		{
			bool flag = this.socket_0 != null && this.socket_0.Connected;
			if (flag)
			{
				byte[] bytes = Encoding.Default.GetBytes(string_0);
				this.Send(bytes, bytes.Length);
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "Máy chủ CongKich Transmiterror：" + string_0 + ex.Message);
		}
	}

	// Token: 0x04000002 RID: 2
	private byte[] SoLieuPackage;

	// Token: 0x04000003 RID: 3
	private Socket socket_0;

	// Token: 0x04000004 RID: 4
	private Timer timer_0;
}
