using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using ConmebolApp;

namespace ConmebolApp
{
    
    public partial class ContratosWindow : Window
    {
        public ContratosWindow()
        {
            InitializeComponent();
            CargarCombos();
            CargarContratos();
        }
        private void CargarCombos()
        {
            using (var db = new CONMEBOLEntities())
            {
                cbJugadores.ItemsSource = db.JUGADOR.ToList();
                cbMarcas.ItemsSource = db.MARCA.ToList();
            }
        }
        private void CargarContratos()
        {
            using (var db = new CONMEBOLEntities())
            {
                var lista = db.CONTRATO.Include("JUGADOR").Include("MARCA").ToList();
                dgContratos.ItemsSource = lista;
            }
        }
        private void BtnAgregarContrato_Click (object sender, RoutedEventArgs e)
        {
            try
            {
                if (cbJugadores.SelectedValue == null|| cbMarcas.SelectedValue == null)
                {
                    MessageBox.Show("Seleccione jugador y marca");
                    return;
                }
                if(!decimal.TryParse(txtValor.Text, out decimal valor))
                {
                    MessageBox.Show("Ingrese un valor valido");
                    return;
                }
                var idJugador = (long)cbJugadores.SelectedValue;
                var idMarca = (long)cbMarcas.SelectedValue;

                using (var db = new CONMEBOLEntities())
                {
                    var nuevo = new CONTRATO
                    {
                        IDJUG = idJugador,
                        CODMARCA = idMarca,
                        VALORCONTRATO = valor,
                    };
                    db.CONTRATO.Add(nuevo);
                    db.SaveChanges();
                }

                MessageBox.Show("Contrato agregado correctamente");
                CargarContratos();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error"+ ex.Message);
            }
        }

        private void BtnEliminarContrato_Click (object sender, RoutedEventArgs e)
        {
            if (sender is Button button  && button.DataContext is CONTRATO contrato) {
                var confirmacion = MessageBox.Show($"¿Desea eliminar el contrato del jugador {contrato.JUGADOR.NOMBRE} con la marca {contrato.MARCA.NOMBRE}?",
                    "Confirmar eliminación", MessageBoxButton.YesNo, MessageBoxImage.Warning);

                if (confirmacion == MessageBoxResult.Yes)
                {
                    using (var db = new CONMEBOLEntities())
                    {
                        var contratoEliminar = db.CONTRATO.FirstOrDefault(c => c.IDJUG == contrato.IDJUG && c.CODMARCA == contrato.CODMARCA);
                        if (contratoEliminar != null) {
                            db.CONTRATO.Remove(contratoEliminar);
                            db.SaveChanges();
                            MessageBox.Show("Contrato borrado");
                            CargarContratos();
                        }
                        else
                        {
                            MessageBox.Show("Contrato no encontrado");
                        }
                    }
                }
            }

        }
        private void TxtBox_GotFocus(object sender, RoutedEventArgs e)
        {
            var box = sender as TextBox;
            if (box != null && box.Foreground == Brushes.Gray)
            {
                box.Text = "";
                box.Foreground = Brushes.Black;
            }
        }

        private void TxtBox_LostFocus(object sender, RoutedEventArgs e)
        {
            var box = sender as TextBox;
            if (box != null && string.IsNullOrWhiteSpace(box.Text))
            {
                if (box == txtValor)
                    box.Text = "Valor";
                box.Foreground = Brushes.Gray;
            }
        }
    }
}
