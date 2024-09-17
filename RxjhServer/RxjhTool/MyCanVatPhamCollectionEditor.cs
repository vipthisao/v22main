using System;
using System.ComponentModel.Design;

namespace RxjhTool
{
	// Token: 0x02000025 RID: 37
	public class MyCanVatPhamCollectionEditor : CollectionEditor
	{
		// Token: 0x06000187 RID: 391 RVA: 0x00002CC5 File Offset: 0x00000EC5
		public MyCanVatPhamCollectionEditor(Type type_0)
			: base(type_0)
		{
		}

		// Token: 0x06000188 RID: 392 RVA: 0x0000C95C File Offset: 0x0000AB5C
		protected override string GetDisplayText(object value)
		{
			bool flag = !(value is NhiemVu_YeuCaiVatPhamCLass);
			string text;
			if (flag)
			{
				text = value.ToString();
			}
			else
			{
				NhiemVu_YeuCaiVatPhamCLass nhiemVu_YeuCaiVatPhamCLass = (NhiemVu_YeuCaiVatPhamCLass)value;
				text = nhiemVu_YeuCaiVatPhamCLass.VatPham_ID.ToString() + " SoLuong " + nhiemVu_YeuCaiVatPhamCLass.VatPhamSoLuong.ToString();
			}
			return text;
		}
	}
}
