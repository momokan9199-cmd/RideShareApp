using System;
using System.Collections.ObjectModel;
using System.Linq;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Devices.Sensors;

namespace RideShareApp
{
    public partial class HomePage : ContentPage
    {
        private readonly DatabaseService _dbService;

        public HomePage()
        {
            InitializeComponent();
            _dbService = new DatabaseService();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadRides();
            await GetCurrentLocation();
        }

        private async Task LoadRides()
        {
            var allRides = await _dbService.GetAllRidesAsync();
            var availableRides = allRides.Where(r => !r.IsJoined).ToList();

            var rideItems = availableRides.Select(r => new RideItem
            {
                Route = r.Route,
                Time = r.Time,
                Driver = r.Driver,
                Seats = r.Seats
            }).ToList();

            RidesCollectionView.ItemsSource = new ObservableCollection<RideItem>(rideItems);
        }

        private async Task GetCurrentLocation()
        {
            try
            {
                var status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
                if (status != PermissionStatus.Granted)
                {
                    CurrentLocationLabel.Text = "Location permission denied";
                    return;
                }

                var location = await Geolocation.GetLocationAsync(new GeolocationRequest
                {
                    DesiredAccuracy = GeolocationAccuracy.Medium,
                    Timeout = TimeSpan.FromSeconds(10)
                });

                if (location != null)
                {
                    CurrentLocationLabel.Text = $"📍 {location.Latitude:F4}, {location.Longitude:F4} (GPS)";
                }
                else
                {
                    CurrentLocationLabel.Text = "📍 Location unavailable";
                }
            }
            catch (Exception ex)
            {
                CurrentLocationLabel.Text = "📍 South Gate, Tech Building (Demo)";
                System.Diagnostics.Debug.WriteLine($"GPS Error: {ex.Message}");
            }
        }

        private async void OnJoinClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            var ride = button?.BindingContext as RideItem;

            if (ride != null)
            {
                var allRides = await _dbService.GetAllRidesAsync();
                var originalRide = allRides.FirstOrDefault(r => r.Route == ride.Route && r.Time == ride.Time && !r.IsJoined);

                if (originalRide != null)
                {
                    await _dbService.DeleteRideAsync(originalRide);
                }

                var joinedRecord = new RideRecord
                {
                    Route = ride.Route,
                    Time = ride.Time,
                    Driver = ride.Driver,
                    Seats = ride.Seats,
                    IsJoined = true
                };

                await _dbService.AddRideAsync(joinedRecord);
                await DisplayAlert("Success", $"You joined {ride.Route}", "OK");
                await LoadRides();
            }
        }
    }

    public class RideItem
    {
        public string Route { get; set; } = "";
        public string Time { get; set; } = "";
        public string Driver { get; set; } = "";
        public int Seats { get; set; }
    }
}