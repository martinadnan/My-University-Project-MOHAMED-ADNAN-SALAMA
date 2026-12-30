
using System;
using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverter.Forms
{
    public class LoginForm : Form
    {
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;

        public LoginForm()
        {
            InitializeLoginForm();
        }

        private void InitializeLoginForm()
        {
            this.Text = "Currency Converter - Login";
            this.Size = new Size(650, 450);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(242, 246, 250);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;

            Panel panel = new Panel();

            panel.Width = 450;
            panel.Height = 330;
            panel.Left = 90;
            panel.Top = 45;
            panel.BackColor = Color.White;
            panel.BorderStyle = BorderStyle.FixedSingle;

            this.Controls.Add(panel);

            Label title = new Label();

            title.Text = "نظام تحويل العملات";
            title.Left = 20;
            title.Top = 25;
            title.Width = 410;
            title.Height = 50;
            title.Font = new Font("Tahoma", 21, FontStyle.Bold);
            title.ForeColor = Color.FromArgb(24, 57, 88);
            title.TextAlign = ContentAlignment.MiddleCenter;

            panel.Controls.Add(title);

            Label lblUsername = new Label();

            lblUsername.Text = "اسم المستخدم";
            lblUsername.Left = 270;
            lblUsername.Top = 105;
            lblUsername.Width = 140;
            lblUsername.Height = 30;
            lblUsername.Font = new Font("Tahoma", 11);
            lblUsername.TextAlign = ContentAlignment.MiddleRight;

            panel.Controls.Add(lblUsername);

            txtUsername = new TextBox();

            txtUsername.Left = 40;
            txtUsername.Top = 105;
            txtUsername.Width = 210;
            txtUsername.Height = 30;
            txtUsername.Font = new Font("Tahoma", 11);
            txtUsername.Text = "Admin";

            panel.Controls.Add(txtUsername);

            Label lblPassword = new Label();

            lblPassword.Text = "كلمة المرور";
            lblPassword.Left = 270;
            lblPassword.Top = 155;
            lblPassword.Width = 140;
            lblPassword.Height = 30;
            lblPassword.Font = new Font("Tahoma", 11);
            lblPassword.TextAlign = ContentAlignment.MiddleRight;

            panel.Controls.Add(lblPassword);

            txtPassword = new TextBox();

            txtPassword.Left = 40;
            txtPassword.Top = 155;
            txtPassword.Width = 210;
            txtPassword.Height = 30;
            txtPassword.Font = new Font("Tahoma", 11);
            txtPassword.PasswordChar = '*';

            panel.Controls.Add(txtPassword);

            btnLogin = new Button();

            btnLogin.Text = "تسجيل الدخول";
            btnLogin.Left = 40;
            btnLogin.Top = 220;
            btnLogin.Width = 370;
            btnLogin.Height = 45;
            btnLogin.BackColor = Color.FromArgb(35, 112, 166);
            btnLogin.ForeColor = Color.White;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Font = new Font("Tahoma", 12, FontStyle.Bold);
            btnLogin.Cursor = Cursors.Hand;

            btnLogin.Click += BtnLogin_Click;

            panel.Controls.Add(btnLogin);

            this.AcceptButton = btnLogin;
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text.Trim() == "Admin" &&
                txtPassword.Text == "123")
            {
                this.Hide();

                using (MainForm main = new MainForm())
                {
                    main.ShowDialog();
                }

                this.Close();
            }
            else
            {
                MessageBox.Show(
                    "اسم المستخدم أو كلمة المرور غير صحيحة.",
                    "فشل تسجيل الدخول",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtPassword.Clear();
                txtPassword.Focus();
            }
        }
    }
}
