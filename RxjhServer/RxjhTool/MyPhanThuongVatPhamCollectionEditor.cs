using System;
using System.ComponentModel.Design;

namespace RxjhTool
{
	// Token: 0x02000027 RID: 39
	public class MyPhanThuongVatPhamCollectionEditor : CollectionEditor
	{
		// Token: 0x0600018B RID: 395 RVA: 0x00002CC5 File Offset: 0x00000EC5
		public MyPhanThuongVatPhamCollectionEditor(Type type_0)
			: base(type_0)
		{
		}

		// Token: 0x0600018C RID: 396 RVA: 0x0000C9F8 File Offset: 0x0000ABF8
		protected override string GetDisplayText(object value)
		{
			bool flag = !(value is GClass22);
			string text;
			if (flag)
			{
				text = value.ToString();
			}
			else
			{
				GClass22 gclass = (GClass22)value;
				text = gclass.VatPham_ID.ToString() + " SoLuong " + gclass.VatPhamSoLuong.ToString();
			}
			return text;
		}
	}
}
