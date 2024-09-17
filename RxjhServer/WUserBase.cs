using System;
using System.Threading;

namespace RxjhServer
{
	// Token: 0x020000EA RID: 234
	public class WUserBase<TContext> : IWUser<TContext>
	{
		// Token: 0x170004D8 RID: 1240
		// (get) Token: 0x0600147C RID: 5244 RVA: 0x00006C96 File Offset: 0x00004E96
		// (set) Token: 0x0600147D RID: 5245 RVA: 0x00006C9E File Offset: 0x00004E9E
		public DateTime Timestamp { get; set; }

		// Token: 0x170004D9 RID: 1241
		// (get) Token: 0x0600147E RID: 5246 RVA: 0x00006CA7 File Offset: 0x00004EA7
		// (set) Token: 0x0600147F RID: 5247 RVA: 0x00006CAF File Offset: 0x00004EAF
		public int Index { get; set; }

		// Token: 0x170004DA RID: 1242
		// (get) Token: 0x06001480 RID: 5248 RVA: 0x00006CB8 File Offset: 0x00004EB8
		// (set) Token: 0x06001481 RID: 5249 RVA: 0x00006CC0 File Offset: 0x00004EC0
		public bool Invalid { get; set; }

		// Token: 0x170004DB RID: 1243
		// (get) Token: 0x06001482 RID: 5250 RVA: 0x00006CC9 File Offset: 0x00004EC9
		// (set) Token: 0x06001483 RID: 5251 RVA: 0x00006CD1 File Offset: 0x00004ED1
		public TContext Context { get; set; }

		// Token: 0x170004DC RID: 1244
		// (get) Token: 0x06001484 RID: 5252 RVA: 0x001E6EB4 File Offset: 0x001E50B4
		public string Credentials
		{
			get
			{
				return this._credentials;
			}
		}

		// Token: 0x170004DD RID: 1245
		// (get) Token: 0x06001485 RID: 5253 RVA: 0x001E6ECC File Offset: 0x001E50CC
		public IDisposable ReadLock
		{
			get
			{
				return new ReadOnlyLock(this._objLock);
			}
		}

		// Token: 0x170004DE RID: 1246
		// (get) Token: 0x06001486 RID: 5254 RVA: 0x001E6EEC File Offset: 0x001E50EC
		public IDisposable UpdateLock
		{
			get
			{
				return new ReadLock(this._objLock);
			}
		}

		// Token: 0x170004DF RID: 1247
		// (get) Token: 0x06001487 RID: 5255 RVA: 0x001E6F0C File Offset: 0x001E510C
		public IDisposable WriteLock
		{
			get
			{
				return new WriteLock(this._objLock);
			}
		}

		// Token: 0x06001488 RID: 5256 RVA: 0x001E6F2C File Offset: 0x001E512C
		public virtual void Reset()
		{
			this._credentials = Guid.NewGuid().ToString();
			this.Context = default(TContext);
		}

		// Token: 0x06001489 RID: 5257 RVA: 0x001E6F64 File Offset: 0x001E5164
		public bool Authentication(string credentials)
		{
			return !string.IsNullOrEmpty(this._credentials) && !string.IsNullOrEmpty(credentials) && !(this._credentials != credentials);
		}

		// Token: 0x0600148A RID: 5258 RVA: 0x00006CDA File Offset: 0x00004EDA
		public WUserBase()
		{
			this.Index = -1;
			this.Timestamp = DateTime.MinValue;
			this.Invalid = true;
		}

		// Token: 0x0600148B RID: 5259 RVA: 0x001E6FA0 File Offset: 0x001E51A0
		public override string ToString()
		{
			return string.Format("{0}-{1}", this.Index, this.Timestamp);
		}

		// Token: 0x040010AD RID: 4269
		[NonSerialized]
		private ReaderWriterLockSlim _objLock = Locks.GetLockInstance(LockRecursionPolicy.NoRecursion);

		// Token: 0x040010AE RID: 4270
		private string _credentials = string.Empty;
	}
}
