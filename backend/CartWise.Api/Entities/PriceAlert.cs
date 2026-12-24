namespace CartWise.Api.Entities;

/// <summary>"Tell me when this item goes below my target price at this pincode."</summary>
public class PriceAlert
{
    public int Id { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public int ItemId { get; set; }
    public Item Item { get; set; } = null!;

    public string Pincode { get; set; } = string.Empty;
    public decimal TargetPrice { get; set; }

    /// <summary>Set to false after the alert fires, so the user is not notified again and again.</summary>
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; }
}
