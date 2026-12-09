using OrderManagement.Models;

namespace OrderManagement.Services;

interface IOrderService
{
    IReadOnlyList<Order> Orders { get; }
    int GetNextOrderId();
    Order? FindOrder(int orderId);
    decimal CalculateTotal(Order order);
    bool TryAddOrder(Order newOrder, out OrderError error);
    bool TryUpdateStatus(int orderId, OrderStatus newStatus, out OrderError error);
}
