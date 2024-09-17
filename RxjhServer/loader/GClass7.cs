using System;
using System.Reflection.Emit;

namespace loader
{
	// Token: 0x02000189 RID: 393
	public class GClass7 : GClass1
	{
		// Token: 0x1700084A RID: 2122
		// (get) Token: 0x06001E7E RID: 7806 RVA: 0x00223830 File Offset: 0x00221A30
		public long Int64
		{
			get
			{
				return this.long_0;
			}
		}

		// Token: 0x06001E7F RID: 7807 RVA: 0x00009AB0 File Offset: 0x00007CB0
		internal GClass7(int int_1, OpCode opCode_1, long long_1)
			: base(int_1, opCode_1)
		{
			this.long_0 = long_1;
		}

		// Token: 0x06001E80 RID: 7808 RVA: 0x00009AC3 File Offset: 0x00007CC3
		public override void Accept(GClass0 gclass0_0)
		{
			gclass0_0.VisitInlineI8Instruction(this);
		}

		// Token: 0x040015E7 RID: 5607
		private long long_0;
	}
}
