using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using ContractManager.Helpers;

namespace ContractManager.Forms
{
    public partial class EmployeeForm : Form
    {
        private string connectionString = DatabaseHelper.ConnectionString;
        private int? employeeId;
        private TextBox txtTab, txtLast, txtFirst, txtMiddle, txtPhone, txtEmail;
        private DateTimePicker dtpBirth;
        private Button btnSave, btnCancel;

        public EmployeeForm(int? id = null)
        {
            employeeId = id;
            InitializeComponent();
            if (id.HasValue) LoadEmployee();
        }

        private void InitializeComponent()
        {
            this.Text = employeeId.HasValue ? "✏ Редактирование сотрудника" : "➕ Новый сотрудник";
            this.Size = new Size(450, 480);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = ThemeColors.PrimaryDark;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            int y = 20, labelWidth = 120, fieldWidth = 250, left = 50;
            AddField("Табельный номер:", ref txtTab, left, y, labelWidth, fieldWidth); y += 45;
            AddField("Фамилия:", ref txtLast, left, y, labelWidth, fieldWidth); y += 45;
            AddField("Имя:", ref txtFirst, left, y, labelWidth, fieldWidth); y += 45;
            AddField("Отчество:", ref txtMiddle, left, y, labelWidth, fieldWidth); y += 45;

            Label lblBirth = new Label { Text = "Дата рождения:", ForeColor = ThemeColors.Text, Location = new Point(left, y), AutoSize = true };
            dtpBirth = new DateTimePicker { Location = new Point(left + labelWidth + 10, y), Width = fieldWidth, Format = DateTimePickerFormat.Short };
            Controls.Add(lblBirth);
            Controls.Add(dtpBirth);
            y += 45;

            AddField("Телефон:", ref txtPhone, left, y, labelWidth, fieldWidth); y += 45;
            AddField("Email:", ref txtEmail, left, y, labelWidth, fieldWidth); y += 60;

            btnSave = new Button { Text = "Сохранить", BackColor = ThemeColors.Success, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Size = new Size(120, 40), Location = new Point(left, y) };
            btnCancel = new Button { Text = "Отмена", BackColor = ThemeColors.Danger, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Size = new Size(120, 40), Location = new Point(left + 140, y) };
            btnCancel.Click += (s, e) => DialogResult = DialogResult.Cancel;
            btnSave.Click += BtnSave_Click;
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
        }

        private void AddField(string label, ref TextBox textBox, int x, int y, int labelWidth, int fieldWidth)
        {
            Label lbl = new Label { Text = label, ForeColor = ThemeColors.Text, Location = new Point(x, y + 5), AutoSize = true };
            textBox = new TextBox { Location = new Point(x + labelWidth + 10, y), Width = fieldWidth, BackColor = ThemeColors.PrimaryLight, ForeColor = ThemeColors.Text, BorderStyle = BorderStyle.FixedSingle };
            Controls.Add(lbl);
            Controls.Add(textBox);
        }

        private void LoadEmployee()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = $"SELECT * FROM Сотрудники WHERE Id = {employeeId}";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        txtTab.Text = reader["Табельный_номер"].ToString();
                        txtLast.Text = reader["Фамилия"].ToString();
                        txtFirst.Text = reader["Имя"].ToString();
                        txtMiddle.Text = reader["Отчество"].ToString();
                        if (reader["Дата_рождения"] != DBNull.Value) dtpBirth.Value = (DateTime)reader["Дата_рождения"];
                        txtPhone.Text = reader["Телефон"].ToString();
                        txtEmail.Text = reader["Email"].ToString();
                    }
                }
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLast.Text) || string.IsNullOrWhiteSpace(txtFirst.Text))
            {
                MessageBox.Show("Фамилия и Имя обязательны!");
                return;
            }
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                if (employeeId.HasValue)
                {
                    string sql = @"UPDATE Сотрудники SET Табельный_номер=@tab, Фамилия=@last, Имя=@first, Отчество=@mid, 
                                    Дата_рождения=@birth, Телефон=@phone, Email=@email WHERE Id=@id";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", employeeId.Value);
                        cmd.Parameters.AddWithValue("@tab", txtTab.Text);
                        cmd.Parameters.AddWithValue("@last", txtLast.Text);
                        cmd.Parameters.AddWithValue("@first", txtFirst.Text);
                        cmd.Parameters.AddWithValue("@mid", txtMiddle.Text);
                        cmd.Parameters.AddWithValue("@birth", dtpBirth.Value);
                        cmd.Parameters.AddWithValue("@phone", txtPhone.Text);
                        cmd.Parameters.AddWithValue("@email", txtEmail.Text);
                        cmd.ExecuteNonQuery();
                    }
                }
                else
                {
                    string sql = @"INSERT INTO Сотрудники (Табельный_номер, Фамилия, Имя, Отчество, Дата_рождения, Телефон, Email)
                                   VALUES (@tab, @last, @first, @mid, @birth, @phone, @email)";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@tab", txtTab.Text);
                        cmd.Parameters.AddWithValue("@last", txtLast.Text);
                        cmd.Parameters.AddWithValue("@first", txtFirst.Text);
                        cmd.Parameters.AddWithValue("@mid", txtMiddle.Text);
                        cmd.Parameters.AddWithValue("@birth", dtpBirth.Value);
                        cmd.Parameters.AddWithValue("@phone", txtPhone.Text);
                        cmd.Parameters.AddWithValue("@email", txtEmail.Text);
                        cmd.ExecuteNonQuery();
                    }
                }
                DatabaseHelper.WriteLog(employeeId.HasValue ? "Изменение сотрудника" : "Добавление сотрудника", "Сотрудники", employeeId ?? 0);
            }
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}