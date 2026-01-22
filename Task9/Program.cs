using System;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Task09_PopulationGrowth
{
    public class FormPopulation : Form
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FormPopulation());
        }

        public FormPopulation()
        {
            Text = "Задача 9. Рост населения (логистическая модель)";
            Size = new Size(1000, 750);
            StartPosition = FormStartPosition.CenterScreen;
            DoubleBuffered = true;
            BackColor = Color.FromArgb(245, 245, 250);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // Параметры модели
            double P0 = 50.0;       // начальная численность
            double r = 0.15;       // коэффициент роста
            double K = 1200.0;     // предельная ёмкость

            int years = 50;         // сколько лет моделируем
            double[] population = new double[years + 1];
            population[0] = P0;

            // Дискретная модель (самая простая и надёжная версия)
            for (int t = 1; t <= years; t++)
            {
                double prev = population[t - 1];
                population[t] = prev + r * prev * (1 - prev / K);
                // защита от отрицательных/слишком больших значений
                if (population[t] < 0) population[t] = 0;
                if (population[t] > K * 1.2) population[t] = K * 1.2;
            }

            // ────────────────────────────────────────────────
            // 1. График (верхняя половина окна)
            // ────────────────────────────────────────────────
            int margin = 80;
            int graphW = ClientSize.Width - 2 * margin;
            int graphH = 380;
            int graphTop = 40;

            float minX = 0, maxX = years;
            float minY = 0, maxY = (float)(K * 1.1);

            DrawAxes(g, margin, graphTop, graphW, graphH, minX, maxX, minY, maxY, "Годы", "Численность");

            PointF[] points = new PointF[population.Length];
            for (int i = 0; i < population.Length; i++)
            {
                float x = margin + (float)i / years * graphW;
                float y = graphTop + graphH - (float)(population[i] / maxY * graphH);
                points[i] = new PointF(x, y);
            }

            g.DrawLines(new Pen(Color.OrangeRed, 3.5f), points);

            // Начало и конец отмечены
            g.FillEllipse(Brushes.DarkBlue, points[0].X - 7, points[0].Y - 7, 14, 14);
            g.FillEllipse(Brushes.DarkRed, points[^1].X - 7, points[^1].Y - 7, 14, 14);

            // Подпись модели
            g.DrawString("P(t+1) = P(t) + r · P(t) · (1 - P(t)/K)",
                         new Font("Segoe UI", 12, FontStyle.Italic),
                         Brushes.Black, margin + 10, graphTop + 10);

            g.DrawString($"P₀ = {P0}, r = {r:F2}, K = {K:F0}",
                         new Font("Segoe UI", 11), Brushes.Black, margin + 10, graphTop + 40);

            // ────────────────────────────────────────────────
            // 2. Таблица (нижняя часть окна)
            // ────────────────────────────────────────────────
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" Год   Численность населения");
            sb.AppendLine("─────  ────────────────────");

            int step = 5; // показываем каждые 5 лет
            for (int t = 0; t <= years; t += step)
            {
                sb.AppendLine($"{t,4}     {population[t],10:F0}");
            }
            // последний год, если не попал в шаг
            if (years % step != 0)
            {
                sb.AppendLine($"{years,4}     {population[years],10:F0} ← финал");
            }

            string table = sb.ToString();

            using (Font tableFont = new Font("Consolas", 11f))
            {
                float tableX = margin + 20;
                float tableY = graphTop + graphH + 60;

                g.DrawString("Таблица изменения численности (каждые 5 лет):",
                             new Font("Segoe UI", 12, FontStyle.Bold),
                             Brushes.DarkBlue, tableX, tableY - 35);

                g.DrawString(table, tableFont, Brushes.Black, tableX, tableY);
            }

            // Общий заголовок
            g.DrawString("Моделирование роста населения (логистическая модель)",
                         new Font("Segoe UI", 16, FontStyle.Bold),
                         Brushes.DarkSlateBlue, ClientSize.Width / 2 - 280, 5);
        }

        private void DrawAxes(Graphics g, int left, int top, int w, int h,
                              float minX, float maxX, float minY, float maxY,
                              string xlabel, string ylabel)
        {
            Pen axis = new Pen(Color.Black, 2f);
            g.DrawLine(axis, left, top + h, left + w, top + h); // ось X
            g.DrawLine(axis, left, top + h, left, top);         // ось Y

            Font f = new Font("Segoe UI", 10);
            Brush br = Brushes.Black;

            // Метки по X (годы)
            for (int i = 0; i <= maxX; i += 10)
            {
                float px = left + (i - minX) / (maxX - minX) * w;
                g.DrawLine(Pens.Gray, px, top + h - 6, px, top + h + 6);
                g.DrawString(i.ToString(), f, br, px - 12, top + h + 12);
            }
            g.DrawString(xlabel, f, br, left + w - 50, top + h + 30);

            // Метки по Y
            for (int i = 0; i <= maxY; i += 200)
            {
                float py = top + h - (i - minY) / (maxY - minY) * h;
                g.DrawLine(Pens.Gray, left - 6, py, left + 6, py);
                g.DrawString(i.ToString("N0"), f, br, left - 55, py - 12);
            }
            g.DrawString(ylabel, f, br, left - 70, top - 10);
        }
    }
}