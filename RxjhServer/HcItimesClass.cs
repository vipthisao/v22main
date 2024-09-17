using System;

namespace RxjhServer
{
	// Token: 0x0200006E RID: 110
	public class HcItimesClass
	{
		// Token: 0x17000139 RID: 313
		// (get) Token: 0x0600066E RID: 1646 RVA: 0x0004B368 File Offset: 0x00049568
		// (set) Token: 0x0600066F RID: 1647 RVA: 0x00003FFF File Offset: 0x000021FF
		public int Index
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

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x06000670 RID: 1648 RVA: 0x0004B380 File Offset: 0x00049580
		// (set) Token: 0x06000671 RID: 1649 RVA: 0x00004009 File Offset: 0x00002209
		public byte[] VatPham
		{
			get
			{
				return this._VatPham;
			}
			set
			{
				this._VatPham = value;
			}
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x06000672 RID: 1650 RVA: 0x0004B398 File Offset: 0x00049598
		// (set) Token: 0x06000673 RID: 1651 RVA: 0x00004013 File Offset: 0x00002213
		public byte[] VatPham_id
		{
			get
			{
				return this.DatDuocVatPhamId();
			}
			set
			{
				this._VatPham_id = value;
			}
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x06000674 RID: 1652 RVA: 0x0004B3B0 File Offset: 0x000495B0
		public byte[] ItemGlobal_ID
		{
			get
			{
				return this.DatDuocGlobal_ID();
			}
		}

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x06000675 RID: 1653 RVA: 0x0004B3C8 File Offset: 0x000495C8
		// (set) Token: 0x06000676 RID: 1654 RVA: 0x0000401D File Offset: 0x0000221D
		public byte[] VatPhamSoLuong
		{
			get
			{
				return this.DatDuocVatPhamSoLuong();
			}
			set
			{
				this.ThietLap_VatPhamSoLuong(value);
			}
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x06000677 RID: 1655 RVA: 0x0004B3E0 File Offset: 0x000495E0
		public byte[] VatPham_ThuocTinh
		{
			get
			{
				return this.DatDuocVatPham_ThuocTinh();
			}
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x06000678 RID: 1656 RVA: 0x0004B3F8 File Offset: 0x000495F8
		// (set) Token: 0x06000679 RID: 1657 RVA: 0x00004028 File Offset: 0x00002228
		public int CuongHoaLoaiHinh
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

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x0600067A RID: 1658 RVA: 0x0004B410 File Offset: 0x00049610
		// (set) Token: 0x0600067B RID: 1659 RVA: 0x00004032 File Offset: 0x00002232
		public int CuongHoaSoLuong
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

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x0600067C RID: 1660 RVA: 0x0004B428 File Offset: 0x00049628
		// (set) Token: 0x0600067D RID: 1661 RVA: 0x0000403C File Offset: 0x0000223C
		public int GiaiDoanLoaiHinh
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

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x0600067E RID: 1662 RVA: 0x0004B440 File Offset: 0x00049640
		// (set) Token: 0x0600067F RID: 1663 RVA: 0x00004046 File Offset: 0x00002246
		public int KhiCongThuocTinhLoaiHinh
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

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x06000680 RID: 1664 RVA: 0x0004B458 File Offset: 0x00049658
		// (set) Token: 0x06000681 RID: 1665 RVA: 0x00004050 File Offset: 0x00002250
		public int GiaiDoanSoLuong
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

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x06000682 RID: 1666 RVA: 0x0004B470 File Offset: 0x00049670
		// (set) Token: 0x06000683 RID: 1667 RVA: 0x0000405A File Offset: 0x0000225A
		public Itimesx ThuocTinh1
		{
			get
			{
				return this.itimesx_0;
			}
			set
			{
				this.itimesx_0 = value;
			}
		}

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x06000684 RID: 1668 RVA: 0x0004B488 File Offset: 0x00049688
		// (set) Token: 0x06000685 RID: 1669 RVA: 0x00004064 File Offset: 0x00002264
		public Itimesx ThuocTinh2
		{
			get
			{
				return this.itimesx_1;
			}
			set
			{
				this.itimesx_1 = value;
			}
		}

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x06000686 RID: 1670 RVA: 0x0004B4A0 File Offset: 0x000496A0
		// (set) Token: 0x06000687 RID: 1671 RVA: 0x0000406E File Offset: 0x0000226E
		public Itimesx ThuocTinh3
		{
			get
			{
				return this.itimesx_2;
			}
			set
			{
				this.itimesx_2 = value;
			}
		}

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x06000688 RID: 1672 RVA: 0x0004B4B8 File Offset: 0x000496B8
		// (set) Token: 0x06000689 RID: 1673 RVA: 0x00004078 File Offset: 0x00002278
		public Itimesx ThuocTinh4
		{
			get
			{
				return this.itimesx_3;
			}
			set
			{
				this.itimesx_3 = value;
			}
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x0600068A RID: 1674 RVA: 0x0004B4D0 File Offset: 0x000496D0
		// (set) Token: 0x0600068B RID: 1675 RVA: 0x00004082 File Offset: 0x00002282
		public int FLD_FJ_LowSoul
		{
			get
			{
				byte[] array = new byte[4];
				Buffer.BlockCopy(this.VatPham, 62, array, 0, 4);
				return Buffer.ToInt32(array, 0);
			}
			set
			{
				Buffer.BlockCopy(Buffer.GetBytes(value), 0, this.VatPham, 62, 4);
			}
		}

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x0600068C RID: 1676 RVA: 0x0004B504 File Offset: 0x00049704
		// (set) Token: 0x0600068D RID: 1677 RVA: 0x0000409B File Offset: 0x0000229B
		public int FLD_FJ_SucManh4ViThan
		{
			get
			{
				byte[] array = new byte[4];
				Buffer.BlockCopy(this.VatPham, 71, array, 0, 1);
				return Buffer.ToInt32(array, 0);
			}
			set
			{
				Buffer.BlockCopy(Buffer.GetBytes(value), 0, this.VatPham, 71, 1);
			}
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x0600068E RID: 1678 RVA: 0x0004B538 File Offset: 0x00049738
		// (set) Token: 0x0600068F RID: 1679 RVA: 0x000040B4 File Offset: 0x000022B4
		public int FLD_FJ_NJ
		{
			get
			{
				byte[] array = new byte[2];
				Buffer.BlockCopy(this.VatPham, 60, array, 0, 2);
				return (int)Buffer.ToInt16(array, 0);
			}
			set
			{
				Buffer.BlockCopy(Buffer.GetBytes(value), 0, this.VatPham, 60, 2);
			}
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x06000690 RID: 1680 RVA: 0x0004B56C File Offset: 0x0004976C
		// (set) Token: 0x06000691 RID: 1681 RVA: 0x0004B5A0 File Offset: 0x000497A0
		public int FLD_FJ_TrungCapPhuHon
		{
			get
			{
				byte[] array = new byte[2];
				Buffer.BlockCopy(this.VatPham, 40, array, 0, 2);
				return (int)Buffer.ToInt16(array, 0);
			}
			set
			{
				bool flag = value > 0;
				if (flag)
				{
					Buffer.BlockCopy(Buffer.GetBytes(1), 0, this.VatPham, 38, 2);
				}
				Buffer.BlockCopy(Buffer.GetBytes(value), 0, this.VatPham, 40, 2);
			}
		}

		// Token: 0x06000692 RID: 1682 RVA: 0x0004B5E4 File Offset: 0x000497E4
		public byte[] DatDuocVatPham_ThuocTinh()
		{
			byte[] array = new byte[56];
			byte[] array2;
			try
			{
				Buffer.BlockCopy(this.VatPham, 16, array, 0, 56);
				array2 = array;
			}
			catch
			{
				array2 = array;
			}
			return array2;
		}

		// Token: 0x06000693 RID: 1683 RVA: 0x0004B630 File Offset: 0x00049830
		public byte[] DatDuocVatPhamId()
		{
			byte[] array = new byte[4];
			byte[] array2;
			try
			{
				Buffer.BlockCopy(this.VatPham, 8, array, 0, 4);
				array2 = array;
			}
			catch
			{
				array2 = array;
			}
			return array2;
		}

		// Token: 0x06000694 RID: 1684 RVA: 0x0004B678 File Offset: 0x00049878
		public byte[] DatDuocVatPhamSoLuong()
		{
			byte[] array = new byte[4];
			byte[] array2;
			try
			{
				Buffer.BlockCopy(this.VatPham, 12, array, 0, 4);
				array2 = array;
			}
			catch
			{
				array2 = array;
			}
			return array2;
		}

		// Token: 0x06000695 RID: 1685 RVA: 0x000040CD File Offset: 0x000022CD
		public void ThietLap_VatPhamSoLuong(byte[] byte_0)
		{
			Buffer.BlockCopy(byte_0, 0, this.VatPham, 12, 4);
		}

		// Token: 0x06000696 RID: 1686 RVA: 0x0004B6C0 File Offset: 0x000498C0
		public void ThietLap_ThuocTinh()
		{
			try
			{
				string text = "00000000";
				string text2 = "00000000";
				string text3 = "00000000";
				string text4 = "00000000";
				bool flag = World.CoHoTro_MoRongChuSo_VatPham_ThuocTinhHayKhong == 0;
				if (flag)
				{
					bool flag2 = this.ThuocTinh1.ThuocTinhSoLuong != 0;
					if (flag2)
					{
						text = ((this.ThuocTinh1.ThuocTinhSoLuong >= 10) ? ((this.ThuocTinh1.ThuocTinhLoaiHinh != 8 || this.ThuocTinh1.KhiCongThuocTinhLoaiHinh == 0) ? (this.ThuocTinh1.ThuocTinhLoaiHinh.ToString() + "00000" + this.ThuocTinh1.ThuocTinhSoLuong.ToString()) : ((this.ThuocTinh1.KhiCongThuocTinhLoaiHinh.ToString().Length > 2) ? string.Concat(new object[]
						{
							this.ThuocTinh1.ThuocTinhLoaiHinh,
							"00",
							this.ThuocTinh1.KhiCongThuocTinhLoaiHinh,
							"0",
							this.ThuocTinh1.ThuocTinhSoLuong
						}) : string.Concat(new object[]
						{
							this.ThuocTinh1.ThuocTinhLoaiHinh,
							"000",
							this.ThuocTinh1.KhiCongThuocTinhLoaiHinh,
							"0",
							this.ThuocTinh1.ThuocTinhSoLuong
						}))) : ((this.ThuocTinh1.ThuocTinhLoaiHinh != 8 || this.ThuocTinh1.KhiCongThuocTinhLoaiHinh == 0) ? (this.ThuocTinh1.ThuocTinhLoaiHinh.ToString() + "000000" + this.ThuocTinh1.ThuocTinhSoLuong.ToString()) : ((this.ThuocTinh1.KhiCongThuocTinhLoaiHinh.ToString().Length > 2) ? string.Concat(new object[]
						{
							this.ThuocTinh1.ThuocTinhLoaiHinh,
							"00",
							this.ThuocTinh1.KhiCongThuocTinhLoaiHinh,
							"0",
							this.ThuocTinh1.ThuocTinhSoLuong
						}) : string.Concat(new object[]
						{
							this.ThuocTinh1.ThuocTinhLoaiHinh,
							"000",
							this.ThuocTinh1.KhiCongThuocTinhLoaiHinh,
							"0",
							this.ThuocTinh1.ThuocTinhSoLuong
						}))));
					}
					bool flag3 = this.ThuocTinh2.ThuocTinhSoLuong != 0;
					if (flag3)
					{
						text2 = ((this.ThuocTinh2.ThuocTinhSoLuong >= 10) ? ((this.ThuocTinh2.ThuocTinhLoaiHinh != 8 || this.ThuocTinh2.KhiCongThuocTinhLoaiHinh == 0) ? (this.ThuocTinh2.ThuocTinhLoaiHinh.ToString() + "00000" + this.ThuocTinh2.ThuocTinhSoLuong.ToString()) : ((this.ThuocTinh2.KhiCongThuocTinhLoaiHinh.ToString().Length > 2) ? string.Concat(new object[]
						{
							this.ThuocTinh2.ThuocTinhLoaiHinh,
							"00",
							this.ThuocTinh2.KhiCongThuocTinhLoaiHinh,
							"0",
							this.ThuocTinh2.ThuocTinhSoLuong
						}) : string.Concat(new object[]
						{
							this.ThuocTinh2.ThuocTinhLoaiHinh,
							"000",
							this.ThuocTinh2.KhiCongThuocTinhLoaiHinh,
							"0",
							this.ThuocTinh2.ThuocTinhSoLuong
						}))) : ((this.ThuocTinh2.ThuocTinhLoaiHinh != 8 || this.ThuocTinh2.KhiCongThuocTinhLoaiHinh == 0) ? (this.ThuocTinh2.ThuocTinhLoaiHinh.ToString() + "000000" + this.ThuocTinh2.ThuocTinhSoLuong.ToString()) : ((this.ThuocTinh2.KhiCongThuocTinhLoaiHinh.ToString().Length > 2) ? string.Concat(new object[]
						{
							this.ThuocTinh2.ThuocTinhLoaiHinh,
							"00",
							this.ThuocTinh2.KhiCongThuocTinhLoaiHinh,
							"0",
							this.ThuocTinh2.ThuocTinhSoLuong
						}) : string.Concat(new object[]
						{
							this.ThuocTinh2.ThuocTinhLoaiHinh,
							"000",
							this.ThuocTinh2.KhiCongThuocTinhLoaiHinh,
							"0",
							this.ThuocTinh2.ThuocTinhSoLuong
						}))));
					}
					bool flag4 = this.ThuocTinh3.ThuocTinhSoLuong != 0;
					if (flag4)
					{
						text3 = ((this.ThuocTinh3.ThuocTinhSoLuong >= 10) ? ((this.ThuocTinh3.ThuocTinhLoaiHinh != 8 || this.ThuocTinh3.KhiCongThuocTinhLoaiHinh == 0) ? (this.ThuocTinh3.ThuocTinhLoaiHinh.ToString() + "00000" + this.ThuocTinh3.ThuocTinhSoLuong.ToString()) : ((this.ThuocTinh3.KhiCongThuocTinhLoaiHinh.ToString().Length > 2) ? string.Concat(new object[]
						{
							this.ThuocTinh3.ThuocTinhLoaiHinh,
							"00",
							this.ThuocTinh3.KhiCongThuocTinhLoaiHinh,
							"0",
							this.ThuocTinh3.ThuocTinhSoLuong
						}) : string.Concat(new object[]
						{
							this.ThuocTinh3.ThuocTinhLoaiHinh,
							"000",
							this.ThuocTinh3.KhiCongThuocTinhLoaiHinh,
							"0",
							this.ThuocTinh3.ThuocTinhSoLuong
						}))) : ((this.ThuocTinh3.ThuocTinhLoaiHinh != 8 || this.ThuocTinh3.KhiCongThuocTinhLoaiHinh == 0) ? (this.ThuocTinh3.ThuocTinhLoaiHinh.ToString() + "000000" + this.ThuocTinh3.ThuocTinhSoLuong.ToString()) : ((this.ThuocTinh3.KhiCongThuocTinhLoaiHinh.ToString().Length > 2) ? string.Concat(new object[]
						{
							this.ThuocTinh3.ThuocTinhLoaiHinh,
							"00",
							this.ThuocTinh3.KhiCongThuocTinhLoaiHinh,
							"0",
							this.ThuocTinh3.ThuocTinhSoLuong
						}) : string.Concat(new object[]
						{
							this.ThuocTinh3.ThuocTinhLoaiHinh,
							"000",
							this.ThuocTinh3.KhiCongThuocTinhLoaiHinh,
							"0",
							this.ThuocTinh3.ThuocTinhSoLuong
						}))));
					}
					bool flag5 = this.ThuocTinh4.ThuocTinhSoLuong != 0;
					if (flag5)
					{
						text4 = ((this.ThuocTinh4.ThuocTinhSoLuong >= 10) ? ((this.ThuocTinh4.ThuocTinhLoaiHinh != 8 || this.ThuocTinh4.KhiCongThuocTinhLoaiHinh == 0) ? (this.ThuocTinh4.ThuocTinhLoaiHinh.ToString() + "00000" + this.ThuocTinh4.ThuocTinhSoLuong.ToString()) : ((this.ThuocTinh4.KhiCongThuocTinhLoaiHinh.ToString().Length > 2) ? string.Concat(new object[]
						{
							this.ThuocTinh4.ThuocTinhLoaiHinh,
							"00",
							this.ThuocTinh4.KhiCongThuocTinhLoaiHinh,
							"0",
							this.ThuocTinh4.ThuocTinhSoLuong
						}) : string.Concat(new object[]
						{
							this.ThuocTinh4.ThuocTinhLoaiHinh,
							"000",
							this.ThuocTinh4.KhiCongThuocTinhLoaiHinh,
							"0",
							this.ThuocTinh4.ThuocTinhSoLuong
						}))) : ((this.ThuocTinh4.ThuocTinhLoaiHinh != 8 || this.ThuocTinh4.KhiCongThuocTinhLoaiHinh == 0) ? (this.ThuocTinh4.ThuocTinhLoaiHinh.ToString() + "000000" + this.ThuocTinh4.ThuocTinhSoLuong.ToString()) : ((this.ThuocTinh4.KhiCongThuocTinhLoaiHinh.ToString().Length > 2) ? string.Concat(new object[]
						{
							this.ThuocTinh4.ThuocTinhLoaiHinh,
							"00",
							this.ThuocTinh4.KhiCongThuocTinhLoaiHinh,
							"0",
							this.ThuocTinh4.ThuocTinhSoLuong
						}) : string.Concat(new object[]
						{
							this.ThuocTinh4.ThuocTinhLoaiHinh,
							"000",
							this.ThuocTinh4.KhiCongThuocTinhLoaiHinh,
							"0",
							this.ThuocTinh4.ThuocTinhSoLuong
						}))));
					}
				}
				else
				{
					bool flag6 = this.ThuocTinh1.ThuocTinhSoLuong != 0;
					if (flag6)
					{
						switch (this.ThuocTinh1.ThuocTinhSoLuong.ToString().Length)
						{
						case 1:
							text = ((this.ThuocTinh1.ThuocTinhLoaiHinh != 8 || this.ThuocTinh1.KhiCongThuocTinhLoaiHinh == 0) ? (this.ThuocTinh1.ThuocTinhLoaiHinh.ToString() + "000000" + this.ThuocTinh1.ThuocTinhSoLuong.ToString()) : ((this.ThuocTinh1.KhiCongThuocTinhLoaiHinh.ToString().Length > 2) ? string.Concat(new object[]
							{
								this.ThuocTinh1.ThuocTinhLoaiHinh,
								"00",
								this.ThuocTinh1.KhiCongThuocTinhLoaiHinh,
								"0",
								this.ThuocTinh1.ThuocTinhSoLuong
							}) : string.Concat(new object[]
							{
								this.ThuocTinh1.ThuocTinhLoaiHinh,
								"000",
								this.ThuocTinh1.KhiCongThuocTinhLoaiHinh,
								"0",
								this.ThuocTinh1.ThuocTinhSoLuong
							})));
							break;
						case 2:
							text = this.ThuocTinh1.ThuocTinhLoaiHinh.ToString() + "00000" + this.ThuocTinh1.ThuocTinhSoLuong.ToString();
							break;
						case 3:
							text = this.ThuocTinh1.ThuocTinhLoaiHinh.ToString() + "0000" + this.ThuocTinh1.ThuocTinhSoLuong.ToString();
							break;
						case 4:
							text = this.ThuocTinh1.ThuocTinhLoaiHinh.ToString() + "000" + this.ThuocTinh1.ThuocTinhSoLuong.ToString();
							break;
						case 5:
							text = this.ThuocTinh1.ThuocTinhLoaiHinh.ToString() + "00" + this.ThuocTinh1.ThuocTinhSoLuong.ToString();
							break;
						}
					}
					bool flag7 = this.ThuocTinh2.ThuocTinhSoLuong != 0;
					if (flag7)
					{
						switch (this.ThuocTinh2.ThuocTinhSoLuong.ToString().Length)
						{
						case 1:
							text2 = ((this.ThuocTinh2.ThuocTinhLoaiHinh != 8 || this.ThuocTinh2.KhiCongThuocTinhLoaiHinh == 0) ? (this.ThuocTinh2.ThuocTinhLoaiHinh.ToString() + "000000" + this.ThuocTinh2.ThuocTinhSoLuong.ToString()) : ((this.ThuocTinh2.KhiCongThuocTinhLoaiHinh.ToString().Length > 2) ? string.Concat(new object[]
							{
								this.ThuocTinh2.ThuocTinhLoaiHinh,
								"00",
								this.ThuocTinh2.KhiCongThuocTinhLoaiHinh,
								"0",
								this.ThuocTinh2.ThuocTinhSoLuong
							}) : string.Concat(new object[]
							{
								this.ThuocTinh2.ThuocTinhLoaiHinh,
								"000",
								this.ThuocTinh2.KhiCongThuocTinhLoaiHinh,
								"0",
								this.ThuocTinh2.ThuocTinhSoLuong
							})));
							break;
						case 2:
							text2 = this.ThuocTinh2.ThuocTinhLoaiHinh.ToString() + "00000" + this.ThuocTinh2.ThuocTinhSoLuong.ToString();
							break;
						case 3:
							text2 = this.ThuocTinh2.ThuocTinhLoaiHinh.ToString() + "0000" + this.ThuocTinh2.ThuocTinhSoLuong.ToString();
							break;
						case 4:
							text2 = this.ThuocTinh2.ThuocTinhLoaiHinh.ToString() + "000" + this.ThuocTinh2.ThuocTinhSoLuong.ToString();
							break;
						case 5:
							text2 = this.ThuocTinh2.ThuocTinhLoaiHinh.ToString() + "00" + this.ThuocTinh2.ThuocTinhSoLuong.ToString();
							break;
						}
					}
					bool flag8 = this.ThuocTinh3.ThuocTinhSoLuong != 0;
					if (flag8)
					{
						switch (this.ThuocTinh3.ThuocTinhSoLuong.ToString().Length)
						{
						case 1:
							text3 = ((this.ThuocTinh3.ThuocTinhLoaiHinh != 8 || this.ThuocTinh3.KhiCongThuocTinhLoaiHinh == 0) ? (this.ThuocTinh3.ThuocTinhLoaiHinh.ToString() + "000000" + this.ThuocTinh3.ThuocTinhSoLuong.ToString()) : ((this.ThuocTinh3.KhiCongThuocTinhLoaiHinh.ToString().Length > 2) ? string.Concat(new object[]
							{
								this.ThuocTinh3.ThuocTinhLoaiHinh,
								"00",
								this.ThuocTinh3.KhiCongThuocTinhLoaiHinh,
								"0",
								this.ThuocTinh3.ThuocTinhSoLuong
							}) : string.Concat(new object[]
							{
								this.ThuocTinh3.ThuocTinhLoaiHinh,
								"000",
								this.ThuocTinh3.KhiCongThuocTinhLoaiHinh,
								"0",
								this.ThuocTinh3.ThuocTinhSoLuong
							})));
							break;
						case 2:
							text3 = this.ThuocTinh3.ThuocTinhLoaiHinh.ToString() + "00000" + this.ThuocTinh3.ThuocTinhSoLuong.ToString();
							break;
						case 3:
							text3 = this.ThuocTinh3.ThuocTinhLoaiHinh.ToString() + "0000" + this.ThuocTinh3.ThuocTinhSoLuong.ToString();
							break;
						case 4:
							text3 = this.ThuocTinh3.ThuocTinhLoaiHinh.ToString() + "000" + this.ThuocTinh3.ThuocTinhSoLuong.ToString();
							break;
						case 5:
							text3 = this.ThuocTinh3.ThuocTinhLoaiHinh.ToString() + "00" + this.ThuocTinh3.ThuocTinhSoLuong.ToString();
							break;
						}
					}
					bool flag9 = this.ThuocTinh4.ThuocTinhSoLuong != 0;
					if (flag9)
					{
						switch (this.ThuocTinh4.ThuocTinhSoLuong.ToString().Length)
						{
						case 1:
							text4 = ((this.ThuocTinh4.ThuocTinhLoaiHinh != 8 || this.ThuocTinh4.KhiCongThuocTinhLoaiHinh == 0) ? (this.ThuocTinh4.ThuocTinhLoaiHinh.ToString() + "000000" + this.ThuocTinh4.ThuocTinhSoLuong.ToString()) : ((this.ThuocTinh4.KhiCongThuocTinhLoaiHinh.ToString().Length > 2) ? string.Concat(new object[]
							{
								this.ThuocTinh4.ThuocTinhLoaiHinh,
								"00",
								this.ThuocTinh4.KhiCongThuocTinhLoaiHinh,
								"0",
								this.ThuocTinh4.ThuocTinhSoLuong
							}) : string.Concat(new object[]
							{
								this.ThuocTinh4.ThuocTinhLoaiHinh,
								"000",
								this.ThuocTinh4.KhiCongThuocTinhLoaiHinh,
								"0",
								this.ThuocTinh4.ThuocTinhSoLuong
							})));
							break;
						case 2:
							text4 = this.ThuocTinh4.ThuocTinhLoaiHinh.ToString() + "00000" + this.ThuocTinh4.ThuocTinhSoLuong.ToString();
							break;
						case 3:
							text4 = this.ThuocTinh4.ThuocTinhLoaiHinh.ToString() + "0000" + this.ThuocTinh4.ThuocTinhSoLuong.ToString();
							break;
						case 4:
							text4 = this.ThuocTinh4.ThuocTinhLoaiHinh.ToString() + "000" + this.ThuocTinh4.ThuocTinhSoLuong.ToString();
							break;
						case 5:
							text4 = this.ThuocTinh4.ThuocTinhLoaiHinh.ToString() + "00" + this.ThuocTinh4.ThuocTinhSoLuong.ToString();
							break;
						}
					}
				}
				byte[] bytes = Buffer.GetBytes(int.Parse(text));
				byte[] bytes2 = Buffer.GetBytes(int.Parse(text2));
				byte[] bytes3 = Buffer.GetBytes(int.Parse(text3));
				byte[] bytes4 = Buffer.GetBytes(int.Parse(text4));
				byte[] vatPham = this.VatPham;
				Buffer.BlockCopy(bytes, 0, vatPham, 20, 4);
				Buffer.BlockCopy(bytes2, 0, this.VatPham, 24, 4);
				Buffer.BlockCopy(bytes3, 0, this.VatPham, 28, 4);
				Buffer.BlockCopy(bytes4, 0, this.VatPham, 32, 4);
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "合成   ThietLap_ThuocTinh   error：" + ((ex != null) ? ex.ToString() : null));
			}
		}

		// Token: 0x06000697 RID: 1687 RVA: 0x0004CAAC File Offset: 0x0004ACAC
		public void DatDuocThuocTinh()
		{
			try
			{
				byte[] array = new byte[4];
				byte[] array2 = new byte[4];
				byte[] array3 = new byte[4];
				byte[] array4 = new byte[4];
				Buffer.BlockCopy(this.VatPham, 20, array, 0, 4);
				Buffer.BlockCopy(this.VatPham, 24, array2, 0, 4);
				Buffer.BlockCopy(this.VatPham, 28, array3, 0, 4);
				Buffer.BlockCopy(this.VatPham, 32, array4, 0, 4);
				this.ThuocTinh1 = new Itimesx(array);
				this.ThuocTinh2 = new Itimesx(array2);
				this.ThuocTinh3 = new Itimesx(array3);
				this.ThuocTinh4 = new Itimesx(array4);
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "合成   DatDuocThuocTinh   error：" + ((ex != null) ? ex.ToString() : null));
			}
		}

		// Token: 0x06000698 RID: 1688 RVA: 0x0004CB88 File Offset: 0x0004AD88
		public void ThietLap_GiaiDoanThuocTinh()
		{
			try
			{
				string text = "00000000";
				string text2 = "0000000000";
				bool flag = this.CuongHoaSoLuong != 0;
				if (flag)
				{
					bool flag2 = this.CuongHoaSoLuong >= 10;
					string text5;
					if (flag2)
					{
						string text3 = this.CuongHoaLoaiHinh.ToString();
						string text4 = this.CuongHoaSoLuong.ToString();
						text5 = text3 + "00000" + text4;
					}
					else
					{
						string text6 = this.CuongHoaLoaiHinh.ToString();
						string text7 = this.CuongHoaSoLuong.ToString();
						text5 = text6 + "000000" + text7;
					}
					text = text5;
				}
				bool flag3 = this.GiaiDoanSoLuong != 0;
				if (flag3)
				{
					int num = this.GiaiDoanSoLuong - 1;
					this.GiaiDoanSoLuong = num;
					string text8 = this.GiaiDoanLoaiHinh.ToString();
					string text9 = this.GiaiDoanSoLuong.ToString();
					text2 = "100000" + text8 + text9 + "00";
				}
				Buffer.BlockCopy(Buffer.GetBytes(int.Parse(text) + int.Parse(text2)), 0, this.VatPham, 16, 4);
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "合成   ThietLap_GiaiDoanThuocTinh   error：" + ((ex != null) ? ex.ToString() : null));
			}
		}

		// Token: 0x06000699 RID: 1689 RVA: 0x0004CCF0 File Offset: 0x0004AEF0
		public byte[] DatDuocGlobal_ID()
		{
			byte[] array = new byte[8];
			byte[] array2;
			try
			{
				Buffer.BlockCopy(this.VatPham, 0, array, 0, 8);
				array2 = array;
			}
			catch
			{
				array2 = array;
			}
			return array2;
		}

		// Token: 0x0600069A RID: 1690 RVA: 0x0004CD38 File Offset: 0x0004AF38
		public void CuongHoaThuocTinhGiaiDoan()
		{
			try
			{
				byte[] array = new byte[4];
				Buffer.BlockCopy(this.VatPham, 16, array, 0, 4);
				string text = Buffer.ToInt32(array, 0).ToString();
				switch (text.Length)
				{
				case 2:
					this.GiaiDoanSoLuong = int.Parse(text.Substring(0, 2));
					break;
				case 6:
				{
					this.GiaiDoanLoaiHinh = int.Parse(text.Substring(0, 1));
					bool flag = this.GiaiDoanLoaiHinh == 8;
					if (flag)
					{
						this.KhiCongThuocTinhLoaiHinh = int.Parse(text.Substring(1, 3));
						this.GiaiDoanSoLuong = int.Parse(text.Substring(4, 2));
					}
					else
					{
						bool flag2 = World.CoHoTro_MoRongChuSo_VatPham_ThuocTinhHayKhong == 0;
						if (flag2)
						{
							this.GiaiDoanSoLuong = int.Parse(text.Substring(4, 2));
						}
						else
						{
							this.GiaiDoanSoLuong = int.Parse(text) - int.Parse(text.Substring(0, 1)) * 100000;
						}
					}
					break;
				}
				case 7:
				{
					this.GiaiDoanLoaiHinh = int.Parse(text.Substring(0, 1));
					bool flag3 = this.GiaiDoanLoaiHinh == 2;
					if (flag3)
					{
						this.GiaiDoanLoaiHinh = int.Parse(text.Substring(3, 1));
					}
					else
					{
						this.GiaiDoanLoaiHinh = int.Parse(text.Substring(0, 2));
						bool flag4 = World.CoHoTro_MoRongChuSo_VatPham_ThuocTinhHayKhong == 0;
						if (flag4)
						{
							this.GiaiDoanSoLuong = int.Parse(text.Substring(5, 2));
						}
						else
						{
							this.GiaiDoanSoLuong = int.Parse(text) - int.Parse(text.Substring(0, 2)) * 100000;
						}
					}
					break;
				}
				case 8:
					this.CuongHoaLoaiHinh = int.Parse(text.Substring(0, 1));
					this.CuongHoaSoLuong = int.Parse(text.Substring(text.Length - 2, 2));
					break;
				case 9:
					this.CuongHoaLoaiHinh = int.Parse(text.Substring(0, 2));
					this.CuongHoaSoLuong = int.Parse(text.Substring(text.Length - 2, 2));
					break;
				case 10:
					this.GiaiDoanLoaiHinh = int.Parse(text.Substring(6, 1));
					this.GiaiDoanSoLuong = int.Parse(text.Substring(7, 1)) + 1;
					this.CuongHoaLoaiHinh = int.Parse(text.Substring(2, 1));
					this.CuongHoaSoLuong = int.Parse(text.Substring(text.Length - 2, 2));
					break;
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "合成   CuongHoaThuocTinhGiaiDoan   error：" + ((ex != null) ? ex.ToString() : null));
			}
		}

		// Token: 0x0400048C RID: 1164
		private int int_0;

		// Token: 0x0400048D RID: 1165
		private byte[] _VatPham;

		// Token: 0x0400048E RID: 1166
		private byte[] _VatPham_id;

		// Token: 0x0400048F RID: 1167
		private int int_1;

		// Token: 0x04000490 RID: 1168
		private int int_2;

		// Token: 0x04000491 RID: 1169
		private int int_3;

		// Token: 0x04000492 RID: 1170
		private int int_4;

		// Token: 0x04000493 RID: 1171
		private int int_5;

		// Token: 0x04000494 RID: 1172
		private Itimesx itimesx_0;

		// Token: 0x04000495 RID: 1173
		private Itimesx itimesx_1;

		// Token: 0x04000496 RID: 1174
		private Itimesx itimesx_2;

		// Token: 0x04000497 RID: 1175
		private Itimesx itimesx_3;
	}
}
