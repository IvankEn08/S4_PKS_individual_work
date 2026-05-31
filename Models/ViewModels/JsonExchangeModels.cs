using System.ComponentModel.DataAnnotations;

namespace FinishedGoodsSalesApp.Models.ViewModels;

public class JsonExchangeViewModel
{
    [DataType(DataType.Date)]
    [Display(Name = "С даты")]
    public DateTime? StartDate { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "По дату")]
    public DateTime? EndDate { get; set; }

    [Display(Name = "Покупатель")]
    public int? CustomerId { get; set; }

    [Display(Name = "Товар")]
    public int? ProductId { get; set; }

    [Display(Name = "Тип продажи")]
    public bool? IsWholesaleSale { get; set; }
}

public class SalesExportDocument
{
    public DateTime ExportedAt { get; set; } = DateTime.UtcNow;
    public SalesExportFilters Filters { get; set; } = new();
    public List<CustomerExportDto> Customers { get; set; } = new();
}

public class SalesExportFilters
{
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public int? CustomerId { get; set; }
    public int? ProductId { get; set; }
    public bool? IsWholesaleSale { get; set; }
}

public class CustomerExportDto
{
    public int CustomerCode { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string ContactPerson { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public List<SaleExportDto> Sales { get; set; } = new();
}

public class SaleExportDto
{
    public int SaleCode { get; set; }
    public DateTime SaleDate { get; set; }
    public bool IsWholesaleSale { get; set; }
    public decimal DiscountPercent { get; set; }
    public decimal Subtotal { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public List<SaleItemExportDto> Items { get; set; } = new();
}

public class SaleItemExportDto
{
    public int ProductCode { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal WholesalePrice { get; set; }
    public decimal RetailPrice { get; set; }
    public string? Description { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineTotal { get; set; }
}
