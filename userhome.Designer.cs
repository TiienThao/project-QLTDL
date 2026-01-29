public partial class frmUserHome : Form
{
    public frmUserHome()
    {
        this.Text = "Hệ Thống Đặt Tour - Khách Hàng";
        this.Size = new Size(800, 500);

        // MenuStrip
        MenuStrip ms = new MenuStrip();
        ms.Items.Add("Tour");
        ms.Items.Add("Tài khoản");
        ms.Items.Add("Đăng xuất");

        // Tìm kiếm
        Label lblSearch = new Label { Text = "🔍 Tìm tour:", Location = new Point(20, 45), AutoSize = true };
        TextBox txtSearch = new TextBox { Location = new Point(100, 42), Width = 250 };
        Button btnSearch = new Button { Text = "Tìm", Location = new Point(360, 40) };

        // Grid Danh sách Tour
        DataGridView dgvTours = new DataGridView
        {
            Name = "dgvUserTours",
            Location = new Point(20, 80),
            Size = new Size(740, 300),
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        };

        Button btnOrder = new Button
        {
            Text = "ĐẶT TOUR NGAY",
            Location = new Point(20, 390),
            Size = new Size(150, 40),
            BackColor = Color.Orange,
            Font = new Font("Arial", 9, FontStyle.Bold)
        };

        this.MainMenuStrip = ms;
        this.Controls.AddRange(new Control[] { ms, lblSearch, txtSearch, btnSearch, dgvTours, btnOrder });
    }
}