using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Globalization;
using BLL;
using DAL;
using DTO;
using TechCenter_main.Services;
using TechCenter_main.UserControls.KhoaHocUC;
using TechCenter_main.Utils;

namespace TechCenter_main.UserControls.KhoaHocUC
{
    public partial class UC_ThemKhoaHoc : UserControl
    {
        BLL_KhoaHoc bllKhoaHoc = new BLL_KhoaHoc();
        BLL_CapDoKhoaHoc bllTag = new BLL_CapDoKhoaHoc();
        BLL_LoaiKyNang bllLoai = new BLL_LoaiKyNang();

        private string _uploadedImageUrl = string.Empty;
        private readonly CloudStorageService _cloudService = new CloudStorageService();

        private DTO_KhoaHoc _editingKH;
        private bool isEditMode = false;

        // Constructor mặc định (cho Thêm mới)
        public UC_ThemKhoaHoc()
        {
            InitializeComponent();

            txtMaKhoaHoc.Enabled = false;

            isEditMode = false;

            LoadComboBoxData();

            TrangThaiLoadForm();

            ValidateSaveButton();

            txtMaKhoaHoc.Visible = false;
            lblMaKhoaHoc.Visible = false;
        }

        // Constructor thứ hai (cho Sửa)
        public UC_ThemKhoaHoc(DTO_KhoaHoc kh)
        {
            InitializeComponent();

            txtMaKhoaHoc.Enabled = false;

            isEditMode = true;

            _editingKH = kh;

            txtMaKhoaHoc.Visible = true;
            lblMaKhoaHoc.Visible = true;
            txtMaKhoaHoc.Text = _editingKH.Id_KhoaHoc.ToString();

            LoadComboBoxData();
            LoadKhoaHocData();

            ValidateSaveButton();
            ValidateResetButton();
        }

        private void TrangThaiLoadForm()
        {
            picAnhDaiDien.Image = null;
            _uploadedImageUrl = null;
            txtMaKhoaHoc.Clear();
            txtTenKhoaHoc.Clear();
            cboLoaiKyNang.SelectedIndex = -1;
            cboCapDo.SelectedIndex = -1;
            txtHocPhi.Clear();
            //cboTrangThai.SelectedIndex = -1;
            txtMoTaKhoaHoc.Clear();
            //txtKetQuaDatDuoc.Clear();
            //txtNoiDungKhoaHoc.Clear();
            txtTenKhoaHoc.Focus();
            btnReset.Enabled = btnSave.Enabled = false;
            picAnhDaiDien.Image = Properties.Resources.logo;
        }

        private void ShowMessage(bool success, string successMsg, string failMsg)
        {
            MessageBox.Show(success ? successMsg : failMsg);
        }

        private void LoadKhoaHocData()
        {
            if (_editingKH == null) return;

            txtMaKhoaHoc.Text = _editingKH.Id_KhoaHoc.ToString();
            txtTenKhoaHoc.Text = _editingKH.TenKhoaHoc;
            cboLoaiKyNang.Text = _editingKH.TenLoaiKyNang;
            cboCapDo.Text = _editingKH.TenCapDo;
            txtHocPhi.Text = _editingKH.HocPhi.ToString("N0");
            txtMoTaKhoaHoc.Text = StringHelper.StripHtml(_editingKH.MoTaKH);

            if (!string.IsNullOrWhiteSpace(_editingKH.AnhDaiDien))
            {
                picAnhDaiDien.Image = CloudStorageService.LoadImageFromUrl(_editingKH.AnhDaiDien);
                _uploadedImageUrl = _editingKH.AnhDaiDien;
            }
        }

        private void UC_ThemKhoaHoc_Load(object sender, EventArgs e)
        {
            InitUI();

            lblTitle.Text = _editingKH == null ? "THÊM KHÓA HỌC" : "SỬA KHÓA HỌC";

            this.ActiveControl = txtTenKhoaHoc;

            ValidateSaveButton();

            BeginInvoke((MethodInvoker)(() =>
            {
                ValidateResetButton();
            }));

            // Gọi lại khi combobox đổi
            cboCapDo.SelectedIndexChanged += (s, ev) => { ValidateSaveButton(); ValidateResetButton(); };
            cboLoaiKyNang.SelectedIndexChanged += (s, ev) => { ValidateSaveButton(); ValidateResetButton(); };

            // Gọi lại khi text thay đổi
            txtTenKhoaHoc.TextChanged += (s, ev) => { ValidateSaveButton(); ValidateResetButton(); };
            txtHocPhi.TextChanged += (s, ev) => { ValidateSaveButton(); ValidateResetButton(); };
            txtMoTaKhoaHoc.TextChanged += (s, ev) => { ValidateSaveButton(); ValidateResetButton(); };
            //txtKetQuaDatDuoc.TextChanged += (s, ev) => { ValidateSaveButton(); ValidateResetButton(); };
            //txtNoiDungKhoaHoc.TextChanged += (s, ev) => { ValidateSaveButton(); ValidateResetButton(); };
        }

