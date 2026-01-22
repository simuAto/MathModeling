using System;
using System.Drawing;
using System.Windows.Forms;

class Program20
{
    [STAThread]
    static void Main()
    {
        Application.SetHighDpiMode(HighDpiMode.SystemAware);
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new FormPredatorPrey());
    }
}

class FormPredatorPrey : Form
{
    private double[] prey, predator;
    private Panel pnlGraph;
    private DataGridView dgvTable;

    private const int STEPS = 600;          // больше шагов → видно больше периодов
    private const int TABLE_STEP = 20;      // показывать в таблице не каждую точку

    public FormPredatorPrey()
    {
        this.Text = "20. Хищник — Жертва (модель Лотки-Вольтерры)";
        this.Size = new Size(1000, 750);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.BackColor = Color.FromArgb(245, 245, 250);
        this.Font = new Font("Segoe UI", 10f);

        // ──────────────────────────────────────────────
        // Параметры, которые дают нормальные колебания
        // ──────────────────────────────────────────────
        double x0 = 40.0;     // начальное количество жертв
        double y0 = 10.0;     // начальное количество хищников

        double a = 0.5;       // скорость размножения жертв (без хищников)
        double b = 0.02;      // коэффициент смертности жертв от хищников
        double c = 0.3;       // смертность хищников без добычи
        double d = 0.005;     // коэффициент размножения хищников от жертв

        // ──────────────────────────────────────────────

        prey = new double[STEPS];
        predator = new double[STEPS];

        prey[0] = x0;
        predator[0] = y0;

        double maxPop = Math.Max(x0, y0);

        for (int t = 1; t < STEPS; t++)
        {
            double dx = a * prey[t - 1] - b * prey[t - 1] * predator[t - 1];
            double dy = d * prey[t - 1] * predator[t - 1] - c * predator[t - 1];

            prey[t] = Math.Max(0.1, prey[t - 1] + dx);
            predator[t] = Math.Max(0.1, predator[t - 1] + dy);

            maxPop = Math.Max(maxPop, Math.Max(prey[t], predator[t]));
        }

        // График
        pnlGraph = new Panel
        {
            Location = new Point(20, 20),
            Size = new Size(940, 450),
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = Color.White
        };
        pnlGraph.Paint += (s, e) => DrawGraph(e.Graphics, maxPop);
        this.Controls.Add(pnlGraph);

        // Таблица
        dgvTable = new DataGridView
        {
            Location = new Point(20, 490),
            Size = new Size(940, 220),
            ReadOnly = true,
            AllowUserToAddRows = false,
            RowHeadersVisible = false,
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        };

        dgvTable.Columns.Add("t", "Время");
        dgvTable.Columns.Add("Prey", "Жертвы");
        dgvTable.Columns.Add("Pred", "Хищники");

        dgvTable.Columns["t"].Width = 80;
        dgvTable.Columns["Prey"].DefaultCellStyle.Format = "N1";
        dgvTable.Columns["Pred"].DefaultCellStyle.Format = "N1";

        for (int i = 0; i < STEPS; i += TABLE_STEP)
        {
            dgvTable.Rows.Add(i, prey[i].ToString("N1"), predator[i].ToString("N1"));
        }

        this.Controls.Add(dgvTable);

        // Заголовок
        var lblTitle = new Label
        {
            Text = "Модель Лотки-Вольтерры — колебания популяций",
            Location = new Point(20, 720),
            AutoSize = true,
            Font = new Font("Segoe UI", 12f, FontStyle.Bold)
        };
        this.Controls.Add(lblTitle);
    }

    private void DrawGraph(Graphics g, double maxPopulation)
    {
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        int w = pnlGraph.Width;
        int h = pnlGraph.Height;
        int marginL = 80;
        int marginB = 60;
        int marginT = 40;
        int marginR = 30;

        int plotW = w - marginL - marginR;
        int plotH = h - marginT - marginB;

        g.Clear(Color.White);

        using var gridPen = new Pen(Color.FromArgb(210, 215, 225), 1f);
        using var axisPen = new Pen(Color.FromArgb(90, 100, 120), 1.8f);
        using var textBrush = Brushes.Black;
        using var labelFont = new Font("Segoe UI", 9.5f);
        using var titleFont = new Font("Segoe UI", 11f, FontStyle.Bold);

        // Сетка X — каждые 100 шагов
        for (int t = 0; t <= STEPS; t += 100)
        {
            float x = marginL + (float)(t * plotW / (STEPS - 1.0));
            g.DrawLine(gridPen, x, marginT, x, h - marginB);
            g.DrawString(t.ToString(), labelFont, textBrush, x - 20, h - marginB + 10);
        }

        // Сетка Y — динамический шаг
        double yStep = Math.Max(50, Math.Pow(10, Math.Floor(Math.Log10(maxPopulation / 8))));
        for (double val = 0; val <= maxPopulation + yStep / 2; val += yStep)
        {
            float norm = (float)(val / maxPopulation);
            float y = marginT + (float)(plotH * (1 - norm));
            g.DrawLine(gridPen, marginL, y, w - marginR, y);
            g.DrawString(val.ToString("0"), labelFont, textBrush, marginL - 55, y - 10);
        }

        // Оси
        g.DrawLine(axisPen, marginL, marginT, marginL, h - marginB);
        g.DrawLine(axisPen, marginL, h - marginB, w - marginR, h - marginB);

        // Названия осей
        DrawRotatedText(g, "Численность", titleFont, textBrush, 30, marginT + plotH / 2 + 30, -90);
        g.DrawString("Время (условные единицы)", titleFont, textBrush, marginL + plotW / 2 - 120, h - 35);

        // Кривая жертв — зелёная
        DrawCurve(g, prey, Color.FromArgb(60, 180, 80), maxPopulation, marginL, marginT, plotW, plotH);

        // Кривая хищников — красная
        DrawCurve(g, predator, Color.FromArgb(220, 60, 50), maxPopulation, marginL, marginT, plotW, plotH);

        // Легенда
        using var legendFont = new Font("Segoe UI", 10f);
        g.FillRectangle(new SolidBrush(Color.FromArgb(60, 180, 80)), w - 170, marginT + 15, 18, 18);
        g.DrawString("Жертвы", legendFont, Brushes.Black, w - 145, marginT + 13);

        g.FillRectangle(new SolidBrush(Color.FromArgb(220, 60, 50)), w - 170, marginT + 45, 18, 18);
        g.DrawString("Хищники", legendFont, Brushes.Black, w - 145, marginT + 43);
    }

    private void DrawCurve(Graphics g, double[] data, Color color, double maxVal, int left, int top, int w, int h)
    {
        if (data.Length < 2) return;

        using var pen = new Pen(color, 2.8f) { LineJoin = System.Drawing.Drawing2D.LineJoin.Round };

        PointF prev = new PointF();
        bool first = true;

        for (int i = 0; i < data.Length; i++)
        {
            float x = left + (float)(i * w / (data.Length - 1.0));
            float norm = (float)(data[i] / maxVal);
            norm = Math.Clamp(norm, 0f, 1f);
            float y = top + (float)(h * (1 - norm));

            if (!first)
                g.DrawLine(pen, prev.X, prev.Y, x, y);

            prev = new PointF(x, y);
            first = false;
        }
    }

    private static void DrawRotatedText(Graphics g, string text, Font font, Brush brush, float x, float y, float angle)
    {
        g.TranslateTransform(x, y);
        g.RotateTransform(angle);
        g.DrawString(text, font, brush, new PointF(0, -font.Height / 2f));
        g.ResetTransform();
    }
}