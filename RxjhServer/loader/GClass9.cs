using System;
using System.Reflection.Emit;

namespace loader
{
	// Token: 0x0200018B RID: 395
	public class GClass9 : GClass1
	{
		// Token: 0x1700084C RID: 2124
		// (get) Token: 0x06001E84 RID: 7812 RVA: 0x00223860 File Offset: 0x00221A60
		public double Double
		{
			get
			{
				return this.double_0;
			}
		}

		// Token: 0x06001E85 RID: 7813 RVA: 0x00009AEC File Offset: 0x00007CEC
		internal GClass9(int int_1, OpCode opCode_1, double double_1)
			: base(int_1, opCode_1)
		{
			this.double_0 = double_1;
		}

		// Token: 0x06001E86 RID: 7814 RVA: 0x00009AFF File Offset: 0x00007CFF
		public override void Accept(GClass0 gclass0_0)
		{
			gclass0_0.VisitInlineRInstruction(this);
		}

		// Token: 0x040015E9 RID: 5609
		private double double_0;
	}
}
