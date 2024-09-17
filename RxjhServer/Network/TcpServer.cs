using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading;

namespace RxjhServer.Network
{
	// Token: 0x02000148 RID: 328
	public class TcpServer
	{
		// Token: 0x1700080D RID: 2061
		// (get) Token: 0x06001C41 RID: 7233 RVA: 0x0021824C File Offset: 0x0021644C
		// (set) Token: 0x06001C42 RID: 7234 RVA: 0x0000919E File Offset: 0x0000739E
		protected IntPtr pServer
		{
			get
			{
				return this._pServer;
			}
			set
			{
				this._pServer = value;
			}
		}

		// Token: 0x1700080E RID: 2062
		// (get) Token: 0x06001C43 RID: 7235 RVA: 0x000091A8 File Offset: 0x000073A8
		// (set) Token: 0x06001C44 RID: 7236 RVA: 0x000091B0 File Offset: 0x000073B0
		public string IpAddress { get; set; }

		// Token: 0x1700080F RID: 2063
		// (get) Token: 0x06001C45 RID: 7237 RVA: 0x000091B9 File Offset: 0x000073B9
		// (set) Token: 0x06001C46 RID: 7238 RVA: 0x000091C1 File Offset: 0x000073C1
		public ushort Port { get; set; }

		// Token: 0x17000810 RID: 2064
		// (get) Token: 0x06001C47 RID: 7239 RVA: 0x00218264 File Offset: 0x00216464
		public bool IsStarted
		{
			get
			{
				return !(this.pServer == IntPtr.Zero) && Sdk.HP_Server_HasStarted(this.pServer);
			}
		}

		// Token: 0x17000811 RID: 2065
		// (get) Token: 0x06001C48 RID: 7240 RVA: 0x00218298 File Offset: 0x00216498
		public ServiceState State
		{
			get
			{
				return Sdk.HP_Server_GetState(this.pServer);
			}
		}

		// Token: 0x17000812 RID: 2066
		// (get) Token: 0x06001C49 RID: 7241 RVA: 0x002182B8 File Offset: 0x002164B8
		public uint ConnectionCount
		{
			get
			{
				return Sdk.HP_Server_GetConnectionCount(this.pServer);
			}
		}

		// Token: 0x17000813 RID: 2067
		// (get) Token: 0x06001C4A RID: 7242 RVA: 0x002182D8 File Offset: 0x002164D8
		// (set) Token: 0x06001C4B RID: 7243 RVA: 0x000091CA File Offset: 0x000073CA
		public uint WorkerThreadCount
		{
			get
			{
				return Sdk.HP_Server_GetWorkerThreadCount(this.pServer);
			}
			set
			{
				Sdk.HP_Server_SetWorkerThreadCount(this.pServer, value);
			}
		}

		// Token: 0x17000814 RID: 2068
		// (get) Token: 0x06001C4C RID: 7244 RVA: 0x002182F8 File Offset: 0x002164F8
		// (set) Token: 0x06001C4D RID: 7245 RVA: 0x000091DA File Offset: 0x000073DA
		public uint AcceptSocketCount
		{
			get
			{
				return Sdk.HP_TcpServer_GetAcceptSocketCount(this.pServer);
			}
			set
			{
				Sdk.HP_TcpServer_SetAcceptSocketCount(this.pServer, value);
			}
		}

		// Token: 0x17000815 RID: 2069
		// (get) Token: 0x06001C4E RID: 7246 RVA: 0x00218318 File Offset: 0x00216518
		// (set) Token: 0x06001C4F RID: 7247 RVA: 0x000091EA File Offset: 0x000073EA
		public uint SocketBufferSize
		{
			get
			{
				return Sdk.HP_TcpServer_GetSocketBufferSize(this.pServer);
			}
			set
			{
				Sdk.HP_TcpServer_SetSocketBufferSize(this.pServer, value);
			}
		}

		// Token: 0x17000816 RID: 2070
		// (get) Token: 0x06001C50 RID: 7248 RVA: 0x00218338 File Offset: 0x00216538
		// (set) Token: 0x06001C51 RID: 7249 RVA: 0x000091FA File Offset: 0x000073FA
		public uint SocketListenQueue
		{
			get
			{
				return Sdk.HP_TcpServer_GetSocketListenQueue(this.pServer);
			}
			set
			{
				Sdk.HP_TcpServer_SetSocketListenQueue(this.pServer, value);
			}
		}

		// Token: 0x17000817 RID: 2071
		// (get) Token: 0x06001C52 RID: 7250 RVA: 0x00218358 File Offset: 0x00216558
		// (set) Token: 0x06001C53 RID: 7251 RVA: 0x0000920A File Offset: 0x0000740A
		public uint FreeSocketObjLockTime
		{
			get
			{
				return Sdk.HP_Server_GetFreeSocketObjLockTime(this.pServer);
			}
			set
			{
				Sdk.HP_Server_SetFreeSocketObjLockTime(this.pServer, value);
			}
		}

		// Token: 0x17000818 RID: 2072
		// (get) Token: 0x06001C54 RID: 7252 RVA: 0x00218378 File Offset: 0x00216578
		// (set) Token: 0x06001C55 RID: 7253 RVA: 0x0000921A File Offset: 0x0000741A
		public uint FreeSocketObjPool
		{
			get
			{
				return Sdk.HP_Server_GetFreeSocketObjPool(this.pServer);
			}
			set
			{
				Sdk.HP_Server_SetFreeSocketObjPool(this.pServer, value);
			}
		}

		// Token: 0x17000819 RID: 2073
		// (get) Token: 0x06001C56 RID: 7254 RVA: 0x00218398 File Offset: 0x00216598
		// (set) Token: 0x06001C57 RID: 7255 RVA: 0x0000922A File Offset: 0x0000742A
		public uint FreeSocketObjHold
		{
			get
			{
				return Sdk.HP_Server_GetFreeSocketObjHold(this.pServer);
			}
			set
			{
				Sdk.HP_Server_SetFreeSocketObjHold(this.pServer, value);
			}
		}

