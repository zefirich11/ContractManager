using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using ContractManager.Helpers;

namespace ContractManager.Forms
{
    public partial class ReportsForm : Form
    {
        private string connectionString = DatabaseHelper.ConnectionString;
        private ComboBox cmbReport;
        private DataGridView dgv;
        private Button btnGenerate, btnExportCsv, btnExportExcel, btnClose;
        private TableLayoutPanel mainLayout;

        public ReportsForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Отчёты";
            this.Size = new Size(1000, 650);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = ThemeColors.PrimaryDark;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            // ----- Основной TableLayoutPanel -----
            mainLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                BackColor = ThemeColors.PrimaryDark,
                Padding = new Padding(10)
            };
            mainLayout.RowStyles.Clear();
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 100)); // Верхняя панель с элементами
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));   // Таблица

            // ----- Верхняя панель -----
            Panel topPanel = new Panel { Dock = DockStyle.Fill, BackColor = ThemeColors.PrimaryLight };

            Label lblTitle = new Label
            {
                Text = "Генерация отчётов",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = ThemeColors.Accent,
                Location = new Point(10, 10),
                AutoSize = true
            };

            Label lblSelect = new Label
            {
                Text = "Выберите отчёт:",
                ForeColor = ThemeColors.Text,
                Location = new Point(10, 55),
                AutoSize = true
            };

            cmbReport = new ComboBox
            {
                Location = new Point(140, 52),
                Width = 300,
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = ThemeColors.PrimaryLight,
                ForeColor = ThemeColors.Text
            };
            cmbReport.Items.AddRange(new string[]
            {
                "Список сотрудников",
                "Список договоров",
                "Договоры с истекающим сроком (30 дней)",
                "Сводка по зарплатам"
            });
            cmbReport.SelectedIndex = 0;

            btnGenerate = new Button
            {
                Text = "Сформировать",
                BackColor = ThemeColors.Success,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(120, 35),
                Location = new Point(460, 50),
                Cursor = Cursors.Hand
            };
            btnGenerate.Click += (s, e) => GenerateReport();

            btnExportCsv = new Button
            {
                Text = "Экспорт в CSV",
                BackColor = ThemeColors.Warning,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(120, 35),
                Location = new Point(590, 50),
                Cursor = Cursors.Hand
            };
            btnExportCsv.Click += (s, e) => ExportToCsv();

            btnExportExcel = new Button
            {
                Text = "Экспорт в Excel",
                BackColor = ThemeColors.Warning,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(120, 35),
                Location = new Point(720, 50),
                Cursor = Cursors.Hand
            };
            btnExportExcel.Click += (s, e) => ExportToExcel();

            btnClose = new Button
            {
                Text = "Закрыть",
                BackColor = ThemeColors.Danger,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(100, 35),
                Location = new Point(850, 50),
                Cursor = Cursors.Hand
            };
            btnClose.Click += (s, e) => Close();

            topPanel.Controls.Add(lblTitle);
            topPanel.Controls.Add(lblSelect);
            topPanel.Controls.Add(cmbReport);
            topPanel.Controls.Add(btnGenerate);
            topPanel.Controls.Add(btnExportCsv);
            topPanel.Controls.Add(btnExportExcel);
            topPanel.Controls.Add(btnClose);

            // ----- Таблица -----
            dgv = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = ThemeColors.PrimaryLight,
                ForeColor = Color.White,
                GridColor = ThemeColors.TextMuted,
                BorderStyle = BorderStyle.None,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                RowHeadersVisible = false,
                Font = new Font("Segoe UI", 11)
            };
            dgv.DefaultCellStyle.ForeColor = Color.White;
            dgv.DefaultCellStyle.BackColor = ThemeColors.PrimaryLight;
            dgv.DefaultCellStyle.SelectionBackColor = ThemeColors.Accent;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = ThemeColors.Accent;
            dgv.EnableHeadersVisualStyles = false;

            mainLayout.Controls.Add(topPanel, 0, 0);
            mainLayout.Controls.Add(dgv, 0, 1);

            this.Controls.Add(mainLayout);
        }

        private void GenerateReport()
        {
            string query = "";
            switch (cmbReport.SelectedIndex)
            {
                case 0:
                    query = "SELECT Id, Табельный_номер, Фамилия, Имя, Отчество, Телефон, Email FROM Сотрудники ORDER BY Фамилия";
                    break;
                case 1:
                    query = @"SELECT д.Id, д.Номер, с.Фамилия + ' ' + с.Имя AS Сотрудник, д.Оклад, д.Статус 
                              FROM Договоры д INNER JOIN Сотрудники с ON д.Сотрудник_Id = с.Id";
                    break;
                case 2:
                    query = @"SELECT д.Id, д.Номер, с.Фамилия + ' ' + с.Имя AS Сотрудник, д.Оклад, д.Дата_окончания, 
                              DATEDIFF(day, GETDATE(), д.Дата_окончания) AS Дней_до_окончания
                              FROM Договоры д INNER JOIN Сотрудники с ON д.Сотрудник_Id = с.Id
                              WHERE д.Статус = 'Действует' AND д.Дата_окончания IS NOT NULL 
                              AND д.Дата_окончания <= DATEADD(day, 30, GETDATE())";
                    break;
                case 3:
                    query = @"SELECT с.Фамилия + ' ' + с.Имя AS Сотрудник, д.Оклад, 
                              ISNULL(CONVERT(NVARCHAR, д.Дата_окончания, 104), 'Бессрочный') AS Срок_действия, д.Статус 
                              FROM Договоры д INNER JOIN Сотрудники с ON д.Сотрудник_Id = с.Id ORDER BY д.Оклад DESC";
                    break;
            }

            try
            {
                DataTable dt = new DataTable();
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlDataAdapter da = new SqlDataAdapter(query, conn))
                    {
                        da.Fill(dt);
                    }
                }
                dgv.DataSource = dt;
                this.Text = $"📊 Отчёт - {cmbReport.SelectedItem} ({dt.Rows.Count} записей)";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка формирования отчёта: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ExportToCsv()
        {
            if (dgv.DataSource == null || dgv.Rows.Count == 0)
            {
                MessageBox.Show("Нет данных для экспорта. Сначала сформируйте отчёт.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "CSV файлы (*.csv)|*.csv",
                FileName = $"Отчёт_{DateTime.Now:yyyyMMdd_HHmmss}.csv"
            };
            if (sfd.ShowDialog() != DialogResult.OK) return;

            DataTable dt = dgv.DataSource as DataTable;
            StringBuilder sb = new StringBuilder();

            // Заголовки
            for (int i = 0; i < dt.Columns.Count; i++)
                sb.Append(dt.Columns[i].ColumnName + (i < dt.Columns.Count - 1 ? ";" : ""));
            sb.AppendLine();

            // Данные
            foreach (DataRow row in dt.Rows)
            {
                for (int i = 0; i < dt.Columns.Count; i++)
                    sb.Append(row[i].ToString().Replace(";", ",") + (i < dt.Columns.Count - 1 ? ";" : ""));
                sb.AppendLine();
            }

            File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
            MessageBox.Show($"Экспорт в CSV завершён!\nФайл сохранён: {sfd.FileName}", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ExportToExcel()
        {
            if (dgv.DataSource == null || dgv.Rows.Count == 0)
            {
                MessageBox.Show("Нет данных для экспорта. Сначала сформируйте отчёт.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "Excel файлы (*.xls)|*.xls",
                FileName = $"Отчёт_{DateTime.Now:yyyyMMdd_HHmmss}.xls"
            };
            if (sfd.ShowDialog() != DialogResult.OK) return;

            DataTable dt = dgv.DataSource as DataTable;
            using (StreamWriter sw = new StreamWriter(sfd.FileName, false, Encoding.UTF8))
            {
                // Заголовки (через табуляцию)
                for (int i = 0; i < dt.Columns.Count; i++)
                    sw.Write(dt.Columns[i].ColumnName + (i < dt.Columns.Count - 1 ? "\t" : ""));
                sw.WriteLine();

                // Данные
                foreach (DataRow row in dt.Rows)
                {
                    for (int i = 0; i < dt.Columns.Count; i++)
                        sw.Write(row[i].ToString() + (i < dt.Columns.Count - 1 ? "\t" : ""));
                    sw.WriteLine();
                }
            }

            MessageBox.Show($"Экспорт в Excel завершён!\nФайл сохранён: {sfd.FileName}", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}