using System;
using System.Reflection.Emit;

namespace loader
{
	// Token: 0x02000170 RID: 368
	public class GClass14 : GClass1
	{
		// Token: 0x1700083B RID: 2107
		// (get) Token: 0x06001DF3 RID: 7667 RVA: 0x00220EC0 File Offset: 0x0021F0C0
		public byte[] Signature
		{
			get
			{
				bool flag = this.m_signature == null;
				if (flag)
				{
					this.m_signature = this.ginterface2_0.AsSignature(this.int_1);
				}
				return this.m_signature;
			}
		}

		// Token: 0x1700083C RID: 2108
		// (get) Token: 0x06001DF4 RID: 7668 RVA: 0x00220F00 File Offset: 0x0021F100
		public int Token
		{
			get
			{
				return this.int_1;
			}
		}

		// Token: 0x06001DF5 RID: 7669 RVA: 0x000098C5 File Offset: 0x00007AC5
		internal GClass14(int int_2, OpCode opCode_1, int int_3, GInterface2 ginterface2_1)
			: base(int_2, opCode_1)
		{
			this.ginterface2_0 = ginterface2_1;
			this.int_1 = int_3;
		}

		// Token: 0x06001DF6 RID: 7670 RVA: 0x000098E0 File Offset: 0x00007AE0
		public override void Accept(GClass0 gclass0_0)
		{
			gclass0_0.VisitInlineSigInstruction(this);
		}

		// Token: 0x0400159D RID: 5533
		private GInterface2 ginterface2_0;

		// Token: 0x0400159E RID: 5534
		private int int_1;

		// Token: 0x0400159F RID: 5535
		private byte[] m_signature;
	}
}
