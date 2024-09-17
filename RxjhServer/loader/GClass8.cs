using System;
using System.Reflection.Emit;

namespace loader
{
	// Token: 0x0200018A RID: 394
	public class GClass8 : GClass1
	{
		// Token: 0x1700084B RID: 2123
		// (get) Token: 0x06001E81 RID: 7809 RVA: 0x00223848 File Offset: 0x00221A48
		public byte Byte
		{
			get
			{
				return this.byte_0;
			}
		}

		// Token: 0x06001E82 RID: 7810 RVA: 0x00009ACE File Offset: 0x00007CCE
		internal GClass8(int int_1, OpCode opCode_1, byte byte_1)
			: base(int_1, opCode_1)
		{
			this.byte_0 = byte_1;
		}

		// Token: 0x06001E83 RID: 7811 RVA: 0x00009AE1 File Offset: 0x00007CE1
		public override void Accept(GClass0 gclass0_0)
		{
			gclass0_0.VisitShortInlineIInstruction(this);
		}

		// Token: 0x040015E8 RID: 5608
		private byte byte_0;
	}
}
