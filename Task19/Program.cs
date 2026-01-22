using System;
using System.Drawing;
using System.Windows.Forms;

class Program19
{
    [STAThread]
    static void Main()
    {
        Application.SetHighDpiMode(HighDpiMode.SystemAware);
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new FormTempDay());
    }
}

class FormTempDay : Form
{
    private readonly double[] temps;
    private readonly int nPoints = 24 * 6; // 144 точки — каждые 10 минут

    // ЖЁСТКИЕ физические границы температуры (можно под себя подправить)
    private const double MIN_ALLOWED_TEMP = -8.0;
    private const double MAX_ALLOWED_TEMP = 38.0;

    private Panel pnlGraph;

    public FormTempDay()
    {
        this.Text = "19. Температура воздуха за сутки (с ограничением)";
        this.Size = new Size(960, 640);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.BackColor = Color.FromArgb(240, 242, 245);
        this.Font = new Font("Segoe UI", 10f);

        var rnd = new Random(12345);

        temps = new double[nPoints];

        double mean = 13.0;         // среднесуточная
        double amplitude = 11.0;    // размах суточного хода
        double phaseShift = 14.0;   // максимум ~16:00

        double globalMin = double.MaxValue;
        double globalMax = double.MinValue;

        for (int i = 0; i < nPoints; i++)
        {
            double hour = i * (24.0 / nPoints);
            double deterministic = mean + amplitude * Math.Sin(2 * Math.PI * (hour - phaseShift) / 24.0);

            double noise = (rnd.NextDouble() - 0.5) * 4.0; // ±2 °C шума
            double raw = deterministic + noise;

            // ← Вот главная защита: обрезаем температуру в разумные пределы
            temps[i] = Math.Clamp(raw, MIN_ALLOWED_TEMP, MAX_ALLOWED_TEMP);

            if (temps[i] < globalMin) globalMin = temps[i];
            if (temps[i] > globalMax) globalMax = temps[i];
        }

        // Немного расширяем видимый диапазон для красоты
        double viewMin = Math.Floor(globalMin / 5) * 5 - 5;
        double viewMax = Math.Ceiling(globalMax / 5) * 5 + 5;

        // но не уходим за физические границы слишком далеко
        viewMin = Math.Max(viewMin, MIN_ALLOWED_TEMP - 3);
        viewMax = Math.Min(viewMax, MAX_ALLOWED_TEMP + 3);

        pnlGraph = new Panel
        {
            Location = new Point(24, 24),
            Size = new Size(900, 560),
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = Color.White
        };
        pnlGraph.Paint += (s, e) => DrawGraph(e.Graphics, viewMin, viewMax);
        this.Controls.Add(pnlGraph);

        var lblTitle = new Label
        {
            Text = "Моделирование суточной температуры с ограничением диапазона",
            Location = new Point(24, 600),
            AutoSize = true,
            Font = new Font("Segoe UI", 12f, FontStyle.Bold)
        };
        this.Controls.Add(lblTitle);

        this.Invalidate();
    }

    private void DrawGraph(Graphics g, double viewMin, double viewMax)
    {
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        int w = pnlGraph.Width;
        int h = pnlGraph.Height;
        int left = 70;
        int bottom = 55;
        int top = 35;
        int right = 25;

        int plotW = w - left - right;
        int plotH = h - top - bottom;

        g.Clear(Color.White);

        using var gridPen = new Pen(Color.FromArgb(215, 220, 230), 1f);
        using var axisPen = new Pen(Color.FromArgb(70, 80, 100), 1.8f);
        using var textBrush = Brushes.Black;
        using var titleFont = new Font("Segoe UI", 11.5f, FontStyle.Bold);
        using var labelFont = new Font("Segoe UI", 9.5f);

        // Вертикальная сетка — каждые 4 часа
        for (int hr = 0; hr <= 24; hr += 4)
        {
            float x = left + (float)(hr / 24.0 * plotW);
            g.DrawLine(gridPen, x, top, x, h - bottom);
            string lbl = hr == 24 ? "24:00" : $"{hr:00}:00";
            g.DrawString(lbl, labelFont, textBrush, x - 26, h - bottom + 10);
        }

        // Горизонтальная сетка — каждые 5 °C
        double tStep = 5;
        for (double t = Math.Ceiling(viewMin / tStep) * tStep; t <= viewMax; t += tStep)
        {
            float norm = (float)((t - viewMin) / (viewMax - viewMin));
            float y = top + (float)(plotH * (1 - norm));
            g.DrawLine(gridPen, left, y, w - right, y);
            g.DrawString($"{t:F0}°", labelFont, textBrush, left - 48, y - 9);
        }

        // Оси
        g.DrawLine(axisPen, left, top, left, h - bottom);
        g.DrawLine(axisPen, left, h - bottom, w - right, h - bottom);

        // Подписи осей
        DrawRotatedText(g, "Температура, °C", titleFont, textBrush, 18, top + plotH / 2 + 30, -90);
        g.DrawString("Время суток", titleFont, textBrush, left + plotW / 2 - 55, h - 32);

        // Кривая
        if (temps.Length < 2) return;

        using var curvePen = new Pen(Color.FromArgb(210, 50, 35), 3f)
        {
            LineJoin = System.Drawing.Drawing2D.LineJoin.Round,
            StartCap = System.Drawing.Drawing2D.LineCap.Round,
            EndCap = System.Drawing.Drawing2D.LineCap.Round
        };

        PointF prev = new PointF();
        bool first = true;

        for (int i = 0; i < temps.Length; i++)
        {
            double hour = i * (24.0 / (nPoints - 1));
            float x = left + (float)(hour / 24.0 * plotW);

            float norm = (float)((temps[i] - viewMin) / (viewMax - viewMin));
            norm = Math.Clamp(norm, 0f, 1f); // на всякий случай

            float y = top + (float)(plotH * (1 - norm));

            if (!first)
                g.DrawLine(curvePen, prev.X, prev.Y, x, y);

            prev = new PointF(x, y);
            first = false;
        }

        // Статистика вверху графика
        double avg = temps.Average();
        string stats = $"мин: {temps.Min():F1}°C   макс: {temps.Max():F1}°C   средняя: {avg:F1}°C";
        g.DrawString(stats, new Font("Segoe UI", 10.5f), Brushes.DarkBlue,
            left + 12, top + 8);
    }

    private static void DrawRotatedText(Graphics g, string text, Font font, Brush brush, float x, float y, float angle)
    {
        g.TranslateTransform(x, y);
        g.RotateTransform(angle);
        g.DrawString(text, font, brush, 0, 0);
        g.ResetTransform();
    }
}