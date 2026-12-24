namespace CartWise.Api.Dtos;

public record StoreDto(int Id, string Name, decimal DeliveryFee, decimal SmallCartFee, decimal MinimumOrderValue);

public record CategoryDto(int Id, string Name);
