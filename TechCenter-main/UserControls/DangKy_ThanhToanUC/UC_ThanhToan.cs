using BLL;
using CloudinaryDotNet.Actions;
using DTO;
using System.IO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QRCoder;
using QuestPDF.Fluent;
using System.Xml.XPath;
using TechCenter_main.Services.QR;
using System.Diagnostics;

namespace TechCenter_main.UserControls.DangKy_ThanhToanUC
{
    public partial class UC_ThanhToan : UserControl
    {
        BLL_DangKyLop bllDKL = new BLL_DangKyLop();
        BLL_HoaDon bllHD = new BLL_HoaDon();
        BLL_LopHoc bllLH = new BLL_LopHoc();

        private string selectedMethod = "";

        private enum PayType
        {
            None,
            TienMat,
            ChuyenKhoan
        }

        private PayType selectedType = PayType.None;

        public UC_ThanhToan()
        {
            InitializeComponent();

            btnXuatBienLai.Enabled = false;

            // Disable nút xác nhận trước
            btnXuatBienLai.Enabled = false;

            // Gán sự kiện Click cho TienMat
            AddClickEvent(tblTienMat, (s, e) => ChonPhuongThuc("TIENMAT"));

            // Gán sự kiện Click cho ChuyenKhoan
            AddClickEvent(tblChuyenKhoan, (s, e) => ChonPhuongThuc("CHUYENKHOAN"));
        }

        public event EventHandler? OnBackClicked;
        private void btnBack_Click(object sender, EventArgs e)
        {
            OnBackClicked?.Invoke(this, EventArgs.Empty);
        }

        public void LoadData(DTO_DangKy dto)
        {
            if (dto == null) return;

            // ----- Học viên -----
            lblGiaTriHoTenHV.Text = dto.HoTenHV;
            lblGiaTriEmailHV.Text = dto.Email;

            lblGiaTriNgaySinh.Text = dto.NgaySinhHV.HasValue ? dto.NgaySinhHV.Value.ToString("dd/MM/yyyy") : "";

            // ----- Khóa học -----
            lblTenKhoaHoc.Text = dto.TenKhoaHoc;
            lblLopHocHienThi.Text = dto.TenLopHocHienThi;

            // ----- Giá tiền -----
            lblGiaTriHocPhi.Text = dto.TongTien.ToString("N0") + " VND";
            lblGiaTriGiamGia.Text = dto.SoTienGiam.ToString("N0") + " VND";

            decimal total = dto.TongTien - dto.SoTienGiam;
            lblTongTien.Text = total.ToString("N0") + " VND";

            _currentDto = dto;
        }

        private void ChonPhuongThuc(string loai)
        {
            selectedMethod = loai;

            tblTienMat.BackColor = (loai == "TIENMAT")
                ? Color.FromArgb(232, 241, 255)
                : Color.White;

            tblChuyenKhoan.BackColor = (loai == "CHUYENKHOAN")
                ? Color.FromArgb(232, 241, 255)
                : Color.White;

            btnXuatBienLai.Enabled = true;
        }

        // ===== ĐỔI GIAO DIỆN PANEL PTTT ĐƯỢC CHỌN =====
        private void Highlight(TableLayoutPanel tbl, bool selected)
        {
            tbl.BackColor = selected ? Color.FromArgb(230, 243, 255) : Color.White;

            tbl.Padding = selected ? new Padding(2) : new Padding(1);
            tbl.BackColor = selected ? Color.FromArgb(232, 244, 255) : Color.White;

            tbl.BorderStyle = selected ? BorderStyle.FixedSingle : BorderStyle.None;
        }

        private string GenerateMaHD(int idHv)
        {
            string time = DateTime.Now.ToString("yyyyMMddHHmmss");
            return $"HD{idHv}{time}";
        }

        private DTO_DangKy? _currentDto;
        public event EventHandler OnXuatBienLaiXong;
        private async void btnXuatBienLai_Click(object sender, EventArgs e)
        {
            if (selectedMethod == "")
            {
                MessageBox.Show("Vui lòng chọn phương thức thanh toán!",
                     "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DTO_DangKy dto = _currentDto;
            if (dto == null)
            {
                MessageBox.Show("Thiếu dữ liệu đăng ký!", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DateTime thoiDiemTao = DateTime.Now;
            DateTime hanThanhToan = thoiDiemTao.AddMinutes(15);

            // Tạo mã hóa đơn
            string maHD = GenerateMaHD(dto.Id_HocVien);

            decimal soTienPhaiTra = Math.Max(0, dto.TongTien - dto.SoTienGiam);

            // Lưu hóa đơn (chưa thanh toán)
            int idHD = bllHD.ThemHoaDon(
                maHD,
                dto.Id_HocVien,
                dto.Id_LopHoc,
                soTienPhaiTra,
                "Chưa thanh toán",
                selectedMethod == "CHUYENKHOAN" ? "Thanh toán chuyển khoản" : "Thanh toán tiền mặt"
            );

            if (idHD <= 0)
            {
                MessageBox.Show("Không thể tạo hóa đơn!", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Xuất PDF biên lai
            try
            {

                byte[] qrBytes = Array.Empty<byte>();

                if (selectedMethod == "CHUYENKHOAN")
                {
                    var vietQr = new VietQrService();

                    qrBytes = await vietQr.CreateQrImage(
                        bankBin: "970436",
                        accountNo: "1031822163",
                        accountName: "TRAN THI DIEM QUYNH",
                        amount: soTienPhaiTra,
                        description: $"HP-{maHD}"
                    );

                }

                var doc = new ReceiptDocument
                {
                    MaHoaDon = maHD,
                    TenHocVien = dto.HoTenHV,
                    Email = dto.Email,
                    NgaySinh = dto.NgaySinhHV?.ToString("dd/MM/yyyy"),
                    TenKhoaHoc = dto.TenKhoaHoc,
                    LopHoc = dto.TenLopHocHienThi,

                    HocPhiGoc = dto.TongTien,
                    SoTienGiam = dto.SoTienGiam,
                    TongTienThanhToan = soTienPhaiTra,

                    PhuongThuc = selectedMethod,
                    QRCodeBytes = qrBytes,

                    HanThanhToan = hanThanhToan,

                    GhiChuQR = "Quét mã để chuyển khoản. Thanh toán xong chờ admin xác nhận."
                };

                File.WriteAllBytes($"BienLai_{maHD}.pdf", doc.GeneratePdf());
                Process.Start(new ProcessStartInfo { FileName = $"BienLai_{maHD}.pdf", UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xuất PDF: " + ex.Message);
            }

            MessageBox.Show("Xuất biên lai thành công!", "Thành công",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Trở về UC_BienLai
            OnXuatBienLaiXong?.Invoke(this, EventArgs.Empty);
        }

        private void AddClickEvent(Control parent, EventHandler action)
        {
            parent.Click += action; // Panel cha

            foreach (Control c in parent.Controls)
            {
                c.Click += action;  // All control con
                AddClickEventRecursive(c, action); // Nếu control con còn chứa control con nữa
            }
        }

        private void AddClickEventRecursive(Control ctrl, EventHandler action)
        {
            foreach (Control child in ctrl.Controls)
            {
                child.Click += action;
                AddClickEventRecursive(child, action);
            }
        }


    }
}
