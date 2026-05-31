using System.ComponentModel.DataAnnotations;

namespace FinishedGoodsSalesApp.Models;

public class Sale
{
    public int Id { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Дата сделки")]
    public DateTime SaleDate { get; set; } = DateTime.Today;

    [Display(Name = "Покупатель")]
    public int CustomerId { get; set; }

    public Customer? Customer { get; set; }

    [Display(Name = "Оптовая продажа")]
    public bool IsWholesaleSale { get; set; }

    [Display(Name = "Скидка, %")]
    public decimal DiscountPercent { get; set; }

    public ICollection<SaleItem> Items { get; set; } = new List<SaleItem>();

    public int TotalQuantity => Items.Sum(item => item.Quantity);

    public decimal Subtotal => Items.Sum(item => item.LineTotal);

    public decimal DiscountAmount => Math.Round(Subtotal * DiscountPercent / 100m, 2);

    public decimal TotalAmount => Subtotal - DiscountAmount;
}
