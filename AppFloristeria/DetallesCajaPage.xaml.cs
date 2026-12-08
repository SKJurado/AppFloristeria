using AppFloristeria.Data;
using AppFloristeria.Models;

namespace AppFloristeria;

public partial class DetalleCajaPage : ContentPage
{
    Cajas cajas;
    Bonches bonches;
    Caja caja;      
    List<Bonche> listaBonches = new List<Bonche>();

    public DetalleCajaPage(Caja cajaSeleccionada)
    {
        InitializeComponent();
        cajas = new Cajas("floricola.db");
        bonches = new Bonches("floricola.db");
        new Variedades("floricola.db"); 

        TipoCajaPicker.ItemsSource = new List<string> { "QB", "HB" };

        if (cajaSeleccionada != null)
        {
            // modo edicion
            caja = cajas.LeerPorId(cajaSeleccionada.Id);
            ClienteEntry.Text = caja.Cliente;
            TipoCajaPicker.SelectedItem = caja.TipoCaja;
            CodigoEntry.Text = caja.CodigoEtiqueta;
        }
        else
        {
            // modo creacion
            caja = null;
            TipoCajaPicker.SelectedItem = "QB";
        }
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        CargarBonches();
        MostrarEstado();
    }

    private void CargarBonches()
    {
        if (caja != null)
            listaBonches = bonches.LeerPorCaja(caja.Id);

        BonchesCollectionView.ItemsSource = listaBonches;
        ActualizarResumen();
    }

    private void ActualizarResumen()
    {
        List<Bonche> validos = listaBonches.Where(b => !b.Rechazado).ToList();
        string tipo = (string)TipoCajaPicker.SelectedItem ?? "QB";
        int maximo = Cajas.MaximoBonches(tipo);
        List<string> variedades = validos.Select(b => b.VariedadNombre).Distinct().ToList();

        NumeroBonchesLabel.Text = "Bonches: " + validos.Count + " de " + maximo
                                  + " (rechazados: " + (listaBonches.Count - validos.Count) + ")";
        TotalTallosLabel.Text = "Total de tallos: " + validos.Sum(b => b.Tallos);
        VariedadesLabel.Text = "Variedades distintas: " + variedades.Count
                               + (variedades.Count > 0 ? " (" + string.Join(", ", variedades) + ")" : "");
    }

    private void MostrarEstado()
    {
        bool abierta = caja == null || caja.Estado == "Armando";

        EstadoLabel.Text = "Estado: " + (caja == null ? "Nueva" : caja.Estado);
        FechaCierreLabel.Text = caja != null && caja.FechaCierre != null ? "Fecha de cierre: " + caja.FechaCierre : "";
        MotivoLabel.Text = caja != null && caja.MotivoReapertura != null ? "Motivo de reapertura: " + caja.MotivoReapertura : "";

        ClienteEntry.IsEnabled = abierta;
        TipoCajaPicker.IsEnabled = abierta;
        CodigoEntry.IsEnabled = abierta;
        cmdGuardar.IsEnabled = abierta;
        cmdCerrar.IsEnabled = abierta && caja != null;
        cmdEliminar.IsEnabled = abierta && caja != null;
        cmdNuevoBonche.IsEnabled = abierta;
        cmdReabrir.IsEnabled = !abierta;
    }

    private void TipoCajaPicker_SelectedIndexChanged(object sender, EventArgs e)
    {
        ActualizarResumen();
    }

    private void cmdGuardar_Clicked(object sender, EventArgs e)
    {
        try
        {
            Caja datos = new Caja
            {
                Id = caja == null ? 0 : caja.Id,
                Cliente = ClienteEntry.Text,
                TipoCaja = (string)TipoCajaPicker.SelectedItem,
                CodigoEtiqueta = CodigoEntry.Text
            };

            if (caja == null)
                caja = cajas.Insertar(datos);
            else
            {
                cajas.Actualizar(datos);
                caja = cajas.LeerPorId(caja.Id);
            }

            MostrarEstado();
            DisplayAlertAsync("Éxito", "Caja guardada con éxito", "OK");
        }
        catch (Exception ex)
        {
            DisplayAlertAsync("Error", "Error al guardar la caja. " + ex.Message, "OK");
        }
    }

    private async void cmdCerrar_Clicked(object sender, EventArgs e)
    {
        try
        {
            caja = cajas.Cerrar(caja.Id);
            MostrarEstado();
            await DisplayAlertAsync("Éxito", "Caja cerrada con éxito", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", "Error al cerrar la caja. " + ex.Message, "OK");
        }
    }

    private async void cmdReabrir_Clicked(object sender, EventArgs e)
    {
        string motivo = await DisplayPromptAsync("Reabrir caja", "Indique el motivo de la reapertura:", "Reabrir", "Cancelar");
        if (motivo == null)
            return;  

        try
        {
            caja = cajas.Reabrir(caja.Id, motivo);
            MostrarEstado();
            await DisplayAlertAsync("Éxito", "Caja reabierta con éxito", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", "Error al reabrir la caja. " + ex.Message, "OK");
        }
    }

    private async void cmdEliminar_Clicked(object sender, EventArgs e)
    {
        bool confirmar = await DisplayAlertAsync("Confirmar", "¿Desea eliminar la caja y sus bonches?", "Sí", "No");
        if (!confirmar)
            return;

        try
        {
            cajas.Eliminar(caja.Id);
            await DisplayAlertAsync("Éxito", "Caja eliminada con éxito", "OK");
            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", "Error al eliminar la caja. " + ex.Message, "OK");
        }
    }

    private void cmdNuevoBonche_Clicked(object sender, EventArgs e)
    {
        if (caja == null)
        {
            DisplayAlertAsync("Información", "Primero guarde la caja", "OK");
            return;
        }
        Navigation.PushAsync(new BonchePage(caja, null));
    }

    private void BonchesCollectionView_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        Bonche boncheSeleccionado = (Bonche)e.CurrentSelection.FirstOrDefault();
        if (boncheSeleccionado == null)
            return;

        BonchesCollectionView.SelectedItem = null;
        Navigation.PushAsync(new BonchePage(caja, boncheSeleccionado));
    }

    private void cmdVolver_Clicked(object sender, EventArgs e)
    {
        Navigation.PopAsync();
    }
}