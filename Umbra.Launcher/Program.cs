using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Principal;

namespace Umbra.Launcher
{
    internal static class Program
    {
        [STAThread]
        private static int Main(string[] args)
        {
            try
            {
                var baseDir = AppDomain.CurrentDomain.BaseDirectory;
                var exePath = Path.Combine(baseDir, "Umbra.exe");
                var cmdLine = Quote(exePath) + (args != null && args.Length > 0 ? " " + string.Join(" ", args) : "");

                if (File.Exists(exePath) == false) return 1;

                if (IsElevated())
                {
                    if (!StartAsDesktopUser(exePath, cmdLine, Path.GetDirectoryName(exePath)))
                    {
                        // Fallback: notfalls normal starten (dann elevated)
                        var psi = new ProcessStartInfo(exePath) { UseShellExecute = true, WorkingDirectory = Path.GetDirectoryName(exePath) };
                        if (args != null && args.Length > 0) psi.Arguments = string.Join(" ", args);
                        Process.Start(psi);
                    }
                }
                else
                {
                    var psi = new ProcessStartInfo(exePath) { UseShellExecute = true, WorkingDirectory = Path.GetDirectoryName(exePath) };
                    if (args != null && args.Length > 0) psi.Arguments = string.Join(" ", args);
                    Process.Start(psi);
                }

                return 0;
            }
            catch
            {
                return 1;
            }
        }

        private static bool IsElevated()
        {
            using (var id = WindowsIdentity.GetCurrent())
            {
                var p = new WindowsPrincipal(id);
                return p.IsInRole(WindowsBuiltInRole.Administrator);
            }
        }

        private static string Quote(string p) => (p.IndexOf(' ') >= 0 && !p.StartsWith("\"")) ? "\"" + p + "\"" : p;

        private static bool StartAsDesktopUser(string application, string commandLine, string workingDir)
        {
            IntPtr shellWnd = GetShellWindow();
            if (shellWnd == IntPtr.Zero) return false;

            uint explorerPid;
            GetWindowThreadProcessId(shellWnd, out explorerPid);
            if (explorerPid == 0) return false;

            // Auf neueren Windows-Versionen reicht PROCESS_QUERY_LIMITED_INFORMATION
            IntPtr hProc = OpenProcess(0x1000 /*PROCESS_QUERY_LIMITED_INFORMATION*/, false, explorerPid);
            if (hProc == IntPtr.Zero) return false;

            IntPtr hToken = IntPtr.Zero;
            IntPtr hPrimary = IntPtr.Zero;
            try
            {
                const uint TOKEN_ASSIGN_PRIMARY = 0x0001;
                const uint TOKEN_DUPLICATE = 0x0002;
                const uint TOKEN_QUERY = 0x0008;
                const uint DESIRED = TOKEN_ASSIGN_PRIMARY | TOKEN_DUPLICATE | TOKEN_QUERY;

                if (!OpenProcessToken(hProc, DESIRED, out hToken))
                    return false;

                // Primären Token duplizieren
                if (!DuplicateTokenEx(hToken, DESIRED, IntPtr.Zero, SECURITY_IMPERSONATION_LEVEL.SecurityIdentification, TOKEN_TYPE.TokenPrimary, out hPrimary))
                    return false;

                var si = new STARTUPINFO();
                si.cb = Marshal.SizeOf(typeof(STARTUPINFO));
                si.lpDesktop = @"winsta0\default";

                // Mit Profil/Umgebung des Users starten
                const uint LOGON_WITH_PROFILE = 0x00000001;
                const uint CREATE_UNICODE_ENVIRONMENT = 0x00000400;

                PROCESS_INFORMATION pi;
                bool ok = CreateProcessWithTokenW(
                    hPrimary,
                    LOGON_WITH_PROFILE,
                    null,                // applicationName: null -> aus commandLine genommen
                    commandLine,         // muss die exe enthalten
                    CREATE_UNICODE_ENVIRONMENT,
                    IntPtr.Zero,
                    workingDir,
                    ref si,
                    out pi
                );

                if (ok)
                {
                    if (pi.hThread != IntPtr.Zero) CloseHandle(pi.hThread);
                    if (pi.hProcess != IntPtr.Zero) CloseHandle(pi.hProcess);
                }

                return ok;
            }
            finally
            {
                if (hPrimary != IntPtr.Zero) CloseHandle(hPrimary);
                if (hToken != IntPtr.Zero) CloseHandle(hToken);
                if (hProc != IntPtr.Zero) CloseHandle(hProc);
            }
        }

        #region WinAPI
        [DllImport("user32.dll")] private static extern IntPtr GetShellWindow();
        [DllImport("user32.dll")] private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr OpenProcess(uint access, bool inherit, uint processId);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool CloseHandle(IntPtr hObject);

        [DllImport("advapi32.dll", SetLastError = true)]
        private static extern bool OpenProcessToken(IntPtr ProcessHandle, uint DesiredAccess, out IntPtr TokenHandle);

        private enum TOKEN_TYPE { TokenPrimary = 1, TokenImpersonation }
        private enum SECURITY_IMPERSONATION_LEVEL { SecurityAnonymous, SecurityIdentification, SecurityImpersonation, SecurityDelegation }

        [DllImport("advapi32.dll", SetLastError = true)]
        private static extern bool DuplicateTokenEx(
            IntPtr ExistingToken,
            uint DesiredAccess,
            IntPtr TokenAttributes,
            SECURITY_IMPERSONATION_LEVEL ImpersonationLevel,
            TOKEN_TYPE TokenType,
            out IntPtr NewToken);

        [DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern bool CreateProcessWithTokenW(
            IntPtr hToken,
            uint dwLogonFlags,
            string lpApplicationName,
            string lpCommandLine,
            uint dwCreationFlags,
            IntPtr lpEnvironment,
            string lpCurrentDirectory,
            ref STARTUPINFO lpStartupInfo,
            out PROCESS_INFORMATION lpProcessInformation);

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct STARTUPINFO
        {
            public int cb;
            public string lpReserved;
            public string lpDesktop;
            public string lpTitle;
            public int dwX;
            public int dwY;
            public int dwXSize;
            public int dwYSize;
            public int dwXCountChars;
            public int dwYCountChars;
            public int dwFillAttribute;
            public int dwFlags;
            public short wShowWindow;
            public short cbReserved2;
            public IntPtr lpReserved2;
            public IntPtr hStdInput;
            public IntPtr hStdOutput;
            public IntPtr hStdError;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct PROCESS_INFORMATION
        {
            public IntPtr hProcess;
            public IntPtr hThread;
            public int dwProcessId;
            public int dwThreadId;
        }
        #endregion
    }
}
