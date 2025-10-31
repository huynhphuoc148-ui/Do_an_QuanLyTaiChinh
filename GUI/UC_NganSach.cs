using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using DAL;
using DAL.Entities;
using System.Data.Entity;
namespace GUI.Forms
{
    public partial class UC_NganSach : UserControl
    {
        private QLTaiChinhContext db = new QLTaiChinhContext();
        private TextBox txtTenKhoan;

        public UC_NganSach()
        {
            InitializeComponent();
            LoadLoaiChiTieu();
            LoadData();
        }

        private void LoadLoaiChiTieu()
        {
            cboLoai.DataSource = db.LoaiChiTieus.ToList();
            cboLoai.DisplayMember = "TenLoai";
            cboLoai.ValueMember = "TenLoai"; // vì Budget không có MaLoai
        }

        private void LoadData()
        {
            var list = db.Budgets
                .Select(b => new
                {
                    b.Id,
                    b.TenKhoan,
                    b.LoaiKhoan,
                    Thang = b.NgayChi.Month,
                    Nam = b.NgayChi.Year,
                    SoTien = b.SoTien
                })
                .OrderByDescending(x => x.Nam)
                .ThenByDescending(x => x.Thang)
                .ToList();

            dgvBudget.DataSource = list;

            // Làm danh sách thẻ hiển thị
            flowLayout.Controls.Clear();
            foreach (var item in list)
            {
                Guna2Panel card = new Guna2Panel
                {
                    Width = 230,
                    Height = 120,
                    BorderRadius = 10,
                    FillColor = System.Drawing.Color.White,
                    ShadowDecoration = { Enabled = true },
                    Margin = new Padding(10)
                };

                var lblLoai = new Label
                {
                    Text = item.LoaiKhoan,
                    Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold),
                    ForeColor = System.Drawing.Color.FromArgb(60, 72, 88),
                    Dock = DockStyle.Top,
                    Height = 25
                };

                // ProgressBar (giả sử chi tiêu thực tế = SoTien)
                var pb = new Guna2ProgressBar
                {
                    Height = 15,
                    Value = 100, // hoặc có thể set theo logic nếu bạn thêm hạn mức
                    FillColor = System.Drawing.Color.LightGray,
                    ProgressColor = System.Drawing.Color.MediumSeaGreen,
                    Dock = DockStyle.Top
                };

                var lblChi = new Label
                {
                    Text = $"Số tiền: {item.SoTien:N0} VNĐ",
                    Dock = DockStyle.Top,
                    ForeColor = System.Drawing.Color.DimGray
                };

                var lblThang = new Label
                {
                    Text = $"Tháng {item.Thang}/{item.Nam}",
                    Dock = DockStyle.Bottom,
                    ForeColor = System.Drawing.Color.Gray
                };

                card.Controls.Add(lblThang);
                card.Controls.Add(lblChi);
                card.Controls.Add(pb);
                card.Controls.Add(lblLoai);
                flowLayout.Controls.Add(card);
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string loai = cboLoai.Text;
            string tenKhoan = txtTenKhoan.Text;
            decimal soTien = numGioiHan.Value;
            DateTime ngay = dtThang.Value;

            var budget = new Budget
            {
                TenKhoan = tenKhoan,
                LoaiKhoan = loai,
                SoTien = soTien,
                NgayChi = ngay
            };

            db.Budgets.Add(budget);
            db.SaveChanges();
            LoadData();
            MessageBox.Show("Thêm ngân sách thành công!");
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvBudget.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dgvBudget.SelectedRows[0].Cells["Id"].Value);
                var b = db.Budgets.Find(id);
                if (b != null)
                {
                    db.Budgets.Remove(b);
                    db.SaveChanges();
                    LoadData();
                    MessageBox.Show("Đã xóa!");
                }
            }
        }
    }
}
