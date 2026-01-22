using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace MathModelTask2
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FormAverage());
        }
    }

    public class FormAverage : Form
    {
        public FormAverage()
        {
            this.Text = "Задача 2 – Среднее значение";
            this.Size = new Size(520, 340);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.WhiteSmoke;
            this.Font = new Font("Segoe UI", 11f);

            double[] values = { 4.2, 7.8, 12.1, -3.5, 9.6, 15.0, 0.0, 8.7, 11.3 };

            double avg = values.Average();
            double sum = values.Sum();

            string text =
                "Набор чисел:\n" +
                string.Join("  ", values.Select(v => v.ToString("F1"))) + "\n\n" +
                $"Количество элементов:  {values.Length}\n" +
                $"Сумма:                 {sum:F2}\n" +
                $"Среднее арифметическое:  {avg:F4}";

            Label lbl = new Label
            {
                Text = text,
                Location = new Point(24, 24),
                AutoSize = true,
                Font = new Font("Segoe UI", 11f)
            };

            Label title = new Label
            {
                Text = "Задача 2. Вычисление среднего значения",
                Location = new Point(24, 180),
                AutoSize = true,
                Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                ForeColor = Color.DarkBlue
            };

            this.Controls.Add(lbl);
            this.Controls.Add(title);
        }
    }
}