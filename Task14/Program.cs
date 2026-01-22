using System;
using System.Windows.Forms;

namespace Task14_Optimization
{
    public class Form14 : Form
    {
        public Form14()
        {
            Text = "Задача 14. Оптимизация расходов";
            Size = new Size(620, 480);
            Font = new Font("Segoe UI", 11);

            double budget = 100000;
            double bestProfit = 0;
            double bestAdv = 0, bestProd = 0, bestLog = 0;

            // грубый перебор (шаг 5000 руб.)
            for (double adv = 0; adv <= budget; adv += 5000)
            {
                for (double prod = 0; prod <= budget - adv; prod += 5000)
                {
                    double log = budget - adv - prod;

                    // условная прибыль (примерные коэффициенты)
                    double profit = 2.5 * adv + 1.8 * prod + 1.2 * log - 0.00001 * (adv * adv + prod * prod + log * log);

                    if (profit > bestProfit)
                    {
                        bestProfit = profit;
                        bestAdv = adv;
                        bestProd = prod;
                        bestLog = log;
                    }
                }
            }

            string result =
                $"Бюджет: {budget:N0} руб.\n\n" +
                $"Оптимальное распределение:\n" +
                $"Реклама:     {bestAdv:N0} руб.\n" +
                $"Производство: {bestProd:N0} руб.\n" +
                $"Логистика:   {bestLog:N0} руб.\n\n" +
                $"Ожидаемая прибыль: {bestProfit:N0} руб.";

            Label lbl = new Label
            {
                Text = result,
                Location = new Point(30, 30),
                AutoSize = true
            };

            this.Controls.Add(lbl);
        }

        [STAThread]
        static void Main() => Application.Run(new Form14());
    }
}