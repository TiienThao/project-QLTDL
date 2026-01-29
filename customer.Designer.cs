public partial class frmCustomer : Form
{
    public frmCustomer()
    {
        this.Text = "Quản Lý Khách Hàng";
        this.Size = new Size(700, 500);

        GroupBox gbCust = new GroupBox { Text = "Thông tin khách hàng", Dock = DockStyle.Top, Height = 150 };
        gbCust.Controls.Add(new Label { Text = "Họ tên:", Location = new Point(20, 30) });
        gbCust.Controls.Add(new TextBox { Name = "txtCustName", Location = new Point(100, 27), Width = 200 });
        gbCust.Controls.Add(new Label { Text = "SĐT:", Location = new Point(20, 70) });
        gbCust.Controls.Add(new TextBox { Name = "txtPhone", Location = new Point(100, 67), Width = 200 });
        gbCust.Controls.Add(new Label { Text = "Email:", Location = new Point(20, 110) });
        gbCust.Controls.Add(new TextBox { Name = "txtEmail", Location = new Point(100, 107), Width = 200 });

        Button btnAdd = new Button { Text = "Thêm", Location = new Point(350, 27), Width = 80 };
        Button btnEdit = new Button { Text = "Sửa", Location = new Point(350, 67), Width = 80 };
        Button btnDel = new Button { Text = "Xóa", Location = new Point(350, 107), Width = 80 };
        gbCust.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDel });

        DataGridView dgvCust = new DataGridView { Dock = DockStyle.Fill, BackgroundColor = Color.WhiteSmoke };

        this.Controls.Add(dgvCust);
        this.Controls.Add(gbCust);
    }
}