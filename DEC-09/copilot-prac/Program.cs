using OrderManagement.Models;
using OrderManagement.Services;

IOrderService orderService = new OrderService(
    new InMemoryOrderStore(), new PercentageDiscountCalculator());

while (true)
{
    Console.WriteLine("\nOrder Management");
    Console.WriteLine("1. Create an order");
    Console.WriteLine("2. Display all orders");
    Console.WriteLine("3. Search for an order by ID");
    Console.WriteLine("4. Cancel an order");
    Console.WriteLine("5. Exit");
    Console.WriteLine("6. Complete an order");
    Console.Write("Choose an option: ");

    string? option = Console.ReadLine();
    if (option is null or "5")
    {
        Console.WriteLine("Goodbye!");
        return;
    }

    switch (option)
    {
        case "1":
            string? customerName = ReadRequiredText("Customer name: ");
            if (customerName is null) return;

            string? productName = ReadRequiredText("Product name: ");
            if (productName is null) return;

            int? quantity = ReadPositiveInteger("Quantity: ");
            if (quantity is null) return;

            decimal? unitPrice = ReadUnitPrice();
            if (unitPrice is null) return;

            decimal? discountPercent = ReadDiscountPercent();
            if (discountPercent is null) return;

            Order newOrder = new()
            {
                OrderID = orderService.GetNextOrderId(),
                CustomerName = customerName,
                ProductName = productName,
                Quantity = quantity.Value,
                UnitPrice = unitPrice.Value,
                DiscountPercent = discountPercent.Value
            };
            if (orderService.TryAddOrder(newOrder, out OrderError creationError))
            {
                Console.WriteLine($"Order created successfully. Order ID: {newOrder.OrderID}");
            }
            else
            {
                Console.WriteLine(GetErrorMessage(creationError, newOrder));
            }
            break;

        case "2":
            if (orderService.Orders.Count == 0)
            {
                Console.WriteLine("No orders found.");
            }
            else
            {
                foreach (Order order in orderService.Orders)
                {
                    DisplayOrder(order, orderService);
                }
            }
            break;

        case "3":
        case "4":
        case "6":
            int? orderId = ReadPositiveInteger("Order ID: ");
            if (orderId is null) return;

            Order? matchingOrder = orderService.FindOrder(orderId.Value);
            if (matchingOrder is null)
            {
                Console.WriteLine($"Order {orderId.Value} not found.");
            }
            else if (option == "3")
            {
                DisplayOrder(matchingOrder, orderService);
            }
            else
            {
                OrderStatus newStatus = option == "4" ? OrderStatus.Canceled : OrderStatus.Completed;
                if (orderService.TryUpdateStatus(orderId.Value, newStatus, out OrderError statusError))
                {
                    Console.WriteLine(
                        $"Order {orderId.Value} {newStatus.ToString().ToLowerInvariant()} successfully.");
                }
                else
                {
                    Console.WriteLine(GetErrorMessage(statusError, matchingOrder));
                }
            }
            break;

        default:
            Console.WriteLine("Invalid option. Please choose 1 through 6.");
            break;
    }
}

static string? ReadRequiredText(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine();
        if (input is null) return null;
        if (OrderValidation.IsValidName(input)) return input.Trim();

        Console.WriteLine("Please enter a non-empty value.");
    }
}

static int? ReadPositiveInteger(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine();
        if (input is null) return null;
        if (int.TryParse(input, out int value) && OrderValidation.IsValidQuantity(value)) return value;

        Console.WriteLine("Please enter a positive whole number.");
    }
}

static decimal? ReadUnitPrice()
{
    while (true)
    {
        Console.Write("Unit price: ");
        string? input = Console.ReadLine();
        if (input is null) return null;
        if (decimal.TryParse(input, out decimal value) && OrderValidation.IsValidUnitPrice(value)) return value;

        Console.WriteLine("Please enter a non-negative unit price.");
    }
}

static decimal? ReadDiscountPercent()
{
    while (true)
    {
        Console.Write("Discount percentage (0-100, enter 0 for no discount): ");
        string? input = Console.ReadLine();
        if (input is null) return null;
        if (decimal.TryParse(input, out decimal value) && OrderValidation.IsValidDiscountPercent(value)) return value;

        Console.WriteLine("Please enter a discount percentage between 0 and 100.");
    }
}

static string GetErrorMessage(OrderError error, Order order) => error switch
{
    OrderError.DuplicateId => $"Order ID {order.OrderID} already exists. Order was not created.",
    OrderError.TotalOverflow => "Order total is too large. Order was not created.",
    OrderError.NotFound => $"Order {order.OrderID} not found.",
    OrderError.InvalidStatusTransition =>
        $"Order {order.OrderID} is already {order.Status} and cannot be changed.",
    _ => throw new ArgumentOutOfRangeException(nameof(error), error, "Unexpected order error.")
};

static void DisplayOrder(Order order, IOrderService orderService)
{
    Console.WriteLine(
        $"Order ID: {order.OrderID} | Customer: {order.CustomerName} | " +
        $"Product: {order.ProductName} | Quantity: {order.Quantity} | " +
        $"Unit price: {order.UnitPrice:F2} | Discount: {order.DiscountPercent}% | " +
        $"Subtotal: {order.Subtotal:F2} | Total: {orderService.CalculateTotal(order):F2} | Status: {order.Status}");
}

