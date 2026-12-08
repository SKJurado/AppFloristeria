using AppFloristeria.Data;
using AppFloristeria.Models;

namespace AppFloristeria;

public partial class CajasPage : ContentPage
{
    Cajas cajas;

    public CajasPage()
    {
        InitializeComponent();
        cajas = new Cajas("floricola.db");
    }

    // Se ejecuta cada vez que se muestra la pagina (tambien al volver)
    protected override void OnAppearing()
    {
        base.OnAppearing();
        CajasCollectionView.ItemsSource = cajas.Leer();
    }

    private void cmdNuevaCaja_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new DetalleCajaPage(null));
    }

    private void cmdReporte_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new ReporteRechazosPage());
    }

    private void CajasCollectionView_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        Caja cajaSeleccionada = (Caja)e.CurrentSelection.FirstOrDefault();
        if (cajaSeleccionada == null)
            return;

        CajasCollectionView.SelectedItem = null;
        Navigation.PushAsync(new DetalleCajaPage(cajaSeleccionada));
    }
    private void cmdVariedades_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new VariedadesPage());
    }
}