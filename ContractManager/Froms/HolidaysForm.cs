using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using ContractManager.Helpers;

namespace ContractManager.Forms
{
    public partial class HolidaysForm : Form
    {
        private string connectionString = DatabaseHelper.ConnectionString;
        private DataGridView dgv;
        private Button btnAdd, btnEdit, btnDelete, btnRefresh, btnClose;

        public HolidaysForm()
        {
            InitializeComponent();
            LoadData();
        }

        private void InitializeComponent()
        {
            this.Text = "График отпусков";
            this.Size = new Size(800, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = ThemeColors.PrimaryDark;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            Label lblTitle = new Label { Text = "Отпуска", Font = new Font("Segoe UI", 18, FontStyle.Bold), ForeColor = ThemeColors.Accent, Location = new Point(20, 20), AutoSize = true };
            dgv = new DataGridView { Location = new Point(20, 70), Size = new Size(750, 350), BackgroundColor = ThemeColors.PrimaryLight, ForeColor = ThemeColors.Text, GridColor = ThemeColors.TextMuted, BorderStyle = BorderStyle.None, AllowUserToAddRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, SelectionMode = DataGridViewSelectionMode.FullRowSelect, ReadOnly = true };
            btnAdd = new Button { Text = "➕ Добавить", BackColor = ThemeColors.Success, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Size = new Size(100, 35), Location = new Point(20, 440), Cursor = Cursors.Hand };
            btnAdd.Click += (s, e) => AddHoliday();
            btnEdit = new Button { Text = "✏ Редактировать", BackColor = ThemeColors.Warning, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Size = new Size(100, 35), Location = new Point(130, 440), Cursor = Cursors.Hand };
            btnEdit.Click += (s, e) => EditHoliday();
            btnDelete = new Button { Text = "🗑 Удалить", BackColor = ThemeColors.Danger, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Size = new Size(100, 35), Location = new Point(240, 440), Cursor = Cursors.Hand };
            btnDelete.Click += (s, e) => DeleteHoliday();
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
                string sql = @"SELECT о.Id, с.Фамилия + ' ' + с.Имя AS Сотрудник, о.Дата_начала, о.Дата_окончания, о.Тип_отпуска 
                               FROM Отпуска о INNER JOIN Сотрудники с ON о.Сотрудник_Id = с.Id";
                using (SqlDataAdapter da = new SqlDataAdapter(sql, conn)) da.Fill(dt);
            }
            dgv.DataSource = dt;
        }

        private void AddHoliday()
        {
            Form f = new Form { Text = "Добавить отпуск", Size = new Size(400, 250), StartPosition = FormStartPosition.CenterParent, BackColor = ThemeColors.PrimaryDark, FormBorderStyle = FormBorderStyle.FixedDialog };
            ComboBox cmbEmp = new ComboBox { Location = new Point(120, 30), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
            DateTimePicker dtpStart = new DateTimePicker { Location = new Point(120, 70), Width = 200 };
            DateTimePicker dtpEnd = new DateTimePicker { Location = new Point(120, 110), Width = 200 };
            ComboBox cmbType = new ComboBox { Location = new Point(120, 150), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbType.Items.AddRange(new[] { "Ежегодный", "Учебный", "Без сохранения" });
            Button btnSave = new Button { Text = "Сохранить", Location = new Point(80, 190), Width = 100, BackColor = ThemeColors.Success, ForeColor = Color.White };
            Button btnCancel = new Button { Text = "Отмена", Location = new Point(200, 190), Width = 100, BackColor = ThemeColors.Danger, ForeColor = Color.White };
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
                if (cmbEmp.SelectedValue == null) { MessageBox.Show("Выберите сотрудника."); return; }
                if (dtpStart.Value > dtpEnd.Value) { MessageBox.Show("Дата начала не может быть позже даты окончания."); return; }
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = "INSERT INTO Отпуска (Сотрудник_Id, Дата_начала, Дата_окончания, Тип_отпуска) VALUES (@emp, @start, @end, @type)";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@emp", cmbEmp.SelectedValue);
                        cmd.Parameters.AddWithValue("@start", dtpStart.Value);
                        cmd.Parameters.AddWithValue("@end", dtpEnd.Value);
                        cmd.Parameters.AddWithValue("@type", cmbType.SelectedItem?.ToString() ?? "Ежегодный");
                        cmd.ExecuteNonQuery();
                    }
                }
                LoadData();
                f.Close();
            };
            f.Controls.Add(new Label { Text = "Сотрудник:", Location = new Point(30, 33), AutoSize = true });
            f.Controls.Add(cmbEmp);
            f.Controls.Add(new Label { Text = "Дата начала:", Location = new Point(30, 73), AutoSize = true });
            f.Controls.Add(dtpStart);
            f.Controls.Add(new Label { Text = "Дата окончания:", Location = new Point(30, 113), AutoSize = true });
            f.Controls.Add(dtpEnd);
            f.Controls.Add(new Label { Text = "Тип отпуска:", Location = new Point(30, 153), AutoSize = true });
            f.Controls.Add(cmbType);
            f.Controls.Add(btnSave);
            f.Controls.Add(btnCancel);
            f.ShowDialog();
        }

