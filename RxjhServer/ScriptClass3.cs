using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;
using LuaInterface;
using MoonSharp.Interpreter;
using RxjhServer.DbClss;

namespace RxjhServer
{
    public class ScriptClass
    {
        private Script luaScript;
        private bool isScriptApiRegistered = false;
        public string ScriptMenu = "Script";
        public Script pLuaVM;
        public ScriptClass()
        {

            luaScript = new Script();
            pLuaVM = new Script();
            this.DangKy_ScriptAPI();
            if (!isScriptApiRegistered)
            {
                Form1.WriteLine(2, "Lỗi: Đăng ký Script API không thành công.");
                return;
            }

            this.ScriptMenu = Application.StartupPath + "\\Script";
            this.GetUrlDirectory(this.ScriptMenu);
            Form1.WriteLine(2, "Tải dữ liệu Script hoàn thành");
            this.RegisterEvent();
        }

        public void RegisterEvent()
        {
            if (!isScriptApiRegistered || luaScript == null)
            {
                Form1.WriteLine(2, "Lỗi: Đăng ký Script API chưa hoàn thành hoặc luaScript chưa được khởi tạo.");
                return;
            }

            // Thử lấy hàm Lua OpenItmeTrigGer
            this.MoRaVatPhamEvent = luaScript.Globals.Get("OpenItmeTrigGer").Function;
            if (this.MoRaVatPhamEvent != null)
            {
                Form1.WriteLine(1, "Hàm Lua 'OpenItmeTrigGer' đã được nạp thành công.");
            }
            else
            {
                Form1.WriteLine(2, "Lỗi: Hàm Lua 'OpenItmeTrigGer' không tìm thấy hoặc không được nạp.");
            }

            // Thử lấy hàm Lua DestroyMonster
            this.QuaiVatTuVongEvent = luaScript.Globals.Get("DestroyMonster").Function;
            if (this.QuaiVatTuVongEvent != null)
            {
                Form1.WriteLine(1, "Hàm Lua 'DestroyMonster' đã được nạp thành công.");
            }
            else
            {
                Form1.WriteLine(2, "Lỗi: Hàm Lua 'DestroyMonster' không tìm thấy hoặc không được nạp.");
            }

            // Kiểm tra nếu một trong hai hàm không được nạp đúng cách
            if (this.MoRaVatPhamEvent == null || this.QuaiVatTuVongEvent == null)
            {
                Form1.WriteLine(2, "Lỗi: Một trong các hàm Lua không được nạp đúng cách.");
                return;
            }
        }


