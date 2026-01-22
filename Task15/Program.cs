using System;
using System.Drawing;
using System.Windows.Forms;

namespace Task15_PriceOptimization_Final
{
    public class Form15 : Form
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form15());
        }

        public Form15()
        {
            Text = "Задача 15. Выбор наилучшей цены продукта";
            Size = new Size(980, 740);
            StartPosition = FormStartPosition.CenterScreen;
            DoubleBuffered = true;
            BackColor = Color.FromArgb(250, 250, 255);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // Параметры модели (можно менять)
            double minPrice = 400;
            double maxPrice = 2800;
            double cost = 320;              // себестоимость
            double maxDemand = 1800;        // спрос при минимальной цене
            double demandSlope = -0.55;     // падение спроса на единицу цены

            int steps = 400;

            double bestPrice = minPrice;
            double maxProfit = double.MinValue;

            PointF[] curve = new PointF[steps + 1];

            for (int i = 0; i <= steps; i++)
            {
                double price = minPrice + (maxPrice - minPrice) * i / steps;
                double demand = Math.Max(0, maxDemand + demandSlope * price);
                double profit = (price - cost) * demand;

                if (profit > maxProfit)
                {
                    maxProfit = profit;
                    bestPrice = price;
                }

                float px = 90 + (float)i / steps * (ClientSize.Width - 180);
                float py = 560 - (float)(profit / 1300000 * 340);  // масштаб подогнан
                curve[i] = new PointF(px, py);
            }

            // Текст результатов — высоко над графиком
            g.DrawString("Оптимальная цена: " + bestPrice.ToString("N0") + " руб.",
                         new Font("Segoe UI", 18, FontStyle.Bold), Brushes.DarkRed, 90, 30);

            g.DrawString("Максимальная прибыль: " + maxProfit.ToString("N0") + " руб.",
                         new Font("Segoe UI", 16, FontStyle.Bold), Brushes.DarkRed, 90, 75);

            g.DrawString("Прибыль в зависимости от цены\n(спрос падает линейно при росте цены)",
                         new Font("Segoe UI", 12), Brushes.Black, 90, 115);

            g.DrawString("Модель: прибыль = (цена − себестоимость) × спрос,\n" +
                         $"спрос = {maxDemand} {demandSlope:+0.00;-0.00} × цена",
                         new Font("Segoe UI", 10), Brushes.DimGray, 90, 165);

            // График — с большим запасом сверху
            int left = 90;
            int top = 240;               // ← большой отступ от текста
            int gw = ClientSize.Width - 180;
            int gh = 340;                // уменьшена высота графика

            Pen axisPen = new Pen(Color.Black, 2f);
            g.DrawLine(axisPen, left, top + gh, left + gw, top + gh); // X
            g.DrawLine(axisPen, left, top + gh, left, top);           // Y

            using Font f = new Font("Segoe UI", 10);
            using Brush br = Brushes.Black;

            // Метки X (цена)
            for (int p = (int)minPrice; p <= maxPrice; p += 400)
            {
                float frac = (float)((p - minPrice) / (maxPrice - minPrice));
                float px = left + frac * gw;
                g.DrawLine(Pens.LightGray, px, top + gh - 5, px, top + gh + 5);
                g.DrawString(p.ToString("N0"), f, br, px - 20, top + gh + 12);
            }
            g.DrawString("Цена, руб.", f, br, left + gw - 80, top + gh + 35);

            // Метки Y (прибыль в тыс.)
            for (int pr = 0; pr <= 1300000; pr += 200000)
            {
                float frac = (float)pr / 1300000;
                float py = top + gh - frac * gh;
                g.DrawLine(Pens.LightGray, left - 5, py, left + 5, py);
                g.DrawString((pr / 1000).ToString("N0") + " тыс.", f, br, left - 70, py - 12);
            }
            g.DrawString("Прибыль, тыс. руб.", f, br, left - 80, top - 15);

            // Кривая
            g.DrawLines(new Pen(Color.MediumVioletRed, 4f), curve);

            // Точка оптимума — теперь точно на кривой
            float optX = (float)(left + (bestPrice - minPrice) / (maxPrice - minPrice) * gw);
            float optY = top + gh - (float)(maxProfit / 1220000 * gh);
            g.FillEllipse(Brushes.Red, optX - 10, optY - 10, 20, 20);
            g.DrawEllipse(new Pen(Color.Red, 3f), optX - 14, optY - 14, 28, 28);
        }
    }
}