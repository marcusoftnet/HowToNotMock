using HowToNotMock.Domain;
using Moq;

namespace HowToNotMock.Tests;

public partial class OrderServiceTests_Fakes
{



  /*
  ✅ Pros:
  - Tests the real behavior (end-to-end within the domain).
  - Catches integration issues between repositories.
  - No brittle mocks.

  ❌ Cons:
  - Slightly heavier to set up (you need small in-memory implementations).
  - If repositories have side effects (SQL, external systems), you’ll need to isolate those anyway.
*/


  [Fact]
  public async Task CreateOrder_WitFakes_Should_Create_Order()
  {
    // Arrange the System under test
    var basketRepoFake = new InMemoryRepository<Basket>();
    var itemsRepoFake = new InMemoryRepository<CatalogItem>();
    var orderRepoFake = new InMemoryRepository<Order>();
    var uriComposerFake = new FakeUriComposer("http://faked.local");
    var sut = new OrderService(
            basketRepoFake,
            itemsRepoFake,
            orderRepoFake,
            uriComposerFake);

    // Setup data for test in fakes
    var basket = new Basket
    {
      Id = 1,
      Items = [new BasketItem { Id = 42, Quantity = 2, UnitPrice = 10m }]
    };
    await basketRepoFake.AddAsync(basket);

    var catalogItem = new CatalogItem { Id = 42, Name = "Book", Price = 10m };
    await itemsRepoFake.AddAsync(catalogItem);

    // Act
    var result = await sut.CreateOrderAsync(1, new Address("Street", "City", "SE"));

    // Assert
    Assert.NotNull(result);
    Assert.Equal(20m, result.Total);
    Assert.Equal("http://faked.local/orders/0/tracking", result.TrackingUrl);
    Assert.Contains(result, orderRepoFake.Items);
  }
}