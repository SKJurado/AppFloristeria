using AppFloristeria.Data;
using AppFloristeria.Models;

namespace AppFloristeria;

public partial class BonchePage : ContentPage
{
    Bonches bonches;
    Caja caja;
    Bonche bonche;      // null = bonche nuevo
    List<Variedad> listaVariedades;

    public BonchePage(Caja caja, Bonche bonche)
    {
        InitializeComponent();
        bonches = new Bonches("floricola.db");
        this.caja = caja;
        this.bonche = bonche;

        listaVariedades = new Variedades("floricola.db").Leer();
        VariedadPicker.ItemsSource = listaVariedades;
        VariedadPicker.ItemDisplayBinding = new Binding("Descripcion");

        CajaLabel.Text = "Caja: " + caja.CodigoEtiqueta + " (" + caja.TipoCaja + ")";

        if (bonche != null)
        {
            // modo edicion
            VariedadPicker.SelectedItem = listaVariedades.FirstOrDefault(v => v.Id == bonche.VariedadId);
            BloqueEntry.Text = bonche.Bloque;
            CosechadorEntry.Text = bonche.Cosechador;
            LongitudEntry.Text = bonche.LongitudCm.ToString();
            RechazadoCheckBox.IsChecked = bonche.Rechazado;
            CausaEntry.Text = bonche.CausaRechazo;
        }
        else
        {
            // modo creacion
            cmdEliminar.IsEnabled = false;
        }

        // Si la caja esta cerrada no se puede modificar
        if (caja.Estado == "Cerrada")
        {
            cmdGuardar.IsEnabled = false;
            cmdEliminar.IsEnabled = false;
        }
    }

    // Calcula los tallos mientras se escribe la longitud
    private void LongitudEntry_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (int.TryParse(LongitudEntry.Text, out int longitud))
            TallosLabel.Text = "Tallos: " + Bonches.TallosPorLongitud(longitud);
        else
            TallosLabel.Text = "Tallos: -";
    }

    private void cmdGuardar_Clicked(object sender, EventArgs e)
    {
        try
        {
            Variedad variedad = (Variedad)VariedadPicker.SelectedItem;

            Bonche datos = new Bonche
            {
                Id = bonche == null ? 0 : bonche.Id,
                CajaId = caja.Id,
                VariedadId = variedad == null ? 0 : variedad.Id,
                Bloque = BloqueEntry.Text,
                Cosechador = CosechadorEntry.Text,
                LongitudCm = Convert.ToInt32(LongitudEntry.Text),
                Rechazado = RechazadoCheckBox.IsChecked,
                CausaRechazo = CausaEntry.Text
            };

            if (bonche == null)
                bonches.Insertar(datos);
            else
                bonches.Actualizar(datos);

            DisplayAlertAsync("Éxito", "Bonche guardado con " + datos.Tallos + " tallos", "OK");
            Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            DisplayAlertAsync("Error", "Error al guardar el bonche. " + ex.Message, "OK");
        }
    }

    private void cmdEliminar_Clicked(object sender, EventArgs e)
    {
        try
        {
            bonches.Eliminar(bonche);
            DisplayAlertAsync("Éxito", "Bonche eliminado con éxito", "OK");
            Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            DisplayAlertAsync("Error", "Error al eliminar el bonche. " + ex.Message, "OK");
        }
    }

    private void cmdVolver_Clicked(object sender, EventArgs e)
    {
        Navigation.PopAsync();
    }
}