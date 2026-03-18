namespace TechCenter_main.UserControls.UuDaiUC
{
    partial class UC_ThemUuDai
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
            tblContentTop = new TableLayoutPanel();
            tblSoLuotToiDa = new TableLayoutPanel();
            lblSoLuotToiDa = new Label();
            txtSoLuotToiDa = new TextBox();
            tblInfoPhanTramApDung = new TableLayoutPanel();
            lblEmail = new Label();
            txtPhanTram = new TextBox();
            tblInfoNgayBatDau = new TableLayoutPanel();
            dtpNgayBatDau = new DateTimePicker();
            lblGioiTinh = new Label();
            tblInfoNgayKetThuc = new TableLayoutPanel();
            dtpNgayKetThuc = new DateTimePicker();
            lblNgaySinh = new Label();
            tblTenCTUD = new TableLayoutPanel();
            lblTenCTUD = new Label();
            txtTenCTUD = new TextBox();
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
            tblContentTop.SuspendLayout();
            tblSoLuotToiDa.SuspendLayout();
            tblInfoPhanTramApDung.SuspendLayout();
            tblInfoNgayBatDau.SuspendLayout();
            tblInfoNgayKetThuc.SuspendLayout();
            tblTenCTUD.SuspendLayout();
            tbl.SuspendLayout();
            tblHeader.SuspendLayout();
            tblMainContent.SuspendLayout();
            tblFooter.SuspendLayout();
            tplContentFooter.SuspendLayout();
            SuspendLayout();
            // 
            // tblContentTop
            // 
            tblContentTop.ColumnCount = 1;
            tblContentTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblContentTop.Controls.Add(tblSoLuotToiDa, 0, 4);
            tblContentTop.Controls.Add(tblInfoPhanTramApDung, 0, 1);
            tblContentTop.Controls.Add(tblInfoNgayBatDau, 0, 2);
            tblContentTop.Controls.Add(tblInfoNgayKetThuc, 0, 3);
            tblContentTop.Controls.Add(tblTenCTUD, 0, 0);
            tblContentTop.Dock = DockStyle.Fill;
            tblContentTop.Location = new Point(3, 10);
            tblContentTop.Margin = new Padding(3, 10, 3, 3);
            tblContentTop.Name = "tblContentTop";
            tblContentTop.RowCount = 5;
            tblContentTop.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tblContentTop.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tblContentTop.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tblContentTop.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tblContentTop.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tblContentTop.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tblContentTop.Size = new Size(1083, 570);
            tblContentTop.TabIndex = 0;
            // 
            // tblSoLuotToiDa
            // 
            tblSoLuotToiDa.ColumnCount = 1;
            tblSoLuotToiDa.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblSoLuotToiDa.Controls.Add(lblSoLuotToiDa, 0, 0);
            tblSoLuotToiDa.Controls.Add(txtSoLuotToiDa, 0, 1);
            tblSoLuotToiDa.Dock = DockStyle.Fill;
            tblSoLuotToiDa.Font = new Font("Segoe UI", 12F);
            tblSoLuotToiDa.Location = new Point(3, 459);
            tblSoLuotToiDa.Name = "tblSoLuotToiDa";
            tblSoLuotToiDa.RowCount = 2;
            tblSoLuotToiDa.RowStyles.Add(new RowStyle());
            tblSoLuotToiDa.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblSoLuotToiDa.Size = new Size(1077, 108);
            tblSoLuotToiDa.TabIndex = 18;
            // 
            // lblSoLuotToiDa
            // 
            lblSoLuotToiDa.AutoSize = true;
            lblSoLuotToiDa.BackColor = Color.Transparent;
            lblSoLuotToiDa.Dock = DockStyle.Fill;
            lblSoLuotToiDa.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblSoLuotToiDa.ForeColor = Color.FromArgb(60, 60, 60);
            lblSoLuotToiDa.Location = new Point(10, 10);
            lblSoLuotToiDa.Margin = new Padding(10);
            lblSoLuotToiDa.Name = "lblSoLuotToiDa";
            lblSoLuotToiDa.Size = new Size(1057, 38);
            lblSoLuotToiDa.TabIndex = 4;
            lblSoLuotToiDa.Text = "Số lượt tối đa";
            // 
            // txtSoLuotToiDa
            // 
            txtSoLuotToiDa.Cursor = Cursors.IBeam;
            txtSoLuotToiDa.Dock = DockStyle.Fill;
            txtSoLuotToiDa.Font = new Font("Segoe UI", 12F);
            txtSoLuotToiDa.Location = new Point(10, 68);
            txtSoLuotToiDa.Margin = new Padding(10);
            txtSoLuotToiDa.Name = "txtSoLuotToiDa";
            txtSoLuotToiDa.PlaceholderText = "Số lượt tối đa";
            txtSoLuotToiDa.Size = new Size(1057, 39);
            txtSoLuotToiDa.TabIndex = 1;
            // 
            // tblInfoPhanTramApDung
            // 
            tblInfoPhanTramApDung.ColumnCount = 1;
            tblInfoPhanTramApDung.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblInfoPhanTramApDung.Controls.Add(lblEmail, 0, 0);
            tblInfoPhanTramApDung.Controls.Add(txtPhanTram, 0, 1);
            tblInfoPhanTramApDung.Dock = DockStyle.Fill;
            tblInfoPhanTramApDung.Font = new Font("Segoe UI", 12F);
            tblInfoPhanTramApDung.Location = new Point(3, 117);
            tblInfoPhanTramApDung.Name = "tblInfoPhanTramApDung";
            tblInfoPhanTramApDung.RowCount = 2;
            tblInfoPhanTramApDung.RowStyles.Add(new RowStyle());
            tblInfoPhanTramApDung.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblInfoPhanTramApDung.Size = new Size(1077, 108);
            tblInfoPhanTramApDung.TabIndex = 13;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.BackColor = Color.Transparent;
            lblEmail.Dock = DockStyle.Fill;
            lblEmail.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblEmail.ForeColor = Color.FromArgb(60, 60, 60);
            lblEmail.Location = new Point(10, 10);
            lblEmail.Margin = new Padding(10);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(1057, 38);
            lblEmail.TabIndex = 4;
            lblEmail.Text = "Phần trăm áp dụng";
            // 
            // txtPhanTram
            // 
            txtPhanTram.Cursor = Cursors.IBeam;
            txtPhanTram.Dock = DockStyle.Fill;
            txtPhanTram.Font = new Font("Segoe UI", 12F);
            txtPhanTram.Location = new Point(10, 68);
            txtPhanTram.Margin = new Padding(10);
            txtPhanTram.Name = "txtPhanTram";
            txtPhanTram.PlaceholderText = "%";
            txtPhanTram.Size = new Size(1057, 39);
            txtPhanTram.TabIndex = 1;
            // 
            // tblInfoNgayBatDau
            // 
            tblInfoNgayBatDau.ColumnCount = 1;
            tblInfoNgayBatDau.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblInfoNgayBatDau.Controls.Add(dtpNgayBatDau, 0, 1);
            tblInfoNgayBatDau.Controls.Add(lblGioiTinh, 0, 0);
            tblInfoNgayBatDau.Dock = DockStyle.Fill;
            tblInfoNgayBatDau.Location = new Point(3, 231);
            tblInfoNgayBatDau.Name = "tblInfoNgayBatDau";
            tblInfoNgayBatDau.RowCount = 2;
            tblInfoNgayBatDau.RowStyles.Add(new RowStyle());
            tblInfoNgayBatDau.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblInfoNgayBatDau.Size = new Size(1077, 108);
            tblInfoNgayBatDau.TabIndex = 15;
            // 
            // dtpNgayBatDau
            // 
            dtpNgayBatDau.CalendarFont = new Font("Segoe UI", 10F);
            dtpNgayBatDau.Cursor = Cursors.Hand;
            dtpNgayBatDau.Dock = DockStyle.Fill;
            dtpNgayBatDau.Font = new Font("Segoe UI", 12F);
            dtpNgayBatDau.Location = new Point(10, 68);
            dtpNgayBatDau.Margin = new Padding(10);
            dtpNgayBatDau.Name = "dtpNgayBatDau";
            dtpNgayBatDau.Size = new Size(1057, 39);
            dtpNgayBatDau.TabIndex = 11;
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
            lblGioiTinh.Size = new Size(1057, 38);
            lblGioiTinh.TabIndex = 8;
            lblGioiTinh.Text = "Ngày bắt đầu";
            lblGioiTinh.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tblInfoNgayKetThuc
            // 
            tblInfoNgayKetThuc.ColumnCount = 1;
            tblInfoNgayKetThuc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblInfoNgayKetThuc.Controls.Add(dtpNgayKetThuc, 0, 1);
            tblInfoNgayKetThuc.Controls.Add(lblNgaySinh, 0, 0);
            tblInfoNgayKetThuc.Dock = DockStyle.Fill;
            tblInfoNgayKetThuc.Location = new Point(3, 345);
            tblInfoNgayKetThuc.Name = "tblInfoNgayKetThuc";
            tblInfoNgayKetThuc.RowCount = 2;
            tblInfoNgayKetThuc.RowStyles.Add(new RowStyle());
            tblInfoNgayKetThuc.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblInfoNgayKetThuc.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tblInfoNgayKetThuc.Size = new Size(1077, 108);
            tblInfoNgayKetThuc.TabIndex = 16;
            // 
            // dtpNgayKetThuc
            // 
            dtpNgayKetThuc.CalendarFont = new Font("Segoe UI", 10F);
            dtpNgayKetThuc.Cursor = Cursors.Hand;
            dtpNgayKetThuc.Dock = DockStyle.Fill;
            dtpNgayKetThuc.Font = new Font("Segoe UI", 12F);
            dtpNgayKetThuc.Location = new Point(10, 68);
            dtpNgayKetThuc.Margin = new Padding(10);
            dtpNgayKetThuc.Name = "dtpNgayKetThuc";
            dtpNgayKetThuc.Size = new Size(1057, 39);
            dtpNgayKetThuc.TabIndex = 11;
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
            lblNgaySinh.Size = new Size(1057, 38);
            lblNgaySinh.TabIndex = 8;
            lblNgaySinh.Text = "Ngày kết thúc";
            lblNgaySinh.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tblTenCTUD
            // 
            tblTenCTUD.ColumnCount = 1;
            tblTenCTUD.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblTenCTUD.Controls.Add(lblTenCTUD, 0, 0);
            tblTenCTUD.Controls.Add(txtTenCTUD, 0, 1);
            tblTenCTUD.Dock = DockStyle.Fill;
            tblTenCTUD.Font = new Font("Segoe UI", 12F);
            tblTenCTUD.Location = new Point(3, 3);
            tblTenCTUD.Name = "tblTenCTUD";
            tblTenCTUD.RowCount = 2;
            tblTenCTUD.RowStyles.Add(new RowStyle());
            tblTenCTUD.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblTenCTUD.Size = new Size(1077, 108);
            tblTenCTUD.TabIndex = 17;
            // 
            // lblTenCTUD
            // 
            lblTenCTUD.AutoSize = true;
            lblTenCTUD.BackColor = Color.Transparent;
            lblTenCTUD.Dock = DockStyle.Fill;
            lblTenCTUD.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTenCTUD.ForeColor = Color.FromArgb(60, 60, 60);
            lblTenCTUD.Location = new Point(10, 10);
            lblTenCTUD.Margin = new Padding(10);
            lblTenCTUD.Name = "lblTenCTUD";
            lblTenCTUD.Size = new Size(1057, 38);
            lblTenCTUD.TabIndex = 4;
            lblTenCTUD.Text = "Chương trình ưu đãi";
            // 
            // txtTenCTUD
            // 
            txtTenCTUD.Cursor = Cursors.IBeam;
            txtTenCTUD.Dock = DockStyle.Fill;
            txtTenCTUD.Font = new Font("Segoe UI", 12F);
            txtTenCTUD.Location = new Point(10, 68);
            txtTenCTUD.Margin = new Padding(10);
            txtTenCTUD.Name = "txtTenCTUD";
            txtTenCTUD.PlaceholderText = "Tên chương trình ưu đãi";
            txtTenCTUD.Size = new Size(1057, 39);
            txtTenCTUD.TabIndex = 1;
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
            tbl.Size = new Size(1109, 829);
            tbl.TabIndex = 2;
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
            tblHeader.Size = new Size(1103, 74);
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
            lblTitle.Size = new Size(259, 54);
            lblTitle.TabIndex = 4;
            lblTitle.Text = "THÊM ƯU ĐÃI";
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
            tblMainContent.RowStyles.Add(new RowStyle(SizeType.Percent, 80F));
            tblMainContent.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tblMainContent.Size = new Size(1089, 729);
            tblMainContent.TabIndex = 1;
            // 
            // tblFooter
            // 
            tblFooter.BackColor = Color.White;
            tblFooter.ColumnCount = 1;
            tblFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblFooter.Controls.Add(tplContentFooter, 0, 0);
            tblFooter.Dock = DockStyle.Fill;
            tblFooter.Location = new Point(3, 593);
            tblFooter.Margin = new Padding(3, 10, 3, 3);
            tblFooter.Name = "tblFooter";
            tblFooter.RowCount = 2;
            tblFooter.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
            tblFooter.RowStyles.Add(new RowStyle());
            tblFooter.Size = new Size(1083, 133);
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
            tplContentFooter.Size = new Size(1083, 72);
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
            btnReset.Location = new Point(847, 20);
            btnReset.Margin = new Padding(3, 20, 20, 3);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(107, 49);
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
            btnBack.Location = new Point(726, 20);
            btnBack.Margin = new Padding(3, 20, 20, 3);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(98, 49);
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
            lblChuY.Size = new Size(693, 72);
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
            btnSave.Location = new Point(977, 20);
            btnSave.Margin = new Padding(3, 20, 20, 3);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(86, 49);
            btnSave.TabIndex = 9;
            btnSave.Text = "Lưu";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += lblSave_Click;
            // 
            // UC_ThemUuDai
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tbl);
            Name = "UC_ThemUuDai";
            Size = new Size(1109, 829);
            Load += UC_ThemUuDai_Load;
            tblContentTop.ResumeLayout(false);
            tblSoLuotToiDa.ResumeLayout(false);
            tblSoLuotToiDa.PerformLayout();
            tblInfoPhanTramApDung.ResumeLayout(false);
            tblInfoPhanTramApDung.PerformLayout();
            tblInfoNgayBatDau.ResumeLayout(false);
            tblInfoNgayBatDau.PerformLayout();
            tblInfoNgayKetThuc.ResumeLayout(false);
            tblInfoNgayKetThuc.PerformLayout();
            tblTenCTUD.ResumeLayout(false);
            tblTenCTUD.PerformLayout();
            tbl.ResumeLayout(false);
            tblHeader.ResumeLayout(false);
            tblHeader.PerformLayout();
            tblMainContent.ResumeLayout(false);
            tblFooter.ResumeLayout(false);
            tplContentFooter.ResumeLayout(false);
            tplContentFooter.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tblContentTop;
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
        private TableLayoutPanel tblInfoPhanTramApDung;
        private Label lblEmail;
        private TextBox txtPhanTram;
        private TableLayoutPanel tblInfoNgayBatDau;
        private DateTimePicker dtpNgayBatDau;
        private Label lblGioiTinh;
        private TableLayoutPanel tblInfoNgayKetThuc;
        private DateTimePicker dtpNgayKetThuc;
        private Label lblNgaySinh;
        private TableLayoutPanel tblTenCTUD;
        private Label lblTenCTUD;
        private TextBox txtTenCTUD;
        private TableLayoutPanel tblSoLuotToiDa;
        private Label lblSoLuotToiDa;
        private TextBox txtSoLuotToiDa;
    }
}
