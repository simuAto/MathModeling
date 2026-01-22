using System;
using System.Drawing;
using System.Windows.Forms;

namespace Task12_ProfitGrowth
{
    public class Form12 : Form
    {
        public Form12()
        {
            Text = "Задача 12. Модель роста прибыли";
            Size = new Size(900, 680);
            DoubleBuffered = true;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            double profit = 100000;     // начальная прибыль
            double growth = 0.07;       // рост прибыли 7%
            double inflation = 0.03;    // инфляция 3%
            int years = 15;

            double[] profits = new double[years + 1];
            profits[0] = profit;

            for (int y = 1; y <= years; y++)
            {
                profit *= (1 + growth);
                profit /= (1 + inflation);  // реальная прибыль с учётом инфляции
                profits[y] = profit;
            }

            int m = 70, w = ClientSize.Width - 2 * m, h = 400;
            float minX = 0, maxX = years, minY = 0, maxY = (float)profits.Max() * 1.1f;

            DrawAxes(g, m, 40, w, h, minX, maxX, minY, maxY, "Год", "Прибыль, руб.");

            PointF[] pts = new PointF[years + 1];
            for (int i = 0; i <= years; i++)
            {
                float px = m + (float)i / years * w;
                float py = 40 + h - (float)(profits[i] / maxY * h);
                pts[i] = new PointF(px, py);
            }
            g.DrawLines(new Pen(Color.DarkGreen, 3f), pts);

            g.DrawString($"Начальная прибыль: {profits[0]:N0} руб.\n" +
                         $"Через {years} лет: {profits[years]:N0} руб. (реальная, с инфляцией)",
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
        static void Main() => Application.Run(new Form12());
    }
}