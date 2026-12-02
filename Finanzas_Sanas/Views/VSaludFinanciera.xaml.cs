using Microsoft.Maui.Controls;
using Finanzas_Sanas.ViewModels;

namespace Finanzas_Sanas.Views;

public partial class VSaludFinanciera : ContentPage
{
    public VSaludFinanciera()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is SaludFinanciera vm)
        {
            await vm.CargarYSimularCommand.ExecuteAsync(null);
        }
    }
}