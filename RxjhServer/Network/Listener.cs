using System;
using System.Collections;
using System.Collections.Generic;
using System.Net;
using System.Net.Mail;
using System.Runtime.InteropServices;

namespace RxjhServer.Network
{
	// Token: 0x0200013C RID: 316
	public class Listener
	{
		// Token: 0x06001BAC RID: 7084 RVA: 0x00214028 File Offset: 0x00212228
		private void method_0()
		{
			this.showMsg_0 = new Listener.ShowMsg(this.method_6);
			this.Server.Event_2 += this.Server_OnPrepareListen;
			this.Server.Event_0 += this.Server_OnAccept;
			this.Server.Event_1 += this.Server_OnSend;
			this.Server.Event_3 += this.Server_OnReceive;
			this.Server.Event_4 += this.Server_OnClose;
			this.Server.Event_5 += this.Server_OnShutdown;
			this.method_5(AppState.Stoped);
		}
        public bool IsMacAddressAllowed(string userMac, int maxConnections)
        {
            int currentConnections = 0;
            List<Players> connectionsToClose = new List<Players>();

            foreach (Players player in World.allConnectedChars.Values)
            {
                if (player.UserMac == userMac)
                {
                    currentConnections++;
                    if (currentConnections > maxConnections)
                    {
                        connectionsToClose.Add(player);
                    }
                }
            }

            // Ngắt kết nối các kết nối vượt quá giới hạn
            foreach (Players player in connectionsToClose)
            {
                player.Client.Dispose();
            }

            return currentConnections <= maxConnections;
        }
        // Token: 0x06001BAD RID: 7085 RVA: 0x002140E0 File Offset: 0x002122E0
        public Listener(ushort ushort_0)
		{
			try
			{
				this.bool_0 = false;
				this.method_0();
				this.method_1(ushort_0);
			}
			catch (Exception ex)
			{
				this.method_5(AppState.Error);
				this.method_6(ex.Message);
			}
		}

		// Token: 0x06001BAE RID: 7086 RVA: 0x00053F44 File Offset: 0x00052144
		~Listener()
		{
		}

		// Token: 0x06001BAF RID: 7087 RVA: 0x0021414C File Offset: 0x0021234C
		private void method_1(ushort ushort_0)
		{
			try
			{
				this.method_5(AppState.Starting);
				this.Server.IpAddress = "0.0.0.0";
				this.Server.Port = ushort_0;
				this.Server.SendPolicy = ((World.MainServer == 1) ? SendPolicy.Safe : SendPolicy.Direct);
				bool flag = !this.Server.Start(World.ServerIDStart);
				if (flag)
				{
					this.method_5(AppState.Stoped);
					throw new Exception(string.Format("监听端口失Thua -> {0}({1})", this.Server.ErrorMessage, this.Server.ErrorCode));
				}
				World.MainSocket = true;
				World.GameServerPort2 = (int)ushort_0;
				this.method_6(string.Format("Start listening port {0}:{1}", "0.0.0.0", ushort_0));
				World.conn.Transmit(string.Concat(new object[]
				{
					"更新服务器端口|",
					World.ServerID,
					"|",
					Hasher.GetIP(),
					"|",
					ushort_0,
					"|",
					World.Encrypt,
					"|",
					World.EncryptionKey
				}));
				this.method_5(AppState.Started);
			}
			catch (Exception ex)
			{
				this.method_6(ex.Message);
			}
		}

		// Token: 0x06001BB0 RID: 7088 RVA: 0x002142B8 File Offset: 0x002124B8
		public void Stop()
		{
			try
			{
				this.method_5(AppState.Stoping);
				World.MainSocket = false;
				bool flag = !this.bool_0;
				if (flag)
				{
					bool flag2 = this.Server.Stop();
					if (flag2)
					{
						this.method_5(AppState.Stoped);
						this.bool_0 = true;
					}
					else
					{
						this.method_6("停止通信服务error");
					}
				}
			}
			catch (Exception ex)
			{
				this.method_6("停止通信服务error2 " + ex.Message);
			}
		}

