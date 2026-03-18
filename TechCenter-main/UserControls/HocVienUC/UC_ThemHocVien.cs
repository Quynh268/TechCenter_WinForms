using BLL;
using DTO;
using TechCenter_main.Utils;
using System.Net.Http;
using Newtonsoft.Json;

namespace TechCenter_main.UserControls.HocVienUC
{
    public partial class UC_ThemHocVien : UserControl
    {
        BLL_HocVien bllHV = new BLL_HocVien();
        BLL_TaiKhoan bllTK = new BLL_TaiKhoan();

        private static readonly HttpClient client = new HttpClient();

        private Services.EmailService _emailService = new Services.EmailService();

        private DTO_HocVien _editingHV;
        private bool isEditMode = false;
        private bool isAddressLoading = false;
        private bool isLoadingData = false;

        public UC_ThemHocVien()
        {
            InitializeComponent();

            isEditMode = false;

            LoadComboboxGioiTinh();

            TrangThaiLoadForm();

            ValidateSaveButton();
            ValidateResetButton();
        }

        // Constructor thứ hai (cho Sửa)
        public UC_ThemHocVien(DTO_HocVien hv)
        {
            InitializeComponent();

            isEditMode = true;

            _editingHV = hv;

            LoadComboboxGioiTinh();

            ValidateSaveButton();
            ValidateResetButton();
        }

        private async void UC_ThemHocVien_Load(object sender, EventArgs e)
        {
            lblTitle.Text = _editingHV == null ? "THÊM HỌC VIÊN" : $"SỬA THÔNG TIN HỌC VIÊN  -  {_editingHV.TaiKhoan?.TenDangNhap}";

            LoadTinhThanh();

            if (isEditMode) await LoadHocVienData();

            AttachValidationEvents();

            ValidateSaveButton();

            ValidateResetButton();
        }

        private void AttachValidationEvents()
        {
            cboGioiTinh.SelectedIndexChanged += (s, ev) => { ValidateSaveButton(); ValidateResetButton(); };
            cboTinh.SelectedIndexChanged += (s, ev) => { ValidateSaveButton(); ValidateResetButton(); };
            cboPhuong.SelectedIndexChanged += (s, ev) => { ValidateSaveButton(); ValidateResetButton(); };

            txtHoTenHV.TextChanged += (s, ev) => { ValidateSaveButton(); ValidateResetButton(); };
            txtEmail.TextChanged += (s, ev) => { ValidateSaveButton(); ValidateResetButton(); };
            //txtSDT.TextChanged += (s, ev) => { ValidateSaveButton(); ValidateResetButton(); };
            txtDiaChiCuThe.TextChanged += (s, ev) => { ValidateSaveButton(); ValidateResetButton(); };

            dtpNgaySinh.ValueChanged += (s, ev) => { ValidateSaveButton(); ValidateResetButton(); };
        }

        private void ShowMessage(bool success, string successMsg, string failMsg)
        {
            MessageBox.Show(success ? successMsg : failMsg);
        }

        private void TrangThaiLoadForm()
        {
            txtHoTenHV.Clear();
            txtEmail.Clear();
            //txtSDT.Clear();
            cboGioiTinh.SelectedIndex = -1;

            dtpNgaySinh.CustomFormat = " ";
            dtpNgaySinh.Format = DateTimePickerFormat.Custom;

            cboTinh.SelectedIndex = -1;
            cboPhuong.SelectedIndex = -1;
            txtDiaChiCuThe.Clear();
            txtHoTenHV.Focus();
            btnReset.Enabled = btnSave.Enabled = false;
        }

