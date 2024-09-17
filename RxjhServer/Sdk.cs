using System;
using System.Runtime.InteropServices;
using System.Text;
using RxjhServer.Network;

// Token: 0x02000012 RID: 18
public class Sdk
{
	// Token: 0x0600001B RID: 27
	[DllImport("HPSocket4C_U.dll")]
	public static extern IntPtr Create_HP_TcpServer(IntPtr intptr_0);

	// Token: 0x0600001C RID: 28
	[DllImport("HPSocket4C_U.dll")]
	public static extern IntPtr Create_HP_TcpClient(IntPtr intptr_0);

	// Token: 0x0600001D RID: 29
	[DllImport("HPSocket4C_U.dll")]
	public static extern IntPtr Create_HP_TcpAgent(IntPtr intptr_0);

	// Token: 0x0600001E RID: 30
	[DllImport("HPSocket4C_U.dll")]
	public static extern IntPtr Create_HP_TcpPullServer(IntPtr intptr_0);

	// Token: 0x0600001F RID: 31
	[DllImport("HPSocket4C_U.dll")]
	public static extern IntPtr Create_HP_TcpPullClient(IntPtr intptr_0);

	// Token: 0x06000020 RID: 32
	[DllImport("HPSocket4C_U.dll")]
	public static extern IntPtr Create_HP_TcpPullAgent(IntPtr intptr_0);

	// Token: 0x06000021 RID: 33
	[DllImport("HPSocket4C_U.dll")]
	public static extern IntPtr Create_HP_TcpPackServer(IntPtr intptr_0);

	// Token: 0x06000022 RID: 34
	[DllImport("HPSocket4C_U.dll")]
	public static extern IntPtr Create_HP_TcpPackAgent(IntPtr intptr_0);

	// Token: 0x06000023 RID: 35
	[DllImport("HPSocket4C_U.dll")]
	public static extern IntPtr Create_HP_TcpPackClient(IntPtr intptr_0);

	// Token: 0x06000024 RID: 36
	[DllImport("HPSocket4C_U.dll")]
	public static extern IntPtr Create_HP_UdpServer(IntPtr intptr_0);

	// Token: 0x06000025 RID: 37
	[DllImport("HPSocket4C_U.dll")]
	public static extern IntPtr Create_HP_UdpClient(IntPtr intptr_0);

	// Token: 0x06000026 RID: 38
	[DllImport("HPSocket4C_U.dll")]
	public static extern void Destroy_HP_TcpServer(IntPtr intptr_0);

	// Token: 0x06000027 RID: 39
	[DllImport("HPSocket4C_U.dll")]
	public static extern void Destroy_HP_TcpClient(IntPtr intptr_0);

	// Token: 0x06000028 RID: 40
	[DllImport("HPSocket4C_U.dll")]
	public static extern void Destroy_HP_TcpAgent(IntPtr intptr_0);

	// Token: 0x06000029 RID: 41
	[DllImport("HPSocket4C_U.dll")]
	public static extern void Destroy_HP_TcpPullServer(IntPtr intptr_0);

	// Token: 0x0600002A RID: 42
	[DllImport("HPSocket4C_U.dll")]
	public static extern void Destroy_HP_TcpPullClient(IntPtr intptr_0);

	// Token: 0x0600002B RID: 43
	[DllImport("HPSocket4C_U.dll")]
	public static extern void Destroy_HP_TcpPullAgent(IntPtr intptr_0);

	// Token: 0x0600002C RID: 44
	[DllImport("HPSocket4C_U.dll")]
	public static extern void Destroy_HP_TcpPackServer(IntPtr intptr_0);

	// Token: 0x0600002D RID: 45
	[DllImport("HPSocket4C_U.dll")]
	public static extern void Destroy_HP_TcpPackAgent(IntPtr intptr_0);

	// Token: 0x0600002E RID: 46
	[DllImport("HPSocket4C_U.dll")]
	public static extern void Destroy_HP_TcpPackClient(IntPtr intptr_0);

	// Token: 0x0600002F RID: 47
	[DllImport("HPSocket4C_U.dll")]
	public static extern void Destroy_HP_UdpServer(IntPtr intptr_0);

	// Token: 0x06000030 RID: 48
	[DllImport("HPSocket4C_U.dll")]
	public static extern void Destroy_HP_UdpClient(IntPtr intptr_0);

	// Token: 0x06000031 RID: 49
	[DllImport("HPSocket4C_U.dll")]
	public static extern IntPtr Create_HP_TcpServerListener();

	// Token: 0x06000032 RID: 50
	[DllImport("HPSocket4C_U.dll")]
	public static extern IntPtr Create_HP_TcpClientListener();

	// Token: 0x06000033 RID: 51
	[DllImport("HPSocket4C_U.dll")]
	public static extern IntPtr Create_HP_TcpAgentListener();

	// Token: 0x06000034 RID: 52
	[DllImport("HPSocket4C_U.dll")]
	public static extern IntPtr Create_HP_TcpPullServerListener();

	// Token: 0x06000035 RID: 53
	[DllImport("HPSocket4C_U.dll")]
	public static extern IntPtr Create_HP_TcpPullClientListener();

	// Token: 0x06000036 RID: 54
	[DllImport("HPSocket4C_U.dll")]
	public static extern IntPtr Create_HP_TcpPullAgentListener();

	// Token: 0x06000037 RID: 55
	[DllImport("HPSocket4C_U.dll")]
	public static extern IntPtr Create_HP_UdpServerListener();

	// Token: 0x06000038 RID: 56
	[DllImport("HPSocket4C_U.dll")]
	public static extern IntPtr Create_HP_UdpClientListener();

	// Token: 0x06000039 RID: 57
	[DllImport("HPSocket4C_U.dll")]
	public static extern void Destroy_HP_TcpServerListener(IntPtr intptr_0);

	// Token: 0x0600003A RID: 58
	[DllImport("HPSocket4C_U.dll")]
	public static extern void Destroy_HP_TcpClientListener(IntPtr intptr_0);

	// Token: 0x0600003B RID: 59
	[DllImport("HPSocket4C_U.dll")]
	public static extern void Destroy_HP_TcpAgentListener(IntPtr intptr_0);

	// Token: 0x0600003C RID: 60
	[DllImport("HPSocket4C_U.dll")]
	public static extern void Destroy_HP_TcpPullServerListener(IntPtr intptr_0);

	// Token: 0x0600003D RID: 61
	[DllImport("HPSocket4C_U.dll")]
	public static extern void Destroy_HP_TcpPullClientListener(IntPtr intptr_0);

