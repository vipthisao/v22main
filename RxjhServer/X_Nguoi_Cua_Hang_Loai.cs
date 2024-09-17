using System;

namespace RxjhServer
{
	// Token: 0x02000111 RID: 273
	public class X_Nguoi_Cua_Hang_Loai : IDisposable
	{
		// Token: 0x1700064A RID: 1610
		// (get) Token: 0x060017DF RID: 6111 RVA: 0x001F16D0 File Offset: 0x001EF8D0
		// (set) Token: 0x060017E0 RID: 6112 RVA: 0x00007C5F File Offset: 0x00005E5F
		public bool CuaHangCaNhanPhaiChangMoRa
		{
			get
			{
				return this._CuaHangCaNhanPhaiChangMoRa;
			}
			set
			{
				this._CuaHangCaNhanPhaiChangMoRa = value;
			}
		}

		// Token: 0x1700064B RID: 1611
		// (get) Token: 0x060017E1 RID: 6113 RVA: 0x001F16E8 File Offset: 0x001EF8E8
		// (set) Token: 0x060017E2 RID: 6114 RVA: 0x00007C69 File Offset: 0x00005E69
		public bool CuaHangCaNhan_PhaiChangDangSuDungBenTrong
		{
			get
			{
				return this._CuaHangCaNhan_PhaiChangDangSuDungBenTrong;
			}
			set
			{
				this._CuaHangCaNhan_PhaiChangDangSuDungBenTrong = value;
			}
		}

		// Token: 0x1700064C RID: 1612
		// (get) Token: 0x060017E3 RID: 6115 RVA: 0x001F1700 File Offset: 0x001EF900
		// (set) Token: 0x060017E4 RID: 6116 RVA: 0x00007C73 File Offset: 0x00005E73
		public byte[] StoreName
		{
			get
			{
				return this._StoreName;
			}
			set
			{
				this._StoreName = value;
			}
		}

		// Token: 0x1700064D RID: 1613
		// (get) Token: 0x060017E5 RID: 6117 RVA: 0x001F1718 File Offset: 0x001EF918
		// (set) Token: 0x060017E6 RID: 6118 RVA: 0x00007C7D File Offset: 0x00005E7D
		public ThreadSafeDictionary<long, X_Nguoi_Cua_Hang_Vat_Pham_Loai> StoreItemList
		{
			get
			{
				return this._StoreItemList;
			}
			set
			{
				this._StoreItemList = value;
			}
		}

		// Token: 0x060017E7 RID: 6119 RVA: 0x00007C87 File Offset: 0x00005E87
		public X_Nguoi_Cua_Hang_Loai()
		{
			this._StoreItemList = new ThreadSafeDictionary<long, X_Nguoi_Cua_Hang_Vat_Pham_Loai>();
		}

		// Token: 0x060017E8 RID: 6120 RVA: 0x00053F44 File Offset: 0x00052144
		~X_Nguoi_Cua_Hang_Loai()
		{
		}

		// Token: 0x060017E9 RID: 6121 RVA: 0x001F1730 File Offset: 0x001EF930
		public void Dispose()
		{
			bool flag = this.StoreItemList != null;
			if (flag)
			{
				this.StoreItemList.Clear();
				this.StoreItemList.Dispose();
				this.StoreItemList = null;
			}
			this.StoreName = null;
			this.NhanVaoNguoiMua = null;
		}

		// Token: 0x04001297 RID: 4759
		public Players NhanVaoNguoiMua;

		// Token: 0x04001298 RID: 4760
		public int StoreType;

		// Token: 0x04001299 RID: 4761
		private bool _CuaHangCaNhanPhaiChangMoRa;

		// Token: 0x0400129A RID: 4762
		private bool _CuaHangCaNhan_PhaiChangDangSuDungBenTrong;

		// Token: 0x0400129B RID: 4763
		private byte[] _StoreName;

		// Token: 0x0400129C RID: 4764
		private ThreadSafeDictionary<long, X_Nguoi_Cua_Hang_Vat_Pham_Loai> _StoreItemList;
	}
}
