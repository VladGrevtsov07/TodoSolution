# Todo.Core

Библиотека классов .NET 8.0 для управления списком задач с поддержкой сериализации/десериализации в JSON (`System.Text.Json`), покрытая unit-тестами xUnit и настроенным CI/CD через GitHub Actions и GitHub Packages (NuGet).

## Структура решения

```text
TodoSolution/
├── .github/workflows/
│   ├── ci.yml                   # CI: restore, build, test, pack
│   └── publish-package.yml      # CD: публикация .nupkg в GitHub Packages
├── Todo.Core/
│   ├── Todo.Core.csproj         # Настройки пакета NuGet (v0.3.0)
│   ├── TodoItem.cs              # Модель задачи
│   └── TodoList.cs              # Список задач + JSON Save/Load
├── Todo.Core.Tests/
│   ├── Todo.Core.Tests.csproj   # Тестовый проект xUnit
│   ├── TodoListTests.cs         # Unit-тесты базовых операций
│   └── TodoListPersistenceTests.cs # Unit-тесты JSON-персистенции
├── TodoSolution.sln
├── README.md
└── REPORT.md                    # Отчёт по практическому занятию 3
```

## Возможности библиотеки

- **`TodoItem`**: `Id`, `Title`, `IsDone`, `MarkDone()`, `MarkUndone()`, `Rename(string newTitle)` (с валидацией входных данных).
- **`TodoList`**: `Items`, `Count`, `Add(string title)`, `Remove(Guid id)`, `MarkDone(Guid id)`, `MarkUndone(Guid id)`, `Find(string substring)`.
- **JSON-персистенция**: `Save(string path)` и `Load(string path)` на базе `System.Text.Json` с сохранением `Id`, `Title` и `IsDone`.

## Подключение пакета из GitHub Packages (NuGet)

### 1. Через .NET CLI

Добавьте источник GitHub Packages (для приватного пакета потребуется Personal Access Token с правом `read:packages`):

```bash
dotnet nuget add source "https://nuget.pkg.github.com/VladGrevtsov07/index.json" \
  --name github \
  --username VladGrevtsov07 \
  --password <YOUR_GITHUB_PAT> \
  --store-password-in-clear-text
```

Установите пакет в свой проект:

```bash
dotnet add package Todo.Core --version 0.3.0 --source github
```

### 2. Через `nuget.config`

```xml
<?xml version="1.0" encoding="utf-8"?>
<configuration>
  <packageSources>
    <clear />
    <add key="nuget.org" value="https://api.nuget.org/v3/index.json" />
    <add key="github" value="https://nuget.pkg.github.com/VladGrevtsov07/index.json" />
  </packageSources>
  <packageSourceCredentials>
    <github>
      <add key="Username" value="VladGrevtsov07" />
      <add key="ClearTextPassword" value="%GITHUB_TOKEN%" />
    </github>
  </packageSourceCredentials>
</configuration>
```

### 3. В Visual Studio

1. Откройте **Tools → Options → NuGet Package Manager → Package Sources**.
2. Добавьте источник `GitHubPackages` с URL:
   `https://nuget.pkg.github.com/VladGrevtsov07/index.json`
3. В **Manage NuGet Packages → Browse** выберите `GitHubPackages` и установите `Todo.Core`.
4. При запросе учётных данных укажите свой логин GitHub и PAT (`read:packages`).

## Пример использования

```csharp
using Todo.Core;

var todoList = new TodoList();

var milk = todoList.Add("Buy milk");
var book = todoList.Add("Read book");

todoList.MarkDone(milk.Id);
book.Rename("Read Clean Code");

var found = todoList.Find("clean").ToList();
Console.WriteLine($"Найдено: {found.Count}");

// Сохранение в JSON
todoList.Save("todos.json");

// Загрузка из JSON
var restored = new TodoList();
restored.Load("todos.json");
Console.WriteLine($"Загружено задач: {restored.Count}");
```

## Локальная сборка, тесты и упаковка

```bash
dotnet restore
dotnet build --no-restore -c Release
dotnet test --no-build -c Release --verbosity normal
dotnet pack Todo.Core/Todo.Core.csproj --no-build -c Release -o ./artifacts
```

## CI/CD (GitHub Actions)

1. **`CI / Build & Test`** (`.github/workflows/ci.yml`) — запускается на `push` и `pull_request` в ветку `master`:
   - `actions/checkout@v4`
   - `actions/setup-dotnet@v4` (.NET `8.0.x`)
   - кеширование `~/.nuget/packages`
   - `restore` → `build` → `test` → `pack`
2. **`Publish package to GitHub Packages`** (`.github/workflows/publish-package.yml`) — запускается через `workflow_run` **только после успешного** завершения CI на `push` в `master`:
   - собирает пакет в конфигурации `Release`
   - публикует `.nupkg` в GitHub Packages с помощью `${{ secrets.GITHUB_TOKEN }}` и флага `--skip-duplicate`.

## Ссылки

- Репозиторий: `https://github.com/VladGrevtsov07/TodoSolution`
- GitHub Actions: `https://github.com/VladGrevtsov07/TodoSolution/actions`
- GitHub Packages: `https://github.com/VladGrevtsov07/TodoSolution/packages`