        private void InitUI()
        {
            SetupAnhDaiDien();
        }

        private void SetupAnhDaiDien()
        {
            // FlowLayoutPanel
            flpAnhDaiDien.Padding = new Padding(10);
            flpAnhDaiDien.WrapContents = false;
            flpAnhDaiDien.FlowDirection = FlowDirection.TopDown;
            flpAnhDaiDien.AutoScroll = true;
            flpAnhDaiDien.Resize += (s, e) => AdjustAnhDaiDienSize();

            // PictureBox
            picAnhDaiDien.Margin = new Padding(10);
            picAnhDaiDien.SizeMode = PictureBoxSizeMode.Zoom;

            // Button tải ảnh
            btnTaiAnhLen.Margin = new Padding(10, 5, 10, 10);
            btnTaiAnhLen.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // Gọi 1 lần khi load
            this.Load += (s, e) => AdjustAnhDaiDienSize();
        }

        private void AdjustAnhDaiDienSize()
        {
            int availableWidth = flpAnhDaiDien.ClientSize.Width
                               - (flpAnhDaiDien.Padding.Left + flpAnhDaiDien.Padding.Right + 20);

            if (availableWidth > 100)
            {
                picAnhDaiDien.Width = availableWidth;
                picAnhDaiDien.Height = (int)(availableWidth * 0.66); // Tỷ lệ 3:2
                btnTaiAnhLen.Width = availableWidth;
            }
        }

        private void SetUpInfoUI()
        {
            tblInfoContainer.BackColor = Color.White;
            tblInfoContainer.Padding = new Padding(10);
            tblInfoContainer.Margin = new Padding(10);
            tblInfoContainer.BorderStyle = BorderStyle.FixedSingle;
        }

        public event EventHandler OnBackClicked;

        private void btnBack_Click(object sender, EventArgs e)
        {
            OnBackClicked?.Invoke(this, EventArgs.Empty);
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            TrangThaiLoadForm();

            picAnhDaiDien.Image = Properties.Resources.logo;
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                var kh = new DTO_KhoaHoc
                {
                    Id_KhoaHoc = int.TryParse(txtMaKhoaHoc.Text, out int id) ? id : 0,
                    TenKhoaHoc = txtTenKhoaHoc.Text.Trim(),
                    HocPhi = decimal.Parse(txtHocPhi.Text),
                    AnhDaiDien = _uploadedImageUrl,
                    IdCapDoKhoaHoc = Convert.ToInt32(cboCapDo.SelectedValue ?? 0),
                    Id_LoaiKyNang = Convert.ToInt32(cboLoaiKyNang.SelectedValue ?? 0),
                    MoTaKH = StringHelper.WrapHtml(txtMoTaKhoaHoc.Text),
                };

                bool success;

                if (_editingKH == null)
                {
                    // === THÊM MỚI ===
                    success = bllKhoaHoc.AddKhoaHoc(kh);
                    ShowMessage(success, "Thêm khóa học thành công", "Thêm khóa học thất bại");
                }
                else
                {
                    // === SỬA ===
                    kh.Id_KhoaHoc = _editingKH.Id_KhoaHoc; // Đảm bảo đúng ID_KHOAHOC cũ
                    success = bllKhoaHoc.UpdateKhoaHoc(kh);
                    ShowMessage(success, "Cập nhật khóa học thành công", "Cập nhật khóa học thất bại");
                }

                if (success)
                    OnBackClicked?.Invoke(this, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu khóa học: " + ex.Message, "Lỗi", MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

            TrangThaiLoadForm();
        }

        private void LoadComboBoxData()
        {
            cboCapDo.DataSource = bllTag.GetAllCapDo();
            cboCapDo.DisplayMember = "TenCapDo";
            cboCapDo.ValueMember = "ID";
            cboCapDo.SelectedIndex = -1;

            cboLoaiKyNang.SelectedIndexChanged -= cboLoaiKyNang_SelectedIndexChanged; // tránh đăng ký trùng
            cboLoaiKyNang.DataSource = null;
            cboLoaiKyNang.DataSource = bllLoai.GetAllLoaiKyNang();
            cboLoaiKyNang.DisplayMember = "TENLOAIKYNANG";
            cboLoaiKyNang.ValueMember = "ID_LOAIKYNANG";
            cboLoaiKyNang.SelectedIndex = -1;

            cboLoaiKyNang.SelectedIndexChanged += cboLoaiKyNang_SelectedIndexChanged;
        }

        private void cboLoaiKyNang_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (isEditMode) return;
            //if (cboLoaiKyNang.SelectedValue != null && long.TryParse(cboLoaiKyNang.SelectedValue.ToString(), out long idLoaiKyNang))
            //{
            //    HienThiIdKhoaHoc(idLoaiKyNang);
            //}
        }

