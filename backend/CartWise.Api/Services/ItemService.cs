using CartWise.Api.Dtos;
using CartWise.Api.Entities;
using CartWise.Api.Exceptions;
using CartWise.Api.Repositories;

namespace CartWise.Api.Services;

public class ItemService(IItemRepository items, ICatalogRepository catalog) : IItemService
{
    public async Task<ItemDto> GetByIdAsync(int id)
    {
        var item = await FindAsync(id);
        return new ItemDto(item.Id, item.Name, item.Unit, item.CategoryId, item.Category.Name);
    }

    public async Task<ItemDto> CreateAsync(SaveItemRequest request)
    {
        var item = new Item();
        await ApplyAsync(item, request);

        items.Add(item);
        await items.SaveChangesAsync();
        return await GetByIdAsync(item.Id);
    }

    public async Task<ItemDto> UpdateAsync(int id, SaveItemRequest request)
    {
        var item = await FindAsync(id);
        await ApplyAsync(item, request, ignoreId: id);

        await items.SaveChangesAsync();
        return await GetByIdAsync(id);
    }

    private async Task<Item> FindAsync(int id) =>
        await items.GetByIdAsync(id) ?? throw new NotFoundException($"Item {id} was not found.");

    /// <summary>Checks the business rules, then copies the request values onto the item.</summary>
    private async Task ApplyAsync(Item item, SaveItemRequest request, int? ignoreId = null)
    {
        var name = request.Name.Trim();
        var unit = request.Unit.Trim();

        if (!await catalog.CategoryExistsAsync(request.CategoryId))
            throw new BadRequestException($"Category {request.CategoryId} does not exist.");

        if (await items.IsDuplicateAsync(name, unit, ignoreId))
            throw new ConflictException($"'{name}' ({unit}) already exists.");

        item.Name = name;
        item.Unit = unit;
        item.CategoryId = request.CategoryId;
    }
}
