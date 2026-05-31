namespace FinishedGoodsSalesApp.Models;

public static class AppRoles
{
    public const string Admin = "Administrator";
    public const string User = "User";

    public static string DisplayName(string role) => role switch
    {
        Admin => "Администратор",
        User => "Пользователь",
        _ => role
    };
}
