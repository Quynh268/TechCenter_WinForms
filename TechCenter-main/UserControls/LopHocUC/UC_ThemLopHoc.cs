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
using DAL;

namespace TechCenter_main.UserControls.LopHocUC
{
    public partial class UC_ThemLopHoc : UserControl
    {
        BLL_LopHoc bllLH = new BLL_LopHoc();
        BLL_KhoaHoc bllKH = new BLL_KhoaHoc();
        BLL_LichHoc bllLich = new BLL_LichHoc();

        private DTO_LopHoc _editingLH;
        private bool isEditMode = false;

        private HashSet<DayOfWeek> selectedWeekdays = new();

        private DateTime _initNgayKhaiGiang;
        private DateTime _initNgayBatDau;
        private DateTime _initNgayKetThuc;
        private int _initSiSo;
        private int _initSoBuoiTuan;
        private TimeSpan _initGioBatDau;
        private int _initGiaoVienId;


        public UC_ThemLopHoc()
        {
            InitializeComponent();

            isEditMode = false;

            InitTags();

            LoadCombobox();

            PopulateTimeDropdowns();

            LoadTrangThaiForm();

            AttachValidationEvents();

            ValidateSaveButton();

            SaveInitialState();

            btnThu2.Tag = DayOfWeek.Monday;
            btnThu3.Tag = DayOfWeek.Tuesday;
            btnThu4.Tag = DayOfWeek.Wednesday;
            btnThu5.Tag = DayOfWeek.Thursday;
            btnThu6.Tag = DayOfWeek.Friday;
            btnThu7.Tag = DayOfWeek.Saturday;
            btnChuNhat.Tag = DayOfWeek.Sunday;

            btnReset.Enabled = btnSave.Enabled = cboTimeEnd.Enabled = dtpNgayKetThuc.Enabled = false;
        }

        // Constructor thứ hai (cho Sửa)
        public UC_ThemLopHoc(DTO_LopHoc lh)
        {
            InitializeComponent();

            isEditMode = true;

            _editingLH = lh;

            InitTags();

            LoadCombobox();

            ValidateSaveButton();
        }

        private async void UC_ThemLopHoc_Load(object sender, EventArgs e)
        {
            lblTitle.Text = _editingLH == null ? "THÊM LỚP HỌC" : $"SỬA THÔNG TIN LỚP HỌC  -  {_editingLH.Id_LopHoc}";

            if (isEditMode)
            {
                // === CHẾ ĐỘ SỬA ===
                await LoadLopHocData();
            }
            else
            {
                // === THÊM LÓP MỚI ===
                // Reset form về trắng tinh
                LoadTrangThaiForm();
            }

            // Lưu trạng thái ban đầu để so sánh Dirty Check (nút Reset)
            SaveInitialState();

            ValidateSaveButton();
        }

        private void CheckDirty()
        {
            bool dirty = (dtpNgayKhaiGiang.CustomFormat != " " && dtpNgayKhaiGiang.Value != _initNgayKhaiGiang) ||
                        (dtpNgayBatDau.CustomFormat != " " && dtpNgayBatDau.Value != _initNgayBatDau) ||
                        (dtpNgayKetThuc.CustomFormat != " " && dtpNgayKetThuc.Value != _initNgayKetThuc) ||
                        txtSiSoToiDa.Text != _initSiSo.ToString() ||
                        cboSoBuoiTrongTuan.SelectedIndex != _initSoBuoiTuan ||
                        (cboGiaoVienPhuTrach.SelectedValue != null &&
                         (int)cboGiaoVienPhuTrach.SelectedValue != _initGiaoVienId);

            btnReset.Enabled = dirty;
        }

        private void AttachValidationEvents()
        {
            // Khi chọn Khóa học -> Kiểm tra nút Reset và nút Save
            cboKhoaHoc.SelectedIndexChanged += (s, e) => {
                CheckDirty();
                ValidateSaveButton();
            };

            // Khi gõ Sỉ số -> Kiểm tra nút Reset và nút Save
            txtSiSoToiDa.TextChanged += (s, e) => {
                CheckDirty();
                ValidateSaveButton();
            };

            // Khi chọn giáo viên -> Kiểm tra nút Reset
            cboGiaoVienPhuTrach.SelectedIndexChanged += (s, e) => {
                CheckDirty();
                ValidateSaveButton();
            };
        }

