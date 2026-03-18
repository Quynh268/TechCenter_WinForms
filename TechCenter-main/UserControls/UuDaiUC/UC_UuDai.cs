using BLL;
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
using TechCenter_main.Utils;

namespace TechCenter_main.UserControls.UuDaiUC
{
    public partial class UC_UuDai : UserControl
    {
        private readonly BLL_UuDai bllUD = new BLL_UuDai();

        private List<DTO_UuDai> allUuDai = new List<DTO_UuDai>();

        private List<DTO_UuDai> filteredList = new List<DTO_UuDai>();

        private PaginationHelper pager;

        private bool allLoaded = false;

        private System.Windows.Forms.Timer searchTimer = new System.Windows.Forms.Timer();

        // Phân trang
        private const int DEFAULT_PAGE_SIZE = 10;
        private int _currentPage = 1;
        private int _pageSize = DEFAULT_PAGE_SIZE;

        public UC_UuDai()
        {
            InitializeComponent();

            dgvUuDai.AutoGenerateColumns = false;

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

        private bool isLoaded = false;
        private async void UC_UuDai_Load(object sender, EventArgs e)
        {
            LoadComboBoxFilters();

            dgvUuDai.Dock = DockStyle.None;
            dgvUuDai.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvUuDai.Left = 30;
            dgvUuDai.Top = 20;
            dgvUuDai.Width = this.Width - 60;
            dgvUuDai.Height = this.Height - 10;

            await LoadUuDai();

            isLoaded = true;
        }

        private void SetDatePickerEmpty(DateTimePicker dtp)
        {
            dtp.Format = DateTimePickerFormat.Custom;
            dtp.CustomFormat = " "; // Hiển thị rỗng
        }

        private void SetupDataGridView()
        {
            if (dgvUuDai.Columns.Count > 0)
            {
                dgvUuDai.Columns.Clear();
            }

            dgvUuDai.ReadOnly = true;
            dgvUuDai.ClipboardCopyMode = DataGridViewClipboardCopyMode.EnableWithoutHeaderText;

            dgvUuDai.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUuDai.RowHeadersVisible = false;
            dgvUuDai.BackgroundColor = Color.White;
            dgvUuDai.GridColor = Color.FromArgb(240, 242, 245);
            dgvUuDai.AdvancedCellBorderStyle.All = DataGridViewAdvancedCellBorderStyle.None;
            dgvUuDai.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            dgvUuDai.AdvancedCellBorderStyle.Left = DataGridViewAdvancedCellBorderStyle.None;
            dgvUuDai.AdvancedCellBorderStyle.Right = DataGridViewAdvancedCellBorderStyle.None;
            dgvUuDai.AdvancedCellBorderStyle.Top = DataGridViewAdvancedCellBorderStyle.None;
            dgvUuDai.AdvancedCellBorderStyle.Bottom = DataGridViewAdvancedCellBorderStyle.Single;

            dgvUuDai.AutoGenerateColumns = false;
            dgvUuDai.EnableHeadersVisualStyles = false;
            dgvUuDai.BorderStyle = BorderStyle.None;
            dgvUuDai.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUuDai.MultiSelect = false;

            // Header style
            dgvUuDai.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(245, 247, 250);
            dgvUuDai.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(60, 60, 60);
            dgvUuDai.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(245, 247, 250);
            dgvUuDai.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 10, FontStyle.Bold);
            dgvUuDai.ColumnHeadersHeight = 45;
            dgvUuDai.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvUuDai.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            // Row style
            dgvUuDai.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dgvUuDai.DefaultCellStyle.ForeColor = Color.FromArgb(40, 40, 40);
            dgvUuDai.DefaultCellStyle.SelectionBackColor = Color.FromArgb(210, 230, 255);
            dgvUuDai.DefaultCellStyle.SelectionForeColor = Color.FromArgb(40, 40, 40); // Để trùng màu nền Row để tô lại chữ các Col
            dgvUuDai.RowTemplate.Height = 100;
            dgvUuDai.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 250, 250);

            dgvUuDai.CellMouseEnter += (s, e) =>
            {
                if (e.RowIndex >= 0)
                    dgvUuDai.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(235, 245, 255);
            };

