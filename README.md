# ZenSwipe

[Скачать ZIP / Download ZIP](https://github.com/bit-mp3/ZenSwipe/archive/refs/heads/main.zip)

Windows 11 x64 · ASUS NumberPad · обычные цифровые клавиатуры

**NumPad 0–9** — короткое нажатие вводит цифру, удержание от 0,6 с запускает назначенное приложение один раз. **Свайп** от значка калькулятора на совместимом ASUS NumberPad открывает или прячет ещё одно приложение. Эти функции работают независимо.

## Установка

1. Распакуйте ZIP. Если обновляете программу, сначала выберите «Выход» в меню значка ZenSwipe в трее.
2. Запустите **Install.cmd** без прав администратора. Скрипт собирает программы локально с помощью компилятора .NET Framework 4.x.
3. В окне **ZenSwipe / NumPad** нажмите кнопку рядом с цифрой и выберите доверенный локальный файл EXE. Для отмены нажмите «Сброс». Изменения сохраняются сразу. Открыть окно повторно можно через **NumPad.cmd**.
4. Для свайпа выберите EXE в отдельном диалоге. «Нет» сворачивает окно, «Да» нажимает × и может завершить приложение. Для Telegram включите сворачивание в трей при закрытии. В параметрах Windows назначьте ZenSwipe для **CALCULATOR**. Сменить программу можно через **Configure.cmd**. Если нужны только цифры, отмените выбор приложения для свайпа.

## Как пользоваться

- Включите цифровую панель. Короткое нажатие назначенной цифры без модификаторов вводит её при отпускании. Удержание открывает приложение без ввода цифры. Если за время нажатия сменилось активное окно, цифра пропускается. Верхний ряд и свободные цифры работают как обычно. Внешний NumPad тоже затрагивается.
- Для ввода чисел выберите **Пауза** в меню значка ZenSwipe в трее. Закрытие окна настроек оставляет обработчик в трее при наличии назначений. **Выход** освобождает клавиши до следующего запуска.
- Автозапуск по умолчанию включается при первом назначении. Галочка внизу окна отключает его. При сбросе всех цифр запись автозапуска удаляется.
- «Клавиша занята» означает, что Windows не разрешила назначение. Освободите сочетание в другой программе и повторите выбор. Игры с прямым вводом и программы с правами администратора могут обрабатывать ввод иначе.
- Каждое отдельное удержание запускает EXE один раз. Если приложение допускает несколько окон, оно может открыть ещё одно.

## Windows setup

Extract the ZIP and run **Install.cmd** as a normal user. The installer uses the .NET Framework 4.x compiler. Quit the tray app before updating.

| File | Action |
| --- | --- |
| NumPad.cmd | Pick a local EXE for each NumPad digit. «Сброс» clears one binding. |
| Configure.cmd | Choose the swipe target and close or minimize behavior. |
| Remove.cmd | Remove the installed programs and per-user configuration. |

The digit settings window is in Russian. Right-click the tray icon for pause («Пауза»), resume («Включить привязки») or exit («Выход»). The checkbox controls startup at sign-in. The helper registers assigned digits with RegisterHotKey and MOD_NOREPEAT. Tap a bound digit to send it on release or hold for 600 ms to launch once. Bindings apply across numeric keypads. Replayed taps may not work in elevated or raw-input apps. The number row is unaffected. No keyboard hook is used.

The optional swipe handler runs on demand. Select ZenSwipe for CALCULATOR under Windows Default apps. This routes **all calculator: links** to your chosen program, ignoring link contents. Only choose trusted programs that are safe to open from other apps. Calculator remains available from Start. Drivers that launch Calculator directly are unsupported. Multi-window apps, elevated apps and launchers may behave differently. Close mode may exit an app.

## Удаление / Uninstall

Верните «Калькулятор» для CALCULATOR, выберите «Выход» в трее и запустите **Remove.cmd**. Restore Calculator for CALCULATOR, exit the tray helper, then run **Remove.cmd**.

