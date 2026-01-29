public partial class frmReport : Form
{
    public frmReport()
    {
        this.Text = "Báo Cáo & Thống Kê";
        this.Size = new Size(800, 600);

        Panel pnlTop = new Panel { Dock = DockStyle.Top, Height = 100, BackColor = Color.WhiteSmoke };
        pnlTop.Controls.Add(new Label { Text = "Chọn loại báo cáo:", Location = new Point(20, 20) });

        ComboBox cbReportType = new ComboBox { Location = new Point(20, 45), Width = 250 };
        cbReportType.Items.AddRange(new string[] { "Doanh thu theo tour", "Số lượng khách hàng", "Thống kê tour bán chạy" });

        Button btnView = new Button { Text = "XEM BÁO CÁO", Location = new Point(280, 43), Width = 120, Height = 25, BackColor = Color.SteelBlue, ForeColor = Color.White };
        pnlTop.Controls.AddRange(new Control[] { cbReportType, btnView });

        DataGridView dgvReport = new DataGridView { Dock = DockStyle.Fill };

        // Giả lập vùng vẽ Chart (nếu cần)
        Panel pnlChart = new Panel { Dock = DockStyle.Right, Width = 300, BackColor = Color.GhostWhite, BorderStyle = BorderStyle.FixedSingle };
        pnlChart.Controls.Add(new Label { Text = "[ Biểu đồ thống kê ]", Location = new Point(100, 200) });

        this.Controls.Add(dgvReport);
        this.Controls.Add(pnlChart);
        this.Controls.Add(pnlTop);
    }
}