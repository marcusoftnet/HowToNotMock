using HowToNotMock.Domain;

namespace HowToNotMock.Tests;

public class OrderServiceTests
{
  /*
  Yes this would fail.
  Because EvilUriComposer always throws, which represents that it CANNOT be created in a test
  The test also contains a lot of other smells, since it is using the file system (IO),
  */
  [Fact(Skip = "This test would fail since it is using IO and un-testable version of dependencies")]
  public async Task CreateOrder_Fails_When_Using_Real_Implementations()
  {
    // Arrange
    var basePath = Path.Combine(Path.GetTempPath(), "HowToNotMock");
    Directory.CreateDirectory(basePath);

    var basketRepo = new FileRepository<Basket>(Path.Combine(basePath, "baskets.json"));
    var itemRepo = new FileRepository<CatalogItem>(Path.Combine(basePath, "items.json"));
    var orderRepo = new FileRepository<Order>(Path.Combine(basePath, "orders.json"));
    var evilUriComposer = new EvilUriComposer();

    var basket = new Basket { Id = 1, Items = new() { new BasketItem { Id = 42, Quantity = 2, UnitPrice = 10m } } };
    var item = new CatalogItem { Id = 42, Name = "Book", Price = 10m };

    await basketRepo.AddAsync(basket);
    await itemRepo.AddAsync(item);

    var sut = new OrderService(basketRepo, itemRepo, orderRepo, evilUriComposer);

    // Act
    var order = await sut.CreateOrderAsync(1, new Address("Street", "City", "SE"));

    // Assert
    Assert.Equal(20m, order.Total);
    var allOrders = await orderRepo.ListAsync();
    Assert.Contains(allOrders, o => o.Total == 20m);
  }


}