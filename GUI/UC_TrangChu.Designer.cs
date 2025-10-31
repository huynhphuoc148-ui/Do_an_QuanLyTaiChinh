using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace GUI.Forms
{
    partial class UC_TrangChu
    {
        private Guna2Panel panelSummary;
        private Label lblThuNhap;
        private Label lblChiTieu;
        private Label lblSoDu;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartFinance;

        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.panelSummary = new Guna.UI2.WinForms.Guna2Panel();
            this.lblThuNhap = new System.Windows.Forms.Label();
            this.lblChiTieu = new System.Windows.Forms.Label();
            this.lblSoDu = new System.Windows.Forms.Label();
            this.chartFinance = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.panelSummary.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartFinance)).BeginInit();
            this.SuspendLayout();
            // 
            // panelSummary
            // 
            this.panelSummary.Controls.Add(this.lblThuNhap);
            this.panelSummary.Controls.Add(this.lblChiTieu);
            this.panelSummary.Controls.Add(this.lblSoDu);
            this.panelSummary.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelSummary.FillColor = System.Drawing.Color.White;
            this.panelSummary.Location = new System.Drawing.Point(0, 0);
            this.panelSummary.Name = "panelSummary";
            this.panelSummary.ShadowDecoration.Enabled = true;
            this.panelSummary.Size = new System.Drawing.Size(1428, 120);
            this.panelSummary.TabIndex = 1;
            // 
            // lblThuNhap
            // 
            this.lblThuNhap.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblThuNhap.ForeColor = System.Drawing.Color.SeaGreen;
            this.lblThuNhap.Location = new System.Drawing.Point(30, 30);
            this.lblThuNhap.Name = "lblThuNhap";
            this.lblThuNhap.Size = new System.Drawing.Size(100, 23);
            this.lblThuNhap.TabIndex = 0;
            this.lblThuNhap.Text = "Thu nhập: 0";
            // 
            // lblChiTieu
            // 
            this.lblChiTieu.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblChiTieu.ForeColor = System.Drawing.Color.IndianRed;
            this.lblChiTieu.Location = new System.Drawing.Point(300, 30);
            this.lblChiTieu.Name = "lblChiTieu";
            this.lblChiTieu.Size = new System.Drawing.Size(100, 23);
            this.lblChiTieu.TabIndex = 1;
            this.lblChiTieu.Text = "Chi tiêu: 0";
            // 
            // lblSoDu
            // 
            this.lblSoDu.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblSoDu.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblSoDu.Location = new System.Drawing.Point(550, 30);
            this.lblSoDu.Name = "lblSoDu";
            this.lblSoDu.Size = new System.Drawing.Size(100, 23);
            this.lblSoDu.TabIndex = 2;
            this.lblSoDu.Text = "Số dư: 0";
            // 
            // chartFinance
            // 
            chartArea1.Name = "ChartArea1";
            this.chartFinance.ChartAreas.Add(chartArea1);
            this.chartFinance.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartFinance.Location = new System.Drawing.Point(0, 120);
            this.chartFinance.Name = "chartFinance";
            series1.ChartArea = "ChartArea1";
            series1.Name = "Finance";
            this.chartFinance.Series.Add(series1);
            this.chartFinance.Size = new System.Drawing.Size(1428, 467);
            this.chartFinance.TabIndex = 0;
            // 
            // UC_TrangChu
            // 
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.Controls.Add(this.chartFinance);
            this.Controls.Add(this.panelSummary);
            this.Name = "UC_TrangChu";
            this.Size = new System.Drawing.Size(1428, 587);
            this.panelSummary.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartFinance)).EndInit();
            this.ResumeLayout(false);

        }
    }
}
