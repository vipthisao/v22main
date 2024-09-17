using System;
using System.Reflection.Emit;

namespace loader
{
	// Token: 0x02000187 RID: 391
	public class GClass5 : GClass1
	{
		// Token: 0x17000847 RID: 2119
		// (get) Token: 0x06001E77 RID: 7799 RVA: 0x00223780 File Offset: 0x00221980
		public int[] Deltas
		{
			get
			{
				return (int[])this.m_deltas.Clone();
			}
		}

		// Token: 0x17000848 RID: 2120
		// (get) Token: 0x06001E78 RID: 7800 RVA: 0x002237A4 File Offset: 0x002219A4
		public int[] TargetOffsets
		{
			get
			{
				bool flag = this.m_targetOffsets == null;
				if (flag)
				{
					int num = this.m_deltas.Length;
					int num2 = 5 + 4 * num;
					this.m_targetOffsets = new int[num];
					for (int i = 0; i < num; i++)
					{
						this.m_targetOffsets[i] = this.int_0 + this.m_deltas[i] + num2;
					}
				}
				return this.m_targetOffsets;
			}
		}

		// Token: 0x06001E79 RID: 7801 RVA: 0x00009A74 File Offset: 0x00007C74
		internal GClass5(int int_1, OpCode opCode_1, int[] int_2)
			: base(int_1, opCode_1)
		{
			this.m_deltas = int_2;
		}

		// Token: 0x06001E7A RID: 7802 RVA: 0x00009A87 File Offset: 0x00007C87
		public override void Accept(GClass0 gclass0_0)
		{
			gclass0_0.VisitInlineSwitchInstruction(this);
		}

		// Token: 0x040015E4 RID: 5604
		private int[] m_deltas;

		// Token: 0x040015E5 RID: 5605
		private int[] m_targetOffsets;
	}
}
