using System.ComponentModel.DataAnnotations;
using CartWise.Api.Dtos;
using CartWise.Api.Extensions;
using CartWise.Api.Services;
using CartWise.Api.Validation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CartWise.Api.Controllers;

/// <summary>Works on the logged-in user's own list. The user id always comes from the token.</summary>
[ApiController]
[Authorize]
[Route("api/shopping-list")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
public class ShoppingListController(IShoppingListService shoppingList) : ControllerBase
{
    /// <summary>Gets the list with the cheapest store per item, the best single store and the best split.</summary>
    [HttpGet]
    [ProducesResponseType<ShoppingListDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ShoppingListDto>> Get([FromQuery, Required, Pincode] string pincode) =>
        await shoppingList.GetAsync(User.GetUserId(), pincode);

    /// <summary>Adds an item. If it is already on the list, increases its quantity.</summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Add(AddToListRequest request)
    {
        await shoppingList.AddAsync(User.GetUserId(), request);
        return NoContent();
    }

    /// <summary>Sets the quantity of an item that is on the list.</summary>
    [HttpPut("{itemId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SetQuantity(int itemId, SetQuantityRequest request)
    {
        await shoppingList.SetQuantityAsync(User.GetUserId(), itemId, request.Quantity);
        return NoContent();
    }

    /// <summary>Removes an item from the list.</summary>
    [HttpDelete("{itemId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Remove(int itemId)
    {
        await shoppingList.RemoveAsync(User.GetUserId(), itemId);
        return NoContent();
    }
}
