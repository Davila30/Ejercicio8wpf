using System.Windows;
using System.Windows.Input;

namespace Ejercicio8wpf
{
    public partial class Ejercicio5 : Window
    {
        public Ejercicio5()
        {
            InitializeComponent();
        }

        private void ClickEventButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Evento Button.Click - Un evento de acción directa");
        }

        private void MouseEnterButton_MouseEnter(object sender, MouseEventArgs e)
        {
            MessageBox.Show("Evento MouseEnter - Detecta cuando el ratón entra en el botón");
        }

        private void RightClickButton_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            MessageBox.Show("Evento Button_MouseRightButtonDown - Un evento de clic específico con el botón derecho");
        }
    }
}
