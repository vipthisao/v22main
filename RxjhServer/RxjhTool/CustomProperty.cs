using System;
using System.Reflection;

namespace RxjhTool
{
	// Token: 0x0200001E RID: 30
	public class CustomProperty
	{
		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600013A RID: 314 RVA: 0x0000C0E0 File Offset: 0x0000A2E0
		// (set) Token: 0x0600013B RID: 315 RVA: 0x0000C0F8 File Offset: 0x0000A2F8
		public string Name
		{
			get
			{
				return this.string_0;
			}
			set
			{
				this.string_0 = value;
				bool flag = this.PropertyNames == null;
				if (flag)
				{
					this.PropertyNames = new string[] { this.string_0 };
				}
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600013C RID: 316 RVA: 0x00002B84 File Offset: 0x00000D84
		// (set) Token: 0x0600013D RID: 317 RVA: 0x00002B8C File Offset: 0x00000D8C
		public string[] PropertyNames { get; set; }

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600013E RID: 318 RVA: 0x00002B95 File Offset: 0x00000D95
		// (set) Token: 0x0600013F RID: 319 RVA: 0x00002B9D File Offset: 0x00000D9D
		public Type ValueType { get; set; }

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000140 RID: 320 RVA: 0x0000C134 File Offset: 0x0000A334
		// (set) Token: 0x06000141 RID: 321 RVA: 0x0000C14C File Offset: 0x0000A34C
		public object DefaultValue
		{
			get
			{
				return this._defaultValue;
			}
			set
			{
				this._defaultValue = value;
				bool flag = this._defaultValue != null;
				if (flag)
				{
					bool flag2 = this._value == null;
					if (flag2)
					{
						this._value = this._defaultValue;
					}
					bool flag3 = this.ValueType == null;
					if (flag3)
					{
						this.ValueType = this._defaultValue.GetType();
					}
				}
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000142 RID: 322 RVA: 0x0000C1AC File Offset: 0x0000A3AC
		// (set) Token: 0x06000143 RID: 323 RVA: 0x00002BA6 File Offset: 0x00000DA6
		public object Value
		{
			get
			{
				return this._value;
			}
			set
			{
				this._value = value;
				this.method_1();
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000144 RID: 324 RVA: 0x00002BB7 File Offset: 0x00000DB7
		// (set) Token: 0x06000145 RID: 325 RVA: 0x00002BBF File Offset: 0x00000DBF
		public bool IsReadOnly { get; set; }

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000146 RID: 326 RVA: 0x00002BC8 File Offset: 0x00000DC8
		// (set) Token: 0x06000147 RID: 327 RVA: 0x00002BD0 File Offset: 0x00000DD0
		public string Description { get; set; }

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000148 RID: 328 RVA: 0x00002BD9 File Offset: 0x00000DD9
		// (set) Token: 0x06000149 RID: 329 RVA: 0x00002BE1 File Offset: 0x00000DE1
		public string Category { get; set; }

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600014A RID: 330 RVA: 0x00002BEA File Offset: 0x00000DEA
		// (set) Token: 0x0600014B RID: 331 RVA: 0x00002BF2 File Offset: 0x00000DF2
		public bool IsBrowsable { get; set; }

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600014C RID: 332 RVA: 0x0000C1C4 File Offset: 0x0000A3C4
		// (set) Token: 0x0600014D RID: 333 RVA: 0x00002BFB File Offset: 0x00000DFB
		public object ObjectSource
		{
			get
			{
				return this.object_0;
			}
			set
			{
				this.object_0 = value;
				this.method_0();
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600014E RID: 334 RVA: 0x00002C0C File Offset: 0x00000E0C
		// (set) Token: 0x0600014F RID: 335 RVA: 0x00002C14 File Offset: 0x00000E14
		public Type EditorType { get; set; }

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000150 RID: 336 RVA: 0x00002C1D File Offset: 0x00000E1D
		// (set) Token: 0x06000151 RID: 337 RVA: 0x00002C25 File Offset: 0x00000E25
		public bool ConverterType { get; set; }

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000152 RID: 338 RVA: 0x0000C1DC File Offset: 0x0000A3DC
		protected PropertyInfo[] PropertyInfos
		{
			get
			{
				bool flag = this._propertyInfos == null;
				if (flag)
				{
					Type type = this.ObjectSource.GetType();
					this._propertyInfos = new PropertyInfo[this.PropertyNames.Length];
					for (int i = 0; i < this.PropertyNames.Length; i++)
					{
						this._propertyInfos[i] = type.GetProperty(this.PropertyNames[i]);
					}
				}
				return this._propertyInfos;
			}
		}

		// Token: 0x06000153 RID: 339 RVA: 0x00002C2E File Offset: 0x00000E2E
		public CustomProperty()
		{
		}

		// Token: 0x06000154 RID: 340 RVA: 0x0000C254 File Offset: 0x0000A454
		public CustomProperty(string string_4, string string_5, bool bool_3, string string_6, string string_7, object object_0)
			: this(string_4, new string[] { string_5 }, null, null, null, (bool_3 ? 1 : 0) != 0, true, string_6, string_7, object_0, null, false)
		{
		}

		// Token: 0x06000155 RID: 341 RVA: 0x0000C28C File Offset: 0x0000A48C
		public CustomProperty(string string_4, string string_5, bool bool_3, string string_6, string string_7, object object_0, bool bool_4)
			: this(string_4, new string[] { string_5 }, null, null, null, (bool_3 ? 1 : 0) != 0, true, string_6, string_7, object_0, null, (bool_4 ? 1 : 0) != 0)
		{
		}

		// Token: 0x06000156 RID: 342 RVA: 0x0000C2CC File Offset: 0x0000A4CC
		public CustomProperty(string string_4, string string_5, bool bool_3, string string_6, string string_7, object object_0, Type type_2)
			: this(string_4, new string[] { string_5 }, null, null, null, (bool_3 ? 1 : 0) != 0, true, string_6, string_7, object_0, type_2, false)
		{
		}

		// Token: 0x06000157 RID: 343 RVA: 0x0000C304 File Offset: 0x0000A504
		public CustomProperty(string string_4, string string_5, bool bool_3, string string_6, string string_7, object object_0, Type type_2, bool bool_4)
			: this(string_4, new string[] { string_5 }, null, null, null, (bool_3 ? 1 : 0) != 0, true, string_6, string_7, object_0, type_2, (bool_4 ? 1 : 0) != 0)
		{
		}

		// Token: 0x06000158 RID: 344 RVA: 0x0000C348 File Offset: 0x0000A548
		public CustomProperty(string string_4, string[] string_5, Type type_2, object object_0, object object_1, bool bool_3, bool bool_4, string string_6, string string_7, object object_2, Type type_3, bool bool_5)
		{
			this.Name = string_4;
			this.PropertyNames = string_5;
			this.ValueType = type_2;
			this._defaultValue = object_0;
			this._value = object_1;
			this.IsReadOnly = bool_3;
			this.IsBrowsable = bool_4;
			this.Category = string_6;
			this.Description = string_7;
			this.ObjectSource = object_2;
			this.EditorType = type_3;
			this.ConverterType = bool_5;
		}

		// Token: 0x06000159 RID: 345 RVA: 0x0000C3D0 File Offset: 0x0000A5D0
		protected void method_0()
		{
			bool flag = this.PropertyInfos.Length != 0;
			if (flag)
			{
				object value = this.PropertyInfos[0].GetValue(this.object_0, null);
				bool flag2 = this._defaultValue == null;
				if (flag2)
				{
					this.DefaultValue = value;
				}
				this._value = value;
			}
		}

		// Token: 0x0600015A RID: 346 RVA: 0x0000C424 File Offset: 0x0000A624
		protected void method_1()
		{
			bool flag = this.object_0 != null;
			if (flag)
			{
				PropertyInfo[] propertyInfos = this.PropertyInfos;
				for (int i = 0; i < propertyInfos.Length; i++)
				{
					propertyInfos[i].SetValue(this.object_0, this._value, null);
				}
			}
		}

		// Token: 0x0600015B RID: 347 RVA: 0x00002C43 File Offset: 0x00000E43
		public void ResetValue()
		{
			this.Value = this.DefaultValue;
		}

		// Token: 0x04000024 RID: 36
		private string string_0 = string.Empty;

		// Token: 0x04000025 RID: 37
		private object _defaultValue;

		// Token: 0x04000026 RID: 38
		private object _value;

		// Token: 0x04000027 RID: 39
		private object object_0;

		// Token: 0x04000028 RID: 40
		private PropertyInfo[] _propertyInfos;
	}
}
