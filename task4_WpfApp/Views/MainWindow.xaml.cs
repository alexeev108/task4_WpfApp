using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace task4_WpfApp
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (rate.Text.Length != 0 && sum.Text.Length != 0)
            {
                try
                {
                    double rate_dollar = Convert.ToDouble(rate.Text);
                    double rate_sum = Convert.ToDouble(sum.Text);
                    double res_sum = rate_dollar * rate_sum;
                    resSum.Text = res_sum.ToString();
                }
                catch (FormatException)
                {
                    resSum.Text = "Введите корректно";
                }
            }
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            if (rate_2.Text.Length != 0 && sum_2.Text.Length != 0)
            {
                try
                {
                    double rate_euro = Convert.ToDouble(rate_2.Text);
                    double rate_sum = Convert.ToDouble(sum_2.Text);
                    double res_sum = rate_euro * rate_sum;
                    resSum_2.Text = res_sum.ToString();
                }
                catch (FormatException)
                {
                    resSum_2.Text = "Введите корректно";
                }
            }
        }

        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
            if (rate_3.Text.Length != 0 && sum_3.Text.Length != 0)
            {
                try
                {
                    double rate_grivna = Convert.ToDouble(rate_3.Text);
                    double rate_sum = Convert.ToDouble(sum_3.Text);
                    double res_sum = rate_grivna * rate_sum;
                    resSum_3.Text = res_sum.ToString();
                }
                catch (FormatException)
                {
                    resSum_3.Text = "Введите корректно";
                }
            }
        }

        private void Button_Click_4(object sender, RoutedEventArgs e)
        {
            if (rate_4.Text.Length != 0 && sum_4.Text.Length != 0)
            {
                try
                {
                    double rate_dramm = Convert.ToDouble(rate_4.Text);
                    double rate_sum = Convert.ToDouble(sum_4.Text);
                    double res_sum = rate_dramm * rate_sum;
                    resSum_4.Text = res_sum.ToString();
                }
                catch (FormatException)
                {
                    resSum_4.Text = "Введите корректно";
                }
            }
        }

        private void Button_Click_5(object sender, RoutedEventArgs e)
        {
            if (rate_5.Text.Length != 0)
            {
                try
                {
                    double rate_inch = Convert.ToDouble(rate_5.Text);
                    double res_sum = rate_inch * 0.0254;
                    resSum_5.Text = res_sum.ToString();
                }
                catch (FormatException)
                {
                    resSum_5.Text = "Введите корректно";
                }
            }
        }

        private void Button_Click_6(object sender, RoutedEventArgs e)
        {
            if (rate_6.Text.Length != 0)
            {
                try
                {
                    double rate_feet = Convert.ToDouble(rate_6.Text);
                    double res_sum = rate_feet * 0.3048;
                    resSum_6.Text = res_sum.ToString();
                }
                catch (FormatException)
                {
                    resSum_6.Text = "Введите корректно";
                }
            }
        }

        private void Button_Click_7(object sender, RoutedEventArgs e)
        {
            if (rate_7.Text.Length != 0)
            {
                try
                {
                    double rate_miles = Convert.ToDouble(rate_7.Text);
                    double res_sum = rate_miles * 1609.34;
                    resSum_7.Text = res_sum.ToString();
                }
                catch (FormatException)
                {
                    resSum_7.Text = "Введите корректно";
                }
            }
        }

        private void Button_Click_8(object sender, RoutedEventArgs e)
        {
            if (rate_8.Text.Length != 0)
            {
                try
                {
                    double rate_versts = Convert.ToDouble(rate_8.Text);
                    double res_sum = rate_versts * 1066.8;
                    resSum_8.Text = res_sum.ToString();
                }
                catch (FormatException)
                {
                    resSum_8.Text = "Введите корректно";
                }
            }
        }        
    }
}
