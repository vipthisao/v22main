using System;
using System.Reflection.Emit;

namespace loader
{
	// Token: 0x0200016C RID: 364
	public class GClass10 : GClass1
	{
		// Token: 0x17000834 RID: 2100
		// (get) Token: 0x06001DE4 RID: 7652 RVA: 0x00220DA0 File Offset: 0x0021EFA0
		public float Single
		{
			get
			{
				return this.float_0;
			}
		}

		// Token: 0x06001DE5 RID: 7653 RVA: 0x00009835 File Offset: 0x00007A35
		internal GClass10(int int_1, OpCode opCode_1, float float_1)
			: base(int_1, opCode_1)
		{
			this.float_0 = float_1;
		}

		// Token: 0x06001DE6 RID: 7654 RVA: 0x00009848 File Offset: 0x00007A48
		public override void Accept(GClass0 gclass0_0)
		{
			gclass0_0.VisitShortInlineRInstruction(this);
		}

		// Token: 0x04001593 RID: 5523
		private float float_0;
	}
}
