using System.Windows;
using System.Windows.Input;
using Umbra.Core.Config;
using Umbra.Core.System;

namespace Umbra.UI.Displays
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class Wnd_Settings : Window
    {

        public Wnd_Settings()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            // Fenster befüllen
            this.CbNoisePattern.IsChecked = AppConfigManager.GetAppConfig().NoisePatternActive;
            this.CbAutoStart.IsChecked = AppConfigManager.GetAppConfig().AutoStart;

            // Debughinweis ergänzen
            if (AppConfigManager.GetAppConfig().DebugEnvironment)
            {
                this.TxtBlockUmbra.Text = "Umbra | DEBUG ENV.";
            }
        }

        private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            DragMove();
        }

        private void OnCloseClick(object sender, RoutedEventArgs e)
        {
            // AppConfig speichern
            AppConfigManager.GetAppConfig().NoisePatternActive = this.CbNoisePattern.IsChecked == true;
            AppConfigManager.GetAppConfig().AutoStart = this.CbAutoStart.IsChecked == true;

            if (this.CbAutoStart.IsChecked == true && !AppConfigManager.GetAppConfig().DebugEnvironment)
                WindowsManager.ActivateAutoStart();
            else
                WindowsManager.DeactivateAutoStart();

            AppConfigManager.SaveAppConfig();

            Hide();
        }

        private void OnMinimizeClick(object sender, RoutedEventArgs e) => WindowState = WindowState.Minimized;

        private void OnMaximizeClick(object sender, RoutedEventArgs e) =>
            WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;

    }
}