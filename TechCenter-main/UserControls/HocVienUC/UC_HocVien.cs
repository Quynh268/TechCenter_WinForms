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

namespace TechCenter_main.UserControls.HocVienUC
{
    public partial class UC_HocVien : UserControl
    {
        private readonly BLL_HocVien bllHV = new BLL_HocVien();

        private List<DTO_HocVien> allHocVien = new List<DTO_HocVien>();

        private PaginationHelper pager;

        private System.Windows.Forms.Timer searchTimer = new System.Windows.Forms.Timer();

        // Phân trang
        private const int DEFAULT_PAGE_SIZE = 10;
        private int _currentPage = 1;
        private int _pageSize = DEFAULT_PAGE_SIZE;

        public UC_HocVien()
        {
            InitializeComponent();

            dgvHocVien.AutoGenerateColumns = false;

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

        private async void UC_HocVien_Load(object sender, EventArgs e)
        {
            LoadComboBoxFilters();

            dgvHocVien.Dock = DockStyle.None;
            dgvHocVien.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvHocVien.Left = 30;
            dgvHocVien.Top = 20;
            dgvHocVien.Width = this.Width - 60;
            dgvHocVien.Height = this.Height - 10;

            await LoadHocVien();
        }

        private void SetupDataGridView()
        {
            if (dgvHocVien.Columns.Count > 0)
            {
                dgvHocVien.Columns.Clear();
            }

            dgvHocVien.ReadOnly = true;
            dgvHocVien.ClipboardCopyMode = DataGridViewClipboardCopyMode.EnableWithoutHeaderText;

            dgvHocVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHocVien.RowHeadersVisible = false;
            dgvHocVien.BackgroundColor = Color.White;
            dgvHocVien.GridColor = Color.FromArgb(240, 242, 245);
            dgvHocVien.AdvancedCellBorderStyle.All = DataGridViewAdvancedCellBorderStyle.None;
            dgvHocVien.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            dgvHocVien.AdvancedCellBorderStyle.Left = DataGridViewAdvancedCellBorderStyle.None;
            dgvHocVien.AdvancedCellBorderStyle.Right = DataGridViewAdvancedCellBorderStyle.None;
            dgvHocVien.AdvancedCellBorderStyle.Top = DataGridViewAdvancedCellBorderStyle.None;
            dgvHocVien.AdvancedCellBorderStyle.Bottom = DataGridViewAdvancedCellBorderStyle.Single;

            dgvHocVien.AutoGenerateColumns = false;
            dgvHocVien.EnableHeadersVisualStyles = false;
            dgvHocVien.BorderStyle = BorderStyle.None;
            dgvHocVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHocVien.MultiSelect = false;

            // Header style
            dgvHocVien.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(245, 247, 250);
            dgvHocVien.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(60, 60, 60);
            dgvHocVien.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(245, 247, 250);
            dgvHocVien.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 10, FontStyle.Bold);
            dgvHocVien.ColumnHeadersHeight = 45;
            dgvHocVien.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvHocVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            // Row style
            dgvHocVien.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dgvHocVien.DefaultCellStyle.ForeColor = Color.FromArgb(40, 40, 40);
            dgvHocVien.DefaultCellStyle.SelectionBackColor = Color.FromArgb(210, 230, 255);
            dgvHocVien.DefaultCellStyle.SelectionForeColor = Color.FromArgb(40, 40, 40); // Để trùng màu nền Row để tô lại chữ các Col
            dgvHocVien.RowTemplate.Height = 100;
            dgvHocVien.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 250, 250);

            dgvHocVien.CellMouseEnter += (s, e) =>
            {
                if (e.RowIndex >= 0)
                    dgvHocVien.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(235, 245, 255);
            };

            dgvHocVien.CellMouseLeave += (s, e) =>
            {
                if (e.RowIndex >= 0)
                    dgvHocVien.Rows[e.RowIndex].DefaultCellStyle.BackColor =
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
            dgvHocVien.Columns.Add(colStt);

            // ===== Mã TK =====
            dgvHocVien.Columns.Add(new DataGridViewTextBoxColumn()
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
            dgvHocVien.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "ID_HocVien",
                HeaderText = "Mã Học viên",
                Width = 160,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });

