# Order Management

A .NET 10 console application organized into models, a service, and a console entry point.
Orders are stored in a `List<Order>` and are lost when the application exits.
No database or external packages are used.

## Structure

- `Models/Order.cs`: order properties and subtotal.
- `Models/OrderStatus.cs`: the available order statuses.
- `Models/OrderValidation.cs`: field-validation rules.
- `Models/OrderError.cs`: business failure codes, independent of display wording.
- `Services/OrderService.cs`: duplicate and overflow checks and status transitions.
- `Services/InMemoryOrderStore.cs`: the list, ID allocation, and storage operations.
- `Services/PercentageDiscountCalculator.cs`: percentage discounts and total rounding.
- `Program.cs`: menu, input parsing and retries, and all console output.

## Simple SOLID boundaries

- **SRP:** storage, calculation, validation, business operations, and console
  presentation have separate responsibilities. The service returns error codes;
  the console owns their messages.
- **OCP:** another total calculator can implement `IOrderTotalCalculator` without
  changing the order service or display logic.
- **DIP:** the console uses `IOrderService`, and the service receives `IOrderStore`
  and `IOrderTotalCalculator` through its constructor. Concrete implementations
  are wired once at application startup, without a dependency-injection framework.

Existing validation, rounding, status transitions, and menu behavior are unchanged.

```powershell
dotnet build
dotnet run
```

Use the menu to create, display, search, or cancel orders, select `5` to exit,
or select `6` to complete an order.
Order IDs are assigned automatically and are not reused during a session.
An order with an ID already present in the list is rejected without changing the list.
Names must not be blank, quantities
must be positive whole numbers, and unit prices must be non-negative decimals
entered using your system's number format.

## Discounts

Enter an order-level discount percentage between 0 and 100 when creating an order.
Enter `0` for no discount; blank and nonnumeric input is rejected.
The subtotal is quantity multiplied by unit price, and the total is the subtotal
multiplied by `(1 - discount / 100)`. Totals are rounded to two decimal places,
with midpoint values rounded away from zero. Fractional percentages are allowed.
Orders whose totals cannot be calculated because of decimal overflow are rejected
without changing the list.

## Status tracking

New orders are `Pending`. A pending order can become `Completed` or `Canceled`.
Both statuses are terminal: repeated updates and changes between them are rejected.
Canceled orders now remain in the list rather than being removed, so display and
search include them and their IDs remain reserved. Both operations show status,
discount, subtotal, and final total. All data is still lost when the application exits.
