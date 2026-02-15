using Barcodeproject.ViewModels;
using BarcodeScanning;

namespace Barcodeproject.Views;

public partial class MapView : ContentPage
{
	public MapView(MapViewmodel vm)
	{
		InitializeComponent();
		BindingContext = vm;
	}
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is MapViewmodel vm)
        {

            vm.PropertyChanged += OnVmPropertyChanged;

            if (vm.MapRegion != null)
            {
                MyMap.MoveToRegion(vm.MapRegion);
            }

            await vm.Onfirstappearing();
        }
    }
    private void OnVmPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (sender is MapViewmodel vm && e.PropertyName == nameof(MapViewmodel.MapRegion) && vm.MapRegion != null)
        {
            // Use MainThread to ensure UI updates correctly
            MainThread.BeginInvokeOnMainThread(() =>
            {
                MyMap.MoveToRegion(vm.MapRegion);
            });
        }
    }
}