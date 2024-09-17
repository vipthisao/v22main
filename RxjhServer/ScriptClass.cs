using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;
using LuaInterface;
using RxjhServer.DbClss;
using Lua511;
namespace RxjhServer
{
	// Token: 0x020000B2 RID: 178
	public class ScriptClass
	{
		// Token: 0x0600110F RID: 4367 RVA: 0x001AB704 File Offset: 0x001A9904
		

		public ScriptClass()
		{
            this.pLuaVM = new Lua();
            this.DangKy_ScriptAPI();
			this.ScriptMenu = Application.StartupPath + "\\Script";
			this.GetUrlDirectory(this.ScriptMenu);
			Form1.WriteLine(2, "Tải dữ liệu Script hoàn thành");
			this.RegisterEvent();

		}

		// Token: 0x06001110 RID: 4368 RVA: 0x00006148 File Offset: 0x00004348
		public void RegisterEvent()
		{
			this.MoRaVatPhamEvent = this.pLuaVM.GetFunction("OpenItmeTrigGer");
			this.QuaiVatTuVongEvent = this.pLuaVM.GetFunction("DestroyMonster");
		}
		// Token: 0x06001111 RID: 4369 RVA: 0x001AB76C File Offset: 0x001A996C
		public void SetUrlFile(string string_54)
		{
            if (this.pLuaVM == null)
            {
                Form1.WriteLine(2, "Lua VM is not initialized.");
                return;
            }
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
					Form1.WriteLine(2, "加载LuaScripterror" + ex.Message);
				}
			}
		}

		// Token: 0x06001112 RID: 4370 RVA: 0x001AB7DC File Offset: 0x001A99DC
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

		// Token: 0x06001113 RID: 4371 RVA: 0x001AB848 File Offset: 0x001A9A48
		public void GetUrlDirectoryS(string string_54)
		{
			string[] directories = Directory.GetDirectories(string_54);
			foreach (string text in directories)
			{
				this.GetUrlDirectory(text);
			}
		}

		// Token: 0x06001114 RID: 4372 RVA: 0x001AB87C File Offset: 0x001A9A7C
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
			this.ThietLapNhanVat_Cash(1, 1, 1);
			this.ThietLapNhanVat_ThanhVien(1, 1);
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
			this.GiaTangNhiemVu_VatPham(1, 1, 1);
			this.IncreaseItemWithAttributes(1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1);
			this.TaskPromptDataSending(1, 1, 1, 1);
			this.HeThongNhacNho(1, "1", 1, "1");
			this.SetTaskData(1, 1, 1);
			this.LearningSkills(1, 1, 1);
			this.ThemVao_TrangThaiVatPham(1, 1, 1, 1, 1, 1);
			this.GuiThongBao("1", 1);
			this.Find_Package_Empty_Number(1);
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
			this.SetPlayer_Karma(0, 1);
			this.UpdatePowerAndStatus(1);
			this.Set_NhanVat_CongHien_BangHoi(1, 1);
			this.Moving(1, 0, 0, 0);
			this.Fireworks(1, 0);
			this.OpenStore(1, 0, 0);
			this.OpenStore2(1, 0, 0);
			this.Get_Random(-1, -1);
		}

		// Token: 0x06001115 RID: 4373 RVA: 0x001ABAD0 File Offset: 0x001A9CD0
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
				this.pLuaVM.RegisterFunction("AddItme", this, base.GetType().GetMethod(this.string_23));
				this.pLuaVM.RegisterFunction("AddItmeProp", this, base.GetType().GetMethod(this.string_26));
				this.pLuaVM.RegisterFunction("DelItme", this, base.GetType().GetMethod(this.string_9));
				this.pLuaVM.RegisterFunction("AddQuestItme", this, base.GetType().GetMethod(this.string_25));
				this.pLuaVM.RegisterFunction("DelQuestItme", this, base.GetType().GetMethod(this.string_1));
				this.pLuaVM.RegisterFunction("GetWorldItme", this, base.GetType().GetMethod(this.string_21));
				this.pLuaVM.RegisterFunction("GetPlayer", this, base.GetType().GetMethod(this.string_22));
				this.pLuaVM.RegisterFunction("GetQuestLevel", this, base.GetType().GetMethod(this.string_20));
				this.pLuaVM.RegisterFunction("GetPackage", this, base.GetType().GetMethod(this.string_18));
				this.pLuaVM.RegisterFunction("GetPackagenum", this, base.GetType().GetMethod(this.string_37));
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
				num = 3;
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
				num = 4;
				this.pLuaVM.RegisterFunction("GetWorldItme_Level", this, base.GetType().GetMethod(this.string_48));
				this.pLuaVM.RegisterFunction("GetWorldItme_Zx", this, base.GetType().GetMethod(this.string_49));
				this.pLuaVM.RegisterFunction("GetWorldItme_Reside1", this, base.GetType().GetMethod(this.string_50));
				this.pLuaVM.RegisterFunction("GetWorldItme_Job_Level", this, base.GetType().GetMethod(this.string_51));
				this.pLuaVM.RegisterFunction("SetPlayer_ExpErience", this, base.GetType().GetMethod(this.string_52));
				this.pLuaVM.RegisterFunction("GetPlayer_ExpErience", this, base.GetType().GetMethod(this.string_53));
				num = 5;
				this.pLuaVM.RegisterFunction("SetPlayer_Karma", this, base.GetType().GetMethod(this._SetPlayer_Karma));
				this.pLuaVM.RegisterFunction("UpdatePowerAndStatus", this, base.GetType().GetMethod(this._UpdatePowerAndStatus));
				this.pLuaVM.RegisterFunction("Set_NhanVat_CongHien_BangHoi", this, base.GetType().GetMethod(this._Set_NhanVat_CongHien_BangHoi));
				this.pLuaVM.RegisterFunction("Moving", this, base.GetType().GetMethod(this._Moving));
				this.pLuaVM.RegisterFunction("Fireworks", this, base.GetType().GetMethod(this._Fireworks));
				this.pLuaVM.RegisterFunction("OpenStore", this, base.GetType().GetMethod(this._OpenStore));
				this.pLuaVM.RegisterFunction("OpenStore2", this, base.GetType().GetMethod(this._OpenStore2));
				this.pLuaVM.RegisterFunction("GetRandom", this, base.GetType().GetMethod(this._Get_Random));
			}
			catch (Exception ex)
			{
				Form1.WriteLine(2, num.ToString() + "|DangKy_ScriptAPIerror-" + ex.Message);
			}
		}

		// Token: 0x06001116 RID: 4374 RVA: 0x001AC404 File Offset: 0x001AA604
		public void Fireworks(int userseri, int itemid)
		{
			bool flag = userseri == 1;
			if (flag)
			{
				this._Fireworks = new StackTrace().GetFrame(0).GetMethod().Name;
			}
			else
			{
				Players players;
				bool flag2 = World.allConnectedChars.TryGetValue(userseri, out players);
				if (flag2)
				{
					players.Fireworks(itemid, players.CharacterFullServerID);
				}
			}
		}

		// Token: 0x06001117 RID: 4375 RVA: 0x001AC45C File Offset: 0x001AA65C
		public int Get_Random(int min, int max)
		{
			int num = 0;
			int num2;
			try
			{
				bool flag = min == -1 && max == -1;
				if (flag)
				{
					this._Get_Random = new StackTrace().GetFrame(0).GetMethod().Name;
					Form1.WriteLine(1, "_Get_Random : " + this._Get_Random);
					num2 = -1;
				}
				else
				{
					num = new Random(World.GetRandomSeed()).Next(min, max);
					num2 = num;
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(2, string.Concat(new object[] { "GetRandom error : num [", num, "] : ", ex }));
				num2 = -1;
			}
			return num2;
		}

		// Token: 0x06001118 RID: 4376 RVA: 0x001AC51C File Offset: 0x001AA71C
		public void OpenStore2(int userseri, int npcid, int actionid)
		{
			int num = 0;
			try
			{
				num = 1;
				bool flag = userseri == 1;
				if (flag)
				{
					num = 2;
					this._OpenStore2 = new StackTrace().GetFrame(0).GetMethod().Name;
					num = 3;
				}
				else
				{
					bool flag2 = userseri == -1;
					if (flag2)
					{
						num = new Random(World.GetRandomSeed()).Next(0, 100);
						Form1.WriteLine(0, "Random2 : " + num.ToString());
					}
					else
					{
						Players players;
						bool flag3 = World.allConnectedChars.TryGetValue(userseri, out players);
						if (flag3)
						{
							num = 4;
							players.OpenStore(npcid, actionid, 0);
							num = 5;
						}
					}
				}
				num = 6;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(2, string.Concat(new object[] { "OpenStore error : num [", num, "] : ", ex }));
			}
		}

		// Token: 0x06001119 RID: 4377 RVA: 0x001AC600 File Offset: 0x001AA800
		public void OpenStore(int userseri, int npcid, int actionid)
		{
			int num = 0;
			try
			{
				num = 1;
				bool flag = userseri == 1;
				if (flag)
				{
					num = 2;
					this._OpenStore = new StackTrace().GetFrame(0).GetMethod().Name;
					num = 3;
				}
				else
				{
					bool flag2 = userseri == -1;
					if (flag2)
					{
						num = new Random(World.GetRandomSeed()).Next(0, 100);
						Form1.WriteLine(0, "Random : " + num.ToString());
					}
					else
					{
						Players players;
						bool flag3 = World.allConnectedChars.TryGetValue(userseri, out players);
						if (flag3)
						{
							num = 4;
							players.OpenStore(npcid, actionid, 0);
							num = 5;
						}
					}
				}
				num = 6;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(2, string.Concat(new object[] { "OpenStore error : num [", num, "] : ", ex }));
			}
		}

		// Token: 0x0600111A RID: 4378 RVA: 0x001AC6E4 File Offset: 0x001AA8E4
		public void Moving(int userseri, int x, int y, int map)
		{
			bool flag = userseri == 1;
			if (flag)
			{
				this._Moving = new StackTrace().GetFrame(0).GetMethod().Name;
			}
			else
			{
				Players players;
				bool flag2 = World.allConnectedChars.TryGetValue(userseri, out players);
				if (flag2)
				{
					players.Mobile((float)x, (float)y, 15f, map, 0);
				}
			}
		}

		// Token: 0x0600111B RID: 4379 RVA: 0x001AC740 File Offset: 0x001AA940
		public void Set_NhanVat_CongHien_BangHoi(int userseri, int soluong)
		{
			bool flag = userseri == 1;
			if (flag)
			{
				this._Set_NhanVat_CongHien_BangHoi = new StackTrace().GetFrame(0).GetMethod().Name;
			}
			else
			{
				Players players;
				bool flag2 = World.allConnectedChars.TryGetValue(userseri, out players);
				if (flag2)
				{
					players.BangPhai_DoCongHien += soluong;
					players.GameMessage(string.Concat(new object[] { "Baòn ðaÞ côìng hiêìn : ", soluong, " ðiêÒm cho [", players.GangName, "]" }), 22, "");
					RxjhClass.CapNhat_NhanVat_CongHien_BangPhai(players.UserName, soluong);
					RxjhClass.CapNhat_BangPhai_CongHien(players.GangName, soluong);
					RxjhClass.CapNhat_BangPhai_TaiNguyen(players.GangName, soluong);
				}
			}
		}

		// Token: 0x0600111C RID: 4380 RVA: 0x001AC804 File Offset: 0x001AAA04
		public void UpdatePowerAndStatus(int int_0)
		{
			bool flag = int_0 == 1;
			if (flag)
			{
				this._UpdatePowerAndStatus = new StackTrace().GetFrame(0).GetMethod().Name;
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

		// Token: 0x0600111D RID: 4381 RVA: 0x001AC854 File Offset: 0x001AAA54
		public void SetPlayer_Karma(int userseri, int karma)
		{
			bool flag = userseri == 0;
			if (flag)
			{
				this._SetPlayer_Karma = new StackTrace().GetFrame(0).GetMethod().Name;
			}
			Players players;
			bool flag2 = World.allConnectedChars.TryGetValue(userseri, out players);
			if (flag2)
			{
				players.NhanVatThienVaAc += karma;
			}
		}

		// Token: 0x0600111E RID: 4382 RVA: 0x001AC8AC File Offset: 0x001AAAAC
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

		// Token: 0x0600111F RID: 4383 RVA: 0x001AC90C File Offset: 0x001AAB0C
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

		// Token: 0x06001120 RID: 4384 RVA: 0x001AC96C File Offset: 0x001AAB6C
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

		// Token: 0x06001121 RID: 4385 RVA: 0x001AC9CC File Offset: 0x001AABCC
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

		// Token: 0x06001122 RID: 4386 RVA: 0x001ACA2C File Offset: 0x001AAC2C
		public void SetPlayer_ExpErience(int int_0, int int_1)
		{
			bool flag = int_0 == 1;
			if (flag)
			{
				this.string_52 = new StackTrace().GetFrame(0).GetMethod().Name;
			}
			else
			{
				Players players;
				bool flag2 = World.allConnectedChars.TryGetValue(int_0, out players);
				if (flag2)
				{
					players.Player_ExpErience += int_1;
				}
			}
		}

		// Token: 0x06001123 RID: 4387 RVA: 0x001ACA84 File Offset: 0x001AAC84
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

		// Token: 0x06001124 RID: 4388 RVA: 0x001ACAE4 File Offset: 0x001AACE4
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
				}
			}
		}

		// Token: 0x06001125 RID: 4389 RVA: 0x001ACB3C File Offset: 0x001AAD3C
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

		// Token: 0x06001126 RID: 4390 RVA: 0x001ACB9C File Offset: 0x001AAD9C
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

		// Token: 0x06001127 RID: 4391 RVA: 0x001ACBFC File Offset: 0x001AADFC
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

		// Token: 0x06001128 RID: 4392 RVA: 0x001ACC64 File Offset: 0x001AAE64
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

		// Token: 0x06001129 RID: 4393 RVA: 0x001ACCC4 File Offset: 0x001AAEC4
		public void SetPlayer_Money(int int_0, int int_1)
		{
			bool flag = int_0 == 1;
			if (flag)
			{
				this.string_44 = new StackTrace().GetFrame(0).GetMethod().Name;
			}
			else
			{
				Players players;
				bool flag2 = World.allConnectedChars.TryGetValue(int_0, out players);
				if (flag2)
				{
					players.KiemSoatGold_SoLuong((long)int_1, 1);
				}
			}
		}

		// Token: 0x0600112A RID: 4394 RVA: 0x001ACD18 File Offset: 0x001AAF18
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

		// Token: 0x0600112B RID: 4395 RVA: 0x001ACD78 File Offset: 0x001AAF78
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

		// Token: 0x0600112C RID: 4396 RVA: 0x001ACDD8 File Offset: 0x001AAFD8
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

		// Token: 0x0600112D RID: 4397 RVA: 0x001ACE38 File Offset: 0x001AB038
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

		// Token: 0x0600112E RID: 4398 RVA: 0x001ACE98 File Offset: 0x001AB098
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

		// Token: 0x0600112F RID: 4399 RVA: 0x001ACEEC File Offset: 0x001AB0EC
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

		// Token: 0x06001130 RID: 4400 RVA: 0x001ACF3C File Offset: 0x001AB13C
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

		// Token: 0x06001131 RID: 4401 RVA: 0x001ACF8C File Offset: 0x001AB18C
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
				flag2 = World.allConnectedChars.TryGetValue(int_0, out players) && players.CheckTheNumberOfTaskItems(int_1, int_2);
			}
			return flag2;
		}

		// Token: 0x06001132 RID: 4402 RVA: 0x001ACFE8 File Offset: 0x001AB1E8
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

		// Token: 0x06001133 RID: 4403 RVA: 0x001AD074 File Offset: 0x001AB274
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

		// Token: 0x06001134 RID: 4404 RVA: 0x001AD0C4 File Offset: 0x001AB2C4
		public void ThietLapNhanVat_Cash(int int_0, int int_1, int int_2)
		{
			bool flag = int_0 == 1;
			if (flag)
			{
				this.string_5 = new StackTrace().GetFrame(0).GetMethod().Name;
			}
			else
			{
				Players players;
				bool flag2 = World.allConnectedChars.TryGetValue(int_0, out players);
				if (flag2)
				{
					players.KiemSoatCash_SoLuong(int_1, int_2);
					players.Save_CashData();
				}
			}
		}

		// Token: 0x06001135 RID: 4405 RVA: 0x001AD11C File Offset: 0x001AB31C
		public void ThietLapNhanVat_ThanhVien(int int_0, int int_1)
		{
			bool flag = int_0 == 1;
			if (flag)
			{
				this.string_6 = new StackTrace().GetFrame(0).GetMethod().Name;
			}
			else
			{
				Players players;
				bool flag2 = World.allConnectedChars.TryGetValue(int_0, out players);
				if (flag2)
				{
					DateTime fld_VIPTIM = players.FLD_VIPTIM;
					DateTime dateTime = ((!(fld_VIPTIM < DateTime.Now)) ? fld_VIPTIM.AddMonths(int_1) : DateTime.Now.AddMonths(int_1));
					players.FLD_VIP = 1;
					players.FLD_VIPTIM = dateTime;
					players.SaveMemberData();
				}
			}
		}

		// Token: 0x06001136 RID: 4406 RVA: 0x001AD1AC File Offset: 0x001AB3AC
		public void ThietLapLevelOnlineLanDau(int int_0, int int_1)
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
					bool flag3 = World.Server_TraiNghiem_QuaTang != "";
					if (flag3)
					{
						int num = 0;
						try
						{
							string[] array = World.Server_TraiNghiem_QuaTang.Split(new char[] { ',' });
							num = 1;
							players.Player_WuXun = int.Parse(array[1]);
							num = 2;
							players.Player_VoHoang = int.Parse(array[2]);
							num = 3;
							players.Player_Money = (long)int.Parse(array[3]);
							players.Player_MoneyX = (long)int.Parse(array[3]);
							num = 4;
							players.KiemSoatCash_SoLuong(int.Parse(array[4]), 1);
							num = 5;
							players.Player_ExpErience = int.Parse(array[5]);
							num = 6;
							players.ThangThienVoCong_DiemSo = int.Parse(array[6]);
							num = 7;
							players.CharacterExperience = (long)World.lever[int.Parse(array[0])];
							players.Player_Level = int.Parse(array[0]);
							goto IL_21B;
						}
						catch
						{
							Form1.WriteLine(1, "Add Trải nghiệm server phạm sai lầm tại : " + num.ToString());
							players.Player_WuXun = 0;
							players.Player_VoHoang = 0;
							players.Player_Money = 10000L;
							players.Player_MoneyX = 10000L;
							players.KiemSoatCash_SoLuong(0, 1);
							players.Player_ExpErience = 0;
							players.ThangThienVoCong_DiemSo = 0;
							players.CharacterExperience = (long)World.lever[1];
							players.Player_Level = 1;
							goto IL_21B;
						}
					}
					players.Player_Zx = new Random().Next(1, 3);
					players.Player_Job_leve = 0;
					players.Player_WuXun = 6000000;
					players.Player_Money = 9000000000L;
					players.Player_MoneyX = 9000000000L;
					players.Player_ExpErience = 900000000;
					players.ThangThienVoCong_DiemSo = 900000000;
					players.CharacterExperience = (long)World.lever[int_1];
					players.Player_Level = int_1;
					IL_21B:
					players.Save_CashData();
					players.TinhToan_NhanVatCoBan_DuLieu3();
					players.UpdateKinhNghiemVaTraiNghiem();
					players.UpdateMoneyAndWeight();
					players.StoredProcedureForSavingCharacterData();
					players.SaveThePersonalwarehouseStoredProcedure();
					players.SaveTheComprehensivewarehouseStoredProcedure();
					players.SaveGangData();
					players.SaveThienPhuDataProdure();
				}
			}
		}

		// Token: 0x06001137 RID: 4407 RVA: 0x001AD428 File Offset: 0x001AB628
		public void ItemUse(int int_0, int int_1, int int_2)
		{
			bool flag = int_0 == 1;
			if (flag)
			{
				this.string_8 = new StackTrace().GetFrame(0).GetMethod().Name;
			}
			else
			{
				Players players;
				bool flag2 = World.allConnectedChars.TryGetValue(int_0, out players);
				if (flag2)
				{
					players.ItemUse(1, int_1, int_2);
				}
			}
		}

		// Token: 0x06001138 RID: 4408 RVA: 0x001AD47C File Offset: 0x001AB67C
		public void XoaBo_VatPham(int int_0, int int_1, int int_2)
		{
			bool flag = int_0 == 1;
			if (flag)
			{
				this.string_9 = new StackTrace().GetFrame(0).GetMethod().Name;
			}
			else
			{
				Players players;
				bool flag2 = World.allConnectedChars.TryGetValue(int_0, out players);
				if (flag2)
				{
					players.SubtractItems(int_1, int_2);
				}
			}
		}

		// Token: 0x06001139 RID: 4409 RVA: 0x001AD4D0 File Offset: 0x001AB6D0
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
						bool flag3 = Buffer.ToInt32(players.Item_In_Bag[i].VatPham_ID, 0) == int_1;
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

		// Token: 0x0600113A RID: 4410 RVA: 0x001AD564 File Offset: 0x001AB764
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

		// Token: 0x0600113B RID: 4411 RVA: 0x001AD5B8 File Offset: 0x001AB7B8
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

		// Token: 0x0600113C RID: 4412 RVA: 0x001AD608 File Offset: 0x001AB808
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

		// Token: 0x0600113D RID: 4413 RVA: 0x001AD658 File Offset: 0x001AB858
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

		// Token: 0x0600113E RID: 4414 RVA: 0x001AD6A8 File Offset: 0x001AB8A8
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

		// Token: 0x0600113F RID: 4415 RVA: 0x001AD6F8 File Offset: 0x001AB8F8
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

		// Token: 0x06001140 RID: 4416 RVA: 0x001AD74C File Offset: 0x001AB94C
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
					players.CharacterToProfession(int_1, int_2);
				}
			}
		}

		// Token: 0x06001141 RID: 4417 RVA: 0x001AD7A0 File Offset: 0x001AB9A0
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

		// Token: 0x06001142 RID: 4418 RVA: 0x001AD800 File Offset: 0x001ABA00
		public int Find_Package_Empty_Number(int int_0)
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
					num = players.Find_Package_Empty_Number();
				}
				else
				{
					num = -1;
				}
			}
			return num;
		}

		// Token: 0x06001143 RID: 4419 RVA: 0x001AD860 File Offset: 0x001ABA60
		public List<int> GetParcelVacancyPositionGroup(int int_0, int int_1)
		{
			bool flag = int_0 == 1;
			List<int> list;
			if (flag)
			{
				this.string_19 = new StackTrace().GetFrame(0).GetMethod().Name;
				list = null;
			}
			else
			{
				Players players;
				bool flag2 = World.allConnectedChars.TryGetValue(int_0, out players);
				if (flag2)
				{
					list = players.GetParcelVacancyPositionGroup(int_1);
				}
				else
				{
					list = new List<int>();
				}
			}
			return list;
		}

		// Token: 0x06001144 RID: 4420 RVA: 0x001AD8C4 File Offset: 0x001ABAC4
		public int GetTaskStage(int int_0, int int_1)
		{
			bool flag = int_0 == 1;
			int num;
			if (flag)
			{
				this.string_20 = new StackTrace().GetFrame(0).GetMethod().Name;
				num = 0;
			}
			else
			{
				Players players;
				bool flag2 = World.allConnectedChars.TryGetValue(int_0, out players);
				if (flag2)
				{
					num = players.GetTaskStage(int_1);
				}
				else
				{
					num = 0;
				}
			}
			return num;
		}

		// Token: 0x06001145 RID: 4421 RVA: 0x001AD924 File Offset: 0x001ABB24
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

		// Token: 0x06001146 RID: 4422 RVA: 0x001AD980 File Offset: 0x001ABB80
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

		// Token: 0x06001147 RID: 4423 RVA: 0x001AD9DC File Offset: 0x001ABBDC
		public void AddItemScript(int int_0, int int_1, int int_2, int int_3)
		{
			bool flag = int_0 == 1;
			if (flag)
			{
				this.string_23 = new StackTrace().GetFrame(0).GetMethod().Name;
			}
			else
			{
				Players players;
				bool flag2 = World.allConnectedChars.TryGetValue(int_0, out players);
				if (flag2)
				{
					players.AddItemScript(int_1, int_2, int_3);
				}
			}
		}

		// Token: 0x06001148 RID: 4424 RVA: 0x001ADA30 File Offset: 0x001ABC30
		public bool ObtainQuestItems(int int_0, int int_1, int int_2)
		{
			bool flag = int_0 == 1;
			bool flag2;
			if (flag)
			{
				this.string_24 = new StackTrace().GetFrame(0).GetMethod().Name;
				flag2 = false;
			}
			else
			{
				Players players;
				flag2 = World.allConnectedChars.TryGetValue(int_0, out players) && players.ObtainQuestItems(int_1, int_2);
			}
			return flag2;
		}

		// Token: 0x06001149 RID: 4425 RVA: 0x001ADA8C File Offset: 0x001ABC8C
		public void GiaTangNhiemVu_VatPham(int int_0, int int_1, int int_2)
		{
			bool flag = int_0 == 1;
			if (flag)
			{
				this.string_25 = new StackTrace().GetFrame(0).GetMethod().Name;
			}
			else
			{
				Players players;
				bool flag2 = World.allConnectedChars.TryGetValue(int_0, out players);
				if (flag2)
				{
					players.SetUpQuestItems(int_1, int_2);
				}
			}
		}

		// Token: 0x0600114A RID: 4426 RVA: 0x001ADAE0 File Offset: 0x001ABCE0
		public void IncreaseItemWithAttributes(int int_0, int int_1, int int_2, int int_3, int int_4, int int_5, int int_6, int int_7, int int_8, int int_9, int int_10, int int_11, int int_12, int int_13)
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
					players.AddItemOptions(int_1, int_2, int_3, int_4, int_5, int_6, int_7, int_8, int_9, int_10, int_11, int_12, int_13, 0);
				}
			}
		}

		// Token: 0x0600114B RID: 4427 RVA: 0x001ADB48 File Offset: 0x001ABD48
		public void TaskPromptDataSending(int int_0, int int_1, int int_2, int int_3)
		{
			bool flag = int_0 == 1;
			if (flag)
			{
				this.string_27 = new StackTrace().GetFrame(0).GetMethod().Name;
			}
			else
			{
				Players players;
				bool flag2 = World.allConnectedChars.TryGetValue(int_0, out players);
				if (flag2)
				{
					players.TaskPromptDataSending(int_1, int_2, int_3);
				}
			}
		}

		// Token: 0x0600114C RID: 4428 RVA: 0x001ADB9C File Offset: 0x001ABD9C
		public void HeThongNhacNho(int int_0, string string_54, int int_1, string string_55)
		{
			bool flag = int_0 == 1;
			if (flag)
			{
				this.string_28 = new StackTrace().GetFrame(0).GetMethod().Name;
			}
			else
			{
				Players players;
				bool flag2 = World.allConnectedChars.TryGetValue(int_0, out players);
				if (flag2)
				{
					players.HeThongNhacNho(string_54, int_1, string_55);
				}
			}
		}

		// Token: 0x0600114D RID: 4429 RVA: 0x001ADBF0 File Offset: 0x001ABDF0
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

		// Token: 0x0600114E RID: 4430 RVA: 0x001ADC44 File Offset: 0x001ABE44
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
					players.LearningSkills(int_1, int_2, 0);
				}
			}
		}

		// Token: 0x0600114F RID: 4431 RVA: 0x001ADC98 File Offset: 0x001ABE98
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

		// Token: 0x06001150 RID: 4432 RVA: 0x001ADCE8 File Offset: 0x001ABEE8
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

		// Token: 0x06001151 RID: 4433 RVA: 0x001ADD38 File Offset: 0x001ABF38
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

		// Token: 0x06001152 RID: 4434 RVA: 0x001ADD88 File Offset: 0x001ABF88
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

		// Token: 0x06001153 RID: 4435 RVA: 0x001ADDD8 File Offset: 0x001ABFD8
		public void GuiThongBao(string string_54, int int_0)
		{
			bool flag = string_54 == "1";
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
							switch (int_0)
							{
							case 0:
								players.SystemNotification(string_54);
								break;
							case 1:
								players.SystemRollingAnnouncement(string_54);
								break;
							case 2:
								players.HeThongNhacNho(string_54, 10, "Hệ thống tin tức");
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

		// Token: 0x04000AB2 RID: 2738
		public Dictionary<int, LuaFunction> NhiemVuSuKien_DanhSach = new Dictionary<int, LuaFunction>();

		// Token: 0x04000AB3 RID: 2739
		public string ScriptMenu = "script";

		// Token: 0x04000AB4 RID: 2740
		public LuaFunction QuaiVatTuVongEvent;

		// Token: 0x04000AB5 RID: 2741
		public LuaFunction MoRaVatPhamEvent;

		// Token: 0x04000AB6 RID: 2742
		public Lua pLuaVM;

		// Token: 0x04000AB7 RID: 2743
		private string string_0;

		// Token: 0x04000AB8 RID: 2744
		private string string_1;

		// Token: 0x04000AB9 RID: 2745
		private string string_2;

		// Token: 0x04000ABA RID: 2746
		private string string_3;

		// Token: 0x04000ABB RID: 2747
		private string string_4;

		// Token: 0x04000ABC RID: 2748
		private string string_5;

		// Token: 0x04000ABD RID: 2749
		private string string_6;

		// Token: 0x04000ABE RID: 2750
		private string string_7;

		// Token: 0x04000ABF RID: 2751
		private string string_8;

		// Token: 0x04000AC0 RID: 2752
		private string string_9;

		// Token: 0x04000AC1 RID: 2753
		private string string_10;

		// Token: 0x04000AC2 RID: 2754
		private string string_11;

		// Token: 0x04000AC3 RID: 2755
		private string string_12;

		// Token: 0x04000AC4 RID: 2756
		private string string_13;

		// Token: 0x04000AC5 RID: 2757
		private string string_14;

		// Token: 0x04000AC6 RID: 2758
		private string string_15;

		// Token: 0x04000AC7 RID: 2759
		private string string_16;

		// Token: 0x04000AC8 RID: 2760
		private string string_17;

		// Token: 0x04000AC9 RID: 2761
		private string string_18;

		// Token: 0x04000ACA RID: 2762
		private string string_19;

		// Token: 0x04000ACB RID: 2763
		private string string_20;

		// Token: 0x04000ACC RID: 2764
		private string string_21;

		// Token: 0x04000ACD RID: 2765
		private string string_22;

		// Token: 0x04000ACE RID: 2766
		private string string_23;

		// Token: 0x04000ACF RID: 2767
		private string string_24;

		// Token: 0x04000AD0 RID: 2768
		private string string_25;

		// Token: 0x04000AD1 RID: 2769
		private string string_26;

		// Token: 0x04000AD2 RID: 2770
		private string string_27;

		// Token: 0x04000AD3 RID: 2771
		private string string_28;

		// Token: 0x04000AD4 RID: 2772
		private string string_29;

		// Token: 0x04000AD5 RID: 2773
		private string string_30;

		// Token: 0x04000AD6 RID: 2774
		private string string_31;

		// Token: 0x04000AD7 RID: 2775
		private string string_32;

		// Token: 0x04000AD8 RID: 2776
		private string string_33;

		// Token: 0x04000AD9 RID: 2777
		private string string_34;

		// Token: 0x04000ADA RID: 2778
		private string string_35;

		// Token: 0x04000ADB RID: 2779
		private string string_36;

		// Token: 0x04000ADC RID: 2780
		private string string_37;

		// Token: 0x04000ADD RID: 2781
		private string string_38;

		// Token: 0x04000ADE RID: 2782
		private string string_39;

		// Token: 0x04000ADF RID: 2783
		private string string_40;

		// Token: 0x04000AE0 RID: 2784
		private string string_41;

		// Token: 0x04000AE1 RID: 2785
		private string string_42;

		// Token: 0x04000AE2 RID: 2786
		private string string_43;

		// Token: 0x04000AE3 RID: 2787
		private string string_44;

		// Token: 0x04000AE4 RID: 2788
		private string string_45;

		// Token: 0x04000AE5 RID: 2789
		private string string_46;

		// Token: 0x04000AE6 RID: 2790
		private string string_47;

		// Token: 0x04000AE7 RID: 2791
		private string string_48;

		// Token: 0x04000AE8 RID: 2792
		private string string_49;

		// Token: 0x04000AE9 RID: 2793
		private string string_50;

		// Token: 0x04000AEA RID: 2794
		private string string_51;

		// Token: 0x04000AEB RID: 2795
		private string string_52;

		// Token: 0x04000AEC RID: 2796
		private string string_53;

		// Token: 0x04000AED RID: 2797
		private string _SetPlayer_Karma;

		// Token: 0x04000AEE RID: 2798
		private string _UpdatePowerAndStatus;

		// Token: 0x04000AEF RID: 2799
		private string _Set_NhanVat_CongHien_BangHoi;

		// Token: 0x04000AF0 RID: 2800
		private string _Moving;

		// Token: 0x04000AF1 RID: 2801
		private string _Fireworks;

		// Token: 0x04000AF2 RID: 2802
		private string _OpenStore;

		// Token: 0x04000AF3 RID: 2803
		private string _OpenStore2;

		// Token: 0x04000AF4 RID: 2804
		private string _Get_Random;
	}
}
