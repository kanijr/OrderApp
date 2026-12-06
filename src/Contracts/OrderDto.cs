namespace OrderApp.Contracts;

public sealed record OrderDto(
    string Id,
    string CustomerId,
    DateTimeOffset CreatedAt,
    string Status,
    IReadOnlyList<OrderLineDto> Lines,
    decimal Total
);

public sealed record OrderLineDto(
    string ProductId,
    string Name,
    decimal Price,
    int Quantity,
    decimal Total
);

public sealed record OrderTotalDto(
    string Id,
    decimal Total
);