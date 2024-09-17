using System;
using System.Reflection.Emit;

namespace loader
{
	// Token: 0x02000186 RID: 390
	public class GClass4 : GClass1
	{
		// Token: 0x17000845 RID: 2117
		// (get) Token: 0x06001E73 RID: 7795 RVA: 0x00223744 File Offset: 0x00221944
		public sbyte Delta
		{
			get
			{
				return this.sbyte_0;
			}
		}

		// Token: 0x17000846 RID: 2118
		// (get) Token: 0x06001E74 RID: 7796 RVA: 0x0022375C File Offset: 0x0022195C
		public int TargetOffset
		{
			get
			{
				return this.int_0 + (int)this.sbyte_0 + 1 + 1;
			}
		}

		// Token: 0x06001E75 RID: 7797 RVA: 0x00009A56 File Offset: 0x00007C56
		internal GClass4(int int_1, OpCode opCode_1, sbyte sbyte_1)
			: base(int_1, opCode_1)
		{
			this.sbyte_0 = sbyte_1;
		}

		// Token: 0x06001E76 RID: 7798 RVA: 0x00009A69 File Offset: 0x00007C69
		public override void Accept(GClass0 gclass0_0)
		{
			gclass0_0.VisitShortInlineBrTargetInstruction(this);
		}

		// Token: 0x040015E3 RID: 5603
		private sbyte sbyte_0;
	}
}
