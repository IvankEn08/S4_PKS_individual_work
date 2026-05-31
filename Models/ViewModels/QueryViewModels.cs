using System.ComponentModel.DataAnnotations;

namespace FinishedGoodsSalesApp.Models.ViewModels;

public class SalesByPeriodViewModel
{
    [DataType(DataType.Date)]
    [Display(Name = "С даты")]
    public DateTime? StartDate { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "По дату")]
    public DateTime? EndDate { get; set; }

    [Display(Name = "Покупатель")]
    public int? CustomerId { get; set; }

    public List<SaleListRow> Results { get; set; } = new();
}

public class ProductRevenueViewModel
{
    [Display(Name = "Товар")]
    public int? ProductId { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "С даты")]
    public DateTime? StartDate { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "По дату")]
    public DateTime? EndDate { get; set; }

    public List<ProductRevenueRow> Results { get; set; } = new();
}

public class ProductRevenueRow
{
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal Revenue { get; set; }
}

public class CustomersByProductViewModel
{
    [Display(Name = "Товар")]
    public int? ProductId { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "С даты")]
    public DateTime? StartDate { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "По дату")]
    public DateTime? EndDate { get; set; }

    public List<CustomerProductRow> Results { get; set; } = new();
}

public class CustomerProductRow
{
    public string CustomerName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public DateTime LastSaleDate { get; set; }
}

public class DiscountUsageViewModel
{
    [DataType(DataType.Date)]
    [Display(Name = "С даты")]
    public DateTime? StartDate { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "По дату")]
    public DateTime? EndDate { get; set; }

    [Display(Name = "Мин. скидка, %")]
    public decimal? MinDiscountPercent { get; set; }

    public List<DiscountUsageRow> Results { get; set; } = new();
}

public class DiscountUsageRow
{
    public int SaleId { get; set; }
    public DateTime SaleDate { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public decimal DiscountPercent { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TotalAmount { get; set; }
}

public class CustomerTotalsViewModel
{
    [DataType(DataType.Date)]
    [Display(Name = "С даты")]
    public DateTime? StartDate { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "По дату")]
    public DateTime? EndDate { get; set; }

    [Display(Name = "Мин. сумма")]
    public decimal? MinAmount { get; set; }

    public List<CustomerTotalRow> Results { get; set; } = new();
}

public class CustomerTotalRow
{
    public string CustomerName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public int SalesCount { get; set; }
    public int Quantity { get; set; }
    public decimal TotalAmount { get; set; }
}

public class WholesaleShareViewModel
{
    [DataType(DataType.Date)]
    [Display(Name = "С даты")]
    public DateTime? StartDate { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "По дату")]
    public DateTime? EndDate { get; set; }

    [Display(Name = "Покупатель")]
    public int? CustomerId { get; set; }

    public List<WholesaleShareRow> Results { get; set; } = new();
}

public class WholesaleShareRow
{
    public string CustomerName { get; set; } = string.Empty;
    public string SaleType { get; set; } = string.Empty;
    public int SalesCount { get; set; }
    public decimal TotalAmount { get; set; }
}
