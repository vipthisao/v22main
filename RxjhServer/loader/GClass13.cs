using System;
using System.Reflection.Emit;

namespace loader
{
	// Token: 0x0200016F RID: 367
	public class GClass13 : GClass1
	{
		// Token: 0x17000839 RID: 2105
		// (get) Token: 0x06001DEF RID: 7663 RVA: 0x00220E68 File Offset: 0x0021F068
		public Type Type
		{
			get
			{
				bool flag = this.type_0 == null;
				if (flag)
				{
					this.type_0 = this.ginterface2_0.AsType(this.int_1);
				}
				return this.type_0;
			}
		}

		// Token: 0x1700083A RID: 2106
		// (get) Token: 0x06001DF0 RID: 7664 RVA: 0x00220EA8 File Offset: 0x0021F0A8
		public int Token
		{
			get
			{
				return this.int_1;
			}
		}

		// Token: 0x06001DF1 RID: 7665 RVA: 0x0000989F File Offset: 0x00007A9F
		internal GClass13(int int_2, OpCode opCode_1, int int_3, GInterface2 ginterface2_1)
			: base(int_2, opCode_1)
		{
			this.ginterface2_0 = ginterface2_1;
			this.int_1 = int_3;
		}

		// Token: 0x06001DF2 RID: 7666 RVA: 0x000098BA File Offset: 0x00007ABA
		public override void Accept(GClass0 gclass0_0)
		{
			gclass0_0.VisitInlineTypeInstruction(this);
		}

		// Token: 0x0400159A RID: 5530
		private GInterface2 ginterface2_0;

		// Token: 0x0400159B RID: 5531
		private int int_1;

		// Token: 0x0400159C RID: 5532
		private Type type_0;
	}
}
