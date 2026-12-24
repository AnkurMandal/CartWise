namespace CartWise.Api.Services.PriceProviders;

/// <summary>
/// Where prices come from. Today that is our own database. To use a live source later,
/// write another class with this interface and change one line in Program.cs.
/// </summary>
public interface IPriceProvider
{
    /// <summary>Gets the prices of the given items in all stores that sell them at this pincode.</summary>
    Task<List<StorePrice>> GetPricesAsync(IReadOnlyCollection<int> itemIds, string pincode);
}

public record StorePrice(int ItemId, int StoreId, decimal Amount, DateTime UpdatedAt);
