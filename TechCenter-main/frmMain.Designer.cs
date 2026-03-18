namespace TechCenter_main
{
    partial class frmMain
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            panelDongMo = new Panel();
            lblMinimize = new Label();
            lblClose = new Label();
            panelSidebar = new Panel();
            flowSidebarButtons = new FlowLayoutPanel();
            btnTrangChu = new Button();
            btnDangKyKhoaHoc = new Button();
            btnKhoaHoc = new Button();
            btnLopHoc = new Button();
            btnGiaoVien = new Button();
            btnHocVien = new Button();
            btnKhuyenMai = new Button();
            btnChungChi = new Button();
            btnKetQuaHocTap = new Button();
            btnBienLai = new Button();
            panelFooterSidebar = new Panel();
            flowLayoutPanelFooter = new FlowLayoutPanel();
            btnTaiKhoan = new Button();
            btnDangXuat = new Button();
            panelFooterDivider = new Panel();
            panelHeaderSidebar = new Panel();
            panelDivider = new Panel();
            lblTime = new Label();
            lblLogo = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            panelContent = new Panel();
            panelDongMo.SuspendLayout();
            panelSidebar.SuspendLayout();
            flowSidebarButtons.SuspendLayout();
            panelFooterSidebar.SuspendLayout();
            flowLayoutPanelFooter.SuspendLayout();
            panelHeaderSidebar.SuspendLayout();
            SuspendLayout();
            // 
            // panelDongMo
            // 
            panelDongMo.BackColor = Color.MistyRose;
            panelDongMo.Controls.Add(lblMinimize);
            panelDongMo.Controls.Add(lblClose);
            panelDongMo.Dock = DockStyle.Top;
            panelDongMo.Location = new Point(0, 0);
            panelDongMo.Name = "panelDongMo";
            panelDongMo.Size = new Size(1228, 44);
            panelDongMo.TabIndex = 0;
            // 
            // lblMinimize
            // 
            lblMinimize.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblMinimize.Cursor = Cursors.Hand;
            lblMinimize.Font = new Font("Segoe UI", 12F);
            lblMinimize.Location = new Point(1141, 6);
            lblMinimize.Name = "lblMinimize";
            lblMinimize.Size = new Size(40, 32);
            lblMinimize.TabIndex = 2;
            lblMinimize.Text = "—";
            lblMinimize.Click += lblMinimize_Click;
            lblMinimize.MouseDown += lblMinimize_MouseDown;
            lblMinimize.MouseEnter += lblMinimize_MouseEnter;
            lblMinimize.MouseLeave += lblMinimize_MouseLeave;
            // 
            // lblClose
            // 
            lblClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblClose.Cursor = Cursors.Hand;
            lblClose.Font = new Font("Segoe UI", 12F);
            lblClose.Location = new Point(1185, 6);
            lblClose.Margin = new Padding(0);
            lblClose.Name = "lblClose";
            lblClose.Size = new Size(40, 32);
            lblClose.TabIndex = 1;
            lblClose.Text = "X";
            lblClose.TextAlign = ContentAlignment.MiddleCenter;
            lblClose.Click += lblClose_Click;
            lblClose.MouseDown += lblClose_MouseDown;
            lblClose.MouseEnter += lblClose_MouseEnter;
            lblClose.MouseLeave += lblClose_MouseLeave;
            // 
            // panelSidebar
            // 
            panelSidebar.BackColor = Color.FromArgb(44, 62, 80);
            panelSidebar.Controls.Add(flowSidebarButtons);
            panelSidebar.Controls.Add(panelFooterSidebar);
            panelSidebar.Controls.Add(panelHeaderSidebar);
            panelSidebar.Dock = DockStyle.Left;
            panelSidebar.Location = new Point(0, 44);
            panelSidebar.Name = "panelSidebar";
            panelSidebar.Size = new Size(220, 940);
            panelSidebar.TabIndex = 1;
            // 
            // flowSidebarButtons
            // 
            flowSidebarButtons.AutoScroll = true;
            flowSidebarButtons.Controls.Add(btnTrangChu);
            flowSidebarButtons.Controls.Add(btnDangKyKhoaHoc);
            flowSidebarButtons.Controls.Add(btnKhoaHoc);
            flowSidebarButtons.Controls.Add(btnLopHoc);
            flowSidebarButtons.Controls.Add(btnGiaoVien);
            flowSidebarButtons.Controls.Add(btnHocVien);
            flowSidebarButtons.Controls.Add(btnKhuyenMai);
            flowSidebarButtons.Controls.Add(btnChungChi);
            flowSidebarButtons.Controls.Add(btnKetQuaHocTap);
            flowSidebarButtons.Controls.Add(btnBienLai);
            flowSidebarButtons.Dock = DockStyle.Fill;
            flowSidebarButtons.FlowDirection = FlowDirection.TopDown;
            flowSidebarButtons.Location = new Point(0, 114);
            flowSidebarButtons.Margin = new Padding(0);
            flowSidebarButtons.Name = "flowSidebarButtons";
            flowSidebarButtons.Size = new Size(220, 686);
            flowSidebarButtons.TabIndex = 2;
            flowSidebarButtons.WrapContents = false;
            // 
            // btnTrangChu
            // 
            btnTrangChu.Cursor = Cursors.Hand;
            btnTrangChu.FlatAppearance.BorderSize = 0;
            btnTrangChu.FlatStyle = FlatStyle.Flat;
            btnTrangChu.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnTrangChu.ForeColor = Color.White;
            btnTrangChu.Image = Properties.Resources.icons8_home_25;
            btnTrangChu.ImageAlign = ContentAlignment.MiddleLeft;
            btnTrangChu.Location = new Point(0, 10);
            btnTrangChu.Margin = new Padding(0, 10, 0, 5);
            btnTrangChu.Name = "btnTrangChu";
            btnTrangChu.Size = new Size(200, 55);
            btnTrangChu.TabIndex = 14;
            btnTrangChu.Text = "Trang chủ";
            btnTrangChu.UseVisualStyleBackColor = true;
            btnTrangChu.Click += btnTrangChu_Click;
            // 
            // btnDangKyKhoaHoc
            // 
            btnDangKyKhoaHoc.Cursor = Cursors.Hand;
            btnDangKyKhoaHoc.FlatAppearance.BorderSize = 0;
            btnDangKyKhoaHoc.FlatStyle = FlatStyle.Flat;
            btnDangKyKhoaHoc.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnDangKyKhoaHoc.ForeColor = Color.White;
            btnDangKyKhoaHoc.Image = Properties.Resources.icons8_sign_up_25;
            btnDangKyKhoaHoc.ImageAlign = ContentAlignment.MiddleLeft;
            btnDangKyKhoaHoc.Location = new Point(0, 75);
            btnDangKyKhoaHoc.Margin = new Padding(0, 5, 0, 5);
            btnDangKyKhoaHoc.Name = "btnDangKyKhoaHoc";
            btnDangKyKhoaHoc.Size = new Size(200, 55);
            btnDangKyKhoaHoc.TabIndex = 22;
            btnDangKyKhoaHoc.Text = "Đăng ký khóa học";
            btnDangKyKhoaHoc.UseVisualStyleBackColor = true;
            btnDangKyKhoaHoc.Click += btnDangKyKhoaHoc_Click;
            // 
            // btnKhoaHoc
            // 
            btnKhoaHoc.Cursor = Cursors.Hand;
            btnKhoaHoc.FlatAppearance.BorderSize = 0;
            btnKhoaHoc.FlatStyle = FlatStyle.Flat;
            btnKhoaHoc.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnKhoaHoc.ForeColor = Color.White;
            btnKhoaHoc.Image = Properties.Resources.icons8_course_assign_25;
            btnKhoaHoc.ImageAlign = ContentAlignment.MiddleLeft;
            btnKhoaHoc.Location = new Point(0, 140);
            btnKhoaHoc.Margin = new Padding(0, 5, 0, 5);
            btnKhoaHoc.Name = "btnKhoaHoc";
            btnKhoaHoc.Size = new Size(200, 55);
            btnKhoaHoc.TabIndex = 17;
            btnKhoaHoc.Text = "Khóa học";
            btnKhoaHoc.UseVisualStyleBackColor = true;
            btnKhoaHoc.Click += btnKhoaHoc_Click;
            // 
            // btnLopHoc
            // 
            btnLopHoc.Cursor = Cursors.Hand;
            btnLopHoc.FlatAppearance.BorderSize = 0;
            btnLopHoc.FlatStyle = FlatStyle.Flat;
            btnLopHoc.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnLopHoc.ForeColor = Color.White;
            btnLopHoc.Image = Properties.Resources.icons8_classroom_25;
            btnLopHoc.ImageAlign = ContentAlignment.MiddleLeft;
            btnLopHoc.Location = new Point(0, 205);
            btnLopHoc.Margin = new Padding(0, 5, 0, 5);
            btnLopHoc.Name = "btnLopHoc";
            btnLopHoc.Size = new Size(200, 55);
            btnLopHoc.TabIndex = 18;
            btnLopHoc.Text = "Lớp học";
            btnLopHoc.UseVisualStyleBackColor = true;
            btnLopHoc.Click += btnLopHoc_Click;
            // 
            // btnGiaoVien
            // 
            btnGiaoVien.Cursor = Cursors.Hand;
            btnGiaoVien.FlatAppearance.BorderSize = 0;
            btnGiaoVien.FlatStyle = FlatStyle.Flat;
            btnGiaoVien.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnGiaoVien.ForeColor = Color.White;
            btnGiaoVien.Image = Properties.Resources.icons8_teacher_25;
            btnGiaoVien.ImageAlign = ContentAlignment.MiddleLeft;
            btnGiaoVien.Location = new Point(0, 270);
            btnGiaoVien.Margin = new Padding(0, 5, 0, 5);
            btnGiaoVien.Name = "btnGiaoVien";
            btnGiaoVien.Size = new Size(200, 55);
            btnGiaoVien.TabIndex = 16;
            btnGiaoVien.Text = "Giáo viên";
            btnGiaoVien.UseVisualStyleBackColor = true;
            btnGiaoVien.Click += btnGiaoVien_Click;
            // 
            // btnHocVien
            // 
            btnHocVien.Cursor = Cursors.Hand;
            btnHocVien.FlatAppearance.BorderSize = 0;
            btnHocVien.FlatStyle = FlatStyle.Flat;
            btnHocVien.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnHocVien.ForeColor = Color.White;
            btnHocVien.Image = Properties.Resources.icons8_student_25;
            btnHocVien.ImageAlign = ContentAlignment.MiddleLeft;
            btnHocVien.Location = new Point(0, 335);
            btnHocVien.Margin = new Padding(0, 5, 0, 5);
            btnHocVien.Name = "btnHocVien";
            btnHocVien.Size = new Size(200, 55);
            btnHocVien.TabIndex = 15;
            btnHocVien.Text = "Học viên";
            btnHocVien.UseVisualStyleBackColor = true;
            btnHocVien.Click += btnHocVien_Click;
            // 
            // btnKhuyenMai
            // 
            btnKhuyenMai.Cursor = Cursors.Hand;
            btnKhuyenMai.FlatAppearance.BorderSize = 0;
            btnKhuyenMai.FlatStyle = FlatStyle.Flat;
            btnKhuyenMai.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnKhuyenMai.ForeColor = Color.White;
            btnKhuyenMai.Image = Properties.Resources.icons8_promotion_25;
            btnKhuyenMai.ImageAlign = ContentAlignment.MiddleLeft;
            btnKhuyenMai.Location = new Point(0, 400);
            btnKhuyenMai.Margin = new Padding(0, 5, 0, 5);
            btnKhuyenMai.Name = "btnKhuyenMai";
            btnKhuyenMai.Size = new Size(200, 55);
            btnKhuyenMai.TabIndex = 19;
            btnKhuyenMai.Text = "Khuyến mãi";
            btnKhuyenMai.UseVisualStyleBackColor = true;
            btnKhuyenMai.Click += btnKhuyenMai_Click;
            // 
            // btnChungChi
            // 
            btnChungChi.Cursor = Cursors.Hand;
            btnChungChi.FlatAppearance.BorderSize = 0;
            btnChungChi.FlatStyle = FlatStyle.Flat;
            btnChungChi.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnChungChi.ForeColor = Color.White;
            btnChungChi.Image = Properties.Resources.icons8_certification_25;
            btnChungChi.ImageAlign = ContentAlignment.MiddleLeft;
            btnChungChi.Location = new Point(0, 465);
            btnChungChi.Margin = new Padding(0, 5, 0, 5);
            btnChungChi.Name = "btnChungChi";
            btnChungChi.Size = new Size(200, 55);
            btnChungChi.TabIndex = 21;
            btnChungChi.Text = "Chứng chỉ";
            btnChungChi.UseVisualStyleBackColor = true;
            btnChungChi.Visible = false;
            // 
            // btnKetQuaHocTap
            // 
            btnKetQuaHocTap.Cursor = Cursors.Hand;
            btnKetQuaHocTap.FlatAppearance.BorderSize = 0;
            btnKetQuaHocTap.FlatStyle = FlatStyle.Flat;
            btnKetQuaHocTap.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnKetQuaHocTap.ForeColor = Color.White;
            btnKetQuaHocTap.Image = Properties.Resources.icons8_study_25;
            btnKetQuaHocTap.ImageAlign = ContentAlignment.MiddleLeft;
            btnKetQuaHocTap.Location = new Point(0, 530);
            btnKetQuaHocTap.Margin = new Padding(0, 5, 0, 5);
            btnKetQuaHocTap.Name = "btnKetQuaHocTap";
            btnKetQuaHocTap.Size = new Size(200, 55);
            btnKetQuaHocTap.TabIndex = 20;
            btnKetQuaHocTap.Text = "Kết quả học tập";
            btnKetQuaHocTap.UseVisualStyleBackColor = true;
            btnKetQuaHocTap.Click += btnKetQuaHocTap_Click;
            // 
            // btnBienLai
            // 
            btnBienLai.Cursor = Cursors.Hand;
            btnBienLai.FlatAppearance.BorderSize = 0;
            btnBienLai.FlatStyle = FlatStyle.Flat;
            btnBienLai.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnBienLai.ForeColor = Color.White;
            btnBienLai.Image = Properties.Resources.icons8_bill_25;
            btnBienLai.ImageAlign = ContentAlignment.MiddleLeft;
            btnBienLai.Location = new Point(0, 595);
            btnBienLai.Margin = new Padding(0, 5, 0, 5);
            btnBienLai.Name = "btnBienLai";
            btnBienLai.Size = new Size(200, 55);
            btnBienLai.TabIndex = 23;
            btnBienLai.Text = "Biên lai học phí";
            btnBienLai.UseVisualStyleBackColor = true;
            btnBienLai.Click += btnBienLai_Click;
            // 
            // panelFooterSidebar
            // 
            panelFooterSidebar.Controls.Add(flowLayoutPanelFooter);
            panelFooterSidebar.Controls.Add(panelFooterDivider);
            panelFooterSidebar.Dock = DockStyle.Bottom;
            panelFooterSidebar.Location = new Point(0, 800);
            panelFooterSidebar.Name = "panelFooterSidebar";
            panelFooterSidebar.Size = new Size(220, 140);
            panelFooterSidebar.TabIndex = 1;
            // 
            // flowLayoutPanelFooter
            // 
            flowLayoutPanelFooter.Controls.Add(btnTaiKhoan);
            flowLayoutPanelFooter.Controls.Add(btnDangXuat);
            flowLayoutPanelFooter.Dock = DockStyle.Fill;
            flowLayoutPanelFooter.Location = new Point(0, 1);
            flowLayoutPanelFooter.Name = "flowLayoutPanelFooter";
            flowLayoutPanelFooter.Size = new Size(220, 139);
            flowLayoutPanelFooter.TabIndex = 2;
            // 
            // btnTaiKhoan
            // 
            btnTaiKhoan.Cursor = Cursors.Hand;
            btnTaiKhoan.FlatAppearance.BorderSize = 0;
            btnTaiKhoan.FlatStyle = FlatStyle.Flat;
            btnTaiKhoan.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnTaiKhoan.ForeColor = Color.White;
            btnTaiKhoan.Image = Properties.Resources.icons8_account_24;
            btnTaiKhoan.ImageAlign = ContentAlignment.MiddleLeft;
            btnTaiKhoan.Location = new Point(0, 10);
            btnTaiKhoan.Margin = new Padding(0, 10, 0, 5);
            btnTaiKhoan.Name = "btnTaiKhoan";
            btnTaiKhoan.Size = new Size(217, 55);
            btnTaiKhoan.TabIndex = 15;
            btnTaiKhoan.Text = "Tài khoản";
            btnTaiKhoan.UseVisualStyleBackColor = true;
            btnTaiKhoan.Click += btnTaiKhoan_Click;
            // 
            // btnDangXuat
            // 
            btnDangXuat.Cursor = Cursors.Hand;
            btnDangXuat.FlatAppearance.BorderSize = 0;
            btnDangXuat.FlatStyle = FlatStyle.Flat;
            btnDangXuat.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnDangXuat.ForeColor = Color.White;
            btnDangXuat.Image = Properties.Resources.icons8_logout_25;
            btnDangXuat.ImageAlign = ContentAlignment.MiddleLeft;
            btnDangXuat.Location = new Point(0, 75);
            btnDangXuat.Margin = new Padding(0, 5, 0, 0);
            btnDangXuat.Name = "btnDangXuat";
            btnDangXuat.Size = new Size(217, 55);
            btnDangXuat.TabIndex = 16;
            btnDangXuat.Text = "Đăng xuất";
            btnDangXuat.UseVisualStyleBackColor = true;
            btnDangXuat.Click += btnDangXuat_Click;
            // 
            // panelFooterDivider
            // 
            panelFooterDivider.BackColor = Color.FromArgb(60, 70, 80);
            panelFooterDivider.Dock = DockStyle.Top;
            panelFooterDivider.Location = new Point(0, 0);
            panelFooterDivider.Name = "panelFooterDivider";
            panelFooterDivider.Size = new Size(220, 1);
            panelFooterDivider.TabIndex = 0;
            // 
            // panelHeaderSidebar
            // 
            panelHeaderSidebar.BackColor = Color.FromArgb(34, 47, 60);
            panelHeaderSidebar.Controls.Add(panelDivider);
            panelHeaderSidebar.Controls.Add(lblTime);
            panelHeaderSidebar.Controls.Add(lblLogo);
            panelHeaderSidebar.Dock = DockStyle.Top;
            panelHeaderSidebar.Location = new Point(0, 0);
            panelHeaderSidebar.Margin = new Padding(3, 3, 3, 10);
            panelHeaderSidebar.Name = "panelHeaderSidebar";
            panelHeaderSidebar.Size = new Size(220, 114);
            panelHeaderSidebar.TabIndex = 0;
            // 
            // panelDivider
            // 
            panelDivider.BackColor = Color.FromArgb(60, 70, 80);
            panelDivider.Dock = DockStyle.Bottom;
            panelDivider.Location = new Point(0, 113);
            panelDivider.Name = "panelDivider";
            panelDivider.Size = new Size(220, 1);
            panelDivider.TabIndex = 0;
            // 
            // lblTime
            // 
            lblTime.Dock = DockStyle.Top;
            lblTime.Font = new Font("Segoe UI", 14F);
            lblTime.ForeColor = Color.LightGray;
            lblTime.Location = new Point(0, 60);
            lblTime.Name = "lblTime";
            lblTime.Size = new Size(220, 40);
            lblTime.TabIndex = 2;
            lblTime.Text = "Giờ ";
            lblTime.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblLogo
            // 
            lblLogo.Dock = DockStyle.Top;
            lblLogo.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblLogo.ForeColor = Color.White;
            lblLogo.Location = new Point(0, 0);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(220, 60);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "TechCenter";
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;
            lblLogo.Click += lblLogo_Click;
            // 
            // timer1
            // 
            timer1.Tick += timer1_Tick;
            // 
            // panelContent
            // 
            panelContent.BackColor = Color.White;
            panelContent.Dock = DockStyle.Fill;
            panelContent.Location = new Point(220, 44);
            panelContent.Name = "panelContent";
            panelContent.Size = new Size(1008, 940);
            panelContent.TabIndex = 2;
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1228, 984);
            Controls.Add(panelContent);
            Controls.Add(panelSidebar);
            Controls.Add(panelDongMo);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmMain";
            Text = "frmLogin";
            WindowState = FormWindowState.Maximized;
            FormClosing += frmMain_FormClosing;
            Load += frmMain_Load;
            panelDongMo.ResumeLayout(false);
            panelSidebar.ResumeLayout(false);
            flowSidebarButtons.ResumeLayout(false);
            panelFooterSidebar.ResumeLayout(false);
            flowLayoutPanelFooter.ResumeLayout(false);
            panelHeaderSidebar.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelDongMo;
        private Panel panelSidebar;
        private Panel panelHeaderSidebar;
        private Label lblLogo;
        private Label lblTime;
        private System.Windows.Forms.Timer timer1;
        private Panel panelFooterSidebar;
        private Panel panelContent;
        private Panel panelDivider;
        private Panel panelFooterDivider;
        private FlowLayoutPanel flowSidebarButtons;
        private Button btnKetQuaHocTap;
        private Button btnKhuyenMai;
        private Button btnLopHoc;
        private Button btnKhoaHoc;
        private Button btnGiaoVien;
        private Button btnHocVien;
        private Button btnTrangChu;
        private FlowLayoutPanel flowLayoutPanelFooter;
        private Button btnTaiKhoan;
        private Button btnDangXuat;
        private Button btnChungChi;
        private Label lblClose;
        private Label lblMinimize;
        private Button btnDangKyKhoaHoc;
        private Button btnBienLai;
    }
}