		// Token: 0x06001BB1 RID: 7089 RVA: 0x00214344 File Offset: 0x00212544
		public void Dispose()
		{
			try
			{
				this.Server.Destroy();
			}
			catch (Exception ex)
			{
				this.method_6("终止通信服务error " + ex.Message);
			}
		}

		// Token: 0x06001BB2 RID: 7090 RVA: 0x00214390 File Offset: 0x00212590
		private HandleResult Server_OnShutdown()
		{
			this.method_6("stop communication component service");
			return HandleResult.Ok;
		}

		// Token: 0x06001BB3 RID: 7091 RVA: 0x002143B0 File Offset: 0x002125B0
		private void method_2(IntPtr intptr_0)
		{
			try
			{
				bool flag = !this.Server.Disconnect(intptr_0, true);
				if (flag)
				{
					throw new Exception(string.Format("Disconnect({0}) 错误", intptr_0));
				}
				this.method_6(string.Format("$({0}) Disconnect", intptr_0));
			}
			catch (Exception ex)
			{
				this.method_6(ex.Message);
			}
		}

		// Token: 0x06001BB4 RID: 7092 RVA: 0x00214428 File Offset: 0x00212628
		private HandleResult Server_OnPrepareListen(IntPtr intptr_0)
		{
			return HandleResult.Ok;
		}

		// Token: 0x06001BB5 RID: 7093 RVA: 0x0021443C File Offset: 0x0021263C
		private ClientInfo method_3(IntPtr intptr_0, string string_0, ushort ushort_0)
		{
			try
			{
				return new ClientInfo
				{
					ConnId = intptr_0,
					IpAddress = string_0,
					Port = ushort_0,
					Server = this.Server,
					WorldId = ((World.SuDung_SeriID_TangDan == 1) ? this.method_4(string_0) : this.method_4_new(string_0))
				};
			}
			catch
			{
			}
			return null;
		}

		// Token: 0x06001BB6 RID: 7094 RVA: 0x002144B4 File Offset: 0x002126B4
		private int method_4(string string_0)
		{
			bool flag = false;
			for (int i = World.ServerID * 100; i < 65500; i++)
			{
				NetState netState;
				bool flag2 = !World.list.TryGetValue(i, out netState) && i < 3000;
				if (flag2)
				{
					return i;
				}
			}
			bool flag3 = !flag;
			if (flag3)
			{
				for (int j = 300; j < 65500; j++)
				{
					NetState netState2;
					bool flag4 = !World.list.TryGetValue(j, out netState2);
					if (flag4)
					{
						return j;
					}
				}
			}
			return 0;
		}

		// Token: 0x06001BB7 RID: 7095 RVA: 0x00214558 File Offset: 0x00212758
		private int method_4_new(string string_0)
		{
			bool flag = World.GetUserSessionID == 0;
			if (flag)
			{
				World.GetUserSessionID = World.ServerID * 100;
			}
			World.GetUserSessionID++;
			NetState netState;
			bool flag2 = !World.list.TryGetValue(World.GetUserSessionID, out netState);
			int num;
			if (flag2)
			{
				num = World.GetUserSessionID;
			}
			else
			{
				num = 0;
			}
			return num;
		}

