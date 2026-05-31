using System.ComponentModel.DataAnnotations;

namespace FinishedGoodsSalesApp.Models;

public class Customer
{
    public int Id { get; set; }

    [Required, StringLength(160)]
    [Display(Name = "Наименование")]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(40)]
    [Display(Name = "Телефон")]
    public string Phone { get; set; } = string.Empty;

    [Required, StringLength(120)]
    [Display(Name = "Контактное лицо")]
    public string ContactPerson { get; set; } = string.Empty;

    [Required, StringLength(300)]
    [Display(Name = "Адрес")]
    public string Address { get; set; } = string.Empty;

    public ICollection<Sale> Sales { get; set; } = new List<Sale>();
}
