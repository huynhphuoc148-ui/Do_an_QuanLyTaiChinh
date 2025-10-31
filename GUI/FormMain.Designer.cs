using System;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace GUI.Forms
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer components = null;
        private Guna2Panel panelMenu;
        private Guna2Button btnTrangChu;
        private Guna2Button btnDanhMuc;
        private Guna2Button btnGiaoDich;
        private Guna2Button btnNganSach;
        private Guna2Button btnBaoCao;
        private Guna2Button btnDangXuat;
        private Guna2Panel panelHeader;
        private Label lblUserName;
        private Guna2Panel panelContainer;

        private void InitializeComponent()
        {
            this.panelMenu = new Guna.UI2.WinForms.Guna2Panel();
            this.btnTrangChu = new Guna.UI2.WinForms.Guna2Button();
            this.btnDanhMuc = new Guna.UI2.WinForms.Guna2Button();
            this.btnGiaoDich = new Guna.UI2.WinForms.Guna2Button();
            this.btnNganSach = new Guna.UI2.WinForms.Guna2Button();
            this.btnBaoCao = new Guna.UI2.WinForms.Guna2Button();
            this.btnDangXuat = new Guna.UI2.WinForms.Guna2Button();
            this.panelHeader = new Guna.UI2.WinForms.Guna2Panel();
            this.lblUserName = new System.Windows.Forms.Label();
            this.panelContainer = new Guna.UI2.WinForms.Guna2Panel();

            // 
            // panelMenu
            // 
            this.panelMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelMenu.Width = 200;
            this.panelMenu.FillColor = System.Drawing.Color.FromArgb(45, 55, 72);
            this.panelMenu.Controls.AddRange(new Control[] {
                btnTrangChu, btnDanhMuc, btnGiaoDich, btnNganSach, btnBaoCao, btnDangXuat
            });

            // 
            // Các nút menu
            // 
            Guna2Button[] menuButtons = { btnTrangChu, btnDanhMuc, btnGiaoDich, btnNganSach, btnBaoCao, btnDangXuat };
            string[] menuTexts = { "Trang chủ", "Danh mục", "Giao dịch", "Ngân sách", "Báo cáo", "Đăng xuất" };
            EventHandler[] menuEvents = {
                btnTrangChu_Click, btnDanhMuc_Click, btnGiaoDich_Click, btnNganSach_Click, btnBaoCao_Click, btnDangXuat_Click
            };

            for (int i = 0; i < menuButtons.Length; i++)
            {
                menuButtons[i].Text = menuTexts[i];
                menuButtons[i].Dock = DockStyle.Top;
                menuButtons[i].Height = 45;
                menuButtons[i].FillColor = System.Drawing.Color.FromArgb(45, 55, 72);
                menuButtons[i].HoverState.FillColor = System.Drawing.Color.FromArgb(64, 80, 100);
                menuButtons[i].ForeColor = System.Drawing.Color.White;
                menuButtons[i].Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
                menuButtons[i].Click += menuEvents[i];
            }

            // 
            // panelHeader
            // 
            this.panelHeader.Dock = DockStyle.Top;
            this.panelHeader.Height = 60;
            this.panelHeader.FillColor = System.Drawing.Color.FromArgb(72, 85, 99);
            this.panelHeader.Controls.Add(lblUserName);

            // 
            // lblUserName
            // 
            this.lblUserName.AutoSize = true;
            this.lblUserName.ForeColor = System.Drawing.Color.White;
            this.lblUserName.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblUserName.Location = new System.Drawing.Point(20, 18);

            // 
            // panelContainer
            // 
            this.panelContainer.Dock = DockStyle.Fill;
            this.panelContainer.FillColor = System.Drawing.Color.WhiteSmoke;

            // 
            // FormMain
            // 
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(panelContainer);
            this.Controls.Add(panelHeader);
            this.Controls.Add(panelMenu);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Quản lý tài chính cá nhân";
        }
    }
}
