using Finanzas_Sanas.ViewModels;
using Finanzas_Sanas.Views;

namespace Finanzas_Sanas
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(VRegistro), typeof(VRegistro));
            Routing.RegisterRoute(nameof(VDashboard), typeof(VDashboard));
            Routing.RegisterRoute(nameof(VMovimiento), typeof(VMovimiento));
            Routing.RegisterRoute(nameof(VSaludFinanciera), typeof(VSaludFinanciera));
        }
    }
}
