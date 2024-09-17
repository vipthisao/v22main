using System;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace RxjhServer.DbClss
{
	// Token: 0x02000152 RID: 338
	public class Config
	{
		// Token: 0x06001CDE RID: 7390 RVA: 0x00009306 File Offset: 0x00007506
		static Config()
		{
			Config.old_acctor_mc();
		}

		// Token: 0x17000822 RID: 2082
		// (set) Token: 0x06001CDF RID: 7391 RVA: 0x00009337 File Offset: 0x00007537
		public static string Path
		{
			set
			{
				Config.string_0 = value;
			}
		}

		// Token: 0x06001CE0 RID: 7392
		[DllImport("kernel32")]
		private static extern long WritePrivateProfileString(string string_1, string string_2, string string_3, string string_4);

		// Token: 0x06001CE1 RID: 7393
		[DllImport("kernel32")]
		private static extern int GetPrivateProfileString(string string_1, string string_2, string string_3, StringBuilder stringBuilder_0, int int_0, string string_4);

		// Token: 0x06001CE2 RID: 7394 RVA: 0x00009340 File Offset: 0x00007540
		public static void IniWriteValue(string string_1, string string_2, string string_3)
		{
			Config.WritePrivateProfileString(string_1, string_2, string_3, Config.string_0);
		}

		// Token: 0x06001CE3 RID: 7395 RVA: 0x00219C3C File Offset: 0x00217E3C
		public static string IniReadValue(string string_1, string string_2)
		{
			StringBuilder stringBuilder = new StringBuilder(1024);
			Config.GetPrivateProfileString(string_1, string_2, string.Empty, stringBuilder, 1024, Config.string_0);
			return stringBuilder.ToString();
		}

		// Token: 0x06001CE4 RID: 7396 RVA: 0x00219C78 File Offset: 0x00217E78
		public static string IniReadValueUpgrade(string string_1, string string_2)
		{
			StringBuilder stringBuilder = new StringBuilder(1024);
			Config.GetPrivateProfileString(string_1, string_2, string.Empty, stringBuilder, 1024, Config._Pathupgrade);
			return stringBuilder.ToString();
		}

		// Token: 0x06001CE5 RID: 7397 RVA: 0x00009351 File Offset: 0x00007551
		public static void old_acctor_mc()
		{
			Config._Path = Application.StartupPath + "\\GameConfiguration.ini";
			Config._Pathupgrade = Application.StartupPath + "\\UpgradeConfiguration.ini";
		}

		// Token: 0x0400150B RID: 5387
		private static string _Pathupgrade = Application.StartupPath + "\\UpgradeConfiguration.ini";

		// Token: 0x0400150C RID: 5388
		private static string _Path;

		// Token: 0x0400150D RID: 5389
		private static string string_0 = Application.StartupPath + "\\config\\config.ini";
	}
}
