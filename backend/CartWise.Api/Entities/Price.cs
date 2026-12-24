namespace CartWise.Api.Entities;

/// <summary>
/// The current price of one item, in one store, at one pincode.
/// If there is no row, that store does not sell the item there.
/// </summary>
public class Price
{
    public int Id { get; set; }

    public int ItemId { get; set; }
    public Item Item { get; set; } = null!;

    public int StoreId { get; set; }
    public Store Store { get; set; } = null!;

    public string Pincode { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime UpdatedAt { get; set; }
}
