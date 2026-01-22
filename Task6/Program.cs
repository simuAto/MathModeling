using System;
using System.Drawing;
using System.Windows.Forms;

namespace Task6_Intersection
{
    public class Form6 : Form
    {
        [STAThread]
        static void Main()
        {
            Application.Run(new Form6());
        }

        public Form6()
        {
            Text = "Задача 6. Точка пересечения y = x² и y = 2x + 3";
            Size = new Size(880, 640);
            StartPosition = FormStartPosition.CenterScreen;
            DoubleBuffered = true;
            BackColor = Color.WhiteSmoke;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            int m = 70; int w = ClientSize.Width - 2 * m; int h = ClientSize.Height - 2 * m - 60;
            float minX = -2f, maxX = 5f, minY = -2f, maxY = 12f;

            DrawAxes(g, m, m, w, h, minX, maxX, minY, maxY);

            // y = x² (синяя)
            Pen p1 = new Pen(Color.Blue, 3f);
            PointF[] pts1 = new PointF[301];
            for (int i = 0; i <= 300; i++)
            {
                float x = minX + (maxX - minX) * i / 300f;
                float y = x * x;
                pts1[i] = new PointF(m + (x - minX) / (maxX - minX) * w, m + h - (y - minY) / (maxY - minY) * h);
            }
            g.DrawLines(p1, pts1);

            // y = 2x + 3 (зелёная)
            Pen p2 = new Pen(Color.DarkGreen, 3f);
            PointF[] pts2 = new PointF[2];
            pts2[0] = new PointF(m + (minX - minX) / (maxX - minX) * w, m + h - ((2 * minX + 3) - minY) / (maxY - minY) * h);
            pts2[1] = new PointF(m + (maxX - minX) / (maxX - minX) * w, m + h - ((2 * maxX + 3) - minY) / (maxY - minY) * h);
            g.DrawLines(p2, pts2);

            // Точное решение: x² - 2x - 3 = 0 → (x-3)(x+1)=0 → x = 3 или x = -1
            float[] xs = { -1f, 3f };
            foreach (float x in xs)
            {
                float y = x * x; // или 2*x + 3 — одинаково
                float px = m + (x - minX) / (maxX - minX) * w;
                float py = m + h - (y - minY) / (maxY - minY) * h;
                g.FillEllipse(Brushes.Red, px - 8, py - 8, 16, 16);
                g.DrawString($"x = {x:F1}, y = {y:F1}", new Font("Segoe UI", 10), Brushes.Red, px + 12, py - 10);
            }

            g.DrawString("y = x² (синяя)   и   y = 2x + 3 (зелёная)", new Font("Segoe UI", 13, FontStyle.Bold), Brushes.DarkBlue, m + 10, 20);
            g.DrawString("Пересечения: x = -1 и x = 3", new Font("Segoe UI", 12), Brushes.Red, m + 10, 55);
        }

        private void DrawAxes(Graphics g, int l, int t, int w, int h, float mx, float Mx, float my, float My)
        {
            g.DrawLine(Pens.Black, l, t + h, l + w, t + h);
            g.DrawLine(Pens.Black, l, t + h, l, t);
            // метки упрощённые — можно расширить как в предыдущих задачах
        }
    }
}