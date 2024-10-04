using System;
using System.Timers;

namespace RxjhServer
{
	// Token: 0x0200010D RID: 269
	public class X_Mat_Dat_Vat_Pham_Loai : IDisposable
	{
		// Token: 0x17000636 RID: 1590
		// (get) Token: 0x060017A9 RID: 6057 RVA: 0x001F0E3C File Offset: 0x001EF03C
		// (set) Token: 0x060017AA RID: 6058 RVA: 0x00007B82 File Offset: 0x00005D82
		public DateTime time
		{
			get
			{
				return this._time;
			}
			set
			{
				this._time = value;
			}
		}

		// Token: 0x17000637 RID: 1591
		// (get) Token: 0x060017AB RID: 6059 RVA: 0x001F0E54 File Offset: 0x001EF054
		// (set) Token: 0x060017AC RID: 6060 RVA: 0x00007B8C File Offset: 0x00005D8C
		public X_Vat_Pham_Loai VatPham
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

		// Token: 0x17000638 RID: 1592
		// (get) Token: 0x060017AD RID: 6061 RVA: 0x001F0E6C File Offset: 0x001EF06C
		// (set) Token: 0x060017AE RID: 6062 RVA: 0x00007B96 File Offset: 0x00005D96
		public byte[] VatPham_byte
		{
			get
			{
				return this._VatPham_byte;
			}
			set
			{
				this._VatPham_byte = value;
			}
		}

		// Token: 0x17000639 RID: 1593
		// (get) Token: 0x060017AF RID: 6063 RVA: 0x001F0E84 File Offset: 0x001EF084
		// (set) Token: 0x060017B0 RID: 6064 RVA: 0x00007BA0 File Offset: 0x00005DA0
		public float Rxjh_X
		{
			get
			{
				return this._Rxjh_X;
			}
			set
			{
				this._Rxjh_X = value;
			}
		}

		// Token: 0x1700063A RID: 1594
		// (get) Token: 0x060017B1 RID: 6065 RVA: 0x001F0E9C File Offset: 0x001EF09C
		// (set) Token: 0x060017B2 RID: 6066 RVA: 0x00007BAA File Offset: 0x00005DAA
		public float Rxjh_Y
		{
			get
			{
				return this._Rxjh_Y;
			}
			set
			{
				this._Rxjh_Y = value;
			}
		}

		// Token: 0x1700063B RID: 1595
		// (get) Token: 0x060017B3 RID: 6067 RVA: 0x001F0EB4 File Offset: 0x001EF0B4
		// (set) Token: 0x060017B4 RID: 6068 RVA: 0x00007BB4 File Offset: 0x00005DB4
		public float Rxjh_Z
		{
			get
			{
				return this._Rxjh_Z;
			}
			set
			{
				this._Rxjh_Z = value;
			}
		}

		// Token: 0x1700063C RID: 1596
		// (get) Token: 0x060017B5 RID: 6069 RVA: 0x001F0ECC File Offset: 0x001EF0CC
		// (set) Token: 0x060017B6 RID: 6070 RVA: 0x00007BBE File Offset: 0x00005DBE
		public int Rxjh_Map
		{
			get
			{
				return this._Rxjh_Map;
			}
			set
			{
				this._Rxjh_Map = value;
			}
		}

		// Token: 0x1700063D RID: 1597
		// (get) Token: 0x060017B7 RID: 6071 RVA: 0x001F0EE4 File Offset: 0x001EF0E4
		// (set) Token: 0x060017B8 RID: 6072 RVA: 0x00007BC8 File Offset: 0x00005DC8
		public Players VatPham_QuyenUuTien
		{
			get
			{
				return this._VatPham_QuyenUuTien;
			}
			set
			{
				this._VatPham_QuyenUuTien = value;
			}
		}

		// Token: 0x1700063E RID: 1598
		// (get) Token: 0x060017B9 RID: 6073 RVA: 0x001F0EFC File Offset: 0x001EF0FC
		// (set) Token: 0x060017BA RID: 6074 RVA: 0x00007BD2 File Offset: 0x00005DD2
		public int VatPham_NoiRotRa
		{
			get
			{
				return this._VatPham_NoiRotRa;
			}
			set
			{
				this._VatPham_NoiRotRa = value;
			}
		}

		// Token: 0x060017BB RID: 6075 RVA: 0x00007BDC File Offset: 0x00005DDC
		public X_Mat_Dat_Vat_Pham_Loai()
		{
			this.PlayList = new ThreadSafeDictionary<int, Players>();
		}

		// Token: 0x060017BC RID: 6076 RVA: 0x00053F44 File Offset: 0x00052144
		~X_Mat_Dat_Vat_Pham_Loai()
		{
		}

