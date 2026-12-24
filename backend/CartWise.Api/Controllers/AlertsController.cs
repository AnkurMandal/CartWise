using CartWise.Api.Dtos;
using CartWise.Api.Extensions;
using CartWise.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CartWise.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/alerts")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
public class AlertsController(IAlertService alerts) : ControllerBase
{
    /// <summary>Lists the logged-in user's active price alerts.</summary>
    [HttpGet]
    public Task<List<AlertDto>> GetAll() => alerts.GetAlertsAsync(User.GetUserId());

    /// <summary>Watches an item. Watching it again changes the target price.</summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Save(SaveAlertRequest request)
    {
        await alerts.SaveAlertAsync(User.GetUserId(), request);
        return NoContent();
    }

    /// <summary>Stops watching an item.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        await alerts.DeleteAlertAsync(User.GetUserId(), id);
        return NoContent();
    }
}
