using Microsoft.Web.WebView2.Core;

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

            hook = new KeyboardHook();
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            // Pastikan WebView2 sudah siap menggunakan await
            await webView21.EnsureCoreWebView2Async();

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
            if (!allowExit)
            {
                e.Cancel = true;

                // Turunkan TopMost sementara
                this.TopMost = false;

                string pass =
                    Microsoft.VisualBasic.Interaction.InputBox(
                        "Masukkan Password Admin",
                        "Keluar Exam Browser",
                        ""
                    );

                // Aktifkan kembali TopMost
                this.TopMost = true;

                if (pass == "admin123")
                {
                    allowExit = true;
                    hook.Unhook();
                    Application.Exit();
                }
            }

            base.OnFormClosing(e);
        }
    }
}