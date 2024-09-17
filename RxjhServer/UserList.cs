using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using RxjhServer.DbClss;

namespace RxjhServer
{
	// Token: 0x020000DC RID: 220
	public partial class UserList : Form
	{
		// Token: 0x0600133B RID: 4923 RVA: 0x00006A1E File Offset: 0x00004C1E
		public UserList()
		{
			this.InitializeComponent();
		}

		// Token: 0x0600133E RID: 4926 RVA: 0x001B89E4 File Offset: 0x001B6BE4
		private void UserList_Load(object sender, EventArgs e)
		{
			try
			{
				this.listView1.ListViewItemSorter = new ListViewColumnSorter();
				ListView listView = this.listView1;
				ColumnClickEventHandler columnClickEventHandler;
				if ((columnClickEventHandler = UserList.loadclick.__ListView_ColumnClick) == null)
				{
					columnClickEventHandler = (UserList.loadclick.__ListView_ColumnClick = new ColumnClickEventHandler(ListViewHelper.ListView_ColumnClick));
				}
				listView.ColumnClick += columnClickEventHandler;
				foreach (Players players in World.allConnectedChars.Values)
				{
					bool flag = players != null;
					bool flag2 = flag;
					if (flag2)
					{
						string[] array = new string[19];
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
							array[6] = players.BindAccount;
							array[7] = ((!players.Client.TreoMay) ? "Không Treo" : "Có Treo");
							text = (array[8] = players.NhanVatToaDo_BanDo.ToString());
							text = (array[9] = players.NhanVatToaDo_X.ToString());
							text = (array[10] = players.NhanVatToaDo_Y.ToString());
							text = (array[11] = players.FLD_NhanVatCoBan_CongKich.ToString());
							array[12] = players.FLD_ThemVaoTiLePhanTram_CongKich.ToString();
							text = (array[13] = players.FLD_NhanVatCoBan_PhongNguNew.ToString());
							array[14] = players.FLD_ThemVaoTiLePhanTram_PhongNgu.ToString();
							text = (array[15] = players.FLD_TrangBi_ThemVao_KhiCong.ToString());
							array[16] = players.Client.dwStop.ToString();
							text = (array[17] = players.FLD_TrangBi_ThemVao_VuKhi_CuongHoa.ToString());
							text = (array[18] = players.FLD_TrangBi_ThemVao_DoPhongNgu_CuongHoa.ToString());
						}
						catch
						{
							array[0] = players.CharacterFullServerID.ToString();
							array[1] = players.Userid;
							array[2] = players.UserName;
							string text = (array[3] = players.Player_Level.ToString());
						}
						this.listView1.Items.Insert(this.listView1.Items.Count, new ListViewItem(array));
					}
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "lỗi danh sách ký tự danh sách người chơi" + ex.Message);
			}
		}

		// Token: 0x0600133F RID: 4927 RVA: 0x001B8D1C File Offset: 0x001B6F1C
		private void menuItem1_Click(object sender, EventArgs e)
		{
			bool flag = this.listView1.SelectedItems.Count <= 0;
			bool flag2 = !flag;
			if (flag2)
			{
				Players players = World.KiemTra_Ten_NguoiChoi(this.listView1.SelectedItems[0].SubItems[2].Text);
				bool flag3 = players == null;
				bool flag4 = !flag3;
				if (flag4)
				{
					bool treoMay = players.Client.TreoMay;
					bool flag5 = treoMay;
					if (flag5)
					{
						bool flag6 = players.Client != null;
						bool flag7 = flag6;
						if (flag7)
						{
							players.Client.DisposedOffline();
						}
						World.OffLine_SoLuong--;
						bool flag8 = World.OffLine_SoLuong < 0;
						bool flag9 = flag8;
						if (flag9)
						{
							World.OffLine_SoLuong = 0;
						}
					}
					else
					{
						bool flag10 = players.Client != null;
						bool flag11 = flag10;
						if (flag11)
						{
							players.Client.Dispose();
							Form1.WriteLine(100, "Disconnected![Mã dis 70]");
							logo.logdis("Disconnected![Mã dis 70]");
						}
					}
				}
			}
		}

		// Token: 0x06001340 RID: 4928 RVA: 0x001B8E24 File Offset: 0x001B7024
		private void menuItem2_Click(object sender, EventArgs e)
		{
			bool flag = this.listView1.SelectedItems.Count <= 0;
			bool flag2 = !flag;
			if (flag2)
			{
				Players players = World.KiemTraNguoiChoi(this.listView1.SelectedItems[0].SubItems[1].Text);
				bool flag3 = players == null;
				bool flag4 = !flag3;
				if (flag4)
				{
					bool treoMay = players.Client.TreoMay;
					bool flag5 = treoMay;
					if (flag5)
					{
						bool flag6 = players.Client != null;
						bool flag7 = flag6;
						if (flag7)
						{
							players.Client.DisposedOffline();
						}
						World.OffLine_SoLuong--;
						bool flag8 = World.OffLine_SoLuong < 0;
						bool flag9 = flag8;
						if (flag9)
						{
							World.OffLine_SoLuong = 0;
						}
					}
					else
					{
						bool flag10 = players.Client != null;
						bool flag11 = flag10;
						if (flag11)
						{
							players.Client.Dispose();
							Form1.WriteLine(100, "Disconnected![Mã dis 71]");
							logo.logdis("Disconnected![Mã dis 71]");
						}
					}
				}
			}
		}

