using System;
using System.Drawing;
using System.Windows.Forms;

namespace Task13_Currency
{
    public class Form13 : Form
    {
        public Form13()
        {
            Text = "Задача 13. Прогноз курса валют со случайными колебаниями";
            Size = new Size(900, 680);
            DoubleBuffered = true;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            Random rnd = new Random(42); // фиксированный сид для воспроизводимости
            double rate = 90.0;         // начальный курс
            int days = 30;

            double[] rates = new double[days + 1];
            rates[0] = rate;

            for (int d = 1; d <= days; d++)
            {
                double change = (rnd.NextDouble() * 0.04 - 0.02); // ±2%
                rate *= (1 + change);
                rates[d] = rate;
            }

            int m = 70, w = ClientSize.Width - 2 * m, h = 400;
            float minX = 0, maxX = days, minY = (float)rates.Min() * 0.9f, maxY = (float)rates.Max() * 1.1f;

            DrawAxes(g, m, 40, w, h, minX, maxX, minY, maxY, "День", "Курс, руб.");

            PointF[] pts = new PointF[days + 1];
            for (int i = 0; i <= days; i++)
            {
                float px = m + (float)i / days * w;
                float py = 40 + h - (float)((rates[i] - minY) / (maxY - minY) * h);
                pts[i] = new PointF(px, py);
            }
            g.DrawLines(new Pen(Color.DarkViolet, 2.5f), pts);

            g.DrawString($"Начальный курс: {rates[0]:F2} руб.\n" +
                         $"Через {days} дней: {rates[days]:F2} руб.\n" +
                         "Случайные изменения ±2% в день",
                         new Font("Segoe UI", 11), Brushes.Black, m + 10, 460);
        }

        private void DrawAxes(Graphics g, int l, int t, int w, int h, float minx, float maxx, float miny, float maxy, string xl, string yl)
        {
            g.DrawLine(Pens.Black, l, t + h, l + w, t + h);
            g.DrawLine(Pens.Black, l, t + h, l, t);

            for (int i = 0; i <= maxx; i += 10)
            {
                float px = l + (i - minx) / (maxx - minx) * w;
                g.DrawString(i.ToString(), Font, Brushes.Black, px - 10, t + h + 8);
            }

            for (int i = 0; i <= maxy; i += (int)(maxy / 5))
            {
                float py = t + h - (i - miny) / (maxy - miny) * h;
                g.DrawString(i.ToString("N0"), Font, Brushes.Black, l - 50, py - 10);
            }

            g.DrawString(xl, Font, Brushes.Black, l + w - 40, t + h + 25);
            g.DrawString(yl, Font, Brushes.Black, l - 70, t - 5);
        }

        [STAThread]
        static void Main() => Application.Run(new Form13());
    }
}