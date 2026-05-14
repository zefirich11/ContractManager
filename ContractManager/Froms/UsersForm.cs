using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using ContractManager.Helpers;

namespace ContractManager.Forms
{
    public partial class UsersForm : Form
    {
        private string connectionString = DatabaseHelper.ConnectionString;
        private DataGridView dgv;
        private Button btnAdd, btnEdit, btnDelete, btnRefresh, btnClose;

        public UsersForm()
        {
            InitializeComponent();
            LoadUsers();
        }

        private void InitializeComponent()
        {
            this.Text = "👥 Управление пользователями";
            this.Size = new Size(700, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = ThemeColors.PrimaryDark;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            Label lblTitle = new Label { Text = "Управление пользователями", Font = new Font("Segoe UI", 18, FontStyle.Bold), ForeColor = ThemeColors.Accent, Location = new Point(20, 20), AutoSize = true };
            dgv = new DataGridView { Location = new Point(20, 70), Size = new Size(650, 320), BackgroundColor = ThemeColors.PrimaryLight, ForeColor = ThemeColors.Text, GridColor = ThemeColors.TextMuted, BorderStyle = BorderStyle.None, AllowUserToAddRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, SelectionMode = DataGridViewSelectionMode.FullRowSelect, ReadOnly = true };
            btnAdd = new Button { Text = "➕ Добавить", BackColor = ThemeColors.Success, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Size = new Size(100, 35), Location = new Point(20, 410), Cursor = Cursors.Hand };
            btnAdd.Click += (s, e) => AddUser();
            btnEdit = new Button { Text = "✏ Редактировать", BackColor = ThemeColors.Warning, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Size = new Size(100, 35), Location = new Point(130, 410), Cursor = Cursors.Hand };
            btnEdit.Click += (s, e) => EditUser();
            btnDelete = new Button { Text = "🗑 Удалить", BackColor = ThemeColors.Danger, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Size = new Size(100, 35), Location = new Point(240, 410), Cursor = Cursors.Hand };
            btnDelete.Click += (s, e) => DeleteUser();
            btnRefresh = new Button { Text = "🔄 Обновить", BackColor = ThemeColors.Accent, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Size = new Size(100, 35), Location = new Point(350, 410), Cursor = Cursors.Hand };
            btnRefresh.Click += (s, e) => LoadUsers();
            btnClose = new Button { Text = "Закрыть", BackColor = ThemeColors.TextMuted, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Size = new Size(100, 35), Location = new Point(570, 410), Cursor = Cursors.Hand };
            btnClose.Click += (s, e) => Close();
            Controls.Add(lblTitle);
            Controls.Add(dgv);
            Controls.Add(btnAdd);
            Controls.Add(btnEdit);
            Controls.Add(btnDelete);
            Controls.Add(btnRefresh);
            Controls.Add(btnClose);
        }

        private void LoadUsers()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (SqlDataAdapter da = new SqlDataAdapter("SELECT Id, Username, Role FROM Users", conn)) da.Fill(dt);
            }
            dgv.DataSource = dt;
            if (dgv.Columns.Contains("Id")) dgv.Columns["Id"].HeaderText = "ID";
            if (dgv.Columns.Contains("Username")) dgv.Columns["Username"].HeaderText = "Логин";
            if (dgv.Columns.Contains("Role")) dgv.Columns["Role"].HeaderText = "Роль";
        }

