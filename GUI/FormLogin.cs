using System;
using System.Windows.Forms;
using BUS;

namespace GUI.Forms
{
    public partial class FormLogin : Form
    {
        private readonly UserService userService = new UserService();

        public FormLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (userService.Login(txtUsername.Text, txtPassword.Text))
            {
                FormMain main = new FormMain(txtUsername.Text);
                main.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Sai tài khoản hoặc mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            var frm = new FormRegister();
            frm.FormClosed += (s, args) => this.Show(); // quay lại form login khi đóng
            frm.Show();
            this.Hide();
        }

        /*private void btnChangePassword_Click(object sender, EventArgs e)
        {
            var frm = new FormChangePassword();
            frm.FormClosed += (s, args) => this.Show(); // quay lại form login khi đóng
            frm.Show();
            this.Hide();
        }*/
    }
}
