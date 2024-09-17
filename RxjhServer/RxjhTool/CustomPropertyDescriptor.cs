using System;
using System.ComponentModel;

namespace RxjhTool
{
	// Token: 0x02000020 RID: 32
	public class CustomPropertyDescriptor : PropertyDescriptor
	{
		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000169 RID: 361 RVA: 0x0000C6D0 File Offset: 0x0000A8D0
		public override Type ComponentType
		{
			get
			{
				return this.customProperty_0.GetType();
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600016A RID: 362 RVA: 0x0000C6F0 File Offset: 0x0000A8F0
		public override bool IsReadOnly
		{
			get
			{
				return this.customProperty_0.IsReadOnly;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x0600016B RID: 363 RVA: 0x0000C710 File Offset: 0x0000A910
		public override Type PropertyType
		{
			get
			{
				return this.customProperty_0.ValueType;
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600016C RID: 364 RVA: 0x0000C730 File Offset: 0x0000A930
		public override string Description
		{
			get
			{
				return this.customProperty_0.Description;
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600016D RID: 365 RVA: 0x0000C750 File Offset: 0x0000A950
		public override string Category
		{
			get
			{
				return this.customProperty_0.Category;
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600016E RID: 366 RVA: 0x0000C770 File Offset: 0x0000A970
		public override string DisplayName
		{
			get
			{
				return this.customProperty_0.Name;
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600016F RID: 367 RVA: 0x0000C790 File Offset: 0x0000A990
		public override bool IsBrowsable
		{
			get
			{
				return this.customProperty_0.IsBrowsable;
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000170 RID: 368 RVA: 0x0000C7B0 File Offset: 0x0000A9B0
		public object CustomProperty
		{
			get
			{
				return this.customProperty_0;
			}
		}

		// Token: 0x06000171 RID: 369 RVA: 0x00002C5C File Offset: 0x00000E5C
		public CustomPropertyDescriptor(CustomProperty customProperty_1, Attribute[] attribute_0)
			: base(customProperty_1.Name, attribute_0)
		{
			this.customProperty_0 = customProperty_1;
		}

		// Token: 0x06000172 RID: 370 RVA: 0x0000C7C8 File Offset: 0x0000A9C8
		public override bool CanResetValue(object component)
		{
			return this.customProperty_0.DefaultValue != null;
		}

		// Token: 0x06000173 RID: 371 RVA: 0x0000C7E8 File Offset: 0x0000A9E8
		public override object GetValue(object component)
		{
			return this.customProperty_0.Value;
		}

		// Token: 0x06000174 RID: 372 RVA: 0x00002C74 File Offset: 0x00000E74
		public override void ResetValue(object component)
		{
			this.customProperty_0.ResetValue();
		}

		// Token: 0x06000175 RID: 373 RVA: 0x00002C83 File Offset: 0x00000E83
		public override void SetValue(object component, object value)
		{
			this.customProperty_0.Value = value;
		}

		// Token: 0x06000176 RID: 374 RVA: 0x0000C808 File Offset: 0x0000AA08
		public override bool ShouldSerializeValue(object component)
		{
			return true;
		}

		// Token: 0x04000029 RID: 41
		private CustomProperty customProperty_0;
	}
}
