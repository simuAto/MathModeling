using System;
using System.Drawing;
using System.Windows.Forms;

namespace MathModelTask5
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FormIntegration());
        }
    }

    public class FormIntegration : Form
    {
        public FormIntegration()
        {
            this.Text = "Задача 5 – Численное интегрирование";
            this.Size = new Size(620, 480);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.WhiteSmoke;
            this.Font = new Font("Consolas", 11f);

            double a = 0, b = 5;
            int n = 1000;

            double rect = Rectangle(a, b, n, x => x * x);
            double trap = Trapezoid(a, b, n, x => x * x);
            double simp = Simpson(a, b, n, x => x * x);
            double exact = 125.0 / 3.0;

            string report =
                "Метод                Значение       Ошибка\n" +
                "───────────────────────────────────────\n" +
                $"Прямоугольники      {rect,12:F6}  {Math.Abs(rect - exact),12:E3}\n" +
                $"Трапеций            {trap,12:F6}  {Math.Abs(trap - exact),12:E3}\n" +
                $"Симпсона            {simp,12:F6}  {Math.Abs(simp - exact),12:E3}\n" +
                $"Точное (125/3)      {exact,12:F6}  {"0",12}\n\n" +
                $"Количество интервалов n = {n}";

            Label lbl = new Label
            {
                Text = report,
                Location = new Point(30, 30),
                AutoSize = true
            };

            Label title = new Label
            {
                Text = "Интегрирование ∫₀⁵ x² dx",
                Location = new Point(30, 260),
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.DarkBlue,
                AutoSize = true
            };

            this.Controls.Add(lbl);
            this.Controls.Add(title);
        }

        static double Rectangle(double a, double b, int n, Func<double, double> f)
        {
            double h = (b - a) / n;
            double s = 0;
            for (int i = 0; i < n; i++) s += f(a + (i + 0.5) * h);
            return s * h;
        }

        static double Trapezoid(double a, double b, int n, Func<double, double> f)
        {
            double h = (b - a) / n;
            double s = (f(a) + f(b)) / 2;
            for (int i = 1; i < n; i++) s += f(a + i * h);
            return s * h;
        }

        static double Simpson(double a, double b, int n, Func<double, double> f)
        {
            if (n % 2 == 1) n++;
            double h = (b - a) / n;
            double s = f(a) + f(b);
            for (int i = 1; i < n; i += 2) s += 4 * f(a + i * h);
            for (int i = 2; i < n - 1; i += 2) s += 2 * f(a + i * h);
            return s * h / 3;
        }
    }
}