using System;
using System.IO;

namespace RxjhServer
{
	// Token: 0x02000082 RID: 130
	public class logo
	{
		// Token: 0x060007C0 RID: 1984 RVA: 0x00050EA4 File Offset: 0x0004F0A4
		public static void logchat(string Txt)
		{
			try
			{
				bool flag = !Directory.Exists("log_Chat");
				if (flag)
				{
					Directory.CreateDirectory("log_Chat");
				}
				using (StreamWriter streamWriter = new StreamWriter(new FileStream("log_Chat\\Chat_" + DateTime.Now.ToString("yyyy_MM_dd") + ".txt", FileMode.Append, FileAccess.Write, FileShare.Read)))
				{
					streamWriter.Write(string.Concat(new object[]
					{
						DateTime.Now,
						" - ",
						Txt,
						"\r\n"
					}));
				}
			}
			catch
			{
			}
		}

		// Token: 0x060007C1 RID: 1985 RVA: 0x00050F68 File Offset: 0x0004F168
		public static void LogThuHoiVatPhamKyGui(string Txt)
		{
			try
			{
				bool flag = !Directory.Exists("dulieu");
				if (flag)
				{
					Directory.CreateDirectory("dulieu");
				}
				using (StreamWriter streamWriter = new StreamWriter(new FileStream("dulieu\\LogThuHoiVatPhamKyGui_" + DateTime.Now.ToString("yyyy_MM_dd") + ".txt", FileMode.Append, FileAccess.Write, FileShare.Read)))
				{
					streamWriter.Write(string.Concat(new object[]
					{
						DateTime.Now,
						" - ",
						Txt,
						"\r\n"
					}));
				}
			}
			catch
			{
			}
		}

		// Token: 0x060007C2 RID: 1986 RVA: 0x0005102C File Offset: 0x0004F22C
		public static void LogKyGui(string Txt)
		{
			try
			{
				bool flag = !Directory.Exists("dulieu");
				if (flag)
				{
					Directory.CreateDirectory("dulieu");
				}
				using (StreamWriter streamWriter = new StreamWriter(new FileStream("dulieu\\LogKyGui_" + DateTime.Now.ToString("yyyy_MM_dd") + ".txt", FileMode.Append, FileAccess.Write, FileShare.Read)))
				{
					streamWriter.Write(string.Concat(new object[]
					{
						DateTime.Now,
						" - ",
						Txt,
						"\r\n"
					}));
				}
			}
			catch
			{
			}
		}

		// Token: 0x060007C3 RID: 1987 RVA: 0x000510F0 File Offset: 0x0004F2F0
		public static void LogDoiIPBonus(string Txt)
		{
			try
			{
				bool flag = !Directory.Exists("dulieu");
				if (flag)
				{
					Directory.CreateDirectory("dulieu");
				}
				using (StreamWriter streamWriter = new StreamWriter(new FileStream("dulieu\\LogDoiIPBonus_" + DateTime.Now.ToString("yyyy_MM_dd") + ".txt", FileMode.Append, FileAccess.Write, FileShare.Read)))
				{
					streamWriter.Write(string.Concat(new object[]
					{
						DateTime.Now,
						" - ",
						Txt,
						"\r\n"
					}));
				}
			}
			catch
			{
			}
		}

		// Token: 0x060007C4 RID: 1988 RVA: 0x000511B4 File Offset: 0x0004F3B4
		public static void CheckData(string Txt)
		{
			try
			{
				bool flag = !Directory.Exists("dulieu");
				if (flag)
				{
					Directory.CreateDirectory("dulieu");
				}
				using (StreamWriter streamWriter = new StreamWriter(new FileStream("dulieu\\CheckData_" + DateTime.Now.ToString("yyyy_MM_dd") + ".txt", FileMode.Append, FileAccess.Write, FileShare.Read)))
				{
					streamWriter.Write(string.Concat(new object[]
					{
						DateTime.Now,
						" - ",
						Txt,
						"\r\n"
					}));
				}
			}
			catch
			{
			}
		}

		// Token: 0x060007C5 RID: 1989 RVA: 0x00051278 File Offset: 0x0004F478
		public static void logdis(string Txt)
		{
			try
			{
				bool flag = !Directory.Exists("log_disconnect");
				if (flag)
				{
					Directory.CreateDirectory("log_disconnect");
				}
				using (StreamWriter streamWriter = new StreamWriter(new FileStream("log_disconnect\\Disconnect_" + DateTime.Now.ToString("yyyy_MM_dd") + ".txt", FileMode.Append, FileAccess.Write, FileShare.Read)))
				{
					streamWriter.Write(string.Concat(new object[]
					{
						DateTime.Now,
						" - ",
						Txt,
						"\r\n"
					}));
				}
			}
			catch
			{
			}
		}