        public void SetUrlFile(string string_54)
        {
            if (Buffer.IsEquals(Path.GetExtension(string_54), ".lua"))
            {
                try
                {
                    if (luaScript != null)
                    {
                        luaScript.DoFile(string_54);
                    }
                    else
                    {
                        Form1.WriteLine(2, "luaScript chưa được khởi tạo.");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                    Form1.WriteLine(2, "加载LuaScript error" + ex.Message);
                }
            }
        }

        public void GetUrlDirectory(string string_54)
        {
            if (Directory.Exists(string_54))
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

        public void GetUrlDirectoryS(string string_54)
        {
            string[] directories = Directory.GetDirectories(string_54);
            foreach (string text in directories)
            {
                this.GetUrlDirectory(text);
            }
        }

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

        public void DangKy_ScriptAPI()
        {
            int num = 0;
            try
            {
                num = 1;
                this.KhoiTao_FuctionName();
                this.luaScript = new Script();

                // Đăng ký các hàm C# vào Lua thông qua MoonSharp
                num = 2;
                this.luaScript.Globals["SendMissionMsg"] = (Action<int, int, int, int>)this.SendMissionMsg;
                num = 3;
                this.luaScript.Globals["SendSysMsg"] = (Action<int, string, int>)this.SendSysMsg;
                this.luaScript.Globals["SendKongfuMsg"] = (Action<int, int, int>)this.SendKongfuMsg;
                this.luaScript.Globals["SendNoticeMsg"] = (Action<int, int, int>)this.SendNoticeMsg;
                this.luaScript.Globals["AddQuest"] = (Action<int, int, int>)this.AddQuest;
                this.luaScript.Globals["AddMission"] = (Action<int, int, int>)this.AddMission;
                this.luaScript.Globals["AddStKongfu"] = (Action<int, int, int>)this.AddStKongfu;
                this.luaScript.Globals["AddQigong"] = (Action<int, int, int>)this.AddQigong;
                this.luaScript.Globals["AddSkill"] = (Action<int, int, int>)this.AddSkill;
                this.luaScript.Globals["AddSkillBook6"] = (Action<int, int>)this.AddSkillBook6;
                this.luaScript.Globals["AddSkillBook7"] = (Action<int, int>)this.AddSkillBook7;
                this.luaScript.Globals["AddSkillBook8"] = (Action<int, int>)this.AddSkillBook8;
                this.luaScript.Globals["AddSkillBook9"] = (Action<int, int>)this.AddSkillBook9;
                this.luaScript.Globals["AddItme"] = (Action<int, int, int>)this.AddItme;
              //  this.luaScript.Globals["AddItmeProp"] = (Action<int, int, int, int, int, int, int, int, int, int, int, int, int, int>)this.AddItmeProp;
                this.luaScript.Globals["DelItme"] = (Action<int, int, int>)this.DelItme;
                this.luaScript.Globals["AddQuestItme"] = (Action<int, int, int>)this.AddQuestItme;
                this.luaScript.Globals["DelQuestItme"] = (Action<int, int, int>)this.DelQuestItme;
                this.luaScript.Globals["GetWorldItme"] = (Func<int, ItmeClass>)this.GetWorldItme;
                this.luaScript.Globals["GetPlayer"] = (Func<int, Players>)this.GetPlayerThis;
             //   this.luaScript.Globals["GetQuestLevel"] = (Func<int, int, int>)this.GetQuestLevel;
                this.luaScript.Globals["GetPackage"] = (Func<int, int>)this.GetParcelVacancyPosition;
                this.luaScript.Globals["GetPackagenum"] = (Func<int, int>)this.Find_Package_Empty_Number;
                this.luaScript.Globals["GetPackages"] = (Func<int, int, List<int>>)this.GetParcelVacancyPositionGroup;
                this.luaScript.Globals["GetPakItme"] = (Func<int, int, int>)this.GetPackagedItems;
                this.luaScript.Globals["GetQuestItme"] = (Func<int, int, int, bool>)this.ObtainQuestItems;
                this.luaScript.Globals["SetPlayerTransfer"] = (Action<int, int, int>)this.CharacterToProfession;
                this.luaScript.Globals["SetQigong"] = (Action<int, int>)this.NewLearningQigong;
                this.luaScript.Globals["SetPlayerLevel"] = (Action<int, int>)this.ThietLapLevelOnlineLanDau;
                this.luaScript.Globals["SetPlayerVIP"] = (Action<int, int>)this.ThietLapNhanVat_ThanhVien;
                this.luaScript.Globals["SetPlayerRxpiont"] = (Action<int, int, int>)this.ThietLapNhanVat_Cash;
                this.luaScript.Globals["UpGongFu"] = (Action<int, int>)this.UpdateMartialArtsAndStatusWrapper;
                this.luaScript.Globals["UpMoney"] = (Action<int, int>)this.UpdateMoneyAndWeightWrapper;
                this.luaScript.Globals["UpExp"] = (Action<int>)this.UpdateKinhNghiemVaTraiNghiem;
                this.luaScript.Globals["UpYzbItme"] = (Action<int>)this.KhoiTaoBanDau_ChungToiDa_TrangBiVatPham;
                this.luaScript.Globals["UpUseItme"] = (Action<int, int, int>)this.ItemUse;
                this.luaScript.Globals["CheckQitemNum"] = (Func<int, int, int, bool>)this.CheckTheNumberOfTaskItems;
                this.luaScript.Globals["UpHpMpSp"] = (Action<int>)this.CapNhat_HP_MP_SP;
                this.luaScript.Globals["UpPlayerBase"] = (Action<int>)this.TinhToan_NhanVatCoBan_DuLieu;
                this.luaScript.Globals["AddStateItems"] = (Action<int, int, int, int, int, int>)this.ThemVao_TrangThaiVatPham;
                num = 3;
                this.luaScript.Globals["GetPlayer_Name"] = (Func<int, string>)this.GetPlayer_Name;
                this.luaScript.Globals["GetPlayer_Level"] = (Func<int, int>)this.GetPlayer_Level;
                this.luaScript.Globals["GetPlayer_Job"] = (Func<int, int>)this.GetPlayer_Job;
                this.luaScript.Globals["GetPlayer_Zx"] = (Func<int, int>)this.GetPlayer_Zx;
                this.luaScript.Globals["GetPlayer_Job_Level"] = (Func<int, int>)this.GetPlayer_Job_Level;
                this.luaScript.Globals["GetPlayer_Qigong_Point"] = (Func<int, int>)this.GetPlayer_Qigong_Point;
                this.luaScript.Globals["GetPlayer_Sex"] = (Func<int, int>)this.GetPlayer_Sex;
                this.luaScript.Globals["SetPlayer_Money"] = (Action<int, int>)this.SetPlayer_Money;
                this.luaScript.Globals["GetPlayer_Wx"] = (Func<int, int>)this.GetPlayer_Wx;
                this.luaScript.Globals["SetPlayer_Wx"] = (Action<int, int>)this.SetPlayer_Wx;
                num = 4;
                this.luaScript.Globals["GetWorldItme_Level"] = (Func<int, int>)this.GetWorldItme_Level;
                this.luaScript.Globals["GetWorldItme_Zx"] = (Func<int, int>)this.GetWorldItme_Zx;
                this.luaScript.Globals["GetWorldItme_Reside1"] = (Func<int, int>)this.GetWorldItme_Reside1;
                this.luaScript.Globals["GetWorldItme_Job_Level"] = (Func<int, int>)this.GetWorldItme_Job_Level;
                this.luaScript.Globals["SetPlayer_ExpErience"] = (Action<int, int>)this.SetPlayer_ExpErience;
                this.luaScript.Globals["GetPlayer_ExpErience"] = (Func<int, int>)this.GetPlayer_ExpErience;
                num = 5;
                this.luaScript.Globals["SetPlayer_Karma"] = (Action<int, int>)this.SetPlayer_Karma;
                this.luaScript.Globals["UpdatePowerAndStatus"] = (Action<int>)this.UpdatePowerAndStatus;
                this.luaScript.Globals["Set_NhanVat_CongHien_BangHoi"] = (Action<int, int>)this.Set_NhanVat_CongHien_BangHoi;
                this.luaScript.Globals["Moving"] = (Action<int, int, int, int>)this.Moving;
                this.luaScript.Globals["Fireworks"] = (Action<int, int>)this.Fireworks;
                this.luaScript.Globals["OpenStore"] = (Action<int, int, int>)this.OpenStore;
                this.luaScript.Globals["OpenStore2"] = (Action<int, int, int>)this.OpenStore2;
                this.luaScript.Globals["GetRandom"] = (Func<int, int, int>)this.Get_Random;

                isScriptApiRegistered = true;
            }
            catch (Exception ex)
            {
                Form1.WriteLine(2, num.ToString() + "|DangKy_ScriptAPIerror-" + ex.Message);
            }
        }
        public void SendSysMsg(int userWorldId, string message, int type)
        {
            // Logic to send system message
            Console.WriteLine($"Sending system message: UserWorldId={userWorldId}, Message={message}, Type={type}");
        }

        public void SendKongfuMsg(int userWorldId, int kongfuId, int level)
        {
            // Logic to send Kongfu message
            Console.WriteLine($"Sending Kongfu message: UserWorldId={userWorldId}, KongfuId={kongfuId}, Level={level}");
        }

        public void SendNoticeMsg(int userWorldId, int noticeId, int type)
        {
            // Logic to send notice message
            Console.WriteLine($"Sending notice message: UserWorldId={userWorldId}, NoticeId={noticeId}, Type={type}");
        }

        public void AddQuest(int userWorldId, int questId, int progress)
        {
            // Logic to add a quest
            Console.WriteLine($"Adding quest: UserWorldId={userWorldId}, QuestId={questId}, Progress={progress}");
        }

        public void AddMission(int userWorldId, int missionId, int status)
        {
            // Logic to add a mission
            Console.WriteLine($"Adding mission: UserWorldId={userWorldId}, MissionId={missionId}, Status={status}");
        }

        public void AddStKongfu(int userWorldId, int kongfuId, int strength)
        {
            // Logic to add StKongfu
            Console.WriteLine($"Adding StKongfu: UserWorldId={userWorldId}, KongfuId={kongfuId}, Strength={strength}");
        }

        public void AddQigong(int userWorldId, int qigongId, int power)
        {
            // Logic to add Qigong
            Console.WriteLine($"Adding Qigong: UserWorldId={userWorldId}, QigongId={qigongId}, Power={power}");
        }

        public void AddSkill(int userWorldId, int skillId, int level)
        {
            // Logic to add a skill
            Console.WriteLine($"Adding skill: UserWorldId={userWorldId}, SkillId={skillId}, Level={level}");
        }

        public void AddSkillBook6(int userWorldId, int bookId)
        {
            // Logic to add Skill Book 6
            Console.WriteLine($"Adding Skill Book 6: UserWorldId={userWorldId}, BookId={bookId}");
        }

        public void AddSkillBook7(int userWorldId, int bookId)
        {
            // Logic to add Skill Book 7
            Console.WriteLine($"Adding Skill Book 7: UserWorldId={userWorldId}, BookId={bookId}");
        }

        public void AddSkillBook8(int userWorldId, int bookId)
        {
            // Logic to add Skill Book 8
            Console.WriteLine($"Adding Skill Book 8: UserWorldId={userWorldId}, BookId={bookId}");
        }

        public void AddSkillBook9(int userWorldId, int bookId)
        {
            // Logic to add Skill Book 9
            Console.WriteLine($"Adding Skill Book 9: UserWorldId={userWorldId}, BookId={bookId}");
        }

        public void AddItme(int userWorldId, int itemId, int quantity)
        {
            // Logic to add an item
            Console.WriteLine($"Adding item: UserWorldId={userWorldId}, ItemId={itemId}, Quantity={quantity}");
        }

        //public void AddItmeProp(int userWorldId, int itemId, int slot, int prop1, int prop2, int prop3, int prop4, int prop5, int prop6, int prop7, int prop8, int prop9, int prop10, int prop11, int prop12,int prop13, int prop14)
        //{
        //    // Logic để xử lý việc thêm thuộc tính cho vật phẩm
        //    Console.WriteLine($"Adding item properties: UserWorldId={userWorldId}, ItemId={itemId}, Slot={slot}, Prop1={prop1}, Prop2={prop2}, Prop3={prop3}, Prop4={prop4}, Prop5={prop5}, Prop6={prop6}, Prop7={prop7}, Prop8={prop8}, Prop9={prop9}, Prop10={prop10}, Prop11={prop11}, Prop12={prop12}, Prop13={prop13}, Prop14={prop14}");
        //}



        public void DelItme(int userWorldId, int itemId, int quantity)
        {
            // Logic to delete an item
            Console.WriteLine($"Deleting item: UserWorldId={userWorldId}, ItemId={itemId}, Quantity={quantity}");
        }

        public void AddQuestItme(int userWorldId, int questId, int itemId)
        {
            // Logic to add a quest item
            Console.WriteLine($"Adding quest item: UserWorldId={userWorldId}, QuestId={questId}, ItemId={itemId}");
        }

        public void DelQuestItme(int userWorldId, int questId, int itemId)
        {
            // Logic to delete a quest item
            Console.WriteLine($"Deleting quest item: UserWorldId={userWorldId}, QuestId={questId}, ItemId={itemId}");
        }
        public void SendMissionMsg(int userWorldId, int itemId, int missionId, int site)
        {
            // Logic để xử lý thông điệp nhiệm vụ (Mission Message)



            // Bạn có thể tùy chỉnh logic bên trong này tùy theo yêu cầu của trò chơi.
            Console.WriteLine($"Sending mission message: UserWorldId={userWorldId}, ItemId={itemId}, MissionId={missionId}, Site={site}");
        }
        public string _Fireworks;
        // Các phương thức khác trong lớp ScriptClass...

        public void Fireworks(int userseri, int itemid)
        {
            if (userseri == 1)
            {
                this._Fireworks = new StackTrace().GetFrame(0).GetMethod().Name;
            }
            else
            {
                if (World.allConnectedChars.TryGetValue(userseri, out Players players))
                {
                    players.Fireworks(itemid, players.CharacterFullServerID);
                }
            }
        }
        public string _Get_Random;
        public int Get_Random(int min, int max)
        {
            int num = 0;
            try
            {
                if (min == -1 && max == -1)
                {
                    this._Get_Random = new StackTrace().GetFrame(0).GetMethod().Name;
                    Form1.WriteLine(1, "_Get_Random : " + this._Get_Random);
                    return -1;
                }
                else
                {
                    num = new Random(World.GetRandomSeed()).Next(min, max);
                    return num;
                }
            }
            catch (Exception ex)
            {
                Form1.WriteLine(2, $"GetRandom error : num [{num}] : {ex}");
                return -1;
            }
        }
        public string _OpenStore2;
        public void OpenStore2(int userseri, int npcid, int actionid)
        {
            int num = 0;
            try
            {
                num = 1;
                if (userseri == 1)
                {
                    num = 2;
                    this._OpenStore2 = new StackTrace().GetFrame(0).GetMethod().Name;
                    num = 3;
                }
                else
                {
                    if (userseri == -1)
                    {
                        num = new Random(World.GetRandomSeed()).Next(0, 100);
                        Form1.WriteLine(0, "Random2 : " + num.ToString());
                    }
                    else
                    {
                        if (World.allConnectedChars.TryGetValue(userseri, out Players players))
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
                Form1.WriteLine(2, $"OpenStore error : num [{num}] : {ex}");
            }
        }
        public string _OpenStore;
        public void OpenStore(int userseri, int npcid, int actionid)
        {
            int num = 0;
            try
            {
                num = 1;
                if (userseri == 1)
                {
                    num = 2;
                    this._OpenStore = new StackTrace().GetFrame(0).GetMethod().Name;
                    num = 3;
                }
                else
                {
                    if (userseri == -1)
                    {
                        num = new Random(World.GetRandomSeed()).Next(0, 100);
                        Form1.WriteLine(0, "Random : " + num.ToString());
                    }
                    else
                    {
                        if (World.allConnectedChars.TryGetValue(userseri, out Players players))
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
                Form1.WriteLine(2, $"OpenStore error : num [{num}] : {ex}");
            }
        }
        public string _Moving;
        public void Moving(int userseri, int x, int y, int map)
        {
            if (userseri == 1)
            {
                this._Moving = new StackTrace().GetFrame(0).GetMethod().Name;
            }
            else
            {
                if (World.allConnectedChars.TryGetValue(userseri, out Players players))
                {
                    players.Mobile((float)x, (float)y, 15f, map, 0);
                }
            }
        }
        public string _Set_NhanVat_CongHien_BangHoi;
        public void Set_NhanVat_CongHien_BangHoi(int userseri, int soluong)
        {
            if (userseri == 1)
            {
                this._Set_NhanVat_CongHien_BangHoi = new StackTrace().GetFrame(0).GetMethod().Name;
            }
            else
            {
                if (World.allConnectedChars.TryGetValue(userseri, out Players players))
                {
                    players.BangPhai_DoCongHien += soluong;
                    players.GameMessage($"Baòn ðaÞ côìng hiêìn : {soluong} ðiêÒm cho [{players.GangName}]", 22, "");
                    RxjhClass.CapNhat_NhanVat_CongHien_BangPhai(players.UserName, soluong);
                    RxjhClass.CapNhat_BangPhai_CongHien(players.GangName, soluong);
                    RxjhClass.CapNhat_BangPhai_TaiNguyen(players.GangName, soluong);
                }
            }
        }

        public string _updatePowerAndStatus;

        public void UpdatePowerAndStatus(int int_0)
        {
            if (int_0 == 1)
            {
                this._updatePowerAndStatus = new StackTrace().GetFrame(0).GetMethod().Name;
            }
            else
            {
                if (World.allConnectedChars.TryGetValue(int_0, out Players players))
                {
                    players.UpdateMartialArtsAndStatus();
                }
            }
        }

        public string _SetPlayer_Karma;
        public void SetPlayer_Karma(int userseri, int karma)
        {
            if (userseri == 0)
            {
                this._SetPlayer_Karma = new StackTrace().GetFrame(0).GetMethod().Name;
            }
            if (World.allConnectedChars.TryGetValue(userseri, out Players players))
            {
                players.NhanVatThienVaAc += karma;
            }
        }
        public string string_48;
        public int GetWorldItme_Level(int int_0)
        {
            if (int_0 == 0)
            {
                this.string_48 = new StackTrace().GetFrame(0).GetMethod().Name;
                return 0;
            }
            else
            {
                if (World.Itme.TryGetValue(int_0, out ItmeClass itmeClass))
                {
                    return itmeClass.FLD_LEVEL;
                }
                else
                {
                    return 0;
                }
            }
        }
        public string string_49;
        public int GetWorldItme_Zx(int int_0)
        {
            if (int_0 == 0)
            {
                this.string_49 = new StackTrace().GetFrame(0).GetMethod().Name;
                return 0;
            }
            else
            {
                if (World.Itme.TryGetValue(int_0, out ItmeClass itmeClass))
                {
                    return itmeClass.FLD_ZX;
                }
                else
                {
                    return 0;
                }
            }
        }
        public string string_50;
        public int GetWorldItme_Reside1(int int_0)
        {
            if (int_0 == 0)
            {
                this.string_50 = new StackTrace().GetFrame(0).GetMethod().Name;
                return 0;
            }
            else
            {
                if (World.Itme.TryGetValue(int_0, out ItmeClass itmeClass))
                {
                    return itmeClass.FLD_RESIDE1;
                }
                else
                {
                    return 0;
                }
            }
        }
        public string string_51;
        public int GetWorldItme_Job_Level(int int_0)
        {
            if (int_0 == 0)
            {
                this.string_51 = new StackTrace().GetFrame(0).GetMethod().Name;
                return 0;
            }
            else
            {
                if (World.Itme.TryGetValue(int_0, out ItmeClass itmeClass))
                {
                    return itmeClass.FLD_JOB_LEVEL;
                }
                else
                {
                    return 0;
                }
            }
        }
        public string string_52;
        public void SetPlayer_ExpErience(int int_0, int int_1)
        {
            if (int_0 == 1)
            {
                this.string_52 = new StackTrace().GetFrame(0).GetMethod().Name;
            }
            else
            {
                if (World.allConnectedChars.TryGetValue(int_0, out Players players))
                {
                    players.Player_ExpErience += int_1;
                }
            }
        }
        public string string_53;
        public int GetPlayer_ExpErience(int int_0)
        {
            if (int_0 == 1)
            {
                this.string_53 = new StackTrace().GetFrame(0).GetMethod().Name;
                return 0;
            }
            else
            {
                if (World.allConnectedChars.TryGetValue(int_0, out Players players))
                {
                    return players.Player_ExpErience;
                }
                else
                {
                    return 0;
                }
            }
        }
        public string string_47;
        public void SetPlayer_Wx(int int_0, int int_1)
        {
            if (int_0 == 1)
            {
                this.string_47 = new StackTrace().GetFrame(0).GetMethod().Name;
            }
            else
            {
                if (World.allConnectedChars.TryGetValue(int_0, out Players players))
                {
                    players.Player_WuXun += int_1;
                }
            }
        }
        public string string_46;
        public int GetPlayer_Wx(int int_0)
        {
            if (int_0 == 1)
            {
                this.string_46 = new StackTrace().GetFrame(0).GetMethod().Name;
                return 0;
            }
            else
            {
                if (World.allConnectedChars.TryGetValue(int_0, out Players players))
                {
                    return players.Player_WuXun;
                }
                else
                {
                    return 0;
                }
            }
        }
        public string string_45;
        public int GetPlayer_Sex(int int_0)
        {
            if (int_0 == 1)
            {
                this.string_45 = new StackTrace().GetFrame(0).GetMethod().Name;
                return 0;
            }
            else
            {
                if (World.allConnectedChars.TryGetValue(int_0, out Players players))
                {
                    return players.Player_Sex;
                }
                else
                {
                    return 0;
                }
            }
        }
        public string string_38;
        public string GetPlayer_Name(int int_0)
        {
            if (int_0 == 1)
            {
                this.string_38 = new StackTrace().GetFrame(0).GetMethod().Name;
                return string.Empty;
            }
            else
            {
                if (World.allConnectedChars.TryGetValue(int_0, out Players players))
                {
                    return players.UserName;
                }
                else
                {
                    return string.Empty;
                }
            }
        }
        public string string_43;
        public int GetPlayer_Qigong_Point(int int_0)
        {
            if (int_0 == 1)
            {
                this.string_43 = new StackTrace().GetFrame(0).GetMethod().Name;
                return 0;
            }
            else
            {
                if (World.allConnectedChars.TryGetValue(int_0, out Players players))
                {
                    return players.Player_Qigong_point;
                }
                else
                {
                    return 0;
                }
            }
        }
        public string string_44;
        public void SetPlayer_Money(int int_0, int int_1)
        {
            if (int_0 == 1)
            {
                this.string_44 = new StackTrace().GetFrame(0).GetMethod().Name;
            }
            else
            {
                if (World.allConnectedChars.TryGetValue(int_0, out Players players))
                {
                    players.KiemSoatGold_SoLuong((long)int_1, 1);
                }
            }
        }
        public string string_39;
        public int GetPlayer_Level(int int_0)
        {
            if (int_0 == 1)
            {
                this.string_39 = new StackTrace().GetFrame(0).GetMethod().Name;
                return 0;
            }
            else
            {
                if (World.allConnectedChars.TryGetValue(int_0, out Players players))
                {
                    return players.Player_Level;
                }
                else
                {
                    return 0;
                }
            }
        }
        public string string_40;
        public int GetPlayer_Job(int int_0)
        {
            if (int_0 == 1)
            {
                this.string_40 = new StackTrace().GetFrame(0).GetMethod().Name;
                return 0;
            }
            else
            {
                if (World.allConnectedChars.TryGetValue(int_0, out Players players))
                {
                    return players.Player_Job;
                }
                else
                {
                    return 0;
                }
            }
        }
        public string string_41;
        public int GetPlayer_Zx(int int_0)
        {
            if (int_0 == 1)
            {
                this.string_41 = new StackTrace().GetFrame(0).GetMethod().Name;
                return 0;
            }
            else
            {
                if (World.allConnectedChars.TryGetValue(int_0, out Players players))
                {
                    return players.Player_Zx;
                }
                else
                {
                    return 0;
                }
            }
        }
        public string string_42;
        public int GetPlayer_Job_Level(int int_0)
        {
            if (int_0 == 1)
            {
                this.string_42 = new StackTrace().GetFrame(0).GetMethod().Name;
                return 0;
            }
            else
            {
                if (World.allConnectedChars.TryGetValue(int_0, out Players players))
                {
                    return players.Player_Job_leve;
                }
                else
                {
                    return 0;
                }
            }
        }
        public string string_1;
        public void XoaBoNhiemVu_VatPham(int int_0, int int_1, int int_2)
        {
            if (int_0 == 1)
            {
                this.string_1 = new StackTrace().GetFrame(0).GetMethod().Name;
            }
            else
            {
                if (World.allConnectedChars.TryGetValue(int_0, out Players players))
                {
                    players.DelTaskItem(int_1, int_2);
                }
            }
        }
        public string string_3;
        public void TinhToan_NhanVatCoBan_DuLieu(int int_0)
        {
            if (int_0 == 1)
            {
                this.string_3 = new StackTrace().GetFrame(0).GetMethod().Name;
            }
            else
            {
                if (World.allConnectedChars.TryGetValue(int_0, out Players players))
                {
                    players.TinhToan_NhanVatCoBan_DuLieu();
                }
            }
        }
        public string string_0;
        public void CapNhat_HP_MP_SP(int int_0)
        {
            if (int_0 == 1)
            {
                this.string_0 = new StackTrace().GetFrame(0).GetMethod().Name;
            }
            else
            {
                if (World.allConnectedChars.TryGetValue(int_0, out Players players))
                {
                    players.CapNhat_HP_MP_SP();
                }
            }
        }
        public string string_2;
        public bool CheckTheNumberOfTaskItems(int int_0, int int_1, int int_2)
        {
            if (int_0 == 1)
            {
                this.string_2 = new StackTrace().GetFrame(0).GetMethod().Name;
                return false;
            }
            else
            {
                return World.allConnectedChars.TryGetValue(int_0, out Players players) && players.CheckTheNumberOfTaskItems(int_1, int_2);
            }
        }
        public string string_36;
        public void ThemVao_TrangThaiVatPham(int int_0, int int_1, int int_2, int int_3, int int_4, int int_5)
        {
            if (int_0 == 1)
            {
                this.string_36 = new StackTrace().GetFrame(0).GetMethod().Name;
            }
            else
            {
                if (World.allConnectedChars.TryGetValue(int_0, out Players players))
                {
                    if (players.AppendStatusNewList.Count > 0)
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
        public string string_4;
        public void LearningSkillsTips(int int_0)
        {
            if (int_0 == 1)
            {
                this.string_4 = new StackTrace().GetFrame(0).GetMethod().Name;
            }
            else
            {
                if (World.allConnectedChars.TryGetValue(int_0, out Players players))
                {
                    players.LearningSkillsTips();
                }
            }
        }
        public string string_5;
        public void ThietLapNhanVat_Cash(int int_0, int int_1, int int_2)
        {
            if (int_0 == 1)
            {
                this.string_5 = new StackTrace().GetFrame(0).GetMethod().Name;
            }
            else
            {
                if (World.allConnectedChars.TryGetValue(int_0, out Players players))
                {
                    players.KiemSoatCash_SoLuong(int_1, int_2);
                    players.Save_CashData();
                }
            }
        }
        public string string_6;
        public void ThietLapNhanVat_ThanhVien(int int_0, int int_1)
        {
            if (int_0 == 1)
            {
                this.string_6 = new StackTrace().GetFrame(0).GetMethod().Name;
            }
            else
            {
                if (World.allConnectedChars.TryGetValue(int_0, out Players players))
                {
                    DateTime fld_VIPTIM = players.FLD_VIPTIM;
                    DateTime dateTime = ((!(fld_VIPTIM < DateTime.Now)) ? fld_VIPTIM.AddMonths(int_1) : DateTime.Now.AddMonths(int_1));
                    players.FLD_VIP = 1;
                    players.FLD_VIPTIM = dateTime;
                    players.SaveMemberData();
                }
            }
        }
        public string string_7;
        public void ThietLapLevelOnlineLanDau(int int_0, int int_1)
        {
            if (int_0 == 1)
            {
                this.string_7 = new StackTrace().GetFrame(0).GetMethod().Name;
            }
            else
            {
                if (World.allConnectedChars.TryGetValue(int_0, out Players players))
                {
                    if (World.Server_TraiNghiem_QuaTang != "")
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
        public string string_8;
        public void ItemUse(int int_0, int int_1, int int_2)
        {
            if (int_0 == 1)
            {
                this.string_8 = new StackTrace().GetFrame(0).GetMethod().Name;
            }
            else
            {
                if (World.allConnectedChars.TryGetValue(int_0, out Players players))
                {
                    players.ItemUse(1, int_1, int_2);
                }
            }
        }
        public string string_9;
        public void XoaBo_VatPham(int int_0, int int_1, int int_2)
        {
            if (int_0 == 1)
            {
                this.string_9 = new StackTrace().GetFrame(0).GetMethod().Name;
            }
            else
            {
                if (World.allConnectedChars.TryGetValue(int_0, out Players players))
                {
                    players.SubtractItems(int_1, int_2);
                }
            }
        }
        public string string_10;
        public int GetPackagedItems(int int_0, int int_1)
        {
            if (int_0 == 1)
            {
                this.string_10 = new StackTrace().GetFrame(0).GetMethod().Name;
                return 0;
            }
            else
            {
                if (World.allConnectedChars.TryGetValue(int_0, out Players players))
                {
                    for (int i = 0; i < 36; i++)
                    {
                        if (Buffer.ToInt32(players.Item_In_Bag[i].VatPham_ID, 0) == int_1)
                        {
                            return i;
                        }
                    }
                }
                return -1;
            }
        }
        public string string_11;
        public void HocTapThangThien_MartialArtsBook(int int_0, int int_1, int int_2)
        {
            if (int_0 == 1)
            {
                this.string_11 = new StackTrace().GetFrame(0).GetMethod().Name;
            }
            else
            {
                if (World.allConnectedChars.TryGetValue(int_0, out Players players))
                {
                    X_Vo_Cong_Loai.LearnMartialArtsBook(players, int_1, int_2);
                }
            }
        }
        public string string_12;
        public void KhoiTaoBanDau_ChungToiDa_TrangBiVatPham(int int_0)
        {
            if (int_0 == 1)
            {
                this.string_12 = new StackTrace().GetFrame(0).GetMethod().Name;
            }
            else
            {
                if (World.allConnectedChars.TryGetValue(int_0, out Players players))
                {
                    players.KhoiTaoChungToiDa_TrangBiVatPham();
                }
            }
        }
        public string string_13;
        public void UpdateKinhNghiemVaTraiNghiem(int int_0)
        {
            if (int_0 == 1)
            {
                this.string_13 = new StackTrace().GetFrame(0).GetMethod().Name;
            }
            else
            {
                if (World.allConnectedChars.TryGetValue(int_0, out Players players))
                {
                    players.UpdateKinhNghiemVaTraiNghiem();
                }
            }
        }
        public string string_14;
        public void UpdateMoneyAndWeight(int int_0)
        {
            if (int_0 == 1)
            {
                this.string_14 = new StackTrace().GetFrame(0).GetMethod().Name;
            }
            else
            {
                if (World.allConnectedChars.TryGetValue(int_0, out Players players))
                {
                    players.UpdateMoneyAndWeight();
                }
            }
        }
        public void UpdateMartialArtsAndStatusWrapper(int param1, int param2)
        {
            this.UpdateMartialArtsAndStatus(param1); // Gọi phương thức gốc với tham số đầu tiên
        }

        public void UpdateMoneyAndWeightWrapper(int param1, int param2)
        {
            this.UpdateMoneyAndWeight(param1); // Gọi phương thức gốc với tham số đầu tiên
        }

        public string string_15;
        public void UpdateMartialArtsAndStatus(int int_0)
        {
            if (int_0 == 1)
            {
                this.string_15 = new StackTrace().GetFrame(0).GetMethod().Name;
            }
            else
            {
                if (World.allConnectedChars.TryGetValue(int_0, out Players players))
                {
                    players.UpdateMartialArtsAndStatus();
                }
            }
        }
        public string string_16;
        public void NewLearningQigong(int int_0, int int_1)
        {
            if (int_0 == 1)
            {
                this.string_16 = new StackTrace().GetFrame(0).GetMethod().Name;
            }
            else
            {
                if (World.allConnectedChars.TryGetValue(int_0, out Players players))
                {
                    players.NewLearningQigong(int_1, 0);
                }
            }
        }
        public string string_17;
        public void CharacterToProfession(int int_0, int int_1, int int_2)
        {
            if (int_0 == 1)
            {
                this.string_17 = new StackTrace().GetFrame(0).GetMethod().Name;
            }
            else
            {
                if (World.allConnectedChars.TryGetValue(int_0, out Players players))
                {
                    players.CharacterToProfession(int_1, int_2);
                }
            }
        }
        public string string_18;
        public int GetParcelVacancyPosition(int int_0)
        {
            if (int_0 == 1)
            {
                this.string_18 = new StackTrace().GetFrame(0).GetMethod().Name;
                return 0;
            }
            else
            {
                if (World.allConnectedChars.TryGetValue(int_0, out Players players))
                {
                    return players.GetParcelVacancyPosition();
                }
                else
                {
                    return -1;
                }
            }
        }
        public string string_37;
        public int Find_Package_Empty_Number(int int_0)
        {
            if (int_0 == 1)
            {
                this.string_37 = new StackTrace().GetFrame(0).GetMethod().Name;
                return -1;
            }
            else
            {
                if (World.allConnectedChars.TryGetValue(int_0, out Players players))
                {
                    return players.Find_Package_Empty_Number();
                }
                else
                {
                    return -1;
                }
            }
        }
        public string string_19;
        public List<int> GetParcelVacancyPositionGroup(int int_0, int int_1)
        {
            if (int_0 == 1)
            {
                this.string_19 = new StackTrace().GetFrame(0).GetMethod().Name;
                return null;
            }
            else
            {
                if (World.allConnectedChars.TryGetValue(int_0, out Players players))
                {
                    return players.GetParcelVacancyPositionGroup(int_1);
                }
                else
                {
                    return new List<int>();
                }
            }
        }
        public string string_20;
        public int GetTaskStage(int int_0, int int_1)
        {
            if (int_0 == 1)
            {
                this.string_20 = new StackTrace().GetFrame(0).GetMethod().Name;
                return 0;
            }
            else
            {
                if (World.allConnectedChars.TryGetValue(int_0, out Players players))
                {
                    return players.GetTaskStage(int_1);
                }
                else
                {
                    return 0;
                }
            }
        }
        public string string_21;
        public ItmeClass GetWorldItme(int int_0)
        {
            if (int_0 == 0)
            {
                this.string_21 = new StackTrace().GetFrame(0).GetMethod().Name;
                return null;
            }
            else
            {
                if (World.Itme.TryGetValue(int_0, out ItmeClass itmeClass))
                {
                    return itmeClass;
                }
                else
                {
                    return null;
                }
            }
        }
        public string string_22;
        public Players GetPlayerThis(int int_0)
        {
            if (int_0 == 1)
            {
                this.string_22 = new StackTrace().GetFrame(0).GetMethod().Name;
                return null;
            }
            else
            {
                if (World.allConnectedChars.TryGetValue(int_0, out Players players))
                {
                    return players;
                }
                else
                {
                    return null;
                }
            }
        }
        public string string_23;
        public void AddItemScript(int int_0, int int_1, int int_2, int int_3)
        {
            if (int_0 == 1)
            {
                this.string_23 = new StackTrace().GetFrame(0).GetMethod().Name;
            }
            else
            {
                if (World.allConnectedChars.TryGetValue(int_0, out Players players))
                {
                    players.AddItemScript(int_1, int_2, int_3);
                }
            }
        }
        public string string_24;
        public bool ObtainQuestItems(int int_0, int int_1, int int_2)
        {
            if (int_0 == 1)
            {
                this.string_24 = new StackTrace().GetFrame(0).GetMethod().Name;
                return false;
            }
            else
            {
                return World.allConnectedChars.TryGetValue(int_0, out Players players) && players.ObtainQuestItems(int_1, int_2);
            }
        }
        public string string_25;
        public void GiaTangNhiemVu_VatPham(int int_0, int int_1, int int_2)
        {
            if (int_0 == 1)
            {
                this.string_25 = new StackTrace().GetFrame(0).GetMethod().Name;
            }
            else
            {
                if (World.allConnectedChars.TryGetValue(int_0, out Players players))
                {
                    players.SetUpQuestItems(int_1, int_2);
                }
            }
        }
        public string string_26;
        public void IncreaseItemWithAttributes(int int_0, int int_1, int int_2, int int_3, int int_4, int int_5, int int_6, int int_7, int int_8, int int_9, int int_10, int int_11, int int_12, int int_13)
        {
            if (int_0 == 1)
            {
                this.string_26 = new StackTrace().GetFrame(0).GetMethod().Name;
            }
            else
            {
                if (World.allConnectedChars.TryGetValue(int_0, out Players players))
                {
                    players.AddItemOptions(int_1, int_2, int_3, int_4, int_5, int_6, int_7, int_8, int_9, int_10, int_11, int_12, int_13, 0);
                }
            }
        }
        public string string_27;
        public void TaskPromptDataSending(int int_0, int int_1, int int_2, int int_3)
        {
            if (int_0 == 1)
            {
                this.string_27 = new StackTrace().GetFrame(0).GetMethod().Name;
            }
            else
            {
                if (World.allConnectedChars.TryGetValue(int_0, out Players players))
                {
                    players.TaskPromptDataSending(int_1, int_2, int_3);
                }
            }
        }
        public string string_28;
        public void HeThongNhacNho(int int_0, string string_54, int int_1, string string_55)
        {
            if (int_0 == 1)
            {
                this.string_28 = new StackTrace().GetFrame(0).GetMethod().Name;
            }
            else
            {
                if (World.allConnectedChars.TryGetValue(int_0, out Players players))
                {
                    players.HeThongNhacNho(string_54, int_1, string_55);
                }
            }
        }

        public string string_35;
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
        public string string_29;
        public void SetTaskData(int int_0, int int_1, int int_2)
        {
            if (int_0 == 1)
            {
                this.string_29 = new StackTrace().GetFrame(0).GetMethod().Name;
            }
            else
            {
                if (World.allConnectedChars.TryGetValue(int_0, out Players players))
                {
                    players.SetTaskData(int_1, int_2);
                }
            }
        }

        //public void AddMission(int int_0, int int_1, int int_2)
        //{
        //    if (int_0 == 1)
        //    {
        //        this.string_30 = new StackTrace().GetFrame(0).GetMethod().Name;
        //    }
        //    else
        //    {
        //        if (World.allConnectedChars.TryGetValue(int_0, out Players players))
        //        {
        //            players.AddSkill(int_1, int_2);
        //        }
        //    }
        //}
        public string string_30;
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
        public string string_31;
        public void SendThe6TurnSkillBook(int int_0, int int_1)
        {
            if (int_0 == 1)
            {
                this.string_31 = new StackTrace().GetFrame(0).GetMethod().Name;
            }
            else
            {
                if (World.allConnectedChars.TryGetValue(int_0, out Players players))
                {
                    players.SendThe6TurnSkillBook(int_1);
                }
            }
        }
        public string string_32;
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
        public string string_33;
        public void SendThe8TurnSkillBook(int int_0, int int_1)
        {
            if (int_0 == 1)
            {
                this.string_33 = new StackTrace().GetFrame(0).GetMethod().Name;
            }
            else
            {
                if (World.allConnectedChars.TryGetValue(int_0, out Players players))
                {
                    players.SendThe8TurnSkillBook(int_1);
                }
            }
        }
        public string string_34;
        public void SendNineTurnSkillBook(int int_0, int int_1)
        {
            if (int_0 == 1)
            {
                this.string_34 = new StackTrace().GetFrame(0).GetMethod().Name;
            }
            else
            {
                if (World.allConnectedChars.TryGetValue(int_0, out Players players))
                {
                    players.SendNineTurnSkillBook(int_1);
                }
            }
        }

        // Thay vì:
        // public LuaFunction MoRaVatPhamEvent;
        // public LuaFunction QuaiVatTuVongEvent;

        // Bạn thay đổi thành:
        public Closure MoRaVatPhamEvent;
        public Closure QuaiVatTuVongEvent;
        public Dictionary<int, Closure> NhiemVuSuKien_DanhSach = new Dictionary<int, Closure>();

    }
}
