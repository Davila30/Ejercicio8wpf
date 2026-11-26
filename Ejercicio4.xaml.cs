using System.Windows;

namespace Ejercicio8wpf
{
    public partial class Ejercicio4 : Window
    {
        public Ejercicio4()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Botón pulsado");
        }
    }
}