		// Token: 0x060007C6 RID: 1990 RVA: 0x0005133C File Offset: 0x0004F53C
		public static void logcommand(string Txt)
		{
			try
			{
				bool flag = !Directory.Exists("log_Chat");
				if (flag)
				{
					Directory.CreateDirectory("log_Chat");
				}
				using (StreamWriter streamWriter = new StreamWriter(new FileStream("log_Chat\\Command_" + DateTime.Now.ToString("yyyy_MM_dd") + ".txt", FileMode.Append, FileAccess.Write, FileShare.Read)))
				{
					streamWriter.Write(string.Concat(new object[]
					{
						DateTime.Now,
						" - ",
						Txt,
						"\r\n"
					}));
				}
			}
			catch
			{
			}
		}

		// Token: 0x060007C7 RID: 1991 RVA: 0x00051400 File Offset: 0x0004F600
		public static void LogTangHoa(string Txt)
		{
			try
			{
				bool flag = !Directory.Exists("dulieu");
				if (flag)
				{
					Directory.CreateDirectory("dulieu");
				}
				using (StreamWriter streamWriter = new StreamWriter(new FileStream("dulieu\\TangHoa" + DateTime.Now.ToString("yyyy_MM_dd") + ".txt", FileMode.Append, FileAccess.Write, FileShare.Read)))
				{
					streamWriter.Write(string.Concat(new object[]
					{
						DateTime.Now,
						" ",
						Txt,
						"\r\n"
					}));
				}
			}
			catch
			{
			}
		}

		// Token: 0x060007C8 RID: 1992 RVA: 0x000514C4 File Offset: 0x0004F6C4
		public static void PhongHoThanDien(string Txt)
		{
			try
			{
				bool flag = !Directory.Exists("dulieu");
				if (flag)
				{
					Directory.CreateDirectory("dulieu");
				}
				using (StreamWriter streamWriter = new StreamWriter(new FileStream("dulieu\\LogPhongHoThanDien" + DateTime.Now.ToString("yyyy_MM_dd") + ".txt", FileMode.Append, FileAccess.Write, FileShare.Read)))
				{
					streamWriter.Write(string.Concat(new object[]
					{
						DateTime.Now,
						" ",
						Txt,
						"\r\n"
					}));
				}
			}
			catch
			{
			}
		}

		// Token: 0x060007C9 RID: 1993 RVA: 0x00051588 File Offset: 0x0004F788
		public static void checkitem(string Txt)
		{
			try
			{
				bool flag = !Directory.Exists("dulieu");
				if (flag)
				{
					Directory.CreateDirectory("dulieu");
				}
				using (StreamWriter streamWriter = new StreamWriter(new FileStream("dulieu\\LogCheckItem" + DateTime.Now.ToString("yyyy_MM_dd") + ".txt", FileMode.Append, FileAccess.Write, FileShare.Read)))
				{
					streamWriter.Write(string.Concat(new object[]
					{
						DateTime.Now,
						" ",
						Txt,
						"\r\n"
					}));
				}
			}
			catch
			{
			}
		}

		// Token: 0x060007CA RID: 1994 RVA: 0x0005164C File Offset: 0x0004F84C
		public static void logdoipoint(string Txt)
		{
			try
			{
				bool flag = !Directory.Exists("dulieu");
				if (flag)
				{
					Directory.CreateDirectory("dulieu");
				}
				using (StreamWriter streamWriter = new StreamWriter(new FileStream("dulieu\\LogDoiPoint" + DateTime.Now.ToString("yyyy_MM_dd") + ".txt", FileMode.Append, FileAccess.Write, FileShare.Read)))
				{
					streamWriter.Write(string.Concat(new object[]
					{
						DateTime.Now,
						" ",
						Txt,
						"\r\n"
					}));
				}
			}
			catch
			{
			}
		}

		// Token: 0x060007CB RID: 1995 RVA: 0x00051710 File Offset: 0x0004F910
		public static void logdoiknb(string Txt)
		{
			try
			{
				bool flag = !Directory.Exists("dulieu");
				if (flag)
				{
					Directory.CreateDirectory("dulieu");
				}
				using (StreamWriter streamWriter = new StreamWriter(new FileStream("dulieu\\LogDoiKNB" + DateTime.Now.ToString("yyyy_MM_dd") + ".txt", FileMode.Append, FileAccess.Write, FileShare.Read)))
				{
					streamWriter.Write(string.Concat(new object[]
					{
						DateTime.Now,
						" ",
						Txt,
						"\r\n"
					}));
				}
			}
			catch
			{
			}
		}

		// Token: 0x060007CC RID: 1996 RVA: 0x000517D4 File Offset: 0x0004F9D4
		public static void logGD_Gold(string Txt)
		{
			try
			{
				bool flag = !Directory.Exists("dulieu");
				if (flag)
				{
					Directory.CreateDirectory("dulieu");
				}
				using (StreamWriter streamWriter = new StreamWriter(new FileStream("dulieu\\logGD_Gold" + DateTime.Now.ToString("yyyy_MM_dd") + ".txt", FileMode.Append, FileAccess.Write, FileShare.Read)))
				{
					streamWriter.Write(string.Concat(new object[]
					{
						DateTime.Now,
						" ",
						Txt,
						"\r\n"
					}));
				}
			}
			catch
			{
			}
		}

