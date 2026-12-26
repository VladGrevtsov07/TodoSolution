namespace Todo.Core.Tests;

public class TodoListPersistenceTests : IDisposable
{
    private readonly string _tempDir;

    public TodoListPersistenceTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), $"TodoCoreTests_{Guid.NewGuid():N}");
        Directory.CreateDirectory(_tempDir);
    }

    public void Dispose()
    {
        if (Directory.Exists(_tempDir))
        {
            Directory.Delete(_tempDir, recursive: true);
        }
    }

    [Fact]
    public void SaveAndLoad_PreservesIdsTitlesAndDoneState()
    {
        var filePath = Path.Combine(_tempDir, "todos.json");
        var source = new TodoList();
        var first = source.Add("Buy milk");
        var second = source.Add("Read book");
        second.MarkDone();

        source.Save(filePath);

        var loaded = new TodoList();
        loaded.Load(filePath);

        Assert.Equal(2, loaded.Count);
        Assert.Equal(first.Id, loaded.Items[0].Id);
        Assert.Equal("Buy milk", loaded.Items[0].Title);
        Assert.False(loaded.Items[0].IsDone);

        Assert.Equal(second.Id, loaded.Items[1].Id);
        Assert.Equal("Read book", loaded.Items[1].Title);
        Assert.True(loaded.Items[1].IsDone);
    }

    [Fact]
    public void Load_ReplacesExistingItems()
    {
        var filePath = Path.Combine(_tempDir, "replace.json");
        var saved = new TodoList();
        saved.Add("Saved task");
        saved.Save(filePath);

        var target = new TodoList();
        target.Add("Old task 1");
        target.Add("Old task 2");

        target.Load(filePath);

        Assert.Single(target.Items);
        Assert.Equal("Saved task", target.Items[0].Title);
    }

    [Fact]
    public void SaveAndLoad_EmptyList_Works()
    {
        var filePath = Path.Combine(_tempDir, "empty.json");
        var source = new TodoList();
        source.Save(filePath);

        var target = new TodoList();
        target.Add("Will be cleared");
        target.Load(filePath);

        Assert.Equal(0, target.Count);
    }

    [Fact]
    public void Save_CreatesMissingDirectory()
    {
        var filePath = Path.Combine(_tempDir, "nested", "dir", "todos.json");
        var list = new TodoList();
        list.Add("Nested save");

        list.Save(filePath);

        Assert.True(File.Exists(filePath));
    }

    [Fact]
    public void Load_MissingFile_ThrowsFileNotFoundException()
    {
        var filePath = Path.Combine(_tempDir, "does-not-exist.json");
        var list = new TodoList();

        Assert.Throws<FileNotFoundException>(() => list.Load(filePath));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void SaveAndLoad_InvalidPath_ThrowsArgumentException(string path)
    {
        var list = new TodoList();

        Assert.Throws<ArgumentException>(() => list.Save(path));
        Assert.Throws<ArgumentException>(() => list.Load(path));
    }
}
