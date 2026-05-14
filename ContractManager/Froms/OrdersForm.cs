using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using ContractManager.Helpers;

namespace ContractManager.Forms
{
    public partial class OrdersForm : Form
    {
        private string connectionString = DatabaseHelper.ConnectionString;
        private DataGridView dgv;
        private Button btnAdd, btnEdit, btnDelete, btnRefresh, btnClose;

        public OrdersForm()
        {
            InitializeComponent();
            LoadData();
        }

        private void InitializeComponent()
        {
            this.Text = "Приказы";
            this.Size = new Size(900, 550);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = ThemeColors.PrimaryDark;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            Label lblTitle = new Label { Text = "Приказы", Font = new Font("Segoe UI", 18, FontStyle.Bold), ForeColor = ThemeColors.Accent, Location = new Point(20, 20), AutoSize = true };
            dgv = new DataGridView { Location = new Point(20, 70), Size = new Size(850, 400), BackgroundColor = ThemeColors.PrimaryLight, ForeColor = ThemeColors.Text, GridColor = ThemeColors.TextMuted, BorderStyle = BorderStyle.None, AllowUserToAddRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, SelectionMode = DataGridViewSelectionMode.FullRowSelect, ReadOnly = true };
            btnAdd = new Button { Text = "➕ Добавить", BackColor = ThemeColors.Success, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Size = new Size(100, 35), Location = new Point(20, 490), Cursor = Cursors.Hand };
            btnAdd.Click += (s, e) => AddOrder();
            btnEdit = new Button { Text = "✏ Редактировать", BackColor = ThemeColors.Warning, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Size = new Size(100, 35), Location = new Point(130, 490), Cursor = Cursors.Hand };
            btnEdit.Click += (s, e) => EditOrder();
            btnDelete = new Button { Text = "🗑 Удалить", BackColor = ThemeColors.Danger, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Size = new Size(100, 35), Location = new Point(240, 490), Cursor = Cursors.Hand };
            btnDelete.Click += (s, e) => DeleteOrder();
            btnRefresh = new Button { Text = "🔄 Обновить", BackColor = ThemeColors.Accent, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Size = new Size(100, 35), Location = new Point(350, 490), Cursor = Cursors.Hand };
            btnRefresh.Click += (s, e) => LoadData();
            btnClose = new Button { Text = "Закрыть", BackColor = ThemeColors.TextMuted, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Size = new Size(100, 35), Location = new Point(770, 490), Cursor = Cursors.Hand };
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
                string sql = @"SELECT п.Id, п.Номер, п.Дата, с.Фамилия + ' ' + с.Имя AS Сотрудник, п.Тип_приказа, п.Описание 
                               FROM Приказы п INNER JOIN Сотрудники с ON п.Сотрудник_Id = с.Id";
                using (SqlDataAdapter da = new SqlDataAdapter(sql, conn)) da.Fill(dt);
            }
            dgv.DataSource = dt;
        }

