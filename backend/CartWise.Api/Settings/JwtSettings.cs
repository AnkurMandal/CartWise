namespace CartWise.Api.Settings;

/// <summary>The "Jwt" section of the configuration.</summary>
public class JwtSettings
{
    /// <summary>Secret used to sign tokens. It is kept in user secrets, never in the repository.</summary>
    public string Key { get; set; } = string.Empty;

    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public int ExpiryMinutes { get; set; } = 60;
}
