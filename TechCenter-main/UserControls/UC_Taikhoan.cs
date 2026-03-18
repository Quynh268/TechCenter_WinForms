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

namespace TechCenter_main.UserControls
{
    public partial class UC_Taikhoan : UserControl
    {
        private readonly BLL_VaiTro bllVT = new BLL_VaiTro();

        private readonly BLL_TaiKhoan bllTK = new BLL_TaiKhoan();

        private List<DTO_TaiKhoan> allTK = new List<DTO_TaiKhoan>();

        private PaginationHelper pager;

        private System.Windows.Forms.Timer searchTimer = new System.Windows.Forms.Timer();

        // Phân trang
        private const int DEFAULT_PAGE_SIZE = 10;
        private int _currentPage = 1;
        private int _pageSize = DEFAULT_PAGE_SIZE;

        public UC_Taikhoan()
        {
            InitializeComponent();

            dgvTaiKhoan.AutoGenerateColumns = true;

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

        private async void UC_TaiKhoan_Load(object sender, EventArgs e)
        {
            LoadComboBoxFilters();

            dgvTaiKhoan.Dock = DockStyle.None;
            dgvTaiKhoan.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvTaiKhoan.Left = 30;
            dgvTaiKhoan.Top = 20;
            dgvTaiKhoan.Width = this.Width - 60;
            dgvTaiKhoan.Height = this.Height - 10;

            isFiltering = false;
            pager.SetPage(1);

            await LoadTaiKhoan();
        }

        private void SetupDataGridView()
        {
            dgvTaiKhoan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTaiKhoan.RowHeadersVisible = false;
            dgvTaiKhoan.BackgroundColor = Color.White;
            dgvTaiKhoan.GridColor = Color.FromArgb(240, 242, 245);
            dgvTaiKhoan.AdvancedCellBorderStyle.All = DataGridViewAdvancedCellBorderStyle.None;
            dgvTaiKhoan.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            dgvTaiKhoan.AdvancedCellBorderStyle.Left = DataGridViewAdvancedCellBorderStyle.None;
            dgvTaiKhoan.AdvancedCellBorderStyle.Right = DataGridViewAdvancedCellBorderStyle.None;
            dgvTaiKhoan.AdvancedCellBorderStyle.Top = DataGridViewAdvancedCellBorderStyle.None;
            dgvTaiKhoan.AdvancedCellBorderStyle.Bottom = DataGridViewAdvancedCellBorderStyle.Single;

            dgvTaiKhoan.AutoGenerateColumns = false;
            dgvTaiKhoan.EnableHeadersVisualStyles = false;
            dgvTaiKhoan.BorderStyle = BorderStyle.None;
            dgvTaiKhoan.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTaiKhoan.MultiSelect = false;

            // Header style
            dgvTaiKhoan.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(245, 247, 250);
            dgvTaiKhoan.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(60, 60, 60);
            dgvTaiKhoan.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(245, 247, 250);
            dgvTaiKhoan.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 10, FontStyle.Bold);
            dgvTaiKhoan.ColumnHeadersHeight = 45;
            dgvTaiKhoan.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvTaiKhoan.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            // Row style
            dgvTaiKhoan.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dgvTaiKhoan.DefaultCellStyle.ForeColor = Color.FromArgb(40, 40, 40);
            dgvTaiKhoan.DefaultCellStyle.SelectionBackColor = Color.FromArgb(210, 230, 255);
            dgvTaiKhoan.DefaultCellStyle.SelectionForeColor = Color.FromArgb(40, 40, 40); // Để trùng màu nền Row để tô lại chữ các Col
            dgvTaiKhoan.RowTemplate.Height = 100;
            dgvTaiKhoan.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 250, 250);

            dgvTaiKhoan.CellMouseEnter += (s, e) =>
            {
                if (e.RowIndex >= 0)
                    dgvTaiKhoan.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(235, 245, 255);
            };

            dgvTaiKhoan.CellMouseLeave += (s, e) =>
            {
                if (e.RowIndex >= 0)
                    dgvTaiKhoan.Rows[e.RowIndex].DefaultCellStyle.BackColor =
                        e.RowIndex % 2 == 0 ? Color.White : Color.FromArgb(250, 250, 250);
            };

