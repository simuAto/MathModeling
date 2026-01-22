using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Task17_WeatherForecast_Fixed
{
    public class Form17 : Form
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form17());
        }

        public Form17()
        {
            Text = "Задача 17. Прогноз погоды по тренду";
            Size = new Size(960, 680);
            StartPosition = FormStartPosition.CenterScreen;
            DoubleBuffered = true;
            BackColor = Color.FromArgb(248, 248, 255);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // Данные за неделю (дни 1–7)
            float[] days = { 1f, 2f, 3f, 4f, 5f, 6f, 7f };
            float[] temps = { 12f, 14f, 15f, 13f, 16f, 18f, 20f };

            // Линейная регрессия
            int n = days.Length;
            double sumX = days.Sum();
            double sumY = temps.Sum();
            double sumXY = 0;
            double sumX2 = 0;
            for (int i = 0; i < n; i++)
            {
                sumXY += days[i] * temps[i];
                sumX2 += days[i] * days[i];
            }
            double k = (n * sumXY - sumX * sumY) / (n * sumX2 - sumX * sumX);
            double b = (sumY - k * sumX) / n;

            // Прогноз на 8, 9, 10 день
            float[] forecastDays = { 8f, 9f, 10f };
            float[] forecastTemps = forecastDays.Select(d => (float)(k * d + b)).ToArray();

            // Область графика
            int margin = 90;
            int graphW = ClientSize.Width - 2 * margin;
            int graphH = 420;
            int graphTop = 100;  // большой отступ сверху

            float minX = 0f;
            float maxX = 11f;
            float minY = 8f;
            float maxY = 24f;

            DrawAxes(g, margin, graphTop, graphW, graphH, minX, maxX, minY, maxY, "День", "Температура °C");

            // Исходные точки — синие кружки
            foreach (var (d, t) in days.Zip(temps))
            {
                float px = margin + (d - minX) / (maxX - minX) * graphW;
                float py = graphTop + graphH - (t - minY) / (maxY - minY) * graphH;
                g.FillEllipse(Brushes.RoyalBlue, px - 7, py - 7, 14, 14);
            }

            // Линия тренда — зелёная
            Pen trendPen = new Pen(Color.ForestGreen, 3.5f);
            float xStart = minX;
            float yStart = (float)(k * xStart + b);
            float pxStart = margin + (xStart - minX) / (maxX - minX) * graphW;
            float pyStart = graphTop + graphH - (yStart - minY) / (maxY - minY) * graphH;

            float xEnd = maxX;
            float yEnd = (float)(k * xEnd + b);
            float pxEnd = margin + (xEnd - minX) / (maxX - minX) * graphW;
            float pyEnd = graphTop + graphH - (yEnd - minY) / (maxY - minY) * graphH;

            g.DrawLine(trendPen, pxStart, pyStart, pxEnd, pyEnd);

            // Прогнозные точки — оранжевые
            foreach (var (d, t) in forecastDays.Zip(forecastTemps))
            {
                float px = margin + (d - minX) / (maxX - minX) * graphW;
                float py = graphTop + graphH - (t - minY) / (maxY - minY) * graphH;
                g.FillEllipse(Brushes.OrangeRed, px - 8, py - 8, 16, 16);
            }

            // Результаты — над графиком
            g.DrawString($"Уравнение тренда: T = {k:F2}·день + {b:F2}",
                         new Font("Segoe UI", 14, FontStyle.Bold), Brushes.ForestGreen, margin + 10, 30);

            g.DrawString($"Прогноз:",
                         new Font("Segoe UI", 12, FontStyle.Bold), Brushes.OrangeRed, margin + 10, 70);

            g.DrawString($"День 8 → {forecastTemps[0]:F1} °C",
                         new Font("Segoe UI", 12), Brushes.OrangeRed, margin + 30, 100);
            g.DrawString($"День 9 → {forecastTemps[1]:F1} °C",
                         new Font("Segoe UI", 12), Brushes.OrangeRed, margin + 30, 130);
            g.DrawString($"День 10 → {forecastTemps[2]:F1} °C",
                         new Font("Segoe UI", 12), Brushes.OrangeRed, margin + 30, 160);
        }

        private void DrawAxes(Graphics g, int left, int top, int width, int height,
                              float minX, float maxX, float minY, float maxY,
                              string xLabel, string yLabel)
        {
            using Pen axisPen = new Pen(Color.Black, 2f);
            g.DrawLine(axisPen, left, top + height, left + width, top + height); // X
            g.DrawLine(axisPen, left, top + height, left, top);                   // Y

            using Font font = new Font("Segoe UI", 10);
            using Brush brush = Brushes.Black;

            // Метки X (дни)
            for (int i = 0; i <= maxX; i += 2)
            {
                float frac = (i - minX) / (maxX - minX);
                float px = left + frac * width;
                g.DrawLine(Pens.Black, px, top + height - 5, px, top + height + 5);
                g.DrawString(i.ToString(), font, brush, px - 8, top + height + 12);
            }
            g.DrawString(xLabel, font, brush, left + width - 50, top + height + 35);

            // Метки Y (температура)
            for (int i = (int)minY; i <= maxY; i += 2)
            {
                float frac = (i - minY) / (maxY - minY);
                float py = top + height - frac * height;
                g.DrawLine(Pens.Black, left - 5, py, left + 5, py);
                g.DrawString(i.ToString(), font, brush, left - 45, py - 10);
            }
            g.DrawString(yLabel, font, brush, left - 70, top - 5);
        }
    }
}