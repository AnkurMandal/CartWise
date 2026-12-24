using System.ComponentModel.DataAnnotations;
using CartWise.Api.Validation;

namespace CartWise.Api.Dtos;

/// <summary>One row of the comparison table: an item with its price in every store.</summary>
public record ItemComparisonDto(
    int ItemId, string Name, string Unit, int CategoryId, string CategoryName,
    decimal? LowestPrice, List<StorePriceDto> Prices);

/// <summary>One cell of the comparison table. Amount is null when the store does not sell the item.</summary>
public record StorePriceDto(int StoreId, string StoreName, decimal? Amount, bool IsCheapest, DateTime? UpdatedAt);

/// <summary>Query string for searching and comparing prices.</summary>
public class CompareQuery
{
    /// <summary>6-digit pincode. Sample data exists for 560001 and 110001.</summary>
    [Required, Pincode]
    public string Pincode { get; set; } = string.Empty;

    /// <summary>Part of the item name, e.g. "milk". Leave empty to get all items.</summary>
    [MaxLength(100)]
    public string? Search { get; set; }

    public int? CategoryId { get; set; }

    [Range(1, 10_000)]
    public int Page { get; set; } = 1;

    [Range(1, 100)]
    public int PageSize { get; set; } = 20;
}

public class SetPriceRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "ItemId is required.")]
    public int ItemId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "StoreId is required.")]
    public int StoreId { get; set; }

    [Required, Pincode]
    public string Pincode { get; set; } = string.Empty;

    [Range(0.01, 100_000)]
    public decimal Amount { get; set; }
}
