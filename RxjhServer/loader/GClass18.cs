using System;
using System.Reflection.Emit;

namespace loader
{
	// Token: 0x02000174 RID: 372
	public class GClass18 : GClass1
	{
		// Token: 0x17000842 RID: 2114
		// (get) Token: 0x06001E02 RID: 7682 RVA: 0x00220FE0 File Offset: 0x0021F1E0
		public byte Ordinal
		{
			get
			{
				return this.byte_0;
			}
		}

		// Token: 0x06001E03 RID: 7683 RVA: 0x00009955 File Offset: 0x00007B55
		internal GClass18(int int_1, OpCode opCode_1, byte byte_1)
			: base(int_1, opCode_1)
		{
			this.byte_0 = byte_1;
		}

		// Token: 0x06001E04 RID: 7684 RVA: 0x00009968 File Offset: 0x00007B68
		public override void Accept(GClass0 gclass0_0)
		{
			gclass0_0.VisitShortInlineVarInstruction(this);
		}

		// Token: 0x040015A7 RID: 5543
		private byte byte_0;
	}
}
