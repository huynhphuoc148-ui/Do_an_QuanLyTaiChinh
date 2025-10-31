using System;
using System.Linq;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using DAL;

namespace GUI.Forms
{
    public partial class UC_TrangChu : UserControl
    {
        private QLTaiChinhContext db = new QLTaiChinhContext();

        public UC_TrangChu()
        {
            InitializeComponent();
            LoadSummary();
        }

        private void LoadSummary()
        {
            decimal income = db.Budgets.Where(x => x.LoaiKhoan == "Thu nhập").Sum(x => (decimal?)x.SoTien) ?? 0;
            decimal expense = db.Budgets.Where(x => x.LoaiKhoan == "Chi tiêu").Sum(x => (decimal?)x.SoTien) ?? 0;
            decimal balance = income - expense;

            lblThuNhap.Text = $"{income:n0} VNĐ";
            lblChiTieu.Text = $"{expense:n0} VNĐ";
            lblSoDu.Text = $"{balance:n0} VNĐ";

            chartFinance.Series["Finance"].Points.Clear();
            chartFinance.Series["Finance"].Points.AddXY("Thu nhập", income);
            chartFinance.Series["Finance"].Points.AddXY("Chi tiêu", expense);
        }
    }
}
