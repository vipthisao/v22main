using System;
using System.ComponentModel.Design;

namespace RxjhTool
{
	// Token: 0x02000026 RID: 38
	public class MyNhiemVu_GiaiDoanCollectionEditor : CollectionEditor
	{
		// Token: 0x06000189 RID: 393 RVA: 0x00002CC5 File Offset: 0x00000EC5
		public MyNhiemVu_GiaiDoanCollectionEditor(Type type_0)
			: base(type_0)
		{
		}

		// Token: 0x0600018A RID: 394 RVA: 0x0000C9BC File Offset: 0x0000ABBC
		protected override string GetDisplayText(object value)
		{
			bool flag = value is NhiemVu_GiaiDoanClass;
			string text;
			if (flag)
			{
				text = ((NhiemVu_GiaiDoanClass)value).NhiemVu_GiaiDoanNoiDung;
			}
			else
			{
				text = value.ToString();
			}
			return text;
		}
	}
}
