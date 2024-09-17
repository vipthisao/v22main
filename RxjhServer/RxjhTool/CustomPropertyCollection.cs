using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing.Design;

namespace RxjhTool
{
	// Token: 0x0200001F RID: 31
	public class CustomPropertyCollection : List<CustomProperty>, ICustomTypeDescriptor
	{
		// Token: 0x0600015C RID: 348 RVA: 0x0000C474 File Offset: 0x0000A674
		public AttributeCollection GetAttributes()
		{
			return TypeDescriptor.GetAttributes(this, true);
		}

		// Token: 0x0600015D RID: 349 RVA: 0x0000C490 File Offset: 0x0000A690
		public string GetClassName()
		{
			return TypeDescriptor.GetClassName(this, true);
		}

		// Token: 0x0600015E RID: 350 RVA: 0x0000C4AC File Offset: 0x0000A6AC
		public string GetComponentName()
		{
			return TypeDescriptor.GetComponentName(this, true);
		}

		// Token: 0x0600015F RID: 351 RVA: 0x0000C4C8 File Offset: 0x0000A6C8
		public TypeConverter GetConverter()
		{
			return TypeDescriptor.GetConverter(this, true);
		}

		// Token: 0x06000160 RID: 352 RVA: 0x0000C4E4 File Offset: 0x0000A6E4
		public EventDescriptor GetDefaultEvent()
		{
			return TypeDescriptor.GetDefaultEvent(this, true);
		}

		// Token: 0x06000161 RID: 353 RVA: 0x0000C500 File Offset: 0x0000A700
		public PropertyDescriptor GetDefaultProperty()
		{
			return TypeDescriptor.GetDefaultProperty(this, true);
		}

		// Token: 0x06000162 RID: 354 RVA: 0x0000C51C File Offset: 0x0000A71C
		public object GetEditor(Type editorBaseType)
		{
			return TypeDescriptor.GetEditor(this, editorBaseType, true);
		}

		// Token: 0x06000163 RID: 355 RVA: 0x0000C538 File Offset: 0x0000A738
		public EventDescriptorCollection GetEvents(Attribute[] attributes)
		{
			return TypeDescriptor.GetEvents(this, attributes, true);
		}

		// Token: 0x06000164 RID: 356 RVA: 0x0000C554 File Offset: 0x0000A754
		public EventDescriptorCollection GetEvents()
		{
			return TypeDescriptor.GetEvents(this, true);
		}

		// Token: 0x06000165 RID: 357 RVA: 0x0000C570 File Offset: 0x0000A770
		public PropertyDescriptorCollection GetProperties(Attribute[] attributes)
		{
			PropertyDescriptorCollection propertyDescriptorCollection = new PropertyDescriptorCollection(null);
			PropertyDescriptorCollection propertyDescriptorCollection2;
			using (List<CustomProperty>.Enumerator enumerator = base.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					CustomProperty customProperty = enumerator.Current;
					List<Attribute> list = new List<Attribute>();
					list.Add(new CategoryAttribute(customProperty.Category));
					bool flag = !customProperty.IsBrowsable;
					if (flag)
					{
						list.Add(new BrowsableAttribute(customProperty.IsBrowsable));
					}
					bool isReadOnly = customProperty.IsReadOnly;
					if (isReadOnly)
					{
						list.Add(new ReadOnlyAttribute(customProperty.IsReadOnly));
					}
					bool flag2 = customProperty.EditorType != null;
					if (flag2)
					{
						list.Add(new EditorAttribute(customProperty.EditorType, typeof(UITypeEditor)));
					}
					bool converterType = customProperty.ConverterType;
					if (converterType)
					{
						list.Add(new TypeConverterAttribute(typeof(SpellingOptionsConverter)));
					}
					propertyDescriptorCollection.Add(new CustomPropertyDescriptor(customProperty, list.ToArray()));
				}
				propertyDescriptorCollection2 = propertyDescriptorCollection;
			}
			return propertyDescriptorCollection2;
		}

		// Token: 0x06000166 RID: 358 RVA: 0x0000C6A0 File Offset: 0x0000A8A0
		public PropertyDescriptorCollection GetProperties()
		{
			return TypeDescriptor.GetProperties(this, true);
		}

		// Token: 0x06000167 RID: 359 RVA: 0x0000C6BC File Offset: 0x0000A8BC
		public object GetPropertyOwner(PropertyDescriptor pd)
		{
			return this;
		}
	}
}
