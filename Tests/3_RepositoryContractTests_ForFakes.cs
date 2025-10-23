using HowToNotMock.Domain;

namespace HowToNotMock.Tests;

// This base class tests our fakes
// Find the test of each repository below
// I have not written tests for FakeUriComposer, but that would be easy to
public abstract class RepositoryContractTests_ForFakes<T> where T : class, new()
{
  protected abstract IRepository<T> CreateRepository();

  [Fact]
  public async Task AddAsync_Should_Persist_Entity()
  {
    var repo = CreateRepository();
    var entity = new T();

    await repo.AddAsync(entity);
    var list = await repo.ListAsync();

    Assert.Contains(entity, list);
  }

  [Fact]
  public async Task GetByIdAsync_Should_Return_Entity_When_It_Exists()
  {
    var repo = CreateRepository();

    // We need to set an Id if it exists.
    var entity = new T();
    var idProp = typeof(T).GetProperty("Id");
    idProp?.SetValue(entity, 123);

    await repo.AddAsync(entity);

    var fetched = await repo.GetByIdAsync(123);

    Assert.NotNull(fetched);
    Assert.Equal(123, (int?)idProp?.GetValue(fetched));
  }
}

// Contract Tests of our fakes
public class FakeBasketRepositoryTests : RepositoryContractTests_ForFakes<Basket>
{
  protected override IRepository<Basket> CreateRepository() => new InMemoryRepository<Basket>();
}
public class FakeCatalogItemRepositoryTests : RepositoryContractTests_ForFakes<CatalogItem>
{
  protected override IRepository<CatalogItem> CreateRepository() => new InMemoryRepository<CatalogItem>();
}
public class FakeOrderRepositoryTests : RepositoryContractTests_ForFakes<Order>
{
  protected override IRepository<Order> CreateRepository() => new InMemoryRepository<Order>();
}