            // ===== Căn giữa header sau khi add đủ cột =====
            foreach (DataGridViewColumn col in dgvTaiKhoan.Columns)
            {
                //col.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            dgvTaiKhoan.CellFormatting += dgvTaiKhoan_CellFormatting;

            dgvTaiKhoan.DataBindingComplete += dgvTaiKhoan_DataBindingComplete;
        }

        private void dgvTaiKhoan_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (dgvTaiKhoan.Columns["STT"] == null) return;

            int baseIndex = (pager.CurrentPage - 1) * pager.PageSize;

            for (int i = 0; i < dgvTaiKhoan.Rows.Count; i++)
            {
                dgvTaiKhoan.Rows[i].Cells["STT"].Value = baseIndex + i + 1;
            }
        }

        private void dgvTaiKhoan_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvTaiKhoan.Columns[e.ColumnIndex].DataPropertyName == "Is_Active")
            {
                if (e.Value == null) return;

                bool active;

                // Chỉ xử lý nếu là bool thật
                if (e.Value is bool b)
                {
                    active = b;
                }
                else
                {
                    // Nếu đã là string => KHÔNG xử lý lại, tránh bị sai
                    return;
                }

                // Set hiển thị (không thay đổi Value gốc trong DataSource)
                e.Value = active ? "Đang hoạt động" : "Tạm ngưng";
                e.CellStyle.ForeColor = active
                    ? Color.FromArgb(0, 153, 102)
                    : Color.FromArgb(255, 193, 7);
            }
        }

        private async Task LoadTaiKhoan()
        {
            var result = bllTK.GetTaiKhoanByPage(pager.CurrentPage, pager.PageSize);

            dgvTaiKhoan.DataSource = result.List;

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

        private async void dgvTaiKhoan_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string col = dgvTaiKhoan.Columns[e.ColumnIndex].Name;

            if (col != "TrangThai") return;

            var dto = dgvTaiKhoan.Rows[e.RowIndex].DataBoundItem as DTO_TaiKhoan;
            if (dto == null) return;

            bool isActive = dto.Is_Active;

            string msg = isActive
                ? $"Bạn có chắc muốn tạm ngưng tài khoản \"{dto.TenDangNhap}\" không?"
                : $"Bạn có chắc muốn bật hoạt động lại cho tài khoản \"{dto.TenDangNhap}\" không?";

            if (MessageBox.Show(msg, "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                if (bllTK.ToggleTrangThaiTaiKhoan(dto.ID_TaiKhoan))
                {
                    allTK = bllTK.GetAllAccounts();

                    ApplyFilter();
                }
            }
        }

        private void dgvTaiKhoan_CellMouseMove(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvTaiKhoan.Columns[e.ColumnIndex].Name == "TrangThai")
            {
                dgvTaiKhoan.Cursor = Cursors.Hand;
            }
            else
            {
                dgvTaiKhoan.Cursor = Cursors.Default;
            }
        }

        private void dgvTaiKhoan_CellToolTipTextNeeded(object sender, DataGridViewCellToolTipTextNeededEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvTaiKhoan.Columns[e.ColumnIndex].Name == "TrangThai")
            {
                e.ToolTipText = "Thay đổi trạng thái";
            }

        }

        private void LoadComboBoxFilters()
        {
            // ===== Vai trò =====
            cboSearchVaiTro.Items.Clear();
            cboSearchVaiTro.DisplayMember = "TenVaiTro";
            cboSearchVaiTro.ValueMember = "ID_VaiTro";

            var roles = bllVT.GetAllVaiTro();

            // Thêm "Tất cả"
            roles.Insert(0, new DTO_VaiTro
            {
                ID_VaiTro = 0,
                TenVaiTro = "Tất cả"
            });

            cboSearchVaiTro.DataSource = roles;
            cboSearchVaiTro.SelectedIndex = 0;

            // Khởi tạo ComboBox PageSize
            cboPageSize.Items.Clear();
            cboPageSize.Items.AddRange(new object[] { 10, 20, 50 }); // Các lựa chọn kích thước trang

            // Đặt giá trị mặc định là 10 (khớp với DEFAULT_PAGE_SIZE)
            cboPageSize.SelectedItem = DEFAULT_PAGE_SIZE;

            // Gắn sự kiện thay đổi lựa chọn
            cboPageSize.SelectedIndexChanged += cboPageSize_SelectedIndexChanged;

            // Trạng thái
            cboSearchTrangThai.Items.Clear();
            cboSearchTrangThai.Items.Add("Tất cả");
            cboSearchTrangThai.Items.Add("Đang hoạt động");
            cboSearchTrangThai.Items.Add("Tạm ngưng");

            cboSearchTrangThai.SelectedIndexChanged -= cboSearchTrangThai_SelectedIndexChanged;
            cboSearchTrangThai.SelectedIndex = 0;
            cboSearchTrangThai.SelectedIndexChanged += cboSearchTrangThai_SelectedIndexChanged;
        }

        private bool isFiltering = false;
        private void ApplyFilter()
        {
            string keyword = txtSearchEmail.Text.Trim().ToLower();
            string selectedTrangThai = cboSearchTrangThai.SelectedItem?.ToString();
            int selectedRoleId = (int)cboSearchVaiTro.SelectedValue;

            bool? trangThaiFilter = null;

            if (selectedTrangThai == "Đang hoạt động")
                trangThaiFilter = true;
            else if (selectedTrangThai == "Tạm ngưng")
                trangThaiFilter = false;

            bool isEmpty = string.IsNullOrWhiteSpace(keyword) && trangThaiFilter == null && selectedRoleId == 0;

            // Không lọc -> quay về DB paging
            if (isEmpty)
            {
                isFiltering = false;
                _ = LoadTaiKhoan();
                return;
            }

            // Lần đầu lọc -> load full
            if (!isFiltering)
            {
                isFiltering = true;
                allTK = bllTK.GetAllAccounts();
            }

            var filtered = allTK.Where(tk => (string.IsNullOrEmpty(keyword) || tk.Email.ToLower().Contains(keyword))
                && (trangThaiFilter == null || tk.Is_Active == trangThaiFilter)
                && (selectedRoleId == 0 || tk.ID_VaiTro == selectedRoleId)
            ).OrderByDescending(tk => tk.NgayTao).ToList();

            pager.Update(filtered.Count);

            if (pager.CurrentPage > pager.GetTotalPages())
                pager.SetPage(1);

            RenderPaginationNumbers();

            var pageData = filtered
                .Skip((pager.CurrentPage - 1) * pager.PageSize)
                .Take(pager.PageSize)
                .ToList();

            dgvTaiKhoan.DataSource = pageData;
        }

        private void txtSearchEmail_TextChanged(object sender, EventArgs e)
        {
            pager.SetPage(1);
            searchTimer.Stop();
            searchTimer.Start();
        }

        private void cboSearchVaiTro_SelectedIndexChanged(object sender, EventArgs e)
        {
            pager.SetPage(1);
            ApplyFilter();
        }

        private void cboSearchTrangThai_SelectedIndexChanged(object sender, EventArgs e)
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
                await LoadTaiKhoan();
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
                string keyword = txtSearchEmail.Text.Trim().ToLower();
                string selectedTrangThai = cboSearchTrangThai.SelectedItem?.ToString();

                bool? trangThaiFilter = null;
                if (selectedTrangThai == "Đang hoạt động")
                    trangThaiFilter = true;
                else if (selectedTrangThai == "Tạm ngưng")
                    trangThaiFilter = false;

                var filtered = allTK
                    .Where(tk =>
                        (string.IsNullOrEmpty(keyword) || tk.Email.ToLower().Contains(keyword))
                        && (trangThaiFilter == null || tk.Is_Active == trangThaiFilter)
                    )
                    .OrderByDescending(tk => tk.NgayTao)
                    .ToList();

                int skip = (pager.CurrentPage - 1) * pager.PageSize;
                dgvTaiKhoan.DataSource = filtered.Skip(skip).Take(pager.PageSize).ToList();
                return;
            }

            await LoadTaiKhoan();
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
                        _ = LoadTaiKhoan();

                    RenderPaginationNumbers(); // Cập nhật lại số trang
                };

                fblPagingNumbers.Controls.Add(btn);
            }
        }

    }
}
