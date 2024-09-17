using System;
using System.Net.Sockets;
using System.Timers;
using RxjhServer.DbClss;
using RxjhServer.HelperTools;

namespace RxjhServer.Network
{
	// Token: 0x0200013E RID: 318
	public class NetState : IDisposable
	{
        // Thêm thuộc tính Socket vào đây
        public Socket Socket { get; set; }

        // Token: 0x170007F7 RID: 2039
        // (get) Token: 0x06001BC3 RID: 7107 RVA: 0x00214BF8 File Offset: 0x00212DF8
        // (set) Token: 0x06001BC4 RID: 7108 RVA: 0x00008FD5 File Offset: 0x000071D5
        public IntPtr ConnId
		{
			get
			{
				return this._ConnId;
			}
			set
			{
				this._ConnId = value;
			}
		}

		// Token: 0x170007F8 RID: 2040
		// (get) Token: 0x06001BC5 RID: 7109 RVA: 0x00214C10 File Offset: 0x00212E10
		// (set) Token: 0x06001BC6 RID: 7110 RVA: 0x00008FDF File Offset: 0x000071DF
		public int WorldId
		{
			get
			{
				return this._WorldId;
			}
			set
			{
				this._WorldId = value;
			}
		}

		// Token: 0x170007F9 RID: 2041
		// (get) Token: 0x06001BC7 RID: 7111 RVA: 0x00214C28 File Offset: 0x00212E28
		// (set) Token: 0x06001BC8 RID: 7112 RVA: 0x00008FE9 File Offset: 0x000071E9
		public bool OffAttack
		{
			get
			{
				return this._OffAttack;
			}
			set
			{
				this._OffAttack = value;
			}
		}

		// Token: 0x170007FA RID: 2042
		// (get) Token: 0x06001BC9 RID: 7113 RVA: 0x00214C40 File Offset: 0x00212E40
		// (set) Token: 0x06001BCA RID: 7114 RVA: 0x00008FF3 File Offset: 0x000071F3
		public bool TreoMay
		{
			get
			{
				return this._TreoMay;
			}
			set
			{
				this._TreoMay = value;
			}
		}

		// Token: 0x170007FB RID: 2043
		// (get) Token: 0x06001BCB RID: 7115 RVA: 0x00214C58 File Offset: 0x00212E58
		// (set) Token: 0x06001BCC RID: 7116 RVA: 0x00008FFD File Offset: 0x000071FD
		public string BindAccount
		{
			get
			{
				return this._BindAccount;
			}
			set
			{
				this._BindAccount = value;
			}
		}

		// Token: 0x170007FC RID: 2044
		// (get) Token: 0x06001BCD RID: 7117 RVA: 0x00214C70 File Offset: 0x00212E70
		// (set) Token: 0x06001BCE RID: 7118 RVA: 0x00009007 File Offset: 0x00007207
		public Players Player
		{
			get
			{
				return this._Player;
			}
			set
			{
				this._Player = value;
			}
		}

		// Token: 0x170007FD RID: 2045
		// (get) Token: 0x06001BCF RID: 7119 RVA: 0x00214C88 File Offset: 0x00212E88
		private ByteQueue mBuffer
		{
			get
			{
				return this.m_Buffer;
			}
		}

		// Token: 0x170007FE RID: 2046
		// (get) Token: 0x06001BD0 RID: 7120 RVA: 0x00214CA0 File Offset: 0x00212EA0
		// (set) Token: 0x06001BD1 RID: 7121 RVA: 0x00009011 File Offset: 0x00007211
		public bool Running
		{
			get
			{
				return this.m_Running;
			}
			set
			{
				this.m_Running = value;
			}
		}

		// Token: 0x170007FF RID: 2047
		// (get) Token: 0x06001BD2 RID: 7122 RVA: 0x00214CB8 File Offset: 0x00212EB8
		// (set) Token: 0x06001BD3 RID: 7123 RVA: 0x0000901B File Offset: 0x0000721B
		public Timer Timer_0
		{
			get
			{
				return this.timer_0;
			}
			set
			{
				this.timer_0 = value;
			}
		}

		// Token: 0x17000800 RID: 2048
		// (get) Token: 0x06001BD4 RID: 7124 RVA: 0x00214CD0 File Offset: 0x00212ED0
		// (set) Token: 0x06001BD5 RID: 7125 RVA: 0x00009025 File Offset: 0x00007225
		public string port
		{
			get
			{
				return this._port;
			}
			set
			{
				this._port = value;
			}
		}

		// Token: 0x06001BD6 RID: 7126 RVA: 0x00214CE8 File Offset: 0x00212EE8
		public override string ToString()
		{
			return this.m_ToString;
		}

