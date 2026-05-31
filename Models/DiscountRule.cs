using System.ComponentModel.DataAnnotations;

namespace FinishedGoodsSalesApp.Models;

public class DiscountRule
{
    public int Id { get; set; }

    [Required, StringLength(120)]
    [Display(Name = "Название")]
    public string Name { get; set; } = string.Empty;

    [Range(0, 1000000)]
    [Display(Name = "Мин. количество")]
    public int MinQuantity { get; set; }

    [Range(0, 999999999)]
    [Display(Name = "Мин. сумма")]
    public decimal MinAmount { get; set; }

    [Range(0, 100)]
    [Display(Name = "Скидка, %")]
    public decimal DiscountPercent { get; set; }
}
