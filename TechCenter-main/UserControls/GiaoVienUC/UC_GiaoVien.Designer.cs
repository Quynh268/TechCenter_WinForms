namespace TechCenter_main.UserControls.GiaoVienUC
{
    partial class UC_GiaoVien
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
            tableLayoutPanelMain = new TableLayoutPanel();
            tableLayoutPanelHeader = new TableLayoutPanel();
            btnAddGiaoVien = new Button();
            lblTitle = new Label();
            tblContentMain = new TableLayoutPanel();
            tblPagination = new TableLayoutPanel();
            flpPagingButtons = new FlowLayoutPanel();
            btnTrangDau = new Button();
            btnTrangTruoc = new Button();
            fblPagingNumbers = new FlowLayoutPanel();
            btnTrangSau = new Button();
            btnTrangCuoi = new Button();
            tblPageInfo = new TableLayoutPanel();
            lblSoLuongHienThi = new Label();
            cboPageSize = new ComboBox();
            lblPagingInfo = new Label();
            dgvGiaoVien = new DataGridView();
            tblFilter = new TableLayoutPanel();
            tblGioiTinhFilter = new TableLayoutPanel();
            lblGioiTinhFilter = new Label();
            cboSearchGioiTinh = new ComboBox();
            tblTenGiaoVienFilter = new TableLayoutPanel();
            lblTenGiaoVienFilter = new Label();
            txtSearchTenGiaoVien = new TextBox();
            tableLayoutPanelMain.SuspendLayout();
            tableLayoutPanelHeader.SuspendLayout();
            tblContentMain.SuspendLayout();
            tblPagination.SuspendLayout();
            flpPagingButtons.SuspendLayout();
            tblPageInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGiaoVien).BeginInit();
            tblFilter.SuspendLayout();
            tblGioiTinhFilter.SuspendLayout();
            tblTenGiaoVienFilter.SuspendLayout();
            SuspendLayout();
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
            tableLayoutPanelMain.Size = new Size(1171, 724);
            tableLayoutPanelMain.TabIndex = 1;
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
            tableLayoutPanelHeader.Size = new Size(1171, 80);
            tableLayoutPanelHeader.TabIndex = 0;
            // 
            // btnAddGiaoVien
            // 
            btnAddGiaoVien.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            btnAddGiaoVien.BackColor = Color.FromArgb(37, 99, 235);
            btnAddGiaoVien.Cursor = Cursors.Hand;
            btnAddGiaoVien.FlatStyle = FlatStyle.Flat;
            btnAddGiaoVien.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnAddGiaoVien.ForeColor = Color.White;
            btnAddGiaoVien.Location = new Point(881, 20);
            btnAddGiaoVien.Margin = new Padding(3, 20, 3, 3);
            btnAddGiaoVien.Name = "btnAddGiaoVien";
            btnAddGiaoVien.Size = new Size(285, 57);
            btnAddGiaoVien.TabIndex = 4;
            btnAddGiaoVien.Text = "+ Thêm giáo viên";
            btnAddGiaoVien.UseVisualStyleBackColor = false;
            btnAddGiaoVien.Click += btnAddGiaoVien_Click;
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
            lblTitle.Size = new Size(365, 60);
            lblTitle.TabIndex = 3;
            lblTitle.Text = "QUẢN LÝ GIÁO VIÊN";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tblContentMain
            // 
            tblContentMain.ColumnCount = 1;
            tblContentMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblContentMain.Controls.Add(tblPagination, 0, 2);
            tblContentMain.Controls.Add(dgvGiaoVien, 0, 1);
            tblContentMain.Controls.Add(tblFilter, 0, 0);
            tblContentMain.Dock = DockStyle.Fill;
            tblContentMain.Location = new Point(3, 83);
            tblContentMain.Name = "tblContentMain";
            tblContentMain.RowCount = 3;
            tblContentMain.RowStyles.Add(new RowStyle(SizeType.Percent, 15F));
            tblContentMain.RowStyles.Add(new RowStyle(SizeType.Percent, 85F));
            tblContentMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
            tblContentMain.Size = new Size(1165, 638);
            tblContentMain.TabIndex = 1;
            // 
            // tblPagination
            // 
            tblPagination.ColumnCount = 2;
            tblPagination.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            tblPagination.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            tblPagination.Controls.Add(flpPagingButtons, 0, 0);
            tblPagination.Controls.Add(tblPageInfo, 1, 0);
            tblPagination.Dock = DockStyle.Fill;
            tblPagination.Location = new Point(3, 570);
            tblPagination.Name = "tblPagination";
            tblPagination.RowCount = 1;
            tblPagination.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tblPagination.Size = new Size(1159, 65);
            tblPagination.TabIndex = 4;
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
            flpPagingButtons.Size = new Size(747, 59);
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
            fblPagingNumbers.TabIndex = 6;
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
            tblPageInfo.Location = new Point(756, 3);
            tblPageInfo.Name = "tblPageInfo";
            tblPageInfo.RowCount = 1;
            tblPageInfo.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblPageInfo.Size = new Size(400, 59);
            tblPageInfo.TabIndex = 1;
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
            // dgvGiaoVien
            // 
            dgvGiaoVien.AllowUserToAddRows = false;
            dgvGiaoVien.AllowUserToResizeColumns = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(249, 250, 251);
            dgvGiaoVien.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvGiaoVien.BackgroundColor = Color.White;
            dgvGiaoVien.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.LightGray;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvGiaoVien.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvGiaoVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(240, 242, 245);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(33, 37, 41);
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvGiaoVien.DefaultCellStyle = dataGridViewCellStyle3;
            dgvGiaoVien.Dock = DockStyle.Fill;
            dgvGiaoVien.EnableHeadersVisualStyles = false;
            dgvGiaoVien.Location = new Point(3, 88);
            dgvGiaoVien.Name = "dgvGiaoVien";
            dgvGiaoVien.RowHeadersWidth = 62;
            dgvGiaoVien.RowTemplate.Height = 60;
            dgvGiaoVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvGiaoVien.Size = new Size(1159, 476);
            dgvGiaoVien.TabIndex = 3;
            dgvGiaoVien.CellContentClick += dgvGiaoVien_CellContentClick;
            dgvGiaoVien.DataBindingComplete += dgvGiaoVien_DataBindingComplete;
            // 
            // tblFilter
            // 
            tblFilter.BackColor = Color.White;
            tblFilter.ColumnCount = 2;
            tblFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tblFilter.Controls.Add(tblGioiTinhFilter, 0, 0);
            tblFilter.Controls.Add(tblTenGiaoVienFilter, 0, 0);
            tblFilter.Dock = DockStyle.Fill;
            tblFilter.Location = new Point(3, 3);
            tblFilter.Name = "tblFilter";
            tblFilter.RowCount = 1;
            tblFilter.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblFilter.Size = new Size(1159, 79);
            tblFilter.TabIndex = 1;
            // 
            // tblGioiTinhFilter
            // 
            tblGioiTinhFilter.ColumnCount = 1;
            tblGioiTinhFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblGioiTinhFilter.Controls.Add(lblGioiTinhFilter, 0, 0);
            tblGioiTinhFilter.Controls.Add(cboSearchGioiTinh, 0, 1);
            tblGioiTinhFilter.Dock = DockStyle.Fill;
            tblGioiTinhFilter.Location = new Point(582, 3);
            tblGioiTinhFilter.Name = "tblGioiTinhFilter";
            tblGioiTinhFilter.RowCount = 2;
            tblGioiTinhFilter.RowStyles.Add(new RowStyle());
            tblGioiTinhFilter.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblGioiTinhFilter.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tblGioiTinhFilter.Size = new Size(574, 73);
            tblGioiTinhFilter.TabIndex = 12;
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
            lblGioiTinhFilter.Size = new Size(554, 38);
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
            cboSearchGioiTinh.Size = new Size(554, 40);
            cboSearchGioiTinh.TabIndex = 3;
            cboSearchGioiTinh.SelectedIndexChanged += cboSearchGioiTinh_SelectedIndexChanged;
            // 
            // tblTenGiaoVienFilter
            // 
            tblTenGiaoVienFilter.ColumnCount = 1;
            tblTenGiaoVienFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblTenGiaoVienFilter.Controls.Add(lblTenGiaoVienFilter, 0, 0);
            tblTenGiaoVienFilter.Controls.Add(txtSearchTenGiaoVien, 0, 1);
            tblTenGiaoVienFilter.Dock = DockStyle.Fill;
            tblTenGiaoVienFilter.Location = new Point(3, 3);
            tblTenGiaoVienFilter.Name = "tblTenGiaoVienFilter";
            tblTenGiaoVienFilter.RowCount = 2;
            tblTenGiaoVienFilter.RowStyles.Add(new RowStyle());
            tblTenGiaoVienFilter.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblTenGiaoVienFilter.Size = new Size(573, 73);
            tblTenGiaoVienFilter.TabIndex = 7;
            // 
            // lblTenGiaoVienFilter
            // 
            lblTenGiaoVienFilter.AutoSize = true;
            lblTenGiaoVienFilter.BackColor = Color.Transparent;
            lblTenGiaoVienFilter.Dock = DockStyle.Fill;
            lblTenGiaoVienFilter.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTenGiaoVienFilter.ForeColor = Color.FromArgb(60, 60, 60);
            lblTenGiaoVienFilter.Location = new Point(10, 10);
            lblTenGiaoVienFilter.Margin = new Padding(10);
            lblTenGiaoVienFilter.Name = "lblTenGiaoVienFilter";
            lblTenGiaoVienFilter.Size = new Size(553, 38);
            lblTenGiaoVienFilter.TabIndex = 4;
            lblTenGiaoVienFilter.Text = "Tên giáo viên";
            // 
            // txtSearchTenGiaoVien
            // 
            txtSearchTenGiaoVien.Cursor = Cursors.IBeam;
            txtSearchTenGiaoVien.Dock = DockStyle.Fill;
            txtSearchTenGiaoVien.Font = new Font("Segoe UI", 12F);
            txtSearchTenGiaoVien.Location = new Point(10, 68);
            txtSearchTenGiaoVien.Margin = new Padding(10);
            txtSearchTenGiaoVien.Name = "txtSearchTenGiaoVien";
            txtSearchTenGiaoVien.PlaceholderText = "Tìm kiếm theo họ tên giáo viên";
            txtSearchTenGiaoVien.Size = new Size(553, 39);
            txtSearchTenGiaoVien.TabIndex = 1;
            txtSearchTenGiaoVien.TextChanged += txtSearchTenGiaoVien_TextChanged;
            // 
            // UC_GiaoVien
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tableLayoutPanelMain);
            Name = "UC_GiaoVien";
            Size = new Size(1171, 724);
            Load += UC_GiaoVien_Load;
            tableLayoutPanelMain.ResumeLayout(false);
            tableLayoutPanelHeader.ResumeLayout(false);
            tableLayoutPanelHeader.PerformLayout();
            tblContentMain.ResumeLayout(false);
            tblPagination.ResumeLayout(false);
            flpPagingButtons.ResumeLayout(false);
            flpPagingButtons.PerformLayout();
            tblPageInfo.ResumeLayout(false);
            tblPageInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGiaoVien).EndInit();
            tblFilter.ResumeLayout(false);
            tblGioiTinhFilter.ResumeLayout(false);
            tblGioiTinhFilter.PerformLayout();
            tblTenGiaoVienFilter.ResumeLayout(false);
            tblTenGiaoVienFilter.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private TableLayoutPanel tableLayoutPanelMain;
        private TableLayoutPanel tableLayoutPanelHeader;
        private Button btnAddGiaoVien;
        private Label lblTitle;
        private TableLayoutPanel tblContentMain;
        private TableLayoutPanel tblFilter;
        private TableLayoutPanel tblGioiTinhFilter;
        private Label lblGioiTinhFilter;
        private ComboBox cboSearchGioiTinh;
        private TableLayoutPanel tblTenGiaoVienFilter;
        private Label lblTenGiaoVienFilter;
        private TextBox txtSearchTenGiaoVien;
        private DataGridView dgvGiaoVien;
        private TableLayoutPanel tblPagination;
        private FlowLayoutPanel flpPagingButtons;
        private Button btnTrangDau;
        private Button btnTrangTruoc;
        private Button btnTrangSau;
        private Button btnTrangCuoi;
        private TableLayoutPanel tblPageInfo;
        private Label lblSoLuongHienThi;
        private ComboBox cboPageSize;
        private Label lblPagingInfo;
        private FlowLayoutPanel fblPagingNumbers;
    }
}
