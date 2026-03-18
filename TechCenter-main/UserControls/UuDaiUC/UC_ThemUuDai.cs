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
using BLL;
using TechCenter_main.Utils;

namespace TechCenter_main.UserControls.UuDaiUC
{
    public partial class UC_ThemUuDai : UserControl
    {
        BLL_UuDai bllUD = new BLL_UuDai();

        private DTO_UuDai _editingUD;
        private bool isEditMode = false;

        public UC_ThemUuDai()
        {
            InitializeComponent();

            isEditMode = false;

            dtpNgayBatDau.MinDate = DateTime.Today;
            dtpNgayKetThuc.MinDate = dtpNgayBatDau.Value;

            dtpNgayBatDau.MouseDown += Dtp_MouseDown;
            dtpNgayKetThuc.MouseDown += Dtp_MouseDown;

            TrangThaiLoadForm();

            ValidateSaveButton();
            ValidateResetButton();
        }

        // Constructor thứ hai (cho Sửa)
        public UC_ThemUuDai(DTO_UuDai ud)
        {
            InitializeComponent();

            isEditMode = true;

            _editingUD = ud;

            ValidateSaveButton();
            ValidateResetButton();
        }

        private async void UC_ThemUuDai_Load(object sender, EventArgs e)
        {
            lblTitle.Text = _editingUD == null ? "THÊM ƯU ĐÃI" : $"SỬA THÔNG TIN ƯU ĐÃI  -  {_editingUD.Id_UuDai}";

            if (isEditMode) await LoadUuDaiData();

            AttachValidationEvents();

            ValidateSaveButton();

            ValidateResetButton();
        }

        private void AttachValidationEvents()
        {
            txtTenCTUD.TextChanged += (s, e) => { ValidateResetButton(); ValidateSaveButton(); };
            txtPhanTram.TextChanged += (s, e) => { ValidateResetButton(); ValidateSaveButton(); };
            txtSoLuotToiDa.TextChanged += (s, e) => { ValidateResetButton(); ValidateSaveButton(); };

            dtpNgayBatDau.ValueChanged += (s, e) => { ValidateResetButton(); ValidateSaveButton(); };
            dtpNgayKetThuc.ValueChanged += (s, e) => { ValidateResetButton(); ValidateSaveButton(); };
        }

        private void TrangThaiLoadForm()
        {
            dtpNgayBatDau.CustomFormat = " ";
            dtpNgayBatDau.Format = DateTimePickerFormat.Custom;

            dtpNgayKetThuc.CustomFormat = " ";
            dtpNgayKetThuc.Format = DateTimePickerFormat.Custom;

            btnReset.Enabled = btnSave.Enabled = false;
        }

        private void dtpNgayBatDau_ValueChanged(object sender, EventArgs e)
        {
            dtpNgayBatDau.Format = DateTimePickerFormat.Custom;
            dtpNgayBatDau.CustomFormat = "dd/MM/yyyy";

            dtpNgayKetThuc.MinDate = dtpNgayBatDau.Value.Date;

            // Nếu ngày kết thúc đang nhỏ hơn ngày bắt đầu -> auto đẩy lên
            if (dtpNgayKetThuc.Value < dtpNgayBatDau.Value)
            {
                dtpNgayKetThuc.Value = dtpNgayBatDau.Value;
            }
        }

        private void dtpNgayKetThuc_ValueChanged(object sender, EventArgs e)
        {
            dtpNgayBatDau.Format = DateTimePickerFormat.Custom;
            dtpNgayKetThuc.CustomFormat = "dd/MM/yyyy";
        }
        public event EventHandler OnBackClicked;
        private void btnBack_Click(object sender, EventArgs e)
        {
            OnBackClicked?.Invoke(this, EventArgs.Empty);
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            TrangThaiLoadForm();
        }

        private void lblSave_Click(object sender, EventArgs e)
        {
            if (dtpNgayBatDau.CustomFormat == " ")
            {
                MessageBox.Show("Vui lòng chọn ngày bắt đầu!");
                return;
            }

            if (dtpNgayKetThuc.CustomFormat == " ")
            {
                MessageBox.Show("Vui lòng chọn ngày kết thúc!");
                return;
            }

            if (!int.TryParse(txtSoLuotToiDa.Text, out int soToiDa) || soToiDa <= 0 || soToiDa > 1001)
            {
                MessageBox.Show("Số lượt tối đa phải lớn hơn 0 và không quá 1000!");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTenCTUD.Text))
            {
                MessageBox.Show("Vui lòng nhập tên ưu đãi!");
                return;
            }

            if (!int.TryParse(txtPhanTram.Text, out int phanTram) || phanTram <= 0 || phanTram > 100)
            {
                MessageBox.Show("Phần trăm ưu đãi phải từ 1 đến 100!");
                return;
            }

            if (dtpNgayKetThuc.Value < dtpNgayBatDau.Value)
            {
                MessageBox.Show("Ngày kết thúc phải ≥ ngày bắt đầu!");
                return;
            }

            if (_editingUD?.TrangThai_UD == "Đang diễn ra" &&
                dtpNgayBatDau.Value != _editingUD.NgayBatDau_UD)
            {
                MessageBox.Show("Ưu đãi đang diễn ra không được đổi ngày bắt đầu!");
                return;
            }