        private void SaveInitialState()
        {
            _initNgayKhaiGiang = dtpNgayKhaiGiang.CustomFormat == " " ? DateTime.MinValue : dtpNgayKhaiGiang.Value;
            _initNgayBatDau = dtpNgayBatDau.CustomFormat == " " ? DateTime.MinValue : dtpNgayBatDau.Value;
            _initNgayKetThuc = dtpNgayKetThuc.CustomFormat == " " ? DateTime.MinValue : dtpNgayKetThuc.Value;

            _initSiSo = string.IsNullOrEmpty(txtSiSoToiDa.Text) ? 0 : int.Parse(txtSiSoToiDa.Text);
            _initSoBuoiTuan = cboSoBuoiTrongTuan.SelectedIndex;
            _initGiaoVienId = cboGiaoVienPhuTrach.SelectedValue == null
                                ? -1
                                : (int)cboGiaoVienPhuTrach.SelectedValue;
        }

        void LoadTrangThaiForm()
        {
            // ===== Combo =====
            cboKhoaHoc.SelectedIndex = -1;
            cboSoBuoiTrongTuan.SelectedIndex = -1;
            cboGiaoVienPhuTrach.DataSource = null;

            // ===== Text =====
            txtSiSoToiDa.Clear();

            // ===== DATE – INITIAL =====
            InitDatePicker(dtpNgayKhaiGiang, allowSelect: true);
            InitDatePicker(dtpNgayBatDau, allowSelect: false);
            InitDatePicker(dtpNgayKetThuc, allowSelect: false);

            // Chặn quá khứ
            dtpNgayKhaiGiang.MinDate = DateTime.Today;

            // ===== TIME =====
            cboTimeStart.SelectedIndex = -1;
            cboTimeEnd.SelectedIndex = -1;
            cboTimeEnd.Enabled = false;

            // ===== THỨ =====
            selectedWeekdays.Clear();
            ResetThuButtonsUI();

            // ===== BUTTON =====
            btnSave.Enabled = false;
            btnReset.Enabled = false;
        }

        void SetDateEmpty(DateTimePicker dtp)
        {
            dtp.Format = DateTimePickerFormat.Custom;
            dtp.CustomFormat = " ";
        }

        void SetDateValue(DateTimePicker dtp, DateTime value)
        {
            dtp.Format = DateTimePickerFormat.Custom;
            dtp.CustomFormat = "dd/MM/yyyy";
            dtp.Value = value;
        }

        private void ActivateDate(DateTimePicker dtp)
        {
            dtp.Format = DateTimePickerFormat.Custom;
            dtp.CustomFormat = "dd/MM/yyyy";
        }

        void InitDatePicker(DateTimePicker dtp, bool allowSelect)
        {
            dtp.Format = DateTimePickerFormat.Custom;
            dtp.CustomFormat = " ";
            dtp.Enabled = allowSelect;
        }

        private void ResetThuButtonsUI()
        {
            Button[] buttons = {
                btnThu2, btnThu3, btnThu4,
                btnThu5, btnThu6, btnThu7, btnChuNhat
            };

            foreach (var btn in buttons)
            {
                btn.BackColor = SystemColors.Control;
                btn.ForeColor = Color.Black;
            }
        }

        private void dtpNgayKhaiGiang_ValueChanged(object sender, EventArgs e)
        {
            ActivateDate(dtpNgayKhaiGiang);

            // Mở ngày bắt đầu
            dtpNgayBatDau.Enabled = true;
            dtpNgayBatDau.MinDate = dtpNgayKhaiGiang.Value;

            // Reset dây chuyền
            InitDatePicker(dtpNgayBatDau, true);
            InitDatePicker(dtpNgayKetThuc, false);

            btnReset.Enabled = true;
        }

        private void dtpNgayBatDau_ValueChanged(object sender, EventArgs e)
        {
            ActivateDate(dtpNgayBatDau);

            // Ngày kết thúc
            dtpNgayKetThuc.Enabled = true;
            dtpNgayKetThuc.MinDate = dtpNgayBatDau.Value.AddDays(7);

            btnReset.Enabled = true;
        }

