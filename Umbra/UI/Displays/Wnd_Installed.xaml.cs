using System.Windows;

namespace Umbra.UI.Displays
{
    public partial class Wnd_Installed : Window
    {
        public Wnd_Installed()
        {
            InitializeComponent();
            Loaded += (_, __) => Activate(); // bring to front
        }

        private void TitleBar_MouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (e.ClickCount == 2) return;
            DragMove();
        }

        private void OnCloseClick(object sender, RoutedEventArgs e) => Close();
    }
}
