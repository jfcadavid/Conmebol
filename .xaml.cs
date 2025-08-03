using System;
using System.Windows;
using System.Windows.Media;
using ConmebolApp;

namespace ConmebolApp
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void BtnIngresar_Click(object sender, RoutedEventArgs e)
        {
            string usuario = txtUsuario.Text;
            string clave = txtClave.Password;

            if (usuario == "admin" && clave == "1234")
            {
                MenuWindow menu = new MenuWindow();
                menu.Show();
                this.Close(); // Cierra la ventana de login
            }
            else
            {
                MessageBox.Show("Credenciales incorrectas");
            }
        }

        private void txtUsuario_GotFocus(object sender, RoutedEventArgs e)
        {
            if (txtUsuario.Text == "Usuario")
            {
                txtUsuario.Text = "";
                txtUsuario.Foreground = Brushes.White;
            }
        }

        private void txtUsuario_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsuario.Text))
            {
                txtUsuario.Text = "Usuario";
                txtUsuario.Foreground = Brushes.Gray;
            }
        }

    }
}

