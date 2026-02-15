using Barcodeproject.Views;
namespace Barcodeproject

{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(Views.ScanPage), typeof(Views.ScanPage));
            Routing.RegisterRoute(nameof(Views.MapView), typeof(Views.MapView));
        }
    }
}
