using Umbra.Core.Config;
using Umbra.UI.Displays;

namespace Umbra.Core.Tutorials
{
    internal class TutorialManager
    {
        public static void ShowSystemTrayTutorial()
        {
            if (!AppConfigManager.GetAppConfig().ShowTutorialSystemTray)
                return;

            AppConfigManager.GetAppConfig().ShowTutorialSystemTray = false;
            AppConfigManager.SaveAppConfig();

            Wnd_ArrowSystemTrayCoach wnd_ArrowSystemTrayCoach = new Wnd_ArrowSystemTrayCoach();
            wnd_ArrowSystemTrayCoach.Show();
        }

        public static void ShowFirstInstallWindow()
        {
            if (!AppConfigManager.GetAppConfig().ShowFirstStartupWindow)
                return;

            AppConfigManager.GetAppConfig().ShowFirstStartupWindow = false;
            AppConfigManager.SaveAppConfig();

            Wnd_Installed wnd_Installed = new Wnd_Installed();
            wnd_Installed.Show();
        }
    }
}
