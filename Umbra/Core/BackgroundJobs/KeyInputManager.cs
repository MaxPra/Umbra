using System.Runtime.InteropServices;
using System.Windows;
using Core.Runnable;
using Umbra.Core.Config;
using Umbra.Core.System;
using static Umbra.Core.System.KeyInput;
namespace GameTimeX.Function
{
    public class KeyInputManager
    {
        // Thread in dem in gewissen Abständen auf den Key geprüft wird
        private Thread? _th = null;

        //Übergebenes Window
        private Window _wnd;

        private bool _stopListening = false;

        public static int KEY_DOWN_EVENT = 0x1;
        public static int KEY_UP_EVENT = 0x2;

        private bool _key_was_pressed = false;
        private bool _key_was_released = false;

        private BlackoutManager _blackoutManager;

        public KeyInputManager(Window wnd)
        {
            this._wnd = wnd;
            this._blackoutManager = new BlackoutManager();
            _th = new Thread(HandleKeyInputEvent);
        }


        /// <summary>
        /// Startet das Abhören auf den übergebenen Key
        /// </summary>
        public void StartListening()
        {
            if (_th != null)
            {
                _th.IsBackground = true;
                _th.Start();
            }
        }

        /// <summary>
        /// Stoppt das Abhören auf den übergebenen Key
        /// </summary>
        public void StopListening()
        {
            _stopListening = true;
            _th = null;
        }

        /// <summary>
        /// Kümmert sich um das Abhören des Keys und das auslesen
        /// </summary>
        /// <param name="obj"></param>
        private void HandleKeyInputEvent()
        {

            while (true)
            {
                // Abbruch, wenn KeyInputHandler gestoppt wird
                if (_stopListening)
                    break;


                if (CheckForKeyCombination(VirtualKey.VK_CONTROL, VirtualKey.VK_SHIFT, VirtualKey.VK_F12))
                {
                    if (!WindowsManager.IsGameTimeXRunning())
                    {
                        this._wnd.Dispatcher.Invoke((Action)(() =>
                        {
                            _blackoutManager.ToggleBlackoutMonitors(AppConfigManager.GetAppConfig().NoisePatternActive);

                        }));
                    }
                }
                // 20 Millisekunden schlafen legen
                Thread.Sleep(20);
            }
        }

        /// <summary>
        /// Prüft alle Tasten auf der Tastatur und gibt die gedrückte zurück
        /// </summary>
        /// <returns></returns>
        private VirtualKey CheckAllKeysOnKeyboard()
        {
            foreach (int key in Enum.GetValues(typeof(KeyInput.VirtualKey)))
            {
                int keystate = SysWin32.GetAsyncKeyState(key);

                // Prüfen, ob Taste gedrückt
                if ((keystate & 0x8000) != 0)
                {
                    return ParseKeyEnum(key);
                }

            }

            return VirtualKey.VK_NORESULT;
        }

        /// <summary>
        /// Prüft, ob eine Tastenkombination gedrückt wurde (z. B. STRG + B).
        /// </summary>
        private bool CheckForKeyCombination(params VirtualKey[] keys)
        {
            bool allPressed = true;

            foreach (var key in keys)
            {
                int keystate = SysWin32.GetAsyncKeyState((int)key);

                if ((keystate & 0x8000) == 0)
                {
                    allPressed = false;
                    break;
                }
            }

            if (allPressed && !_key_was_pressed)
            {
                _key_was_pressed = true;
                return true;
            }

            if (!allPressed && _key_was_pressed)
            {
                _key_was_pressed = false;
            }

            return false;
        }


        private VirtualKey ParseKeyEnum(int keyCode)
        {
            return (VirtualKey)Enum.ToObject(typeof(VirtualKey), keyCode);
        }
    }

    internal class SysWin32
    {
        [DllImport("user32.dll")]
        public static extern int GetAsyncKeyState(Int32 i);
    }
}
