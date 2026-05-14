using System;
using System.Drawing;
using System.Windows.Forms;
using ContractManager.Helpers;

namespace ContractManager.Forms
{
    public partial class AboutForm : Form
    {
        public AboutForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "📄 О программе";
            this.Size = new Size(550, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = ThemeColors.PrimaryDark;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            Label lblTitle = new Label
            {
                Text = "📄 Учёт трудовых договоров",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = ThemeColors.Accent,
                Location = new Point(100, 20),
                AutoSize = true
            };
            Label lblVersion = new Label
            {
                Text = "Версия 1.0",
                Font = new Font("Segoe UI", 12),
                ForeColor = ThemeColors.TextMuted,
                Location = new Point(220, 60),
                AutoSize = true
            };
            Panel separator = new Panel { Height = 2, Width = 450, BackColor = ThemeColors.Accent, Location = new Point(40, 95) };
            Label lblDeveloperTitle = new Label
            {
                Text = "👨‍💻 Разработчик:",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = ThemeColors.Warning,
                Location = new Point(40, 120),
                AutoSize = true
            };
            Label lblDeveloper = new Label
            {
                Text = "Исаков Дмитрий Валерьевич",
                Font = new Font("Segoe UI", 12),
                ForeColor = ThemeColors.Text,
                Location = new Point(40, 150),
                AutoSize = true
            };
            Label lblSpecialty = new Label
            {
                Text = "Специальность: 09.02.07 Информационные системы и программирование",
                Font = new Font("Segoe UI", 11),
                ForeColor = ThemeColors.TextMuted,
                Location = new Point(40, 180),
                AutoSize = true
            };
            Label lblSchoolTitle = new Label
            {
                Text = "🏫 Учебное заведение:",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = ThemeColors.Warning,
                Location = new Point(40, 220),
                AutoSize = true
            };
            Label lblSchool = new Label
            {
                Text = "ГБПОУ «Свирский электромеханический техникум»",
                Font = new Font("Segoe UI", 12),
                ForeColor = ThemeColors.Text,
                Location = new Point(40, 250),
                AutoSize = true
            };
            Label lblYear = new Label
            {
                Text = "Свирск, 2026",
                Font = new Font("Segoe UI", 12),
                ForeColor = ThemeColors.TextMuted,
                Location = new Point(40, 280),
                AutoSize = true
            };
            Button btnClose = new Button
            {
                Text = "Закрыть",
                BackColor = ThemeColors.Accent,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(100, 35),
                Location = new Point(200, 330),
                Cursor = Cursors.Hand
            };
            btnClose.Click += (s, e) => Close();
            Controls.Add(lblTitle);
            Controls.Add(lblVersion);
            Controls.Add(separator);
            Controls.Add(lblDeveloperTitle);
            Controls.Add(lblDeveloper);
            Controls.Add(lblSpecialty);
            Controls.Add(lblSchoolTitle);
            Controls.Add(lblSchool);
            Controls.Add(lblYear);
            Controls.Add(btnClose);
        }
    }
}