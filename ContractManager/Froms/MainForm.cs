using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using ContractManager.Helpers;

namespace ContractManager.Forms
{
    public partial class MainForm : Form
    {
        private string connectionString = DatabaseHelper.ConnectionString;
        private TableLayoutPanel mainLayout;
        private Panel sidebar, header;
        private DataGridView dataGridView;
        private Button btnEmployees, btnContracts, btnReports, btnDirectories, btnUsers, btnBackup;
        private Label lblTitle, lblUserInfo, lblClose, lblMinimize;
        private string currentTable = "Employees";
        private TextBox txtSearch;
        private Button btnSearch, btnReset;

        public MainForm()
        {
            InitializeComponent();
            LoadData("Employees");
            CheckExpiringContracts();
            this.KeyPreview = true;
            this.KeyDown += MainForm_KeyDown;
        }

        private void InitializeComponent()
        {
            this.Text = "Учёт трудовых договоров";
            this.Size = new Size(1200, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = ThemeColors.PrimaryDark;
            this.FormBorderStyle = FormBorderStyle.None;

            // ----- Левая панель меню -----
            sidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 220,
                BackColor = ThemeColors.PrimaryLight
            };

            // ----- Верхняя панель заголовка -----
            header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 50,
                BackColor = ThemeColors.Accent
            };
            lblTitle = new Label
            {
                Text = "📄 Учёт трудовых договоров",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Location = new Point(15, 10),
                AutoSize = true
            };
            lblUserInfo = new Label
            {
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10),
                Location = new Point(350, 18),
                AutoSize = true
            };
            lblMinimize = new Label
            {
                Text = "─",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 16),
                Location = new Point(this.Width - 80, 10),
                AutoSize = true,
                Cursor = Cursors.Hand
            };
            lblMinimize.Click += (s, e) => WindowState = FormWindowState.Minimized;
            lblClose = new Label
            {
                Text = "✕",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14),
                Location = new Point(this.Width - 45, 12),
                AutoSize = true,
                Cursor = Cursors.Hand
            };
            lblClose.Click += (s, e) => Application.Exit();
            header.Controls.Add(lblTitle);
            header.Controls.Add(lblUserInfo);
            header.Controls.Add(lblMinimize);
            header.Controls.Add(lblClose);

            // ----- Кнопки меню -----
            btnEmployees = CreateMenuButton("👥 Сотрудники", 0, ThemeColors.Success);
            btnContracts = CreateMenuButton("📄 Договоры", 60, ThemeColors.Accent);
            btnReports = CreateMenuButton("📊 Отчёты", 120, ThemeColors.Warning);
            btnEmployees.Click += (s, e) => LoadData("Employees");
            btnContracts.Click += (s, e) => LoadData("Contracts");
            btnReports.Click += (s, e) => new ReportsForm().ShowDialog();
            sidebar.Controls.Add(btnEmployees);
            sidebar.Controls.Add(btnContracts);
            sidebar.Controls.Add(btnReports);

            if (UserSession.IsAdmin)
            {
                btnDirectories = CreateMenuButton("📁 Справочники", 200, ThemeColors.PrimaryLight);
                btnUsers = CreateMenuButton("👥 Пользователи", 260, ThemeColors.PrimaryLight);
                btnBackup = CreateMenuButton("💾 Бэкап/Восстановление", 320, ThemeColors.PrimaryLight);
                btnDirectories.Click += (s, e) => OpenDirectories();
                btnUsers.Click += (s, e) => new UsersForm().ShowDialog();
                btnBackup.Click += (s, e) => BackupRestoreDialog();
                sidebar.Controls.Add(btnDirectories);
                sidebar.Controls.Add(btnUsers);
                sidebar.Controls.Add(btnBackup);
            }

            // ----- Основная область: используем TableLayoutPanel для идеального позиционирования -----
            mainLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                BackColor = ThemeColors.PrimaryDark
            };
            mainLayout.RowStyles.Clear();
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50)); // Панель поиска
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); // Таблица
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 60)); // Панель кнопок

            // Панель поиска
            Panel topPanel = new Panel { Height = 50, Dock = DockStyle.Fill, BackColor = ThemeColors.PrimaryLight };
            Label lblSearch = new Label
            {
                Text = "Поиск по фамилии:",
                ForeColor = ThemeColors.Text,
                Location = new Point(10, 15),
                AutoSize = true
            };
            txtSearch = new TextBox
            {
                Width = 150,
                Location = new Point(130, 12),
                BackColor = ThemeColors.PrimaryLight,
                ForeColor = ThemeColors.Text
            };
            btnSearch = new Button
            {
                Text = "🔍 Найти",
                Width = 80,
                Location = new Point(290, 10),
                BackColor = ThemeColors.Accent,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnReset = new Button
            {
                Text = "❌ Сброс",
                Width = 80,
                Location = new Point(380, 10),
                BackColor = ThemeColors.TextMuted,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnSearch.Click += (s, e) => SearchEmployees();
            btnReset.Click += (s, e) => LoadData("Employees");
            topPanel.Controls.Add(lblSearch);
            topPanel.Controls.Add(txtSearch);
            topPanel.Controls.Add(btnSearch);
            topPanel.Controls.Add(btnReset);

            // Панель кнопок действий
            Panel bottomPanel = new Panel { Height = 60, Dock = DockStyle.Fill, BackColor = ThemeColors.PrimaryLight };
            FlowLayoutPanel flow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                Padding = new Padding(10),
                WrapContents = false
            };
            Button btnAdd = new Button { Text = "➕ Добавить", BackColor = ThemeColors.Success, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Height = 40, Width = 120 };
            Button btnEdit = new Button { Text = "✏ Редактировать", BackColor = ThemeColors.Warning, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Height = 40, Width = 120 };
            Button btnDelete = new Button { Text = "🗑 Удалить", BackColor = ThemeColors.Danger, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Height = 40, Width = 120 };
            Button btnRefresh = new Button { Text = "🔄 Обновить", BackColor = ThemeColors.Accent, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Height = 40, Width = 120 };
            Button btnPrint = new Button { Text = "🖨️ Печать договора", BackColor = ThemeColors.Accent, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Height = 40, Width = 140 };
            Button btnLogout = new Button { Text = "🚪 Выйти", BackColor = ThemeColors.Danger, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Height = 40, Width = 120 };
            btnAdd.Click += (s, e) => { if (currentTable == "Employees") AddEmployee(); else AddContract(); };
            btnEdit.Click += (s, e) => { if (currentTable == "Employees") EditEmployee(); else EditContract(); };
            btnDelete.Click += (s, e) => DeleteRecord();
            btnRefresh.Click += (s, e) => LoadData(currentTable);
            btnPrint.Click += (s, e) => PrintSelectedContract();
            btnLogout.Click += (s, e) => { UserSession.Logout(); Application.Restart(); };
            flow.Controls.Add(btnAdd);
            flow.Controls.Add(btnEdit);
            flow.Controls.Add(btnDelete);
            flow.Controls.Add(btnRefresh);
            flow.Controls.Add(btnPrint);
            flow.Controls.Add(btnLogout);
            bottomPanel.Controls.Add(flow);

            // Таблица
            dataGridView = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = ThemeColors.PrimaryLight,
                ForeColor = Color.White,         // Явно белый текст
                GridColor = ThemeColors.TextMuted,
                BorderStyle = BorderStyle.None,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                ReadOnly = true,
                RowHeadersVisible = false,
                Font = new Font("Segoe UI", 11)    // Увеличенный шрифт для читаемости
            };
            dataGridView.CellDoubleClick += (s, e) => { if (currentTable == "Employees") EditEmployee(); else EditContract(); };
            dataGridView.DefaultCellStyle.ForeColor = Color.White;
            dataGridView.DefaultCellStyle.BackColor = ThemeColors.PrimaryLight;
            dataGridView.DefaultCellStyle.SelectionBackColor = ThemeColors.Accent;
            dataGridView.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView.ColumnHeadersDefaultCellStyle.BackColor = ThemeColors.Accent;
            dataGridView.EnableHeadersVisualStyles = false;

            mainLayout.Controls.Add(topPanel, 0, 0);
            mainLayout.Controls.Add(dataGridView, 0, 1);
            mainLayout.Controls.Add(bottomPanel, 0, 2);

            // Собираем форму
            this.Controls.Add(mainLayout);
            this.Controls.Add(sidebar);
            this.Controls.Add(header);

            // Перетаскивание окна
            bool dragging = false;
            Point start = new Point(0, 0);
            header.MouseDown += (s, e) => { dragging = true; start = new Point(e.X, e.Y); };
            header.MouseMove += (s, e) => { if (dragging) Location = new Point(PointToScreen(e.Location).X - start.X, PointToScreen(e.Location).Y - start.Y); };
            header.MouseUp += (s, e) => dragging = false;

            lblUserInfo.Text = $"👤 {UserSession.CurrentUser} | {UserSession.CurrentRole}";
        }

        private Button CreateMenuButton(string text, int y, Color color)
        {
            return new Button
            {
                Text = text,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                BackColor = color,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(20, 0, 0, 0),
                Size = new Size(220, 50),
                Location = new Point(0, y),
                Cursor = Cursors.Hand
            };
        }

        private void LoadData(string table)
        {
            currentTable = table;
            if (table == "Employees")
                LoadQuery("SELECT Id, Табельный_номер, Фамилия, Имя, Отчество, Телефон, Email FROM Сотрудники");
            else if (table == "Contracts")
                LoadQuery(@"SELECT д.Id, д.Номер, с.Фамилия + ' ' + с.Имя AS Сотрудник, д.Оклад, д.Статус 
                            FROM Договоры д INNER JOIN Сотрудники с ON д.Сотрудник_Id = с.Id");
        }

        private void LoadQuery(string query)
        {
            try
            {
                DataTable dt = new DataTable();
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlDataAdapter da = new SqlDataAdapter(query, conn))
                        da.Fill(dt);
                }
                dataGridView.DataSource = dt;
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка загрузки: {ex.Message}"); }
        }

        private void SearchEmployees()
        {
            if (currentTable != "Employees") return;
            string term = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(term)) { LoadData("Employees"); return; }
            string query = "SELECT Id, Табельный_номер, Фамилия, Имя, Отчество, Телефон, Email FROM Сотрудники WHERE Фамилия LIKE @search";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                da.SelectCommand.Parameters.AddWithValue("@search", "%" + term + "%");
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView.DataSource = dt;
            }
        }

        private void AddEmployee() { EmployeeForm ef = new EmployeeForm(); if (ef.ShowDialog() == DialogResult.OK) LoadData("Employees"); }
        private void EditEmployee() { if (dataGridView.CurrentRow == null) return; int id = (int)dataGridView.CurrentRow.Cells["Id"].Value; EmployeeForm ef = new EmployeeForm(id); if (ef.ShowDialog() == DialogResult.OK) LoadData("Employees"); }
        private void AddContract() { ContractForm cf = new ContractForm(); if (cf.ShowDialog() == DialogResult.OK) LoadData("Contracts"); }
        private void EditContract() { if (dataGridView.CurrentRow == null) return; int id = (int)dataGridView.CurrentRow.Cells["Id"].Value; ContractForm cf = new ContractForm(id); if (cf.ShowDialog() == DialogResult.OK) LoadData("Contracts"); }

        private void DeleteRecord()
        {
            if (dataGridView.CurrentRow == null) return;
            if (currentTable == "Employees")
            {
                int empId = (int)dataGridView.CurrentRow.Cells["Id"].Value;
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string check = "SELECT COUNT(*) FROM Договоры WHERE Сотрудник_Id = @id AND Статус = 'Действует'";
                    using (SqlCommand cmd = new SqlCommand(check, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", empId);
                        int active = (int)cmd.ExecuteScalar();
                        if (active > 0) { MessageBox.Show($"У сотрудника {active} действующих договоров! Сначала расторгните их."); return; }
                    }
                }
            }
            if (MessageBox.Show("Удалить запись?", "Подтверждение", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            string table = currentTable == "Employees" ? "Сотрудники" : "Договоры";
            int id = (int)dataGridView.CurrentRow.Cells["Id"].Value;
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand($"DELETE FROM {table} WHERE Id=@id", conn))
                { cmd.Parameters.AddWithValue("@id", id); cmd.ExecuteNonQuery(); }
            }
            DatabaseHelper.WriteLog($"Удаление из {table}", table, id);
            LoadData(currentTable);
        }

        private void PrintSelectedContract()
        {
            if (currentTable != "Contracts" || dataGridView.CurrentRow == null) { MessageBox.Show("Выберите договор."); return; }
            int id = (int)dataGridView.CurrentRow.Cells["Id"].Value;
            ContractPrinter.PrintContract(id);
        }

        private void CheckExpiringContracts()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM Договоры WHERE Статус='Действует' AND Дата_окончания IS NOT NULL AND Дата_окончания <= DATEADD(day,30,GETDATE())";
                int count = (int)new SqlCommand(query, conn).ExecuteScalar();
                if (count > 0) MessageBox.Show($"Напоминание: {count} договор(ов) истекают в ближайшие 30 дней.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void OpenDirectories()
        {
            TabControl tc = new TabControl { Dock = DockStyle.Fill };
            TabPage about = new TabPage("📄 О программе");
            AboutForm af = new AboutForm();
            af.TopLevel = false; af.FormBorderStyle = FormBorderStyle.None; af.Dock = DockStyle.Fill;
            about.Controls.Add(af); af.Show();
            tc.TabPages.Add(about);
            Form f = new Form { Text = "Справочники", Size = new Size(600, 500), StartPosition = FormStartPosition.CenterParent, BackColor = ThemeColors.PrimaryDark };
            f.Controls.Add(tc);
            f.ShowDialog();
        }

        private void BackupRestoreDialog()
        {
            Form dlg = new Form { Text = "Резервное копирование", Size = new Size(400, 150), StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, BackColor = ThemeColors.PrimaryDark };
            Button btnBack = new Button { Text = "Создать бэкап", Location = new Point(50, 40), Size = new Size(130, 40), BackColor = ThemeColors.Success, ForeColor = Color.White };
            Button btnRest = new Button { Text = "Восстановить", Location = new Point(200, 40), Size = new Size(130, 40), BackColor = ThemeColors.Warning, ForeColor = Color.White };
            btnBack.Click += (s, e) => { SaveFileDialog sfd = new SaveFileDialog { Filter = "bak|*.bak", FileName = $"УчетДоговоров_{DateTime.Now:yyyyMMdd_HHmmss}.bak" }; if (sfd.ShowDialog() == DialogResult.OK) { DatabaseHelper.BackupDatabase(sfd.FileName); MessageBox.Show("Бэкап создан!"); } };
            btnRest.Click += (s, e) => { OpenFileDialog ofd = new OpenFileDialog { Filter = "bak|*.bak" }; if (ofd.ShowDialog() == DialogResult.OK) { DatabaseHelper.RestoreDatabase(ofd.FileName); MessageBox.Show("База восстановлена. Приложение перезапустится."); Application.Restart(); } };
            dlg.Controls.Add(btnBack);
            dlg.Controls.Add(btnRest);
            dlg.ShowDialog();
        }

        private void MainForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F2) { if (currentTable == "Employees") EditEmployee(); else EditContract(); e.Handled = true; }
            else if (e.KeyCode == Keys.Delete) { DeleteRecord(); e.Handled = true; }
            else if (e.Control && e.KeyCode == Keys.F) { txtSearch.Focus(); txtSearch.SelectAll(); e.Handled = true; }
        }
    }
}