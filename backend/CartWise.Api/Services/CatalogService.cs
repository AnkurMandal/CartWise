using CartWise.Api.Dtos;
using CartWise.Api.Repositories;

namespace CartWise.Api.Services;

public class CatalogService(ICatalogRepository catalog) : ICatalogService
{
    public async Task<List<StoreDto>> GetStoresAsync()
    {
        var stores = await catalog.GetStoresAsync();
        return stores
            .Select(s => new StoreDto(s.Id, s.Name, s.DeliveryFee, s.SmallCartFee, s.MinimumOrderValue))
            .ToList();
    }

    public async Task<List<CategoryDto>> GetCategoriesAsync()
    {
        var categories = await catalog.GetCategoriesAsync();
        return categories.Select(c => new CategoryDto(c.Id, c.Name)).ToList();
    }
}