		// Token: 0x060007CD RID: 1997 RVA: 0x00051898 File Offset: 0x0004FA98
		public static void logsendcash(string Txt)
		{
			try
			{
				bool flag = !Directory.Exists("dulieu");
				if (flag)
				{
					Directory.CreateDirectory("dulieu");
				}
				using (StreamWriter streamWriter = new StreamWriter(new FileStream("dulieu\\logsendcash" + DateTime.Now.ToString("yyyy_MM_dd") + ".txt", FileMode.Append, FileAccess.Write, FileShare.Read)))
				{
					streamWriter.Write(string.Concat(new object[]
					{
						DateTime.Now,
						" ",
						Txt,
						"\r\n"
					}));
				}
			}
			catch
			{
			}
		}

		// Token: 0x060007CE RID: 1998 RVA: 0x0005195C File Offset: 0x0004FB5C
		public static void Log_BuyItem_NPC(string Txt)
		{
			try
			{
				bool flag = !Directory.Exists("dulieu");
				if (flag)
				{
					Directory.CreateDirectory("dulieu");
				}
				using (StreamWriter streamWriter = new StreamWriter(new FileStream("dulieu\\LogSellAndBuy" + DateTime.Now.ToString("yyyy_MM_dd") + ".txt", FileMode.Append, FileAccess.Write, FileShare.Read)))
				{
					streamWriter.Write(string.Concat(new object[]
					{
						DateTime.Now,
						" ",
						Txt,
						"\r\n"
					}));
				}
			}
			catch
			{
			}
		}

		// Token: 0x060007CF RID: 1999 RVA: 0x00051A20 File Offset: 0x0004FC20
		public static void logdrop(string Txt)
		{
			try
			{
				bool flag = !Directory.Exists("dulieu");
				if (flag)
				{
					Directory.CreateDirectory("dulieu");
				}
				using (StreamWriter streamWriter = new StreamWriter(new FileStream("dulieu\\Drop_" + DateTime.Now.ToString("yyyy_MM_dd") + ".txt", FileMode.Append, FileAccess.Write, FileShare.Read)))
				{
					streamWriter.Write(string.Concat(new object[]
					{
						DateTime.Now,
						" - ",
						Txt,
						"\r\n"
					}));
				}
			}
			catch
			{
			}
		}

		// Token: 0x060007D0 RID: 2000 RVA: 0x00051AE4 File Offset: 0x0004FCE4
		public static void logdungpill(string Txt)
		{
			try
			{
				bool flag = !Directory.Exists("dulieu");
				if (flag)
				{
					Directory.CreateDirectory("dulieu");
				}
				using (StreamWriter streamWriter = new StreamWriter(new FileStream("dulieu\\Use_Pill_" + DateTime.Now.ToString("yyyy_MM_dd") + ".txt", FileMode.Append, FileAccess.Write, FileShare.Read)))
				{
					streamWriter.Write(string.Concat(new object[]
					{
						DateTime.Now,
						" ",
						Txt,
						"\r\n"
					}));
				}
			}
			catch
			{
			}
		}

		// Token: 0x060007D1 RID: 2001 RVA: 0x00051BA8 File Offset: 0x0004FDA8
		public static void log_AddForceWarRewards(string Txt)
		{
			try
			{
				bool flag = !Directory.Exists("LogAutoAddRewards");
				if (flag)
				{
					Directory.CreateDirectory("LogAutoAddRewards");
				}
				using (StreamWriter streamWriter = new StreamWriter(new FileStream("LogAutoAddRewards\\forcewar_" + DateTime.Now.ToString("yyyy_MM_dd") + ".txt", FileMode.Append, FileAccess.Write, FileShare.Read)))
				{
					streamWriter.Write(string.Concat(new object[]
					{
						DateTime.Now,
						" ",
						Txt,
						"\r\n"
					}));
				}
			}
			catch
			{
			}
		}

		// Token: 0x060007D2 RID: 2002 RVA: 0x00051C6C File Offset: 0x0004FE6C
		public static void log_gaysatthuong(string Txt)
		{
			try
			{
				bool flag = !Directory.Exists("LogBugGame");
				if (flag)
				{
					Directory.CreateDirectory("LogBugGame");
				}
				using (StreamWriter streamWriter = new StreamWriter(new FileStream("LogBugGame\\log_gaysatthuong_" + DateTime.Now.ToString("yyyy_MM_dd") + ".txt", FileMode.Append, FileAccess.Write, FileShare.Read)))
				{
					streamWriter.Write(string.Concat(new object[]
					{
						DateTime.Now,
						" ",
						Txt,
						"\r\n"
					}));
				}
			}
			catch
			{
			}
		}

