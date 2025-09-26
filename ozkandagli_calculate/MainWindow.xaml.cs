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

namespace ozkandagli_calculate
{
    /// <summary>
    /// Logique d'interaction pour MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        double first_no = 0;
        double second_no = 0;
        double result = 0;
        char operation = '\0';
        private void BTN_3_Click(object sender, RoutedEventArgs e)
        {
            display("3");

        }

        private void BTN_1_Click(object sender, RoutedEventArgs e)
        {
            display("1");

        }

        private void BTN_égale_Click(object sender, RoutedEventArgs e)
        {
            second_no = double.Parse(TB_display.Text);
            switch (operation)
            {
                case '+':
                    result = first_no + second_no;
                    break;
                case '-':
                    result = first_no - second_no;
                    break;
                case '*':
                    result = first_no * second_no;
                    break;
                case '/':
                    if (second_no == 0)
                    {
                        MessageBox.Show("Erreur: Division par 0 impossible", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                        TB_display.Text = ""; // Optionnel: Vide l'affichage de la calculatrice
                        return;  // Empêche le reste du calcul
                    }
                    result = first_no / second_no;
                    break;
            }
            string conversion = result.ToString();
            TB_display.Text = conversion;
        }
        private void BTN_2_Click(object sender, RoutedEventArgs e)
        {
            display("2");

        }

        private void BTN_4_Click(object sender, RoutedEventArgs e)
        {
            display("4");
        }

        private void BTN_5_Click(object sender, RoutedEventArgs e)
        {
            display("5");
        }

        private void BTN_6_Click(object sender, RoutedEventArgs e)
        {
            display("6");
        }

        private void BTN_7_Click(object sender, RoutedEventArgs e)
        {
            display("7");
        }

        private void BTN_8_Click(object sender, RoutedEventArgs e)
        {
            display("8");
        }

        private void BTN_9_Click(object sender, RoutedEventArgs e)
        {
            display("9");
        }

        private void BTN_0_Click(object sender, RoutedEventArgs e)
        {
            display("0");
        }

        private void BTN_clear_Click(object sender, RoutedEventArgs e)
        {
            first_no = 0;
            second_no = 0;
            result = 0;
            operation = '\0';
            TB_display.Text = "";
        }


        private void BTN_moins_Click(object sender, RoutedEventArgs e)
        {
            if (TB_display.Text == "")
            {
                TB_display.Text = "-";
                return;
            }
            else
            {
                first_no = int.Parse(TB_display.Text);
                operation = '-';
                TB_display.Text = "";
            }
        }

        private void BTN_Plus_Click(object sender, RoutedEventArgs e)
        {
            first_no = double.Parse(TB_display.Text);
            TB_display.Text = "0";
            operation = '+';
        }
        public void display(string num)
        {
            if (TB_display.Text == "0")
            {
                TB_display.Text = num;
            }
            else
            {
                TB_display.Text = TB_display.Text + num;
            }
        }

        private void BTN_sin_Click(object sender, RoutedEventArgs e)
        {
            double value = double.Parse(TB_display.Text);
            TB_display.Text = Math.Sin(value).ToString();
        }

        private void BTN_cos_Click(object sender, RoutedEventArgs e)
        {

            double value = double.Parse(TB_display.Text);
            TB_display.Text = Math.Cos(value).ToString();
        }

        private void BTN_tan_Click(object sender, RoutedEventArgs e)
        {
            double value = double.Parse(TB_display.Text);
            TB_display.Text = Math.Tan(value).ToString();
        }

        private void BTN_virgule_Click(object sender, RoutedEventArgs e)
        {
            // Ajouter une virgule si elle n'est pas déjà présente dans le texte
            if (!TB_display.Text.Contains(","))
            {
                TB_display.Text += ",";
            }
        }

        private void BTN_fois_Click_1(object sender, RoutedEventArgs e)
        {
            first_no = double.Parse(TB_display.Text);
            TB_display.Text = "0";
            operation = '*';
        }

        private void BTN_divisé_Click_1(object sender, RoutedEventArgs e)
        {
            first_no = double.Parse(TB_display.Text);
            TB_display.Text = "0";
            operation = '/';
        }
    }
}
