using System.Text.Json;

namespace HowToNotMock.Domain;

public class FileRepository<T> : IRepository<T> where T : class
{
  private readonly string _filePath;
  private readonly List<T> _items = new();

  public FileRepository(string filePath)
  {
    _filePath = filePath;
    if (File.Exists(_filePath))
    {
      var json = File.ReadAllText(_filePath);
      var loaded = JsonSerializer.Deserialize<List<T>>(json);
      if (loaded != null) _items = loaded;
    }
  }

  public Task<T?> GetByIdAsync(int id)
  {
    var prop = typeof(T).GetProperty("Id");
    var match = _items.FirstOrDefault(x => (int?)prop?.GetValue(x)! == id);
    return Task.FromResult(match);
  }

  public Task AddAsync(T entity)
  {
    _items.Add(entity);
    Persist();
    return Task.CompletedTask;
  }

  public Task<IReadOnlyList<T>> ListAsync()
      => Task.FromResult((IReadOnlyList<T>)_items.ToList());

  private void Persist()
  {
    var json = JsonSerializer.Serialize(_items, new JsonSerializerOptions { WriteIndented = true });
    File.WriteAllText(_filePath, json);
  }
}