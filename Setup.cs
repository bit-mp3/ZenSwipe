using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using Microsoft.Win32;

class Setup:Form {
    static readonly string Dir=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"ZenSwipe");
    static readonly string[] Files={"ZenSwipe.exe","ZenSwipePad.exe","Remove.cmd"};
    static void Extract(string folder){
        Directory.CreateDirectory(folder);
        foreach(string name in Files)using(var input=Assembly.GetExecutingAssembly().GetManifestResourceStream(name))
        using(var output=File.Create(Path.Combine(folder,name)))input.CopyTo(output);
    }
    static void Put(string key,string name,string value){
        using(var k=Registry.CurrentUser.CreateSubKey(@"Software\"+key))k.SetValue(name,value);
    }
    static void Install(){
        string main=Path.Combine(Dir,"ZenSwipePad.exe"),swipe=Path.Combine(Dir,"ZenSwipe.exe");
        foreach(var p in Process.GetProcessesByName("ZenSwipePad"))
            if(p.SessionId==Process.GetCurrentProcess().SessionId && String.Equals(p.MainModule.FileName,main,StringComparison.OrdinalIgnoreCase))
                throw new Exception(L.T("Закройте ZenSwipe через «Выход» в трее или закройте окно без назначений. Повторите установку."));
        Extract(Dir);
        Put(@"ZenSwipe\Capabilities","ApplicationName","ZenSwipe");
        Put(@"ZenSwipe\Capabilities","ApplicationDescription","ZenSwipe • NumPad");
        Put(@"ZenSwipe\Capabilities\URLAssociations","calculator","ZenSwipe.App");
        Put(@"Classes\ZenSwipe.App",null,"ZenSwipe");
        Put(@"Classes\ZenSwipe.App","URL Protocol","");
        Put(@"Classes\ZenSwipe.App\shell\open\command",null,"\""+swipe+"\"");
        Put("RegisteredApplications","ZenSwipe",@"Software\ZenSwipe\Capabilities");
        dynamic shell=Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));
        dynamic link=shell.CreateShortcut(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Programs),"ZenSwipe.lnk"));
        link.TargetPath=main;link.WorkingDirectory=Dir;link.Save();
        Process.Start(main);
    }
    Setup(){
        Theme.Init(this,L.T("Установка ZenSwipe"),494,295);
        Theme.Label(this,L.T("Установка для Windows"),26,20,265,25,9).ForeColor=Theme.Mint;
        Theme.Label(this,"ZenSwipe",23,45,280,52,24,true);
        Theme.Label(this,L.T("Назначьте приложения на удержание цифр и свайп.\nТекущие настройки сохранятся."),26,104,447,58,10);
        Theme.Label(this,L.T("Для текущего пользователя  •  Ярлык в меню «Пуск»"),26,171,455,33,9);
        Theme.Button(this,L.T("Отмена"),26,224,126,45,(s,e)=>Close());
        Theme.Button(this,File.Exists(Path.Combine(Dir,"ZenSwipePad.exe"))?L.T("Обновить и открыть"):L.T("Установить и открыть"),172,224,295,45,(s,e)=>{
            try{Install();Close();}catch(Exception ex){MessageBox.Show(this,ex.Message,"ZenSwipe");}
        }).Active=true;
        L.Selector(this,319,18,null);
    }
    [STAThread] static void Main(string[] args){
        Application.EnableVisualStyles();

        if(args.Length==1 && args[0]=="/install"){Install();return;}
        Application.Run(new Setup());
    }
}
