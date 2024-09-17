using System;
using System.ComponentModel;

namespace RxjhTool
{
	// Token: 0x0200001D RID: 29
	[DefaultProperty("Name")]
	public class Customer
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x0600012B RID: 299 RVA: 0x0000C038 File Offset: 0x0000A238
		// (set) Token: 0x0600012C RID: 300 RVA: 0x00002B3E File Offset: 0x00000D3E
		[Description("Name of the customer")]
		[Category("ID Settings")]
		public string Name
		{
			get
			{
				return this.string_0;
			}
			set
			{
				this.string_0 = value;
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600012D RID: 301 RVA: 0x0000C050 File Offset: 0x0000A250
		// (set) Token: 0x0600012E RID: 302 RVA: 0x00002B48 File Offset: 0x00000D48
		[Category("ID Settings")]
		[Description("Social Security Number of the customer")]
		public string SSN
		{
			get
			{
				return this.string_1;
			}
			set
			{
				this.string_1 = value;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600012F RID: 303 RVA: 0x0000C068 File Offset: 0x0000A268
		// (set) Token: 0x06000130 RID: 304 RVA: 0x00002B52 File Offset: 0x00000D52
		[Description("Address of the customer")]
		[Category("ID Settings")]
		public string Address
		{
			get
			{
				return this.string_2;
			}
			set
			{
				this.string_2 = value;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000131 RID: 305 RVA: 0x0000C080 File Offset: 0x0000A280
		// (set) Token: 0x06000132 RID: 306 RVA: 0x00002B5C File Offset: 0x00000D5C
		[Category("ID Settings")]
		[Description("Date of Birth of the Customer (optional)")]
		public DateTime DateOfBirth
		{
			get
			{
				return this.dateTime_0;
			}
			set
			{
				this.dateTime_0 = value;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000133 RID: 307 RVA: 0x0000C098 File Offset: 0x0000A298
		// (set) Token: 0x06000134 RID: 308 RVA: 0x00002B66 File Offset: 0x00000D66
		[Category("ID Settings")]
		[Description("Age of the customer")]
		public int Age
		{
			get
			{
				return this.int_0;
			}
			set
			{
				this.int_0 = value;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000135 RID: 309 RVA: 0x0000C0B0 File Offset: 0x0000A2B0
		// (set) Token: 0x06000136 RID: 310 RVA: 0x00002B70 File Offset: 0x00000D70
		[Description("If the customer has bought more than 10 times, this is set to true")]
		[Category("Marketting Settings")]
		public bool FrequentBuyer
		{
			get
			{
				return this.bool_0;
			}
			set
			{
				this.bool_0 = value;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000137 RID: 311 RVA: 0x0000C0C8 File Offset: 0x0000A2C8
		// (set) Token: 0x06000138 RID: 312 RVA: 0x00002B7A File Offset: 0x00000D7A
		[Category("Marketting Settings")]
		[Description("Most current e-mail of the customer")]
		public string Email
		{
			get
			{
				return this.string_3;
			}
			set
			{
				this.string_3 = value;
			}
		}

		// Token: 0x04000015 RID: 21
		private string string_0;

		// Token: 0x04000016 RID: 22
		private int int_0;

		// Token: 0x04000017 RID: 23
		private DateTime dateTime_0;

		// Token: 0x04000018 RID: 24
		private string string_1;

		// Token: 0x04000019 RID: 25
		private string string_2;

		// Token: 0x0400001A RID: 26
		private string string_3;

		// Token: 0x0400001B RID: 27
		private bool bool_0;
	}
}
