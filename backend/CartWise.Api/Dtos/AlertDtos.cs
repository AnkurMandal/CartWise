using System.ComponentModel.DataAnnotations;
using CartWise.Api.Validation;

namespace CartWise.Api.Dtos;

public record AlertDto(int Id, int ItemId, string ItemName, string ItemUnit, string Pincode, decimal TargetPrice);

public class SaveAlertRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "ItemId is required.")]
    public int ItemId { get; set; }

    [Required, Pincode]
    public string Pincode { get; set; } = string.Empty;

    /// <summary>The user is notified when the price goes below this amount.</summary>
    [Range(0.01, 100_000)]
    public decimal TargetPrice { get; set; }
}

public record NotificationDto(int Id, string Message, bool IsRead, DateTime CreatedAt);

public class MarkReadRequest
{
    /// <summary>The newest notification the user has seen. Newer ones stay unread.</summary>
    [Range(1, int.MaxValue)]
    public int LastSeenId { get; set; }
}
