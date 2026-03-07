using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace TadolaExamBrowser
{
    public class KeyboardHook
    {
        private IntPtr hookId = IntPtr.Zero;
        private LowLevelKeyboardProc proc;

        public KeyboardHook()
        {
            proc = HookCallback;
            hookId = SetHook(proc);
        }

        public void Unhook()
        {
            UnhookWindowsHookEx(hookId);
        }

        private IntPtr SetHook(LowLevelKeyboardProc proc)
        {
            using (Process curProcess = Process.GetCurrentProcess())
            using (ProcessModule curModule = curProcess.MainModule)
            {
                return SetWindowsHookEx(
                    13,
                    proc,
                    GetModuleHandle(curModule.ModuleName),
                    0
                );
            }
        }

        private delegate IntPtr LowLevelKeyboardProc(
            int nCode,
            IntPtr wParam,
            IntPtr lParam
        );

        private IntPtr HookCallback(
            int nCode,
            IntPtr wParam,
            IntPtr lParam
        )
        {
            if (nCode >= 0)
            {
                int vkCode = Marshal.ReadInt32(lParam);

                bool alt = (Control.ModifierKeys & Keys.Alt) == Keys.Alt;
                bool ctrl = (Control.ModifierKeys & Keys.Control) == Keys.Control;
                bool shift = (Control.ModifierKeys & Keys.Shift) == Keys.Shift;

                Keys key = (Keys)vkCode;

                // SHORTCUT ADMIN EXIT
                if (ctrl && alt && shift && key == Keys.F12)
                {
                    if (Application.OpenForms.Count > 0)
                    {
                        Form f = Application.OpenForms[0];

                        f.BeginInvoke(new Action(() =>
                        {
                            ((Form1)f).AttemptExit();
                        }));
                    }

                    return (IntPtr)1;
                }


                // BLOK KOMBINASI BERBAHAYA

                if (
                    (alt && key == Keys.Tab) ||        // ALT TAB
                    (alt && key == Keys.F4) ||         // ALT F4
                    (key == Keys.LWin) ||              // WIN
                    (key == Keys.RWin) ||              // WIN
                    (ctrl && key == Keys.Escape) ||    // CTRL ESC
                    (alt && key == Keys.Escape)        // ALT ESC
                )
                {
                    return (IntPtr)1;
                }
            }

            return CallNextHookEx(
                hookId,
                nCode,
                wParam,
                lParam
            );
        }

        [DllImport("user32.dll")]
        private static extern IntPtr SetWindowsHookEx(
            int idHook,
            LowLevelKeyboardProc lpfn,
            IntPtr hMod,
            uint dwThreadId
        );

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool UnhookWindowsHookEx(
            IntPtr hhk
        );

        [DllImport("user32.dll")]
        private static extern IntPtr CallNextHookEx(
            IntPtr hhk,
            int nCode,
            IntPtr wParam,
            IntPtr lParam
        );

        [DllImport("kernel32.dll")]
        private static extern IntPtr GetModuleHandle(
            string lpModuleName
        );
    }
}