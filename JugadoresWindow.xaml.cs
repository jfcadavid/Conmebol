using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using ConmebolApp;
using System.Data.Entity;

namespace ConmebolApp
{
    public partial class JugadoresWindow : Window
    {
        private List<JUGADOR> listaCompleta = new List<JUGADOR>(); // Para búsqueda

        private int? filtroEdad = null;
        private bool esJunior = false;
        private short? filtroSeleccion = null;

        public JugadoresWindow(int? filtroEdad=null, bool esJunior= false, short? filtroSeleccion= null)
        {
            InitializeComponent();
            this.filtroEdad = filtroEdad;
            this.esJunior = esJunior;
            this.filtroSeleccion = filtroSeleccion;

            CargarSelecciones();
            CargarJugadores();

        }
        public JugadoresWindow() : this(null, false, null)
        {
            // Constructor vacío que llama al constructor completo
        }

        private void CargarSelecciones()
        {
            using (var db = new CONMEBOLEntities())
            {
                var selecciones = db.SELECCION.ToList();
                cmbSelecciones.ItemsSource = selecciones;
            }
        }

        private void cmbSelecciones_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbSelecciones.SelectedValue == null || listaCompleta == null)
                return;

            short codSeleccion = (short)cmbSelecciones.SelectedValue;

            var filtrados = listaCompleta
                .Where(j => j.CODSEL == codSeleccion)
                .ToList();

            dgJugadores.ItemsSource = filtrados;
        }



        private void CargarJugadores()
        {
            using (var db = new CONMEBOLEntities())
            {
                listaCompleta = db.JUGADOR.Include(j => j.SELECCION).ToList();

                if (filtroEdad.HasValue)
                {
                    if (esJunior)
                        listaCompleta = listaCompleta.Where(j => j.EDAD < filtroEdad).ToList();
                    else
                        listaCompleta = listaCompleta.Where(j => j.EDAD >= filtroEdad).ToList();
                }

                if (filtroSeleccion.HasValue)
                {
                    listaCompleta = listaCompleta.Where(j => j.CODSEL == filtroSeleccion).ToList();
                }

                dgJugadores.ItemsSource = listaCompleta;
            }
        }

        private void BtnAgregar_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                long id = long.Parse(txtID.Text);
                string nombre = txtNombre.Text;
                int numCamiseta = int.Parse(txtNumCam.Text);
                int edad = int.Parse(txtEdad.Text);
                short codSel = short.Parse(txtCodSel.Text);

                using (var db = new CONMEBOLEntities())
                {
                    var nuevo = new JUGADOR
                    {
                        ID = id,
                        NOMBRE = nombre,
                        NUMCAMISETA = numCamiseta,
                        EDAD = edad,
                        CODSEL = codSel
                    };
                    db.JUGADOR.Add(nuevo);
                    db.SaveChanges();
                }

                MessageBox.Show("Jugador agregado exitosamente");
                CargarJugadores();
            }
            catch
            {
                MessageBox.Show("Error al agregar. Verificar los campos.");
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
                if (box == txtID) box.Text = "ID";
                else if (box == txtNombre) box.Text = "Nombre";
                else if (box == txtNumCam) box.Text = "N° Camiseta";
                else if (box == txtEdad) box.Text = "Edad";
                else if (box == txtCodSel) box.Text = "Cod. Selección";
                else if (box == txtBuscar) box.Text = "Buscar nombre";

                box.Foreground = Brushes.Gray;
            }
        }

        private void dgJugadores_CellEditEnding(object sender, DataGridCellEditEndingEventArgs e)
        {
            if (e.EditAction == DataGridEditAction.Commit)
            {
                var jugadorEditado = e.Row.Item as JUGADOR;

                if (jugadorEditado != null)
                {
                    using (var db = new CONMEBOLEntities())
                    {
                        var jugadorOriginal = db.JUGADOR.FirstOrDefault(j => j.ID == jugadorEditado.ID);

                        if (jugadorOriginal != null)
                        {
                            jugadorOriginal.NOMBRE = jugadorEditado.NOMBRE;
                            jugadorOriginal.NUMCAMISETA = jugadorEditado.NUMCAMISETA;
                            jugadorOriginal.EDAD = jugadorEditado.EDAD;

                            db.SaveChanges();
                            MessageBox.Show("Jugador editado correctamente");
                        }
                    }
                }
            }
        }

        private void BtnEliminar_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button boton && boton.DataContext is JUGADOR jugadorAEliminar)
            {
                var confirmacion = MessageBox.Show(
                    $"¿Estás seguro de eliminar al jugador {jugadorAEliminar.NOMBRE}?",
                    "Confirmar eliminación",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (confirmacion == MessageBoxResult.Yes)
                {
                    using (var db = new CONMEBOLEntities())
                    {
                        var jugadorEnDB = db.JUGADOR.FirstOrDefault(j => j.ID == jugadorAEliminar.ID);

                        if (jugadorEnDB != null)
                        {
                            db.JUGADOR.Remove(jugadorEnDB);
                            db.SaveChanges();
                            MessageBox.Show("Eliminado correctamente");
                            CargarJugadores();
                        }
                        else
                        {
                            MessageBox.Show("No se encontró al jugador en la base de datos");
                        }
                    }
                }
            }
        }

        private void txtBuscar_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (dgJugadores == null)
                return;

            string filtro = txtBuscar.Text.ToLower();

            var filtrados = listaCompleta
                .Where(j => j.NOMBRE.ToLower().Contains(filtro))
                .ToList();

            dgJugadores.ItemsSource = filtrados;
        }

    }
}
