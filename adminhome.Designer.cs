public partial class frmAdminHome : Form
{
    public frmAdminHome()
    {
        this.Text = "Hệ Thống Quản Trị - Admin";
        this.Size = new Size(800, 500);

        MenuStrip ms = new MenuStrip();
        ms.Items.Add("Quản lý"); ms.Items.Add("Báo cáo"); ms.Items.Add("Hệ thống");

        FlowLayoutPanel flp = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 100, Padding = new Padding(20) };
        flp.Controls.Add(new Button { Text = "Tổng Tour: 25", Width = 150, Height = 60, Enabled = false });
        flp.Controls.Add(new Button { Text = "Khách Hàng: 120", Width = 150, Height = 60, Enabled = false });
        flp.Controls.Add(new Button { Text = "Doanh Thu: 500Tr", Width = 150, Height = 60, Enabled = false });

        DataGridView dgvThongKe = new DataGridView { Dock = DockStyle.Fill, Name = "dgvQuickView" };

        this.MainMenuStrip = ms;
        this.Controls.AddRange(new Control[] { dgvThongKe, flp, ms });
    }
}