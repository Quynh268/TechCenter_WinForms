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

namespace TechCenter_main.UserControls.LopHocUC
{
    public partial class UC_LopHoc : UserControl
    {
        private readonly BLL_LopHoc bllLH = new BLL_LopHoc();
        private readonly BLL_KhoaHoc bllKH = new BLL_KhoaHoc();

        private List<DTO_LopHoc> allLopHoc = new List<DTO_LopHoc>();

        private List<DTO_LopHoc> filteredList = new List<DTO_LopHoc>();

        private PaginationHelper pager;

        private bool allLoaded = false;

        private System.Windows.Forms.Timer searchTimer = new System.Windows.Forms.Timer();

        // Phân trang
        private const int DEFAULT_PAGE_SIZE = 10;
        private int _currentPage = 1;
        private int _pageSize = DEFAULT_PAGE_SIZE;

        public UC_LopHoc()
        {
            InitializeComponent();

            dtpFilterKhaiGiangFrom.CustomFormat = "";
            dtpFilterKhaiGiangFrom.Format = DateTimePickerFormat.Custom;

            dtpFilterKhaiGiangTo.CustomFormat = "";
            dtpFilterKhaiGiangTo.Format = DateTimePickerFormat.Custom;

            dtpFilterKhaiGiangFrom.ValueChanged += (s, e) => ApplyFilter();
            dtpFilterKhaiGiangTo.ValueChanged += (s, e) => ApplyFilter();

            dtpFilterKhaiGiangFrom.CloseUp += (s, e) =>
            {
                if (dtpFilterKhaiGiangFrom.Text == "") ApplyFilter();
            };
            dtpFilterKhaiGiangTo.CloseUp += (s, e) =>
            {
                if (dtpFilterKhaiGiangTo.Text == "") ApplyFilter();
            };

            dgvLopHoc.AutoGenerateColumns = false;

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

        private async void UC_LopHoc_Load(object sender, EventArgs e)
        {
            LoadComboboxFilter();

            dgvLopHoc.Dock = DockStyle.None;
            dgvLopHoc.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvLopHoc.Left = 30;
            dgvLopHoc.Top = 20;
            dgvLopHoc.Width = this.Width - 60;
            dgvLopHoc.Height = this.Height - 10;

            await LoadLopHoc();
        }

        private void LoadComboboxFilter()
        {
            List<DTO_KhoaHoc> listKH = bllKH.GetAllKhoaHoc();

            listKH.Insert(0, new DTO_KhoaHoc { Id_KhoaHoc = -1, TenKhoaHoc = "--- Tất cả ---" });

            cboFilterTenKhoaHoc.DisplayMember = "TenKhoaHoc";
            cboFilterTenKhoaHoc.ValueMember = "Id_KhoaHoc";

            cboFilterTenKhoaHoc.DataSource = listKH;

            cboFilterTenKhoaHoc.SelectedIndex = -1;
        }

        private void SetupDataGridView()
        {
            if (dgvLopHoc.Columns.Count > 0)
            {
                dgvLopHoc.Columns.Clear();
            }

            dgvLopHoc.ReadOnly = true;
            dgvLopHoc.ClipboardCopyMode = DataGridViewClipboardCopyMode.EnableWithoutHeaderText;

            dgvLopHoc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLopHoc.RowHeadersVisible = false;
            dgvLopHoc.BackgroundColor = Color.White;
            dgvLopHoc.GridColor = Color.FromArgb(240, 242, 245);
            dgvLopHoc.AdvancedCellBorderStyle.All = DataGridViewAdvancedCellBorderStyle.None;
            dgvLopHoc.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            dgvLopHoc.AdvancedCellBorderStyle.Left = DataGridViewAdvancedCellBorderStyle.None;
            dgvLopHoc.AdvancedCellBorderStyle.Right = DataGridViewAdvancedCellBorderStyle.None;
            dgvLopHoc.AdvancedCellBorderStyle.Top = DataGridViewAdvancedCellBorderStyle.None;
            dgvLopHoc.AdvancedCellBorderStyle.Bottom = DataGridViewAdvancedCellBorderStyle.Single;

            dgvLopHoc.AutoGenerateColumns = false;
            dgvLopHoc.EnableHeadersVisualStyles = false;
            dgvLopHoc.BorderStyle = BorderStyle.None;
            dgvLopHoc.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLopHoc.MultiSelect = false;

            // Header style
            dgvLopHoc.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(245, 247, 250);
            dgvLopHoc.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(60, 60, 60);
            dgvLopHoc.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(245, 247, 250);
            dgvLopHoc.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 10, FontStyle.Bold);
            dgvLopHoc.ColumnHeadersHeight = 45;
            dgvLopHoc.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvLopHoc.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            // Row style
            dgvLopHoc.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dgvLopHoc.DefaultCellStyle.ForeColor = Color.FromArgb(40, 40, 40);
            dgvLopHoc.DefaultCellStyle.SelectionBackColor = Color.FromArgb(210, 230, 255);
            dgvLopHoc.DefaultCellStyle.SelectionForeColor = Color.FromArgb(40, 40, 40); // Để trùng màu nền Row để tô lại chữ các Col
            dgvLopHoc.RowTemplate.Height = 100;
            dgvLopHoc.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 250, 250);

