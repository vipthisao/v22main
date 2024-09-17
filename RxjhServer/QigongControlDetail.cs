using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using RxjhServer.DbClss;

namespace RxjhServer
{
	// Token: 0x020000A0 RID: 160
	public partial class QigongControlDetail : Form
	{
		// Token: 0x06001057 RID: 4183 RVA: 0x00005D3C File Offset: 0x00003F3C
		public QigongControlDetail()
		{
		}

		// Token: 0x06001058 RID: 4184 RVA: 0x00005D4D File Offset: 0x00003F4D
		public QigongControlDetail(QigongOptionClass Qigong)
		{
			this.InitializeComponent();
			this.ShowQigongInfo(Qigong);
			this.SaveQigong = Qigong;
		}

		// Token: 0x06001059 RID: 4185 RVA: 0x001A9178 File Offset: 0x001A7378
		public void ShowQigongInfo(QigongOptionClass Qigong)
		{
			DataTable dbtoDataTable = DBA.GetDBToDataTable(string.Format("SELECT * FROM TBL_QigongOption WHERE FLD_PID={0}", Qigong.FLD_PID), "PublicDb");
			bool flag = dbtoDataTable.Rows.Count > 0;
			bool flag2 = flag;
			if (flag2)
			{
				this.tboxName.Text = dbtoDataTable.Rows[0]["FLD_NAME"].ToString();
				this.tboxDes.Text = dbtoDataTable.Rows[0]["FLD_DES"].ToString();
				this.tboxChuthich1.Text = dbtoDataTable.Rows[0]["FLD_ChuThich1"].ToString();
				this.tboxChuthich2.Text = dbtoDataTable.Rows[0]["FLD_ChuThich2"].ToString();
				this.tboxChuthich3.Text = dbtoDataTable.Rows[0]["FLD_ChuThich3"].ToString();
				this.tboxChuthich4.Text = dbtoDataTable.Rows[0]["FLD_ChuThich4"].ToString();
				this.tboxBonus1.Text = dbtoDataTable.Rows[0]["FLD_Bonus1"].ToString();
				this.tboxBonus2.Text = dbtoDataTable.Rows[0]["FLD_Bonus2"].ToString();
				this.tboxChiso1.Text = dbtoDataTable.Rows[0]["FLD_Chiso1"].ToString();
				this.tboxChiso2.Text = dbtoDataTable.Rows[0]["FLD_Chiso2"].ToString();
				this.tboxHieuqua1.Text = dbtoDataTable.Rows[0]["FLD_Hieuqua1"].ToString();
				this.tboxHieuqua2.Text = dbtoDataTable.Rows[0]["FLD_Hieuqua2"].ToString();
			}
		}

		// Token: 0x0600105A RID: 4186 RVA: 0x001A9394 File Offset: 0x001A7594
		private void btnEdit1_Click(object sender, EventArgs e)
		{
			DBA.GetDBToDataTable(string.Format("UPDATE TBL_QigongOption SET FLD_NAME=N'{0}', FLD_DES=N'{1}', FLD_ChuThich1=N'{2}', FLD_ChuThich2=N'{3}', FLD_ChuThich3=N'{4}', FLD_ChuThich4=N'{5}',FLD_Bonus1={6}, FLD_Bonus2={7}, FLD_Chiso1={8}, FLD_Chiso2={9}, FLD_Hieuqua1={10}, FLD_Hieuqua2={11} WHERE FLD_PID={12}", new object[]
			{
				this.tboxName.Text,
				this.tboxDes.Text,
				this.tboxChuthich1.Text,
				this.tboxChuthich2.Text,
				this.tboxChuthich3.Text,
				this.tboxChuthich4.Text,
				double.Parse(this.tboxBonus1.Text),
				double.Parse(this.tboxBonus2.Text),
				double.Parse(this.tboxChiso1.Text),
				double.Parse(this.tboxChiso2.Text),
				double.Parse(this.tboxHieuqua1.Text),
				double.Parse(this.tboxHieuqua2.Text),
				this.SaveQigong.FLD_PID
			}), "PublicDb");
			this.ShowQigongInfo(this.SaveQigong);
		}

		// Token: 0x04000A42 RID: 2626
		private QigongOptionClass SaveQigong;
	}
}