        private void AddOrder()
        {
            Form f = new Form { Text = "Новый приказ", Size = new Size(500, 400), StartPosition = FormStartPosition.CenterParent, BackColor = ThemeColors.PrimaryDark, FormBorderStyle = FormBorderStyle.FixedDialog };
            ComboBox cmbEmp = new ComboBox { Location = new Point(120, 30), Width = 300, DropDownStyle = ComboBoxStyle.DropDownList };
            TextBox txtNum = new TextBox { Location = new Point(120, 70), Width = 200 };
            DateTimePicker dtp = new DateTimePicker { Location = new Point(120, 110), Width = 200 };
            ComboBox cmbType = new ComboBox { Location = new Point(120, 150), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbType.Items.AddRange(new[] { "Приём", "Увольнение", "Перевод", "Отпуск", "Премия" });
            TextBox txtDesc = new TextBox { Location = new Point(120, 190), Width = 300, Multiline = true, Height = 80 };
            Button btnSave = new Button { Text = "Сохранить", Location = new Point(150, 300), Width = 100, BackColor = ThemeColors.Success, ForeColor = Color.White };
            Button btnCancel = new Button { Text = "Отмена", Location = new Point(270, 300), Width = 100, BackColor = ThemeColors.Danger, ForeColor = Color.White };
            btnCancel.Click += (s, e) => f.Close();

            // загрузим сотрудников
            DataTable empDt = new DataTable();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (SqlDataAdapter da = new SqlDataAdapter("SELECT Id, Фамилия + ' ' + Имя AS Name FROM Сотрудники", conn))
                    da.Fill(empDt);
            }
            cmbEmp.DataSource = empDt;
            cmbEmp.DisplayMember = "Name";
            cmbEmp.ValueMember = "Id";

            btnSave.Click += (s, e) =>
            {
                if (cmbEmp.SelectedValue == null || string.IsNullOrEmpty(txtNum.Text))
                {
                    MessageBox.Show("Заполните обязательные поля (сотрудник, номер).");
                    return;
                }
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = "INSERT INTO Приказы (Номер, Дата, Сотрудник_Id, Тип_приказа, Описание) VALUES (@num, @date, @emp, @type, @desc)";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@num", txtNum.Text);
                        cmd.Parameters.AddWithValue("@date", dtp.Value);
                        cmd.Parameters.AddWithValue("@emp", cmbEmp.SelectedValue);
                        cmd.Parameters.AddWithValue("@type", cmbType.SelectedItem?.ToString() ?? "");
                        cmd.Parameters.AddWithValue("@desc", txtDesc.Text);
                        cmd.ExecuteNonQuery();
                    }
                }
                LoadData();
                f.Close();
            };
            f.Controls.Add(new Label { Text = "Сотрудник:", Location = new Point(30, 33), AutoSize = true });
            f.Controls.Add(cmbEmp);
            f.Controls.Add(new Label { Text = "Номер приказа:", Location = new Point(30, 73), AutoSize = true });
            f.Controls.Add(txtNum);
            f.Controls.Add(new Label { Text = "Дата:", Location = new Point(30, 113), AutoSize = true });
            f.Controls.Add(dtp);
            f.Controls.Add(new Label { Text = "Тип:", Location = new Point(30, 153), AutoSize = true });
            f.Controls.Add(cmbType);
            f.Controls.Add(new Label { Text = "Описание:", Location = new Point(30, 193), AutoSize = true });
            f.Controls.Add(txtDesc);
            f.Controls.Add(btnSave);
            f.Controls.Add(btnCancel);
            f.ShowDialog();
        }

        private void EditOrder()
        {
            if (dgv.CurrentRow == null) return;
            int id = (int)dgv.CurrentRow.Cells["Id"].Value;
            string number = dgv.CurrentRow.Cells["Номер"].Value.ToString();
            DateTime date = (DateTime)dgv.CurrentRow.Cells["Дата"].Value;
            string type = dgv.CurrentRow.Cells["Тип_приказа"].Value.ToString();
            string desc = dgv.CurrentRow.Cells["Описание"]?.ToString() ?? "";
            int empId = 0; // получим через отдельный запрос или из строки
            // для простоты сделаем запрос
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = "SELECT Сотрудник_Id FROM Приказы WHERE Id=@id";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    empId = (int)cmd.ExecuteScalar();
                }
            }
            Form f = new Form { Text = "Редактирование", Size = new Size(500, 400), StartPosition = FormStartPosition.CenterParent, BackColor = ThemeColors.PrimaryDark, FormBorderStyle = FormBorderStyle.FixedDialog };
            ComboBox cmbEmp = new ComboBox { Location = new Point(120, 30), Width = 300, DropDownStyle = ComboBoxStyle.DropDownList };
            DataTable empDt = new DataTable();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (SqlDataAdapter da = new SqlDataAdapter("SELECT Id, Фамилия + ' ' + Имя AS Name FROM Сотрудники", conn))
                    da.Fill(empDt);
            }
            cmbEmp.DataSource = empDt;
            cmbEmp.DisplayMember = "Name";
            cmbEmp.ValueMember = "Id";
            cmbEmp.SelectedValue = empId;
            TextBox txtNum = new TextBox { Text = number, Location = new Point(120, 70), Width = 200 };
            DateTimePicker dtp = new DateTimePicker { Value = date, Location = new Point(120, 110), Width = 200 };
            ComboBox cmbType = new ComboBox { Location = new Point(120, 150), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbType.Items.AddRange(new[] { "Приём", "Увольнение", "Перевод", "Отпуск", "Премия" });
            cmbType.Text = type;
            TextBox txtDesc = new TextBox { Text = desc, Location = new Point(120, 190), Width = 300, Multiline = true, Height = 80 };
            Button btnSave = new Button { Text = "Сохранить", Location = new Point(150, 300), Width = 100, BackColor = ThemeColors.Success, ForeColor = Color.White };
            Button btnCancel = new Button { Text = "Отмена", Location = new Point(270, 300), Width = 100, BackColor = ThemeColors.Danger, ForeColor = Color.White };
            btnCancel.Click += (s, e) => f.Close();
            btnSave.Click += (s, e) =>
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = "UPDATE Приказы SET Номер=@num, Дата=@date, Сотрудник_Id=@emp, Тип_приказа=@type, Описание=@desc WHERE Id=@id";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.Parameters.AddWithValue("@num", txtNum.Text);
                        cmd.Parameters.AddWithValue("@date", dtp.Value);
                        cmd.Parameters.AddWithValue("@emp", cmbEmp.SelectedValue);
                        cmd.Parameters.AddWithValue("@type", cmbType.SelectedItem?.ToString() ?? "");
                        cmd.Parameters.AddWithValue("@desc", txtDesc.Text);
                        cmd.ExecuteNonQuery();
                    }
                }
                LoadData();
                f.Close();
            };
            f.Controls.Add(new Label { Text = "Сотрудник:", Location = new Point(30, 33), AutoSize = true });
            f.Controls.Add(cmbEmp);
            f.Controls.Add(new Label { Text = "Номер приказа:", Location = new Point(30, 73), AutoSize = true });
            f.Controls.Add(txtNum);
            f.Controls.Add(new Label { Text = "Дата:", Location = new Point(30, 113), AutoSize = true });
            f.Controls.Add(dtp);
            f.Controls.Add(new Label { Text = "Тип:", Location = new Point(30, 153), AutoSize = true });
            f.Controls.Add(cmbType);
            f.Controls.Add(new Label { Text = "Описание:", Location = new Point(30, 193), AutoSize = true });
            f.Controls.Add(txtDesc);
            f.Controls.Add(btnSave);
            f.Controls.Add(btnCancel);
            f.ShowDialog();
        }

        private void DeleteOrder()
        {
            if (dgv.CurrentRow == null) return;
            int id = (int)dgv.CurrentRow.Cells["Id"].Value;
            if (MessageBox.Show("Удалить приказ?", "", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand($"DELETE FROM Приказы WHERE Id={id}", conn))
                        cmd.ExecuteNonQuery();
                }
                LoadData();
            }
        }
    }
}