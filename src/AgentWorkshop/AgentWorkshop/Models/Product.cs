namespace AgentWorkshop.Models;


public sealed record Product(
    int Id,
    string Name,
    string Category,
    string MetaName,
    decimal Price,
    int Stock,
    string Description
);