		// Token: 0x06001BB8 RID: 7096 RVA: 0x002145BC File Offset: 0x002127BC
		private static long smethod_0(string string_0)
		{
			char[] array = new char[] { '.' };
			string[] array2 = string_0.Split(array);
			return (long.Parse(array2[0]) << 24) | (long.Parse(array2[1]) << 16) | (long.Parse(array2[2]) << 8) | long.Parse(array2[3]);
		}
        public string UserMac = "";
        // Token: 0x06001BB9 RID: 7097 RVA: 0x00214610 File Offset: 0x00212810
        private HandleResult Server_OnAccept(IntPtr intptr_0, IntPtr intptr_1)
		{
			string empty = string.Empty;
			ushort num = 0;
			bool remoteAddress = this.Server.GetRemoteAddress(intptr_0, ref empty, ref num);
			if (remoteAddress)
			{

                string macAddress = this.UserMac;
                if (!IsMacAddressAllowed(macAddress, 3)) // Kiểm tra với giới hạn 4 kết nối
                {
                    this.method_2(intptr_0);
                    return HandleResult.Error;
                }
                bool blockIP = World.BlockIP;
				if (blockIP)
				{
					IPAddress ipaddress = new IPAddress((long)IPAddress.HostToNetworkOrder((int)Listener.smethod_0(empty)));
					bool flag = World.BipList.Contains(ipaddress);
					if (flag)
					{
						bool disconnect = World.Disconnect;
						if (disconnect)
						{
							this.method_2(intptr_0);
						}
						bool closeTheConnection = World.CloseTheConnection;
						if (closeTheConnection)
						{
							this.Stop();
						}
					}
					DateTime dateTime = DateTime.Now;
					int num2 = 0;
					foreach (NetState netState in World.list.Values)
					{
						bool flag2 = netState.ToString() == ipaddress.ToString();
						if (flag2)
						{
							dateTime = netState.Ljtime;
							num2++;
						}
					}
					bool flag3 = num2 > World.MaximumNumberOfConnectionsToTheGameLoginPort;
					if (flag3)
					{
						bool flag4 = (int)DateTime.Now.Subtract(dateTime).TotalMilliseconds >= World.MaximumConnectionTimeOfTheGameLoginPort;
						if (flag4)
						{
							return HandleResult.Ok;
						}
						Form1.WriteLine(1, "到达IPLonNhat连接数" + ipaddress.ToString());
						bool flag5 = World.AddToFilterList && !World.BipList.Contains(ipaddress);
						if (flag5)
						{
							World.BipList.Add(ipaddress);
						}
						this.method_2(intptr_0);
						try
						{
							Queue queue = Queue.Synchronized(new Queue());
							using (IEnumerator<NetState> enumerator2 = World.list.Values.GetEnumerator())
							{
								while (enumerator2.MoveNext())
								{
									NetState netState2 = enumerator2.Current;
									bool flag6 = netState2.ToString() == ipaddress.ToString();
									if (flag6)
									{
										queue.Enqueue(netState2);
									}
								}
								goto IL_1FE;
							}
							IL_1EB:
							((NetState)queue.Dequeue()).Dispose();
							IL_1FE:
							bool flag7 = queue.Count <= 0;
							if (flag7)
							{
								return HandleResult.Ok;
							}
							goto IL_1EB;
						}
						catch
						{
							return HandleResult.Ok;
						}
					}
					ClientInfo clientInfo = this.method_3(intptr_0, empty, num);
					bool flag8 = this.Server.SetConnectionExtra(intptr_0, clientInfo);
					if (flag8)
					{
						new NetState(clientInfo).Start();
					}
					else
					{
						this.method_6(string.Format(" > [{0},OnAccept] -> SetConnectionExtra(connId, ci) Error", intptr_0));
					}
				}
				else
				{
					ClientInfo clientInfo2 = this.method_3(intptr_0, empty, num);
					bool flag9 = this.Server.SetConnectionExtra(intptr_0, clientInfo2);
					if (flag9)
					{
						new NetState(clientInfo2).Start();
					}
					else
					{
						this.method_6(string.Format(" > [{0},OnAccept] -> SetConnectionExtra(connId, ci) Error", intptr_0));
					}
				}
			}
			else
			{
				this.method_6(string.Format(" > [{0},OnAccept] -> GetRemoteAddress(connId, ref ip, ref port) Error", intptr_0));
			}
			return HandleResult.Ok;
		}

		// Token: 0x06001BBA RID: 7098 RVA: 0x00214928 File Offset: 0x00212B28
		private HandleResult Server_OnSend(IntPtr intptr_0, byte[] byte_0)
		{
			World.GuiDi_TocDo += (double)byte_0.Length;
			return HandleResult.Ok;
		}

