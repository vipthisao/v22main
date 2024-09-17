using System;
using System.ComponentModel;
using System.Globalization;

namespace RxjhTool
{
	// Token: 0x0200002B RID: 43
	public class SpellingOptionsConverter : ExpandableObjectConverter
	{
		// Token: 0x060001C8 RID: 456 RVA: 0x0000CE78 File Offset: 0x0000B078
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(GClass24) || base.CanConvertTo(context, destinationType);
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x0000CEA4 File Offset: 0x0000B0A4
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			bool flag = destinationType == typeof(string) && value is GClass24;
			object obj;
			if (flag)
			{
				GClass24 gclass = (GClass24)value;
				obj = string.Concat(new object[] { "MAP_ID:", gclass.BanDoId, "，ToaDoX: ", gclass.ToaDoX, "，ToaDoY: ", gclass.ToaDoY });
			}
			else
			{
				obj = base.ConvertTo(context, culture, value, destinationType);
			}
			return obj;
		}

		// Token: 0x060001CA RID: 458 RVA: 0x0000CF3C File Offset: 0x0000B13C
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
		}

		// Token: 0x060001CB RID: 459 RVA: 0x0000CF68 File Offset: 0x0000B168
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			bool flag = value is string;
			if (flag)
			{
				try
				{
					string text = (string)value;
					int num = text.IndexOf(':');
					int num2 = text.IndexOf(',');
					bool flag2 = num != -1 && num2 != -1;
					if (flag2)
					{
						text.Substring(num + 1, num2 - num - 1);
						int num3 = text.IndexOf(':', num2 + 1);
						int num4 = text.IndexOf(',', num2 + 1);
						text.Substring(num3 + 1, num4 - num3 - 1);
						int num5 = text.IndexOf(':', num4 + 1);
						text.Substring(num5 + 1);
						return new GClass24();
					}
				}
				catch
				{
					throw new ArgumentException("无法将“" + (string)value + "”ChuyenChuc换为 SpellingOptions LoaiHinh");
				}
			}
			return base.ConvertFrom(context, culture, value);
		}
	}
}
