using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace RxjhServer
{
    public partial class UserIdList : Form
    {
        public int worldid
        {
            get
            {
                return this._worldid;
            }
            set
            {
                this._worldid = value;
            }
        }

        public UserIdList()
        {
            this.InitializeComponent();
        }

        private void UserIdList_Load(object sender, EventArgs e)
        {
            try
            {
                Players players;
                bool flag = World.allConnectedChars.TryGetValue(this.worldid, out players);
                if (flag)
                {
                    this.additmes("Tài khoản", players.Userid);
                    this.additmes("Tên nhân vật", players.UserName);
                    this.additmes("Cash", players.FLD_RXPIONT);
                    this.additmes("Điểm tích lũy/Quà tặng Cash", players.FLD_Coin);
                    this.additmes("Nghề nghiệp", players.Player_Job);
                    this.additmes("Cấp bậc nghề nghiệp", players.Player_Job_leve);
                    this.additmes("Chế độ PK", players.CharacterPKMode);
                    this.additmes("Võ huân", players.Player_WuXun);
                    this.additmes("Thiện ác", players.NhanVatThienVaAc);
                    this.additmes("Cấp bậc", players.Player_Level);
                    this.additmes("Kinh nghiệm", players.CharacterExperience);
                    this.additmes("Kinh nghiệm tối đa", players.CharacterGreatestExperience);
                    this.additmes("Tiền", players.Player_Money);
                    this.additmes("Lịch luyện", players.Player_ExpErience);
                    this.additmes("Kinh nghiệm thăng thiên", players.ThangThienLichLuyen_KinhNghiem);
                    this.additmes("Võ huân mỗi ngày", players.NhanVoHuan_MoiNgay);
                    this.additmes("Mất võ huân", players.MatDi_VoHuan);
                    this.additmes("Thời gian còn lại trên bản đồ luyện tập", players.RemainingTimeOfTrainingMap);
                    this.additmes("Thời gian còn lại trên bản đồ hoạt động", players.ActivityMapRemainingTime);
                    this.additmes("Điểm PVP", players.FLD_PVP_Piont);

                    // Phòng ngự
                    this.additmes("Phòng ngự--------------------------------", "-------------------");
                    this.additmes("Phòng ngự cơ bản", players.FLD_NhanVatCoBan_PhongNguNew);
                    this.additmes("Phòng ngự", players.FLD_PhongNgu);
                    this.additmes("Trang bị thêm vào phòng ngự", players.FLD_TrangBi_ThemVao_PhongNgu);
                    this.additmes("Trang bị mới thêm vào phòng ngự", players.FLD_TrangBi_ThemVao_PhongNguNew);
                    this.additmes("Nhân vật thêm vào phòng ngự", players.FLD_NhanVat_ThemVao_PhongNgu);
                    this.additmes("Khí công phòng ngự", players.FLD_NhanVat_KhiCong_PhongNgu);
                    this.additmes("Tỉ lệ phòng ngự", players.FLD_ThemVaoTiLePhanTram_PhongNgu);
                    this.additmes("Võ công phòng ngự gia tăng tỉ lệ", players.FLD_NhanVat_VoCong_LucPhongNgu_GiaTangTiLePhanTram);
                    this.additmes("Trang bị võ công phòng ngự gia tăng tỉ lệ", players.FLD_TrangBi_VoCong_LucPhongNgu_GiaTangTiLePhanTram);
                    this.additmes("Khí công võ công phòng ngự gia tăng tỉ lệ", players.FLD_NhanVat_KhiCong_VoCong_LucPhongNgu_GiaTangTiLePhanTram);
                    this.additmes("Trang bị giảm tỉ lệ phòng ngự", players.FLD_TrangBi_ThemVao_GiamXuongTiLePhanTramPhongNgu);

                    // Công kích
                    this.additmes("Công kích--------------------------------", "-------------------");
                    this.additmes("Công kích cơ bản", players.FLD_NhanVatCoBan_CongKich);
                    this.additmes("Công kích", players.FLD_CongKich);
                    this.additmes("Trang bị thêm vào công kích", players.FLD_TrangBi_ThemVao_CongKich);
                    this.additmes("Trang bị mới thêm vào công kích", players.FLD_TrangBi_ThemVao_CongKich);
                    this.additmes("Nhân vật thêm vào công kích", players.FLD_NhanVat_ThemVao_CongKich);
                    this.additmes("Khí công công kích", players.FLD_NhanVat_KhiCong_CongKich);
                    this.additmes("Tỉ lệ công kích", players.FLD_ThemVaoTiLePhanTram_CongKich);
                    this.additmes("Lực công kích võ công gia tăng tỉ lệ", players.FLD_NhanVat_LucCongKichVoCongGiaTang_TiLePhanTram);
                    this.additmes("Trang bị lực công kích võ công gia tăng tỉ lệ", players.FLD_TrangBi_LucCongKichVoCongGiaTang_TiLePhanTram);
                    this.additmes("Khí công lực công kích võ công gia tăng tỉ lệ", players.FLD_NhanVat_KhiCong_LucCongKichVoCongGiaTang_TiLePhanTram);
                    this.additmes("Trang bị giảm tỉ lệ công kích", players.FLD_TrangBi_ThemVao_GiamXuongTiLePhanTramCongKich);

                    // Khác
                    this.additmes("Khác--------------------------------", "-------------------");
                    this.additmes("Khí công trúng đích", players.FLD_NhanVat_KhiCong_TrungDich);
                    this.additmes("Khí công né tránh", players.FLD_NhanVat_KhiCong_NeTranh);
                    this.additmes("Nhân vật thêm vào trúng đích", players.FLD_NhanVat_ThemVao_TrungDich);
                    this.additmes("Nhân vật thêm vào né tránh", players.FLD_NhanVat_ThemVao_NeTranh);
                    this.additmes("Trúng đích cơ bản", players.FLD_NhanVatCoBan_TrungDich);
                    this.additmes("Né tránh cơ bản", players.FLD_NhanVatCoBan_NeTranh);
                    this.additmes("Thể lực", players.FLD_The);
                    this.additmes("Lực", players.FLD_Luc);
                    this.additmes("Trúng đích", players.FLD_TrungDich);
                    this.additmes("Né tránh", players.FLD_NeTranh);
                    this.additmes("Tâm", players.FLD_Tam);
                    this.additmes("Thần", players.FLD_Than);
                    this.additmes("Trang bị thêm vào HP", players.FLD_TrangBi_ThemVao_HP);
                    this.additmes("Trang bị thêm vào MP", players.FLD_TrangBi_ThemVao_MP);
                    this.additmes("Trang bị thêm vào trúng đích", players.FLD_TrangBi_ThemVao_TrungDich);
                    this.additmes("Trang bị thêm vào né tránh", players.FLD_TrangBi_ThemVao_NeTranh);
                    this.additmes("Trang bị vũ khí cường hóa", players.FLD_TrangBi_ThemVao_VuKhi_CuongHoa);
                    this.additmes("Trang bị khí công", players.FLD_TrangBi_ThemVao_KhiCong);
                    this.additmes("Trang bị cường hóa phòng ngự", players.FLD_TrangBi_ThemVao_DoPhongNgu_CuongHoa);
                    this.additmes("Trang bị thêm vào tỉ lệ trúng đích", players.FLD_TrangBi_ThemVao_TrungDichTiLePhanTram);
                    this.additmes("Trang bị thêm vào tỉ lệ né tránh", players.FLD_TrangBi_ThemVao_NeTranhTiLePhanTram);
                    this.additmes("Trang bị thêm vào phản nộ khí", players.FLD_TrangBi_ThemVao_Phan_NoKhi);
                    this.additmes("Trang bị thêm vào thực tính", players.FLD_TrangBi_ThemVao_ThucTinh);
                    this.additmes("Trang bị khởi tạo xác suất phản nộ ban đầu", players.FLD_TrangBi_ThemVao_KhoiTao_XacSuat_PhanNo_BanDauTiLePhanTram);
                    this.additmes("Trang bị thêm vào xác suất trúng độc", players.FLD_TrangBi_ThemVao_TrungDocXacSuatTiLePhanTram);
                    this.additmes("Trang bị giảm mức tổn thương", players.FLD_TrangBi_GiamXuong_MucThuongTon);
                    this.additmes("Trang bị thêm vào mức tổn thương", players.FLD_TrangBi_ThemVao_MucThuongTon);
                    this.additmes("Trang bị giảm tổn thất kinh nghiệm", players.FLD_TrangBi_ThemVao_TuVong_TonThat_KinhNghiem_GiamBot);
                    this.additmes("Thêm vào tỉ lệ HP cao nhất", players.FLD_ThemVaoTiLePhanTram_HPCaoNhat);
                    this.additmes("Thêm vào tỉ lệ MP cao nhất", players.FLD_ThemVaoTiLePhanTram_MPCaoNhat);
                    this.additmes("Thêm vào tỉ lệ trúng đích", players.FLD_ThemVaoTiLePhanTram_TrungDich);
                    this.additmes("Thêm vào tỉ lệ né tránh", players.FLD_NhanVat_ThemVaoTiLePhanTram_NeTranh);
                    this.additmes("HP nhân vật", players.NhanVat_HP);
                    this.additmes("MP nhân vật", players.NhanVat_MP);
                    this.additmes("SP nhân vật", players.NhanVat_SP);
                    this.additmes("Khí công thêm vào HP", players.NhanVat_KhiCong_ThemVao_HP);
                    this.additmes("Khí công thêm vào MP", players.NhanVat_KhiCong_ThemVao_MP);
                    this.additmes("Thêm vào giá bán tỉ lệ", players.FLD_NhanVat_ThemVao_GiaBanTiLePhanTram);
                    this.additmes("Thêm vào số lượng võ huân thu hoạch", players.FLD_NhanVat_ThemVao_VoHuanThuHoach_SoLuongTiLePhanTram);
                    this.additmes("Thêm vào hấp dẫn tỉ lệ phần trăm", players.FLD_NhanVat_ThemVao_HapHonTiLe_TiLePhanTram);
                    this.additmes("Thêm vào hợp thành xác suất thành công", players.FLD_NhanVat_ThemVao_HopThanh_XacXuatThanhCong_TiLePhanTram);
                    this.additmes("Thêm vào thu hoạch tiền trong game", players.FLD_NhanVat_ThemVao_ThuHoachDuocTienTrongGame_TiLePhanTram);
                    this.additmes("Thêm vào tỉ lệ kinh nghiệm", players.FLD_NhanVat_ThemVao_PhanTramKinhNghiem);
                    this.additmes("Thêm vào tỉ lệ kinh nghiệm thú cưng", players.FLD_Pet_ThemVao_PhanTramKinhNghiem);
                    this.additmes("Thêm vào tỉ lệ rớt vật phẩm", players.FLD_NhanVat_ThemVao_XacXuatRotVatPham_TiLePhanTram);
                    this.additmes("Thêm vào tỉ lệ trải nghiệm", players.FLD_NhanVat_ThemVao_PhanTramTraiNghiem);

                    // Vị trí
                    this.additmes("Vị trí hiện tại----------------------------", "-------------------");
                    this.additmes("ID bản đồ", players.NhanVatToaDo_BanDo);
                    this.additmes("Tọa độ X", players.NhanVatToaDo_X);
                    this.additmes("Tọa độ Y", players.NhanVatToaDo_Y);

                    // Thông tin bang phái
                    this.additmes("Thông tin bang phái----------------------------", "-------------------");
                    this.additmes("Tên bang", players.GangName);
                    this.additmes("ID bang", players.GangId);
                    this.additmes("Cấp bang", players.GangLevel);
                    this.additmes("Cấp nhân vật trong bang", players.GangCharacterLevel);

                    // Thông tin tình nhân
                    this.additmes("Thông tin tình nhân----------------------------", "-------------------");
                    this.additmes("Tên tình nhân", players.FLD_Couple);
                    this.additmes("Mức độ tình cảm", players.FLD_Couple_Love);
                    this.additmes("Cấp độ tình cảm", players.FLD_loveDegreeLevel);
                    this.additmes("Vợ chồng hỗ trợ phòng ngự", players.FLD_PhuThe_HoTro_ThemVao_DoPhongNguThuocTinh);
                    this.additmes("Vợ chồng hỗ trợ vũ khí", players.FLD_PhuThe_HoTro_ThemVao_VuKhiThuocTinh);
                    this.additmes("Công lực võ công của vợ chồng", players.MartialArtsAttackPowerOfHusbandAndWife);
                    this.additmes("Công lực MP của vợ chồng", players.MartialArtsAttackPowerOfHusbandAndWifeMP);

                    // Thêm trạng thái
                    this.additmes("Thêm trạng thái----------------------------", "-------------------");
                    foreach (X_Them_Vao_Trang_Thai_Loai x_Them_Vao_Trang_Thai_Loai in players.AppendStatusList.Values)
                    {
                        string text = string.Empty;
                        ItmeClass itmeClass;
                        bool flag3 = World.Itme.TryGetValue(x_Them_Vao_Trang_Thai_Loai.FLD_PID, out itmeClass);
                        if (flag3)
                        {
                            text = itmeClass.ItmeNAME;
                        }
                        X_Vo_Cong_Loai x_Vo_Cong_Loai = null;
                        if (text.Length == 0 && World.TBL_KONGFU.TryGetValue(x_Them_Vao_Trang_Thai_Loai.FLD_PID, out x_Vo_Cong_Loai))
                        {
                            text = x_Vo_Cong_Loai.FLD_NAME;
                        }
                        if (x_Them_Vao_Trang_Thai_Loai.FLD_PID == 700014)
                        {
                            text = "Cuồng Phong Vân Phá";
                        }
                        if (text.Length == 0)
                        {
                            int fld_PID = x_Them_Vao_Trang_Thai_Loai.FLD_PID;
                            if (fld_PID != 310)
                            {
                                if (fld_PID == 350)
                                {
                                    text = "Cuồng Y Hổ Thế";
                                }
                            }
                            else
                            {
                                text = "Đột Xuất Nghịch Cảnh";
                            }
                        }
                        this.additmes(string.Concat(new object[] { x_Them_Vao_Trang_Thai_Loai.FLD_PID, "[", text, "]" }), x_Them_Vao_Trang_Thai_Loai.npcyd.Interval / 1000.0);
                    }

                    // Thêm trạng thái mới
                    this.additmes("Thêm trạng thái mới-------------------------", "-------------------");
                    foreach (X_Them_Vao_Trang_Thai_New_Loai x_Them_Vao_Trang_Thai_New_Loai in players.AppendStatusNewList.Values)
                    {
                        string text2 = string.Empty;
                        string text3 = string.Empty;
                        switch (x_Them_Vao_Trang_Thai_New_Loai.FLD_PID)
                        {
                            case 1:
                                text2 = "Tăng lực công kích";
                                break;
                            case 2:
                                text2 = "Tăng lực phòng ngự";
                                break;
                            case 3:
                                text2 = "Giá trị HP cao nhất";
                                break;
                            case 4:
                                text2 = "Giá trị nội công cao nhất";
                                break;
                            case 5:
                                text2 = "Tăng tỉ lệ trúng đích";
                                break;
                            case 6:
                                text2 = "Tăng tỉ lệ né tránh";
                                break;
                            case 7:
                                text2 = "Tăng lực công kích võ công";
                                break;
                            case 8:
                                text2 = "Tăng võ công lực phòng ngự";
                                break;
                            case 9:
                                text2 = "Tăng kinh nghiệm thu được";
                                break;
                            case 10:
                                text2 = "Tăng tỉ lệ thành công cường hóa hợp thành";
                                break;
                            case 11:
                                text2 = "Tăng thuộc tính";
                                break;
                            case 12:
                                text2 = "Tăng tiền thu được trong game";
                                break;
                            case 13:
                                text2 = "Tăng tỉ lệ rớt vật phẩm";
                                break;
                            case 14:
                                text2 = "Tăng toàn bộ khí công";
                                break;
                            case 15:
                                text2 = "Tăng kinh nghiệm luyện tập";
                                break;
                        }
                        if (x_Them_Vao_Trang_Thai_New_Loai.SoLuongLoaiHinh == 2)
                        {
                            text3 = "%";
                        }
                        this.additmes(string.Concat(new object[] { x_Them_Vao_Trang_Thai_New_Loai.FLD_PID, "[", text2, "]" }), string.Concat(new object[]
                        {
                            x_Them_Vao_Trang_Thai_New_Loai.SoLuong,
                            text3,
                            "|",
                            x_Them_Vao_Trang_Thai_New_Loai.npcyd.Interval / 1000.0
                        }));
                    }
                }
            }
            catch (Exception ex)
            {
                Form1.WriteLine(1, "Lỗi danh sách nhân vật " + ((ex != null) ? ex.ToString() : null));
            }
        }

        public void additmes(string a, object b)
        {
            string[] array = new string[2];
            try
            {
                array[0] = a;
                array[1] = b.ToString();
                this.listView1.Items.Insert(this.listView1.Items.Count, new ListViewItem(array));
            }
            catch
            {
            }
        }

        private int _worldid;
    }
}
