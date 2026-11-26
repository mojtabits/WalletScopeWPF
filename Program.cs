using System;
using System.Windows;
using WalletScope.UI;

namespace WalletScope
{
    public static class Program
    {
        [STAThread]
        public static int Main(string[] args)
        {
            bool demoMode = false;
            string captureDir = null;

            if (args != null)
            {
                for (int i = 0; i < args.Length; i++)
                {
                    if (string.Equals(args[i], "--demo", StringComparison.OrdinalIgnoreCase))
                    {
                        demoMode = true;
                    }
                    else if (string.Equals(args[i], "--capture", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length)
                    {
                        captureDir = args[++i];
                    }
                }
            }

            if (!string.IsNullOrWhiteSpace(captureDir))
            {
                try
                {
                    Application headlessApp = new Application();
                    MainWindow win = new MainWindow(true, captureDir);
                    win.RunHeadlessVerificationAndCapture(captureDir);
                    return 0;
                }
                catch (Exception ex)
                {
                    System.IO.File.WriteAllText(
                        System.IO.Path.Combine(captureDir, "capture_error.txt"),
                        ex.ToString());
                    return 1;
                }
            }

            Application app = new Application();
            MainWindow mainWindow = new MainWindow(demoMode, null);
            return app.Run(mainWindow);
        }
    }
}
