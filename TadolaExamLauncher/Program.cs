using System.Diagnostics;
using System.Threading;
using System.Linq;
using Microsoft.Win32;
using System.Windows.Forms;

namespace TadolaExamLauncher
{
    internal static class Program
    {

        //static Process browserProcess;
        [STAThread]
        static void Main()
        {
            try
            {
                // To customize application configuration such as set high DPI settings or default font,
                // see https://aka.ms/applicationconfiguration.
                ApplicationConfiguration.Initialize();

                // jalankan guardian di background thread
                Thread guardian = new Thread(GuardianLoop);
                guardian.IsBackground = true;
                guardian.Start();


                //// loop guardian
                Application.Run(new Form1());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            
          
        }

        static void GuardianLoop()
        {

            KillExplorer();
            while (true)
            {
                Debug.WriteLine("Guardian running...");
                Thread.Sleep(5000);
                KillTaskManager();
                KillForbiddenApps();
                //KODE UNTUK MEMANGGIL BROWSER,
                //if (!IsBrowserRunning())
                //{
                //    StartBrowser();
                //}
            }
        }

        static void KillTaskManager()
        {
            foreach (var p in Process.GetProcessesByName("taskmgr"))
            {
                try
                {
                    p.Kill();
                }
                catch { }
            }
        }

        static void KillExplorer()
        {
            foreach (var p in Process.GetProcessesByName("explorer"))
            {
                try
                {
                    p.Kill();
                }
                catch { }
            }
        }

        //KODE UNTUK MENJALANKAN BROWSER SECARA MANUAL, TAPI KARENA SUDAH ADA DI FORM1, MAKA KODE INI TIDAK DIPAKAI
        //static void StartBrowser()
        //{
        //    try
        //    {
        //        string baseDir = AppDomain.CurrentDomain.BaseDirectory;

        //        string browserPath = Path.GetFullPath(
        //            Path.Combine(baseDir,
        //            @"..\..\..\..\TadolaExamBrowser\bin\Debug\net10.0-windows\TadolaExamBrowser.exe"));

        //        if (!File.Exists(browserPath))
        //        {
        //            MessageBox.Show("Browser tidak ditemukan di:\n" + browserPath);
        //            return;
        //        }

        //        browserProcess = Process.Start(browserPath);
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show(ex.Message);
        //    }
        //}
        //static bool IsBrowserRunning()
        //{
        //    try
        //    {
        //        if (browserProcess == null)
        //            return false;

        //        return !browserProcess.HasExited;
        //    }
        //    catch
        //    {
        //        return false;
        //    }
        //}


        // KODE UNTUK MEAKTIFKAN DAN MENONAKTIFKAN APLIKASI SELAIN EXAM
        static void KillForbiddenApps()
        {
            foreach (Process p in Process.GetProcesses())
            {
                try
                {
                    string name = p.ProcessName;

                    if (!allowedProcesses.Contains(name))
                    {
                        // contoh blok aplikasi berbahaya
                        if (name == "chrome" ||
                            name == "msedge" ||
                            name == "firefox" ||
                            name == "explorer" ||
                            name == "cmd" ||
                            name == "powershell" ||
                            name == "regedit" ||
                            name == "taskmgr")
                        {
                            p.Kill();
                        }
                    }
                }
                catch { }
            }
        }
        static readonly string[] allowedProcesses =
        {
             "TadolaExamLauncher",
            "TadolaExamBrowser",
             //"explorer",
            "System",
             "Idle"
        };

        public static void EnableExamShell()
        {
            try
            {
                string launcherPath = Application.ExecutablePath;

                RegistryKey key = Registry.LocalMachine.OpenSubKey(
                    @"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Winlogon",
                    true);
                if (key == null)
                {
                    key = Registry.LocalMachine.CreateSubKey(
                @"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Winlogon");
                }
                string currentShell = key.GetValue("Shell")?.ToString();

                // hanya ubah jika belum launcher
                if (currentShell != launcherPath)
                {
                    key.SetValue("Shell", launcherPath);
                }

                key.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal mengaktifkan exam shell:\n" + ex.Message);
            }
        }

        static void RestoreExplorerShell()
        {
            try
            {
                RegistryKey key = Registry.LocalMachine.OpenSubKey(
                    @"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Winlogon",
                    true);

                key.SetValue("Shell", "explorer.exe");

                key.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal mengembalikan shell:\n" + ex.Message);
            }
        }
    }



}