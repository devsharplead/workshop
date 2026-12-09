using AgentWorkshop.Models;


namespace AgentWorkshop.Data;

public sealed class InMemoryStore
{
    private readonly object _sync = new();

    private readonly List<Product> _products =
    [
        new(
            1,
            "Lenovo ThinkPad E16",
            "Laptop",
            "لپ‌تاپ‌",
            65000000,
            10,
            "16-inch business laptop"
        ),

        new(
            2,
            "Dell Inspiron 15",
            "Laptop",
              "لپ‌تاپ‌",
            48000000,
            8,
            "15-inch everyday laptop"
        ),

        new(
            3,
            "Logitech MX Master 3S",
            "Accessories",
             "اکسسوری",
            6500000,
            15,
            "Wireless ergonomic mouse"
        ),

        new(
            4,
            "Apple AirPods Pro",
            "Accessories",
             "اکسسوری",
            12000000,
            5,
            "Wireless noise cancelling earbuds"
        )
    ];

    private readonly List<DemoOrder> _orders =
    [
        new(
            1001,
            "Ali Ahmadi",
            1,
            "Lenovo ThinkPad E16",
            1,
            65000000,
            "در حال آماده‌سازی",
            DateTime.UtcNow.AddDays(-1)
        ),

        new(
            1002,
            "Sara Mohammadi",
            3,
            "Logitech MX Master 3S",
            2,
            13000000,
            "ارسال شده",
            DateTime.UtcNow.AddDays(-2)
        )
    ];

    private int _nextOrderId = 1002;

    public IReadOnlyList<Product> GetProducts()
    {
        lock (_sync)
        {
            return _products.ToArray();
        }
    }

    public IReadOnlyList<DemoOrder> GetOrders()
    {
        lock (_sync)
        {
            return [.. _orders];
        }
    }

    public string SearchProducts(string keyword)
    {
        lock (_sync)
        {
            var result = _products
                .Where(p =>
                    string.IsNullOrWhiteSpace(keyword) ||
                    p.Name.Contains(
                        keyword,
                        StringComparison.OrdinalIgnoreCase
                    )
                     ||
                    p.MetaName.Contains(
                        keyword,
                        StringComparison.OrdinalIgnoreCase
                    )
                    ||
                    p.Category.Contains(
                        keyword,
                        StringComparison.OrdinalIgnoreCase
                    ))
                .ToList();

            if (result.Count == 0)
                return "No products found.";

            return string.Join(
                "\n",
                result.Select(p =>
                    $"ID: {p.Id}, Name: {p.Name}, " +
                    $"Price: {p.Price:N0} Toman, " +
                    $"Stock: {p.Stock}, " +
                    $"Description: {p.Description}")
            );
        }
    }

    public string GetOrderStatus(int orderId)
    {
        lock (_sync)
        {
            var order = _orders.FirstOrDefault(
                x => x.Id == orderId
            );

            if (order is null)
                return $"Order {orderId} was not found.";

            return
                $"Order ID: {order.Id}\n" +
                $"Customer: {order.CustomerName}\n" +
                $"Product: {order.ProductName}\n" +
                $"Quantity: {order.Quantity}\n" +
                $"Total: {order.TotalPrice:N0} Toman\n" +
                $"Status: {order.Status}";
        }
    }
    public string GetOrders(int orderId)
    {
        lock (_sync)
        {
            var order = _orders.FirstOrDefault(
                x => x.Id == orderId
            );

            if (order is null)
                return $"Order {orderId} was not found.";

            return
                $"Order ID: {order.Id}\n" +
                $"Customer: {order.CustomerName}\n" +
                $"Product: {order.ProductName}\n" +
                $"Quantity: {order.Quantity}\n" +
                $"Total: {order.TotalPrice:N0} Toman\n" +
                $"Status: {order.Status}";
        }
    }

    public string CreateDemoOrder(
        string customerName,
        int productId,
        int quantity)
    {
        lock (_sync)
        {
            if (string.IsNullOrWhiteSpace(customerName))
                return "Customer name is required.";

            if (quantity <= 0)
                return "Quantity must be greater than zero.";

            var index = _products.FindIndex(
                p => p.Id == productId
            );

            if (index < 0)
                return "Product not found.";

            var product = _products[index];

            if (product.Stock < quantity)
                return "Not enough inventory.";

            var totalPrice = product.Price * quantity;

            var order = new DemoOrder(
                ++_nextOrderId,
                customerName,
                product.Id,
                product.Name,
                quantity,
                totalPrice,
                "ثبت آزمایشی",
                DateTime.UtcNow
            );

            _products[index] = product with
            {
                Stock = product.Stock - quantity
            };

            _orders.Add(order);

            return
                $"Demo order created successfully.\n" +
                $"Order ID: {order.Id}\n" +
                $"Customer: {order.CustomerName}\n" +
                $"Product: {order.ProductName}\n" +
                $"Quantity: {order.Quantity}\n" +
                $"Total: {order.TotalPrice:N0} Toman\n" +
                $"Status: {order.Status}";
        }
    }
}