            dgvLopHoc.CellMouseEnter += (s, e) =>
            {
                if (e.RowIndex >= 0)
                    dgvLopHoc.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(235, 245, 255);
            };

            dgvLopHoc.CellMouseLeave += (s, e) =>
            {
                if (e.RowIndex >= 0)
                    dgvLopHoc.Rows[e.RowIndex].DefaultCellStyle.BackColor =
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
            dgvLopHoc.Columns.Add(colStt);

            // ===== Mã LH =====
            dgvLopHoc.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "Id_LopHoc",
                HeaderText = "Mã Lớp học",
                Width = 140,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });

            // ===== Mã KH =====
            dgvLopHoc.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "Id_KhoaHoc",
                HeaderText = "Mã Khóa học",
                Width = 160,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                Visible = false
            });

            // ===== Tên KH =====
            dgvLopHoc.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "TenKhoaHoc",
                HeaderText = "Tên Khóa học",
                Width = 160,
                //AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });

            // ==== Sỉ số tối đa ====
            dgvLopHoc.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "SiSoToiDa",
                HeaderText = "Sỉ số tối đa",
                Width = 140,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });

            // ===== Sỉ số hiện tại =====
            dgvLopHoc.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "SiSoHienTai",
                HeaderText = "Sỉ số hiện tại",
                Width = 150,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });

            // ==== Ngày khai giảng ====
            dgvLopHoc.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "NgayKhaiGiang",
                HeaderText = "Ngày khai giảng",
                Width = 170,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "dd/MM/yyyy",
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });

            // ==== Ngày bắt đầu ====
            dgvLopHoc.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "NgayBatDau",
                HeaderText = "Ngày bắt đầu",
                Width = 160,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "dd/MM/yyyy",
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });

            // ==== Ngày kết thúc ====
            dgvLopHoc.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "NgayKetThuc",
                HeaderText = "Ngày kết thúc",
                Width = 160,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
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
            dgvLopHoc.Columns.Add(btnEdit);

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
            dgvLopHoc.Columns.Add(btnDelete);

            // ===== Căn giữa header sau khi add đủ cột =====
            foreach (DataGridViewColumn col in dgvLopHoc.Columns)
            {
                //col.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            dgvLopHoc.DataBindingComplete += dgvLopHoc_DataBindingComplete;
        }

        private void dgvLopHoc_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            int baseIndex = (pager.CurrentPage - 1) * pager.PageSize;

            for (int i = 0; i < dgvLopHoc.Rows.Count; i++)
            {
                dgvLopHoc.Rows[i].Cells["STT"].Value = baseIndex + i + 1;
            }
        }

        private async Task LoadLopHoc()
        {
            var result = bllLH.GetLopHocByPage(pager.CurrentPage, pager.PageSize);

            dgvLopHoc.DataSource = result.List;

            pager.Update(result.TotalRecords);

            //RenderPaginationNumbers();
        }

        private void addUC(UserControl uc)
        {
            uc.Dock = DockStyle.Fill;
            tblContentMain.Controls.Clear();
            tblContentMain.Controls.Add(uc);
            uc.BringToFront();
        }

        // Định nghĩa delegate và event
        public event EventHandler OnThemLopHocClicked;
        private void btnAddLopHoc_Click(object sender, EventArgs e)
        {
            OnThemLopHocClicked?.Invoke(this, EventArgs.Empty);
        }

        public event EventHandler<DTO_LopHoc> OnSuaLopHocClicked;

        private async void dgvLopHoc_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string col = dgvLopHoc.Columns[e.ColumnIndex].Name;

            // Lấy đúng DTO của dòng
            var dto = dgvLopHoc.Rows[e.RowIndex].DataBoundItem as DTO_LopHoc;
            if (dto == null)
            {
                MessageBox.Show("Không lấy được dữ liệu lớp học.");
                return;
            }

            int idLopHoc = dto.Id_LopHoc;
            int idLichHoc = dto.Id_LopHoc;

            if (col == "btnEdit")
            {
                var kh = bllLH.GetLHByIdLH(idLopHoc);
                if (kh == null)
                {
                    MessageBox.Show("Không tìm thấy lớp học!");
                    return;
                }

                OnSuaLopHocClicked?.Invoke(this, kh);
            }
            else if (col == "btnDelete")
            {
                if (MessageBox.Show($"Bạn có chắc muốn xóa lớp có mã \"{dto.Id_LopHoc}\"?",
                    "Xóa", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    bool ok = bllLH.DeleteLopHoc(idLopHoc);
                    if (ok)
                        await LoadLopHoc();
                    else
                        MessageBox.Show("Học viên đang tham gia lớp học. Không thể xóa!");
                }
            }
        }

        private void cboFilterTenKhoaHoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilter();
        }

        private void cboLocTheoNgay_CheckedChanged(object sender, EventArgs e)
        {
            ApplyFilter();
        }

        private void dtpFilterKhaiGiangFrom_ValueChanged(object sender, EventArgs e)
        {
            if (chkLocTheoNgay.Checked)
                ApplyFilter();
        }

        private void dtpFilterKhaiGiangTo_ValueChanged(object sender, EventArgs e)
        {
            if (chkLocTheoNgay.Checked)
                ApplyFilter();
        }

        private async void ApplyFilter()
        {
            // Load full list đúng 1 lần
            if (!allLoaded)
            {
                allLopHoc = bllLH.GetAllLopHoc();
                allLoaded = true;
            }

            // ==== LẤY GIÁ TRỊ FILTER ====

            int? selectedKhoaHocId = null;
            if (cboFilterTenKhoaHoc.SelectedValue != null &&
                (int)cboFilterTenKhoaHoc.SelectedValue != -1)
            {
                selectedKhoaHocId = (int)cboFilterTenKhoaHoc.SelectedValue;
            }

            bool locTheoNgay = chkLocTheoNgay.Checked;
            DateTime from = dtpFilterKhaiGiangFrom.Value.Date;
            DateTime to = dtpFilterKhaiGiangTo.Value.Date;

            // ==== FILTER ====

            filteredList = allLopHoc.Where(lh =>
                // Lọc theo khóa học
                (!selectedKhoaHocId.HasValue || lh.Id_KhoaHoc == selectedKhoaHocId.Value)

                // Lọc theo ngày khai giảng (nếu bật checkbox)
                && (!locTheoNgay ||
                    (lh.NgayKhaiGiang.Date >= from &&
                     lh.NgayKhaiGiang.Date <= to))
            ).ToList();

            // ==== PAGINATION ====

            pager.SetPage(1);
            pager.Update(filteredList.Count);

            dgvLopHoc.DataSource = filteredList
                .Skip((pager.CurrentPage - 1) * pager.PageSize)
                .Take(pager.PageSize)
                .ToList();

            RenderPaginationNumbers();
            dgvLopHoc.Refresh();
        }

        // ===== PHÂN TRANG =====
        private async void cboPageSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (int.TryParse(cboPageSize.SelectedItem.ToString(), out int size))
            {
                pager.SetPageSize(size);
                await LoadLopHoc();
            }
        }

        private bool isFiltering = false;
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
                string keyword = cboFilterTenKhoaHoc.Text.Trim().ToLower();

                string selectedLoaiKyNang = cboFilterTenKhoaHoc.SelectedItem?.ToString();
                if (selectedLoaiKyNang == "Tất cả") selectedLoaiKyNang = null;

                // Lọc lại danh sách gốc allKhoaHoc
                var filtered = allLopHoc.Where(kh =>
                    (string.IsNullOrEmpty(keyword) || (kh.TenKhoaHoc ?? "").ToLower().Contains(keyword)) &&
                    (selectedLoaiKyNang == null || kh.TenKhoaHoc == selectedLoaiKyNang)
                ).ToList();

                int skip = (pager.CurrentPage - 1) * pager.PageSize;

                var pageData = filtered
                    .Skip(skip)
                    .Take(pager.PageSize)
                    .ToList();

                dgvLopHoc.DataSource = pageData;
                RenderPaginationNumbers();
                return;
            }

            // ====== KHÔNG LỌC -> PHÂN TRANG DB ======
            await LoadLopHoc();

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
                        _ = LoadLopHoc();

                    RenderPaginationNumbers(); // Cập nhật lại số trang
                };

                fblPagingNumbers.Controls.Add(btn);
            }
        }

    }
}
