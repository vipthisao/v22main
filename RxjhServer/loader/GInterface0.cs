using System;

namespace loader
{
	// Token: 0x0200018C RID: 396
	public interface GInterface0
	{
		// Token: 0x06001E87 RID: 7815
		string Int32ToHex(int int32);

		// Token: 0x06001E88 RID: 7816
		string Int16ToHex(int int16);

		// Token: 0x06001E89 RID: 7817
		string Int8ToHex(int int8);

		// Token: 0x06001E8A RID: 7818
		string Argument(int ordinal);

		// Token: 0x06001E8B RID: 7819
		string EscapedString(string str);

		// Token: 0x06001E8C RID: 7820
		string Label(int offset);

		// Token: 0x06001E8D RID: 7821
		string MultipleLabels(int[] offsets);

		// Token: 0x06001E8E RID: 7822
		string SigByteArrayToString(byte[] sig);
	}
}
