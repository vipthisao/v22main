using System;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using RxjhServer.DbClss;

namespace RxjhServer
{
	// Token: 0x0200005D RID: 93
	public partial class Form4 : Form
	{
		// Token: 0x06000569 RID: 1385 RVA: 0x00003CAC File Offset: 0x00001EAC
		public Form4()
		{
			this.InitializeComponent();
		}

		// Token: 0x0600056A RID: 1386 RVA: 0x000371D0 File Offset: 0x000353D0
		private void button1_Click(object sender, EventArgs e)
		{
			bool flag = !(this.textBox1.Text.Trim() == string.Empty) && !(this.textBox2.Text.Trim() == string.Empty) && !(this.textBox3.Text.Trim() == string.Empty);
			bool flag2 = flag;
			if (flag2)
			{
				Players players = World.KiemTra_Ten_NguoiChoi(this.textBox1.Text);
				bool flag3 = players != null;
				bool flag4 = flag3;
				if (flag4)
				{
					this.tishi.Text = "Không thể thực hiện khi nhân vật đang online";
				}
				else
				{
					string text = "SELECT * FROM TBL_XWWL_GuildMember WHERE FLD_NAME ='" + this.textBox1.Text + "'";
					DataTable dbtoDataTable = DBA.GetDBToDataTable(text);
					string text2 = "SELECT * FROM TBL_XWWL_Guild WHERE G_Master ='" + this.textBox1.Text + "'";
					DataTable dbtoDataTable2 = DBA.GetDBToDataTable(text2);
					bool flag5 = dbtoDataTable.Rows.Count <= 0 && dbtoDataTable2.Rows.Count <= 0;
					bool flag6 = flag5;
					if (flag6)
					{
						string text3 = "UPDATE TBL_XWWL_Char SET FLD_NAME = @sTemp WHERE FLD_ID = @Userid AND FLD_NAME = @Username";
						SqlParameter[] array = new SqlParameter[]
						{
							SqlDBA.MakeInParam("@Userid", SqlDbType.VarChar, 30, this.textBox3.Text),
							SqlDBA.MakeInParam("@Username", SqlDbType.VarChar, 30, this.textBox1.Text),
							SqlDBA.MakeInParam("@sTemp", SqlDbType.VarChar, 30, this.textBox2.Text)
						};
						DBA.ExeSqlCommand(text3, array);
						text3 = "UPDATE TBL_XWWL_Warehouse SET FLD_NAME = @sTemp WHERE FLD_ID = @Userid AND FLD_NAME = @Username";
						SqlParameter[] array2 = new SqlParameter[]
						{
							SqlDBA.MakeInParam("@Userid", SqlDbType.VarChar, 30, this.textBox3.Text),
							SqlDBA.MakeInParam("@Username", SqlDbType.VarChar, 30, this.textBox1.Text),
							SqlDBA.MakeInParam("@sTemp", SqlDbType.VarChar, 30, this.textBox2.Text)
						};
						DBA.ExeSqlCommand(text3, array2);
						this.tishi.Text = "The name change is successful, please enter the game to view";
						this.listBox2.Items.Clear();
						string text4 = "select * from tbl_xwwl_char  where fld_id='" + this.textBox3.Text + "'";
						DataTable dbtoDataTable3 = DBA.GetDBToDataTable(text4);
						for (int i = 0; i < dbtoDataTable3.Rows.Count; i++)
						{
							this.listBox2.Items.Add(dbtoDataTable3.Rows[i]["FLD_NAME"].ToString());
						}
					}
					else
					{
						this.tishi.Text = "Vui lòng thông báo người chơi rời khỏi Bang Hội";
					}
				}
			}
			else
			{
				this.tishi.Text = "Vui lòng điền đẩy đủ thông tin không được để trống";
			}
		}

		// Token: 0x0600056B RID: 1387 RVA: 0x00037494 File Offset: 0x00035694
		private void button7_Click(object sender, EventArgs e)
		{
			try
			{
				this.listBox2.Items.Clear();
				string text = "select * from tbl_xwwl_char  where fld_id='" + this.textBox3.Text + "'";
				DataTable dbtoDataTable = DBA.GetDBToDataTable(text);
				for (int i = 0; i < dbtoDataTable.Rows.Count; i++)
				{
					this.listBox2.Items.Add(dbtoDataTable.Rows[i]["FLD_NAME"].ToString());
				}
				this.tishi.Text = "Xử lý hoàn tất";
			}
			catch
			{
				this.tishi.Text = "Đã xảy ra lỗi không xác định";
			}
		}

		// Token: 0x0600056C RID: 1388 RVA: 0x00003CBD File Offset: 0x00001EBD
		private void listBox2_Click(object sender, EventArgs e)
		{
			this.textBox1.Text = this.listBox2.Text;
		}
	}
}
