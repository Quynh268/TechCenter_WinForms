using BLL;
using DAL;
using DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TechCenter_main.Utils;

namespace TechCenter_main.UserControls.DangKy_ThanhToanUC
{
    public partial class UC_BienLai : UserControl
    {
        private readonly BLL_HoaDon bllHD = new BLL_HoaDon();

        private List<DTO_HoaDon> allBienLai = new List<DTO_HoaDon>();

        private PaginationHelper pager;

        private System.Windows.Forms.Timer searchTimer = new System.Windows.Forms.Timer();

        // Phân trang
        private const int DEFAULT_PAGE_SIZE = 10;
        private int _currentPage = 1;
        private int _pageSize = DEFAULT_PAGE_SIZE;

        public UC_BienLai()
        {
            InitializeComponent();

            dtpFilterNgayDangKy.CustomFormat = "";
            dtpFilterNgayDangKy.Format = DateTimePickerFormat.Custom;

            dgvBienLai.AutoGenerateColumns = false;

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

        private async void UC_BienLai_Load(object sender, EventArgs e)
        {
            LoadBienLai();

            LoadComboBoxFilters();

            dgvBienLai.Dock = DockStyle.None;
            dgvBienLai.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvBienLai.Left = 30;
            dgvBienLai.Top = 20;
            dgvBienLai.Width = this.Width - 60;
            dgvBienLai.Height = this.Height - 10;

            await LoadBienLai();
        }

        private void SetupDataGridView()
        {
            if (dgvBienLai.Columns.Count > 0)
            {
                dgvBienLai.Columns.Clear();
            }

            dgvBienLai.ReadOnly = true;
            dgvBienLai.ClipboardCopyMode = DataGridViewClipboardCopyMode.EnableWithoutHeaderText;

            dgvBienLai.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBienLai.RowHeadersVisible = false;
            dgvBienLai.BackgroundColor = Color.White;
            dgvBienLai.GridColor = Color.FromArgb(240, 242, 245);
            dgvBienLai.AdvancedCellBorderStyle.All = DataGridViewAdvancedCellBorderStyle.None;
            dgvBienLai.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            dgvBienLai.AdvancedCellBorderStyle.Left = DataGridViewAdvancedCellBorderStyle.None;
            dgvBienLai.AdvancedCellBorderStyle.Right = DataGridViewAdvancedCellBorderStyle.None;
            dgvBienLai.AdvancedCellBorderStyle.Top = DataGridViewAdvancedCellBorderStyle.None;
            dgvBienLai.AdvancedCellBorderStyle.Bottom = DataGridViewAdvancedCellBorderStyle.Single;

            dgvBienLai.AutoGenerateColumns = false;
            dgvBienLai.EnableHeadersVisualStyles = false;
            dgvBienLai.BorderStyle = BorderStyle.None;
            dgvBienLai.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBienLai.MultiSelect = false;

            // Header style
            dgvBienLai.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(245, 247, 250);
            dgvBienLai.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(60, 60, 60);
            dgvBienLai.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(245, 247, 250);
            dgvBienLai.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 10, FontStyle.Bold);
            dgvBienLai.ColumnHeadersHeight = 45;
            dgvBienLai.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvBienLai.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            // Row style
            dgvBienLai.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dgvBienLai.DefaultCellStyle.ForeColor = Color.FromArgb(40, 40, 40);
            dgvBienLai.DefaultCellStyle.SelectionBackColor = Color.FromArgb(210, 230, 255);
            dgvBienLai.DefaultCellStyle.SelectionForeColor = Color.FromArgb(40, 40, 40); // Để trùng màu nền Row để tô lại chữ các Col
            dgvBienLai.RowTemplate.Height = 100;
            dgvBienLai.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 250, 250);

            dgvBienLai.CellMouseEnter += (s, e) =>
            {
                if (e.RowIndex >= 0)
                    dgvBienLai.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(235, 245, 255);
            };

            dgvBienLai.CellMouseLeave += (s, e) =>
            {
                if (e.RowIndex >= 0)
                    dgvBienLai.Rows[e.RowIndex].DefaultCellStyle.BackColor =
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
            dgvBienLai.Columns.Add(colStt);

            // ===== Cột ẩn Id hóa đơn =====
            dgvBienLai.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "IdHoaDon",
                Name = "IdHoaDon",
                HeaderText = "Id Hóa đơn",
                Visible = false,
                Width = 125,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });

