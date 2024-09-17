using System;
using System.Net.Sockets;
using System.Text;

namespace RxjhServer.bbg
{
	// Token: 0x0200015A RID: 346
	public class ClientConnection : SockClienT
	{
		// Token: 0x06001D6A RID: 7530 RVA: 0x0000969C File Offset: 0x0000789C
		public ClientConnection(Socket socket_0, RemoveClientDelegateE removeClientDelegateE_1)
			: base(socket_0, removeClientDelegateE_1)
		{
		}

		// Token: 0x06001D6B RID: 7531 RVA: 0x0021E27C File Offset: 0x0021C47C
		public void DataReceived(byte[] byte_1, int int_0)
		{
			bool flag = World.jlMsg == 1;
			if (flag)
			{
				Form1.WriteLine(0, "ProcessDataReceived()");
			}
			try
			{
				byte[] array = new byte[int_0];
				for (int i = 0; i < int_0; i++)
				{
					array[i] = byte_1[i];
				}
				string @string = Encoding.Default.GetString(array);
				string text = "-1";
				string[] array2 = @string.Split(new char[] { ',' });
				string text2 = array2[0];
				bool flag2 = text2 != null;
				if (flag2)
				{
					bool flag3 = text2 == "用户登陆超变态jc";
					if (flag3)
					{
						text = ((World.KiemTraNguoiChoi(array2[1]) != null) ? "登陆成功" : "登陆失败");
						goto IL_284;
					}
					bool flag4 = text2 != "查询超变百宝";
					if (flag4)
					{
						bool flag5 = text2 == "购买超变百宝";
						if (flag5)
						{
							Players players = World.KiemTraNguoiChoi(array2[1]);
							bool flag6 = long.Parse(array2[4]) < 0L || int.Parse(array2[3]) < 1;
							if (flag6)
							{
								text = "-1";
								players.Dispose();
								goto IL_284;
							}
							bool flag7 = players == null;
							if (flag7)
							{
								text = "-1";
								goto IL_284;
							}
							X_Bach_Bao_Cac_Loai x_Bach_Bao_Cac_Loai;
							bool flag8 = World.BachBaoCat_ThuocTinhVatPhamClassList.TryGetValue(int.Parse(array2[2]), out x_Bach_Bao_Cac_Loai);
							if (flag8)
							{
								text = players.PakTreasureCourtBuyAndSellThings(int.Parse(array2[2]), int.Parse(array2[3]), int.Parse(array2[4]), int.Parse(array2[5]), x_Bach_Bao_Cac_Loai.MAGIC0, x_Bach_Bao_Cac_Loai.MAGIC1, x_Bach_Bao_Cac_Loai.MAGIC2, x_Bach_Bao_Cac_Loai.MAGIC3, x_Bach_Bao_Cac_Loai.MAGIC4, x_Bach_Bao_Cac_Loai.TrungCapHon, x_Bach_Bao_Cac_Loai.ThucTinh, x_Bach_Bao_Cac_Loai.TienHoa, x_Bach_Bao_Cac_Loai.KhoaLai, x_Bach_Bao_Cac_Loai.NgaySuDung);
								goto IL_284;
							}
							goto IL_284;
						}
					}
					else
					{
						Players players2 = World.KiemTraNguoiChoi(array2[1]);
						bool flag9 = players2 == null;
						if (flag9)
						{
							text = "-1";
							goto IL_284;
						}
						bool flag10 = array2[2] == "热血元宝";
						if (flag10)
						{
							players2.CheckTheNumberOfIngotsInBaibaoge();
							text = players2.FLD_RXPIONT.ToString();
							goto IL_284;
						}
						bool flag11 = array2[2] == "赠品元宝";
						if (flag11)
						{
							players2.CheckTheNumberOfIngotsInBaibaoge();
							text = players2.FLD_RXPIONTX.ToString();
							goto IL_284;
						}
						bool flag12 = array2[2] == "空位";
						if (flag12)
						{
							text = players2.Find_Package_Empty_Number().ToString();
							goto IL_284;
						}
						goto IL_284;
					}
				}
				text = "-1";
				IL_284:
				this.Sendd(text);
			}
			catch (Exception)
			{
				base.Dispose();
			}
		}

		// Token: 0x06001D6C RID: 7532 RVA: 0x0021E544 File Offset: 0x0021C744
		public override void ProcessDataReceived(byte[] byte_1, int int_0)
		{
			int num = 0;
			bool flag = 170 != byte_1[0] || 102 != byte_1[1];
			if (flag)
			{
				Form1.WriteLine(1, string.Concat(new object[]
				{
					"错Package：",
					byte_1[0],
					" ",
					byte_1[1]
				}));
			}
			else
			{
				byte[] array = new byte[4];
				Buffer.BlockCopy(byte_1, 2, array, 0, 4);
				int num2 = BitConverter.ToInt32(array, 0);
				bool flag2 = int_0 >= num2 + 6;
				if (flag2)
				{
					for (;;)
					{
						bool flag3 = World.jlMsg == 1;
						if (flag3)
						{
							Form1.WriteLine(0, "ProcessDataReceived");
						}
						byte[] array2 = new byte[num2];
						Buffer.BlockCopy(byte_1, num + 6, array2, 0, num2);
						num += num2 + 6;
						this.DataReceived(array2, num2);
						bool flag4 = num >= int_0 || byte_1[num] != 170 || byte_1[num + 1] != 102;
						if (flag4)
						{
							break;
						}
						Buffer.BlockCopy(byte_1, num + 2, array, 0, 4);
						num2 = (int)BitConverter.ToInt16(array, 0);
					}
				}
			}
		}
	}
}
