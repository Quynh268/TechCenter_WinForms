using DAL;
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
using TechCenter_main.Services;
using TechCenter_main.Utils;
using System.Globalization;
using System.Drawing.Printing;

namespace TechCenter_main.UserControls.KhoaHocUC
{
    public partial class UC_KhoaHoc : UserControl
    {
        private BLL_KhoaHoc bllKH = new BLL_KhoaHoc();
        private BLL_CapDoKhoaHoc bllCapDo = new BLL_CapDoKhoaHoc();

        private List<DTO_KhoaHoc> allKhoaHoc = new List<DTO_KhoaHoc>();

        private List<DTO_KhoaHoc> filteredList = new List<DTO_KhoaHoc>();

        private PaginationHelper pager;

        private bool allLoaded = false;

        private System.Windows.Forms.Timer searchTimer = new System.Windows.Forms.Timer();

        // Phân trang
        private const int DEFAULT_PAGE_SIZE = 10;
        private int _currentPage = 1;
        private int _pageSize = DEFAULT_PAGE_SIZE;

        public UC_KhoaHoc()
        {
            InitializeComponent();

            dgvKhoaHoc.AutoGenerateColumns = false;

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

        private async void UC_KhoaHoc_Load(object sender, EventArgs e)
        {
            dgvKhoaHoc.AutoGenerateColumns = false;

            LoadComboBoxFilters();

            dgvKhoaHoc.Dock = DockStyle.None;
            dgvKhoaHoc.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvKhoaHoc.Left = 30;
            dgvKhoaHoc.Top = 20;
            dgvKhoaHoc.Width = this.Width - 60;
            dgvKhoaHoc.Height = this.Height - 10;

            await LoadKhoaHoc();
        }

        private void dgvKhoaHoc_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            int baseIndex = (pager.CurrentPage - 1) * pager.PageSize;

            for (int i = 0; i < dgvKhoaHoc.Rows.Count; i++)
            {
                dgvKhoaHoc.Rows[i].Cells["STT"].Value = baseIndex + i + 1;
            }
        }

        public async Task RefreshDataAsync()
        {
            await LoadKhoaHoc();
        }

        private async Task LoadKhoaHoc()
        {
            // Đảm bảo đang ở chế độ phân trang bình thường
            isFiltering = false;

            var result = bllKH.GetKhoaHocByPage(pager.CurrentPage, pager.PageSize);

            // Xử lý mô tả + gán placeholder ảnh trước khi bind
            foreach (var kh in result.List)
            {
                kh.MoTaKH = StringHelper.StripHtml(kh.MoTaKH);
                kh.LoadedImage = Properties.Resources.placeholder;
            }

            dgvKhoaHoc.DataSource = result.List;

            // Cập nhật phân trang
            pager.Update(result.TotalRecords);

            // Load ảnh thật (từ URL) nền
            await LoadAnhAsync(result.List);

            RenderPaginationNumbers();
        }

        // Sử dụng 1 phương thức LoadAnhAsync duy nhất
        private async Task LoadAnhAsync(List<DTO_KhoaHoc> list)
        {
            // chạy tải ảnh đồng thời nhưng an toàn (luồng nền)
            var tasks = list.Select(kh => Task.Run(() =>
            {
                Image img;
                if (!string.IsNullOrWhiteSpace(kh.AnhDaiDien))
                    img = CloudStorageService.LoadImageFromUrl(kh.AnhDaiDien);
                else
                    img = Properties.Resources.placeholder;

                kh.LoadedImage = img;

                // Cập nhật UI: tìm row có DataBoundItem == kh
                this.BeginInvoke((Action)(() =>
                {
                    foreach (DataGridViewRow row in dgvKhoaHoc.Rows)
                    {
                        if (row.DataBoundItem == kh)
                        {
                            if (dgvKhoaHoc.Columns.Contains("AnhDaiDien"))
                                row.Cells["AnhDaiDien"].Value = img;
                            break;
                        }
                    }
                }));
            })).ToArray();

            await Task.WhenAll(tasks);
        }

