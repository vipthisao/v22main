using System;
using System.Reflection.Emit;

namespace loader
{
	// Token: 0x0200017D RID: 381
	public class GClass2 : GClass1
	{
		// Token: 0x06001E31 RID: 7729 RVA: 0x000099A3 File Offset: 0x00007BA3
		internal GClass2(int int_1, OpCode opCode_1)
			: base(int_1, opCode_1)
		{
		}

		// Token: 0x06001E32 RID: 7730 RVA: 0x000099AF File Offset: 0x00007BAF
		public override void Accept(GClass0 gclass0_0)
		{
			gclass0_0.VisitInlineNoneInstruction(this);
		}
	}
}
