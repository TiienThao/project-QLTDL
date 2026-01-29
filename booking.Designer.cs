public partial class frmBooking : Form
{
    public frmBooking()
    {
        this.Text = "Phiếu Đặt Tour";
        this.Size = new Size(400, 300);

        Label lblKH = new Label { Text = "Khách hàng:", Location = new Point(30, 30) };
        ComboBox cbKH = new ComboBox { Location = new Point(130, 27), Width = 200 };

        Label lblT = new Label { Text = "Chọn Tour:", Location = new Point(30, 75) };
        ComboBox cbT = new ComboBox { Location = new Point(130, 72), Width = 200 };

        Label lblS = new Label { Text = "Số lượng:", Location = new Point(30, 120) };
        NumericUpDown num = new NumericUpDown { Location = new Point(130, 118), Width = 60 };

        Button btnOK = new Button { Text = "Xác nhận đặt tour", Location = new Point(100, 180), Size = new Size(200, 45), BackColor = Color.DeepSkyBlue, Font = new Font("Arial", 10, FontStyle.Bold) };

        this.Controls.AddRange(new Control[] { lblKH, cbKH, lblT, cbT, lblS, num, btnOK });
    }
}