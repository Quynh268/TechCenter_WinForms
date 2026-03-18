using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DTO;
using TechCenter_main.UserControls;
using TechCenter_main.UserControls.GiaoVienUC;
using TechCenter_main.UserControls.HocVienUC;
using TechCenter_main.UserControls.KhoaHocUC;
using TechCenter_main.UserControls.LopHocUC;
using TechCenter_main.UserControls.DangKy_ThanhToanUC;
using TechCenter_main.UserControls.UuDaiUC;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace TechCenter_main
{
    public partial class frmMain : Form
    {

        // Quản lý các UC đang được tạo
        private Dictionary<string, UserControl> _ucCache = new Dictionary<string, UserControl>();

        public void ShowUC<T>() where T : UserControl, new()
        {
            string key = typeof(T).Name;

            // Ẩn toàn bộ UC đang hiển thị
            foreach (var uc in _ucCache.Values)
                uc.Visible = false;

            // Nếu chưa có UC, tạo mới + lưu
            if (!_ucCache.ContainsKey(key))
            {
                var uc = new T();
                uc.Dock = DockStyle.Fill;
                panelContent.Controls.Add(uc);
                _ucCache[key] = uc;
            }

            // Hiển thị lại UC
            _ucCache[key].Visible = true;
            _ucCache[key].BringToFront();
        }

        // Lấy UC đang có trong cache
        public T GetUC<T>() where T : UserControl
        {
            string key = typeof(T).Name;
            if (_ucCache.ContainsKey(key))
                return _ucCache[key] as T;
            return null;
        }

        private Button currentButton = null;
        private Color defaultColor = Color.FromArgb(44, 62, 80);  // Màu nền mặc định sidebar
        private Color hoverColor = Color.FromArgb(60, 74, 90);    // Hover
        private Color pressedColor = Color.FromArgb(90, 110, 135); // Khi nhấn giữ
        private Color activeColor = Color.FromArgb(90, 110, 135);   // Đã được chọn

        public frmMain(long id_role, string username)
        {
            InitializeComponent();

            if (id_role == 1)
            {
                UC_TrangChu uc = new UC_TrangChu();
                addUC(uc);
            }
            else
            {
                MessageBox.Show("Bạn không có quyền truy cập nội bộ.");
            }

            bool sidebarCollapsed = false;
        }

        public void addUC(UserControl uc)
        {
            uc.Dock = DockStyle.Fill;
            panelContent.Controls.Clear();
            panelContent.Controls.Add(uc);
            uc.BringToFront();
        }

        bool isLogout = false;

        private void frmMain_Load(object sender, EventArgs e)
        {
            frmMain_Resize(sender, e);
            timer1.Start();
            AdjustSidebarButtonWidth();

            // Gắn event cho tất cả btn sidebar
            foreach (Button btn in flowSidebarButtons.Controls.OfType<Button>())
            {
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.FlatAppearance.MouseDownBackColor = pressedColor;
                btn.BackColor = defaultColor;
                btn.ForeColor = Color.White;
                btn.MouseEnter += SidebarButton_MouseEnter;
                btn.MouseLeave += SidebarButton_MouseLeave;
                btn.Click += (s, e) => ActivateButton((Button)s);
            }

            // Gắn event cho các btn footer
            foreach (Button btn in flowLayoutPanelFooter.Controls.OfType<Button>())
            {
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.FlatAppearance.MouseDownBackColor = pressedColor;
                btn.BackColor = defaultColor;
                btn.ForeColor = Color.White;
                btn.MouseEnter += SidebarButton_MouseEnter;
                btn.MouseLeave += SidebarButton_MouseLeave;
                btn.Click += (s, e) => ActivateButton((Button)s);
            }
        }

        private void frmMain_Resize(object sender, EventArgs e)
        {
            panelSidebar.Width = this.Width / 6; // 1/6 màn hình
            AdjustSidebarButtonWidth();
        }

        private void AdjustSidebarButtonWidth()
        {
            foreach (Button btn in flowSidebarButtons.Controls.OfType<Button>())
            {
                btn.AutoSize = false;
                btn.Width = flowSidebarButtons.ClientSize.Width - 10;
                btn.Height = 55;
                btn.Left = 5;
                btn.TextAlign = ContentAlignment.MiddleLeft;
                btn.ImageAlign = ContentAlignment.MiddleLeft;
                btn.TextImageRelation = TextImageRelation.ImageBeforeText;
                btn.Padding = new Padding(15, 0, 0, 0);
            }

            foreach (Button btn in flowLayoutPanelFooter.Controls.OfType<Button>())
            {
                btn.AutoSize = false;
                btn.Width = flowLayoutPanelFooter.ClientSize.Width - 10;
                btn.Height = 55;
                btn.Left = 5;
                btn.TextAlign = ContentAlignment.MiddleLeft;
                btn.ImageAlign = ContentAlignment.MiddleLeft;
                btn.TextImageRelation = TextImageRelation.ImageBeforeText;
                btn.Padding = new Padding(15, 0, 0, 0);
            }
        }

        private void panelHeaderSidebar_Resize(object sender, EventArgs e)
        {
            lblLogo.Left = (panelHeaderSidebar.Width - lblLogo.Width) / 2;
            lblTime.Left = (panelHeaderSidebar.Width - lblTime.Width) / 2;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lblTime.Text = DateTime.Now.ToString("HH:mm:ss dd/MM/yyyy");
        }

        private void frmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult r = MessageBox.Show("Bạn có chắc chắn muốn thoát?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r == DialogResult.No)
                e.Cancel = true;
            else
                Application.ExitThread();
        }

        public void ShowUC(UserControl uc)
        {
            uc.Dock = DockStyle.Fill;
            panelContent.Controls.Clear();
            panelContent.Controls.Add(uc);
            uc.BringToFront();
        }

        private void lblLogo_Click(object sender, EventArgs e)
        {
            btnTrangChu.PerformClick();
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            this.Hide();

            using (frmLogin frmdn = new frmLogin())
            {
                frmdn.ShowDialog();
            }

            this.Close();
        }

        private void btnTrangChu_Click(object sender, EventArgs e)
        {
            ActivateButton((Button)sender);
            addUC(new UC_TrangChu());
        }

        private void UcKhoaHoc_OnSuaKhoaHocClicked(object sender, DTO_KhoaHoc kh)
        {
            UC_ThemKhoaHoc ucSua = new UC_ThemKhoaHoc(kh); // Constructor nhận DTO
            addUC(ucSua);
        }

        private void btnKhoaHoc_Click(object sender, EventArgs e)
        {
            ActivateButton((Button)sender);
            ShowKhoaHoc();
        }

        private void ShowKhoaHoc()
        {
            var ucKhoaHoc = new UC_KhoaHoc();

            ucKhoaHoc.OnThemKhoaHocClicked += (s, e) =>
            {
                ShowThemKhoaHoc();
            };

            ucKhoaHoc.OnSuaKhoaHocClicked += (s, kh) =>
            {
                ShowSuaKhoaHoc(kh);
            };

            addUC(ucKhoaHoc);
        }

        private void ShowThemKhoaHoc()
        {
            var ucThem = new UC_ThemKhoaHoc();

            ucThem.OnBackClicked += (s, e) =>
            {
                ShowKhoaHoc();
            };

            addUC(ucThem);
        }

        private void ShowSuaKhoaHoc(DTO_KhoaHoc kh)
        {
            var ucSua = new UC_ThemKhoaHoc(kh);

            ucSua.OnBackClicked += (s, e) => ShowKhoaHoc();

            addUC(ucSua);
        }

        // ===== Giáo Viên =====
        private void btnGiaoVien_Click(object sender, EventArgs e)
        {
            ActivateButton((Button)sender);
            ShowGiaoVien();
        }

        private void UcGiaoVien_OnSuaGiaoVienClicked(object sender, DTO_GiaoVien gv)
        {
            UC_ThemGiaoVien ucSua = new UC_ThemGiaoVien(gv); // Constructor nhận DTO
            addUC(ucSua);
        }

        private void ShowGiaoVien()
        {
            var ucGV = new UC_GiaoVien();

            ucGV.OnThemGiaoVienClicked += (s, e) =>
            {
                ShowThemGiaoVien();
            };

            ucGV.OnSuaGiaoVienClicked += (s, gv) =>
            {
                ShowSuaGiaoVien(gv);
            };

            addUC(ucGV);
        }

        private void ShowThemGiaoVien()
        {
            var ucThem = new UC_ThemGiaoVien();

            ucThem.OnBackClicked += (s, e) =>
            {
                ShowGiaoVien();
            };

            addUC(ucThem);
        }

        private void ShowSuaGiaoVien(DTO_GiaoVien gv)
        {
            var ucSua = new UC_ThemGiaoVien(gv);

            ucSua.OnBackClicked += (s, e) => ShowGiaoVien();

            addUC(ucSua);
        }

        // ===== HỌC VIÊN =====
        private void btnHocVien_Click(object sender, EventArgs e)
        {
            ActivateButton((Button)sender);
            ShowHocVien();
        }

        private void ShowHocVien()
        {
            var ucHV = new UC_HocVien();

            ucHV.OnThemHocVienClicked += (s, e) =>
            {
                ShowThemHocVien();
            };

            ucHV.OnSuaHocVienClicked += (s, hv) =>
            {
                ShowSuaHocVien(hv);
            };

            addUC(ucHV);
        }

        private void ShowThemHocVien()
        {
            var ucThem = new UC_ThemHocVien();

            ucThem.OnBackClicked += (s, e) =>
            {
                ShowHocVien();
            };

            addUC(ucThem);
        }

        private void ShowSuaHocVien(DTO_HocVien hv)
        {
            var ucSua = new UC_ThemHocVien(hv);

            ucSua.OnBackClicked += (s, e) => ShowHocVien();

            addUC(ucSua);
        }

        // ===== LỚP HỌC =====
        private void btnLopHoc_Click(object sender, EventArgs e)
        {
            ActivateButton((Button)sender);
            ShowLopHoc();
        }

        private void ShowLopHoc()
        {
            var ucLH = new UC_LopHoc();

            ucLH.OnThemLopHocClicked += (s, e) =>
            {
                ShowThemLopHoc();
            };

            ucLH.OnSuaLopHocClicked += (s, lh) =>
            {
                ShowSuaLopHoc(lh);
            };

            addUC(ucLH);
        }

        private void ShowThemLopHoc()
        {
            var ucThem = new UC_ThemLopHoc();

            ucThem.OnBackClicked += (s, e) =>
            {
                ShowLopHoc();
            };

            addUC(ucThem);
        }

        private void ShowSuaLopHoc(DTO_LopHoc lh)
        {
            var ucSua = new UC_ThemLopHoc(lh);

            ucSua.OnBackClicked += (s, lh) => ShowLopHoc();

            addUC(ucSua);
        }

        // ===== ĐĂNG KÝ KHÓA HỌC =====
        private void btnDangKyKhoaHoc_Click(object sender, EventArgs e)
        {
            ActivateButton((Button)sender);
            ShowDangKyKhoaHoc();
        }

        private void ShowDangKyKhoaHoc()
        {
            var ucDKH = new UC_DanhSachDangKy();

            ucDKH.OnDangKyMoiClicked += (s, e) =>
            {
                ShowDangKyMoi();
            };

            addUC(ucDKH);
        }

        private void ShowDangKyMoi()
        {
            var uc = new UC_DangKyMoi();

            uc.OnBackClicked += (s, e) =>
            {
                ShowDangKyKhoaHoc();
            };

            // Khi UC_DangKyMoi trigger OnThanhToanClicked (gửi DTO_DangKy)
            uc.OnThanhToanClicked += (dto) =>
            {
                ShowThanhToan(dto);
            };

            addUC(uc);
        }

        // ===== THANH TOÁN VÀ BIÊN LAI =====
        private void ShowThanhToan(DTO_DangKy dto)
        {
            var uc = new UC_ThanhToan();

            uc.OnBackClicked += (s, e) => ShowDangKyMoi();

            uc.OnXuatBienLaiXong += (s, e) => ShowDanhSachBienLai();

            uc.LoadData(dto);

            addUC(uc);
        }

        private void btnBienLai_Click(object sender, EventArgs e)
        {
            ActivateButton((Button)sender);
            ShowDanhSachBienLai();
        }

        private void ShowDanhSachBienLai()
        {
            var uc = new UC_BienLai();
            //uc.OnBackClicked += (s, e) => ShowThanhToan(null);
            addUC(uc);
        }

        // ===== KHUYẾN MÃI =====
        private void btnKhuyenMai_Click(object sender, EventArgs e)
        {
            ActivateButton((Button)sender);
            ShowKhuyenMai();
        }

        private void ShowKhuyenMai()
        {
            var ucUD = new UC_UuDai();

            ucUD.OnThemUuDaiClicked += (s, e) =>
            {
                ShowThemKhuyenMai();
            };

            ucUD.OnSuaUuDaiClicked += (s, ud) =>
            {
                ShowSuaKhuyenMai(ud);
            };

            addUC(ucUD);
        }

        private void ShowThemKhuyenMai()
        {
            var ucThem = new UC_ThemUuDai();

            ucThem.OnBackClicked += (s, e) =>
            {
                ShowKhuyenMai();
            };

            addUC(ucThem);
        }

        private void ShowSuaKhuyenMai(DTO_UuDai ud)
        {
            var ucSua = new UC_ThemUuDai(ud);

            ucSua.OnBackClicked += (s, lh) => ShowKhuyenMai();

            addUC(ucSua);
        }

        // ===== KẾT QUẢ HỌC TẬP =====
        private void btnKetQuaHocTap_Click(object sender, EventArgs e)
        {

        }

        // ===== TÀI KHOẢN =====
        private void btnTaiKhoan_Click(object sender, EventArgs e)
        {
            ActivateButton((Button)sender);
            addUC(new UC_Taikhoan());
        }

        // ===== Nút điều hướng =====
        private void lblClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void lblMinimize_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void lblClose_MouseEnter(object sender, EventArgs e)
        {
            lblClose.BackColor = Color.Red;
            lblClose.ForeColor = Color.White;
        }

        private void lblClose_MouseLeave(object sender, EventArgs e)
        {
            lblClose.BackColor = Color.Transparent;
            lblClose.ForeColor = Color.Black;
        }

        private void lblMinimize_MouseEnter(object sender, EventArgs e)
        {
            lblMinimize.BackColor = Color.LightGray;
            lblMinimize.ForeColor = Color.WhiteSmoke;
        }

        private void lblMinimize_MouseLeave(object sender, EventArgs e)
        {
            lblMinimize.BackColor = Color.Transparent;
            lblMinimize.ForeColor = Color.Black;
        }

        private void lblClose_MouseDown(object sender, MouseEventArgs e)
        {
            lblClose.BackColor = Color.FromArgb(120, 0, 0);
        }

        private void lblMinimize_MouseDown(object sender, MouseEventArgs e)
        {
            lblMinimize.BackColor = Color.DimGray;
        }

        // ===================== SIDEBAR BUTTON CÓ MÀU =====================
        private void ActivateButton(Button btn)
        {
            // Trả về màu mặc định
            if (currentButton != null)
                currentButton.BackColor = defaultColor;

            // Btn hiện tại
            currentButton = btn;
            currentButton.BackColor = activeColor;
        }

        private void SidebarButton_MouseEnter(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            if (btn != currentButton)
                btn.BackColor = hoverColor;
        }

        private void SidebarButton_MouseLeave(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            if (btn != currentButton)
                btn.BackColor = defaultColor;
        }

        private void btnToggleSidebar_Click(object sender, EventArgs e)
        {
            //if (sidebarCollapsed)
            //{
            //    // MỞ RỘNG
            //    panelSidebar.Width = 220;

            //    foreach (Control c in panelSidebar.Controls)
            //    {
            //        if (c is Button btn)
            //        {
            //            btn.Text = btn.Tag?.ToString();  // Lấy lại text lưu trong Tag
            //            btn.ImageAlign = ContentAlignment.MiddleLeft;
            //        }
            //    }

            //    panelSidebar = false;
            //}
            //else
            //{
            //    // THU NHỎ
            //    panelSidebar.Width = 60;

            //    foreach (Control c in panelSidebar.Controls)
            //    {
            //        if (c is Button btn)
            //        {
            //            if (string.IsNullOrEmpty(btn.Tag?.ToString()))
            //                btn.Tag = btn.Text;    // Lưu text vào Tag

            //            btn.Text = "";             // Xóa text
            //            btn.ImageAlign = ContentAlignment.MiddleCenter;
            //        }
            //    }

            //    sidebarCollapsed = true;
            //}
        }
    }
}
