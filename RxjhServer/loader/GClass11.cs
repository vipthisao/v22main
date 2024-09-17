using System;
using System.Reflection;
using System.Reflection.Emit;

namespace loader
{
	// Token: 0x0200016D RID: 365
	public class GClass11 : GClass1
	{
		// Token: 0x17000835 RID: 2101
		// (get) Token: 0x06001DE7 RID: 7655 RVA: 0x00220DB8 File Offset: 0x0021EFB8
		public FieldInfo Field
		{
			get
			{
				bool flag = this.fieldInfo_0 == null;
				if (flag)
				{
					this.fieldInfo_0 = this.ginterface2_0.AsField(this.int_1);
				}
				return this.fieldInfo_0;
			}
		}

		// Token: 0x17000836 RID: 2102
		// (get) Token: 0x06001DE8 RID: 7656 RVA: 0x00220DF8 File Offset: 0x0021EFF8
		public int Token
		{
			get
			{
				return this.int_1;
			}
		}

		// Token: 0x06001DE9 RID: 7657 RVA: 0x00009853 File Offset: 0x00007A53
		internal GClass11(GInterface2 ginterface2_1, int int_2, OpCode opCode_1, int int_3)
			: base(int_2, opCode_1)
		{
			this.ginterface2_0 = ginterface2_1;
			this.int_1 = int_3;
		}

		// Token: 0x06001DEA RID: 7658 RVA: 0x0000986E File Offset: 0x00007A6E
		public override void Accept(GClass0 gclass0_0)
		{
			gclass0_0.VisitInlineFieldInstruction(this);
		}

		// Token: 0x04001594 RID: 5524
		private GInterface2 ginterface2_0;

		// Token: 0x04001595 RID: 5525
		private int int_1;

		// Token: 0x04001596 RID: 5526
		private FieldInfo fieldInfo_0;
	}
}
