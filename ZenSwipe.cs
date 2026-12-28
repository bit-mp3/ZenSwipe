using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Runtime.InteropServices;
using System.Windows.Forms;

class ZenSwipe {
    [DllImport("user32.dll")] static extern bool IsIconic(IntPtr h);
    [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr h);
    [DllImport("user32.dll")] static extern bool ShowWindowAsync(IntPtr h, int command);
    [DllImport("user32.dll")] static extern bool SetForegroundWindow(IntPtr h);
    static readonly string Config = Path.Combine(Application.StartupPath, "target.txt");

    static bool Valid(string path) {
        return Path.IsPathRooted(path) && !path.StartsWith(@"\\") &&
            path.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) &&
            !String.Equals(path, Application.ExecutablePath, StringComparison.OrdinalIgnoreCase)
            && File.Exists(path);
    }

    static void Configure() {
        using (var picker = new OpenFileDialog {
            Title = "ZenSwipe - Select a trusted desktop app",
            Filter = "Windows applications (*.exe)|*.exe"
        }) {
            if (picker.ShowDialog() != DialogResult.OK) return;
            if (!Valid(picker.FileName)) throw new Exception("Choose a different local .exe.");
            var mode = MessageBox.Show("Close the window on the second swipe?\n\nYes: same as clicking X. The app may quit.\nNo: minimize instead (recommended).",
                "ZenSwipe", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (mode == DialogResult.Cancel) return;
            File.WriteAllLines(Config, new[] {picker.FileName, mode == DialogResult.Yes ? "close" : "minimize"});
        }
    }

    static void Toggle() {
        var lines = File.ReadAllLines(Config);
        if (lines.Length != 2 || !Valid(lines[0])) throw new Exception("Run Configure.cmd to choose a local application.");
        string exe = lines[0];
        int session = Process.GetCurrentProcess().SessionId;
        foreach (var p in Process.GetProcessesByName(Path.GetFileNameWithoutExtension(exe))) using (p) {
            try {
                if (p.SessionId != session || !String.Equals(p.MainModule.FileName, exe, StringComparison.OrdinalIgnoreCase)) continue;
                var h = p.MainWindowHandle;
                if (h == IntPtr.Zero || !IsWindowVisible(h)) continue;
                if (IsIconic(h)) {
                    ShowWindowAsync(h, 9);
                    SetForegroundWindow(h);
                } else if (lines[1] == "close") p.CloseMainWindow();
                else ShowWindowAsync(h, 6);
                return;
            } catch (InvalidOperationException) { continue; }
        }
        Process.Start(new ProcessStartInfo(exe) {UseShellExecute = false, WorkingDirectory = Path.GetDirectoryName(exe)});
    }

    [STAThread] static void Main(string[] args) {
        try {
            if (args.Length == 1 && args[0] == "/configure") { Configure(); return; }
            bool first;
            using (var guard = new Mutex(true, @"Local\ZenSwipeToggle", out first)) {
                if (!first) return;
                Toggle();
                Thread.Sleep(300);
            }
        } catch (Exception e) { MessageBox.Show(e.Message, "ZenSwipe"); }
    }
}
