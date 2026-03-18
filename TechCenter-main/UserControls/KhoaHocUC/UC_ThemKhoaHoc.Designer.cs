namespace TechCenter_main.UserControls.KhoaHocUC
{
    partial class UC_ThemKhoaHoc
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
            tlpHeader = new TableLayoutPanel();
            lblTitle = new Label();
            tblMainContent = new TableLayoutPanel();
            tblContentTop = new TableLayoutPanel();
            tblInfoContainer = new TableLayoutPanel();
            tblInfoTop = new TableLayoutPanel();
            tblInfoTenKhoaHoc = new TableLayoutPanel();
            lblTenKhoaHoc = new Label();
            txtTenKhoaHoc = new TextBox();
            tplInfoLoaiKyNang = new TableLayoutPanel();
            lblLoaiKyNang = new Label();
            cboLoaiKyNang = new ComboBox();
            tblInfoCapDo = new TableLayoutPanel();
            lblCapDo = new Label();
            cboCapDo = new ComboBox();
            tblInfoHocPhi = new TableLayoutPanel();
            lblHocPhi = new Label();
            txtHocPhi = new TextBox();
            tblInfoMoTa = new TableLayoutPanel();
            lblMoTaKhoaHoc = new Label();
            txtMoTaKhoaHoc = new TextBox();
            tblInfoAnh_MaKH = new TableLayoutPanel();
            tblInfoMaKhoaHoc = new TableLayoutPanel();
            lblMaKhoaHoc = new Label();
            txtMaKhoaHoc = new TextBox();
            flpAnhDaiDien = new FlowLayoutPanel();
            picAnhDaiDien = new PictureBox();
            btnTaiAnhLen = new Button();
            tblFooter = new TableLayoutPanel();
            tplContentFooter = new TableLayoutPanel();
            btnReset = new Button();
            btnBack = new Button();
            lblChuY = new Label();
            btnSave = new Button();
            tbl.SuspendLayout();
            tlpHeader.SuspendLayout();
            tblMainContent.SuspendLayout();
            tblContentTop.SuspendLayout();
            tblInfoContainer.SuspendLayout();
            tblInfoTop.SuspendLayout();
            tblInfoTenKhoaHoc.SuspendLayout();
            tplInfoLoaiKyNang.SuspendLayout();
            tblInfoCapDo.SuspendLayout();
            tblInfoHocPhi.SuspendLayout();
            tblInfoMoTa.SuspendLayout();
            tblInfoAnh_MaKH.SuspendLayout();
            tblInfoMaKhoaHoc.SuspendLayout();
            flpAnhDaiDien.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picAnhDaiDien).BeginInit();
            tblFooter.SuspendLayout();
            tplContentFooter.SuspendLayout();
            SuspendLayout();
            // 
            // tbl
            // 
            tbl.BackColor = SystemColors.Control;
            tbl.ColumnCount = 1;
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tbl.Controls.Add(tlpHeader, 0, 0);
            tbl.Controls.Add(tblMainContent, 0, 1);
            tbl.Dock = DockStyle.Fill;
            tbl.Location = new Point(0, 0);
            tbl.Margin = new Padding(10);
            tbl.Name = "tbl";
            tbl.RowCount = 2;
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 80F));
            tbl.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tbl.Size = new Size(1226, 742);
            tbl.TabIndex = 1;
            // 
            // tlpHeader
            // 
            tlpHeader.ColumnCount = 4;
            tlpHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 66.72105F));
            tlpHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 11.174551F));
            tlpHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 11.9902124F));
            tlpHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
            tlpHeader.Controls.Add(lblTitle, 0, 0);
            tlpHeader.Dock = DockStyle.Fill;
            tlpHeader.Location = new Point(0, 0);
            tlpHeader.Margin = new Padding(0);
            tlpHeader.Name = "tlpHeader";
            tlpHeader.RowCount = 1;
            tlpHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpHeader.Size = new Size(1226, 80);
            tlpHeader.TabIndex = 1;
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
            lblTitle.Size = new Size(321, 60);
            lblTitle.TabIndex = 3;
            lblTitle.Text = "THÊM KHÓA HỌC";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tblMainContent
            // 
            tblMainContent.ColumnCount = 1;
            tblMainContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblMainContent.Controls.Add(tblContentTop, 0, 0);
            tblMainContent.Controls.Add(tblFooter, 0, 1);
            tblMainContent.Dock = DockStyle.Fill;
            tblMainContent.Location = new Point(3, 85);
            tblMainContent.Margin = new Padding(3, 5, 3, 3);
            tblMainContent.Name = "tblMainContent";
            tblMainContent.RowCount = 2;
            tblMainContent.RowStyles.Add(new RowStyle(SizeType.Percent, 75F));
            tblMainContent.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tblMainContent.Size = new Size(1220, 654);
            tblMainContent.TabIndex = 2;
            // 
            // tblContentTop
            // 
            tblContentTop.AutoSize = true;
            tblContentTop.ColumnCount = 2;
            tblContentTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            tblContentTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            tblContentTop.Controls.Add(tblInfoContainer, 1, 0);
            tblContentTop.Controls.Add(tblInfoAnh_MaKH, 0, 0);
            tblContentTop.Dock = DockStyle.Fill;
            tblContentTop.Location = new Point(3, 10);
            tblContentTop.Margin = new Padding(3, 10, 3, 0);
            tblContentTop.Name = "tblContentTop";
            tblContentTop.Padding = new Padding(20, 10, 20, 0);
            tblContentTop.RowCount = 1;
            tblContentTop.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblContentTop.Size = new Size(1214, 480);
            tblContentTop.TabIndex = 2;
            // 
            // tblInfoContainer
            // 
            tblInfoContainer.BackColor = Color.White;
            tblInfoContainer.ColumnCount = 1;
            tblInfoContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblInfoContainer.Controls.Add(tblInfoTop, 0, 0);
            tblInfoContainer.Controls.Add(tblInfoMoTa, 0, 1);
            tblInfoContainer.Dock = DockStyle.Fill;
            tblInfoContainer.Location = new Point(433, 13);
            tblInfoContainer.Name = "tblInfoContainer";
            tblInfoContainer.RowCount = 2;
            tblInfoContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblInfoContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblInfoContainer.Size = new Size(758, 464);
            tblInfoContainer.TabIndex = 3;
            // 
            // tblInfoTop
            // 
            tblInfoTop.BackColor = Color.White;
            tblInfoTop.ColumnCount = 2;
            tblInfoTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblInfoTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblInfoTop.Controls.Add(tblInfoTenKhoaHoc, 0, 0);
            tblInfoTop.Controls.Add(tplInfoLoaiKyNang, 1, 0);
            tblInfoTop.Controls.Add(tblInfoCapDo, 0, 1);
            tblInfoTop.Controls.Add(tblInfoHocPhi, 1, 1);
            tblInfoTop.Dock = DockStyle.Fill;
            tblInfoTop.Location = new Point(3, 3);
            tblInfoTop.Name = "tblInfoTop";
            tblInfoTop.RowCount = 2;
            tblInfoTop.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblInfoTop.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblInfoTop.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tblInfoTop.Size = new Size(752, 226);
            tblInfoTop.TabIndex = 5;
            // 
            // tblInfoTenKhoaHoc
            // 
            tblInfoTenKhoaHoc.ColumnCount = 1;
            tblInfoTenKhoaHoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblInfoTenKhoaHoc.Controls.Add(lblTenKhoaHoc, 0, 0);
            tblInfoTenKhoaHoc.Controls.Add(txtTenKhoaHoc, 0, 1);
            tblInfoTenKhoaHoc.Dock = DockStyle.Fill;
            tblInfoTenKhoaHoc.Location = new Point(3, 3);
            tblInfoTenKhoaHoc.Name = "tblInfoTenKhoaHoc";
            tblInfoTenKhoaHoc.RowCount = 2;
            tblInfoTenKhoaHoc.RowStyles.Add(new RowStyle());
            tblInfoTenKhoaHoc.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblInfoTenKhoaHoc.Size = new Size(370, 107);
            tblInfoTenKhoaHoc.TabIndex = 5;
            // 
            // lblTenKhoaHoc
            // 
            lblTenKhoaHoc.AutoSize = true;
            lblTenKhoaHoc.BackColor = Color.Transparent;
            lblTenKhoaHoc.Dock = DockStyle.Fill;
            lblTenKhoaHoc.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTenKhoaHoc.ForeColor = Color.FromArgb(60, 60, 60);
            lblTenKhoaHoc.Location = new Point(10, 10);
            lblTenKhoaHoc.Margin = new Padding(10);
            lblTenKhoaHoc.Name = "lblTenKhoaHoc";
            lblTenKhoaHoc.Size = new Size(350, 38);
            lblTenKhoaHoc.TabIndex = 4;
            lblTenKhoaHoc.Text = "Tên khóa học";
            // 
            // txtTenKhoaHoc
            // 
            txtTenKhoaHoc.Cursor = Cursors.IBeam;
            txtTenKhoaHoc.Dock = DockStyle.Fill;
            txtTenKhoaHoc.Font = new Font("Segoe UI", 12F);
            txtTenKhoaHoc.Location = new Point(10, 68);
            txtTenKhoaHoc.Margin = new Padding(10);
            txtTenKhoaHoc.Name = "txtTenKhoaHoc";
            txtTenKhoaHoc.PlaceholderText = "Tên khóa học";
            txtTenKhoaHoc.Size = new Size(350, 39);
            txtTenKhoaHoc.TabIndex = 1;
            txtTenKhoaHoc.KeyPress += txtTenKhoaHoc_KeyPress;
            // 
            // tplInfoLoaiKyNang
            // 
            tplInfoLoaiKyNang.ColumnCount = 1;
            tplInfoLoaiKyNang.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tplInfoLoaiKyNang.Controls.Add(lblLoaiKyNang, 0, 0);
            tplInfoLoaiKyNang.Controls.Add(cboLoaiKyNang, 0, 1);
            tplInfoLoaiKyNang.Dock = DockStyle.Fill;
            tplInfoLoaiKyNang.Location = new Point(379, 3);
            tplInfoLoaiKyNang.Name = "tplInfoLoaiKyNang";
            tplInfoLoaiKyNang.RowCount = 2;
            tplInfoLoaiKyNang.RowStyles.Add(new RowStyle());
            tplInfoLoaiKyNang.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tplInfoLoaiKyNang.Size = new Size(370, 107);
            tplInfoLoaiKyNang.TabIndex = 10;
            // 
            // lblLoaiKyNang
            // 
            lblLoaiKyNang.AutoSize = true;
            lblLoaiKyNang.BackColor = Color.Transparent;
            lblLoaiKyNang.Dock = DockStyle.Fill;
            lblLoaiKyNang.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblLoaiKyNang.ForeColor = Color.FromArgb(60, 60, 60);
            lblLoaiKyNang.Location = new Point(10, 10);
            lblLoaiKyNang.Margin = new Padding(10);
            lblLoaiKyNang.Name = "lblLoaiKyNang";
            lblLoaiKyNang.Size = new Size(350, 38);
            lblLoaiKyNang.TabIndex = 6;
            lblLoaiKyNang.Text = "Loại kỹ năng";
            lblLoaiKyNang.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cboLoaiKyNang
            // 
            cboLoaiKyNang.Cursor = Cursors.Hand;
            cboLoaiKyNang.Dock = DockStyle.Fill;
            cboLoaiKyNang.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoaiKyNang.Font = new Font("Segoe UI", 10F);
            cboLoaiKyNang.FormattingEnabled = true;
            cboLoaiKyNang.Location = new Point(10, 68);
            cboLoaiKyNang.Margin = new Padding(10);
            cboLoaiKyNang.Name = "cboLoaiKyNang";
            cboLoaiKyNang.Size = new Size(350, 36);
            cboLoaiKyNang.TabIndex = 2;
            cboLoaiKyNang.SelectedIndexChanged += cboLoaiKyNang_SelectedIndexChanged;
            cboLoaiKyNang.MouseDown += cboLoaiKyNang_MouseDown;
            // 
            // tblInfoCapDo
            // 
            tblInfoCapDo.ColumnCount = 1;
            tblInfoCapDo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblInfoCapDo.Controls.Add(lblCapDo, 0, 0);
            tblInfoCapDo.Controls.Add(cboCapDo, 0, 1);
            tblInfoCapDo.Dock = DockStyle.Fill;
            tblInfoCapDo.Location = new Point(3, 116);
            tblInfoCapDo.Name = "tblInfoCapDo";
            tblInfoCapDo.RowCount = 2;
            tblInfoCapDo.RowStyles.Add(new RowStyle());
            tblInfoCapDo.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblInfoCapDo.Size = new Size(370, 107);
            tblInfoCapDo.TabIndex = 7;
            // 
            // lblCapDo
            // 
            lblCapDo.AutoSize = true;
            lblCapDo.BackColor = Color.Transparent;
            lblCapDo.Dock = DockStyle.Fill;
            lblCapDo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblCapDo.ForeColor = Color.FromArgb(60, 60, 60);
            lblCapDo.Location = new Point(10, 10);
            lblCapDo.Margin = new Padding(10);
            lblCapDo.Name = "lblCapDo";
            lblCapDo.Size = new Size(350, 38);
            lblCapDo.TabIndex = 8;
            lblCapDo.Text = "Cấp độ";
            lblCapDo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cboCapDo
            // 
            cboCapDo.Cursor = Cursors.Hand;
            cboCapDo.Dock = DockStyle.Fill;
            cboCapDo.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCapDo.Font = new Font("Segoe UI", 12F);
            cboCapDo.FormattingEnabled = true;
            cboCapDo.Location = new Point(10, 68);
            cboCapDo.Margin = new Padding(10);
            cboCapDo.Name = "cboCapDo";
            cboCapDo.Size = new Size(350, 40);
            cboCapDo.TabIndex = 3;
            cboCapDo.MouseDown += cboCapDo_MouseDown;
            // 
            // tblInfoHocPhi
            // 
            tblInfoHocPhi.ColumnCount = 1;
            tblInfoHocPhi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblInfoHocPhi.Controls.Add(lblHocPhi, 0, 0);
            tblInfoHocPhi.Controls.Add(txtHocPhi, 0, 1);
            tblInfoHocPhi.Dock = DockStyle.Fill;
            tblInfoHocPhi.Location = new Point(379, 116);
            tblInfoHocPhi.Name = "tblInfoHocPhi";
            tblInfoHocPhi.RowCount = 2;
            tblInfoHocPhi.RowStyles.Add(new RowStyle());
            tblInfoHocPhi.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblInfoHocPhi.Size = new Size(370, 107);
            tblInfoHocPhi.TabIndex = 8;
            // 
            // lblHocPhi
            // 
            lblHocPhi.AutoSize = true;
            lblHocPhi.BackColor = Color.Transparent;
            lblHocPhi.Dock = DockStyle.Fill;
            lblHocPhi.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblHocPhi.ForeColor = Color.FromArgb(60, 60, 60);
            lblHocPhi.Location = new Point(10, 10);
            lblHocPhi.Margin = new Padding(10);
            lblHocPhi.Name = "lblHocPhi";
            lblHocPhi.Size = new Size(350, 38);
            lblHocPhi.TabIndex = 6;
            lblHocPhi.Text = "Học phí";
            lblHocPhi.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtHocPhi
            // 
            txtHocPhi.Cursor = Cursors.IBeam;
            txtHocPhi.Dock = DockStyle.Fill;
            txtHocPhi.Font = new Font("Segoe UI", 12F);
            txtHocPhi.Location = new Point(10, 68);
            txtHocPhi.Margin = new Padding(10);
            txtHocPhi.Name = "txtHocPhi";
            txtHocPhi.PlaceholderText = "Học phí";
            txtHocPhi.Size = new Size(350, 39);
            txtHocPhi.TabIndex = 4;
            txtHocPhi.TextChanged += txtHocPhi_TextChanged;
            txtHocPhi.KeyPress += txtHocPhi_KeyPress;
            // 
            // tblInfoMoTa
            // 
            tblInfoMoTa.BackColor = Color.White;
            tblInfoMoTa.ColumnCount = 1;
            tblInfoMoTa.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblInfoMoTa.Controls.Add(lblMoTaKhoaHoc, 0, 0);
            tblInfoMoTa.Controls.Add(txtMoTaKhoaHoc, 0, 1);
            tblInfoMoTa.Dock = DockStyle.Fill;
            tblInfoMoTa.Location = new Point(3, 235);
            tblInfoMoTa.Name = "tblInfoMoTa";
            tblInfoMoTa.RowCount = 2;
            tblInfoMoTa.RowStyles.Add(new RowStyle());
            tblInfoMoTa.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblInfoMoTa.Size = new Size(752, 226);
            tblInfoMoTa.TabIndex = 6;
            // 
            // lblMoTaKhoaHoc
            // 
            lblMoTaKhoaHoc.AutoSize = true;
            lblMoTaKhoaHoc.BackColor = Color.Transparent;
            lblMoTaKhoaHoc.Dock = DockStyle.Fill;
            lblMoTaKhoaHoc.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblMoTaKhoaHoc.ForeColor = Color.FromArgb(60, 60, 60);
            lblMoTaKhoaHoc.Location = new Point(10, 10);
            lblMoTaKhoaHoc.Margin = new Padding(10);
            lblMoTaKhoaHoc.Name = "lblMoTaKhoaHoc";
            lblMoTaKhoaHoc.Size = new Size(732, 38);
            lblMoTaKhoaHoc.TabIndex = 5;
            lblMoTaKhoaHoc.Text = "Mô tả khóa học";
            lblMoTaKhoaHoc.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtMoTaKhoaHoc
            // 
            txtMoTaKhoaHoc.BackColor = Color.White;
            txtMoTaKhoaHoc.Cursor = Cursors.IBeam;
            txtMoTaKhoaHoc.Dock = DockStyle.Fill;
            txtMoTaKhoaHoc.Font = new Font("Segoe UI", 12F);
            txtMoTaKhoaHoc.Location = new Point(10, 68);
            txtMoTaKhoaHoc.Margin = new Padding(10);
            txtMoTaKhoaHoc.MaxLength = 200;
            txtMoTaKhoaHoc.Multiline = true;
            txtMoTaKhoaHoc.Name = "txtMoTaKhoaHoc";
            txtMoTaKhoaHoc.PlaceholderText = "Mô tả ngắn về khóa học";
            txtMoTaKhoaHoc.Size = new Size(732, 148);
            txtMoTaKhoaHoc.TabIndex = 6;
            txtMoTaKhoaHoc.KeyPress += txtMoTaKhoaHoc_KeyPress;
            // 
            // tblInfoAnh_MaKH
            // 
            tblInfoAnh_MaKH.BackColor = Color.White;
            tblInfoAnh_MaKH.ColumnCount = 1;
            tblInfoAnh_MaKH.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblInfoAnh_MaKH.Controls.Add(tblInfoMaKhoaHoc, 0, 1);
            tblInfoAnh_MaKH.Controls.Add(flpAnhDaiDien, 0, 0);
            tblInfoAnh_MaKH.Dock = DockStyle.Fill;
            tblInfoAnh_MaKH.Location = new Point(23, 13);
            tblInfoAnh_MaKH.Name = "tblInfoAnh_MaKH";
            tblInfoAnh_MaKH.RowCount = 2;
            tblInfoAnh_MaKH.RowStyles.Add(new RowStyle(SizeType.Percent, 65F));
            tblInfoAnh_MaKH.RowStyles.Add(new RowStyle(SizeType.Percent, 35F));
            tblInfoAnh_MaKH.Size = new Size(404, 464);
            tblInfoAnh_MaKH.TabIndex = 4;
            // 
            // tblInfoMaKhoaHoc
            // 
            tblInfoMaKhoaHoc.ColumnCount = 1;
            tblInfoMaKhoaHoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblInfoMaKhoaHoc.Controls.Add(lblMaKhoaHoc, 0, 0);
            tblInfoMaKhoaHoc.Controls.Add(txtMaKhoaHoc, 0, 1);
            tblInfoMaKhoaHoc.Dock = DockStyle.Fill;
            tblInfoMaKhoaHoc.Location = new Point(3, 304);
            tblInfoMaKhoaHoc.Name = "tblInfoMaKhoaHoc";
            tblInfoMaKhoaHoc.RowCount = 2;
            tblInfoMaKhoaHoc.RowStyles.Add(new RowStyle());
            tblInfoMaKhoaHoc.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblInfoMaKhoaHoc.Size = new Size(398, 157);
            tblInfoMaKhoaHoc.TabIndex = 7;
            // 
            // lblMaKhoaHoc
            // 
            lblMaKhoaHoc.AutoSize = true;
            lblMaKhoaHoc.BackColor = Color.Transparent;
            lblMaKhoaHoc.Dock = DockStyle.Fill;
            lblMaKhoaHoc.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblMaKhoaHoc.ForeColor = Color.FromArgb(60, 60, 60);
            lblMaKhoaHoc.Location = new Point(10, 10);
            lblMaKhoaHoc.Margin = new Padding(10);
            lblMaKhoaHoc.Name = "lblMaKhoaHoc";
            lblMaKhoaHoc.Size = new Size(378, 38);
            lblMaKhoaHoc.TabIndex = 2;
            lblMaKhoaHoc.Text = "Mã khóa học";
            // 
            // txtMaKhoaHoc
            // 
            txtMaKhoaHoc.Cursor = Cursors.No;
            txtMaKhoaHoc.Dock = DockStyle.Fill;
            txtMaKhoaHoc.Enabled = false;
            txtMaKhoaHoc.Font = new Font("Segoe UI", 12F);
            txtMaKhoaHoc.Location = new Point(10, 68);
            txtMaKhoaHoc.Margin = new Padding(10);
            txtMaKhoaHoc.Name = "txtMaKhoaHoc";
            txtMaKhoaHoc.ReadOnly = true;
            txtMaKhoaHoc.Size = new Size(378, 39);
            txtMaKhoaHoc.TabIndex = 99;
            // 
            // flpAnhDaiDien
            // 
            flpAnhDaiDien.AutoScroll = true;
            flpAnhDaiDien.BackColor = Color.White;
            flpAnhDaiDien.Controls.Add(picAnhDaiDien);
            flpAnhDaiDien.Controls.Add(btnTaiAnhLen);
            flpAnhDaiDien.Dock = DockStyle.Fill;
            flpAnhDaiDien.FlowDirection = FlowDirection.TopDown;
            flpAnhDaiDien.Location = new Point(3, 3);
            flpAnhDaiDien.Name = "flpAnhDaiDien";
            flpAnhDaiDien.Size = new Size(398, 295);
            flpAnhDaiDien.TabIndex = 3;
            flpAnhDaiDien.WrapContents = false;
            // 
            // picAnhDaiDien
            // 
            picAnhDaiDien.BorderStyle = BorderStyle.FixedSingle;
            picAnhDaiDien.Location = new Point(10, 10);
            picAnhDaiDien.Margin = new Padding(10);
            picAnhDaiDien.Name = "picAnhDaiDien";
            picAnhDaiDien.Size = new Size(335, 264);
            picAnhDaiDien.SizeMode = PictureBoxSizeMode.Zoom;
            picAnhDaiDien.TabIndex = 2;
            picAnhDaiDien.TabStop = false;
            // 
            // btnTaiAnhLen
            // 
            btnTaiAnhLen.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnTaiAnhLen.Font = new Font("Segoe UI", 10F);
            btnTaiAnhLen.Location = new Point(10, 289);
            btnTaiAnhLen.Margin = new Padding(10, 5, 10, 10);
            btnTaiAnhLen.Name = "btnTaiAnhLen";
            btnTaiAnhLen.Size = new Size(335, 45);
            btnTaiAnhLen.TabIndex = 0;
            btnTaiAnhLen.Text = "Tải ảnh lên";
            btnTaiAnhLen.UseVisualStyleBackColor = true;
            btnTaiAnhLen.Click += btnTaiAnhLen_Click;
            // 
            // tblFooter
            // 
            tblFooter.BackColor = Color.White;
            tblFooter.ColumnCount = 1;
            tblFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblFooter.Controls.Add(tplContentFooter, 0, 0);
            tblFooter.Dock = DockStyle.Fill;
            tblFooter.Location = new Point(3, 493);
            tblFooter.Name = "tblFooter";
            tblFooter.RowCount = 2;
            tblFooter.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
            tblFooter.RowStyles.Add(new RowStyle());
            tblFooter.Size = new Size(1214, 158);
            tblFooter.TabIndex = 0;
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
            tplContentFooter.Size = new Size(1214, 72);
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
            btnReset.Location = new Point(948, 20);
            btnReset.Margin = new Padding(3, 20, 20, 3);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(122, 49);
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
            btnBack.Location = new Point(813, 20);
            btnBack.Margin = new Padding(3, 20, 20, 3);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(112, 49);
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
            lblChuY.Size = new Size(780, 72);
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
            btnSave.Location = new Point(1093, 20);
            btnSave.Margin = new Padding(3, 20, 20, 3);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(101, 49);
            btnSave.TabIndex = 9;
            btnSave.Text = "Lưu";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // UC_ThemKhoaHoc
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tbl);
            Name = "UC_ThemKhoaHoc";
            Size = new Size(1226, 742);
            Load += UC_ThemKhoaHoc_Load;
            tbl.ResumeLayout(false);
            tlpHeader.ResumeLayout(false);
            tlpHeader.PerformLayout();
            tblMainContent.ResumeLayout(false);
            tblMainContent.PerformLayout();
            tblContentTop.ResumeLayout(false);
            tblInfoContainer.ResumeLayout(false);
            tblInfoTop.ResumeLayout(false);
            tblInfoTenKhoaHoc.ResumeLayout(false);
            tblInfoTenKhoaHoc.PerformLayout();
            tplInfoLoaiKyNang.ResumeLayout(false);
            tplInfoLoaiKyNang.PerformLayout();
            tblInfoCapDo.ResumeLayout(false);
            tblInfoCapDo.PerformLayout();
            tblInfoHocPhi.ResumeLayout(false);
            tblInfoHocPhi.PerformLayout();
            tblInfoMoTa.ResumeLayout(false);
            tblInfoMoTa.PerformLayout();
            tblInfoAnh_MaKH.ResumeLayout(false);
            tblInfoMaKhoaHoc.ResumeLayout(false);
            tblInfoMaKhoaHoc.PerformLayout();
            flpAnhDaiDien.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picAnhDaiDien).EndInit();
            tblFooter.ResumeLayout(false);
            tplContentFooter.ResumeLayout(false);
            tplContentFooter.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tbl;
        private TableLayoutPanel tlpHeader;
        private Button btnSave;
        private Label lblChuY;
        private Label lblTitle;
        private Button btnReset;
        private Button btnBack;
        private TableLayoutPanel tblMainContent;
        private TableLayoutPanel tblContentTop;
        private TableLayoutPanel tblInfoContainer;
        private TableLayoutPanel tblInfoTop;
        private TableLayoutPanel tblInfoCapDo;
        private Label lblCapDo;
        private ComboBox cboCapDo;
        private TableLayoutPanel tblInfoHocPhi;
        private Label lblHocPhi;
        private TextBox txtHocPhi;
        private TableLayoutPanel tblInfoMoTa;
        private Label lblMoTaKhoaHoc;
        private TextBox txtMoTaKhoaHoc;
        private TableLayoutPanel tblFooter;
        private TableLayoutPanel tplContentFooter;
        private TableLayoutPanel tplInfoLoaiKyNang;
        private Label lblLoaiKyNang;
        private ComboBox cboLoaiKyNang;
        private TableLayoutPanel tblInfoAnh_MaKH;
        private TableLayoutPanel tblInfoMaKhoaHoc;
        private Label lblMaKhoaHoc;
        private TextBox txtMaKhoaHoc;
        private FlowLayoutPanel flpAnhDaiDien;
        private PictureBox picAnhDaiDien;
        private Button btnTaiAnhLen;
        private TableLayoutPanel tblInfoTenKhoaHoc;
        private Label lblTenKhoaHoc;
        private TextBox txtTenKhoaHoc;
    }
}
