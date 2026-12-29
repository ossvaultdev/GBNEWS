# MCPSoftMaker: руководство по установке

[English](../Installation.md) | [Français](../fr/Installation.md) | [Deutsch](../de/Installation.md) | [Italiano](../it/Installation.md) | [Español](../es/Installation.md) | [Português](../pt/Installation.md) | [中文](../zh/Installation.md) | [日本語](../ja/Installation.md) | [العربية](../ar/Installation.md) | **Русский** | [हिन्दी](../hi/Installation.md)

> Основными являются английский интерфейс и английские документы: переводы написаны Claude и не проверялись носителями языка.

MCPSoftMaker — это программа с окном и MCP-сервер для Claude. После установки Claude Code сможет создавать и изменять ваши дизайны своими инструментами. Одна программа устанавливает всё: не нужны ни .NET, ни права администратора.

**Демонстрация и лицензионный ключ.** Эти установщики содержат обычную версию MCPSoftMaker. Без лицензионного ключа это демоверсия: все функции в течение 10 минут. Затем нужно подождать 10 минут до следующего запуска. Отсчёт 10 минут продолжается и при закрытом окне, сервер MCP расходует то же время. Ваши проекты сохраняются, а созданные вами программы не ограничены по времени. С лицензионным ключом, который вводится при запуске, ограничения по времени нет. Если у вас есть прежняя программа «MCPSoftMaker Demo», удалите её: ваши проекты останутся.

## 1. Скачать установщик

| Система | Установщик |
| --- | --- |
| Windows 10 или 11, 64-разрядная | [WINDOWS/MCPSoftMakerSetup.exe](../../Installation/WINDOWS/MCPSoftMakerSetup.exe) |
| Linux с графическим рабочим столом, 64-разрядный (x64) | [LINUX/MCPSoftMakerSetup](../../Installation/LINUX/MCPSoftMakerSetup) |
| macOS, процессор Apple (M1 или новее) | [MACOS/MCPSoftMakerSetup-AppleSilicon](../../Installation/MACOS/MCPSoftMakerSetup-AppleSilicon) |
| macOS, процессор Intel | [MACOS/MCPSoftMakerSetup-Intel](../../Installation/MACOS/MCPSoftMakerSetup-Intel) |

На странице файла нажмите **Download raw file**.

Чтобы проверить файл, сравните его SHA-256 со значением в [SHA256SUMS](../../Installation/SHA256SUMS).

## 2. Запустить установщик

### Windows

Дважды щёлкните `MCPSoftMakerSetup.exe`. Установщик не подписан: если Windows покажет синее предупреждение, нажмите **Подробнее**, затем **Выполнить в любом случае**.

### Linux

В терминале, в папке загрузки:

```
chmod +x MCPSoftMakerSetup
./MCPSoftMakerSetup
```

Если в Debian или Ubuntu окно не открывается, установите его библиотеки:

```
sudo apt install libx11-6 libice6 libsm6 libfontconfig1 libicu-dev
```

### macOS

В терминале, в папке загрузки. Вторая команда нужна, потому что Apple не проверяла установщик. На Mac с Intel замените `AppleSilicon` на `Intel`.

```
chmod +x MCPSoftMakerSetup-AppleSilicon
xattr -d com.apple.quarantine MCPSoftMakerSetup-AppleSilicon
./MCPSoftMakerSetup-AppleSilicon
```

## 3. Следовать шагам

1. Выберите язык справа вверху.
2. Нажмите **Установить**.
3. Прочитайте правовую информацию, примите её и нажмите **Далее**.
4. Оставьте отмеченным **Claude Code**, чтобы добавить MCP-сервер. Можно также добавить **Claude Desktop**, **Visual Studio Code** и **Visual Studio**.
5. Снимите отметку с программ, которых у вас нет: например, без Claude Code установщик в конце сообщит об ошибке, но MCPSoftMaker будет установлен.
6. Нажмите **Установить** внизу, затем **Закрыть**.

## 4. Использовать из Claude

1. Перезапустите Claude Code или другую выбранную программу.
2. В терминале команда `claude mcp list` должна показать `softmaker`.
3. Попросите Claude: «открой MCPSoftMaker».

Чтобы добавить MCP-сервер в Claude Code позже, без установщика:

```
# Windows (PowerShell)
claude mcp add --scope user softmaker -- "$env:LOCALAPPDATA\Programs\MCPSoftMaker\MCPSoftMaker.exe" --mcp
# Linux
claude mcp add --scope user softmaker -- ~/.local/opt/mcpsoftmaker/MCPSoftMaker --mcp
# macOS
claude mcp add --scope user softmaker -- ~/"Applications/MCPSoftMaker.app"/Contents/MacOS/MCPSoftMaker --mcp
```

## 5. Обновить, восстановить или удалить

Для обновления закройте MCPSoftMaker и сеансы Claude Code, которые его используют, скачайте новый установщик и нажмите **Восстановить**. Та же кнопка исправляет повреждённую установку.

Чтобы удалить MCPSoftMaker, запустите установщик и нажмите **Удалить**. Он также удалит MCP-сервер из Claude и редакторов.

Ваши проекты и их список сохраняются в любом случае.
