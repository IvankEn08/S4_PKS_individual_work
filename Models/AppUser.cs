using System.ComponentModel.DataAnnotations;

namespace FinishedGoodsSalesApp.Models;

public class AppUser
{
    public int Id { get; set; }

    [Required, StringLength(50)]
    [Display(Name = "Логин")]
    public string UserName { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    [Required, StringLength(32)]
    [Display(Name = "Роль")]
    public string Role { get; set; } = AppRoles.User;

    [Display(Name = "Создан")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
