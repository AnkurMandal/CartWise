namespace CartWise.Api.Entities;

/// <summary>A daily snapshot of a price. Used to draw the price history chart.</summary>
public class PriceHistory
{
    public int Id { get; set; }

    public int ItemId { get; set; }
    public Item Item { get; set; } = null!;

    public int StoreId { get; set; }
    public Store Store { get; set; } = null!;

    public string Pincode { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateOnly Date { get; set; }
}
