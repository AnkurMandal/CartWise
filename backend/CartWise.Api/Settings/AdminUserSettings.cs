namespace CartWise.Api.Settings;

/// <summary>The "AdminUser" section. Used in Development to create the first admin account.</summary>
public class AdminUserSettings
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
