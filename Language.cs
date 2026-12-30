using System;
using System.Windows.Forms;
using Microsoft.Win32;
using System.Globalization;

static class L {
    static readonly string[] Codes={"ru","en","zh-CN"};
    static readonly string[] Names={"Русский","English","简体中文"};
    const string Key=@"HKEY_CURRENT_USER\Software\ZenSwipe";
    public static int Current=Read();
    static int Read(){
        int old=Array.IndexOf(Codes,Registry.GetValue(Key,"Language",null) as string);
        if(old>=0)return old;
        string ui=CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
        return ui=="ru"?0:ui=="zh"?2:1;
    }
    static readonly string[][] Lines={
        new[]{"Вернуть режим ASUS","Restore ASUS mode","恢复华硕默认模式"},
        new[]{"Вернуть ZenSwipe","Resume ZenSwipe","恢复 ZenSwipe"},
        new[]{"Калькулятор","Calculator","计算器"},
        new[]{"Штатный жест ASUS","Default ASUS gesture","华硕默认手势"},
        new[]{"Вернуть свайп ASUS и отключить привязки? Настройки сохранятся. Тачпад может кратковременно отключиться у всех пользователей.","Restore the ASUS swipe and suspend shortcuts? Your settings will be saved. The touchpad may briefly disconnect for all users.","恢复华硕默认滑动手势并暂停快捷键？设置将保留。所有用户的触控板可能会短暂断开。"},
        new[]{"  Свайп без включения NumberPad (ASUS, для всех пользователей)","  Swipe without enabling NumberPad (ASUS, all users)","  滑动时不启用数字小键盘（华硕，所有用户）"},
        new[]{"Перезагрузите Windows для применения настройки.","Restart Windows to apply the change.","请重启 Windows 以应用设置。"},
        new[]{"Не удалось подключить тачпад.","Unable to connect to the touchpad.","无法连接触控板。"},
        new[]{"Пауза","Pause","暂停"},
        new[]{"Свободно","Unassigned","未绑定"},
        new[]{" — файл не найден"," — file missing"," — 找不到文件"},
        new[]{" — пауза"," — paused"," — 已暂停"},
        new[]{" — клавиша занята"," — key in use"," — 按键已被占用"},
        new[]{"ZenSwipe • Пауза","ZenSwipe • Paused","ZenSwipe • 已暂停"},
        new[]{"Включить привязки","Resume shortcuts","启用快捷键"},
        new[]{"  /  Приложение","  /  Application","  /  选择应用"},
        new[]{"Выберите другое локальное приложение.","Select a different local app.","请选择其他本地应用。"},
        new[]{"   ·   удержание 0,6 с","   ·   hold for 0.6 s","   ·   长按 0.6 秒"},
        new[]{"Не назначено","Not assigned","未绑定应用"},
        new[]{"Короткое нажатие вводит цифру","Tap to type the digit","轻按输入数字"},
        new[]{"Возобновить","Resume","恢复"},
        new[]{"Не настроен","Not configured","未设置"},
        new[]{"Выбрать","Choose","选择"},
        new[]{"Сбросить","Clear","清除"},
        new[]{"Свайп из верхнего левого угла","Swipe from the top left","从左上角滑动"},
        new[]{"Повторный свайп скрывает окно","Swipe again to hide the window","再次滑动隐藏窗口"},
        new[]{"Изменить","Change","更改"},
        new[]{"Параметры","Settings","设置"},
        new[]{"  Запускать при входе в Windows для свайпа и назначенных цифр","  Start at sign-in for swipe and digit shortcuts","  登录 Windows 时启动滑动和数字快捷键"},
        new[]{"Настроить NumPad","NumPad settings","数字小键盘设置"},
        new[]{"Выход","Exit","退出"},
        new[]{"Нет совпадений. Выберите файл вручную.","No matches. Browse for an app instead.","没有匹配项，请手动选择应用。"},
        new[]{"Выберите локальный .exe приложения.","Choose a local .exe file.","请选择本地 .exe 文件。"},
        new[]{"Поиск по названию","Search by name","按名称搜索"},
        new[]{"Поиск приложений…","Finding applications…","正在查找应用…"},
        new[]{"Обзор…","Browse…","浏览…"},
        new[]{"Закройте ZenSwipe через «Выход» в трее или закройте окно без назначений. Повторите установку.","Exit ZenSwipe from the tray or close its window if no keys are assigned. Then retry setup.","请从系统托盘退出 ZenSwipe。如果未绑定按键，请关闭窗口，然后重试安装。"},
        new[]{"Установка ZenSwipe","ZenSwipe Setup","安装 ZenSwipe"},
        new[]{"Установка для Windows","Windows setup","Windows 安装程序"},
        new[]{"Назначьте приложения на удержание цифр и свайп.\nТекущие настройки сохранятся.","Launch apps with a long press or swipe.\nYour existing settings will be preserved.","长按数字键或滑动即可启动应用。\n现有设置将保留。"},
        new[]{"Для текущего пользователя  •  Ярлык в меню «Пуск»","Current user only  •  Start menu shortcut","仅为当前用户安装  •  添加开始菜单快捷方式"},
        new[]{"Отмена","Cancel","取消"},
        new[]{"Обновить и открыть","Update and open","更新并打开"},
        new[]{"Установить и открыть","Install and open","安装并打开"},
        new[]{"Свайп  /  Приложение","Swipe  /  Application","滑动  /  选择应用"},
        new[]{"Выберите другой локальный EXE.","Choose a different local .exe.","请选择其他本地 .exe 文件。"},
        new[]{"Выберите приложение для свайпа в ZenSwipe.","Choose a swipe app in ZenSwipe.","请在 ZenSwipe 中选择滑动手势对应的应用。"},
        new[]{"Повторный свайп","Swipe again","再次滑动"},
        new[]{"Закрытие окна может завершить приложение.","Closing the window may quit the app.","关闭窗口可能会退出应用。"},
        new[]{"Свернуть","Minimize","最小化"},
        new[]{"Закрыть","Close","关闭"},
        new[]{"Приложения","Applications","应用程序"},
    };
    public static string T(string original){
        foreach(var line in Lines)if(original==line[0])return line[Current];
        return original;
    }
    static void Translate(Control c,int old){
        if(!(c is TextBox) && !(c is ComboBox)){
            foreach(var line in Lines)if(c.Text==line[old]){c.Text=line[Current];break;}
        }
        foreach(Control child in c.Controls)Translate(child,old);
    }
    public static void Selector(Form form,int x,int y,Action refresh){
        var button=Theme.Button(form,Names[Current]+"  ▾",x,y,148,40,null);
        button.AccessibleName="Language / Язык / 语言";
        var menu=new ContextMenuStrip();
        for(int j=0;j<Names.Length;j++){
            int index=j;
            menu.Items.Add(Names[j],null,(s,e)=>{
                if(index==Current)return;
                int old=Current;
                Registry.SetValue(Key,"Language",Codes[index]);
                Current=index;
                button.Text=Names[index]+"  ▾";
                form.SuspendLayout();
                try{Translate(form,old);if(refresh!=null)refresh();}
                finally{form.ResumeLayout(true);}
            });
        }
        button.ContextMenuStrip=menu;
        button.Click+=(s,e)=>menu.Show(button,0,button.Height);
        button.Disposed+=(s,e)=>menu.Dispose();
    }
}
