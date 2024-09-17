using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;
using LuaInterface;

namespace RxjhServer
{
	// Token: 0x020000A3 RID: 163
	public class ScriptClass
	{
		// Token: 0x06000F4E RID: 3918 RVA: 0x0015391C File Offset: 0x00151B1C
		public ScriptClass()
		{
			this.DangKy_ScriptAPI();
			this.ScriptMenu = Application.StartupPath + "\\Script";
			this.GetUrlDirectory(this.ScriptMenu);
			Form1.WriteLine(2, "Tăng thêm kịch bản gốc hoàn thành");
			this.RegisterEvent();
		}

		// Token: 0x06000F4F RID: 3919 RVA: 0x001539A4 File Offset: 0x00151BA4
		public void RegisterEvent()
		{
			this.MoRaVatPhamEvent = this.pLuaVM.GetFunction("OpenItmeTrigGer");
			this.QuaiVatTuVongEvent = this.pLuaVM.GetFunction("DestroyMonster");
			this.ExchangeItemEvent = this.pLuaVM.GetFunction("ExchangeItem");
		}

		// Token: 0x06000F50 RID: 3920 RVA: 0x001539F4 File Offset: 0x00151BF4
		public void SetUrlFile(string string_54)
		{
			bool flag = Buffer.IsEquals(Path.GetExtension(string_54), ".lua");
			if (flag)
			{
				try
				{
					this.pLuaVM.DoFile(string_54);
				}
				catch (Exception ex)
				{
					Console.WriteLine(ex.Message);
					Form1.WriteLine(2, "LuaScripterror" + ex.Message);
				}
			}
		}

		// Token: 0x06000F51 RID: 3921 RVA: 0x00153A64 File Offset: 0x00151C64
		public void GetUrlDirectory(string string_54)
		{
			bool flag = Directory.Exists(string_54);
			if (flag)
			{
				string[] files = Directory.GetFiles(string_54);
				foreach (string text in files)
				{
					try
					{
						this.SetUrlFile(text);
					}
					catch (Exception ex)
					{
						Console.Write(ex);
					}
				}
				this.GetUrlDirectoryS(string_54);
			}
		}

		// Token: 0x06000F52 RID: 3922 RVA: 0x00153AD0 File Offset: 0x00151CD0
		public void GetUrlDirectoryS(string string_54)
		{
			string[] directories = Directory.GetDirectories(string_54);
			foreach (string text in directories)
			{
				this.GetUrlDirectory(text);
			}
		}

		// Token: 0x06000F53 RID: 3923 RVA: 0x00153B04 File Offset: 0x00151D04
		public void KhoiTao_FuctionName()
		{
			this.SendThe6TurnSkillBook(1, 1);
			this.SendTheSevenTurnSkillBook(1, 1);
			this.SendThe8TurnSkillBook(1, 1);
			this.SendNineTurnSkillBook(1, 1);
			this.CapNhat_HP_MP_SP(1);
			this.XoaBoNhiemVu_VatPham(1, 1, 1);
			this.CheckTheNumberOfTaskItems(1, 1, 1);
			this.TinhToan_NhanVatCoBan_DuLieu(1);
			this.LearningSkillsTips(1);
			this.ThietLapNhanVat_NguyenBao(1, 1, 1);
			this.ThietLapNhanVat_ThanhVien(1, 1);
			this.ThietLapNhanVat_ThanhVienVIP(1, 1);
			this.ThietLapLevelOnlineLanDau(1, 1);
			this.ItemUse(1, 1, 1);
			this.XoaBo_VatPham(1, 1, 1);
			this.GetPackagedItems(1, 1);
			this.HocTapThangThien_MartialArtsBook(1, 1, 1);
			this.KhoiTaoBanDau_ChungToiDa_TrangBiVatPham(1);
			this.UpdateKinhNghiemVaTraiNghiem(1);
			this.UpdateMoneyAndWeight(1);
			this.UpdateMartialArtsAndStatus(1);
			this.NewLearningQigong(1, 1);
			this.CharacterToProfession(1, 1, 1);
			this.GetParcelVacancyPosition(1);
			this.GetParcelVacancyPositionGroup(1, 1);
			this.GetTaskStage(1, 1);
			this.GetWorldItme(0);
			this.GetPlayerThis(1);
			this.AddItemScript(1, 1, 1, 1);
			this.ObtainQuestItems(1, 1, 1);
			this.IncreaseItemWithAttributes(1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1);
			this.TaskPromptDataSending(1, 1, 1, 1);
			this.HeThongNhacNho(1, "1", 1, "1");
			this.SetTaskData(1, 1, 1);
			this.LearningSkills(1, 1, 1);
			this.ThemVao_TrangThaiVatPham(1, 1, 1, 1, 1, 1);
			this.GuiThongBao("1", 1);
			this.GetParcelVacancyNumber(1);
			this.GetPlayer_Name(1);
			this.GetPlayer_Level(1);
			this.GetPlayer_Job(1);
			this.GetPlayer_Zx(1);
			this.GetPlayer_Job_Level(1);
			this.GetPlayer_Qigong_Point(1);
			this.SetPlayer_Money(1, 1);
			this.GetPlayer_Sex(1);
			this.GetPlayer_Wx(1);
			this.SetPlayer_Wx(1, 0);
			this.GetWorldItme_Level(0);
			this.GetWorldItme_Zx(0);
			this.GetWorldItme_Reside1(0);
			this.GetWorldItme_Job_Level(0);
			this.SetPlayer_ExpErience(1, 0);
			this.GetPlayer_ExpErience(1);
		}

