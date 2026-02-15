using Barcodeproject.Views;
using System.Diagnostics;
namespace Barcodeproject
{
    public partial class MainPage : ContentPage, IQueryAttributable
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }


        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.ContainsKey("ScannedCodes"))
            {
                var receivedList = query["ScannedCodes"] as List<string>;

                
                BarcodeCollectionView.ItemsSource = receivedList;
            }
        }

        private async void OnScanButtonClicked(object? sender, EventArgs e)
        {
            Debug.WriteLine("yo");
            await Shell.Current.GoToAsync(nameof(ScanPage));
        }
        private async void OnMapButtonClicked(object? sender, EventArgs e)
        {
            
            await Shell.Current.GoToAsync(nameof(MapView));
        }
    }
}
