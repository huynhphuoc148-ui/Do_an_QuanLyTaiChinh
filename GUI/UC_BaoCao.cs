using DAL;
using Guna.UI2.WinForms;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using ClosedXML.Excel;
using System.Data.Entity;

namespace GUI.Forms
{
    public partial class UC_BaoCao : UserControl
    {
        private readonly QLTaiChinhContext db = new QLTaiChinhContext();

        public UC_BaoCao()
        {
            InitializeComponent();
            LoadChart();
            LoadData();
        }

        private void LoadChart()
        {
            chartChiTieu.Series.Clear();
            chartChiTieu.Titles.Clear();
            chartChiTieu.Titles.Add("Biểu đồ chi tiêu theo loại");

            var data = db.ChiTieu
                .GroupBy(c => c.LoaiChiTieu.TenLoai)
                .Select(g => new
                {
                    Loai = g.Key,
                    Tong = g.Sum(x => x.SoTien)
                })
                .ToList();

            Series series = new Series
            {
                ChartType = SeriesChartType.Pie,
                IsValueShownAsLabel = true
            };

            foreach (var item in data)
            {
                // ✅ Ép kiểu đúng để tránh lỗi convert
                series.Points.AddXY(item.Loai, Convert.ToDouble(item.Tong));
            }

            chartChiTieu.Series.Add(series);
        }

        private void LoadData()
        {
            var list = db.ChiTieu
                .Select(c => new
                {
                    c.MaChi,
                    c.LoaiChiTieu.TenLoai,
                    c.SoTien,
                    c.NgayChi,
                    c.MoTa
                })
                .OrderByDescending(c => c.NgayChi)
                .ToList();

            dgvBaoCao.DataSource = list;
        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog() { Filter = "Excel files (*.xlsx)|*.xlsx" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    // Tạo DataTable từ DataGridView
                    DataTable dt = new DataTable("ChiTieu");

                    foreach (DataGridViewColumn col in dgvBaoCao.Columns)
                        dt.Columns.Add(col.HeaderText);

                    foreach (DataGridViewRow row in dgvBaoCao.Rows)
                    {
                        if (!row.IsNewRow)
                            dt.Rows.Add(row.Cells.Cast<DataGridViewCell>()
                                .Select(c => c.Value?.ToString() ?? "").ToArray());
                    }

                    // ✅ Đảm bảo ClosedXML hoạt động đúng kiểu
                    var wb = new ClosedXML.Excel.XLWorkbook();
                    var ws = wb.Worksheets.Add(dt, "BaoCao");

                    wb.SaveAs(sfd.FileName);
                    wb.Dispose();

                    MessageBox.Show("Xuất Excel thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }


        private void btnPDF_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog() { Filter = "PDF|*.pdf" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    Document doc = new Document(PageSize.A4, 10f, 10f, 10f, 10f);
                    PdfWriter.GetInstance(doc, new FileStream(sfd.FileName, FileMode.Create));
                    doc.Open();

                    // ⚡ Dùng đúng Font của iTextSharp.text
                    var titleFont = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 16, iTextSharp.text.Font.BOLD);
                    var headerFont = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 12, iTextSharp.text.Font.BOLD);
                    var cellFont = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 11);

                    Paragraph title = new Paragraph("BÁO CÁO CHI TIÊU", titleFont)
                    {
                        Alignment = Element.ALIGN_CENTER
                    };
                    doc.Add(title);
                    doc.Add(new Paragraph("\n"));

                    PdfPTable table = new PdfPTable(dgvBaoCao.Columns.Count);

                    // ⚡ Header
                    foreach (DataGridViewColumn col in dgvBaoCao.Columns)
                    {
                        table.AddCell(new Phrase(col.HeaderText, headerFont));
                    }

                    // ⚡ Data
                    foreach (DataGridViewRow row in dgvBaoCao.Rows)
                    {
                        if (!row.IsNewRow)
                        {
                            foreach (DataGridViewCell cell in row.Cells)
                            {
                                table.AddCell(new Phrase(cell.Value?.ToString() ?? "", cellFont));
                            }
                        }
                    }

                    doc.Add(table);
                    doc.Close();
                    MessageBox.Show("Xuất PDF thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
    }
}
