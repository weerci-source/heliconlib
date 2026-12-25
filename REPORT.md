# Lite.GL 2.0.3.20 — назначение, архитектура и сборка

## Результат

Проверена ветка `2.x`, коммит `cef64b5dde8b86f913ef068e3d89fc803696750c` от 27 марта 2023 года. Запрос `git ls-remote` подтвердил, что на GitLab на этот коммит указывают `HEAD` и `2.x`. В [AssemblyInfo.cs](LiteGL/Properties/AssemblyInfo.cs) версии сборки и файла совпадают с номером релиза.

**Собраны все восемь проектов.** Компиляция выполнена на Linux. В виртуальной машине Windows 11 `win11` подготовлена база для Release, открылась форма первого запуска Lite.GL, прошли все 34 теста. Проверка интерфейса остановлена перед созданием паролей администратора и модератора.

- [Архив Release](out/2.0.3.20/LiteGL-2.0.3.20.zip) содержит приложение, четыре расширения, библиотеки, базы и справку. Распакуйте архив в отдельный каталог на Windows и запустите `LiteGL.exe`. Манифест запрашивает права администратора.
- [Результаты MSTest](out/2.0.3.20/tests.trx) содержат 34 успешных теста. Использованы Microsoft TestPlatform 17.11.1, адаптер MSTest 1.4.0, процесс x86 и локаль ru-RU.

## Назначение

Lite.GL — настольная программа для судебно-генетической экспертизы. Она позволяет вести базу ДНК-профилей, собирать профили в проект, сопоставлять их по локусам, оценивать родство и анализировать смеси ДНК нескольких лиц. Результаты можно оформить в виде таблиц и отчётов Word и Excel. В [doc/Для калькулятора](doc/Для%20калькулятора/) есть примеры входных данных и отчётов для этих сценариев.

## Архитектура

В [LiteGL.sln](LiteGL.sln) восемь проектов на C#. Приложение работает в одном процессе Windows. В нём сочетаются интерфейс WPF, локальное хранилище SQLite и подключаемые библиотеки. [MainWindow](LiteGL/MainWindow.xaml.cs) загружает расширения через Managed Extensibility Framework (MEF).

| Проект | Назначение |
|---|---|
| [LiteGL](LiteGL/LiteGL.csproj) | Главное приложение. Содержит окна, команды, модели, доступ к данным, общие типы расчётов и отчёты. |
| [Relative](Relative/Relative.csproj) | 18 методов расчёта родства. Каталоги `Parents`, `Siblings` и `Progenitors` группируют сценарии по составу семьи. |
| [Blend](Blend/Blend.csproj) | 9 методов анализа смесей и прямого сравнения. Поддерживает сценарии с известными, предполагаемыми и неизвестными участниками. |
| [HelLocus](HelLocus/HelLocus.csproj) | Редактирование локусов, аллелей, синонимов и параметров мутаций. |
| [Settings](Settings/Settings.csproj) | Окно параметров приложения. |
| [Build](Build/Program.cs) | Подготовка выпусков Release и Trial, обработка базы данных и упаковка ZIP-архивов. |
| [LoadResource](LoadResource/Program.cs) | Обновление строк ресурсов из Excel в файле исходного кода и базе SQLite. |
| [LiteGLTests](LiteGLTests/LiteGLTests.csproj) | MSTest, 34 метода с атрибутом `TestMethod` для расчётов родства и смесей. |

### Как проходит расчёт

1. **Запуск.** [App.xaml.cs](LiteGL/App.xaml.cs) загружает ресурсы и популяционные данные, проверяет версию базы и условия доступа. После входа открывается главное окно с [MainVM](LiteGL/ViewModels/MainVM.cs).
2. **Подготовка профилей.** [ProfileFromFileVM](LiteGL/ViewModels/ProfileFromFileVM.cs) обрабатывает файлы `.mgc`, `.exp` и табличные данные. Для текстовых файлов и CSV [FileStruct](LiteGL/Model/FileStruct.cs) определяет разделитель, начальную строку и порядок столбцов по описаниям из базы. [Project](LiteGL/Model/Project.cs) сохраняет рабочий набор профилей через [ProfileStore](LiteGL/Model/ProfileStore.cs) в XML-файл `.mgc`.
3. **Сопоставление.** Модель состоит из профилей, локусов и аллелей. [ComparerProfile](LiteGL/Search/ComparerProfile.cs) сопоставляет профили проекта с профилями из базы. [PEnviron](LiteGL/Core/Environment/PEnviron.cs) загружает частоты аллелей и параметры локусов для популяций.
4. **Выбор метода.** Все четыре расширения ссылаются на `LiteGL.csproj`. В Release приложение ищет DLL в `plugs`, в Debug — в его подкаталогах. MEF собирает реализации [IHelMenu](LiteGL/CommonSet/IHelMenu.cs) и наследников [IComputeMethod](LiteGL/Compute/IComputeMethod.cs). Последний представляет собой базовый класс с виртуальными методами `Compute` и `Report`.
5. **Итог.** Метод формирует строки [ComputeRow](LiteGL/Compute/ComputeRow.cs) по локусам. [ComputeTable](LiteGL/Compute/ComputeTable.cs) перемножает результаты каждой гипотезы по строкам без итогов и вычисляет отношение правдоподобия LR как `Direct / Reverse`. Например, [CKA](Relative/Parents/CKA.cs) рассматривает ребёнка, известного и предполагаемого родителя и обрабатывает случаи с мутациями.
6. **Отчёт.** [ComputeReports](LiteGL/Compute/ComputeReports.cs) формирует таблицы. [ReportToWord](LiteGL/Reports/ReportToWord.cs) и [ReportToExcel](LiteGL/Reports/ReportToExcel.cs) используют Microsoft Office Interop. Для проверки этих функций на рабочей машине нужны соответствующие приложения Office.

