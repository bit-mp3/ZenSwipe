using System;
using System.IO;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using Microsoft.Win32;
using System.Threading;

class Pad : Form {
    [DllImport("user32.dll")] static extern bool RegisterHotKey(IntPtr window,int id,uint modifiers,uint key);
    [DllImport("user32.dll")] static extern bool UnregisterHotKey(IntPtr window,int id);
    const string Run = @"Software\Microsoft\Windows\CurrentVersion\Run";
    static readonly string FileName = Path.Combine(Application.StartupPath,"digits.txt");
    static EventWaitHandle reopen;
    readonly NotifyIcon tray = new NotifyIcon();
    readonly Button[] buttons = new Button[10];
    readonly string[] targets = new string[10];
    readonly bool[] bound = new bool[10];
    readonly ToolStripMenuItem pause = new ToolStripMenuItem("Пауза");
    readonly CheckBox auto = new CheckBox();
    bool quitting, paused;
    bool Any { get { return targets.Any(x=>!String.IsNullOrEmpty(x)); } }

    static bool Valid(string path) {
        return !String.IsNullOrEmpty(path) && Path.IsPathRooted(path) && !path.StartsWith(@"\\")
            && path.EndsWith(".exe",StringComparison.OrdinalIgnoreCase)
            && !String.Equals(path,Application.ExecutablePath,StringComparison.OrdinalIgnoreCase) && File.Exists(path);
    }
    static bool Bind(IntPtr h,int i) { return RegisterHotKey(h,100+i,0x4000,(uint)(96+i)); }
    void RefreshKeys() {
        check.Stop();
        Array.Clear(down,0,10);
        for(int i=0;i<10;i++){
            if(bound[i]) UnregisterHotKey(Handle,100+i);
            bound[i]=false;
            string path=targets[i];
            string label="Выбрать приложение…";
            if(!String.IsNullOrEmpty(path)){
                label=Path.GetFileName(path);
                if(!Valid(path)) label+=" — файл не найден";
                else if(paused) label+=" — пауза";
                else if(!(bound[i]=Bind(Handle,i))) label+=" — клавиша занята";
            }
            buttons[i].Text=label;
        }
        tray.Visible=Any;
        tray.Text=paused?"ZenSwipe • Пауза":"ZenSwipe • NumPad";
        pause.Text=paused?"Включить привязки":"Пауза";
    }
    void Save(){
        try {
            File.WriteAllLines(FileName,targets);
            using(var key=Registry.CurrentUser.CreateSubKey(Run)){
                if(Any && auto.Checked) key.SetValue("ZenSwipePad","\""+Application.ExecutablePath+"\" /tray");
                else key.DeleteValue("ZenSwipePad",false);
            }
        }catch(Exception ex){MessageBox.Show(ex.Message,"ZenSwipe");}
        RefreshKeys();
    }
    void Pick(int i){
        using(var dlg=new OpenFileDialog{Filter="Приложение (*.exe)|*.exe",Title="NumPad "+i}){
            if(dlg.ShowDialog(this)!=DialogResult.OK)return;
            if(!Valid(dlg.FileName)){MessageBox.Show("Выберите другое локальное приложение.");return;}
            targets[i]=dlg.FileName; Save();
        }
    }
    const int HoldMs=600;
    [DllImport("user32.dll")] static extern short GetAsyncKeyState(int vk);
    [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] static extern uint MapVirtualKey(uint code,uint type);
    [DllImport("user32.dll")] static extern void keybd_event(byte vk,byte scan,uint flags,UIntPtr extra);
    readonly System.Windows.Forms.Timer check=new System.Windows.Forms.Timer{Interval=15};
    readonly bool[] down=new bool[10], fired=new bool[10];
    readonly int[] since=new int[10];
    readonly IntPtr[] focus=new IntPtr[10];

