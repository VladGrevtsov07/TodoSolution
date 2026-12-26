namespace Todo.Core.Tests;

public class TodoListTests
{
    [Fact]
    public void Add_IncreasesCountAndTrimsTitle()
    {
        var list = new TodoList();

        list.Add("  task  ");

        Assert.Equal(1, list.Count);
        Assert.Equal("task", list.Items.First().Title);
        Assert.False(list.Items.First().IsDone);
    }

    [Fact]
    public void Add_NullTitle_ThrowsArgumentNullException()
    {
        var list = new TodoList();

        Assert.Throws<ArgumentNullException>(() => list.Add(null!));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Add_EmptyOrWhitespaceTitle_ThrowsArgumentException(string title)
    {
        var list = new TodoList();

        Assert.Throws<ArgumentException>(() => list.Add(title));
    }

    [Fact]
    public void Remove_ById_Works()
    {
        var list = new TodoList();
        var item = list.Add("a");

        Assert.True(list.Remove(item.Id));
        Assert.Equal(0, list.Count);
    }

    [Fact]
    public void Remove_UnknownId_ReturnsFalse()
    {
        var list = new TodoList();
        list.Add("a");

        Assert.False(list.Remove(Guid.NewGuid()));
        Assert.Equal(1, list.Count);
    }

    [Fact]
    public void MarkDone_And_MarkUndone_Work()
    {
        var list = new TodoList();
        var item = list.Add("Write tests");

        Assert.True(list.MarkDone(item.Id));
        Assert.True(item.IsDone);

        Assert.True(list.MarkUndone(item.Id));
        Assert.False(item.IsDone);
    }

    [Fact]
    public void MarkDone_UnknownId_ReturnsFalse()
    {
        var list = new TodoList();

        Assert.False(list.MarkDone(Guid.NewGuid()));
        Assert.False(list.MarkUndone(Guid.NewGuid()));
    }

    [Fact]
    public void Rename_UpdatesTrimmedTitle()
    {
        var item = new TodoItem("Old title");

        item.Rename("  New title  ");

        Assert.Equal("New title", item.Title);
    }

    [Fact]
    public void Rename_EmptyTitle_ThrowsArgumentException()
    {
        var item = new TodoItem("Old title");

        Assert.Throws<ArgumentException>(() => item.Rename("   "));
    }

    [Fact]
    public void Find_ReturnsMatchesCaseInsensitive()
    {
        var list = new TodoList();
        list.Add("Buy milk");
        list.Add("Read book");

        var found = list.Find("buy").ToList();

        Assert.Single(found);
        Assert.Equal("Buy milk", found[0].Title);
    }
}