        private void SetUpInfoUI()
        {
            dtpNgaySinh.Format = DateTimePickerFormat.Custom;

            dtpNgaySinh.CustomFormat = "dd/MM/yyyy";

            dtpNgaySinh.MaxDate = DateTime.Today.AddYears(-18);
        }
        private void dtpNgaySinh_ValueChanged(object sender, EventArgs e)
        {
            dtpNgaySinh.CustomFormat = "dd/MM/yyyy";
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

        //private async Task LoadTinhThanh()
        //{
        //    using (HttpClient client = new HttpClient())
        //    {
        //        var json = await client.GetStringAsync("https://provinces.open-api.vn/api/v2/p/?depth=1");

        //        var provinces = Newtonsoft.Json.JsonConvert
        //            .DeserializeObject<List<Province>>(json);

        //        cboTinh.DisplayMember = "name";
        //        cboTinh.ValueMember = "code";

        //        isAddressLoading = true;

        //        cboTinh.DataSource = provinces;
        //        cboTinh.DisplayMember = "name";
        //        cboTinh.ValueMember = "code";
        //        cboTinh.SelectedIndex = -1;

        //        isAddressLoading = false;

        //    }
        //}

        //private async Task LoadPhuongXa(int provinceCode)
        //{
        //    using (HttpClient client = new HttpClient())
        //    {
        //        string url = $"https://provinces.open-api.vn/api/v2/p/{provinceCode}?depth=2";

        //        var json = await client.GetStringAsync(url);
        //        var province = Newtonsoft.Json.JsonConvert
        //                        .DeserializeObject<ProvinceDistrict>(json);

        //        // API V2 mới → phường/xã nằm trực tiếp trong "wards"
        //        var wards = province?.wards ?? new List<Ward>();

        //        cboPhuong.DisplayMember = "name";
        //        cboPhuong.ValueMember = "code";

        //        isAddressLoading = true;

        //        cboPhuong.DataSource = wards;
        //        cboPhuong.DisplayMember = "name";
        //        cboPhuong.ValueMember = "code";
        //        cboPhuong.SelectedIndex = -1;

        //        isAddressLoading = false;
        //    }
        //}

        //private async void cboTinh_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    if (isAddressLoading) return;

        //    if (cboTinh.SelectedValue == null)
        //        return;

        //    if (int.TryParse(cboTinh.SelectedValue.ToString(), out int code))
        //        await LoadPhuongXa(code);
        //}
        private async Task LoadTinhThanh()
        {
            try 
            {
                string url = "https://esgoo.net/api-tinhthanh-new/1/0.htm";
                string json = await client.GetStringAsync(url);
                
                var res = JsonConvert.DeserializeObject<EsgooResponse>(json);
                if (res.error == 0)
                {
                    cboTinh.DataSource = res.data;
                    cboTinh.DisplayMember = "full_name"; // Hiển thị tên đầy đủ
                    cboTinh.ValueMember = "id";          // Giá trị là ID
                    cboTinh.SelectedIndex = -1;
                }
            }
            catch (Exception ex) 
            { 
                MessageBox.Show("Lỗi API Tỉnh: " + ex.Message); 
            }
        }

        private async Task LoadPhuongXa(string idTinh)
        {
            try 
            {
                // Gọi API mức 2 theo đúng yêu cầu: A=2, B=idTinh
                string url = $"https://esgoo.net/api-tinhthanh-new/2/{idTinh}.htm";
                string json = await client.GetStringAsync(url);

                var res = JsonConvert.DeserializeObject<EsgooResponse>(json);
                if (res.error == 0)
                {
                    cboPhuong.DataSource = res.data;
                    cboPhuong.DisplayMember = "full_name";
                    cboPhuong.ValueMember = "id";
                    cboPhuong.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi API Phường/Xã: " + ex.Message);
            }
        }

        private async void cboTinh_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isLoadingData) return;

            if (cboTinh.SelectedValue == null) return;
            
            string idTinh = "";
            if (cboTinh.SelectedValue is string s) idTinh = s;
            else if (cboTinh.SelectedValue is EsgooData obj) idTinh = obj.id;
            
            if (!string.IsNullOrEmpty(idTinh))
            {
                await LoadPhuongXa(idTinh);
            }
        }

