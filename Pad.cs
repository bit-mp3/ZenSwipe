using System;
using System.IO;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using Microsoft.Win32;
using System.Threading;

partial class Pad : Form {
    [DllImport("user32.dll")] static extern bool RegisterHotKey(IntPtr window,int id,uint modifiers,uint key);
    [DllImport("user32.dll")] static extern bool UnregisterHotKey(IntPtr window,int id);
    const string Run = @"Software\Microsoft\Windows\CurrentVersion\Run";
    static readonly string FileName = Path.Combine(Application.StartupPath,"digits.txt");
    static EventWaitHandle reopen;
    readonly NotifyIcon tray = new NotifyIcon();
    readonly Button[] buttons = new Button[10];
    readonly string[] targets = new string[10];
    readonly bool[] bound = new bool[10];
    readonly ToolStripMenuItem pause = new ToolStripMenuItem(L.T("Пауза"));
    readonly CheckBox auto = new CheckBox();
    bool quitting, paused;
    bool Any { get { return !stock && (custom || targets.Any(x=>!String.IsNullOrEmpty(x))); } }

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
            string label=L.T("Свободно");
            if(!String.IsNullOrEmpty(path)){
                label=Path.GetFileNameWithoutExtension(path);
                if(!Valid(path)) label+=L.T(" — файл не найден");
                else if(paused || stock) label+=L.T(" — пауза");
                else if(!(bound[i]=Bind(Handle,i))) label+=L.T(" — клавиша занята");
            }
            ((Tile)buttons[i]).SetApp(Valid(path)?path:null);
            buttons[i].Text=label.Split(new[]{" — "},StringSplitOptions.None)[0];
            status[i]=label.Contains(" — ")?label.Substring(label.LastIndexOf(" — ")+3):"";
        }
        Display();tray.Visible=Any;
        tray.Text=paused?L.T("ZenSwipe • Пауза"):"ZenSwipe • NumPad";
        pause.Text=paused?L.T("Включить привязки"):L.T("Пауза");
    }
    void Save(){
        try {
            File.WriteAllLines(FileName,targets);
            if(stock){RefreshKeys();return;}
            using(var key=Registry.CurrentUser.CreateSubKey(Run)){
                if(!stock && Any && auto.Checked) key.SetValue("ZenSwipePad","\""+Application.ExecutablePath+"\" /tray");
                else key.DeleteValue("ZenSwipePad",false);
            }
        }catch(Exception ex){MessageBox.Show(ex.Message,"ZenSwipe");}
        RefreshKeys();
    }
    void Pick(int i){
        using(var dlg=new AppPicker("NumPad "+i+L.T("  /  Приложение"))){
            if(dlg.ShowDialog(this)!=DialogResult.OK)return;
            if(!Valid(dlg.FileName)){MessageBox.Show(L.T("Выберите другое локальное приложение."));return;}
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
        if(m.Msg==255 && !stock)Receive(m.LParam);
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
    readonly string[] status=new string[10];
    int selected=1;
    Label title,appLabel,swipeLabel,swipeNote,digitNote;
    Tile pauseButton;
    void Display(){
        if(title==null)return;
        for(int i=0;i<10;i++){
            ((Tile)buttons[i]).Active=i==selected;buttons[i].Invalidate();
            buttons[i].AccessibleName="NumPad "+i+" "+buttons[i].Text;
        }
        title.Text="NumPad "+selected+L.T("   ·   удержание 0,6 с");
        appLabel.Text=String.IsNullOrEmpty(targets[selected])?L.T("Не назначено"):buttons[selected].Text;
        digitNote.Text=String.IsNullOrEmpty(status[selected])?L.T("Короткое нажатие вводит цифру"):status[selected];
        foreach(Control item in Controls)if(item is Block)item.Enabled=!stock;
        restore.Text=L.T(stock?"Вернуть ZenSwipe":"Вернуть режим ASUS");
        pauseButton.Enabled=pause.Enabled=independent.Enabled=auto.Enabled=!stock;
        swipeNote.Text=L.T(stock?"Штатный жест ASUS":"Повторный свайп скрывает окно");
        pauseButton.Text=paused?L.T("Возобновить"):L.T("Пауза");
        var file=Path.Combine(Application.StartupPath,"target.txt");
        swipeLabel.Text=stock?L.T("Калькулятор"):File.Exists(file)?Path.GetFileNameWithoutExtension(File.ReadLines(file).FirstOrDefault()??""):L.T("Не настроен");
    }
    class Block:Panel {
        public Block(){BackColor=Theme.Card;DoubleBuffered=true;}
        protected override void OnSizeChanged(EventArgs e){
            base.OnSizeChanged(e);
            if(Width<40||Height<40)return;
            using(var path=new System.Drawing.Drawing2D.GraphicsPath()){
                int d=16;
                path.AddArc(0,0,d,d,180,90);path.AddArc(Width-d,0,d,d,270,90);
                path.AddArc(Width-d,Height-d,d,d,0,90);path.AddArc(0,Height-d,d,d,90,90);path.CloseFigure();
                Region=new Region(path);
            }
        }
    }
    Block Card(int y,string heading,string note,out Label name){
        var block=new Block();block.SetBounds(416,y,344,188);Controls.Add(block);
        Theme.Label(block,heading,18,14,304,24,10,true).ForeColor=Theme.Mint;
        name=Theme.Label(block,"",17,44,306,40,17,true);
        Theme.Label(block,note,18,85,308,24,10);
        return block;
    }
    void PanelUI(){
        Theme.Init(this,"ZenSwipe",792,556);
        var logo=new PictureBox{Image=Icon.ToBitmap(),SizeMode=PictureBoxSizeMode.Zoom};
        logo.SetBounds(32,27,38,38);Controls.Add(logo);
        Theme.Label(this,"ZenSwipe",78,23,160,44,17,true);
        pauseButton=Theme.Button(this,L.T("Пауза"),626,26,134,40,(s,e)=>pause.PerformClick());
        int[] order={7,8,9,4,5,6,1,2,3,0};
        for(int j=0;j<10;j++){
            int i=order[j];
            var b=Theme.Button(this,"",32+j%3*124,92+j/3*100,i==0?360:112,88,(s,e)=>{selected=i;Display();});
            b.Digit=i.ToString();buttons[i]=b;
            b.KeyDown+=(s,e)=>{if(!stock && e.KeyCode==Keys.Delete){targets[i]="";Save();}};
        }
        var digit=Card(92,"",L.T("Короткое нажатие вводит цифру"),out appLabel);
        title=(Label)digit.Controls[0];digitNote=(Label)digit.Controls[2];
        Theme.Button(digit,L.T("Выбрать"),20,126,146,42,(s,e)=>Pick(selected)).Active=true;
        Theme.Button(digit,L.T("Сбросить"),178,126,146,42,(s,e)=>{targets[selected]="";Save();});
        var swipe=Card(292,L.T("Свайп из верхнего левого угла"),L.T("Повторный свайп скрывает окно"),out swipeLabel);
        swipeNote=(Label)swipe.Controls[2];
        Theme.Button(swipe,L.T("Изменить"),20,126,146,42,(s,e)=>{
            var proc=Process.Start(Path.Combine(Application.StartupPath,"ZenSwipe.exe"),"/configure");
            proc.SynchronizingObject=this;proc.Exited+=(a,b)=>Display();proc.EnableRaisingEvents=true;
        });
        Theme.Button(swipe,L.T("Параметры"),178,126,146,42,(s,e)=>{
            string name=Registry.GetValue(@"HKEY_CURRENT_USER\Software\RegisteredApplications","ZenSwipe",null)!=null?"ZenSwipe":"ZenSwipe%20Telegram";
            Process.Start("ms-settings:defaultapps?registeredAppUser="+name);
        });
        auto.SetBounds(34,501,726,32);auto.Text=L.T("  Запускать при входе в Windows для свайпа и назначенных цифр");
        auto.ForeColor=Theme.Sub;
    }
    Pad(){
        check.Tick+=(s,e)=>{
            for(int i=0;i<10;i++)CheckKey(i);
            if(!down.Any(x=>x))check.Stop();
        };
        PanelUI();
        if(File.Exists(FileName)){
            var lines=File.ReadAllLines(FileName);
            Array.Copy(lines,targets,Math.Min(10,lines.Length));
        }
        InitSwipe();
        using(var key=Registry.CurrentUser.OpenSubKey(Run)) auto.Checked=(!stock && !Any) || (key!=null && key.GetValue("ZenSwipePad")!=null);
        auto.CheckedChanged+=(s,e)=>Save(); Controls.Add(auto);
        tray.Icon=Icon;
        tray.DoubleClick+=(s,e)=>Reveal();
        var menu=new ContextMenuStrip();
        menu.Items.Add(L.T("Настроить NumPad"),null,(s,e)=>Reveal());
        pause.Click+=(s,e)=>{paused=!paused;RefreshKeys();};menu.Items.Add(pause);
        menu.Items.Add(L.T("Выход"),null,(s,e)=>{quitting=true;Close();});
        tray.ContextMenuStrip=menu;
        L.Selector(this,466,26,()=>{
            menu.Items[0].Text=L.T("Настроить NumPad");
            menu.Items[2].Text=L.T("Выход");
            RefreshKeys();
        });
        FormClosing+=(s,e)=>{if(!quitting && Any && e.CloseReason==CloseReason.UserClosing){e.Cancel=true;Hide();}};
        FormClosed+=(s,e)=>{Listen(false);check.Dispose();tray.Dispose();Application.ExitThread();};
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