	// Token: 0x0600003E RID: 62
	[DllImport("HPSocket4C_U.dll")]
	public static extern void Destroy_HP_TcpPullAgentListener(IntPtr intptr_0);

	// Token: 0x0600003F RID: 63
	[DllImport("HPSocket4C_U.dll")]
	public static extern void Destroy_HP_UdpServerListener(IntPtr intptr_0);

	// Token: 0x06000040 RID: 64
	[DllImport("HPSocket4C_U.dll")]
	public static extern void Destroy_HP_UdpClientListener(IntPtr intptr_0);

	// Token: 0x06000041 RID: 65
	[DllImport("HPSocket4C_U.dll")]
	public static extern void HP_Set_FN_Server_OnPrepareListen(IntPtr intptr_0, Sdk.OnPrepareListen onPrepareListen_0);

	// Token: 0x06000042 RID: 66
	[DllImport("HPSocket4C_U.dll")]
	public static extern void HP_Set_FN_Server_OnAccept(IntPtr intptr_0, Sdk.OnAccept onAccept_0);

	// Token: 0x06000043 RID: 67
	[DllImport("HPSocket4C_U.dll")]
	public static extern void HP_Set_FN_Server_OnHandShake(IntPtr intptr_0, Sdk.OnHandShake onHandShake_0);

	// Token: 0x06000044 RID: 68
	[DllImport("HPSocket4C_U.dll")]
	public static extern void HP_Set_FN_Server_OnSend(IntPtr intptr_0, Sdk.OnSend onSend_0);

	// Token: 0x06000045 RID: 69
	[DllImport("HPSocket4C_U.dll")]
	public static extern void HP_Set_FN_Server_OnReceive(IntPtr intptr_0, Sdk.OnReceive onReceive_0);

	// Token: 0x06000046 RID: 70
	[DllImport("HPSocket4C_U.dll")]
	public static extern void HP_Set_FN_Server_OnPullReceive(IntPtr intptr_0, Sdk.OnPullReceive onPullReceive_0);

	// Token: 0x06000047 RID: 71
	[DllImport("HPSocket4C_U.dll")]
	public static extern void HP_Set_FN_Server_OnClose(IntPtr intptr_0, Sdk.OnClose onClose_0);

	// Token: 0x06000048 RID: 72
	[DllImport("HPSocket4C_U.dll")]
	public static extern void HP_Set_FN_Server_OnShutdown(IntPtr intptr_0, Sdk.OnShutdown onShutdown_0);

	// Token: 0x06000049 RID: 73
	[DllImport("HPSocket4C_U.dll")]
	public static extern void HP_Set_FN_Client_OnPrepareConnect(IntPtr intptr_0, Sdk.OnPrepareConnect onPrepareConnect_0);

	// Token: 0x0600004A RID: 74
	[DllImport("HPSocket4C_U.dll")]
	public static extern void HP_Set_FN_Client_OnConnect(IntPtr intptr_0, Sdk.OnConnect onConnect_0);

	// Token: 0x0600004B RID: 75
	[DllImport("HPSocket4C_U.dll")]
	public static extern void HP_Set_FN_Client_OnHandShake(IntPtr intptr_0, Sdk.OnHandShake onHandShake_0);

	// Token: 0x0600004C RID: 76
	[DllImport("HPSocket4C_U.dll")]
	public static extern void HP_Set_FN_Client_OnSend(IntPtr intptr_0, Sdk.OnSend onSend_0);

	// Token: 0x0600004D RID: 77
	[DllImport("HPSocket4C_U.dll")]
	public static extern void HP_Set_FN_Client_OnReceive(IntPtr intptr_0, Sdk.OnReceive onReceive_0);

	// Token: 0x0600004E RID: 78
	[DllImport("HPSocket4C_U.dll")]
	public static extern void HP_Set_FN_Client_OnPullReceive(IntPtr intptr_0, Sdk.OnPullReceive onPullReceive_0);

	// Token: 0x0600004F RID: 79
	[DllImport("HPSocket4C_U.dll")]
	public static extern void HP_Set_FN_Client_OnClose(IntPtr intptr_0, Sdk.OnClose onClose_0);

	// Token: 0x06000050 RID: 80
	[DllImport("HPSocket4C_U.dll")]
	public static extern void HP_Set_FN_Agent_OnPrepareConnect(IntPtr intptr_0, Sdk.OnPrepareConnect onPrepareConnect_0);

	// Token: 0x06000051 RID: 81
	[DllImport("HPSocket4C_U.dll")]
	public static extern void HP_Set_FN_Agent_OnConnect(IntPtr intptr_0, Sdk.OnConnect onConnect_0);

	// Token: 0x06000052 RID: 82
	[DllImport("HPSocket4C_U.dll")]
	public static extern void HP_Set_FN_Agent_OnHandShake(IntPtr intptr_0, Sdk.OnHandShake onHandShake_0);

	// Token: 0x06000053 RID: 83
	[DllImport("HPSocket4C_U.dll")]
	public static extern void HP_Set_FN_Agent_OnSend(IntPtr intptr_0, Sdk.OnSend onSend_0);

	// Token: 0x06000054 RID: 84
	[DllImport("HPSocket4C_U.dll")]
	public static extern void HP_Set_FN_Agent_OnReceive(IntPtr intptr_0, Sdk.OnReceive onReceive_0);

	// Token: 0x06000055 RID: 85
	[DllImport("HPSocket4C_U.dll")]
	public static extern void HP_Set_FN_Agent_OnPullReceive(IntPtr intptr_0, Sdk.OnPullReceive onPullReceive_0);

	// Token: 0x06000056 RID: 86
	[DllImport("HPSocket4C_U.dll")]
	public static extern void HP_Set_FN_Agent_OnClose(IntPtr intptr_0, Sdk.OnClose onClose_0);

	// Token: 0x06000057 RID: 87
	[DllImport("HPSocket4C_U.dll")]
	public static extern void HP_Set_FN_Agent_OnShutdown(IntPtr intptr_0, Sdk.OnShutdown onShutdown_0);

	// Token: 0x06000058 RID: 88
	[DllImport("HPSocket4C_U.dll", CharSet = CharSet.Unicode)]
	public static extern bool HP_Server_Start(IntPtr intptr_0, string string_0, ushort ushort_0, ushort ushort_1);

	// Token: 0x06000059 RID: 89
	[DllImport("HPSocket4C_U.dll")]
	public static extern bool HP_Server_Stop(IntPtr intptr_0);

	// Token: 0x0600005A RID: 90
	[DllImport("HPSocket4C_U.dll")]
	public static extern bool HP_Server_Destroying(IntPtr intptr_0);

