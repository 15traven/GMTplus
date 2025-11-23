using System.ComponentModel;
using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml.Controls;
using GMTplus.Services;
using GMTplus.Pages;

namespace GMTplus.ViewModels
{
    public partial class ShellViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        private readonly NavigationService _navigationService;

        public ShellViewModel()
        {
            _navigationService = NavigationService.Instance;
            _navigationService.PropertyChanged += (sender, args) =>
            {
                if (args.PropertyName == nameof(NavigationService.CanGoBack))
                    OnPropertyChanged(nameof(CanGoBack));
            };
        }

        public NavigationService NavigationService => _navigationService;

        public Frame? ContentFrame
        {
            get => _navigationService.Frame;
            set => _navigationService.Frame = value;
        }

        public bool CanGoBack => _navigationService.CanGoBack;

        public void NavigateToMainPage() => _navigationService.Navigate(typeof(MainPage));

        public void GoBack() => _navigationService.GoBack();

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
