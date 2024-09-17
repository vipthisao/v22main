using System;
using System.Collections.Generic;

namespace RxjhServer
{
	// Token: 0x020000F8 RID: 248
	public class X_Che_Tac_Vat_Pham_Loai
	{
		// Token: 0x060014C7 RID: 5319 RVA: 0x001EAE84 File Offset: 0x001E9084
		public static List<int> GetCheTaoVatPhamDanhSachClass(int int_0, int int_1)
		{
			List<int> list = new List<int>();
			foreach (X_Che_Tac_Vat_Pham_Loai x_Che_Tac_Vat_Pham_Loai in World.CheTacVatPhamDanhSach.Values)
			{
				bool flag = x_Che_Tac_Vat_Pham_Loai.CheTaoLoaiHinh == int_0 && int_1 >= x_Che_Tac_Vat_Pham_Loai.CheTaoDangCap;
				if (flag)
				{
					list.Add(x_Che_Tac_Vat_Pham_Loai.VatPham_ID);
				}
			}
			return list;
		}

		// Token: 0x040010F1 RID: 4337
		public List<X_Che_Tac_Can_Vat_Pham_Loai> CanVatPham = new List<X_Che_Tac_Can_Vat_Pham_Loai>();

		// Token: 0x040010F2 RID: 4338
		public int VatPham_ID;

		// Token: 0x040010F3 RID: 4339
		public string VatPhamTen;

		// Token: 0x040010F4 RID: 4340
		public int VatPhamSoLuong;

		// Token: 0x040010F5 RID: 4341
		public int CheTaoLoaiHinh;

		// Token: 0x040010F6 RID: 4342
		public int CheTaoDangCap;
	}
}
