using AppFloristeria.Data;
using AppFloristeria.Models;
using System.Formats.Tar;

namespace AppFloristeria;

public partial class VariedadesPage : ContentPage
{
    Variedades variedades;

    public VariedadesPage()
    {
        InitializeComponent();
        new Cajas("floricola.db");          // asegura que existan las tablas
        new Bonches("floricola.db");
        variedades = new Variedades("floricola.db");
        CargarLista();
    }

    private void CargarLista()
    {
        VariedadesCollectionView.ItemsSource = variedades.Leer();
    }

    private void Limpiar()
    {
        IdEntry.Text = string.Empty;
        NombreEntry.Text = string.Empty;
        ColorEntry.Text = string.Empty;
        MinEntry.Text = string.Empty;
        MaxEntry.Text = string.Empty;
    }

    private void VariedadesCollectionView_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        Variedad variedad = (Variedad)e.CurrentSelection.FirstOrDefault();
        if (variedad == null)
            return;

        VariedadesCollectionView.SelectedItem = null;

        // modo edicion
        IdEntry.Text = variedad.Id.ToString();
        NombreEntry.Text = variedad.Nombre;
        ColorEntry.Text = variedad.Color;
        MinEntry.Text = variedad.LongitudMinCm.ToString();
        MaxEntry.Text = variedad.LongitudMaxCm.ToString();
    }

    private void cmdNuevo_Clicked(object sender, EventArgs e)
    {
        Limpiar();
    }

    private void cmdGuardar_Clicked(object sender, EventArgs e)
    {
        try
        {
            Variedad variedad = new Variedad
            {
                Id = string.IsNullOrEmpty(IdEntry.Text) ? 0 : Convert.ToInt32(IdEntry.Text),
                Nombre = NombreEntry.Text,
                Color = ColorEntry.Text,
                LongitudMinCm = Convert.ToInt32(MinEntry.Text),
                LongitudMaxCm = Convert.ToInt32(MaxEntry.Text)
            };

            if (variedad.Id == 0)
            {
                variedades.Insertar(variedad);
                DisplayAlertAsync("Éxito", "Variedad creada con éxito", "OK");
            }
            else
            {
                variedades.Actualizar(variedad);
                DisplayAlertAsync("Éxito", "Variedad actualizada con éxito", "OK");
            }

            Limpiar();
            CargarLista();
        }
        catch (Exception ex)
        {
            DisplayAlertAsync("Error", "Error al guardar la variedad. " + ex.Message, "OK");
        }
    }

    private void cmdEliminar_Clicked(object sender, EventArgs e)
    {
        try
        {
            if (string.IsNullOrEmpty(IdEntry.Text))
            {
                DisplayAlertAsync("Información", "Seleccione una variedad de la lista", "OK");
                return;
            }

            variedades.Eliminar(Convert.ToInt32(IdEntry.Text));
            DisplayAlertAsync("Éxito", "Variedad eliminada con éxito", "OK");
            Limpiar();
            CargarLista();
        }
        catch (Exception ex)
        {
            DisplayAlertAsync("Error", "Error al eliminar la variedad. " + ex.Message, "OK");
        }
    }

    private void cmdVolver_Clicked(object sender, EventArgs e)
    {
        Navigation.PopAsync();
    }
}