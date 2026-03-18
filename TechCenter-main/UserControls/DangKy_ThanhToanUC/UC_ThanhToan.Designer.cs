namespace TechCenter_main.UserControls.DangKy_ThanhToanUC
{
    partial class UC_ThanhToan
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UC_ThanhToan));
            lblTitle = new Label();
            tblHeader = new TableLayoutPanel();
            btnBack = new Button();
            tableLayoutPanel1 = new TableLayoutPanel();
            tblMainContent = new TableLayoutPanel();
            tblThongTinDangKy = new TableLayoutPanel();
            tblThongTinKhoaHoc = new TableLayoutPanel();
            lblThongTinKhoaHoc = new Label();
            tblTongTinKhoaHoc = new TableLayoutPanel();
            panelDivider2 = new Panel();
            tblThongTinKhoaVaLop = new TableLayoutPanel();
            lblTenKhoaHoc = new Label();
            lblLopHocHienThi = new Label();
            lblLopHoc = new Label();
            lblKhoaHoc = new Label();
            panelDivider1 = new Panel();
            tblThongTinTienBac = new TableLayoutPanel();
            lblGiamGia = new Label();
            lblGiaTriGiamGia = new Label();
            lblHocPhiGoc = new Label();
            lblGiaTriHocPhi = new Label();
            tblTongThanhToan = new TableLayoutPanel();
            lblTongTien = new Label();
            lblTongThanhToan = new Label();
            tblThongTinHocVien = new TableLayoutPanel();
            lblThongTinHocVien = new Label();
            tblChonThongTin = new TableLayoutPanel();
            tblChonKhoaVaLop = new TableLayoutPanel();
            lblGiaTriNgaySinh = new Label();
            lblGiaTriHoTenHV = new Label();
            lblNgaySinh = new Label();
            lblHoTenHV = new Label();
            fblThongTinEmailHocVien = new FlowLayoutPanel();
            lblEmailHV = new Label();
            lblGiaTriEmailHV = new Label();
            tblPhuongThucThanhToan = new TableLayoutPanel();
            lblPhuongThucThanhToan = new Label();
            tblLuaChonPTTT = new TableLayoutPanel();
            tblChuyenKhoan = new TableLayoutPanel();
            picIconChuyenKhoan = new PictureBox();
            tblTextChuyenKhoan = new TableLayoutPanel();
            lblTitleChuyenKhoan = new Label();
            lblSubChuyenKhoan = new Label();
            tblTienMat = new TableLayoutPanel();
            picIconTienMat = new PictureBox();
            tblTextTienMat = new TableLayoutPanel();
            lblTitleTienMat = new Label();
            lblSubTienMat = new Label();
            btnXuatBienLai = new Button();
            tblCanhBaoLuuY = new TableLayoutPanel();
            tblLuuY = new TableLayoutPanel();
            picIconCanhBao = new PictureBox();
            lblLuuY = new Label();
            panel1 = new Panel();
            tblHeader.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            tblMainContent.SuspendLayout();
            tblThongTinDangKy.SuspendLayout();
            tblThongTinKhoaHoc.SuspendLayout();
            tblTongTinKhoaHoc.SuspendLayout();
            tblThongTinKhoaVaLop.SuspendLayout();
            tblThongTinTienBac.SuspendLayout();
            tblTongThanhToan.SuspendLayout();
            tblThongTinHocVien.SuspendLayout();
            tblChonThongTin.SuspendLayout();
            tblChonKhoaVaLop.SuspendLayout();
            fblThongTinEmailHocVien.SuspendLayout();
            tblPhuongThucThanhToan.SuspendLayout();
            tblLuaChonPTTT.SuspendLayout();
            tblChuyenKhoan.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picIconChuyenKhoan).BeginInit();
            tblTextChuyenKhoan.SuspendLayout();
            tblTienMat.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picIconTienMat).BeginInit();
            tblTextTienMat.SuspendLayout();
            tblCanhBaoLuuY.SuspendLayout();
            tblLuuY.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picIconCanhBao).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.Location = new Point(30, 20);
            lblTitle.Margin = new Padding(30, 20, 0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(417, 54);
            lblTitle.TabIndex = 4;
            lblTitle.Text = "THANH TOÁN HỌC PHÍ";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tblHeader
            // 
            tblHeader.BackColor = SystemColors.Control;
            tblHeader.ColumnCount = 2;
            tblHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 80F));
            tblHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tblHeader.Controls.Add(btnBack, 0, 0);
            tblHeader.Controls.Add(lblTitle, 0, 0);
            tblHeader.Dock = DockStyle.Fill;
            tblHeader.Location = new Point(3, 3);
            tblHeader.Name = "tblHeader";
            tblHeader.RowCount = 1;
            tblHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblHeader.Size = new Size(1166, 74);
            tblHeader.TabIndex = 1;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.FromArgb(36, 107, 253);
            btnBack.Cursor = Cursors.Hand;
            btnBack.Dock = DockStyle.Bottom;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 12F);
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(962, 15);
            btnBack.Margin = new Padding(30, 3, 30, 3);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(174, 56);
            btnBack.TabIndex = 6;
            btnBack.Text = "Trở về";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(tblHeader, 0, 0);
            tableLayoutPanel1.Controls.Add(tblMainContent, 0, 1);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Font = new Font("Segoe UI", 10F);
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 3;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 80F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 85F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 15F));
            tableLayoutPanel1.Size = new Size(1172, 757);
            tableLayoutPanel1.TabIndex = 1;
            // 
            // tblMainContent
            // 
            tblMainContent.ColumnCount = 2;
            tblMainContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            tblMainContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tblMainContent.Controls.Add(tblThongTinDangKy, 0, 0);
            tblMainContent.Controls.Add(tblPhuongThucThanhToan, 1, 0);
            tblMainContent.Dock = DockStyle.Fill;
            tblMainContent.Location = new Point(3, 85);
            tblMainContent.Margin = new Padding(3, 5, 3, 3);
            tblMainContent.Name = "tblMainContent";
            tblMainContent.RowCount = 1;
            tblMainContent.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblMainContent.Size = new Size(1166, 567);
            tblMainContent.TabIndex = 3;
            // 
            // tblThongTinDangKy
            // 
            tblThongTinDangKy.BackColor = SystemColors.Control;
            tblThongTinDangKy.ColumnCount = 1;
            tblThongTinDangKy.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblThongTinDangKy.Controls.Add(tblThongTinKhoaHoc, 0, 1);
            tblThongTinDangKy.Controls.Add(tblThongTinHocVien, 0, 0);
            tblThongTinDangKy.Dock = DockStyle.Fill;
            tblThongTinDangKy.Location = new Point(3, 3);
            tblThongTinDangKy.Name = "tblThongTinDangKy";
            tblThongTinDangKy.RowCount = 2;
            tblThongTinDangKy.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblThongTinDangKy.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblThongTinDangKy.Size = new Size(693, 561);
            tblThongTinDangKy.TabIndex = 0;
            // 
            // tblThongTinKhoaHoc
            // 
            tblThongTinKhoaHoc.BackColor = Color.White;
            tblThongTinKhoaHoc.ColumnCount = 1;
            tblThongTinKhoaHoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblThongTinKhoaHoc.Controls.Add(lblThongTinKhoaHoc, 0, 0);
            tblThongTinKhoaHoc.Controls.Add(tblTongTinKhoaHoc, 0, 1);
            tblThongTinKhoaHoc.Dock = DockStyle.Fill;
            tblThongTinKhoaHoc.Location = new Point(10, 290);
            tblThongTinKhoaHoc.Margin = new Padding(10, 10, 10, 1);
            tblThongTinKhoaHoc.Name = "tblThongTinKhoaHoc";
            tblThongTinKhoaHoc.RowCount = 2;
            tblThongTinKhoaHoc.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tblThongTinKhoaHoc.RowStyles.Add(new RowStyle());
            tblThongTinKhoaHoc.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tblThongTinKhoaHoc.Size = new Size(673, 270);
            tblThongTinKhoaHoc.TabIndex = 4;
            // 
            // lblThongTinKhoaHoc
            // 
            lblThongTinKhoaHoc.AutoSize = true;
            lblThongTinKhoaHoc.BackColor = Color.White;
            lblThongTinKhoaHoc.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblThongTinKhoaHoc.Location = new Point(3, 0);
            lblThongTinKhoaHoc.Name = "lblThongTinKhoaHoc";
            lblThongTinKhoaHoc.Size = new Size(273, 38);
            lblThongTinKhoaHoc.TabIndex = 0;
            lblThongTinKhoaHoc.Text = "Thông tin khóa học";
            // 
            // tblTongTinKhoaHoc
            // 
            tblTongTinKhoaHoc.ColumnCount = 1;
            tblTongTinKhoaHoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblTongTinKhoaHoc.Controls.Add(panelDivider2, 0, 3);
            tblTongTinKhoaHoc.Controls.Add(tblThongTinKhoaVaLop, 0, 0);
            tblTongTinKhoaHoc.Controls.Add(panelDivider1, 0, 1);
            tblTongTinKhoaHoc.Controls.Add(tblThongTinTienBac, 0, 2);
            tblTongTinKhoaHoc.Controls.Add(tblTongThanhToan, 0, 4);
            tblTongTinKhoaHoc.Dock = DockStyle.Fill;
            tblTongTinKhoaHoc.Location = new Point(10, 60);
            tblTongTinKhoaHoc.Margin = new Padding(10, 10, 10, 1);
            tblTongTinKhoaHoc.Name = "tblTongTinKhoaHoc";
            tblTongTinKhoaHoc.RowCount = 5;
            tblTongTinKhoaHoc.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));
            tblTongTinKhoaHoc.RowStyles.Add(new RowStyle(SizeType.Absolute, 1F));
            tblTongTinKhoaHoc.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));
            tblTongTinKhoaHoc.RowStyles.Add(new RowStyle(SizeType.Absolute, 1F));
            tblTongTinKhoaHoc.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
            tblTongTinKhoaHoc.Size = new Size(653, 263);
            tblTongTinKhoaHoc.TabIndex = 1;
            // 
            // panelDivider2
            // 
            panelDivider2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelDivider2.BackColor = Color.Silver;
            panelDivider2.Location = new Point(10, 194);
            panelDivider2.Margin = new Padding(10, 3, 10, 3);
            panelDivider2.Name = "panelDivider2";
            panelDivider2.Size = new Size(633, 1);
            panelDivider2.TabIndex = 3;
            // 
            // tblThongTinKhoaVaLop
            // 
            tblThongTinKhoaVaLop.ColumnCount = 2;
            tblThongTinKhoaVaLop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            tblThongTinKhoaVaLop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tblThongTinKhoaVaLop.Controls.Add(lblTenKhoaHoc, 0, 1);
            tblThongTinKhoaVaLop.Controls.Add(lblLopHocHienThi, 0, 1);
            tblThongTinKhoaVaLop.Controls.Add(lblLopHoc, 1, 0);
            tblThongTinKhoaVaLop.Controls.Add(lblKhoaHoc, 0, 0);
            tblThongTinKhoaVaLop.Dock = DockStyle.Fill;
            tblThongTinKhoaVaLop.Location = new Point(3, 3);
            tblThongTinKhoaVaLop.Name = "tblThongTinKhoaVaLop";
            tblThongTinKhoaVaLop.RowCount = 2;
            tblThongTinKhoaVaLop.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblThongTinKhoaVaLop.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblThongTinKhoaVaLop.Size = new Size(647, 79);
            tblThongTinKhoaVaLop.TabIndex = 0;
            // 
            // lblTenKhoaHoc
            // 
            lblTenKhoaHoc.AutoSize = true;
            lblTenKhoaHoc.BackColor = Color.Transparent;
            lblTenKhoaHoc.Dock = DockStyle.Fill;
            lblTenKhoaHoc.Font = new Font("Segoe UI", 14F);
            lblTenKhoaHoc.Location = new Point(3, 39);
            lblTenKhoaHoc.Margin = new Padding(3, 0, 0, 0);
            lblTenKhoaHoc.Name = "lblTenKhoaHoc";
            lblTenKhoaHoc.Size = new Size(385, 40);
            lblTenKhoaHoc.TabIndex = 6;
            lblTenKhoaHoc.Text = "TenKhoaHoc";
            // 
            // lblLopHocHienThi
            // 
            lblLopHocHienThi.AutoSize = true;
            lblLopHocHienThi.BackColor = Color.Transparent;
            lblLopHocHienThi.Dock = DockStyle.Fill;
            lblLopHocHienThi.Font = new Font("Segoe UI", 14F);
            lblLopHocHienThi.Location = new Point(391, 39);
            lblLopHocHienThi.Margin = new Padding(3, 0, 0, 0);
            lblLopHocHienThi.Name = "lblLopHocHienThi";
            lblLopHocHienThi.Size = new Size(256, 40);
            lblLopHocHienThi.TabIndex = 5;
            lblLopHocHienThi.Text = "LopHocHienThi";
            lblLopHocHienThi.TextAlign = ContentAlignment.TopRight;
            // 
            // lblLopHoc
            // 
            lblLopHoc.AutoSize = true;
            lblLopHoc.BackColor = Color.Transparent;
            lblLopHoc.Dock = DockStyle.Fill;
            lblLopHoc.Font = new Font("Segoe UI", 12F);
            lblLopHoc.Location = new Point(391, 0);
            lblLopHoc.Name = "lblLopHoc";
            lblLopHoc.Size = new Size(253, 39);
            lblLopHoc.TabIndex = 2;
            lblLopHoc.Text = "Lớp học";
            lblLopHoc.TextAlign = ContentAlignment.BottomRight;
            // 
            // lblKhoaHoc
            // 
            lblKhoaHoc.AutoSize = true;
            lblKhoaHoc.BackColor = Color.Transparent;
            lblKhoaHoc.Dock = DockStyle.Fill;
            lblKhoaHoc.Font = new Font("Segoe UI", 12F);
            lblKhoaHoc.Location = new Point(3, 0);
            lblKhoaHoc.Name = "lblKhoaHoc";
            lblKhoaHoc.Size = new Size(382, 39);
            lblKhoaHoc.TabIndex = 4;
            lblKhoaHoc.Text = "Khóa học";
            lblKhoaHoc.TextAlign = ContentAlignment.BottomLeft;
            // 
            // panelDivider1
            // 
            panelDivider1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelDivider1.BackColor = Color.Silver;
            panelDivider1.Location = new Point(10, 88);
            panelDivider1.Margin = new Padding(10, 3, 10, 3);
            panelDivider1.Name = "panelDivider1";
            panelDivider1.Size = new Size(633, 1);
            panelDivider1.TabIndex = 1;
            // 
            // tblThongTinTienBac
            // 
            tblThongTinTienBac.ColumnCount = 2;
            tblThongTinTienBac.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblThongTinTienBac.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblThongTinTienBac.Controls.Add(lblGiamGia, 0, 1);
            tblThongTinTienBac.Controls.Add(lblGiaTriGiamGia, 0, 1);
            tblThongTinTienBac.Controls.Add(lblHocPhiGoc, 0, 0);
            tblThongTinTienBac.Controls.Add(lblGiaTriHocPhi, 1, 0);
            tblThongTinTienBac.Dock = DockStyle.Fill;
            tblThongTinTienBac.Font = new Font("Segoe UI", 12F);
            tblThongTinTienBac.Location = new Point(3, 89);
            tblThongTinTienBac.Name = "tblThongTinTienBac";
            tblThongTinTienBac.RowCount = 2;
            tblThongTinTienBac.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblThongTinTienBac.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblThongTinTienBac.Size = new Size(647, 99);
            tblThongTinTienBac.TabIndex = 2;
            // 
            // lblGiamGia
            // 
            lblGiamGia.AutoSize = true;
            lblGiamGia.BackColor = Color.Transparent;
            lblGiamGia.Dock = DockStyle.Fill;
            lblGiamGia.Font = new Font("Segoe UI", 12F);
            lblGiamGia.Location = new Point(3, 49);
            lblGiamGia.Name = "lblGiamGia";
            lblGiamGia.Size = new Size(317, 50);
            lblGiamGia.TabIndex = 7;
            lblGiamGia.Text = "Giảm giá";
            lblGiamGia.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblGiaTriGiamGia
            // 
            lblGiaTriGiamGia.AutoSize = true;
            lblGiaTriGiamGia.BackColor = Color.Transparent;
            lblGiaTriGiamGia.Dock = DockStyle.Fill;
            lblGiaTriGiamGia.Font = new Font("Segoe UI", 12F);
            lblGiaTriGiamGia.Location = new Point(326, 49);
            lblGiaTriGiamGia.Name = "lblGiaTriGiamGia";
            lblGiaTriGiamGia.Size = new Size(318, 50);
            lblGiaTriGiamGia.TabIndex = 8;
            lblGiaTriGiamGia.Text = "00.000 VND";
            lblGiaTriGiamGia.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblHocPhiGoc
            // 
            lblHocPhiGoc.AutoSize = true;
            lblHocPhiGoc.BackColor = Color.Transparent;
            lblHocPhiGoc.Dock = DockStyle.Fill;
            lblHocPhiGoc.Font = new Font("Segoe UI", 12F);
            lblHocPhiGoc.Location = new Point(3, 0);
            lblHocPhiGoc.Name = "lblHocPhiGoc";
            lblHocPhiGoc.Size = new Size(317, 49);
            lblHocPhiGoc.TabIndex = 5;
            lblHocPhiGoc.Text = "Học phí gốc";
            lblHocPhiGoc.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblGiaTriHocPhi
            // 
            lblGiaTriHocPhi.AutoSize = true;
            lblGiaTriHocPhi.BackColor = Color.Transparent;
            lblGiaTriHocPhi.Dock = DockStyle.Fill;
            lblGiaTriHocPhi.Font = new Font("Segoe UI", 12F);
            lblGiaTriHocPhi.Location = new Point(326, 0);
            lblGiaTriHocPhi.Name = "lblGiaTriHocPhi";
            lblGiaTriHocPhi.Size = new Size(318, 49);
            lblGiaTriHocPhi.TabIndex = 6;
            lblGiaTriHocPhi.Text = "000.000 VND";
            lblGiaTriHocPhi.TextAlign = ContentAlignment.MiddleRight;
            // 
            // tblTongThanhToan
            // 
            tblTongThanhToan.BackColor = Color.Transparent;
            tblTongThanhToan.ColumnCount = 2;
            tblTongThanhToan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblTongThanhToan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblTongThanhToan.Controls.Add(lblTongTien, 0, 0);
            tblTongThanhToan.Controls.Add(lblTongThanhToan, 0, 0);
            tblTongThanhToan.Dock = DockStyle.Fill;
            tblTongThanhToan.Location = new Point(3, 195);
            tblTongThanhToan.Name = "tblTongThanhToan";
            tblTongThanhToan.RowCount = 1;
            tblTongThanhToan.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblTongThanhToan.Size = new Size(647, 65);
            tblTongThanhToan.TabIndex = 4;
            // 
            // lblTongTien
            // 
            lblTongTien.AutoSize = true;
            lblTongTien.BackColor = Color.White;
            lblTongTien.Dock = DockStyle.Fill;
            lblTongTien.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTongTien.ForeColor = Color.FromArgb(36, 107, 253);
            lblTongTien.Location = new Point(326, 0);
            lblTongTien.Margin = new Padding(3, 0, 3, 3);
            lblTongTien.Name = "lblTongTien";
            lblTongTien.Size = new Size(318, 62);
            lblTongTien.TabIndex = 2;
            lblTongTien.Text = "Tổng tiền";
            lblTongTien.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblTongThanhToan
            // 
            lblTongThanhToan.AutoSize = true;
            lblTongThanhToan.BackColor = Color.White;
            lblTongThanhToan.Dock = DockStyle.Fill;
            lblTongThanhToan.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTongThanhToan.Location = new Point(3, 0);
            lblTongThanhToan.Margin = new Padding(3, 0, 3, 3);
            lblTongThanhToan.Name = "lblTongThanhToan";
            lblTongThanhToan.Size = new Size(317, 62);
            lblTongThanhToan.TabIndex = 1;
            lblTongThanhToan.Text = "Tổng thanh toán";
            lblTongThanhToan.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tblThongTinHocVien
            // 
            tblThongTinHocVien.BackColor = Color.White;
            tblThongTinHocVien.ColumnCount = 1;
            tblThongTinHocVien.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblThongTinHocVien.Controls.Add(lblThongTinHocVien, 0, 0);
            tblThongTinHocVien.Controls.Add(tblChonThongTin, 0, 1);
            tblThongTinHocVien.Dock = DockStyle.Fill;
            tblThongTinHocVien.Location = new Point(10, 10);
            tblThongTinHocVien.Margin = new Padding(10);
            tblThongTinHocVien.Name = "tblThongTinHocVien";
            tblThongTinHocVien.RowCount = 2;
            tblThongTinHocVien.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tblThongTinHocVien.RowStyles.Add(new RowStyle());
            tblThongTinHocVien.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tblThongTinHocVien.Size = new Size(673, 260);
            tblThongTinHocVien.TabIndex = 2;
            // 
            // lblThongTinHocVien
            // 
            lblThongTinHocVien.AutoSize = true;
            lblThongTinHocVien.BackColor = Color.White;
            lblThongTinHocVien.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblThongTinHocVien.Location = new Point(3, 0);
            lblThongTinHocVien.Name = "lblThongTinHocVien";
            lblThongTinHocVien.Size = new Size(263, 38);
            lblThongTinHocVien.TabIndex = 0;
            lblThongTinHocVien.Text = "Thông tin học viên";
            // 
            // tblChonThongTin
            // 
            tblChonThongTin.ColumnCount = 1;
            tblChonThongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblChonThongTin.Controls.Add(tblChonKhoaVaLop, 0, 0);
            tblChonThongTin.Controls.Add(fblThongTinEmailHocVien, 0, 1);
            tblChonThongTin.Dock = DockStyle.Fill;
            tblChonThongTin.Location = new Point(10, 60);
            tblChonThongTin.Margin = new Padding(10, 10, 10, 1);
            tblChonThongTin.Name = "tblChonThongTin";
            tblChonThongTin.RowCount = 2;
            tblChonThongTin.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblChonThongTin.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblChonThongTin.Size = new Size(653, 262);
            tblChonThongTin.TabIndex = 1;
            // 
            // tblChonKhoaVaLop
            // 
            tblChonKhoaVaLop.ColumnCount = 2;
            tblChonKhoaVaLop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            tblChonKhoaVaLop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tblChonKhoaVaLop.Controls.Add(lblGiaTriNgaySinh, 1, 1);
            tblChonKhoaVaLop.Controls.Add(lblGiaTriHoTenHV, 0, 1);
            tblChonKhoaVaLop.Controls.Add(lblNgaySinh, 1, 0);
            tblChonKhoaVaLop.Controls.Add(lblHoTenHV, 0, 0);
            tblChonKhoaVaLop.Dock = DockStyle.Fill;
            tblChonKhoaVaLop.Location = new Point(3, 3);
            tblChonKhoaVaLop.Name = "tblChonKhoaVaLop";
            tblChonKhoaVaLop.RowCount = 2;
            tblChonKhoaVaLop.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblChonKhoaVaLop.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblChonKhoaVaLop.Size = new Size(647, 125);
            tblChonKhoaVaLop.TabIndex = 0;
            // 
            // lblGiaTriNgaySinh
            // 
            lblGiaTriNgaySinh.AutoSize = true;
            lblGiaTriNgaySinh.Dock = DockStyle.Fill;
            lblGiaTriNgaySinh.Font = new Font("Segoe UI", 14F);
            lblGiaTriNgaySinh.Location = new Point(391, 62);
            lblGiaTriNgaySinh.Margin = new Padding(3, 0, 0, 0);
            lblGiaTriNgaySinh.Name = "lblGiaTriNgaySinh";
            lblGiaTriNgaySinh.Size = new Size(256, 63);
            lblGiaTriNgaySinh.TabIndex = 4;
            lblGiaTriNgaySinh.Text = "01/01/0001";
            lblGiaTriNgaySinh.TextAlign = ContentAlignment.TopRight;
            // 
            // lblGiaTriHoTenHV
            // 
            lblGiaTriHoTenHV.AutoSize = true;
            lblGiaTriHoTenHV.Dock = DockStyle.Fill;
            lblGiaTriHoTenHV.Font = new Font("Segoe UI", 14F);
            lblGiaTriHoTenHV.Location = new Point(3, 62);
            lblGiaTriHoTenHV.Margin = new Padding(3, 0, 0, 0);
            lblGiaTriHoTenHV.Name = "lblGiaTriHoTenHV";
            lblGiaTriHoTenHV.Size = new Size(385, 63);
            lblGiaTriHoTenHV.TabIndex = 3;
            lblGiaTriHoTenHV.Text = "HoTenHV";
            // 
            // lblNgaySinh
            // 
            lblNgaySinh.AutoSize = true;
            lblNgaySinh.Dock = DockStyle.Fill;
            lblNgaySinh.Font = new Font("Segoe UI", 12F);
            lblNgaySinh.Location = new Point(391, 0);
            lblNgaySinh.Name = "lblNgaySinh";
            lblNgaySinh.Size = new Size(253, 62);
            lblNgaySinh.TabIndex = 2;
            lblNgaySinh.Text = "Ngày sinh";
            lblNgaySinh.TextAlign = ContentAlignment.BottomRight;
            // 
            // lblHoTenHV
            // 
            lblHoTenHV.AutoSize = true;
            lblHoTenHV.Dock = DockStyle.Fill;
            lblHoTenHV.Font = new Font("Segoe UI", 12F);
            lblHoTenHV.Location = new Point(3, 0);
            lblHoTenHV.Name = "lblHoTenHV";
            lblHoTenHV.Size = new Size(382, 62);
            lblHoTenHV.TabIndex = 0;
            lblHoTenHV.Text = "Họ và tên";
            lblHoTenHV.TextAlign = ContentAlignment.BottomLeft;
            // 
            // fblThongTinEmailHocVien
            // 
            fblThongTinEmailHocVien.Controls.Add(lblEmailHV);
            fblThongTinEmailHocVien.Controls.Add(lblGiaTriEmailHV);
            fblThongTinEmailHocVien.Dock = DockStyle.Fill;
            fblThongTinEmailHocVien.FlowDirection = FlowDirection.TopDown;
            fblThongTinEmailHocVien.Location = new Point(3, 134);
            fblThongTinEmailHocVien.Name = "fblThongTinEmailHocVien";
            fblThongTinEmailHocVien.Size = new Size(647, 125);
            fblThongTinEmailHocVien.TabIndex = 1;
            // 
            // lblEmailHV
            // 
            lblEmailHV.AutoSize = true;
            lblEmailHV.Dock = DockStyle.Fill;
            lblEmailHV.Font = new Font("Segoe UI", 12F);
            lblEmailHV.Location = new Point(3, 0);
            lblEmailHV.Name = "lblEmailHV";
            lblEmailHV.Size = new Size(169, 32);
            lblEmailHV.TabIndex = 6;
            lblEmailHV.Text = "Email học viên";
            // 
            // lblGiaTriEmailHV
            // 
            lblGiaTriEmailHV.AutoSize = true;
            lblGiaTriEmailHV.Font = new Font("Segoe UI", 14F);
            lblGiaTriEmailHV.Location = new Point(3, 32);
            lblGiaTriEmailHV.Name = "lblGiaTriEmailHV";
            lblGiaTriEmailHV.Size = new Size(88, 38);
            lblGiaTriEmailHV.TabIndex = 5;
            lblGiaTriEmailHV.Text = "Gmail";
            // 
            // tblPhuongThucThanhToan
            // 
            tblPhuongThucThanhToan.BackColor = Color.White;
            tblPhuongThucThanhToan.ColumnCount = 1;
            tblPhuongThucThanhToan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblPhuongThucThanhToan.Controls.Add(lblPhuongThucThanhToan, 0, 0);
            tblPhuongThucThanhToan.Controls.Add(tblLuaChonPTTT, 0, 1);
            tblPhuongThucThanhToan.Controls.Add(btnXuatBienLai, 0, 4);
            tblPhuongThucThanhToan.Controls.Add(tblCanhBaoLuuY, 0, 3);
            tblPhuongThucThanhToan.Dock = DockStyle.Fill;
            tblPhuongThucThanhToan.Font = new Font("Segoe UI", 14F);
            tblPhuongThucThanhToan.Location = new Point(702, 3);
            tblPhuongThucThanhToan.Name = "tblPhuongThucThanhToan";
            tblPhuongThucThanhToan.RowCount = 5;
            tblPhuongThucThanhToan.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
            tblPhuongThucThanhToan.RowStyles.Add(new RowStyle(SizeType.Percent, 60F));
            tblPhuongThucThanhToan.RowStyles.Add(new RowStyle(SizeType.Absolute, 1F));
            tblPhuongThucThanhToan.RowStyles.Add(new RowStyle(SizeType.Percent, 40F));
            tblPhuongThucThanhToan.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
            tblPhuongThucThanhToan.Size = new Size(461, 561);
            tblPhuongThucThanhToan.TabIndex = 1;
            // 
            // lblPhuongThucThanhToan
            // 
            lblPhuongThucThanhToan.AutoSize = true;
            lblPhuongThucThanhToan.BackColor = Color.White;
            lblPhuongThucThanhToan.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblPhuongThucThanhToan.Location = new Point(3, 0);
            lblPhuongThucThanhToan.Name = "lblPhuongThucThanhToan";
            lblPhuongThucThanhToan.Size = new Size(343, 38);
            lblPhuongThucThanhToan.TabIndex = 1;
            lblPhuongThucThanhToan.Text = "Phương thức thanh toán";
            lblPhuongThucThanhToan.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tblLuaChonPTTT
            // 
            tblLuaChonPTTT.ColumnCount = 1;
            tblLuaChonPTTT.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblLuaChonPTTT.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblLuaChonPTTT.Controls.Add(tblChuyenKhoan, 0, 1);
            tblLuaChonPTTT.Controls.Add(tblTienMat, 0, 0);
            tblLuaChonPTTT.Dock = DockStyle.Fill;
            tblLuaChonPTTT.Location = new Point(10, 80);
            tblLuaChonPTTT.Margin = new Padding(10);
            tblLuaChonPTTT.Name = "tblLuaChonPTTT";
            tblLuaChonPTTT.RowCount = 2;
            tblLuaChonPTTT.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblLuaChonPTTT.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblLuaChonPTTT.Size = new Size(441, 232);
            tblLuaChonPTTT.TabIndex = 2;
            // 
            // tblChuyenKhoan
            // 
            tblChuyenKhoan.ColumnCount = 2;
            tblChuyenKhoan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            tblChuyenKhoan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
            tblChuyenKhoan.Controls.Add(picIconChuyenKhoan, 0, 0);
            tblChuyenKhoan.Controls.Add(tblTextChuyenKhoan, 1, 0);
            tblChuyenKhoan.Dock = DockStyle.Fill;
            tblChuyenKhoan.Location = new Point(10, 126);
            tblChuyenKhoan.Margin = new Padding(10);
            tblChuyenKhoan.Name = "tblChuyenKhoan";
            tblChuyenKhoan.RowCount = 1;
            tblChuyenKhoan.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblChuyenKhoan.Size = new Size(421, 96);
            tblChuyenKhoan.TabIndex = 1;
            // 
            // picIconChuyenKhoan
            // 
            picIconChuyenKhoan.Dock = DockStyle.Fill;
            picIconChuyenKhoan.Image = (Image)resources.GetObject("picIconChuyenKhoan.Image");
            picIconChuyenKhoan.Location = new Point(3, 3);
            picIconChuyenKhoan.Name = "picIconChuyenKhoan";
            picIconChuyenKhoan.Size = new Size(120, 90);
            picIconChuyenKhoan.SizeMode = PictureBoxSizeMode.Zoom;
            picIconChuyenKhoan.TabIndex = 0;
            picIconChuyenKhoan.TabStop = false;
            // 
            // tblTextChuyenKhoan
            // 
            tblTextChuyenKhoan.ColumnCount = 1;
            tblTextChuyenKhoan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblTextChuyenKhoan.Controls.Add(lblTitleChuyenKhoan, 0, 0);
            tblTextChuyenKhoan.Controls.Add(lblSubChuyenKhoan, 0, 1);
            tblTextChuyenKhoan.Dock = DockStyle.Fill;
            tblTextChuyenKhoan.Location = new Point(129, 3);
            tblTextChuyenKhoan.Name = "tblTextChuyenKhoan";
            tblTextChuyenKhoan.RowCount = 2;
            tblTextChuyenKhoan.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblTextChuyenKhoan.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblTextChuyenKhoan.Size = new Size(289, 90);
            tblTextChuyenKhoan.TabIndex = 1;
            // 
            // lblTitleChuyenKhoan
            // 
            lblTitleChuyenKhoan.AutoSize = true;
            lblTitleChuyenKhoan.Dock = DockStyle.Fill;
            lblTitleChuyenKhoan.Font = new Font("Segoe UI", 14F);
            lblTitleChuyenKhoan.Location = new Point(3, 0);
            lblTitleChuyenKhoan.Name = "lblTitleChuyenKhoan";
            lblTitleChuyenKhoan.Size = new Size(283, 45);
            lblTitleChuyenKhoan.TabIndex = 4;
            lblTitleChuyenKhoan.Text = "Chuyển khoản";
            lblTitleChuyenKhoan.TextAlign = ContentAlignment.BottomLeft;
            // 
            // lblSubChuyenKhoan
            // 
            lblSubChuyenKhoan.AutoSize = true;
            lblSubChuyenKhoan.Dock = DockStyle.Fill;
            lblSubChuyenKhoan.Font = new Font("Segoe UI", 10F);
            lblSubChuyenKhoan.ForeColor = SystemColors.ControlDarkDark;
            lblSubChuyenKhoan.Location = new Point(3, 45);
            lblSubChuyenKhoan.Name = "lblSubChuyenKhoan";
            lblSubChuyenKhoan.Size = new Size(283, 45);
            lblSubChuyenKhoan.TabIndex = 5;
            lblSubChuyenKhoan.Text = "VietQR, Momo, Napas";
            // 
            // tblTienMat
            // 
            tblTienMat.ColumnCount = 2;
            tblTienMat.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            tblTienMat.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
            tblTienMat.Controls.Add(picIconTienMat, 0, 0);
            tblTienMat.Controls.Add(tblTextTienMat, 1, 0);
            tblTienMat.Dock = DockStyle.Fill;
            tblTienMat.Location = new Point(10, 10);
            tblTienMat.Margin = new Padding(10);
            tblTienMat.Name = "tblTienMat";
            tblTienMat.RowCount = 1;
            tblTienMat.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblTienMat.Size = new Size(421, 96);
            tblTienMat.TabIndex = 0;
            // 
            // picIconTienMat
            // 
            picIconTienMat.Dock = DockStyle.Fill;
            picIconTienMat.Image = (Image)resources.GetObject("picIconTienMat.Image");
            picIconTienMat.Location = new Point(3, 3);
            picIconTienMat.Name = "picIconTienMat";
            picIconTienMat.Size = new Size(120, 90);
            picIconTienMat.SizeMode = PictureBoxSizeMode.Zoom;
            picIconTienMat.TabIndex = 0;
            picIconTienMat.TabStop = false;
            // 
            // tblTextTienMat
            // 
            tblTextTienMat.ColumnCount = 1;
            tblTextTienMat.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblTextTienMat.Controls.Add(lblTitleTienMat, 0, 0);
            tblTextTienMat.Controls.Add(lblSubTienMat, 0, 1);
            tblTextTienMat.Dock = DockStyle.Fill;
            tblTextTienMat.Location = new Point(129, 3);
            tblTextTienMat.Name = "tblTextTienMat";
            tblTextTienMat.RowCount = 2;
            tblTextTienMat.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblTextTienMat.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblTextTienMat.Size = new Size(289, 90);
            tblTextTienMat.TabIndex = 1;
            // 
            // lblTitleTienMat
            // 
            lblTitleTienMat.AutoSize = true;
            lblTitleTienMat.Dock = DockStyle.Fill;
            lblTitleTienMat.Font = new Font("Segoe UI", 14F);
            lblTitleTienMat.Location = new Point(3, 0);
            lblTitleTienMat.Name = "lblTitleTienMat";
            lblTitleTienMat.Size = new Size(283, 45);
            lblTitleTienMat.TabIndex = 5;
            lblTitleTienMat.Text = "Tiền mặt";
            lblTitleTienMat.TextAlign = ContentAlignment.BottomLeft;
            // 
            // lblSubTienMat
            // 
            lblSubTienMat.AutoSize = true;
            lblSubTienMat.Dock = DockStyle.Fill;
            lblSubTienMat.Font = new Font("Segoe UI", 10F);
            lblSubTienMat.ForeColor = SystemColors.ControlDarkDark;
            lblSubTienMat.Location = new Point(3, 45);
            lblSubTienMat.Name = "lblSubTienMat";
            lblSubTienMat.Size = new Size(283, 45);
            lblSubTienMat.TabIndex = 6;
            lblSubTienMat.Text = "Thanh toán trực tiếp tại quầy";
            // 
            // btnXuatBienLai
            // 
            btnXuatBienLai.BackColor = Color.FromArgb(36, 107, 253);
            btnXuatBienLai.Cursor = Cursors.Hand;
            btnXuatBienLai.Dock = DockStyle.Fill;
            btnXuatBienLai.FlatStyle = FlatStyle.Flat;
            btnXuatBienLai.ForeColor = Color.White;
            btnXuatBienLai.Location = new Point(30, 494);
            btnXuatBienLai.Margin = new Padding(30, 3, 30, 3);
            btnXuatBienLai.Name = "btnXuatBienLai";
            btnXuatBienLai.Size = new Size(401, 64);
            btnXuatBienLai.TabIndex = 5;
            btnXuatBienLai.Text = "Xuất biên lai";
            btnXuatBienLai.UseVisualStyleBackColor = false;
            btnXuatBienLai.Click += btnXuatBienLai_Click;
            // 
            // tblCanhBaoLuuY
            // 
            tblCanhBaoLuuY.ColumnCount = 1;
            tblCanhBaoLuuY.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblCanhBaoLuuY.Controls.Add(tblLuuY, 0, 1);
            tblCanhBaoLuuY.Controls.Add(panel1, 0, 0);
            tblCanhBaoLuuY.Dock = DockStyle.Fill;
            tblCanhBaoLuuY.Location = new Point(3, 326);
            tblCanhBaoLuuY.Name = "tblCanhBaoLuuY";
            tblCanhBaoLuuY.RowCount = 2;
            tblCanhBaoLuuY.RowStyles.Add(new RowStyle(SizeType.Percent, 40F));
            tblCanhBaoLuuY.RowStyles.Add(new RowStyle(SizeType.Percent, 60F));
            tblCanhBaoLuuY.Size = new Size(455, 162);
            tblCanhBaoLuuY.TabIndex = 6;
            // 
            // tblLuuY
            // 
            tblLuuY.BackColor = Color.FromArgb(255, 243, 205);
            tblLuuY.ColumnCount = 2;
            tblLuuY.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tblLuuY.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 80F));
            tblLuuY.Controls.Add(picIconCanhBao, 0, 0);
            tblLuuY.Controls.Add(lblLuuY, 1, 0);
            tblLuuY.Dock = DockStyle.Fill;
            tblLuuY.Location = new Point(20, 104);
            tblLuuY.Margin = new Padding(20, 40, 20, 20);
            tblLuuY.Name = "tblLuuY";
            tblLuuY.RowCount = 1;
            tblLuuY.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblLuuY.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tblLuuY.Size = new Size(415, 38);
            tblLuuY.TabIndex = 8;
            // 
            // picIconCanhBao
            // 
            picIconCanhBao.Dock = DockStyle.Fill;
            picIconCanhBao.Image = Properties.Resources.icons8_warning_100;
            picIconCanhBao.Location = new Point(3, 3);
            picIconCanhBao.Name = "picIconCanhBao";
            picIconCanhBao.Size = new Size(77, 32);
            picIconCanhBao.SizeMode = PictureBoxSizeMode.Zoom;
            picIconCanhBao.TabIndex = 0;
            picIconCanhBao.TabStop = false;
            // 
            // lblLuuY
            // 
            lblLuuY.AutoSize = true;
            lblLuuY.Font = new Font("Segoe UI", 12F);
            lblLuuY.ForeColor = Color.FromArgb(255, 166, 43);
            lblLuuY.Location = new Point(86, 0);
            lblLuuY.Name = "lblLuuY";
            lblLuuY.Size = new Size(326, 38);
            lblLuuY.TabIndex = 1;
            lblLuuY.Text = "Vui lòng kiểm tra kỹ tiền trước khi rời khỏi quầy. Khóa học đã đăng ký sẽ không thể hủy.";
            lblLuuY.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panel1
            // 
            panel1.BackColor = Color.LightGray;
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(3, 60);
            panel1.Name = "panel1";
            panel1.Size = new Size(449, 1);
            panel1.TabIndex = 0;
            // 
            // UC_ThanhToan
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tableLayoutPanel1);
            Name = "UC_ThanhToan";
            Size = new Size(1172, 757);
            tblHeader.ResumeLayout(false);
            tblHeader.PerformLayout();
            tableLayoutPanel1.ResumeLayout(false);
            tblMainContent.ResumeLayout(false);
            tblThongTinDangKy.ResumeLayout(false);
            tblThongTinKhoaHoc.ResumeLayout(false);
            tblThongTinKhoaHoc.PerformLayout();
            tblTongTinKhoaHoc.ResumeLayout(false);
            tblThongTinKhoaVaLop.ResumeLayout(false);
            tblThongTinKhoaVaLop.PerformLayout();
            tblThongTinTienBac.ResumeLayout(false);
            tblThongTinTienBac.PerformLayout();
            tblTongThanhToan.ResumeLayout(false);
            tblTongThanhToan.PerformLayout();
            tblThongTinHocVien.ResumeLayout(false);
            tblThongTinHocVien.PerformLayout();
            tblChonThongTin.ResumeLayout(false);
            tblChonKhoaVaLop.ResumeLayout(false);
            tblChonKhoaVaLop.PerformLayout();
            fblThongTinEmailHocVien.ResumeLayout(false);
            fblThongTinEmailHocVien.PerformLayout();
            tblPhuongThucThanhToan.ResumeLayout(false);
            tblPhuongThucThanhToan.PerformLayout();
            tblLuaChonPTTT.ResumeLayout(false);
            tblChuyenKhoan.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picIconChuyenKhoan).EndInit();
            tblTextChuyenKhoan.ResumeLayout(false);
            tblTextChuyenKhoan.PerformLayout();
            tblTienMat.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picIconTienMat).EndInit();
            tblTextTienMat.ResumeLayout(false);
            tblTextTienMat.PerformLayout();
            tblCanhBaoLuuY.ResumeLayout(false);
            tblLuuY.ResumeLayout(false);
            tblLuuY.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picIconCanhBao).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Label lblTitle;
        private TableLayoutPanel tblHeader;
        private TableLayoutPanel tableLayoutPanel1;
        private TableLayoutPanel tblMainContent;
        private TableLayoutPanel tblThongTinDangKy;
        private TableLayoutPanel tblThongTinHocVien;
        private Label lblThongTinHocVien;
        private TableLayoutPanel tblChonThongTin;
        private TableLayoutPanel tblChonKhoaVaLop;
        private Label lblNgaySinh;
        private Label lblHoTenHV;
        private FlowLayoutPanel fblThongTinEmailHocVien;
        private Label lblGiaTriHoTenHV;
        private Label lblGiaTriEmailHV;
        private TableLayoutPanel tblPhuongThucThanhToan;
        private Label lblPhuongThucThanhToan;
        private TableLayoutPanel tblLuaChonPTTT;
        private TableLayoutPanel tblThongTinKhoaHoc;
        private Label lblThongTinKhoaHoc;
        private TableLayoutPanel tblTongTinKhoaHoc;
        private TableLayoutPanel tblThongTinKhoaVaLop;
        private Label lblLopHoc;
        private Label lblGiaTriNgaySinh;
        private Label lblEmailHV;
        private Label lblLopHocHienThi;
        private Label lblKhoaHoc;
        private Label lblTenKhoaHoc;
        private Panel panelDivider1;
        private TableLayoutPanel tblThongTinTienBac;
        private Label lblGiaTriHocPhi;
        private Label lblHocPhiGoc;
        private Label lblGiamGia;
        private Label lblGiaTriGiamGia;
        private Panel panelDivider2;
        private TableLayoutPanel tblTongThanhToan;
        private Label lblTongTien;
        private Label lblTongThanhToan;
        private TableLayoutPanel tblTienMat;
        private PictureBox picIconTienMat;
        private TableLayoutPanel tblChuyenKhoan;
        private PictureBox picIconChuyenKhoan;
        private TableLayoutPanel tableLayoutPanel3;
        private Button btnXuatBienLai;
        private Button btnBack;
        private TableLayoutPanel tblCanhBaoLuuY;
        private TableLayoutPanel tblLuuY;
        private PictureBox picIconCanhBao;
        private Label lblLuuY;
        private Panel panel1;
        private TableLayoutPanel tblTextTienMat;
        private Label lblTitleTienMat;
        private Label lblSubTienMat;
        private TableLayoutPanel tblTextChuyenKhoan;
        private Label lblTitleChuyenKhoan;
        private Label lblSubChuyenKhoan;
    }
}
