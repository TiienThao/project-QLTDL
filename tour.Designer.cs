public partial class frmTour : Form
{
    public frmTour()
    {
        this.Text = "Quản Lý Danh Sách Tour";
        this.Size = new Size(750, 500);

        GroupBox gb = new GroupBox { Text = "Thông tin chi tiết", Dock = DockStyle.Top, Height = 160 };
        gb.Controls.Add(new Label { Text = "Tên Tour:", Location = new Point(20, 30) });
        gb.Controls.Add(new TextBox { Name = "txtTourName", Location = new Point(100, 27), Width = 200 });
        gb.Controls.Add(new Label { Text = "Điểm đến:", Location = new Point(20, 70) });
        gb.Controls.Add(new TextBox { Name = "txtDest", Location = new Point(100, 67), Width = 200 });
        gb.Controls.Add(new Label { Text = "Giá tiền:", Location = new Point(350, 30) });
        gb.Controls.Add(new TextBox { Name = "txtPrice", Location = new Point(420, 27), Width = 150 });

        Button btnAdd = new Button { Text = "Thêm", Location = new Point(100, 115), Width = 70 };
        Button btnEdit = new Button { Text = "Sửa", Location = new Point(180, 115), Width = 70 };
        Button btnDel = new Button { Text = "Xóa", Location = new Point(260, 115), Width = 70, BackColor = Color.MistyRose };
        gb.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDel });

        DataGridView dgv = new DataGridView { Dock = DockStyle.Fill, BackgroundColor = Color.White };

        this.Controls.Add(dgv);
        this.Controls.Add(gb);
    }
}