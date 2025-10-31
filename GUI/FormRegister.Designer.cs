namespace GUI.Forms
{
    partial class FormRegister
    {
        private Guna.UI2.WinForms.Guna2TextBox txtUsername;
        private Guna.UI2.WinForms.Guna2TextBox txtPassword;
        private Guna.UI2.WinForms.Guna2TextBox txtConfirm;
        private Guna.UI2.WinForms.Guna2TextBox txtName;
        private Guna.UI2.WinForms.Guna2Button btnRegister;

        private void InitializeComponent()
        {
            this.txtUsername = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtPassword = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtConfirm = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtName = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnRegister = new Guna.UI2.WinForms.Guna2Button();
            this.SuspendLayout();

            // txtUsername
            this.txtUsername.PlaceholderText = "Tên đăng nhập";
            this.txtUsername.BorderRadius = 10;
            this.txtUsername.Location = new System.Drawing.Point(80, 40);
            this.txtUsername.Size = new System.Drawing.Size(250, 36);

            // txtPassword
            this.txtPassword.PlaceholderText = "Mật khẩu";
            this.txtPassword.UseSystemPasswordChar = true;
            this.txtPassword.BorderRadius = 10;
            this.txtPassword.Location = new System.Drawing.Point(80, 90);
            this.txtPassword.Size = new System.Drawing.Size(250, 36);

            // txtConfirm
            this.txtConfirm.PlaceholderText = "Nhập lại mật khẩu";
            this.txtConfirm.UseSystemPasswordChar = true;
            this.txtConfirm.BorderRadius = 10;
            this.txtConfirm.Location = new System.Drawing.Point(80, 140);
            this.txtConfirm.Size = new System.Drawing.Size(250, 36);

            // txtName
            this.txtName.PlaceholderText = "Họ và tên";
            this.txtName.BorderRadius = 10;
            this.txtName.Location = new System.Drawing.Point(80, 190);
            this.txtName.Size = new System.Drawing.Size(250, 36);

            // btnRegister
            this.btnRegister.Text = "Đăng ký";
            this.btnRegister.BorderRadius = 10;
            this.btnRegister.FillColor = System.Drawing.Color.MediumSeaGreen;
            this.btnRegister.Location = new System.Drawing.Point(80, 250);
            this.btnRegister.Size = new System.Drawing.Size(250, 40);
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);

            // FormRegister
            this.ClientSize = new System.Drawing.Size(420, 340);
            this.Controls.Add(this.txtUsername);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.txtConfirm);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.btnRegister);
            this.Text = "Đăng ký tài khoản";
            this.ResumeLayout(false);
        }
    }
}
