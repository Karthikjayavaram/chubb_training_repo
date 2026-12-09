using OrderManagement.Models;

namespace OrderManagement.Services;

interface IOrderTotalCalculator
{
    decimal CalculateTotal(Order order);
}
