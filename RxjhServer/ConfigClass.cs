using System;
using System.Collections;

namespace RxjhServer
{
	// Token: 0x02000046 RID: 70
	public class ConfigClass
	{
		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x060003C1 RID: 961 RVA: 0x0001FBFC File Offset: 0x0001DDFC
		// (set) Token: 0x060003C2 RID: 962 RVA: 0x00003495 File Offset: 0x00001695
		public int PT
		{
			get
			{
				return this.int_0;
			}
			set
			{
				this.int_0 = value;
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x060003C3 RID: 963 RVA: 0x0001FC14 File Offset: 0x0001DE14
		// (set) Token: 0x060003C4 RID: 964 RVA: 0x0000349F File Offset: 0x0000169F
		public int GiaoDich
		{
			get
			{
				return this.int_1;
			}
			set
			{
				this.int_1 = value;
			}
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x060003C5 RID: 965 RVA: 0x0001FC2C File Offset: 0x0001DE2C
		// (set) Token: 0x060003C6 RID: 966 RVA: 0x000034A9 File Offset: 0x000016A9
		public int TruyenAm
		{
			get
			{
				return this.int_2;
			}
			set
			{
				this.int_2 = value;
			}
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x060003C7 RID: 967 RVA: 0x0001FC44 File Offset: 0x0001DE44
		// (set) Token: 0x060003C8 RID: 968 RVA: 0x000034B3 File Offset: 0x000016B3
		public int YPhuc_BanDau
		{
			get
			{
				return this.int_3;
			}
			set
			{
				this.int_3 = value;
			}
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x060003C9 RID: 969 RVA: 0x0001FC5C File Offset: 0x0001DE5C
		// (set) Token: 0x060003CA RID: 970 RVA: 0x000034BD File Offset: 0x000016BD
		public int KiemTraTrangBi
		{
			get
			{
				return this.int_4;
			}
			set
			{
				this.int_4 = value;
			}
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x060003CB RID: 971 RVA: 0x0001FC74 File Offset: 0x0001DE74
		// (set) Token: 0x060003CC RID: 972 RVA: 0x000034C7 File Offset: 0x000016C7
		public int PetKinhNghiem
		{
			get
			{
				return this.int_5;
			}
			set
			{
				this.int_5 = value;
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x060003CD RID: 973 RVA: 0x0001FC8C File Offset: 0x0001DE8C
		// (set) Token: 0x060003CE RID: 974 RVA: 0x000034D1 File Offset: 0x000016D1
		public int VoHuanSwitchOnOff
		{
			get
			{
				return this.int_6;
			}
			set
			{
				this.int_6 = value;
			}
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x060003CF RID: 975 RVA: 0x0001FCA4 File Offset: 0x0001DEA4
		// (set) Token: 0x060003D0 RID: 976 RVA: 0x000034DB File Offset: 0x000016DB
		public int ChuyenDoiToc_OnOff
		{
			get
			{
				return this.int_7;
			}
			set
			{
				this.int_7 = value;
			}
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x060003D1 RID: 977 RVA: 0x0001FCBC File Offset: 0x0001DEBC
		// (set) Token: 0x060003D2 RID: 978 RVA: 0x000034E5 File Offset: 0x000016E5
		public int ToTinh_SwitchOnOff
		{
			get
			{
				return this.int_8;
			}
			set
			{
				this.int_8 = value;
			}
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x060003D3 RID: 979 RVA: 0x0001FCD4 File Offset: 0x0001DED4
		// (set) Token: 0x060003D4 RID: 980 RVA: 0x000034EF File Offset: 0x000016EF
		public int SearchSwitchOnOff
		{
			get
			{
				return this.int_9;
			}
			set
			{
				this.int_9 = value;
			}
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x060003D5 RID: 981 RVA: 0x0001FCEC File Offset: 0x0001DEEC
		// (set) Token: 0x060003D6 RID: 982 RVA: 0x000034F9 File Offset: 0x000016F9
		public int RauQua_SwitchOnOff
		{
			get
			{
				return this.int_10;
			}
			set
			{
				this.int_10 = value;
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x060003D7 RID: 983 RVA: 0x0001FD04 File Offset: 0x0001DF04
		// (set) Token: 0x060003D8 RID: 984 RVA: 0x00003503 File Offset: 0x00001703
		public int Int32_0
		{
			get
			{
				return this.int_11;
			}
			set
			{
				this.int_11 = value;
			}
		}

		// Token: 0x060003D9 RID: 985 RVA: 0x0001FD1C File Offset: 0x0001DF1C
		public static int GetConfig(ConfigClass configClass_0, int int_12)
		{
			int num = 0;
			bool flag = configClass_0.ChuyenDoiToc_OnOff == 1;
			if (flag)
			{
				ConfigClass.SetFlags(ref num, 7, true);
			}
			else
			{
				bool flag2 = configClass_0.ChuyenDoiToc_OnOff == 3;
				if (flag2)
				{
					ConfigClass.SetFlags(ref num, 7, true);
				}
			}
			bool flag3 = int_12 == 801;
			if (flag3)
			{
				ConfigClass.SetFlags(ref num, 4, true);
			}
			else
			{
				bool flag4 = int_12 == 101;
				if (flag4)
				{
					ConfigClass.SetFlags(ref num, 4, true);
				}
				else
				{
					bool flag5 = configClass_0.YPhuc_BanDau == 1;
					if (flag5)
					{
						ConfigClass.SetFlags(ref num, 4, true);
					}
					else
					{
						bool flag6 = configClass_0.YPhuc_BanDau == 2;
						if (flag6)
						{
							ConfigClass.SetFlags(ref num, 6, true);
						}
					}
				}
			}
			return num;
		}

		// Token: 0x060003DA RID: 986 RVA: 0x0001FDD4 File Offset: 0x0001DFD4
		public static void SetFlags(ref int int_12, int int_13, bool bool_0)
		{
			BitArray bitArray = new BitArray(new int[] { int_12 });
			bitArray.Set(int_13, bool_0);
			int_12 = 0;
			for (int i = 0; i < bitArray.Length; i++)
			{
				bool flag = bitArray.Get(i);
				if (flag)
				{
					int_12 |= 1 << i;
				}
			}
		}

		// Token: 0x0400018F RID: 399
		private int int_0;

		// Token: 0x04000190 RID: 400
		private int int_1;

		// Token: 0x04000191 RID: 401
		private int int_2;

		// Token: 0x04000192 RID: 402
		private int int_3;

		// Token: 0x04000193 RID: 403
		private int int_4;

		// Token: 0x04000194 RID: 404
		private int int_5;

		// Token: 0x04000195 RID: 405
		private int int_6;

		// Token: 0x04000196 RID: 406
		private int int_7;

		// Token: 0x04000197 RID: 407
		private int int_8;

		// Token: 0x04000198 RID: 408
		private int int_9;

		// Token: 0x04000199 RID: 409
		private int int_10;

		// Token: 0x0400019A RID: 410
		private int int_11;
	}
}
