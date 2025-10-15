using System.Collections;
using System.ComponentModel;
using System.Configuration.Install;
using Microsoft.Win32;

namespace Umbra.InstallerAction
{
    [RunInstaller(true)]
    public class RegistryCleanup : Installer
    {
        private const string AppName = "Umbra";
        private const string RunKeyRel = @"Software\Microsoft\Windows\CurrentVersion\Run";

        public override void Uninstall(IDictionary savedState)
        {
            base.Uninstall(savedState);

            TryDeleteFromHklm(RunKeyRel, AppName, RegistryView.Registry64);
            TryDeleteFromHklm(RunKeyRel, AppName, RegistryView.Registry32);

            TryDeleteFromAllHku(RunKeyRel, AppName, RegistryView.Registry64);
            TryDeleteFromAllHku(RunKeyRel, AppName, RegistryView.Registry32);
        }

        private static void TryDeleteFromHklm(string relPath, string valueName, RegistryView view)
        {
            try
            {
                using (var baseKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, view))
                using (var run = baseKey.OpenSubKey(relPath, true))
                {
                    run?.DeleteValue(valueName, false);
                }
            }
            catch { }
        }

        private static void TryDeleteFromAllHku(string relPath, string valueName, RegistryView view)
        {
            try
            {
                using (var hku = RegistryKey.OpenBaseKey(RegistryHive.Users, view))
                {
                    foreach (var sid in hku.GetSubKeyNames())
                    {
                        if (sid == ".DEFAULT" || sid.EndsWith("_Classes")) continue;
                        try
                        {
                            using (var userRun = hku.OpenSubKey(sid + "\\" + relPath, true))
                            {
                                userRun?.DeleteValue(valueName, false);
                            }
                        }
                        catch { }
                    }
                }
            }
            catch { }
        }
    }
}
