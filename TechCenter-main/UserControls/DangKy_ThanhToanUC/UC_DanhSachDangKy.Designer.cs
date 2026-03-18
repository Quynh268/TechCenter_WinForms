namespace TechCenter_main.UserControls.DangKy_ThanhToanUC
{
    partial class UC_DanhSachDangKy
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
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            lblSeachEmail = new Label();
            tblFilterKhoaHoc = new TableLayoutPanel();
            txtSearchEmail = new TextBox();
            tblFilterDangKyFrom = new TableLayoutPanel();
            cboFilterTenKhoaHoc = new ComboBox();
            lblFilterKhoaHoc = new Label();
            lblFilterNgayDangKy = new Label();
            tblFilterDangKyTo = new TableLayoutPanel();
            cboFilterNgayDangKy = new ComboBox();
            flpPagingButtons = new FlowLayoutPanel();
            btnTrangDau = new Button();
            btnTrangTruoc = new Button();
            fblPagingNumbers = new FlowLayoutPanel();
            btnTrangSau = new Button();
            btnTrangCuoi = new Button();
            dgvDangKy = new DataGridView();
            tblFilter = new TableLayoutPanel();
            lblSoLuongHienThi = new Label();
            cboPageSize = new ComboBox();
            lblPagingInfo = new Label();
            tblPageInfo = new TableLayoutPanel();
            tblPagination = new TableLayoutPanel();
            tblContentMain = new TableLayoutPanel();
            btnDangKy = new Button();
            lblTitle = new Label();
            tableLayoutPanelHeader = new TableLayoutPanel();
            tableLayoutPanelMain = new TableLayoutPanel();
            tblFilterKhoaHoc.SuspendLayout();
            tblFilterDangKyFrom.SuspendLayout();
            tblFilterDangKyTo.SuspendLayout();
            flpPagingButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDangKy).BeginInit();
            tblFilter.SuspendLayout();
            tblPageInfo.SuspendLayout();
            tblPagination.SuspendLayout();
            tblContentMain.SuspendLayout();
            tableLayoutPanelHeader.SuspendLayout();
            tableLayoutPanelMain.SuspendLayout();
            SuspendLayout();
            // 
            // lblSeachEmail
            // 
            lblSeachEmail.AutoSize = true;
            lblSeachEmail.BackColor = Color.Transparent;
            lblSeachEmail.Dock = DockStyle.Fill;
            lblSeachEmail.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblSeachEmail.ForeColor = Color.FromArgb(60, 60, 60);
            lblSeachEmail.Location = new Point(10, 10);
            lblSeachEmail.Margin = new Padding(10);
            lblSeachEmail.Name = "lblSeachEmail";
            lblSeachEmail.Size = new Size(339, 38);
            lblSeachEmail.TabIndex = 4;
            lblSeachEmail.Text = "Email";
            // 
            // tblFilterKhoaHoc
            // 
            tblFilterKhoaHoc.ColumnCount = 1;
            tblFilterKhoaHoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblFilterKhoaHoc.Controls.Add(lblSeachEmail, 0, 0);
            tblFilterKhoaHoc.Controls.Add(txtSearchEmail, 0, 1);
            tblFilterKhoaHoc.Dock = DockStyle.Fill;
            tblFilterKhoaHoc.Location = new Point(3, 3);
            tblFilterKhoaHoc.Name = "tblFilterKhoaHoc";
            tblFilterKhoaHoc.RowCount = 2;
            tblFilterKhoaHoc.RowStyles.Add(new RowStyle());
            tblFilterKhoaHoc.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblFilterKhoaHoc.Size = new Size(359, 91);
            tblFilterKhoaHoc.TabIndex = 7;
            // 
            // txtSearchEmail
            // 
            txtSearchEmail.Dock = DockStyle.Fill;
            txtSearchEmail.Font = new Font("Segoe UI", 12F);
            txtSearchEmail.Location = new Point(10, 68);
            txtSearchEmail.Margin = new Padding(10);
            txtSearchEmail.Name = "txtSearchEmail";
            txtSearchEmail.PlaceholderText = "Nhập email cần tìm";
            txtSearchEmail.Size = new Size(339, 39);
            txtSearchEmail.TabIndex = 5;
            // 
            // tblFilterDangKyFrom
            // 
            tblFilterDangKyFrom.ColumnCount = 1;
            tblFilterDangKyFrom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblFilterDangKyFrom.Controls.Add(cboFilterTenKhoaHoc, 0, 1);
            tblFilterDangKyFrom.Controls.Add(lblFilterKhoaHoc, 0, 0);
            tblFilterDangKyFrom.Dock = DockStyle.Fill;
            tblFilterDangKyFrom.Location = new Point(368, 3);
            tblFilterDangKyFrom.Name = "tblFilterDangKyFrom";
            tblFilterDangKyFrom.RowCount = 2;
            tblFilterDangKyFrom.RowStyles.Add(new RowStyle());
            tblFilterDangKyFrom.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblFilterDangKyFrom.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tblFilterDangKyFrom.Size = new Size(359, 91);
            tblFilterDangKyFrom.TabIndex = 12;
            // 
            // cboFilterTenKhoaHoc
            // 
            cboFilterTenKhoaHoc.Cursor = Cursors.Hand;
            cboFilterTenKhoaHoc.Dock = DockStyle.Fill;
            cboFilterTenKhoaHoc.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFilterTenKhoaHoc.Font = new Font("Segoe UI", 12F);
            cboFilterTenKhoaHoc.FormattingEnabled = true;
            cboFilterTenKhoaHoc.Location = new Point(10, 68);
            cboFilterTenKhoaHoc.Margin = new Padding(10);
            cboFilterTenKhoaHoc.Name = "cboFilterTenKhoaHoc";
            cboFilterTenKhoaHoc.Size = new Size(339, 40);
            cboFilterTenKhoaHoc.TabIndex = 9;
            // 
            // lblFilterKhoaHoc
            // 
            lblFilterKhoaHoc.AutoSize = true;
            lblFilterKhoaHoc.BackColor = Color.Transparent;
            lblFilterKhoaHoc.Dock = DockStyle.Fill;
            lblFilterKhoaHoc.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblFilterKhoaHoc.ForeColor = Color.FromArgb(60, 60, 60);
            lblFilterKhoaHoc.Location = new Point(10, 10);
            lblFilterKhoaHoc.Margin = new Padding(10);
            lblFilterKhoaHoc.Name = "lblFilterKhoaHoc";
            lblFilterKhoaHoc.Size = new Size(339, 38);
            lblFilterKhoaHoc.TabIndex = 8;
            lblFilterKhoaHoc.Text = "Khóa học";
            lblFilterKhoaHoc.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblFilterNgayDangKy
            // 
            lblFilterNgayDangKy.AutoSize = true;
            lblFilterNgayDangKy.BackColor = Color.Transparent;
            lblFilterNgayDangKy.Dock = DockStyle.Fill;
            lblFilterNgayDangKy.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblFilterNgayDangKy.ForeColor = Color.FromArgb(60, 60, 60);
            lblFilterNgayDangKy.Location = new Point(10, 10);
            lblFilterNgayDangKy.Margin = new Padding(10);
            lblFilterNgayDangKy.Name = "lblFilterNgayDangKy";
            lblFilterNgayDangKy.Size = new Size(341, 38);
            lblFilterNgayDangKy.TabIndex = 8;
            lblFilterNgayDangKy.Text = "Ngày đăng ký";
            lblFilterNgayDangKy.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tblFilterDangKyTo
            // 
            tblFilterDangKyTo.ColumnCount = 1;
            tblFilterDangKyTo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblFilterDangKyTo.Controls.Add(lblFilterNgayDangKy, 0, 0);
            tblFilterDangKyTo.Controls.Add(cboFilterNgayDangKy, 0, 1);
            tblFilterDangKyTo.Dock = DockStyle.Fill;
            tblFilterDangKyTo.Location = new Point(733, 3);
            tblFilterDangKyTo.Name = "tblFilterDangKyTo";
            tblFilterDangKyTo.RowCount = 2;
            tblFilterDangKyTo.RowStyles.Add(new RowStyle());
            tblFilterDangKyTo.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblFilterDangKyTo.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tblFilterDangKyTo.Size = new Size(361, 91);
            tblFilterDangKyTo.TabIndex = 13;
            // 
            // cboFilterNgayDangKy
            // 
            cboFilterNgayDangKy.Cursor = Cursors.Hand;
            cboFilterNgayDangKy.Dock = DockStyle.Fill;
            cboFilterNgayDangKy.Font = new Font("Segoe UI", 12F);
            cboFilterNgayDangKy.FormattingEnabled = true;
            cboFilterNgayDangKy.Location = new Point(10, 68);
            cboFilterNgayDangKy.Margin = new Padding(10);
            cboFilterNgayDangKy.Name = "cboFilterNgayDangKy";
            cboFilterNgayDangKy.Size = new Size(341, 40);
            cboFilterNgayDangKy.TabIndex = 9;
            cboFilterNgayDangKy.SelectedIndexChanged += cboFilterNgayDangKy_SelectedIndexChanged;
            cboFilterNgayDangKy.MouseDown += cboFilterNgayDangKy_MouseDown;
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
            flpPagingButtons.Size = new Size(707, 59);
            flpPagingButtons.TabIndex = 0;
            flpPagingButtons.WrapContents = false;
            // 
            // btnTrangDau
            // 
            btnTrangDau.Location = new Point(3, 3);
            btnTrangDau.Name = "btnTrangDau";
            btnTrangDau.Size = new Size(53, 34);
            btnTrangDau.TabIndex = 0;
            btnTrangDau.Text = "<<";
            btnTrangDau.UseVisualStyleBackColor = true;
            // 
            // btnTrangTruoc
            // 
            btnTrangTruoc.Location = new Point(62, 3);
            btnTrangTruoc.Name = "btnTrangTruoc";
            btnTrangTruoc.Size = new Size(53, 34);
            btnTrangTruoc.TabIndex = 1;
            btnTrangTruoc.Text = "<";
            btnTrangTruoc.UseVisualStyleBackColor = true;
            // 
            // fblPagingNumbers
            // 
            fblPagingNumbers.AutoSize = true;
            fblPagingNumbers.Location = new Point(121, 3);
            fblPagingNumbers.Name = "fblPagingNumbers";
            fblPagingNumbers.Size = new Size(0, 0);
            fblPagingNumbers.TabIndex = 4;
            fblPagingNumbers.WrapContents = false;
            // 
            // btnTrangSau
            // 
            btnTrangSau.Location = new Point(127, 3);
            btnTrangSau.Name = "btnTrangSau";
            btnTrangSau.Size = new Size(53, 34);
            btnTrangSau.TabIndex = 2;
            btnTrangSau.Text = ">";
            btnTrangSau.UseVisualStyleBackColor = true;
            // 
            // btnTrangCuoi
            // 
            btnTrangCuoi.Location = new Point(186, 3);
            btnTrangCuoi.Name = "btnTrangCuoi";
            btnTrangCuoi.Size = new Size(53, 34);
            btnTrangCuoi.TabIndex = 3;
            btnTrangCuoi.Text = ">>";
            btnTrangCuoi.UseVisualStyleBackColor = true;
            // 
            // dgvDangKy
            // 
            dgvDangKy.AllowUserToAddRows = false;
            dgvDangKy.AllowUserToResizeColumns = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(249, 250, 251);
            dgvDangKy.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvDangKy.BackgroundColor = Color.White;
            dgvDangKy.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.LightGray;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvDangKy.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvDangKy.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(240, 242, 245);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(33, 37, 41);
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvDangKy.DefaultCellStyle = dataGridViewCellStyle3;
            dgvDangKy.Dock = DockStyle.Fill;
            dgvDangKy.EnableHeadersVisualStyles = false;
            dgvDangKy.Location = new Point(3, 106);
            dgvDangKy.Name = "dgvDangKy";
            dgvDangKy.RowHeadersWidth = 62;
            dgvDangKy.RowTemplate.Height = 60;
            dgvDangKy.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDangKy.Size = new Size(1097, 579);
            dgvDangKy.TabIndex = 3;
            // 
            // tblFilter
            // 
            tblFilter.BackColor = Color.White;
            tblFilter.ColumnCount = 3;
            tblFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tblFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tblFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tblFilter.Controls.Add(tblFilterDangKyTo, 0, 0);
            tblFilter.Controls.Add(tblFilterDangKyFrom, 0, 0);
            tblFilter.Controls.Add(tblFilterKhoaHoc, 0, 0);
            tblFilter.Dock = DockStyle.Fill;
            tblFilter.Location = new Point(3, 3);
            tblFilter.Name = "tblFilter";
            tblFilter.RowCount = 1;
            tblFilter.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblFilter.Size = new Size(1097, 97);
            tblFilter.TabIndex = 1;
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
            // cboPageSize
            // 
            cboPageSize.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPageSize.FormattingEnabled = true;
            cboPageSize.Location = new Point(88, 0);
            cboPageSize.Margin = new Padding(3, 0, 3, 0);
            cboPageSize.Name = "cboPageSize";
            cboPageSize.Size = new Size(54, 33);
            cboPageSize.TabIndex = 1;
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
            tblPageInfo.Location = new Point(716, 3);
            tblPageInfo.Name = "tblPageInfo";
            tblPageInfo.RowCount = 1;
            tblPageInfo.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblPageInfo.Size = new Size(378, 59);
            tblPageInfo.TabIndex = 1;
            // 
            // tblPagination
            // 
            tblPagination.ColumnCount = 2;
            tblPagination.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            tblPagination.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            tblPagination.Controls.Add(flpPagingButtons, 0, 0);
            tblPagination.Controls.Add(tblPageInfo, 1, 0);
            tblPagination.Dock = DockStyle.Fill;
            tblPagination.Location = new Point(3, 691);
            tblPagination.Name = "tblPagination";
            tblPagination.RowCount = 1;
            tblPagination.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tblPagination.Size = new Size(1097, 65);
            tblPagination.TabIndex = 4;
            // 
            // tblContentMain
            // 
            tblContentMain.ColumnCount = 1;
            tblContentMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblContentMain.Controls.Add(tblPagination, 0, 2);
            tblContentMain.Controls.Add(dgvDangKy, 0, 1);
            tblContentMain.Controls.Add(tblFilter, 0, 0);
            tblContentMain.Dock = DockStyle.Fill;
            tblContentMain.Location = new Point(3, 83);
            tblContentMain.Name = "tblContentMain";
            tblContentMain.RowCount = 3;
            tblContentMain.RowStyles.Add(new RowStyle(SizeType.Percent, 15F));
            tblContentMain.RowStyles.Add(new RowStyle(SizeType.Percent, 85F));
            tblContentMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
            tblContentMain.Size = new Size(1103, 759);
            tblContentMain.TabIndex = 1;
            // 
            // btnDangKy
            // 
            btnDangKy.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            btnDangKy.BackColor = Color.FromArgb(37, 99, 235);
            btnDangKy.Cursor = Cursors.Hand;
            btnDangKy.FlatStyle = FlatStyle.Flat;
            btnDangKy.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnDangKy.ForeColor = Color.White;
            btnDangKy.Location = new Point(834, 20);
            btnDangKy.Margin = new Padding(3, 20, 3, 3);
            btnDangKy.Name = "btnDangKy";
            btnDangKy.Size = new Size(270, 57);
            btnDangKy.TabIndex = 4;
            btnDangKy.Text = "+ Đăng ký mới";
            btnDangKy.UseVisualStyleBackColor = false;
            btnDangKy.Click += btnDangKy_Click;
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
            lblTitle.Size = new Size(403, 60);
            lblTitle.TabIndex = 3;
            lblTitle.Text = "DANH SÁCH ĐĂNG KÝ";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tableLayoutPanelHeader
            // 
            tableLayoutPanelHeader.ColumnCount = 2;
            tableLayoutPanelHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 75F));
            tableLayoutPanelHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanelHeader.Controls.Add(lblTitle, 0, 0);
            tableLayoutPanelHeader.Controls.Add(btnDangKy, 1, 0);
            tableLayoutPanelHeader.Dock = DockStyle.Fill;
            tableLayoutPanelHeader.Location = new Point(0, 0);
            tableLayoutPanelHeader.Margin = new Padding(0);
            tableLayoutPanelHeader.Name = "tableLayoutPanelHeader";
            tableLayoutPanelHeader.RowCount = 1;
            tableLayoutPanelHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanelHeader.Size = new Size(1109, 80);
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
            tableLayoutPanelMain.Size = new Size(1109, 845);
            tableLayoutPanelMain.TabIndex = 4;
            // 
            // UC_DanhSachDangKy
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tableLayoutPanelMain);
            Name = "UC_DanhSachDangKy";
            Size = new Size(1109, 845);
            Load += UC_DanhSachDangKy_Load;
            tblFilterKhoaHoc.ResumeLayout(false);
            tblFilterKhoaHoc.PerformLayout();
            tblFilterDangKyFrom.ResumeLayout(false);
            tblFilterDangKyFrom.PerformLayout();
            tblFilterDangKyTo.ResumeLayout(false);
            tblFilterDangKyTo.PerformLayout();
            flpPagingButtons.ResumeLayout(false);
            flpPagingButtons.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDangKy).EndInit();
            tblFilter.ResumeLayout(false);
            tblPageInfo.ResumeLayout(false);
            tblPageInfo.PerformLayout();
            tblPagination.ResumeLayout(false);
            tblContentMain.ResumeLayout(false);
            tableLayoutPanelHeader.ResumeLayout(false);
            tableLayoutPanelHeader.PerformLayout();
            tableLayoutPanelMain.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label lblSeachEmail;
        private TableLayoutPanel tblFilterKhoaHoc;
        private TableLayoutPanel tblFilterDangKyFrom;
        private Label lblFilterNgayDangKy;
        private TableLayoutPanel tblFilterDangKyTo;
        private FlowLayoutPanel flpPagingButtons;
        private Button btnTrangDau;
        private Button btnTrangTruoc;
        private FlowLayoutPanel fblPagingNumbers;
        private Button btnTrangSau;
        private Button btnTrangCuoi;
        private DataGridView dgvDangKy;
        private TableLayoutPanel tblFilter;
        private Label lblSoLuongHienThi;
        private ComboBox cboPageSize;
        private Label lblPagingInfo;
        private TableLayoutPanel tblPageInfo;
        private TableLayoutPanel tblPagination;
        private TableLayoutPanel tblContentMain;
        private Button btnDangKy;
        private Label lblTitle;
        private TableLayoutPanel tableLayoutPanelHeader;
        private TableLayoutPanel tableLayoutPanelMain;
        private ComboBox cboFilterTenKhoaHoc;
        private Label lblFilterKhoaHoc;
        private TextBox txtSearchEmail;
        private ComboBox cboFilterNgayDangKy;
    }
}
