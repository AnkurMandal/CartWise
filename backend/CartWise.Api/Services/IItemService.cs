using CartWise.Api.Dtos;

namespace CartWise.Api.Services;

public interface IItemService
{
    Task<ItemDto> GetByIdAsync(int id);
    Task<ItemDto> CreateAsync(SaveItemRequest request);
    Task<ItemDto> UpdateAsync(int id, SaveItemRequest request);
}
