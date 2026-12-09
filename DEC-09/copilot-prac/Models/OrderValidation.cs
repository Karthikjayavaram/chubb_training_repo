namespace OrderManagement.Models;

static class OrderValidation
{
    public static bool IsValidName(string name) => !string.IsNullOrWhiteSpace(name);

    public static bool IsValidQuantity(int quantity) => quantity > 0;

    public static bool IsValidUnitPrice(decimal unitPrice) => unitPrice >= 0;

    public static bool IsValidDiscountPercent(decimal discountPercent) =>
        discountPercent >= 0 && discountPercent <= 100;
}
