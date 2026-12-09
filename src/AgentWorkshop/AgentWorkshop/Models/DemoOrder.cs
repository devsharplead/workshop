namespace AgentWorkshop.Models;


public sealed record DemoOrder(
    int Id,
    string CustomerName,
    int ProductId,
    string ProductName,
    int Quantity,
    decimal TotalPrice,
    string Status,
    DateTime CreatedAt
);

