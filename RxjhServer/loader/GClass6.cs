using System;
using System.Reflection.Emit;

namespace loader
{
	// Token: 0x02000188 RID: 392
	public class GClass6 : GClass1
	{
		// Token: 0x17000849 RID: 2121
		// (get) Token: 0x06001E7B RID: 7803 RVA: 0x00223818 File Offset: 0x00221A18
		public int Int32
		{
			get
			{
				return this.int_1;
			}
		}

		// Token: 0x06001E7C RID: 7804 RVA: 0x00009A92 File Offset: 0x00007C92
		internal GClass6(int int_2, OpCode opCode_1, int int_3)
			: base(int_2, opCode_1)
		{
			this.int_1 = int_3;
		}

		// Token: 0x06001E7D RID: 7805 RVA: 0x00009AA5 File Offset: 0x00007CA5
		public override void Accept(GClass0 gclass0_0)
		{
			gclass0_0.VisitInlineIInstruction(this);
		}

		// Token: 0x040015E6 RID: 5606
		private int int_1;
	}
}
