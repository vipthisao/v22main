using System;
using System.Net.Sockets;

namespace RxjhServer
{
	// Token: 0x020000BB RID: 187
	public class SocketConnectEventArgs : EventArgs
	{
		// Token: 0x1700043B RID: 1083
		// (get) Token: 0x060011B1 RID: 4529 RVA: 0x001AFA58 File Offset: 0x001ADC58
		public Socket Socket
		{
			get
			{
				return this.socket_0;
			}
		}

		// Token: 0x1700043C RID: 1084
		// (get) Token: 0x060011B2 RID: 4530 RVA: 0x001AFA70 File Offset: 0x001ADC70
		// (set) Token: 0x060011B3 RID: 4531 RVA: 0x0000630D File Offset: 0x0000450D
		public bool AllowConnection
		{
			get
			{
				return this.bool_0;
			}
			set
			{
				this.bool_0 = value;
			}
		}

		// Token: 0x060011B4 RID: 4532 RVA: 0x00006317 File Offset: 0x00004517
		public SocketConnectEventArgs(Socket socket_1)
		{
			this.socket_0 = socket_1;
			this.bool_0 = true;
		}

		// Token: 0x04000B2A RID: 2858
		private Socket socket_0;

		// Token: 0x04000B2B RID: 2859
		private bool bool_0;
	}
}
