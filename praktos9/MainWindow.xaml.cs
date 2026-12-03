using System;
using System.Windows;
using System.Collections.Generic;

namespace praktos9
{
    public partial class MainWindow : Window
    {
        private List<int> numbers = new List<int>();
        public MainWindow()
        {
            InitializeComponent();
        }
        private void btnStart_Click(object sender, RoutedEventArgs e)
        {
            numbers.Clear();
            Random rnd = new Random();
            for (int i = 0; i < 10; i++)
            {
                int value = rnd.Next(-100, 101);
                numbers.Add(value);
            }
            int positive = 0;
            int negative = 0;
            int zero = 0;

            for (int i = 0; i < numbers.Count; i++)
            {
                if (numbers[i] > 0)
                {
                    positive++;
                }
                else if (numbers[i] < 0)
                {
                    negative++;
                }
                else
                {
                    zero++;
                }
            }
            lblResult.Text = "Массив: " + string.Join(", ", numbers) +
                              "\n\nПоложительных: " + positive +
                              "\nОтрицательных: " + negative+
                              "\nНулей: " + zero;
        }
        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
        private void btnAbout_Click(object sender, RoutedEventArgs e)
        {
            string info =
                "Разработчик: Бучмеюк Михаил\n" +
                "Практическая работа: № 9, вариант 5\n\n" +
                "Формулировка задания:\n" +
                "Дан массив в диапазоне [-100; 100]. " +
                "Найти количество положительных " +
                "и отрицательных элементов.";

            MessageBox.Show(info, "О программе");
        }
    }
}