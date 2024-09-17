using System;

namespace RxjhServer
{
	// Token: 0x020000A1 RID: 161
	public class QiGongModel
	{
		// Token: 0x170003DC RID: 988
		// (get) Token: 0x0600105D RID: 4189 RVA: 0x00005D74 File Offset: 0x00003F74
		// (set) Token: 0x0600105E RID: 4190 RVA: 0x00005D7C File Offset: 0x00003F7C
		public int ID { get; set; }

		// Token: 0x170003DD RID: 989
		// (get) Token: 0x0600105F RID: 4191 RVA: 0x001AA07C File Offset: 0x001A827C
		public string ItemID
		{
			get
			{
				return "8" + this.ID.ToString("D3") + "00";
			}
		}

		// Token: 0x170003DE RID: 990
		// (get) Token: 0x06001060 RID: 4192 RVA: 0x00005D85 File Offset: 0x00003F85
		// (set) Token: 0x06001061 RID: 4193 RVA: 0x00005D8D File Offset: 0x00003F8D
		public string NameQiGong { get; set; }

		// Token: 0x170003DF RID: 991
		// (get) Token: 0x06001062 RID: 4194 RVA: 0x00005D96 File Offset: 0x00003F96
		// (set) Token: 0x06001063 RID: 4195 RVA: 0x00005D9E File Offset: 0x00003F9E
		public int Class { get; set; }

		// Token: 0x170003E0 RID: 992
		// (get) Token: 0x06001064 RID: 4196 RVA: 0x00005DA7 File Offset: 0x00003FA7
		// (set) Token: 0x06001065 RID: 4197 RVA: 0x00005DAF File Offset: 0x00003FAF
		public string ClassName { get; set; }

		// Token: 0x06001066 RID: 4198 RVA: 0x00005DB8 File Offset: 0x00003FB8
		public QiGongModel(int id, string nameQiGong, int _class, string _className)
		{
			this.ID = id;
			this.NameQiGong = nameQiGong;
			this.Class = _class;
			this.ClassName = _className;
		}
	}
}