            try
            {
                // ===== TẠO DTO =====
                var ud = new DTO_UuDai
                {
                    TenCTUD = txtTenCTUD.Text.Trim(),
                    PhanTramUuDai = phanTram,
                    NgayBatDau_UD = dtpNgayBatDau.Value,
                    NgayKetThuc_UD = dtpNgayKetThuc.Value,
                    SoLuotToiDa = soToiDa,
                    SoLuotHienTai = _editingUD?.SoLuotHienTai ?? 0 // mới thêm = 0
                };

                // Tính trạng thái tự động
                ud.TrangThai_UD = bllUD.GetTrangThai(ud.NgayBatDau_UD, ud.NgayKetThuc_UD);

                bool success;

                // ===== THÊM MỚI =====
                if (_editingUD == null)
                {
                    success = bllUD.AddUuDai(ud);
                    ShowMessage(success, "Thêm ưu đãi thành công", "Thêm ưu đãi thất bại");
                }
                else
                {
                    // ===== CẬP NHẬT =====
                    ud.Id_UuDai = _editingUD.Id_UuDai;
                    success = bllUD.UpdateUuDai(ud);
                    ShowMessage(success, "Cập nhật ưu đãi thành công", "Cập nhật ưu đãi thất bại");
                }

                if (success)
                    OnBackClicked?.Invoke(this, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu ưu đãi: " + ex.Message);
            }
        }

        // ===== SỬA INFO LH =====
        private async Task LoadUuDaiData()
        {
            if (_editingUD == null)
                return;

            txtTenCTUD.Text = _editingUD.TenCTUD.ToString();

            txtPhanTram.Text = _editingUD.PhanTramUuDai.ToString();

            txtSoLuotToiDa.Text = _editingUD.SoLuotToiDa.ToString();

            // DB là NOT NULL
            dtpNgayBatDau.Format = DateTimePickerFormat.Custom;
            dtpNgayBatDau.CustomFormat = "dd/MM/yyyy";
            dtpNgayBatDau.Value = _editingUD.NgayBatDau_UD;

            dtpNgayKetThuc.Format = DateTimePickerFormat.Custom;
            dtpNgayKetThuc.CustomFormat = "dd/MM/yyyy";
            dtpNgayKetThuc.Value = _editingUD.NgayKetThuc_UD;
        }

        private void ApplyEditDateRules()
        {
            if (_editingUD == null) return;

            DateTime today = DateTime.Today;

            // ===== SẮP DIỄN RA =====
            if (_editingUD.TrangThai_UD == "Sắp diễn ra")
            {
                dtpNgayBatDau.Enabled = true;
                dtpNgayKetThuc.Enabled = true;

                dtpNgayBatDau.MinDate = today;
                dtpNgayKetThuc.MinDate = dtpNgayBatDau.Value;
            }

            // ===== ĐANG DIỄN RA =====
            else if (_editingUD.TrangThai_UD == "Đang diễn ra")
            {
                // Ko cho đổi ngày bắt đầu
                dtpNgayBatDau.Enabled = false;

                dtpNgayKetThuc.Enabled = true;
                dtpNgayKetThuc.MinDate = today;
            }

            // ===== ĐÃ KẾT THÚC =====
            else if (_editingUD.TrangThai_UD == "Đã kết thúc")
            {
                // Khóa toàn bộ
                dtpNgayBatDau.Enabled = false;
                dtpNgayKetThuc.Enabled = false;
            }
        }

        // ====== KIỂM TRA ĐỊNH DẠNG =====
        private bool IsVietnameseChar(char c)
        {
            string accented = "ăâđêôơưáàảãạấầẩẫậắằẳẵặéèẻẽẹếềểễệíìỉĩịóòỏõọốồổỗộớờởỡợúùủũụứừửữựýỳỷỹỵ";
            return accented.Contains(char.ToLower(c));
        }

        private void txtSoLuotToiDa_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void ValidateSaveButton()
        {
            bool batDau = dtpNgayBatDau.CustomFormat != " ";
            bool ketThuc = dtpNgayKetThuc.CustomFormat != " ";

            bool allFilled = !string.IsNullOrWhiteSpace(txtTenCTUD.Text) &&
                            !string.IsNullOrWhiteSpace(txtPhanTram.Text) &&
                            !string.IsNullOrWhiteSpace(txtSoLuotToiDa.Text) &&
                            batDau && ketThuc;

            btnSave.Enabled = allFilled;
        }

        private void ValidateResetButton()
        {
            bool hasAny =
                !string.IsNullOrWhiteSpace(txtTenCTUD.Text) ||
                !string.IsNullOrWhiteSpace(txtPhanTram.Text) ||
                !string.IsNullOrWhiteSpace(txtSoLuotToiDa.Text) ||
                dtpNgayBatDau.CustomFormat != " " ||
                dtpNgayKetThuc.CustomFormat != " ";

            btnReset.Enabled = hasAny;
        }

        private void ShowMessage(bool success, string successMsg, string failMsg)
        {
            MessageBox.Show(success ? successMsg : failMsg);
        }

        private void dtp_OpenCalendar(object sender, EventArgs e)
        {
            DateTimePicker dtp = sender as DateTimePicker;

            // Mở dropdown lịch bằng cách fake phím F4
            SendKeys.Send("%{DOWN}");
        }

        private void Dtp_MouseDown(object sender, MouseEventArgs e)
        {
            var dtp = sender as DateTimePicker;

            if (dtp.CustomFormat == " ")
            {
                dtp.Format = DateTimePickerFormat.Custom;
                dtp.CustomFormat = "dd/MM/yyyy";

                DateTime safeDate = DateTime.Today;

                if (safeDate < dtp.MinDate)
                    safeDate = dtp.MinDate;

                if (safeDate > dtp.MaxDate)
                    safeDate = dtp.MaxDate;

                dtp.Value = safeDate;
            }

            dtp.Focus();
            SendKeys.SendWait("%{DOWN}");
        }

    }
}
