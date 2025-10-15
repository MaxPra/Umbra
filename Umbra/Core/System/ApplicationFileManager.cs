using System.IO;
using System.Text.Json;
using Umbra.Core.Config;

namespace Umbra.Core.System
{
    internal class ApplicationFileManager
    {
        /// <summary>
        /// Erstellt, falls nötig, die benötigten System-Ordner
        /// </summary>
        public static void CreateApplicationFoldersAndFiles()
        {
            if (!Directory.Exists(AppConfigManager.GetAppConfig().ApplicationFolderPath))
            {
                Directory.CreateDirectory(AppConfigManager.GetAppConfig().ApplicationFolderPath);
            }

            if (!File.Exists(AppConfigManager.GetAppConfig().ApplicationConfigPath))
            {
                AppConfig appConfig = new AppConfig();
                appConfig.AutoStart = true;
                appConfig.NoisePatternActive = false;
                appConfig.ShowTutorialSystemTray = true;
                appConfig.ShowFirstStartupWindow = true;

                File.WriteAllText(AppConfigManager.GetAppConfig().ApplicationConfigPath, JsonSerializer.Serialize(appConfig));
            }

            if (!AppConfigManager.GetAppConfig().DebugEnvironment)
                WindowsManager.ActivateAutoStart();
        }
    }
}
