namespace HowToNotMock.Domain;


public static class OrderCreator
{
  public static Order CreateOrder(
      Basket basket,
      IEnumerable<CatalogItem> catalogItems,
      Address shippingAddress,
      IUriComposer uriComposer)
  {
    if (basket is null) throw new ArgumentNullException(nameof(basket));
    if (catalogItems is null) throw new ArgumentNullException(nameof(catalogItems));

    var order = new Order
    {
      ShippingAddress = shippingAddress
    };

    foreach (var basketItem in basket.Items)
    {
      var item = catalogItems.FirstOrDefault(i => i.Id == basketItem.Id)
          ?? throw new InvalidOperationException($"Catalog item {basketItem.Id} not found");

      order.Items.Add(new OrderItem
      {
        Id = item.Id,
        Quantity = basketItem.Quantity,
        UnitPrice = item.Price
      });
    }

    order.TrackingUrl = uriComposer.ComposePicUri($"orders/{order.Id}/tracking");
    return order;
  }
}

public class OrderService_FunctionalCore
{
  private readonly IRepository<Basket> basketRepository;
  private readonly IRepository<CatalogItem> itemsRepository;
  private readonly IRepository<Order> orderRepository;
  private readonly IUriComposer uriComposer;

  public OrderService_FunctionalCore(
      IRepository<Basket> basketRepository,
      IRepository<CatalogItem> itemsRepository,
      IRepository<Order> orderRepository,
      IUriComposer uriComposer)
  {
    this.basketRepository = basketRepository;
    this.itemsRepository = itemsRepository;
    this.orderRepository = orderRepository;
    this.uriComposer = uriComposer;
  }

  public async Task<Order> CreateOrderAsync(int basketId, Address shippingAddress)
  {
    var basket = await basketRepository.GetByIdAsync(basketId)
        ?? throw new ArgumentException($"Basket {basketId} not found");

    var items = await itemsRepository.ListAsync();

    var order = OrderCreator.CreateOrder(basket, items, shippingAddress, uriComposer);

    await orderRepository.AddAsync(order);
    return order;
  }
}