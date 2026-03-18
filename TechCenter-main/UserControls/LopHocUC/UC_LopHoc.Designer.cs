namespace TechCenter_main.UserControls.LopHocUC
{
    partial class UC_LopHoc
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
            btnAddLopHoc = new Button();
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
            dgvLopHoc = new DataGridView();
            tblFilter = new TableLayoutPanel();
            tblFilterKhoaHoc = new TableLayoutPanel();
            cboFilterTenKhoaHoc = new ComboBox();
            lblTenKhoaHocFilter = new Label();
            tblFilterKhaiGiangFrom = new TableLayoutPanel();
            dtpFilterKhaiGiangFrom = new DateTimePicker();
            chkLocTheoNgay = new CheckBox();
            tblFilterKhaiGiangTo = new TableLayoutPanel();
            dtpFilterKhaiGiangTo = new DateTimePicker();
            lblNgayKhaiGiangTo = new Label();
            tableLayoutPanelMain.SuspendLayout();
            tableLayoutPanelHeader.SuspendLayout();
            tblContentMain.SuspendLayout();
            tblPagination.SuspendLayout();
            flpPagingButtons.SuspendLayout();
            tblPageInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLopHoc).BeginInit();
            tblFilter.SuspendLayout();
            tblFilterKhoaHoc.SuspendLayout();
            tblFilterKhaiGiangFrom.SuspendLayout();
            tblFilterKhaiGiangTo.SuspendLayout();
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
            tableLayoutPanelMain.Size = new Size(1101, 906);
            tableLayoutPanelMain.TabIndex = 3;
            // 
            // tableLayoutPanelHeader
            // 
            tableLayoutPanelHeader.ColumnCount = 2;
            tableLayoutPanelHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 75F));
            tableLayoutPanelHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanelHeader.Controls.Add(btnAddLopHoc, 1, 0);
            tableLayoutPanelHeader.Controls.Add(lblTitle, 0, 0);
            tableLayoutPanelHeader.Dock = DockStyle.Fill;
            tableLayoutPanelHeader.Location = new Point(0, 0);
            tableLayoutPanelHeader.Margin = new Padding(0);
            tableLayoutPanelHeader.Name = "tableLayoutPanelHeader";
            tableLayoutPanelHeader.RowCount = 1;
            tableLayoutPanelHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanelHeader.Size = new Size(1101, 80);
            tableLayoutPanelHeader.TabIndex = 0;
            // 
            // btnAddLopHoc
            // 
            btnAddLopHoc.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            btnAddLopHoc.BackColor = Color.FromArgb(37, 99, 235);
            btnAddLopHoc.Cursor = Cursors.Hand;
            btnAddLopHoc.FlatStyle = FlatStyle.Flat;
            btnAddLopHoc.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnAddLopHoc.ForeColor = Color.White;
            btnAddLopHoc.Location = new Point(828, 20);
            btnAddLopHoc.Margin = new Padding(3, 20, 3, 3);
            btnAddLopHoc.Name = "btnAddLopHoc";
            btnAddLopHoc.Size = new Size(270, 57);
            btnAddLopHoc.TabIndex = 4;
            btnAddLopHoc.Text = "+ Thêm lớp học";
            btnAddLopHoc.UseVisualStyleBackColor = false;
            btnAddLopHoc.Click += btnAddLopHoc_Click;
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
            lblTitle.Size = new Size(339, 60);
            lblTitle.TabIndex = 3;
            lblTitle.Text = "QUẢN LÝ LỚP HỌC";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tblContentMain
            // 
            tblContentMain.ColumnCount = 1;
            tblContentMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblContentMain.Controls.Add(tblPagination, 0, 2);
            tblContentMain.Controls.Add(dgvLopHoc, 0, 1);
            tblContentMain.Controls.Add(tblFilter, 0, 0);
            tblContentMain.Dock = DockStyle.Fill;
            tblContentMain.Location = new Point(3, 83);
            tblContentMain.Name = "tblContentMain";
            tblContentMain.RowCount = 3;
            tblContentMain.RowStyles.Add(new RowStyle(SizeType.Percent, 15F));
            tblContentMain.RowStyles.Add(new RowStyle(SizeType.Percent, 85F));
            tblContentMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
            tblContentMain.Size = new Size(1095, 820);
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
            tblPagination.Location = new Point(3, 752);
            tblPagination.Name = "tblPagination";
            tblPagination.RowCount = 1;
            tblPagination.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tblPagination.Size = new Size(1089, 65);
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
            flpPagingButtons.Size = new Size(701, 59);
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
            btnTrangSau.Click += btnPaging_Click;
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
            tblPageInfo.Location = new Point(710, 3);
            tblPageInfo.Name = "tblPageInfo";
            tblPageInfo.RowCount = 1;
            tblPageInfo.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblPageInfo.Size = new Size(376, 59);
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
            // dgvLopHoc
            // 
            dgvLopHoc.AllowUserToAddRows = false;
            dgvLopHoc.AllowUserToResizeColumns = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(249, 250, 251);
            dgvLopHoc.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvLopHoc.BackgroundColor = Color.White;
            dgvLopHoc.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.LightGray;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvLopHoc.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvLopHoc.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(240, 242, 245);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(33, 37, 41);
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvLopHoc.DefaultCellStyle = dataGridViewCellStyle3;
            dgvLopHoc.Dock = DockStyle.Fill;
            dgvLopHoc.EnableHeadersVisualStyles = false;
            dgvLopHoc.Location = new Point(3, 115);
            dgvLopHoc.Name = "dgvLopHoc";
            dgvLopHoc.RowHeadersWidth = 62;
            dgvLopHoc.RowTemplate.Height = 60;
            dgvLopHoc.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLopHoc.Size = new Size(1089, 631);
            dgvLopHoc.TabIndex = 3;
            dgvLopHoc.CellContentClick += dgvLopHoc_CellContentClick;
            // 
            // tblFilter
            // 
            tblFilter.BackColor = Color.White;
            tblFilter.ColumnCount = 3;
            tblFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tblFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tblFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tblFilter.Controls.Add(tblFilterKhoaHoc, 0, 0);
            tblFilter.Controls.Add(tblFilterKhaiGiangFrom, 1, 0);
            tblFilter.Controls.Add(tblFilterKhaiGiangTo, 2, 0);
            tblFilter.Dock = DockStyle.Fill;
            tblFilter.Location = new Point(3, 3);
            tblFilter.Name = "tblFilter";
            tblFilter.RowCount = 1;
            tblFilter.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblFilter.Size = new Size(1089, 106);
            tblFilter.TabIndex = 1;
            // 
            // tblFilterKhoaHoc
            // 
            tblFilterKhoaHoc.ColumnCount = 1;
            tblFilterKhoaHoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblFilterKhoaHoc.Controls.Add(cboFilterTenKhoaHoc, 0, 1);
            tblFilterKhoaHoc.Controls.Add(lblTenKhoaHocFilter, 0, 0);
            tblFilterKhoaHoc.Dock = DockStyle.Fill;
            tblFilterKhoaHoc.Location = new Point(3, 3);
            tblFilterKhoaHoc.Name = "tblFilterKhoaHoc";
            tblFilterKhoaHoc.RowCount = 2;
            tblFilterKhoaHoc.RowStyles.Add(new RowStyle());
            tblFilterKhoaHoc.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblFilterKhoaHoc.Size = new Size(357, 100);
            tblFilterKhoaHoc.TabIndex = 7;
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
            cboFilterTenKhoaHoc.Size = new Size(337, 40);
            cboFilterTenKhoaHoc.TabIndex = 5;
            cboFilterTenKhoaHoc.SelectedIndexChanged += cboFilterTenKhoaHoc_SelectedIndexChanged;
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
            lblTenKhoaHocFilter.Size = new Size(337, 38);
            lblTenKhoaHocFilter.TabIndex = 4;
            lblTenKhoaHocFilter.Text = "Khóa học";
            // 
            // tblFilterKhaiGiangFrom
            // 
            tblFilterKhaiGiangFrom.ColumnCount = 1;
            tblFilterKhaiGiangFrom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblFilterKhaiGiangFrom.Controls.Add(dtpFilterKhaiGiangFrom, 0, 1);
            tblFilterKhaiGiangFrom.Controls.Add(chkLocTheoNgay, 0, 0);
            tblFilterKhaiGiangFrom.Dock = DockStyle.Fill;
            tblFilterKhaiGiangFrom.Font = new Font("Segoe UI", 14F);
            tblFilterKhaiGiangFrom.Location = new Point(366, 3);
            tblFilterKhaiGiangFrom.Name = "tblFilterKhaiGiangFrom";
            tblFilterKhaiGiangFrom.RowCount = 2;
            tblFilterKhaiGiangFrom.RowStyles.Add(new RowStyle());
            tblFilterKhaiGiangFrom.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblFilterKhaiGiangFrom.Size = new Size(357, 100);
            tblFilterKhaiGiangFrom.TabIndex = 8;
            // 
            // dtpFilterKhaiGiangFrom
            // 
            dtpFilterKhaiGiangFrom.CalendarFont = new Font("Segoe UI", 10F);
            dtpFilterKhaiGiangFrom.Cursor = Cursors.Hand;
            dtpFilterKhaiGiangFrom.Dock = DockStyle.Fill;
            dtpFilterKhaiGiangFrom.Font = new Font("Segoe UI", 10F);
            dtpFilterKhaiGiangFrom.Location = new Point(10, 72);
            dtpFilterKhaiGiangFrom.Margin = new Padding(10);
            dtpFilterKhaiGiangFrom.Name = "dtpFilterKhaiGiangFrom";
            dtpFilterKhaiGiangFrom.Size = new Size(337, 34);
            dtpFilterKhaiGiangFrom.TabIndex = 17;
            dtpFilterKhaiGiangFrom.ValueChanged += dtpFilterKhaiGiangFrom_ValueChanged;
            // 
            // chkLocTheoNgay
            // 
            chkLocTheoNgay.AutoSize = true;
            chkLocTheoNgay.Dock = DockStyle.Fill;
            chkLocTheoNgay.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            chkLocTheoNgay.Location = new Point(10, 10);
            chkLocTheoNgay.Margin = new Padding(10);
            chkLocTheoNgay.Name = "chkLocTheoNgay";
            chkLocTheoNgay.Size = new Size(337, 42);
            chkLocTheoNgay.TabIndex = 0;
            chkLocTheoNgay.Text = "Lọc theo ngày khai giảng";
            chkLocTheoNgay.UseVisualStyleBackColor = true;
            chkLocTheoNgay.CheckedChanged += cboLocTheoNgay_CheckedChanged;
            // 
            // tblFilterKhaiGiangTo
            // 
            tblFilterKhaiGiangTo.ColumnCount = 1;
            tblFilterKhaiGiangTo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblFilterKhaiGiangTo.Controls.Add(dtpFilterKhaiGiangTo, 0, 1);
            tblFilterKhaiGiangTo.Controls.Add(lblNgayKhaiGiangTo, 0, 0);
            tblFilterKhaiGiangTo.Dock = DockStyle.Fill;
            tblFilterKhaiGiangTo.Font = new Font("Segoe UI", 14F);
            tblFilterKhaiGiangTo.Location = new Point(729, 3);
            tblFilterKhaiGiangTo.Name = "tblFilterKhaiGiangTo";
            tblFilterKhaiGiangTo.RowCount = 2;
            tblFilterKhaiGiangTo.RowStyles.Add(new RowStyle());
            tblFilterKhaiGiangTo.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblFilterKhaiGiangTo.Size = new Size(357, 100);
            tblFilterKhaiGiangTo.TabIndex = 9;
            // 
            // dtpFilterKhaiGiangTo
            // 
            dtpFilterKhaiGiangTo.CalendarFont = new Font("Segoe UI", 10F);
            dtpFilterKhaiGiangTo.Cursor = Cursors.Hand;
            dtpFilterKhaiGiangTo.Dock = DockStyle.Fill;
            dtpFilterKhaiGiangTo.Font = new Font("Segoe UI", 10F);
            dtpFilterKhaiGiangTo.Location = new Point(10, 68);
            dtpFilterKhaiGiangTo.Margin = new Padding(10);
            dtpFilterKhaiGiangTo.Name = "dtpFilterKhaiGiangTo";
            dtpFilterKhaiGiangTo.Size = new Size(337, 34);
            dtpFilterKhaiGiangTo.TabIndex = 18;
            dtpFilterKhaiGiangTo.ValueChanged += dtpFilterKhaiGiangTo_ValueChanged;
            // 
            // lblNgayKhaiGiangTo
            // 
            lblNgayKhaiGiangTo.AutoSize = true;
            lblNgayKhaiGiangTo.Location = new Point(10, 10);
            lblNgayKhaiGiangTo.Margin = new Padding(10);
            lblNgayKhaiGiangTo.Name = "lblNgayKhaiGiangTo";
            lblNgayKhaiGiangTo.Size = new Size(0, 38);
            lblNgayKhaiGiangTo.TabIndex = 0;
            lblNgayKhaiGiangTo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // UC_LopHoc
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tableLayoutPanelMain);
            Name = "UC_LopHoc";
            Size = new Size(1101, 906);
            Load += UC_LopHoc_Load;
            tableLayoutPanelMain.ResumeLayout(false);
            tableLayoutPanelHeader.ResumeLayout(false);
            tableLayoutPanelHeader.PerformLayout();
            tblContentMain.ResumeLayout(false);
            tblPagination.ResumeLayout(false);
            flpPagingButtons.ResumeLayout(false);
            flpPagingButtons.PerformLayout();
            tblPageInfo.ResumeLayout(false);
            tblPageInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLopHoc).EndInit();
            tblFilter.ResumeLayout(false);
            tblFilterKhoaHoc.ResumeLayout(false);
            tblFilterKhoaHoc.PerformLayout();
            tblFilterKhaiGiangFrom.ResumeLayout(false);
            tblFilterKhaiGiangFrom.PerformLayout();
            tblFilterKhaiGiangTo.ResumeLayout(false);
            tblFilterKhaiGiangTo.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanelMain;
        private TableLayoutPanel tableLayoutPanelHeader;
        private Button btnAddLopHoc;
        private Label lblTitle;
        private TableLayoutPanel tblContentMain;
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
        private DataGridView dgvLopHoc;
        private TableLayoutPanel tblFilter;
        private TableLayoutPanel tblFilterKhoaHoc;
        private Label lblTenKhoaHocFilter;
        private FlowLayoutPanel fblPagingNumbers;
        private ComboBox cboFilterTenKhoaHoc;
        private TableLayoutPanel tblFilterKhaiGiangFrom;
        private CheckBox chkLocTheoNgay;
        private DateTimePicker dtpFilterKhaiGiangFrom;
        private TableLayoutPanel tblFilterKhaiGiangTo;
        private DateTimePicker dtpFilterKhaiGiangTo;
        private Label lblNgayKhaiGiangTo;
    }
}
