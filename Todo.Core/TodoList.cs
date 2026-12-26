namespace Todo.Core;

public class TodoList
{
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
}
