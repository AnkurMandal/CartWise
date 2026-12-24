using System.ComponentModel.DataAnnotations;
using CartWise.Api.Dtos;
using CartWise.Api.Entities;
using CartWise.Api.Services;
using CartWise.Api.Validation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CartWise.Api.Controllers;

[ApiController]
[Route("api/prices")]
public class PricesController(IPriceService prices) : ControllerBase
{
    /// <summary>Searches items and compares their prices across all stores at a pincode.</summary>
    [HttpGet("compare")]
    [ProducesResponseType<PagedResult<ItemComparisonDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResult<ItemComparisonDto>>> Compare([FromQuery] CompareQuery query) =>
        await prices.CompareAsync(query);

    /// <summary>Compares the prices of one item across all stores at a pincode.</summary>
    [HttpGet("compare/{itemId:int}")]
    [ProducesResponseType<ItemComparisonDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ItemComparisonDto>> CompareItem(
        int itemId, [FromQuery, Required, Pincode] string pincode) =>
        await prices.CompareItemAsync(itemId, pincode);

    /// <summary>Gets the daily prices of one item for the last few days, per store.</summary>
    [HttpGet("history/{itemId:int}")]
    [ProducesResponseType<List<StoreHistoryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<List<StoreHistoryDto>>> GetHistory(
        int itemId, [FromQuery, Required, Pincode] string pincode, [FromQuery, Range(7, 365)] int days = 30) =>
        await prices.GetHistoryAsync(itemId, pincode, days);

    /// <summary>Adds or updates the price of an item in one store at one pincode. Admin only.</summary>
    [HttpPut]
    [Authorize(Roles = UserRoles.Admin)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SetPrice(SetPriceRequest request)
    {
        await prices.SetPriceAsync(request);
        return NoContent();
    }
}
