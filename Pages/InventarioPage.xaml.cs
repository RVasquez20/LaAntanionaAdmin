using System.Windows;
using System.Windows.Controls;
using LaAntanonaAdmin.Data;
using LaAntanonaAdmin.Models;
using Microsoft.EntityFrameworkCore; // Necesario para Include y ToListAsync

namespace LaAntanonaAdmin.Pages
{
    public partial class InventarioPage : Page
    {
        public InventarioPage()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            CargarDatos();
        }

        private void CargarDatos()
        {
            try
            {
                using (var context = new AntiguedadesDbContext())
                {
                    // Cargamos los productos de la BD
                    // Usamos AsNoTracking para que sea más rápido (solo lectura)
                    var lista = context.Productos
                                       .OrderByDescending(p => p.IdProducto)
                                       .AsNoTracking()
                                       .ToList();

                    gridProductos.ItemsSource = lista;
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Error al cargar productos: " + ex.Message);
            }
        }

        private void BtnBuscar_Click(object sender, RoutedEventArgs e)
        {
            // Aquí filtraremos luego
            MessageBox.Show("Buscando: " + txtBuscar.Text);
        }

        private void BtnNuevo_Click(object sender, RoutedEventArgs e)
        {
            // Importante: Asegúrate de tener el 'using' correcto arriba si cambiaste el namespace
            // using LaAntanonaAdmin.Windows; 

            var form = new Windows.ProductoFormWindow();

            // ShowDialog bloquea la ventana de atrás hasta que cierres esta (Modal)
            bool? resultado = form.ShowDialog();

            if (resultado == true)
            {
                // Si guardó correctamente, recargamos la tabla
                CargarDatos();
            }
        }

        private void BtnEditar_Click(object sender, RoutedEventArgs e)
        {
            // Obtenemos el producto seleccionado de la fila
            var productoSeleccionado = ((FrameworkElement)sender).DataContext as Producto;
            MessageBox.Show("Editar ID: " + productoSeleccionado?.IdProducto);
        }

        private void BtnEliminar_Click(object sender, RoutedEventArgs e)
        {
            var productoSeleccionado = ((FrameworkElement)sender).DataContext as Producto;
            MessageBox.Show("Eliminar ID: " + productoSeleccionado?.IdProducto);
        }
    }
}