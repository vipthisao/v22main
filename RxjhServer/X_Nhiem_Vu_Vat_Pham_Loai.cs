using System;

namespace RxjhServer
{
	// Token: 0x0200011A RID: 282
	public class X_Nhiem_Vu_Vat_Pham_Loai
	{
		// Token: 0x1700067C RID: 1660
		// (get) Token: 0x06001851 RID: 6225 RVA: 0x001F1E64 File Offset: 0x001F0064
		// (set) Token: 0x06001852 RID: 6226 RVA: 0x00007E84 File Offset: 0x00006084
		public int VatPham_ID
		{
			get
			{
				byte[] array = new byte[4];
				Buffer.BlockCopy(this.VatPham_byte, 0, array, 0, 4);
				return Buffer.ToInt32(array, 0);
			}
			set
			{
				Buffer.BlockCopy(Buffer.GetBytes(value), 0, this.VatPham_byte, 0, 4);
			}
		}

		// Token: 0x1700067D RID: 1661
		// (get) Token: 0x06001853 RID: 6227 RVA: 0x001F1E94 File Offset: 0x001F0094
		// (set) Token: 0x06001854 RID: 6228 RVA: 0x00007E9C File Offset: 0x0000609C
		public int VatPhamSoLuong
		{
			get
			{
				byte[] array = new byte[4];
				Buffer.BlockCopy(this.VatPham_byte, 4, array, 0, 4);
				return Buffer.ToInt32(array, 0);
			}
			set
			{
				Buffer.BlockCopy(Buffer.GetBytes(value), 0, this.VatPham_byte, 4, 4);
			}
		}

		// Token: 0x06001855 RID: 6229 RVA: 0x00007EB4 File Offset: 0x000060B4
		public X_Nhiem_Vu_Vat_Pham_Loai(byte[] byte_0)
		{
			this.VatPham_byte = byte_0;
		}

		// Token: 0x040012D9 RID: 4825
		public byte[] VatPham_byte;
	}
}
