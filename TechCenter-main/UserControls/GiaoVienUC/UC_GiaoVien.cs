using DAL;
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
using BLL;
using TechCenter_main.Utils;

namespace TechCenter_main.UserControls.GiaoVienUC
{
    public partial class UC_GiaoVien : UserControl
    {
        private readonly BLL_GiaoVien bllGV = new BLL_GiaoVien();

        private List<DTO_GiaoVien> allGiaoVien = new List<DTO_GiaoVien>();

        private PaginationHelper pager;

        private System.Windows.Forms.Timer searchTimer = new System.Windows.Forms.Timer();

        // Phân trang
        private const int DEFAULT_PAGE_SIZE = 10;
        private int _currentPage = 1;
        private int _pageSize = DEFAULT_PAGE_SIZE;

        public UC_GiaoVien()
        {
            InitializeComponent();

            dgvGiaoVien.AutoGenerateColumns = false;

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

        private async void UC_GiaoVien_Load(object sender, EventArgs e)
        {
            LoadComboBoxFilters();

            dgvGiaoVien.Dock = DockStyle.None;
            dgvGiaoVien.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvGiaoVien.Left = 30;
            dgvGiaoVien.Top = 20;
            dgvGiaoVien.Width = this.Width - 60;
            dgvGiaoVien.Height = this.Height - 10;

            await LoadGiaoVien();
        }

        private void SetupDataGridView()
        {
            if (dgvGiaoVien.Columns.Count > 0)
            {
                dgvGiaoVien.Columns.Clear();
            }

            dgvGiaoVien.ReadOnly = true;
            dgvGiaoVien.ClipboardCopyMode = DataGridViewClipboardCopyMode.EnableWithoutHeaderText;

            dgvGiaoVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvGiaoVien.RowHeadersVisible = false;
            dgvGiaoVien.BackgroundColor = Color.White;
            dgvGiaoVien.GridColor = Color.FromArgb(240, 242, 245);
            dgvGiaoVien.AdvancedCellBorderStyle.All = DataGridViewAdvancedCellBorderStyle.None;
            dgvGiaoVien.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            dgvGiaoVien.AdvancedCellBorderStyle.Left = DataGridViewAdvancedCellBorderStyle.None;
            dgvGiaoVien.AdvancedCellBorderStyle.Right = DataGridViewAdvancedCellBorderStyle.None;
            dgvGiaoVien.AdvancedCellBorderStyle.Top = DataGridViewAdvancedCellBorderStyle.None;
            dgvGiaoVien.AdvancedCellBorderStyle.Bottom = DataGridViewAdvancedCellBorderStyle.Single;

            dgvGiaoVien.AutoGenerateColumns = false;
            dgvGiaoVien.EnableHeadersVisualStyles = false;
            dgvGiaoVien.BorderStyle = BorderStyle.None;
            dgvGiaoVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvGiaoVien.MultiSelect = false;

            // Header style
            dgvGiaoVien.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(245, 247, 250);
            dgvGiaoVien.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(60, 60, 60);
            dgvGiaoVien.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(245, 247, 250);
            dgvGiaoVien.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 10, FontStyle.Bold);
            dgvGiaoVien.ColumnHeadersHeight = 45;
            dgvGiaoVien.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvGiaoVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            // Row style
            dgvGiaoVien.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dgvGiaoVien.DefaultCellStyle.ForeColor = Color.FromArgb(40, 40, 40);
            dgvGiaoVien.DefaultCellStyle.SelectionBackColor = Color.FromArgb(210, 230, 255);
            dgvGiaoVien.DefaultCellStyle.SelectionForeColor = Color.FromArgb(40, 40, 40); // Để trùng màu nền Row để tô lại chữ các Col
            dgvGiaoVien.RowTemplate.Height = 100;
            dgvGiaoVien.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 250, 250);

            dgvGiaoVien.CellMouseEnter += (s, e) =>
            {
                if (e.RowIndex >= 0)
                    dgvGiaoVien.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(235, 245, 255);
            };

            dgvGiaoVien.CellMouseLeave += (s, e) =>
            {
                if (e.RowIndex >= 0)
                    dgvGiaoVien.Rows[e.RowIndex].DefaultCellStyle.BackColor =
                        e.RowIndex % 2 == 0 ? Color.White : Color.FromArgb(250, 250, 250);
            };

            // ===== STT =====
            var colStt = new DataGridViewTextBoxColumn()
            {
                Name = "STT",
                HeaderText = "#",
                Width = 50,
                ReadOnly = true,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                SortMode = DataGridViewColumnSortMode.NotSortable
            };
            dgvGiaoVien.Columns.Add(colStt);

