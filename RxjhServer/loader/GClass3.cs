using System;
using System.Reflection.Emit;

namespace loader
{
	// Token: 0x02000185 RID: 389
	public class GClass3 : GClass1
	{
		// Token: 0x17000843 RID: 2115
		// (get) Token: 0x06001E6F RID: 7791 RVA: 0x00223708 File Offset: 0x00221908
		public int Delta
		{
			get
			{
				return this.int_1;
			}
		}

		// Token: 0x17000844 RID: 2116
		// (get) Token: 0x06001E70 RID: 7792 RVA: 0x00223720 File Offset: 0x00221920
		public int TargetOffset
		{
			get
			{
				return this.int_0 + this.int_1 + 1 + 4;
			}
		}

		// Token: 0x06001E71 RID: 7793 RVA: 0x00009A38 File Offset: 0x00007C38
		internal GClass3(int int_2, OpCode opCode_1, int int_3)
			: base(int_2, opCode_1)
		{
			this.int_1 = int_3;
		}

		// Token: 0x06001E72 RID: 7794 RVA: 0x00009A4B File Offset: 0x00007C4B
		public override void Accept(GClass0 gclass0_0)
		{
			gclass0_0.VisitInlineBrTargetInstruction(this);
		}

		// Token: 0x040015E2 RID: 5602
		private int int_1;
	}
}
