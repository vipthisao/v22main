using System;

namespace RxjhServer
{
	// Token: 0x02000120 RID: 288
	public class X_Thang_Thien_Khi_Cong_Loai
	{
		// Token: 0x1700068F RID: 1679
		// (get) Token: 0x0600187D RID: 6269 RVA: 0x001F205C File Offset: 0x001F025C
		// (set) Token: 0x0600187E RID: 6270 RVA: 0x00007F9A File Offset: 0x0000619A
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

		// Token: 0x17000690 RID: 1680
		// (get) Token: 0x0600187F RID: 6271 RVA: 0x001F2074 File Offset: 0x001F0274
		// (set) Token: 0x06001880 RID: 6272 RVA: 0x00007FA4 File Offset: 0x000061A4
		public int KhiCongID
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

		// Token: 0x17000691 RID: 1681
		// (get) Token: 0x06001881 RID: 6273 RVA: 0x001F2094 File Offset: 0x001F0294
		// (set) Token: 0x06001882 RID: 6274 RVA: 0x00007FBC File Offset: 0x000061BC
		public int KhiCong_SoLuong
		{
			get
			{
				return (int)Buffer.ToInt16(this.KhiCong_byte, 2);
			}
			set
			{
				Buffer.BlockCopy(Buffer.GetBytes(value), 0, this.KhiCong_byte, 2, 2);
			}
		}

		// Token: 0x06001883 RID: 6275 RVA: 0x00007FD4 File Offset: 0x000061D4
		public X_Thang_Thien_Khi_Cong_Loai()
		{
			this.KhiCong_byte = new byte[4];
		}

		// Token: 0x06001884 RID: 6276 RVA: 0x00007FEB File Offset: 0x000061EB
		public X_Thang_Thien_Khi_Cong_Loai(byte[] byte_0)
		{
			this.KhiCong_byte = byte_0;
		}

		// Token: 0x04001311 RID: 4881
		private byte[] _KhiCong_byte;
	}
}
