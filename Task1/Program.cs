using System;
using System.Drawing;
using System.Windows.Forms;

namespace MathModelingTasks  // ← поменяй на имя своего namespace / solution
{
    public class FormTask1 : Form   // ← можно менять имя класса под номер задачи
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FormTask1());
        }

        public FormTask1()
        {
            // Всё, что нужно для формы — задаём здесь вручную
            this.Text = "Задача 1. График y = x² (x от -10 до 10)";
            this.Size = new Size(820, 640);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.DoubleBuffered = true;          // чтобы график не мерцал
            this.BackColor = Color.WhiteSmoke;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;  // опционально
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // Твои отступы и размеры области графика
            int margin = 60;
            int graphWidth = this.ClientSize.Width - 2 * margin;
            int graphHeight = this.ClientSize.Height - 2 * margin - 40;

            float minX = -10f, maxX = 10f;
            float minY = 0f, maxY = 105f;

            // Рисуем оси (можно вынести в отдельный метод)
            using Pen axisPen = new Pen(Color.Black, 2f);
            g.DrawLine(axisPen, margin, margin + graphHeight, margin + graphWidth, margin + graphHeight); // X
            g.DrawLine(axisPen, margin, margin + graphHeight, margin, margin);                             // Y

            // Метки по осям (упрощённо)
            using Font labelFont = new Font("Segoe UI", 10);
            using Brush textBrush = Brushes.Black;

            for (int i = -10; i <= 10; i += 5)
            {
                if (i == 0) continue;
                float xPos = margin + (i - minX) / (maxX - minX) * graphWidth;
                g.DrawLine(Pens.Black, xPos, margin + graphHeight - 6, xPos, margin + graphHeight + 6);
                g.DrawString(i.ToString(), labelFont, textBrush, xPos - 10, margin + graphHeight + 10);
            }

            for (int i = 0; i <= 100; i += 25)
            {
                float yPos = margin + graphHeight - (i - minY) / (maxY - minY) * graphHeight;
                g.DrawLine(Pens.Black, margin - 6, yPos, margin + 6, yPos);
                g.DrawString(i.ToString(), labelFont, textBrush, margin - 40, yPos - 12);
            }

            // Сам график y = x²
            using Pen curvePen = new Pen(Color.Blue, 3f);
            PointF[] points = new PointF[401];
            for (int i = 0; i < points.Length; i++)
            {
                float x = minX + (maxX - minX) * i / (points.Length - 1f);
                float y = x * x;
                float px = margin + (x - minX) / (maxX - minX) * graphWidth;
                float py = margin + graphHeight - (y - minY) / (maxY - minY) * graphHeight;
                points[i] = new PointF(px, py);
            }
            g.DrawLines(curvePen, points);

            // Заголовок
            g.DrawString("y = x²   (от -10 до 10)",
                         new Font("Segoe UI", 14, FontStyle.Bold),
                         Brushes.DarkBlue,
                         margin + 10, 15);
        }
    }
}