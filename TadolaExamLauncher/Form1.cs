using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;

namespace TadolaExamLauncher
{
    public partial class Form1 : Form
    {

        Process examProcess;

        public Form1()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Minimized;
            this.ShowInTaskbar = false;
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            StartExam();
            await Task.Delay(5000); // tunggu browser start
            Program.EnableExamShell();   // aktifkan exam shell
            this.watchdogTimer.Start();
        }

        void StartExam()
        {
            try
            {
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;

                //INI UNTUK DEBUG VISUAL STUDIO
                //string browserPath = Path.GetFullPath(
                //    Path.Combine(baseDir,
                //    @"..\..\..\..\TadolaExamBrowser\bin\Debug\net10.0-windows\TadolaExamBrowser.exe"));

                //INI UNTUK RELEASE
                string browserPath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                 "Browser",
                 "TadolaExamBrowser.exe"
                );
                //MessageBox.Show(browserPath);
                if (!File.Exists(browserPath))
                {
                    MessageBox.Show("Browser tidak ditemukan di:\n" + browserPath);
                    return;
                }

                //Process.Start(browserPath);
                //examProcess = Process.Start(browserPath);
                examProcess = Process.Start(new ProcessStartInfo
                {
                    FileName = browserPath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            //Application.Exit();
        }

        private void watchdogTimer_Tick(object sender, EventArgs e)
        {

            KillForbiddenApps();
            Program.EnableExamShell();
            if (examProcess == null || examProcess.HasExited)
            {
                StartExam();
            }
        }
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
                            //name == "explorer" ||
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
    }
}