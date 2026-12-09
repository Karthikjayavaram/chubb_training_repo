using OrderManagement.Models;

namespace OrderManagement.Services;

class InMemoryOrderStore : IOrderStore
{
    private readonly List<Order> orders = [];
    private int nextOrderId = 1;

    public IReadOnlyList<Order> Orders => orders;

    public int GetNextOrderId() => nextOrderId++;

    public Order? FindOrder(int orderId) => orders.Find(order => order.OrderID == orderId);

    public void Add(Order order) => orders.Add(order);
}
