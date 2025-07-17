using Microsoft.AspNetCore.Mvc;
using PlannerParaLideres.Application.Services.GuruWebhookServices;
using PlannerParaLideres.Shared.DTOs.WebhookDtos;

namespace PlannerParaLideres.API.Controllers;

[ApiController]
[Route("api/webhooks/guru")]
public class GuruWebhookController : ControllerBase
{
    private readonly IGuruWebhookService _service;

    public GuruWebhookController(IGuruWebhookService service)
    {
        _service = service;
    }

    [HttpPost("subscription")]
    public async Task<IActionResult> HandleSubscription([FromBody] GuruSubscriptionWebhookDto dto)
    {
        var result = await _service.ProcessSubscriptionAsync(dto);

        if (!result.IsSuccess)
            return BadRequest(result.Error);

        return Ok();
    }
}