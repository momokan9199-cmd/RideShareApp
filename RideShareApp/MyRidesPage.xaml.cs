using System.Linq;
using Microsoft.Maui.Controls;

namespace RideShareApp
{
    public partial class MyRidesPage : ContentPage
    {
        private readonly DatabaseService _dbService;

        public MyRidesPage()
        {
            InitializeComponent();
            _dbService = new DatabaseService();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            var allRides = await _dbService.GetMyRidesAsync();

            // IsJoined 字段现在存在了
            var published = allRides.Where(r => !r.IsJoined).ToList();  // 发布的
            var joined = allRides.Where(r => r.IsJoined).ToList();      // 加入的

            PublishedRidesView.ItemsSource = published;
            JoinedRidesView.ItemsSource = joined;
        }
    }
}