	// Token: 0x0600005B RID: 91
	[DllImport("HPSocket4C_U.dll", CharSet = CharSet.Ansi, SetLastError = true)]
	public static extern bool HP_Server_Send(IntPtr intptr_0, IntPtr intptr_1, byte[] byte_0, int int_0);

	// Token: 0x0600005C RID: 92
	[DllImport("HPSocket4C_U.dll", SetLastError = true)]
	public static extern bool HP_Server_Send(IntPtr intptr_0, IntPtr intptr_1, IntPtr intptr_2, int int_0);

	// Token: 0x0600005D RID: 93
	[DllImport("HPSocket4C_U.dll", CharSet = CharSet.Ansi, SetLastError = true)]
	public static extern bool HP_Server_SendPart(IntPtr intptr_0, IntPtr intptr_1, byte[] byte_0, int int_0, int int_1);

	// Token: 0x0600005E RID: 94
	[DllImport("HPSocket4C_U.dll", SetLastError = true)]
	public static extern bool HP_Server_SendPart(IntPtr intptr_0, IntPtr intptr_1, IntPtr intptr_2, int int_0, int int_1);

	// Token: 0x0600005F RID: 95
	[DllImport("HPSocket4C_U.dll", SetLastError = true)]
	public static extern bool HP_Server_SendPackets(IntPtr intptr_0, IntPtr intptr_1, WSABUF[] wsabuf_0, int int_0);

	// Token: 0x06000060 RID: 96
	[DllImport("HPSocket4C_U.dll")]
	public static extern bool HP_Server_Disconnect(IntPtr intptr_0, IntPtr intptr_1, bool bool_0);

	// Token: 0x06000061 RID: 97
	[DllImport("HPSocket4C_U.dll")]
	public static extern bool HP_Server_DisconnectLongConnections(IntPtr intptr_0, uint uint_0, bool bool_0);

	// Token: 0x06000062 RID: 98
	[DllImport("HPSocket4C_U.dll")]
	public static extern bool HP_Server_DisconnectSilenceConnections(IntPtr intptr_0, uint uint_0, bool bool_0);

	// Token: 0x06000063 RID: 99
	[DllImport("HPSocket4C_U.dll")]
	public static extern void HP_Server_SetSendPolicy(IntPtr intptr_0, SendPolicy sendPolicy_0);

	// Token: 0x06000064 RID: 100
	[DllImport("HPSocket4C_U.dll")]
	public static extern SendPolicy HP_Server_GetSendPolicy(IntPtr intptr_0);

	// Token: 0x06000065 RID: 101
	[DllImport("HPSocket4C_U.dll")]
	public static extern bool HP_Server_SetConnectionExtra(IntPtr intptr_0, IntPtr intptr_1, IntPtr intptr_2);

	// Token: 0x06000066 RID: 102
	[DllImport("HPSocket4C_U.dll")]
	public static extern bool HP_Server_GetConnectionExtra(IntPtr intptr_0, IntPtr intptr_1, ref IntPtr intptr_2);

	// Token: 0x06000067 RID: 103
	[DllImport("HPSocket4C_U.dll")]
	public static extern bool HP_Server_HasStarted(IntPtr intptr_0);

	// Token: 0x06000068 RID: 104
	[DllImport("HPSocket4C_U.dll")]
	public static extern ServiceState HP_Server_GetState(IntPtr intptr_0);

	// Token: 0x06000069 RID: 105
	[DllImport("HPSocket4C_U.dll")]
	public static extern SocketError HP_Server_GetLastError(IntPtr intptr_0);

	// Token: 0x0600006A RID: 106
	[DllImport("HPSocket4C_U.dll")]
	public static extern IntPtr HP_Server_GetLastErrorDesc(IntPtr intptr_0);

	// Token: 0x0600006B RID: 107
	[DllImport("HPSocket4C_U.dll")]
	public static extern bool HP_Server_GetPendingDataLength(IntPtr intptr_0, IntPtr intptr_1, ref int int_0);

	// Token: 0x0600006C RID: 108
	[DllImport("HPSocket4C_U.dll")]
	public static extern uint HP_Server_GetConnectionCount(IntPtr intptr_0);

	// Token: 0x0600006D RID: 109
	[DllImport("HPSocket4C_U.dll")]
	public static extern bool HP_Server_GetAllConnectionIDs(IntPtr intptr_0, IntPtr[] intptr_1, ref uint uint_0);

	// Token: 0x0600006E RID: 110
	[DllImport("HPSocket4C_U.dll")]
	public static extern bool HP_Server_GetConnectPeriod(IntPtr intptr_0, IntPtr intptr_1, ref uint uint_0);

	// Token: 0x0600006F RID: 111
	[DllImport("HPSocket4C_U.dll")]
	public static extern bool HP_Server_GetSilencePeriod(IntPtr intptr_0, IntPtr intptr_1, ref uint uint_0);

	// Token: 0x06000070 RID: 112
	[DllImport("HPSocket4C_U.dll")]
	public static extern bool HP_Server_GetListenAddress(IntPtr intptr_0, [MarshalAs(UnmanagedType.LPWStr)] StringBuilder stringBuilder_0, ref int int_0, ref ushort ushort_0);

	// Token: 0x06000071 RID: 113
	[DllImport("HPSocket4C_U.dll")]
	public static extern bool HP_Server_GetLocalAddress(IntPtr intptr_0, IntPtr intptr_1, [MarshalAs(UnmanagedType.LPWStr)] StringBuilder stringBuilder_0, ref int int_0, ref ushort ushort_0);

	// Token: 0x06000072 RID: 114
	[DllImport("HPSocket4C_U.dll")]
	public static extern bool HP_Server_GetRemoteAddress(IntPtr intptr_0, IntPtr intptr_1, [MarshalAs(UnmanagedType.LPWStr)] StringBuilder stringBuilder_0, ref int int_0, ref ushort ushort_0);

	// Token: 0x06000073 RID: 115
	[DllImport("HPSocket4C_U.dll")]
	public static extern void HP_Server_SetFreeSocketObjLockTime(IntPtr intptr_0, uint uint_0);

	// Token: 0x06000074 RID: 116
	[DllImport("HPSocket4C_U.dll")]
	public static extern void HP_Server_SetFreeSocketObjPool(IntPtr intptr_0, uint uint_0);

	// Token: 0x06000075 RID: 117
	[DllImport("HPSocket4C_U.dll")]
	public static extern void HP_Server_SetFreeBufferObjPool(IntPtr intptr_0, uint uint_0);

