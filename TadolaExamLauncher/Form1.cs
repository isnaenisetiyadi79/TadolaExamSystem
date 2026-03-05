using System.Diagnostics;
using System.IO;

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

        private void Form1_Load(object sender, EventArgs e)
        {
            StartExam();
        }

        void StartExam()
        {
            try
            {
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;

                string browserPath = Path.GetFullPath(
                    Path.Combine(baseDir,
                    @"..\..\..\..\TadolaExamBrowser\bin\Debug\net10.0-windows\TadolaExamBrowser.exe"));

                if (!File.Exists(browserPath))
                {
                    MessageBox.Show("Browser tidak ditemukan di:\n" + browserPath);
                    return;
                }

                Process.Start(browserPath);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            Application.Exit();
        }

        private void watchdogTimer_Tick(object sender, EventArgs e)
        {
            KillForbiddenApps();

            if (examProcess == null || examProcess.HasExited)
            {
                StartExam();
            }
        }
        void KillForbiddenApps()
        {
            string[] blocked =
            {
        "Taskmgr",
        "cmd",
        "powershell",
        "regedit"
    };

            foreach (string name in blocked)
            {
                foreach (Process p in Process.GetProcessesByName(name))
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
}