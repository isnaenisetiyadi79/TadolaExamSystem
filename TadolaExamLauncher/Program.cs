using System.Diagnostics;
using System.Threading;

namespace TadolaExamLauncher
{
    internal static class Program
    {


        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            // jalankan guardian di background thread
            Thread guardian = new Thread(GuardianLoop);
            guardian.IsBackground = true;
            guardian.Start();


            KillExplorer();
            //// loop guardian
            Application.Run(new Form1());
            
        }

        static void GuardianLoop()
        {

            KillExplorer();
            while (true)
            {
                Debug.WriteLine("Guardian running...");
                KillTaskManager();
                Thread.Sleep(2000);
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
    }

   

}