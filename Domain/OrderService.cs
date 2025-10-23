namespace HowToNotMock.Domain;

public class OrderService
{
  private readonly IRepository<Basket> basketRepository;
  private readonly IRepository<CatalogItem> itemsRepository;
  private readonly IRepository<Order> orderRepository;
  private readonly IUriComposer uriComposer;

  public OrderService(IRepository<Basket> basketRepository,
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

    var allItems = await itemsRepository.ListAsync();
    var order = new Order { ShippingAddress = shippingAddress };

    foreach (var basketItem in basket.Items)
    {
      var item = allItems.FirstOrDefault(i => i.Id == basketItem.Id)
          ?? throw new InvalidOperationException($"Catalog item {basketItem.Id} not found");

      order.Items.Add(new OrderItem
      {
        Id = item.Id,
        Quantity = basketItem.Quantity,
        UnitPrice = item.Price
      });
    }

    // Use the URI composer (this will make the test fail!)
    order.TrackingUrl = uriComposer.ComposePicUri($"orders/{order.Id}/tracking");

    await orderRepository.AddAsync(order);
    return order;
  }

}