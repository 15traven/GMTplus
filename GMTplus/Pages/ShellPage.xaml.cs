using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using GMTplus.ViewModels;

namespace GMTplus.Pages
{
    public sealed partial class ShellPage : Page
    {
        public ShellViewModel ViewModel { get; }

        public ShellPage()
        {
            InitializeComponent();
            ViewModel = new ShellViewModel();
            DataContext = ViewModel;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            ViewModel.ContentFrame = ContentFrame;
            ViewModel.NavigateToMainPage();
        }

        private void TitleBar_BackRequested(TitleBar sender, object args) => ViewModel.GoBack();
    }
}
