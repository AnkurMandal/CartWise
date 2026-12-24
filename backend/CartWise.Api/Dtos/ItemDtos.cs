using System.ComponentModel.DataAnnotations;

namespace CartWise.Api.Dtos;

public record ItemDto(int Id, string Name, string Unit, int CategoryId, string CategoryName);

/// <summary>Request body for both adding and updating an item.</summary>
public class SaveItemRequest
{
    [Required, MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    /// <summary>Pack size, e.g. "500 ml".</summary>
    [Required, MaxLength(30)]
    public string Unit { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "CategoryId is required.")]
    public int CategoryId { get; set; }
}