        // HÀM LOAD DỮ LIỆU ĐỂ SỬA
        private async Task LoadHocVienData()
        {
            if (_editingHV == null) return;

            // BẬT CỜ ĐỂ CHẶN SỰ KIỆN CLICK
            isLoadingData = true;

            try
            {
                lblTitle.Text = $"SỬA HỌC VIÊN - MÃ: {_editingHV.ID_HocVien}";
                txtHoTenHV.Text = _editingHV.HoTenHV;
                txtEmail.Text = _editingHV.TaiKhoan.Email;
                cboGioiTinh.Text = _editingHV.GioiTinhHV;

                if (_editingHV.NgaySinhHV.HasValue)
                    dtpNgaySinh.Value = _editingHV.NgaySinhHV.Value;

                string fullAddress = _editingHV.DiaChiHV ?? "";
                string[] parts = fullAddress.Split(',');

                string tinhStr = "";
                string xaStr = "";
                string chiTiet = "";

                // Tách ngược từ dưới lên
                if (parts.Length > 0) tinhStr = parts[parts.Length - 1].Trim();
                if (parts.Length > 1) xaStr = parts[parts.Length - 2].Trim();
                if (parts.Length > 2) chiTiet = string.Join(",", parts.Take(parts.Length - 2)).Trim();

                txtDiaChiCuThe.Text = chiTiet;

                if (cboTinh.Items.Count == 0) await LoadTinhThanh();

                var listTinh = cboTinh.DataSource as List<EsgooData>;
                var foundTinh = listTinh?.FirstOrDefault(p => p.full_name == tinhStr); // So sánh tên

                if (foundTinh != null)
                {
                    cboTinh.SelectedValue = foundTinh.id;

                    await LoadPhuongXa(foundTinh.id);

                    var listXa = cboPhuong.DataSource as List<EsgooData>;
                    var foundXa = listXa?.FirstOrDefault(x => x.full_name == xaStr);

                    if (foundXa != null)
                    {
                        cboPhuong.SelectedValue = foundXa.id;
                    }
                    else
                    {
                        cboPhuong.SelectedIndex = -1;
                        cboPhuong.Text = xaStr;
                    }
                }
            }
            finally
            {
                // TẮT CỜ ĐỂ NGƯỜI DÙNG CÓ THỂ CHỌN LẠI BÌNH THƯỜNG
                isLoadingData = false;
            }
        }

        // HÀM LẤY ĐỊA CHỈ KHI LƯU
        private string GetFullAddress()
        {
             // Dùng Text để lấy nội dung hiển thị (tránh lấy ID)
             string tinh = cboTinh.Text;
             string xa = cboPhuong.Text;
             string chitiet = txtDiaChiCuThe.Text;
             
             if (string.IsNullOrEmpty(tinh)) return "";
             
             return string.IsNullOrEmpty(chitiet) ? $"{xa}, {tinh}" : $"{chitiet}, {xa}, {tinh}";
        }
    
        private void LoadComboboxGioiTinh()
        {
            cboGioiTinh.Items.Clear();
            cboGioiTinh.Items.Add("Nam");
            cboGioiTinh.Items.Add("Nữ");
            cboGioiTinh.SelectedIndex = -1;
        }

        private void ValidateSaveButton()
        {
            bool hasBirthDate = dtpNgaySinh.CustomFormat != " ";

            bool allFilled = !string.IsNullOrEmpty(txtHoTenHV.Text.Trim()) &&
                             !string.IsNullOrEmpty(txtEmail.Text.Trim()) &&
                             cboGioiTinh.SelectedIndex >= 0 &&
                             cboTinh.SelectedIndex >= 0 &&
                             cboPhuong.SelectedIndex >= 0 &&
                             !string.IsNullOrEmpty(txtDiaChiCuThe.Text.Trim()) && hasBirthDate;

            btnSave.Enabled = allFilled;
        }

