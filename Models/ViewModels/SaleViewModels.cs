using System.ComponentModel.DataAnnotations;

namespace FinishedGoodsSalesApp.Models.ViewModels;

public class SaleFormViewModel
{
    public int? Id { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Дата сделки")]
    public DateTime SaleDate { get; set; } = DateTime.Today;

    [Range(1, int.MaxValue, ErrorMessage = "Выберите покупателя")]
    [Display(Name = "Покупатель")]
    public int CustomerId { get; set; }

    [Display(Name = "Оптовая продажа")]
    public bool IsWholesaleSale { get; set; }

    public List<SaleItemFormViewModel> Items { get; set; } = new();
}

public class SaleItemFormViewModel
{
    public int? Id { get; set; }

    [Display(Name = "Товар")]
    public int? ProductId { get; set; }

    [Display(Name = "Количество")]
    public int? Quantity { get; set; }
}

public class SaleListRow
{
    public int Id { get; set; }
    public DateTime SaleDate { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public bool IsWholesaleSale { get; set; }
    public int TotalQuantity { get; set; }
    public decimal Subtotal { get; set; }
    public decimal DiscountPercent { get; set; }
    public decimal TotalAmount { get; set; }
}