		// Token: 0x060007D3 RID: 2003 RVA: 0x00051D30 File Offset: 0x0004FF30
		public static void log_checkloi(string Txt)
		{
			try
			{
				bool flag = !Directory.Exists("LogBugGame");
				if (flag)
				{
					Directory.CreateDirectory("LogBugGame");
				}
				using (StreamWriter streamWriter = new StreamWriter(new FileStream("LogBugGame\\log_loigame_" + DateTime.Now.ToString("yyyy_MM_dd") + ".txt", FileMode.Append, FileAccess.Write, FileShare.Read)))
				{
					streamWriter.Write(string.Concat(new object[]
					{
						DateTime.Now,
						" ",
						Txt,
						"\r\n"
					}));
				}
			}
			catch
			{
			}
		}

		// Token: 0x060007D4 RID: 2004 RVA: 0x00051DF4 File Offset: 0x0004FFF4
		public static void logchangeskill(string Txt)
		{
			try
			{
				bool flag = !Directory.Exists("LogBugGame");
				if (flag)
				{
					Directory.CreateDirectory("LogBugGame");
				}
				using (StreamWriter streamWriter = new StreamWriter(new FileStream("LogBugGame\\log_ChangeSkill_" + DateTime.Now.ToString("yyyy_MM_dd") + ".txt", FileMode.Append, FileAccess.Write, FileShare.Read)))
				{
					streamWriter.Write(string.Concat(new object[]
					{
						DateTime.Now,
						" ",
						Txt,
						"\r\n"
					}));
				}
			}
			catch
			{
			}
		}

		// Token: 0x060007D5 RID: 2005 RVA: 0x00051EB8 File Offset: 0x000500B8
		public static void log_opentrigger_overtime(string Txt)
		{
			try
			{
				bool flag = !Directory.Exists("LogBugGame");
				if (flag)
				{
					Directory.CreateDirectory("LogBugGame");
				}
				using (StreamWriter streamWriter = new StreamWriter(new FileStream("LogBugGame\\log_opentriger_overtime_" + DateTime.Now.ToString("yyyy_MM_dd") + ".txt", FileMode.Append, FileAccess.Write, FileShare.Read)))
				{
					streamWriter.Write(string.Concat(new object[]
					{
						DateTime.Now,
						" ",
						Txt,
						"\r\n"
					}));
				}
			}
			catch
			{
			}
		}

		// Token: 0x060007D6 RID: 2006 RVA: 0x00051F7C File Offset: 0x0005017C
		public static void log_loidelpill(string Txt)
		{
			try
			{
				bool flag = !Directory.Exists("LogBugGame");
				if (flag)
				{
					Directory.CreateDirectory("LogBugGame");
				}
				using (StreamWriter streamWriter = new StreamWriter(new FileStream("LogBugGame\\log_loidelpill_" + DateTime.Now.ToString("yyyy_MM_dd") + ".txt", FileMode.Append, FileAccess.Write, FileShare.Read)))
				{
					streamWriter.Write(string.Concat(new object[]
					{
						DateTime.Now,
						" ",
						Txt,
						"\r\n"
					}));
				}
			}
			catch
			{
			}
		}

		// Token: 0x060007D7 RID: 2007 RVA: 0x00052040 File Offset: 0x00050240
		public static void log_loigetpill(string Txt)
		{
			try
			{
				bool flag = !Directory.Exists("LogBugGame");
				if (flag)
				{
					Directory.CreateDirectory("LogBugGame");
				}
				using (StreamWriter streamWriter = new StreamWriter(new FileStream("LogBugGame\\log_loigetpill_" + DateTime.Now.ToString("yyyy_MM_dd") + ".txt", FileMode.Append, FileAccess.Write, FileShare.Read)))
				{
					streamWriter.Write(string.Concat(new object[]
					{
						DateTime.Now,
						" ",
						Txt,
						"\r\n"
					}));
				}
			}
			catch
			{
			}
		}

		// Token: 0x060007D8 RID: 2008 RVA: 0x00052104 File Offset: 0x00050304
		public static void log_bug_GD(string Txt)
		{
			try
			{
				bool flag = !Directory.Exists("LogBugGame");
				if (flag)
				{
					Directory.CreateDirectory("LogBugGame");
				}
				using (StreamWriter streamWriter = new StreamWriter(new FileStream("LogBugGame\\Bug_GiaoDich_" + DateTime.Now.ToString("yyyy_MM_dd") + ".txt", FileMode.Append, FileAccess.Write, FileShare.Read)))
				{
					streamWriter.Write(string.Concat(new object[]
					{
						DateTime.Now,
						" ",
						Txt,
						"\r\n"
					}));
				}
			}
			catch
			{
			}
		}

