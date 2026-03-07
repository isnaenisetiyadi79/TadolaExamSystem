using Microsoft.Web.WebView2.Core;
using Microsoft.Win32;
using System.Diagnostics;

namespace TadolaExamBrowser
{
    public partial class Form1 : Form
    {
        bool allowExit = false;
        KeyboardHook hook;
        public Form1()
        {
            InitializeComponent();

            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;
            this.TopMost = true;
            this.KeyPreview = true;
            hook = new KeyboardHook();
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            // Pastikan WebView2 sudah siap menggunakan await
            string userDataFolder =
 Path.Combine(
     Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
     "TadolaExamBrowser"
 );

            var env = await CoreWebView2Environment.CreateAsync(
                null,
                userDataFolder
            );

            await webView21.EnsureCoreWebView2Async(env);

            webView21.Dock = DockStyle.Fill;

            webView21.Source =
                new Uri("https://cbt.smkn1mepanga.sch.id");

            // Nonaktifkan DevTools dan Context Menu
            webView21.CoreWebView2.Settings.AreDevToolsEnabled = false;
            webView21.CoreWebView2.Settings.AreDefaultContextMenusEnabled = false;

            // Tangani NewWindowRequested agar Ctrl+Click / Shift+Click diblok
            webView21.CoreWebView2.NewWindowRequested += CoreWebView2_NewWindowRequested;
        }
        private void CoreWebView2_NewWindowRequested(object sender, CoreWebView2NewWindowRequestedEventArgs e)
        {
            // Batalkan semua permintaan membuka jendela baru
            e.Handled = true;
        }
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            //if (!allowExit)
            //{
            //    e.Cancel = true;

            //    // Turunkan TopMost sementara
            //    this.TopMost = false;

            //    string pass =
            //        Microsoft.VisualBasic.Interaction.InputBox(
            //            "Masukkan Password Admin",
            //            "Keluar Exam Browser",
            //            ""
            //        );

            //    // Aktifkan kembali TopMost
            //    this.TopMost = true;

            //    if (pass == "jecky2011")
            //    {
            //        allowExit = true;
            //        hook.Unhook();

            //        AdminExit();
            //    }
            //}
            //base.OnFormClosing(e);

            if (!allowExit)
            {
                e.Cancel = true;
                AttemptExit();
            }

            base.OnFormClosing(e);
        }
        //void AdminExit()
        //{
        //    try
        //    {
        //        // 1 restore shell registry
        //        RegistryKey key = Registry.LocalMachine.OpenSubKey(
        //            @"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Winlogon", true);

        //        if (key != null)
        //        {
        //            key.SetValue("Shell", "explorer.exe");
        //            key.Close();
        //        }
        //        // kembalikan desktop
        //        Process.Start("explorer.exe");

        //        // matikan launcher supaya tidak membunuh explorer lagi
        //        foreach (var p in Process.GetProcessesByName("TadolaExamLauncher"))
        //        {
        //            try { p.Kill(); } catch { }
        //        }

        //        Application.Exit();
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show(ex.Message);
        //    }
        //}
        void AdminExit()
        {
            try
            {
                // 1️⃣ Restore shell registry
                RegistryKey key = Registry.LocalMachine.OpenSubKey(
                    @"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Winlogon", true);

                if (key != null)
                {
                    string currentShell = key.GetValue("Shell")?.ToString();

                    if (currentShell != "explorer.exe")
                    {
                        key.SetValue("Shell", "explorer.exe");
                    }

                    key.Close();
                }

                // 2️⃣ Jalankan kembali desktop
                Process.Start("explorer.exe");

                // 3️⃣ Matikan launcher supaya tidak membunuh explorer lagi
                foreach (var p in Process.GetProcessesByName("TadolaExamLauncher"))
                {
                    try { p.Kill(); } catch { }
                }

                // 4️⃣ Keluar dari browser
                Application.Exit();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            // Kombinasi tombol rahasia untuk keluar
            if (keyData == (Keys.Control | Keys.Alt | Keys.C))
            {
                AttemptExit();
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }
        public void AttemptExit()
        {
            // Turunkan TopMost agar InputBox muncul
            this.TopMost = false;

            string pass =
                Microsoft.VisualBasic.Interaction.InputBox(
                    "Masukkan Password Admin",
                    "Keluar Exam Browser",
                    ""
                );

            // Aktifkan kembali TopMost
            this.TopMost = true;

            if (pass == "jecky2011")
            {
                allowExit = true;

                // matikan keyboard hook
                hook.Unhook();

                AdminExit();
            }
        }
    }
}