namespace CartWise.Api.Dtos;

/// <summary>Daily prices of one item in one store. Each one is a line in the chart.</summary>
public record StoreHistoryDto(int StoreId, string StoreName, List<PricePointDto> Points);

public record PricePointDto(DateOnly Date, decimal Amount);
