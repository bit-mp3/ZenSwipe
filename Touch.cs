using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.IO;
using System.Diagnostics;
using Microsoft.Win32;
using System.Text;

partial class Pad {
    const string AsusKey=@"SYSTEM\CurrentControlSet\Services\AsusNumpadPTP\Parameters\APSettingParameters";
    static readonly string DeviceId=FindDevice();
    static string FindDevice(){
        const string model=@"HID\ASUF1415&COL02";
        using(var k=Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Enum\"+model)){
            if(k==null)return null;
            foreach(var id in k.GetSubKeyNames()){
                if(!System.Text.RegularExpressions.Regex.IsMatch(id,@"\A[0-9a-fA-F&]+\z"))continue;
                using(var instance=k.OpenSubKey(id))
                    if(instance!=null && String.Equals(instance.GetValue("Service") as string,"AsusNumpadPTP",StringComparison.OrdinalIgnoreCase))
                        return model+"\\"+id;
            }
        }
        return null;
    }
    static int NativeMode(){
        if(DeviceId==null)return -1;
        using(var k=Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Enum\"+DeviceId)){
            if(k==null || !String.Equals(k.GetValue("Service") as string,"AsusNumpadPTP",StringComparison.OrdinalIgnoreCase))return -1;
        }
        object flag=Registry.GetValue(@"HKEY_LOCAL_MACHINE\"+AsusKey,"COMMONFEATURE_00",null);
        return flag is int && ((int)flag==1 || (int)flag==0)?(int)flag:-1;
    }
    [StructLayout(LayoutKind.Sequential)]struct Device{public ushort page,usage;public uint flags;public IntPtr hwnd;}
    [DllImport("user32.dll")]static extern bool RegisterRawInputDevices(Device[] d,uint count,int size);
    [DllImport("user32.dll")]static extern uint GetRawInputData(IntPtr h,uint command,byte[] data,ref uint size,uint header);
    [DllImport("user32.dll",EntryPoint="GetRawInputDeviceInfoW")]static extern uint DeviceInfo(IntPtr h,uint command,byte[] data,ref uint size);
    [DllImport("hid.dll")]static extern int HidP_GetUsageValue(int t,ushort page,ushort link,ushort usage,out uint value,byte[] desc,byte[] report,int len);
    byte[] desc;
    readonly byte[] packet=new byte[8192],report=new byte[50];
    IntPtr source;
    bool tracking,armed,custom;
    int x0,y0,began,lastReport,lastLaunch=unchecked(Environment.TickCount-2000);
    readonly CheckBox independent=new CheckBox();
    bool Listen(bool on){
        if(custom==on)return true;
        var d=new Device{page=13,usage=5,flags=on?256u:1u,hwnd=on?Handle:IntPtr.Zero};
        if(!RegisterRawInputDevices(new[]{d},1,Marshal.SizeOf(d)))return false;
        custom=on;tracking=false;desc=null;source=IntPtr.Zero;return true;
    }
    int Value(ushort page,ushort link,ushort usage){
        uint v;return HidP_GetUsageValue(0,page,link,usage,out v,desc,report,50)==0x110000?(int)v:-1;
    }
    void Receive(IntPtr ptr){
        if(!custom||paused)return;
        uint header=(uint)(8+2*IntPtr.Size),size=(uint)packet.Length;
        uint got=GetRawInputData(ptr,0x10000003,packet,ref size,header);
        if(got>packet.Length||got<header+58||BitConverter.ToInt32(packet,(int)header)!=50||packet[header+8]!=4)return;
        IntPtr dev=IntPtr.Size==8?new IntPtr(BitConverter.ToInt64(packet,8)):new IntPtr(BitConverter.ToInt32(packet,8));
        if(desc==null||dev!=source){
            uint chars=512;byte[] name=new byte[1024];
            if(DeviceInfo(dev,0x20000007,name,ref chars)>=512 || !Encoding.Unicode.GetString(name).StartsWith(@"\\?\HID#ASUF1415&Col02#",StringComparison.OrdinalIgnoreCase))return;
            uint len=0;DeviceInfo(dev,0x20000005,null,ref len);
            if(len==0||len>65536)return;
            var data=new byte[len];if(DeviceInfo(dev,0x20000005,data,ref len)==uint.MaxValue)return;
            source=dev;desc=data;tracking=false;
        }
        Array.Copy(packet,header+8,report,0,50);
        int now=Environment.TickCount,gap=unchecked(now-lastReport);lastReport=now;
        if(Value(13,0,84)!=1){armed=false;tracking=false;return;}
        int x=Value(1,1,48),y=Value(1,1,49);
        if(x<0||y<0||x>4097||y>2299)return;
        if(!tracking||gap>95){
            tracking=true;began=now;x0=x;y0=y;
            armed=x<520 && y<440 && unchecked(now-lastLaunch)>700;
            return;
        }
        if(!armed)return;
        if(unchecked(now-began)>850){armed=false;return;}
        int dx=Math.Max(0,x-x0),dy=Math.Max(0,y-y0);
        if(dx*dx+dy*dy<250*250)return;
        armed=false;lastLaunch=now;
        try{using(var proc=Process.Start(Path.Combine(Application.StartupPath,"ZenSwipe.exe"))){}}
        catch(Exception ex){tray.ShowBalloonTip(3000,"ZenSwipe",ex.Message,ToolTipIcon.Warning);}
    }
    void SetMode(int next){
        int current=NativeMode();
        if(current<0)throw new IOException(L.T("Не удалось подключить тачпад."));
        if(current!=next){
            string cmd="$ErrorActionPreference='Stop'; Set-ItemProperty -LiteralPath 'HKLM:\\"+AsusKey+"' -Name COMMONFEATURE_00 -Value "+next+" -Type DWord; & ([IO.Path]::Combine([Environment]::SystemDirectory,'pnputil.exe')) /restart-device '"+DeviceId+"';exit $LASTEXITCODE";
            var psi=new ProcessStartInfo(Path.Combine(Environment.SystemDirectory,@"WindowsPowerShell\v1.0\powershell.exe"),
            "-NoProfile -NonInteractive -EncodedCommand "+Convert.ToBase64String(Encoding.Unicode.GetBytes(cmd))){UseShellExecute=true,Verb="runas",WindowStyle=ProcessWindowStyle.Hidden};

            using(var p=Process.Start(psi)){
                p.WaitForExit();
                if(NativeMode()!=next)throw new IOException(L.T("Не удалось подключить тачпад."));
                if(p.ExitCode!=0)MessageBox.Show(this,L.T("Перезагрузите Windows для применения настройки."));
            }
        }
        if(!Listen(next==0))throw new IOException(L.T("Не удалось подключить тачпад."));
        independent.Checked=custom;
    }
    static readonly string StockFile=Path.Combine(Application.StartupPath,"stock.txt");
    bool stock=File.Exists(StockFile);
    Tile restore;
    void ChangeSwipe(bool toggleStock){
        try{
            int current=NativeMode();
            if(toggleStock){
                bool enabling=!stock;
                if(enabling && MessageBox.Show(this,L.T("Вернуть свайп ASUS и отключить привязки? Настройки сохранятся. Тачпад может кратковременно отключиться у всех пользователей."),"ZenSwipe",MessageBoxButtons.OKCancel,MessageBoxIcon.Question)!=DialogResult.OK)return;
                if(enabling){
                    File.WriteAllText(StockFile,current.ToString());
                    try{if(current>=0)SetMode(1);}
                    catch{File.Delete(StockFile);throw;}
                }else{
                    string previous=File.ReadAllText(StockFile);
                    if(previous=="0")SetMode(0);
                    File.Delete(StockFile);
                }
                stock=enabling;
                paused=false;
            }else if(!stock && current>=0)SetMode(1-current);
            if(stock)RefreshKeys();else Save();
        }catch(System.ComponentModel.Win32Exception ex){
            if(ex.NativeErrorCode!=1223)MessageBox.Show(this,ex.Message,"ZenSwipe");
        }catch(Exception ex){MessageBox.Show(this,ex.Message,"ZenSwipe");}
    }
    void InitSwipe(){
        restore=Theme.Button(this,"",244,26,210,40,(s,e)=>ChangeSwipe(true));
        int mode=NativeMode();if(mode<0)return;
        ClientSize=new System.Drawing.Size(792,596);
        independent.SetBounds(34,540,744,32);independent.ForeColor=Theme.Sub;
        independent.Text=L.T("  Свайп без включения NumberPad (ASUS, для всех пользователей)");
        independent.AutoCheck=false;
        independent.Checked=!stock && mode==0 && Listen(true);
        independent.Click+=(s,e)=>{ChangeSwipe(false);};
        Controls.Add(independent);
    }
}
