using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Task4_TrendForecast
{
    public class Form4 : Form
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form4());
        }

        public Form4()
        {
            Text = "Задача 4. Прогноз по тренду";
            Size = new Size(900, 650);
            StartPosition = FormStartPosition.CenterScreen;
            DoubleBuffered = true;
            BackColor = Color.FromArgb(245, 245, 245);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            int m = 80;                  // margin
            int gw = ClientSize.Width - 2 * m;
            int gh = ClientSize.Height - 2 * m - 60;

            float minX = 0.5f, maxX = 8.5f;
            float minY = 0f, maxY = 300f;

            // Данные — продажи за 6 месяцев
            float[] x = { 1, 2, 3, 4, 5, 6 };
            float[] y = { 120, 145, 168, 195, 220, 248 };

            // Линейная регрессия
            int n = x.Length;
            double sx = x.Sum(), sy = y.Sum(), sxy = 0, sx2 = 0;
            for (int i = 0; i < n; i++)
            {
                sxy += x[i] * y[i];
                sx2 += x[i] * x[i];
            }

            double denom = n * sx2 - sx * sx;
            double k = denom != 0 ? (n * sxy - sx * sy) / denom : 0;
            double b = (sy - k * sx) / n;

            // Оси
            g.DrawLine(Pens.Black, m, m + gh, m + gw, m + gh); // X
            g.DrawLine(Pens.Black, m, m + gh, m, m);           // Y

            // Метки
            using var f = new Font("Segoe UI", 10);
            using var br = Brushes.Black;

            for (int i = 1; i <= 8; i++)
            {
                float px = m + (i - minX) / (maxX - minX) * gw;
                g.DrawLine(Pens.Gray, px, m + gh - 5, px, m + gh + 5);
                g.DrawString(i.ToString(), f, br, px - 6, m + gh + 10);
            }

            for (int i = 0; i <= 300; i += 50)
            {
                float py = m + gh - (i - minY) / (maxY - minY) * gh;
                g.DrawLine(Pens.Gray, m - 5, py, m + 5, py);
                g.DrawString(i.ToString(), f, br, m - 45, py - 10);
            }

            // Реальные точки
            foreach (var (xi, yi) in x.Zip(y))
            {
                float px = m + (xi - minX) / (maxX - minX) * gw;
                float py = m + gh - (yi - minY) / (maxY - minY) * gh;
                g.FillEllipse(Brushes.Red, px - 6, py - 6, 12, 12);
            }

            // Линия тренда
            float xStart = minX, yStart = (float)(k * xStart + b);
            float pxStart = m + (xStart - minX) / (maxX - minX) * gw;
            float pyStart = m + gh - (yStart - minY) / (maxY - minY) * gh;

            float xEnd = maxX, yEnd = (float)(k * xEnd + b);
            float pxEnd = m + (xEnd - minX) / (maxX - minX) * gw;
            float pyEnd = m + gh - (yEnd - minY) / (maxY - minY) * gh;

            g.DrawLine(new Pen(Color.DarkGreen, 3f), pxStart, pyStart, pxEnd, pyEnd);

            // Прогноз
            float x7 = 7f, y7 = (float)(k * x7 + b);
            float px7 = m + (x7 - minX) / (maxX - minX) * gw;
            float py7 = m + gh - (y7 - minY) / (maxY - minY) * gh;
            g.FillEllipse(Brushes.Orange, px7 - 8, py7 - 8, 16, 16);

            float x8 = 8f, y8 = (float)(k * x8 + b);
            float px8 = m + (x8 - minX) / (maxX - minX) * gw;
            float py8 = m + gh - (y8 - minY) / (maxY - minY) * gh;
            g.FillEllipse(Brushes.Orange, px8 - 8, py8 - 8, 16, 16);

            // Надписи
            g.DrawString("Задача 4. Прогноз по тренду", new Font("Segoe UI", 14, FontStyle.Bold), Brushes.DarkBlue, m, 20);

            g.DrawString($"y = {k:F2}x + {b:F2}", new Font("Segoe UI", 12), Brushes.DarkGreen, m, 55);

            g.DrawString($"Месяц 6: {y.Last():F0}", new Font("Segoe UI", 11), Brushes.Black, m, 90);
            g.DrawString($"Месяц 7 (прогноз): {y7:F0}", new Font("Segoe UI", 11), Brushes.Orange, m, 120);
            g.DrawString($"Месяц 8 (прогноз): {y8:F0}", new Font("Segoe UI", 11), Brushes.Orange, m, 145);
        }
    }
}