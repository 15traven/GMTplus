using System;
using System.Threading;
using System.Threading.Tasks;
using Windows.UI;
using Windows.UI.ViewManagement;
using WinUIEx;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Dispatching;
using GMTplus.Pages;

namespace GMTplus
{
    public partial class App : Application
    {
        private TrayIcon? _trayIcon;
        private readonly UISettings _settings = new();
        private Mutex? _singleInstanceMutex;
        private EventWaitHandle? _trayIconRestoreEvent;

        public App()
        {
            InitializeComponent();
            _settings.ColorValuesChanged += OnColorValuesChanged;
        }

        ~App()
        {
            try
            {
                _singleInstanceMutex?.ReleaseMutex();
                _singleInstanceMutex?.Dispose();
                _trayIconRestoreEvent?.Dispose();
            }
            catch
            { }
        }

        protected override async void OnLaunched(LaunchActivatedEventArgs args)
        {
            const string mutexName = "Global\\GMTPlus_SingleInstance_Mutex";
            const string restoreEventName = "Global\\GMTPlus_RestoreTrayIcon_Event";

            try
            {
                _singleInstanceMutex = new Mutex(true, mutexName, out bool createNew);
                if (!createNew)
                {
                    try
                    {
                        using EventWaitHandle restoreEvent = EventWaitHandle.OpenExisting(restoreEventName);
                        restoreEvent.Set();
                    }
                    catch
                    { 
                    }

                    Exit();
                    return;
                }
            }
            catch
            { }

            try
            {
                _trayIconRestoreEvent = new EventWaitHandle(false, EventResetMode.AutoReset, restoreEventName);
            }
            catch
            { }

            InitializeTrayIcon();
            await UpdateTrayIconAsync();
        }

        private void OnColorValuesChanged(UISettings sender, object args) => _ = UpdateTrayIconAsync();

        private void InitializeTrayIcon()
        {
            _trayIcon = null;
            _trayIcon = new(0, "Assets\\TrayIconWhite.ico", "");
            _trayIcon.ContextMenu += TrayIcon_ContextMenu;
            _trayIcon.IsVisible = true;
        }

        private async Task UpdateTrayIconAsync()
        {
            if (_trayIcon is null)
                return;

            bool isDarkTheme = IsSystemInDarkMode();
            try
            {
                _trayIcon.SetIcon(isDarkTheme ? "Assets\\TrayIconWhite.ico" : "Assets\\TrayIconBlack.ico");
            }
            catch
            {
                _trayIcon.SetIcon("Assets\\TrayIconBlack.ico");
            }

            await Task.CompletedTask;
        }

        private static bool IsSystemInDarkMode()
        {
            try
            {
                UISettings settings = new();
                Color foregroundColor = settings.GetColorValue(UIColorType.Foreground);

                return (foregroundColor.R + foregroundColor.G + foregroundColor.B) > 384;
            }
            catch
            {
                return true;
            }
        }

        private void TrayIcon_ContextMenu(TrayIcon sender, TrayIconEventArgs args)
        {
            args.Flyout = new Flyout()
            {
                Content = new ShellPage(),
                AllowFocusOnInteraction = false
            };

            args.Flyout.Closing += (sender, args) =>
            {
                if (sender is Flyout f)
                    f.Content = null;
            };

            args.Flyout.Opened += (sender, args) =>
            {
                Services.NavigationService.Instance.ClearBackStack();
            };
        }
    }
}