        private void txtTenKhoaHoc_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsLetterOrDigit(e.KeyChar) && !char.IsControl(e.KeyChar) && e.KeyChar != ' '
                && e.KeyChar != '#' && e.KeyChar != '+';
        }

        private bool _isFormatting = false; // để tránh lặp khi set lại text
        private void txtHocPhi_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtHocPhi_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void txtMoTaKhoaHoc_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsLetterOrDigit(e.KeyChar) && !char.IsControl(e.KeyChar) && e.KeyChar != ' ' &&
                e.KeyChar != ',' && e.KeyChar != '.' && e.KeyChar != '(' && e.KeyChar != ')';
        }

        private void ValidateSaveButton()
        {
            bool allFilled =
                !string.IsNullOrEmpty(txtTenKhoaHoc.Text.Trim()) &&
                !string.IsNullOrEmpty(txtHocPhi.Text) &&
                !string.IsNullOrEmpty(txtMoTaKhoaHoc.Text.Trim()) &&
                //!string.IsNullOrEmpty(txtKetQuaDatDuoc.Text.Trim()) &&
                //!string.IsNullOrEmpty(txtNoiDungKhoaHoc.Text.Trim()) &&
                cboCapDo.SelectedValue != null &&
                cboLoaiKyNang.SelectedValue != null &&
                //cboTrangThai.SelectedValue != null &&
                !string.IsNullOrEmpty(_uploadedImageUrl);

            btnSave.Enabled = allFilled;
        }

        private void ValidateResetButton()
        {
            int filledCount = 0;

            if (!string.IsNullOrEmpty(txtTenKhoaHoc.Text.Trim())) filledCount++;
            if (!string.IsNullOrEmpty(txtHocPhi.Text)) filledCount++;
            if (!string.IsNullOrEmpty(txtMoTaKhoaHoc.Text.Trim())) filledCount++;
            //if (!string.IsNullOrEmpty(txtKetQuaDatDuoc.Text.Trim())) filledCount++;
            //if (!string.IsNullOrEmpty(txtNoiDungKhoaHoc.Text.Trim())) filledCount++;
            if (cboLoaiKyNang.SelectedIndex >= 0) filledCount++;
            if (cboCapDo.SelectedIndex >= 0) filledCount++;
            //if (cboTrangThai.SelectedIndex >= 0) filledCount++;

            bool hasImage = !string.IsNullOrEmpty(_uploadedImageUrl);

            btnReset.Enabled = (filledCount >= 1) || hasImage;
        }

        private async void btnTaiAnhLen_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog open = new OpenFileDialog())
            {
                open.Filter = "Ảnh (*.jpg; *.png; *.jpeg)|*.jpg;*.png;*.jpeg";
                if (open.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        picAnhDaiDien.Image = Image.FromFile(open.FileName);

                        btnTaiAnhLen.Text = "Đang tải lên...";
                        btnTaiAnhLen.Enabled = false;

                        var cloud = new CloudStorageService();
                        _uploadedImageUrl = await cloud.UploadLocalImageAsync(open.FileName);

                        btnTaiAnhLen.Text = "Tải ảnh lên";
                        btnTaiAnhLen.Enabled = true;

                        // Sau khi tải ảnh thành công → cập nhật trạng thái nút
                        ValidateSaveButton();
                        ValidateResetButton();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Không thể tải ảnh lên. Lỗi: " + ex.Message,
                                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        btnTaiAnhLen.Text = "Tải ảnh lên";
                        btnTaiAnhLen.Enabled = true;
                    }
                }
                ValidateSaveButton();
            }
        }

        // Mở Dropdown khi nhấn bất kỳ đâu trên ô cbo
        private void cboLoaiKyNang_MouseDown(object sender, MouseEventArgs e)
        {
            ComboBox cbo = sender as ComboBox;
            if (cbo != null)
                cbo.DroppedDown = true;
        }

        private void cboCapDo_MouseDown(object sender, MouseEventArgs e)
        {
            ComboBox cbo = sender as ComboBox;
            if (cbo != null)
                cbo.DroppedDown = true;
        }

        private void cboTrangThai_MouseDown(object sender, MouseEventArgs e)
        {
            ComboBox cbo = sender as ComboBox;
            if (cbo != null)
                cbo.DroppedDown = true;
        }

    }
}
