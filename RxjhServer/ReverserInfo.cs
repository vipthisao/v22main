using System;

namespace RxjhServer
{
	// Token: 0x020000AD RID: 173
	public struct ReverserInfo
	{
		// Token: 0x04000A9C RID: 2716
		public string name;

		// Token: 0x04000A9D RID: 2717
		public ReverserInfo.Direction direction;

		// Token: 0x04000A9E RID: 2718
		public ReverserInfo.Target target;

		// Token: 0x020000AE RID: 174
		public enum Direction
		{
			// Token: 0x04000AA0 RID: 2720
			ASC,
			// Token: 0x04000AA1 RID: 2721
			DESC
		}

		// Token: 0x020000AF RID: 175
		public enum Target
		{
			// Token: 0x04000AA3 RID: 2723
			CUSTOMER,
			// Token: 0x04000AA4 RID: 2724
			FORM,
			// Token: 0x04000AA5 RID: 2725
			FIELD,
			// Token: 0x04000AA6 RID: 2726
			SERVER
		}
	}
}
