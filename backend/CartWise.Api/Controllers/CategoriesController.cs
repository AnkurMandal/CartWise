using CartWise.Api.Dtos;
using CartWise.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace CartWise.Api.Controllers;

[ApiController]
[Route("api/categories")]
public class CategoriesController(ICatalogService catalog) : ControllerBase
{
    /// <summary>Lists the item categories.</summary>
    [HttpGet]
    public Task<List<CategoryDto>> GetAll() => catalog.GetCategoriesAsync();
}
