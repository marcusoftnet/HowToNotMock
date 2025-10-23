using HowToNotMock.Domain;
using static HowToNotMock.Tests.OrderServiceTests_Fakes;

namespace HowToNotMock.Tests;

public class OrderServiceTests_FunctionalCore_ImperativeShell
{
  /*
  This is a true unit test — no file system, no mocks, no async, no side effects.
It runs instantly and is immune to refactors in infrastructure code.



  Why this pattern rocks
  - Super fast: 95% of logic covered by pure tests.
  - Super safe: real dependencies verified by contract tests.
  - Super maintainable: service logic is trivial and easy to read.
  - No mocks: you don’t need them, because logic and effects are cleanly separated.  We do need a fake for that pesky URIComposer though
  */
  [Fact]
  public void CreateOrder_Should_Create_Order_From_Basket_And_Items()
  {
    // Arrange only the data
    var basket = new Basket
    {
      Id = 1,
      Items = new List<BasketItem> { new() { Id = 42, Quantity = 2, UnitPrice = 0 } }
    };

    var catalogItems = new List<CatalogItem> { new() { Id = 42, Name = "Book", Price = 10m } };
    var uriComposer = new FakeUriComposer("https://functional.core");

    // Act
    // Look ma, no await
    var order = OrderCreator.CreateOrder(basket, catalogItems, new Address("A", "B", "C"), uriComposer);

    // Assert
    Assert.Equal(20m, order.Total);
    Assert.Equal("https://functional.core/orders/0/tracking", order.TrackingUrl);
    Assert.Equal("A", order.ShippingAddress.Street);
  }

  [Fact]
  public async Task CreateOrderAsync_Should_Save_Order_To_Repository()
  {
    // Arrange
    var basketRepo = new InMemoryRepository<Basket>();
    var itemRepo = new InMemoryRepository<CatalogItem>();
    var orderRepo = new InMemoryRepository<Order>();
    var uriComposer = new FakeUriComposer("https://imperative.shell");
    var sut = new OrderService(basketRepo, itemRepo, orderRepo, uriComposer);

    // Arrange data
    var basket = new Basket { Id = 1, Items = new() { new BasketItem { Id = 1, Quantity = 1, UnitPrice = 10m } } };
    await basketRepo.AddAsync(basket);

    var item = new CatalogItem { Id = 1, Name = "Book", Price = 10m };
    await itemRepo.AddAsync(item);

    // act
    var result = await sut.CreateOrderAsync(1, new Address("X", "Y", "Z"));

    // assert
    Assert.Equal(10m, result.Total);
    Assert.Contains(result, orderRepo.Items);
  }

}