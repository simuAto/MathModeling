using System;
using System.Windows.Forms;

namespace Task7_SystemEquations
{
    public class Form7 : Form
    {
        [STAThread]
        static void Main()
        {
            Application.Run(new Form7());
        }

        public Form7()
        {
            Text = "Задача 7. Решение системы уравнений";
            Size = new Size(520, 380);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.WhiteSmoke;
            Font = new Font("Segoe UI", 12);

            // 2x + y = 5
            // x - y = 1

            // Решение вручную: сложим → 3x = 6 → x = 2, y = 1
            // Или через формулы Крамера / подстановку

            double x = 2.0;
            double y = 1.0;

            string txt =
                "Система:\n" +
                "2x + y = 5\n" +
                " x - y = 1\n\n" +
                $"Решение:\n" +
                $"x = {x:F1}\n" +
                $"y = {y:F1}\n\n" +
                "Проверка:\n" +
                $"2·{x} + {y} = {2 * x + y}\n" +
                $"{x} - {y} = {x - y}";

            Label lbl = new Label
            {
                Text = txt,
                Location = new Point(30, 30),
                AutoSize = true
            };

            this.Controls.Add(lbl);
        }
    }
}