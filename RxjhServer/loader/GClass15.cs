using System;
using System.Reflection;
using System.Reflection.Emit;

namespace loader
{
	// Token: 0x02000171 RID: 369
	public class GClass15 : GClass1
	{
		// Token: 0x1700083D RID: 2109
		// (get) Token: 0x06001DF7 RID: 7671 RVA: 0x00220F18 File Offset: 0x0021F118
		public MemberInfo Member
		{
			get
			{
				bool flag = this.memberInfo_0 == null;
				if (flag)
				{
					this.memberInfo_0 = this.ginterface2_0.AsMember(this.Token);
				}
				return this.memberInfo_0;
			}
		}

		// Token: 0x1700083E RID: 2110
		// (get) Token: 0x06001DF8 RID: 7672 RVA: 0x00220F58 File Offset: 0x0021F158
		public int Token
		{
			get
			{
				return this.int_1;
			}
		}

		// Token: 0x06001DF9 RID: 7673 RVA: 0x000098EB File Offset: 0x00007AEB
		internal GClass15(int int_2, OpCode opCode_1, int int_3, GInterface2 ginterface2_1)
			: base(int_2, opCode_1)
		{
			this.ginterface2_0 = ginterface2_1;
			this.int_1 = int_3;
		}

		// Token: 0x06001DFA RID: 7674 RVA: 0x00009906 File Offset: 0x00007B06
		public override void Accept(GClass0 gclass0_0)
		{
			gclass0_0.VisitInlineTokInstruction(this);
		}

		// Token: 0x040015A0 RID: 5536
		private GInterface2 ginterface2_0;

		// Token: 0x040015A1 RID: 5537
		private int int_1;

		// Token: 0x040015A2 RID: 5538
		private MemberInfo memberInfo_0;
	}
}
