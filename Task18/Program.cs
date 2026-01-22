using System;
using System.Drawing;
using System.Windows.Forms;

namespace Task18_Transport
    {
        public class Form18 : Form
        {

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form18());
        }
        public Form18()
            {
                Text = "Задача 18. Анализ скорости автомобиля";
                Size = new Size(960, 680);
                StartPosition = FormStartPosition.CenterScreen;
                DoubleBuffered = true;
                BackColor = Color.White;
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);
                Graphics g = e.Graphics;

                // Данные — время в секундах, скорость в км/ч
                float[] timeSec = { 0, 10, 20, 30, 40, 50, 60, 70, 80, 90 };
                float[] speedKmh = { 0, 40, 80, 110, 100, 90, 85, 70, 60, 50 };

                // Расстояние (метод трапеций) в км
                double distanceKm = 0;
                for (int i = 1; i < timeSec.Length; i++)
                {
                    double dtHours = (timeSec[i] - timeSec[i - 1]) / 3600.0;
                    double vAvg = (speedKmh[i - 1] + speedKmh[i]) / 2.0;
                    distanceKm += vAvg * dtHours;
                }

                double totalTimeHours = timeSec[timeSec.Length - 1] / 3600.0;
                double avgSpeedKmh = distanceKm / totalTimeHours;

                // Параметры графика — фиксированные, чтобы исключить деление на 0
                int left = 80;
                int top = 100;
                int graphW = this.ClientSize.Width - 160;
                int graphH = 400;

                float minX = 0;
                float maxX = 100;
                float minY = 0;
                float maxY = 120;

                // Оси
                g.DrawLine(Pens.Black, left, top + graphH, left + graphW, top + graphH); // X
                g.DrawLine(Pens.Black, left, top + graphH, left, top);                   // Y

                // Метки X (время)
                using (Font f = new Font("Arial", 10))
                using (SolidBrush br = new SolidBrush(Color.Black))
                {
                    for (int t = 0; t <= 100; t += 20)
                    {
                        float frac = t / 100f;
                        float px = left + frac * graphW;
                        g.DrawLine(Pens.Black, px, top + graphH - 5, px, top + graphH + 5);
                        g.DrawString(t.ToString(), f, br, px - 10, top + graphH + 10);
                    }
                    g.DrawString("Время, с", f, br, left + graphW - 60, top + graphH + 30);

                    // Метки Y (скорость)
                    for (int v = 0; v <= 120; v += 20)
                    {
                        float frac = v / 120f;
                        float py = top + graphH - frac * graphH;
                        g.DrawLine(Pens.Black, left - 5, py, left + 5, py);
                        g.DrawString(v.ToString(), f, br, left - 40, py - 10);
                    }
                    g.DrawString("Скорость, км/ч", f, br, left - 70, top - 10);
                }

                // Точки и линия скорости
                PointF[] points = new PointF[timeSec.Length];

                for (int i = 0; i < timeSec.Length; i++)
                {
                    float px = left + (timeSec[i] / 100f) * graphW;
                    float py = top + graphH - (speedKmh[i] / 120f) * graphH;

                    points[i] = new PointF(px, py);

                    // Точка — синий кружок
                    g.FillEllipse(Brushes.RoyalBlue, px - 6, py - 6, 12, 12);
                }

                using (Pen bluePen = new Pen(Color.RoyalBlue, 3f))
                {
                    g.DrawLines(bluePen, points);
                }

                // Результаты — текст ниже графика
                using (Font resultFont = new Font("Segoe UI", 13, FontStyle.Bold))
                {
                    g.DrawString($"Средняя скорость: {avgSpeedKmh:F1} км/ч",
                                 resultFont, Brushes.Black, left, top + graphH + 40);

                    g.DrawString($"Общее расстояние: {distanceKm:F2} км (за 90 секунд)",
                                 resultFont, Brushes.Black, left, top + graphH + 80);
                }
            }
        }
    }