        private void AddUser()
        {
            Form f = new Form { Text = "Добавление пользователя", Size = new Size(350, 250), StartPosition = FormStartPosition.CenterParent, BackColor = ThemeColors.PrimaryDark, FormBorderStyle = FormBorderStyle.FixedDialog };
            TextBox txtLogin = new TextBox { Location = new Point(120, 30), Width = 180, BackColor = ThemeColors.PrimaryLight, ForeColor = ThemeColors.Text };
            TextBox txtPass = new TextBox { Location = new Point(120, 70), Width = 180, PasswordChar = '*', BackColor = ThemeColors.PrimaryLight, ForeColor = ThemeColors.Text };
            ComboBox cmbRole = new ComboBox { Location = new Point(120, 110), Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbRole.Items.AddRange(new[] { "Admin", "HROfficer" });
            cmbRole.SelectedIndex = 0;
            Button btnSave = new Button { Text = "Сохранить", BackColor = ThemeColors.Success, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Size = new Size(100, 35), Location = new Point(60, 160) };
            Button btnCancel = new Button { Text = "Отмена", BackColor = ThemeColors.Danger, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Size = new Size(100, 35), Location = new Point(170, 160) };
            btnCancel.Click += (s, e) => f.Close();
            btnSave.Click += (s, e) =>
            {
                if (string.IsNullOrEmpty(txtLogin.Text) || string.IsNullOrEmpty(txtPass.Text)) { MessageBox.Show("Заполните поля."); return; }
                string hashed = DatabaseHelper.HashPassword(txtPass.Text);
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = "INSERT INTO Users (Username, Password, Role) VALUES (@u, @p, @r)";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@u", txtLogin.Text);
                        cmd.Parameters.AddWithValue("@p", hashed);
                        cmd.Parameters.AddWithValue("@r", cmbRole.SelectedItem.ToString());
                        cmd.ExecuteNonQuery();
                    }
                }
                LoadUsers();
                f.Close();
            };
            f.Controls.Add(new Label { Text = "Логин:", ForeColor = ThemeColors.Text, Location = new Point(30, 35), AutoSize = true });
            f.Controls.Add(txtLogin);
            f.Controls.Add(new Label { Text = "Пароль:", ForeColor = ThemeColors.Text, Location = new Point(30, 75), AutoSize = true });
            f.Controls.Add(txtPass);
            f.Controls.Add(new Label { Text = "Роль:", ForeColor = ThemeColors.Text, Location = new Point(30, 115), AutoSize = true });
            f.Controls.Add(cmbRole);
            f.Controls.Add(btnSave);
            f.Controls.Add(btnCancel);
            f.ShowDialog();
        }

        private void EditUser()
        {
            if (dgv.CurrentRow == null) return;
            int id = (int)dgv.CurrentRow.Cells["Id"].Value;
            string oldLogin = dgv.CurrentRow.Cells["Username"].Value.ToString();
            string oldRole = dgv.CurrentRow.Cells["Role"].Value.ToString();
            Form f = new Form { Text = "Редактирование", Size = new Size(350, 250), StartPosition = FormStartPosition.CenterParent, BackColor = ThemeColors.PrimaryDark, FormBorderStyle = FormBorderStyle.FixedDialog };
            TextBox txtLogin = new TextBox { Text = oldLogin, Location = new Point(120, 30), Width = 180, BackColor = ThemeColors.PrimaryLight, ForeColor = ThemeColors.Text };
            TextBox txtPass = new TextBox { Location = new Point(120, 70), Width = 180, PasswordChar = '*', BackColor = ThemeColors.PrimaryLight, ForeColor = ThemeColors.Text };
            ComboBox cmbRole = new ComboBox { Location = new Point(120, 110), Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbRole.Items.AddRange(new[] { "Admin", "HROfficer" });
            cmbRole.SelectedItem = oldRole;
            Button btnSave = new Button { Text = "Сохранить", BackColor = ThemeColors.Success, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Size = new Size(100, 35), Location = new Point(60, 160) };
            Button btnCancel = new Button { Text = "Отмена", BackColor = ThemeColors.Danger, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Size = new Size(100, 35), Location = new Point(170, 160) };
            btnCancel.Click += (s, e) => f.Close();
            btnSave.Click += (s, e) =>
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    if (string.IsNullOrWhiteSpace(txtPass.Text))
                    {
                        string sql = "UPDATE Users SET Username=@u, Role=@r WHERE Id=@id";
                        using (SqlCommand cmd = new SqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@id", id);
                            cmd.Parameters.AddWithValue("@u", txtLogin.Text);
                            cmd.Parameters.AddWithValue("@r", cmbRole.SelectedItem.ToString());
                            cmd.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        string hashed = DatabaseHelper.HashPassword(txtPass.Text);
                        string sql = "UPDATE Users SET Username=@u, Password=@p, Role=@r WHERE Id=@id";
                        using (SqlCommand cmd = new SqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@id", id);
                            cmd.Parameters.AddWithValue("@u", txtLogin.Text);
                            cmd.Parameters.AddWithValue("@p", hashed);
                            cmd.Parameters.AddWithValue("@r", cmbRole.SelectedItem.ToString());
                            cmd.ExecuteNonQuery();
                        }
                    }
                }
                LoadUsers();
                f.Close();
            };
            f.Controls.Add(new Label { Text = "Логин:", ForeColor = ThemeColors.Text, Location = new Point(30, 35), AutoSize = true });
            f.Controls.Add(txtLogin);
            f.Controls.Add(new Label { Text = "Пароль (оставьте пустым, чтобы не менять):", ForeColor = ThemeColors.Text, Location = new Point(30, 70), AutoSize = true });
            f.Controls.Add(txtPass);
            f.Controls.Add(new Label { Text = "Роль:", ForeColor = ThemeColors.Text, Location = new Point(30, 115), AutoSize = true });
            f.Controls.Add(cmbRole);
            f.Controls.Add(btnSave);
            f.Controls.Add(btnCancel);
            f.ShowDialog();
        }

        private void DeleteUser()
        {
            if (dgv.CurrentRow == null) return;
            int id = (int)dgv.CurrentRow.Cells["Id"].Value;
            string login = dgv.CurrentRow.Cells["Username"].Value.ToString();
            if (login == "admin") { MessageBox.Show("Нельзя удалить администратора."); return; }
            if (MessageBox.Show($"Удалить {login}?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand($"DELETE FROM Users WHERE Id={id}", conn))
                        cmd.ExecuteNonQuery();
                }
                LoadUsers();
            }
        }
    }
}