using System;
using System.Reflection;

namespace loader
{
	// Token: 0x02000193 RID: 403
	public class MethodBaseILProvider : GInterface1
	{
		// Token: 0x06001EAC RID: 7852 RVA: 0x00009B3A File Offset: 0x00007D3A
		public MethodBaseILProvider(MethodBase method)
		{
			this.m_method = method;
		}

		// Token: 0x06001EAD RID: 7853 RVA: 0x00223F98 File Offset: 0x00222198
		public byte[] GetByteArray()
		{
			bool flag = this.m_byteArray == null;
			if (flag)
			{
				MethodBody methodBody = this.m_method.GetMethodBody();
				this.m_byteArray = ((methodBody == null) ? new byte[0] : methodBody.GetILAsByteArray());
			}
			return this.m_byteArray;
		}

		// Token: 0x04001601 RID: 5633
		private MethodBase m_method;

		// Token: 0x04001602 RID: 5634
		private byte[] m_byteArray;
	}
}
