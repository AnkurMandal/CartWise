using System.ComponentModel.DataAnnotations;

namespace CartWise.Api.Dtos;

/// <summary>The user's list, with every way to buy it compared.</summary>
/// <param name="Items">Each item with the cheapest store for it, before fees.</param>
/// <param name="StoreOptions">Buying everything from one store, for each store. Best option first.</param>
/// <param name="BestSingleStore">Null when no single store sells the whole list.</param>
/// <param name="BestSplit">Null when splitting does not save money.</param>
public record ShoppingListDto(
    List<ShoppingListItemDto> Items,
    List<StoreOrderDto> StoreOptions,
    StoreOrderDto? BestSingleStore,
    SplitOrderDto? BestSplit);

/// <summary>LowestPrice is null when no store sells the item at this pincode.</summary>
public record ShoppingListItemDto(
    int ItemId, string Name, string Unit, int Quantity,
    decimal? LowestPrice, List<string> CheapestStores);

/// <summary>One order in one store, with its fees.</summary>
public record StoreOrderDto(
    int StoreId, string StoreName, List<OrderLineDto> Lines,
    decimal Subtotal, decimal DeliveryFee, decimal SmallCartFee, decimal Total,
    List<string> MissingItems);

public record OrderLineDto(int ItemId, string Name, string Unit, int Quantity, decimal Amount);

/// <summary>Two orders in two stores. Savings is null when no single store sells the whole list.</summary>
public record SplitOrderDto(List<StoreOrderDto> Orders, decimal Total, decimal? Savings);

public class AddToListRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "ItemId is required.")]
    public int ItemId { get; set; }

    [Range(1, 99)]
    public int Quantity { get; set; } = 1;
}

public class SetQuantityRequest
{
    [Range(1, 99)]
    public int Quantity { get; set; }
}
