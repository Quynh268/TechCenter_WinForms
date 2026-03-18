namespace TechCenter_main.UserControls.KhoaHocUC
{
    partial class UC_KhoaHoc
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
            btnAddKhoaHoc = new Button();
            lblTitle = new Label();
            tblContentMain = new TableLayoutPanel();
            dgvKhoaHoc = new DataGridView();
            tblFilter = new TableLayoutPanel();
            tblCapDoFilter = new TableLayoutPanel();
            lblCapDoFilter = new Label();
            cboSearchCapDo = new ComboBox();
            tblLoaiKyNangFilter = new TableLayoutPanel();
            lblLoaiKyNangFilter = new Label();
            cboSearchLoaiKyNang = new ComboBox();
            tblTenKhoaHocFilter = new TableLayoutPanel();
            lblTenKhoaHocFilter = new Label();
            txtSearchTenKhoaHoc = new TextBox();
            tblPagination = new TableLayoutPanel();
            flpPagingButtons = new FlowLayoutPanel();
            btnTrangDau = new Button();
            btnTrangTruoc = new Button();
            btnTrangSau = new Button();
            btnTrangCuoi = new Button();
            tblPageInfo = new TableLayoutPanel();
            lblSoLuongHienThi = new Label();
            cboPageSize = new ComboBox();
            lblPagingInfo = new Label();
            fblPagingNumbers = new FlowLayoutPanel();
            tableLayoutPanelMain.SuspendLayout();
            tableLayoutPanelHeader.SuspendLayout();
            tblContentMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKhoaHoc).BeginInit();
            tblFilter.SuspendLayout();
            tblCapDoFilter.SuspendLayout();
            tblLoaiKyNangFilter.SuspendLayout();
            tblTenKhoaHocFilter.SuspendLayout();
            tblPagination.SuspendLayout();
            flpPagingButtons.SuspendLayout();
            tblPageInfo.SuspendLayout();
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
            tableLayoutPanelMain.Size = new Size(1163, 725);
            tableLayoutPanelMain.TabIndex = 0;
            // 
            // tableLayoutPanelHeader
            // 
            tableLayoutPanelHeader.ColumnCount = 2;
            tableLayoutPanelHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 75F));
            tableLayoutPanelHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanelHeader.Controls.Add(btnAddKhoaHoc, 1, 0);
            tableLayoutPanelHeader.Controls.Add(lblTitle, 0, 0);
            tableLayoutPanelHeader.Dock = DockStyle.Fill;
            tableLayoutPanelHeader.Location = new Point(0, 0);
            tableLayoutPanelHeader.Margin = new Padding(0);
            tableLayoutPanelHeader.Name = "tableLayoutPanelHeader";
            tableLayoutPanelHeader.RowCount = 1;
            tableLayoutPanelHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanelHeader.Size = new Size(1163, 80);
            tableLayoutPanelHeader.TabIndex = 0;
            // 
            // btnAddKhoaHoc
            // 
            btnAddKhoaHoc.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            btnAddKhoaHoc.BackColor = Color.FromArgb(37, 99, 235);
            btnAddKhoaHoc.Cursor = Cursors.Hand;
            btnAddKhoaHoc.FlatStyle = FlatStyle.Flat;
            btnAddKhoaHoc.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnAddKhoaHoc.ForeColor = Color.White;
            btnAddKhoaHoc.Location = new Point(875, 20);
            btnAddKhoaHoc.Margin = new Padding(3, 20, 3, 3);
            btnAddKhoaHoc.Name = "btnAddKhoaHoc";
            btnAddKhoaHoc.Size = new Size(285, 57);
            btnAddKhoaHoc.TabIndex = 4;
            btnAddKhoaHoc.Text = "+ Thêm khóa học";
            btnAddKhoaHoc.UseVisualStyleBackColor = false;
            btnAddKhoaHoc.Click += btnAddKhoaHoc_Click;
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
            lblTitle.Size = new Size(373, 60);
            lblTitle.TabIndex = 3;
            lblTitle.Text = "QUẢN LÝ KHÓA HỌC";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tblContentMain
            // 
            tblContentMain.BackColor = Color.White;
            tblContentMain.ColumnCount = 1;
            tblContentMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblContentMain.Controls.Add(dgvKhoaHoc, 0, 1);
            tblContentMain.Controls.Add(tblFilter, 0, 0);
            tblContentMain.Controls.Add(tblPagination, 0, 2);
            tblContentMain.Dock = DockStyle.Fill;
            tblContentMain.Location = new Point(3, 83);
            tblContentMain.Name = "tblContentMain";
            tblContentMain.RowCount = 3;
            tblContentMain.RowStyles.Add(new RowStyle(SizeType.Percent, 15F));
            tblContentMain.RowStyles.Add(new RowStyle(SizeType.Percent, 85F));
            tblContentMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
            tblContentMain.Size = new Size(1157, 639);
            tblContentMain.TabIndex = 1;
            // 
            // dgvKhoaHoc
            // 
            dgvKhoaHoc.AllowUserToAddRows = false;
            dgvKhoaHoc.AllowUserToResizeColumns = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(249, 250, 251);
            dgvKhoaHoc.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvKhoaHoc.BackgroundColor = Color.White;
            dgvKhoaHoc.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.LightGray;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvKhoaHoc.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvKhoaHoc.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(240, 242, 245);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(33, 37, 41);
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvKhoaHoc.DefaultCellStyle = dataGridViewCellStyle3;
            dgvKhoaHoc.Dock = DockStyle.Fill;
            dgvKhoaHoc.EnableHeadersVisualStyles = false;
            dgvKhoaHoc.Location = new Point(3, 88);
            dgvKhoaHoc.Name = "dgvKhoaHoc";
            dgvKhoaHoc.RowHeadersWidth = 62;
            dgvKhoaHoc.RowTemplate.Height = 60;
            dgvKhoaHoc.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKhoaHoc.Size = new Size(1151, 477);
            dgvKhoaHoc.TabIndex = 2;
            dgvKhoaHoc.CellContentClick += dgvKhoaHoc_CellContentClick;
            // 
            // tblFilter
            // 
            tblFilter.BackColor = Color.White;
            tblFilter.ColumnCount = 3;
            tblFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tblFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tblFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tblFilter.Controls.Add(tblCapDoFilter, 0, 0);
            tblFilter.Controls.Add(tblLoaiKyNangFilter, 0, 0);
            tblFilter.Controls.Add(tblTenKhoaHocFilter, 0, 0);
            tblFilter.Dock = DockStyle.Fill;
            tblFilter.Location = new Point(3, 3);
            tblFilter.Name = "tblFilter";
            tblFilter.RowCount = 1;
            tblFilter.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblFilter.Size = new Size(1151, 79);
            tblFilter.TabIndex = 0;
            // 
            // tblCapDoFilter
            // 
            tblCapDoFilter.ColumnCount = 1;
            tblCapDoFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblCapDoFilter.Controls.Add(lblCapDoFilter, 0, 0);
            tblCapDoFilter.Controls.Add(cboSearchCapDo, 0, 1);
            tblCapDoFilter.Dock = DockStyle.Fill;
            tblCapDoFilter.Location = new Point(769, 3);
            tblCapDoFilter.Name = "tblCapDoFilter";
            tblCapDoFilter.RowCount = 2;
            tblCapDoFilter.RowStyles.Add(new RowStyle());
            tblCapDoFilter.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblCapDoFilter.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tblCapDoFilter.Size = new Size(379, 73);
            tblCapDoFilter.TabIndex = 12;
            // 
            // lblCapDoFilter
            // 
            lblCapDoFilter.AutoSize = true;
            lblCapDoFilter.BackColor = Color.Transparent;
            lblCapDoFilter.Dock = DockStyle.Fill;
            lblCapDoFilter.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblCapDoFilter.ForeColor = Color.FromArgb(60, 60, 60);
            lblCapDoFilter.Location = new Point(10, 10);
            lblCapDoFilter.Margin = new Padding(10);
            lblCapDoFilter.Name = "lblCapDoFilter";
            lblCapDoFilter.Size = new Size(359, 38);
            lblCapDoFilter.TabIndex = 8;
            lblCapDoFilter.Text = "Cấp độ";
            lblCapDoFilter.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cboSearchCapDo
            // 
            cboSearchCapDo.Cursor = Cursors.Hand;
            cboSearchCapDo.Dock = DockStyle.Fill;
            cboSearchCapDo.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSearchCapDo.Font = new Font("Segoe UI", 12F);
            cboSearchCapDo.FormattingEnabled = true;
            cboSearchCapDo.Location = new Point(10, 68);
            cboSearchCapDo.Margin = new Padding(10);
            cboSearchCapDo.Name = "cboSearchCapDo";
            cboSearchCapDo.Size = new Size(359, 40);
            cboSearchCapDo.TabIndex = 3;
            cboSearchCapDo.SelectedIndexChanged += cboSearchCapDo_SelectedIndexChanged;
            // 
            // tblLoaiKyNangFilter
            // 
            tblLoaiKyNangFilter.ColumnCount = 1;
            tblLoaiKyNangFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblLoaiKyNangFilter.Controls.Add(lblLoaiKyNangFilter, 0, 0);
            tblLoaiKyNangFilter.Controls.Add(cboSearchLoaiKyNang, 0, 1);
            tblLoaiKyNangFilter.Dock = DockStyle.Fill;
            tblLoaiKyNangFilter.Location = new Point(386, 3);
            tblLoaiKyNangFilter.Name = "tblLoaiKyNangFilter";
            tblLoaiKyNangFilter.RowCount = 2;
            tblLoaiKyNangFilter.RowStyles.Add(new RowStyle());
            tblLoaiKyNangFilter.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblLoaiKyNangFilter.Size = new Size(377, 73);
            tblLoaiKyNangFilter.TabIndex = 11;
            // 
            // lblLoaiKyNangFilter
            // 
            lblLoaiKyNangFilter.AutoSize = true;
            lblLoaiKyNangFilter.BackColor = Color.Transparent;
            lblLoaiKyNangFilter.Dock = DockStyle.Fill;
            lblLoaiKyNangFilter.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblLoaiKyNangFilter.ForeColor = Color.FromArgb(60, 60, 60);
            lblLoaiKyNangFilter.Location = new Point(10, 10);
            lblLoaiKyNangFilter.Margin = new Padding(10);
            lblLoaiKyNangFilter.Name = "lblLoaiKyNangFilter";
            lblLoaiKyNangFilter.Size = new Size(357, 38);
            lblLoaiKyNangFilter.TabIndex = 6;
            lblLoaiKyNangFilter.Text = "Loại kỹ năng";
            lblLoaiKyNangFilter.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cboSearchLoaiKyNang
            // 
            cboSearchLoaiKyNang.Cursor = Cursors.Hand;
            cboSearchLoaiKyNang.Dock = DockStyle.Fill;
            cboSearchLoaiKyNang.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSearchLoaiKyNang.Font = new Font("Segoe UI", 10F);
            cboSearchLoaiKyNang.FormattingEnabled = true;
            cboSearchLoaiKyNang.Location = new Point(10, 68);
            cboSearchLoaiKyNang.Margin = new Padding(10);
            cboSearchLoaiKyNang.Name = "cboSearchLoaiKyNang";
            cboSearchLoaiKyNang.Size = new Size(357, 36);
            cboSearchLoaiKyNang.TabIndex = 2;
            cboSearchLoaiKyNang.SelectedIndexChanged += cboSearchLoaiKyNang_SelectedIndexChanged;
            // 
            // tblTenKhoaHocFilter
            // 
            tblTenKhoaHocFilter.ColumnCount = 1;
            tblTenKhoaHocFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblTenKhoaHocFilter.Controls.Add(lblTenKhoaHocFilter, 0, 0);
            tblTenKhoaHocFilter.Controls.Add(txtSearchTenKhoaHoc, 0, 1);
            tblTenKhoaHocFilter.Dock = DockStyle.Fill;
            tblTenKhoaHocFilter.Location = new Point(3, 3);
            tblTenKhoaHocFilter.Name = "tblTenKhoaHocFilter";
            tblTenKhoaHocFilter.RowCount = 2;
            tblTenKhoaHocFilter.RowStyles.Add(new RowStyle());
            tblTenKhoaHocFilter.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblTenKhoaHocFilter.Size = new Size(377, 73);
            tblTenKhoaHocFilter.TabIndex = 7;
            // 
            // lblTenKhoaHocFilter
            // 
            lblTenKhoaHocFilter.AutoSize = true;
            lblTenKhoaHocFilter.BackColor = Color.Transparent;
            lblTenKhoaHocFilter.Dock = DockStyle.Fill;
            lblTenKhoaHocFilter.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTenKhoaHocFilter.ForeColor = Color.FromArgb(60, 60, 60);
            lblTenKhoaHocFilter.Location = new Point(10, 10);
            lblTenKhoaHocFilter.Margin = new Padding(10);
            lblTenKhoaHocFilter.Name = "lblTenKhoaHocFilter";
            lblTenKhoaHocFilter.Size = new Size(357, 38);
            lblTenKhoaHocFilter.TabIndex = 4;
            lblTenKhoaHocFilter.Text = "Tên khóa học";
            // 
            // txtSearchTenKhoaHoc
            // 
            txtSearchTenKhoaHoc.Cursor = Cursors.IBeam;
            txtSearchTenKhoaHoc.Dock = DockStyle.Fill;
            txtSearchTenKhoaHoc.Font = new Font("Segoe UI", 12F);
            txtSearchTenKhoaHoc.Location = new Point(10, 68);
            txtSearchTenKhoaHoc.Margin = new Padding(10);
            txtSearchTenKhoaHoc.Name = "txtSearchTenKhoaHoc";
            txtSearchTenKhoaHoc.PlaceholderText = "Tìm kiếm theo tên khóa học";
            txtSearchTenKhoaHoc.Size = new Size(357, 39);
            txtSearchTenKhoaHoc.TabIndex = 1;
            txtSearchTenKhoaHoc.TextChanged += txtSearchTenKhoaHoc_TextChanged;
            // 
            // tblPagination
            // 
            tblPagination.ColumnCount = 2;
            tblPagination.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            tblPagination.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            tblPagination.Controls.Add(flpPagingButtons, 0, 0);
            tblPagination.Controls.Add(tblPageInfo, 1, 0);
            tblPagination.Dock = DockStyle.Fill;
            tblPagination.Location = new Point(3, 571);
            tblPagination.Name = "tblPagination";
            tblPagination.RowCount = 1;
            tblPagination.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tblPagination.Size = new Size(1151, 65);
            tblPagination.TabIndex = 3;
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
            flpPagingButtons.Size = new Size(742, 59);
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
            tblPageInfo.Location = new Point(751, 3);
            tblPageInfo.Name = "tblPageInfo";
            tblPageInfo.RowCount = 1;
            tblPageInfo.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblPageInfo.Size = new Size(397, 59);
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
            // fblPagingNumbers
            // 
            fblPagingNumbers.AutoSize = true;
            fblPagingNumbers.Location = new Point(121, 3);
            fblPagingNumbers.Name = "fblPagingNumbers";
            fblPagingNumbers.Size = new Size(0, 0);
            fblPagingNumbers.TabIndex = 6;
            fblPagingNumbers.WrapContents = false;
            // 
            // UC_KhoaHoc
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            Controls.Add(tableLayoutPanelMain);
            ForeColor = Color.FromArgb(33, 37, 41);
            Name = "UC_KhoaHoc";
            Size = new Size(1163, 725);
            Load += UC_KhoaHoc_Load;
            tableLayoutPanelMain.ResumeLayout(false);
            tableLayoutPanelHeader.ResumeLayout(false);
            tableLayoutPanelHeader.PerformLayout();
            tblContentMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvKhoaHoc).EndInit();
            tblFilter.ResumeLayout(false);
            tblCapDoFilter.ResumeLayout(false);
            tblCapDoFilter.PerformLayout();
            tblLoaiKyNangFilter.ResumeLayout(false);
            tblLoaiKyNangFilter.PerformLayout();
            tblTenKhoaHocFilter.ResumeLayout(false);
            tblTenKhoaHocFilter.PerformLayout();
            tblPagination.ResumeLayout(false);
            flpPagingButtons.ResumeLayout(false);
            flpPagingButtons.PerformLayout();
            tblPageInfo.ResumeLayout(false);
            tblPageInfo.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanelMain;
        private TableLayoutPanel tableLayoutPanelHeader;
        private Button btnAddKhoaHoc;
        private Label lblTitle;
        private TableLayoutPanel tblContentMain;
        private DataGridView dgvKhoaHoc;
        private TableLayoutPanel tblFilter;
        private TableLayoutPanel tblTenKhoaHocFilter;
        private Label lblTenKhoaHocFilter;
        private TextBox txtSearchTenKhoaHoc;
        private TableLayoutPanel tblLoaiKyNangFilter;
        private Label lblLoaiKyNangFilter;
        private ComboBox cboSearchLoaiKyNang;
        private TableLayoutPanel tblCapDoFilter;
        private Label lblCapDoFilter;
        private ComboBox cboSearchCapDo;
        private TableLayoutPanel tblPagination;
        private FlowLayoutPanel flpPagingButtons;
        private TableLayoutPanel tblPageInfo;
        private Label lblSoLuongHienThi;
        private ComboBox cboPageSize;
        private Label lblPagingInfo;
        private Button btnTrangDau;
        private Button btnTrangTruoc;
        private Button btnTrangSau;
        private Button btnTrangCuoi;
        private FlowLayoutPanel fblPagingNumbers;
    }
}
