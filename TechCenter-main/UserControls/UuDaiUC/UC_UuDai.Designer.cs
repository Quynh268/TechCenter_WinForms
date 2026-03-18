namespace TechCenter_main.UserControls.UuDaiUC
{
    partial class UC_UuDai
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
            lblTenUuDaiFilter = new Label();
            tblFilterKhoaHoc = new TableLayoutPanel();
            txtFilterTenUuDai = new TextBox();
            lblTrangThai = new Label();
            tblFilterKhaiGiangFrom = new TableLayoutPanel();
            cboFilterTrangThai = new ComboBox();
            lblThoiDiem = new Label();
            tblFilterKhaiGiangTo = new TableLayoutPanel();
            cboFilterThoiGian = new ComboBox();
            flpPagingButtons = new FlowLayoutPanel();
            btnTrangDau = new Button();
            btnTrangTruoc = new Button();
            fblPagingNumbers = new FlowLayoutPanel();
            btnTrangSau = new Button();
            btnTrangCuoi = new Button();
            dgvUuDai = new DataGridView();
            tblFilter = new TableLayoutPanel();
            lblSoLuongHienThi = new Label();
            cboPageSize = new ComboBox();
            lblPagingInfo = new Label();
            tblPageInfo = new TableLayoutPanel();
            tblPagination = new TableLayoutPanel();
            tblContentMain = new TableLayoutPanel();
            btnAddUuDai = new Button();
            lblTitle = new Label();
            tableLayoutPanelHeader = new TableLayoutPanel();
            tableLayoutPanelMain = new TableLayoutPanel();
            tblFilterKhoaHoc.SuspendLayout();
            tblFilterKhaiGiangFrom.SuspendLayout();
            tblFilterKhaiGiangTo.SuspendLayout();
            flpPagingButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUuDai).BeginInit();
            tblFilter.SuspendLayout();
            tblPageInfo.SuspendLayout();
            tblPagination.SuspendLayout();
            tblContentMain.SuspendLayout();
            tableLayoutPanelHeader.SuspendLayout();
            tableLayoutPanelMain.SuspendLayout();
            SuspendLayout();
            // 
            // lblTenUuDaiFilter
            // 
            lblTenUuDaiFilter.AutoSize = true;
            lblTenUuDaiFilter.BackColor = Color.Transparent;
            lblTenUuDaiFilter.Dock = DockStyle.Fill;
            lblTenUuDaiFilter.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTenUuDaiFilter.ForeColor = Color.FromArgb(60, 60, 60);
            lblTenUuDaiFilter.Location = new Point(10, 10);
            lblTenUuDaiFilter.Margin = new Padding(10);
            lblTenUuDaiFilter.Name = "lblTenUuDaiFilter";
            lblTenUuDaiFilter.Size = new Size(340, 38);
            lblTenUuDaiFilter.TabIndex = 4;
            lblTenUuDaiFilter.Text = "Tên chương trình";
            // 
            // tblFilterKhoaHoc
            // 
            tblFilterKhoaHoc.ColumnCount = 1;
            tblFilterKhoaHoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblFilterKhoaHoc.Controls.Add(lblTenUuDaiFilter, 0, 0);
            tblFilterKhoaHoc.Controls.Add(txtFilterTenUuDai, 0, 1);
            tblFilterKhoaHoc.Dock = DockStyle.Fill;
            tblFilterKhoaHoc.Location = new Point(3, 3);
            tblFilterKhoaHoc.Name = "tblFilterKhoaHoc";
            tblFilterKhoaHoc.RowCount = 2;
            tblFilterKhoaHoc.RowStyles.Add(new RowStyle());
            tblFilterKhoaHoc.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblFilterKhoaHoc.Size = new Size(360, 78);
            tblFilterKhoaHoc.TabIndex = 7;
            // 
            // txtFilterTenUuDai
            // 
            txtFilterTenUuDai.Cursor = Cursors.IBeam;
            txtFilterTenUuDai.Dock = DockStyle.Fill;
            txtFilterTenUuDai.Font = new Font("Segoe UI", 12F);
            txtFilterTenUuDai.Location = new Point(10, 68);
            txtFilterTenUuDai.Margin = new Padding(10);
            txtFilterTenUuDai.Name = "txtFilterTenUuDai";
            txtFilterTenUuDai.PlaceholderText = "Tìm kiếm theo tên chương trình";
            txtFilterTenUuDai.Size = new Size(340, 39);
            txtFilterTenUuDai.TabIndex = 5;
            txtFilterTenUuDai.TextChanged += txtFilterTenUuDai_TextChanged;
            // 
            // lblTrangThai
            // 
            lblTrangThai.AutoSize = true;
            lblTrangThai.BackColor = Color.Transparent;
            lblTrangThai.Dock = DockStyle.Fill;
            lblTrangThai.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTrangThai.ForeColor = Color.FromArgb(60, 60, 60);
            lblTrangThai.Location = new Point(10, 10);
            lblTrangThai.Margin = new Padding(10);
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(340, 38);
            lblTrangThai.TabIndex = 8;
            lblTrangThai.Text = "Trạng thái";
            lblTrangThai.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tblFilterKhaiGiangFrom
            // 
            tblFilterKhaiGiangFrom.ColumnCount = 1;
            tblFilterKhaiGiangFrom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblFilterKhaiGiangFrom.Controls.Add(lblTrangThai, 0, 0);
            tblFilterKhaiGiangFrom.Controls.Add(cboFilterTrangThai, 0, 1);
            tblFilterKhaiGiangFrom.Dock = DockStyle.Fill;
            tblFilterKhaiGiangFrom.Location = new Point(369, 3);
            tblFilterKhaiGiangFrom.Name = "tblFilterKhaiGiangFrom";
            tblFilterKhaiGiangFrom.RowCount = 2;
            tblFilterKhaiGiangFrom.RowStyles.Add(new RowStyle());
            tblFilterKhaiGiangFrom.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblFilterKhaiGiangFrom.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tblFilterKhaiGiangFrom.Size = new Size(360, 78);
            tblFilterKhaiGiangFrom.TabIndex = 12;
            // 
            // cboFilterTrangThai
            // 
            cboFilterTrangThai.Dock = DockStyle.Fill;
            cboFilterTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFilterTrangThai.Font = new Font("Segoe UI", 12F);
            cboFilterTrangThai.FormattingEnabled = true;
            cboFilterTrangThai.Location = new Point(10, 68);
            cboFilterTrangThai.Margin = new Padding(10);
            cboFilterTrangThai.Name = "cboFilterTrangThai";
            cboFilterTrangThai.Size = new Size(340, 40);
            cboFilterTrangThai.TabIndex = 9;
            cboFilterTrangThai.SelectedIndexChanged += cboFilterTrangThai_SelectedIndexChanged;
            // 
            // lblThoiDiem
            // 
            lblThoiDiem.AutoSize = true;
            lblThoiDiem.BackColor = Color.Transparent;
            lblThoiDiem.Dock = DockStyle.Fill;
            lblThoiDiem.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblThoiDiem.ForeColor = Color.FromArgb(60, 60, 60);
            lblThoiDiem.Location = new Point(10, 10);
            lblThoiDiem.Margin = new Padding(10);
            lblThoiDiem.Name = "lblThoiDiem";
            lblThoiDiem.Size = new Size(341, 38);
            lblThoiDiem.TabIndex = 8;
            lblThoiDiem.Text = "Thời gian";
            lblThoiDiem.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tblFilterKhaiGiangTo
            // 
            tblFilterKhaiGiangTo.ColumnCount = 1;
            tblFilterKhaiGiangTo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblFilterKhaiGiangTo.Controls.Add(cboFilterThoiGian, 0, 1);
            tblFilterKhaiGiangTo.Controls.Add(lblThoiDiem, 0, 0);
            tblFilterKhaiGiangTo.Dock = DockStyle.Fill;
            tblFilterKhaiGiangTo.Location = new Point(735, 3);
            tblFilterKhaiGiangTo.Name = "tblFilterKhaiGiangTo";
            tblFilterKhaiGiangTo.RowCount = 2;
            tblFilterKhaiGiangTo.RowStyles.Add(new RowStyle());
            tblFilterKhaiGiangTo.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblFilterKhaiGiangTo.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tblFilterKhaiGiangTo.Size = new Size(361, 78);
            tblFilterKhaiGiangTo.TabIndex = 13;
            // 
            // cboFilterThoiGian
            // 
            cboFilterThoiGian.Dock = DockStyle.Fill;
            cboFilterThoiGian.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFilterThoiGian.Font = new Font("Segoe UI", 12F);
            cboFilterThoiGian.FormattingEnabled = true;
            cboFilterThoiGian.Location = new Point(10, 68);
            cboFilterThoiGian.Margin = new Padding(10);
            cboFilterThoiGian.Name = "cboFilterThoiGian";
            cboFilterThoiGian.Size = new Size(341, 40);
            cboFilterThoiGian.TabIndex = 10;
            cboFilterThoiGian.SelectedIndexChanged += cboFilterThoiGian_SelectedIndexChanged;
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
            flpPagingButtons.Size = new Size(708, 59);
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
            // dgvUuDai
            // 
            dgvUuDai.AllowUserToAddRows = false;
            dgvUuDai.AllowUserToResizeColumns = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(249, 250, 251);
            dgvUuDai.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvUuDai.BackgroundColor = Color.White;
            dgvUuDai.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.LightGray;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvUuDai.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvUuDai.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(240, 242, 245);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(33, 37, 41);
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvUuDai.DefaultCellStyle = dataGridViewCellStyle3;
            dgvUuDai.Dock = DockStyle.Fill;
            dgvUuDai.EnableHeadersVisualStyles = false;
            dgvUuDai.Location = new Point(3, 93);
            dgvUuDai.Name = "dgvUuDai";
            dgvUuDai.RowHeadersWidth = 62;
            dgvUuDai.RowTemplate.Height = 60;
            dgvUuDai.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUuDai.Size = new Size(1099, 508);
            dgvUuDai.TabIndex = 3;
            dgvUuDai.CellDoubleClick += dgvUuDai_CellContentClick;
            dgvUuDai.CellMouseMove += dgvUuDai_CellMouseMove;
            dgvUuDai.CellToolTipTextNeeded += dgvUuDai_CellToolTipTextNeeded;
            // 
            // tblFilter
            // 
            tblFilter.BackColor = Color.White;
            tblFilter.ColumnCount = 3;
            tblFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tblFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tblFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tblFilter.Controls.Add(tblFilterKhaiGiangTo, 0, 0);
            tblFilter.Controls.Add(tblFilterKhaiGiangFrom, 0, 0);
            tblFilter.Controls.Add(tblFilterKhoaHoc, 0, 0);
            tblFilter.Dock = DockStyle.Fill;
            tblFilter.Location = new Point(3, 3);
            tblFilter.Name = "tblFilter";
            tblFilter.RowCount = 1;
            tblFilter.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblFilter.Size = new Size(1099, 84);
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
            tblPageInfo.Location = new Point(717, 3);
            tblPageInfo.Name = "tblPageInfo";
            tblPageInfo.RowCount = 1;
            tblPageInfo.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblPageInfo.Size = new Size(379, 59);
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
            tblPagination.Location = new Point(3, 607);
            tblPagination.Name = "tblPagination";
            tblPagination.RowCount = 1;
            tblPagination.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tblPagination.Size = new Size(1099, 65);
            tblPagination.TabIndex = 4;
            // 
            // tblContentMain
            // 
            tblContentMain.ColumnCount = 1;
            tblContentMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblContentMain.Controls.Add(tblPagination, 0, 2);
            tblContentMain.Controls.Add(dgvUuDai, 0, 1);
            tblContentMain.Controls.Add(tblFilter, 0, 0);
            tblContentMain.Dock = DockStyle.Fill;
            tblContentMain.Location = new Point(3, 83);
            tblContentMain.Name = "tblContentMain";
            tblContentMain.RowCount = 3;
            tblContentMain.RowStyles.Add(new RowStyle(SizeType.Percent, 15F));
            tblContentMain.RowStyles.Add(new RowStyle(SizeType.Percent, 85F));
            tblContentMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
            tblContentMain.Size = new Size(1105, 675);
            tblContentMain.TabIndex = 1;
            // 
            // btnAddUuDai
            // 
            btnAddUuDai.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            btnAddUuDai.BackColor = Color.FromArgb(37, 99, 235);
            btnAddUuDai.Cursor = Cursors.Hand;
            btnAddUuDai.FlatStyle = FlatStyle.Flat;
            btnAddUuDai.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnAddUuDai.ForeColor = Color.White;
            btnAddUuDai.Location = new Point(836, 20);
            btnAddUuDai.Margin = new Padding(3, 20, 3, 3);
            btnAddUuDai.Name = "btnAddUuDai";
            btnAddUuDai.Size = new Size(270, 57);
            btnAddUuDai.TabIndex = 4;
            btnAddUuDai.Text = "+ Thêm ưu đãi";
            btnAddUuDai.UseVisualStyleBackColor = false;
            btnAddUuDai.Click += btnAddUuDai_Click;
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
            lblTitle.Size = new Size(702, 60);
            lblTitle.TabIndex = 3;
            lblTitle.Text = "QUẢN LÝ CHƯƠNG TRÌNH KHUYẾN MÃI";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tableLayoutPanelHeader
            // 
            tableLayoutPanelHeader.ColumnCount = 2;
            tableLayoutPanelHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 75F));
            tableLayoutPanelHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanelHeader.Controls.Add(btnAddUuDai, 1, 0);
            tableLayoutPanelHeader.Controls.Add(lblTitle, 0, 0);
            tableLayoutPanelHeader.Dock = DockStyle.Fill;
            tableLayoutPanelHeader.Location = new Point(0, 0);
            tableLayoutPanelHeader.Margin = new Padding(0);
            tableLayoutPanelHeader.Name = "tableLayoutPanelHeader";
            tableLayoutPanelHeader.RowCount = 1;
            tableLayoutPanelHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanelHeader.Size = new Size(1111, 80);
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
            tableLayoutPanelMain.Size = new Size(1111, 761);
            tableLayoutPanelMain.TabIndex = 4;
            // 
            // UC_UuDai
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tableLayoutPanelMain);
            Name = "UC_UuDai";
            Size = new Size(1111, 761);
            Load += UC_UuDai_Load;
            tblFilterKhoaHoc.ResumeLayout(false);
            tblFilterKhoaHoc.PerformLayout();
            tblFilterKhaiGiangFrom.ResumeLayout(false);
            tblFilterKhaiGiangFrom.PerformLayout();
            tblFilterKhaiGiangTo.ResumeLayout(false);
            tblFilterKhaiGiangTo.PerformLayout();
            flpPagingButtons.ResumeLayout(false);
            flpPagingButtons.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUuDai).EndInit();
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

        private Label lblTenUuDaiFilter;
        private TableLayoutPanel tblFilterKhoaHoc;
        private Label lblTrangThai;
        private TableLayoutPanel tblFilterKhaiGiangFrom;
        private Label lblThoiDiem;
        private TableLayoutPanel tblFilterKhaiGiangTo;
        private FlowLayoutPanel flpPagingButtons;
        private Button btnTrangDau;
        private Button btnTrangTruoc;
        private FlowLayoutPanel fblPagingNumbers;
        private Button btnTrangSau;
        private Button btnTrangCuoi;
        private DataGridView dgvUuDai;
        private TableLayoutPanel tblFilter;
        private Label lblSoLuongHienThi;
        private ComboBox cboPageSize;
        private Label lblPagingInfo;
        private TableLayoutPanel tblPageInfo;
        private TableLayoutPanel tblPagination;
        private TableLayoutPanel tblContentMain;
        private Button btnAddUuDai;
        private Label lblTitle;
        private TableLayoutPanel tableLayoutPanelHeader;
        private TableLayoutPanel tableLayoutPanelMain;
        private ComboBox cboFilterTrangThai;
        private ComboBox cboFilterThoiGian;
        private TextBox txtFilterTenUuDai;
    }
}
