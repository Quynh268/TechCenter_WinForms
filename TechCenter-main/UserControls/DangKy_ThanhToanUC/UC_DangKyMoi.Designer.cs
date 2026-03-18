namespace TechCenter_main.UserControls.DangKy_ThanhToanUC
{
    partial class UC_DangKyMoi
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
            tableLayoutPanel1 = new TableLayoutPanel();
            tblFooter = new TableLayoutPanel();
            tplContentFooter = new TableLayoutPanel();
            lblChuY = new Label();
            btnDangKy = new Button();
            btnBack = new Button();
            txtEmailDangKy = new TextBox();
            tblHeader = new TableLayoutPanel();
            lblTitle = new Label();
            tblMainContent = new TableLayoutPanel();
            tblThongTinDangKy = new TableLayoutPanel();
            lblThongTinDangKy = new Label();
            tblChonThongTin = new TableLayoutPanel();
            tblChonKhoaVaLop = new TableLayoutPanel();
            lblChonLopHoc = new Label();
            cboChonLopHoc = new ComboBox();
            lblChonKhoaHoc = new Label();
            cboChonKhoaHoc = new ComboBox();
            fblThongTinDangKy = new FlowLayoutPanel();
            lblHocPhi = new Label();
            lblNgayKhaiGiang = new Label();
            lblHoTenGV = new Label();
            lblEmailGV = new Label();
            tblLichHocChiTiet = new TableLayoutPanel();
            dgvLichHocChiTiet = new DataGridView();
            lblLichHocChiTiet = new Label();
            tableLayoutPanel1.SuspendLayout();
            tblFooter.SuspendLayout();
            tplContentFooter.SuspendLayout();
            tblHeader.SuspendLayout();
            tblMainContent.SuspendLayout();
            tblThongTinDangKy.SuspendLayout();
            tblChonThongTin.SuspendLayout();
            tblChonKhoaVaLop.SuspendLayout();
            fblThongTinDangKy.SuspendLayout();
            tblLichHocChiTiet.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLichHocChiTiet).BeginInit();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(tblFooter, 0, 2);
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
            tableLayoutPanel1.Size = new Size(1110, 906);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // tblFooter
            // 
            tblFooter.BackColor = Color.White;
            tblFooter.ColumnCount = 1;
            tblFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblFooter.Controls.Add(tplContentFooter, 0, 0);
            tblFooter.Dock = DockStyle.Fill;
            tblFooter.Location = new Point(3, 792);
            tblFooter.Margin = new Padding(3, 10, 3, 3);
            tblFooter.Name = "tblFooter";
            tblFooter.RowCount = 2;
            tblFooter.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
            tblFooter.RowStyles.Add(new RowStyle());
            tblFooter.Size = new Size(1104, 111);
            tblFooter.TabIndex = 2;
            // 
            // tplContentFooter
            // 
            tplContentFooter.ColumnCount = 4;
            tplContentFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            tplContentFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            tplContentFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tplContentFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tplContentFooter.Controls.Add(lblChuY, 0, 0);
            tplContentFooter.Controls.Add(btnDangKy, 3, 0);
            tplContentFooter.Controls.Add(btnBack, 2, 0);
            tplContentFooter.Controls.Add(txtEmailDangKy, 1, 0);
            tplContentFooter.Dock = DockStyle.Fill;
            tplContentFooter.Location = new Point(0, 0);
            tplContentFooter.Margin = new Padding(0);
            tplContentFooter.Name = "tplContentFooter";
            tplContentFooter.RowCount = 1;
            tplContentFooter.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tplContentFooter.Size = new Size(1104, 72);
            tplContentFooter.TabIndex = 2;
            // 
            // lblChuY
            // 
            lblChuY.AutoSize = true;
            lblChuY.BackColor = Color.Transparent;
            lblChuY.Dock = DockStyle.Fill;
            lblChuY.Font = new Font("Segoe UI", 12F, FontStyle.Italic);
            lblChuY.ForeColor = SystemColors.ControlDarkDark;
            lblChuY.Location = new Point(30, 0);
            lblChuY.Margin = new Padding(30, 0, 0, 0);
            lblChuY.Name = "lblChuY";
            lblChuY.Size = new Size(301, 72);
            lblChuY.TabIndex = 3;
            lblChuY.Text = "Xem kỹ thông tin trước khi đăng ký";
            lblChuY.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnDangKy
            // 
            btnDangKy.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnDangKy.BackColor = Color.FromArgb(37, 99, 235);
            btnDangKy.Cursor = Cursors.Hand;
            btnDangKy.FlatStyle = FlatStyle.Flat;
            btnDangKy.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnDangKy.ForeColor = Color.White;
            btnDangKy.Location = new Point(885, 20);
            btnDangKy.Margin = new Padding(3, 20, 20, 3);
            btnDangKy.Name = "btnDangKy";
            btnDangKy.Size = new Size(199, 49);
            btnDangKy.TabIndex = 9;
            btnDangKy.Text = "Đăng ký";
            btnDangKy.UseVisualStyleBackColor = false;
            btnDangKy.Click += btnDangKy_Click;
            // 
            // btnBack
            // 
            btnBack.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnBack.BackColor = Color.FromArgb(37, 99, 235);
            btnBack.Cursor = Cursors.Hand;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(665, 20);
            btnBack.Margin = new Padding(3, 20, 20, 3);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(197, 49);
            btnBack.TabIndex = 7;
            btnBack.Text = "Trở về";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // txtEmailDangKy
            // 
            txtEmailDangKy.Cursor = Cursors.IBeam;
            txtEmailDangKy.Dock = DockStyle.Fill;
            txtEmailDangKy.Font = new Font("Segoe UI", 14F);
            txtEmailDangKy.Location = new Point(334, 15);
            txtEmailDangKy.Margin = new Padding(3, 15, 3, 3);
            txtEmailDangKy.Name = "txtEmailDangKy";
            txtEmailDangKy.PlaceholderText = "Email học viên đăng ký";
            txtEmailDangKy.Size = new Size(325, 45);
            txtEmailDangKy.TabIndex = 10;
            txtEmailDangKy.TextChanged += txtEmailDangKy_TextChanged;
            // 
            // tblHeader
            // 
            tblHeader.BackColor = SystemColors.Control;
            tblHeader.ColumnCount = 2;
            tblHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblHeader.Controls.Add(lblTitle, 0, 0);
            tblHeader.Dock = DockStyle.Fill;
            tblHeader.Location = new Point(3, 3);
            tblHeader.Name = "tblHeader";
            tblHeader.RowCount = 1;
            tblHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblHeader.Size = new Size(1104, 74);
            tblHeader.TabIndex = 1;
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
            lblTitle.Size = new Size(264, 54);
            lblTitle.TabIndex = 4;
            lblTitle.Text = "ĐĂNG KÝ MỚI";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tblMainContent
            // 
            tblMainContent.ColumnCount = 1;
            tblMainContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblMainContent.Controls.Add(tblThongTinDangKy, 0, 0);
            tblMainContent.Controls.Add(tblLichHocChiTiet, 0, 1);
            tblMainContent.Dock = DockStyle.Fill;
            tblMainContent.Location = new Point(3, 85);
            tblMainContent.Margin = new Padding(3, 5, 3, 3);
            tblMainContent.Name = "tblMainContent";
            tblMainContent.RowCount = 2;
            tblMainContent.RowStyles.Add(new RowStyle(SizeType.Percent, 29.70297F));
            tblMainContent.RowStyles.Add(new RowStyle(SizeType.Percent, 70.29703F));
            tblMainContent.Size = new Size(1104, 694);
            tblMainContent.TabIndex = 3;
            // 
            // tblThongTinDangKy
            // 
            tblThongTinDangKy.BackColor = Color.White;
            tblThongTinDangKy.ColumnCount = 1;
            tblThongTinDangKy.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblThongTinDangKy.Controls.Add(lblThongTinDangKy, 0, 0);
            tblThongTinDangKy.Controls.Add(tblChonThongTin, 0, 1);
            tblThongTinDangKy.Dock = DockStyle.Fill;
            tblThongTinDangKy.Location = new Point(10, 10);
            tblThongTinDangKy.Margin = new Padding(10, 10, 10, 1);
            tblThongTinDangKy.Name = "tblThongTinDangKy";
            tblThongTinDangKy.RowCount = 2;
            tblThongTinDangKy.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tblThongTinDangKy.RowStyles.Add(new RowStyle());
            tblThongTinDangKy.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tblThongTinDangKy.Size = new Size(1084, 195);
            tblThongTinDangKy.TabIndex = 0;
            // 
            // lblThongTinDangKy
            // 
            lblThongTinDangKy.AutoSize = true;
            lblThongTinDangKy.BackColor = Color.White;
            lblThongTinDangKy.Font = new Font("Segoe UI", 14F);
            lblThongTinDangKy.Location = new Point(3, 0);
            lblThongTinDangKy.Name = "lblThongTinDangKy";
            lblThongTinDangKy.Size = new Size(242, 38);
            lblThongTinDangKy.TabIndex = 0;
            lblThongTinDangKy.Text = "Thông tin đăng ký";
            // 
            // tblChonThongTin
            // 
            tblChonThongTin.ColumnCount = 1;
            tblChonThongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblChonThongTin.Controls.Add(tblChonKhoaVaLop, 0, 0);
            tblChonThongTin.Controls.Add(fblThongTinDangKy, 0, 1);
            tblChonThongTin.Dock = DockStyle.Fill;
            tblChonThongTin.Location = new Point(10, 60);
            tblChonThongTin.Margin = new Padding(10, 10, 10, 1);
            tblChonThongTin.Name = "tblChonThongTin";
            tblChonThongTin.RowCount = 2;
            tblChonThongTin.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));
            tblChonThongTin.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));
            tblChonThongTin.Size = new Size(1064, 170);
            tblChonThongTin.TabIndex = 1;
            // 
            // tblChonKhoaVaLop
            // 
            tblChonKhoaVaLop.ColumnCount = 2;
            tblChonKhoaVaLop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblChonKhoaVaLop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblChonKhoaVaLop.Controls.Add(lblChonLopHoc, 1, 0);
            tblChonKhoaVaLop.Controls.Add(cboChonLopHoc, 1, 1);
            tblChonKhoaVaLop.Controls.Add(lblChonKhoaHoc, 0, 0);
            tblChonKhoaVaLop.Controls.Add(cboChonKhoaHoc, 0, 1);
            tblChonKhoaVaLop.Dock = DockStyle.Fill;
            tblChonKhoaVaLop.Location = new Point(3, 3);
            tblChonKhoaVaLop.Name = "tblChonKhoaVaLop";
            tblChonKhoaVaLop.RowCount = 2;
            tblChonKhoaVaLop.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblChonKhoaVaLop.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblChonKhoaVaLop.Size = new Size(1058, 87);
            tblChonKhoaVaLop.TabIndex = 0;
            // 
            // lblChonLopHoc
            // 
            lblChonLopHoc.AutoSize = true;
            lblChonLopHoc.Font = new Font("Segoe UI", 12F);
            lblChonLopHoc.Location = new Point(532, 0);
            lblChonLopHoc.Name = "lblChonLopHoc";
            lblChonLopHoc.Size = new Size(163, 32);
            lblChonLopHoc.TabIndex = 2;
            lblChonLopHoc.Text = "Chọn Lớp học";
            // 
            // cboChonLopHoc
            // 
            cboChonLopHoc.Cursor = Cursors.Hand;
            cboChonLopHoc.Dock = DockStyle.Fill;
            cboChonLopHoc.DropDownStyle = ComboBoxStyle.DropDownList;
            cboChonLopHoc.Font = new Font("Segoe UI", 12F);
            cboChonLopHoc.FormattingEnabled = true;
            cboChonLopHoc.Location = new Point(532, 46);
            cboChonLopHoc.Name = "cboChonLopHoc";
            cboChonLopHoc.Size = new Size(523, 40);
            cboChonLopHoc.TabIndex = 3;
            cboChonLopHoc.SelectedIndexChanged += cboChonLopHoc_SelectedIndexChanged;
            // 
            // lblChonKhoaHoc
            // 
            lblChonKhoaHoc.AutoSize = true;
            lblChonKhoaHoc.Font = new Font("Segoe UI", 12F);
            lblChonKhoaHoc.Location = new Point(3, 0);
            lblChonKhoaHoc.Name = "lblChonKhoaHoc";
            lblChonKhoaHoc.Size = new Size(178, 32);
            lblChonKhoaHoc.TabIndex = 0;
            lblChonKhoaHoc.Text = "Chọn Khóa học";
            // 
            // cboChonKhoaHoc
            // 
            cboChonKhoaHoc.Cursor = Cursors.Hand;
            cboChonKhoaHoc.Dock = DockStyle.Fill;
            cboChonKhoaHoc.DropDownStyle = ComboBoxStyle.DropDownList;
            cboChonKhoaHoc.Font = new Font("Segoe UI", 12F);
            cboChonKhoaHoc.FormattingEnabled = true;
            cboChonKhoaHoc.Location = new Point(3, 46);
            cboChonKhoaHoc.Name = "cboChonKhoaHoc";
            cboChonKhoaHoc.Size = new Size(523, 40);
            cboChonKhoaHoc.TabIndex = 1;
            cboChonKhoaHoc.SelectedIndexChanged += cboChonKhoaHoc_SelectedIndexChanged;
            // 
            // fblThongTinDangKy
            // 
            fblThongTinDangKy.Controls.Add(lblHocPhi);
            fblThongTinDangKy.Controls.Add(lblNgayKhaiGiang);
            fblThongTinDangKy.Controls.Add(lblHoTenGV);
            fblThongTinDangKy.Controls.Add(lblEmailGV);
            fblThongTinDangKy.Dock = DockStyle.Fill;
            fblThongTinDangKy.Location = new Point(3, 96);
            fblThongTinDangKy.Name = "fblThongTinDangKy";
            fblThongTinDangKy.Size = new Size(1058, 71);
            fblThongTinDangKy.TabIndex = 1;
            // 
            // lblHocPhi
            // 
            lblHocPhi.AutoSize = true;
            lblHocPhi.Location = new Point(3, 0);
            lblHocPhi.Margin = new Padding(3, 0, 0, 0);
            lblHocPhi.Name = "lblHocPhi";
            lblHocPhi.Size = new Size(72, 28);
            lblHocPhi.TabIndex = 3;
            lblHocPhi.Text = "hocphi";
            // 
            // lblNgayKhaiGiang
            // 
            lblNgayKhaiGiang.AutoSize = true;
            lblNgayKhaiGiang.Location = new Point(78, 0);
            lblNgayKhaiGiang.Name = "lblNgayKhaiGiang";
            lblNgayKhaiGiang.Size = new Size(128, 28);
            lblNgayKhaiGiang.TabIndex = 1;
            lblNgayKhaiGiang.Text = "dd/MM/yyyy";
            // 
            // lblHoTenGV
            // 
            lblHoTenGV.AutoSize = true;
            lblHoTenGV.Location = new Point(212, 0);
            lblHoTenGV.Name = "lblHoTenGV";
            lblHoTenGV.Size = new Size(93, 28);
            lblHoTenGV.TabIndex = 4;
            lblHoTenGV.Text = "HoTenGV";
            // 
            // lblEmailGV
            // 
            lblEmailGV.AutoSize = true;
            lblEmailGV.Location = new Point(311, 0);
            lblEmailGV.Name = "lblEmailGV";
            lblEmailGV.Size = new Size(61, 28);
            lblEmailGV.TabIndex = 5;
            lblEmailGV.Text = "gmail";
            // 
            // tblLichHocChiTiet
            // 
            tblLichHocChiTiet.BackColor = Color.White;
            tblLichHocChiTiet.ColumnCount = 1;
            tblLichHocChiTiet.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblLichHocChiTiet.Controls.Add(dgvLichHocChiTiet, 0, 1);
            tblLichHocChiTiet.Controls.Add(lblLichHocChiTiet, 0, 0);
            tblLichHocChiTiet.Dock = DockStyle.Fill;
            tblLichHocChiTiet.Font = new Font("Segoe UI", 14F);
            tblLichHocChiTiet.Location = new Point(10, 211);
            tblLichHocChiTiet.Margin = new Padding(10, 5, 10, 10);
            tblLichHocChiTiet.Name = "tblLichHocChiTiet";
            tblLichHocChiTiet.RowCount = 2;
            tblLichHocChiTiet.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
            tblLichHocChiTiet.RowStyles.Add(new RowStyle());
            tblLichHocChiTiet.Size = new Size(1084, 473);
            tblLichHocChiTiet.TabIndex = 1;
            // 
            // dgvLichHocChiTiet
            // 
            dgvLichHocChiTiet.BackgroundColor = Color.White;
            dgvLichHocChiTiet.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLichHocChiTiet.Dock = DockStyle.Fill;
            dgvLichHocChiTiet.Location = new Point(3, 73);
            dgvLichHocChiTiet.Name = "dgvLichHocChiTiet";
            dgvLichHocChiTiet.RowHeadersWidth = 62;
            dgvLichHocChiTiet.Size = new Size(1078, 452);
            dgvLichHocChiTiet.TabIndex = 3;
            dgvLichHocChiTiet.CellContentClick += dgvLichHocChiTiet_CellContentClick;
            // 
            // lblLichHocChiTiet
            // 
            lblLichHocChiTiet.AutoSize = true;
            lblLichHocChiTiet.Location = new Point(3, 0);
            lblLichHocChiTiet.Name = "lblLichHocChiTiet";
            lblLichHocChiTiet.Size = new Size(211, 38);
            lblLichHocChiTiet.TabIndex = 0;
            lblLichHocChiTiet.Text = "Lịch học chi tiết";
            // 
            // UC_DangKyMoi
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            Controls.Add(tableLayoutPanel1);
            Name = "UC_DangKyMoi";
            Size = new Size(1110, 906);
            Load += UC_DangKyMoi_Load;
            tableLayoutPanel1.ResumeLayout(false);
            tblFooter.ResumeLayout(false);
            tplContentFooter.ResumeLayout(false);
            tplContentFooter.PerformLayout();
            tblHeader.ResumeLayout(false);
            tblHeader.PerformLayout();
            tblMainContent.ResumeLayout(false);
            tblThongTinDangKy.ResumeLayout(false);
            tblThongTinDangKy.PerformLayout();
            tblChonThongTin.ResumeLayout(false);
            tblChonKhoaVaLop.ResumeLayout(false);
            tblChonKhoaVaLop.PerformLayout();
            fblThongTinDangKy.ResumeLayout(false);
            fblThongTinDangKy.PerformLayout();
            tblLichHocChiTiet.ResumeLayout(false);
            tblLichHocChiTiet.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLichHocChiTiet).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private TableLayoutPanel tblHeader;
        private Label lblTitle;
        private TableLayoutPanel tblFooter;
        private TableLayoutPanel tplContentFooter;
        private Button btnBack;
        private Button btnDangKy;
        private TableLayoutPanel tblMainContent;
        private TableLayoutPanel tblThongTinDangKy;
        private Label lblThongTinDangKy;
        private TableLayoutPanel tblChonThongTin;
        private TableLayoutPanel tblChonKhoaVaLop;
        private Label lblChonKhoaHoc;
        private ComboBox cboChonKhoaHoc;
        private Label lblChonLopHoc;
        private ComboBox cboChonLopHoc;
        private FlowLayoutPanel fblThongTinDangKy;
        private Label lblNgayKhaiGiang;
        private Label lblHocPhi;
        private TableLayoutPanel tblLichHocChiTiet;
        private Label lblLichHocChiTiet;
        private DataGridView dgvLichHocChiTiet;
        private Label lblHoTenGV;
        private Label lblEmailGV;
        private Label lblChuY;
        private TextBox txtEmailDangKy;
    }
}