            // ===== Mã TK =====
            dgvGiaoVien.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "Id_TaiKhoan",
                HeaderText = "Mã Tài khoản",
                Width = 160,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });

            // ===== Mã GV =====
            dgvGiaoVien.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "ID_GiaoVien",
                HeaderText = "Mã Giáo viên",
                Width = 160,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });

            // ==== Họ tên ====
            dgvGiaoVien.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "HoTenGV",
                HeaderText = "Họ và tên",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });

            // ===== TENDANGNHAP =====
            dgvGiaoVien.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "TenDangNhap",
                HeaderText = "Tên đăng nhập",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });

            // ==== Giới tính ====
            dgvGiaoVien.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "GioiTinhGV",
                HeaderText = "Giới tính",
                Width = 110,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });

            // ==== Ngày sinh ====
            dgvGiaoVien.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "NgaySinhGV",
                HeaderText = "Ngày sinh",
                Width = 140,
                //AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "dd/MM/yyyy",
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });

            // ==== Trạng thái ====
            //dgvGiaoVien.Columns.Add(new DataGridViewTextBoxColumn()
            //{
            //    DataPropertyName = "Is_Active",
            //    HeaderText = "Trạng thái",
            //    Name = "TrangThai",
            //    Width = 200,
            //    //AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
            //    DefaultCellStyle = new DataGridViewCellStyle
            //    {
            //        Alignment = DataGridViewContentAlignment.MiddleCenter
            //    }
            //});

            // ==== Cột Sửa ====
            var btnEdit = new DataGridViewButtonColumn()
            {
                Name = "btnEdit",
                HeaderText = "",
                Text = "Sửa",
                UseColumnTextForButtonValue = true,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                Width = 60,
                FlatStyle = FlatStyle.Flat
            };
            btnEdit.DefaultCellStyle.ForeColor = Color.FromArgb(0, 102, 255);
            btnEdit.DefaultCellStyle.Font = new Font("Segoe UI", 9);
            btnEdit.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvGiaoVien.Columns.Add(btnEdit);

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
            dgvGiaoVien.Columns.Add(btnDelete);

            // ===== Căn giữa header sau khi add đủ cột =====
            foreach (DataGridViewColumn col in dgvGiaoVien.Columns)
            {
                //col.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            //dgvGiaoVien.CellFormatting += dgvGiaoVien_CellFormatting;

            dgvGiaoVien.DataBindingComplete += dgvGiaoVien_DataBindingComplete;
        }

        private void dgvGiaoVien_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (dgvGiaoVien.Columns["STT"] == null) return;

            int baseIndex = (pager.CurrentPage - 1) * pager.PageSize;

            for (int i = 0; i < dgvGiaoVien.Rows.Count; i++)
            {
                dgvGiaoVien.Rows[i].Cells["STT"].Value = baseIndex + i + 1;
            }
        }

        //private void dgvGiaoVien_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        //{
        //    if (dgvGiaoVien.Columns[e.ColumnIndex].DataPropertyName == "Is_Active")
        //    {
        //        if (e.Value == null) return;

        //        bool active;

        //        // Chỉ xử lý nếu là bool thật
        //        if (e.Value is bool b)
        //        {
        //            active = b;
        //        }
        //        else
        //        {
        //            // Nếu đã là string => KHÔNG xử lý lại, tránh bị sai
        //            return;
        //        }

        //        // Set hiển thị (không thay đổi Value gốc trong DataSource)
        //        e.Value = active ? "Đang hoạt động" : "Tạm ngưng";
        //        e.CellStyle.ForeColor = active
        //            ? Color.FromArgb(0, 153, 102)
        //            : Color.FromArgb(255, 193, 7);
        //    }
        //}

        private async Task LoadGiaoVien()
        {
            var result = bllGV.GetGiaoVienByPage(pager.CurrentPage, pager.PageSize);

            dgvGiaoVien.DataSource = result.List;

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
        public event EventHandler OnThemGiaoVienClicked;
        private void btnAddGiaoVien_Click(object sender, EventArgs e)
        {
            OnThemGiaoVienClicked?.Invoke(this, EventArgs.Empty);
        }

        public event EventHandler<DTO_GiaoVien> OnSuaGiaoVienClicked;

        private async void dgvGiaoVien_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string col = dgvGiaoVien.Columns[e.ColumnIndex].Name;

            // Lấy đúng DTO của dòng
            var dto = dgvGiaoVien.Rows[e.RowIndex].DataBoundItem as DTO_GiaoVien;
            if (dto == null)
            {
                MessageBox.Show("Không lấy được dữ liệu giáo viên.");
                return;
            }

            int idGiaoVien = dto.ID_GiaoVien;
            int idTaiKhoan = dto.ID_TaiKhoan;

            if (col == "btnEdit")
            {
                var kh = bllGV.GetGVByIdGV(idGiaoVien);
                if (kh == null)
                {
                    MessageBox.Show("Không tìm thấy giáo viên!");
                    return;
                }

                OnSuaGiaoVienClicked?.Invoke(this, kh);
            }
            else if (col == "btnDelete")
            {
                if (MessageBox.Show($"Bạn có chắc muốn xóa \"{dto.HoTenGV}\"?",
                    "Xóa", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    bool ok = new BLL_GiaoVien().DeleteGiaoVien(idGiaoVien, idTaiKhoan);
                    if (ok)
                        await LoadGiaoVien();
                    else
                        MessageBox.Show("Giáo viên đang tham gia lớp học. Không thể xóa!\r\n" +
                            "Bạn có muốn chuyển giáo viên sang trạng thái \"Tạm ngưng\" không?\r\n");
                }
            }
        }

        //private async void dgvGiaoVien_CellClick(object sender, DataGridViewCellEventArgs e)
        //{
        //    if (e.RowIndex < 0) return;

        //    string col = dgvGiaoVien.Columns[e.ColumnIndex].Name;

        //    if (col != "TrangThai") return;

        //    var dto = dgvGiaoVien.Rows[e.RowIndex].DataBoundItem as DTO_GiaoVien;
        //    if (dto == null) return;

        //    bool isActive = dto.Is_Active;

        //    string msg = isActive
        //        ? $"Bạn có chắc muốn tạm ngưng giáo viên \"{dto.HoTenGV}\" không?"
        //        : $"Bạn có chắc muốn bật hoạt động lại cho giáo viên \"{dto.HoTenGV}\" không?";

        //    if (MessageBox.Show(msg, "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
        //    {
        //        if (bllGV.ToggleTrangThai(dto.ID_GiaoVien))
        //        {
        //            allGiaoVien = bllGV.GetAllGiaoVien();

        //            ApplyFilter();
        //        }
        //    }
        //}

        //private void dgvGiaoVien_CellMouseMove(object sender, DataGridViewCellMouseEventArgs e)
        //{
        //    if (e.RowIndex >= 0 && dgvGiaoVien.Columns[e.ColumnIndex].Name == "TrangThai")
        //    {
        //        dgvGiaoVien.Cursor = Cursors.Hand;
        //    }
        //    else
        //    {
        //        dgvGiaoVien.Cursor = Cursors.Default;
        //    }
        //}

        //private void dgvGiaoVien_CellToolTipTextNeeded(object sender, DataGridViewCellToolTipTextNeededEventArgs e)
        //{
        //    if (e.RowIndex >= 0 && dgvGiaoVien.Columns[e.ColumnIndex].Name == "TrangThai")
        //    {
        //        e.ToolTipText = "Thay đổi trạng thái";
        //    }
        //}

        private void LoadComboBoxFilters()
        {
            // Khởi tạo ComboBox PageSize
            cboPageSize.Items.Clear();
            cboPageSize.Items.AddRange(new object[] { 10, 20, 50 }); // Các lựa chọn kích thước trang

            // Đặt giá trị mặc định là 10 (khớp với DEFAULT_PAGE_SIZE)
            cboPageSize.SelectedItem = DEFAULT_PAGE_SIZE;

            // Gắn sự kiện thay đổi lựa chọn
            cboPageSize.SelectedIndexChanged += cboPageSize_SelectedIndexChanged;

            // Giới tính
            cboSearchGioiTinh.Items.Clear();
            cboSearchGioiTinh.Items.Add("Tất cả");
            cboSearchGioiTinh.Items.Add("Nam");
            cboSearchGioiTinh.Items.Add("Nữ");
            cboSearchGioiTinh.Items.Add("Không rõ");

            cboSearchGioiTinh.SelectedIndex = 0; // Default "Tất cả"
            cboSearchGioiTinh.SelectedIndexChanged += (s, e) => ApplyFilter();

            // Trạng thái
            //cboSearchTrangThai.Items.Clear();
            //cboSearchTrangThai.Items.Add("Tất cả");
            //cboSearchTrangThai.Items.Add("Đang hoạt động");
            //cboSearchTrangThai.Items.Add("Tạm ngưng");

            //cboSearchTrangThai.SelectedIndex = 0; // Default "Tất cả"
            //cboSearchTrangThai.SelectedIndexChanged += (s, e) => ApplyFilter();
        }

        private bool isFiltering = false;
        private void ApplyFilter()
        {
            string keyword = txtSearchTenGiaoVien.Text.Trim().ToLower();

            //string selectedTrangThai = cboSearchTrangThai.SelectedItem?.ToString();

            //bool? trangThaiFilter = null;

            //// Convert Dropdown -> bool?
            //if (selectedTrangThai == "Đang hoạt động")
            //    trangThaiFilter = true;
            //else if (selectedTrangThai == "Tạm ngưng")
            //    trangThaiFilter = false;

            string selectedGioiTinh = cboSearchGioiTinh.SelectedItem?.ToString();

            string gioiTinhFilter = null;

            if (selectedGioiTinh == "Nam")
                gioiTinhFilter = "Nam";
            else if (selectedGioiTinh == "Nữ")
                gioiTinhFilter = "Nữ";
            else if (selectedGioiTinh == "Không rõ")
                gioiTinhFilter = "Không rõ";

            bool isEmpty = string.IsNullOrWhiteSpace(keyword) && gioiTinhFilter == null;

            // Reset về paging nếu trống
            if (isEmpty)
            {
                isFiltering = false;
                _ = LoadGiaoVien();
                return;
            }

            // Lần đầu lọc -> load full list
            if (!isFiltering)
            {
                isFiltering = true;
                allGiaoVien = bllGV.GetAllGiaoVien();
            }

            var filtered = allGiaoVien.Where(hv =>
            {
                // Kiểm tra tên
                bool matchKeyword = string.IsNullOrEmpty(keyword) || (hv.HoTenGV ?? "").ToLower().Contains(keyword);

                // Kiểm tra giới tính
                bool matchGender = gioiTinhFilter == null ||
                    (
                        gioiTinhFilter == "Không rõ"
                            ? string.IsNullOrWhiteSpace(hv.GioiTinhGV)
                            : (hv.GioiTinhGV ?? "").Trim().Equals(gioiTinhFilter, StringComparison.OrdinalIgnoreCase)
                    );

                return matchKeyword && matchGender;
            }).ToList();

            pager.Update(filtered.Count);

            if (pager.CurrentPage > pager.GetTotalPages())
                pager.SetPage(1);

            RenderPaginationNumbers();

            var pageData = filtered
                .Skip((pager.CurrentPage - 1) * pager.PageSize)
                .Take(pager.PageSize)
                .ToList();

            dgvGiaoVien.DataSource = pageData;
        }

        private void txtSearchTenGiaoVien_TextChanged(object sender, EventArgs e)
        {
            pager.SetPage(1);
            searchTimer.Stop();
            searchTimer.Start();
        }

        private void cboSearchGioiTinh_SelectedIndexChanged(object sender, EventArgs e)
        {
            pager.SetPage(1);
            ApplyFilter();
        }

        //private void cboSearchTrangThai_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    ApplyFilter();
        //}

        // ===== PHÂN TRANG =====
        private async void cboPageSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (int.TryParse(cboPageSize.SelectedItem.ToString(), out int size))
            {
                pager.SetPageSize(size);
                await LoadGiaoVien();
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
                string keyword = txtSearchTenGiaoVien.Text.Trim().ToLower();
                string selectedGioiTinh = cboSearchGioiTinh.SelectedItem?.ToString();

                string gioiTinhFilter = null;
                if (selectedGioiTinh == "Nam") gioiTinhFilter = "Nam";
                else if (selectedGioiTinh == "Nữ") gioiTinhFilter = "Nữ";
                else if (selectedGioiTinh == "Không rõ") gioiTinhFilter = "Không rõ";

                var filtered = allGiaoVien.Where(hv =>
                (string.IsNullOrEmpty(keyword) || hv.HoTenGV.ToLower().Contains(keyword))
                &&
                (
                    gioiTinhFilter == null
                    || (gioiTinhFilter == "Không rõ"
                        ? string.IsNullOrWhiteSpace(hv.GioiTinhGV)
                        : hv.GioiTinhGV?.Trim().Equals(gioiTinhFilter, StringComparison.OrdinalIgnoreCase) == true)
                )).ToList();

                int skip = (pager.CurrentPage - 1) * pager.PageSize;
                var pageData = filtered.Skip(skip).Take(pager.PageSize).ToList();

                dgvGiaoVien.DataSource = pageData;
                return;
            }

            // Không lọc thì chạy DB
            await LoadGiaoVien();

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
                        _ = LoadGiaoVien();

                    RenderPaginationNumbers(); // Cập nhật lại số trang
                };

                fblPagingNumbers.Controls.Add(btn);
            }
        }

    }
}