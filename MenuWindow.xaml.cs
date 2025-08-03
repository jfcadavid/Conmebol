using System.Windows;

namespace ConmebolApp
{
    public partial class MenuWindow : Window
    {
        public MenuWindow()
        {
            InitializeComponent();
        }
        private void BtnJugadores_Click(object sender, RoutedEventArgs e)
        {
            JugadoresWindow jugadoresWin = new JugadoresWindow();
            jugadoresWin.Show();
        }

        private void BtnJuniors_Click(object sender, RoutedEventArgs e)
        {
            var juniors = new JugadoresWindow(23, true);
            juniors.Show();
        }
        private void BtnSeniors_Click(object sender, RoutedEventArgs e)
        {
            var seniors = new JugadoresWindow(31, false);
            seniors.Show();
        }
        private void BtnContratos_Click(object sender, RoutedEventArgs e)
        {
            ContratosWindow ventana = new ContratosWindow();
            ventana.ShowDialog();
        }
        private void BtnSalir_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}