namespace TechCenter_main.UserControls.HocVienUC
{
    partial class UC_HocVien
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
            txtSearchTenHocVien = new TextBox();
            tblTenHocVienFilter = new TableLayoutPanel();
            lblTenHocVienFilter = new Label();
            lblGioiTinhFilter = new Label();
            cboSearchGioiTinh = new ComboBox();
            tblGioiTinhFilter = new TableLayoutPanel();
            tblFilter = new TableLayoutPanel();
            cboPageSize = new ComboBox();
            lblPagingInfo = new Label();
            btnTrangDau = new Button();
            btnTrangTruoc = new Button();
            btnTrangSau = new Button();
            lblSoLuongHienThi = new Label();
            btnTrangCuoi = new Button();
            flpPagingButtons = new FlowLayoutPanel();
            fblPagingNumbers = new FlowLayoutPanel();
            tblPagination = new TableLayoutPanel();
            tblPageInfo = new TableLayoutPanel();
            tblContentMain = new TableLayoutPanel();
            dgvHocVien = new DataGridView();
            lblTitle = new Label();
            tableLayoutPanelHeader = new TableLayoutPanel();
            btnAddHocVien = new Button();
            tableLayoutPanelMain = new TableLayoutPanel();
            tblTenHocVienFilter.SuspendLayout();
            tblGioiTinhFilter.SuspendLayout();
            tblFilter.SuspendLayout();
            flpPagingButtons.SuspendLayout();
            tblPagination.SuspendLayout();
            tblPageInfo.SuspendLayout();
            tblContentMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHocVien).BeginInit();
            tableLayoutPanelHeader.SuspendLayout();
            tableLayoutPanelMain.SuspendLayout();
            SuspendLayout();
            // 
            // txtSearchTenHocVien
            // 
            txtSearchTenHocVien.Cursor = Cursors.IBeam;
            txtSearchTenHocVien.Dock = DockStyle.Fill;
            txtSearchTenHocVien.Font = new Font("Segoe UI", 12F);
            txtSearchTenHocVien.Location = new Point(10, 68);
            txtSearchTenHocVien.Margin = new Padding(10);
            txtSearchTenHocVien.Name = "txtSearchTenHocVien";
            txtSearchTenHocVien.PlaceholderText = "Tìm kiếm theo họ tên học viên";
            txtSearchTenHocVien.Size = new Size(527, 39);
            txtSearchTenHocVien.TabIndex = 1;
            txtSearchTenHocVien.TextChanged += txtSearchTenHocVien_TextChanged;
            // 
            // tblTenHocVienFilter
            // 
            tblTenHocVienFilter.ColumnCount = 1;
            tblTenHocVienFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblTenHocVienFilter.Controls.Add(lblTenHocVienFilter, 0, 0);
            tblTenHocVienFilter.Controls.Add(txtSearchTenHocVien, 0, 1);
            tblTenHocVienFilter.Dock = DockStyle.Fill;
            tblTenHocVienFilter.Location = new Point(3, 3);
            tblTenHocVienFilter.Name = "tblTenHocVienFilter";
            tblTenHocVienFilter.RowCount = 2;
            tblTenHocVienFilter.RowStyles.Add(new RowStyle());
            tblTenHocVienFilter.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblTenHocVienFilter.Size = new Size(547, 69);
            tblTenHocVienFilter.TabIndex = 7;
            // 
            // lblTenHocVienFilter
            // 
            lblTenHocVienFilter.AutoSize = true;
            lblTenHocVienFilter.BackColor = Color.Transparent;
            lblTenHocVienFilter.Dock = DockStyle.Fill;
            lblTenHocVienFilter.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTenHocVienFilter.ForeColor = Color.FromArgb(60, 60, 60);
            lblTenHocVienFilter.Location = new Point(10, 10);
            lblTenHocVienFilter.Margin = new Padding(10);
            lblTenHocVienFilter.Name = "lblTenHocVienFilter";
            lblTenHocVienFilter.Size = new Size(527, 38);
            lblTenHocVienFilter.TabIndex = 4;
            lblTenHocVienFilter.Text = "Tên học viên";
            // 
            // lblGioiTinhFilter
            // 
            lblGioiTinhFilter.AutoSize = true;
            lblGioiTinhFilter.BackColor = Color.Transparent;
            lblGioiTinhFilter.Dock = DockStyle.Fill;
            lblGioiTinhFilter.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblGioiTinhFilter.ForeColor = Color.FromArgb(60, 60, 60);
            lblGioiTinhFilter.Location = new Point(10, 10);
            lblGioiTinhFilter.Margin = new Padding(10);
            lblGioiTinhFilter.Name = "lblGioiTinhFilter";
            lblGioiTinhFilter.Size = new Size(528, 38);
            lblGioiTinhFilter.TabIndex = 8;
            lblGioiTinhFilter.Text = "Giới tính";
            lblGioiTinhFilter.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cboSearchGioiTinh
            // 
            cboSearchGioiTinh.Cursor = Cursors.Hand;
            cboSearchGioiTinh.Dock = DockStyle.Fill;
            cboSearchGioiTinh.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSearchGioiTinh.Font = new Font("Segoe UI", 12F);
            cboSearchGioiTinh.FormattingEnabled = true;
            cboSearchGioiTinh.Location = new Point(10, 68);
            cboSearchGioiTinh.Margin = new Padding(10);
            cboSearchGioiTinh.Name = "cboSearchGioiTinh";
            cboSearchGioiTinh.Size = new Size(528, 40);
            cboSearchGioiTinh.TabIndex = 3;
            cboSearchGioiTinh.SelectedIndexChanged += cboSearchGioiTinh_SelectedIndexChanged;
            // 
            // tblGioiTinhFilter
            // 
            tblGioiTinhFilter.ColumnCount = 1;
            tblGioiTinhFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblGioiTinhFilter.Controls.Add(lblGioiTinhFilter, 0, 0);
            tblGioiTinhFilter.Controls.Add(cboSearchGioiTinh, 0, 1);
            tblGioiTinhFilter.Dock = DockStyle.Fill;
            tblGioiTinhFilter.Location = new Point(556, 3);
            tblGioiTinhFilter.Name = "tblGioiTinhFilter";
            tblGioiTinhFilter.RowCount = 2;
            tblGioiTinhFilter.RowStyles.Add(new RowStyle());
            tblGioiTinhFilter.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblGioiTinhFilter.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tblGioiTinhFilter.Size = new Size(548, 69);
            tblGioiTinhFilter.TabIndex = 12;
            // 
            // tblFilter
            // 
            tblFilter.BackColor = Color.White;
            tblFilter.ColumnCount = 2;
            tblFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tblFilter.Controls.Add(tblGioiTinhFilter, 0, 0);
            tblFilter.Controls.Add(tblTenHocVienFilter, 0, 0);
            tblFilter.Dock = DockStyle.Fill;
            tblFilter.Location = new Point(3, 3);
            tblFilter.Name = "tblFilter";
            tblFilter.RowCount = 1;
            tblFilter.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblFilter.Size = new Size(1107, 75);
            tblFilter.TabIndex = 1;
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
            // btnTrangSau
            // 
            btnTrangSau.Location = new Point(127, 3);
            btnTrangSau.Name = "btnTrangSau";
            btnTrangSau.Size = new Size(53, 34);
            btnTrangSau.TabIndex = 2;
            btnTrangSau.Text = ">";
            btnTrangSau.UseVisualStyleBackColor = true;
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
            // btnTrangCuoi
            // 
            btnTrangCuoi.Location = new Point(186, 3);
            btnTrangCuoi.Name = "btnTrangCuoi";
            btnTrangCuoi.Size = new Size(53, 34);
            btnTrangCuoi.TabIndex = 3;
            btnTrangCuoi.Text = ">>";
            btnTrangCuoi.UseVisualStyleBackColor = true;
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
            flpPagingButtons.Size = new Size(713, 58);
            flpPagingButtons.TabIndex = 0;
            flpPagingButtons.WrapContents = false;
            // 
            // fblPagingNumbers
            // 
            fblPagingNumbers.AutoSize = true;
            fblPagingNumbers.Location = new Point(121, 3);
            fblPagingNumbers.Name = "fblPagingNumbers";
            fblPagingNumbers.Size = new Size(0, 0);
            fblPagingNumbers.TabIndex = 5;
            fblPagingNumbers.WrapContents = false;
            // 
            // tblPagination
            // 
            tblPagination.ColumnCount = 2;
            tblPagination.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            tblPagination.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            tblPagination.Controls.Add(flpPagingButtons, 0, 0);
            tblPagination.Controls.Add(tblPageInfo, 1, 0);
            tblPagination.Dock = DockStyle.Fill;
            tblPagination.Location = new Point(3, 543);
            tblPagination.Name = "tblPagination";
            tblPagination.RowCount = 1;
            tblPagination.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tblPagination.Size = new Size(1107, 64);
            tblPagination.TabIndex = 4;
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
            tblPageInfo.Location = new Point(722, 3);
            tblPageInfo.Name = "tblPageInfo";
            tblPageInfo.RowCount = 1;
            tblPageInfo.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblPageInfo.Size = new Size(382, 58);
            tblPageInfo.TabIndex = 1;
            // 
            // tblContentMain
            // 
            tblContentMain.ColumnCount = 1;
            tblContentMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblContentMain.Controls.Add(tblPagination, 0, 2);
            tblContentMain.Controls.Add(dgvHocVien, 0, 1);
            tblContentMain.Controls.Add(tblFilter, 0, 0);
            tblContentMain.Dock = DockStyle.Fill;
            tblContentMain.Location = new Point(3, 83);
            tblContentMain.Name = "tblContentMain";
            tblContentMain.RowCount = 3;
            tblContentMain.RowStyles.Add(new RowStyle(SizeType.Percent, 15F));
            tblContentMain.RowStyles.Add(new RowStyle(SizeType.Percent, 85F));
            tblContentMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
            tblContentMain.Size = new Size(1113, 610);
            tblContentMain.TabIndex = 1;
            // 
            // dgvHocVien
            // 
            dgvHocVien.AllowUserToAddRows = false;
            dgvHocVien.AllowUserToResizeColumns = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(249, 250, 251);
            dgvHocVien.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvHocVien.BackgroundColor = Color.White;
            dgvHocVien.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.LightGray;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvHocVien.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvHocVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(240, 242, 245);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(33, 37, 41);
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvHocVien.DefaultCellStyle = dataGridViewCellStyle3;
            dgvHocVien.Dock = DockStyle.Fill;
            dgvHocVien.EnableHeadersVisualStyles = false;
            dgvHocVien.Location = new Point(3, 84);
            dgvHocVien.Name = "dgvHocVien";
            dgvHocVien.RowHeadersWidth = 62;
            dgvHocVien.RowTemplate.Height = 60;
            dgvHocVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHocVien.Size = new Size(1107, 453);
            dgvHocVien.TabIndex = 3;
            dgvHocVien.CellContentClick += dgvHocVien_CellContentClick;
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
            lblTitle.Size = new Size(353, 60);
            lblTitle.TabIndex = 3;
            lblTitle.Text = "QUẢN LÝ HỌC VIÊN";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tableLayoutPanelHeader
            // 
            tableLayoutPanelHeader.ColumnCount = 2;
            tableLayoutPanelHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 80F));
            tableLayoutPanelHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanelHeader.Controls.Add(btnAddHocVien, 0, 0);
            tableLayoutPanelHeader.Controls.Add(lblTitle, 0, 0);
            tableLayoutPanelHeader.Dock = DockStyle.Fill;
            tableLayoutPanelHeader.Location = new Point(0, 0);
            tableLayoutPanelHeader.Margin = new Padding(0);
            tableLayoutPanelHeader.Name = "tableLayoutPanelHeader";
            tableLayoutPanelHeader.RowCount = 1;
            tableLayoutPanelHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanelHeader.Size = new Size(1119, 80);
            tableLayoutPanelHeader.TabIndex = 0;
            // 
            // btnAddHocVien
            // 
            btnAddHocVien.BackColor = Color.FromArgb(37, 99, 235);
            btnAddHocVien.Cursor = Cursors.Hand;
            btnAddHocVien.Dock = DockStyle.Fill;
            btnAddHocVien.FlatStyle = FlatStyle.Flat;
            btnAddHocVien.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnAddHocVien.ForeColor = Color.White;
            btnAddHocVien.Location = new Point(898, 20);
            btnAddHocVien.Margin = new Padding(3, 20, 3, 3);
            btnAddHocVien.Name = "btnAddHocVien";
            btnAddHocVien.Size = new Size(218, 57);
            btnAddHocVien.TabIndex = 7;
            btnAddHocVien.Text = "+ Thêm học viên";
            btnAddHocVien.UseVisualStyleBackColor = false;
            btnAddHocVien.Click += btnAddHocVien_Click;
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
            tableLayoutPanelMain.Size = new Size(1119, 696);
            tableLayoutPanelMain.TabIndex = 2;
            // 
            // UC_HocVien
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tableLayoutPanelMain);
            Name = "UC_HocVien";
            Size = new Size(1119, 696);
            Load += UC_HocVien_Load;
            tblTenHocVienFilter.ResumeLayout(false);
            tblTenHocVienFilter.PerformLayout();
            tblGioiTinhFilter.ResumeLayout(false);
            tblGioiTinhFilter.PerformLayout();
            tblFilter.ResumeLayout(false);
            flpPagingButtons.ResumeLayout(false);
            flpPagingButtons.PerformLayout();
            tblPagination.ResumeLayout(false);
            tblPageInfo.ResumeLayout(false);
            tblPageInfo.PerformLayout();
            tblContentMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvHocVien).EndInit();
            tableLayoutPanelHeader.ResumeLayout(false);
            tableLayoutPanelHeader.PerformLayout();
            tableLayoutPanelMain.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TextBox txtSearchTenHocVien;
        private TableLayoutPanel tblTenHocVienFilter;
        private Label lblTenHocVienFilter;
        private Label lblGioiTinhFilter;
        private ComboBox cboSearchGioiTinh;
        private TableLayoutPanel tblGioiTinhFilter;
        private TableLayoutPanel tblFilter;
        private ComboBox cboPageSize;
        private Label lblPagingInfo;
        private Button btnTrangDau;
        private Button btnTrangTruoc;
        private Button btnTrangSau;
        private Label lblSoLuongHienThi;
        private Button btnTrangCuoi;
        private FlowLayoutPanel flpPagingButtons;
        private TableLayoutPanel tblPagination;
        private TableLayoutPanel tblPageInfo;
        private TableLayoutPanel tblContentMain;
        private DataGridView dgvHocVien;
        private Label lblTitle;
        private TableLayoutPanel tableLayoutPanelHeader;
        private TableLayoutPanel tableLayoutPanelMain;
        private FlowLayoutPanel fblPagingNumbers;
        private Button btnAddHocVien;
    }
}
