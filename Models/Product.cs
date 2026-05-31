using System.ComponentModel.DataAnnotations;

namespace FinishedGoodsSalesApp.Models;

public class Product
{
    public int Id { get; set; }

    [Required, StringLength(120)]
    [Display(Name = "Наименование")]
    public string Name { get; set; } = string.Empty;

    [Range(0.01, 999999999)]
    [Display(Name = "Оптовая цена")]
    public decimal WholesalePrice { get; set; }

    [Range(0.01, 999999999)]
    [Display(Name = "Розничная цена")]
    public decimal RetailPrice { get; set; }

    [StringLength(1000)]
    [Display(Name = "Описание")]
    public string? Description { get; set; }

    public ICollection<SaleItem> SaleItems { get; set; } = new List<SaleItem>();
}
