using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BLL;
using DAL;
using DTO;
using TechCenter_main.Utils;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace TechCenter_main.UserControls.DangKy_ThanhToanUC
{
    public partial class UC_DanhSachDangKy : UserControl
    {
        private readonly BLL_DangKyLop bllDKL = new BLL_DangKyLop();

        private List<DTO_DangKy> allDangKy = new List<DTO_DangKy>();

        private PaginationHelper pager;

        private System.Windows.Forms.Timer searchTimer = new System.Windows.Forms.Timer();

        // Phân trang
        private const int DEFAULT_PAGE_SIZE = 10;
        private int _currentPage = 1;
        private int _pageSize = DEFAULT_PAGE_SIZE;

        public UC_DanhSachDangKy()
        {
            InitializeComponent();

            dgvDangKy.AutoGenerateColumns = false;

            pager = new PaginationHelper(lblPagingInfo, btnTrangDau, btnTrangTruoc, btnTrangSau, btnTrangCuoi, DEFAULT_PAGE_SIZE);

            searchTimer.Interval = 300; // 0.3 giây
            searchTimer.Tick += (s, e) =>
            {
                searchTimer.Stop();
                ApplyFilter(); // Gọi hàm lọc sau khi dừng gõ
            };

            btnTrangDau.Click += btnPaging_Click;
            btnTrangTruoc.Click += btnPaging_Click;
            btnTrangSau.Click += btnPaging_Click;
            btnTrangCuoi.Click += btnPaging_Click;

            SetupDataGridView();
        }

        private async void UC_DanhSachDangKy_Load(object sender, EventArgs e)
        {
            LoadComboBoxFilters();

            dgvDangKy.Dock = DockStyle.None;
            dgvDangKy.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvDangKy.Left = 30;
            dgvDangKy.Top = 20;
            dgvDangKy.Width = this.Width - 60;
            dgvDangKy.Height = this.Height - 10;

            isFiltering = true;
            allDangKy = bllDKL.GetAllDangKy();
            ApplyFilter();

            this.BeginInvoke(new Action(() =>
            {
                this.ActiveControl = null;
            }));
        }

        private void SetupDataGridView()
        {
            if (dgvDangKy.Columns.Count > 0)
            {
                dgvDangKy.Columns.Clear();
            }

            dgvDangKy.ReadOnly = true;
            dgvDangKy.ClipboardCopyMode = DataGridViewClipboardCopyMode.EnableWithoutHeaderText;

            dgvDangKy.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDangKy.RowHeadersVisible = false;
            dgvDangKy.BackgroundColor = Color.White;
            dgvDangKy.GridColor = Color.FromArgb(240, 242, 245);
            dgvDangKy.AdvancedCellBorderStyle.All = DataGridViewAdvancedCellBorderStyle.None;
            dgvDangKy.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            dgvDangKy.AdvancedCellBorderStyle.Left = DataGridViewAdvancedCellBorderStyle.None;
            dgvDangKy.AdvancedCellBorderStyle.Right = DataGridViewAdvancedCellBorderStyle.None;
            dgvDangKy.AdvancedCellBorderStyle.Top = DataGridViewAdvancedCellBorderStyle.None;
            dgvDangKy.AdvancedCellBorderStyle.Bottom = DataGridViewAdvancedCellBorderStyle.Single;

            dgvDangKy.AutoGenerateColumns = false;
            dgvDangKy.EnableHeadersVisualStyles = false;
            dgvDangKy.BorderStyle = BorderStyle.None;
            dgvDangKy.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDangKy.MultiSelect = false;

            // Header style
            dgvDangKy.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(245, 247, 250);
            dgvDangKy.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(60, 60, 60);
            dgvDangKy.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(245, 247, 250);
            dgvDangKy.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 10, FontStyle.Bold);
            dgvDangKy.ColumnHeadersHeight = 45;
            dgvDangKy.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvDangKy.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            // Row style
            dgvDangKy.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dgvDangKy.DefaultCellStyle.ForeColor = Color.FromArgb(40, 40, 40);
            dgvDangKy.DefaultCellStyle.SelectionBackColor = Color.FromArgb(210, 230, 255);
            dgvDangKy.DefaultCellStyle.SelectionForeColor = Color.FromArgb(40, 40, 40); // Để trùng màu nền Row để tô lại chữ các Col
            dgvDangKy.RowTemplate.Height = 100;
            dgvDangKy.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 250, 250);

            dgvDangKy.CellMouseEnter += (s, e) =>
            {
                if (e.RowIndex >= 0)
                    dgvDangKy.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(235, 245, 255);
            };

            dgvDangKy.CellMouseLeave += (s, e) =>
            {
                if (e.RowIndex >= 0)
                    dgvDangKy.Rows[e.RowIndex].DefaultCellStyle.BackColor =
                        e.RowIndex % 2 == 0 ? Color.White : Color.FromArgb(250, 250, 250);
            };

            // ==== STT ====
            dgvDangKy.Columns.Add(new DataGridViewTextBoxColumn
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

            // ==== ID Lớp ====
            dgvDangKy.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Id_LopHoc",
                HeaderText = "Mã lớp học",
                Width = 120,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });

            // ==== Họ tên ====
            dgvDangKy.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "HoTenHV",
                HeaderText = "Họ và tên",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });

            // ==== Email ====
            dgvDangKy.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Email",
                HeaderText = "Email",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });

            // ==== Tên khóa học ====
            dgvDangKy.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TenKhoaHoc",
                HeaderText = "Tên khóa học",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });

            // ==== Ngày đăng ký ====
            dgvDangKy.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "NgayDangKy",
                HeaderText = "Ngày đăng ký",
                Width = 170,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "dd/MM/yyyy",
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });

            // ==== Số tiền giảm ====
            dgvDangKy.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "SoTienGiam",
                HeaderText = "Giảm",
                Width = 150,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "N0",
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });

            // ==== Tổng tiền ====
            dgvDangKy.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TongTien",
                HeaderText = "Tổng",
                Width = 160,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "N0",
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });

            //// ==== Sửa ====
            //dgvDangKy.Columns.Add(new DataGridViewButtonColumn
            //{
            //    Name = "btnEdit",
            //    Text = "Sửa",
            //    UseColumnTextForButtonValue = true,
            //    Width = 70
            //});

            //// ==== Hủy ====
            //dgvDangKy.Columns.Add(new DataGridViewButtonColumn
            //{
            //    Name = "btnCancel",
            //    Text = "Hủy",
            //    UseColumnTextForButtonValue = true,
            //    Width = 70
            //});

            // ===== Căn giữa header sau khi add đủ cột =====
            foreach (DataGridViewColumn col in dgvDangKy.Columns)
            {
                //col.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            dgvDangKy.DataBindingComplete += dgvDangKy_DataBindingComplete;
        }

        private void dgvDangKy_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            int baseIndex = (pager.CurrentPage - 1) * pager.PageSize;

            for (int i = 0; i < dgvDangKy.Rows.Count; i++)
            {
                dgvDangKy.Rows[i].Cells["STT"].Value = baseIndex + i + 1;
            }
        }

        private async Task LoadDangKy()
        {
            var result = bllDKL.GetDangKyByPage(pager.CurrentPage, pager.PageSize);

            dgvDangKy.DataSource = result.List;

            pager.Update(result.TotalRecords);

            RenderPaginationNumbers();
        }

        private void addUC(UserControl uc)
        {
            uc.Dock = DockStyle.Fill;
            tblContentMain.Controls.Clear();
            tblContentMain.Controls.Add(uc);
            uc.BringToFront();
        }

        // Định nghĩa delegate và event
        public event EventHandler OnDangKyMoiClicked;
        private void btnDangKy_Click(object sender, EventArgs e)
        {
            OnDangKyMoiClicked?.Invoke(this, EventArgs.Empty);
        }

        private async void dgvDangKy_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void LoadComboBoxFilters()
        {
            // PageSize
            cboPageSize.Items.Clear();
            cboPageSize.Items.AddRange(new object[] { 10, 20, 50 });
            cboPageSize.SelectedItem = DEFAULT_PAGE_SIZE;
            cboPageSize.SelectedIndexChanged += cboPageSize_SelectedIndexChanged;

            // Setup cho cboFilterNgayDangKy
            cboFilterNgayDangKy.Items.AddRange(new object[]
            {
                "Tất cả",
                "Hôm nay",
                "Hôm qua",
                "Tuần này",
                "Tháng này",
                "3 tháng gần đây",
                "6 tháng gần đây",
                "Năm nay",
                "Năm trước"
            });
            cboFilterNgayDangKy.SelectedIndex = 3; // Mặc định = Tuần này
            cboFilterNgayDangKy.SelectedIndexChanged += (s, e) => ApplyFilter();

            // ===== Lọc theo Khóa học =====
            cboFilterTenKhoaHoc.Items.Clear();
            cboFilterTenKhoaHoc.Items.Add("Tất cả");

            // Lấy list khóa học
            BLL_KhoaHoc bllKH = new BLL_KhoaHoc();
            var listKH = bllKH.GetAllKhoaHoc();

            foreach (var kh in listKH)
                cboFilterTenKhoaHoc.Items.Add(kh.TenKhoaHoc);

            cboFilterTenKhoaHoc.SelectedIndex = 0;
            cboFilterTenKhoaHoc.SelectedIndexChanged += (s, e) => ApplyFilter();

            // ===== Search Email =====
            txtSearchEmail.TextChanged += (s, e) =>
            {
                searchTimer.Stop();
                searchTimer.Start();
            };
        }

        private void InitFilterNgayDangKy()
        {
            cboFilterNgayDangKy.SelectedIndexChanged -= cboFilterNgayDangKy_SelectedIndexChanged;

            cboFilterNgayDangKy.Items.Clear();
            cboFilterNgayDangKy.Items.AddRange(new object[]
            {"Tất cả", "Hôm nay", "Hôm qua", "Tuần này", "Tháng này"});

            cboFilterNgayDangKy.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFilterNgayDangKy.SelectedIndex = 3; // Tuần này

            // Tránh bị highlight xanh
            this.BeginInvoke(new Action(() => this.ActiveControl = txtSearchEmail));

            cboFilterNgayDangKy.SelectedIndexChanged += cboFilterNgayDangKy_SelectedIndexChanged;
        }

        private void cboFilterNgayDangKy_MouseDown(object sender, MouseEventArgs e)
        {
            cboFilterNgayDangKy.DroppedDown = true;
        }

        private void cboFilterNgayDangKy_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilter();
        }

        private bool isFiltering = false;
        private void ApplyFilter()
        {
            string keyword = txtSearchEmail.Text.Trim().ToLower();
            string selectedKhoaHoc = cboFilterTenKhoaHoc.SelectedItem?.ToString();
            string filterDate = cboFilterNgayDangKy.SelectedItem?.ToString();
            DateTime? fromDate = null;
            DateTime? toDate = null;

            bool isFilteringDate = filterDate != "Tất cả";
            bool isFilteringKeyword = !string.IsNullOrWhiteSpace(keyword);
            bool isFilteringCourse = selectedKhoaHoc != "Tất cả";

            bool isEmpty = !isFilteringDate && !isFilteringKeyword && !isFilteringCourse;

            // Reset về paging nếu không lọc gì
            if (isEmpty)
            {
                isFiltering = false;
                _ = LoadDangKy();
                return;
            }

            // Lần đầu lọc -> load full list từ DB
            if (!isFiltering)
            {
                isFiltering = true;
                allDangKy = bllDKL.GetAllDangKy();  // lấy toàn bộ để lọc client
            }

            // Rule lọc ngày
            switch (filterDate)
            {
                case "Hôm nay":
                    fromDate = DateTime.Today;
                    toDate = DateTime.Today;
                    break;

                case "Hôm qua":
                    fromDate = DateTime.Today.AddDays(-1);
                    toDate = DateTime.Today.AddDays(-1);
                    break;

                case "Tuần này":
                    int week = (int)DateTime.Today.DayOfWeek;
                    if (week == 0) week = 7; // Chủ nhật
                    fromDate = DateTime.Today.AddDays(-(week - 1));
                    toDate = DateTime.Today;
                    break;

                case "Tháng này":
                    fromDate = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
                    toDate = DateTime.Today;
                    break;

                case "3 tháng gần đây":
                    fromDate = DateTime.Today.AddMonths(-3);
                    toDate = DateTime.Today;
                    break;

                case "6 tháng gần đây":
                    fromDate = DateTime.Today.AddMonths(-6);
                    toDate = DateTime.Today;
                    break;

                case "Năm nay":
                    fromDate = new DateTime(DateTime.Today.Year, 1, 1);
                    toDate = DateTime.Today;
                    break;

                case "Năm trước":
                    fromDate = new DateTime(DateTime.Today.Year - 1, 1, 1);
                    toDate = new DateTime(DateTime.Today.Year - 1, 12, 31);
                    break;

                default:
                    // Tất cả
                    fromDate = null;
                    toDate = null;
                    break;
            }

            var filtered = allDangKy.Where(dk =>
                // Lọc email
                (string.IsNullOrWhiteSpace(keyword)
                    || (dk.Email ?? "").ToLower().Contains(keyword)
                )
                &&
                // Lọc tên khóa học
                (selectedKhoaHoc == "Tất cả"
                    || (dk.TenKhoaHoc ?? "") == selectedKhoaHoc
                )
                &&
                // Lọc theo ngày khai giảng
                (fromDate == null || dk.NgayDangKy.Date >= fromDate.Value)
                &&
                (toDate == null || dk.NgayDangKy.Date <= toDate.Value)

            ).OrderByDescending(dk => dk.NgayDangKy).ToList();

            pager.Update(filtered.Count);

            if (pager.CurrentPage > pager.GetTotalPages())
                pager.SetPage(1);

            RenderPaginationNumbers();

            var pageData = filtered
                .Skip((pager.CurrentPage - 1) * pager.PageSize)
                .Take(pager.PageSize)
                .ToList();

            dgvDangKy.DataSource = pageData;
        }

        // ===== PHÂN TRANG =====
        private async void cboPageSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (int.TryParse(cboPageSize.SelectedItem.ToString(), out int size))
            {
                pager.SetPageSize(size);
                await LoadDangKy();
            }
        }

        private async void btnPaging_Click(object sender, EventArgs e)
        {
            var btn = (Button)sender;

            if (btn == btnTrangDau) pager.GoToFirst();
            else if (btn == btnTrangTruoc) pager.GoToPrev();
            else if (btn == btnTrangSau) pager.GoToNext();
            else if (btn == btnTrangCuoi) pager.GoToLast();

            if (isFiltering)
            {
                // Lấy lại filtered list
                string keyword = txtSearchEmail.Text.Trim().ToLower();
                string selectedGioiTinh = cboFilterTenKhoaHoc.SelectedItem?.ToString();

                var filtered = allDangKy.Where(hv =>
                    (string.IsNullOrEmpty(keyword)
                    || (hv.HoTenHV ?? "").ToLower().Contains(keyword)
                    || (hv.Email ?? "").ToLower().Contains(keyword))
                ).ToList();

                int skip = (pager.CurrentPage - 1) * pager.PageSize;
                var pageData = filtered.Skip(skip).Take(pager.PageSize).ToList();

                dgvDangKy.DataSource = pageData;
                RenderPaginationNumbers();
                return;
            }

            // Không lọc thì chạy DB
            await LoadDangKy();

            RenderPaginationNumbers();
        }

        private void RenderPaginationNumbers()
        {
            fblPagingNumbers.Controls.Clear();

            int totalPages = pager.GetTotalPages();
            int current = pager.CurrentPage;

            // Giới hạn số nút hiển thị tối đa
            int maxButtons = 5;

            // Tính khoảng hiển thị
            int start = Math.Max(1, current - 2);
            int end = Math.Min(totalPages, start + maxButtons - 1);

            // Nếu gần cuối thì hiển thị ngược lại
            if (end - start < maxButtons)
                start = Math.Max(1, end - maxButtons + 1);

            for (int i = start; i <= end; i++)
            {
                Button btn = new Button();
                btn.Text = i.ToString();
                btn.Width = 40;
                btn.Height = 30;
                btn.Margin = new Padding(2);

                btn.BackColor = (i == current) ? Color.FromArgb(30, 144, 255) : Color.White;

                btn.ForeColor = (i == current) ? Color.White : Color.Black;

                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 1;

                btn.Tag = i; // Lưu số trang

                btn.Click += (s, e) =>
                {
                    int page = (int)((Button)s).Tag;
                    pager.SetPage(page);

                    if (isFiltering)
                        ApplyFilter();
                    else
                        _ = LoadDangKy();

                    RenderPaginationNumbers(); // Cập nhật lại số trang
                };

                fblPagingNumbers.Controls.Add(btn);
            }
        }
    }
}
