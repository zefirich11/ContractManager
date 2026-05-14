using System;
using System.Drawing;
using System.Windows.Forms;
using ContractManager.Helpers;

namespace ContractManager.Forms
{
    public partial class HelpForm : Form
    {
        private RichTextBox rtb;

        public HelpForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "📖 Руководство пользователя";
            this.Size = new Size(750, 600);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = ThemeColors.PrimaryDark;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            Label lblTitle = new Label
            {
                Text = "📖 Руководство пользователя",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = ThemeColors.Accent,
                Location = new Point(20, 20),
                AutoSize = true
            };
            rtb = new RichTextBox
            {
                Location = new Point(20, 65),
                Size = new Size(690, 450),
                BackColor = ThemeColors.PrimaryLight,
                ForeColor = ThemeColors.Text,
                Font = new Font("Segoe UI", 11),
                ReadOnly = true
            };
            rtb.Text = GetInstruction();
            Button btnClose = new Button
            {
                Text = "Закрыть",
                BackColor = ThemeColors.Accent,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(100, 35),
                Location = new Point(310, 520),
                Cursor = Cursors.Hand
            };
            btnClose.Click += (s, e) => Close();
            Controls.Add(lblTitle);
            Controls.Add(rtb);
            Controls.Add(btnClose);
        }

        private string GetInstruction()
        {
            return @"Добро пожаловать в программу «Учёт трудовых договоров»!

Авторизация:
- Выберите роль (Администратор или Кадровик).
- Пароли по умолчанию: admin/admin123, kadrovik/kadr123.

Главное окно:
- В левом меню выберите нужный раздел (Сотрудники, Договоры, Отчёты и т.д.).
- Кнопки «Добавить», «Редактировать», «Удалить» позволяют управлять записями.
- В разделе сотрудников есть поиск по фамилии.
- Двойной клик по строке открывает редактирование.
- Горячие клавиши: F2 – редактирование, Delete – удаление, Ctrl+F – фокус на поиск.

Отчёты:
- Выберите тип отчёта, нажмите «Сформировать».
- Результат можно экспортировать в Excel или распечатать через предпросмотр.

Справочники:
- Содержат информацию о разработчике и данное руководство.

Резервное копирование (доступно администратору):
- Создание резервной копии базы данных (.bak) и восстановление из неё.

Штатное расписание, приказы, отпуска:
- Управление аналогично сотрудникам – добавление, редактирование, удаление.

При возникновении вопросов обращайтесь к разработчику: Исаков Дмитрий Валерьевич.";
        }
    }
}