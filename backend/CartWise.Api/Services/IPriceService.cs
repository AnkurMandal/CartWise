using CartWise.Api.Dtos;

namespace CartWise.Api.Services;

public interface IPriceService
{
    Task<PagedResult<ItemComparisonDto>> CompareAsync(CompareQuery query);
    Task<ItemComparisonDto> CompareItemAsync(int itemId, string pincode);
    Task SetPriceAsync(SetPriceRequest request);
}
