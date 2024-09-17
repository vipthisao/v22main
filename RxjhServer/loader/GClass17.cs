using System;
using System.Reflection.Emit;

namespace loader
{
	// Token: 0x02000173 RID: 371
	public class GClass17 : GClass1
	{
		// Token: 0x17000841 RID: 2113
		// (get) Token: 0x06001DFF RID: 7679 RVA: 0x00220FC8 File Offset: 0x0021F1C8
		public ushort Ordinal
		{
			get
			{
				return this.ushort_0;
			}
		}

		// Token: 0x06001E00 RID: 7680 RVA: 0x00009937 File Offset: 0x00007B37
		internal GClass17(int int_1, OpCode opCode_1, ushort ushort_1)
			: base(int_1, opCode_1)
		{
			this.ushort_0 = ushort_1;
		}

		// Token: 0x06001E01 RID: 7681 RVA: 0x0000994A File Offset: 0x00007B4A
		public override void Accept(GClass0 gclass0_0)
		{
			gclass0_0.VisitInlineVarInstruction(this);
		}

		// Token: 0x040015A6 RID: 5542
		private ushort ushort_0;
	}
}