        private void EditHoliday()
        {
            if (dgv.CurrentRow == null) return;
            int id = (int)dgv.CurrentRow.Cells["Id"].Value;
            // Получить данные из строки (сотрудник, даты, тип)
            // Упростим: сделаем запрос
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = "SELECT * FROM Отпуска WHERE Id=@id";
                using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
                {
                    da.SelectCommand.Parameters.AddWithValue("@id", id);
                    da.Fill(dt);
                }
            }
            if (dt.Rows.Count == 0) return;
            var row = dt.Rows[0];
            int empId = (int)row["Сотрудник_Id"];
            DateTime start = (DateTime)row["Дата_начала"];
            DateTime end = (DateTime)row["Дата_окончания"];
            string type = row["Тип_отпуска"].ToString();

            Form f = new Form { Text = "Редактировать", Size = new Size(400, 250), StartPosition = FormStartPosition.CenterParent, BackColor = ThemeColors.PrimaryDark, FormBorderStyle = FormBorderStyle.FixedDialog };
            ComboBox cmbEmp = new ComboBox { Location = new Point(120, 30), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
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
            DateTimePicker dtpStart = new DateTimePicker { Value = start, Location = new Point(120, 70), Width = 200 };
            DateTimePicker dtpEnd = new DateTimePicker { Value = end, Location = new Point(120, 110), Width = 200 };
            ComboBox cmbType = new ComboBox { Location = new Point(120, 150), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbType.Items.AddRange(new[] { "Ежегодный", "Учебный", "Без сохранения" });
            cmbType.Text = type;
            Button btnSave = new Button { Text = "Сохранить", Location = new Point(80, 190), Width = 100, BackColor = ThemeColors.Success, ForeColor = Color.White };
            Button btnCancel = new Button { Text = "Отмена", Location = new Point(200, 190), Width = 100, BackColor = ThemeColors.Danger, ForeColor = Color.White };
            btnCancel.Click += (s, e) => f.Close();
            btnSave.Click += (s, e) =>
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = "UPDATE Отпуска SET Сотрудник_Id=@emp, Дата_начала=@start, Дата_окончания=@end, Тип_отпуска=@type WHERE Id=@id";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.Parameters.AddWithValue("@emp", cmbEmp.SelectedValue);
                        cmd.Parameters.AddWithValue("@start", dtpStart.Value);
                        cmd.Parameters.AddWithValue("@end", dtpEnd.Value);
                        cmd.Parameters.AddWithValue("@type", cmbType.SelectedItem?.ToString() ?? "Ежегодный");
                        cmd.ExecuteNonQuery();
                    }
                }
                LoadData();
                f.Close();
            };
            f.Controls.Add(new Label { Text = "Сотрудник:", Location = new Point(30, 33), AutoSize = true });
            f.Controls.Add(cmbEmp);
            f.Controls.Add(new Label { Text = "Дата начала:", Location = new Point(30, 73), AutoSize = true });
            f.Controls.Add(dtpStart);
            f.Controls.Add(new Label { Text = "Дата окончания:", Location = new Point(30, 113), AutoSize = true });
            f.Controls.Add(dtpEnd);
            f.Controls.Add(new Label { Text = "Тип отпуска:", Location = new Point(30, 153), AutoSize = true });
            f.Controls.Add(cmbType);
            f.Controls.Add(btnSave);
            f.Controls.Add(btnCancel);
            f.ShowDialog();
        }

        private void DeleteHoliday()
        {
            if (dgv.CurrentRow == null) return;
            int id = (int)dgv.CurrentRow.Cells["Id"].Value;
            if (MessageBox.Show("Удалить запись?", "", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand($"DELETE FROM Отпуска WHERE Id={id}", conn))
                        cmd.ExecuteNonQuery();
                }
                LoadData();
            }
        }
    }
}