		// Token: 0x1700081A RID: 2074
		// (get) Token: 0x06001C58 RID: 7256 RVA: 0x002183B8 File Offset: 0x002165B8
		// (set) Token: 0x06001C59 RID: 7257 RVA: 0x0000923A File Offset: 0x0000743A
		public uint FreeBufferObjPool
		{
			get
			{
				return Sdk.HP_Server_GetFreeBufferObjPool(this.pServer);
			}
			set
			{
				Sdk.HP_Server_SetFreeBufferObjPool(this.pServer, value);
			}
		}

		// Token: 0x1700081B RID: 2075
		// (get) Token: 0x06001C5A RID: 7258 RVA: 0x002183D8 File Offset: 0x002165D8
		// (set) Token: 0x06001C5B RID: 7259 RVA: 0x0000924A File Offset: 0x0000744A
		public uint FreeBufferObjHold
		{
			get
			{
				return Sdk.HP_Server_GetFreeBufferObjHold(this.pServer);
			}
			set
			{
				Sdk.HP_Server_SetFreeBufferObjHold(this.pServer, value);
			}
		}

		// Token: 0x1700081C RID: 2076
		// (get) Token: 0x06001C5C RID: 7260 RVA: 0x002183F8 File Offset: 0x002165F8
		// (set) Token: 0x06001C5D RID: 7261 RVA: 0x0000925A File Offset: 0x0000745A
		public uint KeepAliveTime
		{
			get
			{
				return Sdk.HP_TcpServer_GetKeepAliveTime(this.pServer);
			}
			set
			{
				Sdk.HP_TcpServer_SetKeepAliveTime(this.pServer, value);
			}
		}

		// Token: 0x1700081D RID: 2077
		// (get) Token: 0x06001C5E RID: 7262 RVA: 0x00218418 File Offset: 0x00216618
		// (set) Token: 0x06001C5F RID: 7263 RVA: 0x0000926A File Offset: 0x0000746A
		public uint KeepAliveInterval
		{
			get
			{
				return Sdk.HP_TcpServer_GetKeepAliveInterval(this.pServer);
			}
			set
			{
				Sdk.HP_TcpServer_SetKeepAliveInterval(this.pServer, value);
			}
		}

		// Token: 0x1700081E RID: 2078
		// (get) Token: 0x06001C60 RID: 7264 RVA: 0x00218438 File Offset: 0x00216638
		// (set) Token: 0x06001C61 RID: 7265 RVA: 0x0000927A File Offset: 0x0000747A
		public bool MarkSilence
		{
			get
			{
				return Sdk.HP_Server_IsMarkSilence(this.pServer);
			}
			set
			{
				Sdk.HP_Server_SetMarkSilence(this.pServer, value);
			}
		}

		// Token: 0x1700081F RID: 2079
		// (get) Token: 0x06001C62 RID: 7266 RVA: 0x00218458 File Offset: 0x00216658
		// (set) Token: 0x06001C63 RID: 7267 RVA: 0x0000928A File Offset: 0x0000748A
		public SendPolicy SendPolicy
		{
			get
			{
				return Sdk.HP_Server_GetSendPolicy(this.pServer);
			}
			set
			{
				Sdk.HP_Server_SetSendPolicy(this.pServer, value);
			}
		}

		// Token: 0x17000820 RID: 2080
		// (get) Token: 0x06001C64 RID: 7268 RVA: 0x00218478 File Offset: 0x00216678
		public SocketError ErrorCode
		{
			get
			{
				return Sdk.HP_Server_GetLastError(this.pServer);
			}
		}

