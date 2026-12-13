# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Что это за проект

Firework.Mobile — Android-клиент на .NET MAUI для удалённого управления десктопным сервером «Firework» через SignalR. Пользователь подключается к хосту (IP:порт), затем собирает и отправляет текстовые «инструкции» (например, `task>run(cmd.exe)`), которые выполняет сервер. Сервер в этом репозитории отсутствует. Строки интерфейса и комментарии — на русском.

## Сборка и запуск

- Решение `Firework.Mobile.sln` состоит из трёх проектов: `Firework.Maui` (приложение, только `net9.0-android`), `Firework.Mobile.Abstraction` и `Firework.Mobile.Models` (обычные библиотеки `net8.0`).
- `global.json` фиксирует SDK 9.0.0 с `rollForward: latestMajor`.
- Сборка: `dotnet build Firework.Maui/Firework.Maui.csproj -f net9.0-android`
- Установка и запуск на устройстве или эмуляторе: `dotnet build Firework.Maui/Firework.Maui.csproj -f net9.0-android -t:Run`
- В csproj зашиты пути конкретной машины: `AndroidSdkDirectory` (`D:/Android/`), `JavaSdkDirectory` (JDK 21), а также `HintPath` к `MauiPopup.dll` в локальном кэше NuGet и к `Mono.Android.dll`. Для сборки на другой машине их нужно поправить.
- Тестовых проектов и конфигурации линтера нет.

## Git

- Коммитить сразу в `master`, без отдельных веток (решение владельца репозитория).
- Автор и подпись настроены локально в `.git/config`: `Ivan Gagarin <vanagagarin7@gmail.com>`, `commit.gpgsign=false`. Глобальный конфиг не менять.
- Пушить только по явной просьбе.

## Архитектура

**Слои проектов.** В `Models` лежат DTO и доменные типы (`InstructionInfo`, `ActionInfo`, `ActionParameterInfo`, типы рукопожатия и результатов). В `Abstraction` — интерфейсы сервисов (`IConnectionService`, `IInstructionService`, `IConnectionHistoryService`). `Firework.Maui` реализует их и содержит весь UI.

**Пространства имён не повторяют папку `Src/`.** Код из `Firework.Maui/Src/<Папка>/` находится в пространстве имён `Firework.Maui.<Папка>` (например, `Firework.Maui.Network`, `Firework.Maui.ViewModels`). Страницы лежат в `Firework.Maui/Pages/` → `Firework.Maui.Pages[.Sub]`.

**DI и запуск.** Все сервисы, view model и страницы регистрируются в `MauiProgram.cs`; новые страницы и VM нужно регистрировать там же, иначе они не будут разрешаться. При запуске `App` выбирает корневую страницу: если сохранён параметр `HOST` → `LoadingPage` (сама асинхронно подключается и при ошибке предлагает «Повторить / Сменить хост»), иначе → `ConnectionPage`. `HOST` сохраняется только после успешного подключения. После подключения приложение переключается на `AppShell` — `TabBar` с тремя вкладками (CreateCommandPage / MainPage / SettingsPage). Дополнительные маршруты (`SimulatorPage`, `ReadyMacros`, `ParametersEditPage`) регистрируются в `AppShell.xaml.cs`; переход на них — относительным маршрутом `nameof(Page)` (меню-гамбургер `MenuComponent` → `MenuPopup` ведёт на первые два).

**Сеть (`Src/Network/SignalClientService.cs`).** Активная реализация `IConnectionService`. Подключается к `http://{host}/signal`, вызывает метод хаба `InitializationConnection` с `DeviceInfoHandshake`, отправляет инструкции через метод хаба `Command` (всегда `List<InstructionInfo>`, возвращает `List<InstructionResult>`) и обрабатывает вызываемый сервером колбэк `GetInfo`. Сервис — синглтон; API полностью асинхронный: `TryStartConnectionAsync(host)` (таймаут 5 с, не бросает исключений, сериализуется семафором, старое соединение всегда закрывается), `DisconnectAsync`, `SendCommand(s)Async` (бросает исключение, если соединения нет, поэтому вызывающий код оборачивает вызовы в try/catch). Успешное подключение и `GetInfo` пишут хост в историю через `IConnectionHistoryService.AddOrUpdate` (дедупликация по `EndPoint`, изменения коллекции выполняются в главном потоке). `HttpConnectionService.cs` — полностью закомментированная старая HTTP-реализация; строка её регистрации в `MauiProgram.cs` тоже закомментирована.

**Формат инструкций (`Src/Services/InstructionService.cs`).** `service>action`, `service>action()`, `service>action(a, b)` или `service>action(name: value, ...)`. Валидация — фиксированный набор регулярных выражений в `IsValid`; разбор делит строку по `>`, `(`, `,`, `:`. `ToString(InstructionInfo)` сериализует обратно в этот формат. При ошибке разбора выбрасывается `ParseInstructionException`.

**MVVM.** View model используют CommunityToolkit.Mvvm (`ObservableObject`, `[ObservableProperty]`, `[RelayCommand]`). Компоненты общаются через `WeakReferenceMessenger`:
- `ShowDisplayAlertMessage` (`AsyncRequestMessage<bool>`) позволяет view model попросить страницу показать диалог и дождаться ответа (`await message.Response`; перед этим нужно проверить `HasReceivedResponse`).
- `ViewModelWithReturnBase<TReturn>` реализует схему «перейти на страницу и получить результат обратно»: вызывающий использует `GoToAndReturn(this, callback, route, query)`, дочерняя VM вызывает `GoBackAsync(value)`. Guid `RecipientId`, передаваемый в query Shell, сопоставляет ответ с вызывающим (используется в `ParametersEditPageViewModel`).

**Хранение данных.** Все настройки и сохранённые данные идут через MAUI `Preferences`, ключи определены в `Src/Settings/PreferencesDefault.cs` (хост, порт, таймаут, тема, автоподключение, сохранённые инструкции, история подключений). Используйте только эти константы, а не строковые литералы. Раньше тема хранилась под ключом `"Theme"`; `App.MigrateThemeKey` переносит её в `"theme"`. Настройка AutoConnect сохраняется, но пока ни на что не влияет.

**UI-библиотеки.** CommunityToolkit.Maui, UraniumUI.Material и Plugin.Maui.Popup (попапы в `Pages/Popup/`). Цвета и стили — в `Resources/Styles/Colors.xaml` и `Styles.xaml`, светлый и тёмный варианты выбираются через `AppThemeBinding`.
