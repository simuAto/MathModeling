using System;
using System.Drawing;
using System.Windows.Forms;

namespace Task10_NewtonCooling
{
    public class Form10 : Form
    {
        [STAThread]
        static void Main()
        {
            Application.Run(new Form10());
        }

        public Form10()
        {
            Text = "Задача 10. Охлаждение по закону Ньютона";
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
            float minX = 0, maxX = 60, minY = 20, maxY = 100;

            DrawAxes(g, m, m, w, h, minX, maxX, minY, maxY);

            double T0 = 20;      // температура среды
            double Tstart = 90;  // начальная температура
            double k = 0.08;     // коэффициент охлаждения

            PointF[] pts = new PointF[201];
            for (int i = 0; i <= 200; i++)
            {
                double t = minX + (maxX - minX) * i / 200.0;
                double T = T0 + (Tstart - T0) * Math.Exp(-k * t);
                float px = m + (float)(t - minX) / (maxX - minX) * w;
                float py = m + h - (float)(T - minY) / (maxY - minY) * h;
                pts[i] = new PointF(px, py);
            }
            g.DrawLines(new Pen(Color.Purple, 3f), pts);

            g.DrawString("T(t) = T₀ + (Tнач - T₀) · e^(-k·t)", new Font("Segoe UI", 13, FontStyle.Bold), Brushes.DarkViolet, m + 10, 20);
            g.DrawString($"T₀ = {T0}°C, Tнач = {Tstart}°C, k = {k}", new Font("Segoe UI", 11), Brushes.Black, m + 10, 55);
        }

        private void DrawAxes(Graphics g, int l, int t, int w, int h, float mx, float Mx, float my, float My)
        {
            g.DrawLine(Pens.Black, l, t + h, l + w, t + h);
            g.DrawLine(Pens.Black, l, t + h, l, t);
            // метки упрощённые — можно расширить как в предыдущих задачах
        }
    }
}