using CartWise.Api.Dtos;

namespace CartWise.Api.Services;

public interface IPriceService
{
    Task<PagedResult<ItemComparisonDto>> CompareAsync(CompareQuery query);
    Task<ItemComparisonDto> CompareItemAsync(int itemId, string pincode);
    Task<List<StoreHistoryDto>> GetHistoryAsync(int itemId, string pincode, int days);
    Task SetPriceAsync(SetPriceRequest request);
}
