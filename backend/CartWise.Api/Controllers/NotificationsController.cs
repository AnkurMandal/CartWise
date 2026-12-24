using CartWise.Api.Dtos;
using CartWise.Api.Extensions;
using CartWise.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CartWise.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/notifications")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
public class NotificationsController(IAlertService alerts) : ControllerBase
{
    /// <summary>Gets the logged-in user's latest notifications, newest first.</summary>
    [HttpGet]
    public Task<List<NotificationDto>> GetLatest() => alerts.GetNotificationsAsync(User.GetUserId());

    /// <summary>Marks notifications as read, up to the last one the user has seen.</summary>
    [HttpPost("mark-read")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> MarkRead(MarkReadRequest request)
    {
        await alerts.MarkNotificationsReadAsync(User.GetUserId(), request.LastSeenId);
        return NoContent();
    }
}