            dgvUuDai.CellMouseLeave += (s, e) =>
            {
                if (e.RowIndex >= 0)
                    dgvUuDai.Rows[e.RowIndex].DefaultCellStyle.BackColor =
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
            dgvUuDai.Columns.Add(colStt);

            // ===== Tên Chương trình =====
            dgvUuDai.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TenCTUD",
                Name = "TenCTUD",
                HeaderText = "Tên chương trình",
                Width = 200,
                ReadOnly = true,
                //AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                SortMode = DataGridViewColumnSortMode.NotSortable
            });

            dgvUuDai.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "PhanTramUuDai",
                Name = "PhanTramUuDai",
                HeaderText = "Ưu đãi (%)",
                Width = 130,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            dgvUuDai.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "NgayBatDau_UD",
                Name = "NgayBatDau_UD",
                HeaderText = "Ngày bắt đầu",
                Width = 200,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "dd/MM/yyyy",
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });

            dgvUuDai.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "NgayKetThuc_UD",
                Name = "NgayKetThuc_UD",
                HeaderText = "Ngày kết thúc",
                Width = 200,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "dd/MM/yyyy",
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });

            dgvUuDai.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "SoLuotToiDa",
                Name = "SoLuotToiDa",
                HeaderText = "Số lượt tối đa",
                Width = 150,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            dgvUuDai.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "SoLuotHienTai",
                Name = "SoLuotHienTai",
                HeaderText = "Số lượt hiện tại",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                Width = 170,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            dgvUuDai.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TrangThai_UD",
                Name = "TrangThai_UD",
                HeaderText = "Trạng thái",
                Width = 150,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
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
            dgvUuDai.Columns.Add(btnEdit);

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
            dgvUuDai.Columns.Add(btnDelete);

            // ===== Căn giữa header sau khi add đủ cột =====
            foreach (DataGridViewColumn col in dgvUuDai.Columns)
            {
                //col.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            dgvUuDai.DataBindingComplete += dgvUuDai_DataBindingComplete;
        }

        private void dgvUuDai_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            int baseIndex = (pager.CurrentPage - 1) * pager.PageSize;

            for (int i = 0; i < dgvUuDai.Rows.Count; i++)
            {
                dgvUuDai.Rows[i].Cells["STT"].Value = baseIndex + i + 1;
            }
        }

        private async Task LoadUuDai()
        {
            var result = bllUD.GetUuDaiByPage(pager.CurrentPage, pager.PageSize);

            dgvUuDai.DataSource = result.List;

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

        private void LoadComboBoxFilters()
        {
            // Khởi tạo ComboBox PageSize
            cboPageSize.Items.Clear();
            cboPageSize.Items.AddRange(new object[] { 10, 20, 50 }); // Các lựa chọn kích thước trang

            // Đặt giá trị mặc định là 10 (khớp với DEFAULT_PAGE_SIZE)
            cboPageSize.SelectedItem = DEFAULT_PAGE_SIZE;

            // Gắn sự kiện thay đổi lựa chọn
            cboPageSize.SelectedIndexChanged += cboPageSize_SelectedIndexChanged;

            // Trạng thái
            cboFilterTrangThai.Items.Clear();
            cboFilterTrangThai.Items.Add("Tất cả");
            cboFilterTrangThai.Items.Add("Đang diễn ra");
            cboFilterTrangThai.Items.Add("Đã kết thúc");
            cboFilterTrangThai.Items.Add("Sắp diễn ra");

            cboFilterTrangThai.SelectedIndexChanged += (s, e) => ApplyFilter();

            // Khoảng thời gian NGAYBATDAU_UD diễn ra
            cboFilterThoiGian.Items.Clear();
            cboFilterThoiGian.Items.Add("Tháng này");
            cboFilterThoiGian.Items.Add("Quý này");
            cboFilterThoiGian.Items.Add("Năm nay");

            cboFilterThoiGian.SelectedIndexChanged += (s, e) => ApplyFilter();

            var listTen = bllUD.GetAllUuDai()
                       .Select(x => x.TenCTUD)
                       .Distinct()
                       .ToList();

            cboFilterTrangThai.SelectedIndex = 0; // Tất cả
            cboFilterThoiGian.SelectedIndex = -1; // Chưa chọn thời gian
        }

        private bool isFiltering = false;
        private async void ApplyFilter()
        {
            isFiltering = !string.IsNullOrWhiteSpace(txtFilterTenUuDai.Text) || 
                (cboFilterTrangThai.SelectedItem != null && cboFilterTrangThai.Text != "Tất cả") ||
                cboFilterThoiGian.SelectedItem != null;

            // Load tất cả nếu chưa load lần nào
            if (!allLoaded)
            {
                allUuDai = bllUD.GetAllUuDai();
                allLoaded = true;
            }

            string keyword = txtFilterTenUuDai.Text.Trim().ToLower();
            string trangThai = cboFilterTrangThai.SelectedItem?.ToString() ?? cboFilterTrangThai.Text ?? "Tất cả";
            string thoiGian = cboFilterThoiGian.SelectedItem?.ToString() ?? cboFilterThoiGian.Text ?? "Tất cả";

            DateTime today = DateTime.Today;

            // ==== Tính khoảng thời gian lọc ====
            DateTime? start = null;
            DateTime? end = null;

            switch (thoiGian)
            {
                case "Tháng này":
                    start = new DateTime(today.Year, today.Month, 1);
                    end = start.Value.AddMonths(1).AddDays(-1);
                    break;

                case "Quý này":
                    int quarter = (today.Month - 1) / 3 + 1;
                    start = new DateTime(today.Year, (quarter - 1) * 3 + 1, 1);
                    end = start.Value.AddMonths(3).AddDays(-1);
                    break;

                case "Năm nay":
                    start = new DateTime(today.Year, 1, 1);
                    end = new DateTime(today.Year, 12, 31);
                    break;
            }

            // ==== BẮT ĐẦU LỌC ====
            var filtered = allUuDai.Where(ud =>
                (string.IsNullOrWhiteSpace(keyword) || (ud.TenCTUD ?? "").ToLower().Contains(keyword)) &&

                // Lọc trạng thái
                (trangThai == "Tất cả" || Normalize(ud.TrangThai_UD) == Normalize(trangThai)) &&

                // Lọc theo thời gian: NGAYBATDAU nằm trong khoảng đã chọn
                (!start.HasValue || (ud.NgayKetThuc_UD >= start.Value && ud.NgayBatDau_UD <= end.Value))
            ).ToList();

            // Cập nhật phân trang
            pager.SetPage(1);
            pager.Update(filtered.Count);

            // Lấy đúng số lượng theo trang
            var pageData = filtered
                .Skip((pager.CurrentPage - 1) * pager.PageSize)
                .Take(pager.PageSize)
                .ToList();

            dgvUuDai.DataSource = pageData;

            RenderPaginationNumbers();
        }

        private string Normalize(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            return s.Trim().Replace("\u00A0", "").ToLower();
        }

        // Định nghĩa delegate và event
        public event EventHandler OnThemUuDaiClicked;
        private void btnAddUuDai_Click(object sender, EventArgs e)
        {
            OnThemUuDaiClicked?.Invoke(this, EventArgs.Empty);
        }

        public event EventHandler<DTO_UuDai> OnSuaUuDaiClicked;

        private async void dgvUuDai_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string col = dgvUuDai.Columns[e.ColumnIndex].Name;

            // Lấy đúng DTO của dòng
            var dto = dgvUuDai.Rows[e.RowIndex].DataBoundItem as DTO_UuDai;
            if (dto == null)
            {
                MessageBox.Show("Không lấy được dữ liệu ưu đãi.");
                return;
            }

            int idUuDai = dto.Id_UuDai;

            if (col == "btnEdit")
            {
                var ud = bllUD.GetUDById(idUuDai);
                if (ud == null)
                {
                    MessageBox.Show("Không tìm thấy ưu đãi!");
                    return;
                }

                // CHẶN ƯU ĐÃI ĐÃ KẾT THÚC
                if (Normalize(ud.TrangThai_UD) == Normalize("Đã kết thúc"))
                {
                    MessageBox.Show(
                        "Ưu đãi đã kết thúc nên không thể chỉnh sửa!",
                        "Không thể sửa",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                // CHỈ CHO PHÉP SỬA KHI CHƯA KẾT THÚC
                OnSuaUuDaiClicked?.Invoke(this, ud);
            }
            else if (col == "btnDelete")
            {
                if (MessageBox.Show($"Bạn có chắc muốn xóa chương trình \"{dto.TenCTUD}\"?",
                    "Xóa", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    bool ok = new BLL_UuDai().DeleteUuDai(idUuDai);
                    if (ok)
                        await LoadUuDai();
                    else
                        MessageBox.Show("Chương trình đang diễn ra. Không thể xóa!\r\n" +
                            "Bạn có muốn chuyển ưu đãi sang trạng thái \"Đã kết thúc\" không?\r\n");
                }
            }
        }

        private void dgvUuDai_CellMouseMove(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvUuDai.Columns[e.ColumnIndex].Name == "TrangThai")
            {
                dgvUuDai.Cursor = Cursors.Hand;
            }
            else
            {
                dgvUuDai.Cursor = Cursors.Default;
            }
        }

        private void dgvUuDai_CellToolTipTextNeeded(object sender, DataGridViewCellToolTipTextNeededEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvUuDai.Columns[e.ColumnIndex].Name == "TrangThai")
            {
                e.ToolTipText = "Thay đổi trạng thái";
            }
        }

        // ===== PHÂN TRANG =====
        private async void cboPageSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (int.TryParse(cboPageSize.SelectedItem.ToString(), out int size))
            {
                pager.SetPageSize(size);
                await LoadUuDai();
            }
        }

        private async void btnPaging_Click(object sender, EventArgs e)
        {
            var btn = (Button)sender;

            if (btn == btnTrangDau) pager.GoToFirst();
            else if (btn == btnTrangTruoc) pager.GoToPrev();
            else if (btn == btnTrangSau) pager.GoToNext();
            else if (btn == btnTrangCuoi) pager.GoToLast();

            // Phân trang khi đang lọc
            if (isFiltering)
            {
                string keyword = txtFilterTenUuDai.Text.Trim().ToLower();
                string trangThai = cboFilterTrangThai.SelectedItem?.ToString();
                string thoiGian = cboFilterThoiGian.SelectedItem?.ToString();

                // Tính thời gian
                DateTime today = DateTime.Today;
                DateTime? start = null;
                DateTime? end = null;

                switch (thoiGian)
                {
                    case "Tháng này":
                        start = new DateTime(today.Year, today.Month, 1);
                        end = start.Value.AddMonths(1).AddDays(-1);
                        break;

                    case "Quý này":
                        int quarter = (today.Month - 1) / 3 + 1;
                        start = new DateTime(today.Year, (quarter - 1) * 3 + 1, 1);
                        end = start.Value.AddMonths(3).AddDays(-1);
                        break;

                    case "Năm nay":
                        start = new DateTime(today.Year, 1, 1);
                        end = new DateTime(today.Year, 12, 31);
                        break;
                }

                // Filter giống ApplyFilter (nhưng KHÔNG reset trang)
                var filtered = allUuDai.Where(ud =>
                    (string.IsNullOrWhiteSpace(keyword) || (ud.TenCTUD ?? "").ToLower().Contains(keyword)) &&
                    (trangThai == "Tất cả" || Normalize(ud.TrangThai_UD) == Normalize(trangThai)) &&
                    (!start.HasValue || (ud.NgayKetThuc_UD >= start.Value && ud.NgayBatDau_UD <= end.Value))
                ).ToList();

                int skip = (pager.CurrentPage - 1) * pager.PageSize;

                var pageData = filtered
                    .Skip(skip)
                    .Take(pager.PageSize)
                    .ToList();

                dgvUuDai.DataSource = pageData;
                RenderPaginationNumbers();
                return;
            }

            // Không lọc thì chạy DB
            await LoadUuDai();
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
                        _ = LoadUuDai();

                    RenderPaginationNumbers(); // Cập nhật lại số trang
                };

                fblPagingNumbers.Controls.Add(btn);
            }
        }

        private void txtFilterTenUuDai_TextChanged(object sender, EventArgs e)
        {
            pager.SetPage(1);
            searchTimer.Stop();
            searchTimer.Start();
        }

        private void cboFilterTrangThai_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!isLoaded) return;

            pager.SetPage(1);
            ApplyFilter();
        }

        private void cboFilterThoiGian_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!isLoaded) return;

            pager.SetPage(1);
            ApplyFilter();
        }
    }
}