		// Token: 0x060007D9 RID: 2009 RVA: 0x000521C8 File Offset: 0x000503C8
		public static void log_Bug_OpDo(string Txt)
		{
			try
			{
				bool flag = !Directory.Exists("LogBugGame");
				if (flag)
				{
					Directory.CreateDirectory("LogBugGame");
				}
				using (StreamWriter streamWriter = new StreamWriter(new FileStream("LogBugGame\\Bug_OpDo_" + DateTime.Now.ToString("yyyy_MM_dd") + ".txt", FileMode.Append, FileAccess.Write, FileShare.Read)))
				{
					streamWriter.Write(string.Concat(new object[]
					{
						DateTime.Now,
						" ",
						Txt,
						"\r\n"
					}));
				}
			}
			catch
			{
			}
		}

		// Token: 0x060007DA RID: 2010 RVA: 0x0005228C File Offset: 0x0005048C
		public static void log_bug_Seri(string Txt)
		{
			try
			{
				bool flag = !Directory.Exists("LogBugGame");
				if (flag)
				{
					Directory.CreateDirectory("LogBugGame");
				}
				using (StreamWriter streamWriter = new StreamWriter(new FileStream("LogBugGame\\Bug_ItemSeri_" + DateTime.Now.ToString("yyyy_MM_dd") + ".txt", FileMode.Append, FileAccess.Write, FileShare.Read)))
				{
					streamWriter.Write(string.Concat(new object[]
					{
						DateTime.Now,
						" ",
						Txt,
						"\r\n"
					}));
				}
			}
			catch
			{
			}
		}

		// Token: 0x060007DB RID: 2011 RVA: 0x00052350 File Offset: 0x00050550
		public static void log_BanUser(string Txt)
		{
			try
			{
				bool flag = !Directory.Exists("LogBugGame");
				if (flag)
				{
					Directory.CreateDirectory("LogBugGame");
				}
				using (StreamWriter streamWriter = new StreamWriter(new FileStream("LogBugGame\\Ban_UserAccount_" + DateTime.Now.ToString("yyyy_MM_dd") + ".txt", FileMode.Append, FileAccess.Write, FileShare.Read)))
				{
					streamWriter.Write(string.Concat(new object[]
					{
						DateTime.Now,
						" ",
						Txt,
						"\r\n"
					}));
				}
			}
			catch
			{
			}
		}

		// Token: 0x060007DC RID: 2012 RVA: 0x00052414 File Offset: 0x00050614
		public static void log_buggold(string Txt)
		{
			try
			{
				bool flag = !Directory.Exists("LogBugGame");
				if (flag)
				{
					Directory.CreateDirectory("LogBugGame");
				}
				using (StreamWriter streamWriter = new StreamWriter(new FileStream("LogBugGame\\log_buggold_" + DateTime.Now.ToString("yyyy_MM_dd") + ".txt", FileMode.Append, FileAccess.Write, FileShare.Read)))
				{
					streamWriter.Write(string.Concat(new object[]
					{
						DateTime.Now,
						" ",
						Txt,
						"\r\n"
					}));
				}
			}
			catch
			{
			}
		}

		// Token: 0x060007DD RID: 2013 RVA: 0x000524D8 File Offset: 0x000506D8
		public static void checkpacket(string Txt)
		{
			try
			{
				bool flag = !Directory.Exists("checkpacket");
				if (flag)
				{
					Directory.CreateDirectory("checkpacket");
				}
				using (StreamWriter streamWriter = new StreamWriter(new FileStream("checkpacket\\checkpacket_camsu_" + DateTime.Now.ToString("yyyy_MM_dd") + ".txt", FileMode.Append, FileAccess.Write, FileShare.Read)))
				{
					streamWriter.Write(string.Concat(new object[]
					{
						DateTime.Now,
						" ",
						Txt,
						"\r\n"
					}));
				}
			}
			catch
			{
			}
		}

		// Token: 0x060007DE RID: 2014 RVA: 0x0005259C File Offset: 0x0005079C
		public static void commanddelitem(string Txt)
		{
			try
			{
				bool flag = !Directory.Exists("log_Command");
				if (flag)
				{
					Directory.CreateDirectory("log_Command");
				}
				using (StreamWriter streamWriter = new StreamWriter(new FileStream("log_Command\\CommandDelItem_" + DateTime.Now.ToString("yyyy_MM_dd") + ".txt", FileMode.Append, FileAccess.Write, FileShare.Read)))
				{
					streamWriter.Write(string.Concat(new object[]
					{
						DateTime.Now,
						" ",
						Txt,
						"\r\n"
					}));
				}
			}
			catch
			{
			}
		}

		// Token: 0x060007DF RID: 2015 RVA: 0x00052660 File Offset: 0x00050860
		public static void logcuonghoaitem(string Txt)
		{
			try
			{
				bool flag = !Directory.Exists("LogUpgradeItem");
				if (flag)
				{
					Directory.CreateDirectory("LogUpgradeItem");
				}
				using (StreamWriter streamWriter = new StreamWriter(new FileStream("LogUpgradeItem\\CH_ITEM.txt", FileMode.Append, FileAccess.Write, FileShare.Read)))
				{
					streamWriter.Write(string.Concat(new object[]
					{
						DateTime.Now,
						" ",
						Txt,
						"\r\n"
					}));
				}
			}
			catch
			{
			}
		}

