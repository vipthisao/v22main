using System;
using System.Reflection.Emit;

namespace loader
{
	// Token: 0x0200016B RID: 363
	public abstract class GClass1
	{
		// Token: 0x17000832 RID: 2098
		// (get) Token: 0x06001DE0 RID: 7648 RVA: 0x00220D70 File Offset: 0x0021EF70
		public int Offset
		{
			get
			{
				return this.int_0;
			}
		}

		// Token: 0x17000833 RID: 2099
		// (get) Token: 0x06001DE1 RID: 7649 RVA: 0x00220D88 File Offset: 0x0021EF88
		public OpCode OpCode
		{
			get
			{
				return this.opCode_0;
			}
		}

		// Token: 0x06001DE2 RID: 7650 RVA: 0x0000981D File Offset: 0x00007A1D
		internal GClass1(int int_1, OpCode opCode_1)
		{
			this.int_0 = int_1;
			this.opCode_0 = opCode_1;
		}

		// Token: 0x06001DE3 RID: 7651
		public abstract void Accept(GClass0 gclass0_0);

		// Token: 0x04001591 RID: 5521
		protected int int_0;

		// Token: 0x04001592 RID: 5522
		protected OpCode opCode_0;
	}
}
