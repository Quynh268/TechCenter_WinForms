namespace TechCenter_main
{
    partial class frmLogin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmLogin));
            panelDongMo = new Panel();
            lblMinimize = new Label();
            lblClose = new Label();
            tableLayoutPanelFrm = new TableLayoutPanel();
            panel1 = new Panel();
            tableLayoutPanel1 = new TableLayoutPanel();
            panelLoginContent = new Panel();
            btnLogin = new Button();
            chkShowPassword = new CheckBox();
            panelPassword = new Panel();
            tableLayoutPanel3 = new TableLayoutPanel();
            txtPassword = new TextBox();
            picLoc = new PictureBox();
            panelUsername = new Panel();
            tableLayoutPanel2 = new TableLayoutPanel();
            txtUsername = new TextBox();
            picAvt = new PictureBox();
            picLogo = new PictureBox();
            panelDongMo.SuspendLayout();
            tableLayoutPanelFrm.SuspendLayout();
            panel1.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            panelLoginContent.SuspendLayout();
            panelPassword.SuspendLayout();
            tableLayoutPanel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLoc).BeginInit();
            panelUsername.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picAvt).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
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
            panelDongMo.Size = new Size(1093, 44);
            panelDongMo.TabIndex = 1;
            // 
            // lblMinimize
            // 
            lblMinimize.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblMinimize.Cursor = Cursors.Hand;
            lblMinimize.Font = new Font("Segoe UI", 12F);
            lblMinimize.Location = new Point(1007, 8);
            lblMinimize.Name = "lblMinimize";
            lblMinimize.Size = new Size(40, 32);
            lblMinimize.TabIndex = 4;
            lblMinimize.Text = "—";
            lblMinimize.Click += lblMinimize_Click;
            lblMinimize.MouseEnter += lblMinimize_MouseEnter;
            lblMinimize.MouseLeave += lblMinimize_MouseLeave;
            // 
            // lblClose
            // 
            lblClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblClose.Cursor = Cursors.Hand;
            lblClose.Font = new Font("Segoe UI", 12F);
            lblClose.Location = new Point(1051, 8);
            lblClose.Margin = new Padding(0);
            lblClose.Name = "lblClose";
            lblClose.Size = new Size(40, 32);
            lblClose.TabIndex = 3;
            lblClose.Text = "X";
            lblClose.TextAlign = ContentAlignment.MiddleCenter;
            lblClose.Click += lblClose_Click;
            lblClose.MouseEnter += lblClose_MouseEnter;
            lblClose.MouseLeave += lblClose_MouseLeave;
            // 
            // tableLayoutPanelFrm
            // 
            tableLayoutPanelFrm.BackgroundImage = (Image)resources.GetObject("tableLayoutPanelFrm.BackgroundImage");
            tableLayoutPanelFrm.ColumnCount = 2;
            tableLayoutPanelFrm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            tableLayoutPanelFrm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            tableLayoutPanelFrm.Controls.Add(panel1, 1, 0);
            tableLayoutPanelFrm.Dock = DockStyle.Fill;
            tableLayoutPanelFrm.Location = new Point(0, 44);
            tableLayoutPanelFrm.Name = "tableLayoutPanelFrm";
            tableLayoutPanelFrm.RowCount = 1;
            tableLayoutPanelFrm.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanelFrm.Size = new Size(1093, 701);
            tableLayoutPanelFrm.TabIndex = 2;
            // 
            // panel1
            // 
            panel1.Controls.Add(tableLayoutPanel1);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(604, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(486, 695);
            panel1.TabIndex = 1;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(panelLoginContent, 0, 1);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 3;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle());
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50.0000076F));
            tableLayoutPanel1.Size = new Size(486, 695);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // panelLoginContent
            // 
            panelLoginContent.Anchor = AnchorStyles.None;
            panelLoginContent.Controls.Add(btnLogin);
            panelLoginContent.Controls.Add(chkShowPassword);
            panelLoginContent.Controls.Add(panelPassword);
            panelLoginContent.Controls.Add(panelUsername);
            panelLoginContent.Controls.Add(picLogo);
            panelLoginContent.Location = new Point(68, 122);
            panelLoginContent.Margin = new Padding(0);
            panelLoginContent.Name = "panelLoginContent";
            panelLoginContent.Size = new Size(350, 450);
            panelLoginContent.TabIndex = 0;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(106, 90, 249);
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLogin.Location = new Point(36, 368);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(280, 45);
            btnLogin.TabIndex = 5;
            btnLogin.Text = "Đăng nhập";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // chkShowPassword
            // 
            chkShowPassword.AutoSize = true;
            chkShowPassword.Cursor = Cursors.Hand;
            chkShowPassword.Location = new Point(80, 313);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Size = new Size(178, 29);
            chkShowPassword.TabIndex = 4;
            chkShowPassword.Text = "Hiển thị mật khẩu";
            chkShowPassword.TextAlign = ContentAlignment.MiddleCenter;
            chkShowPassword.UseVisualStyleBackColor = true;
            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;
            // 
            // panelPassword
            // 
            panelPassword.BackColor = Color.LightGray;
            panelPassword.Controls.Add(tableLayoutPanel3);
            panelPassword.Location = new Point(36, 247);
            panelPassword.Name = "panelPassword";
            panelPassword.Size = new Size(280, 45);
            panelPassword.TabIndex = 3;
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.ColumnCount = 2;
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 35F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel3.Controls.Add(txtPassword, 0, 0);
            tableLayoutPanel3.Controls.Add(picLoc, 0, 0);
            tableLayoutPanel3.Dock = DockStyle.Fill;
            tableLayoutPanel3.Location = new Point(0, 0);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 1;
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel3.Size = new Size(280, 45);
            tableLayoutPanel3.TabIndex = 0;
            // 
            // txtPassword
            // 
            txtPassword.Anchor = AnchorStyles.None;
            txtPassword.BackColor = Color.LightGray;
            txtPassword.BorderStyle = BorderStyle.None;
            txtPassword.Cursor = Cursors.Hand;
            txtPassword.Font = new Font("Segoe UI", 10F);
            txtPassword.Location = new Point(38, 11);
            txtPassword.Margin = new Padding(3, 7, 3, 3);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "Mật khẩu";
            txtPassword.Size = new Size(239, 27);
            txtPassword.TabIndex = 4;
            txtPassword.UseSystemPasswordChar = true;
            txtPassword.TextChanged += txtPassword_TextChanged;
            // 
            // picLoc
            // 
            picLoc.Image = Properties.Resources.Forgot_Password_48px;
            picLoc.Location = new Point(10, 10);
            picLoc.Margin = new Padding(10, 10, 0, 0);
            picLoc.Name = "picLoc";
            picLoc.Size = new Size(25, 25);
            picLoc.SizeMode = PictureBoxSizeMode.Zoom;
            picLoc.TabIndex = 3;
            picLoc.TabStop = false;
            // 
            // panelUsername
            // 
            panelUsername.BackColor = Color.LightGray;
            panelUsername.Controls.Add(tableLayoutPanel2);
            panelUsername.Location = new Point(36, 182);
            panelUsername.Name = "panelUsername";
            panelUsername.Size = new Size(280, 45);
            panelUsername.TabIndex = 1;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 2;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 35F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.Controls.Add(txtUsername, 0, 0);
            tableLayoutPanel2.Controls.Add(picAvt, 0, 0);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(0, 0);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 1;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.Size = new Size(280, 45);
            tableLayoutPanel2.TabIndex = 0;
            // 
            // txtUsername
            // 
            txtUsername.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtUsername.BackColor = Color.LightGray;
            txtUsername.BorderStyle = BorderStyle.None;
            txtUsername.Cursor = Cursors.Hand;
            txtUsername.Font = new Font("Segoe UI", 10F);
            txtUsername.Location = new Point(38, 7);
            txtUsername.Margin = new Padding(3, 7, 3, 3);
            txtUsername.Multiline = true;
            txtUsername.Name = "txtUsername";
            txtUsername.PlaceholderText = "Tên đăng nhập";
            txtUsername.Size = new Size(239, 35);
            txtUsername.TabIndex = 4;
            // 
            // picAvt
            // 
            picAvt.Image = Properties.Resources.Businessman_52px;
            picAvt.Location = new Point(10, 10);
            picAvt.Margin = new Padding(10, 10, 0, 0);
            picAvt.Name = "picAvt";
            picAvt.Size = new Size(25, 25);
            picAvt.SizeMode = PictureBoxSizeMode.Zoom;
            picAvt.TabIndex = 2;
            picAvt.TabStop = false;
            // 
            // picLogo
            // 
            picLogo.Anchor = AnchorStyles.Top;
            picLogo.Image = Properties.Resources.debut;
            picLogo.Location = new Point(101, 0);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(157, 164);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 0;
            picLogo.TabStop = false;
            // 
            // frmLogin
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1093, 745);
            Controls.Add(tableLayoutPanelFrm);
            Controls.Add(panelDongMo);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmLogin";
            Load += frmLogin_Load;
            Resize += frmLogin_Resize;
            panelDongMo.ResumeLayout(false);
            tableLayoutPanelFrm.ResumeLayout(false);
            panel1.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            panelLoginContent.ResumeLayout(false);
            panelLoginContent.PerformLayout();
            panelPassword.ResumeLayout(false);
            tableLayoutPanel3.ResumeLayout(false);
            tableLayoutPanel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picLoc).EndInit();
            panelUsername.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picAvt).EndInit();
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelDongMo;
        private TableLayoutPanel tableLayoutPanelFrm;
        private Panel panel1;
        private TableLayoutPanel tableLayoutPanel1;
        private Panel panelLoginContent;
        private PictureBox picLogo;
        private Panel panelUsername;
        private Panel panelPassword;
        private CheckBox chkShowPassword;
        private Button btnLogin;
        private TableLayoutPanel tableLayoutPanel2;
        private TextBox txtUsername;
        private PictureBox picAvt;
        private TableLayoutPanel tableLayoutPanel3;
        private TextBox txtPassword;
        private PictureBox picLoc;
        private Label lblMinimize;
        private Label lblClose;
    }
}