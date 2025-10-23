using HowToNotMock.Domain;

namespace HowToNotMock.Tests;

/*
Here we test the behavior through real implementations — not production DBs, but in-memory fakes that behave like real repositories.'

These fake classes (1 generic and one concrete) can be reused across tests.

The fakes are tested in RepositoryContractTests_ForFakes.cs
*/

public class InMemoryRepository<T> : IRepository<T> where T : Entity
{
  private readonly List<T> _items = [];

  public Task<T> GetByIdAsync(int id) => Task.FromResult(_items.FirstOrDefault(x => x.Id == id));
  public Task AddAsync(T entity) { _items.Add(entity); return Task.CompletedTask; }

  public Task<IReadOnlyList<T>> ListAsync()
  {
    return Task.FromResult((IReadOnlyList<T>)_items.ToList());
  }

  public IReadOnlyList<T> Items => _items;
}

public class FakeUriComposer : IUriComposer
{
  private readonly string _baseUrl;

  public FakeUriComposer(string baseUrl)
  {
    _baseUrl = baseUrl;
  }

  public string ComposePicUri(string path)
  {
    return $"{this._baseUrl}/{path}";
  }
}