		// Token: 0x06001341 RID: 4929 RVA: 0x001B8F2C File Offset: 0x001B712C
		private void menuItem3_Click(object sender, EventArgs e)
		{
			bool flag = this.listView1.SelectedItems.Count > 0;
			bool flag2 = flag;
			if (flag2)
			{
				DBA.ExeSqlCommand(string.Format(" Insert into TBL_BANED values ( '{0}')", this.listView1.SelectedItems[0].SubItems[5].Text), "rxjhaccount");
			}
		}

		// Token: 0x06001342 RID: 4930 RVA: 0x001B8F8C File Offset: 0x001B718C
		private void menuItem5_Click(object sender, EventArgs e)
		{
			bool flag = this.listView1.SelectedItems.Count > 0;
			bool flag2 = flag;
			if (flag2)
			{
				string text = this.listView1.SelectedItems[0].SubItems[2].Text;
				int num = int.Parse(this.listView1.SelectedItems[0].SubItems[0].Text);
				new UserIdList
				{
					worldid = num
				}.ShowDialog();
			}
		}

		// Token: 0x06001343 RID: 4931 RVA: 0x001B9014 File Offset: 0x001B7214
		private void menuItem6_Click(object sender, EventArgs e)
		{
			try
			{
				bool flag = this.listView1.SelectedItems.Count > 0;
				bool flag2 = flag;
				if (flag2)
				{
					Players players = World.KiemTra_Ten_NguoiChoi(this.listView1.SelectedItems[0].SubItems[2].Text);
					bool flag3 = players != null;
					bool flag4 = flag3;
					if (flag4)
					{
						string text;
						bool flag5 = World.BannedList.TryGetValue(players.UserName, out text);
						bool flag6 = flag5;
						if (flag6)
						{
							World.BannedList.Remove(players.UserName);
						}
						else
						{
							World.BannedList.Add(players.UserName, players.Userid);
						}
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06001344 RID: 4932 RVA: 0x001B90D8 File Offset: 0x001B72D8
		private void menuItem7_Click(object sender, EventArgs e)
		{
			bool flag = this.listView1.SelectedItems.Count > 0;
			bool flag2 = flag;
			if (flag2)
			{
				this.Title(this.listView1.SelectedItems[0].SubItems[1].Text, 24);
			}
		}

		// Token: 0x06001345 RID: 4933 RVA: 0x001B912C File Offset: 0x001B732C
		private void menuItem8_Click(object sender, EventArgs e)
		{
			bool flag = this.listView1.SelectedItems.Count > 0;
			bool flag2 = flag;
			if (flag2)
			{
				this.Title(this.listView1.SelectedItems[0].SubItems[1].Text, 72);
			}
		}

		// Token: 0x06001346 RID: 4934 RVA: 0x001B9180 File Offset: 0x001B7380
		private void menuItem9_Click(object sender, EventArgs e)
		{
			bool flag = this.listView1.SelectedItems.Count > 0;
			bool flag2 = flag;
			if (flag2)
			{
				this.Title(this.listView1.SelectedItems[0].SubItems[1].Text, 168);
			}
		}

		// Token: 0x06001347 RID: 4935 RVA: 0x001B91D8 File Offset: 0x001B73D8
		private void menuItem10_Click(object sender, EventArgs e)
		{
			bool flag = this.listView1.SelectedItems.Count > 0;
			bool flag2 = flag;
			if (flag2)
			{
				this.Title(this.listView1.SelectedItems[0].SubItems[1].Text, 720);
			}
		}

		// Token: 0x06001348 RID: 4936 RVA: 0x001B9230 File Offset: 0x001B7430
		private void menuItem11_Click(object sender, EventArgs e)
		{
			bool flag = this.listView1.SelectedItems.Count > 0;
			bool flag2 = flag;
			if (flag2)
			{
				this.Title(this.listView1.SelectedItems[0].SubItems[1].Text, 99999);
			}
		}

		// Token: 0x06001349 RID: 4937 RVA: 0x001B9288 File Offset: 0x001B7488
		private void Title(string id, int hour)
		{
			DBA.ExeSqlCommand(string.Format("UPDATE TBL_ACCOUNT SET FLD_ZT={1} WHERE FLD_ID='{0}'", id, hour), "rxjhaccount");
			Players players = World.KiemTraNguoiChoi(id);
			bool flag = players == null;
			bool flag2 = !flag;
			if (flag2)
			{
				bool treoMay = players.Client.TreoMay;
				bool flag3 = treoMay;
				if (flag3)
				{
					bool flag4 = players.Client != null;
					bool flag5 = flag4;
					if (flag5)
					{
						players.Client.DisposedOffline();
					}
					World.OffLine_SoLuong--;
					bool flag6 = World.OffLine_SoLuong < 0;
					bool flag7 = flag6;
					if (flag7)
					{
						World.OffLine_SoLuong = 0;
					}
				}
				else
				{
					bool flag8 = players.Client != null;
					bool flag9 = flag8;
					if (flag9)
					{
						players.Client.Dispose();
						Form1.WriteLine(100, "Disconnected![Mã dis 72]");
						logo.logdis("Disconnected![Mã dis 72]");
					}
				}
			}
		}

		// Token: 0x020000DD RID: 221
		[CompilerGenerated]
		private static class loadclick
		{
			// Token: 0x04000C62 RID: 3170
			public static ColumnClickEventHandler __ListView_ColumnClick;
		}

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