        private void dtpNgayKetThuc_ValueChanged(object sender, EventArgs e)
        {
            SetDateValue(dtpNgayKetThuc, dtpNgayKetThuc.Value);
            btnReset.Enabled = true;
        }

        public event EventHandler OnBackClicked;
        private void btnBack_Click(object sender, EventArgs e)
        {
            OnBackClicked?.Invoke(this, EventArgs.Empty);
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            LoadTrangThaiForm();
        }

        private void LoadComboBoxData()
        {
            cboKhoaHoc.DataSource = null;
            cboKhoaHoc.DataSource = bllKH.GetAllKhoaHoc();
            cboKhoaHoc.DisplayMember = "TENKHOAHOC";
            cboKhoaHoc.ValueMember = "ID_KHOAHOC";
            cboKhoaHoc.SelectedIndex = -1;
        }

        private void ValidateSaveButton()
        {
            bool khaiGiang = dtpNgayKhaiGiang.CustomFormat != " ";
            bool batDau = dtpNgayBatDau.CustomFormat != " ";
            bool ketThuc = dtpNgayKetThuc.CustomFormat != " ";

            bool allFilled = !string.IsNullOrEmpty(txtSiSoToiDa.Text.Trim()) &&
                             cboKhoaHoc.SelectedIndex >= 0 && cboGiaoVienPhuTrach.SelectedIndex >= 0 &&
                             khaiGiang && batDau && ketThuc;

            btnSave.Enabled = allFilled;
        }

        private void ShowMessage(bool success, string successMsg, string failMsg)
        {
            MessageBox.Show(success ? successMsg : failMsg);
        }

        private void LoadCombobox()
        {
            cboKhoaHoc.DataSource = bllKH.GetAllKhoaHoc();
            cboKhoaHoc.DisplayMember = "TenKhoaHoc";
            cboKhoaHoc.ValueMember = "Id_KhoaHoc";
            cboKhoaHoc.SelectedIndex = -1;

            cboSoBuoiTrongTuan.Items.Clear();
            cboSoBuoiTrongTuan.Items.Add(1);
            cboSoBuoiTrongTuan.Items.Add(2);
            cboSoBuoiTrongTuan.Items.Add(3);
            cboSoBuoiTrongTuan.Items.Add(4);

            cboSoBuoiTrongTuan.SelectedIndex = -1;

            LoadGiaoVienRanh();
        }

        private void ThuButton_Click(object sender, EventArgs e)
        {
            if (cboSoBuoiTrongTuan.SelectedIndex == -1) return;

            int max = (int)cboSoBuoiTrongTuan.SelectedItem;
            Button btn = (Button)sender;
            DayOfWeek day = (DayOfWeek)btn.Tag;

            // SỬA Ở ĐÂY: Đổi _selectedDays thành selectedWeekdays
            if (selectedWeekdays.Contains(day))
            {
                selectedWeekdays.Remove(day);
                btn.BackColor = SystemColors.Control;
                btn.ForeColor = Color.Black;
            }
            else
            {
                if (selectedWeekdays.Count >= max) return;

                selectedWeekdays.Add(day);
                btn.BackColor = Color.DodgerBlue; // Màu xanh như trong hình
                btn.ForeColor = Color.White;
            }

            // Gọi hàm load lại giáo viên ngay sau khi chọn thứ
            LoadGiaoVienRanh();
            btnReset.Enabled = true;
        }

        //private void ValidateButtons()
        //{
        //    bool hasAnyInput =
        //        cboKhoaHoc.SelectedIndex >= 0 ||
        //        !string.IsNullOrWhiteSpace(txtSiSoToiDa.Text) ||
        //        cboSoBuoiTrongTuan.SelectedIndex >= 0 ||
        //        cboTimeStart.SelectedIndex >= 0 ||
        //        selectedWeekdays.Count > 0 ||
        //        dtpNgayKhaiGiang.CustomFormat != " " ||
        //        dtpNgayBatDau.CustomFormat != " " ||
        //        dtpNgayKetThuc.CustomFormat != " ";

        //    btnReset.Enabled = hasAnyInput;

