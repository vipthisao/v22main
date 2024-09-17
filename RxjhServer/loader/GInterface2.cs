using System;
using System.Reflection;

namespace loader
{
	// Token: 0x0200018E RID: 398
	public interface GInterface2
	{
		// Token: 0x06001E90 RID: 7824
		MethodBase AsMethod(int token);

		// Token: 0x06001E91 RID: 7825
		FieldInfo AsField(int token);

		// Token: 0x06001E92 RID: 7826
		Type AsType(int token);

		// Token: 0x06001E93 RID: 7827
		string AsString(int token);

		// Token: 0x06001E94 RID: 7828
		MemberInfo AsMember(int token);

		// Token: 0x06001E95 RID: 7829
		byte[] AsSignature(int token);
	}
}
