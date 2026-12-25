
using System;
using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverter
{
    public partial class Form1 : Form
    {
        private void Form1_Load(object sender, EventArgs e)
        {
        }
        private TextBox txtUsername = null!;
        private TextBox txtPassword = null!;
        private Button btnLogin = null!;
        private bool loginSuccessful = false;
        public Form1()
        {
            InitializeComponent();
            BuildLoginInterface();
        }

        private void BuildLoginInterface()
        {
            this.Controls.Clear();

            this.Text = "Currency Converter Application";
            this.Size = new Size(800, 450);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(242, 246, 250);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;

            Panel loginPanel = new Panel();
            loginPanel.Size = new Size(440, 260);
            loginPanel.BackColor = Color.White;
            loginPanel.Location = new Point(170, 75);
            loginPanel.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(loginPanel);

            Label lblTitle = new Label();
            lblTitle.Text = "نظام تحويل العملات";
            lblTitle.Font = new Font("Tahoma", 20, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(40, 70, 100);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.Location = new Point(20, 20);
            lblTitle.Size = new Size(400, 45);
            loginPanel.Controls.Add(lblTitle);

            Label lblUsername = new Label();
            lblUsername.Text = "اسم المستخدم";
            lblUsername.Font = new Font("Tahoma", 10);
            lblUsername.Location = new Point(285, 80);
            lblUsername.Size = new Size(120, 30);
            lblUsername.TextAlign = ContentAlignment.MiddleRight;
            loginPanel.Controls.Add(lblUsername);

            txtUsername = new TextBox();
            txtUsername.Text = "Admin";
            txtUsername.Font = new Font("Tahoma", 11);
            txtUsername.Location = new Point(35, 80);
            txtUsername.Size = new Size(250, 30);
            loginPanel.Controls.Add(txtUsername);

            Label lblPassword = new Label();
            lblPassword.Text = "كلمة المرور";
            lblPassword.Font = new Font("Tahoma", 10);
            lblPassword.Location = new Point(285, 125);
            lblPassword.Size = new Size(120, 30);
            lblPassword.TextAlign = ContentAlignment.MiddleRight;
            loginPanel.Controls.Add(lblPassword);

            txtPassword = new TextBox();
            txtPassword.Font = new Font("Tahoma", 11);
            txtPassword.Location = new Point(35, 125);
            txtPassword.Size = new Size(250, 30);
            txtPassword.UseSystemPasswordChar = true;
            loginPanel.Controls.Add(txtPassword);

            btnLogin = new Button();
            btnLogin.Text = "تسجيل الدخول";
            btnLogin.Font = new Font("Tahoma", 11);
            btnLogin.Location = new Point(35, 175);
            btnLogin.Size = new Size(370, 35);
            btnLogin.BackColor = Color.FromArgb(40, 110, 160);
            btnLogin.ForeColor = Color.White;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.Click += BtnLogin_Click;
            loginPanel.Controls.Add(btnLogin);

            this.AcceptButton = btnLogin;
        }

        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            if (txtUsername.Text == "Admin" &&
                txtPassword.Text == "123")
            {
                loginSuccessful = true;

                MessageBox.Show(
                    "تم تسجيل الدخول بنجاح",
                    "تسجيل الدخول",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                Form2 mainForm = new Form2();
                mainForm.Show();

                this.Hide();
            }
            else
            {
                MessageBox.Show(
                    "اسم المستخدم أو كلمة المرور غير صحيحة",
                    "خطأ في تسجيل الدخول",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtPassword.Clear();
                txtPassword.Focus();
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (!loginSuccessful)
            {
                Application.Exit();
            }

            base.OnFormClosing(e);
        }
    }
}