            // ===== Mã Hóa Đơn =====
            dgvBienLai.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "MaHoaDon",
                Name = "MaHoaDon",
                HeaderText = "Mã Hóa đơn",
                Width = 150,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });

            // ===== Id Học viên =====
            dgvBienLai.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "IdHocVien",
                HeaderText = "Id Học viên",
                Name = "IdHocVien",
                Width = 125,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });

            // ===== Id Lớp học =====
            dgvBienLai.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "Id_LopHoc",
                HeaderText = "Id lớp học",
                Name = "Id_LopHoc",
                Width = 120,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });

            // ==== Họ tên ====
            dgvBienLai.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "TenHocVien",
                Name = "TenHocVien",
                HeaderText = "Họ và tên",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });

            // ===== EMAIL =====
            dgvBienLai.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "Email",
                Name = "Email",
                HeaderText = "Email",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });

            // ==== Ngày tạo ====
            dgvBienLai.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "NgayTao",
                Name = "NgayTao",
                HeaderText = "Ngày tạo",
                Width = 120,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "dd/MM/yyyy",
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });

            // ==== Ưu đãi (ẩn) ====
            dgvBienLai.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "IdUuDai",
                Name = "IdUuDai",
                Visible = false
            });

            // ==== Số tiền giảm ====
            dgvBienLai.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "SoTienGiam",
                Name = "SoTienGiam",
                HeaderText = "Số tiền giảm",
                Width = 150,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });

            // ==== Tổng tiền ====
            dgvBienLai.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "TongTien",
                Name = "TongTien",
                HeaderText = "Tổng tiền",
                Width = 150,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });

            // ==== Trạng thái ====
            dgvBienLai.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "TrangThai",
                HeaderText = "Trạng thái",
                Name = "TrangThai",
                Width = 170,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });

            // ===== Căn giữa header sau khi add đủ cột =====
            foreach (DataGridViewColumn col in dgvBienLai.Columns)
            {
                //col.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            dgvBienLai.CellFormatting += dgvBienLai_CellFormatting;
            dgvBienLai.DataBindingComplete += dgvBienLai_DataBindingComplete;
        }

        private void dgvBienLai_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            //if (dgvHocVien.Columns["STT"] == null) return;

            int baseIndex = (pager.CurrentPage - 1) * pager.PageSize;

            for (int i = 0; i < dgvBienLai.Rows.Count; i++)
            {
                dgvBienLai.Rows[i].Cells["STT"].Value = baseIndex + i + 1;
            }
        }

        private void dgvBienLai_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvBienLai.Columns[e.ColumnIndex].DataPropertyName == "TrangThai")
            {
                string status = e.Value?.ToString().Trim();

                if (status == "Đã thanh toán")
                {
                    e.CellStyle.ForeColor = Color.FromArgb(0, 153, 0);   // xanh
                }
                else if (status == "Chưa thanh toán")
                {
                    e.CellStyle.ForeColor = Color.FromArgb(220, 53, 69); // đỏ
                }
            }
        }

        private async void dgvBienLai_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string col = dgvBienLai.Columns[e.ColumnIndex].Name;

            // Lấy đúng DTO của dòng
            var dto = dgvBienLai.Rows[e.RowIndex].DataBoundItem as DTO_HoaDon;
            if (dto == null)
            {
                MessageBox.Show("Không lấy được dữ liệu biên lai.");
                return;
            }
        }

        private void dgvBienLai_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string colName = dgvBienLai.Columns[e.ColumnIndex].DataPropertyName;

            if (colName != "TrangThai") return;

            string trangThai = dgvBienLai.Rows[e.RowIndex].Cells["TrangThai"].Value?.ToString();

            if (trangThai == "Đã thanh toán")
            {
                MessageBox.Show("Hóa đơn này đã thanh toán rồi!");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Xác nhận học viên đã thanh toán hóa đơn này?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result != DialogResult.Yes) return;

            XacNhanThanhToan(e.RowIndex);
        }

        //private void XacNhanThanhToan(int rowIndex)
        //{
        //    try
        //    {
        //        int idHD = Convert.ToInt32(dgvBienLai.Rows[rowIndex].Cells["IdHoaDon"].Value);
        //        int idHV = Convert.ToInt32(dgvBienLai.Rows[rowIndex].Cells["IdHocVien"].Value);
        //        int idLop = Convert.ToInt32(dgvBienLai.Rows[rowIndex].Cells["Id_LopHoc"].Value);

        //        object rawUuDai = dgvBienLai.Rows[rowIndex].Cells["IdUuDai"].Value;

        //        int? idUuDai = null;

        //        if (rawUuDai != DBNull.Value)
        //        {
        //            int tmp = Convert.ToInt32(rawUuDai);
        //            if (tmp > 0)   // Chỉ nhận nếu > 0
        //                idUuDai = tmp;
        //        }

        //        decimal soTienGiam = Convert.ToDecimal(dgvBienLai.Rows[rowIndex].Cells["SoTienGiam"].Value);
        //        decimal tongTien = Convert.ToDecimal(dgvBienLai.Rows[rowIndex].Cells["TongTien"].Value);

        //        var dalHD = new DAL_HoaDon();
        //        var dalDK = new DAL_DangKyLop();
        //        var dalLop = new DAL_LopHoc();

        //        // Cập nhật hóa đơn
        //        dalHD.CapNhatTrangThai(idHD, "Đã thanh toán");

        //        // Thêm vào DANGKYLOP
        //        int idDK = dalDK.ThemDangKy_HoaDon(idHV, idLop, idUuDai, soTienGiam, tongTien);

        //        if (idDK <= 0)
        //        {
        //            MessageBox.Show("Không thể thêm vào bảng DANGKYLOP!", "Lỗi");
        //            return;
        //        }

        //        // Cập nhật sĩ số
        //        dalLop.TangSiSo(idLop);

        //        MessageBox.Show("Xác nhận thanh toán thành công!");

        //        LoadBienLai();
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show("Lỗi khi xác nhận thanh toán:\n" + ex.Message);
        //    }
        //}
        private void XacNhanThanhToan(int rowIndex)
        {
            int idHD = Convert.ToInt32(dgvBienLai.Rows[rowIndex].Cells["IdHoaDon"].Value);

            var dalHD = new DAL_HoaDon();

            // LẤY TRẠNG THÁI TRƯỚC
            string trangThaiCu = dalHD.GetTrangThai(idHD);

            if (trangThaiCu == "Đã thanh toán")
            {
                MessageBox.Show("Hóa đơn đã được thanh toán trước đó!");
                return;
            }

            // UPDATE TRẠNG THÁI
            dalHD.CapNhatTrangThai(idHD, "Đã thanh toán");

            // XỬ LÝ ĐĂNG KÝ
            int idHV = Convert.ToInt32(dgvBienLai.Rows[rowIndex].Cells["IdHocVien"].Value);
            int idLop = Convert.ToInt32(dgvBienLai.Rows[rowIndex].Cells["Id_LopHoc"].Value);

            int? idUuDai = null;

            var dalDK = new DAL_DangKyLop();
            var dalLop = new DAL_LopHoc();

            decimal soTienGiam = Convert.ToDecimal(dgvBienLai.Rows[rowIndex].Cells["SoTienGiam"].Value);
            decimal tienSauGiam = Convert.ToDecimal(dgvBienLai.Rows[rowIndex].Cells["TongTien"].Value);

            decimal tienGoc = tienSauGiam + soTienGiam;

            dalDK.ThemDangKy_HoaDon(
                idHV,
                idLop,
                idUuDai,
                soTienGiam,
                tienGoc
            );

            dalLop.TangSiSo(idLop);

            MessageBox.Show("Xác nhận thanh toán thành công!");

            LoadBienLai();
        }


        private void dgvBienLai_CellMouseMove(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvBienLai.Columns[e.ColumnIndex].Name == "TrangThai")
            {
                dgvBienLai.Cursor = Cursors.Hand;
            }
            else
            {
                dgvBienLai.Cursor = Cursors.Default;
            }
        }

        private void dgvBienLai_CellToolTipTextNeeded(object sender, DataGridViewCellToolTipTextNeededEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvBienLai.Columns[e.ColumnIndex].Name == "TrangThai")
            {
                e.ToolTipText = "Thay đổi trạng thái thanh toán";
            }
        }

        private async Task LoadBienLai()
        {
            //DAL_HoaDon dal = new DAL_HoaDon();
            //dgvBienLai.DataSource = dal.LayDanhSachHoaDon();
            var result = bllHD.GetBienLaiByPage(pager.CurrentPage, pager.PageSize);

            dgvBienLai.DataSource = result.List;

            pager.Update(result.TotalRecords);

            RenderPaginationNumbers();
        }

        private void LoadComboBoxFilters()
        {
            // PageSize
            cboPageSize.Items.Clear();
            cboPageSize.Items.AddRange(new object[] { 10, 20, 50 });
            cboPageSize.SelectedItem = DEFAULT_PAGE_SIZE;
            cboPageSize.SelectedIndexChanged += cboPageSize_SelectedIndexChanged;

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

        private bool isFiltering = false;
        private void ApplyFilter()
        {
            string keyword = txtSearchEmail.Text.Trim().ToLower();
            string selectedKhoaHoc = cboFilterTenKhoaHoc.SelectedItem?.ToString();

            bool isEmpty =
                string.IsNullOrWhiteSpace(keyword) &&
                (selectedKhoaHoc == "Tất cả");

            // Reset về paging nếu không lọc gì
            if (isEmpty)
            {
                isFiltering = false;
                _ = LoadBienLai();
                return;
            }

            // Lần đầu lọc -> load full list từ DB
            if (!isFiltering)
            {
                isFiltering = true;
                allBienLai = bllHD.GetAllBienLai();  // lấy toàn bộ để lọc client
            }

            var filtered = allBienLai.Where(bl =>
                // Lọc email
                (string.IsNullOrWhiteSpace(keyword)
                    || (bl.TaiKhoan?.Email).ToLower().Contains(keyword)
                )
                &&
                // Lọc tên khóa học
                (selectedKhoaHoc == "Tất cả"
                    || (bl.TenKhoaHoc ?? "") == selectedKhoaHoc
                )
            ).ToList();

            pager.Update(filtered.Count);

            if (pager.CurrentPage > pager.GetTotalPages())
                pager.SetPage(1);

            RenderPaginationNumbers();

            var pageData = filtered
                .Skip((pager.CurrentPage - 1) * pager.PageSize)
                .Take(pager.PageSize)
                .ToList();

            dgvBienLai.DataSource = pageData;
        }

        private void btnXacNhanThanhToan_Click(object sender, EventArgs e)
        {
            if (dgvBienLai.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn hóa đơn");
                return;
            }

            try
            {
                int idHoaDon = Convert.ToInt32(dgvBienLai.CurrentRow.Cells["IdHoaDon"].Value);
                int idHV = Convert.ToInt32(dgvBienLai.CurrentRow.Cells["IdHocVien"].Value);
                int idLop = Convert.ToInt32(dgvBienLai.CurrentRow.Cells["Id_LopHoc"].Value);

                int? idUuDai = dgvBienLai.CurrentRow.Cells["IdUuDai"].Value == DBNull.Value
                               ? null
                               : Convert.ToInt32(dgvBienLai.CurrentRow.Cells["IdUuDai"].Value);

                decimal soTienGiam = Convert.ToDecimal(dgvBienLai.CurrentRow.Cells["SoTienGiam"].Value);
                decimal tongTien = Convert.ToDecimal(dgvBienLai.CurrentRow.Cells["TongTien"].Value);

                DAL_HoaDon dalHD = new DAL_HoaDon();
                DAL_DangKyLop dalDK = new DAL_DangKyLop();
                DAL_LopHoc dalLop = new DAL_LopHoc();

                // Cập nhật hóa đơn
                dalHD.CapNhatTrangThai(idHoaDon, "Đã thanh toán");

                // Chỉ INSERT nếu chưa có bản ghi đăng ký
                string trangThaiCu = dalHD.GetTrangThai(idHoaDon);

                dalHD.CapNhatTrangThai(idHoaDon, "Đã thanh toán");

                // Chỉ thêm đăng ký nếu hóa đơn CHƯA từng được thanh toán
                if (trangThaiCu == "Chưa thanh toán")
                {
                    dalDK.ThemDangKy_HoaDon(idHV, idLop, idUuDai, soTienGiam, tongTien);
                    dalLop.TangSiSo(idLop);
                }


                MessageBox.Show("Xác nhận thanh toán thành công!");
                LoadBienLai();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xử lý thanh toán: " + ex.Message);
            }
        }

        // ===== PHÂN TRANG =====
        private async void cboPageSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (int.TryParse(cboPageSize.SelectedItem.ToString(), out int size))
            {
                pager.SetPageSize(size);
                await LoadBienLai();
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

                var filtered = allBienLai.Where(bl =>
                    (string.IsNullOrEmpty(keyword)
                    || (bl.TenHocVien ?? "").ToLower().Contains(keyword)
                    || ((bl.TaiKhoan?.Email) ?? "").ToLower().Contains(keyword))
                ).ToList();

                int skip = (pager.CurrentPage - 1) * pager.PageSize;
                var pageData = filtered.Skip(skip).Take(pager.PageSize).ToList();

                dgvBienLai.DataSource = pageData;
                RenderPaginationNumbers();
                return;
            }

            // Không lọc thì chạy DB
            await LoadBienLai();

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
                        _ = LoadBienLai();

                    RenderPaginationNumbers(); // Cập nhật lại số trang
                };

                fblPagingNumbers.Controls.Add(btn);
            }
        }

        private void btnXuatFile_Click(object sender, EventArgs e)
        {

        }
    }
}