        private void ValidateResetButton()
        {
            int filledCount = 0;

            if (!string.IsNullOrEmpty(txtHoTenHV.Text.Trim())) filledCount++;
            if (!string.IsNullOrEmpty(txtEmail.Text)) filledCount++;
            if (!string.IsNullOrEmpty(txtDiaChiCuThe.Text.Trim())) filledCount++;
            if (cboGioiTinh.SelectedIndex >= 0) filledCount++;
            if (dtpNgaySinh.CustomFormat != " ") filledCount++;
            if (cboTinh.SelectedIndex >= 0) filledCount++;
            if (cboPhuong.SelectedIndex >= 0) filledCount++;

            btnReset.Enabled = (filledCount >= 1);
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            // ===== Validate =====
            if (string.IsNullOrWhiteSpace(txtHoTenHV.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên!");
                txtHoTenHV.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Vui lòng nhập email!");
                return;
            }
            if (!IsValidEmail(txtEmail.Text))
            {
                MessageBox.Show("Email không hợp lệ!");
                return;
            }
            if (cboGioiTinh.SelectedIndex < 0)
            {
                MessageBox.Show("Vui lòng chọn giới tính!");
                return;
            }
            if (dtpNgaySinh.Value > DateTime.Today.AddYears(-6))
            {
                MessageBox.Show("Học viên phải từ 6 tuổi trở lên!");
                return;
            }

            // ===== Ghép địa chỉ =====
            string fullAddress = $"{txtDiaChiCuThe.Text}, {cboPhuong.Text}, {cboTinh.Text}".Trim().Trim(',');

            try
            {
                // ===== SỬA =====
                if (isEditMode)
                {
                    var hvien = new DTO_HocVien
                    {
                        ID_HocVien = _editingHV.ID_HocVien,
                        ID_TaiKhoan = _editingHV.ID_TaiKhoan,
                        HoTenHV = txtHoTenHV.Text.Trim(),
                        GioiTinhHV = cboGioiTinh.Text,
                        NgaySinhHV = dtpNgaySinh.Value,
                        DiaChiHV = fullAddress
                    };

                    var acc = new DTO_TaiKhoan
                    {
                        ID_TaiKhoan = _editingHV.ID_TaiKhoan,
                        TenDangNhap = _editingHV.TaiKhoan.TenDangNhap,
                        Email = txtEmail.Text.Trim(),
                        Is_Active = _editingHV.TaiKhoan.Is_Active
                    };

                    try
                    {
                        bool updated = bllHV.UpdateHocVien(hvien, acc);

                        if (updated)
                        {
                            MessageBox.Show("Cập nhật học viên thành công!");
                            OnBackClicked?.Invoke(this, EventArgs.Empty);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }

                    return;
                }

                string rawPassword = PasswordHelper.GenerateRandomPassword(8);

                string passwordHash = PasswordHelper.HashMD5(rawPassword);

                // ===== Chuẩn bị data cho DTO_HocVien =====
                var hv = new DTO_HocVien
                {
                    HoTenHV = txtHoTenHV.Text.Trim(),
                    GioiTinhHV = cboGioiTinh.Text,
                    NgaySinhHV = dtpNgaySinh.Value.Date,
                    DiaChiHV = fullAddress
                };

                // =====  Tạo tài khoản =====
                var tk = new DTO_TaiKhoan
                {
                    ID_VaiTro = 2,
                    TenDangNhap = txtHoTenHV.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    MatKhauHash = passwordHash,
                    NgayTao = DateTime.Today,
                    Is_Active = true
                };

                bool success = bllHV.CreateHocVien(hv, tk);

                if (success)
                {
                    // 6. Gửi Email thông báo mật khẩu (Bất đồng bộ)
                    bool mailSent = await _emailService.SendPasswordAsync(tk.Email, hv.HoTenHV, rawPassword);

                    if (mailSent)
                    {
                        MessageBox.Show($"Thêm học viên thành công!\nMật khẩu đã được gửi đến email: {tk.Email}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        // Fallback: Nếu gửi mail lỗi thì hiện mật khẩu lên màn hình
                        MessageBox.Show($"Thêm thành công nhưng GỬI MAIL THẤT BẠI.\n\nMật khẩu của học viên là: {rawPassword}\n\nHãy copy và gửi thủ công!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }

                    OnBackClicked?.Invoke(this, EventArgs.Empty);
                    TrangThaiLoadForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ====== KIỂM TRA ĐỊNH DẠNG =====
        private bool IsVietnameseChar(char c)
        {
            string accented = "ăâđêôơưáàảãạấầẩẫậắằẳẵặéèẻẽẹếềểễệíìỉĩịóòỏõọốồổỗộớờởỡợúùủũụứừửữựýỳỷỹỵ";
            return accented.Contains(char.ToLower(c));
        }

        private void txtHoTenHV_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !(char.IsLetter(e.KeyChar) || char.IsControl(e.KeyChar) || e.KeyChar == ' ' || IsVietnameseChar(e.KeyChar));
        }

        private void txtEmail_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !(char.IsLetterOrDigit(e.KeyChar) || char.IsControl(e.KeyChar) || e.KeyChar == '.'
                          || e.KeyChar == '@' || e.KeyChar == '_' || e.KeyChar == '-');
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

        //private void txtSDT_KeyPress(object sender, KeyPressEventArgs e)
        //{
        //    if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
        //    {
        //        e.Handled = true;
        //        return;
        //    }

        //    if (char.IsDigit(e.KeyChar) && txtSDT.Text.Length >= 10)
        //    {
        //        e.Handled = true;
        //    }
        //}

        private void txtDiaChiCuThe_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !(char.IsLetterOrDigit(e.KeyChar) || char.IsControl(e.KeyChar) || e.KeyChar == ' ' || e.KeyChar == '/'
                  || e.KeyChar == '-' || IsVietnameseChar(e.KeyChar));
        }
    }
}