        // Token: 0x06001BD7 RID: 7127 RVA: 0x00214D00 File Offset: 0x00212F00
        public void delWorldIdd(int WId)
        {
            try
            {
                bool flag = World.InConnectList(WId);
                if (flag)
                {
                    World.list.Remove(WId);
                    Form1.WriteLine(1, $"NetState ID: {WId} removed from World list");
                }
                else
                {
                    Form1.WriteLine(1, $"NetState ID: {WId} not found in World list");
                }
            }
            catch (Exception ex)
            {
                Form1.WriteLine(1, string.Concat(new object[]
                {
            "delWorldIdd()error",
            this.WorldId,
            "|",
            this.ToStringValue,
            " ",
            ex.Message
                }));
            }
        }




        // Token: 0x06001BD8 RID: 7128 RVA: 0x00053F44 File Offset: 0x00052144
        ~NetState()
		{
		}

		// Token: 0x06001BD9 RID: 7129 RVA: 0x00214D98 File Offset: 0x00212F98
		//public NetState(ClientInfo Ci)
		//{
		//	try
		//	{
		//		this.ConnId = Ci.ConnId;
		//		this.Server = Ci.Server;
		//		this.Ljtime = DateTime.Now;
		//		this.TreoMay = false;
		//		this.m_Buffer = new ByteQueue();
		//		this.m_Running = false;
		//		this.bool_0 = false;
		//		this.m_ToString = Ci.IpAddress;
		//		this.port = Ci.Port.ToString();
		//		this.WorldId = Ci.WorldId;
		//		bool flag = !World.InConnectList(this.WorldId);
		//		if (flag)
		//		{
		//			World.list.Add(this.WorldId, this);
		//		}
		//		else
		//		{
		//			Form1.WriteLine(3, string.Concat(new object[] { this.WorldId, " 断开卡号连接 ", this.m_ToString, ":", this.port }));
		//			this.Server.Disconnect(this.ConnId, true);
		//		}
		//		this.Player = new Players(this);
		//		this.Timer_0 = new Timer(3000.0);
		//		this.Timer_0.Elapsed += this.method_0;
		//		this.Timer_0.AutoReset = true;
		//		this.Timer_0.Enabled = true;
		//		Form1.WriteLine(3, string.Concat(new object[]
		//		{
		//			"Connect ConnectionID[",
		//			this.ConnId.ToInt32(),
		//			"]-FullServerID[",
		//			this.WorldId,
		//			"]-IPAddress[",
		//			this.m_ToString,
		//			":",
		//			this.port,
		//			"]"
		//		}));
		//	}
		//	catch (Exception ex)
		//	{
		//		this.Server.Disconnect(this.ConnId, true);
		//		Form1.WriteLine(3, string.Concat(new object[] { this.WorldId, " Error initializing client connection ", this.m_ToString, ":", this.port, "|", ex.Message }));
		//	}
		//}
        public NetState(ClientInfo Ci)
        {
            try
            {
                this.ConnId = Ci.ConnId;
                this.Server = Ci.Server;
                this.Ljtime = DateTime.Now;
                this.TreoMay = false;
                this.m_Buffer = new ByteQueue();
                this.m_Running = false;
                this.bool_0 = false;
                this.m_ToString = Ci.IpAddress;
                this.port = Ci.Port.ToString();
                this.WorldId = Ci.WorldId;
                this.Socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

                if (!World.InConnectList(this.WorldId))
                {
                    World.list.Add(this.WorldId, this);
                }
                else
                {
                    Form1.WriteLine(3, $"{this.WorldId} 断开卡号连接 {this.m_ToString}:{this.port}");
                    this.Server.Disconnect(this.ConnId, true);
                }

                this.Player = new Players(this);
                this.Timer_0 = new Timer(3000.0);
                this.Timer_0.Elapsed += this.method_0;
                this.Timer_0.AutoReset = true;
                this.Timer_0.Enabled = true;
                Form1.WriteLine(3, $"Connect ConnectionID[{this.ConnId.ToInt32()}]-FullServerID[{this.WorldId}]-IPAddress[{this.m_ToString}:{this.port}]");
            }
            catch (Exception ex)
            {
                this.Server.Disconnect(this.ConnId, true);
                Form1.WriteLine(3, $"{this.WorldId} Error initializing client connection {this.m_ToString}:{this.port}|{ex.Message}");
            }
        }

