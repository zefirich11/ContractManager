using System;
using System.Drawing;
using System.Windows.Forms;

namespace ContractManager.Helpers
{
    public static class ThemeManager
    {
        public static bool IsDark { get; private set; } = true;
        public static event Action ThemeChanged;

        public static void ToggleTheme()
        {
            IsDark = !IsDark;
            ThemeChanged?.Invoke();
        }

        public static void ApplyTheme(Form form)
        {
            form.BackColor = IsDark ? ThemeColors.PrimaryDark : Color.WhiteSmoke;
            ApplyToAllControls(form);
        }

        private static void ApplyToAllControls(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is Panel || c is GroupBox)
                    c.BackColor = IsDark ? ThemeColors.PrimaryLight : Color.LightGray;
                else if (c is Label label && !label.Name.StartsWith("lbl"))
                    label.ForeColor = IsDark ? ThemeColors.Text : Color.Black;
                else if (c is Button btn)
                {
                    if (btn.BackColor != ThemeColors.Success && btn.BackColor != ThemeColors.Danger && btn.BackColor != ThemeColors.Warning)
                        btn.BackColor = IsDark ? ThemeColors.PrimaryLight : Color.Gray;
                    btn.ForeColor = IsDark ? Color.White : Color.Black;
                }
                else if (c is DataGridView)
                    c.BackColor = IsDark ? ThemeColors.PrimaryLight : Color.White;
                else if (c is TextBox txt)
                    txt.BackColor = IsDark ? ThemeColors.PrimaryLight : Color.White;
                else if (c is ComboBox cb)
                    cb.BackColor = IsDark ? ThemeColors.PrimaryLight : Color.White;

                if (c.HasChildren)
                    ApplyToAllControls(c);
            }
        }
    }
}