        //    btnSave.Enabled =
        //        cboKhoaHoc.SelectedIndex >= 0 &&
        //        !string.IsNullOrWhiteSpace(txtSiSoToiDa.Text) &&
        //        cboSoBuoiTrongTuan.SelectedIndex >= 0 &&
        //        cboTimeStart.SelectedIndex >= 0 &&
        //        selectedWeekdays.Count ==
        //            int.Parse(cboSoBuoiTrongTuan.SelectedItem.ToString()) &&
        //        cboGiaoVienPhuTrach.SelectedIndex >= 0 &&
        //        dtpNgayKetThuc.CustomFormat != " ";
        //}

        void UpdateThuButtonsState()
        {
            int max = cboSoBuoiTrongTuan.SelectedIndex == -1
                ? 0
                : (int)cboSoBuoiTrongTuan.SelectedItem;

            foreach (var btn in new[] { btnThu2, btnThu3, btnThu4, btnThu5, btnThu6, btnThu7, btnChuNhat })
            {
                DayOfWeek d = (DayOfWeek)btn.Tag;

                if (!selectedWeekdays.Contains(d) && selectedWeekdays.Count >= max)
                    btn.Enabled = false;
                else
                    btn.Enabled = true;
            }
        }

        private void LoadGiaoVienRanh()
        {
            if (selectedWeekdays.Count == 0) return;
            if (string.IsNullOrEmpty(cboTimeStart.Text)) return;
            if (string.IsNullOrEmpty(cboTimeEnd.Text)) return;

            var startTime = TimeSpan.Parse(cboTimeStart.Text);
            var endTime = TimeSpan.Parse(cboTimeEnd.Text);

            var list = bllLich.GetAvailableGiaoVien(
                dtpNgayBatDau.Value,
                dtpNgayKetThuc.Value,
                startTime,
                endTime,
                selectedWeekdays.Select(d => (int)d).ToList()
            );
            cboGiaoVienPhuTrach.DataSource = list;
            cboGiaoVienPhuTrach.DisplayMember = "HoTenGV";
            cboGiaoVienPhuTrach.ValueMember = "ID_GiaoVien";

            if (list.Count > 0)
            {
                cboGiaoVienPhuTrach.SelectedIndex = 0;
            }

            ValidateSaveButton();
        }

