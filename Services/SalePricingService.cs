using FinishedGoodsSalesApp.Models;

namespace FinishedGoodsSalesApp.Services;

public static class SalePricingService
{
    public static decimal GetUnitPrice(Product product, bool isWholesaleSale)
    {
        return isWholesaleSale ? product.WholesalePrice : product.RetailPrice;
    }

    public static decimal CalculateDiscountPercent(
        IEnumerable<DiscountRule> rules,
        int totalQuantity,
        decimal subtotal)
    {
        return rules
            .Where(rule => totalQuantity >= rule.MinQuantity && subtotal >= rule.MinAmount)
            .OrderByDescending(rule => rule.DiscountPercent)
            .Select(rule => rule.DiscountPercent)
            .FirstOrDefault();
    }
}
