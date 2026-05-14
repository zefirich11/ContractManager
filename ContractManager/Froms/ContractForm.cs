using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using ContractManager.Helpers;

namespace ContractManager.Forms
{
    public partial class ContractForm : Form
    {
        private string connectionString = DatabaseHelper.ConnectionString;
        private int? contractId;
        private ComboBox cmbEmployee;
        private TextBox txtNumber;
        private DateTimePicker dtpDate, dtpStart, dtpEnd;
        private NumericUpDown nudSalary;
        private ComboBox cmbStatus;
        private Button btnSave, btnCancel;

        public ContractForm(int? id = null)
        {
            contractId = id;
            InitializeComponent();
            LoadEmployees();
            if (id.HasValue) LoadContract();
        }

        private void InitializeComponent()
        {
            this.Text = contractId.HasValue ? "✏ Редактирование договора" : "➕ Новый договор";
            this.Size = new Size(500, 480);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = ThemeColors.PrimaryDark;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            int y = 20, labelWidth = 130, fieldWidth = 280, left = 40;
            Label lblEmp = new Label { Text = "Сотрудник:", ForeColor = ThemeColors.Text, Location = new Point(left, y + 5), AutoSize = true };
            cmbEmployee = new ComboBox { Location = new Point(left + labelWidth + 10, y), Width = fieldWidth, DropDownStyle = ComboBoxStyle.DropDownList, BackColor = ThemeColors.PrimaryLight, ForeColor = ThemeColors.Text };
            Controls.Add(lblEmp);
            Controls.Add(cmbEmployee);
            y += 45;

            AddField("Номер договора:", ref txtNumber, left, ref y, labelWidth, fieldWidth);
            AddDate("Дата заключения:", ref dtpDate, left, ref y, labelWidth, fieldWidth);
            AddNumeric("Оклад (руб.):", ref nudSalary, left, ref y, labelWidth, fieldWidth);
            AddDate("Дата начала:", ref dtpStart, left, ref y, labelWidth, fieldWidth);
            AddDate("Дата окончания:", ref dtpEnd, left, ref y, labelWidth, fieldWidth);

            Label lblStatus = new Label { Text = "Статус:", ForeColor = ThemeColors.Text, Location = new Point(left, y + 5), AutoSize = true };
            cmbStatus = new ComboBox { Location = new Point(left + labelWidth + 10, y), Width = fieldWidth, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbStatus.Items.AddRange(new[] { "Действует", "Расторгнут", "Истекает" });
            cmbStatus.SelectedIndex = 0;
            Controls.Add(lblStatus);
            Controls.Add(cmbStatus);
            y += 60;

            btnSave = new Button { Text = "Сохранить", BackColor = ThemeColors.Success, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Size = new Size(120, 40), Location = new Point(left, y) };
            btnCancel = new Button { Text = "Отмена", BackColor = ThemeColors.Danger, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Size = new Size(120, 40), Location = new Point(left + 140, y) };
            btnCancel.Click += (s, e) => DialogResult = DialogResult.Cancel;
            btnSave.Click += BtnSave_Click;
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
        }

        private void AddField(string label, ref TextBox textBox, int x, ref int y, int labelWidth, int fieldWidth)
        {
            Label lbl = new Label { Text = label, ForeColor = ThemeColors.Text, Location = new Point(x, y + 5), AutoSize = true };
            textBox = new TextBox { Location = new Point(x + labelWidth + 10, y), Width = fieldWidth, BackColor = ThemeColors.PrimaryLight, ForeColor = ThemeColors.Text, BorderStyle = BorderStyle.FixedSingle };
            Controls.Add(lbl);
            Controls.Add(textBox);
            y += 45;
        }

        private void AddDate(string label, ref DateTimePicker dtp, int x, ref int y, int labelWidth, int fieldWidth)
        {
            Label lbl = new Label { Text = label, ForeColor = ThemeColors.Text, Location = new Point(x, y + 5), AutoSize = true };
            dtp = new DateTimePicker { Location = new Point(x + labelWidth + 10, y), Width = fieldWidth, Format = DateTimePickerFormat.Short };
            Controls.Add(lbl);
            Controls.Add(dtp);
            y += 45;
        }

        private void AddNumeric(string label, ref NumericUpDown nud, int x, ref int y, int labelWidth, int fieldWidth)
        {
            Label lbl = new Label { Text = label, ForeColor = ThemeColors.Text, Location = new Point(x, y + 5), AutoSize = true };
            nud = new NumericUpDown { Location = new Point(x + labelWidth + 10, y), Width = fieldWidth, ThousandsSeparator = true, Maximum = 1000000, Minimum = 0, BackColor = ThemeColors.PrimaryLight, ForeColor = ThemeColors.Text };
            Controls.Add(lbl);
            Controls.Add(nud);
            y += 45;
        }

        private void LoadEmployees()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (SqlDataAdapter da = new SqlDataAdapter("SELECT Id, Фамилия + ' ' + Имя AS FullName FROM Сотрудники", conn))
                    da.Fill(dt);
            }
            cmbEmployee.DataSource = dt;
            cmbEmployee.DisplayMember = "FullName";
            cmbEmployee.ValueMember = "Id";
        }

