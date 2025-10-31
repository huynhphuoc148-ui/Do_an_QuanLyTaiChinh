using System;
using System.Linq;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using DAL;
using DAL.Entities;

namespace GUI.Forms
{
    public partial class UC_DanhMuc : UserControl
    {
        private QLTaiChinhContext db = new QLTaiChinhContext();
        private int? selectedId = null;

        public UC_DanhMuc()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            dgvDanhMuc.DataSource = db.LoaiChiTieus
                .Select(x => new { x.MaLoai, x.TenLoai })
                .ToList();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string ten = txtTenLoai.Text.Trim();
            if (string.IsNullOrEmpty(ten))
            {
                MessageBox.Show("Vui lòng nhập tên loại chi tiêu!", "Thông báo");
                return;
            }

            var dm = new LoaiChiTieu { TenLoai = ten };
            db.LoaiChiTieus.Add(dm);
            db.SaveChanges();
            LoadData();
            txtTenLoai.Clear();
            MessageBox.Show("Thêm danh mục thành công!", "Thông báo");
        }

        private void dgvDanhMuc_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                selectedId = Convert.ToInt32(dgvDanhMuc.Rows[e.RowIndex].Cells["MaLoai"].Value);
                txtTenLoai.Text = dgvDanhMuc.Rows[e.RowIndex].Cells["TenLoai"].Value.ToString();
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (selectedId == null)
            {
                MessageBox.Show("Vui lòng chọn danh mục cần sửa!", "Thông báo");
                return;
            }

            var dm = db.LoaiChiTieus.Find(selectedId);
            dm.TenLoai = txtTenLoai.Text.Trim();
            db.SaveChanges();
            LoadData();
            MessageBox.Show("Cập nhật thành công!", "Thông báo");
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (selectedId == null)
            {
                MessageBox.Show("Vui lòng chọn danh mục cần xóa!", "Thông báo");
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa danh mục này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                var dm = db.LoaiChiTieus.Find(selectedId);
                db.LoaiChiTieus.Remove(dm);
                db.SaveChanges();
                LoadData();
                txtTenLoai.Clear();
                selectedId = null;
                MessageBox.Show("Xóa thành công!", "Thông báo");
            }
        }
    }
}
