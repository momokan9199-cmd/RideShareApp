using System;
using System.Collections.Generic;
using Microsoft.Maui.Controls;

namespace RideShareApp
{
    public partial class LoginPage : ContentPage
    {
        private readonly Dictionary<string, string> _validStudents = new Dictionary<string, string>
        {
            { "S1234567", "123456" },
            { "S1234568", "123456" },
            { "S2024001", "password" },
            { "S2024002", "password" }
        };

        public LoginPage()
        {
            InitializeComponent();
        }

        private async void OnLoginClicked(object sender, EventArgs e)
        {
            string studentId = StudentIdEntry.Text?.Trim() ?? "";
            string password = PasswordEntry.Text ?? "";

            if (string.IsNullOrEmpty(studentId) || string.IsNullOrEmpty(password))
            {
                ShowError("Please enter both Student ID and Password");
                return;
            }

            if (_validStudents.ContainsKey(studentId) && _validStudents[studentId] == password)
            {
                await Navigation.PushAsync(new DashboardPage());
                Navigation.RemovePage(this);
            }
            else
            {
                ShowError("Invalid Student ID or Password");
            }
        }

        private void ShowError(string message)
        {
            ErrorMessageLabel.Text = message;
            ErrorMessageLabel.IsVisible = true;
        }
    }
}