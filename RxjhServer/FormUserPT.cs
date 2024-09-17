using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace RxjhServer
{
	// Token: 0x02000060 RID: 96
	public partial class FormUserPT : Form
	{
		// Token: 0x06000580 RID: 1408 RVA: 0x00003D4C File Offset: 0x00001F4C
		public FormUserPT()
		{
			this.InitializeComponent();
		}

		// Token: 0x06000581 RID: 1409 RVA: 0x0003B150 File Offset: 0x00039350
		private void FormUserPT_Load(object sender, EventArgs e)
		{
			foreach (X_To_Doi_Class x_To_Doi_Class in World.WPT.Values)
			{
				string[] array = new string[2];
				try
				{
					array[0] = x_To_Doi_Class.TeamID.ToString();
					array[1] = x_To_Doi_Class.PT_NguoiChoi.Count.ToString();
					this.listView1.Items.Insert(this.listView1.Items.Count, new ListViewItem(array));
				}
				catch
				{
				}
			}
		}

		// Token: 0x06000582 RID: 1410 RVA: 0x0003B20C File Offset: 0x0003940C
		private void listView1_Click(object sender, EventArgs e)
		{
			X_To_Doi_Class x_To_Doi_Class = null;
			bool flag = this.listView1.SelectedItems.Count > 0 && World.WPT.TryGetValue(int.Parse(this.listView1.SelectedItems[0].SubItems[0].Text), out x_To_Doi_Class);
			bool flag2 = flag;
			if (flag2)
			{
				this.listView2.Items.Clear();
				foreach (Players players in x_To_Doi_Class.PT_NguoiChoi.Values)
				{
					string[] array = new string[17];
					try
					{
						string text = (array[0] = players.CharacterFullServerID.ToString());
						array[1] = players.Userid;
						array[2] = players.UserName;
						text = (array[3] = players.Player_Level.ToString());
						text = (array[4] = players.NhanVat_HP.ToString());
						bool flag3 = players.Client != null;
						bool flag4 = flag3;
						if (flag4)
						{
							array[5] = players.Client.ToString();
						}
						text = (array[6] = players.NhanVatToaDo_BanDo.ToString());
						array[7] = players.NhanVatToaDo_X.ToString();
						array[8] = players.NhanVatToaDo_Y.ToString();
						text = (array[9] = players.FLD_NhanVatCoBan_CongKich.ToString());
						array[10] = players.FLD_ThemVaoTiLePhanTram_CongKich.ToString();
						text = (array[11] = players.FLD_NhanVatCoBan_PhongNguNew.ToString());
						array[12] = players.FLD_ThemVaoTiLePhanTram_PhongNgu.ToString();
						text = (array[13] = players.FLD_TrangBi_ThemVao_KhiCong.ToString());
						array[14] = players.Client.dwStop.ToString();
						text = (array[15] = players.FLD_TrangBi_ThemVao_VuKhi_CuongHoa.ToString());
						text = (array[16] = players.FLD_TrangBi_ThemVao_DoPhongNgu_CuongHoa.ToString());
					}
					catch
					{
						array[0] = players.CharacterFullServerID.ToString();
						array[1] = players.Userid;
						array[2] = players.UserName;
						string text = (array[3] = players.Player_Level.ToString());
					}
					this.listView2.Items.Insert(this.listView2.Items.Count, new ListViewItem(array));
				}
			}
		}
	}
}
