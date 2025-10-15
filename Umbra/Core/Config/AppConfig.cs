using System.IO;
using System.Text.Json.Serialization;

namespace Umbra.Core.Config
{
    internal class AppConfig
    {
        /// <summary>
        /// Aktiviert/Deaktiviert das NoisePattern
        /// Wenn deaktiviert, werden die Bildschirme nur augeschwärzt
        /// </summary>
        public bool NoisePatternActive { get; set; }

        /// <summary>
        /// Aktiviert/Deaktiviert das automatische Starten von Umbra
        /// </summary>
        public bool AutoStart { get; set; }

        public bool ShowTutorialSystemTray { get; set; }

        public bool ShowFirstStartupWindow { get; set; }


        // ----------------- NOT SERIALIZED ---------------- //

        // ------------ DEBUG ENVIRONMENT --------------------
        [JsonIgnore]
        public bool DebugEnvironment { get; set; } = false;
        // ----------------------------------------------------

        [JsonIgnore]
        public string RootPath { get; set; } = @"C:";

        [JsonIgnore]
        public string ApplicationFolder { get; set; } = "Umbra";

        /// <summary>
        /// Liefert den Application-Folder-Pfad (Absoluter kompletter Pfad)
        /// </summary>
        /// 
        [JsonIgnore]
        public string ApplicationFolderPath
        {
            get
            {
                return RootPath + Path.DirectorySeparatorChar + ApplicationFolder;
            }
        }

        /// <summary>
        /// Liefert den Config-File Pfad von Umbra
        /// </summary>
        [JsonIgnore]
        public string ApplicationConfigPath
        {
            get
            {
                return ApplicationFolderPath + Path.DirectorySeparatorChar + "umbra-config.conf";
            }
        }

        // -------------------------------------------------- //
    }
}
