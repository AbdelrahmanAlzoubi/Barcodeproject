using Barcodeproject.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Maui.Maps;
using System;
using System.Collections.Generic;
using System.Text;

namespace Barcodeproject.ViewModels
{
    public partial class MapViewmodel :ObservableObject
    {
        private readonly LocationService _locationService;
        [ObservableProperty]
        private Location? mylocation;
        [ObservableProperty]
        private MapSpan? mapRegion;
        public MapViewmodel(LocationService locationservice) {
            _locationService = locationservice;
        }
        public async Task Onfirstappearing()
        {
            var location = await _locationService.GetCurrentLocation();
            if (location != null)
            {
                Mylocation = location;
                MapRegion = MapSpan.FromCenterAndRadius(
                new Location(location.Latitude, location.Longitude),
                Distance.FromKilometers(10));
            }
        }
        }
        


    }

