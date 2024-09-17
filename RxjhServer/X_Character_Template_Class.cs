using System;

namespace RxjhServer
{
	// Token: 0x020000F4 RID: 244
	public class X_Character_Template_Class
	{
		// Token: 0x170004E2 RID: 1250
		// (get) Token: 0x060014B5 RID: 5301 RVA: 0x001EADB4 File Offset: 0x001E8FB4
		// (set) Token: 0x060014B6 RID: 5302 RVA: 0x00006D62 File Offset: 0x00004F62
		public byte KhuonMat1
		{
			get
			{
				return this.CharacterTemplate_byte[0];
			}
			set
			{
				this.CharacterTemplate_byte[0] = value;
			}
		}

		// Token: 0x170004E3 RID: 1251
		// (get) Token: 0x060014B7 RID: 5303 RVA: 0x001EADD0 File Offset: 0x001E8FD0
		// (set) Token: 0x060014B8 RID: 5304 RVA: 0x00006D6E File Offset: 0x00004F6E
		public short MauToc
		{
			get
			{
				return BitConverter.ToInt16(this.CharacterTemplate_byte, 1);
			}
			set
			{
				Buffer.BlockCopy(BitConverter.GetBytes(value), 0, this.CharacterTemplate_byte, 1, 2);
			}
		}

		// Token: 0x170004E4 RID: 1252
		// (get) Token: 0x060014B9 RID: 5305 RVA: 0x001EADF0 File Offset: 0x001E8FF0
		// (set) Token: 0x060014BA RID: 5306 RVA: 0x00006D86 File Offset: 0x00004F86
		public byte KieuToc11
		{
			get
			{
				return this.CharacterTemplate_byte[3];
			}
			set
			{
				this.CharacterTemplate_byte[3] = value;
			}
		}

		// Token: 0x170004E5 RID: 1253
		// (get) Token: 0x060014BB RID: 5307 RVA: 0x001EAE0C File Offset: 0x001E900C
		// (set) Token: 0x060014BC RID: 5308 RVA: 0x00006D92 File Offset: 0x00004F92
		public byte AmThanh
		{
			get
			{
				return this.CharacterTemplate_byte[4];
			}
			set
			{
				this.CharacterTemplate_byte[4] = value;
			}
		}

		// Token: 0x170004E6 RID: 1254
		// (get) Token: 0x060014BD RID: 5309 RVA: 0x001EAE28 File Offset: 0x001E9028
		// (set) Token: 0x060014BE RID: 5310 RVA: 0x00006D9E File Offset: 0x00004F9E
		public byte GioiTinh
		{
			get
			{
				return this.CharacterTemplate_byte[5];
			}
			set
			{
				this.CharacterTemplate_byte[5] = value;
			}
		}

		// Token: 0x170004E7 RID: 1255
		// (get) Token: 0x060014BF RID: 5311 RVA: 0x001EAE44 File Offset: 0x001E9044
		// (set) Token: 0x060014C0 RID: 5312 RVA: 0x00006DAA File Offset: 0x00004FAA
		public short KieuToc
		{
			get
			{
				return BitConverter.ToInt16(this.CharacterTemplate_byte, 6);
			}
			set
			{
				Buffer.BlockCopy(BitConverter.GetBytes(value), 0, this.CharacterTemplate_byte, 6, 2);
			}
		}

		// Token: 0x170004E8 RID: 1256
		// (get) Token: 0x060014C1 RID: 5313 RVA: 0x001EAE64 File Offset: 0x001E9064
		// (set) Token: 0x060014C2 RID: 5314 RVA: 0x00006DC2 File Offset: 0x00004FC2
		public short KhuonMat
		{
			get
			{
				return BitConverter.ToInt16(this.CharacterTemplate_byte, 8);
			}
			set
			{
				Buffer.BlockCopy(BitConverter.GetBytes(value), 0, this.CharacterTemplate_byte, 8, 2);
			}
		}

		// Token: 0x060014C3 RID: 5315 RVA: 0x00006DDA File Offset: 0x00004FDA
		public X_Character_Template_Class(byte[] byte_0)
		{
			this.CharacterTemplate_byte = byte_0;
		}

		// Token: 0x040010E8 RID: 4328
		public byte[] CharacterTemplate_byte;
	}
}
