using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Win32;

class AppPicker:Form {
    readonly TextBox search=new TextBox();
    readonly ListBox list=new ListBox();
    readonly Dictionary<string,string> apps=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
    readonly Dictionary<string,Icon> icons=new Dictionary<string,Icon>(StringComparer.OrdinalIgnoreCase);
    readonly HashSet<string> priority=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
    readonly Label location;
    public string FileName {get;private set;}
    static bool SafePath(string p){
        if(String.IsNullOrWhiteSpace(p) || p.Length<4 || p[1]!=':' || p[2]!='\\' || !p.EndsWith(".exe",StringComparison.OrdinalIgnoreCase))return false;
        var name=Path.GetFileNameWithoutExtension(p).ToLowerInvariant();
        return !name.StartsWith("zenswipe") && !name.StartsWith("unins") && !name.Contains("uninstall")
            && !name.Contains("setup") && !name.Contains("updater") && name!="update" &&
            !p.ToLowerInvariant().Contains(@"\windowsapps\") && File.Exists(p);
    }
    void Add(string path,string name,bool pin){
        if(!SafePath(path))return;
        string exe=Path.GetFileNameWithoutExtension(path).ToLowerInvariant();
        if(new[]{"textinputhost","searchhost","shellexperiencehost","runtimebroker","startmenuexperiencehost","applicationframehost","systemsettings","powershell","cmd","conhost","msedgewebview2","dllhost","rundll32","explorer","wscript","cscript","msiexec","taskhostw","schtasks","mshta","regedit"}.Contains(exe))return;
        if(!apps.ContainsKey(path) || !String.IsNullOrWhiteSpace(name))apps[path]=String.IsNullOrWhiteSpace(name)?Path.GetFileNameWithoutExtension(path):name;
        if(pin)priority.Add(path);
    }
    void Links(string folder,dynamic shell,int depth){
        if(depth>6)return;
        try{
            foreach(var file in Directory.GetFiles(folder,"*.lnk")){
                try{
                    dynamic link=shell.CreateShortcut(file);
                    if(String.IsNullOrWhiteSpace((string)link.Arguments))Add((string)link.TargetPath,Path.GetFileNameWithoutExtension(file),false);
                }catch(Exception){}
            }
            foreach(var dir in Directory.GetDirectories(folder))
                if((File.GetAttributes(dir)&FileAttributes.ReparsePoint)==0)Links(dir,shell,depth+1);
        }catch(Exception){}
    }
    void LoadApps(){
        foreach(string file in new[]{"target.txt","digits.txt"}){
            string path=Path.Combine(Application.StartupPath,file);
            if(File.Exists(path))foreach(var line in File.ReadAllLines(path))Add(line,null,true);
        }
        foreach(var proc in Process.GetProcesses())using(proc){
            try{if(proc.MainWindowHandle!=IntPtr.Zero && proc.SessionId==Process.GetCurrentProcess().SessionId)Add(proc.MainModule.FileName,null,true);}catch(Exception){}
        }
        try{
            var shell=Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));
            Links(Environment.GetFolderPath(Environment.SpecialFolder.Programs),shell,0);
            Links(Environment.GetFolderPath(Environment.SpecialFolder.CommonPrograms),shell,0);
        }catch(Exception){}
        foreach(var root in new[]{Registry.CurrentUser,Registry.LocalMachine}){
            try{using(var key=root.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\App Paths")){
                if(key!=null)foreach(string name in key.GetSubKeyNames())
                    using(var entry=key.OpenSubKey(name)){
                        string path=entry==null?null:entry.GetValue("") as string;
                        if(path!=null && !path.StartsWith(Environment.GetFolderPath(Environment.SpecialFolder.Windows)+"\\",StringComparison.OrdinalIgnoreCase))
                            Add(path.Trim('"'),null,false);
                    }
            }}catch(Exception){}
        }
        Filter();
    }
    void Filter(){
        string q=search.Text.Trim();
        list.BeginUpdate();list.Items.Clear();
        foreach(var path in apps.Keys.Where(p=>(apps[p]+" "+Path.GetFileName(p)).IndexOf(q,StringComparison.CurrentCultureIgnoreCase)>=0)
            .OrderByDescending(p=>priority.Contains(p)).ThenBy(p=>apps[p]))list.Items.Add(path);
        if(list.Items.Count>0)list.SelectedIndex=0;
        else location.Text=L.T("Нет совпадений. Выберите файл вручную.");
        list.EndUpdate();
    }
    void Choose(string path){
        if(!SafePath(path)){MessageBox.Show(L.T("Выберите локальный .exe приложения."));return;}
        FileName=path;DialogResult=DialogResult.OK;
    }
    public AppPicker(string caption){
        Theme.Init(this,"ZenSwipe • "+caption,496,508);
        Theme.Label(this,caption,22,12,455,40,16,true);
        Theme.Label(this,L.T("Поиск по названию"),24,54,450,23,9);
        search.SetBounds(24,82,448,30);search.Font=new Font("Segoe UI",12); search.BackColor=Theme.Card;search.ForeColor=Theme.Ink;
        search.BorderStyle=BorderStyle.FixedSingle;Controls.Add(search);
        list.SetBounds(24,124,448,264);list.IntegralHeight=false;
        list.DrawMode=DrawMode.OwnerDrawFixed;list.ItemHeight=44;list.BackColor=Theme.Card;list.ForeColor=Theme.Ink;list.BorderStyle=BorderStyle.None;
        list.DrawItem+=(s,e)=>{
            if(e.Index<0 || e.Index>=list.Items.Count)return;
            string path=(string)list.Items[e.Index];
            bool selected=(e.State&DrawItemState.Selected)!=0;
            using(var brush=new SolidBrush(selected?Theme.Line:Theme.Card))e.Graphics.FillRectangle(brush,e.Bounds);
            if(!icons.ContainsKey(path)){try{icons[path]=Icon.ExtractAssociatedIcon(path);}catch(Exception){icons[path]=null;}}
            if(icons[path]!=null)e.Graphics.DrawIcon(icons[path],new Rectangle(12,e.Bounds.Y+10,24,24));
            TextRenderer.DrawText(e.Graphics,apps[path],Font,new Rectangle(47,e.Bounds.Y,365,44),selected?Theme.Mint:Theme.Ink,
                TextFormatFlags.NoPrefix|TextFormatFlags.VerticalCenter|TextFormatFlags.EndEllipsis|TextFormatFlags.SingleLine);
            e.DrawFocusRectangle();
        };
        Controls.Add(list);
        location=Theme.Label(this,L.T("Поиск приложений…"),24,390,448,47,9);
        list.SelectedIndexChanged+=(s,e)=>location.Text=list.SelectedItem as string??"";
        list.DoubleClick+=(s,e)=>{if(list.SelectedItem!=null)Choose((string)list.SelectedItem);};
        search.TextChanged+=(s,e)=>Filter();
        search.KeyDown+=(s,e)=>{if(e.KeyCode==Keys.Down){list.Focus();e.SuppressKeyPress=true;}};
        Theme.Button(this,L.T("Обзор…"),24,445,150,42,(s,e)=>{
            using(var dlg=new OpenFileDialog{Filter=L.T("Приложения")+" (*.exe)|*.exe"})
                if(dlg.ShowDialog(this)==DialogResult.OK)Choose(dlg.FileName);
        });
        var ok=Theme.Button(this,L.T("Выбрать"),190,445,282,42,(s,e)=>{if(list.SelectedItem!=null)Choose((string)list.SelectedItem);});
        ok.Active=true;AcceptButton=ok;KeyPreview=true;
        KeyDown+=(s,e)=>{if(e.KeyCode==Keys.Escape)Close();};
        Shown+=(s,e)=>{search.Focus();LoadApps();};
        FormClosed+=(s,e)=>{foreach(var icon in icons.Values)if(icon!=null)icon.Dispose();};
    }
}
