using System;
using Microsoft.Maui.Controls;

namespace RideShareApp
{
    public partial class PublishPage : ContentPage
    {
        private readonly DatabaseService _dbService;

        public PublishPage()
        {
            InitializeComponent();
            _dbService = new DatabaseService();

            // 座位数变化时，更新旁边的文字显示
            SeatsStepper.ValueChanged += (s, e) =>
            {
                SeatsLabel.Text = $"Seats: {e.NewValue}";
            };
        }

        // 点击发布按钮时执行
        private async void OnPublishClicked(object sender, EventArgs e)
        {
            // 1. 获取用户输入
            string destination = DestinationEntry.Text?.Trim();
            if (string.IsNullOrEmpty(destination))
            {
                await DisplayAlert("Error", "Please enter destination", "OK");
                return;
            }

            string time = TimePicker.SelectedItem?.ToString() ?? "TBD";
            int seats = (int)SeatsStepper.Value;

            // 2. 创建行程记录对象
            var ride = new RideRecord
            {
                Route = $"Current Location → {destination}",
                Time = time,
                Driver = "Me",
                Seats = seats,
                IsJoined = false
            };

            // 3. 保存到数据库
            await _dbService.AddRideAsync(ride);

            // 4. 提示成功
            await DisplayAlert("Success", "Ride published successfully!", "OK");

            // 5. 清空表单，方便继续发布
            DestinationEntry.Text = "";
            TimePicker.SelectedIndex = -1;
            SeatsStepper.Value = 1;
        }
    }
}