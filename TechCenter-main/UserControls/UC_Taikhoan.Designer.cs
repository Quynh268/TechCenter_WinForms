namespace TechCenter_main.UserControls
{
    partial class UC_Taikhoan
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle9 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            txtSearchEmail = new TextBox();
            tblEmailFilter = new TableLayoutPanel();
            lblEmailFilter = new Label();
            lblVaiTroFilter = new Label();
            cboSearchVaiTro = new ComboBox();
            tblVaiTroFilter = new TableLayoutPanel();
            tblFilter = new TableLayoutPanel();
            tblTrangThaiFilter = new TableLayoutPanel();
            lblTrangThaiFilter = new Label();
            cboSearchTrangThai = new ComboBox();
            cboPageSize = new ComboBox();
            lblPagingInfo = new Label();
            btnTrangDau = new Button();
            btnTrangTruoc = new Button();
            fblPagingNumbers = new FlowLayoutPanel();
            lblSoLuongHienThi = new Label();
            tblPageInfo = new TableLayoutPanel();
            btnTrangSau = new Button();
            flpPagingButtons = new FlowLayoutPanel();
            btnTrangCuoi = new Button();
            tblPagination = new TableLayoutPanel();
            tblContentMain = new TableLayoutPanel();
            dgvTaiKhoan = new DataGridView();
            STT = new DataGridViewTextBoxColumn();
            Id_TaiKhoan = new DataGridViewTextBoxColumn();
            TenDangNhap = new DataGridViewTextBoxColumn();
            Email = new DataGridViewTextBoxColumn();
            NgayTao = new DataGridViewTextBoxColumn();
            TrangThai = new DataGridViewTextBoxColumn();
            btnAddGiaoVien = new Button();
            lblTitle = new Label();
            tableLayoutPanelHeader = new TableLayoutPanel();
            tableLayoutPanelMain = new TableLayoutPanel();
            tblEmailFilter.SuspendLayout();
            tblVaiTroFilter.SuspendLayout();
            tblFilter.SuspendLayout();
            tblTrangThaiFilter.SuspendLayout();
            tblPageInfo.SuspendLayout();
            flpPagingButtons.SuspendLayout();
            tblPagination.SuspendLayout();
            tblContentMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTaiKhoan).BeginInit();
            tableLayoutPanelHeader.SuspendLayout();
            tableLayoutPanelMain.SuspendLayout();
            SuspendLayout();
            // 
            // txtSearchEmail
            // 
            txtSearchEmail.Cursor = Cursors.IBeam;
            txtSearchEmail.Dock = DockStyle.Fill;
            txtSearchEmail.Font = new Font("Segoe UI", 12F);
            txtSearchEmail.Location = new Point(10, 68);
            txtSearchEmail.Margin = new Padding(10);
            txtSearchEmail.Name = "txtSearchEmail";
            txtSearchEmail.PlaceholderText = "Tìm kiếm theo Emai";
            txtSearchEmail.Size = new Size(347, 39);
            txtSearchEmail.TabIndex = 1;
            txtSearchEmail.TextChanged += txtSearchEmail_TextChanged;
            // 
            // tblEmailFilter
            // 
            tblEmailFilter.ColumnCount = 1;
            tblEmailFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblEmailFilter.Controls.Add(lblEmailFilter, 0, 0);
            tblEmailFilter.Controls.Add(txtSearchEmail, 0, 1);
            tblEmailFilter.Dock = DockStyle.Fill;
            tblEmailFilter.Location = new Point(3, 3);
            tblEmailFilter.Name = "tblEmailFilter";
            tblEmailFilter.RowCount = 2;
            tblEmailFilter.RowStyles.Add(new RowStyle());
            tblEmailFilter.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblEmailFilter.Size = new Size(367, 68);
            tblEmailFilter.TabIndex = 7;
            // 
            // lblEmailFilter
            // 
            lblEmailFilter.AutoSize = true;
            lblEmailFilter.BackColor = Color.Transparent;
            lblEmailFilter.Dock = DockStyle.Fill;
            lblEmailFilter.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblEmailFilter.ForeColor = Color.FromArgb(60, 60, 60);
            lblEmailFilter.Location = new Point(10, 10);
            lblEmailFilter.Margin = new Padding(10);
            lblEmailFilter.Name = "lblEmailFilter";
            lblEmailFilter.Size = new Size(347, 38);
            lblEmailFilter.TabIndex = 4;
            lblEmailFilter.Text = "Email";
            // 
            // lblVaiTroFilter
            // 
            lblVaiTroFilter.AutoSize = true;
            lblVaiTroFilter.BackColor = Color.Transparent;
            lblVaiTroFilter.Dock = DockStyle.Fill;
            lblVaiTroFilter.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblVaiTroFilter.ForeColor = Color.FromArgb(60, 60, 60);
            lblVaiTroFilter.Location = new Point(10, 10);
            lblVaiTroFilter.Margin = new Padding(10);
            lblVaiTroFilter.Name = "lblVaiTroFilter";
            lblVaiTroFilter.Size = new Size(347, 38);
            lblVaiTroFilter.TabIndex = 8;
            lblVaiTroFilter.Text = "Vai trò";
            lblVaiTroFilter.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cboSearchVaiTro
            // 
            cboSearchVaiTro.Cursor = Cursors.Hand;
            cboSearchVaiTro.Dock = DockStyle.Fill;
            cboSearchVaiTro.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSearchVaiTro.Font = new Font("Segoe UI", 12F);
            cboSearchVaiTro.FormattingEnabled = true;
            cboSearchVaiTro.Location = new Point(10, 68);
            cboSearchVaiTro.Margin = new Padding(10);
            cboSearchVaiTro.Name = "cboSearchVaiTro";
            cboSearchVaiTro.Size = new Size(347, 40);
            cboSearchVaiTro.TabIndex = 3;
            cboSearchVaiTro.SelectedIndexChanged += cboSearchVaiTro_SelectedIndexChanged;
            // 
            // tblVaiTroFilter
            // 
            tblVaiTroFilter.ColumnCount = 1;
            tblVaiTroFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblVaiTroFilter.Controls.Add(lblVaiTroFilter, 0, 0);
            tblVaiTroFilter.Controls.Add(cboSearchVaiTro, 0, 1);
            tblVaiTroFilter.Dock = DockStyle.Fill;
            tblVaiTroFilter.Location = new Point(376, 3);
            tblVaiTroFilter.Name = "tblVaiTroFilter";
            tblVaiTroFilter.RowCount = 2;
            tblVaiTroFilter.RowStyles.Add(new RowStyle());
            tblVaiTroFilter.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblVaiTroFilter.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tblVaiTroFilter.Size = new Size(367, 68);
            tblVaiTroFilter.TabIndex = 12;
            // 
            // tblFilter
            // 
            tblFilter.BackColor = Color.White;
            tblFilter.ColumnCount = 3;
            tblFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tblFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tblFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tblFilter.Controls.Add(tblTrangThaiFilter, 0, 0);
            tblFilter.Controls.Add(tblVaiTroFilter, 0, 0);
            tblFilter.Controls.Add(tblEmailFilter, 0, 0);
            tblFilter.Dock = DockStyle.Fill;
            tblFilter.Location = new Point(3, 3);
            tblFilter.Name = "tblFilter";
            tblFilter.RowCount = 1;
            tblFilter.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblFilter.Size = new Size(1119, 74);
            tblFilter.TabIndex = 1;
            // 
            // tblTrangThaiFilter
            // 
            tblTrangThaiFilter.ColumnCount = 1;
            tblTrangThaiFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblTrangThaiFilter.Controls.Add(lblTrangThaiFilter, 0, 0);
            tblTrangThaiFilter.Controls.Add(cboSearchTrangThai, 0, 1);
            tblTrangThaiFilter.Dock = DockStyle.Fill;
            tblTrangThaiFilter.Location = new Point(749, 3);
            tblTrangThaiFilter.Name = "tblTrangThaiFilter";
            tblTrangThaiFilter.RowCount = 2;
            tblTrangThaiFilter.RowStyles.Add(new RowStyle());
            tblTrangThaiFilter.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblTrangThaiFilter.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tblTrangThaiFilter.Size = new Size(367, 68);
            tblTrangThaiFilter.TabIndex = 13;
            // 
            // lblTrangThaiFilter
            // 
            lblTrangThaiFilter.AutoSize = true;
            lblTrangThaiFilter.BackColor = Color.Transparent;
            lblTrangThaiFilter.Dock = DockStyle.Fill;
            lblTrangThaiFilter.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTrangThaiFilter.ForeColor = Color.FromArgb(60, 60, 60);
            lblTrangThaiFilter.Location = new Point(10, 10);
            lblTrangThaiFilter.Margin = new Padding(10);
            lblTrangThaiFilter.Name = "lblTrangThaiFilter";
            lblTrangThaiFilter.Size = new Size(347, 38);
            lblTrangThaiFilter.TabIndex = 8;
            lblTrangThaiFilter.Text = "Trạng thái";
            lblTrangThaiFilter.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cboSearchTrangThai
            // 
            cboSearchTrangThai.Cursor = Cursors.Hand;
            cboSearchTrangThai.Dock = DockStyle.Fill;
            cboSearchTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSearchTrangThai.Font = new Font("Segoe UI", 12F);
            cboSearchTrangThai.FormattingEnabled = true;
            cboSearchTrangThai.Location = new Point(10, 68);
            cboSearchTrangThai.Margin = new Padding(10);
            cboSearchTrangThai.Name = "cboSearchTrangThai";
            cboSearchTrangThai.Size = new Size(347, 40);
            cboSearchTrangThai.TabIndex = 3;
            cboSearchTrangThai.SelectedIndexChanged += cboSearchTrangThai_SelectedIndexChanged;
            // 
            // cboPageSize
            // 
            cboPageSize.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPageSize.FormattingEnabled = true;
            cboPageSize.Location = new Point(88, 0);
            cboPageSize.Margin = new Padding(3, 0, 3, 0);
            cboPageSize.Name = "cboPageSize";
            cboPageSize.Size = new Size(54, 33);
            cboPageSize.TabIndex = 1;
            cboPageSize.SelectedIndexChanged += cboPageSize_SelectedIndexChanged;
            // 
            // lblPagingInfo
            // 
            lblPagingInfo.AutoSize = true;
            lblPagingInfo.Location = new Point(153, 0);
            lblPagingInfo.Name = "lblPagingInfo";
            lblPagingInfo.Size = new Size(308, 25);
            lblPagingInfo.TabIndex = 2;
            lblPagingInfo.Text = "Hiển thị các dòng từ ... đến ... trong ...";
            // 
            // btnTrangDau
            // 
            btnTrangDau.Location = new Point(3, 3);
            btnTrangDau.Name = "btnTrangDau";
            btnTrangDau.Size = new Size(53, 34);
            btnTrangDau.TabIndex = 0;
            btnTrangDau.Text = "<<";
            btnTrangDau.UseVisualStyleBackColor = true;
            btnTrangDau.Click += btnPaging_Click;
            // 
            // btnTrangTruoc
            // 
            btnTrangTruoc.Location = new Point(62, 3);
            btnTrangTruoc.Name = "btnTrangTruoc";
            btnTrangTruoc.Size = new Size(53, 34);
            btnTrangTruoc.TabIndex = 1;
            btnTrangTruoc.Text = "<";
            btnTrangTruoc.UseVisualStyleBackColor = true;
            btnTrangTruoc.Click += btnPaging_Click;
            // 
            // fblPagingNumbers
            // 
            fblPagingNumbers.AutoSize = true;
            fblPagingNumbers.Location = new Point(121, 3);
            fblPagingNumbers.Name = "fblPagingNumbers";
            fblPagingNumbers.Size = new Size(0, 0);
            fblPagingNumbers.TabIndex = 6;
            fblPagingNumbers.WrapContents = false;
            // 
            // lblSoLuongHienThi
            // 
            lblSoLuongHienThi.AutoSize = true;
            lblSoLuongHienThi.Location = new Point(3, 0);
            lblSoLuongHienThi.Name = "lblSoLuongHienThi";
            lblSoLuongHienThi.Size = new Size(73, 25);
            lblSoLuongHienThi.TabIndex = 0;
            lblSoLuongHienThi.Text = "Hiển thị";
            // 
            // tblPageInfo
            // 
            tblPageInfo.ColumnCount = 3;
            tblPageInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 85F));
            tblPageInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 65F));
            tblPageInfo.ColumnStyles.Add(new ColumnStyle());
            tblPageInfo.Controls.Add(lblSoLuongHienThi, 0, 0);
            tblPageInfo.Controls.Add(cboPageSize, 1, 0);
            tblPageInfo.Controls.Add(lblPagingInfo, 2, 0);
            tblPageInfo.Dock = DockStyle.Fill;
            tblPageInfo.Location = new Point(730, 3);
            tblPageInfo.Name = "tblPageInfo";
            tblPageInfo.RowCount = 1;
            tblPageInfo.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblPageInfo.Size = new Size(386, 59);
            tblPageInfo.TabIndex = 1;
            // 
            // btnTrangSau
            // 
            btnTrangSau.Location = new Point(127, 3);
            btnTrangSau.Name = "btnTrangSau";
            btnTrangSau.Size = new Size(53, 34);
            btnTrangSau.TabIndex = 2;
            btnTrangSau.Text = ">";
            btnTrangSau.UseVisualStyleBackColor = true;
            btnTrangSau.Click += btnPaging_Click;
            // 
            // flpPagingButtons
            // 
            flpPagingButtons.Controls.Add(btnTrangDau);
            flpPagingButtons.Controls.Add(btnTrangTruoc);
            flpPagingButtons.Controls.Add(fblPagingNumbers);
            flpPagingButtons.Controls.Add(btnTrangSau);
            flpPagingButtons.Controls.Add(btnTrangCuoi);
            flpPagingButtons.Dock = DockStyle.Fill;
            flpPagingButtons.Location = new Point(3, 3);
            flpPagingButtons.Name = "flpPagingButtons";
            flpPagingButtons.Size = new Size(721, 59);
            flpPagingButtons.TabIndex = 0;
            flpPagingButtons.WrapContents = false;
            // 
            // btnTrangCuoi
            // 
            btnTrangCuoi.Location = new Point(186, 3);
            btnTrangCuoi.Name = "btnTrangCuoi";
            btnTrangCuoi.Size = new Size(53, 34);
            btnTrangCuoi.TabIndex = 3;
            btnTrangCuoi.Text = ">>";
            btnTrangCuoi.UseVisualStyleBackColor = true;
            btnTrangCuoi.Click += btnPaging_Click;
            // 
            // tblPagination
            // 
            tblPagination.ColumnCount = 2;
            tblPagination.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            tblPagination.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            tblPagination.Controls.Add(flpPagingButtons, 0, 0);
            tblPagination.Controls.Add(tblPageInfo, 1, 0);
            tblPagination.Dock = DockStyle.Fill;
            tblPagination.Location = new Point(3, 540);
            tblPagination.Name = "tblPagination";
            tblPagination.RowCount = 1;
            tblPagination.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tblPagination.Size = new Size(1119, 65);
            tblPagination.TabIndex = 4;
            // 
            // tblContentMain
            // 
            tblContentMain.ColumnCount = 1;
            tblContentMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblContentMain.Controls.Add(tblPagination, 0, 2);
            tblContentMain.Controls.Add(dgvTaiKhoan, 0, 1);
            tblContentMain.Controls.Add(tblFilter, 0, 0);
            tblContentMain.Dock = DockStyle.Fill;
            tblContentMain.Location = new Point(3, 83);
            tblContentMain.Name = "tblContentMain";
            tblContentMain.RowCount = 3;
            tblContentMain.RowStyles.Add(new RowStyle(SizeType.Percent, 15F));
            tblContentMain.RowStyles.Add(new RowStyle(SizeType.Percent, 85F));
            tblContentMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
            tblContentMain.Size = new Size(1125, 608);
            tblContentMain.TabIndex = 1;
            // 
            // dgvTaiKhoan
            // 
            dgvTaiKhoan.AllowUserToAddRows = false;
            dgvTaiKhoan.AllowUserToResizeColumns = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(249, 250, 251);
            dgvTaiKhoan.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvTaiKhoan.BackgroundColor = Color.White;
            dgvTaiKhoan.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.LightGray;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvTaiKhoan.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvTaiKhoan.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTaiKhoan.Columns.AddRange(new DataGridViewColumn[] { STT, Id_TaiKhoan, TenDangNhap, Email, NgayTao, TrangThai });
            dataGridViewCellStyle9.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = Color.FromArgb(240, 242, 245);
            dataGridViewCellStyle9.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle9.ForeColor = Color.FromArgb(33, 37, 41);
            dataGridViewCellStyle9.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle9.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle9.WrapMode = DataGridViewTriState.False;
            dgvTaiKhoan.DefaultCellStyle = dataGridViewCellStyle9;
            dgvTaiKhoan.Dock = DockStyle.Fill;
            dgvTaiKhoan.EnableHeadersVisualStyles = false;
            dgvTaiKhoan.Location = new Point(3, 83);
            dgvTaiKhoan.Name = "dgvTaiKhoan";
            dgvTaiKhoan.RowHeadersWidth = 62;
            dgvTaiKhoan.RowTemplate.Height = 60;
            dgvTaiKhoan.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTaiKhoan.Size = new Size(1119, 451);
            dgvTaiKhoan.TabIndex = 3;
            dgvTaiKhoan.CellClick += dgvTaiKhoan_CellClick;
            dgvTaiKhoan.CellFormatting += dgvTaiKhoan_CellFormatting;
            dgvTaiKhoan.CellMouseMove += dgvTaiKhoan_CellMouseMove;
            dgvTaiKhoan.CellToolTipTextNeeded += dgvTaiKhoan_CellToolTipTextNeeded;
            dgvTaiKhoan.DataBindingComplete += dgvTaiKhoan_DataBindingComplete;
            // 
            // STT
            // 
            STT.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            STT.DataPropertyName = "STT";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = Color.White;
            STT.DefaultCellStyle = dataGridViewCellStyle3;
            STT.HeaderText = "#";
            STT.MinimumWidth = 8;
            STT.Name = "STT";
            STT.ReadOnly = true;
            STT.SortMode = DataGridViewColumnSortMode.NotSortable;
            STT.Width = 50;
            // 
            // Id_TaiKhoan
            // 
            Id_TaiKhoan.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            Id_TaiKhoan.DataPropertyName = "Id_TaiKhoan";
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            Id_TaiKhoan.DefaultCellStyle = dataGridViewCellStyle4;
            Id_TaiKhoan.HeaderText = "Id tài khoản";
            Id_TaiKhoan.MinimumWidth = 8;
            Id_TaiKhoan.Name = "Id_TaiKhoan";
            Id_TaiKhoan.ReadOnly = true;
            Id_TaiKhoan.Width = 150;
            // 
            // TenDangNhap
            // 
            TenDangNhap.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            TenDangNhap.DataPropertyName = "TenDangNhap";
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleCenter;
            TenDangNhap.DefaultCellStyle = dataGridViewCellStyle5;
            TenDangNhap.HeaderText = "Tên đăng nhập";
            TenDangNhap.MinimumWidth = 8;
            TenDangNhap.Name = "TenDangNhap";
            TenDangNhap.ReadOnly = true;
            // 
            // Email
            // 
            Email.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Email.DataPropertyName = "Email";
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleCenter;
            Email.DefaultCellStyle = dataGridViewCellStyle6;
            Email.HeaderText = "Email";
            Email.MinimumWidth = 8;
            Email.Name = "Email";
            Email.ReadOnly = true;
            // 
            // NgayTao
            // 
            NgayTao.DataPropertyName = "NgayTao";
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleCenter;
            NgayTao.DefaultCellStyle = dataGridViewCellStyle7;
            NgayTao.HeaderText = "Ngày tạo";
            NgayTao.MinimumWidth = 8;
            NgayTao.Name = "NgayTao";
            NgayTao.ReadOnly = true;
            NgayTao.Width = 150;
            // 
            // TrangThai
            // 
            TrangThai.DataPropertyName = "Is_Active";
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleCenter;
            TrangThai.DefaultCellStyle = dataGridViewCellStyle8;
            TrangThai.HeaderText = "Trạng thái";
            TrangThai.MinimumWidth = 8;
            TrangThai.Name = "TrangThai";
            TrangThai.ReadOnly = true;
            TrangThai.Width = 170;
            // 
            // btnAddGiaoVien
            // 
            btnAddGiaoVien.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            btnAddGiaoVien.BackColor = Color.FromArgb(37, 99, 235);
            btnAddGiaoVien.Cursor = Cursors.Hand;
            btnAddGiaoVien.FlatStyle = FlatStyle.Flat;
            btnAddGiaoVien.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnAddGiaoVien.ForeColor = Color.White;
            btnAddGiaoVien.Location = new Point(851, 20);
            btnAddGiaoVien.Margin = new Padding(3, 20, 3, 3);
            btnAddGiaoVien.Name = "btnAddGiaoVien";
            btnAddGiaoVien.Size = new Size(277, 57);
            btnAddGiaoVien.TabIndex = 4;
            btnAddGiaoVien.Text = "+ Thêm giáo viên";
            btnAddGiaoVien.UseVisualStyleBackColor = false;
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
            lblTitle.Size = new Size(380, 60);
            lblTitle.TabIndex = 3;
            lblTitle.Text = "QUẢN LÝ TÀI KHOẢN";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tableLayoutPanelHeader
            // 
            tableLayoutPanelHeader.ColumnCount = 2;
            tableLayoutPanelHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 75F));
            tableLayoutPanelHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanelHeader.Controls.Add(btnAddGiaoVien, 1, 0);
            tableLayoutPanelHeader.Controls.Add(lblTitle, 0, 0);
            tableLayoutPanelHeader.Dock = DockStyle.Fill;
            tableLayoutPanelHeader.Location = new Point(0, 0);
            tableLayoutPanelHeader.Margin = new Padding(0);
            tableLayoutPanelHeader.Name = "tableLayoutPanelHeader";
            tableLayoutPanelHeader.RowCount = 1;
            tableLayoutPanelHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanelHeader.Size = new Size(1131, 80);
            tableLayoutPanelHeader.TabIndex = 0;
            // 
            // tableLayoutPanelMain
            // 
            tableLayoutPanelMain.BackColor = SystemColors.Control;
            tableLayoutPanelMain.ColumnCount = 1;
            tableLayoutPanelMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanelMain.Controls.Add(tableLayoutPanelHeader, 0, 0);
            tableLayoutPanelMain.Controls.Add(tblContentMain, 0, 1);
            tableLayoutPanelMain.Dock = DockStyle.Fill;
            tableLayoutPanelMain.Location = new Point(0, 0);
            tableLayoutPanelMain.Margin = new Padding(10);
            tableLayoutPanelMain.Name = "tableLayoutPanelMain";
            tableLayoutPanelMain.RowCount = 2;
            tableLayoutPanelMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 80F));
            tableLayoutPanelMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanelMain.Size = new Size(1131, 694);
            tableLayoutPanelMain.TabIndex = 2;
            // 
            // UC_Taikhoan
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tableLayoutPanelMain);
            Name = "UC_Taikhoan";
            Size = new Size(1131, 694);
            Load += UC_TaiKhoan_Load;
            tblEmailFilter.ResumeLayout(false);
            tblEmailFilter.PerformLayout();
            tblVaiTroFilter.ResumeLayout(false);
            tblVaiTroFilter.PerformLayout();
            tblFilter.ResumeLayout(false);
            tblTrangThaiFilter.ResumeLayout(false);
            tblTrangThaiFilter.PerformLayout();
            tblPageInfo.ResumeLayout(false);
            tblPageInfo.PerformLayout();
            flpPagingButtons.ResumeLayout(false);
            flpPagingButtons.PerformLayout();
            tblPagination.ResumeLayout(false);
            tblContentMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTaiKhoan).EndInit();
            tableLayoutPanelHeader.ResumeLayout(false);
            tableLayoutPanelHeader.PerformLayout();
            tableLayoutPanelMain.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TextBox txtSearchEmail;
        private TableLayoutPanel tblEmailFilter;
        private Label lblEmailFilter;
        private Label lblVaiTroFilter;
        private ComboBox cboSearchVaiTro;
        private TableLayoutPanel tblVaiTroFilter;
        private TableLayoutPanel tblFilter;
        private ComboBox cboPageSize;
        private Label lblPagingInfo;
        private Button btnTrangDau;
        private Button btnTrangTruoc;
        private FlowLayoutPanel fblPagingNumbers;
        private Label lblSoLuongHienThi;
        private TableLayoutPanel tblPageInfo;
        private Button btnTrangSau;
        private FlowLayoutPanel flpPagingButtons;
        private Button btnTrangCuoi;
        private TableLayoutPanel tblPagination;
        private TableLayoutPanel tblContentMain;
        private DataGridView dgvTaiKhoan;
        private Button btnAddGiaoVien;
        private Label lblTitle;
        private TableLayoutPanel tableLayoutPanelHeader;
        private TableLayoutPanel tableLayoutPanelMain;
        private TableLayoutPanel tblTrangThaiFilter;
        private Label lblTrangThaiFilter;
        private ComboBox cboSearchTrangThai;
        private DataGridViewTextBoxColumn STT;
        private DataGridViewTextBoxColumn Id_TaiKhoan;
        private DataGridViewTextBoxColumn TenDangNhap;
        private DataGridViewTextBoxColumn Email;
        private DataGridViewTextBoxColumn NgayTao;
        private DataGridViewTextBoxColumn TrangThai;
    }
}
