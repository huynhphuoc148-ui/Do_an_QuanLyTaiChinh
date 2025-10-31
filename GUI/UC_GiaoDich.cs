using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using DAL;
using DAL.Entities;

namespace GUI.Forms
{
    public partial class UC_GiaoDich : UserControl
    {
        private QLTaiChinhContext db = new QLTaiChinhContext();
        private int? selectedId = null;

        public UC_GiaoDich()
        {
            InitializeComponent();
            LoadLoaiChiTieu();
            LoadData();
        }

        private void LoadLoaiChiTieu()
        {
            var list = db.LoaiChiTieus.ToList();
            cboLoai.DataSource = list;
            cboLoai.DisplayMember = "TenLoai";
            cboLoai.ValueMember = "MaLoai";
        }

        private void LoadData()
        {
            dgvGiaoDich.DataSource = db.ChiTieu
                .Select(x => new
                {
                    x.MaChi,
                    x.LoaiChiTieu.TenLoai,
                    x.SoTien,
                    x.NgayChi,
                    x.MoTa
                })
                .OrderByDescending(x => x.NgayChi)
                .ToList();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMoTa.Text))
            {
                MessageBox.Show("Vui lòng nhập mô tả!", "Thông báo");
                return;
            }

            var gd = new ChiTieu
            {
                MaLoai = Convert.ToInt32(cboLoai.SelectedValue),
                SoTien = numSoTien.Value,
                NgayChi = dtNgayChi.Value,
                MoTa = txtMoTa.Text.Trim()
            };
            db.ChiTieu.Add(gd);
            db.SaveChanges();
            LoadData();
            ClearInput();
            MessageBox.Show("Thêm giao dịch thành công!");
        }

        private void dgvGiaoDich_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                selectedId = Convert.ToInt32(dgvGiaoDich.Rows[e.RowIndex].Cells["MaChi"].Value);
                var gd = db.ChiTieu.Find(selectedId);
                cboLoai.SelectedValue = gd.MaLoai;
                numSoTien.Value = gd.SoTien;
                dtNgayChi.Value = gd.NgayChi;
                txtMoTa.Text = gd.MoTa;
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (selectedId == null)
            {
                MessageBox.Show("Vui lòng chọn giao dịch để sửa!");
                return;
            }

            var gd = db.ChiTieu.Find(selectedId);
            gd.MaLoai = Convert.ToInt32(cboLoai.SelectedValue);
            gd.SoTien = numSoTien.Value;
            gd.NgayChi = dtNgayChi.Value;
            gd.MoTa = txtMoTa.Text.Trim();
            db.SaveChanges();
            LoadData();
            MessageBox.Show("Cập nhật thành công!");
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (selectedId == null)
            {
                MessageBox.Show("Vui lòng chọn giao dịch cần xóa!");
                return;
            }

            if (MessageBox.Show("Xóa giao dịch này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                var gd = db.ChiTieu.Find(selectedId);
                db.ChiTieu.Remove(gd);
                db.SaveChanges();
                LoadData();
                ClearInput();
                MessageBox.Show("Đã xóa!");
            }
        }

        private void ClearInput()
        {
            txtMoTa.Clear();
            numSoTien.Value = 0;
            selectedId = null;
        }

        private void btnLoc_Click(object sender, EventArgs e)
        {
            DateTime tu = dtTu.Value.Date;
            DateTime den = dtDen.Value.Date;
            string keyword = txtTimKiem.Text.Trim();

            var list = db.ChiTieu
                .Where(x => x.NgayChi >= tu && x.NgayChi <= den && (x.MoTa.Contains(keyword) || keyword == ""))
                .Select(x => new
                {
                    x.MaChi,
                    x.LoaiChiTieu.TenLoai,
                    x.SoTien,
                    x.NgayChi,
                    x.MoTa
                })
                .ToList();

            dgvGiaoDich.DataSource = list;
        }

        private void btnThem_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMoTa.Text))
            {
                MessageBox.Show("Vui lòng nhập mô tả!", "Thông báo");
                return;
            }

            var gd = new ChiTieu
            {
                MaLoai = Convert.ToInt32(cboLoai.SelectedValue),
                SoTien = numSoTien.Value,
                NgayChi = dtNgayChi.Value,
                MoTa = txtMoTa.Text.Trim()
            };
            db.ChiTieu.Add(gd);
            db.SaveChanges();
            LoadData();
            ClearInput();
            MessageBox.Show("Thêm giao dịch thành công!");
        }
    }
}