        // Token: 0x06001BDA RID: 7130 RVA: 0x00215040 File Offset: 0x00213240
        private void method_0(object sender, ElapsedEventArgs e)
		{
			bool flag = !this.VersionVerification;
			if (flag)
			{
				Form1.WriteLine(1, this.WorldId.ToString() + " 自动断开Event " + this.ToString());
				this.Dispose(true);
			}
			bool flag2 = this.Timer_0 != null;
			if (flag2)
			{
				this.Timer_0.Enabled = false;
				this.Timer_0.Close();
				this.Timer_0.Dispose();
				this.Timer_0 = null;
			}
		}

		// Token: 0x06001BDB RID: 7131 RVA: 0x002150C8 File Offset: 0x002132C8
		private void reflashClient()
		{
			this.Server.SetConnectionExtra(this.ConnId, new ClientInfo
			{
				ConnId = this.ConnId,
				IpAddress = this.ToString(),
				Port = ushort.Parse(this.port),
				Server = this.Server,
				WorldId = this.WorldId,
				Client = this
			});
		}

		// Token: 0x06001BDC RID: 7132 RVA: 0x0021513C File Offset: 0x0021333C
		public void Start()
		{
			bool flag = this.Player != null;
			if (flag)
			{
				this.m_Running = true;
				this.reflashClient();
			}
		}

		// Token: 0x06001BDD RID: 7133 RVA: 0x00215168 File Offset: 0x00213368
		public void IDout()
		{
			try
			{
				bool flag = this.Player != null;
				if (flag)
				{
					World.conn.Transmit(string.Concat(new object[]
					{
						"用户登出|",
						this.Player.Userid,
						"|",
						World.ServerID
					}));
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, string.Concat(new object[]
				{
					"IDout()error",
					this.WorldId,
					"|",
					this.ToString(),
					" ",
					ex.Message
				}));
			}
		}

		// Token: 0x06001BDE RID: 7134 RVA: 0x0021522C File Offset: 0x0021342C
		public void HandleReceive(NetState ns)
		{
			try
			{
				bool flag = this.mBuffer != null && this.mBuffer.Length > 0;
				if (flag)
				{
					using (new Lock(this.mBuffer, "HandleReceive"))
					{
						int num = this.mBuffer.Length;
						while (num > 0 && this.Running && num > 4)
						{
							int num2 = (int)Buffer.ToInt16(this.mBuffer.GetPacketID(), 0);
							bool flag2 = num2 <= 0;
							if (flag2)
							{
								this.mBuffer.Clear();
								break;
							}
							int num3 = num2 + 6;
							bool flag3 = num < num3;
							if (flag3)
							{
								bool flag4 = 170 != this.mBuffer.m_Buffer[0] && 85 != this.mBuffer.m_Buffer[1];
								if (flag4)
								{
									this.mBuffer.Clear();
								}
								break;
							}
							byte[] array = new byte[num3];
							this.mBuffer.Dequeue(array, 0, num3);
							num = this.mBuffer.Length;
							bool flag5 = 170 != array[0] || 85 != array[1];
							if (flag5)
							{
								this.mBuffer.Clear();
								break;
							}
							bool flag6 = array[num3 - 2] != 85 || array[num3 - 1] != 170;
							if (flag6)
							{
								this.mBuffer.Clear();
								break;
							}
							this.Player.ManagePacket(array, array.Length);
						}
					}
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, string.Concat(new object[]
				{
					"HandleReceive()error",
					this.WorldId,
					"|",
					this.ToString(),
					" ",
					(ex != null) ? ex.ToString() : null
				}));
				this.Server.Disconnect(this.ConnId, true);
			}
		}

		// Token: 0x06001BDF RID: 7135 RVA: 0x00215470 File Offset: 0x00213670
		public void Send_Map_Data(byte[] byte_0, int int_1)
		{
			byte[] array = new byte[int_1 + 2];
			array[0] = 170;
			array[1] = 85;
			Buffer.BlockCopy(Buffer.GetBytes(int_1 - 4), 0, array, 2, 2);
			Buffer.BlockCopy(byte_0, 4, array, 4, 2);
			Buffer.BlockCopy(byte_0, 6, array, 8, int_1 - 8);
			array[array.Length - 2] = 85;
			array[array.Length - 1] = 170;
			this.Send(array, array.Length);
		}

		// Token: 0x06001BE0 RID: 7136 RVA: 0x002154E0 File Offset: 0x002136E0
		public void Send(byte[] bytes, int len)
		{
			bool flag = this.m_Running && !this.TreoMay;
			if (flag)
			{
				this.Server.Send(this.ConnId, bytes, len);
			}
		}

		// Token: 0x06001BE1 RID: 7137 RVA: 0x0021551C File Offset: 0x0021371C
		public void SendSinglePackage(byte[] toSendBuff, int len)
		{
			byte[] array = new byte[(int)(Buffer.ToInt16(toSendBuff, 9) + 7)];
			Buffer.BlockCopy(toSendBuff, 5, array, 0, array.Length);
			this.method_1(array, array.Length, 1);
		}

