using AppFloristeria.Data;
using AppFloristeria.Models;


namespace AppFloristeria;

public partial class ReporteRechazosPage : ContentPage
{
    Bonches bonches;

    public ReporteRechazosPage()
    {
        InitializeComponent();
        new Cajas("floricola.db");          // asegura que existan las tablas
        new Variedades("floricola.db");
        bonches = new Bonches("floricola.db");
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        try
        {
            List<Bonche> rechazados = bonches.LeerRechazados();
            int total = bonches.ContarTodos();
            double porcentaje = total == 0 ? 0 : rechazados.Count * 100.0 / total;

            TotalLabel.Text = "Bonches registrados: " + total;
            RechazadosLabel.Text = "Bonches rechazados: " + rechazados.Count
                                   + " (" + rechazados.Sum(b => b.Tallos) + " tallos)";
            PorcentajeLabel.Text = "Porcentaje de rechazo: " + porcentaje.ToString("0.0") + " %";

            CausasCollectionView.ItemsSource = bonches.RechazosPorCausa();
            RechazadosCollectionView.ItemsSource = rechazados;
        }
        catch (Exception ex)
        {
            DisplayAlertAsync("Error", "Error al cargar el reporte. " + ex.Message, "OK");
        }
    }

    private void cmdVolver_Clicked(object sender, EventArgs e)
    {
        Navigation.PopAsync();
    }
}