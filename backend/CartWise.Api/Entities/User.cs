namespace CartWise.Api.Entities;

public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    /// <summary>Only the hash is stored, never the real password.</summary>
    public string PasswordHash { get; set; } = string.Empty;

    public string Role { get; set; } = UserRoles.User;
    public DateTime CreatedAt { get; set; }

    public List<ShoppingListItem> ShoppingListItems { get; set; } = [];
    public List<PriceAlert> PriceAlerts { get; set; } = [];
    public List<Notification> Notifications { get; set; } = [];
}

public static class UserRoles
{
    public const string User = "User";
    public const string Admin = "Admin";
}
