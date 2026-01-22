using System;
using System.Drawing;
using System.Windows.Forms;

namespace Task16_RandomWalk
{
    public partial class Form16 : Form
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form16());
        }

        public Form16()
        {
            Text = "Задача 16. Случайное блуждание";
            Size = new Size(960, 680);
            StartPosition = FormStartPosition.CenterScreen;
            DoubleBuffered = true;
            BackColor = Color.FromArgb(245, 245, 250);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // Параметры блуждания
            int steps = 300;                  // количество шагов
            Random rnd = new Random(42);      // фиксированный сид для воспроизводимости
            float stepSize = 15f;             // размер одного шага вверх/вниз

            float[] positions = new float[steps + 1];
            positions[0] = 0f;

            float current = 0f;
            for (int i = 1; i <= steps; i++)
            {
                current += (rnd.NextDouble() < 0.5) ? -stepSize : stepSize;
                positions[i] = current;
            }

            // Диапазон для осей
            float minPos = positions.Min() - 50;
            float maxPos = positions.Max() + 50;

            // Область графика
            int margin = 80;
            int graphWidth = ClientSize.Width - 2 * margin;
            int graphHeight = ClientSize.Height - 2 * margin - 100;
            int graphTop = margin;

            // Оси
            Pen axisPen = new Pen(Color.Black, 2f);
            g.DrawLine(axisPen, margin, graphTop + graphHeight, margin + graphWidth, graphTop + graphHeight); // X
            g.DrawLine(axisPen, margin, graphTop + graphHeight, margin, graphTop);                             // Y

            // Метки осей (упрощённо)
            using Font font = new Font("Segoe UI", 10);
            using Brush brush = Brushes.Black;

            // X — шаги
            for (int i = 0; i <= steps; i += 50)
            {
                float x = margin + (float)i / steps * graphWidth;
                g.DrawLine(Pens.Gray, x, graphTop + graphHeight - 5, x, graphTop + graphHeight + 5);
                g.DrawString(i.ToString(), font, brush, x - 15, graphTop + graphHeight + 12);
            }
            g.DrawString("Шаг", font, brush, margin + graphWidth - 40, graphTop + graphHeight + 35);

            // Y — позиция
            int yStep = 50;
            for (float yVal = (float)Math.Floor(minPos / yStep) * yStep; yVal <= maxPos; yVal += yStep)
            {
                float frac = (yVal - minPos) / (maxPos - minPos);
                float y = graphTop + graphHeight - frac * graphHeight;
                g.DrawLine(Pens.Gray, margin - 5, y, margin + 5, y);
                g.DrawString(yVal.ToString("F0"), font, brush, margin - 55, y - 12);
            }
            g.DrawString("Позиция", font, brush, margin - 70, graphTop - 5);

            // Сам путь
            PointF[] path = new PointF[steps + 1];
            for (int i = 0; i <= steps; i++)
            {
                float px = margin + (float)i / steps * graphWidth;
                float py = graphTop + graphHeight - (positions[i] - minPos) / (maxPos - minPos) * graphHeight;
                path[i] = new PointF(px, py);
            }

            g.DrawLines(new Pen(Color.Navy, 2.5f), path);

            // Начало и конец
            g.FillEllipse(Brushes.DarkGreen, path[0].X - 6, path[0].Y - 6, 12, 12);
            g.FillEllipse(Brushes.DarkRed, path[^1].X - 6, path[^1].Y - 6, 12, 12);

            // Подпись
            g.DrawString("Случайное блуждание: каждый шаг +15 или -15 с равной вероятностью",
                         new Font("Segoe UI", 12), Brushes.Black, margin + 10, graphTop + graphHeight + 70);
        }
    }
}