            // ==== Họ tên ====
            dgvHocVien.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "HoTenHV",
                HeaderText = "Họ và tên",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });

            // ===== TENDANGNHAP =====
            dgvHocVien.Columns.Add(new DataGridViewTextBoxColumn()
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
            dgvHocVien.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "GioiTinhHV",
                HeaderText = "Giới tính",
                Width = 110,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });

            // ==== Ngày sinh ====
            dgvHocVien.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "NgaySinhHV",
                HeaderText = "Ngày sinh",
                Width = 140,
                //AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "dd/MM/yyyy",
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });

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
            dgvHocVien.Columns.Add(btnEdit);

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
            dgvHocVien.Columns.Add(btnDelete);

            // ===== Căn giữa header sau khi add đủ cột =====
            foreach (DataGridViewColumn col in dgvHocVien.Columns)
            {
                //col.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            dgvHocVien.DataBindingComplete += dgvHocVien_DataBindingComplete;
        }

        private void dgvHocVien_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            int baseIndex = (pager.CurrentPage - 1) * pager.PageSize;

            for (int i = 0; i < dgvHocVien.Rows.Count; i++)
            {
                dgvHocVien.Rows[i].Cells["STT"].Value = baseIndex + i + 1;
            }
        }

        private async Task LoadHocVien()
        {
            var result = bllHV.GetHocVienByPage(pager.CurrentPage, pager.PageSize);

            dgvHocVien.DataSource = result.List;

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
        public event EventHandler OnThemHocVienClicked;
        private void btnAddHocVien_Click(object sender, EventArgs e)
        {
            OnThemHocVienClicked?.Invoke(this, EventArgs.Empty);
        }

        public event EventHandler<DTO_HocVien> OnSuaHocVienClicked;

        private async void dgvHocVien_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string col = dgvHocVien.Columns[e.ColumnIndex].Name;

            // Lấy đúng DTO của dòng
            var dto = dgvHocVien.Rows[e.RowIndex].DataBoundItem as DTO_HocVien;
            if (dto == null)
            {
                MessageBox.Show("Không lấy được dữ liệu học viên.");
                return;
            }

            int idHocVien = dto.ID_HocVien;
            int idTaiKhoan = dto.ID_TaiKhoan;

            if (col == "btnEdit")
            {
                var kh = bllHV.GetHVByIdHV(idHocVien);
                if (kh == null)
                {
                    MessageBox.Show("Không tìm thấy học viên!");
                    return;
                }

                OnSuaHocVienClicked?.Invoke(this, kh);
            }
            else if (col == "btnDelete")
            {
                if (MessageBox.Show($"Bạn có chắc muốn xóa \"{dto.HoTenHV}\"?",
                    "Xóa", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    bool ok = new BLL_HocVien().DeleteHocVien(idHocVien, idTaiKhoan);
                    if (ok)
                        await LoadHocVien();
                    else
                        MessageBox.Show("Học viên đang tham gia lớp học. Không thể xóa!");
                }
            }
        }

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
        }

        private bool isFiltering = false;
        private void ApplyFilter()
        {
            string keyword = txtSearchTenHocVien.Text.Trim().ToLower();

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
                _ = LoadHocVien();
                return;
            }

            // Lần đầu lọc -> load full list
            if (!isFiltering)
            {
                isFiltering = true;
                allHocVien = bllHV.GetAllHocVien();
            }

            var filtered = allHocVien.Where(hv =>
            {
                // Kiểm tra tên
                bool matchKeyword = string.IsNullOrEmpty(keyword) || (hv.HoTenHV ?? "").ToLower().Contains(keyword);

                // Kiểm tra giới tính
                bool matchGender = gioiTinhFilter == null ||
                    (
                        gioiTinhFilter == "Không rõ"
                            ? string.IsNullOrWhiteSpace(hv.GioiTinhHV)
                            : (hv.GioiTinhHV ?? "").Trim().Equals(gioiTinhFilter, StringComparison.OrdinalIgnoreCase)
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

            dgvHocVien.DataSource = pageData;
        }

        private void txtSearchTenHocVien_TextChanged(object sender, EventArgs e)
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

        // ===== PHÂN TRANG =====
        private async void cboPageSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (int.TryParse(cboPageSize.SelectedItem.ToString(), out int size))
            {
                pager.SetPageSize(size);
                await LoadHocVien();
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
                string keyword = txtSearchTenHocVien.Text.Trim().ToLower();
                string selectedGioiTinh = cboSearchGioiTinh.SelectedItem?.ToString();

                string gioiTinhFilter = null;
                if (selectedGioiTinh == "Nam") gioiTinhFilter = "Nam";
                else if (selectedGioiTinh == "Nữ") gioiTinhFilter = "Nữ";
                else if (selectedGioiTinh == "Không rõ") gioiTinhFilter = "Không rõ";

                var filtered = allHocVien.Where(hv =>
                (string.IsNullOrEmpty(keyword) || hv.HoTenHV.ToLower().Contains(keyword))
                &&
                (
                    gioiTinhFilter == null
                    || (gioiTinhFilter == "Không rõ"
                        ? string.IsNullOrWhiteSpace(hv.GioiTinhHV)
                        : hv.GioiTinhHV?.Trim().Equals(gioiTinhFilter, StringComparison.OrdinalIgnoreCase) == true)
                )).ToList();

                int skip = (pager.CurrentPage - 1) * pager.PageSize;
                var pageData = filtered.Skip(skip).Take(pager.PageSize).ToList();

                dgvHocVien.DataSource = pageData;
                RenderPaginationNumbers();
                return;
            }

            // Không lọc thì chạy DB
            await LoadHocVien();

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
                        _ = LoadHocVien();

                    RenderPaginationNumbers(); // Cập nhật lại số trang
                };

                fblPagingNumbers.Controls.Add(btn);
            }
        }
    }
}
