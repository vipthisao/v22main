using System;
using System.Reflection.Emit;

namespace loader
{
	// Token: 0x02000172 RID: 370
	public class GClass16 : GClass1
	{
		// Token: 0x1700083F RID: 2111
		// (get) Token: 0x06001DFB RID: 7675 RVA: 0x00220F70 File Offset: 0x0021F170
		public string String
		{
			get
			{
				bool flag = this.string_0 == null;
				if (flag)
				{
					this.string_0 = this.ginterface2_0.AsString(this.Token);
				}
				return this.string_0;
			}
		}

		// Token: 0x17000840 RID: 2112
		// (get) Token: 0x06001DFC RID: 7676 RVA: 0x00220FB0 File Offset: 0x0021F1B0
		public int Token
		{
			get
			{
				return this.int_1;
			}
		}

		// Token: 0x06001DFD RID: 7677 RVA: 0x00009911 File Offset: 0x00007B11
		internal GClass16(int int_2, OpCode opCode_1, int int_3, GInterface2 ginterface2_1)
			: base(int_2, opCode_1)
		{
			this.ginterface2_0 = ginterface2_1;
			this.int_1 = int_3;
		}

		// Token: 0x06001DFE RID: 7678 RVA: 0x0000992C File Offset: 0x00007B2C
		public override void Accept(GClass0 gclass0_0)
		{
			gclass0_0.VisitInlineStringInstruction(this);
		}

		// Token: 0x040015A3 RID: 5539
		private GInterface2 ginterface2_0;

		// Token: 0x040015A4 RID: 5540
		private int int_1;

		// Token: 0x040015A5 RID: 5541
		private string string_0;
	}
}
