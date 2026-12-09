using OrderManagement.Models;

namespace OrderManagement.Services;

class OrderService : IOrderService
{
    private readonly IOrderStore store;
    private readonly IOrderTotalCalculator totalCalculator;

    public OrderService(IOrderStore store, IOrderTotalCalculator totalCalculator)
    {
        this.store = store;
        this.totalCalculator = totalCalculator;
    }

    public IReadOnlyList<Order> Orders => store.Orders;

    public int GetNextOrderId() => store.GetNextOrderId();

    public Order? FindOrder(int orderId) => store.FindOrder(orderId);

    public decimal CalculateTotal(Order order) => totalCalculator.CalculateTotal(order);

    public bool TryAddOrder(Order newOrder, out OrderError error)
    {
        if (FindOrder(newOrder.OrderID) is not null)
        {
            error = OrderError.DuplicateId;
            return false;
        }

        try
        {
            _ = newOrder.Subtotal;
            _ = CalculateTotal(newOrder);
        }
        catch (OverflowException)
        {
            error = OrderError.TotalOverflow;
            return false;
        }

        store.Add(newOrder);
        error = OrderError.None;
        return true;
    }

    public bool TryUpdateStatus(int orderId, OrderStatus newStatus, out OrderError error)
    {
        Order? order = FindOrder(orderId);
        if (order is null)
        {
            error = OrderError.NotFound;
            return false;
        }

        if (order.Status != OrderStatus.Pending)
        {
            error = OrderError.InvalidStatusTransition;
            return false;
        }

        order.Status = newStatus;
        error = OrderError.None;
        return true;
    }
}
