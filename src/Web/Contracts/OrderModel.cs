namespace Web.Contracts;

public sealed class OrderModel
{
  public string Id { get; set; } = "";
  public string CustomerId { get; set; } = "";
  public DateTimeOffset CreatedAt { get; set; }
  public string Status { get; set; } = "";
  public List<OrderLineModel> Lines { get; set; } = [];
  public decimal Total { get; set; }
}

public sealed class OrderLineModel
{
  public string ProductId { get; set; } = "";
  public string Name { get; set; } = "";
  public decimal Price { get; set; }
  public int Quantity { get; set; }
  public decimal Total { get; set; }
}