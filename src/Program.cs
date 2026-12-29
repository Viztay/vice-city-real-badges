using System;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using System.Drawing;

[assembly: AssemblyTitle("Vice City Real Badges 2.6 Stable - Multi-Port Edition")]
[assembly: AssemblyDescription("Vehicle textures, VISE names and offline Studio project builder")]
[assembly: AssemblyCompany("Viztay")]
[assembly: AssemblyProduct("Vice City Real Badges")]
[assembly: AssemblyVersion("2.6.0.0")]
[assembly: AssemblyFileVersion("2.6.0.5")]

namespace Viztay {
    internal static class Program {
        [STAThread]
        public static int Main(string[] args) {
            bool check = args.Length == 1 && args[0].Equals("--check", StringComparison.OrdinalIgnoreCase);
            if (args.Length != 0 && !check) return 2;
            try {
                string data = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
                if (!Directory.Exists(data))
                    throw new IOException("Extract the entire ZIP into its own folder. Keep the Data folder next to Vice City Real Badges.exe.");
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
                if (check) BadgeSetup.CheckAssets(data);
                using (var window = new SetupWindow(data,!check)) {
                    // The package self-test follows the normal startup path and never installs a mod.
                    bool shown = false;
                    if (check) {
                        window.StartPosition = FormStartPosition.Manual;
                        window.Location = new Point(-16000, -16000);
                        window.ShowInTaskbar = false;
                        window.Opacity = 0;
                        window.Shown += delegate {
                            shown = window.IsHandleCreated && window.Visible && window.Controls.Count > 0;
                            window.BeginInvoke(new MethodInvoker(window.Close));
                        };
                    }
                    Application.Run(window);
                    return check && !shown ? 3 : 0;
                }
            } catch (Exception ex) {
                if (!check) MessageBox.Show(ex.GetBaseException().Message, "Vice City Real Badges 2.6 Stable - Multi-Port Edition",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 1;
            }
        }
    }
}
