namespace CartWise.Api.Entities;

/// <summary>A grocery product. The price is not here because it differs per store and pincode.</summary>
public class Item
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    /// <summary>Pack size, e.g. "500 ml" or "1 kg".</summary>
    public string Unit { get; set; } = string.Empty;

    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;

    public List<Price> Prices { get; set; } = [];
}
