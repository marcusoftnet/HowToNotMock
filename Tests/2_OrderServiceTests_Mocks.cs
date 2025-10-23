using HowToNotMock.Domain;
using Moq;

namespace HowToNotMock.Tests;

public class OrderServiceTests_Mocks
{

  /*
  | Concept              | Mock Version                                  | Non-Mock Version                         |
  | -------------------- | --------------------------------------------- | ---------------------------------------- |
  | **Dependency style** | All mocked (`IRepository`, `IUriComposer`)    | File-system repos + fake URI             |
  | **Confidence**       | High isolation, but tests wiring not behavior | Tests actual logic end-to-end            |
  | **Assertions**       | Mostly verifies *calls*                       | Verifies *state*                         |
  | **Fragility**        | Brittle — breaks if you refactor internals    | Stable — breaks only if behavior changes |
  | **Test runtime**     | Fast                                          | Still fast, but touches file system      |
  */
  [Fact]
  public async Task CreateOrder_WithMocks_Should_Create_Order()
  {
    // Arrange
    var basket = new Basket
    {
      Id = 1,
      Items = new List<BasketItem>
            {
                new() { Id = 42, Quantity = 2, UnitPrice = 10m }
            }
    };
    var catalogItem = new CatalogItem { Id = 42, Name = "Book", Price = 10m };

    var basketRepoMock = new Mock<IRepository<Basket>>();
    basketRepoMock
        .Setup(x => x.GetByIdAsync(1))
        .ReturnsAsync(basket);

    var itemsRepoMock = new Mock<IRepository<CatalogItem>>();
    itemsRepoMock
        .Setup(x => x.ListAsync())
        .ReturnsAsync(new List<CatalogItem> { catalogItem });

    var orderRepoMock = new Mock<IRepository<Order>>();
    Order? capturedOrder = null;
    orderRepoMock
        .Setup(x => x.AddAsync(It.IsAny<Order>()))
        .Callback<Order>(o => capturedOrder = o)
        .Returns(Task.CompletedTask);

    var uriComposerMock = new Mock<IUriComposer>();
    uriComposerMock
        .Setup(x => x.ComposePicUri(It.IsAny<string>()))
        .Returns<string>(path => $"http://mocked.local/{path}");

    var sut = new OrderService(
        basketRepoMock.Object,
        itemsRepoMock.Object,
        orderRepoMock.Object,
        uriComposerMock.Object);

    // Act
    var result = await sut.CreateOrderAsync(1, new Address("Street", "City", "SE"));

    // Assert (interaction-based)
    orderRepoMock.Verify(x => x.AddAsync(It.IsAny<Order>()), Times.Once);
    uriComposerMock.Verify(x => x.ComposePicUri(It.Is<string>(s => s.Contains("orders"))), Times.Once);

    // Assert (state-based)
    Assert.NotNull(result);
    Assert.Equal(20m, result.Total);
    Assert.Equal("http://mocked.local/orders/0/tracking", result.TrackingUrl);
    Assert.NotNull(capturedOrder);
  }

}