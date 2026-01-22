using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace MathModelTask3_PerfectLine
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FormLinearPerfect());
        }
    }

    public class FormLinearPerfect : Form
    {
        public FormLinearPerfect()
        {
            this.Text = "Задача 3 – Линейная зависимость (идеальные данные)";
            this.Size = new Size(840, 620);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.DoubleBuffered = true;
            this.BackColor = Color.WhiteSmoke;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            int margin = 60;
            int w = ClientSize.Width - 2 * margin;
            int h = ClientSize.Height - 2 * margin - 40;

            float minX = 0f;
            float maxX = 7f;
            float minY = 0f;
            float maxY = 15f;

            // ────────────────────────────────────────────────
            // ИДЕАЛЬНЫЕ данные — точки лежат точно на прямой y = 1.8x + 1.2
            float[] x = { 1f, 2f, 3f, 4f, 5f, 6f };
            float[] y = { 3.0f, 4.8f, 6.6f, 8.4f, 10.2f, 12.0f };   // ← именно эти точки
            // ────────────────────────────────────────────────

            // Расчёт регрессии (должен дать k ≈ 1.8, b ≈ 1.2)
            double sumX = 0, sumY = 0, sumXY = 0, sumX2 = 0;
            int n = x.Length;

            for (int i = 0; i < n; i++)
            {
                double xi = x[i];
                double yi = y[i];
                sumX += xi;
                sumY += yi;
                sumXY += xi * yi;
                sumX2 += xi * xi;
            }

            double k = (n * sumXY - sumX * sumY) / (n * sumX2 - sumX * sumX);
            double b = (sumY - k * sumX) / n;

            // Оси
            using var axisPen = new Pen(Color.Black, 2f);
            g.DrawLine(axisPen, margin, margin + h, margin + w, margin + h); // X
            g.DrawLine(axisPen, margin, margin + h, margin, margin);         // Y

            // Метки осей (упрощённые)
            using var f = new Font("Segoe UI", 10);
            using var br = Brushes.Black;

            for (int i = 0; i <= 7; i++)
            {
                float px = margin + (i - minX) / (maxX - minX) * w;
                g.DrawLine(Pens.Gray, px, margin + h - 5, px, margin + h + 5);
                g.DrawString(i.ToString(), f, br, px - 8, margin + h + 10);
            }

            for (int i = 0; i <= 15; i += 3)
            {
                float py = margin + h - (i - minY) / (maxY - minY) * h;
                g.DrawLine(Pens.Gray, margin - 5, py, margin + 5, py);
                g.DrawString(i.ToString(), f, br, margin - 35, py - 10);
            }

            // Точки — красные кружки
            foreach (var (xi, yi) in x.Zip(y))
            {
                float px = margin + (xi - minX) / (maxX - minX) * w;
                float py = margin + h - (yi - minY) / (maxY - minY) * h;
                g.FillEllipse(Brushes.Red, px - 7, py - 7, 14, 14);
            }

            // Линия — тёмно-зелёная, толщиной 3
            using var linePen = new Pen(Color.DarkGreen, 3f);

            float xStart = minX;
            float yStart = (float)(k * xStart + b);
            float pxStart = margin + (xStart - minX) / (maxX - minX) * w;
            float pyStart = margin + h - (yStart - minY) / (maxY - minY) * h;

            float xEnd = maxX;
            float yEnd = (float)(k * xEnd + b);
            float pxEnd = margin + (xEnd - minX) / (maxX - minX) * w;
            float pyEnd = margin + h - (yEnd - minY) / (maxY - minY) * h;

            g.DrawLine(linePen, pxStart, pyStart, pxEnd, pyEnd);

            // Подписи
            g.DrawString($"y = {k:F3}x + {b:F3}",
                         new Font("Segoe UI", 14, FontStyle.Bold),
                         Brushes.DarkGreen,
                         margin + 20, 20);

            g.DrawString("Идеальные данные — точки лежат точно на прямой",
                         new Font("Segoe UI", 11),
                         Brushes.DarkSlateGray,
                         margin + 20, 55);
        }
    }
}