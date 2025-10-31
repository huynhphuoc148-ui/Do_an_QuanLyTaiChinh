using System;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace GUI.Forms
{
    public partial class FormMain : Form
    {
        private string _currentUser;
        private UserControl currentUC;

        public FormMain(string username)
        {
            InitializeComponent();
            _currentUser = username;
            lblUserName.Text = $"Xin chào, {_currentUser}!";
            LoadDashboard();
        }

        private void LoadDashboard()
        {
            UC_TrangChu uc = new UC_TrangChu();
            ShowUserControl(uc);
        }

        private void ShowUserControl(UserControl uc)
        {
            if (currentUC != null)
                currentUC.Dispose();

            currentUC = uc;
            uc.Dock = DockStyle.Fill;
            panelContainer.Controls.Clear();
            panelContainer.Controls.Add(uc);
        }

        private void btnTrangChu_Click(object sender, EventArgs e)
        {
            ShowUserControl(new UC_TrangChu());
        }

        private void btnDanhMuc_Click(object sender, EventArgs e)
        {
            ShowUserControl(new UC_DanhMuc());
        }

        private void btnGiaoDich_Click(object sender, EventArgs e)
        {
            ShowUserControl(new UC_GiaoDich());
        }

        private void btnNganSach_Click(object sender, EventArgs e)
        {
            ShowUserControl(new UC_NganSach());
        }

        private void btnBaoCao_Click(object sender, EventArgs e)
        {
            ShowUserControl(new UC_BaoCao());
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            this.Hide();
            new FormLogin().Show();
        }
    }
}
