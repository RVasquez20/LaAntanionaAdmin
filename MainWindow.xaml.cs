using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows;
using LaAntanonaAdmin.Data; // Para acceder a tu DbContext

namespace LaAntanonaAdmin
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string usuario = txtUsuario.Text;
            string pass = txtPassword.Password;

            // 1. Validación simple (Hardcoded por ahora)
            if (string.IsNullOrWhiteSpace(usuario) || string.IsNullOrWhiteSpace(pass))
            {
                MessageBox.Show("Por favor ingrese usuario y contraseña.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // 2. Probamos la conexión a la Base de Datos
            // Esto valida que tu App.config y tu Scaffold funcionaron bien
            try
            {
                // Deshabilitamos el botón para que no le den doble clic
                btnLogin.IsEnabled = false;
                this.Cursor = System.Windows.Input.Cursors.Wait;

                using (var context = new AntiguedadesDbContext())
                {
                    // Intenta conectarse. Si falla, lanzará una excepción.
                    if (context.Database.CanConnect())
                    {
                        // ¡CONEXIÓN EXITOSA!

                        // Abrimos el Dashboard
                        Dashboard dashboard = new Dashboard();
                        dashboard.Show();

                        // Cerramos esta ventana de login
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("No se pudo conectar a la base de datos.", "Error de Conexión", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocurrió un error al conectar:\n{ex.Message}", "Error Crítico", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                // Reactivamos el botón pase lo que pase
                btnLogin.IsEnabled = true;
                this.Cursor = System.Windows.Input.Cursors.Arrow;
            }
        }
    }
}