		// Token: 0x060007E0 RID: 2016 RVA: 0x00052708 File Offset: 0x00050908
		public static void lognangcapthanchau(string Txt)
		{
			try
			{
				bool flag = !Directory.Exists("LogUpgradeItem");
				if (flag)
				{
					Directory.CreateDirectory("LogUpgradeItem");
				}
				using (StreamWriter streamWriter = new StreamWriter(new FileStream("LogUpgradeItem\\NangCapThanChau.txt", FileMode.Append, FileAccess.Write, FileShare.Read)))
				{
					streamWriter.Write(string.Concat(new object[]
					{
						DateTime.Now,
						" ",
						Txt,
						"\r\n"
					}));
				}
			}
			catch
			{
			}
		}

		// Token: 0x060007E1 RID: 2017 RVA: 0x000527B0 File Offset: 0x000509B0
		public static void logcuonghoaaochoang(string Txt)
		{
			try
			{
				bool flag = !Directory.Exists("LogUpgradeItem");
				if (flag)
				{
					Directory.CreateDirectory("LogUpgradeItem");
				}
				using (StreamWriter streamWriter = new StreamWriter(new FileStream("LogUpgradeItem\\CH_AoChoang.txt", FileMode.Append, FileAccess.Write, FileShare.Read)))
				{
					streamWriter.Write(string.Concat(new object[]
					{
						DateTime.Now,
						" ",
						Txt,
						"\r\n"
					}));
				}
			}
			catch
			{
			}
		}

