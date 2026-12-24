using CartWise.Api.Dtos;
using CartWise.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace CartWise.Api.Controllers;

[ApiController]
[Route("api/stores")]
public class StoresController(ICatalogService catalog) : ControllerBase
{
    /// <summary>Lists the stores with their delivery fee, small-cart fee and minimum order value.</summary>
    [HttpGet]
    public Task<List<StoreDto>> GetAll() => catalog.GetStoresAsync();
}