        private void LoadComboBoxFilters()
        {
            var loaiList = new BLL_LoaiKyNang().GetAllLoaiKyNang();
            cboSearchLoaiKyNang.Items.Clear();
            cboSearchLoaiKyNang.Items.Add("Tất cả");
            cboSearchLoaiKyNang.Items.AddRange(loaiList.Select(l => l.TenLoaiKyNang).ToArray());

            var capDoList = new BLL_CapDoKhoaHoc().GetAllCapDo();
            cboSearchCapDo.Items.Clear();
            cboSearchCapDo.Items.Add("Tất cả");
            cboSearchCapDo.Items.AddRange(capDoList.Select(c => c.TenCapDo).ToArray());

            // Khởi tạo ComboBox PageSize
            cboPageSize.Items.Clear();
            cboPageSize.Items.AddRange(new object[] { 10, 20, 50 }); // Các lựa chọn kích thước trang

            // Đặt giá trị mặc định là 10 (khớp với DEFAULT_PAGE_SIZE)
            cboPageSize.SelectedItem = DEFAULT_PAGE_SIZE;

            // Gắn sự kiện thay đổi lựa chọn
            cboPageSize.SelectedIndexChanged += cboPageSize_SelectedIndexChanged;

            cboSearchLoaiKyNang.SelectedIndex = 0;
            cboSearchCapDo.SelectedIndex = 0;
        }

        private void SetupDataGridView()
        {
            if (dgvKhoaHoc.Columns.Count > 0)
            {
                dgvKhoaHoc.Columns.Clear();
            }

            dgvKhoaHoc.ReadOnly = true;
            dgvKhoaHoc.ClipboardCopyMode = DataGridViewClipboardCopyMode.EnableWithoutHeaderText;

            // Chặn mở rộng cột/hàng thủ công
            //dgvKhoaHoc.AllowUserToResizeRows = false;
            //dgvKhoaHoc.AllowUserToResizeColumns = false;

            dgvKhoaHoc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKhoaHoc.RowHeadersVisible = false;
            dgvKhoaHoc.BackgroundColor = Color.White;
            dgvKhoaHoc.GridColor = Color.FromArgb(240, 242, 245);
            dgvKhoaHoc.AdvancedCellBorderStyle.All = DataGridViewAdvancedCellBorderStyle.None;
            dgvKhoaHoc.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            dgvKhoaHoc.AdvancedCellBorderStyle.Left = DataGridViewAdvancedCellBorderStyle.None;
            dgvKhoaHoc.AdvancedCellBorderStyle.Right = DataGridViewAdvancedCellBorderStyle.None;
            dgvKhoaHoc.AdvancedCellBorderStyle.Top = DataGridViewAdvancedCellBorderStyle.None;
            dgvKhoaHoc.AdvancedCellBorderStyle.Bottom = DataGridViewAdvancedCellBorderStyle.Single;

            dgvKhoaHoc.AutoGenerateColumns = false;
            dgvKhoaHoc.EnableHeadersVisualStyles = false;
            dgvKhoaHoc.BorderStyle = BorderStyle.None;
            dgvKhoaHoc.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKhoaHoc.MultiSelect = false;

            // Header style
            dgvKhoaHoc.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(245, 247, 250);
            dgvKhoaHoc.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(60, 60, 60);
            dgvKhoaHoc.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(245, 247, 250);
            dgvKhoaHoc.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 10, FontStyle.Bold);
            dgvKhoaHoc.ColumnHeadersHeight = 45;
            dgvKhoaHoc.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvKhoaHoc.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            // Row style
            dgvKhoaHoc.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dgvKhoaHoc.DefaultCellStyle.ForeColor = Color.FromArgb(40, 40, 40);
            dgvKhoaHoc.DefaultCellStyle.SelectionBackColor = Color.FromArgb(210, 230, 255);
            dgvKhoaHoc.DefaultCellStyle.SelectionForeColor = Color.FromArgb(40, 40, 40); // Để trùng màu nền Row để tô lại chữ các Col
            dgvKhoaHoc.RowTemplate.Height = 100;
            dgvKhoaHoc.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 250, 250);

            dgvKhoaHoc.CellMouseEnter += (s, e) =>
            {
                if (e.RowIndex >= 0)
                    dgvKhoaHoc.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(235, 245, 255);
            };

            dgvKhoaHoc.CellMouseLeave += (s, e) =>
            {
                if (e.RowIndex >= 0)
                    dgvKhoaHoc.Rows[e.RowIndex].DefaultCellStyle.BackColor =
                        e.RowIndex % 2 == 0 ? Color.White : Color.FromArgb(250, 250, 250);
            };

            var colStt = new DataGridViewTextBoxColumn()
            {
                Name = "STT",
                HeaderText = "#",
                Width = 50,
                ReadOnly = true,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                SortMode = DataGridViewColumnSortMode.NotSortable
            };
            dgvKhoaHoc.Columns.Add(colStt);


