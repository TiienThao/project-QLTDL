public partial class frmRegister : Form
{
    public frmRegister()
    {
        this.Text = "Đăng Ký Tài Khoản";
        this.Size = new Size(350, 380);
        this.StartPosition = FormStartPosition.CenterScreen;

        int leftLabel = 30, leftText = 130, topStart = 20, gap = 40;

        string[] labels = { "Họ tên:", "Tài khoản:", "Mật khẩu:", "Nhập lại MK:", "Email:", "SĐT:" };
        for (int i = 0; i < labels.Length; i++)
        {
            this.Controls.Add(new Label { Text = labels[i], Location = new Point(leftLabel, topStart + i * gap), AutoSize = true });
            TextBox txt = new TextBox { Location = new Point(leftText, topStart + i * gap - 3), Width = 160 };
            if (i == 2 || i == 3) txt.PasswordChar = '*';
            this.Controls.Add(txt);
        }

        Button btnReg = new Button { Text = "Đăng ký", Location = new Point(100, 280), Width = 80, Height = 35, BackColor = Color.LightGreen };
        Button btnCancel = new Button { Text = "Hủy", Location = new Point(190, 280), Width = 80, Height = 35 };

        this.Controls.AddRange(new Control[] { btnReg, btnCancel });
    }
}