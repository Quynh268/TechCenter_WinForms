using BLL;
using DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TechCenter_main.UserControls.DangKy_ThanhToanUC
{
    public partial class UC_DangKyMoi : UserControl
    {
        BLL_DangKyLop bllDKL = new BLL_DangKyLop();
        BLL_KhoaHoc bllKH = new BLL_KhoaHoc();
        BLL_LopHoc bllLH = new BLL_LopHoc();
        BLL_LichHoc bllLich = new BLL_LichHoc();
        BLL_HocVien bllHV = new BLL_HocVien();

        public UC_DangKyMoi()
        {
            InitializeComponent();

            TrangThaiLoadForm();

            ValidateSaveButton();

            SetupDataGridView();
        }

        private void UC_DangKyMoi_Load(object sender, EventArgs e)
        {
            cboChonLopHoc.Enabled = false;
            lblNgayKhaiGiang.Text = "";
            lblHocPhi.Text = "";
            lblHoTenGV.Text = "";
            lblEmailGV.Text = "";

            dgvLichHocChiTiet.DataSource = null;

            LoadComboboxKhoaHoc();
        }

        private void TrangThaiLoadForm()
        {

        }

        private void ValidateSaveButton()
        {
            bool coLichHoc = dgvLichHocChiTiet.Rows.Count > 0;
            bool emailDung = !string.IsNullOrEmpty(txtEmailDangKy.Text)
                             && txtEmailDangKy.Text.Contains("@")
                             && txtEmailDangKy.Text.Contains(".");

            btnDangKy.Enabled = coLichHoc && emailDung;
        }

        private void LoadComboboxKhoaHoc()
        {
            var list = bllKH.GetAllKhoaHoc();

            cboChonKhoaHoc.DisplayMember = "TenKhoaHoc";
            cboChonKhoaHoc.ValueMember = "Id_KhoaHoc";
            cboChonKhoaHoc.DataSource = list;

            cboChonKhoaHoc.SelectedIndex = -1;
        }

        private void cboChonKhoaHoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboChonKhoaHoc.SelectedIndex == -1)
            {
                cboChonLopHoc.DataSource = null;
                cboChonLopHoc.Enabled = false;
                lblNgayKhaiGiang.Text = "";
                lblHocPhi.Text = "";
                lblHoTenGV.Text = "";
                lblEmailGV.Text = "";
                dgvLichHocChiTiet.DataSource = null;
                return;
            }

            // Lấy ID
            int idKH = (int)cboChonKhoaHoc.SelectedValue;

            // Load lớp học
            var listLH = bllLH.GetLopHocTheoKhoaHoc(idKH);
            cboChonLopHoc.Enabled = true;

            cboChonLopHoc.DisplayMember = "TenHienThi";
            cboChonLopHoc.ValueMember = "Id_LopHoc";
            cboChonLopHoc.DataSource = listLH;
            cboChonLopHoc.SelectedIndex = -1;

            // Hiển thị học phí khóa học
            var kh = (DTO_KhoaHoc)cboChonKhoaHoc.SelectedItem;
            lblHocPhi.Text = $"Học phí: {kh.HocPhi:N0} VND";

            lblNgayKhaiGiang.Text = ""; // Chưa chọn lớp -> không hiển thị ngày khai giảng
        }

        private void LoadLopHocTheoKhoaHoc(int idKH)
        {
            var listLH = bllLH.GetLopHocTheoKhoaHoc(idKH);
            cboChonLopHoc.DataSource = listLH;
            cboChonLopHoc.DisplayMember = "TenHienThi";   // VD: 01/10/2025 - 30/11/2025
            cboChonLopHoc.ValueMember = "Id_LopHoc";

            cboChonLopHoc.SelectedIndex = -1;
            dgvLichHocChiTiet.DataSource = null;
            tblLichHocChiTiet.Visible = false;
        }

        private void cboChonLopHoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboChonLopHoc.SelectedIndex == -1)
            {
                lblNgayKhaiGiang.Text = "";
                lblHoTenGV.Text = "";
                lblEmailGV.Text = "";
                dgvLichHocChiTiet.DataSource = null;
                return;
            }

            DTO_LopHoc lh = (DTO_LopHoc)cboChonLopHoc.SelectedItem;

            lblNgayKhaiGiang.Text = $"Ngày khai giảng: {lh.NgayKhaiGiang: dd/MM/yyyy}";

            // Lấy lịch học
            var listLHCT = bllLich.GetLichHocTheoLop(lh.Id_LopHoc);

            var gv = listLHCT.FirstOrDefault(x => !string.IsNullOrEmpty(x.HoTenGV));

            if (gv != null)
            {
                lblHoTenGV.Text = $"Giáo viên: {gv.HoTenGV}";
                lblEmailGV.Text = $"({gv.Email})";
            }
            else
            {
                lblHoTenGV.Text = "Giáo viên: Chưa phân công";
                lblEmailGV.Text = "";
            }

            // Add cột giờ học động
            var data = listLHCT.Select((x, index) => new
            {
                STT = index + 1,
                x.NgayHoc,
                x.Thu,
                GioHoc = $"{x.GioBatDau:HH:mm} - {x.GioKetThuc:HH:mm}",
                x.TieuDeBuoiHoc
            }).ToList();

            dgvLichHocChiTiet.DataSource = data;

            ValidateSaveButton();
        }

        private void dgvLichHocChiTiet_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        public event EventHandler OnBackClicked;
        private void btnBack_Click(object sender, EventArgs e)
        {
            OnBackClicked?.Invoke(this, EventArgs.Empty);
        }

        public event Action<DTO_DangKy>? OnThanhToanClicked;
        private void btnDangKy_Click(object sender, EventArgs e)
        {
            string email = txtEmailDangKy.Text.Trim();
            var hv = bllHV.GetHocVienByEmail(email);

            if (hv == null)
            {
                MessageBox.Show("Không tìm thấy học viên với email này!",
                                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var selectedKhoaHoc = cboChonKhoaHoc.SelectedItem as DTO.DTO_KhoaHoc;
            var selectedLopHoc = cboChonLopHoc.SelectedItem as DTO.DTO_LopHoc;

            string msg = $@"Xin chào {hv.HoTenHV}
Ngày sinh: {hv.NgaySinhHV:dd/MM/yyyy}
Email: {hv.TaiKhoan.Email}

Xác nhận thông tin đăng ký là chính xác trước khi chuyển qua bước thanh toán.";
            var r = MessageBox.Show(msg, "Xác nhận thông tin", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
            if (r != DialogResult.OK) return;

            decimal hocPhi = (cboChonKhoaHoc.SelectedItem as DTO_KhoaHoc)?.HocPhi ?? 0;

            var uuDai = bllDKL.TinhUuDai(hocPhi);

            var dto = new DTO_DangKy
            {
                Id_LopHoc = selectedLopHoc.Id_LopHoc,
                Id_HocVien = hv.ID_HocVien,

                TenKhoaHoc = selectedKhoaHoc.TenKhoaHoc,
                TenLopHocHienThi = selectedLopHoc.TenHienThi,

                HoTenHV = hv.HoTenHV,
                Email = hv.TaiKhoan?.Email ?? "",
                NgaySinhHV = hv.NgaySinhHV,

                Id_UuDai = uuDai.idUuDai,
                SoTienGiam = uuDai.soTienGiam,
                TongTien = hocPhi,

                NgayDangKy = DateTime.Now
            };

            // Raise event cho FrmMain / caller
            OnThanhToanClicked?.Invoke(dto);
        }

        private void SetupDataGridView()
        {
            if (dgvLichHocChiTiet.Columns.Count > 0)
            {
                dgvLichHocChiTiet.Columns.Clear();
            }

            dgvLichHocChiTiet.ReadOnly = true;
            dgvLichHocChiTiet.ClipboardCopyMode = DataGridViewClipboardCopyMode.EnableWithoutHeaderText;

            dgvLichHocChiTiet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLichHocChiTiet.RowHeadersVisible = false;
            dgvLichHocChiTiet.BackgroundColor = Color.White;
            dgvLichHocChiTiet.GridColor = Color.FromArgb(240, 242, 245);
            dgvLichHocChiTiet.AdvancedCellBorderStyle.All = DataGridViewAdvancedCellBorderStyle.None;
            dgvLichHocChiTiet.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            dgvLichHocChiTiet.AdvancedCellBorderStyle.Left = DataGridViewAdvancedCellBorderStyle.None;
            dgvLichHocChiTiet.AdvancedCellBorderStyle.Right = DataGridViewAdvancedCellBorderStyle.None;
            dgvLichHocChiTiet.AdvancedCellBorderStyle.Top = DataGridViewAdvancedCellBorderStyle.None;
            dgvLichHocChiTiet.AdvancedCellBorderStyle.Bottom = DataGridViewAdvancedCellBorderStyle.Single;

            dgvLichHocChiTiet.AutoGenerateColumns = false;
            dgvLichHocChiTiet.EnableHeadersVisualStyles = false;
            dgvLichHocChiTiet.BorderStyle = BorderStyle.None;
            dgvLichHocChiTiet.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLichHocChiTiet.MultiSelect = false;

            // Header style
            dgvLichHocChiTiet.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(245, 247, 250);
            dgvLichHocChiTiet.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(60, 60, 60);
            dgvLichHocChiTiet.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(245, 247, 250);
            dgvLichHocChiTiet.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 10, FontStyle.Bold);
            dgvLichHocChiTiet.ColumnHeadersHeight = 45;
            dgvLichHocChiTiet.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvLichHocChiTiet.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            // Row style
            dgvLichHocChiTiet.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dgvLichHocChiTiet.DefaultCellStyle.ForeColor = Color.FromArgb(40, 40, 40);
            dgvLichHocChiTiet.DefaultCellStyle.SelectionBackColor = Color.FromArgb(210, 230, 255);
            dgvLichHocChiTiet.DefaultCellStyle.SelectionForeColor = Color.FromArgb(40, 40, 40); // Để trùng màu nền Row để tô lại chữ các Col
            dgvLichHocChiTiet.RowTemplate.Height = 100;
            dgvLichHocChiTiet.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 250, 250);

            dgvLichHocChiTiet.CellMouseEnter += (s, e) =>
            {
                if (e.RowIndex >= 0)
                    dgvLichHocChiTiet.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(235, 245, 255);
            };

            dgvLichHocChiTiet.CellMouseLeave += (s, e) =>
            {
                if (e.RowIndex >= 0)
                    dgvLichHocChiTiet.Rows[e.RowIndex].DefaultCellStyle.BackColor =
                        e.RowIndex % 2 == 0 ? Color.White : Color.FromArgb(250, 250, 250);
            };

            // ==== STT ====
            dgvLichHocChiTiet.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "STT",
                HeaderText = "#",
                Width = 50,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                ReadOnly = true,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });

            //// ==== Họ tên giáo viên ====
            //dgvLichHocChiTiet.Columns.Add(new DataGridViewTextBoxColumn
            //{
            //    Name = "HoTenGV",
            //    HeaderText = "Tên giáo viên",
            //    Width = 200,
            //    AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
            //    ReadOnly = true,
            //    DefaultCellStyle = new DataGridViewCellStyle
            //    {
            //        Alignment = DataGridViewContentAlignment.MiddleCenter
            //    }
            //});


            //// ==== Email giáo viên ====
            //dgvLichHocChiTiet.Columns.Add(new DataGridViewTextBoxColumn
            //{
            //    Name = "Email",
            //    HeaderText = "Email giáo viên",
            //    Width = 200,
            //    AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
            //    ReadOnly = true,
            //    DefaultCellStyle = new DataGridViewCellStyle
            //    {
            //        Alignment = DataGridViewContentAlignment.MiddleCenter
            //    }
            //});

            // ==== Ngày học ====
            dgvLichHocChiTiet.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "NgayHoc",
                HeaderText = "Ngày học",
                Width = 170,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "dd/MM/yyyy",
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });

            // ==== Thứ học ====
            dgvLichHocChiTiet.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Thu",
                HeaderText = "Thứ",
                Width = 100,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });

            // ==== Giờ học ====
            dgvLichHocChiTiet.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "GioHoc",
                HeaderText = "Giờ học",
                Width = 200,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });

            // ==== Tiêu đề buổi học ====
            dgvLichHocChiTiet.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TieuDeBuoiHoc",
                HeaderText = "Tiêu đề buổi học",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });

            // ===== Căn giữa header sau khi add đủ cột =====
            foreach (DataGridViewColumn col in dgvLichHocChiTiet.Columns)
            {
                //col.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            dgvLichHocChiTiet.DataBindingComplete += dgvLichHocChiTiet_DataBindingComplete;
        }

        private void dgvLichHocChiTiet_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            for (int i = 0; i < dgvLichHocChiTiet.Rows.Count; i++)
            {
                dgvLichHocChiTiet.Rows[i].Cells["STT"].Value = i + 1;
            }
        }

        private void txtEmailDangKy_TextChanged(object sender, EventArgs e)
        {
            string email = txtEmailDangKy.Text.Trim();
            btnDangKy.Enabled = IsValidEmail(email);

            ValidateSaveButton();
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var mail = new System.Net.Mail.MailAddress(email);
                return mail.Address == email;
            }
            catch
            {
                return false;
            }
        }
    }
}