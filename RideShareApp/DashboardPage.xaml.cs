using System;
using Microsoft.Maui.Controls;

namespace RideShareApp
{
    public partial class DashboardPage : ContentPage
    {
        public DashboardPage()
        {
            InitializeComponent();
        }

        private async void OnNearbyRidesClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new HomePage());
        }

        private async void OnPublishRideClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new PublishPage());
        }

        private async void OnMyRidesClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new MyRidesPage());
        }
    }
}