	// Token: 0x06000076 RID: 118
	[DllImport("HPSocket4C_U.dll")]
	public static extern void HP_Server_SetFreeSocketObjHold(IntPtr intptr_0, uint uint_0);

	// Token: 0x06000077 RID: 119
	[DllImport("HPSocket4C_U.dll")]
	public static extern void HP_Server_SetFreeBufferObjHold(IntPtr intptr_0, uint uint_0);

	// Token: 0x06000078 RID: 120
	[DllImport("HPSocket4C_U.dll")]
	public static extern void HP_Server_SetWorkerThreadCount(IntPtr intptr_0, uint uint_0);

	// Token: 0x06000079 RID: 121
	[DllImport("HPSocket4C_U.dll")]
	public static extern void HP_Server_SetMarkSilence(IntPtr intptr_0, bool bool_0);

	// Token: 0x0600007A RID: 122
	[DllImport("HPSocket4C_U.dll")]
	public static extern uint HP_Server_GetFreeSocketObjLockTime(IntPtr intptr_0);

	// Token: 0x0600007B RID: 123
	[DllImport("HPSocket4C_U.dll")]
	public static extern uint HP_Server_GetFreeSocketObjPool(IntPtr intptr_0);

	// Token: 0x0600007C RID: 124
	[DllImport("HPSocket4C_U.dll")]
	public static extern uint HP_Server_GetFreeBufferObjPool(IntPtr intptr_0);

	// Token: 0x0600007D RID: 125
	[DllImport("HPSocket4C_U.dll")]
	public static extern uint HP_Server_GetFreeSocketObjHold(IntPtr intptr_0);

	// Token: 0x0600007E RID: 126
	[DllImport("HPSocket4C_U.dll")]
	public static extern uint HP_Server_GetFreeBufferObjHold(IntPtr intptr_0);

	// Token: 0x0600007F RID: 127
	[DllImport("HPSocket4C_U.dll")]
	public static extern uint HP_Server_GetWorkerThreadCount(IntPtr intptr_0);

	// Token: 0x06000080 RID: 128
	[DllImport("HPSocket4C_U.dll")]
	public static extern bool HP_Server_IsMarkSilence(IntPtr intptr_0);

