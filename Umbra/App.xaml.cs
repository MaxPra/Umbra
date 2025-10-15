using System.Windows;
using GameTimeX.Function;
using Hardcodet.Wpf.TaskbarNotification;
using Umbra.Core.Config;
using Umbra.Core.System;
using Umbra.Core.Tutorials;
using Umbra.UI.Displays;

namespace Umbra
{
    public partial class App : Application
    {
        private TaskbarIcon? _tray;
        private KeyInputManager? _keyInputManager;
        private static Mutex _singleInstanceMutex;

        protected override void OnStartup(StartupEventArgs e)
        {
            // App soll nur einmal starten
            const string mutexName = @"Global\Umbra_SingleInstance";
            bool createdNew;
            _singleInstanceMutex = new Mutex(true, mutexName, out createdNew);
            if (!createdNew)
            {
                Shutdown();
                return;
            }

            base.OnStartup(e);

            // App soll ohne sichtbares Fenster weiterlaufen
            ShutdownMode = ShutdownMode.OnExplicitShutdown;

            // MainWindow explizit erzeugen und verstecken
            MainWindow = new Wnd_Settings
            {
                WindowStartupLocation = WindowStartupLocation.CenterScreen
            };
            MainWindow.Hide();

            // Tray anlegen
            _tray = (TaskbarIcon)Resources["TrayIcon"];

            // Umbra initialisieren
            InitializeUmbra();

            // Tutorials zeigen
            ShowTutorials();
        }

        private void ShowTutorials()
        {
            // First Installed Window
            TutorialManager.ShowFirstInstallWindow();

            // System-TrayTutorial
            TutorialManager.ShowSystemTrayTutorial();
        }

        private void InitializeUmbra()
        {
            ApplicationFileManager.CreateApplicationFoldersAndFiles();
            AppConfigManager.LoadAppConfig();

            // KeyListener starten
            _keyInputManager = new KeyInputManager(MainWindow);
            _keyInputManager.StartListening();
        }

        protected override void OnExit(ExitEventArgs e)
        {
            try
            {
                _singleInstanceMutex?.ReleaseMutex();
                _singleInstanceMutex?.Dispose();
            }
            catch { }

            _tray?.Dispose();
            base.OnExit(e);
        }

        private void Open_Click(object sender, RoutedEventArgs e)
        {
            if (MainWindow == null || !MainWindow.IsLoaded)
                MainWindow = new Wnd_Settings { WindowStartupLocation = WindowStartupLocation.CenterScreen };

            if (MainWindow.Visibility != Visibility.Visible)
                MainWindow.Show();

            MainWindow.WindowState = WindowState.Normal;
            MainWindow.Activate();
            MainWindow.Topmost = true;
            MainWindow.Topmost = false;
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            if (_keyInputManager != null)
                _keyInputManager.StopListening();

            Shutdown();
        }
    }
}