		// Token: 0x06001BBB RID: 7099 RVA: 0x0021494C File Offset: 0x00212B4C
		private HandleResult Server_OnReceive(IntPtr intptr_0, byte[] byte_0)
		{
			HandleResult handleResult;
			try
			{
				IntPtr zero = IntPtr.Zero;
				bool connectionExtra = this.Server.GetConnectionExtra(intptr_0, ref zero);
				if (connectionExtra)
				{
					ClientInfo clientInfo = (ClientInfo)Marshal.PtrToStructure(zero, typeof(ClientInfo));
					int num = byte_0.Length;
					bool flag = num <= 0;
					if (flag)
					{
						return HandleResult.Error;
					}
					World.TiepNhan_TocDo += (double)num;
					using (new Lock(clientInfo.Client.m_Buffer, "this.m_Buffer"))
					{
						clientInfo.Client.m_Buffer.Enqueue(byte_0, 0, num);
					}
					clientInfo.Client.HandleReceive(clientInfo.Client);
				}
				handleResult = HandleResult.Ok;
			}
			catch (Exception)
			{
				handleResult = HandleResult.Error;
			}
			return handleResult;
		}

		// Token: 0x06001BBC RID: 7100 RVA: 0x00214A34 File Offset: 0x00212C34
		private HandleResult Server_OnClose(IntPtr UserSessionID, SocketOperation socketOperation_0, int int_0)
		{
			int num = 0;
			try
			{
				Form1.WriteLine(3, "intptr_0 : " + UserSessionID.ToString());
				IntPtr zero = IntPtr.Zero;
				bool connectionExtra = this.Server.GetConnectionExtra(UserSessionID, ref zero);
				if (connectionExtra)
				{
					num = 1;
					((ClientInfo)Marshal.PtrToStructure(zero, typeof(ClientInfo))).Client.logout(socketOperation_0, int_0);
					num = 2;
				}
				bool flag = int_0 == 0;
				if (flag)
				{
					this.method_6(string.Format("[Disconnect ConnectionID:{0} ExceStep:{1}]", UserSessionID, num));
				}
				else
				{
					this.method_6(string.Format("[Disconnect ConnectionID:{0} ExceStep:{1}] -> OP:{2},CODE:{3}", new object[] { UserSessionID, num, socketOperation_0, int_0 }));
				}
				num = 3;
				bool flag2 = !this.Server.SetConnectionExtra(UserSessionID, null);
				if (flag2)
				{
					num = 4;
					this.method_6(string.Format("[Disconnect error:SetConnectionExtra({0}, null) fail ExceStep:{1}] -> OP:{2},CODE:{3}", new object[] { UserSessionID, 4, socketOperation_0, int_0 }));
				}
			}
			catch (Exception ex)
			{
				this.method_6(string.Concat(new object[]
				{
					"Disconnect error ConnectionID:",
					UserSessionID.ToString(),
					" OP:",
					socketOperation_0.ToString(),
					" CODE:",
					int_0,
					" ExceStep:",
					num,
					" ExceptionMsg:",
					ex.Message
				}));
			}
			return HandleResult.Ok;
		}

		// Token: 0x06001BBD RID: 7101 RVA: 0x00008FAA File Offset: 0x000071AA
		private void method_5(AppState appState_1)
		{
			this.appState_0 = appState_1;
			World.SocketState = this.appState_0.ToString();
		}

		// Token: 0x06001BBE RID: 7102 RVA: 0x00008FCA File Offset: 0x000071CA
		private void method_6(string string_0)
		{
			Form1.WriteLine(1, string_0);
		}

		// Token: 0x040014A9 RID: 5289
		private AppState appState_0 = AppState.Stoped;

		// Token: 0x040014AA RID: 5290
		public TcpServer Server = new TcpServer();

		// Token: 0x040014AB RID: 5291
		private Listener.ShowMsg showMsg_0;

		// Token: 0x040014AC RID: 5292
		private bool bool_0;

		// Token: 0x0200013D RID: 317
		// (Invoke) Token: 0x06001BC0 RID: 7104
		private delegate void ShowMsg(string string_0);
	}
}
