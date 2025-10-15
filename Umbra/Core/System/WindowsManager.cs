using System.Diagnostics;
using System.IO;
using Microsoft.Win32;

namespace Umbra.Core.System
{
    internal static class WindowsManager
    {
        private const string AppName = "Umbra";
        private const string RunKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Run";

        public static bool ActivateAutoStart(string? extraArgs = null)
        {
            try
            {
                var exe = Environment.ProcessPath!;
                if (!File.Exists(exe)) return false;

                var value = Quote(exe) + (string.IsNullOrWhiteSpace(extraArgs) ? "" : " " + extraArgs.Trim());

                using var key = Registry.CurrentUser.OpenSubKey(RunKeyPath, writable: true)
                               ?? Registry.CurrentUser.CreateSubKey(RunKeyPath, true);
                key.SetValue(AppName, value, RegistryValueKind.String);

                LogAction("ActivateAutoStart", $"Set '{AppName}' at '{key.Name}' with value '{value}'");

                return true;
            }
            catch (Exception ex)
            {
                LogAction("ActivateAutoStart", $"FAILED: {ex.Message}");
                return false;
            }
        }

        public static bool DeactivateAutoStart()
        {
            try
            {
                using var key = Registry.CurrentUser.OpenSubKey(RunKeyPath, writable: true);
                var path = key != null ? key.Name : @"HKEY_CURRENT_USER\" + RunKeyPath;
                key?.DeleteValue(AppName, throwOnMissingValue: false);

                LogAction("DeactivateAutoStart", $"Removed '{AppName}' from '{path}'");
                return true;
            }
            catch (Exception ex)
            {
                LogAction("DeactivateAutoStart", $"FAILED: {ex.Message}");
                return false;
            }
        }

        public static bool IsAutoStartEnabled()
        {
            using var key = Registry.CurrentUser.OpenSubKey(RunKeyPath, writable: false);
            return key?.GetValue(AppName) is string s && !string.IsNullOrWhiteSpace(s);
        }

        private static string Quote(string path) =>
            path.Contains(' ') && !path.StartsWith("\"") ? $"\"{path}\"" : path;

        public static bool IsGameTimeXRunning()
        {
            const string processName = "GameTimeX";
            Process[] processes = Process.GetProcessesByName(processName);
            return processes.Length > 0;
        }

        private static void LogAction(string action, string message)
        {
            try
            {
                var logDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Umbra");
                Directory.CreateDirectory(logDir);
                var logFile = Path.Combine(logDir, "autostart.log");
                var line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} [Umbra] {action}: {message}";
                File.AppendAllText(logFile, line + Environment.NewLine);
            }
            catch { }
        }
    }
}