		// Token: 0x06001BE2 RID: 7138 RVA: 0x00215554 File Offset: 0x00213754
		private void SendSinglePackage_PackageTransmit(byte[] toSendBuff, int length, int xl)
		{
			byte[] array = new byte[length + 15];
			array[0] = 170;
			array[1] = 85;
			Buffer.BlockCopy(Buffer.GetBytes(length + 9), 0, array, 2, 2);
			Buffer.BlockCopy(toSendBuff, 0, array, 4, length);
			array[array.Length - 2] = 85;
			array[array.Length - 1] = 170;
			this.Send(array, array.Length);
		}

		// Token: 0x06001BE3 RID: 7139 RVA: 0x002155B8 File Offset: 0x002137B8
		private void method_1(byte[] toSendBuff, int length, int xl)
		{
			try
			{
				byte[] array = new byte[toSendBuff.Length + 15];
				array[0] = 170;
				array[1] = 85;
				Buffer.BlockCopy(BitConverter.GetBytes(toSendBuff.Length + 9), 0, array, 2, 2);
				Buffer.BlockCopy(toSendBuff, 0, array, 4, toSendBuff.Length);
				array[array.Length - 2] = 85;
				array[array.Length - 1] = 170;
				this.Send(array, array.Length);
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, string.Concat(new object[] { "Send()_Send多包加密发送错误", this.WorldId, "|", ex.Message }));
			}
		}

		// Token: 0x06001BE4 RID: 7140 RVA: 0x00215674 File Offset: 0x00213874
		public void SendMultiplePackage(byte[] toSendBuff, int len)
		{
			byte[] array = new byte[4];
			Buffer.BlockCopy(toSendBuff, 4, array, 0, 2);
			byte[] array2 = new byte[(int)(Buffer.ToInt16(toSendBuff, 8) + 7)];
			Buffer.BlockCopy(array, 0, array2, 0, 4);
			Buffer.BlockCopy(toSendBuff, 6, array2, 4, array2.Length - 4);
			this.SendMultiplePackageEncryption(array2, array2.Length, 1);
		}

		// Token: 0x06001BE5 RID: 7141 RVA: 0x002156CC File Offset: 0x002138CC
		public void method_2(byte[] toSendBuff, int len)
		{
			int num = (int)BitConverter.ToInt16(toSendBuff, 8);
			byte[] array = new byte[num + 6];
			Buffer.BlockCopy(toSendBuff, 4, array, 0, array.Length);
			this.SendSinglePackage_PackageTransmit(array, array.Length, 1);
		}

		// Token: 0x06001BE6 RID: 7142 RVA: 0x00215704 File Offset: 0x00213904
		public void SendMulpacket(byte[] toSendBuff, int len)
		{
			bool flag = World.jlMsg == 1;
			if (flag)
			{
				Form1.WriteLine(0, "Send多包()");
			}
			bool running = this.m_Running;
			if (running)
			{
				int num = 0;
				try
				{
					num = 1;
					byte[] array = new byte[(int)(BitConverter.ToInt16(toSendBuff, 8) + 5)];
					num = 2;
					Buffer.BlockCopy(toSendBuff, 4, array, 0, array.Length);
					this.method_3(array, array.Length, 1);
				}
				catch (Exception ex)
				{
					string text = Converter.ToString(toSendBuff);
					Form1.WriteLine(1, string.Concat(new object[] { "Send()_Send多包", this.WorldId, "|", ex.Message, "错误地方", num, "封包", text }));
				}
			}
		}

		// Token: 0x06001BE7 RID: 7143 RVA: 0x002157E4 File Offset: 0x002139E4
		private void method_3(byte[] bytes, int length, int A_2)
		{
			bool flag = World.jlMsg == 1;
			if (flag)
			{
				Form1.WriteLine(0, "Send多包加密()");
			}
			int num = 0;
			try
			{
				num = 1;
				byte[] array;
				int num2 = this.SendDuopak3(bytes, length, out array);
				num = 2;
				byte[] array2 = new byte[num2 + 16];
				num = 3;
				Buffer.BlockCopy(BitConverter.GetBytes(192), 0, array2, 0, 2);
				num = 4;
				Buffer.BlockCopy(BitConverter.GetBytes(num2 + 4), 0, array2, 2, 2);
				num = 5;
				Buffer.BlockCopy(BitConverter.GetBytes(num2), 0, array2, 4, 2);
				num = 6;
				Buffer.BlockCopy(BitConverter.GetBytes(length), 0, array2, 6, 2);
				num = 7;
				Buffer.BlockCopy(array, 0, array2, 8, num2);
				num = 8;
				this.SendMultiplePackage_PackageTransmit(array2, array2.Length, A_2);
			}
			catch (Exception ex)
			{
				byte[] array3;
				int num3 = this.SendDuopak3(bytes, length, out array3);
				byte[] array4 = new byte[num3 + 16];
				Form1.WriteLine(100, string.Concat(new object[]
				{
					"Send()_Send多包加密", this.WorldId, "长度", length, "错误地方", num, "outlin", num3, "-newBuffer长度-", array4.Length,
					"-Buffer长度-", array3.Length, "异常", ex.Message
				}));
			}
		}