    void Tap(int i){
        // Avoid recursively catching our own digit. Never type into a different window.
        if(focus[i]!=GetForegroundWindow() || !UnregisterHotKey(Handle,100+i))return;
        byte vk=(byte)(96+i), scan=(byte)MapVirtualKey(vk,0);
        try{
            keybd_event(vk,scan,0,UIntPtr.Zero);
            keybd_event(vk,scan,2,UIntPtr.Zero);
        }finally{bound[i]=Bind(Handle,i);}
    }
    void CheckKey(int i){
        if(!down[i])return;
        if(GetAsyncKeyState(96+i)>=0){
            down[i]=false;
            if(!fired[i])Tap(i);
        }else if(!fired[i] && unchecked(Environment.TickCount-since[i])>=HoldMs){
            fired[i]=true;
            string path=targets[i];
            try{
                if(!Valid(path)){RefreshKeys();Reveal();return;}
                Process.Start(new ProcessStartInfo(path){UseShellExecute=false,WorkingDirectory=Path.GetDirectoryName(path)});
            }catch(Exception ex){MessageBox.Show(ex.Message,"ZenSwipe");}
        }
    }
    protected override void WndProc(ref Message m){
        if(m.Msg==0x312){
            int i=m.WParam.ToInt32()-100;
            if(i>=0 && i<10 && bound[i] && ((m.LParam.ToInt64()>>16)&65535)==96+i){
                down[i]=true; fired[i]=false;
                since[i]=Environment.TickCount;
                focus[i]=GetForegroundWindow();
                CheckKey(i);
                if(down[i])check.Start();
            }
            return;
        }
        base.WndProc(ref m);
    }
    void Reveal(){Show();WindowState=FormWindowState.Normal;Activate();}
    Pad(){
        check.Tick+=(s,e)=>{
            for(int i=0;i<10;i++)CheckKey(i);
            if(!down.Any(x=>x))check.Stop();
        };
        Text="ZenSwipe   /   NumPad";
        Font=new Font("Segoe UI",10);
        AutoScaleMode=AutoScaleMode.Dpi;
        ClientSize=new Size(520,560); StartPosition=FormStartPosition.CenterScreen;
        FormBorderStyle=FormBorderStyle.FixedSingle; MaximizeBox=false;
        Controls.Add(new Label{Text="Назначенные цифры запускают приложения вместо ввода.\nПауза в трее возвращает обычный ввод на всех NumPad.",Left=18,Top=12,Width=490,Height=50});
        if(File.Exists(FileName)){
            var lines=File.ReadAllLines(FileName);
            Array.Copy(lines,targets,Math.Min(10,lines.Length));
        }
        for(int j=0;j<10;j++){
            int i=(j+1)%10,y=66+j*41;
            Controls.Add(new Label{Text="NumPad "+i,Left=18,Top=y+6,Width=86});
            var b=buttons[i]=new Button{Left=110,Top=y,Width=296,Height=35,AutoEllipsis=true,UseMnemonic=false};
            b.Click+=(s,e)=>Pick(i); Controls.Add(b);
            var clear=new Button{Text="Сброс",Left=414,Top=y,Width=88,Height=35};
            clear.Click+=(s,e)=>{targets[i]="";Save();}; Controls.Add(clear);
        }
        auto.SetBounds(18,482,486,28); auto.Text="Запускать при входе в Windows, если есть назначения";
        using(var key=Registry.CurrentUser.OpenSubKey(Run)) auto.Checked=!Any || (key!=null && key.GetValue("ZenSwipePad")!=null);
        auto.CheckedChanged+=(s,e)=>Save(); Controls.Add(auto);
        Controls.Add(new Label{Left=18,Top=518,Width=490,Height=34,Text="Сохраняется сразу. Закройте окно, чтобы продолжить."});
        tray.Icon=SystemIcons.Application;
        tray.DoubleClick+=(s,e)=>Reveal();
        var menu=new ContextMenuStrip();
        menu.Items.Add("Настроить NumPad",null,(s,e)=>Reveal());
        pause.Click+=(s,e)=>{paused=!paused;RefreshKeys();};menu.Items.Add(pause);
        menu.Items.Add("Выход",null,(s,e)=>{quitting=true;Close();});
        tray.ContextMenuStrip=menu;
        FormClosing+=(s,e)=>{if(!quitting && Any && e.CloseReason==CloseReason.UserClosing){e.Cancel=true;Hide();}};
        FormClosed+=(s,e)=>{check.Dispose();tray.Dispose();Application.ExitThread();};
        RefreshKeys();
    }
    [STAThread] static int Main(string[] args){
        Application.EnableVisualStyles();
        if(args.Contains("/test")){
            using(var f=new Form()){
                for(int i=0;i<10;i++)if(!Bind(f.Handle,i))return 10+i;
                for(int i=0;i<10;i++)if(!UnregisterHotKey(f.Handle,100+i))return 20+i;
            }
            return 0;
        }
        bool first;
        using(var mutex=new Mutex(true,@"Local\ZenSwipePadSingle",out first))
        using(reopen=new EventWaitHandle(false,EventResetMode.AutoReset,@"Local\ZenSwipePadOpen")){
            if(!first){if(!args.Contains("/tray"))reopen.Set();return 0;}
            using(var form=new Pad()){
                if(!args.Contains("/tray"))form.Show();
                else if(!form.Any)return 0;
                using(var timer=new System.Windows.Forms.Timer{Interval=500}){
                    timer.Tick+=(s,e)=>{if(reopen.WaitOne(0))form.Reveal();};
                    timer.Start();Application.Run();
                }
            }
        }
        return 0;
    }
}

