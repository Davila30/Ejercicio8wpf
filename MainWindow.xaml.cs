using System.Windows;

namespace Ejercicio8wpf
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Ejercicio1_Click(object sender, RoutedEventArgs e)
        {
            new Ejercicio1().Show();
        }

        private void Ejercicio2_Click(object sender, RoutedEventArgs e)
        {
            new Ejercicio2().Show();
        }

        private void Ejercicio3_Click(object sender, RoutedEventArgs e)
        {
            new Ejercicio3().Show();
        }

        private void Ejercicio4_Click(object sender, RoutedEventArgs e)
        {
            new Ejercicio4().Show();
        }

        private void Ejercicio5_Click(object sender, RoutedEventArgs e)
        {
            new Ejercicio5().Show();
        }
    }
}