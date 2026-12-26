# Отчёт по практическому занятию 3

## 7.1 Номер и название практического занятия

**Практическое занятие № 3:** Проектирование и публикация .NET-библиотеки с CI/CD

- **ПМ.02:** Осуществление интеграции программных модулей для компьютерных систем
- **МДК 02.02:** Инструментальные средства разработки программного обеспечения
- **Специальность:** 09.02.07 Информационные системы и программирование
- **Организация:** ГБПОУ НСО «Новосибирский авиационный технический колледж имени Б.С. Галущака»

---

## 7.2 Цели практического занятия

- Освоить проектирование .NET-библиотеки классов (`Todo.Core`) и отдельного проекта модульного тестирования (`Todo.Core.Tests`, xUnit).
- Применить систему контроля версий Git по модели **GitHub Flow** (feature-ветки, частые коммиты, merge-коммиты в `master`).
- Реализовать автоматическую сборку, тестирование и упаковку NuGet-пакета (`.nupkg`) с помощью GitHub Actions (CI).
- Настроить автоматическую публикацию пакета в GitHub Packages при успешном прохождении CI (CD).
- Выполнить самостоятельное задание: добавить JSON-персистенцию списка задач (`Save`/`Load` через `System.Text.Json`) и покрыть её unit-тестами.
- Подготовить `README.md` с инструкцией по подключению пакета через NuGet и использованию библиотеки.

---

## 7.3 Ход выполнения работы

### 1. Структура проекта

Создано решение `TodoSolution.sln` (.NET 8.0) со следующей структурой:

```text
TodoSolution/
├── .github/
│   └── workflows/
│       ├── ci.yml
│       └── publish-package.yml
├── Todo.Core/
│   ├── Todo.Core.csproj
│   ├── TodoItem.cs
│   └── TodoList.cs
├── Todo.Core.Tests/
│   ├── Todo.Core.Tests.csproj
│   ├── TodoListTests.cs
│   └── TodoListPersistenceTests.cs
├── .gitignore
├── TodoSolution.sln
├── README.md
└── REPORT.md
```

### 2. Ветвление GitHub Flow (ветки, коммиты и слияния)

Работа велась по модели GitHub Flow от ветки `master`:

1. `Initial commit: solution structure` — инициализация решения, `.gitignore`, проектов `Todo.Core` и `Todo.Core.Tests`.
2. Ветка `feat/todo-library`:
   - `add TodoItem model`
   - `add TodoList class`
   - `add unit tests for Todo.Core`
   - слияние в `master` (`--no-ff`)
3. Ветка `feat/actions`:
   - `configure NuGet package metadata in Todo.Core.csproj` (`v0.1.0`)
   - `add CI workflow` (`.github/workflows/ci.yml`)
   - слияние в `master` (`--no-ff`)
4. Ветка `feat/github-packages`:
   - `add publish-package CD workflow and bump version to 0.2.0` (`.github/workflows/publish-package.yml`)
   - слияние в `master` (`--no-ff`)
5. Ветка `feat/json-persistence` (самостоятельное задание):
   - `implement JSON Save and Load persistence`
   - `add unit tests for JSON persistence`
   - `bump version to 0.3.0 for JSON persistence`
   - слияние в `master` (`--no-ff`)
6. Ветка `docs/readme-and-report`:
   - `add README.md and link it in NuGet package`
   - `add practice 3 report`
   - слияние в `master` (`--no-ff`)

### 3. Код библиотеки и тестов

#### `Todo.Core/Todo.Core.csproj`

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <GeneratePackageOnBuild>false</GeneratePackageOnBuild>
    <PackageId>Todo.Core</PackageId>
    <Version>0.3.0</Version>
    <Authors>VladGrevtsov07</Authors>
    <Company>io.natk</Company>
    <Description>Simple Todo core library (for practice)</Description>
    <PackageRequireLicenseAcceptance>false</PackageRequireLicenseAcceptance>
    <RepositoryUrl>https://github.com/VladGrevtsov07/TodoSolution</RepositoryUrl>
    <RepositoryType>git</RepositoryType>
    <PackageReadmeFile>README.md</PackageReadmeFile>
  </PropertyGroup>

  <ItemGroup>
    <None Include="..\README.md" Pack="true" PackagePath="\" />
  </ItemGroup>

