using System.ComponentModel.DataAnnotations;

namespace FinishedGoodsSalesApp.Models.ViewModels;

public class LoginViewModel
{
    [Required]
    [Display(Name = "Логин")]
    public string UserName { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Password)]
    [Display(Name = "Пароль")]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Запомнить вход")]
    public bool RememberMe { get; set; }
}

public class UserFormViewModel
{
    public int? Id { get; set; }

    [Required, StringLength(50)]
    [Display(Name = "Логин")]
    public string UserName { get; set; } = string.Empty;

    [DataType(DataType.Password)]
    [Display(Name = "Пароль")]
    public string? Password { get; set; }

    [Required]
    [Display(Name = "Роль")]
    public string Role { get; set; } = AppRoles.User;
}
