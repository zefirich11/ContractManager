using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using ContractManager.Helpers;

namespace ContractManager.Forms
{
    public partial class StaffForm : Form
    {
        private string connectionString = DatabaseHelper.ConnectionString;
        private DataGridView dgv;
        private Button btnAdd, btnEdit, btnDelete, btnRefresh, btnClose;

        public StaffForm()
        {
            InitializeComponent();
            LoadData();
        }

        private void InitializeComponent()
        {
            this.Text = "Штатное расписание";
            this.Size = new Size(800, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = ThemeColors.PrimaryDark;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            Label lblTitle = new Label { Text = "Штатное расписание", Font = new Font("Segoe UI", 18, FontStyle.Bold), ForeColor = ThemeColors.Accent, Location = new Point(20, 20), AutoSize = true };
            dgv = new DataGridView { Location = new Point(20, 70), Size = new Size(750, 350), BackgroundColor = ThemeColors.PrimaryLight, ForeColor = ThemeColors.Text, GridColor = ThemeColors.TextMuted, BorderStyle = BorderStyle.None, AllowUserToAddRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, SelectionMode = DataGridViewSelectionMode.FullRowSelect, ReadOnly = true };
            btnAdd = new Button { Text = "➕ Добавить", BackColor = ThemeColors.Success, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Size = new Size(100, 35), Location = new Point(20, 440), Cursor = Cursors.Hand };
            btnAdd.Click += (s, e) => AddRecord();
            btnEdit = new Button { Text = "✏ Редактировать", BackColor = ThemeColors.Warning, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Size = new Size(100, 35), Location = new Point(130, 440), Cursor = Cursors.Hand };
            btnEdit.Click += (s, e) => EditRecord();
            btnDelete = new Button { Text = "🗑 Удалить", BackColor = ThemeColors.Danger, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Size = new Size(100, 35), Location = new Point(240, 440), Cursor = Cursors.Hand };
            btnDelete.Click += (s, e) => DeleteRecord();
            btnRefresh = new Button { Text = "🔄 Обновить", BackColor = ThemeColors.Accent, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Size = new Size(100, 35), Location = new Point(350, 440), Cursor = Cursors.Hand };
            btnRefresh.Click += (s, e) => LoadData();
            btnClose = new Button { Text = "Закрыть", BackColor = ThemeColors.TextMuted, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Size = new Size(100, 35), Location = new Point(670, 440), Cursor = Cursors.Hand };
            btnClose.Click += (s, e) => Close();
            Controls.Add(lblTitle);
            Controls.Add(dgv);
            Controls.Add(btnAdd);
            Controls.Add(btnEdit);
            Controls.Add(btnDelete);
            Controls.Add(btnRefresh);
            Controls.Add(btnClose);
        }

        private void LoadData()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM ШтатноеРасписание", conn)) da.Fill(dt);
            }
            dgv.DataSource = dt;
        }

