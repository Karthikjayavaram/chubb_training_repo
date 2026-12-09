using OrderManagement.Models;

namespace OrderManagement.Services;

class PercentageDiscountCalculator : IOrderTotalCalculator
{
    public decimal CalculateTotal(Order order) => decimal.Round(
        order.Subtotal * (1 - order.DiscountPercent / 100), 2, MidpointRounding.AwayFromZero);
}
