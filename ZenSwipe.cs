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
        using (var picker = new AppPicker(L.T("Свайп  /  Приложение"))) {
            if (picker.ShowDialog() != DialogResult.OK) return;
            if (!Valid(picker.FileName)) throw new Exception(L.T("Выберите другой локальный EXE."));
            DialogResult mode;
            using(var box=new Form()){
                Theme.Init(box,"ZenSwipe",460,176);
                Theme.Label(box,L.T("Повторный свайп"),18,14,420,35,14,true);
                Theme.Label(box,L.T("Закрытие окна может завершить приложение."),18,53,425,40,10);
                Theme.Button(box,L.T("Отмена"),18,112,128,41,(s,e)=>box.DialogResult=DialogResult.Cancel);
                Theme.Button(box,L.T("Закрыть"),166,112,128,41,(s,e)=>box.DialogResult=DialogResult.Yes);
                Theme.Button(box,L.T("Свернуть"),314,112,128,41,(s,e)=>box.DialogResult=DialogResult.No).Active=true;
                mode=box.ShowDialog();
            }
            if (mode == DialogResult.Cancel) return;
            File.WriteAllLines(Config, new[] {picker.FileName, mode == DialogResult.Yes ? "close" : "minimize"});
        }
    }

    static void Toggle() {
        if(File.Exists(Path.Combine(Application.StartupPath,"stock.txt"))){
            Process.Start(new ProcessStartInfo(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows),"explorer.exe"), @"shell:AppsFolder\Microsoft.WindowsCalculator_8wekyb3d8bbwe!App"){UseShellExecute=false});
            return;
        }
        var lines = File.ReadAllLines(Config);
        if (lines.Length != 2 || !Valid(lines[0])) throw new Exception(L.T("Выберите приложение для свайпа в ZenSwipe."));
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
