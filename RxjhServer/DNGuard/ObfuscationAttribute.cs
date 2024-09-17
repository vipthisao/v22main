using System;

namespace DNGuard
{
	// Token: 0x02000196 RID: 406
	public sealed class ObfuscationAttribute : Attribute
	{
		// Token: 0x1700084F RID: 2127
		// (get) Token: 0x06001EB6 RID: 7862 RVA: 0x00224130 File Offset: 0x00222330
		// (set) Token: 0x06001EB7 RID: 7863 RVA: 0x00009B4B File Offset: 0x00007D4B
		public bool ApplyToMembers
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

		// Token: 0x17000850 RID: 2128
		// (get) Token: 0x06001EB8 RID: 7864 RVA: 0x00224148 File Offset: 0x00222348
		// (set) Token: 0x06001EB9 RID: 7865 RVA: 0x00009B55 File Offset: 0x00007D55
		public bool Exclude
		{
			get
			{
				return this.bool_1;
			}
			set
			{
				this.bool_1 = value;
			}
		}

		// Token: 0x17000851 RID: 2129
		// (get) Token: 0x06001EBA RID: 7866 RVA: 0x00224160 File Offset: 0x00222360
		// (set) Token: 0x06001EBB RID: 7867 RVA: 0x00009B5F File Offset: 0x00007D5F
		public string Feature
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

		// Token: 0x17000852 RID: 2130
		// (get) Token: 0x06001EBC RID: 7868 RVA: 0x00224178 File Offset: 0x00222378
		// (set) Token: 0x06001EBD RID: 7869 RVA: 0x00009B69 File Offset: 0x00007D69
		public bool StripAfterObfuscation
		{
			get
			{
				return this.bool_2;
			}
			set
			{
				this.bool_2 = value;
			}
		}

		// Token: 0x04001607 RID: 5639
		private bool bool_0 = true;

		// Token: 0x04001608 RID: 5640
		private bool bool_1 = true;

		// Token: 0x04001609 RID: 5641
		private string string_0 = "all";

		// Token: 0x0400160A RID: 5642
		private bool bool_2 = true;
	}
}
