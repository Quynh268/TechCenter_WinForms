using BLL;
using DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TechCenter_main
{
    public partial class frmLogin : Form
    {
        BLL_TaiKhoan tkBLL = new BLL_TaiKhoan();

        public frmLogin()
        {
            InitializeComponent();
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = true;
            chkShowPassword.Checked = false;
        }

        private void frmLogin_Resize(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string tenDN = txtUsername.Text.Trim();
            string matKhau = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(tenDN) || string.IsNullOrEmpty(matKhau))
            {
                MessageBox.Show("Không được bỏ trống tên đăng nhập hoặc mật khẩu!", "Thông báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DTO_TaiKhoan tk = tkBLL.Login(tenDN, matKhau);

            if (tk == null)
            {
                MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (tk.Is_Active == false)
            {
                MessageBox.Show("Tài khoản này đã bị vô hiệu hóa!", "Thông báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (tk.ID_VaiTro != 3)
            {
                MessageBox.Show("Tài khoản này không có quyền truy cập vào hệ thống quản trị!",
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            // Login thành công
            this.Hide();
            frmMain frmMain = new frmMain(tk.ID_VaiTro, tenDN);
            frmMain.ShowDialog();
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {

        }

        // ===== Nút điều hướng =====
        private void lblClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void lblMinimize_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void lblClose_MouseEnter(object sender, EventArgs e)
        {
            lblClose.BackColor = Color.Red;
            lblClose.ForeColor = Color.White;
        }

        private void lblClose_MouseLeave(object sender, EventArgs e)
        {
            lblClose.BackColor = Color.Transparent;
            lblClose.ForeColor = Color.Black;
        }

        private void lblMinimize_MouseEnter(object sender, EventArgs e)
        {
            lblMinimize.BackColor = Color.LightGray;
            lblMinimize.ForeColor = Color.WhiteSmoke;
        }

        private void lblMinimize_MouseLeave(object sender, EventArgs e)
        {
            lblMinimize.BackColor = Color.Transparent;
            lblMinimize.ForeColor = Color.Black;
        }

        private void lblClose_MouseDown(object sender, MouseEventArgs e)
        {
            lblClose.BackColor = Color.FromArgb(120, 0, 0);
        }

        private void lblMinimize_MouseDown(object sender, MouseEventArgs e)
        {
            lblMinimize.BackColor = Color.DimGray;
        }
    }
}