		// Token: 0x060007E2 RID: 2018 RVA: 0x00052858 File Offset: 0x00050A58
		public static void gmtools(string Txt, int Type)
		{
			try
			{
				bool flag = Type != 321;
				if (flag)
				{
					bool flag2 = !Directory.Exists("log_GM");
					if (flag2)
					{
						Directory.CreateDirectory("log_GM");
					}
					using (StreamWriter streamWriter = new StreamWriter(new FileStream("log_GM\\GM_TOOLS_" + DateTime.Now.ToString("yyyy_MM_dd") + ".txt", FileMode.Append, FileAccess.Write, FileShare.Read)))
					{
						streamWriter.Write(string.Concat(new object[]
						{
							DateTime.Now,
							" ",
							Txt,
							"\r\n"
						}));
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x060007E3 RID: 2019 RVA: 0x00052930 File Offset: 0x00050B30
		public static void shopTxtLog(string string_0)
		{
			try
			{
				bool flag = !Directory.Exists("logs");
				if (flag)
				{
					Directory.CreateDirectory("logs");
				}
				using (StreamWriter streamWriter = new StreamWriter(new FileStream("logs\\NPC商店日志_" + DateTime.Now.ToString("yyyy_MM_dd") + ".log", FileMode.Append, FileAccess.Write, FileShare.Read)))
				{
					streamWriter.Write(DateTime.Now.ToString() + " " + string_0 + "\r\n");
				}
			}
			catch
			{
			}
		}

		// Token: 0x060007E4 RID: 2020 RVA: 0x000529E4 File Offset: 0x00050BE4
		public static void kickid(string string_0)
		{
			try
			{
				bool flag = !Directory.Exists("logs");
				if (flag)
				{
					Directory.CreateDirectory("logs");
				}
				using (StreamWriter streamWriter = new StreamWriter(new FileStream("logs\\踢号日志_" + DateTime.Now.ToString("yyyy_MM_dd") + ".log", FileMode.Append, FileAccess.Write, FileShare.Read)))
				{
					streamWriter.Write(DateTime.Now.ToString() + " " + string_0 + "\r\n");
				}
			}
			catch
			{
			}
		}

		// Token: 0x060007E5 RID: 2021 RVA: 0x00052A98 File Offset: 0x00050C98
		public static void UseItemLog(string string_0)
		{
			try
			{
				bool flag = !Directory.Exists("logs");
				if (flag)
				{
					Directory.CreateDirectory("logs");
				}
				using (StreamWriter streamWriter = new StreamWriter(new FileStream("logs\\ItemUse日志_" + DateTime.Now.ToString("yyyy_MM_dd") + ".log", FileMode.Append, FileAccess.Write, FileShare.Read)))
				{
					streamWriter.Write(DateTime.Now.ToString() + " " + string_0 + "\r\n");
				}
			}
			catch
			{
			}
		}

		// Token: 0x060007E6 RID: 2022 RVA: 0x00052B4C File Offset: 0x00050D4C
		public static void HCItemLog(string string_0)
		{
			try
			{
				bool flag = !Directory.Exists("logs");
				if (flag)
				{
					Directory.CreateDirectory("logs");
				}
				using (StreamWriter streamWriter = new StreamWriter(new FileStream("logs\\合成CuongHoa日志_" + DateTime.Now.ToString("yyyy_MM_dd") + ".log", FileMode.Append, FileAccess.Write, FileShare.Read)))
				{
					streamWriter.Write(DateTime.Now.ToString() + " " + string_0 + "\r\n");
				}
			}
			catch
			{
			}
		}

		// Token: 0x060007E7 RID: 2023 RVA: 0x00052C00 File Offset: 0x00050E00
		public static void WGTxtLog(string string_0)
		{
			try
			{
				bool flag = !Directory.Exists("logs");
				if (flag)
				{
					Directory.CreateDirectory("logs");
				}
				using (StreamWriter streamWriter = new StreamWriter(new FileStream("logs\\外挂检测_" + DateTime.Now.ToString("yyyy_MM_dd") + ".log", FileMode.Append, FileAccess.Write, FileShare.Read)))
				{
					streamWriter.Write(DateTime.Now.ToString() + " " + string_0 + "\r\n");
				}
			}
			catch
			{
			}
		}

		// Token: 0x060007E8 RID: 2024 RVA: 0x00052CB4 File Offset: 0x00050EB4
		public static void FileTxtLog(string string_0)
		{
			try
			{
				bool flag = !Directory.Exists("logs");
				if (flag)
				{
					Directory.CreateDirectory("logs");
				}
				using (StreamWriter streamWriter = new StreamWriter(new FileStream("logs\\NhatKyThietLapSaiLam_" + DateTime.Now.ToString("yyyy_MM_dd") + ".log", FileMode.Append, FileAccess.Write, FileShare.Read)))
				{
					streamWriter.Write(DateTime.Now.ToString() + " " + string_0 + "\r\n");
				}
			}
			catch
			{
			}
		}

		// Token: 0x060007E9 RID: 2025 RVA: 0x00052D68 File Offset: 0x00050F68
		public static void RegLog(string string_0)
		{
			try
			{
				bool flag = !Directory.Exists("logs");
				if (flag)
				{
					Directory.CreateDirectory("logs");
				}
				using (StreamWriter streamWriter = new StreamWriter(new FileStream("logs\\硬件ID.txt", FileMode.Append, FileAccess.Write, FileShare.Read)))
				{
					streamWriter.Write(DateTime.Now.ToString() + " " + string_0 + "\r\n");
				}
			}
			catch
			{
			}
		}

		// Token: 0x060007EA RID: 2026 RVA: 0x00052E00 File Offset: 0x00051000
		public static void pzTxtLog(string string_0)
		{
			try
			{
				bool flag = !Directory.Exists("logs");
				if (flag)
				{
					Directory.CreateDirectory("logs");
				}
				using (StreamWriter streamWriter = new StreamWriter(new FileStream("logs\\BangChien日志_" + DateTime.Now.ToString("yyyy_MM_dd") + ".log", FileMode.Append, FileAccess.Write, FileShare.Read)))
				{
					streamWriter.Write(DateTime.Now.ToString() + " " + string_0 + "\r\n");
				}
			}
			catch
			{
			}
		}

		// Token: 0x060007EB RID: 2027 RVA: 0x00052EB4 File Offset: 0x000510B4
		public static void cfzTxtLog(string string_0)
		{
			try
			{
				bool flag = !Directory.Exists("logs");
				if (flag)
				{
					Directory.CreateDirectory("logs");
				}
				using (StreamWriter streamWriter = new StreamWriter(new FileStream("logs\\非法VatPham日志_" + DateTime.Now.ToString("yyyy_MM_dd") + ".log", FileMode.Append, FileAccess.Write, FileShare.Read)))
				{
					streamWriter.Write(DateTime.Now.ToString() + " " + string_0 + "\r\n");
				}
			}
			catch
			{
			}
		}

		// Token: 0x060007EC RID: 2028 RVA: 0x00052F68 File Offset: 0x00051168
		public static void zhtfTxtLog(string string_0)
		{
			try
			{
				bool flag = !Directory.Exists("logs");
				if (flag)
				{
					Directory.CreateDirectory("logs");
				}
				using (StreamWriter streamWriter = new StreamWriter(new FileStream("logs\\帐号停封日志_" + DateTime.Now.ToString("yyyy_MM_dd") + ".log", FileMode.Append, FileAccess.Write, FileShare.Read)))
				{
					streamWriter.Write(DateTime.Now.ToString() + " " + string_0 + "\r\n");
				}
			}
			catch
			{
			}
		}

		// Token: 0x060007ED RID: 2029 RVA: 0x0005301C File Offset: 0x0005121C
		public static void FileCQTxtLog(string string_0)
		{
			try
			{
				bool flag = !Directory.Exists("logs");
				if (flag)
				{
					Directory.CreateDirectory("logs");
				}
				using (StreamWriter streamWriter = new StreamWriter(new FileStream("logs\\CQLog_" + DateTime.Now.ToString("yyyy_MM_dd") + ".log", FileMode.Append, FileAccess.Write, FileShare.Read)))
				{
					streamWriter.Write(DateTime.Now.ToString() + " " + string_0 + "\r\n");
				}
			}
			catch
			{
			}
		}

		// Token: 0x060007EE RID: 2030 RVA: 0x000530D0 File Offset: 0x000512D0
		public static void FileLoninTxtLog(string string_0)
		{
			try
			{
				bool flag = !Directory.Exists("logs");
				if (flag)
				{
					Directory.CreateDirectory("logs");
				}
				using (StreamWriter streamWriter = new StreamWriter(new FileStream("logs\\Login日志_" + DateTime.Now.ToString("yyyy_MM_dd") + ".log", FileMode.Append, FileAccess.Write, FileShare.Read)))
				{
					streamWriter.Write(DateTime.Now.ToString() + " " + string_0 + "\r\n");
				}
			}
			catch
			{
			}
		}

		// Token: 0x060007EF RID: 2031 RVA: 0x00053184 File Offset: 0x00051384
		public static void FileDropItmeTxtLog(string string_0)
		{
			try
			{
				bool flag = !Directory.Exists("logs");
				if (flag)
				{
					Directory.CreateDirectory("logs");
				}
				using (StreamWriter streamWriter = new StreamWriter(new FileStream("logs\\DropItme_" + DateTime.Now.ToString("yyyy_MM_dd") + ".log", FileMode.Append, FileAccess.Write, FileShare.Read)))
				{
					streamWriter.Write(DateTime.Now.ToString() + " " + string_0 + "\r\n");
				}
			}
			catch
			{
			}
		}

		// Token: 0x060007F0 RID: 2032 RVA: 0x00053238 File Offset: 0x00051438
		public static void FileItmeTxtLog(string string_0)
		{
			try
			{
				bool flag = !Directory.Exists("logs");
				if (flag)
				{
					Directory.CreateDirectory("logs");
				}
				using (StreamWriter streamWriter = new StreamWriter(new FileStream("logs\\ItmeLog_" + DateTime.Now.ToString("yyyy_MM_dd") + ".log", FileMode.Append, FileAccess.Write, FileShare.Read)))
				{
					streamWriter.Write(DateTime.Now.ToString() + " " + string_0 + "\r\n");
				}
			}
			catch
			{
			}
		}

		// Token: 0x060007F1 RID: 2033 RVA: 0x000532EC File Offset: 0x000514EC
		public static void FileBugTxtLog(string string_0)
		{
			try
			{
				bool flag = !Directory.Exists("logs");
				if (flag)
				{
					Directory.CreateDirectory("logs");
				}
				using (StreamWriter streamWriter = new StreamWriter(new FileStream("logs\\BugLog_" + DateTime.Now.ToString("yyyy_MM_dd") + ".txt", FileMode.Append, FileAccess.Write, FileShare.Read)))
				{
					streamWriter.Write(DateTime.Now.ToString() + " " + string_0 + "\r\n");
				}
			}
			catch
			{
			}
		}

		// Token: 0x060007F2 RID: 2034 RVA: 0x000533A0 File Offset: 0x000515A0
		public static void FilePakTxtLog(string string_0)
		{
			try
			{
				bool flag = !Directory.Exists("logs");
				if (flag)
				{
					Directory.CreateDirectory("logs");
				}
				using (StreamWriter streamWriter = new StreamWriter(new FileStream("logs\\封Package_" + DateTime.Now.ToString("yyyy_MM_dd") + ".txt", FileMode.Append, FileAccess.Write, FileShare.Read)))
				{
					streamWriter.Write(DateTime.Now.ToString() + " " + string_0 + "\r\n");
				}
			}
			catch
			{
			}
		}

		// Token: 0x060007F3 RID: 2035 RVA: 0x00053454 File Offset: 0x00051654
		public static void SeveTxtLog(string string_0)
		{
			try
			{
				bool flag = !Directory.Exists("logs");
				if (flag)
				{
					Directory.CreateDirectory("logs");
				}
				using (StreamWriter streamWriter = new StreamWriter(new FileStream("logs\\存档_" + DateTime.Now.ToString("yyyy_MM_dd") + ".txt", FileMode.Append, FileAccess.Write, FileShare.Read)))
				{
					streamWriter.Write(DateTime.Now.ToString() + " " + string_0 + "\r\n");
				}
			}
			catch
			{
			}
		}

		// Token: 0x060007F4 RID: 2036 RVA: 0x00002F6D File Offset: 0x0000116D
		public static void MsGLog(string string_0)
		{
		}

		// Token: 0x060007F5 RID: 2037 RVA: 0x0000455B File Offset: 0x0000275B
		internal static string log_auto_AddReward(string v)
		{
			throw new NotImplementedException();
		}
	}
}