        private void PopulateTimeDropdowns()
        {
            var times = new List<string>();
            for (int h = 0; h < 24; h++)
                for (int m = 0; m < 60; m += 15)
                    times.Add($"{h:00}:{m:00}");

            cboTimeStart.DataSource = new List<string>(times);
            cboTimeEnd.DataSource = new List<string>(times);

            cboTimeStart.SelectedIndex = -1;
            cboTimeEnd.SelectedIndex = -1;
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            // ========== Validate ==========
            if (dtpNgayKhaiGiang.CustomFormat == " ")
            {
                MessageBox.Show("Vui lòng chọn ngày khai giảng!");
                return;
            }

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

            if (dtpNgayKetThuc.Value < dtpNgayBatDau.Value || dtpNgayKetThuc.Value <= dtpNgayKhaiGiang.Value
                || dtpNgayBatDau.Value < dtpNgayKhaiGiang.Value)
            {
                MessageBox.Show("Ngày kết thúc phải sau ngày khai giảng và ngày bắt đầu!");
                return;
            }

            if (!int.TryParse(txtSiSoToiDa.Text, out int siSo) || siSo < 10 || siSo > 99)
            {
                MessageBox.Show("Sỉ số phải lớn hơn 9 và không quá 30!");
                return;
            }

            int maxSessions = int.Parse(cboSoBuoiTrongTuan.SelectedItem.ToString());

            if (selectedWeekdays.Count != maxSessions)
            {
                MessageBox.Show($"Bạn đã chọn {selectedWeekdays.Count} buổi, nhưng yêu cầu {maxSessions} buổi/tuần.");
                return;
            }

            try
            {
                // Lấy dữ liệu từ Form
                var lh = new DTO_LopHoc
                {
                    Id_KhoaHoc = Convert.ToInt32(cboKhoaHoc.SelectedValue),
                    SiSoToiDa = int.Parse(txtSiSoToiDa.Text),
                    SiSoHienTai = isEditMode ? _editingLH.SiSoHienTai : 0,
                    NgayKhaiGiang = dtpNgayKhaiGiang.Value,
                    NgayBatDau = dtpNgayBatDau.Value,
                    NgayKetThuc = dtpNgayKetThuc.Value
                };

                int idGV = (int)cboGiaoVienPhuTrach.SelectedValue;

                if (isEditMode)
                {
                    lh.Id_LopHoc = _editingLH.Id_LopHoc;

                    bool result = bllLH.UpdateLopHoc(lh, idGV);
                    if (result)
                    {
                        MessageBox.Show("Cập nhật lớp học thành công!");
                        OnBackClicked?.Invoke(this, EventArgs.Empty);
                    }
                }
                else
                {
                    TimeSpan start = TimeSpan.Parse(cboTimeStart.Text);
                    TimeSpan end = TimeSpan.Parse(cboTimeEnd.Text);
                    List<DayOfWeek> listDays = selectedWeekdays.ToList();

                    bool result = bllLH.AddLopHocFull(lh, idGV, listDays, start, end);
                    if (result)
                    {
                        MessageBox.Show("Thêm lớp học thành công!");
                        OnBackClicked?.Invoke(this, EventArgs.Empty);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        // ===== SỬA INFO LH =====
        private async Task LoadLopHocData()
        {
            if (_editingLH == null) return;

            cboKhoaHoc.SelectedValue = _editingLH.Id_KhoaHoc;
            txtSiSoToiDa.Text = _editingLH.SiSoToiDa.ToString();
            txtSiSoHienTai.Text = _editingLH.SiSoHienTai.ToString();

            SetDateValue(dtpNgayKhaiGiang, _editingLH.NgayKhaiGiang);
            SetDateValue(dtpNgayBatDau, _editingLH.NgayBatDau);
            SetDateValue(dtpNgayKetThuc, _editingLH.NgayKetThuc);

            var lichHocs = bllLich.GetKhungLichHoc(_editingLH.Id_LopHoc);

            // Kiểm tra có dữ liệu không rồi mới map lên form
            if (lichHocs != null && lichHocs.Count > 0)
            {
                var firstLich = lichHocs[0];

                // Format giờ HH:mm (24h) để khớp với combo box
                cboTimeStart.Text = firstLich.GioBatDau.ToString("HH:mm");
                cboTimeEnd.Text = firstLich.GioKetThuc.ToString("HH:mm");

                // Set số buổi
                if (cboSoBuoiTrongTuan.Items.Contains(lichHocs.Count))
                {
                    cboSoBuoiTrongTuan.SelectedItem = lichHocs.Count;
                }

                // Set các nút thứ
                selectedWeekdays.Clear();
                foreach (var lich in lichHocs)
                {
                    DayOfWeek day = ConvertIntToDayOfWeek(lich.Thu);
                    selectedWeekdays.Add(day);
                }

                HighlightSelectedDays();

                LoadGiaoVienRanh();
            }

            // Khóa các ô theo quy tắc nghiệp vụ
            ApplyBusinessRules();
        }

        private void InitTags()
        {
            btnThu2.Tag = DayOfWeek.Monday;
            btnThu3.Tag = DayOfWeek.Tuesday;
            btnThu4.Tag = DayOfWeek.Wednesday;
            btnThu5.Tag = DayOfWeek.Thursday;
            btnThu6.Tag = DayOfWeek.Friday;
            btnThu7.Tag = DayOfWeek.Saturday;
            btnChuNhat.Tag = DayOfWeek.Sunday;
        }

        // Hàm phụ trợ tô màu nút
        private void HighlightSelectedDays()
        {
            Button[] buttons = { btnThu2, btnThu3, btnThu4, btnThu5, btnThu6, btnThu7, btnChuNhat };
            foreach (var btn in buttons)
            {
                DayOfWeek d = (DayOfWeek)btn.Tag;
                if (selectedWeekdays.Contains(d))
                {
                    btn.BackColor = Color.DodgerBlue;
                    btn.ForeColor = Color.White;
                }
                else
                {
                    btn.BackColor = SystemColors.Control;
                    btn.ForeColor = Color.Black;
                }
            }
        }

        // Hàm phụ trợ map thứ
        private DayOfWeek ConvertIntToDayOfWeek(int thuDB)
        {
            if (thuDB == 8) return DayOfWeek.Sunday;
            return (DayOfWeek)(thuDB - 1);
        }

        // Hàm ktra logic khóa form
        private void ApplyBusinessRules()
        {
            bool hasStudents = _editingLH.SiSoHienTai > 0;

            // Logic cũ: Chỉ check ngày bắt đầu -> Lớp đã kết thúc (Now > End) cũng thỏa mãn Now > Start
            // Nên nó đã rơi vào case isOngoing rồi.
            bool isStarted = DateTime.Now >= _editingLH.NgayBatDau;
            bool isFinished = DateTime.Now > _editingLH.NgayKetThuc;

            // RULE: Luôn khóa Khóa Học và Ngày Khai Giảng
            cboKhoaHoc.Enabled = false;
            dtpNgayKhaiGiang.Enabled = false;

            // CASE 1: ĐÃ KẾT THÚC HOẶC ĐANG DIỄN RA
            if (isStarted)
            {
                // Khóa lịch học
                LockScheduleControls();

                // Khóa sỉ số
                txtSiSoToiDa.Enabled = false;

                // Nếu ĐÃ KẾT THÚC -> Khóa luôn cả Giáo viên
                if (isFinished)
                {
                    cboGiaoVienPhuTrach.Enabled = false;
                }
                else
                {
                    // Đang học thì cho đổi GV chủ nhiệm (nếu muốn)
                    // cboGiaoVienPhuTrach.Enabled = false; // Hoặc false tùy bạn chọn ở câu trước
                }

                // Ngày kết thúc vẫn cho mở để gia hạn lớp (Business Rule của bạn)
                dtpNgayKetThuc.Enabled = true;
            }
            // CASE 2: Chưa diễn ra nhưng có học viên (Khóa lịch, mở sỉ số)
            else if (hasStudents)
            {
                cboGiaoVienPhuTrach.Enabled = true;

                txtSiSoToiDa.Enabled = true;

                dtpNgayKetThuc.Enabled = true;

                LockScheduleControls();
            }
            // CASE 3: Lớp trống (Mở hết - Trừ khóa học)
            else
            {
                // Mở hết toàn bộ để sửa lại từ đầu
                cboGiaoVienPhuTrach.Enabled = true;
                txtSiSoToiDa.Enabled = true;

                // Mở lại phần lịch
                cboSoBuoiTrongTuan.Enabled = true;
                cboTimeStart.Enabled = true;

                dtpNgayBatDau.Enabled = true;
                dtpNgayKetThuc.Enabled = true;

                UnlockDayButtons();
            }
        }

        private void LockScheduleControls()
        {
            cboSoBuoiTrongTuan.Enabled = false;
            cboTimeStart.Enabled = false;
            cboTimeEnd.Enabled = false;

            dtpNgayBatDau.Enabled = false;

            Button[] buttons = { btnThu2, btnThu3, btnThu4, btnThu5, btnThu6, btnThu7, btnChuNhat };
            foreach (var btn in buttons) btn.Enabled = false;
        }

        private void UnlockDayButtons()
        {
            // Gọi lại hàm UpdateThuButtonsState() để tính toán xem nút nào nên khóa
            UpdateThuButtonsState();
        }

        // ====== KIỂM TRA ĐỊNH DẠNG =====
        private bool IsVietnameseChar(char c)
        {
            string accented = "ăâđêôơưáàảãạấầẩẫậắằẳẵặéèẻẽẹếềểễệíìỉĩịóòỏõọốồổỗộớờởỡợúùủũụứừửữựýỳỷỹỵ";
            return accented.Contains(char.ToLower(c));
        }

        private void txtSiSoToiDa_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void cboKhoaHoc_MouseDown(object sender, MouseEventArgs e)
        {
            ComboBox cbo = sender as ComboBox;
            if (cbo != null)
                cbo.DroppedDown = true;
        }

        private void dtpNgayKhaiGiang_MouseDown(object sender, MouseEventArgs e)
        {

        }

        private void dtpNgayBatDau_MouseDown(object sender, MouseEventArgs e)
        {

        }

        private void dtpNgayKetThuc_MouseDown(object sender, MouseEventArgs e)
        {

        }

        private void cboTimeStart_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cboTimeStart.Text))
                return;

            if (!TimeSpan.TryParse(cboTimeStart.Text, out TimeSpan start))
                return;

            TimeSpan end = start.Add(TimeSpan.FromMinutes(90));
            cboTimeEnd.Text = end.ToString(@"hh\:mm");

            LoadGiaoVienRanh();
            btnReset.Enabled = true;
        }

        private HashSet<DayOfWeek> _selectedDays = new HashSet<DayOfWeek>();
        private const int MIN_SESSIONS_PER_WEEK = 1;
        private const int MAX_SESSIONS_PER_WEEK = 4;

        private void ToggleDay(DayOfWeek day, Button btn)
        {
            if (_selectedDays.Contains(day))
            {
                _selectedDays.Remove(day);
                btn.BackColor = Color.White;
                btn.ForeColor = Color.Black;
            }
            else
            {
                if (_selectedDays.Count >= 3)
                {
                    MessageBox.Show("Tối đa 3 buổi/tuần");
                    return;
                }
                _selectedDays.Add(day);
                btn.BackColor = Color.DodgerBlue;
                btn.ForeColor = Color.White;
            }

            // Cập nhật số buổi/tuần
            cboSoBuoiTrongTuan.Items.Clear();
            if (_selectedDays.Count > 0)
            {
                cboSoBuoiTrongTuan.Items.Add(_selectedDays.Count);
                cboSoBuoiTrongTuan.SelectedIndex = 0;
            }
            else
            {
                cboSoBuoiTrongTuan.SelectedIndex = -1;
            }

            LoadGiaoVienRanh();
        }

        // Tính buổi cuối
        // startDate: Ngày bắt đầu, sessionsNeeded: tổng số buổi (ví dụ 20)
        private DateTime GetMinEndDate()
        {
            // Nếu chưa có dữ liệu thì trả về ngày bắt đầu + 7 ngày
            if (dtpNgayBatDau.CustomFormat == " " ||
                cboSoBuoiTrongTuan.SelectedItem == null ||
                selectedWeekdays.Count == 0)
            {
                return dtpNgayBatDau.Value.AddDays(7);
            }

            DateTime start = dtpNgayBatDau.Value;
            int maxSessions = int.Parse(cboSoBuoiTrongTuan.SelectedItem.ToString());

            // Chuyển đổi Enum sang int. Nếu là Sunday (0) thì đổi thành 7 để tính toán đúng thứ tự
            List<int> sortedDays = selectedWeekdays
                                    .Select(d => d == DayOfWeek.Sunday ? 7 : (int)d)
                                    .OrderBy(x => x)
                                    .ToList();

            // Nếu số thứ < số buổi → chưa compute được → +7 ngày
            if (sortedDays.Count < maxSessions)
                return start.AddDays(7);

            // SQL Sunday = 7, C# Sunday = 0
            int weekdayStart = (int)start.DayOfWeek;
            if (weekdayStart == 0) weekdayStart = 7;

            int sessionsThisWeek = sortedDays.Count(d => d >= weekdayStart);

            if (sessionsThisWeek == maxSessions)
            {
                int lastDay = sortedDays.Last();
                int diff = lastDay - weekdayStart;
                return start.AddDays(diff);
            }
            else
            {
                int nextWeekFirst = sortedDays.First();
                int diff = (7 - weekdayStart) + nextWeekFirst;
                return start.AddDays(diff);
            }
        }

        private void cboSoBuoiTrongTuan_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboSoBuoiTrongTuan.SelectedItem == null)
                return;

            if (selectedWeekdays.Count > 0)
                dtpNgayKetThuc.MinDate = GetMinEndDate();

            CheckDirty();
        }

        private void dtp_CloseUp(object sender, EventArgs e)
        {
            DateTimePicker dtp = sender as DateTimePicker;
            if (dtp.CustomFormat == " ")
            {
                // Ép hiển thị lại ngày
                dtp.Format = DateTimePickerFormat.Custom;
                dtp.CustomFormat = "dd/MM/yyyy";

                // Gọi thủ công sự kiện ValueChanged để kích hoạt logic mở khóa các ô tiếp theo
                if (dtp == dtpNgayKhaiGiang) dtpNgayKhaiGiang_ValueChanged(sender, e);
                if (dtp == dtpNgayBatDau) dtpNgayBatDau_ValueChanged(sender, e);
                if (dtp == dtpNgayKetThuc) dtpNgayKetThuc_ValueChanged(sender, e);
            }
        }
    }
}