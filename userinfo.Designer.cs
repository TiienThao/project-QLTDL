public partial class frmUserInfo : Form
{
    public frmUserInfo()
    {
        this.Text = "Hồ Sơ Cá Nhân";
        this.Size = new Size(400, 350);
        this.StartPosition = FormStartPosition.CenterParent;

        int labelX = 30, textX = 120, top = 40, gap = 50;

        this.Controls.Add(new Label { Text = "Họ tên:", Location = new Point(labelX, top) });
        this.Controls.Add(new TextBox { Name = "txtMyName", Location = new Point(textX, top), Width = 200 });

        this.Controls.Add(new Label { Text = "Email:", Location = new Point(labelX, top + gap) });
        this.Controls.Add(new TextBox { Name = "txtMyEmail", Location = new Point(textX, top + gap), Width = 200 });

        this.Controls.Add(new Label { Text = "Số điện thoại:", Location = new Point(labelX, top + gap * 2) });
        this.Controls.Add(new TextBox { Name = "txtMyPhone", Location = new Point(textX, top + gap * 2), Width = 200 });

        Button btnUpdate = new Button { Text = "Cập nhật", Location = new Point(120, 230), Width = 90, BackColor = Color.LightBlue };
        Button btnChangePass = new Button { Text = "Đổi mật khẩu", Location = new Point(220, 230), Width = 100 };

        this.Controls.AddRange(new Control[] { btnUpdate, btnChangePass });
    }
}