### Хранение данных и зависимости

[Fb.cs](LiteGL/Data/Fb.cs) открывает две SQLite-базы по относительным путям. Классы [FbProfile](LiteGL/Data/FbProfile.cs), [FbLocus](LiteGL/Data/FbLocus.cs) и [FbDictionary](LiteGL/Data/FbDictionary.cs) используют SQL-команды и транзакции. В проекте также есть ссылки на Entity Framework 6.

| Файл в рабочем каталоге | Источник | Содержимое |
|---|---|---|
| `ld` | [dbsql/ld](dbsql/ld) | Профили, локусы, аллели, популяции, частоты, настройки и описания импорта. |
| `hel.res` | [LiteGL/hel.res](LiteGL/hel.res) | Локализованные строки, шаблоны отчётов и описания настроек. |

Для обеих исходных баз проверка SQLite `PRAGMA quick_check` в режиме чтения вернула `ok`. Одноимённые файлы в корне репозитория имеют нулевой размер. При запуске важен рабочий каталог процесса. В Release подключение к `ld` настроено с паролем, а штатный упаковщик обрабатывает копию базы. Проверка SQLite подтверждает целостность исходных файлов, но не проверяет запуск Release.

Архитектура сочетает MVVM с обработчиками событий в коде окон. Расчёты и интерфейс тесно связаны. Например, [BaseNotify](LiteGL/CommonSet/BaseNotify.cs), от которого наследуются модели и расчётные типы, зависит от WPF `DependencyObject`. Поэтому для переноса расчётных модулей на Linux потребуется отделить их от WPF, глобальных настроек и доступа к базе.

## Сборка и проверка

Для повторной компиляции из корня проекта выполните `bash Build/build-linux.sh`. Нужны .NET SDK 10 с задачами WindowsDesktop, Mono, NuGet CLI и доступ к NuGet. По умолчанию используется `/usr/local/bin/nuget.exe`. Другой путь можно указать в `NUGET_EXE`. Сценарий восстанавливает пакеты и сборки .NET Framework 4.6.1 и 4.8, подключает `Microsoft.WinFX.targets` и запускает MSBuild для восьми проектов. Основной результат находится в `LiteGL/bin/Release`.

Для сборки на Linux исправлен регистр имени файла MSBuild в Settings, добавлены ссылки на System.Drawing для Settings и HelLocus, указан путь к SQLite в HelLocus и добавлены условные ссылки на локальный MSTest в LiteGLTests. Логика приложения и вычислений сохранена. Сборка LiteGL выдала 16 предупреждений C# в двух проходах компиляции WPF. Ошибок компиляции нет.

В Windows для копий базы приложения и тестов вызван штатный метод `Build.Common.EncryptDbAndCrc` из [Build/Common.cs](Build/Common.cs). Он записал контрольную сумму программы и подготовил базу с паролем. Проверка `PRAGMA quick_check` через подключение Release вернула `ok`. В архив включены четыре DLL расширений и WpfMath в `plugs`. Проверены все 40 файлов архива. Ручная проверка главного окна и экспорта в Office остаётся за пределами выполненного запуска.

### Первоначальные попытки

Первоначальная сборка выполнялась в отдельной копии коммита, выгруженной через `git archive`. Все файлы исходного кода и ресурсов, явно перечисленные в восьми проектах, найдены. Проверены .NET SDK 10.0.405, MSBuild 18.9.25 и Mono 6.12.0.199. После получения доступа к NuGet зависимости удалось восстановить.