		// Token: 0x06000F54 RID: 3924 RVA: 0x00153D0C File Offset: 0x00151F0C
		public void DangKy_ScriptAPI()
		{
			int num = 0;
			try
			{
				num = 1;
				this.KhoiTao_FuctionName();
				this.pLuaVM = new Lua();
				num = 2;
				this.pLuaVM.RegisterFunction("SendMissionMsg", this, base.GetType().GetMethod(this.string_27));
				num = 3;
				this.pLuaVM.RegisterFunction("SendSysMsg", this, base.GetType().GetMethod(this.string_28));
				num = 9990;
				this.pLuaVM.RegisterFunction("SendKongfuMsg", this, base.GetType().GetMethod(this.string_4));
				this.pLuaVM.RegisterFunction("SendNoticeMsg", this, base.GetType().GetMethod(this.string_35));
				this.pLuaVM.RegisterFunction("AddQuest", this, base.GetType().GetMethod(this.string_29));
				this.pLuaVM.RegisterFunction("AddMission", this, base.GetType().GetMethod(this.string_29));
				this.pLuaVM.RegisterFunction("AddStKongfu", this, base.GetType().GetMethod(this.string_11));
				this.pLuaVM.RegisterFunction("AddQigong", this, base.GetType().GetMethod(this.string_16));
				this.pLuaVM.RegisterFunction("AddSkill", this, base.GetType().GetMethod(this.string_30));
				this.pLuaVM.RegisterFunction("AddSkillBook6", this, base.GetType().GetMethod(this.string_31));
				this.pLuaVM.RegisterFunction("AddSkillBook7", this, base.GetType().GetMethod(this.string_32));
				this.pLuaVM.RegisterFunction("AddSkillBook8", this, base.GetType().GetMethod(this.string_33));
				this.pLuaVM.RegisterFunction("AddSkillBook9", this, base.GetType().GetMethod(this.string_34));
				this.pLuaVM.RegisterFunction("AddSkillBook10", this, base.GetType().GetMethod("ADD_SACH_10"));
				this.pLuaVM.RegisterFunction("AddItme", this, base.GetType().GetMethod(this.string_23));
				this.pLuaVM.RegisterFunction("AddItmeProp", this, base.GetType().GetMethod(this.string_26));
				this.pLuaVM.RegisterFunction("DelItme", this, base.GetType().GetMethod(this.string_9));
				this.pLuaVM.RegisterFunction("AddQuestItme", this, base.GetType().GetMethod("GiaTangNhiemVu_VatPham"));
				this.pLuaVM.RegisterFunction("GetQuestItmeNum", this, base.GetType().GetMethod("KiemTraNhiemVu_VatPhamSoLuong"));
				this.pLuaVM.RegisterFunction("DelQuestItme", this, base.GetType().GetMethod(this.string_1));
				this.pLuaVM.RegisterFunction("GetWorldItme", this, base.GetType().GetMethod(this.string_21));
				this.pLuaVM.RegisterFunction("GetPlayer", this, base.GetType().GetMethod(this.string_22));
				this.pLuaVM.RegisterFunction("GetQuestLevel", this, base.GetType().GetMethod(this.string_20));
				this.pLuaVM.RegisterFunction("GetPackage", this, base.GetType().GetMethod(this.string_18));
				this.pLuaVM.RegisterFunction("GetPackagenum", this, base.GetType().GetMethod(this.string_37));
				this.pLuaVM.RegisterFunction("GetPakItemNum", this, base.GetType().GetMethod("GetTheNumberOfPackageItems"));
				this.pLuaVM.RegisterFunction("GetPakItmesx", this, base.GetType().GetMethod("GetPakItmesx"));
				this.pLuaVM.RegisterFunction("GetPackages", this, base.GetType().GetMethod(this.string_19));
				this.pLuaVM.RegisterFunction("GetPakItme", this, base.GetType().GetMethod(this.string_10));
				this.pLuaVM.RegisterFunction("GetQuestItme", this, base.GetType().GetMethod(this.string_24));
				this.pLuaVM.RegisterFunction("SetPlayerTransfer", this, base.GetType().GetMethod(this.string_17));
				this.pLuaVM.RegisterFunction("SetQigong", this, base.GetType().GetMethod(this.string_16));
				this.pLuaVM.RegisterFunction("SetPlayerLevel", this, base.GetType().GetMethod(this.string_7));
				this.pLuaVM.RegisterFunction("SetPlayerVIP", this, base.GetType().GetMethod(this.string_6));
				this.pLuaVM.RegisterFunction("SetPlayerRxpiont", this, base.GetType().GetMethod(this.string_5));
				this.pLuaVM.RegisterFunction("UpGongFu", this, base.GetType().GetMethod(this.string_15));
				this.pLuaVM.RegisterFunction("UpMoney", this, base.GetType().GetMethod(this.string_14));
				this.pLuaVM.RegisterFunction("UpExp", this, base.GetType().GetMethod(this.string_13));
				this.pLuaVM.RegisterFunction("UpYzbItme", this, base.GetType().GetMethod(this.string_12));
				this.pLuaVM.RegisterFunction("UpUseItme", this, base.GetType().GetMethod(this.string_8));
				this.pLuaVM.RegisterFunction("CheckQitemNum", this, base.GetType().GetMethod(this.string_2));
				this.pLuaVM.RegisterFunction("UpHpMpSp", this, base.GetType().GetMethod(this.string_0));
				this.pLuaVM.RegisterFunction("UpPlayerBase", this, base.GetType().GetMethod(this.string_3));
				this.pLuaVM.RegisterFunction("AddStateItems", this, base.GetType().GetMethod(this.string_36));
				this.pLuaVM.RegisterFunction("GetTitleDrug", this, base.GetType().GetMethod("GetTitleDrug"));
				this.pLuaVM.RegisterFunction("Hfgwuqi", this, base.GetType().GetMethod("checkEquipSpecialWeapons"));
				this.pLuaVM.RegisterFunction("Hfgzhuanzhi", this, base.GetType().GetMethod("UpgradeSpecialWeapons"));
				this.pLuaVM.RegisterFunction("SetActivate", this, base.GetType().GetMethod("SetActivate"));
				this.pLuaVM.RegisterFunction("AddBonus", this, base.GetType().GetMethod("ThietLapNhanVat_Bonus"));
				num = 4;
				this.pLuaVM.RegisterFunction("GetPlayer_Name", this, base.GetType().GetMethod(this.string_38));
				this.pLuaVM.RegisterFunction("GetPlayer_Level", this, base.GetType().GetMethod(this.string_39));
				this.pLuaVM.RegisterFunction("GetPlayer_Job", this, base.GetType().GetMethod(this.string_40));
				this.pLuaVM.RegisterFunction("GetPlayer_Zx", this, base.GetType().GetMethod(this.string_41));
				this.pLuaVM.RegisterFunction("GetPlayer_Job_Level", this, base.GetType().GetMethod(this.string_42));
				this.pLuaVM.RegisterFunction("GetPlayer_Qigong_Point", this, base.GetType().GetMethod(this.string_43));
				this.pLuaVM.RegisterFunction("GetPlayer_Sex", this, base.GetType().GetMethod(this.string_45));
				this.pLuaVM.RegisterFunction("SetPlayer_Money", this, base.GetType().GetMethod(this.string_44));
				this.pLuaVM.RegisterFunction("GetPlayer_Wx", this, base.GetType().GetMethod(this.string_46));
				this.pLuaVM.RegisterFunction("SetPlayer_Wx", this, base.GetType().GetMethod(this.string_47));
				num = 5;
				this.pLuaVM.RegisterFunction("GetWorldItme_Level", this, base.GetType().GetMethod(this.string_48));
				this.pLuaVM.RegisterFunction("GetWorldItme_Zx", this, base.GetType().GetMethod(this.string_49));
				this.pLuaVM.RegisterFunction("GetWorldItme_Reside1", this, base.GetType().GetMethod(this.string_50));
				this.pLuaVM.RegisterFunction("GetWorldItme_Job_Level", this, base.GetType().GetMethod(this.string_51));
				this.pLuaVM.RegisterFunction("SetPlayer_ExpErience", this, base.GetType().GetMethod(this.string_52));
				this.pLuaVM.RegisterFunction("GetPlayer_ExpErience", this, base.GetType().GetMethod(this.string_53));
				this.pLuaVM.RegisterFunction("GetLimitDays", this, base.GetType().GetMethod("GetLimitDays"));
				this.pLuaVM.RegisterFunction("AddLimitDays", this, base.GetType().GetMethod("AddLimitDays"));
				this.pLuaVM.RegisterFunction("RemoveLimitDays", this, base.GetType().GetMethod("RemoveLimitDays"));
			}
			catch (Exception ex)
			{
				Form1.WriteLine(2, num + "| DangKy_ScriptAPI error -" + ex.Message);
			}
		}

