

namespace OrderAgent.Api.Tools;

public sealed class OrderTools
{
    private readonly InMemoryStore _store;

    public OrderTools(InMemoryStore store)
    {
        _store = store;
    }

    [Description("Search products by name or category. " +
                 "Returns product ID, price and available stock.")]
    public string SearchProducts(
        [Description("Product name or category")]
        string keyword)
    {
        return _store.SearchProducts(keyword);
    }


    [Description(
    "Get the complete product catalog. " +
    "Use this tool when the customer asks to see all products, " +
    "the product list, the catalog, or available products.")]
    public string GetAllProducts()
    {
        var products = _store.GetProducts();

        if (products.Count == 0)
            return "No products available.";

        return string.Join(
            "\n",
            products.Select(p =>
                $"ID: {p.Id}, " +
                $"Name: {p.Name}, " +
                $"Category: {p.Category}, " +
                $"Price: {p.Price:N0} Toman, " +
                $"Stock: {p.Stock}, " +
                $"Description: {p.Description}"
            )
        );
    }
    [Description("Get the current status of an order using its ID.")]
    public string GetOrderStatus(
        [Description("The order ID")]
        int orderId)
    {
        return _store.GetOrderStatus(orderId);
    }
    [Description("Get the all orders")]
    public string GetAllOrders()
    {
        var orders = _store.GetOrders();

        if (orders.Count == 0)
            return "No products available.";

        return string.Join(
            "\n",
            orders.Select(p =>
                $"Number: {p.Id}, " +
                $"CustomerName: {p.CustomerName}, " +
                $"ProductName: {p.ProductName}, " +
                $"Quantity {p.Quantity:N0} Toman, " +
                $"TotalPrice: {p.TotalPrice}, "
            )
        );
    }
    [Description("Create a fictional demo order in memory. " +
                 "Only invoke after the customer explicitly confirms " +
                 "the complete order in a subsequent message.")]
    public string CreateDemoOrder(
        [Description("Customer full name")]
        string customerName,

        [Description("The product ID")]
        int productId,

        [Description("Requested quantity")]
        int quantity)
    {
        return _store.CreateDemoOrder(
            customerName,
            productId,
            quantity
        );
    }
    //[Description("send sms to customer. for sending sms please get Customer Number")]
    //public void SendSMS(
    //   [Description("Customer number")]
    //    string CustomerNumber)
    //{
    //    // send sms 
    //}
}