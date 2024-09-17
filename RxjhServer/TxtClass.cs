using System;

namespace RxjhServer
{
	// Token: 0x020000D3 RID: 211
	public class TxtClass : IDisposable
	{
		// Token: 0x170004A5 RID: 1189
		// (get) Token: 0x060012ED RID: 4845 RVA: 0x001B6C60 File Offset: 0x001B4E60
		// (set) Token: 0x060012EE RID: 4846 RVA: 0x000068D6 File Offset: 0x00004AD6
		public int type
		{
			get
			{
				return this.m_type;
			}
			set
			{
				this.m_type = value;
			}
		}

		// Token: 0x170004A6 RID: 1190
		// (get) Token: 0x060012EF RID: 4847 RVA: 0x001B6C78 File Offset: 0x001B4E78
		// (set) Token: 0x060012F0 RID: 4848 RVA: 0x000068E0 File Offset: 0x00004AE0
		public string Txt
		{
			get
			{
				return this.m_txt;
			}
			set
			{
				this.m_txt = value;
			}
		}

		// Token: 0x060012F1 RID: 4849 RVA: 0x000068EA File Offset: 0x00004AEA
		public void Dispose()
		{
			this.m_txt = null;
		}

		// Token: 0x060012F2 RID: 4850 RVA: 0x000068F4 File Offset: 0x00004AF4
		public TxtClass(int type, string txtt)
		{
			this.m_type = type;
			this.m_txt = txtt;
		}

		// Token: 0x04000C17 RID: 3095
		private int m_type;

		// Token: 0x04000C18 RID: 3096
		private string m_txt;
	}
}
