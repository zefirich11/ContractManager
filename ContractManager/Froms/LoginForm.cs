using System;
using System.Drawing;
using System.Windows.Forms;
using ContractManager.Helpers;

namespace ContractManager.Forms
{
    public partial class LoginForm : Form
    {
        private ComboBox cmbRole;
        private TextBox txtPassword;
        private Button btnLogin, btnHelp, btnExit;
        private Label lblError;

        public LoginForm()
        {
            DatabaseHelper.EnsureDatabase();
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Авторизация";
            this.Size = new Size(450, 330);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = ThemeColors.PrimaryDark;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            Label lblTitle = new Label
            {
                Text = "🔐 Учёт трудовых договоров",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = ThemeColors.Accent,
                Location = new Point(80, 20),
                AutoSize = true
            };
            Label lblRole = new Label { Text = "Роль:", ForeColor = ThemeColors.Text, Location = new Point(60, 80), AutoSize = true };
            cmbRole = new ComboBox { Location = new Point(140, 77), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList, BackColor = ThemeColors.PrimaryLight, ForeColor = ThemeColors.Text };
            cmbRole.Items.AddRange(new[] { "Администратор", "Кадровик" });
            cmbRole.SelectedIndex = 0;
            Label lblPass = new Label { Text = "Пароль:", ForeColor = ThemeColors.Text, Location = new Point(60, 120), AutoSize = true };
            txtPassword = new TextBox { Location = new Point(140, 117), Width = 200, PasswordChar = '*', BackColor = ThemeColors.PrimaryLight, ForeColor = ThemeColors.Text, BorderStyle = BorderStyle.FixedSingle };
            lblError = new Label { ForeColor = ThemeColors.Danger, Location = new Point(60, 155), Size = new Size(280, 25), Text = "" };
            btnLogin = new Button { Text = "Войти", BackColor = ThemeColors.Success, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Size = new Size(100, 35), Location = new Point(60, 195), Cursor = Cursors.Hand };
            btnHelp = new Button { Text = "📖 Руководство", BackColor = ThemeColors.Accent, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Size = new Size(130, 35), Location = new Point(170, 195), Cursor = Cursors.Hand };
            btnExit = new Button { Text = "Выход", BackColor = ThemeColors.Danger, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Size = new Size(100, 35), Location = new Point(310, 195), Cursor = Cursors.Hand };
            Label lblDev = new Label { Text = "© 2026 Исаков Дмитрий Валерьевич", ForeColor = ThemeColors.TextMuted, Font = new Font("Segoe UI", 9), Location = new Point(120, 260), AutoSize = true };

            btnLogin.Click += BtnLogin_Click;
            btnHelp.Click += (s, e) => new HelpForm().ShowDialog();
            btnExit.Click += (s, e) => Application.Exit();

            Controls.Add(lblTitle);
            Controls.Add(lblRole);
            Controls.Add(cmbRole);
            Controls.Add(lblPass);
            Controls.Add(txtPassword);
            Controls.Add(lblError);
            Controls.Add(btnLogin);
            Controls.Add(btnHelp);
            Controls.Add(btnExit);
            Controls.Add(lblDev);
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string roleText = cmbRole.SelectedItem.ToString();
            string username = roleText == "Администратор" ? "admin" : "kadrovik";
            if (DatabaseHelper.ValidateUser(username, txtPassword.Text, out string role))
            {
                UserSession.CurrentUser = username;
                UserSession.CurrentRole = role;
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                lblError.Text = "Неверный пароль!";
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }
    }
}