		// Token: 0x060017BD RID: 6077 RVA: 0x001F0F14 File Offset: 0x001EF114
		public void Dispose()
		{
			try
			{
				bool flag = this.npcyd != null;
				if (flag)
				{
					this.npcyd.Enabled = false;
					this.npcyd.Close();
					this.npcyd.Dispose();
					this.npcyd = null;
				}
				bool flag2 = this.PlayList != null;
				if (flag2)
				{
					this.PlayList.Clear();
					this.PlayList.Dispose();
				}
				this.PlayList = null;
				this.VatPham = null;
				this.VatPham_QuyenUuTien = null;
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x060017BE RID: 6078 RVA: 0x001F0FB4 File Offset: 0x001EF1B4
		public X_Mat_Dat_Vat_Pham_Loai(byte[] VatPham_byte_, float x, float y, float z, int map, int VatPham_NoiRotRa)
		{
			this.PlayList = new ThreadSafeDictionary<int, Players>();
			this.time = DateTime.Now;
			this.VatPham = new X_Vat_Pham_Loai(VatPham_byte_);
			this.VatPham_byte = VatPham_byte_;
			this.id = BitConverter.ToInt64(this.VatPham.DatDuocGlobal_ID(), 0);
			this.Rxjh_X = x;
			this.Rxjh_Y = y;
			this.Rxjh_Z = z;
			this.Rxjh_Map = map;
			this.VatPham_NoiRotRa = VatPham_NoiRotRa;
			this.npcyd = new Timer(10000.0);
			this.npcyd.Elapsed += this.npcydtheout2;
			this.npcyd.Enabled = true;
			this.npcyd.AutoReset = false;
		}

		// Token: 0x060017BF RID: 6079 RVA: 0x001F1080 File Offset: 0x001EF280
		public X_Mat_Dat_Vat_Pham_Loai(byte[] VatPham_byte_, float x, float y, float z, int map, Players name, int VatPham_NoiRotRa, int type = 0)
		{
			this.PlayList = new ThreadSafeDictionary<int, Players>();
			this.VatPham_QuyenUuTien = name;
			this.time = DateTime.Now;
			this.VatPham = new X_Vat_Pham_Loai(VatPham_byte_);
			this.VatPham_byte = VatPham_byte_;
			this.id = BitConverter.ToInt64(this.VatPham.DatDuocGlobal_ID(), 0);
			this.Rxjh_X = x;
			this.Rxjh_Y = y;
			this.Rxjh_Z = z;
			this.Rxjh_Map = map;
			this.VatPham_NoiRotRa = VatPham_NoiRotRa;
			bool flag = type == 0;
			if (flag)
			{
				this.npcyd = new Timer(100000.0);
			}
			else
			{
				bool flag2 = type == 1;
				if (flag2)
				{
					this.npcyd = new Timer(12000.0);
				}
				else
				{
					bool flag3 = type == 2;
					if (flag3)
					{
						this.npcyd = new Timer(12000.0);
					}
				}
			}
			this.npcyd.Elapsed += this.npcydtheout2;
			this.npcyd.Enabled = true;
			this.npcyd.AutoReset = false;
		}

		// Token: 0x060017C0 RID: 6080 RVA: 0x001F11A0 File Offset: 0x001EF3A0
		public void npcydtheout()
		{
			try
			{
				bool flag = this.npcyd != null;
				if (flag)
				{
					this.npcyd.Enabled = false;
					this.npcyd.Close();
					this.npcyd.Dispose();
					this.npcyd = null;
				}
				World.ItmeTeM.Remove(this.id);
				this.GetARangeOfPlayersSendGroundBienMatVatPhamSoLieuPackage();
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, string.Concat(new object[]
				{
					"VatPhamBienMat errornpcydtheout ：",
					Buffer.ToInt32(this.VatPham.DatDuocGlobal_ID(), 0),
					" [",
					this.VatPham.DatDuocVatPhamTen_XungHao(),
					"]",
					(ex != null) ? ex.ToString() : null
				}));
			}
			finally
			{
				World.ItmeTeM.Remove(this.id);
				this.Dispose();
			}
		}

		// Token: 0x060017C1 RID: 6081 RVA: 0x001F12A4 File Offset: 0x001EF4A4
		public void npcydtheout2(object sender, ElapsedEventArgs e)
		{
			try
			{
				bool flag = this.npcyd != null;
				if (flag)
				{
					this.npcyd.Enabled = false;
					this.npcyd.Close();
					this.npcyd.Dispose();
					this.npcyd = null;
				}
				World.ItmeTeM.Remove(this.id);
				this.GetARangeOfPlayersSendGroundBienMatVatPhamSoLieuPackage();
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, string.Concat(new object[]
				{
					"VatPhamBienMat errornpcydtheout2 ：",
					BitConverter.ToInt64(this.VatPham.DatDuocGlobal_ID(), 0),
					" [",
					this.VatPham.DatDuocVatPhamTen_XungHao(),
					"]",
					(ex != null) ? ex.ToString() : null
				}));
			}
			finally
			{
				World.ItmeTeM.Remove(this.id);
				this.Dispose();
			}
		}

