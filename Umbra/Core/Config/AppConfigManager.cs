using System.IO;
using System.Text.Json;

namespace Umbra.Core.Config
{
    internal class AppConfigManager
    {

        public static AppConfig _appConfig = new AppConfig();

        /// <summary>
        /// Gibt die AppConfig zurück
        /// </summary>
        /// <returns></returns>
        public static AppConfig GetAppConfig()
        {
            return _appConfig;
        }

        public static void LoadAppConfig()
        {
            string appConfigText = File.ReadAllText(new AppConfig().ApplicationConfigPath);

            if (appConfigText == null || appConfigText.Length == 0)
            {
                _appConfig = new AppConfig();
                return;
            }

            _appConfig = JsonSerializer.Deserialize<AppConfig>(appConfigText);
        }

        public static void SaveAppConfig()
        {
            string appConfigText = JsonSerializer.Serialize(GetAppConfig());

            File.WriteAllText(new AppConfig().ApplicationConfigPath, appConfigText);
        }
    }
}
