using System;
using System.Windows.Forms;
using BUS;

namespace GUI.Forms
{
    public partial class FormRegister : Form
    {
        private readonly UserService userService = new UserService();

        public FormRegister()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            // Kiểm tra mật khẩu nhập lại
            if (txtPassword.Text != txtConfirm.Text)
            {
                MessageBox.Show("Mật khẩu xác nhận không khớp!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Tạo đối tượng User mới
            var user = new DAL.Entities.User
            {
                Username = txtUsername.Text.Trim(),
                Password = txtPassword.Text.Trim(),
                Name = txtName.Text.Trim(),
                Phone = "" // 👈 THÊM DÒNG NÀY để tránh lỗi null
            };

            // Gọi hàm đăng ký trong UserService
            if (userService.Register(user))
            {
                MessageBox.Show("Đăng ký thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                new FormLogin().Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("Tên đăng nhập đã tồn tại!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            new FormLogin().Show();
            this.Close();
        }
    }
}