            // ==== ID KHÓA HỌC (ẩn) ====
            dgvKhoaHoc.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "Id_KhoaHoc",
                Name = "Id_KhoaHoc",
                Visible = false
            });

            // ==== CỘT ẢNH ====
            var imgCol = new DataGridViewImageColumn()
            {
                HeaderText = "Ảnh nền",
                Name = "AnhDaiDien",
                Width = 120,
                DataPropertyName = "LoadedImage", // Field không tồn tại trong DTO
                ImageLayout = DataGridViewImageCellLayout.Zoom,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                ValueType = typeof(Image)
            };
            dgvKhoaHoc.Columns.Add(imgCol);

            // Cột ẩn, lưu lại URL ảnh để tiện load lại khi sửa
            var imgPathCol = new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "AnhDaiDien", // Liên kết field trong DTO
                HeaderText = "URL ảnh",
                Name = "IMG_PATH",
                Visible = false
            };
            dgvKhoaHoc.Columns.Add(imgPathCol);

            // ==== TÊN KHÓA HỌC ====
            dgvKhoaHoc.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "TenKhoaHoc",
                Name = "TenKhoaHoc",
                HeaderText = "Tên khóa học",
                Width = 210
            });

            // ==== MÔ TẢ KHÓA HỌC ====
            dgvKhoaHoc.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "MoTaKH",
                Name = "MoTaKH",
                HeaderText = "Mô tả khóa học",
                Width = 250
            });

            // ==== HỌC PHÍ ====
            dgvKhoaHoc.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "HocPhi",
                Name = "HocPhi",
                HeaderText = "Học phí",
                Width = 150,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "N0",
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });

            // ==== LOẠI KỸ NĂNG ====
            dgvKhoaHoc.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "TenLoaiKyNang",
                Name = "TenLoaiKyNang",
                HeaderText = "Kỹ năng",
                Width = 140,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "N0",
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });

            // ==== CẤP ĐỘ ====
            dgvKhoaHoc.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "TenCapDo",
                Name = "TenCapDo",
                HeaderText = "Cấp độ",
                Width = 130,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "N0",
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });
            // Cột ẩn lưu màu
            dgvKhoaHoc.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "MauSacCapDo", // Liên kết với thuộc tính mới trong DTO
                Name = "MauSac",
                Visible = false
            });

            // ==== ĐÁNH GIÁ ====
            dgvKhoaHoc.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "DiemDanhGia",
                Name = "DiemDanhGia",
                HeaderText = "Đánh giá",
                Width = 100,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "N0",
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });

            // ==== CỘT "SỬA" ====
            var btnEdit = new DataGridViewButtonColumn()
            {
                Name = "btnEdit",
                HeaderText = "",
                Text = "Sửa",
                UseColumnTextForButtonValue = true,
                Width = 60,
                FlatStyle = FlatStyle.Flat,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
            };
            btnEdit.DefaultCellStyle.ForeColor = Color.FromArgb(0, 102, 255);
            btnEdit.DefaultCellStyle.Font = new Font("Segoe UI", 9);
            btnEdit.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvKhoaHoc.Columns.Add(btnEdit);

            // ==== CỘT "XÓA" ====
            var btnDelete = new DataGridViewButtonColumn()
            {
                Name = "btnDelete",
                HeaderText = "",
                Text = "Xóa",
                UseColumnTextForButtonValue = true,
                Width = 60,
                FlatStyle = FlatStyle.Flat,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
            };
            btnDelete.DefaultCellStyle.ForeColor = Color.Red;
            btnDelete.DefaultCellStyle.Font = new Font("Segoe UI", 9);
            btnDelete.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvKhoaHoc.Columns.Add(btnDelete);

            dgvKhoaHoc.CellPainting += (s, e) =>
            {
                if (e.RowIndex >= 0 && (e.ColumnIndex == dgvKhoaHoc.Columns["btnEdit"].Index ||
                                        e.ColumnIndex == dgvKhoaHoc.Columns["btnDelete"].Index))
                {
                    //e.CellStyle.SelectionBackColor = Color.White;
                    e.CellStyle.SelectionForeColor = e.CellStyle.ForeColor;
                    dgvKhoaHoc.Cursor = Cursors.Hand;
                }
            };

            // ===== Căn giữa header sau khi add đủ cột =====
            foreach (DataGridViewColumn col in dgvKhoaHoc.Columns)
            {
                //col.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            //dgvKhoaHoc.CellFormatting -= dgvKhoaHoc_CellFormatting;
            dgvKhoaHoc.CellFormatting += dgvKhoaHoc_CellFormatting;

        }

        private void dgvKhoaHoc_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            var col = dgvKhoaHoc.Columns[e.ColumnIndex].Name;

            // HỌC PHÍ
            if (col == "HocPhi" && e.Value != null)
            {
                if (decimal.TryParse(e.Value.ToString(), out decimal hp))
                {
                    e.Value = StringHelper.ToCurrency(hp);
                    e.FormattingApplied = true;
                }
            }

            // CẤP ĐỘ — tô màu
            if (col == "TenCapDo" && e.RowIndex >= 0)
            {
                string mau = dgvKhoaHoc.Rows[e.RowIndex].Cells["MauSac"].Value?.ToString();

                if (!string.IsNullOrEmpty(mau))
                {
                    e.CellStyle.ForeColor = ColorFromDbName(mau);
                    e.FormattingApplied = true;
                }
            }

            if (col == "STT" && e.RowIndex >= 0)
            {
                int stt = (pager.CurrentPage - 1) * pager.PageSize + e.RowIndex + 1;
                e.Value = stt.ToString();
                e.FormattingApplied = true;
            }

        }


        // Hàm chuyển đổi màu từ field "MauSac" trong CAPDOKHOAHOC
        public static Color ColorFromDbName(string colorName)
        {
            if (string.IsNullOrEmpty(colorName))
                return Color.Black; // Mặc định đen nếu rỗng

            try
            {
                // Chuyển đổi chuỗi (ví dụ: "green") thành đối tượng Color
                return Color.FromName(colorName);
            }
            catch
            {
                // Nếu tên màu không hợp lệ (ví dụ: "maukhongtontai"), trả về màu đen
                return Color.Black;
            }
        }

        private void addUC(UserControl uc)
        {
            uc.Dock = DockStyle.Fill;
            tblContentMain.Controls.Clear();
            tblContentMain.Controls.Add(uc);
            uc.BringToFront();
        }

        // Định nghĩa delegate và event
        public event EventHandler OnThemKhoaHocClicked;
        private void btnAddKhoaHoc_Click(object sender, EventArgs e)
        {
            // Kích hoạt event (thay vì cố gắng truy cập this.Parent)
            OnThemKhoaHocClicked?.Invoke(this, EventArgs.Empty);
        }

        public event EventHandler<DTO_KhoaHoc> OnSuaKhoaHocClicked;

        private async void dgvKhoaHoc_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string col = dgvKhoaHoc.Columns[e.ColumnIndex].Name;

            // Lấy đúng DTO của dòng
            var dto = dgvKhoaHoc.Rows[e.RowIndex].DataBoundItem as DTO_KhoaHoc;
            if (dto == null)
            {
                MessageBox.Show("Không lấy được dữ liệu khóa học.");
                return;
            }

            int id = dto.Id_KhoaHoc;

            if (col == "btnEdit")
            {
                var kh = bllKH.GetKhoaHocById(id);
                if (kh == null)
                {
                    MessageBox.Show("Không tìm thấy khóa học!");
                    return;
                }

                OnSuaKhoaHocClicked?.Invoke(this, kh);
            }
            else if (col == "btnDelete")
            {
                if (MessageBox.Show($"Bạn có chắc muốn xóa \"{dto.TenKhoaHoc}\"?",
                    "Xóa", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    bool ok = new BLL_KhoaHoc().DeleteKhoaHoc(id);
                    if (ok)
                        await LoadKhoaHoc();
                    else
                        MessageBox.Show("Không thể xóa (có người đăng ký).");
                }
            }
        }

        private bool isFiltering = false;
        private async void ApplyFilter()
        {
            string keyword = txtSearchTenKhoaHoc.Text.Trim().ToLower();

            string selectedLoaiKyNang = cboSearchLoaiKyNang.SelectedItem?.ToString();
            if (string.IsNullOrWhiteSpace(selectedLoaiKyNang) || selectedLoaiKyNang == "Tất cả")
                selectedLoaiKyNang = null;

            string selectedCapDo = cboSearchCapDo.SelectedItem?.ToString();
            if (string.IsNullOrWhiteSpace(selectedCapDo) || selectedCapDo == "Tất cả")
                selectedCapDo = null;

            bool isEmpty = string.IsNullOrWhiteSpace(keyword) && selectedLoaiKyNang == null && selectedCapDo == null;

            // TRẢ VỀ TẤT CẢ
            if (isEmpty)
            {
                isFiltering = false;

                await LoadKhoaHoc();
                await LoadAnhAsync((List<DTO_KhoaHoc>)dgvKhoaHoc.DataSource);

                foreach (DataGridViewRow row in dgvKhoaHoc.Rows)
                {
                    var dto = row.DataBoundItem as DTO_KhoaHoc;
                    if (dto != null)
                        dto.MoTaKH = StringHelper.StripHtml(dto.MoTaKH);
                }

                dgvKhoaHoc.Refresh();
                return;
            }

            // LẦN ĐẦU LỌC
            if (!isFiltering)
            {
                isFiltering = true;

                if (!allLoaded)
                {
                    allKhoaHoc = bllKH.GetAllKhoaHoc();
                    allLoaded = true;
                }
            }

            // FILTER
            filteredList = allKhoaHoc.Where(kh =>
                (string.IsNullOrEmpty(keyword) || (kh.TenKhoaHoc ?? "").ToLower().Contains(keyword)) &&
                (selectedLoaiKyNang == null || (kh.TenLoaiKyNang ?? "") == selectedLoaiKyNang) &&
                (selectedCapDo == null || (kh.TenCapDo ?? "") == selectedCapDo)
            ).ToList();

            // Reset về trang đầu tiên
            pager.SetPage(1);

            // Cập nhật tổng bản ghi nếu lọc
            pager.Update(filteredList.Count);

            dgvKhoaHoc.DataSource = filteredList;

            foreach (var kh in filteredList)
                kh.MoTaKH = StringHelper.StripHtml(kh.MoTaKH);

            foreach (var kh in filteredList)
                kh.LoadedImage = Properties.Resources.placeholder;

            pager.Update(filteredList.Count);

            RenderPaginationNumbers();

            var pageData = filteredList
                .Skip((pager.CurrentPage - 1) * pager.PageSize)
                .Take(pager.PageSize)
                .ToList();

            dgvKhoaHoc.DataSource = pageData;

            await LoadAnhAsync(filteredList);

            dgvKhoaHoc.Refresh();
        }

        private void txtSearchTenKhoaHoc_TextChanged(object sender, EventArgs e)
        {
            pager.SetPage(1);
            searchTimer.Stop();
            searchTimer.Start();
        }

        private void cboSearchLoaiKyNang_SelectedIndexChanged(object sender, EventArgs e)
        {
            pager.SetPage(1);
            ApplyFilter();
        }

        private void cboSearchCapDo_SelectedIndexChanged(object sender, EventArgs e)
        {
            pager.SetPage(1);
            ApplyFilter();
        }

        // ===== PHÂN TRANG =====
        private async void cboPageSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (int.TryParse(cboPageSize.SelectedItem.ToString(), out int size))
            {
                pager.SetPageSize(size);
                await LoadKhoaHoc();
            }
        }

        private async void btnPaging_Click(object sender, EventArgs e)
        {
            var btn = (Button)sender;

            if (btn == btnTrangDau) pager.GoToFirst();
            else if (btn == btnTrangTruoc) pager.GoToPrev();
            else if (btn == btnTrangSau) pager.GoToNext();
            else if (btn == btnTrangCuoi) pager.GoToLast();

            // ====== PHÂN TRANG KHI ĐANG LỌC ======
            if (isFiltering)
            {
                string keyword = txtSearchTenKhoaHoc.Text.Trim().ToLower();

                string selectedLoaiKyNang = cboSearchLoaiKyNang.SelectedItem?.ToString();
                if (selectedLoaiKyNang == "Tất cả") selectedLoaiKyNang = null;

                string selectedCapDo = cboSearchCapDo.SelectedItem?.ToString();
                if (selectedCapDo == "Tất cả") selectedCapDo = null;

                // Lọc lại danh sách gốc allKhoaHoc
                var filtered = allKhoaHoc.Where(kh =>
                    (string.IsNullOrEmpty(keyword) || (kh.TenKhoaHoc ?? "").ToLower().Contains(keyword)) &&
                    (selectedLoaiKyNang == null || kh.TenLoaiKyNang == selectedLoaiKyNang) &&
                    (selectedCapDo == null || kh.TenCapDo == selectedCapDo)
                ).ToList();

                int skip = (pager.CurrentPage - 1) * pager.PageSize;

                var pageData = filtered
                    .Skip(skip)
                    .Take(pager.PageSize)
                    .ToList();

                dgvKhoaHoc.DataSource = pageData;
                RenderPaginationNumbers();
                await LoadAnhAsync(pageData);
                return;
            }

            // ====== KHÔNG LỌC -> PHÂN TRANG DB ======
            await LoadKhoaHoc();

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
                        _ = LoadKhoaHoc();

                    RenderPaginationNumbers(); // Cập nhật lại số trang
                };

                fblPagingNumbers.Controls.Add(btn);
            }
        }
    }
}