</Project>
```

#### `Todo.Core/TodoItem.cs`

Модель задачи с валидацией названия, методами `MarkDone()`, `MarkUndone()`, `Rename(string newTitle)`, а также атрибутами `[JsonInclude]` и `[JsonConstructor]` для корректной сериализации/десериализации `{ get; private set; }` свойств через `System.Text.Json`.

```csharp
using System.Text.Json.Serialization;

namespace Todo.Core;

public class TodoItem
{
    [JsonInclude]
    public Guid Id { get; private set; } = Guid.NewGuid();

    [JsonInclude]
    public string Title { get; private set; } = string.Empty;

    [JsonInclude]
    public bool IsDone { get; private set; }

    [JsonConstructor]
    private TodoItem()
    {
    }

    public TodoItem(string title)
    {
        if (title is null)
        {
            throw new ArgumentNullException(nameof(title));
        }

        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Title required.", nameof(title));
        }

        Title = title.Trim();
    }

    public void MarkDone() => IsDone = true;

    public void MarkUndone() => IsDone = false;

    public void Rename(string newTitle)
    {
        if (string.IsNullOrWhiteSpace(newTitle))
        {
            throw new ArgumentException("Title required.", nameof(newTitle));
        }

        Title = newTitle.Trim();
    }
}
```

#### `Todo.Core/TodoList.cs`

Класс списка задач с операциями `Add`, `Remove`, `MarkDone`, `MarkUndone`, `Find` и методами самостоятельного задания `Save(string path)` и `Load(string path)` (сериализует `IReadOnlyList<TodoItem>`).

```csharp
using System.Text.Json;

namespace Todo.Core;

public class TodoList
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    private readonly List<TodoItem> _items = new();

    public IReadOnlyList<TodoItem> Items => _items.AsReadOnly();

    public int Count => _items.Count;

    public TodoItem Add(string title)
    {
        var item = new TodoItem(title);
        _items.Add(item);
        return item;
    }

    public bool Remove(Guid id) => _items.RemoveAll(i => i.Id == id) > 0;

    public bool MarkDone(Guid id)
    {
        var item = _items.FirstOrDefault(i => i.Id == id);
        if (item is null)
        {
            return false;
        }

        item.MarkDone();
        return true;
    }

    public bool MarkUndone(Guid id)
    {
        var item = _items.FirstOrDefault(i => i.Id == id);
        if (item is null)
        {
            return false;
        }

        item.MarkUndone();
        return true;
    }

    public IEnumerable<TodoItem> Find(string substring) =>
        _items.Where(i => i.Title.Contains(substring ?? string.Empty, StringComparison.OrdinalIgnoreCase));

    public void Save(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        var directory = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var json = JsonSerializer.Serialize(Items, JsonOptions);
        File.WriteAllText(path, json);
    }

    public void Load(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        if (!File.Exists(path))
        {
            throw new FileNotFoundException("Todo list JSON file not found.", path);
        }

        var json = File.ReadAllText(path);
        var loadedItems = JsonSerializer.Deserialize<List<TodoItem>>(json, JsonOptions);

        _items.Clear();
        if (loadedItems is not null)
        {
            _items.AddRange(loadedItems);
        }
    }
}
```

#### Тесты (`Todo.Core.Tests`)

- `TodoListTests.cs` — 11 тестов на добавление (с `Trim`, `null`, пустыми строками), удаление (по существующему и неизвестному `Id`), `MarkDone`/`MarkUndone`, `Rename` и поиск `Find` без учёта регистра.
- `TodoListPersistenceTests.cs` — 7 тестов на сохранение и загрузку JSON (сохранение `Id`, `Title`, `IsDone`, замена старого списка, пустой список, создание отсутствующей директории, исключения при отсутствии файла и некорректном пути).

Результат локального запуска `dotnet test --no-build -c Release --verbosity normal`:

- **Всего тестов:** 18
- **Пройдено:** 18
- **Ошибок:** 0

Результат локальной упаковки `dotnet pack Todo.Core/Todo.Core.csproj --no-build -c Release -o ./artifacts`:

- Успешно создан пакет `artifacts/Todo.Core.0.3.0.nupkg` (без предупреждений, с включённым `README.md`).

### 4. Конфигурация GitHub Actions workflows

#### `.github/workflows/ci.yml`

```yaml
name: CI / Build & Test