        // Token: 0x060017C2 RID: 6082 RVA: 0x001F13A8 File Offset: 0x001EF5A8
        public void GetARangeOfPlayersSendGroundIncreaseItemSoLieuPackage()
        {
            try
            {
                foreach (Players players in World.allConnectedChars.Values)
                {
                    bool flag = this.FindPlayers(400, players);
                    if (flag)
                    {
                        players.ObtainGroundObjectsInTheReviewArea();
                     //   Form1.WriteLine(1, $"[GetARangeOfPlayers] Gửi thông tin vật phẩm cho người chơi: {players.UserName}");
                    }
                }
            }
            catch (Exception ex)
            {
                Form1.WriteLine(1, "GetARangeOfPlayersSendGroundIncreaseItemSoLieuPackage error：" + ((ex != null) ? ex.ToString() : null));
            }
        }

        // Token: 0x060017C3 RID: 6083 RVA: 0x001F1444 File Offset: 0x001EF644
        public void GetARangeOfPlayersSendGroundBienMatVatPhamSoLieuPackage()
		{
			try
			{
				bool flag = this.PlayList != null;
				if (flag)
				{
					try
					{
						foreach (Players players in this.PlayList.Values)
						{
							players.ObtainGroundObjectsInTheReviewArea();
						}
					}
					catch (Exception ex)
					{
						Form1.WriteLine(1, "GetARangeOfPlayersSendGroundBienMatVatPhamSoLieuPackage1 error：" + ((ex != null) ? ex.ToString() : null));
					}
					bool flag2 = this.PlayList != null;
					if (flag2)
					{
						this.PlayList.Clear();
					}
				}
			}
			catch (Exception ex2)
			{
				Form1.WriteLine(1, "GetARangeOfPlayersSendGroundBienMatVatPhamSoLieuPackage3 error：" + ((ex2 != null) ? ex2.ToString() : null));
			}
		}

		// Token: 0x060017C4 RID: 6084 RVA: 0x001F1530 File Offset: 0x001EF730
		public bool FindPlayers(int far_, Players Playe)
		{
			bool flag = Playe.NhanVatToaDo_BanDo != this.Rxjh_Map;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				float num = Playe.NhanVatToaDo_X - this.Rxjh_X;
				float num2 = Playe.NhanVatToaDo_Y - this.Rxjh_Y;
				flag2 = (double)((int)Math.Sqrt((double)num * (double)num + (double)num2 * (double)num2)) <= (double)far_;
			}
			return flag2;
		}

		// Token: 0x060017C5 RID: 6085 RVA: 0x001F1598 File Offset: 0x001EF798
		public static X_Mat_Dat_Vat_Pham_Loai GetItme(long id)
		{
			X_Mat_Dat_Vat_Pham_Loai x_Mat_Dat_Vat_Pham_Loai;
			bool flag = World.ItmeTeM.TryGetValue(id, out x_Mat_Dat_Vat_Pham_Loai);
			X_Mat_Dat_Vat_Pham_Loai x_Mat_Dat_Vat_Pham_Loai2;
			if (flag)
			{
				x_Mat_Dat_Vat_Pham_Loai2 = x_Mat_Dat_Vat_Pham_Loai;
			}
			else
			{
				x_Mat_Dat_Vat_Pham_Loai2 = null;
			}
			return x_Mat_Dat_Vat_Pham_Loai2;
		}

		// Token: 0x0400127D RID: 4733
		private Timer npcyd;

		// Token: 0x0400127E RID: 4734
		public ThreadSafeDictionary<int, Players> PlayList;

		// Token: 0x0400127F RID: 4735
		public long id;

		// Token: 0x04001280 RID: 4736
		private DateTime _time;

		// Token: 0x04001281 RID: 4737
		private X_Vat_Pham_Loai _VatPham;

		// Token: 0x04001282 RID: 4738
		private byte[] _VatPham_byte;

		// Token: 0x04001283 RID: 4739
		private float _Rxjh_X;

		// Token: 0x04001284 RID: 4740
		private float _Rxjh_Y;

		// Token: 0x04001285 RID: 4741
		private float _Rxjh_Z;

		// Token: 0x04001286 RID: 4742
		private int _Rxjh_Map;

		// Token: 0x04001287 RID: 4743
		private Players _VatPham_QuyenUuTien;

		// Token: 0x04001288 RID: 4744
		private int _VatPham_NoiRotRa;
	}
}