		// Token: 0x06000F55 RID: 3925 RVA: 0x001546C4 File Offset: 0x001528C4
		public bool GetLimitDays(int UserWorldId, int idquest, int count = 1, bool showMsg = true)
		{
			int num = 0;
			Players players;
			bool flag = World.allConnectedChars.TryGetValue(UserWorldId, out players);
			if (flag)
			{
				string[] array = players.FLD_GioiHanMoiNgay.Split(new char[] { ';' });
				for (int i = 0; i < array.Length; i++)
				{
					bool flag2 = idquest.ToString() == array[i];
					if (flag2)
					{
						num++;
					}
				}
				if (showMsg)
				{
					players.HeThongNhacNho(string.Concat(new object[] { "Đã hoàn thành: ", num, "/", count, " Lần." }), 7, "");
				}
				bool flag3 = num >= count;
				if (flag3)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000F56 RID: 3926 RVA: 0x001547A0 File Offset: 0x001529A0
		public void AddLimitDays(int UserWorldId, int idquest, int count = 1)
		{
			Players players;
			bool flag = World.allConnectedChars.TryGetValue(UserWorldId, out players);
			if (flag)
			{
				for (int i = 0; i < count; i++)
				{
					Players players2 = players;
					players2.FLD_GioiHanMoiNgay = players2.FLD_GioiHanMoiNgay + idquest + ";";
				}
			}
		}

		// Token: 0x06000F57 RID: 3927 RVA: 0x001547F0 File Offset: 0x001529F0
		public void RemoveLimitDays(int UserWorldId, int idquest)
		{
			Players players;
			bool flag = World.allConnectedChars.TryGetValue(UserWorldId, out players);
			if (flag)
			{
				string text = "";
				string[] array = players.FLD_GioiHanMoiNgay.Split(new char[] { ';' });
				for (int i = 0; i < array.Length; i++)
				{
					bool flag2 = idquest.ToString() != array[i];
					if (flag2)
					{
						text = text + array[i] + ";";
					}
				}
				players.FLD_GioiHanMoiNgay = text;
			}
		}

		// Token: 0x06000F58 RID: 3928 RVA: 0x00154878 File Offset: 0x00152A78
		public void RemoveToanBoGioiHan(int UserWorldId)
		{
			Players players;
			bool flag = World.allConnectedChars.TryGetValue(UserWorldId, out players);
			if (flag)
			{
				players.FLD_GioiHanMoiNgay = "";
			}
		}

		// Token: 0x06000F59 RID: 3929 RVA: 0x001548A8 File Offset: 0x00152AA8
		public int GetWorldItme_Level(int int_0)
		{
			bool flag = int_0 == 0;
			int num;
			if (flag)
			{
				this.string_48 = new StackTrace().GetFrame(0).GetMethod().Name;
				num = 0;
			}
			else
			{
				ItmeClass itmeClass;
				bool flag2 = World.Itme.TryGetValue(int_0, out itmeClass);
				if (flag2)
				{
					num = itmeClass.FLD_LEVEL;
				}
				else
				{
					num = 0;
				}
			}
			return num;
		}

		// Token: 0x06000F5A RID: 3930 RVA: 0x00154900 File Offset: 0x00152B00
		public int GetTitleDrug(int UserWorldId, int ID)
		{
			Players players;
			bool flag = World.allConnectedChars.TryGetValue(UserWorldId, out players);
			if (flag)
			{
				bool flag2 = players.TitleDrug.ContainsKey(ID);
				if (flag2)
				{
					return ID;
				}
			}
			return 0;
		}

		// Token: 0x06000F5B RID: 3931 RVA: 0x0015493C File Offset: 0x00152B3C
		public int GetWorldItme_Zx(int int_0)
		{
			bool flag = int_0 == 0;
			int num;
			if (flag)
			{
				this.string_49 = new StackTrace().GetFrame(0).GetMethod().Name;
				num = 0;
			}
			else
			{
				ItmeClass itmeClass;
				bool flag2 = World.Itme.TryGetValue(int_0, out itmeClass);
				if (flag2)
				{
					num = itmeClass.FLD_ZX;
				}
				else
				{
					num = 0;
				}
			}
			return num;
		}

		// Token: 0x06000F5C RID: 3932 RVA: 0x00154994 File Offset: 0x00152B94
		public int GetWorldItme_Reside1(int int_0)
		{
			bool flag = int_0 == 0;
			int num;
			if (flag)
			{
				this.string_50 = new StackTrace().GetFrame(0).GetMethod().Name;
				num = 0;
			}
			else
			{
				ItmeClass itmeClass;
				bool flag2 = World.Itme.TryGetValue(int_0, out itmeClass);
				if (flag2)
				{
					num = itmeClass.FLD_RESIDE1;
				}
				else
				{
					num = 0;
				}
			}
			return num;
		}

		// Token: 0x06000F5D RID: 3933 RVA: 0x001549EC File Offset: 0x00152BEC
		public int GetWorldItme_Job_Level(int int_0)
		{
			bool flag = int_0 == 0;
			int num;
			if (flag)
			{
				this.string_51 = new StackTrace().GetFrame(0).GetMethod().Name;
				num = 0;
			}
			else
			{
				ItmeClass itmeClass;
				bool flag2 = World.Itme.TryGetValue(int_0, out itmeClass);
				if (flag2)
				{
					num = itmeClass.FLD_JOB_LEVEL;
				}
				else
				{
					num = 0;
				}
			}
			return num;
		}

		// Token: 0x06000F5E RID: 3934 RVA: 0x00154A44 File Offset: 0x00152C44
		public void SetPlayer_ExpErience(int UsserWorldID, int int_1)
		{
			bool flag = UsserWorldID == 1;
			if (flag)
			{
				this.string_52 = new StackTrace().GetFrame(0).GetMethod().Name;
			}
			else
			{
				Players players;
				bool flag2 = World.allConnectedChars.TryGetValue(UsserWorldID, out players);
				if (flag2)
				{
					players.Player_ExpErience += int_1;
					players.UpdateKinhNghiemVaTraiNghiem();
					players.UpdateKinhNghiemVaTraiNghiem();
					players.UpdateMartialArtsAndStatus();
				}
			}
		}

		// Token: 0x06000F5F RID: 3935 RVA: 0x00154AB0 File Offset: 0x00152CB0
		public int GetPlayer_ExpErience(int int_0)
		{
			bool flag = int_0 == 1;
			int num;
			if (flag)
			{
				this.string_53 = new StackTrace().GetFrame(0).GetMethod().Name;
				num = 0;
			}
			else
			{
				Players players;
				bool flag2 = World.allConnectedChars.TryGetValue(int_0, out players);
				if (flag2)
				{
					num = players.Player_ExpErience;
				}
				else
				{
					num = 0;
				}
			}
			return num;
		}

		// Token: 0x06000F60 RID: 3936 RVA: 0x00154B08 File Offset: 0x00152D08
		public void SetPlayer_Wx(int int_0, int int_1)
		{
			bool flag = int_0 == 1;
			if (flag)
			{
				this.string_47 = new StackTrace().GetFrame(0).GetMethod().Name;
			}
			else
			{
				Players players;
				bool flag2 = World.allConnectedChars.TryGetValue(int_0, out players);
				if (flag2)
				{
					players.Player_WuXun += int_1;
					players.UpdateKinhNghiemVaTraiNghiem();
					players.UpdateKinhNghiemVaTraiNghiem();
					players.UpdateMartialArtsAndStatus();
				}
			}
		}

		// Token: 0x06000F61 RID: 3937 RVA: 0x00154B74 File Offset: 0x00152D74
		public int GetPlayer_Wx(int int_0)
		{
			bool flag = int_0 == 1;
			int num;
			if (flag)
			{
				this.string_46 = new StackTrace().GetFrame(0).GetMethod().Name;
				num = 0;
			}
			else
			{
				Players players;
				bool flag2 = World.allConnectedChars.TryGetValue(int_0, out players);
				if (flag2)
				{
					num = players.Player_WuXun;
				}
				else
				{
					num = 0;
				}
			}
			return num;
		}

		// Token: 0x06000F62 RID: 3938 RVA: 0x00154BCC File Offset: 0x00152DCC
		public int GetPlayer_Sex(int int_0)
		{
			bool flag = int_0 == 1;
			int num;
			if (flag)
			{
				this.string_45 = new StackTrace().GetFrame(0).GetMethod().Name;
				num = 0;
			}
			else
			{
				Players players;
				bool flag2 = World.allConnectedChars.TryGetValue(int_0, out players);
				if (flag2)
				{
					num = players.Player_Sex;
				}
				else
				{
					num = 0;
				}
			}
			return num;
		}

		// Token: 0x06000F63 RID: 3939 RVA: 0x00154C24 File Offset: 0x00152E24
		public string GetPlayer_Name(int int_0)
		{
			bool flag = int_0 == 1;
			string text;
			if (flag)
			{
				this.string_38 = new StackTrace().GetFrame(0).GetMethod().Name;
				text = string.Empty;
			}
			else
			{
				Players players;
				bool flag2 = World.allConnectedChars.TryGetValue(int_0, out players);
				if (flag2)
				{
					text = players.UserName;
				}
				else
				{
					text = string.Empty;
				}
			}
			return text;
		}

		// Token: 0x06000F64 RID: 3940 RVA: 0x00154C84 File Offset: 0x00152E84
		public int GetPlayer_Qigong_Point(int int_0)
		{
			bool flag = int_0 == 1;
			int num;
			if (flag)
			{
				this.string_43 = new StackTrace().GetFrame(0).GetMethod().Name;
				num = 0;
			}
			else
			{
				Players players;
				bool flag2 = World.allConnectedChars.TryGetValue(int_0, out players);
				if (flag2)
				{
					num = players.Player_Qigong_point;
				}
				else
				{
					num = 0;
				}
			}
			return num;
		}

		// Token: 0x06000F65 RID: 3941 RVA: 0x00154CDC File Offset: 0x00152EDC
		public void SetPlayer_Money(int UserWorldID, int SoTien)
		{
			bool flag = UserWorldID == 1;
			if (flag)
			{
				this.string_44 = new StackTrace().GetFrame(0).GetMethod().Name;
			}
			else
			{
				Players players;
				bool flag2 = World.allConnectedChars.TryGetValue(UserWorldID, out players);
				if (flag2)
				{
					players.Player_Money += (long)SoTien;
				}
			}
		}

		// Token: 0x06000F66 RID: 3942 RVA: 0x00154D34 File Offset: 0x00152F34
		public int GetPlayer_Level(int int_0)
		{
			bool flag = int_0 == 1;
			int num;
			if (flag)
			{
				this.string_39 = new StackTrace().GetFrame(0).GetMethod().Name;
				num = 0;
			}
			else
			{
				Players players;
				bool flag2 = World.allConnectedChars.TryGetValue(int_0, out players);
				if (flag2)
				{
					num = players.Player_Level;
				}
				else
				{
					num = 0;
				}
			}
			return num;
		}

		// Token: 0x06000F67 RID: 3943 RVA: 0x00154D8C File Offset: 0x00152F8C
		public int GetPlayer_Job(int int_0)
		{
			bool flag = int_0 == 1;
			int num;
			if (flag)
			{
				this.string_40 = new StackTrace().GetFrame(0).GetMethod().Name;
				num = 0;
			}
			else
			{
				Players players;
				bool flag2 = World.allConnectedChars.TryGetValue(int_0, out players);
				if (flag2)
				{
					num = players.Player_Job;
				}
				else
				{
					num = 0;
				}
			}
			return num;
		}

		// Token: 0x06000F68 RID: 3944 RVA: 0x00154DE4 File Offset: 0x00152FE4
		public int GetPlayer_Zx(int int_0)
		{
			bool flag = int_0 == 1;
			int num;
			if (flag)
			{
				this.string_41 = new StackTrace().GetFrame(0).GetMethod().Name;
				num = 0;
			}
			else
			{
				Players players;
				bool flag2 = World.allConnectedChars.TryGetValue(int_0, out players);
				if (flag2)
				{
					num = players.Player_Zx;
				}
				else
				{
					num = 0;
				}
			}
			return num;
		}

		// Token: 0x06000F69 RID: 3945 RVA: 0x00154E3C File Offset: 0x0015303C
		public int GetPlayer_Job_Level(int int_0)
		{
			bool flag = int_0 == 1;
			int num;
			if (flag)
			{
				this.string_42 = new StackTrace().GetFrame(0).GetMethod().Name;
				num = 0;
			}
			else
			{
				Players players;
				bool flag2 = World.allConnectedChars.TryGetValue(int_0, out players);
				if (flag2)
				{
					num = players.Player_Job_leve;
				}
				else
				{
					num = 0;
				}
			}
			return num;
		}

		// Token: 0x06000F6A RID: 3946 RVA: 0x00154E94 File Offset: 0x00153094
		public void XoaBoNhiemVu_VatPham(int int_0, int int_1, int int_2)
		{
			bool flag = int_0 == 1;
			if (flag)
			{
				this.string_1 = new StackTrace().GetFrame(0).GetMethod().Name;
			}
			else
			{
				Players players;
				bool flag2 = World.allConnectedChars.TryGetValue(int_0, out players);
				if (flag2)
				{
					players.DelTaskItem(int_1, int_2);
				}
			}
		}

		// Token: 0x06000F6B RID: 3947 RVA: 0x00154EE8 File Offset: 0x001530E8
		public void TinhToan_NhanVatCoBan_DuLieu(int int_0)
		{
			bool flag = int_0 == 1;
			if (flag)
			{
				this.string_3 = new StackTrace().GetFrame(0).GetMethod().Name;
			}
			else
			{
				Players players;
				bool flag2 = World.allConnectedChars.TryGetValue(int_0, out players);
				if (flag2)
				{
					players.TinhToan_NhanVatCoBan_DuLieu();
				}
			}
		}

		// Token: 0x06000F6C RID: 3948 RVA: 0x00154F38 File Offset: 0x00153138
		public void CapNhat_HP_MP_SP(int int_0)
		{
			bool flag = int_0 == 1;
			if (flag)
			{
				this.string_0 = new StackTrace().GetFrame(0).GetMethod().Name;
			}
			else
			{
				Players players;
				bool flag2 = World.allConnectedChars.TryGetValue(int_0, out players);
				if (flag2)
				{
					players.CapNhat_HP_MP_SP();
				}
			}
		}

		// Token: 0x06000F6D RID: 3949 RVA: 0x00154F88 File Offset: 0x00153188
		public void UpgradeSpecialWeapons(int UserWorldId)
		{
			Players players;
			bool flag = World.allConnectedChars.TryGetValue(UserWorldId, out players);
			if (flag)
			{
				players.UpgradeSpecialWeapons();
			}
		}

		// Token: 0x06000F6E RID: 3950 RVA: 0x00154FB0 File Offset: 0x001531B0
		public void ADD_SACH_10(int UserWorldId, int vitri)
		{
			Players players;
			bool flag = World.allConnectedChars.TryGetValue(UserWorldId, out players);
			if (flag)
			{
				players.SendThe10TurnSkillBook();
			}
		}

		// Token: 0x06000F6F RID: 3951 RVA: 0x00154FD8 File Offset: 0x001531D8
		public bool checkEquipSpecialWeapons(int UserWorldId)
		{
			Players players;
			bool flag = World.allConnectedChars.TryGetValue(UserWorldId, out players);
			return flag && players.checkEquipSpecialWeapons();
		}

		// Token: 0x06000F70 RID: 3952 RVA: 0x00155008 File Offset: 0x00153208
		public bool CheckTheNumberOfTaskItems(int int_0, int int_1, int int_2)
		{
			bool flag = int_0 == 1;
			bool flag2;
			if (flag)
			{
				this.string_2 = new StackTrace().GetFrame(0).GetMethod().Name;
				flag2 = false;
			}
			else
			{
				Players players;
				bool flag3 = World.allConnectedChars.TryGetValue(int_0, out players);
				flag2 = flag3 && players.CheckTheNumberOfTaskItems(int_1, int_2);
			}
			return flag2;
		}

		// Token: 0x06000F71 RID: 3953 RVA: 0x00155060 File Offset: 0x00153260
		public void ThemVao_TrangThaiVatPham(int int_0, int int_1, int int_2, int int_3, int int_4, int int_5)
		{
			bool flag = int_0 == 1;
			if (flag)
			{
				this.string_36 = new StackTrace().GetFrame(0).GetMethod().Name;
			}
			else
			{
				Players players;
				bool flag2 = World.allConnectedChars.TryGetValue(int_0, out players);
				if (flag2)
				{
					bool flag3 = players.AppendStatusNewList.Count > 0;
					if (flag3)
					{
						players.NewMedicationReminder();
					}
					else
					{
						players.SetAdditionalStatusItems(int_1, int_2, int_3, int_4);
						players.CalculateCharacterEquipmentData();
						players.UpdateMartialArtsAndStatus();
						players.ItemMinusTheNumberOfAttributes(int_5, 1);
					}
				}
			}
		}

		// Token: 0x06000F72 RID: 3954 RVA: 0x001550EC File Offset: 0x001532EC
		public void LearningSkillsTips(int int_0)
		{
			bool flag = int_0 == 1;
			if (flag)
			{
				this.string_4 = new StackTrace().GetFrame(0).GetMethod().Name;
			}
			else
			{
				Players players;
				bool flag2 = World.allConnectedChars.TryGetValue(int_0, out players);
				if (flag2)
				{
					players.LearningSkillsTips();
				}
			}
		}

		// Token: 0x06000F73 RID: 3955 RVA: 0x0015513C File Offset: 0x0015333C
		public void SetActivate(int UserWorld, int socash, int type)
		{
			Players players;
			bool flag = World.allConnectedChars.TryGetValue(UserWorld, out players);
			if (flag)
			{
				players.KiemSoat_DiemNangDong(socash, socash);
			}
		}

		// Token: 0x06000F74 RID: 3956 RVA: 0x00155168 File Offset: 0x00153368
		public void ThietLapNhanVat_Bonus(int UserWorld, int socash, int type)
		{
			Players players;
			bool flag = World.allConnectedChars.TryGetValue(UserWorld, out players);
			if (flag)
			{
				players.CheckTheIngotPointData(socash, socash);
			}
		}

		// Token: 0x06000F75 RID: 3957 RVA: 0x00155194 File Offset: 0x00153394
		public void ThietLapNhanVat_NguyenBao(int UserWorld, int socash, int type)
		{
			bool flag = UserWorld == 1;
			if (flag)
			{
				this.string_5 = new StackTrace().GetFrame(0).GetMethod().Name;
			}
			else
			{
				Players players;
				bool flag2 = World.allConnectedChars.TryGetValue(UserWorld, out players);
				if (flag2)
				{
					players.KiemSoatNguyenBao_SoLuong(socash, type);
					players.Save_NguyenBaoData();
				}
			}
		}

		// Token: 0x06000F76 RID: 3958 RVA: 0x001551EC File Offset: 0x001533EC
		public void ThietLapNhanVat_ThanhVienVIP(int UserWorld, int time)
		{
			Players players = null;
			bool flag = World.allConnectedChars.TryGetValue(UserWorld, out players);
			if (flag)
			{
				bool flag2 = players.FLD_QCVIP == 0;
				if (flag2)
				{
					DateTime dateTime = DateTime.Now;
					dateTime = DateTime.Now.AddDays((double)time);
					players.FLD_QCVIP = 1;
					players.FLD_QCVIPTIM = dateTime;
					players.HeThongNhacNho("Chúc mừng bạn Nhận được" + time + " Ngày VIP！", 9, "Hệ Thống");
					players.HeThongNhacNho("Thời hạn VIP của bạn đến:" + players.FLD_QCVIPTIM.ToString("yyyyNãm:MMThaìng:ddNgày: hhGiờ:mmPhút"), 9, "Hệ Thống");
				}
				else
				{
					DateTime now = DateTime.Now;
					DateTime now2 = DateTime.Now;
					DateTime dateTime2 = (players.FLD_QCVIPTIM = now2.AddDays((double)time));
					players.HeThongNhacNho("VIP của bạn được gia hạn đến:" + players.FLD_QCVIPTIM.ToString("yyyy:Nãm:MM:Thaìng:ddNgày hh:Giờ:mm:Phút"), 9, "Hệ Thống");
				}
				players.SaveMemberVipData();
			}
		}

		// Token: 0x06000F77 RID: 3959 RVA: 0x00155304 File Offset: 0x00153504
		public void ThietLapNhanVat_ThanhVien(int UserWorld, int time)
		{
			bool flag = UserWorld == 1;
			if (flag)
			{
				this.string_6 = new StackTrace().GetFrame(0).GetMethod().Name;
			}
			else
			{
				Players players;
				bool flag2 = World.allConnectedChars.TryGetValue(UserWorld, out players);
				if (flag2)
				{
					DateTime fld_VIPTIM = players.FLD_VIPTIM;
					DateTime dateTime = ((!(fld_VIPTIM < DateTime.Now)) ? fld_VIPTIM.AddMonths(time) : DateTime.Now.AddMonths(time));
					players.FLD_VIP = 1;
					players.FLD_VIPTIM = dateTime;
					players.SaveMemberData();
				}
			}
		}

		// Token: 0x06000F78 RID: 3960 RVA: 0x00155394 File Offset: 0x00153594
		public void ThietLapLevelOnlineLanDau(int int_0, int level)
		{
			bool flag = int_0 == 1;
			if (flag)
			{
				this.string_7 = new StackTrace().GetFrame(0).GetMethod().Name;
			}
			else
			{
				Players players;
				bool flag2 = World.allConnectedChars.TryGetValue(int_0, out players);
				if (flag2)
				{
					players.CharacterExperience = 0L;
					players.Player_Level = level;
					players.TinhToan_NhanVatCoBan_DuLieu();
					players.UpdateKinhNghiemVaTraiNghiem();
					players.CapNhat_HP_MP_SP();
					players.UpdateMoneyAndWeight();
					players.CalculateCharacterEquipmentData();
					players.StoredProcedureForSavingCharacterData();
					players.SaveThePersonalwarehouseStoredProcedure();
					players.SaveTheComprehensivewarehouseStoredProcedure();
					players.SaveGangData();
				}
			}
		}

		// Token: 0x06000F79 RID: 3961 RVA: 0x0015542C File Offset: 0x0015362C
		public void ItemUse(int UserWorld, int int_1, int int_2)
		{
			bool flag = UserWorld == 1;
			if (flag)
			{
				this.string_8 = new StackTrace().GetFrame(0).GetMethod().Name;
			}
			else
			{
				Players players;
				bool flag2 = World.allConnectedChars.TryGetValue(UserWorld, out players);
				if (flag2)
				{
					players.ItemUse(1, int_1, int_2);
				}
			}
		}

		// Token: 0x06000F7A RID: 3962 RVA: 0x00155480 File Offset: 0x00153680
		public void XoaBo_VatPham(int UserWorldID, int ViTri, int SoLuong)
		{
			bool flag = UserWorldID == 1;
			if (flag)
			{
				this.string_9 = new StackTrace().GetFrame(0).GetMethod().Name;
			}
			else
			{
				Players players;
				bool flag2 = World.allConnectedChars.TryGetValue(UserWorldID, out players);
				if (flag2)
				{
					players.SubtractItems(ViTri, SoLuong);
				}
			}
		}

		// Token: 0x06000F7B RID: 3963 RVA: 0x001554D4 File Offset: 0x001536D4
		public int GetPackagedItems(int int_0, int int_1)
		{
			bool flag = int_0 == 1;
			int num;
			if (flag)
			{
				this.string_10 = new StackTrace().GetFrame(0).GetMethod().Name;
				num = 0;
			}
			else
			{
				Players players;
				bool flag2 = World.allConnectedChars.TryGetValue(int_0, out players);
				if (flag2)
				{
					for (int i = 0; i < 36; i++)
					{
						bool flag3 = Buffer.ToInt32(players.EquipmentBarPackage[i].VatPham_ID, 0) == int_1;
						if (flag3)
						{
							return i;
						}
					}
				}
				num = -1;
			}
			return num;
		}

		// Token: 0x06000F7C RID: 3964 RVA: 0x00155560 File Offset: 0x00153760
		public void HocTapThangThien_MartialArtsBook(int int_0, int int_1, int int_2)
		{
			bool flag = int_0 == 1;
			if (flag)
			{
				this.string_11 = new StackTrace().GetFrame(0).GetMethod().Name;
			}
			else
			{
				Players players;
				bool flag2 = World.allConnectedChars.TryGetValue(int_0, out players);
				if (flag2)
				{
					X_Vo_Cong_Loai.LearnMartialArtsBook(players, int_1, int_2);
				}
			}
		}

		// Token: 0x06000F7D RID: 3965 RVA: 0x001555B4 File Offset: 0x001537B4
		public void KhoiTaoBanDau_ChungToiDa_TrangBiVatPham(int int_0)
		{
			bool flag = int_0 == 1;
			if (flag)
			{
				this.string_12 = new StackTrace().GetFrame(0).GetMethod().Name;
			}
			else
			{
				Players players;
				bool flag2 = World.allConnectedChars.TryGetValue(int_0, out players);
				if (flag2)
				{
					players.KhoiTaoChungToiDa_TrangBiVatPham();
				}
			}
		}

		// Token: 0x06000F7E RID: 3966 RVA: 0x00155604 File Offset: 0x00153804
		public void UpdateKinhNghiemVaTraiNghiem(int int_0)
		{
			bool flag = int_0 == 1;
			if (flag)
			{
				this.string_13 = new StackTrace().GetFrame(0).GetMethod().Name;
			}
			else
			{
				Players players;
				bool flag2 = World.allConnectedChars.TryGetValue(int_0, out players);
				if (flag2)
				{
					players.UpdateKinhNghiemVaTraiNghiem();
				}
			}
		}

		// Token: 0x06000F7F RID: 3967 RVA: 0x00155654 File Offset: 0x00153854
		public void UpdateMoneyAndWeight(int int_0)
		{
			bool flag = int_0 == 1;
			if (flag)
			{
				this.string_14 = new StackTrace().GetFrame(0).GetMethod().Name;
			}
			else
			{
				Players players;
				bool flag2 = World.allConnectedChars.TryGetValue(int_0, out players);
				if (flag2)
				{
					players.UpdateMoneyAndWeight();
				}
			}
		}

		// Token: 0x06000F80 RID: 3968 RVA: 0x001556A4 File Offset: 0x001538A4
		public void UpdateMartialArtsAndStatus(int int_0)
		{
			bool flag = int_0 == 1;
			if (flag)
			{
				this.string_15 = new StackTrace().GetFrame(0).GetMethod().Name;
			}
			else
			{
				Players players;
				bool flag2 = World.allConnectedChars.TryGetValue(int_0, out players);
				if (flag2)
				{
					players.UpdateMartialArtsAndStatus();
				}
			}
		}

		// Token: 0x06000F81 RID: 3969 RVA: 0x001556F4 File Offset: 0x001538F4
		public void NewLearningQigong(int int_0, int int_1)
		{
			bool flag = int_0 == 1;
			if (flag)
			{
				this.string_16 = new StackTrace().GetFrame(0).GetMethod().Name;
			}
			else
			{
				Players players;
				bool flag2 = World.allConnectedChars.TryGetValue(int_0, out players);
				if (flag2)
				{
					players.NewLearningQigong(int_1, 0);
				}
			}
		}

		// Token: 0x06000F82 RID: 3970 RVA: 0x00155748 File Offset: 0x00153948
		public void CharacterToProfession(int int_0, int int_1, int int_2)
		{
			bool flag = int_0 == 1;
			if (flag)
			{
				this.string_17 = new StackTrace().GetFrame(0).GetMethod().Name;
			}
			else
			{
				Players players;
				bool flag2 = World.allConnectedChars.TryGetValue(int_0, out players);
				if (flag2)
				{
					players.ThanNuVoCongDiemSo += 5;
					players.UpdateCharacterData(players);
					players.UpdateKinhNghiemVaTraiNghiem();
					players.KhoiTaoChungToiDa_TrangBiVatPham();
					players.UpdateMoneyAndWeight();
					players.UpdateMartialArtsAndStatus();
					players.CharacterToProfession(int_1, int_2);
				}
			}
		}

		// Token: 0x06000F83 RID: 3971 RVA: 0x001557CC File Offset: 0x001539CC
		public int GetParcelVacancyPosition(int int_0)
		{
			bool flag = int_0 == 1;
			int num;
			if (flag)
			{
				this.string_18 = new StackTrace().GetFrame(0).GetMethod().Name;
				num = 0;
			}
			else
			{
				Players players;
				bool flag2 = World.allConnectedChars.TryGetValue(int_0, out players);
				if (flag2)
				{
					num = players.GetParcelVacancyPosition();
				}
				else
				{
					num = -1;
				}
			}
			return num;
		}

		// Token: 0x06000F84 RID: 3972 RVA: 0x00155824 File Offset: 0x00153A24
		public int GetParcelVacancyNumber(int int_0)
		{
			bool flag = int_0 == 1;
			int num;
			if (flag)
			{
				this.string_37 = new StackTrace().GetFrame(0).GetMethod().Name;
				num = -1;
			}
			else
			{
				Players players;
				bool flag2 = World.allConnectedChars.TryGetValue(int_0, out players);
				if (flag2)
				{
					num = players.GetParcelVacancyNumber();
				}
				else
				{
					num = -1;
				}
			}
			return num;
		}

		// Token: 0x06000F85 RID: 3973 RVA: 0x0015587C File Offset: 0x00153A7C
		public int GetPakItmesx(int UserWorldId, int VatPhamID, int MAGIC1, int MAGIC2, int MAGIC3, int MAGIC4, int MAGIC5, int MAGIC6, int MAGIC7, int MAGIC8)
		{
			Players players;
			bool flag = World.allConnectedChars.TryGetValue(UserWorldId, out players);
			if (flag)
			{
				for (int i = 0; i < 96; i++)
				{
					bool flag2 = BitConverter.ToInt32(players.EquipmentBarPackage[i].VatPham_ID, 0) == VatPhamID && players.EquipmentBarPackage[i].FLD_MAGIC0 == MAGIC1 && players.EquipmentBarPackage[i].FLD_MAGIC1 == MAGIC2 && players.EquipmentBarPackage[i].FLD_MAGIC2 == MAGIC3 && (players.EquipmentBarPackage[i].FLD_MAGIC3 == MAGIC4 && players.EquipmentBarPackage[i].FLD_MAGIC4 == MAGIC5) && (players.EquipmentBarPackage[i].FLD_FJ_TienHoa == MAGIC6 && players.EquipmentBarPackage[i].FLD_FJ_ThucTinh == MAGIC7) && players.EquipmentBarPackage[i].FLD_FJ_TrungCapPhuHon == MAGIC8;
					if (flag2)
					{
						return i;
					}
				}
			}
			return -1;
		}

		// Token: 0x06000F86 RID: 3974 RVA: 0x00155978 File Offset: 0x00153B78
		public int GetTheNumberOfPackageItems(int UserWorldId, int ID, int SL)
		{
			Players players;
			bool flag = World.allConnectedChars.TryGetValue(UserWorldId, out players);
			if (flag)
			{
				for (int i = 0; i < 96; i++)
				{
					bool flag2 = BitConverter.ToInt32(players.EquipmentBarPackage[i].VatPham_ID, 0) == ID && BitConverter.ToInt32(players.EquipmentBarPackage[i].VatPhamSoLuong, 0) >= SL;
					if (flag2)
					{
						return i;
					}
				}
			}
			return -1;
		}

		// Token: 0x06000F87 RID: 3975 RVA: 0x001559F4 File Offset: 0x00153BF4
		public List<int> GetParcelVacancyPositionGroup(int UserWorldId, int Sovitri)
		{
			bool flag = UserWorldId == 1;
			List<int> list;
			if (flag)
			{
				this.string_19 = new StackTrace().GetFrame(0).GetMethod().Name;
				list = null;
			}
			else
			{
				Players players;
				bool flag2 = World.allConnectedChars.TryGetValue(UserWorldId, out players);
				if (flag2)
				{
					list = players.GetParcelVacancyPositionGroup(Sovitri);
				}
				else
				{
					list = new List<int>();
				}
			}
			return list;
		}

		// Token: 0x06000F88 RID: 3976 RVA: 0x00155A50 File Offset: 0x00153C50
		public int GetTaskStage(int UserID, int stage)
		{
			bool flag = UserID == 1;
			int num;
			if (flag)
			{
				this.string_20 = new StackTrace().GetFrame(0).GetMethod().Name;
				num = 0;
			}
			else
			{
				Players players;
				bool flag2 = World.allConnectedChars.TryGetValue(UserID, out players);
				if (flag2)
				{
					num = players.GetTaskStage(stage);
				}
				else
				{
					num = 0;
				}
			}
			return num;
		}

		// Token: 0x06000F89 RID: 3977 RVA: 0x00155AA8 File Offset: 0x00153CA8
		public ItmeClass GetWorldItme(int int_0)
		{
			bool flag = int_0 == 0;
			ItmeClass itmeClass;
			if (flag)
			{
				this.string_21 = new StackTrace().GetFrame(0).GetMethod().Name;
				itmeClass = null;
			}
			else
			{
				ItmeClass itmeClass2;
				bool flag2 = World.Itme.TryGetValue(int_0, out itmeClass2);
				if (flag2)
				{
					itmeClass = itmeClass2;
				}
				else
				{
					itmeClass = null;
				}
			}
			return itmeClass;
		}

		// Token: 0x06000F8A RID: 3978 RVA: 0x00155AFC File Offset: 0x00153CFC
		public Players GetPlayerThis(int int_0)
		{
			bool flag = int_0 == 1;
			Players players;
			if (flag)
			{
				this.string_22 = new StackTrace().GetFrame(0).GetMethod().Name;
				players = null;
			}
			else
			{
				Players players2;
				bool flag2 = World.allConnectedChars.TryGetValue(int_0, out players2);
				if (flag2)
				{
					players = players2;
				}
				else
				{
					players = null;
				}
			}
			return players;
		}

		// Token: 0x06000F8B RID: 3979 RVA: 0x00155B50 File Offset: 0x00153D50
		public void AddItemScript(int UserWorldID, int ID, int vitri, int soluong)
		{
			bool flag = UserWorldID == 1;
			if (flag)
			{
				this.string_23 = new StackTrace().GetFrame(0).GetMethod().Name;
			}
			else
			{
				Players players;
				bool flag2 = World.allConnectedChars.TryGetValue(UserWorldID, out players);
				if (flag2)
				{
					players.AddItmeScript(ID, vitri, soluong);
				}
			}
		}

		// Token: 0x06000F8C RID: 3980 RVA: 0x00155BA4 File Offset: 0x00153DA4
		public bool ObtainQuestItems(int UserWorldId, int VatPham_ID, int VatPhamSoLuong)
		{
			bool flag = UserWorldId == 1;
			bool flag2;
			if (flag)
			{
				this.string_24 = new StackTrace().GetFrame(0).GetMethod().Name;
				flag2 = false;
			}
			else
			{
				Players players;
				bool flag3 = World.allConnectedChars.TryGetValue(UserWorldId, out players);
				flag2 = flag3 && players.ObtainQuestItems(VatPham_ID, VatPhamSoLuong);
			}
			return flag2;
		}

		// Token: 0x06000F8D RID: 3981 RVA: 0x00155BFC File Offset: 0x00153DFC
		public int KiemTraNhiemVu_VatPhamSoLuong(int UserWorldId, int VatPhamID)
		{
			Players players;
			bool flag = World.allConnectedChars.TryGetValue(UserWorldId, out players);
			int num;
			if (flag)
			{
				num = players.GetQuestItmeNum(VatPhamID);
			}
			else
			{
				num = 0;
			}
			return num;
		}

		// Token: 0x06000F8E RID: 3982 RVA: 0x00155C2C File Offset: 0x00153E2C
		public void GiaTangNhiemVu_VatPham(int UserWorldId, int VatPhamID, int SoLuong)
		{
			Players players;
			bool flag = World.allConnectedChars.TryGetValue(UserWorldId, out players);
			if (flag)
			{
				players.SetUpQuestItems(VatPhamID, SoLuong);
			}
		}

		// Token: 0x06000F8F RID: 3983 RVA: 0x00155C58 File Offset: 0x00153E58
		public void IncreaseItemWithAttributes(int int_0, int VatPhamID, int ViTri, int SoLuong, int VatPhamThuoctinh0, int VatPhamThuoctinh1, int VatPhamThuoctinh2, int VatPhamThuoctinh3, int VatPhamThuoctinh4, int SoCapPhuHon, int TrungCapPhuHon, int TienHoa, int KhoaLai, int NgaySuDung)
		{
			bool flag = int_0 == 1;
			if (flag)
			{
				this.string_26 = new StackTrace().GetFrame(0).GetMethod().Name;
			}
			else
			{
				Players players;
				bool flag2 = World.allConnectedChars.TryGetValue(int_0, out players);
				if (flag2)
				{
					players.IncreaseItemWithAttributes(VatPhamID, ViTri, SoLuong, VatPhamThuoctinh0, VatPhamThuoctinh1, VatPhamThuoctinh2, VatPhamThuoctinh3, VatPhamThuoctinh4, SoCapPhuHon, TrungCapPhuHon, TienHoa, KhoaLai, NgaySuDung);
				}
			}
		}

		// Token: 0x06000F90 RID: 3984 RVA: 0x00155CC0 File Offset: 0x00153EC0
		public void TaskPromptDataSending(int UserWorldID, int NhiemVuID, int ThaoTacID, int NhiemVuGiaiDoanID)
		{
			bool flag = UserWorldID == 1;
			if (flag)
			{
				this.string_27 = new StackTrace().GetFrame(0).GetMethod().Name;
			}
			else
			{
				Players players;
				bool flag2 = World.allConnectedChars.TryGetValue(UserWorldID, out players);
				if (flag2)
				{
					players.TaskPromptDataSending(NhiemVuID, ThaoTacID, NhiemVuGiaiDoanID);
				}
			}
		}

		// Token: 0x06000F91 RID: 3985 RVA: 0x00155D14 File Offset: 0x00153F14
		public void HeThongNhacNho(int UserWorldId, string msg, int msgType, string name = "")
		{
			bool flag = UserWorldId == 1;
			if (flag)
			{
				this.string_28 = new StackTrace().GetFrame(0).GetMethod().Name;
			}
			else
			{
				Players players;
				bool flag2 = World.allConnectedChars.TryGetValue(UserWorldId, out players);
				if (flag2)
				{
					players.Msg1258(msg, msgType, name);
				}
			}
		}

		// Token: 0x06000F92 RID: 3986 RVA: 0x00155D68 File Offset: 0x00153F68
		public void SetTaskData(int int_0, int int_1, int int_2)
		{
			bool flag = int_0 == 1;
			if (flag)
			{
				this.string_29 = new StackTrace().GetFrame(0).GetMethod().Name;
			}
			else
			{
				Players players;
				bool flag2 = World.allConnectedChars.TryGetValue(int_0, out players);
				if (flag2)
				{
					players.SetTaskData(int_1, int_2);
				}
			}
		}

		// Token: 0x06000F93 RID: 3987 RVA: 0x00155DBC File Offset: 0x00153FBC
		public void LearningSkills(int int_0, int int_1, int int_2)
		{
			bool flag = int_0 == 1;
			if (flag)
			{
				this.string_30 = new StackTrace().GetFrame(0).GetMethod().Name;
			}
			else
			{
				Players players;
				bool flag2 = World.allConnectedChars.TryGetValue(int_0, out players);
				if (flag2)
				{
					players.LearningSkills(int_1, int_2);
				}
			}
		}

		// Token: 0x06000F94 RID: 3988 RVA: 0x00155E10 File Offset: 0x00154010
		public void SendThe6TurnSkillBook(int int_0, int int_1)
		{
			bool flag = int_0 == 1;
			if (flag)
			{
				this.string_31 = new StackTrace().GetFrame(0).GetMethod().Name;
			}
			else
			{
				Players players;
				bool flag2 = World.allConnectedChars.TryGetValue(int_0, out players);
				if (flag2)
				{
					players.SendThe6TurnSkillBook(int_1);
				}
			}
		}

		// Token: 0x06000F95 RID: 3989 RVA: 0x00155E60 File Offset: 0x00154060
		public void SendTheSevenTurnSkillBook(int int_0, int int_1)
		{
			bool flag = int_0 == 1;
			if (flag)
			{
				this.string_32 = new StackTrace().GetFrame(0).GetMethod().Name;
			}
			else
			{
				Players players;
				bool flag2 = World.allConnectedChars.TryGetValue(int_0, out players);
				if (flag2)
				{
					players.SendTheSevenTurnSkillBook(int_1);
				}
			}
		}

		// Token: 0x06000F96 RID: 3990 RVA: 0x00155EB0 File Offset: 0x001540B0
		public void SendThe8TurnSkillBook(int int_0, int int_1)
		{
			bool flag = int_0 == 1;
			if (flag)
			{
				this.string_33 = new StackTrace().GetFrame(0).GetMethod().Name;
			}
			else
			{
				Players players;
				bool flag2 = World.allConnectedChars.TryGetValue(int_0, out players);
				if (flag2)
				{
					players.SendThe8TurnSkillBook(int_1);
				}
			}
		}

		// Token: 0x06000F97 RID: 3991 RVA: 0x00155F00 File Offset: 0x00154100
		public void SendNineTurnSkillBook(int int_0, int int_1)
		{
			bool flag = int_0 == 1;
			if (flag)
			{
				this.string_34 = new StackTrace().GetFrame(0).GetMethod().Name;
			}
			else
			{
				Players players;
				bool flag2 = World.allConnectedChars.TryGetValue(int_0, out players);
				if (flag2)
				{
					players.SendNineTurnSkillBook(int_1);
				}
			}
		}

		// Token: 0x06000F98 RID: 3992 RVA: 0x00155F50 File Offset: 0x00154150
		public void GuiThongBao(string msg, int type)
		{
			bool flag = msg == "1";
			if (flag)
			{
				this.string_35 = new StackTrace().GetFrame(0).GetMethod().Name;
			}
			else
			{
				try
				{
					foreach (Players players in World.allConnectedChars.Values)
					{
						bool flag2 = players != null;
						if (flag2)
						{
							switch (type)
							{
							case 0:
								players.SystemNotification(msg);
								break;
							case 1:
								players.SystemRollingAnnouncement(msg);
								break;
							case 2:
								players.HeThongNhacNho(msg, 10, "Hệ thống tin tức");
								break;
							}
						}
					}
				}
				catch (Exception ex)
				{
					Form1.WriteLine(1, "GuiThongBaoerror：" + ex.Message);
				}
			}
		}

		// Token: 0x04000995 RID: 2453
		public Dictionary<int, LuaFunction> TaskEventList = new Dictionary<int, LuaFunction>();

		// Token: 0x04000996 RID: 2454
		public Dictionary<int, LuaFunction> 物品兑换事件列表 = new Dictionary<int, LuaFunction>();

		// Token: 0x04000997 RID: 2455
		public Dictionary<int, LuaFunction> 打开物品事件列表 = new Dictionary<int, LuaFunction>();

		// Token: 0x04000998 RID: 2456
		public Dictionary<int, LuaFunction> 怪物死亡事件列表 = new Dictionary<int, LuaFunction>();

		// Token: 0x04000999 RID: 2457
		public string ScriptMenu = "script";

		// Token: 0x0400099A RID: 2458
		public LuaFunction QuaiVatTuVongEvent;

		// Token: 0x0400099B RID: 2459
		public LuaFunction MoRaVatPhamEvent;

		// Token: 0x0400099C RID: 2460
		public LuaFunction ExchangeItemEvent;

		// Token: 0x0400099D RID: 2461
		public Lua pLuaVM;

		// Token: 0x0400099E RID: 2462
		private string string_0;

		// Token: 0x0400099F RID: 2463
		private string string_1;

		// Token: 0x040009A0 RID: 2464
		private string string_2;

		// Token: 0x040009A1 RID: 2465
		private string string_3;

		// Token: 0x040009A2 RID: 2466
		private string string_4;

		// Token: 0x040009A3 RID: 2467
		private string string_5;

		// Token: 0x040009A4 RID: 2468
		private string string_6;

		// Token: 0x040009A5 RID: 2469
		private string string_7;

		// Token: 0x040009A6 RID: 2470
		private string string_8;

		// Token: 0x040009A7 RID: 2471
		private string string_9;

		// Token: 0x040009A8 RID: 2472
		private string string_10;

		// Token: 0x040009A9 RID: 2473
		private string string_11;

		// Token: 0x040009AA RID: 2474
		private string string_12;

		// Token: 0x040009AB RID: 2475
		private string string_13;

		// Token: 0x040009AC RID: 2476
		private string string_14;

		// Token: 0x040009AD RID: 2477
		private string string_15;

		// Token: 0x040009AE RID: 2478
		private string string_16;

		// Token: 0x040009AF RID: 2479
		private string string_17;

		// Token: 0x040009B0 RID: 2480
		private string string_18;

		// Token: 0x040009B1 RID: 2481
		private string string_19;

		// Token: 0x040009B2 RID: 2482
		private string string_20;

		// Token: 0x040009B3 RID: 2483
		private string string_21;

		// Token: 0x040009B4 RID: 2484
		private string string_22;

		// Token: 0x040009B5 RID: 2485
		private string string_23;

		// Token: 0x040009B6 RID: 2486
		private string string_24;

		// Token: 0x040009B7 RID: 2487
		private string string_25;

		// Token: 0x040009B8 RID: 2488
		private string string_26;

		// Token: 0x040009B9 RID: 2489
		private string string_27;

		// Token: 0x040009BA RID: 2490
		private string string_28;

		// Token: 0x040009BB RID: 2491
		private string string_29;

		// Token: 0x040009BC RID: 2492
		private string string_30;

		// Token: 0x040009BD RID: 2493
		private string string_31;

		// Token: 0x040009BE RID: 2494
		private string string_32;

		// Token: 0x040009BF RID: 2495
		private string string_33;

		// Token: 0x040009C0 RID: 2496
		private string string_34;

		// Token: 0x040009C1 RID: 2497
		private string string_35;

		// Token: 0x040009C2 RID: 2498
		private string string_36;

		// Token: 0x040009C3 RID: 2499
		private string string_37;

		// Token: 0x040009C4 RID: 2500
		private string string_38;

		// Token: 0x040009C5 RID: 2501
		private string string_39;

		// Token: 0x040009C6 RID: 2502
		private string string_40;

		// Token: 0x040009C7 RID: 2503
		private string string_41;

		// Token: 0x040009C8 RID: 2504
		private string string_42;

		// Token: 0x040009C9 RID: 2505
		private string string_43;

		// Token: 0x040009CA RID: 2506
		private string string_44;

		// Token: 0x040009CB RID: 2507
		private string string_45;

		// Token: 0x040009CC RID: 2508
		private string string_46;

		// Token: 0x040009CD RID: 2509
		private string string_47;

		// Token: 0x040009CE RID: 2510
		private string string_48;

		// Token: 0x040009CF RID: 2511
		private string string_49;

		// Token: 0x040009D0 RID: 2512
		private string string_50;

		// Token: 0x040009D1 RID: 2513
		private string string_51;

		// Token: 0x040009D2 RID: 2514
		private string string_52;

		// Token: 0x040009D3 RID: 2515
		private string string_53;
	}
}
