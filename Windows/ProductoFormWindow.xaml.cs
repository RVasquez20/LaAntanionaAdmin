using System.Windows;
using LaAntanonaAdmin.Data;
using System.Linq;
using Microsoft.Win32; // Para OpenFileDialog
using System.Windows.Media.Imaging; // Para manejar la imagen
using System;
using LaAntanonaAdmin.Models;
namespace LaAntanonaAdmin.Windows
{
    public partial class ProductoFormWindow : Window
    {
        // Variable para guardar la ruta de la imagen seleccionada
        private string _rutaImagenSeleccionada;
        public ProductoFormWindow()
        {
            InitializeComponent();
            CargarCategorias();
        }

        private void CargarCategorias()
        {
            // Usamos tu contexto real: AntiguedadesDbContext
            using (var context = new AntiguedadesDbContext())
            {
                // Cargamos solo las categorías activas
                var categorias = context.Categorias
                                        .Where(c => c.Activo==true)
                                        .OrderBy(c => c.Nombre)
                                        .ToList();

                cmbCategoria.ItemsSource = categorias;
            }
        }

    
        // Método auxiliar para cargar la imagen en memoria y mostrarla
        private void MostrarPreview(string ruta)
        {
            try
            {
                BitmapImage bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.UriSource = new Uri(ruta);
                // Esto es importante para liberar el archivo y que no se quede bloqueado
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.EndInit();

                imgPreview.Source = bitmap;
                imgPreview.Visibility = Visibility.Visible; // Hacemos visible la imagen
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar la imagen: " + ex.Message);
            }
        }

        private void BtnGuardar_Click(object sender, RoutedEventArgs e)
        {
            // Validaciones
            if (string.IsNullOrWhiteSpace(txtNombre.Text)) { MessageBox.Show("Falta el Nombre"); return; }
            if (cmbCategoria.SelectedValue == null) { MessageBox.Show("Falta la Categoría"); return; }
            if (!decimal.TryParse(txtPrecioNormal.Text, out decimal precioNormal)) { MessageBox.Show("Precio inválido"); return; }

            decimal? precioOferta = null;
            if (!string.IsNullOrWhiteSpace(txtPrecioOferta.Text))
            {
                if (decimal.TryParse(txtPrecioOferta.Text, out decimal oferta)) precioOferta = oferta;
            }

            try
            {
                using (var context = new AntiguedadesDbContext())
                {
                    // 1. Generar SKU (Lógica simple)
                    var cat = context.Categorias.Find((int)cmbCategoria.SelectedValue);
                    string prefix = cat.Nombre.Length >= 3 ? cat.Nombre.Substring(0, 3).ToUpper() : "GEN";
                    int count = context.Productos.Count() + 1;
                    string skuGenerado = $"{prefix}-{count.ToString("D4")}";

                    // 2. Generar Slug
                    string slug = txtNombre.Text.ToLower().Replace(" ", "-") + "-" + count;

                    // 3. Crear Objeto con TODOS los campos
                    var nuevoProducto = new Producto
                    {
                        Nombre = txtNombre.Text,
                        Descripcion = txtDescripcion.Text,
                        PrecioNormal = precioNormal,
                        PrecioOferta = precioOferta,

                        // CAMPOS QUE FALTABAN:
                        EsOfertaDelDia = chkOfertaDia.IsChecked ?? false,
                        Destacado = chkDestacado.IsChecked ?? false,
                        PromocionId = null, // Puede ser null

                        FechaRegistro = DateTime.Now,
                        Vendido = false,
                        CategoriaId = (int)cmbCategoria.SelectedValue,
                        Sku = skuGenerado,
                        Slug = slug
                    };

                    context.Productos.Add(nuevoProducto);
                    context.SaveChanges();

                    // 4. Guardar Imagen (Referencia)
                    if (!string.IsNullOrWhiteSpace(_rutaImagenSeleccionada))
                    {
                        string ext = System.IO.Path.GetExtension(_rutaImagenSeleccionada);
                        // Nombre lógico para la BD, luego haremos el FTP real
                        string nombreArchivo = $"{slug}{ext}";

                        var imagen = new ImagenesProducto
                        {
                            NombreArchivo = nombreArchivo,
                            EsPrincipal = true,
                            IdProducto = nuevoProducto.IdProducto
                        };
                        context.ImagenesProductos.Add(imagen);
                        context.SaveChanges();
                    }

                    MessageBox.Show($"Producto Guardado!\nSKU: {skuGenerado}");
                    this.DialogResult = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}\n{ex.InnerException?.Message}");
            }
        }
        private void ImagePanel_Drop(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                // Obtenemos los archivos arrastrados
                string[] archivos = (string[])e.Data.GetData(DataFormats.FileDrop);

                if (archivos != null && archivos.Length > 0)
                {
                    string archivo = archivos[0];
                    string extension = System.IO.Path.GetExtension(archivo).ToLower();

                    // Validamos que sea una imagen
                    if (extension == ".jpg" || extension == ".jpeg" || extension == ".png" || extension == ".bmp" || extension == ".webp")
                    {
                        _rutaImagenSeleccionada = archivo;
                        MostrarPreview(_rutaImagenSeleccionada);
                    }
                    else
                    {
                        MessageBox.Show("Por favor arrastra solo archivos de imagen.");
                    }
                }
            }
        }
    }
}