on:
  push:
    branches: [ master ]
  pull_request:
    branches: [ master ]

jobs:
  build:
    runs-on: ubuntu-latest
    steps:
      - name: Checkout
        uses: actions/checkout@v4

      - name: Setup .NET
        uses: actions/setup-dotnet@v4
        with:
          dotnet-version: '8.0.x'

      - name: Cache NuGet packages
        uses: actions/cache@v4
        with:
          path: ~/.nuget/packages
          key: ${{ runner.os }}-nuget-${{ hashFiles('**/*.csproj', '**/packages.lock.json') }}
          restore-keys: |
            ${{ runner.os }}-nuget-

      - name: Restore
        run: dotnet restore

      - name: Build
        run: dotnet build --no-restore -c Release

      - name: Test
        run: dotnet test --no-build -c Release --verbosity normal

      - name: Pack
        run: dotnet pack Todo.Core/Todo.Core.csproj -c Release -o ./artifacts
```

#### `.github/workflows/publish-package.yml`

```yaml
name: Publish package to GitHub Packages

on:
  workflow_run:
    workflows: ["CI / Build & Test"]
    types:
      - completed

jobs:
  publish:
    if: ${{ github.event.workflow_run.conclusion == 'success' && github.event.workflow_run.event == 'push' && github.event.workflow_run.head_branch == 'master' }}
    runs-on: ubuntu-latest
    permissions:
      contents: read
      packages: write
    steps:
      - name: Checkout
        uses: actions/checkout@v4
        with:
          ref: ${{ github.event.workflow_run.head_sha }}

      - name: Setup .NET
        uses: actions/setup-dotnet@v4
        with:
          dotnet-version: '8.0.x'

      - name: Restore
        run: dotnet restore

      - name: Build (Release)
        run: dotnet build -c Release --no-restore

      - name: Pack
        run: dotnet pack Todo.Core/Todo.Core.csproj -c Release -o ./artifacts

      - name: List artifacts
        run: ls -la ./artifacts || true

      - name: Push package to GitHub Packages (NuGet)
        run: dotnet nuget push ./artifacts/*.nupkg --source "https://nuget.pkg.github.com/${{ github.repository_owner }}/index.json" --api-key ${{ secrets.GITHUB_TOKEN }} --skip-duplicate
```

### 5. Ссылка на опубликованный пакет в GitHub Packages

- **Репозиторий:** `https://github.com/VladGrevtsov07/TodoSolution`
- **GitHub Actions:** `https://github.com/VladGrevtsov07/TodoSolution/actions`
- **Пакет NuGet (GitHub Packages):** `https://github.com/VladGrevtsov07/TodoSolution/packages` (появится автоматически после создания репозитория на GitHub и выполнения `git push -u origin master` / прохождения workflow `CI / Build & Test` и `Publish package to GitHub Packages`).

---

## 7.4 Краткий вывод по проделанной работе

В ходе практического занятия была спроектирована и реализована .NET 8.0 библиотека классов `Todo.Core` с отдельным проектом модульных тестов `Todo.Core.Tests` на xUnit. Реализована вся базовая функциональность списка задач (`Add`, `Remove`, `MarkDone`, `MarkUndone`, `Rename`, `Find`), а также самостоятельное задание — сохранение и загрузка списка задач в/из JSON с помощью `System.Text.Json`. Все 18 модульных тестов успешно пройдены, сформирован NuGet-пакет `Todo.Core.0.3.0.nupkg` со встроенным `README.md`. Репозиторий ведётся по модели GitHub Flow с отдельными feature-ветками, осмысленными коммитами и merge-коммитами в `master`. Подготовлены два workflow GitHub Actions для CI (`restore`, `build`, `test`, `pack`) и CD (автоматическая публикация `.nupkg` в GitHub Packages после успешного прохождения CI).
