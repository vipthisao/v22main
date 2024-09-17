using System;
using System.Reflection;
using System.Reflection.Emit;

namespace loader
{
	// Token: 0x0200016E RID: 366
	public class GClass12 : GClass1
	{
		// Token: 0x17000837 RID: 2103
		// (get) Token: 0x06001DEB RID: 7659 RVA: 0x00220E10 File Offset: 0x0021F010
		public MethodBase Method
		{
			get
			{
				bool flag = this.methodBase_0 == null;
				if (flag)
				{
					this.methodBase_0 = this.ginterface2_0.AsMethod(this.int_1);
				}
				return this.methodBase_0;
			}
		}

		// Token: 0x17000838 RID: 2104
		// (get) Token: 0x06001DEC RID: 7660 RVA: 0x00220E50 File Offset: 0x0021F050
		public int Token
		{
			get
			{
				return this.int_1;
			}
		}

		// Token: 0x06001DED RID: 7661 RVA: 0x00009879 File Offset: 0x00007A79
		internal GClass12(int int_2, OpCode opCode_1, int int_3, GInterface2 ginterface2_1)
			: base(int_2, opCode_1)
		{
			this.ginterface2_0 = ginterface2_1;
			this.int_1 = int_3;
		}

		// Token: 0x06001DEE RID: 7662 RVA: 0x00009894 File Offset: 0x00007A94
		public override void Accept(GClass0 gclass0_0)
		{
			gclass0_0.VisitInlineMethodInstruction(this);
		}

		// Token: 0x04001597 RID: 5527
		private GInterface2 ginterface2_0;

		// Token: 0x04001598 RID: 5528
		private int int_1;

		// Token: 0x04001599 RID: 5529
		private MethodBase methodBase_0;
	}
}
