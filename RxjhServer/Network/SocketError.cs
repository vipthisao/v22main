using System;

namespace RxjhServer.Network
{
	// Token: 0x02000146 RID: 326
	public enum SocketError
	{
		// Token: 0x040014E0 RID: 5344
		Ok,
		// Token: 0x040014E1 RID: 5345
		IllegalState,
		// Token: 0x040014E2 RID: 5346
		InvalidParam,
		// Token: 0x040014E3 RID: 5347
		SocketCreate,
		// Token: 0x040014E4 RID: 5348
		SocketBind,
		// Token: 0x040014E5 RID: 5349
		SocketPrepare,
		// Token: 0x040014E6 RID: 5350
		SocketListen,
		// Token: 0x040014E7 RID: 5351
		CPCreate,
		// Token: 0x040014E8 RID: 5352
		WorkerThreadCreate,
		// Token: 0x040014E9 RID: 5353
		DetectThreadCreate,
		// Token: 0x040014EA RID: 5354
		SocketAttachToCP,
		// Token: 0x040014EB RID: 5355
		ConnectServer,
		// Token: 0x040014EC RID: 5356
		Network,
		// Token: 0x040014ED RID: 5357
		DataProc,
		// Token: 0x040014EE RID: 5358
		DataSend,
		// Token: 0x040014EF RID: 5359
		SSLEnvNotReady = 101
	}
}
