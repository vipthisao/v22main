using System;
using System.Net.Sockets;
using System.Text;

namespace RxjhServer
{
	// Token: 0x020000E1 RID: 225
	public class WGHandler : WGSockClient
	{
		// Token: 0x170004D6 RID: 1238
		// (get) Token: 0x0600138B RID: 5003 RVA: 0x001BC5FC File Offset: 0x001BA7FC
		// (set) Token: 0x0600138C RID: 5004 RVA: 0x00006B08 File Offset: 0x00004D08
		public string ServerId
		{
			get
			{
				return this.string_0;
			}
			set
			{
				this.string_0 = value;
			}
		}

		// Token: 0x0600138D RID: 5005 RVA: 0x00006B12 File Offset: 0x00004D12
		public void Logout()
		{
			Form1.WriteLine(3, "服务器以断开 ID：" + this.ServerId);
		}

		// Token: 0x0600138E RID: 5006 RVA: 0x00006B2C File Offset: 0x00004D2C
		public WGHandler(Socket socket_0, RemoveWGClientDelegate removeWGClientDelegate_0)
			: base(socket_0, removeWGClientDelegate_0)
		{
		}

		// Token: 0x0600138F RID: 5007 RVA: 0x001BC614 File Offset: 0x001BA814
		public override byte[] ProcessDataReceived(byte[] data, int length)
		{
			byte[] array3;
			try
			{
				int num = 0;
				bool flag = 170 == data[0] && 102 == data[1];
				if (flag)
				{
					byte[] array = new byte[4];
					Buffer.BlockCopy(data, 2, array, 0, 4);
					int num2 = Buffer.ToInt32(array, 0);
					bool flag2 = length < num2 + 6;
					if (flag2)
					{
						return null;
					}
					for (;;)
					{
						byte[] array2 = new byte[num2];
						Buffer.BlockCopy(data, num + 6, array2, 0, num2);
						num += num2 + 6;
						this.DataReceived(array2, num2);
						bool flag3 = num >= length || data[num] != 170 || data[num + 1] != 102;
						if (flag3)
						{
							break;
						}
						Buffer.BlockCopy(data, num + 2, array, 0, 4);
						num2 = (int)Buffer.ToInt16(array, 0);
					}
				}
				else
				{
					Form1.WriteLine(1, string.Concat(new object[]
					{
						"错Package：",
						data[0],
						" ",
						data[1]
					}));
				}
				array3 = null;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "error：" + ex.Message);
				Console.WriteLine(ex.Message);
				Console.WriteLine(ex.Source);
				Console.WriteLine(ex.StackTrace);
				array3 = null;
			}
			return array3;
		}

		// Token: 0x06001390 RID: 5008 RVA: 0x001BC780 File Offset: 0x001BA980
		public byte[] DataReceived(byte[] byte_0, int int_0)
		{
			byte[] array2;
			try
			{
				string @string = Encoding.Default.GetString(byte_0);
				Form1.WriteLine(3, "Account verification received：" + @string);
				string[] array = @string.Split(new char[] { '|' });
				string text = array[0];
				bool flag = text != null && text == "服务器连接Login";
				if (flag)
				{
					this.ServerId = array[1];
					World.PortReplacementNotice(this.ServerId);
					Form1.WriteLine(3, "服务器ConnectionSucceeded ID：" + array[1]);
				}
				array2 = null;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "error：" + ex.Message);
				Console.WriteLine(ex.Message);
				Console.WriteLine(ex.Source);
				Console.WriteLine(ex.StackTrace);
				array2 = null;
			}
			return array2;
		}

		// Token: 0x04000C90 RID: 3216
		private string string_0;
	}
}
