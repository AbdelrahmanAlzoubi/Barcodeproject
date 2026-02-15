using System;
using System.Collections.Generic;
using System.Text;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
namespace Barcodeproject.ViewModels
{
    public partial class MainViewModel : ObservableObject 
    {
        public MainViewModel() { 
        
        }

        [RelayCommand]
        async Task GotoMapView()
        {
           // await Shell.Current.GoToAsync(nameof(Views.MapPAge));
        }
    }
}