        private void AddRecord()
        {
            Form f = new Form { Text = "Добавить позицию", Size = new Size(400, 250), StartPosition = FormStartPosition.CenterParent, BackColor = ThemeColors.PrimaryDark, FormBorderStyle = FormBorderStyle.FixedDialog };
            TextBox txtPost = new TextBox { Location = new Point(120, 30), Width = 200 };
            NumericUpDown nudSalary = new NumericUpDown { Location = new Point(120, 70), Width = 200, Maximum = 500000, ThousandsSeparator = true };
            NumericUpDown nudCount = new NumericUpDown { Location = new Point(120, 110), Width = 200, DecimalPlaces = 2, Increment = 0.5m, Maximum = 10 };
            TextBox txtDep = new TextBox { Location = new Point(120, 150), Width = 200 };
            Button btnSave = new Button { Text = "Сохранить", Location = new Point(80, 190), Width = 100, BackColor = ThemeColors.Success, ForeColor = Color.White };
            Button btnCancel = new Button { Text = "Отмена", Location = new Point(200, 190), Width = 100, BackColor = ThemeColors.Danger, ForeColor = Color.White };
            btnCancel.Click += (s, e) => f.Close();
            btnSave.Click += (s, e) =>
            {
                if (string.IsNullOrEmpty(txtPost.Text)) { MessageBox.Show("Введите должность."); return; }
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = "INSERT INTO ШтатноеРасписание (Должность, Оклад, Количество_ставок, Отдел) VALUES (@p, @s, @c, @d)";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@p", txtPost.Text);
                        cmd.Parameters.AddWithValue("@s", nudSalary.Value);
                        cmd.Parameters.AddWithValue("@c", nudCount.Value);
                        cmd.Parameters.AddWithValue("@d", txtDep.Text);
                        cmd.ExecuteNonQuery();
                    }
                }
                LoadData();
                f.Close();
            };
            f.Controls.Add(new Label { Text = "Должность:", Location = new Point(30, 33), AutoSize = true });
            f.Controls.Add(txtPost);
            f.Controls.Add(new Label { Text = "Оклад (руб.):", Location = new Point(30, 73), AutoSize = true });
            f.Controls.Add(nudSalary);
            f.Controls.Add(new Label { Text = "Кол-во ставок:", Location = new Point(30, 113), AutoSize = true });
            f.Controls.Add(nudCount);
            f.Controls.Add(new Label { Text = "Отдел:", Location = new Point(30, 153), AutoSize = true });
            f.Controls.Add(txtDep);
            f.Controls.Add(btnSave);
            f.Controls.Add(btnCancel);
            f.ShowDialog();
        }

        private void EditRecord()
        {
            if (dgv.CurrentRow == null) return;
            int id = (int)dgv.CurrentRow.Cells["Id"].Value;
            string post = dgv.CurrentRow.Cells["Должность"].Value.ToString();
            decimal salary = (decimal)dgv.CurrentRow.Cells["Оклад"].Value;
            decimal count = (decimal)dgv.CurrentRow.Cells["Количество_ставок"].Value;
            string dep = dgv.CurrentRow.Cells["Отдел"].Value?.ToString();
            Form f = new Form { Text = "Редактировать", Size = new Size(400, 250), StartPosition = FormStartPosition.CenterParent, BackColor = ThemeColors.PrimaryDark, FormBorderStyle = FormBorderStyle.FixedDialog };
            TextBox txtPost = new TextBox { Text = post, Location = new Point(120, 30), Width = 200 };
            NumericUpDown nudSalary = new NumericUpDown { Value = salary, Location = new Point(120, 70), Width = 200, Maximum = 500000, ThousandsSeparator = true };
            NumericUpDown nudCount = new NumericUpDown { Value = count, Location = new Point(120, 110), Width = 200, DecimalPlaces = 2, Increment = 0.5m, Maximum = 10 };
            TextBox txtDep = new TextBox { Text = dep, Location = new Point(120, 150), Width = 200 };
            Button btnSave = new Button { Text = "Сохранить", Location = new Point(80, 190), Width = 100, BackColor = ThemeColors.Success, ForeColor = Color.White };
            Button btnCancel = new Button { Text = "Отмена", Location = new Point(200, 190), Width = 100, BackColor = ThemeColors.Danger, ForeColor = Color.White };
            btnCancel.Click += (s, e) => f.Close();
            btnSave.Click += (s, e) =>
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = "UPDATE ШтатноеРасписание SET Должность=@p, Оклад=@s, Количество_ставок=@c, Отдел=@d WHERE Id=@id";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.Parameters.AddWithValue("@p", txtPost.Text);
                        cmd.Parameters.AddWithValue("@s", nudSalary.Value);
                        cmd.Parameters.AddWithValue("@c", nudCount.Value);
                        cmd.Parameters.AddWithValue("@d", txtDep.Text);
                        cmd.ExecuteNonQuery();
                    }
                }
                LoadData();
                f.Close();
            };
            f.Controls.Add(new Label { Text = "Должность:", Location = new Point(30, 33), AutoSize = true });
            f.Controls.Add(txtPost);
            f.Controls.Add(new Label { Text = "Оклад (руб.):", Location = new Point(30, 73), AutoSize = true });
            f.Controls.Add(nudSalary);
            f.Controls.Add(new Label { Text = "Кол-во ставок:", Location = new Point(30, 113), AutoSize = true });
            f.Controls.Add(nudCount);
            f.Controls.Add(new Label { Text = "Отдел:", Location = new Point(30, 153), AutoSize = true });
            f.Controls.Add(txtDep);
            f.Controls.Add(btnSave);
            f.Controls.Add(btnCancel);
            f.ShowDialog();
        }

        private void DeleteRecord()
        {
            if (dgv.CurrentRow == null) return;
            int id = (int)dgv.CurrentRow.Cells["Id"].Value;
            if (MessageBox.Show("Удалить запись?", "", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand($"DELETE FROM ШтатноеРасписание WHERE Id={id}", conn))
                        cmd.ExecuteNonQuery();
                }
                LoadData();
            }
        }
    }
}