		// Token: 0x17000821 RID: 2081
		// (get) Token: 0x06001C65 RID: 7269 RVA: 0x00218498 File Offset: 0x00216698
		public string ErrorMessage
		{
			get
			{
				return Marshal.PtrToStringUni(Sdk.HP_Server_GetLastErrorDesc(this.pServer));
			}
		}

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x06001C66 RID: 7270 RVA: 0x002184BC File Offset: 0x002166BC
		// (remove) Token: 0x06001C67 RID: 7271 RVA: 0x002184FC File Offset: 0x002166FC
		public event TcpServerEvent.OnAcceptEventHandler Event_0
		{
			[CompilerGenerated]
			add
			{
				TcpServerEvent.OnAcceptEventHandler onAcceptEventHandler = this.onAcceptEventHandler_0;
				TcpServerEvent.OnAcceptEventHandler onAcceptEventHandler2;
				do
				{
					onAcceptEventHandler2 = onAcceptEventHandler;
					TcpServerEvent.OnAcceptEventHandler onAcceptEventHandler3 = (TcpServerEvent.OnAcceptEventHandler)Delegate.Combine(onAcceptEventHandler2, value);
					onAcceptEventHandler = Interlocked.CompareExchange<TcpServerEvent.OnAcceptEventHandler>(ref this.onAcceptEventHandler_0, onAcceptEventHandler3, onAcceptEventHandler2);
				}
				while (onAcceptEventHandler != onAcceptEventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				TcpServerEvent.OnAcceptEventHandler onAcceptEventHandler = this.onAcceptEventHandler_0;
				TcpServerEvent.OnAcceptEventHandler onAcceptEventHandler2;
				do
				{
					onAcceptEventHandler2 = onAcceptEventHandler;
					TcpServerEvent.OnAcceptEventHandler onAcceptEventHandler3 = (TcpServerEvent.OnAcceptEventHandler)Delegate.Remove(onAcceptEventHandler2, value);
					onAcceptEventHandler = Interlocked.CompareExchange<TcpServerEvent.OnAcceptEventHandler>(ref this.onAcceptEventHandler_0, onAcceptEventHandler3, onAcceptEventHandler2);
				}
				while (onAcceptEventHandler != onAcceptEventHandler2);
			}
		}

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x06001C68 RID: 7272 RVA: 0x0021853C File Offset: 0x0021673C
		// (remove) Token: 0x06001C69 RID: 7273 RVA: 0x0021857C File Offset: 0x0021677C
		public event TcpServerEvent.OnSendEventHandler Event_1
		{
			[CompilerGenerated]
			add
			{
				TcpServerEvent.OnSendEventHandler onSendEventHandler = this.onSendEventHandler_0;
				TcpServerEvent.OnSendEventHandler onSendEventHandler2;
				do
				{
					onSendEventHandler2 = onSendEventHandler;
					TcpServerEvent.OnSendEventHandler onSendEventHandler3 = (TcpServerEvent.OnSendEventHandler)Delegate.Combine(onSendEventHandler2, value);
					onSendEventHandler = Interlocked.CompareExchange<TcpServerEvent.OnSendEventHandler>(ref this.onSendEventHandler_0, onSendEventHandler3, onSendEventHandler2);
				}
				while (onSendEventHandler != onSendEventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				TcpServerEvent.OnSendEventHandler onSendEventHandler = this.onSendEventHandler_0;
				TcpServerEvent.OnSendEventHandler onSendEventHandler2;
				do
				{
					onSendEventHandler2 = onSendEventHandler;
					TcpServerEvent.OnSendEventHandler onSendEventHandler3 = (TcpServerEvent.OnSendEventHandler)Delegate.Remove(onSendEventHandler2, value);
					onSendEventHandler = Interlocked.CompareExchange<TcpServerEvent.OnSendEventHandler>(ref this.onSendEventHandler_0, onSendEventHandler3, onSendEventHandler2);
				}
				while (onSendEventHandler != onSendEventHandler2);
			}
		}

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x06001C6A RID: 7274 RVA: 0x002185BC File Offset: 0x002167BC
		// (remove) Token: 0x06001C6B RID: 7275 RVA: 0x002185FC File Offset: 0x002167FC
		public event TcpServerEvent.OnPrepareListenEventHandler Event_2
		{
			[CompilerGenerated]
			add
			{
				TcpServerEvent.OnPrepareListenEventHandler onPrepareListenEventHandler = this.onPrepareListenEventHandler_0;
				TcpServerEvent.OnPrepareListenEventHandler onPrepareListenEventHandler2;
				do
				{
					onPrepareListenEventHandler2 = onPrepareListenEventHandler;
					TcpServerEvent.OnPrepareListenEventHandler onPrepareListenEventHandler3 = (TcpServerEvent.OnPrepareListenEventHandler)Delegate.Combine(onPrepareListenEventHandler2, value);
					onPrepareListenEventHandler = Interlocked.CompareExchange<TcpServerEvent.OnPrepareListenEventHandler>(ref this.onPrepareListenEventHandler_0, onPrepareListenEventHandler3, onPrepareListenEventHandler2);
				}
				while (onPrepareListenEventHandler != onPrepareListenEventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				TcpServerEvent.OnPrepareListenEventHandler onPrepareListenEventHandler = this.onPrepareListenEventHandler_0;
				TcpServerEvent.OnPrepareListenEventHandler onPrepareListenEventHandler2;
				do
				{
					onPrepareListenEventHandler2 = onPrepareListenEventHandler;
					TcpServerEvent.OnPrepareListenEventHandler onPrepareListenEventHandler3 = (TcpServerEvent.OnPrepareListenEventHandler)Delegate.Remove(onPrepareListenEventHandler2, value);
					onPrepareListenEventHandler = Interlocked.CompareExchange<TcpServerEvent.OnPrepareListenEventHandler>(ref this.onPrepareListenEventHandler_0, onPrepareListenEventHandler3, onPrepareListenEventHandler2);
				}
				while (onPrepareListenEventHandler != onPrepareListenEventHandler2);
			}
		}

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x06001C6C RID: 7276 RVA: 0x0021863C File Offset: 0x0021683C
		// (remove) Token: 0x06001C6D RID: 7277 RVA: 0x0021867C File Offset: 0x0021687C
		public event TcpServerEvent.OnReceiveEventHandler Event_3
		{
			[CompilerGenerated]
			add
			{
				TcpServerEvent.OnReceiveEventHandler onReceiveEventHandler = this.onReceiveEventHandler_0;
				TcpServerEvent.OnReceiveEventHandler onReceiveEventHandler2;
				do
				{
					onReceiveEventHandler2 = onReceiveEventHandler;
					TcpServerEvent.OnReceiveEventHandler onReceiveEventHandler3 = (TcpServerEvent.OnReceiveEventHandler)Delegate.Combine(onReceiveEventHandler2, value);
					onReceiveEventHandler = Interlocked.CompareExchange<TcpServerEvent.OnReceiveEventHandler>(ref this.onReceiveEventHandler_0, onReceiveEventHandler3, onReceiveEventHandler2);
				}
				while (onReceiveEventHandler != onReceiveEventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				TcpServerEvent.OnReceiveEventHandler onReceiveEventHandler = this.onReceiveEventHandler_0;
				TcpServerEvent.OnReceiveEventHandler onReceiveEventHandler2;
				do
				{
					onReceiveEventHandler2 = onReceiveEventHandler;
					TcpServerEvent.OnReceiveEventHandler onReceiveEventHandler3 = (TcpServerEvent.OnReceiveEventHandler)Delegate.Remove(onReceiveEventHandler2, value);
					onReceiveEventHandler = Interlocked.CompareExchange<TcpServerEvent.OnReceiveEventHandler>(ref this.onReceiveEventHandler_0, onReceiveEventHandler3, onReceiveEventHandler2);
				}
				while (onReceiveEventHandler != onReceiveEventHandler2);
			}
		}

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x06001C6E RID: 7278 RVA: 0x002186BC File Offset: 0x002168BC
		// (remove) Token: 0x06001C6F RID: 7279 RVA: 0x002186FC File Offset: 0x002168FC
		public event TcpServerEvent.OnCloseEventHandler Event_4
		{
			[CompilerGenerated]
			add
			{
				TcpServerEvent.OnCloseEventHandler onCloseEventHandler = this.onCloseEventHandler_0;
				TcpServerEvent.OnCloseEventHandler onCloseEventHandler2;
				do
				{
					onCloseEventHandler2 = onCloseEventHandler;
					TcpServerEvent.OnCloseEventHandler onCloseEventHandler3 = (TcpServerEvent.OnCloseEventHandler)Delegate.Combine(onCloseEventHandler2, value);
					onCloseEventHandler = Interlocked.CompareExchange<TcpServerEvent.OnCloseEventHandler>(ref this.onCloseEventHandler_0, onCloseEventHandler3, onCloseEventHandler2);
				}
				while (onCloseEventHandler != onCloseEventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				TcpServerEvent.OnCloseEventHandler onCloseEventHandler = this.onCloseEventHandler_0;
				TcpServerEvent.OnCloseEventHandler onCloseEventHandler2;
				do
				{
					onCloseEventHandler2 = onCloseEventHandler;
					TcpServerEvent.OnCloseEventHandler onCloseEventHandler3 = (TcpServerEvent.OnCloseEventHandler)Delegate.Remove(onCloseEventHandler2, value);
					onCloseEventHandler = Interlocked.CompareExchange<TcpServerEvent.OnCloseEventHandler>(ref this.onCloseEventHandler_0, onCloseEventHandler3, onCloseEventHandler2);
				}
				while (onCloseEventHandler != onCloseEventHandler2);
			}
		}

		// Token: 0x14000007 RID: 7
		// (add) Token: 0x06001C70 RID: 7280 RVA: 0x0021873C File Offset: 0x0021693C
		// (remove) Token: 0x06001C71 RID: 7281 RVA: 0x0021877C File Offset: 0x0021697C
		public event TcpServerEvent.OnShutdownEventHandler Event_5
		{
			[CompilerGenerated]
			add
			{
				TcpServerEvent.OnShutdownEventHandler onShutdownEventHandler = this.onShutdownEventHandler_0;
				TcpServerEvent.OnShutdownEventHandler onShutdownEventHandler2;
				do
				{
					onShutdownEventHandler2 = onShutdownEventHandler;
					TcpServerEvent.OnShutdownEventHandler onShutdownEventHandler3 = (TcpServerEvent.OnShutdownEventHandler)Delegate.Combine(onShutdownEventHandler2, value);
					onShutdownEventHandler = Interlocked.CompareExchange<TcpServerEvent.OnShutdownEventHandler>(ref this.onShutdownEventHandler_0, onShutdownEventHandler3, onShutdownEventHandler2);
				}
				while (onShutdownEventHandler != onShutdownEventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				TcpServerEvent.OnShutdownEventHandler onShutdownEventHandler = this.onShutdownEventHandler_0;
				TcpServerEvent.OnShutdownEventHandler onShutdownEventHandler2;
				do
				{
					onShutdownEventHandler2 = onShutdownEventHandler;
					TcpServerEvent.OnShutdownEventHandler onShutdownEventHandler3 = (TcpServerEvent.OnShutdownEventHandler)Delegate.Remove(onShutdownEventHandler2, value);
					onShutdownEventHandler = Interlocked.CompareExchange<TcpServerEvent.OnShutdownEventHandler>(ref this.onShutdownEventHandler_0, onShutdownEventHandler3, onShutdownEventHandler2);
				}
				while (onShutdownEventHandler != onShutdownEventHandler2);
			}
		}

		// Token: 0x06001C72 RID: 7282 RVA: 0x0000929A File Offset: 0x0000749A
		public TcpServer()
		{
			this.CreateListener();
		}

		// Token: 0x06001C73 RID: 7283 RVA: 0x002187BC File Offset: 0x002169BC
		~TcpServer()
		{
			this.Destroy();
		}

		// Token: 0x06001C74 RID: 7284 RVA: 0x002187EC File Offset: 0x002169EC
		protected virtual bool CreateListener()
		{
			bool flag = !this.IsCreate && !(this.pListener != IntPtr.Zero) && !(this.pServer != IntPtr.Zero);
			bool flag3;
			if (flag)
			{
				this.pListener = Sdk.Create_HP_TcpServerListener();
				bool flag2 = this.pListener == IntPtr.Zero;
				if (flag2)
				{
					flag3 = false;
				}
				else
				{
					this.pServer = Sdk.Create_HP_TcpServer(this.pListener);
					bool flag4 = this.pServer == IntPtr.Zero;
					if (flag4)
					{
						flag3 = false;
					}
					else
					{
						this.IsCreate = true;
						flag3 = true;
					}
				}
			}
			else
			{
				flag3 = false;
			}
			return flag3;
		}

		// Token: 0x06001C75 RID: 7285 RVA: 0x0021889C File Offset: 0x00216A9C
		public virtual void Destroy()
		{
			this.Destroying();
			bool flag = this.pServer != IntPtr.Zero;
			if (flag)
			{
				Sdk.Destroy_HP_TcpServer(this.pServer);
				this.pServer = IntPtr.Zero;
			}
			bool flag2 = this.pListener != IntPtr.Zero;
			if (flag2)
			{
				Sdk.Destroy_HP_TcpServerListener(this.pListener);
				this.pListener = IntPtr.Zero;
			}
			this.IsCreate = false;
		}

		// Token: 0x06001C76 RID: 7286 RVA: 0x00218914 File Offset: 0x00216B14
		public bool Start(int int_0)
		{
			bool flag = this.IsCreate && !this.IsStarted;
			bool flag2;
			if (flag)
			{
				ushort num = (ushort)int_0;
				this.SetCallback();
				World.ServerIDStart++;
				flag2 = Sdk.HP_Server_Start(this.pServer, this.IpAddress, this.Port, num);
			}
			else
			{
				flag2 = false;
			}
			return flag2;
		}

		// Token: 0x06001C77 RID: 7287 RVA: 0x00218978 File Offset: 0x00216B78
		public bool Destroying()
		{
			return this.IsStarted && Sdk.HP_Server_Destroying(this.pServer);
		}

		// Token: 0x06001C78 RID: 7288 RVA: 0x002189A0 File Offset: 0x00216BA0
		public bool Stop()
		{
			return this.IsStarted && Sdk.HP_Server_Stop(this.pServer);
		}

		// Token: 0x06001C79 RID: 7289 RVA: 0x002189C8 File Offset: 0x00216BC8
		public bool Send(IntPtr intptr_0, byte[] byte_0, int int_0)
		{
			return Sdk.HP_Server_Send(this.pServer, intptr_0, byte_0, int_0);
		}

		// Token: 0x06001C7A RID: 7290 RVA: 0x002189E8 File Offset: 0x00216BE8
		public bool Send(IntPtr intptr_0, IntPtr intptr_1, int int_0)
		{
			return Sdk.HP_Server_Send(this.pServer, intptr_0, intptr_1, int_0);
		}

		// Token: 0x06001C7B RID: 7291 RVA: 0x00218A08 File Offset: 0x00216C08
		public bool Send(IntPtr intptr_0, byte[] byte_0, int int_0, int int_1)
		{
			return Sdk.HP_Server_SendPart(this.pServer, intptr_0, byte_0, int_1, int_0);
		}

		// Token: 0x06001C7C RID: 7292 RVA: 0x00218A2C File Offset: 0x00216C2C
		public bool Send(IntPtr intptr_0, IntPtr intptr_1, int int_0, int int_1)
		{
			return Sdk.HP_Server_SendPart(this.pServer, intptr_0, intptr_1, int_1, int_0);
		}

		// Token: 0x06001C7D RID: 7293 RVA: 0x00218A50 File Offset: 0x00216C50
		public bool Send<T>(IntPtr intptr_0, T gparam_0)
		{
			byte[] array = this.StructureToByte<T>(gparam_0);
			return this.Send(intptr_0, array, array.Length);
		}

		// Token: 0x06001C7E RID: 7294 RVA: 0x00218A78 File Offset: 0x00216C78
		public bool SendBySerializable(IntPtr intptr_0, object object_0)
		{
			byte[] array = this.ObjectToBytes(object_0);
			return this.Send(intptr_0, array, array.Length);
		}

		// Token: 0x06001C7F RID: 7295 RVA: 0x00218AA0 File Offset: 0x00216CA0
		public bool SendPackets(IntPtr intptr_0, WSABUF[] wsabuf_0, int int_0)
		{
			return Sdk.HP_Server_SendPackets(this.pServer, intptr_0, wsabuf_0, int_0);
		}

		// Token: 0x06001C80 RID: 7296 RVA: 0x00218AC0 File Offset: 0x00216CC0
		public bool SendPackets<T>(IntPtr intptr_0, T[] gparam_0)
		{
			WSABUF[] array = new WSABUF[gparam_0.Length];
			IntPtr[] array2 = new IntPtr[array.Length];
			bool flag;
			try
			{
				for (int i = 0; i < gparam_0.Length; i++)
				{
					array[i].Length = Marshal.SizeOf(typeof(T));
					array2[i] = Marshal.AllocHGlobal(array[i].Length);
					Marshal.StructureToPtr(gparam_0[i], array2[i], true);
					array[i].Buffer = array2[i];
				}
				flag = this.SendPackets(intptr_0, array, array.Length);
			}
			catch (Exception ex)
			{
				throw ex;
			}
			finally
			{
				for (int j = 0; j < array2.Length; j++)
				{
					bool flag2 = array2[j] != IntPtr.Zero;
					if (flag2)
					{
						Marshal.FreeHGlobal(array2[j]);
					}
				}
			}
			return flag;
		}

		// Token: 0x06001C81 RID: 7297 RVA: 0x00218BC4 File Offset: 0x00216DC4
		public bool SendSmallFile(IntPtr intptr_0, string string_1, ref WSABUF wsabuf_0, ref WSABUF wsabuf_1)
		{
			return Sdk.HP_TcpServer_SendSmallFile(this.pServer, intptr_0, string_1, ref wsabuf_0, ref wsabuf_1);
		}

		// Token: 0x06001C82 RID: 7298 RVA: 0x00218BE8 File Offset: 0x00216DE8
		public bool SendSmallFile(IntPtr intptr_0, string string_1, byte[] byte_0, byte[] byte_1)
		{
			IntPtr zero = IntPtr.Zero;
			IntPtr zero2 = IntPtr.Zero;
			WSABUF wsabuf = new WSABUF
			{
				Length = 0,
				Buffer = zero
			};
			WSABUF wsabuf2 = new WSABUF
			{
				Length = 0,
				Buffer = zero2
			};
			bool flag = byte_0 != null;
			if (flag)
			{
				wsabuf.Length = byte_0.Length;
				wsabuf.Buffer = Marshal.UnsafeAddrOfPinnedArrayElement(byte_0, 0);
			}
			bool flag2 = byte_1 != null;
			if (flag2)
			{
				wsabuf.Length = byte_1.Length;
				wsabuf.Buffer = Marshal.UnsafeAddrOfPinnedArrayElement(byte_1, 0);
			}
			return this.SendSmallFile(intptr_0, string_1, ref wsabuf, ref wsabuf2);
		}

		// Token: 0x06001C83 RID: 7299 RVA: 0x00218C98 File Offset: 0x00216E98
		public bool SendSmallFile<T1, T2>(IntPtr intptr_0, string string_1, T1 gparam_0, T2 gparam_1)
		{
			byte[] array = null;
			bool flag = gparam_0 != null;
			if (flag)
			{
				array = this.StructureToByte<T1>(gparam_0);
			}
			byte[] array2 = null;
			bool flag2 = gparam_1 != null;
			if (flag2)
			{
				array2 = this.StructureToByte<T2>(gparam_1);
			}
			return this.SendSmallFile(intptr_0, string_1, array, array2);
		}

		// Token: 0x06001C84 RID: 7300 RVA: 0x00218CEC File Offset: 0x00216EEC
		public bool Disconnect(IntPtr intptr_0, bool bool_0 = true)
		{
			return Sdk.HP_Server_Disconnect(this.pServer, intptr_0, bool_0);
		}

		// Token: 0x06001C85 RID: 7301 RVA: 0x00218D0C File Offset: 0x00216F0C
		public bool DisconnectLongConnections(uint uint_0, bool bool_0 = true)
		{
			return Sdk.HP_Server_DisconnectLongConnections(this.pServer, uint_0, bool_0);
		}

		// Token: 0x06001C86 RID: 7302 RVA: 0x00218D2C File Offset: 0x00216F2C
		public bool DisconnectSilenceConnections(uint uint_0, bool bool_0 = true)
		{
			return Sdk.HP_Server_DisconnectSilenceConnections(this.pServer, uint_0, bool_0);
		}

		// Token: 0x06001C87 RID: 7303 RVA: 0x00218D4C File Offset: 0x00216F4C
		public bool GetLocalAddress(IntPtr intptr_0, ref string string_1, ref ushort ushort_1)
		{
			int num = 40;
			StringBuilder stringBuilder = new StringBuilder(40);
			int num2 = (Sdk.HP_Server_GetLocalAddress(this.pServer, intptr_0, stringBuilder, ref num, ref ushort_1) ? ((num > 0) ? 1 : 0) : 0);
			bool flag = num2 == 0;
			bool flag2;
			if (flag)
			{
				flag2 = num2 != 0;
			}
			else
			{
				string_1 = stringBuilder.ToString();
				flag2 = num2 != 0;
			}
			return flag2;
		}

		// Token: 0x06001C88 RID: 7304 RVA: 0x00218DAC File Offset: 0x00216FAC
		public bool GetRemoteAddress(IntPtr intptr_0, ref string string_1, ref ushort ushort_1)
		{
			int num = 40;
			StringBuilder stringBuilder = new StringBuilder(40);
			int num2 = (Sdk.HP_Server_GetRemoteAddress(this.pServer, intptr_0, stringBuilder, ref num, ref ushort_1) ? ((num > 0) ? 1 : 0) : 0);
			bool flag = num2 == 0;
			bool flag2;
			if (flag)
			{
				flag2 = num2 != 0;
			}
			else
			{
				string_1 = stringBuilder.ToString();
				flag2 = num2 != 0;
			}
			return flag2;
		}

		// Token: 0x06001C89 RID: 7305 RVA: 0x00218E0C File Offset: 0x0021700C
		public bool GetPendingDataLength(IntPtr intptr_0, ref int int_0)
		{
			return Sdk.HP_Server_GetPendingDataLength(this.pServer, intptr_0, ref int_0);
		}

		// Token: 0x06001C8A RID: 7306 RVA: 0x00218E2C File Offset: 0x0021702C
		public bool SetConnectionExtra(IntPtr intptr_0, object object_0)
		{
			IntPtr intPtr = IntPtr.Zero;
			bool flag = Sdk.HP_Server_GetConnectionExtra(this.pServer, intptr_0, ref intPtr) && intPtr != IntPtr.Zero;
			if (flag)
			{
				Marshal.FreeHGlobal(intPtr);
				intPtr = IntPtr.Zero;
			}
			bool flag2 = object_0 != null;
			if (flag2)
			{
				intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(object_0));
				Marshal.StructureToPtr(object_0, intPtr, false);
			}
			return Sdk.HP_Server_SetConnectionExtra(this.pServer, intptr_0, intPtr);
		}

		// Token: 0x06001C8B RID: 7307 RVA: 0x00218EA4 File Offset: 0x002170A4
		public bool GetConnectionExtra(IntPtr intptr_0, ref IntPtr intptr_1)
		{
			return Sdk.HP_Server_GetConnectionExtra(this.pServer, intptr_0, ref intptr_1) && intptr_1 != IntPtr.Zero;
		}

		// Token: 0x06001C8C RID: 7308 RVA: 0x00218ED4 File Offset: 0x002170D4
		public bool GetListenAddress(ref string string_1, ref ushort ushort_1)
		{
			int num = 40;
			StringBuilder stringBuilder = new StringBuilder(40);
			int num2 = (Sdk.HP_Server_GetListenAddress(this.pServer, stringBuilder, ref num, ref ushort_1) ? 1 : 0);
			bool flag = num2 == 0;
			bool flag2;
			if (flag)
			{
				flag2 = num2 != 0;
			}
			else
			{
				string_1 = stringBuilder.ToString();
				flag2 = num2 != 0;
			}
			return flag2;
		}

		// Token: 0x06001C8D RID: 7309 RVA: 0x00218F2C File Offset: 0x0021712C
		public bool GetConnectPeriod(IntPtr intptr_0, ref uint uint_0)
		{
			return Sdk.HP_Server_GetConnectPeriod(this.pServer, intptr_0, ref uint_0);
		}

		// Token: 0x06001C8E RID: 7310 RVA: 0x00218F4C File Offset: 0x0021714C
		public bool GetSilencePeriod(IntPtr intptr_0, ref uint uint_0)
		{
			return Sdk.HP_Server_GetSilencePeriod(this.pServer, intptr_0, ref uint_0);
		}

		// Token: 0x06001C8F RID: 7311 RVA: 0x00218F6C File Offset: 0x0021716C
		public int SYSGetLastError()
		{
			return Sdk.SYS_GetLastError();
		}

		// Token: 0x06001C90 RID: 7312 RVA: 0x00218F84 File Offset: 0x00217184
		public int SYSWSAGetLastError()
		{
			return Sdk.SYS_WSAGetLastError();
		}

		// Token: 0x06001C91 RID: 7313 RVA: 0x00218F9C File Offset: 0x0021719C
		protected virtual void SetCallback()
		{
			this.onPrepareListen_0 = new Sdk.OnPrepareListen(this.method_0);
			this.onAccept_0 = new Sdk.OnAccept(this.method_1);
			this.onSend_0 = new Sdk.OnSend(this.method_2);
			this.onReceive_0 = new Sdk.OnReceive(this.method_3);
			this.onClose_0 = new Sdk.OnClose(this.method_4);
			this.onShutdown_0 = new Sdk.OnShutdown(this.method_5);
			Sdk.HP_Set_FN_Server_OnPrepareListen(this.pListener, this.onPrepareListen_0);
			Sdk.HP_Set_FN_Server_OnAccept(this.pListener, this.onAccept_0);
			Sdk.HP_Set_FN_Server_OnSend(this.pListener, this.onSend_0);
			Sdk.HP_Set_FN_Server_OnReceive(this.pListener, this.onReceive_0);
			Sdk.HP_Set_FN_Server_OnClose(this.pListener, this.onClose_0);
			Sdk.HP_Set_FN_Server_OnShutdown(this.pListener, this.onShutdown_0);
		}

		// Token: 0x06001C92 RID: 7314 RVA: 0x00219084 File Offset: 0x00217284
		protected HandleResult method_0(IntPtr intptr_0)
		{
			bool flag = this.onPrepareListenEventHandler_0 != null;
			HandleResult handleResult;
			if (flag)
			{
				handleResult = this.onPrepareListenEventHandler_0(intptr_0);
			}
			else
			{
				handleResult = HandleResult.Ignore;
			}
			return handleResult;
		}

		// Token: 0x06001C93 RID: 7315 RVA: 0x002190BC File Offset: 0x002172BC
		protected HandleResult method_1(IntPtr intptr_0, IntPtr intptr_1)
		{
			bool flag = this.onAcceptEventHandler_0 != null;
			HandleResult handleResult;
			if (flag)
			{
				handleResult = this.onAcceptEventHandler_0(intptr_0, intptr_1);
			}
			else
			{
				handleResult = HandleResult.Ignore;
			}
			return handleResult;
		}

		// Token: 0x06001C94 RID: 7316 RVA: 0x002190F4 File Offset: 0x002172F4
		protected HandleResult method_2(IntPtr intptr_0, IntPtr intptr_1, int int_0)
		{
			bool flag = this.onSendEventHandler_0 == null;
			HandleResult handleResult;
			if (flag)
			{
				handleResult = HandleResult.Ignore;
			}
			else
			{
				byte[] array = new byte[int_0];
				Marshal.Copy(intptr_1, array, 0, int_0);
				handleResult = this.onSendEventHandler_0(intptr_0, array);
			}
			return handleResult;
		}

		// Token: 0x06001C95 RID: 7317 RVA: 0x0021913C File Offset: 0x0021733C
		protected HandleResult method_3(IntPtr intptr_0, IntPtr intptr_1, int int_0)
		{
			bool flag = this.onReceiveEventHandler_0 == null;
			HandleResult handleResult;
			if (flag)
			{
				handleResult = HandleResult.Ignore;
			}
			else
			{
				byte[] array = new byte[int_0];
				Marshal.Copy(intptr_1, array, 0, int_0);
				handleResult = this.onReceiveEventHandler_0(intptr_0, array);
			}
			return handleResult;
		}

		// Token: 0x06001C96 RID: 7318 RVA: 0x00219184 File Offset: 0x00217384
		protected HandleResult method_4(IntPtr intptr_0, SocketOperation socketOperation_0, int int_0)
		{
			bool flag = this.onCloseEventHandler_0 != null;
			HandleResult handleResult;
			if (flag)
			{
				handleResult = this.onCloseEventHandler_0(intptr_0, socketOperation_0, int_0);
			}
			else
			{
				handleResult = HandleResult.Ignore;
			}
			return handleResult;
		}

		// Token: 0x06001C97 RID: 7319 RVA: 0x002191BC File Offset: 0x002173BC
		protected HandleResult method_5()
		{
			bool flag = this.onShutdownEventHandler_0 != null;
			HandleResult handleResult;
			if (flag)
			{
				handleResult = this.onShutdownEventHandler_0();
			}
			else
			{
				handleResult = HandleResult.Ignore;
			}
			return handleResult;
		}

		// Token: 0x06001C98 RID: 7320 RVA: 0x002191F0 File Offset: 0x002173F0
		public string GetSocketErrorDesc(SocketError socketError_0)
		{
			return Marshal.PtrToStringUni(Sdk.HP_GetSocketErrorDesc(socketError_0));
		}

		// Token: 0x06001C99 RID: 7321 RVA: 0x00219210 File Offset: 0x00217410
		public int SYS_SetSocketOption(IntPtr intptr_0, int int_0, int int_1, IntPtr intptr_1, int int_2)
		{
			return Sdk.SYS_SetSocketOption(intptr_0, int_0, int_1, intptr_1, int_2);
		}

		// Token: 0x06001C9A RID: 7322 RVA: 0x00219230 File Offset: 0x00217430
		public int SYSGetSocketOption(IntPtr intptr_0, int int_0, int int_1, IntPtr intptr_1, ref int int_2)
		{
			return Sdk.SYS_GetSocketOption(intptr_0, int_0, int_1, intptr_1, ref int_2);
		}

		// Token: 0x06001C9B RID: 7323 RVA: 0x00219250 File Offset: 0x00217450
		public int SYSIoctlSocket(IntPtr intptr_0, long long_0, IntPtr intptr_1)
		{
			return Sdk.SYS_IoctlSocket(intptr_0, long_0, intptr_1);
		}

		// Token: 0x06001C9C RID: 7324 RVA: 0x0021926C File Offset: 0x0021746C
		public int SYS_WSAIoctl(IntPtr intptr_0, uint uint_0, IntPtr intptr_1, uint uint_1, IntPtr intptr_2, uint uint_2, uint uint_3)
		{
			return Sdk.SYS_WSAIoctl(intptr_0, uint_0, intptr_1, uint_1, intptr_2, uint_2, uint_3);
		}

		// Token: 0x06001C9D RID: 7325 RVA: 0x00219290 File Offset: 0x00217490
		public byte[] StructureToByte<T>(T gparam_0)
		{
			int num = Marshal.SizeOf(typeof(T));
			byte[] array = new byte[num];
			IntPtr intPtr = Marshal.AllocHGlobal(num);
			byte[] array2;
			try
			{
				Marshal.StructureToPtr(gparam_0, intPtr, true);
				Marshal.Copy(intPtr, array, 0, num);
				array2 = array;
			}
			finally
			{
				Marshal.FreeHGlobal(intPtr);
			}
			return array2;
		}

		// Token: 0x06001C9E RID: 7326 RVA: 0x002192FC File Offset: 0x002174FC
		public T ByteToStructure<T>(byte[] byte_0)
		{
			object obj = null;
			int num = Marshal.SizeOf(typeof(T));
			IntPtr intPtr = Marshal.AllocHGlobal(num);
			try
			{
				Marshal.Copy(byte_0, 0, intPtr, num);
				obj = Marshal.PtrToStructure(intPtr, typeof(T));
			}
			finally
			{
				Marshal.FreeHGlobal(intPtr);
			}
			return (T)((object)obj);
		}

		// Token: 0x06001C9F RID: 7327 RVA: 0x00219368 File Offset: 0x00217568
		public byte[] ObjectToBytes(object object_0)
		{
			byte[] buffer;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				new BinaryFormatter().Serialize(memoryStream, object_0);
				buffer = memoryStream.GetBuffer();
			}
			return buffer;
		}

		// Token: 0x06001CA0 RID: 7328 RVA: 0x002193B4 File Offset: 0x002175B4
		public object BytesToObject(byte[] byte_0)
		{
			object obj;
			using (MemoryStream memoryStream = new MemoryStream(byte_0))
			{
				obj = new BinaryFormatter().Deserialize(memoryStream);
			}
			return obj;
		}

		// Token: 0x06001CA1 RID: 7329 RVA: 0x002193FC File Offset: 0x002175FC
		public T BytesToStruct<T>(byte[] byte_0)
		{
			Type typeFromHandle = typeof(T);
			int num = Marshal.SizeOf(typeFromHandle);
			IntPtr intPtr = Marshal.AllocHGlobal(num);
			T t;
			try
			{
				Marshal.Copy(byte_0, 0, intPtr, num);
				t = (T)((object)Marshal.PtrToStructure(intPtr, typeFromHandle));
			}
			finally
			{
				Marshal.FreeHGlobal(intPtr);
			}
			return t;
		}

		// Token: 0x040014F9 RID: 5369
		protected IntPtr _pServer = IntPtr.Zero;

		// Token: 0x040014FA RID: 5370
		protected IntPtr pListener = IntPtr.Zero;

		// Token: 0x040014FB RID: 5371
		protected bool IsCreate;

		// Token: 0x040014FC RID: 5372
		private Sdk.OnPrepareListen onPrepareListen_0;

		// Token: 0x040014FD RID: 5373
		private Sdk.OnAccept onAccept_0;

		// Token: 0x040014FE RID: 5374
		private Sdk.OnReceive onReceive_0;

		// Token: 0x040014FF RID: 5375
		private Sdk.OnSend onSend_0;

		// Token: 0x04001500 RID: 5376
		private Sdk.OnClose onClose_0;

		// Token: 0x04001501 RID: 5377
		private Sdk.OnShutdown onShutdown_0;

		// Token: 0x04001502 RID: 5378
		[CompilerGenerated]
		private TcpServerEvent.OnAcceptEventHandler onAcceptEventHandler_0;

		// Token: 0x04001503 RID: 5379
		[CompilerGenerated]
		private TcpServerEvent.OnSendEventHandler onSendEventHandler_0;

		// Token: 0x04001504 RID: 5380
		[CompilerGenerated]
		private TcpServerEvent.OnPrepareListenEventHandler onPrepareListenEventHandler_0;

		// Token: 0x04001505 RID: 5381
		[CompilerGenerated]
		private TcpServerEvent.OnReceiveEventHandler onReceiveEventHandler_0;

		// Token: 0x04001506 RID: 5382
		[CompilerGenerated]
		private TcpServerEvent.OnCloseEventHandler onCloseEventHandler_0;

		// Token: 0x04001507 RID: 5383
		[CompilerGenerated]
		private TcpServerEvent.OnShutdownEventHandler onShutdownEventHandler_0;
	}
}