        private void LoadContract()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = $"SELECT * FROM Договоры WHERE Id={contractId}";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        cmbEmployee.SelectedValue = reader["Сотрудник_Id"];
                        txtNumber.Text = reader["Номер"].ToString();
                        dtpDate.Value = (DateTime)reader["Дата_заключения"];
                        nudSalary.Value = (decimal)reader["Оклад"];
                        dtpStart.Value = (DateTime)reader["Дата_начала"];
                        if (reader["Дата_окончания"] != DBNull.Value) dtpEnd.Value = (DateTime)reader["Дата_окончания"];
                        cmbStatus.SelectedItem = reader["Статус"].ToString();
                    }
                }
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (cmbEmployee.SelectedValue == null || string.IsNullOrWhiteSpace(txtNumber.Text))
            {
                MessageBox.Show("Заполните все обязательные поля!");
                return;
            }
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                if (contractId.HasValue)
                {
                    string sql = @"UPDATE Договоры SET Номер=@num, Дата_заключения=@date, Сотрудник_Id=@emp, 
                                    Оклад=@salary, Дата_начала=@start, Дата_окончания=@end, Статус=@status WHERE Id=@id";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", contractId.Value);
                        cmd.Parameters.AddWithValue("@num", txtNumber.Text);
                        cmd.Parameters.AddWithValue("@date", dtpDate.Value);
                        cmd.Parameters.AddWithValue("@emp", cmbEmployee.SelectedValue);
                        cmd.Parameters.AddWithValue("@salary", nudSalary.Value);
                        cmd.Parameters.AddWithValue("@start", dtpStart.Value);
                        cmd.Parameters.AddWithValue("@end", dtpEnd.Value);
                        cmd.Parameters.AddWithValue("@status", cmbStatus.SelectedItem.ToString());
                        cmd.ExecuteNonQuery();
                    }
                }
                else
                {
                    string sql = @"INSERT INTO Договоры (Номер, Дата_заключения, Сотрудник_Id, Оклад, Дата_начала, Дата_окончания, Статус)
                                   VALUES (@num, @date, @emp, @salary, @start, @end, @status)";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@num", txtNumber.Text);
                        cmd.Parameters.AddWithValue("@date", dtpDate.Value);
                        cmd.Parameters.AddWithValue("@emp", cmbEmployee.SelectedValue);
                        cmd.Parameters.AddWithValue("@salary", nudSalary.Value);
                        cmd.Parameters.AddWithValue("@start", dtpStart.Value);
                        cmd.Parameters.AddWithValue("@end", dtpEnd.Value);
                        cmd.Parameters.AddWithValue("@status", cmbStatus.SelectedItem.ToString());
                        cmd.ExecuteNonQuery();
                    }
                }
                DatabaseHelper.WriteLog(contractId.HasValue ? "Изменение договора" : "Добавление договора", "Договоры", contractId ?? 0);
            }
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}