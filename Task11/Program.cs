using System;
using System.Drawing;
using System.Windows.Forms;

namespace Task11_Epidemy
{
    public class Form11 : Form
    {
        public Form11()
        {
            Text = "Задача 11. Простая модель эпидемии";
            Size = new Size(900, 680);
            DoubleBuffered = true;
            BackColor = Color.FromArgb(245, 245, 250);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            int days = 60;
            double sick = 10;           // начальное число больных
            double grow = 0.10;         // +10% в день
            double recover = 0.05;      // -5% в день

            double[] sickArr = new double[days + 1];
            sickArr[0] = sick;

            for (int d = 1; d <= days; d++)
            {
                sick += sick * grow;        // прирост
                sick -= sick * recover;     // выздоровление
                if (sick < 1) sick = 0;
                sickArr[d] = sick;
            }

            int m = 70, w = ClientSize.Width - 2 * m, h = 400;
            float minX = 0, maxX = days, minY = 0, maxY = (float)sickArr.Max() * 1.15f;

            DrawAxes(g, m, 40, w, h, minX, maxX, minY, maxY, "День", "Больные");

            PointF[] pts = new PointF[days + 1];
            for (int i = 0; i <= days; i++)
            {
                float px = m + (float)i / days * w;
                float py = 40 + h - (float)(sickArr[i] / maxY * h);
                pts[i] = new PointF(px, py);
            }

            g.DrawLines(new Pen(Color.Crimson, 3f), pts);

            g.DrawString($"Начало: {sickArr[0]:F0} больных\n" +
                         $"День {days}: {sickArr[days]:F0} больных\n" +
                         $"Рост: +{grow:P0} в день, выздоровление: {recover:P0} в день",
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
        static void Main() => Application.Run(new Form11());
    }
}