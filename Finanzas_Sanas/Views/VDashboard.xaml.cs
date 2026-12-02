using Microsoft.Maui.Controls;
using Finanzas_Sanas.ViewModels;

namespace Finanzas_Sanas.Views;


public partial class VDashboard : ContentPage
{
    public VDashboard()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is ViewModels.Dashboard vm)
        {
            await vm.CargarDatosCommand.ExecuteAsync(null);
        }
    }
}