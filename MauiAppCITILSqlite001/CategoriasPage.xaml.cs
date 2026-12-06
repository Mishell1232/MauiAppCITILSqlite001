using MauiAppCITILSqlite001.Entidades;

namespace MauiAppCITILSqlite001;

public partial class CategoriasPage : ContentPage

{

    private string nombreBdd = "inventario.db";

    private Persistencia.Categorias categorias;

    private Persistencia.Productos productos;

    public CategoriasPage()

    {

        InitializeComponent();

        categorias = new Persistencia.Categorias(nombreBdd);

        productos = new Persistencia.Productos(nombreBdd);

    }

    // Recarga la lista al volver desde ProductosPage

    protected override void OnAppearing()

    {

        base.OnAppearing();

        CargarProductos();

    }

    private void CargarProductos()

    {

        if (int.TryParse(txtId.Text, out int id))

            lstProductos.ItemsSource = productos.LeerPorCategoria(id);

        else

            lstProductos.ItemsSource = null;

    }

    private void cmdConsultar_Clicked(object sender, EventArgs e)

    {

        try

        {

            var categoria = categorias.LeerPorId(int.Parse(txtId.Text));

            if (categoria != null)

            {

                txtNombre.Text = categoria.Nombre;

                txtDescripcion.Text = categoria.Descripcion;

                CargarProductos();

            }

            else

            {

                DisplayAlertAsync("Error", "Categoria no encontrada", "OK");

            }

        }

        catch (Exception ex)

        {

            DisplayAlertAsync("Error", ex.Message, "OK");

        }

    }

    private void cmdInsertar_Clicked(object sender, EventArgs e)

    {

        try

        {

            var nuevaCategoria = categorias.Crear(txtNombre.Text, txtDescripcion.Text);

            txtId.Text = nuevaCategoria.Id.ToString();

            DisplayAlertAsync("Proceso Ok", "Categoria insertada correctamente", "OK");

        }

        catch (Exception ex)

        {

            DisplayAlertAsync("Error", ex.Message, "OK");

        }

    }

    private void cmdActualizar_Clicked(object sender, EventArgs e)

    {

        try

        {

            bool actualizado = categorias.Actualizar(

                int.Parse(txtId.Text),

                txtNombre.Text,

                txtDescripcion.Text

            );

            if (actualizado)

                DisplayAlertAsync("Proceso Ok", "Categoria actualizada correctamente", "OK");

            else

                DisplayAlertAsync("Error", "No se pudo actualizar la categoria", "OK");

        }

        catch (Exception ex)

        {

            DisplayAlertAsync("Error", ex.Message, "OK");

        }

    }

    private void cmdEliminar_Clicked(object sender, EventArgs e)

    {

        try

        {

            var eliminado = categorias.Eliminar(int.Parse(txtId.Text));

            if (eliminado)

            {

                txtId.Text = "";

                txtNombre.Text = "";

                txtDescripcion.Text = "";

                lstProductos.ItemsSource = null;

                DisplayAlertAsync("Proceso Ok", "Categoria eliminada correctamente", "OK");

            }

            else

                DisplayAlertAsync("Error", "Categoria no encontrada", "OK");

        }

        catch (Exception ex)

        {

            DisplayAlertAsync("Error", ex.Message, "OK");

        }

    }

    // Al tocar un producto de la lista, se abre para editarlo

    private void lstProductos_SelectionChanged(object sender, SelectionChangedEventArgs e)

    {

        var producto = e.CurrentSelection.FirstOrDefault() as Producto;

        if (producto != null)

        {

            lstProductos.SelectedItem = null;

            Navigation.PushAsync(new ProductosPage(producto, nombreBdd));

        }

    }

    private void cmdNuevoProducto_Clicked(object sender, EventArgs e)

    {

        Navigation.PushAsync(new ProductosPage(null, nombreBdd));

    }

}