	// Token: 0x06000081 RID: 129
	[DllImport("HPSocket4C_U.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	public static extern bool HP_TcpServer_SendSmallFile(IntPtr intptr_0, IntPtr intptr_1, string string_0, ref WSABUF wsabuf_0, ref WSABUF wsabuf_1);

	// Token: 0x06000082 RID: 130
	[DllImport("HPSocket4C_U.dll")]
	public static extern void HP_TcpServer_SetAcceptSocketCount(IntPtr intptr_0, uint uint_0);

	// Token: 0x06000083 RID: 131
	[DllImport("HPSocket4C_U.dll")]
	public static extern void HP_TcpServer_SetSocketBufferSize(IntPtr intptr_0, uint uint_0);

	// Token: 0x06000084 RID: 132
	[DllImport("HPSocket4C_U.dll")]
	public static extern void HP_TcpServer_SetSocketListenQueue(IntPtr intptr_0, uint uint_0);

	// Token: 0x06000085 RID: 133
	[DllImport("HPSocket4C_U.dll")]
	public static extern void HP_TcpServer_SetKeepAliveTime(IntPtr intptr_0, uint uint_0);

	// Token: 0x06000086 RID: 134
	[DllImport("HPSocket4C_U.dll")]
	public static extern void HP_TcpServer_SetKeepAliveInterval(IntPtr intptr_0, uint uint_0);

	// Token: 0x06000087 RID: 135
	[DllImport("HPSocket4C_U.dll")]
	public static extern uint HP_TcpServer_GetAcceptSocketCount(IntPtr intptr_0);

	// Token: 0x06000088 RID: 136
	[DllImport("HPSocket4C_U.dll")]
	public static extern uint HP_TcpServer_GetSocketBufferSize(IntPtr intptr_0);

	// Token: 0x06000089 RID: 137
	[DllImport("HPSocket4C_U.dll")]
	public static extern uint HP_TcpServer_GetSocketListenQueue(IntPtr intptr_0);

	// Token: 0x0600008A RID: 138
	[DllImport("HPSocket4C_U.dll")]
	public static extern uint HP_TcpServer_GetKeepAliveTime(IntPtr intptr_0);

	// Token: 0x0600008B RID: 139
	[DllImport("HPSocket4C_U.dll")]
	public static extern uint HP_TcpServer_GetKeepAliveInterval(IntPtr intptr_0);

	// Token: 0x0600008C RID: 140
	[DllImport("HPSocket4C_U.dll")]
	public static extern void HP_UdpServer_SetMaxDatagramSize(IntPtr intptr_0, uint uint_0);

	// Token: 0x0600008D RID: 141
	[DllImport("HPSocket4C_U.dll")]
	public static extern uint HP_UdpServer_GetMaxDatagramSize(IntPtr intptr_0);

	// Token: 0x0600008E RID: 142
	[DllImport("HPSocket4C_U.dll")]
	public static extern void HP_UdpServer_SetPostReceiveCount(IntPtr intptr_0, uint uint_0);

	// Token: 0x0600008F RID: 143
	[DllImport("HPSocket4C_U.dll")]
	public static extern uint HP_UdpServer_GetPostReceiveCount(IntPtr intptr_0);

	// Token: 0x06000090 RID: 144
	[DllImport("HPSocket4C_U.dll")]
	public static extern void HP_UdpServer_SetDetectAttempts(IntPtr intptr_0, uint uint_0);

	// Token: 0x06000091 RID: 145
	[DllImport("HPSocket4C_U.dll")]
	public static extern void HP_UdpServer_SetDetectInterval(IntPtr intptr_0, uint uint_0);

	// Token: 0x06000092 RID: 146
	[DllImport("HPSocket4C_U.dll")]
	public static extern uint HP_UdpServer_GetDetectAttempts(IntPtr intptr_0);

	// Token: 0x06000093 RID: 147
	[DllImport("HPSocket4C_U.dll")]
	public static extern uint HP_UdpServer_GetDetectInterval(IntPtr intptr_0);

	// Token: 0x06000094 RID: 148
	[DllImport("HPSocket4C_U.dll", CharSet = CharSet.Unicode)]
	public static extern bool HP_Client_Start(IntPtr intptr_0, string string_0, ushort ushort_0, bool bool_0);

	// Token: 0x06000095 RID: 149
	[DllImport("HPSocket4C_U.dll", CharSet = CharSet.Unicode)]
	public static extern bool HP_Client_StartWithBindAddress(IntPtr intptr_0, string string_0, ushort ushort_0, bool bool_0, string string_1);

	// Token: 0x06000096 RID: 150
	[DllImport("HPSocket4C_U.dll")]
	public static extern bool HP_Client_Stop(IntPtr intptr_0);

	// Token: 0x06000097 RID: 151
	[DllImport("HPSocket4C_U.dll", CharSet = CharSet.Ansi, SetLastError = true)]
	public static extern bool HP_Client_Send(IntPtr intptr_0, byte[] byte_0, int int_0);

	// Token: 0x06000098 RID: 152
	[DllImport("HPSocket4C_U.dll", SetLastError = true)]
	public static extern bool HP_Client_Send(IntPtr intptr_0, IntPtr intptr_1, int int_0);

	// Token: 0x06000099 RID: 153
	[DllImport("HPSocket4C_U.dll", CharSet = CharSet.Ansi, SetLastError = true)]
	public static extern bool HP_Client_SendPart(IntPtr intptr_0, byte[] byte_0, int int_0, int int_1);

	// Token: 0x0600009A RID: 154
	[DllImport("HPSocket4C_U.dll", SetLastError = true)]
	public static extern bool HP_Client_SendPart(IntPtr intptr_0, IntPtr intptr_1, int int_0, int int_1);

	// Token: 0x0600009B RID: 155
	[DllImport("HPSocket4C_U.dll", SetLastError = true)]
	public static extern bool HP_Client_SendPackets(IntPtr intptr_0, WSABUF[] wsabuf_0, int int_0);

	// Token: 0x0600009C RID: 156
	[DllImport("HPSocket4C_U.dll")]
	public static extern void HP_Client_SetExtra(IntPtr intptr_0, IntPtr intptr_1);

	// Token: 0x0600009D RID: 157
	[DllImport("HPSocket4C_U.dll")]
	public static extern IntPtr HP_Client_GetExtra(IntPtr intptr_0);

	// Token: 0x0600009E RID: 158
	[DllImport("HPSocket4C_U.dll")]
	public static extern bool HP_Client_HasStarted(IntPtr intptr_0);

	// Token: 0x0600009F RID: 159
	[DllImport("HPSocket4C_U.dll")]
	public static extern ServiceState HP_Client_GetState(IntPtr intptr_0);

	// Token: 0x060000A0 RID: 160
	[DllImport("HPSocket4C_U.dll")]
	public static extern SocketError HP_Client_GetLastError(IntPtr intptr_0);

	// Token: 0x060000A1 RID: 161
	[DllImport("HPSocket4C_U.dll")]
	public static extern IntPtr HP_Client_GetLastErrorDesc(IntPtr intptr_0);

	// Token: 0x060000A2 RID: 162
	[DllImport("HPSocket4C_U.dll")]
	public static extern IntPtr HP_Client_GetConnectionID(IntPtr intptr_0);

	// Token: 0x060000A3 RID: 163
	[DllImport("HPSocket4C_U.dll")]
	public static extern bool HP_Client_GetLocalAddress(IntPtr intptr_0, [MarshalAs(UnmanagedType.LPWStr)] StringBuilder stringBuilder_0, ref int int_0, ref ushort ushort_0);

	// Token: 0x060000A4 RID: 164
	[DllImport("HPSocket4C_U.dll")]
	public static extern bool HP_Client_GetPendingDataLength(IntPtr intptr_0, ref int int_0);

	// Token: 0x060000A5 RID: 165
	[DllImport("HPSocket4C_U.dll")]
	public static extern void HP_Client_SetFreeBufferPoolSize(IntPtr intptr_0, uint uint_0);

	// Token: 0x060000A6 RID: 166
	[DllImport("HPSocket4C_U.dll")]
	public static extern void HP_Client_SetFreeBufferPoolHold(IntPtr intptr_0, uint uint_0);

	// Token: 0x060000A7 RID: 167
	[DllImport("HPSocket4C_U.dll")]
	public static extern uint HP_Client_GetFreeBufferPoolSize(IntPtr intptr_0);

	// Token: 0x060000A8 RID: 168
	[DllImport("HPSocket4C_U.dll")]
	public static extern uint HP_Client_GetFreeBufferPoolHold(IntPtr intptr_0);

	// Token: 0x060000A9 RID: 169
	[DllImport("HPSocket4C_U.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	public static extern bool HP_TcpClient_SendSmallFile(IntPtr intptr_0, string string_0, ref WSABUF wsabuf_0, ref WSABUF wsabuf_1);

	// Token: 0x060000AA RID: 170
	[DllImport("HPSocket4C_U.dll")]
	public static extern void HP_TcpClient_SetSocketBufferSize(IntPtr intptr_0, uint uint_0);

	// Token: 0x060000AB RID: 171
	[DllImport("HPSocket4C_U.dll")]
	public static extern void HP_TcpClient_SetKeepAliveTime(IntPtr intptr_0, uint uint_0);

	// Token: 0x060000AC RID: 172
	[DllImport("HPSocket4C_U.dll")]
	public static extern void HP_TcpClient_SetKeepAliveInterval(IntPtr intptr_0, uint uint_0);

	// Token: 0x060000AD RID: 173
	[DllImport("HPSocket4C_U.dll")]
	public static extern uint HP_TcpClient_GetSocketBufferSize(IntPtr intptr_0);

	// Token: 0x060000AE RID: 174
	[DllImport("HPSocket4C_U.dll")]
	public static extern uint HP_TcpClient_GetKeepAliveTime(IntPtr intptr_0);

	// Token: 0x060000AF RID: 175
	[DllImport("HPSocket4C_U.dll")]
	public static extern uint HP_TcpClient_GetKeepAliveInterval(IntPtr intptr_0);

	// Token: 0x060000B0 RID: 176
	[DllImport("HPSocket4C_U.dll")]
	public static extern void HP_UdpClient_SetMaxDatagramSize(IntPtr intptr_0, uint uint_0);

	// Token: 0x060000B1 RID: 177
	[DllImport("HPSocket4C_U.dll")]
	public static extern uint HP_UdpClient_GetMaxDatagramSize(IntPtr intptr_0);

	// Token: 0x060000B2 RID: 178
	[DllImport("HPSocket4C_U.dll")]
	public static extern void HP_UdpClient_SetDetectAttempts(IntPtr intptr_0, uint uint_0);

	// Token: 0x060000B3 RID: 179
	[DllImport("HPSocket4C_U.dll")]
	public static extern void HP_UdpClient_SetDetectInterval(IntPtr intptr_0, uint uint_0);

	// Token: 0x060000B4 RID: 180
	[DllImport("HPSocket4C_U.dll")]
	public static extern uint HP_UdpClient_GetDetectAttempts(IntPtr intptr_0);

	// Token: 0x060000B5 RID: 181
	[DllImport("HPSocket4C_U.dll")]
	public static extern uint HP_UdpClient_GetDetectInterval(IntPtr intptr_0);

	// Token: 0x060000B6 RID: 182
	[DllImport("HPSocket4C_U.dll", CharSet = CharSet.Unicode)]
	public static extern bool HP_Agent_Start(IntPtr intptr_0, string string_0, bool bool_0);

	// Token: 0x060000B7 RID: 183
	[DllImport("HPSocket4C_U.dll")]
	public static extern bool HP_Agent_Stop(IntPtr intptr_0);

	// Token: 0x060000B8 RID: 184
	[DllImport("HPSocket4C_U.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	public static extern bool HP_Agent_Connect(IntPtr intptr_0, string string_0, ushort ushort_0, ref IntPtr intptr_1);

	// Token: 0x060000B9 RID: 185
	[DllImport("HPSocket4C_U.dll", CharSet = CharSet.Ansi, SetLastError = true)]
	public static extern bool HP_Agent_Send(IntPtr intptr_0, IntPtr intptr_1, byte[] byte_0, int int_0);

	// Token: 0x060000BA RID: 186
	[DllImport("HPSocket4C_U.dll", SetLastError = true)]
	public static extern bool HP_Agent_Send(IntPtr intptr_0, IntPtr intptr_1, IntPtr intptr_2, int int_0);

	// Token: 0x060000BB RID: 187
	[DllImport("HPSocket4C_U.dll", SetLastError = true)]
	public static extern bool HP_Agent_SendPart(IntPtr intptr_0, IntPtr intptr_1, byte[] byte_0, int int_0, int int_1);

	// Token: 0x060000BC RID: 188
	[DllImport("HPSocket4C_U.dll", SetLastError = true)]
	public static extern bool HP_Agent_SendPart(IntPtr intptr_0, IntPtr intptr_1, IntPtr intptr_2, int int_0, int int_1);

	// Token: 0x060000BD RID: 189
	[DllImport("HPSocket4C_U.dll", SetLastError = true)]
	public static extern bool HP_Agent_SendPackets(IntPtr intptr_0, IntPtr intptr_1, WSABUF[] wsabuf_0, int int_0);

	// Token: 0x060000BE RID: 190
	[DllImport("HPSocket4C_U.dll")]
	public static extern bool HP_Agent_Disconnect(IntPtr intptr_0, IntPtr intptr_1, bool bool_0);

	// Token: 0x060000BF RID: 191
	[DllImport("HPSocket4C_U.dll")]
	public static extern bool HP_Agent_DisconnectLongConnections(IntPtr intptr_0, uint uint_0, bool bool_0);

	// Token: 0x060000C0 RID: 192
	[DllImport("HPSocket4C_U.dll")]
	public static extern bool HP_Agent_DisconnectSilenceConnections(IntPtr intptr_0, uint uint_0, bool bool_0);

	// Token: 0x060000C1 RID: 193
	[DllImport("HPSocket4C_U.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	public static extern bool HP_TcpAgent_SendSmallFile(IntPtr intptr_0, IntPtr intptr_1, string string_0, ref WSABUF wsabuf_0, ref WSABUF wsabuf_1);

	// Token: 0x060000C2 RID: 194
	[DllImport("HPSocket4C_U.dll")]
	public static extern void HP_Agent_SetSendPolicy(IntPtr intptr_0, SendPolicy sendPolicy_0);

	// Token: 0x060000C3 RID: 195
	[DllImport("HPSocket4C_U.dll")]
	public static extern SendPolicy HP_Agent_GetSendPolicy(IntPtr intptr_0);

	// Token: 0x060000C4 RID: 196
	[DllImport("HPSocket4C_U.dll")]
	public static extern bool HP_Agent_SetConnectionExtra(IntPtr intptr_0, IntPtr intptr_1, IntPtr intptr_2);

	// Token: 0x060000C5 RID: 197
	[DllImport("HPSocket4C_U.dll")]
	public static extern bool HP_Agent_GetConnectionExtra(IntPtr intptr_0, IntPtr intptr_1, ref IntPtr intptr_2);

	// Token: 0x060000C6 RID: 198
	[DllImport("HPSocket4C_U.dll")]
	public static extern bool HP_Agent_HasStarted(IntPtr intptr_0);

	// Token: 0x060000C7 RID: 199
	[DllImport("HPSocket4C_U.dll")]
	public static extern ServiceState HP_Agent_GetState(IntPtr intptr_0);

	// Token: 0x060000C8 RID: 200
	[DllImport("HPSocket4C_U.dll")]
	public static extern uint HP_Agent_GetConnectionCount(IntPtr intptr_0);

	// Token: 0x060000C9 RID: 201
	[DllImport("HPSocket4C_U.dll")]
	public static extern bool HP_Agent_GetAllConnectionIDs(IntPtr intptr_0, IntPtr[] intptr_1, ref uint uint_0);

	// Token: 0x060000CA RID: 202
	[DllImport("HPSocket4C_U.dll")]
	public static extern bool HP_Agent_GetConnectPeriod(IntPtr intptr_0, IntPtr intptr_1, ref uint uint_0);

	// Token: 0x060000CB RID: 203
	[DllImport("HPSocket4C_U.dll")]
	public static extern bool HP_Agent_GetSilencePeriod(IntPtr intptr_0, IntPtr intptr_1, ref uint uint_0);

	// Token: 0x060000CC RID: 204
	[DllImport("HPSocket4C_U.dll")]
	public static extern bool HP_Agent_GetLocalAddress(IntPtr intptr_0, IntPtr intptr_1, [MarshalAs(UnmanagedType.LPWStr)] StringBuilder stringBuilder_0, ref int int_0, ref ushort ushort_0);

	// Token: 0x060000CD RID: 205
	[DllImport("HPSocket4C_U.dll")]
	public static extern bool HP_Agent_GetRemoteAddress(IntPtr intptr_0, IntPtr intptr_1, [MarshalAs(UnmanagedType.LPWStr)] StringBuilder stringBuilder_0, ref int int_0, ref ushort ushort_0);

	// Token: 0x060000CE RID: 206
	[DllImport("HPSocket4C_U.dll")]
	public static extern SocketError HP_Agent_GetLastError(IntPtr intptr_0);

	// Token: 0x060000CF RID: 207
	[DllImport("HPSocket4C_U.dll")]
	public static extern IntPtr HP_Agent_GetLastErrorDesc(IntPtr intptr_0);

	// Token: 0x060000D0 RID: 208
	[DllImport("HPSocket4C_U.dll")]
	public static extern bool HP_Agent_GetPendingDataLength(IntPtr intptr_0, IntPtr intptr_1, ref int int_0);

	// Token: 0x060000D1 RID: 209
	[DllImport("HPSocket4C_U.dll")]
	public static extern void HP_Agent_SetFreeSocketObjLockTime(IntPtr intptr_0, uint uint_0);

	// Token: 0x060000D2 RID: 210
	[DllImport("HPSocket4C_U.dll")]
	public static extern void HP_Agent_SetFreeSocketObjPool(IntPtr intptr_0, uint uint_0);

	// Token: 0x060000D3 RID: 211
	[DllImport("HPSocket4C_U.dll")]
	public static extern void HP_Agent_SetFreeBufferObjPool(IntPtr intptr_0, uint uint_0);

	// Token: 0x060000D4 RID: 212
	[DllImport("HPSocket4C_U.dll")]
	public static extern void HP_Agent_SetFreeSocketObjHold(IntPtr intptr_0, uint uint_0);

	// Token: 0x060000D5 RID: 213
	[DllImport("HPSocket4C_U.dll")]
	public static extern void HP_Agent_SetFreeBufferObjHold(IntPtr intptr_0, uint uint_0);

	// Token: 0x060000D6 RID: 214
	[DllImport("HPSocket4C_U.dll")]
	public static extern void HP_Agent_SetWorkerThreadCount(IntPtr intptr_0, uint uint_0);

	// Token: 0x060000D7 RID: 215
	[DllImport("HPSocket4C_U.dll")]
	public static extern void HP_Agent_SetMarkSilence(IntPtr intptr_0, bool bool_0);

	// Token: 0x060000D8 RID: 216
	[DllImport("HPSocket4C_U.dll")]
	public static extern uint HP_Agent_GetFreeSocketObjLockTime(IntPtr intptr_0);

	// Token: 0x060000D9 RID: 217
	[DllImport("HPSocket4C_U.dll")]
	public static extern uint HP_Agent_GetFreeSocketObjPool(IntPtr intptr_0);

	// Token: 0x060000DA RID: 218
	[DllImport("HPSocket4C_U.dll")]
	public static extern uint HP_Agent_GetFreeBufferObjPool(IntPtr intptr_0);

	// Token: 0x060000DB RID: 219
	[DllImport("HPSocket4C_U.dll")]
	public static extern uint HP_Agent_GetFreeSocketObjHold(IntPtr intptr_0);

	// Token: 0x060000DC RID: 220
	[DllImport("HPSocket4C_U.dll")]
	public static extern uint HP_Agent_GetFreeBufferObjHold(IntPtr intptr_0);

	// Token: 0x060000DD RID: 221
	[DllImport("HPSocket4C_U.dll")]
	public static extern uint HP_Agent_GetWorkerThreadCount(IntPtr intptr_0);

	// Token: 0x060000DE RID: 222
	[DllImport("HPSocket4C_U.dll")]
	public static extern bool HP_Agent_IsMarkSilence(IntPtr intptr_0);

	// Token: 0x060000DF RID: 223
	[DllImport("HPSocket4C_U.dll")]
	public static extern void HP_TcpAgent_SetReuseAddress(IntPtr intptr_0, bool bool_0);

	// Token: 0x060000E0 RID: 224
	[DllImport("HPSocket4C_U.dll")]
	public static extern bool HP_TcpAgent_IsReuseAddress(IntPtr intptr_0);

	// Token: 0x060000E1 RID: 225
	[DllImport("HPSocket4C_U.dll")]
	public static extern void HP_TcpAgent_SetSocketBufferSize(IntPtr intptr_0, uint uint_0);

	// Token: 0x060000E2 RID: 226
	[DllImport("HPSocket4C_U.dll")]
	public static extern void HP_TcpAgent_SetKeepAliveTime(IntPtr intptr_0, uint uint_0);

	// Token: 0x060000E3 RID: 227
	[DllImport("HPSocket4C_U.dll")]
	public static extern void HP_TcpAgent_SetKeepAliveInterval(IntPtr intptr_0, uint uint_0);

	// Token: 0x060000E4 RID: 228
	[DllImport("HPSocket4C_U.dll")]
	public static extern uint HP_TcpAgent_GetSocketBufferSize(IntPtr intptr_0);

	// Token: 0x060000E5 RID: 229
	[DllImport("HPSocket4C_U.dll")]
	public static extern uint HP_TcpAgent_GetKeepAliveTime(IntPtr intptr_0);

	// Token: 0x060000E6 RID: 230
	[DllImport("HPSocket4C_U.dll")]
	public static extern uint HP_TcpAgent_GetKeepAliveInterval(IntPtr intptr_0);

	// Token: 0x060000E7 RID: 231
	[DllImport("HPSocket4C_U.dll")]
	public static extern FetchResult HP_TcpPullServer_Fetch(IntPtr intptr_0, IntPtr intptr_1, IntPtr intptr_2, int int_0);

	// Token: 0x060000E8 RID: 232
	[DllImport("HPSocket4C_U.dll")]
	public static extern FetchResult HP_TcpPullServer_Peek(IntPtr intptr_0, IntPtr intptr_1, IntPtr intptr_2, int int_0);

	// Token: 0x060000E9 RID: 233
	[DllImport("HPSocket4C_U.dll")]
	public static extern FetchResult HP_TcpPullClient_Fetch(IntPtr intptr_0, IntPtr intptr_1, int int_0);

	// Token: 0x060000EA RID: 234
	[DllImport("HPSocket4C_U.dll")]
	public static extern FetchResult HP_TcpPullClient_Peek(IntPtr intptr_0, IntPtr intptr_1, int int_0);

	// Token: 0x060000EB RID: 235
	[DllImport("HPSocket4C_U.dll")]
	public static extern FetchResult HP_TcpPullAgent_Fetch(IntPtr intptr_0, IntPtr intptr_1, IntPtr intptr_2, int int_0);

	// Token: 0x060000EC RID: 236
	[DllImport("HPSocket4C_U.dll")]
	public static extern FetchResult HP_TcpPullAgent_Peek(IntPtr intptr_0, IntPtr intptr_1, IntPtr intptr_2, int int_0);

	// Token: 0x060000ED RID: 237
	[DllImport("HPSocket4C_U.dll")]
	public static extern void HP_TcpPackServer_SetMaxPackSize(IntPtr intptr_0, uint uint_0);

	// Token: 0x060000EE RID: 238
	[DllImport("HPSocket4C_U.dll")]
	public static extern void HP_TcpPackServer_SetPackHeaderFlag(IntPtr intptr_0, ushort ushort_0);

	// Token: 0x060000EF RID: 239
	[DllImport("HPSocket4C_U.dll")]
	public static extern uint HP_TcpPackServer_GetMaxPackSize(IntPtr intptr_0);

	// Token: 0x060000F0 RID: 240
	[DllImport("HPSocket4C_U.dll")]
	public static extern ushort HP_TcpPackServer_GetPackHeaderFlag(IntPtr intptr_0);

	// Token: 0x060000F1 RID: 241
	[DllImport("HPSocket4C_U.dll")]
	public static extern void HP_TcpPackAgent_SetMaxPackSize(IntPtr intptr_0, uint uint_0);

	// Token: 0x060000F2 RID: 242
	[DllImport("HPSocket4C_U.dll")]
	public static extern void HP_TcpPackAgent_SetPackHeaderFlag(IntPtr intptr_0, ushort ushort_0);

	// Token: 0x060000F3 RID: 243
	[DllImport("HPSocket4C_U.dll")]
	public static extern uint HP_TcpPackAgent_GetMaxPackSize(IntPtr intptr_0);

	// Token: 0x060000F4 RID: 244
	[DllImport("HPSocket4C_U.dll")]
	public static extern ushort HP_TcpPackAgent_GetPackHeaderFlag(IntPtr intptr_0);

	// Token: 0x060000F5 RID: 245
	[DllImport("HPSocket4C_U.dll")]
	public static extern void HP_TcpPackClient_SetMaxPackSize(IntPtr intptr_0, uint uint_0);

	// Token: 0x060000F6 RID: 246
	[DllImport("HPSocket4C_U.dll")]
	public static extern void HP_TcpPackClient_SetPackHeaderFlag(IntPtr intptr_0, ushort ushort_0);

	// Token: 0x060000F7 RID: 247
	[DllImport("HPSocket4C_U.dll")]
	public static extern uint HP_TcpPackClient_GetMaxPackSize(IntPtr intptr_0);

	// Token: 0x060000F8 RID: 248
	[DllImport("HPSocket4C_U.dll")]
	public static extern ushort HP_TcpPackClient_GetPackHeaderFlag(IntPtr intptr_0);

	// Token: 0x060000F9 RID: 249
	[DllImport("HPSocket4C_U.dll")]
	public static extern IntPtr HP_GetSocketErrorDesc(SocketError socketError_0);

	// Token: 0x060000FA RID: 250 RVA: 0x0000C020 File Offset: 0x0000A220
	public static int SYS_GetLastError()
	{
		return Marshal.GetLastWin32Error();
	}

	// Token: 0x060000FB RID: 251
	[DllImport("HPSocket4C_U.dll", SetLastError = true)]
	public static extern int SYS_WSAGetLastError();

	// Token: 0x060000FC RID: 252
	[DllImport("HPSocket4C_U.dll", SetLastError = true)]
	public static extern int SYS_SetSocketOption(IntPtr intptr_0, int int_0, int int_1, IntPtr intptr_1, int int_2);

	// Token: 0x060000FD RID: 253
	[DllImport("HPSocket4C_U.dll", SetLastError = true)]
	public static extern int SYS_GetSocketOption(IntPtr intptr_0, int int_0, int int_1, IntPtr intptr_1, ref int int_2);

	// Token: 0x060000FE RID: 254
	[DllImport("HPSocket4C_U.dll", SetLastError = true)]
	public static extern int SYS_IoctlSocket(IntPtr intptr_0, long long_0, IntPtr intptr_1);

	// Token: 0x060000FF RID: 255
	[DllImport("HPSocket4C_U.dll", SetLastError = true)]
	public static extern int SYS_WSAIoctl(IntPtr intptr_0, uint uint_0, IntPtr intptr_1, uint uint_1, IntPtr intptr_2, uint uint_2, uint uint_3);

	// Token: 0x06000100 RID: 256
	[DllImport("HPSocket4C_U.dll")]
	public static extern bool SYS_GetSocketLocalAddress(IntPtr intptr_0, [MarshalAs(UnmanagedType.LPWStr)] StringBuilder stringBuilder_0, ref int int_0, ref ushort ushort_0);

	// Token: 0x06000101 RID: 257
	[DllImport("HPSocket4C_U.dll")]
	public static extern bool HP_Server_GetRemoteAddress(IntPtr intptr_0, [MarshalAs(UnmanagedType.LPWStr)] StringBuilder stringBuilder_0, ref int int_0, ref ushort ushort_0);

	// Token: 0x04000014 RID: 20
	private const string HPSOCKET_DLL_PATH = "HPSocket4C_U.dll";

	// Token: 0x02000013 RID: 19
	// (Invoke) Token: 0x06000104 RID: 260
	public delegate HandleResult OnSend(IntPtr intptr_0, IntPtr intptr_1, int int_0);

	// Token: 0x02000014 RID: 20
	// (Invoke) Token: 0x06000108 RID: 264
	public delegate HandleResult OnReceive(IntPtr intptr_0, IntPtr intptr_1, int int_0);

	// Token: 0x02000015 RID: 21
	// (Invoke) Token: 0x0600010C RID: 268
	public delegate HandleResult OnPullReceive(IntPtr intptr_0, int int_0);

	// Token: 0x02000016 RID: 22
	// (Invoke) Token: 0x06000110 RID: 272
	public delegate HandleResult OnClose(IntPtr intptr_0, SocketOperation socketOperation_0, int int_0);

	// Token: 0x02000017 RID: 23
	// (Invoke) Token: 0x06000114 RID: 276
	public delegate HandleResult OnShutdown();

	// Token: 0x02000018 RID: 24
	// (Invoke) Token: 0x06000118 RID: 280
	public delegate HandleResult OnPrepareConnect(IntPtr intptr_0, uint uint_0);

	// Token: 0x02000019 RID: 25
	// (Invoke) Token: 0x0600011C RID: 284
	public delegate HandleResult OnConnect(IntPtr intptr_0);

	// Token: 0x0200001A RID: 26
	// (Invoke) Token: 0x06000120 RID: 288
	public delegate HandleResult OnPrepareListen(IntPtr intptr_0);

	// Token: 0x0200001B RID: 27
	// (Invoke) Token: 0x06000124 RID: 292
	public delegate HandleResult OnAccept(IntPtr intptr_0, IntPtr intptr_1);

	// Token: 0x0200001C RID: 28
	// (Invoke) Token: 0x06000128 RID: 296
	public delegate HandleResult OnHandShake(IntPtr intptr_0);
}
