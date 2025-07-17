using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PlannerParaLideres.Application.Services.DayFocusServices;
using PlannerParaLideres.Shared.DTOs.DayFocusDtos;
using PlannerParaLideres.Shared.DTOs.ErrorDtos;
using System.Security.Claims;

namespace PlannerParaLideres.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DayFocusController : ControllerBase
{
    private readonly IDayFocusService _dayFocusService;

    public DayFocusController(IDayFocusService dayFocusService)
    {
        _dayFocusService = dayFocusService;
    }

    /// <summary>
    /// Obtém um foco do dia pelo ID.
    /// </summary>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var userEmail = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userEmail))
        {
            return Unauthorized();
        }

        var result = await _dayFocusService.GetByIdAsync(id, userEmail);
        return result.IsSuccess
            ? Ok(result.Value)
            : StatusCode((int)result.StatusCode, new ErrorMessageDto { Message = result.Error });
    }

    /// <summary>
    /// Obtém o foco do dia por uma data específica.
    /// </summary>
    [HttpGet("by-date")]
    public async Task<IActionResult> GetByDate([FromQuery] DateTime referenceDate)
    {
        var userEmail = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userEmail))
        {
            return Unauthorized();
        }

        var result = await _dayFocusService.GetByDateAsync(referenceDate, userEmail);
        return result.IsSuccess
            ? Ok(result.Value)
            : StatusCode((int)result.StatusCode, new ErrorMessageDto { Message = result.Error });
    }

    /// <summary>
    /// Cria ou atualiza o foco do dia. Se já existir um, ele será atualizado.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> CreateOrUpdate([FromBody] DayFocusInputModel model)
    {
        var userEmail = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userEmail))
        {
            return Unauthorized();
        }

        var result = await _dayFocusService.CreateOrUpdateAsync(model, userEmail);
        return result.IsSuccess
            ? CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value)
            : StatusCode((int)result.StatusCode, new ErrorMessageDto { Message = result.Error, Details = result.ErrorDetails });
    }

    /// <summary>
    /// Deleta um foco do dia pelo ID.
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var userEmail = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userEmail))
        {
            return Unauthorized();
        }

        var result = await _dayFocusService.DeleteAsync(id, userEmail);
        return result.IsSuccess
            ? Ok()
            : StatusCode((int)result.StatusCode, new ErrorMessageDto { Message = result.Error });
    }
}