| Действие | Результат |
|---|---|
| `dotnet msbuild LiteGL.sln -p:Configuration=Release -p:Platform=x86` | Ошибка MSB3644 в HelLocus. Отсутствуют эталонные сборки .NET Framework 4.6.1. |
| `dotnet msbuild LiteGL/LiteGL.csproj -p:Configuration=Release -p:FrameworkPathOverride=/usr/lib/mono/4.6.1-api` | [LiteGL.csproj, строка 721](LiteGL/LiteGL.csproj#L721) требует отсутствующий файл `System.Data.SQLite.Core.1.0.111.0/build/net46/System.Data.SQLite.Core.targets`. |
| `xbuild LiteGL.sln /p:Configuration=Release "/p:Platform=Any CPU"` | Сборка также остановилась на недостающих пакетах. В Mono отсутствует `PresentationFramework.dll`. |
| `mono /usr/local/bin/nuget.exe restore LiteGL.sln -NonInteractive -Source https://api.nuget.org/v3/index.json` | Имя `api.nuget.org` не разрешилось. В кэше нет нужных версий SQLite, Extended.Wpf.Toolkit и WpfMath. |

Отдельно успешно скомпилированы типы ключей и значений популяционных данных, интерфейс окружения, представление формулы, диапазона Excel и версии БД. Эта проверка не охватывает алгоритмы анализа и интерфейс. Команда из корня проекта в Bash:

```bash
mcs -sdk:4.6.1 -target:library -optimize+ -out:/tmp/ModelSubset.dll \
  LiteGL/Core/Environment/{AKeyValue,LKeyValue,IEnviron}.cs \
  LiteGL/Compute/ResultFormula.cs LiteGL/Model/{RangeExcel,VersionDb}.cs
```

## Альтернативная компиляция на Windows

Порядок ниже составлен по исходникам. В `win11` использовались готовые сборки из Linux. Прямой вызов MSBuild на Windows пока не проверен.

1. Подготовить отдельную копию проекта по пути `C:\temp\helicon`. Этот путь зафиксирован в [after_compile.cmd](LiteGL/after_compile.cmd) и [сценарии тестов](LiteGLTests/after_complile.cmd). Установить Visual Studio с компонентами разработки классических приложений .NET, MSBuild, NuGet и Developer Pack .NET Framework 4.6.1. Для тестов нужен также .NET Framework 4.8. [readme.txt](readme.txt) указывает VS 2019, а [Build/setting.ini](Build/setting.ini) — VS 2022 Community. Важна доступность целевых сборок 4.6.1.
2. В Developer PowerShell for Visual Studio восстановить пакеты и собрать приложение и расширения. Конфигурация `Release|AnyCPU` направляет приложение в `LiteGL\bin\Release`, а DLL расширений — в его подкаталог `plugs`. У `Release|x86` для приложения другой путь.

```powershell
Set-Location C:\temp\helicon
nuget restore LiteGL.sln -NonInteractive
if ($LASTEXITCODE -ne 0) { throw 'Ошибка восстановления NuGet' }
foreach ($name in 'LiteGL', 'Blend', 'Relative', 'HelLocus', 'Settings') {
    msbuild "$name\$name.csproj" /t:Build /p:Configuration=Release /p:Platform=AnyCPU
    if ($LASTEXITCODE -ne 0) { throw "Ошибка сборки $name" }
}
```

3. Проверить наличие `LiteGL.exe`, `hel.res`, `ld`, `LiteGLH.chm`, управляемой библиотеки SQLite и четырёх DLL в `plugs`. Сценарий после сборки копирует базу и справку сразу в несколько каталогов, поэтому в чистой копии возможны ошибки копирования в ещё не созданные каталоги. Для запуска проверить соответствие разрядности процесса и `SQLite.Interop.dll`. В репозитории лежит версия x86.
4. Для проверки вычислений собрать `LiteGLTests` и запустить тесты через Test Explorer. Сценарий тестов копирует базы только в `bin\Debug` и `bin\no_access`. Проверить наличие тестовых баз и `hel.res` в фактическом рабочем каталоге тестов.

### Особенности штатного упаковщика

[Build.exe](Build/Program.cs) вызывает [Build/Common.cs](Build/Common.cs), который увеличивает номер версии, меняет исходники с параметрами доступа и датой Trial, очищает выходные каталоги и удаляет файлы из `OutZip`. Для сохранения версии 2.0.3.20 выбран прямой вызов MSBuild. Для упаковки нужен отдельный рабочий каталог с выделенным пустым `OutZip`.

В `setting.ini` обе команды MSBuild указывают только на `LiteGL.csproj`. Четыре расширения зависят от приложения, поэтому перед упаковкой необходимо собрать их отдельно для каждой конфигурации. Упаковщик ждёт завершения MSBuild, но не проверяет код возврата. Успех каждой сборки следует подтвердить по журналу и наличию свежих файлов.
