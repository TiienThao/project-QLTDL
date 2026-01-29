using System;
using System.Drawing;
using System.Windows.Forms;

public partial class frmLogin : Form
{
    public frmLogin()
    {
        this.Text = "Đăng Nhập Hệ Thống";
        this.Size = new Size(350, 220);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.FormBorderStyle = FormBorderStyle.FixedDialog;

        Label lblTitle = new Label() { Text = "ĐĂNG NHẬP", Font = new Font("Arial", 14, FontStyle.Bold), Location = new Point(110, 20), AutoSize = true };

        Label lblUser = new Label() { Text = "Tài khoản:", Location = new Point(30, 60), AutoSize = true };
        TextBox txtUsername = new TextBox() { Name = "txtUsername", Location = new Point(120, 57), Width = 160 };

        Label lblPass = new Label() { Text = "Mật khẩu:", Location = new Point(30, 95), AutoSize = true };
        TextBox txtPassword = new TextBox() { Name = "txtPassword", Location = new Point(120, 92), Width = 160, PasswordChar = '*' };

        Button btnLogin = new Button() { Text = "Đăng nhập", Location = new Point(120, 135), Width = 80, BackColor = Color.AliceBlue };
        Button btnRegister = new Button() { Text = "Đăng ký", Location = new Point(210, 135), Width = 70 };

        this.Controls.AddRange(new Control[] { lblTitle, lblUser, txtUsername, lblPass, txtPassword, btnLogin, btnRegister });
    }
}