		// Token: 0x06001BE8 RID: 7144 RVA: 0x0021596C File Offset: 0x00213B6C
		private void SendMultiplePackageEncryption(byte[] toSendBuff, int length, int xl)
		{
			try
			{
				string text = "";
				for (int i = 0; i < toSendBuff.Length; i++)
				{
					text = text + " " + toSendBuff[i].ToString();
				}
				byte[] array;
				int num = this.SendDuopak3(toSendBuff, length, out array);
				Converter.ToString(toSendBuff);
				Converter.ToString(array);
				byte[] array2 = new byte[num + 8];
				Buffer.BlockCopy(Buffer.GetBytes(588), 0, array2, 0, 2);
				Buffer.BlockCopy(Buffer.GetBytes(num + 4), 0, array2, 2, 2);
				Buffer.BlockCopy(Buffer.GetBytes(num), 0, array2, 4, 2);
				Buffer.BlockCopy(Buffer.GetBytes(length), 0, array2, 6, 2);
				Buffer.BlockCopy(array, 0, array2, 8, num);
				Converter.ToString(array2);
				this.SendMultiplePackage_PackageTransmit(array2, array2.Length, xl);
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, string.Concat(new object[] { "Send()_SendMultiplePackageEncryptionTransmit错误", this.WorldId, "|", ex.Message }));
			}
		}

		// Token: 0x06001BE9 RID: 7145 RVA: 0x00215A90 File Offset: 0x00213C90
		private void SendMultiplePackage_PackageTransmit(byte[] toSendBuff, int length, int xl)
		{
			byte[] array = new byte[length + 20];
			array[0] = 170;
			array[1] = 85;
			Buffer.BlockCopy(Buffer.GetBytes(length + 14), 0, array, 2, 2);
			Buffer.BlockCopy(Buffer.GetBytes(xl), 0, array, 4, 4);
			Buffer.BlockCopy(toSendBuff, 0, array, 8, length);
			array[array.Length - 2] = 85;
			array[array.Length - 1] = 170;
			this.Send(array, array.Length);
		}

		// Token: 0x06001BEA RID: 7146 RVA: 0x00215B04 File Offset: 0x00213D04
		public void Offline(int OffAttack_Active = 0)
		{
			bool flag = this.Server.Disconnect(this.ConnId, true);
			if (flag)
			{
				this.bool_1 = true;
				this.TreoMay = true;
				World.OffLine_SoLuong++;
				bool flag2 = OffAttack_Active != 0;
				if (flag2)
				{
					this.OffAttack = true;
				}
				Form1.WriteLine(3, string.Concat(new string[]
				{
					this.WorldId.ToString(),
					" - OffAttack_Active: ",
					OffAttack_Active.ToString(),
					" - ",
					this.ToString()
				}));
			}
			else
			{
				Form1.WriteLine(3, this.WorldId.ToString() + " 离线TreoMay错误 " + this.ToString());
			}
		}

		// Token: 0x06001BEB RID: 7147 RVA: 0x00215BC8 File Offset: 0x00213DC8
		public void DisposedOffline()
		{
			try
			{
				int num = this.ConnId.ToInt32();
				int worldId = this.WorldId;
				string text = this.ToString();
				this.TreoMay = false;
				this.bool_1 = true;
				this.m_Running = false;
				bool flag = this.m_Buffer != null;
				if (flag)
				{
					this.m_Buffer.Dispose();
					this.m_Buffer = null;
				}
				bool flag2 = this.Timer_0 != null;
				if (flag2)
				{
					this.Timer_0.Enabled = false;
					this.Timer_0.Close();
					this.Timer_0.Dispose();
					this.Timer_0 = null;
				}
				this.IDout();
				bool flag3 = this.Player != null;
				if (flag3)
				{
					this.Player.Logout();
					this.Player.Dispose();
				}
				Players players;
				bool flag4 = World.allConnectedChars.TryGetValue(this.WorldId, out players);
				if (flag4)
				{
					World.allConnectedChars.Remove(this.WorldId);
				}
				this.Player = null;
				this.delWorldIdd(this.WorldId);
				Form1.WriteLine(3, string.Concat(new object[] { "退出TreoMay 连接ID[", num, "]CharacterFullServerID[", worldId, "] IP地址[", text, "] ExceStep:", 18 }));
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, string.Concat(new object[]
				{
					" ProcessDisposedOffline()error",
					this.WorldId,
					"|",
					this.ToString(),
					" ",
					ex.Message
				}));
			}
		}

		// Token: 0x06001BEC RID: 7148 RVA: 0x00215DA0 File Offset: 0x00213FA0
		public void logout(SocketOperation enOperation, int errorCode)
		{
			int num = 0;
			try
			{
				num = 1;
				string text = "";
				NetState netState;
				bool flag = World.list.TryGetValue(this.WorldId, out netState);
				if (flag)
				{
					num = 2;
					bool flag2 = !this.TreoMay;
					if (flag2)
					{
						num = 3;
						int num2 = this.ConnId.ToInt32();
						int worldId = this.WorldId;
						string text2 = this.ToString() + ":" + this.port;
						this.TreoMay = false;
						this.bool_1 = true;
						this.m_Running = false;
						num = 4;
						bool flag3 = this.m_Buffer != null;
						if (flag3)
						{
							this.m_Buffer.Dispose();
							this.m_Buffer = null;
						}
						num = 5;
						bool flag4 = this.Timer_0 != null;
						if (flag4)
						{
							this.Timer_0.Enabled = false;
							this.Timer_0.Close();
							this.Timer_0.Dispose();
							this.Timer_0 = null;
						}
						num = 6;
						bool online = this.Online;
						if (online)
						{
							this.IDout();
							num = 7;
						}
						num = 8;
						bool flag5 = this.Player != null;
						if (flag5)
						{
							text = this.Player.Userid;
							num = 9;
							bool flag6 = !this.Player.Exiting;
							if (flag6)
							{
								num = 10;
								this.Player.Logout();
								num = 11;
							}
							num = 12;
							this.Player.Dispose();
							num = 13;
						}
						num = 14;
						Players players;
						bool flag7 = World.allConnectedChars.TryGetValue(this.WorldId, out players);
						if (flag7)
						{
							num = 15;
							World.allConnectedChars.Remove(this.WorldId);
							num = 16;
						}
						num = 17;
						this.Player = null;
						this.delWorldIdd(this.WorldId);
						num = 18;
						RxjhClass.DeleteUserLogin(text);
						Form1.WriteLine(3, string.Concat(new object[] { "Exit ConnectionID[", num2, "]CharacterFullServerID[", worldId, "] IPAddress[", text2, "] ExceStep:", 18 }));
					}
				}
			}
			catch
			{
				Form1.WriteLine(3, "Exit Error ExceStep:" + num.ToString());
			}
		}

		// Token: 0x06001BED RID: 7149 RVA: 0x0000902F File Offset: 0x0000722F
		public void Dispose()
		{
			this.Dispose(true);
		}

        // Token: 0x06001BEE RID: 7150 RVA: 0x00215FF8 File Offset: 0x002141F8
        private void Dispose(bool flush)
        {
            try
            {
                bool flag = !this.bool_0;
                if (flag)
                {
                    this.bool_0 = true;
                    if (this.Timer_0 != null)
                    {
                        this.Timer_0.Enabled = false;
                        this.Timer_0.Close();
                        this.Timer_0.Dispose();
                        this.Timer_0 = null;
                        Form1.WriteLine(1, $"Timer disposed for NetState ID: {this.WorldId}");
                    }
                    this.Server.Disconnect(this.ConnId, true);
                    this.delWorldIdd(this.WorldId);
                }
            }
            catch (Exception ex)
            {
                Form1.WriteLine(1, string.Concat(new object[]
                {
            " Dispose()error",
            this.WorldId,
            "|",
            this.ToStringValue,
            " ",
            ex.Message
                }));
            }
        }




        // Token: 0x06001BEF RID: 7151 RVA: 0x00216094 File Offset: 0x00214294
        public void SendPak(SendingClass pak, int id, int wordid)
		{
			try
			{
				Converter.ToString(pak.ToArray3());
				BitConverter.GetBytes(id);
				BitConverter.GetBytes(wordid);
				byte[] array = pak.ToArray2(id, wordid);
				this.SendMultiplePackageEncryption(array, array.Length, 1);
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06001BF0 RID: 7152 RVA: 0x002160EC File Offset: 0x002142EC
		public void SendPak2(SendingClass pak, int id, int wordid)
		{
			try
			{
				byte[] array = pak.ToArray2(id, wordid);
				this.method_1(array, array.Length, 1);
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06001BF1 RID: 7153 RVA: 0x00216128 File Offset: 0x00214328
		private int SendDuopak3(byte[] IntoPackage, int IntoPackageLong, out byte[] packetBuffer)
		{
			packetBuffer = new byte[IntoPackageLong + IntoPackageLong / 32 + 1];
			int num = 0;
			int num2 = 0;
			int i = 6;
			int num3 = 5;
			int num4 = 0;
			int num5 = 0;
			int num6 = 0;
			int num7;
			try
			{
				while (i <= IntoPackageLong)
				{
					while (num3 > 1 && i - num3 < 255)
					{
						while (num4 < 255 && num3 + num4 < IntoPackageLong && i + num4 < IntoPackageLong)
						{
							bool flag = IntoPackage[i + num4] == IntoPackage[num3 + num4];
							if (flag)
							{
								num5++;
								num4++;
							}
							else
							{
								bool flag2 = num5 < 3;
								if (flag2)
								{
									num5 = 0;
									break;
								}
								bool flag3 = IntoPackage[i] == IntoPackage[num3 - 1] && i - num3 < 254;
								if (flag3)
								{
									num6 = 1;
									break;
								}
								this.OneByte(i, num3, num4, num5, IntoPackage, ref num2, ref num, ref packetBuffer);
								Converter.ToString(packetBuffer);
								i = num2;
								num3 = num2;
								num6 = 0;
								num5 = 0;
								break;
							}
						}
						bool flag4 = num5 >= 3 && (IntoPackage[i] != IntoPackage[num3 - 1] || num6 == 0);
						if (flag4)
						{
							this.OneByte(i, num3, num4, num5, IntoPackage, ref num2, ref num, ref packetBuffer);
							i = num2;
							num3 = num2;
							num6 = 0;
						}
						num4 = 0;
						num5 = 0;
						num3--;
					}
					num3 = i;
					i++;
				}
				bool flag5 = num2 >= IntoPackageLong;
				if (flag5)
				{
					num7 = num;
				}
				else
				{
					int num8 = IntoPackageLong - num2;
					bool flag6 = num8 <= 32;
					if (flag6)
					{
						bool flag7 = num8 <= 0;
						if (flag7)
						{
							num7 = num;
						}
						else
						{
							packetBuffer[num++] = (byte)(IntoPackageLong - num2 - 1);
							Buffer.BlockCopy(IntoPackage, num2, packetBuffer, num, IntoPackageLong - num2);
							num += IntoPackageLong - num2;
							num7 = num;
						}
					}
					else
					{
						int num9 = 0;
						byte[] array = new byte[num8];
						Buffer.BlockCopy(IntoPackage, num2, array, 0, array.Length);
						byte[] array2 = this.SendDuopak(array, array.Length, out num9);
						bool flag8 = num == 0;
						if (flag8)
						{
							packetBuffer = new byte[array2.Length];
						}
						Buffer.BlockCopy(array2, 0, packetBuffer, num, num9);
						num += num9;
						num7 = num;
					}
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine(ex);
				num7 = num;
			}
			return num7;
		}

		// Token: 0x06001BF2 RID: 7154 RVA: 0x00216384 File Offset: 0x00214584
		private void OneByte(int j, int i, int n, int x, byte[] IntoPackage, ref int IntoPackageProcessingIsLong, ref int OutPackageLong, ref byte[] packetBuffer)
		{
			int num = j - IntoPackageProcessingIsLong;
			bool flag = num > 32;
			if (flag)
			{
				int num2 = 0;
				byte[] array = new byte[num];
				Buffer.BlockCopy(IntoPackage, IntoPackageProcessingIsLong, array, 0, array.Length);
				Buffer.BlockCopy(this.SendDuopak(array, array.Length, out num2), 0, packetBuffer, OutPackageLong, num2);
				OutPackageLong += num2;
				IntoPackageProcessingIsLong += num;
			}
			else
			{
				bool flag2 = num > 0;
				if (flag2)
				{
					byte[] array2 = packetBuffer;
					int num3 = OutPackageLong;
					OutPackageLong = num3 + 1;
					array2[num3] = (byte)(num - 1);
					Buffer.BlockCopy(IntoPackage, IntoPackageProcessingIsLong, packetBuffer, OutPackageLong, j - IntoPackageProcessingIsLong);
					OutPackageLong += j - IntoPackageProcessingIsLong;
					IntoPackageProcessingIsLong += j - IntoPackageProcessingIsLong;
				}
			}
			int num4 = x - 2;
			bool flag3 = num4 < 7;
			if (flag3)
			{
				byte[] array3 = packetBuffer;
				int num5 = OutPackageLong;
				OutPackageLong = num5 + 1;
				array3[num5] = (byte)(num4 << 5);
				int num6 = j - i - 1;
				byte[] array4 = packetBuffer;
				num5 = OutPackageLong;
				OutPackageLong = num5 + 1;
				array4[num5] = (byte)num6;
			}
			else
			{
				byte[] array5 = packetBuffer;
				int num7 = OutPackageLong;
				OutPackageLong = num7 + 1;
				array5[num7] = 224;
				int num8 = x - 2 - 7;
				byte[] array6 = packetBuffer;
				num7 = OutPackageLong;
				OutPackageLong = num7 + 1;
				array6[num7] = (byte)num8;
				int num9 = j - i - 1;
				byte[] array7 = packetBuffer;
				num7 = OutPackageLong;
				OutPackageLong = num7 + 1;
				array7[num7] = (byte)num9;
			}
			IntoPackageProcessingIsLong += x;
		}

		// Token: 0x06001BF3 RID: 7155 RVA: 0x002164F8 File Offset: 0x002146F8
		private byte[] SendDuopak(byte[] toSendBuff, int length, out int outlength)
		{
			byte[] array2;
			try
			{
				int num = 10;
				int num2 = length / 10;
				while (length - num2 * num > 0 && length - num2 * num < 2)
				{
					num++;
					num2 = length / num;
				}
				bool flag = length % num > 0;
				if (flag)
				{
					num2++;
				}
				byte[] array = new byte[length + num2];
				int num3 = 0;
				int num4 = 0;
				int num5 = num;
				do
				{
					bool flag2 = num3 + num5 < length;
					if (flag2)
					{
						array[num4] = (byte)(num5 - 1);
						Buffer.BlockCopy(toSendBuff, num3, array, num4 + 1, num5);
						num3 += num5;
						num4 += num5 + 1;
						num5 = num;
					}
					else
					{
						num5 = length - num3;
						array[num4] = (byte)(num5 - 1);
						Buffer.BlockCopy(toSendBuff, num3, array, num4 + 1, num5);
						num3 += num5;
						num4 += num5 + 1;
					}
				}
				while (num3 < length);
				outlength = num4;
				array2 = array;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, string.Concat(new object[] { "Send()SendDuopak", this.WorldId, "|", ex.Message }));
				outlength = length;
				array2 = toSendBuff;
			}
			return array2;
		}

		// Token: 0x040014AD RID: 5293
		public byte[] g_cur_key = new byte[]
		{
			4, 55, 194, 8, 236, 235, 63, 151, 52, 131,
			91, 17, 67, 248, 106, 144, 193, 231, 211, 232,
			92, 237, 241, byte.MaxValue, 89, 139, 13, 129, 51, 65,
			89, 137
		};

		// Token: 0x040014AE RID: 5294
		public int Key2 = 2138432278;

		// Token: 0x040014AF RID: 5295
		public DateTime Ljtime = DateTime.Now;

		// Token: 0x040014B0 RID: 5296
		private IntPtr _ConnId = IntPtr.Zero;

		// Token: 0x040014B1 RID: 5297
		private string _BindAccount = string.Empty;

		// Token: 0x040014B2 RID: 5298
		private string _port = string.Empty;

		// Token: 0x040014B3 RID: 5299
		public bool Online;

		// Token: 0x040014B4 RID: 5300
		public bool Login;

		// Token: 0x040014B5 RID: 5301
		public bool Encryption;

		// Token: 0x040014B6 RID: 5302
		public bool bool_0;

		// Token: 0x040014B7 RID: 5303
		private TcpServer Server;

		// Token: 0x040014B8 RID: 5304
		private int _WorldId;

		// Token: 0x040014B9 RID: 5305
		private bool _OffAttack;

		// Token: 0x040014BA RID: 5306
		private bool _TreoMay;

		// Token: 0x040014BB RID: 5307
		private Players _Player;

		// Token: 0x040014BC RID: 5308
		public ByteQueue m_Buffer;

		// Token: 0x040014BD RID: 5309
		private bool m_Running;

		// Token: 0x040014BE RID: 5310
		private string m_ToString;

        public string ToStringValue
        {
            get { return m_ToString; }
        }
        // Token: 0x040014BF RID: 5311
        public bool VersionVerification;

		// Token: 0x040014C0 RID: 5312
		private Timer timer_0;

		// Token: 0x040014C1 RID: 5313
		public int dwStop;

		// Token: 0x040014C2 RID: 5314
		public bool bool_1;
	}
}
