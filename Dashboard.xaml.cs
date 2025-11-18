using System.Windows;
using System.Windows.Controls;

namespace LaAntanonaAdmin
{
    public partial class Dashboard : Window
    {
        public Dashboard()
        {
            InitializeComponent();
            // Al iniciar, cargamos una página por defecto (haremos esto luego)
            // MainFrame.Navigate(new Pages.HomePage());
        }

        private void BtnMenu_Click(object sender, RoutedEventArgs e)
        {
            // Averiguamos qué botón se presionó
            Button boton = (Button)sender;
            string opcion = boton.Name;

            // Cambiamos el título de arriba
            txtTituloPagina.Text = boton.Content.ToString();

            // Navegación simple (Switch)
            // Navegación
            switch (opcion)
            {
                case "btnInicio":
                    // MainFrame.Navigate(new Pages.HomePage()); // Aun no existe
                    break;
                case "btnInventario":
                    // ¡AQUÍ ESTÁ EL CAMBIO!
                    MainFrame.Navigate(new Pages.InventarioPage());
                    break;
                case "btnPromociones":
                    MessageBox.Show("Ir a Promociones");
                    break;
            }
        }

        private void BtnCerrarSesion_Click(object sender, RoutedEventArgs e)
        {
            // Regresar al Login
            MainWindow login = new MainWindow();
            login.Show();
            this.Close();
        }
    }
}