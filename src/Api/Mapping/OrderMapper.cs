using Core.Domain;
using OrderApp.Contracts;

namespace Api.Mapping;

public static class OrderMapper
{
  public static OrderDto ToDto(Order order) => new(
      order.Id,
      order.CustomerId,
      order.CreatedAt,
      order.Status.ToString(),

      order.Lines.Select(line => new OrderLineDto(
          line.ProductId,
          line.Name,
          line.Price,
          line.Quantity,
          line.Total
      )).ToList(),

      order.Total
  );
}