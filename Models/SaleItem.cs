using System.ComponentModel.DataAnnotations;

namespace FinishedGoodsSalesApp.Models;

public class SaleItem
{
    public int Id { get; set; }

    public int SaleId { get; set; }

    public Sale? Sale { get; set; }

    [Display(Name = "Товар")]
    public int ProductId { get; set; }

    public Product? Product { get; set; }

    [Range(1, 1000000)]
    [Display(Name = "Количество")]
    public int Quantity { get; set; }

    [Display(Name = "Цена")]
    public decimal UnitPrice { get; set; }

    [Display(Name = "Сумма")]
    public decimal LineTotal { get; set; }
}
