using System;

namespace RxjhServer
{
	// Token: 0x02000107 RID: 263
	public class X_Khi_Cong_Loai
	{
		// Token: 0x17000511 RID: 1297
		// (get) Token: 0x06001550 RID: 5456 RVA: 0x001ED964 File Offset: 0x001EBB64
		// (set) Token: 0x06001551 RID: 5457 RVA: 0x0000701B File Offset: 0x0000521B
		public byte[] KhiCong_byte
		{
			get
			{
				return this._KhiCong_byte;
			}
			set
			{
				this._KhiCong_byte = value;
			}
		}

		// Token: 0x17000512 RID: 1298
		// (get) Token: 0x06001552 RID: 5458 RVA: 0x001ED97C File Offset: 0x001EBB7C
		// (set) Token: 0x06001553 RID: 5459 RVA: 0x00007025 File Offset: 0x00005225
		public int KhiCong_SoLuong
		{
			get
			{
				return (int)Buffer.ToInt16(this.KhiCong_byte, 0);
			}
			set
			{
				Buffer.BlockCopy(Buffer.GetBytes(value), 0, this.KhiCong_byte, 0, 2);
			}
		}

		// Token: 0x06001554 RID: 5460 RVA: 0x0000344D File Offset: 0x0000164D
		public X_Khi_Cong_Loai()
		{
		}

		// Token: 0x06001555 RID: 5461 RVA: 0x0000703D File Offset: 0x0000523D
		public X_Khi_Cong_Loai(byte[] byte_0)
		{
			this.KhiCong_byte = byte_0;
		}

		// Token: 0x0400114D RID: 4429
		private byte[] _KhiCong_byte;

		// Token: 0x0400114E RID: 4430
		public int KhiCongID;
	}
}
