using Microsoft.Maui.Controls;
using Finanzas_Sanas.ViewModels;

namespace Finanzas_Sanas.Views;

public partial class VMovimiento : ContentPage
{
    public VMovimiento()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is Movimiento vm)
        {
            await vm.CargarCategoriasCommand.ExecuteAsync(null);
        }
    }
}