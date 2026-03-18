namespace TechCenter_main.UserControls.GiaoVienUC
{
    partial class UC_ThemGiaoVien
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
            tbl = new TableLayoutPanel();
            tblHeader = new TableLayoutPanel();
            lblTitle = new Label();
            tblMainContent = new TableLayoutPanel();
            tblFooter = new TableLayoutPanel();
            tplContentFooter = new TableLayoutPanel();
            btnReset = new Button();
            btnBack = new Button();
            lblChuY = new Label();
            btnSave = new Button();
            tblContentTop = new TableLayoutPanel();
            tblInfoCoBan = new TableLayoutPanel();
            tblInfoCoBanTop = new TableLayoutPanel();
            tblInfoEmail = new TableLayoutPanel();
            label1 = new Label();
            txtEmail = new TextBox();
            tblInfoHoTen = new TableLayoutPanel();
            lblHoTen = new Label();
            txtHoTenGV = new TextBox();
            tblInfoCoBanBottom = new TableLayoutPanel();
            tableLayoutPanel1 = new TableLayoutPanel();
            lblGioiTinh = new Label();
            cboGioiTinh = new ComboBox();
            tblInfoCapDo = new TableLayoutPanel();
            lblNgaySinh = new Label();
            dtpNgaySinh = new DateTimePicker();
            tblInfoDiaChi = new TableLayoutPanel();
            lblDiaChi = new Label();
            tableLayoutPanel3 = new TableLayoutPanel();
            tblInfoDiaChiCuThe = new TableLayoutPanel();
            lblDiaChiCuThe = new Label();
            txtDiaChiCuThe = new TextBox();
            tblInfoPhuong = new TableLayoutPanel();
            lblPhuong = new Label();
            cboPhuong = new ComboBox();
            tblInfoTinh = new TableLayoutPanel();
            lblTinh = new Label();
            cboTinh = new ComboBox();
            tbl.SuspendLayout();
            tblHeader.SuspendLayout();
            tblMainContent.SuspendLayout();
            tblFooter.SuspendLayout();
            tplContentFooter.SuspendLayout();
            tblContentTop.SuspendLayout();
            tblInfoCoBan.SuspendLayout();
            tblInfoCoBanTop.SuspendLayout();
            tblInfoEmail.SuspendLayout();
            tblInfoHoTen.SuspendLayout();
            tblInfoCoBanBottom.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            tblInfoCapDo.SuspendLayout();
            tblInfoDiaChi.SuspendLayout();
            tableLayoutPanel3.SuspendLayout();
            tblInfoDiaChiCuThe.SuspendLayout();
            tblInfoPhuong.SuspendLayout();
            tblInfoTinh.SuspendLayout();
            SuspendLayout();
            // 
            // tbl
            // 
            tbl.ColumnCount = 1;
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tbl.Controls.Add(tblHeader, 0, 0);
            tbl.Controls.Add(tblMainContent, 0, 1);
            tbl.Dock = DockStyle.Fill;
            tbl.Location = new Point(0, 0);
            tbl.Name = "tbl";
            tbl.RowCount = 2;
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 80F));
            tbl.RowStyles.Add(new RowStyle());
            tbl.Size = new Size(1132, 677);
            tbl.TabIndex = 0;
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
            tblHeader.Size = new Size(1126, 74);
            tblHeader.TabIndex = 0;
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
            lblTitle.Size = new Size(313, 54);
            lblTitle.TabIndex = 4;
            lblTitle.Text = "THÊM GIÁO VIÊN";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tblMainContent
            // 
            tblMainContent.BackColor = Color.White;
            tblMainContent.ColumnCount = 1;
            tblMainContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblMainContent.Controls.Add(tblFooter, 0, 1);
            tblMainContent.Controls.Add(tblContentTop, 0, 0);
            tblMainContent.Dock = DockStyle.Fill;
            tblMainContent.Location = new Point(10, 90);
            tblMainContent.Margin = new Padding(10);
            tblMainContent.Name = "tblMainContent";
            tblMainContent.RowCount = 2;
            tblMainContent.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblMainContent.RowStyles.Add(new RowStyle(SizeType.Absolute, 100F));
            tblMainContent.Size = new Size(1112, 577);
            tblMainContent.TabIndex = 1;
            // 
            // tblFooter
            // 
            tblFooter.BackColor = Color.White;
            tblFooter.ColumnCount = 1;
            tblFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblFooter.Controls.Add(tplContentFooter, 0, 0);
            tblFooter.Dock = DockStyle.Fill;
            tblFooter.Location = new Point(3, 487);
            tblFooter.Margin = new Padding(3, 10, 3, 3);
            tblFooter.Name = "tblFooter";
            tblFooter.RowCount = 2;
            tblFooter.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
            tblFooter.RowStyles.Add(new RowStyle());
            tblFooter.Size = new Size(1106, 87);
            tblFooter.TabIndex = 1;
            // 
            // tplContentFooter
            // 
            tplContentFooter.ColumnCount = 4;
            tplContentFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 66.72105F));
            tplContentFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 11.174551F));
            tplContentFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 11.9902124F));
            tplContentFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
            tplContentFooter.Controls.Add(btnReset, 0, 0);
            tplContentFooter.Controls.Add(btnBack, 0, 0);
            tplContentFooter.Controls.Add(lblChuY, 0, 0);
            tplContentFooter.Controls.Add(btnSave, 3, 0);
            tplContentFooter.Dock = DockStyle.Fill;
            tplContentFooter.Location = new Point(0, 0);
            tplContentFooter.Margin = new Padding(0);
            tplContentFooter.Name = "tplContentFooter";
            tplContentFooter.RowCount = 1;
            tplContentFooter.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tplContentFooter.Size = new Size(1106, 72);
            tplContentFooter.TabIndex = 2;
            // 
            // btnReset
            // 
            btnReset.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnReset.BackColor = Color.FromArgb(37, 99, 235);
            btnReset.Cursor = Cursors.Hand;
            btnReset.FlatStyle = FlatStyle.Flat;
            btnReset.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnReset.ForeColor = Color.White;
            btnReset.Location = new Point(864, 20);
            btnReset.Margin = new Padding(3, 20, 20, 3);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(109, 49);
            btnReset.TabIndex = 8;
            btnReset.Text = "Đặt lại";
            btnReset.UseVisualStyleBackColor = false;
            btnReset.Click += btnReset_Click;
            // 
            // btnBack
            // 
            btnBack.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnBack.BackColor = Color.FromArgb(37, 99, 235);
            btnBack.Cursor = Cursors.Hand;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(741, 20);
            btnBack.Margin = new Padding(3, 20, 20, 3);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(100, 49);
            btnBack.TabIndex = 7;
            btnBack.Text = "Trở về";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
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
            lblChuY.Size = new Size(708, 72);
            lblChuY.TabIndex = 3;
            lblChuY.Text = "Xem kỹ thông tin trước khi lưu";
            lblChuY.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnSave
            // 
            btnSave.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnSave.BackColor = Color.FromArgb(37, 99, 235);
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(996, 20);
            btnSave.Margin = new Padding(3, 20, 20, 3);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(90, 49);
            btnSave.TabIndex = 9;
            btnSave.Text = "Lưu";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // tblContentTop
            // 
            tblContentTop.ColumnCount = 1;
            tblContentTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblContentTop.Controls.Add(tblInfoCoBan, 0, 0);
            tblContentTop.Controls.Add(tblInfoDiaChi, 0, 1);
            tblContentTop.Dock = DockStyle.Fill;
            tblContentTop.Location = new Point(3, 10);
            tblContentTop.Margin = new Padding(3, 10, 3, 3);
            tblContentTop.Name = "tblContentTop";
            tblContentTop.RowCount = 2;
            tblContentTop.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblContentTop.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblContentTop.Size = new Size(1106, 464);
            tblContentTop.TabIndex = 0;
            // 
            // tblInfoCoBan
            // 
            tblInfoCoBan.ColumnCount = 1;
            tblInfoCoBan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblInfoCoBan.Controls.Add(tblInfoCoBanTop, 0, 0);
            tblInfoCoBan.Controls.Add(tblInfoCoBanBottom, 0, 1);
            tblInfoCoBan.Dock = DockStyle.Fill;
            tblInfoCoBan.Location = new Point(3, 3);
            tblInfoCoBan.Name = "tblInfoCoBan";
            tblInfoCoBan.RowCount = 2;
            tblInfoCoBan.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblInfoCoBan.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblInfoCoBan.Size = new Size(1100, 226);
            tblInfoCoBan.TabIndex = 0;
            // 
            // tblInfoCoBanTop
            // 
            tblInfoCoBanTop.ColumnCount = 2;
            tblInfoCoBanTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblInfoCoBanTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblInfoCoBanTop.Controls.Add(tblInfoEmail, 0, 0);
            tblInfoCoBanTop.Controls.Add(tblInfoHoTen, 0, 0);
            tblInfoCoBanTop.Dock = DockStyle.Fill;
            tblInfoCoBanTop.Location = new Point(3, 3);
            tblInfoCoBanTop.Name = "tblInfoCoBanTop";
            tblInfoCoBanTop.RowCount = 1;
            tblInfoCoBanTop.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblInfoCoBanTop.Size = new Size(1094, 107);
            tblInfoCoBanTop.TabIndex = 0;
            // 
            // tblInfoEmail
            // 
            tblInfoEmail.ColumnCount = 1;
            tblInfoEmail.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblInfoEmail.Controls.Add(label1, 0, 0);
            tblInfoEmail.Controls.Add(txtEmail, 0, 1);
            tblInfoEmail.Dock = DockStyle.Fill;
            tblInfoEmail.Location = new Point(550, 3);
            tblInfoEmail.Name = "tblInfoEmail";
            tblInfoEmail.RowCount = 2;
            tblInfoEmail.RowStyles.Add(new RowStyle());
            tblInfoEmail.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblInfoEmail.Size = new Size(541, 101);
            tblInfoEmail.TabIndex = 9;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Dock = DockStyle.Fill;
            label1.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(60, 60, 60);
            label1.Location = new Point(10, 10);
            label1.Margin = new Padding(10);
            label1.Name = "label1";
            label1.Size = new Size(521, 38);
            label1.TabIndex = 4;
            label1.Text = "Email";
            // 
            // txtEmail
            // 
            txtEmail.Cursor = Cursors.IBeam;
            txtEmail.Dock = DockStyle.Fill;
            txtEmail.Font = new Font("Segoe UI", 12F);
            txtEmail.Location = new Point(10, 68);
            txtEmail.Margin = new Padding(10);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "Email";
            txtEmail.Size = new Size(521, 39);
            txtEmail.TabIndex = 1;
            txtEmail.KeyPress += txtEmail_KeyPress;
            // 
            // tblInfoHoTen
            // 
            tblInfoHoTen.ColumnCount = 1;
            tblInfoHoTen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblInfoHoTen.Controls.Add(lblHoTen, 0, 0);
            tblInfoHoTen.Controls.Add(txtHoTenGV, 0, 1);
            tblInfoHoTen.Dock = DockStyle.Fill;
            tblInfoHoTen.Location = new Point(3, 3);
            tblInfoHoTen.Name = "tblInfoHoTen";
            tblInfoHoTen.RowCount = 2;
            tblInfoHoTen.RowStyles.Add(new RowStyle());
            tblInfoHoTen.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblInfoHoTen.Size = new Size(541, 101);
            tblInfoHoTen.TabIndex = 7;
            // 
            // lblHoTen
            // 
            lblHoTen.AutoSize = true;
            lblHoTen.BackColor = Color.Transparent;
            lblHoTen.Dock = DockStyle.Fill;
            lblHoTen.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblHoTen.ForeColor = Color.FromArgb(60, 60, 60);
            lblHoTen.Location = new Point(10, 10);
            lblHoTen.Margin = new Padding(10);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Size = new Size(521, 38);
            lblHoTen.TabIndex = 4;
            lblHoTen.Text = "Họ và tên";
            // 
            // txtHoTenGV
            // 
            txtHoTenGV.Cursor = Cursors.IBeam;
            txtHoTenGV.Dock = DockStyle.Fill;
            txtHoTenGV.Font = new Font("Segoe UI", 12F);
            txtHoTenGV.Location = new Point(10, 68);
            txtHoTenGV.Margin = new Padding(10);
            txtHoTenGV.Name = "txtHoTenGV";
            txtHoTenGV.PlaceholderText = "Họ tên giáo viên";
            txtHoTenGV.Size = new Size(521, 39);
            txtHoTenGV.TabIndex = 1;
            txtHoTenGV.KeyPress += txtHoTenGV_KeyPress;
            // 
            // tblInfoCoBanBottom
            // 
            tblInfoCoBanBottom.ColumnCount = 2;
            tblInfoCoBanBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblInfoCoBanBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblInfoCoBanBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tblInfoCoBanBottom.Controls.Add(tableLayoutPanel1, 0, 0);
            tblInfoCoBanBottom.Controls.Add(tblInfoCapDo, 1, 0);
            tblInfoCoBanBottom.Dock = DockStyle.Fill;
            tblInfoCoBanBottom.Location = new Point(3, 116);
            tblInfoCoBanBottom.Name = "tblInfoCoBanBottom";
            tblInfoCoBanBottom.RowCount = 1;
            tblInfoCoBanBottom.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblInfoCoBanBottom.Size = new Size(1094, 107);
            tblInfoCoBanBottom.TabIndex = 1;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(lblGioiTinh, 0, 0);
            tableLayoutPanel1.Controls.Add(cboGioiTinh, 0, 1);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(3, 3);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle());
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(541, 101);
            tableLayoutPanel1.TabIndex = 11;
            // 
            // lblGioiTinh
            // 
            lblGioiTinh.AutoSize = true;
            lblGioiTinh.BackColor = Color.Transparent;
            lblGioiTinh.Dock = DockStyle.Fill;
            lblGioiTinh.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblGioiTinh.ForeColor = Color.FromArgb(60, 60, 60);
            lblGioiTinh.Location = new Point(10, 10);
            lblGioiTinh.Margin = new Padding(10);
            lblGioiTinh.Name = "lblGioiTinh";
            lblGioiTinh.Size = new Size(521, 38);
            lblGioiTinh.TabIndex = 8;
            lblGioiTinh.Text = "Giới tính";
            lblGioiTinh.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cboGioiTinh
            // 
            cboGioiTinh.Cursor = Cursors.Hand;
            cboGioiTinh.Dock = DockStyle.Fill;
            cboGioiTinh.DropDownStyle = ComboBoxStyle.DropDownList;
            cboGioiTinh.Font = new Font("Segoe UI", 12F);
            cboGioiTinh.FormattingEnabled = true;
            cboGioiTinh.Location = new Point(10, 68);
            cboGioiTinh.Margin = new Padding(10);
            cboGioiTinh.Name = "cboGioiTinh";
            cboGioiTinh.Size = new Size(521, 40);
            cboGioiTinh.TabIndex = 3;
            // 
            // tblInfoCapDo
            // 
            tblInfoCapDo.ColumnCount = 1;
            tblInfoCapDo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblInfoCapDo.Controls.Add(lblNgaySinh, 0, 0);
            tblInfoCapDo.Controls.Add(dtpNgaySinh, 0, 1);
            tblInfoCapDo.Dock = DockStyle.Fill;
            tblInfoCapDo.Location = new Point(550, 3);
            tblInfoCapDo.Name = "tblInfoCapDo";
            tblInfoCapDo.RowCount = 2;
            tblInfoCapDo.RowStyles.Add(new RowStyle());
            tblInfoCapDo.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblInfoCapDo.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tblInfoCapDo.Size = new Size(541, 101);
            tblInfoCapDo.TabIndex = 10;
            // 
            // lblNgaySinh
            // 
            lblNgaySinh.AutoSize = true;
            lblNgaySinh.BackColor = Color.Transparent;
            lblNgaySinh.Dock = DockStyle.Fill;
            lblNgaySinh.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblNgaySinh.ForeColor = Color.FromArgb(60, 60, 60);
            lblNgaySinh.Location = new Point(10, 10);
            lblNgaySinh.Margin = new Padding(10);
            lblNgaySinh.Name = "lblNgaySinh";
            lblNgaySinh.Size = new Size(521, 38);
            lblNgaySinh.TabIndex = 8;
            lblNgaySinh.Text = "Ngày sinh";
            lblNgaySinh.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dtpNgaySinh
            // 
            dtpNgaySinh.Cursor = Cursors.Hand;
            dtpNgaySinh.Dock = DockStyle.Fill;
            dtpNgaySinh.Font = new Font("Segoe UI", 12F);
            dtpNgaySinh.Location = new Point(10, 68);
            dtpNgaySinh.Margin = new Padding(10);
            dtpNgaySinh.Name = "dtpNgaySinh";
            dtpNgaySinh.Size = new Size(521, 39);
            dtpNgaySinh.TabIndex = 9;
            dtpNgaySinh.ValueChanged += dtpNgaySinh_ValueChanged;
            // 
            // tblInfoDiaChi
            // 
            tblInfoDiaChi.ColumnCount = 1;
            tblInfoDiaChi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblInfoDiaChi.Controls.Add(lblDiaChi, 0, 0);
            tblInfoDiaChi.Controls.Add(tableLayoutPanel3, 0, 1);
            tblInfoDiaChi.Dock = DockStyle.Fill;
            tblInfoDiaChi.Location = new Point(3, 235);
            tblInfoDiaChi.Name = "tblInfoDiaChi";
            tblInfoDiaChi.RowCount = 2;
            tblInfoDiaChi.RowStyles.Add(new RowStyle(SizeType.Percent, 18.333334F));
            tblInfoDiaChi.RowStyles.Add(new RowStyle(SizeType.Percent, 81.6666641F));
            tblInfoDiaChi.Size = new Size(1100, 226);
            tblInfoDiaChi.TabIndex = 1;
            // 
            // lblDiaChi
            // 
            lblDiaChi.AutoSize = true;
            lblDiaChi.Dock = DockStyle.Fill;
            lblDiaChi.Font = new Font("Segoe UI", 15F, FontStyle.Bold | FontStyle.Italic);
            lblDiaChi.ForeColor = SystemColors.ControlText;
            lblDiaChi.Location = new Point(3, 0);
            lblDiaChi.Name = "lblDiaChi";
            lblDiaChi.Size = new Size(1094, 41);
            lblDiaChi.TabIndex = 0;
            lblDiaChi.Text = "Địa chỉ (sau sáp nhập):";
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.ColumnCount = 3;
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel3.Controls.Add(tblInfoDiaChiCuThe, 0, 0);
            tableLayoutPanel3.Controls.Add(tblInfoPhuong, 0, 0);
            tableLayoutPanel3.Controls.Add(tblInfoTinh, 0, 0);
            tableLayoutPanel3.Dock = DockStyle.Fill;
            tableLayoutPanel3.Location = new Point(3, 44);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 1;
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel3.Size = new Size(1094, 179);
            tableLayoutPanel3.TabIndex = 1;
            // 
            // tblInfoDiaChiCuThe
            // 
            tblInfoDiaChiCuThe.ColumnCount = 1;
            tblInfoDiaChiCuThe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblInfoDiaChiCuThe.Controls.Add(lblDiaChiCuThe, 0, 0);
            tblInfoDiaChiCuThe.Controls.Add(txtDiaChiCuThe, 0, 1);
            tblInfoDiaChiCuThe.Dock = DockStyle.Fill;
            tblInfoDiaChiCuThe.Location = new Point(731, 3);
            tblInfoDiaChiCuThe.Name = "tblInfoDiaChiCuThe";
            tblInfoDiaChiCuThe.RowCount = 2;
            tblInfoDiaChiCuThe.RowStyles.Add(new RowStyle());
            tblInfoDiaChiCuThe.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblInfoDiaChiCuThe.Size = new Size(360, 173);
            tblInfoDiaChiCuThe.TabIndex = 10;
            // 
            // lblDiaChiCuThe
            // 
            lblDiaChiCuThe.AutoSize = true;
            lblDiaChiCuThe.BackColor = Color.Transparent;
            lblDiaChiCuThe.Dock = DockStyle.Fill;
            lblDiaChiCuThe.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblDiaChiCuThe.ForeColor = Color.FromArgb(60, 60, 60);
            lblDiaChiCuThe.Location = new Point(10, 10);
            lblDiaChiCuThe.Margin = new Padding(10);
            lblDiaChiCuThe.Name = "lblDiaChiCuThe";
            lblDiaChiCuThe.Size = new Size(340, 38);
            lblDiaChiCuThe.TabIndex = 4;
            lblDiaChiCuThe.Text = "Địa chỉ cụ thể";
            // 
            // txtDiaChiCuThe
            // 
            txtDiaChiCuThe.Cursor = Cursors.IBeam;
            txtDiaChiCuThe.Dock = DockStyle.Fill;
            txtDiaChiCuThe.Font = new Font("Segoe UI", 12F);
            txtDiaChiCuThe.Location = new Point(10, 68);
            txtDiaChiCuThe.Margin = new Padding(10);
            txtDiaChiCuThe.Name = "txtDiaChiCuThe";
            txtDiaChiCuThe.PlaceholderText = "Số nhà, đường, hẻm ...";
            txtDiaChiCuThe.Size = new Size(340, 39);
            txtDiaChiCuThe.TabIndex = 1;
            txtDiaChiCuThe.KeyPress += txtDiaChiCuThe_KeyPress;
            // 
            // tblInfoPhuong
            // 
            tblInfoPhuong.ColumnCount = 1;
            tblInfoPhuong.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblInfoPhuong.Controls.Add(lblPhuong, 0, 0);
            tblInfoPhuong.Controls.Add(cboPhuong, 0, 1);
            tblInfoPhuong.Dock = DockStyle.Fill;
            tblInfoPhuong.Location = new Point(367, 3);
            tblInfoPhuong.Name = "tblInfoPhuong";
            tblInfoPhuong.RowCount = 2;
            tblInfoPhuong.RowStyles.Add(new RowStyle());
            tblInfoPhuong.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblInfoPhuong.Size = new Size(358, 173);
            tblInfoPhuong.TabIndex = 9;
            // 
            // lblPhuong
            // 
            lblPhuong.AutoSize = true;
            lblPhuong.BackColor = Color.Transparent;
            lblPhuong.Dock = DockStyle.Fill;
            lblPhuong.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblPhuong.ForeColor = Color.FromArgb(60, 60, 60);
            lblPhuong.Location = new Point(10, 10);
            lblPhuong.Margin = new Padding(10);
            lblPhuong.Name = "lblPhuong";
            lblPhuong.Size = new Size(338, 38);
            lblPhuong.TabIndex = 8;
            lblPhuong.Text = "Phường/xã";
            lblPhuong.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cboPhuong
            // 
            cboPhuong.Cursor = Cursors.Hand;
            cboPhuong.Dock = DockStyle.Fill;
            cboPhuong.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPhuong.Font = new Font("Segoe UI", 12F);
            cboPhuong.FormattingEnabled = true;
            cboPhuong.Location = new Point(10, 68);
            cboPhuong.Margin = new Padding(10);
            cboPhuong.Name = "cboPhuong";
            cboPhuong.Size = new Size(338, 40);
            cboPhuong.TabIndex = 3;
            // 
            // tblInfoTinh
            // 
            tblInfoTinh.ColumnCount = 1;
            tblInfoTinh.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblInfoTinh.Controls.Add(lblTinh, 0, 0);
            tblInfoTinh.Controls.Add(cboTinh, 0, 1);
            tblInfoTinh.Dock = DockStyle.Fill;
            tblInfoTinh.Location = new Point(3, 3);
            tblInfoTinh.Name = "tblInfoTinh";
            tblInfoTinh.RowCount = 2;
            tblInfoTinh.RowStyles.Add(new RowStyle());
            tblInfoTinh.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblInfoTinh.Size = new Size(358, 173);
            tblInfoTinh.TabIndex = 8;
            // 
            // lblTinh
            // 
            lblTinh.AutoSize = true;
            lblTinh.BackColor = Color.Transparent;
            lblTinh.Dock = DockStyle.Fill;
            lblTinh.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTinh.ForeColor = Color.FromArgb(60, 60, 60);
            lblTinh.Location = new Point(10, 10);
            lblTinh.Margin = new Padding(10);
            lblTinh.Name = "lblTinh";
            lblTinh.Size = new Size(338, 38);
            lblTinh.TabIndex = 8;
            lblTinh.Text = "Tỉnh/Thành phố";
            lblTinh.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cboTinh
            // 
            cboTinh.Cursor = Cursors.Hand;
            cboTinh.Dock = DockStyle.Fill;
            cboTinh.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTinh.Font = new Font("Segoe UI", 12F);
            cboTinh.FormattingEnabled = true;
            cboTinh.Location = new Point(10, 68);
            cboTinh.Margin = new Padding(10);
            cboTinh.Name = "cboTinh";
            cboTinh.Size = new Size(338, 40);
            cboTinh.TabIndex = 3;
            cboTinh.SelectedIndexChanged += cboTinh_SelectedIndexChanged;
            // 
            // UC_ThemGiaoVien
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tbl);
            Name = "UC_ThemGiaoVien";
            Size = new Size(1132, 677);
            Load += UC_ThemGiaoVien_Load;
            tbl.ResumeLayout(false);
            tblHeader.ResumeLayout(false);
            tblHeader.PerformLayout();
            tblMainContent.ResumeLayout(false);
            tblFooter.ResumeLayout(false);
            tplContentFooter.ResumeLayout(false);
            tplContentFooter.PerformLayout();
            tblContentTop.ResumeLayout(false);
            tblInfoCoBan.ResumeLayout(false);
            tblInfoCoBanTop.ResumeLayout(false);
            tblInfoEmail.ResumeLayout(false);
            tblInfoEmail.PerformLayout();
            tblInfoHoTen.ResumeLayout(false);
            tblInfoHoTen.PerformLayout();
            tblInfoCoBanBottom.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            tblInfoCapDo.ResumeLayout(false);
            tblInfoCapDo.PerformLayout();
            tblInfoDiaChi.ResumeLayout(false);
            tblInfoDiaChi.PerformLayout();
            tableLayoutPanel3.ResumeLayout(false);
            tblInfoDiaChiCuThe.ResumeLayout(false);
            tblInfoDiaChiCuThe.PerformLayout();
            tblInfoPhuong.ResumeLayout(false);
            tblInfoPhuong.PerformLayout();
            tblInfoTinh.ResumeLayout(false);
            tblInfoTinh.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tbl;
        private TableLayoutPanel tblHeader;
        private Label lblTitle;
        private TableLayoutPanel tblMainContent;
        private TableLayoutPanel tblFooter;
        private TableLayoutPanel tplContentFooter;
        private Button btnReset;
        private Button btnBack;
        private Label lblChuY;
        private Button btnSave;
        private TableLayoutPanel tblContentTop;
        private TableLayoutPanel tblInfoCoBan;
        private TableLayoutPanel tblInfoCoBanTop;
        private TableLayoutPanel tblInfoHoTen;
        private Label lblHoTen;
        private TextBox txtHoTenGV;
        private TableLayoutPanel tblInfoCoBanBottom;
        private TableLayoutPanel tblInfoEmail;
        private Label label1;
        private TextBox txtEmail;
        private TableLayoutPanel tableLayoutPanel1;
        private Label lblGioiTinh;
        private ComboBox cboGioiTinh;
        private TableLayoutPanel tblInfoCapDo;
        private Label lblNgaySinh;
        private TableLayoutPanel tblInfoDiaChi;
        private Label lblDiaChi;
        private TableLayoutPanel tableLayoutPanel3;
        private TableLayoutPanel tblInfoDiaChiCuThe;
        private Label lblDiaChiCuThe;
        private TextBox txtDiaChiCuThe;
        private TableLayoutPanel tblInfoPhuong;
        private Label lblPhuong;
        private ComboBox cboPhuong;
        private TableLayoutPanel tblInfoTinh;
        private Label lblTinh;
        private ComboBox cboTinh;
        private DateTimePicker dtpNgaySinh;
    }
}
