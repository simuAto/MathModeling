using System;
using System.Linq;
using System.Windows.Forms;

namespace Task08_Smoothing_NoGraph
{
    public class Form8 : Form
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form8());
        }

        public Form8()
        {
            this.Text = "Задача 8. Сглаживание данных (скользящее среднее)";
            this.Size = new Size(720, 680);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.WhiteSmoke;
            this.Font = new Font("Consolas", 10.5f);

            // Генерация шумных данных (20–25 значений)
            double[] raw = GenerateNoisyData(24);

            // Сглаживание — простое скользящее среднее с окном 5
            double[] smoothed = MovingAverage(raw, windowSize: 5);

            // Подготовка текста для вывода
            string comparison = "Исходные (шумные) данные     Сглаженные данные       Разница\n";
            comparison += new string('-', 70) + "\n";

            double sumDiff = 0;
            double sumSqDiff = 0;

            for (int i = 0; i < raw.Length; i++)
            {
                double diff = raw[i] - smoothed[i];
                sumDiff += Math.Abs(diff);
                sumSqDiff += diff * diff;

                string line = $"{raw[i],12:F3}          {smoothed[i],12:F3}     {diff,10:F3}";
                if (i < 4 || i >= raw.Length - 4)
                    comparison += line + "   ← края (меньше точек в окне)\n";
                else
                    comparison += line + "\n";
            }

            comparison += new string('-', 70) + "\n";
            comparison += $"Среднее абсолютное отклонение: {sumDiff / raw.Length:F4}\n";
            comparison += $"Среднеквадратичное отклонение: {Math.Sqrt(sumSqDiff / raw.Length):F4}\n\n";
            comparison += "Вывод: сглаженные значения имеют меньшую изменчивость,\n";
            comparison += "удаляют высокочастотный шум, сохраняя основную тенденцию.";

            Label lbl = new Label
            {
                Text = comparison,
                Location = new Point(20, 20),
                AutoSize = true,
                Font = new Font("Consolas", 10.5f)
            };

            Label title = new Label
            {
                Text = "Задача 8. Сглаживание данных — скользящее среднее (окно = 5)",
                Location = new Point(20, lbl.Height + 40),
                AutoSize = true,
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.DarkBlue
            };

            this.Controls.Add(lbl);
            this.Controls.Add(title);

            this.AutoSize = true;
            this.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        }

        private double[] GenerateNoisyData(int count)
        {
            Random rnd = new Random(42); // воспроизводимый результат
            double[] data = new double[count];

            for (int i = 0; i < count; i++)
            {
                // Базовая синусоида + тренд + шум
                double trend = i * 0.4;
                double sine = 8 * Math.Sin(i * 0.35);
                double noise = (rnd.NextDouble() - 0.5) * 7;
                data[i] = trend + sine + noise;
            }

            return data;
        }

        private double[] MovingAverage(double[] data, int windowSize)
        {
            double[] result = new double[data.Length];

            for (int i = 0; i < data.Length; i++)
            {
                double sum = 0;
                int count = 0;

                int start = Math.Max(0, i - windowSize / 2);
                int end = Math.Min(data.Length - 1, i + windowSize / 2);

                for (int j = start; j <= end; j++)
                {
                    sum += data[j];
                    count++;
                }

                result[i] = sum / count;
            }

            return result;
        }
    }
}