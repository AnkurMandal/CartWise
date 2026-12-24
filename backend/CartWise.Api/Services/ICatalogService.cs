using CartWise.Api.Dtos;

namespace CartWise.Api.Services;

public interface ICatalogService
{
    Task<List<StoreDto>> GetStoresAsync();
    Task<List<CategoryDto>> GetCategoriesAsync();
}
