namespace HowToNotMock.Domain;

public abstract class Entity
{
  public int Id { get; set; }

}

public class Basket : Entity
{
  public List<BasketItem> Items { get; set; } = new();
}

public class BasketItem : Entity
{
  public int Quantity { get; set; }
  public decimal UnitPrice { get; set; }
}

public class CatalogItem : Entity
{
  public string Name { get; set; } = "";
  public decimal Price { get; set; }
}

public class Order : Entity
{
  public List<OrderItem> Items { get; set; } = new();
  public decimal Total => Items.Sum(i => i.UnitPrice * i.Quantity);
  public Address ShippingAddress { get; set; } = new("", "", "");
  public string TrackingUrl { get; set; } = "";
}

public class OrderItem : Entity
{
  public int Quantity { get; set; }
  public decimal UnitPrice { get; set; }
}

public record Address(string Street, string City, string Country);