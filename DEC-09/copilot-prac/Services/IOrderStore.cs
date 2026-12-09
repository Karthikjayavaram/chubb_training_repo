using OrderManagement.Models;

namespace OrderManagement.Services;

interface IOrderStore
{
    IReadOnlyList<Order> Orders { get; }
    int GetNextOrderId();
    Order? FindOrder(int orderId);
    void Add(Order order);
}
